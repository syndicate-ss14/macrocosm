//using Content.Server.Silicons.Laws; // macro remove
using Content.Server.StationEvents.Components;
using Content.Shared.GameTicking.Components;
using Content.Shared.Silicons.Laws.Components;
using Content.Shared.Station.Components;
using Robust.Shared.Random; // macro

namespace Content.Server.StationEvents.Events;

/// <summary>
/// Handler for events that alter the laws of silicon entities (e.g. cyborgs, AI) on the affected station.
/// </summary>
/// <seealso cref="IonStormRuleComponent"/>
public sealed partial class IonStormRule : StationEventSystem<IonStormRuleComponent>
{
    // [Dependency] private IonStormSystem _ionStorm = default!; // macro remove
    [Dependency] private IRobustRandom _random = default!; // macro

    protected override void Started(Entity<IonStormRuleComponent, GameRuleComponent> ent, ref GameRuleStartedEvent args)
    {
        base.Started(ent, ref args);

        if (!Station.TryGetRandomStation<StationEventEligibleComponent>(out var chosenStation))
            return;

        // begin macro edit
        // var query = EntityQueryEnumerator<SiliconLawBoundComponent, TransformComponent, IonStormTargetComponent>();
        //while (query.MoveNext(out var borgUid, out var lawBound, out var xform, out var target))
        var query = EntityQueryEnumerator<IonStormTargetComponent, TransformComponent>();
        while (query.MoveNext(out var borgUid, out var target, out var xform))
        // end macro edit
        {
            // only affect law holders on the station, and check random chance (macro edit)
            if (CompOrNull<StationMemberComponent>(xform.GridUid)?.Station != chosenStation.Value.Owner ||
                !_random.Prob(target.Chance)) // macro
                continue;
            // begin macro edit again
            var ev = new IonStormEvent();
            RaiseLocalEvent(borgUid, ref ev);
            //     _ionStorm.IonStormTarget((borgUid, lawBound, target)); // end macro
        }
    }
}
// macro add
/// <summary>
/// Event raised on an entity with <see cref="IonStormTargetComponent"/> when an ion storm occurs on the attached station.
/// </summary>
[ByRefEvent]
public record struct IonStormEvent(bool Adminlog = true);
