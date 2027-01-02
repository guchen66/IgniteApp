using IgniteApp.Bases;
using IgniteApp.Extensions;
using IgniteApp.Interfaces;
using IgniteApp.Shell.Home.Models;
using IgniteApp.Shell.Set.Models;
using IT.Tangdao.Abstractions.Loggers;
using IT.Tangdao.Extensions;
using IT.Tangdao.Framework.Abstractions.Navigation;
using IT.Tangdao.Framework.Events;
using IT.Tangdao.Framework.Extensions;
using IT.Tangdao.Framework.Mvvm;
using Stylet;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using Unity.Interception.Utilities;

namespace IgniteApp.Shell.Set.ViewModels
{
    /// <summary>
    /// 系统设置宿主页：采用「独立路由组 + 页签」模式。
    /// 三个子页注册进本页独占的路由组，页签只负责切换，
    /// 真正渲染的内容视图始终来自 <see cref="ITangdaoRouterGroup.CurrentView"/>。
    /// </summary>
    public class SystemSetViewModel : Conductor<IScreen>.Collection.OneActive
    {
        #region--字段--

        /// <summary>
        /// 防回环标志：路由组把当前页回写到页签选中项时置为 true，
        /// 避免选中项 setter 再次触发导航。
        /// </summary>
        private bool _isNavigating;

        private ITangdaoLogger _logger = TangdaoLogger.Get(typeof(SystemSetViewModel));

        #endregion

        #region--属性--

        private ObservableCollection<SystemMenuItem> _systemLists;

        /// <summary>
        /// 页签清单，顺序必须与路由组注册顺序一致。
        /// </summary>
        public ObservableCollection<SystemMenuItem> SystemLists
        {
            get => _systemLists;
            set => SetAndNotify(ref _systemLists, value);
        }

        private SystemMenuItem _systemItem;

        /// <summary>
        /// 页签当前选中项：写入即导航，读回由路由组的 RouteChanged 事件同步。
        /// </summary>
        public SystemMenuItem SystemItem
        {
            get => _systemItem;
            set
            {
                SetAndNotify(ref _systemItem, value);
               // _group.TryNavigateTo(value.RouteName);
            }
        }

        /// <summary>
        /// 路由实例，供路由组归属使用。
        /// </summary>
        public ITangdaoRouter Router { get; set; }

        /// <summary>
        /// 本页独占的路由组，XAML 中通过 Group.CurrentView 取当前子页视图。
        /// </summary>
        public ITangdaoRouterGroup Group => _group;

        private readonly ITangdaoRouterGroup _group;
        #endregion

        #region--.ctor--

        public SystemSetViewModel(ITangdaoRouter router)
        {
            Router = router;
            _group = router.GroupOf(this);
            _group.RegisterPage<CommonSetViewModel>();
            _group.RegisterPage<AccountSetViewModel>();
            _group.RegisterPage<AssistSetViewModel>();
   
            SystemLists = new ObservableCollection<SystemMenuItem>
            {
                new SystemMenuItem { Id = 1, Name = "通用设置", RouteName = nameof(CommonSetViewModel) },
                new SystemMenuItem { Id = 2, Name = "账户设置", RouteName = nameof(AccountSetViewModel) },
                new SystemMenuItem { Id = 3, Name = "辅助设置", RouteName = nameof(AssistSetViewModel) },
            };
            this.Bind(vm => vm.SystemItem, (o, a) => Navigate());
        }


        private void Navigate()
        {
            _group.NavigateTo(SystemItem.RouteName);     
        }

        #endregion

        #region--方法--

        protected override void OnViewLoaded()
        {
            base.OnViewLoaded();

            if (SystemLists.Count == 0) return;

            // 首次加载时落到第一页，RouteChanged 会把 SelectedItem 指到第一条页签
            //_group.LoadFirstPage(); 这里不需要写加载首页，TwoWay进行TabControl的SelectItem的默认值的回写
        }
        #endregion
    }
}