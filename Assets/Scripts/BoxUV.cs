using UnityEngine;

// Gives a scaled cube UVs in metres, so a tiled wall or floor texture keeps its real size on any box.
[ExecuteAlways, RequireComponent(typeof(MeshFilter))]
public class BoxUV : MonoBehaviour
{
    public float tile = 2; // metres one texture repeat covers

    void OnEnable()
    {
        var mesh = Instantiate(Resources.GetBuiltinResource<Mesh>("Cube.fbx"));
        mesh.hideFlags = HideFlags.DontSave; // rebuilt on load, never saved into the scene
        var vertices = mesh.vertices;
        var normals = mesh.normals;
        var uv = new Vector2[vertices.Length];
        var size = transform.lossyScale;
        for (int i = 0; i < vertices.Length; i++)
        {
            var p = Vector3.Scale(vertices[i], size);
            var n = normals[i];
            uv[i] = (Mathf.Abs(n.x) > 0.5f ? new Vector2(p.z, p.y) : Mathf.Abs(n.y) > 0.5f ? new Vector2(p.x, p.z) : new Vector2(p.x, p.y)) / tile;
        }
        mesh.uv = uv;
        mesh.RecalculateTangents();
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }
}
