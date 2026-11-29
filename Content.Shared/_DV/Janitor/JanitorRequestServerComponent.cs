using Robust.Shared.Network;
using Robust.Shared.Containers;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._DV.Janitor.Components;

[RegisterComponent]
public sealed partial class JanitorRequestServerComponent : Component
{
    [DataDefinition]
    public sealed partial class RequestEntry
    {
        [DataField]
        public string PageName = String.Empty;

        [DataField]
        public bool Request = false;

        [DataField]
        public TimeSpan NextAlertTime = TimeSpan.Zero;
    }

    [DataDefinition]
    public sealed partial class DepartmentName
    {
        [DataField(required: true)]
        public LocId DeptName;

        [DataField(required: true)]
        public LocId PageName;
    }

    [DataField(required: true)]
    public List<DepartmentName> Departments = new();

    [DataField]
    public TimeSpan AlertDelayTime = TimeSpan.FromSeconds(120);

    [DataField]
    public LocId Name = "janitor-service-server-name";

    [DataField]
    public LocId PageMsg = "janitor-service-pager-msg";

    [ViewVariables(VVAccess.ReadWrite)]
    public Dictionary<string, RequestEntry> Requests = new();
}
