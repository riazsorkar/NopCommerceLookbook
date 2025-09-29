using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Widgets.Lookbook.Models
{
    /// <summary>
    /// Represents a lookbook picture model
    /// </summary>
    public record LookbookPictureModel : BaseNopModel
    {
        #region Properties

        [NopResourceDisplayName("Plugins.Widgets.Lookbook.Picture")]
        public int PictureId { get; set; }

        [NopResourceDisplayName("Plugins.Widgets.Lookbook.Title")]
        public string Title { get; set; }

        [NopResourceDisplayName("Plugins.Widgets.Lookbook.AltText")]
        public string AltText { get; set; }

        [NopResourceDisplayName("Plugins.Widgets.Lookbook.DisplayOrder")]
        public int DisplayOrder { get; set; }

        #endregion
    }
}
