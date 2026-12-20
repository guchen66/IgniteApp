using System;
using System.Configuration;
using System.IO;

namespace IgniteApp.Infrastructure
{
    /// <summary>
    /// 导航配置的唯一出处。
    /// <para>
    /// 一级菜单节名、unity.config 文件名与绝对路径只在这里定义一次。
    /// HomeViewModel（读一级菜单）与 NavigationKernal（启动自检）必须共用本类，
    /// 禁止在调用方出现 "Tangdao" 这类字面量——一旦出现两份，就会出现
    /// 「自检校验 A 节、界面读 B 节」的双真相：改一边则误报，改另一边则漏报。
    /// </para>
    /// <para>
    /// 取值来源：App.config 的 appSettings 键，未配置时回落到内置默认值。
    /// appSettings 未命中不影响启动，默认值即当前工程的既有行为。
    /// </para>
    /// </summary>
    public static class NavigationSettings
    {
        #region 配置键名

        /// <summary>
        /// appSettings 中覆盖 unity.config 文件名的键。
        /// </summary>
        private const string UnityConfigFileKey = "Navigation.UnityConfigFile";

        /// <summary>
        /// appSettings 中覆盖一级菜单节名的键。
        /// </summary>
        private const string PrimaryMenuSectionKey = "Navigation.PrimaryMenuSection";

        #endregion

        #region 内置默认值（全局唯一字面量出处）

        /// <summary>
        /// unity.config 的默认文件名。
        /// </summary>
        private const string DefaultUnityConfigFile = "unity.config";

        /// <summary>
        /// 一级菜单的默认节名。
        /// </summary>
        private const string DefaultPrimaryMenuSection = "Tangdao";

        #endregion

        #region 公开属性

        /// <summary>
        /// 获取 unity.config 的文件名（不含目录部分）。
        /// </summary>
        public static string UnityConfigFile
        {
            get { return ReadSetting(UnityConfigFileKey, DefaultUnityConfigFile); }
        }

        /// <summary>
        /// 获取一级菜单的配置节名。
        /// </summary>
        public static string PrimaryMenuSection
        {
            get { return ReadSetting(PrimaryMenuSectionKey, DefaultPrimaryMenuSection); }
        }

        /// <summary>
        /// 获取 unity.config 的绝对路径。
        /// <para>
        /// 必须锚定 <c>AppDomain.CurrentDomain.BaseDirectory</c>：框架的 <c>Read</c> 按
        /// <c>Environment.CurrentDirectory</c> 解析相对路径，而启动期工作目录未必是程序目录，
        /// 传文件名会静默读到 bin\Debug 下的历史副本，表现为「节找不到、菜单为空、不报错」。
        /// </para>
        /// </summary>
        public static string UnityConfigPath
        {
            get
            {
                var file = UnityConfigFile;
                return Path.IsPathRooted(file)
                    ? file
                    : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, file);
            }
        }

        #endregion

        #region 私有方法

        /// <summary>
        /// 读取 appSettings 中的配置项，未配置或空白时返回默认值。
        /// </summary>
        /// <param name="key">appSettings 键名。</param>
        /// <param name="fallback">默认值。</param>
        /// <returns>最终生效的配置值，保证非空白。</returns>
        private static string ReadSetting(string key, string fallback)
        {
            // ConfigurationManager.AppSettings 内部已对配置节做缓存，逐次读取无额外 IO 开销，
            // 故不另设静态缓存，避免 TypeInitializationException 掩盖真实异常、也便于运行期刷新
            var value = ConfigurationManager.AppSettings[key];
            return string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
        }

        #endregion
    }
}
