namespace Bygfoot.Cli.Tests.Integration;

using AwesomeAssertions;
using TUnit.Core;

/// <summary>
/// Golden field test: loads the shipped cup_england_fa.xml through the
/// same entry point the game uses (CupXml.XmlCupRead) and asserts the
/// non-list (scalar) fields of the resulting Cup, mirroring the C parser
/// semantics (xml_cup_read) and the cup_new(FALSE) defaults for the tags
/// the file does not set.
/// The bare [NotInParallel] serializes the class against the other test
/// classes, because they all share the static Variables.SupportDirectories
/// and the id counters.
/// </summary>
[NotInParallel]
public class CupXmlFieldTests
{
    /// <summary>
    /// Register the output directory's support_files tree in
    /// Variables.SupportDirectories and load the option files, mirroring
    /// the C main_init startup order.
    /// </summary>
    private static void RegisterSupportFiles()
    {
        Variables.SupportDirectories.Clear();
        Variables.Options = new OptionList();
        FileHelper.FileAddSupportDirectoryRecursive(
            Path.Combine(AppContext.BaseDirectory, "support_files") + Path.DirectorySeparatorChar);
        FileHelper.LoadConfigFiles();
    }

    /// <summary>
    /// cup_england_fa.xml sets the name, short name, symbol, sid,
    /// last_week and week_gap tags; everything else must keep the
    /// cup_new(FALSE) defaults.
    /// </summary>
    [Test]
    public void XmlCupRead_LoadsEnglandFaCupScalarFields()
    {
        // Arrange
        RegisterSupportFiles();
        int cupIdBefore = Variables.Counters[(int)Counters.CountCupId];
        IList<Cup> cups = new List<Cup>();

        // Act
        CupXml.XmlCupRead("england_fa", cups);

        // Assert
        cups.Should().HaveCount(1);
        Cup cup = cups[0];

        // Top level non-list fields read from the file.
        cup.Name.Should().Be("FA Cup");
        cup.ShortName.Should().Be("FA Cup");
        cup.Symbol.Should().Be("flag_england.png");
        cup.Sid.Should().Be("england_fa");
        cup.LastWeek.Should().Be(48);
        cup.WeekGap.Should().Be(4);

        // Defaults from Cup.New(false) (C: cup_new(FALSE)) for the tags
        // the file does not set.
        cup.Group.Should().Be(-1);
        cup.AddWeek.Should().Be(0);
        cup.YellowRed.Should().Be(1000);
        cup.TalentDiff.Should().Be(0f);
        cup.NextFixtureUpdateWeek.Should().Be(-1);
        cup.NextFixtureUpdateWeekRound.Should().Be(-1);

        // C: new_cup.id = cup_id_new at the end of the load, i.e. the
        // current value of the global counter before its increment.
        cup.Id.Should().Be(cupIdBefore);

        // No week break, property or skip_weeks_with tags besides the
        // single property definition in the file.
        cup.WeekBreaks.Should().BeEmpty();
        cup.Properties.Should().Equal("national");
        cup.SkipWeeksWith.Should().BeEmpty();
    }

    /// <summary>
    /// cup_england_prom_games2.xml uses a different tag set than the FA
    /// Cup (add_week, several properties, no last_week/week_gap), so it
    /// pins the factory defaults of the Cup and the CupRound objects plus
    /// the choose_team scalars, and the round robin adjustment rules
    /// (home_away = 0 forces a single round robin).
    /// </summary>
    [Test]
    public void XmlCupRead_LoadsEnglandPromGames2()
    {
        // Arrange
        RegisterSupportFiles();
        IList<Cup> cups = new List<Cup>();

        // Act
        CupXml.XmlCupRead("england_prom_games2", cups);

        // Assert
        cups.Should().HaveCount(1);
        Cup cup = cups[0];

        // Top level non-list fields read from the file.
        cup.Name.Should().Be("Promotion Games FLC");
        cup.ShortName.Should().Be("Prom. Gam.");
        cup.Symbol.Should().Be("flag_england.png");
        cup.Sid.Should().Be("england_prom_games2");
        cup.AddWeek.Should().Be(1000);

        // Defaults from Cup.New(false) (C: cup_new(FALSE)) for the tags
        // the file does not set.
        cup.LastWeek.Should().Be(-1);
        cup.WeekGap.Should().Be(1);
        cup.Group.Should().Be(-1);
        cup.YellowRed.Should().Be(1000);
        cup.TalentDiff.Should().Be(0f);
        cup.Properties.Should().Equal("national", "highlight2");

        // First round: home_away = 1 keeps the factory default of two
        // round robins, and the empty break list is filled to
        // round_robins - 1 with the week gap.
        cup.Rounds.Should().HaveCount(2);
        CupRound first = cup.Rounds[0];
        first.HomeAway.Should().BeTrue();
        first.Replay.Should().Be(0);
        first.Neutral.Should().BeFalse();
        first.NewTeams.Should().Be(0);
        first.Byes.Should().Be(-1);
        first.Delay.Should().Be(0);
        first.RandomiseTeams.Should().BeTrue();
        first.RoundRobinNumberOfGroups.Should().Be(0);
        first.RoundRobinNumberOfAdvance.Should().Be(0);
        first.RoundRobinNumberOfBestAdvance.Should().Be(0);
        first.RoundRobins.Should().Be(2);
        first.RrBreaks.Should().HaveCount(1);
        first.Waits.Should().BeEmpty();
        first.TwoMatchWeeks[0].Should().BeEmpty();
        first.TwoMatchWeeks[1].Should().BeEmpty();

        first.ChooseTeams.Should().HaveCount(1);
        first.ChooseTeams[0].Sid.Should().Be("england2");
        first.ChooseTeams[0].NumberOfTeams.Should().Be(4);
        first.ChooseTeams[0].StartIdx.Should().Be(3);
        first.ChooseTeams[0].EndIdx.Should().Be(6);
        first.ChooseTeams[0].Randomly.Should().BeFalse();
        first.ChooseTeams[0].Generate.Should().BeFalse();
        first.ChooseTeams[0].SkipGroupCheck.Should().BeFalse();
        first.ChooseTeams[0].FromTable.Should().Be(0);
        first.ChooseTeams[0].Preload.Should().BeTrue();

        // Second round: home_away = 0 forces a single round robin at the
        // end tag, which empties the break list (there is no tag to fill
        // it).
        CupRound second = cup.Rounds[1];
        second.HomeAway.Should().BeFalse();
        second.RoundRobins.Should().Be(1);
        second.Neutral.Should().BeTrue();
        second.Replay.Should().Be(0);
        second.NewTeams.Should().Be(0);
        second.Byes.Should().Be(-1);
        second.Delay.Should().Be(0);
        second.RandomiseTeams.Should().BeTrue();
        second.RrBreaks.Should().BeEmpty();
        second.ChooseTeams.Should().BeEmpty();
        second.Waits.Should().BeEmpty();
    }
}