using CombatExtended.CombatExtended.Jobs.Utils;
using HarmonyLib;
using Verse;

namespace BDsPlasmaWeapon
{
    [StaticConstructorOnStartup]
    public static class HarmonyPatches
    {
        static HarmonyPatches()
        {
            new Harmony("BDsPlasmaWeaponCE").PatchAll(typeof(HarmonyPatches).Assembly);
        }
    }

    [HarmonyPatch(typeof(JobGiverUtils_Reload), nameof(JobGiverUtils_Reload.CanReload))]
    public static class Patch_CanReload
    {
        public static void Postfix(Thing thing, ref bool __result)
        {
            if (!__result)
            {
                return;
            }
            CompTurretPipedDualMode comp = thing.TryGetComp<CompTurretPipedDualMode>();
            if (comp != null && comp.BlocksHandReload)
            {
                __result = false;
            }
        }
    }
}
