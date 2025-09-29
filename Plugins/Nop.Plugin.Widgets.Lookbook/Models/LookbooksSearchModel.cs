using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.Widgets.Lookbook.Models
{
    /// <summary>
    /// Represents a lookbooks search model
    /// </summary>
    public record LookbooksSearchModel : BaseSearchModel
    {
        #region Ctor

        public LookbooksSearchModel()
        {
            SetGridPageSize();
        }

        #endregion
    }
}
