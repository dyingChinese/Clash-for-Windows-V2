using Mihira.UI.Pages;
using Mihira.Application.Services;
using Mihira.Domain.Models;
using Mihira.Domain.Models.Mihomo;
using Microsoft.Extensions.Logging;
using Mihira.UI.Controls;
using Mihira.UI.Theming;

namespace Mihira.UI;

public sealed class MainForm : Form
{
    private readonly AppRuntime _runtime;
    private readonly ILogger<MainForm> _logger;

    private readonly Panel _sideBar = new();
    private readonly Panel _content = new();
    private readonly Panel _statusBar = new();

    private readonly Label _statusKernel = new();
    private readonly Label _statusMode = new();
    private readonly Label _statusSpeed = new();
    private readonly Label _statusVersion = new();
    private readonly CheckBox _toggleSystemProxy = new();

    private readonly Dictionary<string, (NavButton btn, Control page)> _pages = new();
    private readonly NotifyIcon _tray = new();

    private long _lastUp;
    private long _lastDown;
    private DateTimeOffset _lastTrafficAt = DateTimeOffset.Now;

    public MainForm(AppRuntime runtime, ILogger<MainForm> logger)
    {
        _runtime = runtime;
        _logger = logger;

        Text = "Mihira";
        BackColor = ApplicationTheme.MainBackground;
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(980, 640);

        ApplyLayoutFromConfig(_runtime.Config.Layout);
        BuildUi();
        BuildTray();
        WireEvents();

        // 默认自动启动内核（对齐 CFW：打开客户端即启动 core）
        Shown += async (_, _) => await _runtime.StartKernelAsync();
    }

    private void BuildUi()
    {
        SuspendLayout();

        _sideBar.Dock = DockStyle.Left;
        _sideBar.Width = ApplicationTheme.SideBarWidth;
        _sideBar.BackColor = ApplicationTheme.SideBarBackground;
        Controls.Add(_sideBar);

        _statusBar.Dock = DockStyle.Bottom;
        _statusBar.Height = ApplicationTheme.StatusBarHeight;
        _statusBar.BackColor = ApplicationTheme.SideBarBackground;
        _statusBar.Padding = new Padding(10, 4, 10, 4);
        Controls.Add(_statusBar);

        _content.Dock = DockStyle.Fill;
        _content.BackColor = ApplicationTheme.MainBackground;
        Controls.Add(_content);

        BuildNav();
        BuildStatusBar();

        ResumeLayout();
    }

    private void BuildNav()
    {
        // 顺序与 CFW 一致：主页、代理、订阅、规则、连接、日志、设置、关于
        AddNav("home", "首页", new HomePage());
        AddNav("proxies", "代理", new SimplePlaceholderPage("代理", "节点分组、策略组下拉、测速、收藏、排序（对齐 CFW Proxies）。"));
        AddNav("subscriptions", "订阅", new SimplePlaceholderPage("订阅", "订阅链接新增/更新/删除、定时更新、流量统计（对齐 CFW Profiles）。"));
        AddNav("rules", "规则", new SimplePlaceholderPage("规则", "规则列表、规则文件编辑、本地导入导出（对齐 CFW Rules）。"));
        AddNav("connections", "连接", new SimplePlaceholderPage("连接", "实时连接列表、单连接断开、一键清空（对齐 CFW Connections）。"));
        AddNav("logs", "日志", new SimplePlaceholderPage("日志", "实时滚动日志、级别筛选、清空、导出（对齐 CFW Logs）。"));
        AddNav("settings", "设置", new SimplePlaceholderPage("设置", "系统代理开关、端口、内核参数、自启、语言、缓存清理（对齐 CFW Settings）。"));
        AddNav("about", "关于", new SimplePlaceholderPage("关于", "版本信息、内核版本、项目链接（对齐 CFW About）。"));

        // 默认页面
        var first = _runtime.Config.Settings.LastSelectedNav ?? "home";
        SwitchTo(first);
    }

    private void AddNav(string key, string text, Control page)
    {
        var btn = new NavButton { Text = text, Tag = key };
        btn.Click += (_, _) => SwitchTo(key);

        _sideBar.Controls.Add(btn);
        _sideBar.Controls.SetChildIndex(btn, 0); // top-down

        page.Visible = false;
        _content.Controls.Add(page);
        _pages[key] = (btn, page);
    }

    private void BuildStatusBar()
    {
        _statusKernel.AutoSize = true;
        _statusKernel.ForeColor = ApplicationTheme.TextPrimary;
        _statusKernel.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        _statusKernel.Text = "内核：停止";

        _statusMode.AutoSize = true;
        _statusMode.ForeColor = ApplicationTheme.TextMuted;
        _statusMode.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        _statusMode.Text = $"模式：{_runtime.Config.Settings.Mode}";

        _statusSpeed.AutoSize = true;
        _statusSpeed.ForeColor = ApplicationTheme.TextHint;
        _statusSpeed.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        _statusSpeed.Text = "↑ 0 KB/s  ↓ 0 KB/s";

        _statusVersion.AutoSize = true;
        _statusVersion.ForeColor = ApplicationTheme.TextMuted;
        _statusVersion.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        _statusVersion.Text = "Core: -";

        _toggleSystemProxy.AutoSize = true;
        _toggleSystemProxy.ForeColor = ApplicationTheme.TextPrimary;
        _toggleSystemProxy.Text = "系统代理";
        _toggleSystemProxy.Checked = _runtime.Config.Settings.SystemProxyEnabled;
        _toggleSystemProxy.CheckedChanged += async (_, _) =>
        {
            await _runtime.ToggleSystemProxyAsync(_toggleSystemProxy.Checked);
        };

        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoSize = false,
            BackColor = Color.Transparent
        };

        flow.Controls.Add(_statusKernel);
        flow.Controls.Add(Spacer(14));
        flow.Controls.Add(_statusMode);
        flow.Controls.Add(Spacer(14));
        flow.Controls.Add(_statusSpeed);
        flow.Controls.Add(Spacer(14));
        flow.Controls.Add(_statusVersion);
        flow.Controls.Add(Spacer(18));
        flow.Controls.Add(_toggleSystemProxy);

        _statusBar.Controls.Add(flow);
    }

    private static Control Spacer(int width) => new Panel { Width = width, Height = 1 };

    private void WireEvents()
    {
        _runtime.KernelStateChanged += (_, _) => BeginInvoke(UpdateKernelState);
        _runtime.TrafficUpdated += (_, t) => BeginInvoke(() => UpdateTraffic(t));
        _runtime.UserNotify += (_, msg) => BeginInvoke(() =>
        {
            MessageBox.Show(this, msg, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });

        FormClosing += async (_, _) =>
        {
            await _runtime.SaveLayoutAsync(GetLayout());
            _tray.Visible = false;
        };
    }

    private void UpdateKernelState()
    {
        _statusKernel.Text = _runtime.KernelRunning ? "内核：运行中" : "内核：停止";
        _statusKernel.ForeColor = _runtime.KernelRunning ? ApplicationTheme.SuccessGreen : ApplicationTheme.DangerRed;
        _tray.Text = _runtime.KernelRunning ? "MihiraCFW（运行中）" : "MihiraCFW（已停止）";
    }

    private void UpdateTraffic(TrafficSnapshot t)
    {
        var now = DateTimeOffset.Now;
        var dt = Math.Max(0.2, (now - _lastTrafficAt).TotalSeconds);
        var upSpeed = (t.Up - _lastUp) / dt;
        var downSpeed = (t.Down - _lastDown) / dt;

        _lastUp = t.Up;
        _lastDown = t.Down;
        _lastTrafficAt = now;

        _statusSpeed.Text = $"↑ {FormatSpeed(upSpeed)}  ↓ {FormatSpeed(downSpeed)}";
    }

    private static string FormatSpeed(double bytesPerSec)
    {
        if (bytesPerSec < 1024) return $"{bytesPerSec:F0} B/s";
        bytesPerSec /= 1024;
        if (bytesPerSec < 1024) return $"{bytesPerSec:F1} KB/s";
        bytesPerSec /= 1024;
        return $"{bytesPerSec:F1} MB/s";
    }

    private void SwitchTo(string key)
    {
        if (!_pages.TryGetValue(key, out var item))
            return;

        foreach (var (b, p) in _pages.Values)
        {
            b.Active = false;
            p.Visible = false;
        }

        item.btn.Active = true;
        item.page.Visible = true;
        item.page.BringToFront();

        _runtime.Config.Settings.LastSelectedNav = key;
        _ = Task.Run(() => _runtime.SaveLayoutAsync(GetLayout())); // 异步落盘，避免 UI 卡顿
    }

    private void BuildTray()
    {
        _tray.Icon = SystemIcons.Application;
        _tray.Visible = true;
        _tray.Text = "MihiraCFW";

        var menu = new ContextMenuStrip();
        var open = new ToolStripMenuItem("打开主窗口", null, (_, _) => ShowMainWindow());
        var toggleKernel = new ToolStripMenuItem("启动/停止内核", null, async (_, _) =>
        {
            if (_runtime.KernelRunning) await _runtime.StopKernelAsync();
            else await _runtime.StartKernelAsync();
        });
        var toggleProxy = new ToolStripMenuItem("开关系统代理", null, async (_, _) =>
        {
            _toggleSystemProxy.Checked = !_toggleSystemProxy.Checked;
            await _runtime.ToggleSystemProxyAsync(_toggleSystemProxy.Checked);
        });
        var exit = new ToolStripMenuItem("退出", null, (_, _) => Close());

        menu.Items.AddRange([open, toggleKernel, toggleProxy, new ToolStripSeparator(), exit]);
        _tray.ContextMenuStrip = menu;
        _tray.DoubleClick += (_, _) => ShowMainWindow();

        Resize += (_, _) =>
        {
            if (WindowState == FormWindowState.Minimized)
            {
                Hide();
                ShowInTaskbar = false;
            }
        };
    }

    private void ShowMainWindow()
    {
        Show();
        ShowInTaskbar = true;
        WindowState = FormWindowState.Normal;
        Activate();
    }

    private void ApplyLayoutFromConfig(WindowLayout layout)
    {
        if (layout.Maximized)
        {
            WindowState = FormWindowState.Maximized;
            return;
        }

        StartPosition = FormStartPosition.Manual;
        Location = new Point(layout.X, layout.Y);
        Size = new Size(layout.Width, layout.Height);
    }

    private WindowLayout GetLayout()
    {
        if (WindowState == FormWindowState.Maximized)
        {
            return new WindowLayout
            {
                Maximized = true
            };
        }

        return new WindowLayout
        {
            X = Location.X,
            Y = Location.Y,
            Width = Size.Width,
            Height = Size.Height,
            Maximized = false
        };
    }
}

