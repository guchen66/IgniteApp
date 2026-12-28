using IgniteApp.Bases;
using IgniteApp.Infrastructure;
using IgniteApp.Interfaces;
using IgniteApp.Shell.Set.Models;
using IgniteShared.Globals.Local;
using IT.Tangdao.Abstractions.FileAccessor;
using IT.Tangdao.Enums;
using Stylet;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MessageBox = HandyControl.Controls.MessageBox;
using IT.Tangdao.Framework.Extensions;
using IT.Tangdao.Extensions;
namespace IgniteApp.Shell.Set.ViewModels
{
    public class ProcessViewModel : ViewModelBase
    {
        #region--常量--

        /// <summary>
        /// 流程配置文件名称。
        /// </summary>
        private const string ProcessFileName = "ProcessItem.xml";

        /// <summary>
        /// 流程配置文件根节点名称，必须与读侧路径保持一致，否则读写断链。
        /// </summary>
        private const string ProcessRootName = "ArrayOfProcessItem";

        /// <summary>
        /// 流程配置文件中的集合元素节点名称。
        /// </summary>
        private const string ProcessItemName = "ProcessItem";

        /// <summary>
        /// 读侧定位流程集合的路径，由根节点名与元素节点名组合而成。
        /// </summary>
        private const string ProcessItemsPath = "$." + ProcessRootName + "." + ProcessItemName;

        #endregion

        #region--属性--
        private BindableCollection<ProcessItem> _processItems;

        public BindableCollection<ProcessItem> ProcessItems
        {
            get => _processItems;
            set => SetAndNotify(ref _processItems, value);
        }

        #endregion

        #region--.ctor--

        public ProcessViewModel()
        {
            InitializalData();
        }

        #endregion

        #region--方法--

        public void InitializalData()
        {
            ProcessItems = GetLocalData();
        }

        public void RefreshProcessData()
        {
            ProcessItems = GetLocalData();
            MessageBox.Success("流程刷新成功");
        }

        /// <summary>
        /// 把当前流程集合写回本地配置。
        /// </summary>
        public void SaveProcessData()
        {
            var filePath = Path.Combine(IgniteInfoLocation.Recipe, ProcessFileName);

            // 写出的结构与读侧路径 $.ArrayOfProcessItem.ProcessItem 一一对应：
            // 根对象为 ArrayOfProcessItem，集合元素为无名子对象（具名会导致 BuildObject 抛「成员重名」）；
            // 子元素由 FromObject 按 ProcessItem 的公开属性自动展开，属性名即节点名，与读侧 ChildText/ChildBool 同名对应。
            var array = ContentElement.Array(ProcessItemName);
            foreach (var item in ProcessItems ?? new BindableCollection<ProcessItem>())
            {
                array.AddChild(ContentElement.FromObject(item));
            }

            var root = ContentElement.Root().AddChild(ContentElement.Object(ProcessRootName).AddChild(array));
            var result = ContentAccess.Writer.Save(filePath, root);
            if (!result.IsSuccess)
            {
                MessageBox.Error("流程保存失败：" + result.Message);
                return;
            }

            MessageBox.Success("流程保存成功");
        }

        private BindableCollection<ProcessItem> GetLocalData()
        {
            var filePath = Path.Combine(IgniteInfoLocation.Recipe, ProcessFileName);

            // 文件缺失时不再创建 0 字节空文件：空文件不具备树能力，LoadTree 同样返回失败，
            // 直接落到「没有配方数据」的空集合即可，省掉无意义的磁盘写入。
            var result = ContentAccess.Reader.LoadTree(filePath);
            var items = result.IsSuccess && result.Data != null ? ReadProcessItems(result.Data) : new List<ProcessItem>();

            // 只负责构造，赋值与变更通知统一由调用方经 ProcessItems 属性完成，避免重复通知。
            return new BindableCollection<ProcessItem>(items);
        }

        /// <summary>
        /// 从树内容读取流程集合。
        /// 多个 ProcessItem 节点被解析成数组、只剩一个节点时退化为对象，节点视图由 Elements 统一平展。
        /// </summary>
        /// <param name="tree">ProcessItem.xml 的树内容。</param>
        /// <returns>流程集合；节点缺失时返回空集合。</returns>
        private static List<ProcessItem> ReadProcessItems(ITreeContent tree)
        {
            var nodes = tree.Nodes(ProcessItemsPath);
            if (!nodes.IsSuccess || nodes.Data == null)
            {
                return new List<ProcessItem>();
            }

            return nodes.Data
                .SelectMany(node => node.Elements())
                .Select(ToProcessItem)
                .ToList();
        }


        /// <summary>
        /// 把 ProcessItem 元素节点映射成实例。
        /// </summary>
        /// <param name="node">ProcessItem 元素节点。</param>
        /// <returns>按节点文本构造的流程对象。</returns>
        private static ProcessItem ToProcessItem(IContentNode node)
        {
            return new ProcessItem
            {
                Name = node.ChildText("Name"),
                IsFeeding = node.ChildBool("IsFeeding"),
                IsBoardMade = node.ChildBool("IsBoardMade"),
                IsBoardCheck = node.ChildBool("IsBoardCheck"),
                IsSeal = node.ChildBool("IsSeal"),
                IsSafe = node.ChildBool("IsSafe"),
                IsCharge = node.ChildBool("IsCharge"),
                IsBlanking = node.ChildBool("IsBlanking"),
            };
        }

        #endregion
    }
}