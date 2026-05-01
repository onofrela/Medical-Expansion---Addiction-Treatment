using System.Linq;
using RimWorld;
using Verse;

namespace MedExpAT
{
    public class IngestionOutcomeDoer_CureAllAddictions : IngestionOutcomeDoer
    {
        protected override void DoIngestionOutcomeSpecial(Pawn pawn, Thing ingested, int ingestedCount)
        {
            var addictions = pawn.health.hediffSet.hediffs
                .OfType<Hediff_Addiction>()
                .ToList();
            foreach (var addiction in addictions)
                pawn.health.RemoveHediff(addiction);
        }
    }
}
