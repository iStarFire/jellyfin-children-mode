# Jellyfin 儿童模式插件 - 文件索引

## 📋 项目文件总览

### 📚 文档文件

| 文件 | 说明 | 优先级 |
|------|------|--------|
| [README.md](README.md) | 项目概述和功能介绍 | ⭐⭐⭐ |
| [QUICKSTART.md](QUICKSTART.md) | 5分钟快速开始指南 | ⭐⭐⭐ |
| [INSTALLATION.md](INSTALLATION.md) | 详细的安装和部署指南 | ⭐⭐⭐ |
| [DEVELOPMENT.md](DEVELOPMENT.md) | 开发指南和扩展说明 | ⭐⭐ |
| [ARCHITECTURE.md](ARCHITECTURE.md) | 系统架构和设计文档 | ⭐⭐ |
| [PROJECT_SUMMARY.md](PROJECT_SUMMARY.md) | 项目完成情况总结 | ⭐ |
| [INDEX.md](INDEX.md) | 本文件 - 文件索引 | ⭐ |

### 🔧 核心代码文件

#### 插件主类
| 文件 | 行数 | 说明 |
|------|------|------|
| [ChildrenModePlugin.cs](ChildrenModePlugin.cs) | 45 | 插件入口点，实现IPlugin接口 |

#### 配置模块
| 文件 | 行数 | 说明 |
|------|------|------|
| [Configuration/PluginConfiguration.cs](Configuration/PluginConfiguration.cs) | 110 | 配置数据模型和用户状态 |
| [Configuration/ConfigurationPage.html](Configuration/ConfigurationPage.html) | 611 | 配置管理Web界面 |

#### 服务模块
| 文件 | 行数 | 说明 |
|------|------|------|
| [Services/PlaybackMonitor.cs](Services/PlaybackMonitor.cs) | 197 | 播放事件监听和状态跟踪 |
| [Services/TimerManager.cs](Services/TimerManager.cs) | 170 | 观看时间计时和限制检查 |
| [Services/UnlockValidator.cs](Services/UnlockValidator.cs) | 153 | 数学题目生成和答案验证 |

#### API控制器
| 文件 | 行数 | 说明 |
|------|------|------|
| [Controllers/ChildrenModeController.cs](Controllers/ChildrenModeController.cs) | 192 | 配置管理和播放状态API |
| [Controllers/UnlockController.cs](Controllers/UnlockController.cs) | 173 | 解锁验证API |

#### Web界面
| 文件 | 行数 | 说明 |
|------|------|------|
| [Web/unlock.html](Web/unlock.html) | 576 | 解锁验证Web界面 |

### ⚙️ 项目配置文件

| 文件 | 说明 |
|------|------|
| [jellyfin-children-mode.csproj](jellyfin-children-mode.csproj) | .NET项目配置文件 |
| [plugin.json](plugin.json) | 插件元数据配置 |
| [.gitignore](.gitignore) | Git忽略文件配置 |

## 📊 代码统计

### 按类型统计

| 类型 | 文件数 | 总行数 |
|------|--------|--------|
| C# 代码 | 8 | 1,040 |
| HTML/CSS/JS | 2 | 1,187 |
| 文档 | 7 | 2,500+ |
| 配置文件 | 3 | 110 |
| **总计** | **20** | **4,837+** |

### 按模块统计

| 模块 | 文件数 | 行数 | 说明 |
|------|--------|------|------|
| 插件核心 | 1 | 45 | 插件主类 |
| 配置管理 | 2 | 721 | 配置模型+Web界面 |
| 服务层 | 3 | 520 | 监控、计时、验证 |
| API层 | 2 | 365 | 两个控制器 |
| Web界面 | 1 | 576 | 解锁验证界面 |
| 文档 | 7 | 2,500+ | 各类文档 |
| 配置 | 3 | 110 | 项目配置 |

## 🗂️ 目录结构

```
jellyfin-children-mode/
│
├── 📄 文档文件
│   ├── README.md                    # 项目概述
│   ├── QUICKSTART.md                # 快速开始
│   ├── INSTALLATION.md              # 安装指南
│   ├── DEVELOPMENT.md               # 开发指南
│   ├── ARCHITECTURE.md              # 架构设计
│   ├── PROJECT_SUMMARY.md           # 项目总结
│   └── INDEX.md                     # 本文件
│
├── 🔧 核心代码
│   ├── ChildrenModePlugin.cs        # 插件主类
│   │
│   ├── Configuration/
│   │   ├── PluginConfiguration.cs   # 配置模型
│   │   └── ConfigurationPage.html   # 配置界面
│   │
│   ├── Services/
│   │   ├── PlaybackMonitor.cs       # 播放监控
│   │   ├── TimerManager.cs          # 定时管理
│   │   └── UnlockValidator.cs       # 验证逻辑
│   │
│   ├── Controllers/
│   │   ├── ChildrenModeController.cs # 配置API
│   │   └── UnlockController.cs       # 解锁API
│   │
│   └── Web/
│       └── unlock.html              # 解锁界面
│
├── ⚙️ 配置文件
│   ├── jellyfin-children-mode.csproj
│   ├── plugin.json
│   └── .gitignore
│
└── 📦 生成文件（构建后）
    └── bin/
        └── Release/
            └── net6.0/
                ├── Jellyfin.Plugin.ChildrenMode.dll
                └── ...
```

## 🚀 快速导航

### 我想...

#### 📖 了解项目
- 👉 从 [README.md](README.md) 开始
- 然后查看 [PROJECT_SUMMARY.md](PROJECT_SUMMARY.md)

#### ⚡ 快速开始
- 👉 按照 [QUICKSTART.md](QUICKSTART.md) 的步骤操作

#### 📦 安装部署
- 👉 参考 [INSTALLATION.md](INSTALLATION.md)

#### 👨‍💻 进行开发
- 👉 查看 [DEVELOPMENT.md](DEVELOPMENT.md)
- 然后参考 [ARCHITECTURE.md](ARCHITECTURE.md)

#### 🏗️ 理解架构
- 👉 阅读 [ARCHITECTURE.md](ARCHITECTURE.md)

#### 🔍 查找特定功能
- 👉 使用本索引文件查找相关文件

## 📝 文件阅读顺序建议

### 对于用户
1. [README.md](README.md) - 了解功能
2. [QUICKSTART.md](QUICKSTART.md) - 快速上手
3. [INSTALLATION.md](INSTALLATION.md) - 详细安装

### 对于开发者
1. [README.md](README.md) - 项目概述
2. [ARCHITECTURE.md](ARCHITECTURE.md) - 系统设计
3. [DEVELOPMENT.md](DEVELOPMENT.md) - 开发指南
4. 源代码文件 - 具体实现

### 对于维护者
1. [PROJECT_SUMMARY.md](PROJECT_SUMMARY.md) - 项目状态
2. [DEVELOPMENT.md](DEVELOPMENT.md) - 开发规范
3. [ARCHITECTURE.md](ARCHITECTURE.md) - 系统设计
4. 源代码文件 - 具体实现

## 🔑 关键概念

### 核心模块

| 模块 | 文件 | 职责 |
|------|------|------|
| **插件主类** | ChildrenModePlugin.cs | 管理插件生命周期 |
| **播放监控** | PlaybackMonitor.cs | 监听播放事件 |
| **定时管理** | TimerManager.cs | 管理观看时间 |
| **验证逻辑** | UnlockValidator.cs | 生成和验证题目 |
| **配置API** | ChildrenModeController.cs | 提供配置接口 |
| **解锁API** | UnlockController.cs | 提供解锁接口 |

### 关键类

| 类 | 文件 | 说明 |
|----|------|------|
| `PluginConfiguration` | Configuration/PluginConfiguration.cs | 插件配置 |
| `UserTimeConfig` | Configuration/PluginConfiguration.cs | 用户配置 |
| `UserPlaybackState` | Configuration/PluginConfiguration.cs | 播放状态 |
| `PlaybackMonitor` | Services/PlaybackMonitor.cs | 播放监控 |
| `TimerManager` | Services/TimerManager.cs | 定时管理 |
| `UnlockValidator` | Services/UnlockValidator.cs | 验证逻辑 |
| `MathQuestion` | Services/UnlockValidator.cs | 数学题目 |

### 关键API端点

| 方法 | 端点 | 说明 |
|------|------|------|
| GET | `/api/childrenmode/users` | 获取所有配置 |
| POST | `/api/childrenmode/users` | 创建/更新配置 |
| GET | `/api/childrenmode/playback/{userId}` | 获取播放状态 |
| POST | `/api/childrenmode/unlock/generate-question` | 生成题目 |
| POST | `/api/childrenmode/unlock/verify` | 验证答案 |

## 🎯 功能映射

### 功能 → 文件映射

| 功能 | 相关文件 |
|------|---------|
| 用户配置管理 | PluginConfiguration.cs, ChildrenModeController.cs, ConfigurationPage.html |
| 播放监控 | PlaybackMonitor.cs, TimerManager.cs |
| 自动暂停 | TimerManager.cs, PlaybackMonitor.cs |
| 数学验证 | UnlockValidator.cs, UnlockController.cs |
| 解锁界面 | unlock.html, UnlockController.cs |
| 配置界面 | ConfigurationPage.html, ChildrenModeController.cs |

## 📚 相关资源

### 官方文档
- [Jellyfin官网](https://jellyfin.org/)
- [Jellyfin插件开发](https://jellyfin.org/docs/general/server/plugins/)
- [.NET文档](https://docs.microsoft.com/dotnet/)

### 开发工具
- Visual Studio / VS Code
- .NET SDK 6.0+
- Git

### 依赖库
- Jellyfin.Controller
- Jellyfin.Model
- MediaBrowser.Common

## 🐛 故障排除

### 常见问题

| 问题 | 相关文件 |
|------|---------|
| 插件无法加载 | INSTALLATION.md, DEVELOPMENT.md |
| 配置页面无法打开 | ConfigurationPage.html, ChildrenModeController.cs |
| 时间限制不生效 | TimerManager.cs, PlaybackMonitor.cs |
| 解锁界面无法显示 | unlock.html, UnlockController.cs |

### 调试资源
- 查看 [DEVELOPMENT.md](DEVELOPMENT.md) 的调试部分
- 查看 [INSTALLATION.md](INSTALLATION.md) 的故障排除部分
- 查看 [QUICKSTART.md](QUICKSTART.md) 的故障排除部分

## 📞 获取帮助

1. **查看文档**：从相关的.md文件开始
2. **查看代码**：查看源代码中的注释
3. **提交Issue**：在GitHub上提交问题
4. **查看日志**：检查Jellyfin日志文件

## 📈 项目统计

- **总文件数**：20+
- **总代码行数**：4,837+
- **文档页数**：7
- **API端点数**：8+
- **核心类数**：10+
- **完成度**：100% ✅

## 🎉 项目状态

- ✅ 所有核心功能已实现
- ✅ 完整的文档已编写
- ✅ 代码已注释
- ✅ 项目已打包
- ✅ 可以直接使用

## 📅 版本信息

- **当前版本**：1.0.0
- **发布日期**：2024-01-01
- **最后更新**：2024-01-01
- **状态**：稳定版

---

**提示**：使用此索引快速找到所需的文件和信息。

**最后更新**：2024-01-01
