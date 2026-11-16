using HarmonyLib;
using NoMoreStuckProjectilesRedux.Core;
using NoMoreStuckProjectilesRedux.Patches;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace NoMoreStuckProjectilesRedux;

public class SubModule : MBSubModuleBase
{
    private Harmony? _harmony;
    private bool _patched;

    // Every game (campaign and custom battle): the mod works in any mission.
    protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
    {
        base.OnGameStart(game, gameStarterObject);
        ModSettings.Reload();
    }

    // Patched here, not in OnSubModuleLoad: patching that early made projectiles look like meat since game 1.3.0.
    protected override void OnBeforeInitialModuleScreenSetAsRoot()
    {
        base.OnBeforeInitialModuleScreenSetAsRoot();

        if (_patched) return;

        _harmony = new Harmony(ModInfo.HarmonyId);
        // Assembly passed explicitly: the no-argument PatchAll() takes it from the call stack, which under the
        // module loader can be the loader's assembly, so no patch would be applied.
        _harmony.PatchAll(typeof(SubModule).Assembly);
        _patched = true;
        MissionPatch.LogMissingMembers();
    }

    protected override void OnSubModuleUnloaded()
    {
        base.OnSubModuleUnloaded();

        if (!_patched) return;

        _harmony?.UnpatchAll(ModInfo.HarmonyId);
        _harmony = null;
        _patched = false;
    }
}
