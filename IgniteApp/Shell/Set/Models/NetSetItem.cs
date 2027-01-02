
using IgniteApp.Bases;
using IT.Tangdao.Bridge.Infrastructure;

namespace IgniteApp.Shell.Set.Models
{
    public class NetSetItem : ViewModelBase
    {
        private string _host;

        public string Host
        {
            get => _host;
            set
            {
                if (!SetAndNotify(ref _host, value)) return;

                var uri = TangdaoUri.Create(value);
                if (!uri.IsValid) return;         

                IP = uri.Host;
                if (uri.Port > 0) Port = uri.Port.ToString();   
            }

        }

        private string _ip;

        public string IP
        {
            get => _ip;
            set => SetAndNotify(ref _ip, value);
        }

        private string _port;

        public string Port
        {
            get => _port;
            set => SetAndNotify(ref _port, value);
        }

        private string _localPort;

        public string LocalPort
        {
            get => _localPort;
            set => SetAndNotify(ref _localPort, value);
        }

        private string _timeOut;

        public string TimeOut
        {
            get => _timeOut;
            set => SetAndNotify(ref _timeOut, value);
        }

        private string _heartbeat;

        public string Heartbeat
        {
            get => _heartbeat;
            set => SetAndNotify(ref _heartbeat, value);
        }
    }
}
