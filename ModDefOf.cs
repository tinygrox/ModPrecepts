using RimWorld;

namespace tinygrox.RimWorldMods.ModPrecepts;

[DefOf]
public class ModDefOf
{
    public  static PreceptDef NaturalMediumLinking;

    static ModDefOf()
    {
        DefOfHelper.EnsureInitializedInCtor(typeof(ModDefOf));
    }
}
