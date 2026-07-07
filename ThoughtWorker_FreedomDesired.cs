using RimWorld;
using Verse;

namespace tinygrox.RimWorldMods.ModPrecepts;

public class ThoughtWorker_FreedomDesired : ThoughtWorker_Precept
{
    protected override ThoughtState ShouldHaveThought(Pawn p)
    {
        if (p.IsPrisoner || p.IsSlave)
            return ThoughtState.ActiveAtStage(1);

        if (p.IsFreeNonSlaveColonist)
        {
            return ThoughtState.ActiveAtStage(0);
        }

        return ThoughtState.Inactive;
    }
}
