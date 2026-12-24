using HarmonyLib;
using JetBrains.Annotations;

namespace VPETweaks.Patches;

/// <summary>
/// Smelting an eltex weapon returns <see cref="Settings.SmeltYield"/> of the eltex it is made from,
/// instead of the fixed amounts in its smelt products.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[HarmonyPatch(typeof(Thing), nameof(Thing.SmeltProducts))]
public static class Thing_SmeltProducts
{
    public static void Postfix(Thing __instance, ref IEnumerable<Thing> __result)
    {
        var def = __instance.def;
        if (def.smeltProducts is null || def.costList is null)
            return;

        var cost = def.costList.Find(c => c.thingDef.defName == "VPE_Eltex")?.count ?? 0;
        if (cost == 0 || !def.smeltProducts.Any(p => p.thingDef.defName == "VPE_Eltex"))
            return;

        var eltex = def.smeltProducts.First(p => p.thingDef.defName == "VPE_Eltex").thingDef;
        __result = __result
            .Where(thing => thing.def != eltex)
            .Concat(Eltex(eltex, GenMath.RoundRandom(cost * Mod.Settings.SmeltYield)));
    }

    private static IEnumerable<Thing> Eltex(ThingDef def, int count)
    {
        if (count <= 0)
            yield break;
        var thing = ThingMaker.MakeThing(def);
        thing.stackCount = count;
        yield return thing;
    }
}
