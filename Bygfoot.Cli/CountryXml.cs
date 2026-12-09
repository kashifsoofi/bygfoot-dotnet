using System.Globalization;
using System.Xml;
using System.Xml.Serialization;

namespace Bygfoot.Cli;

/// <summary>
/// Static class to handle the reading of country XML files.
/// Corresponds to the C module src/xml_country.h and src/xml_country.c
/// (xml_country_read, xml_country_read_start_element, xml_country_read_end_element
/// and xml_country_read_text).
///
/// The C markup-parser callbacks and the STATE_* state enum are replaced by
/// XmlSerializer: the file is deserialized into the XmlCountry proxy type
/// below, and its league/cup file references are read through the league and
/// cup loaders. This mirrors the C xml_country_read_text behaviour, where the
/// &lt;league&gt;/&lt;cup&gt; element text is the name of the file to read
/// and the scalar fields keep the same defaults (an unparsable rating falls
/// back to 0, and a missing sid falls back to "NONAME").
/// </summary>
public static class CountryXml
{
    // Element names of the country files. Internal (not private) because the
    // XmlCountry proxy type below, which is top-level, references them in its
    // [Xml...] attributes.
    internal const string TagCountry = "country";
    internal const string TagDefName = "name";
    internal const string TagRating = "rating";
    internal const string TagDefSymbol = "symbol";
    internal const string TagDefSid = "sid";
    internal const string TagSupernational = "supernational";
    internal const string TagLeagues = "leagues";
    internal const string TagLeague = "league";
    internal const string TagCups = "cups";
    internal const string TagCup = "cup";

    /// <summary>
    /// Function reading an XML file specifying a country.
    /// </summary>
    /// <param name="countryName">Name of the country xml file.</param>
    /// <param name="cntry">The country to read the league and cup files for.</param>
    public static void XmlCountryRead(string countryName, Country cntry)
    {
        string fileName = FileHelper.FindSupportFile(countryName, false);
        if (fileName == null)
            fileName = FileHelper.FindSupportFile($"country_{countryName}.xml", true);
        if (string.IsNullOrEmpty(fileName))
            return;

        // C: free_country(cntry, TRUE); — the old country is discarded
        // before the new file is read, so the arrays start empty and the
        // sid falls back to the C default.
        cntry.Name = string.Empty;
        cntry.Symbol = string.Empty;
        cntry.SId = "NONAME";
        cntry.Leagues.Clear();
        cntry.Cups.Clear();
        cntry.AllCups.Clear();

        XmlCountry? xml;
        using (XmlReader reader = XmlReader.Create(fileName))
        {
            try
            {
                xml = new XmlSerializer(typeof(XmlCountry)).Deserialize(reader) as XmlCountry;
            }
            catch (Exception ex)
            {
                Debug.DebugPrintMessage($"xml_country_read: error parsing file {fileName}");
                Misc.MiscPrintError(ex, abortProgram: true);
                return;
            }
        }

        if (xml is not { })
        {
            Debug.DebugPrintMessage($"xml_country_read: error parsing file {fileName}");
            Misc.MiscPrintError(new InvalidOperationException("country root element missing"), abortProgram: true);
            return;
        }

        xml.FillCountry(cntry);

        for (int i = 0; i < cntry.Leagues.Count; i++)
            if (cntry.Leagues[i].Layer == -1)
                cntry.Leagues[i].Layer = i + 1;
    }
}

/// <summary>
/// XmlSerializer root type for country files (&lt;country&gt;): the scalar
/// fields are copied onto the domain country, and the &lt;leagues&gt; and
/// &lt;cups&gt; children hold the file names read through the league and cup
/// loaders.
/// </summary>
[XmlRoot(CountryXml.TagCountry)]
public sealed class XmlCountry
{
    /// <summary>Text of the name element.</summary>
    [XmlElement(CountryXml.TagDefName)]
    public string? Name { get; set; }

    /// <summary>Text of the rating element, parsed as an integer.</summary>
    [XmlElement(CountryXml.TagRating)]
    public string? Rating { get; set; }

    /// <summary>Text of the symbol element.</summary>
    [XmlElement(CountryXml.TagDefSymbol)]
    public string? Symbol { get; set; }

    /// <summary>Text of the sid element.</summary>
    [XmlElement(CountryXml.TagDefSid)]
    public string? Sid { get; set; }

    /// <summary>Text of the supernational element (kept for parity with the
    /// C parser, which ignores it).</summary>
    [XmlElement(CountryXml.TagSupernational)]
    public string? Supernational { get; set; }

    /// <summary>The league file names declared by the &lt;leagues&gt; element.</summary>
    [XmlArray(CountryXml.TagLeagues), XmlArrayItem(CountryXml.TagLeague)]
    public List<string> Leagues { get; set; } = new();

    /// <summary>The cup file names declared by the &lt;cups&gt; element.</summary>
    [XmlArray(CountryXml.TagCups), XmlArrayItem(CountryXml.TagCup)]
    public List<string> Cups { get; set; } = new();

    /// <summary>
    /// Maps this deserialized proxy onto the given country, replicating the
    /// value resolution of the old C parser callbacks: the scalar fields are
    /// copied (an unparsable rating falls back to 0, a missing sid to
    /// "NONAME"), and the league/cup file references are read through the
    /// league and cup loaders, in file order.
    /// </summary>
    public void FillCountry(Country cntry)
    {
        cntry.Name = Name ?? string.Empty;
        cntry.Symbol = Symbol ?? string.Empty;
        cntry.SId = Sid ?? "NONAME";
        if (float.TryParse(Rating, NumberStyles.Float, CultureInfo.InvariantCulture, out float ratingValue))
            cntry.Rating = (int)ratingValue;

        foreach (string league in Leagues)
            LeagueXml.XmlLeagueRead(league, cntry.Leagues);

        foreach (string cup in Cups)
            CupXml.XmlCupRead(cup, cntry.Cups);
    }
}