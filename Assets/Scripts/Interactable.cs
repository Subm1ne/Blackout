using UnityEngine;

/// <summary>Something the player can use with E.</summary>
public abstract class Interactable : MonoBehaviour
{
    public abstract string Prompt(GameState state);
    public virtual bool CanUse(GameState state) => true; // false: the prompt is only information, without the E key
    public abstract void Interact(GameState state);
}
