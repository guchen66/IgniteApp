using IT.Tangdao.Abstractions.Messaging;
using IT.Tangdao.Framework.Events;using IT.Tangdao.Events;
using Stylet;
using System;

namespace IgniteApp.Bases
{
    public abstract class MsgObserverViewModel : Screen, IMessageObserver
    {
        private bool _boolValue;
        private string _statusText;

        protected MsgObserverViewModel(string deviceType)
        {
            DeviceType = deviceType;
        }

        public string DeviceType { get; }

        public bool BoolValue
        {
            get => _boolValue;
            set
            {
                SetAndNotify(ref _boolValue, value);
            }
        }

        public string StatusText
        {
            get => _statusText;
            set => SetAndNotify(ref _statusText, value);
        }

        public string Title { get ; set ; }
        public bool IsReceive { get; set; } = true;
        public EventHandler<MessageEventArgs> MessageIntercepted { get ; set ; }

        public void UpdateMessage(MessageContext context)
        {
            BoolValue=context.CurrentState;
        }

        protected override void OnDeactivate()
        {
            base.OnDeactivate();
        }
    }
}