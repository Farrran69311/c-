# 桌面宠物养成

一个用 C# 和 WinForms 开发的纯单机桌宠养成游戏。

## 当前已实现

- 桌面悬浮宠物卡片
- 完整本地主面板
- 多存档位
- 每次互动自动存档
- 背包和商店
- 每日任务与奖励领取
- 事件日志和成长追踪
- 小游戏循环与本地历史分数
- 为未来其他桌面前端保留的扩展架构

## 开发运行

```powershell
dotnet run --project .\DesktopPet.WinForms\DesktopPet.WinForms.csproj
```

## 发布本地版本

```powershell
.\publish.ps1
```

默认输出目录：

```text
.\artifacts\publish\win-x64-Release
```

## 安装到本地

先完成发布，然后执行：

```bat
install-local.bat
```

它会把单文件程序复制到：

```text
%LOCALAPPDATA%\DesktopPetSuite\App\DesktopPetSuite.exe
```

## 存档位置

- 存档根目录：`%LOCALAPPDATA%\DesktopPetSuite`
- 主存档文件：`game-save.json`

## 项目结构

- `DesktopPet.Core`
  养成领域模型和枚举
- `DesktopPet.Application`
  规则、成长、存档切换、面板投影
- `DesktopPet.Infrastructure`
  本地 JSON 存档持久化
- `DesktopPet.Presentation.Abstractions`
  桌面前端场景帧抽象
- `DesktopPet.WinForms`
  Windows 前端与小游戏窗口
