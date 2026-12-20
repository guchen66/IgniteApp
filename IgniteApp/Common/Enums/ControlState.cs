using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IgniteApp.Common.Enums
{
    /// <summary>
    /// 控件目标状态。
    /// </summary>
    public enum ControlState
    {
        /// <summary>
        /// 强制可用。
        /// </summary>
        Enabled = 0,

        /// <summary>
        /// 强制禁用（按钮呈灰色，不可交互）。
        /// </summary>
        Disabled = 1,

        /// <summary>
        /// 还原到被本框架覆盖之前的原始可用性。
        /// </summary>
        Restore = 2
    }
}
