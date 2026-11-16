using TaleWorlds.Core;

namespace NoMoreStuckProjectilesRedux.Core;

// How many projectiles of one weapon class may stick. -1 = weapon class not managed by the mod (always sticks).
internal static class ProjectileLimits
{
    internal const int Unmanaged = -1;

    internal static int GetCharacterLimit(WeaponClass weaponClass) => weaponClass switch
    {
        WeaponClass.Arrow => ModSettings.ArrowLimit,
        WeaponClass.Bolt => ModSettings.BoltLimit,
        WeaponClass.ThrowingAxe => ModSettings.ThrowingAxeLimit,
        WeaponClass.ThrowingKnife => ModSettings.ThrowingKnifeLimit,
        WeaponClass.Javelin => ModSettings.JavelinLimit,
        _ => Unmanaged
    };

    internal static int GetShieldLimit(WeaponClass weaponClass) => weaponClass switch
    {
        WeaponClass.Arrow => ModSettings.ShieldArrowLimit,
        WeaponClass.Bolt => ModSettings.ShieldBoltLimit,
        WeaponClass.ThrowingAxe => ModSettings.ShieldThrowingAxeLimit,
        WeaponClass.ThrowingKnife => ModSettings.ShieldThrowingKnifeLimit,
        WeaponClass.Javelin => ModSettings.ShieldJavelinLimit,
        _ => Unmanaged
    };
}
