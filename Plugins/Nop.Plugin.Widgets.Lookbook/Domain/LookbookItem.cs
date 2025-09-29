namespace Nop.Plugin.Widgets.Lookbook.Domain;

/// <summary>
/// Represents a lookbook item
/// </summary>
public class LookbookItem
{
    #region Properties

    /// <summary>
    /// Picture identifier
    /// </summary>
    public int PictureId { get; set; }

    /// <summary>
    /// Title of the lookbook
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// Alt text for the image
    /// </summary>
    public string AltText { get; set; }

    /// <summary>
    /// Display order
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Product nodes (hotspots) on this image
    /// </summary>
    public List<ProductNode> Nodes { get; set; } = new();

    #endregion
}

