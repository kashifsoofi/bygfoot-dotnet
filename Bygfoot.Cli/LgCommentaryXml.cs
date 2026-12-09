using System.Xml;
using System.Xml.Serialization;

namespace Bygfoot.Cli;

/// <summary>
/// Static class to handle the reading of LG commentary XML files.
/// Corresponds to the C module src/xml_lg_commentary.h and src/xml_lg_commentary.c
/// (xml_lg_commentary_read, xml_lg_commentary_read_start_element, xml_lg_commentary_read_end_element,
/// xml_lg_commentary_read_text and xml_lg_commentary_event_name_to_int).
///
/// The C markup-parser callbacks and the STATE_* state enum are replaced by
/// XmlSerializer: the file is deserialized into the XmlLgCommentary* proxy
/// types below, and the commentaries are added to the given array, keeping
/// the C parser semantics (an unknown event name discards its commentaries,
/// and the priority is clamped to a minimum of 1).
/// </summary>
public static class LgCommentaryXml
{
    // Element and attribute names of the commentary files. Internal (not
    // private) because the XmlLgCommentary* proxy types below, which are
    // top-level, reference them in their [Xml...] attributes.
    internal const string TagLgCommentary = "lg_commentary";
    internal const string TagEvent = "event";
    internal const string TagEventName = "name";
    internal const string TagEventCommentary = "commentary";
    internal const string AttNameCondition = "cond";
    internal const string AttNamePriority = "pri";

    internal const string EventNameGeneral = "general";
    internal const string EventNameStartMatch = "start_match";
    internal const string EventNameHalfTime = "half_time";
    internal const string EventNameExtraTime = "extra_time";
    internal const string EventNameEndMatch = "end_match";
    internal const string EventNameLostPossession = "lost_possession";
    internal const string EventNameScoringChance = "scoring_chance";
    internal const string EventNameHeader = "header";
    internal const string EventNamePenalty = "penalty";
    internal const string EventNameFreeKick = "free_kick";
    internal const string EventNameGoal = "goal";
    internal const string EventNameOwnGoal = "own_goal";
    internal const string EventNamePost = "post";
    internal const string EventNameMiss = "miss";
    internal const string EventNameCornerKick = "corner";
    internal const string EventNameKeeperPushedInCorner = "keeper_pushed_in_corner";
    internal const string EventNamePlayerPushedInCorner = "player_pushed_in_corner";
    internal const string EventNameSave = "save";
    internal const string EventNameCrossBar = "cross_bar";
    internal const string EventNameFoul = "foul";
    internal const string EventNameFoulYellow = "foul_yellow";
    internal const string EventNameFoulRed = "foul_red";
    internal const string EventNameFoulRedInjury = "foul_red_injury";
    internal const string EventNameSendOff = "send_off";
    internal const string EventNameInjury = "injury";
    internal const string EventNameTempInjury = "temp_injury";
    internal const string EventNamePenalties = "penalties";
    internal const string EventNameStadiumBreakdown = "stadium_breakdown";
    internal const string EventNameStadiumRiots = "stadium_riots";
    internal const string EventNameStadiumFire = "stadium_fire";
    internal const string EventNameSubstitution = "substitution";
    internal const string EventNameStructureChange = "structure_change";
    internal const string EventNameStyleChange = "style_change";
    internal const string EventNameBoostChange = "boost_change";

    /// <summary>
    /// Function reading an XML file specifying the LG commentary.
    /// Commentaries get appended to the lg commentary array of the event.
    /// </summary>
    /// <param name="commentaryFile">Name of the LG commentary xml file.</param>
    /// <param name="lgCommentary">The array to append the commentaries to.</param>
    public static void XmlLgCommentaryRead(string commentaryFile, IList<LgCommentary>[] lgCommentary)
    {
        XmlLgCommentary? xml;
        using (XmlReader reader = XmlReader.Create(commentaryFile))
        {
            try
            {
                xml = new XmlSerializer(typeof(XmlLgCommentary)).Deserialize(reader) as XmlLgCommentary;
            }
            catch (Exception ex)
            {
                Debug.DebugPrintMessage($"xml_lg_commentary_read: error parsing file {commentaryFile}");
                Misc.MiscPrintError(ex, abortProgram: true);
                return;
            }
        }

        if (xml is not { })
        {
            Debug.DebugPrintMessage($"xml_lg_commentary_read: error parsing file {commentaryFile}");
            Misc.MiscPrintError(new InvalidOperationException("lg_commentary root element missing"), abortProgram: true);
            return;
        }

        foreach (XmlEvent xmlEvent in xml.Events)
        {
            int eventType = XmlLgCommentaryEventNameToInt(xmlEvent.Name ?? string.Empty);
            if (eventType == -1)
                continue;

            foreach (XmlCommentary xmlCommentary in xmlEvent.Commentaries)
            {
                int priority = 1;
                if (xmlCommentary.Priority != null && int.TryParse(xmlCommentary.Priority, out int priorityValue))
                    priority = priorityValue;

                lgCommentary[eventType].Add(new LgCommentary
                {
                    Text = xmlCommentary.Text,
                    Condition = xmlCommentary.Condition,
                    Priority = Math.Max(1, priority),
                    Id = Bygfoot.LgCommentaryIdNew()
                });
            }
        }
    }

    /// <summary>
    /// Return the appropriate enum integer going with the event string.
    /// </summary>
    /// <param name="eventName">The event name.</param>
    /// <returns>The integer value of the event type, or -1 if unknown.</returns>
    public static int XmlLgCommentaryEventNameToInt(string eventName)
    {
        return eventName switch
        {
            EventNameGeneral => (int)LiveGameEventType.General,
            EventNameStartMatch => (int)LiveGameEventType.StartMatch,
            EventNameHalfTime => (int)LiveGameEventType.HalfTime,
            EventNameExtraTime => (int)LiveGameEventType.ExtraTime,
            EventNameEndMatch => (int)LiveGameEventType.EndMatch,
            EventNameLostPossession => (int)LiveGameEventType.LostPossession,
            EventNameScoringChance => (int)LiveGameEventType.ScoringChance,
            EventNameHeader => (int)LiveGameEventType.Header,
            EventNamePenalty => (int)LiveGameEventType.Penalty,
            EventNameFreeKick => (int)LiveGameEventType.FreeKick,
            EventNameGoal => (int)LiveGameEventType.Goal,
            EventNameOwnGoal => (int)LiveGameEventType.OwnGoal,
            EventNamePost => (int)LiveGameEventType.Post,
            EventNameMiss => (int)LiveGameEventType.Miss,
            EventNameCornerKick => (int)LiveGameEventType.CornerKick,
            EventNameKeeperPushedInCorner => (int)LiveGameEventType.KeeperPushedInCorner,
            EventNamePlayerPushedInCorner => (int)LiveGameEventType.PlayerPushedInCorner,
            EventNameSave => (int)LiveGameEventType.Save,
            EventNameCrossBar => (int)LiveGameEventType.CrossBar,
            EventNameFoul => (int)LiveGameEventType.Foul,
            EventNameFoulYellow => (int)LiveGameEventType.FoulYellow,
            EventNameFoulRed => (int)LiveGameEventType.FoulRed,
            EventNameFoulRedInjury => (int)LiveGameEventType.FoulRedInjury,
            EventNameSendOff => (int)LiveGameEventType.SendOff,
            EventNameInjury => (int)LiveGameEventType.Injury,
            EventNameTempInjury => (int)LiveGameEventType.TempInjury,
            EventNamePenalties => (int)LiveGameEventType.Penalties,
            EventNameStadiumBreakdown => (int)LiveGameEventType.StadiumBreakdown,
            EventNameStadiumRiots => (int)LiveGameEventType.StadiumRiots,
            EventNameStadiumFire => (int)LiveGameEventType.StadiumFire,
            EventNameSubstitution => (int)LiveGameEventType.Substitution,
            EventNameStructureChange => (int)LiveGameEventType.StructureChange,
            EventNameStyleChange => (int)LiveGameEventType.StyleChangeAllOutDefend,
            EventNameBoostChange => (int)LiveGameEventType.BoostChangeAnti,
            _ => -1
        };
    }
}

/// <summary>
/// XmlSerializer root type for LG commentary files (&lt;lg_commentary&gt;).
/// </summary>
[XmlRoot(LgCommentaryXml.TagLgCommentary)]
public sealed class XmlLgCommentary
{
    [XmlElement(LgCommentaryXml.TagEvent)]
    public List<XmlEvent> Events { get; set; } = new();
}

/// <summary>
/// XmlSerializer type for an &lt;event&gt; element: its &lt;name&gt; child
/// selects the commentary bucket, and it holds the &lt;commentary&gt; texts.
/// </summary>
public sealed class XmlEvent
{
    /// <summary>Text of the name element (the event type, e.g. "general").</summary>
    [XmlElement(LgCommentaryXml.TagEventName)]
    public string? Name { get; set; }

    [XmlElement(LgCommentaryXml.TagEventCommentary)]
    public List<XmlCommentary> Commentaries { get; set; } = new();
}

/// <summary>
/// XmlSerializer type for a &lt;commentary&gt; element: the element text is
/// the commentary, while the priority and condition attributes control when
/// it gets considered.
/// </summary>
public sealed class XmlCommentary
{
    [XmlText]
    public string Text { get; set; } = string.Empty;

    [XmlAttribute(LgCommentaryXml.AttNamePriority)]
    public string? Priority { get; set; }

    [XmlAttribute(LgCommentaryXml.AttNameCondition)]
    public string? Condition { get; set; }
}