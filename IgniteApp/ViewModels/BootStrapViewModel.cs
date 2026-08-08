using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IgniteApp.ViewModels
{
    internal class BootStrapViewModel : Screen
    {
        private object _currentViewModel;

        public object CurrentViewModel
        {
            get => _currentViewModel;
            set => SetAndNotify(ref _currentViewModel, value);
        }

        public BootStrapViewModel(LoginViewModel loginViewModel)
        {
            CurrentViewModel = loginViewModel;// new LoginViewModel(this);
        }

        public void GoToRegister()
        {
            // CurrentViewModel = new RegisterViewModel(this);
        }

        public void GoToLogin()
        {
            // CurrentViewModel = new LoginViewModel(this);
        }
    }
}