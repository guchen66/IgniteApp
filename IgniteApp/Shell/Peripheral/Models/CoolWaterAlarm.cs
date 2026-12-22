using IgniteShared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IgniteApp.Shell.Peripheral.Models
{
    public class CoolWaterAlarm
    {
        public string WaterName {  get; set; }

        public string AlarmMessage { get; set; }

        public DateTime TriggerTime { get; set; }

        public string Solution { get; set; }

        /// <summary>报警类型，恢复时为 WaterAlarmType.None</summary>
        public WaterAlarmType AlarmType { get; set; }

        /// <summary>是否为恢复通知</summary>
        public bool IsRecovered { get; set; }
    }
}
