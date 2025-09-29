using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.Widgets.Lookbook.Models
{
    /// <summary>
    /// Represents a public info model for frontend display
    /// </summary>
    public record PublicInfoModel : BaseNopModel
    {
        #region Properties

        public bool ShowNavigation { get; set; }
        public bool ShowPagination { get; set; }
        public bool Autoplay { get; set; }
        public int AutoplayDelay { get; set; }
        public string SlideTransition { get; set; }
        public List<PublicLookbookModel> Lookbooks { get; set; } = new();

        #endregion
    }
}
