# 压力传感对象（PressureSensor）

基础库 `GKG.ElectronicControl` 中新增的压力传感对象，参照既有的测高（`MeasureHeight`）、扫码（`Scanner`）对象实现，
供模组以统一接口读取压力传感器数值。

## 类型与接口

| 类型 | 说明 |
|---|---|
| `PressureSensorType` | 压力传感器类型枚举（当前 `SerialPort`） |
| `IPressureSensor` | 接口：`double CurrentPressure`、`void Init(byte[] initParams)`、`double ReadPressure()` |
| `PressureSensorBase` | 抽象基类（持有 `ICommLinkExecutor communicator`） |
| `PressureSensorFactory.CreatePressureSensor(type)` | 工厂，按类型创建实例 |
| `PressureSensorSerialPort` | 串口型实现（参照 `MeasureHeightSSZNSD33` 的串口读写） |
| `PressureSensorErrCodeConsts` | 错误码（未初始化/写失败/读失败） |

## 串口型初始化参数 `PressureSensorSerialPortInitParams`

| 字段 | 默认 | 说明 |
|---|---|---|
| `SerialConfig` | byte[0] | 串口配置（`SerialConfig` JSON 字节） |
| `ReadCommandHex` | `010400000002` | 读取压力命令（十六进制字符串） |
| `ValueStartIndex` | 3 | 返回帧中压力值的起始字节下标 |
| `ValueLength` | 2 | 压力值占用字节数（大端） |
| `Scale` | 0.01 | 换算系数：压力值 = 原始值 × Scale |
| `Unit` | `kPa` | 压力单位（仅标注） |

## 使用方式（模组侧）

```csharp
IPressureSensor sensor = PressureSensorFactory.CreatePressureSensor(factoryCfg.SensorType);
sensor.Init(factoryCfg.PressureSensorInitParams);
double p = sensor.ReadPressure();   // 或 sensor.CurrentPressure
```

- 错误处理：未初始化/写失败/读失败抛 `GKGException`（`PressureSensorErrCodeConsts`）。
- 部署：`GKG.ElectronicControl.dll` 输出到 `F:\Griffins7.1\Dlls\GKG\`。
