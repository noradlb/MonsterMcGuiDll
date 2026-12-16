' monstermcGui Test Desgin Libary - Design 02: "Nova Dashboard"
' Built only with monstermcGui controls. Add a Form named FormNovaDashboard and replace its Designer file with this one.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormNovaDashboard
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
        Me.cardSide = New monstermcGuiDll.MContainer()
        Me.lblBrand = New monstermcGuiDll.MLabel()
        Me.lblBrandSub = New monstermcGuiDll.MLabel()
        Me.sepSide1 = New monstermcGuiDll.MHSeparator()
        Me.btnNavHome = New monstermcGuiDll.MGradientButton()
        Me.btnNavStats = New monstermcGuiDll.MGradientButton()
        Me.btnNavTeam = New monstermcGuiDll.MGradientButton()
        Me.btnNavFiles = New monstermcGuiDll.MGradientButton()
        Me.btnNavSet = New monstermcGuiDll.MGradientButton()
        Me.sepSide2 = New monstermcGuiDll.MHSeparator()
        Me.lblPlan = New monstermcGuiDll.MLabel()
        Me.barStorage = New monstermcGuiDll.MCircleProgressBar()
        Me.btnUpgrade = New monstermcGuiDll.MGradientButton()
        Me.txtSearch = New monstermcGuiDll.MTextBox()
        Me.lblUser = New monstermcGuiDll.MLabel()
        Me.lblRole = New monstermcGuiDll.MLabel()
        Me.btnNotify = New monstermcGuiDll.MGradientButton()
        Me.lblHello = New monstermcGuiDll.MLabel()
        Me.lblHelloSub = New monstermcGuiDll.MLabel()
        Me.cardStatA = New monstermcGuiDll.MContainer()
        Me.lblStatTA = New monstermcGuiDll.MLabel()
        Me.lblStatVA = New monstermcGuiDll.MLabel()
        Me.lblStatDA = New monstermcGuiDll.MLabel()
        Me.ringStatA = New monstermcGuiDll.MCircleProgressBar()
        Me.cardStatB = New monstermcGuiDll.MContainer()
        Me.lblStatTB = New monstermcGuiDll.MLabel()
        Me.lblStatVB = New monstermcGuiDll.MLabel()
        Me.lblStatDB = New monstermcGuiDll.MLabel()
        Me.ringStatB = New monstermcGuiDll.MCircleProgressBar()
        Me.cardStatC = New monstermcGuiDll.MContainer()
        Me.lblStatTC = New monstermcGuiDll.MLabel()
        Me.lblStatVC = New monstermcGuiDll.MLabel()
        Me.lblStatDC = New monstermcGuiDll.MLabel()
        Me.ringStatC = New monstermcGuiDll.MCircleProgressBar()
        Me.cardSet = New monstermcGuiDll.MContainer()
        Me.lblSetT = New monstermcGuiDll.MLabel()
        Me.sepSet = New monstermcGuiDll.MHSeparator()
        Me.lblSw0 = New monstermcGuiDll.MLabel()
        Me.swQuick0 = New monstermcGuiDll.MToggleSwitch()
        Me.lblSw1 = New monstermcGuiDll.MLabel()
        Me.swQuick1 = New monstermcGuiDll.MToggleSwitch()
        Me.lblSw2 = New monstermcGuiDll.MLabel()
        Me.swQuick2 = New monstermcGuiDll.MToggleSwitch()
        Me.lblSw3 = New monstermcGuiDll.MLabel()
        Me.swQuick3 = New monstermcGuiDll.MToggleSwitch()
        Me.lblSw4 = New monstermcGuiDll.MLabel()
        Me.swQuick4 = New monstermcGuiDll.MToggleSwitch()
        Me.cardAct = New monstermcGuiDll.MContainer()
        Me.lblActT = New monstermcGuiDll.MLabel()
        Me.sepAct = New monstermcGuiDll.MHSeparator()
        Me.txtProject = New monstermcGuiDll.MTextBox()
        Me.txtOwner = New monstermcGuiDll.MTextBox()
        Me.txtPassP = New monstermcGuiDll.MTextBox()
        Me.btnCreate = New monstermcGuiDll.MGradientButton()
        Me.lblActHint = New monstermcGuiDll.MLabel()
        Me.lblFoot = New monstermcGuiDll.MLabel()
        Me.MFormThemePlus1.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.cardSide.SuspendLayout()
        Me.cardStatA.SuspendLayout()
        Me.cardStatB.SuspendLayout()
        Me.cardStatC.SuspendLayout()
        Me.cardSet.SuspendLayout()
        Me.cardAct.SuspendLayout()
        Me.SuspendLayout()
        '
        'MFormThemePlus1
        '
        Me.MFormThemePlus1.AccentColor = System.Drawing.Color.Empty
        Me.MFormThemePlus1.Animate = True
        Me.MFormThemePlus1.BackColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(16, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.MFormThemePlus1.Caption = "monstermcGui  |  Nova"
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
        Me.MFormThemePlus1.Size = New System.Drawing.Size(891, 589)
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
        Me.pnlRoot.Controls.Add(Me.cardSide)
        Me.pnlRoot.Controls.Add(Me.txtSearch)
        Me.pnlRoot.Controls.Add(Me.lblUser)
        Me.pnlRoot.Controls.Add(Me.lblRole)
        Me.pnlRoot.Controls.Add(Me.btnNotify)
        Me.pnlRoot.Controls.Add(Me.lblHello)
        Me.pnlRoot.Controls.Add(Me.lblHelloSub)
        Me.pnlRoot.Controls.Add(Me.cardStatA)
        Me.pnlRoot.Controls.Add(Me.cardStatB)
        Me.pnlRoot.Controls.Add(Me.cardStatC)
        Me.pnlRoot.Controls.Add(Me.cardSet)
        Me.pnlRoot.Controls.Add(Me.cardAct)
        Me.pnlRoot.Controls.Add(Me.lblFoot)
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
        Me.pnlRoot.Size = New System.Drawing.Size(887, 539)
        Me.pnlRoot.TabIndex = 0
        '
        'cardSide
        '
        Me.cardSide.AccentColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardSide.BackColor = System.Drawing.Color.Transparent
        Me.cardSide.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardSide.BorderRadius = 16
        Me.cardSide.Controls.Add(Me.lblBrand)
        Me.cardSide.Controls.Add(Me.lblBrandSub)
        Me.cardSide.Controls.Add(Me.sepSide1)
        Me.cardSide.Controls.Add(Me.btnNavHome)
        Me.cardSide.Controls.Add(Me.btnNavStats)
        Me.cardSide.Controls.Add(Me.btnNavTeam)
        Me.cardSide.Controls.Add(Me.btnNavFiles)
        Me.cardSide.Controls.Add(Me.btnNavSet)
        Me.cardSide.Controls.Add(Me.sepSide2)
        Me.cardSide.Controls.Add(Me.lblPlan)
        Me.cardSide.Controls.Add(Me.barStorage)
        Me.cardSide.Controls.Add(Me.btnUpgrade)
        Me.cardSide.FillColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(12, Byte), Integer), CType(CType(14, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cardSide.FillGradientColor = System.Drawing.Color.Empty
        Me.cardSide.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.cardSide.HeaderFont = Nothing
        Me.cardSide.HeaderImage = Nothing
        Me.cardSide.HeaderTextColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.cardSide.Location = New System.Drawing.Point(14, 10)
        Me.cardSide.Name = "cardSide"
        Me.cardSide.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.cardSide.PatternColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.cardSide.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardSide.Size = New System.Drawing.Size(180, 511)
        Me.cardSide.TabIndex = 0
        '
        'lblBrand
        '
        Me.lblBrand.AnimationColor = System.Drawing.Color.Empty
        Me.lblBrand.BackGradientColor = System.Drawing.Color.Empty
        Me.lblBrand.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblBrand.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblBrand.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblBrand.GlowColor = System.Drawing.Color.Empty
        Me.lblBrand.HighlightColor = System.Drawing.Color.Empty
        Me.lblBrand.LineColor = System.Drawing.Color.Empty
        Me.lblBrand.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBrand.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBrand.Location = New System.Drawing.Point(15, 14)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.OutlineColor = System.Drawing.Color.Empty
        Me.lblBrand.ShadowColor = System.Drawing.Color.Empty
        Me.lblBrand.Size = New System.Drawing.Size(149, 29)
        Me.lblBrand.TabIndex = 0
        Me.lblBrand.Text = "NOVA"
        Me.lblBrand.TextGradientColor = System.Drawing.Color.Empty
        Me.lblBrand.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBrand.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBrand.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBrand.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblBrandSub
        '
        Me.lblBrandSub.AnimationColor = System.Drawing.Color.Empty
        Me.lblBrandSub.BackGradientColor = System.Drawing.Color.Empty
        Me.lblBrandSub.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblBrandSub.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblBrandSub.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblBrandSub.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.lblBrandSub.GlowColor = System.Drawing.Color.Empty
        Me.lblBrandSub.HighlightColor = System.Drawing.Color.Empty
        Me.lblBrandSub.LineColor = System.Drawing.Color.Empty
        Me.lblBrandSub.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBrandSub.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBrandSub.Location = New System.Drawing.Point(15, 42)
        Me.lblBrandSub.Name = "lblBrandSub"
        Me.lblBrandSub.OutlineColor = System.Drawing.Color.Empty
        Me.lblBrandSub.ShadowColor = System.Drawing.Color.Empty
        Me.lblBrandSub.Size = New System.Drawing.Size(149, 17)
        Me.lblBrandSub.TabIndex = 1
        Me.lblBrandSub.Text = "control center"
        Me.lblBrandSub.TextGradientColor = System.Drawing.Color.Empty
        Me.lblBrandSub.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBrandSub.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBrandSub.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBrandSub.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepSide1
        '
        Me.sepSide1.BackColor = System.Drawing.Color.Transparent
        Me.sepSide1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepSide1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepSide1.HoverColor = System.Drawing.Color.Empty
        Me.sepSide1.Location = New System.Drawing.Point(14, 68)
        Me.sepSide1.Name = "sepSide1"
        Me.sepSide1.OrnamentColor = System.Drawing.Color.Empty
        Me.sepSide1.Size = New System.Drawing.Size(153, 9)
        Me.sepSide1.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepSide1.TabIndex = 2
        Me.sepSide1.TabStop = False
        Me.sepSide1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepSide1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepSide1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepSide1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnNavHome
        '
        Me.btnNavHome.BackColor = System.Drawing.Color.Transparent
        Me.btnNavHome.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnNavHome.BorderRadius = 12
        Me.btnNavHome.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnNavHome.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnNavHome.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnNavHome.FillColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnNavHome.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnNavHome.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnNavHome.ForeColor = System.Drawing.Color.White
        Me.btnNavHome.HoverColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnNavHome.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(195, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnNavHome.HoverTextColor = System.Drawing.Color.Empty
        Me.btnNavHome.Location = New System.Drawing.Point(14, 83)
        Me.btnNavHome.Name = "btnNavHome"
        Me.btnNavHome.PressedColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnNavHome.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(135, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnNavHome.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnNavHome.Size = New System.Drawing.Size(153, 35)
        Me.btnNavHome.TabIndex = 3
        Me.btnNavHome.Text = "Overview"
        Me.btnNavHome.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnNavHome.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnNavHome.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnNavHome.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnNavStats
        '
        Me.btnNavStats.BackColor = System.Drawing.Color.Transparent
        Me.btnNavStats.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnNavStats.BorderRadius = 12
        Me.btnNavStats.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnNavStats.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnNavStats.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnNavStats.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.btnNavStats.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.btnNavStats.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnNavStats.ForeColor = System.Drawing.Color.White
        Me.btnNavStats.HoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.btnNavStats.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnNavStats.HoverTextColor = System.Drawing.Color.Empty
        Me.btnNavStats.Location = New System.Drawing.Point(14, 125)
        Me.btnNavStats.Name = "btnNavStats"
        Me.btnNavStats.PressedColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.btnNavStats.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.btnNavStats.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnNavStats.Size = New System.Drawing.Size(153, 35)
        Me.btnNavStats.TabIndex = 4
        Me.btnNavStats.Text = "Analytics"
        Me.btnNavStats.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnNavStats.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnNavStats.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnNavStats.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnNavTeam
        '
        Me.btnNavTeam.BackColor = System.Drawing.Color.Transparent
        Me.btnNavTeam.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnNavTeam.BorderRadius = 12
        Me.btnNavTeam.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnNavTeam.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnNavTeam.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnNavTeam.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.btnNavTeam.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.btnNavTeam.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnNavTeam.ForeColor = System.Drawing.Color.White
        Me.btnNavTeam.HoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.btnNavTeam.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnNavTeam.HoverTextColor = System.Drawing.Color.Empty
        Me.btnNavTeam.Location = New System.Drawing.Point(14, 166)
        Me.btnNavTeam.Name = "btnNavTeam"
        Me.btnNavTeam.PressedColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.btnNavTeam.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.btnNavTeam.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnNavTeam.Size = New System.Drawing.Size(153, 35)
        Me.btnNavTeam.TabIndex = 5
        Me.btnNavTeam.Text = "Team"
        Me.btnNavTeam.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnNavTeam.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnNavTeam.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnNavTeam.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnNavFiles
        '
        Me.btnNavFiles.BackColor = System.Drawing.Color.Transparent
        Me.btnNavFiles.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnNavFiles.BorderRadius = 12
        Me.btnNavFiles.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnNavFiles.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnNavFiles.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnNavFiles.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.btnNavFiles.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.btnNavFiles.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnNavFiles.ForeColor = System.Drawing.Color.White
        Me.btnNavFiles.HoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.btnNavFiles.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnNavFiles.HoverTextColor = System.Drawing.Color.Empty
        Me.btnNavFiles.Location = New System.Drawing.Point(14, 208)
        Me.btnNavFiles.Name = "btnNavFiles"
        Me.btnNavFiles.PressedColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.btnNavFiles.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.btnNavFiles.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnNavFiles.Size = New System.Drawing.Size(153, 35)
        Me.btnNavFiles.TabIndex = 6
        Me.btnNavFiles.Text = "Files"
        Me.btnNavFiles.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnNavFiles.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnNavFiles.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnNavFiles.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnNavSet
        '
        Me.btnNavSet.BackColor = System.Drawing.Color.Transparent
        Me.btnNavSet.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnNavSet.BorderRadius = 12
        Me.btnNavSet.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnNavSet.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnNavSet.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnNavSet.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.btnNavSet.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.btnNavSet.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnNavSet.ForeColor = System.Drawing.Color.White
        Me.btnNavSet.HoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.btnNavSet.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnNavSet.HoverTextColor = System.Drawing.Color.Empty
        Me.btnNavSet.Location = New System.Drawing.Point(14, 250)
        Me.btnNavSet.Name = "btnNavSet"
        Me.btnNavSet.PressedColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.btnNavSet.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.btnNavSet.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnNavSet.Size = New System.Drawing.Size(153, 35)
        Me.btnNavSet.TabIndex = 7
        Me.btnNavSet.Text = "Settings"
        Me.btnNavSet.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnNavSet.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnNavSet.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnNavSet.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepSide2
        '
        Me.sepSide2.BackColor = System.Drawing.Color.Transparent
        Me.sepSide2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepSide2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepSide2.HoverColor = System.Drawing.Color.Empty
        Me.sepSide2.Location = New System.Drawing.Point(14, 305)
        Me.sepSide2.Name = "sepSide2"
        Me.sepSide2.OrnamentColor = System.Drawing.Color.Empty
        Me.sepSide2.Size = New System.Drawing.Size(153, 9)
        Me.sepSide2.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepSide2.TabIndex = 8
        Me.sepSide2.TabStop = False
        Me.sepSide2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepSide2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepSide2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepSide2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPlan
        '
        Me.lblPlan.AnimationColor = System.Drawing.Color.Empty
        Me.lblPlan.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPlan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPlan.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPlan.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPlan.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblPlan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.lblPlan.GlowColor = System.Drawing.Color.Empty
        Me.lblPlan.HighlightColor = System.Drawing.Color.Empty
        Me.lblPlan.LineColor = System.Drawing.Color.Empty
        Me.lblPlan.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPlan.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPlan.Location = New System.Drawing.Point(15, 319)
        Me.lblPlan.Name = "lblPlan"
        Me.lblPlan.OutlineColor = System.Drawing.Color.Empty
        Me.lblPlan.ShadowColor = System.Drawing.Color.Empty
        Me.lblPlan.Size = New System.Drawing.Size(149, 17)
        Me.lblPlan.TabIndex = 9
        Me.lblPlan.Text = "Storage used"
        Me.lblPlan.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPlan.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPlan.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPlan.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPlan.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'barStorage
        '
        Me.barStorage.BackColor = System.Drawing.Color.Transparent
        Me.barStorage.BarColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.barStorage.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.barStorage.BufferColor = System.Drawing.Color.Empty
        Me.barStorage.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.barStorage.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.barStorage.ForeColor = System.Drawing.Color.White
        Me.barStorage.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.barStorage.InnerColor = System.Drawing.Color.Empty
        Me.barStorage.Location = New System.Drawing.Point(51, 343)
        Me.barStorage.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.barStorage.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.barStorage.Name = "barStorage"
        Me.barStorage.Size = New System.Drawing.Size(79, 80)
        Me.barStorage.SubText = "of 50 GB"
        Me.barStorage.SubTextColor = System.Drawing.Color.Empty
        Me.barStorage.TabIndex = 10
        Me.barStorage.Thickness = 9
        Me.barStorage.TickColor = System.Drawing.Color.Empty
        Me.barStorage.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.barStorage.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.barStorage.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.barStorage.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.barStorage.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.barStorage.Value = 68.0!
        '
        'btnUpgrade
        '
        Me.btnUpgrade.BackColor = System.Drawing.Color.Transparent
        Me.btnUpgrade.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnUpgrade.BorderRadius = 12
        Me.btnUpgrade.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnUpgrade.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnUpgrade.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnUpgrade.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnUpgrade.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.btnUpgrade.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnUpgrade.ForeColor = System.Drawing.Color.White
        Me.btnUpgrade.HoverColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(175, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.btnUpgrade.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnUpgrade.HoverTextColor = System.Drawing.Color.Empty
        Me.btnUpgrade.Location = New System.Drawing.Point(14, 451)
        Me.btnUpgrade.Name = "btnUpgrade"
        Me.btnUpgrade.PressedColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.btnUpgrade.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(115, Byte), Integer))
        Me.btnUpgrade.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnUpgrade.Size = New System.Drawing.Size(153, 38)
        Me.btnUpgrade.TabIndex = 11
        Me.btnUpgrade.Text = "Upgrade plan"
        Me.btnUpgrade.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnUpgrade.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnUpgrade.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnUpgrade.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'txtSearch
        '
        Me.txtSearch.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtSearch.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtSearch.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtSearch.CornerRadius = 10
        Me.txtSearch.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.txtSearch.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtSearch.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtSearch.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtSearch.FocusFillColor = System.Drawing.Color.Empty
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtSearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtSearch.HelperColor = System.Drawing.Color.Empty
        Me.txtSearch.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtSearch.HoverFillColor = System.Drawing.Color.Empty
        Me.txtSearch.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtSearch.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtSearch.LeftIcon = monstermcGuiDll.MTextIcon.Search
        Me.txtSearch.Location = New System.Drawing.Point(207, 10)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtSearch.PlaceholderText = "Search anything..."
        Me.txtSearch.Size = New System.Drawing.Size(360, 35)
        Me.txtSearch.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtSearch.TabIndex = 1
        Me.txtSearch.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtSearch.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtSearch.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtSearch.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtSearch.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'lblUser
        '
        Me.lblUser.AnimationColor = System.Drawing.Color.Empty
        Me.lblUser.BackGradientColor = System.Drawing.Color.Empty
        Me.lblUser.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblUser.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblUser.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblUser.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblUser.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblUser.GlowColor = System.Drawing.Color.Empty
        Me.lblUser.HighlightColor = System.Drawing.Color.Empty
        Me.lblUser.LineColor = System.Drawing.Color.Empty
        Me.lblUser.LineGradientColor = System.Drawing.Color.Empty
        Me.lblUser.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblUser.Location = New System.Drawing.Point(651, 10)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.OutlineColor = System.Drawing.Color.Empty
        Me.lblUser.ShadowColor = System.Drawing.Color.Empty
        Me.lblUser.Size = New System.Drawing.Size(129, 17)
        Me.lblUser.TabIndex = 2
        Me.lblUser.Text = "Alex Morgan"
        Me.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblUser.TextGradientColor = System.Drawing.Color.Empty
        Me.lblUser.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblUser.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblUser.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblUser.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblRole
        '
        Me.lblRole.AnimationColor = System.Drawing.Color.Empty
        Me.lblRole.BackGradientColor = System.Drawing.Color.Empty
        Me.lblRole.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblRole.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblRole.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblRole.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblRole.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.lblRole.GlowColor = System.Drawing.Color.Empty
        Me.lblRole.HighlightColor = System.Drawing.Color.Empty
        Me.lblRole.LineColor = System.Drawing.Color.Empty
        Me.lblRole.LineGradientColor = System.Drawing.Color.Empty
        Me.lblRole.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblRole.Location = New System.Drawing.Point(651, 28)
        Me.lblRole.Name = "lblRole"
        Me.lblRole.OutlineColor = System.Drawing.Color.Empty
        Me.lblRole.ShadowColor = System.Drawing.Color.Empty
        Me.lblRole.Size = New System.Drawing.Size(129, 16)
        Me.lblRole.TabIndex = 3
        Me.lblRole.Text = "Administrator"
        Me.lblRole.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblRole.TextGradientColor = System.Drawing.Color.Empty
        Me.lblRole.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblRole.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblRole.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblRole.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnNotify
        '
        Me.btnNotify.BackColor = System.Drawing.Color.Transparent
        Me.btnNotify.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnNotify.BorderRadius = 12
        Me.btnNotify.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnNotify.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnNotify.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnNotify.FillColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnNotify.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnNotify.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnNotify.ForeColor = System.Drawing.Color.White
        Me.btnNotify.HoverColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnNotify.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(195, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnNotify.HoverTextColor = System.Drawing.Color.Empty
        Me.btnNotify.Location = New System.Drawing.Point(790, 10)
        Me.btnNotify.Name = "btnNotify"
        Me.btnNotify.PressedColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnNotify.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(135, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnNotify.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnNotify.Size = New System.Drawing.Size(77, 35)
        Me.btnNotify.TabIndex = 4
        Me.btnNotify.Text = "Alerts"
        Me.btnNotify.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnNotify.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnNotify.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnNotify.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblHello
        '
        Me.lblHello.AnimationColor = System.Drawing.Color.Empty
        Me.lblHello.BackGradientColor = System.Drawing.Color.Empty
        Me.lblHello.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblHello.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblHello.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblHello.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblHello.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblHello.GlowColor = System.Drawing.Color.Empty
        Me.lblHello.HighlightColor = System.Drawing.Color.Empty
        Me.lblHello.LineColor = System.Drawing.Color.Empty
        Me.lblHello.LineGradientColor = System.Drawing.Color.Empty
        Me.lblHello.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblHello.Location = New System.Drawing.Point(207, 61)
        Me.lblHello.Name = "lblHello"
        Me.lblHello.OutlineColor = System.Drawing.Color.Empty
        Me.lblHello.ShadowColor = System.Drawing.Color.Empty
        Me.lblHello.Size = New System.Drawing.Size(429, 31)
        Me.lblHello.TabIndex = 5
        Me.lblHello.Text = "Good evening, Alex"
        Me.lblHello.TextGradientColor = System.Drawing.Color.Empty
        Me.lblHello.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblHello.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblHello.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblHello.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblHelloSub
        '
        Me.lblHelloSub.AnimationColor = System.Drawing.Color.Empty
        Me.lblHelloSub.BackGradientColor = System.Drawing.Color.Empty
        Me.lblHelloSub.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblHelloSub.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblHelloSub.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblHelloSub.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblHelloSub.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.lblHelloSub.GlowColor = System.Drawing.Color.Empty
        Me.lblHelloSub.HighlightColor = System.Drawing.Color.Empty
        Me.lblHelloSub.LineColor = System.Drawing.Color.Empty
        Me.lblHelloSub.LineGradientColor = System.Drawing.Color.Empty
        Me.lblHelloSub.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblHelloSub.Location = New System.Drawing.Point(207, 90)
        Me.lblHelloSub.Name = "lblHelloSub"
        Me.lblHelloSub.OutlineColor = System.Drawing.Color.Empty
        Me.lblHelloSub.ShadowColor = System.Drawing.Color.Empty
        Me.lblHelloSub.Size = New System.Drawing.Size(429, 19)
        Me.lblHelloSub.TabIndex = 6
        Me.lblHelloSub.Text = "Here is what is happening across your workspace today."
        Me.lblHelloSub.TextGradientColor = System.Drawing.Color.Empty
        Me.lblHelloSub.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblHelloSub.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblHelloSub.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblHelloSub.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardStatA
        '
        Me.cardStatA.AccentColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardStatA.BackColor = System.Drawing.Color.Transparent
        Me.cardStatA.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardStatA.BorderRadius = 16
        Me.cardStatA.Controls.Add(Me.lblStatTA)
        Me.cardStatA.Controls.Add(Me.lblStatVA)
        Me.cardStatA.Controls.Add(Me.lblStatDA)
        Me.cardStatA.Controls.Add(Me.ringStatA)
        Me.cardStatA.FillColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(12, Byte), Integer), CType(CType(14, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cardStatA.FillGradientColor = System.Drawing.Color.Empty
        Me.cardStatA.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.cardStatA.HeaderFont = Nothing
        Me.cardStatA.HeaderImage = Nothing
        Me.cardStatA.HeaderTextColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.cardStatA.Location = New System.Drawing.Point(207, 121)
        Me.cardStatA.Name = "cardStatA"
        Me.cardStatA.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.cardStatA.PatternColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.cardStatA.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardStatA.Size = New System.Drawing.Size(209, 111)
        Me.cardStatA.TabIndex = 7
        '
        'lblStatTA
        '
        Me.lblStatTA.AnimationColor = System.Drawing.Color.Empty
        Me.lblStatTA.BackGradientColor = System.Drawing.Color.Empty
        Me.lblStatTA.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblStatTA.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblStatTA.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblStatTA.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblStatTA.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.lblStatTA.GlowColor = System.Drawing.Color.Empty
        Me.lblStatTA.HighlightColor = System.Drawing.Color.Empty
        Me.lblStatTA.LineColor = System.Drawing.Color.Empty
        Me.lblStatTA.LineGradientColor = System.Drawing.Color.Empty
        Me.lblStatTA.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblStatTA.Location = New System.Drawing.Point(15, 16)
        Me.lblStatTA.Name = "lblStatTA"
        Me.lblStatTA.OutlineColor = System.Drawing.Color.Empty
        Me.lblStatTA.ShadowColor = System.Drawing.Color.Empty
        Me.lblStatTA.Size = New System.Drawing.Size(103, 17)
        Me.lblStatTA.TabIndex = 0
        Me.lblStatTA.Text = "Revenue"
        Me.lblStatTA.TextGradientColor = System.Drawing.Color.Empty
        Me.lblStatTA.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblStatTA.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblStatTA.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStatTA.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblStatVA
        '
        Me.lblStatVA.AnimationColor = System.Drawing.Color.Empty
        Me.lblStatVA.BackGradientColor = System.Drawing.Color.Empty
        Me.lblStatVA.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblStatVA.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblStatVA.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblStatVA.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold)
        Me.lblStatVA.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblStatVA.GlowColor = System.Drawing.Color.Empty
        Me.lblStatVA.HighlightColor = System.Drawing.Color.Empty
        Me.lblStatVA.LineColor = System.Drawing.Color.Empty
        Me.lblStatVA.LineGradientColor = System.Drawing.Color.Empty
        Me.lblStatVA.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblStatVA.Location = New System.Drawing.Point(15, 38)
        Me.lblStatVA.Name = "lblStatVA"
        Me.lblStatVA.OutlineColor = System.Drawing.Color.Empty
        Me.lblStatVA.ShadowColor = System.Drawing.Color.Empty
        Me.lblStatVA.Size = New System.Drawing.Size(110, 31)
        Me.lblStatVA.TabIndex = 1
        Me.lblStatVA.Text = "$ 48.2k"
        Me.lblStatVA.TextGradientColor = System.Drawing.Color.Empty
        Me.lblStatVA.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblStatVA.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblStatVA.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStatVA.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblStatDA
        '
        Me.lblStatDA.AnimationColor = System.Drawing.Color.Empty
        Me.lblStatDA.BackGradientColor = System.Drawing.Color.Empty
        Me.lblStatDA.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblStatDA.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblStatDA.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblStatDA.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStatDA.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.lblStatDA.GlowColor = System.Drawing.Color.Empty
        Me.lblStatDA.HighlightColor = System.Drawing.Color.Empty
        Me.lblStatDA.LineColor = System.Drawing.Color.Empty
        Me.lblStatDA.LineGradientColor = System.Drawing.Color.Empty
        Me.lblStatDA.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblStatDA.Location = New System.Drawing.Point(15, 73)
        Me.lblStatDA.Name = "lblStatDA"
        Me.lblStatDA.OutlineColor = System.Drawing.Color.Empty
        Me.lblStatDA.ShadowColor = System.Drawing.Color.Empty
        Me.lblStatDA.Size = New System.Drawing.Size(110, 17)
        Me.lblStatDA.TabIndex = 2
        Me.lblStatDA.Text = "vs last week"
        Me.lblStatDA.TextGradientColor = System.Drawing.Color.Empty
        Me.lblStatDA.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblStatDA.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblStatDA.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStatDA.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ringStatA
        '
        Me.ringStatA.BackColor = System.Drawing.Color.Transparent
        Me.ringStatA.BarColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ringStatA.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ringStatA.BufferColor = System.Drawing.Color.Empty
        Me.ringStatA.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ringStatA.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.ringStatA.ForeColor = System.Drawing.Color.White
        Me.ringStatA.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.ringStatA.InnerColor = System.Drawing.Color.Empty
        Me.ringStatA.Location = New System.Drawing.Point(117, 16)
        Me.ringStatA.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.ringStatA.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.ringStatA.Name = "ringStatA"
        Me.ringStatA.Size = New System.Drawing.Size(79, 80)
        Me.ringStatA.SubTextColor = System.Drawing.Color.Empty
        Me.ringStatA.TabIndex = 3
        Me.ringStatA.Thickness = 9
        Me.ringStatA.TickColor = System.Drawing.Color.Empty
        Me.ringStatA.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ringStatA.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ringStatA.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ringStatA.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.ringStatA.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.ringStatA.Value = 82.0!
        '
        'cardStatB
        '
        Me.cardStatB.AccentColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardStatB.BackColor = System.Drawing.Color.Transparent
        Me.cardStatB.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardStatB.BorderRadius = 16
        Me.cardStatB.Controls.Add(Me.lblStatTB)
        Me.cardStatB.Controls.Add(Me.lblStatVB)
        Me.cardStatB.Controls.Add(Me.lblStatDB)
        Me.cardStatB.Controls.Add(Me.ringStatB)
        Me.cardStatB.FillColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(12, Byte), Integer), CType(CType(14, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cardStatB.FillGradientColor = System.Drawing.Color.Empty
        Me.cardStatB.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.cardStatB.HeaderFont = Nothing
        Me.cardStatB.HeaderImage = Nothing
        Me.cardStatB.HeaderTextColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.cardStatB.Location = New System.Drawing.Point(429, 121)
        Me.cardStatB.Name = "cardStatB"
        Me.cardStatB.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.cardStatB.PatternColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.cardStatB.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardStatB.Size = New System.Drawing.Size(209, 111)
        Me.cardStatB.TabIndex = 8
        '
        'lblStatTB
        '
        Me.lblStatTB.AnimationColor = System.Drawing.Color.Empty
        Me.lblStatTB.BackGradientColor = System.Drawing.Color.Empty
        Me.lblStatTB.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblStatTB.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblStatTB.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblStatTB.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblStatTB.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.lblStatTB.GlowColor = System.Drawing.Color.Empty
        Me.lblStatTB.HighlightColor = System.Drawing.Color.Empty
        Me.lblStatTB.LineColor = System.Drawing.Color.Empty
        Me.lblStatTB.LineGradientColor = System.Drawing.Color.Empty
        Me.lblStatTB.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblStatTB.Location = New System.Drawing.Point(15, 16)
        Me.lblStatTB.Name = "lblStatTB"
        Me.lblStatTB.OutlineColor = System.Drawing.Color.Empty
        Me.lblStatTB.ShadowColor = System.Drawing.Color.Empty
        Me.lblStatTB.Size = New System.Drawing.Size(103, 17)
        Me.lblStatTB.TabIndex = 0
        Me.lblStatTB.Text = "Active users"
        Me.lblStatTB.TextGradientColor = System.Drawing.Color.Empty
        Me.lblStatTB.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblStatTB.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblStatTB.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStatTB.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblStatVB
        '
        Me.lblStatVB.AnimationColor = System.Drawing.Color.Empty
        Me.lblStatVB.BackGradientColor = System.Drawing.Color.Empty
        Me.lblStatVB.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblStatVB.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblStatVB.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblStatVB.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold)
        Me.lblStatVB.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblStatVB.GlowColor = System.Drawing.Color.Empty
        Me.lblStatVB.HighlightColor = System.Drawing.Color.Empty
        Me.lblStatVB.LineColor = System.Drawing.Color.Empty
        Me.lblStatVB.LineGradientColor = System.Drawing.Color.Empty
        Me.lblStatVB.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblStatVB.Location = New System.Drawing.Point(15, 38)
        Me.lblStatVB.Name = "lblStatVB"
        Me.lblStatVB.OutlineColor = System.Drawing.Color.Empty
        Me.lblStatVB.ShadowColor = System.Drawing.Color.Empty
        Me.lblStatVB.Size = New System.Drawing.Size(110, 31)
        Me.lblStatVB.TabIndex = 1
        Me.lblStatVB.Text = "12,480"
        Me.lblStatVB.TextGradientColor = System.Drawing.Color.Empty
        Me.lblStatVB.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblStatVB.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblStatVB.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStatVB.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblStatDB
        '
        Me.lblStatDB.AnimationColor = System.Drawing.Color.Empty
        Me.lblStatDB.BackGradientColor = System.Drawing.Color.Empty
        Me.lblStatDB.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblStatDB.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblStatDB.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblStatDB.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStatDB.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.lblStatDB.GlowColor = System.Drawing.Color.Empty
        Me.lblStatDB.HighlightColor = System.Drawing.Color.Empty
        Me.lblStatDB.LineColor = System.Drawing.Color.Empty
        Me.lblStatDB.LineGradientColor = System.Drawing.Color.Empty
        Me.lblStatDB.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblStatDB.Location = New System.Drawing.Point(15, 73)
        Me.lblStatDB.Name = "lblStatDB"
        Me.lblStatDB.OutlineColor = System.Drawing.Color.Empty
        Me.lblStatDB.ShadowColor = System.Drawing.Color.Empty
        Me.lblStatDB.Size = New System.Drawing.Size(110, 17)
        Me.lblStatDB.TabIndex = 2
        Me.lblStatDB.Text = "vs last week"
        Me.lblStatDB.TextGradientColor = System.Drawing.Color.Empty
        Me.lblStatDB.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblStatDB.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblStatDB.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStatDB.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ringStatB
        '
        Me.ringStatB.BackColor = System.Drawing.Color.Transparent
        Me.ringStatB.BarColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.ringStatB.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ringStatB.BufferColor = System.Drawing.Color.Empty
        Me.ringStatB.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ringStatB.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.ringStatB.ForeColor = System.Drawing.Color.White
        Me.ringStatB.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.ringStatB.InnerColor = System.Drawing.Color.Empty
        Me.ringStatB.Location = New System.Drawing.Point(117, 16)
        Me.ringStatB.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.ringStatB.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.ringStatB.Name = "ringStatB"
        Me.ringStatB.Size = New System.Drawing.Size(79, 80)
        Me.ringStatB.SubTextColor = System.Drawing.Color.Empty
        Me.ringStatB.TabIndex = 3
        Me.ringStatB.Thickness = 9
        Me.ringStatB.TickColor = System.Drawing.Color.Empty
        Me.ringStatB.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ringStatB.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ringStatB.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ringStatB.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.ringStatB.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.ringStatB.Value = 64.0!
        '
        'cardStatC
        '
        Me.cardStatC.AccentColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardStatC.BackColor = System.Drawing.Color.Transparent
        Me.cardStatC.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardStatC.BorderRadius = 16
        Me.cardStatC.Controls.Add(Me.lblStatTC)
        Me.cardStatC.Controls.Add(Me.lblStatVC)
        Me.cardStatC.Controls.Add(Me.lblStatDC)
        Me.cardStatC.Controls.Add(Me.ringStatC)
        Me.cardStatC.FillColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(12, Byte), Integer), CType(CType(14, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cardStatC.FillGradientColor = System.Drawing.Color.Empty
        Me.cardStatC.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.cardStatC.HeaderFont = Nothing
        Me.cardStatC.HeaderImage = Nothing
        Me.cardStatC.HeaderTextColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.cardStatC.Location = New System.Drawing.Point(650, 121)
        Me.cardStatC.Name = "cardStatC"
        Me.cardStatC.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.cardStatC.PatternColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.cardStatC.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardStatC.Size = New System.Drawing.Size(209, 111)
        Me.cardStatC.TabIndex = 9
        '
        'lblStatTC
        '
        Me.lblStatTC.AnimationColor = System.Drawing.Color.Empty
        Me.lblStatTC.BackGradientColor = System.Drawing.Color.Empty
        Me.lblStatTC.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblStatTC.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblStatTC.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblStatTC.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblStatTC.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.lblStatTC.GlowColor = System.Drawing.Color.Empty
        Me.lblStatTC.HighlightColor = System.Drawing.Color.Empty
        Me.lblStatTC.LineColor = System.Drawing.Color.Empty
        Me.lblStatTC.LineGradientColor = System.Drawing.Color.Empty
        Me.lblStatTC.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblStatTC.Location = New System.Drawing.Point(15, 16)
        Me.lblStatTC.Name = "lblStatTC"
        Me.lblStatTC.OutlineColor = System.Drawing.Color.Empty
        Me.lblStatTC.ShadowColor = System.Drawing.Color.Empty
        Me.lblStatTC.Size = New System.Drawing.Size(103, 17)
        Me.lblStatTC.TabIndex = 0
        Me.lblStatTC.Text = "Conversion"
        Me.lblStatTC.TextGradientColor = System.Drawing.Color.Empty
        Me.lblStatTC.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblStatTC.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblStatTC.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStatTC.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblStatVC
        '
        Me.lblStatVC.AnimationColor = System.Drawing.Color.Empty
        Me.lblStatVC.BackGradientColor = System.Drawing.Color.Empty
        Me.lblStatVC.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblStatVC.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblStatVC.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblStatVC.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold)
        Me.lblStatVC.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblStatVC.GlowColor = System.Drawing.Color.Empty
        Me.lblStatVC.HighlightColor = System.Drawing.Color.Empty
        Me.lblStatVC.LineColor = System.Drawing.Color.Empty
        Me.lblStatVC.LineGradientColor = System.Drawing.Color.Empty
        Me.lblStatVC.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblStatVC.Location = New System.Drawing.Point(15, 38)
        Me.lblStatVC.Name = "lblStatVC"
        Me.lblStatVC.OutlineColor = System.Drawing.Color.Empty
        Me.lblStatVC.ShadowColor = System.Drawing.Color.Empty
        Me.lblStatVC.Size = New System.Drawing.Size(110, 31)
        Me.lblStatVC.TabIndex = 1
        Me.lblStatVC.Text = "3.8 %"
        Me.lblStatVC.TextGradientColor = System.Drawing.Color.Empty
        Me.lblStatVC.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblStatVC.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblStatVC.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStatVC.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblStatDC
        '
        Me.lblStatDC.AnimationColor = System.Drawing.Color.Empty
        Me.lblStatDC.BackGradientColor = System.Drawing.Color.Empty
        Me.lblStatDC.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblStatDC.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblStatDC.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblStatDC.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStatDC.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.lblStatDC.GlowColor = System.Drawing.Color.Empty
        Me.lblStatDC.HighlightColor = System.Drawing.Color.Empty
        Me.lblStatDC.LineColor = System.Drawing.Color.Empty
        Me.lblStatDC.LineGradientColor = System.Drawing.Color.Empty
        Me.lblStatDC.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblStatDC.Location = New System.Drawing.Point(15, 73)
        Me.lblStatDC.Name = "lblStatDC"
        Me.lblStatDC.OutlineColor = System.Drawing.Color.Empty
        Me.lblStatDC.ShadowColor = System.Drawing.Color.Empty
        Me.lblStatDC.Size = New System.Drawing.Size(110, 17)
        Me.lblStatDC.TabIndex = 2
        Me.lblStatDC.Text = "vs last week"
        Me.lblStatDC.TextGradientColor = System.Drawing.Color.Empty
        Me.lblStatDC.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblStatDC.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblStatDC.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStatDC.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ringStatC
        '
        Me.ringStatC.BackColor = System.Drawing.Color.Transparent
        Me.ringStatC.BarColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.ringStatC.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.ringStatC.BufferColor = System.Drawing.Color.Empty
        Me.ringStatC.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ringStatC.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.ringStatC.ForeColor = System.Drawing.Color.White
        Me.ringStatC.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.ringStatC.InnerColor = System.Drawing.Color.Empty
        Me.ringStatC.Location = New System.Drawing.Point(117, 16)
        Me.ringStatC.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.ringStatC.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.ringStatC.Name = "ringStatC"
        Me.ringStatC.Size = New System.Drawing.Size(79, 80)
        Me.ringStatC.SubTextColor = System.Drawing.Color.Empty
        Me.ringStatC.TabIndex = 3
        Me.ringStatC.Thickness = 9
        Me.ringStatC.TickColor = System.Drawing.Color.Empty
        Me.ringStatC.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ringStatC.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ringStatC.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ringStatC.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.ringStatC.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.ringStatC.Value = 47.0!
        '
        'cardSet
        '
        Me.cardSet.AccentColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardSet.BackColor = System.Drawing.Color.Transparent
        Me.cardSet.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardSet.BorderRadius = 16
        Me.cardSet.Controls.Add(Me.lblSetT)
        Me.cardSet.Controls.Add(Me.sepSet)
        Me.cardSet.Controls.Add(Me.lblSw0)
        Me.cardSet.Controls.Add(Me.swQuick0)
        Me.cardSet.Controls.Add(Me.lblSw1)
        Me.cardSet.Controls.Add(Me.swQuick1)
        Me.cardSet.Controls.Add(Me.lblSw2)
        Me.cardSet.Controls.Add(Me.swQuick2)
        Me.cardSet.Controls.Add(Me.lblSw3)
        Me.cardSet.Controls.Add(Me.swQuick3)
        Me.cardSet.Controls.Add(Me.lblSw4)
        Me.cardSet.Controls.Add(Me.swQuick4)
        Me.cardSet.FillColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(12, Byte), Integer), CType(CType(14, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cardSet.FillGradientColor = System.Drawing.Color.Empty
        Me.cardSet.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.cardSet.HeaderFont = Nothing
        Me.cardSet.HeaderImage = Nothing
        Me.cardSet.HeaderTextColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.cardSet.Location = New System.Drawing.Point(207, 246)
        Me.cardSet.Name = "cardSet"
        Me.cardSet.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.cardSet.PatternColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.cardSet.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardSet.Size = New System.Drawing.Size(326, 276)
        Me.cardSet.TabIndex = 10
        '
        'lblSetT
        '
        Me.lblSetT.AnimationColor = System.Drawing.Color.Empty
        Me.lblSetT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSetT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSetT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSetT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSetT.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblSetT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSetT.GlowColor = System.Drawing.Color.Empty
        Me.lblSetT.HighlightColor = System.Drawing.Color.Empty
        Me.lblSetT.LineColor = System.Drawing.Color.Empty
        Me.lblSetT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSetT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSetT.Location = New System.Drawing.Point(17, 14)
        Me.lblSetT.Name = "lblSetT"
        Me.lblSetT.OutlineColor = System.Drawing.Color.Empty
        Me.lblSetT.ShadowColor = System.Drawing.Color.Empty
        Me.lblSetT.Size = New System.Drawing.Size(291, 23)
        Me.lblSetT.TabIndex = 0
        Me.lblSetT.Text = "Quick settings"
        Me.lblSetT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSetT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSetT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSetT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSetT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepSet
        '
        Me.sepSet.BackColor = System.Drawing.Color.Transparent
        Me.sepSet.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepSet.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepSet.HoverColor = System.Drawing.Color.Empty
        Me.sepSet.Location = New System.Drawing.Point(15, 40)
        Me.sepSet.Name = "sepSet"
        Me.sepSet.OrnamentColor = System.Drawing.Color.Empty
        Me.sepSet.Size = New System.Drawing.Size(295, 9)
        Me.sepSet.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepSet.TabIndex = 1
        Me.sepSet.TabStop = False
        Me.sepSet.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepSet.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepSet.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepSet.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblSw0
        '
        Me.lblSw0.AnimationColor = System.Drawing.Color.Empty
        Me.lblSw0.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSw0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSw0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSw0.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSw0.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblSw0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSw0.GlowColor = System.Drawing.Color.Empty
        Me.lblSw0.HighlightColor = System.Drawing.Color.Empty
        Me.lblSw0.LineColor = System.Drawing.Color.Empty
        Me.lblSw0.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSw0.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSw0.Location = New System.Drawing.Point(17, 54)
        Me.lblSw0.Name = "lblSw0"
        Me.lblSw0.OutlineColor = System.Drawing.Color.Empty
        Me.lblSw0.ShadowColor = System.Drawing.Color.Empty
        Me.lblSw0.Size = New System.Drawing.Size(214, 23)
        Me.lblSw0.TabIndex = 2
        Me.lblSw0.Text = "Email notifications"
        Me.lblSw0.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSw0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSw0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSw0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSw0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swQuick0
        '
        Me.swQuick0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swQuick0.Checked = True
        Me.swQuick0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swQuick0.GlowColor = System.Drawing.Color.Empty
        Me.swQuick0.LabelColor = System.Drawing.Color.Empty
        Me.swQuick0.Location = New System.Drawing.Point(266, 54)
        Me.swQuick0.Name = "swQuick0"
        Me.swQuick0.Size = New System.Drawing.Size(43, 23)
        Me.swQuick0.TabIndex = 3
        Me.swQuick0.TextColor = System.Drawing.Color.White
        Me.swQuick0.ThumbColorOff = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.swQuick0.ThumbColorOn = System.Drawing.Color.Empty
        Me.swQuick0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swQuick0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swQuick0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swQuick0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swQuick0.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.swQuick0.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(255, Byte), Integer))
        '
        'lblSw1
        '
        Me.lblSw1.AnimationColor = System.Drawing.Color.Empty
        Me.lblSw1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSw1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSw1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSw1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSw1.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblSw1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSw1.GlowColor = System.Drawing.Color.Empty
        Me.lblSw1.HighlightColor = System.Drawing.Color.Empty
        Me.lblSw1.LineColor = System.Drawing.Color.Empty
        Me.lblSw1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSw1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSw1.Location = New System.Drawing.Point(17, 97)
        Me.lblSw1.Name = "lblSw1"
        Me.lblSw1.OutlineColor = System.Drawing.Color.Empty
        Me.lblSw1.ShadowColor = System.Drawing.Color.Empty
        Me.lblSw1.Size = New System.Drawing.Size(214, 23)
        Me.lblSw1.TabIndex = 4
        Me.lblSw1.Text = "Two-factor sign in"
        Me.lblSw1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSw1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSw1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSw1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSw1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swQuick1
        '
        Me.swQuick1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swQuick1.Checked = True
        Me.swQuick1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swQuick1.GlowColor = System.Drawing.Color.Empty
        Me.swQuick1.LabelColor = System.Drawing.Color.Empty
        Me.swQuick1.Location = New System.Drawing.Point(266, 97)
        Me.swQuick1.Name = "swQuick1"
        Me.swQuick1.Size = New System.Drawing.Size(43, 23)
        Me.swQuick1.TabIndex = 5
        Me.swQuick1.TextColor = System.Drawing.Color.White
        Me.swQuick1.ThumbColorOff = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.swQuick1.ThumbColorOn = System.Drawing.Color.Empty
        Me.swQuick1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swQuick1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swQuick1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swQuick1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swQuick1.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.swQuick1.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(255, Byte), Integer))
        '
        'lblSw2
        '
        Me.lblSw2.AnimationColor = System.Drawing.Color.Empty
        Me.lblSw2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSw2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSw2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSw2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSw2.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblSw2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSw2.GlowColor = System.Drawing.Color.Empty
        Me.lblSw2.HighlightColor = System.Drawing.Color.Empty
        Me.lblSw2.LineColor = System.Drawing.Color.Empty
        Me.lblSw2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSw2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSw2.Location = New System.Drawing.Point(17, 140)
        Me.lblSw2.Name = "lblSw2"
        Me.lblSw2.OutlineColor = System.Drawing.Color.Empty
        Me.lblSw2.ShadowColor = System.Drawing.Color.Empty
        Me.lblSw2.Size = New System.Drawing.Size(214, 23)
        Me.lblSw2.TabIndex = 6
        Me.lblSw2.Text = "Dark appearance"
        Me.lblSw2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSw2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSw2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSw2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSw2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swQuick2
        '
        Me.swQuick2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swQuick2.Checked = True
        Me.swQuick2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swQuick2.GlowColor = System.Drawing.Color.Empty
        Me.swQuick2.LabelColor = System.Drawing.Color.Empty
        Me.swQuick2.Location = New System.Drawing.Point(266, 140)
        Me.swQuick2.Name = "swQuick2"
        Me.swQuick2.Size = New System.Drawing.Size(43, 23)
        Me.swQuick2.TabIndex = 7
        Me.swQuick2.TextColor = System.Drawing.Color.White
        Me.swQuick2.ThumbColorOff = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.swQuick2.ThumbColorOn = System.Drawing.Color.Empty
        Me.swQuick2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swQuick2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swQuick2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swQuick2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swQuick2.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.swQuick2.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(255, Byte), Integer))
        '
        'lblSw3
        '
        Me.lblSw3.AnimationColor = System.Drawing.Color.Empty
        Me.lblSw3.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSw3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSw3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSw3.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSw3.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblSw3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSw3.GlowColor = System.Drawing.Color.Empty
        Me.lblSw3.HighlightColor = System.Drawing.Color.Empty
        Me.lblSw3.LineColor = System.Drawing.Color.Empty
        Me.lblSw3.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSw3.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSw3.Location = New System.Drawing.Point(17, 184)
        Me.lblSw3.Name = "lblSw3"
        Me.lblSw3.OutlineColor = System.Drawing.Color.Empty
        Me.lblSw3.ShadowColor = System.Drawing.Color.Empty
        Me.lblSw3.Size = New System.Drawing.Size(214, 23)
        Me.lblSw3.TabIndex = 8
        Me.lblSw3.Text = "Auto backup"
        Me.lblSw3.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSw3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSw3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSw3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSw3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swQuick3
        '
        Me.swQuick3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swQuick3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swQuick3.GlowColor = System.Drawing.Color.Empty
        Me.swQuick3.LabelColor = System.Drawing.Color.Empty
        Me.swQuick3.Location = New System.Drawing.Point(266, 184)
        Me.swQuick3.Name = "swQuick3"
        Me.swQuick3.Size = New System.Drawing.Size(43, 23)
        Me.swQuick3.TabIndex = 9
        Me.swQuick3.TextColor = System.Drawing.Color.White
        Me.swQuick3.ThumbColorOff = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.swQuick3.ThumbColorOn = System.Drawing.Color.Empty
        Me.swQuick3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swQuick3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swQuick3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swQuick3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swQuick3.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.swQuick3.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(255, Byte), Integer))
        '
        'lblSw4
        '
        Me.lblSw4.AnimationColor = System.Drawing.Color.Empty
        Me.lblSw4.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSw4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSw4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSw4.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSw4.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblSw4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSw4.GlowColor = System.Drawing.Color.Empty
        Me.lblSw4.HighlightColor = System.Drawing.Color.Empty
        Me.lblSw4.LineColor = System.Drawing.Color.Empty
        Me.lblSw4.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSw4.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSw4.Location = New System.Drawing.Point(17, 227)
        Me.lblSw4.Name = "lblSw4"
        Me.lblSw4.OutlineColor = System.Drawing.Color.Empty
        Me.lblSw4.ShadowColor = System.Drawing.Color.Empty
        Me.lblSw4.Size = New System.Drawing.Size(214, 23)
        Me.lblSw4.TabIndex = 10
        Me.lblSw4.Text = "Share usage data"
        Me.lblSw4.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSw4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSw4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSw4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSw4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swQuick4
        '
        Me.swQuick4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swQuick4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swQuick4.GlowColor = System.Drawing.Color.Empty
        Me.swQuick4.LabelColor = System.Drawing.Color.Empty
        Me.swQuick4.Location = New System.Drawing.Point(266, 227)
        Me.swQuick4.Name = "swQuick4"
        Me.swQuick4.Size = New System.Drawing.Size(43, 23)
        Me.swQuick4.TabIndex = 11
        Me.swQuick4.TextColor = System.Drawing.Color.White
        Me.swQuick4.ThumbColorOff = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.swQuick4.ThumbColorOn = System.Drawing.Color.Empty
        Me.swQuick4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swQuick4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swQuick4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swQuick4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swQuick4.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.swQuick4.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(255, Byte), Integer))
        '
        'cardAct
        '
        Me.cardAct.AccentColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardAct.BackColor = System.Drawing.Color.Transparent
        Me.cardAct.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardAct.BorderRadius = 16
        Me.cardAct.Controls.Add(Me.lblActT)
        Me.cardAct.Controls.Add(Me.sepAct)
        Me.cardAct.Controls.Add(Me.txtProject)
        Me.cardAct.Controls.Add(Me.txtOwner)
        Me.cardAct.Controls.Add(Me.txtPassP)
        Me.cardAct.Controls.Add(Me.btnCreate)
        Me.cardAct.Controls.Add(Me.lblActHint)
        Me.cardAct.FillColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(12, Byte), Integer), CType(CType(14, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cardAct.FillGradientColor = System.Drawing.Color.Empty
        Me.cardAct.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.cardAct.HeaderFont = Nothing
        Me.cardAct.HeaderImage = Nothing
        Me.cardAct.HeaderTextColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.cardAct.Location = New System.Drawing.Point(547, 246)
        Me.cardAct.Name = "cardAct"
        Me.cardAct.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.cardAct.PatternColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.cardAct.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardAct.Size = New System.Drawing.Size(321, 276)
        Me.cardAct.TabIndex = 11
        '
        'lblActT
        '
        Me.lblActT.AnimationColor = System.Drawing.Color.Empty
        Me.lblActT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblActT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblActT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblActT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblActT.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblActT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblActT.GlowColor = System.Drawing.Color.Empty
        Me.lblActT.HighlightColor = System.Drawing.Color.Empty
        Me.lblActT.LineColor = System.Drawing.Color.Empty
        Me.lblActT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblActT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblActT.Location = New System.Drawing.Point(17, 14)
        Me.lblActT.Name = "lblActT"
        Me.lblActT.OutlineColor = System.Drawing.Color.Empty
        Me.lblActT.ShadowColor = System.Drawing.Color.Empty
        Me.lblActT.Size = New System.Drawing.Size(283, 23)
        Me.lblActT.TabIndex = 0
        Me.lblActT.Text = "Create a project"
        Me.lblActT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblActT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblActT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblActT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblActT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepAct
        '
        Me.sepAct.BackColor = System.Drawing.Color.Transparent
        Me.sepAct.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepAct.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepAct.HoverColor = System.Drawing.Color.Empty
        Me.sepAct.Location = New System.Drawing.Point(15, 40)
        Me.sepAct.Name = "sepAct"
        Me.sepAct.OrnamentColor = System.Drawing.Color.Empty
        Me.sepAct.Size = New System.Drawing.Size(290, 9)
        Me.sepAct.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepAct.TabIndex = 1
        Me.sepAct.TabStop = False
        Me.sepAct.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepAct.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepAct.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepAct.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'txtProject
        '
        Me.txtProject.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtProject.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtProject.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtProject.CornerRadius = 10
        Me.txtProject.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.txtProject.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtProject.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtProject.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtProject.FocusFillColor = System.Drawing.Color.Empty
        Me.txtProject.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtProject.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtProject.HelperColor = System.Drawing.Color.Empty
        Me.txtProject.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtProject.HoverFillColor = System.Drawing.Color.Empty
        Me.txtProject.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtProject.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtProject.LeftIcon = monstermcGuiDll.MTextIcon.Edit
        Me.txtProject.Location = New System.Drawing.Point(17, 54)
        Me.txtProject.Name = "txtProject"
        Me.txtProject.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtProject.PlaceholderText = "Project name"
        Me.txtProject.Size = New System.Drawing.Size(286, 35)
        Me.txtProject.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtProject.TabIndex = 2
        Me.txtProject.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtProject.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtProject.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtProject.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtProject.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'txtOwner
        '
        Me.txtOwner.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtOwner.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtOwner.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtOwner.CornerRadius = 10
        Me.txtOwner.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.txtOwner.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtOwner.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtOwner.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtOwner.FocusFillColor = System.Drawing.Color.Empty
        Me.txtOwner.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtOwner.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtOwner.HelperColor = System.Drawing.Color.Empty
        Me.txtOwner.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtOwner.HoverFillColor = System.Drawing.Color.Empty
        Me.txtOwner.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtOwner.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtOwner.LeftIcon = monstermcGuiDll.MTextIcon.Mail
        Me.txtOwner.Location = New System.Drawing.Point(17, 97)
        Me.txtOwner.Name = "txtOwner"
        Me.txtOwner.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtOwner.PlaceholderText = "Owner email"
        Me.txtOwner.Size = New System.Drawing.Size(286, 35)
        Me.txtOwner.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtOwner.TabIndex = 3
        Me.txtOwner.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtOwner.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtOwner.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtOwner.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtOwner.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'txtPassP
        '
        Me.txtPassP.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtPassP.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtPassP.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtPassP.CornerRadius = 10
        Me.txtPassP.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.txtPassP.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtPassP.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtPassP.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtPassP.FocusFillColor = System.Drawing.Color.Empty
        Me.txtPassP.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtPassP.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtPassP.HelperColor = System.Drawing.Color.Empty
        Me.txtPassP.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtPassP.HoverFillColor = System.Drawing.Color.Empty
        Me.txtPassP.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtPassP.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtPassP.LeftIcon = monstermcGuiDll.MTextIcon.Key
        Me.txtPassP.Location = New System.Drawing.Point(17, 140)
        Me.txtPassP.Name = "txtPassP"
        Me.txtPassP.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtPassP.PlaceholderText = "Access key"
        Me.txtPassP.ShowPasswordToggle = True
        Me.txtPassP.Size = New System.Drawing.Size(286, 35)
        Me.txtPassP.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtPassP.TabIndex = 4
        Me.txtPassP.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtPassP.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtPassP.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtPassP.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtPassP.UseSystemPasswordChar = True
        Me.txtPassP.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'btnCreate
        '
        Me.btnCreate.BackColor = System.Drawing.Color.Transparent
        Me.btnCreate.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnCreate.BorderRadius = 12
        Me.btnCreate.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnCreate.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnCreate.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnCreate.FillColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnCreate.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnCreate.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnCreate.ForeColor = System.Drawing.Color.White
        Me.btnCreate.HoverColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnCreate.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(195, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnCreate.HoverTextColor = System.Drawing.Color.Empty
        Me.btnCreate.Location = New System.Drawing.Point(17, 196)
        Me.btnCreate.Name = "btnCreate"
        Me.btnCreate.PressedColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnCreate.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(135, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnCreate.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnCreate.Size = New System.Drawing.Size(286, 40)
        Me.btnCreate.TabIndex = 5
        Me.btnCreate.Text = "Create project"
        Me.btnCreate.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnCreate.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnCreate.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnCreate.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblActHint
        '
        Me.lblActHint.AnimationColor = System.Drawing.Color.Empty
        Me.lblActHint.BackGradientColor = System.Drawing.Color.Empty
        Me.lblActHint.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblActHint.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblActHint.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblActHint.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblActHint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.lblActHint.GlowColor = System.Drawing.Color.Empty
        Me.lblActHint.HighlightColor = System.Drawing.Color.Empty
        Me.lblActHint.LineColor = System.Drawing.Color.Empty
        Me.lblActHint.LineGradientColor = System.Drawing.Color.Empty
        Me.lblActHint.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblActHint.Location = New System.Drawing.Point(17, 243)
        Me.lblActHint.Name = "lblActHint"
        Me.lblActHint.OutlineColor = System.Drawing.Color.Empty
        Me.lblActHint.ShadowColor = System.Drawing.Color.Empty
        Me.lblActHint.Size = New System.Drawing.Size(286, 19)
        Me.lblActHint.TabIndex = 6
        Me.lblActHint.Text = "Projects are private until you share them."
        Me.lblActHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblActHint.TextGradientColor = System.Drawing.Color.Empty
        Me.lblActHint.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblActHint.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblActHint.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblActHint.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblFoot
        '
        Me.lblFoot.AnimationColor = System.Drawing.Color.Empty
        Me.lblFoot.BackGradientColor = System.Drawing.Color.Empty
        Me.lblFoot.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblFoot.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblFoot.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblFoot.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblFoot.ForeColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(135, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblFoot.GlowColor = System.Drawing.Color.Empty
        Me.lblFoot.HighlightColor = System.Drawing.Color.Empty
        Me.lblFoot.LineColor = System.Drawing.Color.Empty
        Me.lblFoot.LineGradientColor = System.Drawing.Color.Empty
        Me.lblFoot.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblFoot.Location = New System.Drawing.Point(207, 529)
        Me.lblFoot.Name = "lblFoot"
        Me.lblFoot.OutlineColor = System.Drawing.Color.Empty
        Me.lblFoot.ShadowColor = System.Drawing.Color.Empty
        Me.lblFoot.Size = New System.Drawing.Size(660, 17)
        Me.lblFoot.TabIndex = 12
        Me.lblFoot.Text = "Designed with monstermcGui"
        Me.lblFoot.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblFoot.TextGradientColor = System.Drawing.Color.Empty
        Me.lblFoot.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblFoot.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblFoot.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblFoot.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'FormNovaDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(16, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(891, 589)
        Me.Controls.Add(Me.MFormThemePlus1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormNovaDashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Nova Dashboard"
        Me.MFormThemePlus1.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.cardSide.ResumeLayout(False)
        Me.cardStatA.ResumeLayout(False)
        Me.cardStatB.ResumeLayout(False)
        Me.cardStatC.ResumeLayout(False)
        Me.cardSet.ResumeLayout(False)
        Me.cardAct.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents MFormThemePlus1 As monstermcGuiDll.MFormThemePlus
    Friend WithEvents pnlRoot As monstermcGuiDll.MContainer
    Friend WithEvents cardSide As monstermcGuiDll.MContainer
    Friend WithEvents lblBrand As monstermcGuiDll.MLabel
    Friend WithEvents lblBrandSub As monstermcGuiDll.MLabel
    Friend WithEvents sepSide1 As monstermcGuiDll.MHSeparator
    Friend WithEvents btnNavHome As monstermcGuiDll.MGradientButton
    Friend WithEvents btnNavStats As monstermcGuiDll.MGradientButton
    Friend WithEvents btnNavTeam As monstermcGuiDll.MGradientButton
    Friend WithEvents btnNavFiles As monstermcGuiDll.MGradientButton
    Friend WithEvents btnNavSet As monstermcGuiDll.MGradientButton
    Friend WithEvents sepSide2 As monstermcGuiDll.MHSeparator
    Friend WithEvents lblPlan As monstermcGuiDll.MLabel
    Friend WithEvents barStorage As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents btnUpgrade As monstermcGuiDll.MGradientButton
    Friend WithEvents txtSearch As monstermcGuiDll.MTextBox
    Friend WithEvents lblUser As monstermcGuiDll.MLabel
    Friend WithEvents lblRole As monstermcGuiDll.MLabel
    Friend WithEvents btnNotify As monstermcGuiDll.MGradientButton
    Friend WithEvents lblHello As monstermcGuiDll.MLabel
    Friend WithEvents lblHelloSub As monstermcGuiDll.MLabel
    Friend WithEvents cardStatA As monstermcGuiDll.MContainer
    Friend WithEvents lblStatTA As monstermcGuiDll.MLabel
    Friend WithEvents lblStatVA As monstermcGuiDll.MLabel
    Friend WithEvents lblStatDA As monstermcGuiDll.MLabel
    Friend WithEvents ringStatA As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents cardStatB As monstermcGuiDll.MContainer
    Friend WithEvents lblStatTB As monstermcGuiDll.MLabel
    Friend WithEvents lblStatVB As monstermcGuiDll.MLabel
    Friend WithEvents lblStatDB As monstermcGuiDll.MLabel
    Friend WithEvents ringStatB As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents cardStatC As monstermcGuiDll.MContainer
    Friend WithEvents lblStatTC As monstermcGuiDll.MLabel
    Friend WithEvents lblStatVC As monstermcGuiDll.MLabel
    Friend WithEvents lblStatDC As monstermcGuiDll.MLabel
    Friend WithEvents ringStatC As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents cardSet As monstermcGuiDll.MContainer
    Friend WithEvents lblSetT As monstermcGuiDll.MLabel
    Friend WithEvents sepSet As monstermcGuiDll.MHSeparator
    Friend WithEvents lblSw0 As monstermcGuiDll.MLabel
    Friend WithEvents swQuick0 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblSw1 As monstermcGuiDll.MLabel
    Friend WithEvents swQuick1 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblSw2 As monstermcGuiDll.MLabel
    Friend WithEvents swQuick2 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblSw3 As monstermcGuiDll.MLabel
    Friend WithEvents swQuick3 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblSw4 As monstermcGuiDll.MLabel
    Friend WithEvents swQuick4 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents cardAct As monstermcGuiDll.MContainer
    Friend WithEvents lblActT As monstermcGuiDll.MLabel
    Friend WithEvents sepAct As monstermcGuiDll.MHSeparator
    Friend WithEvents txtProject As monstermcGuiDll.MTextBox
    Friend WithEvents txtOwner As monstermcGuiDll.MTextBox
    Friend WithEvents txtPassP As monstermcGuiDll.MTextBox
    Friend WithEvents btnCreate As monstermcGuiDll.MGradientButton
    Friend WithEvents lblActHint As monstermcGuiDll.MLabel
    Friend WithEvents lblFoot As monstermcGuiDll.MLabel
End Class