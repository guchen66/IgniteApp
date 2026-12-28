using IgniteApp.Bases;
using IgniteApp.Interfaces;
using IgniteShared.Attributes;
using IT.Tangdao.Abstractions.FileAccessor;
using IT.Tangdao.Framework.Extensions;using IT.Tangdao.Extensions;
using IT.Tangdao.Framework.Infrastructure;using IT.Tangdao.Infrastructure;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Shapes;

namespace IgniteApp.Infrastructure
{
    /// <summary>
    /// 导航契约自检：启动时校验「配置字符串 → IViewFactory 方法 → ViewModel 类型」链路的完整性。
    /// 任何一个环节断裂，都在启动阶段抛出，而不是运行期变成空白页面或 _404。
    /// <para>
    /// 数据源约定：
    /// 二级菜单 → App.config 的 DictionarySectionHandler 节，格式 "显示名;工厂方法名"；
    /// 一级菜单 → unity.config 的 TangdaoMenuSection 节，键为标题、值为工厂方法名。
    /// 两者的节名与文件路径统一取自 <see cref="NavigationSettings"/>，本类不保存任何字面量。
    /// </para>
    /// </summary>
    public static class NavigationKernal
    {
        /// <summary>
        /// 执行导航契约自检。配置项由 <see cref="NavigationSettings"/> 统一提供。
        /// </summary>
        /// <param name="assembly">待扫描的程序集，通常为 <c>typeof(Bootstrapper).Assembly</c>。</param>
        /// <exception cref="ArgumentNullException"><paramref name="assembly"/> 为 null。</exception>
        /// <exception cref="InvalidOperationException">自检未通过时抛出，消息内含全部问题项。</exception>
        public static void Run(Assembly assembly)
        {
            if (assembly == null)
            {
                throw new ArgumentNullException("assembly");
            }

            var problems = new List<string>();

            // IViewFactory 的方法名集合，即运行期唯一可达的导航白名单
            var factoryMethods = typeof(IViewFactory)
                .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Select(m => m.Name)
                .ToList();

            var navigatTypes = GetNavigatTypes(assembly);
            if (navigatTypes.Count == 0)
            {
                problems.Add("未扫描到任何 NavigatViewModel 子类，请确认程序集是否正确");
            }

            foreach (var type in navigatTypes)
            {
                CheckNavigatType(type, factoryMethods, problems);
            }

            // 规则 5：一级菜单独立走 unity.config，与二级菜单数据源分离
            CheckPrimaryMenu(factoryMethods, problems);

            if (problems.Count > 0)
            {
                var detail = string.Join(
                    Environment.NewLine,
                    problems.Select((p, i) => string.Format("  {0}. {1}", i + 1, p)));

                throw new InvalidOperationException(string.Format(
                    "导航配置自检未通过（{0} 项）：{1}{2}", problems.Count, Environment.NewLine, detail));
            }
        }

        #region 自检规则

        /// <summary>
        /// 校验单个导航容器类型对应的二级菜单配置（规则 1 ~ 规则 4）。
        /// </summary>
        /// <param name="type">待校验的 ViewModel 类型。</param>
        /// <param name="factoryMethods">IViewFactory 的方法名白名单。</param>
        /// <param name="problems">问题收集列表。</param>
        private static void CheckNavigatType(Type type, List<string> factoryMethods, List<string> problems)
        {
            var section = type.GetCustomAttribute<ConfigSectionAttribute>()?.SectionName;

            // 规则 1：继承导航容器必须声明配置节（抓「白继承」）
            if (string.IsNullOrWhiteSpace(section))
            {
                problems.Add(string.Format(
                    "{0}：继承 NavigatViewModel 但未声明 [ConfigSection]，二级导航永远不会工作；若不需要二级导航请改为继承 Screen",
                    type.Name));
                return;
            }

            var pairs = ReadAppSection(section);

            // 规则 2：配置节必须真实存在且非空（抓「忘了配」）
            if (pairs.Count == 0)
            {
                problems.Add(string.Format(
                    "{0}：配置节 <{1}> 不存在或为空",
                    type.Name, section));
                return;
            }

            foreach (var kv in pairs)
            {
                var parts = (kv.Value ?? string.Empty).Split(';');
                var methodName = parts.Length > 1 ? parts[1].Trim() : null;

                // 规则 3：每一项必须带工厂方法名（抓「配方1」这类裸值）
                if (string.IsNullOrWhiteSpace(methodName))
                {
                    problems.Add(string.Format(
                        "{0}：配置节 <{1}> 中 key={2} 的值 \"{3}\" 缺少工厂方法名，格式应为 \"显示名;工厂方法名\"",
                        type.Name, section, kv.Key, kv.Value));
                    continue;
                }

                // 规则 4：方法名必须命中 IViewFactory（抓「拼错名字」或「漏加接口方法」）
                if (!factoryMethods.Contains(methodName))
                {
                    problems.Add(string.Format(
                        "{0}：配置节 <{1}> 中 key={2} 引用的工厂方法 \"{3}\" 在 IViewFactory 上不存在",
                        type.Name, section, kv.Key, methodName));
                }
            }
        }

        /// <summary>
        /// 校验一级菜单：数据源固定为 unity.config，节名取 <see cref="NavigationSettings.PrimaryMenuSection"/>。
        /// </summary>
        /// <param name="factoryMethods">IViewFactory 的方法名白名单。</param>
        /// <param name="problems">问题收集列表。</param>
        private static void CheckPrimaryMenu(List<string> factoryMethods, List<string> problems)
        {
            var section = NavigationSettings.PrimaryMenuSection;

            var pairs = ReadUnitySection(section);
            if (pairs.Count == 0)
            {
                problems.Add(string.Format(
                    "一级菜单：{0} 中 <{1}> 为空，启动后没有任何导航入口",
                    NavigationSettings.UnityConfigFile, section));
                return;
            }

            foreach (var kv in pairs)
            {
                var methodName = (kv.Value ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(methodName))
                {
                    problems.Add(string.Format("一级菜单：标题 \"{0}\" 缺少工厂方法名", kv.Key));
                    continue;
                }

                if (!factoryMethods.Contains(methodName))
                {
                    problems.Add(string.Format(
                        "一级菜单：标题 \"{0}\" 引用的工厂方法 \"{1}\" 在 IViewFactory 上不存在",
                        kv.Key, methodName));
                }
            }
        }

        #endregion

        #region 类型扫描

        /// <summary>
        /// 获取程序集中所有继承 <see cref="NavigatViewModel"/> 且非抽象的类型，按全名排序。
        /// </summary>
        /// <param name="assembly">待扫描的程序集。</param>
        /// <returns>导航容器类型列表；类型加载失败时返回能够加载到的部分。</returns>
        private static List<Type> GetNavigatTypes(Assembly assembly)
        {
            try
            {
                return FilterNavigatTypes(assembly.GetTypes());
            }
            catch (ReflectionTypeLoadException ex)
            {
                // 部分类型加载失败不影响主流程，取能加载到的
                return FilterNavigatTypes(ex.Types);
            }
        }

        /// <summary>
        /// 从类型序列中筛出可实例化的导航容器类型。
        /// </summary>
        /// <param name="types">待筛选的类型序列，允许含 null 项。</param>
        /// <returns>按全名排序的导航容器类型列表。</returns>
        private static List<Type> FilterNavigatTypes(IEnumerable<Type> types)
        {
            return types
                .Where(t => t != null)
                .Where(t => typeof(NavigatViewModel).IsAssignableFrom(t) && !t.IsAbstract)
                .OrderBy(t => t.FullName, StringComparer.Ordinal)
                .ToList();
        }

        #endregion

        #region 配置读取

        /// <summary>
        /// 读取 App.config 中的 DictionarySectionHandler 节，供二级菜单校验使用。
        /// </summary>
        /// <param name="section">节名。</param>
        /// <returns>键值对集合；节不存在或为空时返回空集合。</returns>
        private static Dictionary<string, string> ReadAppSection(string section)
        {
            var result = new Dictionary<string, string>();
            if (string.IsNullOrWhiteSpace(section))
            {
                return result;
            }

            try
            {
                // MenuConfiguration 节为 DictionarySectionHandler，取回来是 IDictionary：
                // 键=序号，值="显示名;工厂方法名"
                var table = ConfigurationManager.GetSection(section) as IDictionary;
                if (table == null)
                {
                    return result;
                }

                foreach (DictionaryEntry entry in table)
                {
                    var key = Convert.ToString(entry.Key);
                    if (string.IsNullOrEmpty(key))
                    {
                        continue;
                    }

                    result[key] = Convert.ToString(entry.Value);
                }
            }
            catch (InvalidCastException)
            {
                // 节存在但非 DictionarySectionHandler 类型，视为不可用
            }
            return result;
        }

        /// <summary>
        /// 读取 unity.config 中的一级菜单节，路径与节名均取自 <see cref="NavigationSettings"/>。
        /// </summary>
        /// <param name="section">节名。</param>
        /// <returns>键值对集合，保持配置中的书写顺序；文件不存在、节不存在或为空时返回空集合。</returns>
        internal static List<KeyValuePair<string, string>> ReadUnitySection(string section)
        {
            var pairs = new List<KeyValuePair<string, string>>();
            if (string.IsNullOrWhiteSpace(section))
            {
                return pairs;
            }

            var path = NavigationSettings.UnityConfigPath;
            if (!File.Exists(path))
            {
                return pairs;
            }
            var content = ContentAccess.Reader.LoadTree(path);
            if (!content.IsSuccess || content.Data == null)
            {
                // 文件为空或 XML 结构不合法时视为没有导航配置
                return pairs;
            }

            // unity.config 的 add 节点把 title/value 写成 XML 属性；真实层级是
            // <configuration><节名><menus><add .../></menus></节名></configuration>，
            // 也存在把 add 直接写在节下的配置，中间层不固定，故从节节点向下递归取全部 add
            var sections = content.Data.Nodes("configuration." + section);
            if (!sections.IsSuccess || sections.Data == null)
            {
                return pairs;
            }

            // Descendants 会抹平「同名元素合并成数组、只剩一个时退化为单个对象」的差异，
            // 但数组容器与元素同名，需用 DescendantElements 排除容器后才是真正的条目
            const string addNodeName = "add";
            var adds = sections.Data
                .SelectMany(sectionNode => sectionNode.DescendantElements(addNodeName));

            foreach (var add in adds)
            {
                // title/value 是 XML 属性，统一模型里写作 @title/@value，这里按不带前缀的属性名取值
                var title = add.Attribute("title");
                var value = add.Attribute("value");
                if (string.IsNullOrWhiteSpace(title) || value == null)
                {
                    continue;
                }

                pairs.Add(new KeyValuePair<string, string>(title, value));
            }

            return pairs;
        }

        #endregion
    }
}
