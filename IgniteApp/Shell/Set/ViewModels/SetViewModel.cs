using IgniteApp.Bases;
using IgniteApp.Interfaces;
using IgniteShared.Attributes;
using IT.Tangdao.Framework.Abstractions;using IT.Tangdao.Abstractions;
using IT.Tangdao.Abstractions.FileAccessor;
using IT.Tangdao.Abstractions.Messaging;
using IT.Tangdao.Framework.Infrastructure;using IT.Tangdao.Infrastructure;
using Stylet;
using System.Collections.ObjectModel;

namespace IgniteApp.Shell.Set.ViewModels
{
    [ConfigSection("SettingMenu")]
    public class SetViewModel : NavigatViewModel
    {
        private ObservableCollection<TangdaoMenuItem> _setMenuList;

        public ObservableCollection<TangdaoMenuItem> SetMenuList
        {
            get => _setMenuList;
            set => SetAndNotify(ref _setMenuList, value);
        }

        private int _selectedIndex;

        public int SelectedIndex
        {
            get => _selectedIndex;
            set => SetAndNotify(ref _selectedIndex, value);
        }

        public ObserverBuilder _noticeBuilder;

        public SetViewModel(IViewFactory viewFactory,ObserverBuilder noticeBuilder): base(viewFactory)
        {
            _noticeBuilder = noticeBuilder;

            SetMenuList = new ObservableCollection<TangdaoMenuItem>(LoadMenuFromConfig(HandlerName));

            this.BindAndInvoke(vm => vm.SelectedIndex, (o, a) => NavigateByMenuIndex(SelectedIndex, SetMenuList));
        }

        protected override void OnDeactivate()
        {
            base.OnDeactivate();
        }
        protected override void OnClose()
        {
            base.OnClose();
        }

       
    }
}
