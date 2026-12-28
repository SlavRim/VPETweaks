using JetBrains.Annotations;
using Verse.AI.Group;

namespace VPETweaks;

/// <summary>Remembers how often each faction has been offended by word of animals, and makes its traders react.</summary>
[UsedImplicitly]
public sealed class FactionReaction : GameComponent
{
    /// <summary>Factions whose traders were sent away and have not yet left the map, by faction load ID.</summary>
    private HashSet<int> leaving = [];

    /// <summary>Times a faction has been offended, by faction load ID.</summary>
    private Dictionary<int, int> offenses = [];

    public FactionReaction(Game game)
    {
    }

    public override void ExposeData()
    {
        Scribe_Collections.Look(ref offenses, nameof(offenses), LookMode.Value, LookMode.Value);
        Scribe_Collections.Look(ref leaving, nameof(leaving), LookMode.Value);
        offenses ??= [];
        leaving ??= [];
    }

    /// <summary>
    ///     Called when a lord is removed, which happens once its last pawn has left the map. When the last of a
    ///     faction's departing traders is gone, the faction forgets the offense, so goodwill can be rebuilt.
    /// </summary>
    public static void Notify_LordRemoved(Lord lord)
    {
        if (lord.LordJob is not LordJob_ExitMapBest || lord.faction == null)
            return;

        var component = Current.Game?.GetComponent<FactionReaction>();
        var id = lord.faction.loadID;
        if (component == null || !component.leaving.Contains(id))
            return;

        var stillHere = Find.Maps.Any(map => map.lordManager.lords.Any(other =>
                                                                           other.faction == lord.faction &&
                                                                           other.LordJob is LordJob_ExitMapBest));
        if (stillHere)
            return;

        component.leaving.Remove(id);
        component.offenses.Remove(id);
    }

    /// <summary>
    ///     Cancels the faction's bestowing ceremonies on the map: the title is denied (or taken back if already granted) and
    ///     its envoys leave. Pawns of
    ///     the player taking part in the ceremony are left where they are.
    /// </summary>
    public static void DenyBestowing(Faction faction, Map map)
    {
        var ceremonies = map.lordManager.lords
            .Where(lord => lord.faction == faction && lord.LordJob is LordJob_BestowingCeremony)
            .ToList();
        foreach (var lord in ceremonies)
        {
            var pawns = lord.ownedPawns.Where(pawn => pawn.Faction == faction).ToList();
            var job = (LordJob_BestowingCeremony)lord.LordJob;
            job.MakeCeremonyFail();
            if (Mod.Settings.MindControlDenyTitle)
            {
                RevokeGrantedTitle(job, faction);
                ForfeitTitle(job.target, faction);
            }

            map.lordManager.RemoveLord(lord);
            LordMaker.MakeNewLord(faction, new LordJob_ExitMapBest(LocomotionUrgency.Jog), map, pawns);
        }

        if (ceremonies.Count > 0)
            Messages.Message(Translations.BestowingDenied.Translate(faction.Name), MessageTypeDefOf.NegativeEvent,
                             false);
    }

    /// <summary>
    ///     If the ceremony already granted the title (it ends a while before its envoys leave, and the quest only
    ///     ends after that), takes it back: a first title is removed entirely, a higher one drops a step.
    /// </summary>
    private static void RevokeGrantedTitle(LordJob_BestowingCeremony job, Faction faction)
    {
        var royalty = job.target?.royalty;
        if (royalty is null ||
#if RW_1_6_OR_GREATER
            job.cancelled ||
#endif
            !job.ended)
            return;

        var title = royalty.GetCurrentTitleInFaction(faction);
        if (title is null || GenTicks.TicksGame - title.receivedTick > LordJob_BestowingCeremony.ExpirationTicks)
            return;

        royalty.SetTitle(faction, title.def.GetPreviousTitle(faction), false, sendLetter: false);
    }

    /// <summary>
    ///     Takes away the favor that earned the pawn its pending title. A failed ceremony would otherwise be offered
    ///     again as a new quest as soon as the old one ends, since the favor is still enough for the title.
    /// </summary>
    private static void ForfeitTitle(Pawn? pawn, Faction faction)
    {
        var royalty = pawn?.royalty;
        while (royalty != null && royalty.CanUpdateTitle(faction))
        {
            var cost = royalty.GetCurrentTitle(faction).GetNextTitle(faction).favorCost;
            royalty.SetFavor(faction, cost > 0 ? royalty.GetFavor(faction) - cost : 0);
        }
    }

    /// <summary>
    ///     The first offense makes the faction's traders on the map leave; a repeat offense makes the faction hostile,
    ///     and its traders attack.
    /// </summary>
    public static void Offend(Faction faction, Map? map, string leaveMessage = Translations.TradersLeave,
                              string attackMessage = Translations.TradersAttack)
    {
        var component = Current.Game.GetComponent<FactionReaction>();
        component.offenses.TryGetValue(faction.loadID, out var count);
        component.offenses[faction.loadID] = ++count;

        if (map is null)
            return;

        // Traders still on their way out count too, so offending them again makes them attack.
        var traders = map.lordManager.lords
            .Where(lord => lord.faction == faction && (lord.LordJob is LordJob_TradeWithColony
                                                       || (lord.LordJob is LordJob_ExitMapBest &&
                                                           component.leaving.Contains(faction.loadID))))
            .ToList();
        if (traders.Count == 0)
            return;

        var angry = count > 1;
        if (angry)
            component.leaving.Remove(faction.loadID);
        else
            component.leaving.Add(faction.loadID);
        if (angry)
            faction.TryAffectGoodwillWith(Faction.OfPlayer, -200, false, false);

        foreach (var lord in traders)
        {
            var pawns = lord.ownedPawns.ToList();
            map.lordManager.RemoveLord(lord);
            LordMaker.MakeNewLord(faction,
                                  angry
                                      ? new LordJob_AssaultColony(faction)
                                      : new LordJob_ExitMapBest(LocomotionUrgency.Walk), map, pawns);
        }

        Messages.Message((angry ? attackMessage : leaveMessage).Translate(faction.Name),
                         MessageTypeDefOf.NegativeEvent, false);
    }
}
