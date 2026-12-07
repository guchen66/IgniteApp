using IgniteApp.Bases;
using IgniteApp.Interfaces;
using IgniteShared.Attributes;
using IT.Tangdao.Framework.Abstractions;
using IT.Tangdao.Framework.Abstractions.FileAccessor;
using Stylet;
using System.Collections.Generic;

namespace IgniteApp.Shell.Maintion.ViewModels
{
    [ConfigSection("MaintainMenu")]
    public class MaintainViewModel : NavigatViewModel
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

        public MaintainViewModel(IViewFactory viewFactory): base(viewFactory)
        {
            MaintainMenuList = LoadMenuFromConfig(HandlerName);

            this.BindAndInvoke(vm => vm.SelectedIndex, (o, a) => NavigateByMenuIndex(SelectedIndex, MaintainMenuList));
        }
    }
}
