using System;

namespace NoMoreStuckProjectilesRedux.Data;

// Shape of ModConfiguration.xml and the only place where defaults and ranges live (MCMSettings uses them too).
public class ModConfiguration
{
    public const bool OnlyMainHeroDefault = false;
    public const bool AffectShieldsDefault = true;
    public const bool FatalHitsAlwaysStickDefault = true;

    // Range shared by every projectile limit (body and shield).
    public const int ProjectileLimitMin = 0;
    public const int ProjectileLimitMax = 20;

    public const int ArrowLimitDefault = 20;
    public const int BoltLimitDefault = 20;
    public const int ThrowingAxeLimitDefault = 0;
    public const int ThrowingKnifeLimitDefault = 20;
    public const int JavelinLimitDefault = 0;

    public const int ShieldArrowLimitDefault = 20;
    public const int ShieldBoltLimitDefault = 20;
    public const int ShieldThrowingAxeLimitDefault = 20;
    public const int ShieldThrowingKnifeLimitDefault = 20;
    public const int ShieldJavelinLimitDefault = 0;

    public const bool LoggingEnabledDefault = false;

    public GeneralSection General { get; set; } = new();

    public CharacterLimitsSection CharacterLimits { get; set; } = new();

    public ShieldLimitsSection ShieldLimits { get; set; } = new();

    // Always the last section.
    public TechnicalSettingsSection TechnicalSettings { get; set; } = new();

    internal void Clamp()
    {
        CharacterLimits.ArrowLimit = ClampLimit(CharacterLimits.ArrowLimit);
        CharacterLimits.BoltLimit = ClampLimit(CharacterLimits.BoltLimit);
        CharacterLimits.ThrowingAxeLimit = ClampLimit(CharacterLimits.ThrowingAxeLimit);
        CharacterLimits.ThrowingKnifeLimit = ClampLimit(CharacterLimits.ThrowingKnifeLimit);
        CharacterLimits.JavelinLimit = ClampLimit(CharacterLimits.JavelinLimit);

        ShieldLimits.ShieldArrowLimit = ClampLimit(ShieldLimits.ShieldArrowLimit);
        ShieldLimits.ShieldBoltLimit = ClampLimit(ShieldLimits.ShieldBoltLimit);
        ShieldLimits.ShieldThrowingAxeLimit = ClampLimit(ShieldLimits.ShieldThrowingAxeLimit);
        ShieldLimits.ShieldThrowingKnifeLimit = ClampLimit(ShieldLimits.ShieldThrowingKnifeLimit);
        ShieldLimits.ShieldJavelinLimit = ClampLimit(ShieldLimits.ShieldJavelinLimit);
    }

    private static int ClampLimit(int value) => Math.Min(Math.Max(value, ProjectileLimitMin), ProjectileLimitMax);

    public class GeneralSection
    {
        public bool OnlyMainHero { get; set; } = OnlyMainHeroDefault;
        public bool AffectShields { get; set; } = AffectShieldsDefault;
        public bool FatalHitsAlwaysStick { get; set; } = FatalHitsAlwaysStickDefault;
    }

    public class CharacterLimitsSection
    {
        public int ArrowLimit { get; set; } = ArrowLimitDefault;
        public int BoltLimit { get; set; } = BoltLimitDefault;
        public int ThrowingAxeLimit { get; set; } = ThrowingAxeLimitDefault;
        public int ThrowingKnifeLimit { get; set; } = ThrowingKnifeLimitDefault;
        public int JavelinLimit { get; set; } = JavelinLimitDefault;
    }

    public class ShieldLimitsSection
    {
        public int ShieldArrowLimit { get; set; } = ShieldArrowLimitDefault;
        public int ShieldBoltLimit { get; set; } = ShieldBoltLimitDefault;
        public int ShieldThrowingAxeLimit { get; set; } = ShieldThrowingAxeLimitDefault;
        public int ShieldThrowingKnifeLimit { get; set; } = ShieldThrowingKnifeLimitDefault;
        public int ShieldJavelinLimit { get; set; } = ShieldJavelinLimitDefault;
    }

    public class TechnicalSettingsSection
    {
        // Always the last entry.
        public bool LoggingEnabled { get; set; } = LoggingEnabledDefault;
    }
}
