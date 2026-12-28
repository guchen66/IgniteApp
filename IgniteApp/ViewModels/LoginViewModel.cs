using IgniteAdmin.Managers.Login;
using IgniteApp.Assets.Themes;
using IgniteApp.Bases;
using IgniteApp.Events;
using IgniteApp.Infrastructure;
using IgniteApp.Interfaces;
using IgniteShared.Delegates;
using IgniteShared.Dtos;
using IgniteShared.Enums;
using IgniteShared.Globals.Local;
using IT.Tangdao.Framework.Abstractions;using IT.Tangdao.Abstractions;
using IT.Tangdao.Abstractions.FileAccessor;
using IT.Tangdao.Abstractions.Loggers;
using IT.Tangdao.Framework.Attributes;using IT.Tangdao.Attributes;
using IT.Tangdao.Framework.Commands;using IT.Tangdao.Commands;
using IT.Tangdao.Enums;
using IT.Tangdao.Framework.Extensions;using IT.Tangdao.Extensions;
using IT.Tangdao.Paths;
using IT.Tangdao.Serializers;
using IT.Tangdao.Framework.Threading;using IT.Tangdao.Threading;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Xml.Linq;
using MessageBox = HandyControl.Controls.MessageBox;
using Path = System.IO.Path;
using Window = System.Windows.Window;

namespace IgniteApp.ViewModels
{
    public class LoginViewModel : ViewModelBase, IHandle<CloseRegisterEvent>, ITangdaoMessage
    {
        #region--字段--

        private INavigationService _navigationService;
        private readonly IWindowManager _windowManager;
        private readonly IEventAggregator _eventAggregator;
        private static readonly ITangdaoLogger Logger = TangdaoLogger.Get(typeof(LoginViewModel));
        public ICommand RegisterCommand { get; set; }
        #endregion

        #region--属性--

        private LoginDto _loginDto;

        public LoginDto LoginDto
        {
            get => _loginDto ?? (_loginDto = new LoginDto());
            set => SetAndNotify(ref _loginDto, value);
        }

        #endregion

        #region--ctor--

        public Action<LoginDto> Changed { get; set; }
        public LoginViewModel(INavigationService navigationService, IEventAggregator eventAggregator)
        {
            _windowManager = ServiceLocator.GetService<IWindowManager>();
            _navigationService = navigationService;
            _eventAggregator = eventAggregator;
            _eventAggregator.Subscribe(this);
            RegisterCommand = MinidaoCommand.Create(ExecuteRegister);
        }

        public ICommand LoginCommand { get; set; }
        #endregion

        #region--方法--

        public void ExecuteLogin(Window win)
        {
            // 1、Cache目录有缓存，使用缓存登录，2、Cache无缓存，使用新的账号登录3、缓存的账号一定是我登录过的，4、UserInfo一定包含我登录的信息
            var cacheData = UserManager.SearchCache(LoginDto);
            UIAmbientContext.SetObject(LoginDto);          //线程上下文传输数据
            if (cacheData)
            {
                LoginDto.LoginTime = DateTime.Now;
                var foldPath = Path.Combine(IgniteInfoLocation.Cache, "LoginInfo.xml");
                TangdaoXmlConvert.SerializeXMLToFile(LoginDto, foldPath);

                // 同步更新 UserInfo.xml 中该用户的最后登录时间（老账号登录一次即可补上 LoginTime 节点）
                UserManager.UpdateLoginTime(LoginDto.UserName, LoginDto.LoginTime);

                win.DialogResult = true;
            }
            else
            {
                MessageBox.Error("账号未注册");
            }
        }

        public override void RequestClose(bool? dialogResult = null)
        {
            base.RequestClose(dialogResult);
        }

        /// <summary>
        /// 退出
        /// </summary>
        public void ExecuteCancel()
        {
             Application.Current.Shutdown();
        }

        /// <summary>
        /// 记住密码
        /// </summary>
        public async void ExecuteRememberPwd()
        {
            bool isAdmin = RoleSelectors.DetermineIfAdmin(LoginDto.UserName);
            var roleSelector = RoleSelectors.GetRoleSelector(isAdmin).Invoke(RoleType.管理员, RoleType.普通用户);
            LoginDto.Role = roleSelector;
            LoginDto.IsAdmin = isAdmin;
        }

        /// <summary>
        /// 初始化的时候检查本地是否有保存的密码
        /// </summary>
        protected override void OnActivate()
        {
            base.OnActivate();
            try
            {
                var foldPath = Path.Combine(IgniteInfoLocation.Cache, "LoginInfo.xml");

                // 读取缓存文件，LoginInfo.xml 只有一条记录，根元素 LoginDto 解析后作为对象的一个属性保留。
                // 空文件或非结构化内容不具备树能力，LoadTree 直接返回失败，视为没有缓存
                var cache = ContentAccess.Reader.LoadTree(foldPath);
                if (!cache.IsSuccess || cache.Data == null)
                {
                    LoginDto = null;
                    return;
                }
                var isRememberNodes = cache.Data.Nodes("$.LoginDto.IsRemember");
                var isRememberValue = isRememberNodes.IsSuccess && isRememberNodes.Data != null && isRememberNodes.Data.Count > 0
                    ? (isRememberNodes.Data[0].Value ?? string.Empty)
                    : string.Empty;
                _ = isRememberValue.TryToBool(out var value);
                if (value)
                {
                    var cached = cache.Data.SelectNode<LoginDto>("$.LoginDto");
                    LoginDto = cached.IsSuccess ? cached.Data : null;
                }
                else
                    LoginDto = null;
            }
            catch (Exception ex)
            {
                Logger.WriteLocal(ex.ToString());
            }
        }
       
        private void ExecuteRegister()
        {
            _navigationService.NavigateToRegister();
            // RequestClose();
        }

        public void Handle(CloseRegisterEvent closeRegister)
        {
            LoginDto.UserName = closeRegister.Name;
            LoginDto.Password = closeRegister.Pwd;
            //在这里关闭注册窗口
            // tangdaoParameter.ExecuteCommand<bool?>("Close", null);
        }

        public void DragMove()
        {
            Application.Current.Windows.OfType<Window>()
                       .SingleOrDefault(w => w.IsActive)?.DragMove();
        }

        public void Response(ITangdaoRequest request)
        {
        }

        #endregion
    }

    public class TestStudent
    {
        public int Id { get; set; }

        internal List<TestStudent> ConvertList()
        {
            List<TestStudent> testStudents = new List<TestStudent>();

            testStudents.Add(this);
            return testStudents;
        }

        public static Func<TSource, TTarget> CreateMap<TSource, TTarget>()
        {
            var p = System.Linq.Expressions.Expression.Parameter(typeof(TSource), "instance");
            var body = System.Linq.Expressions.Expression.MemberInit(System.Linq.Expressions.Expression.New(typeof(TTarget)), typeof(TTarget).GetProperties().Select(d => System.Linq.Expressions.Expression.Bind(d, System.Linq.Expressions.Expression.Property(p, d.Name))));
            return System.Linq.Expressions.Expression.Lambda<Func<TSource, TTarget>>(body, p).Compile();
        }
    }
}