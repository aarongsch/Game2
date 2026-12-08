using UnityEngine;
using UnityEngine.UI;
using TMPro;

// A panel in the house scene: pause, win or lose.
// The GameManager shows and hides it. The buttons call the methods below.
// The info fields are optional: fill only what this panel has.
public class GamePanel : MonoBehaviour
{
    [Header("Win panel (optional)")]
    // The 3 star images, left to right
    public Image[] stars;
    public Color starOnColor = new Color(1f, 0.85f, 0.2f);
    public Color starOffColor = new Color(0.3f, 0.3f, 0.3f);
    public TextMeshProUGUI healthText;

    [Header("Lose panel (optional)")]
    public TextMeshProUGUI reasonText;
    public string houseCollapsedText = "The house collapsed!";
    public string dollEscapedText = "The doll got out!";

    // Runs every time the panel is shown
    void OnEnable()
    {
        GameManager game = GameManager.Instance;
        // At the very start the GameManager may not be ready yet
        if (game == null) return;

        // Win: light up as many stars as the team got
        for (int i = 0; i < stars.Length; i++)
        {
            if (i < game.Stars) stars[i].color = starOnColor;
            else stars[i].color = starOffColor;
        }

        if (healthText != null)
        {
            healthText.text = "House: " + Mathf.CeilToInt(game.HouseHealth) + "%";
        }

        // Lose: say why
        if (reasonText != null)
        {
            if (game.LoseReason == LoseReason.DollEscaped) reasonText.text = dollEscapedText;
            else reasonText.text = houseCollapsedText;
        }
    }

    // ---- For the buttons (On Click) ----

    public void Resume()
    {
        GameManager.Instance.ResumeGame();
    }

    public void Restart()
    {
        GameManager.Instance.RestartNight();
    }

    public void MainMenu()
    {
        GameManager.Instance.GoToMainMenu();
    }
}