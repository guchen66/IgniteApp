using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IgniteShared.Attributes
{
    /// <summary>
    /// 标记 NavigatViewModel 子类对应的配置 Section 名称
    /// 基类构造函数通过反射自动读取，子类无需手动声明 HandlerName
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public class ConfigSectionAttribute : Attribute
    {
        /// <summary>
        /// 配置 Section 名称（App.config 或 unity.config 里的 section name）
        /// </summary>
        public string SectionName { get; }

        public ConfigSectionAttribute(string sectionName)
        {
            SectionName = sectionName;
        }
    }
}
