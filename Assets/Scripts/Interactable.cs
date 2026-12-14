using UnityEngine;

/// <summary>Something the player can use with E.</summary>
public abstract class Interactable : MonoBehaviour
{
    public abstract string Prompt(GameState state);
    public abstract void Interact(GameState state);
}
