# Thief

Updated: 2026-12-03. Status: **[Implemented]** (some VFX pending).

## Concept
Fast and slippery fighter who hits often and avoids being hit.

- Role: melee damage first, evasion and utility second.

## How it plays
1. Approaches hidden or opens with Stone Fling or Sand Attack.
2. Attacks with two daggers: the off hand adds a hit at 50% ATK, Double Attack adds more.
3. Poisons tough targets with Envenom.
4. Steals extra loot.
5. Escapes with Back Slide or Hiding.

## Weapons and equipment
- Daggers: Iron, Curved (level 3), Stiletto (level 5); each gives +1 AGI and fits the off hand.
- Other shared weapons can be equipped. The extra off hand hit is Thief only.

## Attributes
- Main: AGI (attack speed, Flee), STR. Secondary: DEX, LUK (crit).
- Job bonus at Job 50: STR 4, AGI 4, VIT 2, INT 1, DEX 4, LUK 3.
- Weight bonus: +400.

## Damage profile
Physical melee, Neutral. Poison (Envenom), Ground (Sand Attack), small physical ranged (Stone Fling). Mostly single target.

## Skills (55 possible levels, 49 points)
| Skill | Max | SP | Type | Effect |
|---|---|---|---|---|
| Double Attack | 10 | - | Passive | 5% chance per level to hit twice (dagger) |
| Envenom | 10 | 10 | Damage | Poison, 100% + 10% per level, chance to poison |
| Hiding | 10 | 10 | Toggle | Disappear from enemies |
| Improve Dodge | 10 | - | Passive | +3 Flee per level |
| Steal | 10 | 10 | Utility | Chance to take an item; not on bosses |
| Detoxify | 1 | 10 | Cleanse | Removes poison |
| Find Stone | 1 | 2 | Craft | Picks up a Stone (Job 20) |
| Stone Fling | 1 | 2 | Damage | 50% ATK, chance to stun (Job 15) |
| Sand Attack | 1 | 9 | Damage | Ground, chance to blind (Job 25) |
| Back Slide | 1 | 15 | Movement | Jump back (Job 35) |

## Unique mechanic
Dual wield and stealth.

## Strengths and weaknesses
- Strengths: attack speed, Flee, escape tools, loot.
- Weaknesses: poor area damage, fragile when Flee fails, low damage against large targets with daggers.

## Compared with Ragnarok Online
Mostly faithful. Dual wield is moved up from Assassin to the base class.

## Advancement [Design]
- Same class: Assassin.
- Hybrids from Thief: Arcane Trickster (toward Mage), Duelist (toward Swordman).

## Open points
- Dual wield is available at Thief, so Assassin needs another identity. **[Proposal]** Katar weapons and stealth bonus damage.
- Any class can equip two daggers (without the extra hit). **[Proposal]** Restrict the off hand slot to Thief.
- 3 of 10 skills still lack VFX.
