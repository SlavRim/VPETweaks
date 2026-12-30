using HarmonyLib;
using JetBrains.Annotations;
using VanillaPsycastsExpanded.Technomancer;

namespace VPETweaks.Patches;

/// <summary>
///     Craft psyring can't be embedded into a psyring (unless allowed), and resurrect never can: they are removed from the
///     list of abilities to choose from.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[HarmonyPatch(typeof(Dialog_CreatePsyring), MethodType.Constructor, typeof(Pawn), typeof(Thing),
              typeof(List<VefAbilityDef>))]
public static class Psyring_Restrictions
{
    // VPE's own exclusion list (on the craft psyring def) is the constructor's third argument.
    public static void Prefix(ref List<VefAbilityDef>? excludedAbilities)
    {
        if (Mod.Settings.AllowPsyringSelfEmbed)
            excludedAbilities = null;
    }

    public static void Postfix(Dialog_CreatePsyring __instance)
    {
        __instance.possibleAbilities.RemoveAll(ability =>
            ability == Defs.VPE_Resurrect || (!Mod.Settings.AllowPsyringSelfEmbed && ability == Defs.VPE_CraftPsyRing));
    }
}
