using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace IgniteApp.Infrastructure
{
    /// <summary>
    /// 作用域定位器：自控件向上查找宿主视图，以宿主视图的 DataContext 作为作用域标识。
    /// </summary>
    internal static class ControlScopeLocator
    {
        /// <summary>
        /// 解析控件所属作用域。
        /// </summary>
        /// <param name="element">目标控件。</param>
        /// <returns>宿主视图的 DataContext；无法解析时返回 null（表示全局作用域）。</returns>
        internal static object Resolve(DependencyObject element)
        {
            DependencyObject current = element;
            while (current != null)
            {
                var userControl = current as UserControl;
                if (userControl != null && userControl.DataContext != null)
                {
                    return userControl.DataContext;
                }

                var window = current as Window;
                if (window != null && window.DataContext != null)
                {
                    return window.DataContext;
                }

                DependencyObject parent;
                try
                {
                    parent = VisualTreeHelper.GetParent(current);
                }
                catch (InvalidOperationException)
                {
                    parent = null;
                }

                if (parent == null)
                {
                    parent = LogicalTreeHelper.GetParent(current);
                }

                current = parent;
            }

            return null;
        }
    }
}
