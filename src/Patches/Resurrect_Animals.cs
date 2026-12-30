using System.Reflection.Emit;
using HarmonyLib;
using JetBrains.Annotations;
using VanillaPsycastsExpanded;

namespace VPETweaks.Patches;

/// <summary>Resurrect can also target the corpses of animals; VPE only accepts humanlike ones.</summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[HarmonyPatch(typeof(Ability_TargetCorpse), nameof(Ability_TargetCorpse.ValidateTarget))]
public static class Resurrect_Animals
{
    private static readonly MethodInfo Humanlike = AccessTools.PropertyGetter(typeof(RaceProperties),
                                                                              nameof(RaceProperties.Humanlike))!;

    private static readonly MethodInfo IsAnimalCorpseMethod =
        AccessTools.Method(typeof(Resurrect_Animals), nameof(IsAnimalCorpse))!;

    public static bool IsAnimalCorpse(LocalTargetInfo target) =>
        target.Thing is Corpse { InnerPawn.RaceProps: { Animal: true, IsFlesh: true } };

    /// <summary>
    ///     Leaves VPE's humanlike check untouched and ORs our animal check onto its result, so other mods that look
    ///     for that instruction still find it.
    /// </summary>
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        foreach (var instruction in instructions)
        {
            yield return instruction;

            if (!instruction.Calls(Humanlike))
                continue;

            yield return new CodeInstruction(OpCodes.Ldarg_1);
            yield return new CodeInstruction(OpCodes.Call, IsAnimalCorpseMethod);
            yield return new CodeInstruction(OpCodes.Or);
        }
    }
}
