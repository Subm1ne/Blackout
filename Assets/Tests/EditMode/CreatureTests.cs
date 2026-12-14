using NUnit.Framework;
using S = Creature.State;

public class CreatureTests
{
    [Test]
    public void SeeingStartsChase() =>
        Assert.AreEqual(S.Chase, Creature.Decide(S.Patrol, true, false, 0, 5, false));

    [Test]
    public void HearingStartsInvestigation() =>
        Assert.AreEqual(S.Investigate, Creature.Decide(S.Patrol, false, true, 1, 5, false));

    [Test]
    public void ChaseGivesUpAfterLosingPlayer()
    {
        Assert.AreEqual(S.Chase, Creature.Decide(S.Chase, false, false, 4, 5, true));
        Assert.AreEqual(S.Investigate, Creature.Decide(S.Chase, false, false, 6, 5, true));
    }

    [Test]
    public void InvestigationEndsOnArrival()
    {
        Assert.AreEqual(S.Investigate, Creature.Decide(S.Investigate, false, false, 9, 5, false));
        Assert.AreEqual(S.Patrol, Creature.Decide(S.Investigate, false, false, 9, 5, true));
    }
}
