using TaleWorlds.Localization;

namespace NoMoreStuckProjectilesRedux.Core;

internal static class Texts
{
    #region Settings
    public static readonly TextObject ModName = new(Ids.ModName);
    #endregion

    internal static class Ids
    {
        #region Settings
        public const string ModName = "{=NMSPR_kr9HKW2}No More Stuck Projectiles Redux";
        public const string GroupGeneral = "{=NMSPR_rTAJfN7}General";
        public const string OnlyMainHero = "{=NMSPR_xcxM2hk}Only Affect Main Hero";
        public const string OnlyMainHeroHint = "{=NMSPR_7qqI0ne}If enabled, only the player character (and their shield) is affected. If disabled, the limits apply to every agent in the mission. [Default: false]";
        public const string AffectShields = "{=NMSPR_4yOY56o}Affect Shields";
        public const string AffectShieldsHint = "{=NMSPR_HDQFzqs}Also apply limits to projectiles sticking into shields. [Default: true]";
        public const string FatalHitsAlwaysStick = "{=NMSPR_saaDukV}Fatal Hits Always Stick";
        public const string FatalHitsAlwaysStickHint = "{=NMSPR_sugoFU1}A projectile that kills an agent will always stick, regardless of limits. [Default: true]";
        public const string GroupCharacterLimits = "{=NMSPR_yq6iVCZ}Character Limits";
        public const string ArrowLimit = "{=NMSPR_qpTO6Gg}Arrow Limit";
        public const string ArrowLimitHint = "{=NMSPR_QEeYHMT}Maximum number of arrows that can stick to a character. [Default: 20]";
        public const string BoltLimit = "{=NMSPR_8cC6uYn}Bolt Limit";
        public const string BoltLimitHint = "{=NMSPR_YKKUiXJ}Maximum number of bolts that can stick to a character. [Default: 20]";
        public const string ThrowingAxeLimit = "{=NMSPR_pZsYpC2}Throwing Axe Limit";
        public const string ThrowingAxeLimitHint = "{=NMSPR_MH88aiu}Maximum number of throwing axes that can stick to a character. [Default: 0]";
        public const string ThrowingKnifeLimit = "{=NMSPR_cxixaO8}Throwing Knife Limit";
        public const string ThrowingKnifeLimitHint = "{=NMSPR_QoEiO3j}Maximum number of throwing knives that can stick to a character. [Default: 20]";
        public const string JavelinLimit = "{=NMSPR_4MYi200}Javelin Limit";
        public const string JavelinLimitHint = "{=NMSPR_TYMoHnC}Maximum number of javelins that can stick to a character. [Default: 0]";
        public const string GroupShieldLimits = "{=NMSPR_zz06NDH}Shield Limits";
        public const string ShieldArrowLimit = "{=NMSPR_DoBTXoR}Shield Arrow Limit";
        public const string ShieldArrowLimitHint = "{=NMSPR_JjTT5lI}Maximum number of arrows that can stick to a shield. [Default: 20]";
        public const string ShieldBoltLimit = "{=NMSPR_wxARRnl}Shield Bolt Limit";
        public const string ShieldBoltLimitHint = "{=NMSPR_YIq5hgC}Maximum number of bolts that can stick to a shield. [Default: 20]";
        public const string ShieldThrowingAxeLimit = "{=NMSPR_2z7Jqvh}Shield Throwing Axe Limit";
        public const string ShieldThrowingAxeLimitHint = "{=NMSPR_IWPvJli}Maximum number of throwing axes that can stick to a shield. [Default: 20]";
        public const string ShieldThrowingKnifeLimit = "{=NMSPR_fMBc3oV}Shield Throwing Knife Limit";
        public const string ShieldThrowingKnifeLimitHint = "{=NMSPR_ssa2g0T}Maximum number of throwing knives that can stick to a shield. [Default: 20]";
        public const string ShieldJavelinLimit = "{=NMSPR_6aV2c4F}Shield Javelin Limit";
        public const string ShieldJavelinLimitHint = "{=NMSPR_Yu2sfGw}Maximum number of javelins that can stick to a shield. [Default: 0]";
        public const string GroupTechnical = "{=NMSPR_aC1wL4D}Technical settings";
        public const string LoggingEnabled = "{=NMSPR_xEM5QLs}Logging for debugging";
        public const string LoggingEnabledHint = "{=NMSPR_E4vX840}Logging for debugging (English only). [Default: disabled]";
        #endregion
    }
}
