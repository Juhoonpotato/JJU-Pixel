# JJU Pixel

**[⬇ Download for Windows · 下载 Windows 桌宠（ZIP）](https://github.com/Juhoonpotato/JJU-Pixel/releases/latest/download/JJU-Pixel-Windows.zip)**

Windows 10/11 (64-bit) · [All releases / 所有版本](https://github.com/Juhoonpotato/JJU-Pixel/releases)

Extract the ZIP and double-click `JJU-Pixel.exe`.  
解压后双击 `JJU-Pixel.exe` 即可运行。

[English](#english) · [简体中文](#简体中文)

A tiny pixel companion for your Windows desktop. He reads, makes beats, and scrunches up his eyebrows when the ramen is just right. 💙

一只住在 Windows 桌面角落的像素小人。摸摸头，他会眯眼笑。拖来一碗拉面，他会皱着眉头认真品尝。

![Reading, watching a movie, and making beats · 看书、看电影、制作 Beat](scenes.png)

[Watch the demo · 观看演示 · 39s · Silent / 无声](demo.mp4)

## English

### Getting started

JJU Pixel runs on 64-bit Windows 10 (22H2 recommended) and Windows 11. It needs .NET Framework 4.8 and Windows media components. It runs offline without installation or administrator access. The menus are in Chinese.

- **[Windows app · Releases](https://github.com/Juhoonpotato/JJU-Pixel/releases)** — Under **Assets**, look for `JJU-Pixel-Windows.zip`. Extract it to a writable folder and double-click `JJU-Pixel.exe`. If no app ZIP is listed yet, use the source instructions below.
- **If you have the source files**, extract the ZIP, open the folder containing `Mini.cs`, and double-click `build.cmd`. Once the build finishes, open `bin` and double-click `JJU-Pixel.exe`. The script uses the local Windows C# compiler and WinMetadata without downloading dependencies.

Look for Ju near the bottom-right corner of your desktop. To quit, right-click him and choose **退出陪伴版**.

### Spend time with Ju

| Try this | What happens |
| --- | --- |
| Hover for about 0.8 seconds | A menu appears with ramen, a plum drink, a phone, sleep, a smile, and a clothes hanger. |
| Pat his head, stroke his hair, or double-click | He closes his eyes and smiles. |
| Poke his cheek | His eyes turn into tiny squares. |
| Click a snack or drag it to his mouth | He takes a bite or a sip. Look out for that little frown! |
| Drag him or scroll the mouse wheel | Move him around or change his size. |
| Right-click and choose **互动与动作** | Pick an activity like reading, watching a movie, or making beats. |
| Turn on random activities | He may daydream, check his phone, or nap. Click to wake him up. |

### ju's wardrobe

![Five outfits](wardrobe.png)

Click the hanger, hover to try on an outfit, then click to save or press Esc to cancel. Choose from a hoodie, a gray suit, a track jacket, a newsboy cap with a sweater, or a cream collared shirt. Some activities have their own outfits. Ju changes back afterward.

### A January 3 surprise

To celebrate JUHOON’s birthday on January 3, I tucked three little surprises into JJU Pixel. If Ju happens to be keeping you company at one of these times, you’ll catch him making a moonlit wish at **01:03**, blowing out the candles at **13:03**, or celebrating in a party hat at **13:13** (your local time).

No need to stay up or leave your computer on just for this. Each moment lasts about 16 seconds, and you can see all three side by side at the end of the [demo](demo.mp4) anytime. 🎂

### Privacy and local files

**打字及媒体联动** (typing and media reactions) is off by default. When enabled, Ju can type along with you or react to music and videos. The app checks whether A–Z keys are pressed to estimate typing activity and asks Windows about media playback and media type. Detection depends on your player. Turning the option off stops these checks. The app also reads cursor position and system idle time for eye movement and rest. It does not record what you type or upload data.

The app saves your outfit number in `outfit.txt` and the last birthday event in `birthday.txt` next to the executable. These may not persist if the folder is read-only. Other settings reset on launch. The app includes no audio tracks.

### Local check

After building, run the [PowerShell check](#本地检查) from the project folder. The pet opens briefly and exits automatically. Exit code 0 means the check passed.

This is an independent fan project with no affiliation to the artist or his agency.

---

## 简体中文

### 运行

适用于 64 位 Windows 10（建议 22H2）和 Windows 11 桌面环境，需要 .NET Framework 4.8 及系统媒体组件。程序不需要联网、安装或管理员权限。

- **[Windows 成品包 · Releases](https://github.com/Juhoonpotato/JJU-Pixel/releases)**　在 **Assets** 下找到 `JJU-Pixel-Windows.zip`，解压到可写文件夹，双击 `JJU-Pixel.exe`。如暂无成品包，可按下方说明从源码构建。小人会出现在桌面右下方附近。右键选择「退出陪伴版」即可关闭。
- **从源码构建**　在解压后的项目根目录运行 build.cmd。编译成功后打开 bin 目录下的 JJU-Pixel.exe。脚本使用 Windows 本机的 C# 编译器和 WinMetadata，不下载依赖。

### 和他相处

| 操作 | 效果 |
| --- | --- |
| 悬停约 0.8 秒 | 展开半圆互动栏，依次是拉面、梅子饮料、手机、睡眠、微笑和衣柜 |
| 点头顶、轻抚头发或双击 | 闭眼浅笑 |
| 戳脸颊 | 变成小方眼 |
| 点食物，或把它拖到嘴边 | 投喂，尝到喜欢的味道会皱眉 |
| 按住拖动、滚动滚轮 | 拎起来移动、调整大小 |
| 右键打开「互动与动作」 | 看书、看电影、制作 Beat，或选择其他动作 |
| 开启随机日常动作 | 偶尔发呆、玩手机或休息。睡着时点一下可以叫醒 |

### 换装衣柜

![五套衣服](wardrobe.png)

点衣架，悬停试穿，点击保存，Esc 取消。五套衣服依次是连帽衫、灰西装、运动外套、报童帽针织衫和奶白翻领上衣。拎起、读书、看电影、做 Beat 等场景有固定造型，结束后恢复所选衣服。

### 1 月 3 日的惊喜

为了庆祝 JUHOON 的生日，我在 1 月 3 日藏了三个小彩蛋。那天，如果小 Ju 恰好在桌面上陪你，你就有机会看到他在 **01:03** 对着月亮许愿、**13:03** 吹蜡烛，或是 **13:13** 戴着派对帽庆祝生日。时间按你电脑的本地时间计算。

不用特意熬夜，也不用为了彩蛋一直开着电脑。每个小惊喜大约持续 16 秒，想一次看齐三个，随时都可以到[演示视频](demo.mp4)的最后 6.4 秒看看。🎂

### 隐私与本地文件

「打字及媒体联动」默认关闭。开启后，程序通过 Windows 检查 A–Z 键是否按下，用于估计打字活跃度，并查询系统媒体会话的播放状态和媒体类型。不会保存输入内容或上传数据。能否识别音乐与视频取决于播放器。关闭联动后会停止轮询。程序也会读取鼠标位置及系统空闲时长，用于视线跟随和休息动作。

衣服编号保存在程序旁的 outfit.txt，最近的生日触发时段记在 birthday.txt。目录不可写时可能无法跨重启记住这些选择。其他选项每次启动时恢复默认。应用不包含音轨。

### 本地检查

在项目根目录打开 PowerShell，运行下面的命令。测试会短暂打开桌宠，完成后自动退出。退出码 0 表示通过。

```powershell
$p = Start-Process .\bin\JJU-Pixel.exe -ArgumentList check -PassThru -Wait
$p.ExitCode
```

这是独立的粉丝创作，与艺人及其所属公司无隶属关系。
