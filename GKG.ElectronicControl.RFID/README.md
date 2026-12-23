# RFID 读写器驱动与标签协议 (GKG.ElectronicControl.RFID)

本项目将思古 HF Modbus SDK 封装为基础库中的 RFID 读写器驱动，供上层统一建立串口连接、查询读头版本，以及读写标签寄存器原始数据。

同一包内提供读头驱动和标签协议. `IRfidReader` 负责寄存器读写, 功能头负责固定区域和字节与文本的转换, `IRfidTagCodec` 负责解析和组装标签文本. 已有 `Data` 字符串时可以直接解析, 无需连接设备.

## 1. 类型与接口

| 类型 | 说明 |
|---|---|
| `IRfidReader` | RFID 读写器通用接口，定义连接状态、连接/断开、版本查询、标签内存读取和写入。 |
| `SygoleRfidReader` | 基于思古 `Sygole.HFModbus` SDK 的串口读头实现。 |
| `SygoleRfidConnectionOptions` | 思古读头连接参数：串口名称、波特率和连接检测用的设备地址。 |
| `RfidReaderVersion` | 读头软件、硬件版本的原始字节数据；版本字节的具体格式由读头型号决定。 |
| `Protocol.RfidTagCodecFactory` | 注册协议, 获取协议列表, 根据协议 ID 创建编解码器. |
| `Protocol.RfidProtocolInfo` | 协议 ID、显示名称和说明. |
| `Protocol.Tray.GkgTrayV1Codec` | GKG 料盘协议 V1, 协议 ID 为 `GKG.Tray.V1`. |
| `Protocol.IRfidTagCodec` | 解析标签文本并按协议生成写回文本. |
| `Protocol.IRfidTagData` | 保存读卡原文, 提供按字段名取值的 `TryGetValue<T>` 方法. |
| `Protocol.Tray.TrayTagData` | Tray 协议的解析结果, 包含大板码, 时间文本和按编号索引的穴位状态. |

## 2. 连接参数

| 参数 | 说明 |
|---|---|
| `PortName` | 读头所连接的串口名称，例如 `COM3`。 |
| `BaudRate` | 串口波特率，必须与读头配置一致且大于 0。 |
| `DeviceAddress` | `Connect()` 时用于查询版本、确认读头在线的设备地址。后续各读写方法也显式接收 `deviceId`，通常使用同一地址。 |

## 3. 使用方式

### 3.1 从读卡事件获取解析结果

收到 `ReadRFIDAction_Finished` 事件后, 先确认 `Result` 为 `true`, 再将 `Data` 字符串传给 `TryParse`. **解析成功时, `out var tag` 就是结果对象**, 无需再调用 `GetResult`. 同一盘的多个处理步骤可以复用 `tag`.

```csharp
using System;
using System.Collections.Generic;
using GKG.ElectronicControl.RFID.Protocol;
using GKG.ElectronicControl.RFID.Protocol.Tray;

var factory = new RfidTagCodecFactory();
foreach (var info in factory.GetProtocols())
    Console.WriteLine($"{info.Id}  {info.Name}  {info.Description}");

// 同一实例可以处理不同穴位数的料盘.
IRfidTagCodec codec = factory.Create(GkgTrayV1Codec.Id);

// 在读卡成功回调中, 用事件的 Data 字符串替换这条样例.
string raw = "PCB01261217153000*_3_U:2-0;3-2;1-1";
if (!codec.TryParse(raw, out var tag, out var error))
{
    Console.WriteLine($"标签格式错误: {error}");
    return;
}

// 通用接口按字段名取值.
if (tag.TryGetValue<string>("BoardCode", out var boardCode))
    Console.WriteLine(boardCode); // PCB01

if (tag.TryGetValue<string>("TimestampText", out var time))
    Console.WriteLine(time); // 261217153000

if (tag.TryGetValue<IReadOnlyDictionary<int, TrayCavityStatus>>("Cavities", out var cavities)
    && cavities.TryGetValue(2, out var status))
    Console.WriteLine(status); // Empty

// 已知是 Tray 协议时, 可直接使用强类型属性.
if (tag is TrayTagData tray)
{
    Console.WriteLine(tray.Cavities[1]); // Ok, 按穴位编号查询

    // 如需写回, 复制整盘状态并更新目标穴位, 保留原始读卡结果.
    var states = new Dictionary<int, TrayCavityStatus>(tray.Cavities);
    states[1] = TrayCavityStatus.Ng;
    string text = codec.Encode(tray with { Cavities = states });
    Console.WriteLine(text); // PCB01261217153000*_3_U:1-2;2-0;3-2
}
```

### 3.2 解析结果和写回规则

`Result` 表示读卡是否成功, `TryParse` 的返回值表示标签内容是否符合所选协议.

| `TryParse` 返回值 | `tag` (`IRfidTagData?`) | `error` (`string`) |
|---|---|---|
| `true` | 完整的 C# 数据对象, Tray 协议返回 `TrayTagData` | 空字符串 |
| `false` | `null`, 不返回部分穴位数据 | 首个校验失败的原因, 如 `穴位 2 重复.` |

上例的 Tray 结果包含以下字段. `TryGetValue<T>` 按字段名取值, 区分大小写. 字段不存在或类型不匹配时返回 `false`.

| 字段 | C# 类型 | 样例值 |
|---|---|---|
| `Raw` | `string` | `PCB01261217153000*_3_U:2-0;3-2;1-1` |
| `BoardCode` | `string` | `PCB01` |
| `TimestampText` | `string` | `261217153000` |
| `CavityCount` | `int` | `3`, 从整盘明细计算, 包含空穴 |
| `Cavities` | `IReadOnlyDictionary<int, TrayCavityStatus>` | `1` 为 `Ok`, `2` 为 `Empty`, `3` 为 `Ng` |

`Cavities` 按标签穴位编号索引, 从 1 开始. 样例的第一条明细 `2-0` 表示 2 号穴位为空, `Cavities[1]` 对应最后一条明细 `1-1`.

`Raw` 保留读卡原文. `Encode` 按穴位编号升序组装文本, 编号不补零. 它不会填充字节或访问设备. 调用 `WriteRFIDAction` 时将生成的文本传入 `Data`. 思古功能头要求文本的 ASCII 字节数等于出厂配置的 `RegionLengthBytes`.

### 3.3 GKG 料盘协议 V1 和协议扩展

调用方只需保存 `ProtocolId` 为 `GKG.Tray.V1`. 写回在制盘时使用读卡时的协议 ID. 基础库通过 `GetProtocols()` 提供协议信息, 不依赖参数界面.

```text
GKG0815260506112430*_16_U:1-1;2-1;3-1;4-1;5-1;6-1;7-1;8-1;9-0;10-0;11-0;12-0;13-0;14-0;15-0;16-0
```

`*_` 前的 12 位时间采用 `yyMMddHHmmss`, 时间之前为大板二维码. `*_` 和 `_U:` 之间是含空穴的总数 N. 读取时检查编号 1 到 N 各出现一次. 状态 `0` 为空穴, `1` 为 OK, `2` 为 NG. 写入时根据 `Cavities.Count` 生成数量段, 按编号升序输出全部明细.

旧调用方需将 `Create(protocolId, protocolParams)` 改为 `Create(protocolId)`. 旧 ID `Tray` 不自动映射. 仅当旧报文格式与 V1 一致时, 才能迁移为 `GKG.Tray.V1` 并移除 `ProtocolParams`. 旧版自定义格式需要独立协议实现.

若需扩展, 实现 `IRfidTagCodec`, 在使用工厂前调用 `factory.Register(new RfidProtocolInfo("MyProtocol", "示例协议", "示例说明"), () => new MyCodec())`. 注册仅对该工厂实例生效. 协议 ID 区分大小写, 重复注册或创建未知协议会报错.

### 3.4 直接通过驱动读写寄存器

使用 `IRfidReader.ReadTagMemory` 时得到的是 `byte[]`. 如需解析, 先按标签约定将完整区域的字节解码为文本, 再调用上面的 `TryParse`. 下面的示例仅演示寄存器读写.

```csharp
using GKG.ElectronicControl.RFID;

var options = new SygoleRfidConnectionOptions(
    PortName: "COM3",
    BaudRate: 115200, // 请按读头实际串口配置修改
    DeviceAddress: 1);

using IRfidReader reader = new SygoleRfidReader(options);
reader.Connect();

RfidReaderVersion version = reader.GetVersion(options.DeviceAddress);
string firmwareVersionHex = Convert.ToHexString(version.FirmwareVersion.Span);
string hardwareVersionHex = Convert.ToHexString(version.HardwareVersion.Span);

// 起始地址是寄存器地址，不是字节偏移；示例地址须按具体标签的内存映射确认。
byte[] data = reader.ReadTagMemory(
    deviceId: options.DeviceAddress,
    startRegisterAddress: 0,
    registerCount: 2);

// 写入前请确认地址可写，并按标签/读头协议准备原始字节。
// registerCount 为 1 时，data 必须恰好包含 2 个字节。
reader.WriteTagMemory(
    deviceId: options.DeviceAddress,
    startRegisterAddress: 0,
    registerCount: 1,
    data: new byte[] { 0x12, 0x34 });
```

`using` 结束时会释放连接。若需要在同一实例上重新连接，可调用 `Disconnect()` 后再调用 `Connect()`；直接重复调用 `Connect()` 也会先关闭旧连接再重新连接。

## 4. 数据与调用约定

- `startRegisterAddress` 表示标签内存中的 16 位寄存器地址，不是字节偏移。
- `registerCount` 必须大于 0；读写数据长度为 `registerCount * 2` 字节。
- 读取结果是 SDK 返回的原始字节序列；本驱动不转换字节序、不解析标签字段或文本编码。
- 单次 SDK 请求最多处理 120 个寄存器。读写数量超过该限制时驱动会自动分批。
- 同一 `SygoleRfidReader` 实例上的 SDK 操作会串行执行；多个实例不应同时打开同一个串口。
- 分批写入中途失败时，之前成功的批次不会自动回滚，标签可能已被部分写入。
- `IsConnected` 表示本实例当前持有已打开的 SDK 主站，不会主动检测读头是否仍在线。

## 5. 异常处理

| 异常 | 常见情况 |
|---|---|
| `IOException` | 串口打开失败、连接检测无响应、读写通信失败或 SDK 返回失败状态。 |
| `InvalidOperationException` | 尚未调用 `Connect()`，或当前连接不可用时执行读写。 |
| `ObjectDisposedException` | 调用 `Dispose()` 后继续连接或读写。 |
| `ArgumentOutOfRangeException` | 寄存器数量为 0，或起始地址与数量超出寄存器地址范围。 |
| `ArgumentException` | 写入数据的字节数不等于 `registerCount * 2`。 |

读写通信异常发生后应检查连接状态；必要时重新调用 `Connect()`。写入异常不能据此判断标签内容完全未改变。

## 6. 第三方依赖与构建

- 目标框架：`net9.0`。
- 思古 SDK 文件：`lib/Sygole.HFModbus.dll`。
- 项目通过 `Sygole.HFModbus.dll` 调用思古 SDK，并将该 DLL 纳入 NuGet 包的 `lib/net9.0` 目录。
- 若不通过 NuGet、而是直接部署构建产物，需将 `Sygole.HFModbus.dll` 与 `GKG.ElectronicControl.RFID.dll` 一并部署。
- 项目当前配置的程序集输出目录为 `F:\Griffins7.1\Dlls\GKG`，NuGet 包输出目录为 `F:\GriffinsLocalpackages\Griffins`；其他开发环境请按需调整项目文件中的路径。

在仓库根目录执行：

```powershell
dotnet build .\GKG.ElectronicControl.RFID\GKG.ElectronicControl.RFID.csproj -c Release
```

## 7. 目录

```text
GKG.ElectronicControl.RFID.csproj      项目配置、SDK 引用和打包设置
IRfidReader.cs                         RFID 通用读写接口与版本数据类型
SygoleRfidConnectionOptions.cs         思古读头串口连接参数
SygoleRfidReader.cs                    思古 SDK 的连接与寄存器读写封装
Protocol/                              标签协议接口和工厂
Protocol/Tray/                         料盘数据类型和 GKG.Tray.V1 编解码器
lib/Sygole.HFModbus.dll                思古 HF Modbus SDK
```

## 8. 验证状态

已通过离线验证, 覆盖协议列表、16 穴报文原样写回、2 穴乱序明细、32 穴空盘、状态修改后的编码与重新解析、异常报文和非法写入数据.

项目已完成编译验证。当前尚未完成真实读头和标签的现场通信、读写及异常恢复验证；寄存器地址、波特率、设备地址和可写范围应以实际设备配置及对应型号文档为准。
