# 本地测试指南

## 📋 前置要求

- Jellyfin 10.8.0 或更高版本（已安装）
- .NET 6.0 SDK
- 现代浏览器（Chrome、Firefox、Safari）
- 编辑器（VS Code 或 Visual Studio）

## 🚀 快速开始

### 第1步：编译插件

```bash
cd /Users/ivan/workspace/git/jellyfin-children-mode

# 清理旧的编译文件
dotnet clean

# 恢复依赖
dotnet restore

# 编译 Release 版本
dotnet build -c Release
```

### 第2步：安装插件到 Jellyfin

```bash
# 创建插件目录
mkdir -p ~/.local/share/jellyfin/plugins/ChildrenMode

# 复制编译好的文件
cp bin/Release/net6.0/Jellyfin.Plugin.ChildrenMode.dll \
   ~/.local/share/jellyfin/plugins/ChildrenMode/

# 复制配置文件
cp plugin.json ~/.local/share/jellyfin/plugins/ChildrenMode/
```

### 第3步：重启 Jellyfin

```bash
# 使用 Homebrew
brew services restart jellyfin

# 或使用 Docker
docker restart jellyfin
```

### 第4步：验证插件安装

1. 打开浏览器访问 `http://localhost:8096`
2. 使用管理员账号登录
3. 进入 **设置** → **插件**
4. 查看 **Children Mode** 是否出现在列表中

---

## 🧪 功能测试

### 测试1：配置管理

#### 目标
验证能否成功创建和更新用户配置

#### 步骤

1. **打开配置页面**
   - 进入 **设置** → **插件** → **Children Mode**
   - 点击 **配置** 按钮

2. **创建用户配置**
   - 选择一个测试用户
   - 设置观看时间限制（例如：5分钟）
   - 点击 **保存配置**

3. **验证配置**
   ```bash
   # 查看配置文件
   cat ~/.local/share/jellyfin/config/plugins/ChildrenMode/configuration.xml
   ```

#### 预期结果
- ✅ 配置页面能正常打开
- ✅ 能成功保存用户配置
- ✅ 配置文件包含正确的用户信息和时间限制

---

### 测试2：API 接口测试

#### 目标
验证后端 API 接口是否正常工作

#### 步骤

1. **获取所有用户配置**
   ```bash
   curl -X GET http://localhost:8096/api/childrenmode/users \
     -H "Authorization: Bearer YOUR_API_TOKEN"
   ```

2. **获取指定用户配置**
   ```bash
   curl -X GET http://localhost:8096/api/childrenmode/users/{userId} \
     -H "Authorization: Bearer YOUR_API_TOKEN"
   ```

3. **创建/更新用户配置**
   ```bash
   curl -X POST http://localhost:8096/api/childrenmode/users \
     -H "Authorization: Bearer YOUR_API_TOKEN" \
     -H "Content-Type: application/json" \
     -d '{
       "userId": "test-user-id",
       "userName": "TestUser",
       "timeLimitMinutes": 30,
       "isEnabled": true
     }'
   ```

4. **获取播放状态**
   ```bash
   curl -X GET http://localhost:8096/api/childrenmode/playback/{userId} \
     -H "Authorization: Bearer YOUR_API_TOKEN"
   ```

#### 获取 API Token

1. 进入 Jellyfin 管理界面
2. 进入 **设置** → **API 密钥**
3. 创建新的 API 密钥
4. 复制 Token 值

#### 预期结果
- ✅ 所有 API 调用返回 200 状态码
- ✅ 返回的 JSON 数据格式正确
- ✅ 配置数据与保存的内容一致

---

### 测试3：播放监控

#### 目标
验证播放监控功能是否正常工作

#### 步骤

1. **启动播放**
   - 使用测试用户登录 Jellyfin
   - 选择一个视频开始播放

2. **监控播放状态**
   ```bash
   # 查看 Jellyfin 日志
   tail -f ~/.local/share/jellyfin/logs/log_*.txt | grep -i "children"
   ```

3. **检查播放状态 API**
   ```bash
   curl -X GET http://localhost:8096/api/childrenmode/playback/{userId} \
     -H "Authorization: Bearer YOUR_API_TOKEN"
   ```

#### 预期结果
- ✅ 播放状态 API 返回正确的播放信息
- ✅ 日志中有播放事件记录
- ✅ 观看时长不断增加

---

### 测试4：定时器和自动暂停

#### 目标
验证超时自动暂停功能

#### 步骤

1. **设置短时间限制**
   - 为测试用户设置 1 分钟的观看时间限制

2. **开始播放**
   - 使用测试用户播放视频

3. **等待超时**
   - 等待 1 分钟
   - 观察视频是否自动暂停

4. **查看日志**
   ```bash
   tail -f ~/.local/share/jellyfin/logs/log_*.txt | grep -i "timer\|pause"
   ```

#### 预期结果
- ✅ 1 分钟后视频自动暂停
- ✅ 日志中有暂停事件记录
- ✅ 播放状态 API 显示已暂停

---

### 测试5：解锁验证

#### 目标
验证数学题目生成和答案验证功能

#### 步骤

1. **生成数学题目**
   ```bash
   curl -X POST http://localhost:8096/api/childrenmode/unlock/generate-question \
     -H "Authorization: Bearer YOUR_API_TOKEN" \
     -H "Content-Type: application/json" \
     -d '{"userId": "test-user-id"}'
   ```

2. **查看返回的题目**
   ```
   示例响应：
   {
     "questionId": "q-123456",
     "question": "25 + 17 = ?",
     "operand1": 25,
     "operand2": 17,
     "operator": "+",
     "expiresAt": "2024-01-01T12:05:00Z"
   }
   ```

3. **验证答案**
   ```bash
   curl -X POST http://localhost:8096/api/childrenmode/unlock/verify \
     -H "Authorization: Bearer YOUR_API_TOKEN" \
     -H "Content-Type: application/json" \
     -d '{
       "questionId": "q-123456",
       "answer": 42
     }'
   ```

4. **测试错误答案**
   ```bash
   # 提交错误答案
   curl -X POST http://localhost:8096/api/childrenmode/unlock/verify \
     -H "Authorization: Bearer YOUR_API_TOKEN" \
     -H "Content-Type: application/json" \
     -d '{
       "questionId": "q-123456",
       "answer": 99
     }'
   ```

#### 预期结果
- ✅ 题目包含两个 0-100 之间的数字
- ✅ 操作符为 + 或 -
- ✅ 正确答案返回 `"isCorrect": true`
- ✅ 错误答案返回 `"isCorrect": false`
- ✅ 过期题目返回错误信息

---

### 测试6：解锁界面

#### 目标
验证前端解锁界面的功能

#### 步骤

1. **触发暂停**
   - 按照测试4的步骤触发自动暂停

2. **打开解锁界面**
   - 在播放器中应该显示解锁按钮
   - 点击解锁按钮打开解锁界面

3. **测试解锁流程**
   - 查看显示的数学题目
   - 输入正确答案
   - 点击 **验证** 按钮
   - 验证成功后应该返回播放界面

4. **测试错误答案**
   - 重新触发暂停
   - 打开解锁界面
   - 输入错误答案
   - 应该显示错误提示

#### 预期结果
- ✅ 解锁界面能正常显示
- ✅ 数学题目清晰可见
- ✅ 输入框能接收用户输入
- ✅ 正确答案能成功解锁
- ✅ 错误答案显示错误提示

---

## 🔍 调试技巧

### 1. 查看 Jellyfin 日志

```bash
# 实时查看日志
tail -f ~/.local/share/jellyfin/logs/log_*.txt

# 搜索特定关键词
grep -i "childrenmode\|children mode" ~/.local/share/jellyfin/logs/log_*.txt

# 查看最近的错误
grep -i "error\|exception" ~/.local/share/jellyfin/logs/log_*.txt | tail -20
```

### 2. 浏览器开发者工具

```
按 F12 打开开发者工具

1. Console 标签
   - 查看 JavaScript 错误
   - 查看 API 调用日志

2. Network 标签
   - 查看 API 请求和响应
   - 检查请求头和响应头

3. Application 标签
   - 查看本地存储数据
   - 查看 Cookie 信息
```

### 3. 测试 API 的更好方式

使用 Postman 或 Insomnia：

1. 下载 [Postman](https://www.postman.com/downloads/)
2. 创建新的 Request
3. 设置 URL、方法、Headers 和 Body
4. 点击 Send 查看响应

### 4. 添加调试日志

在 C# 代码中添加日志：

```csharp
System.Diagnostics.Debug.WriteLine($"Debug message: {variable}");
```

在 JavaScript 代码中添加日志：

```javascript
console.log('Debug message:', variable);
console.error('Error message:', error);
```

---

## 📊 测试检查清单

### 基础功能
- [ ] 插件能成功编译
- [ ] 插件能成功安装到 Jellyfin
- [ ] 插件在管理界面中显示
- [ ] 配置页面能正常打开

### 配置管理
- [ ] 能创建用户配置
- [ ] 能更新用户配置
- [ ] 能删除用户配置
- [ ] 配置能正确保存到文件

### API 接口
- [ ] GET /api/childrenmode/users 返回所有配置
- [ ] GET /api/childrenmode/users/{userId} 返回指定用户配置
- [ ] POST /api/childrenmode/users 能创建/更新配置
- [ ] DELETE /api/childrenmode/users/{userId} 能删除配置
- [ ] GET /api/childrenmode/playback/{userId} 返回播放状态

### 播放监控
- [ ] 能监控用户播放状态
- [ ] 能记录观看时长
- [ ] 能暂停播放
- [ ] 能恢复播放

### 定时器
- [ ] 定时器能正确启动
- [ ] 定时器能在超时时触发
- [ ] 能重置定时器
- [ ] 能正确计算剩余时间

### 解锁验证
- [ ] 能生成随机数学题目
- [ ] 题目数字在 0-100 范围内
- [ ] 能验证正确答案
- [ ] 能识别错误答案
- [ ] 题目能正确过期

### 前端界面
- [ ] 配置页面显示正确
- [ ] 解锁界面显示正确
- [ ] 界面在不同浏览器中显示正确
- [ ] 界面在不同屏幕尺寸中显示正确

---

## 🐛 常见问题排查

### 问题1：插件无法加载

**症状**：插件在管理界面中不显示

**排查步骤**：
1. 检查文件是否在正确目录
   ```bash
   ls -la ~/.local/share/jellyfin/plugins/ChildrenMode/
   ```

2. 检查文件权限
   ```bash
   chmod 644 ~/.local/share/jellyfin/plugins/ChildrenMode/*.dll
   ```

3. 查看 Jellyfin 日志
   ```bash
   grep -i "error\|exception" ~/.local/share/jellyfin/logs/log_*.txt
   ```

4. 重启 Jellyfin
   ```bash
   brew services restart jellyfin
   ```

### 问题2：API 返回 401 Unauthorized

**症状**：API 调用返回 401 错误

**解决方案**：
1. 检查 API Token 是否正确
2. 检查 Authorization Header 格式
3. 确保 Token 未过期

### 问题3：定时器不工作

**症状**：超时后视频未暂停

**排查步骤**：
1. 检查用户配置是否启用
2. 检查时间限制是否设置正确
3. 查看日志中的定时器事件
4. 检查播放状态是否正确

### 问题4：解锁界面无法显示

**症状**：暂停后未显示解锁界面

**排查步骤**：
1. 打开浏览器开发者工具（F12）
2. 查看 Console 中的错误信息
3. 查看 Network 标签中的 API 调用
4. 检查 unlock.html 文件是否存在

---

## 📈 性能测试

### 测试多用户场景

```bash
# 创建多个用户配置
for i in {1..10}; do
  curl -X POST http://localhost:8096/api/childrenmode/users \
    -H "Authorization: Bearer YOUR_API_TOKEN" \
    -H "Content-Type: application/json" \
    -d "{
      \"userId\": \"test-user-$i\",
      \"userName\": \"TestUser$i\",
      \"timeLimitMinutes\": 30,
      \"isEnabled\": true
    }"
done
```

### 监控资源占用

```bash
# 查看 Jellyfin 进程的内存占用
ps aux | grep jellyfin

# 使用 top 命令实时监控
top -p $(pgrep -f jellyfin)
```

---

## 🎯 下一步

测试完成后：

1. **修复发现的问题**
   - 根据测试结果修改代码
   - 重新编译和安装

2. **优化性能**
   - 分析日志找出瓶颈
   - 优化代码和数据库查询

3. **准备发布**
   - 更新版本号
   - 编写发布说明
   - 创建 GitHub Release

---

**最后更新**：2024-01-01
