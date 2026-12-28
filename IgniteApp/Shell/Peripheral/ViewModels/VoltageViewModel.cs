using IgniteApp.Bases;
using IT.Tangdao.Abstractions;
using IT.Tangdao.Framework.Abstractions;
using IT.Tangdao.Framework.Abstractions.Navigation;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IgniteApp.Shell.Peripheral.ViewModels
{
    public class VoltageViewModel : RouteViewModelBase
    {
        public new string PageTitle => DisplayName;

    }
}
