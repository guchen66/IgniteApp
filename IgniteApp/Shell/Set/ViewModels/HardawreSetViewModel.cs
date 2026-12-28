using IgniteApp.Shell.Peripheral.ViewModels;
using IgniteApp.Shell.Set.Models;
using IT.Tangdao.Abstractions;
using IT.Tangdao.Abstractions.Loggers;
using IT.Tangdao.Abstractions.Messaging;
using IT.Tangdao.Commands;
using IT.Tangdao.Extensions;
using IT.Tangdao.Framework.Abstractions.Navigation;
using IT.Tangdao.Framework.Commands;
using IT.Tangdao.Framework.Extensions;
using Stylet;
using System;
using System.Windows.Input;

namespace IgniteApp.Shell.Set.ViewModels
{
    public class HardawreSetViewModel : Screen
    {
        private bool _isChecked;

        public bool IsChecked
        {
            get => _isChecked;
            set => SetAndNotify(ref _isChecked, value);
        }

        private NetSetItem _netSetItem;

        public NetSetItem NetSetItem
        {
            get => _netSetItem;
            set => SetAndNotify(ref _netSetItem, value);
        }
        public ITangdaoRouter Router { get; set; }
        public ITangdaoRouterGroup Group => _group;
        private readonly ITangdaoRouterGroup _group;
        private ITangdaoLogger _logger = TangdaoLogger.Get(typeof(HardawreSetViewModel));

        public HardawreSetViewModel(ITangdaoRouter router)
        {
            ConnectionCommand = new TangdaoCommand(ExecuteAllDeviceConn);
            OpenDetailSetViewCommand = new TangdaoCommand<string>(ExecuteOpenDetailSet);
            Router = router;
            // 组由宿主类型自动归属，组键默认取本类类名，无需手写字符串
            _group = router.GroupOf(this);
            // 三页只注册进本组，不影响其它业务区
            _group.RegisterPage<SerialDeviceViewModel>();
            _group.RegisterPage<NetDeviceViewModel>();
            _group.RegisterPage<CaptureCardViewModel>();
            _group.RegisterPage<CameraViewModel>();
        }

        private void ExecuteOpenDetailSet(string navigateName)
        {
            TangdaoParameter tangdaoParameter = new TangdaoParameter();
            tangdaoParameter.Add("Name", "张三");
            _group.NavigateTo(navigateName, tangdaoParameter);
        }

        private void ExecuteAllDeviceConn()
        {
            // 通过中介者通知所有设备
            var newState = IsChecked = !IsChecked;
            MessageContext noticeContext = new MessageContext();
            noticeContext.CurrentState = newState;
            noticeContext.CurrentTime = DateTime.Now;
            TangdaoMessenger.Instance.NotifyObservers(noticeContext);
            _logger.WriteLocal($"全部状态已通知更改,通知时间{noticeContext.CurrentTime}");
        }

        public ICommand ConnectionCommand { get; set; }

        public ICommand OpenDetailSetViewCommand { get; set; }

        protected override void OnViewLoaded()
        {

            _group.LoadFirstPage();
        }
        protected override void OnClose()
        {
            base.OnClose();
        }
    }
}