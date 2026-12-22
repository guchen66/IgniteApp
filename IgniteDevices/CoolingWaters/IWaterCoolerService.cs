using IgniteShared.Args;
using IgniteShared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IgniteDevices.CoolingWaters
{
    public interface IWaterCoolerService : IDisposable
    {
        /// <summary>
        /// 压力
        /// </summary>
        double Pressure {  get; set; }

        /// <summary>
        /// 温度
        /// </summary>
        double Temprature { get; set; }

        /// <summary>
        /// 流速
        /// </summary>
        double Velocity {  get; set; }

        event EventHandler<WaterCoolerDataChangedEventArgs> DataChanged;

        event EventHandler<WaterCoolerAlarmChangedEventArgs> AlarmChanged;
        void Start();
        void Stop();

        /// <summary>人为引发一次报警（调试/演示用，不改动实时数据）</summary>
        void SimulateAlarm(WaterAlarmType type);


    }
}
