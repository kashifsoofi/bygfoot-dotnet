using System.Globalization;
using System.Xml;
using System.Xml.Serialization;

namespace Bygfoot.Cli;

/// <summary>
/// Static class to handle the reading of news XML files.
/// Corresponds to the C module src/xml_news.h and src/xml_news.c
/// (xml_news_read, xml_news_read_start_element, xml_news_read_end_element,
/// xml_news_read_text and xml_news_article_type_to_int).
///
/// The C markup-parser callbacks and the STATE_* state enum are replaced by
/// XmlSerializer: the file is deserialized into the XmlNews* proxy types
/// below, and XmlNews.ToArticles() maps the values onto the domain POCOs
/// (NewsArticle, NewsText). The priority/condition are kept as strings on
/// the proxies so the same leniency as the C parser is kept (an unparsable
/// priority falls back to the default instead of throwing).
/// </summary>
public static class NewsXml
{
    // Element and attribute names of the news files. Internal (not private)
    // because the XmlNews* proxy types below, which are top-level, reference
    // them in their [Xml...] attributes.
    internal const string TagNews = "news";
    internal const string TagArticle = "news_article";
    internal const string TagArticleType = "type";
    internal const string TagArticleCondition = "condition";
    internal const string TagArticlePriority = "priority";
    internal const string TagArticleTitle = "title";
    internal const string TagArticleSubtitle = "subtitle";

    internal const string AttNameTextPriority = "priority";
    internal const string AttNameTextCondition = "condition";

    internal const string ArticleTypeNameMatch = "match";
    internal const string ArticleTypeNameFinances = "finances";
    internal const string ArticleTypeNameStarPlayerTransfer = "star_player_transfer";
    internal const string ArticleTypeNameLeagueChampion = "league_champion";
    internal const string ArticleTypeNameCupQualification = "cup_qualification";
    internal const string ArticleTypeNameRelegation = "relegation";

    /// <summary>
    /// Function reading an XML file specifying the news articles.
    /// The loaded articles replace the previous ones.
    /// </summary>
    /// <param name="newsFile">Name of the news xml file (e.g. 'news_en.xml')
    /// to be read. Full path is not necessary, if the file is located in
    /// one of the support directories; neither are the prefix 'news_'
    /// or the suffix '.xml'.</param>
    public static void XmlNewsRead(string newsFile)
    {
        if (!File.Exists(newsFile))
            return;

        XmlNews? xml;
        using (XmlReader reader = XmlReader.Create(newsFile))
        {
            try
            {
                xml = new XmlSerializer(typeof(XmlNews)).Deserialize(reader) as XmlNews;
            }
            catch (Exception ex)
            {
                Debug.DebugPrintMessage($"xml_news_read: error parsing file {newsFile}");
                Misc.MiscPrintError(ex, abortProgram: true);
                return;
            }
        }

        if (xml is not { })
        {
            Debug.DebugPrintMessage($"xml_news_read: error parsing file {newsFile}");
            Misc.MiscPrintError(new InvalidOperationException("news root element missing"), abortProgram: true);
            return;
        }

        Variables.News = xml.ToArticles();
    }

    /// <summary>
    /// Return the appropriate enum integer going with the type string.
    /// </summary>
    /// <param name="typeString">The type string.</param>
    /// <returns>The integer value of the news article type, or -1 if the
    /// type name is unknown.</returns>
    public static int XmlNewsArticleTypeToInt(string typeString)
    {
        int returnValue = -1;

        if (typeString == ArticleTypeNameMatch)
            returnValue = (int)NewsArticleType.Match;
        else if (typeString == ArticleTypeNameFinances)
            returnValue = (int)NewsArticleType.Finances;
        else if (typeString == ArticleTypeNameStarPlayerTransfer)
            returnValue = (int)NewsArticleType.StarPlayerTransfer;
        else if (typeString == ArticleTypeNameLeagueChampion)
            returnValue = (int)NewsArticleType.LeagueChampion;
        else if (typeString == ArticleTypeNameCupQualification)
            returnValue = (int)NewsArticleType.CupQualification;
        else if (typeString == ArticleTypeNameRelegation)
            returnValue = (int)NewsArticleType.Relegation;
        else
            Debug.DebugPrintMessage($"xml_news_article_type_to_int: unknown type name {typeString}");

        return returnValue;
    }
}

/// <summary>
/// XmlSerializer root type for news files (&lt;news&gt;).
/// </summary>
[XmlRoot(NewsXml.TagNews)]
public sealed class XmlNews
{
    [XmlElement(NewsXml.TagArticle)]
    public List<XmlNewsArticle> Articles { get; set; } = new();

    /// <summary>
    /// Maps this deserialized proxy onto a new array of news article lists
    /// (indexed by article type), replicating the value resolution of the
    /// old C parser callbacks: the ids are assigned from the global
    /// counters in tag order, and the priority/condition defaults are kept.
    /// </summary>
    public List<NewsArticle>[] ToArticles()
    {
        List<NewsArticle>[] articles = new List<NewsArticle>[(int)NewsArticleType.End];
        for (int i = 0; i < articles.Length; i++)
            articles[i] = new List<NewsArticle>();

        foreach (XmlNewsArticle xmlArticle in Articles)
        {
            int type = NewsXml.XmlNewsArticleTypeToInt(xmlArticle.Type ?? string.Empty);

            NewsArticle article = new()
            {
                Condition = string.IsNullOrEmpty(xmlArticle.Condition) ? "0" : xmlArticle.Condition,
                Priority = ParseElementPriority(xmlArticle.Priority),
                Id = Bygfoot.NewsArticleIdNew(),
                Titles = new List<NewsText>(),
                Subtitles = new List<NewsText>()
            };

            foreach (XmlNewsText xmlTitle in xmlArticle.Titles)
                article.Titles.Add(ToNewsText(xmlTitle, Bygfoot.NewsTitleIdNew()));

            foreach (XmlNewsText xmlSubtitle in xmlArticle.Subtitles)
                article.Subtitles.Add(ToNewsText(xmlSubtitle, Bygfoot.NewsSubtitleIdNew()));

            articles[type].Add(article);
        }

        return articles;
    }

    /// <summary>
    /// Parses the text of a &lt;priority&gt; element. An absent or empty
    /// element (no text node, like the C parser which only fires on text)
    /// keeps the default of 1; a present value is parsed, with an
    /// unparsable value falling back to 0.
    /// </summary>
    private static int ParseElementPriority(string? priority)
    {
        if (string.IsNullOrEmpty(priority))
            return 1;

        float floatValue = 0;
        if (!float.TryParse(priority, NumberStyles.Float, CultureInfo.InvariantCulture, out floatValue))
            floatValue = 0;

        return (int)floatValue;
    }

    /// <summary>
    /// Maps an XmlNewsText proxy (a &lt;title&gt; or &lt;subtitle&gt;
    /// element) onto the domain NewsText. The priority attribute only
    /// overrides the default when it parses as an integer, and the
    /// condition attribute defaults to "1" (the C parser semantics).
    /// </summary>
    private static NewsText ToNewsText(XmlNewsText xmlText, int id)
    {
        int priority = 1;
        if (xmlText.Priority != null && int.TryParse(xmlText.Priority, out int priorityValue))
            priority = priorityValue;

        return new NewsText
        {
            Text = xmlText.Text,
            Priority = priority,
            Condition = xmlText.Condition ?? "1",
            Id = id
        };
    }
}

/// <summary>
/// XmlSerializer type for a &lt;news_article&gt; element.
/// </summary>
public sealed class XmlNewsArticle
{
    /// <summary>Text of the type element ("match", "finances", ...).</summary>
    [XmlElement(NewsXml.TagArticleType)]
    public string? Type { get; set; }

    /// <summary>Text of the condition element.</summary>
    [XmlElement(NewsXml.TagArticleCondition)]
    public string? Condition { get; set; }

    /// <summary>Text of the priority element.</summary>
    [XmlElement(NewsXml.TagArticlePriority)]
    public string? Priority { get; set; }

    [XmlElement(NewsXml.TagArticleTitle)]
    public List<XmlNewsText> Titles { get; set; } = new();

    [XmlElement(NewsXml.TagArticleSubtitle)]
    public List<XmlNewsText> Subtitles { get; set; } = new();
}

/// <summary>
/// XmlSerializer type for a &lt;title&gt;/&lt;subtitle&gt; element: the
/// element text is the news text, while the priority and condition
/// attributes control when it gets considered.
/// </summary>
public sealed class XmlNewsText
{
    [XmlText]
    public string Text { get; set; } = string.Empty;

    [XmlAttribute(NewsXml.AttNameTextPriority)]
    public string? Priority { get; set; }

    [XmlAttribute(NewsXml.AttNameTextCondition)]
    public string? Condition { get; set; }
}