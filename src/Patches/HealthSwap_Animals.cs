using HarmonyLib;
using JetBrains.Annotations;
using VanillaPsycastsExpanded.Harmonist;

namespace VPETweaks.Patches;

/// <summary>
///     Health swap can also swap health between two animals of the same race (its targets are opened to animals by an
///     XML patch): a squirrel only swaps with another squirrel. An animal can't be swapped with a person.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[HarmonyPatch(typeof(Ability_HealthSwap), nameof(Ability_HealthSwap.ValidateTarget))]
public static class HealthSwap_Animals
{
    public static void Postfix(Ability_HealthSwap __instance, LocalTargetInfo target, ref bool __result)
    {
        if (!__result || __instance.currentTargetingIndex < 1 || target.Thing is not Pawn second ||
            __instance.currentTargets[0].Thing is not Pawn first)
            return;

        if (first.RaceProps.Animal || second.RaceProps.Animal)
            __result = first.def == second.def;
    }
}
