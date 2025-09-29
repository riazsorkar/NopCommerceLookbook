using FluentValidation;
using Nop.Plugin.Widgets.Lookbook.Models;
using Nop.Services.Localization;
using Nop.Web.Framework.Validators;

namespace Nop.Plugin.Widgets.Lookbook.Validators;

/// <summary>
/// Represents lookbook picture model validator
/// </summary>
public class LookbookPictureValidator : BaseNopValidator<LookbookPictureModel>
{
    #region Ctor

    public LookbookPictureValidator(ILocalizationService localizationService)
    {
        RuleFor(model => model.PictureId)
            .GreaterThan(0)
            .WithMessageAwait(localizationService.GetResourceAsync("Plugins.Widgets.Lookbook.Picture.Required"));
    }

    #endregion
}

/// <summary>
/// Represents node model validator
/// </summary>
public class NodeModelValidator : BaseNopValidator<NodeModel>
{
    #region Ctor

    public NodeModelValidator(ILocalizationService localizationService)
    {
        RuleFor(model => model.ProductId)
            .GreaterThan(0)
            .WithMessageAwait(localizationService.GetResourceAsync("Plugins.Widgets.Lookbook.Node.Product.Required"));

        RuleFor(model => model.PositionX)
            .InclusiveBetween(0, 100)
            .WithMessage("X Position must be between 0 and 100");

        RuleFor(model => model.PositionY)
            .InclusiveBetween(0, 100)
            .WithMessage("Y Position must be between 0 and 100");
    }

    #endregion
}