using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.Serialization;

namespace Bygfoot.Cli;

/// <summary>
/// Static class to handle the reading of league XML files.
/// Corresponds to the C module src/xml_league.h and src/xml_league.c
/// (xml_league_read, xml_league_read_start_element, xml_league_read_end_element
/// and xml_league_read_text).
///
/// The C markup-parser callbacks and the STATE_* state enum are replaced by
/// XmlSerializer: the file is deserialized into the XmlLeague* proxy types
/// below, and XmlLeague.ToLeague() maps the values onto the domain POCOs
/// (League, Team, PromRel, ...), reproducing the C parser's semantics
/// (comma-split &lt;break&gt;, team inheritance of symbol/names file, the
/// attribute defaults and the post-parse break adjustments).
/// </summary>
public static class LeagueXml
{
    // Element and attribute names of the league files. Internal (not
    // private) because the XmlLeague* proxy types below, which are
    // top-level, reference them in their [Xml...] attributes.
    internal const string TagLeague = "league";
    internal const string TagLayer = "layer";
    internal const string TagFirstWeek = "first_week";
    internal const string TagRoundRobins = "round_robins";
    internal const string TagAverageTalent = "average_talent";
    internal const string TagNamesFile = "names_file";
    internal const string TagBreak = "break";
    internal const string TagJoinedLeague = "joined_league";
    internal const string TagNewTable = "new_table";
    internal const string TagPromRel = "prom_rel";
    internal const string TagPromGames = "prom_games";
    internal const string TagPromGamesDestSid = "prom_games_dest_sid";
    internal const string TagPromGamesLoserSid = "prom_games_loser_sid";
    internal const string TagPromGamesNumberOfAdvance = "prom_games_number_of_advance";
    internal const string TagPromGamesCupSid = "prom_games_cup_sid";
    internal const string TagPromRelElement = "prom_rel_element";
    internal const string TagPromRelElementRankStart = "rank_start";
    internal const string TagPromRelElementRankEnd = "rank_end";
    internal const string TagPromRelElementDestSid = "dest_sid";
    internal const string TagPromRelElementType = "prom_rel_type";
    internal const string TagPromRelElementFromTable = "from_table";
    internal const string TagTeams = "teams";
    internal const string TagTeam = "team";
    internal const string TagTeamName = "team_name";
    internal const string TagTeamSymbol = "team_symbol";
    internal const string TagTeamNamesFile = "team_names_file";
    internal const string TagTeamAverageTalent = "team_average_talent";
    internal const string TagTeamDefFile = "def_file";
    internal const string TagTwoMatchWeekStart = "two_match_week_start";
    internal const string TagTwoMatchWeekEnd = "two_match_week_end";
    internal const string TagDefName = "name";
    internal const string TagDefShortName = "short_name";
    internal const string TagDefSid = "sid";
    internal const string TagDefSymbol = "symbol";
    internal const string TagDefWeekGap = "week_gap";
    internal const string TagDefWeekBreak = "break_in";
    internal const string TagDefYellowRed = "yellow_red";
    internal const string TagDefProperty = "property";
    internal const string TagDefSkipWeeksWith = "skip_weeks_with";
    internal const string TagSkipWeeksWith = "skip_weeks_with";

    internal const string AttNameJoinedLeagueRr = "rr";
    internal const string AttNameNewTableName = "name";
    internal const string AttNameWeekBreakLength = "length";

    internal const float MaxPlayerSkill = 9900000f;

    /// <summary>
    /// Function reading an XML file specifying a league.
    /// A new league struct is filled in and appended to the
    /// IList of leagues.
    /// </summary>
    /// <param name="leagueName">Name of the league xml file (e.g. 'league_england1.xml').</param>
    /// <param name="leagues">The list to append the new league to.</param>
    public static void XmlLeagueRead(string leagueName, IList<League> leagues)
    {
        string fileName = FileHelper.FindSupportFile(leagueName, false);
        if (fileName == null)
            fileName = FileHelper.FindSupportFile($"league_{leagueName}.xml", true);
        if (string.IsNullOrEmpty(fileName))
            return;

        XmlLeague? xml;
        using (XmlReader reader = XmlReader.Create(fileName))
        {
            try
            {
                xml = new XmlSerializer(typeof(XmlLeague)).Deserialize(reader) as XmlLeague;
            }
            catch (Exception ex)
            {
                Debug.DebugPrintMessage($"xml_league_read: error parsing file {fileName}");
                Misc.MiscPrintError(ex, abortProgram: true);
                return;
            }
        }

        if (xml is not { })
        {
            Debug.DebugPrintMessage($"xml_league_read: error parsing file {fileName}");
            Misc.MiscPrintError(new InvalidOperationException("league root element missing"), abortProgram: true);
            return;
        }

        leagues.Add(xml.ToLeague());
    }

    /// <summary>
    /// Function reading a league from an XML node.
    /// A new league struct is filled in and returned.
    /// </summary>
    /// <param name="node">The XML node of the league to be read.</param>
    /// <returns>The league we read.</returns>
    public static League XmlLeagueReadFromNode(XmlNode node)
    {
        XmlLeague? xml;
        using (XmlReader reader = XmlReader.Create(node.OuterXml))
        {
            try
            {
                xml = new XmlSerializer(typeof(XmlLeague)).Deserialize(reader) as XmlLeague;
            }
            catch (Exception ex)
            {
                Debug.DebugPrintMessage($"xml_league_read: error parsing node");
                Misc.MiscPrintError(ex, abortProgram: true);
                return League.New(true);
            }
        }

        if (xml is not { })
        {
            Debug.DebugPrintMessage($"xml_league_read: error parsing node");
            Misc.MiscPrintError(new InvalidOperationException("league root element missing"), abortProgram: true);
            return League.New(true);
        }

        return xml.ToLeague();
    }
}

/// <summary>
/// XmlSerializer root type for league files (&lt;league&gt;).
/// </summary>
[XmlRoot(LeagueXml.TagLeague)]
public sealed class XmlLeague
{
    [XmlElement(LeagueXml.TagDefSid)]
    public string? Sid { get; set; }

    [XmlElement(LeagueXml.TagDefName)]
    public string? Name { get; set; }

    [XmlElement(LeagueXml.TagDefShortName)]
    public string? ShortName { get; set; }

    [XmlElement(LeagueXml.TagDefSymbol)]
    public string? Symbol { get; set; }

    [XmlElement(LeagueXml.TagLayer)]
    public string? Layer { get; set; }

    [XmlElement(LeagueXml.TagFirstWeek)]
    public string? FirstWeek { get; set; }

    [XmlElement(LeagueXml.TagDefWeekGap)]
    public string? WeekGap { get; set; }

    [XmlElement(LeagueXml.TagRoundRobins)]
    public string? RoundRobins { get; set; }

    [XmlElement(LeagueXml.TagDefYellowRed)]
    public string? YellowRed { get; set; }

    [XmlElement(LeagueXml.TagAverageTalent)]
    public string? AverageTalent { get; set; }

    [XmlElement(LeagueXml.TagNamesFile)]
    public string? NamesFile { get; set; }

    /// <summary>comma-separated list of round-robin break weeks.</summary>
    [XmlElement(LeagueXml.TagBreak)]
    public List<string> Breaks { get; set; } = new();

    [XmlElement(LeagueXml.TagDefSkipWeeksWith)]
    public List<string> SkipWeeksWith { get; set; } = new();

    [XmlElement(LeagueXml.TagDefProperty)]
    public List<string> Properties { get; set; } = new();

    [XmlElement(LeagueXml.TagTwoMatchWeekStart)]
    public List<string> TwoMatchWeekStart { get; set; } = new();

    [XmlElement(LeagueXml.TagTwoMatchWeekEnd)]
    public List<string> TwoMatchWeekEnd { get; set; } = new();

    [XmlElement(LeagueXml.TagDefWeekBreak)]
    public List<XmlWeekBreak> WeekBreaks { get; set; } = new();

    [XmlElement(LeagueXml.TagJoinedLeague)]
    public List<XmlJoinedLeague> JoinedLeagues { get; set; } = new();

    [XmlElement(LeagueXml.TagNewTable)]
    public List<XmlNewTable> NewTables { get; set; } = new();

    [XmlElement(LeagueXml.TagPromRel)]
    public XmlPromRel? PromRel { get; set; }

    [XmlElement(LeagueXml.TagTeams)]
    public XmlTeams? Teams { get; set; }

    /// <summary>
    /// Maps this deserialized proxy onto a new League instance, replicating
    /// the value resolution of the old C parser callbacks: the &lt;league&gt;
    /// start element creates the league (league_new(TRUE), consuming one id),
    /// the comma-split &lt;break&gt; fills the round-robin breaks, and the
    /// post-parse adjustments (AdjustRrBreaks/AdjustWeekBreaks) run.
    /// </summary>
    public League ToLeague()
    {
        // C: new_league = league_new(TRUE) with the default values.
        League league = League.New(true);

        league.Sid = Sid ?? string.Empty;
        league.Name = Name ?? string.Empty;
        league.ShortName = ShortName ?? string.Empty;
        league.Symbol = Symbol ?? string.Empty;
        league.NamesFile = NamesFile ?? Variables.Options.GetString("string_opt_player_names_file");

        if (int.TryParse(Layer, out int layerValue))
            league.Layer = layerValue;
        if (int.TryParse(FirstWeek, out int firstWeekValue))
            league.FirstWeek = firstWeekValue;
        if (int.TryParse(WeekGap, out int weekGapValue))
            league.WeekGap = weekGapValue;
        if (int.TryParse(RoundRobins, out int roundRobinsValue))
            league.RoundRobins = roundRobinsValue;
        if (int.TryParse(YellowRed, out int yellowRedValue))
            league.YellowRed = yellowRedValue;
        if (float.TryParse(AverageTalent, NumberStyles.Float, CultureInfo.InvariantCulture, out float averageTalentValue))
            league.AverageTalent = (averageTalentValue / 10000f) * LeagueXml.MaxPlayerSkill;

        foreach (string breakValue in Breaks)
        {
            foreach (string part in breakValue.Split(','))
            {
                if (int.TryParse(part, out int breakValueParsed))
                    league.RrBreaks.Add(breakValueParsed);
            }
        }

        foreach (string skip in SkipWeeksWith)
            league.SkipWeeksWith.Add(skip);

        foreach (string property in Properties)
            league.Properties.Add(property);

        foreach (string twoMatchWeek in TwoMatchWeekStart)
        {
            if (int.TryParse(twoMatchWeek, out int twoMatchWeekValue))
            {
                if (league.TwoMatchWeeks[0] == null)
                    league.TwoMatchWeeks[0] = new List<int>();
                league.TwoMatchWeeks[0].Add(twoMatchWeekValue);
            }
        }

        foreach (string twoMatchWeek in TwoMatchWeekEnd)
        {
            if (int.TryParse(twoMatchWeek, out int twoMatchWeekValue))
            {
                if (league.TwoMatchWeeks[1] == null)
                    league.TwoMatchWeeks[1] = new List<int>();
                league.TwoMatchWeeks[1].Add(twoMatchWeekValue);
            }
        }

        foreach (XmlWeekBreak xmlWeekBreak in WeekBreaks)
        {
            league.WeekBreaks.Add(new WeekBreak
            {
                Length = ParseIntOrDefault(xmlWeekBreak.Length, -1000),
                WeekNumber = ParseIntOrDefault(xmlWeekBreak.WeekNumber, 0)
            });
        }

        foreach (XmlJoinedLeague xmlJoined in JoinedLeagues)
        {
            league.JoinedLeagues.Add(new JoinedLeague
            {
                Sid = xmlJoined.Sid ?? string.Empty,
                Rr = ParseIntOrDefault(xmlJoined.Rr, 2)
            });
        }

        foreach (XmlNewTable xmlNewTable in NewTables)
        {
            league.NewTables.Add(new NewTable
            {
                Name = string.IsNullOrEmpty(xmlNewTable.Name) ? league.Name : xmlNewTable.Name,
                AddWeek = ParseIntOrDefault(xmlNewTable.AddWeek, 0)
            });
        }

        foreach (XmlPromRelElement xmlElement in PromRel?.Elements ?? new List<XmlPromRelElement>())
        {
            var element = new PromRelElement();
            if (xmlElement.Ranks.Length > 0 && int.TryParse(xmlElement.Ranks[0], out int ranksStart))
                element.Ranks[0] = ranksStart;
            if (xmlElement.Ranks.Length > 1 && int.TryParse(xmlElement.Ranks[1], out int ranksEnd))
                element.Ranks[1] = ranksEnd;
            if (int.TryParse(xmlElement.FromTable, out int fromTable))
                element.FromTable = fromTable;
            element.DestSid = xmlElement.DestSid ?? string.Empty;
            element.Type = xmlElement.Type == "promotion" ? PromRelType.Promotion
                : xmlElement.Type == "relegation" ? PromRelType.Relegation
                : PromRelType.None;
            league.PromRel.Elements.Add(element);
        }

        foreach (XmlPromGames xmlPromGames in PromRel?.PromGames ?? new List<XmlPromGames>())
        {
            league.PromRel.PromGames.Add(new PromGames
            {
                DestSid = xmlPromGames.DestSid ?? string.Empty,
                LoserSid = xmlPromGames.LoserSid ?? string.Empty,
                NumberOfAdvance = ParseIntOrDefault(xmlPromGames.NumberOfAdvance, 0),
                CupSid = xmlPromGames.CupSid ?? string.Empty
            });
        }

        foreach (XmlTeam xmlTeam in Teams?.Team ?? new List<XmlTeam>())
        {
            // C: each <team> element creates the team with team_new(TRUE),
            // consuming a fresh id.
            Team team = Team.New(true);
            // C: the team inherits the league's symbol and names file; the
            // element text overrides them only when present.
            team.Name = xmlTeam.Name ?? string.Empty;
            team.Symbol = xmlTeam.Symbol ?? league.Symbol;
            team.NamesFile = xmlTeam.NamesFile ?? league.NamesFile;
            team.DefFile = xmlTeam.DefFile ?? string.Empty;
            team.Clid = league.Id;
            if (float.TryParse(xmlTeam.AverageTalent, NumberStyles.Float, CultureInfo.InvariantCulture, out float teamAverageTalent))
                team.AverageTalent = (teamAverageTalent / 10000f) * LeagueXml.MaxPlayerSkill;
            league.Teams.Add(team);
        }

        // C: the post-parse adjustments.
        AdjustRrBreaks(league);
        AdjustWeekBreaks(league);

        return league;
    }

    /// <summary>
    /// Parses an integer from the given XML value, returning the supplied
    /// default when the value is missing or unparsable. Mirrors the C
    /// parser's per-field fallbacks (e.g. the joined-league round-robin
    /// count defaults to 2, a &lt;break_in&gt; length to -1000).
    /// </summary>
    private static int ParseIntOrDefault(string? value, int defaultValue)
    {
        if (int.TryParse(value, out int result))
            return result;
        return defaultValue;
    }

    /// <summary>
    /// Synchronise the number of round robin breaks with the number of
    /// round robins in the league. Corresponds to league_cup_adjust_rr_breaks.
    /// </summary>
    private static void AdjustRrBreaks(League league)
    {
        for (int i = league.RrBreaks.Count - 1; i >= league.RoundRobins - 1; i--)
            league.RrBreaks.RemoveAt(i);

        int defaultBreak = league.RrBreaks.Count == 0
            ? league.WeekGap
            : league.RrBreaks[league.RrBreaks.Count - 1];

        for (int i = league.RrBreaks.Count; i < league.RoundRobins - 1; i++)
            league.RrBreaks.Add(defaultBreak);
    }

    /// <summary>
    /// Set the values of the week breaks to the week gap of the league
    /// if necessary. Corresponds to league_cup_adjust_week_breaks.
    /// </summary>
    private static void AdjustWeekBreaks(League league)
    {
        for (int i = 0; i < league.WeekBreaks.Count; i++)
            if (league.WeekBreaks[i].Length == -1000)
                league.WeekBreaks[i].Length = league.WeekGap;
    }
}

/// <summary>
/// XmlSerializer type for a &lt;prom_rel&gt; element.
/// </summary>
public sealed class XmlPromRel
{
    [XmlElement(LeagueXml.TagPromGames)]
    public List<XmlPromGames> PromGames { get; set; } = new();

    [XmlElement(LeagueXml.TagPromRelElement)]
    public List<XmlPromRelElement> Elements { get; set; } = new();
}

/// <summary>
/// XmlSerializer type for a &lt;prom_games&gt; element.
/// </summary>
public sealed class XmlPromGames
{
    [XmlElement(LeagueXml.TagPromGamesDestSid)]
    public string? DestSid { get; set; }

    [XmlElement(LeagueXml.TagPromGamesLoserSid)]
    public string? LoserSid { get; set; }

    [XmlElement(LeagueXml.TagPromGamesNumberOfAdvance)]
    public string? NumberOfAdvance { get; set; }

    [XmlElement(LeagueXml.TagPromGamesCupSid)]
    public string? CupSid { get; set; }
}

/// <summary>
/// XmlSerializer type for a &lt;prom_rel_element&gt; element.
/// </summary>
public sealed class XmlPromRelElement
{
    [XmlElement(LeagueXml.TagPromRelElementRankStart)]
    public string? RankStart { get; set; }

    [XmlElement(LeagueXml.TagPromRelElementRankEnd)]
    public string? RankEnd { get; set; }

    [XmlElement(LeagueXml.TagPromRelElementDestSid)]
    public string? DestSid { get; set; }

    [XmlElement(LeagueXml.TagPromRelElementType)]
    public string? Type { get; set; }

    [XmlElement(LeagueXml.TagPromRelElementFromTable)]
    public string? FromTable { get; set; }

    /// <summary>The rank range as a two-element array, for mapping onto the domain model.</summary>
    public string[] Ranks => new[] { RankStart ?? "0", RankEnd ?? "0" };
}

/// <summary>
/// XmlSerializer type for a &lt;teams&gt; element.
/// </summary>
public sealed class XmlTeams
{
    [XmlElement(LeagueXml.TagTeam)]
    public List<XmlTeam> Team { get; set; } = new();
}

/// <summary>
/// XmlSerializer type for a &lt;team&gt; element.
/// </summary>
public sealed class XmlTeam
{
    [XmlElement(LeagueXml.TagTeamName)]
    public string? Name { get; set; }

    [XmlElement(LeagueXml.TagTeamSymbol)]
    public string? Symbol { get; set; }

    [XmlElement(LeagueXml.TagTeamNamesFile)]
    public string? NamesFile { get; set; }

    [XmlElement(LeagueXml.TagTeamAverageTalent)]
    public string? AverageTalent { get; set; }

    [XmlElement(LeagueXml.TagTeamDefFile)]
    public string? DefFile { get; set; }
}

/// <summary>
/// XmlSerializer type for a &lt;joined_league&gt; element: its text is the
/// joined league's sid, its "rr" attribute the number of round robins.
/// </summary>
public sealed class XmlJoinedLeague
{
    [XmlText]
    public string? Sid { get; set; }

    [XmlAttribute(LeagueXml.AttNameJoinedLeagueRr)]
    public string? Rr { get; set; }
}

/// <summary>
/// XmlSerializer type for a &lt;new_table&gt; element: its text is the week
/// the new table is added, its "name" attribute the table's name.
/// </summary>
public sealed class XmlNewTable
{
    [XmlText]
    public string? AddWeek { get; set; }

    [XmlAttribute(LeagueXml.AttNameNewTableName)]
    public string? Name { get; set; }
}

/// <summary>
/// XmlSerializer type for a &lt;break_in&gt; element: its text is the week
/// the break occurs, its "length" attribute the length of the break.
/// </summary>
public sealed class XmlWeekBreak
{
    [XmlText]
    public string? WeekNumber { get; set; }

    [XmlAttribute(LeagueXml.AttNameWeekBreakLength)]
    public string? Length { get; set; }
}