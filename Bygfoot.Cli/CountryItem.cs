namespace Bygfoot.Cli;

/// <summary>
/// A country entry of the startup window's country drop down. The GTK3
/// combo box displayed the countries in a tree store of icon and name
/// rows; the GtkDropDown replacement displays the same entries as a flat
/// list of these items.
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

    /// <summary>The country's flag file (C: "flag_%s.png").</summary>
    public string FlagFile => "flag_" + Name + ".png";

    /// <summary>
    /// Create a country entry. GObject instances are created through
    /// NewWithProperties, so this factory supplies the entry values.
    /// </summary>
    public static CountryItem New(string name, string countryFile)
    {
        CountryItem item = CountryItem.NewWithProperties([]);
        item.Name = name;
        item.CountryFile = countryFile;
        return item;
    }
}
