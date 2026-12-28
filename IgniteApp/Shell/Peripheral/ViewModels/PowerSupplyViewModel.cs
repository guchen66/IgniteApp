using IgniteApp.Shell.Peripheral.Models;
using IT.Tangdao.Framework.Abstractions.Navigation;
using IT.Tangdao.Framework.Commands;using IT.Tangdao.Commands;
using IT.Tangdao.Framework.Extensions;using IT.Tangdao.Extensions;
using Stylet;
using System;
using System.ComponentModel;
using System.Windows.Input;

namespace IgniteApp.Shell.Peripheral.ViewModels
{
    /// <summary>
    /// 电源系统,包括电压表，电流表，电阻测试仪
    /// </summary>
    public class PowerSupplyViewModel : Screen
    {
        public ITangdaoRouter Router { get; set; }

        /// <summary>
        /// 当前页面组门面。XAML 绑到此处（Group），不要直接用 Router.DefaultGroup。
        /// 因为 CurrentView / CanGoPrevious / CanGoNext 已从 ITangdaoRouter 下沉到 ITangdaoRouterGroup。
        /// </summary>
        public ITangdaoRouterGroup Group => _group;

        private int _page = 1;

        /// <summary>
        /// 当前页码（1 基），由 Group.CurrentPageNumber 单向驱动，对外只读。
        /// </summary>
        public int Page
        {
            get => _page;
            private set => SetAndNotify(ref _page, value);
        }

        private string _pageText = "1";

        /// <summary>
        /// 页码输入框文本。绑定 UpdateSourceTrigger=PropertyChanged，
        /// 回车由 <see cref="GoToPageCommand"/> 解析并跳转。
        /// </summary>
        public string PageText
        {
            get => _pageText;
            set => SetAndNotify(ref _pageText, value);
        }

        /// <summary>
        /// 页组内的总页数，等价于 <see cref="ITangdaoRouterGroup.PageCount"/>。
        /// 注意与 <see cref="ITangdaoRouterGroupManager.Count"/>（路由组个数）不是同一维度。
        /// </summary>
        public int PageCount => Group?.PageCount ?? 0;

        private readonly ITangdaoRouterGroup _group;
        public PowerSupplyViewModel(ITangdaoRouter router)
        {
            Router = router;
            // 组由宿主类型自动归属，组键默认取本类类名，无需手写字符串
            _group = router.GroupOf(this);
            // 三页只注册进本组，不影响其它业务区
            _group.RegisterPage<VoltageViewModel>();
            _group.RegisterPage<ResistiveViewModel>();
            _group.RegisterPage<ElectViewModel>();
            GoPreviousCommand = new TangdaoCommand(ExecuteGoPrevious);
            GoNextCommand = new TangdaoCommand(ExecuteGoNext);
            GoToPageCommand = new TangdaoCommand(ExecuteGoToPage);

            // ITangdaoRouterGroup 接口本身未继承 INotifyPropertyChanged（实现类有该事件），
            // 这里按运行时能力订阅，避免框架重编译。
            var notifier = _group as INotifyPropertyChanged;
            if (notifier != null)
            {
                notifier.PropertyChanged += OnGroupPropertyChanged;
            }
        }

        private void ExecuteGoNext()
        {
            _group.GoNext();
        }

        private void ExecuteGoPrevious()
        {
            _group.GoPrevious();
        }

        /// <summary>
        /// 回车跳转：解析输入页码，越界或非法输入一律不跳转，仅回填当前真实页码。
        /// </summary>
        private void ExecuteGoToPage()
        {
            var group = Group;
            if (group == null) return;

            int target;
            if (!int.TryParse((PageText ?? string.Empty).Trim(), out target))
            {
                // 非数字输入：不动作，恢复显示
                SyncFromGroup();
                return;
            }

            if (target < 1 || target > group.PageCount)
            {
                // 无此页面：不动作，恢复显示
                SyncFromGroup();
                return;
            }

            if (target != group.CurrentPageNumber)
            {
                try
                {
                    // NavigateToIndex 是 0 基，界面页码是 1 基
                    group.NavigateToIndex(target - 1);
                }
                catch (ArgumentOutOfRangeException)
                {
                    // 页组在导航瞬间被回收等情况，直接忽略
                }
            }

            // 导航被 CanNavigateAway 拦住时也要把输入框拉回真实页码
            SyncFromGroup();
        }

        /// <summary>
        /// 页组导航状态变化时，把 CurrentPageNumber 同步回页码显示与输入框。
        /// </summary>
        private void OnGroupPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(e.PropertyName) ||
                e.PropertyName == nameof(ITangdaoRouterGroup.CurrentPageNumber) ||
                e.PropertyName == nameof(ITangdaoRouterGroup.PageCount))
            {
                SyncFromGroup();
            }
        }

        /// <summary>
        /// 用页组的真实状态刷新本 ViewModel 的页码相关成员。
        /// </summary>
        private void SyncFromGroup()
        {
            var group = Group;
            if (group == null) return;

            var current = group.CurrentPageNumber;
            Page = current;
            PageText = current.ToString();
            NotifyOfPropertyChange(nameof(PageCount));
        }

        public ICommand GoPreviousCommand { get; set; }
        public ICommand GoNextCommand { get; set; }
        public ICommand GoToPageCommand { get; set; }

        protected override void OnViewLoaded()
        {
            base.OnViewLoaded();
            _group.LoadFirstPage();
            SyncFromGroup();
        }

        protected override void OnClose()
        {
            var notifier = _group as INotifyPropertyChanged;
            if (notifier != null)
            {
                notifier.PropertyChanged -= OnGroupPropertyChanged;
            }

            base.OnClose();
        }
    }
}
