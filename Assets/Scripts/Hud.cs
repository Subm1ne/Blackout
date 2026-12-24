using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>In-game display: goal, fuses, chances, battery, what E does, and a few hints at the start.</summary>
public class Hud : MonoBehaviour
{
    public UIDocument document;
    public Menu menu;
    public GameState state;
    public Interactor interactor;
    public Flashlight flashlight;
    public float hintSeconds = 6, hintPause = 4;

    static readonly string[] hints =
    {
        "Walk with W A S D. Hold Shift to run, but running is loud.",
        "Hold Ctrl to crouch. It cannot hear you then.",
        "F turns the flashlight off. The battery does not last.",
        "Wardrobes and curtains hide you. Press E in front of one.",
        "Listen. A fuse gives itself away when you are close."
    };

    VisualElement hud, dot, prompt, key, charge, battery;
    Label goal, promptText, hint;
    readonly List<VisualElement> fuses = new List<VisualElement>(), marks = new List<VisualElement>();
    float hintTime = -3;

    void Start()
    {
        var root = document.rootVisualElement;
        hud = root.Q("hud");
        dot = root.Q("dot");
        prompt = root.Q("prompt");
        key = root.Q("prompt-key");
        charge = root.Q("charge");
        battery = root.Q("battery");
        goal = root.Q<Label>("goal");
        promptText = root.Q<Label>("prompt-text");
        hint = root.Q<Label>("hint");
        for (int i = 0; i < state.fusesNeeded; i++) fuses.Add(Add(root.Q("fuses"), "fuse", "fuse-cap", "fuse-glass", "fuse-cap"));
        for (int i = 0; i < menu.chances; i++) marks.Add(Add(root.Q("chances"), "chance"));
    }

    static VisualElement Add(VisualElement parent, string style, params string[] parts)
    {
        var element = new VisualElement();
        element.AddToClassList(style);
        foreach (string part in parts) Add(element, part);
        parent.Add(element);
        return element;
    }

    void Update()
    {
        hud.style.display = menu.Playing ? DisplayStyle.Flex : DisplayStyle.None;
        if (!menu.Playing) return;

        goal.text = Goal(state.Inserted + state.Carried, state.fusesNeeded, state.PowerOn);
        for (int i = 0; i < fuses.Count; i++)
        {
            fuses[i].EnableInClassList("fuse--have", i < state.Inserted + state.Carried);
            fuses[i].EnableInClassList("fuse--in", i < state.Inserted);
        }
        for (int i = 0; i < marks.Count; i++) marks[i].EnableInClassList("chance--gone", i >= menu.ChancesLeft);

        charge.style.height = Length.Percent(flashlight.Charge * 100);
        battery.EnableInClassList("battery--low", flashlight.Charge < flashlight.lowLevel);

        string text = interactor.Prompt;
        prompt.style.display = text != null ? DisplayStyle.Flex : DisplayStyle.None;
        dot.EnableInClassList("dot--target", text != null);
        if (text != null)
        {
            promptText.text = text;
            key.style.display = interactor.CanUse ? DisplayStyle.Flex : DisplayStyle.None;
        }

        hintTime += Time.deltaTime;
        int step = Mathf.FloorToInt(hintTime / (hintSeconds + hintPause));
        bool show = hintTime >= 0 && step < hints.Length && hintTime % (hintSeconds + hintPause) < hintSeconds;
        if (show) hint.text = hints[step];
        hint.EnableInClassList("hint--on", show);
    }

    public static string Goal(int found, int needed, bool power) =>
        power ? "The front door is unlocked. Get out." :
        found < needed ? "Find the fuses" : "Take them to the fuse box. Follow the hum.";
}
