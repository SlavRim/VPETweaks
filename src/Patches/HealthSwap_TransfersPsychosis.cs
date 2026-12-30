using HarmonyLib;
using JetBrains.Annotations;
using VanillaPsycastsExpanded.Harmonist;

namespace VPETweaks.Patches;

/// <summary>
///     Health swap moves resurrection psychosis to the other target, the only way to get rid of it, and resurrection
///     sickness along with it.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[HarmonyPatch(typeof(Ability_HealthSwap), nameof(Ability_HealthSwap.ShouldTransfer))]
public static class HealthSwap_TransfersPsychosis
{
    public static void Postfix(Hediff hediff, ref bool __result) =>
        __result |= hediff.def == HediffDefOf.ResurrectionSickness ||
                    (Mod.Settings.ResurrectPsychosis && hediff.def == HediffDefOf.ResurrectionPsychosis);
}
