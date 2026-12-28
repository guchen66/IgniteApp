using IT.Tangdao;
using AutoMapper;
using IgniteAdmin.Providers;
using IgniteApp.Dialogs.ViewModels;
using IgniteApp.Interfaces;
using IgniteApp.Shell.Peripheral.ViewModels;
using IgniteApp.Shell.ProcessParame.ViewModels;
using IgniteApp.ViewModels;
using IgniteShared.Globals.Local;
using IT.Tangdao.Bridge.Sockets;
using IT.Tangdao.Framework;
using IT.Tangdao.Framework.Abstractions;
using IT.Tangdao.Abstractions;
using IT.Tangdao.Abstractions.FileAccessor;
using IT.Tangdao.Abstractions.Messaging;
using IT.Tangdao.Framework.Abstractions.Navigation;
using IT.Tangdao.Framework.Collections;
using IT.Tangdao.Collections;
using IT.Tangdao.Framework.Commands;
using IT.Tangdao.Commands;
using IT.Tangdao.Configurations;
using IT.Tangdao.Enums;
using IT.Tangdao.Framework.Events;
using IT.Tangdao.Events;
using IT.Tangdao.Framework.Extensions;
using IT.Tangdao.Extensions;
using StyletIoC;
using StyletIoC.Creation;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace IgniteApp.Modules
{
    public class TangdaoModules : StyletIoCModule
    {
        protected override void Load()
        {
            //简单的翻页导航，只用于翻页，没有提供拦截器
            Bind<ISingleNavigateView>().ToAllImplementations();
            //简单导航的路由功能
            Bind<ISingleRouter>().To<SingleRouter>();
            Bind<IActionTable>().To<ActionTable>().InSingletonScope();
            Bind<ITangdaoPublisher>().To<TangdaoPublisher>().InSingletonScope();
            Bind<ITangdaoNotifier>().To<TangdaoNotifier>().InSingletonScope();
            Bind<ISingleRouterDemo>().To<SingleRouterDemo>();

            Bind<ObserverBuilder>().ToFactory(GetNoticeMediator);
            //注册导航，有拦截器功能
            Bind<ITangdaoRouterResolver>().ToFactory(container =>
            {
                return new TangdaoRouterResolver(register => container.Get(register.RegisterType) as ITangdaoPage);
            });

            Bind<ITangdaoRouterFactory>().ToFactory(container =>
            {
                return new TangdaoRouterFactory(container.Get<ITangdaoRouterResolver>());
            });
            Bind<ITangdaoRouter>().To<TangdaoRouter>().InSingletonScope();

            //注册转换器
            //  Bind<ITypeConvertService>().To<TypeConvertService>().InSingletonScope();
            Bind<FileMonitorConfig>().ToFactory(container =>
            {
                return new FileMonitorConfig
                {
                    MonitorRootPath = IgniteInfoLocation.AppData,
                    IncludeSubdirectories = true,
                    MonitorFileTypes = new List<DaoFileType>
                    {
                        DaoFileType.Xml,
                    },
                    DebounceMilliseconds = 800,
                    FileReadRetryCount = 3
                };
            }).InSingletonScope();

            // 注册Tangdao监控服务
            Bind<IFileMonitor>().To<FileMonitor>().InSingletonScope();

            Bind<IFileLocator>().To<FileLocator>().InSingletonScope();

            Bind<IPlcProvider>().To<PlcProvider>();
            //  Bind<IDeviceProvider>().To<DeviceProvider>().InSingletonScope();
            //注册Tangdao事件聚合器
            Bind<IEventAggregator>().To<EventAggregator>().InSingletonScope();
            Bind<ITangdaoProvider>().To<TangdaoProvider>().InSingletonScope();
            // Bind<INavigateService>().To<NavigateService>().InSingletonScope();
            //   Bind<IServiceProvider>().To<ServiceProvider>().InSingletonScope();
            Bind<ITangdaoParameter>().To<TangdaoParameter>().WithKey("parameter").InSingletonScope();
            // Bind<IEventTransmit>().To<EventTransmit>().InSingletonScope();
            //  Bind<ITangdaoHandler>().To<TangdaoHandler>().InSingletonScope();
            //  Bind<ITangdaoMessage>().ToFactory(Builder);   //只执行一次
            Bind<TangdaoEventDispatcher>().ToSelf().InSingletonScope();//注册事件分发器是单例
                                                                       // 获取事件分发器和所有事件处理器
                                                                       // var dispatcher = ServerLocator.Current.Resolve<TangdaoEventDispatcher>();
                                                                       // var handlers = ServerLocator.Current.Resolve<ITangdaoHandler>();

            Bind<ITangdaoSocket>().To<TcpTangdaoSocket>().InSingletonScope();

            LogEntry logEntry = new LogEntry()
            {
                SaveDir = IgniteInfoLocation.Logger,
                LogFormat = LogFormat.Txt,
                NickName="Ignite",
                
            };

            LogEnsureConfig.Load(logEntry);
        }

        private ObserverBuilder GetNoticeMediator(IRegistrationContext context)
        {
            TangdaoMessenger.Instance.SetResolver(reg => context.Get(reg.RegisterType) as IMessageObserver);

            // 框架的 ObserverBuilder.Add 内置运行时防呆：类型未实现 IMessageObserver 就直接抛异常。
            // 当前只有 LightViewModel（继承 MsgObserverViewModel）实现了该接口，其余三个页面并不消费设备消息，
            // 直接注册会让首页导航在创建视图模型时崩溃，因此按框架契约过滤，只注册真正的观察者。
            var builder = TangdaoMessenger.Instance.ChainRegister();
            var candidateTypes = new[]
            {
                typeof(LightViewModel),
                typeof(ElectViewModel),
                typeof(TempAndHumViewModel),
                typeof(ResistiveViewModel)
            };

            foreach (var type in candidateTypes)
            {
                if (!typeof(IMessageObserver).IsAssignableFrom(type))
                {
                    continue;
                }

                builder.Add(type);
            }

            return builder;
        }

        private ITangdaoMessage Builder(IRegistrationContext context)
        {
            var s1 = context.GetAll<ITangdaoMessage>();
            return default;
        }
    }

    public class Test
    {
        public static MultiKeyDictionary<string> keyValuePairs = new MultiKeyDictionary<string>();

        public static MultiKeyDictionary<string> Print()
        {
            //keyValuePairs["Sample"] = "Test";
            keyValuePairs["SampleView"] = "Test";
            // keyValuePairs["SampleViewModel"] = "Test";

            return keyValuePairs;
        }
    }
}