using HandyControl.Controls;
using IgniteApp.Bases;
using IgniteApp.Interfaces;
using IgniteApp.Shell.Peripheral.Models;
using IgniteDevices.CoolingWaters;
using IgniteShared.Args;
using IgniteShared.Enums;
using IgniteShared.Globals.Local;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace IgniteApp.Shell.Peripheral.ViewModels
{
    public class CoolingWaterViewModel : Screen
    {
        public ObservableCollection<WaterCooler> waterCoolers;

        public ObservableCollection<WaterCooler> WaterCoolers
        {
            get { return waterCoolers ?? (waterCoolers = new ObservableCollection<WaterCooler>()); }
            set { SetAndNotify(ref waterCoolers, value); }
        }

        public ObservableCollection<CoolWaterAlarm> alarms;

        public ObservableCollection<CoolWaterAlarm> Alarms
        {
            get { return alarms ?? (alarms = new ObservableCollection<CoolWaterAlarm>()); }
            set { SetAndNotify(ref alarms, value); }
        }
        private readonly Dictionary<string, WaterCooler> _coolers;

        public IEventAggregator _eventAggregator { get; set; }
        public CoolingWaterViewModel([Inject(Key = "Water1")] IWaterCoolerService water1,[Inject(Key = "Water2")] IWaterCoolerService water2,IEventAggregator eventAggregator)
        {
            _eventAggregator = eventAggregator;
            var w1 = new WaterCooler { Name = "冷水机1", IWaterCooler = water1 };
            var w2 = new WaterCooler { Name = "冷水机2", IWaterCooler = water2 };
            WaterCoolers.Add(w1);
            WaterCoolers.Add(w2);

            // 建索引：Name → WaterCooler
            _coolers = new Dictionary<string, WaterCooler>
            {
                { "冷水机1", w1 },
                { "冷水机2", w2 },
            };

            // 订阅自己创建的 WaterCooler 的报警事件（由设备层 AlarmChanged 转换而来）
            foreach (var wc in WaterCoolers)
                wc.AlarmRaised += OnAlarmRaised;
        }


        public void StartMonitor(string name)   
        {
            if (_coolers.TryGetValue(name, out var wc))
            {
                if (!wc.ConnectStatus)
                    wc.Start();    
            }
        }

        public void StopMonitor(string name)
        {
            if (_coolers.TryGetValue(name, out var wc) && wc.ConnectStatus)
                wc.Stop();
        }



        public void ClearAlarm()
        {
            Alarms.Clear();
        }

        private void OnAlarmRaised(object sender, CoolWaterAlarm alarm)
        {
            if (alarm == null) return;

            // 事件来自设备层 Timer 线程池，ObservableCollection 变更必须封送到 UI 线程
            var dispatcher = System.Windows.Application.Current == null ? null : System.Windows.Application.Current.Dispatcher;
            if (dispatcher == null || dispatcher.CheckAccess())
                ApplyAlarm(alarm);
            else
                dispatcher.BeginInvoke(new Action(() => ApplyAlarm(alarm)));
        }

        private void ApplyAlarm(CoolWaterAlarm alarm)
        {
            if (alarm.IsRecovered)
            {
                // 恢复通知：移除同一设备同一类型的在列条目
                for (int i = Alarms.Count - 1; i >= 0; i--)
                {
                    var item = Alarms[i];
                    if (item != null && item.WaterName == alarm.WaterName && item.AlarmType == alarm.AlarmType)
                        Alarms.RemoveAt(i);
                }
                return;
            }

            // 报警通知：同一设备同一类型已在列表中则不重复添加
            foreach (var item in Alarms)
            {
                if (item != null && item.WaterName == alarm.WaterName && item.AlarmType == alarm.AlarmType)
                    return;
            }

            Alarms.Add(alarm);
        }

        protected override void OnClose()
        {
            foreach (var wc in WaterCoolers)
                wc.AlarmRaised -= OnAlarmRaised;

            base.OnClose();
        }

    }
}
