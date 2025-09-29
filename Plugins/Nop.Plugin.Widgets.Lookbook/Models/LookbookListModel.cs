using Nop.Web.Framework.Models;

namespace Nop.Plugin.Widgets.Lookbook.Models
{
    /// <summary>
    /// Represents a lookbook list model
    /// </summary>
    public record LookbookListModel : BasePagedListModel<PublicLookbookModel>
    {
    }
}
