using NoMoreStuckProjectilesRedux.Core;
using NoMoreStuckProjectilesRedux.Data;

namespace NoMoreStuckProjectilesRedux.Mcm;

// Created by McmBridge.Load. Reads the live values, players change them in the middle of a game.
internal sealed class McmSettingsReader : McmBridge
{
    internal override bool HasSettings() => MCMSettings.Instance != null;

    internal override bool OnlyMainHero() => MCMSettings.Instance?.OnlyMainHero ?? ModConfiguration.OnlyMainHeroDefault;

    internal override bool AffectShields() => MCMSettings.Instance?.AffectShields ?? ModConfiguration.AffectShieldsDefault;

    internal override bool FatalHitsAlwaysStick() => MCMSettings.Instance?.FatalHitsAlwaysStick ?? ModConfiguration.FatalHitsAlwaysStickDefault;

    internal override int ArrowLimit() => MCMSettings.Instance?.ArrowLimit ?? ModConfiguration.ArrowLimitDefault;

    internal override int BoltLimit() => MCMSettings.Instance?.BoltLimit ?? ModConfiguration.BoltLimitDefault;

    internal override int ThrowingAxeLimit() => MCMSettings.Instance?.ThrowingAxeLimit ?? ModConfiguration.ThrowingAxeLimitDefault;

    internal override int ThrowingKnifeLimit() => MCMSettings.Instance?.ThrowingKnifeLimit ?? ModConfiguration.ThrowingKnifeLimitDefault;

    internal override int JavelinLimit() => MCMSettings.Instance?.JavelinLimit ?? ModConfiguration.JavelinLimitDefault;

    internal override int ShieldArrowLimit() => MCMSettings.Instance?.ShieldArrowLimit ?? ModConfiguration.ShieldArrowLimitDefault;

    internal override int ShieldBoltLimit() => MCMSettings.Instance?.ShieldBoltLimit ?? ModConfiguration.ShieldBoltLimitDefault;

    internal override int ShieldThrowingAxeLimit() => MCMSettings.Instance?.ShieldThrowingAxeLimit ?? ModConfiguration.ShieldThrowingAxeLimitDefault;

    internal override int ShieldThrowingKnifeLimit() => MCMSettings.Instance?.ShieldThrowingKnifeLimit ?? ModConfiguration.ShieldThrowingKnifeLimitDefault;

    internal override int ShieldJavelinLimit() => MCMSettings.Instance?.ShieldJavelinLimit ?? ModConfiguration.ShieldJavelinLimitDefault;

    internal override bool LoggingEnabled() => MCMSettings.Instance?.LoggingEnabled ?? ModConfiguration.LoggingEnabledDefault;
}
