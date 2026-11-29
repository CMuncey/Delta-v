using Content.Shared._DV.Janitor.Components;
using Content.Shared._DV.Janitor.Constants;
using Content.Shared.DeviceNetwork;
using Content.Server.DeviceNetwork.Systems;
using Content.Shared.DeviceNetwork.Components;
using Content.Shared.Interaction;
using Robust.Shared.Audio.Systems;

namespace Content.Server._DV.Janitor.Systems;

public sealed class JanitorRequestButtonSystem : EntitySystem
{
    [Dependency] private readonly DeviceNetworkSystem _deviceNetworkSystem = default!;
    [Dependency] private readonly SharedAudioSystem _audioSystem = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<JanitorRequestButtonComponent, ComponentStartup>(OnComponentStartup);
        SubscribeLocalEvent<JanitorRequestButtonComponent, ActivateInWorldEvent>(OnActivate);
        return;
    }

    private void OnComponentStartup(Entity<JanitorRequestButtonComponent> ent, ref ComponentStartup args)
    {
        return;
    }

    private void OnActivate(Entity<JanitorRequestButtonComponent> ent, ref ActivateInWorldEvent args)
    {
        if (args.Handled)
            return;

        var payload = new NetworkPayload
        {
            [DeviceNetworkConstants.Command] = JanitorRequestConstants.Command.Toggle,
            [JanitorRequestConstants.Department] = ent.Comp.Department
        };

        //_audioSystem.PlayPredicted(ent.Comp.PressSound, ent, args.User);
        _deviceNetworkSystem.QueuePacket(ent.Owner, null, payload);
        return;
    }
}
