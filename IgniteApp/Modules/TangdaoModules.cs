using IT.Tangdao;
using AutoMapper;
using IgniteAdmin.Providers;
using IgniteApp.Dialogs.ViewModels;
using IgniteApp.Interfaces;
using IgniteApp.Shell.Peripheral.ViewModels;
using IgniteApp.Shell.ProcessParame.ViewModels;
using IgniteApp.ViewModels;
using IgniteShared.Globals.Local;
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

            Bind<ObserverBuilder>().ToFactory(GetNoticeMediator);

            //Tangdao分页导航器
            Bind<ITangdaoRouterResolver>().ToFactory(container =>
            {
                return new TangdaoRouterResolver(register => container.Get(register.RegisterType) as ITangdaoPage);
            });

            Bind<ITangdaoRouterFactory>().ToFactory(container =>
            {
                return new TangdaoRouterFactory(container.Get<ITangdaoRouterResolver>());
            });
            
            Bind<ITangdaoRouter>().To<TangdaoRouter>().InSingletonScope();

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

            // Tangdao监控服务
            Bind<IFileMonitor>().To<FileMonitor>().InSingletonScope();
            //Tangdao文件查询器
            Bind<IFileLocator>().To<FileLocator>().InSingletonScope();

            //Tangdao事件聚合器
            Bind<IEventAggregator>().To<EventAggregator>().InSingletonScope();
            Bind<ITangdaoProvider>().To<TangdaoProvider>().InSingletonScope();
            // Bind<INavigateService>().To<NavigateService>().InSingletonScope();
            //   Bind<IServiceProvider>().To<ServiceProvider>().InSingletonScope();
            Bind<ITangdaoParameter>().To<TangdaoParameter>().WithKey("parameter").InSingletonScope();
            // Bind<IEventTransmit>().To<EventTransmit>().InSingletonScope();
            //  Bind<ITangdaoHandler>().To<TangdaoHandler>().InSingletonScope();
            //  Bind<ITangdaoMessage>().ToFactory(Builder);   //只执行一次
            Bind<TangdaoEventDispatcher>().ToSelf().InSingletonScope();//注册事件分发器是单例
                                                              
            //Tangdao日志管理器
            LogEntry logEntry = new LogEntry()
            {
                SaveDir = IgniteInfoLocation.Logger,
                LogFormat = LogFormat.Txt,
                NickName="Ignite",               
            };          
            LogEnsureConfig.Load(logEntry);


            Bind<IPlcProvider>().To<PlcProvider>();
        }

        private ObserverBuilder GetNoticeMediator(IRegistrationContext context)
        {
            TangdaoMessenger.Instance.SetResolver(reg => context.Get(reg.RegisterType) as IMessageObserver);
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
}