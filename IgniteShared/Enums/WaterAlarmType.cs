using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IgniteShared.Enums
{
    public enum WaterAlarmType
    {
        None,          // 无报警（可选，用于恢复通知）
        HighTemp,      // 高温
        LowTemp,       // 低温
        HighPressure,  // 高压
        LowPressure,   // 低压
        LowVelocity    // 低流速
    }
}
