using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;
using NoMoreStuckProjectilesRedux.Core;
using NoMoreStuckProjectilesRedux.Data;

namespace NoMoreStuckProjectilesRedux.Mcm;

// Compiled into NoMoreStuckProjectilesRedux.MCM.dll (Mcm.targets), which is loaded only when MCM is active. MCM types belong only in this folder.
internal class MCMSettings : AttributeGlobalSettings<MCMSettings>
{
    // Released Id and save format: changing either resets every player's saved settings.
    private const string SettingsId = ModInfo.ModuleId;
    private const string SaveFormat = "json";
    private const string WholeNumberFormat = "0";

    public override string Id => SettingsId;

    public override string DisplayName => Texts.ModName.ToString();

    public override string FolderName => ModInfo.ModuleId;

    public override string FormatType => SaveFormat;

    [SettingPropertyBool(Texts.Ids.OnlyMainHero, Order = 0, RequireRestart = false, HintText = Texts.Ids.OnlyMainHeroHint)]
    [SettingPropertyGroup(Texts.Ids.GroupGeneral, GroupOrder = 0)]
    public bool OnlyMainHero { get; set; } = ModConfiguration.OnlyMainHeroDefault;

    [SettingPropertyBool(Texts.Ids.AffectShields, Order = 1, RequireRestart = false, HintText = Texts.Ids.AffectShieldsHint)]
    [SettingPropertyGroup(Texts.Ids.GroupGeneral, GroupOrder = 0)]
    public bool AffectShields { get; set; } = ModConfiguration.AffectShieldsDefault;

    [SettingPropertyBool(Texts.Ids.FatalHitsAlwaysStick, Order = 2, RequireRestart = false, HintText = Texts.Ids.FatalHitsAlwaysStickHint)]
    [SettingPropertyGroup(Texts.Ids.GroupGeneral, GroupOrder = 0)]
    public bool FatalHitsAlwaysStick { get; set; } = ModConfiguration.FatalHitsAlwaysStickDefault;

    [SettingPropertyInteger(Texts.Ids.ArrowLimit, ModConfiguration.ProjectileLimitMin, ModConfiguration.ProjectileLimitMax, WholeNumberFormat, Order = 0, RequireRestart = false, HintText = Texts.Ids.ArrowLimitHint)]
    [SettingPropertyGroup(Texts.Ids.GroupCharacterLimits, GroupOrder = 1)]
    public int ArrowLimit { get; set; } = ModConfiguration.ArrowLimitDefault;

    [SettingPropertyInteger(Texts.Ids.BoltLimit, ModConfiguration.ProjectileLimitMin, ModConfiguration.ProjectileLimitMax, WholeNumberFormat, Order = 1, RequireRestart = false, HintText = Texts.Ids.BoltLimitHint)]
    [SettingPropertyGroup(Texts.Ids.GroupCharacterLimits, GroupOrder = 1)]
    public int BoltLimit { get; set; } = ModConfiguration.BoltLimitDefault;

    [SettingPropertyInteger(Texts.Ids.ThrowingAxeLimit, ModConfiguration.ProjectileLimitMin, ModConfiguration.ProjectileLimitMax, WholeNumberFormat, Order = 2, RequireRestart = false, HintText = Texts.Ids.ThrowingAxeLimitHint)]
    [SettingPropertyGroup(Texts.Ids.GroupCharacterLimits, GroupOrder = 1)]
    public int ThrowingAxeLimit { get; set; } = ModConfiguration.ThrowingAxeLimitDefault;

    [SettingPropertyInteger(Texts.Ids.ThrowingKnifeLimit, ModConfiguration.ProjectileLimitMin, ModConfiguration.ProjectileLimitMax, WholeNumberFormat, Order = 3, RequireRestart = false, HintText = Texts.Ids.ThrowingKnifeLimitHint)]
    [SettingPropertyGroup(Texts.Ids.GroupCharacterLimits, GroupOrder = 1)]
    public int ThrowingKnifeLimit { get; set; } = ModConfiguration.ThrowingKnifeLimitDefault;

    [SettingPropertyInteger(Texts.Ids.JavelinLimit, ModConfiguration.ProjectileLimitMin, ModConfiguration.ProjectileLimitMax, WholeNumberFormat, Order = 4, RequireRestart = false, HintText = Texts.Ids.JavelinLimitHint)]
    [SettingPropertyGroup(Texts.Ids.GroupCharacterLimits, GroupOrder = 1)]
    public int JavelinLimit { get; set; } = ModConfiguration.JavelinLimitDefault;

    [SettingPropertyInteger(Texts.Ids.ShieldArrowLimit, ModConfiguration.ProjectileLimitMin, ModConfiguration.ProjectileLimitMax, WholeNumberFormat, Order = 0, RequireRestart = false, HintText = Texts.Ids.ShieldArrowLimitHint)]
    [SettingPropertyGroup(Texts.Ids.GroupShieldLimits, GroupOrder = 2)]
    public int ShieldArrowLimit { get; set; } = ModConfiguration.ShieldArrowLimitDefault;

    [SettingPropertyInteger(Texts.Ids.ShieldBoltLimit, ModConfiguration.ProjectileLimitMin, ModConfiguration.ProjectileLimitMax, WholeNumberFormat, Order = 1, RequireRestart = false, HintText = Texts.Ids.ShieldBoltLimitHint)]
    [SettingPropertyGroup(Texts.Ids.GroupShieldLimits, GroupOrder = 2)]
    public int ShieldBoltLimit { get; set; } = ModConfiguration.ShieldBoltLimitDefault;

    [SettingPropertyInteger(Texts.Ids.ShieldThrowingAxeLimit, ModConfiguration.ProjectileLimitMin, ModConfiguration.ProjectileLimitMax, WholeNumberFormat, Order = 2, RequireRestart = false, HintText = Texts.Ids.ShieldThrowingAxeLimitHint)]
    [SettingPropertyGroup(Texts.Ids.GroupShieldLimits, GroupOrder = 2)]
    public int ShieldThrowingAxeLimit { get; set; } = ModConfiguration.ShieldThrowingAxeLimitDefault;

    [SettingPropertyInteger(Texts.Ids.ShieldThrowingKnifeLimit, ModConfiguration.ProjectileLimitMin, ModConfiguration.ProjectileLimitMax, WholeNumberFormat, Order = 3, RequireRestart = false, HintText = Texts.Ids.ShieldThrowingKnifeLimitHint)]
    [SettingPropertyGroup(Texts.Ids.GroupShieldLimits, GroupOrder = 2)]
    public int ShieldThrowingKnifeLimit { get; set; } = ModConfiguration.ShieldThrowingKnifeLimitDefault;

    [SettingPropertyInteger(Texts.Ids.ShieldJavelinLimit, ModConfiguration.ProjectileLimitMin, ModConfiguration.ProjectileLimitMax, WholeNumberFormat, Order = 4, RequireRestart = false, HintText = Texts.Ids.ShieldJavelinLimitHint)]
    [SettingPropertyGroup(Texts.Ids.GroupShieldLimits, GroupOrder = 2)]
    public int ShieldJavelinLimit { get; set; } = ModConfiguration.ShieldJavelinLimitDefault;

    // "Technical settings" is always the last group and "Logging for debugging" its last entry.
    [SettingPropertyBool(Texts.Ids.LoggingEnabled, Order = 0, RequireRestart = false, HintText = Texts.Ids.LoggingEnabledHint)]
    [SettingPropertyGroup(Texts.Ids.GroupTechnical, GroupOrder = 3)]
    public bool LoggingEnabled { get; set; } = ModConfiguration.LoggingEnabledDefault;
}
