# Phantastic Fixers (Proyecto II)

A 2D local co-op Unity game for two players on one keyboard. An Exorcist and a Handyman keep a haunted house standing until 06:00. This is a university project for group A2, made by two devs and one artist in two weeks.

## Source of truth

The team plan and the GDD are Claude Docs. Read them with the Claude Docs tools, not with web fetch, because they are private.

- Team plan (English): https://claude.ai/artifact/6D8UTTKVRaYQo9CJSfug4a. It has the steps per person, the base API, the folder rules and the cut order.
- GDD (Spanish): https://claude.ai/artifact/YSysLhAm1Ze93ZSXUToCsF

If this file and the plan disagree, the plan wins. Read the matching plan section before starting a step.

## How to work with me (Dev 1)

- I am a C# beginner. Write simple code with plain `//` line comments. Don't use `<summary>` XML comments or advanced patterns unless they are needed.
- Give me the steps and the code in the chat. Don't edit, create or delete project files yourself unless I ask you to. I make the changes in Unity and in the editor myself.
- Go one plan step at a time (A1, A2, …). Say which files change and where each script goes.
- I present in Spanish. Write code, comments and commits in English.
- Commit or push only when I ask.

## Team and deadlines

- **Dev 1 (me):** builds the base first (phase A), then gameplay (B), integration (C) and finishing (D). Owns `main`.
- **Dev 2:** has no Claude. Starts only after the base is done, works on branch `dev2`, and is done by Fri 11 Dec 2026. Dev 2's commits are not reviewed, so check their work when merging `dev2`.
- **Artist:** delivers files, and Dev 1 imports them into Unity.
- **Deadlines:**
  - GDD as "GDD Proyecto 2.pdf": Sun 13 Dec 2026
  - Package, executable and a 6–8 min video: Wed 16 Dec
  - Presentation: Fri 18 Dec
  - Content freeze: 13 Dec

## Tech setup

- Unity **6000.3.19f1** with the Universal 2D (URP) template, the new Input System (`Keyboard.current`) and TextMeshPro. No external plugins.
- Orthographic camera size 5.4 at 100 pixels per unit (1920×1080), plus a `CameraFit` script for 16:10.
- Sorting layers: Background, Damage, Front, Characters, Ghosts.
- Lights out uses Unity 2D lights: the Global Light 2D is dimmed, the players carry lanterns and the ghosts glow.
- Balancing lives in ScriptableObjects: ItemData, DamageData, GhostData and NightSettings.
- Characters face left or right with `flipX`, so the UI above their heads is not mirrored.

## Folders and ownership

```
Assets/_Game/
  Art/  Audio/  Data/  Prefabs/  Scenes/  Scripts/  Fonts/
  Scripts/  Core, Player, Items, House, Ghosts, Minigames, Doll, UI
  Scenes/   StartScreen, House, Test/
```

- **Dev 1:**
  - Scripts/Core, Player, Items, House and Ghosts
  - `Minigame.cs` and `MinigameTester.cs`
  - Data
  - Project Settings, Build Settings, sorting layers and tags
  - `Scenes/House.unity` (only Dev 1 edits it)
- **Dev 2:**
  - The rest of Scripts/Minigames, plus Scripts/Doll and Scripts/UI
  - Prefabs/Minigames, UI and Doll
  - `Scenes/StartScreen.unity` and `Scenes/Test/Dev2_*`
- **Branches:** `main` is Dev 1's. `dev2` is Dev 2's, and Dev 1 merges it at least every second day.
- **House objects:** everything for the house is built as a prefab and placed in House.unity by Dev 1.

## Base API (Dev 2 codes against this, so keep it stable)

- `PlayerKeys` has `GetPressedDirection()`, `IsHeld(Direction)` and `InteractPressed()`. All key reading goes through it.
- `Minigame` is the base class:
  - fields `timeLimit`, `keys` and `timeLeft`
  - overrides `OnStart()` and `OnPlay()`
  - result calls `Succeed()` and `Fail()`
  - internal methods `StartMinigame(PlayerKeys, float extraTime, System.Action<bool>)` and `Cancel()`
- `Interactable` has `CanInteract(PlayerController)` and `Interact(PlayerController)`.
- `PlayerController` has `role`, `Keys`, `IsBusy`, `IsPossessed` and `StartMinigame(prefab, extraTime, OnFinished)`.
- `GameManager.Instance` has:
  - values `HouseHealth` (0–100), `ClockText`, `IsPlaying`, `Stars` and `LoseReason`
  - methods `LoseGame`, `PauseGame`, `ResumeGame`, `RestartNight` and `GoToMainMenu`
- Other singletons:
  - `Inventory.Instance.GetCount(item)`
  - `Backpack.Instance.Charge` and `.MaxCharge`
  - `AudioManager.Instance.PlaySFX(clip)`
- Minigames use `Time.deltaTime` and never change `Time.timeScale`.

## Game rules (short version)

- **Win and lose:** you win when the clock reaches 06:00 (about 5 real minutes) with house integrity above 0%. You lose at 0% integrity or when the doll gets out. The rating is 0–3 stars by remaining integrity (`oneStarHealth`, `twoStarHealth`, `threeStarHealth` in NightSettings; below `oneStarHealth` you still win, with 0 stars).
- **Ghosts:**
  - They appear at fixed spawn points, at most one per room, and more often later in the night.
  - They never leave on their own. Every few seconds each one breaks something on its floor, or on another floor if its floor is full.
- **Exorcism:**
  - A successful exorcism gives backpack charge.
  - On a failure the ghost stays, and its type effect happens:
    - Wrecker: 2 more damages
    - Thief: steals 3 items
    - Possessor: possesses the Handyman. Freeing him means exorcising it, and that also works in the dark.
- **Crafting:** the Exorcist crafts materials with keys 1–5 anywhere, and they go straight into the shared inventory. All materials are single use, one per repair:

  | Key | Material | Fixes |
  | --- | --- | --- |
  | 1 | Wood | Wall hole |
  | 2 | Glass | Window |
  | 3 | Pipe | Leaking pipe |
  | 4 | Wrench | Toilet |
  | 5 | Hammer | Floorboards |

- **Damages:**
  - They sit at fixed spots, each with its own overlay sprite, and drain integrity over time.
  - A failed repair costs a fixed penalty, and the material is kept.
  - Per damage type: drain, penalty, frequency weight and minigame.
  - The electrical box works like a damage with no material, 0 drain and 0 penalty.
- **Lights out:**
  - At random times the whole house goes dark.
  - No exorcism in the dark, except freeing the Handyman, and ghosts break things faster.
  - The Handyman fixes the electrical box to end it.
- **Bonus items:** holy water gives more time in the next exorcism, and the cross means the next failed exorcism has no effect. They spawn at random pickup points, are picked up by walking over them, and are used automatically.
- **Doll room (attic), changed by the team on 15 Dec, replaces the plan:**
  - 20 s and 40 s: the creepy music box plays once each
  - 50 / 55 / 60 s: a knock each time, and the door bulges more (artist's layers `doll-1`, `doll-2`, `doll-3`)
  - 65 s: the doll breaks out (`doll-4`, break sound), is seen for about 2 s, then the game is over
  - The players never open the door. Interacting at the door (both players) resets everything.
- **Controls (keyboard only):**
  - Exorcist: WASD, E, and 1–5 for crafting
  - Handyman: arrow keys, plus Enter or Right Ctrl
  - Esc pauses.
  - Minigames use the player's own keys and appear above the player's head.
- **Nights:** three nights, each harder. Retry repeats the night, Play starts with night 1.

## Current status

Claude keeps this list up to date as a to-do list. The plan's day targets are soft; only the hard deadlines above count.

### Phase A: the base

- [x] A1 Project and repo: Unity project, .gitignore, GitHub repo, `Assets/_Game` folders (with `.gitkeep`), sorting layers, `House.unity` in the build list, TMP essentials, Dev 2 invited
- [x] A2 House scene with boxes: camera + `CameraFit`, `Floor` and `Staircase` prefabs in `Prefabs/World`. Placeholder layout: floor lines at y −4.5 / −1.5 / 1.5, walk limits ±8.5, stairs basement→ground on the right (5.5 → 7.5), ground→top on the left (−5.5 → −7.5)
- [x] A3 Players: `PlayerKeys`, `PlayerController` (walk, limits, stairs, `flipX`), `Exorcist` and `Handyman` prefabs (boxes 0.8 × 2, pivot at the feet, `MinigameAnchor` at y 2.6). Tested with two players.
- [x] A4 Interacting: `Interactable` (abstract; `interactRange`, virtual `GetFloor()`, virtual `CanInteract`, abstract `Interact`), `Floor.GetFloorAt(y)`, `PlayerController.TryInteract` + public `FindNearestInteractable()`
- [x] A5 Minigame kit: `Minigame` (protected `keys`/`timeLeft`, `OnStart`/`OnPlay`, `Succeed`/`Fail`, public `StartMinigame`/`Cancel`, optional `timeBar`, pauses when `Time.timeScale == 0`), `PlayerController.StartMinigame`, `MashMinigame`, `MinigameTester` (T start, C cancel), prefabs `MG_Template` (world space canvas 300×150 at scale 0.01, pivot bottom, sorting layer Ghosts order 100) and `MG_Mash`, test scene `Scenes/Test/MinigameTest.unity`. Dev 2 could start minigames from here if A6–A8 take longer.
- [x] A6 Data files: `ItemData` (`ItemKind`, `craftKey`, `chargeCost`), `DamageData` (material, minigame, drain, penalty, weight, break sound), `GhostData` (`GhostType`, minigame, `spawnWeight`, `effectAmount`), `NightSettings` (all per-night balancing). Placeholder assets in `Data/Items` (7), `Data/Damages` (6, incl. ElectricalBox with 0/0/0), `Data/Ghosts` (3), `Data/Nights/Night1`. All minigames are `MG_Mash` for now; sprites, icons and sounds are empty until the art arrives. Values get balanced in C4.
- [x] A7 Core: `GameManager` (`GameState` Playing/Paused/Won/Lost, `HouseHealth`, `DamageHouse`, `NightProgress`, `ClockText`, Esc pause, stars, `LoseReason`, optional pause/win/lose panels, `SkipTime` for tests), `Inventory` (`GetCount`, `IsFull`, `Add`, `Remove`), `Backpack` (`Charge`, `MaxCharge`, `AddCharge`, keys 1–5 craft), `AudioManager` (`PlaySFX`, `PlayMusic`; prefab `Prefabs/Core/AudioManager`, also in MinigameTest), `DebugInfo` text. In House.unity: `Managers` object (GameManager, Inventory, Backpack, AudioManager child), `DebugCanvas` + EventSystem. `PlayerController` stops while not `IsPlaying`.
- [ ] A8 Hand over: `DEV2_START.md` in the repo root explains setup, test scenes (`Dev2_Minigames` from MinigameTest, `Dev2_House` from House) and the API. Open: tell Dev 2 "Base ready". If the base API changes, update that file too.

### Phase B: gameplay

- [x] B1 Damages: `DamageSpot` (Interactable; `data`, `brokenVisual` on layer Damage, `bubble` on layer Front behind the players with `bubbleIcon` + placeholder `bubbleText` hidden once the material has an icon; drain while broken; handyman only; material checked before and used up on success; fail = `failPenalty`; public `Break()`, `IsBroken`), `DamageManager` (`BreakRandom(floor)` weighted per spot, skips weight 0; `BreakSomething(floor)` falls back to any floor). Prefab `Prefabs/World/DamageSpot`, 9 placeholder spots under `House/DamageSpots` (ElectricalBox at basement x −7.5). Test objects and `TestInteractable` deleted.
- [x] B2 Ghosts: `GhostSpawnPoint` (one per room, `CurrentGhost`), `GhostSpawner` (singleton, interval lerps start→end by `NightProgress`, type weighted by `spawnWeight`, `SpawnGhost()`), `Ghost` (Interactable, exorcist only; `Setup(data, point)`; breaks via `BreakSomething(GetFloor())` every `breakInterval`, not while being exorcised; success = charge + destroy; fail = retry pause + effect: Wrecker breaks `effectAmount`, Thief `Inventory.RemoveRandom`, Possessor only logs until B3; placeholder colours red/yellow/cyan). Prefab `Prefabs/Ghosts/Ghost` (Visual circle at y 1.3, layer Ghosts). 6 placeholder points under `House/GhostSpawnPoints`. Test key N = new ghost.
- [x] B3 Possession: `PlayerController.FailMinigame()` (Cancel + callback false) and `SetPossessed(bool)`; `Ghost` Possessor fail effect flies into the handyman (`IsPossessing`, follows him, frees its spawn point, no breaking while inside, `GetFloor` = his floor), one possession at a time, freeing = exorcise that ghost (success frees + charge, failure = retry only). Dark exception comes in B5.
- [x] B4 Bonus items: `BonusPickup` (picked up by any player on the same floor within `pickupRange`, stays if the inventory is full; placeholder colours blue/yellow), `BonusSpawner` (singleton, `points` Transform array, one item per point, every `bonusSpawnInterval`, `SpawnBonus()`), `Inventory.UseBonus(kind)`. Holy water is used when an exorcism starts (`holyWaterExtraTime`), the cross on a failed exorcism (not while possessing, not for repairs). Prefab `Prefabs/World/BonusPickup` (layer Front, order 20). 5 placeholder points under `House/BonusPoints`. Test key H = new bonus item.
- [x] B5 Lights out: `LightsOutManager` (singleton on Managers; random timer `lightsOutMin/MaxInterval`, `StartLightsOut()` breaks `Spot_ElectricalBox`, ends when the box is no longer broken; fades the Global Light 2D to `darkIntensity` 0.15), `DarkOnlyLight` (in `Scripts/House`; a Light2D only on while dark): `Lantern` spot lights on both player prefabs (radius 2, warm), `Glow` on the ghost prefab (radius 1.2). `Ghost`: no exorcism in the dark unless possessing, `breakIntervalDark` (long timers cut short when it gets dark). UI and TMP texts stay bright (unlit). Test key L = lights out; debug text shows DARK.
- [x] B6 Core loop playable: Dev 1 built the minigames (Dev 2 hadn't started), assigned them and playtested. Repairs: WallHole `MG_TimingBar`, Window `MG_TimingQuick`, Pipe and Toilet `MG_Crank`, Floorboards `MG_Mash`, ElectricalBox `MG_ArrowSequence`. Ghosts: Wrecker `MG_TimingQuick`, Thief `MG_ArrowSequence`, Possessor `MG_TimingBar`. New `NightSettings.firstGhostDelay` (5 s; `GhostSpawner` uses it for the first ghost), `spawnIntervalStart` 20. Stars: below `oneStarHealth` (25) a win gives 0 stars.

### Dev 2's tasks, done by Dev 1 (from 5 Dec)

Dev 2 hasn't started, so Dev 1 builds these on `main`, in the plan's order.

- [x] Arrow Sequence (`ArrowSequenceMinigame`, `MG_ArrowSequence`): one big arrow at a time; after a right key it hides for `gapTime` (0.15 s, keys ignored), then the next random one appears (repeats allowed); 4–6 arrows, wrong key fails. Placeholder sprite `Art/UI/Arrow_Placeholder.png` (white, points up, turned in code).
- [x] Timing Bar (`TimingBarMinigame`): marker moves back and forth, interact in the green zone = hit, outside = fail; after a hit the zone darkens and doesn't count again until the marker has left it (no mashing); keys ignored in the first frame (the interact key that started it). `MG_TimingBar` (exorcisms: 3 hits, 6 s, zone 0.2, speed 1.5, hit counter) and the prefab variant `MG_TimingQuick` (repairs: 1 hit, 3 s, zone 0.2, speed 1.8, counter hidden by code).- [x] Crank (`CrankMinigame`, `MG_Crank`): Up, Right, Down, Left clockwise, 3 turns in 5 s; wrong keys don't count; handle turns smoothly (`handleSpeed` 900), `NextArrow` shows the next key, `TurnsText` counts full turns. `GetAngle` is duplicated in Arrow Sequence and Crank: merge it when the key icons come.
- [x] HUD: `Prefabs/UI/HUD` (overlay canvas, scale with screen size 1920×1080, match width 0) placed in House.unity. `HUD.cs` (health bar + % rounded up, clock top right, charge bar + text) and `ItemSlot.cs` + prefab `Prefabs/UI/ItemSlot` (icon or placeholder name, count, key and cost only for craftable items, see-through at 0, cost red when the charge is too low). Top left health, top right clock, bottom left charge + 5 material slots, bottom right holy water + cross.
- [x] Doll room: `DollRoom` (`Scripts/Doll`, Interactable, singleton) + prefab `Prefabs/Doll/DollRoom`, rewritten on 15 Dec to the new rule above and tested. Placed in the attic at 0 / 2 (scene root). `stages` = `doll-1`…`doll-4` (full-size layers, children at 0 / −2, Background 10, `Sprite-Unlit-Default` so they glow in the dark); the closed door is painted in the background. Music at `firstMusicTime` 20 / `secondMusicTime` 40, knocks from `firstKnockTime` 50 every `knockPause` 5, doll visible for `showTime` (3, set to 2 in House), then `LoseGame(DollEscaped)`. Interact resets everything (`checkSound`). `interactRange` 1.6. Test key U = doll +20 s.
- [x] Panels: `PausePanel`, `WinPanel`, `LosePanel` in `Prefabs/UI` (each its own overlay canvas, sort order 10, `Dim` full screen + `Box` + `Title` + `Buttons` with a vertical layout), linked in the GameManager, inactive in the scene. `GamePanel.cs` (buttons call `Resume`/`Restart`/`MainMenu`; optional `stars[]` lit by `Stars`, `healthText`, `reasonText` with `houseCollapsedText`/`dollEscapedText`), `SelectOnEnable.cs` (selects `firstSelected` so menus work with WASD/arrows + Enter). Buttons: highlighted/selected colour yellow. Texts are English placeholders (TMP texts and Inspector fields, so they can become Spanish). Stars are Knob placeholders.
- [x] StartScreen: `Scenes/StartScreen.unity` (Lit 2D URP template), `StartCanvas` with `Background`, `MainMenu` (title, Play / How to play / Quit) and `HowToPlay` (both players' keys, 4 rule boxes with placeholder text for the artist's pictures, Back; Esc also goes back). `StartMenu.cs` on `Menu` (`gameScene` "House"). EventSystem uses the InputSystemUIInputModule. Build list: StartScreen (0), House (1).
- [x] Small extras: `FloatMotion` (`Scripts/Ghosts`; sine bob along `direction`, `amount` 0.1, `speed` 2, random start, stops while paused) on the ghost's `Visual`, with `Glow` moved under `Visual` so the light floats too. `ButtonHoverScale` (`Scripts/UI`; grows to 1.1 while selected or hovered, unscaled time) on all 11 buttons (pause 3, win 2, lose 2, start screen 4). New buttons need it too.

### Open points

- **Submitted on 16 Dec** (package, Windows build tested by the team). This commit is the submitted state. Next: the Spanish video script and the presentation on Fri 18 Dec (video from a pendrive, then questions to every member).
- **Font (16 Dec):** Caveat Brush (`Fonts/CaveatBrush-Regular.ttf`, OFL). It was generated into `TextMesh Pro/.../LiberationSans SDF.asset`, so every text that used Liberation Sans now uses it (the file name stays). To change it again: select that asset, Update Atlas Texture, Generate, then Save as... onto the same file.

- **Ghost and damage art arrived on 16 Dec** (39 PNG, 35 different). Claude cleaned them (duplicates deleted, stray strokes removed), renamed and sorted them into `Art/Ghosts` (17), `Art/Damages` (17) and `Art/Characters` (`handyman-possessed`); originals in `Art-Originals-16-Dec.zip` next to the project folder; `Art/House/reference-*.jpeg` show everything in place. Nearly all are full-size 2800 × 1575 layers for 0/0 (PPU 145.83). Dev 1 builds it step by step (no tool, no scene edits by Claude): (1) damages **done**, (2) ghosts **done and tested** (`GhostSpawnPoint` has `type` + `art`; pictures under `House/GhostArt` at 0/0; points without `art` are free places, only for the Wrecker; `GhostSpawner.minDistance` 1.7 keeps ghosts on one floor apart; `GhostData` has `angrySprite` and `flySprite`), (3) players and possessed handyman **done and tested**: `exorcist-idle`, `handyman-idle`, `handyman-possessed-idle` (cleaned by Claude, PPU 435, pivot Bottom, `Visual` at y −0.02; not lower, because the floor lines are drawn in front of the feet). `PlayerController.possessedSprite`; the ghost's own picture is hidden while it is inside him. The handyman is slower (`moveSpeed` 3, `climbSpeed` 2.5; exorcist 4 / 3). No walking script on purpose: Dev 1 waits for the artist's walking frames. The raw files `Exorcist 3-4.png`, `Handyman 3-4.png` are not used and not committed. The damage pictures go under `House/DamageArt` at 0/0 and are linked as `brokenVisual` of the spots; new scripts `FrameAnimation` (swaps frames) and `ShakeMotion` (electrical box). Plan:
  - Damages (handyman), world x / floor: Window (glass): library −5.9 upper, kitchen 0.25 upper, attic −2.9, plus the mirrors living room −5.1 ground and bathroom 4.35 ground. Pipe: kitchen sink 1.4 upper (base + 2 water frames). Toilet 6.5 ground (base + 2 water frames). Floorboards: library −4.2 upper, dining 1.8 ground, bedroom 5.4 upper. Wood: broken porch railing −6.9 (no wall hole art exists, so this replaces the wall holes; outside, so unlit material). Electrical box: the "base background" hides the painted box, so the box picture can shake.
  - Fixed ghosts: Possessor: attic −3.9 (background + body), bath 5.9 ground, TV 3.3 upper (ghost + 2 screen frames). Thief (ghost girl): closet 4.1 upper (open closet + girl), painting 0.35 ground (no movement), washing machine 1.2 basement (base still, box floats), fridge −1.0 upper (1 still, 2 floats). Wrecker: fireplace −2.0 ground (fire 1 = flames, fire 2 = ghost; both on Characters 101/102, in front of the house overlay, which would hide the hand).
  - Free ghosts: only the Wrecker (idle + angry sprite, 1893 × 1670) can appear at the other points, not too close to another ghost.
  - Artist's rules: "frame" in the name = animation frames; "base/background" = the other picture of that spot moves; everything under the black outline except the fire and the fridge ghost; the thief steals without moving.
  - Possessed handyman sprite (2864 × 2241). Reference size of the players: exorcist about 1.35 units, handyman about 1.1.
  - **Still missing: only the walking frames** (and maybe menu art).
- **Item art done and tested (16 Dec):** `Art/Items/*-icon` (no glow, HUD slots and damage bubbles) and `cross-drop`, `holy-water-drop` (with glow, on the floor; `ItemData.dropSprite`), made by Claude from the artist's files in `Art/Items/Originals` (not committed). `Art/UI/damage-bubble` and `Art/Items/electric-icon` (the exclamation mark on the electrical box, set on the `Icon` of `Spot_ElectricalBox` in the scene) are also by Claude. The `Text` object in the DamageSpot prefab is deleted. Bubble heights are set per spot in the scene.
- **Two minigames side by side: done and tested (16 Dec).** `PlayerController.PlaceMinigame()`: the second one moves 2.5 units to the side its player stands on, never off the screen (`maxMinigameX` 8.3). All minigames are shown at 80% (scale 0.8 on `MinigameAnchor` in both player prefabs).
- **Start screen art done and tested (16 Dec):** `Art/StartScreen/Actual start screen.jpg` (background, Right −4 hides a thin strip at the edge) and `Phantom fixers title.png` (reads PHANTASTIC FIXERS) as full-screen images, button sprites, `Dim` on the How to play page. `StartMenu.Quit()` also stops Play mode in the editor. `Title.png` and `Start screen background.jpg` are the old versions, not used and not committed.
- **Three nights: done and tested (16 Dec).** `GameManager.nights` (Night1–3) and the static `nightIndex`; `HasNextNight`, `NextNight()`, `ResetNights()` (called by `StartMenu.Play`). The HUD shows `displayName` (`NightText`). Night 2 and 3 have shorter ghost, break and lights out intervals and less charge. The doll times and minigame speeds are the same every night.
- **Win panel art done and tested (16 Dec):** `Art/WinScreen/win-menu`, `star-ghost-on/off` (ghosts as stars; cleaned copies by Claude, the artist's originals are not committed). After nights 1–2 the panel lies over the house, after night 3 the pink `GoodEnding` picture is behind it and the Next Night button is hidden. The `Stars` layout group is off on purpose (the ghosts are tilted). `SelectOnEnable` selects the last button again when nothing is selected, so the keys keep working after a mouse click.
- **HUD and minigame art done and tested (17 Dec), no code changes.** Files renamed by Claude to kebab-case and cropped to their content; the artist's originals are in `Art/UI/Originals` and `Art/Minigames/Originals` (not committed).
  - HUD: `hud-health-frame` and `hud-charge-frame` (icon + frame) on HealthBack/ChargeBack (420 × 60), and one pink `hud-bar-fill` for both bars (Filled, Horizontal; anchors on the inner bar: health 0.192/0.093–0.977/0.849, charge 0.18/0.097–0.977/0.891). Texts are children of the bars. A partly filled bar ends straight; a rounded version needs code (Sliced + width), not done on purpose.
  - Minigames: `timing-background` is the `Frame` of all minigames (TimeBarBack at y 25, 230 wide, pink TimeBar); `MG_Template` still has the old frame. Timing: `timing-bar`, `timing-zone`, `timing-marker`, `zoneColor` white and `usedZoneColor` grey (the script tints the zone). `key-w/a/s/d` (ArrowSequence `keyW/A/S/D`) and `key-arrow` (Arrow and Crank `NextArrow`). `crank-handle` turned 180° by Claude so 0° points up; Handle pivot y 0.216 (centre of the big circle), Hub image off, Grip off. Mash: `ProgressBack` uses `timing-bar`. `MG_TimingQuick` marker speed is now 2.
  - Pause and lose panels: `Art/PauseMenu/pause-menu` (house-shaped frame, cropped by Claude, original in `Art/PauseMenu/Originals`, not committed) is the `Box` of both (620 × 514); buttons use `How to play sprite` like the WinPanel, titles pink 72. `Art/LoseScreen/lose-house-collapsed.jpg` (Max Size 4096) is the LosePanel's `houseCollapsedPicture`: full screen behind the box when the house collapses; when the doll gets out the `Dim` stays over the house (no picture).
- **Ready for art that is still missing:** `GamePanel` (`dollEscapedPicture` on the LosePanel), `WalkAnimation` on both players (fill `frames`).
- **Asked the artist for (16 Dec):** 3 end screens (win, house collapsed, doll), star full/empty, health bar and charge bar (frame + filling), walking frames, minigame frame, keys W/A/S/D + arrow, timing bar parts, crank; if time: slot frame, clock background, pause window, game icon.
- **Lights out only inside the house: done (16 Dec), tested.** `Art/House/house-outside.png` (the background with the rooms cut out, made by Claude, colours identical to the original) lies over `house-background` (Background 1, `Sprite-Unlit-Default`); `SkyStrip` has the same material. No code. If the artist changes the background, this image must be made again.
- Character art is almost done; the artist also makes the walking animations.
- Layout rebuild for the house art (15 Dec): 4 floors, 3 staircases, 8 ghost points, 5 bonus points, smaller characters (box 0.55 × 1.45) are placed. Still at their old placeholder positions on purpose: the damage spots (except ElectricalBox and Pipe); they wait for the artist's instructions. Stair walking is done (`PlayerController`: `StartClimbing`/`Climb`, `climbSpeed` 3; first to the start point, then along the line; no input on the stairs, keeps going when possessed, floor changes at the end). The doors are done too. Players start outside the front door on the left (Exorcist x −9.2, Handyman x −8.6) and walk in over the porch steps: `Floor.slopePoints` (world X/Y, empty = flat) and `Floor.GetHeight(x)`, used by `PlayerController.SetPosition`; `Floor_Ground` has 5 points and left limit −9.3.
- Door art arrived on 15 Dec: `door-closed/open-bathroom.png` and `door-closed/open-bedroom.png` (full-size 2800 × 1575 layers, place at 0/0; import Single, PPU 145.83, Max Size 4096). Bathroom door at x ≈ 3.6 (ground), bedroom door at x ≈ 2.5 (upper); the open ones swing to the left. `RoomDoor` (`Scripts/House`, written by Claude on request): opens while a player on the same floor is within `openRange` (0.8) of `DoorPoint`, closes `closeDelay` 0.4 s later; optional sounds. `House/Doors/Door_Bathroom` and `Door_Bedroom`, tested. Adjusted to the player art on 16 Dec: `openRange` 0.9, `DoorPoint` x 3.4 (bathroom) and 2.35 (bedroom), moved left because the doors swing to the left.
- House art arrived on 15 Dec (in `Art/House`): `house-background.jpg` (2800 × 1575, no railings), `house-stairs-and-borders.png` (same size, transparent: walls, floor lines and railings, drawn in front of the players) and `house-complete.jpeg` (1400 × 788, reference only). Import: Single, Max Size 4096, PPU 145.83 (= 2800 / 19.2, so the image is exactly 19.2 × 10.8 units at 0/0). Measured from the overlay (world units, image at 0/0):
  - Floor lines (feet): basement −4.68, ground −2.53, upper −0.15, attic 2.00. Room heights about 2.0–2.3.
  - Inner walls: basement −3.13 to 5.62, ground −6.41 to 7.01 (bathroom wall at 3.7), upper −6.41 to 6.51 (wall at 2.7), attic room about −6.4 to 0.2 under a sloped roof (head room for 1.45 units from about x −4.7).
  - Stairs (checked by drawing the lines over the art; they follow the step edges): basement↔ground bottom (−0.1, −4.68) → top (−2.1, −2.53); ground↔upper bottom (3.1, −2.53) → top (0.75, −0.15); ladder upper↔attic at x −4.42. The basement stairs are solid, so the left walk limit of the basement is −0.1 (the foot of the stairs).
  - Electrical box drawn in the basement at x ≈ 4.1. Doll room: behind the small boarded door in the attic at x ≈ −0.1 (about 0.65 × 0.7 units); more art for it is coming.
- Sounds and music arrived on 14 Dec (commit `e033550` by Qumixx, straight on `main`): `Audio/Music` (2 tracks) and `Audio/SFX` (15 clips). **Music is done** (C3 part 1, 15 Dec): both tracks Streaming, quality 70; the `AudioManager` instance in House plays `backgroundNightMusic` at 0.2, the one in StartScreen `MainMenuBackground` at 0.25 (set on the scene instances, not the prefab); `AudioManager.StopMusic()` is called when the night is won or lost. **Effects are done** (C3 part 2, tested): music box, fixing and break were shortened (now .wav); win/lose sounds in `GameManager`, `failSound` in `DamageSpot`, button click in `AudioManager.PlayButtonSound()` (called by `ButtonHoverScale`). `Ghost`: a Possessor now flies to the handyman for `flyTime` (1.5 s) before it possesses him, so the fail and possess sounds follow each other. Sound effects volume in House is 0.75.
- Artist's layout sketch arrived on 5 Dec (`Art/House/house-sketch.jpeg`, not committed). Decision: keep the placeholder layout until the final artwork arrives, then change everything in one go. What the sketch means for that step:
  - 4 levels: basement, ground, upper, attic. 10 rooms (basement 2, ground 3, upper 3, attic 2).
  - Basement is narrower than the house (about x −3.2 to +5.6); the house walls are about −6.6 to +7.1. Every Floor has its own walk limits, so no code change.
  - Stairs: basement↔ground on the left of the basement, ground↔upper in the middle-right, upper↔attic is a ladder on the left (just another `Staircase`).
  - Electrical box in the basement on the right. Doll room in the attic on the right, its door at about x 0.3.
  - Rooms are about 2.1–2.3 units high, so characters shrink to about 1.4–1.5 units (the height of the doors in the sketch). Lower the damage bubble, the ghost visual and `MinigameAnchor` to match. Tell the artist the character height.
  - Attic left: the roof slopes down, so its left walk limit must keep the head below the roof.
  - Minigames (3 × 1.5 units) will cover about 1 unit of the floor above. Accepted for now; if it bothers in tests, scale `MG_Template` to about 80%.
  - Free corners for the HUD: the sky beside the roof (top left and right) and the ground beside the basement (bottom left and right). Tell Dev 2.
  - Up to 10 rooms means up to 10 ghosts. If tests feel too chaotic, add a `maxGhosts` field to `NightSettings`.
  - All coordinates above are estimates from the sketch at 1920×1080. Placing the final background in the scene and aligning by eye is the way to set them.
- Walk limits are where the player's centre (feet pivot) may go, so half a character sticks out past the floor edge. When the sketch arrives, set each limit to the wall minus half a character width (no code change).
- Damage spot positions are placeholders like the rest of the layout.
- Direction icons in minigames: for now every player sees arrows, also with WASD. When the art arrives, show W/A/S/D key icons for the exorcist and arrow key icons for the handyman (ask the artist for 8 key icons; the minigame can tell the players apart by `keys.up`). This applies to Arrow Sequence and later Crank and Memory.
- `DebugCanvas` with `DebugInfo` (test keys K = house −10%, G = charge +3, O = clock +1 h, B = break a random spot, N = new ghost, H = new bonus item, L = lights out, U = doll +20 s, R = restart) is temporary: delete in C1 (the HUD is placed now; the debug text was moved to y −80 so it doesn't cover the health bar). Keep the EventSystem.
- Product Name is `PhantasticFixers` (no space); this is the name of the Windows .exe.
- Star thresholds: `Night1.asset` has 25 / 40 / 70 %, but the code defaults in `NightSettings.cs` are 25 / 50 / 75 %. The asset is what the game uses, and the GDD (updated 11 Dec) says 25 / 40 / 70. Decide in C4 and keep both in step.
- GDD updated on 11 Dec to the built game (minigames + assignment table, stars 0–3, 4-level house with attic, HUD corners, keyboard menus, current values). Not touched: team table and Gantt (Dev 2's tasks were done by Dev 1), the optional Balance/Memory minigames and nights 2–3.
