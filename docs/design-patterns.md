---
AIGC:
    Label: "1"
    ContentProducer: 001191440300708461136T1XGW3
    ProduceID: ed0acfc2f7e4b863737d9c8ffdc92049_9c037348f26211f1913e525400dc9a98
    ReservedCode1: SQc6PgHhn1yiBek8+iFppeujoKS7XUBDNKYRnVT3oHBUTgMypNyJKLyxhxVFDbc8SDo90HwrFsz5ILK88NzXinGW37/gSPE6YEJp9QU0AhZ/DQ2yoDMFcL/rI5OguSttEL8Cde8nLE2MTe41NLfKgLPnf5/ISj8D9sdYHup+Nwq0Xluj56kRO/AXU/M=
    ContentPropagator: 001191440300708461136T1XGW3
    PropagateID: ed0acfc2f7e4b863737d9c8ffdc92049_9c037348f26211f1913e525400dc9a98
    ReservedCode2: SQc6PgHhn1yiBek8+iFppeujoKS7XUBDNKYRnVT3oHBUTgMypNyJKLyxhxVFDbc8SDo90HwrFsz5ILK88NzXinGW37/gSPE6YEJp9QU0AhZ/DQ2yoDMFcL/rI5OguSttEL8Cde8nLE2MTe41NLfKgLPnf5/ISj8D9sdYHup+Nwq0Xluj56kRO/AXU/M=
---

﻿# 设计模式参考手册（IgniteApp 实战版）

> 本文不是 IgniteApp 的功能文档，而是一本**可长期复用的"按场景反查"手册**。
> 所有类图均取自 `D:\CSharp Project\ApplyClient\IgniteApp` 解决方案中的**真实代码**（IgniteApp / IgniteAdmin / IgniteDb / IgniteDevices / IgniteShared 五个项目，已排除 obj / bin / MainBin / packages），
> 每个模式都给出了"这个项目里到底是怎么写的"，便于将来在新框架 / 新软件里直接照抄结构。

## 0. 这本手册怎么用

1. **先翻第 1 章场景速查表**：用你手头的需求关键词（"要通知多处"、"要按名字创建对象"、"要隔离数据库"…）反查到推荐模式和章节。
2. **再看对应章节的类图**：图里只保留体现该模式骨架的类与关系，可直接作为新代码的骨架模板。
3. **最后看"要点与易错点"**：这些坑全部来自本项目的真实写法（含反例），比模式定义更有价值。

---

## 1. 场景速查表

| 场景关键词（你脑子里的需求） | 推荐模式 | 章节 |
| --- | --- | --- |
| 全局只能有一个实例：登录用户、菜单表、配置、标定任务 | 单例 Singleton | [2.1](#21-单例singleton) |
| 要按 id / 名字 / 类型创建对象，调用方不想 `new` | 简单工厂 / 工厂方法 | [2.2](#22-工厂方法--简单工厂factory-method--simple-factory) |
| 一个接口要产出"一族"相关对象（一整套页面 / VM） | 抽象工厂 Abstract Factory | [2.3](#23-抽象工厂abstract-factory) |
| 第三方 API、旧接口与现有接口对不上，想统一调用方式 | 适配器 Adapter | [3.1](#31-适配器adapter) |
| 一堆子系统 / 多个设备，要一个简单入口（统一启停、统一跳转） | 外观 Facade | [3.2](#32-外观facade) |
| 相同对象反复创建、只想建一次反复用（委托缓存、界面缓存、名称缓存） | 享元 / 对象缓存 Flyweight | [3.3](#33-享元--对象缓存flyweight) |
| 同一行为多种实现，运行时可替换（连接方式、命名规则） | 策略 Strategy | [4.1](#41-状态--策略state--strategy) |
| 对象行为随内部状态变化，且状态要自动流转（连接失败换下一种） | 状态 State | [4.1](#41-状态--策略state--strategy) |
| 一处变化要通知多处（报警弹窗、状态刷新、数据更新） | 观察者 Observer | [4.2](#42-观察者--发布订阅observer--pubsub) |
| 多个对象互相通信，不想两两相互引用 | 中介者 Mediator | [4.3](#43-中介者mediator) |
| 把一次操作封装成对象（按钮、可暂停/可取消的任务） | 命令 Command | [4.4](#44-命令command) |
| 流程骨架固定、个别步骤由子类决定（工位、导航页基类） | 模板方法 Template Method | [4.5](#45-模板方法template-method) |
| 顺序遍历集合，还要"上一页 / 下一页 / 循环" | 迭代器 Iterator | [4.6](#46-迭代器iterator) |
| 请求沿一串处理器逐级传递（产线工位流水线） | 责任链 Chain of Responsibility | [4.7](#47-责任链chain-of-responsibility流水线变体) |
| 数据访问要隔离，将来换库不动业务代码 | 仓储 Repository | [5.1](#51-仓储repository) |
| 某能力有多个实现/来源，业务只依赖抽象 | 提供者 Provider | [5.2](#52-提供者provider) |
| 静态类里想拿容器实例（能用但不推荐） | 服务定位器 Service Locator | [5.3](#53-服务定位器service-locator) |
| 框架里没找到实例、想知道"什么时候该引入" | —— | [第 6 章](#6-本项目未落地的模式--何时该引入) |

### 1.1 关系判定速记（画图前先过一遍）

| 语义 | Mermaid 写法 | 本项目正例 |
| --- | --- | --- |
| 继承 / 泛化 | `Child --|> Parent` | `BaseDeviceViewModel --|> Screen` |
| 实现接口 | `Class ..|> Interface` | `SerialState ..|> IConnectionState` |
| 组合（强拥有，部分随整体销毁） | `Container *-- Part` | `ElectViewModel *-- ElectAdapter`（VM 关闭时 `Dispose` + `Remove`） |
| 聚合（弱拥有，部分可独立存在） | `Container o-- Part` | `WorkstationManager o-- IWorkstation`（工位由容器创建，管理器只持引用） |
| 依赖（临时使用、方法内使用） | `A ..> B` | `PlcProvider ..> ConnectionContext` |
| 关联（长期持有字段） | `A --> B` | `ElectAdapter --> IElectService` |

> **组合 vs 聚合**的判定口诀：**"整体死了，部分还要不要活？"**
> 要一起死 → 组合 `*--`；能独立活、只是被登记 → 聚合 `o--`。
> 本项目对照：`HeaderItemProvider *-- HeaderItem`（条目生命周期跟随缓存管理器）vs `ConnectionContext o-- IConnectionState`（状态对象可被替换、可复用）。

---

## 2. 创建型

### 2.1 单例（Singleton）

**一句话意图**：保证一个类在进程内只有一个实例，并提供全局访问点。

**适用场景**：全局唯一且被多处共享的状态或服务——当前登录用户、菜单表、配置表、跨页面共享的标定任务上下文。

**本项目实例**（均为 `static Lazy<T>` + `public static` 访问点）：

| 类 | 文件 | 单例对象 | 形式 |
| --- | --- | --- | --- |
| `UserManager` | IgniteAdmin\Managers\Login\UserManager.cs:129-130 | `LoginDto` | `Lazy<LoginDto>` + `public static LoginDto Instance` |
| `HeaderItemProvider` | IgniteApp\Shell\Header\Models\HeaderItem.cs:27 | 自身 | 私有构造 + `Lazy` + `Instance` |
| `HomeMenuProvider` | IgniteApp\Shell\Home\Models\HomeMenuProvider.cs:18 | 自身 | 私有构造 + `Lazy` + `Instance` |
| `CalibrationService` | IgniteApp\Shell\ProcessParame\Models\HistoryDataManager.cs:34 | 自身 | `Lazy` + `Instance`（`=>` 表达式体） |
| `DragMoveHelper` | IgniteApp\Shell\User\Views\LoginView.xaml.cs:21 | 自身 | `public static X Instance { get; } = new X()` |
| `Settings` | IgniteApp\Properties\Settings.Designer.cs:20 | 自身 | VS 生成的 `public static Settings Default` |

```mermaid
classDiagram
    class UserManager {
        -Lazy~LoginDto~ _instance$
        +LoginDto Instance$
    }
    class LoginDto {
        +string UserName
        +bool IsLogin
    }
    class HeaderItemProvider {
        -Lazy~HeaderItemProvider~ _instance$
        -Dictionary~string,HeaderItem~ Items
        -HeaderItemProvider()
        +HeaderItemProvider Instance$
        +AddHeaderItem(HeaderItem)
        +GetHeaderItem(string) HeaderItem
    }
    class HomeMenuProvider {
        -Lazy~HomeMenuProvider~ _instance$
        -HomeMenuProvider()
        +HomeMenuProvider Instance$
        +AddHomeMenuItem(HomeMenuItem)
        +GetHomeMenuItem(string) HomeMenuItem
        +GetHomeMenus() List
    }
    class CalibrationService {
        -Lazy~CalibrationService~ _instance$
        +CalibrationService Instance$
        +CancellationTokenSource Cts
        +bool IsPaused
        +ObservableCollection~MotionCalibrationModel~ Data
        +StartNewCalibration()
    }
    class DragMoveHelper {
        +DragMoveHelper Instance$
    }

    UserManager --> LoginDto : 以 Lazy 持有全局唯一登录态
    HeaderItemProvider *-- HeaderItem : 条目随管理器生命周期
    HomeMenuProvider *-- HomeMenuItem : 条目随管理器生命周期
```

**要点与易错点**

- **`Lazy<T>` 是本项目首选写法**：默认 `LazyThreadSafetyMode.ExecutionAndPublication`，多线程首次访问只会构造一次；比手写 `lock` + 双检简单且不易写出错误。
- **注意 `public static X Instance = _instance.Value;` 是字段不是属性**（`UserManager`、`HeaderItemProvider`、`HomeMenuProvider` 三处都是字段）。字段可被外部重新赋值，等于"单例可被换掉"。新代码应统一写成属性：`public static X Instance => _instance.Value;`（`CalibrationService` 的写法是对的）。
- **静态字段 + 自动属性初始化（`DragMoveHelper`）** 也是线程安全的：由 CLR 静态构造器保证，但**无法做到延迟加载**（首次触碰类型即构造）。
- **反例（本项目真实存在）**：`DeviceGroupService.Current => GetCurrent()`，而 `GetCurrent()` 内部 `return new DeviceGroupService();` —— **每次访问都是新对象，这不是单例**。判断单例的唯一标准是"多次访问拿到同一引用"，不是"有个静态 Current 属性"。
- **单例不是万能**：`Bootstrapper.cs:58` 的注释写得很到位——"只有真正需要全局唯一的对象才注册为单例"。需要注入测试替身、或有生命周期的对象，交给 IoC 的 `InSingletonScope()`（见 5.1、5.2），不要硬编码 `static`。
- **单例持有的静态事件会造成内存泄漏**：单例存活到进程结束，订阅者若不解绑就永远无法回收；本项目部分地方改用 `WeakReference`（`HistoryDataManager.RegisterActiveVM`）与弱事件（`TangdaoWeakEvent`）规避。
- **单例里的值类型条目要小心"取出来的是副本"**：`HeaderItem` 是 `struct`，`HeaderItemProvider.GetHeaderItem` 返回的是字典中条目的**拷贝**，改它不会改到字典里的原件；要改必须 `AddHeaderItem` 重新写回（这就是 `HeaderItem.Reset()` 只有 `this = new HeaderItem()` 的原因）。

---

### 2.2 工厂方法 / 简单工厂（Factory Method / Simple Factory）

**一句话意图**：把"创建哪个具体类"的决定集中到一处，调用方只表达意图、不关心构造细节。

**适用场景**：按 id / 名字 / 类型选择实现；构造过程有缓存、参数装配等额外逻辑；将来要新增实现但不想改调用方。

**本项目实例**

| 形态 | 类 | 说明 |
| --- | --- | --- |
| 简单工厂（switch 分派） | `SystemSetViewFactory`（IgniteApp\Interfaces\SystemSetViewFactory.cs） | `CreateView(int id)` 按 1~5 创建 `CommonSetView`/`AccountSetView`/`NetSetView`/`HardawreSetView`/`AssistSetView`，并先查 `Dictionary<int, UserControl> Views` 缓存 |
| 工厂方法（接口 + 实现） | `IRouteFactory` → `RouteFactory`（IgniteApp\Tests\IRouteFactory.cs:66） | `CreateRouteFromDefault()` 返回 `new Route()`；`RouteName` 由具体工厂决定 |
| 注册型工厂 | `Bind<IXxx>().ToFactory(...)`（StyletIoC） | 用委托代替工厂类，如 `BuildDelegate`、`ToFactory(container => new AccessDbContext())`（后者已注释） |

```mermaid
classDiagram
    class SystemSetViewFactory {
        -Dictionary~int,UserControl~ Views$
        +CreateView(int) UserControl$
        +ClearCache()$
        +RemoveView(int) bool$
    }
    class SystemSetViewModel {
        +ObservableCollection~SystemMenuItem~ SystemLists
    }
    class UserControl {
        <<framework>>
    }
    class CommonSetView
    class AccountSetView
    class NetSetView
    class HardawreSetView
    class AssistSetView

    SystemSetViewModel ..> SystemSetViewFactory : 5 个菜单项各取一个视图
    SystemSetViewFactory ..> UserControl : id 为 1 到 5 时分别创建
    SystemSetViewFactory *-- UserControl : Views 缓存已创建实例
    CommonSetView --|> UserControl
    AccountSetView --|> UserControl
    NetSetView --|> UserControl
    HardawreSetView --|> UserControl
    AssistSetView --|> UserControl
```

```mermaid
classDiagram
    class IRouteFactory {
        <<interface>>
        +string RouteName
        +CreateRouteFromDefault() Route
    }
    class RouteFactory {
        +string RouteName
        +CreateRouteFromDefault() Route
    }
    class Route {
        -Lazy _routeBindables
        +GetEnumerator() IEnumerator
    }
    class IRoute {
        <<interface>>
    }
    class IRouteEntry {
        <<interface>>
    }

    IRouteFactory <|.. RouteFactory
    RouteFactory ..> Route : 生产路由对象
    IRoute <|.. IRouteEntry
    IRouteEntry <|.. Route
```

**要点与易错点**

- **简单工厂 vs 工厂方法的分界线**：`SystemSetViewFactory` 是"一个方法里 switch 到底"，加新页面必须改 `switch`（违反开闭原则）；`IRouteFactory` 是"接口定义创建契约、子类决定产物"，加新产物写新工厂即可。**对象种类会持续增长时用工厂方法，一次性固定枚举用简单工厂更省事。**
- **工厂里带缓存会让"工厂"变成"缓存管理者"**：`SystemSetViewFactory.Views` 静态字典让同样的 `id` 永远返回同一个 `UserControl`（视图复用），代价是**必须提供 `ClearCache()` / `RemoveView()`**，否则内存里的 UI 元素永不释放——本项目已提供这两个方法。
- **静态字典 + WPF 控件 = 只能在 UI 线程访问**，别在后台线程调 `CreateView`。
- `RouteFactory` 的 `CreateRouteFromDefault()` 直接 `new Route()`，**没有参数装配、没有缓存**，属于最朴素的工厂方法；`RouteName` 默认为空字符串，说明"命名"这件事被外包给了 `RouteViewModel`（见 3.3 的策略/命名规则）。

---

### 2.3 抽象工厂（Abstract Factory）

**一句话意图**：一个接口负责创建"一族"相互配套的对象，调用方只面向接口，整套实现可以整体替换。

**适用场景**：需要成套创建的产品（一套页面 + 对应 VM）、交付给不同客户的不同主题/皮肤、不同数据库方言下的整套命令对象。

**本项目实例**：`IViewFactory`（IgniteApp\Interfaces\IViewFactory.cs）—— 23 个 `XxxViewModel()` 方法构成"页面族"的创建契约；实现类**没有手工编写**，由 StyletIoC 的 `ToFactory` 按接口签名动态生成；`ViewFactoryExtension.CreateViewModel` 负责把"方法名字符串"翻译成强类型委托。

```mermaid
classDiagram
    class IViewFactory {
        <<interface>>
        +DefaultViewModel() IScreen
        +SetViewModel() IScreen
        +ElectViewModel() IScreen
        +RecipeViewModel() IScreen
        +LoadCalibrationViewModel() IScreen
        +...
    }
    class ViewFactoryExtension {
        -ConcurrentDictionary _funcCache$
        +CreateViewModel(IViewFactory,string) IScreen$
        -BuildDelegate(string) Func$
    }
    class NavigatViewModel {
        <<abstract>>
        +string HandlerName
        -ConcurrentDictionary~string,IScreen~ _screenCache
        +GetOrCreate(string) IScreen
        +NavigateByMenuIndex(int,IReadOnlyCollection) void
    }
    class IAppConfigProvider {
        <<interface>>
        +string HandlerName
    }
    class IScreen {
        <<framework>>
    }

    NavigatViewModel ..|> IAppConfigProvider
    NavigatViewModel ..> ViewFactoryExtension : 按方法名取页面族中的一个
    ViewFactoryExtension ..> IViewFactory : 反射调用对应创建方法
    IViewFactory ..> IScreen : 一族产品：各类页面 VM
```

**要点与易错点**

- **抽象工厂的判别特征不是"方法多"，而是"一次要成套"**：`IViewFactory` 一个接口产出整个应用的界面族，替换实现即可整体换掉界面来源；如果只有单个产品，用 2.2 的工厂方法就够了。
- 用 `ToFactory` 自动生成实现，**接口方法名就是配置键**：`NavigatViewModel` 构造里用 `GetType().GetCustomAttribute<ConfigSectionAttribute>()?.SectionName` 拿到配置节名存进 `HandlerName`，`LoadMenuFromConfig` 再读该节（代码注释明确写了格式：`key=序号（保证顺序稳定）, value=显示名;工厂方法名`），按 key 数值排序后 `Split(';')` 得到 `MenuName` 与工厂方法名，最后 `GetOrCreate` 反射调用。**好处**是新增页面零注册代码，**代价**是把编译期错误推到了运行期——方法名写错只能在运行时暴露（本项目备有 `_404ViewModel` 作兜底页面）。新项目若要这么做，务必给"方法名 → 是否存在"加显式校验并记日志。
- `ViewFactoryExtension._funcCache` 用 `ConcurrentDictionary.GetOrAdd` 缓存 `BuildDelegate` 的结果，并对"方法不存在"缓存 `null`，避免每次反射失败重试（这是一个正确的性能细节，照抄即可）。

---

## 3. 结构型

### 3.1 适配器（Adapter）

**一句话意图**：让一个"接口不兼容"的已有类能被新代码按统一方式使用，而不去改它。

**适用场景**：接入第三方 SDK / 硬件驱动；旧模块的返回值形态与新界面模型不一致；同一份数据要在多处按不同形态呈现。

**本项目实例**

| 适配器 | 位置 | 被适配者 → 目标形态 |
| --- | --- | --- |
| `ElectAdapter` | IgniteApp\Shell\Maintion\Models\ElectAdapter.cs（文件内注释即写明"适配器模式"） | `IElectService`（`Action StatusChanged` 无参回调） → `Action<ElectricityModel> StatusChanged`（带模型参数） |
| `PlcModbusCommunicator` | IgniteDevices\PLC\Services\PlcModbusCommunicator .cs（注意文件名含空格） | 第三方 `IModbusMaster` → 项目内 `IPlcCommunicator`（`ReadSingleRegister` 等，统一返回 `ResponseResult`） |

```mermaid
classDiagram
    class IElectService {
        <<interface>>
        +string Name
        +double Range
        +double CurrentValue
        +Action StatusChanged
        +AlarmStateChanged
    }
    class ElectService {
        +double CurrentValue
    }
    class ElectAdapter {
        -IElectService _service
        -ElectricityModel _model
        +Action~ElectricityModel~ StatusChanged
        +Dispose()
    }
    class ElectricityModel {
        +string Name
        +double CurrentValue
        +double Range
    }
    class ElectViewModel {
        -Dictionary~int,ElectAdapter~ _adapters
        +StartMonitor(ElectricityModel)
        +StopMonitor(ElectricityModel)
    }

    IElectService <|.. ElectService
    ElectAdapter --> IElectService : 被适配者（原有接口）
    ElectAdapter --> ElectricityModel : 转换为目标形态
    ElectViewModel *-- ElectAdapter : 每块表一个适配器，随 VM 销毁
    ElectViewModel *-- ElectricityModel : 页面数据模型
    ElectViewModel ..> ElectAdapter : StartMonitor 时构造
```

```mermaid
classDiagram
    class IPlcCommunicator {
        <<interface>>
        +ReadSingleRegister(ushort) ResponseResult
        +ReadRegisterRange(ushort,ushort) ResponseResult
        +WriteRegisters(ushort,ushort) void
    }
    class PlcModbusCommunicator {
        -IModbusMaster _master
        +ReadSingleRegister(ushort) ResponseResult
    }
    class IModbusMaster {
        <<framework>>
    }
    class ConnectionContext {
        +IModbusMaster Master
    }

    IPlcCommunicator <|.. PlcModbusCommunicator
    PlcModbusCommunicator --> IModbusMaster : 包装第三方 API
    PlcModbusCommunicator ..> ConnectionContext : 取当前 Master
```

**要点与易错点**

- **适配器 ≠ 装饰器**：适配器**改接口**（`Action` → `Action<ElectricityModel>`），装饰器**不改接口、加职责**。判断标准：调用方是否需要换一种调用方式。
- `ElectAdapter` 的关键价值是**把"无参回调"翻译成"带模型的事件"**，同时承担了订阅/退订的配对：`ElectViewModel.StartMonitor` 里 `new ElectAdapter(...)` 并订阅其 `StatusChanged`，`StopMonitor` 里必须"取消订阅 + `Dispose` + 从字典 `Remove`"三步齐全。**只 `Remove` 不取消订阅 = 事件泄漏 + 幽灵回调**，这是本项目里最值得抄的细节。
- 如果被适配者本身已经返回项目内的 `ResponseResult`，就不要再包一层——那只是无意义的传递方法，直接调用即可（本项目的 `PlcProvider.ConnectionSiglePLC` 就只是包装，见 3.2，那是"外观/转发"而不是适配）。

---

### 3.2 外观（Facade）

**一句话意图**：为复杂的子系统提供一层简单、稳定的统一入口，调用方不必了解内部协作细节。

**适用场景**：多个设备/工位要统一启停；多种窗口跳转要统一封装；一个业务流程要串起连接、日志、结果封装等多步操作。

**本项目实例**

| 外观类 | 位置 | 屏蔽掉的复杂性 |
| --- | --- | --- |
| `WorkstationManager` | IgniteAdmin\Workers\WorkstationManager.cs | 一组 `IWorkstation` 的并发启动/停止、全局 `CancellationTokenSource` 生命周期 |
| `NavigationService<T>` | IgniteApp\Interfaces\INavigationService.cs | 容器解析 VM + 父窗口定位 + `ShowWindow` 的组合流程 |
| `PlcProvider.ConnectionSiglePLC()` | IgniteAdmin\Providers\PlcProvider.cs | 连接重试、日志、"成功/异常"统一包装成 `ResponseResult` |

```mermaid
classDiagram
    class IWorkstation {
        <<interface>>
        +string WorkName
        +WorkstationStatus Status
        +StartAsync(CancellationToken) Task
        +StopAsync() Task
    }
    class WorkstationBase {
        <<abstract>>
    }
    class WorkstationManager {
        -IEnumerable~IWorkstation~ _workstations
        -CancellationTokenSource _globalCts
        +StartAllAsync() Task
        +StopAllAsync() Task
    }
    class WorkstationStatus {
        <<enumeration>>
        Idle
        Running
        Paused
        Faulted
    }

    IWorkstation <|.. WorkstationBase
    WorkstationManager o-- IWorkstation : 弱持有多个工位
    IWorkstation ..> WorkstationStatus : 状态枚举
```

```mermaid
classDiagram
    class INavigationService {
        <<interface>>
        +NavigateToLogin()
        +NavigateToRegister()
    }
    class NavigationService~T~ {
        -IContainer _container
        -IWindowManager _windowManager
        +NavigateToLogin()
        +NavigateToRegister()
    }
    class IContainer {
        <<framework>>
    }
    class IWindowManager {
        <<framework>>
    }

    INavigationService <|.. NavigationService
    NavigationService ..> IContainer : Get~LoginViewModel~()
    NavigationService ..> IWindowManager : ShowWindow(vm)
```

```mermaid
classDiagram
    class IPlcProvider {
        <<interface>>
        +ConnectionContext Context
        +ConnectionSiglePLC() ResponseResult
    }
    class PlcProvider {
        -ConnectionContext _context
        +ConnectionContext Context
        +ConnectionSiglePLC() ResponseResult
    }
    class ConnectionContext {
        +Connect() ConnectionResult
        +ConnectionStateChanged
    }
    class ResponseResult {
        <<framework>>
    }

    IPlcProvider <|.. PlcProvider
    PlcProvider --> ConnectionContext : 长期持有
    PlcProvider ..> ConnectionContext : Connect() 重试与日志
    PlcProvider ..> ResponseResult : 统一包装成功 / 异常
```

**要点与易错点**

- **外观只做"转发与编排"，不新增业务决策**。`PlcProvider.ConnectionSiglePLC()` 里只做日志 + 结果包装；如果把重试策略、状态切换也写进来，就变成了第二套 `ConnectionContext`（真正的状态机在 4.1）。
- **外观的持有关系通常是聚合 `o--`**：`WorkstationManager` 不对工位生死负责（工位由容器创建），所以是 `o--`；如果管理器自己 `new` 出工位并随自身销毁，那才是组合 `*--`。
- `NavigationService<T>` 的泛型参数只用于约束"目标 VM 类型"，对外仍以非泛型 `INavigationService` 暴露（它实现了 `INavigationService<T>, INavigationService` 两个接口）——**想同时给泛型调用方和统一外观调用方使用时，这招很实用**。

---

### 3.3 享元 / 对象缓存（Flyweight）

**一句话意图**：把可共享、创建代价高的对象只建一次，后续复用同一实例，避免重复构造与重复计算。

**适用场景**：反射结果缓存、界面/ViewModel 复用、按类型计算的名称缓存、按 Id 复用的硬件代理对象。

**本项目实例（四处，形态各不相同）**

| 缓存 | 位置 | 缓存什么 | 键 |
| --- | --- | --- | --- |
| `ViewFactoryExtension._funcCache` | IgniteApp\Interfaces\IViewFactory.cs | `Func<IViewFactory, IScreen>` 强类型委托 | 工厂方法名 |
| `NavigatViewModel._screenCache` | IgniteApp\Bases\NavigatViewModel.cs | `IScreen` 实例（页面复用） | 工厂方法名 |
| `RouteViewModel._cache` | IgniteApp\Tests\IRouteFactory.cs | 计算出的路由名字符串 | `Type` |
| `ElectViewModel._adapters` | IgniteApp\Shell\Maintion\ViewModels\ElectViewModel.cs | `ElectAdapter` 硬件适配器 | 表 Id（`int`） |

```mermaid
classDiagram
    class ViewFactoryExtension {
        -ConcurrentDictionary _funcCache$
        +CreateViewModel(IViewFactory,string) IScreen$
        -BuildDelegate(string) Func$
    }
    class NavigatViewModel {
        <<abstract>>
        -ConcurrentDictionary~string,IScreen~ _screenCache
        +GetOrCreate(string) IScreen
    }
    class RouteViewModel {
        -ConcurrentDictionary~Type,string~ _cache$
        -Func~Type,string~ _namingStrategy$
        +CreateName~T~() string$
        +UseNamingStrategy(Func~Type,string~)$
    }
    class ElectViewModel {
        -Dictionary~int,ElectAdapter~ _adapters
        +StartMonitor(ElectricityModel)
        +StopMonitor(ElectricityModel)
    }
    class ElectAdapter

    NavigatViewModel ..> ViewFactoryExtension : 键=工厂方法名，命中即复用
    ElectViewModel *-- ElectAdapter : 键=表 Id，随 VM 销毁
```

**要点与易错点**

- **线程安全的缓存只用 `ConcurrentDictionary.GetOrAdd`**，不要自己写 `if (ContainsKey) ... else Add`（本项目 `ViewFactoryExtension`、`RouteViewModel` 做法正确）。
- **缓存必须能被清空**，尤其是缓存 UI 元素与 `IDisposable` 对象：`ElectViewModel.StopMonitor` 里要 `Dispose` + `Remove`，否则下次同 Id 拿到的可能是已释放的适配器。
- **享元的关键是"内在状态可共享、外在状态由调用方传入"**：`ElectAdapter` 缓存的是"这块表的适配器"，外部状态（当前值）通过 `ElectricityModel` 传入，两者不能混在一起。
- **`NavigatViewModel` 的缓存等于"页面单例"**：切换过去再切回来，页面状态（滚动位置、输入框内容）会被保留。若某个页面必须每次重开都干净（如登录页、向导页），就**不要**走 `GetOrCreate` 缓存，直接新建。

---

## 4. 行为型

### 4.1 状态 / 策略（State / Strategy）

**一句话意图**

- **策略**：把一族可互换的算法抽成接口，运行时选择/替换，调用方不写 `if-else`。
- **状态**：把"对象在不同状态下行为不同"显式建模，状态切换由上下文驱动。

**适用场景**：连接方式（串口 / TCP）、命名规则、导入导出格式 → 策略；连接失败自动换下一种、任务状态机 → 状态。

**本项目实例**

| 角色 | 类 | 文件 |
| --- | --- | --- |
| 抽象策略/状态 | `IConnectionState`（`Connect()`、`IsConnected`、`Timeout`、`Type`、`CreateModbusMaster()`） | IgniteDevices\Connections\Interfaces\IConnectionState.cs |
| 具体实现 A | `SerialState`（Timeout 500ms，`Type="SerialPort"`，`ModbusSerialMaster.CreateRtu`） | IgniteDevices\Connections\SerialState.cs |
| 具体实现 B | `TcpState`（Timeout 1000ms，`Type="TCP"`，`ModbusIpMaster.CreateIp`） | IgniteDevices\Connections\TcpState.cs |
| 上下文 | `ConnectionContext`（持 `List<IConnectionState>`、`_currentStateIndex`、`MaxRetriesPerState=5`） | IgniteDevices\Connections\ConnectionContext.cs |
| 纯策略 | `RouteViewModel._namingStrategy`（`Func<Type,string>`，`UseNamingStrategy` 可整体替换） | IgniteApp\Tests\IRouteFactory.cs |

```mermaid
classDiagram
    class IConnectionState {
        <<interface>>
        +bool IsConnected
        +int Timeout
        +string Type
        +Connect() void
        +CreateModbusMaster() IModbusMaster
    }
    class SerialState {
        +int Timeout
        +string Type
        +Connect() void
        +CreateModbusMaster() IModbusMaster
    }
    class TcpState {
        +int Timeout
        +string Type
        +Connect() void
        +CreateModbusMaster() IModbusMaster
    }
    class ConnectionContext {
        -List~IConnectionState~ _connectionStates
        -int _currentStateIndex
        -int _currentRetryCount
        -int MaxRetriesPerState
        -IModbusMaster _master
        +bool IsConnected
        +IModbusMaster Master
        +Connect() ConnectionResult
        +ConnectionStateChanged
        +Dispose()
    }
    class IPlcConfigService {
        <<interface>>
        +PlcConfig GetConfig(string) PlcConfig
        +IReadOnlyDictionary~string,PlcConfig~ GetAllConfigs()
        +ReloadConfig() void
    }
    class ConnectionStateEventArgs {
        +bool IsConnected
        +string Message
    }
    class IModbusMaster {
        <<framework>>
    }

    IConnectionState <|.. SerialState
    IConnectionState <|.. TcpState
    ConnectionContext o-- IConnectionState : 有序状态列表，可整体替换
    ConnectionContext ..> IPlcConfigService : 构造时读 IP/Port/ComPort/BaudRate
    ConnectionContext ..> ConnectionStateEventArgs : 状态变更通知
    ConnectionContext ..> IModbusMaster : 由当前状态创建
```

```mermaid
classDiagram
    class RouteViewModel {
        -Func~Type,string~ _namingStrategy$
        -Func~Type,string~ _defaultRule$
        -ConcurrentDictionary~Type,string~ _cache$
        +CreateName~T~() string$
        +UseNamingStrategy(Func~Type,string~)$
    }
    note for RouteViewModel "策略：默认规则=去 ViewModel 后缀 + Pascal→Kebab；外部可整体替换"
```

**要点与易错点**

- **这份代码同时具备状态与策略两张面孔**：结构上是策略（`IConnectionState` 一族可互换算法），驱动上是状态（`Connect()` 内 `_currentRetryCount` 达到 `MaxRetriesPerState` 后 `_currentStateIndex++` 自动流转到下一种连接方式，源码第 87 行注释自己写着"模拟状态模式切换到下一种连接方式"）。
- **区分口诀**：*谁决定换实现*——外部传进来的是**策略**；上下文内部根据自身处境自动流转的是**状态**。写新代码时若两种都有，就按本项目的做法"接口叫 State、内部叫 Context"，别硬拆成两套。
- **状态对象要真的"无状态可复用"**：`SerialState`/`TcpState` 只保存配置（串口名、IP、超时），不保存"当前是否连接成功"这类会话数据——会话数据在 `ConnectionContext._master` 与 `IsConnected` 上。反过来把连接状态放进 State 实例，就会出现"状态对象之间数据不一致"的经典 bug。
- **策略别做成"命名暗示策略、实际写死分支"**：`RouteViewModel.UseNamingStrategy` 才是真替换；如果只有 `if (type == ...) return "...";`，那是分支不是策略。
- **超时值差异放在状态里（500 vs 1000）是刻意设计**：不同链路的重试成本不同。新项目里这类"每策略独立的参数"应放进各自实现，不要堆成上下文里的 `switch`。

---

### 4.2 观察者 / 发布订阅（Observer / PubSub）

**一句话意图**：主题状态变化时自动通知所有订阅者，主题不知道订阅者的具体类型。

**适用场景**：报警产生 → 弹窗提示；PLC 数据更新 → 多个页面刷新；业务统计变化 → UI 刷新。

**本项目实例（三种载体）**

| 载体 | 位置 | 说明 |
| --- | --- | --- |
| Stylet 事件聚合器 | `IEventAggregator` + `IHandle<OpenAlarmPopupEvent>`（AlarmPopupViewModel） | `Publish` / `Subscribe(this)`，事件对象即消息 |
| 框架发布订阅 | `ITangdaoPublisher` / `ITangdaoNotifier`，`_tangdaoPublisher.Subscribe(_tangdaoNotifier)`（MainViewModel 构造函数） | 发布者与通知者解耦 |
| 静态事件 / `Action` 委托 | `OmronManager.AlarmChenged`、`OmronManager.AlarmErrorChenged`（OmronManager.cs）；`IgniteEventHandler.StatisticUpdated`（静态 event + `Dispatcher.Invoke`） | 最轻量的观察者，代价是强引用与线程问题 |
| 消息总线 + 观察者接口 | `TangdaoMessenger.Instance.NotifyObservers(MessageContext)` + `IMessageObserver`（BaseDeviceViewModel 实现） | 广播式（见 4.3 辨析） |

```mermaid
classDiagram
    class IEventAggregator {
        <<framework>>
        +Publish(object) void
        +Subscribe(object) void
    }
    class IHandle {
        <<interface>>
        +Handle(T) void
    }
    class AlarmPopupViewModel {
        -IEventAggregator _eventAggregator
        -IEventAggregator _daoEventAggregator
        +ObservableCollection~AlarmMessage~ AlarmList
        +UpdateAlarm(AlarmMessage) void
    }
    class OpenAlarmPopupEvent
    class CloseAlarmPopupEvent
    class AlarmPopupManager {
        -IEventAggregator _eventAggregator
        -IEventAggregator _daoEventAggregator
        +OpenAlarmPopup() void
        +OpenAlarmPopup(AlarmMessage) void
        +CloseAlarmPopup() void
    }
    class MainViewModel {
        +AlarmPopupManager _alarmPopupManager
        +OnAlarmErrorChanged(AlarmMessage)
        +OnAlarmChangedPublish(string)
    }

    IHandle <|.. AlarmPopupViewModel
    AlarmPopupManager ..> OpenAlarmPopupEvent : Publish 打开
    AlarmPopupManager ..> CloseAlarmPopupEvent : PublishAsync 关闭
    AlarmPopupViewModel ..> CloseAlarmPopupEvent : SubscribeAsync 后 RequestClose
    MainViewModel --> AlarmPopupManager : 收到报警后委托弹窗
```

```mermaid
classDiagram
    class OmronManager {
        +AlarmChenged$
        +AlarmErrorChenged$
        +SimuPlcClient PLC$
    }
    class IgniteEventHandler {
        +StatisticUpdated$
        +RaiseStatisticUpdate(StaticticDto)$
    }
    class IMessageObserver {
        <<interface>>
        +UpdateMessage(MessageContext) void
    }
    class BaseDeviceViewModel {
        <<abstract>>
        +string DeviceType
        +bool BoolValue
        +string StatusText
        +UpdateMessage(MessageContext) void
    }
    class LightViewModel
    class ElectViewModel
    class PressureViewModel
    class TempAndHumViewModel
    class ResistiveViewModel
    class TangdaoMessenger {
        +TangdaoMessenger Instance$
        +NotifyObservers(MessageContext) void
    }
    class HardawreSetViewModel {
        +ICommand ConnectionCommand
    }

    IMessageObserver <|.. BaseDeviceViewModel
    BaseDeviceViewModel <|-- LightViewModel
    BaseDeviceViewModel <|-- ElectViewModel
    BaseDeviceViewModel <|-- PressureViewModel
    BaseDeviceViewModel <|-- TempAndHumViewModel
    BaseDeviceViewModel <|-- ResistiveViewModel
    HardawreSetViewModel ..> TangdaoMessenger : 通知所有设备
    TangdaoMessenger ..> IMessageObserver : 逐个回调 UpdateMessage
```

**要点与易错点**

- **订阅必须配对退订**：`ElectAdapter` 的 `Dispose` 里取消订阅，是"观察者不泄漏"的正确样本。新代码里凡是 `+=`，都要能回答"在哪里 `-=`"。
- **本项目同时并存两条总线，容易踩坑**：`AlarmPopupViewModel` 构造里既 `_eventAggregator.Subscribe(this)`（Stylet 泛型 `IHandle<T>`），又 `_daoEventAggregator.SubscribeAsync<CloseAlarmPopupEvent>(ExecuteHandlerAlarm)`（Tangdao 委托式）。结果是同一个 `CloseAlarmPopupEvent` 有两条到达路径，而类声明处 `IHandle<CloseAlarmPopupEvent>` 被注释，只剩 `ExecuteHandlerAlarm` 真正生效，`Handle(CloseAlarmPopupEvent)` 成了死代码；`OnClose` 里的 `Unsubscribe(this)` 也被注释掉。**新代码请只选一条总线，并且把退订写在 `OnClose` 里**。
- **本项目真实缺陷（值得当成反例记住）**：`BaseDeviceViewModel` 实现了 `IMessageObserver`，但 `UpdateMessage`、`Title`、`IsReceive`、`MessageIntercepted` 全是 `throw new NotImplementedException()`，子类也没有 override。也就是说**观察者注册了、通知一到就抛异常**。结论：注册观察者之前先确认回调有实现，不要把"实现接口"当成"完成接入"。
- **跨线程必须回主线程**：`IgniteEventHandler.RaiseStatisticUpdate` 用 `Dispatcher.Invoke` 保证 UI 线程触发；静态事件从 PLC 线程 `Invoke` 而不 `BeginInvoke`，代价是可能阻塞采集线程——**采集线程里应改用 `BeginInvoke` 或聚合后批量通知**。
- **静态事件（`OmronManager.AlarmChenged` 是 `static Action<string>` 属性）无法自动退订，也无法多播统计**：它只能挂一个委托（`=` 会覆盖，`+=` 才累加）。一个页面忘记退订，静态事件会一直握着实例 → 内存泄漏。新项目优先用 `IEventAggregator` / 弱事件，静态 `Action` 只用于"进程级、永不释放"的通知。

---

### 4.3 中介者（Mediator）

**一句话意图**：把"多对象互相引用"的网状结构改成"都只跟中介者通信"的星形结构。

**适用场景**：一个设置页要通知所有设备；报警源与多个弹窗/日志/状态栏之间的协调。

**本项目实例**：`HardawreSetViewModel.ExecuteAllDeviceConn()` 里注释写明"通过中介者通知所有设备"，实际发到 `TangdaoMessenger.Instance.NotifyObservers(noticeContext)`；`AlarmPopupManager` 则充当中介，把"PLC 报警"与"弹窗视图模型"隔开。

```mermaid
classDiagram
    class HardawreSetViewModel {
        +bool IsChecked
        +ICommand ConnectionCommand
        -ExecuteAllDeviceConn() void
    }
    class TangdaoMessenger {
        +TangdaoMessenger Instance$
        +SetResolver(Func) void
        +NotifyObservers(MessageContext) void
    }
    class MessageContext {
        +object CurrentState
        +DateTime CurrentTime
    }
    class IMessageObserver {
        <<interface>>
        +UpdateMessage(MessageContext) void
    }
    class LightViewModel
    class ElectViewModel
    class PressureViewModel
    class TempAndHumViewModel
    class ResistiveViewModel

    HardawreSetViewModel ..> MessageContext : 构造通知内容
    HardawreSetViewModel ..> TangdaoMessenger : 只认识中介者
    TangdaoMessenger o-- IMessageObserver : 通过解析器拿到全部同事
    IMessageObserver <|.. LightViewModel
    IMessageObserver <|.. ElectViewModel
    IMessageObserver <|.. PressureViewModel
    IMessageObserver <|.. TempAndHumViewModel
    IMessageObserver <|.. ResistiveViewModel
```

```mermaid
classDiagram
    class MainViewModel {
        +OnAlarmErrorChanged(AlarmMessage)
    }
    class AlarmPopupManager {
        +OpenAlarmPopup() void
        +OpenAlarmPopup(AlarmMessage) void
        +CloseAlarmPopup() void
    }
    class AlarmPopupViewModel {
        +UpdateAlarm(AlarmMessage) void
    }
    class OmronManager {
        +AlarmErrorChenged$
    }

    MainViewModel ..> OmronManager : 订阅报警
    MainViewModel ..> AlarmPopupManager : 交给中介者处理
    AlarmPopupManager ..> AlarmPopupViewModel : 打开 / 更新 / 关闭
```

**要点与易错点**

- **中介者 ≠ 观察者（但常被写成一个东西）**：观察者是"一对多通知，主题不认识订阅者"；中介者是"多对多协调，中介者认识所有同事并可定向调度"。`TangdaoMessenger` 严格说是**广播总线（观察者集合）**，因为它只 `NotifyObservers` 全体，不针对个体调度；`AlarmPopupManager` 更接近真中介（它决定打开/更新/关闭哪个弹窗）。
- **中介者容易变成"上帝对象"**：一旦把业务规则都塞进 `AlarmPopupManager` 这类类里，它就同时承担调度 + 业务 + 生命周期。经验规则：中介者只做**转发与顺序编排**，判断逻辑留在各自同事内。
- `TangdaoMessenger.Instance` 是单例（4 类单例之外的又一处），配合 `SetResolver(reg => context.Get(reg.RegisterType) as IMessageObserver)` 从 IoC 拉同事实例——**注册顺序很关键**：必须先 `SetResolver` 再 `ChainRegister`，否则通知时解析不到实例。

---

### 4.4 命令（Command）

**一句话意图**：把"一次请求"封装成对象，使请求可以被排队、记录、撤销、组合，也让发起者与执行者解耦。

**适用场景**：按钮动作（`ICommand`）、可暂停/可取消的长任务、需要统一登记与查询的任务控制。

**本项目实例**

| 实例 | 位置 | 说明 |
| --- | --- | --- |
| `TangdaoCommand` / `MinidaoCommand` | 框架 `IT.Tangdao.Framework.Commands` | 把 `Action`/`Func` 包成 `ICommand` |
| `HardawreSetViewModel.ConnectionCommand` | IgniteApp\Shell\Set\ViewModels\HardawreSetViewModel.cs | `new TangdaoCommand(ExecuteAllDeviceConn)` |
| `AlarmPopupViewModel.AcknowledgeCommand` | IgniteApp\Dialogs\ViewModels\AlarmPopupViewModel.cs | 确认动作以 `ICommand` 属性暴露给 XAML |
| `ITaskController` → `TaskController` | IgniteApp\Shell\ProcessParame\Services\ITaskController.cs / TaskController.cs | 把"开始/暂停/继续/停止"封装成受控对象 |
| `AsyncTaskManager` | IgniteApp\Shell\ProcessParame\Services\AsyncTaskManager.cs | 任务注册表 `ConcurrentDictionary<string, ITaskController>` |

```mermaid
classDiagram
    class ICommand {
        <<framework>>
        +Execute(object) void
        +CanExecute(object) bool
    }
    class TangdaoCommand {
        +TangdaoCommand(Action)
    }
    class MinidaoCommand {
        +Create(Action)$
    }
    class HardawreSetViewModel {
        +ICommand ConnectionCommand
    }

    ICommand <|.. TangdaoCommand
    ICommand <|.. MinidaoCommand
    HardawreSetViewModel *-- TangdaoCommand : 命令封装动作
```

```mermaid
classDiagram
    class ITaskController {
        <<interface>>
        +StartAsync(IProgress~CalibrationProgress~) Task
        +Pause() void
        +Resume() void
        +Stop() void
    }
    class TaskController {
        -SemaphoreSlim _semaphore
        -CancellationTokenSource _cts
        -volatile bool _isPaused
        -object lockObject
        +StartAsync(IProgress~CalibrationProgress~) Task
        +Pause() void
        +Resume() void
        +Stop() void
    }
    class AsyncTaskManager {
        -ConcurrentDictionary~string,ITaskController~ _tasks
        -object _syncLock
        +RegisterTask(string,ITaskController) void
        +GetTask(string) ITaskController
    }
    class IDisposable {
        <<framework>>
    }

    ITaskController <|.. TaskController
    IDisposable <|.. TaskController : Dispose 释放 Cts / 信号量
    AsyncTaskManager o-- ITaskController : 统一登记、按名取用
```

**要点与易错点**

- **命令模式真正的收益是"把动作变成数据"**：`AsyncTaskManager` 能按名字登记、取用、统一停止所有任务，前提是"任务"被封装成了对象 `ITaskController`；如果任务只是方法调用，就无法集中管理。
- `TaskController` 的暂停实现值得抄：`Pause()` 里 `_semaphore.Wait()` 占住信号量（`SemaphoreSlim(1,1)`），工作循环里 `if (_isPaused) await _semaphore.WaitAsync(_cts.Token); _semaphore.Release();`，`Resume()` 里 `Release()`。**用信号量实现"暂停点"比 `Thread.Suspend` 安全得多**，但要注意 `Pause()` 在 UI 线程同步 `Wait()` 时若工作线程持有信号量，会短暂卡 UI——量大时改为 `await WaitAsync`。
- `_isPaused` 用 `volatile` 保证跨线程可见性；`lockObject` 保护 `_cts` 的替换与 `Cancel` 的竞态。这两点是可取消任务的最小正确集。
- `ITaskService` / `TaskService` 是同一套思路的另一实现（用 `ManualResetEventSlim` 代替信号量），**两套并存**会让调用方选择困难——新项目里只保留一套。

---

### 4.5 模板方法（Template Method）

**一句话意图**：父类固定算法骨架，把可变步骤留给子类（抽象方法）或允许子类选择覆盖（虚方法）。

**适用场景**：多个"工位/设备/页面"流程相同、只有具体动作不同；页面基类的公共状态与生命周期。

**本项目实例**

| 基类 | 位置 | 骨架（固定） | 钩子（可变） |
| --- | --- | --- | --- |
| `WorkstationBase` | IgniteAdmin\Workers\WorkstationBase.cs | `StartAsync`（判状态 → `Running` → 建 linked CTS → 执行 → catch 分派 `Idle`/`Faulted`）、`StopAsync`（`Cancel` → `CleanupAsync` → `Idle`） | `protected abstract ExecuteWorkAsync`、`protected virtual CleanupAsync`、`virtual WorkName` |
| `NavigatViewModel` | IgniteApp\Bases\NavigatViewModel.cs | `GetOrCreate` / `NavigateByMenuIndex`：取缓存 → 创建 → 激活 → 切换 | 子类通过 `ConfigSectionAttribute` 配置的 `HandlerName` 决定内容 |
| `BaseDeviceViewModel` | IgniteApp\Bases\BaseDeviceViewModel.cs | 构造函数固定 `DeviceType`、`BoolValue`/`StatusText` 的变更通知、`OnDeactivate` | `UpdateMessage`（当前未实现，见 4.2 易错点） |
| `ViewModelBase` | IgniteApp\Bases\ViewModelBase.cs | 仅提供 `TitleName` 公共属性 | 无（纯继承复用，不含算法骨架） |

```mermaid
classDiagram
    class IWorkstation {
        <<interface>>
        +string WorkName
        +WorkstationStatus Status
        +StartAsync(CancellationToken) Task
        +StopAsync() Task
    }
    class WorkstationBase {
        <<abstract>>
        +string WorkName
        +WorkstationStatus Status
        +StartAsync(CancellationToken) Task
        +StopAsync() Task
        #ExecuteWorkAsync(CancellationToken) Task
        #CleanupAsync() Task
        #OnPropertyChanged(string) void
    }
    class ConcreteWorkstation {
        #ExecuteWorkAsync(CancellationToken) Task
        #CleanupAsync() Task
    }
    class WorkstationManager {
        +StartAllAsync() Task
        +StopAllAsync() Task
    }
    class INotifyPropertyChanged {
        <<framework>>
    }

    IWorkstation <|.. WorkstationBase
    INotifyPropertyChanged <|.. WorkstationBase
    WorkstationBase <|-- ConcreteWorkstation
    WorkstationManager o-- IWorkstation
    note for WorkstationBase "StartAsync/StopAsync 是骨架；ExecuteWorkAsync 必填，CleanupAsync 可选"
```

```mermaid
classDiagram
    class Screen {
        <<framework>>
    }
    class ViewModelBase {
        <<abstract>>
        +string TitleName
    }
    class NavigatViewModel {
        <<abstract>>
        +string HandlerName
        +GetOrCreate(string) IScreen
        +NavigateByMenuIndex(int,IReadOnlyCollection) void
    }
    class BaseDeviceViewModel {
        <<abstract>>
        +string DeviceType
        +bool BoolValue
        +string StatusText
    }
    class IAppConfigProvider {
        <<interface>>
        +string HandlerName
    }
    class IMessageObserver {
        <<interface>>
        +UpdateMessage(MessageContext) void
    }
    class HomeViewModel
    class MonitorViewModel
    class RecipeViewModel
    class LightViewModel
    class ElectViewModel

    Screen <|-- ViewModelBase
    ViewModelBase <|-- NavigatViewModel
    ViewModelBase <|-- BaseDeviceViewModel
    IAppConfigProvider <|.. NavigatViewModel
    IMessageObserver <|.. BaseDeviceViewModel
    NavigatViewModel <|-- HomeViewModel
    NavigatViewModel <|-- MonitorViewModel
    NavigatViewModel <|-- RecipeViewModel
    BaseDeviceViewModel <|-- LightViewModel
    BaseDeviceViewModel <|-- ElectViewModel
```

```mermaid
classDiagram
    class WorkstationBase {
        <<abstract>>
        +StartAsync1(CancellationToken) Task
        #ExecuteWorkAsync(CancellationToken) Task
    }
    class Conveyor {
        <<framework>>
        +TakeAsync(CancellationToken) Task
        +Post(WaferMessage) void
    }
    class WaferMessage {
        +string CellId
    }
    WorkstationBase ..> Conveyor : TakeAsync 取件 → 处理 → Post 送下游
    WorkstationBase ..> WaferMessage : 处理单元
```

**要点与易错点**

- **模板方法的价值在"骨架唯一、步骤可变"**：`WorkstationBase.StartAsync` 里状态机、取消、异常分流只写一次；子类只需实现 `ExecuteWorkAsync`。若子类也想写 `StartAsync`，就是把这套容错逻辑复制 N 份——**骨架方法尽量 `sealed`（本项目未 sealed，是个可改进点）**。
- **`virtual` 与 `abstract` 的取舍**：`CleanupAsync` 用 `virtual` 给默认实现（`Task.CompletedTask`），子类按需覆盖；`ExecuteWorkAsync` 用 `abstract` 强制实现。**只有"确实可以不做事"的步骤才给 virtual 默认实现**，否则默认空实现会掩盖漏写。
- **反例：`StartAsync1`**。同一个类里存在 `StartAsync1(CancellationToken)`（流水线版：`Conveyor.TakeAsync → ProcessAsync → Post`）和 `StartAsync`（单次执行版）两个入口，语义完全不同却命名近似——**任何调用方都可能调错**。新代码里务必删旧留新，或明确命名 `RunPipelineAsync` / `ExecuteOnceAsync`。
- `BaseDeviceViewModel` 把"接口成员全部实现为 `throw`"是不安全的骨架：应改用抽象方法（`public abstract void UpdateMessage(...)`）让编译器强制子类补全。
- **两处真实的取消/状态缺陷**：①`StartAsync` 成功执行完后没有把 `Status` 复位成 `Idle`，只有 `catch` 分支才改状态，所以"跑完 = 永远 Running"；②`StartAsync1` 每次循环都 `_cts = CancellationTokenSource.CreateLinkedTokenSource(token)` 覆盖字段且从不 `Dispose`，于是 `StopAsync` 里的 `_cts?.Cancel()` 只能取消**最后一轮**创建的令牌。教训：骨架方法里要把"状态复位"和"令牌生命周期"写进 `try/finally`。

---

### 4.6 迭代器（Iterator）

**一句话意图**：把"遍历集合"的职责从集合本身抽出来，对外只暴露"下一个 / 上一个 / 当前"，隐藏内部游标实现。

**适用场景**：图片轮播、"上一页/下一页"、分组分页导航、循环缓冲。

**本项目实例**

| 角色 | 类 | 位置 |
| --- | --- | --- |
| 迭代器接口 | `ISingleRouterDemo`（`CurrentView`、`CanPrevious`、`CanNext`、`Next()`、`Previous()`、`NavigateToIndex(int)`、`NavigationChanged`） | IgniteApp\Dialogs\ViewModels\GlobalPhotoViewModel.cs |
| 具体迭代器 | `SingleRouterDemo`（`CircularBuffer` + `_slot` 槽位 + `DispatcherTimer` 自动轮播） | 同上 |
| 聚合/元素 | `ISingleNavigateView`（`DisplayOrder`、`[SingleNavigateScan(ViewScanName=...)]` 分组） | 框架 `IT.Tangdao.Framework.Abstractions.Navigation` |
| 游标容器 | `CircularBuffer<ISingleNavigateView>`（`Next`、`GetNext()`、`GetPrevious()`、`Count`） | 框架类型 |
| 使用方（UI 入口） | `GlobalPhotoViewModel`（把路由器属性变化转发为自身通知） | 同上 |

```mermaid
classDiagram
    class ISingleNavigateView {
        <<interface>>
        +int DisplayOrder
    }
    class ISingleRouterDemo {
        <<interface>>
        +ISingleNavigateView CurrentView
        +bool CanPrevious
        +bool CanNext
        +bool IsAutoRotating
        +NavigationChanged
        +Next() void
        +Previous() void
        +ToggleAutoCarousel() void
        +NavigateToIndex(int) void
    }
    class SingleRouterDemo {
        -ObservableCollection~ISingleNavigateView~ _views
        -IReadOnlyDictionary _viewGroups
        -CircularBuffer~ISingleNavigateView~ _buffer
        -int _slot
        -DispatcherTimer _autoCarouselTimer
        +Next() void
        +Previous() void
        +NavigateToIndex(int) void
        +AddView(ISingleNavigateView) void
        +RemoveView(ISingleNavigateView) void
    }
    class CircularBuffer {
        <<framework>>
        +Next
        +GetNext() ISingleNavigateView
        +GetPrevious() ISingleNavigateView
        +int Count
    }
    class GlobalPhotoViewModel {
        +ISingleNavigateView CurrentView
        +bool CanPrevious
        +bool CanNext
        +Next() void
        +Previous() void
    }

    ISingleRouterDemo <|.. SingleRouterDemo
    SingleRouterDemo o-- ISingleNavigateView : 聚合视图集合（元素可独立存在）
    SingleRouterDemo *-- CircularBuffer : 组合游标容器
    GlobalPhotoViewModel ..> ISingleRouterDemo : 只转发导航请求
    GlobalPhotoViewModel ..> ISingleNavigateView : 展示 CurrentView
```

**要点与易错点**

- **迭代器与聚合的关系是"聚合 `o--`、游标 `*--`"**：视图对象由外部注入并独立存在（`o--`），`CircularBuffer` 由路由器自己创建并随其销毁（`*--`）。
- **`NavigateToIndex` 是当前的性能坑**：实现方式是 `for (int i = 0; i < index; i++) _ = _buffer.Next;` 连续推进，复杂度 O(n)；源码注释也承认"应扩展 CircularBuffer 加 SetIndex"。**照抄这条时请补一个 `SetIndex`。**
- **`CanPrevious`/`CanNext` 与"循环缓冲"语义冲突**：循环缓冲故意让首尾相连（注释："循环缓冲里永远有元素，因此导航能力一直可用"），但 `CanNext => _slot < _buffer.Count - 1` 仍会在末尾变 false，导致"声明可循环、实际按钮置灰"。**要么做成真循环（恒 true），要么明说是线性导航**，不要两套语义混用。
- **迭代器内部改动集合要重算游标**：`AddView`/`RemoveView` 都重建了 `_buffer` 并把 `CurrentView` 重置为首元素——这是正确但粗糙的处理，会造成"加一张图就跳回第一张"。改进方向是保留当前元素、重建后定位到它。

---

### 4.7 责任链（Chain of Responsibility，流水线变体）

**一句话意图**：让请求沿一串处理者依次传递，每个处理者只做自己那段，谁处理、处理几次由链路决定。

**适用场景**：产线工位串联（上料 → 加工 → 检测 → 下料）、消息过滤、中间件管道。

**本项目实例**：`WorkstationBase.StartAsync1` 的流水线——每个工位循环 `Conveyor.TakeAsync(token)` 取片 → `ProcessAsync`（内部调 `ExecuteWorkAsync`）→ `Conveyor.Post(wafer)` 送回队列给下游工位；`WorkstationManager.StartAllAsync` 一次性启动全部工位，让"链"跑起来。

```mermaid
classDiagram
    class WorkstationBase {
        <<abstract>>
        +StartAsync1(CancellationToken) Task
        -ProcessAsync(WaferMessage,CancellationToken) Task
        #ExecuteWorkAsync(CancellationToken) Task
    }
    class Conveyor {
        <<framework>>
        +TakeAsync(CancellationToken) Task
        +Post(WaferMessage) void
    }
    class WaferMessage {
        +string CellId
    }
    class WorkstationManager {
        -IEnumerable~IWorkstation~ _workstations
        +StartAllAsync() Task
        +StopAllAsync() Task
    }


    WorkstationManager o-- IWorkstation : 批量启停，构成链路
    WorkstationBase ..> Conveyor : 取件 / 送件（链路载体）
    Conveyor o-- WaferMessage : 传递处理单元
    WorkstationBase ..> WaferMessage : 处理并向后传递
```

**要点与易错点**

- **这是"队列式"责任链，而非标准的 successor 指针链**：标准 GoF 写法是 `Handler.Successor` 显式指向下一环；本项目用共享的 `Conveyor` 队列代替指针——**结构更松、可动态增减工位，但链路顺序不再写在代码里，而由启动顺序/队列顺序隐含决定**。画图和沟通时要明确这一点，别让读者以为有 `Next` 字段。
- **没有"终止"概念**：`Post` 把件放回同一队列，靠各工位"处理完再放回"形成循环流水，若没有下游消费/移除逻辑，件会在队列里空转。标准责任链要有"处理不了就 `return base` 或丢弃"的约定。
- **异常不能断链**：`ProcessAsync` 里 `ExecuteWorkAsync` 抛异常会直接打断整个循环；`StartAsync` 版本有 try/catch 分流，`StartAsync1` 没有——**流水线入口必须自带容错与重入队**。

---

## 5. 非 GoF 但高频工程模式

### 5.1 仓储（Repository）

**一句话意图**：用集合式接口屏蔽数据访问细节（SQL、ORM、文件），业务只依赖接口，换存储不改业务。

**适用场景**：本地 SQLite / 服务端数据库 / 以后可能要换存储的数据访问层。

**本项目实例**：`IgniteDb\IRepositorys` 下 `IMaterialRepository`、`IProductRepository`、`IRecipeRepository`、`IStaticticRepository`，对应 `IgniteDb\Repositorys` 下的实现；全部共用 `AccessDbContext`（EF6 + SQLite），由 `IgniteApp\Modules\SqliteModules.cs` 注册。

```mermaid
classDiagram
    class IMaterialRepository {
        <<interface>>
        +AddMaterial(MaterialInfo) void
        +GetAllMaterialInfo() List~MaterialInfo~
    }
    class MaterialRepository
    class IProductRepository {
        <<interface>>
    }
    class ProductRepository
    class IRecipeRepository {
        <<interface>>
    }
    class RecipeRepository
    class AccessDbContext {
        +DbSet~ProductInfo~ Products
        +DbSet~MaterialInfo~ MaterialInfos
        +DbSet~RecipeInfo~ RecipeInfos
        +DbSet~StaticticInfo~ StaticticInfos
        +SaveChanges() int
    }
    class SqliteModules {
        +Load() void
    }
    class DbContext {
        <<framework>>
    }

    IMaterialRepository <|.. MaterialRepository
    IProductRepository <|.. ProductRepository
    IRecipeRepository <|.. RecipeRepository
    MaterialRepository --> AccessDbContext : 读写实体
    ProductRepository --> AccessDbContext
    RecipeRepository --> AccessDbContext
    DbContext <|-- AccessDbContext
    SqliteModules ..> IMaterialRepository : Bind().To~MaterialRepository~().InSingletonScope()
    SqliteModules ..> AccessDbContext : InSingletonScope
```

**要点与易错点**

- **仓储接口要"面向聚合根"而不是"面向表"**：本项目一个实体一个仓储，简单直接；但要注意不要在仓储里混入业务判断（例如"库存不足则报错"），那是服务层的事。
- **`AccessDbContext` 注册成 `InSingletonScope()` 是风险点**：EF 的 `DbContext` 不是线程安全的，长生命周期 + 多线程并发会踩 `A second operation started on this context` 或脏追踪。**新项目建议 `InTransientScope()`（每次解析新实例）或按工作单元（UnitOfWork）管理**。
- **接口未注册 = 运行期才炸**：`IStaticticRepository` / `StaticticRepository` 在项目中存在，但本次核查到的 `SqliteModules.Load()` 绑定只有 `AccessDbContext`、`IMaterialRepository`、`IRecipeRepository`、`IProductRepository`，未见统计仓储的绑定。凡要用到统计仓储，先补一行 `Bind<IStaticticRepository>().To<StaticticRepository>()`，否则 `Get<IStaticticRepository>()` 会在运行期抛未注册异常。

---

### 5.2 提供者（Provider）

**一句话意图**：把"获取某个能力对象"的过程封装在提供者后面，业务面向 `IXxxProvider` 拿能力，而不关心它怎么来的、什么时候创建。

**适用场景**：跨项目暴露能力（Admin 要连设备、App 要读配置）、同一能力有多种数据来源、需要延迟创建/单例缓存。

**本项目实例**

| 提供者 | 位置 | 提供的能力 |
| --- | --- | --- |
| `IPlcProvider` → `PlcProvider` | IgniteAdmin\Providers\PlcProvider.cs / IPlcProvider.cs | `ConnectionContext Context`、`ConnectionSiglePLC()` |
| `IAutoMapperProvider` → `AutoMapperProvider` | IgniteAdmin\Providers\AutoMapperProvider.cs | `IMapper GetMapper()`（`MapperConfiguration` + `AddMaps("IgniteAdmin")` + 用容器构造服务） |
| `IPlcConfigService` → `PlcConfigService` | IgniteDevices\PLC\Services\PlcConfigService.cs | `GetConfig`、`GetAllConfigs`、`ReloadConfig`（读 `appsetting.json`，带 `lock`） |
| `IAppConfigProvider` → `NavigatViewModel` | IgniteApp\Interfaces\IAppConfigProvider.cs | `HandlerName`，由配置特性反射填充 |

```mermaid
classDiagram
    class IPlcProvider {
        <<interface>>
        +ConnectionContext Context
        +ConnectionSiglePLC() ResponseResult
    }
    class PlcProvider
    class IAutoMapperProvider {
        <<interface>>
        +IMapper GetMapper()
    }
    class AutoMapperProvider {
        -MapperConfiguration _config
        +IMapper GetMapper()
    }
    class IPlcConfigService {
        <<interface>>
        +PlcConfig GetConfig(string) PlcConfig
        +IReadOnlyDictionary~string,PlcConfig~ GetAllConfigs()
        +ReloadConfig() void
    }
    class PlcConfigService {
        -Dictionary~string,PlcConfig~ _configs
        +PlcConfig GetConfig(string) PlcConfig
        -LoadConfig() void
    }
    class IAppConfigProvider {
        <<interface>>
        +string HandlerName
    }
    class NavigatViewModel {
        <<abstract>>
        +string HandlerName
    }
    class IContainer {
        <<framework>>
    }
    class ConnectionContext

    IPlcProvider <|.. PlcProvider
    IAutoMapperProvider <|.. AutoMapperProvider
    IPlcConfigService <|.. PlcConfigService
    IAppConfigProvider <|.. NavigatViewModel
    PlcProvider --> ConnectionContext
    AutoMapperProvider ..> IContainer : ConstructServicesUsing
    ConnectionContext ..> IPlcConfigService : 读取 IP/Port/串口参数
```

**要点与易错点**

- **Provider 与 Repository 的分工**：Repository 提供"数据集合"，Provider 提供"能力对象/配置/映射器"。两者都是"抽象后面藏实现"，但语义不同，别混用命名。
- `AutoMapperProvider.GetMapper()` **每次调用都 `CreateMapper()`**：`MapperConfiguration` 只建一次（构造函数里），但 `CreateMapper` 是新实例。若要缓存 mapper，应改成 `Lazy<IMapper>`；若故意不缓存（避免静态映射器持有容器），应在注释里写清楚，否则会被当成 bug。
- `PlcConfigService` 的配置读取用了 `lock (_configs)` + `ReadOnlyDictionary` 包装：**读侧返回只读视图、写侧加锁**是对的做法；但它每次 `LoadConfig` 全量重建字典，`FileSystemWatcher` 热重载已被注释掉，`ReloadConfig()` 需外部显式调用——**别以为改配置文件会自动生效**。
- `IAppConfigProvider` 实现落在抽象基类 `NavigatViewModel` 上，意味着"所有导航页面都是配置提供者"。这种"把能力摊到基类"的写法方便但耦合重，新项目优先让具体页面按需实现接口。

---

### 5.3 服务定位器（Service Locator）

**一句话意图**：提供一个全局静态入口从 IoC 容器取服务，避免到处传容器。

**本项目实例**：`IgniteApp\Infrastructure\ServiceLocator.cs`（`Container` 属性 + `Init(IContainer)` + `GetService<T>()`），由 `Bootstrapper.Configure` 里 `ServiceLocator.Init(Container)` 初始化。

```mermaid
classDiagram
    class ServiceLocator {
        +IContainer Container$
        +Init(IContainer) IContainer$
        +GetService~T~() T$
    }
    class IContainer {
        <<framework>>
        +Get~T~() T
    }
    class Bootstrapper {
        +Configure() void
    }

    Bootstrapper ..> ServiceLocator : 启动时 Init(Container)
    ServiceLocator --> IContainer : 静态持有容器
    AnyBusinessClass ..> ServiceLocator : GetService~T~()
```

**要点与易错点**

- **能用构造注入就别用服务定位器**：`ServiceLocator.GetService<T>()` 让依赖关系从构造函数里消失，单元测试无法替换依赖，运行时才暴露"没注册"。本项目的正确姿势是构造函数注入（`MainViewModel` 的五个依赖全走构造函数），而**反例就在 `NavigatViewModel` 构造函数里**：`_contentAccess = ServiceLocator.GetService<IContentAccess>()` 并塞进 `protected static` 字段，导致所有导航子类共用同一份静态配置读取器，且无法注入替身。
- **只允许在"框架无法注入"的地方用**：如静态工具类、`Bootstrapper` 早期启动、XAML 设计时构造。业务 VM 里出现 `ServiceLocator` 基本等于设计退化（`NavigatViewModel` 就是活教材）。
- `ServiceLocator.Container` 是**可写静态属性**，任何代码都能把它换掉；如果容错要求高，应改为 `private set` 并在重复 `Init` 时抛异常。

---

## 6. 本项目未落地的模式 —— 何时该引入

以下模式在五个项目中**未找到真实实例**（已逐一核查，不做臆造画图）。留作"将来遇到场景时的提醒"：

| 模式 | 何时该引入（触发信号） | 落地时的最小结构建议 |
| --- | --- | --- |
| 建造者 Builder | 构造参数 > 5 个、大量可选参数、需要分步装配（如"配方 + 参数 + 设备清单"组装成一个运行任务） | `XxxBuilder` 提供 `WithA().WithB()` 链式方法 + `Build()` 返回不可变对象 |
| 原型 Prototype | 需要"以现有对象为模板复制一份再改"（配方复制、参数模板另存为） | 实现 `ICloneable` 或 `DeepClone()`，注意嵌套集合要深拷贝 |
| 桥接 Bridge | 两个维度都在独立扩张（如"设备类型 × 通信协议"、"报表类型 × 导出格式"），继承层次爆炸 | `Abstraction` 持 `IImplementor` 引用，两边各自扩展 |
| 装饰器 Decorator | 要在不改原类的前提下叠加职责（日志、重试、缓存、权限校验套在同一服务上） | `Decorator : IService` 内含 `IService _inner`，逐层包装 |
| 组合 Composite | 出现"整机 / 模组 / 单轴"这类树形结构，且要对整棵树做同一操作（统一启停、统一采集） | `Component` 基类 + `Leaf` / `Composite`（`Composite` 持 `List<Component>`，`*--`） |
| 访问者 Visitor | 要对稳定的对象结构频繁新增"操作"（导出报表、生成校验清单、算统计），而不想改动那些类 | `IVisitor` + 各类 `Accept(IVisitor)`，新增操作只加 Visitor |
| 备忘录 Memento | 需要"撤销/回滚"（参数编辑撤销、配方修改回退） | `Originator.CreateMemento()` / `Restore(Memento)`，`Caretaker` 存栈 |

> 现状说明：本项目的"整机-模组-轴"是用扁平集合 + 分组字段表达的（如 `AxisMonItem`、`DeviceGroupService`、`SystemMenuItem.Items`），未见递归持有子组件的树形结构，因此**不构成组合模式**；`IDeletionWare` 在解决方案中未找到对应实现文件，故未纳入本手册。

---

## 7. 附录 A：项目三大基类继承树（看图先认祖）

```mermaid
classDiagram
    class Screen {
        <<framework>>
    }
    class Conductor {
        <<framework>>
    }
    class ViewModelBase {
        <<abstract>>
        +string TitleName
    }
    class NavigatViewModel {
        <<abstract>>
        +string HandlerName
    }
    class BaseDeviceViewModel {
        <<abstract>>
        +string DeviceType
    }
    class HomeViewModel
    class AsideViewModel
    class HeaderViewModel
    class FooterViewModel
    class SetViewModel
    class MonitorViewModel
    class RecipeViewModel
    class ReportViewModel
    class LoginViewModel
    class SystemSetViewModel
    class LightViewModel
    class ElectViewModel
    class PressureViewModel
    class ResistiveViewModel
    class TempAndHumViewModel
    class AxisMonViewModel
    class IOMonViewModel
    class PlcMonViewModel
    class BindViewMide {
        <<abstract>>
    }
    class GlobalPhotoViewModel
    class AlarmPopupViewModel

    Screen <|-- ViewModelBase
    Screen <|-- BaseDeviceViewModel
    Screen <|-- GlobalPhotoViewModel
    Screen <|-- AlarmPopupViewModel
    Conductor <|-- NavigatViewModel
    Conductor <|-- BindViewMide
    ViewModelBase <|-- HomeViewModel
    ViewModelBase <|-- AsideViewModel
    ViewModelBase <|-- HeaderViewModel
    ViewModelBase <|-- FooterViewModel
    ViewModelBase <|-- SetViewModel
    ViewModelBase <|-- MonitorViewModel
    ViewModelBase <|-- RecipeViewModel
    ViewModelBase <|-- ReportViewModel
    ViewModelBase <|-- LoginViewModel
    ViewModelBase <|-- SystemSetViewModel
    ViewModelBase <|-- AxisMonViewModel
    ViewModelBase <|-- IOMonViewModel
    ViewModelBase <|-- PlcMonViewModel
    NavigatViewModel <|-- HomeViewModel
    NavigatViewModel <|-- SetViewModel
    NavigatViewModel <|-- MonitorViewModel
    NavigatViewModel <|-- RecipeViewModel
    BaseDeviceViewModel <|-- LightViewModel
    BaseDeviceViewModel <|-- ElectViewModel
    BaseDeviceViewModel <|-- PressureViewModel
    BaseDeviceViewModel <|-- ResistiveViewModel
    BaseDeviceViewModel <|-- TempAndHumViewModel
    note for NavigatViewModel "Conductor 族可承载多个子屏（OneActive）"
```

---

## 8. 项目结构概览图

```mermaid
flowchart TB
    subgraph APP["IgniteApp（WPF 客户端 / 主程序）"]
        A1["Bases：ViewModelBase / NavigatViewModel / BaseDeviceViewModel"]
        A2["Modules：TangdaoModules / HomeModules / SqliteModules / AutoModules"]
        A3["Interfaces：IViewFactory / SystemSetViewFactory / IAppConfigProvider / INavigationService"]
        A4["Shell：Home / Header / Aside / Footer / Set / Monitor / Recipe / Maintion / ProcessParame"]
        A5["Dialogs：AlarmPopup / GlobalPhoto / TakePhoto ..."]
        A6["Infrastructure：ServiceLocator / Bootstrapper"]
        A7["Common：IgniteEventHandler（统计事件广播）"]
    end

    subgraph ADMIN["IgniteAdmin（管理与后台逻辑）"]
        B1["Workers：WorkstationBase / WorkstationManager"]
        B2["Providers：PlcProvider / AutoMapperProvider"]
        B3["Managers：UserManager（LoginDto 单例）"]
    end

    subgraph DEV["IgniteDevices（设备与通信）"]
        C1["Connections：ConnectionContext / IConnectionState（SerialState、TcpState）"]
        C2["PLC：Services（PlcConfigService、IPlcCommunicator）/ OmronManager"]
    end

    subgraph DB["IgniteDb（数据访问）"]
        D1["IRepositorys：IProductRepository / IMaterialRepository / IRecipeRepository / IStaticticRepository"]
        D2["Repositorys：对应实现"]
        D3["AccessDbContext（EF6 + SQLite）"]
    end

    subgraph SHARED["IgniteShared（共享契约）"]
        E1["Entitys / Globals / Models（MaterialInfo、RecipeInfo、PlcConfig ...）"]
    end

    APP --> ADMIN
    APP --> DEV
    APP --> DB
    ADMIN --> DEV
    ADMIN --> SHARED
    DEV --> SHARED
    DB --> SHARED
    A2 -.->|IoC 绑定| D1
    A2 -.->|IoC 绑定| C2
    B2 -.->|提供 IMapper| A4
    C1 -.->|状态机连接| B2
```

---

## 结语

- 本手册的模式判定全部来自**实际代码**；凡是结构近似而名称不标准的（队列式责任链、广播总线式中介者、缓存式享元），章节里都明确标注为"变体"，不做硬套。
- 复用时建议按这个顺序动手：**先查第 1 章找到模式 → 抄第 N 章类图的骨架 → 对照"要点与易错点"自查**。本项目留下的几处反例（`DeviceGroupService` 假单例、`StartAsync1` 双入口、`UpdateMessage` 抛 `NotImplementedException`、`NavigateToIndex` 的 O(n) 推进、`DbContext` 单例）价值不低于正例，遇到相似写法时请先回头看它们。
*（内容由AI生成，仅供参考）*
