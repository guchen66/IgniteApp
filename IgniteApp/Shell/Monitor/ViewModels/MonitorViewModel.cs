using IgniteApp.Bases;
using IgniteApp.Interfaces;
using IgniteShared.Attributes;
using IT.Tangdao.Framework.Abstractions;using IT.Tangdao.Abstractions;
using IT.Tangdao.Abstractions.FileAccessor;
using Stylet;
using System.Collections.Generic;

namespace IgniteApp.Shell.Monitor.ViewModels
{
    [ConfigSection("MonitorMenu")]
    public class MonitorViewModel : NavigatViewModel
    {
        private IReadOnlyCollection<ITangdaoMenuItem> _monitorMenuList;

        public IReadOnlyCollection<ITangdaoMenuItem> MonitorMenuList
        {
            get => _monitorMenuList;
            set => SetAndNotify(ref _monitorMenuList, value);
        }

        private int _selectedIndex;

        public int SelectedIndex
        {
            get => _selectedIndex;
            set => SetAndNotify(ref _selectedIndex, value);
        }

        public MonitorViewModel(IViewFactory viewFactory): base(viewFactory)
        {
            MonitorMenuList = LoadMenuFromConfig(HandlerName);

            this.BindAndInvoke(vm => vm.SelectedIndex, (o, a) => NavigateByMenuIndex(SelectedIndex, MonitorMenuList));
        }

        protected override void OnDeactivate()
        {
            base.OnDeactivate();
        }
    }
}
