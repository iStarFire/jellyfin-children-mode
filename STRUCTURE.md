# 📁 项目结构说明

## 项目目录树

```
jellyfin-children-mode/
│
├── 📂 Jellyfin.Plugin.ChildrenMode/              # 主项目目录
│   ├── 📂 Configuration/                         # 配置管理
│   │   ├── ConfigurationPage.html                # 配置Web界面
│   │   └── PluginConfiguration.cs                # 配置数据模型
│   │
│   ├── 📂 Services/                              # 业务逻辑服务
│   │   ├── PlaybackMonitor.cs                    # 播放监控服务
│   │   ├── TimerManager.cs                       # 定时器管理
│   │   └── UnlockValidator.cs                    # 解锁验证逻辑
│   │
│   ├── 📂 Web/                                   # Web 资源
│   │   └── unlock.html                           # 解锁验证界面
│   │
│   ├── 📂 Api/                                   # API 接口（预留）
│   ├── 📂 Controllers/                           # 控制器（预留）
│   ├── 📂 Model/                                 # 数据模型（预留）
│   ├── 📂 obj/                                   # 编译临时文件（Git忽略）
│   ├── 📂 bin/                                   # 编译输出文件（Git忽略）
│   │
│   ├── Plugin.cs                                 # 插件主类
│   ├── ServiceRegistrator.cs                     # 依赖注入配置
│   └── Jellyfin.Plugin.ChildrenMode.csproj      # 项目配置文件
│
├── 📂 Jellyfin.Plugin.ChildrenMode.Test/         # 测试项目
│   ├── 📂 Services/                              # 服务测试
│   │   └── UnlockValidatorTests.cs               # 解锁验证测试
│   │
│   ├── 📂 obj/                                   # 编译临时文件（Git忽略）
│   └── Jellyfin.Plugin.ChildrenMode.Test.csproj # 测试项目配置
│
├── 📂 doc/                                       # 📚 文档目录
│   ├── README.md                                 # 文档中心首页
│   ├── START_HERE.md                             # 入门指南
│   ├── QUICKSTART.md                             # 快速开始
│   ├── INSTALLATION.md                           # 安装指南
│   ├── DEVELOPMENT.md                            # 开发指南
│   ├── ARCHITECTURE.md                           # 架构设计
│   ├── LOCAL_TESTING.md                          # 本地测试
│   ├── PROJECT_STATUS.md                         # 项目状态
│   ├── PROJECT_SUMMARY.md                        # 项目总结
│   ├── COMPLETION_REPORT.md                      # 完成报告
│   ├── BUILD_SUCCESS.md                          # 编译成功
│   ├── CLEANUP_SUMMARY.md                        # 清理总结
│   ├── TESTING_SUMMARY.md                        # 测试总结
│   ├── TESTING_QUICK_REFERENCE.md                # 测试参考
│   ├── REFACTORING_COMPLETE.md                   # 重构完成
│   ├── REFACTORING_PLAN.md                       # 重构计划
│   ├── REFACTORING_PROGRESS.md                   # 重构进度
│   ├── INDEX.md                                  # 文件索引
│   └── 00_READ_ME_FIRST.txt                      # 首先阅读
│
├── README.md                                     # 项目主入口
├── STRUCTURE.md                                  # 本文件
├── Jellyfin.Plugin.ChildrenMode.sln              # Visual Studio Solution
├── .gitignore                                    # Git 配置
├── postman-collection.json                       # Postman API 测试集合
└── test-plugin.sh                                # 自动化测试脚本
```

## 📊 目录说明

### 根目录 (Root)

| 文件/目录 | 说明 |
|----------|------|
| `README.md` | 项目主入口，包含快速开始和功能介绍 |
| `STRUCTURE.md` | 项目结构说明（本文件） |
| `Jellyfin.Plugin.ChildrenMode.sln` | Visual Studio Solution 文件 |
| `.gitignore` | Git 配置，忽略编译文件等 |
| `postman-collection.json` | Postman API 测试集合 |
| `test-plugin.sh` | 自动化测试脚本 |

### Jellyfin.Plugin.ChildrenMode/ (主项目)

| 目录 | 说明 |
|------|------|
| `Configuration/` | 配置管理模块 |
| `Services/` | 业务逻辑服务 |
| `Web/` | Web 资源（HTML、CSS、JS） |
| `Api/` | API 接口（预留） |
| `Controllers/` | 控制器（预留） |
| `Model/` | 数据模型（预留） |
| `bin/` | 编译输出（Git忽略） |
| `obj/` | 编译临时文件（Git忽略） |

### Jellyfin.Plugin.ChildrenMode.Test/ (测试项目)

| 目录 | 说明 |
|------|------|
| `Services/` | 服务单元测试 |
| `obj/` | 编译临时文件（Git忽略） |

### doc/ (文档目录)

| 文件 | 说明 |
|------|------|
| `README.md` | 文档中心首页 |
| `START_HERE.md` | 项目入门指南 |
| `QUICKSTART.md` | 5分钟快速开始 |
| `INSTALLATION.md` | 详细安装指南 |
| `DEVELOPMENT.md` | 开发指南 |
| `ARCHITECTURE.md` | 系统架构设计 |
| `LOCAL_TESTING.md` | 本地测试指南 |
| `PROJECT_STATUS.md` | 项目当前状态 |
| `PROJECT_SUMMARY.md` | 项目总结 |
| `COMPLETION_REPORT.md` | 完成报告 |
| `BUILD_SUCCESS.md` | 编译成功报告 |
| `CLEANUP_SUMMARY.md` | 清理总结 |
| `TESTING_SUMMARY.md` | 测试总结 |
| `TESTING_QUICK_REFERENCE.md` | 测试快速参考 |
| `REFACTORING_COMPLETE.md` | 重构完成报告 |
| `REFACTORING_PLAN.md` | 重构计划 |
| `REFACTORING_PROGRESS.md` | 重构进度 |
| `INDEX.md` | 文件索引 |
| `00_READ_ME_FIRST.txt` | 首先阅读 |

## 🎯 核心代码文件

### 插件主类
- **Plugin.cs** - 插件入口点，实现 IPlugin 接口

### 配置管理
- **Configuration/PluginConfiguration.cs** - 配置数据模型
- **Configuration/ConfigurationPage.html** - 配置管理Web界面

### 业务逻辑
- **Services/PlaybackMonitor.cs** - 监听和记录用户播放状态
- **Services/TimerManager.cs** - 管理用户观看时间计时器
- **Services/UnlockValidator.cs** - 生成和验证数学题目

### Web 界面
- **Web/unlock.html** - 解锁验证界面

### 依赖注入
- **ServiceRegistrator.cs** - 配置依赖注入容器

## 📦 编译输出

编译后的文件位置：

```
Jellyfin.Plugin.ChildrenMode/bin/Release/net8.0/
├── Jellyfin.Plugin.ChildrenMode.dll              # 主插件文件 (52 KB)
├── Jellyfin.Plugin.ChildrenMode.xml             # 文档注释
└── 其他依赖文件
```

## 🔄 文件关系图

```
Plugin.cs (插件主类)
    ↓
ServiceRegistrator.cs (依赖注入)
    ↓
Services/ (业务逻辑)
    ├── PlaybackMonitor.cs
    ├── TimerManager.cs
    └── UnlockValidator.cs
    ↓
Configuration/ (配置管理)
    ├── PluginConfiguration.cs
    └── ConfigurationPage.html
    ↓
Web/ (Web 资源)
    └── unlock.html
```

## 📝 文档导航

### 快速开始
1. 打开 `README.md` - 项目概述
2. 打开 `doc/START_HERE.md` - 入门指南
3. 打开 `doc/QUICKSTART.md` - 快速开始

### 安装部署
1. 打开 `doc/INSTALLATION.md` - 安装指南
2. 打开 `doc/LOCAL_TESTING.md` - 本地测试

### 开发维护
1. 打开 `doc/DEVELOPMENT.md` - 开发指南
2. 打开 `doc/ARCHITECTURE.md` - 架构设计
3. 打开 `doc/REFACTORING_COMPLETE.md` - 重构报告

## 🚀 常用命令

### 编译
```bash
dotnet build Jellyfin.Plugin.ChildrenMode.sln -c Release
```

### 测试
```bash
dotnet test Jellyfin.Plugin.ChildrenMode.sln
```

### 清理
```bash
dotnet clean Jellyfin.Plugin.ChildrenMode.sln
```

### 发布
```bash
dotnet publish Jellyfin.Plugin.ChildrenMode -c Release -o ./publish
```

## 📊 项目统计

| 项目 | 数量 |
|------|------|
| 核心代码文件 | 6 个 |
| 测试文件 | 1 个 |
| 配置文件 | 2 个 |
| Web 资源 | 2 个 |
| 文档文件 | 19 个 |
| 总文件数 | 30+ 个 |

## ✅ 项目特点

- ✅ **结构清晰** - 分层架构，易于维护
- ✅ **文档完善** - 19 份详细文档
- ✅ **代码现代** - .NET 8.0，C# 最新语法
- ✅ **可测试** - 包含单元测试框架
- ✅ **可扩展** - 预留 API、Controllers、Model 目录
- ✅ **生产就绪** - 可直接部署使用

---

**最后更新**：2024-01-01  
**项目版本**：1.0.0
