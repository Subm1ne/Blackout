using NUnit.Framework;

public class MenuTests
{
    [Test]
    public void Goal_FollowsTheFuses()
    {
        Assert.AreEqual("Find the fuses", Hud.Goal(0, 3, false));
        Assert.AreEqual("Find the fuses", Hud.Goal(2, 3, false));
        StringAssert.Contains("fuse box", Hud.Goal(3, 3, false));
        StringAssert.Contains("front door", Hud.Goal(3, 3, true));
    }

    [Test]
    public void Decibels_FullIsZero_OffIsSilent()
    {
        Assert.AreEqual(0, Menu.Decibels(1), 0.001f);
        Assert.AreEqual(-6.02f, Menu.Decibels(0.5f), 0.01f);
        Assert.AreEqual(-80, Menu.Decibels(0));
    }

    [Test]
    public void TimeText_CountsMinutesPastAnHour()
    {
        Assert.AreEqual("0 min 9 s", Menu.TimeText(9.7f));
        Assert.AreEqual("61 min 5 s", Menu.TimeText(3665));
    }
}
