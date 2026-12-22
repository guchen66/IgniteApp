using IgniteShared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IgniteShared.Args
{
    /// <summary>冷水机报警事件参数</summary>
    public class WaterCoolerAlarmChangedEventArgs : EventArgs
    {
        /// <summary>报警参数名</summary>
        public string ParameterName { get; set; }       // "Temprature"/"Pressure"/"Velocity"
        public double CurrentValue { get; set; }         // 当前实际值
        public double ThresholdValue { get; set; }       // 触发的阈值
        public WaterAlarmType Type { get; set; }         // 报警类型
        public bool IsCritical { get; set; }             // 是否紧急（用于颜色/声音分级）
        public DateTime OccurredAt { get; set; }         // 发生时间
    }
}
