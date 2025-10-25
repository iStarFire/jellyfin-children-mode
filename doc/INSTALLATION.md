# 安装和部署指南

## 前置要求

- Jellyfin 10.8.0 或更高版本
- .NET 6.0 SDK（用于构建）
- 现代浏览器

## 构建步骤

### 1. 克隆仓库

```bash
git clone https://github.com/jellyfin-children-mode/jellyfin-children-mode.git
cd jellyfin-children-mode
```

### 2. 构建项目

```bash
# 恢复依赖
dotnet restore

# 构建Release版本
dotnet build -c Release

# 或者直接发布
dotnet publish -c Release -o ./publish
```

### 3. 打包插件

构建完成后，将以下文件打包成ZIP文件：

```
jellyfin-children-mode/
├── bin/Release/net6.0/
│   ├── Jellyfin.Plugin.ChildrenMode.dll
│   ├── Jellyfin.Plugin.ChildrenMode.xml
│   └── 其他依赖文件
├── plugin.json
└── Configuration/
    └── ConfigurationPage.html
```

创建ZIP文件：
```bash
# Linux/macOS
zip -r jellyfin-children-mode.zip bin/Release/net6.0/ plugin.json Configuration/ Web/

# Windows
# 使用资源管理器或 7-Zip 创建压缩文件
```

## 安装到Jellyfin

### 方式一：通过管理界面安装

1. 登录Jellyfin管理界面
2. 进入 **设置** → **插件** → **插件库**
3. 点击 **+** 按钮
4. 选择打包好的 `jellyfin-children-mode.zip` 文件
5. 等待安装完成
6. 重启Jellyfin服务

### 方式二：手动安装

1. 找到Jellyfin的插件目录：
   - Linux: `/var/lib/jellyfin/plugins/`
   - Windows: `%AppData%\Jellyfin\plugins\`
   - macOS: `~/.local/share/jellyfin/plugins/`

2. 创建插件目录：
   ```bash
   mkdir -p /var/lib/jellyfin/plugins/ChildrenMode
   ```

3. 复制文件：
   ```bash
   cp bin/Release/net6.0/Jellyfin.Plugin.ChildrenMode.dll /var/lib/jellyfin/plugins/ChildrenMode/
   cp plugin.json /var/lib/jellyfin/plugins/ChildrenMode/
   ```

4. 重启Jellyfin：
   ```bash
   sudo systemctl restart jellyfin
   ```

## 验证安装

1. 登录Jellyfin管理界面
2. 进入 **设置** → **插件**
3. 查看插件列表中是否出现 **Children Mode**
4. 点击插件名称查看详细信息

## 配置插件

### 首次配置

1. 进入 **设置** → **插件** → **Children Mode**
2. 点击 **配置** 按钮
3. 选择要配置的用户
4. 设置观看时间限制
5. 点击 **保存配置**

### 配置文件位置

配置文件自动保存在：
- Linux: `/var/lib/jellyfin/config/plugins/ChildrenMode/configuration.xml`
- Windows: `%AppData%\Jellyfin\config\plugins\ChildrenMode\configuration.xml`
- macOS: `~/.local/share/jellyfin/config/plugins/ChildrenMode/configuration.xml`

## 卸载插件

### 通过管理界面卸载

1. 登录Jellyfin管理界面
2. 进入 **设置** → **插件**
3. 找到 **Children Mode**
4. 点击 **卸载** 按钮
5. 重启Jellyfin

### 手动卸载

1. 停止Jellyfin服务
2. 删除插件目录：
   ```bash
   rm -rf /var/lib/jellyfin/plugins/ChildrenMode
   ```
3. 删除配置文件（可选）：
   ```bash
   rm -rf /var/lib/jellyfin/config/plugins/ChildrenMode
   ```
4. 重启Jellyfin

## 故障排除

### 插件无法加载

**症状**：插件在管理界面中不显示

**解决方案**：
1. 检查Jellyfin日志文件
2. 确保DLL文件在正确的目录中
3. 检查文件权限
4. 重启Jellyfin服务

### 配置页面无法打开

**症状**：点击配置按钮无反应

**解决方案**：
1. 清除浏览器缓存
2. 尝试使用其他浏览器
3. 检查浏览器控制台是否有错误信息
4. 查看Jellyfin服务器日志

### 时间限制不生效

**症状**：用户观看时间超过限制但未停止

**解决方案**：
1. 确认用户配置已启用
2. 检查时间限制设置是否正确
3. 查看Jellyfin日志中的错误信息
4. 重启Jellyfin服务

### 解锁界面无法显示

**症状**：时间限制触发但未显示解锁界面

**解决方案**：
1. 检查浏览器是否支持HTML5
2. 清除浏览器缓存
3. 检查网络连接
4. 查看浏览器控制台错误

## 更新插件

### 更新步骤

1. 下载最新版本的插件
2. 通过管理界面卸载旧版本
3. 重启Jellyfin
4. 安装新版本
5. 重启Jellyfin

### 保留配置

更新时，现有的用户配置会自动保留。

## 性能优化

### 建议配置

- **观看时间限制**：建议设置为30-120分钟
- **检查间隔**：系统每秒检查一次播放时间
- **题目有效期**：数学题目5分钟内有效

### 系统资源占用

- **内存**：约5-10MB
- **CPU**：低于1%（空闲时）
- **磁盘**：约2MB（包括配置文件）

## 安全建议

1. **定期更新**：及时更新到最新版本
2. **权限管理**：确保只有管理员可以修改配置
3. **备份配置**：定期备份配置文件
4. **日志监控**：定期检查Jellyfin日志

## 技术支持

如遇到问题，请：

1. 查看本文档的故障排除部分
2. 检查Jellyfin官方文档
3. 在GitHub上提交Issue
4. 查看插件日志文件

## 相关资源

- [Jellyfin官方网站](https://jellyfin.org/)
- [Jellyfin插件开发文档](https://jellyfin.org/docs/general/server/plugins/)
- [GitHub仓库](https://github.com/jellyfin-children-mode/jellyfin-children-mode)

---

**最后更新**：2024-01-01
