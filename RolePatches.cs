using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace tinygrox.RimWorldMods.ModPrecepts;

[HarmonyPatch]
public class RolePatches
{
    #region 1. 添加能力

    // 能力 Gizmo
    [HarmonyPatch(typeof(Pawn_AbilityTracker), nameof(Pawn_AbilityTracker.AllAbilitiesForReading), MethodType.Getter)]
    [HarmonyPostfix]
    public static void AddAbilities(Pawn_AbilityTracker __instance, ref List<Ability> __result)
    {
        Pawn pawn = __instance.pawn;
        if (!Utilities.IsTargetRole(pawn, out PreceptDef precept)) return;

        foreach (AbilityDef abilityDef in precept.grantedAbilities)
        {
            if (__result.Any(a => a.def == abilityDef)) continue;

            __result.Add(AbilityUtility.MakeAbility(abilityDef, pawn, pawn.Ideo.GetRole(pawn)));
        }
    }

    #endregion

    #region 2. RoleEffects 

    // RoleEffects
    [HarmonyPatch(typeof(StatWorker), nameof(StatWorker.FinalizeValue))]
    [HarmonyPrefix]
    public static void AddRoleEffects(StatWorker __instance, StatRequest req, StatDef ___stat, ref float val)
    {
        if (req.Thing is not Pawn pawn) return;
        if (!Utilities.IsTargetRole(pawn, out PreceptDef precept)) return;

        if (precept.roleEffects.NullOrEmpty()) return;

        foreach (RoleEffect effect in precept.roleEffects)
        {
            if (effect is RoleEffect_PawnStatOffset offset && offset.statDef == ___stat)
            {
                val += offset.modifier;
            }
        }

        foreach (RoleEffect effect in precept.roleEffects)
        {
            if (effect is RoleEffect_PawnStatFactor factor && factor.statDef == ___stat)
            {
                val *= factor.modifier;
            }
        }
    }

    #endregion

    #region 3. 品质
    
    // 建造品质修正
    [HarmonyPatch(typeof(QualityUtility), nameof(QualityUtility.GenerateQualityCreatedByPawn),
        new[] { typeof(Pawn), typeof(SkillDef), typeof(bool) })]
    [HarmonyPostfix]
    public static void AddProductionQualityOffset(Pawn pawn, ref QualityCategory __result)
    {
        if (!Utilities.IsTargetRole(pawn, out PreceptDef precept)) return;
        Precept_Role role = pawn.Ideo.GetRole(pawn);
        RoleEffect roleEffect = precept.roleEffects.FirstOrDefault(eff => eff is RoleEffect_ProductionQualityOffset);

        __result = (QualityCategory)Mathf.Min(
            (int)(__result + (byte)((RoleEffect_ProductionQualityOffset)roleEffect).offset), 6);
    }

    #endregion
    
    #region 4. 禁用工作
    
    // 禁用工作
    [HarmonyPatch(typeof(Pawn), nameof(Pawn.CombinedDisabledWorkTags), MethodType.Getter)]
    [HarmonyPostfix]
    public static void AddDisabledWorkTags(Pawn __instance, ref WorkTags __result)
    {
        if (!Utilities.IsTargetRole(__instance, out PreceptDef precept)) return;

        __result |= precept.roleDisabledWorkTags;
    }

    [HarmonyPatch(typeof(Pawn), nameof(Pawn.GetDisabledWorkTypes), new[] { typeof(bool) })]
    [HarmonyPostfix]
    public static void AddWorkTypeDisabled(Pawn __instance, bool permanentOnly, ref List<WorkTypeDef> __result)
    {
        if (permanentOnly) return;

        if (!Utilities.IsTargetRole(__instance, out PreceptDef precept)) return;
        // Flag enum
        if (precept.roleDisabledWorkTags == WorkTags.None) return;

        foreach (WorkTypeDef workType in DefDatabase<WorkTypeDef>.AllDefsListForReading)
        {
            if ((precept.roleDisabledWorkTags & workType.workTags) == WorkTags.None) continue;
            if (__result.Contains(workType)) continue;

            __result.Add(workType);
        }
    }

    [HarmonyPatch(typeof(Pawn), nameof(Pawn.GetReasonsForDisabledWorkType))]
    [HarmonyPostfix]
    public static void AddDisabledReason_JobTabs(Pawn __instance, WorkTypeDef workType, Dictionary<WorkTypeDef, List<string>> ___cachedReasonsForDisabledWorkTypes,ref List<string> __result)
    {
        if (!Utilities.IsTargetRole(__instance, out PreceptDef precept)) return;
        
        if(precept.roleDisabledWorkTags == WorkTags.None || workType == null) return;
        
        if ((precept.roleDisabledWorkTags & workType.workTags) == WorkTags.None) return;

        string reason = "WorkDisabledRole".Translate(precept.LabelCap);

        if (!__result.Any(ex => string.Equals(ex, reason, StringComparison.OrdinalIgnoreCase)))
        {
            __result.Add(reason);
        }
    }
    
    [HarmonyPatch(typeof(CharacterCardUtility), "GetWorkTypeDisabledCausedBy")]
    [HarmonyPostfix]
    public static void AddDisabledReason_CharacterCard(Pawn pawn, WorkTags workTag, ref string __result)
    {
        if (!Utilities.IsTargetRole(pawn, out PreceptDef precept)) return;
        if ((precept.roleDisabledWorkTags & workTag) == WorkTags.None) return;

        __result += "IncapableOfTooltipRole".Translate() + ": " + precept.LabelCap + "\n";
    }
    // 正常改革时
    [HarmonyPatch(typeof(IdeoDevelopmentUtility), nameof(IdeoDevelopmentUtility.ApplyChangesToIdeo))]
    [HarmonyPostfix]
    public static void NotifyWorkDisablesChanged(Ideo ideo)
    {
        foreach (Map map in Find.Maps)
        {
            foreach (Pawn pawn in map.mapPawns.AllPawns)
            {
                if (pawn.Ideo == ideo)
                {
                    pawn.Notify_DisabledWorkTypesChanged();
                    pawn.abilities?.Notify_TemporaryAbilitiesChanged();
                }
            }
        }
    }
    // 开发者删改时
    [HarmonyPatch(typeof(Ideo), nameof(Ideo.RemovePrecept))]
    [HarmonyPostfix]
    public static void NotifyWorkDisablesChanged_Dev(Ideo __instance, Precept precept)
    {
        if (!precept.def.HasModExtension<RoleAugmentExtension>()) return;

        foreach (Map map in Find.Maps)
        {
            foreach (Pawn pawn in map.mapPawns.AllPawns)
            {
                if (pawn.Ideo == __instance)
                {
                    pawn.Notify_DisabledWorkTypesChanged();
                    pawn.abilities?.Notify_TemporaryAbilitiesChanged();
                }
            }
        }
    }
    #endregion

    #region 灵媒Patch
    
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
    
    #endregion
}
