namespace Bygfoot.Cli.Tests.Integration;

using AwesomeAssertions;
using TUnit.Core;

/// <summary>
/// Golden field test: loads the shipped news_en.xml through
/// NewsXml.XmlNewsRead and asserts the article counts per type, the
/// per-article title/subtitle counts and the condition/priority/attribute
/// semantics, mirroring the C parser semantics (xml_news_read).
/// </summary>
[NotInParallel]
public class NewsXmlFieldTests
{
    private static string EnglishNewsFile =>
        Path.Combine(AppContext.BaseDirectory, "support_files", "news", "news_en.xml");

    /// <summary>
    /// news_en.xml defines 13 articles, all of the "match" type; the
    /// other type buckets must stay empty.
    /// </summary>
    [Test]
    public void XmlNewsRead_LoadsEnglishNewsFile()
    {
        // Arrange
        // (the loader clears all type buckets before reading, so a single
        // load is enough)

        // Act
        NewsXml.XmlNewsRead(EnglishNewsFile);

        // Assert
        Variables.News[(int)NewsArticleType.Match].Should().HaveCount(13);
        Variables.News[(int)NewsArticleType.Finances].Should().BeEmpty();
        Variables.News[(int)NewsArticleType.StarPlayerTransfer].Should().BeEmpty();
        Variables.News[(int)NewsArticleType.LeagueChampion].Should().BeEmpty();
        Variables.News[(int)NewsArticleType.CupQualification].Should().BeEmpty();
        Variables.News[(int)NewsArticleType.Relegation].Should().BeEmpty();
    }

    /// <summary>
    /// The first article has no &lt;priority&gt; tag (default 1), 13
    /// titles and 13 subtitles; the title/subtitle attributes (priority,
    /// condition) are taken verbatim, and missing attributes fall back to
    /// the defaults (priority 1, condition "1").
    /// </summary>
    [Test]
    public void XmlNewsRead_LoadsFirstArticleFields()
    {
        // Arrange
        NewsXml.XmlNewsRead(EnglishNewsFile);

        // Act
        NewsArticle article = Variables.News[(int)NewsArticleType.Match][0];

        // Assert
        article.Condition.Should().Be("_TLAYERDIFF_ = 0 and _GD_ G 3 and (_CUPKO_ = 0 or _CUPHOMEAWAY_ = 0 or _CUPFIRSTLEG_ = 1)");
        article.Priority.Should().Be(1);
        article.Titles.Should().HaveCount(13);
        article.Subtitles.Should().HaveCount(13);

        NewsText title0 = article.Titles[0];
        title0.Text.Should().Be("_TW_ [beat|overcome|defeat] _TL_ in extra time");
        title0.Priority.Should().Be(20);
        title0.Condition.Should().Be("_CUPET_ = 1");

        NewsText title4 = article.Titles[4];
        title4.Text.Should().Be("_TL_ don't stand a chance at _TW_");
        title4.Priority.Should().Be(1);
        title4.Condition.Should().Be("_TWN_ = 0");

        NewsText title5 = article.Titles[5];
        title5.Text.Should().Be("_TL_ trashed by _TW_");
        title5.Priority.Should().Be(1);
        title5.Condition.Should().Be("1");

        NewsText subtitle0 = article.Subtitles[0];
        subtitle0.Text.Should().Be("_TW_ destroy _TL_ with their machine-like goal production.");
        subtitle0.Priority.Should().Be(1);
        subtitle0.Condition.Should().Be("1");

        NewsText subtitle1 = article.Subtitles[1];
        subtitle1.Text.Should().Be("_TW_ dispatch _TL_ _RE_ at home.");
        subtitle1.Priority.Should().Be(1);
        subtitle1.Condition.Should().Be("_TWN_ = 0 and _CUPNEUTRAL = 0");
    }

    /// <summary>
    /// An explicit &lt;priority&gt; tag overrides the default: article 2
    /// has priority 5, article 7 has 25, while articles without the tag
    /// keep the default 1.
    /// </summary>
    [Test]
    public void XmlNewsRead_LoadsArticlePriorityTag()
    {
        // Arrange
        NewsXml.XmlNewsRead(EnglishNewsFile);

        // Act
        List<NewsArticle> articles = Variables.News[(int)NewsArticleType.Match];

        // Assert
        articles[2].Priority.Should().Be(5);
        articles[2].Condition.Should().Be("_TLAYERDIFF_ = 0 and _GOALS0_ != _GOALS1_ and (_CUPKO_ = 0 or _CUPHOMEAWAY_ = 0 or _CUPFIRSTLEG_ = 1)");
        articles[7].Priority.Should().Be(25);
        articles[7].Condition.Should().Be("_CUP_ = 1 and _CUPKO_ = 1 and _CUPPROMREL_ = 0 and _CUPAUX_ = 0 and _CUPSTAGE_ = 1 and _GDAGG_ != 0");
        articles[0].Priority.Should().Be(1);
        articles[1].Priority.Should().Be(1);
    }

    /// <summary>
    /// The ids are assigned sequentially from the global counters: the
    /// article, title and subtitle ids each form the contiguous range
    /// starting at the counter value at load time.
    /// </summary>
    [Test]
    public void XmlNewsRead_AssignsSequentialIds()
    {
        // Arrange
        int articleIdBefore = Variables.Counters[(int)Counters.CountNewsArticleId];
        int titleIdBefore = Variables.Counters[(int)Counters.CountNewsTitleId];
        int subtitleIdBefore = Variables.Counters[(int)Counters.CountNewsSubtitleId];

        // Act
        NewsXml.XmlNewsRead(EnglishNewsFile);

        // Assert
        List<NewsArticle> articles = Variables.News[(int)NewsArticleType.Match];
        articles.Select(a => a.Id).Should().Equal(Enumerable.Range(articleIdBefore, articles.Count));
        articles.SelectMany(a => a.Titles).Select(t => t.Id).Should().Equal(
            Enumerable.Range(titleIdBefore, articles.Sum(a => a.Titles.Count)));
        articles.SelectMany(a => a.Subtitles).Select(s => s.Id).Should().Equal(
            Enumerable.Range(subtitleIdBefore, articles.Sum(a => a.Subtitles.Count)));
    }

    /// <summary>
    /// Loading the file twice must not duplicate the articles: the loader
    /// clears all type buckets before reading (C: free_news before read).
    /// </summary>
    [Test]
    public void XmlNewsRead_LoadedTwice_ReplacesArticles()
    {
        // Arrange
        NewsXml.XmlNewsRead(EnglishNewsFile);

        // Act
        NewsXml.XmlNewsRead(EnglishNewsFile);

        // Assert
        Variables.News[(int)NewsArticleType.Match].Should().HaveCount(13);
    }
}