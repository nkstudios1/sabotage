using Godot;

public partial class Player : CharacterBody3D
{
	[ExportGroup("Movement")]
	[Export] public float WalkSpeed = 7.0f;
	[Export] public float SprintSpeed = 10.5f;
	[Export] public float Acceleration = 35.0f;
	[Export] public float Deceleration = 45.0f;
	[Export] public float AirControl = 0.35f;
	[Export] public float JumpVelocity = 5.5f;
	[Export] public float Gravity = 20.0f;

	[ExportGroup("Rotation")]
	[Export] public float RotationSpeed = 18.0f;

	[ExportGroup("References")]
	[Export] public Node3D CameraRig = null!;

	private Vector2 _mobileMoveInput = Vector2.Zero;

	public override void _PhysicsProcess(double delta)
	{
		float dt = (float)delta;

		HandleMovement(dt);
		HandleGravity(dt);
		HandleJump();

		MoveAndSlide();
	}

	private Vector2 GetMovementInput()
	{
		Vector2 input = Input.GetVector(
			"move_left",
			"move_right",
			"move_forward",
            "move_backward"
		);

		if (_mobileMoveInput.LengthSquared() > 0.01f)
			return _mobileMoveInput;

		return input;
	}

	private void HandleMovement(float dt)
	{
		if (CameraRig == null)
			return;

		Vector2 input = GetMovementInput();

		// Read only the horizontal rotation of the camera.
		float cameraYaw = CameraRig.GlobalRotation.Y;

		Vector3 cameraForward = new Vector3(
			-Mathf.Sin(cameraYaw),
			0,
			-Mathf.Cos(cameraYaw)
		);

		Vector3 cameraRight = new Vector3(
			Mathf.Cos(cameraYaw),
			0,
			-Mathf.Sin(cameraYaw)
		);

		Vector3 direction =
			cameraRight * input.X -
			cameraForward * input.Y;

		if (direction.LengthSquared() > 0.0001f)
			direction = direction.Normalized();
		else
			direction = Vector3.Zero;

		bool sprinting = Input.IsActionPressed("sprint");

		float targetSpeed = sprinting
			? SprintSpeed
			: WalkSpeed;

		Vector3 targetVelocity = direction * targetSpeed;

		float control = IsOnFloor() ? 1.0f : AirControl;

		float rate = input.LengthSquared() > 0.01f
			? Acceleration
			: Deceleration;

		Velocity = new Vector3(
			Mathf.MoveToward(
				Velocity.X,
				targetVelocity.X,
				rate * control * dt
			),
			Velocity.Y,
			Mathf.MoveToward(
				Velocity.Z,
				targetVelocity.Z,
				rate * control * dt
			)
		);

		// Rotate the player only when there is movement input.
		if (direction.LengthSquared() > 0.0001f)
		{
			float targetAngle = Mathf.Atan2(
				-direction.X,
				-direction.Z
			);

			Rotation = new Vector3(
				Rotation.X,
				Mathf.LerpAngle(
					Rotation.Y,
					targetAngle,
					Mathf.Clamp(RotationSpeed * dt, 0, 1)
				),
				Rotation.Z
			);
		}
	}

	private void HandleGravity(float dt)
	{
		if (!IsOnFloor())
		{
			Velocity = new Vector3(
				Velocity.X,
				Velocity.Y - Gravity * dt,
				Velocity.Z
			);
		}
	}

	private void HandleJump()
	{
		if (Input.IsActionJustPressed("jump") && IsOnFloor())
		{
			Velocity = new Vector3(
				Velocity.X,
				JumpVelocity,
				Velocity.Z
			);
		}
	}

	public void SetMobileMovementInput(Vector2 input)
	{
		_mobileMoveInput = input.LimitLength(1.0f);
	}
}
