using Content.Shared._DV.Janitor.Components;
using Content.Shared._DV.Janitor.Constants;
using Content.Shared.DeviceLinking.Events;
using Content.Shared.DeviceNetwork;
using Content.Server.DeviceNetwork.Systems;
using Content.Shared.DeviceNetwork.Events;
using Content.Shared.DeviceNetwork.Components;
using Content.Shared.Light.Components;
using Content.Shared.Light.EntitySystems;

namespace Content.Server._DV.Janitor.Systems;

public sealed class JanitorRequestLightSystem : EntitySystem
{
    [Dependency] private readonly DeviceNetworkSystem _deviceNetworkSystem = default!;
    [Dependency] private readonly SharedPoweredLightSystem _poweredLightSystem = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<JanitorRequestLightComponent, ComponentStartup>(OnComponentStartup);
        SubscribeLocalEvent<JanitorRequestLightComponent, DeviceNetworkPacketEvent>(OnPacketRecv);
        return;
    }

    private void OnComponentStartup(Entity<JanitorRequestLightComponent> ent, ref ComponentStartup args)
    {
        return;
    }

    private void OnPacketRecv(Entity<JanitorRequestLightComponent> ent, ref DeviceNetworkPacketEvent args)
    {
        if (!args.Data.TryGetValue(DeviceNetworkConstants.Command, out JanitorRequestConstants.Command? command))
            return;

        // Only act on light commands
        if (command != JanitorRequestConstants.Command.Light)
            return;

        if (!args.Data.TryGetValue(JanitorRequestConstants.Department, out string? department))
            return;

        if (ent.Comp.Department != department)
            return;

        if (!args.Data.TryGetValue(JanitorRequestConstants.State, out bool state))
            return;

        if(!TryComp<PoweredLightComponent>(ent.Owner, out var lightComp))
            return;

        _poweredLightSystem.SetState(ent.Owner, state, lightComp);
    }
}
