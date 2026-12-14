using UnityEngine;

public enum SurfaceType { Wood, Carpet, Tile }

/// <summary>Put on a floor collider to choose its footstep set.</summary>
public class Surface : MonoBehaviour
{
    public SurfaceType type;
}
