using Robust.Shared.Serialization;

namespace Content.Shared.Silver.ReverseEngineering;

/// <summary>
/// Outcome of a single processing cycle.
/// </summary>
[Serializable, NetSerializable]
public enum ReverseEngineeringResult : byte
{
    Micro,
    Minor,
    Regular,
    Major,
    Macro,
}

/// <summary>
/// State of the reverse engineering machine.
/// </summary>
[Serializable, NetSerializable]
public enum ReverseEngineeringState : byte
{
    /// <summary>Waiting, no item inside.</summary>
    Idle,
    /// <summary>An item is inside, processing was not started.</summary>
    Loaded,
    /// <summary>Processing is running.</summary>
    Running,
    /// <summary>Processing was stopped (manually, by power loss, ...), progress is kept.</summary>
    Stopped,
    /// <summary>100 points were reached, the disk was printed.</summary>
    Completed,
    /// <summary>The item was destroyed by the process.</summary>
    Destroyed,
}

[Serializable, NetSerializable]
public enum ReverseEngineeringUiKey : byte
{
    Key,
}

/// <summary>
/// Appearance key used for the screen layer of the machine.
/// </summary>
[Serializable, NetSerializable]
public enum ReverseEngineeringVisuals : byte
{
    State,
}

[Serializable, NetSerializable]
public sealed class ReverseEngineeringBoundUserInterfaceState(
    NetEntity? item,
    ReverseEngineeringState state,
    float points,
    float maxPoints,
    bool safetyMode,
    bool powered,
    TimeSpan? nextCycle,
    ReverseEngineeringResult? lastResult,
    float lastPoints) : BoundUserInterfaceState
{
    public readonly NetEntity? Item = item;
    public readonly ReverseEngineeringState State = state;
    public readonly float Points = points;
    public readonly float MaxPoints = maxPoints;
    public readonly bool SafetyMode = safetyMode;
    public readonly bool Powered = powered;

    /// <summary>
    /// Absolute game time of the next cycle, null if nothing is being processed.
    /// </summary>
    public readonly TimeSpan? NextCycle = nextCycle;

    public readonly ReverseEngineeringResult? LastResult = lastResult;
    public readonly float LastPoints = lastPoints;
}

[Serializable, NetSerializable]
public sealed class ReverseEngineeringStartMessage : BoundUserInterfaceMessage;

[Serializable, NetSerializable]
public sealed class ReverseEngineeringStopMessage : BoundUserInterfaceMessage;

[Serializable, NetSerializable]
public sealed class ReverseEngineeringSetSafetyMessage(bool enabled) : BoundUserInterfaceMessage
{
    public readonly bool Enabled = enabled;
}
