' monstermcGui Test Desgin Libary - Design 12: "Clean Pulse" (dark, frameless, no theme frame)
' Window chrome is built from standalone components: MGradientPanel + MPanel header + MControlBox + MShadowForm + MResizeForm + MDragControl + MCloseForm.
' Add a Form named FormCleanPulse and replace its Designer file with this one.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormCleanPulse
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
        Me.lblBrandSub = New monstermcGuiDll.MLabel()
        Me.pLic = New monstermcGuiDll.MLabel()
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
        Me.upg = New monstermcGuiDll.MPanel()
        Me.lblUp1 = New monstermcGuiDll.MLabel()
        Me.lblUp2 = New monstermcGuiDll.MLabel()
        Me.btnUp = New monstermcGuiDll.MGradientButton()
        Me.cardHero = New monstermcGuiDll.MPanel()
        Me.ringHealth = New monstermcGuiDll.MCircleProgressBar()
        Me.lblHeroT = New monstermcGuiDll.MLabel()
        Me.lblHeroS = New monstermcGuiDll.MLabel()
        Me.hp0 = New monstermcGuiDll.MLabel()
        Me.hp1 = New monstermcGuiDll.MLabel()
        Me.hp2 = New monstermcGuiDll.MLabel()
        Me.hp3 = New monstermcGuiDll.MLabel()
        Me.btnAnalyze = New monstermcGuiDll.MGradientButton()
        Me.btnRunNow = New monstermcGuiDll.MGradientButton()
        Me.lblLast = New monstermcGuiDll.MLabel()
        Me.lblNext = New monstermcGuiDll.MLabel()
        Me.tbSchedule = New monstermcGuiDll.MToggleSwitch()
        Me.lblSched = New monstermcGuiDll.MLabel()
        Me.st0 = New monstermcGuiDll.MPanel()
        Me.stT0 = New monstermcGuiDll.MLabel()
        Me.stV0 = New monstermcGuiDll.MLabel()
        Me.stR0 = New monstermcGuiDll.MCircleProgressBar()
        Me.stH0 = New monstermcGuiDll.MButtonHoverEffect()
        Me.st1 = New monstermcGuiDll.MPanel()
        Me.stT1 = New monstermcGuiDll.MLabel()
        Me.stV1 = New monstermcGuiDll.MLabel()
        Me.stR1 = New monstermcGuiDll.MCircleProgressBar()
        Me.stH1 = New monstermcGuiDll.MButtonHoverEffect()
        Me.st2 = New monstermcGuiDll.MPanel()
        Me.stT2 = New monstermcGuiDll.MLabel()
        Me.stV2 = New monstermcGuiDll.MLabel()
        Me.stR2 = New monstermcGuiDll.MCircleProgressBar()
        Me.stH2 = New monstermcGuiDll.MButtonHoverEffect()
        Me.st3 = New monstermcGuiDll.MPanel()
        Me.stT3 = New monstermcGuiDll.MLabel()
        Me.stV3 = New monstermcGuiDll.MLabel()
        Me.stR3 = New monstermcGuiDll.MCircleProgressBar()
        Me.stH3 = New monstermcGuiDll.MButtonHoverEffect()
        Me.cardClean = New monstermcGuiDll.MPanel()
        Me.lblCcT = New monstermcGuiDll.MLabel()
        Me.lnkSel = New monstermcGuiDll.MLinkLabel()
        Me.sepCc = New monstermcGuiDll.MHSeparator()
        Me.lblCol0 = New monstermcGuiDll.MLabel()
        Me.cb0_0 = New monstermcGuiDll.MCheckBox()
        Me.sz0_0 = New monstermcGuiDll.MLabel()
        Me.pb0_0 = New monstermcGuiDll.MProgressBar()
        Me.cb0_1 = New monstermcGuiDll.MCheckBox()
        Me.sz0_1 = New monstermcGuiDll.MLabel()
        Me.pb0_1 = New monstermcGuiDll.MProgressBar()
        Me.cb0_2 = New monstermcGuiDll.MCheckBox()
        Me.sz0_2 = New monstermcGuiDll.MLabel()
        Me.pb0_2 = New monstermcGuiDll.MProgressBar()
        Me.cb0_3 = New monstermcGuiDll.MCheckBox()
        Me.sz0_3 = New monstermcGuiDll.MLabel()
        Me.pb0_3 = New monstermcGuiDll.MProgressBar()
        Me.cb0_4 = New monstermcGuiDll.MCheckBox()
        Me.sz0_4 = New monstermcGuiDll.MLabel()
        Me.pb0_4 = New monstermcGuiDll.MProgressBar()
        Me.lblCol1 = New monstermcGuiDll.MLabel()
        Me.cb1_0 = New monstermcGuiDll.MCheckBox()
        Me.sz1_0 = New monstermcGuiDll.MLabel()
        Me.pb1_0 = New monstermcGuiDll.MProgressBar()
        Me.cb1_1 = New monstermcGuiDll.MCheckBox()
        Me.sz1_1 = New monstermcGuiDll.MLabel()
        Me.pb1_1 = New monstermcGuiDll.MProgressBar()
        Me.cb1_2 = New monstermcGuiDll.MCheckBox()
        Me.sz1_2 = New monstermcGuiDll.MLabel()
        Me.pb1_2 = New monstermcGuiDll.MProgressBar()
        Me.cb1_3 = New monstermcGuiDll.MCheckBox()
        Me.sz1_3 = New monstermcGuiDll.MLabel()
        Me.pb1_3 = New monstermcGuiDll.MProgressBar()
        Me.cb1_4 = New monstermcGuiDll.MCheckBox()
        Me.sz1_4 = New monstermcGuiDll.MLabel()
        Me.pb1_4 = New monstermcGuiDll.MProgressBar()
        Me.lblCcN = New monstermcGuiDll.MLabel()
        Me.swClose = New monstermcGuiDll.MToggleSwitch()
        Me.cardReady = New monstermcGuiDll.MPanel()
        Me.lblRdT = New monstermcGuiDll.MLabel()
        Me.ringReady = New monstermcGuiDll.MCircleProgressBar()
        Me.lblRdV = New monstermcGuiDll.MLabel()
        Me.lblRdS = New monstermcGuiDll.MLabel()
        Me.btnClean = New monstermcGuiDll.MGradientButton()
        Me.cardDrive = New monstermcGuiDll.MPanel()
        Me.lblDrT = New monstermcGuiDll.MLabel()
        Me.lblDn0 = New monstermcGuiDll.MLabel()
        Me.lblDu0 = New monstermcGuiDll.MLabel()
        Me.pbDr0 = New monstermcGuiDll.MProgressBar()
        Me.lblDn1 = New monstermcGuiDll.MLabel()
        Me.lblDu1 = New monstermcGuiDll.MLabel()
        Me.pbDr1 = New monstermcGuiDll.MProgressBar()
        Me.lblDn2 = New monstermcGuiDll.MLabel()
        Me.lblDu2 = New monstermcGuiDll.MLabel()
        Me.pbDr2 = New monstermcGuiDll.MProgressBar()
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.bg.SuspendLayout()
        Me.header.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.rail.SuspendLayout()
        Me.upg.SuspendLayout()
        Me.cardHero.SuspendLayout()
        Me.st0.SuspendLayout()
        Me.st1.SuspendLayout()
        Me.st2.SuspendLayout()
        Me.st3.SuspendLayout()
        Me.cardClean.SuspendLayout()
        Me.cardReady.SuspendLayout()
        Me.cardDrive.SuspendLayout()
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
        Me.bg.EndColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(12, Byte), Integer), CType(CType(26, Byte), Integer))
        Me.bg.GradientAngle = 135.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bg.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bg.Size = New System.Drawing.Size(1097, 754)
        Me.bg.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bg.StartColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(16, Byte), Integer))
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
        Me.header.Controls.Add(Me.lblBrandSub)
        Me.header.Controls.Add(Me.pLic)
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.Elevation = 2
        Me.header.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(16, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.header.FillGradientColor = System.Drawing.Color.Empty
        Me.header.HoverBorderColor = System.Drawing.Color.Empty
        Me.header.HoverFillColor = System.Drawing.Color.Empty
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.header.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.header.ShowShadow = True
        Me.header.Size = New System.Drawing.Size(1097, 49)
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
        Me.avBrand.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.avBrand.PressedColor = System.Drawing.Color.Transparent
        Me.avBrand.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avBrand.RingColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.avBrand.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.avBrand.RingThickness = 2
        Me.avBrand.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.Size = New System.Drawing.Size(38, 38)
        Me.avBrand.TabIndex = 0
        Me.avBrand.Text = "CP"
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
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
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
        Me.lblBrand.Size = New System.Drawing.Size(103, 31)
        Me.lblBrand.TabIndex = 1
        Me.lblBrand.Text = "CleanPulse"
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
        Me.lblBrandSub.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(CType(CType(158, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(156, Byte), Integer))
        Me.lblBrandSub.GlowColor = System.Drawing.Color.Empty
        Me.lblBrandSub.HighlightColor = System.Drawing.Color.Empty
        Me.lblBrandSub.LineColor = System.Drawing.Color.Empty
        Me.lblBrandSub.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBrandSub.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBrandSub.Location = New System.Drawing.Point(168, 9)
        Me.lblBrandSub.Name = "lblBrandSub"
        Me.lblBrandSub.OutlineColor = System.Drawing.Color.Empty
        Me.lblBrandSub.ShadowColor = System.Drawing.Color.Empty
        Me.lblBrandSub.Size = New System.Drawing.Size(171, 31)
        Me.lblBrandSub.TabIndex = 2
        Me.lblBrandSub.Text = "pc care suite"
        Me.lblBrandSub.TextGradientColor = System.Drawing.Color.Empty
        Me.lblBrandSub.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBrandSub.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBrandSub.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBrandSub.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pLic
        '
        Me.pLic.AnimationColor = System.Drawing.Color.Empty
        Me.pLic.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.pLic.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pLic.BorderRadius = 12
        Me.pLic.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pLic.DisabledForeColor = System.Drawing.Color.Empty
        Me.pLic.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pLic.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.pLic.GlowColor = System.Drawing.Color.Empty
        Me.pLic.HighlightColor = System.Drawing.Color.Empty
        Me.pLic.LineColor = System.Drawing.Color.Empty
        Me.pLic.LineGradientColor = System.Drawing.Color.Empty
        Me.pLic.LinkHoverColor = System.Drawing.Color.Empty
        Me.pLic.Location = New System.Drawing.Point(814, 15)
        Me.pLic.Name = "pLic"
        Me.pLic.OutlineColor = System.Drawing.Color.Empty
        Me.pLic.ShadowColor = System.Drawing.Color.Empty
        Me.pLic.Size = New System.Drawing.Size(94, 21)
        Me.pLic.TabIndex = 3
        Me.pLic.Text = "Pro  -  active"
        Me.pLic.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pLic.TextGradientColor = System.Drawing.Color.Empty
        Me.pLic.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pLic.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pLic.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pLic.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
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
        Me.ctlBox.Location = New System.Drawing.Point(969, 7)
        Me.ctlBox.MaximizeDotColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ctlBox.MinimizeDotColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(188, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.ctlBox.Name = "ctlBox"
        Me.ctlBox.OutlineColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.ctlBox.PressedColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ctlBox.ShowMaximize = False
        Me.ctlBox.Size = New System.Drawing.Size(45, 35)
        Me.ctlBox.TabIndex = 4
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
        Me.pnlRoot.Controls.Add(Me.cardHero)
        Me.pnlRoot.Controls.Add(Me.st0)
        Me.pnlRoot.Controls.Add(Me.st1)
        Me.pnlRoot.Controls.Add(Me.st2)
        Me.pnlRoot.Controls.Add(Me.st3)
        Me.pnlRoot.Controls.Add(Me.cardClean)
        Me.pnlRoot.Controls.Add(Me.cardReady)
        Me.pnlRoot.Controls.Add(Me.cardDrive)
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
        Me.pnlRoot.Size = New System.Drawing.Size(1097, 705)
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
        Me.rail.Controls.Add(Me.upg)
        Me.rail.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(16, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.rail.FillGradientColor = System.Drawing.Color.Empty
        Me.rail.HoverBorderColor = System.Drawing.Color.Empty
        Me.rail.HoverFillColor = System.Drawing.Color.Empty
        Me.rail.Location = New System.Drawing.Point(0, 0)
        Me.rail.Name = "rail"
        Me.rail.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rail.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rail.Size = New System.Drawing.Size(189, 705)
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
        Me.nav0.FillColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.nav0.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.nav0.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nav0.ForeColor = System.Drawing.Color.White
        Me.nav0.HoverColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.nav0.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.nav0.HoverTextColor = System.Drawing.Color.Empty
        Me.nav0.Location = New System.Drawing.Point(10, 14)
        Me.nav0.Name = "nav0"
        Me.nav0.PressedColor = System.Drawing.Color.FromArgb(CType(CType(180, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.nav0.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.nav0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav0.Size = New System.Drawing.Size(168, 38)
        Me.nav0.TabIndex = 0
        Me.nav0.Text = "   Health Check"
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
        Me.nav1.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.nav1.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.nav1.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.nav1.HoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.nav1.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.nav1.HoverTextColor = System.Drawing.Color.Empty
        Me.nav1.Location = New System.Drawing.Point(10, 59)
        Me.nav1.Name = "nav1"
        Me.nav1.PressedColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.nav1.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.nav1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav1.Size = New System.Drawing.Size(168, 38)
        Me.nav1.TabIndex = 1
        Me.nav1.Text = "   Custom Clean"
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
        Me.nav2.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.nav2.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.nav2.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.nav2.HoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.nav2.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.nav2.HoverTextColor = System.Drawing.Color.Empty
        Me.nav2.Location = New System.Drawing.Point(10, 104)
        Me.nav2.Name = "nav2"
        Me.nav2.PressedColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.nav2.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.nav2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav2.Size = New System.Drawing.Size(168, 38)
        Me.nav2.TabIndex = 2
        Me.nav2.Text = "   Registry"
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
        Me.nav3.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.nav3.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.nav3.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.nav3.HoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.nav3.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.nav3.HoverTextColor = System.Drawing.Color.Empty
        Me.nav3.Location = New System.Drawing.Point(10, 149)
        Me.nav3.Name = "nav3"
        Me.nav3.PressedColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.nav3.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.nav3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav3.Size = New System.Drawing.Size(168, 38)
        Me.nav3.TabIndex = 3
        Me.nav3.Text = "   Tools"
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
        Me.nav4.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.nav4.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.nav4.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.nav4.HoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.nav4.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.nav4.HoverTextColor = System.Drawing.Color.Empty
        Me.nav4.Location = New System.Drawing.Point(10, 194)
        Me.nav4.Name = "nav4"
        Me.nav4.PressedColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.nav4.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.nav4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav4.Size = New System.Drawing.Size(168, 38)
        Me.nav4.TabIndex = 4
        Me.nav4.Text = "   Performance"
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
        Me.nav5.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.nav5.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.nav5.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.nav5.HoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.nav5.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.nav5.HoverTextColor = System.Drawing.Color.Empty
        Me.nav5.Location = New System.Drawing.Point(10, 239)
        Me.nav5.Name = "nav5"
        Me.nav5.PressedColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.nav5.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.nav5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav5.Size = New System.Drawing.Size(168, 38)
        Me.nav5.TabIndex = 5
        Me.nav5.Text = "   Software update"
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
        Me.nav6.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.nav6.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.nav6.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.nav6.HoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.nav6.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.nav6.HoverTextColor = System.Drawing.Color.Empty
        Me.nav6.Location = New System.Drawing.Point(10, 284)
        Me.nav6.Name = "nav6"
        Me.nav6.PressedColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.nav6.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.nav6.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav6.Size = New System.Drawing.Size(168, 38)
        Me.nav6.TabIndex = 6
        Me.nav6.Text = "   Settings"
        Me.nav6.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.nav6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nav6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nav6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nav6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'upg
        '
        Me.upg.BackColor = System.Drawing.Color.Transparent
        Me.upg.BorderColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.upg.BorderGradientColor = System.Drawing.Color.Empty
        Me.upg.BorderRadius = 16
        Me.upg.Controls.Add(Me.lblUp1)
        Me.upg.Controls.Add(Me.lblUp2)
        Me.upg.Controls.Add(Me.btnUp)
        Me.upg.FillColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.upg.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.upg.GradientAngle = 30.0!
        Me.upg.HoverBorderColor = System.Drawing.Color.Empty
        Me.upg.HoverFillColor = System.Drawing.Color.Empty
        Me.upg.Location = New System.Drawing.Point(10, 567)
        Me.upg.Name = "upg"
        Me.upg.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.upg.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.upg.Size = New System.Drawing.Size(168, 125)
        Me.upg.TabIndex = 7
        '
        'lblUp1
        '
        Me.lblUp1.AnimationColor = System.Drawing.Color.Empty
        Me.lblUp1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblUp1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblUp1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblUp1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblUp1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblUp1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblUp1.GlowColor = System.Drawing.Color.Empty
        Me.lblUp1.HighlightColor = System.Drawing.Color.Empty
        Me.lblUp1.LineColor = System.Drawing.Color.Empty
        Me.lblUp1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblUp1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblUp1.Location = New System.Drawing.Point(14, 10)
        Me.lblUp1.Name = "lblUp1"
        Me.lblUp1.OutlineColor = System.Drawing.Color.Empty
        Me.lblUp1.ShadowColor = System.Drawing.Color.Empty
        Me.lblUp1.Size = New System.Drawing.Size(141, 21)
        Me.lblUp1.TabIndex = 0
        Me.lblUp1.Text = "Go Premium"
        Me.lblUp1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblUp1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblUp1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblUp1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblUp1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblUp2
        '
        Me.lblUp2.AnimationColor = System.Drawing.Color.Empty
        Me.lblUp2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblUp2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblUp2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblUp2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblUp2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblUp2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblUp2.GlowColor = System.Drawing.Color.Empty
        Me.lblUp2.HighlightColor = System.Drawing.Color.Empty
        Me.lblUp2.LineColor = System.Drawing.Color.Empty
        Me.lblUp2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblUp2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblUp2.Location = New System.Drawing.Point(14, 33)
        Me.lblUp2.Name = "lblUp2"
        Me.lblUp2.OutlineColor = System.Drawing.Color.Empty
        Me.lblUp2.ShadowColor = System.Drawing.Color.Empty
        Me.lblUp2.Size = New System.Drawing.Size(141, 33)
        Me.lblUp2.TabIndex = 1
        Me.lblUp2.Text = "Real-time monitoring and automatic updates"
        Me.lblUp2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblUp2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblUp2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblUp2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblUp2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.lblUp2.WordWrap = True
        '
        'btnUp
        '
        Me.btnUp.BackColor = System.Drawing.Color.Transparent
        Me.btnUp.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnUp.BorderRadius = 10
        Me.btnUp.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnUp.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnUp.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnUp.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnUp.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnUp.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnUp.ForeColor = System.Drawing.Color.FromArgb(CType(CType(180, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.btnUp.HoverColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.btnUp.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.btnUp.HoverTextColor = System.Drawing.Color.Empty
        Me.btnUp.Location = New System.Drawing.Point(14, 80)
        Me.btnUp.Name = "btnUp"
        Me.btnUp.PressedColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnUp.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.btnUp.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnUp.Size = New System.Drawing.Size(141, 31)
        Me.btnUp.TabIndex = 2
        Me.btnUp.Text = "Upgrade"
        Me.btnUp.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnUp.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnUp.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnUp.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardHero
        '
        Me.cardHero.BackColor = System.Drawing.Color.Transparent
        Me.cardHero.BorderColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.cardHero.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardHero.BorderRadius = 18
        Me.cardHero.Controls.Add(Me.ringHealth)
        Me.cardHero.Controls.Add(Me.lblHeroT)
        Me.cardHero.Controls.Add(Me.lblHeroS)
        Me.cardHero.Controls.Add(Me.hp0)
        Me.cardHero.Controls.Add(Me.hp1)
        Me.cardHero.Controls.Add(Me.hp2)
        Me.cardHero.Controls.Add(Me.hp3)
        Me.cardHero.Controls.Add(Me.btnAnalyze)
        Me.cardHero.Controls.Add(Me.btnRunNow)
        Me.cardHero.Controls.Add(Me.lblLast)
        Me.cardHero.Controls.Add(Me.lblNext)
        Me.cardHero.Controls.Add(Me.tbSchedule)
        Me.cardHero.Controls.Add(Me.lblSched)
        Me.cardHero.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.cardHero.FillGradientColor = System.Drawing.Color.Empty
        Me.cardHero.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardHero.HoverFillColor = System.Drawing.Color.Empty
        Me.cardHero.Location = New System.Drawing.Point(202, 10)
        Me.cardHero.Name = "cardHero"
        Me.cardHero.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardHero.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardHero.Size = New System.Drawing.Size(881, 217)
        Me.cardHero.TabIndex = 1
        '
        'ringHealth
        '
        Me.ringHealth.BackColor = System.Drawing.Color.Transparent
        Me.ringHealth.BarColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.ringHealth.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.ringHealth.BufferColor = System.Drawing.Color.Empty
        Me.ringHealth.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ringHealth.Font = New System.Drawing.Font("Segoe UI", 26.0!, System.Drawing.FontStyle.Bold)
        Me.ringHealth.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.ringHealth.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.ringHealth.InnerColor = System.Drawing.Color.Empty
        Me.ringHealth.Location = New System.Drawing.Point(29, 31)
        Me.ringHealth.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.ringHealth.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.ringHealth.Name = "ringHealth"
        Me.ringHealth.Size = New System.Drawing.Size(151, 153)
        Me.ringHealth.SubText = "Health score"
        Me.ringHealth.SubTextColor = System.Drawing.Color.Empty
        Me.ringHealth.TabIndex = 0
        Me.ringHealth.Thickness = 14
        Me.ringHealth.TickColor = System.Drawing.Color.Empty
        Me.ringHealth.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ringHealth.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ringHealth.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ringHealth.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.ringHealth.TrackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.ringHealth.Value = 92.0!
        '
        'lblHeroT
        '
        Me.lblHeroT.AnimationColor = System.Drawing.Color.Empty
        Me.lblHeroT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblHeroT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblHeroT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblHeroT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblHeroT.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeroT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.lblHeroT.GlowColor = System.Drawing.Color.Empty
        Me.lblHeroT.HighlightColor = System.Drawing.Color.Empty
        Me.lblHeroT.LineColor = System.Drawing.Color.Empty
        Me.lblHeroT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblHeroT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblHeroT.Location = New System.Drawing.Point(209, 29)
        Me.lblHeroT.Name = "lblHeroT"
        Me.lblHeroT.OutlineColor = System.Drawing.Color.Empty
        Me.lblHeroT.ShadowColor = System.Drawing.Color.Empty
        Me.lblHeroT.Size = New System.Drawing.Size(480, 35)
        Me.lblHeroT.TabIndex = 1
        Me.lblHeroT.Text = "Your PC is running well"
        Me.lblHeroT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblHeroT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblHeroT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblHeroT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblHeroT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblHeroS
        '
        Me.lblHeroS.AnimationColor = System.Drawing.Color.Empty
        Me.lblHeroS.BackGradientColor = System.Drawing.Color.Empty
        Me.lblHeroS.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblHeroS.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblHeroS.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblHeroS.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblHeroS.ForeColor = System.Drawing.Color.FromArgb(CType(CType(158, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(156, Byte), Integer))
        Me.lblHeroS.GlowColor = System.Drawing.Color.Empty
        Me.lblHeroS.HighlightColor = System.Drawing.Color.Empty
        Me.lblHeroS.LineColor = System.Drawing.Color.Empty
        Me.lblHeroS.LineGradientColor = System.Drawing.Color.Empty
        Me.lblHeroS.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblHeroS.Location = New System.Drawing.Point(209, 66)
        Me.lblHeroS.Name = "lblHeroS"
        Me.lblHeroS.OutlineColor = System.Drawing.Color.Empty
        Me.lblHeroS.ShadowColor = System.Drawing.Color.Empty
        Me.lblHeroS.Size = New System.Drawing.Size(514, 21)
        Me.lblHeroS.TabIndex = 2
        Me.lblHeroS.Text = "We found 6.8 GB of files that can be safely removed."
        Me.lblHeroS.TextGradientColor = System.Drawing.Color.Empty
        Me.lblHeroS.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblHeroS.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblHeroS.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblHeroS.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hp0
        '
        Me.hp0.AnimationColor = System.Drawing.Color.Empty
        Me.hp0.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.hp0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.hp0.BorderRadius = 13
        Me.hp0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hp0.DisabledForeColor = System.Drawing.Color.Empty
        Me.hp0.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.hp0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.hp0.GlowColor = System.Drawing.Color.Empty
        Me.hp0.HighlightColor = System.Drawing.Color.Empty
        Me.hp0.LineColor = System.Drawing.Color.Empty
        Me.hp0.LineGradientColor = System.Drawing.Color.Empty
        Me.hp0.LinkHoverColor = System.Drawing.Color.Empty
        Me.hp0.Location = New System.Drawing.Point(209, 101)
        Me.hp0.Name = "hp0"
        Me.hp0.OutlineColor = System.Drawing.Color.Empty
        Me.hp0.ShadowColor = System.Drawing.Color.Empty
        Me.hp0.Size = New System.Drawing.Size(94, 23)
        Me.hp0.TabIndex = 3
        Me.hp0.Text = "Junk files  OK"
        Me.hp0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.hp0.TextGradientColor = System.Drawing.Color.Empty
        Me.hp0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hp0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hp0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hp0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hp1
        '
        Me.hp1.AnimationColor = System.Drawing.Color.Empty
        Me.hp1.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(19, Byte), Integer))
        Me.hp1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.hp1.BorderRadius = 13
        Me.hp1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hp1.DisabledForeColor = System.Drawing.Color.Empty
        Me.hp1.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.hp1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.hp1.GlowColor = System.Drawing.Color.Empty
        Me.hp1.HighlightColor = System.Drawing.Color.Empty
        Me.hp1.LineColor = System.Drawing.Color.Empty
        Me.hp1.LineGradientColor = System.Drawing.Color.Empty
        Me.hp1.LinkHoverColor = System.Drawing.Color.Empty
        Me.hp1.Location = New System.Drawing.Point(310, 101)
        Me.hp1.Name = "hp1"
        Me.hp1.OutlineColor = System.Drawing.Color.Empty
        Me.hp1.ShadowColor = System.Drawing.Color.Empty
        Me.hp1.Size = New System.Drawing.Size(94, 23)
        Me.hp1.TabIndex = 4
        Me.hp1.Text = "Privacy  Check"
        Me.hp1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.hp1.TextGradientColor = System.Drawing.Color.Empty
        Me.hp1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hp1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hp1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hp1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hp2
        '
        Me.hp2.AnimationColor = System.Drawing.Color.Empty
        Me.hp2.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(19, Byte), Integer))
        Me.hp2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.hp2.BorderRadius = 13
        Me.hp2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hp2.DisabledForeColor = System.Drawing.Color.Empty
        Me.hp2.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.hp2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.hp2.GlowColor = System.Drawing.Color.Empty
        Me.hp2.HighlightColor = System.Drawing.Color.Empty
        Me.hp2.LineColor = System.Drawing.Color.Empty
        Me.hp2.LineGradientColor = System.Drawing.Color.Empty
        Me.hp2.LinkHoverColor = System.Drawing.Color.Empty
        Me.hp2.Location = New System.Drawing.Point(411, 101)
        Me.hp2.Name = "hp2"
        Me.hp2.OutlineColor = System.Drawing.Color.Empty
        Me.hp2.ShadowColor = System.Drawing.Color.Empty
        Me.hp2.Size = New System.Drawing.Size(94, 23)
        Me.hp2.TabIndex = 5
        Me.hp2.Text = "Startup  Check"
        Me.hp2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.hp2.TextGradientColor = System.Drawing.Color.Empty
        Me.hp2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hp2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hp2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hp2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hp3
        '
        Me.hp3.AnimationColor = System.Drawing.Color.Empty
        Me.hp3.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.hp3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.hp3.BorderRadius = 13
        Me.hp3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hp3.DisabledForeColor = System.Drawing.Color.Empty
        Me.hp3.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.hp3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.hp3.GlowColor = System.Drawing.Color.Empty
        Me.hp3.HighlightColor = System.Drawing.Color.Empty
        Me.hp3.LineColor = System.Drawing.Color.Empty
        Me.hp3.LineGradientColor = System.Drawing.Color.Empty
        Me.hp3.LinkHoverColor = System.Drawing.Color.Empty
        Me.hp3.Location = New System.Drawing.Point(513, 101)
        Me.hp3.Name = "hp3"
        Me.hp3.OutlineColor = System.Drawing.Color.Empty
        Me.hp3.ShadowColor = System.Drawing.Color.Empty
        Me.hp3.Size = New System.Drawing.Size(94, 23)
        Me.hp3.TabIndex = 6
        Me.hp3.Text = "Registry  OK"
        Me.hp3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.hp3.TextGradientColor = System.Drawing.Color.Empty
        Me.hp3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hp3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hp3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hp3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnAnalyze
        '
        Me.btnAnalyze.BackColor = System.Drawing.Color.Transparent
        Me.btnAnalyze.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnAnalyze.BorderRadius = 16
        Me.btnAnalyze.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnAnalyze.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnAnalyze.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnAnalyze.FillColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.btnAnalyze.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.btnAnalyze.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.btnAnalyze.ForeColor = System.Drawing.Color.White
        Me.btnAnalyze.HoverColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.btnAnalyze.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.btnAnalyze.HoverTextColor = System.Drawing.Color.Empty
        Me.btnAnalyze.Location = New System.Drawing.Point(209, 142)
        Me.btnAnalyze.Name = "btnAnalyze"
        Me.btnAnalyze.PressedColor = System.Drawing.Color.FromArgb(CType(CType(180, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.btnAnalyze.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.btnAnalyze.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnAnalyze.Size = New System.Drawing.Size(197, 47)
        Me.btnAnalyze.TabIndex = 7
        Me.btnAnalyze.Text = "Analyze now"
        Me.btnAnalyze.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnAnalyze.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnAnalyze.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnAnalyze.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnRunNow
        '
        Me.btnRunNow.BackColor = System.Drawing.Color.Transparent
        Me.btnRunNow.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnRunNow.BorderRadius = 16
        Me.btnRunNow.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnRunNow.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnRunNow.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnRunNow.FillColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.btnRunNow.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.btnRunNow.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Bold)
        Me.btnRunNow.ForeColor = System.Drawing.Color.White
        Me.btnRunNow.HoverColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(88, Byte), Integer))
        Me.btnRunNow.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.btnRunNow.HoverTextColor = System.Drawing.Color.Empty
        Me.btnRunNow.Location = New System.Drawing.Point(417, 142)
        Me.btnRunNow.Name = "btnRunNow"
        Me.btnRunNow.PressedColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.btnRunNow.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.btnRunNow.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnRunNow.Size = New System.Drawing.Size(137, 47)
        Me.btnRunNow.TabIndex = 8
        Me.btnRunNow.Text = "Quick clean"
        Me.btnRunNow.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnRunNow.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnRunNow.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnRunNow.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblLast
        '
        Me.lblLast.AnimationColor = System.Drawing.Color.Empty
        Me.lblLast.BackGradientColor = System.Drawing.Color.Empty
        Me.lblLast.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblLast.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblLast.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblLast.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblLast.ForeColor = System.Drawing.Color.FromArgb(CType(CType(158, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(156, Byte), Integer))
        Me.lblLast.GlowColor = System.Drawing.Color.Empty
        Me.lblLast.HighlightColor = System.Drawing.Color.Empty
        Me.lblLast.LineColor = System.Drawing.Color.Empty
        Me.lblLast.LineGradientColor = System.Drawing.Color.Empty
        Me.lblLast.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblLast.Location = New System.Drawing.Point(574, 142)
        Me.lblLast.Name = "lblLast"
        Me.lblLast.OutlineColor = System.Drawing.Color.Empty
        Me.lblLast.ShadowColor = System.Drawing.Color.Empty
        Me.lblLast.Size = New System.Drawing.Size(274, 23)
        Me.lblLast.TabIndex = 9
        Me.lblLast.Text = "Last scan: today at 09:14"
        Me.lblLast.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblLast.TextGradientColor = System.Drawing.Color.Empty
        Me.lblLast.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblLast.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblLast.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblLast.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblNext
        '
        Me.lblNext.AnimationColor = System.Drawing.Color.Empty
        Me.lblNext.BackGradientColor = System.Drawing.Color.Empty
        Me.lblNext.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblNext.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblNext.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblNext.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblNext.ForeColor = System.Drawing.Color.FromArgb(CType(CType(158, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(156, Byte), Integer))
        Me.lblNext.GlowColor = System.Drawing.Color.Empty
        Me.lblNext.HighlightColor = System.Drawing.Color.Empty
        Me.lblNext.LineColor = System.Drawing.Color.Empty
        Me.lblNext.LineGradientColor = System.Drawing.Color.Empty
        Me.lblNext.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblNext.Location = New System.Drawing.Point(574, 165)
        Me.lblNext.Name = "lblNext"
        Me.lblNext.OutlineColor = System.Drawing.Color.Empty
        Me.lblNext.ShadowColor = System.Drawing.Color.Empty
        Me.lblNext.Size = New System.Drawing.Size(274, 23)
        Me.lblNext.TabIndex = 10
        Me.lblNext.Text = "Next scheduled scan: tomorrow 09:00"
        Me.lblNext.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblNext.TextGradientColor = System.Drawing.Color.Empty
        Me.lblNext.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblNext.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblNext.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblNext.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tbSchedule
        '
        Me.tbSchedule.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tbSchedule.Checked = True
        Me.tbSchedule.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tbSchedule.GlowColor = System.Drawing.Color.Empty
        Me.tbSchedule.LabelColor = System.Drawing.Color.Empty
        Me.tbSchedule.Location = New System.Drawing.Point(797, 69)
        Me.tbSchedule.Name = "tbSchedule"
        Me.tbSchedule.Size = New System.Drawing.Size(51, 23)
        Me.tbSchedule.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.tbSchedule.SwitchWidth = 50
        Me.tbSchedule.TabIndex = 11
        Me.tbSchedule.TextColor = System.Drawing.Color.White
        Me.tbSchedule.ThumbColorOff = System.Drawing.Color.White
        Me.tbSchedule.ThumbColorOn = System.Drawing.Color.Empty
        Me.tbSchedule.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tbSchedule.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tbSchedule.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tbSchedule.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tbSchedule.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer))
        Me.tbSchedule.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        '
        'lblSched
        '
        Me.lblSched.AnimationColor = System.Drawing.Color.Empty
        Me.lblSched.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSched.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSched.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSched.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSched.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblSched.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.lblSched.GlowColor = System.Drawing.Color.Empty
        Me.lblSched.HighlightColor = System.Drawing.Color.Empty
        Me.lblSched.LineColor = System.Drawing.Color.Empty
        Me.lblSched.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSched.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSched.Location = New System.Drawing.Point(591, 69)
        Me.lblSched.Name = "lblSched"
        Me.lblSched.OutlineColor = System.Drawing.Color.Empty
        Me.lblSched.ShadowColor = System.Drawing.Color.Empty
        Me.lblSched.Size = New System.Drawing.Size(197, 23)
        Me.lblSched.TabIndex = 12
        Me.lblSched.Text = "Auto scan weekly"
        Me.lblSched.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblSched.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSched.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSched.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSched.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSched.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st0
        '
        Me.st0.BackColor = System.Drawing.Color.Transparent
        Me.st0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.st0.BorderGradientColor = System.Drawing.Color.Empty
        Me.st0.BorderRadius = 18
        Me.st0.Controls.Add(Me.stT0)
        Me.st0.Controls.Add(Me.stV0)
        Me.st0.Controls.Add(Me.stR0)
        Me.st0.Controls.Add(Me.stH0)
        Me.st0.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.st0.FillGradientColor = System.Drawing.Color.Empty
        Me.st0.HoverBorderColor = System.Drawing.Color.Empty
        Me.st0.HoverFillColor = System.Drawing.Color.Empty
        Me.st0.Location = New System.Drawing.Point(202, 241)
        Me.st0.Name = "st0"
        Me.st0.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.st0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.st0.Size = New System.Drawing.Size(209, 104)
        Me.st0.TabIndex = 2
        '
        'stT0
        '
        Me.stT0.AnimationColor = System.Drawing.Color.Empty
        Me.stT0.BackGradientColor = System.Drawing.Color.Empty
        Me.stT0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.stT0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stT0.DisabledForeColor = System.Drawing.Color.Empty
        Me.stT0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.stT0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(158, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(156, Byte), Integer))
        Me.stT0.GlowColor = System.Drawing.Color.Empty
        Me.stT0.HighlightColor = System.Drawing.Color.Empty
        Me.stT0.LineColor = System.Drawing.Color.Empty
        Me.stT0.LineGradientColor = System.Drawing.Color.Empty
        Me.stT0.LinkHoverColor = System.Drawing.Color.Empty
        Me.stT0.Location = New System.Drawing.Point(15, 10)
        Me.stT0.Name = "stT0"
        Me.stT0.OutlineColor = System.Drawing.Color.Empty
        Me.stT0.ShadowColor = System.Drawing.Color.Empty
        Me.stT0.Size = New System.Drawing.Size(120, 17)
        Me.stT0.TabIndex = 0
        Me.stT0.Text = "Junk files"
        Me.stT0.TextGradientColor = System.Drawing.Color.Empty
        Me.stT0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stT0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stT0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stT0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'stV0
        '
        Me.stV0.AnimationColor = System.Drawing.Color.Empty
        Me.stV0.BackGradientColor = System.Drawing.Color.Empty
        Me.stV0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.stV0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stV0.DisabledForeColor = System.Drawing.Color.Empty
        Me.stV0.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.stV0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.stV0.GlowColor = System.Drawing.Color.Empty
        Me.stV0.HighlightColor = System.Drawing.Color.Empty
        Me.stV0.LineColor = System.Drawing.Color.Empty
        Me.stV0.LineGradientColor = System.Drawing.Color.Empty
        Me.stV0.LinkHoverColor = System.Drawing.Color.Empty
        Me.stV0.Location = New System.Drawing.Point(15, 29)
        Me.stV0.Name = "stV0"
        Me.stV0.OutlineColor = System.Drawing.Color.Empty
        Me.stV0.ShadowColor = System.Drawing.Color.Empty
        Me.stV0.Size = New System.Drawing.Size(111, 35)
        Me.stV0.TabIndex = 1
        Me.stV0.Text = "4.2 GB"
        Me.stV0.TextGradientColor = System.Drawing.Color.Empty
        Me.stV0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stV0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stV0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stV0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'stR0
        '
        Me.stR0.BackColor = System.Drawing.Color.Transparent
        Me.stR0.BarColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.stR0.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.stR0.BufferColor = System.Drawing.Color.Empty
        Me.stR0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stR0.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.stR0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.stR0.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.stR0.InnerColor = System.Drawing.Color.Empty
        Me.stR0.Location = New System.Drawing.Point(139, 14)
        Me.stR0.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.stR0.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.stR0.Name = "stR0"
        Me.stR0.Size = New System.Drawing.Size(55, 55)
        Me.stR0.SubTextColor = System.Drawing.Color.Empty
        Me.stR0.TabIndex = 2
        Me.stR0.Thickness = 6
        Me.stR0.TickColor = System.Drawing.Color.Empty
        Me.stR0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stR0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stR0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stR0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.stR0.TrackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.stR0.Value = 78.0!
        '
        'stH0
        '
        Me.stH0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stH0.ColorHover = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.stH0.ColorNone = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(124, Byte), Integer))
        Me.stH0.CornerRadius = 9
        Me.stH0.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.stH0.FillHoverColor = System.Drawing.Color.Empty
        Me.stH0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.stH0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.stH0.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.stH0.Location = New System.Drawing.Point(14, 69)
        Me.stH0.Name = "stH0"
        Me.stH0.Size = New System.Drawing.Size(89, 26)
        Me.stH0.TabIndex = 3
        Me.stH0.Text = "Review"
        Me.stH0.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.stH0.TextHoverColor = System.Drawing.Color.Empty
        Me.stH0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stH0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stH0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stH0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st1
        '
        Me.st1.BackColor = System.Drawing.Color.Transparent
        Me.st1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.st1.BorderGradientColor = System.Drawing.Color.Empty
        Me.st1.BorderRadius = 18
        Me.st1.Controls.Add(Me.stT1)
        Me.st1.Controls.Add(Me.stV1)
        Me.st1.Controls.Add(Me.stR1)
        Me.st1.Controls.Add(Me.stH1)
        Me.st1.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.st1.FillGradientColor = System.Drawing.Color.Empty
        Me.st1.HoverBorderColor = System.Drawing.Color.Empty
        Me.st1.HoverFillColor = System.Drawing.Color.Empty
        Me.st1.Location = New System.Drawing.Point(426, 241)
        Me.st1.Name = "st1"
        Me.st1.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.st1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.st1.Size = New System.Drawing.Size(209, 104)
        Me.st1.TabIndex = 3
        '
        'stT1
        '
        Me.stT1.AnimationColor = System.Drawing.Color.Empty
        Me.stT1.BackGradientColor = System.Drawing.Color.Empty
        Me.stT1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.stT1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stT1.DisabledForeColor = System.Drawing.Color.Empty
        Me.stT1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.stT1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(158, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(156, Byte), Integer))
        Me.stT1.GlowColor = System.Drawing.Color.Empty
        Me.stT1.HighlightColor = System.Drawing.Color.Empty
        Me.stT1.LineColor = System.Drawing.Color.Empty
        Me.stT1.LineGradientColor = System.Drawing.Color.Empty
        Me.stT1.LinkHoverColor = System.Drawing.Color.Empty
        Me.stT1.Location = New System.Drawing.Point(15, 10)
        Me.stT1.Name = "stT1"
        Me.stT1.OutlineColor = System.Drawing.Color.Empty
        Me.stT1.ShadowColor = System.Drawing.Color.Empty
        Me.stT1.Size = New System.Drawing.Size(120, 17)
        Me.stT1.TabIndex = 0
        Me.stT1.Text = "Privacy items"
        Me.stT1.TextGradientColor = System.Drawing.Color.Empty
        Me.stT1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stT1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stT1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stT1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'stV1
        '
        Me.stV1.AnimationColor = System.Drawing.Color.Empty
        Me.stV1.BackGradientColor = System.Drawing.Color.Empty
        Me.stV1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.stV1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stV1.DisabledForeColor = System.Drawing.Color.Empty
        Me.stV1.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.stV1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.stV1.GlowColor = System.Drawing.Color.Empty
        Me.stV1.HighlightColor = System.Drawing.Color.Empty
        Me.stV1.LineColor = System.Drawing.Color.Empty
        Me.stV1.LineGradientColor = System.Drawing.Color.Empty
        Me.stV1.LinkHoverColor = System.Drawing.Color.Empty
        Me.stV1.Location = New System.Drawing.Point(15, 29)
        Me.stV1.Name = "stV1"
        Me.stV1.OutlineColor = System.Drawing.Color.Empty
        Me.stV1.ShadowColor = System.Drawing.Color.Empty
        Me.stV1.Size = New System.Drawing.Size(111, 35)
        Me.stV1.TabIndex = 1
        Me.stV1.Text = "1,284"
        Me.stV1.TextGradientColor = System.Drawing.Color.Empty
        Me.stV1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stV1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stV1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stV1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'stR1
        '
        Me.stR1.BackColor = System.Drawing.Color.Transparent
        Me.stR1.BarColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.stR1.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.stR1.BufferColor = System.Drawing.Color.Empty
        Me.stR1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stR1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.stR1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.stR1.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.stR1.InnerColor = System.Drawing.Color.Empty
        Me.stR1.Location = New System.Drawing.Point(139, 14)
        Me.stR1.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.stR1.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.stR1.Name = "stR1"
        Me.stR1.Size = New System.Drawing.Size(55, 55)
        Me.stR1.SubTextColor = System.Drawing.Color.Empty
        Me.stR1.TabIndex = 2
        Me.stR1.Thickness = 6
        Me.stR1.TickColor = System.Drawing.Color.Empty
        Me.stR1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stR1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stR1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stR1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.stR1.TrackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.stR1.Value = 46.0!
        '
        'stH1
        '
        Me.stH1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stH1.ColorHover = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.stH1.ColorNone = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(124, Byte), Integer))
        Me.stH1.CornerRadius = 9
        Me.stH1.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.stH1.FillHoverColor = System.Drawing.Color.Empty
        Me.stH1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.stH1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.stH1.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.stH1.Location = New System.Drawing.Point(14, 69)
        Me.stH1.Name = "stH1"
        Me.stH1.Size = New System.Drawing.Size(89, 26)
        Me.stH1.TabIndex = 3
        Me.stH1.Text = "Review"
        Me.stH1.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.stH1.TextHoverColor = System.Drawing.Color.Empty
        Me.stH1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stH1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stH1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stH1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st2
        '
        Me.st2.BackColor = System.Drawing.Color.Transparent
        Me.st2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.st2.BorderGradientColor = System.Drawing.Color.Empty
        Me.st2.BorderRadius = 18
        Me.st2.Controls.Add(Me.stT2)
        Me.st2.Controls.Add(Me.stV2)
        Me.st2.Controls.Add(Me.stR2)
        Me.st2.Controls.Add(Me.stH2)
        Me.st2.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.st2.FillGradientColor = System.Drawing.Color.Empty
        Me.st2.HoverBorderColor = System.Drawing.Color.Empty
        Me.st2.HoverFillColor = System.Drawing.Color.Empty
        Me.st2.Location = New System.Drawing.Point(650, 241)
        Me.st2.Name = "st2"
        Me.st2.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.st2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.st2.Size = New System.Drawing.Size(209, 104)
        Me.st2.TabIndex = 4
        '
        'stT2
        '
        Me.stT2.AnimationColor = System.Drawing.Color.Empty
        Me.stT2.BackGradientColor = System.Drawing.Color.Empty
        Me.stT2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.stT2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stT2.DisabledForeColor = System.Drawing.Color.Empty
        Me.stT2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.stT2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(158, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(156, Byte), Integer))
        Me.stT2.GlowColor = System.Drawing.Color.Empty
        Me.stT2.HighlightColor = System.Drawing.Color.Empty
        Me.stT2.LineColor = System.Drawing.Color.Empty
        Me.stT2.LineGradientColor = System.Drawing.Color.Empty
        Me.stT2.LinkHoverColor = System.Drawing.Color.Empty
        Me.stT2.Location = New System.Drawing.Point(15, 10)
        Me.stT2.Name = "stT2"
        Me.stT2.OutlineColor = System.Drawing.Color.Empty
        Me.stT2.ShadowColor = System.Drawing.Color.Empty
        Me.stT2.Size = New System.Drawing.Size(120, 17)
        Me.stT2.TabIndex = 0
        Me.stT2.Text = "Startup apps"
        Me.stT2.TextGradientColor = System.Drawing.Color.Empty
        Me.stT2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stT2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stT2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stT2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'stV2
        '
        Me.stV2.AnimationColor = System.Drawing.Color.Empty
        Me.stV2.BackGradientColor = System.Drawing.Color.Empty
        Me.stV2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.stV2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stV2.DisabledForeColor = System.Drawing.Color.Empty
        Me.stV2.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.stV2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.stV2.GlowColor = System.Drawing.Color.Empty
        Me.stV2.HighlightColor = System.Drawing.Color.Empty
        Me.stV2.LineColor = System.Drawing.Color.Empty
        Me.stV2.LineGradientColor = System.Drawing.Color.Empty
        Me.stV2.LinkHoverColor = System.Drawing.Color.Empty
        Me.stV2.Location = New System.Drawing.Point(15, 29)
        Me.stV2.Name = "stV2"
        Me.stV2.OutlineColor = System.Drawing.Color.Empty
        Me.stV2.ShadowColor = System.Drawing.Color.Empty
        Me.stV2.Size = New System.Drawing.Size(111, 35)
        Me.stV2.TabIndex = 1
        Me.stV2.Text = "12"
        Me.stV2.TextGradientColor = System.Drawing.Color.Empty
        Me.stV2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stV2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stV2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stV2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'stR2
        '
        Me.stR2.BackColor = System.Drawing.Color.Transparent
        Me.stR2.BarColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.stR2.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.stR2.BufferColor = System.Drawing.Color.Empty
        Me.stR2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stR2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.stR2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.stR2.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.stR2.InnerColor = System.Drawing.Color.Empty
        Me.stR2.Location = New System.Drawing.Point(139, 14)
        Me.stR2.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.stR2.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.stR2.Name = "stR2"
        Me.stR2.Size = New System.Drawing.Size(55, 55)
        Me.stR2.SubTextColor = System.Drawing.Color.Empty
        Me.stR2.TabIndex = 2
        Me.stR2.Thickness = 6
        Me.stR2.TickColor = System.Drawing.Color.Empty
        Me.stR2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stR2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stR2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stR2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.stR2.TrackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.stR2.Value = 60.0!
        '
        'stH2
        '
        Me.stH2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stH2.ColorHover = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.stH2.ColorNone = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(124, Byte), Integer))
        Me.stH2.CornerRadius = 9
        Me.stH2.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.stH2.FillHoverColor = System.Drawing.Color.Empty
        Me.stH2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.stH2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.stH2.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.stH2.Location = New System.Drawing.Point(14, 69)
        Me.stH2.Name = "stH2"
        Me.stH2.Size = New System.Drawing.Size(89, 26)
        Me.stH2.TabIndex = 3
        Me.stH2.Text = "Review"
        Me.stH2.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.stH2.TextHoverColor = System.Drawing.Color.Empty
        Me.stH2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stH2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stH2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stH2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st3
        '
        Me.st3.BackColor = System.Drawing.Color.Transparent
        Me.st3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.st3.BorderGradientColor = System.Drawing.Color.Empty
        Me.st3.BorderRadius = 18
        Me.st3.Controls.Add(Me.stT3)
        Me.st3.Controls.Add(Me.stV3)
        Me.st3.Controls.Add(Me.stR3)
        Me.st3.Controls.Add(Me.stH3)
        Me.st3.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.st3.FillGradientColor = System.Drawing.Color.Empty
        Me.st3.HoverBorderColor = System.Drawing.Color.Empty
        Me.st3.HoverFillColor = System.Drawing.Color.Empty
        Me.st3.Location = New System.Drawing.Point(873, 241)
        Me.st3.Name = "st3"
        Me.st3.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.st3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.st3.Size = New System.Drawing.Size(209, 104)
        Me.st3.TabIndex = 5
        '
        'stT3
        '
        Me.stT3.AnimationColor = System.Drawing.Color.Empty
        Me.stT3.BackGradientColor = System.Drawing.Color.Empty
        Me.stT3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.stT3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stT3.DisabledForeColor = System.Drawing.Color.Empty
        Me.stT3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.stT3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(158, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(156, Byte), Integer))
        Me.stT3.GlowColor = System.Drawing.Color.Empty
        Me.stT3.HighlightColor = System.Drawing.Color.Empty
        Me.stT3.LineColor = System.Drawing.Color.Empty
        Me.stT3.LineGradientColor = System.Drawing.Color.Empty
        Me.stT3.LinkHoverColor = System.Drawing.Color.Empty
        Me.stT3.Location = New System.Drawing.Point(15, 10)
        Me.stT3.Name = "stT3"
        Me.stT3.OutlineColor = System.Drawing.Color.Empty
        Me.stT3.ShadowColor = System.Drawing.Color.Empty
        Me.stT3.Size = New System.Drawing.Size(120, 17)
        Me.stT3.TabIndex = 0
        Me.stT3.Text = "Registry issues"
        Me.stT3.TextGradientColor = System.Drawing.Color.Empty
        Me.stT3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stT3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stT3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stT3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'stV3
        '
        Me.stV3.AnimationColor = System.Drawing.Color.Empty
        Me.stV3.BackGradientColor = System.Drawing.Color.Empty
        Me.stV3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.stV3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stV3.DisabledForeColor = System.Drawing.Color.Empty
        Me.stV3.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.stV3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.stV3.GlowColor = System.Drawing.Color.Empty
        Me.stV3.HighlightColor = System.Drawing.Color.Empty
        Me.stV3.LineColor = System.Drawing.Color.Empty
        Me.stV3.LineGradientColor = System.Drawing.Color.Empty
        Me.stV3.LinkHoverColor = System.Drawing.Color.Empty
        Me.stV3.Location = New System.Drawing.Point(15, 29)
        Me.stV3.Name = "stV3"
        Me.stV3.OutlineColor = System.Drawing.Color.Empty
        Me.stV3.ShadowColor = System.Drawing.Color.Empty
        Me.stV3.Size = New System.Drawing.Size(111, 35)
        Me.stV3.TabIndex = 1
        Me.stV3.Text = "36"
        Me.stV3.TextGradientColor = System.Drawing.Color.Empty
        Me.stV3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stV3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stV3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stV3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'stR3
        '
        Me.stR3.BackColor = System.Drawing.Color.Transparent
        Me.stR3.BarColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.stR3.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.stR3.BufferColor = System.Drawing.Color.Empty
        Me.stR3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stR3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.stR3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.stR3.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.stR3.InnerColor = System.Drawing.Color.Empty
        Me.stR3.Location = New System.Drawing.Point(139, 14)
        Me.stR3.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.stR3.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.stR3.Name = "stR3"
        Me.stR3.Size = New System.Drawing.Size(55, 55)
        Me.stR3.SubTextColor = System.Drawing.Color.Empty
        Me.stR3.TabIndex = 2
        Me.stR3.Thickness = 6
        Me.stR3.TickColor = System.Drawing.Color.Empty
        Me.stR3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stR3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stR3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stR3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.stR3.TrackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.stR3.Value = 22.0!
        '
        'stH3
        '
        Me.stH3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stH3.ColorHover = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.stH3.ColorNone = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(124, Byte), Integer))
        Me.stH3.CornerRadius = 9
        Me.stH3.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.stH3.FillHoverColor = System.Drawing.Color.Empty
        Me.stH3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.stH3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.stH3.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.stH3.Location = New System.Drawing.Point(14, 69)
        Me.stH3.Name = "stH3"
        Me.stH3.Size = New System.Drawing.Size(89, 26)
        Me.stH3.TabIndex = 3
        Me.stH3.Text = "Review"
        Me.stH3.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.stH3.TextHoverColor = System.Drawing.Color.Empty
        Me.stH3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stH3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stH3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stH3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardClean
        '
        Me.cardClean.BackColor = System.Drawing.Color.Transparent
        Me.cardClean.BorderColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.cardClean.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardClean.BorderRadius = 18
        Me.cardClean.Controls.Add(Me.lblCcT)
        Me.cardClean.Controls.Add(Me.lnkSel)
        Me.cardClean.Controls.Add(Me.sepCc)
        Me.cardClean.Controls.Add(Me.lblCol0)
        Me.cardClean.Controls.Add(Me.cb0_0)
        Me.cardClean.Controls.Add(Me.sz0_0)
        Me.cardClean.Controls.Add(Me.pb0_0)
        Me.cardClean.Controls.Add(Me.cb0_1)
        Me.cardClean.Controls.Add(Me.sz0_1)
        Me.cardClean.Controls.Add(Me.pb0_1)
        Me.cardClean.Controls.Add(Me.cb0_2)
        Me.cardClean.Controls.Add(Me.sz0_2)
        Me.cardClean.Controls.Add(Me.pb0_2)
        Me.cardClean.Controls.Add(Me.cb0_3)
        Me.cardClean.Controls.Add(Me.sz0_3)
        Me.cardClean.Controls.Add(Me.pb0_3)
        Me.cardClean.Controls.Add(Me.cb0_4)
        Me.cardClean.Controls.Add(Me.sz0_4)
        Me.cardClean.Controls.Add(Me.pb0_4)
        Me.cardClean.Controls.Add(Me.lblCol1)
        Me.cardClean.Controls.Add(Me.cb1_0)
        Me.cardClean.Controls.Add(Me.sz1_0)
        Me.cardClean.Controls.Add(Me.pb1_0)
        Me.cardClean.Controls.Add(Me.cb1_1)
        Me.cardClean.Controls.Add(Me.sz1_1)
        Me.cardClean.Controls.Add(Me.pb1_1)
        Me.cardClean.Controls.Add(Me.cb1_2)
        Me.cardClean.Controls.Add(Me.sz1_2)
        Me.cardClean.Controls.Add(Me.pb1_2)
        Me.cardClean.Controls.Add(Me.cb1_3)
        Me.cardClean.Controls.Add(Me.sz1_3)
        Me.cardClean.Controls.Add(Me.pb1_3)
        Me.cardClean.Controls.Add(Me.cb1_4)
        Me.cardClean.Controls.Add(Me.sz1_4)
        Me.cardClean.Controls.Add(Me.pb1_4)
        Me.cardClean.Controls.Add(Me.lblCcN)
        Me.cardClean.Controls.Add(Me.swClose)
        Me.cardClean.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.cardClean.FillGradientColor = System.Drawing.Color.Empty
        Me.cardClean.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardClean.HoverFillColor = System.Drawing.Color.Empty
        Me.cardClean.Location = New System.Drawing.Point(202, 359)
        Me.cardClean.Name = "cardClean"
        Me.cardClean.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardClean.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardClean.Size = New System.Drawing.Size(549, 331)
        Me.cardClean.TabIndex = 6
        '
        'lblCcT
        '
        Me.lblCcT.AnimationColor = System.Drawing.Color.Empty
        Me.lblCcT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblCcT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblCcT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblCcT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblCcT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblCcT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.lblCcT.GlowColor = System.Drawing.Color.Empty
        Me.lblCcT.HighlightColor = System.Drawing.Color.Empty
        Me.lblCcT.LineColor = System.Drawing.Color.Empty
        Me.lblCcT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblCcT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblCcT.Location = New System.Drawing.Point(21, 10)
        Me.lblCcT.Name = "lblCcT"
        Me.lblCcT.OutlineColor = System.Drawing.Color.Empty
        Me.lblCcT.ShadowColor = System.Drawing.Color.Empty
        Me.lblCcT.Size = New System.Drawing.Size(257, 24)
        Me.lblCcT.TabIndex = 0
        Me.lblCcT.Text = "Custom Clean"
        Me.lblCcT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblCcT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblCcT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblCcT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblCcT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lnkSel
        '
        Me.lnkSel.BackColor = System.Drawing.Color.Transparent
        Me.lnkSel.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lnkSel.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lnkSel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lnkSel.LinkColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.lnkSel.LinkDisabledColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.lnkSel.LinkHoverColor = System.Drawing.Color.White
        Me.lnkSel.LinkVisitedColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.lnkSel.Location = New System.Drawing.Point(411, 14)
        Me.lnkSel.Name = "lnkSel"
        Me.lnkSel.Size = New System.Drawing.Size(120, 21)
        Me.lnkSel.TabIndex = 1
        Me.lnkSel.Text = "Select all"
        Me.lnkSel.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lnkSel.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lnkSel.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lnkSel.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lnkSel.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepCc
        '
        Me.sepCc.BackColor = System.Drawing.Color.Transparent
        Me.sepCc.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepCc.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepCc.HoverColor = System.Drawing.Color.Empty
        Me.sepCc.LineColor = System.Drawing.Color.FromArgb(CType(CType(66, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.sepCc.Location = New System.Drawing.Point(19, 42)
        Me.sepCc.Name = "sepCc"
        Me.sepCc.OrnamentColor = System.Drawing.Color.Empty
        Me.sepCc.Size = New System.Drawing.Size(511, 9)
        Me.sepCc.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepCc.TabIndex = 2
        Me.sepCc.TabStop = False
        Me.sepCc.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepCc.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepCc.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepCc.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblCol0
        '
        Me.lblCol0.AnimationColor = System.Drawing.Color.Empty
        Me.lblCol0.BackGradientColor = System.Drawing.Color.Empty
        Me.lblCol0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblCol0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblCol0.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblCol0.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblCol0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(158, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(156, Byte), Integer))
        Me.lblCol0.GlowColor = System.Drawing.Color.Empty
        Me.lblCol0.HighlightColor = System.Drawing.Color.Empty
        Me.lblCol0.LineColor = System.Drawing.Color.Empty
        Me.lblCol0.LineGradientColor = System.Drawing.Color.Empty
        Me.lblCol0.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblCol0.Location = New System.Drawing.Point(21, 50)
        Me.lblCol0.Name = "lblCol0"
        Me.lblCol0.OutlineColor = System.Drawing.Color.Empty
        Me.lblCol0.ShadowColor = System.Drawing.Color.Empty
        Me.lblCol0.Size = New System.Drawing.Size(171, 17)
        Me.lblCol0.TabIndex = 3
        Me.lblCol0.Text = "WINDOWS"
        Me.lblCol0.TextGradientColor = System.Drawing.Color.Empty
        Me.lblCol0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblCol0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblCol0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblCol0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cb0_0
        '
        Me.cb0_0.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton
        Me.cb0_0.BackColor = System.Drawing.Color.Transparent
        Me.cb0_0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.cb0_0.BoxBackColor = System.Drawing.Color.White
        Me.cb0_0.Checked = True
        Me.cb0_0.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.cb0_0.CheckMarkColor = System.Drawing.Color.White
        Me.cb0_0.CheckState = System.Windows.Forms.CheckState.Checked
        Me.cb0_0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cb0_0.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.cb0_0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.cb0_0.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cb0_0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.cb0_0.HoverBorderColor = System.Drawing.Color.Empty
        Me.cb0_0.Location = New System.Drawing.Point(19, 73)
        Me.cb0_0.Name = "cb0_0"
        Me.cb0_0.Size = New System.Drawing.Size(154, 23)
        Me.cb0_0.TabIndex = 4
        Me.cb0_0.Text = "Temporary files"
        Me.cb0_0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cb0_0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cb0_0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cb0_0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sz0_0
        '
        Me.sz0_0.AnimationColor = System.Drawing.Color.Empty
        Me.sz0_0.BackGradientColor = System.Drawing.Color.Empty
        Me.sz0_0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sz0_0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sz0_0.DisabledForeColor = System.Drawing.Color.Empty
        Me.sz0_0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sz0_0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.sz0_0.GlowColor = System.Drawing.Color.Empty
        Me.sz0_0.HighlightColor = System.Drawing.Color.Empty
        Me.sz0_0.LineColor = System.Drawing.Color.Empty
        Me.sz0_0.LineGradientColor = System.Drawing.Color.Empty
        Me.sz0_0.LinkHoverColor = System.Drawing.Color.Empty
        Me.sz0_0.Location = New System.Drawing.Point(187, 73)
        Me.sz0_0.Name = "sz0_0"
        Me.sz0_0.OutlineColor = System.Drawing.Color.Empty
        Me.sz0_0.ShadowColor = System.Drawing.Color.Empty
        Me.sz0_0.Size = New System.Drawing.Size(72, 23)
        Me.sz0_0.TabIndex = 5
        Me.sz0_0.Text = "1.8 GB"
        Me.sz0_0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.sz0_0.TextGradientColor = System.Drawing.Color.Empty
        Me.sz0_0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sz0_0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sz0_0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sz0_0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pb0_0
        '
        Me.pb0_0.BackColor = System.Drawing.Color.Transparent
        Me.pb0_0.BarColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.pb0_0.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.pb0_0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb0_0.BorderRadius = 3
        Me.pb0_0.BufferColor = System.Drawing.Color.Empty
        Me.pb0_0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb0_0.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb0_0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb0_0.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb0_0.Location = New System.Drawing.Point(22, 99)
        Me.pb0_0.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb0_0.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb0_0.Name = "pb0_0"
        Me.pb0_0.Size = New System.Drawing.Size(237, 5)
        Me.pb0_0.TabIndex = 6
        Me.pb0_0.TextColorOnBar = System.Drawing.Color.White
        Me.pb0_0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb0_0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb0_0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb0_0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb0_0.TrackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.pb0_0.Value = 90.0!
        '
        'cb0_1
        '
        Me.cb0_1.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton
        Me.cb0_1.BackColor = System.Drawing.Color.Transparent
        Me.cb0_1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.cb0_1.BoxBackColor = System.Drawing.Color.White
        Me.cb0_1.Checked = True
        Me.cb0_1.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.cb0_1.CheckMarkColor = System.Drawing.Color.White
        Me.cb0_1.CheckState = System.Windows.Forms.CheckState.Checked
        Me.cb0_1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cb0_1.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.cb0_1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.cb0_1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cb0_1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.cb0_1.HoverBorderColor = System.Drawing.Color.Empty
        Me.cb0_1.Location = New System.Drawing.Point(19, 120)
        Me.cb0_1.Name = "cb0_1"
        Me.cb0_1.Size = New System.Drawing.Size(154, 23)
        Me.cb0_1.TabIndex = 7
        Me.cb0_1.Text = "Recycle Bin"
        Me.cb0_1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cb0_1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cb0_1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cb0_1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sz0_1
        '
        Me.sz0_1.AnimationColor = System.Drawing.Color.Empty
        Me.sz0_1.BackGradientColor = System.Drawing.Color.Empty
        Me.sz0_1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sz0_1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sz0_1.DisabledForeColor = System.Drawing.Color.Empty
        Me.sz0_1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sz0_1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.sz0_1.GlowColor = System.Drawing.Color.Empty
        Me.sz0_1.HighlightColor = System.Drawing.Color.Empty
        Me.sz0_1.LineColor = System.Drawing.Color.Empty
        Me.sz0_1.LineGradientColor = System.Drawing.Color.Empty
        Me.sz0_1.LinkHoverColor = System.Drawing.Color.Empty
        Me.sz0_1.Location = New System.Drawing.Point(187, 120)
        Me.sz0_1.Name = "sz0_1"
        Me.sz0_1.OutlineColor = System.Drawing.Color.Empty
        Me.sz0_1.ShadowColor = System.Drawing.Color.Empty
        Me.sz0_1.Size = New System.Drawing.Size(72, 23)
        Me.sz0_1.TabIndex = 8
        Me.sz0_1.Text = "640 MB"
        Me.sz0_1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.sz0_1.TextGradientColor = System.Drawing.Color.Empty
        Me.sz0_1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sz0_1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sz0_1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sz0_1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pb0_1
        '
        Me.pb0_1.BackColor = System.Drawing.Color.Transparent
        Me.pb0_1.BarColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.pb0_1.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.pb0_1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb0_1.BorderRadius = 3
        Me.pb0_1.BufferColor = System.Drawing.Color.Empty
        Me.pb0_1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb0_1.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb0_1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb0_1.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb0_1.Location = New System.Drawing.Point(22, 146)
        Me.pb0_1.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb0_1.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb0_1.Name = "pb0_1"
        Me.pb0_1.Size = New System.Drawing.Size(237, 5)
        Me.pb0_1.TabIndex = 9
        Me.pb0_1.TextColorOnBar = System.Drawing.Color.White
        Me.pb0_1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb0_1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb0_1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb0_1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb0_1.TrackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.pb0_1.Value = 60.0!
        '
        'cb0_2
        '
        Me.cb0_2.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton
        Me.cb0_2.BackColor = System.Drawing.Color.Transparent
        Me.cb0_2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.cb0_2.BoxBackColor = System.Drawing.Color.White
        Me.cb0_2.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.cb0_2.CheckMarkColor = System.Drawing.Color.White
        Me.cb0_2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cb0_2.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.cb0_2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.cb0_2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cb0_2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.cb0_2.HoverBorderColor = System.Drawing.Color.Empty
        Me.cb0_2.Location = New System.Drawing.Point(19, 166)
        Me.cb0_2.Name = "cb0_2"
        Me.cb0_2.Size = New System.Drawing.Size(154, 23)
        Me.cb0_2.TabIndex = 10
        Me.cb0_2.Text = "Recent documents"
        Me.cb0_2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cb0_2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cb0_2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cb0_2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sz0_2
        '
        Me.sz0_2.AnimationColor = System.Drawing.Color.Empty
        Me.sz0_2.BackGradientColor = System.Drawing.Color.Empty
        Me.sz0_2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sz0_2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sz0_2.DisabledForeColor = System.Drawing.Color.Empty
        Me.sz0_2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sz0_2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.sz0_2.GlowColor = System.Drawing.Color.Empty
        Me.sz0_2.HighlightColor = System.Drawing.Color.Empty
        Me.sz0_2.LineColor = System.Drawing.Color.Empty
        Me.sz0_2.LineGradientColor = System.Drawing.Color.Empty
        Me.sz0_2.LinkHoverColor = System.Drawing.Color.Empty
        Me.sz0_2.Location = New System.Drawing.Point(187, 166)
        Me.sz0_2.Name = "sz0_2"
        Me.sz0_2.OutlineColor = System.Drawing.Color.Empty
        Me.sz0_2.ShadowColor = System.Drawing.Color.Empty
        Me.sz0_2.Size = New System.Drawing.Size(72, 23)
        Me.sz0_2.TabIndex = 11
        Me.sz0_2.Text = "12 MB"
        Me.sz0_2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.sz0_2.TextGradientColor = System.Drawing.Color.Empty
        Me.sz0_2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sz0_2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sz0_2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sz0_2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pb0_2
        '
        Me.pb0_2.BackColor = System.Drawing.Color.Transparent
        Me.pb0_2.BarColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.pb0_2.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.pb0_2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb0_2.BorderRadius = 3
        Me.pb0_2.BufferColor = System.Drawing.Color.Empty
        Me.pb0_2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb0_2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb0_2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb0_2.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb0_2.Location = New System.Drawing.Point(22, 192)
        Me.pb0_2.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb0_2.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb0_2.Name = "pb0_2"
        Me.pb0_2.Size = New System.Drawing.Size(237, 5)
        Me.pb0_2.TabIndex = 12
        Me.pb0_2.TextColorOnBar = System.Drawing.Color.White
        Me.pb0_2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb0_2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb0_2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb0_2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb0_2.TrackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.pb0_2.Value = 8.0!
        '
        'cb0_3
        '
        Me.cb0_3.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton
        Me.cb0_3.BackColor = System.Drawing.Color.Transparent
        Me.cb0_3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.cb0_3.BoxBackColor = System.Drawing.Color.White
        Me.cb0_3.Checked = True
        Me.cb0_3.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.cb0_3.CheckMarkColor = System.Drawing.Color.White
        Me.cb0_3.CheckState = System.Windows.Forms.CheckState.Checked
        Me.cb0_3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cb0_3.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.cb0_3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.cb0_3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cb0_3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.cb0_3.HoverBorderColor = System.Drawing.Color.Empty
        Me.cb0_3.Location = New System.Drawing.Point(19, 213)
        Me.cb0_3.Name = "cb0_3"
        Me.cb0_3.Size = New System.Drawing.Size(154, 23)
        Me.cb0_3.TabIndex = 13
        Me.cb0_3.Text = "Memory dumps"
        Me.cb0_3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cb0_3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cb0_3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cb0_3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sz0_3
        '
        Me.sz0_3.AnimationColor = System.Drawing.Color.Empty
        Me.sz0_3.BackGradientColor = System.Drawing.Color.Empty
        Me.sz0_3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sz0_3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sz0_3.DisabledForeColor = System.Drawing.Color.Empty
        Me.sz0_3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sz0_3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.sz0_3.GlowColor = System.Drawing.Color.Empty
        Me.sz0_3.HighlightColor = System.Drawing.Color.Empty
        Me.sz0_3.LineColor = System.Drawing.Color.Empty
        Me.sz0_3.LineGradientColor = System.Drawing.Color.Empty
        Me.sz0_3.LinkHoverColor = System.Drawing.Color.Empty
        Me.sz0_3.Location = New System.Drawing.Point(187, 213)
        Me.sz0_3.Name = "sz0_3"
        Me.sz0_3.OutlineColor = System.Drawing.Color.Empty
        Me.sz0_3.ShadowColor = System.Drawing.Color.Empty
        Me.sz0_3.Size = New System.Drawing.Size(72, 23)
        Me.sz0_3.TabIndex = 14
        Me.sz0_3.Text = "380 MB"
        Me.sz0_3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.sz0_3.TextGradientColor = System.Drawing.Color.Empty
        Me.sz0_3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sz0_3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sz0_3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sz0_3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pb0_3
        '
        Me.pb0_3.BackColor = System.Drawing.Color.Transparent
        Me.pb0_3.BarColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.pb0_3.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.pb0_3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb0_3.BorderRadius = 3
        Me.pb0_3.BufferColor = System.Drawing.Color.Empty
        Me.pb0_3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb0_3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb0_3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb0_3.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb0_3.Location = New System.Drawing.Point(22, 239)
        Me.pb0_3.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb0_3.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb0_3.Name = "pb0_3"
        Me.pb0_3.Size = New System.Drawing.Size(237, 5)
        Me.pb0_3.TabIndex = 15
        Me.pb0_3.TextColorOnBar = System.Drawing.Color.White
        Me.pb0_3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb0_3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb0_3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb0_3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb0_3.TrackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.pb0_3.Value = 34.0!
        '
        'cb0_4
        '
        Me.cb0_4.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton
        Me.cb0_4.BackColor = System.Drawing.Color.Transparent
        Me.cb0_4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.cb0_4.BoxBackColor = System.Drawing.Color.White
        Me.cb0_4.Checked = True
        Me.cb0_4.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.cb0_4.CheckMarkColor = System.Drawing.Color.White
        Me.cb0_4.CheckState = System.Windows.Forms.CheckState.Checked
        Me.cb0_4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cb0_4.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.cb0_4.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.cb0_4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cb0_4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.cb0_4.HoverBorderColor = System.Drawing.Color.Empty
        Me.cb0_4.Location = New System.Drawing.Point(19, 260)
        Me.cb0_4.Name = "cb0_4"
        Me.cb0_4.Size = New System.Drawing.Size(154, 23)
        Me.cb0_4.TabIndex = 16
        Me.cb0_4.Text = "System logs"
        Me.cb0_4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cb0_4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cb0_4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cb0_4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sz0_4
        '
        Me.sz0_4.AnimationColor = System.Drawing.Color.Empty
        Me.sz0_4.BackGradientColor = System.Drawing.Color.Empty
        Me.sz0_4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sz0_4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sz0_4.DisabledForeColor = System.Drawing.Color.Empty
        Me.sz0_4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sz0_4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.sz0_4.GlowColor = System.Drawing.Color.Empty
        Me.sz0_4.HighlightColor = System.Drawing.Color.Empty
        Me.sz0_4.LineColor = System.Drawing.Color.Empty
        Me.sz0_4.LineGradientColor = System.Drawing.Color.Empty
        Me.sz0_4.LinkHoverColor = System.Drawing.Color.Empty
        Me.sz0_4.Location = New System.Drawing.Point(187, 260)
        Me.sz0_4.Name = "sz0_4"
        Me.sz0_4.OutlineColor = System.Drawing.Color.Empty
        Me.sz0_4.ShadowColor = System.Drawing.Color.Empty
        Me.sz0_4.Size = New System.Drawing.Size(72, 23)
        Me.sz0_4.TabIndex = 17
        Me.sz0_4.Text = "96 MB"
        Me.sz0_4.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.sz0_4.TextGradientColor = System.Drawing.Color.Empty
        Me.sz0_4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sz0_4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sz0_4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sz0_4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pb0_4
        '
        Me.pb0_4.BackColor = System.Drawing.Color.Transparent
        Me.pb0_4.BarColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.pb0_4.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.pb0_4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb0_4.BorderRadius = 3
        Me.pb0_4.BufferColor = System.Drawing.Color.Empty
        Me.pb0_4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb0_4.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb0_4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb0_4.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb0_4.Location = New System.Drawing.Point(22, 286)
        Me.pb0_4.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb0_4.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb0_4.Name = "pb0_4"
        Me.pb0_4.Size = New System.Drawing.Size(237, 5)
        Me.pb0_4.TabIndex = 18
        Me.pb0_4.TextColorOnBar = System.Drawing.Color.White
        Me.pb0_4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb0_4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb0_4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb0_4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb0_4.TrackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.pb0_4.Value = 14.0!
        '
        'lblCol1
        '
        Me.lblCol1.AnimationColor = System.Drawing.Color.Empty
        Me.lblCol1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblCol1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblCol1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblCol1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblCol1.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblCol1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(158, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(156, Byte), Integer))
        Me.lblCol1.GlowColor = System.Drawing.Color.Empty
        Me.lblCol1.HighlightColor = System.Drawing.Color.Empty
        Me.lblCol1.LineColor = System.Drawing.Color.Empty
        Me.lblCol1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblCol1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblCol1.Location = New System.Drawing.Point(279, 50)
        Me.lblCol1.Name = "lblCol1"
        Me.lblCol1.OutlineColor = System.Drawing.Color.Empty
        Me.lblCol1.ShadowColor = System.Drawing.Color.Empty
        Me.lblCol1.Size = New System.Drawing.Size(171, 17)
        Me.lblCol1.TabIndex = 19
        Me.lblCol1.Text = "BROWSERS"
        Me.lblCol1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblCol1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblCol1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblCol1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblCol1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cb1_0
        '
        Me.cb1_0.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton
        Me.cb1_0.BackColor = System.Drawing.Color.Transparent
        Me.cb1_0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.cb1_0.BoxBackColor = System.Drawing.Color.White
        Me.cb1_0.Checked = True
        Me.cb1_0.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.cb1_0.CheckMarkColor = System.Drawing.Color.White
        Me.cb1_0.CheckState = System.Windows.Forms.CheckState.Checked
        Me.cb1_0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cb1_0.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.cb1_0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.cb1_0.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cb1_0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.cb1_0.HoverBorderColor = System.Drawing.Color.Empty
        Me.cb1_0.Location = New System.Drawing.Point(278, 73)
        Me.cb1_0.Name = "cb1_0"
        Me.cb1_0.Size = New System.Drawing.Size(154, 23)
        Me.cb1_0.TabIndex = 20
        Me.cb1_0.Text = "Chrome cache"
        Me.cb1_0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cb1_0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cb1_0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cb1_0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sz1_0
        '
        Me.sz1_0.AnimationColor = System.Drawing.Color.Empty
        Me.sz1_0.BackGradientColor = System.Drawing.Color.Empty
        Me.sz1_0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sz1_0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sz1_0.DisabledForeColor = System.Drawing.Color.Empty
        Me.sz1_0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sz1_0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.sz1_0.GlowColor = System.Drawing.Color.Empty
        Me.sz1_0.HighlightColor = System.Drawing.Color.Empty
        Me.sz1_0.LineColor = System.Drawing.Color.Empty
        Me.sz1_0.LineGradientColor = System.Drawing.Color.Empty
        Me.sz1_0.LinkHoverColor = System.Drawing.Color.Empty
        Me.sz1_0.Location = New System.Drawing.Point(446, 73)
        Me.sz1_0.Name = "sz1_0"
        Me.sz1_0.OutlineColor = System.Drawing.Color.Empty
        Me.sz1_0.ShadowColor = System.Drawing.Color.Empty
        Me.sz1_0.Size = New System.Drawing.Size(72, 23)
        Me.sz1_0.TabIndex = 21
        Me.sz1_0.Text = "1.1 GB"
        Me.sz1_0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.sz1_0.TextGradientColor = System.Drawing.Color.Empty
        Me.sz1_0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sz1_0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sz1_0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sz1_0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pb1_0
        '
        Me.pb1_0.BackColor = System.Drawing.Color.Transparent
        Me.pb1_0.BarColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.pb1_0.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.pb1_0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb1_0.BorderRadius = 3
        Me.pb1_0.BufferColor = System.Drawing.Color.Empty
        Me.pb1_0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb1_0.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb1_0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb1_0.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb1_0.Location = New System.Drawing.Point(281, 99)
        Me.pb1_0.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb1_0.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb1_0.Name = "pb1_0"
        Me.pb1_0.Size = New System.Drawing.Size(237, 5)
        Me.pb1_0.TabIndex = 22
        Me.pb1_0.TextColorOnBar = System.Drawing.Color.White
        Me.pb1_0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb1_0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb1_0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb1_0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb1_0.TrackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.pb1_0.Value = 72.0!
        '
        'cb1_1
        '
        Me.cb1_1.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton
        Me.cb1_1.BackColor = System.Drawing.Color.Transparent
        Me.cb1_1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.cb1_1.BoxBackColor = System.Drawing.Color.White
        Me.cb1_1.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.cb1_1.CheckMarkColor = System.Drawing.Color.White
        Me.cb1_1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cb1_1.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.cb1_1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.cb1_1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cb1_1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.cb1_1.HoverBorderColor = System.Drawing.Color.Empty
        Me.cb1_1.Location = New System.Drawing.Point(278, 120)
        Me.cb1_1.Name = "cb1_1"
        Me.cb1_1.Size = New System.Drawing.Size(154, 23)
        Me.cb1_1.TabIndex = 23
        Me.cb1_1.Text = "Chrome cookies"
        Me.cb1_1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cb1_1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cb1_1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cb1_1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sz1_1
        '
        Me.sz1_1.AnimationColor = System.Drawing.Color.Empty
        Me.sz1_1.BackGradientColor = System.Drawing.Color.Empty
        Me.sz1_1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sz1_1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sz1_1.DisabledForeColor = System.Drawing.Color.Empty
        Me.sz1_1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sz1_1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.sz1_1.GlowColor = System.Drawing.Color.Empty
        Me.sz1_1.HighlightColor = System.Drawing.Color.Empty
        Me.sz1_1.LineColor = System.Drawing.Color.Empty
        Me.sz1_1.LineGradientColor = System.Drawing.Color.Empty
        Me.sz1_1.LinkHoverColor = System.Drawing.Color.Empty
        Me.sz1_1.Location = New System.Drawing.Point(446, 120)
        Me.sz1_1.Name = "sz1_1"
        Me.sz1_1.OutlineColor = System.Drawing.Color.Empty
        Me.sz1_1.ShadowColor = System.Drawing.Color.Empty
        Me.sz1_1.Size = New System.Drawing.Size(72, 23)
        Me.sz1_1.TabIndex = 24
        Me.sz1_1.Text = "24 MB"
        Me.sz1_1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.sz1_1.TextGradientColor = System.Drawing.Color.Empty
        Me.sz1_1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sz1_1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sz1_1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sz1_1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pb1_1
        '
        Me.pb1_1.BackColor = System.Drawing.Color.Transparent
        Me.pb1_1.BarColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.pb1_1.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.pb1_1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb1_1.BorderRadius = 3
        Me.pb1_1.BufferColor = System.Drawing.Color.Empty
        Me.pb1_1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb1_1.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb1_1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb1_1.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb1_1.Location = New System.Drawing.Point(281, 146)
        Me.pb1_1.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb1_1.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb1_1.Name = "pb1_1"
        Me.pb1_1.Size = New System.Drawing.Size(237, 5)
        Me.pb1_1.TabIndex = 25
        Me.pb1_1.TextColorOnBar = System.Drawing.Color.White
        Me.pb1_1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb1_1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb1_1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb1_1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb1_1.TrackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.pb1_1.Value = 10.0!
        '
        'cb1_2
        '
        Me.cb1_2.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton
        Me.cb1_2.BackColor = System.Drawing.Color.Transparent
        Me.cb1_2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.cb1_2.BoxBackColor = System.Drawing.Color.White
        Me.cb1_2.Checked = True
        Me.cb1_2.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.cb1_2.CheckMarkColor = System.Drawing.Color.White
        Me.cb1_2.CheckState = System.Windows.Forms.CheckState.Checked
        Me.cb1_2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cb1_2.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.cb1_2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.cb1_2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cb1_2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.cb1_2.HoverBorderColor = System.Drawing.Color.Empty
        Me.cb1_2.Location = New System.Drawing.Point(278, 166)
        Me.cb1_2.Name = "cb1_2"
        Me.cb1_2.Size = New System.Drawing.Size(154, 23)
        Me.cb1_2.TabIndex = 26
        Me.cb1_2.Text = "Edge cache"
        Me.cb1_2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cb1_2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cb1_2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cb1_2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sz1_2
        '
        Me.sz1_2.AnimationColor = System.Drawing.Color.Empty
        Me.sz1_2.BackGradientColor = System.Drawing.Color.Empty
        Me.sz1_2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sz1_2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sz1_2.DisabledForeColor = System.Drawing.Color.Empty
        Me.sz1_2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sz1_2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.sz1_2.GlowColor = System.Drawing.Color.Empty
        Me.sz1_2.HighlightColor = System.Drawing.Color.Empty
        Me.sz1_2.LineColor = System.Drawing.Color.Empty
        Me.sz1_2.LineGradientColor = System.Drawing.Color.Empty
        Me.sz1_2.LinkHoverColor = System.Drawing.Color.Empty
        Me.sz1_2.Location = New System.Drawing.Point(446, 166)
        Me.sz1_2.Name = "sz1_2"
        Me.sz1_2.OutlineColor = System.Drawing.Color.Empty
        Me.sz1_2.ShadowColor = System.Drawing.Color.Empty
        Me.sz1_2.Size = New System.Drawing.Size(72, 23)
        Me.sz1_2.TabIndex = 27
        Me.sz1_2.Text = "460 MB"
        Me.sz1_2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.sz1_2.TextGradientColor = System.Drawing.Color.Empty
        Me.sz1_2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sz1_2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sz1_2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sz1_2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pb1_2
        '
        Me.pb1_2.BackColor = System.Drawing.Color.Transparent
        Me.pb1_2.BarColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.pb1_2.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.pb1_2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb1_2.BorderRadius = 3
        Me.pb1_2.BufferColor = System.Drawing.Color.Empty
        Me.pb1_2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb1_2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb1_2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb1_2.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb1_2.Location = New System.Drawing.Point(281, 192)
        Me.pb1_2.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb1_2.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb1_2.Name = "pb1_2"
        Me.pb1_2.Size = New System.Drawing.Size(237, 5)
        Me.pb1_2.TabIndex = 28
        Me.pb1_2.TextColorOnBar = System.Drawing.Color.White
        Me.pb1_2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb1_2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb1_2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb1_2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb1_2.TrackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.pb1_2.Value = 40.0!
        '
        'cb1_3
        '
        Me.cb1_3.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton
        Me.cb1_3.BackColor = System.Drawing.Color.Transparent
        Me.cb1_3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.cb1_3.BoxBackColor = System.Drawing.Color.White
        Me.cb1_3.Checked = True
        Me.cb1_3.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.cb1_3.CheckMarkColor = System.Drawing.Color.White
        Me.cb1_3.CheckState = System.Windows.Forms.CheckState.Checked
        Me.cb1_3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cb1_3.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.cb1_3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.cb1_3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cb1_3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.cb1_3.HoverBorderColor = System.Drawing.Color.Empty
        Me.cb1_3.Location = New System.Drawing.Point(278, 213)
        Me.cb1_3.Name = "cb1_3"
        Me.cb1_3.Size = New System.Drawing.Size(154, 23)
        Me.cb1_3.TabIndex = 29
        Me.cb1_3.Text = "Firefox cache"
        Me.cb1_3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cb1_3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cb1_3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cb1_3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sz1_3
        '
        Me.sz1_3.AnimationColor = System.Drawing.Color.Empty
        Me.sz1_3.BackGradientColor = System.Drawing.Color.Empty
        Me.sz1_3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sz1_3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sz1_3.DisabledForeColor = System.Drawing.Color.Empty
        Me.sz1_3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sz1_3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.sz1_3.GlowColor = System.Drawing.Color.Empty
        Me.sz1_3.HighlightColor = System.Drawing.Color.Empty
        Me.sz1_3.LineColor = System.Drawing.Color.Empty
        Me.sz1_3.LineGradientColor = System.Drawing.Color.Empty
        Me.sz1_3.LinkHoverColor = System.Drawing.Color.Empty
        Me.sz1_3.Location = New System.Drawing.Point(446, 213)
        Me.sz1_3.Name = "sz1_3"
        Me.sz1_3.OutlineColor = System.Drawing.Color.Empty
        Me.sz1_3.ShadowColor = System.Drawing.Color.Empty
        Me.sz1_3.Size = New System.Drawing.Size(72, 23)
        Me.sz1_3.TabIndex = 30
        Me.sz1_3.Text = "210 MB"
        Me.sz1_3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.sz1_3.TextGradientColor = System.Drawing.Color.Empty
        Me.sz1_3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sz1_3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sz1_3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sz1_3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pb1_3
        '
        Me.pb1_3.BackColor = System.Drawing.Color.Transparent
        Me.pb1_3.BarColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.pb1_3.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.pb1_3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb1_3.BorderRadius = 3
        Me.pb1_3.BufferColor = System.Drawing.Color.Empty
        Me.pb1_3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb1_3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb1_3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb1_3.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb1_3.Location = New System.Drawing.Point(281, 239)
        Me.pb1_3.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb1_3.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb1_3.Name = "pb1_3"
        Me.pb1_3.Size = New System.Drawing.Size(237, 5)
        Me.pb1_3.TabIndex = 31
        Me.pb1_3.TextColorOnBar = System.Drawing.Color.White
        Me.pb1_3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb1_3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb1_3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb1_3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb1_3.TrackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.pb1_3.Value = 22.0!
        '
        'cb1_4
        '
        Me.cb1_4.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton
        Me.cb1_4.BackColor = System.Drawing.Color.Transparent
        Me.cb1_4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.cb1_4.BoxBackColor = System.Drawing.Color.White
        Me.cb1_4.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.cb1_4.CheckMarkColor = System.Drawing.Color.White
        Me.cb1_4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cb1_4.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.cb1_4.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.cb1_4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cb1_4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.cb1_4.HoverBorderColor = System.Drawing.Color.Empty
        Me.cb1_4.Location = New System.Drawing.Point(278, 260)
        Me.cb1_4.Name = "cb1_4"
        Me.cb1_4.Size = New System.Drawing.Size(154, 23)
        Me.cb1_4.TabIndex = 32
        Me.cb1_4.Text = "Download history"
        Me.cb1_4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cb1_4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cb1_4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cb1_4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sz1_4
        '
        Me.sz1_4.AnimationColor = System.Drawing.Color.Empty
        Me.sz1_4.BackGradientColor = System.Drawing.Color.Empty
        Me.sz1_4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sz1_4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sz1_4.DisabledForeColor = System.Drawing.Color.Empty
        Me.sz1_4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sz1_4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.sz1_4.GlowColor = System.Drawing.Color.Empty
        Me.sz1_4.HighlightColor = System.Drawing.Color.Empty
        Me.sz1_4.LineColor = System.Drawing.Color.Empty
        Me.sz1_4.LineGradientColor = System.Drawing.Color.Empty
        Me.sz1_4.LinkHoverColor = System.Drawing.Color.Empty
        Me.sz1_4.Location = New System.Drawing.Point(446, 260)
        Me.sz1_4.Name = "sz1_4"
        Me.sz1_4.OutlineColor = System.Drawing.Color.Empty
        Me.sz1_4.ShadowColor = System.Drawing.Color.Empty
        Me.sz1_4.Size = New System.Drawing.Size(72, 23)
        Me.sz1_4.TabIndex = 33
        Me.sz1_4.Text = "2 MB"
        Me.sz1_4.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.sz1_4.TextGradientColor = System.Drawing.Color.Empty
        Me.sz1_4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sz1_4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sz1_4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sz1_4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pb1_4
        '
        Me.pb1_4.BackColor = System.Drawing.Color.Transparent
        Me.pb1_4.BarColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.pb1_4.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.pb1_4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb1_4.BorderRadius = 3
        Me.pb1_4.BufferColor = System.Drawing.Color.Empty
        Me.pb1_4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb1_4.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb1_4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb1_4.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb1_4.Location = New System.Drawing.Point(281, 286)
        Me.pb1_4.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb1_4.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb1_4.Name = "pb1_4"
        Me.pb1_4.Size = New System.Drawing.Size(237, 5)
        Me.pb1_4.TabIndex = 34
        Me.pb1_4.TextColorOnBar = System.Drawing.Color.White
        Me.pb1_4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb1_4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb1_4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb1_4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb1_4.TrackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.pb1_4.Value = 4.0!
        '
        'lblCcN
        '
        Me.lblCcN.AnimationColor = System.Drawing.Color.Empty
        Me.lblCcN.BackGradientColor = System.Drawing.Color.Empty
        Me.lblCcN.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblCcN.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblCcN.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblCcN.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblCcN.ForeColor = System.Drawing.Color.FromArgb(CType(CType(158, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(156, Byte), Integer))
        Me.lblCcN.GlowColor = System.Drawing.Color.Empty
        Me.lblCcN.HighlightColor = System.Drawing.Color.Empty
        Me.lblCcN.LineColor = System.Drawing.Color.Empty
        Me.lblCcN.LineGradientColor = System.Drawing.Color.Empty
        Me.lblCcN.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblCcN.Location = New System.Drawing.Point(21, 303)
        Me.lblCcN.Name = "lblCcN"
        Me.lblCcN.OutlineColor = System.Drawing.Color.Empty
        Me.lblCcN.ShadowColor = System.Drawing.Color.Empty
        Me.lblCcN.Size = New System.Drawing.Size(343, 19)
        Me.lblCcN.TabIndex = 35
        Me.lblCcN.Text = "Close browsers before cleaning for best results"
        Me.lblCcN.TextGradientColor = System.Drawing.Color.Empty
        Me.lblCcN.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblCcN.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblCcN.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblCcN.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swClose
        '
        Me.swClose.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swClose.Checked = True
        Me.swClose.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swClose.GlowColor = System.Drawing.Color.Empty
        Me.swClose.LabelColor = System.Drawing.Color.Empty
        Me.swClose.Location = New System.Drawing.Point(471, 300)
        Me.swClose.Name = "swClose"
        Me.swClose.Size = New System.Drawing.Size(51, 23)
        Me.swClose.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swClose.SwitchWidth = 50
        Me.swClose.TabIndex = 36
        Me.swClose.TextColor = System.Drawing.Color.White
        Me.swClose.ThumbColorOff = System.Drawing.Color.White
        Me.swClose.ThumbColorOn = System.Drawing.Color.Empty
        Me.swClose.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swClose.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swClose.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swClose.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swClose.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer))
        Me.swClose.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        '
        'cardReady
        '
        Me.cardReady.BackColor = System.Drawing.Color.Transparent
        Me.cardReady.BorderColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.cardReady.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardReady.BorderRadius = 18
        Me.cardReady.Controls.Add(Me.lblRdT)
        Me.cardReady.Controls.Add(Me.ringReady)
        Me.cardReady.Controls.Add(Me.lblRdV)
        Me.cardReady.Controls.Add(Me.lblRdS)
        Me.cardReady.Controls.Add(Me.btnClean)
        Me.cardReady.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.cardReady.FillGradientColor = System.Drawing.Color.Empty
        Me.cardReady.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardReady.HoverFillColor = System.Drawing.Color.Empty
        Me.cardReady.Location = New System.Drawing.Point(765, 359)
        Me.cardReady.Name = "cardReady"
        Me.cardReady.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardReady.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardReady.Size = New System.Drawing.Size(319, 173)
        Me.cardReady.TabIndex = 7
        '
        'lblRdT
        '
        Me.lblRdT.AnimationColor = System.Drawing.Color.Empty
        Me.lblRdT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblRdT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblRdT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblRdT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblRdT.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblRdT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.lblRdT.GlowColor = System.Drawing.Color.Empty
        Me.lblRdT.HighlightColor = System.Drawing.Color.Empty
        Me.lblRdT.LineColor = System.Drawing.Color.Empty
        Me.lblRdT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblRdT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblRdT.Location = New System.Drawing.Point(19, 9)
        Me.lblRdT.Name = "lblRdT"
        Me.lblRdT.OutlineColor = System.Drawing.Color.Empty
        Me.lblRdT.ShadowColor = System.Drawing.Color.Empty
        Me.lblRdT.Size = New System.Drawing.Size(257, 23)
        Me.lblRdT.TabIndex = 0
        Me.lblRdT.Text = "Ready to clean"
        Me.lblRdT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblRdT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblRdT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblRdT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblRdT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ringReady
        '
        Me.ringReady.BackColor = System.Drawing.Color.Transparent
        Me.ringReady.BarColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.ringReady.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.ringReady.BufferColor = System.Drawing.Color.Empty
        Me.ringReady.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ringReady.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.ringReady.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.ringReady.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.ringReady.InnerColor = System.Drawing.Color.Empty
        Me.ringReady.Location = New System.Drawing.Point(22, 35)
        Me.ringReady.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.ringReady.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.ringReady.Name = "ringReady"
        Me.ringReady.Size = New System.Drawing.Size(82, 83)
        Me.ringReady.SubTextColor = System.Drawing.Color.Empty
        Me.ringReady.TabIndex = 1
        Me.ringReady.Thickness = 10
        Me.ringReady.TickColor = System.Drawing.Color.Empty
        Me.ringReady.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ringReady.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ringReady.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ringReady.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.ringReady.TrackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.ringReady.Value = 68.0!
        '
        'lblRdV
        '
        Me.lblRdV.AnimationColor = System.Drawing.Color.Empty
        Me.lblRdV.BackGradientColor = System.Drawing.Color.Empty
        Me.lblRdV.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblRdV.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblRdV.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblRdV.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblRdV.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.lblRdV.GlowColor = System.Drawing.Color.Empty
        Me.lblRdV.HighlightColor = System.Drawing.Color.Empty
        Me.lblRdV.LineColor = System.Drawing.Color.Empty
        Me.lblRdV.LineGradientColor = System.Drawing.Color.Empty
        Me.lblRdV.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblRdV.Location = New System.Drawing.Point(122, 45)
        Me.lblRdV.Name = "lblRdV"
        Me.lblRdV.OutlineColor = System.Drawing.Color.Empty
        Me.lblRdV.ShadowColor = System.Drawing.Color.Empty
        Me.lblRdV.Size = New System.Drawing.Size(178, 35)
        Me.lblRdV.TabIndex = 2
        Me.lblRdV.Text = "6.8 GB"
        Me.lblRdV.TextGradientColor = System.Drawing.Color.Empty
        Me.lblRdV.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblRdV.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblRdV.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblRdV.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblRdS
        '
        Me.lblRdS.AnimationColor = System.Drawing.Color.Empty
        Me.lblRdS.BackGradientColor = System.Drawing.Color.Empty
        Me.lblRdS.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblRdS.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblRdS.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblRdS.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblRdS.ForeColor = System.Drawing.Color.FromArgb(CType(CType(158, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(156, Byte), Integer))
        Me.lblRdS.GlowColor = System.Drawing.Color.Empty
        Me.lblRdS.HighlightColor = System.Drawing.Color.Empty
        Me.lblRdS.LineColor = System.Drawing.Color.Empty
        Me.lblRdS.LineGradientColor = System.Drawing.Color.Empty
        Me.lblRdS.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblRdS.Location = New System.Drawing.Point(122, 81)
        Me.lblRdS.Name = "lblRdS"
        Me.lblRdS.OutlineColor = System.Drawing.Color.Empty
        Me.lblRdS.ShadowColor = System.Drawing.Color.Empty
        Me.lblRdS.Size = New System.Drawing.Size(178, 21)
        Me.lblRdS.TabIndex = 3
        Me.lblRdS.Text = "can be removed safely"
        Me.lblRdS.TextGradientColor = System.Drawing.Color.Empty
        Me.lblRdS.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblRdS.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblRdS.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblRdS.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnClean
        '
        Me.btnClean.BackColor = System.Drawing.Color.Transparent
        Me.btnClean.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnClean.BorderRadius = 14
        Me.btnClean.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnClean.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnClean.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnClean.FillColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.btnClean.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.btnClean.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnClean.ForeColor = System.Drawing.Color.White
        Me.btnClean.HoverColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.btnClean.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.btnClean.HoverTextColor = System.Drawing.Color.Empty
        Me.btnClean.Location = New System.Drawing.Point(19, 125)
        Me.btnClean.Name = "btnClean"
        Me.btnClean.PressedColor = System.Drawing.Color.FromArgb(CType(CType(180, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.btnClean.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.btnClean.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnClean.Size = New System.Drawing.Size(281, 36)
        Me.btnClean.TabIndex = 4
        Me.btnClean.Text = "Run cleaner"
        Me.btnClean.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnClean.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnClean.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnClean.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardDrive
        '
        Me.cardDrive.BackColor = System.Drawing.Color.Transparent
        Me.cardDrive.BorderColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.cardDrive.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardDrive.BorderRadius = 18
        Me.cardDrive.Controls.Add(Me.lblDrT)
        Me.cardDrive.Controls.Add(Me.lblDn0)
        Me.cardDrive.Controls.Add(Me.lblDu0)
        Me.cardDrive.Controls.Add(Me.pbDr0)
        Me.cardDrive.Controls.Add(Me.lblDn1)
        Me.cardDrive.Controls.Add(Me.lblDu1)
        Me.cardDrive.Controls.Add(Me.pbDr1)
        Me.cardDrive.Controls.Add(Me.lblDn2)
        Me.cardDrive.Controls.Add(Me.lblDu2)
        Me.cardDrive.Controls.Add(Me.pbDr2)
        Me.cardDrive.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.cardDrive.FillGradientColor = System.Drawing.Color.Empty
        Me.cardDrive.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardDrive.HoverFillColor = System.Drawing.Color.Empty
        Me.cardDrive.Location = New System.Drawing.Point(765, 546)
        Me.cardDrive.Name = "cardDrive"
        Me.cardDrive.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardDrive.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardDrive.Size = New System.Drawing.Size(319, 144)
        Me.cardDrive.TabIndex = 8
        '
        'lblDrT
        '
        Me.lblDrT.AnimationColor = System.Drawing.Color.Empty
        Me.lblDrT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDrT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDrT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDrT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDrT.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblDrT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.lblDrT.GlowColor = System.Drawing.Color.Empty
        Me.lblDrT.HighlightColor = System.Drawing.Color.Empty
        Me.lblDrT.LineColor = System.Drawing.Color.Empty
        Me.lblDrT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDrT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDrT.Location = New System.Drawing.Point(19, 7)
        Me.lblDrT.Name = "lblDrT"
        Me.lblDrT.OutlineColor = System.Drawing.Color.Empty
        Me.lblDrT.ShadowColor = System.Drawing.Color.Empty
        Me.lblDrT.Size = New System.Drawing.Size(257, 21)
        Me.lblDrT.TabIndex = 0
        Me.lblDrT.Text = "Drives"
        Me.lblDrT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDrT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDrT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDrT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDrT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblDn0
        '
        Me.lblDn0.AnimationColor = System.Drawing.Color.Empty
        Me.lblDn0.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDn0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDn0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDn0.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDn0.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblDn0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.lblDn0.GlowColor = System.Drawing.Color.Empty
        Me.lblDn0.HighlightColor = System.Drawing.Color.Empty
        Me.lblDn0.LineColor = System.Drawing.Color.Empty
        Me.lblDn0.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDn0.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDn0.Location = New System.Drawing.Point(19, 33)
        Me.lblDn0.Name = "lblDn0"
        Me.lblDn0.OutlineColor = System.Drawing.Color.Empty
        Me.lblDn0.ShadowColor = System.Drawing.Color.Empty
        Me.lblDn0.Size = New System.Drawing.Size(137, 17)
        Me.lblDn0.TabIndex = 1
        Me.lblDn0.Text = "C:  System"
        Me.lblDn0.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDn0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDn0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDn0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDn0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblDu0
        '
        Me.lblDu0.AnimationColor = System.Drawing.Color.Empty
        Me.lblDu0.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDu0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDu0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDu0.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDu0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblDu0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(158, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(156, Byte), Integer))
        Me.lblDu0.GlowColor = System.Drawing.Color.Empty
        Me.lblDu0.HighlightColor = System.Drawing.Color.Empty
        Me.lblDu0.LineColor = System.Drawing.Color.Empty
        Me.lblDu0.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDu0.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDu0.Location = New System.Drawing.Point(171, 33)
        Me.lblDu0.Name = "lblDu0"
        Me.lblDu0.OutlineColor = System.Drawing.Color.Empty
        Me.lblDu0.ShadowColor = System.Drawing.Color.Empty
        Me.lblDu0.Size = New System.Drawing.Size(129, 17)
        Me.lblDu0.TabIndex = 2
        Me.lblDu0.Text = "412 / 512 GB"
        Me.lblDu0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblDu0.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDu0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDu0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDu0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDu0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pbDr0
        '
        Me.pbDr0.BackColor = System.Drawing.Color.Transparent
        Me.pbDr0.BarColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.pbDr0.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.pbDr0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pbDr0.BorderRadius = 5
        Me.pbDr0.BufferColor = System.Drawing.Color.Empty
        Me.pbDr0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pbDr0.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pbDr0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pbDr0.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pbDr0.Location = New System.Drawing.Point(19, 52)
        Me.pbDr0.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbDr0.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pbDr0.Name = "pbDr0"
        Me.pbDr0.Size = New System.Drawing.Size(281, 9)
        Me.pbDr0.TabIndex = 3
        Me.pbDr0.TextColorOnBar = System.Drawing.Color.White
        Me.pbDr0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pbDr0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pbDr0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pbDr0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbDr0.TrackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.pbDr0.Value = 81.0!
        '
        'lblDn1
        '
        Me.lblDn1.AnimationColor = System.Drawing.Color.Empty
        Me.lblDn1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDn1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDn1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDn1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDn1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblDn1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.lblDn1.GlowColor = System.Drawing.Color.Empty
        Me.lblDn1.HighlightColor = System.Drawing.Color.Empty
        Me.lblDn1.LineColor = System.Drawing.Color.Empty
        Me.lblDn1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDn1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDn1.Location = New System.Drawing.Point(19, 69)
        Me.lblDn1.Name = "lblDn1"
        Me.lblDn1.OutlineColor = System.Drawing.Color.Empty
        Me.lblDn1.ShadowColor = System.Drawing.Color.Empty
        Me.lblDn1.Size = New System.Drawing.Size(137, 17)
        Me.lblDn1.TabIndex = 4
        Me.lblDn1.Text = "D:  Data"
        Me.lblDn1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDn1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDn1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDn1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDn1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblDu1
        '
        Me.lblDu1.AnimationColor = System.Drawing.Color.Empty
        Me.lblDu1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDu1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDu1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDu1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDu1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblDu1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(158, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(156, Byte), Integer))
        Me.lblDu1.GlowColor = System.Drawing.Color.Empty
        Me.lblDu1.HighlightColor = System.Drawing.Color.Empty
        Me.lblDu1.LineColor = System.Drawing.Color.Empty
        Me.lblDu1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDu1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDu1.Location = New System.Drawing.Point(171, 69)
        Me.lblDu1.Name = "lblDu1"
        Me.lblDu1.OutlineColor = System.Drawing.Color.Empty
        Me.lblDu1.ShadowColor = System.Drawing.Color.Empty
        Me.lblDu1.Size = New System.Drawing.Size(129, 17)
        Me.lblDu1.TabIndex = 5
        Me.lblDu1.Text = "640 / 2000 GB"
        Me.lblDu1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblDu1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDu1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDu1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDu1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDu1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pbDr1
        '
        Me.pbDr1.BackColor = System.Drawing.Color.Transparent
        Me.pbDr1.BarColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.pbDr1.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.pbDr1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pbDr1.BorderRadius = 5
        Me.pbDr1.BufferColor = System.Drawing.Color.Empty
        Me.pbDr1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pbDr1.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pbDr1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pbDr1.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pbDr1.Location = New System.Drawing.Point(19, 88)
        Me.pbDr1.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbDr1.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pbDr1.Name = "pbDr1"
        Me.pbDr1.Size = New System.Drawing.Size(281, 9)
        Me.pbDr1.TabIndex = 6
        Me.pbDr1.TextColorOnBar = System.Drawing.Color.White
        Me.pbDr1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pbDr1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pbDr1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pbDr1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbDr1.TrackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.pbDr1.Value = 32.0!
        '
        'lblDn2
        '
        Me.lblDn2.AnimationColor = System.Drawing.Color.Empty
        Me.lblDn2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDn2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDn2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDn2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDn2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblDn2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.lblDn2.GlowColor = System.Drawing.Color.Empty
        Me.lblDn2.HighlightColor = System.Drawing.Color.Empty
        Me.lblDn2.LineColor = System.Drawing.Color.Empty
        Me.lblDn2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDn2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDn2.Location = New System.Drawing.Point(19, 106)
        Me.lblDn2.Name = "lblDn2"
        Me.lblDn2.OutlineColor = System.Drawing.Color.Empty
        Me.lblDn2.ShadowColor = System.Drawing.Color.Empty
        Me.lblDn2.Size = New System.Drawing.Size(137, 17)
        Me.lblDn2.TabIndex = 7
        Me.lblDn2.Text = "E:  Backup"
        Me.lblDn2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDn2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDn2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDn2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDn2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblDu2
        '
        Me.lblDu2.AnimationColor = System.Drawing.Color.Empty
        Me.lblDu2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDu2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDu2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDu2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDu2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblDu2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(158, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(156, Byte), Integer))
        Me.lblDu2.GlowColor = System.Drawing.Color.Empty
        Me.lblDu2.HighlightColor = System.Drawing.Color.Empty
        Me.lblDu2.LineColor = System.Drawing.Color.Empty
        Me.lblDu2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDu2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDu2.Location = New System.Drawing.Point(171, 106)
        Me.lblDu2.Name = "lblDu2"
        Me.lblDu2.OutlineColor = System.Drawing.Color.Empty
        Me.lblDu2.ShadowColor = System.Drawing.Color.Empty
        Me.lblDu2.Size = New System.Drawing.Size(129, 17)
        Me.lblDu2.TabIndex = 8
        Me.lblDu2.Text = "110 / 500 GB"
        Me.lblDu2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblDu2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDu2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDu2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDu2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDu2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pbDr2
        '
        Me.pbDr2.BackColor = System.Drawing.Color.Transparent
        Me.pbDr2.BarColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pbDr2.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.pbDr2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pbDr2.BorderRadius = 5
        Me.pbDr2.BufferColor = System.Drawing.Color.Empty
        Me.pbDr2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pbDr2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pbDr2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pbDr2.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pbDr2.Location = New System.Drawing.Point(19, 125)
        Me.pbDr2.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbDr2.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pbDr2.Name = "pbDr2"
        Me.pbDr2.Size = New System.Drawing.Size(281, 9)
        Me.pbDr2.TabIndex = 9
        Me.pbDr2.TextColorOnBar = System.Drawing.Color.White
        Me.pbDr2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pbDr2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pbDr2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pbDr2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbDr2.TrackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.pbDr2.Value = 22.0!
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
        'FormCleanPulse
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(12, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1097, 754)
        Me.Controls.Add(Me.bg)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormCleanPulse"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Clean Pulse"
        Me.bg.ResumeLayout(False)
        Me.header.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.rail.ResumeLayout(False)
        Me.upg.ResumeLayout(False)
        Me.cardHero.ResumeLayout(False)
        Me.st0.ResumeLayout(False)
        Me.st1.ResumeLayout(False)
        Me.st2.ResumeLayout(False)
        Me.st3.ResumeLayout(False)
        Me.cardClean.ResumeLayout(False)
        Me.cardReady.ResumeLayout(False)
        Me.cardDrive.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents bg As monstermcGuiDll.MGradientPanel
    Friend WithEvents header As monstermcGuiDll.MPanel
    Friend WithEvents avBrand As monstermcGuiDll.MCircleButton
    Friend WithEvents lblBrand As monstermcGuiDll.MLabel
    Friend WithEvents lblBrandSub As monstermcGuiDll.MLabel
    Friend WithEvents pLic As monstermcGuiDll.MLabel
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
    Friend WithEvents upg As monstermcGuiDll.MPanel
    Friend WithEvents lblUp1 As monstermcGuiDll.MLabel
    Friend WithEvents lblUp2 As monstermcGuiDll.MLabel
    Friend WithEvents btnUp As monstermcGuiDll.MGradientButton
    Friend WithEvents cardHero As monstermcGuiDll.MPanel
    Friend WithEvents ringHealth As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents lblHeroT As monstermcGuiDll.MLabel
    Friend WithEvents lblHeroS As monstermcGuiDll.MLabel
    Friend WithEvents hp0 As monstermcGuiDll.MLabel
    Friend WithEvents hp1 As monstermcGuiDll.MLabel
    Friend WithEvents hp2 As monstermcGuiDll.MLabel
    Friend WithEvents hp3 As monstermcGuiDll.MLabel
    Friend WithEvents btnAnalyze As monstermcGuiDll.MGradientButton
    Friend WithEvents btnRunNow As monstermcGuiDll.MGradientButton
    Friend WithEvents lblLast As monstermcGuiDll.MLabel
    Friend WithEvents lblNext As monstermcGuiDll.MLabel
    Friend WithEvents tbSchedule As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblSched As monstermcGuiDll.MLabel
    Friend WithEvents st0 As monstermcGuiDll.MPanel
    Friend WithEvents stT0 As monstermcGuiDll.MLabel
    Friend WithEvents stV0 As monstermcGuiDll.MLabel
    Friend WithEvents stR0 As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents stH0 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents st1 As monstermcGuiDll.MPanel
    Friend WithEvents stT1 As monstermcGuiDll.MLabel
    Friend WithEvents stV1 As monstermcGuiDll.MLabel
    Friend WithEvents stR1 As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents stH1 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents st2 As monstermcGuiDll.MPanel
    Friend WithEvents stT2 As monstermcGuiDll.MLabel
    Friend WithEvents stV2 As monstermcGuiDll.MLabel
    Friend WithEvents stR2 As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents stH2 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents st3 As monstermcGuiDll.MPanel
    Friend WithEvents stT3 As monstermcGuiDll.MLabel
    Friend WithEvents stV3 As monstermcGuiDll.MLabel
    Friend WithEvents stR3 As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents stH3 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents cardClean As monstermcGuiDll.MPanel
    Friend WithEvents lblCcT As monstermcGuiDll.MLabel
    Friend WithEvents lnkSel As monstermcGuiDll.MLinkLabel
    Friend WithEvents sepCc As monstermcGuiDll.MHSeparator
    Friend WithEvents lblCol0 As monstermcGuiDll.MLabel
    Friend WithEvents cb0_0 As monstermcGuiDll.MCheckBox
    Friend WithEvents sz0_0 As monstermcGuiDll.MLabel
    Friend WithEvents pb0_0 As monstermcGuiDll.MProgressBar
    Friend WithEvents cb0_1 As monstermcGuiDll.MCheckBox
    Friend WithEvents sz0_1 As monstermcGuiDll.MLabel
    Friend WithEvents pb0_1 As monstermcGuiDll.MProgressBar
    Friend WithEvents cb0_2 As monstermcGuiDll.MCheckBox
    Friend WithEvents sz0_2 As monstermcGuiDll.MLabel
    Friend WithEvents pb0_2 As monstermcGuiDll.MProgressBar
    Friend WithEvents cb0_3 As monstermcGuiDll.MCheckBox
    Friend WithEvents sz0_3 As monstermcGuiDll.MLabel
    Friend WithEvents pb0_3 As monstermcGuiDll.MProgressBar
    Friend WithEvents cb0_4 As monstermcGuiDll.MCheckBox
    Friend WithEvents sz0_4 As monstermcGuiDll.MLabel
    Friend WithEvents pb0_4 As monstermcGuiDll.MProgressBar
    Friend WithEvents lblCol1 As monstermcGuiDll.MLabel
    Friend WithEvents cb1_0 As monstermcGuiDll.MCheckBox
    Friend WithEvents sz1_0 As monstermcGuiDll.MLabel
    Friend WithEvents pb1_0 As monstermcGuiDll.MProgressBar
    Friend WithEvents cb1_1 As monstermcGuiDll.MCheckBox
    Friend WithEvents sz1_1 As monstermcGuiDll.MLabel
    Friend WithEvents pb1_1 As monstermcGuiDll.MProgressBar
    Friend WithEvents cb1_2 As monstermcGuiDll.MCheckBox
    Friend WithEvents sz1_2 As monstermcGuiDll.MLabel
    Friend WithEvents pb1_2 As monstermcGuiDll.MProgressBar
    Friend WithEvents cb1_3 As monstermcGuiDll.MCheckBox
    Friend WithEvents sz1_3 As monstermcGuiDll.MLabel
    Friend WithEvents pb1_3 As monstermcGuiDll.MProgressBar
    Friend WithEvents cb1_4 As monstermcGuiDll.MCheckBox
    Friend WithEvents sz1_4 As monstermcGuiDll.MLabel
    Friend WithEvents pb1_4 As monstermcGuiDll.MProgressBar
    Friend WithEvents lblCcN As monstermcGuiDll.MLabel
    Friend WithEvents swClose As monstermcGuiDll.MToggleSwitch
    Friend WithEvents cardReady As monstermcGuiDll.MPanel
    Friend WithEvents lblRdT As monstermcGuiDll.MLabel
    Friend WithEvents ringReady As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents lblRdV As monstermcGuiDll.MLabel
    Friend WithEvents lblRdS As monstermcGuiDll.MLabel
    Friend WithEvents btnClean As monstermcGuiDll.MGradientButton
    Friend WithEvents cardDrive As monstermcGuiDll.MPanel
    Friend WithEvents lblDrT As monstermcGuiDll.MLabel
    Friend WithEvents lblDn0 As monstermcGuiDll.MLabel
    Friend WithEvents lblDu0 As monstermcGuiDll.MLabel
    Friend WithEvents pbDr0 As monstermcGuiDll.MProgressBar
    Friend WithEvents lblDn1 As monstermcGuiDll.MLabel
    Friend WithEvents lblDu1 As monstermcGuiDll.MLabel
    Friend WithEvents pbDr1 As monstermcGuiDll.MProgressBar
    Friend WithEvents lblDn2 As monstermcGuiDll.MLabel
    Friend WithEvents lblDu2 As monstermcGuiDll.MLabel
    Friend WithEvents pbDr2 As monstermcGuiDll.MProgressBar
    Friend WithEvents shadow As monstermcGuiDll.MShadowForm
    Friend WithEvents resizer As monstermcGuiDll.MResizeForm
    Friend WithEvents dragger As monstermcGuiDll.MDragControl
    Friend WithEvents closer As monstermcGuiDll.MCloseForm
End Class