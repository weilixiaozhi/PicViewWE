# PicView WE

![License](https://img.shields.io/badge/license-GPLv3-green.svg)
![Platform](https://img.shields.io/badge/platform-Windows%2010%2F11%20x64-0078D6.svg)
![.NET](https://img.shields.io/badge/.NET-11-512BD4.svg)
![UI](https://img.shields.io/badge/UI-Avalonia%2012-8B44AC.svg)

一款面向 Windows 的快速、键盘友好的图片查看器，基于 Ruben Hyldgaard Negendahl 的 [PicView](https://github.com/Ruben2776/PicView) 5.3.1 修改而来。PicView WE 主打直接、即时的界面：没有动画，用固定行为代替多余设置项，并精简了不必要的复杂度。

本项目是独立分支，与原作者无关，也未获得其官方认可。

## 目录

- [截图](#截图)
- [为什么有这个分支](#为什么有这个分支)
- [功能特性](#功能特性)
- [支持的格式](#支持的格式)
- [安装](#安装)
- [快速上手](#快速上手)
- [设置与配置](#设置与配置)
- [从源码构建](#从源码构建)
- [测试](#测试)
- [项目结构](#项目结构)
- [参与贡献](#参与贡献)
- [致谢](#致谢)
- [许可证](#许可证)

## 截图

![PicView WE 主界面：图片浏览、顶部工具栏与停靠图库](docs/screenshots/main-window.png)

![PicView WE 展开图库](docs/screenshots/gallery.png)

| 设置窗口 | 特效窗口 |
|:---:|:---:|
| ![PicView WE 设置窗口](docs/screenshots/settings.png) | ![PicView WE 特效窗口](docs/screenshots/effects.png) |

## 为什么有这个分支

PicView WE 保留了 PicView 的核心能力——快速浏览、标签页、图库、压缩包、元数据编辑、裁剪、特效、格式转换与批量处理——同时去掉了拖慢体验或增加杂乱的部分：

- **即时界面。** 没有图库动画或缩放动画，所有操作立即生效。
- **用固定行为代替开关。** 切换图像时缩放始终重置；滚轮以固定步长缩放；双击图像切换全屏；允许缩小到适配尺寸以下（最低 9%）。
- **精简设置。** 移除了独立的「缩放」和「鼠标」设置页、图像滚动模式、缩放动画/速度等选项、图库布局切换按钮、图库快捷按钮、图像优化（Optimize）操作以及内置的更新检查。
- **更朴素易懂的默认值与文案。** 首次启动为浅色主题、图库默认 Rows 布局、动态照片自动播放；重写了设置项标签，并更新了简体中文翻译。
- **以 Windows x64 为目标平台。** 仓库中仍保留可编译的 Linux 和 macOS 项目，但本分支不构建也不发布它们。

## 功能特性

- **原生性能。** 使用 Native AOT（裁剪、自包含）编译为原生可执行文件，无需安装 .NET 运行时。
- **标签页与窗口。** 在标签页中浏览多张图片，可在窗口间拖动标签页、在同一进程内打开多个窗口，并在启动时继续上次会话。
- **导航与排序。** 上一张/下一张、文件夹与压缩包导航、子目录、循环浏览、点击画面翻页、按目录记住文件顺序，以及可选的「跟随系统排序」（跟随已打开的 Windows 资源管理器窗口顺序）。未跟随时，按「日期」排序使用 EXIF 拍摄日期，没有则回退到创建时间。
- **图库。** 停靠或展开的图库，支持 Grid、Masonry 和 Rows 布局，可配置缩略图尺寸与拉伸模式，虚拟化流畅滚动，并带有针对超大文件夹的图库文件数上限。
- **查看工具。** 缩放与平移、可选的「缩放改变 AutoFit 窗口大小」、并排查看、图像对比（叠加、分割、闪烁、差异、同步，以及读取像素值的 Pixel Info）、动画 GIF/WebP/AVIF 播放（暂停、逐帧、调速）、动态照片播放、EXIF 自动旋转、可配置的图像背景。
- **编辑处理。** 可缩放并支持旋转/翻转的裁剪、特效（亮度、对比度、模糊、素描、色调分离、曝光过度、黑白、负片、老电影等）、缩放图像、格式转换、重命名、创建副本、删除与回收站处理，以及设为桌面壁纸或锁屏。
- **图像信息。** 读取 EXIF/XMP/IPTC 元数据和 GPS 坐标（可在地图打开）；在可行时原地编辑标签；查看或编辑 AI 生成元数据（PNG/JPEG/WebP 中 Automatic1111 风格的提示词，ComfyUI、NovelAI、InvokeAI 仅查看）。
- **压缩包与 SVG。** 打开 ZIP、7z、RAR、CBZ/CBR 等压缩包作为可浏览的图集。SVG 由 PicView 自己的解析器按矢量渲染，支持 Copy AXAML；不支持的 SVG 特性回退到 ImageMagick 位图。
- **批量工具。** 批量缩放，支持格式转换、压缩、质量和最多 7 种缩略图尺寸；打印与「另存为 PDF」。
- **个性化。** 在键位编辑器里查看并重新绑定快捷键，搜索全部设置，深色/浅色主题配多种强调色，支持 25 种界面语言。
- **文件历史与收藏夹。** 持久化文件历史并支持置顶条目、文件夹收藏夹（可绑定快捷键槽位）、以及启动菜单。

## 支持的格式

- **常见：** `.jpg` `.jpeg` `.jpe` `.png` `.bmp` `.gif` `.jfif` `.ico` `.webp` `.wbmp` `.avif` `.svg` `.svgz`
- **进阶：** `.psd` `.psb` `.tif` `.tiff` `.dds` `.tga` `.heic` `.heif` `.livp` `.hdr` `.xcf` `.jxl` `.jp2` `.qoi` `.thm` `.b64` `.fpx` `.pcd` `.flif` `.exr` `.pgm` `.ppm` `.cut` `.dib` `.emf` `.wmf` `.wpg` `.pcx` `.xbm` `.xpm`
- **RAW：** `.3fr` `.arw` `.cr2` `.cr3` `.crw` `.dcr` `.dng` `.erf` `.kdc` `.mdc` `.mef` `.mos` `.mrw` `.nef` `.nrw` `.orf` `.pef` `.raf` `.raw` `.rw2` `.srf` `.x3f`
- **压缩包：** `.zip` `.7zip` `.7z` `.rar` `.cbr` `.cb7` `.cbt` `.cbz` `.xz` `.bzip2` `.gzip` `.tar` `.wim` `.iso` `.cab`

## 安装

从本仓库的 **Releases** 页面下载最新版本：

- **安装版**（`PicViewWE-vX.Y.Z-win-x64.exe`）——安装 PicView WE、注册文件关联并附带卸载程序。
- **便携版文件夹 / 压缩包**（`PicViewWE-vX.Y.Z-win-x64`）——解压到任意位置，运行 `PicViewWE.exe` 即可。

系统要求：Windows 10 或 11，64 位。当前构建未做代码签名，首次运行时 Windows SmartScreen 可能会给出警告。

## 快速上手

- 从启动菜单、打开对话框、拖放、剪贴板或命令行参数打开图片、文件夹、压缩包或 URL。
- 使用方向键、鼠标滚轮或画面上的箭头浏览；按 `G` 展开图库。
- 按 `K` 查看并自定义快捷键，按 `F4` 打开设置。设置窗口带搜索框，可直接定位到任意设置项。
- 按 `C` 裁剪，按 `F2` 重命名，按 `B` 切换图像背景。右键点击图像可打开完整右键菜单。

所有快捷键都可以在键位窗口中修改。

## 设置与配置

PicView WE 把配置保存在 `UserSettings.json` 中，位置有两种：

- **Roaming（默认）：** `%APPDATA%\PicViewWE\Config`
- **Portable（便携）：** `PicViewWE.exe` 同级的 `Config` 文件夹（该目录可写时自动使用）。

可以在设置中切换 Roaming 与 Portable。收藏夹、文件历史和键位布局与设置保存在同一位置。语言文件位于 `Config\Languages`，无需重新编译即可编辑。

## 从源码构建

### 前置要求

- Windows 10/11 x64
- [.NET SDK 11](https://dotnet.microsoft.com/)（仓库中的 `src/global.json` 固定了 SDK 版本范围）
- Visual Studio C++ 生成工具（「使用 C++ 的桌面开发」），用于 Native AOT 链接
- [Inno Setup 6](https://jrsoftware.org/isinfo.php)，仅在需要制作安装包时使用

### 构建与运行

```powershell
# 构建解决方案/测试项目
dotnet build src/PicView.Tests/PicView.Tests.csproj

# 从源码运行
dotnet run --project src/PicView.Avalonia.Win32/PicView.Avalonia.Win32.csproj -c Release
```

### 发布自包含版本

```powershell
dotnet publish src/PicView.Avalonia.Win32/PicView.Avalonia.Win32.csproj `
  --configuration Release --runtime win-x64 --self-contained true `
  -p:PublishReadyToRun=true --output publish
```

输出目录包含 `PicViewWE.exe` 以及 `Config`、`Licenses` 和 `plugins`。如需用 Inno Setup 6 制作安装包，使用 ISCC 编译 `Build\install.iss` 并传入脚本需要的宏，例如：

```powershell
ISCC.exe Build\install.iss /DMyAppVersion=1.0.6 /DMyAppOutputDir=..\release `
  /DMyAppOutputName=PicViewWE-v1.0.6-win-x64 /DMyFileSource=..\release\PicViewWE-v1.0.6-win-x64 `
  /DLicenseFile=src\PicView.Core\Licenses\LICENSE.txt /DAppIcon=src\PicView.Avalonia.Win32\icon.ico
```

### 自动发布

推送到 `main` 或提交 Pull Request 时，GitHub Actions 会自动构建 Windows x64 版本并上传为工作流产物。推送 `v*` 标签（标签需与 `src/Directory.Build.props` 中的 `VersionPrefix` 一致，例如 `v1.0.6`）还会自动创建 GitHub Release，附带安装版 `.exe`、便携版 `.zip` 和 `SHA256SUMS.txt` 校验和：

```powershell
git tag v1.0.6
git push origin v1.0.6
```

## 测试

```powershell
# 运行全部测试
dotnet test src/PicView.Tests/PicView.Tests.csproj

# 在 Release 下运行输入分配测试（Debug 下会自动跳过）
dotnet test src/PicView.Tests/PicView.Tests.csproj -c Release `
  --filter "FullyQualifiedName~PicView.Tests.Input.InputAllocationTests"
```

测试套件使用 xUnit v3，并提供基于 Avalonia headless 的 UI 测试；测试约定与示例见 [agents.md](agents.md)。

## 项目结构

| 路径 | 说明 |
| --- | --- |
| `src/PicView.Core` | 平台无关的核心逻辑：导航、排序、缓存、保存、压缩包、元数据、设置。兼容 AOT。 |
| `src/PicView.Avalonia` | 共享的 Avalonia UI：视图、控件、主题、输入处理。 |
| `src/PicView.Avalonia.Win32` | Windows 应用入口及 Windows 专用 UI/服务。 |
| `src/PicView.Core.WindowsNT` | Windows 专用核心工具（Shell 集成、文件日期、资源管理器排序等）。 |
| `src/PicView.Avalonia.MacOS`、`src/PicView.Avalonia.Linux`、`src/PicView.Core.MacOS`、`src/PicView.Core.Linux` | 上游的跨平台项目，保持可编译，但本分支不发布也不测试。 |
| `src/PicView.Tests` | xUnit v3 测试项目。 |
| `src/PicView.Benchmarks` | BenchmarkDotNet 性能基准测试。 |
| `Build` | 打包脚本、Inno Setup 安装脚本和 FFmpeg 原生构建文件。 |
| `Native` | 用于动态照片播放的 FFmpeg 原生辅助源码。 |
| `docs/adr` | 架构决策记录（解释设计为何如此）。 |
| `docs/CodeStyle.md` | 编码约定。 |
| `GLOSSARY.md` | 代码与 ADR 使用的领域术语表。 |

## 参与贡献

欢迎提交 Issue 和 Pull Request。修改代码前请先阅读：

- [agents.md](agents.md) —— 构建、测试与开发指南，包括什么时候需要写 ADR。
- [docs/CodeStyle.md](docs/CodeStyle.md) —— 编码约定。
- [GLOSSARY.md](GLOSSARY.md) —— 项目领域词汇。
- [docs/adr](docs/adr/) —— 架构规则；遵循相关的记录，如与现有记录冲突请明确指出。

新功能或行为改动请保持本分支「直接、即时」的界面理念：能用固定行为解决就不要新增动画或设置项。如果是修复上游的 bug，请在 Pull Request 中注明。

## 致谢

- [PicView](https://github.com/Ruben2776/PicView)，作者 Ruben Hyldgaard Negendahl —— 本分支基于的原项目（5.3.1）。
- [Avalonia UI](https://github.com/AvaloniaUI/Avalonia) —— 跨平台 .NET UI 框架。
- [Magick.NET](https://github.com/dlemstra/Magick.NET) / [ImageMagick](https://imagemagick.org/) —— 图像解码、编码与处理。
- [SharpCompress](https://github.com/adamhathcock/sharpcompress) —— 压缩包读取。
- [R3](https://github.com/Cysharp/R3)、[ObservableCollections](https://github.com/Cysharp/ObservableCollections)、[ZLinq](https://github.com/Cysharp/ZLinq) 和 [ZString](https://github.com/Cysharp/ZString) —— 响应式与低分配工具库。
- [Ionicons](https://ionicons.com/) 和 [Lucide](https://lucide.dev/) —— 图标集。
- 所有持续维护 PicView 25 种语言的翻译者与贡献者。

## 许可证

PicView WE 采用 [GNU General Public License v3.0](LICENSE.txt) 许可，与原版 PicView 相同。你可以自由使用、研究、分享和修改；衍生作品必须继续使用 GPLv3，并保留版权与许可声明。
