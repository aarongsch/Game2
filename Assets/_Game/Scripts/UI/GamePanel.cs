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
    // Optional star pictures. Empty = only the colours change.
    public Sprite starOnSprite;
    public Sprite starOffSprite;
    public TextMeshProUGUI healthText;

    // Hidden after the last night
    public GameObject nextNightButton;

    // Only shown after the last night
    public GameObject goodEndingPicture;

    [Header("Lose panel (optional)")]
    public TextMeshProUGUI reasonText;
    public string houseCollapsedText = "The house collapsed!";
    public string dollEscapedText = "The doll got out!";
    // Full screen image behind the box, and its picture for each reason
    public Image background;
    public Sprite houseCollapsedPicture;
    public Sprite dollEscapedPicture;

    // Runs every time the panel is shown
    void OnEnable()
    {
        GameManager game = GameManager.Instance;
        // At the very start the GameManager may not be ready yet
        if (game == null) return;

        // Win: light up as many stars as the team got
        for (int i = 0; i < stars.Length; i++)
        {
            ShowStar(stars[i], i < game.Stars);
        }

        if (healthText != null)
        {
            healthText.text = Mathf.CeilToInt(game.HouseHealth) + "%";
        }

        // Win: offer the next night and select its button first
        if (nextNightButton != null)
        {
            nextNightButton.SetActive(game.HasNextNight);
            if (game.HasNextNight) GetComponent<SelectOnEnable>().firstSelected = nextNightButton;
        }

        // Win: the good ending comes after the last night
        if (goodEndingPicture != null) goodEndingPicture.SetActive(!game.HasNextNight);

        // Lose: say why
        if (reasonText != null)
        {
            if (game.LoseReason == LoseReason.DollEscaped) reasonText.text = dollEscapedText;
            else reasonText.text = houseCollapsedText;
        }

        // Lose: the picture for this reason
        if (background != null)
        {
            Sprite picture = houseCollapsedPicture;
            if (game.LoseReason == LoseReason.DollEscaped) picture = dollEscapedPicture;

            if (picture != null)
            {
                background.sprite = picture;
                background.color = Color.white;
            }
        }
    }

    // Shows one star as full or empty
    void ShowStar(Image star, bool isOn)
    {
        // No star pictures yet: only change the colour
        if (starOnSprite == null || starOffSprite == null)
        {
            if (isOn) star.color = starOnColor;
            else star.color = starOffColor;
            return;
        }

        star.color = Color.white;
        if (isOn) star.sprite = starOnSprite;
        else star.sprite = starOffSprite;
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

    public void NextNight()
    {
        GameManager.Instance.NextNight();
    }

    public void MainMenu()
    {
        GameManager.Instance.GoToMainMenu();
    }
}