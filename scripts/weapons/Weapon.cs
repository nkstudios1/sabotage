using Godot;

public partial class Weapon : Node3D
{
    [ExportGroup("Configuration")]
    [Export] public WeaponData Data = null!;

    [ExportGroup("References")]
    [Export] public Node3D Muzzle = null!;

    private int _currentAmmo;
    private int _reserveAmmo;

    private double _fireCooldown;
    private double _reloadTimer;

    private bool _isReloading;

    public override void _Ready()
    {
        if (Data == null)
        {
            GD.PushError("WeaponData has not been assigned.");
            return;
        }

        _currentAmmo = Data.MagazineSize;
        _reserveAmmo = Data.StartingReserveAmmo;
    }

    public override void _Process(double delta)
    {
        if (Data == null)
            return;

        if (_fireCooldown > 0)
            _fireCooldown -= delta;

        if (_isReloading)
        {
            _reloadTimer -= delta;

            if (_reloadTimer <= 0)
                FinishReload();
        }
    }

    public void TryFire()
    {
        if (Data == null || _isReloading)
            return;

        if (_fireCooldown > 0)
            return;

        if (_currentAmmo <= 0)
        {
            GD.Print("Magazine empty.");
            return;
        }

        Fire();

        _currentAmmo--;

        _fireCooldown = 1.0 / Mathf.Max(Data.FireRate, 0.01f);
    }

    private void Fire()
    {
        GD.Print($"{Data.WeaponName} fired!");

        if (Data.Mode == FireMode.Hitscan)
        {
            FireHitscan();
        }
        else
        {
            FireProjectile();
        }
    }

    private void FireHitscan()
    {
        // Hitscan implementation comes later.
        GD.Print("Hitscan shot.");
    }

    private void FireProjectile()
    {
        // Projectile implementation comes later.
        GD.Print("Projectile shot.");
    }

    public void StartReload()
    {
        if (Data == null || _isReloading)
            return;

        if (_currentAmmo >= Data.MagazineSize)
            return;

        if (_reserveAmmo <= 0)
            return;

        _isReloading = true;
        _reloadTimer = Data.ReloadTime;

        GD.Print("Reloading...");
    }

    private void FinishReload()
    {
        int neededAmmo = Data.MagazineSize - _currentAmmo;

        int transferredAmmo = Mathf.Min(
            neededAmmo,
            _reserveAmmo
        );

        _currentAmmo += transferredAmmo;
        _reserveAmmo -= transferredAmmo;

        _isReloading = false;

        GD.Print("Reload complete.");
    }

    public int GetCurrentAmmo() => _currentAmmo;

    public int GetReserveAmmo() => _reserveAmmo;

    public bool IsReloading() => _isReloading;
}