# 本地测试快速参考

## 🚀 一键启动测试

```bash
cd /Users/ivan/workspace/git/jellyfin-children-mode

# 完整流程：编译 → 安装 → 重启
chmod +x test-plugin.sh
./test-plugin.sh full
```

## 📋 常用命令

### 编译和安装

```bash
# 只编译
./test-plugin.sh build

# 只安装
./test-plugin.sh install

# 验证安装
./test-plugin.sh verify

# 重启 Jellyfin
./test-plugin.sh restart
```

### 测试 API

```bash
# 测试 API 连接
./test-plugin.sh test-api

# 手动测试 API
curl -X GET http://localhost:8096/api/childrenmode/users \
  -H "Authorization: Bearer YOUR_API_TOKEN"
```

### 查看日志

```bash
# 查看 Jellyfin 日志
./test-plugin.sh logs

# 实时查看日志
tail -f ~/.local/share/jellyfin/logs/log_*.txt | grep -i children

# 查看错误
grep -i "error\|exception" ~/.local/share/jellyfin/logs/log_*.txt
```

---

## 🧪 功能测试流程

### 1️⃣ 配置管理测试

```bash
# 打开 Jellyfin 管理界面
open http://localhost:8096

# 进入：设置 → 插件 → Children Mode → 配置
# 1. 选择用户
# 2. 设置时间限制（例如：5分钟）
# 3. 点击保存
```

### 2️⃣ API 测试

使用 Postman 导入 `postman-collection.json`：

1. 打开 Postman
2. 点击 Import
3. 选择 `postman-collection.json`
4. 设置变量：
   - `base_url`: http://localhost:8096
   - `api_token`: 你的 API Token
   - `user_id`: 测试用户 ID

### 3️⃣ 播放测试

```bash
# 1. 使用测试用户登录 Jellyfin
# 2. 选择视频开始播放
# 3. 等待配置的时间限制
# 4. 观察视频是否自动暂停
```

### 4️⃣ 解锁测试

```bash
# 1. 视频暂停后，点击解锁按钮
# 2. 查看数学题目
# 3. 输入正确答案
# 4. 点击验证
# 5. 验证成功后应该返回播放界面
```

---

## 🔍 调试技巧

### 查看插件文件

```bash
# 查看插件目录
ls -la ~/.local/share/jellyfin/plugins/ChildrenMode/

# 查看配置文件
cat ~/.local/share/jellyfin/config/plugins/ChildrenMode/configuration.xml

# 查看 DLL 文件大小
ls -lh ~/.local/share/jellyfin/plugins/ChildrenMode/Jellyfin.Plugin.ChildrenMode.dll
```

### 浏览器开发者工具

```
按 F12 打开开发者工具

1. Console - 查看 JavaScript 错误
2. Network - 查看 API 请求
3. Application - 查看本地存储
```

### 查看 Jellyfin 日志

```bash
# 最后 50 行日志
tail -50 ~/.local/share/jellyfin/logs/log_*.txt

# 搜索特定关键词
grep "childrenmode\|timer\|unlock" ~/.local/share/jellyfin/logs/log_*.txt

# 实时监控
tail -f ~/.local/share/jellyfin/logs/log_*.txt
```

---

## 📊 测试检查清单

### 基础检查
- [ ] 插件编译成功
- [ ] 插件文件复制到正确位置
- [ ] Jellyfin 重启成功
- [ ] 插件在管理界面显示

### 功能检查
- [ ] 配置页面能打开
- [ ] 能创建用户配置
- [ ] API 能返回配置
- [ ] 播放状态能监控
- [ ] 定时器能工作
- [ ] 超时能自动暂停
- [ ] 解锁界面能显示
- [ ] 数学题目能生成
- [ ] 答案验证能工作

---

## 🐛 常见问题速查

| 问题 | 解决方案 |
|------|--------|
| 插件不显示 | 检查文件位置，重启 Jellyfin |
| API 返回 401 | 检查 API Token 是否正确 |
| 定时器不工作 | 检查用户配置是否启用 |
| 解锁界面无法显示 | 打开浏览器开发者工具查看错误 |
| 日志找不到 | 检查日志目录是否存在 |

---

## 📱 API 端点速查

### 配置管理
```
GET    /api/childrenmode/users              - 获取所有配置
GET    /api/childrenmode/users/{userId}     - 获取用户配置
POST   /api/childrenmode/users              - 创建/更新配置
DELETE /api/childrenmode/users/{userId}     - 删除配置
```

### 播放管理
```
GET    /api/childrenmode/playback/{userId}           - 获取播放状态
POST   /api/childrenmode/playback/{userId}/pause     - 暂停播放
POST   /api/childrenmode/playback/{userId}/resume    - 恢复播放
POST   /api/childrenmode/playback/{userId}/reset     - 重置观看时长
```

### 解锁验证
```
POST   /api/childrenmode/unlock/generate-question    - 生成题目
POST   /api/childrenmode/unlock/verify               - 验证答案
GET    /api/childrenmode/unlock/current-question     - 获取当前题目
```

---

## 🎯 测试场景

### 场景1：基础功能测试
1. 编译插件
2. 安装插件
3. 验证插件显示
4. 创建用户配置
5. 验证配置保存

### 场景2：播放控制测试
1. 创建用户配置（5分钟限制）
2. 使用该用户播放视频
3. 等待 5 分钟
4. 验证视频自动暂停

### 场景3：解锁流程测试
1. 触发暂停
2. 打开解锁界面
3. 查看数学题目
4. 输入正确答案
5. 验证解锁成功

### 场景4：多用户测试
1. 创建多个用户配置
2. 分别设置不同的时间限制
3. 同时播放视频
4. 验证各用户独立计时

---

## 💡 性能测试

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
```

---

## 📞 获取帮助

### 查看完整文档
- `LOCAL_TESTING.md` - 详细测试指南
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
