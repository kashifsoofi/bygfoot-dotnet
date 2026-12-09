namespace Bygfoot.Cli.Tests.Integration;

using AwesomeAssertions;
using TUnit.Core;

/// <summary>
/// Golden field test: loads the shipped lg_commentary_en.xml through
/// LgCommentaryXml.XmlLgCommentaryRead, the same entry point the game
/// uses (via LgCommentary.LoadCommentaryFile), and asserts the number of
/// commentary entries per event type plus the condition, priority and id
/// fields of the entries, mirroring the C parser semantics
/// (xml_lg_commentary_read).
/// </summary>
[NotInParallel]
public class LgCommentaryXmlFieldTests
{
    private static string EnglishCommentaryFile =>
        Path.Combine(AppContext.BaseDirectory, "support_files", "lg_commentary", "lg_commentary_en.xml");

    /// <summary>
    /// The English file defines 34 events with 348 commentary entries in
    /// total; the per-bucket counts pin the event name to enum mapping,
    /// including the two aliases (style_change and boost_change), and the
    /// attribute semantics (pri, cond) and sequential id assignment.
    /// </summary>
    [Test]
    public void XmlLgCommentaryRead_LoadsEnglishCommentaries()
    {
        // Arrange
        int commentaryIdBefore = Variables.Counters[(int)Counters.CountLgCommId];
        IList<LgCommentary>[] lgCommentary = new IList<LgCommentary>[(int)LiveGameEventType.End];
        for (int i = 0; i < lgCommentary.Length; i++)
            lgCommentary[i] = new List<LgCommentary>();

        // Act
        LgCommentaryXml.XmlLgCommentaryRead(EnglishCommentaryFile, lgCommentary);

        // Assert: the file defines 34 events with 348 commentaries in total.
        lgCommentary.Sum(l => l.Count).Should().Be(348);

        // Per-bucket counts (the file order groups the entries by event).
        lgCommentary[(int)LiveGameEventType.General].Should().HaveCount(40);
        lgCommentary[(int)LiveGameEventType.LostPossession].Should().HaveCount(20);
        lgCommentary[(int)LiveGameEventType.Foul].Should().HaveCount(22);
        lgCommentary[(int)LiveGameEventType.ScoringChance].Should().HaveCount(25);
        lgCommentary[(int)LiveGameEventType.Goal].Should().HaveCount(24);
        lgCommentary[(int)LiveGameEventType.CornerKick].Should().HaveCount(1);
        lgCommentary[(int)LiveGameEventType.KeeperPushedInCorner].Should().HaveCount(4);
        lgCommentary[(int)LiveGameEventType.PlayerPushedInCorner].Should().HaveCount(1);
        lgCommentary[(int)LiveGameEventType.Miss].Should().HaveCount(27);
        lgCommentary[(int)LiveGameEventType.Save].Should().HaveCount(18);
        lgCommentary[(int)LiveGameEventType.StartMatch].Should().HaveCount(16);
        lgCommentary[(int)LiveGameEventType.HalfTime].Should().HaveCount(31);
        lgCommentary[(int)LiveGameEventType.ExtraTime].Should().HaveCount(5);
        lgCommentary[(int)LiveGameEventType.Penalties].Should().HaveCount(5);
        lgCommentary[(int)LiveGameEventType.EndMatch].Should().HaveCount(15);
        lgCommentary[(int)LiveGameEventType.OwnGoal].Should().HaveCount(5);
        lgCommentary[(int)LiveGameEventType.Header].Should().HaveCount(6);
        lgCommentary[(int)LiveGameEventType.Post].Should().HaveCount(3);
        lgCommentary[(int)LiveGameEventType.CrossBar].Should().HaveCount(3);
        lgCommentary[(int)LiveGameEventType.Penalty].Should().HaveCount(11);
        lgCommentary[(int)LiveGameEventType.FreeKick].Should().HaveCount(7);
        lgCommentary[(int)LiveGameEventType.FoulYellow].Should().HaveCount(7);
        lgCommentary[(int)LiveGameEventType.FoulRed].Should().HaveCount(7);
        lgCommentary[(int)LiveGameEventType.FoulRedInjury].Should().HaveCount(2);
        lgCommentary[(int)LiveGameEventType.SendOff].Should().HaveCount(2);
        lgCommentary[(int)LiveGameEventType.Injury].Should().HaveCount(3);
        lgCommentary[(int)LiveGameEventType.TempInjury].Should().HaveCount(6);
        lgCommentary[(int)LiveGameEventType.StadiumBreakdown].Should().HaveCount(3);
        lgCommentary[(int)LiveGameEventType.StadiumRiots].Should().HaveCount(5);
        lgCommentary[(int)LiveGameEventType.StadiumFire].Should().HaveCount(4);
        lgCommentary[(int)LiveGameEventType.Substitution].Should().HaveCount(6);
        lgCommentary[(int)LiveGameEventType.StructureChange].Should().HaveCount(2);
        lgCommentary[(int)LiveGameEventType.StyleChangeAllOutDefend].Should().HaveCount(7);
        lgCommentary[(int)LiveGameEventType.BoostChangeAnti].Should().HaveCount(5);

        // Event types the file does not use must stay empty.
        lgCommentary[(int)LiveGameEventType.Stadium].Should().BeEmpty();
        lgCommentary[(int)LiveGameEventType.StyleChangeDefend].Should().BeEmpty();
        lgCommentary[(int)LiveGameEventType.StyleChangeBalanced].Should().BeEmpty();
        lgCommentary[(int)LiveGameEventType.StyleChangeAttack].Should().BeEmpty();
        lgCommentary[(int)LiveGameEventType.StyleChangeAllOutAttack].Should().BeEmpty();
        lgCommentary[(int)LiveGameEventType.BoostChangeOff].Should().BeEmpty();
        lgCommentary[(int)LiveGameEventType.BoostChangeOn].Should().BeEmpty();

        // Entries without attributes get the default priority and no
        // condition.
        LgCommentary first = lgCommentary[(int)LiveGameEventType.General][0];
        first.Text.Should().Be("_P1_ passes");
        first.Priority.Should().Be(1);
        first.Condition.Should().BeNull();

        // The pri/cond attributes are taken verbatim, with the XML
        // entities (&gt;, &lt;) unescaped.
        LgCommentary prioritized = lgCommentary[(int)LiveGameEventType.General][30];
        prioritized.Text.Should().Be("A draw would be a good result for the outmatched _T[_TAVSKILL0_ GE _TAVSKILL1_]_");
        prioritized.Priority.Should().Be(10);
        prioritized.Condition.Should().Be("_MI_>80 and _GD_ ==0 and _TAVSKILLDIFF_ >= 4");

        // A cond attribute without a pri attribute keeps the default
        // priority (C: MAX(1, priority)).
        LgCommentary conditioned = lgCommentary[(int)LiveGameEventType.General][32];
        conditioned.Text.Should().Be("_T_POSS__ need to [get the ball up front more|create more chances|show a bit more spark up front]");
        conditioned.Priority.Should().Be(1);
        conditioned.Condition.Should().Be("_MI_>20 and _SHOTS_POSS__ < 2");

        // C: the ids are assigned sequentially from the global counter.
        lgCommentary.SelectMany(l => l).Select(c => c.Id).OrderBy(i => i)
            .Should().Equal(Enumerable.Range(commentaryIdBefore, 348));
    }
}