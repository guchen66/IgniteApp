using IgniteDevices.CoolingWaters;
using IgniteShared.Args;
using IgniteShared.Enums;
using IgniteShared.Globals.Local;
using Stylet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IgniteApp.Shell.Peripheral.Models
{
    public class WaterCooler : Screen
    {
        public IWaterCoolerService IWaterCooler { get; set; }
        private bool _connectStatus = false;
        public bool ConnectStatus
        {
            get { return _connectStatus; }
            set { SetAndNotify(ref _connectStatus, value); }
        }

        private string _name;

        public string Name
        {
            get { return _name; }
            set { SetAndNotify(ref _name, value); }
        }

        private double _temprature;

        public double Temprature
        {
            get { return _temprature; }
            set { SetAndNotify(ref _temprature, value); }
        }

        private double _pressure;

        public double Pressure
        {
            get { return _pressure; }
            set { SetAndNotify(ref _pressure, value); }
        }

        private double _velocity;

        public double Velocity
        {
            get { return _velocity; }
            set { SetAndNotify(ref _velocity, value); }
        }

        /// <summary>报警事件：由设备层 AlarmChanged 转换而来，供 ViewModel 订阅</summary>
        public event EventHandler<CoolWaterAlarm> AlarmRaised;

        public void Start()
        {
            if (IWaterCooler!=null)
            {
                // 先退订再订阅，保证重复调用 Start 不会产生重复回调
                IWaterCooler.DataChanged -= IWaterCooler_DataChanged;
                IWaterCooler.DataChanged += IWaterCooler_DataChanged;
                IWaterCooler.AlarmChanged -= IWaterCooler_AlarmChanged;
                IWaterCooler.AlarmChanged += IWaterCooler_AlarmChanged;

                IWaterCooler.Start();
                ConnectStatus = true;
            }
        }

        public void Stop()
        {
            if (IWaterCooler != null)
            {
                IWaterCooler.Stop();
                IWaterCooler.DataChanged -= IWaterCooler_DataChanged;
                IWaterCooler.AlarmChanged -= IWaterCooler_AlarmChanged;
                ConnectStatus = false;
            }
        }

        private object _lock = new object();

        private void IWaterCooler_DataChanged(object sender, WaterCoolerDataChangedEventArgs e)
        {
            this.Velocity = e.Velocity;
            this.Temprature = e.Temprature;
            this.Pressure = e.Pressure;
        }

        private void IWaterCooler_AlarmChanged(object sender, WaterCoolerAlarmChangedEventArgs e)
        {
            if (e == null) return;

            var isRecovered = e.Type == WaterAlarmType.None;

            var alarm = new CoolWaterAlarm
            {
                WaterName = this.Name,
                AlarmType = e.Type,
                TriggerTime = e.OccurredAt == default(DateTime) ? DateTime.Now : e.OccurredAt,
                IsRecovered = isRecovered
            };

            if (isRecovered)
            {
                alarm.AlarmMessage = string.Format("{0}已恢复正常，当前值 {1:F1}",
                    ParameterText(e.ParameterName), e.CurrentValue);
                alarm.Solution = string.Empty;
            }
            else
            {
                DescribeAlarm(e, alarm);
            }

            AlarmRaised?.Invoke(this, alarm);
        }

        private static string ParameterText(string parameterName)
        {
            switch (parameterName)
            {
                case "Temprature": return "水温";
                case "Pressure": return "压力";
                case "Velocity": return "流速";
                default: return string.IsNullOrEmpty(parameterName) ? "参数" : parameterName;
            }
        }

        private static void DescribeAlarm(WaterCoolerAlarmChangedEventArgs e, CoolWaterAlarm alarm)
        {
            switch (e.Type)
            {
                case WaterAlarmType.HighTemp:
                    alarm.AlarmMessage = string.Format("水温过高：当前 {0:F1}℃ / 上限 {1:F1}℃", e.CurrentValue, e.ThresholdValue);
                    alarm.Solution = "检查制冷机组与冷凝器，确认冷却水循环未中断";
                    break;
                case WaterAlarmType.LowTemp:
                    alarm.AlarmMessage = string.Format("水温过低：当前 {0:F1}℃ / 下限 {1:F1}℃", e.CurrentValue, e.ThresholdValue);
                    alarm.Solution = "检查温控设定值，确认是否存在过冷或传感器漂移";
                    break;
                case WaterAlarmType.HighPressure:
                    alarm.AlarmMessage = string.Format("压力过高：当前 {0:F1}kPa / 上限 {1:F1}kPa", e.CurrentValue, e.ThresholdValue);
                    alarm.Solution = "检查管路是否堵塞、阀门开度及水泵扬程";
                    break;
                case WaterAlarmType.LowPressure:
                    alarm.AlarmMessage = string.Format("压力过低：当前 {0:F1}kPa / 下限 {1:F1}kPa", e.CurrentValue, e.ThresholdValue);
                    alarm.Solution = "排查管路泄漏、补液量与过滤器压差";
                    break;
                case WaterAlarmType.LowVelocity:
                    alarm.AlarmMessage = string.Format("流速过低：当前 {0:F1}L/s / 下限 {1:F1}L/s", e.CurrentValue, e.ThresholdValue);
                    alarm.Solution = "检查水泵运行状态、管路堵塞与流量计信号";
                    break;
                default:
                    alarm.AlarmMessage = string.Format("参数异常：当前 {0:F1} / 阈值 {1:F1}", e.CurrentValue, e.ThresholdValue);
                    alarm.Solution = "确认设备运行状态与传感器信号";
                    break;
            }
        }
    }
}
