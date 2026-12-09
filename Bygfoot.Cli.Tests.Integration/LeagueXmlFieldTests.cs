namespace Bygfoot.Cli.Tests.Integration;

using AwesomeAssertions;
using TUnit.Core;

/// <summary>
/// Golden field test: loads the shipped league_england1.xml through the
/// same entry point the game uses (LeagueXml.XmlLeagueRead) and asserts
/// the non-list (scalar) fields of the resulting League, mirroring the C
/// parser semantics (xml_league_read) and the league_new(TRUE) defaults
/// for the tags the file does not set.
/// The bare [NotInParallel] serializes the class against the other test
/// classes, because they all share the static Variables.SupportDirectories
/// and the id counters.
/// </summary>
[NotInParallel]
public class LeagueXmlFieldTests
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
    /// league_england1.xml sets the sid, name, short name, symbol,
    /// first_week, week_gap, four break_in definitions, an empty
    /// average_talent, the names file, yellow_red and the two match week
    /// bounds; everything else must keep the league_new(TRUE) defaults.
    /// </summary>
    [Test]
    public void XmlLeagueRead_LoadsEngland1LeagueScalarFields()
    {
        // Arrange
        RegisterSupportFiles();
        int leagueIdBefore = Variables.Counters[(int)Counters.CountLeagueId];
        IList<League> leagues = new List<League>();

        // Act
        LeagueXml.XmlLeagueRead("england1", leagues);

        // Assert
        leagues.Should().HaveCount(1);
        League league = leagues[0];

        // Top level non-list fields read from the file.
        league.Name.Should().Be("Premier League");
        league.ShortName.Should().Be("Prem.");
        league.Sid.Should().Be("england1");
        league.Symbol.Should().Be("premier.png");
        league.NamesFile.Should().Be("england");
        league.FirstWeek.Should().Be(7);
        league.WeekGap.Should().Be(1);
        league.YellowRed.Should().Be(5);

        // Defaults from League.New(true) (C: league_new(TRUE)) for the tags
        // the file does not set.
        league.Layer.Should().Be(-1);
        league.RoundRobins.Should().Be(2);
        league.AverageTalent.Should().Be(0f);

        // C: league_new(TRUE) assigns the id from the current value of the
        // global counter before its increment.
        league.Id.Should().Be(leagueIdBefore);

        // The file defines 20 teams and 4 week breaks; the missing <break>
        // tag leaves the break list empty, and the adjustment fills it to
        // round_robins - 1 with the week gap.
        league.Teams.Should().HaveCount(20);
        league.WeekBreaks.Should().HaveCount(4);
        league.RrBreaks.Should().HaveCount(1);
        league.TwoMatchWeeks[0].Should().HaveCount(1);
        league.TwoMatchWeeks[1].Should().HaveCount(1);
        league.PromRel.Elements.Should().HaveCount(1);
        league.PromRel.PromGames.Should().BeEmpty();
        league.JoinedLeagues.Should().BeEmpty();
        league.Tables.Should().BeEmpty();
        league.NewTables.Should().BeEmpty();
        league.Fixtures.Should().BeEmpty();
        league.Properties.Should().BeEmpty();
        league.SkipWeeksWith.Should().BeEmpty();
    }
}