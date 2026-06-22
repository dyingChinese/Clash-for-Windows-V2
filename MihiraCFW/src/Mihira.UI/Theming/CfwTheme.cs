using System.Drawing;

namespace Mihira.UI.Theming;

/// <summary>
/// 颜色规范：完全对齐 CFW 深色主题（用户需求指定）。
/// </summary>
using System.Drawing;

public static class ApplicationTheme
{
    // 窗口最外层背景（标题栏、底层底色）
    public static readonly Color WindowBackground = ColorTranslator.FromHtml("#1E1E2B");
    // 侧边导航栏背景
    public static readonly Color SideBarBackground = ColorTranslator.FromHtml("#23232F");
    // 右侧主内容面板背景
    public static readonly Color MainBackground = ColorTranslator.FromHtml("#2C2C3A");
    // 卡片/选中行高亮背景
    public static readonly Color CardActiveBackground = ColorTranslator.FromHtml("#38384A");
    // 分割线、边框底色
    public static readonly Color Divider = ColorTranslator.FromHtml("#333344");

    // 文字
    public static readonly Color TextPrimary = ColorTranslator.FromHtml("#F0F0F8");   // 主标题白色文字
    public static readonly Color TextMuted = ColorTranslator.FromHtml("#B0B0C2");    // 次要说明文字
    public static readonly Color TextHint = ColorTranslator.FromHtml("#808096");     // 最弱辅助小字

    // 功能强调色
    public static readonly Color PrimaryBlue = ColorTranslator.FromHtml("#36A3E0");   // 全局/信息蓝色按钮
    public static readonly Color SuccessGreen = ColorTranslator.FromHtml("#34C759"); // 核心运行、选中节点绿条
    public static readonly Color DangerRed = ColorTranslator.FromHtml("#E64A4A");     // 开关关闭、断开按钮红色
    public static readonly Color ToggleOffBg = ColorTranslator.FromHtml("#424256");  // 开关关闭底色

    // 布局尺寸常量（沿用你原有定义）
    public const int SideBarWidth = 220;
    public const int StatusBarHeight = 28;
}

public static class ApplicationDarkTheme
{
    // 窗口最外层背景（标题栏、底层底色）
    public static readonly Color WindowBg = ColorTranslator.FromHtml("#1E1E2B");
    // 侧边导航栏背景
    public static readonly Color SideBarBg = ColorTranslator.FromHtml("#23232F");
    // 右侧主内容面板背景
    public static readonly Color MainBg = ColorTranslator.FromHtml("#2C2C3A");
    // 卡片/选中行高亮背景
    public static readonly Color CardActiveBg = ColorTranslator.FromHtml("#38384A");
    // 分割线、边框底色
    public static readonly Color Divider = ColorTranslator.FromHtml("#333344");

    // 文字
    public static readonly Color TextPrimary = ColorTranslator.FromHtml("#F0F0F8");   // 主标题白色文字
    public static readonly Color TextMuted = ColorTranslator.FromHtml("#B0B0C2");    // 次要说明文字
    public static readonly Color TextHint = ColorTranslator.FromHtml("#808096");     // 最弱辅助小字

    // 功能强调色
    public static readonly Color AccentBlue = ColorTranslator.FromHtml("#36A3E0");   // 全局/信息蓝色按钮
    public static readonly Color SuccessGreen = ColorTranslator.FromHtml("#34C759"); // 核心运行、选中节点绿条
    public static readonly Color DangerRed = ColorTranslator.FromHtml("#E64A4A");     // 开关关闭、断开按钮红色
    public static readonly Color ToggleOffBg = ColorTranslator.FromHtml("#424256");  // 开关关闭底色

    // 布局尺寸常量（沿用你原有定义）
    public const int SideBarWidth = 220;
    public const int StatusBarHeight = 28;
}