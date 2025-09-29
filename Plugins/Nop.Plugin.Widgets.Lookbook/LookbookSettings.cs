using Nop.Core.Configuration;

namespace Nop.Plugin.Widgets.Lookbook;

/// <summary>
/// Represents plugin settings
/// </summary>
public class LookbookSettings : ISettings
{
    #region Properties

    public bool ShowNavigation { get; set; }
    public bool ShowPagination { get; set; }
    public bool Autoplay { get; set; }
    public int AutoplayDelay { get; set; }
    public string SlideTransition { get; set; }
    public string Lookbooks { get; set; }

    #endregion
}