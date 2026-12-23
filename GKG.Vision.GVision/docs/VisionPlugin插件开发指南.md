# GKG 视觉插件（IVisionPlugin）开发指南

> 目标读者：需要基于现有 GVision 参考实现，开发**其他品牌/类型视觉插件**（如 Halcon、Keyence、Cognex、海康、大恒等）的软件工程师。
>
> 参考实现：本仓库 `GKG.Vision.GVision\`
> 接口包：本仓库 `GKG.Vision\`（打包为 NuGet 包 `GKG.Vision`）
> 接口真正定义所在：NuGet 包 `Griffins.ImeIOT.Generic`（命名空间 `Griffins.ImeIOT.Generic.Vision`）

---

## 1. 背景与总体架构

平台（Griffins 7.1 / GKG）采用**插件化视觉驱动**设计：平台本体不依赖任何一家视觉厂商 SDK，而是通过一套稳定的接口（`IVisionPlugin` 一族）与"视觉插件 DLL"交互。插件由平台在固定目录下扫描、按 ID 加载，运行期、设计期、前端显示三种能力分别由三个工厂方法产出。

```
┌────────────────────────── 平台侧（消费者，无需改动） ──────────────────────────┐
│  vision\GKG.VisionSubMachineModules\SubMMCmdExecutor.cs                        │
│    1. VisionPluginManager.Init(<Bin>\Share\Vision)    ← 扫描插件目录            │
│    2. VisionPluginManager.CreateVisionDriver(new VisionID(出厂配置.VisionDiverID))│
│    3. vision.Init(byte[] cfgInfo)                    ← 传入 VisionInitParameters│
│    4. vision.ExecCmd(VisionCmdIDs.SearchMark, param) ← 命令式调用               │
│  demos\组件UI\Griffins.CompUI.Vision\VisionEditorFactory.cs                    │
│    5. VisionPluginManager.CreateVisionDriverDesignTime(visionID) ← 设计期编辑器  │
└──────────────────────────────────────────────────────────────────────────────────┘
                                │ 反射创建
┌────────────────────────── 插件侧（你要开发的，参考 GVision） ────────────────────┐
│  [assembly: Plugin(VisionDefAttribute.PLUGINKIND_Str, "<插件GUID>", "描述")]    │
│  [VisionDef(<VisionID>, <CategoryID>)]                                          │
│  internal class XxxPlugin : GriffinsPluginMngClass, IVisionPlugin               │
│      ├─ CreateVisionDriverObj()           → IVisionDriver（运行时，核心）        │
│      ├─ CreateVisionDriverDesignTimeObj() → IVisionDriverDesignTime（设计期）    │
│      └─ CreateFrontendVisionServiceObj()  → IFrontendVisionService?（前端，可空）│
└──────────────────────────────────────────────────────────────────────────────────┘
```

### 1.1 插件加载机制（平台内部，了解即可）

| 类型 | 所在程序集 | 作用 |
|---|---|---|
| `PluginAttribute`（`[assembly: Plugin(...)]`） | GF_Gereric | 程序集级特性，声明"这是一个插件"；`Kind` 固定为 `VisionDefAttribute.PLUGINKIND_Str`，`PluginID` 是**插件程序集自身的 GUID**（全局唯一） |
| `VisionDefAttribute` | Griffins.ImeIOT.Generic | 类级特性，声明该类实现的是哪个视觉驱动：`VisionID`（驱动 ID，GUID 字符串）+ `VisionCategoryID`（类别 ID，字符串） |
| `VisionPluginLoad` | Griffins.ImeIOT.Generic | 继承 `CompanyPluginManagerBase`，扫描插件目录，识别 `[assembly: Plugin(VisionDef...)]` 且类上带 `[VisionDef]` 的类型，登记为 `VisionPluginInfo` |
| `VisionPluginManager` | Griffins.ImeIOT.Generic | 静态门面：`Init(path)` → `CreateVisionDriver(VisionID)` / `CreateVisionDriverDesignTime(VisionID)` / `CreateFrontendVisionService(VisionID)` / 5 个 `CreateXxxConfigEditor(VisionID)` |
| `VisionID` / `VisionCategoryID` | Griffins.ImeIOT.Generic | 包装字符串 GUID 的值类型，`new VisionID("{...}")` |

**关键点**：
- 平台按 **VisionID（GUID）** 查找驱动，而非名称。因此新插件**必须有一个全局唯一的 VisionID**，并在 `GKG.Vision` 源码的 `VisionDriverIDs.cs` 中登记常量（或至少在出厂配置 `VisionSubMachineModulesFactoryCfg` 中可配置）。
- 插件 DLL 必须部署到平台传给 `VisionPluginManager.Init` 的扫描目录；该目录通过构建参数配置，不应写死盘符。
- 同一个插件程序集可包含**多个** `[VisionDef]` 类（一个 DLL 提供多个驱动）。

---

## 2. 核心接口精解（`Griffins.ImeIOT.Generic.Vision`）

> 以下签名通过对 `Griffins.ImeIOT.Generic.dll` 元数据反射获得，保证与平台一致。

### 2.1 `IVisionPlugin` —— 插件入口（必须实现）

```csharp
public interface IVisionPlugin
{
    /// <summary>插件显示名称（如 "Gvision"）。</summary>
    string Name { get; }

    /// <summary>初始化插件。pluginFileName 为插件 DLL 文件名。</summary>
    void Init(string pluginFileName);

    /// <summary>创建运行时视觉驱动（核心）。</summary>
    IVisionDriver CreateVisionDriverObj();

    /// <summary>创建设计期驱动（编辑器工厂）。</summary>
    IVisionDriverDesignTime CreateVisionDriverDesignTimeObj();

    /// <summary>创建前端视觉服务（实时图像等）；不需要可返回 null。</summary>
    IFrontendVisionService CreateFrontendVisionServiceObj();
}
```

GVision 参考实现（`GVisionPlugin.cs`，注意**类为 internal + 显式接口实现**）：

```csharp
[assembly: Plugin(VisionDefAttribute.PLUGINKIND_Str, "{7E632B12-4CF6-4CEB-A4D8-8E8E18D9D4A2}", "GVision Plugin")]

namespace GKG.Vision
{
    [VisionDef(VisionDriverIDs.Gvision, VisionDriverNames.Gvision)]
    internal class GVisionPlugin : GriffinsPluginMngClass, IVisionPlugin
    {
        private readonly Lazy<CallGVision> sharedCall = new Lazy<CallGVision>(() => new CallGVision());

        string IVisionPlugin.Name => VisionDriverNames.Gvision;
        void IVisionPlugin.Init(string pluginFileName) { }

        IVisionDriver IVisionPlugin.CreateVisionDriverObj() => new GVisionDriver(sharedCall.Value);
        IVisionDriverDesignTime IVisionPlugin.CreateVisionDriverDesignTimeObj() => new VisionDriverDesignTime();
        IFrontendVisionService? IVisionPlugin.CreateFrontendVisionServiceObj() => new FrontendVisionService();
    }
}
```

**两个 GUID 不要混淆**（新手最容易错）：
- 程序集级 `Plugin(...)` 第二个参数 = **插件程序集 GUID**（`7E632B12-...`，全平台唯一）；
- 类级 `[VisionDef(...)]` 第一个参数 = **驱动 VisionID**（GVision 为 `0D89C6E4-90D5-4B49-8D27-3ED9E6655A61`，定义在 `GKG.Vision\VisionDriverIDs.cs`），平台按它创建驱动。

### 2.2 `IVisionDriver` —— 运行时驱动（核心，必须实现）

```csharp
public interface IVisionDriver
{
    /// <summary>使用配置数据初始化驱动。cfgInfo 为 JSON 字节数组（见 3.4）。</summary>
    void Init(byte[] cfgInfo);

    /// <summary>执行一条视觉命令。参数/返回值都是基类，实际类型按 cmdID 约定（见第 3 章）。</summary>
    Vision_Cmd_Response_Base ExecCmd(string cmdID, Vision_Cmd_Param_Base param);
}
```

设计要点（从 GVision 参考实现总结）：
- **命令分发**：`ExecCmd` 内用 `switch (cmdID)` 分发到私有方法；`cmdID` 使用 `GKG.Vision.VisionCmdIDs` 常量（见 3.1）。
- **类型安全转换**：`if (param is SearchMarkParams p) { ... }` 模式匹配，未命中不处理。
- **未知命令**：`default:` 分支抛 `NotImplementedException($"{DriverName}暂时不支持{cmdID}")`。
- **无返回值的命令**：返回 `null!`。
- GVision 的 `ExecCmd` 支持：`GetFlyingRst / GrabOne / CreateModel / SearchMark / SearchBlob / CalibrateFor9Pt / CalibForFlying / CoordinateTransform / ScanCode / SetIOInstance`。

### 2.3 `IVisionDriverDesignTime` —— 设计期工厂

```csharp
public interface IVisionDriverDesignTime
{
    IVisionElectricalConfigEditor     CreateElectricalConfigEditor();
    IVisionFactoryConfigEditor        CreateFactoryConfigEditor();
    IVisionInitializationConfigEditor CreateInitializationConfigEditor();
    IVisionRecipeConfigEditor         CreateRecipeConfigEditor();
    IVisionControlPanelEditor         CreateControlPanelEditor();
    List<string> GetCameraList();      // 平台用于相机下拉列表
}
```

GVision 参考实现 `VisionDriverDesignTime.cs`：5 个方法各返回对应编辑器实例；`GetCameraList()` 返回示例相机名（`Camera_01/02/03`）。**若新驱动暂时没有某类编辑器，也要实现接口并返回一个空实现/默认实现**（平台会调用）。

### 2.4 设计期编辑器接口族

```csharp
public interface IVisionConfigEditor
{
    /// <summary>按控件 ID 获取参数编辑器（同一编辑器会被缓存复用）。</summary>
    IVisionDriverParameterEditor GetControlByID(string ControlID);
}

public interface IVisionDriverParameterEditor
{
    object View { get; }              // 返回可显示的 UI 对象（Avalonia UserControl）
    void SetCfgInfo(byte[] data);     // 载入配置
    byte[] GetCfgInfo();              // 取回配置
    event EventHandler AfterModify;   // 用户点击"应用"后触发，通知平台配置已改
}
```

五个**标记型子接口**（无新增成员，仅用于区分编辑器种类）：

| 接口 | 对应配置场景 | GVision 实现文件 |
|---|---|---|
| `IVisionControlPanelEditor` | 控制面板（曝光/增益/对比度） | `DesignTime\ControlPanelEditor\` |
| `IVisionElectricalConfigEditor` | 电气配置（相机触发模式） | `DesignTime\ElectricalConfigEditor\` |
| `IVisionFactoryConfigEditor` | 出厂配置（分辨率/彩色黑白） | `DesignTime\FactoryConfigEditor\` |
| `IVisionInitializationConfigEditor` | 初始化配置（曝光值/增益） | `DesignTime\InitializationConfigEditor\` |
| `IVisionRecipeConfigEditor` | 配方配置（Mark + 2D 检测） | `DesignTime\RecipeConfigEditor\` |

GVision 的实现套路（**新插件可直接照抄该分层**，见 5.5）：

```
XxxEditor                : VisionConfigEditorBase, IVisionXxxConfigEditor      （薄壳）
XxxEditorViewModel       : VisionConfigEditorViewModel("Xxx")                   （管理参数编辑器缓存）
XxxParameterEditor       : VisionDriverParameterEditorBase<XxxView>             （薄壳）
XxxParameterEditorViewModel : VisionDriverParameterEditorViewModelBase          （真正的数据编辑逻辑）
XxxParameterEditorView   : UserControl, IVisionDriverParameterEditorView        （.axaml + code-behind）
```

### 2.5 `IFrontendVisionService` —— 前端实时图像（可选）

```csharp
public interface IFrontendVisionService : IDisposable
{
    event EventHandler<GrabImageSucceededEventArgs> GrabImageSucceeded;
}

public class GrabImageSucceededEventArgs : EventArgs
{
    public byte[] ImageBytes { get; set; }   // 图像编码字节（GVision 用 BMP）
    public int    CamID      { get; set; }
    public GrabImageSucceededEventArgs(byte[] imageBytes);
    public GrabImageSucceededEventArgs(byte[] imageBytes, int camId);
}
```

- 该服务把"相机实时/抓图图像"以 `byte[]` 事件推给前端（UI/Web 层）。
- **不需要实时图像可返回 null**（接口未标注可空，但实现允许返回 null，平台侧会判空）。
- GVision 实现：内部用 `ShareMemRPCLite.GVisionRealtimeBitmapClient` 订阅 GVisionQt 进程的实时帧，收到 `Bitmap` 后经 `ImageConvertHelper.BitmapToBytes(img, ImageFormat.Bmp)` 转 `byte[]` 再触发 `GrabImageSucceeded`；`Dispose()` 里释放订阅。

### 2.6 命令基类（标记类型）

```csharp
public class Vision_Cmd_Param_Base   { }   // 所有命令参数类型的基类
public class Vision_Cmd_Response_Base { }   // 所有命令结果类型的基类
```

命令参数/结果类型（如 `SearchMarkParams`、`SearchMarkResult`）定义在 **GKG.Vision 包**（`GKG` 命名空间，`VisionParameters.cs`），详见第 3 章。

### 2.7 辅助类型

```csharp
public class VisionDefAttribute : Attribute
{
    public const string PLUGINKIND_Str = "...";            // 插件种类 GUID 字符串，用于 [assembly: Plugin]
    public static readonly Guid PLUGINKIND;
    public VisionDefAttribute(string visionIDStr, string visionCategoryIDStr);
    public VisionID VisionID { get; }
    public VisionCategoryID VisionCategoryID { get; }
}
```

---

## 3. 命令协议（`GKG.Vision` 包，`GKG` 命名空间）

> 平台与驱动之间**只有一条命令通道** `ExecCmd(cmdID, param)`。`cmdID` 常量与参数/结果类型都定义在 `GKG.Vision` 包的源码中，**新驱动尽量复用；确需扩展时在 `GKG.Vision` 源码中新增**（会影响所有驱动，改动需谨慎）。

### 3.1 命令 ID（`GKG.Vision.VisionCmdIDs`）

| 命令 | 参数类型 | 结果类型 | 说明 |
|---|---|---|---|
| `GetFlyingRst` | — | `FlyingRst` | 获取飞拍结果点集 |
| `GrabOne` | null | —（null） | 触发一次采图 |
| `CreateModel` | `SearchMarkParams` | —（null） | 创建模板模型 |
| `SearchMark` | `SearchMarkParams` | `SearchMarkResult` | 搜 Mark 点（定位） |
| `SearchBlob` | `SearchBlobParams` | `TwoDResultBase` 及其子类 | 2D 检测（胶点/面积等） |
| `CalibrateFor9Pt` | `SearchMarkParams` | `CalibrateFor9PtRespose` | 九点标定 |
| `CalibForFlying` | `SearchMarkParams` | —（null） | 飞拍标定 |
| `CoordinateTransform` | `CoordinateTransformParams` | `CoordinateTransformResponse` | 图像坐标 → 物理坐标 |
| `ScanCode` | `ScanCodeParams` | `ScanCodeResult` | 扫码 |
| `SetIOInstance` | `SetIOInstanceParams` | —（null） | 注入飞拍/触发 IO |

### 3.2 常用参数类型（节选，均在 `GKG` 命名空间）

```csharp
public class VisionInitParameters           // 平台传给 IVisionDriver.Init(byte[]) 的内容
{
    public string DriverName { get; set; } = "GVision";
    public int    CameraID   { get; set; } = 0;
    public bool   EnableFlying { get; set; }
}

public class SearchMarkParams : Vision_Cmd_Param_Base
{
    public string ModelPath { get; set; } = "";
    public double mmPerPixel { get; set; }
    public CameraParameters CameraParameters { get; set; }
    public LightParameters  LightParameters  { get; set; }
    public MarkScriptParameters ScriptParameters { get; set; }  // Mark 定位脚本参数（分数/角度/Blob/ROI…）
}

public class SearchBlobParams : Vision_Cmd_Param_Base
{
    public string ModelPath { get; set; } = "";
    public CameraParameters CameraParameters { get; set; }
    public LightParameters  LightParameters  { get; set; }
    public TwoDScriptParameters ScriptParameters { get; set; }  // 2D 检测脚本（阈值/极性/通过条件/ROI…）
}

public class ScanCodeParams : Vision_Cmd_Param_Base
{
    public int    CameraIndex { get; set; }
    public string ModelPath   { get; set; } = "";
}

public class SetIOInstanceParams : Vision_Cmd_Param_Base
{
    public IStateReadWrite ChangeCCDOrJet { get; set; }   // Griffins.ImeIOT.Generic.ElectronicControl
    public IStateReadWrite TriggerCCDIO   { get; set; }
}
```

### 3.3 常用结果类型

```csharp
public class SearchMarkResult : Vision_Cmd_Response_Base
{
    public bool    IsOk   { get; set; }
    public Point2D Offset { get; set; }   // Mark 偏移
    public double  Angle  { get; set; }
    public double  ScaleX { get; set; }
    public double  ScaleY { get; set; }
}

public class TwoDResultBase : Vision_Cmd_Response_Base
{
    public DetectionPassType PassType { get; }        // 由子类固定
    public bool IsOk { get; set; }
    public static TwoDResultBase Create(DetectionPassType type);  // 工厂
    public virtual string ToJson();  public virtual void FromJson(string json);
}
// 子类：TotalAreaTwoDResult / GlueSpotCountTwoDResult / MaxGlueSpotAreaTwoDResult
//       / GlueSpotTwoDResult / MissingGlueSpotTwoDResult / DisableTwoDResult
// 按 DetectionPassType 通过 TwoDResultBase.Create(...) 创建后再填充数据。

public class ScanCodeResult : Vision_Cmd_Response_Base { public string Code { get; set; } }
public class FlyingRst       : Vision_Cmd_Response_Base { public Point2D[] Points { get; set; } }
public class CalibrateFor9PtRespose : Vision_Cmd_Response_Base { public Point2D Point { get; set; } }
public class CoordinateTransformResponse : Vision_Cmd_Response_Base { public Point2D Point { get; set; } }
```

> `Point2D` 定义在 `Griffins.ImeIOT.Generic.Vision`；`IStateReadWrite` 定义在 `Griffins.ImeIOT.Generic.ElectronicControl`。
> 完整参数族（ROI、Blob、检测通过条件、光源等）见本仓库 `GKG.Vision\VisionService\Back\VisionParameters.cs`。

### 3.4 序列化约定

- **`byte[]` = JSON 字节**。平台与设计器之间所有配置均以 JSON 字节数组传递。
- 平台侧用 `JsonObjConvert`（GKG 包的 JSON 封装）：`JsonObjConvert.ToJSonBytes(obj)` / `FromJSonBytes<T>(bytes)`。
- 设计器侧 GVision 封装了 `VisionJson.ToBytes / FromBytes<T>`（容错，失败返回默认实例），新插件可直接复用。

---

## 4. GVision 参考实现拆解（逐文件）

### 4.1 项目与打包配置（`GKG.Vision.GVision.csproj`）

| 配置 | 值 | 含义 |
|---|---|---|
| `TargetFramework` | `net9.0-windows` | 与 Windows 平台能力一致 |
| `OutputPath` | SDK 默认 `bin\<配置>\<目标框架>` | 构建输出与部署目录分离 |
| `VisionPluginDeployPath` | 由 `build.ps1 -DeployPath` 传入 | 仅显式部署时执行复制 |
| `PackageOutputPath` | `artifacts\packages` | 统一保存本次构建的 nupkg |
| `GeneratePackageOnBuild` | True | 构建即打包 |
| `CopyLocalLockFileAssemblies` | false | 不拷贝依赖（平台目录已有） |
| `EnableVisionPluginDeploy` | false | 默认构建不修改平台安装目录 |

包引用：`Avalonia 11.3.11`（设计期 UI）、`GKG 1.0.0`、`GKG.ElectronicControl 1.0.0`、`Griffins.ImeIOT.Generic 7.1.0`；项目引用本仓库的 `GKG.Vision` 和唯一通信仓库的 `GKG.ShareMemRPCLite.Net9`。通信 DLL 设置为复制到插件输出目录。

### 4.2 `GVisionPlugin.cs` —— 入口（见 2.1 代码）

### 4.3 `GVisionDriver.cs` —— 运行时驱动（重点阅读）

结构：
- **常量区**：`DefaultDriverName`、RPC 方法名（`CreateModel / FindModel / SearchBlob / ScanCode / CalibFor9Pt / CalibForFlying / GrabOne`）、参数键 `ModelPath`。
- **IO 与飞拍**：`SetIOInstance(List<IStateReadWrite>)` 取前两个 IO（换 CCD/触发），`TriggerCCD()` 用 IO 输出脉冲；`RunAndWaitAfterTrigger` = `RunNoWait → TriggerCCD → WaitRst` 的完整飞拍流程。
- **私有命令实现**：`CreateModel / SearchMark / SearchBlob / CalibrateFor9Pt / CalibForFlying / ScanCode / GetFlyingRst / GrabOne / CoordinateTransform`；**未实现**的方法抛 `NotSupportedException`（`Preprocess / SearchLine / SearchCircle / SearchContour / Detect`）。
- **RPC 辅助**：
  - `CreateParam(key, value)` → `Tuple<string,string>`（`ModelPath` 键约定）；
  - `GetBool / GetDouble(SGVisionRtn, key, default)` → 从返回字典取值；
  - `GetHomographyMatrix(SGVisionRtn)` → 读 `dOutMat9{0..8}` 9 元素单应矩阵；
  - `MapPoint2d(row, col, ...)` → 用单应矩阵算物理坐标。
- **ExecCmd 分发**（第 2.2 节模式）——新驱动直接复用这个骨架。

```csharp
Vision_Cmd_Response_Base IVisionDriver.ExecCmd(string cmdID, Vision_Cmd_Param_Base param)
{
    switch (cmdID)
    {
        case VisionCmdIDs.SearchMark:
            if (param is SearchMarkParams p) return SearchMark(p);
            break;
        case VisionCmdIDs.GrabOne:
            GrabOne();
            break;
        // ... 其余命令 ...
        default:
            throw new NotImplementedException($"{DefaultDriverName}暂时不支持{cmdID}");
    }
    return null!;
}
```

### 4.4 `FrontendVisionService.cs` —— 前端服务（见 2.5）

### 4.5 设计期 `DesignTime\` —— 编辑器（照抄套路）

配置数据结构定义在 `DesignTime\Common\GVisionConfigData.cs`（每类编辑器一个 Params 类）：

| 编辑器 | 配置类 | 字段 |
|---|---|---|
| 控制面板 | `GVisionControlPanelParams` | ExposureValue / ExposureGain / ContrastValue |
| 电气配置 | `GVisionElectricalConfigParams` | TriggerMode（`CameraTriggerMode` 枚举） |
| 出厂配置 | `GVisionFactoryConfigParams` | Resolution（`CameraResolution`）/ IsColor |
| 初始化配置 | `GVisionInitializationConfigParams` | ExposureValue / ExposureGain |
| 配方配置 | `GVisionRecipeConfigParams` | MarkParams（SearchMarkParams）/ BlobParams（SearchBlobParams） |

分层职责（一个编辑器 5 个文件，`ControlPanel` 为例）：

1. **`VisionControlPanelEditor.cs`**（薄壳）
   ```csharp
   internal sealed class VisionControlPanelEditor : VisionConfigEditorBase, IVisionControlPanelEditor
   {
       public VisionControlPanelEditor() : base(new VisionControlPanelEditorViewModel()) { }
   }
   ```
2. **`VisionControlPanelEditorViewModel.cs`**（`VisionConfigEditorViewModel` 子类，重写 `CreateParameterEditor()` 返回参数编辑器）。
3. **`VisionControlPanelParameterEditor.cs`**（薄壳）
   ```csharp
   internal sealed class VisionControlPanelParameterEditor
       : VisionDriverParameterEditorBase<VisionControlPanelParameterEditorView>, IVisionDriverParameterEditor
   {
       public VisionControlPanelParameterEditor() : base(new VisionControlPanelParameterEditorViewModel()) { }
   }
   ```
4. **`VisionControlPanelParameterEditorViewModel.cs`**：真正逻辑 —— `SetData(byte[])` 用 `VisionJson.FromBytes<T>` 反序列化到 Params 并回填 UI 属性；`TryApply()` 把 UI 值写回 Params、`VisionJson.ToBytes` 存回 `_data`，返回 true。
5. **`VisionControlPanelParameterEditorView.axaml + .cs`**：Avalonia `UserControl`，实现 `IVisionDriverParameterEditorView`；`ApplyButton_Click` 中 `_viewModel.TryApply()` 成功后触发 `AfterModify`。

> 公共基类（可直接复用，新插件无需改动）：
> `DesignTime\Common\VisionConfigEditorBase.cs`、`VisionConfigEditorViewModel.cs`、
> `VisionDriverParameterEditorBase.cs`、`VisionDriverParameterEditorViewModelBase.cs`、`VisionJson.cs`。

### 4.6 通信层 `ShareMemRPCLite`（仅 GVision 需要）

GVision 与独立进程 **GVisionQt** 通过**共享内存 + 事件 + JSON 文本**通信：

- `CallGVision`：RPC 客户端。`RunNoWait(tabName, port, params)` 写入共享内存命令；`WaitRst(port, out SGVisionRtn, timeout)` 等待结果；`RunAndWaitRst` 带重连/重试；`SendOrder` 发送任意命令。命令格式：`方法名,键1=值1,键2=值2`。
- `SGVisionRtn`：结果结构，含 `IntDic / DoubleDic / BoolDic / StringDic` 四个字典，GVision 侧通过字典键回传结果（如 `IsOk`、`OffsetX`、`OffsetY`、`Angle`、`dOutMat9{i}`、`Code`）。
- `GVisionRealtimeBitmapClient`：实时图像订阅封装（自动保活/重订阅），事件 `BitmapReceived` 带 `System.Drawing.Bitmap`。
- 共享内存名固定：`GVision_Run_CShapeRPC{id}` / `Local\GVision_Image_CShapeRPC{id}`。

**新厂商插件一般不需要这套**：直接引用厂商 SDK（Halcon 等）替换即可，把厂商调用封装在驱动内部，对外只暴露 `IVisionDriver`。

---

## 5. 开发新插件：Step-by-Step

### 5.0 前置准备

1. 用 GUID 生成器生成 **2 个新 GUID**：插件程序集 GUID（`Plugin` 特性用）、驱动 VisionID（`VisionDef` 特性用）。
2. 在 `basic-library\GKG.Vision\VisionDriverIDs.cs` 增加驱动 ID 常量、`VisionDriverNames.cs` 增加名称常量（例如 `Halcon`）。若不方便改公共包，先在插件项目内定义，后续再并入。
3. 创建项目目录 `basic-library\GKG.Vision.<厂商名>\`，确认平台 `vision\GKG.VisionSubMachineModules` 的出厂配置 `VisionDiverID` 可配置为该新 ID（`VisionSubMachineModulesFactoryCfg.VisionDiverID` 默认值可改为新 ID，或运行时配置）。

### 5.1 项目模板（`GKG.Vision.<厂商名>.csproj`）

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net9.0-windows</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <GeneratePackageOnBuild>True</GeneratePackageOnBuild>
    <CopyLocalLockFileAssemblies>false</CopyLocalLockFileAssemblies>
    <Company>GKG</Company>
    <AssemblyVersion>1.0.0.1</AssemblyVersion>
    <FileVersion>1.0.0.1</FileVersion>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Avalonia" Version="11.3.11" />
    <PackageReference Include="GKG" Version="1.0.0" />
    <PackageReference Include="GKG.ElectronicControl" Version="1.0.0" />
    <PackageReference Include="GKG.Vision" Version="1.0.0" />
    <PackageReference Include="Griffins.ImeIOT.Generic" Version="7.1.0" />
    <!-- 厂商 SDK 引用按需添加 -->
  </ItemGroup>
  <Target Name="DeployVisionPlugin" AfterTargets="Build"
          Condition="'$(EnableVisionPluginDeploy)' == 'true'">
    <PropertyGroup>
      <NormalizedVisionPluginDeployPath>$([MSBuild]::EnsureTrailingSlash('$(VisionPluginDeployPath)'))</NormalizedVisionPluginDeployPath>
    </PropertyGroup>
    <MakeDir Directories="$(NormalizedVisionPluginDeployPath)" />
    <ItemGroup>
      <VisionPluginDeployFiles Include="$(TargetDir)**\*.*"
          Exclude="$(TargetDir)ref\**\*.*;$(TargetDir)*.deps.json;$(TargetDir)*.runtimeconfig.json" />
    </ItemGroup>
    <Copy SourceFiles="@(VisionPluginDeployFiles)"
          DestinationFiles="@(VisionPluginDeployFiles->'$(NormalizedVisionPluginDeployPath)%(RecursiveDir)%(Filename)%(Extension)')"
          SkipUnchangedFiles="true" />
  </Target>
</Project>
```

### 5.2 入口类模板（`<Vendor>Plugin.cs`）

```csharp
using GF_Gereric;
using Griffins.ImeIOT.Generic.Vision;

[assembly: Plugin(VisionDefAttribute.PLUGINKIND_Str, "{<插件程序集GUID>}", "<Vendor> Vision Plugin")]

namespace GKG.Vision
{
    [VisionDef(VisionDriverIDs.Halcon, VisionDriverNames.Halcon)]   // 5.0 步骤 2 登记的常量
    internal class HalconPlugin : GriffinsPluginMngClass, IVisionPlugin
    {
        string IVisionPlugin.Name => VisionDriverNames.Halcon;
        void IVisionPlugin.Init(string pluginFileName) { }

        IVisionDriver IVisionPlugin.CreateVisionDriverObj()
            => new HalconDriver();

        IVisionDriverDesignTime IVisionPlugin.CreateVisionDriverDesignTimeObj()
            => new HalconDriverDesignTime();

        IFrontendVisionService? IVisionPlugin.CreateFrontendVisionServiceObj()
            => null;   // 不需要实时图像服务就返回 null
    }
}
```

### 5.3 驱动模板（`<Vendor>Driver.cs`）

```csharp
using Griffins.ImeIOT.Generic.Vision;
using GKG;

namespace GKG.Vision
{
    public class HalconDriver : IVisionDriver
    {
        public const string DefaultDriverName = "Halcon";
        private HalconInitParameters _initParams = new();

        void IVisionDriver.Init(byte[] cfgInfo)
        {
            // 参考：平台传入 VisionInitParameters 的 JSON
            // var p = JsonObjConvert.FromJSonBytes<VisionInitParameters>(cfgInfo);
            // _initParams.CameraID = p.CameraID; _initParams.EnableFlying = p.EnableFlying;
            // 初始化厂商 SDK、连接相机...
        }

        Vision_Cmd_Response_Base IVisionDriver.ExecCmd(string cmdID, Vision_Cmd_Param_Base param)
        {
            switch (cmdID)
            {
                case VisionCmdIDs.SearchMark:
                    if (param is SearchMarkParams p) return SearchMark(p);
                    break;
                case VisionCmdIDs.SearchBlob:
                    if (param is SearchBlobParams b) return SearchBlob(b);
                    break;
                case VisionCmdIDs.CreateModel:
                    if (param is SearchMarkParams c) { CreateModel(c); }
                    break;
                case VisionCmdIDs.ScanCode:
                    if (param is ScanCodeParams s) return ScanCode(s);
                    break;
                case VisionCmdIDs.SetIOInstance:
                    if (param is SetIOInstanceParams io) { /* 保存触发 IO */ }
                    break;
                case VisionCmdIDs.GrabOne:
                    GrabOne();
                    break;
                // 其他命令按需实现；未实现的命令不要放在这里
                default:
                    throw new NotImplementedException($"{DefaultDriverName}暂时不支持{cmdID}");
            }
            return null!;
        }

        // —— 私有实现：这里调用厂商 SDK ——
        private SearchMarkResult SearchMark(SearchMarkParams p) { /* ... */ }
        private TwoDResultBase SearchBlob(SearchBlobParams p) { /* ... */ }
        private void CreateModel(SearchMarkParams p) { /* ... */ }
        private ScanCodeResult ScanCode(ScanCodeParams s) { /* ... */ }
        private void GrabOne() { /* ... */ }
    }
}
```

### 5.4 设计期模板

- 至少实现 `IVisionDriverDesignTime`（5 个编辑器 + `GetCameraList`）。最简单做法：每个编辑器返回一个"占位"实现 —— 继承 `VisionConfigEditorBase`，ViewModel 的 `CreateParameterEditor()` 返回一个带提示文字的简单 View（或直接复用 GVision 的 `VisionDriverParameterEditorViewModelBase` + 空 View）。
- 编辑器 UI 若使用 Avalonia，请保持 `Avalonia 11.3.11` 与平台一致。

### 5.5 构建、打包、验证

1. 执行 `pwsh .\build.ps1 -Configuration Release` 构建和打包；需要部署时追加 `-DeployPath "<平台扫描目录>"`。
2. 确认平台配置（`VisionSubMachineModulesFactoryCfg` 的 `VisionDiverID`）指向新驱动 ID。
3. 启动平台，观察 `VisionPluginManager.Init` 是否成功扫描到新 DLL（可用调试输出/日志确认 `GetAllVisionDriverInfos()` 包含新驱动）。
4. 用 `VisionPluginManager.CreateVisionDriver(new VisionID(<新ID>))` 验证创建，`ExecCmd` 逐条验证命令。

### 5.6 开发检查清单（Checklist）

- [ ] 程序集级 `[assembly: Plugin(VisionDefAttribute.PLUGINKIND_Str, ...)]` GUID 唯一
- [ ] 类级 `[VisionDef(<VisionID>, <CategoryID>)]`，VisionID 唯一且已在 `VisionDriverIDs` 登记
- [ ] 类为 `internal`，显式实现接口成员
- [ ] `Name` 返回唯一名称；`Init(string)` 至少空实现
- [ ] `CreateVisionDriverObj()` 返回驱动实例（不抛异常）
- [ ] `CreateVisionDriverDesignTimeObj()` 返回设计期对象（5 个编辑器 + GetCameraList）
- [ ] `CreateFrontendVisionServiceObj()` 返回服务或 null
- [ ] `ExecCmd` 覆盖平台会调用的命令（至少 SearchMark/SearchBlob/CreateModel/GrabOne/SetIOInstance/ScanCode 中需要的）
- [ ] `ExecCmd` 中参数类型用 `is` 模式匹配，未知命令抛 `NotImplementedException`
- [ ] 有返回值的命令返回正确的 `Vision_Cmd_Response_Base` 子类，无返回值的返回 `null!`
- [ ] `Init(byte[])` 解析传入的 `VisionInitParameters` JSON（见第 6 章坑位提醒）
- [ ] 输出路径/部署路径正确，DLL 已部署到平台实际传给 `VisionPluginManager.Init` 的目录
- [ ] 源码保存为 UTF-8，避免注释乱码
- [ ] 打包产物 nupkg 版本号递增

---

## 6. 注意事项与坑（从 GVision 参考实现总结）

1. **`IVisionDriver.Init` 不能留空**：平台 `SubMMCmdExecutor` 会调用 `vision.Init(JsonObjConvert.ToJSonBytes(new VisionInitParameters { EnableFlying = true }))`。当前 GVision 实现会解析并保存 `CameraID` 和 `EnableFlying`，空数据、损坏 JSON 回退到默认配置，负数相机编号归零；新驱动也必须提供等价处理。
2. **`ExecCmd` 参数可能为 null**（如 `GrabOne`），分发时先判空/类型匹配。
3. **命令协议是全局约定的**：`VisionCmdIDs` 常量与参数类型在 `GKG.Vision` 包中；新增命令需要同步修改包与平台消费方，尽量复用现有命令。
4. **两个 GUID 语义不同**：`Plugin` 特性的 GUID 标识插件程序集；`VisionDef` 的 GUID 标识驱动。平台按后者创建驱动，务必保证后者唯一且与出厂配置一致。
5. **类要 `internal` + 显式接口实现**：与参考实现保持一致，避免暴露不必要 API。
6. **设计期接口都要实现**：`IVisionDriverDesignTime` 的 5 个编辑器方法平台都会调，不能只实现一部分；暂缺功能时返回占位实现。
7. **前端服务可返回 null**：平台已做判空处理；不需要实时图像的新插件直接返回 null 最省事。
8. **Avalonia 版本必须与平台一致**（11.3.11），否则设计期 UI 在平台进程内加载会版本冲突。
9. **序列化统一用 `JsonObjConvert`/`VisionJson`**（JSON 字节数组），不要自造二进制格式，否则与平台/设计器不互通。
10. **文件编码**：参考实现 `GVisionDriver.cs` 顶部注释已出现乱码（GBK/UTF-8 混用），新代码统一 UTF-8（带 BOM 或无 BOM 均可，但注释里不要复制乱码）。
11. **`Point2D`、`IStateReadWrite`、`Vision_Cmd_*_Base` 等基础类型来自 `Griffins.ImeIOT.Generic`**，不要自己定义同名类型，否则平台侧类型转换失败。
12. **GVision 特有逻辑不要照搬**：`ShareMemRPCLite`、按 `CalibrationId` 交给 CameraShow 执行的坐标转换、`CalibForFlying` 等均属于 GVision 适配逻辑，新驱动应按厂商 SDK 能力实现。
13. **部署目录**：构建输出与部署目录分离；部署目标必须与平台实际传给 `VisionPluginManager.Init` 的扫描目录一致。
14. **`GeneratePackageOnBuild` 每次构建都会生成 nupkg**，版本号记得递增，避免本地源覆盖混乱。

---

## 7. 关键文件速查

| 路径 | 内容 |
|---|---|
| `basic-library\GKG.Vision\VisionDriverIDs.cs` | 驱动 ID 常量（**新驱动在此登记**） |
| `basic-library\GKG.Vision\VisionDriverNames.cs` | 驱动名称常量（**新驱动在此登记**） |
| `basic-library\GKG.Vision\VisionService\Back\VisionCmdIDsParams.cs` | `VisionCmdIDs` 命令 ID 常量 |
| `basic-library\GKG.Vision\VisionService\Back\VisionParameters.cs` | 全部命令参数/结果类型（SearchMark/SearchBlob/ScanCode/2D 检测…） |
| `basic-library\GKG.Vision\Message\VisionDriverCreator.cs` | 通过内部消息服务获取驱动的另一入口（可选使用） |
| `basic-library\GKG.Vision.GVision\GVisionPlugin.cs` | 插件入口（参考） |
| `basic-library\GKG.Vision.GVision\GVisionDriver.cs` | 运行时驱动 + ExecCmd 分发（参考） |
| `basic-library\GKG.Vision.GVision\FrontendVisionService.cs` | 前端实时图像服务（参考） |
| `basic-library\GKG.Vision.GVision\DesignTime\VisionDriverDesignTime.cs` | 设计期工厂（参考） |
| `basic-library\GKG.Vision.GVision\DesignTime\Common\` | 编辑器公共基类（可复用） |
| `basic-library\GKG.Vision.GVision\DesignTime\Common\GVisionConfigData.cs` | GVision 各编辑器配置数据类（参考） |
| `basic-library\ShareMemRPCLite\CallGVision.cs` | GVision ↔ GVisionQt 共享内存 RPC（仅 GVision） |
| `basic-library\ShareMemRPCLite\StructBase.cs` | `SGVisionRtn` 结果结构（仅 GVision） |
| `vision\GKG.VisionSubMachineModules\SubMMCmdExecutor.cs` | 平台消费侧（看它如何调用驱动） |
| `vision\VisionSubMachineModules\Module\VisionSubMachineModulesFactoryCfg.cs` | 出厂配置选驱动（VisionDiverID） |
| `demos\组件UI\Griffins.CompUI.Vision\CompUI\PageType\Common\VisionEditorFactory.cs` | 设计期消费侧示例 |

---

## 8. 常见问题（FAQ）

**Q1：新插件需要前端实时图像吗？**
不需要就直接 `CreateFrontendVisionServiceObj() => null`。需要则实现 `IFrontendVisionService`：从厂商 SDK 拿到图像帧，转 `byte[]`（如 `ImageConvertHelper.BitmapToBytes(img, ImageFormat.Bmp)`），触发 `GrabImageSucceeded`，并实现 `Dispose`。

**Q2：厂商只有灰度图/RAW 数据，`byte[]` 用什么格式？**
`GrabImageSucceededEventArgs.ImageBytes` 是给前端显示的编码图像，用 BMP/PNG/JPEG 均可（GVision 用 BMP）。命令结果里的坐标/数值走 `SGVisionRtn` 式字典或结果对象，与图像格式无关。

**Q3：新驱动要支持"直线/圆/轮廓检测"，但 `VisionCmdIDs` 里没有？**
`GVisionDriver` 私有方法预留了 `SearchLine/SearchCircle/SearchContour`（当前抛 `NotSupportedException`），但命令常量尚未在 `VisionCmdIDs` 定义。需要与平台约定新增命令 ID + 参数/结果类型，并同步 `GKG.Vision` 包与平台消费方；属于**协议扩展**，走评审流程。

**Q4：一个 DLL 能做多个驱动吗？**
可以。程序集级 `Plugin` 特性一个，类级 `[VisionDef]` 可以标注多个类，每个类实现 `IVisionPlugin`。

**Q5：`VisionID` 用名称不行吗？**
平台用 GUID 查找（`new VisionID(string)` 包装）。名称 `Name` 仅用于显示。出厂配置 `VisionDiverID` 存的是 GUID 字符串。

**Q6：如何调试插件加载失败？**
确认 DLL 已部署到 `Bin\Share\Vision`；检查 `Plugin` 特性 `Kind` 是否等于 `VisionDefAttribute.PLUGINKIND_Str`；检查程序集目标框架 net9.0 与平台一致；查看平台日志中 `VisionPluginManager` 相关输出；可临时在 `VisionPluginLoad.CheckAddVisionPlugin` 处打断点（平台侧源码需可调试）。

---

*文档基于 GKGPlatForm 仓库当前代码与 Griffins.ImeIOT.Generic 7.1.0 / GKG.Vision 1.0.0 程序集元数据整理。接口定义以 NuGet 包实际内容为准。*
