# 桌面宠物养成架构说明

## 当前产品结构

- `DesktopPet.Core`
  存档位、宠物成长、背包、事件、任务和小游戏记录等领域模型。
- `DesktopPet.Application`
  本地游戏规则、存档切换、任务奖励、商店购买、养成互动和主面板数据整形。
- `DesktopPet.Infrastructure`
  用 JSON 持久化整个单机世界状态。
- `DesktopPet.Presentation.Abstractions`
  为桌面壳提供场景帧转换层。
- `DesktopPet.WinForms`
  Windows 客户端，目前包含：
  - 桌面悬浮宠物卡片
  - 主养成面板
  - 存档列表
  - 背包和商店
  - 任务与事件面板
  - 小游戏窗口

## 单机行为

- 首次启动自动创建本地存档。
- 启动时自动读取当前激活存档。
- 每次互动后自动把最新状态写回磁盘。
- 支持多个本地存档位。
- 不依赖后台、账号体系或网络服务。

## 存档系统

- 存档格式：JSON
- 存档根目录：`%LOCALAPPDATA%\\DesktopPetSuite`
- 当前主文件：`game-save.json`
- 当前模型：一个世界文件内包含多个存档位

## 发布流程

- 开发运行：
  `dotnet run --project .\DesktopPet.WinForms\DesktopPet.WinForms.csproj`
- 发布脚本：
  `.\publish.ps1`
- 本地安装辅助：
  `install-local.bat`

## 跨平台扩展路线

1. 保持 `Core`、`Application`、`Infrastructure` 不动。
2. 新增新的桌面壳，例如 `DesktopPet.Avalonia`。
3. 复用相同的存档世界、养成服务和场景帧转换层。
4. 只替换宿主窗口和渲染层。

## 下一阶段最值得做的内容

- 用正式精灵图或序列帧替换当前绘制版宠物
- 把小游戏做得更丰富，而不只是当前轻量原型
- 加入手动存档导出、导入和删除
- 做正式安装包、快捷方式和开机启动体验
- 继续深化房间主题、装饰和物品成长线
