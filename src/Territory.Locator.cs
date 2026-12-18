namespace NeuralInterceptMatrix;

partial class Territory
{
    public record struct Locator<T>(Territory Territory, ThingRequest ThingRequest)
        where T : Thing
    {
        public Predicate<T> Predicate;
        public Func<IEnumerable<T>> PoolSelector;
        public Func<T, bool?> Entered;

        private IEnumerable<T> Pool => PoolSelector?.Invoke() ?? Territory.Map.listerThings.ThingsMatching(ThingRequest).OfType<T>();

        public void Locate()
        {
            var pool = Pool.ToList();
            var located = new HashSet<Thing>();
            foreach (var thing in pool)
                if (Predicate?.Invoke(thing) ?? true)
                {
                    located.Add(thing);
                    Territory.SetEnterState(thing, Entered?.Invoke(thing));
                }
            // Things that left the map, died or stopped matching the predicate must exit too,
            // otherwise they would keep the enter state forever.
            foreach (var thing in Territory.EnteredThings.OfType<T>().ToList())
                if (!located.Contains(thing))
                    Territory.SetEnterState(thing, false);
        }

        private int tick;
        public void Tick()
        {
            if (++tick < 10) return;
            tick = 0;
            try
            {
                Locate();
            }
            catch { }
        }
    }
}