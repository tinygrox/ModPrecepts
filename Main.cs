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
    public static bool IsTargetRole(Pawn pawn, out PreceptDef preceptDef)
    {
        preceptDef = null;
        
        if (pawn.Ideo == null) return false;

        Precept_Role pawnRole = pawn.Ideo.GetRole(pawn);
        if (pawnRole == null) return false;
        
        foreach (Precept precept in pawn.Ideo.PreceptsListForReading)
        {
            if(!precept.def.HasModExtension<RoleAugmentExtension>()) continue;
            
            if (precept.def.GetModExtension<RoleAugmentExtension>().targetRoleDef == pawnRole.def)
            {
                preceptDef = precept.def;
                return true;
            }
        }

        return false;
    }
}
