using NUnit.Framework;
using UnityEngine;

public class MuffleTests
{
    static readonly Collider[] None = new Collider[0];
    GameObject a, b;

    static GameObject Wall(float z)
    {
        var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.transform.position = new Vector3(0, 0, z);
        wall.transform.localScale = new Vector3(4, 4, 0.2f);
        return wall;
    }

    [SetUp]
    public void SetUp()
    {
        a = Wall(2);
        b = Wall(4);
        Physics.SyncTransforms();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(a);
        Object.DestroyImmediate(b);
    }

    [Test]
    public void OnlyWhatStandsBetweenBlocks()
    {
        var walls = new[] { a.GetComponent<Collider>(), b.GetComponent<Collider>() };
        Assert.AreEqual(0, Muffle.Blocked(Vector3.zero, Vector3.forward, walls, None, None));
        Assert.AreEqual(1, Muffle.Blocked(Vector3.zero, Vector3.forward * 3, walls, None, None));
        Assert.AreEqual(2, Muffle.Blocked(Vector3.zero, Vector3.forward * 5, walls, None, None));
        Assert.AreEqual(0.6f, Muffle.Blocked(Vector3.zero, Vector3.forward * 3, None, None, walls), 0.001f);
    }

    [Test]
    public void MoreWallsMeanQuieterAndDuller()
    {
        Assert.AreEqual(1, Muffle.Loudness(0));
        Assert.AreEqual(20000, Muffle.Cutoff(0), 1);
        Assert.Less(Muffle.Loudness(2), Muffle.Loudness(1));
        Assert.Less(Muffle.Cutoff(2), Muffle.Cutoff(1));
    }
}
