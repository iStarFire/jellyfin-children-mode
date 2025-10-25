# 快速开始指南

## 5分钟快速上手

### 第一步：构建插件（2分钟）

```bash
# 进入项目目录
cd jellyfin-children-mode

# 恢复依赖
dotnet restore

# 构建Release版本
dotnet build -c Release
```

### 第二步：安装到Jellyfin（2分钟）

#### 方式A：通过管理界面（推荐）

1. 登录Jellyfin管理界面
2. 进入 **设置** → **插件** → **插件库**
3. 点击 **+** 按钮
4. 选择 `bin/Release/net6.0/` 目录中的文件
5. 等待安装完成
6. 重启Jellyfin

#### 方式B：手动安装

```bash
# Linux/macOS
mkdir -p ~/.local/share/jellyfin/plugins/ChildrenMode
cp bin/Release/net6.0/Jellyfin.Plugin.ChildrenMode.dll ~/.local/share/jellyfin/plugins/ChildrenMode/
cp plugin.json ~/.local/share/jellyfin/plugins/ChildrenMode/

# Windows
mkdir %AppData%\Jellyfin\plugins\ChildrenMode
copy bin\Release\net6.0\Jellyfin.Plugin.ChildrenMode.dll %AppData%\Jellyfin\plugins\ChildrenMode\
copy plugin.json %AppData%\Jellyfin\plugins\ChildrenMode\
```

### 第三步：配置用户（1分钟）

1. 登录Jellyfin管理界面
2. 进入 **设置** → **插件** → **Children Mode**
3. 点击 **配置**
4. 选择要配置的用户
5. 设置观看时间限制（例如60分钟）
6. 点击 **保存配置**

## 使用场景

### 场景1：限制孩子每次观看60分钟

```
1. 打开配置页面
2. 选择孩子的用户账户
3. 设置时间限制为 60 分钟
4. 启用时间限制
5. 保存配置
```

**结果**：孩子观看60分钟后，播放自动停止，显示解锁界面。

### 场景2：家长解锁并延长观看时间

```
1. 看到解锁界面
2. 回答数学题目（例如：25 + 17 = ?）
3. 输入正确答案（42）
4. 设置新的观看时间（例如30分钟）
5. 点击"确认并继续观看"
```

**结果**：播放恢复，新的计时器启动。

### 场景3：禁用某个用户的时间限制

```
1. 打开配置页面
2. 选择用户
3. 关闭"启用时间限制"开关
4. 保存配置
```

**结果**：该用户可以无限制观看。

## 常用命令

### 构建相关

```bash
# 清理构建文件
dotnet clean

# 构建Debug版本（用于开发）
dotnet build -c Debug

# 构建Release版本（用于发布）
dotnet build -c Release

# 发布到指定目录
dotnet publish -c Release -o ./publish
```

### 测试相关

```bash
# 运行所有测试
dotnet test

# 运行特定测试类
dotnet test --filter "ClassName"

# 显示详细输出
dotnet test -v detailed
```

### 清理相关

```bash
# 删除bin和obj目录
rm -rf bin obj

# 删除所有生成的文件
dotnet clean
```

## 文件说明

| 文件 | 说明 |
|------|------|
| `ChildrenModePlugin.cs` | 插件主类 |
| `Configuration/PluginConfiguration.cs` | 配置数据模型 |
| `Configuration/ConfigurationPage.html` | 配置管理页面 |
| `Services/PlaybackMonitor.cs` | 播放监控服务 |
| `Services/TimerManager.cs` | 定时器管理 |
| `Services/UnlockValidator.cs` | 解锁验证逻辑 |
| `Controllers/ChildrenModeController.cs` | 配置API |
| `Controllers/UnlockController.cs` | 解锁API |
| `Web/unlock.html` | 解锁验证界面 |
| `jellyfin-children-mode.csproj` | 项目配置 |
| `plugin.json` | 插件元数据 |

## API快速参考

### 获取用户配置

```bash
curl -X GET "http://localhost:8096/api/childrenmode/users/user-id" \
  -H "Authorization: Bearer YOUR_TOKEN"
```

### 创建/更新用户配置

```bash
curl -X POST "http://localhost:8096/api/childrenmode/users" \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -d '{
    "userId": "user-id",
    "userName": "用户名",
    "timeLimit": 60,
    "isEnabled": true
  }'
```

### 生成数学题目

```bash
curl -X POST "http://localhost:8096/api/childrenmode/unlock/generate-question" \
  -H "Authorization: Bearer YOUR_TOKEN"
```

### 验证答案

```bash
curl -X POST "http://localhost:8096/api/childrenmode/unlock/verify" \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -d '{
    "userId": "user-id",
    "answer": "42",
    "newTimeLimit": 60
  }'
```

## 故障排除

### 问题1：插件无法加载

**症状**：插件在管理界面中不显示

**解决方案**：
```bash
# 检查文件是否在正确位置
ls ~/.local/share/jellyfin/plugins/ChildrenMode/

# 检查Jellyfin日志
tail -f ~/.local/share/jellyfin/logs/jellyfin.log

# 重启Jellyfin
sudo systemctl restart jellyfin
```

### 问题2：配置页面无法打开

**症状**：点击配置按钮无反应

**解决方案**：
```bash
# 清除浏览器缓存
# 按 Ctrl+Shift+Delete (Windows/Linux) 或 Cmd+Shift+Delete (macOS)

# 尝试使用其他浏览器
# 检查浏览器控制台（F12）是否有错误信息
```

### 问题3：时间限制不生效

**症状**：用户观看超过限制时间但未停止

**解决方案**：
```bash
# 确认配置已保存
# 检查用户配置是否启用
# 查看Jellyfin日志中的错误信息
# 重启Jellyfin服务
```

## 下一步

- 📖 阅读 [README.md](README.md) 了解详细功能
- 🔧 查看 [INSTALLATION.md](INSTALLATION.md) 了解安装细节
- 👨‍💻 参考 [DEVELOPMENT.md](DEVELOPMENT.md) 进行开发扩展
- 📋 查看 [PROJECT_SUMMARY.md](PROJECT_SUMMARY.md) 了解项目全貌

## 获取帮助

- 📚 查看项目文档
- 🐛 在GitHub上提交Issue
- 💬 查看常见问题部分
- 📧 联系开发者

## 提示和技巧

### 💡 快速配置多个用户

1. 打开配置页面
2. 选择第一个用户，设置时间限制
3. 保存配置
4. 重复步骤2-3配置其他用户

### 💡 测试解锁功能

1. 设置较短的时间限制（例如1分钟）
2. 开始播放视频
3. 等待时间限制触发
4. 测试解锁界面

### 💡 查看播放状态

```bash
# 通过API查看用户播放状态
curl -X GET "http://localhost:8096/api/childrenmode/playback/user-id" \
  -H "Authorization: Bearer YOUR_TOKEN"
```

### 💡 重置用户观看时长

```bash
# 通过API重置观看时长
curl -X POST "http://localhost:8096/api/childrenmode/playback/user-id/reset" \
  -H "Authorization: Bearer YOUR_TOKEN"
```

## 性能优化建议

- 🚀 为不同年龄段的孩子设置不同的时间限制
- 🚀 定期检查和更新配置
- 🚀 使用快速选择按钮快速设置常用时间
- 🚀 监控Jellyfin日志以发现潜在问题

## 安全建议

- 🔒 定期更新插件到最新版本
- 🔒 确保只有管理员可以修改配置
- 🔒 定期备份配置文件
- 🔒 使用强密码保护管理员账户

---

**提示**：如需更多帮助，请查看完整文档或在GitHub上提交Issue。

**最后更新**：2024-01-01
