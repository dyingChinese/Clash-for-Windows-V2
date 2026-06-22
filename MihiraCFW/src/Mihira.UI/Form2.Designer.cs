namespace Mihira.UI
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // 粘贴到 Form1.Designer.cs 的 this.InitializeComponent() 方法中
        // 前置依赖：窗体命名 FormMain，Text = "Clash for Windows v0.20.16.3"
        // 配色常量（可自行全局替换）
        // 背景深色：#24242E  | 侧边栏背景：#2C2C3A | 文字白色：#FFFFFF | 次要文字：#AAAAAA | 开关红色：#D63031

        #region Windows Form Designer generated code
        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.panelLeftSide = new System.Windows.Forms.Panel();
            this.lblRunTime = new System.Windows.Forms.Label();
            this.lblCoreStatus = new System.Windows.Forms.Label();
            this.lstSideMenu = new System.Windows.Forms.ListBox();
            this.panelTraffic = new System.Windows.Forms.Panel();
            this.lblDownloadSpeed = new System.Windows.Forms.Label();
            this.lblUploadSpeed = new System.Windows.Forms.Label();
            this.panelRightMain = new System.Windows.Forms.Panel();
            this.panelRightContent = new System.Windows.Forms.Panel();
            this.lblTitleVersion = new System.Windows.Forms.Label();
            this.picCatLogo = new System.Windows.Forms.PictureBox();
            // 右侧配置项控件
            this.linePort = new System.Windows.Forms.Panel();
            this.lblPortText = new System.Windows.Forms.Label();
            this.lblPortValue = new System.Windows.Forms.Label();
            this.lineLan = new System.Windows.Forms.Panel();
            this.lblLanText = new System.Windows.Forms.Label();
            this.chkLanToggle = new System.Windows.Forms.CheckBox();
            this.lineLogLevel = new System.Windows.Forms.Panel();
            this.lblLogText = new System.Windows.Forms.Label();
            this.lblLogValue = new System.Windows.Forms.Label();
            this.lineIPv6 = new System.Windows.Forms.Panel();
            this.lblIPv6Text = new System.Windows.Forms.Label();
            this.chkIPv6Toggle = new System.Windows.Forms.CheckBox();
            this.lineCoreVer = new System.Windows.Forms.Panel();
            this.lblCoreText = new System.Windows.Forms.Label();
            this.lblCoreValue = new System.Windows.Forms.Label();
            this.lineConfigDir = new System.Windows.Forms.Panel();
            this.lblConfigDirText = new System.Windows.Forms.Label();
            this.btnOpenDir = new System.Windows.Forms.Button();
            this.lineUwpTool = new System.Windows.Forms.Panel();
            this.lblUwpText = new System.Windows.Forms.Label();
            this.btnUwpStart = new System.Windows.Forms.Button();
            this.lineTapAdapter = new System.Windows.Forms.Panel();
            this.lblTapText = new System.Windows.Forms.Label();
            this.btnTapManage = new System.Windows.Forms.Button();
            this.lineServiceMode = new System.Windows.Forms.Panel();
            this.lblServiceText = new System.Windows.Forms.Label();
            this.btnServiceManage = new System.Windows.Forms.Button();
            this.lineTunMode = new System.Windows.Forms.Panel();
            this.lblTunText = new System.Windows.Forms.Label();
            this.chkTunToggle = new System.Windows.Forms.CheckBox();
            this.lineMixin = new System.Windows.Forms.Panel();
            this.lblMixinText = new System.Windows.Forms.Label();
            this.chkMixinToggle = new System.Windows.Forms.CheckBox();
            this.lineSystemProxy = new System.Windows.Forms.Panel();
            this.lblSysProxyText = new System.Windows.Forms.Label();
            this.chkSysProxyToggle = new System.Windows.Forms.CheckBox();
            this.lineAutoStart = new System.Windows.Forms.Panel();
            this.lblAutoStartText = new System.Windows.Forms.Label();
            this.chkAutoStartToggle = new System.Windows.Forms.CheckBox();
            this.panelLeftSide.SuspendLayout();
            this.panelTraffic.SuspendLayout();
            this.panelRightMain.SuspendLayout();
            this.panelRightContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCatLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // FormMain
            // 
            this.ClientSize = new System.Drawing.Size(1350, 960);
            this.Text = "Clash for Windows v0.20.16.3";
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(36)))), ((int)(((byte)(46)))));
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            // 
            // panelLeftSide 左侧侧边栏
            // 
            this.panelLeftSide.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(58)))));
            this.panelLeftSide.Location = new System.Drawing.Point(0, 0);
            this.panelLeftSide.Size = new System.Drawing.Size(180, 960);
            this.panelLeftSide.Controls.Add(this.panelTraffic);
            this.panelLeftSide.Controls.Add(this.lstSideMenu);
            this.panelLeftSide.Controls.Add(this.lblRunTime);
            this.panelLeftSide.Controls.Add(this.lblCoreStatus);
            // 
            // panelTraffic 顶部流量面板
            // 
            this.panelTraffic.Location = new System.Drawing.Point(0, 0);
            this.panelTraffic.Size = new System.Drawing.Size(180, 120);
            this.panelTraffic.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(58)))));
            this.panelTraffic.Controls.Add(this.lblUploadSpeed);
            this.panelTraffic.Controls.Add(this.lblDownloadSpeed);
            // lblUploadSpeed 上行
            this.lblUploadSpeed.ForeColor = System.Drawing.Color.White;
            this.lblUploadSpeed.Location = new System.Drawing.Point(40, 30);
            this.lblUploadSpeed.Size = new System.Drawing.Size(100, 25);
            this.lblUploadSpeed.Text = "↑ 0 B/s";
            // lblDownloadSpeed 下行
            this.lblDownloadSpeed.ForeColor = System.Drawing.Color.White;
            this.lblDownloadSpeed.Location = new System.Drawing.Point(40, 60);
            this.lblDownloadSpeed.Size = new System.Drawing.Size(100, 25);
            this.lblDownloadSpeed.Text = "↓ 0 B/s";
            // 
            // lstSideMenu 侧边菜单栏
            // 
            this.lstSideMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(58)))));
            this.lstSideMenu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstSideMenu.ForeColor = System.Drawing.Color.White;
            this.lstSideMenu.ItemHeight = 32;
            this.lstSideMenu.Location = new System.Drawing.Point(0, 130);
            this.lstSideMenu.Size = new System.Drawing.Size(180, 700);
            this.lstSideMenu.Items.AddRange(new object[] {
        "常规",
        "代理",
        "配置",
        "日志",
        "连接",
        "设置",
        "iKuuu VPN"});
            this.lstSideMenu.SelectedIndex = 0;
            // 
            // lblRunTime 运行时长
            // 
            this.lblRunTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(170)))), ((int)(((byte)(170)))));
            this.lblRunTime.Location = new System.Drawing.Point(20, 840);
            this.lblRunTime.Size = new System.Drawing.Size(140, 24);
            this.lblRunTime.Text = "00:20:41";
            // 
            // lblCoreStatus 核心状态
            // 
            this.lblCoreStatus.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblCoreStatus.Location = new System.Drawing.Point(20, 870);
            this.lblCoreStatus.Size = new System.Drawing.Size(140, 24);
            this.lblCoreStatus.Text = "● 核心已运行";
            // 
            // panelRightMain 右侧主内容容器
            // 
            this.panelRightMain.Location = new System.Drawing.Point(180, 0);
            this.panelRightMain.Size = new System.Drawing.Size(1170, 960);
            this.panelRightMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(36)))), ((int)(((byte)(46)))));
            this.panelRightMain.Controls.Add(this.panelRightContent);
            // 
            // panelRightContent 右侧内容区
            // 
            this.panelRightContent.Location = new System.Drawing.Point(60, 40);
            this.panelRightContent.Size = new System.Drawing.Size(1050, 880);
            this.panelRightContent.Controls.Add(this.picCatLogo);
            this.panelRightContent.Controls.Add(this.lblTitleVersion);
            // 猫咪Logo占位图
            this.picCatLogo.Location = new System.Drawing.Point(320, 20);
            this.picCatLogo.Size = new System.Drawing.Size(80, 80);
            this.picCatLogo.BackColor = System.Drawing.Color.Transparent;
            // 标题文字
            this.lblTitleVersion.ForeColor = System.Drawing.Color.White;
            this.lblTitleVersion.Font = new System.Drawing.Font("Microsoft YaHei UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitleVersion.Location = new System.Drawing.Point(420, 30);
            this.lblTitleVersion.Size = new System.Drawing.Size(420, 60);
            this.lblTitleVersion.Text = "Clash for Windows v0.20.16.3";
            // ========== 右侧配置项逐行布局 ==========
            int itemTopStart = 130;
            // 1. 端口
            this.linePort.Location = new System.Drawing.Point(0, itemTopStart);
            this.linePort.Size = new System.Drawing.Size(1050, 150);
            this.linePort.BackColor = System.Drawing.Color.Transparent;
            this.lblPortText.ForeColor = System.Drawing.Color.White;
            this.lblPortText.Location = new System.Drawing.Point(0, 10);
            this.lblPortText.Size = new System.Drawing.Size(180, 26);
            this.lblPortText.Text = "端口";
            this.lblPortValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(170)))), ((int)(((byte)(170)))));
            this.lblPortValue.Location = new System.Drawing.Point(860, 10);
            this.lblPortValue.Size = new System.Drawing.Size(160, 26);
            this.lblPortValue.Text = "[图标] 0";
            this.linePort.Controls.Add(this.lblPortText);
            this.linePort.Controls.Add(this.lblPortValue);
            // 2. 允许局域网连接入Clash
            this.lineLan.Location = new System.Drawing.Point(0, itemTopStart);
            this.lineLan.Size = new System.Drawing.Size(1050, 200);
            this.lblLanText.ForeColor = System.Drawing.Color.White;
            this.lblLanText.Location = new System.Drawing.Point(0, 10);
            this.lblLanText.Size = new System.Drawing.Size(300, 26);
            this.lblLanText.Text = "允许局域网连接入Clash";
            this.chkLanToggle.Location = new System.Drawing.Point(980, 12);
            this.chkLanToggle.Size = new System.Drawing.Size(40, 20);
            this.chkLanToggle.Checked = true;
            this.chkLanToggle.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkLanToggle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(48)))), ((int)(((byte)(49)))));
            this.lineLan.Controls.Add(this.lblLanText);
            this.lineLan.Controls.Add(this.chkLanToggle);
            // 3. 当前日志级别
            this.lineLogLevel.Location = new System.Drawing.Point(0, itemTopStart);
            this.lineLogLevel.Size = new System.Drawing.Size(1050, 250);
            this.lblLogText.ForeColor = System.Drawing.Color.White;
            this.lblLogText.Location = new System.Drawing.Point(0, 10);
            this.lblLogText.Size = new System.Drawing.Size(200, 26);
            this.lblLogText.Text = "当前日志级别";
            this.lblLogValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(170)))), ((int)(((byte)(170)))));
            this.lblLogValue.Location = new System.Drawing.Point(900, 10);
            this.lblLogValue.Size = new System.Drawing.Size(100, 26);
            this.lblLogValue.Text = "信息";
            this.lineLogLevel.Controls.Add(this.lblLogText);
            this.lineLogLevel.Controls.Add(this.lblLogValue);
            // 4. IPv6
            this.lineIPv6.Location = new System.Drawing.Point(0, itemTopStart);
            this.lineIPv6.Size = new System.Drawing.Size(1050, 300);
            this.lblIPv6Text.ForeColor = System.Drawing.Color.White;
            this.lblIPv6Text.Location = new System.Drawing.Point(0, 10);
            this.lblIPv6Text.Size = new System.Drawing.Size(100, 26);
            this.lblIPv6Text.Text = "IPv6";
            this.chkIPv6Toggle.Location = new System.Drawing.Point(980, 12);
            this.chkIPv6Toggle.Size = new System.Drawing.Size(40, 20);
            this.chkIPv6Toggle.Checked = true;
            this.chkIPv6Toggle.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkIPv6Toggle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(48)))), ((int)(((byte)(49)))));
            this.lineIPv6.Controls.Add(this.lblIPv6Text);
            this.lineIPv6.Controls.Add(this.chkIPv6Toggle);
            // 5. Clash核心(API端口)
            this.lineCoreVer.Location = new System.Drawing.Point(0, itemTopStart);
            this.lineCoreVer.Size = new System.Drawing.Size(1050, 350);
            this.lblCoreText.ForeColor = System.Drawing.Color.White;
            this.lblCoreText.Location = new System.Drawing.Point(0, 10);
            this.lblCoreText.Size = new System.Drawing.Size(260, 26);
            this.lblCoreText.Text = "Clash 核心 (API 端口)";
            this.lblCoreValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(170)))), ((int)(((byte)(170)))));
            this.lblCoreValue.Location = new System.Drawing.Point(620, 10);
            this.lblCoreValue.Size = new System.Drawing.Size(400, 26);
            this.lblCoreValue.Text = "2023.05.19 Premium (49365)";
            this.lineCoreVer.Controls.Add(this.lblCoreText);
            this.lineCoreVer.Controls.Add(this.lblCoreValue);
            // 6. 配置文件主目录
            this.lineConfigDir.Location = new System.Drawing.Point(0, itemTopStart);
            this.lineConfigDir.Size = new System.Drawing.Size(1050, 400);
            this.lblConfigDirText.ForeColor = System.Drawing.Color.White;
            this.lblConfigDirText.Location = new System.Drawing.Point(0, 10);
            this.lblConfigDirText.Size = new System.Drawing.Size(200, 26);
            this.lblConfigDirText.Text = "配置文件主目录";
            this.btnOpenDir.Location = new System.Drawing.Point(920, 8);
            this.btnOpenDir.Size = new System.Drawing.Size(100, 30);
            this.btnOpenDir.Text = "打开目录";
            this.btnOpenDir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(65)))));
            this.btnOpenDir.ForeColor = System.Drawing.Color.White;
            this.btnOpenDir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lineConfigDir.Controls.Add(this.lblConfigDirText);
            this.lineConfigDir.Controls.Add(this.btnOpenDir);
            // 7. UWP应用代理限制解除工具
            this.lineUwpTool.Location = new System.Drawing.Point(0, itemTopStart);
            this.lineUwpTool.Size = new System.Drawing.Size(1050, 450);
            this.lblUwpText.ForeColor = System.Drawing.Color.White;
            this.lblUwpText.Location = new System.Drawing.Point(0, 10);
            this.lblUwpText.Size = new System.Drawing.Size(360, 26);
            this.lblUwpText.Text = "UWP 应用代理限制解除工具";
            this.btnUwpStart.Location = new System.Drawing.Point(920, 8);
            this.btnUwpStart.Size = new System.Drawing.Size(100, 30);
            this.btnUwpStart.Text = "启动助手";
            this.btnUwpStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(65)))));
            this.btnUwpStart.ForeColor = System.Drawing.Color.White;
            this.btnUwpStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lineUwpTool.Controls.Add(this.lblUwpText);
            this.lineUwpTool.Controls.Add(this.btnUwpStart);
            // 8. TAP网络适配器
            this.lineTapAdapter.Location = new System.Drawing.Point(0, itemTopStart);
            this.lineTapAdapter.Size = new System.Drawing.Size(1050, 500);
            this.lblTapText.ForeColor = System.Drawing.Color.White;
            this.lblTapText.Location = new System.Drawing.Point(0, 10);
            this.lblTapText.Size = new System.Drawing.Size(180, 26);
            this.lblTapText.Text = "TAP 网络适配器";
            this.btnTapManage.Location = new System.Drawing.Point(920, 8);
            this.btnTapManage.Size = new System.Drawing.Size(100, 30);
            this.btnTapManage.Text = "管理";
            this.btnTapManage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(65)))));
            this.btnTapManage.ForeColor = System.Drawing.Color.White;
            this.btnTapManage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lineTapAdapter.Controls.Add(this.lblTapText);
            this.lineTapAdapter.Controls.Add(this.btnTapManage);
            
            // 9. 服务模式
            this.lineServiceMode.Location = new System.Drawing.Point(0, itemTopStart);
            this.lineServiceMode.Size = new System.Drawing.Size(1050, 550);
            this.lblServiceText.ForeColor = System.Drawing.Color.White;
            this.lblServiceText.Location = new System.Drawing.Point(0, 10);
            this.lblServiceText.Size = new System.Drawing.Size(120, 26);
            this.lblServiceText.Text = "服务模式";
            this.btnServiceManage.Location = new System.Drawing.Point(920, 8);
            this.btnServiceManage.Size = new System.Drawing.Size(100, 30);
            this.btnServiceManage.Text = "管理";
            this.btnServiceManage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(65)))));
            this.btnServiceManage.ForeColor = System.Drawing.Color.White;
            this.btnServiceManage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lineServiceMode.Controls.Add(this.lblServiceText);
            this.lineServiceMode.Controls.Add(this.btnServiceManage);
            
            // 10. TUN模式
            this.lineTunMode.Location = new System.Drawing.Point(0, itemTopStart);
            this.lineTunMode.Size = new System.Drawing.Size(1050, 600);
            this.lblTunText.ForeColor = System.Drawing.Color.White;
            this.lblTunText.Location = new System.Drawing.Point(0, 10);
            this.lblTunText.Size = new System.Drawing.Size(100, 26);
            this.lblTunText.Text = "TUN 模式";
            this.chkTunToggle.Location = new System.Drawing.Point(980, 12);
            this.chkTunToggle.Size = new System.Drawing.Size(40, 20);
            this.chkTunToggle.Checked = true;
            this.chkTunToggle.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkTunToggle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(48)))), ((int)(((byte)(49)))));
            this.lineTunMode.Controls.Add(this.lblTunText);
            this.lineTunMode.Controls.Add(this.chkTunToggle);
            
            // 11. Mixin
            this.lineMixin.Location = new System.Drawing.Point(0, itemTopStart);
            this.lineMixin.Size = new System.Drawing.Size(1050, 650);
            this.lblMixinText.ForeColor = System.Drawing.Color.White;
            this.lblMixinText.Location = new System.Drawing.Point(0, 10);
            this.lblMixinText.Size = new System.Drawing.Size(80, 26);
            this.lblMixinText.Text = "Mixin";
            this.chkMixinToggle.Location = new System.Drawing.Point(980, 12);
            this.chkMixinToggle.Size = new System.Drawing.Size(40, 20);
            this.chkMixinToggle.Checked = true;
            this.chkMixinToggle.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkMixinToggle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(48)))), ((int)(((byte)(49)))));
            this.lineMixin.Controls.Add(this.lblMixinText);
            this.lineMixin.Controls.Add(this.chkMixinToggle);
            
            // 12. 系统代理
            this.lineSystemProxy.Location = new System.Drawing.Point(0, itemTopStart);
            this.lineSystemProxy.Size = new System.Drawing.Size(1050, 700);
            this.lblSysProxyText.ForeColor = System.Drawing.Color.White;
            this.lblSysProxyText.Location = new System.Drawing.Point(0, 10);
            this.lblSysProxyText.Size = new System.Drawing.Size(120, 26);
            this.lblSysProxyText.Text = "系统代理";
            this.chkSysProxyToggle.Location = new System.Drawing.Point(980, 12);
            this.chkSysProxyToggle.Size = new System.Drawing.Size(40, 20);
            this.chkSysProxyToggle.Checked = true;
            this.chkSysProxyToggle.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkSysProxyToggle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(48)))), ((int)(((byte)(49)))));
            this.lineSystemProxy.Controls.Add(this.lblSysProxyText);
            this.lineSystemProxy.Controls.Add(this.chkSysProxyToggle);
            
            // 13. 开机启动
            this.lineAutoStart.Location = new System.Drawing.Point(0, itemTopStart);
            this.lineAutoStart.Size = new System.Drawing.Size(1050, 750);
            this.lblAutoStartText.ForeColor = System.Drawing.Color.White;
            this.lblAutoStartText.Location = new System.Drawing.Point(0, 10);
            this.lblAutoStartText.Size = new System.Drawing.Size(120, 26);
            this.lblAutoStartText.Text = "开机启动";
            this.chkAutoStartToggle.Location = new System.Drawing.Point(980, 12);
            this.chkAutoStartToggle.Size = new System.Drawing.Size(40, 20);
            this.chkAutoStartToggle.Checked = true;
            this.chkAutoStartToggle.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkAutoStartToggle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(48)))), ((int)(((byte)(49)))));
            this.lineAutoStart.Controls.Add(this.lblAutoStartText);
            this.lineAutoStart.Controls.Add(this.chkAutoStartToggle);
            // 把所有行容器加入右侧内容面板
            this.panelRightContent.Controls.Add(this.linePort);
            this.panelRightContent.Controls.Add(this.lineLan);
            this.panelRightContent.Controls.Add(this.lineLogLevel);
            this.panelRightContent.Controls.Add(this.lineIPv6);
            this.panelRightContent.Controls.Add(this.lineCoreVer);
            this.panelRightContent.Controls.Add(this.lineConfigDir);
            this.panelRightContent.Controls.Add(this.lineUwpTool);
            this.panelRightContent.Controls.Add(this.lineTapAdapter);
            this.panelRightContent.Controls.Add(this.lineServiceMode);
            this.panelRightContent.Controls.Add(this.lineTunMode);
            this.panelRightContent.Controls.Add(this.lineMixin);
            this.panelRightContent.Controls.Add(this.lineSystemProxy);
            this.panelRightContent.Controls.Add(this.lineAutoStart);
            // 窗体总控件挂载
            this.Controls.Add(this.panelLeftSide);
            this.Controls.Add(this.panelRightMain);
            this.panelLeftSide.ResumeLayout(false);
            this.panelTraffic.ResumeLayout(false);
            this.panelRightMain.ResumeLayout(false);
            this.panelRightContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCatLogo)).EndInit();
            this.ResumeLayout(false);
        }

        // 控件定义（粘贴到Designer.cs 类内部，所有控件声明）
        private System.Windows.Forms.Panel panelLeftSide;
        private System.Windows.Forms.Panel panelTraffic;
        private System.Windows.Forms.Label lblUploadSpeed;
        private System.Windows.Forms.Label lblDownloadSpeed;
        private System.Windows.Forms.ListBox lstSideMenu;
        private System.Windows.Forms.Label lblRunTime;
        private System.Windows.Forms.Label lblCoreStatus;
        private System.Windows.Forms.Panel panelRightMain;
        private System.Windows.Forms.Panel panelRightContent;
        private System.Windows.Forms.PictureBox picCatLogo;
        private System.Windows.Forms.Label lblTitleVersion;
        // 配置行面板
        private System.Windows.Forms.Panel linePort;
        private System.Windows.Forms.Label lblPortText;
        private System.Windows.Forms.Label lblPortValue;

        private System.Windows.Forms.Panel lineLan;
        private System.Windows.Forms.Label lblLanText;
        private System.Windows.Forms.CheckBox chkLanToggle;

        private System.Windows.Forms.Panel lineLogLevel;
        private System.Windows.Forms.Label lblLogText;
        private System.Windows.Forms.Label lblLogValue;

        private System.Windows.Forms.Panel lineIPv6;
        private System.Windows.Forms.Label lblIPv6Text;
        private System.Windows.Forms.CheckBox chkIPv6Toggle;

        private System.Windows.Forms.Panel lineCoreVer;
        private System.Windows.Forms.Label lblCoreText;
        private System.Windows.Forms.Label lblCoreValue;

        private System.Windows.Forms.Panel lineConfigDir;
        private System.Windows.Forms.Label lblConfigDirText;
        private System.Windows.Forms.Button btnOpenDir;

        private System.Windows.Forms.Panel lineUwpTool;
        private System.Windows.Forms.Label lblUwpText;
        private System.Windows.Forms.Button btnUwpStart;

        private System.Windows.Forms.Panel lineTapAdapter;
        private System.Windows.Forms.Label lblTapText;
        private System.Windows.Forms.Button btnTapManage;

        private System.Windows.Forms.Panel lineServiceMode;
        private System.Windows.Forms.Label lblServiceText;
        private System.Windows.Forms.Button btnServiceManage;

        private System.Windows.Forms.Panel lineTunMode;
        private System.Windows.Forms.Label lblTunText;
        private System.Windows.Forms.CheckBox chkTunToggle;

        private System.Windows.Forms.Panel lineMixin;
        private System.Windows.Forms.Label lblMixinText;
        private System.Windows.Forms.CheckBox chkMixinToggle;

        private System.Windows.Forms.Panel lineSystemProxy;
        private System.Windows.Forms.Label lblSysProxyText;
        private System.Windows.Forms.CheckBox chkSysProxyToggle;

        private System.Windows.Forms.Panel lineAutoStart;
        private System.Windows.Forms.Label lblAutoStartText;
        private System.Windows.Forms.CheckBox chkAutoStartToggle;
        #endregion
    }
}