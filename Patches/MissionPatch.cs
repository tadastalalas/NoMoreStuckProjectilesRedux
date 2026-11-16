using System;
using System.Collections;
using System.Reflection;
using HarmonyLib;
using NoMoreStuckProjectilesRedux.Core;
using NoMoreStuckProjectilesRedux.Diagnostics;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NoMoreStuckProjectilesRedux.Patches;

// NMSPR-FEATURE: projectiles over the per-type stick limit bounce off; projectiles that would vanish drop to the ground | gate: always (limits + OnlyMainHero, AffectShields, FatalHitsAlwaysStick settings) | Prefix: rewrites the collision reaction before vanilla attaches the projectile
[HarmonyPatch(typeof(Mission), nameof(Mission.HandleMissileCollisionReaction))]
internal class MissionPatch
{
    // String-named vanilla members, present in 1.5.7, 1.4.8 and 1.4.7: Mission._missilesDictionary, Mission.Missile, Missile.Weapon, Missile.Entity.
    private const string MissilesDictionaryFieldName = "_missilesDictionary";
    private const string MissileTypeName = "Missile";
    private const string MissileWeaponPropertyName = "Weapon";
    private const string MissileEntityPropertyName = "Entity";

    private static readonly FieldInfo? MissilesDictionaryField = AccessTools.Field(typeof(Mission), MissilesDictionaryFieldName);

    private static readonly Type? MissileType = AccessTools.Inner(typeof(Mission), MissileTypeName);

    private static readonly PropertyInfo? MissileWeaponProperty = MissileType != null ? AccessTools.Property(MissileType, MissileWeaponPropertyName) : null;

    private static readonly PropertyInfo? MissileEntityProperty = MissileType != null ? AccessTools.Property(MissileType, MissileEntityPropertyName) : null;

    // Called once after PatchAll: a missing member silently disables part of the feature, so it is reported.
    internal static void LogMissingMembers()
    {
        if (MissilesDictionaryField == null) NmsprLog.Warn("Mission." + MissilesDictionaryFieldName + " not found. Projectiles that would stick to a character drop off instead.");
        if (MissileType == null) NmsprLog.Warn("Mission." + MissileTypeName + " not found. Projectile limits are disabled.");
        if (MissileType != null && MissileWeaponProperty == null) NmsprLog.Warn("Mission." + MissileTypeName + "." + MissileWeaponPropertyName + " not found. Projectile limits are disabled.");
        if (MissileType != null && MissileEntityProperty == null) NmsprLog.Warn("Mission." + MissileTypeName + "." + MissileEntityPropertyName + " not found. Bounced projectiles keep their attach frame.");
    }

    // Prefix, not Postfix: vanilla attaches or removes the projectile inside this method, so the reaction must be changed before it runs.
    private static void Prefix(Mission __instance,
                               int missileIndex,
                               ref Mission.MissileCollisionReaction collisionReaction,
                               ref MatrixFrame attachLocalFrame,
                               ref bool isAttachedFrameLocal,
                               Agent attachedAgent,
                               bool attachedToShield,
                               ref Vec3 bounceBackVelocity,
                               ref Vec3 bounceBackAngularVelocity)
    {
        if (__instance == null) return;

        if (collisionReaction == Mission.MissileCollisionReaction.BecomeInvisible)
        {
            RewriteToBounce(__instance, missileIndex, ref collisionReaction, ref attachLocalFrame, ref isAttachedFrameLocal, ref bounceBackVelocity, ref bounceBackAngularVelocity);
            return;
        }

        if (collisionReaction != Mission.MissileCollisionReaction.Stick || attachedAgent == null) return;

        if (ModSettings.OnlyMainHero && !attachedAgent.IsMainAgent) return;

        if (ModSettings.FatalHitsAlwaysStick && attachedAgent.Health <= 0f) return;

        if (!TryGetMissile(__instance, missileIndex, out object? missile, out MBMissile? _))
        {
            RewriteToBounce(__instance, missileIndex, ref collisionReaction, ref attachLocalFrame, ref isAttachedFrameLocal, ref bounceBackVelocity, ref bounceBackAngularVelocity);
            return;
        }

        if (MissileWeaponProperty?.GetValue(missile, null) is not MissionWeapon weapon) return;

        WeaponComponentData? usage = weapon.CurrentUsageItem;
        if (usage == null) return;

        WeaponClass projectileType = usage.WeaponClass;
        int limit;

        if (attachedToShield)
        {
            if (!ModSettings.AffectShields) return;
            limit = ProjectileLimits.GetShieldLimit(projectileType);
        }
        else
        {
            limit = ProjectileLimits.GetCharacterLimit(projectileType);
        }

        if (limit == ProjectileLimits.Unmanaged) return;

        int attached = CountAttachedOfClass(attachedAgent, attachedToShield, projectileType);
        if (attached < limit) return;

        if (ModSettings.LoggingEnabled)
            NmsprLog.Debug(projectileType + " bounced off " + (attachedToShield ? "the shield of " : "") + attachedAgent.Name + ": " + attached + " already attached, limit " + limit + ".");

        RewriteToBounce(__instance, missileIndex, ref collisionReaction, ref attachLocalFrame, ref isAttachedFrameLocal, ref bounceBackVelocity, ref bounceBackAngularVelocity);
    }

    private static void RewriteToBounce(Mission mission,
                                        int missileIndex,
                                        ref Mission.MissileCollisionReaction collisionReaction,
                                        ref MatrixFrame attachLocalFrame,
                                        ref bool isAttachedFrameLocal,
                                        ref Vec3 bounceBackVelocity,
                                        ref Vec3 bounceBackAngularVelocity)
    {
        collisionReaction = Mission.MissileCollisionReaction.BounceBack;
        bounceBackAngularVelocity = Vec3.Zero;

        if (!TryGetMissile(mission, missileIndex, out object? missile, out MBMissile? mbMissile))
        {
            bounceBackVelocity = Vec3.Zero;
            return;
        }

        if (MissileEntityProperty?.GetValue(missile, null) is GameEntity entity)
        {
            attachLocalFrame = entity.GetGlobalFrame();
            isAttachedFrameLocal = false;
        }

        bounceBackVelocity = mbMissile != null ? mbMissile.GetVelocity() * Balance.BounceBackVelocityFactor : Vec3.Zero;
    }

    private static bool TryGetMissile(Mission mission, int missileIndex, out object? missile, out MBMissile? mbMissile)
    {
        missile = null;
        mbMissile = null;

        if (MissilesDictionaryField?.GetValue(mission) is not IDictionary missiles || !missiles.Contains(missileIndex)) return false;

        missile = missiles[missileIndex];
        mbMissile = missile as MBMissile;
        return missile != null;
    }

    private static int CountAttachedOfClass(Agent agent, bool onShield, WeaponClass weaponClass)
    {
        int counter = 0;

        if (onShield)
        {
            EquipmentIndex offhand = agent.GetOffhandWieldedItemIndex();
            if (offhand == EquipmentIndex.None) return 0;

            MissionWeapon shield = agent.Equipment[offhand];
            int shieldCount = shield.GetAttachedWeaponsCount();
            for (int i = 0; i < shieldCount; i++)
            {
                if (shield.GetAttachedWeapon(i).CurrentUsageItem?.WeaponClass == weaponClass) counter++;
            }

            return counter;
        }

        int bodyCount = agent.GetAttachedWeaponsCount();
        for (int i = 0; i < bodyCount; i++)
        {
            if (agent.GetAttachedWeapon(i).CurrentUsageItem?.WeaponClass == weaponClass) counter++;
        }

        return counter;
    }
}
