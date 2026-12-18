namespace NeuralInterceptMatrix;

public static partial class Extensions
{
    public static bool IsUnderControl(this Pawn pawn) => pawn.IsColonist || pawn.IsSlaveOfColony || pawn.IsPrisonerOfColony;
    public static ImplantHediff TryGetImplant(this Pawn pawn)
    {
        var hediffSet = pawn?.health.hediffSet;
#if RW_1_4_OR_GREATER
        var implant = hediffSet?.GetFirstHediff<ImplantHediff>();
#else
        var implant = hediffSet?.GetHediffs<ImplantHediff>().FirstOrDefault();
#endif
        return implant;
    }
}