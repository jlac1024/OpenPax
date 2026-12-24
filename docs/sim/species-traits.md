# Species traits: what each does, and what is off

Every species feature of the port compared with the original's rules
(2026-12-23, after issue 10).

## To fix

1. **Psychic species do not see every system** (issue 10). The original
   gives them full sight of each system as the galaxy is made; the port left
   that step out. Fixed (2026-12-23, after 0.1.10). Games saved before the
   fix keep the sight they were saved with.
2. **Upkeep of ships made by another species.** A stolen or traded ship
   keeps its maker, and the original takes the nomad discount
   from the maker. The port takes it from whoever holds the ship in
   `Fleet.Upkeep`, the recount in `Game.Research.cs` and the computer
   player's `Fleets.Upkeep`, and shows it that way in `DesignPreviewPane`.
   So nomads pay 80 percent for a captured ship where the original charges
   the full cost, and others pay the full cost for a captured nomad ship
   where the original charges 80 percent. `Design.Upkeep` already has the
   original's rule. Not fixed yet.
3. **Network check does not cover traits.** A player's part of the state
   hash has the species' id but not its traits, rates or research levels.
   Two machines that disagreed about a designed species would be noticed
   only once play differed. No case of this is known; the lobby sends the
   whole species. Port only, not a difference from the original.

A related small difference: the original forgets a ship's maker when a game
is loaded (the ship then counts as its holder's), while the port's own saves
keep it.

## Works as the original, but not as the game's help says

- **Aquatic**: the help promises a 20 percent defense bonus. The original
  gives 10 percent, and in battle that is averaged with ECM.
  The 20 percent speed bonus is right. Kept; a candidate for a fix toggle.
- **Predator**: "25 percent on all attacks" is a quarter more accuracy, not
  damage.
- **Nomad**: abandoning a colony gives one transport per ten population plus
  one more. Nomad ships also repair a fifth faster, which the help leaves
  out.
- **Temperature tolerance**: the designer has no control for it. A designed
  species keeps that of the species it started from.

## Checked and the same

| Trait | What it does |
|---|---|
| Anaerobic | any atmosphere is breathable; no atmosphere points in the designer |
| Subterranean | any temperature suits |
| Psychic | defense against spies doubled (sight: see above) |
| Predator | attack a quarter higher; relations -3; computer research leans to weapons |
| Aquatic | combat speed +20 percent, defense +10 percent |
| Warrior | a fifth more experience, new ships start at level 2, no academies or training bases, holds longer before retreat; relations -2 |
| Scientist | 1 in 10 chance of a free follow-on tech; relations +3 |
| Politician | governors start at 4 percent and grow by 2 to 30 (others 2, 1 and 25); advisors 2 points better; relations +2 |
| Spy | mission chance doubled, in the mission window too |
| Builder | improvements, installations and ship specials cost 80 percent to build |
| Nomad | own ships' upkeep 80 percent, repair +20 percent, transports on abandoning; relations -1 |
| Merchant | trade treaty income doubled; relations +1 |

Also the same: atmospheres and temperature in habitability (growth, credits
aside, construction and maximum population), the homeworld made to suit the
species, the five rates at 10 percent a point, the five research levels (125,
100 or 75 percent cost), the computer players' research shares and choice of
planets, and the designer's points, limits and defaults.

Issue 2 (Custom cannot be picked until a species has been designed) is also
how the original behaves.
