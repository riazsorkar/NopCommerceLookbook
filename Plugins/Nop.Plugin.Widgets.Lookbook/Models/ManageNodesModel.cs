using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.Widgets.Lookbook.Models
{

    /// <summary>
    /// Represents a manage nodes model
    /// </summary>
    public record ManageNodesModel : BaseNopModel
    {
        #region Properties

        public int PictureId { get; set; }
        public string PictureUrl { get; set; }
        public string Title { get; set; }
        public List<NodeModel> Nodes { get; set; } = new();
        public NodeModel AddNodeModel { get; set; } = new();

        #endregion
    }
}
