' monstermcGui Test Desgin Libary - Design 10: "Lumina Walls" (dark, frameless, no theme frame)
' Window chrome is built from standalone components: MGradientPanel + MPanel header + MControlBox + MShadowForm + MResizeForm + MDragControl + MCloseForm.
' Add a Form named FormLuminaWalls and replace its Designer file with this one.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormLuminaWalls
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
        Dim MComboItem1 As monstermcGuiDll.MComboItem = New monstermcGuiDll.MComboItem()
        Dim MComboItem2 As monstermcGuiDll.MComboItem = New monstermcGuiDll.MComboItem()
        Dim MComboItem3 As monstermcGuiDll.MComboItem = New monstermcGuiDll.MComboItem()
        Me.bg = New monstermcGuiDll.MGradientPanel()
        Me.header = New monstermcGuiDll.MPanel()
        Me.avBrand = New monstermcGuiDll.MCircleButton()
        Me.lblBrand = New monstermcGuiDll.MLabel()
        Me.lblBrandSub = New monstermcGuiDll.MLabel()
        Me.tab0 = New monstermcGuiDll.MChip()
        Me.tab1 = New monstermcGuiDll.MChip()
        Me.tab2 = New monstermcGuiDll.MChip()
        Me.tab3 = New monstermcGuiDll.MChip()
        Me.tab4 = New monstermcGuiDll.MChip()
        Me.txtSearch = New monstermcGuiDll.MTextBox()
        Me.ctlBox = New monstermcGuiDll.MControlBox()
        Me.pnlRoot = New monstermcGuiDll.MContainer()
        Me.hero = New monstermcGuiDll.MGradientPanel()
        Me.pFeat = New monstermcGuiDll.MLabel()
        Me.lblHT = New monstermcGuiDll.MLabel()
        Me.lblHS = New monstermcGuiDll.MLabel()
        Me.rateHero = New monstermcGuiDll.MRatingStar()
        Me.lblHRes = New monstermcGuiDll.MLabel()
        Me.btnSetWall = New monstermcGuiDll.MGradientButton()
        Me.btnHeart = New monstermcGuiDll.MCircleButton()
        Me.heroL1 = New monstermcGuiDll.MGradientPanel()
        Me.heroL2 = New monstermcGuiDll.MGradientPanel()
        Me.lblTrend = New monstermcGuiDll.MLabel()
        Me.chip0 = New monstermcGuiDll.MChip()
        Me.chip1 = New monstermcGuiDll.MChip()
        Me.chip2 = New monstermcGuiDll.MChip()
        Me.chip3 = New monstermcGuiDll.MChip()
        Me.chip4 = New monstermcGuiDll.MChip()
        Me.th0 = New monstermcGuiDll.MGradientPanel()
        Me.tn0 = New monstermcGuiDll.MLabel()
        Me.tr0 = New monstermcGuiDll.MLabel()
        Me.th1 = New monstermcGuiDll.MGradientPanel()
        Me.tn1 = New monstermcGuiDll.MLabel()
        Me.tr1 = New monstermcGuiDll.MLabel()
        Me.th2 = New monstermcGuiDll.MGradientPanel()
        Me.tn2 = New monstermcGuiDll.MLabel()
        Me.tr2 = New monstermcGuiDll.MLabel()
        Me.th3 = New monstermcGuiDll.MGradientPanel()
        Me.tn3 = New monstermcGuiDll.MLabel()
        Me.tr3 = New monstermcGuiDll.MLabel()
        Me.th4 = New monstermcGuiDll.MGradientPanel()
        Me.tn4 = New monstermcGuiDll.MLabel()
        Me.tr4 = New monstermcGuiDll.MLabel()
        Me.cardAuto = New monstermcGuiDll.MPanel()
        Me.lblAuto = New monstermcGuiDll.MLabel()
        Me.lblAuto2 = New monstermcGuiDll.MLabel()
        Me.swAuto = New monstermcGuiDll.MToggleSwitch()
        Me.cmbEvery = New monstermcGuiDll.MComboBox()
        Me.dlWall = New monstermcGuiDll.MDownloadButton()
        Me.cardPrev = New monstermcGuiDll.MPanel()
        Me.lblPrevT = New monstermcGuiDll.MLabel()
        Me.pPrev = New monstermcGuiDll.MLabel()
        Me.mon = New monstermcGuiDll.MPanel()
        Me.monScreen = New monstermcGuiDll.MGradientPanel()
        Me.tbar = New monstermcGuiDll.MPanel()
        Me.tbi0 = New monstermcGuiDll.MCircleButton()
        Me.tbi1 = New monstermcGuiDll.MCircleButton()
        Me.tbi2 = New monstermcGuiDll.MCircleButton()
        Me.tbi3 = New monstermcGuiDll.MCircleButton()
        Me.tbi4 = New monstermcGuiDll.MCircleButton()
        Me.standN = New monstermcGuiDll.MPanel()
        Me.standB = New monstermcGuiDll.MPanel()
        Me.lblPrevS = New monstermcGuiDll.MLabel()
        Me.cardAdj = New monstermcGuiDll.MPanel()
        Me.lblAdjT = New monstermcGuiDll.MLabel()
        Me.lblAd0 = New monstermcGuiDll.MLabel()
        Me.tbAd0 = New monstermcGuiDll.MTrackBar()
        Me.lblAv0 = New monstermcGuiDll.MLabel()
        Me.lblAd1 = New monstermcGuiDll.MLabel()
        Me.tbAd1 = New monstermcGuiDll.MTrackBar()
        Me.lblAv1 = New monstermcGuiDll.MLabel()
        Me.lblAd2 = New monstermcGuiDll.MLabel()
        Me.tbAd2 = New monstermcGuiDll.MTrackBar()
        Me.lblAv2 = New monstermcGuiDll.MLabel()
        Me.lblFit = New monstermcGuiDll.MLabel()
        Me.rdoFit0 = New monstermcGuiDll.MRadioButton()
        Me.rdoFit1 = New monstermcGuiDll.MRadioButton()
        Me.rdoFit2 = New monstermcGuiDll.MRadioButton()
        Me.rdoFit3 = New monstermcGuiDll.MRadioButton()
        Me.chkAll = New monstermcGuiDll.MCheckBox()
        Me.cardPal = New monstermcGuiDll.MPanel()
        Me.lblPalT = New monstermcGuiDll.MLabel()
        Me.sw0 = New monstermcGuiDll.MCircleButton()
        Me.sw1 = New monstermcGuiDll.MCircleButton()
        Me.sw2 = New monstermcGuiDll.MCircleButton()
        Me.sw3 = New monstermcGuiDll.MCircleButton()
        Me.sw4 = New monstermcGuiDll.MCircleButton()
        Me.sw5 = New monstermcGuiDll.MCircleButton()
        Me.sw6 = New monstermcGuiDll.MCircleButton()
        Me.lblPalH = New monstermcGuiDll.MLabel()
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.bg.SuspendLayout()
        Me.header.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.hero.SuspendLayout()
        Me.cardAuto.SuspendLayout()
        Me.cardPrev.SuspendLayout()
        Me.mon.SuspendLayout()
        Me.tbar.SuspendLayout()
        Me.cardAdj.SuspendLayout()
        Me.cardPal.SuspendLayout()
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
        Me.bg.EndColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(14, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.bg.GradientAngle = 135.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bg.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bg.Size = New System.Drawing.Size(1200, 745)
        Me.bg.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bg.StartColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(12, Byte), Integer), CType(CType(26, Byte), Integer))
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
        Me.header.Controls.Add(Me.tab0)
        Me.header.Controls.Add(Me.tab1)
        Me.header.Controls.Add(Me.tab2)
        Me.header.Controls.Add(Me.tab3)
        Me.header.Controls.Add(Me.tab4)
        Me.header.Controls.Add(Me.txtSearch)
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.Elevation = 2
        Me.header.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(16, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.header.FillGradientColor = System.Drawing.Color.Empty
        Me.header.HoverBorderColor = System.Drawing.Color.Empty
        Me.header.HoverFillColor = System.Drawing.Color.Empty
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.header.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.header.ShowShadow = True
        Me.header.Size = New System.Drawing.Size(1200, 49)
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
        Me.avBrand.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.avBrand.ForeColor = System.Drawing.Color.White
        Me.avBrand.HoverColor = System.Drawing.Color.Transparent
        Me.avBrand.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.HoverRingColor = System.Drawing.Color.Empty
        Me.avBrand.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avBrand.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avBrand.ImagePadding = 0
        Me.avBrand.Location = New System.Drawing.Point(17, 5)
        Me.avBrand.Name = "avBrand"
        Me.avBrand.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(76, Byte), Integer))
        Me.avBrand.PressedColor = System.Drawing.Color.Transparent
        Me.avBrand.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avBrand.RingColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.avBrand.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.avBrand.RingThickness = 2
        Me.avBrand.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.Size = New System.Drawing.Size(38, 38)
        Me.avBrand.TabIndex = 0
        Me.avBrand.Text = "L"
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
        Me.lblBrand.Size = New System.Drawing.Size(137, 31)
        Me.lblBrand.TabIndex = 1
        Me.lblBrand.Text = "Lumina"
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
        Me.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblBrandSub.GlowColor = System.Drawing.Color.Empty
        Me.lblBrandSub.HighlightColor = System.Drawing.Color.Empty
        Me.lblBrandSub.LineColor = System.Drawing.Color.Empty
        Me.lblBrandSub.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBrandSub.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBrandSub.Location = New System.Drawing.Point(125, 9)
        Me.lblBrandSub.Name = "lblBrandSub"
        Me.lblBrandSub.OutlineColor = System.Drawing.Color.Empty
        Me.lblBrandSub.ShadowColor = System.Drawing.Color.Empty
        Me.lblBrandSub.Size = New System.Drawing.Size(137, 31)
        Me.lblBrandSub.TabIndex = 2
        Me.lblBrandSub.Text = "wallpapers"
        Me.lblBrandSub.TextGradientColor = System.Drawing.Color.Empty
        Me.lblBrandSub.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBrandSub.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBrandSub.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBrandSub.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tab0
        '
        Me.tab0.BackColor = System.Drawing.Color.Transparent
        Me.tab0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tab0.BorderRadius = 16
        Me.tab0.Checkable = True
        Me.tab0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tab0.CloseColor = System.Drawing.Color.Empty
        Me.tab0.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tab0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tab0.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.tab0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab0.ForeColor = System.Drawing.Color.White
        Me.tab0.HoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tab0.ImageSize = 18
        Me.tab0.ImageSpacing = 6
        Me.tab0.Location = New System.Drawing.Point(309, 11)
        Me.tab0.Name = "tab0"
        Me.tab0.PressedColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.tab0.Selected = True
        Me.tab0.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tab0.SelectedTextColor = System.Drawing.Color.White
        Me.tab0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab0.Size = New System.Drawing.Size(89, 28)
        Me.tab0.TabIndex = 3
        Me.tab0.Text = "Discover"
        Me.tab0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tab0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tab0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tab0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tab1
        '
        Me.tab1.BackColor = System.Drawing.Color.Transparent
        Me.tab1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tab1.BorderRadius = 16
        Me.tab1.Checkable = True
        Me.tab1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tab1.CloseColor = System.Drawing.Color.Empty
        Me.tab1.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tab1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tab1.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.tab1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab1.ForeColor = System.Drawing.Color.White
        Me.tab1.HoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tab1.ImageSize = 18
        Me.tab1.ImageSpacing = 6
        Me.tab1.Location = New System.Drawing.Point(405, 11)
        Me.tab1.Name = "tab1"
        Me.tab1.PressedColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.tab1.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tab1.SelectedTextColor = System.Drawing.Color.White
        Me.tab1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab1.Size = New System.Drawing.Size(89, 28)
        Me.tab1.TabIndex = 4
        Me.tab1.Text = "Collections"
        Me.tab1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tab1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tab1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tab1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tab2
        '
        Me.tab2.BackColor = System.Drawing.Color.Transparent
        Me.tab2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tab2.BorderRadius = 16
        Me.tab2.Checkable = True
        Me.tab2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tab2.CloseColor = System.Drawing.Color.Empty
        Me.tab2.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tab2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tab2.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.tab2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab2.ForeColor = System.Drawing.Color.White
        Me.tab2.HoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tab2.ImageSize = 18
        Me.tab2.ImageSpacing = 6
        Me.tab2.Location = New System.Drawing.Point(501, 11)
        Me.tab2.Name = "tab2"
        Me.tab2.PressedColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.tab2.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tab2.SelectedTextColor = System.Drawing.Color.White
        Me.tab2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab2.Size = New System.Drawing.Size(89, 28)
        Me.tab2.TabIndex = 5
        Me.tab2.Text = "Live"
        Me.tab2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tab2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tab2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tab2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tab3
        '
        Me.tab3.BackColor = System.Drawing.Color.Transparent
        Me.tab3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tab3.BorderRadius = 16
        Me.tab3.Checkable = True
        Me.tab3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tab3.CloseColor = System.Drawing.Color.Empty
        Me.tab3.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tab3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tab3.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.tab3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab3.ForeColor = System.Drawing.Color.White
        Me.tab3.HoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tab3.ImageSize = 18
        Me.tab3.ImageSpacing = 6
        Me.tab3.Location = New System.Drawing.Point(597, 11)
        Me.tab3.Name = "tab3"
        Me.tab3.PressedColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.tab3.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tab3.SelectedTextColor = System.Drawing.Color.White
        Me.tab3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab3.Size = New System.Drawing.Size(89, 28)
        Me.tab3.TabIndex = 6
        Me.tab3.Text = "Favorites"
        Me.tab3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tab3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tab3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tab3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tab4
        '
        Me.tab4.BackColor = System.Drawing.Color.Transparent
        Me.tab4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tab4.BorderRadius = 16
        Me.tab4.Checkable = True
        Me.tab4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tab4.CloseColor = System.Drawing.Color.Empty
        Me.tab4.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab4.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tab4.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tab4.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.tab4.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab4.ForeColor = System.Drawing.Color.White
        Me.tab4.HoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tab4.ImageSize = 18
        Me.tab4.ImageSpacing = 6
        Me.tab4.Location = New System.Drawing.Point(693, 11)
        Me.tab4.Name = "tab4"
        Me.tab4.PressedColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.tab4.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tab4.SelectedTextColor = System.Drawing.Color.White
        Me.tab4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab4.Size = New System.Drawing.Size(89, 28)
        Me.tab4.TabIndex = 7
        Me.tab4.Text = "Downloads"
        Me.tab4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tab4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tab4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tab4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'txtSearch
        '
        Me.txtSearch.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtSearch.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtSearch.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtSearch.CornerRadius = 18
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
        Me.txtSearch.Location = New System.Drawing.Point(823, 9)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtSearch.PlaceholderText = "Search wallpapers"
        Me.txtSearch.ShowClearButton = True
        Me.txtSearch.Size = New System.Drawing.Size(223, 31)
        Me.txtSearch.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtSearch.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtSearch.TabIndex = 8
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
        Me.ctlBox.Location = New System.Drawing.Point(1071, 7)
        Me.ctlBox.MaximizeDotColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ctlBox.MinimizeDotColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(188, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.ctlBox.Name = "ctlBox"
        Me.ctlBox.OutlineColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.ctlBox.PressedColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ctlBox.ShowMaximize = False
        Me.ctlBox.Size = New System.Drawing.Size(45, 35)
        Me.ctlBox.TabIndex = 9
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
        Me.pnlRoot.Controls.Add(Me.hero)
        Me.pnlRoot.Controls.Add(Me.heroL1)
        Me.pnlRoot.Controls.Add(Me.heroL2)
        Me.pnlRoot.Controls.Add(Me.lblTrend)
        Me.pnlRoot.Controls.Add(Me.chip0)
        Me.pnlRoot.Controls.Add(Me.chip1)
        Me.pnlRoot.Controls.Add(Me.chip2)
        Me.pnlRoot.Controls.Add(Me.chip3)
        Me.pnlRoot.Controls.Add(Me.chip4)
        Me.pnlRoot.Controls.Add(Me.th0)
        Me.pnlRoot.Controls.Add(Me.tn0)
        Me.pnlRoot.Controls.Add(Me.tr0)
        Me.pnlRoot.Controls.Add(Me.th1)
        Me.pnlRoot.Controls.Add(Me.tn1)
        Me.pnlRoot.Controls.Add(Me.tr1)
        Me.pnlRoot.Controls.Add(Me.th2)
        Me.pnlRoot.Controls.Add(Me.tn2)
        Me.pnlRoot.Controls.Add(Me.tr2)
        Me.pnlRoot.Controls.Add(Me.th3)
        Me.pnlRoot.Controls.Add(Me.tn3)
        Me.pnlRoot.Controls.Add(Me.tr3)
        Me.pnlRoot.Controls.Add(Me.th4)
        Me.pnlRoot.Controls.Add(Me.tn4)
        Me.pnlRoot.Controls.Add(Me.tr4)
        Me.pnlRoot.Controls.Add(Me.cardAuto)
        Me.pnlRoot.Controls.Add(Me.cardPrev)
        Me.pnlRoot.Controls.Add(Me.cardAdj)
        Me.pnlRoot.Controls.Add(Me.cardPal)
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
        Me.pnlRoot.Size = New System.Drawing.Size(1200, 697)
        Me.pnlRoot.TabIndex = 1
        '
        'hero
        '
        Me.hero.BackColor = System.Drawing.Color.Transparent
        Me.hero.BorderColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.hero.BorderGradientColor = System.Drawing.Color.Empty
        Me.hero.BorderRadius = 30
        Me.hero.BorderThickness = 1
        Me.hero.Controls.Add(Me.pFeat)
        Me.hero.Controls.Add(Me.lblHT)
        Me.hero.Controls.Add(Me.lblHS)
        Me.hero.Controls.Add(Me.rateHero)
        Me.hero.Controls.Add(Me.lblHRes)
        Me.hero.Controls.Add(Me.btnSetWall)
        Me.hero.Controls.Add(Me.btnHeart)
        Me.hero.EndColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.hero.GradientType = monstermcGuiDll.MGradientType.Radial
        Me.hero.Location = New System.Drawing.Point(27, 42)
        Me.hero.Name = "hero"
        Me.hero.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.hero.Preset = monstermcGuiDll.MGradientPreset.Aurora
        Me.hero.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.hero.ShowSpotlight = True
        Me.hero.ShowVignette = True
        Me.hero.Size = New System.Drawing.Size(727, 340)
        Me.hero.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.hero.SpotlightRadius = 220
        Me.hero.StartColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.hero.TabIndex = 0
        Me.hero.VignetteColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        '
        'pFeat
        '
        Me.pFeat.AnimationColor = System.Drawing.Color.Empty
        Me.pFeat.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pFeat.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pFeat.BorderRadius = 12
        Me.pFeat.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pFeat.DisabledForeColor = System.Drawing.Color.Empty
        Me.pFeat.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pFeat.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.pFeat.GlowColor = System.Drawing.Color.Empty
        Me.pFeat.HighlightColor = System.Drawing.Color.Empty
        Me.pFeat.LineColor = System.Drawing.Color.Empty
        Me.pFeat.LineGradientColor = System.Drawing.Color.Empty
        Me.pFeat.LinkHoverColor = System.Drawing.Color.Empty
        Me.pFeat.Location = New System.Drawing.Point(24, 23)
        Me.pFeat.Name = "pFeat"
        Me.pFeat.OutlineColor = System.Drawing.Color.Empty
        Me.pFeat.ShadowColor = System.Drawing.Color.Empty
        Me.pFeat.Size = New System.Drawing.Size(77, 21)
        Me.pFeat.TabIndex = 0
        Me.pFeat.Text = "Featured"
        Me.pFeat.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pFeat.TextGradientColor = System.Drawing.Color.Empty
        Me.pFeat.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pFeat.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pFeat.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pFeat.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblHT
        '
        Me.lblHT.AnimationColor = System.Drawing.Color.Empty
        Me.lblHT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblHT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblHT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblHT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblHT.Font = New System.Drawing.Font("Segoe UI", 30.0!, System.Drawing.FontStyle.Bold)
        Me.lblHT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblHT.GlowColor = System.Drawing.Color.Empty
        Me.lblHT.HighlightColor = System.Drawing.Color.Empty
        Me.lblHT.LineColor = System.Drawing.Color.Empty
        Me.lblHT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblHT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblHT.Location = New System.Drawing.Point(24, 225)
        Me.lblHT.Name = "lblHT"
        Me.lblHT.OutlineColor = System.Drawing.Color.Empty
        Me.lblHT.ShadowColor = System.Drawing.Color.Empty
        Me.lblHT.Size = New System.Drawing.Size(446, 43)
        Me.lblHT.TabIndex = 1
        Me.lblHT.Text = "Aurora Dreams"
        Me.lblHT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblHT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblHT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblHT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblHT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblHS
        '
        Me.lblHS.AnimationColor = System.Drawing.Color.Empty
        Me.lblHS.BackGradientColor = System.Drawing.Color.Empty
        Me.lblHS.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblHS.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblHS.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblHS.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblHS.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(228, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblHS.GlowColor = System.Drawing.Color.Empty
        Me.lblHS.HighlightColor = System.Drawing.Color.Empty
        Me.lblHS.LineColor = System.Drawing.Color.Empty
        Me.lblHS.LineGradientColor = System.Drawing.Color.Empty
        Me.lblHS.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblHS.Location = New System.Drawing.Point(24, 267)
        Me.lblHS.Name = "lblHS"
        Me.lblHS.OutlineColor = System.Drawing.Color.Empty
        Me.lblHS.ShadowColor = System.Drawing.Color.Empty
        Me.lblHS.Size = New System.Drawing.Size(446, 21)
        Me.lblHS.TabIndex = 2
        Me.lblHS.Text = "Soft northern lights over a quiet night  -  by Mira Soleil"
        Me.lblHS.TextGradientColor = System.Drawing.Color.Empty
        Me.lblHS.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblHS.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblHS.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblHS.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rateHero
        '
        Me.rateHero.BackColor = System.Drawing.Color.Transparent
        Me.rateHero.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rateHero.EmptyColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.rateHero.FilledColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rateHero.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.rateHero.HoverColor = System.Drawing.Color.Empty
        Me.rateHero.Location = New System.Drawing.Point(24, 298)
        Me.rateHero.Name = "rateHero"
        Me.rateHero.SecondaryColor = System.Drawing.Color.Empty
        Me.rateHero.Size = New System.Drawing.Size(111, 23)
        Me.rateHero.StarSize = 18
        Me.rateHero.TabIndex = 3
        Me.rateHero.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rateHero.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rateHero.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rateHero.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.rateHero.Value = 5.0!
        '
        'lblHRes
        '
        Me.lblHRes.AnimationColor = System.Drawing.Color.Empty
        Me.lblHRes.BackGradientColor = System.Drawing.Color.Empty
        Me.lblHRes.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblHRes.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblHRes.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblHRes.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblHRes.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(228, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblHRes.GlowColor = System.Drawing.Color.Empty
        Me.lblHRes.HighlightColor = System.Drawing.Color.Empty
        Me.lblHRes.LineColor = System.Drawing.Color.Empty
        Me.lblHRes.LineGradientColor = System.Drawing.Color.Empty
        Me.lblHRes.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblHRes.Location = New System.Drawing.Point(142, 298)
        Me.lblHRes.Name = "lblHRes"
        Me.lblHRes.OutlineColor = System.Drawing.Color.Empty
        Me.lblHRes.ShadowColor = System.Drawing.Color.Empty
        Me.lblHRes.Size = New System.Drawing.Size(137, 23)
        Me.lblHRes.TabIndex = 4
        Me.lblHRes.Text = "5120 x 2880  -  4.2 MB"
        Me.lblHRes.TextGradientColor = System.Drawing.Color.Empty
        Me.lblHRes.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblHRes.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblHRes.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblHRes.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnSetWall
        '
        Me.btnSetWall.BackColor = System.Drawing.Color.Transparent
        Me.btnSetWall.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnSetWall.BorderRadius = 22
        Me.btnSetWall.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnSetWall.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnSetWall.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnSetWall.FillColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.btnSetWall.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.btnSetWall.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Bold)
        Me.btnSetWall.ForeColor = System.Drawing.Color.White
        Me.btnSetWall.HoverColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.btnSetWall.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(167, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.btnSetWall.HoverTextColor = System.Drawing.Color.Empty
        Me.btnSetWall.Location = New System.Drawing.Point(514, 286)
        Me.btnSetWall.Name = "btnSetWall"
        Me.btnSetWall.PressedColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.btnSetWall.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.btnSetWall.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnSetWall.Size = New System.Drawing.Size(180, 38)
        Me.btnSetWall.TabIndex = 5
        Me.btnSetWall.Text = "Set as wallpaper"
        Me.btnSetWall.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnSetWall.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnSetWall.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnSetWall.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnHeart
        '
        Me.btnHeart.BackColor = System.Drawing.Color.Transparent
        Me.btnHeart.BadgeBorderColor = System.Drawing.Color.White
        Me.btnHeart.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnHeart.BadgeTextColor = System.Drawing.Color.White
        Me.btnHeart.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnHeart.BorderRadius = 9999
        Me.btnHeart.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.btnHeart.CheckedRingColor = System.Drawing.Color.Empty
        Me.btnHeart.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.btnHeart.Circular = True
        Me.btnHeart.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnHeart.ClipImage = True
        Me.btnHeart.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHeart.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnHeart.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnHeart.FillColor = System.Drawing.Color.Transparent
        Me.btnHeart.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.btnHeart.ForeColor = System.Drawing.Color.White
        Me.btnHeart.HoverColor = System.Drawing.Color.Transparent
        Me.btnHeart.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnHeart.HoverRingColor = System.Drawing.Color.Empty
        Me.btnHeart.HoverRingColor2 = System.Drawing.Color.Empty
        Me.btnHeart.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.btnHeart.ImagePadding = 0
        Me.btnHeart.Location = New System.Drawing.Point(669, 23)
        Me.btnHeart.Name = "btnHeart"
        Me.btnHeart.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.btnHeart.PressedColor = System.Drawing.Color.Transparent
        Me.btnHeart.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnHeart.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnHeart.RingColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnHeart.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.btnHeart.RingThickness = 2
        Me.btnHeart.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnHeart.Size = New System.Drawing.Size(38, 38)
        Me.btnHeart.TabIndex = 6
        Me.btnHeart.Text = "Fav"
        Me.btnHeart.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnHeart.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnHeart.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnHeart.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'heroL1
        '
        Me.heroL1.BackColor = System.Drawing.Color.Transparent
        Me.heroL1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.heroL1.BorderGradientColor = System.Drawing.Color.Empty
        Me.heroL1.BorderRadius = 28
        Me.heroL1.EndColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.heroL1.GradientAngle = 60.0!
        Me.heroL1.Location = New System.Drawing.Point(50, 26)
        Me.heroL1.Name = "heroL1"
        Me.heroL1.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.heroL1.Preset = monstermcGuiDll.MGradientPreset.Midnight
        Me.heroL1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.heroL1.Size = New System.Drawing.Size(682, 340)
        Me.heroL1.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.heroL1.StartColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.heroL1.TabIndex = 1
        Me.heroL1.VignetteColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        '
        'heroL2
        '
        Me.heroL2.BackColor = System.Drawing.Color.Transparent
        Me.heroL2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.heroL2.BorderGradientColor = System.Drawing.Color.Empty
        Me.heroL2.BorderRadius = 26
        Me.heroL2.EndColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.heroL2.GradientAngle = 60.0!
        Me.heroL2.Location = New System.Drawing.Point(72, 10)
        Me.heroL2.Name = "heroL2"
        Me.heroL2.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.heroL2.Preset = monstermcGuiDll.MGradientPreset.Ocean
        Me.heroL2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.heroL2.Size = New System.Drawing.Size(638, 340)
        Me.heroL2.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.heroL2.StartColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.heroL2.TabIndex = 2
        Me.heroL2.VignetteColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        '
        'lblTrend
        '
        Me.lblTrend.AnimationColor = System.Drawing.Color.Empty
        Me.lblTrend.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTrend.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTrend.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTrend.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTrend.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.lblTrend.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblTrend.GlowColor = System.Drawing.Color.Empty
        Me.lblTrend.HighlightColor = System.Drawing.Color.Empty
        Me.lblTrend.LineColor = System.Drawing.Color.Empty
        Me.lblTrend.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTrend.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTrend.Location = New System.Drawing.Point(27, 404)
        Me.lblTrend.Name = "lblTrend"
        Me.lblTrend.OutlineColor = System.Drawing.Color.Empty
        Me.lblTrend.ShadowColor = System.Drawing.Color.Empty
        Me.lblTrend.Size = New System.Drawing.Size(257, 26)
        Me.lblTrend.TabIndex = 3
        Me.lblTrend.Text = "Trending now"
        Me.lblTrend.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTrend.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTrend.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTrend.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTrend.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chip0
        '
        Me.chip0.BackColor = System.Drawing.Color.Transparent
        Me.chip0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chip0.BorderRadius = 14
        Me.chip0.Checkable = True
        Me.chip0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chip0.CloseColor = System.Drawing.Color.Empty
        Me.chip0.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chip0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chip0.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.chip0.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip0.ForeColor = System.Drawing.Color.White
        Me.chip0.HoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chip0.ImageSize = 18
        Me.chip0.ImageSpacing = 6
        Me.chip0.Location = New System.Drawing.Point(429, 406)
        Me.chip0.Name = "chip0"
        Me.chip0.PressedColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.chip0.Selected = True
        Me.chip0.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.chip0.SelectedTextColor = System.Drawing.Color.White
        Me.chip0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip0.Size = New System.Drawing.Size(60, 24)
        Me.chip0.TabIndex = 4
        Me.chip0.Text = "All"
        Me.chip0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chip0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chip0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chip1
        '
        Me.chip1.BackColor = System.Drawing.Color.Transparent
        Me.chip1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chip1.BorderRadius = 14
        Me.chip1.Checkable = True
        Me.chip1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chip1.CloseColor = System.Drawing.Color.Empty
        Me.chip1.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chip1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chip1.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.chip1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip1.ForeColor = System.Drawing.Color.White
        Me.chip1.HoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chip1.ImageSize = 18
        Me.chip1.ImageSpacing = 6
        Me.chip1.Location = New System.Drawing.Point(494, 406)
        Me.chip1.Name = "chip1"
        Me.chip1.PressedColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.chip1.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.chip1.SelectedTextColor = System.Drawing.Color.White
        Me.chip1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip1.Size = New System.Drawing.Size(60, 24)
        Me.chip1.TabIndex = 5
        Me.chip1.Text = "Nature"
        Me.chip1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chip1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chip1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chip2
        '
        Me.chip2.BackColor = System.Drawing.Color.Transparent
        Me.chip2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chip2.BorderRadius = 14
        Me.chip2.Checkable = True
        Me.chip2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chip2.CloseColor = System.Drawing.Color.Empty
        Me.chip2.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chip2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chip2.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.chip2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip2.ForeColor = System.Drawing.Color.White
        Me.chip2.HoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chip2.ImageSize = 18
        Me.chip2.ImageSpacing = 6
        Me.chip2.Location = New System.Drawing.Point(559, 406)
        Me.chip2.Name = "chip2"
        Me.chip2.PressedColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.chip2.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.chip2.SelectedTextColor = System.Drawing.Color.White
        Me.chip2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip2.Size = New System.Drawing.Size(60, 24)
        Me.chip2.TabIndex = 6
        Me.chip2.Text = "Abstract"
        Me.chip2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chip2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chip2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chip3
        '
        Me.chip3.BackColor = System.Drawing.Color.Transparent
        Me.chip3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chip3.BorderRadius = 14
        Me.chip3.Checkable = True
        Me.chip3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chip3.CloseColor = System.Drawing.Color.Empty
        Me.chip3.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chip3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chip3.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.chip3.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip3.ForeColor = System.Drawing.Color.White
        Me.chip3.HoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chip3.ImageSize = 18
        Me.chip3.ImageSpacing = 6
        Me.chip3.Location = New System.Drawing.Point(624, 406)
        Me.chip3.Name = "chip3"
        Me.chip3.PressedColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.chip3.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.chip3.SelectedTextColor = System.Drawing.Color.White
        Me.chip3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip3.Size = New System.Drawing.Size(60, 24)
        Me.chip3.TabIndex = 7
        Me.chip3.Text = "Space"
        Me.chip3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chip3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chip3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chip4
        '
        Me.chip4.BackColor = System.Drawing.Color.Transparent
        Me.chip4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chip4.BorderRadius = 14
        Me.chip4.Checkable = True
        Me.chip4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chip4.CloseColor = System.Drawing.Color.Empty
        Me.chip4.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip4.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chip4.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chip4.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.chip4.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip4.ForeColor = System.Drawing.Color.White
        Me.chip4.HoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chip4.ImageSize = 18
        Me.chip4.ImageSpacing = 6
        Me.chip4.Location = New System.Drawing.Point(689, 406)
        Me.chip4.Name = "chip4"
        Me.chip4.PressedColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.chip4.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.chip4.SelectedTextColor = System.Drawing.Color.White
        Me.chip4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip4.Size = New System.Drawing.Size(60, 24)
        Me.chip4.TabIndex = 8
        Me.chip4.Text = "Dark"
        Me.chip4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chip4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chip4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'th0
        '
        Me.th0.BackColor = System.Drawing.Color.Transparent
        Me.th0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.th0.BorderGradientColor = System.Drawing.Color.Empty
        Me.th0.BorderRadius = 16
        Me.th0.EndColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.th0.Location = New System.Drawing.Point(14, 430)
        Me.th0.Name = "th0"
        Me.th0.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.th0.Preset = monstermcGuiDll.MGradientPreset.Sunset
        Me.th0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.th0.ShadowOffsetY = 8
        Me.th0.ShadowSize = 16
        Me.th0.ShowShadow = True
        Me.th0.ShowSpotlight = True
        Me.th0.Size = New System.Drawing.Size(165, 118)
        Me.th0.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.th0.SpotlightRadius = 90
        Me.th0.StartColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.th0.TabIndex = 9
        Me.th0.VignetteColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        '
        'tn0
        '
        Me.tn0.AnimationColor = System.Drawing.Color.Empty
        Me.tn0.BackGradientColor = System.Drawing.Color.Empty
        Me.tn0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tn0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tn0.DisabledForeColor = System.Drawing.Color.Empty
        Me.tn0.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.tn0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.tn0.GlowColor = System.Drawing.Color.Empty
        Me.tn0.HighlightColor = System.Drawing.Color.Empty
        Me.tn0.LineColor = System.Drawing.Color.Empty
        Me.tn0.LineGradientColor = System.Drawing.Color.Empty
        Me.tn0.LinkHoverColor = System.Drawing.Color.Empty
        Me.tn0.Location = New System.Drawing.Point(29, 549)
        Me.tn0.Name = "tn0"
        Me.tn0.OutlineColor = System.Drawing.Color.Empty
        Me.tn0.ShadowColor = System.Drawing.Color.Empty
        Me.tn0.Size = New System.Drawing.Size(134, 19)
        Me.tn0.TabIndex = 10
        Me.tn0.Text = "Golden Hour"
        Me.tn0.TextGradientColor = System.Drawing.Color.Empty
        Me.tn0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tn0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tn0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tn0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tr0
        '
        Me.tr0.AnimationColor = System.Drawing.Color.Empty
        Me.tr0.BackGradientColor = System.Drawing.Color.Empty
        Me.tr0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tr0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tr0.DisabledForeColor = System.Drawing.Color.Empty
        Me.tr0.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.tr0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.tr0.GlowColor = System.Drawing.Color.Empty
        Me.tr0.HighlightColor = System.Drawing.Color.Empty
        Me.tr0.LineColor = System.Drawing.Color.Empty
        Me.tr0.LineGradientColor = System.Drawing.Color.Empty
        Me.tr0.LinkHoverColor = System.Drawing.Color.Empty
        Me.tr0.Location = New System.Drawing.Point(29, 569)
        Me.tr0.Name = "tr0"
        Me.tr0.OutlineColor = System.Drawing.Color.Empty
        Me.tr0.ShadowColor = System.Drawing.Color.Empty
        Me.tr0.Size = New System.Drawing.Size(134, 16)
        Me.tr0.TabIndex = 11
        Me.tr0.Text = "3840 x 2160"
        Me.tr0.TextGradientColor = System.Drawing.Color.Empty
        Me.tr0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tr0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tr0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tr0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'th1
        '
        Me.th1.BackColor = System.Drawing.Color.Transparent
        Me.th1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.th1.BorderGradientColor = System.Drawing.Color.Empty
        Me.th1.BorderRadius = 16
        Me.th1.EndColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.th1.GradientType = monstermcGuiDll.MGradientType.Radial
        Me.th1.Location = New System.Drawing.Point(161, 430)
        Me.th1.Name = "th1"
        Me.th1.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.th1.Preset = monstermcGuiDll.MGradientPreset.Fire
        Me.th1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.th1.ShadowOffsetY = 8
        Me.th1.ShadowSize = 16
        Me.th1.ShowShadow = True
        Me.th1.ShowSpotlight = True
        Me.th1.Size = New System.Drawing.Size(165, 118)
        Me.th1.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.th1.SpotlightRadius = 90
        Me.th1.StartColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.th1.TabIndex = 12
        Me.th1.VignetteColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        '
        'tn1
        '
        Me.tn1.AnimationColor = System.Drawing.Color.Empty
        Me.tn1.BackGradientColor = System.Drawing.Color.Empty
        Me.tn1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tn1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tn1.DisabledForeColor = System.Drawing.Color.Empty
        Me.tn1.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.tn1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.tn1.GlowColor = System.Drawing.Color.Empty
        Me.tn1.HighlightColor = System.Drawing.Color.Empty
        Me.tn1.LineColor = System.Drawing.Color.Empty
        Me.tn1.LineGradientColor = System.Drawing.Color.Empty
        Me.tn1.LinkHoverColor = System.Drawing.Color.Empty
        Me.tn1.Location = New System.Drawing.Point(177, 549)
        Me.tn1.Name = "tn1"
        Me.tn1.OutlineColor = System.Drawing.Color.Empty
        Me.tn1.ShadowColor = System.Drawing.Color.Empty
        Me.tn1.Size = New System.Drawing.Size(134, 19)
        Me.tn1.TabIndex = 13
        Me.tn1.Text = "Ember Glow"
        Me.tn1.TextGradientColor = System.Drawing.Color.Empty
        Me.tn1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tn1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tn1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tn1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tr1
        '
        Me.tr1.AnimationColor = System.Drawing.Color.Empty
        Me.tr1.BackGradientColor = System.Drawing.Color.Empty
        Me.tr1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tr1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tr1.DisabledForeColor = System.Drawing.Color.Empty
        Me.tr1.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.tr1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.tr1.GlowColor = System.Drawing.Color.Empty
        Me.tr1.HighlightColor = System.Drawing.Color.Empty
        Me.tr1.LineColor = System.Drawing.Color.Empty
        Me.tr1.LineGradientColor = System.Drawing.Color.Empty
        Me.tr1.LinkHoverColor = System.Drawing.Color.Empty
        Me.tr1.Location = New System.Drawing.Point(177, 569)
        Me.tr1.Name = "tr1"
        Me.tr1.OutlineColor = System.Drawing.Color.Empty
        Me.tr1.ShadowColor = System.Drawing.Color.Empty
        Me.tr1.Size = New System.Drawing.Size(134, 16)
        Me.tr1.TabIndex = 14
        Me.tr1.Text = "5120 x 2880"
        Me.tr1.TextGradientColor = System.Drawing.Color.Empty
        Me.tr1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tr1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tr1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tr1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'th2
        '
        Me.th2.BackColor = System.Drawing.Color.Transparent
        Me.th2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.th2.BorderGradientColor = System.Drawing.Color.Empty
        Me.th2.BorderRadius = 16
        Me.th2.EndColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.th2.GradientType = monstermcGuiDll.MGradientType.Conic
        Me.th2.Location = New System.Drawing.Point(309, 430)
        Me.th2.Name = "th2"
        Me.th2.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.th2.Preset = monstermcGuiDll.MGradientPreset.Mint
        Me.th2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.th2.ShadowOffsetY = 8
        Me.th2.ShadowSize = 16
        Me.th2.ShowShadow = True
        Me.th2.ShowSpotlight = True
        Me.th2.Size = New System.Drawing.Size(165, 118)
        Me.th2.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.th2.SpotlightRadius = 90
        Me.th2.StartColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.th2.TabIndex = 15
        Me.th2.VignetteColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        '
        'tn2
        '
        Me.tn2.AnimationColor = System.Drawing.Color.Empty
        Me.tn2.BackGradientColor = System.Drawing.Color.Empty
        Me.tn2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tn2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tn2.DisabledForeColor = System.Drawing.Color.Empty
        Me.tn2.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.tn2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.tn2.GlowColor = System.Drawing.Color.Empty
        Me.tn2.HighlightColor = System.Drawing.Color.Empty
        Me.tn2.LineColor = System.Drawing.Color.Empty
        Me.tn2.LineGradientColor = System.Drawing.Color.Empty
        Me.tn2.LinkHoverColor = System.Drawing.Color.Empty
        Me.tn2.Location = New System.Drawing.Point(324, 549)
        Me.tn2.Name = "tn2"
        Me.tn2.OutlineColor = System.Drawing.Color.Empty
        Me.tn2.ShadowColor = System.Drawing.Color.Empty
        Me.tn2.Size = New System.Drawing.Size(134, 19)
        Me.tn2.TabIndex = 16
        Me.tn2.Text = "Mint Swirl"
        Me.tn2.TextGradientColor = System.Drawing.Color.Empty
        Me.tn2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tn2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tn2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tn2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tr2
        '
        Me.tr2.AnimationColor = System.Drawing.Color.Empty
        Me.tr2.BackGradientColor = System.Drawing.Color.Empty
        Me.tr2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tr2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tr2.DisabledForeColor = System.Drawing.Color.Empty
        Me.tr2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.tr2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.tr2.GlowColor = System.Drawing.Color.Empty
        Me.tr2.HighlightColor = System.Drawing.Color.Empty
        Me.tr2.LineColor = System.Drawing.Color.Empty
        Me.tr2.LineGradientColor = System.Drawing.Color.Empty
        Me.tr2.LinkHoverColor = System.Drawing.Color.Empty
        Me.tr2.Location = New System.Drawing.Point(324, 569)
        Me.tr2.Name = "tr2"
        Me.tr2.OutlineColor = System.Drawing.Color.Empty
        Me.tr2.ShadowColor = System.Drawing.Color.Empty
        Me.tr2.Size = New System.Drawing.Size(134, 16)
        Me.tr2.TabIndex = 17
        Me.tr2.Text = "3840 x 2160"
        Me.tr2.TextGradientColor = System.Drawing.Color.Empty
        Me.tr2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tr2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tr2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tr2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'th3
        '
        Me.th3.BackColor = System.Drawing.Color.Transparent
        Me.th3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.th3.BorderGradientColor = System.Drawing.Color.Empty
        Me.th3.BorderRadius = 16
        Me.th3.EndColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.th3.GradientAngle = 120.0!
        Me.th3.Location = New System.Drawing.Point(456, 430)
        Me.th3.Name = "th3"
        Me.th3.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.th3.Preset = monstermcGuiDll.MGradientPreset.Candy
        Me.th3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.th3.ShadowOffsetY = 8
        Me.th3.ShadowSize = 16
        Me.th3.ShowShadow = True
        Me.th3.ShowSpotlight = True
        Me.th3.Size = New System.Drawing.Size(165, 118)
        Me.th3.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.th3.SpotlightRadius = 90
        Me.th3.StartColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.th3.TabIndex = 18
        Me.th3.VignetteColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        '
        'tn3
        '
        Me.tn3.AnimationColor = System.Drawing.Color.Empty
        Me.tn3.BackGradientColor = System.Drawing.Color.Empty
        Me.tn3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tn3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tn3.DisabledForeColor = System.Drawing.Color.Empty
        Me.tn3.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.tn3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.tn3.GlowColor = System.Drawing.Color.Empty
        Me.tn3.HighlightColor = System.Drawing.Color.Empty
        Me.tn3.LineColor = System.Drawing.Color.Empty
        Me.tn3.LineGradientColor = System.Drawing.Color.Empty
        Me.tn3.LinkHoverColor = System.Drawing.Color.Empty
        Me.tn3.Location = New System.Drawing.Point(471, 549)
        Me.tn3.Name = "tn3"
        Me.tn3.OutlineColor = System.Drawing.Color.Empty
        Me.tn3.ShadowColor = System.Drawing.Color.Empty
        Me.tn3.Size = New System.Drawing.Size(134, 19)
        Me.tn3.TabIndex = 19
        Me.tn3.Text = "Cotton Sky"
        Me.tn3.TextGradientColor = System.Drawing.Color.Empty
        Me.tn3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tn3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tn3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tn3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tr3
        '
        Me.tr3.AnimationColor = System.Drawing.Color.Empty
        Me.tr3.BackGradientColor = System.Drawing.Color.Empty
        Me.tr3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tr3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tr3.DisabledForeColor = System.Drawing.Color.Empty
        Me.tr3.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.tr3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.tr3.GlowColor = System.Drawing.Color.Empty
        Me.tr3.HighlightColor = System.Drawing.Color.Empty
        Me.tr3.LineColor = System.Drawing.Color.Empty
        Me.tr3.LineGradientColor = System.Drawing.Color.Empty
        Me.tr3.LinkHoverColor = System.Drawing.Color.Empty
        Me.tr3.Location = New System.Drawing.Point(471, 569)
        Me.tr3.Name = "tr3"
        Me.tr3.OutlineColor = System.Drawing.Color.Empty
        Me.tr3.ShadowColor = System.Drawing.Color.Empty
        Me.tr3.Size = New System.Drawing.Size(134, 16)
        Me.tr3.TabIndex = 20
        Me.tr3.Text = "2560 x 1440"
        Me.tr3.TextGradientColor = System.Drawing.Color.Empty
        Me.tr3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tr3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tr3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tr3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'th4
        '
        Me.th4.BackColor = System.Drawing.Color.Transparent
        Me.th4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.th4.BorderGradientColor = System.Drawing.Color.Empty
        Me.th4.BorderRadius = 16
        Me.th4.EndColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.th4.GradientType = monstermcGuiDll.MGradientType.Diamond
        Me.th4.Location = New System.Drawing.Point(603, 430)
        Me.th4.Name = "th4"
        Me.th4.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.th4.Preset = monstermcGuiDll.MGradientPreset.Gold
        Me.th4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.th4.ShadowOffsetY = 8
        Me.th4.ShadowSize = 16
        Me.th4.ShowShadow = True
        Me.th4.ShowSpotlight = True
        Me.th4.Size = New System.Drawing.Size(165, 118)
        Me.th4.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.th4.SpotlightRadius = 90
        Me.th4.StartColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.th4.TabIndex = 21
        Me.th4.VignetteColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        '
        'tn4
        '
        Me.tn4.AnimationColor = System.Drawing.Color.Empty
        Me.tn4.BackGradientColor = System.Drawing.Color.Empty
        Me.tn4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tn4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tn4.DisabledForeColor = System.Drawing.Color.Empty
        Me.tn4.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.tn4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.tn4.GlowColor = System.Drawing.Color.Empty
        Me.tn4.HighlightColor = System.Drawing.Color.Empty
        Me.tn4.LineColor = System.Drawing.Color.Empty
        Me.tn4.LineGradientColor = System.Drawing.Color.Empty
        Me.tn4.LinkHoverColor = System.Drawing.Color.Empty
        Me.tn4.Location = New System.Drawing.Point(619, 549)
        Me.tn4.Name = "tn4"
        Me.tn4.OutlineColor = System.Drawing.Color.Empty
        Me.tn4.ShadowColor = System.Drawing.Color.Empty
        Me.tn4.Size = New System.Drawing.Size(134, 19)
        Me.tn4.TabIndex = 22
        Me.tn4.Text = "Gold Dust"
        Me.tn4.TextGradientColor = System.Drawing.Color.Empty
        Me.tn4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tn4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tn4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tn4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tr4
        '
        Me.tr4.AnimationColor = System.Drawing.Color.Empty
        Me.tr4.BackGradientColor = System.Drawing.Color.Empty
        Me.tr4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tr4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tr4.DisabledForeColor = System.Drawing.Color.Empty
        Me.tr4.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.tr4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.tr4.GlowColor = System.Drawing.Color.Empty
        Me.tr4.HighlightColor = System.Drawing.Color.Empty
        Me.tr4.LineColor = System.Drawing.Color.Empty
        Me.tr4.LineGradientColor = System.Drawing.Color.Empty
        Me.tr4.LinkHoverColor = System.Drawing.Color.Empty
        Me.tr4.Location = New System.Drawing.Point(619, 569)
        Me.tr4.Name = "tr4"
        Me.tr4.OutlineColor = System.Drawing.Color.Empty
        Me.tr4.ShadowColor = System.Drawing.Color.Empty
        Me.tr4.Size = New System.Drawing.Size(134, 16)
        Me.tr4.TabIndex = 23
        Me.tr4.Text = "3840 x 2160"
        Me.tr4.TextGradientColor = System.Drawing.Color.Empty
        Me.tr4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tr4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tr4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tr4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardAuto
        '
        Me.cardAuto.BackColor = System.Drawing.Color.Transparent
        Me.cardAuto.BorderColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.cardAuto.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardAuto.BorderRadius = 18
        Me.cardAuto.Controls.Add(Me.lblAuto)
        Me.cardAuto.Controls.Add(Me.lblAuto2)
        Me.cardAuto.Controls.Add(Me.swAuto)
        Me.cardAuto.Controls.Add(Me.cmbEvery)
        Me.cardAuto.Controls.Add(Me.dlWall)
        Me.cardAuto.FillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.cardAuto.FillGradientColor = System.Drawing.Color.Empty
        Me.cardAuto.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardAuto.HoverFillColor = System.Drawing.Color.Empty
        Me.cardAuto.Location = New System.Drawing.Point(27, 593)
        Me.cardAuto.Name = "cardAuto"
        Me.cardAuto.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardAuto.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardAuto.Size = New System.Drawing.Size(727, 83)
        Me.cardAuto.TabIndex = 24
        '
        'lblAuto
        '
        Me.lblAuto.AnimationColor = System.Drawing.Color.Empty
        Me.lblAuto.BackGradientColor = System.Drawing.Color.Empty
        Me.lblAuto.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblAuto.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblAuto.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblAuto.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Bold)
        Me.lblAuto.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblAuto.GlowColor = System.Drawing.Color.Empty
        Me.lblAuto.HighlightColor = System.Drawing.Color.Empty
        Me.lblAuto.LineColor = System.Drawing.Color.Empty
        Me.lblAuto.LineGradientColor = System.Drawing.Color.Empty
        Me.lblAuto.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblAuto.Location = New System.Drawing.Point(19, 12)
        Me.lblAuto.Name = "lblAuto"
        Me.lblAuto.OutlineColor = System.Drawing.Color.Empty
        Me.lblAuto.ShadowColor = System.Drawing.Color.Empty
        Me.lblAuto.Size = New System.Drawing.Size(206, 21)
        Me.lblAuto.TabIndex = 0
        Me.lblAuto.Text = "Auto change wallpaper"
        Me.lblAuto.TextGradientColor = System.Drawing.Color.Empty
        Me.lblAuto.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblAuto.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblAuto.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblAuto.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblAuto2
        '
        Me.lblAuto2.AnimationColor = System.Drawing.Color.Empty
        Me.lblAuto2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblAuto2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblAuto2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblAuto2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblAuto2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblAuto2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblAuto2.GlowColor = System.Drawing.Color.Empty
        Me.lblAuto2.HighlightColor = System.Drawing.Color.Empty
        Me.lblAuto2.LineColor = System.Drawing.Color.Empty
        Me.lblAuto2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblAuto2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblAuto2.Location = New System.Drawing.Point(19, 35)
        Me.lblAuto2.Name = "lblAuto2"
        Me.lblAuto2.OutlineColor = System.Drawing.Color.Empty
        Me.lblAuto2.ShadowColor = System.Drawing.Color.Empty
        Me.lblAuto2.Size = New System.Drawing.Size(223, 17)
        Me.lblAuto2.TabIndex = 1
        Me.lblAuto2.Text = "Pick a new picture on a schedule"
        Me.lblAuto2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblAuto2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblAuto2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblAuto2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblAuto2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swAuto
        '
        Me.swAuto.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swAuto.Checked = True
        Me.swAuto.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swAuto.GlowColor = System.Drawing.Color.Empty
        Me.swAuto.LabelColor = System.Drawing.Color.Empty
        Me.swAuto.Location = New System.Drawing.Point(19, 54)
        Me.swAuto.Name = "swAuto"
        Me.swAuto.Size = New System.Drawing.Size(51, 23)
        Me.swAuto.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swAuto.SwitchWidth = 50
        Me.swAuto.TabIndex = 2
        Me.swAuto.TextColor = System.Drawing.Color.White
        Me.swAuto.ThumbColorOff = System.Drawing.Color.White
        Me.swAuto.ThumbColorOn = System.Drawing.Color.Empty
        Me.swAuto.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swAuto.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swAuto.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swAuto.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swAuto.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.swAuto.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cmbEvery
        '
        Me.cmbEvery.ArrowColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.cmbEvery.BackColor = System.Drawing.Color.Transparent
        Me.cmbEvery.BorderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.cmbEvery.BorderRadius = 12
        Me.cmbEvery.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cmbEvery.ComboStyle = monstermcGuiDll.MComboStyle.Filled
        Me.cmbEvery.DescriptionColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.cmbEvery.DropDownBackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cmbEvery.DropDownBorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.cmbEvery.FieldColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.cmbEvery.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbEvery.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cmbEvery.ForeColor = System.Drawing.Color.White
        Me.cmbEvery.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.cmbEvery.ItemHoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(86, Byte), Integer))
        MComboItem1.Accent = System.Drawing.Color.Empty
        MComboItem1.Image = Nothing
        MComboItem1.Text = "Every 15 minutes"
        MComboItem2.Accent = System.Drawing.Color.Empty
        MComboItem2.Image = Nothing
        MComboItem2.Text = "Every hour"
        MComboItem3.Accent = System.Drawing.Color.Empty
        MComboItem3.Image = Nothing
        MComboItem3.Text = "Every day"
        Me.cmbEvery.Items.AddRange(New monstermcGuiDll.MComboItem() {MComboItem1, MComboItem2, MComboItem3})
        Me.cmbEvery.ItemSelectedColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.cmbEvery.ItemTextColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.cmbEvery.Location = New System.Drawing.Point(274, 23)
        Me.cmbEvery.Name = "cmbEvery"
        Me.cmbEvery.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.cmbEvery.SelectedIndex = 1
        Me.cmbEvery.SelectedItemTextColor = System.Drawing.Color.White
        Me.cmbEvery.Size = New System.Drawing.Size(197, 38)
        Me.cmbEvery.TabIndex = 3
        Me.cmbEvery.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cmbEvery.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cmbEvery.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmbEvery.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'dlWall
        '
        Me.dlWall.BackColorButton = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.dlWall.BackColorButton2 = System.Drawing.Color.Empty
        Me.dlWall.BackColorProgress = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.dlWall.BorderColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dlWall.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.dlWall.CompletedColor = System.Drawing.Color.FromArgb(CType(CType(187, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.dlWall.CornerRadius = 14
        Me.dlWall.DefaultTextColor = System.Drawing.Color.White
        Me.dlWall.DoneBackColor = System.Drawing.Color.Empty
        Me.dlWall.DownTextColor = System.Drawing.Color.White
        Me.dlWall.FailedColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(202, Byte), Integer))
        Me.dlWall.ForColorProgress = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dlWall.Location = New System.Drawing.Point(497, 23)
        Me.dlWall.Name = "dlWall"
        Me.dlWall.ShowIcon = True
        Me.dlWall.Size = New System.Drawing.Size(209, 38)
        Me.dlWall.TabIndex = 4
        Me.dlWall.TextIdle = "Download pack  -  120 pictures"
        Me.dlWall.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.dlWall.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.dlWall.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dlWall.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardPrev
        '
        Me.cardPrev.BackColor = System.Drawing.Color.Transparent
        Me.cardPrev.BorderColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.cardPrev.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardPrev.BorderRadius = 18
        Me.cardPrev.Controls.Add(Me.lblPrevT)
        Me.cardPrev.Controls.Add(Me.pPrev)
        Me.cardPrev.Controls.Add(Me.mon)
        Me.cardPrev.Controls.Add(Me.standN)
        Me.cardPrev.Controls.Add(Me.standB)
        Me.cardPrev.Controls.Add(Me.lblPrevS)
        Me.cardPrev.FillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.cardPrev.FillGradientColor = System.Drawing.Color.Empty
        Me.cardPrev.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardPrev.HoverFillColor = System.Drawing.Color.Empty
        Me.cardPrev.Location = New System.Drawing.Point(778, 14)
        Me.cardPrev.Name = "cardPrev"
        Me.cardPrev.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardPrev.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardPrev.Size = New System.Drawing.Size(394, 283)
        Me.cardPrev.TabIndex = 25
        '
        'lblPrevT
        '
        Me.lblPrevT.AnimationColor = System.Drawing.Color.Empty
        Me.lblPrevT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPrevT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPrevT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPrevT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPrevT.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblPrevT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblPrevT.GlowColor = System.Drawing.Color.Empty
        Me.lblPrevT.HighlightColor = System.Drawing.Color.Empty
        Me.lblPrevT.LineColor = System.Drawing.Color.Empty
        Me.lblPrevT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPrevT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPrevT.Location = New System.Drawing.Point(21, 12)
        Me.lblPrevT.Name = "lblPrevT"
        Me.lblPrevT.OutlineColor = System.Drawing.Color.Empty
        Me.lblPrevT.ShadowColor = System.Drawing.Color.Empty
        Me.lblPrevT.Size = New System.Drawing.Size(206, 23)
        Me.lblPrevT.TabIndex = 0
        Me.lblPrevT.Text = "Live preview"
        Me.lblPrevT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPrevT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPrevT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPrevT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPrevT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pPrev
        '
        Me.pPrev.AnimationColor = System.Drawing.Color.Empty
        Me.pPrev.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pPrev.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pPrev.BorderRadius = 12
        Me.pPrev.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pPrev.DisabledForeColor = System.Drawing.Color.Empty
        Me.pPrev.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pPrev.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pPrev.GlowColor = System.Drawing.Color.Empty
        Me.pPrev.HighlightColor = System.Drawing.Color.Empty
        Me.pPrev.LineColor = System.Drawing.Color.Empty
        Me.pPrev.LineGradientColor = System.Drawing.Color.Empty
        Me.pPrev.LinkHoverColor = System.Drawing.Color.Empty
        Me.pPrev.Location = New System.Drawing.Point(300, 14)
        Me.pPrev.Name = "pPrev"
        Me.pPrev.OutlineColor = System.Drawing.Color.Empty
        Me.pPrev.ShadowColor = System.Drawing.Color.Empty
        Me.pPrev.Size = New System.Drawing.Size(75, 21)
        Me.pPrev.TabIndex = 1
        Me.pPrev.Text = "On desktop"
        Me.pPrev.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pPrev.TextGradientColor = System.Drawing.Color.Empty
        Me.pPrev.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pPrev.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pPrev.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pPrev.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'mon
        '
        Me.mon.BackColor = System.Drawing.Color.Transparent
        Me.mon.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.mon.BorderGradientColor = System.Drawing.Color.Empty
        Me.mon.BorderRadius = 18
        Me.mon.BorderThickness = 2
        Me.mon.Controls.Add(Me.monScreen)
        Me.mon.Controls.Add(Me.tbar)
        Me.mon.FillColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(6, Byte), Integer), CType(CType(16, Byte), Integer))
        Me.mon.FillGradientColor = System.Drawing.Color.Empty
        Me.mon.HoverBorderColor = System.Drawing.Color.Empty
        Me.mon.HoverFillColor = System.Drawing.Color.Empty
        Me.mon.Location = New System.Drawing.Point(43, 45)
        Me.mon.Name = "mon"
        Me.mon.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.mon.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.mon.Size = New System.Drawing.Size(309, 185)
        Me.mon.TabIndex = 2
        '
        'monScreen
        '
        Me.monScreen.BackColor = System.Drawing.Color.Transparent
        Me.monScreen.BorderColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.monScreen.BorderGradientColor = System.Drawing.Color.Empty
        Me.monScreen.EndColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.monScreen.GradientType = monstermcGuiDll.MGradientType.Radial
        Me.monScreen.Location = New System.Drawing.Point(9, 9)
        Me.monScreen.Name = "monScreen"
        Me.monScreen.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.monScreen.Preset = monstermcGuiDll.MGradientPreset.Aurora
        Me.monScreen.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.monScreen.Size = New System.Drawing.Size(291, 146)
        Me.monScreen.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.monScreen.StartColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.monScreen.TabIndex = 0
        Me.monScreen.VignetteColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        '
        'tbar
        '
        Me.tbar.BackColor = System.Drawing.Color.Transparent
        Me.tbar.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.tbar.BorderGradientColor = System.Drawing.Color.Empty
        Me.tbar.BorderRadius = 6
        Me.tbar.BorderThickness = 0
        Me.tbar.Controls.Add(Me.tbi0)
        Me.tbar.Controls.Add(Me.tbi1)
        Me.tbar.Controls.Add(Me.tbi2)
        Me.tbar.Controls.Add(Me.tbi3)
        Me.tbar.Controls.Add(Me.tbi4)
        Me.tbar.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(16, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.tbar.FillGradientColor = System.Drawing.Color.Empty
        Me.tbar.HoverBorderColor = System.Drawing.Color.Empty
        Me.tbar.HoverFillColor = System.Drawing.Color.Empty
        Me.tbar.Location = New System.Drawing.Point(9, 159)
        Me.tbar.Name = "tbar"
        Me.tbar.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.tbar.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbar.Size = New System.Drawing.Size(291, 17)
        Me.tbar.TabIndex = 1
        '
        'tbi0
        '
        Me.tbi0.BackColor = System.Drawing.Color.Transparent
        Me.tbi0.BadgeBorderColor = System.Drawing.Color.White
        Me.tbi0.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.tbi0.BadgeTextColor = System.Drawing.Color.White
        Me.tbi0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tbi0.BorderRadius = 9999
        Me.tbi0.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.tbi0.CheckedRingColor = System.Drawing.Color.Empty
        Me.tbi0.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.tbi0.Circular = True
        Me.tbi0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tbi0.ClipImage = True
        Me.tbi0.Cursor = System.Windows.Forms.Cursors.Hand
        Me.tbi0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tbi0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tbi0.FillColor = System.Drawing.Color.Transparent
        Me.tbi0.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.tbi0.ForeColor = System.Drawing.Color.White
        Me.tbi0.HoverColor = System.Drawing.Color.Transparent
        Me.tbi0.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tbi0.HoverRingColor = System.Drawing.Color.Empty
        Me.tbi0.HoverRingColor2 = System.Drawing.Color.Empty
        Me.tbi0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.tbi0.ImagePadding = 0
        Me.tbi0.Location = New System.Drawing.Point(7, 3)
        Me.tbi0.Name = "tbi0"
        Me.tbi0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.tbi0.PressedColor = System.Drawing.Color.Transparent
        Me.tbi0.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tbi0.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.tbi0.RingColor = System.Drawing.Color.White
        Me.tbi0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.tbi0.RingThickness = 2
        Me.tbi0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tbi0.ShowInitials = False
        Me.tbi0.Size = New System.Drawing.Size(12, 12)
        Me.tbi0.TabIndex = 0
        Me.tbi0.Text = " "
        Me.tbi0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tbi0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tbi0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tbi0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tbi1
        '
        Me.tbi1.BackColor = System.Drawing.Color.Transparent
        Me.tbi1.BadgeBorderColor = System.Drawing.Color.White
        Me.tbi1.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.tbi1.BadgeTextColor = System.Drawing.Color.White
        Me.tbi1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tbi1.BorderRadius = 9999
        Me.tbi1.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.tbi1.CheckedRingColor = System.Drawing.Color.Empty
        Me.tbi1.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.tbi1.Circular = True
        Me.tbi1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tbi1.ClipImage = True
        Me.tbi1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.tbi1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tbi1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tbi1.FillColor = System.Drawing.Color.Transparent
        Me.tbi1.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.tbi1.ForeColor = System.Drawing.Color.White
        Me.tbi1.HoverColor = System.Drawing.Color.Transparent
        Me.tbi1.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tbi1.HoverRingColor = System.Drawing.Color.Empty
        Me.tbi1.HoverRingColor2 = System.Drawing.Color.Empty
        Me.tbi1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.tbi1.ImagePadding = 0
        Me.tbi1.Location = New System.Drawing.Point(29, 3)
        Me.tbi1.Name = "tbi1"
        Me.tbi1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tbi1.PressedColor = System.Drawing.Color.Transparent
        Me.tbi1.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tbi1.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.tbi1.RingColor = System.Drawing.Color.White
        Me.tbi1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tbi1.RingThickness = 2
        Me.tbi1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tbi1.ShowInitials = False
        Me.tbi1.Size = New System.Drawing.Size(12, 12)
        Me.tbi1.TabIndex = 1
        Me.tbi1.Text = " "
        Me.tbi1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tbi1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tbi1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tbi1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tbi2
        '
        Me.tbi2.BackColor = System.Drawing.Color.Transparent
        Me.tbi2.BadgeBorderColor = System.Drawing.Color.White
        Me.tbi2.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.tbi2.BadgeTextColor = System.Drawing.Color.White
        Me.tbi2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tbi2.BorderRadius = 9999
        Me.tbi2.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.tbi2.CheckedRingColor = System.Drawing.Color.Empty
        Me.tbi2.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.tbi2.Circular = True
        Me.tbi2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tbi2.ClipImage = True
        Me.tbi2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.tbi2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tbi2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tbi2.FillColor = System.Drawing.Color.Transparent
        Me.tbi2.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.tbi2.ForeColor = System.Drawing.Color.White
        Me.tbi2.HoverColor = System.Drawing.Color.Transparent
        Me.tbi2.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tbi2.HoverRingColor = System.Drawing.Color.Empty
        Me.tbi2.HoverRingColor2 = System.Drawing.Color.Empty
        Me.tbi2.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.tbi2.ImagePadding = 0
        Me.tbi2.Location = New System.Drawing.Point(51, 3)
        Me.tbi2.Name = "tbi2"
        Me.tbi2.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.tbi2.PressedColor = System.Drawing.Color.Transparent
        Me.tbi2.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tbi2.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.tbi2.RingColor = System.Drawing.Color.White
        Me.tbi2.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.tbi2.RingThickness = 2
        Me.tbi2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tbi2.ShowInitials = False
        Me.tbi2.Size = New System.Drawing.Size(12, 12)
        Me.tbi2.TabIndex = 2
        Me.tbi2.Text = " "
        Me.tbi2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tbi2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tbi2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tbi2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tbi3
        '
        Me.tbi3.BackColor = System.Drawing.Color.Transparent
        Me.tbi3.BadgeBorderColor = System.Drawing.Color.White
        Me.tbi3.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.tbi3.BadgeTextColor = System.Drawing.Color.White
        Me.tbi3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tbi3.BorderRadius = 9999
        Me.tbi3.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.tbi3.CheckedRingColor = System.Drawing.Color.Empty
        Me.tbi3.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.tbi3.Circular = True
        Me.tbi3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tbi3.ClipImage = True
        Me.tbi3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.tbi3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tbi3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tbi3.FillColor = System.Drawing.Color.Transparent
        Me.tbi3.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.tbi3.ForeColor = System.Drawing.Color.White
        Me.tbi3.HoverColor = System.Drawing.Color.Transparent
        Me.tbi3.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tbi3.HoverRingColor = System.Drawing.Color.Empty
        Me.tbi3.HoverRingColor2 = System.Drawing.Color.Empty
        Me.tbi3.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.tbi3.ImagePadding = 0
        Me.tbi3.Location = New System.Drawing.Point(74, 3)
        Me.tbi3.Name = "tbi3"
        Me.tbi3.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(21, Byte), Integer))
        Me.tbi3.PressedColor = System.Drawing.Color.Transparent
        Me.tbi3.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tbi3.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.tbi3.RingColor = System.Drawing.Color.White
        Me.tbi3.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(21, Byte), Integer))
        Me.tbi3.RingThickness = 2
        Me.tbi3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tbi3.ShowInitials = False
        Me.tbi3.Size = New System.Drawing.Size(12, 12)
        Me.tbi3.TabIndex = 3
        Me.tbi3.Text = " "
        Me.tbi3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tbi3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tbi3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tbi3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tbi4
        '
        Me.tbi4.BackColor = System.Drawing.Color.Transparent
        Me.tbi4.BadgeBorderColor = System.Drawing.Color.White
        Me.tbi4.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.tbi4.BadgeTextColor = System.Drawing.Color.White
        Me.tbi4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tbi4.BorderRadius = 9999
        Me.tbi4.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.tbi4.CheckedRingColor = System.Drawing.Color.Empty
        Me.tbi4.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.tbi4.Circular = True
        Me.tbi4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tbi4.ClipImage = True
        Me.tbi4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.tbi4.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tbi4.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tbi4.FillColor = System.Drawing.Color.Transparent
        Me.tbi4.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.tbi4.ForeColor = System.Drawing.Color.White
        Me.tbi4.HoverColor = System.Drawing.Color.Transparent
        Me.tbi4.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tbi4.HoverRingColor = System.Drawing.Color.Empty
        Me.tbi4.HoverRingColor2 = System.Drawing.Color.Empty
        Me.tbi4.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.tbi4.ImagePadding = 0
        Me.tbi4.Location = New System.Drawing.Point(96, 3)
        Me.tbi4.Name = "tbi4"
        Me.tbi4.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.tbi4.PressedColor = System.Drawing.Color.Transparent
        Me.tbi4.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tbi4.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.tbi4.RingColor = System.Drawing.Color.White
        Me.tbi4.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.tbi4.RingThickness = 2
        Me.tbi4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tbi4.ShowInitials = False
        Me.tbi4.Size = New System.Drawing.Size(12, 12)
        Me.tbi4.TabIndex = 4
        Me.tbi4.Text = " "
        Me.tbi4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tbi4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tbi4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tbi4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'standN
        '
        Me.standN.BackColor = System.Drawing.Color.Transparent
        Me.standN.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.standN.BorderGradientColor = System.Drawing.Color.Empty
        Me.standN.BorderRadius = 6
        Me.standN.BorderThickness = 0
        Me.standN.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.standN.FillGradientColor = System.Drawing.Color.Empty
        Me.standN.HoverBorderColor = System.Drawing.Color.Empty
        Me.standN.HoverFillColor = System.Drawing.Color.Empty
        Me.standN.Location = New System.Drawing.Point(163, 232)
        Me.standN.Name = "standN"
        Me.standN.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.standN.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.standN.Size = New System.Drawing.Size(69, 12)
        Me.standN.TabIndex = 3
        '
        'standB
        '
        Me.standB.BackColor = System.Drawing.Color.Transparent
        Me.standB.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.standB.BorderGradientColor = System.Drawing.Color.Empty
        Me.standB.BorderRadius = 5
        Me.standB.BorderThickness = 0
        Me.standB.FillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.standB.FillGradientColor = System.Drawing.Color.Empty
        Me.standB.HoverBorderColor = System.Drawing.Color.Empty
        Me.standB.HoverFillColor = System.Drawing.Color.Empty
        Me.standB.Location = New System.Drawing.Point(129, 244)
        Me.standB.Name = "standB"
        Me.standB.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.standB.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.standB.Size = New System.Drawing.Size(137, 9)
        Me.standB.TabIndex = 4
        '
        'lblPrevS
        '
        Me.lblPrevS.AnimationColor = System.Drawing.Color.Empty
        Me.lblPrevS.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPrevS.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPrevS.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPrevS.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPrevS.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPrevS.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblPrevS.GlowColor = System.Drawing.Color.Empty
        Me.lblPrevS.HighlightColor = System.Drawing.Color.Empty
        Me.lblPrevS.LineColor = System.Drawing.Color.Empty
        Me.lblPrevS.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPrevS.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPrevS.Location = New System.Drawing.Point(21, 257)
        Me.lblPrevS.Name = "lblPrevS"
        Me.lblPrevS.OutlineColor = System.Drawing.Color.Empty
        Me.lblPrevS.ShadowColor = System.Drawing.Color.Empty
        Me.lblPrevS.Size = New System.Drawing.Size(353, 17)
        Me.lblPrevS.TabIndex = 5
        Me.lblPrevS.Text = "Monitor 1  -  2560 x 1440  -  Fill"
        Me.lblPrevS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblPrevS.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPrevS.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPrevS.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPrevS.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPrevS.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardAdj
        '
        Me.cardAdj.BackColor = System.Drawing.Color.Transparent
        Me.cardAdj.BorderColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.cardAdj.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardAdj.BorderRadius = 18
        Me.cardAdj.Controls.Add(Me.lblAdjT)
        Me.cardAdj.Controls.Add(Me.lblAd0)
        Me.cardAdj.Controls.Add(Me.tbAd0)
        Me.cardAdj.Controls.Add(Me.lblAv0)
        Me.cardAdj.Controls.Add(Me.lblAd1)
        Me.cardAdj.Controls.Add(Me.tbAd1)
        Me.cardAdj.Controls.Add(Me.lblAv1)
        Me.cardAdj.Controls.Add(Me.lblAd2)
        Me.cardAdj.Controls.Add(Me.tbAd2)
        Me.cardAdj.Controls.Add(Me.lblAv2)
        Me.cardAdj.Controls.Add(Me.lblFit)
        Me.cardAdj.Controls.Add(Me.rdoFit0)
        Me.cardAdj.Controls.Add(Me.rdoFit1)
        Me.cardAdj.Controls.Add(Me.rdoFit2)
        Me.cardAdj.Controls.Add(Me.rdoFit3)
        Me.cardAdj.Controls.Add(Me.chkAll)
        Me.cardAdj.FillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.cardAdj.FillGradientColor = System.Drawing.Color.Empty
        Me.cardAdj.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardAdj.HoverFillColor = System.Drawing.Color.Empty
        Me.cardAdj.Location = New System.Drawing.Point(778, 310)
        Me.cardAdj.Name = "cardAdj"
        Me.cardAdj.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardAdj.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardAdj.Size = New System.Drawing.Size(394, 227)
        Me.cardAdj.TabIndex = 26
        '
        'lblAdjT
        '
        Me.lblAdjT.AnimationColor = System.Drawing.Color.Empty
        Me.lblAdjT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblAdjT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblAdjT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblAdjT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblAdjT.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblAdjT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblAdjT.GlowColor = System.Drawing.Color.Empty
        Me.lblAdjT.HighlightColor = System.Drawing.Color.Empty
        Me.lblAdjT.LineColor = System.Drawing.Color.Empty
        Me.lblAdjT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblAdjT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblAdjT.Location = New System.Drawing.Point(21, 12)
        Me.lblAdjT.Name = "lblAdjT"
        Me.lblAdjT.OutlineColor = System.Drawing.Color.Empty
        Me.lblAdjT.ShadowColor = System.Drawing.Color.Empty
        Me.lblAdjT.Size = New System.Drawing.Size(206, 23)
        Me.lblAdjT.TabIndex = 0
        Me.lblAdjT.Text = "Adjust"
        Me.lblAdjT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblAdjT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblAdjT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblAdjT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblAdjT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblAd0
        '
        Me.lblAd0.AnimationColor = System.Drawing.Color.Empty
        Me.lblAd0.BackGradientColor = System.Drawing.Color.Empty
        Me.lblAd0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblAd0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblAd0.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblAd0.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblAd0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblAd0.GlowColor = System.Drawing.Color.Empty
        Me.lblAd0.HighlightColor = System.Drawing.Color.Empty
        Me.lblAd0.LineColor = System.Drawing.Color.Empty
        Me.lblAd0.LineGradientColor = System.Drawing.Color.Empty
        Me.lblAd0.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblAd0.Location = New System.Drawing.Point(21, 43)
        Me.lblAd0.Name = "lblAd0"
        Me.lblAd0.OutlineColor = System.Drawing.Color.Empty
        Me.lblAd0.ShadowColor = System.Drawing.Color.Empty
        Me.lblAd0.Size = New System.Drawing.Size(86, 24)
        Me.lblAd0.TabIndex = 1
        Me.lblAd0.Text = "Brightness"
        Me.lblAd0.TextGradientColor = System.Drawing.Color.Empty
        Me.lblAd0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblAd0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblAd0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblAd0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tbAd0
        '
        Me.tbAd0.AccentColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.tbAd0.BubbleColor = System.Drawing.Color.Empty
        Me.tbAd0.BubbleTextColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tbAd0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tbAd0.FillColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.tbAd0.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tbAd0.LabelColor = System.Drawing.Color.Empty
        Me.tbAd0.Location = New System.Drawing.Point(111, 42)
        Me.tbAd0.Name = "tbAd0"
        Me.tbAd0.Size = New System.Drawing.Size(197, 28)
        Me.tbAd0.TabIndex = 2
        Me.tbAd0.ThumbBorderColor = System.Drawing.Color.Empty
        Me.tbAd0.ThumbColor = System.Drawing.Color.White
        Me.tbAd0.TickColor = System.Drawing.Color.Empty
        Me.tbAd0.TickLabels = New String(-1) {}
        Me.tbAd0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tbAd0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tbAd0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tbAd0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tbAd0.TrackBorderColor = System.Drawing.Color.Empty
        Me.tbAd0.TrackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.tbAd0.Value = 72
        '
        'lblAv0
        '
        Me.lblAv0.AnimationColor = System.Drawing.Color.Empty
        Me.lblAv0.BackGradientColor = System.Drawing.Color.Empty
        Me.lblAv0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblAv0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblAv0.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblAv0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblAv0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblAv0.GlowColor = System.Drawing.Color.Empty
        Me.lblAv0.HighlightColor = System.Drawing.Color.Empty
        Me.lblAv0.LineColor = System.Drawing.Color.Empty
        Me.lblAv0.LineGradientColor = System.Drawing.Color.Empty
        Me.lblAv0.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblAv0.Location = New System.Drawing.Point(317, 43)
        Me.lblAv0.Name = "lblAv0"
        Me.lblAv0.OutlineColor = System.Drawing.Color.Empty
        Me.lblAv0.ShadowColor = System.Drawing.Color.Empty
        Me.lblAv0.Size = New System.Drawing.Size(57, 24)
        Me.lblAv0.TabIndex = 3
        Me.lblAv0.Text = "72 %"
        Me.lblAv0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblAv0.TextGradientColor = System.Drawing.Color.Empty
        Me.lblAv0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblAv0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblAv0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblAv0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblAd1
        '
        Me.lblAd1.AnimationColor = System.Drawing.Color.Empty
        Me.lblAd1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblAd1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblAd1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblAd1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblAd1.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblAd1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblAd1.GlowColor = System.Drawing.Color.Empty
        Me.lblAd1.HighlightColor = System.Drawing.Color.Empty
        Me.lblAd1.LineColor = System.Drawing.Color.Empty
        Me.lblAd1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblAd1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblAd1.Location = New System.Drawing.Point(21, 81)
        Me.lblAd1.Name = "lblAd1"
        Me.lblAd1.OutlineColor = System.Drawing.Color.Empty
        Me.lblAd1.ShadowColor = System.Drawing.Color.Empty
        Me.lblAd1.Size = New System.Drawing.Size(86, 24)
        Me.lblAd1.TabIndex = 4
        Me.lblAd1.Text = "Blur"
        Me.lblAd1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblAd1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblAd1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblAd1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblAd1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tbAd1
        '
        Me.tbAd1.AccentColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.tbAd1.BubbleColor = System.Drawing.Color.Empty
        Me.tbAd1.BubbleTextColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tbAd1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tbAd1.FillColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.tbAd1.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tbAd1.LabelColor = System.Drawing.Color.Empty
        Me.tbAd1.Location = New System.Drawing.Point(111, 80)
        Me.tbAd1.Name = "tbAd1"
        Me.tbAd1.Size = New System.Drawing.Size(197, 28)
        Me.tbAd1.TabIndex = 5
        Me.tbAd1.ThumbBorderColor = System.Drawing.Color.Empty
        Me.tbAd1.ThumbColor = System.Drawing.Color.White
        Me.tbAd1.TickColor = System.Drawing.Color.Empty
        Me.tbAd1.TickLabels = New String(-1) {}
        Me.tbAd1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tbAd1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tbAd1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tbAd1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tbAd1.TrackBorderColor = System.Drawing.Color.Empty
        Me.tbAd1.TrackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.tbAd1.Value = 18
        '
        'lblAv1
        '
        Me.lblAv1.AnimationColor = System.Drawing.Color.Empty
        Me.lblAv1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblAv1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblAv1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblAv1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblAv1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblAv1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblAv1.GlowColor = System.Drawing.Color.Empty
        Me.lblAv1.HighlightColor = System.Drawing.Color.Empty
        Me.lblAv1.LineColor = System.Drawing.Color.Empty
        Me.lblAv1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblAv1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblAv1.Location = New System.Drawing.Point(317, 81)
        Me.lblAv1.Name = "lblAv1"
        Me.lblAv1.OutlineColor = System.Drawing.Color.Empty
        Me.lblAv1.ShadowColor = System.Drawing.Color.Empty
        Me.lblAv1.Size = New System.Drawing.Size(57, 24)
        Me.lblAv1.TabIndex = 6
        Me.lblAv1.Text = "18 %"
        Me.lblAv1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblAv1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblAv1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblAv1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblAv1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblAv1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblAd2
        '
        Me.lblAd2.AnimationColor = System.Drawing.Color.Empty
        Me.lblAd2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblAd2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblAd2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblAd2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblAd2.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblAd2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblAd2.GlowColor = System.Drawing.Color.Empty
        Me.lblAd2.HighlightColor = System.Drawing.Color.Empty
        Me.lblAd2.LineColor = System.Drawing.Color.Empty
        Me.lblAd2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblAd2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblAd2.Location = New System.Drawing.Point(21, 120)
        Me.lblAd2.Name = "lblAd2"
        Me.lblAd2.OutlineColor = System.Drawing.Color.Empty
        Me.lblAd2.ShadowColor = System.Drawing.Color.Empty
        Me.lblAd2.Size = New System.Drawing.Size(86, 24)
        Me.lblAd2.TabIndex = 7
        Me.lblAd2.Text = "Saturation"
        Me.lblAd2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblAd2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblAd2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblAd2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblAd2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tbAd2
        '
        Me.tbAd2.AccentColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.tbAd2.BubbleColor = System.Drawing.Color.Empty
        Me.tbAd2.BubbleTextColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tbAd2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tbAd2.FillColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.tbAd2.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tbAd2.LabelColor = System.Drawing.Color.Empty
        Me.tbAd2.Location = New System.Drawing.Point(111, 118)
        Me.tbAd2.Name = "tbAd2"
        Me.tbAd2.Size = New System.Drawing.Size(197, 28)
        Me.tbAd2.TabIndex = 8
        Me.tbAd2.ThumbBorderColor = System.Drawing.Color.Empty
        Me.tbAd2.ThumbColor = System.Drawing.Color.White
        Me.tbAd2.TickColor = System.Drawing.Color.Empty
        Me.tbAd2.TickLabels = New String(-1) {}
        Me.tbAd2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tbAd2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tbAd2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tbAd2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tbAd2.TrackBorderColor = System.Drawing.Color.Empty
        Me.tbAd2.TrackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.tbAd2.Value = 64
        '
        'lblAv2
        '
        Me.lblAv2.AnimationColor = System.Drawing.Color.Empty
        Me.lblAv2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblAv2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblAv2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblAv2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblAv2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblAv2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblAv2.GlowColor = System.Drawing.Color.Empty
        Me.lblAv2.HighlightColor = System.Drawing.Color.Empty
        Me.lblAv2.LineColor = System.Drawing.Color.Empty
        Me.lblAv2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblAv2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblAv2.Location = New System.Drawing.Point(317, 120)
        Me.lblAv2.Name = "lblAv2"
        Me.lblAv2.OutlineColor = System.Drawing.Color.Empty
        Me.lblAv2.ShadowColor = System.Drawing.Color.Empty
        Me.lblAv2.Size = New System.Drawing.Size(57, 24)
        Me.lblAv2.TabIndex = 9
        Me.lblAv2.Text = "64 %"
        Me.lblAv2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblAv2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblAv2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblAv2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblAv2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblAv2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblFit
        '
        Me.lblFit.AnimationColor = System.Drawing.Color.Empty
        Me.lblFit.BackGradientColor = System.Drawing.Color.Empty
        Me.lblFit.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblFit.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblFit.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblFit.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblFit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblFit.GlowColor = System.Drawing.Color.Empty
        Me.lblFit.HighlightColor = System.Drawing.Color.Empty
        Me.lblFit.LineColor = System.Drawing.Color.Empty
        Me.lblFit.LineGradientColor = System.Drawing.Color.Empty
        Me.lblFit.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblFit.Location = New System.Drawing.Point(21, 163)
        Me.lblFit.Name = "lblFit"
        Me.lblFit.OutlineColor = System.Drawing.Color.Empty
        Me.lblFit.ShadowColor = System.Drawing.Color.Empty
        Me.lblFit.Size = New System.Drawing.Size(51, 21)
        Me.lblFit.TabIndex = 10
        Me.lblFit.Text = "Fit"
        Me.lblFit.TextGradientColor = System.Drawing.Color.Empty
        Me.lblFit.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblFit.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblFit.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblFit.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rdoFit0
        '
        Me.rdoFit0.AccessibleRole = System.Windows.Forms.AccessibleRole.RadioButton
        Me.rdoFit0.BackColor = System.Drawing.Color.Transparent
        Me.rdoFit0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.rdoFit0.Checked = True
        Me.rdoFit0.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.rdoFit0.CircleBackColor = System.Drawing.Color.White
        Me.rdoFit0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rdoFit0.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.rdoFit0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.rdoFit0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rdoFit0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.rdoFit0.GroupName = "grpFit"
        Me.rdoFit0.HoverBorderColor = System.Drawing.Color.Empty
        Me.rdoFit0.Location = New System.Drawing.Point(94, 165)
        Me.rdoFit0.MarkColor = System.Drawing.Color.White
        Me.rdoFit0.Name = "rdoFit0"
        Me.rdoFit0.ShowGlow = True
        Me.rdoFit0.Size = New System.Drawing.Size(72, 21)
        Me.rdoFit0.TabIndex = 11
        Me.rdoFit0.Text = "Fill"
        Me.rdoFit0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rdoFit0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rdoFit0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rdoFit0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rdoFit1
        '
        Me.rdoFit1.AccessibleRole = System.Windows.Forms.AccessibleRole.RadioButton
        Me.rdoFit1.BackColor = System.Drawing.Color.Transparent
        Me.rdoFit1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.rdoFit1.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.rdoFit1.CircleBackColor = System.Drawing.Color.White
        Me.rdoFit1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rdoFit1.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.rdoFit1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.rdoFit1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rdoFit1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.rdoFit1.GroupName = "grpFit"
        Me.rdoFit1.HoverBorderColor = System.Drawing.Color.Empty
        Me.rdoFit1.Location = New System.Drawing.Point(168, 165)
        Me.rdoFit1.MarkColor = System.Drawing.Color.White
        Me.rdoFit1.Name = "rdoFit1"
        Me.rdoFit1.ShowGlow = True
        Me.rdoFit1.Size = New System.Drawing.Size(72, 21)
        Me.rdoFit1.TabIndex = 12
        Me.rdoFit1.Text = "Fit"
        Me.rdoFit1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rdoFit1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rdoFit1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rdoFit1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rdoFit2
        '
        Me.rdoFit2.AccessibleRole = System.Windows.Forms.AccessibleRole.RadioButton
        Me.rdoFit2.BackColor = System.Drawing.Color.Transparent
        Me.rdoFit2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.rdoFit2.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.rdoFit2.CircleBackColor = System.Drawing.Color.White
        Me.rdoFit2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rdoFit2.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.rdoFit2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.rdoFit2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rdoFit2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.rdoFit2.GroupName = "grpFit"
        Me.rdoFit2.HoverBorderColor = System.Drawing.Color.Empty
        Me.rdoFit2.Location = New System.Drawing.Point(242, 165)
        Me.rdoFit2.MarkColor = System.Drawing.Color.White
        Me.rdoFit2.Name = "rdoFit2"
        Me.rdoFit2.ShowGlow = True
        Me.rdoFit2.Size = New System.Drawing.Size(72, 21)
        Me.rdoFit2.TabIndex = 13
        Me.rdoFit2.Text = "Stretch"
        Me.rdoFit2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rdoFit2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rdoFit2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rdoFit2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rdoFit3
        '
        Me.rdoFit3.AccessibleRole = System.Windows.Forms.AccessibleRole.RadioButton
        Me.rdoFit3.BackColor = System.Drawing.Color.Transparent
        Me.rdoFit3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.rdoFit3.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.rdoFit3.CircleBackColor = System.Drawing.Color.White
        Me.rdoFit3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rdoFit3.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.rdoFit3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.rdoFit3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rdoFit3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.rdoFit3.GroupName = "grpFit"
        Me.rdoFit3.HoverBorderColor = System.Drawing.Color.Empty
        Me.rdoFit3.Location = New System.Drawing.Point(315, 165)
        Me.rdoFit3.MarkColor = System.Drawing.Color.White
        Me.rdoFit3.Name = "rdoFit3"
        Me.rdoFit3.ShowGlow = True
        Me.rdoFit3.Size = New System.Drawing.Size(72, 21)
        Me.rdoFit3.TabIndex = 14
        Me.rdoFit3.Text = "Tile"
        Me.rdoFit3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rdoFit3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rdoFit3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rdoFit3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chkAll
        '
        Me.chkAll.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton
        Me.chkAll.BackColor = System.Drawing.Color.Transparent
        Me.chkAll.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.chkAll.BoxBackColor = System.Drawing.Color.White
        Me.chkAll.Checked = True
        Me.chkAll.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.chkAll.CheckMarkColor = System.Drawing.Color.White
        Me.chkAll.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAll.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chkAll.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.chkAll.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chkAll.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.chkAll.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.chkAll.HoverBorderColor = System.Drawing.Color.Empty
        Me.chkAll.Location = New System.Drawing.Point(21, 194)
        Me.chkAll.Name = "chkAll"
        Me.chkAll.Size = New System.Drawing.Size(257, 21)
        Me.chkAll.TabIndex = 15
        Me.chkAll.Text = "Apply to all monitors"
        Me.chkAll.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chkAll.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chkAll.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chkAll.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardPal
        '
        Me.cardPal.BackColor = System.Drawing.Color.Transparent
        Me.cardPal.BorderColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.cardPal.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardPal.BorderRadius = 18
        Me.cardPal.Controls.Add(Me.lblPalT)
        Me.cardPal.Controls.Add(Me.sw0)
        Me.cardPal.Controls.Add(Me.sw1)
        Me.cardPal.Controls.Add(Me.sw2)
        Me.cardPal.Controls.Add(Me.sw3)
        Me.cardPal.Controls.Add(Me.sw4)
        Me.cardPal.Controls.Add(Me.sw5)
        Me.cardPal.Controls.Add(Me.sw6)
        Me.cardPal.Controls.Add(Me.lblPalH)
        Me.cardPal.FillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.cardPal.FillGradientColor = System.Drawing.Color.Empty
        Me.cardPal.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardPal.HoverFillColor = System.Drawing.Color.Empty
        Me.cardPal.Location = New System.Drawing.Point(778, 551)
        Me.cardPal.Name = "cardPal"
        Me.cardPal.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardPal.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardPal.Size = New System.Drawing.Size(394, 125)
        Me.cardPal.TabIndex = 27
        '
        'lblPalT
        '
        Me.lblPalT.AnimationColor = System.Drawing.Color.Empty
        Me.lblPalT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPalT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPalT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPalT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPalT.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblPalT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblPalT.GlowColor = System.Drawing.Color.Empty
        Me.lblPalT.HighlightColor = System.Drawing.Color.Empty
        Me.lblPalT.LineColor = System.Drawing.Color.Empty
        Me.lblPalT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPalT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPalT.Location = New System.Drawing.Point(21, 10)
        Me.lblPalT.Name = "lblPalT"
        Me.lblPalT.OutlineColor = System.Drawing.Color.Empty
        Me.lblPalT.ShadowColor = System.Drawing.Color.Empty
        Me.lblPalT.Size = New System.Drawing.Size(257, 23)
        Me.lblPalT.TabIndex = 0
        Me.lblPalT.Text = "Palette from this picture"
        Me.lblPalT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPalT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPalT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPalT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPalT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sw0
        '
        Me.sw0.BackColor = System.Drawing.Color.Transparent
        Me.sw0.BadgeBorderColor = System.Drawing.Color.White
        Me.sw0.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.sw0.BadgeTextColor = System.Drawing.Color.White
        Me.sw0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.sw0.BorderRadius = 9999
        Me.sw0.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.sw0.CheckedRingColor = System.Drawing.Color.Empty
        Me.sw0.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.sw0.Circular = True
        Me.sw0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sw0.ClipImage = True
        Me.sw0.Cursor = System.Windows.Forms.Cursors.Hand
        Me.sw0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sw0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.sw0.FillColor = System.Drawing.Color.Transparent
        Me.sw0.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.sw0.ForeColor = System.Drawing.Color.White
        Me.sw0.HoverColor = System.Drawing.Color.Transparent
        Me.sw0.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.sw0.HoverRingColor = System.Drawing.Color.Empty
        Me.sw0.HoverRingColor2 = System.Drawing.Color.Empty
        Me.sw0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.sw0.ImagePadding = 0
        Me.sw0.Location = New System.Drawing.Point(21, 43)
        Me.sw0.Name = "sw0"
        Me.sw0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.sw0.PressedColor = System.Drawing.Color.Transparent
        Me.sw0.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.sw0.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.sw0.RingColor = System.Drawing.Color.White
        Me.sw0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.sw0.RingThickness = 2
        Me.sw0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.sw0.ShowInitials = False
        Me.sw0.Size = New System.Drawing.Size(42, 42)
        Me.sw0.TabIndex = 1
        Me.sw0.Text = " "
        Me.sw0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sw0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sw0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sw0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sw1
        '
        Me.sw1.BackColor = System.Drawing.Color.Transparent
        Me.sw1.BadgeBorderColor = System.Drawing.Color.White
        Me.sw1.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.sw1.BadgeTextColor = System.Drawing.Color.White
        Me.sw1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.sw1.BorderRadius = 9999
        Me.sw1.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.sw1.CheckedRingColor = System.Drawing.Color.Empty
        Me.sw1.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.sw1.Circular = True
        Me.sw1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sw1.ClipImage = True
        Me.sw1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.sw1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sw1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.sw1.FillColor = System.Drawing.Color.Transparent
        Me.sw1.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.sw1.ForeColor = System.Drawing.Color.White
        Me.sw1.HoverColor = System.Drawing.Color.Transparent
        Me.sw1.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.sw1.HoverRingColor = System.Drawing.Color.Empty
        Me.sw1.HoverRingColor2 = System.Drawing.Color.Empty
        Me.sw1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.sw1.ImagePadding = 0
        Me.sw1.Location = New System.Drawing.Point(72, 43)
        Me.sw1.Name = "sw1"
        Me.sw1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.sw1.PressedColor = System.Drawing.Color.Transparent
        Me.sw1.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.sw1.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.sw1.RingColor = System.Drawing.Color.White
        Me.sw1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.sw1.RingThickness = 2
        Me.sw1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.sw1.ShowInitials = False
        Me.sw1.Size = New System.Drawing.Size(42, 42)
        Me.sw1.TabIndex = 2
        Me.sw1.Text = " "
        Me.sw1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sw1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sw1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sw1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sw2
        '
        Me.sw2.BackColor = System.Drawing.Color.Transparent
        Me.sw2.BadgeBorderColor = System.Drawing.Color.White
        Me.sw2.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.sw2.BadgeTextColor = System.Drawing.Color.White
        Me.sw2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.sw2.BorderRadius = 9999
        Me.sw2.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.sw2.CheckedRingColor = System.Drawing.Color.Empty
        Me.sw2.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.sw2.Circular = True
        Me.sw2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sw2.ClipImage = True
        Me.sw2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.sw2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sw2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.sw2.FillColor = System.Drawing.Color.Transparent
        Me.sw2.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.sw2.ForeColor = System.Drawing.Color.White
        Me.sw2.HoverColor = System.Drawing.Color.Transparent
        Me.sw2.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.sw2.HoverRingColor = System.Drawing.Color.Empty
        Me.sw2.HoverRingColor2 = System.Drawing.Color.Empty
        Me.sw2.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.sw2.ImagePadding = 0
        Me.sw2.Location = New System.Drawing.Point(123, 43)
        Me.sw2.Name = "sw2"
        Me.sw2.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.sw2.PressedColor = System.Drawing.Color.Transparent
        Me.sw2.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.sw2.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.sw2.RingColor = System.Drawing.Color.White
        Me.sw2.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.sw2.RingThickness = 2
        Me.sw2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.sw2.ShowInitials = False
        Me.sw2.Size = New System.Drawing.Size(42, 42)
        Me.sw2.TabIndex = 3
        Me.sw2.Text = " "
        Me.sw2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sw2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sw2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sw2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sw3
        '
        Me.sw3.BackColor = System.Drawing.Color.Transparent
        Me.sw3.BadgeBorderColor = System.Drawing.Color.White
        Me.sw3.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.sw3.BadgeTextColor = System.Drawing.Color.White
        Me.sw3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.sw3.BorderRadius = 9999
        Me.sw3.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.sw3.CheckedRingColor = System.Drawing.Color.Empty
        Me.sw3.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.sw3.Circular = True
        Me.sw3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sw3.ClipImage = True
        Me.sw3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.sw3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sw3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.sw3.FillColor = System.Drawing.Color.Transparent
        Me.sw3.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.sw3.ForeColor = System.Drawing.Color.White
        Me.sw3.HoverColor = System.Drawing.Color.Transparent
        Me.sw3.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.sw3.HoverRingColor = System.Drawing.Color.Empty
        Me.sw3.HoverRingColor2 = System.Drawing.Color.Empty
        Me.sw3.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.sw3.ImagePadding = 0
        Me.sw3.Location = New System.Drawing.Point(175, 43)
        Me.sw3.Name = "sw3"
        Me.sw3.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.sw3.PressedColor = System.Drawing.Color.Transparent
        Me.sw3.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.sw3.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.sw3.RingColor = System.Drawing.Color.White
        Me.sw3.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.sw3.RingThickness = 2
        Me.sw3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.sw3.ShowInitials = False
        Me.sw3.Size = New System.Drawing.Size(42, 42)
        Me.sw3.TabIndex = 4
        Me.sw3.Text = " "
        Me.sw3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sw3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sw3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sw3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sw4
        '
        Me.sw4.BackColor = System.Drawing.Color.Transparent
        Me.sw4.BadgeBorderColor = System.Drawing.Color.White
        Me.sw4.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.sw4.BadgeTextColor = System.Drawing.Color.White
        Me.sw4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.sw4.BorderRadius = 9999
        Me.sw4.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.sw4.CheckedRingColor = System.Drawing.Color.Empty
        Me.sw4.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.sw4.Circular = True
        Me.sw4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sw4.ClipImage = True
        Me.sw4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.sw4.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sw4.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.sw4.FillColor = System.Drawing.Color.Transparent
        Me.sw4.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.sw4.ForeColor = System.Drawing.Color.White
        Me.sw4.HoverColor = System.Drawing.Color.Transparent
        Me.sw4.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.sw4.HoverRingColor = System.Drawing.Color.Empty
        Me.sw4.HoverRingColor2 = System.Drawing.Color.Empty
        Me.sw4.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.sw4.ImagePadding = 0
        Me.sw4.Location = New System.Drawing.Point(226, 43)
        Me.sw4.Name = "sw4"
        Me.sw4.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(21, Byte), Integer))
        Me.sw4.PressedColor = System.Drawing.Color.Transparent
        Me.sw4.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.sw4.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.sw4.RingColor = System.Drawing.Color.White
        Me.sw4.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(21, Byte), Integer))
        Me.sw4.RingThickness = 2
        Me.sw4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.sw4.ShowInitials = False
        Me.sw4.Size = New System.Drawing.Size(42, 42)
        Me.sw4.TabIndex = 5
        Me.sw4.Text = " "
        Me.sw4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sw4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sw4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sw4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sw5
        '
        Me.sw5.BackColor = System.Drawing.Color.Transparent
        Me.sw5.BadgeBorderColor = System.Drawing.Color.White
        Me.sw5.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.sw5.BadgeTextColor = System.Drawing.Color.White
        Me.sw5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.sw5.BorderRadius = 9999
        Me.sw5.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.sw5.CheckedRingColor = System.Drawing.Color.Empty
        Me.sw5.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.sw5.Circular = True
        Me.sw5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sw5.ClipImage = True
        Me.sw5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.sw5.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sw5.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.sw5.FillColor = System.Drawing.Color.Transparent
        Me.sw5.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.sw5.ForeColor = System.Drawing.Color.White
        Me.sw5.HoverColor = System.Drawing.Color.Transparent
        Me.sw5.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.sw5.HoverRingColor = System.Drawing.Color.Empty
        Me.sw5.HoverRingColor2 = System.Drawing.Color.Empty
        Me.sw5.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.sw5.ImagePadding = 0
        Me.sw5.Location = New System.Drawing.Point(278, 43)
        Me.sw5.Name = "sw5"
        Me.sw5.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.sw5.PressedColor = System.Drawing.Color.Transparent
        Me.sw5.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.sw5.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.sw5.RingColor = System.Drawing.Color.White
        Me.sw5.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.sw5.RingThickness = 2
        Me.sw5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.sw5.ShowInitials = False
        Me.sw5.Size = New System.Drawing.Size(42, 42)
        Me.sw5.TabIndex = 6
        Me.sw5.Text = " "
        Me.sw5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sw5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sw5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sw5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sw6
        '
        Me.sw6.BackColor = System.Drawing.Color.Transparent
        Me.sw6.BadgeBorderColor = System.Drawing.Color.White
        Me.sw6.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.sw6.BadgeTextColor = System.Drawing.Color.White
        Me.sw6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.sw6.BorderRadius = 9999
        Me.sw6.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.sw6.CheckedRingColor = System.Drawing.Color.Empty
        Me.sw6.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.sw6.Circular = True
        Me.sw6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sw6.ClipImage = True
        Me.sw6.Cursor = System.Windows.Forms.Cursors.Hand
        Me.sw6.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sw6.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.sw6.FillColor = System.Drawing.Color.Transparent
        Me.sw6.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.sw6.ForeColor = System.Drawing.Color.White
        Me.sw6.HoverColor = System.Drawing.Color.Transparent
        Me.sw6.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.sw6.HoverRingColor = System.Drawing.Color.Empty
        Me.sw6.HoverRingColor2 = System.Drawing.Color.Empty
        Me.sw6.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.sw6.ImagePadding = 0
        Me.sw6.Location = New System.Drawing.Point(329, 43)
        Me.sw6.Name = "sw6"
        Me.sw6.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.sw6.PressedColor = System.Drawing.Color.Transparent
        Me.sw6.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.sw6.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.sw6.RingColor = System.Drawing.Color.White
        Me.sw6.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.sw6.RingThickness = 2
        Me.sw6.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.sw6.ShowInitials = False
        Me.sw6.Size = New System.Drawing.Size(42, 42)
        Me.sw6.TabIndex = 7
        Me.sw6.Text = " "
        Me.sw6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sw6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sw6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sw6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPalH
        '
        Me.lblPalH.AnimationColor = System.Drawing.Color.Empty
        Me.lblPalH.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPalH.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPalH.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPalH.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPalH.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPalH.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblPalH.GlowColor = System.Drawing.Color.Empty
        Me.lblPalH.HighlightColor = System.Drawing.Color.Empty
        Me.lblPalH.LineColor = System.Drawing.Color.Empty
        Me.lblPalH.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPalH.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPalH.Location = New System.Drawing.Point(21, 94)
        Me.lblPalH.Name = "lblPalH"
        Me.lblPalH.OutlineColor = System.Drawing.Color.Empty
        Me.lblPalH.ShadowColor = System.Drawing.Color.Empty
        Me.lblPalH.Size = New System.Drawing.Size(353, 17)
        Me.lblPalH.TabIndex = 8
        Me.lblPalH.Text = "Tap a colour to find similar wallpapers"
        Me.lblPalH.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPalH.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPalH.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPalH.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPalH.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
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
        'FormLuminaWalls
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(12, Byte), Integer), CType(CType(26, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1200, 745)
        Me.Controls.Add(Me.bg)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormLuminaWalls"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Lumina Walls"
        Me.bg.ResumeLayout(False)
        Me.header.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.hero.ResumeLayout(False)
        Me.cardAuto.ResumeLayout(False)
        Me.cardPrev.ResumeLayout(False)
        Me.mon.ResumeLayout(False)
        Me.tbar.ResumeLayout(False)
        Me.cardAdj.ResumeLayout(False)
        Me.cardPal.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents bg As monstermcGuiDll.MGradientPanel
    Friend WithEvents header As monstermcGuiDll.MPanel
    Friend WithEvents avBrand As monstermcGuiDll.MCircleButton
    Friend WithEvents lblBrand As monstermcGuiDll.MLabel
    Friend WithEvents lblBrandSub As monstermcGuiDll.MLabel
    Friend WithEvents tab0 As monstermcGuiDll.MChip
    Friend WithEvents tab1 As monstermcGuiDll.MChip
    Friend WithEvents tab2 As monstermcGuiDll.MChip
    Friend WithEvents tab3 As monstermcGuiDll.MChip
    Friend WithEvents tab4 As monstermcGuiDll.MChip
    Friend WithEvents txtSearch As monstermcGuiDll.MTextBox
    Friend WithEvents ctlBox As monstermcGuiDll.MControlBox
    Friend WithEvents pnlRoot As monstermcGuiDll.MContainer
    Friend WithEvents hero As monstermcGuiDll.MGradientPanel
    Friend WithEvents heroL1 As monstermcGuiDll.MGradientPanel
    Friend WithEvents heroL2 As monstermcGuiDll.MGradientPanel
    Friend WithEvents pFeat As monstermcGuiDll.MLabel
    Friend WithEvents lblHT As monstermcGuiDll.MLabel
    Friend WithEvents lblHS As monstermcGuiDll.MLabel
    Friend WithEvents rateHero As monstermcGuiDll.MRatingStar
    Friend WithEvents lblHRes As monstermcGuiDll.MLabel
    Friend WithEvents btnSetWall As monstermcGuiDll.MGradientButton
    Friend WithEvents btnHeart As monstermcGuiDll.MCircleButton
    Friend WithEvents lblTrend As monstermcGuiDll.MLabel
    Friend WithEvents chip0 As monstermcGuiDll.MChip
    Friend WithEvents chip1 As monstermcGuiDll.MChip
    Friend WithEvents chip2 As monstermcGuiDll.MChip
    Friend WithEvents chip3 As monstermcGuiDll.MChip
    Friend WithEvents chip4 As monstermcGuiDll.MChip
    Friend WithEvents th0 As monstermcGuiDll.MGradientPanel
    Friend WithEvents tn0 As monstermcGuiDll.MLabel
    Friend WithEvents tr0 As monstermcGuiDll.MLabel
    Friend WithEvents th1 As monstermcGuiDll.MGradientPanel
    Friend WithEvents tn1 As monstermcGuiDll.MLabel
    Friend WithEvents tr1 As monstermcGuiDll.MLabel
    Friend WithEvents th2 As monstermcGuiDll.MGradientPanel
    Friend WithEvents tn2 As monstermcGuiDll.MLabel
    Friend WithEvents tr2 As monstermcGuiDll.MLabel
    Friend WithEvents th3 As monstermcGuiDll.MGradientPanel
    Friend WithEvents tn3 As monstermcGuiDll.MLabel
    Friend WithEvents tr3 As monstermcGuiDll.MLabel
    Friend WithEvents th4 As monstermcGuiDll.MGradientPanel
    Friend WithEvents tn4 As monstermcGuiDll.MLabel
    Friend WithEvents tr4 As monstermcGuiDll.MLabel
    Friend WithEvents cardAuto As monstermcGuiDll.MPanel
    Friend WithEvents lblAuto As monstermcGuiDll.MLabel
    Friend WithEvents lblAuto2 As monstermcGuiDll.MLabel
    Friend WithEvents swAuto As monstermcGuiDll.MToggleSwitch
    Friend WithEvents cmbEvery As monstermcGuiDll.MComboBox
    Friend WithEvents dlWall As monstermcGuiDll.MDownloadButton
    Friend WithEvents cardPrev As monstermcGuiDll.MPanel
    Friend WithEvents lblPrevT As monstermcGuiDll.MLabel
    Friend WithEvents pPrev As monstermcGuiDll.MLabel
    Friend WithEvents mon As monstermcGuiDll.MPanel
    Friend WithEvents monScreen As monstermcGuiDll.MGradientPanel
    Friend WithEvents tbar As monstermcGuiDll.MPanel
    Friend WithEvents tbi0 As monstermcGuiDll.MCircleButton
    Friend WithEvents tbi1 As monstermcGuiDll.MCircleButton
    Friend WithEvents tbi2 As monstermcGuiDll.MCircleButton
    Friend WithEvents tbi3 As monstermcGuiDll.MCircleButton
    Friend WithEvents tbi4 As monstermcGuiDll.MCircleButton
    Friend WithEvents standN As monstermcGuiDll.MPanel
    Friend WithEvents standB As monstermcGuiDll.MPanel
    Friend WithEvents lblPrevS As monstermcGuiDll.MLabel
    Friend WithEvents cardAdj As monstermcGuiDll.MPanel
    Friend WithEvents lblAdjT As monstermcGuiDll.MLabel
    Friend WithEvents lblAd0 As monstermcGuiDll.MLabel
    Friend WithEvents tbAd0 As monstermcGuiDll.MTrackBar
    Friend WithEvents lblAv0 As monstermcGuiDll.MLabel
    Friend WithEvents lblAd1 As monstermcGuiDll.MLabel
    Friend WithEvents tbAd1 As monstermcGuiDll.MTrackBar
    Friend WithEvents lblAv1 As monstermcGuiDll.MLabel
    Friend WithEvents lblAd2 As monstermcGuiDll.MLabel
    Friend WithEvents tbAd2 As monstermcGuiDll.MTrackBar
    Friend WithEvents lblAv2 As monstermcGuiDll.MLabel
    Friend WithEvents lblFit As monstermcGuiDll.MLabel
    Friend WithEvents rdoFit0 As monstermcGuiDll.MRadioButton
    Friend WithEvents rdoFit1 As monstermcGuiDll.MRadioButton
    Friend WithEvents rdoFit2 As monstermcGuiDll.MRadioButton
    Friend WithEvents rdoFit3 As monstermcGuiDll.MRadioButton
    Friend WithEvents chkAll As monstermcGuiDll.MCheckBox
    Friend WithEvents cardPal As monstermcGuiDll.MPanel
    Friend WithEvents lblPalT As monstermcGuiDll.MLabel
    Friend WithEvents sw0 As monstermcGuiDll.MCircleButton
    Friend WithEvents sw1 As monstermcGuiDll.MCircleButton
    Friend WithEvents sw2 As monstermcGuiDll.MCircleButton
    Friend WithEvents sw3 As monstermcGuiDll.MCircleButton
    Friend WithEvents sw4 As monstermcGuiDll.MCircleButton
    Friend WithEvents sw5 As monstermcGuiDll.MCircleButton
    Friend WithEvents sw6 As monstermcGuiDll.MCircleButton
    Friend WithEvents lblPalH As monstermcGuiDll.MLabel
    Friend WithEvents shadow As monstermcGuiDll.MShadowForm
    Friend WithEvents resizer As monstermcGuiDll.MResizeForm
    Friend WithEvents dragger As monstermcGuiDll.MDragControl
    Friend WithEvents closer As monstermcGuiDll.MCloseForm
End Class