using IgniteApp.Bases;
using IgniteApp.Shell.Set.Models;
using IgniteShared.Globals.Local;
using IT.Tangdao.Abstractions.FileAccessor;
using IT.Tangdao.Commands;
using IT.Tangdao.Framework.Commands;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Input;

namespace IgniteApp.Shell.Set.ViewModels
{
    /// <summary>
    /// 轴参数设置视图模型。
    /// <para>
    /// 数据源由 <see cref="AxisProvider"/> 统一提供：XAML 通过 ObjectDataProvider 取到进程内唯一实例负责呈现，
    /// 视图模型引用同一个实例负责命令与汇总，两者操作的是同一份数据。
    /// </para>
    /// </summary>
    public class AxisArgsViewModel : ViewModelBase
    {
        #region--字段--

        /// <summary>坐标轴数据源，与 XAML 中 MyAxis 指向同一个实例。</summary>
        private readonly AxisProvider _axes;

        #endregion

        #region--属性--

        /// <summary>坐标轴集合。</summary>
        public AxisProvider Axes
        {
            get { return _axes; }
        }

        /// <summary>汇总信息：轴总数与已使能轴数，随集合与使能状态变化刷新。</summary>
        public string Summary
        {
            get { return string.Format("共 {0} 轴，已使能 {1} 轴", _axes.Count, _axes.Count(axis => axis.Enabled)); }
        }

        /// <summary>把单个轴移动到目标位置，命令参数为 <see cref="AxisItem"/>。</summary>
        public ICommand MoveCommand { get; private set; }

        /// <summary>重新从配置文件装载坐标轴。</summary>
        public ICommand ReloadCommand { get; private set; }

        public ICommand SaveCommand { get; set; }

        #endregion

        #region--.ctor--

        /// <summary>使用进程内共享的数据源构造。</summary>
        public AxisArgsViewModel(): this(AxisProvider.Instance)
        {
        }

        /// <summary>指定数据源构造，便于测试或换源。</summary>
        /// <param name="axes">坐标轴数据源，传 null 时回退到共享实例。</param>
        public AxisArgsViewModel(AxisProvider axes)
        {
            _axes = axes ?? AxisProvider.Instance;

            MoveCommand = new TangdaoCommand<AxisItem>(MoveAxis, CanMoveAxis);
            ReloadCommand = new TangdaoCommand<object>(parameter => Reload());
            SaveCommand = new TangdaoCommand(ExecuteSave);
            Subscribe();
        }



        #endregion

        #region--方法--

        /// <summary>移动按钮可用条件：行数据存在且该轴已使能。</summary>
        /// <param name="axis">行数据。</param>
        /// <returns>可执行时返回 true。</returns>
        private bool CanMoveAxis(AxisItem axis)
        {
            return axis != null && axis.Enabled;
        }

        /// <summary>
        /// 校验软限位后下发移动指令。
        /// <para>当前只更新行内状态，真正下发位置指令请替换 TODO 处实现。</para>
        /// </summary>
        /// <param name="axis">待移动的轴。</param>
        private void MoveAxis(AxisItem axis)
        {
            if (axis == null)
            {
                return;
            }

            if (axis.TargetPosition < axis.MinLimit || axis.TargetPosition > axis.MaxLimit)
            {
                axis.Status = string.Format("目标 {0:0.###} 超出软限位 [{1:0.###}, {2:0.###}]",
                    axis.TargetPosition, axis.MinLimit, axis.MaxLimit);
                return;
            }

            // TODO 在此调用运动控制卡下发定位指令，位置回读后刷新 Status
            axis.Status = string.Format("移动到 {0:0.###}", axis.TargetPosition);
        }

        /// <summary>清空后重新装载数据源。</summary>
        private void Reload()
        {
            _axes.Clear();
            _axes.InitializalData();
        }

        /// <summary>订阅集合与元素变化，用于刷新汇总信息。</summary>
        private void Subscribe()
        {
            _axes.CollectionChanged += OnAxesCollectionChanged;
            SubscribeItems();
        }

        /// <summary>逐项订阅元素属性变化，先减后加避免重复订阅。</summary>
        private void SubscribeItems()
        {
            foreach (var axis in _axes)
            {
                axis.PropertyChanged -= OnAxisPropertyChanged;
                axis.PropertyChanged += OnAxisPropertyChanged;
            }
        }

        /// <summary>集合变化时同步元素订阅并刷新汇总。</summary>
        private void OnAxesCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            // Clear / Refresh 触发 Reset，此时 OldItems 与 NewItems 均为 null，直接整体重订阅
            if (e.Action == NotifyCollectionChangedAction.Reset)
            {
                SubscribeItems();
            }
            else
            {
                if (e.OldItems != null)
                {
                    foreach (AxisItem axis in e.OldItems)
                    {
                        axis.PropertyChanged -= OnAxisPropertyChanged;
                    }
                }

                if (e.NewItems != null)
                {
                    foreach (AxisItem axis in e.NewItems)
                    {
                        axis.PropertyChanged += OnAxisPropertyChanged;
                    }
                }
            }

            NotifyOfPropertyChange(nameof(Summary));
        }

        /// <summary>使能状态变化时刷新汇总。</summary>
        private void OnAxisPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(AxisItem.Enabled))
            {
                NotifyOfPropertyChange(nameof(Summary));
            }
        }

        private void ExecuteSave()
        {

            var array = ContentElement.Array(CommonInfo.AxisElementName);
            foreach (var item in _axes)
            {
                array.AddChild(ToElement(item));
            }
            var foldPath = Path.Combine(IgniteInfoLocation.Recipe, CommonInfo.AxisFileName);

            var s1=ContentAccess.Reader.Load(foldPath);
            var root = ContentElement.Root().AddChild(ContentElement.Object(CommonInfo.AxisRootName).AddChild(array));
            var result = ContentAccess.Writer.Save(foldPath, root);
        }
        private static IContentElement ToElement(AxisItem item)
        {
            return ContentElement.AnonymousObject()
                .AddChild(ContentElement.Value("AxisNo", item.AxisNo))
                .AddChild(ContentElement.Value("AxisName", item.AxisName))
                .AddChild(ContentElement.Value("Enabled", item.Enabled))
                .AddChild(ContentElement.Value("MinLimit", item.MinLimit))
                .AddChild(ContentElement.Value("MaxLimit", item.MaxLimit))
                .AddChild(ContentElement.Value("TargetPosition", item.TargetPosition))
                .AddChild(ContentElement.Value("Acceleration", item.Acceleration))
                .AddChild(ContentElement.Value("Deceleration", item.Deceleration))
                .AddChild(ContentElement.Value("Status", item.Status));
        }
        #endregion
    }
}
