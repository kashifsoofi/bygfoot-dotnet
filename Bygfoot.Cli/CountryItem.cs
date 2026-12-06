namespace Bygfoot.Cli;

/// <summary>
/// A country entry of the startup window's country dropdown. The GTK3
/// combo box displayed the countries in a tree store of continent rows
/// with country rows beneath them; the GtkDropDown replacement shows the
/// same hierarchy with the continent as a heading row and the countries
/// beneath it.
/// </summary>
[GObject.Subclass<GObject.Object>]
public partial class CountryItem
{
    /// <summary>The name displayed for the entry (C: the country part of
    /// the file path, e.g. 'brazil').</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The country file path (e.g.
    /// 'south_america/brazil/country_brazil.xml', relative to a definitions
    /// root). It is what the selected entry resolves back to.</summary>
    public string CountryFile { get; set; } = string.Empty;

    /// <summary>The continent this country belongs to.</summary>
    public string Continent { get; set; } = string.Empty;

    /// <summary>The country's flag file (C: "flag_%s.png").</summary>
    public string FlagFile => "flag_" + Name + ".png";

    /// <summary>
    /// Create a country entry. GObject instances are created through
    /// NewWithProperties, so this factory supplies the entry values.
    /// </summary>
    public static CountryItem New(string name, string countryFile, string continent)
    {
        CountryItem item = CountryItem.NewWithProperties([]);
        item.Name = name;
        item.CountryFile = countryFile;
        item.Continent = continent;
        return item;
    }
}

/// <summary>
/// A continent entry of the startup window's country dropdown. It is
/// shown as a heading row above the countries of that continent.
/// </summary>
[GObject.Subclass<GObject.Object>]
public partial class ContinentItem
{
    /// <summary>The name displayed for the entry (e.g. 'europe').</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Create a continent entry. GObject instances are created through
    /// NewWithProperties, so this factory supplies the entry values.
    /// </summary>
    public static ContinentItem New(string name)
    {
        ContinentItem item = ContinentItem.NewWithProperties([]);
        item.Name = name;
        return item;
    }
}
