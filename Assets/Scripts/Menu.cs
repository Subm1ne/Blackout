using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

/// <summary>Runs one game from the main menu to the ending: screens, chances, being caught, winning, settings.</summary>
public class Menu : MonoBehaviour
{
    enum Screens { Start, Playing, Paused, Caught, Lost, Won, Intro }

    public GameState state;
    public PlayerController player;
    public Creature creature;
    public Camera menuCamera; // has its own AudioListener; looks at the hall while the main menu is open
    public UIDocument document;
    public int chances = 3;
    public string intro = "The storm took the power at midnight, and the front door runs on an electric lock.\nThree fuses are missing from the box. They are somewhere in the house.\nSo is something else.";

    [Header("Audio")]
    public AudioMixer mixer;
    public AudioSource click;
    public AudioClip hoverClip;
    public AudioSource menuMusic;   // 2D loop, main menu only
    public AudioSource caughtSting; // 2D, the moment it grabs you
    public AudioSource winMusic;    // 2D, after the front door

    public bool Playing => screen == Screens.Playing;
    public int ChancesLeft { get; private set; }

    static bool skipTitle; // set by "Try again": the reloaded scene goes straight into the game
    static readonly string[] groups = { "Music", "SFX", "Ambience" };
    static readonly Dictionary<string, float> mix = new Dictionary<string, float>(); // group volumes as set in the mixer

    Screens screen;
    VisualElement root, screenRoot, black, note;
    readonly List<VisualElement> letters = new List<VisualElement>();
    float flickerIn, played, introAt;
    Vector3 startPosition;
    Quaternion startRotation;
    Coroutine introRoutine;

    // domain reload on Play is off in this project, so statics have to be cleared by hand
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        skipTitle = false;
        mix.Clear();
    }

    // before any Start, so the player and the creature begin (and start their sounds) when the game does
    void Awake()
    {
        player.gameObject.SetActive(false);
        creature.gameObject.SetActive(false);
    }

    void Start()
    {
        ChancesLeft = chances;
        startPosition = player.transform.position;
        startRotation = player.transform.rotation;
        click.ignoreListenerPause = caughtSting.ignoreListenerPause = true;

        root = document.rootVisualElement;
        screenRoot = root.Q("screen");
        black = root.Q("black");
        note = root.Q("note");
        foreach (char c in "Blackout")
        {
            var letter = new Label(c.ToString());
            letter.AddToClassList("letter");
            root.Q("title").Add(letter);
            letters.Add(letter);
        }

        Bind("play", () => introRoutine = StartCoroutine(Intro()));
        Bind("resume", () => Show(Screens.Playing));
        Bind("again", () => Reload(true));
        Bind("settings", () => Page("settings-page"));
        Bind("controls", () => Page("controls-page"));
        Bind("back", () => Page(null));
        Bind("menu", () => Reload(false));
        Bind("quit", Application.Quit);
        root.Query<Slider>().ForEach(BindSlider);

        Show(Screens.Start);
        if (!skipTitle) return;
        skipTitle = false;
        Fade(true, true);
        Begin();
    }

    void Update()
    {
        if (screen == Screens.Playing) played += Time.deltaTime;
        if (screen == Screens.Start) Flicker();

        var keys = Keyboard.current;
        if (keys == null) return;
        if (screen == Screens.Intro && introRoutine != null && Time.unscaledTime > introAt + 0.5f && (keys.anyKey.wasPressedThisFrame || Mouse.current.leftButton.wasPressedThisFrame))
        {
            StopCoroutine(introRoutine);
            Begin();
        }
        else if (keys.escapeKey.wasPressedThisFrame)
        {
            if (screen == Screens.Playing) Show(Screens.Paused);
            else if (Visible("back")) Page(null);
            else if (screen == Screens.Paused) Show(Screens.Playing);
        }
    }

    IEnumerator Intro()
    {
        introAt = Time.unscaledTime; // the key that pressed Play must not skip the text
        Show(Screens.Intro);
        Fade(true);
        yield return new WaitForSecondsRealtime(1.2f);
        Note("", intro);
        yield return new WaitForSecondsRealtime(9);
        Begin();
    }

    void Begin()
    {
        introRoutine = null;
        Note(null, null);
        Show(Screens.Playing);
        Fade(false);
    }

    /// <summary>The creature reached the player.</summary>
    public void Caught()
    {
        if (screen == Screens.Playing) StartCoroutine(CaughtRoutine());
    }

    IEnumerator CaughtRoutine()
    {
        ChancesLeft--;
        Show(Screens.Caught);
        if (caughtSting.clip) caughtSting.Play();
        creature.transform.rotation = Quaternion.LookRotation(Flat(player.transform.position - creature.transform.position));
        var from = player.view.rotation;
        for (float t = 0; t < 0.8f; t += Time.deltaTime)
        {
            player.view.rotation = Quaternion.Slerp(from, Quaternion.LookRotation(creature.face.position - player.view.position), t / 0.15f);
            yield return null;
        }
        Fade(true, true);
        if (ChancesLeft == 0)
        {
            Show(Screens.Lost);
            yield break;
        }
        Note("It found you", ChancesLeft == 1 ? "You wake up in the hall. One chance left." : "You wake up in the hall. " + ChancesLeft + " chances left.");
        player.Place(startPosition, startRotation);
        player.GetComponentInChildren<Flashlight>().Recharge(0.25f); // a dead battery must not end the game
        yield return new WaitForSecondsRealtime(3.2f);
        creature.Release(); // only now, so it does not walk back while the screen is black
        Begin();
    }

    /// <summary>The player opened the front door.</summary>
    public void Win()
    {
        if (screen == Screens.Playing) StartCoroutine(WinRoutine());
    }

    IEnumerator WinRoutine()
    {
        Show(Screens.Won);
        creature.gameObject.SetActive(false);
        if (winMusic.clip)
        {
            state.endingMusic.Stop();
            winMusic.Play();
        }
        var from = player.view.position;
        var turn = player.view.rotation;
        var way = -(startRotation * Vector3.forward); // the player starts with their back to the front door
        for (float t = 0; t < 3.2f; t += Time.deltaTime)
        {
            player.view.rotation = Quaternion.Slerp(turn, Quaternion.LookRotation(way), t);
            player.view.position = from + way * Mathf.SmoothStep(0, 1.6f, (t - 0.6f) / 2.6f);
            if (t > 2) Fade(true);
            yield return null;
        }
        Page(null);
    }

    static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0, v.z);

    // ---- screens

    void Show(Screens next)
    {
        screen = next;
        bool world = next != Screens.Start && next != Screens.Intro; // player and creature exist only inside the game
        player.gameObject.SetActive(world);
        creature.gameObject.SetActive(world);
        menuCamera.gameObject.SetActive(!world);
        player.enabled = next == Screens.Playing;

        bool pointer = next == Screens.Start || next == Screens.Paused || next == Screens.Lost || next == Screens.Won;
        Time.timeScale = next == Screens.Paused || next == Screens.Lost ? 0 : 1;
        AudioListener.pause = next == Screens.Paused || next == Screens.Lost;
        UnityEngine.Cursor.lockState = pointer ? CursorLockMode.None : CursorLockMode.Locked;
        UnityEngine.Cursor.visible = pointer;

        if (menuMusic.clip && !world && !menuMusic.isPlaying) menuMusic.Play();
        if (world) menuMusic.Stop();
        if (next == Screens.Won) Set(screenRoot, false); // comes up after the walk out
        else Page(null);
    }

    /// <summary>Lays out the current screen: its buttons, or one of its sub-pages.</summary>
    void Page(string page)
    {
        bool start = screen == Screens.Start, paused = screen == Screens.Paused, over = screen == Screens.Lost || screen == Screens.Won;
        Set(screenRoot, start || paused || over);
        screenRoot.EnableInClassList("screen--dim", !start || page != null);
        bool main = page == null;
        Set(root.Q("title"), start && main);
        Text("heading", page == "settings-page" ? "Settings" : page == "controls-page" ? "Controls" : paused ? "Paused" : screen == Screens.Won ? "You got out" : over ? "The house kept you" : null);
        Text("text", main && over ? Result() : null);
        Set(root.Q("buttons"), main);
        Set(root.Q("play"), start);
        Set(root.Q("resume"), paused);
        Set(root.Q("again"), paused || over);
        root.Q<Button>("again").text = paused ? "Restart" : screen == Screens.Won ? "Play again" : "Try again";
        Set(root.Q("menu"), !start);
        Set(root.Q("settings"), !over);
        Set(root.Q("controls"), !over);
        Set(root.Q("settings-page"), page == "settings-page");
        Set(root.Q("controls-page"), page == "controls-page");
        Set(root.Q("back"), !main);
        root.Q(!main ? "back" : start ? "play" : paused ? "resume" : "again").Focus();
    }

    string Result()
    {
        if (screen == Screens.Lost) return $"{state.Inserted + state.Carried} of {state.fusesNeeded} fuses found.";
        int caught = chances - ChancesLeft;
        return $"{TimeText(played)} in the dark, {(caught == 0 ? "never caught" : caught == 1 ? "caught once" : $"caught {caught} times")}.";
    }

    public static string TimeText(float seconds)
    {
        var time = TimeSpan.FromSeconds(seconds);
        return $"{(int)time.TotalMinutes} min {time.Seconds} s";
    }

    void Reload(bool play)
    {
        skipTitle = play;
        AudioListener.pause = false;
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void Note(string title, string text)
    {
        Set(note, text != null);
        note.Q<Label>("note-title").text = title;
        Set(note.Q("note-title"), !string.IsNullOrEmpty(title));
        note.Q<Label>("note-text").text = text;
    }

    void Fade(bool toBlack, bool cut = false)
    {
        black.EnableInClassList("black--cut", cut);
        black.EnableInClassList("black--on", toBlack);
    }

    void Text(string name, string text)
    {
        var label = root.Q<Label>(name);
        label.text = text;
        Set(label, text != null);
    }

    static void Set(VisualElement element, bool visible) => element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;

    bool Visible(string name) => root.Q(name).resolvedStyle.display == DisplayStyle.Flex && screenRoot.resolvedStyle.display == DisplayStyle.Flex;

    // The title is a row of dying bulbs: one or two glow, now and then the whole word comes on for a moment.
    // Slower than three changes a second, so it stays safe for photosensitive players.
    void Flicker()
    {
        flickerIn -= Time.unscaledDeltaTime;
        if (flickerIn > 0) return;
        bool surge = UnityEngine.Random.value < 0.12f;
        flickerIn = surge ? 0.7f : UnityEngine.Random.Range(0.4f, 1.5f);
        foreach (var letter in letters) letter.EnableInClassList("letter--lit", surge || UnityEngine.Random.value < 0.22f);
    }

    // ---- buttons and settings

    void Bind(string name, Action action)
    {
        var button = root.Q<Button>(name);
        button.clicked += () =>
        {
            if (click.clip) click.Play();
            action();
        };
        button.RegisterCallback<PointerEnterEvent>(_ =>
        {
            button.Focus(); // one highlight, whether by mouse or by keyboard
            if (hoverClip) click.PlayOneShot(hoverClip);
        });
    }

    void BindSlider(Slider slider)
    {
        string key = "Blackout." + slider.name;
        slider.value = PlayerPrefs.GetFloat(key, slider.name == "look" ? player.lookSpeed : 1);
        Apply(slider.name, slider.value);
        slider.RegisterValueChangedCallback(change =>
        {
            PlayerPrefs.SetFloat(key, change.newValue);
            Apply(slider.name, change.newValue);
        });
    }

    void Apply(string name, float value)
    {
        if (name == "look") player.lookSpeed = value;
        else if (name == "master") AudioListener.volume = value;
        else
        {
            string volume = Array.Find(groups, g => g.Equals(name, StringComparison.OrdinalIgnoreCase)) + "Volume";
            if (!mix.TryGetValue(volume, out float level) && mixer.GetFloat(volume, out level)) mix[volume] = level;
            mixer.SetFloat(volume, level + Decibels(value)); // on top of the mix, not instead of it
        }
    }

    public static float Decibels(float slider) => Mathf.Max(-80, 20 * Mathf.Log10(Mathf.Max(slider, 0.0001f)));
}
