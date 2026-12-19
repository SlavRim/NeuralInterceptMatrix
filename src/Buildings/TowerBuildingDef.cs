namespace NeuralInterceptMatrix.Buildings;

public class TowerDef : BaseBuilding.Def
{
    public const string DefName = nameof(Defs.NIM_TowerBuilding);
    public TowerDef()
    {
        defName = DefName;
        thingClass = typeof(TowerBuilding);
#if RW_1_5_OR_GREATER
        // The tower is impassable but deliberately not full-height (fillPercent < 1),
        // so shots and sight pass over it. Since 1.5 that combination is a config error
        // unless explicitly opted out; the flag doesn't exist before 1.5, so set it here.
        disableImpassableShotOverConfigError = true;
#endif
    }
}