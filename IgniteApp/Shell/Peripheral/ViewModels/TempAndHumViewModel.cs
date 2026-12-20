using HandyControl.Controls;
using IgniteApp.Bases;
using IgniteDevices.TempAndHum;
using IgniteShared.Globals.System;
using IT.Tangdao.Framework.Abstractions.FileAccessor;
using Stylet;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace IgniteApp.Shell.Peripheral.ViewModels
{
    public class TempAndHumViewModel : BaseDeviceViewModel
    {
        private double _temp;

        public double Temp
        {
            get => _temp;
            set => SetAndNotify(ref _temp, value);
        }

        private double _hum;

        public double Hum
        {
            get => _hum;
            set => SetAndNotify(ref _hum, value);
        }

        private bool _isConnTemp = false;

        public bool IsConnTemp
        {
            get => _isConnTemp;
            set => SetAndNotify(ref _isConnTemp, value);
        }

        private bool _isConnHum = false;

        public bool IsConnHum
        {
            get => _isConnHum;
            set => SetAndNotify(ref _isConnHum, value);
        }

        private string _content;

        public string Content
        {
            get => _content;
            set => SetAndNotify(ref _content, value);
        }

        private TempAndHumClient _tempAndHumClient;

        public IContentAccess _contentAccess;
        // public IDeviceProvider _deviceProvider;

        public TempAndHumViewModel() : base("TempAndHum")
        {
            //_contentAccess = contentAccess;

            // var s1 = _deviceProvider.DefaultTemp;
            //  var s2 = ServiceLocator.GetService<Temperature>();
            // Init();
        }

        private ManualResetEventSlim _manual = new ManualResetEventSlim(false);

        public void Init()
        {
            Task.Run(() =>
            {
                // _contentAccess.Device.Read();
                while (!_manual.IsSet)
                {
                    _tempAndHumClient.Initinalized(_manual);
                    Execute.OnUIThread(() =>
                    {
                        Content = SysTempAndHum.Content;
                        Temp = SysTempAndHum.Temp;
                        Hum = SysTempAndHum.Hum;
                        IsConnTemp = SysTempAndHum.IsConnTemp;
                        IsConnHum = SysTempAndHum.IsConnHum;
                    });
                }
                MessageBox.Show("数据读取完成");
            });
        }
        public byte[] SetTemperature(double temperature)
        {
            temperature *= 10.0;
            int itemperature = (int)temperature;
            bool flag = temperature != (double)itemperature;
            if (flag)
            {
                throw new Exception("设置温度最多含小数点后一位");
            }
            List<byte> vs = new List<byte>();
            vs.AddRange(new List<byte>
            {
                1,
                6,
                0,
                3
            });
            string hex = itemperature.ToString("X2").PadLeft(4, '0');
            for (int i = 0; i < hex.Length; i += 2)
            {
                vs.Add(byte.Parse(hex.Substring(i, 2), NumberStyles.HexNumber));
            }
           // vs.AddRange(Crc4U.Crc16Modbus(vs.ToArray()));
            return vs.ToArray();
        }
        public void ExecuteConn()
        {
            _tempAndHumClient.GetConnection();
        }

        public void Read()
        {
            var s=WindowsKernel.GetCurrentProcessorNumber();
            SetTemperature(1);
            //_manual.Set();
        }
    }
}