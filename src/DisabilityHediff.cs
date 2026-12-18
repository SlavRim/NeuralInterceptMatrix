namespace NeuralInterceptMatrix;

public partial class DisabilityHediff : Hediff
{
    public DisabilityHediff()
    {
        def = Defs.NIM_DisabilityHediff;
    }
    public DisabilityHediff(PawnCapacityDef capacity) : this()
    {
        Capacity = capacity;
    }
    public override bool ShouldRemove => false;

    // The stage is not saveable, so the capacity is saved and the stage rebuilt from it;
    // otherwise disabilities silently stop working after a save/load.
    public PawnCapacityDef Capacity;
    private HediffStage stage;
    public HediffStage Stage => Capacity is null ? null : stage ??= CreateStage(Capacity);
    public override HediffStage CurStage => Stage;

    private static HediffStage CreateStage(PawnCapacityDef capacity)
    {
        var stage = ImplantHediff.GetDisabilityStage(capacity);
        stage.partEfficiencyOffset = -100;
        return stage;
    }

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Defs.Look(ref Capacity, "capacity");
    }
}