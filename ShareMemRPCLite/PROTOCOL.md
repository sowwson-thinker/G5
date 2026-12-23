# ShareMemRPCLite 共享内存协议 V2

本文档是 CameraShow 与所有 ShareMemRPCLite 客户端共同遵守的二进制布局定义。协议版本固定为 `2`，不兼容旧字符串布局。

## 命名和容量

- 连接区：`GVision_Link_CShapeRPC`，容量 64 KiB。
- 每相机命令区：`GVision_Run_CShapeRPC{CameraID}`，容量 256 KiB。
- 每相机图像区：`Local\GVision_Image_CShapeRPC{CameraID}`。
- 事件名称保持现状不变。

客户端连接后的第一条请求必须是 `GetProtocolInfo`，并只接受服务端返回的精确版本 `2`。

## 命令区

前 32 字节均按 Windows 小端序解释：

| 偏移 | 长度 | 字段 |
|---:|---:|---|
| 0 | 4 | Magic，ASCII `GVR2` |
| 4 | 2 | ProtocolVersion，固定 2 |
| 6 | 2 | HeaderSize，固定 32 |
| 8 | 8 | Sequence |
| 16 | 4 | PayloadLength |
| 20 | 4 | MessageType：1 请求，2 响应 |
| 24 | 4 | State：0 空，1 写入中，2 可读 |
| 28 | 4 | Reserved |

头后紧跟 `PayloadLength` 字节的 UTF-8 JSON。请求与响应使用 `RpcRequestEnvelope` 和 `RpcResponseEnvelope`。`transportSucceeded` 只表示协议、反序列化和分发成功，算法 NG 必须放在业务 Payload 内。

业务请求一旦触发不得自动重发。发生超时后，该相机通道等待并丢弃同 RequestId 的迟到响应；恢复前拒绝同相机的新请求。

## 图像区

图像区由 64 字节全局头和两个槽组成。每个槽由 128 字节槽头和固定容量像素区组成。

全局头：Magic `GVI2`、版本 2、全局头长 64、槽头长 128、槽数 2、单槽容量、活动槽、已发布 Sequence。

槽头：Sequence、32 字节 ImageId、32 字节 RequestId、Unix 微秒时间戳、CameraID、Width、Height、Stride、PixelFormat、PayloadLength、Flags、ConsumedSequence 和 12 字节保留区。

- PixelFormat：1 为 Mono8，2 为 Bgr24。
- Stride 必须为正数且紧密排列；Mono8 等于 Width，Bgr24 等于 Width×3。
- Mono8 不允许隐式转换为三通道。
- 实时帧采用最新帧语义，允许丢帧。
- 结果帧在被确认消费前不得被实时帧覆盖；客户端退出 5 秒后服务端可回收。
- 预览读取不写 `ConsumedSequence`。只有 `ReadImageById` 成功复制对应帧后才确认消费；业务适配器必须在返回前复制所有结果帧，NG 和不要求字节的请求也不例外。
- 服务端在覆盖槽之前将槽 Sequence 置为 `-1`，全部数据写完后再提交正序列。读端必须校验复制前后的槽序列和 ImageId；重读仍不一致时拒绝返回，不交付混合帧。
- 同一服务端进程的连接检查复用现有句柄和映射，不周期性销毁正在使用的通道。发现 `GVision.exe` 进程实例变化后重新握手、取消旧实例迟到响应等待，但不重放任何业务命令。业务会话仍由调用方显式重新 Open。

## 无硬件回归

`dotnet run --project Tests/TransportRegression.csproj -c Debug` 使用独立匿名映射验证 Mono8/Bgr24、奇数宽度、元数据与字节一致性、预览不确认消费和写入槽拒读；不会连接或操作生产相机。
