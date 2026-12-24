using HarmonyLib;
using JetBrains.Annotations;
using VanillaPsycastsExpanded;
using VanillaPsycastsExpanded.Technomancer;

namespace VPETweaks.Patches;

/// <summary>
/// A steel or rock construct is bound to its caster by VPE's break-link comp, but nothing checks that the caster
/// can still cast it. When the ability is lost (the psyring that gave it is taken off or destroyed), the
/// caster's constructs of that kind are killed, the same as breaking their link. This runs where VPE removes
/// abilities: when a psyring is taken off and when the caster's psycasts are reset.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
public static class Construct_EndsWithoutAbility
{
    public static readonly (ThingDef Definition, Type Ability)[] Constructs =
    [
        (Defs.VPE_SteelConstruct, typeof(Ability_Construct_Steel)),
        (Defs.VPE_RockConstruct, typeof(Ability_Construct_Rock)),
    ];

    [HarmonyPatch(typeof(Psyring), nameof(Psyring.Notify_Unequipped))]
    public static class PsyringUnequipped
    {
        public static void Postfix(Pawn pawn) => Check(pawn);
    }

    [HarmonyPatch(typeof(Hediff_PsycastAbilities), nameof(Hediff_PsycastAbilities.Reset))]
    public static class PsycastsReset
    {
        public static void Postfix(Hediff_PsycastAbilities __instance) => Check(__instance.pawn);
    }

    private static void Check(Pawn caster)
    {
        // Without VEF's ability comp there is nothing to judge by, so leave the constructs alone.
        if (caster is not { Dead: false } ||
            caster.Psycasts() is not { } psycasts ||
            caster.GetComp<CompAbilities>() is not { } comp)
        {
            return;
        }

        // VPE keeps a caster's constructs (and other things that raise its minimum heat) in this list.
        var constructs = psycasts.minHeatGivers
            .OfType<Pawn_Construct>()
            .Where(p => p is { Dead: false })
            .ToList();
        foreach (var construct in constructs)
        {
            var ability = Constructs.FirstOrDefault(c => c.Definition == construct.def).Ability;
            if (ability != null && !comp.LearnedAbilities.Any(ability.IsInstanceOfType))
                construct.Kill(null);
        }
    }
}
