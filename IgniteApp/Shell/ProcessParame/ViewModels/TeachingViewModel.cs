using IT.Tangdao.Framework.Abstractions;using IT.Tangdao.Abstractions;
using IT.Tangdao.Framework.Abstractions.Navigation;

using IT.Tangdao.Framework.Extensions;using IT.Tangdao.Extensions;
using Stylet;
using StyletIoC;

namespace IgniteApp.Shell.ProcessParame.ViewModels
{
    public class TeachingViewModel : Screen
    {
        public ITangdaoRouter Router { get; set; }

        private readonly ITangdaoRouterGroup _group;

        /// <summary>
        /// 当前页面组门面。XAML 绑到此处（Group）。
        /// </summary>
        public ITangdaoRouterGroup Group => _group;

        public TeachingViewModel(ITangdaoRouter router)
        {
            Router = router;
            // 组由宿主类型自动归属，组键默认取本类类名，无需手写字符串
            _group = router.GroupOf(this);
            _group.RegisterPage<CO2TeachViewModel>();
            _group.RegisterPage<UVTeachViewModel>();
            _group.RegisterPage<IRTeachViewModel>();
        }

        public void OpenTeachView(string navigateName)
        {
            TangdaoParameter tangdaoParameter = new TangdaoParameter();
            tangdaoParameter.Add("Name", "张三");
            _group.NavigateTo(navigateName, tangdaoParameter);
        }

        protected override void OnViewLoaded()
        {
            base.OnViewLoaded();
            _group.LoadFirstPage();
        }
    }
}