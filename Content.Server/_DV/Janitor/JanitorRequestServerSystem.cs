using Content.Shared._DV.Janitor.Components;
using Content.Shared._DV.Janitor.Constants;
using Content.Shared._DV.Pager;
using Content.Shared.DeviceNetwork;
using Content.Server.DeviceNetwork.Systems;
using Content.Shared.DeviceNetwork.Events;
using Content.Shared.DeviceNetwork.Components;
using Robust.Shared.Timing;

namespace Content.Server._DV.Janitor.Systems;

public sealed class JanitorRequestServerSystem : EntitySystem
{
    [Dependency] private readonly DeviceNetworkSystem _deviceNetworkSystem = default!;
    [Dependency] private readonly PageSenderSystem _pageSender = default!;
    [Dependency] private readonly IGameTiming _gameTiming = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<JanitorRequestServerComponent, ComponentStartup>(OnComponentStartup);
        SubscribeLocalEvent<JanitorRequestServerComponent, DeviceNetworkPacketEvent>(OnPacketRecv);
        SubscribeLocalEvent<JanitorRequestServerComponent, PageSenderNameEvent>(OnPagerGetName);
        return;
    }

    private void OnComponentStartup(Entity<JanitorRequestServerComponent> ent, ref ComponentStartup args)
    {
        foreach (JanitorRequestServerComponent.DepartmentName dept in ent.Comp.Departments)
        {
            string deptName = Loc.GetString(dept.DeptName);
            ent.Comp.Requests.Add(deptName, new JanitorRequestServerComponent.RequestEntry());
            ent.Comp.Requests[deptName].PageName = Loc.GetString(dept.PageName);
        }

        return;
    }

    private void OnPacketRecv(Entity<JanitorRequestServerComponent> ent, ref DeviceNetworkPacketEvent args)
    {
        if (!args.Data.TryGetValue(DeviceNetworkConstants.Command, out JanitorRequestConstants.Command? command))
            return;

        // Since query packets don't have a department, we need to handle them here
        if (command == JanitorRequestConstants.Command.Query)
            if (args.Data.TryGetValue(JanitorRequestConstants.Response, out bool response))
                if (response == false)
                    HandleQueryPacket(ent, args.SenderAddress);

        if (!args.Data.TryGetValue(JanitorRequestConstants.Department, out string? department))
            return;

        // If we've never seen this department, drop the packet
        // Departments should be set up in yaml
        if (!ent.Comp.Requests.ContainsKey(department))
            return;

        switch (command)
        {
            case JanitorRequestConstants.Command.Request:
                HandleRequestPacket(ent, department);
                break;

            case JanitorRequestConstants.Command.Dismiss:
                // Since this packet comes from the janitor computer, the next request should be real
                // We can set the last alert time to zero so we'll get another ping even if it's sooner than 2 minutes
                HandleDismissPacket(ent, department);
                ent.Comp.Requests[department].NextAlertTime = TimeSpan.Zero;
                break;

            case JanitorRequestConstants.Command.Toggle:
                HandleTogglePacket(ent, department);
                break;

            default:
                break;
        }

        return;
    }

    private void HandleRequestPacket(Entity<JanitorRequestServerComponent> ent, string department)
    {
        ent.Comp.Requests[department].Request = true;
        SendPage(ent, department);
        SendLightCommand(ent, department);
        return;
    }

    private void HandleDismissPacket(Entity<JanitorRequestServerComponent> ent, string department)
    {
        ent.Comp.Requests[department].Request = false;
        SendLightCommand(ent, department);
        return;
    }

    private void HandleTogglePacket(Entity<JanitorRequestServerComponent> ent, string department)
    {
        // If the request was previously false, treat this as a request packet
        // Otherwise, treat it as a dismiss packet
        if (ent.Comp.Requests[department].Request == false)
            HandleRequestPacket(ent, department);
        else
            HandleDismissPacket(ent, department);
    }

    private void HandleQueryPacket(Entity<JanitorRequestServerComponent> ent, string address)
    {
        Dictionary<string, bool> departments = new();

        // Loop over each department and build out the list
        foreach (var request in ent.Comp.Requests)
            departments.Add(request.Key, request.Value.Request);

        // Build a query command response and send it to whoever asked
        var payload = new NetworkPayload
        {
            [DeviceNetworkConstants.Command] = JanitorRequestConstants.Command.Query,
            [JanitorRequestConstants.Response] = true,
            [JanitorRequestConstants.Payload] = departments
        };

        _deviceNetworkSystem.QueuePacket(ent.Owner, address, payload);
        return;
    }

    private bool ShouldSendPage(Entity<JanitorRequestServerComponent> ent, string department)
    {
        return _gameTiming.CurTime >= ent.Comp.Requests[department].NextAlertTime;
    }

    private void SendPage(Entity<JanitorRequestServerComponent> ent, string department)
    {
        if (!ShouldSendPage(ent, department))
            return;

        string msg = Loc.GetString(ent.Comp.PageMsg, ("dept", ent.Comp.Requests[department].PageName));
        _pageSender.Notify(ent.Owner, msg);
        ent.Comp.Requests[department].NextAlertTime = _gameTiming.CurTime + ent.Comp.AlertDelayTime;
        return;
    }

    private void SendLightCommand(Entity<JanitorRequestServerComponent> ent, string department)
    {
        var payload = new NetworkPayload
        {
            [DeviceNetworkConstants.Command] = JanitorRequestConstants.Command.Light,
            [JanitorRequestConstants.Department] = department,
            [JanitorRequestConstants.State] = ent.Comp.Requests[department].Request
        };

        _deviceNetworkSystem.QueuePacket(ent.Owner, null, payload);
        return;
    }

    private void OnPagerGetName(Entity<JanitorRequestServerComponent> ent, ref PageSenderNameEvent args)
    {
        args.Name = Loc.GetString(ent.Comp.Name);
        return;
    }
}
