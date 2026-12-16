' monstermcGui Test Desgin Libary - Design 01: "Aurora Sign In"
' Built only with monstermcGui controls. Add this file to a WinForms project that references monstermcGui.dll,
' together with an empty form class:   Public Class FormAuroraSignIn : End Class   (or just add a new form and replace its Designer file).

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormAuroraSignIn
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.MFormThemePlus1 = New monstermcGuiDll.MFormThemePlus()
        Me.pnlRoot = New monstermcGuiDll.MContainer()
        Me.lblTitle = New monstermcGuiDll.MLabel()
        Me.lblSubtitle = New monstermcGuiDll.MLabel()
        Me.cardMain = New monstermcGuiDll.MContainer()
        Me.txtUser = New monstermcGuiDll.MTextBox()
        Me.txtPass = New monstermcGuiDll.MTextBox()
        Me.chkRemember = New monstermcGuiDll.MCheckBox()
        Me.lnkForgot = New monstermcGuiDll.MLinkLabel()
        Me.btnSignIn = New monstermcGuiDll.MGradientButton()
        Me.sepOr = New monstermcGuiDll.MHSeparator()
        Me.btnTelegram = New monstermcGuiDll.MGradientButton()
        Me.btnGitHub = New monstermcGuiDll.MGradientButton()
        Me.lblNew = New monstermcGuiDll.MLabel()
        Me.lnkCreate = New monstermcGuiDll.MLinkLabel()
        Me.lblFooter = New monstermcGuiDll.MLabel()
        Me.MFormThemePlus1.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.cardMain.SuspendLayout()
        Me.SuspendLayout()
        '
        'MFormThemePlus1
        '
        Me.MFormThemePlus1.AccentColor = System.Drawing.Color.Empty
        Me.MFormThemePlus1.Animate = True
        Me.MFormThemePlus1.BackColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(16, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.MFormThemePlus1.Caption = "monstermcGui  |  Sign in"
        Me.MFormThemePlus1.ColorDark = System.Drawing.Color.Empty
        Me.MFormThemePlus1.ColorHigh = System.Drawing.Color.Empty
        Me.MFormThemePlus1.ColorLow = System.Drawing.Color.Empty
        Me.MFormThemePlus1.ColorMedium = System.Drawing.Color.Empty
        Me.MFormThemePlus1.Controls.Add(Me.pnlRoot)
        Me.MFormThemePlus1.CornerRadius = 10
        Me.MFormThemePlus1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MFormThemePlus1.DoubleClickMaximize = False
        Me.MFormThemePlus1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.MFormThemePlus1.HeaderHeight = 46
        Me.MFormThemePlus1.Location = New System.Drawing.Point(0, 0)
        Me.MFormThemePlus1.Name = "MFormThemePlus1"
        Me.MFormThemePlus1.Resizable = False
        Me.MFormThemePlus1.RoundedWindow = True
        Me.MFormThemePlus1.ShowIcon = False
        Me.MFormThemePlus1.ShowIconSlot = False
        Me.MFormThemePlus1.ShowInnerPanel = False
        Me.MFormThemePlus1.ShowMaximizeButton = False
        Me.MFormThemePlus1.Size = New System.Drawing.Size(360, 520)
        Me.MFormThemePlus1.TabIndex = 0
        Me.MFormThemePlus1.ThemeStyle = monstermcGuiDll.MFormThemeStyle.Midnight
        Me.MFormThemePlus1.TitleColor = System.Drawing.Color.Empty
        '
        'pnlRoot
        '
        Me.pnlRoot.AccentColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlRoot.BackColor = System.Drawing.Color.Transparent
        Me.pnlRoot.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.pnlRoot.BorderRadius = 0
        Me.pnlRoot.Controls.Add(Me.lblTitle)
        Me.pnlRoot.Controls.Add(Me.lblSubtitle)
        Me.pnlRoot.Controls.Add(Me.cardMain)
        Me.pnlRoot.Controls.Add(Me.lblNew)
        Me.pnlRoot.Controls.Add(Me.lnkCreate)
        Me.pnlRoot.Controls.Add(Me.lblFooter)
        Me.pnlRoot.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRoot.FillColor = System.Drawing.Color.Transparent
        Me.pnlRoot.FillGradientColor = System.Drawing.Color.Empty
        Me.pnlRoot.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pnlRoot.HeaderFont = Nothing
        Me.pnlRoot.HeaderImage = Nothing
        Me.pnlRoot.HeaderTextColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.pnlRoot.Location = New System.Drawing.Point(2, 48)
        Me.pnlRoot.Name = "pnlRoot"
        Me.pnlRoot.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.pnlRoot.PatternColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.pnlRoot.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pnlRoot.Size = New System.Drawing.Size(356, 470)
        Me.pnlRoot.TabIndex = 0
        '
        'lblTitle
        '
        Me.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblTitle.AnimationColor = System.Drawing.Color.Empty
        Me.lblTitle.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTitle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTitle.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTitle.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.GlowColor = System.Drawing.Color.Empty
        Me.lblTitle.HighlightColor = System.Drawing.Color.Empty
        Me.lblTitle.LineColor = System.Drawing.Color.Empty
        Me.lblTitle.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTitle.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTitle.Location = New System.Drawing.Point(24, 9)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.OutlineColor = System.Drawing.Color.Empty
        Me.lblTitle.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.lblTitle.ShadowOffset = New System.Drawing.Point(0, 3)
        Me.lblTitle.Size = New System.Drawing.Size(309, 40)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Welcome back"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblTitle.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTitle.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTitle.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTitle.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTitle.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblSubtitle
        '
        Me.lblSubtitle.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblSubtitle.AnimationColor = System.Drawing.Color.Empty
        Me.lblSubtitle.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSubtitle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSubtitle.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSubtitle.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSubtitle.GlowColor = System.Drawing.Color.Empty
        Me.lblSubtitle.HighlightColor = System.Drawing.Color.Empty
        Me.lblSubtitle.LineColor = System.Drawing.Color.Empty
        Me.lblSubtitle.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSubtitle.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSubtitle.Location = New System.Drawing.Point(24, 49)
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.OutlineColor = System.Drawing.Color.Empty
        Me.lblSubtitle.ShadowColor = System.Drawing.Color.Empty
        Me.lblSubtitle.Size = New System.Drawing.Size(309, 21)
        Me.lblSubtitle.TabIndex = 1
        Me.lblSubtitle.Text = "Sign in to continue to your workspace"
        Me.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblSubtitle.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSubtitle.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSubtitle.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSubtitle.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSubtitle.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardMain
        '
        Me.cardMain.AccentColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardMain.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.cardMain.BackColor = System.Drawing.Color.Transparent
        Me.cardMain.BorderColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardMain.BorderRadius = 16
        Me.cardMain.Controls.Add(Me.txtUser)
        Me.cardMain.Controls.Add(Me.txtPass)
        Me.cardMain.Controls.Add(Me.chkRemember)
        Me.cardMain.Controls.Add(Me.lnkForgot)
        Me.cardMain.Controls.Add(Me.btnSignIn)
        Me.cardMain.Controls.Add(Me.sepOr)
        Me.cardMain.Controls.Add(Me.btnTelegram)
        Me.cardMain.Controls.Add(Me.btnGitHub)
        Me.cardMain.FillColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(12, Byte), Integer), CType(CType(14, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cardMain.FillGradientColor = System.Drawing.Color.Empty
        Me.cardMain.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.cardMain.HeaderFont = Nothing
        Me.cardMain.HeaderImage = Nothing
        Me.cardMain.HeaderTextColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.cardMain.Location = New System.Drawing.Point(24, 83)
        Me.cardMain.Name = "cardMain"
        Me.cardMain.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.cardMain.PatternColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.cardMain.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardMain.Size = New System.Drawing.Size(309, 286)
        Me.cardMain.TabIndex = 2
        '
        'txtUser
        '
        Me.txtUser.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtUser.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtUser.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtUser.CornerRadius = 10
        Me.txtUser.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.txtUser.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtUser.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtUser.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtUser.FocusFillColor = System.Drawing.Color.Empty
        Me.txtUser.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtUser.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtUser.HelperColor = System.Drawing.Color.Empty
        Me.txtUser.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtUser.HoverFillColor = System.Drawing.Color.Empty
        Me.txtUser.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtUser.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtUser.LeftIcon = monstermcGuiDll.MTextIcon.User
        Me.txtUser.Location = New System.Drawing.Point(21, 21)
        Me.txtUser.Name = "txtUser"
        Me.txtUser.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtUser.PlaceholderText = "Username or email"
        Me.txtUser.Size = New System.Drawing.Size(267, 36)
        Me.txtUser.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtUser.TabIndex = 0
        Me.txtUser.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtUser.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtUser.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtUser.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtUser.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'txtPass
        '
        Me.txtPass.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtPass.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtPass.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtPass.CornerRadius = 10
        Me.txtPass.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.txtPass.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtPass.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtPass.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtPass.FocusFillColor = System.Drawing.Color.Empty
        Me.txtPass.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtPass.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtPass.HelperColor = System.Drawing.Color.Empty
        Me.txtPass.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtPass.HoverFillColor = System.Drawing.Color.Empty
        Me.txtPass.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtPass.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtPass.LeftIcon = monstermcGuiDll.MTextIcon.Lock
        Me.txtPass.Location = New System.Drawing.Point(21, 68)
        Me.txtPass.Name = "txtPass"
        Me.txtPass.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtPass.PlaceholderText = "Password"
        Me.txtPass.ShowPasswordToggle = True
        Me.txtPass.Size = New System.Drawing.Size(267, 36)
        Me.txtPass.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtPass.TabIndex = 1
        Me.txtPass.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtPass.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtPass.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtPass.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtPass.UseSystemPasswordChar = True
        Me.txtPass.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'chkRemember
        '
        Me.chkRemember.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton
        Me.chkRemember.BackColor = System.Drawing.Color.Transparent
        Me.chkRemember.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.chkRemember.BoxBackColor = System.Drawing.Color.White
        Me.chkRemember.Checked = True
        Me.chkRemember.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.chkRemember.CheckMarkColor = System.Drawing.Color.White
        Me.chkRemember.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkRemember.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chkRemember.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.chkRemember.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chkRemember.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chkRemember.ForeColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.chkRemember.HoverBorderColor = System.Drawing.Color.Empty
        Me.chkRemember.Location = New System.Drawing.Point(21, 116)
        Me.chkRemember.Name = "chkRemember"
        Me.chkRemember.Size = New System.Drawing.Size(137, 21)
        Me.chkRemember.TabIndex = 2
        Me.chkRemember.Text = "Remember me"
        Me.chkRemember.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chkRemember.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chkRemember.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chkRemember.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lnkForgot
        '
        Me.lnkForgot.BackColor = System.Drawing.Color.Transparent
        Me.lnkForgot.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lnkForgot.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lnkForgot.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lnkForgot.LinkColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lnkForgot.LinkDisabledColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.lnkForgot.LinkHoverColor = System.Drawing.Color.White
        Me.lnkForgot.LinkVisitedColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.lnkForgot.Location = New System.Drawing.Point(168, 116)
        Me.lnkForgot.Name = "lnkForgot"
        Me.lnkForgot.Size = New System.Drawing.Size(120, 21)
        Me.lnkForgot.TabIndex = 3
        Me.lnkForgot.Text = "Forgot password?"
        Me.lnkForgot.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lnkForgot.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lnkForgot.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lnkForgot.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lnkForgot.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnSignIn
        '
        Me.btnSignIn.BackColor = System.Drawing.Color.Transparent
        Me.btnSignIn.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnSignIn.BorderRadius = 12
        Me.btnSignIn.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnSignIn.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnSignIn.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnSignIn.FillColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnSignIn.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnSignIn.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Bold)
        Me.btnSignIn.ForeColor = System.Drawing.Color.White
        Me.btnSignIn.HoverColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnSignIn.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(195, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnSignIn.HoverTextColor = System.Drawing.Color.Empty
        Me.btnSignIn.Location = New System.Drawing.Point(21, 151)
        Me.btnSignIn.Name = "btnSignIn"
        Me.btnSignIn.PressedColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnSignIn.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(135, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnSignIn.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnSignIn.Size = New System.Drawing.Size(267, 40)
        Me.btnSignIn.TabIndex = 4
        Me.btnSignIn.Text = "Sign in"
        Me.btnSignIn.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnSignIn.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnSignIn.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnSignIn.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepOr
        '
        Me.sepOr.BackColor = System.Drawing.Color.Transparent
        Me.sepOr.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepOr.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepOr.HoverColor = System.Drawing.Color.Empty
        Me.sepOr.Location = New System.Drawing.Point(21, 206)
        Me.sepOr.Name = "sepOr"
        Me.sepOr.OrnamentColor = System.Drawing.Color.Empty
        Me.sepOr.Size = New System.Drawing.Size(267, 21)
        Me.sepOr.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepOr.TabIndex = 5
        Me.sepOr.TabStop = False
        Me.sepOr.Text = "or continue with"
        Me.sepOr.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepOr.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepOr.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepOr.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnTelegram
        '
        Me.btnTelegram.BackColor = System.Drawing.Color.Transparent
        Me.btnTelegram.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnTelegram.BorderRadius = 10
        Me.btnTelegram.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnTelegram.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnTelegram.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnTelegram.FillColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.btnTelegram.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.btnTelegram.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnTelegram.ForeColor = System.Drawing.Color.White
        Me.btnTelegram.HoverColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnTelegram.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.btnTelegram.HoverTextColor = System.Drawing.Color.Empty
        Me.btnTelegram.Location = New System.Drawing.Point(21, 237)
        Me.btnTelegram.Name = "btnTelegram"
        Me.btnTelegram.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnTelegram.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.btnTelegram.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnTelegram.Size = New System.Drawing.Size(129, 33)
        Me.btnTelegram.TabIndex = 6
        Me.btnTelegram.Text = "Telegram"
        Me.btnTelegram.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnTelegram.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnTelegram.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnTelegram.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnGitHub
        '
        Me.btnGitHub.BackColor = System.Drawing.Color.Transparent
        Me.btnGitHub.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnGitHub.BorderRadius = 10
        Me.btnGitHub.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnGitHub.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnGitHub.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnGitHub.FillColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.btnGitHub.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.btnGitHub.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnGitHub.ForeColor = System.Drawing.Color.White
        Me.btnGitHub.HoverColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.btnGitHub.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.btnGitHub.HoverTextColor = System.Drawing.Color.Empty
        Me.btnGitHub.Location = New System.Drawing.Point(159, 237)
        Me.btnGitHub.Name = "btnGitHub"
        Me.btnGitHub.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnGitHub.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.btnGitHub.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnGitHub.Size = New System.Drawing.Size(129, 33)
        Me.btnGitHub.TabIndex = 7
        Me.btnGitHub.Text = "GitHub"
        Me.btnGitHub.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnGitHub.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnGitHub.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnGitHub.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblNew
        '
        Me.lblNew.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblNew.AnimationColor = System.Drawing.Color.Empty
        Me.lblNew.BackGradientColor = System.Drawing.Color.Empty
        Me.lblNew.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblNew.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblNew.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblNew.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblNew.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblNew.GlowColor = System.Drawing.Color.Empty
        Me.lblNew.HighlightColor = System.Drawing.Color.Empty
        Me.lblNew.LineColor = System.Drawing.Color.Empty
        Me.lblNew.LineGradientColor = System.Drawing.Color.Empty
        Me.lblNew.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblNew.Location = New System.Drawing.Point(67, 387)
        Me.lblNew.Name = "lblNew"
        Me.lblNew.OutlineColor = System.Drawing.Color.Empty
        Me.lblNew.ShadowColor = System.Drawing.Color.Empty
        Me.lblNew.Size = New System.Drawing.Size(111, 23)
        Me.lblNew.TabIndex = 3
        Me.lblNew.Text = "New here?"
        Me.lblNew.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblNew.TextGradientColor = System.Drawing.Color.Empty
        Me.lblNew.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblNew.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblNew.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblNew.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lnkCreate
        '
        Me.lnkCreate.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lnkCreate.BackColor = System.Drawing.Color.Transparent
        Me.lnkCreate.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lnkCreate.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lnkCreate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lnkCreate.LinkColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lnkCreate.LinkDisabledColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.lnkCreate.LinkHoverColor = System.Drawing.Color.White
        Me.lnkCreate.LinkVisitedColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.lnkCreate.Location = New System.Drawing.Point(181, 387)
        Me.lnkCreate.Name = "lnkCreate"
        Me.lnkCreate.Size = New System.Drawing.Size(111, 23)
        Me.lnkCreate.TabIndex = 4
        Me.lnkCreate.Text = "Create an account"
        Me.lnkCreate.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lnkCreate.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lnkCreate.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lnkCreate.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblFooter
        '
        Me.lblFooter.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblFooter.AnimationColor = System.Drawing.Color.Empty
        Me.lblFooter.BackGradientColor = System.Drawing.Color.Empty
        Me.lblFooter.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblFooter.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblFooter.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblFooter.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblFooter.ForeColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(135, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblFooter.GlowColor = System.Drawing.Color.Empty
        Me.lblFooter.HighlightColor = System.Drawing.Color.Empty
        Me.lblFooter.LineColor = System.Drawing.Color.Empty
        Me.lblFooter.LineGradientColor = System.Drawing.Color.Empty
        Me.lblFooter.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblFooter.Location = New System.Drawing.Point(24, 432)
        Me.lblFooter.Name = "lblFooter"
        Me.lblFooter.OutlineColor = System.Drawing.Color.Empty
        Me.lblFooter.ShadowColor = System.Drawing.Color.Empty
        Me.lblFooter.Size = New System.Drawing.Size(309, 19)
        Me.lblFooter.TabIndex = 5
        Me.lblFooter.Text = "Designed with monstermcGui"
        Me.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblFooter.TextGradientColor = System.Drawing.Color.Empty
        Me.lblFooter.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblFooter.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblFooter.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblFooter.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'FormAuroraSignIn
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(16, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(360, 520)
        Me.Controls.Add(Me.MFormThemePlus1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormAuroraSignIn"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Aurora Sign In"
        Me.MFormThemePlus1.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.cardMain.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents MFormThemePlus1 As monstermcGuiDll.MFormThemePlus
    Friend WithEvents pnlRoot As monstermcGuiDll.MContainer
    Friend WithEvents lblTitle As monstermcGuiDll.MLabel
    Friend WithEvents lblSubtitle As monstermcGuiDll.MLabel
    Friend WithEvents cardMain As monstermcGuiDll.MContainer
    Friend WithEvents txtUser As monstermcGuiDll.MTextBox
    Friend WithEvents txtPass As monstermcGuiDll.MTextBox
    Friend WithEvents chkRemember As monstermcGuiDll.MCheckBox
    Friend WithEvents lnkForgot As monstermcGuiDll.MLinkLabel
    Friend WithEvents btnSignIn As monstermcGuiDll.MGradientButton
    Friend WithEvents sepOr As monstermcGuiDll.MHSeparator
    Friend WithEvents btnTelegram As monstermcGuiDll.MGradientButton
    Friend WithEvents btnGitHub As monstermcGuiDll.MGradientButton
    Friend WithEvents lblNew As monstermcGuiDll.MLabel
    Friend WithEvents lnkCreate As monstermcGuiDll.MLinkLabel
    Friend WithEvents lblFooter As monstermcGuiDll.MLabel
End Class