namespace Bygfoot.Cli.Tests.Integration;

using AwesomeAssertions;
using TUnit.Core;

/// <summary>
/// Golden field test: loads the shipped player names files through
/// NameXml.XmlNameRead — the same entry point Name.cs uses — and asserts
/// the counts and content of the name lists, mirroring the C parser
/// semantics (xml_name_read).
/// The bare [NotInParallel] serializes the class against the other test
/// classes, because they all share the static Variables.SupportDirectories.
/// </summary>
[NotInParallel]
public class NameXmlFieldTests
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
    /// player_names_general.xml defines 1586 first names and 7240 last
    /// names; the lists must contain exactly those entries, including the
    /// accented and quoted ones, and the sid must be recorded.
    /// </summary>
    [Test]
    public void XmlNameRead_LoadsGeneralNamesFile()
    {
        // Arrange
        RegisterSupportFiles();
        NameList names = new();

        // Act
        NameXml.XmlNameRead("general", names);

        // Assert
        names.Sid.Should().Be("general");
        names.FirstNames.Should().HaveCount(1586);
        names.LastNames.Should().HaveCount(7240);

        names.FirstNames[0].Should().Be("Aaron");
        names.FirstNames[1].Should().Be("Aarón");
        names.FirstNames[^1].Should().Be("Zvonimir");

        names.LastNames[0].Should().Be("Aaren");
        names.LastNames[1].Should().Be("Abaddon");
        names.LastNames[2].Should().Be("Abbán");
        names.LastNames[3].Should().Be("'abbas");
        names.LastNames[^1].Should().Be("Zygmuntaaron");
    }

    /// <summary>
    /// player_names_england.xml defines 442 first names and 3630 last
    /// names; loading it through the same list must replace the previous
    /// content instead of appending (C: free_name_list before reading).
    /// </summary>
    [Test]
    public void XmlNameRead_LoadsEnglandNamesFile()
    {
        // Arrange
        RegisterSupportFiles();
        NameList names = new();

        // Act
        NameXml.XmlNameRead("england", names);

        // Assert
        names.Sid.Should().Be("england");
        names.FirstNames.Should().HaveCount(442);
        names.LastNames.Should().HaveCount(3630);

        names.FirstNames[0].Should().Be("Aaron");
        names.FirstNames[1].Should().Be("Adam");
        names.LastNames[0].Should().Be("Abbott");
        names.LastNames[1].Should().Be("Abercrombie");
        names.LastNames[2].Should().Be("Aberdeen");
    }

    /// <summary>
    /// Loading a second names file into the same list replaces the entries
    /// instead of appending to them.
    /// </summary>
    [Test]
    public void XmlNameRead_LoadedTwice_ReplacesTheLists()
    {
        // Arrange
        RegisterSupportFiles();
        NameList names = new();
        NameXml.XmlNameRead("general", names);

        // Act
        NameXml.XmlNameRead("england", names);

        // Assert
        names.Sid.Should().Be("england");
        names.FirstNames.Should().HaveCount(442);
        names.LastNames.Should().HaveCount(3630);
    }
}