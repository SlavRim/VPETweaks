// The Vanilla Expanded Framework's ability system: the assembly is VFECore in 1.5 and VEF since 1.6.
// Its Ability and AbilityDef share their names with Royalty's, hence the aliases.

#if RW_1_6_OR_GREATER
global using VEF.Abilities;
global using VefAbility = VEF.Abilities.Ability;
global using VefAbilityDef = VEF.Abilities.AbilityDef;
#else
global using VFECore.Abilities;
global using VefAbility = VFECore.Abilities.Ability;
global using VefAbilityDef = VFECore.Abilities.AbilityDef;
#endif
