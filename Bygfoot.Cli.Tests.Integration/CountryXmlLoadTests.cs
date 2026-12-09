namespace Bygfoot.Cli.Tests.Integration;

using AwesomeAssertions;
using TUnit.Core;

/// <summary>
/// Integration test loading the shipped country_england.xml through
/// CountryXml.XmlCountryRead, mirroring the C xml_country_read.
/// Only the top level lists (leagues, cups) and their element counts are
/// verified, not the fields of the individual league/cup objects.
/// The bare [NotInParallel] serializes the class against the other test
/// classes, because they all share the static Variables.SupportDirectories.
/// </summary>
[NotInParallel]
public class CountryXmlLoadTests
{
    /// <summary>
    /// Register the output directory's support_files tree in
    /// Variables.SupportDirectories and load the option files, mirroring
    /// the C main_init startup order (options must be loaded before the
    /// first league is created, since the league defaults read options).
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
    /// country_england.xml declares 5 league definitions and 11 cup
    /// definitions, so the loaded country must have exactly that many
    /// entries in its lists; the per-element league/cup fields are left
    /// unverified here.
    /// </summary>
    [Test]
    public void XmlCountryRead_LoadsEnglandLeaguesAndCups()
    {
        // Arrange
        RegisterSupportFiles();
        Country country = new();

        // Act
        CountryXml.XmlCountryRead("england", country);

        // Assert
        country.Leagues.Should().HaveCount(5);
        country.Cups.Should().HaveCount(11);

        // XmlCountryRead resets the pointer array before reading, so the
        // loaded country starts with no all-cups entries yet.
        country.AllCups.Should().BeEmpty();
    }

    /// <summary>
    /// Loading the same file twice through the support file lookup must
    /// yield the same list sizes: the parser clears the previous arrays
    /// (C: free_country) instead of appending to them.
    /// </summary>
    [Test]
    public void XmlCountryRead_LoadedTwice_DoesNotDuplicateEntries()
    {
        // Arrange
        RegisterSupportFiles();
        Country country = new();

        // Act
        CountryXml.XmlCountryRead("england", country);
        int leagueCountAfterFirst = country.Leagues.Count;
        int cupCountAfterFirst = country.Cups.Count;
        CountryXml.XmlCountryRead("england", country);

        // Assert
        country.Leagues.Should().HaveCount(leagueCountAfterFirst);
        country.Cups.Should().HaveCount(cupCountAfterFirst);
    }
}