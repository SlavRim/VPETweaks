# Vanilla Psycasts Expanded Tweaks

<!-- DESCRIPTION:START -->
RimWorld mod that balances Vanilla Psycasts Expanded to be fair and reasonable.

Requires **Royalty**, **Vanilla Psycasts Expanded** and **Harmony**.

### Material costs

Royalty's eltex gear has no material cost, so it gives nothing back. It now costs:

| Item | Cost |
|---|---|
| Eltex staff | 35 plasteel, 8 eltex |
| Eltex helmet | 40 steel, 10 plasteel, 3 eltex |
| Eltex skullcap | 15 steel, 8 eltex |
| Eltex shirt | 25 hyperweave, 1 eltex |
| Eltex vest | 30 hyperweave, 3 eltex |
| Eltex robe | 50 hyperweave, 4 eltex |
| Eltex cape | 40 hyperweave, 4 eltex |

Vanilla Psycasts Expanded's recipes for the eltex clothes now take **hyperweave** instead
of any textile, in the amounts above.

### Smelting eltex weapons

Eltex weapons can be smelted at an electric smelter and return **half of their eltex** by default:
4 from the eltex staff, 2 from the eltex dagger, mace and sword, along with the usual
quarter of their metal. The share is configurable in the mod settings.

### Recycling eltex apparel

The tailoring benches get a **recycle eltex apparel** bill. It takes an eltex shirt, vest,
robe, cape or mask and returns half of the materials it was made from (configurable; fractions are
rounded randomly, so a shirt gives 1 eltex half of the time).

### Psycast balance (configurable)

- **Word of animals** cast on an animal that belongs to another faction is a hostile action: that
  faction loses goodwill with you (-30 by default, configurable), whether the animal is tamed,
  calmed or turns manhunter. Its traders on the map also leave. If you do it to that faction
  again, it turns hostile and its traders attack. Once the traders have left, the faction forgives the
  offense, so you can try again after you have regained its goodwill.
- Colonists ordered to **tame** an animal cast **word of animals** on it instead, when they know the psycast
  and can cast it. As usual, a failed cast can turn the animal manhunter.
- **Mind control** on a member of another faction is a hostile action: that faction loses goodwill with you
  (-30), its traders on the map leave (or attack, if you keep doing it), and its bestowing ceremonies are
  cancelled and the title denied. By default the favor that earned it is lost too, so the ceremony is
  not offered again (configurable).
- **Resurrect** always causes **resurrection psychosis**, regardless of how fresh the corpse is.
- Resurrection psychosis can no longer be cured by items such as healer mech serum. The only cure is
  **Health swap**, which now also moves the psychosis, and resurrection sickness, to the other target.
- **Time reversal** (age reversal) can now be cast on animals. It de-ages them by the usual ten years, but never
  below one year old: an animal younger than ten becomes one year old.
- **Craft psyring** can no longer be chosen as the psycast stored in a psyring, and neither can **resurrect**.
- **Resurrect** can now be cast on the corpses of animals.
- **Health swap** can now swap health between two animals of the same race, such as two squirrels (never an animal and a person).
- **Craft psyring** now has a cooldown of a whole year (60 days).
- **Resurrect** now has a cooldown of a whole year (60 days).
- **Health swap** now has a cooldown of 6 days.
- **Steel constructs** now carry bodies (never items): they rescue downed colonists to a bed, capture downed hostiles to a prisoner bed, and haul corpses to storage or a grave. Rock constructs already hauled everything.
- **Steel and rock constructs** can no longer be sold.
- **Steel and rock constructs** now die when their caster loses the ability to cast them, such as when the psyring that gave it is taken off.

### Links

- [Source code](https://github.com/SlavRim/VPETweaks)
<!-- DESCRIPTION:END -->