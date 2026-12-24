using HarmonyLib;
using JetBrains.Annotations;
using VanillaPsycastsExpanded.Chronopath;

namespace VPETweaks.Patches;

/// <summary>
/// Time reversal (the age reversal psycast) can also target animals. An animal is de-aged by the same
/// ten years as a person, but never below one year old: an animal younger than ten ends up one year old.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
public static class TimeReversal_Animals
{
    public const float MinimumAge = 1f;

    public static bool IsAnimal(Pawn? pawn) => pawn is { RaceProps: { Animal: true, IsFlesh: true } };

    /// <summary>VPE only lets its age effects target humanoids.</summary>
    [UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
    [HarmonyPatch(typeof(AbilityExtension_Age), nameof(AbilityExtension_Age.CanApplyOn))]
    public static class AllowTarget
    {
        public static void Postfix(ref bool __result, LocalTargetInfo target, VefAbility ability)
        {
            if (!__result &&
                Mod.Settings.AnimalTimeReversal &&
                IsAnimal(target.Thing as Pawn) &&
                ability.def == Defs.VPE_TimeReversal)
            {
                __result = true;
            }
        }
    }

    /// <summary>Keeps an animal from being de-aged below the minimum age.</summary>
    [UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
    [HarmonyPatch(typeof(AbilityExtension_Age), nameof(AbilityExtension_Age.Age))]
    public static class ClampAge
    {
        public static void Prefix(Pawn pawn, ref float years)
        {
            if (!Mod.Settings.AnimalTimeReversal || years >= 0f || !IsAnimal(pawn))
                return;

            var current = pawn.ageTracker.AgeBiologicalYearsFloat;
            var target = Mathf.Min(current, Mathf.Max(MinimumAge, current + years));
            years = target - current;
        }
    }
}
