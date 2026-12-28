using IgniteApp.Extensions;
using IgniteApp.Infrastructure;
using IgniteApp.Interfaces;
using IgniteShared.Attributes;
using IgniteShared.Globals.Local;
using IT.Tangdao.Framework.Abstractions;using IT.Tangdao.Abstractions;
using IT.Tangdao.Abstractions.FileAccessor;
using IT.Tangdao.Framework.Extensions;using IT.Tangdao.Extensions;
using IT.Tangdao.Framework.Infrastructure;using IT.Tangdao.Infrastructure;
using Stylet;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

namespace IgniteApp.Bases
{
    /// <summary>
    /// 通用导航容器基类：保留 BindAndInvoke 触发方式 + 配置驱动路由 + 懒加载缓存
    /// 子类用 [ConfigSection("SectionName")] Attribute 标记配置来源，基类自动反射读取
    /// </summary>
    public abstract class NavigatViewModel : Conductor<IScreen>.Collection.OneActive, IAppConfigProvider
    {
        /// <summary>
        /// 子 ViewModel 工厂（子类构造函数注入）
        /// </summary>
        protected readonly IViewFactory _viewFactory;

        /// <summary>
        /// 懒加载缓存：key = IViewFactory 工厂方法名, value = IScreen 实例
        /// </summary>
        private readonly ConcurrentDictionary<string, IScreen> _screenCache = new ConcurrentDictionary<string, IScreen>();

        /// <summary>
        /// 配置 Section 名称，由 [ConfigSection] Attribute 自动填充
        /// 基类实现 IAppConfigProvider，子类无需再声明
        /// </summary>
        public string HandlerName { get; set; }

        protected NavigatViewModel(IViewFactory viewFactory)
        {
            _viewFactory = viewFactory;
            // 从类的 [ConfigSection] Attribute 反射读取配置 Section 名称
            // 没标记则为 null，子类需要自己处理配置加载
            HandlerName = GetType().GetCustomAttribute<ConfigSectionAttribute>()?.SectionName;
        }

        /// <summary>
        /// 从配置文件加载菜单列表
        /// 配置格式：key=序号（保证顺序稳定）, value=显示名;工厂方法名
        /// </summary>
        /// <param name="handlerName">配置 Section 名称</param>
        /// <param name="contentAccess">配置读取服务</param>
        /// <returns>有序菜单列表，每项 MenuName=显示名, Value=工厂方法名</returns>
        protected static IReadOnlyCollection<TangdaoMenuItem> LoadMenuFromConfig(string handlerName)
        {
            if (string.IsNullOrWhiteSpace(handlerName))
            {
                throw new InvalidOperationException("调用了 LoadMenuFromConfig，但 HandlerName 为空（未声明 [ConfigSection]）");
            }
            // 步骤 1：读配置原始数据（App.config 中该 Section 由 DictionarySectionHandler 提供 key/value）
            var raw = new List<KeyValuePair<string, string>>();
            var section = ConfigurationManager.GetSection(handlerName) as System.Collections.IDictionary;
            if (section != null)
            {
                foreach (System.Collections.DictionaryEntry entry in section)
                {
                    raw.Add(new KeyValuePair<string, string>(
                        entry.Key?.ToString(),
                        entry.Value?.ToString()));
                }
            }

            // 步骤 2：按 key 数字排序（DictionarySectionHandler 不保证遍历顺序）
            raw.Sort(CompareKeyNumeric);

            // 步骤 3：把 "显示名;工厂方法名" 解析成 TangdaoMenuItem
            var menuItems = raw.Select(kv =>
            {
                var parts = kv.Value.Split(';');
                return new TangdaoMenuItem
                {
                    MenuName = parts[0],
                    Value = parts.Length > 1 ? parts[1] : null
                };
            }).ToList();

            return menuItems;
        }

        /// <summary>
        /// 配置 key 比较器：数字 key 按数值比较，非数字 key 回退字典序
        /// </summary>
        private static int CompareKeyNumeric(KeyValuePair<string, string> a, KeyValuePair<string, string> b)
        {
            if (int.TryParse(a.Key, out var ai) && int.TryParse(b.Key, out var bi))
                return ai.CompareTo(bi);
            return string.Compare(a.Key, b.Key, StringComparison.Ordinal);
        }

        /// <summary>
        /// 根据菜单索引导航到子页面（保留 BindAndInvoke 触发方式）
        /// </summary>
        /// <param name="selectedIndex">当前选中索引</param>
        /// <param name="menuList">菜单列表，每项 Value 属性存工厂方法名</param>
        protected void NavigateByMenuIndex(int selectedIndex, IReadOnlyCollection<ITangdaoMenuItem> menuList)
        {
            if (selectedIndex < 0 || selectedIndex >= menuList.Count) return;
            var item = menuList.ElementAt(selectedIndex);
            ActivateItem(GetOrCreate(item.Value));
        }

        /// <summary>
        /// 懒加载创建子 ViewModel，已创建的实例复用
        /// </summary>
        /// <param name="factoryMethodName">IViewFactory 上的工厂方法名</param>
        /// <returns>IScreen 实例</returns>
        protected IScreen GetOrCreate(string factoryMethodName)
        {
            return _screenCache.GetOrAdd(factoryMethodName, name => _viewFactory.CreateViewModel(name));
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
