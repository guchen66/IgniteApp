using IgniteApp.Bases;
using IgniteApp.Interfaces;
using IgniteShared.Attributes;
using IT.Tangdao.Framework.Abstractions;using IT.Tangdao.Abstractions;
using IT.Tangdao.Abstractions.FileAccessor;
using Stylet;
using System.Collections.Generic;

namespace IgniteApp.Shell.ProcessParame.ViewModels
{
    [ConfigSection("ProcessParameters")]
    public class ParameBaseViewModel : NavigatViewModel
    {
        private IReadOnlyCollection<ITangdaoMenuItem> _parameMenuList;

        public IReadOnlyCollection<ITangdaoMenuItem> ParameMenuList
        {
            get => _parameMenuList;
            set => SetAndNotify(ref _parameMenuList, value);
        }

        private int _selectedIndex;

        public int SelectedIndex
        {
            get => _selectedIndex;
            set => SetAndNotify(ref _selectedIndex, value);
        }

        public ParameBaseViewModel(IViewFactory viewFactory): base(viewFactory)
        {
            ParameMenuList = LoadMenuFromConfig(HandlerName);

            this.BindAndInvoke(vm => vm.SelectedIndex, (o, a) => NavigateByMenuIndex(SelectedIndex, ParameMenuList));
        }
    }
}
