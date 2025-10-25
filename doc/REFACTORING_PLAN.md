# 项目重构计划

## 📊 参考项目分析

参考项目 `jellyfin-plugin-metashark` 的优点：

### 1. 项目结构
```
Jellyfin.Plugin.MetaShark/
├── Api/                    # API 相关
├── Configuration/          # 配置管理
├── Controllers/            # 控制器
├── Core/                   # 核心业务逻辑
├── Model/                  # 数据模型
├── Providers/              # 提供者
├── ScheduledTasks/         # 定时任务
├── Plugin.cs               # 插件主类
├── ServiceRegistrator.cs   # 服务注册
└── ILRepack.targets        # 程序集合并配置
```

### 2. 关键特性
- ✅ 使用 `ServiceRegistrator` 进行依赖注入
- ✅ 使用 `IServerApplicationHost` 获取服务
- ✅ 使用 `IHasWebPages` 接口提供 Web 页面
- ✅ 使用 `ILRepack` 合并依赖程序集
- ✅ 使用 `net8.0` 框架（更新）
- ✅ 包含单元测试项目
- ✅ 使用 Solution 文件组织项目

### 3. 代码质量
- ✅ 使用 `#nullable enable` 启用可空引用类型
- ✅ 使用 `file` 作用域类型（C# 11）
- ✅ 使用 `namespace` 文件作用域声明
- ✅ 完整的 XML 文档注释

---

## 🔄 重构计划

### 第1阶段：项目结构优化

#### 1.1 创建 Solution 文件
```bash
# 创建 .sln 文件
dotnet new sln -n Jellyfin.Plugin.ChildrenMode
```

#### 1.2 重组项目目录
```
Jellyfin.Plugin.ChildrenMode/
├── Jellyfin.Plugin.ChildrenMode/          # 主项目
│   ├── Api/                               # API 相关
│   ├── Configuration/                     # 配置管理
│   ├── Controllers/                       # 控制器
│   ├── Core/                              # 核心业务逻辑
│   ├── Model/                             # 数据模型
│   ├── Services/                          # 服务
│   ├── Plugin.cs                          # 插件主类
│   ├── ServiceRegistrator.cs              # 服务注册
│   └── Jellyfin.Plugin.ChildrenMode.csproj
├── Jellyfin.Plugin.ChildrenMode.Test/     # 单元测试项目
│   └── Jellyfin.Plugin.ChildrenMode.Test.csproj
└── Jellyfin.Plugin.ChildrenMode.sln
```

### 第2阶段：代码现代化

#### 2.1 升级 .NET 版本
- 从 `net6.0` 升级到 `net8.0`
- 更新依赖包版本

#### 2.2 启用现代 C# 特性
- 启用 `#nullable enable`
- 使用 `file` 作用域类型
- 使用 `namespace` 文件作用域声明
- 使用 `record` 类型（如适用）

#### 2.3 改进代码质量
- 添加完整的 XML 文档注释
- 使用 `IServerApplicationHost` 替代直接依赖
- 实现 `IHasWebPages` 接口
- 添加错误处理和日志记录

### 第3阶段：依赖注入改进

#### 3.1 创建 ServiceRegistrator
```csharp
public static class ServiceRegistrator
{
    public static void RegisterServices(IServiceCollection services)
    {
        services.AddScoped<PlaybackMonitor>();
        services.AddScoped<TimerManager>();
        services.AddScoped<UnlockValidator>();
        // ... 其他服务
    }
}
```

#### 3.2 在 Plugin.cs 中使用
```csharp
public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages
{
    private readonly IServerApplicationHost _appHost;
    
    public Plugin(
        IServerApplicationHost appHost,
        IApplicationPaths applicationPaths,
        IXmlSerializer xmlSerializer)
        : base(applicationPaths, xmlSerializer)
    {
        _appHost = appHost;
    }
}
```

### 第4阶段：添加单元测试

#### 4.1 创建测试项目
```bash
dotnet new xunit -n Jellyfin.Plugin.ChildrenMode.Test
```

#### 4.2 编写测试用例
- 配置管理测试
- 解锁验证测试
- 定时器测试
- API 端点测试

### 第5阶段：构建和发布优化

#### 5.1 添加 ILRepack 配置
- 合并依赖程序集
- 减少插件大小

#### 5.2 优化构建脚本
- 自动化构建流程
- 自动化发布流程

---

## 📋 重构检查清单

### 项目结构
- [ ] 创建 Solution 文件
- [ ] 重组项目目录
- [ ] 创建 Api 目录
- [ ] 创建 Core 目录
- [ ] 创建 Model 目录
- [ ] 创建 Services 目录

### 代码现代化
- [ ] 升级到 .NET 8.0
- [ ] 启用 `#nullable enable`
- [ ] 使用 `file` 作用域类型
- [ ] 使用 `namespace` 文件作用域声明
- [ ] 添加 XML 文档注释

### 依赖注入
- [ ] 创建 ServiceRegistrator.cs
- [ ] 实现 IHasWebPages 接口
- [ ] 使用 IServerApplicationHost
- [ ] 注册所有服务

### 测试
- [ ] 创建测试项目
- [ ] 编写单元测试
- [ ] 编写集成测试
- [ ] 达到 80% 代码覆盖率

### 构建和发布
- [ ] 添加 ILRepack 配置
- [ ] 优化构建脚本
- [ ] 创建发布脚本
- [ ] 测试发布流程

---

## 🎯 重构优先级

### 高优先级（必须做）
1. 创建 Solution 文件
2. 重组项目目录
3. 升级到 .NET 8.0
4. 创建 ServiceRegistrator
5. 实现 IHasWebPages 接口

### 中优先级（应该做）
1. 启用 `#nullable enable`
2. 添加 XML 文档注释
3. 创建测试项目
4. 添加 ILRepack 配置

### 低优先级（可以做）
1. 使用 `file` 作用域类型
2. 使用 `namespace` 文件作用域声明
3. 使用 `record` 类型
4. 性能优化

---

## 📈 预期收益

### 代码质量
- ✅ 更好的代码组织
- ✅ 更清晰的依赖关系
- ✅ 更容易的单元测试
- ✅ 更好的可维护性

### 开发效率
- ✅ 更快的开发速度
- ✅ 更容易的调试
- ✅ 更容易的扩展
- ✅ 更容易的协作

### 用户体验
- ✅ 更稳定的插件
- ✅ 更好的性能
- ✅ 更少的 Bug
- ✅ 更快的更新

---

## 🚀 实施步骤

### 步骤1：备份当前项目
```bash
git checkout -b refactor/structure-optimization
```

### 步骤2：创建新的项目结构
```bash
# 创建 Solution 文件
dotnet new sln -n Jellyfin.Plugin.ChildrenMode

# 创建新的项目文件
dotnet new classlib -n Jellyfin.Plugin.ChildrenMode -f net8.0

# 添加到 Solution
dotnet sln add Jellyfin.Plugin.ChildrenMode/Jellyfin.Plugin.ChildrenMode.csproj
```

### 步骤3：迁移代码
- 复制现有代码到新项目
- 重新组织目录结构
- 更新命名空间

### 步骤4：更新依赖
- 升级 NuGet 包
- 更新 .NET 版本
- 测试编译

### 步骤5：添加新功能
- 创建 ServiceRegistrator
- 实现 IHasWebPages
- 添加测试项目

### 步骤6：测试和验证
- 编译测试
- 功能测试
- 性能测试

### 步骤7：提交和发布
- 提交代码
- 创建 Release
- 发布新版本

---

## 📚 参考资源

- [Jellyfin 插件开发文档](https://jellyfin.org/docs/general/server/plugins/)
- [MetaShark 项目](https://github.com/cxfksword/jellyfin-plugin-metashark)
- [.NET 8.0 文档](https://docs.microsoft.com/dotnet/)
- [C# 11 新特性](https://docs.microsoft.com/dotnet/csharp/whats-new/csharp-11)

---

**最后更新**：2024-01-01

**状态**：📋 计划阶段
