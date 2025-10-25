# 开发指南

## 项目结构

```
jellyfin-children-mode/
├── ChildrenModePlugin.cs              # 插件主类，实现IPlugin接口
├── Configuration/
│   ├── PluginConfiguration.cs         # 配置数据模型
│   └── ConfigurationPage.html         # 配置管理页面
├── Services/
│   ├── PlaybackMonitor.cs             # 播放监控服务
│   ├── TimerManager.cs                # 定时器管理
│   └── UnlockValidator.cs             # 解锁验证逻辑
├── Controllers/
│   ├── ChildrenModeController.cs      # API控制器
│   └── UnlockController.cs            # 解锁接口
├── Web/
│   └── unlock.html                    # 解锁验证界面
├── jellyfin-children-mode.csproj      # 项目文件
├── plugin.json                        # 插件配置
└── README.md                          # 项目文档
```

## 核心模块说明

### 1. ChildrenModePlugin.cs

**职责**：插件入口点

**关键方法**：
- `GetPages()`：返回插件的Web页面

**扩展点**：
- 实现`IHasWebPages`接口以提供Web界面
- 可扩展为实现`IServerEntryPoint`以在服务器启动时初始化

### 2. PlaybackMonitor.cs

**职责**：监听和跟踪用户播放状态

**关键方法**：
- `GetUserPlaybackState(userId)`：获取用户播放状态
- `GetUserWatchedSeconds(userId)`：获取用户已观看时长
- `PauseUserPlayback(userId)`：暂停用户播放
- `ResumeUserPlayback(userId)`：恢复用户播放
- `ResetUserWatchedTime(userId)`：重置用户观看时长

**事件**：
- `PlaybackStateChanged`：播放状态变化事件
- `PlaybackProgress`：播放进度事件

### 3. TimerManager.cs

**职责**：管理用户观看时间计时

**关键方法**：
- `StartTimer(userId)`：为用户启动计时器
- `StopTimer(userId)`：停止用户计时器
- `GetRemainingTime(userId)`：获取剩余观看时间
- `ResetAndRestart(userId)`：重置并重新启动计时器

**事件**：
- `TimeLimitReached`：时间限制达到事件

### 4. UnlockValidator.cs

**职责**：生成数学题目并验证答案

**关键方法**：
- `GenerateQuestion()`：生成随机数学题目
- `ValidateAnswer(question, answer)`：验证答案

**题目范围**：
- 数字范围：0-100
- 操作符：加法(+)、减法(-)
- 答案范围：0-200

### 5. ChildrenModeController.cs

**职责**：提供REST API接口

**端点**：
- `GET /api/childrenmode/users`：获取所有用户配置
- `GET /api/childrenmode/users/{userId}`：获取指定用户配置
- `POST /api/childrenmode/users`：创建或更新用户配置
- `DELETE /api/childrenmode/users/{userId}`：删除用户配置
- `GET /api/childrenmode/playback/{userId}`：获取播放状态
- `POST /api/childrenmode/playback/{userId}/reset`：重置观看时长
- `POST /api/childrenmode/playback/{userId}/pause`：暂停播放
- `POST /api/childrenmode/playback/{userId}/resume`：恢复播放

### 6. UnlockController.cs

**职责**：处理解锁验证

**端点**：
- `POST /api/childrenmode/unlock/generate-question`：生成题目
- `POST /api/childrenmode/unlock/verify`：验证答案
- `GET /api/childrenmode/unlock/current-question`：获取当前题目

## 开发流程

### 1. 本地开发环境设置

```bash
# 克隆仓库
git clone https://github.com/jellyfin-children-mode/jellyfin-children-mode.git
cd jellyfin-children-mode

# 恢复依赖
dotnet restore

# 构建项目
dotnet build

# 运行测试
dotnet test
```

### 2. 代码编辑

使用Visual Studio或VS Code编辑代码：

```bash
# 使用VS Code
code .

# 或使用Visual Studio
start jellyfin-children-mode.sln
```

### 3. 调试

#### 后端调试

1. 在Visual Studio中设置断点
2. 按F5启动调试
3. 在Jellyfin中触发相应操作

#### 前端调试

1. 打开浏览器开发者工具（F12）
2. 在Console标签中查看错误信息
3. 在Sources标签中设置断点

### 4. 测试

```bash
# 运行所有测试
dotnet test

# 运行特定测试
dotnet test --filter "TestClassName"

# 生成覆盖率报告
dotnet test /p:CollectCoverage=true
```

## 扩展开发

### 添加新的API端点

1. 在`Controllers`目录中创建新的控制器类
2. 继承`ControllerBase`
3. 添加`[ApiController]`和`[Route]`属性
4. 实现API方法

示例：
```csharp
[ApiController]
[Route("api/childrenmode/custom")]
public class CustomController : ControllerBase
{
    [HttpGet("data")]
    public ActionResult<string> GetData()
    {
        return Ok("Custom data");
    }
}
```

### 添加新的服务

1. 在`Services`目录中创建新的服务类
2. 定义公共接口
3. 在`ChildrenModePlugin`中注册服务

示例：
```csharp
public class CustomService
{
    public void DoSomething()
    {
        // 实现逻辑
    }
}
```

### 修改前端界面

1. 编辑`Configuration/ConfigurationPage.html`或`Web/unlock.html`
2. 修改HTML结构、CSS样式或JavaScript逻辑
3. 测试在不同浏览器中的显示效果

## 代码规范

### C#代码规范

- 使用PascalCase命名公共类和方法
- 使用camelCase命名私有变量
- 添加XML文档注释
- 使用`using`语句管理资源

示例：
```csharp
/// <summary>
/// 获取用户配置
/// </summary>
/// <param name="userId">用户ID</param>
/// <returns>用户配置对象</returns>
public UserTimeConfig GetUserConfig(string userId)
{
    // 实现
}
```

### JavaScript代码规范

- 使用const/let而不是var
- 使用箭头函数
- 添加函数注释
- 使用async/await处理异步操作

示例：
```javascript
/**
 * 加载用户列表
 */
async function loadUsers() {
    try {
        const response = await fetch('/api/users');
        const users = await response.json();
        return users;
    } catch (error) {
        console.error('Error loading users:', error);
    }
}
```

### HTML/CSS规范

- 使用语义化HTML标签
- 使用CSS变量管理颜色和尺寸
- 遵循BEM命名约定
- 确保响应式设计

## 性能优化

### 后端优化

1. **缓存**：使用内存缓存存储频繁访问的数据
2. **异步操作**：使用async/await处理I/O操作
3. **数据库查询**：优化查询语句，避免N+1问题

### 前端优化

1. **代码分割**：将大型JavaScript文件分割成多个模块
2. **懒加载**：延迟加载非关键资源
3. **缓存**：使用浏览器缓存存储静态资源
4. **压缩**：压缩CSS和JavaScript文件

## 安全考虑

1. **输入验证**：验证所有用户输入
2. **认证授权**：确保只有授权用户可以访问API
3. **SQL注入防护**：使用参数化查询
4. **XSS防护**：对用户输入进行转义
5. **CSRF防护**：使用CSRF令牌

## 版本管理

### 版本号格式

遵循语义化版本控制（Semantic Versioning）：
- MAJOR：不兼容的API更改
- MINOR：向后兼容的功能添加
- PATCH：向后兼容的错误修复

示例：`1.2.3`

### 发布流程

1. 更新版本号
2. 更新CHANGELOG
3. 创建Git标签
4. 构建发布版本
5. 上传到GitHub Releases

## 常见问题

### Q: 如何调试播放事件？
A: 在`PlaybackMonitor`中添加日志输出，或在事件处理器中设置断点。

### Q: 如何添加新的数学运算类型？
A: 修改`UnlockValidator.GenerateQuestion()`方法，添加新的操作符逻辑。

### Q: 如何扩展配置选项？
A: 在`PluginConfiguration`类中添加新的属性，并在前端界面中添加相应的输入控件。

## 相关资源

- [Jellyfin插件开发文档](https://jellyfin.org/docs/general/server/plugins/)
- [.NET文档](https://docs.microsoft.com/dotnet/)
- [ASP.NET Core文档](https://docs.microsoft.com/aspnet/core/)
- [MDN Web文档](https://developer.mozilla.org/)

## 贡献指南

1. Fork仓库
2. 创建特性分支：`git checkout -b feature/your-feature`
3. 提交更改：`git commit -am 'Add new feature'`
4. 推送到分支：`git push origin feature/your-feature`
5. 提交Pull Request

---

**最后更新**：2024-01-01
