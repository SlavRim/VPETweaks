using JetBrains.Annotations;

namespace VPETweaks;

/// <summary>
///     Holds for a steel construct. VPE's own <c>ThinkNode_Construct</c> only holds for the rock construct, so only
///     the rock construct ever works; <c>VPETweaks_SteelConstructCarryBodies</c> uses this to let the steel one carry
///     bodies.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
public class ThinkNode_SteelConstruct : ThinkNode_Conditional
{
    // Game assemblies are publicized, so the compiler sees the game's protected method as public.
    public override bool Satisfied(Pawn pawn) => pawn.def == Defs.VPE_SteelConstruct;
}
