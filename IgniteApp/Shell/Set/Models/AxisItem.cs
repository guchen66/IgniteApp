using IgniteApp.Infrastructure;
using IgniteShared.Entitys;
using IgniteShared.Globals.Local;
using IT.Tangdao.Abstractions.FileAccessor;
using IT.Tangdao.Abstractions.Loggers;
using IT.Tangdao.Abstractions.Results;
using IT.Tangdao.Collections;
using IT.Tangdao.Enums;
using IT.Tangdao.Extensions;
using IT.Tangdao.Framework.Collections;using IT.Tangdao.Framework.Extensions;using IT.Tangdao.Framework.Infrastructure;using IT.Tangdao.Framework.Markup;
using IT.Tangdao.Framework.Mvvm;
using IT.Tangdao.Infrastructure;
using IT.Tangdao.Serializers;
using Newtonsoft.Json.Linq;
using Stylet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Dynamic;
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
        /// 坐标轴集合的读取路径。
        /// </summary>
        private const string AxisPath = "$." + CommonInfo.AxisRootName + "." + CommonInfo.AxisElementName;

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
            //TestReadFirstAxisItem();
        }

        public void InitializalData()
        {
            
            var foldPath = Path.Combine(IgniteInfoLocation.Recipe, CommonInfo.AxisFileName);
            var result = ContentAccess.Reader.LoadTree(foldPath);

            if (result.IsSuccess && result.Data != null)
            {
                ITreeContent d1=result.Data;
                var v1=d1.SelectNode("$.ArrayOfAxisItem.AxisItem[0]");
                var v2 = d1.SelectNode("$.ArrayOfAxisItem.AxisItem[0].AxisName");

                var axisNames = d1.Nodes("$.ArrayOfAxisItem.AxisItem").Data
                                  .SelectMany(node => node.Elements())                
                                  .Select(item => item.ChildText("AxisName"))          
                                  .ToList();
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
            var array = ContentElement.Array(CommonInfo.AxisElementName);
            foreach (var item in this)
            {
                array.AddChild(ToElement(item));
            }

            var root = ContentElement.Root().AddChild(ContentElement.Object(CommonInfo.AxisRootName).AddChild(array));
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
            if (tree == null)
            {
                return new List<AxisItem>();
            }

            // 多元素形态：AxisItem 节点为数组
            ResponseResult<List<AxisItem>> multiResult = tree.SelectNode<List<AxisItem>>(AxisPath);
            if (multiResult.IsSuccess && multiResult.Data != null)
            {
                return multiResult.Data;
            }

            // 单元素形态：AxisItem 节点为单一对象
            ResponseResult<AxisItem> singleResult = tree.SelectNode<AxisItem>(AxisPath);
            if (singleResult.IsSuccess && singleResult.Data != null)
            {
                return new List<AxisItem> { singleResult.Data };
            }

            return new List<AxisItem>();
        }


        /// <summary>
        /// 测试用：读取 AxisInfo.xml 中第一个 AxisItem 节点，并逐个演示读取层的全部 API。
        /// <para>覆盖范围：LoadTree / Load / Load&lt;T&gt; / LoadTable / LoadKeyValue、ITreeContent 的五个方法、
        /// IContentNode 的取值能力、ContentNodeExtension 的便利方法、ResponseResultPipelineExtension 的六个方法。</para>
        /// <para>运行方式：直接调用 AxisProvider.Instance.TestReadFirstAxisItem()，结果同时写入日志与 VS 输出窗口。</para>
        /// </summary>
        public void TestReadFirstAxisItem()
        {
            const string tag = "[AxisProvider.Test]";

            // 目标文件与第一个 AxisItem 的 JSONPath（XML 已按 SerializeXmlNode 规则转成 JToken 视图）
            string filePath = Path.Combine(IgniteInfoLocation.Recipe, CommonInfo.AxisFileName);
            string firstItemPath = AxisPath + "[0]";
            Echo(tag + " 目标文件：" + filePath);
            Echo(tag + " 首个节点路径：" + firstItemPath);

            // ① LoadTree：整条链路上唯一一次读盘，后续全部为内存操作
            var loaded = ContentAccess.Reader.LoadTree(filePath);

            var data1 = loaded.Data.Nodes("$.ArrayOfAxisItem.AxisItem").Data;
            Echo(string.Format("{0} ① LoadTree IsSuccess={1} Message={2}", tag, loaded.IsSuccess, loaded.Message));
            if (!loaded.IsSuccess || loaded.Data == null)
            {
                Logger.Error(tag + " LoadTree 失败，后续测试中止。");
                return;
            }
            ITreeContent tree = loaded.Data;

            // ①-b IContent 的公共成员：SourceType / RawText / Root
            Echo(string.Format("{0} ①-b SourceType={1} RawText长度={2} Root的JTokenType={3}",
                tag, tree.SourceType, tree.RawText == null ? 0 : tree.RawText.Length, tree.Root == null ? "null" : tree.Root.Type.ToString()));

            // ② SelectNode：命中单个节点，返回 JToken，保留原始 JSON 类型
            var single = tree.SelectNode(firstItemPath + ".AxisName");
            Echo(string.Format("{0} ② SelectNode(AxisName) IsSuccess={1} JTokenType={2} Message={3}",
                tag, single.IsSuccess, single.Data == null ? "null" : single.Data.Type.ToString(), single.Message));

            // ②-b SelectNode 边界：空路径与 "$" 都返回根节点
            var rootByEmpty = tree.SelectNode(string.Empty);
            var rootByDollar = tree.SelectNode("$");
            Echo(string.Format("{0} ②-b SelectNode(\"\") IsSuccess={1} JTokenType={2}；SelectNode(\"$\") IsSuccess={3}",
                tag, rootByEmpty.IsSuccess, rootByEmpty.Data == null ? "null" : rootByEmpty.Data.Type.ToString(), rootByDollar.IsSuccess));

            // ②-c SelectNode 失败分支：路径不存在 → "未找到匹配路径"；路径多匹配 → "路径表达式无效"
            var notFound = tree.SelectNode("$.NotExist.Node");
            var multiHit = tree.SelectNode("$..AxisName");
            Echo(string.Format("{0} ②-c SelectNode(不存在) IsSuccess={1} Message={2}", tag, notFound.IsSuccess, notFound.Message));
            Echo(string.Format("{0} ②-c SelectNode(多匹配 $..AxisName) IsSuccess={1} Message={2}", tag, multiHit.IsSuccess, multiHit.Message));

            // ③ GetValue：只取文本，标量返回原值，结构节点返回压缩后的 JSON 字符串
            var axisNameText = tree.GetValue(firstItemPath + ".AxisName");
            var structText = tree.GetValue(firstItemPath);
            Echo(string.Format("{0} ③ GetValue(AxisName) IsSuccess={1} 值={2} 长度={3}",
                tag, axisNameText.IsSuccess, axisNameText.Data, axisNameText.Data == null ? 0 : axisNameText.Data.Length));
            Echo(string.Format("{0} ③-b GetValue(整个 AxisItem 节点) IsSuccess={1} 前缀={2}",
                tag, structText.IsSuccess, structText.Data == null ? "null" : structText.Data.Substring(0, Math.Min(80, structText.Data.Length))));

            // ③-c GetValue 的边界：多匹配同样走失败分支
            var valueMulti = tree.GetValue("$..AxisName");
            Echo(string.Format("{0} ③-c GetValue(多匹配) IsSuccess={1} Message={2}", tag, valueMulti.IsSuccess, valueMulti.Message));

            // ④ SelectNode<T>：强类型取值，内部是 JToken.ToObject<T>()
            var targetPosition = tree.SelectNode<double>(firstItemPath + ".TargetPosition");
            var maxLimit = tree.SelectNode<double>(firstItemPath + ".MaxLimit");
            var axisNo = tree.SelectNode<int>(firstItemPath + ".AxisNo");
            Echo(string.Format("{0} ④ SelectNode<double>(TargetPosition) IsSuccess={1} 值={2}", tag, targetPosition.IsSuccess, targetPosition.Data));
            Echo(string.Format("{0} ④ SelectNode<double>(MaxLimit) IsSuccess={1} 值={2}", tag, maxLimit.IsSuccess, maxLimit.Data));
            Echo(string.Format("{0} ④ SelectNode<int>(AxisNo) IsSuccess={1} 值={2}", tag, axisNo.IsSuccess, axisNo.Data));

            // ④-b 反面验证：SelectNode<T> 只捕获 JsonException，转换异常（FormatException）会直接抛出
            try
            {
                var wrongType = tree.SelectNode<int>(firstItemPath + ".AxisName");
                Echo(string.Format("{0} ④-b SelectNode<int>(AxisName) 未抛异常 IsSuccess={1} Message={2}", tag, wrongType.IsSuccess, wrongType.Message));
            }
            catch (Exception ex)
            {
                Echo(string.Format("{0} ④-b SelectNode<int>(AxisName) 抛出 {1}：{2}", tag, ex.GetType().Name, ex.Message));
            }

            // ⑤ SelectNodes：多节点集合，递归与过滤两种典型写法
            var allNames = tree.SelectNodes("$..AxisName");
            Echo(string.Format("{0} ⑤ SelectNodes($..AxisName) IsSuccess={1} 数量={2}",
                tag, allNames.IsSuccess, allNames.Data == null ? 0 : allNames.Data.Count));

            string filterPath = string.Format("$.{0}.{1}[?(@.AxisName=='Load')].MaxLimit", CommonInfo.AxisRootName, CommonInfo.AxisElementName);
            var filtered = tree.SelectNodes(filterPath);
            Echo(string.Format("{0} ⑤-b SelectNodes(过滤 AxisName=='Load') 数量={1} 值={2}",
                tag, filtered.Data == null ? 0 : filtered.Data.Count,
                filtered.Data == null ? "null" : string.Join(",", filtered.Data.Select(token => token.ToString()))));

            // ⑤-c 空路径在 SelectNodes 里属于语法错误，与 SelectNode 的行为不同
            var emptyNodes = tree.SelectNodes(string.Empty);
            Echo(string.Format("{0} ⑤-c SelectNodes(\"\") IsSuccess={1} Message={2}", tag, emptyNodes.IsSuccess, emptyNodes.Message));

            // ⑥ Nodes：容器路径只返回 1 个容器节点，加 [*] 才展开成 10 个元素
            var containerNodes = tree.Nodes(AxisPath);
            var elementNodes = tree.Nodes(AxisPath + "[*]");
            Echo(string.Format("{0} ⑥ Nodes(容器路径) 数量={1} 首个Name={2}",
                tag, containerNodes.Data == null ? 0 : containerNodes.Data.Count,
                containerNodes.Data == null ? "null" : containerNodes.Data[0].Name));
            Echo(string.Format("{0} ⑥-b Nodes([*]) 数量={1} 首个Name={2}",
                tag, elementNodes.Data == null ? 0 : elementNodes.Data.Count,
                elementNodes.Data == null ? "null" : elementNodes.Data[0].Name));

            // ⑥-c Nodes("") 返回根视图，根节点没有 Name
            var rootNodes = tree.Nodes(string.Empty);
            Echo(string.Format("{0} ⑥-c Nodes(\"\") 数量={1} 首个Name为null={2}",
                tag, rootNodes.Data == null ? 0 : rootNodes.Data.Count,
                rootNodes.Data == null ? "null" : (rootNodes.Data[0].Name == null).ToString()));

            if (elementNodes.Data == null || elementNodes.Data.Count == 0)
            {
                Logger.Error(tag + " 未取到 AxisItem 元素，节点相关测试中止。");
                return;
            }

            // ⑦ ContentNodeExtension.Elements：把容器节点展开成元素序列，与 [*] 写法等价
            var expanded = containerNodes.Data[0].Elements().ToList();
            Echo(string.Format("{0} ⑦ Elements(容器节点) 数量={1} 首个Name={2}", tag, expanded.Count, expanded[0].Name));

            // ⑧ IContentNode 的结构访问：Name / Value / Children / Descendants / IsAttribute / Attribute
            IContentNode firstElement = elementNodes.Data[0];
            Echo(string.Format("{0} ⑧ 首个元素 Name={1} Value为空={2} IsAttribute={3} Children={4} Descendants={5}",
                tag, firstElement.Name, (firstElement.Value == null).ToString(), firstElement.IsAttribute,
                firstElement.Children().Count, firstElement.Descendants().Count));
            Echo(string.Format("{0} ⑧-b Attribute(\"id\") 返回={1}（纯元素 XML 没有属性，故为 null）",
                tag, firstElement.Attribute("id") ?? "null"));

            // ⑨ 便利取值方法：ChildText / ChildDouble / ChildBool，内部按 @ 前缀与 #text 规则处理
            Echo(string.Format("{0} ⑨ ChildText AxisName={1} Status={2}", tag,
                firstElement.ChildText("AxisName"), firstElement.ChildText("Status")));
            Echo(string.Format("{0} ⑨-b ChildDouble AxisNo={1} MaxLimit={2} TargetPosition={3}", tag,
                firstElement.ChildDouble("AxisNo"), firstElement.ChildDouble("MaxLimit"), firstElement.ChildDouble("TargetPosition")));
            Echo(string.Format("{0} ⑨-c ChildBool Enabled={1}", tag, firstElement.ChildBool("Enabled")));

            // ⑩ 管道组合：Tap 记录过程、Bind 换段、Ensure 断言、Map 转换，任一环节失败自动短路
            var pipeline = ContentAccess.Reader.LoadTree(filePath)
                .Tap(loadedTree => Echo(tag + " ⑩ Tap：LoadTree 成功，进入节点定位"))
                .Bind(loadedTree => loadedTree.Nodes(AxisPath + "[*]"))
                .Ensure(nodes => nodes.Count > 0, "断言失败：AxisInfo.xml 中未找到 AxisItem 节点")
                .Map(nodes => nodes[0])
                .Map(FromNode);
            Echo(string.Format("{0} ⑩ 管道结果 IsSuccess={1} Message={2} AxisName={3} TargetPosition={4}",
                tag, pipeline.IsSuccess, pipeline.Message,
                pipeline.Data == null ? "null" : pipeline.Data.AxisName,
                pipeline.Data == null ? 0 : pipeline.Data.TargetPosition));

            // ⑪ Ensure 失败演示：路径不存在时 SelectNodes 返回空集合（成功），断言在这里拦下
            var guarded = ContentAccess.Reader.LoadTree(filePath)
                .Bind(loadedTree => loadedTree.SelectNodes("$.NotExist.Key"))
                .Ensure(nodes => nodes.Count == 1, "断言失败：期望 1 个节点，实际 0 个");
            Echo(string.Format("{0} ⑪ Ensure(失败分支) IsSuccess={1} Message={2}", tag, guarded.IsSuccess, guarded.Message));

            // ⑫ Sequence：多个结果合并，全部成功才产出列表
            var sequenceOk = new[]
            {
                tree.SelectNode<double>(firstItemPath + ".MaxLimit"),
                tree.SelectNode<double>(firstItemPath + ".TargetPosition"),
                tree.SelectNode<double>(firstItemPath + ".Acceleration")
            }.Sequence();
            Echo(string.Format("{0} ⑫ Sequence(全部成功) IsSuccess={1} 数量={2} 值={3}",
                tag, sequenceOk.IsSuccess, sequenceOk.Data == null ? 0 : sequenceOk.Data.Count,
                sequenceOk.Data == null ? "null" : string.Join(",", sequenceOk.Data)));

            // ⑫-b Sequence 遇首个失败即返回该项的信息（GetValue 失败 → Map 传递失败 → Sequence 短路）
            var sequenceFail = new[]
            {
                tree.SelectNode<double>(firstItemPath + ".MaxLimit"),
                tree.GetValue("$.NotExist.Value").Map(text => 0d)
            }.Sequence();
            Echo(string.Format("{0} ⑫-b Sequence(含失败项) IsSuccess={1} Message={2}", tag, sequenceFail.IsSuccess, sequenceFail.Message));

            // ⑬ ToGeneric：把非泛型结果并入泛型管道；成功时数据是 default(T)，只用于统一返回类型
            var nonGeneric = ResponseResult.Failure("模拟非泛型失败，仅用于演示 ToGeneric");
            var converted = nonGeneric.ToGeneric<AxisItem>();
            Echo(string.Format("{0} ⑬ ToGeneric(失败源) IsSuccess={1} Message={2} Data为空={3}",
                tag, converted.IsSuccess, converted.Message, (converted.Data == null).ToString()));

            // ⑭ 其它加载入口：Load / Load<T> / LoadTable / LoadKeyValue
            var loadedPlain = ContentAccess.Reader.Load(filePath);
            var loadedCapability = ContentAccess.Reader.Load<ITreeContent>(filePath);
            var loadedTable = ContentAccess.Reader.LoadTable(filePath);
            var loadedKeyValue = ContentAccess.Reader.LoadKeyValue(filePath);
            Echo(string.Format("{0} ⑭ Load IsSuccess={1} Message={2}", tag, loadedPlain.IsSuccess, loadedPlain.Message));
            Echo(string.Format("{0} ⑭ Load<ITreeContent> IsSuccess={1} Message={2}", tag, loadedCapability.IsSuccess, loadedCapability.Message));
            Echo(string.Format("{0} ⑭ LoadTable IsSuccess={1} Message={2}", tag, loadedTable.IsSuccess, loadedTable.Message));
            Echo(string.Format("{0} ⑭ LoadKeyValue IsSuccess={1} Message={2}", tag, loadedKeyValue.IsSuccess, loadedKeyValue.Message));

            // ⑭-b LoadTable 对 XML 的表现：根被当成一行，故 Query<T> 在 XML 场景不可用
            if (loadedTable.IsSuccess && loadedTable.Data != null)
            {
                var rows = loadedTable.Data.GetRows();
                var columns = loadedTable.Data.GetColumns();
                Echo(string.Format("{0} ⑭-b LoadTable.GetRows IsSuccess={1} 行数={2}；GetColumns IsSuccess={3} 列名={4}",
                    tag, rows.IsSuccess, rows.Data == null ? 0 : rows.Data.Count,
                    columns.IsSuccess, columns.Data == null ? "null" : string.Join(",", columns.Data)));
            }

            // ⑮ 结果与预期值对照（AxisInfo.xml 第一个 AxisItem 的真实内容）
            var result = pipeline.Data;
            if (result != null)
            {
                bool allMatch = result.AxisNo == 1
                    && result.AxisName == "Load"
                    && !result.Enabled
                    && Math.Abs(result.MinLimit - 0) < 1e-9
                    && Math.Abs(result.MaxLimit - 1000) < 1e-9
                    && Math.Abs(result.TargetPosition - 170.2509) < 1e-9
                    && Math.Abs(result.Acceleration - 500) < 1e-9
                    && Math.Abs(result.Deceleration - 500) < 1e-9
                    && result.Status == "就绪";

                Echo(string.Format("{0} ⑮ 读取结果 AxisNo={1} AxisName={2} Enabled={3} MinLimit={4} MaxLimit={5} TargetPosition={6} Acceleration={7} Deceleration={8} Status={9}",
                    tag, result.AxisNo, result.AxisName, result.Enabled, result.MinLimit, result.MaxLimit,
                    result.TargetPosition, result.Acceleration, result.Deceleration, result.Status));
                Echo(string.Format("{0} ⑮ 与预期值一致={1}", tag, allMatch));
            }

            Echo(tag + " 测试结束。");
        }

        /// <summary>
        /// 把内容节点映射为 AxisItem，供管道与测试方法复用。
        /// </summary>
        /// <param name="node">单个 AxisItem 的元素节点。</param>
        /// <returns>轴数据对象。</returns>
        private static AxisItem FromNode(IContentNode node)
        {
            return new AxisItem
            {
                AxisNo = (int)node.ChildDouble("AxisNo"),
                AxisName = node.ChildText("AxisName") ?? string.Empty,
                Enabled = node.ChildBool("Enabled"),
                MinLimit = node.ChildDouble("MinLimit"),
                MaxLimit = node.ChildDouble("MaxLimit"),
                TargetPosition = node.ChildDouble("TargetPosition"),
                Acceleration = node.ChildDouble("Acceleration"),
                Deceleration = node.ChildDouble("Deceleration"),
                Status = node.ChildText("Status") ?? "就绪"
            };
        }

        /// <summary>
        /// 测试输出通道：同时写日志文件与调试输出窗口。
        /// </summary>
        /// <param name="message">输出内容。</param>
        private static void Echo(string message)
        {
            Logger.Info(message);
            Console.WriteLine(message);
        }

    }
}