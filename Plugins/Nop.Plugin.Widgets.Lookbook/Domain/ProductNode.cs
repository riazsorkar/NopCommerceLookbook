using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Widgets.Lookbook.Domain
{
    /// <summary>
    /// Represents a product node (hotspot) on a lookbook image
    /// </summary>
    public class ProductNode
    {
        #region Properties

        /// <summary>
        /// Product identifier
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// X position as percentage (0-100)
        /// </summary>
        public decimal PositionX { get; set; }

        /// <summary>
        /// Y position as percentage (0-100)
        /// </summary>
        public decimal PositionY { get; set; }

        /// <summary>
        /// Custom text to display (optional)
        /// </summary>
        public string CustomText { get; set; }

        #endregion
    }
}
