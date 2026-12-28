using IgniteDevices.PLC;
using IT.Tangdao.Framework.Attributes;
using IT.Tangdao.Framework.Events;using IT.Tangdao.Events;
using System;

namespace IgniteApp.Events
{
    public class CloseAlarmPopupEvent : EventBase
    {
        [Binding]
        public DateTime CurrentTime { get; set; }
    }

    public class OpenAlarmPopupEvent
    {
        public AlarmMessage AlarmMessage { get; set; }
    }
}