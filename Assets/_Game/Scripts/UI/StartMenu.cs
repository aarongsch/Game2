using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// The start screen: Play, How to play and Quit.
// The buttons call the methods below (On Click).
public class StartMenu : MonoBehaviour
{
    // The scene that Play loads
    public string gameScene = "House";
    // The page with the 3 buttons
    public GameObject mainMenu;
    // The How to play page
    public GameObject howToPlay;

    void Start()
    {
        ShowMainMenu();
    }

    void Update()
    {
        // Esc on the How to play page goes back
        if (howToPlay.activeSelf && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ShowMainMenu();
        }
    }

    public void Play()
    {
        GameManager.ResetNights();
        SceneManager.LoadScene(gameScene);
    }

    public void ShowHowToPlay()
    {
        mainMenu.SetActive(false);
        howToPlay.SetActive(true);
    }

    public void ShowMainMenu()
    {
        howToPlay.SetActive(false);
        mainMenu.SetActive(true);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        // In the editor: stop Play mode
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // In the finished game: close the window
        Application.Quit();
#endif
    }
}