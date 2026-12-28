using HarmonyLib;

namespace VPETweaks;

/// <summary>
///     Holds the mod's single Harmony instance, so other mods can find it and undo the patches with
///     <c>HarmonyPatcher.Harmony.UnpatchAll(HarmonyPatcher.Harmony.Id)</c>.
/// </summary>
public static class HarmonyPatcher
{
    public static readonly Harmony Harmony = new(BuildMetadata.PackageId);

    public static void Apply() => Harmony.PatchAll(typeof(HarmonyPatcher).Assembly);
}
