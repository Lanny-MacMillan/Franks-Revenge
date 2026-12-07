# Franks Revenge - Game Info

Spoiler guide: the key path, where everything is, how each fight works, and the secret.

---

## Setup

The two dudes are on a road trip when the bridge goes out, leaving them stranded at a haunted property: a house, a woodshed, a treehouse and a graveyard. Frank is up in the Treehouse, possessed, and he's the final boss.

- **Start:** CreatedBy → Title → **Intro** → Character Select → **WorldMap**. You start at the far left next to the car, by the broken bridge.
- **Difficulty:** START GAME asks **NORMAL** or **EASY** (both look the same, so Easy's baby treatment is a surprise) ("PICK ONE. NO TAKE-BACKS."; Up/Down or click, Enter, Esc to go back). It's locked for the whole run. Restart keeps it, and you pick again after quitting to the title.
  - **Easy:** every ghost you kill has a 50% chance to drop a heart (basement ghosts too), bats take two bites to cost a heart (the first just knocks you back), and beating Candy Dude, Frank or the Stash refills your hearts. After the credits, instead of Candy Dude's scare you get a rainbow and a big crayon "good job buddy!" (a recorded voice clip, `Audio/Voice/goodJobBuddy.wav`, the `goodJobBuddy` sound; add more clips to that sound and one plays at random).
  - **Easy also treats you like a little kid:** the menus switch to crayon handwriting, every letter a different crayon colour and a bit crooked, in baby talk (Paused → "time out!", Restart → "start over", Quit → "nap time", Game Over → "oopsie!", Try Again → "try again buddy!", the Stash's bar → "stinky fire", Frank's → "grumpy frank"). An "easy mode :)" tag sits top-right the whole run. Dialogue, the controls list and the codes screen stay normal so they're readable. The words live in `KidMode.cs` (`Words`).
- **Splash:** the Two Dudes logo fades in and builds, the dudes hop and high five (slap and flash), then it fades to the title. Any key skips.
- **Intro:** NES-style story panels (the road trip, the bridge gone, the house, green smoke from the treehouse), ending on "They should have stayed in the car." Frank stays a surprise. Enter, Space or click for the next line, Esc skips the whole thing.
- **Health:** 3 hearts. Getting hit knocks you back, flashes you red and gives you 1 second of invincibility.
- **Dying:** **Try Again** sends you back to the car at the start of the World Map. You **keep your keys and items** (and anything you've unlocked or solved), but enemies come back, so you have to fight your way back. **The Basement is a checkpoint:** die down there and Try Again starts you back at the bottom of the Basement stairs. **Restart** from the pause menu wipes everything.
- **Danger outside:** walking off the broken bridge (far left) or falling under the map is instant death.

## Controls

| Action | Key |
|---|---|
| Move | A / D or Left / Right |
| Jump | Space (hold for higher, tap for a short hop) |
| Throw salt | Left Ctrl / left mouse (a short arcing toss that lands about 1.5 units out; one every 0.3 s) |
| Use door / talk / interact | Enter, Up arrow or W (the house's front exit, an opening in the floor, is Down or S) |
| Dialogue: next line | Enter or Space |
| Dialogue: pick a choice | Number keys 1-9, or click |
| Pause | Esc or P |

In game, **Pause → Controls** shows all of these, plus the battle controls. The basement controls only appear there once you're in the Basement, so the switch to first person stays a surprise. **Back** or Esc returns to the pause menu.

**HUD:** hearts top-left, and the items you're carrying (keys, the cross, motor pieces) in one row centred along the top of the screen. The row shrinks to fit when you carry a lot, and it hides in the Basement.

### Cheat codes

**Pause → Codes**, type a code, press Enter. Typing a code again turns its cheat back off. Cheats are saved between runs (Restart doesn't clear them).

| Code | Cheat |
|---|---|
| `IDDQD` | **God Mode**: you still get hit (knockback, red flash, the invincible second) but never lose a heart, everywhere including the basement and the Candy Dude fight (falling off the bridge still kills you). Unlocking it slams a huge gold GOD MODE onto the screen (God of War gold with a blood-red edge), with a boom, a screen shake and three waves of rainbow confetti. A gold GOD MODE tag shines in the top-right corner while it's on, and Easy mode's crayon never touches it. |

Add a code in `Cheats.cs` (`Codes`), saved under its own PlayerPrefs key.

---

## Key path

**Kitchen → Bedroom → Woodshed → Bathroom → Attic → Treehouse → Basement**

Each door knob is colored to match its key.

| # | Key | Where you find it | What it opens |
|---|---|---|---|
| 1 | Kitchen key | House, 1st floor, at the far left end of the hall, past the (locked) kitchen door | Kitchen (1st floor) |
| 2 | Bedroom key | Kitchen, on the floor in the far left corner (get past **Skinny Dude**) | Bedroom (2nd floor) |
| 3 | Woodshed key | Bedroom: beat the **closet demon's riddles** | Woodshed (far right of the WorldMap) |
| 4 | Bathroom key | Woodshed: solve the **lever puzzle** and the key drops down the shelves | Bathroom (2nd floor) |
| 5 | Ladder to the Attic | Bathroom: beat **Candy Dude** | The bathroom becomes the wrecked bathroom with a rope ladder up to the Attic |
| 6 | Treehouse key | Attic, at the far end past the **bats**. Grab it and the floor drops you into the Bedroom | Treehouse (top of the tallest tree, at the far end of the woods) |
| 7 | Basement key | Treehouse: beat **or cure** Frank | Basement (1st floor, far right) |

Saved progress flags (PlayerPrefs): `kitchenDoor`, `bedroomDoor`, `woodshedDoor`, `bathroomDoor`, `treehouseDoor`, `basementDoor`, `closetDemonDone`, `woodshedSolved`, `bathroomCleared`, `frankDefeated`, plus the secret's flags listed below.

---

## The house

- Both hallways are about **twice as wide** as before, with the doors spread out. The art is Mike's, lengthened by repeating the plain wall/wainscot/floor and scattering copies of his wall marks.
- **1st floor**, left to right: Kitchen key (far left), Kitchen door, stairs up, front door (where you come in), Basement door.
- **2nd floor**, left to right: Bedroom door, stairs down, Bathroom door.
- Each hallway has two ghosts: one between the left door and the stairs, one on the long stretch to the right. A spirit lurks behind one end wall.

## Camera

- **Outside (World Map):** follows you, including up into the trees.
- **Inside:** the room fills the screen like an old TV. Small rooms (Kitchen, Bedroom, Bathroom, Woodshed, Treehouse) are a fixed shot; the hallways and the Attic slide sideways with you and stop at the walls. The camera never moves up or down indoors.

## The woods (World Map)

- The woods start right at the car and run about 80 units before you reach the clearing with the fountain and the house. They're about 2.5 times as long as before, and everything past them (house, graveyard, Woodshed) moved over to make room.
- **Climbable trees** are the lighter ones in front. Their branches are one-way platforms: jump up through them from below and land on top. The darker trees behind are just scenery.
- **Two ways through:**
  - **Ground:** run it. Ghosts patrol the forest floor, spirits lurk between the trees, and bats drop down from the branches overhead.
  - **Canopy:** climb the second tree and you can hop tree to tree high up, all the way to the Treehouse. The bats can't dive at you up there, but two spirits patrol the treetops. There are **2 hearts** hidden up there that give you a heart back. A heart looks faded while you're at full health and ignores you until you're hurt. They're back every time you return to the map.
- **The Treehouse** sits at the top of the last and tallest tree. Climb its branches, which zig-zag up both sides of the trunk, or come across the canopy.
- Falling doesn't hurt you; you just have to climb back up.

## Enemies and fights

### Ghosts (WorldMap and the house hallways)
- Ten ghosts drift back and forth outside (seven of them in the woods), plus two in each house hallway.
- Each takes **2 salt hits** to kill. They flash red on the first hit, and can't hurt you once they're dying.
- Touching one costs you a heart.

### Evil spirits (WorldMap and the house hallways)
- Where they are:
  - World Map: four in the woods (two of them up in the treetops), one in the graveyard, and one on the way to the Woodshed.
  - House: one lurks just behind each hallway's end wall.
- Purple horned spirits that hover in place until you come within about 6 units.
- They shiver and moan, then **chase you**, straight through anything in the way. They're a little slower than you, so you can outrun them.
- They give up once you're about 11 units away and drift back home.
- Touching one costs a heart, and then it backs off for a moment.
- **3 salt hits** to kill; each hit knocks it back.

### Skinny Dude (Kitchen)
- The kitchen looks empty when you walk in. Once you pass the fridge with your back to it, he's standing in the fridge light behind you.
- **He only moves while your back is turned.** Face him and he freezes instantly. He twitches while he moves.
- Touching him costs a heart, even while he's frozen. He then snaps back about 2 units, so he can't pin you in the corner.
- **How to get out:** grab the Bedroom key, turn to face him, **jump over him** and head for the door. He follows, but slower than you walk.
- After you have the Bedroom key, he just stands in the fridge light and stares. He's harmless.

### Closet demon (Bedroom)
- Walk up to the closet and talk to him. He asks **3 riddles**, each with 3 answers:
  - the dumb answer he's looking for (pass)
  - a clever answer he didn't expect (pass)
  - a really wrong answer, which sends you back to the start
- He remembers how many times you've tried and gets ruder each time.
- **Answers that pass:**
  1. *Built it, sold it, never used it...* → "An invisible guitar" or "A coffin"
  2. *What jumps higher than a five-story building?* → "A kangaroo on cocaine" or "Anything... buildings don't jump"
  3. *Neck but no head, two arms but no hands?* → "My uncle Gary after the lawnmower thing" or "A shirt". Riddle 3 is a placeholder until Mike's version.
- **Reward:** the Woodshed key drops, and the bedroom turns bloody.

### Woodshed levers
- There are 4 levers on the shelves. Each one flips only itself. The scratches on the wall show the pattern.
- **Goal:** Up, Down, Up, Up (left to right).
- **Each correct lever** drops the key two shelves, so you can see you're on the right track.
- **A wrong pull** jams the levers: they reset, the shelves slide back and the key goes back to the top.
- **Solution:** pull **Lever 1**, **Lever 3** and **Lever 4**, in any order.
- **Reward:** the Bathroom key lands on the floor (it can't be grabbed until it does).

### Candy Dude (Bathroom, turn-based)
- **Summoning him:** walk up to the mirror and say his name 3 times:
  - "Candy dude..." cracks it.
  - "Candy dude." splinters it.
  - "CANDY DUDE!" smashes it and starts the battle.
  - Walking away at any point resets the mirror.
- **Stats:**

| | HP | MP | Melee | Magic | Defense |
|---|---|---|---|---|---|
| You | 120 | 40 | 30 | 60 | 4 |
| Candy Dude | 220 | 35 | 25 | 50 | 5 |

- **Your moves:**
  - **Melee:** 0.3-1.5x damage.
  - **Magic:** costs 20 MP, 0.5-1.4x damage. The button turns back on once you're back to 20 MP.
  - **Heal:** restores 35.
  - **Defend:** big damage reduction for a turn.
- **Mana:** you get **5 MP back every turn**.
- **His moves:** blood rain and hook throws. He heals himself too (+30).
- **Hits:** both sides get knocked back and flash red.
- **Win:** the bathroom is wrecked (Cissy torn apart, head in the toilet), and a rope ladder drops from the attic hole.
- **Lose:** "Not Good Enough...", then you wake up back at the car with your keys and items, same as any Game Over.

### Frank (Treehouse, final boss)
- **The room:**
  - Climb to the top of the tallest tree at the far end of the woods to reach the Treehouse. Smoke pours out of the window while he's in there.
  - Frank twitches, then the possession kicks in.
  - The exit locks and his health bar appears. **45 HP; each salt hit does 1.** With holy water it's an easier fight (see the secret below).
- **Attacks** (he never uses the same one 3 times in a row):
  - **Spit:**
    - A wind-up, then a straight green spit aimed at you.
    - From phase 2 he also lobs 3 goo balls in an arc.
    - Goo splats on the floor.
  - **Belly-flop:**
    - He crouches, jumps toward where you're standing and lands with a screen shake.
    - The landing knocks **goo drips** loose from the ceiling. They swell for a moment, then fall.
    - One drip always lands above you.
    - From phase 2 the landing also sends **shockwaves** rolling along the floor both ways.
  - **Contact:** touching him hurts. If he pins you against a wall, you bounce out over him.
- **Phases:**

| Phase | HP | Speed | What changes |
|---|---|---|---|
| 1 | 45-31 | 1x | Straight spit, belly-flop with 3 drips |
| 2 | 30-16 | 1.15x | Adds arcing lobs, shockwaves, 5 drips |
| 3 | 15-0 | 1.35x | Straight spit plus lobs, **double** belly-flops, 6 drips |

- **Between attacks:** he shuffles toward you. That's your window to throw salt.
- **Killing him:** he flickers, then melts into a green puddle. The smoke outside stops, the exit unlocks and the **Basement key** drops where he melted.
- **Tips:**
  - Never stand still under the ceiling after he lands.
  - Jump the shockwaves.
  - Throw salt while he's resting or in the air coming at you.
  - Standing next to him kills you in about 6 seconds.
- **Dying:** Try Again puts you back at the car with your keys, and you have to make your way back up to the Treehouse.

### Bats (Attic and the woods)
- **In the woods**, 10 bats hang under the climbable branches. They work like the attic ones but only dive at you when you're **below** them, so standing on the branch a bat hangs from is safe.
- The attic is pitch dark. You carry a small glow, and the only other light comes up through the ladder hole and off the Treehouse key.
- **5 bats** hang from the rafters. In the dark you can only see their red eyes.
- **How they attack:**
  - Walk within about 3 units of one and it shivers for a split second.
  - Then it swoops down in a U-shaped dive and climbs back up to the rafters on the other side of you.
  - **They aim where you're heading, not where you are**, so walking straight on gets you hit.
  - Getting hit costs a heart. After a swoop the bat rests for a couple of seconds before it can go again.
- **How to beat them:**
  - Stop, or step back, when one shivers, and let it miss.
  - Or throw salt as it comes down. One hit kills it.
- **Saw blades:** two bloody saws run back and forth in slots in the floor:
  - one under the bats in the middle of the room;
  - one just before the drop to the Bedroom.

  They can't be killed, so jump over them. You can hear them grinding before you can see them.
- **Key:** grab the Treehouse key at the far end and the floor drops you into the Bedroom.

### Basement (first person, final boss)
- **Story:** before the dudes showed up, Frank (Matt) found a weird baggie down here and took one hit. That's what possessed him, and it's where the green smoke from the treehouse comes from. The thing in the baggie, **The Stash**, waits at the far end of the maze. Kill Frank and the Basement key drops out of his puddle; cure him and he tells you about the baggie and hands it over. (The baggie, the name and the ending lines were written with the basement in PR #31; Mike's notes only said "Doom/Wolfenstein-style maze, the end".)
- **Getting in:** the Basement door on the 1st floor (far right) needs the Basement key from Frank. Going down switches the game to first person.
- **Controls down here:**

| Action | Key |
|---|---|
| Walk forward / back | W / S or Up / Down |
| Turn | Q / E, Left / Right, or the mouse |
| Strafe (step sideways) | A / D |
| Throw salt | Left Ctrl, left mouse or Space |
| Go back upstairs | Enter, facing the wooden door behind where you start |

- **The maze:** stone corridors, black past a few metres. Your hearts carry over, and getting hit flashes the screen red and shoves you back. For the next second you can't be hurt: the screen pulses red, and spit flies straight through you.
- **Enemies:**
  - **Ghosts:** drift toward you **through walls** once they've seen you. 2 salt hits. Any still chasing you will follow you into the boss fight, so clear them or lose them on the way.
  - **Bats:** hang in the dark until they see you, then zig-zag in to bite and fly back up. You can only hit them while they're diving at you. 1 salt hit.
- **Traps (all on timers):**
  - **Spikes:** a few pins poke up first as a warning, then the whole row comes out.
  - **Crusher:** a weight on a chain that slams to the floor and slowly winds back up. Go under it right after it lifts.
  - **Green flame vents:** off for a couple of seconds, then a column of green fire.
- **The boss, "The Stash":**
  - Whatever was in Frank's baggie: a giant green flame with a face, rising out of a torn baggie, in a room at the far end of the maze.
  - **30 salt hits.** It sways side to side so you have to keep aiming.
  - **Attacks:** spits globs of green goo (1, then 3 in a fan), and every 4th attack calls in 2 ghosts (skipped if 2 or more of its ghosts are still out). A glob only hits if it passes within 0.22 of you, about the size of the glob itself.
  - **Below half health** it gets angry: faster swaying, faster goo, 5-glob fans.
  - **Tip:** strafe (A / D) sideways through the gaps in the fan, and clear the ghosts when they show up.
  - Once its health hits zero nothing can hurt you, and salt still in the air after you die doesn't count, so you can't get Game Over and the ending at once.
- **Kill or cure:**
  - **Normal salt** kills it. It burns itself out and leaves a scorched, empty baggie.
  - **With holy water** (from the fountain secret) your salt is blue. The bar becomes a **CURE** bar, and the green drains out of it until it's a harmless puff of smoke.
- **Ending:** the screen fades out, the ending text plays (it changes depending on kill or cure, and whether Frank was cured), then the **outro**: the house at sunrise, then you driving off. Frank rides in the back if you cured him, otherwise the back seat is empty. Then **THE END**, the credits (A Two Dudes game, with portraits of Lanny and Mike next to their names. Story & game ideas: Lanny MacMillan and Mike Irwin. Programming & development: Lanny MacMillan. Sprites, design & assets: Mike Irwin), then a few seconds of black silence, then Candy Dude screams in your face, then back to the title for a fresh run. Enter or Space skips each line, holding it speeds up the credits, Esc skips to the title.

Flags: `basementCleared` (boss beaten), `stashCured` (cured instead of killed).

#### Basement map (overhead, north up)

Drawn from the map text in `BasementMaze.cs`, which builds the level, so editing that text changes the real maze. Each square is 2 m; columns are letters, rows are numbers.

```
   ABCDEFGHIJKLMNOPQRSTU
 1 #####################
 2 #..G..#...T...#######
 3 #.###.#.#####.#######
 4 #.#...#.#.b.#.#######
 5 #.#.###.#.#.#F#######
 6 #.#..b.T#.#...#.....#
 7 #.#####.#.###B#.....#
 8 #..^..#.#...#.....X.#
 9 #####.#.###.#.#.....#
10 #.F...#.G.#.#.#.....#
11 #.#######.#.#.#######
12 #.#..b.^..#...#######
13 #.#.#########.#######
14 #S#..F..G..^..#######
15 #D###################
```

`S` start (facing north) · `D` door upstairs · `#` stone wall · `B` barred wall (see-through) · `G` ghost · `b` bat · `^` spikes · `T` crusher · `F` green flame vent · `X` The Stash, in the 5×5 chamber P6–T10.

No dead ends: one long winding path with two loops off it. The shortest route is 71 squares and 18 turns:

1. **Stairs:** start at B14 with the door behind you (B15). North to B10, east past the flame vent at C10.
2. **Long hall:** north at F10, west along row 8 through spikes (D8), then up the west hall to B2.
3. **Top:** east past a ghost (D2), down at F2, then east along row 6 past a bat (F6) and the crusher on the corner (H6).
4. **Middle shaft:** south to H10, ghost at I10, south at J10, west along row 12 past spikes (H12) and a bat (F12).
5. **Bottom gauntlet:** row 14 east: flame vent (F14), ghost (I14), spikes (L14).
6. **Approach:** north at N14 up to N8. The bars at N7 show a flame vent behind them. Turn east into the chamber.
7. **Boss:** The Stash is at S8, by the back wall.

Off the route: crusher K2, bat K4 and flame vent N5 in the north-east loop, and an empty middle loop down columns J–L.

---

## Secret: the fountain and the cross ("fight with skill or fight with brains")

Cure Frank instead of killing him.

1. **Get the Treehouse key first.** Until then the fountain next to the house is just "bone dry". Once you have the key, using the fountain tells you the pump was gutted and the parts were stashed around the property.
2. **Find the 3 motor pieces.** They only show up after you have the Treehouse key, so you have to go back to rooms you've already cleared:
   - **Gear:** Woodshed, sitting in the hole in the floor (bottom right).
   - **Spark plug:** Bedroom, on top of the closet wardrobe. Jump to grab it.
   - **Belt:** wrecked bathroom, behind the shower curtain. Stand at the tub, a bubble pops up, press up and the belt drops out.
3. **Fix the pump.** Use the fountain to put in the pieces you're carrying. It tells you how many are still missing. With all 3, the pump roars to life and water arcs over onto the **cross on the house roof**, which starts to glow.
4. **Fill a bottle.** Choose *Fill a bottle* to get **Holy Water**. You can come back and fill it later if you walk away.
5. **Fight Frank holding the holy water:**
   - Your salt turns **blue**.
   - His bar becomes a blue **CURE** bar that fills up with every hit instead of draining.
   - **He's easier, as the reward for finding the parts:** the CURE bar fills in **25 hits** instead of 45, his attacks run at **80% speed**, he rests **0.4 s longer** between attacks, and **2 fewer goo drips** fall per slam. He still goes through all three phases. All four numbers are on Frank in the Treehouse (Inspector: Cure Health, Cure Speed, Cure Extra Rest, Cure Fewer Drips).
   - The first time you throw salt after filling up, your dude says "Huh... my salt looks different." in a little bubble.
6. **Cure him.** When the bar fills, the green drains out of him and he's just Frank again: soaked, confused and swearing off whatever he found in the basement. He hands over the **Basement key**. Come back later and he's still chilling in the Treehouse.

Secret flags: `motorGear`, `motorPlug`, `motorBelt`, `fountainFixed`, `holyWater`, `frankCured`.

---

## Art and assets to replace

We want everything in the game to be our own. Until it is, these stand-ins keep development moving. Add to this list whenever something goes in that we didn't make, and cross it off when it's replaced.

### From asset packs and other people

| Asset | Where it's used | Source |
|---|---|---|
| Press Start 2P font | Menus, dialogue, HUD text | Free font (Google Fonts) |
| Schoolbell font (Font Diner) | Easy mode's crayon menus | Free font (Google Fonts, Apache 2.0, licence in `Fonts/Schoolbell`) |
| TextMesh Pro default resources | Text rendering | Unity |
| `texBasementStone`, `texBasementBars`, `texBasementFloor`, `texBasementCeiling`, `texBasementDoor` | Basement maze walls, barred walls, floor, ceiling and the door upstairs | Cut from SideScroll Worlds Castle Pack (Szadi art) |
| `sprSpikes_*` | Basement spike traps | Pixel Side-Scroller Animated Puzzle Elements (Thomas Feichtmeir "Cyangmou") |
| `sprCrusher_*` | Basement crusher on a chain | Pixel Side-Scroller Animated Puzzle Elements (Thomas Feichtmeir "Cyangmou") |
| `sprGreenFlame_*` | Basement green flame vents | fire assets, green flame (Retrope studios), shrunk down |
| `02.Fight_Till_Death` | All boss fights: Candy Dude, Frank, The Stash | CHAOS - a collection of music |
| `01.Calling_You_At_3AM`, `10.Farewell`, `15.Signing_Out` | Kitchen, Game Over, ending | Lost In Misery |
| `06.There_In_Spirit` | Church | Dark Ambient Soundscape |
| `Ambience_Janitory`, `Ambience_Cell` | Woodshed, Basement | Underground Facility Ambient Pack |
| `07.Cold_Draft`, `16.Room_With_The_Window_Open`, `15.Like_Echoes`, `14.Heartbeats`, `03.Silent_Noise` | World Map, house hallways, Bathroom, after the bathroom, Attic | Buried In The Noise |
| `Horror_Synth_Theme`, `Lofi_Creepy_Theme`, `Mysterious_Theme`, `Dark_Pulsating_Ambient` | Title, character select, Bedroom, Treehouse | Free Audio Asset Collection |

### Placeholders we drew to fill gaps (replace with Mike's art)

| Asset | Where it's used |
|---|---|
| `sprBat*` (hang, fly frames, eyes) | Attic bats |
| `sprHandSalt_idle`, `sprHandSalt_wind`, `sprHandSalt_throw` | Your hand and salt shaker in the Basement |
| `sprSaltBurst` | Thrown salt in the Basement |
| `sprStashFace`, `sprStashBaggie` | The Stash boss's face and the torn baggie (its body is the green flame from the fire pack) |
| `sprFrank_*` in `Greenbaum/Placeholder` | Frank's idle, spit, jump, land and melt frames |
| `sprMotorGear`, `sprMotorPlug`, `sprMotorBelt` | Fountain secret motor pieces |
| `sprHolyWater` | Holy water flask |
| `sprWaterDrop`, `sprHolyGlow` | Fountain spray and roof cross glow |
| `sprSmokePuff` | Treehouse window smoke |
| `sprAttic_placeholder` | Attic room background |
| `sprMirror_*`, `sprMirrorBreak_*` | Bathroom mirror cracking |
| `sprWallScratches` | Woodshed wall |
| `sprTalkBubble`, `sprContinueArrow`, `sprDialogueBox9Slice` | Talk prompt and dialogue box (the box is cut from Mike's sheet) |
| `sprDude1_battleDefend_*`, `sprDude1_battleDamaged_*`, `Dude1_*` battle clips | Dude1 in the Candy Dude fight (his overworld frames plus a generated shield glow and hit flash). His portal magic attack still shows the Dev Guy inside the portal |
| `sprToiletHead_DevGuy` | Dev Guy's head in the wrecked bathroom toilet when you play Dude1 (the art has Dude1's head baked in) |
| `sprArrowCover` | Black patch hiding the up arrow in the bathroom art until the ladder drops |
| `sprIntro_*`, `sprOutro_*` | Intro and outro story panels. Backgrounds are renders of Mike's World Map; the car, road, bridge, smoke, sunrise and tree silhouettes are ours |
| `sprParkedCar`, `sprBrokenBridge` | The car and the snapped bridge where you start on the World Map (you can walk out on the bridge and off the end) |
| `sprSawSlot` | The floor slot the Attic saw blades run in |
| `Audio/SFX/sfx*` (38 sounds) | Every sound effect: footsteps, jump, salt, enemies, doors, keys, traps, saw grind, menus, dialogue blips, the splash-screen high five, the ending jumpscare. Synthesized chiptune placeholders |

## Sound

Music and sound effects live in `Assets/Resources/SoundBank` (Inspector). Each scene has a track; boss fights switch to the boss track, and Game Over and the ending have their own. A blank clip is silence. Volume sliders for music and sound are in the pause menu.

Every area has music now.

## Tests

Run them before merging: **Window → General → Test Runner → EditMode → Run All** (about five minutes; the play-mode ones open and play scenes, so let it finish). They live in `Assets/Tests/Editor`.

- **Build scenes:** the game starts on the splash, every scene exists, and every scene a door, script or story scene asks for is in Build Settings.
- **Sound bank:** every sound and music track the code plays exists and has a clip; scene music points at real scenes and tracks.
- **Progress:** every flag the game saves is wiped by Restart (and by Dev → Reset Progress); volume and character choice are kept.
- **Rooms:** every room has the room camera, every door's spawn point is on the floor and on camera.
- **Gameplay data:** ghosts take 2 salt hits, salt is an arcing toss, climbable branches are one-way platforms, the player prefab has its helpers.
- **Play mode:** real door arrivals (one player, at the door, no drop), two tosses kill a ghost that can't hurt you while dying, hearts heal, the splash reaches the title.
- **Boss fights and endings:** curing or killing the Stash reaches the outro with the right Frank ending; losing to Candy Dude goes to the car and winning wrecks the bathroom; killing or curing Frank unlocks the exit and gives the Basement key.
- **Frank with holy water is easier:** killing takes his full 45 hits at full speed; curing takes 25 hits and he's slower.
- **Story and menus:** the outro picks the right drive-off panel for each dude and Frank's fate, Esc skips the intro and outro, and picking a dude saves the choice and skins the player.
- **Candy Dude fight on screen:** the battle sprites sit flat on their canvas and draw in the right order, the fight fits any screen shape, and in play both fighters are in front of the camera and on screen.
- **Pause and Controls:** the pause menu has a Controls button and a Back button, the Controls screen lists every action, and Controls / Back / unpause switch the right panels.
- **Screens:** the pixel font isn't wiped on build and has every regular character, and Game Over dims the whole screen.
- **Title scream:** coming from the splash, the title shows first and screams a beat later; quitting to the title is quiet.
- **Screen sizes:** the HUD, menus, intro, outro and credits laid out at 11 real screen sizes (16:9 from 720p to 4K, 21:9 and 32:9 ultrawide, 16:10, Surface 3:2, 4:3, 5:4), in both Normal and Easy (crayon). The item bar hugs the top, is centred, never covers the hearts or the GOD MODE / easy mode tags, and stays on one row with 1, 7 or 12 items; pause buttons (Codes included) fit without overlapping; the Controls and Codes screens, Game Over and the dialogue box fit with nothing piled on top of anything else; the longest dialogue line fits its box; every intro and outro line fits its box and stays on screen; credits fit the screen width. Measured by where the letters actually are, not their (often oversized) boxes.
- **Stash fight fixes:** a glob passing 0.35 to the side misses and one to the face hits, globs pass through you while you're invincible (and the screen pulses red), nothing hurts you once it's beaten, and salt landing after you die doesn't start the ending. The item bar hides in the Basement and comes back upstairs.
- **Difficulty:** bats take two bites per heart in Easy (2D and basement), hearts drop half the time in Easy and never in Normal (2D and basement ghosts, and you can pick them up), beating Candy Dude refills your hearts in Easy only, Start asks Normal or Easy before starting, Restart keeps the difficulty, only the title screen can set it, Easy menus are in crayon baby talk (one line, no grey box behind the buttons) while Normal ones aren't, all text uses the crayon font in Easy, and Easy ends with "good job buddy!" instead of the scare. The easy mode tag fits every screen without covering the item bar or the GOD MODE tag.
- **Cheat codes:** IDDQD toggles God Mode (wrong codes do nothing), typing it in Pause → Codes sets off the rainbow and shows the tag, God Mode stops damage, and cheats are backed up with your save during tests.

**Coverage:** the tests run about 53% of the game's code (`Assets/Code`). To check it: Window → Analysis → Code Coverage, tick *Enable Code Coverage*, then run the tests; the report lands in `CodeCoverage/` (ignored by git). Coverage needs the editor in Debug mode (the bug icon, bottom right).

The tests share the editor's save, so the play-mode ones back it up first and put it back afterwards, along with the Mobs Off setting. Any error logged while they play fails the test.

## Building a release

Player Settings: **Franks Revenge** by **Two Dudes**, version in *Version* (0.9.0 for the first itch build), icon `Sprites/Utility/appIcon.png` (the Two Dudes logo for now), no Unity splash. Builds go in `Builds/`, which git ignores.

- **Windows:** File → Build Profiles → Windows, **Architecture x64**. A Mac with Apple Silicon defaults to ARM64, which most PCs can't run. Zip everything in the build folder except `Franks Revenge_BackUpThisFolder_ButDontShipItWithYourGame`.
- **Mac:** File → Build Profiles → macOS. The app isn't signed by Apple, so players right-click it and choose **Open** the first time.
- **itch.io:** upload each zip and tick its platform (Windows / macOS). Bump the version for every upload.

## Testing shortcuts (Editor only)

Use **Franks Revenge → Dev** in the Unity menu, then press Play in **WorldMap**.

| Menu item | Sets you up for |
|---|---|
| Start At Bathroom Fight | Keys up to the Bathroom |
| Start After Bathroom Fight | Wrecked bathroom, ladder and Attic |
| Start At Frank Fight | Keys up to the Treehouse |
| Start At Fountain | Treehouse key plus all 3 motor pieces |
| Start At Frank Cure Fight | Fountain fixed, holy water in hand |
| Start At Basement (kill the boss) | Every key, Frank beaten, no holy water |
| Start At Basement (cure the boss) | Every key, Frank cured, holy water in hand |
| Reset Progress | Clears all keys and flags, and turns cheats (God Mode) off |

## Still to come
- Kitchen: gore "after" kitchen art (the other dude's head)
- Mike's final art for the bats, Frank, the roof cross, the motor pieces and the flask
- Our own music and sound effects
