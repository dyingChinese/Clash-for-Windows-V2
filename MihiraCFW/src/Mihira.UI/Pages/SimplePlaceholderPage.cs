using Mihira.UI.Theming;

namespace Mihira.UI.Pages;

public sealed class SimplePlaceholderPage : PageBase
{
    public SimplePlaceholderPage(string titleText, string hintText)
    {
        var title = new Label
        {
            Dock = DockStyle.Top,
            Height = 56,
            Text = titleText,
            ForeColor = CfwTheme.Text,
            Font = new Font("Segoe UI", 18F, FontStyle.Bold),
            Padding = new Padding(20, 14, 0, 0)
        };

        var hint = new Label
        {
            Dock = DockStyle.Top,
            Height = 64,
            Text = hintText,
            ForeColor = CfwTheme.MutedText,
            Font = new Font("Segoe UI", 10F),
            Padding = new Padding(22, 6, 0, 0)
        };

        Controls.Add(hint);
        Controls.Add(title);
    }
}

