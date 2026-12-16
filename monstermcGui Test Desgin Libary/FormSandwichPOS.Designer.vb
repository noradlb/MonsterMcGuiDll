' monstermcGui Test Desgin Libary - Design 09: "Sandwich POS" (dark, frameless, no theme frame)
' Window chrome is built from standalone components: MGradientPanel + MPanel header + MControlBox + MShadowForm + MResizeForm + MDragControl + MCloseForm.
' Add a Form named FormSandwichPOS and replace its Designer file with this one.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormSandwichPOS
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
        Me.txtSearch = New monstermcGuiDll.MTextBox()
        Me.ordType0 = New monstermcGuiDll.MChip()
        Me.ordType1 = New monstermcGuiDll.MChip()
        Me.ordType2 = New monstermcGuiDll.MChip()
        Me.avStaff = New monstermcGuiDll.MCircleButton()
        Me.ctlBox = New monstermcGuiDll.MControlBox()
        Me.pnlRoot = New monstermcGuiDll.MContainer()
        Me.rail = New monstermcGuiDll.MPanel()
        Me.cat0 = New monstermcGuiDll.MPanel()
        Me.catAv0 = New monstermcGuiDll.MCircleButton()
        Me.catL0 = New monstermcGuiDll.MLabel()
        Me.cat1 = New monstermcGuiDll.MPanel()
        Me.catAv1 = New monstermcGuiDll.MCircleButton()
        Me.catL1 = New monstermcGuiDll.MLabel()
        Me.cat2 = New monstermcGuiDll.MPanel()
        Me.catAv2 = New monstermcGuiDll.MCircleButton()
        Me.catL2 = New monstermcGuiDll.MLabel()
        Me.cat3 = New monstermcGuiDll.MPanel()
        Me.catAv3 = New monstermcGuiDll.MCircleButton()
        Me.catL3 = New monstermcGuiDll.MLabel()
        Me.cat4 = New monstermcGuiDll.MPanel()
        Me.catAv4 = New monstermcGuiDll.MCircleButton()
        Me.catL4 = New monstermcGuiDll.MLabel()
        Me.cat5 = New monstermcGuiDll.MPanel()
        Me.catAv5 = New monstermcGuiDll.MCircleButton()
        Me.catL5 = New monstermcGuiDll.MLabel()
        Me.cat6 = New monstermcGuiDll.MPanel()
        Me.catAv6 = New monstermcGuiDll.MCircleButton()
        Me.catL6 = New monstermcGuiDll.MLabel()
        Me.cardMenu = New monstermcGuiDll.MPanel()
        Me.lblMenuT = New monstermcGuiDll.MLabel()
        Me.pMenuN = New monstermcGuiDll.MLabel()
        Me.sepMenu = New monstermcGuiDll.MHSeparator()
        Me.mi0 = New monstermcGuiDll.MPanel()
        Me.miAv0 = New monstermcGuiDll.MCircleButton()
        Me.miN0 = New monstermcGuiDll.MLabel()
        Me.miD0 = New monstermcGuiDll.MLabel()
        Me.miP0 = New monstermcGuiDll.MLabel()
        Me.miAdd0 = New monstermcGuiDll.MGradientButton()
        Me.mi1 = New monstermcGuiDll.MPanel()
        Me.miAv1 = New monstermcGuiDll.MCircleButton()
        Me.miN1 = New monstermcGuiDll.MLabel()
        Me.miD1 = New monstermcGuiDll.MLabel()
        Me.miP1 = New monstermcGuiDll.MLabel()
        Me.miAdd1 = New monstermcGuiDll.MGradientButton()
        Me.mi2 = New monstermcGuiDll.MPanel()
        Me.miAv2 = New monstermcGuiDll.MCircleButton()
        Me.miN2 = New monstermcGuiDll.MLabel()
        Me.miD2 = New monstermcGuiDll.MLabel()
        Me.miP2 = New monstermcGuiDll.MLabel()
        Me.miAdd2 = New monstermcGuiDll.MGradientButton()
        Me.mi3 = New monstermcGuiDll.MPanel()
        Me.miAv3 = New monstermcGuiDll.MCircleButton()
        Me.miN3 = New monstermcGuiDll.MLabel()
        Me.miD3 = New monstermcGuiDll.MLabel()
        Me.miP3 = New monstermcGuiDll.MLabel()
        Me.miAdd3 = New monstermcGuiDll.MGradientButton()
        Me.mi4 = New monstermcGuiDll.MPanel()
        Me.miAv4 = New monstermcGuiDll.MCircleButton()
        Me.miN4 = New monstermcGuiDll.MLabel()
        Me.miD4 = New monstermcGuiDll.MLabel()
        Me.miP4 = New monstermcGuiDll.MLabel()
        Me.miAdd4 = New monstermcGuiDll.MGradientButton()
        Me.mi5 = New monstermcGuiDll.MPanel()
        Me.miAv5 = New monstermcGuiDll.MCircleButton()
        Me.miN5 = New monstermcGuiDll.MLabel()
        Me.miD5 = New monstermcGuiDll.MLabel()
        Me.miP5 = New monstermcGuiDll.MLabel()
        Me.miAdd5 = New monstermcGuiDll.MGradientButton()
        Me.mi6 = New monstermcGuiDll.MPanel()
        Me.miAv6 = New monstermcGuiDll.MCircleButton()
        Me.miN6 = New monstermcGuiDll.MLabel()
        Me.miD6 = New monstermcGuiDll.MLabel()
        Me.miP6 = New monstermcGuiDll.MLabel()
        Me.miAdd6 = New monstermcGuiDll.MGradientButton()
        Me.mi7 = New monstermcGuiDll.MPanel()
        Me.miAv7 = New monstermcGuiDll.MCircleButton()
        Me.miN7 = New monstermcGuiDll.MLabel()
        Me.miD7 = New monstermcGuiDll.MLabel()
        Me.miP7 = New monstermcGuiDll.MLabel()
        Me.miAdd7 = New monstermcGuiDll.MGradientButton()
        Me.mi8 = New monstermcGuiDll.MPanel()
        Me.miAv8 = New monstermcGuiDll.MCircleButton()
        Me.miN8 = New monstermcGuiDll.MLabel()
        Me.miD8 = New monstermcGuiDll.MLabel()
        Me.miP8 = New monstermcGuiDll.MLabel()
        Me.miAdd8 = New monstermcGuiDll.MGradientButton()
        Me.cardTicket = New monstermcGuiDll.MPanel()
        Me.lblTickT = New monstermcGuiDll.MLabel()
        Me.pTickOpen = New monstermcGuiDll.MLabel()
        Me.sepTick = New monstermcGuiDll.MHSeparator()
        Me.ol0 = New monstermcGuiDll.MPanel()
        Me.olAv0 = New monstermcGuiDll.MCircleButton()
        Me.olN0 = New monstermcGuiDll.MLabel()
        Me.olP0 = New monstermcGuiDll.MLabel()
        Me.olQ0 = New monstermcGuiDll.MNumericUpDown()
        Me.ol1 = New monstermcGuiDll.MPanel()
        Me.olAv1 = New monstermcGuiDll.MCircleButton()
        Me.olN1 = New monstermcGuiDll.MLabel()
        Me.olP1 = New monstermcGuiDll.MLabel()
        Me.olQ1 = New monstermcGuiDll.MNumericUpDown()
        Me.ol2 = New monstermcGuiDll.MPanel()
        Me.olAv2 = New monstermcGuiDll.MCircleButton()
        Me.olN2 = New monstermcGuiDll.MLabel()
        Me.olP2 = New monstermcGuiDll.MLabel()
        Me.olQ2 = New monstermcGuiDll.MNumericUpDown()
        Me.ol3 = New monstermcGuiDll.MPanel()
        Me.olAv3 = New monstermcGuiDll.MCircleButton()
        Me.olN3 = New monstermcGuiDll.MLabel()
        Me.olP3 = New monstermcGuiDll.MLabel()
        Me.olQ3 = New monstermcGuiDll.MNumericUpDown()
        Me.ol4 = New monstermcGuiDll.MPanel()
        Me.olAv4 = New monstermcGuiDll.MCircleButton()
        Me.olN4 = New monstermcGuiDll.MLabel()
        Me.olP4 = New monstermcGuiDll.MLabel()
        Me.olQ4 = New monstermcGuiDll.MNumericUpDown()
        Me.sepTick2 = New monstermcGuiDll.MHSeparator()
        Me.sk0 = New monstermcGuiDll.MLabel()
        Me.sv0 = New monstermcGuiDll.MLabel()
        Me.sk1 = New monstermcGuiDll.MLabel()
        Me.sv1 = New monstermcGuiDll.MLabel()
        Me.sk2 = New monstermcGuiDll.MLabel()
        Me.sv2 = New monstermcGuiDll.MLabel()
        Me.lblTotalK = New monstermcGuiDll.MLabel()
        Me.lblTotalV = New monstermcGuiDll.MLabel()
        Me.pay0 = New monstermcGuiDll.MChip()
        Me.pay1 = New monstermcGuiDll.MChip()
        Me.pay2 = New monstermcGuiDll.MChip()
        Me.btnCharge = New monstermcGuiDll.MGradientButton()
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.bg.SuspendLayout()
        Me.header.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.rail.SuspendLayout()
        Me.cat0.SuspendLayout()
        Me.cat1.SuspendLayout()
        Me.cat2.SuspendLayout()
        Me.cat3.SuspendLayout()
        Me.cat4.SuspendLayout()
        Me.cat5.SuspendLayout()
        Me.cat6.SuspendLayout()
        Me.cardMenu.SuspendLayout()
        Me.mi0.SuspendLayout()
        Me.mi1.SuspendLayout()
        Me.mi2.SuspendLayout()
        Me.mi3.SuspendLayout()
        Me.mi4.SuspendLayout()
        Me.mi5.SuspendLayout()
        Me.mi6.SuspendLayout()
        Me.mi7.SuspendLayout()
        Me.mi8.SuspendLayout()
        Me.cardTicket.SuspendLayout()
        Me.ol0.SuspendLayout()
        Me.ol1.SuspendLayout()
        Me.ol2.SuspendLayout()
        Me.ol3.SuspendLayout()
        Me.ol4.SuspendLayout()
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
        Me.bg.EndColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(16, Byte), Integer), CType(CType(14, Byte), Integer))
        Me.bg.GradientAngle = 135.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bg.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bg.Size = New System.Drawing.Size(1286, 780)
        Me.bg.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bg.StartColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(13, Byte), Integer), CType(CType(12, Byte), Integer))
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
        Me.header.Controls.Add(Me.txtSearch)
        Me.header.Controls.Add(Me.ordType0)
        Me.header.Controls.Add(Me.ordType1)
        Me.header.Controls.Add(Me.ordType2)
        Me.header.Controls.Add(Me.avStaff)
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.Elevation = 2
        Me.header.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.header.FillGradientColor = System.Drawing.Color.Empty
        Me.header.HoverBorderColor = System.Drawing.Color.Empty
        Me.header.HoverFillColor = System.Drawing.Color.Empty
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.header.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.header.ShowShadow = True
        Me.header.Size = New System.Drawing.Size(1286, 52)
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
        Me.avBrand.Location = New System.Drawing.Point(17, 7)
        Me.avBrand.Name = "avBrand"
        Me.avBrand.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.avBrand.PressedColor = System.Drawing.Color.Transparent
        Me.avBrand.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avBrand.RingColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.avBrand.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.avBrand.RingThickness = 2
        Me.avBrand.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.Size = New System.Drawing.Size(38, 38)
        Me.avBrand.TabIndex = 0
        Me.avBrand.Text = "UC"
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
        Me.lblBrand.Location = New System.Drawing.Point(65, 10)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.OutlineColor = System.Drawing.Color.Empty
        Me.lblBrand.ShadowColor = System.Drawing.Color.Empty
        Me.lblBrand.Size = New System.Drawing.Size(189, 24)
        Me.lblBrand.TabIndex = 1
        Me.lblBrand.Text = "Urban Crust"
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
        Me.lblBrandSub.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.lblBrandSub.GlowColor = System.Drawing.Color.Empty
        Me.lblBrandSub.HighlightColor = System.Drawing.Color.Empty
        Me.lblBrandSub.LineColor = System.Drawing.Color.Empty
        Me.lblBrandSub.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBrandSub.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBrandSub.Location = New System.Drawing.Point(65, 29)
        Me.lblBrandSub.Name = "lblBrandSub"
        Me.lblBrandSub.OutlineColor = System.Drawing.Color.Empty
        Me.lblBrandSub.ShadowColor = System.Drawing.Color.Empty
        Me.lblBrandSub.Size = New System.Drawing.Size(189, 17)
        Me.lblBrandSub.TabIndex = 2
        Me.lblBrandSub.Text = "sandwich counter POS"
        Me.lblBrandSub.TextGradientColor = System.Drawing.Color.Empty
        Me.lblBrandSub.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBrandSub.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBrandSub.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBrandSub.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'txtSearch
        '
        Me.txtSearch.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtSearch.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtSearch.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtSearch.CornerRadius = 14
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
        Me.txtSearch.Location = New System.Drawing.Point(343, 10)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtSearch.PlaceholderText = "Search the menu..."
        Me.txtSearch.ShowClearButton = True
        Me.txtSearch.Size = New System.Drawing.Size(257, 33)
        Me.txtSearch.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtSearch.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtSearch.TabIndex = 3
        Me.txtSearch.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtSearch.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtSearch.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtSearch.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtSearch.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'ordType0
        '
        Me.ordType0.BackColor = System.Drawing.Color.Transparent
        Me.ordType0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ordType0.BorderRadius = 17
        Me.ordType0.Checkable = True
        Me.ordType0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ordType0.CloseColor = System.Drawing.Color.Empty
        Me.ordType0.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ordType0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ordType0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.ordType0.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.ordType0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.ordType0.ForeColor = System.Drawing.Color.White
        Me.ordType0.HoverColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.ordType0.ImageSize = 18
        Me.ordType0.ImageSpacing = 6
        Me.ordType0.Location = New System.Drawing.Point(617, 11)
        Me.ordType0.Name = "ordType0"
        Me.ordType0.PressedColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.ordType0.Selected = True
        Me.ordType0.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.ordType0.SelectedTextColor = System.Drawing.Color.White
        Me.ordType0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ordType0.Size = New System.Drawing.Size(86, 29)
        Me.ordType0.TabIndex = 4
        Me.ordType0.Text = "Dine-in"
        Me.ordType0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ordType0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ordType0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ordType0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ordType1
        '
        Me.ordType1.BackColor = System.Drawing.Color.Transparent
        Me.ordType1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ordType1.BorderRadius = 17
        Me.ordType1.Checkable = True
        Me.ordType1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ordType1.CloseColor = System.Drawing.Color.Empty
        Me.ordType1.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ordType1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ordType1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.ordType1.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.ordType1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.ordType1.ForeColor = System.Drawing.Color.White
        Me.ordType1.HoverColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.ordType1.ImageSize = 18
        Me.ordType1.ImageSpacing = 6
        Me.ordType1.Location = New System.Drawing.Point(710, 11)
        Me.ordType1.Name = "ordType1"
        Me.ordType1.PressedColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.ordType1.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.ordType1.SelectedTextColor = System.Drawing.Color.White
        Me.ordType1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ordType1.Size = New System.Drawing.Size(86, 29)
        Me.ordType1.TabIndex = 5
        Me.ordType1.Text = "Takeaway"
        Me.ordType1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ordType1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ordType1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ordType1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ordType2
        '
        Me.ordType2.BackColor = System.Drawing.Color.Transparent
        Me.ordType2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ordType2.BorderRadius = 17
        Me.ordType2.Checkable = True
        Me.ordType2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ordType2.CloseColor = System.Drawing.Color.Empty
        Me.ordType2.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ordType2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ordType2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.ordType2.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.ordType2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.ordType2.ForeColor = System.Drawing.Color.White
        Me.ordType2.HoverColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.ordType2.ImageSize = 18
        Me.ordType2.ImageSpacing = 6
        Me.ordType2.Location = New System.Drawing.Point(802, 11)
        Me.ordType2.Name = "ordType2"
        Me.ordType2.PressedColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.ordType2.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.ordType2.SelectedTextColor = System.Drawing.Color.White
        Me.ordType2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ordType2.Size = New System.Drawing.Size(86, 29)
        Me.ordType2.TabIndex = 6
        Me.ordType2.Text = "Delivery"
        Me.ordType2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ordType2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ordType2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ordType2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'avStaff
        '
        Me.avStaff.BackColor = System.Drawing.Color.Transparent
        Me.avStaff.BadgeBorderColor = System.Drawing.Color.White
        Me.avStaff.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avStaff.BadgeTextColor = System.Drawing.Color.White
        Me.avStaff.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avStaff.BorderRadius = 9999
        Me.avStaff.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avStaff.CheckedRingColor = System.Drawing.Color.Empty
        Me.avStaff.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avStaff.Circular = True
        Me.avStaff.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avStaff.ClipImage = True
        Me.avStaff.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avStaff.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avStaff.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avStaff.FillColor = System.Drawing.Color.Transparent
        Me.avStaff.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.avStaff.ForeColor = System.Drawing.Color.White
        Me.avStaff.HoverColor = System.Drawing.Color.Transparent
        Me.avStaff.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avStaff.HoverRingColor = System.Drawing.Color.Empty
        Me.avStaff.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avStaff.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avStaff.ImagePadding = 0
        Me.avStaff.Location = New System.Drawing.Point(1157, 7)
        Me.avStaff.Name = "avStaff"
        Me.avStaff.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.avStaff.PressedColor = System.Drawing.Color.Transparent
        Me.avStaff.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avStaff.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avStaff.RingColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avStaff.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.avStaff.RingThickness = 2
        Me.avStaff.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avStaff.Size = New System.Drawing.Size(38, 38)
        Me.avStaff.TabIndex = 7
        Me.avStaff.Text = "RS"
        Me.avStaff.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avStaff.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avStaff.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avStaff.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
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
        Me.ctlBox.Location = New System.Drawing.Point(1203, 8)
        Me.ctlBox.MaximizeDotColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ctlBox.MinimizeDotColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(188, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.ctlBox.Name = "ctlBox"
        Me.ctlBox.OutlineColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.ctlBox.PressedColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ctlBox.ShowMaximize = False
        Me.ctlBox.Size = New System.Drawing.Size(45, 35)
        Me.ctlBox.TabIndex = 8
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
        Me.pnlRoot.Controls.Add(Me.cardMenu)
        Me.pnlRoot.Controls.Add(Me.cardTicket)
        Me.pnlRoot.FillColor = System.Drawing.Color.Transparent
        Me.pnlRoot.FillGradientColor = System.Drawing.Color.Empty
        Me.pnlRoot.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pnlRoot.HeaderFont = Nothing
        Me.pnlRoot.HeaderImage = Nothing
        Me.pnlRoot.HeaderTextColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.pnlRoot.Location = New System.Drawing.Point(0, 52)
        Me.pnlRoot.Name = "pnlRoot"
        Me.pnlRoot.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.pnlRoot.PatternColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.pnlRoot.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pnlRoot.Size = New System.Drawing.Size(1286, 728)
        Me.pnlRoot.TabIndex = 1
        '
        'rail
        '
        Me.rail.BackColor = System.Drawing.Color.Transparent
        Me.rail.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rail.BorderGradientColor = System.Drawing.Color.Empty
        Me.rail.BorderRadius = 0
        Me.rail.BorderThickness = 0
        Me.rail.Controls.Add(Me.cat0)
        Me.rail.Controls.Add(Me.cat1)
        Me.rail.Controls.Add(Me.cat2)
        Me.rail.Controls.Add(Me.cat3)
        Me.rail.Controls.Add(Me.cat4)
        Me.rail.Controls.Add(Me.cat5)
        Me.rail.Controls.Add(Me.cat6)
        Me.rail.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.rail.FillGradientColor = System.Drawing.Color.Empty
        Me.rail.HoverBorderColor = System.Drawing.Color.Empty
        Me.rail.HoverFillColor = System.Drawing.Color.Empty
        Me.rail.Location = New System.Drawing.Point(0, 0)
        Me.rail.Name = "rail"
        Me.rail.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rail.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rail.Size = New System.Drawing.Size(141, 728)
        Me.rail.TabIndex = 0
        '
        'cat0
        '
        Me.cat0.BackColor = System.Drawing.Color.Transparent
        Me.cat0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.cat0.BorderGradientColor = System.Drawing.Color.Empty
        Me.cat0.BorderRadius = 16
        Me.cat0.Controls.Add(Me.catAv0)
        Me.cat0.Controls.Add(Me.catL0)
        Me.cat0.FillColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.cat0.FillGradientColor = System.Drawing.Color.Empty
        Me.cat0.HoverBorderColor = System.Drawing.Color.Empty
        Me.cat0.HoverFillColor = System.Drawing.Color.Empty
        Me.cat0.Location = New System.Drawing.Point(10, 17)
        Me.cat0.Name = "cat0"
        Me.cat0.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cat0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cat0.Size = New System.Drawing.Size(120, 55)
        Me.cat0.TabIndex = 0
        '
        'catAv0
        '
        Me.catAv0.BackColor = System.Drawing.Color.Transparent
        Me.catAv0.BadgeBorderColor = System.Drawing.Color.White
        Me.catAv0.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.catAv0.BadgeTextColor = System.Drawing.Color.White
        Me.catAv0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.catAv0.BorderRadius = 9999
        Me.catAv0.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.catAv0.CheckedRingColor = System.Drawing.Color.Empty
        Me.catAv0.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.catAv0.Circular = True
        Me.catAv0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.catAv0.ClipImage = True
        Me.catAv0.Cursor = System.Windows.Forms.Cursors.Hand
        Me.catAv0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.catAv0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.catAv0.FillColor = System.Drawing.Color.Transparent
        Me.catAv0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.catAv0.ForeColor = System.Drawing.Color.White
        Me.catAv0.HoverColor = System.Drawing.Color.Transparent
        Me.catAv0.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.catAv0.HoverRingColor = System.Drawing.Color.Empty
        Me.catAv0.HoverRingColor2 = System.Drawing.Color.Empty
        Me.catAv0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.catAv0.ImagePadding = 0
        Me.catAv0.Location = New System.Drawing.Point(10, 9)
        Me.catAv0.Name = "catAv0"
        Me.catAv0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.catAv0.PressedColor = System.Drawing.Color.Transparent
        Me.catAv0.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.catAv0.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.catAv0.RingColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.catAv0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.catAv0.RingThickness = 2
        Me.catAv0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.catAv0.Size = New System.Drawing.Size(28, 28)
        Me.catAv0.TabIndex = 0
        Me.catAv0.Text = "S"
        Me.catAv0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.catAv0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.catAv0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.catAv0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'catL0
        '
        Me.catL0.AnimationColor = System.Drawing.Color.Empty
        Me.catL0.BackGradientColor = System.Drawing.Color.Empty
        Me.catL0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.catL0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.catL0.DisabledForeColor = System.Drawing.Color.Empty
        Me.catL0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.catL0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.catL0.GlowColor = System.Drawing.Color.Empty
        Me.catL0.HighlightColor = System.Drawing.Color.Empty
        Me.catL0.LineColor = System.Drawing.Color.Empty
        Me.catL0.LineGradientColor = System.Drawing.Color.Empty
        Me.catL0.LinkHoverColor = System.Drawing.Color.Empty
        Me.catL0.Location = New System.Drawing.Point(45, 17)
        Me.catL0.Name = "catL0"
        Me.catL0.OutlineColor = System.Drawing.Color.Empty
        Me.catL0.ShadowColor = System.Drawing.Color.Empty
        Me.catL0.Size = New System.Drawing.Size(69, 19)
        Me.catL0.TabIndex = 1
        Me.catL0.Text = "Sandwiches"
        Me.catL0.TextGradientColor = System.Drawing.Color.Empty
        Me.catL0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.catL0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.catL0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.catL0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cat1
        '
        Me.cat1.BackColor = System.Drawing.Color.Transparent
        Me.cat1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.cat1.BorderGradientColor = System.Drawing.Color.Empty
        Me.cat1.BorderRadius = 16
        Me.cat1.BorderThickness = 0
        Me.cat1.Controls.Add(Me.catAv1)
        Me.cat1.Controls.Add(Me.catL1)
        Me.cat1.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(23, Byte), Integer))
        Me.cat1.FillGradientColor = System.Drawing.Color.Empty
        Me.cat1.HoverBorderColor = System.Drawing.Color.Empty
        Me.cat1.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.cat1.Location = New System.Drawing.Point(10, 85)
        Me.cat1.Name = "cat1"
        Me.cat1.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cat1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cat1.Size = New System.Drawing.Size(120, 55)
        Me.cat1.TabIndex = 1
        '
        'catAv1
        '
        Me.catAv1.BackColor = System.Drawing.Color.Transparent
        Me.catAv1.BadgeBorderColor = System.Drawing.Color.White
        Me.catAv1.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.catAv1.BadgeTextColor = System.Drawing.Color.White
        Me.catAv1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.catAv1.BorderRadius = 9999
        Me.catAv1.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.catAv1.CheckedRingColor = System.Drawing.Color.Empty
        Me.catAv1.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.catAv1.Circular = True
        Me.catAv1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.catAv1.ClipImage = True
        Me.catAv1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.catAv1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.catAv1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.catAv1.FillColor = System.Drawing.Color.Transparent
        Me.catAv1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.catAv1.ForeColor = System.Drawing.Color.White
        Me.catAv1.HoverColor = System.Drawing.Color.Transparent
        Me.catAv1.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.catAv1.HoverRingColor = System.Drawing.Color.Empty
        Me.catAv1.HoverRingColor2 = System.Drawing.Color.Empty
        Me.catAv1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.catAv1.ImagePadding = 0
        Me.catAv1.Location = New System.Drawing.Point(10, 9)
        Me.catAv1.Name = "catAv1"
        Me.catAv1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.catAv1.PressedColor = System.Drawing.Color.Transparent
        Me.catAv1.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.catAv1.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.catAv1.RingColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.catAv1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.catAv1.RingThickness = 2
        Me.catAv1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.catAv1.Size = New System.Drawing.Size(28, 28)
        Me.catAv1.TabIndex = 0
        Me.catAv1.Text = "B"
        Me.catAv1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.catAv1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.catAv1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.catAv1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'catL1
        '
        Me.catL1.AnimationColor = System.Drawing.Color.Empty
        Me.catL1.BackGradientColor = System.Drawing.Color.Empty
        Me.catL1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.catL1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.catL1.DisabledForeColor = System.Drawing.Color.Empty
        Me.catL1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.catL1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.catL1.GlowColor = System.Drawing.Color.Empty
        Me.catL1.HighlightColor = System.Drawing.Color.Empty
        Me.catL1.LineColor = System.Drawing.Color.Empty
        Me.catL1.LineGradientColor = System.Drawing.Color.Empty
        Me.catL1.LinkHoverColor = System.Drawing.Color.Empty
        Me.catL1.Location = New System.Drawing.Point(45, 17)
        Me.catL1.Name = "catL1"
        Me.catL1.OutlineColor = System.Drawing.Color.Empty
        Me.catL1.ShadowColor = System.Drawing.Color.Empty
        Me.catL1.Size = New System.Drawing.Size(69, 19)
        Me.catL1.TabIndex = 1
        Me.catL1.Text = "Burgers"
        Me.catL1.TextGradientColor = System.Drawing.Color.Empty
        Me.catL1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.catL1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.catL1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.catL1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cat2
        '
        Me.cat2.BackColor = System.Drawing.Color.Transparent
        Me.cat2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.cat2.BorderGradientColor = System.Drawing.Color.Empty
        Me.cat2.BorderRadius = 16
        Me.cat2.BorderThickness = 0
        Me.cat2.Controls.Add(Me.catAv2)
        Me.cat2.Controls.Add(Me.catL2)
        Me.cat2.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(23, Byte), Integer))
        Me.cat2.FillGradientColor = System.Drawing.Color.Empty
        Me.cat2.HoverBorderColor = System.Drawing.Color.Empty
        Me.cat2.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.cat2.Location = New System.Drawing.Point(10, 153)
        Me.cat2.Name = "cat2"
        Me.cat2.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cat2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cat2.Size = New System.Drawing.Size(120, 55)
        Me.cat2.TabIndex = 2
        '
        'catAv2
        '
        Me.catAv2.BackColor = System.Drawing.Color.Transparent
        Me.catAv2.BadgeBorderColor = System.Drawing.Color.White
        Me.catAv2.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.catAv2.BadgeTextColor = System.Drawing.Color.White
        Me.catAv2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.catAv2.BorderRadius = 9999
        Me.catAv2.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.catAv2.CheckedRingColor = System.Drawing.Color.Empty
        Me.catAv2.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.catAv2.Circular = True
        Me.catAv2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.catAv2.ClipImage = True
        Me.catAv2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.catAv2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.catAv2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.catAv2.FillColor = System.Drawing.Color.Transparent
        Me.catAv2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.catAv2.ForeColor = System.Drawing.Color.White
        Me.catAv2.HoverColor = System.Drawing.Color.Transparent
        Me.catAv2.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.catAv2.HoverRingColor = System.Drawing.Color.Empty
        Me.catAv2.HoverRingColor2 = System.Drawing.Color.Empty
        Me.catAv2.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.catAv2.ImagePadding = 0
        Me.catAv2.Location = New System.Drawing.Point(10, 9)
        Me.catAv2.Name = "catAv2"
        Me.catAv2.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.catAv2.PressedColor = System.Drawing.Color.Transparent
        Me.catAv2.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.catAv2.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.catAv2.RingColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.catAv2.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.catAv2.RingThickness = 2
        Me.catAv2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.catAv2.Size = New System.Drawing.Size(28, 28)
        Me.catAv2.TabIndex = 0
        Me.catAv2.Text = "W"
        Me.catAv2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.catAv2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.catAv2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.catAv2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'catL2
        '
        Me.catL2.AnimationColor = System.Drawing.Color.Empty
        Me.catL2.BackGradientColor = System.Drawing.Color.Empty
        Me.catL2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.catL2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.catL2.DisabledForeColor = System.Drawing.Color.Empty
        Me.catL2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.catL2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.catL2.GlowColor = System.Drawing.Color.Empty
        Me.catL2.HighlightColor = System.Drawing.Color.Empty
        Me.catL2.LineColor = System.Drawing.Color.Empty
        Me.catL2.LineGradientColor = System.Drawing.Color.Empty
        Me.catL2.LinkHoverColor = System.Drawing.Color.Empty
        Me.catL2.Location = New System.Drawing.Point(45, 17)
        Me.catL2.Name = "catL2"
        Me.catL2.OutlineColor = System.Drawing.Color.Empty
        Me.catL2.ShadowColor = System.Drawing.Color.Empty
        Me.catL2.Size = New System.Drawing.Size(69, 19)
        Me.catL2.TabIndex = 1
        Me.catL2.Text = "Wraps"
        Me.catL2.TextGradientColor = System.Drawing.Color.Empty
        Me.catL2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.catL2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.catL2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.catL2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cat3
        '
        Me.cat3.BackColor = System.Drawing.Color.Transparent
        Me.cat3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.cat3.BorderGradientColor = System.Drawing.Color.Empty
        Me.cat3.BorderRadius = 16
        Me.cat3.BorderThickness = 0
        Me.cat3.Controls.Add(Me.catAv3)
        Me.cat3.Controls.Add(Me.catL3)
        Me.cat3.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(23, Byte), Integer))
        Me.cat3.FillGradientColor = System.Drawing.Color.Empty
        Me.cat3.HoverBorderColor = System.Drawing.Color.Empty
        Me.cat3.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.cat3.Location = New System.Drawing.Point(10, 220)
        Me.cat3.Name = "cat3"
        Me.cat3.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cat3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cat3.Size = New System.Drawing.Size(120, 55)
        Me.cat3.TabIndex = 3
        '
        'catAv3
        '
        Me.catAv3.BackColor = System.Drawing.Color.Transparent
        Me.catAv3.BadgeBorderColor = System.Drawing.Color.White
        Me.catAv3.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.catAv3.BadgeTextColor = System.Drawing.Color.White
        Me.catAv3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.catAv3.BorderRadius = 9999
        Me.catAv3.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.catAv3.CheckedRingColor = System.Drawing.Color.Empty
        Me.catAv3.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.catAv3.Circular = True
        Me.catAv3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.catAv3.ClipImage = True
        Me.catAv3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.catAv3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.catAv3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.catAv3.FillColor = System.Drawing.Color.Transparent
        Me.catAv3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.catAv3.ForeColor = System.Drawing.Color.White
        Me.catAv3.HoverColor = System.Drawing.Color.Transparent
        Me.catAv3.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.catAv3.HoverRingColor = System.Drawing.Color.Empty
        Me.catAv3.HoverRingColor2 = System.Drawing.Color.Empty
        Me.catAv3.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.catAv3.ImagePadding = 0
        Me.catAv3.Location = New System.Drawing.Point(10, 9)
        Me.catAv3.Name = "catAv3"
        Me.catAv3.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.catAv3.PressedColor = System.Drawing.Color.Transparent
        Me.catAv3.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.catAv3.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.catAv3.RingColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.catAv3.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.catAv3.RingThickness = 2
        Me.catAv3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.catAv3.Size = New System.Drawing.Size(28, 28)
        Me.catAv3.TabIndex = 0
        Me.catAv3.Text = "S"
        Me.catAv3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.catAv3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.catAv3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.catAv3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'catL3
        '
        Me.catL3.AnimationColor = System.Drawing.Color.Empty
        Me.catL3.BackGradientColor = System.Drawing.Color.Empty
        Me.catL3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.catL3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.catL3.DisabledForeColor = System.Drawing.Color.Empty
        Me.catL3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.catL3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.catL3.GlowColor = System.Drawing.Color.Empty
        Me.catL3.HighlightColor = System.Drawing.Color.Empty
        Me.catL3.LineColor = System.Drawing.Color.Empty
        Me.catL3.LineGradientColor = System.Drawing.Color.Empty
        Me.catL3.LinkHoverColor = System.Drawing.Color.Empty
        Me.catL3.Location = New System.Drawing.Point(45, 17)
        Me.catL3.Name = "catL3"
        Me.catL3.OutlineColor = System.Drawing.Color.Empty
        Me.catL3.ShadowColor = System.Drawing.Color.Empty
        Me.catL3.Size = New System.Drawing.Size(69, 19)
        Me.catL3.TabIndex = 1
        Me.catL3.Text = "Sides"
        Me.catL3.TextGradientColor = System.Drawing.Color.Empty
        Me.catL3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.catL3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.catL3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.catL3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cat4
        '
        Me.cat4.BackColor = System.Drawing.Color.Transparent
        Me.cat4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.cat4.BorderGradientColor = System.Drawing.Color.Empty
        Me.cat4.BorderRadius = 16
        Me.cat4.BorderThickness = 0
        Me.cat4.Controls.Add(Me.catAv4)
        Me.cat4.Controls.Add(Me.catL4)
        Me.cat4.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(23, Byte), Integer))
        Me.cat4.FillGradientColor = System.Drawing.Color.Empty
        Me.cat4.HoverBorderColor = System.Drawing.Color.Empty
        Me.cat4.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.cat4.Location = New System.Drawing.Point(10, 288)
        Me.cat4.Name = "cat4"
        Me.cat4.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cat4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cat4.Size = New System.Drawing.Size(120, 55)
        Me.cat4.TabIndex = 4
        '
        'catAv4
        '
        Me.catAv4.BackColor = System.Drawing.Color.Transparent
        Me.catAv4.BadgeBorderColor = System.Drawing.Color.White
        Me.catAv4.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.catAv4.BadgeTextColor = System.Drawing.Color.White
        Me.catAv4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.catAv4.BorderRadius = 9999
        Me.catAv4.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.catAv4.CheckedRingColor = System.Drawing.Color.Empty
        Me.catAv4.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.catAv4.Circular = True
        Me.catAv4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.catAv4.ClipImage = True
        Me.catAv4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.catAv4.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.catAv4.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.catAv4.FillColor = System.Drawing.Color.Transparent
        Me.catAv4.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.catAv4.ForeColor = System.Drawing.Color.White
        Me.catAv4.HoverColor = System.Drawing.Color.Transparent
        Me.catAv4.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.catAv4.HoverRingColor = System.Drawing.Color.Empty
        Me.catAv4.HoverRingColor2 = System.Drawing.Color.Empty
        Me.catAv4.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.catAv4.ImagePadding = 0
        Me.catAv4.Location = New System.Drawing.Point(10, 9)
        Me.catAv4.Name = "catAv4"
        Me.catAv4.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.catAv4.PressedColor = System.Drawing.Color.Transparent
        Me.catAv4.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.catAv4.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.catAv4.RingColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.catAv4.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.catAv4.RingThickness = 2
        Me.catAv4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.catAv4.Size = New System.Drawing.Size(28, 28)
        Me.catAv4.TabIndex = 0
        Me.catAv4.Text = "D"
        Me.catAv4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.catAv4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.catAv4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.catAv4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'catL4
        '
        Me.catL4.AnimationColor = System.Drawing.Color.Empty
        Me.catL4.BackGradientColor = System.Drawing.Color.Empty
        Me.catL4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.catL4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.catL4.DisabledForeColor = System.Drawing.Color.Empty
        Me.catL4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.catL4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.catL4.GlowColor = System.Drawing.Color.Empty
        Me.catL4.HighlightColor = System.Drawing.Color.Empty
        Me.catL4.LineColor = System.Drawing.Color.Empty
        Me.catL4.LineGradientColor = System.Drawing.Color.Empty
        Me.catL4.LinkHoverColor = System.Drawing.Color.Empty
        Me.catL4.Location = New System.Drawing.Point(45, 17)
        Me.catL4.Name = "catL4"
        Me.catL4.OutlineColor = System.Drawing.Color.Empty
        Me.catL4.ShadowColor = System.Drawing.Color.Empty
        Me.catL4.Size = New System.Drawing.Size(69, 19)
        Me.catL4.TabIndex = 1
        Me.catL4.Text = "Drinks"
        Me.catL4.TextGradientColor = System.Drawing.Color.Empty
        Me.catL4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.catL4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.catL4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.catL4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cat5
        '
        Me.cat5.BackColor = System.Drawing.Color.Transparent
        Me.cat5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.cat5.BorderGradientColor = System.Drawing.Color.Empty
        Me.cat5.BorderRadius = 16
        Me.cat5.BorderThickness = 0
        Me.cat5.Controls.Add(Me.catAv5)
        Me.cat5.Controls.Add(Me.catL5)
        Me.cat5.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(23, Byte), Integer))
        Me.cat5.FillGradientColor = System.Drawing.Color.Empty
        Me.cat5.HoverBorderColor = System.Drawing.Color.Empty
        Me.cat5.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.cat5.Location = New System.Drawing.Point(10, 355)
        Me.cat5.Name = "cat5"
        Me.cat5.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cat5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cat5.Size = New System.Drawing.Size(120, 55)
        Me.cat5.TabIndex = 5
        '
        'catAv5
        '
        Me.catAv5.BackColor = System.Drawing.Color.Transparent
        Me.catAv5.BadgeBorderColor = System.Drawing.Color.White
        Me.catAv5.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.catAv5.BadgeTextColor = System.Drawing.Color.White
        Me.catAv5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.catAv5.BorderRadius = 9999
        Me.catAv5.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.catAv5.CheckedRingColor = System.Drawing.Color.Empty
        Me.catAv5.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.catAv5.Circular = True
        Me.catAv5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.catAv5.ClipImage = True
        Me.catAv5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.catAv5.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.catAv5.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.catAv5.FillColor = System.Drawing.Color.Transparent
        Me.catAv5.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.catAv5.ForeColor = System.Drawing.Color.White
        Me.catAv5.HoverColor = System.Drawing.Color.Transparent
        Me.catAv5.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.catAv5.HoverRingColor = System.Drawing.Color.Empty
        Me.catAv5.HoverRingColor2 = System.Drawing.Color.Empty
        Me.catAv5.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.catAv5.ImagePadding = 0
        Me.catAv5.Location = New System.Drawing.Point(10, 9)
        Me.catAv5.Name = "catAv5"
        Me.catAv5.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.catAv5.PressedColor = System.Drawing.Color.Transparent
        Me.catAv5.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.catAv5.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.catAv5.RingColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.catAv5.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.catAv5.RingThickness = 2
        Me.catAv5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.catAv5.Size = New System.Drawing.Size(28, 28)
        Me.catAv5.TabIndex = 0
        Me.catAv5.Text = "D"
        Me.catAv5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.catAv5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.catAv5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.catAv5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'catL5
        '
        Me.catL5.AnimationColor = System.Drawing.Color.Empty
        Me.catL5.BackGradientColor = System.Drawing.Color.Empty
        Me.catL5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.catL5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.catL5.DisabledForeColor = System.Drawing.Color.Empty
        Me.catL5.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.catL5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.catL5.GlowColor = System.Drawing.Color.Empty
        Me.catL5.HighlightColor = System.Drawing.Color.Empty
        Me.catL5.LineColor = System.Drawing.Color.Empty
        Me.catL5.LineGradientColor = System.Drawing.Color.Empty
        Me.catL5.LinkHoverColor = System.Drawing.Color.Empty
        Me.catL5.Location = New System.Drawing.Point(45, 17)
        Me.catL5.Name = "catL5"
        Me.catL5.OutlineColor = System.Drawing.Color.Empty
        Me.catL5.ShadowColor = System.Drawing.Color.Empty
        Me.catL5.Size = New System.Drawing.Size(69, 19)
        Me.catL5.TabIndex = 1
        Me.catL5.Text = "Desserts"
        Me.catL5.TextGradientColor = System.Drawing.Color.Empty
        Me.catL5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.catL5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.catL5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.catL5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cat6
        '
        Me.cat6.BackColor = System.Drawing.Color.Transparent
        Me.cat6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.cat6.BorderGradientColor = System.Drawing.Color.Empty
        Me.cat6.BorderRadius = 16
        Me.cat6.BorderThickness = 0
        Me.cat6.Controls.Add(Me.catAv6)
        Me.cat6.Controls.Add(Me.catL6)
        Me.cat6.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(23, Byte), Integer))
        Me.cat6.FillGradientColor = System.Drawing.Color.Empty
        Me.cat6.HoverBorderColor = System.Drawing.Color.Empty
        Me.cat6.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.cat6.Location = New System.Drawing.Point(10, 423)
        Me.cat6.Name = "cat6"
        Me.cat6.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cat6.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cat6.Size = New System.Drawing.Size(120, 55)
        Me.cat6.TabIndex = 6
        '
        'catAv6
        '
        Me.catAv6.BackColor = System.Drawing.Color.Transparent
        Me.catAv6.BadgeBorderColor = System.Drawing.Color.White
        Me.catAv6.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.catAv6.BadgeTextColor = System.Drawing.Color.White
        Me.catAv6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.catAv6.BorderRadius = 9999
        Me.catAv6.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.catAv6.CheckedRingColor = System.Drawing.Color.Empty
        Me.catAv6.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.catAv6.Circular = True
        Me.catAv6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.catAv6.ClipImage = True
        Me.catAv6.Cursor = System.Windows.Forms.Cursors.Hand
        Me.catAv6.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.catAv6.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.catAv6.FillColor = System.Drawing.Color.Transparent
        Me.catAv6.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.catAv6.ForeColor = System.Drawing.Color.White
        Me.catAv6.HoverColor = System.Drawing.Color.Transparent
        Me.catAv6.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.catAv6.HoverRingColor = System.Drawing.Color.Empty
        Me.catAv6.HoverRingColor2 = System.Drawing.Color.Empty
        Me.catAv6.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.catAv6.ImagePadding = 0
        Me.catAv6.Location = New System.Drawing.Point(10, 9)
        Me.catAv6.Name = "catAv6"
        Me.catAv6.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.catAv6.PressedColor = System.Drawing.Color.Transparent
        Me.catAv6.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.catAv6.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.catAv6.RingColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.catAv6.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.catAv6.RingThickness = 2
        Me.catAv6.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.catAv6.Size = New System.Drawing.Size(28, 28)
        Me.catAv6.TabIndex = 0
        Me.catAv6.Text = "C"
        Me.catAv6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.catAv6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.catAv6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.catAv6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'catL6
        '
        Me.catL6.AnimationColor = System.Drawing.Color.Empty
        Me.catL6.BackGradientColor = System.Drawing.Color.Empty
        Me.catL6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.catL6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.catL6.DisabledForeColor = System.Drawing.Color.Empty
        Me.catL6.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.catL6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.catL6.GlowColor = System.Drawing.Color.Empty
        Me.catL6.HighlightColor = System.Drawing.Color.Empty
        Me.catL6.LineColor = System.Drawing.Color.Empty
        Me.catL6.LineGradientColor = System.Drawing.Color.Empty
        Me.catL6.LinkHoverColor = System.Drawing.Color.Empty
        Me.catL6.Location = New System.Drawing.Point(45, 17)
        Me.catL6.Name = "catL6"
        Me.catL6.OutlineColor = System.Drawing.Color.Empty
        Me.catL6.ShadowColor = System.Drawing.Color.Empty
        Me.catL6.Size = New System.Drawing.Size(69, 19)
        Me.catL6.TabIndex = 1
        Me.catL6.Text = "Combos"
        Me.catL6.TextGradientColor = System.Drawing.Color.Empty
        Me.catL6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.catL6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.catL6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.catL6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardMenu
        '
        Me.cardMenu.BackColor = System.Drawing.Color.Transparent
        Me.cardMenu.BorderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.cardMenu.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardMenu.BorderRadius = 16
        Me.cardMenu.Controls.Add(Me.lblMenuT)
        Me.cardMenu.Controls.Add(Me.pMenuN)
        Me.cardMenu.Controls.Add(Me.sepMenu)
        Me.cardMenu.Controls.Add(Me.mi0)
        Me.cardMenu.Controls.Add(Me.mi1)
        Me.cardMenu.Controls.Add(Me.mi2)
        Me.cardMenu.Controls.Add(Me.mi3)
        Me.cardMenu.Controls.Add(Me.mi4)
        Me.cardMenu.Controls.Add(Me.mi5)
        Me.cardMenu.Controls.Add(Me.mi6)
        Me.cardMenu.Controls.Add(Me.mi7)
        Me.cardMenu.Controls.Add(Me.mi8)
        Me.cardMenu.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(23, Byte), Integer))
        Me.cardMenu.FillGradientColor = System.Drawing.Color.Empty
        Me.cardMenu.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardMenu.HoverFillColor = System.Drawing.Color.Empty
        Me.cardMenu.Location = New System.Drawing.Point(154, 14)
        Me.cardMenu.Name = "cardMenu"
        Me.cardMenu.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardMenu.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardMenu.Size = New System.Drawing.Size(717, 700)
        Me.cardMenu.TabIndex = 1
        '
        'lblMenuT
        '
        Me.lblMenuT.AnimationColor = System.Drawing.Color.Empty
        Me.lblMenuT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblMenuT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblMenuT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblMenuT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblMenuT.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblMenuT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.lblMenuT.GlowColor = System.Drawing.Color.Empty
        Me.lblMenuT.HighlightColor = System.Drawing.Color.Empty
        Me.lblMenuT.LineColor = System.Drawing.Color.Empty
        Me.lblMenuT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblMenuT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblMenuT.Location = New System.Drawing.Point(19, 12)
        Me.lblMenuT.Name = "lblMenuT"
        Me.lblMenuT.OutlineColor = System.Drawing.Color.Empty
        Me.lblMenuT.ShadowColor = System.Drawing.Color.Empty
        Me.lblMenuT.Size = New System.Drawing.Size(223, 26)
        Me.lblMenuT.TabIndex = 0
        Me.lblMenuT.Text = "Sandwiches"
        Me.lblMenuT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblMenuT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblMenuT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblMenuT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblMenuT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pMenuN
        '
        Me.pMenuN.AnimationColor = System.Drawing.Color.Empty
        Me.pMenuN.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.pMenuN.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pMenuN.BorderRadius = 13
        Me.pMenuN.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pMenuN.DisabledForeColor = System.Drawing.Color.Empty
        Me.pMenuN.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pMenuN.ForeColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.pMenuN.GlowColor = System.Drawing.Color.Empty
        Me.pMenuN.HighlightColor = System.Drawing.Color.Empty
        Me.pMenuN.LineColor = System.Drawing.Color.Empty
        Me.pMenuN.LineGradientColor = System.Drawing.Color.Empty
        Me.pMenuN.LinkHoverColor = System.Drawing.Color.Empty
        Me.pMenuN.Location = New System.Drawing.Point(223, 14)
        Me.pMenuN.Name = "pMenuN"
        Me.pMenuN.OutlineColor = System.Drawing.Color.Empty
        Me.pMenuN.ShadowColor = System.Drawing.Color.Empty
        Me.pMenuN.Size = New System.Drawing.Size(77, 23)
        Me.pMenuN.TabIndex = 1
        Me.pMenuN.Text = "12 items"
        Me.pMenuN.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pMenuN.TextGradientColor = System.Drawing.Color.Empty
        Me.pMenuN.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pMenuN.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pMenuN.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pMenuN.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepMenu
        '
        Me.sepMenu.BackColor = System.Drawing.Color.Transparent
        Me.sepMenu.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepMenu.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepMenu.HoverColor = System.Drawing.Color.Empty
        Me.sepMenu.LineColor = System.Drawing.Color.FromArgb(CType(CType(62, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepMenu.Location = New System.Drawing.Point(17, 47)
        Me.sepMenu.Name = "sepMenu"
        Me.sepMenu.OrnamentColor = System.Drawing.Color.Empty
        Me.sepMenu.Size = New System.Drawing.Size(686, 9)
        Me.sepMenu.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepMenu.TabIndex = 2
        Me.sepMenu.TabStop = False
        Me.sepMenu.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepMenu.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepMenu.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepMenu.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'mi0
        '
        Me.mi0.BackColor = System.Drawing.Color.Transparent
        Me.mi0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.mi0.BorderGradientColor = System.Drawing.Color.Empty
        Me.mi0.BorderRadius = 16
        Me.mi0.Controls.Add(Me.miAv0)
        Me.mi0.Controls.Add(Me.miN0)
        Me.mi0.Controls.Add(Me.miD0)
        Me.mi0.Controls.Add(Me.miP0)
        Me.mi0.Controls.Add(Me.miAdd0)
        Me.mi0.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.mi0.FillGradientColor = System.Drawing.Color.Empty
        Me.mi0.HoverBorderColor = System.Drawing.Color.Empty
        Me.mi0.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.mi0.Location = New System.Drawing.Point(17, 64)
        Me.mi0.Name = "mi0"
        Me.mi0.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.mi0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.mi0.Size = New System.Drawing.Size(216, 120)
        Me.mi0.TabIndex = 3
        '
        'miAv0
        '
        Me.miAv0.BackColor = System.Drawing.Color.Transparent
        Me.miAv0.BadgeBorderColor = System.Drawing.Color.White
        Me.miAv0.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.miAv0.BadgeTextColor = System.Drawing.Color.White
        Me.miAv0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.miAv0.BorderRadius = 9999
        Me.miAv0.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.miAv0.CheckedRingColor = System.Drawing.Color.Empty
        Me.miAv0.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.miAv0.Circular = True
        Me.miAv0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miAv0.ClipImage = True
        Me.miAv0.Cursor = System.Windows.Forms.Cursors.Hand
        Me.miAv0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miAv0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.miAv0.FillColor = System.Drawing.Color.Transparent
        Me.miAv0.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.miAv0.ForeColor = System.Drawing.Color.White
        Me.miAv0.HoverColor = System.Drawing.Color.Transparent
        Me.miAv0.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv0.HoverRingColor = System.Drawing.Color.Empty
        Me.miAv0.HoverRingColor2 = System.Drawing.Color.Empty
        Me.miAv0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.miAv0.ImagePadding = 0
        Me.miAv0.Location = New System.Drawing.Point(12, 12)
        Me.miAv0.Name = "miAv0"
        Me.miAv0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.miAv0.PressedColor = System.Drawing.Color.Transparent
        Me.miAv0.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv0.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.miAv0.RingColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.miAv0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.miAv0.RingThickness = 2
        Me.miAv0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv0.Size = New System.Drawing.Size(40, 40)
        Me.miAv0.TabIndex = 0
        Me.miAv0.Text = "ST"
        Me.miAv0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miAv0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miAv0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miAv0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miN0
        '
        Me.miN0.AnimationColor = System.Drawing.Color.Empty
        Me.miN0.BackGradientColor = System.Drawing.Color.Empty
        Me.miN0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miN0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miN0.DisabledForeColor = System.Drawing.Color.Empty
        Me.miN0.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.miN0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.miN0.GlowColor = System.Drawing.Color.Empty
        Me.miN0.HighlightColor = System.Drawing.Color.Empty
        Me.miN0.LineColor = System.Drawing.Color.Empty
        Me.miN0.LineGradientColor = System.Drawing.Color.Empty
        Me.miN0.LinkHoverColor = System.Drawing.Color.Empty
        Me.miN0.Location = New System.Drawing.Point(60, 12)
        Me.miN0.Name = "miN0"
        Me.miN0.OutlineColor = System.Drawing.Color.Empty
        Me.miN0.ShadowColor = System.Drawing.Color.Empty
        Me.miN0.Size = New System.Drawing.Size(146, 19)
        Me.miN0.TabIndex = 1
        Me.miN0.Text = "Smoked Turkey Club"
        Me.miN0.TextGradientColor = System.Drawing.Color.Empty
        Me.miN0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miN0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miN0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miN0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miD0
        '
        Me.miD0.AnimationColor = System.Drawing.Color.Empty
        Me.miD0.BackGradientColor = System.Drawing.Color.Empty
        Me.miD0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miD0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miD0.DisabledForeColor = System.Drawing.Color.Empty
        Me.miD0.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.miD0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.miD0.GlowColor = System.Drawing.Color.Empty
        Me.miD0.HighlightColor = System.Drawing.Color.Empty
        Me.miD0.LineColor = System.Drawing.Color.Empty
        Me.miD0.LineGradientColor = System.Drawing.Color.Empty
        Me.miD0.LinkHoverColor = System.Drawing.Color.Empty
        Me.miD0.Location = New System.Drawing.Point(60, 33)
        Me.miD0.Name = "miD0"
        Me.miD0.OutlineColor = System.Drawing.Color.Empty
        Me.miD0.ShadowColor = System.Drawing.Color.Empty
        Me.miD0.Size = New System.Drawing.Size(146, 29)
        Me.miD0.TabIndex = 2
        Me.miD0.Text = "Turkey, bacon, avocado"
        Me.miD0.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.miD0.TextGradientColor = System.Drawing.Color.Empty
        Me.miD0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miD0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miD0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miD0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.miD0.WordWrap = True
        '
        'miP0
        '
        Me.miP0.AnimationColor = System.Drawing.Color.Empty
        Me.miP0.BackGradientColor = System.Drawing.Color.Empty
        Me.miP0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miP0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miP0.DisabledForeColor = System.Drawing.Color.Empty
        Me.miP0.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.miP0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.miP0.GlowColor = System.Drawing.Color.Empty
        Me.miP0.HighlightColor = System.Drawing.Color.Empty
        Me.miP0.LineColor = System.Drawing.Color.Empty
        Me.miP0.LineGradientColor = System.Drawing.Color.Empty
        Me.miP0.LinkHoverColor = System.Drawing.Color.Empty
        Me.miP0.Location = New System.Drawing.Point(12, 83)
        Me.miP0.Name = "miP0"
        Me.miP0.OutlineColor = System.Drawing.Color.Empty
        Me.miP0.ShadowColor = System.Drawing.Color.Empty
        Me.miP0.Size = New System.Drawing.Size(77, 26)
        Me.miP0.TabIndex = 3
        Me.miP0.Text = "$8.50"
        Me.miP0.TextGradientColor = System.Drawing.Color.Empty
        Me.miP0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miP0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miP0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miP0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miAdd0
        '
        Me.miAdd0.BackColor = System.Drawing.Color.Transparent
        Me.miAdd0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.miAdd0.BorderRadius = 10
        Me.miAdd0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miAdd0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miAdd0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.miAdd0.FillColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.miAdd0.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.miAdd0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.miAdd0.ForeColor = System.Drawing.Color.White
        Me.miAdd0.HoverColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.miAdd0.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.miAdd0.HoverTextColor = System.Drawing.Color.Empty
        Me.miAdd0.Location = New System.Drawing.Point(130, 85)
        Me.miAdd0.Name = "miAdd0"
        Me.miAdd0.PressedColor = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.miAdd0.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.miAdd0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAdd0.Size = New System.Drawing.Size(74, 28)
        Me.miAdd0.TabIndex = 4
        Me.miAdd0.Text = "+ Add"
        Me.miAdd0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miAdd0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miAdd0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miAdd0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'mi1
        '
        Me.mi1.BackColor = System.Drawing.Color.Transparent
        Me.mi1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.mi1.BorderGradientColor = System.Drawing.Color.Empty
        Me.mi1.BorderRadius = 16
        Me.mi1.Controls.Add(Me.miAv1)
        Me.mi1.Controls.Add(Me.miN1)
        Me.mi1.Controls.Add(Me.miD1)
        Me.mi1.Controls.Add(Me.miP1)
        Me.mi1.Controls.Add(Me.miAdd1)
        Me.mi1.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.mi1.FillGradientColor = System.Drawing.Color.Empty
        Me.mi1.HoverBorderColor = System.Drawing.Color.Empty
        Me.mi1.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.mi1.Location = New System.Drawing.Point(245, 64)
        Me.mi1.Name = "mi1"
        Me.mi1.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.mi1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.mi1.Size = New System.Drawing.Size(216, 120)
        Me.mi1.TabIndex = 4
        '
        'miAv1
        '
        Me.miAv1.BackColor = System.Drawing.Color.Transparent
        Me.miAv1.BadgeBorderColor = System.Drawing.Color.White
        Me.miAv1.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.miAv1.BadgeTextColor = System.Drawing.Color.White
        Me.miAv1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.miAv1.BorderRadius = 9999
        Me.miAv1.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.miAv1.CheckedRingColor = System.Drawing.Color.Empty
        Me.miAv1.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.miAv1.Circular = True
        Me.miAv1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miAv1.ClipImage = True
        Me.miAv1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.miAv1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miAv1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.miAv1.FillColor = System.Drawing.Color.Transparent
        Me.miAv1.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.miAv1.ForeColor = System.Drawing.Color.White
        Me.miAv1.HoverColor = System.Drawing.Color.Transparent
        Me.miAv1.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv1.HoverRingColor = System.Drawing.Color.Empty
        Me.miAv1.HoverRingColor2 = System.Drawing.Color.Empty
        Me.miAv1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.miAv1.ImagePadding = 0
        Me.miAv1.Location = New System.Drawing.Point(12, 12)
        Me.miAv1.Name = "miAv1"
        Me.miAv1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.miAv1.PressedColor = System.Drawing.Color.Transparent
        Me.miAv1.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv1.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.miAv1.RingColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.miAv1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.miAv1.RingThickness = 2
        Me.miAv1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv1.Size = New System.Drawing.Size(40, 40)
        Me.miAv1.TabIndex = 0
        Me.miAv1.Text = "CR"
        Me.miAv1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miAv1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miAv1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miAv1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miN1
        '
        Me.miN1.AnimationColor = System.Drawing.Color.Empty
        Me.miN1.BackGradientColor = System.Drawing.Color.Empty
        Me.miN1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miN1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miN1.DisabledForeColor = System.Drawing.Color.Empty
        Me.miN1.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.miN1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.miN1.GlowColor = System.Drawing.Color.Empty
        Me.miN1.HighlightColor = System.Drawing.Color.Empty
        Me.miN1.LineColor = System.Drawing.Color.Empty
        Me.miN1.LineGradientColor = System.Drawing.Color.Empty
        Me.miN1.LinkHoverColor = System.Drawing.Color.Empty
        Me.miN1.Location = New System.Drawing.Point(60, 12)
        Me.miN1.Name = "miN1"
        Me.miN1.OutlineColor = System.Drawing.Color.Empty
        Me.miN1.ShadowColor = System.Drawing.Color.Empty
        Me.miN1.Size = New System.Drawing.Size(146, 19)
        Me.miN1.TabIndex = 1
        Me.miN1.Text = "Classic Reuben"
        Me.miN1.TextGradientColor = System.Drawing.Color.Empty
        Me.miN1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miN1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miN1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miN1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miD1
        '
        Me.miD1.AnimationColor = System.Drawing.Color.Empty
        Me.miD1.BackGradientColor = System.Drawing.Color.Empty
        Me.miD1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miD1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miD1.DisabledForeColor = System.Drawing.Color.Empty
        Me.miD1.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.miD1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.miD1.GlowColor = System.Drawing.Color.Empty
        Me.miD1.HighlightColor = System.Drawing.Color.Empty
        Me.miD1.LineColor = System.Drawing.Color.Empty
        Me.miD1.LineGradientColor = System.Drawing.Color.Empty
        Me.miD1.LinkHoverColor = System.Drawing.Color.Empty
        Me.miD1.Location = New System.Drawing.Point(60, 33)
        Me.miD1.Name = "miD1"
        Me.miD1.OutlineColor = System.Drawing.Color.Empty
        Me.miD1.ShadowColor = System.Drawing.Color.Empty
        Me.miD1.Size = New System.Drawing.Size(146, 29)
        Me.miD1.TabIndex = 2
        Me.miD1.Text = "Corned beef, kraut, swiss"
        Me.miD1.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.miD1.TextGradientColor = System.Drawing.Color.Empty
        Me.miD1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miD1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miD1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miD1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.miD1.WordWrap = True
        '
        'miP1
        '
        Me.miP1.AnimationColor = System.Drawing.Color.Empty
        Me.miP1.BackGradientColor = System.Drawing.Color.Empty
        Me.miP1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miP1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miP1.DisabledForeColor = System.Drawing.Color.Empty
        Me.miP1.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.miP1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.miP1.GlowColor = System.Drawing.Color.Empty
        Me.miP1.HighlightColor = System.Drawing.Color.Empty
        Me.miP1.LineColor = System.Drawing.Color.Empty
        Me.miP1.LineGradientColor = System.Drawing.Color.Empty
        Me.miP1.LinkHoverColor = System.Drawing.Color.Empty
        Me.miP1.Location = New System.Drawing.Point(12, 83)
        Me.miP1.Name = "miP1"
        Me.miP1.OutlineColor = System.Drawing.Color.Empty
        Me.miP1.ShadowColor = System.Drawing.Color.Empty
        Me.miP1.Size = New System.Drawing.Size(77, 26)
        Me.miP1.TabIndex = 3
        Me.miP1.Text = "$9.25"
        Me.miP1.TextGradientColor = System.Drawing.Color.Empty
        Me.miP1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miP1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miP1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miP1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miAdd1
        '
        Me.miAdd1.BackColor = System.Drawing.Color.Transparent
        Me.miAdd1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.miAdd1.BorderRadius = 10
        Me.miAdd1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miAdd1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miAdd1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.miAdd1.FillColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.miAdd1.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.miAdd1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.miAdd1.ForeColor = System.Drawing.Color.White
        Me.miAdd1.HoverColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.miAdd1.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.miAdd1.HoverTextColor = System.Drawing.Color.Empty
        Me.miAdd1.Location = New System.Drawing.Point(130, 85)
        Me.miAdd1.Name = "miAdd1"
        Me.miAdd1.PressedColor = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.miAdd1.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.miAdd1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAdd1.Size = New System.Drawing.Size(74, 28)
        Me.miAdd1.TabIndex = 4
        Me.miAdd1.Text = "+ Add"
        Me.miAdd1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miAdd1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miAdd1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miAdd1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'mi2
        '
        Me.mi2.BackColor = System.Drawing.Color.Transparent
        Me.mi2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.mi2.BorderGradientColor = System.Drawing.Color.Empty
        Me.mi2.BorderRadius = 16
        Me.mi2.Controls.Add(Me.miAv2)
        Me.mi2.Controls.Add(Me.miN2)
        Me.mi2.Controls.Add(Me.miD2)
        Me.mi2.Controls.Add(Me.miP2)
        Me.mi2.Controls.Add(Me.miAdd2)
        Me.mi2.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.mi2.FillGradientColor = System.Drawing.Color.Empty
        Me.mi2.HoverBorderColor = System.Drawing.Color.Empty
        Me.mi2.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.mi2.Location = New System.Drawing.Point(473, 64)
        Me.mi2.Name = "mi2"
        Me.mi2.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.mi2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.mi2.Size = New System.Drawing.Size(216, 120)
        Me.mi2.TabIndex = 5
        '
        'miAv2
        '
        Me.miAv2.BackColor = System.Drawing.Color.Transparent
        Me.miAv2.BadgeBorderColor = System.Drawing.Color.White
        Me.miAv2.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.miAv2.BadgeTextColor = System.Drawing.Color.White
        Me.miAv2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.miAv2.BorderRadius = 9999
        Me.miAv2.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.miAv2.CheckedRingColor = System.Drawing.Color.Empty
        Me.miAv2.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.miAv2.Circular = True
        Me.miAv2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miAv2.ClipImage = True
        Me.miAv2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.miAv2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miAv2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.miAv2.FillColor = System.Drawing.Color.Transparent
        Me.miAv2.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.miAv2.ForeColor = System.Drawing.Color.White
        Me.miAv2.HoverColor = System.Drawing.Color.Transparent
        Me.miAv2.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv2.HoverRingColor = System.Drawing.Color.Empty
        Me.miAv2.HoverRingColor2 = System.Drawing.Color.Empty
        Me.miAv2.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.miAv2.ImagePadding = 0
        Me.miAv2.Location = New System.Drawing.Point(12, 12)
        Me.miAv2.Name = "miAv2"
        Me.miAv2.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.miAv2.PressedColor = System.Drawing.Color.Transparent
        Me.miAv2.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv2.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.miAv2.RingColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.miAv2.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.miAv2.RingThickness = 2
        Me.miAv2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv2.Size = New System.Drawing.Size(40, 40)
        Me.miAv2.TabIndex = 0
        Me.miAv2.Text = "CP"
        Me.miAv2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miAv2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miAv2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miAv2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miN2
        '
        Me.miN2.AnimationColor = System.Drawing.Color.Empty
        Me.miN2.BackGradientColor = System.Drawing.Color.Empty
        Me.miN2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miN2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miN2.DisabledForeColor = System.Drawing.Color.Empty
        Me.miN2.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.miN2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.miN2.GlowColor = System.Drawing.Color.Empty
        Me.miN2.HighlightColor = System.Drawing.Color.Empty
        Me.miN2.LineColor = System.Drawing.Color.Empty
        Me.miN2.LineGradientColor = System.Drawing.Color.Empty
        Me.miN2.LinkHoverColor = System.Drawing.Color.Empty
        Me.miN2.Location = New System.Drawing.Point(60, 12)
        Me.miN2.Name = "miN2"
        Me.miN2.OutlineColor = System.Drawing.Color.Empty
        Me.miN2.ShadowColor = System.Drawing.Color.Empty
        Me.miN2.Size = New System.Drawing.Size(146, 19)
        Me.miN2.TabIndex = 1
        Me.miN2.Text = "Caprese Panini"
        Me.miN2.TextGradientColor = System.Drawing.Color.Empty
        Me.miN2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miN2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miN2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miN2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miD2
        '
        Me.miD2.AnimationColor = System.Drawing.Color.Empty
        Me.miD2.BackGradientColor = System.Drawing.Color.Empty
        Me.miD2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miD2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miD2.DisabledForeColor = System.Drawing.Color.Empty
        Me.miD2.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.miD2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.miD2.GlowColor = System.Drawing.Color.Empty
        Me.miD2.HighlightColor = System.Drawing.Color.Empty
        Me.miD2.LineColor = System.Drawing.Color.Empty
        Me.miD2.LineGradientColor = System.Drawing.Color.Empty
        Me.miD2.LinkHoverColor = System.Drawing.Color.Empty
        Me.miD2.Location = New System.Drawing.Point(60, 33)
        Me.miD2.Name = "miD2"
        Me.miD2.OutlineColor = System.Drawing.Color.Empty
        Me.miD2.ShadowColor = System.Drawing.Color.Empty
        Me.miD2.Size = New System.Drawing.Size(146, 29)
        Me.miD2.TabIndex = 2
        Me.miD2.Text = "Mozzarella, tomato, basil"
        Me.miD2.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.miD2.TextGradientColor = System.Drawing.Color.Empty
        Me.miD2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miD2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miD2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miD2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.miD2.WordWrap = True
        '
        'miP2
        '
        Me.miP2.AnimationColor = System.Drawing.Color.Empty
        Me.miP2.BackGradientColor = System.Drawing.Color.Empty
        Me.miP2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miP2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miP2.DisabledForeColor = System.Drawing.Color.Empty
        Me.miP2.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.miP2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.miP2.GlowColor = System.Drawing.Color.Empty
        Me.miP2.HighlightColor = System.Drawing.Color.Empty
        Me.miP2.LineColor = System.Drawing.Color.Empty
        Me.miP2.LineGradientColor = System.Drawing.Color.Empty
        Me.miP2.LinkHoverColor = System.Drawing.Color.Empty
        Me.miP2.Location = New System.Drawing.Point(12, 83)
        Me.miP2.Name = "miP2"
        Me.miP2.OutlineColor = System.Drawing.Color.Empty
        Me.miP2.ShadowColor = System.Drawing.Color.Empty
        Me.miP2.Size = New System.Drawing.Size(77, 26)
        Me.miP2.TabIndex = 3
        Me.miP2.Text = "$7.75"
        Me.miP2.TextGradientColor = System.Drawing.Color.Empty
        Me.miP2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miP2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miP2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miP2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miAdd2
        '
        Me.miAdd2.BackColor = System.Drawing.Color.Transparent
        Me.miAdd2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.miAdd2.BorderRadius = 10
        Me.miAdd2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miAdd2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miAdd2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.miAdd2.FillColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.miAdd2.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.miAdd2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.miAdd2.ForeColor = System.Drawing.Color.White
        Me.miAdd2.HoverColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.miAdd2.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.miAdd2.HoverTextColor = System.Drawing.Color.Empty
        Me.miAdd2.Location = New System.Drawing.Point(130, 85)
        Me.miAdd2.Name = "miAdd2"
        Me.miAdd2.PressedColor = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.miAdd2.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.miAdd2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAdd2.Size = New System.Drawing.Size(74, 28)
        Me.miAdd2.TabIndex = 4
        Me.miAdd2.Text = "+ Add"
        Me.miAdd2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miAdd2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miAdd2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miAdd2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'mi3
        '
        Me.mi3.BackColor = System.Drawing.Color.Transparent
        Me.mi3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.mi3.BorderGradientColor = System.Drawing.Color.Empty
        Me.mi3.BorderRadius = 16
        Me.mi3.Controls.Add(Me.miAv3)
        Me.mi3.Controls.Add(Me.miN3)
        Me.mi3.Controls.Add(Me.miD3)
        Me.mi3.Controls.Add(Me.miP3)
        Me.mi3.Controls.Add(Me.miAdd3)
        Me.mi3.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.mi3.FillGradientColor = System.Drawing.Color.Empty
        Me.mi3.HoverBorderColor = System.Drawing.Color.Empty
        Me.mi3.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.mi3.Location = New System.Drawing.Point(17, 194)
        Me.mi3.Name = "mi3"
        Me.mi3.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.mi3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.mi3.Size = New System.Drawing.Size(216, 120)
        Me.mi3.TabIndex = 6
        '
        'miAv3
        '
        Me.miAv3.BackColor = System.Drawing.Color.Transparent
        Me.miAv3.BadgeBorderColor = System.Drawing.Color.White
        Me.miAv3.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.miAv3.BadgeTextColor = System.Drawing.Color.White
        Me.miAv3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.miAv3.BorderRadius = 9999
        Me.miAv3.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.miAv3.CheckedRingColor = System.Drawing.Color.Empty
        Me.miAv3.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.miAv3.Circular = True
        Me.miAv3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miAv3.ClipImage = True
        Me.miAv3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.miAv3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miAv3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.miAv3.FillColor = System.Drawing.Color.Transparent
        Me.miAv3.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.miAv3.ForeColor = System.Drawing.Color.White
        Me.miAv3.HoverColor = System.Drawing.Color.Transparent
        Me.miAv3.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv3.HoverRingColor = System.Drawing.Color.Empty
        Me.miAv3.HoverRingColor2 = System.Drawing.Color.Empty
        Me.miAv3.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.miAv3.ImagePadding = 0
        Me.miAv3.Location = New System.Drawing.Point(12, 12)
        Me.miAv3.Name = "miAv3"
        Me.miAv3.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.miAv3.PressedColor = System.Drawing.Color.Transparent
        Me.miAv3.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv3.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.miAv3.RingColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.miAv3.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.miAv3.RingThickness = 2
        Me.miAv3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv3.Size = New System.Drawing.Size(40, 40)
        Me.miAv3.TabIndex = 0
        Me.miAv3.Text = "BC"
        Me.miAv3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miAv3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miAv3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miAv3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miN3
        '
        Me.miN3.AnimationColor = System.Drawing.Color.Empty
        Me.miN3.BackGradientColor = System.Drawing.Color.Empty
        Me.miN3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miN3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miN3.DisabledForeColor = System.Drawing.Color.Empty
        Me.miN3.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.miN3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.miN3.GlowColor = System.Drawing.Color.Empty
        Me.miN3.HighlightColor = System.Drawing.Color.Empty
        Me.miN3.LineColor = System.Drawing.Color.Empty
        Me.miN3.LineGradientColor = System.Drawing.Color.Empty
        Me.miN3.LinkHoverColor = System.Drawing.Color.Empty
        Me.miN3.Location = New System.Drawing.Point(60, 12)
        Me.miN3.Name = "miN3"
        Me.miN3.OutlineColor = System.Drawing.Color.Empty
        Me.miN3.ShadowColor = System.Drawing.Color.Empty
        Me.miN3.Size = New System.Drawing.Size(146, 19)
        Me.miN3.TabIndex = 1
        Me.miN3.Text = "Buffalo Chicken"
        Me.miN3.TextGradientColor = System.Drawing.Color.Empty
        Me.miN3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miN3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miN3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miN3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miD3
        '
        Me.miD3.AnimationColor = System.Drawing.Color.Empty
        Me.miD3.BackGradientColor = System.Drawing.Color.Empty
        Me.miD3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miD3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miD3.DisabledForeColor = System.Drawing.Color.Empty
        Me.miD3.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.miD3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.miD3.GlowColor = System.Drawing.Color.Empty
        Me.miD3.HighlightColor = System.Drawing.Color.Empty
        Me.miD3.LineColor = System.Drawing.Color.Empty
        Me.miD3.LineGradientColor = System.Drawing.Color.Empty
        Me.miD3.LinkHoverColor = System.Drawing.Color.Empty
        Me.miD3.Location = New System.Drawing.Point(60, 33)
        Me.miD3.Name = "miD3"
        Me.miD3.OutlineColor = System.Drawing.Color.Empty
        Me.miD3.ShadowColor = System.Drawing.Color.Empty
        Me.miD3.Size = New System.Drawing.Size(146, 29)
        Me.miD3.TabIndex = 2
        Me.miD3.Text = "Crispy chicken, buffalo sauce"
        Me.miD3.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.miD3.TextGradientColor = System.Drawing.Color.Empty
        Me.miD3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miD3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miD3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miD3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.miD3.WordWrap = True
        '
        'miP3
        '
        Me.miP3.AnimationColor = System.Drawing.Color.Empty
        Me.miP3.BackGradientColor = System.Drawing.Color.Empty
        Me.miP3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miP3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miP3.DisabledForeColor = System.Drawing.Color.Empty
        Me.miP3.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.miP3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.miP3.GlowColor = System.Drawing.Color.Empty
        Me.miP3.HighlightColor = System.Drawing.Color.Empty
        Me.miP3.LineColor = System.Drawing.Color.Empty
        Me.miP3.LineGradientColor = System.Drawing.Color.Empty
        Me.miP3.LinkHoverColor = System.Drawing.Color.Empty
        Me.miP3.Location = New System.Drawing.Point(12, 83)
        Me.miP3.Name = "miP3"
        Me.miP3.OutlineColor = System.Drawing.Color.Empty
        Me.miP3.ShadowColor = System.Drawing.Color.Empty
        Me.miP3.Size = New System.Drawing.Size(77, 26)
        Me.miP3.TabIndex = 3
        Me.miP3.Text = "$8.95"
        Me.miP3.TextGradientColor = System.Drawing.Color.Empty
        Me.miP3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miP3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miP3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miP3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miAdd3
        '
        Me.miAdd3.BackColor = System.Drawing.Color.Transparent
        Me.miAdd3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.miAdd3.BorderRadius = 10
        Me.miAdd3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miAdd3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miAdd3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.miAdd3.FillColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.miAdd3.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.miAdd3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.miAdd3.ForeColor = System.Drawing.Color.White
        Me.miAdd3.HoverColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.miAdd3.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.miAdd3.HoverTextColor = System.Drawing.Color.Empty
        Me.miAdd3.Location = New System.Drawing.Point(130, 85)
        Me.miAdd3.Name = "miAdd3"
        Me.miAdd3.PressedColor = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.miAdd3.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.miAdd3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAdd3.Size = New System.Drawing.Size(74, 28)
        Me.miAdd3.TabIndex = 4
        Me.miAdd3.Text = "+ Add"
        Me.miAdd3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miAdd3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miAdd3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miAdd3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'mi4
        '
        Me.mi4.BackColor = System.Drawing.Color.Transparent
        Me.mi4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.mi4.BorderGradientColor = System.Drawing.Color.Empty
        Me.mi4.BorderRadius = 16
        Me.mi4.Controls.Add(Me.miAv4)
        Me.mi4.Controls.Add(Me.miN4)
        Me.mi4.Controls.Add(Me.miD4)
        Me.mi4.Controls.Add(Me.miP4)
        Me.mi4.Controls.Add(Me.miAdd4)
        Me.mi4.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.mi4.FillGradientColor = System.Drawing.Color.Empty
        Me.mi4.HoverBorderColor = System.Drawing.Color.Empty
        Me.mi4.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.mi4.Location = New System.Drawing.Point(245, 194)
        Me.mi4.Name = "mi4"
        Me.mi4.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.mi4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.mi4.Size = New System.Drawing.Size(216, 120)
        Me.mi4.TabIndex = 7
        '
        'miAv4
        '
        Me.miAv4.BackColor = System.Drawing.Color.Transparent
        Me.miAv4.BadgeBorderColor = System.Drawing.Color.White
        Me.miAv4.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.miAv4.BadgeTextColor = System.Drawing.Color.White
        Me.miAv4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.miAv4.BorderRadius = 9999
        Me.miAv4.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.miAv4.CheckedRingColor = System.Drawing.Color.Empty
        Me.miAv4.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.miAv4.Circular = True
        Me.miAv4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miAv4.ClipImage = True
        Me.miAv4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.miAv4.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miAv4.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.miAv4.FillColor = System.Drawing.Color.Transparent
        Me.miAv4.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.miAv4.ForeColor = System.Drawing.Color.White
        Me.miAv4.HoverColor = System.Drawing.Color.Transparent
        Me.miAv4.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv4.HoverRingColor = System.Drawing.Color.Empty
        Me.miAv4.HoverRingColor2 = System.Drawing.Color.Empty
        Me.miAv4.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.miAv4.ImagePadding = 0
        Me.miAv4.Location = New System.Drawing.Point(12, 12)
        Me.miAv4.Name = "miAv4"
        Me.miAv4.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.miAv4.PressedColor = System.Drawing.Color.Transparent
        Me.miAv4.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv4.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.miAv4.RingColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(180, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.miAv4.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.miAv4.RingThickness = 2
        Me.miAv4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv4.Size = New System.Drawing.Size(40, 40)
        Me.miAv4.TabIndex = 0
        Me.miAv4.Text = "VD"
        Me.miAv4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miAv4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miAv4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miAv4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miN4
        '
        Me.miN4.AnimationColor = System.Drawing.Color.Empty
        Me.miN4.BackGradientColor = System.Drawing.Color.Empty
        Me.miN4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miN4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miN4.DisabledForeColor = System.Drawing.Color.Empty
        Me.miN4.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.miN4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.miN4.GlowColor = System.Drawing.Color.Empty
        Me.miN4.HighlightColor = System.Drawing.Color.Empty
        Me.miN4.LineColor = System.Drawing.Color.Empty
        Me.miN4.LineGradientColor = System.Drawing.Color.Empty
        Me.miN4.LinkHoverColor = System.Drawing.Color.Empty
        Me.miN4.Location = New System.Drawing.Point(60, 12)
        Me.miN4.Name = "miN4"
        Me.miN4.OutlineColor = System.Drawing.Color.Empty
        Me.miN4.ShadowColor = System.Drawing.Color.Empty
        Me.miN4.Size = New System.Drawing.Size(146, 19)
        Me.miN4.TabIndex = 1
        Me.miN4.Text = "Veggie Delight"
        Me.miN4.TextGradientColor = System.Drawing.Color.Empty
        Me.miN4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miN4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miN4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miN4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miD4
        '
        Me.miD4.AnimationColor = System.Drawing.Color.Empty
        Me.miD4.BackGradientColor = System.Drawing.Color.Empty
        Me.miD4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miD4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miD4.DisabledForeColor = System.Drawing.Color.Empty
        Me.miD4.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.miD4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.miD4.GlowColor = System.Drawing.Color.Empty
        Me.miD4.HighlightColor = System.Drawing.Color.Empty
        Me.miD4.LineColor = System.Drawing.Color.Empty
        Me.miD4.LineGradientColor = System.Drawing.Color.Empty
        Me.miD4.LinkHoverColor = System.Drawing.Color.Empty
        Me.miD4.Location = New System.Drawing.Point(60, 33)
        Me.miD4.Name = "miD4"
        Me.miD4.OutlineColor = System.Drawing.Color.Empty
        Me.miD4.ShadowColor = System.Drawing.Color.Empty
        Me.miD4.Size = New System.Drawing.Size(146, 29)
        Me.miD4.TabIndex = 2
        Me.miD4.Text = "Hummus, roasted veg"
        Me.miD4.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.miD4.TextGradientColor = System.Drawing.Color.Empty
        Me.miD4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miD4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miD4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miD4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.miD4.WordWrap = True
        '
        'miP4
        '
        Me.miP4.AnimationColor = System.Drawing.Color.Empty
        Me.miP4.BackGradientColor = System.Drawing.Color.Empty
        Me.miP4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miP4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miP4.DisabledForeColor = System.Drawing.Color.Empty
        Me.miP4.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.miP4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(180, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.miP4.GlowColor = System.Drawing.Color.Empty
        Me.miP4.HighlightColor = System.Drawing.Color.Empty
        Me.miP4.LineColor = System.Drawing.Color.Empty
        Me.miP4.LineGradientColor = System.Drawing.Color.Empty
        Me.miP4.LinkHoverColor = System.Drawing.Color.Empty
        Me.miP4.Location = New System.Drawing.Point(12, 83)
        Me.miP4.Name = "miP4"
        Me.miP4.OutlineColor = System.Drawing.Color.Empty
        Me.miP4.ShadowColor = System.Drawing.Color.Empty
        Me.miP4.Size = New System.Drawing.Size(77, 26)
        Me.miP4.TabIndex = 3
        Me.miP4.Text = "$7.25"
        Me.miP4.TextGradientColor = System.Drawing.Color.Empty
        Me.miP4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miP4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miP4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miP4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miAdd4
        '
        Me.miAdd4.BackColor = System.Drawing.Color.Transparent
        Me.miAdd4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.miAdd4.BorderRadius = 10
        Me.miAdd4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miAdd4.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miAdd4.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.miAdd4.FillColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.miAdd4.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.miAdd4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.miAdd4.ForeColor = System.Drawing.Color.White
        Me.miAdd4.HoverColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.miAdd4.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.miAdd4.HoverTextColor = System.Drawing.Color.Empty
        Me.miAdd4.Location = New System.Drawing.Point(130, 85)
        Me.miAdd4.Name = "miAdd4"
        Me.miAdd4.PressedColor = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.miAdd4.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.miAdd4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAdd4.Size = New System.Drawing.Size(74, 28)
        Me.miAdd4.TabIndex = 4
        Me.miAdd4.Text = "+ Add"
        Me.miAdd4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miAdd4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miAdd4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miAdd4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'mi5
        '
        Me.mi5.BackColor = System.Drawing.Color.Transparent
        Me.mi5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.mi5.BorderGradientColor = System.Drawing.Color.Empty
        Me.mi5.BorderRadius = 16
        Me.mi5.Controls.Add(Me.miAv5)
        Me.mi5.Controls.Add(Me.miN5)
        Me.mi5.Controls.Add(Me.miD5)
        Me.mi5.Controls.Add(Me.miP5)
        Me.mi5.Controls.Add(Me.miAdd5)
        Me.mi5.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.mi5.FillGradientColor = System.Drawing.Color.Empty
        Me.mi5.HoverBorderColor = System.Drawing.Color.Empty
        Me.mi5.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.mi5.Location = New System.Drawing.Point(473, 194)
        Me.mi5.Name = "mi5"
        Me.mi5.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.mi5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.mi5.Size = New System.Drawing.Size(216, 120)
        Me.mi5.TabIndex = 8
        '
        'miAv5
        '
        Me.miAv5.BackColor = System.Drawing.Color.Transparent
        Me.miAv5.BadgeBorderColor = System.Drawing.Color.White
        Me.miAv5.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.miAv5.BadgeTextColor = System.Drawing.Color.White
        Me.miAv5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.miAv5.BorderRadius = 9999
        Me.miAv5.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.miAv5.CheckedRingColor = System.Drawing.Color.Empty
        Me.miAv5.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.miAv5.Circular = True
        Me.miAv5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miAv5.ClipImage = True
        Me.miAv5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.miAv5.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miAv5.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.miAv5.FillColor = System.Drawing.Color.Transparent
        Me.miAv5.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.miAv5.ForeColor = System.Drawing.Color.White
        Me.miAv5.HoverColor = System.Drawing.Color.Transparent
        Me.miAv5.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv5.HoverRingColor = System.Drawing.Color.Empty
        Me.miAv5.HoverRingColor2 = System.Drawing.Color.Empty
        Me.miAv5.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.miAv5.ImagePadding = 0
        Me.miAv5.Location = New System.Drawing.Point(12, 12)
        Me.miAv5.Name = "miAv5"
        Me.miAv5.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.miAv5.PressedColor = System.Drawing.Color.Transparent
        Me.miAv5.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv5.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.miAv5.RingColor = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.miAv5.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.miAv5.RingThickness = 2
        Me.miAv5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv5.Size = New System.Drawing.Size(40, 40)
        Me.miAv5.TabIndex = 0
        Me.miAv5.Text = "PC"
        Me.miAv5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miAv5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miAv5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miAv5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miN5
        '
        Me.miN5.AnimationColor = System.Drawing.Color.Empty
        Me.miN5.BackGradientColor = System.Drawing.Color.Empty
        Me.miN5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miN5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miN5.DisabledForeColor = System.Drawing.Color.Empty
        Me.miN5.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.miN5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.miN5.GlowColor = System.Drawing.Color.Empty
        Me.miN5.HighlightColor = System.Drawing.Color.Empty
        Me.miN5.LineColor = System.Drawing.Color.Empty
        Me.miN5.LineGradientColor = System.Drawing.Color.Empty
        Me.miN5.LinkHoverColor = System.Drawing.Color.Empty
        Me.miN5.Location = New System.Drawing.Point(60, 12)
        Me.miN5.Name = "miN5"
        Me.miN5.OutlineColor = System.Drawing.Color.Empty
        Me.miN5.ShadowColor = System.Drawing.Color.Empty
        Me.miN5.Size = New System.Drawing.Size(146, 19)
        Me.miN5.TabIndex = 1
        Me.miN5.Text = "Philly Cheesesteak"
        Me.miN5.TextGradientColor = System.Drawing.Color.Empty
        Me.miN5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miN5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miN5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miN5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miD5
        '
        Me.miD5.AnimationColor = System.Drawing.Color.Empty
        Me.miD5.BackGradientColor = System.Drawing.Color.Empty
        Me.miD5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miD5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miD5.DisabledForeColor = System.Drawing.Color.Empty
        Me.miD5.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.miD5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.miD5.GlowColor = System.Drawing.Color.Empty
        Me.miD5.HighlightColor = System.Drawing.Color.Empty
        Me.miD5.LineColor = System.Drawing.Color.Empty
        Me.miD5.LineGradientColor = System.Drawing.Color.Empty
        Me.miD5.LinkHoverColor = System.Drawing.Color.Empty
        Me.miD5.Location = New System.Drawing.Point(60, 33)
        Me.miD5.Name = "miD5"
        Me.miD5.OutlineColor = System.Drawing.Color.Empty
        Me.miD5.ShadowColor = System.Drawing.Color.Empty
        Me.miD5.Size = New System.Drawing.Size(146, 29)
        Me.miD5.TabIndex = 2
        Me.miD5.Text = "Steak, peppers, provolone"
        Me.miD5.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.miD5.TextGradientColor = System.Drawing.Color.Empty
        Me.miD5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miD5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miD5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miD5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.miD5.WordWrap = True
        '
        'miP5
        '
        Me.miP5.AnimationColor = System.Drawing.Color.Empty
        Me.miP5.BackGradientColor = System.Drawing.Color.Empty
        Me.miP5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miP5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miP5.DisabledForeColor = System.Drawing.Color.Empty
        Me.miP5.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.miP5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.miP5.GlowColor = System.Drawing.Color.Empty
        Me.miP5.HighlightColor = System.Drawing.Color.Empty
        Me.miP5.LineColor = System.Drawing.Color.Empty
        Me.miP5.LineGradientColor = System.Drawing.Color.Empty
        Me.miP5.LinkHoverColor = System.Drawing.Color.Empty
        Me.miP5.Location = New System.Drawing.Point(12, 83)
        Me.miP5.Name = "miP5"
        Me.miP5.OutlineColor = System.Drawing.Color.Empty
        Me.miP5.ShadowColor = System.Drawing.Color.Empty
        Me.miP5.Size = New System.Drawing.Size(77, 26)
        Me.miP5.TabIndex = 3
        Me.miP5.Text = "$9.75"
        Me.miP5.TextGradientColor = System.Drawing.Color.Empty
        Me.miP5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miP5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miP5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miP5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miAdd5
        '
        Me.miAdd5.BackColor = System.Drawing.Color.Transparent
        Me.miAdd5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.miAdd5.BorderRadius = 10
        Me.miAdd5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miAdd5.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miAdd5.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.miAdd5.FillColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.miAdd5.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.miAdd5.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.miAdd5.ForeColor = System.Drawing.Color.White
        Me.miAdd5.HoverColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.miAdd5.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.miAdd5.HoverTextColor = System.Drawing.Color.Empty
        Me.miAdd5.Location = New System.Drawing.Point(130, 85)
        Me.miAdd5.Name = "miAdd5"
        Me.miAdd5.PressedColor = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.miAdd5.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.miAdd5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAdd5.Size = New System.Drawing.Size(74, 28)
        Me.miAdd5.TabIndex = 4
        Me.miAdd5.Text = "+ Add"
        Me.miAdd5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miAdd5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miAdd5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miAdd5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'mi6
        '
        Me.mi6.BackColor = System.Drawing.Color.Transparent
        Me.mi6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.mi6.BorderGradientColor = System.Drawing.Color.Empty
        Me.mi6.BorderRadius = 16
        Me.mi6.Controls.Add(Me.miAv6)
        Me.mi6.Controls.Add(Me.miN6)
        Me.mi6.Controls.Add(Me.miD6)
        Me.mi6.Controls.Add(Me.miP6)
        Me.mi6.Controls.Add(Me.miAdd6)
        Me.mi6.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.mi6.FillGradientColor = System.Drawing.Color.Empty
        Me.mi6.HoverBorderColor = System.Drawing.Color.Empty
        Me.mi6.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.mi6.Location = New System.Drawing.Point(17, 324)
        Me.mi6.Name = "mi6"
        Me.mi6.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.mi6.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.mi6.Size = New System.Drawing.Size(216, 120)
        Me.mi6.TabIndex = 9
        '
        'miAv6
        '
        Me.miAv6.BackColor = System.Drawing.Color.Transparent
        Me.miAv6.BadgeBorderColor = System.Drawing.Color.White
        Me.miAv6.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.miAv6.BadgeTextColor = System.Drawing.Color.White
        Me.miAv6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.miAv6.BorderRadius = 9999
        Me.miAv6.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.miAv6.CheckedRingColor = System.Drawing.Color.Empty
        Me.miAv6.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.miAv6.Circular = True
        Me.miAv6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miAv6.ClipImage = True
        Me.miAv6.Cursor = System.Windows.Forms.Cursors.Hand
        Me.miAv6.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miAv6.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.miAv6.FillColor = System.Drawing.Color.Transparent
        Me.miAv6.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.miAv6.ForeColor = System.Drawing.Color.White
        Me.miAv6.HoverColor = System.Drawing.Color.Transparent
        Me.miAv6.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv6.HoverRingColor = System.Drawing.Color.Empty
        Me.miAv6.HoverRingColor2 = System.Drawing.Color.Empty
        Me.miAv6.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.miAv6.ImagePadding = 0
        Me.miAv6.Location = New System.Drawing.Point(12, 12)
        Me.miAv6.Name = "miAv6"
        Me.miAv6.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.miAv6.PressedColor = System.Drawing.Color.Transparent
        Me.miAv6.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv6.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.miAv6.RingColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.miAv6.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.miAv6.RingThickness = 2
        Me.miAv6.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv6.Size = New System.Drawing.Size(40, 40)
        Me.miAv6.TabIndex = 0
        Me.miAv6.Text = "PR"
        Me.miAv6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miAv6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miAv6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miAv6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miN6
        '
        Me.miN6.AnimationColor = System.Drawing.Color.Empty
        Me.miN6.BackGradientColor = System.Drawing.Color.Empty
        Me.miN6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miN6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miN6.DisabledForeColor = System.Drawing.Color.Empty
        Me.miN6.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.miN6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.miN6.GlowColor = System.Drawing.Color.Empty
        Me.miN6.HighlightColor = System.Drawing.Color.Empty
        Me.miN6.LineColor = System.Drawing.Color.Empty
        Me.miN6.LineGradientColor = System.Drawing.Color.Empty
        Me.miN6.LinkHoverColor = System.Drawing.Color.Empty
        Me.miN6.Location = New System.Drawing.Point(60, 12)
        Me.miN6.Name = "miN6"
        Me.miN6.OutlineColor = System.Drawing.Color.Empty
        Me.miN6.ShadowColor = System.Drawing.Color.Empty
        Me.miN6.Size = New System.Drawing.Size(146, 19)
        Me.miN6.TabIndex = 1
        Me.miN6.Text = "Pastrami Rye"
        Me.miN6.TextGradientColor = System.Drawing.Color.Empty
        Me.miN6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miN6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miN6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miN6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miD6
        '
        Me.miD6.AnimationColor = System.Drawing.Color.Empty
        Me.miD6.BackGradientColor = System.Drawing.Color.Empty
        Me.miD6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miD6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miD6.DisabledForeColor = System.Drawing.Color.Empty
        Me.miD6.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.miD6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.miD6.GlowColor = System.Drawing.Color.Empty
        Me.miD6.HighlightColor = System.Drawing.Color.Empty
        Me.miD6.LineColor = System.Drawing.Color.Empty
        Me.miD6.LineGradientColor = System.Drawing.Color.Empty
        Me.miD6.LinkHoverColor = System.Drawing.Color.Empty
        Me.miD6.Location = New System.Drawing.Point(60, 33)
        Me.miD6.Name = "miD6"
        Me.miD6.OutlineColor = System.Drawing.Color.Empty
        Me.miD6.ShadowColor = System.Drawing.Color.Empty
        Me.miD6.Size = New System.Drawing.Size(146, 29)
        Me.miD6.TabIndex = 2
        Me.miD6.Text = "Pastrami, mustard, pickles"
        Me.miD6.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.miD6.TextGradientColor = System.Drawing.Color.Empty
        Me.miD6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miD6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miD6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miD6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.miD6.WordWrap = True
        '
        'miP6
        '
        Me.miP6.AnimationColor = System.Drawing.Color.Empty
        Me.miP6.BackGradientColor = System.Drawing.Color.Empty
        Me.miP6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miP6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miP6.DisabledForeColor = System.Drawing.Color.Empty
        Me.miP6.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.miP6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.miP6.GlowColor = System.Drawing.Color.Empty
        Me.miP6.HighlightColor = System.Drawing.Color.Empty
        Me.miP6.LineColor = System.Drawing.Color.Empty
        Me.miP6.LineGradientColor = System.Drawing.Color.Empty
        Me.miP6.LinkHoverColor = System.Drawing.Color.Empty
        Me.miP6.Location = New System.Drawing.Point(12, 83)
        Me.miP6.Name = "miP6"
        Me.miP6.OutlineColor = System.Drawing.Color.Empty
        Me.miP6.ShadowColor = System.Drawing.Color.Empty
        Me.miP6.Size = New System.Drawing.Size(77, 26)
        Me.miP6.TabIndex = 3
        Me.miP6.Text = "$8.75"
        Me.miP6.TextGradientColor = System.Drawing.Color.Empty
        Me.miP6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miP6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miP6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miP6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miAdd6
        '
        Me.miAdd6.BackColor = System.Drawing.Color.Transparent
        Me.miAdd6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.miAdd6.BorderRadius = 10
        Me.miAdd6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miAdd6.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miAdd6.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.miAdd6.FillColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.miAdd6.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.miAdd6.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.miAdd6.ForeColor = System.Drawing.Color.White
        Me.miAdd6.HoverColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.miAdd6.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.miAdd6.HoverTextColor = System.Drawing.Color.Empty
        Me.miAdd6.Location = New System.Drawing.Point(130, 85)
        Me.miAdd6.Name = "miAdd6"
        Me.miAdd6.PressedColor = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.miAdd6.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.miAdd6.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAdd6.Size = New System.Drawing.Size(74, 28)
        Me.miAdd6.TabIndex = 4
        Me.miAdd6.Text = "+ Add"
        Me.miAdd6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miAdd6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miAdd6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miAdd6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'mi7
        '
        Me.mi7.BackColor = System.Drawing.Color.Transparent
        Me.mi7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.mi7.BorderGradientColor = System.Drawing.Color.Empty
        Me.mi7.BorderRadius = 16
        Me.mi7.Controls.Add(Me.miAv7)
        Me.mi7.Controls.Add(Me.miN7)
        Me.mi7.Controls.Add(Me.miD7)
        Me.mi7.Controls.Add(Me.miP7)
        Me.mi7.Controls.Add(Me.miAdd7)
        Me.mi7.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.mi7.FillGradientColor = System.Drawing.Color.Empty
        Me.mi7.HoverBorderColor = System.Drawing.Color.Empty
        Me.mi7.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.mi7.Location = New System.Drawing.Point(245, 324)
        Me.mi7.Name = "mi7"
        Me.mi7.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.mi7.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.mi7.Size = New System.Drawing.Size(216, 120)
        Me.mi7.TabIndex = 10
        '
        'miAv7
        '
        Me.miAv7.BackColor = System.Drawing.Color.Transparent
        Me.miAv7.BadgeBorderColor = System.Drawing.Color.White
        Me.miAv7.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.miAv7.BadgeTextColor = System.Drawing.Color.White
        Me.miAv7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.miAv7.BorderRadius = 9999
        Me.miAv7.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.miAv7.CheckedRingColor = System.Drawing.Color.Empty
        Me.miAv7.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.miAv7.Circular = True
        Me.miAv7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miAv7.ClipImage = True
        Me.miAv7.Cursor = System.Windows.Forms.Cursors.Hand
        Me.miAv7.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miAv7.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.miAv7.FillColor = System.Drawing.Color.Transparent
        Me.miAv7.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.miAv7.ForeColor = System.Drawing.Color.White
        Me.miAv7.HoverColor = System.Drawing.Color.Transparent
        Me.miAv7.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv7.HoverRingColor = System.Drawing.Color.Empty
        Me.miAv7.HoverRingColor2 = System.Drawing.Color.Empty
        Me.miAv7.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.miAv7.ImagePadding = 0
        Me.miAv7.Location = New System.Drawing.Point(12, 12)
        Me.miAv7.Name = "miAv7"
        Me.miAv7.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.miAv7.PressedColor = System.Drawing.Color.Transparent
        Me.miAv7.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv7.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.miAv7.RingColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.miAv7.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.miAv7.RingThickness = 2
        Me.miAv7.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv7.Size = New System.Drawing.Size(40, 40)
        Me.miAv7.TabIndex = 0
        Me.miAv7.Text = "BD"
        Me.miAv7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miAv7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miAv7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miAv7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miN7
        '
        Me.miN7.AnimationColor = System.Drawing.Color.Empty
        Me.miN7.BackGradientColor = System.Drawing.Color.Empty
        Me.miN7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miN7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miN7.DisabledForeColor = System.Drawing.Color.Empty
        Me.miN7.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.miN7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.miN7.GlowColor = System.Drawing.Color.Empty
        Me.miN7.HighlightColor = System.Drawing.Color.Empty
        Me.miN7.LineColor = System.Drawing.Color.Empty
        Me.miN7.LineGradientColor = System.Drawing.Color.Empty
        Me.miN7.LinkHoverColor = System.Drawing.Color.Empty
        Me.miN7.Location = New System.Drawing.Point(60, 12)
        Me.miN7.Name = "miN7"
        Me.miN7.OutlineColor = System.Drawing.Color.Empty
        Me.miN7.ShadowColor = System.Drawing.Color.Empty
        Me.miN7.Size = New System.Drawing.Size(146, 19)
        Me.miN7.TabIndex = 1
        Me.miN7.Text = "BLT Deluxe"
        Me.miN7.TextGradientColor = System.Drawing.Color.Empty
        Me.miN7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miN7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miN7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miN7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miD7
        '
        Me.miD7.AnimationColor = System.Drawing.Color.Empty
        Me.miD7.BackGradientColor = System.Drawing.Color.Empty
        Me.miD7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miD7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miD7.DisabledForeColor = System.Drawing.Color.Empty
        Me.miD7.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.miD7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.miD7.GlowColor = System.Drawing.Color.Empty
        Me.miD7.HighlightColor = System.Drawing.Color.Empty
        Me.miD7.LineColor = System.Drawing.Color.Empty
        Me.miD7.LineGradientColor = System.Drawing.Color.Empty
        Me.miD7.LinkHoverColor = System.Drawing.Color.Empty
        Me.miD7.Location = New System.Drawing.Point(60, 33)
        Me.miD7.Name = "miD7"
        Me.miD7.OutlineColor = System.Drawing.Color.Empty
        Me.miD7.ShadowColor = System.Drawing.Color.Empty
        Me.miD7.Size = New System.Drawing.Size(146, 29)
        Me.miD7.TabIndex = 2
        Me.miD7.Text = "Bacon, lettuce, tomato"
        Me.miD7.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.miD7.TextGradientColor = System.Drawing.Color.Empty
        Me.miD7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miD7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miD7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miD7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.miD7.WordWrap = True
        '
        'miP7
        '
        Me.miP7.AnimationColor = System.Drawing.Color.Empty
        Me.miP7.BackGradientColor = System.Drawing.Color.Empty
        Me.miP7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miP7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miP7.DisabledForeColor = System.Drawing.Color.Empty
        Me.miP7.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.miP7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.miP7.GlowColor = System.Drawing.Color.Empty
        Me.miP7.HighlightColor = System.Drawing.Color.Empty
        Me.miP7.LineColor = System.Drawing.Color.Empty
        Me.miP7.LineGradientColor = System.Drawing.Color.Empty
        Me.miP7.LinkHoverColor = System.Drawing.Color.Empty
        Me.miP7.Location = New System.Drawing.Point(12, 83)
        Me.miP7.Name = "miP7"
        Me.miP7.OutlineColor = System.Drawing.Color.Empty
        Me.miP7.ShadowColor = System.Drawing.Color.Empty
        Me.miP7.Size = New System.Drawing.Size(77, 26)
        Me.miP7.TabIndex = 3
        Me.miP7.Text = "$6.95"
        Me.miP7.TextGradientColor = System.Drawing.Color.Empty
        Me.miP7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miP7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miP7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miP7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miAdd7
        '
        Me.miAdd7.BackColor = System.Drawing.Color.Transparent
        Me.miAdd7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.miAdd7.BorderRadius = 10
        Me.miAdd7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miAdd7.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miAdd7.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.miAdd7.FillColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.miAdd7.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.miAdd7.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.miAdd7.ForeColor = System.Drawing.Color.White
        Me.miAdd7.HoverColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.miAdd7.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.miAdd7.HoverTextColor = System.Drawing.Color.Empty
        Me.miAdd7.Location = New System.Drawing.Point(130, 85)
        Me.miAdd7.Name = "miAdd7"
        Me.miAdd7.PressedColor = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.miAdd7.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.miAdd7.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAdd7.Size = New System.Drawing.Size(74, 28)
        Me.miAdd7.TabIndex = 4
        Me.miAdd7.Text = "+ Add"
        Me.miAdd7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miAdd7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miAdd7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miAdd7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'mi8
        '
        Me.mi8.BackColor = System.Drawing.Color.Transparent
        Me.mi8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.mi8.BorderGradientColor = System.Drawing.Color.Empty
        Me.mi8.BorderRadius = 16
        Me.mi8.Controls.Add(Me.miAv8)
        Me.mi8.Controls.Add(Me.miN8)
        Me.mi8.Controls.Add(Me.miD8)
        Me.mi8.Controls.Add(Me.miP8)
        Me.mi8.Controls.Add(Me.miAdd8)
        Me.mi8.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.mi8.FillGradientColor = System.Drawing.Color.Empty
        Me.mi8.HoverBorderColor = System.Drawing.Color.Empty
        Me.mi8.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.mi8.Location = New System.Drawing.Point(473, 324)
        Me.mi8.Name = "mi8"
        Me.mi8.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.mi8.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.mi8.Size = New System.Drawing.Size(216, 120)
        Me.mi8.TabIndex = 11
        '
        'miAv8
        '
        Me.miAv8.BackColor = System.Drawing.Color.Transparent
        Me.miAv8.BadgeBorderColor = System.Drawing.Color.White
        Me.miAv8.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.miAv8.BadgeTextColor = System.Drawing.Color.White
        Me.miAv8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.miAv8.BorderRadius = 9999
        Me.miAv8.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.miAv8.CheckedRingColor = System.Drawing.Color.Empty
        Me.miAv8.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.miAv8.Circular = True
        Me.miAv8.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miAv8.ClipImage = True
        Me.miAv8.Cursor = System.Windows.Forms.Cursors.Hand
        Me.miAv8.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miAv8.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.miAv8.FillColor = System.Drawing.Color.Transparent
        Me.miAv8.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.miAv8.ForeColor = System.Drawing.Color.White
        Me.miAv8.HoverColor = System.Drawing.Color.Transparent
        Me.miAv8.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv8.HoverRingColor = System.Drawing.Color.Empty
        Me.miAv8.HoverRingColor2 = System.Drawing.Color.Empty
        Me.miAv8.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.miAv8.ImagePadding = 0
        Me.miAv8.Location = New System.Drawing.Point(12, 12)
        Me.miAv8.Name = "miAv8"
        Me.miAv8.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.miAv8.PressedColor = System.Drawing.Color.Transparent
        Me.miAv8.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv8.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.miAv8.RingColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.miAv8.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.miAv8.RingThickness = 2
        Me.miAv8.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAv8.Size = New System.Drawing.Size(40, 40)
        Me.miAv8.TabIndex = 0
        Me.miAv8.Text = "MM"
        Me.miAv8.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miAv8.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miAv8.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miAv8.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miN8
        '
        Me.miN8.AnimationColor = System.Drawing.Color.Empty
        Me.miN8.BackGradientColor = System.Drawing.Color.Empty
        Me.miN8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miN8.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miN8.DisabledForeColor = System.Drawing.Color.Empty
        Me.miN8.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.miN8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.miN8.GlowColor = System.Drawing.Color.Empty
        Me.miN8.HighlightColor = System.Drawing.Color.Empty
        Me.miN8.LineColor = System.Drawing.Color.Empty
        Me.miN8.LineGradientColor = System.Drawing.Color.Empty
        Me.miN8.LinkHoverColor = System.Drawing.Color.Empty
        Me.miN8.Location = New System.Drawing.Point(60, 12)
        Me.miN8.Name = "miN8"
        Me.miN8.OutlineColor = System.Drawing.Color.Empty
        Me.miN8.ShadowColor = System.Drawing.Color.Empty
        Me.miN8.Size = New System.Drawing.Size(146, 19)
        Me.miN8.TabIndex = 1
        Me.miN8.Text = "Meatball Marinara"
        Me.miN8.TextGradientColor = System.Drawing.Color.Empty
        Me.miN8.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miN8.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miN8.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miN8.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miD8
        '
        Me.miD8.AnimationColor = System.Drawing.Color.Empty
        Me.miD8.BackGradientColor = System.Drawing.Color.Empty
        Me.miD8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miD8.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miD8.DisabledForeColor = System.Drawing.Color.Empty
        Me.miD8.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.miD8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.miD8.GlowColor = System.Drawing.Color.Empty
        Me.miD8.HighlightColor = System.Drawing.Color.Empty
        Me.miD8.LineColor = System.Drawing.Color.Empty
        Me.miD8.LineGradientColor = System.Drawing.Color.Empty
        Me.miD8.LinkHoverColor = System.Drawing.Color.Empty
        Me.miD8.Location = New System.Drawing.Point(60, 33)
        Me.miD8.Name = "miD8"
        Me.miD8.OutlineColor = System.Drawing.Color.Empty
        Me.miD8.ShadowColor = System.Drawing.Color.Empty
        Me.miD8.Size = New System.Drawing.Size(146, 29)
        Me.miD8.TabIndex = 2
        Me.miD8.Text = "Meatballs, marinara, parmesan"
        Me.miD8.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.miD8.TextGradientColor = System.Drawing.Color.Empty
        Me.miD8.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miD8.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miD8.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miD8.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.miD8.WordWrap = True
        '
        'miP8
        '
        Me.miP8.AnimationColor = System.Drawing.Color.Empty
        Me.miP8.BackGradientColor = System.Drawing.Color.Empty
        Me.miP8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miP8.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miP8.DisabledForeColor = System.Drawing.Color.Empty
        Me.miP8.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.miP8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.miP8.GlowColor = System.Drawing.Color.Empty
        Me.miP8.HighlightColor = System.Drawing.Color.Empty
        Me.miP8.LineColor = System.Drawing.Color.Empty
        Me.miP8.LineGradientColor = System.Drawing.Color.Empty
        Me.miP8.LinkHoverColor = System.Drawing.Color.Empty
        Me.miP8.Location = New System.Drawing.Point(12, 83)
        Me.miP8.Name = "miP8"
        Me.miP8.OutlineColor = System.Drawing.Color.Empty
        Me.miP8.ShadowColor = System.Drawing.Color.Empty
        Me.miP8.Size = New System.Drawing.Size(77, 26)
        Me.miP8.TabIndex = 3
        Me.miP8.Text = "$8.25"
        Me.miP8.TextGradientColor = System.Drawing.Color.Empty
        Me.miP8.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miP8.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miP8.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miP8.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'miAdd8
        '
        Me.miAdd8.BackColor = System.Drawing.Color.Transparent
        Me.miAdd8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.miAdd8.BorderRadius = 10
        Me.miAdd8.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.miAdd8.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.miAdd8.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.miAdd8.FillColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.miAdd8.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.miAdd8.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.miAdd8.ForeColor = System.Drawing.Color.White
        Me.miAdd8.HoverColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.miAdd8.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.miAdd8.HoverTextColor = System.Drawing.Color.Empty
        Me.miAdd8.Location = New System.Drawing.Point(130, 85)
        Me.miAdd8.Name = "miAdd8"
        Me.miAdd8.PressedColor = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.miAdd8.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.miAdd8.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.miAdd8.Size = New System.Drawing.Size(74, 28)
        Me.miAdd8.TabIndex = 4
        Me.miAdd8.Text = "+ Add"
        Me.miAdd8.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.miAdd8.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.miAdd8.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.miAdd8.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardTicket
        '
        Me.cardTicket.BackColor = System.Drawing.Color.Transparent
        Me.cardTicket.BorderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.cardTicket.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardTicket.BorderRadius = 16
        Me.cardTicket.Controls.Add(Me.lblTickT)
        Me.cardTicket.Controls.Add(Me.pTickOpen)
        Me.cardTicket.Controls.Add(Me.sepTick)
        Me.cardTicket.Controls.Add(Me.ol0)
        Me.cardTicket.Controls.Add(Me.ol1)
        Me.cardTicket.Controls.Add(Me.ol2)
        Me.cardTicket.Controls.Add(Me.ol3)
        Me.cardTicket.Controls.Add(Me.ol4)
        Me.cardTicket.Controls.Add(Me.sepTick2)
        Me.cardTicket.Controls.Add(Me.sk0)
        Me.cardTicket.Controls.Add(Me.sv0)
        Me.cardTicket.Controls.Add(Me.sk1)
        Me.cardTicket.Controls.Add(Me.sv1)
        Me.cardTicket.Controls.Add(Me.sk2)
        Me.cardTicket.Controls.Add(Me.sv2)
        Me.cardTicket.Controls.Add(Me.lblTotalK)
        Me.cardTicket.Controls.Add(Me.lblTotalV)
        Me.cardTicket.Controls.Add(Me.pay0)
        Me.cardTicket.Controls.Add(Me.pay1)
        Me.cardTicket.Controls.Add(Me.pay2)
        Me.cardTicket.Controls.Add(Me.btnCharge)
        Me.cardTicket.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(23, Byte), Integer))
        Me.cardTicket.FillGradientColor = System.Drawing.Color.Empty
        Me.cardTicket.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardTicket.HoverFillColor = System.Drawing.Color.Empty
        Me.cardTicket.Location = New System.Drawing.Point(885, 14)
        Me.cardTicket.Name = "cardTicket"
        Me.cardTicket.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardTicket.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardTicket.Size = New System.Drawing.Size(387, 700)
        Me.cardTicket.TabIndex = 2
        '
        'lblTickT
        '
        Me.lblTickT.AnimationColor = System.Drawing.Color.Empty
        Me.lblTickT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTickT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTickT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTickT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTickT.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.lblTickT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.lblTickT.GlowColor = System.Drawing.Color.Empty
        Me.lblTickT.HighlightColor = System.Drawing.Color.Empty
        Me.lblTickT.LineColor = System.Drawing.Color.Empty
        Me.lblTickT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTickT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTickT.Location = New System.Drawing.Point(17, 12)
        Me.lblTickT.Name = "lblTickT"
        Me.lblTickT.OutlineColor = System.Drawing.Color.Empty
        Me.lblTickT.ShadowColor = System.Drawing.Color.Empty
        Me.lblTickT.Size = New System.Drawing.Size(154, 24)
        Me.lblTickT.TabIndex = 0
        Me.lblTickT.Text = "Order  #0241"
        Me.lblTickT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTickT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTickT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTickT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTickT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pTickOpen
        '
        Me.pTickOpen.AnimationColor = System.Drawing.Color.Empty
        Me.pTickOpen.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.pTickOpen.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pTickOpen.BorderRadius = 12
        Me.pTickOpen.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pTickOpen.DisabledForeColor = System.Drawing.Color.Empty
        Me.pTickOpen.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pTickOpen.ForeColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.pTickOpen.GlowColor = System.Drawing.Color.Empty
        Me.pTickOpen.HighlightColor = System.Drawing.Color.Empty
        Me.pTickOpen.LineColor = System.Drawing.Color.Empty
        Me.pTickOpen.LineGradientColor = System.Drawing.Color.Empty
        Me.pTickOpen.LinkHoverColor = System.Drawing.Color.Empty
        Me.pTickOpen.Location = New System.Drawing.Point(257, 14)
        Me.pTickOpen.Name = "pTickOpen"
        Me.pTickOpen.OutlineColor = System.Drawing.Color.Empty
        Me.pTickOpen.ShadowColor = System.Drawing.Color.Empty
        Me.pTickOpen.Size = New System.Drawing.Size(103, 21)
        Me.pTickOpen.TabIndex = 1
        Me.pTickOpen.Text = "Table 7  -  Open"
        Me.pTickOpen.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pTickOpen.TextGradientColor = System.Drawing.Color.Empty
        Me.pTickOpen.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pTickOpen.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pTickOpen.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pTickOpen.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepTick
        '
        Me.sepTick.BackColor = System.Drawing.Color.Transparent
        Me.sepTick.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepTick.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepTick.HoverColor = System.Drawing.Color.Empty
        Me.sepTick.LineColor = System.Drawing.Color.FromArgb(CType(CType(62, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepTick.Location = New System.Drawing.Point(15, 45)
        Me.sepTick.Name = "sepTick"
        Me.sepTick.OrnamentColor = System.Drawing.Color.Empty
        Me.sepTick.Size = New System.Drawing.Size(357, 9)
        Me.sepTick.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepTick.TabIndex = 2
        Me.sepTick.TabStop = False
        Me.sepTick.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepTick.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepTick.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepTick.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ol0
        '
        Me.ol0.BackColor = System.Drawing.Color.Transparent
        Me.ol0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.ol0.BorderGradientColor = System.Drawing.Color.Empty
        Me.ol0.BorderRadius = 12
        Me.ol0.BorderThickness = 0
        Me.ol0.Controls.Add(Me.olAv0)
        Me.ol0.Controls.Add(Me.olN0)
        Me.ol0.Controls.Add(Me.olP0)
        Me.ol0.Controls.Add(Me.olQ0)
        Me.ol0.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(23, Byte), Integer))
        Me.ol0.FillGradientColor = System.Drawing.Color.Empty
        Me.ol0.HoverBorderColor = System.Drawing.Color.Empty
        Me.ol0.HoverFillColor = System.Drawing.Color.Empty
        Me.ol0.Location = New System.Drawing.Point(12, 57)
        Me.ol0.Name = "ol0"
        Me.ol0.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.ol0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.ol0.Size = New System.Drawing.Size(363, 50)
        Me.ol0.TabIndex = 3
        '
        'olAv0
        '
        Me.olAv0.BackColor = System.Drawing.Color.Transparent
        Me.olAv0.BadgeBorderColor = System.Drawing.Color.White
        Me.olAv0.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.olAv0.BadgeTextColor = System.Drawing.Color.White
        Me.olAv0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.olAv0.BorderRadius = 9999
        Me.olAv0.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.olAv0.CheckedRingColor = System.Drawing.Color.Empty
        Me.olAv0.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.olAv0.Circular = True
        Me.olAv0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.olAv0.ClipImage = True
        Me.olAv0.Cursor = System.Windows.Forms.Cursors.Hand
        Me.olAv0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.olAv0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.olAv0.FillColor = System.Drawing.Color.Transparent
        Me.olAv0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.olAv0.ForeColor = System.Drawing.Color.White
        Me.olAv0.HoverColor = System.Drawing.Color.Transparent
        Me.olAv0.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.olAv0.HoverRingColor = System.Drawing.Color.Empty
        Me.olAv0.HoverRingColor2 = System.Drawing.Color.Empty
        Me.olAv0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.olAv0.ImagePadding = 0
        Me.olAv0.Location = New System.Drawing.Point(7, 7)
        Me.olAv0.Name = "olAv0"
        Me.olAv0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.olAv0.PressedColor = System.Drawing.Color.Transparent
        Me.olAv0.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.olAv0.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.olAv0.RingColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.olAv0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.olAv0.RingThickness = 2
        Me.olAv0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.olAv0.Size = New System.Drawing.Size(35, 35)
        Me.olAv0.TabIndex = 0
        Me.olAv0.Text = "S"
        Me.olAv0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.olAv0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.olAv0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.olAv0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'olN0
        '
        Me.olN0.AnimationColor = System.Drawing.Color.Empty
        Me.olN0.BackGradientColor = System.Drawing.Color.Empty
        Me.olN0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.olN0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.olN0.DisabledForeColor = System.Drawing.Color.Empty
        Me.olN0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.olN0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.olN0.GlowColor = System.Drawing.Color.Empty
        Me.olN0.HighlightColor = System.Drawing.Color.Empty
        Me.olN0.LineColor = System.Drawing.Color.Empty
        Me.olN0.LineGradientColor = System.Drawing.Color.Empty
        Me.olN0.LinkHoverColor = System.Drawing.Color.Empty
        Me.olN0.Location = New System.Drawing.Point(48, 5)
        Me.olN0.Name = "olN0"
        Me.olN0.OutlineColor = System.Drawing.Color.Empty
        Me.olN0.ShadowColor = System.Drawing.Color.Empty
        Me.olN0.Size = New System.Drawing.Size(189, 19)
        Me.olN0.TabIndex = 1
        Me.olN0.Text = "Smoked Turkey Club"
        Me.olN0.TextGradientColor = System.Drawing.Color.Empty
        Me.olN0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.olN0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.olN0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.olN0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'olP0
        '
        Me.olP0.AnimationColor = System.Drawing.Color.Empty
        Me.olP0.BackGradientColor = System.Drawing.Color.Empty
        Me.olP0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.olP0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.olP0.DisabledForeColor = System.Drawing.Color.Empty
        Me.olP0.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.olP0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.olP0.GlowColor = System.Drawing.Color.Empty
        Me.olP0.HighlightColor = System.Drawing.Color.Empty
        Me.olP0.LineColor = System.Drawing.Color.Empty
        Me.olP0.LineGradientColor = System.Drawing.Color.Empty
        Me.olP0.LinkHoverColor = System.Drawing.Color.Empty
        Me.olP0.Location = New System.Drawing.Point(48, 24)
        Me.olP0.Name = "olP0"
        Me.olP0.OutlineColor = System.Drawing.Color.Empty
        Me.olP0.ShadowColor = System.Drawing.Color.Empty
        Me.olP0.Size = New System.Drawing.Size(189, 17)
        Me.olP0.TabIndex = 2
        Me.olP0.Text = "$8.50 each"
        Me.olP0.TextGradientColor = System.Drawing.Color.Empty
        Me.olP0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.olP0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.olP0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.olP0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'olQ0
        '
        Me.olQ0.AccentColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.olQ0.AffixColor = System.Drawing.Color.Empty
        Me.olQ0.BackColor = System.Drawing.Color.Transparent
        Me.olQ0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.olQ0.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.olQ0.ButtonHoverColor = System.Drawing.Color.Empty
        Me.olQ0.ButtonIconColor = System.Drawing.Color.White
        Me.olQ0.ButtonLayout = monstermcGuiDll.MNumButtonLayout.Split
        Me.olQ0.ButtonPressedColor = System.Drawing.Color.Empty
        Me.olQ0.ButtonShape = monstermcGuiDll.MNumButtonShape.Rounded
        Me.olQ0.ButtonStyle = monstermcGuiDll.MNumButtonStyle.PlusMinus
        Me.olQ0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.olQ0.CornerRadius = 10
        Me.olQ0.DisabledForeColor = System.Drawing.Color.Empty
        Me.olQ0.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.olQ0.FocusBorderColor = System.Drawing.Color.Empty
        Me.olQ0.FocusFillColor = System.Drawing.Color.Empty
        Me.olQ0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.olQ0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.olQ0.HoverBorderColor = System.Drawing.Color.Empty
        Me.olQ0.HoverFillColor = System.Drawing.Color.Empty
        Me.olQ0.Location = New System.Drawing.Point(242, 10)
        Me.olQ0.Maximum = New Decimal(New Integer() {20, 0, 0, 0})
        Me.olQ0.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.olQ0.Name = "olQ0"
        Me.olQ0.ProgressColor = System.Drawing.Color.Empty
        Me.olQ0.Size = New System.Drawing.Size(82, 29)
        Me.olQ0.TabIndex = 3
        Me.olQ0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.olQ0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.olQ0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.olQ0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.olQ0.ValidationColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.olQ0.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'ol1
        '
        Me.ol1.BackColor = System.Drawing.Color.Transparent
        Me.ol1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.ol1.BorderGradientColor = System.Drawing.Color.Empty
        Me.ol1.BorderRadius = 12
        Me.ol1.BorderThickness = 0
        Me.ol1.Controls.Add(Me.olAv1)
        Me.ol1.Controls.Add(Me.olN1)
        Me.ol1.Controls.Add(Me.olP1)
        Me.ol1.Controls.Add(Me.olQ1)
        Me.ol1.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(23, Byte), Integer))
        Me.ol1.FillGradientColor = System.Drawing.Color.Empty
        Me.ol1.HoverBorderColor = System.Drawing.Color.Empty
        Me.ol1.HoverFillColor = System.Drawing.Color.Empty
        Me.ol1.Location = New System.Drawing.Point(12, 114)
        Me.ol1.Name = "ol1"
        Me.ol1.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.ol1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.ol1.Size = New System.Drawing.Size(363, 50)
        Me.ol1.TabIndex = 4
        '
        'olAv1
        '
        Me.olAv1.BackColor = System.Drawing.Color.Transparent
        Me.olAv1.BadgeBorderColor = System.Drawing.Color.White
        Me.olAv1.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.olAv1.BadgeTextColor = System.Drawing.Color.White
        Me.olAv1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.olAv1.BorderRadius = 9999
        Me.olAv1.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.olAv1.CheckedRingColor = System.Drawing.Color.Empty
        Me.olAv1.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.olAv1.Circular = True
        Me.olAv1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.olAv1.ClipImage = True
        Me.olAv1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.olAv1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.olAv1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.olAv1.FillColor = System.Drawing.Color.Transparent
        Me.olAv1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.olAv1.ForeColor = System.Drawing.Color.White
        Me.olAv1.HoverColor = System.Drawing.Color.Transparent
        Me.olAv1.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.olAv1.HoverRingColor = System.Drawing.Color.Empty
        Me.olAv1.HoverRingColor2 = System.Drawing.Color.Empty
        Me.olAv1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.olAv1.ImagePadding = 0
        Me.olAv1.Location = New System.Drawing.Point(7, 7)
        Me.olAv1.Name = "olAv1"
        Me.olAv1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.olAv1.PressedColor = System.Drawing.Color.Transparent
        Me.olAv1.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.olAv1.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.olAv1.RingColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.olAv1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.olAv1.RingThickness = 2
        Me.olAv1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.olAv1.Size = New System.Drawing.Size(35, 35)
        Me.olAv1.TabIndex = 0
        Me.olAv1.Text = "C"
        Me.olAv1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.olAv1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.olAv1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.olAv1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'olN1
        '
        Me.olN1.AnimationColor = System.Drawing.Color.Empty
        Me.olN1.BackGradientColor = System.Drawing.Color.Empty
        Me.olN1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.olN1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.olN1.DisabledForeColor = System.Drawing.Color.Empty
        Me.olN1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.olN1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.olN1.GlowColor = System.Drawing.Color.Empty
        Me.olN1.HighlightColor = System.Drawing.Color.Empty
        Me.olN1.LineColor = System.Drawing.Color.Empty
        Me.olN1.LineGradientColor = System.Drawing.Color.Empty
        Me.olN1.LinkHoverColor = System.Drawing.Color.Empty
        Me.olN1.Location = New System.Drawing.Point(48, 5)
        Me.olN1.Name = "olN1"
        Me.olN1.OutlineColor = System.Drawing.Color.Empty
        Me.olN1.ShadowColor = System.Drawing.Color.Empty
        Me.olN1.Size = New System.Drawing.Size(189, 19)
        Me.olN1.TabIndex = 1
        Me.olN1.Text = "Classic Reuben"
        Me.olN1.TextGradientColor = System.Drawing.Color.Empty
        Me.olN1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.olN1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.olN1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.olN1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'olP1
        '
        Me.olP1.AnimationColor = System.Drawing.Color.Empty
        Me.olP1.BackGradientColor = System.Drawing.Color.Empty
        Me.olP1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.olP1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.olP1.DisabledForeColor = System.Drawing.Color.Empty
        Me.olP1.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.olP1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.olP1.GlowColor = System.Drawing.Color.Empty
        Me.olP1.HighlightColor = System.Drawing.Color.Empty
        Me.olP1.LineColor = System.Drawing.Color.Empty
        Me.olP1.LineGradientColor = System.Drawing.Color.Empty
        Me.olP1.LinkHoverColor = System.Drawing.Color.Empty
        Me.olP1.Location = New System.Drawing.Point(48, 24)
        Me.olP1.Name = "olP1"
        Me.olP1.OutlineColor = System.Drawing.Color.Empty
        Me.olP1.ShadowColor = System.Drawing.Color.Empty
        Me.olP1.Size = New System.Drawing.Size(189, 17)
        Me.olP1.TabIndex = 2
        Me.olP1.Text = "$9.25 each"
        Me.olP1.TextGradientColor = System.Drawing.Color.Empty
        Me.olP1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.olP1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.olP1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.olP1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'olQ1
        '
        Me.olQ1.AccentColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.olQ1.AffixColor = System.Drawing.Color.Empty
        Me.olQ1.BackColor = System.Drawing.Color.Transparent
        Me.olQ1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.olQ1.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.olQ1.ButtonHoverColor = System.Drawing.Color.Empty
        Me.olQ1.ButtonIconColor = System.Drawing.Color.White
        Me.olQ1.ButtonLayout = monstermcGuiDll.MNumButtonLayout.Split
        Me.olQ1.ButtonPressedColor = System.Drawing.Color.Empty
        Me.olQ1.ButtonShape = monstermcGuiDll.MNumButtonShape.Rounded
        Me.olQ1.ButtonStyle = monstermcGuiDll.MNumButtonStyle.PlusMinus
        Me.olQ1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.olQ1.CornerRadius = 10
        Me.olQ1.DisabledForeColor = System.Drawing.Color.Empty
        Me.olQ1.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.olQ1.FocusBorderColor = System.Drawing.Color.Empty
        Me.olQ1.FocusFillColor = System.Drawing.Color.Empty
        Me.olQ1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.olQ1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.olQ1.HoverBorderColor = System.Drawing.Color.Empty
        Me.olQ1.HoverFillColor = System.Drawing.Color.Empty
        Me.olQ1.Location = New System.Drawing.Point(242, 10)
        Me.olQ1.Maximum = New Decimal(New Integer() {20, 0, 0, 0})
        Me.olQ1.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.olQ1.Name = "olQ1"
        Me.olQ1.ProgressColor = System.Drawing.Color.Empty
        Me.olQ1.Size = New System.Drawing.Size(82, 29)
        Me.olQ1.TabIndex = 3
        Me.olQ1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.olQ1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.olQ1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.olQ1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.olQ1.ValidationColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.olQ1.Value = New Decimal(New Integer() {2, 0, 0, 0})
        '
        'ol2
        '
        Me.ol2.BackColor = System.Drawing.Color.Transparent
        Me.ol2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.ol2.BorderGradientColor = System.Drawing.Color.Empty
        Me.ol2.BorderRadius = 12
        Me.ol2.BorderThickness = 0
        Me.ol2.Controls.Add(Me.olAv2)
        Me.ol2.Controls.Add(Me.olN2)
        Me.ol2.Controls.Add(Me.olP2)
        Me.ol2.Controls.Add(Me.olQ2)
        Me.ol2.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(23, Byte), Integer))
        Me.ol2.FillGradientColor = System.Drawing.Color.Empty
        Me.ol2.HoverBorderColor = System.Drawing.Color.Empty
        Me.ol2.HoverFillColor = System.Drawing.Color.Empty
        Me.ol2.Location = New System.Drawing.Point(12, 172)
        Me.ol2.Name = "ol2"
        Me.ol2.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.ol2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.ol2.Size = New System.Drawing.Size(363, 50)
        Me.ol2.TabIndex = 5
        '
        'olAv2
        '
        Me.olAv2.BackColor = System.Drawing.Color.Transparent
        Me.olAv2.BadgeBorderColor = System.Drawing.Color.White
        Me.olAv2.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.olAv2.BadgeTextColor = System.Drawing.Color.White
        Me.olAv2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.olAv2.BorderRadius = 9999
        Me.olAv2.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.olAv2.CheckedRingColor = System.Drawing.Color.Empty
        Me.olAv2.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.olAv2.Circular = True
        Me.olAv2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.olAv2.ClipImage = True
        Me.olAv2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.olAv2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.olAv2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.olAv2.FillColor = System.Drawing.Color.Transparent
        Me.olAv2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.olAv2.ForeColor = System.Drawing.Color.White
        Me.olAv2.HoverColor = System.Drawing.Color.Transparent
        Me.olAv2.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.olAv2.HoverRingColor = System.Drawing.Color.Empty
        Me.olAv2.HoverRingColor2 = System.Drawing.Color.Empty
        Me.olAv2.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.olAv2.ImagePadding = 0
        Me.olAv2.Location = New System.Drawing.Point(7, 7)
        Me.olAv2.Name = "olAv2"
        Me.olAv2.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.olAv2.PressedColor = System.Drawing.Color.Transparent
        Me.olAv2.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.olAv2.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.olAv2.RingColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.olAv2.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.olAv2.RingThickness = 2
        Me.olAv2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.olAv2.Size = New System.Drawing.Size(35, 35)
        Me.olAv2.TabIndex = 0
        Me.olAv2.Text = "C"
        Me.olAv2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.olAv2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.olAv2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.olAv2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'olN2
        '
        Me.olN2.AnimationColor = System.Drawing.Color.Empty
        Me.olN2.BackGradientColor = System.Drawing.Color.Empty
        Me.olN2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.olN2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.olN2.DisabledForeColor = System.Drawing.Color.Empty
        Me.olN2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.olN2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.olN2.GlowColor = System.Drawing.Color.Empty
        Me.olN2.HighlightColor = System.Drawing.Color.Empty
        Me.olN2.LineColor = System.Drawing.Color.Empty
        Me.olN2.LineGradientColor = System.Drawing.Color.Empty
        Me.olN2.LinkHoverColor = System.Drawing.Color.Empty
        Me.olN2.Location = New System.Drawing.Point(48, 5)
        Me.olN2.Name = "olN2"
        Me.olN2.OutlineColor = System.Drawing.Color.Empty
        Me.olN2.ShadowColor = System.Drawing.Color.Empty
        Me.olN2.Size = New System.Drawing.Size(189, 19)
        Me.olN2.TabIndex = 1
        Me.olN2.Text = "Caprese Panini"
        Me.olN2.TextGradientColor = System.Drawing.Color.Empty
        Me.olN2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.olN2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.olN2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.olN2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'olP2
        '
        Me.olP2.AnimationColor = System.Drawing.Color.Empty
        Me.olP2.BackGradientColor = System.Drawing.Color.Empty
        Me.olP2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.olP2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.olP2.DisabledForeColor = System.Drawing.Color.Empty
        Me.olP2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.olP2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.olP2.GlowColor = System.Drawing.Color.Empty
        Me.olP2.HighlightColor = System.Drawing.Color.Empty
        Me.olP2.LineColor = System.Drawing.Color.Empty
        Me.olP2.LineGradientColor = System.Drawing.Color.Empty
        Me.olP2.LinkHoverColor = System.Drawing.Color.Empty
        Me.olP2.Location = New System.Drawing.Point(48, 24)
        Me.olP2.Name = "olP2"
        Me.olP2.OutlineColor = System.Drawing.Color.Empty
        Me.olP2.ShadowColor = System.Drawing.Color.Empty
        Me.olP2.Size = New System.Drawing.Size(189, 17)
        Me.olP2.TabIndex = 2
        Me.olP2.Text = "$7.75 each"
        Me.olP2.TextGradientColor = System.Drawing.Color.Empty
        Me.olP2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.olP2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.olP2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.olP2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'olQ2
        '
        Me.olQ2.AccentColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.olQ2.AffixColor = System.Drawing.Color.Empty
        Me.olQ2.BackColor = System.Drawing.Color.Transparent
        Me.olQ2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.olQ2.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.olQ2.ButtonHoverColor = System.Drawing.Color.Empty
        Me.olQ2.ButtonIconColor = System.Drawing.Color.White
        Me.olQ2.ButtonLayout = monstermcGuiDll.MNumButtonLayout.Split
        Me.olQ2.ButtonPressedColor = System.Drawing.Color.Empty
        Me.olQ2.ButtonShape = monstermcGuiDll.MNumButtonShape.Rounded
        Me.olQ2.ButtonStyle = monstermcGuiDll.MNumButtonStyle.PlusMinus
        Me.olQ2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.olQ2.CornerRadius = 10
        Me.olQ2.DisabledForeColor = System.Drawing.Color.Empty
        Me.olQ2.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.olQ2.FocusBorderColor = System.Drawing.Color.Empty
        Me.olQ2.FocusFillColor = System.Drawing.Color.Empty
        Me.olQ2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.olQ2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.olQ2.HoverBorderColor = System.Drawing.Color.Empty
        Me.olQ2.HoverFillColor = System.Drawing.Color.Empty
        Me.olQ2.Location = New System.Drawing.Point(242, 10)
        Me.olQ2.Maximum = New Decimal(New Integer() {20, 0, 0, 0})
        Me.olQ2.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.olQ2.Name = "olQ2"
        Me.olQ2.ProgressColor = System.Drawing.Color.Empty
        Me.olQ2.Size = New System.Drawing.Size(82, 29)
        Me.olQ2.TabIndex = 3
        Me.olQ2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.olQ2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.olQ2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.olQ2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.olQ2.ValidationColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.olQ2.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'ol3
        '
        Me.ol3.BackColor = System.Drawing.Color.Transparent
        Me.ol3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.ol3.BorderGradientColor = System.Drawing.Color.Empty
        Me.ol3.BorderRadius = 12
        Me.ol3.BorderThickness = 0
        Me.ol3.Controls.Add(Me.olAv3)
        Me.ol3.Controls.Add(Me.olN3)
        Me.ol3.Controls.Add(Me.olP3)
        Me.ol3.Controls.Add(Me.olQ3)
        Me.ol3.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(23, Byte), Integer))
        Me.ol3.FillGradientColor = System.Drawing.Color.Empty
        Me.ol3.HoverBorderColor = System.Drawing.Color.Empty
        Me.ol3.HoverFillColor = System.Drawing.Color.Empty
        Me.ol3.Location = New System.Drawing.Point(12, 229)
        Me.ol3.Name = "ol3"
        Me.ol3.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.ol3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.ol3.Size = New System.Drawing.Size(363, 50)
        Me.ol3.TabIndex = 6
        '
        'olAv3
        '
        Me.olAv3.BackColor = System.Drawing.Color.Transparent
        Me.olAv3.BadgeBorderColor = System.Drawing.Color.White
        Me.olAv3.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.olAv3.BadgeTextColor = System.Drawing.Color.White
        Me.olAv3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.olAv3.BorderRadius = 9999
        Me.olAv3.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.olAv3.CheckedRingColor = System.Drawing.Color.Empty
        Me.olAv3.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.olAv3.Circular = True
        Me.olAv3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.olAv3.ClipImage = True
        Me.olAv3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.olAv3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.olAv3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.olAv3.FillColor = System.Drawing.Color.Transparent
        Me.olAv3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.olAv3.ForeColor = System.Drawing.Color.White
        Me.olAv3.HoverColor = System.Drawing.Color.Transparent
        Me.olAv3.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.olAv3.HoverRingColor = System.Drawing.Color.Empty
        Me.olAv3.HoverRingColor2 = System.Drawing.Color.Empty
        Me.olAv3.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.olAv3.ImagePadding = 0
        Me.olAv3.Location = New System.Drawing.Point(7, 7)
        Me.olAv3.Name = "olAv3"
        Me.olAv3.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.olAv3.PressedColor = System.Drawing.Color.Transparent
        Me.olAv3.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.olAv3.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.olAv3.RingColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.olAv3.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(85, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.olAv3.RingThickness = 2
        Me.olAv3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.olAv3.Size = New System.Drawing.Size(35, 35)
        Me.olAv3.TabIndex = 0
        Me.olAv3.Text = "I"
        Me.olAv3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.olAv3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.olAv3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.olAv3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'olN3
        '
        Me.olN3.AnimationColor = System.Drawing.Color.Empty
        Me.olN3.BackGradientColor = System.Drawing.Color.Empty
        Me.olN3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.olN3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.olN3.DisabledForeColor = System.Drawing.Color.Empty
        Me.olN3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.olN3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.olN3.GlowColor = System.Drawing.Color.Empty
        Me.olN3.HighlightColor = System.Drawing.Color.Empty
        Me.olN3.LineColor = System.Drawing.Color.Empty
        Me.olN3.LineGradientColor = System.Drawing.Color.Empty
        Me.olN3.LinkHoverColor = System.Drawing.Color.Empty
        Me.olN3.Location = New System.Drawing.Point(48, 5)
        Me.olN3.Name = "olN3"
        Me.olN3.OutlineColor = System.Drawing.Color.Empty
        Me.olN3.ShadowColor = System.Drawing.Color.Empty
        Me.olN3.Size = New System.Drawing.Size(189, 19)
        Me.olN3.TabIndex = 1
        Me.olN3.Text = "Iced Latte"
        Me.olN3.TextGradientColor = System.Drawing.Color.Empty
        Me.olN3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.olN3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.olN3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.olN3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'olP3
        '
        Me.olP3.AnimationColor = System.Drawing.Color.Empty
        Me.olP3.BackGradientColor = System.Drawing.Color.Empty
        Me.olP3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.olP3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.olP3.DisabledForeColor = System.Drawing.Color.Empty
        Me.olP3.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.olP3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.olP3.GlowColor = System.Drawing.Color.Empty
        Me.olP3.HighlightColor = System.Drawing.Color.Empty
        Me.olP3.LineColor = System.Drawing.Color.Empty
        Me.olP3.LineGradientColor = System.Drawing.Color.Empty
        Me.olP3.LinkHoverColor = System.Drawing.Color.Empty
        Me.olP3.Location = New System.Drawing.Point(48, 24)
        Me.olP3.Name = "olP3"
        Me.olP3.OutlineColor = System.Drawing.Color.Empty
        Me.olP3.ShadowColor = System.Drawing.Color.Empty
        Me.olP3.Size = New System.Drawing.Size(189, 17)
        Me.olP3.TabIndex = 2
        Me.olP3.Text = "$4.50 each"
        Me.olP3.TextGradientColor = System.Drawing.Color.Empty
        Me.olP3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.olP3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.olP3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.olP3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'olQ3
        '
        Me.olQ3.AccentColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.olQ3.AffixColor = System.Drawing.Color.Empty
        Me.olQ3.BackColor = System.Drawing.Color.Transparent
        Me.olQ3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.olQ3.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.olQ3.ButtonHoverColor = System.Drawing.Color.Empty
        Me.olQ3.ButtonIconColor = System.Drawing.Color.White
        Me.olQ3.ButtonLayout = monstermcGuiDll.MNumButtonLayout.Split
        Me.olQ3.ButtonPressedColor = System.Drawing.Color.Empty
        Me.olQ3.ButtonShape = monstermcGuiDll.MNumButtonShape.Rounded
        Me.olQ3.ButtonStyle = monstermcGuiDll.MNumButtonStyle.PlusMinus
        Me.olQ3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.olQ3.CornerRadius = 10
        Me.olQ3.DisabledForeColor = System.Drawing.Color.Empty
        Me.olQ3.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.olQ3.FocusBorderColor = System.Drawing.Color.Empty
        Me.olQ3.FocusFillColor = System.Drawing.Color.Empty
        Me.olQ3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.olQ3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.olQ3.HoverBorderColor = System.Drawing.Color.Empty
        Me.olQ3.HoverFillColor = System.Drawing.Color.Empty
        Me.olQ3.Location = New System.Drawing.Point(242, 10)
        Me.olQ3.Maximum = New Decimal(New Integer() {20, 0, 0, 0})
        Me.olQ3.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.olQ3.Name = "olQ3"
        Me.olQ3.ProgressColor = System.Drawing.Color.Empty
        Me.olQ3.Size = New System.Drawing.Size(82, 29)
        Me.olQ3.TabIndex = 3
        Me.olQ3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.olQ3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.olQ3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.olQ3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.olQ3.ValidationColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.olQ3.Value = New Decimal(New Integer() {2, 0, 0, 0})
        '
        'ol4
        '
        Me.ol4.BackColor = System.Drawing.Color.Transparent
        Me.ol4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.ol4.BorderGradientColor = System.Drawing.Color.Empty
        Me.ol4.BorderRadius = 12
        Me.ol4.BorderThickness = 0
        Me.ol4.Controls.Add(Me.olAv4)
        Me.ol4.Controls.Add(Me.olN4)
        Me.ol4.Controls.Add(Me.olP4)
        Me.ol4.Controls.Add(Me.olQ4)
        Me.ol4.FillColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(23, Byte), Integer))
        Me.ol4.FillGradientColor = System.Drawing.Color.Empty
        Me.ol4.HoverBorderColor = System.Drawing.Color.Empty
        Me.ol4.HoverFillColor = System.Drawing.Color.Empty
        Me.ol4.Location = New System.Drawing.Point(12, 286)
        Me.ol4.Name = "ol4"
        Me.ol4.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.ol4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.ol4.Size = New System.Drawing.Size(363, 50)
        Me.ol4.TabIndex = 7
        '
        'olAv4
        '
        Me.olAv4.BackColor = System.Drawing.Color.Transparent
        Me.olAv4.BadgeBorderColor = System.Drawing.Color.White
        Me.olAv4.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.olAv4.BadgeTextColor = System.Drawing.Color.White
        Me.olAv4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.olAv4.BorderRadius = 9999
        Me.olAv4.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.olAv4.CheckedRingColor = System.Drawing.Color.Empty
        Me.olAv4.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.olAv4.Circular = True
        Me.olAv4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.olAv4.ClipImage = True
        Me.olAv4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.olAv4.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.olAv4.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.olAv4.FillColor = System.Drawing.Color.Transparent
        Me.olAv4.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.olAv4.ForeColor = System.Drawing.Color.White
        Me.olAv4.HoverColor = System.Drawing.Color.Transparent
        Me.olAv4.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.olAv4.HoverRingColor = System.Drawing.Color.Empty
        Me.olAv4.HoverRingColor2 = System.Drawing.Color.Empty
        Me.olAv4.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.olAv4.ImagePadding = 0
        Me.olAv4.Location = New System.Drawing.Point(7, 7)
        Me.olAv4.Name = "olAv4"
        Me.olAv4.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.olAv4.PressedColor = System.Drawing.Color.Transparent
        Me.olAv4.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.olAv4.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.olAv4.RingColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(180, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.olAv4.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.olAv4.RingThickness = 2
        Me.olAv4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.olAv4.Size = New System.Drawing.Size(35, 35)
        Me.olAv4.TabIndex = 0
        Me.olAv4.Text = "S"
        Me.olAv4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.olAv4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.olAv4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.olAv4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'olN4
        '
        Me.olN4.AnimationColor = System.Drawing.Color.Empty
        Me.olN4.BackGradientColor = System.Drawing.Color.Empty
        Me.olN4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.olN4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.olN4.DisabledForeColor = System.Drawing.Color.Empty
        Me.olN4.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.olN4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.olN4.GlowColor = System.Drawing.Color.Empty
        Me.olN4.HighlightColor = System.Drawing.Color.Empty
        Me.olN4.LineColor = System.Drawing.Color.Empty
        Me.olN4.LineGradientColor = System.Drawing.Color.Empty
        Me.olN4.LinkHoverColor = System.Drawing.Color.Empty
        Me.olN4.Location = New System.Drawing.Point(48, 5)
        Me.olN4.Name = "olN4"
        Me.olN4.OutlineColor = System.Drawing.Color.Empty
        Me.olN4.ShadowColor = System.Drawing.Color.Empty
        Me.olN4.Size = New System.Drawing.Size(189, 19)
        Me.olN4.TabIndex = 1
        Me.olN4.Text = "Side Salad"
        Me.olN4.TextGradientColor = System.Drawing.Color.Empty
        Me.olN4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.olN4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.olN4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.olN4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'olP4
        '
        Me.olP4.AnimationColor = System.Drawing.Color.Empty
        Me.olP4.BackGradientColor = System.Drawing.Color.Empty
        Me.olP4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.olP4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.olP4.DisabledForeColor = System.Drawing.Color.Empty
        Me.olP4.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.olP4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.olP4.GlowColor = System.Drawing.Color.Empty
        Me.olP4.HighlightColor = System.Drawing.Color.Empty
        Me.olP4.LineColor = System.Drawing.Color.Empty
        Me.olP4.LineGradientColor = System.Drawing.Color.Empty
        Me.olP4.LinkHoverColor = System.Drawing.Color.Empty
        Me.olP4.Location = New System.Drawing.Point(48, 24)
        Me.olP4.Name = "olP4"
        Me.olP4.OutlineColor = System.Drawing.Color.Empty
        Me.olP4.ShadowColor = System.Drawing.Color.Empty
        Me.olP4.Size = New System.Drawing.Size(189, 17)
        Me.olP4.TabIndex = 2
        Me.olP4.Text = "$3.75 each"
        Me.olP4.TextGradientColor = System.Drawing.Color.Empty
        Me.olP4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.olP4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.olP4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.olP4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'olQ4
        '
        Me.olQ4.AccentColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.olQ4.AffixColor = System.Drawing.Color.Empty
        Me.olQ4.BackColor = System.Drawing.Color.Transparent
        Me.olQ4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.olQ4.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.olQ4.ButtonHoverColor = System.Drawing.Color.Empty
        Me.olQ4.ButtonIconColor = System.Drawing.Color.White
        Me.olQ4.ButtonLayout = monstermcGuiDll.MNumButtonLayout.Split
        Me.olQ4.ButtonPressedColor = System.Drawing.Color.Empty
        Me.olQ4.ButtonShape = monstermcGuiDll.MNumButtonShape.Rounded
        Me.olQ4.ButtonStyle = monstermcGuiDll.MNumButtonStyle.PlusMinus
        Me.olQ4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.olQ4.CornerRadius = 10
        Me.olQ4.DisabledForeColor = System.Drawing.Color.Empty
        Me.olQ4.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.olQ4.FocusBorderColor = System.Drawing.Color.Empty
        Me.olQ4.FocusFillColor = System.Drawing.Color.Empty
        Me.olQ4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.olQ4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.olQ4.HoverBorderColor = System.Drawing.Color.Empty
        Me.olQ4.HoverFillColor = System.Drawing.Color.Empty
        Me.olQ4.Location = New System.Drawing.Point(242, 10)
        Me.olQ4.Maximum = New Decimal(New Integer() {20, 0, 0, 0})
        Me.olQ4.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.olQ4.Name = "olQ4"
        Me.olQ4.ProgressColor = System.Drawing.Color.Empty
        Me.olQ4.Size = New System.Drawing.Size(82, 29)
        Me.olQ4.TabIndex = 3
        Me.olQ4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.olQ4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.olQ4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.olQ4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.olQ4.ValidationColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.olQ4.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'sepTick2
        '
        Me.sepTick2.BackColor = System.Drawing.Color.Transparent
        Me.sepTick2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepTick2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepTick2.HoverColor = System.Drawing.Color.Empty
        Me.sepTick2.LineColor = System.Drawing.Color.FromArgb(CType(CType(62, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepTick2.Location = New System.Drawing.Point(12, 347)
        Me.sepTick2.Name = "sepTick2"
        Me.sepTick2.OrnamentColor = System.Drawing.Color.Empty
        Me.sepTick2.Size = New System.Drawing.Size(363, 9)
        Me.sepTick2.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepTick2.TabIndex = 8
        Me.sepTick2.TabStop = False
        Me.sepTick2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepTick2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepTick2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepTick2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sk0
        '
        Me.sk0.AnimationColor = System.Drawing.Color.Empty
        Me.sk0.BackGradientColor = System.Drawing.Color.Empty
        Me.sk0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sk0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sk0.DisabledForeColor = System.Drawing.Color.Empty
        Me.sk0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.sk0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.sk0.GlowColor = System.Drawing.Color.Empty
        Me.sk0.HighlightColor = System.Drawing.Color.Empty
        Me.sk0.LineColor = System.Drawing.Color.Empty
        Me.sk0.LineGradientColor = System.Drawing.Color.Empty
        Me.sk0.LinkHoverColor = System.Drawing.Color.Empty
        Me.sk0.Location = New System.Drawing.Point(14, 359)
        Me.sk0.Name = "sk0"
        Me.sk0.OutlineColor = System.Drawing.Color.Empty
        Me.sk0.ShadowColor = System.Drawing.Color.Empty
        Me.sk0.Size = New System.Drawing.Size(137, 19)
        Me.sk0.TabIndex = 9
        Me.sk0.Text = "Subtotal"
        Me.sk0.TextGradientColor = System.Drawing.Color.Empty
        Me.sk0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sk0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sk0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sk0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sv0
        '
        Me.sv0.AnimationColor = System.Drawing.Color.Empty
        Me.sv0.BackGradientColor = System.Drawing.Color.Empty
        Me.sv0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sv0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sv0.DisabledForeColor = System.Drawing.Color.Empty
        Me.sv0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sv0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.sv0.GlowColor = System.Drawing.Color.Empty
        Me.sv0.HighlightColor = System.Drawing.Color.Empty
        Me.sv0.LineColor = System.Drawing.Color.Empty
        Me.sv0.LineGradientColor = System.Drawing.Color.Empty
        Me.sv0.LinkHoverColor = System.Drawing.Color.Empty
        Me.sv0.Location = New System.Drawing.Point(223, 359)
        Me.sv0.Name = "sv0"
        Me.sv0.OutlineColor = System.Drawing.Color.Empty
        Me.sv0.ShadowColor = System.Drawing.Color.Empty
        Me.sv0.Size = New System.Drawing.Size(153, 19)
        Me.sv0.TabIndex = 10
        Me.sv0.Text = "$34.25"
        Me.sv0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.sv0.TextGradientColor = System.Drawing.Color.Empty
        Me.sv0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sv0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sv0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sv0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sk1
        '
        Me.sk1.AnimationColor = System.Drawing.Color.Empty
        Me.sk1.BackGradientColor = System.Drawing.Color.Empty
        Me.sk1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sk1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sk1.DisabledForeColor = System.Drawing.Color.Empty
        Me.sk1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.sk1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.sk1.GlowColor = System.Drawing.Color.Empty
        Me.sk1.HighlightColor = System.Drawing.Color.Empty
        Me.sk1.LineColor = System.Drawing.Color.Empty
        Me.sk1.LineGradientColor = System.Drawing.Color.Empty
        Me.sk1.LinkHoverColor = System.Drawing.Color.Empty
        Me.sk1.Location = New System.Drawing.Point(14, 381)
        Me.sk1.Name = "sk1"
        Me.sk1.OutlineColor = System.Drawing.Color.Empty
        Me.sk1.ShadowColor = System.Drawing.Color.Empty
        Me.sk1.Size = New System.Drawing.Size(137, 19)
        Me.sk1.TabIndex = 11
        Me.sk1.Text = "Tax (8%)"
        Me.sk1.TextGradientColor = System.Drawing.Color.Empty
        Me.sk1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sk1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sk1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sk1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sv1
        '
        Me.sv1.AnimationColor = System.Drawing.Color.Empty
        Me.sv1.BackGradientColor = System.Drawing.Color.Empty
        Me.sv1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sv1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sv1.DisabledForeColor = System.Drawing.Color.Empty
        Me.sv1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sv1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.sv1.GlowColor = System.Drawing.Color.Empty
        Me.sv1.HighlightColor = System.Drawing.Color.Empty
        Me.sv1.LineColor = System.Drawing.Color.Empty
        Me.sv1.LineGradientColor = System.Drawing.Color.Empty
        Me.sv1.LinkHoverColor = System.Drawing.Color.Empty
        Me.sv1.Location = New System.Drawing.Point(223, 381)
        Me.sv1.Name = "sv1"
        Me.sv1.OutlineColor = System.Drawing.Color.Empty
        Me.sv1.ShadowColor = System.Drawing.Color.Empty
        Me.sv1.Size = New System.Drawing.Size(153, 19)
        Me.sv1.TabIndex = 12
        Me.sv1.Text = "$2.74"
        Me.sv1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.sv1.TextGradientColor = System.Drawing.Color.Empty
        Me.sv1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sv1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sv1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sv1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sk2
        '
        Me.sk2.AnimationColor = System.Drawing.Color.Empty
        Me.sk2.BackGradientColor = System.Drawing.Color.Empty
        Me.sk2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sk2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sk2.DisabledForeColor = System.Drawing.Color.Empty
        Me.sk2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.sk2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.sk2.GlowColor = System.Drawing.Color.Empty
        Me.sk2.HighlightColor = System.Drawing.Color.Empty
        Me.sk2.LineColor = System.Drawing.Color.Empty
        Me.sk2.LineGradientColor = System.Drawing.Color.Empty
        Me.sk2.LinkHoverColor = System.Drawing.Color.Empty
        Me.sk2.Location = New System.Drawing.Point(14, 404)
        Me.sk2.Name = "sk2"
        Me.sk2.OutlineColor = System.Drawing.Color.Empty
        Me.sk2.ShadowColor = System.Drawing.Color.Empty
        Me.sk2.Size = New System.Drawing.Size(137, 19)
        Me.sk2.TabIndex = 13
        Me.sk2.Text = "Discount"
        Me.sk2.TextGradientColor = System.Drawing.Color.Empty
        Me.sk2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sk2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sk2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sk2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sv2
        '
        Me.sv2.AnimationColor = System.Drawing.Color.Empty
        Me.sv2.BackGradientColor = System.Drawing.Color.Empty
        Me.sv2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sv2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sv2.DisabledForeColor = System.Drawing.Color.Empty
        Me.sv2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sv2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.sv2.GlowColor = System.Drawing.Color.Empty
        Me.sv2.HighlightColor = System.Drawing.Color.Empty
        Me.sv2.LineColor = System.Drawing.Color.Empty
        Me.sv2.LineGradientColor = System.Drawing.Color.Empty
        Me.sv2.LinkHoverColor = System.Drawing.Color.Empty
        Me.sv2.Location = New System.Drawing.Point(223, 404)
        Me.sv2.Name = "sv2"
        Me.sv2.OutlineColor = System.Drawing.Color.Empty
        Me.sv2.ShadowColor = System.Drawing.Color.Empty
        Me.sv2.Size = New System.Drawing.Size(153, 19)
        Me.sv2.TabIndex = 14
        Me.sv2.Text = "- $2.00"
        Me.sv2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.sv2.TextGradientColor = System.Drawing.Color.Empty
        Me.sv2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sv2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sv2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sv2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTotalK
        '
        Me.lblTotalK.AnimationColor = System.Drawing.Color.Empty
        Me.lblTotalK.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTotalK.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTotalK.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTotalK.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTotalK.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalK.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.lblTotalK.GlowColor = System.Drawing.Color.Empty
        Me.lblTotalK.HighlightColor = System.Drawing.Color.Empty
        Me.lblTotalK.LineColor = System.Drawing.Color.Empty
        Me.lblTotalK.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTotalK.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTotalK.Location = New System.Drawing.Point(14, 437)
        Me.lblTotalK.Name = "lblTotalK"
        Me.lblTotalK.OutlineColor = System.Drawing.Color.Empty
        Me.lblTotalK.ShadowColor = System.Drawing.Color.Empty
        Me.lblTotalK.Size = New System.Drawing.Size(137, 29)
        Me.lblTotalK.TabIndex = 15
        Me.lblTotalK.Text = "Total"
        Me.lblTotalK.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTotalK.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTotalK.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTotalK.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTotalK.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTotalV
        '
        Me.lblTotalV.AnimationColor = System.Drawing.Color.Empty
        Me.lblTotalV.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTotalV.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTotalV.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTotalV.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTotalV.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalV.ForeColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.lblTotalV.GlowColor = System.Drawing.Color.Empty
        Me.lblTotalV.HighlightColor = System.Drawing.Color.Empty
        Me.lblTotalV.LineColor = System.Drawing.Color.Empty
        Me.lblTotalV.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTotalV.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTotalV.Location = New System.Drawing.Point(189, 437)
        Me.lblTotalV.Name = "lblTotalV"
        Me.lblTotalV.OutlineColor = System.Drawing.Color.Empty
        Me.lblTotalV.ShadowColor = System.Drawing.Color.Empty
        Me.lblTotalV.Size = New System.Drawing.Size(187, 29)
        Me.lblTotalV.TabIndex = 16
        Me.lblTotalV.Text = "$34.99"
        Me.lblTotalV.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTotalV.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTotalV.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTotalV.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTotalV.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTotalV.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pay0
        '
        Me.pay0.BackColor = System.Drawing.Color.Transparent
        Me.pay0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.pay0.BorderRadius = 18
        Me.pay0.Checkable = True
        Me.pay0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pay0.CloseColor = System.Drawing.Color.Empty
        Me.pay0.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pay0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pay0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.pay0.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.pay0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.pay0.ForeColor = System.Drawing.Color.White
        Me.pay0.HoverColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pay0.ImageSize = 18
        Me.pay0.ImageSpacing = 6
        Me.pay0.Location = New System.Drawing.Point(14, 480)
        Me.pay0.Name = "pay0"
        Me.pay0.PressedColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.pay0.Selected = True
        Me.pay0.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.pay0.SelectedTextColor = System.Drawing.Color.White
        Me.pay0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pay0.Size = New System.Drawing.Size(111, 31)
        Me.pay0.TabIndex = 17
        Me.pay0.Text = "Cash"
        Me.pay0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pay0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pay0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pay0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pay1
        '
        Me.pay1.BackColor = System.Drawing.Color.Transparent
        Me.pay1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.pay1.BorderRadius = 18
        Me.pay1.Checkable = True
        Me.pay1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pay1.CloseColor = System.Drawing.Color.Empty
        Me.pay1.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pay1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pay1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.pay1.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.pay1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.pay1.ForeColor = System.Drawing.Color.White
        Me.pay1.HoverColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pay1.ImageSize = 18
        Me.pay1.ImageSpacing = 6
        Me.pay1.Location = New System.Drawing.Point(135, 480)
        Me.pay1.Name = "pay1"
        Me.pay1.PressedColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.pay1.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.pay1.SelectedTextColor = System.Drawing.Color.White
        Me.pay1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pay1.Size = New System.Drawing.Size(111, 31)
        Me.pay1.TabIndex = 18
        Me.pay1.Text = "Card"
        Me.pay1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pay1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pay1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pay1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pay2
        '
        Me.pay2.BackColor = System.Drawing.Color.Transparent
        Me.pay2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.pay2.BorderRadius = 18
        Me.pay2.Checkable = True
        Me.pay2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pay2.CloseColor = System.Drawing.Color.Empty
        Me.pay2.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pay2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pay2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.pay2.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.pay2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.pay2.ForeColor = System.Drawing.Color.White
        Me.pay2.HoverColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pay2.ImageSize = 18
        Me.pay2.ImageSpacing = 6
        Me.pay2.Location = New System.Drawing.Point(257, 480)
        Me.pay2.Name = "pay2"
        Me.pay2.PressedColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.pay2.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.pay2.SelectedTextColor = System.Drawing.Color.White
        Me.pay2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pay2.Size = New System.Drawing.Size(111, 31)
        Me.pay2.TabIndex = 19
        Me.pay2.Text = "Wallet"
        Me.pay2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pay2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pay2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pay2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnCharge
        '
        Me.btnCharge.BackColor = System.Drawing.Color.Transparent
        Me.btnCharge.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnCharge.BorderRadius = 16
        Me.btnCharge.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnCharge.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnCharge.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnCharge.FillColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.btnCharge.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.btnCharge.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.btnCharge.ForeColor = System.Drawing.Color.White
        Me.btnCharge.HoverColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnCharge.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.btnCharge.HoverTextColor = System.Drawing.Color.Empty
        Me.btnCharge.Location = New System.Drawing.Point(14, 523)
        Me.btnCharge.Name = "btnCharge"
        Me.btnCharge.PressedColor = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnCharge.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.btnCharge.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnCharge.Size = New System.Drawing.Size(360, 49)
        Me.btnCharge.TabIndex = 20
        Me.btnCharge.Text = "Charge  -  $34.99"
        Me.btnCharge.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnCharge.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnCharge.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnCharge.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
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
        'FormSandwichPOS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(19, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(14, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1286, 780)
        Me.Controls.Add(Me.bg)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormSandwichPOS"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sandwich POS"
        Me.bg.ResumeLayout(False)
        Me.header.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.rail.ResumeLayout(False)
        Me.cat0.ResumeLayout(False)
        Me.cat1.ResumeLayout(False)
        Me.cat2.ResumeLayout(False)
        Me.cat3.ResumeLayout(False)
        Me.cat4.ResumeLayout(False)
        Me.cat5.ResumeLayout(False)
        Me.cat6.ResumeLayout(False)
        Me.cardMenu.ResumeLayout(False)
        Me.mi0.ResumeLayout(False)
        Me.mi1.ResumeLayout(False)
        Me.mi2.ResumeLayout(False)
        Me.mi3.ResumeLayout(False)
        Me.mi4.ResumeLayout(False)
        Me.mi5.ResumeLayout(False)
        Me.mi6.ResumeLayout(False)
        Me.mi7.ResumeLayout(False)
        Me.mi8.ResumeLayout(False)
        Me.cardTicket.ResumeLayout(False)
        Me.ol0.ResumeLayout(False)
        Me.ol1.ResumeLayout(False)
        Me.ol2.ResumeLayout(False)
        Me.ol3.ResumeLayout(False)
        Me.ol4.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents bg As monstermcGuiDll.MGradientPanel
    Friend WithEvents header As monstermcGuiDll.MPanel
    Friend WithEvents avBrand As monstermcGuiDll.MCircleButton
    Friend WithEvents lblBrand As monstermcGuiDll.MLabel
    Friend WithEvents lblBrandSub As monstermcGuiDll.MLabel
    Friend WithEvents txtSearch As monstermcGuiDll.MTextBox
    Friend WithEvents ordType0 As monstermcGuiDll.MChip
    Friend WithEvents ordType1 As monstermcGuiDll.MChip
    Friend WithEvents ordType2 As monstermcGuiDll.MChip
    Friend WithEvents avStaff As monstermcGuiDll.MCircleButton
    Friend WithEvents ctlBox As monstermcGuiDll.MControlBox
    Friend WithEvents pnlRoot As monstermcGuiDll.MContainer
    Friend WithEvents rail As monstermcGuiDll.MPanel
    Friend WithEvents cat0 As monstermcGuiDll.MPanel
    Friend WithEvents catAv0 As monstermcGuiDll.MCircleButton
    Friend WithEvents catL0 As monstermcGuiDll.MLabel
    Friend WithEvents cat1 As monstermcGuiDll.MPanel
    Friend WithEvents catAv1 As monstermcGuiDll.MCircleButton
    Friend WithEvents catL1 As monstermcGuiDll.MLabel
    Friend WithEvents cat2 As monstermcGuiDll.MPanel
    Friend WithEvents catAv2 As monstermcGuiDll.MCircleButton
    Friend WithEvents catL2 As monstermcGuiDll.MLabel
    Friend WithEvents cat3 As monstermcGuiDll.MPanel
    Friend WithEvents catAv3 As monstermcGuiDll.MCircleButton
    Friend WithEvents catL3 As monstermcGuiDll.MLabel
    Friend WithEvents cat4 As monstermcGuiDll.MPanel
    Friend WithEvents catAv4 As monstermcGuiDll.MCircleButton
    Friend WithEvents catL4 As monstermcGuiDll.MLabel
    Friend WithEvents cat5 As monstermcGuiDll.MPanel
    Friend WithEvents catAv5 As monstermcGuiDll.MCircleButton
    Friend WithEvents catL5 As monstermcGuiDll.MLabel
    Friend WithEvents cat6 As monstermcGuiDll.MPanel
    Friend WithEvents catAv6 As monstermcGuiDll.MCircleButton
    Friend WithEvents catL6 As monstermcGuiDll.MLabel
    Friend WithEvents cardMenu As monstermcGuiDll.MPanel
    Friend WithEvents lblMenuT As monstermcGuiDll.MLabel
    Friend WithEvents pMenuN As monstermcGuiDll.MLabel
    Friend WithEvents sepMenu As monstermcGuiDll.MHSeparator
    Friend WithEvents mi0 As monstermcGuiDll.MPanel
    Friend WithEvents miAv0 As monstermcGuiDll.MCircleButton
    Friend WithEvents miN0 As monstermcGuiDll.MLabel
    Friend WithEvents miD0 As monstermcGuiDll.MLabel
    Friend WithEvents miP0 As monstermcGuiDll.MLabel
    Friend WithEvents miAdd0 As monstermcGuiDll.MGradientButton
    Friend WithEvents mi1 As monstermcGuiDll.MPanel
    Friend WithEvents miAv1 As monstermcGuiDll.MCircleButton
    Friend WithEvents miN1 As monstermcGuiDll.MLabel
    Friend WithEvents miD1 As monstermcGuiDll.MLabel
    Friend WithEvents miP1 As monstermcGuiDll.MLabel
    Friend WithEvents miAdd1 As monstermcGuiDll.MGradientButton
    Friend WithEvents mi2 As monstermcGuiDll.MPanel
    Friend WithEvents miAv2 As monstermcGuiDll.MCircleButton
    Friend WithEvents miN2 As monstermcGuiDll.MLabel
    Friend WithEvents miD2 As monstermcGuiDll.MLabel
    Friend WithEvents miP2 As monstermcGuiDll.MLabel
    Friend WithEvents miAdd2 As monstermcGuiDll.MGradientButton
    Friend WithEvents mi3 As monstermcGuiDll.MPanel
    Friend WithEvents miAv3 As monstermcGuiDll.MCircleButton
    Friend WithEvents miN3 As monstermcGuiDll.MLabel
    Friend WithEvents miD3 As monstermcGuiDll.MLabel
    Friend WithEvents miP3 As monstermcGuiDll.MLabel
    Friend WithEvents miAdd3 As monstermcGuiDll.MGradientButton
    Friend WithEvents mi4 As monstermcGuiDll.MPanel
    Friend WithEvents miAv4 As monstermcGuiDll.MCircleButton
    Friend WithEvents miN4 As monstermcGuiDll.MLabel
    Friend WithEvents miD4 As monstermcGuiDll.MLabel
    Friend WithEvents miP4 As monstermcGuiDll.MLabel
    Friend WithEvents miAdd4 As monstermcGuiDll.MGradientButton
    Friend WithEvents mi5 As monstermcGuiDll.MPanel
    Friend WithEvents miAv5 As monstermcGuiDll.MCircleButton
    Friend WithEvents miN5 As monstermcGuiDll.MLabel
    Friend WithEvents miD5 As monstermcGuiDll.MLabel
    Friend WithEvents miP5 As monstermcGuiDll.MLabel
    Friend WithEvents miAdd5 As monstermcGuiDll.MGradientButton
    Friend WithEvents mi6 As monstermcGuiDll.MPanel
    Friend WithEvents miAv6 As monstermcGuiDll.MCircleButton
    Friend WithEvents miN6 As monstermcGuiDll.MLabel
    Friend WithEvents miD6 As monstermcGuiDll.MLabel
    Friend WithEvents miP6 As monstermcGuiDll.MLabel
    Friend WithEvents miAdd6 As monstermcGuiDll.MGradientButton
    Friend WithEvents mi7 As monstermcGuiDll.MPanel
    Friend WithEvents miAv7 As monstermcGuiDll.MCircleButton
    Friend WithEvents miN7 As monstermcGuiDll.MLabel
    Friend WithEvents miD7 As monstermcGuiDll.MLabel
    Friend WithEvents miP7 As monstermcGuiDll.MLabel
    Friend WithEvents miAdd7 As monstermcGuiDll.MGradientButton
    Friend WithEvents mi8 As monstermcGuiDll.MPanel
    Friend WithEvents miAv8 As monstermcGuiDll.MCircleButton
    Friend WithEvents miN8 As monstermcGuiDll.MLabel
    Friend WithEvents miD8 As monstermcGuiDll.MLabel
    Friend WithEvents miP8 As monstermcGuiDll.MLabel
    Friend WithEvents miAdd8 As monstermcGuiDll.MGradientButton
    Friend WithEvents cardTicket As monstermcGuiDll.MPanel
    Friend WithEvents lblTickT As monstermcGuiDll.MLabel
    Friend WithEvents pTickOpen As monstermcGuiDll.MLabel
    Friend WithEvents sepTick As monstermcGuiDll.MHSeparator
    Friend WithEvents ol0 As monstermcGuiDll.MPanel
    Friend WithEvents olAv0 As monstermcGuiDll.MCircleButton
    Friend WithEvents olN0 As monstermcGuiDll.MLabel
    Friend WithEvents olP0 As monstermcGuiDll.MLabel
    Friend WithEvents olQ0 As monstermcGuiDll.MNumericUpDown
    Friend WithEvents ol1 As monstermcGuiDll.MPanel
    Friend WithEvents olAv1 As monstermcGuiDll.MCircleButton
    Friend WithEvents olN1 As monstermcGuiDll.MLabel
    Friend WithEvents olP1 As monstermcGuiDll.MLabel
    Friend WithEvents olQ1 As monstermcGuiDll.MNumericUpDown
    Friend WithEvents ol2 As monstermcGuiDll.MPanel
    Friend WithEvents olAv2 As monstermcGuiDll.MCircleButton
    Friend WithEvents olN2 As monstermcGuiDll.MLabel
    Friend WithEvents olP2 As monstermcGuiDll.MLabel
    Friend WithEvents olQ2 As monstermcGuiDll.MNumericUpDown
    Friend WithEvents ol3 As monstermcGuiDll.MPanel
    Friend WithEvents olAv3 As monstermcGuiDll.MCircleButton
    Friend WithEvents olN3 As monstermcGuiDll.MLabel
    Friend WithEvents olP3 As monstermcGuiDll.MLabel
    Friend WithEvents olQ3 As monstermcGuiDll.MNumericUpDown
    Friend WithEvents ol4 As monstermcGuiDll.MPanel
    Friend WithEvents olAv4 As monstermcGuiDll.MCircleButton
    Friend WithEvents olN4 As monstermcGuiDll.MLabel
    Friend WithEvents olP4 As monstermcGuiDll.MLabel
    Friend WithEvents olQ4 As monstermcGuiDll.MNumericUpDown
    Friend WithEvents sepTick2 As monstermcGuiDll.MHSeparator
    Friend WithEvents sk0 As monstermcGuiDll.MLabel
    Friend WithEvents sv0 As monstermcGuiDll.MLabel
    Friend WithEvents sk1 As monstermcGuiDll.MLabel
    Friend WithEvents sv1 As monstermcGuiDll.MLabel
    Friend WithEvents sk2 As monstermcGuiDll.MLabel
    Friend WithEvents sv2 As monstermcGuiDll.MLabel
    Friend WithEvents lblTotalK As monstermcGuiDll.MLabel
    Friend WithEvents lblTotalV As monstermcGuiDll.MLabel
    Friend WithEvents pay0 As monstermcGuiDll.MChip
    Friend WithEvents pay1 As monstermcGuiDll.MChip
    Friend WithEvents pay2 As monstermcGuiDll.MChip
    Friend WithEvents btnCharge As monstermcGuiDll.MGradientButton
    Friend WithEvents shadow As monstermcGuiDll.MShadowForm
    Friend WithEvents resizer As monstermcGuiDll.MResizeForm
    Friend WithEvents dragger As monstermcGuiDll.MDragControl
    Friend WithEvents closer As monstermcGuiDll.MCloseForm
End Class