using HarmonyLib;
using JetBrains.Annotations;
using RimWorld.Planet;
using VanillaPsycastsExpanded.Wildspeaker;

namespace VPETweaks.Patches;

/// <summary>
///     Word of animals on an animal that belongs to another faction is a hostile action. VEF applies the ability's
///     <c>goodwillImpact</c> (-15) to the target's faction; this patch sets that impact from the settings (-30 by
///     default), or zeroes it when the setting is off. It also makes that faction's traders on the map leave, and
///     turns them hostile if it happens again.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[HarmonyPatch(typeof(Ability_Animal), nameof(Ability_Animal.Cast))]
public static class WordOfAnimals_HostileToFaction
{
    public static void Prefix(Ability_Animal __instance, GlobalTargetInfo[] targets, out State __state)
    {
        __state = new State();

        __state.OriginalImpact = __instance.def.goodwillImpact;
        __instance.def.goodwillImpact = Mod.Settings.WordOfAnimalsHostile ? Mod.Settings.WordOfAnimalsGoodwill : 0;

        if (!Mod.Settings.WordOfAnimalsHostile)
            return;

        // The faction is read now: a successful cast tames the animal and it joins the player's faction.
        foreach (var target in targets)
            if (target.Thing is Pawn { Faction: { IsPlayer: false } faction } && !__state.Victims.Contains(faction))
                __state.Victims.Add(faction);
    }

    // A finalizer, so the impact is restored even if the cast throws.
    public static void Finalizer(Ability_Animal __instance, State __state, Exception? __exception)
    {
        __instance.def.goodwillImpact = __state.OriginalImpact;

        if (__exception is not null)
            return;

        var caster = __instance.pawn;
        foreach (var faction in __state.Victims)
            FactionReaction.Offend(faction, caster?.Map);
    }

    public sealed class State
    {
        public int OriginalImpact;
        public List<Faction> Victims = [];
    }
}
