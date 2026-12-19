using Content.Shared.Containers.ItemSlots;
using Content.Shared.Interaction;
using Content.Shared.Popups;
using Content.Shared.Power;
using Content.Shared.Power.EntitySystems;
using Content.Shared.Research.Prototypes;
using Content.Shared.Silver.ReverseEngineering;
using Content.Shared.Research.TechnologyDisk.Components;
using Content.Shared.Research.TechnologyDisk.Systems;
using Content.Shared.UserInterface;
using Robust.Server.Audio;
using Robust.Server.GameObjects;
using Robust.Shared.Containers;
using Robust.Shared.Prototypes;
using Robust.Shared.Random;
using Robust.Shared.Timing;

namespace Content.Server.Silver.ReverseEngineering;

/// <summary>
/// Logic of the reverse engineering machine: item loading, processing cycles, safety mode,
/// item destruction and technology disk printing.
/// </summary>
public sealed class ReverseEngineeringSystem : EntitySystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private IRobustRandom _random = default!;
    [Dependency] private AudioSystem _audio = default!;
    [Dependency] private UserInterfaceSystem _ui = default!;
    [Dependency] private SharedAppearanceSystem _appearance = default!;
    [Dependency] private SharedPopupSystem _popup = default!;
    [Dependency] private SharedPowerReceiverSystem _power = default!;
    [Dependency] private ItemSlotsSystem _itemSlots = default!;
    [Dependency] private TechnologyDiskSystem _techDisk = default!;

    private const int ResultCount = 5;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<ReverseEngineeringMachineComponent, MapInitEvent>(OnMapInit);
        SubscribeLocalEvent<ReverseEngineeringMachineComponent, InteractUsingEvent>(OnInteractUsing,
            before: new[] { typeof(ItemSlotsSystem) });
        SubscribeLocalEvent<ReverseEngineeringMachineComponent, EntInsertedIntoContainerMessage>(OnItemInserted);
        SubscribeLocalEvent<ReverseEngineeringMachineComponent, EntRemovedFromContainerMessage>(OnItemRemoved);
        SubscribeLocalEvent<ReverseEngineeringMachineComponent, PowerChangedEvent>(OnPowerChanged);
        SubscribeLocalEvent<ReverseEngineeringMachineComponent, BeforeActivatableUIOpenEvent>(OnBeforeUiOpen);

        SubscribeLocalEvent<ReverseEngineeringMachineComponent, ReverseEngineeringStartMessage>(OnStart);
        SubscribeLocalEvent<ReverseEngineeringMachineComponent, ReverseEngineeringStopMessage>(OnStop);
        SubscribeLocalEvent<ReverseEngineeringMachineComponent, ReverseEngineeringSetSafetyMessage>(OnSetSafety);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var now = _timing.CurTime;
        var query = EntityQueryEnumerator<ReverseEngineeringMachineComponent>();
        while (query.MoveNext(out var uid, out var comp))
        {
            switch (comp.State)
            {
                case ReverseEngineeringState.Running:
                    if (now < comp.NextCycle)
                        continue;

                    ProcessCycle((uid, comp));
                    break;

                case ReverseEngineeringState.Destroyed:
                    if (now < comp.DestroyedUntil)
                        continue;

                    SetState((uid, comp), GetItem((uid, comp)) == null
                        ? ReverseEngineeringState.Idle
                        : ReverseEngineeringState.Loaded);
                    break;
            }
        }
    }

    #region Events

    private void OnMapInit(Entity<ReverseEngineeringMachineComponent> ent, ref MapInitEvent args)
    {
        // Item may already be inside (container fill), otherwise the machine is idle.
        ent.Comp.State = GetItem(ent) == null ? ReverseEngineeringState.Idle : ReverseEngineeringState.Loaded;
        _appearance.SetData(ent.Owner, ReverseEngineeringVisuals.State, ent.Comp.State);
        UpdateUi(ent);
    }

    /// <summary>
    /// Gives feedback when someone tries to put a processable item into an already occupied machine.
    /// Inserting into a free slot and the "can't be processed" message are handled by the item slot itself.
    /// </summary>
    private void OnInteractUsing(Entity<ReverseEngineeringMachineComponent> ent, ref InteractUsingEvent args)
    {
        if (args.Handled || !HasComp<ReverseEngenereableComponent>(args.Used))
            return;

        if (GetItem(ent) == null)
            return;

        _popup.PopupEntity(Loc.GetString("reverse-engineering-machine-occupied"), ent.Owner, args.User);
        args.Handled = true;
    }

    private void OnItemInserted(Entity<ReverseEngineeringMachineComponent> ent, ref EntInsertedIntoContainerMessage args)
    {
        if (args.Container.ID != ent.Comp.SlotId)
            return;

        ResetProgress(ent.Comp);
        ent.Comp.LastResult = null;
        ent.Comp.LastPoints = 0f;
        SetState(ent, ReverseEngineeringState.Loaded);
    }

    private void OnItemRemoved(Entity<ReverseEngineeringMachineComponent> ent, ref EntRemovedFromContainerMessage args)
    {
        if (args.Container.ID != ent.Comp.SlotId)
            return;

        ResetProgress(ent.Comp);

        // The item destroyed by the machine is deleted after the state was already set to Destroyed,
        // keep it that way so the player can see what happened.
        if (ent.Comp.State == ReverseEngineeringState.Destroyed)
        {
            UpdateUi(ent);
            return;
        }

        SetState(ent, ReverseEngineeringState.Idle);
    }

    private void OnPowerChanged(Entity<ReverseEngineeringMachineComponent> ent, ref PowerChangedEvent args)
    {
        if (!args.Powered && ent.Comp.State == ReverseEngineeringState.Running)
            SetState(ent, ReverseEngineeringState.Stopped);
        else
            UpdateUi(ent);
    }

    private void OnBeforeUiOpen(Entity<ReverseEngineeringMachineComponent> ent, ref BeforeActivatableUIOpenEvent args)
    {
        UpdateUi(ent);
    }

    private void OnStart(EntityUid uid, ReverseEngineeringMachineComponent comp, ReverseEngineeringStartMessage args)
    {
        var ent = new Entity<ReverseEngineeringMachineComponent>(uid, comp);

        if (comp.State == ReverseEngineeringState.Running)
            return;

        if (!_power.IsPowered(uid))
        {
            _popup.PopupEntity(Loc.GetString("reverse-engineering-no-power"), uid, args.Actor);
            return;
        }

        var item = GetItem(ent);
        if (item == null)
        {
            _popup.PopupEntity(Loc.GetString("reverse-engineering-empty"), uid, args.Actor);
            return;
        }

        if (!TryComp<ReverseEngenereableComponent>(item, out var reverse) || reverse.Recipes.Count == 0)
        {
            _popup.PopupEntity(Loc.GetString("reverse-engineering-nothing-to-learn"), uid, args.Actor);
            return;
        }

        // A finished (or fresh) run starts from zero, a stopped one continues.
        if (comp.State != ReverseEngineeringState.Stopped)
            ResetProgress(comp);

        comp.NextCycle = _timing.CurTime + comp.CycleInterval;
        SetState(ent, ReverseEngineeringState.Running);
    }

    private void OnStop(EntityUid uid, ReverseEngineeringMachineComponent comp, ReverseEngineeringStopMessage args)
    {
        if (comp.State != ReverseEngineeringState.Running)
            return;

        SetState((uid, comp), ReverseEngineeringState.Stopped);
    }

    private void OnSetSafety(EntityUid uid, ReverseEngineeringMachineComponent comp, ReverseEngineeringSetSafetyMessage args)
    {
        if (comp.SafetyMode == args.Enabled)
            return;

        // Applies from the next cycle on, the progress already collected is kept.
        comp.SafetyMode = args.Enabled;
        UpdateUi((uid, comp));
    }

    #endregion

    #region Processing

    private void ProcessCycle(Entity<ReverseEngineeringMachineComponent> ent)
    {
        var comp = ent.Comp;

        // Safety net: never award points without power or without a valid item.
        var item = GetItem(ent);
        if (item == null || !TryComp<ReverseEngenereableComponent>(item, out var reverse))
        {
            SetState(ent, item == null ? ReverseEngineeringState.Idle : ReverseEngineeringState.Loaded);
            return;
        }

        if (!_power.IsPowered(ent.Owner))
        {
            SetState(ent, ReverseEngineeringState.Stopped);
            return;
        }

        // Risky mode: every cycle carries a growing chance to destroy the item.
        if (!comp.SafetyMode)
        {
            comp.UnsafeCycles++;
            var risk = Math.Clamp(comp.UnsafeCycles * comp.UnsafeRiskIncrease, 0f, 1f);
            if (_random.Prob(risk))
            {
                DestroyItem(ent, item.Value);
                return;
            }
        }

        var result = RollResult(ent, reverse.Difficulty);
        var points = comp.ResultPoints.GetValueOrDefault(result);
        if (!comp.SafetyMode)
            points *= comp.UnsafePointsMultiplier;

        comp.Points = Math.Min(comp.MaxPoints, comp.Points + points);
        comp.LastResult = result;
        comp.LastPoints = points;

        if (comp.Points < comp.MaxPoints)
        {
            comp.NextCycle = _timing.CurTime + comp.CycleInterval;
            UpdateUi(ent);
            return;
        }

        Complete(ent, item.Value, reverse);
    }

    private void Complete(Entity<ReverseEngineeringMachineComponent> ent, EntityUid item, ReverseEngenereableComponent reverse)
    {
        var comp = ent.Comp;

        PrintDisk(ent, reverse);

        var destroyChance = comp.SafetyMode ? comp.SafeDestroyChance : comp.UnsafeFinalDestroyChance;
        if (_random.Prob(Math.Clamp(destroyChance, 0f, 1f)))
        {
            DestroyItem(ent, item);
            return;
        }

        SetState(ent, ReverseEngineeringState.Completed);
    }

    private void PrintDisk(Entity<ReverseEngineeringMachineComponent> ent, ReverseEngenereableComponent reverse)
    {
        var recipe = PickRecipe(reverse);
        if (recipe == null)
        {
            Log.Warning($"{ToPrettyString(ent.Owner)} finished processing an item without any recipe to print.");
            return;
        }

        var disk = SpawnAttachedTo(ent.Comp.DiskPrototype, Transform(ent.Owner).Coordinates);
        if (!TryComp<TechnologyDiskComponent>(disk, out var diskComp))
        {
            Log.Error($"Disk prototype {ent.Comp.DiskPrototype} of {ToPrettyString(ent.Owner)} has no {nameof(TechnologyDiskComponent)}.");
            return;
        }

        _techDisk.SetRecipe((disk, diskComp), recipe.Value);
        _audio.PlayPvs(ent.Comp.PrintSound, ent.Owner);
        _popup.PopupEntity(Loc.GetString("reverse-engineering-disk-printed"), ent.Owner, PopupType.Medium);
    }

    private void DestroyItem(Entity<ReverseEngineeringMachineComponent> ent, EntityUid item)
    {
        // State first: removal handler keeps the Destroyed state.
        ent.Comp.DestroyedUntil = _timing.CurTime + ent.Comp.DestroyedStateDuration;
        SetState(ent, ReverseEngineeringState.Destroyed);

        _audio.PlayPvs(ent.Comp.DestroySound, ent.Owner);
        _popup.PopupEntity(Loc.GetString("reverse-engineering-item-destroyed"), ent.Owner, PopupType.LargeCaution);
        QueueDel(item);
    }

    #endregion

    #region Random

    /// <summary>
    /// Relative weights of every <see cref="ReverseEngineeringResult"/> (indexed by the enum value)
    /// at the given difficulty. Rows of the weight table are interpolated linearly.
    /// </summary>
    public float[] GetResultWeights(ReverseEngineeringMachineComponent comp, float difficulty)
    {
        var weights = new float[ResultCount];
        var rows = comp.DifficultyWeights;
        if (rows.Count == 0)
        {
            Array.Fill(weights, 1f);
            return weights;
        }

        difficulty = Math.Clamp(difficulty, 1f, 5f);

        // Closest row below (or equal) and above (or equal) the requested difficulty.
        ReverseEngineeringDifficultyWeights? lower = null;
        ReverseEngineeringDifficultyWeights? upper = null;
        foreach (var row in rows)
        {
            if (row.Difficulty <= difficulty && (lower == null || row.Difficulty > lower.Difficulty))
                lower = row;

            if (row.Difficulty >= difficulty && (upper == null || row.Difficulty < upper.Difficulty))
                upper = row;
        }

        // Requested difficulty is outside of the table: use the nearest edge row.
        lower ??= upper;
        upper ??= lower;

        var span = upper!.Difficulty - lower!.Difficulty;
        var t = span <= 0f ? 0f : (difficulty - lower.Difficulty) / span;

        for (var i = 0; i < ResultCount; i++)
        {
            var result = (ReverseEngineeringResult) i;
            weights[i] = lower.Get(result) + (upper.Get(result) - lower.Get(result)) * t;
        }

        return weights;
    }

    private ReverseEngineeringResult RollResult(Entity<ReverseEngineeringMachineComponent> ent, float difficulty)
    {
        var weights = GetResultWeights(ent.Comp, difficulty);

        var total = 0f;
        foreach (var weight in weights)
        {
            total += Math.Max(0f, weight);
        }

        if (total <= 0f)
            return ReverseEngineeringResult.Regular;

        var roll = _random.NextFloat() * total;
        for (var i = 0; i < ResultCount; i++)
        {
            roll -= Math.Max(0f, weights[i]);
            if (roll < 0f)
                return (ReverseEngineeringResult) i;
        }

        return ReverseEngineeringResult.Macro;
    }

    private ProtoId<LatheRecipePrototype>? PickRecipe(ReverseEngenereableComponent reverse)
    {
        var total = 0f;
        foreach (var entry in reverse.Recipes)
        {
            total += Math.Max(0f, entry.Chance);
        }

        if (total <= 0f)
        {
            if (reverse.Recipes.Count == 0)
                return null;

            return _random.Pick(reverse.Recipes).Recipe;
        }

        var roll = _random.NextFloat() * total;
        foreach (var entry in reverse.Recipes)
        {
            roll -= Math.Max(0f, entry.Chance);
            if (roll < 0f)
                return entry.Recipe;
        }

        return reverse.Recipes[^1].Recipe;
    }

    #endregion

    #region Helpers

    private EntityUid? GetItem(Entity<ReverseEngineeringMachineComponent> ent)
    {
        return _itemSlots.GetItemOrNull(ent.Owner, ent.Comp.SlotId);
    }

    private static void ResetProgress(ReverseEngineeringMachineComponent comp)
    {
        comp.Points = 0f;
        comp.UnsafeCycles = 0;
    }

    private void SetState(Entity<ReverseEngineeringMachineComponent> ent, ReverseEngineeringState state)
    {
        ent.Comp.State = state;
        _appearance.SetData(ent.Owner, ReverseEngineeringVisuals.State, state);
        UpdateUi(ent);
    }

    private void UpdateUi(Entity<ReverseEngineeringMachineComponent> ent)
    {
        var comp = ent.Comp;
        var item = GetItem(ent);

        TimeSpan? nextCycle = comp.State == ReverseEngineeringState.Running ? comp.NextCycle : null;

        var state = new ReverseEngineeringBoundUserInterfaceState(
            item == null ? null : GetNetEntity(item.Value),
            comp.State,
            comp.Points,
            comp.MaxPoints,
            comp.SafetyMode,
            _power.IsPowered(ent.Owner),
            nextCycle,
            comp.LastResult,
            comp.LastPoints);

        _ui.SetUiState(ent.Owner, ReverseEngineeringUiKey.Key, state);
    }

    #endregion
}
