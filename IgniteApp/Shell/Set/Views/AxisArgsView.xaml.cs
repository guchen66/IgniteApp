using IgniteApp.Shell.Set.ViewModels;
using System.Windows.Controls;

namespace IgniteApp.Shell.Set.Views
{
    /// <summary>
    /// AxisArgsView.xaml 的交互逻辑
    /// </summary>
    public partial class AxisArgsView : UserControl
    {
        public AxisArgsView()
        {
            InitializeComponent();

            //Stylet 管道注入视图模型时会覆盖 DataContext；这里只兜底直接实例化的场景（设计器、临时挂载）
            if (DataContext == null)
            {
                DataContext = new AxisArgsViewModel();
            }
        }
    }
}
