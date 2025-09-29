using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Nop.Core;
using Nop.Plugin.Widgets.Lookbook.Domain;
using Nop.Plugin.Widgets.Lookbook.Models;
using Nop.Services.Catalog;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Media;
using Nop.Services.Messages;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Models.Extensions;
using Nop.Web.Framework.Mvc;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Widgets.Lookbook.Controllers;

[AuthorizeAdmin]
[Area(AreaNames.ADMIN)]
[AutoValidateAntiforgeryToken]
public class WidgetLookbookController : BasePluginController
{
    #region Fields

    protected readonly ILocalizationService _localizationService;
    protected readonly INotificationService _notificationService;
    protected readonly IPictureService _pictureService;
    protected readonly IProductService _productService;
    protected readonly ISettingService _settingService;
    protected readonly IStoreContext _storeContext;

    #endregion

    #region Ctor

    public WidgetLookbookController(ILocalizationService localizationService,
        INotificationService notificationService,
        IPictureService pictureService,
        IProductService productService,
        ISettingService settingService,
        IStoreContext storeContext)
    {
        _localizationService = localizationService;
        _notificationService = notificationService;
        _pictureService = pictureService;
        _productService = productService;
        _settingService = settingService;
        _storeContext = storeContext;
    }

    #endregion

    #region Utilities

    protected virtual async Task<List<LookbookItem>> GetLookbooksForStoreAsync(int storeId)
    {
        var key = $"{nameof(LookbookSettings)}.{nameof(LookbookSettings.Lookbooks)}";
        var lookbooksSetting = await _settingService.GetSettingByKeyAsync(key, string.Empty, storeId: storeId, loadSharedValueIfNotFound: false);

        if (string.IsNullOrEmpty(lookbooksSetting))
            return new List<LookbookItem>();

        return JsonConvert.DeserializeObject<List<LookbookItem>>(lookbooksSetting);
    }

    #endregion

    #region Methods

    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    public async Task<IActionResult> Configure()
    {
        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        var lookbookSettings = await _settingService.LoadSettingAsync<LookbookSettings>(storeScope);

        var model = new ConfigurationModel
        {
            ShowNavigation = lookbookSettings.ShowNavigation,
            ShowPagination = lookbookSettings.ShowPagination,
            Autoplay = lookbookSettings.Autoplay,
            AutoplayDelay = lookbookSettings.AutoplayDelay,
            SlideTransition = lookbookSettings.SlideTransition,
            ActiveStoreScopeConfiguration = storeScope
        };

        // Add transition options
        model.AvailableTransitions.Add(new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Text = "Slide", Value = "slide" });
        model.AvailableTransitions.Add(new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Text = "Fade", Value = "fade" });

        if (storeScope > 0)
        {
            model.ShowNavigation_OverrideForStore = await _settingService.SettingExistsAsync(lookbookSettings, x => x.ShowNavigation, storeScope);
            model.ShowPagination_OverrideForStore = await _settingService.SettingExistsAsync(lookbookSettings, x => x.ShowPagination, storeScope);
            model.Autoplay_OverrideForStore = await _settingService.SettingExistsAsync(lookbookSettings, x => x.Autoplay, storeScope);
            model.AutoplayDelay_OverrideForStore = await _settingService.SettingExistsAsync(lookbookSettings, x => x.AutoplayDelay, storeScope);
            model.SlideTransition_OverrideForStore = await _settingService.SettingExistsAsync(lookbookSettings, x => x.SlideTransition, storeScope);
        }

        return View("~/Plugins/Widgets.Lookbook/Views/Configure.cshtml", model);
    }

    [HttpPost]
    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    public async Task<IActionResult> Configure(ConfigurationModel model)
    {
        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        var lookbookSettings = await _settingService.LoadSettingAsync<LookbookSettings>(storeScope);

        lookbookSettings.ShowNavigation = model.ShowNavigation;
        lookbookSettings.ShowPagination = model.ShowPagination;
        lookbookSettings.Autoplay = model.Autoplay;
        lookbookSettings.AutoplayDelay = model.AutoplayDelay;
        lookbookSettings.SlideTransition = model.SlideTransition;

        await _settingService.SaveSettingOverridablePerStoreAsync(lookbookSettings, x => x.ShowNavigation, model.ShowNavigation_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(lookbookSettings, x => x.ShowPagination, model.ShowPagination_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(lookbookSettings, x => x.Autoplay, model.Autoplay_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(lookbookSettings, x => x.AutoplayDelay, model.AutoplayDelay_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(lookbookSettings, x => x.SlideTransition, model.SlideTransition_OverrideForStore, storeScope, false);

        await _settingService.ClearCacheAsync();

        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));

        return await Configure();
    }

    [IgnoreAntiforgeryToken]
    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    [HttpPost, ActionName("Configure")]
    [FormValueRequired("add-lookbook")]
    public virtual async Task<IActionResult> LookbookAdd(LookbookPictureModel model)
    {
        if (!ModelState.IsValid)
            return await Configure();

        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        var lookbookSettings = await _settingService.LoadSettingAsync<LookbookSettings>(storeScope);

        var lookbooks = await GetLookbooksForStoreAsync(storeScope);

        lookbooks.Add(new LookbookItem
        {
            PictureId = model.PictureId,
            Title = model.Title,
            AltText = model.AltText,
            DisplayOrder = model.DisplayOrder,
            Nodes = new List<ProductNode>()
        });

        lookbookSettings.Lookbooks = JsonConvert.SerializeObject(lookbooks);
        await _settingService.SaveSettingOverridablePerStoreAsync(lookbookSettings, x => x.Lookbooks, true, storeScope);

        return RedirectToAction(nameof(Configure));
    }

    [HttpPost]
    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    public async Task<IActionResult> LookbookList(LookbooksSearchModel lookbooksSearchModel)
    {
        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        var lookbooks = await GetLookbooksForStoreAsync(storeScope);

        if (lookbooks is null)
            return Json(new LookbookListModel());

        var model = await new LookbookListModel().PrepareToGridAsync(lookbooksSearchModel, lookbooks.ToPagedList(lookbooksSearchModel), () =>
        {
            return lookbooks
                .Where(l => l.PictureId != 0)
                .OrderBy(l => l.DisplayOrder)
                .SelectAwait(async item =>
                {
                    var picture = (await _pictureService.GetPictureByIdAsync(item.PictureId))
                        ?? throw new Exception("Picture cannot be loaded");

                    return new PublicLookbookModel
                    {
                        PictureId = item.PictureId,
                        PictureUrl = (await _pictureService.GetPictureUrlAsync(picture, 200)).Url,
                        Title = item.Title,
                        AltText = item.AltText,
                        DisplayOrder = item.DisplayOrder,
                        NodeCount = item.Nodes?.Count ?? 0
                    };
                });
        });

        return Json(model);
    }

    [HttpPost]
    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    public virtual async Task<IActionResult> LookbookDelete(int pictureId)
    {
        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        var lookbooks = await GetLookbooksForStoreAsync(storeScope);

        if (!lookbooks?.Any() == true)
            return Json(lookbooks);

        if (lookbooks.RemoveAll(l => l.PictureId == pictureId) == 0)
            return new NullJsonResult();

        var pic = await _pictureService.GetPictureByIdAsync(pictureId);
        if (pic is null)
            return new NullJsonResult();

        await _pictureService.DeletePictureAsync(pic);

        var lookbookSettings = await _settingService.LoadSettingAsync<LookbookSettings>(storeScope);

        if (!lookbooks?.Any() == true)
        {
            await _settingService.DeleteSettingAsync(lookbookSettings, setting => setting.Lookbooks, storeScope);
        }
        else
        {
            lookbookSettings.Lookbooks = JsonConvert.SerializeObject(lookbooks);
            await _settingService.SaveSettingOverridablePerStoreAsync(lookbookSettings, x => x.Lookbooks, true, storeScope);
        }

        return new NullJsonResult();
    }

    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    public async Task<IActionResult> ManageNodes(int pictureId)
    {
        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        var lookbooks = await GetLookbooksForStoreAsync(storeScope);

        var lookbook = lookbooks.FirstOrDefault(l => l.PictureId == pictureId);
        if (lookbook == null)
            return RedirectToAction(nameof(Configure));

        var picture = await _pictureService.GetPictureByIdAsync(pictureId);
        var model = new ManageNodesModel
        {
            PictureId = pictureId,
            PictureUrl = picture != null ? (await _pictureService.GetPictureUrlAsync(picture)).Url : "",
            Title = lookbook.Title,
            Nodes = new List<NodeModel>()
        };

        foreach (var node in lookbook.Nodes ?? new List<ProductNode>())
        {
            var product = await _productService.GetProductByIdAsync(node.ProductId);
            if (product != null)
            {
                model.Nodes.Add(new NodeModel
                {
                    ProductId = node.ProductId,
                    ProductName = product.Name,
                    PositionX = node.PositionX,
                    PositionY = node.PositionY,
                    CustomText = node.CustomText
                });
            }
        }

        return View("~/Plugins/Widgets.Lookbook/Views/_Configure.ManageNodes.cshtml", model);
    }

    [HttpPost]
    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    public virtual async Task<IActionResult> NodeAdd(NodeModel model)
    {
        if (!ModelState.IsValid)
            return Json(new { success = false, message = "Invalid data provided" });

        // Verify product exists
        var product = await _productService.GetProductByIdAsync(model.ProductId);
        if (product == null || product.Deleted || !product.Published)
            return Json(new { success = false, message = "Product not found or not available" });

        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        var lookbooks = await GetLookbooksForStoreAsync(storeScope);

        var lookbook = lookbooks.FirstOrDefault(l => l.PictureId == model.PictureId);
        if (lookbook == null)
            return Json(new { success = false, message = "Lookbook not found" });

        // Check if node already exists for this product
        lookbook.Nodes ??= new List<ProductNode>();
        if (lookbook.Nodes.Any(n => n.ProductId == model.ProductId))
            return Json(new { success = false, message = "A node for this product already exists" });

        lookbook.Nodes.Add(new ProductNode
        {
            ProductId = model.ProductId,
            PositionX = model.PositionX,
            PositionY = model.PositionY,
            CustomText = model.CustomText
        });

        var lookbookSettings = await _settingService.LoadSettingAsync<LookbookSettings>(storeScope);
        lookbookSettings.Lookbooks = JsonConvert.SerializeObject(lookbooks);
        await _settingService.SaveSettingOverridablePerStoreAsync(lookbookSettings, x => x.Lookbooks, true, storeScope);

        return Json(new { success = true, message = "Node added successfully" });
    }

    [HttpGet]
    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    public async Task<IActionResult> SearchProducts(string term)
    {
        if (string.IsNullOrWhiteSpace(term) || term.Length < 2)
            return Json(new List<object>());

        var products = await _productService.SearchProductsAsync(
            keywords: term,
            pageSize: 15,
            showHidden: false);

        var results = products.Select(p => new
        {
            id = p.Id,
            name = p.Name,
            sku = p.Sku,
            price = p.Price.ToString("C")
        }).ToList();

        return Json(results);
    }

    [HttpPost]
    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    public virtual async Task<IActionResult> NodeEdit(NodeModel model)
    {
        if (!ModelState.IsValid)
            return Json(new { success = false, message = "Invalid data provided" });

        // Verify product exists
        var product = await _productService.GetProductByIdAsync(model.ProductId);
        if (product == null || product.Deleted || !product.Published)
            return Json(new { success = false, message = "Product not found or not available" });

        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        var lookbooks = await GetLookbooksForStoreAsync(storeScope);

        var lookbook = lookbooks.FirstOrDefault(l => l.PictureId == model.PictureId);
        if (lookbook == null)
            return Json(new { success = false, message = "Lookbook not found" });

        lookbook.Nodes ??= new List<ProductNode>();

        // Find the existing node
        var existingNode = lookbook.Nodes.FirstOrDefault(n => n.ProductId == model.ProductId);
        if (existingNode == null)
            return Json(new { success = false, message = "Node not found" });

        // Update the node
        existingNode.PositionX = model.PositionX;
        existingNode.PositionY = model.PositionY;
        existingNode.CustomText = model.CustomText;

        var lookbookSettings = await _settingService.LoadSettingAsync<LookbookSettings>(storeScope);
        lookbookSettings.Lookbooks = JsonConvert.SerializeObject(lookbooks);
        await _settingService.SaveSettingOverridablePerStoreAsync(lookbookSettings, x => x.Lookbooks, true, storeScope);

        return Json(new { success = true, message = "Node updated successfully" });
    }

    [HttpPost]
    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    public virtual async Task<IActionResult> NodeDelete(int pictureId, int productId)
    {
        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        var lookbooks = await GetLookbooksForStoreAsync(storeScope);

        var lookbook = lookbooks.FirstOrDefault(l => l.PictureId == pictureId);
        if (lookbook == null)
            return Json(new { success = false });

        lookbook.Nodes?.RemoveAll(n => n.ProductId == productId);

        var lookbookSettings = await _settingService.LoadSettingAsync<LookbookSettings>(storeScope);
        lookbookSettings.Lookbooks = JsonConvert.SerializeObject(lookbooks);
        await _settingService.SaveSettingOverridablePerStoreAsync(lookbookSettings, x => x.Lookbooks, true, storeScope);

        return Json(new { success = true });
    }

    #endregion
}