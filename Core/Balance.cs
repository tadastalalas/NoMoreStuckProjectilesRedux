namespace NoMoreStuckProjectilesRedux.Core;

// Gameplay numbers (not player settings). Values = the mod's released behavior.
internal static class Balance
{
    // A projectile that is not allowed to stick bounces off with its flight velocity multiplied by this.
    internal const float BounceBackVelocityFactor = 0.25f;
}
