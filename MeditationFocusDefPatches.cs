using HarmonyLib;
using RimWorld;
using Verse;

namespace tinygrox.RimWorldMods.ModPrecepts;

[HarmonyPatch]
public class MeditationFocusDefPatches
{
    [HarmonyPostfix]
    [HarmonyPatch(typeof(MeditationFocusDef), nameof(MeditationFocusDef.CanPawnUse), new[] { typeof(Pawn) })]
    public static void CanPawnUse(MeditationFocusDef __instance, Pawn p, ref bool __result)
    {
        if (__result) return;
        if (__instance != MeditationFocusDefOf.Natural) return;
        if (p?.Ideo == null) return;
        if (p.Ideo.HasPrecept(ModDefOf.NaturalMediumLinking))
        {
            __result = true;
        }
    }
}
