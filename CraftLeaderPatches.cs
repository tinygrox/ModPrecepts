using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace tinygrox.RimWorldMods.ModPrecepts;

[HarmonyPatch]
public class CraftLeaderPatches
{
    [HarmonyPatch(typeof(Pawn_AbilityTracker), nameof(Pawn_AbilityTracker.AllAbilitiesForReading), MethodType.Getter)]
    [HarmonyPostfix]
    public static void AddAbilities(Pawn_AbilityTracker __instance, ref List<Ability> __result)
    {
        Pawn pawn = __instance.pawn;
        if (!Utilities.IsCraftLeader(pawn)) return;
        
        PreceptDef precept = ModDefOf.IdeoRole_CraftLeader_Enabled;
        
        foreach (AbilityDef abilityDef in precept.grantedAbilities)
        {
            if (__result.Any(a => a.def == abilityDef)) continue;
            
            __result.Add(AbilityUtility.MakeAbility(abilityDef, pawn, pawn.Ideo.GetRole(pawn)));
        }
    }

    [HarmonyPatch(typeof(StatExtension), nameof(StatExtension.GetStatValue))]
    [HarmonyPostfix]
    public static void AddRoleEffects(Thing thing, StatDef stat, bool applyPostProcess, int cacheStaleAfterTicks, ref float __result)
    {
        if (thing is not Pawn pawn) return;
        
        if (!Utilities.IsCraftLeader(pawn)) return;
        
        PreceptDef precept = ModDefOf.IdeoRole_CraftLeader_Enabled;
        
        if (precept.roleEffects.NullOrEmpty()) return;
        
        foreach (RoleEffect effect in precept.roleEffects)
        {
            if (effect is RoleEffect_PawnStatOffset offset && offset.statDef == stat) 
            {
                __result += offset.modifier;
            }
            else if(effect is RoleEffect_PawnStatFactor factor)
            {
                __result *= factor.modifier;
            }
        }
    }

    [HarmonyPatch(typeof(QualityUtility), nameof(QualityUtility.GenerateQualityCreatedByPawn), new[] { typeof(Pawn), typeof(SkillDef), typeof(bool) })]
    [HarmonyPostfix]
    public static void AddProductionQualityOffset(Pawn pawn, SkillDef relevantSkill, bool consumeInspiration, ref QualityCategory __result)
    {
        if (!Utilities.IsCraftLeader(pawn)) return;
        Precept_Role role = pawn.Ideo.GetRole(pawn);
        RoleEffect roleEffect = role.def.roleEffects.FirstOrDefault(eff => eff is RoleEffect_ProductionQualityOffset);
        
        __result = (QualityCategory)Mathf.Min((int)(__result + (byte)((RoleEffect_ProductionQualityOffset)roleEffect).offset), 6);
    }

    [HarmonyPatch(typeof(Pawn), nameof(Pawn.CombinedDisabledWorkTags), MethodType.Getter)]
    [HarmonyPostfix]
    public static void AddDisabledWorkTags(Pawn __instance, ref WorkTags __result)
    {
        if(!Utilities.IsCraftLeader(__instance)) return;
        
        __result |= ModDefOf.IdeoRole_CraftLeader_Enabled.roleDisabledWorkTags;
    }
}
