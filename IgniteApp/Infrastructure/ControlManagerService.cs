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

namespace IgniteApp.Infrastructure
{
    /// <summary>
    /// <see cref="IControlManager"/> 的默认实现。
    /// </summary>
    /// <remarks>
    /// 职责边界：仅解析目标表达式并广播消息，不遍历视觉树、不持有控件引用、不改动任何控件属性。
    /// 控件自身通过附加属性订阅消息并自行决定是否响应，因此模板生成的控件实例同样可用。
    /// </remarks>
    public class ControlManagerService : IControlManager
    {
        /// <summary>
        /// 事件聚合器，管理器与订阅控件之间的唯一通信通道。
        /// </summary>
        public IEventAggregator Aggregator { get; set; }//= new EventAggregator();

        /// <summary>
        /// 本次指令的发起者，用于解析 <c>IgnoreMyself</c> 与作用域。
        /// </summary>
        private object source;

        /// <inheritdoc />
        //public EventAggregator Aggregator
        //{
        //    get { return this.aggregator; }
        //}

        public ControlManagerService(IEventAggregator eventAggregator)
        {
            Aggregator = eventAggregator;
        }

        /// <inheritdoc />
        public object Source
        {
            get { return this.source; }
        }

        /// <inheritdoc />
        public void SetSource(object source)
        {
            this.source = source;
        }

        /// <inheritdoc />
        public void SwitchState(string controlNames, bool state)
        {
            this.SwitchState(controlNames, state ? ControlState.Enabled : ControlState.Disabled);
        }

        /// <inheritdoc />
        public void SwitchState(string controlNames, ControlState state)
        {
            if (string.IsNullOrWhiteSpace(controlNames))
            {
                return;
            }

            bool all = false;
            bool excludeSource = false;
            var names = new List<string>();

            string[] tokens = controlNames.Split(ControlTargets.Separator);
            for (int i = 0; i < tokens.Length; i++)
            {
                string token = tokens[i].Trim();
                if (token.Length == 0)
                {
                    continue;
                }

                if (string.Equals(token, ControlTargets.All, StringComparison.Ordinal))
                {
                    all = true;
                }
                else if (string.Equals(token, ControlTargets.IgnoreMyself, StringComparison.Ordinal))
                {
                    // IgnoreMyself 隐含“全体”，语义为“除发起者外的全体”。
                    all = true;
                    excludeSource = true;
                }
                else
                {
                    names.Add(token);
                }
            }

            // 既没有命中保留字，也没有点名任何控件时，静默通过。
            if (!all && names.Count == 0)
            {
                return;
            }

            var message = new ControlSwitchMessage(
                this.ResolveScope(),
                state,
                all,
                excludeSource,
                names.ToArray(),
                this.source);

            this.Aggregator.Publish(message);
        }

        /// <summary>
        /// 从发起者推导作用域标识。
        /// </summary>
        /// <returns>当前视图的 DataContext；无法推导时返回 null（表示全局作用域）。</returns>
        private object ResolveScope()
        {
            var element = this.source as DependencyObject;
            if (element == null)
            {
                return null;
            }

            return ControlScopeLocator.Resolve(element);
        }
    }
}
