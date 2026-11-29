<div align="center">

<img src="docs/images/banner.png" alt="Franks Revenge" width="720">

**A short retro horror platformer by Two Dudes Games**

![Unity](https://img.shields.io/badge/unity-%23000000.svg?style=for-the-badge&logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=csharp&logoColor=white)
![Platforms](https://img.shields.io/badge/windows%20%7C%20macos-555555?style=for-the-badge)
![Status](https://img.shields.io/badge/status-playtesting-b3261e?style=for-the-badge)

![Visitors](https://visitor-badge.laobi.icu/badge?page_id=Lanny-MacMillan.Franks-Revenge)
![Last commit](https://img.shields.io/github/last-commit/Lanny-MacMillan/Franks-Revenge?style=flat-square)
![Commits](https://img.shields.io/github/commit-activity/t/Lanny-MacMillan/Franks-Revenge?style=flat-square&label=commits)
![Repo size](https://img.shields.io/github/repo-size/Lanny-MacMillan/Franks-Revenge?style=flat-square)

</div>

---

Two dudes. One beat-up car. A road trip with no plan and half a tank of gas.

Around midnight, the bridge out of town is just... gone. The only thing for miles is an old house with a cross on the roof, and a treehouse leaking green smoke.

*They should have stayed in the car.*

<div align="center">

| | |
|:---:|:---:|
| <img src="docs/images/intro.png" alt="The intro: two dudes driving at night" width="420"> | <img src="docs/images/worldmap.png" alt="Stranded at the broken bridge" width="420"> |
| The road trip | Stranded at the broken bridge |
| <img src="docs/images/house.png" alt="The house with a cross on the roof" width="420"> | <img src="docs/images/woods.png" alt="The dead woods and the treehouse" width="420"> |
| The house | The woods and the treehouse |

</div>

## The game

Pick your dude and work through a haunted property one locked door at a time. Find the keys, fight off what lives in the dark, and find out what's waiting at the top of that treehouse.

- **Explore** a haunted house, a woodshed, dead woods and a treehouse
- **Salt is your only weapon.** Throw it at ghosts, bats and worse
- **Puzzles and encounters** in every room, from riddles in the closet to something in the mirror
- **Platforming** up through the trees while the woods fight back
- **More than one ending.** Fight with skill, or fight with brains
- **No save points.** Beat it in one run

## Controls

| Action | Keys |
|---|---|
| Move | A / D or Left / Right |
| Jump | Space (hold for higher) |
| Throw salt | Left Ctrl or left mouse |
| Use doors, talk | Up, W or Enter |
| Next line of dialogue | Enter or Space |
| Pick a dialogue choice | Number keys or click |
| Pause | Esc or P (Pause → Controls shows them all in game) |

## Running the project

1. Install **Unity Hub** and Unity **6000.6.10f1** (Hub offers the right version when you add the project).
2. Clone the repo:
   ```bash
   git clone https://github.com/Lanny-MacMillan/Franks-Revenge.git
   ```
3. In Unity Hub, click **Add** and pick the `Franks-Revenge` folder.
4. Play it:
   - **The full game:** open `Assets/Level/Scenes/CreatedBy` and press Play.
   - **Straight into gameplay:** open `Assets/Level/Scenes/WorldMap`. The player, HUD and Game Over screen are created there and carried from room to room, so other rooms aren't playable on their own.
   - **Jump to any part of the game:** use the **Franks Revenge → Dev** menu, then press Play in WorldMap. It can start you at each boss, the fountain secret or the basement, and **Mobs Off** turns enemies off while you test a level.

## Project layout

| Folder | What's in it |
|---|---|
| `Assets/Code/Scripts` | Gameplay code, one folder per area (Level, Enemy, Basement, Menus, Audio...) |
| `Assets/Level/Scenes` | Every scene, from the splash to the outro |
| `Assets/Sprites` | Characters, mobs, rooms, story panels and UI |
| `Assets/Audio` | Music and sound effects, played through `Resources/SoundBank` |
| `Assets/Tests/Editor` | Automated tests |
| `Assets/Editor` | The Dev menu |

## Docs

- **[GAMEINFO.md](GAMEINFO.md)** is the full spoiler guide: the key path, every room and fight, the secret, the basement map, art credits and how to build a release.

## Tests

The project has 81 automated tests: build settings, sounds, save data, room setup, menus and screens, and full play-throughs of the doors, the boss fights and both endings.

Run them from **Window → General → Test Runner → EditMode → Run All**. They back up your save and put it back afterwards.

## Working on it

`develop` is the working branch and the source of truth. `main` is synced from `develop` when it's in a good state.

1. Pull the latest `develop`.
2. Make a branch named for the change, like `woods/new-mobs` or `bathroom/fight-tuning`.
3. Commit, push, and open a pull request into `develop`.
4. Nobody pushes straight to `develop` or `main`.

## Building a release

Builds go in `Builds/` (ignored by git). The steps for Windows and Mac builds and uploading to itch.io are in [GAMEINFO.md](GAMEINFO.md#building-a-release). On an Apple Silicon Mac, set the Windows build's **Architecture to x64**.

## Credits

<div align="center">

<img src="docs/images/twodudes.png" alt="Two Dudes" width="320">

**A Two Dudes game**

</div>

| | |
|---|---|
| Story & game ideas | Lanny MacMillan, Mike Irwin |
| Programming & development | Lanny MacMillan |
| Sprites, design & assets | Mike Irwin |

Music, fonts and a few textures come from third-party packs. They're all listed with their sources in [GAMEINFO.md](GAMEINFO.md#art-and-assets-to-replace).
