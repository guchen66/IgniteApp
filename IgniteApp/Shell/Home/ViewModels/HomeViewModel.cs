using IgniteApp.Bases;
using IgniteApp.Common;
using IgniteApp.Extensions;
using IgniteApp.Infrastructure;
using IgniteApp.Interfaces;
using IgniteApp.Shell.Home.Models;
using IgniteShared.Attributes;
using IgniteShared.Globals.Local;
using IT.Tangdao.Framework.Abstractions.FileAccessor;
using IT.Tangdao.Framework.Abstractions.Loggers;
using IT.Tangdao.Framework.Common;
using IT.Tangdao.Framework.Extensions;
using Stylet;
using Stylet.Logging;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Documents;
using static System.Collections.Specialized.BitVector32;

namespace IgniteApp.Shell.Home.ViewModels
{
   // [ConfigSection("Tangdao")]
    public class HomeViewModel :  Conductor<IScreen>.Collection.OneActive
    {
        #region--属性--
        private BindableCollection<HomeMenuItem> _homeMenuItems;

        public BindableCollection<HomeMenuItem> HomeMenuItems
        {
            get => _homeMenuItems ?? (_homeMenuItems = new BindableCollection<HomeMenuItem>());
            set => SetAndNotify(ref _homeMenuItems, value);
        }

        private Screen _defaultScreen;

        public Screen DefaultScreen
        {
            get => _defaultScreen;
            set => SetAndNotify(ref _defaultScreen, value);
        }

        private ITangdaoLogger _logger = TangdaoLogger.Get(typeof(HomeViewModel));
        private IViewFactory _viewFactory;
        private IContentAccess _contentAccess;
        #endregion

        #region--.ctor--

        public HomeViewModel(IViewFactory viewFactory)
        {
            _viewFactory = viewFactory;
            _contentAccess = ServiceLocator.GetService<IContentAccess>();

            var responseResult = _contentAccess.Default
                .Read(NavigationSettings.UnityConfigPath)
                .AsConfig()
                .SelectSection(NavigationSettings.PrimaryMenuSection)
                .ToList(kv => new HomeMenuItem()
            {
                Title = kv.Key,
                ViewModelName = kv.Value,
            });
            HomeMenuItems = new BindableCollection<HomeMenuItem>(responseResult);
        }

        #endregion

        #region--方法--

        /// <summary>
        /// 重写 ActivateItem：确保 HomeViewModel 自身先被 Activate，
        /// 否则 ChangeActiveItem 内会因 this.IsActive=False 对子页走 TryDeactivate 而非 TryActivate，
        /// 导致子页 ScreenState 永远是 Deactivated，OnDeactivate 被状态去重跳过
        /// </summary>
        //public override void ActivateItem(IScreen item)
        //{
        //    if (!this.IsActive)
        //    {
        //        ((Stylet.IScreenState)this).Activate();
        //    }
        //    base.ActivateItem(item);
        //}

        
        protected override void OnViewLoaded()
        {
            ScreenExtensions.TryActivate(this);
        }
        /// <summary>
        /// 导航到具体页面
        /// </summary>
        /// <param name="viewModelName"></param>
        public void ExecuteNavigatToView(string viewModelName)
        {
            var dicts = HomeMenuItems.ToDictionary(obj => obj.ViewModelName, obj => obj.ViewModel);
            if (dicts.TryGetValue(viewModelName, out IScreen screen))
            {
                ActivateItem(screen ?? (screen = _viewFactory.CreateViewModel(viewModelName)));
            }
        }

        /// <summary>
        /// 默认打开首页
        /// </summary>
        /// <param name="screen"></param>
        public void ExecuteLoad(Screen screen)
        {
            ActivateItem(screen ?? (screen = _viewFactory.DefaultViewModel()));
        }

        #endregion

        public void PlcData_Changed(object sender, PropertyChangedEventArgs e)
        {
            Execute.OnUIThread(() => { });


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