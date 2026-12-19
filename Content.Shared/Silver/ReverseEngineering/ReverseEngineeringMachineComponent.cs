using Robust.Shared.Audio;
using Robust.Shared.Prototypes;

namespace Content.Shared.Silver.ReverseEngineering;

/// <summary>
/// A machine that slowly analyzes an item with <see cref="ReverseEngenereableComponent"/>
/// and, once enough points are collected, prints a technology disk.
/// All balance values are configurable from the machine prototype.
/// </summary>
[RegisterComponent, AutoGenerateComponentPause]
public sealed partial class ReverseEngineeringMachineComponent : Component
{
    /// <summary>
    /// Item slot (see ItemSlots) that holds the analyzed item.
    /// </summary>
    [DataField]
    public string SlotId = "reverseEngineeringSlot";

    /// <summary>
    /// Time between two processing cycles.
    /// </summary>
    [DataField]
    public TimeSpan CycleInterval = TimeSpan.FromMinutes(5);

    /// <summary>
    /// Points needed to finish the process.
    /// </summary>
    [DataField]
    public float MaxPoints = 100f;

    /// <summary>
    /// Points awarded for every cycle result in safe mode.
    /// </summary>
    [DataField]
    public Dictionary<ReverseEngineeringResult, float> ResultPoints = new()
    {
        [ReverseEngineeringResult.Micro] = 0.2f,
        [ReverseEngineeringResult.Minor] = 0.4f,
        [ReverseEngineeringResult.Regular] = 0.8f,
        [ReverseEngineeringResult.Major] = 1.2f,
        [ReverseEngineeringResult.Macro] = 1.5f,
    };

    /// <summary>
    /// Result weights per difficulty. Rows are interpolated linearly for in-between difficulties.
    /// Weights are relative, they do not need to sum up to 100.
    /// </summary>
    [DataField]
    public List<ReverseEngineeringDifficultyWeights> DifficultyWeights = new()
    {
        new() { Difficulty = 1, Micro = 4, Minor = 8, Regular = 18, Major = 34, Macro = 36 },
        new() { Difficulty = 2, Micro = 8, Minor = 14, Regular = 22, Major = 29, Macro = 27 },
        new() { Difficulty = 3, Micro = 15, Minor = 22, Regular = 26, Major = 22, Macro = 15 },
        new() { Difficulty = 4, Micro = 27, Minor = 29, Regular = 22, Major = 14, Macro = 8 },
        new() { Difficulty = 5, Micro = 36, Minor = 34, Regular = 18, Major = 8, Macro = 4 },
    };

    /// <summary>
    /// Chance (0-1) that the item is destroyed after reaching max points while safety mode is on.
    /// </summary>
    [DataField]
    public float SafeDestroyChance = 0.3f;

    /// <summary>
    /// Multiplier for the points awarded per cycle while safety mode is off.
    /// </summary>
    [DataField]
    public float UnsafePointsMultiplier = 2f;

    /// <summary>
    /// How much the per-cycle destruction risk (0-1) grows after every cycle processed with safety off.
    /// The risk checked in the n-th unsafe cycle is n * this value.
    /// </summary>
    [DataField]
    public float UnsafeRiskIncrease = 0.002f;

    /// <summary>
    /// Chance (0-1) that the item is destroyed after reaching max points while safety mode is off.
    /// </summary>
    [DataField]
    public float UnsafeFinalDestroyChance = 1f;

    /// <summary>
    /// How long the "destroyed" state is shown before the machine goes back to waiting.
    /// </summary>
    [DataField]
    public TimeSpan DestroyedStateDuration = TimeSpan.FromSeconds(5);

    /// <summary>
    /// Played when the disk is printed.
    /// </summary>
    [DataField]
    public SoundSpecifier PrintSound = new SoundPathSpecifier("/Audio/Machines/printer.ogg");

    /// <summary>
    /// Played when the item is destroyed.
    /// </summary>
    [DataField]
    public SoundSpecifier DestroySound = new SoundCollectionSpecifier("GlassCrack");

    /// <summary>
    /// Entity spawned as the technology disk.
    /// </summary>
    [DataField]
    public EntProtoId DiskPrototype = "TechnologyDisk";

    // ---- runtime state ----

    [ViewVariables]
    public ReverseEngineeringState State = ReverseEngineeringState.Idle;

    [ViewVariables]
    public float Points;

    /// <summary>
    /// True: safe mode (default).
    /// </summary>
    [ViewVariables]
    public bool SafetyMode = true;

    /// <summary>
    /// How many cycles were processed with safety off for the current item.
    /// </summary>
    [ViewVariables]
    public int UnsafeCycles;

    [ViewVariables, AutoPausedField]
    public TimeSpan NextCycle;

    [ViewVariables, AutoPausedField]
    public TimeSpan DestroyedUntil;

    [ViewVariables]
    public ReverseEngineeringResult? LastResult;

    [ViewVariables]
    public float LastPoints;
}

/// <summary>
/// One row of the difficulty table: relative weights of every result at a given difficulty.
/// </summary>
[DataDefinition]
public sealed partial class ReverseEngineeringDifficultyWeights
{
    [DataField(required: true)]
    public float Difficulty;

    [DataField]
    public float Micro;

    [DataField]
    public float Minor;

    [DataField]
    public float Regular;

    [DataField]
    public float Major;

    [DataField]
    public float Macro;

    public float Get(ReverseEngineeringResult result)
    {
        return result switch
        {
            ReverseEngineeringResult.Micro => Micro,
            ReverseEngineeringResult.Minor => Minor,
            ReverseEngineeringResult.Regular => Regular,
            ReverseEngineeringResult.Major => Major,
            ReverseEngineeringResult.Macro => Macro,
            _ => 0f,
        };
    }
}
