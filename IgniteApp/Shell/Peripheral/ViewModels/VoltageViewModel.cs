using IT.Tangdao.Framework.Abstractions;using IT.Tangdao.Abstractions;
using IT.Tangdao.Framework.Abstractions.Navigation;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IgniteApp.Shell.Peripheral.ViewModels
{
    public class VoltageViewModel : Screen,ITangdaoPage
    {
        public string PageTitle => DisplayName;

        public bool CanNavigateAway()
        {
            return true;
        }

        public void OnNavigatedFrom()
        {
            
        }

        public void OnNavigatedTo(ITangdaoParameter parameter = null)
        {
            
        }
    }
}
