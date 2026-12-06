using Robust.Shared.Network;
using Robust.Shared.Containers;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._DV.Janitor.Components;

[RegisterComponent]
public sealed partial class JanitorRequestComputerComponent : Component
{
    [ViewVariables(VVAccess.ReadWrite)]
    public TimeSpan UpdateDelayTime = TimeSpan.FromSeconds(1);

    [ViewVariables(VVAccess.ReadOnly)]
    public TimeSpan NextUpdateTime = TimeSpan.Zero;

    [ViewVariables(VVAccess.ReadOnly)]
    public Dictionary<string, JanitorRequestServerComponent.RequestEntry> Requests = new();
}

[Serializable, NetSerializable]
public enum JanitorRequestVisuals : byte
{
    Department1,
    Department2,
    Department3,
    Department4,
    Department5,
    Department6,
    Department7
}

[Serializable, NetSerializable]
public enum JanitorRequestVisualLayers : byte
{
    DeptLight1,
    DeptLight2,
    DeptLight3,
    DeptLight4,
    DeptLight5,
    DeptLight6,
    DeptLight7
}
