<div align="center">
  <img src="DotHue.png" width="56" alt="点色图标">
  <h1>点色 · DotHue</h1>
  <p>Windows 桌面取色与截图工具。鼠标停在喜欢的颜色上，按 <kbd>F8</kbd> 就能复制色值。</p>
  <p><a href="https://github.com/bobostudioPro/dot-hue/releases/latest/download/DotHue.exe"><strong>下载 DotHue.exe</strong></a>　·　<a href="https://github.com/bobostudioPro/dot-hue/releases">版本记录</a>　·　<a href="https://github.com/bobostudioPro/dot-hue/issues">反馈问题</a></p>
  <img src="docs/main.png" width="400" alt="点色主窗口，显示薄荷绿色值、两种操作入口与最近使用的八个颜色">
</div>

## 从屏幕到剪贴板

下载单个 EXE，双击运行。打开网页、照片或设计稿，把鼠标移到目标位置，按 **F8**，再到编辑器里粘贴，例如 `#83F2CC`。需要其他格式时，点击主窗口的 RGB 或 HSL 行即可复制。

| 想做什么 | 全局快捷键 | 操作 |
| --- | --- | --- |
| 立即复制 HEX | **F8** | 读取鼠标下的像素，无需切换窗口 |
| 精确选择像素 | **Ctrl + Alt + C** | 冻结桌面，用方向键微调，单击或按 Enter 确认 |
| 截取一块画面 | **Ctrl + Alt + S** | 拖动框选，松开后可取色、复制图片或保存 PNG |

## 框选后再取色

比如你想保留一张海报，同时提取其中的配色。先框选海报，按 **Ctrl + S** 保存 PNG，或按 **Ctrl + C** 将选区作为图片复制。两项操作都会结束本次截图。

![区域截图，选区下方提供取色、复制图片、保存 PNG 和取消](docs/region.png)

如果还在挑颜色，先点工具栏的 **取色**。边框和遮罩会保留，放大镜显示指针周围的像素。此时按 **Esc** 或右键可以回到原选区。单击框内像素则复制 HEX 并结束截图。

![选区取色，放大镜显示像素网格和中心颜色](docs/pick.png)

*界面截图使用示例色板和图形。*

## 日常使用

- **最近使用**　自动保留最近 8 种颜色，点击色块即可再次复制。记录存放在 `%LOCALAPPDATA%\PrismPick\colors.txt`。
- **托盘常驻**　点击右上角减号或「收起到托盘」，全局快捷键仍可用。左键单击托盘图标恢复窗口，右键打开菜单。右上角 × 会退出程序。
- **快捷键占用**　若界面提示冲突，先退出其他占用相同组合键的程序，再重启点色。也可以直接点击窗口中的功能按钮。
- **截图范围**　读取当前桌面可见像素。受保护的视频、系统安全桌面等内容可能无法捕获。

## 从源码构建

使用 64 位 Windows 和 .NET Framework 4.x 自带的 C# 编译器。在仓库根目录打开 PowerShell，运行以下命令。

```powershell
.\build.ps1
.\DotHue.exe
```

主程序使用 C#、Windows Forms 和 GDI+，无需安装 NuGet 包。构建脚本将图标与 Logo 嵌入单文件程序。编译好的 EXE 由 [Releases](https://github.com/bobostudioPro/dot-hue/releases) 分发。
