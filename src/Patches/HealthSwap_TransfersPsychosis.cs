using HarmonyLib;
using JetBrains.Annotations;
using VanillaPsycastsExpanded.Harmonist;

namespace VPETweaks.Patches;

/// <summary>Health swap moves resurrection psychosis to the second target, the only way to get rid of it.</summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[HarmonyPatch(typeof(Ability_HealthSwap), nameof(Ability_HealthSwap.ShouldTransfer))]
public static class HealthSwap_TransfersPsychosis
{
    public static void Postfix(Hediff hediff, ref bool __result) =>
        __result |= Mod.Settings.ResurrectPsychosis && hediff.def == HediffDefOf.ResurrectionPsychosis;
}
