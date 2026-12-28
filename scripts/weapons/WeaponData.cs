using Godot;

[GlobalClass]
public partial class WeaponData : Resource
{
    [ExportGroup("General")]
    [Export] public string WeaponName = "New Weapon";

    [ExportGroup("Firing")]
    [Export] public FireMode Mode = FireMode.Projectile;
    [Export] public float Damage = 20.0f;
    [Export] public float FireRate = 5.0f;
    [Export] public bool Automatic = false;

    [ExportGroup("Ammunition")]
    [Export] public int MagazineSize = 12;
    [Export] public int StartingReserveAmmo = 60;
    [Export] public float ReloadTime = 1.5f;

    [ExportGroup("Projectile")]
    [Export] public float ProjectileSpeed = 40.0f;
    [Export] public float ProjectileLifetime = 5.0f;
}