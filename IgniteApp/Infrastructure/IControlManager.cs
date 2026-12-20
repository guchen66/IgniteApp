using IgniteApp.Common.Enums;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IgniteApp.Infrastructure
{
    /// <summary>
    /// 控件状态管理器，负责把“界面控件可用性”的语义指令广播给各受控控件。
    /// </summary>
    /// <remarks>
    /// 本管理器不遍历视觉树，也不持有任何控件引用。
    /// 控件通过附加属性 <see cref="ControlManager.ManagedProperty"/> 自行订阅消息，
    /// 因此由模板生成的按钮（例如 DataGrid 单元格内的按钮）在实例化后同样受控。
    /// </remarks>
    public interface IControlManager
    {
        /// <summary>
        /// 获取用于广播控件状态切换消息的事件聚合器。
        /// </summary>
        IEventAggregator Aggregator { get; }

        /// <summary>
        /// 获取本次指令的发起者。
        /// </summary>
        object Source { get; }

        /// <summary>
        /// 按布尔值切换控件状态。
        /// </summary>
        /// <param name="controlNames">
        /// 目标表达式。取值形式：
        /// <c>All</c> 表示作用域内全部受控控件；
        /// <c>IgnoreMyself</c> 表示作用域内除发起者外的全部受控控件；
        /// <c>名称1;名称2</c> 表示按控件名称点名，分隔符前后空白会被裁剪。
        /// </param>
        /// <param name="state">true 表示强制可用，false 表示强制禁用。</param>
        void SwitchState(string controlNames, bool state);

        /// <summary>
        /// 按 <see cref="ControlState"/> 切换控件状态，支持还原到覆盖前的原始可用性。
        /// </summary>
        /// <param name="controlNames">目标表达式，取值形式同 <see cref="SwitchState(string, bool)"/>。</param>
        /// <param name="state">目标状态。</param>
        void SwitchState(string controlNames, ControlState state);

        /// <summary>
        /// 登记本次指令的发起者，用于解析 <c>IgnoreMyself</c> 与作用域。
        /// </summary>
        /// <param name="source">发起者，通常是触发本次操作的元素。</param>
        void SetSource(object source);
    }
}
