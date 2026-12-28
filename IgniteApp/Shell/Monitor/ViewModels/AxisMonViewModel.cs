using IgniteApp.Bases;
using IgniteApp.Shell.Set.Models;
using IT.Tangdao.Framework.Commands;using IT.Tangdao.Commands;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;

namespace IgniteApp.Shell.Monitor.ViewModels
{
    /// <summary>
    /// 轴状态监控视图模型。
    /// 数据源统一取自 <see cref="AxisProvider.Instance"/>（即 MainBin\Recipe\AxisInfo.xml），
    /// 与 <see cref="IgniteApp.Shell.Set.ViewModels.AxisArgsViewModel"/> 共用同一份轴集合。
    /// </summary>
    public class AxisMonViewModel : ViewModelBase
    {
        private readonly AxisProvider _axes;
        private AxisItem _selectedAxis;

        public AxisMonViewModel()
            : this(AxisProvider.Instance)
        {
        }

        public AxisMonViewModel(AxisProvider axes)
        {
            _axes = axes ?? AxisProvider.Instance;
            _axes.CollectionChanged += OnAxesCollectionChanged;
            SubscribeItems(_axes);

            SelectedAxis = _axes.FirstOrDefault();

            EnableCommand = new TangdaoCommand<object>(parameter => SetEnabled(true));
            DisableCommand = new TangdaoCommand<object>(parameter => SetEnabled(false));
            HomeCommand = new TangdaoCommand<object>(parameter => SetStatus("回零中"));
            StopCommand = new TangdaoCommand<object>(parameter => SetStatus("就绪"));
            JogPositiveCommand = new TangdaoCommand<object>(parameter => SetStatus("正向点动"));
            JogNegativeCommand = new TangdaoCommand<object>(parameter => SetStatus("反向点动"));
            EmergencyStopCommand = new TangdaoCommand<object>(parameter => SetStatus("急停"));
        }

        /// <summary>
        /// 轴集合，直接引用 AxisProvider.Instance，不另行拷贝。
        /// </summary>
        public AxisProvider Axes => _axes;

        /// <summary>
        /// 当前选中的轴，右侧详情区绑定此对象。
        /// </summary>
        public AxisItem SelectedAxis
        {
            get => _selectedAxis;
            set => SetAndNotify(ref _selectedAxis, value);
        }

        /// <summary>
        /// 轴总数。
        /// </summary>
        public int TotalCount => _axes.Count;

        /// <summary>
        /// 已使能轴数量。
        /// </summary>
        public int EnabledCount => _axes.Count(item => item.Enabled);

        /// <summary>
        /// 未使能轴数量。
        /// </summary>
        public int DisabledCount => TotalCount - EnabledCount;

        /// <summary>
        /// 使能当前轴。
        /// </summary>
        public ICommand EnableCommand { get; private set; }

        /// <summary>
        /// 禁用当前轴。
        /// </summary>
        public ICommand DisableCommand { get; private set; }

        /// <summary>
        /// 回零。
        /// </summary>
        public ICommand HomeCommand { get; private set; }

        /// <summary>
        /// 停止。
        /// </summary>
        public ICommand StopCommand { get; private set; }

        /// <summary>
        /// 正向点动。
        /// </summary>
        public ICommand JogPositiveCommand { get; private set; }

        /// <summary>
        /// 反向点动。
        /// </summary>
        public ICommand JogNegativeCommand { get; private set; }

        /// <summary>
        /// 急停。
        /// </summary>
        public ICommand EmergencyStopCommand { get; private set; }

        /// <summary>
        /// 修改当前轴的使能状态。
        /// </summary>
        private void SetEnabled(bool enabled)
        {
            if (SelectedAxis == null)
            {
                return;
            }

            SelectedAxis.Enabled = enabled;
            SelectedAxis.Status = enabled ? "就绪" : "禁用";
        }

        /// <summary>
        /// 修改当前轴的状态文本。
        /// TODO: 此处仅更新界面状态文本，实际运动控制指令需接入运动控制卡后实现。
        /// </summary>
        private void SetStatus(string status)
        {
            if (SelectedAxis == null)
            {
                return;
            }

            SelectedAxis.Status = status;
        }

        private void OnAxesCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.OldItems != null)
            {
                foreach (AxisItem item in e.OldItems)
                {
                    item.PropertyChanged -= OnAxisPropertyChanged;
                }
            }

            if (e.NewItems != null)
            {
                foreach (AxisItem item in e.NewItems)
                {
                    item.PropertyChanged += OnAxisPropertyChanged;
                }
            }

            NotifyStatistics();
        }

        private void OnAxisPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(AxisItem.Enabled))
            {
                NotifyStatistics();
            }
        }

        private void SubscribeItems(AxisProvider axes)
        {
            foreach (AxisItem item in axes)
            {
                item.PropertyChanged += OnAxisPropertyChanged;
            }
        }

        private void NotifyStatistics()
        {
            NotifyOfPropertyChange(nameof(TotalCount));
            NotifyOfPropertyChange(nameof(EnabledCount));
            NotifyOfPropertyChange(nameof(DisabledCount));
        }
    }
}
