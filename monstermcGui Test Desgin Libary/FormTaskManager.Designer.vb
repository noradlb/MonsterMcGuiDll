' monstermcGui Test Desgin Libary - Design 09: "Task Manager" (dark, frameless, no theme frame)
' Window chrome is built from standalone components: MGradientPanel + MPanel header + MControlBox + MShadowForm + MResizeForm + MDragControl + MCloseForm.
' Add a Form named FormTaskManager and replace its Designer file with this one.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormTaskManager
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
        Me.components = New System.ComponentModel.Container()
        Me.bg = New monstermcGuiDll.MGradientPanel()
        Me.header = New monstermcGuiDll.MPanel()
        Me.avBrand = New monstermcGuiDll.MCircleButton()
        Me.lblBrand = New monstermcGuiDll.MLabel()
        Me.txtSearch = New monstermcGuiDll.MTextBox()
        Me.ctlBox = New monstermcGuiDll.MControlBox()
        Me.pnlRoot = New monstermcGuiDll.MContainer()
        Me.rail = New monstermcGuiDll.MPanel()
        Me.nav0 = New monstermcGuiDll.MGradientButton()
        Me.nav1 = New monstermcGuiDll.MGradientButton()
        Me.nav2 = New monstermcGuiDll.MGradientButton()
        Me.nav3 = New monstermcGuiDll.MGradientButton()
        Me.nav4 = New monstermcGuiDll.MGradientButton()
        Me.nav5 = New monstermcGuiDll.MGradientButton()
        Me.nav6 = New monstermcGuiDll.MGradientButton()
        Me.navSet = New monstermcGuiDll.MGradientButton()
        Me.cardProc = New monstermcGuiDll.MPanel()
        Me.lblProcT = New monstermcGuiDll.MLabel()
        Me.btnRunTask = New monstermcGuiDll.MGradientButton()
        Me.btnEndTask = New monstermcGuiDll.MGradientButton()
        Me.sepProc = New monstermcGuiDll.MHSeparator()
        Me.hl0 = New monstermcGuiDll.MLabel()
        Me.hl1 = New monstermcGuiDll.MLabel()
        Me.hp2 = New monstermcGuiDll.MLabel()
        Me.hl2 = New monstermcGuiDll.MLabel()
        Me.hp3 = New monstermcGuiDll.MLabel()
        Me.hl3 = New monstermcGuiDll.MLabel()
        Me.hp4 = New monstermcGuiDll.MLabel()
        Me.hl4 = New monstermcGuiDll.MLabel()
        Me.hp5 = New monstermcGuiDll.MLabel()
        Me.hl5 = New monstermcGuiDll.MLabel()
        Me.pr0 = New monstermcGuiDll.MPanel()
        Me.av0 = New monstermcGuiDll.MCircleButton()
        Me.nm0 = New monstermcGuiDll.MLabel()
        Me.st0 = New monstermcGuiDll.MLabel()
        Me.cc0 = New monstermcGuiDll.MLabel()
        Me.cm0 = New monstermcGuiDll.MLabel()
        Me.cd0 = New monstermcGuiDll.MLabel()
        Me.cn0 = New monstermcGuiDll.MLabel()
        Me.pr1 = New monstermcGuiDll.MPanel()
        Me.av1 = New monstermcGuiDll.MCircleButton()
        Me.nm1 = New monstermcGuiDll.MLabel()
        Me.st1 = New monstermcGuiDll.MLabel()
        Me.cc1 = New monstermcGuiDll.MLabel()
        Me.cm1 = New monstermcGuiDll.MLabel()
        Me.cd1 = New monstermcGuiDll.MLabel()
        Me.cn1 = New monstermcGuiDll.MLabel()
        Me.pr2 = New monstermcGuiDll.MPanel()
        Me.av2 = New monstermcGuiDll.MCircleButton()
        Me.nm2 = New monstermcGuiDll.MLabel()
        Me.st2 = New monstermcGuiDll.MLabel()
        Me.cc2 = New monstermcGuiDll.MLabel()
        Me.cm2 = New monstermcGuiDll.MLabel()
        Me.cd2 = New monstermcGuiDll.MLabel()
        Me.cn2 = New monstermcGuiDll.MLabel()
        Me.pr3 = New monstermcGuiDll.MPanel()
        Me.av3 = New monstermcGuiDll.MCircleButton()
        Me.nm3 = New monstermcGuiDll.MLabel()
        Me.st3 = New monstermcGuiDll.MLabel()
        Me.cc3 = New monstermcGuiDll.MLabel()
        Me.cm3 = New monstermcGuiDll.MLabel()
        Me.cd3 = New monstermcGuiDll.MLabel()
        Me.cn3 = New monstermcGuiDll.MLabel()
        Me.pr4 = New monstermcGuiDll.MPanel()
        Me.av4 = New monstermcGuiDll.MCircleButton()
        Me.nm4 = New monstermcGuiDll.MLabel()
        Me.st4 = New monstermcGuiDll.MLabel()
        Me.cc4 = New monstermcGuiDll.MLabel()
        Me.cm4 = New monstermcGuiDll.MLabel()
        Me.cd4 = New monstermcGuiDll.MLabel()
        Me.cn4 = New monstermcGuiDll.MLabel()
        Me.pr5 = New monstermcGuiDll.MPanel()
        Me.av5 = New monstermcGuiDll.MCircleButton()
        Me.nm5 = New monstermcGuiDll.MLabel()
        Me.st5 = New monstermcGuiDll.MLabel()
        Me.cc5 = New monstermcGuiDll.MLabel()
        Me.cm5 = New monstermcGuiDll.MLabel()
        Me.cd5 = New monstermcGuiDll.MLabel()
        Me.cn5 = New monstermcGuiDll.MLabel()
        Me.pr6 = New monstermcGuiDll.MPanel()
        Me.av6 = New monstermcGuiDll.MCircleButton()
        Me.nm6 = New monstermcGuiDll.MLabel()
        Me.st6 = New monstermcGuiDll.MLabel()
        Me.cc6 = New monstermcGuiDll.MLabel()
        Me.cm6 = New monstermcGuiDll.MLabel()
        Me.cd6 = New monstermcGuiDll.MLabel()
        Me.cn6 = New monstermcGuiDll.MLabel()
        Me.pr7 = New monstermcGuiDll.MPanel()
        Me.av7 = New monstermcGuiDll.MCircleButton()
        Me.nm7 = New monstermcGuiDll.MLabel()
        Me.st7 = New monstermcGuiDll.MLabel()
        Me.cc7 = New monstermcGuiDll.MLabel()
        Me.cm7 = New monstermcGuiDll.MLabel()
        Me.cd7 = New monstermcGuiDll.MLabel()
        Me.cn7 = New monstermcGuiDll.MLabel()
        Me.pr8 = New monstermcGuiDll.MPanel()
        Me.av8 = New monstermcGuiDll.MCircleButton()
        Me.nm8 = New monstermcGuiDll.MLabel()
        Me.st8 = New monstermcGuiDll.MLabel()
        Me.cc8 = New monstermcGuiDll.MLabel()
        Me.cm8 = New monstermcGuiDll.MLabel()
        Me.cd8 = New monstermcGuiDll.MLabel()
        Me.cn8 = New monstermcGuiDll.MLabel()
        Me.pr9 = New monstermcGuiDll.MPanel()
        Me.av9 = New monstermcGuiDll.MCircleButton()
        Me.nm9 = New monstermcGuiDll.MLabel()
        Me.st9 = New monstermcGuiDll.MLabel()
        Me.cc9 = New monstermcGuiDll.MLabel()
        Me.cm9 = New monstermcGuiDll.MLabel()
        Me.cd9 = New monstermcGuiDll.MLabel()
        Me.cn9 = New monstermcGuiDll.MLabel()
        Me.pr10 = New monstermcGuiDll.MPanel()
        Me.av10 = New monstermcGuiDll.MCircleButton()
        Me.nm10 = New monstermcGuiDll.MLabel()
        Me.st10 = New monstermcGuiDll.MLabel()
        Me.cc10 = New monstermcGuiDll.MLabel()
        Me.cm10 = New monstermcGuiDll.MLabel()
        Me.cd10 = New monstermcGuiDll.MLabel()
        Me.cn10 = New monstermcGuiDll.MLabel()
        Me.cardPerf = New monstermcGuiDll.MPanel()
        Me.lblPerfT = New monstermcGuiDll.MLabel()
        Me.lblCpuM = New monstermcGuiDll.MLabel()
        Me.gaCpu = New monstermcGuiDll.MRadialGauge()
        Me.lblSpd = New monstermcGuiDll.MLabel()
        Me.lblSpd2 = New monstermcGuiDll.MLabel()
        Me.lblProcN = New monstermcGuiDll.MLabel()
        Me.lblProcN2 = New monstermcGuiDll.MLabel()
        Me.gb0 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb1 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb2 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb3 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb4 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb5 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb6 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb7 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb8 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb9 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb10 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb11 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb12 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb13 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb14 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb15 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb16 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb17 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb18 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb19 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb20 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb21 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb22 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb23 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb24 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb25 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb26 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb27 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb28 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb29 = New monstermcGuiDll.MVerticalProgressBar()
        Me.lblGr = New monstermcGuiDll.MLabel()
        Me.lblRs0 = New monstermcGuiDll.MLabel()
        Me.pbRs0 = New monstermcGuiDll.MProgressBar()
        Me.lblRs1 = New monstermcGuiDll.MLabel()
        Me.pbRs1 = New monstermcGuiDll.MProgressBar()
        Me.lblRs2 = New monstermcGuiDll.MLabel()
        Me.pbRs2 = New monstermcGuiDll.MProgressBar()
        Me.cardSel = New monstermcGuiDll.MPanel()
        Me.lblSelT = New monstermcGuiDll.MLabel()
        Me.plSelHi = New monstermcGuiDll.MLabel()
        Me.lblK0 = New monstermcGuiDll.MLabel()
        Me.lblV0 = New monstermcGuiDll.MLabel()
        Me.lblK1 = New monstermcGuiDll.MLabel()
        Me.lblV1 = New monstermcGuiDll.MLabel()
        Me.lblK2 = New monstermcGuiDll.MLabel()
        Me.lblV2 = New monstermcGuiDll.MLabel()
        Me.lblK3 = New monstermcGuiDll.MLabel()
        Me.lblV3 = New monstermcGuiDll.MLabel()
        Me.lblK4 = New monstermcGuiDll.MLabel()
        Me.lblV4 = New monstermcGuiDll.MLabel()
        Me.sepSel = New monstermcGuiDll.MHSeparator()
        Me.chkTop = New monstermcGuiDll.MCheckBox()
        Me.lblEff = New monstermcGuiDll.MLabel()
        Me.swEff = New monstermcGuiDll.MToggleSwitch()
        Me.btnEnd2 = New monstermcGuiDll.MGradientButton()
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.bg.SuspendLayout()
        Me.header.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.rail.SuspendLayout()
        Me.cardProc.SuspendLayout()
        Me.pr0.SuspendLayout()
        Me.pr1.SuspendLayout()
        Me.pr2.SuspendLayout()
        Me.pr3.SuspendLayout()
        Me.pr4.SuspendLayout()
        Me.pr5.SuspendLayout()
        Me.pr6.SuspendLayout()
        Me.pr7.SuspendLayout()
        Me.pr8.SuspendLayout()
        Me.pr9.SuspendLayout()
        Me.pr10.SuspendLayout()
        Me.cardPerf.SuspendLayout()
        Me.cardSel.SuspendLayout()
        Me.SuspendLayout()
        '
        'bg
        '
        Me.bg.BackColor = System.Drawing.Color.Transparent
        Me.bg.BorderColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bg.BorderGradientColor = System.Drawing.Color.Empty
        Me.bg.BorderRadius = 0
        Me.bg.Controls.Add(Me.header)
        Me.bg.Controls.Add(Me.pnlRoot)
        Me.bg.Dock = System.Windows.Forms.DockStyle.Fill
        Me.bg.EndColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.bg.GradientAngle = 135.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bg.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bg.Size = New System.Drawing.Size(1166, 711)
        Me.bg.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bg.StartColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.bg.TabIndex = 0
        Me.bg.VignetteColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        '
        'header
        '
        Me.header.BackColor = System.Drawing.Color.Transparent
        Me.header.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.header.BorderGradientColor = System.Drawing.Color.Empty
        Me.header.BorderRadius = 0
        Me.header.BorderThickness = 0
        Me.header.Controls.Add(Me.avBrand)
        Me.header.Controls.Add(Me.lblBrand)
        Me.header.Controls.Add(Me.txtSearch)
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.Elevation = 2
        Me.header.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.header.FillGradientColor = System.Drawing.Color.Empty
        Me.header.HoverBorderColor = System.Drawing.Color.Empty
        Me.header.HoverFillColor = System.Drawing.Color.Empty
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.header.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.header.ShowShadow = True
        Me.header.Size = New System.Drawing.Size(1166, 49)
        Me.header.TabIndex = 0
        '
        'avBrand
        '
        Me.avBrand.BackColor = System.Drawing.Color.Transparent
        Me.avBrand.BadgeBorderColor = System.Drawing.Color.White
        Me.avBrand.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avBrand.BadgeTextColor = System.Drawing.Color.White
        Me.avBrand.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avBrand.BorderRadius = 9999
        Me.avBrand.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avBrand.CheckedRingColor = System.Drawing.Color.Empty
        Me.avBrand.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avBrand.Circular = True
        Me.avBrand.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avBrand.ClipImage = True
        Me.avBrand.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avBrand.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avBrand.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avBrand.FillColor = System.Drawing.Color.Transparent
        Me.avBrand.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.avBrand.ForeColor = System.Drawing.Color.White
        Me.avBrand.HoverColor = System.Drawing.Color.Transparent
        Me.avBrand.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.HoverRingColor = System.Drawing.Color.Empty
        Me.avBrand.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avBrand.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avBrand.ImagePadding = 0
        Me.avBrand.Location = New System.Drawing.Point(17, 5)
        Me.avBrand.Name = "avBrand"
        Me.avBrand.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.avBrand.PressedColor = System.Drawing.Color.Transparent
        Me.avBrand.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avBrand.RingColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.avBrand.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.avBrand.RingThickness = 2
        Me.avBrand.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.Size = New System.Drawing.Size(38, 38)
        Me.avBrand.TabIndex = 0
        Me.avBrand.Text = "TM"
        Me.avBrand.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avBrand.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avBrand.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avBrand.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblBrand
        '
        Me.lblBrand.AnimationColor = System.Drawing.Color.Empty
        Me.lblBrand.BackGradientColor = System.Drawing.Color.Empty
        Me.lblBrand.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblBrand.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblBrand.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblBrand.GlowColor = System.Drawing.Color.Empty
        Me.lblBrand.HighlightColor = System.Drawing.Color.Empty
        Me.lblBrand.LineColor = System.Drawing.Color.Empty
        Me.lblBrand.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBrand.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBrand.Location = New System.Drawing.Point(65, 9)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.OutlineColor = System.Drawing.Color.Empty
        Me.lblBrand.ShadowColor = System.Drawing.Color.Empty
        Me.lblBrand.Size = New System.Drawing.Size(171, 31)
        Me.lblBrand.TabIndex = 1
        Me.lblBrand.Text = "Task Manager"
        Me.lblBrand.TextGradientColor = System.Drawing.Color.Empty
        Me.lblBrand.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBrand.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBrand.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBrand.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'txtSearch
        '
        Me.txtSearch.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtSearch.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtSearch.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtSearch.CornerRadius = 19
        Me.txtSearch.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.txtSearch.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtSearch.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtSearch.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtSearch.FocusFillColor = System.Drawing.Color.Empty
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtSearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtSearch.HelperColor = System.Drawing.Color.Empty
        Me.txtSearch.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtSearch.HoverFillColor = System.Drawing.Color.Empty
        Me.txtSearch.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtSearch.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtSearch.LeftIcon = monstermcGuiDll.MTextIcon.Search
        Me.txtSearch.Location = New System.Drawing.Point(360, 8)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtSearch.PlaceholderText = "Type a name, publisher or PID to search"
        Me.txtSearch.ShowClearButton = True
        Me.txtSearch.Size = New System.Drawing.Size(394, 33)
        Me.txtSearch.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtSearch.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtSearch.TabIndex = 2
        Me.txtSearch.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtSearch.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtSearch.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtSearch.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtSearch.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'ctlBox
        '
        Me.ctlBox.AccentColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ctlBox.BackColor = System.Drawing.Color.Transparent
        Me.ctlBox.BoxColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.ctlBox.BoxStyle = monstermcGuiDll.MControlBoxStyle.Circles
        Me.ctlBox.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ctlBox.CloseDotColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(95, Byte), Integer), CType(CType(87, Byte), Integer))
        Me.ctlBox.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.ctlBox.ClosePressedColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(14, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.ctlBox.GlyphColor = System.Drawing.Color.Empty
        Me.ctlBox.HoverColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ctlBox.Location = New System.Drawing.Point(1037, 7)
        Me.ctlBox.MaximizeDotColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ctlBox.MinimizeDotColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(188, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.ctlBox.Name = "ctlBox"
        Me.ctlBox.OutlineColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.ctlBox.PressedColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ctlBox.ShowMaximize = False
        Me.ctlBox.Size = New System.Drawing.Size(45, 35)
        Me.ctlBox.TabIndex = 3
        Me.ctlBox.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ctlBox.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ctlBox.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ctlBox.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pnlRoot
        '
        Me.pnlRoot.AccentColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlRoot.BackColor = System.Drawing.Color.Transparent
        Me.pnlRoot.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.pnlRoot.BorderRadius = 0
        Me.pnlRoot.Controls.Add(Me.rail)
        Me.pnlRoot.Controls.Add(Me.cardProc)
        Me.pnlRoot.Controls.Add(Me.cardPerf)
        Me.pnlRoot.Controls.Add(Me.cardSel)
        Me.pnlRoot.FillColor = System.Drawing.Color.Transparent
        Me.pnlRoot.FillGradientColor = System.Drawing.Color.Empty
        Me.pnlRoot.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pnlRoot.HeaderFont = Nothing
        Me.pnlRoot.HeaderImage = Nothing
        Me.pnlRoot.HeaderTextColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.pnlRoot.Location = New System.Drawing.Point(0, 49)
        Me.pnlRoot.Name = "pnlRoot"
        Me.pnlRoot.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.pnlRoot.PatternColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.pnlRoot.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pnlRoot.Size = New System.Drawing.Size(1166, 662)
        Me.pnlRoot.TabIndex = 1
        '
        'rail
        '
        Me.rail.BackColor = System.Drawing.Color.Transparent
        Me.rail.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rail.BorderGradientColor = System.Drawing.Color.Empty
        Me.rail.BorderRadius = 0
        Me.rail.BorderThickness = 0
        Me.rail.Controls.Add(Me.nav0)
        Me.rail.Controls.Add(Me.nav1)
        Me.rail.Controls.Add(Me.nav2)
        Me.rail.Controls.Add(Me.nav3)
        Me.rail.Controls.Add(Me.nav4)
        Me.rail.Controls.Add(Me.nav5)
        Me.rail.Controls.Add(Me.nav6)
        Me.rail.Controls.Add(Me.navSet)
        Me.rail.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rail.FillGradientColor = System.Drawing.Color.Empty
        Me.rail.HoverBorderColor = System.Drawing.Color.Empty
        Me.rail.HoverFillColor = System.Drawing.Color.Empty
        Me.rail.Location = New System.Drawing.Point(0, 0)
        Me.rail.Name = "rail"
        Me.rail.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rail.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rail.Size = New System.Drawing.Size(171, 662)
        Me.rail.TabIndex = 0
        '
        'nav0
        '
        Me.nav0.BackColor = System.Drawing.Color.Transparent
        Me.nav0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.nav0.BorderRadius = 12
        Me.nav0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nav0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nav0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.nav0.FillColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.nav0.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.nav0.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nav0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(10, Byte), Integer))
        Me.nav0.HoverColor = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.nav0.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(74, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.nav0.HoverTextColor = System.Drawing.Color.Empty
        Me.nav0.Location = New System.Drawing.Point(10, 14)
        Me.nav0.Name = "nav0"
        Me.nav0.PressedColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(180, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.nav0.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.nav0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav0.Size = New System.Drawing.Size(151, 36)
        Me.nav0.TabIndex = 0
        Me.nav0.Text = "   Processes"
        Me.nav0.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.nav0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nav0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nav0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nav0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nav1
        '
        Me.nav1.BackColor = System.Drawing.Color.Transparent
        Me.nav1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.nav1.BorderRadius = 12
        Me.nav1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nav1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nav1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.nav1.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.nav1.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.nav1.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.nav1.HoverColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.nav1.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.nav1.HoverTextColor = System.Drawing.Color.Empty
        Me.nav1.Location = New System.Drawing.Point(10, 57)
        Me.nav1.Name = "nav1"
        Me.nav1.PressedColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.nav1.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.nav1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav1.Size = New System.Drawing.Size(151, 36)
        Me.nav1.TabIndex = 1
        Me.nav1.Text = "   Performance"
        Me.nav1.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.nav1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nav1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nav1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nav1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nav2
        '
        Me.nav2.BackColor = System.Drawing.Color.Transparent
        Me.nav2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.nav2.BorderRadius = 12
        Me.nav2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nav2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nav2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.nav2.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.nav2.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.nav2.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.nav2.HoverColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.nav2.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.nav2.HoverTextColor = System.Drawing.Color.Empty
        Me.nav2.Location = New System.Drawing.Point(10, 101)
        Me.nav2.Name = "nav2"
        Me.nav2.PressedColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.nav2.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.nav2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav2.Size = New System.Drawing.Size(151, 36)
        Me.nav2.TabIndex = 2
        Me.nav2.Text = "   App history"
        Me.nav2.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.nav2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nav2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nav2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nav2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nav3
        '
        Me.nav3.BackColor = System.Drawing.Color.Transparent
        Me.nav3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.nav3.BorderRadius = 12
        Me.nav3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nav3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nav3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.nav3.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.nav3.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.nav3.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.nav3.HoverColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.nav3.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.nav3.HoverTextColor = System.Drawing.Color.Empty
        Me.nav3.Location = New System.Drawing.Point(10, 144)
        Me.nav3.Name = "nav3"
        Me.nav3.PressedColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.nav3.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.nav3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav3.Size = New System.Drawing.Size(151, 36)
        Me.nav3.TabIndex = 3
        Me.nav3.Text = "   Startup apps"
        Me.nav3.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.nav3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nav3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nav3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nav3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nav4
        '
        Me.nav4.BackColor = System.Drawing.Color.Transparent
        Me.nav4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.nav4.BorderRadius = 12
        Me.nav4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nav4.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nav4.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.nav4.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.nav4.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.nav4.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.nav4.HoverColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.nav4.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.nav4.HoverTextColor = System.Drawing.Color.Empty
        Me.nav4.Location = New System.Drawing.Point(10, 187)
        Me.nav4.Name = "nav4"
        Me.nav4.PressedColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.nav4.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.nav4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav4.Size = New System.Drawing.Size(151, 36)
        Me.nav4.TabIndex = 4
        Me.nav4.Text = "   Users"
        Me.nav4.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.nav4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nav4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nav4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nav4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nav5
        '
        Me.nav5.BackColor = System.Drawing.Color.Transparent
        Me.nav5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.nav5.BorderRadius = 12
        Me.nav5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nav5.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nav5.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.nav5.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.nav5.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.nav5.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.nav5.HoverColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.nav5.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.nav5.HoverTextColor = System.Drawing.Color.Empty
        Me.nav5.Location = New System.Drawing.Point(10, 231)
        Me.nav5.Name = "nav5"
        Me.nav5.PressedColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.nav5.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.nav5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav5.Size = New System.Drawing.Size(151, 36)
        Me.nav5.TabIndex = 5
        Me.nav5.Text = "   Details"
        Me.nav5.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.nav5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nav5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nav5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nav5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nav6
        '
        Me.nav6.BackColor = System.Drawing.Color.Transparent
        Me.nav6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.nav6.BorderRadius = 12
        Me.nav6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nav6.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nav6.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.nav6.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.nav6.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.nav6.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.nav6.HoverColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.nav6.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.nav6.HoverTextColor = System.Drawing.Color.Empty
        Me.nav6.Location = New System.Drawing.Point(10, 274)
        Me.nav6.Name = "nav6"
        Me.nav6.PressedColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.nav6.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.nav6.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav6.Size = New System.Drawing.Size(151, 36)
        Me.nav6.TabIndex = 6
        Me.nav6.Text = "   Services"
        Me.nav6.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.nav6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nav6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nav6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nav6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'navSet
        '
        Me.navSet.BackColor = System.Drawing.Color.Transparent
        Me.navSet.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.navSet.BorderRadius = 12
        Me.navSet.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.navSet.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.navSet.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.navSet.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.navSet.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.navSet.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.navSet.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.navSet.HoverColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.navSet.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.navSet.HoverTextColor = System.Drawing.Color.Empty
        Me.navSet.Location = New System.Drawing.Point(10, 607)
        Me.navSet.Name = "navSet"
        Me.navSet.PressedColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.navSet.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.navSet.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.navSet.Size = New System.Drawing.Size(151, 36)
        Me.navSet.TabIndex = 7
        Me.navSet.Text = "   Settings"
        Me.navSet.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.navSet.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.navSet.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.navSet.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.navSet.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardProc
        '
        Me.cardProc.BackColor = System.Drawing.Color.Transparent
        Me.cardProc.BorderColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.cardProc.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardProc.BorderRadius = 16
        Me.cardProc.Controls.Add(Me.lblProcT)
        Me.cardProc.Controls.Add(Me.btnRunTask)
        Me.cardProc.Controls.Add(Me.btnEndTask)
        Me.cardProc.Controls.Add(Me.sepProc)
        Me.cardProc.Controls.Add(Me.hl0)
        Me.cardProc.Controls.Add(Me.hl1)
        Me.cardProc.Controls.Add(Me.hp2)
        Me.cardProc.Controls.Add(Me.hl2)
        Me.cardProc.Controls.Add(Me.hp3)
        Me.cardProc.Controls.Add(Me.hl3)
        Me.cardProc.Controls.Add(Me.hp4)
        Me.cardProc.Controls.Add(Me.hl4)
        Me.cardProc.Controls.Add(Me.hp5)
        Me.cardProc.Controls.Add(Me.hl5)
        Me.cardProc.Controls.Add(Me.pr0)
        Me.cardProc.Controls.Add(Me.pr1)
        Me.cardProc.Controls.Add(Me.pr2)
        Me.cardProc.Controls.Add(Me.pr3)
        Me.cardProc.Controls.Add(Me.pr4)
        Me.cardProc.Controls.Add(Me.pr5)
        Me.cardProc.Controls.Add(Me.pr6)
        Me.cardProc.Controls.Add(Me.pr7)
        Me.cardProc.Controls.Add(Me.pr8)
        Me.cardProc.Controls.Add(Me.pr9)
        Me.cardProc.Controls.Add(Me.pr10)
        Me.cardProc.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.cardProc.FillGradientColor = System.Drawing.Color.Empty
        Me.cardProc.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardProc.HoverFillColor = System.Drawing.Color.Empty
        Me.cardProc.Location = New System.Drawing.Point(185, 10)
        Me.cardProc.Name = "cardProc"
        Me.cardProc.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardProc.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardProc.Size = New System.Drawing.Size(693, 641)
        Me.cardProc.TabIndex = 1
        '
        'lblProcT
        '
        Me.lblProcT.AnimationColor = System.Drawing.Color.Empty
        Me.lblProcT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblProcT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblProcT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblProcT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblProcT.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblProcT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblProcT.GlowColor = System.Drawing.Color.Empty
        Me.lblProcT.HighlightColor = System.Drawing.Color.Empty
        Me.lblProcT.LineColor = System.Drawing.Color.Empty
        Me.lblProcT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblProcT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblProcT.Location = New System.Drawing.Point(19, 10)
        Me.lblProcT.Name = "lblProcT"
        Me.lblProcT.OutlineColor = System.Drawing.Color.Empty
        Me.lblProcT.ShadowColor = System.Drawing.Color.Empty
        Me.lblProcT.Size = New System.Drawing.Size(171, 28)
        Me.lblProcT.TabIndex = 0
        Me.lblProcT.Text = "Processes"
        Me.lblProcT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblProcT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblProcT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblProcT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblProcT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnRunTask
        '
        Me.btnRunTask.BackColor = System.Drawing.Color.Transparent
        Me.btnRunTask.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnRunTask.BorderRadius = 10
        Me.btnRunTask.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnRunTask.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnRunTask.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnRunTask.FillColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnRunTask.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.btnRunTask.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnRunTask.ForeColor = System.Drawing.Color.White
        Me.btnRunTask.HoverColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.btnRunTask.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(62, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnRunTask.HoverTextColor = System.Drawing.Color.Empty
        Me.btnRunTask.Location = New System.Drawing.Point(403, 9)
        Me.btnRunTask.Name = "btnRunTask"
        Me.btnRunTask.PressedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnRunTask.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.btnRunTask.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnRunTask.Size = New System.Drawing.Size(129, 31)
        Me.btnRunTask.TabIndex = 1
        Me.btnRunTask.Text = "Run new task"
        Me.btnRunTask.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnRunTask.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnRunTask.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnRunTask.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnEndTask
        '
        Me.btnEndTask.BackColor = System.Drawing.Color.Transparent
        Me.btnEndTask.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnEndTask.BorderRadius = 10
        Me.btnEndTask.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnEndTask.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnEndTask.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnEndTask.FillColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnEndTask.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.btnEndTask.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnEndTask.ForeColor = System.Drawing.Color.White
        Me.btnEndTask.HoverColor = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.btnEndTask.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.btnEndTask.HoverTextColor = System.Drawing.Color.Empty
        Me.btnEndTask.Location = New System.Drawing.Point(540, 9)
        Me.btnEndTask.Name = "btnEndTask"
        Me.btnEndTask.PressedColor = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.btnEndTask.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.btnEndTask.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnEndTask.Size = New System.Drawing.Size(129, 31)
        Me.btnEndTask.TabIndex = 2
        Me.btnEndTask.Text = "End task"
        Me.btnEndTask.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnEndTask.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnEndTask.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnEndTask.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepProc
        '
        Me.sepProc.BackColor = System.Drawing.Color.Transparent
        Me.sepProc.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepProc.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepProc.HoverColor = System.Drawing.Color.Empty
        Me.sepProc.LineColor = System.Drawing.Color.FromArgb(CType(CType(62, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepProc.Location = New System.Drawing.Point(15, 47)
        Me.sepProc.Name = "sepProc"
        Me.sepProc.OrnamentColor = System.Drawing.Color.Empty
        Me.sepProc.Size = New System.Drawing.Size(662, 9)
        Me.sepProc.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepProc.TabIndex = 3
        Me.sepProc.TabStop = False
        Me.sepProc.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepProc.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepProc.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepProc.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hl0
        '
        Me.hl0.AnimationColor = System.Drawing.Color.Empty
        Me.hl0.BackGradientColor = System.Drawing.Color.Empty
        Me.hl0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.hl0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hl0.DisabledForeColor = System.Drawing.Color.Empty
        Me.hl0.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.hl0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.hl0.GlowColor = System.Drawing.Color.Empty
        Me.hl0.HighlightColor = System.Drawing.Color.Empty
        Me.hl0.LineColor = System.Drawing.Color.Empty
        Me.hl0.LineGradientColor = System.Drawing.Color.Empty
        Me.hl0.LinkHoverColor = System.Drawing.Color.Empty
        Me.hl0.Location = New System.Drawing.Point(17, 71)
        Me.hl0.Name = "hl0"
        Me.hl0.OutlineColor = System.Drawing.Color.Empty
        Me.hl0.ShadowColor = System.Drawing.Color.Empty
        Me.hl0.Size = New System.Drawing.Size(197, 17)
        Me.hl0.TabIndex = 4
        Me.hl0.Text = "Name"
        Me.hl0.TextGradientColor = System.Drawing.Color.Empty
        Me.hl0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hl0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hl0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hl0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hl1
        '
        Me.hl1.AnimationColor = System.Drawing.Color.Empty
        Me.hl1.BackGradientColor = System.Drawing.Color.Empty
        Me.hl1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.hl1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hl1.DisabledForeColor = System.Drawing.Color.Empty
        Me.hl1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.hl1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.hl1.GlowColor = System.Drawing.Color.Empty
        Me.hl1.HighlightColor = System.Drawing.Color.Empty
        Me.hl1.LineColor = System.Drawing.Color.Empty
        Me.hl1.LineGradientColor = System.Drawing.Color.Empty
        Me.hl1.LinkHoverColor = System.Drawing.Color.Empty
        Me.hl1.Location = New System.Drawing.Point(237, 71)
        Me.hl1.Name = "hl1"
        Me.hl1.OutlineColor = System.Drawing.Color.Empty
        Me.hl1.ShadowColor = System.Drawing.Color.Empty
        Me.hl1.Size = New System.Drawing.Size(72, 17)
        Me.hl1.TabIndex = 5
        Me.hl1.Text = "Status"
        Me.hl1.TextGradientColor = System.Drawing.Color.Empty
        Me.hl1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hl1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hl1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hl1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hp2
        '
        Me.hp2.AnimationColor = System.Drawing.Color.Empty
        Me.hp2.BackGradientColor = System.Drawing.Color.Empty
        Me.hp2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.hp2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hp2.DisabledForeColor = System.Drawing.Color.Empty
        Me.hp2.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.hp2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.hp2.GlowColor = System.Drawing.Color.Empty
        Me.hp2.HighlightColor = System.Drawing.Color.Empty
        Me.hp2.LineColor = System.Drawing.Color.Empty
        Me.hp2.LineGradientColor = System.Drawing.Color.Empty
        Me.hp2.LinkHoverColor = System.Drawing.Color.Empty
        Me.hp2.Location = New System.Drawing.Point(326, 54)
        Me.hp2.Name = "hp2"
        Me.hp2.OutlineColor = System.Drawing.Color.Empty
        Me.hp2.ShadowColor = System.Drawing.Color.Empty
        Me.hp2.Size = New System.Drawing.Size(72, 26)
        Me.hp2.TabIndex = 6
        Me.hp2.Text = "23%"
        Me.hp2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.hp2.TextGradientColor = System.Drawing.Color.Empty
        Me.hp2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hp2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hp2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hp2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hl2
        '
        Me.hl2.AnimationColor = System.Drawing.Color.Empty
        Me.hl2.BackGradientColor = System.Drawing.Color.Empty
        Me.hl2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.hl2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hl2.DisabledForeColor = System.Drawing.Color.Empty
        Me.hl2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.hl2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.hl2.GlowColor = System.Drawing.Color.Empty
        Me.hl2.HighlightColor = System.Drawing.Color.Empty
        Me.hl2.LineColor = System.Drawing.Color.Empty
        Me.hl2.LineGradientColor = System.Drawing.Color.Empty
        Me.hl2.LinkHoverColor = System.Drawing.Color.Empty
        Me.hl2.Location = New System.Drawing.Point(326, 80)
        Me.hl2.Name = "hl2"
        Me.hl2.OutlineColor = System.Drawing.Color.Empty
        Me.hl2.ShadowColor = System.Drawing.Color.Empty
        Me.hl2.Size = New System.Drawing.Size(72, 16)
        Me.hl2.TabIndex = 7
        Me.hl2.Text = "CPU"
        Me.hl2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.hl2.TextGradientColor = System.Drawing.Color.Empty
        Me.hl2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hl2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hl2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hl2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hp3
        '
        Me.hp3.AnimationColor = System.Drawing.Color.Empty
        Me.hp3.BackGradientColor = System.Drawing.Color.Empty
        Me.hp3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.hp3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hp3.DisabledForeColor = System.Drawing.Color.Empty
        Me.hp3.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.hp3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.hp3.GlowColor = System.Drawing.Color.Empty
        Me.hp3.HighlightColor = System.Drawing.Color.Empty
        Me.hp3.LineColor = System.Drawing.Color.Empty
        Me.hp3.LineGradientColor = System.Drawing.Color.Empty
        Me.hp3.LinkHoverColor = System.Drawing.Color.Empty
        Me.hp3.Location = New System.Drawing.Point(410, 54)
        Me.hp3.Name = "hp3"
        Me.hp3.OutlineColor = System.Drawing.Color.Empty
        Me.hp3.ShadowColor = System.Drawing.Color.Empty
        Me.hp3.Size = New System.Drawing.Size(81, 26)
        Me.hp3.TabIndex = 8
        Me.hp3.Text = "61%"
        Me.hp3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.hp3.TextGradientColor = System.Drawing.Color.Empty
        Me.hp3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hp3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hp3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hp3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hl3
        '
        Me.hl3.AnimationColor = System.Drawing.Color.Empty
        Me.hl3.BackGradientColor = System.Drawing.Color.Empty
        Me.hl3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.hl3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hl3.DisabledForeColor = System.Drawing.Color.Empty
        Me.hl3.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.hl3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.hl3.GlowColor = System.Drawing.Color.Empty
        Me.hl3.HighlightColor = System.Drawing.Color.Empty
        Me.hl3.LineColor = System.Drawing.Color.Empty
        Me.hl3.LineGradientColor = System.Drawing.Color.Empty
        Me.hl3.LinkHoverColor = System.Drawing.Color.Empty
        Me.hl3.Location = New System.Drawing.Point(410, 80)
        Me.hl3.Name = "hl3"
        Me.hl3.OutlineColor = System.Drawing.Color.Empty
        Me.hl3.ShadowColor = System.Drawing.Color.Empty
        Me.hl3.Size = New System.Drawing.Size(81, 16)
        Me.hl3.TabIndex = 9
        Me.hl3.Text = "Memory"
        Me.hl3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.hl3.TextGradientColor = System.Drawing.Color.Empty
        Me.hl3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hl3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hl3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hl3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hp4
        '
        Me.hp4.AnimationColor = System.Drawing.Color.Empty
        Me.hp4.BackGradientColor = System.Drawing.Color.Empty
        Me.hp4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.hp4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hp4.DisabledForeColor = System.Drawing.Color.Empty
        Me.hp4.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.hp4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.hp4.GlowColor = System.Drawing.Color.Empty
        Me.hp4.HighlightColor = System.Drawing.Color.Empty
        Me.hp4.LineColor = System.Drawing.Color.Empty
        Me.hp4.LineGradientColor = System.Drawing.Color.Empty
        Me.hp4.LinkHoverColor = System.Drawing.Color.Empty
        Me.hp4.Location = New System.Drawing.Point(502, 54)
        Me.hp4.Name = "hp4"
        Me.hp4.OutlineColor = System.Drawing.Color.Empty
        Me.hp4.ShadowColor = System.Drawing.Color.Empty
        Me.hp4.Size = New System.Drawing.Size(72, 26)
        Me.hp4.TabIndex = 10
        Me.hp4.Text = "2%"
        Me.hp4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.hp4.TextGradientColor = System.Drawing.Color.Empty
        Me.hp4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hp4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hp4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hp4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hl4
        '
        Me.hl4.AnimationColor = System.Drawing.Color.Empty
        Me.hl4.BackGradientColor = System.Drawing.Color.Empty
        Me.hl4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.hl4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hl4.DisabledForeColor = System.Drawing.Color.Empty
        Me.hl4.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.hl4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.hl4.GlowColor = System.Drawing.Color.Empty
        Me.hl4.HighlightColor = System.Drawing.Color.Empty
        Me.hl4.LineColor = System.Drawing.Color.Empty
        Me.hl4.LineGradientColor = System.Drawing.Color.Empty
        Me.hl4.LinkHoverColor = System.Drawing.Color.Empty
        Me.hl4.Location = New System.Drawing.Point(502, 80)
        Me.hl4.Name = "hl4"
        Me.hl4.OutlineColor = System.Drawing.Color.Empty
        Me.hl4.ShadowColor = System.Drawing.Color.Empty
        Me.hl4.Size = New System.Drawing.Size(72, 16)
        Me.hl4.TabIndex = 11
        Me.hl4.Text = "Disk"
        Me.hl4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.hl4.TextGradientColor = System.Drawing.Color.Empty
        Me.hl4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hl4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hl4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hl4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hp5
        '
        Me.hp5.AnimationColor = System.Drawing.Color.Empty
        Me.hp5.BackGradientColor = System.Drawing.Color.Empty
        Me.hp5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.hp5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hp5.DisabledForeColor = System.Drawing.Color.Empty
        Me.hp5.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.hp5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.hp5.GlowColor = System.Drawing.Color.Empty
        Me.hp5.HighlightColor = System.Drawing.Color.Empty
        Me.hp5.LineColor = System.Drawing.Color.Empty
        Me.hp5.LineGradientColor = System.Drawing.Color.Empty
        Me.hp5.LinkHoverColor = System.Drawing.Color.Empty
        Me.hp5.Location = New System.Drawing.Point(586, 54)
        Me.hp5.Name = "hp5"
        Me.hp5.OutlineColor = System.Drawing.Color.Empty
        Me.hp5.ShadowColor = System.Drawing.Color.Empty
        Me.hp5.Size = New System.Drawing.Size(86, 26)
        Me.hp5.TabIndex = 12
        Me.hp5.Text = "0%"
        Me.hp5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.hp5.TextGradientColor = System.Drawing.Color.Empty
        Me.hp5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hp5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hp5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hp5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hl5
        '
        Me.hl5.AnimationColor = System.Drawing.Color.Empty
        Me.hl5.BackGradientColor = System.Drawing.Color.Empty
        Me.hl5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.hl5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hl5.DisabledForeColor = System.Drawing.Color.Empty
        Me.hl5.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.hl5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.hl5.GlowColor = System.Drawing.Color.Empty
        Me.hl5.HighlightColor = System.Drawing.Color.Empty
        Me.hl5.LineColor = System.Drawing.Color.Empty
        Me.hl5.LineGradientColor = System.Drawing.Color.Empty
        Me.hl5.LinkHoverColor = System.Drawing.Color.Empty
        Me.hl5.Location = New System.Drawing.Point(586, 80)
        Me.hl5.Name = "hl5"
        Me.hl5.OutlineColor = System.Drawing.Color.Empty
        Me.hl5.ShadowColor = System.Drawing.Color.Empty
        Me.hl5.Size = New System.Drawing.Size(86, 16)
        Me.hl5.TabIndex = 13
        Me.hl5.Text = "Network"
        Me.hl5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.hl5.TextGradientColor = System.Drawing.Color.Empty
        Me.hl5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hl5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hl5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hl5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pr0
        '
        Me.pr0.BackColor = System.Drawing.Color.Transparent
        Me.pr0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.pr0.BorderGradientColor = System.Drawing.Color.Empty
        Me.pr0.BorderRadius = 12
        Me.pr0.BorderThickness = 0
        Me.pr0.Controls.Add(Me.av0)
        Me.pr0.Controls.Add(Me.nm0)
        Me.pr0.Controls.Add(Me.st0)
        Me.pr0.Controls.Add(Me.cc0)
        Me.pr0.Controls.Add(Me.cm0)
        Me.pr0.Controls.Add(Me.cd0)
        Me.pr0.Controls.Add(Me.cn0)
        Me.pr0.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.pr0.FillGradientColor = System.Drawing.Color.Empty
        Me.pr0.HoverBorderColor = System.Drawing.Color.Empty
        Me.pr0.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.pr0.Location = New System.Drawing.Point(10, 104)
        Me.pr0.Name = "pr0"
        Me.pr0.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.pr0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pr0.Size = New System.Drawing.Size(672, 43)
        Me.pr0.TabIndex = 14
        '
        'av0
        '
        Me.av0.BackColor = System.Drawing.Color.Transparent
        Me.av0.BadgeBorderColor = System.Drawing.Color.White
        Me.av0.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av0.BadgeTextColor = System.Drawing.Color.White
        Me.av0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.av0.BorderRadius = 9999
        Me.av0.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.av0.CheckedRingColor = System.Drawing.Color.Empty
        Me.av0.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.av0.Circular = True
        Me.av0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.av0.ClipImage = True
        Me.av0.Cursor = System.Windows.Forms.Cursors.Hand
        Me.av0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.av0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.av0.FillColor = System.Drawing.Color.Transparent
        Me.av0.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av0.ForeColor = System.Drawing.Color.White
        Me.av0.HoverColor = System.Drawing.Color.Transparent
        Me.av0.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av0.HoverRingColor = System.Drawing.Color.Empty
        Me.av0.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av0.ImagePadding = 0
        Me.av0.Location = New System.Drawing.Point(7, 8)
        Me.av0.Name = "av0"
        Me.av0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.av0.PressedColor = System.Drawing.Color.Transparent
        Me.av0.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av0.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av0.RingColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(21, Byte), Integer))
        Me.av0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.av0.RingThickness = 2
        Me.av0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av0.Size = New System.Drawing.Size(28, 28)
        Me.av0.TabIndex = 0
        Me.av0.Text = "CH"
        Me.av0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.av0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.av0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.av0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nm0
        '
        Me.nm0.AnimationColor = System.Drawing.Color.Empty
        Me.nm0.BackGradientColor = System.Drawing.Color.Empty
        Me.nm0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nm0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nm0.DisabledForeColor = System.Drawing.Color.Empty
        Me.nm0.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.nm0.GlowColor = System.Drawing.Color.Empty
        Me.nm0.HighlightColor = System.Drawing.Color.Empty
        Me.nm0.LineColor = System.Drawing.Color.Empty
        Me.nm0.LineGradientColor = System.Drawing.Color.Empty
        Me.nm0.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm0.Location = New System.Drawing.Point(45, 9)
        Me.nm0.Name = "nm0"
        Me.nm0.OutlineColor = System.Drawing.Color.Empty
        Me.nm0.ShadowColor = System.Drawing.Color.Empty
        Me.nm0.Size = New System.Drawing.Size(180, 26)
        Me.nm0.TabIndex = 1
        Me.nm0.Text = "Chrome  (24)"
        Me.nm0.TextGradientColor = System.Drawing.Color.Empty
        Me.nm0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st0
        '
        Me.st0.AnimationColor = System.Drawing.Color.Empty
        Me.st0.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.st0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.st0.BorderRadius = 11
        Me.st0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.st0.DisabledForeColor = System.Drawing.Color.Empty
        Me.st0.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.st0.GlowColor = System.Drawing.Color.Empty
        Me.st0.HighlightColor = System.Drawing.Color.Empty
        Me.st0.LineColor = System.Drawing.Color.Empty
        Me.st0.LineGradientColor = System.Drawing.Color.Empty
        Me.st0.LinkHoverColor = System.Drawing.Color.Empty
        Me.st0.Location = New System.Drawing.Point(226, 12)
        Me.st0.Name = "st0"
        Me.st0.OutlineColor = System.Drawing.Color.Empty
        Me.st0.ShadowColor = System.Drawing.Color.Empty
        Me.st0.Size = New System.Drawing.Size(72, 19)
        Me.st0.TabIndex = 2
        Me.st0.Text = "Running"
        Me.st0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.st0.TextGradientColor = System.Drawing.Color.Empty
        Me.st0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.st0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.st0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.st0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cc0
        '
        Me.cc0.AnimationColor = System.Drawing.Color.Empty
        Me.cc0.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.cc0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cc0.BorderRadius = 8
        Me.cc0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cc0.DisabledForeColor = System.Drawing.Color.Empty
        Me.cc0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc0.ForeColor = System.Drawing.Color.White
        Me.cc0.GlowColor = System.Drawing.Color.Empty
        Me.cc0.HighlightColor = System.Drawing.Color.Empty
        Me.cc0.LineColor = System.Drawing.Color.Empty
        Me.cc0.LineGradientColor = System.Drawing.Color.Empty
        Me.cc0.LinkHoverColor = System.Drawing.Color.Empty
        Me.cc0.Location = New System.Drawing.Point(315, 9)
        Me.cc0.Name = "cc0"
        Me.cc0.OutlineColor = System.Drawing.Color.Empty
        Me.cc0.ShadowColor = System.Drawing.Color.Empty
        Me.cc0.Size = New System.Drawing.Size(72, 26)
        Me.cc0.TabIndex = 3
        Me.cc0.Text = "18.4%"
        Me.cc0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cc0.TextGradientColor = System.Drawing.Color.Empty
        Me.cc0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cc0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cc0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cc0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cm0
        '
        Me.cm0.AnimationColor = System.Drawing.Color.Empty
        Me.cm0.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.cm0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cm0.BorderRadius = 8
        Me.cm0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cm0.DisabledForeColor = System.Drawing.Color.Empty
        Me.cm0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm0.ForeColor = System.Drawing.Color.White
        Me.cm0.GlowColor = System.Drawing.Color.Empty
        Me.cm0.HighlightColor = System.Drawing.Color.Empty
        Me.cm0.LineColor = System.Drawing.Color.Empty
        Me.cm0.LineGradientColor = System.Drawing.Color.Empty
        Me.cm0.LinkHoverColor = System.Drawing.Color.Empty
        Me.cm0.Location = New System.Drawing.Point(399, 9)
        Me.cm0.Name = "cm0"
        Me.cm0.OutlineColor = System.Drawing.Color.Empty
        Me.cm0.ShadowColor = System.Drawing.Color.Empty
        Me.cm0.Size = New System.Drawing.Size(81, 26)
        Me.cm0.TabIndex = 4
        Me.cm0.Text = "2,184 MB"
        Me.cm0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cm0.TextGradientColor = System.Drawing.Color.Empty
        Me.cm0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cm0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cm0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cm0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cd0
        '
        Me.cd0.AnimationColor = System.Drawing.Color.Empty
        Me.cd0.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cd0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cd0.BorderRadius = 8
        Me.cd0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cd0.DisabledForeColor = System.Drawing.Color.Empty
        Me.cd0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd0.ForeColor = System.Drawing.Color.White
        Me.cd0.GlowColor = System.Drawing.Color.Empty
        Me.cd0.HighlightColor = System.Drawing.Color.Empty
        Me.cd0.LineColor = System.Drawing.Color.Empty
        Me.cd0.LineGradientColor = System.Drawing.Color.Empty
        Me.cd0.LinkHoverColor = System.Drawing.Color.Empty
        Me.cd0.Location = New System.Drawing.Point(492, 9)
        Me.cd0.Name = "cd0"
        Me.cd0.OutlineColor = System.Drawing.Color.Empty
        Me.cd0.ShadowColor = System.Drawing.Color.Empty
        Me.cd0.Size = New System.Drawing.Size(72, 26)
        Me.cd0.TabIndex = 5
        Me.cd0.Text = "0.4 MB/s"
        Me.cd0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cd0.TextGradientColor = System.Drawing.Color.Empty
        Me.cd0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cd0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cd0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cd0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cn0
        '
        Me.cn0.AnimationColor = System.Drawing.Color.Empty
        Me.cn0.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.cn0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cn0.BorderRadius = 8
        Me.cn0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cn0.DisabledForeColor = System.Drawing.Color.Empty
        Me.cn0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn0.ForeColor = System.Drawing.Color.White
        Me.cn0.GlowColor = System.Drawing.Color.Empty
        Me.cn0.HighlightColor = System.Drawing.Color.Empty
        Me.cn0.LineColor = System.Drawing.Color.Empty
        Me.cn0.LineGradientColor = System.Drawing.Color.Empty
        Me.cn0.LinkHoverColor = System.Drawing.Color.Empty
        Me.cn0.Location = New System.Drawing.Point(576, 9)
        Me.cn0.Name = "cn0"
        Me.cn0.OutlineColor = System.Drawing.Color.Empty
        Me.cn0.ShadowColor = System.Drawing.Color.Empty
        Me.cn0.Size = New System.Drawing.Size(86, 26)
        Me.cn0.TabIndex = 6
        Me.cn0.Text = "1.2 Mbps"
        Me.cn0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cn0.TextGradientColor = System.Drawing.Color.Empty
        Me.cn0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cn0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cn0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cn0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pr1
        '
        Me.pr1.BackColor = System.Drawing.Color.Transparent
        Me.pr1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.pr1.BorderGradientColor = System.Drawing.Color.Empty
        Me.pr1.BorderRadius = 12
        Me.pr1.BorderThickness = 0
        Me.pr1.Controls.Add(Me.av1)
        Me.pr1.Controls.Add(Me.nm1)
        Me.pr1.Controls.Add(Me.st1)
        Me.pr1.Controls.Add(Me.cc1)
        Me.pr1.Controls.Add(Me.cm1)
        Me.pr1.Controls.Add(Me.cd1)
        Me.pr1.Controls.Add(Me.cn1)
        Me.pr1.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.pr1.FillGradientColor = System.Drawing.Color.Empty
        Me.pr1.HoverBorderColor = System.Drawing.Color.Empty
        Me.pr1.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.pr1.Location = New System.Drawing.Point(10, 153)
        Me.pr1.Name = "pr1"
        Me.pr1.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.pr1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pr1.Size = New System.Drawing.Size(672, 43)
        Me.pr1.TabIndex = 15
        '
        'av1
        '
        Me.av1.BackColor = System.Drawing.Color.Transparent
        Me.av1.BadgeBorderColor = System.Drawing.Color.White
        Me.av1.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av1.BadgeTextColor = System.Drawing.Color.White
        Me.av1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.av1.BorderRadius = 9999
        Me.av1.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.av1.CheckedRingColor = System.Drawing.Color.Empty
        Me.av1.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.av1.Circular = True
        Me.av1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.av1.ClipImage = True
        Me.av1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.av1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.av1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.av1.FillColor = System.Drawing.Color.Transparent
        Me.av1.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av1.ForeColor = System.Drawing.Color.White
        Me.av1.HoverColor = System.Drawing.Color.Transparent
        Me.av1.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av1.HoverRingColor = System.Drawing.Color.Empty
        Me.av1.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av1.ImagePadding = 0
        Me.av1.Location = New System.Drawing.Point(7, 8)
        Me.av1.Name = "av1"
        Me.av1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.av1.PressedColor = System.Drawing.Color.Transparent
        Me.av1.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av1.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av1.RingColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.av1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.av1.RingThickness = 2
        Me.av1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av1.Size = New System.Drawing.Size(28, 28)
        Me.av1.TabIndex = 0
        Me.av1.Text = "VS"
        Me.av1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.av1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.av1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.av1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nm1
        '
        Me.nm1.AnimationColor = System.Drawing.Color.Empty
        Me.nm1.BackGradientColor = System.Drawing.Color.Empty
        Me.nm1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nm1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nm1.DisabledForeColor = System.Drawing.Color.Empty
        Me.nm1.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.nm1.GlowColor = System.Drawing.Color.Empty
        Me.nm1.HighlightColor = System.Drawing.Color.Empty
        Me.nm1.LineColor = System.Drawing.Color.Empty
        Me.nm1.LineGradientColor = System.Drawing.Color.Empty
        Me.nm1.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm1.Location = New System.Drawing.Point(45, 9)
        Me.nm1.Name = "nm1"
        Me.nm1.OutlineColor = System.Drawing.Color.Empty
        Me.nm1.ShadowColor = System.Drawing.Color.Empty
        Me.nm1.Size = New System.Drawing.Size(180, 26)
        Me.nm1.TabIndex = 1
        Me.nm1.Text = "Visual Studio 2022"
        Me.nm1.TextGradientColor = System.Drawing.Color.Empty
        Me.nm1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st1
        '
        Me.st1.AnimationColor = System.Drawing.Color.Empty
        Me.st1.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.st1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.st1.BorderRadius = 11
        Me.st1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.st1.DisabledForeColor = System.Drawing.Color.Empty
        Me.st1.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.st1.GlowColor = System.Drawing.Color.Empty
        Me.st1.HighlightColor = System.Drawing.Color.Empty
        Me.st1.LineColor = System.Drawing.Color.Empty
        Me.st1.LineGradientColor = System.Drawing.Color.Empty
        Me.st1.LinkHoverColor = System.Drawing.Color.Empty
        Me.st1.Location = New System.Drawing.Point(226, 12)
        Me.st1.Name = "st1"
        Me.st1.OutlineColor = System.Drawing.Color.Empty
        Me.st1.ShadowColor = System.Drawing.Color.Empty
        Me.st1.Size = New System.Drawing.Size(72, 19)
        Me.st1.TabIndex = 2
        Me.st1.Text = "Running"
        Me.st1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.st1.TextGradientColor = System.Drawing.Color.Empty
        Me.st1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.st1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.st1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.st1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cc1
        '
        Me.cc1.AnimationColor = System.Drawing.Color.Empty
        Me.cc1.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.cc1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cc1.BorderRadius = 8
        Me.cc1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cc1.DisabledForeColor = System.Drawing.Color.Empty
        Me.cc1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc1.ForeColor = System.Drawing.Color.White
        Me.cc1.GlowColor = System.Drawing.Color.Empty
        Me.cc1.HighlightColor = System.Drawing.Color.Empty
        Me.cc1.LineColor = System.Drawing.Color.Empty
        Me.cc1.LineGradientColor = System.Drawing.Color.Empty
        Me.cc1.LinkHoverColor = System.Drawing.Color.Empty
        Me.cc1.Location = New System.Drawing.Point(315, 9)
        Me.cc1.Name = "cc1"
        Me.cc1.OutlineColor = System.Drawing.Color.Empty
        Me.cc1.ShadowColor = System.Drawing.Color.Empty
        Me.cc1.Size = New System.Drawing.Size(72, 26)
        Me.cc1.TabIndex = 3
        Me.cc1.Text = "9.2%"
        Me.cc1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cc1.TextGradientColor = System.Drawing.Color.Empty
        Me.cc1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cc1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cc1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cc1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cm1
        '
        Me.cm1.AnimationColor = System.Drawing.Color.Empty
        Me.cm1.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.cm1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cm1.BorderRadius = 8
        Me.cm1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cm1.DisabledForeColor = System.Drawing.Color.Empty
        Me.cm1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm1.ForeColor = System.Drawing.Color.White
        Me.cm1.GlowColor = System.Drawing.Color.Empty
        Me.cm1.HighlightColor = System.Drawing.Color.Empty
        Me.cm1.LineColor = System.Drawing.Color.Empty
        Me.cm1.LineGradientColor = System.Drawing.Color.Empty
        Me.cm1.LinkHoverColor = System.Drawing.Color.Empty
        Me.cm1.Location = New System.Drawing.Point(399, 9)
        Me.cm1.Name = "cm1"
        Me.cm1.OutlineColor = System.Drawing.Color.Empty
        Me.cm1.ShadowColor = System.Drawing.Color.Empty
        Me.cm1.Size = New System.Drawing.Size(81, 26)
        Me.cm1.TabIndex = 4
        Me.cm1.Text = "1,420 MB"
        Me.cm1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cm1.TextGradientColor = System.Drawing.Color.Empty
        Me.cm1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cm1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cm1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cm1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cd1
        '
        Me.cd1.AnimationColor = System.Drawing.Color.Empty
        Me.cd1.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cd1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cd1.BorderRadius = 8
        Me.cd1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cd1.DisabledForeColor = System.Drawing.Color.Empty
        Me.cd1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd1.ForeColor = System.Drawing.Color.White
        Me.cd1.GlowColor = System.Drawing.Color.Empty
        Me.cd1.HighlightColor = System.Drawing.Color.Empty
        Me.cd1.LineColor = System.Drawing.Color.Empty
        Me.cd1.LineGradientColor = System.Drawing.Color.Empty
        Me.cd1.LinkHoverColor = System.Drawing.Color.Empty
        Me.cd1.Location = New System.Drawing.Point(492, 9)
        Me.cd1.Name = "cd1"
        Me.cd1.OutlineColor = System.Drawing.Color.Empty
        Me.cd1.ShadowColor = System.Drawing.Color.Empty
        Me.cd1.Size = New System.Drawing.Size(72, 26)
        Me.cd1.TabIndex = 5
        Me.cd1.Text = "0.1 MB/s"
        Me.cd1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cd1.TextGradientColor = System.Drawing.Color.Empty
        Me.cd1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cd1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cd1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cd1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cn1
        '
        Me.cn1.AnimationColor = System.Drawing.Color.Empty
        Me.cn1.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cn1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cn1.BorderRadius = 8
        Me.cn1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cn1.DisabledForeColor = System.Drawing.Color.Empty
        Me.cn1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn1.ForeColor = System.Drawing.Color.White
        Me.cn1.GlowColor = System.Drawing.Color.Empty
        Me.cn1.HighlightColor = System.Drawing.Color.Empty
        Me.cn1.LineColor = System.Drawing.Color.Empty
        Me.cn1.LineGradientColor = System.Drawing.Color.Empty
        Me.cn1.LinkHoverColor = System.Drawing.Color.Empty
        Me.cn1.Location = New System.Drawing.Point(576, 9)
        Me.cn1.Name = "cn1"
        Me.cn1.OutlineColor = System.Drawing.Color.Empty
        Me.cn1.ShadowColor = System.Drawing.Color.Empty
        Me.cn1.Size = New System.Drawing.Size(86, 26)
        Me.cn1.TabIndex = 6
        Me.cn1.Text = "0 Mbps"
        Me.cn1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cn1.TextGradientColor = System.Drawing.Color.Empty
        Me.cn1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cn1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cn1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cn1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pr2
        '
        Me.pr2.BackColor = System.Drawing.Color.Transparent
        Me.pr2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.pr2.BorderGradientColor = System.Drawing.Color.Empty
        Me.pr2.BorderRadius = 12
        Me.pr2.BorderThickness = 0
        Me.pr2.Controls.Add(Me.av2)
        Me.pr2.Controls.Add(Me.nm2)
        Me.pr2.Controls.Add(Me.st2)
        Me.pr2.Controls.Add(Me.cc2)
        Me.pr2.Controls.Add(Me.cm2)
        Me.pr2.Controls.Add(Me.cd2)
        Me.pr2.Controls.Add(Me.cn2)
        Me.pr2.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.pr2.FillGradientColor = System.Drawing.Color.Empty
        Me.pr2.HoverBorderColor = System.Drawing.Color.Empty
        Me.pr2.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.pr2.Location = New System.Drawing.Point(10, 201)
        Me.pr2.Name = "pr2"
        Me.pr2.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.pr2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pr2.Size = New System.Drawing.Size(672, 43)
        Me.pr2.TabIndex = 16
        '
        'av2
        '
        Me.av2.BackColor = System.Drawing.Color.Transparent
        Me.av2.BadgeBorderColor = System.Drawing.Color.White
        Me.av2.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av2.BadgeTextColor = System.Drawing.Color.White
        Me.av2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.av2.BorderRadius = 9999
        Me.av2.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.av2.CheckedRingColor = System.Drawing.Color.Empty
        Me.av2.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.av2.Circular = True
        Me.av2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.av2.ClipImage = True
        Me.av2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.av2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.av2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.av2.FillColor = System.Drawing.Color.Transparent
        Me.av2.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av2.ForeColor = System.Drawing.Color.White
        Me.av2.HoverColor = System.Drawing.Color.Transparent
        Me.av2.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av2.HoverRingColor = System.Drawing.Color.Empty
        Me.av2.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av2.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av2.ImagePadding = 0
        Me.av2.Location = New System.Drawing.Point(7, 8)
        Me.av2.Name = "av2"
        Me.av2.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.av2.PressedColor = System.Drawing.Color.Transparent
        Me.av2.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av2.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av2.RingColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.av2.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.av2.RingThickness = 2
        Me.av2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av2.Size = New System.Drawing.Size(28, 28)
        Me.av2.TabIndex = 0
        Me.av2.Text = "EX"
        Me.av2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.av2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.av2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.av2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nm2
        '
        Me.nm2.AnimationColor = System.Drawing.Color.Empty
        Me.nm2.BackGradientColor = System.Drawing.Color.Empty
        Me.nm2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nm2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nm2.DisabledForeColor = System.Drawing.Color.Empty
        Me.nm2.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.nm2.GlowColor = System.Drawing.Color.Empty
        Me.nm2.HighlightColor = System.Drawing.Color.Empty
        Me.nm2.LineColor = System.Drawing.Color.Empty
        Me.nm2.LineGradientColor = System.Drawing.Color.Empty
        Me.nm2.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm2.Location = New System.Drawing.Point(45, 9)
        Me.nm2.Name = "nm2"
        Me.nm2.OutlineColor = System.Drawing.Color.Empty
        Me.nm2.ShadowColor = System.Drawing.Color.Empty
        Me.nm2.Size = New System.Drawing.Size(180, 26)
        Me.nm2.TabIndex = 1
        Me.nm2.Text = "Windows Explorer"
        Me.nm2.TextGradientColor = System.Drawing.Color.Empty
        Me.nm2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st2
        '
        Me.st2.AnimationColor = System.Drawing.Color.Empty
        Me.st2.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.st2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.st2.BorderRadius = 11
        Me.st2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.st2.DisabledForeColor = System.Drawing.Color.Empty
        Me.st2.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.st2.GlowColor = System.Drawing.Color.Empty
        Me.st2.HighlightColor = System.Drawing.Color.Empty
        Me.st2.LineColor = System.Drawing.Color.Empty
        Me.st2.LineGradientColor = System.Drawing.Color.Empty
        Me.st2.LinkHoverColor = System.Drawing.Color.Empty
        Me.st2.Location = New System.Drawing.Point(226, 12)
        Me.st2.Name = "st2"
        Me.st2.OutlineColor = System.Drawing.Color.Empty
        Me.st2.ShadowColor = System.Drawing.Color.Empty
        Me.st2.Size = New System.Drawing.Size(72, 19)
        Me.st2.TabIndex = 2
        Me.st2.Text = "Running"
        Me.st2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.st2.TextGradientColor = System.Drawing.Color.Empty
        Me.st2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.st2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.st2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.st2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cc2
        '
        Me.cc2.AnimationColor = System.Drawing.Color.Empty
        Me.cc2.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cc2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cc2.BorderRadius = 8
        Me.cc2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cc2.DisabledForeColor = System.Drawing.Color.Empty
        Me.cc2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc2.ForeColor = System.Drawing.Color.White
        Me.cc2.GlowColor = System.Drawing.Color.Empty
        Me.cc2.HighlightColor = System.Drawing.Color.Empty
        Me.cc2.LineColor = System.Drawing.Color.Empty
        Me.cc2.LineGradientColor = System.Drawing.Color.Empty
        Me.cc2.LinkHoverColor = System.Drawing.Color.Empty
        Me.cc2.Location = New System.Drawing.Point(315, 9)
        Me.cc2.Name = "cc2"
        Me.cc2.OutlineColor = System.Drawing.Color.Empty
        Me.cc2.ShadowColor = System.Drawing.Color.Empty
        Me.cc2.Size = New System.Drawing.Size(72, 26)
        Me.cc2.TabIndex = 3
        Me.cc2.Text = "1.3%"
        Me.cc2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cc2.TextGradientColor = System.Drawing.Color.Empty
        Me.cc2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cc2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cc2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cc2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cm2
        '
        Me.cm2.AnimationColor = System.Drawing.Color.Empty
        Me.cm2.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cm2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cm2.BorderRadius = 8
        Me.cm2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cm2.DisabledForeColor = System.Drawing.Color.Empty
        Me.cm2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm2.ForeColor = System.Drawing.Color.White
        Me.cm2.GlowColor = System.Drawing.Color.Empty
        Me.cm2.HighlightColor = System.Drawing.Color.Empty
        Me.cm2.LineColor = System.Drawing.Color.Empty
        Me.cm2.LineGradientColor = System.Drawing.Color.Empty
        Me.cm2.LinkHoverColor = System.Drawing.Color.Empty
        Me.cm2.Location = New System.Drawing.Point(399, 9)
        Me.cm2.Name = "cm2"
        Me.cm2.OutlineColor = System.Drawing.Color.Empty
        Me.cm2.ShadowColor = System.Drawing.Color.Empty
        Me.cm2.Size = New System.Drawing.Size(81, 26)
        Me.cm2.TabIndex = 4
        Me.cm2.Text = "96 MB"
        Me.cm2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cm2.TextGradientColor = System.Drawing.Color.Empty
        Me.cm2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cm2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cm2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cm2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cd2
        '
        Me.cd2.AnimationColor = System.Drawing.Color.Empty
        Me.cd2.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cd2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cd2.BorderRadius = 8
        Me.cd2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cd2.DisabledForeColor = System.Drawing.Color.Empty
        Me.cd2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd2.ForeColor = System.Drawing.Color.White
        Me.cd2.GlowColor = System.Drawing.Color.Empty
        Me.cd2.HighlightColor = System.Drawing.Color.Empty
        Me.cd2.LineColor = System.Drawing.Color.Empty
        Me.cd2.LineGradientColor = System.Drawing.Color.Empty
        Me.cd2.LinkHoverColor = System.Drawing.Color.Empty
        Me.cd2.Location = New System.Drawing.Point(492, 9)
        Me.cd2.Name = "cd2"
        Me.cd2.OutlineColor = System.Drawing.Color.Empty
        Me.cd2.ShadowColor = System.Drawing.Color.Empty
        Me.cd2.Size = New System.Drawing.Size(72, 26)
        Me.cd2.TabIndex = 5
        Me.cd2.Text = "0.0 MB/s"
        Me.cd2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cd2.TextGradientColor = System.Drawing.Color.Empty
        Me.cd2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cd2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cd2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cd2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cn2
        '
        Me.cn2.AnimationColor = System.Drawing.Color.Empty
        Me.cn2.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cn2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cn2.BorderRadius = 8
        Me.cn2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cn2.DisabledForeColor = System.Drawing.Color.Empty
        Me.cn2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn2.ForeColor = System.Drawing.Color.White
        Me.cn2.GlowColor = System.Drawing.Color.Empty
        Me.cn2.HighlightColor = System.Drawing.Color.Empty
        Me.cn2.LineColor = System.Drawing.Color.Empty
        Me.cn2.LineGradientColor = System.Drawing.Color.Empty
        Me.cn2.LinkHoverColor = System.Drawing.Color.Empty
        Me.cn2.Location = New System.Drawing.Point(576, 9)
        Me.cn2.Name = "cn2"
        Me.cn2.OutlineColor = System.Drawing.Color.Empty
        Me.cn2.ShadowColor = System.Drawing.Color.Empty
        Me.cn2.Size = New System.Drawing.Size(86, 26)
        Me.cn2.TabIndex = 6
        Me.cn2.Text = "0 Mbps"
        Me.cn2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cn2.TextGradientColor = System.Drawing.Color.Empty
        Me.cn2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cn2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cn2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cn2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pr3
        '
        Me.pr3.BackColor = System.Drawing.Color.Transparent
        Me.pr3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.pr3.BorderGradientColor = System.Drawing.Color.Empty
        Me.pr3.BorderRadius = 12
        Me.pr3.BorderThickness = 0
        Me.pr3.Controls.Add(Me.av3)
        Me.pr3.Controls.Add(Me.nm3)
        Me.pr3.Controls.Add(Me.st3)
        Me.pr3.Controls.Add(Me.cc3)
        Me.pr3.Controls.Add(Me.cm3)
        Me.pr3.Controls.Add(Me.cd3)
        Me.pr3.Controls.Add(Me.cn3)
        Me.pr3.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.pr3.FillGradientColor = System.Drawing.Color.Empty
        Me.pr3.HoverBorderColor = System.Drawing.Color.Empty
        Me.pr3.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.pr3.Location = New System.Drawing.Point(10, 250)
        Me.pr3.Name = "pr3"
        Me.pr3.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.pr3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pr3.Size = New System.Drawing.Size(672, 43)
        Me.pr3.TabIndex = 17
        '
        'av3
        '
        Me.av3.BackColor = System.Drawing.Color.Transparent
        Me.av3.BadgeBorderColor = System.Drawing.Color.White
        Me.av3.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av3.BadgeTextColor = System.Drawing.Color.White
        Me.av3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.av3.BorderRadius = 9999
        Me.av3.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.av3.CheckedRingColor = System.Drawing.Color.Empty
        Me.av3.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.av3.Circular = True
        Me.av3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.av3.ClipImage = True
        Me.av3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.av3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.av3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.av3.FillColor = System.Drawing.Color.Transparent
        Me.av3.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av3.ForeColor = System.Drawing.Color.White
        Me.av3.HoverColor = System.Drawing.Color.Transparent
        Me.av3.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av3.HoverRingColor = System.Drawing.Color.Empty
        Me.av3.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av3.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av3.ImagePadding = 0
        Me.av3.Location = New System.Drawing.Point(7, 8)
        Me.av3.Name = "av3"
        Me.av3.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.av3.PressedColor = System.Drawing.Color.Transparent
        Me.av3.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av3.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av3.RingColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.av3.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.av3.RingThickness = 2
        Me.av3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av3.Size = New System.Drawing.Size(28, 28)
        Me.av3.TabIndex = 0
        Me.av3.Text = "DC"
        Me.av3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.av3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.av3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.av3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nm3
        '
        Me.nm3.AnimationColor = System.Drawing.Color.Empty
        Me.nm3.BackGradientColor = System.Drawing.Color.Empty
        Me.nm3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nm3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nm3.DisabledForeColor = System.Drawing.Color.Empty
        Me.nm3.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.nm3.GlowColor = System.Drawing.Color.Empty
        Me.nm3.HighlightColor = System.Drawing.Color.Empty
        Me.nm3.LineColor = System.Drawing.Color.Empty
        Me.nm3.LineGradientColor = System.Drawing.Color.Empty
        Me.nm3.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm3.Location = New System.Drawing.Point(45, 9)
        Me.nm3.Name = "nm3"
        Me.nm3.OutlineColor = System.Drawing.Color.Empty
        Me.nm3.ShadowColor = System.Drawing.Color.Empty
        Me.nm3.Size = New System.Drawing.Size(180, 26)
        Me.nm3.TabIndex = 1
        Me.nm3.Text = "Discord  (6)"
        Me.nm3.TextGradientColor = System.Drawing.Color.Empty
        Me.nm3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st3
        '
        Me.st3.AnimationColor = System.Drawing.Color.Empty
        Me.st3.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.st3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.st3.BorderRadius = 11
        Me.st3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.st3.DisabledForeColor = System.Drawing.Color.Empty
        Me.st3.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.st3.GlowColor = System.Drawing.Color.Empty
        Me.st3.HighlightColor = System.Drawing.Color.Empty
        Me.st3.LineColor = System.Drawing.Color.Empty
        Me.st3.LineGradientColor = System.Drawing.Color.Empty
        Me.st3.LinkHoverColor = System.Drawing.Color.Empty
        Me.st3.Location = New System.Drawing.Point(226, 12)
        Me.st3.Name = "st3"
        Me.st3.OutlineColor = System.Drawing.Color.Empty
        Me.st3.ShadowColor = System.Drawing.Color.Empty
        Me.st3.Size = New System.Drawing.Size(72, 19)
        Me.st3.TabIndex = 2
        Me.st3.Text = "Efficiency"
        Me.st3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.st3.TextGradientColor = System.Drawing.Color.Empty
        Me.st3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.st3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.st3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.st3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cc3
        '
        Me.cc3.AnimationColor = System.Drawing.Color.Empty
        Me.cc3.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cc3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cc3.BorderRadius = 8
        Me.cc3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cc3.DisabledForeColor = System.Drawing.Color.Empty
        Me.cc3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc3.ForeColor = System.Drawing.Color.White
        Me.cc3.GlowColor = System.Drawing.Color.Empty
        Me.cc3.HighlightColor = System.Drawing.Color.Empty
        Me.cc3.LineColor = System.Drawing.Color.Empty
        Me.cc3.LineGradientColor = System.Drawing.Color.Empty
        Me.cc3.LinkHoverColor = System.Drawing.Color.Empty
        Me.cc3.Location = New System.Drawing.Point(315, 9)
        Me.cc3.Name = "cc3"
        Me.cc3.OutlineColor = System.Drawing.Color.Empty
        Me.cc3.ShadowColor = System.Drawing.Color.Empty
        Me.cc3.Size = New System.Drawing.Size(72, 26)
        Me.cc3.TabIndex = 3
        Me.cc3.Text = "0.8%"
        Me.cc3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cc3.TextGradientColor = System.Drawing.Color.Empty
        Me.cc3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cc3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cc3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cc3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cm3
        '
        Me.cm3.AnimationColor = System.Drawing.Color.Empty
        Me.cm3.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.cm3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cm3.BorderRadius = 8
        Me.cm3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cm3.DisabledForeColor = System.Drawing.Color.Empty
        Me.cm3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm3.ForeColor = System.Drawing.Color.White
        Me.cm3.GlowColor = System.Drawing.Color.Empty
        Me.cm3.HighlightColor = System.Drawing.Color.Empty
        Me.cm3.LineColor = System.Drawing.Color.Empty
        Me.cm3.LineGradientColor = System.Drawing.Color.Empty
        Me.cm3.LinkHoverColor = System.Drawing.Color.Empty
        Me.cm3.Location = New System.Drawing.Point(399, 9)
        Me.cm3.Name = "cm3"
        Me.cm3.OutlineColor = System.Drawing.Color.Empty
        Me.cm3.ShadowColor = System.Drawing.Color.Empty
        Me.cm3.Size = New System.Drawing.Size(81, 26)
        Me.cm3.TabIndex = 4
        Me.cm3.Text = "412 MB"
        Me.cm3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cm3.TextGradientColor = System.Drawing.Color.Empty
        Me.cm3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cm3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cm3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cm3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cd3
        '
        Me.cd3.AnimationColor = System.Drawing.Color.Empty
        Me.cd3.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cd3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cd3.BorderRadius = 8
        Me.cd3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cd3.DisabledForeColor = System.Drawing.Color.Empty
        Me.cd3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd3.ForeColor = System.Drawing.Color.White
        Me.cd3.GlowColor = System.Drawing.Color.Empty
        Me.cd3.HighlightColor = System.Drawing.Color.Empty
        Me.cd3.LineColor = System.Drawing.Color.Empty
        Me.cd3.LineGradientColor = System.Drawing.Color.Empty
        Me.cd3.LinkHoverColor = System.Drawing.Color.Empty
        Me.cd3.Location = New System.Drawing.Point(492, 9)
        Me.cd3.Name = "cd3"
        Me.cd3.OutlineColor = System.Drawing.Color.Empty
        Me.cd3.ShadowColor = System.Drawing.Color.Empty
        Me.cd3.Size = New System.Drawing.Size(72, 26)
        Me.cd3.TabIndex = 5
        Me.cd3.Text = "0.2 MB/s"
        Me.cd3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cd3.TextGradientColor = System.Drawing.Color.Empty
        Me.cd3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cd3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cd3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cd3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cn3
        '
        Me.cn3.AnimationColor = System.Drawing.Color.Empty
        Me.cn3.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cn3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cn3.BorderRadius = 8
        Me.cn3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cn3.DisabledForeColor = System.Drawing.Color.Empty
        Me.cn3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn3.ForeColor = System.Drawing.Color.White
        Me.cn3.GlowColor = System.Drawing.Color.Empty
        Me.cn3.HighlightColor = System.Drawing.Color.Empty
        Me.cn3.LineColor = System.Drawing.Color.Empty
        Me.cn3.LineGradientColor = System.Drawing.Color.Empty
        Me.cn3.LinkHoverColor = System.Drawing.Color.Empty
        Me.cn3.Location = New System.Drawing.Point(576, 9)
        Me.cn3.Name = "cn3"
        Me.cn3.OutlineColor = System.Drawing.Color.Empty
        Me.cn3.ShadowColor = System.Drawing.Color.Empty
        Me.cn3.Size = New System.Drawing.Size(86, 26)
        Me.cn3.TabIndex = 6
        Me.cn3.Text = "0.3 Mbps"
        Me.cn3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cn3.TextGradientColor = System.Drawing.Color.Empty
        Me.cn3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cn3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cn3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cn3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pr4
        '
        Me.pr4.BackColor = System.Drawing.Color.Transparent
        Me.pr4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.pr4.BorderGradientColor = System.Drawing.Color.Empty
        Me.pr4.BorderRadius = 12
        Me.pr4.BorderThickness = 0
        Me.pr4.Controls.Add(Me.av4)
        Me.pr4.Controls.Add(Me.nm4)
        Me.pr4.Controls.Add(Me.st4)
        Me.pr4.Controls.Add(Me.cc4)
        Me.pr4.Controls.Add(Me.cm4)
        Me.pr4.Controls.Add(Me.cd4)
        Me.pr4.Controls.Add(Me.cn4)
        Me.pr4.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.pr4.FillGradientColor = System.Drawing.Color.Empty
        Me.pr4.HoverBorderColor = System.Drawing.Color.Empty
        Me.pr4.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.pr4.Location = New System.Drawing.Point(10, 298)
        Me.pr4.Name = "pr4"
        Me.pr4.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.pr4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pr4.Size = New System.Drawing.Size(672, 43)
        Me.pr4.TabIndex = 18
        '
        'av4
        '
        Me.av4.BackColor = System.Drawing.Color.Transparent
        Me.av4.BadgeBorderColor = System.Drawing.Color.White
        Me.av4.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av4.BadgeTextColor = System.Drawing.Color.White
        Me.av4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.av4.BorderRadius = 9999
        Me.av4.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.av4.CheckedRingColor = System.Drawing.Color.Empty
        Me.av4.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.av4.Circular = True
        Me.av4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.av4.ClipImage = True
        Me.av4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.av4.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.av4.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.av4.FillColor = System.Drawing.Color.Transparent
        Me.av4.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av4.ForeColor = System.Drawing.Color.White
        Me.av4.HoverColor = System.Drawing.Color.Transparent
        Me.av4.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av4.HoverRingColor = System.Drawing.Color.Empty
        Me.av4.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av4.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av4.ImagePadding = 0
        Me.av4.Location = New System.Drawing.Point(7, 8)
        Me.av4.Name = "av4"
        Me.av4.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.av4.PressedColor = System.Drawing.Color.Transparent
        Me.av4.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av4.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av4.RingColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.av4.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.av4.RingThickness = 2
        Me.av4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av4.Size = New System.Drawing.Size(28, 28)
        Me.av4.TabIndex = 0
        Me.av4.Text = "SP"
        Me.av4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.av4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.av4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.av4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nm4
        '
        Me.nm4.AnimationColor = System.Drawing.Color.Empty
        Me.nm4.BackGradientColor = System.Drawing.Color.Empty
        Me.nm4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nm4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nm4.DisabledForeColor = System.Drawing.Color.Empty
        Me.nm4.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.nm4.GlowColor = System.Drawing.Color.Empty
        Me.nm4.HighlightColor = System.Drawing.Color.Empty
        Me.nm4.LineColor = System.Drawing.Color.Empty
        Me.nm4.LineGradientColor = System.Drawing.Color.Empty
        Me.nm4.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm4.Location = New System.Drawing.Point(45, 9)
        Me.nm4.Name = "nm4"
        Me.nm4.OutlineColor = System.Drawing.Color.Empty
        Me.nm4.ShadowColor = System.Drawing.Color.Empty
        Me.nm4.Size = New System.Drawing.Size(180, 26)
        Me.nm4.TabIndex = 1
        Me.nm4.Text = "Spotify"
        Me.nm4.TextGradientColor = System.Drawing.Color.Empty
        Me.nm4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st4
        '
        Me.st4.AnimationColor = System.Drawing.Color.Empty
        Me.st4.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.st4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.st4.BorderRadius = 11
        Me.st4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.st4.DisabledForeColor = System.Drawing.Color.Empty
        Me.st4.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.st4.GlowColor = System.Drawing.Color.Empty
        Me.st4.HighlightColor = System.Drawing.Color.Empty
        Me.st4.LineColor = System.Drawing.Color.Empty
        Me.st4.LineGradientColor = System.Drawing.Color.Empty
        Me.st4.LinkHoverColor = System.Drawing.Color.Empty
        Me.st4.Location = New System.Drawing.Point(226, 12)
        Me.st4.Name = "st4"
        Me.st4.OutlineColor = System.Drawing.Color.Empty
        Me.st4.ShadowColor = System.Drawing.Color.Empty
        Me.st4.Size = New System.Drawing.Size(72, 19)
        Me.st4.TabIndex = 2
        Me.st4.Text = "Running"
        Me.st4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.st4.TextGradientColor = System.Drawing.Color.Empty
        Me.st4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.st4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.st4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.st4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cc4
        '
        Me.cc4.AnimationColor = System.Drawing.Color.Empty
        Me.cc4.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cc4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cc4.BorderRadius = 8
        Me.cc4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cc4.DisabledForeColor = System.Drawing.Color.Empty
        Me.cc4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc4.ForeColor = System.Drawing.Color.White
        Me.cc4.GlowColor = System.Drawing.Color.Empty
        Me.cc4.HighlightColor = System.Drawing.Color.Empty
        Me.cc4.LineColor = System.Drawing.Color.Empty
        Me.cc4.LineGradientColor = System.Drawing.Color.Empty
        Me.cc4.LinkHoverColor = System.Drawing.Color.Empty
        Me.cc4.Location = New System.Drawing.Point(315, 9)
        Me.cc4.Name = "cc4"
        Me.cc4.OutlineColor = System.Drawing.Color.Empty
        Me.cc4.ShadowColor = System.Drawing.Color.Empty
        Me.cc4.Size = New System.Drawing.Size(72, 26)
        Me.cc4.TabIndex = 3
        Me.cc4.Text = "2.1%"
        Me.cc4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cc4.TextGradientColor = System.Drawing.Color.Empty
        Me.cc4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cc4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cc4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cc4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cm4
        '
        Me.cm4.AnimationColor = System.Drawing.Color.Empty
        Me.cm4.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cm4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cm4.BorderRadius = 8
        Me.cm4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cm4.DisabledForeColor = System.Drawing.Color.Empty
        Me.cm4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm4.ForeColor = System.Drawing.Color.White
        Me.cm4.GlowColor = System.Drawing.Color.Empty
        Me.cm4.HighlightColor = System.Drawing.Color.Empty
        Me.cm4.LineColor = System.Drawing.Color.Empty
        Me.cm4.LineGradientColor = System.Drawing.Color.Empty
        Me.cm4.LinkHoverColor = System.Drawing.Color.Empty
        Me.cm4.Location = New System.Drawing.Point(399, 9)
        Me.cm4.Name = "cm4"
        Me.cm4.OutlineColor = System.Drawing.Color.Empty
        Me.cm4.ShadowColor = System.Drawing.Color.Empty
        Me.cm4.Size = New System.Drawing.Size(81, 26)
        Me.cm4.TabIndex = 4
        Me.cm4.Text = "305 MB"
        Me.cm4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cm4.TextGradientColor = System.Drawing.Color.Empty
        Me.cm4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cm4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cm4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cm4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cd4
        '
        Me.cd4.AnimationColor = System.Drawing.Color.Empty
        Me.cd4.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cd4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cd4.BorderRadius = 8
        Me.cd4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cd4.DisabledForeColor = System.Drawing.Color.Empty
        Me.cd4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd4.ForeColor = System.Drawing.Color.White
        Me.cd4.GlowColor = System.Drawing.Color.Empty
        Me.cd4.HighlightColor = System.Drawing.Color.Empty
        Me.cd4.LineColor = System.Drawing.Color.Empty
        Me.cd4.LineGradientColor = System.Drawing.Color.Empty
        Me.cd4.LinkHoverColor = System.Drawing.Color.Empty
        Me.cd4.Location = New System.Drawing.Point(492, 9)
        Me.cd4.Name = "cd4"
        Me.cd4.OutlineColor = System.Drawing.Color.Empty
        Me.cd4.ShadowColor = System.Drawing.Color.Empty
        Me.cd4.Size = New System.Drawing.Size(72, 26)
        Me.cd4.TabIndex = 5
        Me.cd4.Text = "0.0 MB/s"
        Me.cd4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cd4.TextGradientColor = System.Drawing.Color.Empty
        Me.cd4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cd4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cd4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cd4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cn4
        '
        Me.cn4.AnimationColor = System.Drawing.Color.Empty
        Me.cn4.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cn4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cn4.BorderRadius = 8
        Me.cn4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cn4.DisabledForeColor = System.Drawing.Color.Empty
        Me.cn4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn4.ForeColor = System.Drawing.Color.White
        Me.cn4.GlowColor = System.Drawing.Color.Empty
        Me.cn4.HighlightColor = System.Drawing.Color.Empty
        Me.cn4.LineColor = System.Drawing.Color.Empty
        Me.cn4.LineGradientColor = System.Drawing.Color.Empty
        Me.cn4.LinkHoverColor = System.Drawing.Color.Empty
        Me.cn4.Location = New System.Drawing.Point(576, 9)
        Me.cn4.Name = "cn4"
        Me.cn4.OutlineColor = System.Drawing.Color.Empty
        Me.cn4.ShadowColor = System.Drawing.Color.Empty
        Me.cn4.Size = New System.Drawing.Size(86, 26)
        Me.cn4.TabIndex = 6
        Me.cn4.Text = "0.1 Mbps"
        Me.cn4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cn4.TextGradientColor = System.Drawing.Color.Empty
        Me.cn4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cn4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cn4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cn4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pr5
        '
        Me.pr5.BackColor = System.Drawing.Color.Transparent
        Me.pr5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.pr5.BorderGradientColor = System.Drawing.Color.Empty
        Me.pr5.BorderRadius = 12
        Me.pr5.BorderThickness = 0
        Me.pr5.Controls.Add(Me.av5)
        Me.pr5.Controls.Add(Me.nm5)
        Me.pr5.Controls.Add(Me.st5)
        Me.pr5.Controls.Add(Me.cc5)
        Me.pr5.Controls.Add(Me.cm5)
        Me.pr5.Controls.Add(Me.cd5)
        Me.pr5.Controls.Add(Me.cn5)
        Me.pr5.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.pr5.FillGradientColor = System.Drawing.Color.Empty
        Me.pr5.HoverBorderColor = System.Drawing.Color.Empty
        Me.pr5.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.pr5.Location = New System.Drawing.Point(10, 347)
        Me.pr5.Name = "pr5"
        Me.pr5.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.pr5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pr5.Size = New System.Drawing.Size(672, 43)
        Me.pr5.TabIndex = 19
        '
        'av5
        '
        Me.av5.BackColor = System.Drawing.Color.Transparent
        Me.av5.BadgeBorderColor = System.Drawing.Color.White
        Me.av5.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av5.BadgeTextColor = System.Drawing.Color.White
        Me.av5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.av5.BorderRadius = 9999
        Me.av5.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.av5.CheckedRingColor = System.Drawing.Color.Empty
        Me.av5.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.av5.Circular = True
        Me.av5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.av5.ClipImage = True
        Me.av5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.av5.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.av5.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.av5.FillColor = System.Drawing.Color.Transparent
        Me.av5.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av5.ForeColor = System.Drawing.Color.White
        Me.av5.HoverColor = System.Drawing.Color.Transparent
        Me.av5.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av5.HoverRingColor = System.Drawing.Color.Empty
        Me.av5.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av5.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av5.ImagePadding = 0
        Me.av5.Location = New System.Drawing.Point(7, 8)
        Me.av5.Name = "av5"
        Me.av5.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.av5.PressedColor = System.Drawing.Color.Transparent
        Me.av5.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av5.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av5.RingColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.av5.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.av5.RingThickness = 2
        Me.av5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av5.Size = New System.Drawing.Size(28, 28)
        Me.av5.TabIndex = 0
        Me.av5.Text = "AM"
        Me.av5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.av5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.av5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.av5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nm5
        '
        Me.nm5.AnimationColor = System.Drawing.Color.Empty
        Me.nm5.BackGradientColor = System.Drawing.Color.Empty
        Me.nm5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nm5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nm5.DisabledForeColor = System.Drawing.Color.Empty
        Me.nm5.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.nm5.GlowColor = System.Drawing.Color.Empty
        Me.nm5.HighlightColor = System.Drawing.Color.Empty
        Me.nm5.LineColor = System.Drawing.Color.Empty
        Me.nm5.LineGradientColor = System.Drawing.Color.Empty
        Me.nm5.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm5.Location = New System.Drawing.Point(45, 9)
        Me.nm5.Name = "nm5"
        Me.nm5.OutlineColor = System.Drawing.Color.Empty
        Me.nm5.ShadowColor = System.Drawing.Color.Empty
        Me.nm5.Size = New System.Drawing.Size(180, 26)
        Me.nm5.TabIndex = 1
        Me.nm5.Text = "Antimalware Service"
        Me.nm5.TextGradientColor = System.Drawing.Color.Empty
        Me.nm5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st5
        '
        Me.st5.AnimationColor = System.Drawing.Color.Empty
        Me.st5.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.st5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.st5.BorderRadius = 11
        Me.st5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.st5.DisabledForeColor = System.Drawing.Color.Empty
        Me.st5.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.st5.GlowColor = System.Drawing.Color.Empty
        Me.st5.HighlightColor = System.Drawing.Color.Empty
        Me.st5.LineColor = System.Drawing.Color.Empty
        Me.st5.LineGradientColor = System.Drawing.Color.Empty
        Me.st5.LinkHoverColor = System.Drawing.Color.Empty
        Me.st5.Location = New System.Drawing.Point(226, 12)
        Me.st5.Name = "st5"
        Me.st5.OutlineColor = System.Drawing.Color.Empty
        Me.st5.ShadowColor = System.Drawing.Color.Empty
        Me.st5.Size = New System.Drawing.Size(72, 19)
        Me.st5.TabIndex = 2
        Me.st5.Text = "Running"
        Me.st5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.st5.TextGradientColor = System.Drawing.Color.Empty
        Me.st5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.st5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.st5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.st5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cc5
        '
        Me.cc5.AnimationColor = System.Drawing.Color.Empty
        Me.cc5.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cc5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cc5.BorderRadius = 8
        Me.cc5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cc5.DisabledForeColor = System.Drawing.Color.Empty
        Me.cc5.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc5.ForeColor = System.Drawing.Color.White
        Me.cc5.GlowColor = System.Drawing.Color.Empty
        Me.cc5.HighlightColor = System.Drawing.Color.Empty
        Me.cc5.LineColor = System.Drawing.Color.Empty
        Me.cc5.LineGradientColor = System.Drawing.Color.Empty
        Me.cc5.LinkHoverColor = System.Drawing.Color.Empty
        Me.cc5.Location = New System.Drawing.Point(315, 9)
        Me.cc5.Name = "cc5"
        Me.cc5.OutlineColor = System.Drawing.Color.Empty
        Me.cc5.ShadowColor = System.Drawing.Color.Empty
        Me.cc5.Size = New System.Drawing.Size(72, 26)
        Me.cc5.TabIndex = 3
        Me.cc5.Text = "4.6%"
        Me.cc5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cc5.TextGradientColor = System.Drawing.Color.Empty
        Me.cc5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cc5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cc5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cc5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cm5
        '
        Me.cm5.AnimationColor = System.Drawing.Color.Empty
        Me.cm5.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cm5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cm5.BorderRadius = 8
        Me.cm5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cm5.DisabledForeColor = System.Drawing.Color.Empty
        Me.cm5.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm5.ForeColor = System.Drawing.Color.White
        Me.cm5.GlowColor = System.Drawing.Color.Empty
        Me.cm5.HighlightColor = System.Drawing.Color.Empty
        Me.cm5.LineColor = System.Drawing.Color.Empty
        Me.cm5.LineGradientColor = System.Drawing.Color.Empty
        Me.cm5.LinkHoverColor = System.Drawing.Color.Empty
        Me.cm5.Location = New System.Drawing.Point(399, 9)
        Me.cm5.Name = "cm5"
        Me.cm5.OutlineColor = System.Drawing.Color.Empty
        Me.cm5.ShadowColor = System.Drawing.Color.Empty
        Me.cm5.Size = New System.Drawing.Size(81, 26)
        Me.cm5.TabIndex = 4
        Me.cm5.Text = "268 MB"
        Me.cm5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cm5.TextGradientColor = System.Drawing.Color.Empty
        Me.cm5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cm5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cm5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cm5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cd5
        '
        Me.cd5.AnimationColor = System.Drawing.Color.Empty
        Me.cd5.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.cd5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cd5.BorderRadius = 8
        Me.cd5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cd5.DisabledForeColor = System.Drawing.Color.Empty
        Me.cd5.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd5.ForeColor = System.Drawing.Color.White
        Me.cd5.GlowColor = System.Drawing.Color.Empty
        Me.cd5.HighlightColor = System.Drawing.Color.Empty
        Me.cd5.LineColor = System.Drawing.Color.Empty
        Me.cd5.LineGradientColor = System.Drawing.Color.Empty
        Me.cd5.LinkHoverColor = System.Drawing.Color.Empty
        Me.cd5.Location = New System.Drawing.Point(492, 9)
        Me.cd5.Name = "cd5"
        Me.cd5.OutlineColor = System.Drawing.Color.Empty
        Me.cd5.ShadowColor = System.Drawing.Color.Empty
        Me.cd5.Size = New System.Drawing.Size(72, 26)
        Me.cd5.TabIndex = 5
        Me.cd5.Text = "1.8 MB/s"
        Me.cd5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cd5.TextGradientColor = System.Drawing.Color.Empty
        Me.cd5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cd5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cd5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cd5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cn5
        '
        Me.cn5.AnimationColor = System.Drawing.Color.Empty
        Me.cn5.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cn5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cn5.BorderRadius = 8
        Me.cn5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cn5.DisabledForeColor = System.Drawing.Color.Empty
        Me.cn5.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn5.ForeColor = System.Drawing.Color.White
        Me.cn5.GlowColor = System.Drawing.Color.Empty
        Me.cn5.HighlightColor = System.Drawing.Color.Empty
        Me.cn5.LineColor = System.Drawing.Color.Empty
        Me.cn5.LineGradientColor = System.Drawing.Color.Empty
        Me.cn5.LinkHoverColor = System.Drawing.Color.Empty
        Me.cn5.Location = New System.Drawing.Point(576, 9)
        Me.cn5.Name = "cn5"
        Me.cn5.OutlineColor = System.Drawing.Color.Empty
        Me.cn5.ShadowColor = System.Drawing.Color.Empty
        Me.cn5.Size = New System.Drawing.Size(86, 26)
        Me.cn5.TabIndex = 6
        Me.cn5.Text = "0 Mbps"
        Me.cn5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cn5.TextGradientColor = System.Drawing.Color.Empty
        Me.cn5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cn5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cn5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cn5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pr6
        '
        Me.pr6.BackColor = System.Drawing.Color.Transparent
        Me.pr6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.pr6.BorderGradientColor = System.Drawing.Color.Empty
        Me.pr6.BorderRadius = 12
        Me.pr6.BorderThickness = 0
        Me.pr6.Controls.Add(Me.av6)
        Me.pr6.Controls.Add(Me.nm6)
        Me.pr6.Controls.Add(Me.st6)
        Me.pr6.Controls.Add(Me.cc6)
        Me.pr6.Controls.Add(Me.cm6)
        Me.pr6.Controls.Add(Me.cd6)
        Me.pr6.Controls.Add(Me.cn6)
        Me.pr6.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.pr6.FillGradientColor = System.Drawing.Color.Empty
        Me.pr6.HoverBorderColor = System.Drawing.Color.Empty
        Me.pr6.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.pr6.Location = New System.Drawing.Point(10, 395)
        Me.pr6.Name = "pr6"
        Me.pr6.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.pr6.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pr6.Size = New System.Drawing.Size(672, 43)
        Me.pr6.TabIndex = 20
        '
        'av6
        '
        Me.av6.BackColor = System.Drawing.Color.Transparent
        Me.av6.BadgeBorderColor = System.Drawing.Color.White
        Me.av6.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av6.BadgeTextColor = System.Drawing.Color.White
        Me.av6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.av6.BorderRadius = 9999
        Me.av6.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.av6.CheckedRingColor = System.Drawing.Color.Empty
        Me.av6.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.av6.Circular = True
        Me.av6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.av6.ClipImage = True
        Me.av6.Cursor = System.Windows.Forms.Cursors.Hand
        Me.av6.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.av6.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.av6.FillColor = System.Drawing.Color.Transparent
        Me.av6.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av6.ForeColor = System.Drawing.Color.White
        Me.av6.HoverColor = System.Drawing.Color.Transparent
        Me.av6.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av6.HoverRingColor = System.Drawing.Color.Empty
        Me.av6.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av6.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av6.ImagePadding = 0
        Me.av6.Location = New System.Drawing.Point(7, 8)
        Me.av6.Name = "av6"
        Me.av6.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.av6.PressedColor = System.Drawing.Color.Transparent
        Me.av6.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av6.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av6.RingColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.av6.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.av6.RingThickness = 2
        Me.av6.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av6.Size = New System.Drawing.Size(28, 28)
        Me.av6.TabIndex = 0
        Me.av6.Text = "DW"
        Me.av6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.av6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.av6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.av6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nm6
        '
        Me.nm6.AnimationColor = System.Drawing.Color.Empty
        Me.nm6.BackGradientColor = System.Drawing.Color.Empty
        Me.nm6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nm6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nm6.DisabledForeColor = System.Drawing.Color.Empty
        Me.nm6.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.nm6.GlowColor = System.Drawing.Color.Empty
        Me.nm6.HighlightColor = System.Drawing.Color.Empty
        Me.nm6.LineColor = System.Drawing.Color.Empty
        Me.nm6.LineGradientColor = System.Drawing.Color.Empty
        Me.nm6.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm6.Location = New System.Drawing.Point(45, 9)
        Me.nm6.Name = "nm6"
        Me.nm6.OutlineColor = System.Drawing.Color.Empty
        Me.nm6.ShadowColor = System.Drawing.Color.Empty
        Me.nm6.Size = New System.Drawing.Size(180, 26)
        Me.nm6.TabIndex = 1
        Me.nm6.Text = "Desktop Window Manager"
        Me.nm6.TextGradientColor = System.Drawing.Color.Empty
        Me.nm6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st6
        '
        Me.st6.AnimationColor = System.Drawing.Color.Empty
        Me.st6.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.st6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.st6.BorderRadius = 11
        Me.st6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.st6.DisabledForeColor = System.Drawing.Color.Empty
        Me.st6.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.st6.GlowColor = System.Drawing.Color.Empty
        Me.st6.HighlightColor = System.Drawing.Color.Empty
        Me.st6.LineColor = System.Drawing.Color.Empty
        Me.st6.LineGradientColor = System.Drawing.Color.Empty
        Me.st6.LinkHoverColor = System.Drawing.Color.Empty
        Me.st6.Location = New System.Drawing.Point(226, 12)
        Me.st6.Name = "st6"
        Me.st6.OutlineColor = System.Drawing.Color.Empty
        Me.st6.ShadowColor = System.Drawing.Color.Empty
        Me.st6.Size = New System.Drawing.Size(72, 19)
        Me.st6.TabIndex = 2
        Me.st6.Text = "Running"
        Me.st6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.st6.TextGradientColor = System.Drawing.Color.Empty
        Me.st6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.st6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.st6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.st6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cc6
        '
        Me.cc6.AnimationColor = System.Drawing.Color.Empty
        Me.cc6.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cc6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cc6.BorderRadius = 8
        Me.cc6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cc6.DisabledForeColor = System.Drawing.Color.Empty
        Me.cc6.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc6.ForeColor = System.Drawing.Color.White
        Me.cc6.GlowColor = System.Drawing.Color.Empty
        Me.cc6.HighlightColor = System.Drawing.Color.Empty
        Me.cc6.LineColor = System.Drawing.Color.Empty
        Me.cc6.LineGradientColor = System.Drawing.Color.Empty
        Me.cc6.LinkHoverColor = System.Drawing.Color.Empty
        Me.cc6.Location = New System.Drawing.Point(315, 9)
        Me.cc6.Name = "cc6"
        Me.cc6.OutlineColor = System.Drawing.Color.Empty
        Me.cc6.ShadowColor = System.Drawing.Color.Empty
        Me.cc6.Size = New System.Drawing.Size(72, 26)
        Me.cc6.TabIndex = 3
        Me.cc6.Text = "3.4%"
        Me.cc6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cc6.TextGradientColor = System.Drawing.Color.Empty
        Me.cc6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cc6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cc6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cc6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cm6
        '
        Me.cm6.AnimationColor = System.Drawing.Color.Empty
        Me.cm6.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cm6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cm6.BorderRadius = 8
        Me.cm6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cm6.DisabledForeColor = System.Drawing.Color.Empty
        Me.cm6.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm6.ForeColor = System.Drawing.Color.White
        Me.cm6.GlowColor = System.Drawing.Color.Empty
        Me.cm6.HighlightColor = System.Drawing.Color.Empty
        Me.cm6.LineColor = System.Drawing.Color.Empty
        Me.cm6.LineGradientColor = System.Drawing.Color.Empty
        Me.cm6.LinkHoverColor = System.Drawing.Color.Empty
        Me.cm6.Location = New System.Drawing.Point(399, 9)
        Me.cm6.Name = "cm6"
        Me.cm6.OutlineColor = System.Drawing.Color.Empty
        Me.cm6.ShadowColor = System.Drawing.Color.Empty
        Me.cm6.Size = New System.Drawing.Size(81, 26)
        Me.cm6.TabIndex = 4
        Me.cm6.Text = "214 MB"
        Me.cm6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cm6.TextGradientColor = System.Drawing.Color.Empty
        Me.cm6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cm6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cm6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cm6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cd6
        '
        Me.cd6.AnimationColor = System.Drawing.Color.Empty
        Me.cd6.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cd6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cd6.BorderRadius = 8
        Me.cd6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cd6.DisabledForeColor = System.Drawing.Color.Empty
        Me.cd6.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd6.ForeColor = System.Drawing.Color.White
        Me.cd6.GlowColor = System.Drawing.Color.Empty
        Me.cd6.HighlightColor = System.Drawing.Color.Empty
        Me.cd6.LineColor = System.Drawing.Color.Empty
        Me.cd6.LineGradientColor = System.Drawing.Color.Empty
        Me.cd6.LinkHoverColor = System.Drawing.Color.Empty
        Me.cd6.Location = New System.Drawing.Point(492, 9)
        Me.cd6.Name = "cd6"
        Me.cd6.OutlineColor = System.Drawing.Color.Empty
        Me.cd6.ShadowColor = System.Drawing.Color.Empty
        Me.cd6.Size = New System.Drawing.Size(72, 26)
        Me.cd6.TabIndex = 5
        Me.cd6.Text = "0.0 MB/s"
        Me.cd6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cd6.TextGradientColor = System.Drawing.Color.Empty
        Me.cd6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cd6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cd6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cd6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cn6
        '
        Me.cn6.AnimationColor = System.Drawing.Color.Empty
        Me.cn6.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cn6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cn6.BorderRadius = 8
        Me.cn6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cn6.DisabledForeColor = System.Drawing.Color.Empty
        Me.cn6.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn6.ForeColor = System.Drawing.Color.White
        Me.cn6.GlowColor = System.Drawing.Color.Empty
        Me.cn6.HighlightColor = System.Drawing.Color.Empty
        Me.cn6.LineColor = System.Drawing.Color.Empty
        Me.cn6.LineGradientColor = System.Drawing.Color.Empty
        Me.cn6.LinkHoverColor = System.Drawing.Color.Empty
        Me.cn6.Location = New System.Drawing.Point(576, 9)
        Me.cn6.Name = "cn6"
        Me.cn6.OutlineColor = System.Drawing.Color.Empty
        Me.cn6.ShadowColor = System.Drawing.Color.Empty
        Me.cn6.Size = New System.Drawing.Size(86, 26)
        Me.cn6.TabIndex = 6
        Me.cn6.Text = "0 Mbps"
        Me.cn6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cn6.TextGradientColor = System.Drawing.Color.Empty
        Me.cn6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cn6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cn6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cn6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pr7
        '
        Me.pr7.BackColor = System.Drawing.Color.Transparent
        Me.pr7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.pr7.BorderGradientColor = System.Drawing.Color.Empty
        Me.pr7.BorderRadius = 12
        Me.pr7.BorderThickness = 0
        Me.pr7.Controls.Add(Me.av7)
        Me.pr7.Controls.Add(Me.nm7)
        Me.pr7.Controls.Add(Me.st7)
        Me.pr7.Controls.Add(Me.cc7)
        Me.pr7.Controls.Add(Me.cm7)
        Me.pr7.Controls.Add(Me.cd7)
        Me.pr7.Controls.Add(Me.cn7)
        Me.pr7.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.pr7.FillGradientColor = System.Drawing.Color.Empty
        Me.pr7.HoverBorderColor = System.Drawing.Color.Empty
        Me.pr7.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.pr7.Location = New System.Drawing.Point(10, 444)
        Me.pr7.Name = "pr7"
        Me.pr7.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.pr7.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pr7.Size = New System.Drawing.Size(672, 43)
        Me.pr7.TabIndex = 21
        '
        'av7
        '
        Me.av7.BackColor = System.Drawing.Color.Transparent
        Me.av7.BadgeBorderColor = System.Drawing.Color.White
        Me.av7.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av7.BadgeTextColor = System.Drawing.Color.White
        Me.av7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.av7.BorderRadius = 9999
        Me.av7.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.av7.CheckedRingColor = System.Drawing.Color.Empty
        Me.av7.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.av7.Circular = True
        Me.av7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.av7.ClipImage = True
        Me.av7.Cursor = System.Windows.Forms.Cursors.Hand
        Me.av7.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.av7.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.av7.FillColor = System.Drawing.Color.Transparent
        Me.av7.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av7.ForeColor = System.Drawing.Color.White
        Me.av7.HoverColor = System.Drawing.Color.Transparent
        Me.av7.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av7.HoverRingColor = System.Drawing.Color.Empty
        Me.av7.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av7.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av7.ImagePadding = 0
        Me.av7.Location = New System.Drawing.Point(7, 8)
        Me.av7.Name = "av7"
        Me.av7.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.av7.PressedColor = System.Drawing.Color.Transparent
        Me.av7.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av7.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av7.RingColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.av7.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.av7.RingThickness = 2
        Me.av7.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av7.Size = New System.Drawing.Size(28, 28)
        Me.av7.TabIndex = 0
        Me.av7.Text = "MT"
        Me.av7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.av7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.av7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.av7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nm7
        '
        Me.nm7.AnimationColor = System.Drawing.Color.Empty
        Me.nm7.BackGradientColor = System.Drawing.Color.Empty
        Me.nm7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nm7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nm7.DisabledForeColor = System.Drawing.Color.Empty
        Me.nm7.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.nm7.GlowColor = System.Drawing.Color.Empty
        Me.nm7.HighlightColor = System.Drawing.Color.Empty
        Me.nm7.LineColor = System.Drawing.Color.Empty
        Me.nm7.LineGradientColor = System.Drawing.Color.Empty
        Me.nm7.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm7.Location = New System.Drawing.Point(45, 9)
        Me.nm7.Name = "nm7"
        Me.nm7.OutlineColor = System.Drawing.Color.Empty
        Me.nm7.ShadowColor = System.Drawing.Color.Empty
        Me.nm7.Size = New System.Drawing.Size(180, 26)
        Me.nm7.TabIndex = 1
        Me.nm7.Text = "Microsoft Teams"
        Me.nm7.TextGradientColor = System.Drawing.Color.Empty
        Me.nm7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st7
        '
        Me.st7.AnimationColor = System.Drawing.Color.Empty
        Me.st7.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(66, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.st7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.st7.BorderRadius = 11
        Me.st7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.st7.DisabledForeColor = System.Drawing.Color.Empty
        Me.st7.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.st7.GlowColor = System.Drawing.Color.Empty
        Me.st7.HighlightColor = System.Drawing.Color.Empty
        Me.st7.LineColor = System.Drawing.Color.Empty
        Me.st7.LineGradientColor = System.Drawing.Color.Empty
        Me.st7.LinkHoverColor = System.Drawing.Color.Empty
        Me.st7.Location = New System.Drawing.Point(226, 12)
        Me.st7.Name = "st7"
        Me.st7.OutlineColor = System.Drawing.Color.Empty
        Me.st7.ShadowColor = System.Drawing.Color.Empty
        Me.st7.Size = New System.Drawing.Size(72, 19)
        Me.st7.TabIndex = 2
        Me.st7.Text = "Suspended"
        Me.st7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.st7.TextGradientColor = System.Drawing.Color.Empty
        Me.st7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.st7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.st7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.st7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cc7
        '
        Me.cc7.AnimationColor = System.Drawing.Color.Empty
        Me.cc7.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cc7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cc7.BorderRadius = 8
        Me.cc7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cc7.DisabledForeColor = System.Drawing.Color.Empty
        Me.cc7.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc7.ForeColor = System.Drawing.Color.White
        Me.cc7.GlowColor = System.Drawing.Color.Empty
        Me.cc7.HighlightColor = System.Drawing.Color.Empty
        Me.cc7.LineColor = System.Drawing.Color.Empty
        Me.cc7.LineGradientColor = System.Drawing.Color.Empty
        Me.cc7.LinkHoverColor = System.Drawing.Color.Empty
        Me.cc7.Location = New System.Drawing.Point(315, 9)
        Me.cc7.Name = "cc7"
        Me.cc7.OutlineColor = System.Drawing.Color.Empty
        Me.cc7.ShadowColor = System.Drawing.Color.Empty
        Me.cc7.Size = New System.Drawing.Size(72, 26)
        Me.cc7.TabIndex = 3
        Me.cc7.Text = "0.0%"
        Me.cc7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cc7.TextGradientColor = System.Drawing.Color.Empty
        Me.cc7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cc7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cc7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cc7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cm7
        '
        Me.cm7.AnimationColor = System.Drawing.Color.Empty
        Me.cm7.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cm7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cm7.BorderRadius = 8
        Me.cm7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cm7.DisabledForeColor = System.Drawing.Color.Empty
        Me.cm7.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm7.ForeColor = System.Drawing.Color.White
        Me.cm7.GlowColor = System.Drawing.Color.Empty
        Me.cm7.HighlightColor = System.Drawing.Color.Empty
        Me.cm7.LineColor = System.Drawing.Color.Empty
        Me.cm7.LineGradientColor = System.Drawing.Color.Empty
        Me.cm7.LinkHoverColor = System.Drawing.Color.Empty
        Me.cm7.Location = New System.Drawing.Point(399, 9)
        Me.cm7.Name = "cm7"
        Me.cm7.OutlineColor = System.Drawing.Color.Empty
        Me.cm7.ShadowColor = System.Drawing.Color.Empty
        Me.cm7.Size = New System.Drawing.Size(81, 26)
        Me.cm7.TabIndex = 4
        Me.cm7.Text = "188 MB"
        Me.cm7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cm7.TextGradientColor = System.Drawing.Color.Empty
        Me.cm7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cm7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cm7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cm7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cd7
        '
        Me.cd7.AnimationColor = System.Drawing.Color.Empty
        Me.cd7.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cd7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cd7.BorderRadius = 8
        Me.cd7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cd7.DisabledForeColor = System.Drawing.Color.Empty
        Me.cd7.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd7.ForeColor = System.Drawing.Color.White
        Me.cd7.GlowColor = System.Drawing.Color.Empty
        Me.cd7.HighlightColor = System.Drawing.Color.Empty
        Me.cd7.LineColor = System.Drawing.Color.Empty
        Me.cd7.LineGradientColor = System.Drawing.Color.Empty
        Me.cd7.LinkHoverColor = System.Drawing.Color.Empty
        Me.cd7.Location = New System.Drawing.Point(492, 9)
        Me.cd7.Name = "cd7"
        Me.cd7.OutlineColor = System.Drawing.Color.Empty
        Me.cd7.ShadowColor = System.Drawing.Color.Empty
        Me.cd7.Size = New System.Drawing.Size(72, 26)
        Me.cd7.TabIndex = 5
        Me.cd7.Text = "0.0 MB/s"
        Me.cd7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cd7.TextGradientColor = System.Drawing.Color.Empty
        Me.cd7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cd7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cd7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cd7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cn7
        '
        Me.cn7.AnimationColor = System.Drawing.Color.Empty
        Me.cn7.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cn7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cn7.BorderRadius = 8
        Me.cn7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cn7.DisabledForeColor = System.Drawing.Color.Empty
        Me.cn7.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn7.ForeColor = System.Drawing.Color.White
        Me.cn7.GlowColor = System.Drawing.Color.Empty
        Me.cn7.HighlightColor = System.Drawing.Color.Empty
        Me.cn7.LineColor = System.Drawing.Color.Empty
        Me.cn7.LineGradientColor = System.Drawing.Color.Empty
        Me.cn7.LinkHoverColor = System.Drawing.Color.Empty
        Me.cn7.Location = New System.Drawing.Point(576, 9)
        Me.cn7.Name = "cn7"
        Me.cn7.OutlineColor = System.Drawing.Color.Empty
        Me.cn7.ShadowColor = System.Drawing.Color.Empty
        Me.cn7.Size = New System.Drawing.Size(86, 26)
        Me.cn7.TabIndex = 6
        Me.cn7.Text = "0 Mbps"
        Me.cn7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cn7.TextGradientColor = System.Drawing.Color.Empty
        Me.cn7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cn7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cn7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cn7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pr8
        '
        Me.pr8.BackColor = System.Drawing.Color.Transparent
        Me.pr8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.pr8.BorderGradientColor = System.Drawing.Color.Empty
        Me.pr8.BorderRadius = 12
        Me.pr8.BorderThickness = 0
        Me.pr8.Controls.Add(Me.av8)
        Me.pr8.Controls.Add(Me.nm8)
        Me.pr8.Controls.Add(Me.st8)
        Me.pr8.Controls.Add(Me.cc8)
        Me.pr8.Controls.Add(Me.cm8)
        Me.pr8.Controls.Add(Me.cd8)
        Me.pr8.Controls.Add(Me.cn8)
        Me.pr8.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.pr8.FillGradientColor = System.Drawing.Color.Empty
        Me.pr8.HoverBorderColor = System.Drawing.Color.Empty
        Me.pr8.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.pr8.Location = New System.Drawing.Point(10, 492)
        Me.pr8.Name = "pr8"
        Me.pr8.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.pr8.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pr8.Size = New System.Drawing.Size(672, 43)
        Me.pr8.TabIndex = 22
        '
        'av8
        '
        Me.av8.BackColor = System.Drawing.Color.Transparent
        Me.av8.BadgeBorderColor = System.Drawing.Color.White
        Me.av8.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av8.BadgeTextColor = System.Drawing.Color.White
        Me.av8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.av8.BorderRadius = 9999
        Me.av8.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.av8.CheckedRingColor = System.Drawing.Color.Empty
        Me.av8.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.av8.Circular = True
        Me.av8.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.av8.ClipImage = True
        Me.av8.Cursor = System.Windows.Forms.Cursors.Hand
        Me.av8.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.av8.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.av8.FillColor = System.Drawing.Color.Transparent
        Me.av8.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av8.ForeColor = System.Drawing.Color.White
        Me.av8.HoverColor = System.Drawing.Color.Transparent
        Me.av8.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av8.HoverRingColor = System.Drawing.Color.Empty
        Me.av8.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av8.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av8.ImagePadding = 0
        Me.av8.Location = New System.Drawing.Point(7, 8)
        Me.av8.Name = "av8"
        Me.av8.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.av8.PressedColor = System.Drawing.Color.Transparent
        Me.av8.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av8.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av8.RingColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.av8.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.av8.RingThickness = 2
        Me.av8.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av8.Size = New System.Drawing.Size(28, 28)
        Me.av8.TabIndex = 0
        Me.av8.Text = "SY"
        Me.av8.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.av8.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.av8.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.av8.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nm8
        '
        Me.nm8.AnimationColor = System.Drawing.Color.Empty
        Me.nm8.BackGradientColor = System.Drawing.Color.Empty
        Me.nm8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nm8.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nm8.DisabledForeColor = System.Drawing.Color.Empty
        Me.nm8.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.nm8.GlowColor = System.Drawing.Color.Empty
        Me.nm8.HighlightColor = System.Drawing.Color.Empty
        Me.nm8.LineColor = System.Drawing.Color.Empty
        Me.nm8.LineGradientColor = System.Drawing.Color.Empty
        Me.nm8.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm8.Location = New System.Drawing.Point(45, 9)
        Me.nm8.Name = "nm8"
        Me.nm8.OutlineColor = System.Drawing.Color.Empty
        Me.nm8.ShadowColor = System.Drawing.Color.Empty
        Me.nm8.Size = New System.Drawing.Size(180, 26)
        Me.nm8.TabIndex = 1
        Me.nm8.Text = "System"
        Me.nm8.TextGradientColor = System.Drawing.Color.Empty
        Me.nm8.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm8.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm8.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm8.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st8
        '
        Me.st8.AnimationColor = System.Drawing.Color.Empty
        Me.st8.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.st8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.st8.BorderRadius = 11
        Me.st8.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.st8.DisabledForeColor = System.Drawing.Color.Empty
        Me.st8.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.st8.GlowColor = System.Drawing.Color.Empty
        Me.st8.HighlightColor = System.Drawing.Color.Empty
        Me.st8.LineColor = System.Drawing.Color.Empty
        Me.st8.LineGradientColor = System.Drawing.Color.Empty
        Me.st8.LinkHoverColor = System.Drawing.Color.Empty
        Me.st8.Location = New System.Drawing.Point(226, 12)
        Me.st8.Name = "st8"
        Me.st8.OutlineColor = System.Drawing.Color.Empty
        Me.st8.ShadowColor = System.Drawing.Color.Empty
        Me.st8.Size = New System.Drawing.Size(72, 19)
        Me.st8.TabIndex = 2
        Me.st8.Text = "Running"
        Me.st8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.st8.TextGradientColor = System.Drawing.Color.Empty
        Me.st8.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.st8.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.st8.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.st8.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cc8
        '
        Me.cc8.AnimationColor = System.Drawing.Color.Empty
        Me.cc8.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cc8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cc8.BorderRadius = 8
        Me.cc8.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cc8.DisabledForeColor = System.Drawing.Color.Empty
        Me.cc8.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc8.ForeColor = System.Drawing.Color.White
        Me.cc8.GlowColor = System.Drawing.Color.Empty
        Me.cc8.HighlightColor = System.Drawing.Color.Empty
        Me.cc8.LineColor = System.Drawing.Color.Empty
        Me.cc8.LineGradientColor = System.Drawing.Color.Empty
        Me.cc8.LinkHoverColor = System.Drawing.Color.Empty
        Me.cc8.Location = New System.Drawing.Point(315, 9)
        Me.cc8.Name = "cc8"
        Me.cc8.OutlineColor = System.Drawing.Color.Empty
        Me.cc8.ShadowColor = System.Drawing.Color.Empty
        Me.cc8.Size = New System.Drawing.Size(72, 26)
        Me.cc8.TabIndex = 3
        Me.cc8.Text = "0.6%"
        Me.cc8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cc8.TextGradientColor = System.Drawing.Color.Empty
        Me.cc8.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cc8.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cc8.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cc8.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cm8
        '
        Me.cm8.AnimationColor = System.Drawing.Color.Empty
        Me.cm8.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cm8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cm8.BorderRadius = 8
        Me.cm8.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cm8.DisabledForeColor = System.Drawing.Color.Empty
        Me.cm8.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm8.ForeColor = System.Drawing.Color.White
        Me.cm8.GlowColor = System.Drawing.Color.Empty
        Me.cm8.HighlightColor = System.Drawing.Color.Empty
        Me.cm8.LineColor = System.Drawing.Color.Empty
        Me.cm8.LineGradientColor = System.Drawing.Color.Empty
        Me.cm8.LinkHoverColor = System.Drawing.Color.Empty
        Me.cm8.Location = New System.Drawing.Point(399, 9)
        Me.cm8.Name = "cm8"
        Me.cm8.OutlineColor = System.Drawing.Color.Empty
        Me.cm8.ShadowColor = System.Drawing.Color.Empty
        Me.cm8.Size = New System.Drawing.Size(81, 26)
        Me.cm8.TabIndex = 4
        Me.cm8.Text = "0.1 MB"
        Me.cm8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cm8.TextGradientColor = System.Drawing.Color.Empty
        Me.cm8.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cm8.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cm8.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cm8.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cd8
        '
        Me.cd8.AnimationColor = System.Drawing.Color.Empty
        Me.cd8.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cd8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cd8.BorderRadius = 8
        Me.cd8.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cd8.DisabledForeColor = System.Drawing.Color.Empty
        Me.cd8.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd8.ForeColor = System.Drawing.Color.White
        Me.cd8.GlowColor = System.Drawing.Color.Empty
        Me.cd8.HighlightColor = System.Drawing.Color.Empty
        Me.cd8.LineColor = System.Drawing.Color.Empty
        Me.cd8.LineGradientColor = System.Drawing.Color.Empty
        Me.cd8.LinkHoverColor = System.Drawing.Color.Empty
        Me.cd8.Location = New System.Drawing.Point(492, 9)
        Me.cd8.Name = "cd8"
        Me.cd8.OutlineColor = System.Drawing.Color.Empty
        Me.cd8.ShadowColor = System.Drawing.Color.Empty
        Me.cd8.Size = New System.Drawing.Size(72, 26)
        Me.cd8.TabIndex = 5
        Me.cd8.Text = "0.2 MB/s"
        Me.cd8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cd8.TextGradientColor = System.Drawing.Color.Empty
        Me.cd8.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cd8.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cd8.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cd8.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cn8
        '
        Me.cn8.AnimationColor = System.Drawing.Color.Empty
        Me.cn8.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cn8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cn8.BorderRadius = 8
        Me.cn8.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cn8.DisabledForeColor = System.Drawing.Color.Empty
        Me.cn8.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn8.ForeColor = System.Drawing.Color.White
        Me.cn8.GlowColor = System.Drawing.Color.Empty
        Me.cn8.HighlightColor = System.Drawing.Color.Empty
        Me.cn8.LineColor = System.Drawing.Color.Empty
        Me.cn8.LineGradientColor = System.Drawing.Color.Empty
        Me.cn8.LinkHoverColor = System.Drawing.Color.Empty
        Me.cn8.Location = New System.Drawing.Point(576, 9)
        Me.cn8.Name = "cn8"
        Me.cn8.OutlineColor = System.Drawing.Color.Empty
        Me.cn8.ShadowColor = System.Drawing.Color.Empty
        Me.cn8.Size = New System.Drawing.Size(86, 26)
        Me.cn8.TabIndex = 6
        Me.cn8.Text = "0 Mbps"
        Me.cn8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cn8.TextGradientColor = System.Drawing.Color.Empty
        Me.cn8.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cn8.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cn8.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cn8.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pr9
        '
        Me.pr9.BackColor = System.Drawing.Color.Transparent
        Me.pr9.BorderColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.pr9.BorderGradientColor = System.Drawing.Color.Empty
        Me.pr9.BorderRadius = 12
        Me.pr9.Controls.Add(Me.av9)
        Me.pr9.Controls.Add(Me.nm9)
        Me.pr9.Controls.Add(Me.st9)
        Me.pr9.Controls.Add(Me.cc9)
        Me.pr9.Controls.Add(Me.cm9)
        Me.pr9.Controls.Add(Me.cd9)
        Me.pr9.Controls.Add(Me.cn9)
        Me.pr9.FillColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pr9.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pr9.GradientAngle = 30.0!
        Me.pr9.HoverBorderColor = System.Drawing.Color.Empty
        Me.pr9.HoverFillColor = System.Drawing.Color.Empty
        Me.pr9.Location = New System.Drawing.Point(10, 541)
        Me.pr9.Name = "pr9"
        Me.pr9.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.pr9.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pr9.Size = New System.Drawing.Size(672, 43)
        Me.pr9.TabIndex = 23
        '
        'av9
        '
        Me.av9.BackColor = System.Drawing.Color.Transparent
        Me.av9.BadgeBorderColor = System.Drawing.Color.White
        Me.av9.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av9.BadgeTextColor = System.Drawing.Color.White
        Me.av9.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.av9.BorderRadius = 9999
        Me.av9.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.av9.CheckedRingColor = System.Drawing.Color.Empty
        Me.av9.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.av9.Circular = True
        Me.av9.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.av9.ClipImage = True
        Me.av9.Cursor = System.Windows.Forms.Cursors.Hand
        Me.av9.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.av9.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.av9.FillColor = System.Drawing.Color.Transparent
        Me.av9.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av9.ForeColor = System.Drawing.Color.White
        Me.av9.HoverColor = System.Drawing.Color.Transparent
        Me.av9.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av9.HoverRingColor = System.Drawing.Color.Empty
        Me.av9.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av9.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av9.ImagePadding = 0
        Me.av9.Location = New System.Drawing.Point(7, 8)
        Me.av9.Name = "av9"
        Me.av9.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.av9.PressedColor = System.Drawing.Color.Transparent
        Me.av9.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av9.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av9.RingColor = System.Drawing.Color.FromArgb(CType(CType(132, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(22, Byte), Integer))
        Me.av9.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.av9.RingThickness = 2
        Me.av9.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av9.Size = New System.Drawing.Size(28, 28)
        Me.av9.TabIndex = 0
        Me.av9.Text = "NJ"
        Me.av9.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.av9.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.av9.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.av9.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nm9
        '
        Me.nm9.AnimationColor = System.Drawing.Color.Empty
        Me.nm9.BackGradientColor = System.Drawing.Color.Empty
        Me.nm9.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nm9.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nm9.DisabledForeColor = System.Drawing.Color.Empty
        Me.nm9.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.nm9.GlowColor = System.Drawing.Color.Empty
        Me.nm9.HighlightColor = System.Drawing.Color.Empty
        Me.nm9.LineColor = System.Drawing.Color.Empty
        Me.nm9.LineGradientColor = System.Drawing.Color.Empty
        Me.nm9.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm9.Location = New System.Drawing.Point(45, 9)
        Me.nm9.Name = "nm9"
        Me.nm9.OutlineColor = System.Drawing.Color.Empty
        Me.nm9.ShadowColor = System.Drawing.Color.Empty
        Me.nm9.Size = New System.Drawing.Size(180, 26)
        Me.nm9.TabIndex = 1
        Me.nm9.Text = "Node.js JavaScript"
        Me.nm9.TextGradientColor = System.Drawing.Color.Empty
        Me.nm9.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm9.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm9.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm9.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st9
        '
        Me.st9.AnimationColor = System.Drawing.Color.Empty
        Me.st9.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.st9.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.st9.BorderRadius = 11
        Me.st9.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.st9.DisabledForeColor = System.Drawing.Color.Empty
        Me.st9.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.st9.GlowColor = System.Drawing.Color.Empty
        Me.st9.HighlightColor = System.Drawing.Color.Empty
        Me.st9.LineColor = System.Drawing.Color.Empty
        Me.st9.LineGradientColor = System.Drawing.Color.Empty
        Me.st9.LinkHoverColor = System.Drawing.Color.Empty
        Me.st9.Location = New System.Drawing.Point(226, 12)
        Me.st9.Name = "st9"
        Me.st9.OutlineColor = System.Drawing.Color.Empty
        Me.st9.ShadowColor = System.Drawing.Color.Empty
        Me.st9.Size = New System.Drawing.Size(72, 19)
        Me.st9.TabIndex = 2
        Me.st9.Text = "Running"
        Me.st9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.st9.TextGradientColor = System.Drawing.Color.Empty
        Me.st9.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.st9.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.st9.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.st9.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cc9
        '
        Me.cc9.AnimationColor = System.Drawing.Color.Empty
        Me.cc9.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.cc9.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cc9.BorderRadius = 8
        Me.cc9.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cc9.DisabledForeColor = System.Drawing.Color.Empty
        Me.cc9.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc9.ForeColor = System.Drawing.Color.White
        Me.cc9.GlowColor = System.Drawing.Color.Empty
        Me.cc9.HighlightColor = System.Drawing.Color.Empty
        Me.cc9.LineColor = System.Drawing.Color.Empty
        Me.cc9.LineGradientColor = System.Drawing.Color.Empty
        Me.cc9.LinkHoverColor = System.Drawing.Color.Empty
        Me.cc9.Location = New System.Drawing.Point(315, 9)
        Me.cc9.Name = "cc9"
        Me.cc9.OutlineColor = System.Drawing.Color.Empty
        Me.cc9.ShadowColor = System.Drawing.Color.Empty
        Me.cc9.Size = New System.Drawing.Size(72, 26)
        Me.cc9.TabIndex = 3
        Me.cc9.Text = "31.5%"
        Me.cc9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cc9.TextGradientColor = System.Drawing.Color.Empty
        Me.cc9.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cc9.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cc9.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cc9.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cm9
        '
        Me.cm9.AnimationColor = System.Drawing.Color.Empty
        Me.cm9.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.cm9.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cm9.BorderRadius = 8
        Me.cm9.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cm9.DisabledForeColor = System.Drawing.Color.Empty
        Me.cm9.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm9.ForeColor = System.Drawing.Color.White
        Me.cm9.GlowColor = System.Drawing.Color.Empty
        Me.cm9.HighlightColor = System.Drawing.Color.Empty
        Me.cm9.LineColor = System.Drawing.Color.Empty
        Me.cm9.LineGradientColor = System.Drawing.Color.Empty
        Me.cm9.LinkHoverColor = System.Drawing.Color.Empty
        Me.cm9.Location = New System.Drawing.Point(399, 9)
        Me.cm9.Name = "cm9"
        Me.cm9.OutlineColor = System.Drawing.Color.Empty
        Me.cm9.ShadowColor = System.Drawing.Color.Empty
        Me.cm9.Size = New System.Drawing.Size(81, 26)
        Me.cm9.TabIndex = 4
        Me.cm9.Text = "540 MB"
        Me.cm9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cm9.TextGradientColor = System.Drawing.Color.Empty
        Me.cm9.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cm9.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cm9.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cm9.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cd9
        '
        Me.cd9.AnimationColor = System.Drawing.Color.Empty
        Me.cd9.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cd9.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cd9.BorderRadius = 8
        Me.cd9.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cd9.DisabledForeColor = System.Drawing.Color.Empty
        Me.cd9.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd9.ForeColor = System.Drawing.Color.White
        Me.cd9.GlowColor = System.Drawing.Color.Empty
        Me.cd9.HighlightColor = System.Drawing.Color.Empty
        Me.cd9.LineColor = System.Drawing.Color.Empty
        Me.cd9.LineGradientColor = System.Drawing.Color.Empty
        Me.cd9.LinkHoverColor = System.Drawing.Color.Empty
        Me.cd9.Location = New System.Drawing.Point(492, 9)
        Me.cd9.Name = "cd9"
        Me.cd9.OutlineColor = System.Drawing.Color.Empty
        Me.cd9.ShadowColor = System.Drawing.Color.Empty
        Me.cd9.Size = New System.Drawing.Size(72, 26)
        Me.cd9.TabIndex = 5
        Me.cd9.Text = "0.0 MB/s"
        Me.cd9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cd9.TextGradientColor = System.Drawing.Color.Empty
        Me.cd9.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cd9.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cd9.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cd9.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cn9
        '
        Me.cn9.AnimationColor = System.Drawing.Color.Empty
        Me.cn9.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cn9.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cn9.BorderRadius = 8
        Me.cn9.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cn9.DisabledForeColor = System.Drawing.Color.Empty
        Me.cn9.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn9.ForeColor = System.Drawing.Color.White
        Me.cn9.GlowColor = System.Drawing.Color.Empty
        Me.cn9.HighlightColor = System.Drawing.Color.Empty
        Me.cn9.LineColor = System.Drawing.Color.Empty
        Me.cn9.LineGradientColor = System.Drawing.Color.Empty
        Me.cn9.LinkHoverColor = System.Drawing.Color.Empty
        Me.cn9.Location = New System.Drawing.Point(576, 9)
        Me.cn9.Name = "cn9"
        Me.cn9.OutlineColor = System.Drawing.Color.Empty
        Me.cn9.ShadowColor = System.Drawing.Color.Empty
        Me.cn9.Size = New System.Drawing.Size(86, 26)
        Me.cn9.TabIndex = 6
        Me.cn9.Text = "0 Mbps"
        Me.cn9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cn9.TextGradientColor = System.Drawing.Color.Empty
        Me.cn9.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cn9.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cn9.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cn9.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pr10
        '
        Me.pr10.BackColor = System.Drawing.Color.Transparent
        Me.pr10.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.pr10.BorderGradientColor = System.Drawing.Color.Empty
        Me.pr10.BorderRadius = 12
        Me.pr10.BorderThickness = 0
        Me.pr10.Controls.Add(Me.av10)
        Me.pr10.Controls.Add(Me.nm10)
        Me.pr10.Controls.Add(Me.st10)
        Me.pr10.Controls.Add(Me.cc10)
        Me.pr10.Controls.Add(Me.cm10)
        Me.pr10.Controls.Add(Me.cd10)
        Me.pr10.Controls.Add(Me.cn10)
        Me.pr10.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.pr10.FillGradientColor = System.Drawing.Color.Empty
        Me.pr10.HoverBorderColor = System.Drawing.Color.Empty
        Me.pr10.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.pr10.Location = New System.Drawing.Point(10, 589)
        Me.pr10.Name = "pr10"
        Me.pr10.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.pr10.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pr10.Size = New System.Drawing.Size(672, 43)
        Me.pr10.TabIndex = 24
        '
        'av10
        '
        Me.av10.BackColor = System.Drawing.Color.Transparent
        Me.av10.BadgeBorderColor = System.Drawing.Color.White
        Me.av10.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av10.BadgeTextColor = System.Drawing.Color.White
        Me.av10.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.av10.BorderRadius = 9999
        Me.av10.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.av10.CheckedRingColor = System.Drawing.Color.Empty
        Me.av10.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.av10.Circular = True
        Me.av10.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.av10.ClipImage = True
        Me.av10.Cursor = System.Windows.Forms.Cursors.Hand
        Me.av10.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.av10.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.av10.FillColor = System.Drawing.Color.Transparent
        Me.av10.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av10.ForeColor = System.Drawing.Color.White
        Me.av10.HoverColor = System.Drawing.Color.Transparent
        Me.av10.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av10.HoverRingColor = System.Drawing.Color.Empty
        Me.av10.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av10.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av10.ImagePadding = 0
        Me.av10.Location = New System.Drawing.Point(7, 8)
        Me.av10.Name = "av10"
        Me.av10.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.av10.PressedColor = System.Drawing.Color.Transparent
        Me.av10.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av10.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av10.RingColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.av10.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.av10.RingThickness = 2
        Me.av10.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av10.Size = New System.Drawing.Size(28, 28)
        Me.av10.TabIndex = 0
        Me.av10.Text = "OD"
        Me.av10.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.av10.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.av10.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.av10.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nm10
        '
        Me.nm10.AnimationColor = System.Drawing.Color.Empty
        Me.nm10.BackGradientColor = System.Drawing.Color.Empty
        Me.nm10.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nm10.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nm10.DisabledForeColor = System.Drawing.Color.Empty
        Me.nm10.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.nm10.GlowColor = System.Drawing.Color.Empty
        Me.nm10.HighlightColor = System.Drawing.Color.Empty
        Me.nm10.LineColor = System.Drawing.Color.Empty
        Me.nm10.LineGradientColor = System.Drawing.Color.Empty
        Me.nm10.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm10.Location = New System.Drawing.Point(45, 9)
        Me.nm10.Name = "nm10"
        Me.nm10.OutlineColor = System.Drawing.Color.Empty
        Me.nm10.ShadowColor = System.Drawing.Color.Empty
        Me.nm10.Size = New System.Drawing.Size(180, 26)
        Me.nm10.TabIndex = 1
        Me.nm10.Text = "OneDrive"
        Me.nm10.TextGradientColor = System.Drawing.Color.Empty
        Me.nm10.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm10.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm10.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm10.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st10
        '
        Me.st10.AnimationColor = System.Drawing.Color.Empty
        Me.st10.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.st10.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.st10.BorderRadius = 11
        Me.st10.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.st10.DisabledForeColor = System.Drawing.Color.Empty
        Me.st10.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.st10.GlowColor = System.Drawing.Color.Empty
        Me.st10.HighlightColor = System.Drawing.Color.Empty
        Me.st10.LineColor = System.Drawing.Color.Empty
        Me.st10.LineGradientColor = System.Drawing.Color.Empty
        Me.st10.LinkHoverColor = System.Drawing.Color.Empty
        Me.st10.Location = New System.Drawing.Point(226, 12)
        Me.st10.Name = "st10"
        Me.st10.OutlineColor = System.Drawing.Color.Empty
        Me.st10.ShadowColor = System.Drawing.Color.Empty
        Me.st10.Size = New System.Drawing.Size(72, 19)
        Me.st10.TabIndex = 2
        Me.st10.Text = "Running"
        Me.st10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.st10.TextGradientColor = System.Drawing.Color.Empty
        Me.st10.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.st10.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.st10.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.st10.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cc10
        '
        Me.cc10.AnimationColor = System.Drawing.Color.Empty
        Me.cc10.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cc10.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cc10.BorderRadius = 8
        Me.cc10.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cc10.DisabledForeColor = System.Drawing.Color.Empty
        Me.cc10.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc10.ForeColor = System.Drawing.Color.White
        Me.cc10.GlowColor = System.Drawing.Color.Empty
        Me.cc10.HighlightColor = System.Drawing.Color.Empty
        Me.cc10.LineColor = System.Drawing.Color.Empty
        Me.cc10.LineGradientColor = System.Drawing.Color.Empty
        Me.cc10.LinkHoverColor = System.Drawing.Color.Empty
        Me.cc10.Location = New System.Drawing.Point(315, 9)
        Me.cc10.Name = "cc10"
        Me.cc10.OutlineColor = System.Drawing.Color.Empty
        Me.cc10.ShadowColor = System.Drawing.Color.Empty
        Me.cc10.Size = New System.Drawing.Size(72, 26)
        Me.cc10.TabIndex = 3
        Me.cc10.Text = "0.4%"
        Me.cc10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cc10.TextGradientColor = System.Drawing.Color.Empty
        Me.cc10.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cc10.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cc10.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cc10.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cm10
        '
        Me.cm10.AnimationColor = System.Drawing.Color.Empty
        Me.cm10.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cm10.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cm10.BorderRadius = 8
        Me.cm10.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cm10.DisabledForeColor = System.Drawing.Color.Empty
        Me.cm10.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm10.ForeColor = System.Drawing.Color.White
        Me.cm10.GlowColor = System.Drawing.Color.Empty
        Me.cm10.HighlightColor = System.Drawing.Color.Empty
        Me.cm10.LineColor = System.Drawing.Color.Empty
        Me.cm10.LineGradientColor = System.Drawing.Color.Empty
        Me.cm10.LinkHoverColor = System.Drawing.Color.Empty
        Me.cm10.Location = New System.Drawing.Point(399, 9)
        Me.cm10.Name = "cm10"
        Me.cm10.OutlineColor = System.Drawing.Color.Empty
        Me.cm10.ShadowColor = System.Drawing.Color.Empty
        Me.cm10.Size = New System.Drawing.Size(81, 26)
        Me.cm10.TabIndex = 4
        Me.cm10.Text = "98 MB"
        Me.cm10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cm10.TextGradientColor = System.Drawing.Color.Empty
        Me.cm10.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cm10.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cm10.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cm10.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cd10
        '
        Me.cd10.AnimationColor = System.Drawing.Color.Empty
        Me.cd10.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cd10.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cd10.BorderRadius = 8
        Me.cd10.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cd10.DisabledForeColor = System.Drawing.Color.Empty
        Me.cd10.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd10.ForeColor = System.Drawing.Color.White
        Me.cd10.GlowColor = System.Drawing.Color.Empty
        Me.cd10.HighlightColor = System.Drawing.Color.Empty
        Me.cd10.LineColor = System.Drawing.Color.Empty
        Me.cd10.LineGradientColor = System.Drawing.Color.Empty
        Me.cd10.LinkHoverColor = System.Drawing.Color.Empty
        Me.cd10.Location = New System.Drawing.Point(492, 9)
        Me.cd10.Name = "cd10"
        Me.cd10.OutlineColor = System.Drawing.Color.Empty
        Me.cd10.ShadowColor = System.Drawing.Color.Empty
        Me.cd10.Size = New System.Drawing.Size(72, 26)
        Me.cd10.TabIndex = 5
        Me.cd10.Text = "0.0 MB/s"
        Me.cd10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cd10.TextGradientColor = System.Drawing.Color.Empty
        Me.cd10.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cd10.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cd10.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cd10.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cn10
        '
        Me.cn10.AnimationColor = System.Drawing.Color.Empty
        Me.cn10.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cn10.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cn10.BorderRadius = 8
        Me.cn10.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cn10.DisabledForeColor = System.Drawing.Color.Empty
        Me.cn10.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn10.ForeColor = System.Drawing.Color.White
        Me.cn10.GlowColor = System.Drawing.Color.Empty
        Me.cn10.HighlightColor = System.Drawing.Color.Empty
        Me.cn10.LineColor = System.Drawing.Color.Empty
        Me.cn10.LineGradientColor = System.Drawing.Color.Empty
        Me.cn10.LinkHoverColor = System.Drawing.Color.Empty
        Me.cn10.Location = New System.Drawing.Point(576, 9)
        Me.cn10.Name = "cn10"
        Me.cn10.OutlineColor = System.Drawing.Color.Empty
        Me.cn10.ShadowColor = System.Drawing.Color.Empty
        Me.cn10.Size = New System.Drawing.Size(86, 26)
        Me.cn10.TabIndex = 6
        Me.cn10.Text = "0.6 Mbps"
        Me.cn10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cn10.TextGradientColor = System.Drawing.Color.Empty
        Me.cn10.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cn10.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cn10.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cn10.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardPerf
        '
        Me.cardPerf.BackColor = System.Drawing.Color.Transparent
        Me.cardPerf.BorderColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.cardPerf.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardPerf.BorderRadius = 16
        Me.cardPerf.Controls.Add(Me.lblPerfT)
        Me.cardPerf.Controls.Add(Me.lblCpuM)
        Me.cardPerf.Controls.Add(Me.gaCpu)
        Me.cardPerf.Controls.Add(Me.lblSpd)
        Me.cardPerf.Controls.Add(Me.lblSpd2)
        Me.cardPerf.Controls.Add(Me.lblProcN)
        Me.cardPerf.Controls.Add(Me.lblProcN2)
        Me.cardPerf.Controls.Add(Me.gb0)
        Me.cardPerf.Controls.Add(Me.gb1)
        Me.cardPerf.Controls.Add(Me.gb2)
        Me.cardPerf.Controls.Add(Me.gb3)
        Me.cardPerf.Controls.Add(Me.gb4)
        Me.cardPerf.Controls.Add(Me.gb5)
        Me.cardPerf.Controls.Add(Me.gb6)
        Me.cardPerf.Controls.Add(Me.gb7)
        Me.cardPerf.Controls.Add(Me.gb8)
        Me.cardPerf.Controls.Add(Me.gb9)
        Me.cardPerf.Controls.Add(Me.gb10)
        Me.cardPerf.Controls.Add(Me.gb11)
        Me.cardPerf.Controls.Add(Me.gb12)
        Me.cardPerf.Controls.Add(Me.gb13)
        Me.cardPerf.Controls.Add(Me.gb14)
        Me.cardPerf.Controls.Add(Me.gb15)
        Me.cardPerf.Controls.Add(Me.gb16)
        Me.cardPerf.Controls.Add(Me.gb17)
        Me.cardPerf.Controls.Add(Me.gb18)
        Me.cardPerf.Controls.Add(Me.gb19)
        Me.cardPerf.Controls.Add(Me.gb20)
        Me.cardPerf.Controls.Add(Me.gb21)
        Me.cardPerf.Controls.Add(Me.gb22)
        Me.cardPerf.Controls.Add(Me.gb23)
        Me.cardPerf.Controls.Add(Me.gb24)
        Me.cardPerf.Controls.Add(Me.gb25)
        Me.cardPerf.Controls.Add(Me.gb26)
        Me.cardPerf.Controls.Add(Me.gb27)
        Me.cardPerf.Controls.Add(Me.gb28)
        Me.cardPerf.Controls.Add(Me.gb29)
        Me.cardPerf.Controls.Add(Me.lblGr)
        Me.cardPerf.Controls.Add(Me.lblRs0)
        Me.cardPerf.Controls.Add(Me.pbRs0)
        Me.cardPerf.Controls.Add(Me.lblRs1)
        Me.cardPerf.Controls.Add(Me.pbRs1)
        Me.cardPerf.Controls.Add(Me.lblRs2)
        Me.cardPerf.Controls.Add(Me.pbRs2)
        Me.cardPerf.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.cardPerf.FillGradientColor = System.Drawing.Color.Empty
        Me.cardPerf.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardPerf.HoverFillColor = System.Drawing.Color.Empty
        Me.cardPerf.Location = New System.Drawing.Point(891, 10)
        Me.cardPerf.Name = "cardPerf"
        Me.cardPerf.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardPerf.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardPerf.Size = New System.Drawing.Size(261, 340)
        Me.cardPerf.TabIndex = 2
        '
        'lblPerfT
        '
        Me.lblPerfT.AnimationColor = System.Drawing.Color.Empty
        Me.lblPerfT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPerfT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPerfT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPerfT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPerfT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblPerfT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblPerfT.GlowColor = System.Drawing.Color.Empty
        Me.lblPerfT.HighlightColor = System.Drawing.Color.Empty
        Me.lblPerfT.LineColor = System.Drawing.Color.Empty
        Me.lblPerfT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPerfT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPerfT.Location = New System.Drawing.Point(17, 10)
        Me.lblPerfT.Name = "lblPerfT"
        Me.lblPerfT.OutlineColor = System.Drawing.Color.Empty
        Me.lblPerfT.ShadowColor = System.Drawing.Color.Empty
        Me.lblPerfT.Size = New System.Drawing.Size(171, 23)
        Me.lblPerfT.TabIndex = 0
        Me.lblPerfT.Text = "Performance"
        Me.lblPerfT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPerfT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPerfT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPerfT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPerfT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblCpuM
        '
        Me.lblCpuM.AnimationColor = System.Drawing.Color.Empty
        Me.lblCpuM.BackGradientColor = System.Drawing.Color.Empty
        Me.lblCpuM.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblCpuM.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblCpuM.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblCpuM.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblCpuM.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.lblCpuM.GlowColor = System.Drawing.Color.Empty
        Me.lblCpuM.HighlightColor = System.Drawing.Color.Empty
        Me.lblCpuM.LineColor = System.Drawing.Color.Empty
        Me.lblCpuM.LineGradientColor = System.Drawing.Color.Empty
        Me.lblCpuM.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblCpuM.Location = New System.Drawing.Point(17, 35)
        Me.lblCpuM.Name = "lblCpuM"
        Me.lblCpuM.OutlineColor = System.Drawing.Color.Empty
        Me.lblCpuM.ShadowColor = System.Drawing.Color.Empty
        Me.lblCpuM.Size = New System.Drawing.Size(226, 16)
        Me.lblCpuM.TabIndex = 1
        Me.lblCpuM.Text = "CPU  -  Intel Core i7-12700H"
        Me.lblCpuM.TextGradientColor = System.Drawing.Color.Empty
        Me.lblCpuM.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblCpuM.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblCpuM.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblCpuM.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'gaCpu
        '
        Me.gaCpu.BackColor = System.Drawing.Color.Transparent
        Me.gaCpu.Caption = "CPU"
        Me.gaCpu.CaptionFont = Nothing
        Me.gaCpu.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gaCpu.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.gaCpu.Location = New System.Drawing.Point(14, 54)
        Me.gaCpu.Name = "gaCpu"
        Me.gaCpu.SecondaryColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gaCpu.Size = New System.Drawing.Size(110, 111)
        Me.gaCpu.Suffix = " %"
        Me.gaCpu.TabIndex = 2
        Me.gaCpu.TabStop = False
        Me.gaCpu.Thickness = 11
        Me.gaCpu.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gaCpu.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gaCpu.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gaCpu.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gaCpu.TrackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.gaCpu.Value = 23.0!
        Me.gaCpu.ValueColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gaCpu.ValueFont = Nothing
        '
        'lblSpd
        '
        Me.lblSpd.AnimationColor = System.Drawing.Color.Empty
        Me.lblSpd.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSpd.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSpd.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSpd.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSpd.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblSpd.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblSpd.GlowColor = System.Drawing.Color.Empty
        Me.lblSpd.HighlightColor = System.Drawing.Color.Empty
        Me.lblSpd.LineColor = System.Drawing.Color.Empty
        Me.lblSpd.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSpd.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSpd.Location = New System.Drawing.Point(134, 62)
        Me.lblSpd.Name = "lblSpd"
        Me.lblSpd.OutlineColor = System.Drawing.Color.Empty
        Me.lblSpd.ShadowColor = System.Drawing.Color.Empty
        Me.lblSpd.Size = New System.Drawing.Size(111, 19)
        Me.lblSpd.TabIndex = 3
        Me.lblSpd.Text = "3.42 GHz"
        Me.lblSpd.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSpd.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSpd.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSpd.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSpd.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblSpd2
        '
        Me.lblSpd2.AnimationColor = System.Drawing.Color.Empty
        Me.lblSpd2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSpd2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSpd2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSpd2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSpd2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblSpd2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.lblSpd2.GlowColor = System.Drawing.Color.Empty
        Me.lblSpd2.HighlightColor = System.Drawing.Color.Empty
        Me.lblSpd2.LineColor = System.Drawing.Color.Empty
        Me.lblSpd2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSpd2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSpd2.Location = New System.Drawing.Point(134, 83)
        Me.lblSpd2.Name = "lblSpd2"
        Me.lblSpd2.OutlineColor = System.Drawing.Color.Empty
        Me.lblSpd2.ShadowColor = System.Drawing.Color.Empty
        Me.lblSpd2.Size = New System.Drawing.Size(111, 16)
        Me.lblSpd2.TabIndex = 4
        Me.lblSpd2.Text = "Speed"
        Me.lblSpd2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSpd2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSpd2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSpd2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSpd2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblProcN
        '
        Me.lblProcN.AnimationColor = System.Drawing.Color.Empty
        Me.lblProcN.BackGradientColor = System.Drawing.Color.Empty
        Me.lblProcN.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblProcN.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblProcN.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblProcN.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblProcN.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblProcN.GlowColor = System.Drawing.Color.Empty
        Me.lblProcN.HighlightColor = System.Drawing.Color.Empty
        Me.lblProcN.LineColor = System.Drawing.Color.Empty
        Me.lblProcN.LineGradientColor = System.Drawing.Color.Empty
        Me.lblProcN.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblProcN.Location = New System.Drawing.Point(134, 106)
        Me.lblProcN.Name = "lblProcN"
        Me.lblProcN.OutlineColor = System.Drawing.Color.Empty
        Me.lblProcN.ShadowColor = System.Drawing.Color.Empty
        Me.lblProcN.Size = New System.Drawing.Size(111, 19)
        Me.lblProcN.TabIndex = 5
        Me.lblProcN.Text = "214  /  3,120"
        Me.lblProcN.TextGradientColor = System.Drawing.Color.Empty
        Me.lblProcN.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblProcN.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblProcN.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblProcN.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblProcN2
        '
        Me.lblProcN2.AnimationColor = System.Drawing.Color.Empty
        Me.lblProcN2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblProcN2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblProcN2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblProcN2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblProcN2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblProcN2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.lblProcN2.GlowColor = System.Drawing.Color.Empty
        Me.lblProcN2.HighlightColor = System.Drawing.Color.Empty
        Me.lblProcN2.LineColor = System.Drawing.Color.Empty
        Me.lblProcN2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblProcN2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblProcN2.Location = New System.Drawing.Point(134, 125)
        Me.lblProcN2.Name = "lblProcN2"
        Me.lblProcN2.OutlineColor = System.Drawing.Color.Empty
        Me.lblProcN2.ShadowColor = System.Drawing.Color.Empty
        Me.lblProcN2.Size = New System.Drawing.Size(111, 16)
        Me.lblProcN2.TabIndex = 6
        Me.lblProcN2.Text = "Processes / Threads"
        Me.lblProcN2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblProcN2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblProcN2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblProcN2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblProcN2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'gb0
        '
        Me.gb0.BackColor = System.Drawing.Color.Transparent
        Me.gb0.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb0.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb0.BorderRadius = 3
        Me.gb0.BufferColor = System.Drawing.Color.Empty
        Me.gb0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb0.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb0.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb0.Location = New System.Drawing.Point(17, 180)
        Me.gb0.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb0.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb0.Name = "gb0"
        Me.gb0.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb0.Size = New System.Drawing.Size(6, 52)
        Me.gb0.TabIndex = 7
        Me.gb0.TextColorOnBar = System.Drawing.Color.White
        Me.gb0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb0.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb0.Value = 39.0!
        '
        'gb1
        '
        Me.gb1.BackColor = System.Drawing.Color.Transparent
        Me.gb1.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb1.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb1.BorderRadius = 3
        Me.gb1.BufferColor = System.Drawing.Color.Empty
        Me.gb1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb1.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb1.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb1.Location = New System.Drawing.Point(25, 180)
        Me.gb1.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb1.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb1.Name = "gb1"
        Me.gb1.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb1.Size = New System.Drawing.Size(6, 52)
        Me.gb1.TabIndex = 8
        Me.gb1.TextColorOnBar = System.Drawing.Color.White
        Me.gb1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb1.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb1.Value = 48.0!
        '
        'gb2
        '
        Me.gb2.BackColor = System.Drawing.Color.Transparent
        Me.gb2.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb2.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb2.BorderRadius = 3
        Me.gb2.BufferColor = System.Drawing.Color.Empty
        Me.gb2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb2.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb2.Location = New System.Drawing.Point(33, 180)
        Me.gb2.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb2.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb2.Name = "gb2"
        Me.gb2.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb2.Size = New System.Drawing.Size(6, 52)
        Me.gb2.TabIndex = 9
        Me.gb2.TextColorOnBar = System.Drawing.Color.White
        Me.gb2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb2.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb2.Value = 49.0!
        '
        'gb3
        '
        Me.gb3.BackColor = System.Drawing.Color.Transparent
        Me.gb3.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb3.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb3.BorderRadius = 3
        Me.gb3.BufferColor = System.Drawing.Color.Empty
        Me.gb3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb3.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb3.Location = New System.Drawing.Point(40, 180)
        Me.gb3.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb3.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb3.Name = "gb3"
        Me.gb3.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb3.Size = New System.Drawing.Size(6, 52)
        Me.gb3.TabIndex = 10
        Me.gb3.TextColorOnBar = System.Drawing.Color.White
        Me.gb3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb3.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb3.Value = 44.0!
        '
        'gb4
        '
        Me.gb4.BackColor = System.Drawing.Color.Transparent
        Me.gb4.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb4.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb4.BorderRadius = 3
        Me.gb4.BufferColor = System.Drawing.Color.Empty
        Me.gb4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb4.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb4.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb4.Location = New System.Drawing.Point(48, 180)
        Me.gb4.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb4.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb4.Name = "gb4"
        Me.gb4.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb4.Size = New System.Drawing.Size(6, 52)
        Me.gb4.TabIndex = 11
        Me.gb4.TextColorOnBar = System.Drawing.Color.White
        Me.gb4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb4.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb4.Value = 38.0!
        '
        'gb5
        '
        Me.gb5.BackColor = System.Drawing.Color.Transparent
        Me.gb5.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb5.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb5.BorderRadius = 3
        Me.gb5.BufferColor = System.Drawing.Color.Empty
        Me.gb5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb5.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb5.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb5.Location = New System.Drawing.Point(56, 180)
        Me.gb5.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb5.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb5.Name = "gb5"
        Me.gb5.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb5.Size = New System.Drawing.Size(6, 52)
        Me.gb5.TabIndex = 12
        Me.gb5.TextColorOnBar = System.Drawing.Color.White
        Me.gb5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb5.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb5.Value = 36.0!
        '
        'gb6
        '
        Me.gb6.BackColor = System.Drawing.Color.Transparent
        Me.gb6.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb6.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb6.BorderRadius = 3
        Me.gb6.BufferColor = System.Drawing.Color.Empty
        Me.gb6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb6.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb6.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb6.Location = New System.Drawing.Point(63, 180)
        Me.gb6.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb6.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb6.Name = "gb6"
        Me.gb6.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb6.Size = New System.Drawing.Size(6, 52)
        Me.gb6.TabIndex = 13
        Me.gb6.TextColorOnBar = System.Drawing.Color.White
        Me.gb6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb6.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb6.Value = 39.0!
        '
        'gb7
        '
        Me.gb7.BackColor = System.Drawing.Color.Transparent
        Me.gb7.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb7.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb7.BorderRadius = 3
        Me.gb7.BufferColor = System.Drawing.Color.Empty
        Me.gb7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb7.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb7.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb7.Location = New System.Drawing.Point(71, 180)
        Me.gb7.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb7.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb7.Name = "gb7"
        Me.gb7.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb7.Size = New System.Drawing.Size(6, 52)
        Me.gb7.TabIndex = 14
        Me.gb7.TextColorOnBar = System.Drawing.Color.White
        Me.gb7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb7.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb7.Value = 45.0!
        '
        'gb8
        '
        Me.gb8.BackColor = System.Drawing.Color.Transparent
        Me.gb8.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb8.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb8.BorderRadius = 3
        Me.gb8.BufferColor = System.Drawing.Color.Empty
        Me.gb8.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb8.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb8.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb8.Location = New System.Drawing.Point(79, 180)
        Me.gb8.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb8.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb8.Name = "gb8"
        Me.gb8.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb8.Size = New System.Drawing.Size(6, 52)
        Me.gb8.TabIndex = 15
        Me.gb8.TextColorOnBar = System.Drawing.Color.White
        Me.gb8.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb8.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb8.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb8.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb8.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb8.Value = 48.0!
        '
        'gb9
        '
        Me.gb9.BackColor = System.Drawing.Color.Transparent
        Me.gb9.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb9.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb9.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb9.BorderRadius = 3
        Me.gb9.BufferColor = System.Drawing.Color.Empty
        Me.gb9.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb9.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb9.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb9.Location = New System.Drawing.Point(87, 180)
        Me.gb9.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb9.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb9.Name = "gb9"
        Me.gb9.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb9.Size = New System.Drawing.Size(6, 52)
        Me.gb9.TabIndex = 16
        Me.gb9.TextColorOnBar = System.Drawing.Color.White
        Me.gb9.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb9.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb9.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb9.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb9.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb9.Value = 45.0!
        '
        'gb10
        '
        Me.gb10.BackColor = System.Drawing.Color.Transparent
        Me.gb10.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb10.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb10.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb10.BorderRadius = 3
        Me.gb10.BufferColor = System.Drawing.Color.Empty
        Me.gb10.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb10.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb10.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb10.Location = New System.Drawing.Point(94, 180)
        Me.gb10.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb10.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb10.Name = "gb10"
        Me.gb10.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb10.Size = New System.Drawing.Size(6, 52)
        Me.gb10.TabIndex = 17
        Me.gb10.TextColorOnBar = System.Drawing.Color.White
        Me.gb10.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb10.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb10.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb10.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb10.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb10.Value = 33.0!
        '
        'gb11
        '
        Me.gb11.BackColor = System.Drawing.Color.Transparent
        Me.gb11.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb11.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb11.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb11.BorderRadius = 3
        Me.gb11.BufferColor = System.Drawing.Color.Empty
        Me.gb11.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb11.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb11.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb11.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb11.Location = New System.Drawing.Point(102, 180)
        Me.gb11.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb11.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb11.Name = "gb11"
        Me.gb11.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb11.Size = New System.Drawing.Size(6, 52)
        Me.gb11.TabIndex = 18
        Me.gb11.TextColorOnBar = System.Drawing.Color.White
        Me.gb11.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb11.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb11.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb11.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb11.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb11.Value = 16.0!
        '
        'gb12
        '
        Me.gb12.BackColor = System.Drawing.Color.Transparent
        Me.gb12.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb12.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb12.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb12.BorderRadius = 3
        Me.gb12.BufferColor = System.Drawing.Color.Empty
        Me.gb12.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb12.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb12.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb12.Location = New System.Drawing.Point(110, 180)
        Me.gb12.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb12.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb12.Name = "gb12"
        Me.gb12.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb12.Size = New System.Drawing.Size(6, 52)
        Me.gb12.TabIndex = 19
        Me.gb12.TextColorOnBar = System.Drawing.Color.White
        Me.gb12.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb12.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb12.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb12.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb12.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb12.Value = 6.0!
        '
        'gb13
        '
        Me.gb13.BackColor = System.Drawing.Color.Transparent
        Me.gb13.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb13.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb13.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb13.BorderRadius = 3
        Me.gb13.BufferColor = System.Drawing.Color.Empty
        Me.gb13.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb13.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb13.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb13.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb13.Location = New System.Drawing.Point(117, 180)
        Me.gb13.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb13.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb13.Name = "gb13"
        Me.gb13.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb13.Size = New System.Drawing.Size(6, 52)
        Me.gb13.TabIndex = 20
        Me.gb13.TextColorOnBar = System.Drawing.Color.White
        Me.gb13.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb13.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb13.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb13.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb13.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb13.Value = 6.0!
        '
        'gb14
        '
        Me.gb14.BackColor = System.Drawing.Color.Transparent
        Me.gb14.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb14.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb14.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb14.BorderRadius = 3
        Me.gb14.BufferColor = System.Drawing.Color.Empty
        Me.gb14.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb14.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb14.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb14.Location = New System.Drawing.Point(125, 180)
        Me.gb14.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb14.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb14.Name = "gb14"
        Me.gb14.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb14.Size = New System.Drawing.Size(6, 52)
        Me.gb14.TabIndex = 21
        Me.gb14.TextColorOnBar = System.Drawing.Color.White
        Me.gb14.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb14.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb14.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb14.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb14.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb14.Value = 6.0!
        '
        'gb15
        '
        Me.gb15.BackColor = System.Drawing.Color.Transparent
        Me.gb15.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb15.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb15.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb15.BorderRadius = 3
        Me.gb15.BufferColor = System.Drawing.Color.Empty
        Me.gb15.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb15.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb15.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb15.Location = New System.Drawing.Point(133, 180)
        Me.gb15.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb15.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb15.Name = "gb15"
        Me.gb15.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb15.Size = New System.Drawing.Size(6, 52)
        Me.gb15.TabIndex = 22
        Me.gb15.TextColorOnBar = System.Drawing.Color.White
        Me.gb15.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb15.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb15.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb15.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb15.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb15.Value = 6.0!
        '
        'gb16
        '
        Me.gb16.BackColor = System.Drawing.Color.Transparent
        Me.gb16.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb16.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb16.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb16.BorderRadius = 3
        Me.gb16.BufferColor = System.Drawing.Color.Empty
        Me.gb16.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb16.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb16.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb16.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb16.Location = New System.Drawing.Point(141, 180)
        Me.gb16.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb16.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb16.Name = "gb16"
        Me.gb16.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb16.Size = New System.Drawing.Size(6, 52)
        Me.gb16.TabIndex = 23
        Me.gb16.TextColorOnBar = System.Drawing.Color.White
        Me.gb16.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb16.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb16.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb16.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb16.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb16.Value = 19.0!
        '
        'gb17
        '
        Me.gb17.BackColor = System.Drawing.Color.Transparent
        Me.gb17.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb17.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb17.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb17.BorderRadius = 3
        Me.gb17.BufferColor = System.Drawing.Color.Empty
        Me.gb17.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb17.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb17.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb17.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb17.Location = New System.Drawing.Point(148, 180)
        Me.gb17.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb17.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb17.Name = "gb17"
        Me.gb17.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb17.Size = New System.Drawing.Size(6, 52)
        Me.gb17.TabIndex = 24
        Me.gb17.TextColorOnBar = System.Drawing.Color.White
        Me.gb17.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb17.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb17.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb17.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb17.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb17.Value = 29.0!
        '
        'gb18
        '
        Me.gb18.BackColor = System.Drawing.Color.Transparent
        Me.gb18.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb18.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb18.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb18.BorderRadius = 3
        Me.gb18.BufferColor = System.Drawing.Color.Empty
        Me.gb18.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb18.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb18.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb18.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb18.Location = New System.Drawing.Point(156, 180)
        Me.gb18.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb18.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb18.Name = "gb18"
        Me.gb18.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb18.Size = New System.Drawing.Size(6, 52)
        Me.gb18.TabIndex = 25
        Me.gb18.TextColorOnBar = System.Drawing.Color.White
        Me.gb18.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb18.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb18.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb18.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb18.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb18.Value = 32.0!
        '
        'gb19
        '
        Me.gb19.BackColor = System.Drawing.Color.Transparent
        Me.gb19.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb19.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb19.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb19.BorderRadius = 3
        Me.gb19.BufferColor = System.Drawing.Color.Empty
        Me.gb19.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb19.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb19.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb19.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb19.Location = New System.Drawing.Point(164, 180)
        Me.gb19.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb19.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb19.Name = "gb19"
        Me.gb19.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb19.Size = New System.Drawing.Size(6, 52)
        Me.gb19.TabIndex = 26
        Me.gb19.TextColorOnBar = System.Drawing.Color.White
        Me.gb19.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb19.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb19.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb19.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb19.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb19.Value = 30.0!
        '
        'gb20
        '
        Me.gb20.BackColor = System.Drawing.Color.Transparent
        Me.gb20.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb20.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb20.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb20.BorderRadius = 3
        Me.gb20.BufferColor = System.Drawing.Color.Empty
        Me.gb20.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb20.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb20.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb20.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb20.Location = New System.Drawing.Point(171, 180)
        Me.gb20.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb20.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb20.Name = "gb20"
        Me.gb20.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb20.Size = New System.Drawing.Size(6, 52)
        Me.gb20.TabIndex = 27
        Me.gb20.TextColorOnBar = System.Drawing.Color.White
        Me.gb20.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb20.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb20.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb20.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb20.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb20.Value = 27.0!
        '
        'gb21
        '
        Me.gb21.BackColor = System.Drawing.Color.Transparent
        Me.gb21.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb21.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb21.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb21.BorderRadius = 3
        Me.gb21.BufferColor = System.Drawing.Color.Empty
        Me.gb21.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb21.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb21.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb21.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb21.Location = New System.Drawing.Point(179, 180)
        Me.gb21.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb21.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb21.Name = "gb21"
        Me.gb21.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb21.Size = New System.Drawing.Size(6, 52)
        Me.gb21.TabIndex = 28
        Me.gb21.TextColorOnBar = System.Drawing.Color.White
        Me.gb21.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb21.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb21.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb21.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb21.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb21.Value = 28.0!
        '
        'gb22
        '
        Me.gb22.BackColor = System.Drawing.Color.Transparent
        Me.gb22.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb22.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb22.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb22.BorderRadius = 3
        Me.gb22.BufferColor = System.Drawing.Color.Empty
        Me.gb22.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb22.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb22.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb22.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb22.Location = New System.Drawing.Point(187, 180)
        Me.gb22.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb22.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb22.Name = "gb22"
        Me.gb22.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb22.Size = New System.Drawing.Size(6, 52)
        Me.gb22.TabIndex = 29
        Me.gb22.TextColorOnBar = System.Drawing.Color.White
        Me.gb22.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb22.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb22.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb22.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb22.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb22.Value = 35.0!
        '
        'gb23
        '
        Me.gb23.BackColor = System.Drawing.Color.Transparent
        Me.gb23.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb23.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb23.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb23.BorderRadius = 3
        Me.gb23.BufferColor = System.Drawing.Color.Empty
        Me.gb23.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb23.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb23.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb23.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb23.Location = New System.Drawing.Point(195, 180)
        Me.gb23.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb23.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb23.Name = "gb23"
        Me.gb23.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb23.Size = New System.Drawing.Size(6, 52)
        Me.gb23.TabIndex = 30
        Me.gb23.TextColorOnBar = System.Drawing.Color.White
        Me.gb23.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb23.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb23.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb23.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb23.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb23.Value = 47.0!
        '
        'gb24
        '
        Me.gb24.BackColor = System.Drawing.Color.Transparent
        Me.gb24.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb24.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb24.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb24.BorderRadius = 3
        Me.gb24.BufferColor = System.Drawing.Color.Empty
        Me.gb24.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb24.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb24.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb24.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb24.Location = New System.Drawing.Point(202, 180)
        Me.gb24.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb24.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb24.Name = "gb24"
        Me.gb24.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb24.Size = New System.Drawing.Size(6, 52)
        Me.gb24.TabIndex = 31
        Me.gb24.TextColorOnBar = System.Drawing.Color.White
        Me.gb24.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb24.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb24.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb24.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb24.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb24.Value = 57.0!
        '
        'gb25
        '
        Me.gb25.BackColor = System.Drawing.Color.Transparent
        Me.gb25.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb25.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb25.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb25.BorderRadius = 3
        Me.gb25.BufferColor = System.Drawing.Color.Empty
        Me.gb25.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb25.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb25.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb25.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb25.Location = New System.Drawing.Point(210, 180)
        Me.gb25.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb25.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb25.Name = "gb25"
        Me.gb25.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb25.Size = New System.Drawing.Size(6, 52)
        Me.gb25.TabIndex = 32
        Me.gb25.TextColorOnBar = System.Drawing.Color.White
        Me.gb25.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb25.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb25.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb25.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb25.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb25.Value = 61.0!
        '
        'gb26
        '
        Me.gb26.BackColor = System.Drawing.Color.Transparent
        Me.gb26.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb26.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb26.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb26.BorderRadius = 3
        Me.gb26.BufferColor = System.Drawing.Color.Empty
        Me.gb26.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb26.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb26.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb26.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb26.Location = New System.Drawing.Point(218, 180)
        Me.gb26.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb26.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb26.Name = "gb26"
        Me.gb26.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb26.Size = New System.Drawing.Size(6, 52)
        Me.gb26.TabIndex = 33
        Me.gb26.TextColorOnBar = System.Drawing.Color.White
        Me.gb26.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb26.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb26.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb26.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb26.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb26.Value = 54.0!
        '
        'gb27
        '
        Me.gb27.BackColor = System.Drawing.Color.Transparent
        Me.gb27.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb27.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb27.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb27.BorderRadius = 3
        Me.gb27.BufferColor = System.Drawing.Color.Empty
        Me.gb27.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb27.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb27.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb27.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb27.Location = New System.Drawing.Point(225, 180)
        Me.gb27.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb27.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb27.Name = "gb27"
        Me.gb27.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb27.Size = New System.Drawing.Size(6, 52)
        Me.gb27.TabIndex = 34
        Me.gb27.TextColorOnBar = System.Drawing.Color.White
        Me.gb27.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb27.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb27.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb27.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb27.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb27.Value = 40.0!
        '
        'gb28
        '
        Me.gb28.BackColor = System.Drawing.Color.Transparent
        Me.gb28.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb28.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb28.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb28.BorderRadius = 3
        Me.gb28.BufferColor = System.Drawing.Color.Empty
        Me.gb28.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb28.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb28.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb28.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb28.Location = New System.Drawing.Point(233, 180)
        Me.gb28.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb28.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb28.Name = "gb28"
        Me.gb28.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb28.Size = New System.Drawing.Size(6, 52)
        Me.gb28.TabIndex = 35
        Me.gb28.TextColorOnBar = System.Drawing.Color.White
        Me.gb28.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb28.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb28.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb28.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb28.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb28.Value = 22.0!
        '
        'gb29
        '
        Me.gb29.BackColor = System.Drawing.Color.Transparent
        Me.gb29.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.gb29.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.gb29.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.gb29.BorderRadius = 3
        Me.gb29.BufferColor = System.Drawing.Color.Empty
        Me.gb29.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gb29.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gb29.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gb29.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.gb29.Location = New System.Drawing.Point(241, 180)
        Me.gb29.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gb29.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.gb29.Name = "gb29"
        Me.gb29.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.gb29.Size = New System.Drawing.Size(6, 52)
        Me.gb29.TabIndex = 36
        Me.gb29.TextColorOnBar = System.Drawing.Color.White
        Me.gb29.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gb29.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gb29.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gb29.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gb29.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.gb29.Value = 9.0!
        '
        'lblGr
        '
        Me.lblGr.AnimationColor = System.Drawing.Color.Empty
        Me.lblGr.BackGradientColor = System.Drawing.Color.Empty
        Me.lblGr.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblGr.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblGr.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblGr.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblGr.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.lblGr.GlowColor = System.Drawing.Color.Empty
        Me.lblGr.HighlightColor = System.Drawing.Color.Empty
        Me.lblGr.LineColor = System.Drawing.Color.Empty
        Me.lblGr.LineGradientColor = System.Drawing.Color.Empty
        Me.lblGr.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblGr.Location = New System.Drawing.Point(17, 236)
        Me.lblGr.Name = "lblGr"
        Me.lblGr.OutlineColor = System.Drawing.Color.Empty
        Me.lblGr.ShadowColor = System.Drawing.Color.Empty
        Me.lblGr.Size = New System.Drawing.Size(226, 16)
        Me.lblGr.TabIndex = 37
        Me.lblGr.Text = "Utilization over 60 seconds"
        Me.lblGr.TextGradientColor = System.Drawing.Color.Empty
        Me.lblGr.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblGr.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblGr.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblGr.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblRs0
        '
        Me.lblRs0.AnimationColor = System.Drawing.Color.Empty
        Me.lblRs0.BackGradientColor = System.Drawing.Color.Empty
        Me.lblRs0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblRs0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblRs0.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblRs0.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblRs0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblRs0.GlowColor = System.Drawing.Color.Empty
        Me.lblRs0.HighlightColor = System.Drawing.Color.Empty
        Me.lblRs0.LineColor = System.Drawing.Color.Empty
        Me.lblRs0.LineGradientColor = System.Drawing.Color.Empty
        Me.lblRs0.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblRs0.Location = New System.Drawing.Point(17, 260)
        Me.lblRs0.Name = "lblRs0"
        Me.lblRs0.OutlineColor = System.Drawing.Color.Empty
        Me.lblRs0.ShadowColor = System.Drawing.Color.Empty
        Me.lblRs0.Size = New System.Drawing.Size(86, 17)
        Me.lblRs0.TabIndex = 38
        Me.lblRs0.Text = "Memory  61%"
        Me.lblRs0.TextGradientColor = System.Drawing.Color.Empty
        Me.lblRs0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblRs0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblRs0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblRs0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pbRs0
        '
        Me.pbRs0.BackColor = System.Drawing.Color.Transparent
        Me.pbRs0.BarColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.pbRs0.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.pbRs0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pbRs0.BorderRadius = 5
        Me.pbRs0.BufferColor = System.Drawing.Color.Empty
        Me.pbRs0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pbRs0.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pbRs0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pbRs0.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pbRs0.Location = New System.Drawing.Point(108, 264)
        Me.pbRs0.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbRs0.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pbRs0.Name = "pbRs0"
        Me.pbRs0.Size = New System.Drawing.Size(135, 9)
        Me.pbRs0.TabIndex = 39
        Me.pbRs0.TextColorOnBar = System.Drawing.Color.White
        Me.pbRs0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pbRs0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pbRs0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pbRs0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbRs0.TrackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.pbRs0.Value = 61.0!
        '
        'lblRs1
        '
        Me.lblRs1.AnimationColor = System.Drawing.Color.Empty
        Me.lblRs1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblRs1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblRs1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblRs1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblRs1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblRs1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblRs1.GlowColor = System.Drawing.Color.Empty
        Me.lblRs1.HighlightColor = System.Drawing.Color.Empty
        Me.lblRs1.LineColor = System.Drawing.Color.Empty
        Me.lblRs1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblRs1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblRs1.Location = New System.Drawing.Point(17, 286)
        Me.lblRs1.Name = "lblRs1"
        Me.lblRs1.OutlineColor = System.Drawing.Color.Empty
        Me.lblRs1.ShadowColor = System.Drawing.Color.Empty
        Me.lblRs1.Size = New System.Drawing.Size(86, 17)
        Me.lblRs1.TabIndex = 40
        Me.lblRs1.Text = "Disk  2%"
        Me.lblRs1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblRs1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblRs1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblRs1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblRs1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pbRs1
        '
        Me.pbRs1.BackColor = System.Drawing.Color.Transparent
        Me.pbRs1.BarColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.pbRs1.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.pbRs1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pbRs1.BorderRadius = 5
        Me.pbRs1.BufferColor = System.Drawing.Color.Empty
        Me.pbRs1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pbRs1.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pbRs1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pbRs1.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pbRs1.Location = New System.Drawing.Point(108, 290)
        Me.pbRs1.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbRs1.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pbRs1.Name = "pbRs1"
        Me.pbRs1.Size = New System.Drawing.Size(135, 9)
        Me.pbRs1.TabIndex = 41
        Me.pbRs1.TextColorOnBar = System.Drawing.Color.White
        Me.pbRs1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pbRs1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pbRs1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pbRs1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbRs1.TrackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.pbRs1.Value = 2.0!
        '
        'lblRs2
        '
        Me.lblRs2.AnimationColor = System.Drawing.Color.Empty
        Me.lblRs2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblRs2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblRs2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblRs2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblRs2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblRs2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblRs2.GlowColor = System.Drawing.Color.Empty
        Me.lblRs2.HighlightColor = System.Drawing.Color.Empty
        Me.lblRs2.LineColor = System.Drawing.Color.Empty
        Me.lblRs2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblRs2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblRs2.Location = New System.Drawing.Point(17, 312)
        Me.lblRs2.Name = "lblRs2"
        Me.lblRs2.OutlineColor = System.Drawing.Color.Empty
        Me.lblRs2.ShadowColor = System.Drawing.Color.Empty
        Me.lblRs2.Size = New System.Drawing.Size(86, 17)
        Me.lblRs2.TabIndex = 42
        Me.lblRs2.Text = "Network  0%"
        Me.lblRs2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblRs2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblRs2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblRs2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblRs2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pbRs2
        '
        Me.pbRs2.BackColor = System.Drawing.Color.Transparent
        Me.pbRs2.BarColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(21, Byte), Integer))
        Me.pbRs2.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.pbRs2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pbRs2.BorderRadius = 5
        Me.pbRs2.BufferColor = System.Drawing.Color.Empty
        Me.pbRs2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pbRs2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pbRs2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pbRs2.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pbRs2.Location = New System.Drawing.Point(108, 316)
        Me.pbRs2.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbRs2.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pbRs2.Name = "pbRs2"
        Me.pbRs2.Size = New System.Drawing.Size(135, 9)
        Me.pbRs2.TabIndex = 43
        Me.pbRs2.TextColorOnBar = System.Drawing.Color.White
        Me.pbRs2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pbRs2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pbRs2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pbRs2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbRs2.TrackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer))
        '
        'cardSel
        '
        Me.cardSel.BackColor = System.Drawing.Color.Transparent
        Me.cardSel.BorderColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.cardSel.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardSel.BorderRadius = 16
        Me.cardSel.Controls.Add(Me.lblSelT)
        Me.cardSel.Controls.Add(Me.plSelHi)
        Me.cardSel.Controls.Add(Me.lblK0)
        Me.cardSel.Controls.Add(Me.lblV0)
        Me.cardSel.Controls.Add(Me.lblK1)
        Me.cardSel.Controls.Add(Me.lblV1)
        Me.cardSel.Controls.Add(Me.lblK2)
        Me.cardSel.Controls.Add(Me.lblV2)
        Me.cardSel.Controls.Add(Me.lblK3)
        Me.cardSel.Controls.Add(Me.lblV3)
        Me.cardSel.Controls.Add(Me.lblK4)
        Me.cardSel.Controls.Add(Me.lblV4)
        Me.cardSel.Controls.Add(Me.sepSel)
        Me.cardSel.Controls.Add(Me.chkTop)
        Me.cardSel.Controls.Add(Me.lblEff)
        Me.cardSel.Controls.Add(Me.swEff)
        Me.cardSel.Controls.Add(Me.btnEnd2)
        Me.cardSel.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.cardSel.FillGradientColor = System.Drawing.Color.Empty
        Me.cardSel.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardSel.HoverFillColor = System.Drawing.Color.Empty
        Me.cardSel.Location = New System.Drawing.Point(891, 364)
        Me.cardSel.Name = "cardSel"
        Me.cardSel.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardSel.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardSel.Size = New System.Drawing.Size(261, 288)
        Me.cardSel.TabIndex = 3
        '
        'lblSelT
        '
        Me.lblSelT.AnimationColor = System.Drawing.Color.Empty
        Me.lblSelT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSelT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSelT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSelT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSelT.Font = New System.Drawing.Font("Segoe UI", 12.5!, System.Drawing.FontStyle.Bold)
        Me.lblSelT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblSelT.GlowColor = System.Drawing.Color.Empty
        Me.lblSelT.HighlightColor = System.Drawing.Color.Empty
        Me.lblSelT.LineColor = System.Drawing.Color.Empty
        Me.lblSelT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSelT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSelT.Location = New System.Drawing.Point(17, 10)
        Me.lblSelT.Name = "lblSelT"
        Me.lblSelT.OutlineColor = System.Drawing.Color.Empty
        Me.lblSelT.ShadowColor = System.Drawing.Color.Empty
        Me.lblSelT.Size = New System.Drawing.Size(171, 23)
        Me.lblSelT.TabIndex = 0
        Me.lblSelT.Text = "Node.js JavaScript"
        Me.lblSelT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSelT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSelT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSelT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSelT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'plSelHi
        '
        Me.plSelHi.AnimationColor = System.Drawing.Color.Empty
        Me.plSelHi.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.plSelHi.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.plSelHi.BorderRadius = 11
        Me.plSelHi.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.plSelHi.DisabledForeColor = System.Drawing.Color.Empty
        Me.plSelHi.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.plSelHi.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.plSelHi.GlowColor = System.Drawing.Color.Empty
        Me.plSelHi.HighlightColor = System.Drawing.Color.Empty
        Me.plSelHi.LineColor = System.Drawing.Color.Empty
        Me.plSelHi.LineGradientColor = System.Drawing.Color.Empty
        Me.plSelHi.LinkHoverColor = System.Drawing.Color.Empty
        Me.plSelHi.Location = New System.Drawing.Point(178, 12)
        Me.plSelHi.Name = "plSelHi"
        Me.plSelHi.OutlineColor = System.Drawing.Color.Empty
        Me.plSelHi.ShadowColor = System.Drawing.Color.Empty
        Me.plSelHi.Size = New System.Drawing.Size(65, 19)
        Me.plSelHi.TabIndex = 1
        Me.plSelHi.Text = "High CPU"
        Me.plSelHi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.plSelHi.TextGradientColor = System.Drawing.Color.Empty
        Me.plSelHi.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.plSelHi.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.plSelHi.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.plSelHi.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblK0
        '
        Me.lblK0.AnimationColor = System.Drawing.Color.Empty
        Me.lblK0.BackGradientColor = System.Drawing.Color.Empty
        Me.lblK0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblK0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblK0.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblK0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblK0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.lblK0.GlowColor = System.Drawing.Color.Empty
        Me.lblK0.HighlightColor = System.Drawing.Color.Empty
        Me.lblK0.LineColor = System.Drawing.Color.Empty
        Me.lblK0.LineGradientColor = System.Drawing.Color.Empty
        Me.lblK0.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblK0.Location = New System.Drawing.Point(17, 45)
        Me.lblK0.Name = "lblK0"
        Me.lblK0.OutlineColor = System.Drawing.Color.Empty
        Me.lblK0.ShadowColor = System.Drawing.Color.Empty
        Me.lblK0.Size = New System.Drawing.Size(69, 21)
        Me.lblK0.TabIndex = 2
        Me.lblK0.Text = "PID"
        Me.lblK0.TextGradientColor = System.Drawing.Color.Empty
        Me.lblK0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblK0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblK0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblK0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblV0
        '
        Me.lblV0.AnimationColor = System.Drawing.Color.Empty
        Me.lblV0.BackGradientColor = System.Drawing.Color.Empty
        Me.lblV0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblV0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblV0.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblV0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblV0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblV0.GlowColor = System.Drawing.Color.Empty
        Me.lblV0.HighlightColor = System.Drawing.Color.Empty
        Me.lblV0.LineColor = System.Drawing.Color.Empty
        Me.lblV0.LineGradientColor = System.Drawing.Color.Empty
        Me.lblV0.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblV0.Location = New System.Drawing.Point(86, 45)
        Me.lblV0.Name = "lblV0"
        Me.lblV0.OutlineColor = System.Drawing.Color.Empty
        Me.lblV0.ShadowColor = System.Drawing.Color.Empty
        Me.lblV0.Size = New System.Drawing.Size(158, 21)
        Me.lblV0.TabIndex = 3
        Me.lblV0.Text = "14820"
        Me.lblV0.TextGradientColor = System.Drawing.Color.Empty
        Me.lblV0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblV0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblV0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblV0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblK1
        '
        Me.lblK1.AnimationColor = System.Drawing.Color.Empty
        Me.lblK1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblK1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblK1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblK1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblK1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblK1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.lblK1.GlowColor = System.Drawing.Color.Empty
        Me.lblK1.HighlightColor = System.Drawing.Color.Empty
        Me.lblK1.LineColor = System.Drawing.Color.Empty
        Me.lblK1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblK1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblK1.Location = New System.Drawing.Point(17, 71)
        Me.lblK1.Name = "lblK1"
        Me.lblK1.OutlineColor = System.Drawing.Color.Empty
        Me.lblK1.ShadowColor = System.Drawing.Color.Empty
        Me.lblK1.Size = New System.Drawing.Size(69, 21)
        Me.lblK1.TabIndex = 4
        Me.lblK1.Text = "User"
        Me.lblK1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblK1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblK1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblK1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblK1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblV1
        '
        Me.lblV1.AnimationColor = System.Drawing.Color.Empty
        Me.lblV1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblV1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblV1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblV1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblV1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblV1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblV1.GlowColor = System.Drawing.Color.Empty
        Me.lblV1.HighlightColor = System.Drawing.Color.Empty
        Me.lblV1.LineColor = System.Drawing.Color.Empty
        Me.lblV1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblV1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblV1.Location = New System.Drawing.Point(86, 71)
        Me.lblV1.Name = "lblV1"
        Me.lblV1.OutlineColor = System.Drawing.Color.Empty
        Me.lblV1.ShadowColor = System.Drawing.Color.Empty
        Me.lblV1.Size = New System.Drawing.Size(158, 21)
        Me.lblV1.TabIndex = 5
        Me.lblV1.Text = "alex"
        Me.lblV1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblV1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblV1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblV1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblV1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblK2
        '
        Me.lblK2.AnimationColor = System.Drawing.Color.Empty
        Me.lblK2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblK2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblK2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblK2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblK2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblK2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.lblK2.GlowColor = System.Drawing.Color.Empty
        Me.lblK2.HighlightColor = System.Drawing.Color.Empty
        Me.lblK2.LineColor = System.Drawing.Color.Empty
        Me.lblK2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblK2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblK2.Location = New System.Drawing.Point(17, 97)
        Me.lblK2.Name = "lblK2"
        Me.lblK2.OutlineColor = System.Drawing.Color.Empty
        Me.lblK2.ShadowColor = System.Drawing.Color.Empty
        Me.lblK2.Size = New System.Drawing.Size(69, 21)
        Me.lblK2.TabIndex = 6
        Me.lblK2.Text = "Threads"
        Me.lblK2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblK2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblK2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblK2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblK2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblV2
        '
        Me.lblV2.AnimationColor = System.Drawing.Color.Empty
        Me.lblV2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblV2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblV2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblV2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblV2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblV2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblV2.GlowColor = System.Drawing.Color.Empty
        Me.lblV2.HighlightColor = System.Drawing.Color.Empty
        Me.lblV2.LineColor = System.Drawing.Color.Empty
        Me.lblV2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblV2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblV2.Location = New System.Drawing.Point(86, 97)
        Me.lblV2.Name = "lblV2"
        Me.lblV2.OutlineColor = System.Drawing.Color.Empty
        Me.lblV2.ShadowColor = System.Drawing.Color.Empty
        Me.lblV2.Size = New System.Drawing.Size(158, 21)
        Me.lblV2.TabIndex = 7
        Me.lblV2.Text = "42"
        Me.lblV2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblV2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblV2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblV2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblV2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblK3
        '
        Me.lblK3.AnimationColor = System.Drawing.Color.Empty
        Me.lblK3.BackGradientColor = System.Drawing.Color.Empty
        Me.lblK3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblK3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblK3.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblK3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblK3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.lblK3.GlowColor = System.Drawing.Color.Empty
        Me.lblK3.HighlightColor = System.Drawing.Color.Empty
        Me.lblK3.LineColor = System.Drawing.Color.Empty
        Me.lblK3.LineGradientColor = System.Drawing.Color.Empty
        Me.lblK3.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblK3.Location = New System.Drawing.Point(17, 123)
        Me.lblK3.Name = "lblK3"
        Me.lblK3.OutlineColor = System.Drawing.Color.Empty
        Me.lblK3.ShadowColor = System.Drawing.Color.Empty
        Me.lblK3.Size = New System.Drawing.Size(69, 21)
        Me.lblK3.TabIndex = 8
        Me.lblK3.Text = "Started"
        Me.lblK3.TextGradientColor = System.Drawing.Color.Empty
        Me.lblK3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblK3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblK3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblK3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblV3
        '
        Me.lblV3.AnimationColor = System.Drawing.Color.Empty
        Me.lblV3.BackGradientColor = System.Drawing.Color.Empty
        Me.lblV3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblV3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblV3.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblV3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblV3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblV3.GlowColor = System.Drawing.Color.Empty
        Me.lblV3.HighlightColor = System.Drawing.Color.Empty
        Me.lblV3.LineColor = System.Drawing.Color.Empty
        Me.lblV3.LineGradientColor = System.Drawing.Color.Empty
        Me.lblV3.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblV3.Location = New System.Drawing.Point(86, 123)
        Me.lblV3.Name = "lblV3"
        Me.lblV3.OutlineColor = System.Drawing.Color.Empty
        Me.lblV3.ShadowColor = System.Drawing.Color.Empty
        Me.lblV3.Size = New System.Drawing.Size(158, 21)
        Me.lblV3.TabIndex = 9
        Me.lblV3.Text = "09:12"
        Me.lblV3.TextGradientColor = System.Drawing.Color.Empty
        Me.lblV3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblV3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblV3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblV3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblK4
        '
        Me.lblK4.AnimationColor = System.Drawing.Color.Empty
        Me.lblK4.BackGradientColor = System.Drawing.Color.Empty
        Me.lblK4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblK4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblK4.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblK4.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblK4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.lblK4.GlowColor = System.Drawing.Color.Empty
        Me.lblK4.HighlightColor = System.Drawing.Color.Empty
        Me.lblK4.LineColor = System.Drawing.Color.Empty
        Me.lblK4.LineGradientColor = System.Drawing.Color.Empty
        Me.lblK4.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblK4.Location = New System.Drawing.Point(17, 149)
        Me.lblK4.Name = "lblK4"
        Me.lblK4.OutlineColor = System.Drawing.Color.Empty
        Me.lblK4.ShadowColor = System.Drawing.Color.Empty
        Me.lblK4.Size = New System.Drawing.Size(69, 21)
        Me.lblK4.TabIndex = 10
        Me.lblK4.Text = "Path"
        Me.lblK4.TextGradientColor = System.Drawing.Color.Empty
        Me.lblK4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblK4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblK4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblK4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblV4
        '
        Me.lblV4.AnimationColor = System.Drawing.Color.Empty
        Me.lblV4.BackGradientColor = System.Drawing.Color.Empty
        Me.lblV4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblV4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblV4.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblV4.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblV4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblV4.GlowColor = System.Drawing.Color.Empty
        Me.lblV4.HighlightColor = System.Drawing.Color.Empty
        Me.lblV4.LineColor = System.Drawing.Color.Empty
        Me.lblV4.LineGradientColor = System.Drawing.Color.Empty
        Me.lblV4.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblV4.Location = New System.Drawing.Point(86, 149)
        Me.lblV4.Name = "lblV4"
        Me.lblV4.OutlineColor = System.Drawing.Color.Empty
        Me.lblV4.ShadowColor = System.Drawing.Color.Empty
        Me.lblV4.Size = New System.Drawing.Size(158, 21)
        Me.lblV4.TabIndex = 11
        Me.lblV4.Text = "C:\Program Files\nodejs"
        Me.lblV4.TextGradientColor = System.Drawing.Color.Empty
        Me.lblV4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblV4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblV4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblV4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepSel
        '
        Me.sepSel.BackColor = System.Drawing.Color.Transparent
        Me.sepSel.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepSel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepSel.HoverColor = System.Drawing.Color.Empty
        Me.sepSel.LineColor = System.Drawing.Color.FromArgb(CType(CType(62, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepSel.Location = New System.Drawing.Point(15, 180)
        Me.sepSel.Name = "sepSel"
        Me.sepSel.OrnamentColor = System.Drawing.Color.Empty
        Me.sepSel.Size = New System.Drawing.Size(230, 9)
        Me.sepSel.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepSel.TabIndex = 12
        Me.sepSel.TabStop = False
        Me.sepSel.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepSel.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepSel.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepSel.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chkTop
        '
        Me.chkTop.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton
        Me.chkTop.BackColor = System.Drawing.Color.Transparent
        Me.chkTop.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.chkTop.BoxBackColor = System.Drawing.Color.White
        Me.chkTop.Checked = True
        Me.chkTop.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.chkTop.CheckMarkColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(10, Byte), Integer))
        Me.chkTop.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkTop.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chkTop.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.chkTop.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chkTop.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.chkTop.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.chkTop.HoverBorderColor = System.Drawing.Color.Empty
        Me.chkTop.Location = New System.Drawing.Point(17, 192)
        Me.chkTop.Name = "chkTop"
        Me.chkTop.Size = New System.Drawing.Size(223, 21)
        Me.chkTop.TabIndex = 13
        Me.chkTop.Text = "Always on top"
        Me.chkTop.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chkTop.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chkTop.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chkTop.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblEff
        '
        Me.lblEff.AnimationColor = System.Drawing.Color.Empty
        Me.lblEff.BackGradientColor = System.Drawing.Color.Empty
        Me.lblEff.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblEff.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblEff.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblEff.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblEff.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblEff.GlowColor = System.Drawing.Color.Empty
        Me.lblEff.HighlightColor = System.Drawing.Color.Empty
        Me.lblEff.LineColor = System.Drawing.Color.Empty
        Me.lblEff.LineGradientColor = System.Drawing.Color.Empty
        Me.lblEff.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblEff.Location = New System.Drawing.Point(17, 220)
        Me.lblEff.Name = "lblEff"
        Me.lblEff.OutlineColor = System.Drawing.Color.Empty
        Me.lblEff.ShadowColor = System.Drawing.Color.Empty
        Me.lblEff.Size = New System.Drawing.Size(146, 23)
        Me.lblEff.TabIndex = 14
        Me.lblEff.Text = "Efficiency mode"
        Me.lblEff.TextGradientColor = System.Drawing.Color.Empty
        Me.lblEff.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblEff.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblEff.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblEff.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swEff
        '
        Me.swEff.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swEff.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swEff.GlowColor = System.Drawing.Color.Empty
        Me.swEff.LabelColor = System.Drawing.Color.Empty
        Me.swEff.Location = New System.Drawing.Point(192, 220)
        Me.swEff.Name = "swEff"
        Me.swEff.Size = New System.Drawing.Size(51, 23)
        Me.swEff.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swEff.SwitchWidth = 50
        Me.swEff.TabIndex = 15
        Me.swEff.TextColor = System.Drawing.Color.White
        Me.swEff.ThumbColorOff = System.Drawing.Color.White
        Me.swEff.ThumbColorOn = System.Drawing.Color.Empty
        Me.swEff.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swEff.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swEff.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swEff.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swEff.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.swEff.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(89, Byte), Integer))
        '
        'btnEnd2
        '
        Me.btnEnd2.BackColor = System.Drawing.Color.Transparent
        Me.btnEnd2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnEnd2.BorderRadius = 10
        Me.btnEnd2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnEnd2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnEnd2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnEnd2.FillColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnEnd2.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.btnEnd2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnEnd2.ForeColor = System.Drawing.Color.White
        Me.btnEnd2.HoverColor = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.btnEnd2.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.btnEnd2.HoverTextColor = System.Drawing.Color.Empty
        Me.btnEnd2.Location = New System.Drawing.Point(17, 248)
        Me.btnEnd2.Name = "btnEnd2"
        Me.btnEnd2.PressedColor = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.btnEnd2.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.btnEnd2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnEnd2.Size = New System.Drawing.Size(226, 31)
        Me.btnEnd2.TabIndex = 16
        Me.btnEnd2.Text = "End task"
        Me.btnEnd2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnEnd2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnEnd2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnEnd2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'shadow
        '
        Me.shadow.CornerRadius = 14
        Me.shadow.OffsetY = 20
        Me.shadow.ShadowOpacity = 34
        Me.shadow.Target = Me
        '
        'resizer
        '
        Me.resizer.CornerRadius = 14
        Me.resizer.Form = Me
        Me.resizer.MoveControl = Me.header
        '
        'dragger
        '
        Me.dragger.DockIndicatorColor = System.Drawing.Color.White
        Me.dragger.TargetControl = Me.header
        '
        'closer
        '
        Me.closer.AccentColor = System.Drawing.Color.White
        Me.closer.Duration = 260
        Me.closer.TargetForm = Me
        '
        'FormTaskManager
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1166, 711)
        Me.Controls.Add(Me.bg)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormTaskManager"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Task Manager"
        Me.bg.ResumeLayout(False)
        Me.header.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.rail.ResumeLayout(False)
        Me.cardProc.ResumeLayout(False)
        Me.pr0.ResumeLayout(False)
        Me.pr1.ResumeLayout(False)
        Me.pr2.ResumeLayout(False)
        Me.pr3.ResumeLayout(False)
        Me.pr4.ResumeLayout(False)
        Me.pr5.ResumeLayout(False)
        Me.pr6.ResumeLayout(False)
        Me.pr7.ResumeLayout(False)
        Me.pr8.ResumeLayout(False)
        Me.pr9.ResumeLayout(False)
        Me.pr10.ResumeLayout(False)
        Me.cardPerf.ResumeLayout(False)
        Me.cardSel.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents bg As monstermcGuiDll.MGradientPanel
    Friend WithEvents header As monstermcGuiDll.MPanel
    Friend WithEvents avBrand As monstermcGuiDll.MCircleButton
    Friend WithEvents lblBrand As monstermcGuiDll.MLabel
    Friend WithEvents txtSearch As monstermcGuiDll.MTextBox
    Friend WithEvents ctlBox As monstermcGuiDll.MControlBox
    Friend WithEvents pnlRoot As monstermcGuiDll.MContainer
    Friend WithEvents rail As monstermcGuiDll.MPanel
    Friend WithEvents nav0 As monstermcGuiDll.MGradientButton
    Friend WithEvents nav1 As monstermcGuiDll.MGradientButton
    Friend WithEvents nav2 As monstermcGuiDll.MGradientButton
    Friend WithEvents nav3 As monstermcGuiDll.MGradientButton
    Friend WithEvents nav4 As monstermcGuiDll.MGradientButton
    Friend WithEvents nav5 As monstermcGuiDll.MGradientButton
    Friend WithEvents nav6 As monstermcGuiDll.MGradientButton
    Friend WithEvents navSet As monstermcGuiDll.MGradientButton
    Friend WithEvents cardProc As monstermcGuiDll.MPanel
    Friend WithEvents lblProcT As monstermcGuiDll.MLabel
    Friend WithEvents btnRunTask As monstermcGuiDll.MGradientButton
    Friend WithEvents btnEndTask As monstermcGuiDll.MGradientButton
    Friend WithEvents sepProc As monstermcGuiDll.MHSeparator
    Friend WithEvents hl0 As monstermcGuiDll.MLabel
    Friend WithEvents hl1 As monstermcGuiDll.MLabel
    Friend WithEvents hp2 As monstermcGuiDll.MLabel
    Friend WithEvents hl2 As monstermcGuiDll.MLabel
    Friend WithEvents hp3 As monstermcGuiDll.MLabel
    Friend WithEvents hl3 As monstermcGuiDll.MLabel
    Friend WithEvents hp4 As monstermcGuiDll.MLabel
    Friend WithEvents hl4 As monstermcGuiDll.MLabel
    Friend WithEvents hp5 As monstermcGuiDll.MLabel
    Friend WithEvents hl5 As monstermcGuiDll.MLabel
    Friend WithEvents pr0 As monstermcGuiDll.MPanel
    Friend WithEvents av0 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm0 As monstermcGuiDll.MLabel
    Friend WithEvents st0 As monstermcGuiDll.MLabel
    Friend WithEvents cc0 As monstermcGuiDll.MLabel
    Friend WithEvents cm0 As monstermcGuiDll.MLabel
    Friend WithEvents cd0 As monstermcGuiDll.MLabel
    Friend WithEvents cn0 As monstermcGuiDll.MLabel
    Friend WithEvents pr1 As monstermcGuiDll.MPanel
    Friend WithEvents av1 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm1 As monstermcGuiDll.MLabel
    Friend WithEvents st1 As monstermcGuiDll.MLabel
    Friend WithEvents cc1 As monstermcGuiDll.MLabel
    Friend WithEvents cm1 As monstermcGuiDll.MLabel
    Friend WithEvents cd1 As monstermcGuiDll.MLabel
    Friend WithEvents cn1 As monstermcGuiDll.MLabel
    Friend WithEvents pr2 As monstermcGuiDll.MPanel
    Friend WithEvents av2 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm2 As monstermcGuiDll.MLabel
    Friend WithEvents st2 As monstermcGuiDll.MLabel
    Friend WithEvents cc2 As monstermcGuiDll.MLabel
    Friend WithEvents cm2 As monstermcGuiDll.MLabel
    Friend WithEvents cd2 As monstermcGuiDll.MLabel
    Friend WithEvents cn2 As monstermcGuiDll.MLabel
    Friend WithEvents pr3 As monstermcGuiDll.MPanel
    Friend WithEvents av3 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm3 As monstermcGuiDll.MLabel
    Friend WithEvents st3 As monstermcGuiDll.MLabel
    Friend WithEvents cc3 As monstermcGuiDll.MLabel
    Friend WithEvents cm3 As monstermcGuiDll.MLabel
    Friend WithEvents cd3 As monstermcGuiDll.MLabel
    Friend WithEvents cn3 As monstermcGuiDll.MLabel
    Friend WithEvents pr4 As monstermcGuiDll.MPanel
    Friend WithEvents av4 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm4 As monstermcGuiDll.MLabel
    Friend WithEvents st4 As monstermcGuiDll.MLabel
    Friend WithEvents cc4 As monstermcGuiDll.MLabel
    Friend WithEvents cm4 As monstermcGuiDll.MLabel
    Friend WithEvents cd4 As monstermcGuiDll.MLabel
    Friend WithEvents cn4 As monstermcGuiDll.MLabel
    Friend WithEvents pr5 As monstermcGuiDll.MPanel
    Friend WithEvents av5 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm5 As monstermcGuiDll.MLabel
    Friend WithEvents st5 As monstermcGuiDll.MLabel
    Friend WithEvents cc5 As monstermcGuiDll.MLabel
    Friend WithEvents cm5 As monstermcGuiDll.MLabel
    Friend WithEvents cd5 As monstermcGuiDll.MLabel
    Friend WithEvents cn5 As monstermcGuiDll.MLabel
    Friend WithEvents pr6 As monstermcGuiDll.MPanel
    Friend WithEvents av6 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm6 As monstermcGuiDll.MLabel
    Friend WithEvents st6 As monstermcGuiDll.MLabel
    Friend WithEvents cc6 As monstermcGuiDll.MLabel
    Friend WithEvents cm6 As monstermcGuiDll.MLabel
    Friend WithEvents cd6 As monstermcGuiDll.MLabel
    Friend WithEvents cn6 As monstermcGuiDll.MLabel
    Friend WithEvents pr7 As monstermcGuiDll.MPanel
    Friend WithEvents av7 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm7 As monstermcGuiDll.MLabel
    Friend WithEvents st7 As monstermcGuiDll.MLabel
    Friend WithEvents cc7 As monstermcGuiDll.MLabel
    Friend WithEvents cm7 As monstermcGuiDll.MLabel
    Friend WithEvents cd7 As monstermcGuiDll.MLabel
    Friend WithEvents cn7 As monstermcGuiDll.MLabel
    Friend WithEvents pr8 As monstermcGuiDll.MPanel
    Friend WithEvents av8 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm8 As monstermcGuiDll.MLabel
    Friend WithEvents st8 As monstermcGuiDll.MLabel
    Friend WithEvents cc8 As monstermcGuiDll.MLabel
    Friend WithEvents cm8 As monstermcGuiDll.MLabel
    Friend WithEvents cd8 As monstermcGuiDll.MLabel
    Friend WithEvents cn8 As monstermcGuiDll.MLabel
    Friend WithEvents pr9 As monstermcGuiDll.MPanel
    Friend WithEvents av9 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm9 As monstermcGuiDll.MLabel
    Friend WithEvents st9 As monstermcGuiDll.MLabel
    Friend WithEvents cc9 As monstermcGuiDll.MLabel
    Friend WithEvents cm9 As monstermcGuiDll.MLabel
    Friend WithEvents cd9 As monstermcGuiDll.MLabel
    Friend WithEvents cn9 As monstermcGuiDll.MLabel
    Friend WithEvents pr10 As monstermcGuiDll.MPanel
    Friend WithEvents av10 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm10 As monstermcGuiDll.MLabel
    Friend WithEvents st10 As monstermcGuiDll.MLabel
    Friend WithEvents cc10 As monstermcGuiDll.MLabel
    Friend WithEvents cm10 As monstermcGuiDll.MLabel
    Friend WithEvents cd10 As monstermcGuiDll.MLabel
    Friend WithEvents cn10 As monstermcGuiDll.MLabel
    Friend WithEvents cardPerf As monstermcGuiDll.MPanel
    Friend WithEvents lblPerfT As monstermcGuiDll.MLabel
    Friend WithEvents lblCpuM As monstermcGuiDll.MLabel
    Friend WithEvents gaCpu As monstermcGuiDll.MRadialGauge
    Friend WithEvents lblSpd As monstermcGuiDll.MLabel
    Friend WithEvents lblSpd2 As monstermcGuiDll.MLabel
    Friend WithEvents lblProcN As monstermcGuiDll.MLabel
    Friend WithEvents lblProcN2 As monstermcGuiDll.MLabel
    Friend WithEvents gb0 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb1 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb2 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb3 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb4 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb5 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb6 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb7 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb8 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb9 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb10 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb11 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb12 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb13 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb14 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb15 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb16 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb17 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb18 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb19 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb20 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb21 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb22 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb23 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb24 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb25 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb26 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb27 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb28 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb29 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents lblGr As monstermcGuiDll.MLabel
    Friend WithEvents lblRs0 As monstermcGuiDll.MLabel
    Friend WithEvents pbRs0 As monstermcGuiDll.MProgressBar
    Friend WithEvents lblRs1 As monstermcGuiDll.MLabel
    Friend WithEvents pbRs1 As monstermcGuiDll.MProgressBar
    Friend WithEvents lblRs2 As monstermcGuiDll.MLabel
    Friend WithEvents pbRs2 As monstermcGuiDll.MProgressBar
    Friend WithEvents cardSel As monstermcGuiDll.MPanel
    Friend WithEvents lblSelT As monstermcGuiDll.MLabel
    Friend WithEvents plSelHi As monstermcGuiDll.MLabel
    Friend WithEvents lblK0 As monstermcGuiDll.MLabel
    Friend WithEvents lblV0 As monstermcGuiDll.MLabel
    Friend WithEvents lblK1 As monstermcGuiDll.MLabel
    Friend WithEvents lblV1 As monstermcGuiDll.MLabel
    Friend WithEvents lblK2 As monstermcGuiDll.MLabel
    Friend WithEvents lblV2 As monstermcGuiDll.MLabel
    Friend WithEvents lblK3 As monstermcGuiDll.MLabel
    Friend WithEvents lblV3 As monstermcGuiDll.MLabel
    Friend WithEvents lblK4 As monstermcGuiDll.MLabel
    Friend WithEvents lblV4 As monstermcGuiDll.MLabel
    Friend WithEvents sepSel As monstermcGuiDll.MHSeparator
    Friend WithEvents chkTop As monstermcGuiDll.MCheckBox
    Friend WithEvents lblEff As monstermcGuiDll.MLabel
    Friend WithEvents swEff As monstermcGuiDll.MToggleSwitch
    Friend WithEvents btnEnd2 As monstermcGuiDll.MGradientButton
    Friend WithEvents shadow As monstermcGuiDll.MShadowForm
    Friend WithEvents resizer As monstermcGuiDll.MResizeForm
    Friend WithEvents dragger As monstermcGuiDll.MDragControl
    Friend WithEvents closer As monstermcGuiDll.MCloseForm
End Class