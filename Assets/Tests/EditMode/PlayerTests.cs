using NUnit.Framework;

public class PlayerTests
{
    [Test]
    public void PickClipIndex_HandlesEmptyAndSingle()
    {
        Assert.AreEqual(-1, Footsteps.PickClipIndex(0, -1));
        Assert.AreEqual(0, Footsteps.PickClipIndex(1, 0));
    }

    [Test]
    public void PickClipIndex_NeverRepeats()
    {
        for (int i = 0; i < 100; i++)
        {
            int index = Footsteps.PickClipIndex(4, 2);
            Assert.AreNotEqual(2, index);
            Assert.That(index, Is.InRange(0, 3));
        }
    }

    [Test]
    public void Drain_StopsAtZero()
    {
        Assert.AreEqual(0.5f, Flashlight.Drain(1, 50, 100), 0.0001f);
        Assert.AreEqual(0, Flashlight.Drain(0.1f, 50, 100));
    }

    [Test]
    public void NearFactor_DimsOnlyWhatIsClose()
    {
        Assert.AreEqual(1, Flashlight.NearFactor(3, 3));
        Assert.AreEqual(0.25f, Flashlight.NearFactor(1.5f, 3), 0.0001f);
        Assert.AreEqual(0.12f, Flashlight.NearFactor(0, 3), 0.0001f);
    }
}
