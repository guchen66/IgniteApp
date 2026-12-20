using IgniteApp.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IgniteApp.Common
{
    /// <summary>
    /// 控件状态切换消息，由 <see cref="IControlManager"/> 广播给各订阅控件。
    /// </summary>
    public sealed class ControlSwitchMessage
    {
        /// <summary>
        /// 初始化 <see cref="ControlSwitchMessage"/> 的新实例。
        /// </summary>
        /// <param name="scope">作用域标识，为 null 时表示全局作用域。</param>
        /// <param name="state">目标状态。</param>
        /// <param name="all">是否作用于作用域内的全部受控控件。</param>
        /// <param name="excludeSource">是否排除本次指令的发起者。</param>
        /// <param name="names">需要点名的控件名称集合，可以为 null。</param>
        /// <param name="source">本次指令的发起者，可以为 null。</param>
        public ControlSwitchMessage(
            object scope,
            ControlState state,
            bool all,
            bool excludeSource,
            string[] names,
            object source)
        {
            this.Scope = scope;
            this.State = state;
            this.All = all;
            this.ExcludeSource = excludeSource;
            this.Names = names ?? new string[0];
            this.Source = source;
        }

        /// <summary>
        /// 获取作用域标识。为 null 时表示全局作用域，任何受控控件都应当响应。
        /// </summary>
        public object Scope { get; private set; }

        /// <summary>
        /// 获取目标状态。
        /// </summary>
        public ControlState State { get; private set; }

        /// <summary>
        /// 获取一个值，指示是否作用于作用域内的全部受控控件。
        /// </summary>
        public bool All { get; private set; }

        /// <summary>
        /// 获取一个值，指示是否排除本次指令的发起者。
        /// </summary>
        public bool ExcludeSource { get; private set; }

        /// <summary>
        /// 获取需要点名的控件名称集合。
        /// </summary>
        public string[] Names { get; private set; }

        /// <summary>
        /// 获取本次指令的发起者。
        /// </summary>
        public object Source { get; private set; }

        /// <summary>
        /// 判断指定的控件名称是否包含在点名集合中（区分大小写）。
        /// </summary>
        /// <param name="name">控件名称。</param>
        /// <returns>包含时返回 true，否则返回 false。</returns>
        public bool Contains(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            for (int i = 0; i < this.Names.Length; i++)
            {
                if (string.Equals(this.Names[i], name, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
