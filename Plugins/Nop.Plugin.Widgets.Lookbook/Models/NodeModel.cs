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
    /// Represents a node model
    /// </summary>
    public record NodeModel : BaseNopModel
    {
        #region Properties

        public int PictureId { get; set; }

        [NopResourceDisplayName("Plugins.Widgets.Lookbook.Node.Product")]
        public int ProductId { get; set; }
        public string ProductName { get; set; }

        [NopResourceDisplayName("Plugins.Widgets.Lookbook.Node.PositionX")]
        public decimal PositionX { get; set; }

        [NopResourceDisplayName("Plugins.Widgets.Lookbook.Node.PositionY")]
        public decimal PositionY { get; set; }

        [NopResourceDisplayName("Plugins.Widgets.Lookbook.Node.CustomText")]
        public string CustomText { get; set; }

        #endregion
    }
}
