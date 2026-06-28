using RimWorld;

namespace tinygrox.RimWorldMods.ModPrecepts;

[DefOf]
public class ModDefOf
{
    public static PreceptDef NaturalMediumLinking;
    public static PreceptDef IdeoRole_CraftLeader_Enabled;
    static ModDefOf()
    {
        DefOfHelper.EnsureInitializedInCtor(typeof(ModDefOf));
    }
}
