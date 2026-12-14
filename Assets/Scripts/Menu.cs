using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>Start, pause (Esc) and win screens.</summary>
public class Menu : MonoBehaviour
{
    enum Screens { Start, Playing, Paused, Won, Caught }

    public GameState state;
    public AudioSource click;
    public float winDelay = 8; // lets the lights and ending music land first

    Screens screen = Screens.Start;

    void Start()
    {
        click.ignoreListenerPause = true;
        state.PowerRestored += () => Invoke(nameof(Win), winDelay);
        Show(Screens.Start);
    }

    void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
        if (screen == Screens.Playing) Show(Screens.Paused);
        else if (screen == Screens.Paused) Show(Screens.Playing);
    }

    void Win()
    {
        if (screen != Screens.Caught) Show(Screens.Won);
    }

    public void Caught() => Show(Screens.Caught);

    void Show(Screens next)
    {
        screen = next;
        bool playing = next == Screens.Playing;
        Time.timeScale = playing ? 1 : 0;
        AudioListener.pause = next == Screens.Paused;
        Cursor.lockState = playing ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !playing;
    }

    void OnGUI()
    {
        if (screen == Screens.Playing) return;
        var area = new Rect(Screen.width / 2 - 100, Screen.height / 2 - 80, 200, 200);
        GUILayout.BeginArea(area);
        GUILayout.Box(screen == Screens.Won ? "The lights are back." : screen == Screens.Caught ? "It found you." : "BLACKOUT");
        if (screen == Screens.Start && Button("Start")) Show(Screens.Playing);
        if (screen == Screens.Paused && Button("Resume")) Show(Screens.Playing);
        if (screen != Screens.Start && Button("Restart"))
        {
            AudioListener.pause = false;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        if (Button("Quit")) Application.Quit();
        GUILayout.EndArea();
    }

    bool Button(string label)
    {
        if (!GUILayout.Button(label, GUILayout.Height(35))) return false;
        if (click.clip) click.Play();
        return true;
    }
}
