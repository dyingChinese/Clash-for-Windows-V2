# MihiraCFW 使用说明（Windows 10/11 x64）

## 1. 环境要求

- Windows 10/11 x64
- .NET 8 SDK（用于从源码编译；直接运行发布版 exe 不需要）

## 2. 从源码运行

1. 打开解决方案：`MihiraCFW\MihiraCFW.sln`
2. 启动项目：`Mihira.Cfw.App`

首次启动会在 `%AppData%\MihiraCFW\` 创建运行目录与配置文件：

- `%AppData%\MihiraCFW\appsettings.json`
- `%AppData%\MihiraCFW\mihomo\config.yaml`
- `%AppData%\MihiraCFW\mihomo\mihomo.exe`（若内置资源/或从 `assets\mihomo\mihomo.exe` 复制成功）

## 3. 放置 mihomo.exe

本仓库提供的是“可编译/可运行的骨架”，你需要自行放入 **Windows x64** 的 `mihomo.exe`：

- 开发/调试：放到 `Mihira.Cfw.App` 输出目录旁的 `assets\mihomo\mihomo.exe`
  - 例如：`src\Mihira.Cfw.App\bin\Debug\net8.0-windows\assets\mihomo\mihomo.exe`
  - 程序启动时会自动复制到 `%AppData%\MihiraCFW\mihomo\mihomo.exe`
- 发布/单文件：推荐把 `mihomo.exe` 嵌入为 EmbeddedResource（方案写在 `mihira-cfw-project\mihira-cfw-project.html`）

## 4. 单文件发布

在仓库根目录执行：

```powershell
dotnet publish .\src\Mihira.Cfw.App\Mihira.Cfw.App.csproj -c Release -r win-x64 `
  -p:PublishSingleFile=true -p:SelfContained=true -p:IncludeNativeLibrariesForSelfExtract=true
```

输出目录：

`src\Mihira.Cfw.App\bin\Release\net8.0-windows\win-x64\publish\Mihira.Cfw.App.exe`

## 5. curl / API 测试

见 `scripts\test-mihomo-api.ps1`。

> 默认控制端口为 `9090`，如果你修改了 `appsettings.json` 或 `mihomo/config.yaml`，请同步修改脚本参数。
