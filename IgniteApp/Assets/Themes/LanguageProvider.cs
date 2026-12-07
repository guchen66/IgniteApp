using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace IgniteApp.Assets.Themes
{
    public class LanguageProvider
    {
        // 1. 专门负责程序启动时的初始化加载
        public static void Load()
        {
            bool isChinese = Properties.Settings.Default.IsChinese;
            ApplyLanguage(isChinese);
        }

        // 2. 专门负责运行时用户手动切换语言
        public static void Update(bool isChinese)
        {
            // 1. 更新内存中的配置
            Properties.Settings.Default.IsChinese = isChinese;

            // 2. 【关键】持久化保存到本地
            Properties.Settings.Default.Save();

            // 3. 应用新的语言资源
            ApplyLanguage(isChinese);
        }

        // 3. 私有方法：封装核心的资源字典替换逻辑（避免代码重复）
        private static void ApplyLanguage(bool isChinese)
        {
            // 1. 确定目标路径
            string langPath = isChinese ? "Assets/Themes/Language_zh.xaml" : "Assets/Themes/Language_en.xaml";

            // 2. 创建新的资源字典
            ResourceDictionary newLangDict = new ResourceDictionary
            {
                Source = new Uri(langPath, UriKind.Relative)
            };

            // 3. 移除旧的语言字典，添加新的语言字典
            var mergedDicts = Application.Current.Resources.MergedDictionaries;
            if (mergedDicts.Count > 0)
            {
                // 优化：精准移除，避免误删其他资源字典
                // 假设语言字典的 Source 包含 "Language_" 字符串
                var oldLangDict = mergedDicts.FirstOrDefault(d =>d.Source != null && d.Source.OriginalString.Contains("Language_"));

                if (oldLangDict != null)
                {
                    mergedDicts.Remove(oldLangDict);
                }
            }
            mergedDicts.Add(newLangDict);
        }
    }
}
