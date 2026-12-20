using IgniteApp.Common;
using IgniteApp.Common.Enums;
using IgniteApp.Tests;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace IgniteApp.Infrastructure
{
    /// <summary>
    /// 受控控件的订阅者，负责判定消息是否命中并改写控件可用性。
    /// </summary>
    internal sealed class ControlSubscriber : IHandle<ControlSwitchMessage>
    {
        /// <summary>
        /// 受控控件。
        /// </summary>
        private readonly FrameworkElement element;

        /// <summary>
        /// 控件管理器。
        /// </summary>
        private readonly IControlManager manager;

        /// <summary>
        /// 控件所属作用域标识（宿主视图的 DataContext）。
        /// </summary>
        private object scope;

        /// <summary>
        /// 是否已由本框架覆盖过可用性。
        /// </summary>
        private bool overridden;

        /// <summary>
        /// 覆盖前的原始可用性。
        /// </summary>
        private bool originalEnabled;

        /// <summary>
        /// 初始化 <see cref="ControlSubscriber"/> 的新实例。
        /// </summary>
        /// <param name="element">受控控件。</param>
        /// <param name="manager">控件管理器。</param>
        internal ControlSubscriber(FrameworkElement element, IControlManager manager)
        {
            this.element = element;
            this.manager = manager;
            this.scope = ControlScopeLocator.Resolve(element);
        }

        /// <summary>
        /// 开始监听消息与鼠标交互。
        /// </summary>
        internal void Attach()
        {
            this.manager.Aggregator.Subscribe(this);
            this.element.PreviewMouseLeftButtonDown += this.OnPreviewMouseLeftButtonDown;
        }

        /// <summary>
        /// 停止监听消息与鼠标交互，并还原被覆盖的可用性。
        /// </summary>
        internal void Detach()
        {
            this.manager.Aggregator.Unsubscribe(this);
            this.element.PreviewMouseLeftButtonDown -= this.OnPreviewMouseLeftButtonDown;
            this.Restore();
        }

        /// <summary>
        /// 处理控件状态切换消息。
        /// </summary>
        /// <param name="message">状态切换消息。</param>
        void IHandle<ControlSwitchMessage>.Handle(ControlSwitchMessage message)
        {
            if (message == null)
            {
                return;
            }

            // 豁免批量控制的控件（例如执行期间的“停止”按钮）不响应批量指令。
            if (ControlManager.GetSkip(this.element))
            {
                return;
            }

            // 作用域为 null 时表示全局广播，任何受控控件都响应。
            if (message.Scope != null && !ReferenceEquals(message.Scope, this.scope))
            {
                return;
            }

            if (!this.Matches(message))
            {
                return;
            }

            this.Apply(message.State);
        }

        /// <summary>
        /// 判断消息是否命中本控件。
        /// </summary>
        /// <param name="message">状态切换消息。</param>
        /// <returns>命中时返回 true。</returns>
        private bool Matches(ControlSwitchMessage message)
        {
            if (message.All)
            {
                if (message.ExcludeSource && ReferenceEquals(message.Source, this.element))
                {
                    return false;
                }

                return true;
            }

            // 点名控制依赖 x:Name；模板生成的控件没有名称，只能通过批量指令控制。
            string name = this.element.Name;
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            return message.Contains(name);
        }

        /// <summary>
        /// 应用目标状态。
        /// </summary>
        /// <param name="state">目标状态。</param>
        private void Apply(ControlState state)
        {
            // 允许业务在后台线程下发指令，统一切回控件所属线程执行。
            if (!this.element.Dispatcher.CheckAccess())
            {
                this.element.Dispatcher.BeginInvoke(new Action(() => this.Apply(state)));
                return;
            }

            switch (state)
            {
                case ControlState.Enabled:
                    this.RememberOriginal();
                    this.element.SetCurrentValue(UIElement.IsEnabledProperty, true);
                    break;

                case ControlState.Disabled:
                    this.RememberOriginal();
                    this.element.SetCurrentValue(UIElement.IsEnabledProperty, false);
                    break;

                case ControlState.Restore:
                    this.Restore();
                    break;
            }
        }

        /// <summary>
        /// 记录首次覆盖前的可用性，供 <see cref="ControlState.Restore"/> 使用。
        /// </summary>
        private void RememberOriginal()
        {
            if (this.overridden)
            {
                return;
            }

            this.originalEnabled = this.element.IsEnabled;
            this.overridden = true;
        }

        /// <summary>
        /// 还原到首次覆盖前的可用性。
        /// </summary>
        private void Restore()
        {
            if (!this.overridden)
            {
                return;
            }

            this.element.SetCurrentValue(UIElement.IsEnabledProperty, this.originalEnabled);
            this.overridden = false;
        }

        /// <summary>
        /// 鼠标左键按下时登记发起者，供 <c>IgnoreMyself</c> 与作用域推导使用。
        /// </summary>
        private void OnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.manager.SetSource(this.element);
        }
    }
}
