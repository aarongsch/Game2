# Dev 2: Start here

The base is ready on `main`. This page tells you how to start and what you can use.
Your full task list is in the team plan, section "Dev 2 steps":
https://claude.ai/artifact/6D8UTTKVRaYQo9CJSfug4a

Your work is finished by **Fri 11 Dec**: minigames, HUD, doll room, screens and small extras.

## 1. Setup

1. Pull `main`, then create your branch and work only there:
   ```
   git checkout main
   git pull
   git checkout -b dev2
   git push -u origin dev2
   ```
2. Open the project with Unity **6000.3.19f1**.
3. When Dev 1 says the base changed, run `git merge main` on `dev2`.
4. Push at least once a day. Dev 1 merges `dev2` into `main` every second day or so.

## 2. Your files and scenes

You only change these:

- `Scripts/Minigames` (everything except `Minigame.cs` and `MinigameTester.cs`), `Scripts/Doll`, `Scripts/UI`
- `Prefabs/Minigames`, `Prefabs/UI`, `Prefabs/Doll`
- `Scenes/StartScreen.unity` and your test scenes `Scenes/Test/Dev2_*`

Please don't touch `Scenes/House.unity`, Project Settings, Build Settings, sorting layers, tags or Dev 1's scripts.
If you need a change there, message Dev 1.

All paths are inside `Assets/_Game/`.

## 3. Test scenes

Make your own copies (select the scene, Cmd/Ctrl+D, rename, move to `Scenes/Test`):

| Copy this | Name it | Use it for |
| --- | --- | --- |
| `Scenes/Test/MinigameTest.unity` | `Dev2_Minigames.unity` | Minigames |
| `Scenes/House.unity` | `Dev2_House.unity` | HUD, doll room, pause/win/lose panels |

The HUD and the doll room need the GameManager, Inventory and Backpack. Only the House copy has them, so test those there.

## 4. Minigames

1. Look at `Scripts/Minigames/MashMinigame.cs` and `Prefabs/Minigames/MG_Mash` first.
2. Duplicate `Prefabs/Minigames/MG_Template` and rename it, for example `MG_ArrowSequence`.
3. Make a script that inherits from `Minigame`:
   ```csharp
   public class ArrowSequenceMinigame : Minigame
   {
       protected override void OnStart()
       {
           // set up, for example pick random arrows
       }

       protected override void OnPlay()
       {
           // runs every frame: read keys, update the UI,
           // then call Succeed() or Fail()
       }
   }
   ```
4. Put the script on the prefab root, set `Time Limit`, and drag the `TimeBar` image into `Time Bar`.
5. Test: open `Dev2_Minigames`, drag your prefab into the `MinigameTester`, press Play, then **T** (start) or **C** (cancel). The Console shows SUCCESS, FAIL or CANCELLED. Test once with WASD and once with `Use Arrow Keys` ticked.

Rules for every minigame:

- Read keys only through `keys` (see the API below), never `Keyboard.current` or `Input`. Then it works for both players.
- Don't write your own `Update()`. Put your logic in `OnPlay()`.
- Use `Time.deltaTime` for anything timed. Never change `Time.timeScale`.
- When the time runs out, the base calls `Fail()` for you.
- Stay inside the template's frame, because the minigame floats above the player's head.
- Sounds: `AudioManager.Instance.PlaySFX(clip)`. The test scenes already have an AudioManager.

## 5. What you can use (the base API)

```
// PlayerKeys: the keys of one player (in a minigame it is "keys")
Direction GetPressedDirection()    // Up, Down, Left, Right pressed THIS frame, or None
bool IsHeld(Direction direction)   // true while that key is held
bool InteractPressed()             // E (exorcist) or Enter / Right Ctrl (handyman)

// Minigame (base class)
float timeLimit                    // seconds, set on the prefab
float timeLeft                     // counts down
void OnStart()   void OnPlay()     // override these
void Succeed()   void Fail()       // call one of these at the end

// Interactable (base class, for the doll room)
bool CanInteract(PlayerController player)   // default: true
void Interact(PlayerController player)      // what the interact key does
// player.role is Role.Exorcist or Role.Handyman

// GameManager.Instance
float HouseHealth                  // 0 to 100
string ClockText                   // "03:20"
bool IsPlaying                     // false while paused or after the end
GameState State                    // Playing, Paused, Won, Lost
int Stars                          // 0 to 3 after a win
LoseReason LoseReason              // HouseCollapsed or DollEscaped
void LoseGame(LoseReason reason)
void PauseGame()  void ResumeGame()  void RestartNight()  void GoToMainMenu()

// Others
Inventory.Instance.GetCount(item)       // how many of an item (ItemData) the team has
Backpack.Instance.Charge, .MaxCharge    // the exorcist's charge
AudioManager.Instance.PlaySFX(clip)     // play a sound effect
```

The items are files in `Data/Items` (`Item_Wood` ... `Item_Cross`). Each has `displayName`, `icon`, `craftKey` and `chargeCost`, which the HUD can show.

## 6. Tips for the HUD, doll room and panels

- **HUD:** only read values, never change them. Update the texts and bars in `Update()`.
- **Doll room:** `DollRoom` inherits from `Interactable`. Only count the timer while `GameManager.Instance.IsPlaying`. At 65 s call `GameManager.Instance.LoseGame(LoseReason.DollEscaped)`. Make the times public fields so Dev 1 can change them.
- **Pause, win and lose panels:** build them as prefabs. The GameManager shows and hides them by itself, so they don't need their own show/hide code. The buttons call `ResumeGame`, `RestartNight` or `GoToMainMenu`.
- While a panel is shown the game is frozen (`Time.timeScale` is 0). Anything that moves on a panel, like a button hover effect, must use `Time.unscaledDeltaTime`.
- **Start screen:** Play loads the house with `SceneManager.LoadScene("House")`. Ask Dev 1 to add `StartScreen` to the Build Settings.

## 7. Test keys in `Dev2_House`

| Key | Does |
| --- | --- |
| WASD, E | Exorcist walks, uses things |
| Arrows, Enter / Right Ctrl | Handyman walks, uses things |
| 1–5 | Craft a material (costs charge) |
| Esc | Pause / resume |
| K | House −10% |
| G | Charge +3 |
| O | Clock +1 hour (6× = win) |
| R | Restart (when paused or over) |

## 8. Every day

- Before a commit: the Console shows no red errors. Commit the `.meta` files too.
- Small commits with clear messages.
- Each evening, three lines in the group chat: done, next, blocked.
- When everything is done: push and tell Dev 1 "Dev 2 done".
