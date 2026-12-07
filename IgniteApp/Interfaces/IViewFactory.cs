using IgniteApp.Shell.Home.ViewModels;
using IgniteApp.Shell.Maintion.ViewModels;
using IgniteApp.Shell.Monitor.ViewModels;
using IgniteApp.Shell.ProcessParame.ViewModels;
using IgniteApp.Shell.Recipe.ViewModels;
using IgniteApp.Shell.Set.ViewModels;
using Stylet;
using System;
using System.Collections.Concurrent;
using System.Reflection;

namespace IgniteApp.Interfaces
{
    public interface IViewFactory
    {
        #region--主页--

        DefaultViewModel DefaultViewModel();

        #endregion

        #region--用户--

        UserInfoViewModel UserInfoViewModel();

        #endregion

        #region--设置--

        SetViewModel SetViewModel();

        ProcessViewModel ProcessViewModel();

        AxisArgsViewModel AxisArgsViewModel();

        SystemSetViewModel SystemSetViewModel();

        #endregion

        #region--维护--

        MaintainViewModel MaintionViewModel();

        ResistiveViewModel ResistiveViewModel();

        PressureViewModel PressureViewModel();

        LightViewModel LightViewModel();

        ElectViewModel ElectViewModel();

        TempAndHumViewModel TempAndHumViewModel();

        #endregion

        #region--监控--

        MonitorViewModel MonitorViewModel();

        IOMonViewModel IOMonViewModel();

        AxisMonViewModel AxisMonViewModel();

        PlcMonViewModel PlcMonViewModel();

        ReportViewModel ReportViewModel();

        #endregion

        #region--配方--

        RecipeViewModel RecipeViewModel();

        #endregion

        #region--参数--

        ParameBaseViewModel ParameBaseViewModel();

        LoadCalibrationViewModel LoadCalibrationViewModel();

        UnLoadCalibrationViewModel UnLoadCalibrationViewModel();

        AccuracyOffsetViewModel AccuracyOffsetViewModel();

        TeachingViewModel TeachingViewModel();

        #endregion

        _404ViewModel _404ViewModel();
    }

    /// <summary>
    /// IViewFactory 扩展方法
    /// </summary>
    public static class ViewFactoryExtension
    {
        /// <summary>
        /// 委托缓存：key = IViewFactory 方法名, value = 强类型委托
        /// ConcurrentDictionary.GetOrAdd 内部已做线程同步，无需额外 lock
        /// </summary>
        private static readonly ConcurrentDictionary<string, Func<IViewFactory, IScreen>> _funcCache
            = new ConcurrentDictionary<string, Func<IViewFactory, IScreen>>();

        /// <summary>
        /// 根据 ViewModel 名称路由到对应的工厂方法
        /// 首次路由某方法时反射构建委托并缓存，后续直接字典查找 + 委托调用
        /// </summary>
        /// <param name="viewFactory">Stylet ToAbstractFactory 生成的 IViewFactory 代理</param>
        /// <param name="viewModelName">方法名，例如 "DefaultViewModel"、"SetViewModel"</param>
        /// <returns>IScreen 实例，找不到方法时返回 404</returns>
        public static IScreen CreateViewModel(this IViewFactory viewFactory, string viewModelName)
        {
            // GetOrAdd 内部已保证并发安全：最终只有一个结果被存入字典
            // 工厂函数 BuildDelegate 可能被并发调用多次，但它是纯函数、无副作用、成本极低
            var func = _funcCache.GetOrAdd(viewModelName, BuildDelegate);

            // func 为 null 表示方法不存在（BuildDelegate 用 null 做了缓存标记）
            return func != null ? func(viewFactory) : viewFactory._404ViewModel();
        }

        /// <summary>
        /// 将 IViewFactory 接口方法转为强类型委托
        /// 找不到方法或返回类型不匹配时返回 null（作为缓存标记）
        /// </summary>
        private static Func<IViewFactory, IScreen> BuildDelegate(string methodName)
        {
            var methodInfo = typeof(IViewFactory).GetMethod(
                methodName,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly,
                null,
                Type.EmptyTypes,
                null);
 
            if (methodInfo == null || !typeof(IScreen).IsAssignableFrom(methodInfo.ReturnType))
            {
                return null;
            }

            // Delegate.CreateDelegate 挂在接口方法元数据上
            // 运行时 CLR 正确虚分派到 Stylet 生成的代理实现
            return (Func<IViewFactory, IScreen>)Delegate.CreateDelegate(
                typeof(Func<IViewFactory, IScreen>),
                methodInfo);
        }
    }
}