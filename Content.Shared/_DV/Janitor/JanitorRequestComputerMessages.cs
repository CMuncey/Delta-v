using Content.Shared._DV.Janitor.Constants;
using Content.Shared._DV.Janitor.Components;
using Robust.Shared.Serialization;

namespace Content.Shared._DV.Janitor.UI;

[Serializable, NetSerializable]
public sealed class JanitorRequestComputerUiMessage(JanitorRequestComputerUiState state) : BoundUserInterfaceMessage
{
    public JanitorRequestComputerUiState State = state;
}

[Serializable, NetSerializable]
public sealed class JanitorRequestComputerUiDismissMessage(string department) : BoundUserInterfaceMessage
{
    public readonly string Department = department;
}

[Serializable, NetSerializable]
public struct JanitorRequestComputerUiState(Dictionary<string, JanitorRequestServerComponent.RequestEntry> departments)
{
    public readonly Dictionary<string, JanitorRequestServerComponent.RequestEntry> Departments = departments;
}
