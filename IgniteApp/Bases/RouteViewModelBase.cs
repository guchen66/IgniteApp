using IT.Tangdao.Abstractions;
using IT.Tangdao.Framework.Abstractions.Navigation;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IgniteApp.Bases
{
    public class RouteViewModelBase : Screen, ITangdaoPage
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
