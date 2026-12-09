# Class Design: Shared Rules and Overview

Updated: 2026-12-03. One document per class sits next to this one. The same information is summarised in the `Classes - Base` and `Classes - Second` tabs of the design tracker.

## How to read the labels

- **[Implemented]** works this way in the game today (checked against code and data assets).
- **[Decided]** your design decision, not necessarily implemented.
- **[Design]** part of the hexagon design model, not implemented.
- **[Proposal]** a suggestion to accept, change or reject. Nothing marked this way is decided.

## Design theory used

- **Role triangle.** A class spends its power on damage, survival or utility. A clear class is strong in one, fair in a second and weak in the third.
- **Damage per second** = damage per hit x hits per second x hit chance. STR, INT and DEX raise the first term, AGI the second, DEX the third.
- **Survival** = effective HP (how much raw damage it takes to kill you) plus avoidance (Flee, block, range, control).
- **Identity comes from a mechanic, not from numbers.** Ammo, block, cast time or dual wield change decisions during a fight; +10 ATK does not.

## Roles at a glance

| Class | Primary role | Secondary | Range | Damage | Signature mechanic | Status |
|---|---|---|---|---|---|---|
| Novice | Generalist | Self sustain | Melee | Physical | Small version of every stat buff | Implemented |
| Swordman | Tank | Melee damage | Melee | Physical, Fire | Innate block | Implemented |
| Archer | Ranged damage | Mobility | Long | Physical | Arrows as ammunition | Implemented |
| Mage | Magic damage | Control | Long | Magical, 4 elements | Cast time and spell basic attack | Implemented |
| Acolyte | Support | Anti Undead | Short to mid | Holy, Physical | Healing and buffs | Implemented |
| Thief | Melee damage | Evasion, utility | Melee | Physical, Poison, Ground | Dual wield and hiding | Implemented |
| Fighter | Melee damage | Off tank | Melee | Physical | Combo (proposal) | Planned |

Merchant exists in the code with 2 skills. **[Decided]** it is no longer one of the six base classes and will become a separate class later.

## How to read the advancement lists
Each base class has one same class advancement and two hybrids. **[Design]** The arrow directions match `Classes.pptx`. An arrow such as Swordman to Fighter is read here as "starts as Swordman and borrows from Fighter" (Barbarian). Please confirm this reading.

## Rules shared by every class [Implemented]

| Value | Formula |
|---|---|
| ATK (status) | s + (s/10)^2 + LUK/5, where s = STR, or DEX with a ranged weapon |
| MATK (status) | midpoint of INT + (INT/7)^2 and INT + (INT/5)^2, plus weapon MATK |
| DEF | 0.8 x VIT |
| MDEF | INT + VIT/5 + DEX/5 + Base Level/4 |
| Hit / Flee | Base Level + DEX / Base Level + AGI |
| Crit | 1 + 0.3 x LUK; a critical hit always lands |
| ASPD | 100 + 0.25 AGI + 0.1 DEX, cap 190 |
| Max HP / SP | base 100 / 50; +1% per VIT / per INT |
| Cast time reduction | (DEX x 2 + INT) / 530 on the variable part |
| Status resistance | (VIT + 3)% |

- **Flinch:** every hit stops the player for 0.3 s and cancels a spell being cast. Walking also cancels a cast.
- **Skill points:** 1 per Job Level. Novice earns 9 (Job 10); a first class earns 49 (Job 50).
- **Earlier tier skills** stay learned and usable after a class change, but cannot be upgraded.
- **Weapon size modifiers** apply to physical damage only.

| Weapon | Small | Medium | Large |
|---|---|---|---|
| Dagger | 100% | 75% | 50% |
| One handed sword | 75% | 100% | 75% |
| Two handed sword | 75% | 75% | 100% |
| Axe | 50% | 75% | 100% |
| Mace | 75% | 100% | 100% |
| Spear | 75% | 75% | 100% |
| Bow | 100% | 100% | 75% |
| Book | 100% | 100% | 50% |
| Knuckle | 100% | 100% | 75% |
| Unarmed, Rod | 100% | 100% | 100% |

## Findings that affect class balance

1. HP and SP are identical for every class and do not grow with level. A Mage is as durable as a Swordman before stats and block.
2. Most weapons can be equipped by any class, so weapons do not yet define classes.
3. Basic Heal gives 10 HP at every level; levels 2 to 5 spend points for nothing.
4. Most monsters take 1.5x Fire damage and 0.5x Water damage, so Fire is the best choice almost everywhere.
5. Mage element switching exists in code but nothing calls it, so the basic attack is always Neutral.
6. No Mace and no Knuckle items exist, although both weapon types exist in code.
7. There is no party system, so support skills only affect the caster.

**[Proposal]** Fix 1 and 2 with one data asset per class (HP/SP growth, allowed weapon types, weight bonus). Adding a class then means adding data instead of editing several `switch` statements, which is the Open/Closed principle.
