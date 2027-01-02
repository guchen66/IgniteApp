using IgniteApp.Bases;
using IT.Tangdao.Framework.Commands;
using IT.Tangdao.Framework.Markup;
using Stylet;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace IgniteApp.Shell.Set.ViewModels
{
    public class SerialDeviceViewModel: RouteViewModelBase
    {
        public ICommand RefreshPortsCommand { get; set; }

        public SerialDeviceViewModel()
        {
            RefreshPortsCommand = new TangdaoCommand(ExecuteRefreshPorts);
        }

        private void ExecuteRefreshPorts()
        {
            string[] ports = SerialPort.GetPortNames();
            OptionItemsSourceExtension.OptionsPool["COMS"] = ports;
        }
    }
}
