using IgniteApp.Bases;
using IgniteApp.Infrastructure;
using IgniteApp.Interfaces;
using IgniteApp.Shell.Set.Models;
using IgniteShared.Globals.Local;
using IT.Tangdao.Framework.Abstractions.FileAccessor;
using IT.Tangdao.Framework.Enums;
using Stylet;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using MessageBox = HandyControl.Controls.MessageBox;
using IT.Tangdao.Framework.Extensions;
namespace IgniteApp.Shell.Set.ViewModels
{
    public class ProcessViewModel : ViewModelBase
    {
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
            ProcessItems.Refresh();
            MessageBox.Success("流程刷新成功");
        }

        public void SaveProcessData()
        {
            var foldPath = Path.Combine(IgniteInfoLocation.Recipe, "ProcessItem.xml");
            //将数据写成XML格式保存在本地
            //根节点为 ArrayOfProcessItem，集合元素节点为 ProcessItem，
            //写出的结构与读侧路径 $.ArrayOfProcessItem.ProcessItem 一一对应
            var document = new XDocument(
                new XElement(
                    "ArrayOfProcessItem",
                    (ProcessItems ?? new BindableCollection<ProcessItem>())
                        .Select(item => new XElement(
                            "ProcessItem",
                            new XElement("Name", item.Name),
                            new XElement("IsFeeding", XmlConvert.ToString(item.IsFeeding)),
                            new XElement("IsBoardMade", XmlConvert.ToString(item.IsBoardMade)),
                            new XElement("IsBoardCheck", XmlConvert.ToString(item.IsBoardCheck)),
                            new XElement("IsSeal", XmlConvert.ToString(item.IsSeal)),
                            new XElement("IsSafe", XmlConvert.ToString(item.IsSafe)),
                            new XElement("IsCharge", XmlConvert.ToString(item.IsCharge)),
                            new XElement("IsBlanking", XmlConvert.ToString(item.IsBlanking))))));

            var directory = Path.GetDirectoryName(foldPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            document.Save(foldPath);
            MessageBox.Success("流程保存成功");
        }

        private BindableCollection<ProcessItem> GetLocalData()
        {
            var foldPath = Path.Combine(IgniteInfoLocation.Recipe, "ProcessItem.xml");
            if (!File.Exists(foldPath))
            {
                using (File.Create(foldPath))
                {

                }
               
            }

            // 空文件或非结构化内容不具备树能力，LoadTree 直接返回失败，此时保持「没有配方数据」的空集合
            var result = ContentAccess.Reader.LoadTree(foldPath);
            var items = result.IsSuccess && result.Data != null ? ReadProcessItems(result.Data) : new List<ProcessItem>();

            ProcessItems = new BindableCollection<ProcessItem>(items);
            return ProcessItems;
        }

        /// <summary>
        /// 从树内容读取流程集合。
        /// 多个 ProcessItem 节点被解析成数组、只剩一个节点时退化为对象，节点视图由 Elements 统一平展。
        /// </summary>
        /// <param name="tree">ProcessItem.xml 的树内容。</param>
        /// <returns>流程集合；节点缺失时返回空集合。</returns>
        private static List<ProcessItem> ReadProcessItems(ITreeContent tree)
        {
            const string path = "$.ArrayOfProcessItem.ProcessItem";

            var nodes = tree.Nodes(path);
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