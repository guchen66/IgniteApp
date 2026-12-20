using IgniteApp.Tests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace IgniteApp.Infrastructure
{
    /// <summary>
    /// 控件状态控制入口（附加属性）。
    /// </summary>
    /// <remarks>
    /// 在 XAML 中为需要受控的控件设置 <c>ControlManager.Managed="True"</c> 即可接入。
    /// 控件在加载后自行向 <see cref="IControlManager"/> 订阅消息，卸载时自动退订，
    /// 因此由模板生成的控件（例如 DataGrid 单元格内的按钮）也能在实例化后生效。
    /// </remarks>
    public static class ControlManager
    {
        /// <summary>
        /// 受控控件与订阅者的对应关系。使用弱表避免控件被长期持有而无法回收。
        /// </summary>
        private static readonly ConditionalWeakTable<FrameworkElement, ControlSubscriber> Subscriptions =
            new ConditionalWeakTable<FrameworkElement, ControlSubscriber>();

        /// <summary>
        /// 标识控件是否受 <see cref="IControlManager"/> 控制。
        /// </summary>
        public static readonly DependencyProperty ManagedProperty =
            DependencyProperty.RegisterAttached(
                "Managed",
                typeof(bool),
                typeof(ControlManager),
                new PropertyMetadata(false, OnManagedChanged));

        /// <summary>
        /// 标识控件是否豁免于 <c>All</c> 与 <c>IgnoreMyself</c> 批量控制（仍可被点名控制）。
        /// 典型用法：执行期间的“停止”按钮。
        /// </summary>
        public static readonly DependencyProperty SkipProperty =
            DependencyProperty.RegisterAttached(
                "Skip",
                typeof(bool),
                typeof(ControlManager),
                new PropertyMetadata(false));

        /// <summary>
        /// 获取控件是否受控。
        /// </summary>
        /// <param name="element">目标控件。</param>
        /// <returns>受控时返回 true。</returns>
        public static bool GetManaged(DependencyObject element)
        {
            if (element == null)
            {
                throw new ArgumentNullException("element");
            }

            return (bool)element.GetValue(ManagedProperty);
        }

        /// <summary>
        /// 设置控件是否受控。
        /// </summary>
        /// <param name="element">目标控件。</param>
        /// <param name="value">为 true 时接入控制。</param>
        public static void SetManaged(DependencyObject element, bool value)
        {
            if (element == null)
            {
                throw new ArgumentNullException("element");
            }

            element.SetValue(ManagedProperty, value);
        }

        /// <summary>
        /// 获取控件是否豁免批量控制。
        /// </summary>
        /// <param name="element">目标控件。</param>
        /// <returns>豁免批量控制时返回 true。</returns>
        public static bool GetSkip(DependencyObject element)
        {
            if (element == null)
            {
                throw new ArgumentNullException("element");
            }

            return (bool)element.GetValue(SkipProperty);
        }

        /// <summary>
        /// 设置控件是否豁免批量控制。
        /// </summary>
        /// <param name="element">目标控件。</param>
        /// <param name="value">为 true 时豁免 <c>All</c> 与 <c>IgnoreMyself</c>。</param>
        public static void SetSkip(DependencyObject element, bool value)
        {
            if (element == null)
            {
                throw new ArgumentNullException("element");
            }

            element.SetValue(SkipProperty, value);
        }

        /// <summary>
        /// 处理 <see cref="ManagedProperty"/> 变更。
        /// </summary>
        private static void OnManagedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var element = d as FrameworkElement;
            if (element == null)
            {
                return;
            }

            if (true.Equals(e.NewValue))
            {
                Subscribe(element);
            }
            else
            {
                Unsubscribe(element);
            }
        }

        /// <summary>
        /// 让控件接入控制。若控件尚未加载，则延后到加载完成后再接入。
        /// </summary>
        private static void Subscribe(FrameworkElement element)
        {
            Unsubscribe(element);

            if (element.IsLoaded)
            {
                Attach(element);
            }
            else
            {
                element.Loaded += OnElementLoaded;
            }
        }

        /// <summary>
        /// 控件加载完成后的回调。
        /// </summary>
        private static void OnElementLoaded(object sender, RoutedEventArgs e)
        {
            var element = sender as FrameworkElement;
            if (element == null)
            {
                return;
            }

            element.Loaded -= OnElementLoaded;
            Attach(element);
        }

        /// <summary>
        /// 控件从可视树移除后的回调。
        /// </summary>
        private static void OnElementUnloaded(object sender, RoutedEventArgs e)
        {
            var element = sender as FrameworkElement;
            if (element == null)
            {
                return;
            }

            element.Unloaded -= OnElementUnloaded;
            DetachSubscription(element);

            // 视图切走再切回时元素会重新加载，需要重新接入控制
            element.Loaded -= OnElementLoaded;
            element.Loaded += OnElementLoaded;
        }

        /// <summary>
        /// 建立订阅。
        /// </summary>
        private static void Attach(FrameworkElement element)
        {
            ControlSubscriber existed;
            if (Subscriptions.TryGetValue(element, out existed))
            {
                return;
            }

            IControlManager manager = ResolveManager();
            if (manager == null)
            {
                return;
            }

            var subscriber = new ControlSubscriber(element, manager);
            subscriber.Attach();
            Subscriptions.Add(element, subscriber);
            element.Unloaded += OnElementUnloaded;
        }

        /// <summary>
        /// 解除订阅。控件被禁用状态覆盖过时，先还原原始可用性。
        /// </summary>
        private static void Unsubscribe(FrameworkElement element)
        {
            element.Loaded -= OnElementLoaded;
            element.Unloaded -= OnElementUnloaded;
            DetachSubscription(element);
        }

        /// <summary>
        /// 仅解除已有的订阅关系，不改动事件挂接状态。
        /// </summary>
        private static void DetachSubscription(FrameworkElement element)
        {
            ControlSubscriber subscriber;
            if (Subscriptions.TryGetValue(element, out subscriber))
            {
                subscriber.Detach();
                Subscriptions.Remove(element);
            }
        }

        /// <summary>
        /// 从服务定位器解析控件管理器。
        /// </summary>
        /// <returns>管理器实例；容器未初始化或未注册时返回 null，此时控件静默不受控。</returns>
        private static IControlManager ResolveManager()
        {
            if (ServiceLocator.Container == null)
            {
                return null;
            }

            try
            {
                return ServiceLocator.GetService<IControlManager>();
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
