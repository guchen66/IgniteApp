using IgniteApp.Bases;
using IgniteApp.Shell.Set.Models;
using IT.Tangdao.Framework.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace IgniteApp.Shell.Set.ViewModels
{
    public class NetDeviceViewModel: RouteViewModelBase
    {
        private NetSetItem _netSetItem;

        public NetSetItem NetSetItem
        {
            get => _netSetItem;
            set => SetAndNotify(ref _netSetItem, value);
        }
        public ICommand ScanCommand {  get; set; }
        public ICommand PingCommand { get; set; }

        public ICommand TestCommand { get; set; }

        public NetDeviceViewModel()
        {
            ScanCommand = new TangdaoCommand(ExecuteScan);
            PingCommand = new TangdaoCommand(ExecutePing);
            TestCommand = new TangdaoCommand(ExecuteTest);
           
        }

        private void ExecuteScan()
        {

        }

        private void ExecutePing()
        {
           
        }

        private void ExecuteTest()
        {
           
        }
    }
}
