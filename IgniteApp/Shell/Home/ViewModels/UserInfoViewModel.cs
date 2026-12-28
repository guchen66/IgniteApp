using HandyControl.Controls;
using IgniteApp.Bases;
using IgniteApp.Infrastructure;
using IgniteShared.Dtos;
using IgniteShared.Enums;
using IgniteShared.Globals.Local;
using IT.Tangdao.Abstractions.FileAccessor;
using IT.Tangdao.Abstractions.Loggers;
using IT.Tangdao.Abstractions.Results;
using IT.Tangdao.Framework.Attributes;using IT.Tangdao.Attributes;
using IT.Tangdao.Framework.Commands;using IT.Tangdao.Commands;
using IT.Tangdao.DaoTasks;
using IT.Tangdao.Enums;
using IT.Tangdao.Framework.Extensions;using IT.Tangdao.Extensions;
using IT.Tangdao.Framework.Infrastructure;using IT.Tangdao.Infrastructure;
using Stylet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;
using System.Xml.Linq;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;

namespace IgniteApp.Shell.Home.ViewModels
{
    public class UserInfoViewModel : ViewModelBase
    {
        private BindableCollection<LoginDto> _loginInfos;

        public BindableCollection<LoginDto> LoginInfos
        {
            get => _loginInfos;
            set => SetAndNotify(ref _loginInfos, value);
        }

        private BindableCollection<LoginDto> _fakeloginInfos;

        public BindableCollection<LoginDto> FakeLoginInfos
        {
            get => _fakeloginInfos;
            set => SetAndNotify(ref _fakeloginInfos, value);
        }

        private string _password;

        public string Password
        {
            get => _password;
            set => SetAndNotify(ref _password, value);
        }

        private bool _isEnabled;

        public bool IsEnabled
        {
            get => _isEnabled;
            set => SetAndNotify(ref _isEnabled, value);
        }

        private Brush _textColor = Brushes.Red; //new SolidColorBrush(Colors.Red);

        public Brush TextColor
        {
            get => _textColor;
            set => SetAndNotify(ref _textColor, value);
        }

        private string _text;
        [StringHandler(StringHandlerOption.Trim | StringHandlerOption.ToUpper)]
        public string Text
        {
            get => _text;
            set => SetAndNotify(ref _text, value);
        }

        public IWindowManager windowManager;
        public ICommand UnlockCommand { get; set; }
        public ICommand GetCellInfoCommand { get; set; }
        public ICommand GetIlistCellInfoCommand { get; set; }
        private readonly ITangdaoLogger Logger = TangdaoLogger.Get(typeof(UserInfoViewModel));

        public UserInfoViewModel(IWindowManager windowManager)
        {
            this.windowManager = windowManager;
            UnlockCommand = new TangdaoCommand<string>(ExecuteUnlock);
            GetCellInfoCommand = new TangdaoCommand<DataGridCellInfo>(ExecuteGetCellInfo);
            GetIlistCellInfoCommand = new TangdaoCommand<IList<DataGridCellInfo>>(ExecuteIListGetCellInfo);
            ShowUserInfo();
            Text = " hello ";
        }

        private void ExecuteGetCellInfo(DataGridCellInfo info)
        {
        }

        private void ExecuteIListGetCellInfo(IList<DataGridCellInfo> info)
        {
            Dictionary<string, string> dict = new Dictionary<string, string>();
            // dict.Select()
        }

        public void ShowUserInfo()
        {
            ObservableCollection<int> sss = new ObservableCollection<int>();

            var userInfoPath = Path.Combine(IgniteInfoLocation.User, "UserInfo.xml");
            var loginList = ReadLogins(userInfoPath);
            LoginInfos = new BindableCollection<LoginDto>(loginList);

            var tangdaoDataFaker = new TangdaoDataFaker<LoginDto>();
            var lists = tangdaoDataFaker.Build(200);
            FakeLoginInfos = new BindableCollection<LoginDto>(lists);
            // NotifyCollectionChangedEventArgs notifyCollectionChangedEventArgs = new NotifyCollectionChangedEventArgs();
        }

        /// <summary>
        /// 读取 UserInfo.xml 中的登录账号集合。
        /// 多个 Login 节点被解析成数组、只剩一个节点时退化为对象，节点视图由 Elements 统一平展。
        /// </summary>
        /// <param name="userInfoPath">UserInfo.xml 的完整路径。</param>
        /// <returns>登录账号集合；文件为空、缺失或结构不符时返回空集合。</returns>
        private static List<LoginDto> ReadLogins(string userInfoPath)
        {
            var loginList = new List<LoginDto>();

            // 空文件或非结构化内容不具备树能力，LoadTree 直接返回失败，LoginInfos 保持空集合
            var result = ContentAccess.Reader.LoadTree(userInfoPath);
            if (!result.IsSuccess || result.Data == null)
            {
                return loginList;
            }

            // Role 由 UserName 的 setter 按内置规则重置，XML 属性 Id 业务上未使用，
            // 因此只映射业务真正使用的字段，再组装成 LoginDto
            const string path = "$.UserInfo.Login";
            var rows = new List<UserInfoRow>();

            // Elements 一次抹平「数组 / 单个对象」两种形态，不必再先试集合映射、失败再退单对象映射
            var nodes = result.Data.Nodes(path);
            if (nodes.IsSuccess && nodes.Data != null)
            {
                rows.AddRange(nodes.Data.SelectMany(node => node.Elements()).Select(ToUserInfoRow));
            }

            foreach (var row in rows)
            {
                if (row == null)
                {
                    continue;
                }

                var login = new LoginDto();
                // UserName 的 setter 会按内置规则重置 Role/IsAdmin，故 Role/IsAdmin 在其后按文件值写回
                login.UserName = row.UserName;
                login.Password = row.Password;
                login.IP = row.IP;

                bool isAdmin;
                if (bool.TryParse(row.IsAdmin, out isAdmin))
                {
                    login.IsAdmin = isAdmin;
                }

                DateTime loginTime;
                if (DateTime.TryParse(row.LoginTime, out loginTime))
                {
                    login.LoginTime = loginTime;
                }

                loginList.Add(login);
            }

            return loginList;
        }

        /// <summary>
        /// 把 Login 元素节点映射成 <see cref="UserInfoRow"/>。
        /// </summary>
        /// <param name="node">Login 元素节点。</param>
        /// <returns>字段全部按文本读取的行对象。</returns>
        private static UserInfoRow ToUserInfoRow(IContentNode node)
        {
            return new UserInfoRow
            {
                UserName = node.ChildText("UserName"),
                Password = node.ChildText("Password"),
                IP = node.ChildText("IP"),
                IsAdmin = node.ChildText("IsAdmin"),
                LoginTime = node.ChildText("LoginTime"),
            };
        }

        public void GenerateReport()
        {
            List<LoginDto> loginDtos = new List<LoginDto>();
            loginDtos.Where(x => x.IP == "1");
            loginDtos.FirstOrDefault(x => x.IP == "");
        }

        private void ExecuteUnlock(string name)
        {
            //var uri = PackUriProvider.UriParses;
            //if (Password == "123")
            //{
            //    IsEnabled = true;
            //}
            //else
            //{
            //    MessageBox.Error($"密码:{Password}错误");
            //}
        }

        protected override void OnViewLoaded()
        {
            base.OnViewLoaded();
        }

        protected override void OnClose()
        {
            base.OnClose();
            IsEnabled = false;
            //Text = null;
        }

        protected override void OnDeactivate()
        {
            base.OnDeactivate();
        }
    }

    /// <summary>
    /// UserInfo.xml 中 Login 节点的强类型载体。
    /// 字段全部用字符串接收，避免 XML 文本（如 "True"、日期文本）在映射阶段抛异常；
    /// XML 属性 Id（JSON 中表现为 @Id）不参与映射，业务上也未使用。
    /// </summary>
    public class UserInfoRow
    {
        public string UserName { get; set; }

        public string Password { get; set; }

        public string IsAdmin { get; set; }

        public string IP { get; set; }

        public string LoginTime { get; set; }
    }

    public class Animal
    {
    }

    public class Dog : Animal
    {
    }
}