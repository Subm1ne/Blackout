using NUnit.Framework;
using UnityEngine;

public class GameStateTests
{
    GameState state;
    int restored;

    [SetUp]
    public void SetUp()
    {
        state = new GameObject("state").AddComponent<GameState>();
        restored = 0;
        state.PowerRestored += () => restored++;
    }

    [TearDown]
    public void TearDown() => Object.DestroyImmediate(state.gameObject);

    [Test]
    public void EmptyHandsDoNothing()
    {
        Assert.AreEqual(0, state.InsertFuses());
        Assert.IsFalse(state.PowerOn);
    }

    [Test]
    public void PowerReturnsOnceWithThreeFuses()
    {
        state.TakeFuse();
        state.TakeFuse();
        state.InsertFuses();
        Assert.IsFalse(state.PowerOn);

        state.TakeFuse();
        state.InsertFuses();
        state.InsertFuses();
        Assert.IsTrue(state.PowerOn);
        Assert.AreEqual(1, restored);
    }
}
