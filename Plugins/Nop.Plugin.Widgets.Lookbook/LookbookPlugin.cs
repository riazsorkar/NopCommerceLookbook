using System.Text.Json;
using Nop.Core;
using Nop.Core.Domain.Cms;
using Nop.Core.Infrastructure;
using Nop.Plugin.Widgets.Lookbook.Components;
using Nop.Plugin.Widgets.Lookbook.Domain;
using Nop.Services.Cms;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.Widgets.Lookbook;

/// <summary>
/// Represents lookbook widget plugin
/// </summary>
public class LookbookPlugin : BasePlugin, IWidgetPlugin
{
    #region Fields

    protected readonly ILocalizationService _localizationService;
    protected readonly ISettingService _settingService;
    protected readonly IWebHelper _webHelper;
    protected readonly WidgetSettings _widgetSettings;

    #endregion

    #region Ctor

    public LookbookPlugin(ILocalizationService localizationService,
        ISettingService settingService,
        IWebHelper webHelper,
        WidgetSettings widgetSettings)
    {
        _localizationService = localizationService;
        _settingService = settingService;
        _webHelper = webHelper;
        _widgetSettings = widgetSettings;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Gets widget zones where this widget should be rendered
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the widget zones
    /// </returns>
    public Task<IList<string>> GetWidgetZonesAsync()
    {
        return Task.FromResult<IList<string>>(new List<string> { PublicWidgetZones.HomepageTop });
    }

    /// <summary>
    /// Gets a configuration page URL
    /// </summary>
    public override string GetConfigurationPageUrl()
    {
        return _webHelper.GetStoreLocation() + "Admin/WidgetLookbook/Configure";
    }

    /// <summary>
    /// Gets a name of a view component for displaying widget
    /// </summary>
    /// <param name="widgetZone">Name of the widget zone</param>
    /// <returns>View component name</returns>
    public Type GetWidgetViewComponent(string widgetZone)
    {
        return typeof(WidgetLookbookViewComponent);
    }

    /// <summary>
    /// Install plugin
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    public override async Task InstallAsync()
    {
        // Default settings
        var settings = new LookbookSettings
        {
            ShowNavigation = true,
            ShowPagination = true,
            Autoplay = true,
            AutoplayDelay = 5000,
            SlideTransition = "slide",
            Lookbooks = JsonSerializer.Serialize(new List<LookbookItem>())
        };

        await _settingService.SaveSettingAsync(settings);

        if (!_widgetSettings.ActiveWidgetSystemNames.Contains(PluginDescriptor.SystemName))
        {
            _widgetSettings.ActiveWidgetSystemNames.Add(PluginDescriptor.SystemName);
            await _settingService.SaveSettingAsync(_widgetSettings);
        }

        // Add localization resources
        await _localizationService.AddOrUpdateLocaleResourceAsync(new Dictionary<string, string>
        {
            ["Plugins.Widgets.Lookbook.Lookbook"] = "Lookbook",
            ["Plugins.Widgets.Lookbook.LookbookList"] = "Lookbook Images",
            ["Plugins.Widgets.Lookbook.Lookbook.Add"] = "Add Lookbook",
            ["Plugins.Widgets.Lookbook.Settings"] = "Settings",
            ["Plugins.Widgets.Lookbook.Picture"] = "Picture",
            ["Plugins.Widgets.Lookbook.Picture.Hint"] = "Upload lookbook picture.",
            ["Plugins.Widgets.Lookbook.Picture.Required"] = "Picture is required",
            ["Plugins.Widgets.Lookbook.Title"] = "Title",
            ["Plugins.Widgets.Lookbook.Title.Hint"] = "Enter title for the lookbook.",
            ["Plugins.Widgets.Lookbook.AltText"] = "Alt Text",
            ["Plugins.Widgets.Lookbook.AltText.Hint"] = "Enter alternate text for the image.",
            ["Plugins.Widgets.Lookbook.DisplayOrder"] = "Display Order",
            ["Plugins.Widgets.Lookbook.DisplayOrder.Hint"] = "Enter display order for the lookbook.",
            ["Plugins.Widgets.Lookbook.Autoplay"] = "Autoplay",
            ["Plugins.Widgets.Lookbook.Autoplay.Hint"] = "Check to enable autoplay.",
            ["Plugins.Widgets.Lookbook.AutoplayDelay"] = "Autoplay Delay (ms)",
            ["Plugins.Widgets.Lookbook.AutoplayDelay.Hint"] = "Delay between transitions in milliseconds.",
            ["Plugins.Widgets.Lookbook.ShowNavigation"] = "Show Navigation",
            ["Plugins.Widgets.Lookbook.ShowNavigation.Hint"] = "Check to show navigation arrows.",
            ["Plugins.Widgets.Lookbook.ShowPagination"] = "Show Pagination",
            ["Plugins.Widgets.Lookbook.ShowPagination.Hint"] = "Check to show pagination dots.",
            ["Plugins.Widgets.Lookbook.SlideTransition"] = "Slide Transition",
            ["Plugins.Widgets.Lookbook.SlideTransition.Hint"] = "Select slide transition effect.",
            ["Plugins.Widgets.Lookbook.ManageNodes"] = "Manage Nodes",
            ["Plugins.Widgets.Lookbook.Nodes"] = "Product Nodes",
            ["Plugins.Widgets.Lookbook.Node.Add"] = "Add Node",
            ["Plugins.Widgets.Lookbook.Node.Product"] = "Product",
            ["Plugins.Widgets.Lookbook.Node.Product.Hint"] = "Select a product for this node.",
            ["Plugins.Widgets.Lookbook.Node.Product.Required"] = "Product is required",
            ["Plugins.Widgets.Lookbook.Node.PositionX"] = "X Position (%)",
            ["Plugins.Widgets.Lookbook.Node.PositionX.Hint"] = "Horizontal position as percentage (0-100).",
            ["Plugins.Widgets.Lookbook.Node.PositionY"] = "Y Position (%)",
            ["Plugins.Widgets.Lookbook.Node.PositionY.Hint"] = "Vertical position as percentage (0-100).",
            ["Plugins.Widgets.Lookbook.Node.CustomText"] = "Custom Text",
            ["Plugins.Widgets.Lookbook.Node.CustomText.Hint"] = "Optional custom text to display instead of product name.",
        });

        await base.InstallAsync();
    }

    /// <summary>
    /// Uninstall plugin
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    public override async Task UninstallAsync()
    {
        // Delete settings
        await _settingService.DeleteSettingAsync<LookbookSettings>();

        if (_widgetSettings.ActiveWidgetSystemNames.Contains(PluginDescriptor.SystemName))
        {
            _widgetSettings.ActiveWidgetSystemNames.Remove(PluginDescriptor.SystemName);
            await _settingService.SaveSettingAsync(_widgetSettings);
        }

        // Delete locales
        await _localizationService.DeleteLocaleResourcesAsync("Plugins.Widgets.Lookbook");

        await base.UninstallAsync();
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets a value indicating whether to hide this plugin on the widget list page in the admin area
    /// </summary>
    public bool HideInWidgetList => false;

    #endregion
}