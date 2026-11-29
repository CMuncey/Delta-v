using Robust.Shared.Network;
using Robust.Shared.Containers;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._DV.Janitor.Components;

[RegisterComponent]
public sealed partial class JanitorRequestComputerComponent : Component
{
    [ViewVariables(VVAccess.ReadWrite)]
    public TimeSpan UpdateDelayTime = TimeSpan.FromSeconds(1);

    [ViewVariables(VVAccess.ReadOnly)]
    public TimeSpan NextUpdateTime = TimeSpan.Zero;

    [ViewVariables(VVAccess.ReadOnly)]
    public Dictionary<string, bool> Requests = new();
}
