using IgniteApp.Bases;
using IgniteApp.Interfaces;
using IgniteShared.Attributes;
using IT.Tangdao.Framework.Abstractions;using IT.Tangdao.Abstractions;
using IT.Tangdao.Abstractions.FileAccessor;
using Stylet;
using System.Collections.Generic;

namespace IgniteApp.Shell.Peripheral.ViewModels
{
    [ConfigSection("PeripheralMenu")]
    public class PeripheralViewModel : NavigatViewModel
    {
        private IReadOnlyCollection<ITangdaoMenuItem> _maintainMenuList;

        public IReadOnlyCollection<ITangdaoMenuItem> MaintainMenuList
        {
            get => _maintainMenuList;
            set => SetAndNotify(ref _maintainMenuList, value);
        }

        private int _selectedIndex;

        public int SelectedIndex
        {
            get => _selectedIndex;
            set => SetAndNotify(ref _selectedIndex, value);
        }

        public PeripheralViewModel(IViewFactory viewFactory): base(viewFactory)
        {
            MaintainMenuList = LoadMenuFromConfig(HandlerName);

            this.BindAndInvoke(vm => vm.SelectedIndex, (o, a) => NavigateByMenuIndex(SelectedIndex, MaintainMenuList));
        }
    }
}
