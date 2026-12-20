using HandyControl.Controls;
using IgniteApp.Bases;
using IgniteApp.Common;
using IgniteApp.Common.Enums;
using IgniteApp.Infrastructure;
using IgniteApp.Shell.Monitor.Models;
using IgniteApp.Tests;
using Stylet;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace IgniteApp.Shell.Monitor.ViewModels
{
    public class IOMonViewModel : ViewModelBase
    {
        private int _selectItem;

        public int SelectItem
        {
            get => _selectItem;
            set => SetAndNotify(ref _selectItem, value);
        }

        private BindableCollection<IOMonItem> _iOMonItems;

        public BindableCollection<IOMonItem> IOMonItems
        {
            get => _iOMonItems;
            set => SetAndNotify(ref _iOMonItems, value);
        }

        public IOMonViewModel()
        {
            this.Bind(viewModel => viewModel.SelectItem, (obj, sender) => DoExecute());
        }

        private void DoExecute()
        {
            // var s1 = SelectItem;
        }

        public void Search(string selectedItem)
        {
            MessageBox.Show(selectedItem);
        }

        public async void TestSwitch()
        {
            IControlManager manager = ServiceLocator.GetService<IControlManager>();

            // 除发起者（当前按钮）与豁免按钮（停止）外，其余受控按钮全部置灰
            manager.SwitchState(ControlTargets.IgnoreMyself, ControlState.Disabled);

            try
            {
                await Task.Run(() =>
                {
                    // 模拟线扫拍照：真实耗时代码块。3 秒足够肉眼看清按钮灰态，
                    // 验证完成后把 3000 换成相机实际触发+取像+存图的逻辑即可。
                    Debug.WriteLine("[TestSwitch] 开始线扫拍照 ...");
                    Thread.Sleep(3000);
                    Debug.WriteLine("[TestSwitch] 线扫拍照结束");
                });
            }
            finally
            {
                // 还原到被覆盖之前的可用性：只撤销本次覆盖，不把控件状态写死
                manager.SwitchState(ControlTargets.All, ControlState.Restore);
                // 点名控制示例（按需启用）：manager.SwitchState("btnSnapshot;btnExport", ControlState.Enabled);
            }
        }
        protected override void OnActivate()
        {
            base.OnActivate();
            // SelectItem = 0;
        }
    }
}