using IgniteShared.Args;
using IgniteShared.Enums;
using IgniteShared.Globals.Local;
using IT.Tangdao.Framework.Infrastructure;using IT.Tangdao.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace IgniteDevices.CoolingWaters
{
    public class WaterCoolerService : IWaterCoolerService
    {
        private System.Threading.Timer _timer;
        private readonly Random _random = new Random();
        private readonly object _lock = new object();
        private int _updating; // 防重入标记

        // ===== 模拟数据：三个量各自独立的基准与带宽 =====
        private const double TempInit = 22.0;        // 温度初值 ℃
        private const double TempMin = 15.0;         // 温度下限
        private const double TempMax = 35.0;         // 温度上限
        private const double TempMaxDelta = 0.5;     // 温度单帧最大变化

        private const double PressureInit = 300.0;   // 压力初值 kPa
        private const double PressureMin = 200.0;
        private const double PressureMax = 400.0;
        private const double PressureMaxDelta = 4.0; // 压力单帧最大变化

        private const double VelocityInit = 40.0;    // 流速初值 L/s
        private const double VelocityMin = 25.0;
        private const double VelocityMax = 55.0;
        private const double VelocityMaxDelta = 1.5; // 流速单帧最大变化

        // ===== 报警阈值 =====
        private const double TempHigh = 30.0;        // ℃
        private const double TempLow = 18.0;         // ℃
        private const double PressureHigh = 360.0;   // kPa
        private const double PressureLow = 240.0;    // kPa
        private const double VelocityLow = 30.0;     // L/s

        public double Pressure { get; set; }
        public double Temprature { get; set; }
        public double Velocity { get; set; }

        // 各参数上一次的报警状态，用于「进入 / 退出」状态机
        private WaterAlarmType _lastTempState = WaterAlarmType.None;
        private WaterAlarmType _lastPressureState = WaterAlarmType.None;
        private WaterAlarmType _lastVelocityState = WaterAlarmType.None;

        public event EventHandler<WaterCoolerDataChangedEventArgs> DataChanged;

        public event EventHandler<WaterCoolerAlarmChangedEventArgs> AlarmChanged;

        // 构造函数不做任何异步工作，仅给三个量赋初值
        public WaterCoolerService()
        {
            Temprature = TempInit;
            Pressure = PressureInit;
            Velocity = VelocityInit;
        }

        public void Start()
        {
            //Start() 可能被多次调用（比如 UI 按钮被误点），
            //如果每次新建 Timer 会导致旧定时器没人释放、回调堆积、内存泄漏；
            //同时旧 Timer 还在跑的话新 Timer 又会产生一份副本，两份互相干扰。用 _timer != null 做守卫是最轻量的幂等写法
            if (_timer != null) return; // 幂等

            // 报警状态机复位，避免上一轮残留状态影响本次进入判断
            lock (_lock)
            {
                _lastTempState = WaterAlarmType.None;
                _lastPressureState = WaterAlarmType.None;
                _lastVelocityState = WaterAlarmType.None;
            }

            // 先同步生成一次，保证 Start 后立即有值
            UpdateValues();

            // 每 500ms 触发一次回调（回调在线程池线程执行）
            //dueTime=500, period=500 表示从此刻起 500ms 后首次执行，之后每隔 500ms 再执行一次。
            //500ms 是一个折中值——太短（如 10ms）会让 CPU 空转且报警刷新太频繁难以观察；太长则画面卡顿感明显。
            //线程池线程是必须的，因为后面要发 UI 事件，不能在 UI 线程阻塞，所以由 VM 层做跨线程封送。
            _timer = new System.Threading.Timer(
                callback: _ => UpdateValues(),
                state: null,
                dueTime: TimeSpan.FromMilliseconds(500),
                period: TimeSpan.FromMilliseconds(500));
        }

        private void UpdateValues()
        {
            // 防止上一次回调还没跑完，下一次又进来
            if (Interlocked.Exchange(ref _updating, 1) == 1) return;

            try
            {
                double temp;
                double pressure;
                double velocity;
                WaterAlarmType tempState;
                WaterAlarmType pressureState;
                WaterAlarmType velocityState;

                lock (_lock)
                {
                    // 在当前值附近按各自带宽抖动，比纯随机更接近真实传感器
                    Temprature = NextAround(Temprature, TempMin, TempMax, TempMaxDelta);
                    Pressure = NextAround(Pressure, PressureMin, PressureMax, PressureMaxDelta);
                    Velocity = NextAround(Velocity, VelocityMin, VelocityMax, VelocityMaxDelta);

                    temp = Temprature;
                    pressure = Pressure;
                    velocity = Velocity;

                    // 三个参数各自独立判定当前报警状态
                    tempState = EvaluateTemperature(temp);
                    pressureState = EvaluatePressure(pressure);
                    velocityState = EvaluateVelocity(velocity);
                }

                // ===== 所有事件一律在 lock 之外触发，避免订阅方回调时死锁 =====
                //防御性编程，锁内做计算 → 保证共享变量不被并发修改  锁外发事件 → 防止订阅方回调因为试图重新进锁而死机
                DataChanged?.Invoke(this, new WaterCoolerDataChangedEventArgs
                {
                    Temprature = temp,
                    Pressure = pressure,
                    Velocity = velocity
                });

                // 逐个参数做状态迁移：None→非None 报警，非None→None 恢复
                ApplyStateTransition("Temprature", temp, tempState, ref _lastTempState);
                ApplyStateTransition("Pressure", pressure, pressureState, ref _lastPressureState);
                ApplyStateTransition("Velocity", velocity, velocityState, ref _lastVelocityState);
            }
            finally
            {
                Interlocked.Exchange(ref _updating, 0);
            }
        }

        private static WaterAlarmType EvaluateTemperature(double value)
        {
            if (value > TempHigh) return WaterAlarmType.HighTemp;
            if (value < TempLow) return WaterAlarmType.LowTemp;
            return WaterAlarmType.None;
        }

        private static WaterAlarmType EvaluatePressure(double value)
        {
            if (value > PressureHigh) return WaterAlarmType.HighPressure;
            if (value < PressureLow) return WaterAlarmType.LowPressure;
            return WaterAlarmType.None;
        }

        private static WaterAlarmType EvaluateVelocity(double value)
        {
            if (value < VelocityLow) return WaterAlarmType.LowVelocity;
            return WaterAlarmType.None;
        }

        /// <summary>
        /// 状态迁移：仅在「进入报警」或「退出报警」时向外发出一次事件，持续越限不重复刷屏,ref WaterAlarmType lastState 是关键：它传进来的是 _lastTempState 这样的引用
        /// </summary>
        private void ApplyStateTransition(string parameterName, double currentValue,WaterAlarmType currentState, ref WaterAlarmType lastState)
        {
            //比如温度从 25℃ 升到 30℃ 触发高温报警后，下一帧变成 30.5℃、
            //再下一帧 31℃……只要还是 HighTemp，lastState == currentState 就成立，直接跳过不发任何通知。
            //没有这行，界面上会每秒刷一条"水温过高"，而且日志里全是重复数据。
            if (lastState == currentState) return;

            var previousState = lastState;
            lastState = currentState;

            if (currentState == WaterAlarmType.None)
            {
                // 恢复：Type 为 None，阈值回填原报警类型的阈值
                RaiseAlarm(parameterName, currentValue, ThresholdOf(previousState),WaterAlarmType.None, false);
            }
            else
            {
                RaiseAlarm(parameterName, currentValue, ThresholdOf(currentState),currentState, IsCritical(currentState));
            }
        }

        private static double ThresholdOf(WaterAlarmType type)
        {
            switch (type)
            {
                case WaterAlarmType.HighTemp: return TempHigh;
                case WaterAlarmType.LowTemp: return TempLow;
                case WaterAlarmType.HighPressure: return PressureHigh;
                case WaterAlarmType.LowPressure: return PressureLow;
                case WaterAlarmType.LowVelocity: return VelocityLow;
                default: return 0d;
            }
        }

        private static bool IsCritical(WaterAlarmType type)
        {
            return type == WaterAlarmType.HighTemp
                || type == WaterAlarmType.HighPressure
                || type == WaterAlarmType.LowVelocity;
        }

        private double NextAround(double current, double min, double max, double maxDelta)
        {
            var delta = (_random.NextDouble() * 2 - 1) * maxDelta;
            return Math.Max(min, Math.Min(max, current + delta));
        }

        public void Stop()
        {
            var timer = _timer;
            if (timer == null) return;

            _timer = null;
            timer.Dispose(); // 停止定时器，不再触发新回调
        }

        // ===== 接口约定的调试入口，不改动实时数据（界面上已不再提供手动模拟按钮） =====
        public void SimulateAlarm(WaterAlarmType type)
        {
            switch (type)
            {
                case WaterAlarmType.HighTemp:
                    RaiseAlarm("Temprature", TempHigh + 5, TempHigh, type, true);
                    break;
                case WaterAlarmType.LowTemp:
                    RaiseAlarm("Temprature", TempLow - 5, TempLow, type, false);
                    break;
                case WaterAlarmType.HighPressure:
                    RaiseAlarm("Pressure", PressureHigh + 50, PressureHigh, type, true);
                    break;
                case WaterAlarmType.LowPressure:
                    RaiseAlarm("Pressure", PressureLow - 50, PressureLow, type, false);
                    break;
                case WaterAlarmType.LowVelocity:
                    RaiseAlarm("Velocity", VelocityLow - 5, VelocityLow, type, true);
                    break;
            }
        }

        private void RaiseAlarm(string parameterName, double currentValue, double thresholdValue,WaterAlarmType type, bool critical)
        {
            AlarmChanged?.Invoke(this, new WaterCoolerAlarmChangedEventArgs
            {
                ParameterName = parameterName,
                CurrentValue = currentValue,
                ThresholdValue = thresholdValue,
                Type = type,
                IsCritical = critical,
                OccurredAt = DateTime.Now
            });
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
