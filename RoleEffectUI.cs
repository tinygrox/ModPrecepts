using System.Reflection;
using System.Text;
using HarmonyLib;
using RimWorld;
using Verse;

namespace tinygrox.RimWorldMods.ModPrecepts;

[HarmonyPatch(typeof(StatWorker), nameof(StatWorker.GetOffsetsAndFactorsExplanation))]
public static class RoleEffectExplanation
{
    [HarmonyInfix(typeof(PreceptDef), nameof(PreceptDef.roleEffects), InnerTargetKind.FieldRead, Positions = new[] { 1 })]
    [HarmonyPostfix]
    public static void AddStatExplanation([HarmonyOuter] StatRequest req, [HarmonyOuter] StatDef ___stat, [HarmonyOuter] StringBuilder sb, [HarmonyOuter] string whitespace)
    {
        if (req.Thing is not Pawn pawn || !Utilities.IsTargetRole(pawn, out PreceptDef precept)) return;

        Precept_Role role = pawn.Ideo.GetRole(pawn);
        foreach (RoleEffect effect in precept.roleEffects)
        {
            if (effect is RoleEffect_PawnStatOffset offset && offset.statDef == ___stat) sb.AppendLine(whitespace + role.LabelCap + ": " + ___stat.ValueToString(offset.modifier, ToStringNumberSense.Offset, false));
            else if (effect is RoleEffect_PawnStatFactor factor && factor.statDef == ___stat) sb.AppendLine(whitespace + role.LabelCap + ": " + ___stat.ValueToString(factor.modifier, ToStringNumberSense.Factor, false));
        }
    }
}

[HarmonyPatch(typeof(Precept_Role), nameof(Precept_Role.GetTip))]
public static class RoleEffectTip
{
    private static readonly FieldInfo tmpCompsDesc = AccessTools.Field(typeof(Precept), "tmpCompsDesc");

    [HarmonyInfix(typeof(Precept_Role), nameof(Precept_Role.AllApparelRequirementLabels), typeof(Gender), typeof(Pawn))]
    [HarmonyPostfix]
    public static void AddRoleTipEffects(Precept_Role __instance)
    {
        if (!Utilities.TryGetAugmentPrecept(__instance.ideo, __instance.def, out PreceptDef precept)) return;

        StringBuilder sb = (StringBuilder)tmpCompsDesc.GetValue(null);
        if (__instance.def.roleEffects.NullOrEmpty())
        {
            sb.AppendLine();
            sb.AppendInNewLine("RoleEffectsLabel".Translate().Resolve().Colorize(ColoredText.TipSectionTitleColor) + ":");
        }
        foreach (RoleEffect effect in precept.roleEffects) sb.AppendInNewLine("  - " + effect.Label(null, __instance));
    }
}
