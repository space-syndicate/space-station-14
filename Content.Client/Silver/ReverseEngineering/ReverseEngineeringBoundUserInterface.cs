using Content.Shared.Silver.ReverseEngineering;
using Robust.Client.UserInterface;

namespace Content.Client.Silver.ReverseEngineering;

public sealed class ReverseEngineeringBoundUserInterface(EntityUid owner, Enum uiKey) : BoundUserInterface(owner, uiKey)
{
    [ViewVariables]
    private ReverseEngineeringMenu? _menu;

    protected override void Open()
    {
        base.Open();

        _menu = this.CreateWindow<ReverseEngineeringMenu>();
        _menu.OnStartPressed += () => SendMessage(new ReverseEngineeringStartMessage());
        _menu.OnStopPressed += () => SendMessage(new ReverseEngineeringStopMessage());
        _menu.OnSafetyToggled += enabled => SendMessage(new ReverseEngineeringSetSafetyMessage(enabled));
    }

    protected override void UpdateState(BoundUserInterfaceState state)
    {
        base.UpdateState(state);

        if (state is not ReverseEngineeringBoundUserInterfaceState msg)
            return;

        _menu?.UpdateState(msg);
    }
}
