# NetworkDriveMapper

一个 WPF 应用程序，用于管理和映射网络驱动器，支持持久化配置、凭证管理和实时状态监控。

## 功能特性

- 🔗 **网络驱动器映射** - 轻松映射网络共享到本地驱动器
- 💾 **配置持久化** - 保存映射配置，支持快速恢复
- 🔐 **凭证管理** - 安全存储用户名和密码
- 📊 **实时监控** - 显示驱动器在线/离线状态
- 🎯 **快速操作** - 从历史配置快速创建映射
- 🗑️ **便捷管理** - 轻松删除和管理现有映射

## 快速开始

### 系统要求

- Windows 7 或更高版本
- .NET 6.0 或 .NET 8.0 运行时
- 管理员权限（执行网络映射操作）

### 安装

1. 从 [Releases](https://github.com/aexs4185-hash/NetworkDriveMapper/releases) 下载最新版本
2. 解压文件
3. 以管理员身份运行 `NetworkDriveMapper.exe`

### 从源代码构建

```bash
# 克隆仓库
git clone https://github.com/aexs4185-hash/NetworkDriveMapper.git
cd NetworkDriveMapper

# 使用 Visual Studio 或 dotnet CLI 构建
dotnet build -c Release

# 运行应用
dotnet run
```

## 项目结构

```
NetworkDriveMapper/
├── Models/                    # 数据模型
│   └── DriveMapping.cs       # 驱动器映射模型
├── Services/                  # 业务逻辑服务
│   ├── ConfigService.cs      # 配置管理服务
│   ├── DriveMappingService.cs # 驱动器映射服务
│   └── DriveScannerService.cs # 驱动器扫描服务
├── MainWindow.xaml(.cs)      # 主窗口
├── AddMappingWindow.xaml(.cs) # 添加映射窗口
├── ConfigManagerWindow.xaml(.cs) # 配置管理窗口
├── PasswordWindow.xaml(.cs)  # 密码输入窗口
├── App.xaml(.cs)             # 应用程序入口
├── NetworkDriveMapper.csproj # 项目文件
└── ico.ico                   # 应用图标
```

## 使用说明

### 添加新映射

1. 点击"添加映射"按钮
2. 选择本地驱动器盘符
3. 输入网络路径（如 `\\server\share`）
4. 输入映射名称（可选）
5. 如需认证，输入用户名和密码
6. 点击"确定"完成映射

### 管理现有映射

- **查看状态** - 主窗口显示所有活跃映射及其状态
- **删除映射** - 选择映射后点击"删除"按钮
- **刷新状态** - 点击"刷新"按钮更新所有映射状态

### 配置管理

- **查看历史** - 打开配置管理器查看所有保存的配置
- **恢复映射** - 从历史配置快速创建新映射
- **删除配置** - 从历史记录中移除不需要的配置

## 技术栈

- **框架** - WPF (.NET 6.0 / .NET 8.0)
- **语言** - C#
- **系统集成** - Windows `net use` 命令

## 许可证

本项目采用 MIT 许可证。详见 [LICENSE](LICENSE) 文件。

## 贡献

欢迎提交 Issue 和 Pull Request！

## 常见问题

**Q: 需要管理员权限吗？**  
A: 是的，执行网络映射操作需要管理员权限。

**Q: 密码是否安全存储？**  
A: 密码仅在映射时使用，不会被保存到配置文件中。

**Q: 支持哪些 Windows 版本？**  
A: Windows 7 及更高版本。

## 联系方式

如有问题或建议，请提交 [Issue](https://github.com/aexs4185-hash/NetworkDriveMapper/issues)。
