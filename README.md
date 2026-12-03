# StudyBell 学习铃

[中文](#中文) · [English](#english)

> 你想学习，但拿起手机后二十分钟就消失了。  
> **StudyBell 会注意到你离开电脑，并用一句“你该学习了”把你叫回来。**

![Windows](https://img.shields.io/badge/platform-Windows-0f172a)
![.NET](https://img.shields.io/badge/.NET-9-67e0a3)
![Privacy](https://img.shields.io/badge/tracking-local--only-67e0a3)
![License](https://img.shields.io/badge/license-MIT-blue)

![StudyBell 主界面](docs/studyybell-window.png)

## 为什么需要 StudyBell？

普通番茄钟只会倒计时。真正让人中断学习的，是“本来只想看一眼手机，结果二十分钟不见了”。

StudyBell 在预定的学习期间持续观察电脑是否还在被使用。连续一段时间没有键盘或鼠标操作时，它会播放中文语音闹铃；你回到电脑后，闹铃自动停止。

它还可以把**普通通知**发送到 iPhone。当 iPhone 和 Apple Watch 正常同步通知时，手表也会显示提示并震动。

## 核心体验

- **只监督真正危险的时间**：连续未操作达到阈值才提醒。
- **电脑端离线可用**：不依赖手机、网络或远程服务。
- **回到电脑即停止**：移动鼠标或按键后自动结束闹铃。
- **支持每日学习时段**：到点自动开始，不需要每天手动设置。
- **iPhone 与 Apple Watch 可选提醒**：通过 ntfy 发送普通通知。
- **隐私优先**：不读取聊天、屏幕或键盘内容，只统计空闲时长和学习记录。

## 立即试用

当前版本是 Windows MVP，需要 Windows 10/11 和 .NET 9 Desktop Runtime。

```powershell
dotnet run --project StudyBell.csproj
```

或者构建可执行程序：

```powershell
.\scripts\build.ps1
```

首次试用建议：

1. 点击 **演示闹铃**，立即检查中文语音和提醒界面。
2. 设置 1 分钟空闲阈值，开始一场短时间专注。
3. 暂时不操作电脑，观察本地闹铃是否触发。
4. 恢复正常版本前，将阈值改回 15 分钟。

## iPhone 与 Apple Watch

1. 在 iPhone 安装开源客户端 **ntfy**。
2. 在 StudyBell 点击 **生成频道**，再点击 **复制**。
3. 在 ntfy 中订阅这个随机频道并允许通知。
4. 勾选 **同时发送到手机**，点击 **发送测试**。

手机提醒是**尽力送达的普通通知**。StudyBell 不会、也无法保证：

- 在 iPhone 静音模式下强制响铃；
- 绕过专注模式或勿扰模式；
- 在手机断网时立即送达；
- 在 Apple Watch 禁用通知时强制震动。

电脑本地语音始终是主提醒，手机只是增强渠道。

## 开发和测试

```powershell
dotnet build StudyBell.csproj -c Release
dotnet run --project tests/StudyBell.Tests/StudyBell.Tests.csproj -c Release
```

发布 Windows 可执行程序：

```powershell
dotnet publish StudyBell.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=false -o dist
```

## 数据与隐私

配置和统计保存在：

```text
%APPDATA%\StudyBell
```

StudyBell 不记录聊天内容、网页内容、屏幕画面或键盘输入。只有在主动启用手机通知后，程序才会把提醒文字发送到你配置的 ntfy 服务器。

## 已知限制

- 当前只支持 Windows 桌面端。
- 系统空闲时间无法区分“看纸质书”和“玩手机”。
- 学习期间应避免电脑睡眠，否则本地监测会暂停。
- 第一版不包含网站屏蔽、摄像头识别或自定义 watchOS App。

## 路线图

- [x] Windows 系统级空闲检测
- [x] 离线中文语音闹铃
- [x] 每日学习时段
- [x] iPhone 普通通知
- [x] 本地学习统计
- [x] Windows 可执行程序构建
- [ ] 分级提醒与休息计划
- [ ] 自建推送服务支持
- [ ] 自定义 iPhone / Apple Watch 伴侣 App

## 贡献

欢迎提交 issue 和 pull request。请先阅读 [CONTRIBUTING.md](CONTRIBUTING.md)。尊重用户设备设置、不制造虚假送达承诺，是本项目的产品底线。

## License

[MIT](LICENSE)

---

# English

## StudyBell — your desk calls you back to focus

You sit down to study, pick up your phone, and disappear for twenty minutes. **StudyBell notices that your computer has been idle and calls you back with a spoken reminder.**

StudyBell is a lightweight, open-source, privacy-first focus companion for Windows. It does not read conversations or log keystrokes. It watches one signal: system-wide keyboard and mouse idle time during a focus session.

It can also send a standard notification to an iPhone. When notifications are mirrored to a paired Apple Watch, the reminder may appear as a gentle haptic—provided the device and notification settings allow it.

## Why StudyBell?

- **More than a Pomodoro timer:** it notices when you drift away mid-session.
- **Quiet by default:** it only interrupts after a configurable inactivity period.
- **Offline-first computer alarm:** the local spoken reminder does not depend on a phone or the internet.
- **Privacy-first:** no screen capture, key logging, or conversation content.
- **A clear return path:** keyboard or mouse activity immediately dismisses the alarm.

## Run

Windows 10/11 and .NET 9 Desktop Runtime are required.

```powershell
dotnet run --project StudyBell.csproj
```

Build the Windows executable:

```powershell
.\scripts\build.ps1
```

For a quick test, click **演示闹铃** to hear the spoken reminder immediately, or set the idle threshold to one minute and start a short focus session.

## iPhone and Apple Watch

1. Install the open-source **ntfy** client on iPhone.
2. Click **生成频道** in StudyBell, then **复制**.
3. Subscribe to that random topic in ntfy and enable notifications.
4. Enable **同时发送到手机** and click **发送测试**.

Phone delivery is best-effort. StudyBell does not force sound in silent mode, bypass Focus or Do Not Disturb, guarantee immediate delivery while offline, or force an Apple Watch haptic when notifications are disabled.

## Development

```powershell
dotnet build StudyBell.csproj -c Release
dotnet run --project tests/StudyBell.Tests/StudyBell.Tests.csproj -c Release
```

## Privacy

Configuration and statistics live under `%APPDATA%\StudyBell`. The app stores only focus timing and interruption counts. If phone notifications are enabled, alert text is sent to the ntfy server you configured.

## Limitations

The MVP targets Windows. Idle time cannot distinguish reading a physical book from playing on a phone. Phone delivery depends on network access and operating-system notification settings.

## Contributing

Issues and pull requests are welcome. Read [CONTRIBUTING.md](CONTRIBUTING.md) before contributing.

## License

[MIT](LICENSE)
