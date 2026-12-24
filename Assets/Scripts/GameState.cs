using System;
using UnityEngine;

public class GameState : MonoBehaviour
{
    public int fusesNeeded = 3;
    public Light[] houseLights;
    public Renderer[] bulbs; // lamp meshes that glow once the power is back
    public Material bulbOff, bulbOn;
    public AudioSource endingMusic;

    public int Carried { get; private set; }
    public int Inserted { get; private set; }
    public bool PowerOn => Inserted >= fusesNeeded;
    public event Action PowerRestored;

    public void TakeFuse() => Carried++;

    /// <summary>Moves carried fuses into the box. Returns how many went in.</summary>
    public int InsertFuses()
    {
        int count = Carried;
        if (count == 0) return 0;
        bool wasOn = PowerOn;
        Inserted += count;
        Carried = 0;
        if (!wasOn && PowerOn) Restore();
        return count;
    }

    void Restore()
    {
        if (houseLights != null)
            foreach (var lamp in houseLights) lamp.enabled = true;
        if (bulbs != null)
            foreach (var bulb in bulbs)
                bulb.sharedMaterials = Array.ConvertAll(bulb.sharedMaterials, m => m == bulbOff ? bulbOn : m);
        if (endingMusic && endingMusic.clip) endingMusic.Play();
        PowerRestored?.Invoke();
    }
}
