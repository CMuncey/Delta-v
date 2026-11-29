using Content.Shared.DeviceLinking;
using Robust.Shared.Network;
using Robust.Shared.Containers;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._DV.Janitor.Components;

[RegisterComponent]
public sealed partial class JanitorRequestButtonComponent : Component
{
    [DataField(required: true)]
    public string Department = string.Empty;
}
