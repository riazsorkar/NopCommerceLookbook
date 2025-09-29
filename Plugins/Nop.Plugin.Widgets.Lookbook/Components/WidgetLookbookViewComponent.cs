using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Nop.Core;
using Nop.Core.Caching;
using Nop.Plugin.Widgets.Lookbook.Domain;
using Nop.Plugin.Widgets.Lookbook.Infrastructure.Cache;
using Nop.Plugin.Widgets.Lookbook.Models;
using Nop.Services.Catalog;
using Nop.Services.Configuration;
using Nop.Services.Media;
using Nop.Services.Seo;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.Widgets.Lookbook.Components;

public class WidgetLookbookViewComponent : NopViewComponent
{
    #region Fields

    protected readonly IPictureService _pictureService;
    protected readonly IProductService _productService;
    protected readonly IStaticCacheManager _staticCacheManager;
    protected readonly ISettingService _settingService;
    protected readonly IStoreContext _storeContext;
    protected readonly IWebHelper _webHelper;
    private readonly IUrlRecordService _urlRecordService;

    #endregion

    #region Ctor

    public WidgetLookbookViewComponent(IPictureService pictureService,
        IProductService productService,
        IStaticCacheManager staticCacheManager,
        ISettingService settingService,
        IStoreContext storeContext,
        IWebHelper webHelper, 
        IUrlRecordService urlRecordService)
    {
        _pictureService = pictureService;
        _productService = productService;
        _staticCacheManager = staticCacheManager;
        _settingService = settingService;
        _storeContext = storeContext;
        _webHelper = webHelper;
        _urlRecordService = urlRecordService;
    }

    #endregion

    #region Utilities

    /// <returns>A task that represents the asynchronous operation</returns>
    private async Task<string> GetPictureUrlAsync(int pictureId)
    {
        if (pictureId == 0)
            return string.Empty;

        var cacheKey = _staticCacheManager.PrepareKeyForDefaultCache(ModelCacheEventConsumer.PictureUrlModelKey,
            pictureId, _webHelper.IsCurrentConnectionSecured());

        return await _staticCacheManager.GetAsync(cacheKey, async () =>
        {
            var url = await _pictureService.GetPictureUrlAsync(pictureId, showDefaultPicture: false) ?? "";
            return url;
        });
    }

    #endregion

    #region Methods

    /// <returns>A task that represents the asynchronous operation</returns>
    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object additionalData)
    {
        var store = await _storeContext.GetCurrentStoreAsync();
        var lookbookSettings = await _settingService.LoadSettingAsync<LookbookSettings>(store.Id);

        if (string.IsNullOrEmpty(lookbookSettings.Lookbooks))
            return Content("");

        var model = new PublicInfoModel
        {
            ShowNavigation = lookbookSettings.ShowNavigation,
            ShowPagination = lookbookSettings.ShowPagination,
            Autoplay = lookbookSettings.Autoplay,
            AutoplayDelay = lookbookSettings.AutoplayDelay,
            SlideTransition = lookbookSettings.SlideTransition
        };

        var lookbooks = JsonConvert.DeserializeObject<List<LookbookItem>>(lookbookSettings.Lookbooks);
        if (lookbooks?.Any() != true)
            return Content("");

        // Sort by display order
        lookbooks = lookbooks.OrderBy(x => x.DisplayOrder).ToList();

        foreach (var lookbook in lookbooks)
        {
            var picUrl = await GetPictureUrlAsync(lookbook.PictureId);
            if (string.IsNullOrEmpty(picUrl))
                continue;

            var lookbookModel = new PublicLookbookModel
            {
                PictureUrl = picUrl,
                Title = lookbook.Title,
                AltText = lookbook.AltText
            };

            // Process product nodes
            foreach (var node in lookbook.Nodes ?? new List<ProductNode>())
            {
                var product = await _productService.GetProductByIdAsync(node.ProductId);
                if (product == null || product.Deleted || !product.Published)
                    continue;

                var productPicture = (await _productService.GetProductPicturesByProductIdAsync(product.Id)).FirstOrDefault();
                var productPictureUrl = productPicture != null
                    ? await _pictureService.GetPictureUrlAsync(productPicture.PictureId, 200)
                    : await _pictureService.GetDefaultPictureUrlAsync(200);

                var seName = await _urlRecordService.GetSeNameAsync(product);
                var productUrl = _webHelper.GetStoreLocation() + seName;

                lookbookModel.Nodes.Add(new PublicNodeModel
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    ProductPrice = product.Price.ToString("C"),
                    ProductPictureUrl = productPictureUrl,
                    ProductUrl = productUrl,
                    PositionX = node.PositionX,
                    PositionY = node.PositionY,
                    CustomText = node.CustomText
                });
            }

            if (!string.IsNullOrEmpty(picUrl))
                model.Lookbooks.Add(lookbookModel);
        }

        if (!model.Lookbooks.Any())
            return Content("");

        return View("~/Plugins/Widgets.Lookbook/Views/PublicInfo.cshtml", model);
    }

    #endregion
}