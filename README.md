# Jellyfin 儿童模式插件

为 Jellyfin 媒体服务器提供儿童观看时间管理功能。

## 🎯 功能特性

- ✅ **观看时间限制** - 为用户设置灵活的观看时间限制（5-480分钟）
- ✅ **自动暂停** - 超时自动停止播放
- ✅ **数学验证解锁** - 100以内加减法运算验证
- ✅ **灵活重设** - 解锁后可重新设置观看时间

## 🚀 快速开始

### 1. 编译项目
```bash
cd /Users/ivan/workspace/git/jellyfin-children-mode
dotnet build Jellyfin.Plugin.ChildrenMode.sln -c Release
```

### 2. 安装插件
```bash
mkdir -p ~/.local/share/jellyfin/plugins/ChildrenMode
cp Jellyfin.Plugin.ChildrenMode/bin/Release/net8.0/Jellyfin.Plugin.ChildrenMode.dll \
   ~/.local/share/jellyfin/plugins/ChildrenMode/
brew services restart jellyfin
```

### 3. 验证安装
访问 `http://localhost:8096` → 设置 → 插件，查看 **Children Mode** 是否出现

## 📚 文档

所有文档都在 `doc/` 目录中：

| 文档 | 说明 |
|------|------|
| [START_HERE.md](doc/START_HERE.md) | 📍 从这里开始 |
| [QUICKSTART.md](doc/QUICKSTART.md) | ⚡ 5分钟快速开始 |
| [INSTALLATION.md](doc/INSTALLATION.md) | 🔧 安装指南 |
| [DEVELOPMENT.md](doc/DEVELOPMENT.md) | 👨‍💻 开发指南 |
| [ARCHITECTURE.md](doc/ARCHITECTURE.md) | 🏗️ 架构设计 |
| [LOCAL_TESTING.md](doc/LOCAL_TESTING.md) | 🧪 本地测试 |
| [RELEASE_GUIDE.md](doc/RELEASE_GUIDE.md) | 📦 发布指南 |

### 🤖 Agent 总结文档

快速参考文档（由 AI Agent 生成）：

| 文档 | 说明 |
|------|------|
| [doc/agent/QUICK_RELEASE.md](doc/agent/QUICK_RELEASE.md) | ⚡ 快速发布参考 |
| [doc/agent/SCRIPTS_SUMMARY.md](doc/agent/SCRIPTS_SUMMARY.md) | 📦 脚本总结 |
| [doc/agent/STRUCTURE.md](doc/agent/STRUCTURE.md) | 📁 项目结构说明 |

## 📁 项目结构

```
jellyfin-children-mode/
├── Jellyfin.Plugin.ChildrenMode/              # 主项目
│   ├── Configuration/                         # 配置管理
│   ├── Services/                              # 业务逻辑
│   ├── Web/                                   # Web 资源
│   ├── Plugin.cs                              # 插件主类
│   └── Jellyfin.Plugin.ChildrenMode.csproj
├── Jellyfin.Plugin.ChildrenMode.Test/         # 测试项目
├── Jellyfin.Plugin.ChildrenMode.sln           # Solution 文件
├── doc/                                       # 📚 文档目录
├── .gitignore
├── postman-collection.json                    # API 测试集合
└── test-plugin.sh                             # 测试脚本
```

## 🛠️ 技术栈

- **框架** - Jellyfin Plugin SDK (.NET 8.0)
- **语言** - C#
- **测试** - xUnit
- **前端** - HTML/CSS/JavaScript

## 📋 系统要求

- Jellyfin 10.8.0 或更高版本
- .NET 8.0 SDK（用于开发）
- macOS/Linux/Windows

## 🔧 开发

### 编译
```bash
dotnet build Jellyfin.Plugin.ChildrenMode.sln -c Release
```

### 运行测试
```bash
dotnet test Jellyfin.Plugin.ChildrenMode.sln
```

### 查看日志
```bash
tail -f ~/.local/share/jellyfin/logs/log_*.txt
```

## 📞 需要帮助？

查看 `doc/` 目录中的详细文档：
- 快速问题 → [QUICKSTART.md](doc/QUICKSTART.md)
- 安装问题 → [INSTALLATION.md](doc/INSTALLATION.md)
- 开发问题 → [DEVELOPMENT.md](doc/DEVELOPMENT.md)
- 测试问题 → [LOCAL_TESTING.md](doc/LOCAL_TESTING.md)

## 📄 许可证

MIT License

## 🤝 贡献

欢迎提交 Issue 和 Pull Request！

---

**项目版本**：1.0.0  
**.NET 版本**：8.0  
**编译状态**：✅ 成功
