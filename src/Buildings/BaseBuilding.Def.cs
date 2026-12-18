namespace NeuralInterceptMatrix.Buildings;

public partial class BaseBuilding
{
    public class Def : ThingDef
    {
        public Def()
        {
            tickerType = TickerType.Normal;
#if !RW_1_6_OR_GREATER
            // Removed from ThingDef in 1.6 (every buildable is drag-placeable there),
            // so it is set here instead of in XML, where 1.6+ rejects it.
            placingDraggableDimensions = 1;
#endif
        }
        public bool RadiusResizable = true;
        public int DefaultRadius;
        public int RadiusMin, RadiusMax;
        public int ProperRadius(float radius) => Mathf.Clamp(Mathf.RoundToInt(radius), RadiusMin, Math.Max(RadiusMax, RadiusMin));
        public float TilePower;
        public override void PostLoad()
        {
            base.PostLoad();
            comps ??= new();
            comps.AddRange(new List<CompProperties>
            {
                new CompProperties_Flickable(),
                new CompProperties_Forbiddable()
            });
            if (RadiusMax > 0)
                specialDisplayRadius = RadiusMax;
        }
    }
}
