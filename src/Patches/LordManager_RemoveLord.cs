using HarmonyLib;
using JetBrains.Annotations;
using Verse.AI.Group;

namespace VPETweaks.Patches;

/// <summary>Lets <see cref="FactionReaction" /> know when departing traders have all left the map.</summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[HarmonyPatch(typeof(LordManager), nameof(LordManager.RemoveLord))]
public static class LordManager_RemoveLord
{
    public static void Postfix(Lord __0) => FactionReaction.Notify_LordRemoved(__0);
}
