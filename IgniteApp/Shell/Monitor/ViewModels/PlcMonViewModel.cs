using IgniteApp.Bases;
using IgniteApp.Common;
using IgniteApp.Shell.Monitor.Models;
using IgniteDevices.PLC;
using IgniteDevices.PLC.Services;
using IgniteShared.Enums;
using IgniteShared.Globals.Local;
using IT.Tangdao.Bridge.Sockets;
using IT.Tangdao.Framework.Extensions;using IT.Tangdao.Extensions;
using IT.Tangdao.Paths;
using Stylet;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace IgniteApp.Shell.Monitor.ViewModels
{
    public class PlcMonViewModel : ViewModelBase
    {


        #region 安全门状态

        private bool _safeDoor1Status;

        public bool SafeDoor1Status
        {
            get => _safeDoor1Status;
            set => SetAndNotify(ref _safeDoor1Status, value);
        }
        private bool _safeDoor2Status;

        public bool SafeDoor2Status
        {
            get => _safeDoor2Status;
            set => SetAndNotify(ref _safeDoor2Status, value);
        }

        private bool _safeDoor3Status;

        public bool SafeDoor3Status
        {
            get => _safeDoor3Status;
            set => SetAndNotify(ref _safeDoor3Status, value);
        }

        private bool _safeDoor4Status;

        public bool SafeDoor4Status
        {
            get => _safeDoor4Status;
            set => SetAndNotify(ref _safeDoor4Status, value);
        }

        private bool _safeDoor5Status;

        public bool SafeDoor5Status
        {
            get => _safeDoor5Status;
            set => SetAndNotify(ref _safeDoor5Status, value);
        }

        private bool _safeDoor6Status;

        public bool SafeDoor6Status
        {
            get => _safeDoor6Status;
            set => SetAndNotify(ref _safeDoor6Status, value);
        }

       

        #endregion


        private string _selectedItem;

        public string SelectedItem
        {
            get => _selectedItem;
            set => SetAndNotify(ref _selectedItem, value);
        }

        private int _selectedIndex;

        public int SelectedIndex
        {
            get => _selectedIndex;
            set => SetAndNotify(ref _selectedIndex, value);
        }

        private string _receiveData;

        public string ReceiveData
        {
            get => _receiveData;
            set => SetAndNotify(ref _receiveData, value);
        }

        private BitmapImage _image;

        public BitmapImage Image
        {
            get => _image;
            set => SetAndNotify(ref _image, value);
        }

        private BindableCollection<PlcMonItem> _plcMonItems;

        public BindableCollection<PlcMonItem> PlcMonItems
        {
            get => _plcMonItems ?? (_plcMonItems = new BindableCollection<PlcMonItem>());
            set => SetAndNotify(ref _plcMonItems, value);
        }


        private IEventAggregator _eventAggregator;
        private IWindowManager _windowManager;
        private AlarmPopupManager _alarmPopupManager;
        private ITangdaoSocket _tangdaoSocket;
        public PlcMonViewModel(IEventAggregator eventAggregator, ITangdaoSocket tangdaoSocket,  AlarmPopupManager alarmPopupManager)
        {
            _eventAggregator = eventAggregator;
            _tangdaoSocket = tangdaoSocket;
            _alarmPopupManager = alarmPopupManager;
            // this.BindAndInvoke(viewModel => viewModel.SelectedIndex, (obj, sender) => SelectOpenPlcList());

            var s1=Path.Combine("Assets", "Images", "Light.png");
            var imagePath = TangdaoPath.Solution().Combine("Assets", "Images", "Light.png").Build();
            var allImagePath = TangdaoPath.Solution().Combine("Assets", "Images").Build().EnumerateFiles("*.png");
           // Image = new BitmapImage(new Uri(s1,UriKind.Relative));
            // 必须显式指定 UriKind.Relative，否则会当成绝对路径解析而报错
            Image = new BitmapImage(new Uri("/Assets/Images/Light.png", UriKind.Relative));

        }

        public void Export()
        {
            try
            {
                var template = PathTemplate.Create("{Solution}/Exports/{Date}/report.txt");
                var exportPath = template.Resolve(new
                {
                    Solution = IgniteInfoLocation.Cache,
                    Date = DateTime.Now.ToString("yyyy-MM-dd")
                });

                Directory.CreateDirectory(exportPath.Parent().Value);
                File.WriteAllText(exportPath.Value, $"Hello Stylet! Exported at {DateTime.Now}");
                var backup = exportPath.Backup(".bak");
            }
            catch (Exception ex)
            {
            }
        }

        private void SelectOpenPlcList()
        {
            // GetPlcData(SelectedItem);
            GetPlcDataIndex(SelectedIndex);
        }

        private BindableCollection<PlcMonItem> GetPlcDataIndex(int plcUnit)
        {
            PlcMonItems.Clear();
            if (plcUnit == 1)
            {
                PlcMonItems = new BindableCollection<PlcMonItem>()
                {
                    new PlcMonItem(){ Id=1,Name="西门子",Status="连接",Remark="未备注"},
                    new PlcMonItem(){ Id=2,Name="西门子2",Status="连接",Remark="未备注"},
                };
            }
            else if (plcUnit == 2)
            {
                PlcMonItems = new BindableCollection<PlcMonItem>()
                {
                    new PlcMonItem(){ Id=1,Name="三菱1",Status="连接",Remark="未备注"},
                    new PlcMonItem(){ Id=2,Name="三菱2",Status="连接",Remark="未备注"},
                };
            }
            else if (plcUnit == 0)
            {
                PlcMonItems = new BindableCollection<PlcMonItem>()
                {
                    new PlcMonItem(){ Id=1,Name="未知",Status="未连接",Remark="未备注"},
                };
            }
            return PlcMonItems;
        }

        public void AutoTriggerAlarm()
        {
            OmronManager.AlarmChenged?.Invoke("模拟报警_温度过高");
        }

        public void AutoTriggerAlarm2()
        {
            OmronManager.AlarmErrorChenged?.Invoke(new AlarmMessage()
            {
                Id = 1,
                Name = "西门子",
                Solution = "关闭程序",
                AlarmLevel = AlarmLevel.Info,
            });
        }

        public void AutoTriggerAlarm3()
        {
            OmronManager.AlarmChenged?.Invoke("模拟报警_集尘器报警");
        }

        public void GetData()
        {
            //if (_plcCommunicator == null)
            //{
            //    ReceiveData = "读取失败";
            //}
            //else
            //{
            //    var data = _plcCommunicator.ReadSingleRegister(1);

            //    ReceiveData = data.Data.ToString();
            //    string hex = data.Data.ToString("X4"); // "3039" (16进制)
            //    string padded = data.Data.ToString("D6"); // "012345" (补零)

            //    if (data.Data > 23)
            //    {
            //        OmronManager.AlarmChenged?.Invoke("模拟报警_温度过高");
            //    }
            //}
        }
        public async Task SendAsync()
        {
            try
            {
                await _tangdaoSocket.SendAsync("123");
               
                PlcMonItems = new BindableCollection<PlcMonItem>()
                {
                    new PlcMonItem(){ Id=1,Name=$"{ _tangdaoSocket.IsConnected}",},
                   
                };

            }
            catch (Exception)
            {

               
            }
          
        }

        public void SolvedAlarm()
        {
            _alarmPopupManager.CloseAlarmPopup();
        }

        public void Loaded()
        {
            SafeDoor1Status = OmronManager.PLC.SafeDoor1;
            SafeDoor2Status = OmronManager.PLC.SafeDoor2;
            SafeDoor3Status = OmronManager.PLC.SafeDoor3;
            SafeDoor4Status = OmronManager.PLC.SafeDoor4;
            SafeDoor5Status = OmronManager.PLC.SafeDoor5;
            SafeDoor6Status = OmronManager.PLC.SafeDoor6;
        }

        public void Notify()
        {
            NotifyOfPropertyChange(nameof(SafeDoor1Status));
            NotifyOfPropertyChange(nameof(SafeDoor2Status));
            NotifyOfPropertyChange(nameof(SafeDoor3Status));
            NotifyOfPropertyChange(nameof(SafeDoor4Status));
            NotifyOfPropertyChange(nameof(SafeDoor5Status));
            NotifyOfPropertyChange(nameof(SafeDoor6Status));
        }
        public void SwitchDoorStatus(string currentName)
        {
            switch (currentName)
            {
                case "door1":
                    OmronManager.PLC.SafeDoor1 = !OmronManager.PLC.SafeDoor1;
                    SafeDoor1Status = OmronManager.PLC.SafeDoor1;
                    break;

                case "door2":
                    OmronManager.PLC.SafeDoor2 = !OmronManager.PLC.SafeDoor2;
                    SafeDoor2Status = OmronManager.PLC.SafeDoor2;
                    break;

                case "door3":
                    OmronManager.PLC.SafeDoor3 = !OmronManager.PLC.SafeDoor3;
                    SafeDoor3Status = OmronManager.PLC.SafeDoor3;
                    break;

                case "door4":
                    OmronManager.PLC.SafeDoor4 = !OmronManager.PLC.SafeDoor4;
                    SafeDoor4Status = OmronManager.PLC.SafeDoor4;
                    break;

                case "door5":
                    OmronManager.PLC.SafeDoor5 = !OmronManager.PLC.SafeDoor5;
                    SafeDoor5Status = OmronManager.PLC.SafeDoor5;
                    break;

                case "door6":
                    OmronManager.PLC.SafeDoor6 = !OmronManager.PLC.SafeDoor6;
                    SafeDoor6Status = OmronManager.PLC.SafeDoor6;
                    break;
            }
        }

        public void AllOpenDoor()
        {
            //伪代码，模拟向PLC写入数据
            OmronManager.PLC.SafeDoor1 = true;
            OmronManager.PLC.SafeDoor2=true;
            OmronManager.PLC.SafeDoor3 = true;
            OmronManager.PLC.SafeDoor4 = true;
            OmronManager.PLC.SafeDoor5 = true;
            OmronManager.PLC.SafeDoor6 = true;
            SafeDoor1Status = OmronManager.PLC.SafeDoor1;
            SafeDoor2Status = OmronManager.PLC.SafeDoor2;
            SafeDoor3Status = OmronManager.PLC.SafeDoor3;
            SafeDoor4Status = OmronManager.PLC.SafeDoor4;
            SafeDoor5Status = OmronManager.PLC.SafeDoor5;
            SafeDoor6Status = OmronManager.PLC.SafeDoor6;
            //Notify();
        }

        public void AllCloseDoor()
        {
            //伪代码，模拟向PLC写入数据
            OmronManager.PLC.SafeDoor1 = false;
            OmronManager.PLC.SafeDoor2 = false;
            OmronManager.PLC.SafeDoor3 = false;
            OmronManager.PLC.SafeDoor4 = false;
            OmronManager.PLC.SafeDoor5 = false;
            OmronManager.PLC.SafeDoor6 = false;
            SafeDoor1Status = OmronManager.PLC.SafeDoor1;
            SafeDoor2Status = OmronManager.PLC.SafeDoor2;
            SafeDoor3Status = OmronManager.PLC.SafeDoor3;
            SafeDoor4Status = OmronManager.PLC.SafeDoor4;
            SafeDoor5Status = OmronManager.PLC.SafeDoor5;
            SafeDoor6Status = OmronManager.PLC.SafeDoor6;
            //Notify();
        }
    }
}