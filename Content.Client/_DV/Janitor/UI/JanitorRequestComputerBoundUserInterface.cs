using Content.Shared._DV.Janitor.UI;
using JetBrains.Annotations;
using Robust.Client.UserInterface;

namespace Content.Client._DV.Janitor.UI;

[UsedImplicitly]
public sealed class JanitorRequestComputerBoundUserInterface : BoundUserInterface
{
    [ViewVariables]
    private JanitorRequestComputerWindow? _window;

    public JanitorRequestComputerBoundUserInterface(EntityUid owner, Enum uiKey) : base(owner, uiKey)
    {
        return;
    }

    protected override void Open()
    {
        base.Open();

        _window = this.CreateWindow<JanitorRequestComputerWindow>();
        _window.JanitorRequestComputer.OnDismissPressed += OnDismissPressed;
        return;
    }

    protected override void ReceiveMessage(BoundUserInterfaceMessage message)
    {
        if (_window == null)
            return;

        if (message is not JanitorRequestComputerUiMessage cast)
            return;

        _window.Populate(cast);
        return;
    }

    private void OnDismissPressed(string department) => SendMessage(new JanitorRequestComputerUiDismissMessage(department));
}
