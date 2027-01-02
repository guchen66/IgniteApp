using IT.Tangdao.Framework.Mvvm;

namespace IgniteApp.Shell.Set.Models
{
    /// <summary>
    /// 系统设置的页签条目。
    /// 只描述页签本身（编号、显示名、对应路由），视图内容统一由路由组的 CurrentView 提供，
    /// 不再持有 UserControl，避免与路由组形成双份视图源。
    /// </summary>
    public class SystemMenuItem : ViewModelBase
    {
        private int _id;

        /// <summary>
        /// 页签编号，仅用于标识与排序。
        /// </summary>
        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        private string _name;

        /// <summary>
        /// 页签显示名称。
        /// </summary>
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        private string _routeName;

        /// <summary>
        /// 导航路由名，必须与路由组注册时的路由名一致（RegisterPage&lt;TPage&gt;() 默认取页面类型名）。
        /// </summary>
        public string RouteName
        {
            get => _routeName;
            set => SetProperty(ref _routeName, value);
        }
    }
}