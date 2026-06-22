using Mihira.UI.Theming;

namespace Mihira.UI.Pages;

public abstract class PageBase : UserControl
{
    protected PageBase()
    {
        Dock = DockStyle.Fill;
        BackColor = CfwTheme.MainBg;
    }
}

