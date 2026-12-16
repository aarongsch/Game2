using UnityEngine;
using UnityEngine.UI;
using TMPro;

// The HUD: house integrity, night clock and backpack charge.
// The item slots update themselves (ItemSlot).
// Only reads values, never changes them.
public class HUD : MonoBehaviour
{
    [Header("House")]
    // Image Type = Filled
    public Image healthBar;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI clockText;
    // Shows "Night 1"
    public TextMeshProUGUI nightText;

    [Header("Backpack")]
    // Image Type = Filled
    public Image chargeBar;
    public TextMeshProUGUI chargeText;

    void Update()
    {
        GameManager game = GameManager.Instance;
        healthBar.fillAmount = game.HouseHealth / 100f;
        // Round up, so it only shows 0% when the house has really collapsed
        healthText.text = Mathf.CeilToInt(game.HouseHealth) + "%";
        clockText.text = game.ClockText;
        if (nightText != null) nightText.text = game.night.displayName;

        Backpack backpack = Backpack.Instance;
        chargeBar.fillAmount = (float)backpack.Charge / backpack.MaxCharge;
        chargeText.text = backpack.Charge + " / " + backpack.MaxCharge;
    }
}