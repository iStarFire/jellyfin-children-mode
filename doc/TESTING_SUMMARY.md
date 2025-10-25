# 本地测试完整指南总结

## 📚 文档导航

本项目提供了三份测试文档，根据你的需求选择：

| 文档 | 用途 | 适合人群 |
|------|------|--------|
| **TESTING_QUICK_REFERENCE.md** | 快速参考，常用命令速查 | 所有人 |
| **LOCAL_TESTING.md** | 详细测试指南，包含所有测试场景 | 开发者、测试人员 |
| **DEVELOPMENT.md** | 开发指南，代码结构和扩展说明 | 开发者 |

---

## 🚀 快速开始（3 步）

### 第1步：编译插件
```bash
cd /Users/ivan/workspace/git/jellyfin-children-mode
./test-plugin.sh build
```

### 第2步：安装插件
```bash
./test-plugin.sh install
```

### 第3步：重启 Jellyfin 并验证
```bash
./test-plugin.sh restart
# 等待 10-30 秒后访问 http://localhost:8096
```

---

## 🧪 测试工具

### 1. 自动化测试脚本

**文件**：`test-plugin.sh`

**功能**：
- ✅ 自动编译插件
- ✅ 自动安装插件
- ✅ 自动验证安装
- ✅ 自动重启 Jellyfin
- ✅ 自动测试 API
- ✅ 自动查看日志

**使用**：
```bash
./test-plugin.sh full          # 完整流程
./test-plugin.sh build         # 只编译
./test-plugin.sh install       # 只安装
./test-plugin.sh test-api      # 测试 API
./test-plugin.sh logs          # 查看日志
```

### 2. Postman API 测试集合

**文件**：`postman-collection.json`

**功能**：
- ✅ 配置管理 API 测试
- ✅ 播放管理 API 测试
- ✅ 解锁验证 API 测试

**使用**：
1. 打开 Postman
2. 点击 Import
3. 选择 `postman-collection.json`
4. 设置变量（base_url、api_token、user_id）
5. 开始测试

### 3. 浏览器开发者工具

**快捷键**：`F12`

**功能**：
- ✅ 查看 JavaScript 错误
- ✅ 查看 API 请求和响应
- ✅ 查看本地存储数据
- ✅ 调试前端代码

---

## 📊 测试场景

### 场景1：基础安装测试
**目标**：验证插件能否正确安装

**步骤**：
1. 运行 `./test-plugin.sh full`
2. 访问 http://localhost:8096
3. 进入 **设置** → **插件**
4. 查看 **Children Mode** 是否显示

**预期结果**：
- ✅ 插件在列表中显示
- ✅ 插件状态为"已启用"
- ✅ 可以点击配置按钮

---

### 场景2：配置管理测试
**目标**：验证能否创建和保存用户配置

**步骤**：
1. 打开插件配置页面
2. 选择一个测试用户
3. 设置观看时间限制（例如：30分钟）
4. 点击保存

**预期结果**：
- ✅ 配置页面能正常打开
- ✅ 能选择用户
- ✅ 能设置时间限制
- ✅ 配置能成功保存

---

### 场景3：API 接口测试
**目标**：验证后端 API 是否正常工作

**步骤**：
1. 获取 API Token
2. 使用 Postman 或 curl 测试 API
3. 验证返回的数据格式

**示例**：
```bash
# 获取所有用户配置
curl -X GET http://localhost:8096/api/childrenmode/users \
  -H "Authorization: Bearer YOUR_API_TOKEN"

# 创建用户配置
curl -X POST http://localhost:8096/api/childrenmode/users \
  -H "Authorization: Bearer YOUR_API_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"userId": "test-user", "timeLimitMinutes": 30}'
```

**预期结果**：
- ✅ API 返回 200 状态码
- ✅ 返回的 JSON 格式正确
- ✅ 数据内容与预期一致

---

### 场景4：播放监控测试
**目标**：验证能否监控用户播放状态

**步骤**：
1. 使用测试用户登录 Jellyfin
2. 选择视频开始播放
3. 查询播放状态 API
4. 验证返回的播放信息

**API 调用**：
```bash
curl -X GET http://localhost:8096/api/childrenmode/playback/{userId} \
  -H "Authorization: Bearer YOUR_API_TOKEN"
```

**预期结果**：
- ✅ API 返回播放状态
- ✅ 包含用户 ID、视频 ID、播放时长等信息
- ✅ 播放时长不断增加

---

### 场景5：定时器和自动暂停测试
**目标**：验证超时自动暂停功能

**步骤**：
1. 为测试用户设置 1 分钟的观看时间限制
2. 使用该用户播放视频
3. 等待 1 分钟
4. 观察视频是否自动暂停

**预期结果**：
- ✅ 1 分钟后视频自动暂停
- ✅ 日志中有暂停事件记录
- ✅ 播放状态 API 显示已暂停

---

### 场景6：解锁验证测试
**目标**：验证数学题目生成和答案验证功能

**步骤**：
1. 生成数学题目
2. 查看题目内容
3. 提交正确答案
4. 提交错误答案

**API 调用**：
```bash
# 生成题目
curl -X POST http://localhost:8096/api/childrenmode/unlock/generate-question \
  -H "Authorization: Bearer YOUR_API_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"userId": "test-user"}'

# 验证答案
curl -X POST http://localhost:8096/api/childrenmode/unlock/verify \
  -H "Authorization: Bearer YOUR_API_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"questionId": "q-123", "answer": 42}'
```

**预期结果**：
- ✅ 题目包含两个 0-100 的数字
- ✅ 操作符为 + 或 -
- ✅ 正确答案返回 `"isCorrect": true`
- ✅ 错误答案返回 `"isCorrect": false`

---

### 场景7：解锁界面测试
**目标**：验证前端解锁界面的功能

**步骤**：
1. 触发自动暂停
2. 打开解锁界面
3. 输入正确答案
4. 验证解锁成功

**预期结果**：
- ✅ 解锁界面能正常显示
- ✅ 数学题目清晰可见
- ✅ 输入框能接收用户输入
- ✅ 正确答案能成功解锁
- ✅ 错误答案显示错误提示

---

## 🔍 调试技巧

### 查看日志

```bash
# 实时查看日志
tail -f ~/.local/share/jellyfin/logs/log_*.txt

# 搜索特定关键词
grep -i "childrenmode\|timer\|unlock" ~/.local/share/jellyfin/logs/log_*.txt

# 查看最近的错误
grep -i "error\|exception" ~/.local/share/jellyfin/logs/log_*.txt | tail -20
```

### 浏览器开发者工具

```
按 F12 打开开发者工具

1. Console 标签
   - 查看 JavaScript 错误
   - 查看 console.log 输出

2. Network 标签
   - 查看 API 请求
   - 查看请求头和响应头
   - 查看响应体

3. Application 标签
   - 查看本地存储
   - 查看 Cookie
   - 查看 Session Storage
```

### 测试 API 的工具

**推荐工具**：
- Postman（GUI 工具，推荐）
- curl（命令行工具）
- Insomnia（轻量级 GUI 工具）

**使用 Postman**：
1. 下载 [Postman](https://www.postman.com/downloads/)
2. 导入 `postman-collection.json`
3. 设置环境变量
4. 开始测试

---

## 📋 测试检查清单

### 安装检查
- [ ] 插件编译成功
- [ ] 文件复制到正确位置
- [ ] Jellyfin 重启成功
- [ ] 插件在管理界面显示

### 功能检查
- [ ] 配置页面能打开
- [ ] 能创建用户配置
- [ ] 配置能正确保存
- [ ] API 能返回配置
- [ ] 播放状态能监控
- [ ] 定时器能工作
- [ ] 超时能自动暂停
- [ ] 解锁界面能显示
- [ ] 数学题目能生成
- [ ] 答案验证能工作

### 性能检查
- [ ] 插件占用内存 < 50MB
- [ ] API 响应时间 < 1 秒
- [ ] 定时器精度 ± 1 秒
- [ ] 没有内存泄漏

### 兼容性检查
- [ ] Chrome 浏览器正常
- [ ] Firefox 浏览器正常
- [ ] Safari 浏览器正常
- [ ] 移动设备浏览器正常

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

### 监控资源占用

```bash
# 查看 Jellyfin 进程
ps aux | grep jellyfin

# 实时监控
top -p $(pgrep -f jellyfin)

# 查看内存占用
ps aux | grep jellyfin | awk '{print $6}'
```

### 压力测试

```bash
# 创建 10 个用户配置
for i in {1..10}; do
  curl -X POST http://localhost:8096/api/childrenmode/users \
    -H "Authorization: Bearer YOUR_API_TOKEN" \
    -H "Content-Type: application/json" \
    -d "{\"userId\": \"test-$i\", \"timeLimitMinutes\": 30}"
done

# 同时播放多个视频
# 使用不同的用户账号登录，同时播放视频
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

## 📞 获取帮助

### 查看详细文档
- `LOCAL_TESTING.md` - 详细测试指南
- `TESTING_QUICK_REFERENCE.md` - 快速参考
- `DEVELOPMENT.md` - 开发指南
- `INSTALLATION.md` - 安装指南

### 查看日志
```bash
tail -f ~/.local/share/jellyfin/logs/log_*.txt
```

### 导入 Postman 集合
1. 打开 Postman
2. 点击 Import
3. 选择 `postman-collection.json`

---

**最后更新**：2024-01-01

**项目状态**：✅ **已编译，可以测试**
