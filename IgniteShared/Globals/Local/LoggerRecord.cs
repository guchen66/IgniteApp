using IT.Tangdao.Abstractions.Loggers;
using IT.Tangdao.Framework.Extensions;using IT.Tangdao.Extensions;
using IT.Tangdao.Extensions;
using IT.Tangdao.Framework.Infrastructure;using IT.Tangdao.Infrastructure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace IgniteShared.Globals.Local
{
    public class LoggerRecord
    {
        private static ITangdaoLogger logger = TangdaoLogger.Get<LoggerRecord>();
        public static void RegisterHandler()
        {
            EventManager.RegisterClassHandler(typeof(Button),ButtonBase.ClickEvent,new RoutedEventHandler(LogButtonClick));
        }

        private static void LogButtonClick(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button == null) return;

            // 跳过模板内部生成的按钮（可选，按需保留）
            if (button.TemplatedParent != null) return;

            // 找宿主：最近的 UserControl 优先，否则退回 Window
            DependencyObject host = FindParent<UserControl>(button);
            if (host == null)
                host = Window.GetWindow(button);

            string hostDesc = "Unknown";
            if (host is Window)
            {
                Window w = (Window)host;
                string title = string.IsNullOrEmpty(w.Title) ? w.GetType().Name : w.Title;
                hostDesc = "Win(" + title + ")";
            }
            else if (host is UserControl)
            {
                UserControl uc = (UserControl)host;
                string name = string.IsNullOrEmpty(uc.Name) ? uc.GetType().Name : uc.Name;
                hostDesc = "UC(" + name + ")";
            }
            else if (host != null)
            {
                hostDesc = host.GetType().Name;
            }

            string btnDesc;
            if (string.IsNullOrEmpty(button.Name))
                btnDesc = "[" + button.Content + "]";
            else
                btnDesc = "[" + button.Name + ":" + button.Content + "]";

            logger.WriteLocal($"{btnDesc}被点击", "Control");
        }

        public static T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            if (child == null) return null;

            DependencyObject parent = null;

            // VisualTreeHelper.GetParent 对非 Visual 对象会抛异常，需先判断
            if (child is Visual || child is Visual3D)
                parent = VisualTreeHelper.GetParent(child);

            if (parent == null)
                parent = LogicalTreeHelper.GetParent(child);

            if (parent == null) return null;

            T typed = parent as T;
            if (typed != null)
                return typed;

            return FindParent<T>(parent);
        }

        public static void Info(string message,string section="Info")
        {
            logger.Info(message);
        }
    }
}
