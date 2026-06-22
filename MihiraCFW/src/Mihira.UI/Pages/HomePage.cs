using Mihira.UI.Theming;

namespace Mihira.UI.Pages;

public sealed class HomePage : PageBase
{
    public HomePage()
    {
        var title = new Label
        {
            Dock = DockStyle.Top,
            Height = 56,
            Text = "首页",
            ForeColor = CfwTheme.Text,
            Font = new Font("Segoe UI", 18F, FontStyle.Bold),
            Padding = new Padding(20, 14, 0, 0)
        };

        var hint = new Label
        {
            Dock = DockStyle.Top,
            Height = 48,
            Text = "这里展示运行状态、当前策略、流量概览（对齐 CFW Home 面板）。",
            ForeColor = CfwTheme.MutedText,
            Font = new Font("Segoe UI", 10F),
            Padding = new Padding(22, 6, 0, 0)
        };

        Controls.Add(hint);
        Controls.Add(title);
    }
}

