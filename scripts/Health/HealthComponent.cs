using Godot;

public partial class HealthComponent : Node
{
    [Signal]
    public delegate void HealthChangedEventHandler(
        float currentHealth,
        float maxHealth
    );

    [Signal]
    public delegate void DamagedEventHandler(
        float amount,
        Node3D source
    );

    [Signal]
    public delegate void HealedEventHandler(float amount);

    [Signal]
    public delegate void DiedEventHandler();

    [ExportGroup("Configuration")]
    [Export] public HealthData Data = null!;

    private float _currentHealth;
    private double _regenerationTimer;

    private bool _isDead;

    public float CurrentHealth => _currentHealth;

    public float MaxHealth => Data?.MaxHealth ?? 0;

    public bool IsDead => _isDead;

    public override void _Ready()
    {
        if (Data == null)
        {
            GD.PushError("HealthData has not been assigned.");
            SetProcess(false);
            return;
        }

        _currentHealth = Data.MaxHealth;
        EmitSignal(SignalName.HealthChanged, _currentHealth, MaxHealth);
    }

    public override void _Process(double delta)
    {
        if (Data == null || _isDead || !Data.CanRegenerate)
            return;

        if (_regenerationTimer > 0)
        {
            _regenerationTimer -= delta;
            return;
        }

        if (_currentHealth < MaxHealth)
        {
            Heal(Data.RegenerationRate * (float)delta);
        }
    }

    public void TakeDamage(DamageInfo damage)
    {
        if (_isDead || Data == null || damage.Amount <= 0)
            return;

        float previousHealth = _currentHealth;

        _currentHealth = Mathf.Max(
            0,
            _currentHealth - damage.Amount
        );

        float actualDamage = previousHealth - _currentHealth;

        _regenerationTimer = Data.RegenerationDelay;

        EmitSignal(
            SignalName.Damaged,
            actualDamage,
            damage.Source
        );

        EmitSignal(
            SignalName.HealthChanged,
            _currentHealth,
            MaxHealth
        );

        if (_currentHealth <= 0)
            Die();
    }

    public void Heal(float amount)
    {
        if (_isDead || Data == null || amount <= 0)
            return;

        float previousHealth = _currentHealth;

        _currentHealth = Mathf.Min(
            MaxHealth,
            _currentHealth + amount
        );

        float actualHealing = _currentHealth - previousHealth;

        if (actualHealing <= 0)
            return;

        EmitSignal(SignalName.Healed, actualHealing);

        EmitSignal(
            SignalName.HealthChanged,
            _currentHealth,
            MaxHealth
        );
    }

    public void RestoreFullHealth()
    {
        if (_isDead || Data == null)
            return;

        Heal(MaxHealth - _currentHealth);
    }

    private void Die()
    {
        if (_isDead)
            return;

        _isDead = true;

        EmitSignal(SignalName.Died);
    }
}