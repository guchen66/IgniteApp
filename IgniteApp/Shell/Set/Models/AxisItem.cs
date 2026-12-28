using IgniteApp.Infrastructure;
using IgniteShared.Entitys;
using IgniteShared.Globals.Local;
using IT.Tangdao.Abstractions.FileAccessor;
using IT.Tangdao.Abstractions.Loggers;
using IT.Tangdao.Framework.Collections;using IT.Tangdao.Collections;
using IT.Tangdao.Enums;
using IT.Tangdao.Framework.Extensions;using IT.Tangdao.Extensions;
using IT.Tangdao.Framework.Infrastructure;using IT.Tangdao.Infrastructure;
using IT.Tangdao.Framework.Mvvm;
using IT.Tangdao.Serializers;
using Stylet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace IgniteApp.Shell.Set.Models
{
    public class AxisItem : ViewModelBase
    {
        private int _axisNo;
        private string _axisName = "";
        private bool _enabled;
        private double _minLimit;
        private double _maxLimit;
        private double _targetPosition;
        private double _acceleration;
        private double _deceleration;
        private string _status = "就绪";

        public int AxisNo
        {
            get => _axisNo;
            set => SetProperty(ref _axisNo,value);
        }

        public string AxisName
        {
            get => _axisName;
            set => SetProperty(ref _axisName, value);
        }

        public bool Enabled
        {
            get => _enabled;
            set => SetProperty(ref _enabled, value);
        }

        public double MinLimit
        {
            get => _minLimit;
            set => SetProperty(ref _minLimit, value);
        }

        public double MaxLimit
        {
            get => _maxLimit;
            set => SetProperty(ref _maxLimit, value);
        }

        public double TargetPosition
        {
            get => _targetPosition;
            set => SetProperty(ref _targetPosition, value);
        }

        /// <summary>
        /// 加速度，单位 mm/s²。
        /// </summary>
        public double Acceleration
        {
            get => _acceleration;
            set => SetProperty(ref _acceleration, value);
        }

        /// <summary>
        /// 减速度，单位 mm/s²。
        /// </summary>
        public double Deceleration
        {
            get => _deceleration;
            set => SetProperty(ref _deceleration, value);
        }

        public string Status
        {
            get => _status;
            set => SetProperty(ref _status, value);
        }

    }

    /// <summary>
    /// 模拟数据，后期从数据库获取或者从本地获取
    /// </summary>
    public class AxisProvider : ObservableCollection<AxisItem>
    {
        /// <summary>
        /// 坐标轴配置文件名称。
        /// </summary>
        private const string AxisFileName = "AxisInfo.xml";
        /// <summary>
        /// 坐标轴配置的根节点名。
        /// </summary>
        private const string AxisRootName = "ArrayOfAxisItem";
        /// <summary>
        /// 单个坐标轴的节点名。
        /// </summary>
        private const string AxisElementName = "AxisItem";
        /// <summary>
        /// 坐标轴集合的读取路径。
        /// </summary>
        private const string AxisPath = "$." + AxisRootName + "." + AxisElementName;

        private List<AxisItem> AxisItems = new List<AxisItem>();
        private static readonly ITangdaoLogger Logger = TangdaoLogger.Get(typeof(AxisProvider));

        /// <summary>进程内唯一实例的延迟持有者，避免类型初始化阶段读盘。</summary>
        private static readonly Lazy<AxisProvider> LazyInstance = new Lazy<AxisProvider>(() => new AxisProvider());

        /// <summary>
        /// 进程内共享的数据源。
        /// <para>多处引用同一实例，避免每处 new 都重复读取 AxisInfo.xml，也保证界面与视图模型看到的是同一份数据。</para>
        /// </summary>
        public static AxisProvider Instance
        {
            get { return LazyInstance.Value; }
        }

        /// <summary>
        /// 供 XAML 的 ObjectDataProvider 调用，objectType 与 methodName 配合时的静态入口。
        /// </summary>
        /// <returns>进程内共享的数据源实例。</returns>
        public static AxisProvider CreateInstance()
        {
            return Instance;
        }
       
        public AxisProvider()
        {
            InitializalData();
        }

        public void InitializalData()
        {
            var foldPath = Path.Combine(IgniteInfoLocation.Recipe, AxisFileName);
            var result = ContentAccess.Reader.LoadTree(foldPath);

            if (result.IsSuccess && result.Data != null)
            {
                var items = ReadAxisItems(result.Data);
                if (items.Count > 0)
                {
                    foreach (var item in items)
                    {
                        Add(item);
                    }

                    return;
                }
            }

            var faker = new TangdaoDataFaker<AxisItem>().Build(10);
            foreach (var item in faker)
            {
                Add(item);
            }

            SaveAxisItems(foldPath);
        }

        /// <summary>
        /// 把当前集合写回坐标轴配置文件。
        /// </summary>
        /// <param name="path">配置文件路径。</param>
        private void SaveAxisItems(string path)
        {
            var array = ContentElement.Array(AxisElementName);
            foreach (var item in this)
            {
                array.AddChild(ToElement(item));
            }

            var root = ContentElement.Root().AddChild(ContentElement.Object(AxisRootName).AddChild(array));
            var result = ContentAccess.Writer.Save(path, root);
            if (!result.IsSuccess)
            {
                Logger.Error("坐标轴配置写入失败：" + result.Message);
            }
        }

        /// <summary>
        /// 把一个坐标轴转换成待写入的内容元素。
        /// </summary>
        /// <param name="item">坐标轴数据。</param>
        /// <returns>内容元素；数组的子元素无需具名。</returns>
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

        /// <summary>
        /// 从树内容读取坐标轴集合。
        /// </summary>
        /// <param name="tree">AxisInfo.xml 的树内容。</param>
        /// <returns>坐标轴集合；节点缺失时返回空集合。</returns>
        private static List<AxisItem> ReadAxisItems(ITreeContent tree)
        {
            var items = new List<AxisItem>();
            var nodes = tree.Nodes(AxisPath);
            if (!nodes.IsSuccess || nodes.Data == null)
            {
                return items;
            }

            foreach (var element in nodes.Data.SelectMany(node => node.Elements()))
            {
                items.Add(new AxisItem
                {
                    AxisNo = (int)element.ChildDouble("AxisNo"),
                    AxisName = element.ChildText("AxisName") ?? string.Empty,
                    Enabled = element.ChildBool("Enabled"),
                    MinLimit = element.ChildDouble("MinLimit"),
                    MaxLimit = element.ChildDouble("MaxLimit"),
                    TargetPosition = element.ChildDouble("TargetPosition"),
                    Acceleration = element.ChildDouble("Acceleration"),
                    Deceleration = element.ChildDouble("Deceleration"),
                    Status = element.ChildText("Status") ?? "就绪",
                });
            }

            return items;
        }
    }
}