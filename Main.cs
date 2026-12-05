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
    private static readonly AccessTools.FieldRef<StatWorker, StatDef> StatField = AccessTools.FieldRefAccess<StatWorker, StatDef>("stat");

    public static bool IsTargetRole(Pawn pawn, out PreceptDef preceptDef)
    {
        preceptDef = null;

        if (pawn?.Ideo == null) return false;

        Precept_Role pawnRole = pawn.Ideo.GetRole(pawn);
        if (pawnRole == null) return false;

        return TryGetAugmentPrecept(pawn.Ideo, pawnRole.def, out preceptDef);
    }

    public static bool TryGetAugmentPrecept(Ideo ideo, PreceptDef roleDef, out PreceptDef preceptDef)
    {
        foreach (Precept precept in ideo.PreceptsListForReading)
        {
            if (precept.def.GetModExtension<RoleAugmentExtension>() is { } ext && ext.targetRoleDef == roleDef)
            {
                preceptDef = precept.def;
                return true;
            }
        }

        preceptDef = null;
        return false;
    }
    
    public static float AddBaseOffset(float value, StatWorker worker, StatRequest req)
    {
        if (req.Thing is not Pawn pawn || !IsTargetRole(pawn, out PreceptDef precept)) return value;

        StatDef stat = StatField(worker);
        foreach (RoleEffect effect in precept.roleEffects)
        {
            if (effect is RoleEffect_PawnStatOffset offset && offset.statDef == stat)
            {
                value += offset.modifier;
            }
        }

        return value;
    }
}
