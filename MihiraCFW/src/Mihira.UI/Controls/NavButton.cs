using System.Drawing;
using Mihira.UI.Theming;

namespace Mihira.UI.Controls;

public sealed class NavButton : Button
{
    public NavButton()
    {
        Height = 44;
        Dock = DockStyle.Top;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        TextAlign = ContentAlignment.MiddleLeft;
        Padding = new Padding(14, 0, 0, 0);
        ForeColor = CfwTheme.Text;
        BackColor = CfwTheme.SideBarBg;
        Font = new Font("Segoe UI", 10F, FontStyle.Regular);
    }

    public bool Active
    {
        get => _active;
        set
        {
            _active = value;
            BackColor = _active ? CfwTheme.MainBg : CfwTheme.SideBarBg;
            ForeColor = _active ? CfwTheme.Accent : CfwTheme.Text;
        }
    }
    private bool _active;
}

