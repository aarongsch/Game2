using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

// TEMPORARY: shows the game values until Dev 2's HUD is ready. Delete in C1.
// Test keys: K = house -10%, G = charge +3, O = clock +1 hour,
// B = break a random spot, N = new ghost, H = new bonus item,
// L = lights out, U = doll +20 s, R = restart (only when paused or over)
public class DebugInfo : MonoBehaviour
{
    public TextMeshProUGUI text;
    // The items to list (drag in all 7)
    public ItemData[] items;

    void Update()
    {
        GameManager game = GameManager.Instance;
        ReadTestKeys(game);

        string info = game.ClockText + "   House " + game.HouseHealth.ToString("0") + "%   " + game.State;
        if (game.State == GameState.Won) info += " (" + game.Stars + " stars)";
        if (LightsOutManager.Instance.IsDark) info += "   DARK";
        if (game.State == GameState.Lost) info += " (" + game.LoseReason + ")";
        if (!game.IsPlaying) info += "   R = restart";

        info += "\nCharge " + Backpack.Instance.Charge + " / " + Backpack.Instance.MaxCharge;

        if (DollRoom.Instance != null) info += "\nDoll " + DollRoom.Instance.Timer.ToString("0") + " s";

        foreach (ItemData item in items)
        {
            info += "\n" + item.displayName + ": " + Inventory.Instance.GetCount(item);
        }

        text.text = info;
    }

    void ReadTestKeys(GameManager game)
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.kKey.wasPressedThisFrame) game.DamageHouse(10f);
        if (keyboard.gKey.wasPressedThisFrame) Backpack.Instance.AddCharge(3);
        if (keyboard.oKey.wasPressedThisFrame) game.SkipTime(game.night.nightLength / 6f);
        if (keyboard.bKey.wasPressedThisFrame) DamageManager.Instance.BreakSomething(null);
        if (keyboard.nKey.wasPressedThisFrame) GhostSpawner.Instance.SpawnGhost();
        if (keyboard.hKey.wasPressedThisFrame) BonusSpawner.Instance.SpawnBonus();
        if (keyboard.lKey.wasPressedThisFrame) LightsOutManager.Instance.StartLightsOut();
        if (keyboard.uKey.wasPressedThisFrame && DollRoom.Instance != null) DollRoom.Instance.AddTime(20f);
        if (keyboard.rKey.wasPressedThisFrame && !game.IsPlaying) game.RestartNight();
    }
}