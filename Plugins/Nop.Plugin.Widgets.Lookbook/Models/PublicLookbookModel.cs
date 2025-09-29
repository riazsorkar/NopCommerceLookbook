using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.Widgets.Lookbook.Models
{

    /// <summary>
    /// Represents a public lookbook model
    /// </summary>
    public record PublicLookbookModel : BaseNopModel
    {
        #region Properties

        public int PictureId { get; set; }
        public string PictureUrl { get; set; }
        public string Title { get; set; }
        public string AltText { get; set; }
        public int DisplayOrder { get; set; }
        public int NodeCount { get; set; }
        public List<PublicNodeModel> Nodes { get; set; } = new();

        #endregion
    }

}
