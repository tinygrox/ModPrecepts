using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace tinygrox.RimWorldMods.ModPrecepts;

[StaticConstructorOnStartup]
public class Main
{
    private static Harmony _harmony = new Harmony("tinygrox.RimWorldMods.ModPrecepts");

    static Main()
    {
        _harmony.PatchAll(Assembly.GetExecutingAssembly());
    }
}

public static class Utilities
{
    public static bool IsCraftLeader(Pawn pawn)
    {
        if (pawn.Ideo == null) return false;

        if (!pawn.Ideo.HasPrecept(ModDefOf.IdeoRole_CraftLeader_Enabled))
        {
            return false;
        }

        return pawn.Ideo.GetRole(pawn)?.def == PreceptDefOf.IdeoRole_Leader;
    }
}
