using System.Runtime.CompilerServices;
using HarmonyLib;
using JetBrains.Annotations;
using RimWorld.Planet;

namespace VPETweaks.Patches;

/// <summary>
/// A colonist sent to tame a designated animal casts word of animals on it instead, if they know the psycast and
/// can cast it now. VPE tames the animal on success; on failure the animal may turn manhunter, like any cast.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
public static class Tame_UsesWordOfAnimals
{
    private const string WordOfAnimals = "VPE_WordofAnimals";

    /// <summary>The ability each tame-by-psycast job was made for, until the job driver starts it.</summary>
    private static readonly ConditionalWeakTable<Job, VefAbility> Abilities = new();

    private static float Wildness(Pawn animal) =>
#if RW_1_6_OR_GREATER
        animal.def.GetStatValueAbstract(StatDefOf.Wildness);
#else
        animal.RaceProps.wildness;
#endif

    [HarmonyPatch(typeof(WorkGiver_Tame), nameof(WorkGiver_Tame.JobOnThing))]
    public static class OfferJob
    {
        public static void Postfix(ref Job __result, Pawn pawn, Thing t, bool forced)
        {
            if (!Mod.Settings.TameWithWordOfAnimals || t is not Pawn animal || pawn.Downed || pawn.Dead
                || !TameUtility.CanTame(animal)
                || pawn.Map.designationManager.DesignationOn(animal, DesignationDefOf.Tame) == null
                || animal.Downed || !animal.Awake() || !pawn.CanReserve(animal, 1, -1, null, forced)
                || pawn.GetComp<CompAbilities>()?.LearnedAbilities.Find(a => a.def.defName == WordOfAnimals) is not { } ability
                || !ability.IsEnabledForPawn(out _)
                || pawn.GetStatValue(StatDefOf.PsychicSensitivity) - Wildness(animal) <= 0f
                || ability.def.jobDef is not { } jobDef)
            {
                return;
            }

            var job = JobMaker.MakeJob(jobDef, animal);
            Abilities.Add(job, ability);
            __result = job;
        }
    }

    /// <summary>Tells the VEF job driver which ability the job casts, as the ability gizmo would.</summary>
    [HarmonyPatch(typeof(JobDriver_CastAbilityOnce), nameof(JobDriver_CastAbilityOnce.TryMakePreToilReservations))]
    public static class StartJob
    {
        public static void Prefix(JobDriver_CastAbilityOnce __instance)
        {
            if (!Abilities.TryGetValue(__instance.job, out var ability))
                return;

            Abilities.Remove(__instance.job);
            var target = new GlobalTargetInfo(__instance.job.targetA.Thing);
            ability.currentTargets = [target];
            var comp = __instance.pawn.GetComp<CompAbilities>();
            comp.currentlyCasting = ability;
            comp.currentlyCastingTargets = [target];
        }
    }
}
