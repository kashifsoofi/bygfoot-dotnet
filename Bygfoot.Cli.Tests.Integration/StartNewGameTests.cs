namespace Bygfoot.Cli.Tests.Integration;

using AwesomeAssertions;
using TUnit.Core;

[NotInParallel]
public class StartNewGameTests
{
    [Test]
    public void StartNewGame_WithSelectedTeam_DoesNotCrash()
    {
        Variables.SupportDirectories.Clear();
        Variables.Options = new OptionList();
        FileHelper.FileAddSupportDirectoryRecursive(
            Path.Combine(AppContext.BaseDirectory, "support_files") + Path.DirectorySeparatorChar);
        FileHelper.LoadConfigFiles();
        // Mirror MainInitVariables: the disable_* settings default to 0.
        Variables.Settings.Add("int_opt_disable_finances", 0);
        Variables.Settings.Add("int_opt_disable_transfers", 0);
        Variables.Settings.Add("int_opt_disable_stadium", 0);
        Variables.Settings.Add("int_opt_disable_contracts", 0);
        Variables.Settings.Add("int_opt_disable_boost_on", 0);
        Variables.Settings.Add("int_opt_disable_ya", 0);
        Variables.Settings.Add("int_opt_disable_training_camp", 0);
        StrategyXml.StrategyLoadStrategies();

        Country country = new();
        CountryXml.XmlCountryRead("england", country);
        Variables.Country = country;

        Team team = country.Leagues[0].Teams[0];
        User user = User.New();
        user.Name = "TESTUSER";
        user.Team = team;
        user.TeamId = team.Id;
        user.Scout = -1;
        Variables.Users.Clear();
        Variables.Users.Add(user);

        var act = () =>
        {
            StartEnd.StartNewGame();
            User.SetUpTeamNewGame(user);
        };

        act.Should().NotThrow();
        user.Team.Should().NotBeNull();
    }
}
