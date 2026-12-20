using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IgniteApp.Common
{
    /// <summary>
    /// 控制指令中使用的保留目标名称与分隔符。
    /// </summary>
    public static class ControlTargets
    {
        /// <summary>
        /// 作用于当前作用域内的全部受控控件。
        /// </summary>
        public const string All = "All";

        /// <summary>
        /// 作用于当前作用域内的全部受控控件，但排除本次指令的发起者。
        /// </summary>
        public const string IgnoreMyself = "IgnoreMyself";

        /// <summary>
        /// 多个控件名称之间的分隔符。
        /// </summary>
        public const char Separator = ';';
    }
}
