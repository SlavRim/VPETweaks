using JetBrains.Annotations;

namespace VPETweaks;

/// <summary>
///     Gives a steel construct the jobs that need a body carried, and only those, never items: rescuing a downed
///     colonist to a bed, capturing a downed hostile to a prisoner bed, and hauling a corpse to storage or a grave.
///     VPE only lets the rock construct haul (everything, with <c>JobGiver_Haul</c>), so a steel construct never carried
///     anything.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
public class JobGiver_CarryBodies : ThinkNode_JobGiver
{
    /// <summary>A downed hostile is left alone while any of its able allies are this close, as that is not safe.</summary>
    private const float HostileAlliesRadius = 25f;

    // Game assemblies are publicized, so the compiler sees the game's protected method as public.
    public override Job? TryGiveJob(Pawn pawn)
    {
        if (pawn.Faction != Faction.OfPlayer || pawn.Map is not { } map || pawn.Downed ||
            !pawn.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation))
            return null;

        var downed = map.mapPawns.SpawnedDownedPawns;
        return Rescue(pawn, downed) ?? Capture(pawn, downed) ?? Corpse(pawn, map);
    }

    private static bool CanCarry(Pawn carrier, Thing thing) => carrier.carryTracker.MaxStackSpaceEver(thing.def) > 0;

    private static Job? Rescue(Pawn pawn, List<Pawn> downed)
    {
        var victim = GenClosest.ClosestThing_Global_Reachable(pawn.Position, pawn.Map, downed,
                                                              PathEndMode.OnCell, TraverseParms.For(pawn), 9999f, t =>
                                                                  t is Pawn p && p != pawn &&
                                                                  p.Faction == pawn.Faction && !p.InBed() &&
                                                                  CanCarry(pawn, p) &&
                                                                  HealthAIUtility.CanRescueNow(pawn, p)) as Pawn;
        if (victim == null)
            return null;

        var bed = RestUtility.FindBedFor(victim, pawn, false, false, victim.GuestStatus);
        if (bed == null || !victim.CanReserve(bed))
            return null;

        var job = JobMaker.MakeJob(JobDefOf.Rescue, victim, bed);
        job.count = 1;
        return job;
    }

    private static Job? Capture(Pawn pawn, List<Pawn> downed)
    {
        var victim = GenClosest.ClosestThing_Global_Reachable(pawn.Position, pawn.Map, downed,
                                                              PathEndMode.OnCell, TraverseParms.For(pawn), 9999f, t =>
                                                                  t is Pawn p && p.Faction is { } faction &&
                                                                  faction.HostileTo(pawn.Faction) &&
                                                                  !p.IsPrisonerOfColony && p.CanBeCaptured() &&
                                                                  !p.InBed() && !p.IsForbidden(pawn) &&
                                                                  CanCarry(pawn, p) &&
                                                                  pawn.CanReserveAndReach(
                                                                      p, PathEndMode.OnCell, Danger.Deadly) &&
                                                                  !HasAbleAlliesNear(p)) as Pawn;
        if (victim == null)
            return null;

        var bed = RestUtility.FindBedFor(victim, pawn, false, false, GuestStatus.Prisoner);
        if (bed == null)
            return null;

        var job = JobMaker.MakeJob(JobDefOf.Capture, victim, bed);
        job.count = 1;
        return job;
    }

    private static bool HasAbleAlliesNear(Pawn victim)
    {
        var allies = victim.Map.mapPawns.SpawnedPawnsInFaction(victim.Faction);
        return allies.Any(a => a != victim && !a.Downed && !a.Dead &&
                               a.Position.InHorDistOf(victim.Position, HostileAlliesRadius));
    }

    private static Job? Corpse(Pawn pawn, Map map)
    {
        var corpse = GenClosest.ClosestThing_Global_Reachable(pawn.Position, map,
                                                              map.listerHaulables.ThingsPotentiallyNeedingHauling()
                                                                  .Where(t => t is Corpse),
                                                              PathEndMode.OnCell, TraverseParms.For(pawn), 9999f, t =>
                                                                  !t.IsForbidden(pawn) &&
                                                                  HaulAIUtility.PawnCanAutomaticallyHaulFast(
                                                                      pawn, t, false) &&
                                                                  CanCarry(pawn, t) &&
                                                                  StoreUtility.TryFindBestBetterStoreCellFor(
                                                                      t, pawn, map,
                                                                      StoreUtility.CurrentStoragePriorityOf(t),
                                                                      pawn.Faction, out _));
        if (corpse == null)
            return null;
#if RW_1_6_OR_GREATER
        return HaulAIUtility.HaulToStorageJob(pawn, corpse, false);
#else
        return HaulAIUtility.HaulToStorageJob(pawn, corpse);
#endif
    }
}
