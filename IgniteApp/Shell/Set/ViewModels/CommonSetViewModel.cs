using IgniteApp.Assets.Themes;
using IgniteApp.Bases;
using IT.Tangdao.Framework.Commands;using IT.Tangdao.Commands;
using System.Windows.Input;

namespace IgniteApp.Shell.Set.ViewModels
{
    public class CommonSetViewModel : ViewModelBase
    {
        private string[] _languages;

        public string[] Languages
        {
            get => _languages;
            set => SetAndNotify(ref _languages, value);
        }

        private string _language;

        public string Language
        {
            get => _language;
            set => SetAndNotify(ref _language, value);
        }

        public ICommand SaveCommand {  get; set; }

        public CommonSetViewModel()
        {
            Languages = new string[] { "English", "汉语", };
            if (Properties.Settings.Default.IsChinese)
            {
                Language = Languages[1];
            }
            else
            {
                Language = Languages[0];
            }
            SaveCommand = new TangdaoCommand(SaveLanguage);

        }

        public void SaveLanguage()
        {
            // 1. 获取当前配置并取反（或赋新值）
            bool newLangState = !Properties.Settings.Default.IsChinese;
            LanguageProvider.Update(newLangState);
        }

        protected override void OnViewLoaded()
        {
           
            // 设置默认选中值
            base.OnViewLoaded();
        }
    }
}
