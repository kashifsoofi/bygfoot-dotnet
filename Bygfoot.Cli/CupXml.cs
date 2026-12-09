using System.Globalization;
using System.Xml;
using System.Xml.Serialization;

namespace Bygfoot.Cli;

/// <summary>
/// Static class to handle the reading of cup XML files.
/// Corresponds to the C module src/xml_cup.h and src/xml_cup.c
/// (xml_cup_read, xml_cup_read_start_element, xml_cup_read_end_element
/// and xml_cup_read_text).
///
/// The C markup-parser callbacks and the STATE_* state enum are replaced by
/// XmlSerializer: the file is deserialized into the Xml* proxy types below,
/// and the values are mapped onto the domain objects (Cup, CupRound,
/// CupChooseTeam, WeekBreak, CupRoundWait) with the same leniency as the
/// C parser (an unparsable number falls back to the documented default
/// instead of throwing).
/// </summary>
public static class CupXml
{
    // Element and attribute names of the cup files. Internal (not private)
    // because the Xml* proxy types below, which are top-level, reference
    // them in their [Xml...] attributes.
    internal const string TagCup = "cup";
    internal const string TagGroup = "group";
    internal const string TagLastWeek = "last_week";
    internal const string TagAddWeek = "add_week";
    internal const string TagTalentDiff = "talent_diff";
    internal const string TagCupRounds = "cup_rounds";
    internal const string TagCupRound = "cup_round";
    internal const string TagCupRoundName = "round_name";
    internal const string TagCupRoundNewTeams = "new_teams";
    internal const string TagCupRoundByes = "byes";
    internal const string TagCupRoundHomeAway = "home_away";
    internal const string TagCupRoundReplay = "replay";
    internal const string TagCupRoundNeutral = "neutral";
    internal const string TagCupRoundDelay = "delay";
    internal const string TagCupRoundRandomiseTeams = "randomise_teams";
    internal const string TagCupRoundNumberOfGroups = "number_of_groups";
    internal const string TagCupRoundNumberOfAdvance = "number_of_advance";
    internal const string TagCupRoundNumberOfBestAdvance = "number_of_best_advance";
    internal const string TagCupRoundRoundRobins = "round_robins";
    internal const string TagCupRoundBreak = "break";
    internal const string TagCupRoundWait = "wait_for_cup";
    internal const string TagCupRoundTwoMatchWeekStart = "two_match_week_start";
    internal const string TagCupRoundTwoMatchWeekEnd = "two_match_week_end";
    internal const string TagCupRoundTwoMatchWeek = "two_match_week";
    internal const string TagChooseTeams = "choose_teams";
    internal const string TagChooseTeam = "choose_team";
    internal const string TagChooseTeamSid = "choose_team_sid";
    internal const string TagChooseTeamNumberOfTeams = "number_of_teams";
    internal const string TagChooseTeamStartIdx = "start_idx";
    internal const string TagChooseTeamEndIdx = "end_idx";
    internal const string TagChooseTeamRandomly = "randomly";
    internal const string TagChooseTeamGenerate = "generate";
    internal const string TagChooseTeamSkipGroupCheck = "skip_group_check";
    internal const string TagChooseTeamFromTable = "from_table";
    internal const string TagChooseTeamPreload = "preload";
    internal const string TagDefName = "name";
    internal const string TagDefShortName = "short_name";
    internal const string TagDefSymbol = "symbol";
    internal const string TagDefSid = "sid";
    internal const string TagDefProperty = "property";
    internal const string TagDefWeekGap = "week_gap";
    internal const string TagDefWeekBreak = "break_in";
    internal const string TagDefSkipWeeksWith = "skip_weeks_with";
    internal const string TagDefYellowRed = "yellow_red";

    internal const string AttNameCupRoundWaitRound = "round";
    internal const string AttNameWeekBreakLength = "length";

    private const float MaxTalentDiffDivisor = 10000f;

    /// <summary>
    /// Function reading an XML file specifying a cup.
    /// A new cup is filled in and appended to the given list.
    /// </summary>
    /// <param name="cupName">Name of the cup xml file.</param>
    /// <param name="cups">The list to append the new cup to.</param>
    public static void XmlCupRead(string cupName, IList<Cup> cups)
    {
        string fileName = FileHelper.FindSupportFile(cupName, false);
        if (fileName == null)
            fileName = FileHelper.FindSupportFile($"cup_{cupName}.xml", true);
        if (string.IsNullOrEmpty(fileName))
            return;

        XmlCup? xml;
        using (XmlReader reader = XmlReader.Create(fileName))
        {
            try
            {
                xml = new XmlSerializer(typeof(XmlCup)).Deserialize(reader) as XmlCup;
            }
            catch (Exception ex)
            {
                Debug.DebugPrintMessage($"xml_cup_read: error parsing file {fileName}");
                Misc.MiscPrintError(ex, abortProgram: true);
                return;
            }
        }

        if (xml is not { })
        {
            Debug.DebugPrintMessage($"xml_cup_read: error parsing file {fileName}");
            Misc.MiscPrintError(new InvalidOperationException("cup root element missing"), abortProgram: true);
            return;
        }

        Cup cup = xml.ToCup();
        cup.Id = Bygfoot.CupIdNew();
        cups.Add(cup);
    }

    /// <summary>
    /// Function reading a cup from an XML node.
    /// A new cup is filled in and returned.
    /// </summary>
    /// <param name="node">The cup XML node.</param>
    /// <returns>The cup we read.</returns>
    public static Cup XmlCupReadFromNode(XmlNode node)
    {
        XmlCup? xml;
        using (XmlReader reader = XmlReader.Create(node.OuterXml))
        {
            try
            {
                xml = new XmlSerializer(typeof(XmlCup)).Deserialize(reader) as XmlCup;
            }
            catch (Exception ex)
            {
                Debug.DebugPrintMessage("xml_cup_read: error parsing node");
                Misc.MiscPrintError(ex, abortProgram: true);
                return Cup.New(false);
            }
        }

        if (xml is not { })
        {
            Debug.DebugPrintMessage("xml_cup_read: error parsing node");
            Misc.MiscPrintError(new InvalidOperationException("cup root element missing"), abortProgram: true);
            return Cup.New(false);
        }

        Cup cup = xml.ToCup();
        cup.Id = Bygfoot.CupIdNew();
        return cup;
    }
}

/// <summary>
/// XmlSerializer root type for cup files (&lt;cup&gt;): the scalar fields
/// are copied onto the domain cup, and the nested rounds/choose-teams are
/// mapped onto the domain objects in file order.
/// </summary>
[XmlRoot(CupXml.TagCup)]
public sealed class XmlCup
{
    /// <summary>Text of the name element.</summary>
    [XmlElement(CupXml.TagDefName)]
    public string? Name { get; set; }

    /// <summary>Text of the short name element.</summary>
    [XmlElement(CupXml.TagDefShortName)]
    public string? ShortName { get; set; }

    /// <summary>Text of the symbol element.</summary>
    [XmlElement(CupXml.TagDefSymbol)]
    public string? Symbol { get; set; }

    /// <summary>Text of the sid element.</summary>
    [XmlElement(CupXml.TagDefSid)]
    public string? Sid { get; set; }

    /// <summary>Text of the group element.</summary>
    [XmlElement(CupXml.TagGroup)]
    public string? Group { get; set; }

    /// <summary>Text of the last week element.</summary>
    [XmlElement(CupXml.TagLastWeek)]
    public string? LastWeek { get; set; }

    /// <summary>Text of the add week element.</summary>
    [XmlElement(CupXml.TagAddWeek)]
    public string? AddWeek { get; set; }

    /// <summary>Text of the talent diff element.</summary>
    [XmlElement(CupXml.TagTalentDiff)]
    public string? TalentDiff { get; set; }

    /// <summary>Text of the week gap element.</summary>
    [XmlElement(CupXml.TagDefWeekGap)]
    public string? WeekGap { get; set; }

    /// <summary>Text of the yellow red element.</summary>
    [XmlElement(CupXml.TagDefYellowRed)]
    public string? YellowRed { get; set; }

    /// <summary>The property elements.</summary>
    [XmlElement(CupXml.TagDefProperty)]
    public List<string> Properties { get; set; } = new();

    /// <summary>The break-in elements.</summary>
    [XmlElement(CupXml.TagDefWeekBreak)]
    public List<XmlWeekBreak> WeekBreaks { get; set; } = new();

    /// <summary>The skip weeks with elements.</summary>
    [XmlElement(CupXml.TagDefSkipWeeksWith)]
    public List<string> SkipWeeksWith { get; set; } = new();

    /// <summary>The cup rounds declared by the &lt;cup_rounds&gt; element.</summary>
    [XmlArray(CupXml.TagCupRounds), XmlArrayItem(CupXml.TagCupRound)]
    public List<XmlCupRound> CupRounds { get; set; } = new();

    /// <summary>
    /// Maps this deserialized proxy onto the domain cup, replicating the
    /// value resolution of the old C parser: the scalar fields are copied
    /// (an unparsable number falls back to the documented default), and the
    /// nested rounds/choose-teams are mapped onto the domain objects.
    /// </summary>
    public Cup ToCup()
    {
        Cup cup = Cup.New(false);

        cup.Name = Name ?? string.Empty;
        cup.ShortName = ShortName ?? string.Empty;
        cup.Symbol = Symbol ?? string.Empty;
        cup.Sid = Sid ?? string.Empty;
        cup.Group = ParseIntOrDefault(Group, -1);
        cup.LastWeek = ParseIntOrDefault(LastWeek, -1);
        cup.AddWeek = ParseIntOrDefault(AddWeek, 0);
        cup.WeekGap = ParseIntOrDefault(WeekGap, 1);
        cup.YellowRed = ParseIntOrDefault(YellowRed, 1000);
        cup.TalentDiff = ParseFloatOrDefault(TalentDiff, 0f);

        foreach (string property in Properties)
            cup.Properties.Add(property);

        foreach (string skip in SkipWeeksWith)
            cup.SkipWeeksWith.Add(skip);

        foreach (XmlWeekBreak xmlWeekBreak in WeekBreaks)
        {
            cup.WeekBreaks.Add(new WeekBreak
            {
                Length = ParseIntOrDefault(xmlWeekBreak.Length, -1000),
                WeekNumber = ParseIntOrDefault(xmlWeekBreak.WeekNumber, 0)
            });
        }

        foreach (XmlCupRound xmlRound in CupRounds)
        {
            // C: the </cup_round> end element forces a single round robin when
            // there is no home/away split, then synchronises the break list with
            // the (possibly new) round robin count before the round is appended.
            CupRound round = xmlRound.ToCupRound();
            if (!round.HomeAway)
                round.RoundRobins = 1;
            League.LeagueCupAdjustRrBreaks(round.RrBreaks, round.RoundRobins, cup.WeekGap);
            cup.Rounds.Add(round);
        }

        return cup;
    }

    /// <summary>
    /// Parses an integer from the given XML value, returning the supplied
    /// default when the value is missing or unparsable.
    /// </summary>
    private static int ParseIntOrDefault(string? value, int defaultValue)
    {
        if (int.TryParse(value, out int result))
            return result;
        return defaultValue;
    }

    /// <summary>
    /// Parses a float from the given XML value, returning the supplied
    /// default when the value is missing or unparsable.
    /// </summary>
    private static float ParseFloatOrDefault(string? value, float defaultValue)
    {
        if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float result))
            return result;
        return defaultValue;
    }
}

/// <summary>
/// XmlSerializer type for a &lt;cup_round&gt; element: the scalar fields
/// are copied onto the domain round, and the nested choose-teams are mapped
/// onto the domain objects in file order.
/// </summary>
public sealed class XmlCupRound
{
    /// <summary>Text of the name element.</summary>
    [XmlElement(CupXml.TagCupRoundName)]
    public string? Name { get; set; }

    /// <summary>Text of the new teams element.</summary>
    [XmlElement(CupXml.TagCupRoundNewTeams)]
    public string? NewTeams { get; set; }

    /// <summary>Text of the byes element.</summary>
    [XmlElement(CupXml.TagCupRoundByes)]
    public string? Byes { get; set; }

    /// <summary>Text of the home away element.</summary>
    [XmlElement(CupXml.TagCupRoundHomeAway)]
    public string? HomeAway { get; set; }

    /// <summary>Text of the replay element.</summary>
    [XmlElement(CupXml.TagCupRoundReplay)]
    public string? Replay { get; set; }

    /// <summary>Text of the neutral element.</summary>
    [XmlElement(CupXml.TagCupRoundNeutral)]
    public string? Neutral { get; set; }

    /// <summary>Text of the delay element.</summary>
    [XmlElement(CupXml.TagCupRoundDelay)]
    public string? Delay { get; set; }

    /// <summary>Text of the randomise teams element.</summary>
    [XmlElement(CupXml.TagCupRoundRandomiseTeams)]
    public string? RandomiseTeams { get; set; }

    /// <summary>Text of the number of groups element.</summary>
    [XmlElement(CupXml.TagCupRoundNumberOfGroups)]
    public string? NumberOfGroups { get; set; }

    /// <summary>Text of the number of advance element.</summary>
    [XmlElement(CupXml.TagCupRoundNumberOfAdvance)]
    public string? NumberOfAdvance { get; set; }

    /// <summary>Text of the number of best advance element.</summary>
    [XmlElement(CupXml.TagCupRoundNumberOfBestAdvance)]
    public string? NumberOfBestAdvance { get; set; }

    /// <summary>Text of the round robins element.</summary>
    [XmlElement(CupXml.TagCupRoundRoundRobins)]
    public string? RoundRobins { get; set; }

    /// <summary>Text of the break element.</summary>
    [XmlElement(CupXml.TagCupRoundBreak)]
    public string? Break { get; set; }

    /// <summary>Text of the two match week element.</summary>
    [XmlElement(CupXml.TagCupRoundTwoMatchWeek)]
    public string? TwoMatchWeek { get; set; }

    /// <summary>The two match week start elements.</summary>
    [XmlElement(CupXml.TagCupRoundTwoMatchWeekStart)]
    public List<string> TwoMatchWeekStart { get; set; } = new();

    /// <summary>The two match week end elements.</summary>
    [XmlElement(CupXml.TagCupRoundTwoMatchWeekEnd)]
    public List<string> TwoMatchWeekEnd { get; set; } = new();

    /// <summary>The wait for cup elements.</summary>
    [XmlElement(CupXml.TagCupRoundWait)]
    public List<XmlWaitForCup> Waits { get; set; } = new();

    /// <summary>The choose teams element.</summary>
    [XmlArray(CupXml.TagChooseTeams), XmlArrayItem(CupXml.TagChooseTeam)]
    public List<XmlChooseTeam> ChooseTeams { get; set; } = new();

    /// <summary>
    /// Maps this deserialized proxy onto the domain round, replicating the
    /// value resolution of the old C parser: the scalar fields are copied
    /// (an unparsable number falls back to the documented default), and the
    /// nested choose-teams are mapped onto the domain objects.
    /// </summary>
    public CupRound ToCupRound()
    {
        CupRound round = Cup.CupRoundNew();

        round.Name = Name ?? string.Empty;
        round.NewTeams = ParseIntOrDefault(NewTeams, 0);
        round.Byes = ParseIntOrDefault(Byes, -1);
        round.HomeAway = ParseIntOrDefault(HomeAway, 1) != 0;
        round.Replay = ParseIntOrDefault(Replay, 0);
        round.Neutral = ParseIntOrDefault(Neutral, 0) != 0;
        round.Delay = ParseIntOrDefault(Delay, 0);
        round.RandomiseTeams = ParseIntOrDefault(RandomiseTeams, 1) != 0;
        round.RoundRobinNumberOfGroups = ParseIntOrDefault(NumberOfGroups, 0);
        round.RoundRobinNumberOfAdvance = ParseIntOrDefault(NumberOfAdvance, 0);
        round.RoundRobinNumberOfBestAdvance = ParseIntOrDefault(NumberOfBestAdvance, 0);
        round.RoundRobins = ParseIntOrDefault(RoundRobins, 2);
        round.TwoMatchWeek = ParseIntOrDefault(TwoMatchWeek, 0) != 0;

        foreach (string breakValue in (Break ?? string.Empty).Split(','))
        {
            if (int.TryParse(breakValue, out int breakValueParsed))
                round.RrBreaks.Add(breakValueParsed);
        }

        foreach (string twoMatchWeek in TwoMatchWeekStart)
        {
            if (int.TryParse(twoMatchWeek, out int twoMatchWeekValue))
            {
                if (round.TwoMatchWeeks[0] == null)
                    round.TwoMatchWeeks[0] = new List<int>();
                round.TwoMatchWeeks[0].Add(twoMatchWeekValue);
            }
        }

        foreach (string twoMatchWeek in TwoMatchWeekEnd)
        {
            if (int.TryParse(twoMatchWeek, out int twoMatchWeekValue))
            {
                if (round.TwoMatchWeeks[1] == null)
                    round.TwoMatchWeeks[1] = new List<int>();
                round.TwoMatchWeeks[1].Add(twoMatchWeekValue);
            }
        }

        foreach (XmlWaitForCup xmlWait in Waits)
        {
            round.Waits.Add(new CupRoundWait
            {
                CupSid = xmlWait.Cup ?? string.Empty,
                CupRound = ParseIntOrDefault(xmlWait.Round, -1)
            });
        }

        foreach (XmlChooseTeam xmlChooseTeam in ChooseTeams)
            round.ChooseTeams.Add(xmlChooseTeam.ToCupChooseTeam());

        return round;
    }

    /// <summary>
    /// Parses an integer from the given XML value, returning the supplied
    /// default when the value is missing or unparsable.
    /// </summary>
    private static int ParseIntOrDefault(string? value, int defaultValue)
    {
        if (int.TryParse(value, out int result))
            return result;
        return defaultValue;
    }
}

/// <summary>
/// XmlSerializer type for a &lt;wait_for_cup&gt; element: the element text
/// is the cup sid, while the round attribute is the round number.
/// </summary>
public sealed class XmlWaitForCup
{
    /// <summary>Sid of the cup we wait for.</summary>
    [XmlText]
    public string? Cup { get; set; }

    /// <summary>Round of the cup we wait for.</summary>
    [XmlAttribute(CupXml.AttNameCupRoundWaitRound)]
    public string? Round { get; set; }
}

/// <summary>
/// XmlSerializer type for a &lt;choose_team&gt; element: the scalar fields
/// are copied onto the domain choose-team.
/// </summary>
public sealed class XmlChooseTeam
{
    /// <summary>Text of the sid element.</summary>
    [XmlElement(CupXml.TagChooseTeamSid)]
    public string? Sid { get; set; }

    /// <summary>Text of the number of teams element.</summary>
    [XmlElement(CupXml.TagChooseTeamNumberOfTeams)]
    public string? NumberOfTeams { get; set; }

    /// <summary>Text of the start index element.</summary>
    [XmlElement(CupXml.TagChooseTeamStartIdx)]
    public string? StartIdx { get; set; }

    /// <summary>Text of the end index element.</summary>
    [XmlElement(CupXml.TagChooseTeamEndIdx)]
    public string? EndIdx { get; set; }

    /// <summary>Text of the randomly element.</summary>
    [XmlElement(CupXml.TagChooseTeamRandomly)]
    public string? Randomly { get; set; }

    /// <summary>Text of the generate element.</summary>
    [XmlElement(CupXml.TagChooseTeamGenerate)]
    public string? Generate { get; set; }

    /// <summary>Text of the skip group check element.</summary>
    [XmlElement(CupXml.TagChooseTeamSkipGroupCheck)]
    public string? SkipGroupCheck { get; set; }

    /// <summary>Text of the from table element.</summary>
    [XmlElement(CupXml.TagChooseTeamFromTable)]
    public string? FromTable { get; set; }

    /// <summary>Text of the preload element.</summary>
    [XmlElement(CupXml.TagChooseTeamPreload)]
    public string? Preload { get; set; }

    /// <summary>
    /// Maps this deserialized proxy onto the domain choose-team, replicating
    /// the value resolution of the old C parser: the scalar fields are
    /// copied (an unparsable number falls back to the documented default).
    /// </summary>
    public CupChooseTeam ToCupChooseTeam()
    {
        CupChooseTeam chooseTeam = Cup.CupChooseTeamNew();

        chooseTeam.Sid = Sid ?? string.Empty;
        chooseTeam.NumberOfTeams = ParseIntOrDefault(NumberOfTeams, -1);
        chooseTeam.StartIdx = ParseIntOrDefault(StartIdx, -1);
        chooseTeam.EndIdx = ParseIntOrDefault(EndIdx, -1);
        chooseTeam.Randomly = ParseIntOrDefault(Randomly, 0) != 0;
        chooseTeam.Generate = ParseIntOrDefault(Generate, 0) != 0;
        chooseTeam.SkipGroupCheck = ParseIntOrDefault(SkipGroupCheck, 0) != 0;
        chooseTeam.FromTable = ParseIntOrDefault(FromTable, 0);
        chooseTeam.Preload = ParseIntOrDefault(Preload, 1) != 0;

        return chooseTeam;
    }

    /// <summary>
    /// Parses an integer from the given XML value, returning the supplied
    /// default when the value is missing or unparsable.
    /// </summary>
    private static int ParseIntOrDefault(string? value, int defaultValue)
    {
        if (int.TryParse(value, out int result))
            return result;
        return defaultValue;
    }
}