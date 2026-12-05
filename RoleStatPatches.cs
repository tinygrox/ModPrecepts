using HarmonyLib;
using RimWorld;
using Verse;

namespace tinygrox.RimWorldMods.ModPrecepts;

[HarmonyPatch(typeof(StatWorker), nameof(StatWorker.GetValueUnfinalized))]
public static class RoleStatPatches
{
    [HarmonyInfix(typeof(StatWorker), nameof(StatWorker.GetBaseValueFor), typeof(StatRequest))]
    [HarmonyPostfix]
    public static void AddRoleOffsetsToBase(ref float __result, StatWorker __instance, StatRequest request)
    {
        __result = Utilities.AddBaseOffset(__result, __instance, request);
    }
    
    [HarmonyPatch(typeof(StatWorker), nameof(StatWorker.FinalizeValue))]
    [HarmonyPrefix]
    public static void AddRoleEffects(StatWorker __instance, StatRequest req, StatDef ___stat, ref float val)
    {
        if (req.Thing is not Pawn pawn)
            return;
        
        if (!Utilities.IsTargetRole(pawn, out PreceptDef precept))
            return;

        if (precept.roleEffects.NullOrEmpty())
            return;

        foreach (RoleEffect effect in precept.roleEffects)
        {
            if (effect is RoleEffect_PawnStatFactor factor && factor.statDef == ___stat)
            {
                val *= factor.modifier;
            }
        }
    }
}
