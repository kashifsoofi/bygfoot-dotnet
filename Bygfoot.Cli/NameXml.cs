using System.Xml;
using System.Xml.Serialization;

namespace Bygfoot.Cli;

/// <summary>
/// Static class to handle the reading of player names XML files.
/// Corresponds to the C module src/xml_name.h and src/xml_name.c
/// (xml_name_read, xml_name_read_start_element, xml_name_read_end_element
/// and xml_name_read_text).
///
/// The C markup-parser callbacks and the STATE_* state enum are replaced by
/// XmlSerializer: the file is deserialized into the XmlNames proxy type
/// below, and the names are copied into the given NameList. An absent or
/// unparsable file leaves the name list untouched (its Sid stays null), so
/// the callers can detect a missing file the same way as before.
/// </summary>
public static class NameXml
{
    // Element names of the names files. Internal (not private) because the
    // XmlNames proxy type below, which is top-level, references them in its
    // [Xml...] attributes.
    internal const string TagNames = "names";
    internal const string TagLastName = "last_name";
    internal const string TagFirstName = "first_name";

    /// <summary>
    /// Function reading a names file, filling in the first and last names
    /// of the given name list.
    /// </summary>
    /// <param name="sid">The sid of the names file to read.</param>
    /// <param name="namelist">The name list to read the names into.</param>
    public static void XmlNameRead(string sid, NameList namelist)
    {
        string fileName = FileHelper.FindSupportFile($"player_names_{sid}.xml", true);
        if (string.IsNullOrEmpty(fileName))
            return;

        XmlNames? xml;
        using (XmlReader reader = XmlReader.Create(fileName))
        {
            try
            {
                xml = new XmlSerializer(typeof(XmlNames)).Deserialize(reader) as XmlNames;
            }
            catch (Exception ex)
            {
                Debug.DebugPrintMessage($"xml_name_read: error parsing file {fileName}");
                Misc.MiscPrintError(ex, abortProgram: true);
                return;
            }
        }

        if (xml is not { })
        {
            Debug.DebugPrintMessage($"xml_name_read: error parsing file {fileName}");
            Misc.MiscPrintError(new InvalidOperationException("names root element missing"), abortProgram: true);
            return;
        }

        namelist.Sid = sid;
        namelist.FirstNames.Clear();
        namelist.FirstNames.AddRange(xml.FirstNames);
        namelist.LastNames.Clear();
        namelist.LastNames.AddRange(xml.LastNames);
    }
}

/// <summary>
/// XmlSerializer root type for names files (&lt;names&gt;): the element
/// text of each &lt;first_name&gt;/&lt;last_name&gt; child becomes an
/// entry of the corresponding list, in file order.
/// </summary>
[XmlRoot(NameXml.TagNames)]
public sealed class XmlNames
{
    [XmlElement(NameXml.TagFirstName)]
    public List<string> FirstNames { get; set; } = new();

    [XmlElement(NameXml.TagLastName)]
    public List<string> LastNames { get; set; } = new();
}