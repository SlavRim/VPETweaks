using HarmonyLib;
using JetBrains.Annotations;

namespace VPETweaks;

/// <summary>
///     Adds the products of recipes with a <see cref="RecycleExtension" />, so they are stored
///     according to the bill like any other recipe product.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[HarmonyPatch(typeof(GenRecipe), nameof(GenRecipe.MakeRecipeProducts))]
public static class GenRecipe_MakeRecipeProducts
{
    public static void Postfix(ref IEnumerable<Thing> __result, RecipeDef? recipeDef, List<Thing>? ingredients)
    {
        var extension = recipeDef?.GetModExtension<RecycleExtension>();
        if (extension is null || ingredients is null)
            return;
        __result = __result.Concat(extension.MakeProducts(ingredients));
    }
}
