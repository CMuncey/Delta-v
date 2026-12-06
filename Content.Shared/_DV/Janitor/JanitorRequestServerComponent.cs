using Robust.Shared.Network;
using Robust.Shared.Containers;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._DV.Janitor.Components;

[RegisterComponent]
public sealed partial class JanitorRequestServerComponent : Component
{
    [DataDefinition, Serializable, NetSerializable]
    public sealed partial class RequestEntry
    {
        [DataField]
        public Enum? DepartmentIndex = null;

        [DataField]
        public bool Request = false;

        [DataField]
        public TimeSpan NextAlertTime = TimeSpan.Zero;
    }

    [DataDefinition, Serializable, NetSerializable]
    public sealed partial class DeptInfo
    {
        [DataField(required: true)]
        public LocId DeptName;

        [DataField]
        public Enum? Index = null;
    }

    [DataField(required: true)]
    public List<DeptInfo> DepartmentSetup = new();

    [ViewVariables(VVAccess.ReadWrite)]
    public Dictionary<string, RequestEntry> Requests = new();

    [DataField]
    public TimeSpan AlertDelayTime = TimeSpan.FromSeconds(120);

    [DataField]
    public LocId Name = "janitor-service-server-name";

    [DataField]
    public LocId PageMsg = "janitor-service-pager-msg";
}
