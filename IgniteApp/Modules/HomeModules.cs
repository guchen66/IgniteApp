using IgniteAdmin.Providers;
using IgniteAdmin.Workers;
using IgniteApp.Interfaces;
using IgniteApp.Shell.Aside.ViewModels;
using IgniteApp.Shell.Footer.ViewModels;
using IgniteApp.Shell.Home.ViewModels;
using IgniteApp.Shell.Peripheral.Models;
using IgniteApp.Shell.Peripheral.ViewModels;
using IgniteApp.Shell.Monitor.ViewModels;
using IgniteApp.Shell.ProcessParame.Services;
using IgniteApp.Shell.ProcessParame.ViewModels;
using IgniteApp.Shell.Recipe.ViewModels;
using IgniteApp.Shell.Set.ViewModels;
using IgniteApp.ViewModels;
using IgniteApp.Views;
using IgniteDevices.Connections;
using IgniteDevices.Connections.Interfaces;
using IgniteDevices.PLC.Services;
using IgniteDevices.TempAndHum;
using IT.Tangdao.Abstractions.Loggers;
using IT.Tangdao.Framework.Extensions;
using IT.Tangdao.Extensions;
using Stylet;
using StyletIoC;
using System;
using System.Data;
using System.Linq;
using System.Reflection;
using IContainer = StyletIoC.IContainer;
using IgniteDevices.CoolingWaters;

namespace IgniteApp.Modules
{
    public class HomeModules : StyletIoCModule
    {
        private static readonly ITangdaoLogger Logger = TangdaoLogger.Get(typeof(HomeModules));

        protected override void Load()
        {
            #region--硬件界面ViewModel--
            Bind<ElectViewModel>().ToSelf().InSingletonScope();
            Bind<LightViewModel>().ToSelf().InSingletonScope();
            Bind<ResistiveViewModel>().ToSelf().InSingletonScope();
            Bind<VoltageViewModel>().ToSelf().InSingletonScope();
            Bind<HardawreSetViewModel>().ToSelf().InSingletonScope();
            Bind<DefaultViewModel>().ToSelf().InSingletonScope();
            Bind<TempAndHumViewModel>().ToSelf().InSingletonScope();
            Bind<SetViewModel>().ToSelf().InSingletonScope();
            Bind<CoolingWaterViewModel>().ToSelf().InSingletonScope();
            Bind<CommonSetViewModel>().ToSelf().InSingletonScope();
            Bind<AccountSetViewModel>().ToSelf().InSingletonScope();
            Bind<AssistSetViewModel>().ToSelf().InSingletonScope();
            //HardawreSetViewModel
            #endregion

            #region--注册界面--
            Bind<LoginViewModel>().ToSelf().InSingletonScope();
            Bind<RegisterViewModel>().ToSelf().InSingletonScope();
            Bind<MainViewModel>().ToSelf().InSingletonScope();
            // 导航容器类（继承 NavigatViewModel，各持有独立的 HandlerName + _screenCache）
            Bind<HomeViewModel>().ToSelf().InSingletonScope();
            Bind<PeripheralViewModel>().ToSelf().InSingletonScope();
            Bind<MonitorViewModel>().ToSelf().InSingletonScope();
            Bind<RecipeViewModel>().ToSelf().InSingletonScope();
            Bind<ParameBaseViewModel>().ToSelf().InSingletonScope();
            #endregion

            #region--服务接口--
            Bind<IViewFactory>().ToAbstractFactory();
            #endregion

            #region--模拟硬件--
            Bind<IWaterCoolerService>().To<WaterCoolerService>().WithKey("Water1").InSingletonScope();
            Bind<IWaterCoolerService>().To<WaterCoolerService>().WithKey("Water2").InSingletonScope();
            #endregion
            Bind<INavigationService>().To<NavigationService<IContainer>>().InSingletonScope();
            Bind<IEventAggregator>().To<EventAggregator>().InSingletonScope();
            Bind<IAutoRun>().To<AutoRun>().InSingletonScope();
            Bind<IElectService>().To<ElectService>().InSingletonScope();
            

            //Bind<AsideViewModel>().ToSelf().InSingletonScope();
            Bind<UserInfoViewModel>().ToSelf().InSingletonScope();

            Bind<IPlcConfigService>().To<PlcConfigService>().InSingletonScope();
            Bind<TempAndHumClient>().ToSelf().InSingletonScope();
            Bind<ITaskController>().To<TaskController>().InSingletonScope();
            Bind<ITaskService>().To<TaskService>().InSingletonScope();
           

            //WorkstationBase
            // ① 碰类型

            var loaded = AppDomain.CurrentDomain.GetAssemblies()
                      .Select(a => a.GetName().Name)
                      .ToList();

            //  Assembly assembly= Assembly.GetExecutingAssembly();
            // Assembly.Load("IgniteAdmin");
            Bind<WorkstationBase>().ToAllImplementations(true, Assembly.Load("IgniteAdmin"));
            Bind<WorkstationManager>().ToSelf().InSingletonScope();
        }

        private IConnectionState GetConnectionObject(IContainer container)
        {
            var context = container.Get<ConnectionContext>();
            if (context.ConnectionResult.Message.Contains("串口"))
            {
                return context.ConnectionStates.OfType<SerialState>().First();
            }
            else
            {
                return context.ConnectionStates.OfType<TcpState>().First();
            }
        }
    }

    //public class ConnectionContextRegistration : IRegistration
    //{
    //    private readonly Func<IRegistrationContext, object> _generator;

    //    public RuntimeTypeHandle TypeHandle => typeof(ConnectionContext).TypeHandle;

    //    public ConnectionContextRegistration(IPlcConfigService configService)
    //    {
    //        var config = configService.GetConfig();
    //        var context = new ConnectionContext(config);
    //        context.Connect(); // 立即连接

    //        // 固定返回已连接的实例
    //        _generator = _ => context;
    //    }

    //    public Func<IRegistrationContext, object> GetGenerator() => _generator;

    //    public Expression GetInstanceExpression(ParameterExpression registrationContext)
    //    {
    //        return Expression.Constant(_generator(null));
    //    }
    //}
}