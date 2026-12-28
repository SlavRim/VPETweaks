using HarmonyLib;
using JetBrains.Annotations;
using VanillaPsycastsExpanded.Harmonist;

namespace VPETweaks.Patches;

/// <summary>
///     Mind control on a member of another faction is a hostile action: the faction loses goodwill with you, its
///     traders on the map leave (or attack, if it keeps happening) and its bestowing ceremonies are cancelled, which
///     denies the title.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[HarmonyPatch(typeof(HediffComp_MindControl), nameof(HediffComp_MindControl.CompPostPostAdd))]
public static class MindControl_HostileToFaction
{
    // The pawn is still in its own faction here; the cast switches it to the caster's.
    public static void Prefix(HediffComp __instance, out Faction? __state)
    {
        var pawn = __instance.Pawn;
        __state = pawn.Faction is { IsPlayer: false } faction && pawn.HostFaction != Faction.OfPlayer
                                                              && !faction.HostileTo(Faction.OfPlayer)
            ? faction
            : null;
    }

    public static void Postfix(HediffComp __instance, Faction? __state)
    {
        if (!Mod.Settings.MindControlHostile || __state is not { } faction)
            return;

        var map = __instance.Pawn.Map;
        faction.TryAffectGoodwillWith(Faction.OfPlayer, Settings.MindControlGoodwill, true,
                                      true);
        if (map is null)
            return;

        FactionReaction.Offend(faction, map, Translations.TradersLeaveMindControl,
                               Translations.TradersAttackMindControl);
        FactionReaction.DenyBestowing(faction, map);
    }
}
