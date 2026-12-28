using Godot;

public partial class CameraController : Node3D
{
    [ExportGroup("References")]
    [Export] public Node3D FollowTarget = null!;
    [Export] public SpringArm3D SpringArm = null!;

    [ExportGroup("Following")]
    [Export] public float FollowHeight = 1.4f;
    [Export] public float FollowSmoothing = 20.0f;

    [ExportGroup("Mouse")]
    [Export] public float MouseSensitivity = 0.0025f;

    [ExportGroup("Controller")]
    [Export] public float ControllerSensitivity = 2.5f;
    [Export] public float ControllerDeadzone = 0.15f;

    [ExportGroup("Camera Limits")]
    [Export] public float MinPitch = -55.0f;
    [Export] public float MaxPitch = 65.0f;

    private float _pitch;

    public override void _Ready()
    {
        if (SpringArm == null)
        {
            GD.PushError("CameraController: SpringArm reference is missing.");
            SetPhysicsProcess(false);
            SetProcessUnhandledInput(false);
            return;
        }

        if (FollowTarget == null)
        {
            GD.PushError("CameraController: FollowTarget reference is missing.");
            SetPhysicsProcess(false);
            return;
        }

        GlobalPosition =
            FollowTarget.GlobalPosition +
            Vector3.Up * FollowHeight;

        _pitch = SpringArm.Rotation.X;

        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (FollowTarget == null || SpringArm == null)
            return;

        float dt = (float)delta;

        Vector3 targetPosition =
            FollowTarget.GlobalPosition +
            Vector3.Up * FollowHeight;

        float followWeight =
            1.0f - Mathf.Exp(-FollowSmoothing * dt);

        GlobalPosition = GlobalPosition.Lerp(
            targetPosition,
            followWeight
        );

        HandleControllerLook(dt);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (SpringArm == null)
            return;

        if (@event.IsActionPressed("release_mouse"))
        {
            Input.MouseMode = Input.MouseModeEnum.Visible;
        }

        if (@event is InputEventMouseButton mouseButton &&
            mouseButton.Pressed)
        {
            Input.MouseMode = Input.MouseModeEnum.Captured;
        }

        if (@event is InputEventMouseMotion mouseMotion &&
            Input.MouseMode == Input.MouseModeEnum.Captured)
        {
            RotateCamera(
                -mouseMotion.Relative.X * MouseSensitivity,
                -mouseMotion.Relative.Y * MouseSensitivity
            );
        }
    }

    private void HandleControllerLook(float dt)
    {
        float lookX =
            Input.GetActionStrength("look_right") -
            Input.GetActionStrength("look_left");

        float lookY =
            Input.GetActionStrength("look_down") -
            Input.GetActionStrength("look_up");

        if (Mathf.Abs(lookX) < ControllerDeadzone)
            lookX = 0;

        if (Mathf.Abs(lookY) < ControllerDeadzone)
            lookY = 0;

        RotateCamera(
            -lookX * ControllerSensitivity * dt,
            -lookY * ControllerSensitivity * dt
        );
    }

    private void RotateCamera(float yaw, float pitch)
    {
        // Horizontal rotation belongs to CameraRig.
        Vector3 rigRotation = Rotation;
        rigRotation.Y += yaw;
        Rotation = rigRotation;

        // Vertical rotation belongs to SpringArm.
        _pitch = Mathf.Clamp(
            _pitch + pitch,
            Mathf.DegToRad(MinPitch),
            Mathf.DegToRad(MaxPitch)
        );

        Vector3 armRotation = SpringArm.Rotation;
        armRotation.X = _pitch;
        SpringArm.Rotation = armRotation;
    }
}