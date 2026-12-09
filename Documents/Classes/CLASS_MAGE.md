# Mage

Updated: 2026-12-03. Status: **[Implemented]**.

## Concept
Spell caster with the highest elemental damage and the least room for mistakes.

- Role: magic damage first, crowd control second.

## How it plays
1. Keeps distance (spells reach 7).
2. Controls first: Frost Diver, Stone Curse, Fire Wall or Safety Wall.
3. Casts bolts on single targets and Fire Ball or Thunderstorm on groups.
4. Any hit or step cancels the cast, so positioning decides the fight.
5. Between casts, the basic attack is a short spell (range 4, 2 SP, uses MATK).

## Weapons and equipment
- Exclusive: Apprentice Book, Mage Staff, Druid Staff, Arcane Staff (they add MATK).
- Shared weapons can also be equipped.

## Attributes
- Main: INT (MATK, SP), DEX (cast time). Secondary: VIT.
- Job bonus at Job 50: STR 0, AGI 4, VIT 0, INT 8, DEX 3, LUK 3.
- Weight bonus: +200.

## Damage profile
Magical, ranged. Fire, Water, Electric and Ghost; the basic attack is Neutral. Single target, area and ground zones.

Elemental combos: a frozen target counts as Water (Electric 1.5x), a petrified one as Ground (Fire 1.5x).

## Skills (66 possible levels, 49 points)
| Skill | Max | SP | Type | Effect |
|---|---|---|---|---|
| Fire Bolt | 5 | 20 | Damage | Fire, 2 x MATK per level |
| Cold Bolt | 5 | 20 | Damage | Water, 2 x MATK per level |
| Lightning Bolt | 5 | 20 | Damage | Electric, 2 x MATK per level |
| Fire Ball | 5 | 25 | Damage | Fire area, radius 4 |
| Thunderstorm | 5 | 49 | Damage | Electric area, radius 4, long cast |
| Fire Wall | 5 | 40 | Zone | Fire barrier |
| Frost Diver | 5 | 21 | Damage | Water, chance to freeze |
| Stone Curse | 5 | 21 | Control | Chance to petrify (Red Gemstone) |
| Napalm Beat | 5 | 12 | Damage | Ghost area, radius 3 |
| Soul Strike | 5 | 30 | Damage | Ghost, 1.5x against Undead |
| Safety Wall | 5 | 35 | Zone | Blocks melee attacks (Blue Gemstone) |
| Sight | 1 | 10 | Reveal | Reveals hidden enemies |
| Increase SP Recovery | 5 | - | Passive | More SP regeneration |
| Energy Coat | 5 | 30 | Toggle | Less damage taken, drains SP (Job 35) |

## Unique mechanic
Cast time, interrupted by hits and movement.

## Strengths and weaknesses
- Strengths: biggest area damage, element choice, control tools, real build choices.
- Weaknesses: SP dependent, very exposed while casting.

## Compared with Ragnarok Online
Same skill list as the original, with maximum level 5 instead of 10 (Energy Coat has 5 levels instead of 1). The spell basic attack that costs SP is new.

## Advancement [Design]
- Same class: Elementalist.
- Hybrids from Mage: Arcane Archer (toward Archer), Arcane Fist / Bard (toward Fighter).

## Open points
- Element switching for the basic attack is not wired to any input.
- With most monsters weak to Fire, freeze then Lightning (1.5x) is no better than plain Fire (1.5x). **[Proposal]** Vary monster elements per region.
- At 0 SP the basic attack is unavailable. **[Proposal]** Allow a weak staff strike.
