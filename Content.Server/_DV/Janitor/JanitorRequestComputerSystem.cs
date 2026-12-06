using Content.Shared._DV.Janitor.Components;
using Content.Shared._DV.Janitor.Constants;
using Content.Shared._DV.Janitor.UI;
using Content.Shared._DV.Pager;
using Content.Shared.DeviceNetwork;
using Content.Server.DeviceNetwork.Systems;
using Content.Shared.DeviceNetwork.Events;
using Content.Shared.DeviceNetwork.Components;
using Robust.Server.GameObjects;
using Robust.Shared.Timing;

namespace Content.Server._DV.Janitor.Systems;

public sealed class JanitorRequestComputerSystem : EntitySystem
{
    [Dependency] private readonly AppearanceSystem _appearance = default!;
    [Dependency] private readonly DeviceNetworkSystem _deviceNetworkSystem = default!;
    [Dependency] private readonly UserInterfaceSystem _uiSystem = default!;
    [Dependency] private readonly IGameTiming _gameTiming = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<JanitorRequestComputerComponent, ComponentStartup>(OnComponentStartup);
        SubscribeLocalEvent<JanitorRequestComputerComponent, DeviceNetworkPacketEvent>(OnPacketRecv);

        Subs.BuiEvents<JanitorRequestComputerComponent>(JanitorRequestComputerUiKey.Key, subs =>
        {
            subs.Event<JanitorRequestComputerUiDismissMessage>(OnDismissRequest);
        });

        return;
    }

    private void OnComponentStartup(Entity<JanitorRequestComputerComponent> ent, ref ComponentStartup args)
    {
        SendQueryCommand(ent.Owner, ent.Comp);
        return;
    }

    public override void Update(float frameTime)
    {
        var computerQuery = EntityQueryEnumerator<JanitorRequestComputerComponent>();
        while (computerQuery.MoveNext(out var uid, out var component))
        {
            if (_gameTiming.CurTime < component.NextUpdateTime)
                continue;

            component.NextUpdateTime = _gameTiming.CurTime + component.UpdateDelayTime;
            SendQueryCommand(uid, component);
        }

        return;
    }

    private void OnPacketRecv(Entity<JanitorRequestComputerComponent> ent, ref DeviceNetworkPacketEvent args)
    {
        if (!args.Data.TryGetValue(DeviceNetworkConstants.Command, out JanitorRequestConstants.Command? command))
            return;

        // We only care about query commands on the computer
        if (command != JanitorRequestConstants.Command.Query)
            return;

        // If it's not a response, drop the packet
        if (!args.Data.TryGetValue(JanitorRequestConstants.Response, out bool response) || response == false)
            return;

        if (!args.Data.TryGetValue(JanitorRequestConstants.Payload, out Dictionary<string, JanitorRequestServerComponent.RequestEntry>? payload))
            return;

        ent.Comp.Requests = payload;

        UpdateUiState(ent);
        UpdateVisuals(ent);

        return;
    }

    private void UpdateUiState(Entity<JanitorRequestComputerComponent> ent)
    {
        if (!_uiSystem.HasUi(ent.Owner, JanitorRequestComputerUiKey.Key))
            return;

        var state = new JanitorRequestComputerUiState(ent.Comp.Requests);
        _uiSystem.ServerSendUiMessage(ent.Owner, JanitorRequestComputerUiKey.Key, new JanitorRequestComputerUiMessage(state));
        return;
    }

    private void UpdateVisuals(Entity<JanitorRequestComputerComponent> ent)
    {
        // Set the visual index values to their respective request values
        // so that the panel sprite will light up that department's light
        foreach (var rqst in ent.Comp.Requests)
            if (rqst.Value.DepartmentIndex is { } index)
                _appearance.SetData(ent.Owner, index, rqst.Value.Request);

        return;
    }

    private void SendQueryCommand(EntityUid uid, JanitorRequestComputerComponent comp)
    {
        var payload = new NetworkPayload
        {
            [DeviceNetworkConstants.Command] = JanitorRequestConstants.Command.Query,
            [JanitorRequestConstants.Response] = false
        };

        _deviceNetworkSystem.QueuePacket(uid, null, payload);
        return;
    }

    private void OnDismissRequest(Entity<JanitorRequestComputerComponent> ent, ref JanitorRequestComputerUiDismissMessage args )
    {
        var payload = new NetworkPayload
        {
            [DeviceNetworkConstants.Command] = JanitorRequestConstants.Command.Dismiss,
            [JanitorRequestConstants.Department] = args.Department
        };

        _deviceNetworkSystem.QueuePacket(ent.Owner, null, payload);
        return;
    }
}
