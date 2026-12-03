using System.Diagnostics;
using System.Globalization;

namespace StudyBell;

public sealed class MainForm : Form
{
    private static readonly Color Background = Color.FromArgb(12, 17, 27);
    private static readonly Color Card = Color.FromArgb(21, 28, 41);
    private static readonly Color CardAlt = Color.FromArgb(27, 36, 51);
    private static readonly Color TextColor = Color.FromArgb(245, 247, 251);
    private static readonly Color Muted = Color.FromArgb(151, 163, 182);
    private static readonly Color Accent = Color.FromArgb(103, 224, 163);
    private static readonly Color AccentDark = Color.FromArgb(22, 73, 54);
    private static readonly Color Warning = Color.FromArgb(255, 140, 130);
    private static readonly Color Border = Color.FromArgb(39, 51, 72);
    private static readonly Font UiFont = new("Microsoft YaHei UI", 9F);
    private static readonly Font TitleFont = new("Microsoft YaHei UI", 13F, FontStyle.Bold);
    private static readonly Font TimerFont = new("Segoe UI", 28F, FontStyle.Bold);

    private readonly AppConfig _config;
    private readonly StatsStore _stats = new();
    private readonly VoiceAlarm _voice = new();
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 1000 };
    private readonly System.Windows.Forms.Timer _alarmSpeechTimer = new() { Interval = 20000 };

    private Label _statusLabel = null!;
    private Label _sourceLabel = null!;
    private Label _timerLabel = null!;
    private Label _idleLabel = null!;
    private ProgressBar _progress = null!;
    private Button _startButton = null!;
    private Button _stopButton = null!;
    private NumericUpDown _durationInput = null!;
    private CheckBox _scheduleEnabled = null!;
    private MaskedTextBox _scheduleStart = null!;
    private MaskedTextBox _scheduleEnd = null!;
    private NumericUpDown _idleInput = null!;
    private TextBox _phraseInput = null!;
    private ComboBox _voiceInput = null!;
    private CheckBox _phoneEnabled = null!;
    private TextBox _topicInput = null!;
    private Label _phoneStatus = null!;
    private Label _statMinutes = null!;
    private Label _statSessions = null!;
    private Label _statInterruptions = null!;
    private Label _activityLog = null!;

    private DateTime? _sessionStartedAt;
    private DateTime? _sessionDeadline;
    private string _sessionSource = "手动";
    private int _interruptions;
    private bool _alarmActive;
    private bool _lastIdleEpisode;
    private DateTime _demoAlarmUntil = DateTime.MinValue;
    private DateOnly? _scheduleSuppressedDate;
    private AlarmForm? _alarmForm;

    public MainForm()
    {
        _config = AppConfig.Load();
        Text = "StudyBell · 学习铃";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1180, 860);
        MinimumSize = new Size(1080, 780);
        BackColor = Background;
        ForeColor = TextColor;
        Font = UiFont;
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        FormClosing += OnFormClosing;

        BuildUi();
        RefreshStats();
        _timer.Tick += OnTimerTick;
        _alarmSpeechTimer.Tick += (_, _) =>
        {
            if (_alarmActive)
                _voice.Speak(_config.AlarmPhrase, _config.VoiceName);
        };
        _timer.Start();
    }

    private void BuildUi()
    {
        var shell = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Background,
            Padding = new Padding(28, 20, 28, 22),
            ColumnCount = 2,
            RowCount = 2,
        };
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        shell.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(shell);

        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Background,
            ColumnCount = 3,
            RowCount = 1,
            Margin = new Padding(0),
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.Controls.Add(new Label
        {
            Text = "STUDYBELL",
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 5, 10, 0),
            ForeColor = Accent,
            Font = new Font("Segoe UI Semibold", 11F),
        }, 0, 0);
        header.Controls.Add(new Label
        {
            Text = "学习铃",
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 8, 24, 0),
            ForeColor = TextColor,
            Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold),
        }, 1, 0);
        header.Controls.Add(new Label
        {
            Text = "只在你走神时出现",
            AutoSize = true,
            Anchor = AnchorStyles.Right,
            Margin = new Padding(0, 8, 0, 0),
            ForeColor = Muted,
            Font = UiFont,
        }, 2, 0);
        shell.Controls.Add(header, 0, 0);
        shell.SetColumnSpan(header, 2);

        var left = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Background,
            Padding = new Padding(0, 0, 7, 0),
            ColumnCount = 1,
            RowCount = 3,
        };
        left.RowStyles.Add(new RowStyle(SizeType.Absolute, 285));
        left.RowStyles.Add(new RowStyle(SizeType.Absolute, 145));
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        shell.Controls.Add(left, 0, 1);

        var right = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Background,
            Padding = new Padding(7, 0, 0, 0),
            ColumnCount = 1,
            RowCount = 3,
        };
        right.RowStyles.Add(new RowStyle(SizeType.Absolute, 320));
        right.RowStyles.Add(new RowStyle(SizeType.Absolute, 190));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        shell.Controls.Add(right, 1, 1);

        var (focusCard, focusBody) = CreateCard(
            "当前学习",
            "电脑保持运行，StudyBell 会替你看着学习节奏。");
        left.Controls.Add(focusCard, 0, 0);
        BuildFocusBody(focusBody);

        var (scheduleCard, scheduleBody) = CreateCard(
            "每日学习时段",
            "到了设定时间自动开始，不需要每天重新设置。");
        left.Controls.Add(scheduleCard, 0, 1);
        BuildScheduleBody(scheduleBody);

        var (reminderCard, reminderBody) = CreateCard(
            "电脑本地闹铃",
            "只记录系统空闲时长，不读取聊天内容或键盘输入。");
        left.Controls.Add(reminderCard, 0, 2);
        BuildReminderBody(reminderBody);

        var (phoneCard, phoneBody) = CreateCard(
            "iPhone / Apple Watch",
            "普通通知，仅在网络和系统设置允许时送达。");
        right.Controls.Add(phoneCard, 0, 0);
        BuildPhoneBody(phoneBody);

        var (statsCard, statsBody) = CreateCard(
            "本周节奏",
            "数据只保存在这台电脑上。");
        right.Controls.Add(statsCard, 0, 1);
        BuildStatsBody(statsBody);

        var tips = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = CardAlt,
            Padding = new Padding(18, 14, 18, 14),
            Margin = new Padding(0),
        };
        right.Controls.Add(tips, 0, 2);
        tips.Controls.Add(new Label
        {
            Text = "使用建议",
            Dock = DockStyle.Top,
            Height = 30,
            ForeColor = TextColor,
            Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold),
        });
        _activityLog = new Label
        {
            Text = "① 先点击“开始专注”\n② 15 分钟不操作电脑后触发闹铃\n③ 回到电脑后闹铃自动停止",
            Dock = DockStyle.Top,
            Height = 82,
            ForeColor = Muted,
            Font = UiFont,
        };
        tips.Controls.Add(_activityLog);
        var folderButton = MakeButton("打开本地数据文件夹", Card);
        folderButton.Dock = DockStyle.Bottom;
        folderButton.Click += (_, _) =>
        {
            Directory.CreateDirectory(AppConfig.DataDirectory);
            Process.Start(new ProcessStartInfo
            {
                FileName = AppConfig.DataDirectory,
                UseShellExecute = true,
            });
        };
        tips.Controls.Add(folderButton);
    }

    private (Panel Card, Panel Body) CreateCard(string title, string subtitle)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Card,
            Margin = new Padding(0, 0, 0, 14),
            Padding = new Padding(22, 16, 22, 16),
        };
        card.Paint += (_, eventArgs) =>
        {
            using var pen = new Pen(Border);
            eventArgs.Graphics.DrawRectangle(
                pen, 0, 0, card.ClientSize.Width - 1, card.ClientSize.Height - 1);
        };
        var titleLabel = new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 31,
            ForeColor = TextColor,
            Font = TitleFont,
        };
        var subtitleLabel = new Label
        {
            Text = subtitle,
            Dock = DockStyle.Top,
            Height = 30,
            ForeColor = Muted,
            Font = new Font("Microsoft YaHei UI", 8.5F),
        };
        var body = new Panel { Dock = DockStyle.Fill, BackColor = Card };
        card.Controls.Add(body);
        card.Controls.Add(subtitleLabel);
        card.Controls.Add(titleLabel);
        return (card, body);
    }

    private void BuildFocusBody(Panel body)
    {
        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Card,
        };
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        body.Controls.Add(grid);

        var statusRow = new Panel { Dock = DockStyle.Fill, BackColor = Card };
        _statusLabel = new Label
        {
            Text = "准备开始",
            AutoSize = true,
            BackColor = CardAlt,
            ForeColor = Muted,
            Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold),
            Padding = new Padding(12, 6, 12, 6),
            Location = new Point(0, 4),
        };
        _sourceLabel = new Label
        {
            Text = "",
            AutoSize = true,
            ForeColor = Muted,
            Font = UiFont,
            Location = new Point(120, 12),
        };
        statusRow.Controls.Add(_statusLabel);
        statusRow.Controls.Add(_sourceLabel);
        grid.Controls.Add(statusRow, 0, 0);

        var timeRow = new Panel { Dock = DockStyle.Fill, BackColor = Card };
        _timerLabel = new Label
        {
            Text = $"{_config.DurationMinutes:00}:00",
            AutoSize = true,
            ForeColor = TextColor,
            Font = TimerFont,
            Location = new Point(0, 0),
        };
        _idleLabel = new Label
        {
            Text = "当前未操作：--",
            AutoSize = true,
            ForeColor = Muted,
            Font = UiFont,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
        };
        timeRow.Controls.Add(_timerLabel);
        timeRow.Controls.Add(_idleLabel);
        timeRow.Resize += (_, _) =>
            _idleLabel.Location = new Point(
                Math.Max(200, timeRow.ClientSize.Width - _idleLabel.Width),
                18);
        grid.Controls.Add(timeRow, 0, 1);

        _progress = new ProgressBar
        {
            Dock = DockStyle.Fill,
            Minimum = 0,
            Maximum = 100,
            Value = 0,
            Margin = new Padding(0, 2, 0, 8),
        };
        grid.Controls.Add(_progress, 0, 2);

        var controls = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Card,
            Padding = new Padding(0, 4, 0, 0),
        };
        controls.Controls.Add(new Label
        {
            Text = "本次时长",
            AutoSize = true,
            ForeColor = Muted,
            Margin = new Padding(0, 9, 8, 0),
        });
        _durationInput = new NoSpinnerNumericUpDown
        {
            Minimum = 1,
            Maximum = 480,
            Value = _config.DurationMinutes,
            Width = 78,
            BackColor = CardAlt,
            ForeColor = TextColor,
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(0, 4, 6, 0),
        };
        controls.Controls.Add(_durationInput);
        controls.Controls.Add(new Label
        {
            Text = "分钟",
            AutoSize = true,
            ForeColor = Muted,
            Margin = new Padding(0, 9, 12, 0),
        });
        _stopButton = MakeButton("结束", CardAlt);
        _stopButton.Enabled = false;
        _stopButton.Click += (_, _) => StopFocus(completed: false);
        controls.Controls.Add(_stopButton);
        _startButton = MakeButton("开始专注", Accent, Color.FromArgb(8, 19, 14));
        _startButton.Click += (_, _) => StartFocus();
        controls.Controls.Add(_startButton);
        grid.Controls.Add(controls, 0, 3);
    }

    private void BuildScheduleBody(Panel body)
    {
        var row = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Card,
            Padding = new Padding(0, 5, 0, 0),
        };
        _scheduleEnabled = new CheckBox
        {
            Text = "启用",
            AutoSize = true,
            Checked = _config.ScheduleEnabled,
            ForeColor = TextColor,
            BackColor = Card,
            Margin = new Padding(0, 8, 14, 0),
        };
        _scheduleStart = MakeTimeTextBox(_config.ScheduleStart);
        _scheduleEnd = MakeTimeTextBox(_config.ScheduleEnd);
        row.Controls.Add(_scheduleEnabled);
        row.Controls.Add(_scheduleStart);
        row.Controls.Add(new Label
        {
            Text = "至",
            AutoSize = true,
            ForeColor = Muted,
            Margin = new Padding(6, 10, 6, 0),
        });
        row.Controls.Add(_scheduleEnd);
        var save = MakeButton("保存", CardAlt);
        save.Margin = new Padding(12, 4, 0, 0);
        save.Click += (_, _) => TrySaveConfig();
        row.Controls.Add(save);
        body.Controls.Add(row);
    }

    private void BuildReminderBody(Panel body)
    {
        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Card,
        };
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        body.Controls.Add(grid);

        var threshold = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Card,
        };
        threshold.Controls.Add(new Label
        {
            Text = "连续未操作",
            AutoSize = true,
            ForeColor = TextColor,
            Margin = new Padding(0, 9, 8, 0),
        });
        _idleInput = new NoSpinnerNumericUpDown
        {
            Minimum = 1,
            Maximum = 120,
            Value = _config.IdleMinutes,
            Width = 78,
            BackColor = CardAlt,
            ForeColor = TextColor,
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(0, 4, 6, 0),
        };
        threshold.Controls.Add(_idleInput);
        threshold.Controls.Add(new Label
        {
            Text = "分钟",
            AutoSize = true,
            ForeColor = Muted,
            Margin = new Padding(0, 9, 16, 0),
        });
        var preview = MakeButton("试听语音", CardAlt);
        preview.Click += (_, _) => _voice.Speak(
            string.IsNullOrWhiteSpace(_phraseInput.Text)
                ? "你该学习了"
                : _phraseInput.Text,
            _voiceInput.SelectedItem?.ToString() ?? _config.VoiceName);
        threshold.Controls.Add(preview);
        var demo = MakeButton("演示闹铃", CardAlt);
        demo.Click += (_, _) => TriggerAlarm(demo: true);
        threshold.Controls.Add(demo);
        grid.Controls.Add(threshold, 0, 0);

        _phraseInput = MakeTextBox(_config.AlarmPhrase);
        _phraseInput.Dock = DockStyle.Fill;
        _phraseInput.Margin = new Padding(0, 4, 0, 10);
        grid.Controls.Add(_phraseInput, 0, 1);

        var voiceRow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Card,
        };
        voiceRow.Controls.Add(new Label
        {
            Text = "中文声音",
            AutoSize = true,
            ForeColor = Muted,
            Margin = new Padding(0, 7, 8, 0),
        });
        _voiceInput = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 190,
            BackColor = CardAlt,
            ForeColor = TextColor,
            FlatStyle = FlatStyle.Flat,
            Margin = new Padding(0, 4, 12, 0),
        };
        _voiceInput.Items.AddRange(
        [
            "Microsoft Huihui",
            "Microsoft Yaoyao",
            "Microsoft Kangkang",
        ]);
        if (!_voiceInput.Items.Contains(_config.VoiceName))
            _voiceInput.Items.Add(_config.VoiceName);
        _voiceInput.SelectedItem = _config.VoiceName;
        voiceRow.Controls.Add(_voiceInput);
        var save = MakeButton("保存设置", AccentDark, Accent);
        save.Click += (_, _) => TrySaveConfig();
        voiceRow.Controls.Add(save);
        grid.Controls.Add(voiceRow, 0, 2);
    }

    private void BuildPhoneBody(Panel body)
    {
        var stack = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Card,
        };
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        stack.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        body.Controls.Add(stack);

        _phoneEnabled = new CheckBox
        {
            Text = "同时发送到手机",
            AutoSize = true,
            Checked = _config.PhoneEnabled,
            ForeColor = TextColor,
            BackColor = Card,
            Margin = new Padding(0, 4, 0, 0),
        };
        stack.Controls.Add(_phoneEnabled, 0, 0);

        _topicInput = MakeTextBox(_config.NtfyTopic);
        _topicInput.Dock = DockStyle.Fill;
        _topicInput.Margin = new Padding(0, 3, 0, 8);
        stack.Controls.Add(_topicInput, 0, 1);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Card,
        };
        var generate = MakeButton("生成频道", CardAlt);
        generate.Click += (_, _) =>
        {
            _topicInput.Text = AppConfig.NewNotificationTopic();
            TrySaveConfig();
            _phoneStatus.Text = "新频道已生成。请在 ntfy App 中订阅。";
        };
        var copy = MakeButton("复制", CardAlt);
        copy.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(_topicInput.Text))
            {
                _topicInput.Text = AppConfig.NewNotificationTopic();
                TrySaveConfig();
            }
            Clipboard.SetText(_topicInput.Text);
            _phoneStatus.Text = "频道已复制。";
        };
        var test = MakeButton("发送测试", CardAlt);
        test.Click += async (_, _) => await TestPhoneAsync();
        actions.Controls.Add(generate);
        actions.Controls.Add(copy);
        actions.Controls.Add(test);
        stack.Controls.Add(actions, 0, 2);

        _phoneStatus = new Label
        {
            Text = "在 iPhone 的 ntfy App 中订阅此频道即可。手机通知是尽力送达的普通通知。",
            Dock = DockStyle.Fill,
            ForeColor = Muted,
            Font = new Font("Microsoft YaHei UI", 8F),
        };
        stack.Controls.Add(_phoneStatus, 0, 3);
    }

    private void BuildStatsBody(Panel body)
    {
        var row = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            BackColor = Card,
        };
        for (var index = 0; index < 3; index++)
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        (_statMinutes, var minutesCard) = MakeStat("学习分钟");
        (_statSessions, var sessionsCard) = MakeStat("完成场次");
        (_statInterruptions, var interruptionsCard) = MakeStat("走神提醒");
        row.Controls.Add(minutesCard, 0, 0);
        row.Controls.Add(sessionsCard, 1, 0);
        row.Controls.Add(interruptionsCard, 2, 0);
        body.Controls.Add(row);
    }

    private (Label Number, Panel Card) MakeStat(string caption)
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Card };
        var number = new Label
        {
            Text = "0",
            Dock = DockStyle.Top,
            Height = 52,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = TextColor,
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
        };
        panel.Controls.Add(new Label
        {
            Text = caption,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopCenter,
            ForeColor = Muted,
            Font = new Font("Microsoft YaHei UI", 8F),
        });
        panel.Controls.Add(number);
        return (number, panel);
    }

    private MaskedTextBox MakeTimeTextBox(string value)
    {
        return new MaskedTextBox
        {
            Mask = "00:00",
            Text = value,
            Width = 82,
            BackColor = CardAlt,
            ForeColor = TextColor,
            BorderStyle = BorderStyle.FixedSingle,
            Font = UiFont,
            TextAlign = HorizontalAlignment.Center,
            InsertKeyMode = InsertKeyMode.Overwrite,
            Margin = new Padding(0, 5, 0, 0),
        };
    }

    private TextBox MakeTextBox(string text) => new()
    {
        Text = text,
        BackColor = CardAlt,
        ForeColor = TextColor,
        BorderStyle = BorderStyle.FixedSingle,
        Font = UiFont,
    };

    private Button MakeButton(
        string text,
        Color backColor,
        Color? foreColor = null)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            FlatStyle = FlatStyle.Flat,
            BackColor = backColor,
            ForeColor = foreColor ?? TextColor,
            Font = UiFont,
            Padding = new Padding(8, 4, 8, 4),
            Margin = new Padding(4),
        };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }

    private bool TrySaveConfig()
    {
        try
        {
            _config.DurationMinutes = (int)_durationInput.Value;
            _config.IdleMinutes = (int)_idleInput.Value;
            _config.AlarmPhrase = _phraseInput.Text.Trim();
            _config.VoiceName = _voiceInput.SelectedItem?.ToString()
                ?? "Microsoft Huihui";
            _config.PhoneEnabled = _phoneEnabled.Checked;
            _config.NtfyTopic = _topicInput.Text.Trim();
            _config.ScheduleEnabled = _scheduleEnabled.Checked;
            _config.ScheduleStart = _scheduleStart.Text;
            _config.ScheduleEnd = _scheduleEnd.Text;
            _config.Validate();
            _config.Save();
            return true;
        }
        catch (Exception ex) when (ex is ArgumentException or IOException)
        {
            MessageBox.Show(
                this,
                ex.Message,
                "设置无法保存",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }
    }

    private void StartFocus(string source = "手动")
    {
        if (_sessionStartedAt is not null || !TrySaveConfig())
            return;
        var now = DateTime.Now;
        var deadline = now.AddMinutes(_config.DurationMinutes);
        if (source == "计划")
        {
            var endTime = ScheduleHelper.ParseClock(_scheduleEnd.Text);
            var end = DateTime.Today.Add(endTime.ToTimeSpan());
            if (end <= now)
                end = end.AddDays(1);
            if (end < deadline)
                deadline = end;
        }

        _sessionStartedAt = now;
        _sessionDeadline = deadline;
        _sessionSource = source;
        _interruptions = 0;
        _lastIdleEpisode = false;
        _statusLabel.Text = "专注中";
        _statusLabel.BackColor = AccentDark;
        _statusLabel.ForeColor = Accent;
        _sourceLabel.Text = $"{source} · 离开电脑时会提醒";
        _startButton.Enabled = false;
        _stopButton.Enabled = true;
        UpdateTimerUi();
    }

    private void StopFocus(bool completed)
    {
        if (_sessionStartedAt is null)
            return;
        var endedAt = DateTime.Now;
        if (_sessionSource == "计划")
            _scheduleSuppressedDate = DateOnly.FromDateTime(endedAt);
        _stats.AddSession(
            _sessionStartedAt.Value,
            endedAt,
            _interruptions,
            completed,
            _sessionSource);
        DismissAlarm();
        _sessionStartedAt = null;
        _sessionDeadline = null;
        _sessionSource = "手动";
        _statusLabel.Text = completed ? "本场完成" : "已结束";
        _statusLabel.BackColor = completed ? AccentDark : CardAlt;
        _statusLabel.ForeColor = completed ? Accent : Muted;
        _sourceLabel.Text = "准备下一次学习";
        _timerLabel.Text = $"{_config.DurationMinutes:00}:00";
        _progress.Value = completed ? 100 : 0;
        _startButton.Enabled = true;
        _stopButton.Enabled = false;
        RefreshStats();
    }

    private void UpdateTimerUi()
    {
        if (_sessionStartedAt is null || _sessionDeadline is null)
        {
            _timerLabel.Text = $"{_config.DurationMinutes:00}:00";
            return;
        }
        var remaining = Math.Max(0, (_sessionDeadline.Value - DateTime.Now).TotalSeconds);
        _timerLabel.Text = TimeSpan.FromSeconds(remaining).ToString(@"mm\:ss");
        var total = Math.Max(1, (_sessionDeadline.Value - _sessionStartedAt.Value).TotalSeconds);
        _progress.Value = Math.Clamp(
            (int)Math.Round((1 - remaining / total) * 100), 0, 100);
    }

    private void OnTimerTick(object? sender, EventArgs eventArgs)
    {
        try
        {
            var idleSeconds = IdleDetector.Seconds();
            var now = DateTime.Now;
            if (_config.ScheduleEnabled && _sessionStartedAt is null && _scheduleSuppressedDate != DateOnly.FromDateTime(now))
            {
                if (ScheduleHelper.IsWithin(
                    TimeOnly.FromDateTime(now),
                    _config.ScheduleStart,
                    _config.ScheduleEnd))
                    StartFocus("计划");
            }

            if (_sessionStartedAt is not null && _sessionDeadline is not null)
            {
                UpdateTimerUi();
                if (now >= _sessionDeadline)
                {
                    StopFocus(completed: true);
                }
                else
                {
                    var idleEpisode = idleSeconds >= _config.IdleMinutes * 60d;
                    if (idleEpisode && !_lastIdleEpisode)
                        TriggerAlarm();
                    _lastIdleEpisode = idleEpisode;
                }
            }
            if (_alarmActive && idleSeconds < 2 && now >= _demoAlarmUntil)
                DismissAlarm();

            _idleLabel.Text = _sessionStartedAt is null
                ? $"当前未操作：{TimeSpan.FromSeconds(idleSeconds):mm\\:ss}"
                : $"未操作 {TimeSpan.FromSeconds(idleSeconds):mm\\:ss} / 限制 {_config.IdleMinutes:00}:00";
        }
        catch (Exception ex)
        {
            _idleLabel.Text = $"监测异常：{ex.Message}";
        }
    }

    private void TriggerAlarm(bool demo = false)
    {
        if (_alarmActive)
            return;
        _alarmActive = true;
        if (!demo)
            _interruptions++;
        _demoAlarmUntil = demo ? DateTime.Now.AddSeconds(12) : DateTime.MinValue;
        System.Media.SystemSounds.Exclamation.Play();
        _voice.Speak(_config.AlarmPhrase, _config.VoiceName);
        _alarmSpeechTimer.Start();
        _activityLog.Text =
            $"检测到连续 {_config.IdleMinutes} 分钟未操作电脑。\n回到电脑后，闹铃会自动停止。";
        _alarmForm = new AlarmForm(_config.IdleMinutes, DismissAlarm);
        _alarmForm.Show(this);
        if (!demo && _config.PhoneEnabled && !string.IsNullOrWhiteSpace(_config.NtfyTopic))
        {
            _ = SendPhoneAlertAsync(
                $"已经连续 {_config.IdleMinutes} 分钟没有操作电脑。回到电脑前继续学习吧。");
        }
    }

    private void DismissAlarm()
    {
        if (!_alarmActive && _alarmForm is null)
            return;
        _alarmActive = false;
        _demoAlarmUntil = DateTime.MinValue;
        _alarmSpeechTimer.Stop();
        _voice.Stop();
        if (_alarmForm is not null)
        {
            _alarmForm.Close();
            _alarmForm.Dispose();
            _alarmForm = null;
        }
        _activityLog.Text = "欢迎回来。\n本次闹铃已停止。";
    }

    private async Task TestPhoneAsync()
    {
        if (!TrySaveConfig())
            return;
        if (string.IsNullOrWhiteSpace(_config.NtfyTopic))
        {
            _phoneStatus.Text = "请先点击“生成频道”。";
            return;
        }
        _phoneStatus.Text = "正在发送测试通知…";
        var result = await NtfyNotifier.SendAsync(
            _config.NtfyServer,
            _config.NtfyTopic,
            "这是一条 StudyBell 测试通知。你的电脑和手机通知链路已准备好。");
        _phoneStatus.Text = result.Message;
        _phoneStatus.ForeColor = result.Success ? Accent : Warning;
    }

    private async Task SendPhoneAlertAsync(string message)
    {
        var result = await NtfyNotifier.SendAsync(
            _config.NtfyServer,
            _config.NtfyTopic,
            message);
        if (!IsDisposed)
        {
            _phoneStatus.Text = result.Message;
            _phoneStatus.ForeColor = result.Success ? Accent : Warning;
        }
    }

    private void RefreshStats()
    {
        var (minutes, sessions, interruptions) = _stats.WeeklySummary();
        _statMinutes.Text = minutes.ToString(CultureInfo.InvariantCulture);
        _statSessions.Text = sessions.ToString(CultureInfo.InvariantCulture);
        _statInterruptions.Text = interruptions.ToString(CultureInfo.InvariantCulture);
    }

    private void OnFormClosing(object? sender, FormClosingEventArgs eventArgs)
    {
        if (_sessionStartedAt is not null)
            StopFocus(completed: false);
        _timer.Stop();
        _alarmSpeechTimer.Stop();
        _voice.Dispose();
    }
}

public sealed class NoSpinnerNumericUpDown : NumericUpDown
{
    public NoSpinnerNumericUpDown()
    {
        TextAlign = HorizontalAlignment.Center;
    }

    protected override void OnHandleCreated(EventArgs eventArgs)
    {
        base.OnHandleCreated(eventArgs);
        if (Controls.Count > 0)
            Controls[0].Visible = false;
    }

    protected override void OnMouseWheel(MouseEventArgs eventArgs)
    {
        if (!Focused)
            return;
        base.OnMouseWheel(eventArgs);
    }
}

public sealed class AlarmForm : Form
{
    public AlarmForm(int idleMinutes, Action dismiss)
    {
        Text = "StudyBell｜该学习了";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(680, 310);
        BackColor = Color.FromArgb(12, 17, 27);
        TopMost = true;
        ShowInTaskbar = false;
        Padding = new Padding(12);

        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(21, 28, 41),
            Padding = new Padding(20),
        };
        Controls.Add(card);
        card.Controls.Add(new Label
        {
            Text = "该回到学习上了",
            Dock = DockStyle.Top,
            Height = 64,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(255, 140, 130),
            Font = new Font("Microsoft YaHei UI", 24F, FontStyle.Bold),
        });
        card.Controls.Add(new Label
        {
            Text = $"已经连续 {idleMinutes} 分钟没有操作电脑。",
            Dock = DockStyle.Top,
            Height = 42,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(245, 247, 251),
            Font = new Font("Microsoft YaHei UI", 12F),
        });
        card.Controls.Add(new Label
        {
            Text = "移动鼠标、按键或点击下方按钮即可关闭",
            Dock = DockStyle.Top,
            Height = 36,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(151, 163, 182),
            Font = new Font("Microsoft YaHei UI", 9F),
        });
        var button = new Button
        {
            Text = "我已回到电脑前",
            Dock = DockStyle.Bottom,
            Height = 48,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(255, 140, 130),
            ForeColor = Color.FromArgb(36, 16, 16),
            Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold),
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => dismiss();
        card.Controls.Add(button);
    }
}
