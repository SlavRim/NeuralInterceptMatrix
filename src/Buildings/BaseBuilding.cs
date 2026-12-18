using Steamworks;
using static NeuralInterceptMatrix.ImplantState;

namespace NeuralInterceptMatrix.Buildings;

public partial class BaseBuilding : Building
{
    public Territory Territory;
    public Territory.Locator<Pawn> PawnLocator;

    private float radius;
    public float Radius
    {
        get => radius;
        set
        {
            radius = value;
            if (Territory is not null) 
                Territory.Radius = value;
        }
    }

    private new Def def => base.def as Def;

    public CompForbiddable Forbiddable => GetComp<CompForbiddable>();
    public CompPowerTrader Power => GetComp<CompPowerTrader>();

    public virtual ImplantState EnterState { get; } = new() { ValueName = "enter_state" };
    public virtual Switcher EnterSwitcher { get; } = new();
    public virtual ImplantState ExitState { get; } = new() { ValueName = "exit_state" };
    public virtual Switcher ExitSwitcher { get; } = new();
    public virtual RadiusResizer ResizerIncrease { get; } = new();
    public virtual RadiusResizer ResizerDecrease { get; } = new();

    public BaseBuilding()
    {
        EnterSwitcher.action = () => EnterState.Switch(this);
        EnterSwitcher.render = x => x.ApplyText(EnterState, EnterToggleLabel, EnterToggleDescription);

        ExitSwitcher.action = () => ExitState.Switch(null);
        ExitSwitcher.render = x => x.ApplyText(ExitState, ExitToggleLabel, ExitToggleDescription);

        ResizerIncrease.action = () => Radius = def.ProperRadius(Mathf.Min(Radius + 1, Map.Size.x/2));
        ResizerIncrease.render = x => x.ApplyText(radius, ResizeIncreaseToggleLabel, ResizeIncreaseToggleDescription);

        ResizerDecrease.action = () => Radius = def.ProperRadius(Mathf.Max(Radius - 1, 0));
        ResizerDecrease.render = x => x.ApplyText(radius, ResizeDecreaseToggleLabel, ResizeDecreaseToggleDescription);
    }

    public override void ExposeData()
    {
        base.ExposeData();
        EnterState.ExposeData();
        ExitState.ExposeData();
        Scribe_Values.Look(ref radius, "radius", def.DefaultRadius);
        if (Scribe.mode == LoadSaveMode.PostLoadInit && def.RadiusResizable)
            radius = def.ProperRadius(radius);
    }

    public override void PostMake()
    {
        base.PostMake();
        radius = def.DefaultRadius;
    }

    public override IEnumerable<Gizmo> GetGizmos()
    {
        // Only our own gizmos depend on Active; the base ones (forbid, flick) must stay
        // usable, otherwise a forbidden or switched-off building could never be re-enabled.
        var active = Active;
        var own = def.RadiusResizable
            ? new Gizmo[] { EnterSwitcher, ExitSwitcher, ResizerIncrease, ResizerDecrease }
            : new Gizmo[] { EnterSwitcher, ExitSwitcher };
        foreach (var gizmo in own)
        {
            if (gizmo is null) continue;
            gizmo.disabled = !active;
            yield return gizmo;
        }
        var baseGizmos = base.GetGizmos();
        if (baseGizmos is null) yield break;
        foreach (var gizmo in baseGizmos)
            if (gizmo is not null)
                yield return gizmo;
    }

    public override void DrawExtraSelectionOverlays()
    {
        base.DrawExtraSelectionOverlays();
        if (Radius > 0.1f) GenDraw.DrawRadiusRing(Position, Radius, Color.green);
    }

    public bool Active => Forbiddable is { Forbidden: false } && Power is { PowerOn: true };

    private void PawnStaying(Pawn pawn) => TrySetState(pawn, true);

    private void PawnExit(Pawn pawn) => TrySetState(pawn, false);

    private void TrySetState(Pawn pawn, bool enter)
    {
        if (!Active) return;
        pawn.TryGetImplant()?.TrySetState(enter ? EnterState : ExitState, enter ? this : null);
    }

    public override void SpawnSetup(Map map, bool respawningAfterLoad)
    {
        base.SpawnSetup(map, respawningAfterLoad);
        if (!respawningAfterLoad && radius <= 0f)
            radius = def.DefaultRadius;
        Territory = new(Map, Position, radius);
        var events = Territory.PawnEvents;
        events.OnEnter += PawnStaying;
        events.OnStay += PawnStaying;
        events.OnExit += PawnExit;
        PawnLocator = new(Territory, ThingRequest.ForGroup(ThingRequestGroup.Pawn))
        {
            Predicate = pawn => !pawn.health.Dead && pawn.IsUnderControl()
        };
    }

    /// <summary>Forgets every pawn inside the territory and applies <see cref="ExitState"/> to it.</summary>
    private void ReleaseEnteredPawns(object by)
    {
        if (Territory is null) return;
        foreach (var thing in Territory.EnteredThings.ToList())
        {
            Territory.SetEnterState(thing, false);
            if (thing is Pawn pawn)
                pawn.TryGetImplant()?.TrySetState(ExitState, by);
        }
    }

    public override void DeSpawn(DestroyMode mode = DestroyMode.Vanish)
    {
        // Pawns inside must not stay locked in EnterState after the building is gone.
        ReleaseEnteredPawns(null);
        Territory = null;
        base.DeSpawn(mode);
    }

    private bool lastActive;
    public override void Tick()
    {
        base.Tick();
        if (!lastActive)
            ReleaseEnteredPawns(this);
        lastActive = Active;
        var consumption = 0f;
#if RW_1_4_OR_GREATER
        consumption = Power.Props.PowerConsumption;
#else
        consumption = Power.Props.basePowerConsumption;
#endif
        Power.PowerOutput = -(consumption + (GenRadial.NumCellsInRadius(radius) * def.TilePower));
        if(Active) PawnLocator.Tick();
    }
}
