using NUnit.Framework;
using UnityEngine;

public class DoorTests
{
    // Whichever side the opener stands on, the far edge of the leaf (local +x) must end up on the other side.
    [Test]
    public void Door_SwingsAwayFromOpener([Values(95, -95)] float openAngle, [Values(1, -1)] float openerForward)
    {
        float angle = openAngle * Door.SwingSide(openAngle, openerForward);
        float edge = (Quaternion.Euler(0, angle, 0) * Vector3.right).z;
        Assert.Less(edge * openerForward, 0);
    }

    [Test]
    public void Drawer_AlwaysSlidesOut()
    {
        Assert.AreEqual(1, Door.SwingSide(0, 1));
        Assert.AreEqual(1, Door.SwingSide(0, -1));
    }
}
