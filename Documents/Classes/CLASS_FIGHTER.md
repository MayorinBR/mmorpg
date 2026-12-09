# Fighter

Updated: 2026-12-03. Status: **Planned**. Nothing is in the code yet. Everything below is **[Proposal]** unless marked otherwise.

## Already decided
- **[Decided]** Sixth base class, replacing Merchant in that position. Merchant stays as a separate class for later.
- **[Decided]** Unarmed or gloves only.

## Concept
Brawler who builds momentum with quick hits and releases it in a heavy strike.

- Role: melee damage first, off tank second, light crowd control.
- Why it is different: Swordman wins by enduring, Thief by avoiding, Fighter by **not stopping**.

## How it plays
1. Closes the gap with a dash.
2. Builds **Combo** (up to 5) with fast strikes.
3. Decides when to spend it: a single heavy blow, or keep the bonus and keep hitting.
4. Controls groups with a sweep (stun) or a palm push (knockback).
5. Loses Combo after a few seconds out of combat, so it is rewarded for chaining fights.

Theory: a builder and spender resource creates a choice every few seconds. A pure cooldown rotation only asks the player to press what is ready.

### Resource options
| Option | How it works | Cost to build |
|---|---|---|
| A. Combo (recommended) | Hits add points, finishers consume them | One component and a HUD counter |
| B. Momentum | Consecutive hits raise attack speed, no spender | Smaller, fewer decisions |
| C. None | SP and cooldowns like the other classes | No new system, weaker identity |

Spirit spheres are left for Monk and Champion.

## Weapons and equipment
- Bare hands or **Knuckle** weapons. The weapon type and its size modifiers already exist; no items do.
- First items: Leather Wraps, Iron Knuckles, Spiked Cestus (numbers wait until all classes are ready, as decided for balance).
- The Gloves armor slot stays an armor slot for every class. "Gloves only" means Knuckle weapons.
- No shield.

## Attributes
- Main: STR, AGI. Secondary: VIT, DEX.
- Job bonus at Job 50 (total 18, like the others): STR 6, AGI 5, VIT 3, INT 0, DEX 3, LUK 1.
- Weight bonus: +600.

## Damage profile
Physical melee, Neutral. No elements in the base class: they stay with the Mage and reach the Fighter through the Arcane Fist hybrid.

## Skill kit (80 possible levels, 49 points)
| Skill | Max | Type | Effect | Reuses |
|---|---|---|---|---|
| Iron Fists | 10 | Passive | More ATK bare handed or with Knuckles | Weapon mastery |
| Rapid Blows | 10 | Damage, builder | Two quick hits, adds Combo | Damage skill |
| Power Strike | 10 | Damage, spender | More damage per Combo point (needs Rapid Blows) | Damage skill |
| Leg Sweep | 10 | Damage, area | Hits around the Fighter, chance to stun | Area damage and stun |
| Palm Push | 5 | Damage | Knocks the target back | Knockback |
| Dash Step | 5 | Movement | Jumps to the target | Back Slide movement |
| War Cry | 10 | Buff | More STR for a while | Stat buff |
| Guard Stance | 5 | Toggle | Less damage taken, drains SP | Energy Coat |
| Reflexes | 10 | Passive | More Flee | Improve Dodge |
| Breathing Technique | 5 | Passive | HP and SP regeneration | Regeneration passive |

Most of the kit reuses effects that already exist. The new code is Combo and the dash toward a target.

## Merchant skills
The hexagon draft moved Mammonite and Cart Revolution to the Fighter when Merchant was going to be removed. Since Merchant stays, the recommendation is to leave them with Merchant (they depend on Zeny and a cart). War Cry takes the idea of Crazy Uproar.

## Strengths and weaknesses
- Strengths: sustained single target damage, mobility, light control.
- Weaknesses: no ranged attack, weaker when forced to stop, no healing besides Basic Heal and regeneration.

## Compared with Ragnarok Online
New class. The closest original reference is the Monk line, kept here as a hybrid and an advancement.

## Advancement [Design]
- Same class: Champion.
- Hybrids from Fighter: Shinobi (toward Thief), Monk (toward Acolyte).

## Implementation checklist
Create the branch `feature/fighter-class` before starting.

1. One data asset per class: allowed weapon types, weight bonus, basic attack behaviour. It avoids adding another class check in `PlayerCombatController`, `PlayerBlockController` and `WeightCapacityCalculator`.
2. Append `Fighter` to the end of `CharacterClass` (saves store the numeric index).
3. `ClassJobLevelBonusLookup`, `ClassSkillDatabaseLookup` with a new `FighterBase` asset, `ClassIconLookup`, `ClassTrialCatalog`.
4. Knuckle items and their entry in `WeaponAnimationCatalog`; unarmed and punch animations.
5. Passives and simple actives, using the existing effect handlers.
6. Combo component, HUD counter, Power Strike, Dash Step.
7. Icons, VFX, tests and play test.

## To decide
1. Resource: A, B or C?
2. Knuckle weapons, or the Gloves armor slot as the weapon?
3. Keep the 10 skill list, or change names and effects?
4. Does Fighter take any Merchant skill?
5. Role: pure damage, or a second tank?
