using HarmonyLib;
using JetBrains.Annotations;
using VanillaPsycastsExpanded;

namespace VPETweaks.Patches;

/// <summary>Anyone brought back by the resurrect psycast always gets resurrection psychosis.</summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[HarmonyPatch(typeof(SoulFromSky), nameof(SoulFromSky.Impact))]
public static class Resurrect_AlwaysPsychosis
{
    // The corpse releases its pawn while resurrecting, so grab the pawn first.
    public static void Prefix(SoulFromSky __instance, out Pawn? __state) => __state = __instance.target?.InnerPawn;

    public static void Postfix(Pawn? __state)
    {
        if (!Mod.Settings.ResurrectPsychosis || __state is not { Dead: false } pawn
            || pawn.health.hediffSet.HasHediff(HediffDefOf.ResurrectionPsychosis)
            || pawn.health.hediffSet.GetBrain() is not { } brain)
        {
            return;
        }

        pawn.health.AddHediff(HediffMaker.MakeHediff(HediffDefOf.ResurrectionPsychosis, pawn, brain), brain);
    }
}
