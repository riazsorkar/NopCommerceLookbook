using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.Widgets.Lookbook.Models
{
    /// <summary>
    /// Represents a public node model
    /// </summary>
    public record PublicNodeModel : BaseNopModel
    {
        #region Properties

        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductPrice { get; set; }
        public string ProductPictureUrl { get; set; }
        public string ProductUrl { get; set; }
        public decimal PositionX { get; set; }
        public decimal PositionY { get; set; }
        public string CustomText { get; set; }

        #endregion
    }
}
