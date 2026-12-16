' monstermcGui Test Desgin Libary - Design 11: "Net Tools" (dark, frameless, no theme frame)
' Window chrome is built from standalone components: MGradientPanel + MPanel header + MControlBox + MShadowForm + MResizeForm + MDragControl + MCloseForm.
' Add a Form named FormNetTools and replace its Designer file with this one.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormNetTools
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
        Me.pOnline = New monstermcGuiDll.MLabel()
        Me.pAdapter = New monstermcGuiDll.MLabel()
        Me.ctlBox = New monstermcGuiDll.MControlBox()
        Me.pnlRoot = New monstermcGuiDll.MContainer()
        Me.rail = New monstermcGuiDll.MPanel()
        Me.lblTools = New monstermcGuiDll.MLabel()
        Me.nav0 = New monstermcGuiDll.MGradientButton()
        Me.nav1 = New monstermcGuiDll.MGradientButton()
        Me.nav2 = New monstermcGuiDll.MGradientButton()
        Me.nav3 = New monstermcGuiDll.MGradientButton()
        Me.nav4 = New monstermcGuiDll.MGradientButton()
        Me.nav5 = New monstermcGuiDll.MGradientButton()
        Me.nav6 = New monstermcGuiDll.MGradientButton()
        Me.nav7 = New monstermcGuiDll.MGradientButton()
        Me.cardAd = New monstermcGuiDll.MPanel()
        Me.lblAdT = New monstermcGuiDll.MLabel()
        Me.lblAdS = New monstermcGuiDll.MLabel()
        Me.gaSig = New monstermcGuiDll.MRadialGauge()
        Me.cardScan = New monstermcGuiDll.MPanel()
        Me.lblScanT = New monstermcGuiDll.MLabel()
        Me.lblScanS = New monstermcGuiDll.MLabel()
        Me.txtTarget = New monstermcGuiDll.MTextBox()
        Me.lblFromTo = New monstermcGuiDll.MLabel()
        Me.numFrom = New monstermcGuiDll.MNumericUpDown()
        Me.lblDash = New monstermcGuiDll.MLabel()
        Me.numTo = New monstermcGuiDll.MNumericUpDown()
        Me.cmbScan = New monstermcGuiDll.MComboBox()
        Me.chk1 = New monstermcGuiDll.MCheckBox()
        Me.chk2 = New monstermcGuiDll.MCheckBox()
        Me.chk3 = New monstermcGuiDll.MCheckBox()
        Me.lblTo = New monstermcGuiDll.MLabel()
        Me.tbTimeout = New monstermcGuiDll.MTrackBar()
        Me.btnScan = New monstermcGuiDll.MGradientButton()
        Me.btnStop = New monstermcGuiDll.MGradientButton()
        Me.pbScan = New monstermcGuiDll.MProgressBar()
        Me.lblPct = New monstermcGuiDll.MLabel()
        Me.pOpen = New monstermcGuiDll.MLabel()
        Me.pClosed = New monstermcGuiDll.MLabel()
        Me.pFilt = New monstermcGuiDll.MLabel()
        Me.lnkEx0 = New monstermcGuiDll.MLinkLabel()
        Me.lnkEx1 = New monstermcGuiDll.MLinkLabel()
        Me.sepScan = New monstermcGuiDll.MHSeparator()
        Me.hd0 = New monstermcGuiDll.MLabel()
        Me.hd1 = New monstermcGuiDll.MLabel()
        Me.hd2 = New monstermcGuiDll.MLabel()
        Me.hd3 = New monstermcGuiDll.MLabel()
        Me.hd4 = New monstermcGuiDll.MLabel()
        Me.hd5 = New monstermcGuiDll.MLabel()
        Me.rw0 = New monstermcGuiDll.MPanel()
        Me.pt0 = New monstermcGuiDll.MLabel()
        Me.st0 = New monstermcGuiDll.MLabel()
        Me.sv0 = New monstermcGuiDll.MLabel()
        Me.pr0 = New monstermcGuiDll.MLabel()
        Me.lt0 = New monstermcGuiDll.MLabel()
        Me.bn0 = New monstermcGuiDll.MLabel()
        Me.rw1 = New monstermcGuiDll.MPanel()
        Me.pt1 = New monstermcGuiDll.MLabel()
        Me.st1 = New monstermcGuiDll.MLabel()
        Me.sv1 = New monstermcGuiDll.MLabel()
        Me.pr1 = New monstermcGuiDll.MLabel()
        Me.lt1 = New monstermcGuiDll.MLabel()
        Me.bn1 = New monstermcGuiDll.MLabel()
        Me.rw2 = New monstermcGuiDll.MPanel()
        Me.pt2 = New monstermcGuiDll.MLabel()
        Me.st2 = New monstermcGuiDll.MLabel()
        Me.sv2 = New monstermcGuiDll.MLabel()
        Me.pr2 = New monstermcGuiDll.MLabel()
        Me.lt2 = New monstermcGuiDll.MLabel()
        Me.bn2 = New monstermcGuiDll.MLabel()
        Me.rw3 = New monstermcGuiDll.MPanel()
        Me.pt3 = New monstermcGuiDll.MLabel()
        Me.st3 = New monstermcGuiDll.MLabel()
        Me.sv3 = New monstermcGuiDll.MLabel()
        Me.pr3 = New monstermcGuiDll.MLabel()
        Me.lt3 = New monstermcGuiDll.MLabel()
        Me.bn3 = New monstermcGuiDll.MLabel()
        Me.rw4 = New monstermcGuiDll.MPanel()
        Me.pt4 = New monstermcGuiDll.MLabel()
        Me.st4 = New monstermcGuiDll.MLabel()
        Me.sv4 = New monstermcGuiDll.MLabel()
        Me.pr4 = New monstermcGuiDll.MLabel()
        Me.lt4 = New monstermcGuiDll.MLabel()
        Me.bn4 = New monstermcGuiDll.MLabel()
        Me.rw5 = New monstermcGuiDll.MPanel()
        Me.pt5 = New monstermcGuiDll.MLabel()
        Me.st5 = New monstermcGuiDll.MLabel()
        Me.sv5 = New monstermcGuiDll.MLabel()
        Me.pr5 = New monstermcGuiDll.MLabel()
        Me.lt5 = New monstermcGuiDll.MLabel()
        Me.bn5 = New monstermcGuiDll.MLabel()
        Me.rw6 = New monstermcGuiDll.MPanel()
        Me.pt6 = New monstermcGuiDll.MLabel()
        Me.st6 = New monstermcGuiDll.MLabel()
        Me.sv6 = New monstermcGuiDll.MLabel()
        Me.pr6 = New monstermcGuiDll.MLabel()
        Me.lt6 = New monstermcGuiDll.MLabel()
        Me.bn6 = New monstermcGuiDll.MLabel()
        Me.rw7 = New monstermcGuiDll.MPanel()
        Me.pt7 = New monstermcGuiDll.MLabel()
        Me.st7 = New monstermcGuiDll.MLabel()
        Me.sv7 = New monstermcGuiDll.MLabel()
        Me.pr7 = New monstermcGuiDll.MLabel()
        Me.lt7 = New monstermcGuiDll.MLabel()
        Me.bn7 = New monstermcGuiDll.MLabel()
        Me.rw8 = New monstermcGuiDll.MPanel()
        Me.pt8 = New monstermcGuiDll.MLabel()
        Me.st8 = New monstermcGuiDll.MLabel()
        Me.sv8 = New monstermcGuiDll.MLabel()
        Me.pr8 = New monstermcGuiDll.MLabel()
        Me.lt8 = New monstermcGuiDll.MLabel()
        Me.bn8 = New monstermcGuiDll.MLabel()
        Me.cardPing = New monstermcGuiDll.MPanel()
        Me.lblPingT = New monstermcGuiDll.MLabel()
        Me.pPing = New monstermcGuiDll.MLabel()
        Me.gaPing = New monstermcGuiDll.MRadialGauge()
        Me.lblPk0 = New monstermcGuiDll.MLabel()
        Me.lblPv0 = New monstermcGuiDll.MLabel()
        Me.lblPk1 = New monstermcGuiDll.MLabel()
        Me.lblPv1 = New monstermcGuiDll.MLabel()
        Me.lblPk2 = New monstermcGuiDll.MLabel()
        Me.lblPv2 = New monstermcGuiDll.MLabel()
        Me.lblPk3 = New monstermcGuiDll.MLabel()
        Me.lblPv3 = New monstermcGuiDll.MLabel()
        Me.pb0 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb1 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb2 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb3 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb4 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb5 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb6 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb7 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb8 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb9 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb10 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb11 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb12 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb13 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb14 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb15 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb16 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb17 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb18 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb19 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb20 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb21 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb22 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb23 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb24 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb25 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb26 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb27 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb28 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb29 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb30 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb31 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb32 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb33 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb34 = New monstermcGuiDll.MVerticalProgressBar()
        Me.pb35 = New monstermcGuiDll.MVerticalProgressBar()
        Me.lblPg = New monstermcGuiDll.MLabel()
        Me.cardInfo = New monstermcGuiDll.MPanel()
        Me.lblInfoT = New monstermcGuiDll.MLabel()
        Me.lblIk0 = New monstermcGuiDll.MLabel()
        Me.lblIv0 = New monstermcGuiDll.MLabel()
        Me.lblIk1 = New monstermcGuiDll.MLabel()
        Me.lblIv1 = New monstermcGuiDll.MLabel()
        Me.lblIk2 = New monstermcGuiDll.MLabel()
        Me.lblIv2 = New monstermcGuiDll.MLabel()
        Me.lblIk3 = New monstermcGuiDll.MLabel()
        Me.lblIv3 = New monstermcGuiDll.MLabel()
        Me.lblIk4 = New monstermcGuiDll.MLabel()
        Me.lblIv4 = New monstermcGuiDll.MLabel()
        Me.cardTraf = New monstermcGuiDll.MPanel()
        Me.lblTrT = New monstermcGuiDll.MLabel()
        Me.lblTr0 = New monstermcGuiDll.MLabel()
        Me.lblTv0 = New monstermcGuiDll.MLabel()
        Me.pbTr0 = New monstermcGuiDll.MProgressBar()
        Me.lblTr1 = New monstermcGuiDll.MLabel()
        Me.lblTv1 = New monstermcGuiDll.MLabel()
        Me.pbTr1 = New monstermcGuiDll.MProgressBar()
        Me.lblTrF = New monstermcGuiDll.MLabel()
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.bg.SuspendLayout()
        Me.header.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.rail.SuspendLayout()
        Me.cardAd.SuspendLayout()
        Me.cardScan.SuspendLayout()
        Me.rw0.SuspendLayout()
        Me.rw1.SuspendLayout()
        Me.rw2.SuspendLayout()
        Me.rw3.SuspendLayout()
        Me.rw4.SuspendLayout()
        Me.rw5.SuspendLayout()
        Me.rw6.SuspendLayout()
        Me.rw7.SuspendLayout()
        Me.rw8.SuspendLayout()
        Me.cardPing.SuspendLayout()
        Me.cardInfo.SuspendLayout()
        Me.cardTraf.SuspendLayout()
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
        Me.bg.EndColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.bg.GradientAngle = 135.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bg.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bg.Size = New System.Drawing.Size(1200, 745)
        Me.bg.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bg.StartColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(14, Byte), Integer), CType(CType(26, Byte), Integer))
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
        Me.header.Controls.Add(Me.pOnline)
        Me.header.Controls.Add(Me.pAdapter)
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.Elevation = 2
        Me.header.FillColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(36, Byte), Integer))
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
        Me.avBrand.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.avBrand.PressedColor = System.Drawing.Color.Transparent
        Me.avBrand.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avBrand.RingColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.avBrand.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.avBrand.RingThickness = 2
        Me.avBrand.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.Size = New System.Drawing.Size(38, 38)
        Me.avBrand.TabIndex = 0
        Me.avBrand.Text = "NT"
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
        Me.lblBrand.Size = New System.Drawing.Size(79, 31)
        Me.lblBrand.TabIndex = 1
        Me.lblBrand.Text = "NetTools"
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
        Me.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblBrandSub.GlowColor = System.Drawing.Color.Empty
        Me.lblBrandSub.HighlightColor = System.Drawing.Color.Empty
        Me.lblBrandSub.LineColor = System.Drawing.Color.Empty
        Me.lblBrandSub.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBrandSub.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBrandSub.Location = New System.Drawing.Point(147, 9)
        Me.lblBrandSub.Name = "lblBrandSub"
        Me.lblBrandSub.OutlineColor = System.Drawing.Color.Empty
        Me.lblBrandSub.ShadowColor = System.Drawing.Color.Empty
        Me.lblBrandSub.Size = New System.Drawing.Size(171, 31)
        Me.lblBrandSub.TabIndex = 2
        Me.lblBrandSub.Text = "network toolkit"
        Me.lblBrandSub.TextGradientColor = System.Drawing.Color.Empty
        Me.lblBrandSub.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBrandSub.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBrandSub.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBrandSub.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pOnline
        '
        Me.pOnline.AnimationColor = System.Drawing.Color.Empty
        Me.pOnline.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.pOnline.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pOnline.BorderRadius = 12
        Me.pOnline.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pOnline.DisabledForeColor = System.Drawing.Color.Empty
        Me.pOnline.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pOnline.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.pOnline.GlowColor = System.Drawing.Color.Empty
        Me.pOnline.HighlightColor = System.Drawing.Color.Empty
        Me.pOnline.LineColor = System.Drawing.Color.Empty
        Me.pOnline.LineGradientColor = System.Drawing.Color.Empty
        Me.pOnline.LinkHoverColor = System.Drawing.Color.Empty
        Me.pOnline.Location = New System.Drawing.Point(840, 15)
        Me.pOnline.Name = "pOnline"
        Me.pOnline.OutlineColor = System.Drawing.Color.Empty
        Me.pOnline.ShadowColor = System.Drawing.Color.Empty
        Me.pOnline.Size = New System.Drawing.Size(129, 21)
        Me.pOnline.TabIndex = 3
        Me.pOnline.Text = "Online  -  192.168.1.14"
        Me.pOnline.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pOnline.TextGradientColor = System.Drawing.Color.Empty
        Me.pOnline.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pOnline.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pOnline.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pOnline.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pAdapter
        '
        Me.pAdapter.AnimationColor = System.Drawing.Color.Empty
        Me.pAdapter.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.pAdapter.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pAdapter.BorderRadius = 12
        Me.pAdapter.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pAdapter.DisabledForeColor = System.Drawing.Color.Empty
        Me.pAdapter.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pAdapter.ForeColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.pAdapter.GlowColor = System.Drawing.Color.Empty
        Me.pAdapter.HighlightColor = System.Drawing.Color.Empty
        Me.pAdapter.LineColor = System.Drawing.Color.Empty
        Me.pAdapter.LineGradientColor = System.Drawing.Color.Empty
        Me.pAdapter.LinkHoverColor = System.Drawing.Color.Empty
        Me.pAdapter.Location = New System.Drawing.Point(979, 15)
        Me.pAdapter.Name = "pAdapter"
        Me.pAdapter.OutlineColor = System.Drawing.Color.Empty
        Me.pAdapter.ShadowColor = System.Drawing.Color.Empty
        Me.pAdapter.Size = New System.Drawing.Size(79, 21)
        Me.pAdapter.TabIndex = 4
        Me.pAdapter.Text = "Wi-Fi 6"
        Me.pAdapter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pAdapter.TextGradientColor = System.Drawing.Color.Empty
        Me.pAdapter.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pAdapter.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pAdapter.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pAdapter.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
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
        Me.ctlBox.TabIndex = 5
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
        Me.pnlRoot.Controls.Add(Me.cardScan)
        Me.pnlRoot.Controls.Add(Me.cardPing)
        Me.pnlRoot.Controls.Add(Me.cardInfo)
        Me.pnlRoot.Controls.Add(Me.cardTraf)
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
        'rail
        '
        Me.rail.BackColor = System.Drawing.Color.Transparent
        Me.rail.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rail.BorderGradientColor = System.Drawing.Color.Empty
        Me.rail.BorderRadius = 0
        Me.rail.BorderThickness = 0
        Me.rail.Controls.Add(Me.lblTools)
        Me.rail.Controls.Add(Me.nav0)
        Me.rail.Controls.Add(Me.nav1)
        Me.rail.Controls.Add(Me.nav2)
        Me.rail.Controls.Add(Me.nav3)
        Me.rail.Controls.Add(Me.nav4)
        Me.rail.Controls.Add(Me.nav5)
        Me.rail.Controls.Add(Me.nav6)
        Me.rail.Controls.Add(Me.nav7)
        Me.rail.Controls.Add(Me.cardAd)
        Me.rail.FillColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rail.FillGradientColor = System.Drawing.Color.Empty
        Me.rail.HoverBorderColor = System.Drawing.Color.Empty
        Me.rail.HoverFillColor = System.Drawing.Color.Empty
        Me.rail.Location = New System.Drawing.Point(0, 0)
        Me.rail.Name = "rail"
        Me.rail.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rail.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rail.Size = New System.Drawing.Size(197, 697)
        Me.rail.TabIndex = 0
        '
        'lblTools
        '
        Me.lblTools.AnimationColor = System.Drawing.Color.Empty
        Me.lblTools.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTools.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTools.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTools.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTools.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblTools.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblTools.GlowColor = System.Drawing.Color.Empty
        Me.lblTools.HighlightColor = System.Drawing.Color.Empty
        Me.lblTools.LineColor = System.Drawing.Color.Empty
        Me.lblTools.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTools.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTools.Location = New System.Drawing.Point(19, 14)
        Me.lblTools.Name = "lblTools"
        Me.lblTools.OutlineColor = System.Drawing.Color.Empty
        Me.lblTools.ShadowColor = System.Drawing.Color.Empty
        Me.lblTools.Size = New System.Drawing.Size(154, 17)
        Me.lblTools.TabIndex = 0
        Me.lblTools.Text = "TOOLS"
        Me.lblTools.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTools.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTools.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTools.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTools.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nav0
        '
        Me.nav0.BackColor = System.Drawing.Color.Transparent
        Me.nav0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.nav0.BorderRadius = 12
        Me.nav0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nav0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nav0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.nav0.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.nav0.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.nav0.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.nav0.HoverColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.nav0.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.nav0.HoverTextColor = System.Drawing.Color.Empty
        Me.nav0.Location = New System.Drawing.Point(10, 38)
        Me.nav0.Name = "nav0"
        Me.nav0.PressedColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.nav0.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.nav0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav0.Size = New System.Drawing.Size(177, 36)
        Me.nav0.TabIndex = 1
        Me.nav0.Text = "   Dashboard"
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
        Me.nav1.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.nav1.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.nav1.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.nav1.HoverColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.nav1.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.nav1.HoverTextColor = System.Drawing.Color.Empty
        Me.nav1.Location = New System.Drawing.Point(10, 81)
        Me.nav1.Name = "nav1"
        Me.nav1.PressedColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.nav1.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.nav1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav1.Size = New System.Drawing.Size(177, 36)
        Me.nav1.TabIndex = 2
        Me.nav1.Text = "   Ping"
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
        Me.nav2.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.nav2.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.nav2.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.nav2.HoverColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.nav2.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.nav2.HoverTextColor = System.Drawing.Color.Empty
        Me.nav2.Location = New System.Drawing.Point(10, 125)
        Me.nav2.Name = "nav2"
        Me.nav2.PressedColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.nav2.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.nav2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav2.Size = New System.Drawing.Size(177, 36)
        Me.nav2.TabIndex = 3
        Me.nav2.Text = "   Traceroute"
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
        Me.nav3.FillColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.nav3.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        Me.nav3.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nav3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(4, Byte), Integer))
        Me.nav3.HoverColor = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(77, Byte), Integer))
        Me.nav3.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(175, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.nav3.HoverTextColor = System.Drawing.Color.Empty
        Me.nav3.Location = New System.Drawing.Point(10, 168)
        Me.nav3.Name = "nav3"
        Me.nav3.PressedColor = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(10, Byte), Integer))
        Me.nav3.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(8, Byte), Integer))
        Me.nav3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav3.Size = New System.Drawing.Size(177, 36)
        Me.nav3.TabIndex = 4
        Me.nav3.Text = "   Port scanner"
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
        Me.nav4.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.nav4.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.nav4.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.nav4.HoverColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.nav4.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.nav4.HoverTextColor = System.Drawing.Color.Empty
        Me.nav4.Location = New System.Drawing.Point(10, 211)
        Me.nav4.Name = "nav4"
        Me.nav4.PressedColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.nav4.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.nav4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav4.Size = New System.Drawing.Size(177, 36)
        Me.nav4.TabIndex = 5
        Me.nav4.Text = "   DNS lookup"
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
        Me.nav5.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.nav5.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.nav5.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.nav5.HoverColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.nav5.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.nav5.HoverTextColor = System.Drawing.Color.Empty
        Me.nav5.Location = New System.Drawing.Point(10, 255)
        Me.nav5.Name = "nav5"
        Me.nav5.PressedColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.nav5.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.nav5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav5.Size = New System.Drawing.Size(177, 36)
        Me.nav5.TabIndex = 6
        Me.nav5.Text = "   Whois"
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
        Me.nav6.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.nav6.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.nav6.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.nav6.HoverColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.nav6.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.nav6.HoverTextColor = System.Drawing.Color.Empty
        Me.nav6.Location = New System.Drawing.Point(10, 298)
        Me.nav6.Name = "nav6"
        Me.nav6.PressedColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.nav6.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.nav6.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav6.Size = New System.Drawing.Size(177, 36)
        Me.nav6.TabIndex = 7
        Me.nav6.Text = "   Wake on LAN"
        Me.nav6.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.nav6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nav6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nav6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nav6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nav7
        '
        Me.nav7.BackColor = System.Drawing.Color.Transparent
        Me.nav7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.nav7.BorderRadius = 12
        Me.nav7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nav7.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nav7.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.nav7.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.nav7.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.nav7.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.nav7.HoverColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.nav7.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.nav7.HoverTextColor = System.Drawing.Color.Empty
        Me.nav7.Location = New System.Drawing.Point(10, 341)
        Me.nav7.Name = "nav7"
        Me.nav7.PressedColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.nav7.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.nav7.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav7.Size = New System.Drawing.Size(177, 36)
        Me.nav7.TabIndex = 8
        Me.nav7.Text = "   Subnet calculator"
        Me.nav7.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.nav7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nav7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nav7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nav7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardAd
        '
        Me.cardAd.BackColor = System.Drawing.Color.Transparent
        Me.cardAd.BorderColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(54, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cardAd.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardAd.BorderRadius = 16
        Me.cardAd.Controls.Add(Me.lblAdT)
        Me.cardAd.Controls.Add(Me.lblAdS)
        Me.cardAd.Controls.Add(Me.gaSig)
        Me.cardAd.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cardAd.FillGradientColor = System.Drawing.Color.Empty
        Me.cardAd.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardAd.HoverFillColor = System.Drawing.Color.Empty
        Me.cardAd.Location = New System.Drawing.Point(10, 549)
        Me.cardAd.Name = "cardAd"
        Me.cardAd.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardAd.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardAd.Size = New System.Drawing.Size(177, 133)
        Me.cardAd.TabIndex = 9
        '
        'lblAdT
        '
        Me.lblAdT.AnimationColor = System.Drawing.Color.Empty
        Me.lblAdT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblAdT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblAdT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblAdT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblAdT.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblAdT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lblAdT.GlowColor = System.Drawing.Color.Empty
        Me.lblAdT.HighlightColor = System.Drawing.Color.Empty
        Me.lblAdT.LineColor = System.Drawing.Color.Empty
        Me.lblAdT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblAdT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblAdT.Location = New System.Drawing.Point(14, 10)
        Me.lblAdT.Name = "lblAdT"
        Me.lblAdT.OutlineColor = System.Drawing.Color.Empty
        Me.lblAdT.ShadowColor = System.Drawing.Color.Empty
        Me.lblAdT.Size = New System.Drawing.Size(146, 19)
        Me.lblAdT.TabIndex = 0
        Me.lblAdT.Text = "Wi-Fi  -  Home-5G"
        Me.lblAdT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblAdT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblAdT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblAdT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblAdT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblAdS
        '
        Me.lblAdS.AnimationColor = System.Drawing.Color.Empty
        Me.lblAdS.BackGradientColor = System.Drawing.Color.Empty
        Me.lblAdS.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblAdS.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblAdS.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblAdS.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblAdS.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblAdS.GlowColor = System.Drawing.Color.Empty
        Me.lblAdS.HighlightColor = System.Drawing.Color.Empty
        Me.lblAdS.LineColor = System.Drawing.Color.Empty
        Me.lblAdS.LineGradientColor = System.Drawing.Color.Empty
        Me.lblAdS.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblAdS.Location = New System.Drawing.Point(14, 29)
        Me.lblAdS.Name = "lblAdS"
        Me.lblAdS.OutlineColor = System.Drawing.Color.Empty
        Me.lblAdS.ShadowColor = System.Drawing.Color.Empty
        Me.lblAdS.Size = New System.Drawing.Size(146, 16)
        Me.lblAdS.TabIndex = 1
        Me.lblAdS.Text = "Signal  -  excellent"
        Me.lblAdS.TextGradientColor = System.Drawing.Color.Empty
        Me.lblAdS.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblAdS.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblAdS.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblAdS.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'gaSig
        '
        Me.gaSig.BackColor = System.Drawing.Color.Transparent
        Me.gaSig.Caption = "signal"
        Me.gaSig.CaptionFont = Nothing
        Me.gaSig.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gaSig.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.gaSig.Location = New System.Drawing.Point(45, 47)
        Me.gaSig.Name = "gaSig"
        Me.gaSig.SecondaryColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.gaSig.Size = New System.Drawing.Size(86, 80)
        Me.gaSig.Suffix = "%"
        Me.gaSig.TabIndex = 2
        Me.gaSig.TabStop = False
        Me.gaSig.Thickness = 9
        Me.gaSig.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gaSig.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gaSig.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gaSig.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gaSig.TrackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(54, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.gaSig.Value = 86.0!
        Me.gaSig.ValueColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.gaSig.ValueFont = Nothing
        '
        'cardScan
        '
        Me.cardScan.BackColor = System.Drawing.Color.Transparent
        Me.cardScan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(54, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cardScan.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardScan.BorderRadius = 16
        Me.cardScan.Controls.Add(Me.lblScanT)
        Me.cardScan.Controls.Add(Me.lblScanS)
        Me.cardScan.Controls.Add(Me.txtTarget)
        Me.cardScan.Controls.Add(Me.lblFromTo)
        Me.cardScan.Controls.Add(Me.numFrom)
        Me.cardScan.Controls.Add(Me.lblDash)
        Me.cardScan.Controls.Add(Me.numTo)
        Me.cardScan.Controls.Add(Me.cmbScan)
        Me.cardScan.Controls.Add(Me.chk1)
        Me.cardScan.Controls.Add(Me.chk2)
        Me.cardScan.Controls.Add(Me.chk3)
        Me.cardScan.Controls.Add(Me.lblTo)
        Me.cardScan.Controls.Add(Me.tbTimeout)
        Me.cardScan.Controls.Add(Me.btnScan)
        Me.cardScan.Controls.Add(Me.btnStop)
        Me.cardScan.Controls.Add(Me.pbScan)
        Me.cardScan.Controls.Add(Me.lblPct)
        Me.cardScan.Controls.Add(Me.pOpen)
        Me.cardScan.Controls.Add(Me.pClosed)
        Me.cardScan.Controls.Add(Me.pFilt)
        Me.cardScan.Controls.Add(Me.lnkEx0)
        Me.cardScan.Controls.Add(Me.lnkEx1)
        Me.cardScan.Controls.Add(Me.sepScan)
        Me.cardScan.Controls.Add(Me.hd0)
        Me.cardScan.Controls.Add(Me.hd1)
        Me.cardScan.Controls.Add(Me.hd2)
        Me.cardScan.Controls.Add(Me.hd3)
        Me.cardScan.Controls.Add(Me.hd4)
        Me.cardScan.Controls.Add(Me.hd5)
        Me.cardScan.Controls.Add(Me.rw0)
        Me.cardScan.Controls.Add(Me.rw1)
        Me.cardScan.Controls.Add(Me.rw2)
        Me.cardScan.Controls.Add(Me.rw3)
        Me.cardScan.Controls.Add(Me.rw4)
        Me.cardScan.Controls.Add(Me.rw5)
        Me.cardScan.Controls.Add(Me.rw6)
        Me.cardScan.Controls.Add(Me.rw7)
        Me.cardScan.Controls.Add(Me.rw8)
        Me.cardScan.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cardScan.FillGradientColor = System.Drawing.Color.Empty
        Me.cardScan.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardScan.HoverFillColor = System.Drawing.Color.Empty
        Me.cardScan.Location = New System.Drawing.Point(211, 10)
        Me.cardScan.Name = "cardScan"
        Me.cardScan.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardScan.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardScan.Size = New System.Drawing.Size(638, 676)
        Me.cardScan.TabIndex = 1
        '
        'lblScanT
        '
        Me.lblScanT.AnimationColor = System.Drawing.Color.Empty
        Me.lblScanT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblScanT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblScanT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblScanT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblScanT.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold)
        Me.lblScanT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lblScanT.GlowColor = System.Drawing.Color.Empty
        Me.lblScanT.HighlightColor = System.Drawing.Color.Empty
        Me.lblScanT.LineColor = System.Drawing.Color.Empty
        Me.lblScanT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblScanT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblScanT.Location = New System.Drawing.Point(21, 10)
        Me.lblScanT.Name = "lblScanT"
        Me.lblScanT.OutlineColor = System.Drawing.Color.Empty
        Me.lblScanT.ShadowColor = System.Drawing.Color.Empty
        Me.lblScanT.Size = New System.Drawing.Size(343, 26)
        Me.lblScanT.TabIndex = 0
        Me.lblScanT.Text = "Port scanner"
        Me.lblScanT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblScanT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblScanT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblScanT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblScanT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblScanS
        '
        Me.lblScanS.AnimationColor = System.Drawing.Color.Empty
        Me.lblScanS.BackGradientColor = System.Drawing.Color.Empty
        Me.lblScanS.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblScanS.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblScanS.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblScanS.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblScanS.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblScanS.GlowColor = System.Drawing.Color.Empty
        Me.lblScanS.HighlightColor = System.Drawing.Color.Empty
        Me.lblScanS.LineColor = System.Drawing.Color.Empty
        Me.lblScanS.LineGradientColor = System.Drawing.Color.Empty
        Me.lblScanS.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblScanS.Location = New System.Drawing.Point(21, 38)
        Me.lblScanS.Name = "lblScanS"
        Me.lblScanS.OutlineColor = System.Drawing.Color.Empty
        Me.lblScanS.ShadowColor = System.Drawing.Color.Empty
        Me.lblScanS.Size = New System.Drawing.Size(429, 17)
        Me.lblScanS.TabIndex = 1
        Me.lblScanS.Text = "Find open ports and running services on any host"
        Me.lblScanS.TextGradientColor = System.Drawing.Color.Empty
        Me.lblScanS.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblScanS.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblScanS.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblScanS.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'txtTarget
        '
        Me.txtTarget.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtTarget.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtTarget.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtTarget.CornerRadius = 12
        Me.txtTarget.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.txtTarget.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtTarget.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtTarget.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtTarget.FocusFillColor = System.Drawing.Color.Empty
        Me.txtTarget.FocusGlow = True
        Me.txtTarget.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtTarget.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtTarget.HelperColor = System.Drawing.Color.Empty
        Me.txtTarget.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtTarget.HoverFillColor = System.Drawing.Color.Empty
        Me.txtTarget.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtTarget.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtTarget.LeftIcon = monstermcGuiDll.MTextIcon.Globe
        Me.txtTarget.Location = New System.Drawing.Point(21, 71)
        Me.txtTarget.Name = "txtTarget"
        Me.txtTarget.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtTarget.PlaceholderText = "Host or IP address"
        Me.txtTarget.ShowClearButton = True
        Me.txtTarget.Size = New System.Drawing.Size(257, 38)
        Me.txtTarget.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtTarget.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtTarget.TabIndex = 2
        Me.txtTarget.Text = "192.168.1.1"
        Me.txtTarget.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtTarget.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtTarget.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtTarget.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtTarget.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'lblFromTo
        '
        Me.lblFromTo.AnimationColor = System.Drawing.Color.Empty
        Me.lblFromTo.BackGradientColor = System.Drawing.Color.Empty
        Me.lblFromTo.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblFromTo.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblFromTo.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblFromTo.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblFromTo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblFromTo.GlowColor = System.Drawing.Color.Empty
        Me.lblFromTo.HighlightColor = System.Drawing.Color.Empty
        Me.lblFromTo.LineColor = System.Drawing.Color.Empty
        Me.lblFromTo.LineGradientColor = System.Drawing.Color.Empty
        Me.lblFromTo.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblFromTo.Location = New System.Drawing.Point(290, 80)
        Me.lblFromTo.Name = "lblFromTo"
        Me.lblFromTo.OutlineColor = System.Drawing.Color.Empty
        Me.lblFromTo.ShadowColor = System.Drawing.Color.Empty
        Me.lblFromTo.Size = New System.Drawing.Size(34, 21)
        Me.lblFromTo.TabIndex = 3
        Me.lblFromTo.Text = "Ports"
        Me.lblFromTo.TextGradientColor = System.Drawing.Color.Empty
        Me.lblFromTo.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblFromTo.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblFromTo.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblFromTo.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'numFrom
        '
        Me.numFrom.AccentColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.numFrom.AffixColor = System.Drawing.Color.Empty
        Me.numFrom.BackColor = System.Drawing.Color.Transparent
        Me.numFrom.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.numFrom.ButtonColor = System.Drawing.Color.Empty
        Me.numFrom.ButtonHoverColor = System.Drawing.Color.Empty
        Me.numFrom.ButtonIconColor = System.Drawing.Color.Empty
        Me.numFrom.ButtonPressedColor = System.Drawing.Color.Empty
        Me.numFrom.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.numFrom.CornerRadius = 12
        Me.numFrom.DisabledForeColor = System.Drawing.Color.Empty
        Me.numFrom.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.numFrom.FocusBorderColor = System.Drawing.Color.Empty
        Me.numFrom.FocusFillColor = System.Drawing.Color.Empty
        Me.numFrom.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.numFrom.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.numFrom.HoverBorderColor = System.Drawing.Color.Empty
        Me.numFrom.HoverFillColor = System.Drawing.Color.Empty
        Me.numFrom.Location = New System.Drawing.Point(329, 71)
        Me.numFrom.Maximum = New Decimal(New Integer() {65535, 0, 0, 0})
        Me.numFrom.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.numFrom.Name = "numFrom"
        Me.numFrom.ProgressColor = System.Drawing.Color.Empty
        Me.numFrom.Size = New System.Drawing.Size(86, 38)
        Me.numFrom.TabIndex = 4
        Me.numFrom.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.numFrom.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.numFrom.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.numFrom.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.numFrom.ValidationColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.numFrom.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'lblDash
        '
        Me.lblDash.AnimationColor = System.Drawing.Color.Empty
        Me.lblDash.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDash.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDash.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDash.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDash.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.lblDash.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblDash.GlowColor = System.Drawing.Color.Empty
        Me.lblDash.HighlightColor = System.Drawing.Color.Empty
        Me.lblDash.LineColor = System.Drawing.Color.Empty
        Me.lblDash.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDash.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDash.Location = New System.Drawing.Point(418, 80)
        Me.lblDash.Name = "lblDash"
        Me.lblDash.OutlineColor = System.Drawing.Color.Empty
        Me.lblDash.ShadowColor = System.Drawing.Color.Empty
        Me.lblDash.Size = New System.Drawing.Size(14, 21)
        Me.lblDash.TabIndex = 5
        Me.lblDash.Text = "-"
        Me.lblDash.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblDash.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDash.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDash.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDash.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDash.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'numTo
        '
        Me.numTo.AccentColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.numTo.AffixColor = System.Drawing.Color.Empty
        Me.numTo.BackColor = System.Drawing.Color.Transparent
        Me.numTo.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.numTo.ButtonColor = System.Drawing.Color.Empty
        Me.numTo.ButtonHoverColor = System.Drawing.Color.Empty
        Me.numTo.ButtonIconColor = System.Drawing.Color.Empty
        Me.numTo.ButtonPressedColor = System.Drawing.Color.Empty
        Me.numTo.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.numTo.CornerRadius = 12
        Me.numTo.DisabledForeColor = System.Drawing.Color.Empty
        Me.numTo.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.numTo.FocusBorderColor = System.Drawing.Color.Empty
        Me.numTo.FocusFillColor = System.Drawing.Color.Empty
        Me.numTo.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.numTo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.numTo.HoverBorderColor = System.Drawing.Color.Empty
        Me.numTo.HoverFillColor = System.Drawing.Color.Empty
        Me.numTo.Location = New System.Drawing.Point(435, 71)
        Me.numTo.Maximum = New Decimal(New Integer() {65535, 0, 0, 0})
        Me.numTo.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.numTo.Name = "numTo"
        Me.numTo.ProgressColor = System.Drawing.Color.Empty
        Me.numTo.Size = New System.Drawing.Size(94, 38)
        Me.numTo.TabIndex = 6
        Me.numTo.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.numTo.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.numTo.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.numTo.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.numTo.ValidationColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.numTo.Value = New Decimal(New Integer() {1024, 0, 0, 0})
        '
        'cmbScan
        '
        Me.cmbScan.ArrowColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.cmbScan.BackColor = System.Drawing.Color.Transparent
        Me.cmbScan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.cmbScan.BorderRadius = 12
        Me.cmbScan.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cmbScan.ComboStyle = monstermcGuiDll.MComboStyle.Filled
        Me.cmbScan.DescriptionColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.cmbScan.DropDownBackColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.cmbScan.DropDownBorderColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.cmbScan.FieldColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.cmbScan.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbScan.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cmbScan.ForeColor = System.Drawing.Color.White
        Me.cmbScan.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.cmbScan.ItemHoverColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(82, Byte), Integer))
        MComboItem1.Accent = System.Drawing.Color.Empty
        MComboItem1.Description = "Connect scan"
        MComboItem1.Image = Nothing
        MComboItem1.Text = "TCP"
        MComboItem2.Accent = System.Drawing.Color.Empty
        MComboItem2.Description = "Half-open scan"
        MComboItem2.Image = Nothing
        MComboItem2.Text = "SYN"
        MComboItem3.Accent = System.Drawing.Color.Empty
        MComboItem3.Description = "Datagram scan"
        MComboItem3.Image = Nothing
        MComboItem3.Text = "UDP"
        Me.cmbScan.Items.AddRange(New monstermcGuiDll.MComboItem() {MComboItem1, MComboItem2, MComboItem3})
        Me.cmbScan.ItemSelectedColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.cmbScan.ItemTextColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.cmbScan.Location = New System.Drawing.Point(542, 71)
        Me.cmbScan.Name = "cmbScan"
        Me.cmbScan.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.cmbScan.SelectedIndex = 0
        Me.cmbScan.SelectedItemTextColor = System.Drawing.Color.White
        Me.cmbScan.Size = New System.Drawing.Size(75, 38)
        Me.cmbScan.TabIndex = 7
        Me.cmbScan.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cmbScan.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cmbScan.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmbScan.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chk1
        '
        Me.chk1.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton
        Me.chk1.BackColor = System.Drawing.Color.Transparent
        Me.chk1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.chk1.BoxBackColor = System.Drawing.Color.White
        Me.chk1.Checked = True
        Me.chk1.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.chk1.CheckMarkColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(4, Byte), Integer))
        Me.chk1.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chk1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chk1.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.chk1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chk1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chk1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.chk1.HoverBorderColor = System.Drawing.Color.Empty
        Me.chk1.Location = New System.Drawing.Point(21, 123)
        Me.chk1.Name = "chk1"
        Me.chk1.Size = New System.Drawing.Size(171, 21)
        Me.chk1.TabIndex = 8
        Me.chk1.Text = "Resolve hostnames"
        Me.chk1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chk1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chk1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chk1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chk2
        '
        Me.chk2.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton
        Me.chk2.BackColor = System.Drawing.Color.Transparent
        Me.chk2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.chk2.BoxBackColor = System.Drawing.Color.White
        Me.chk2.Checked = True
        Me.chk2.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.chk2.CheckMarkColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(4, Byte), Integer))
        Me.chk2.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chk2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chk2.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.chk2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chk2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chk2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.chk2.HoverBorderColor = System.Drawing.Color.Empty
        Me.chk2.Location = New System.Drawing.Point(197, 123)
        Me.chk2.Name = "chk2"
        Me.chk2.Size = New System.Drawing.Size(171, 21)
        Me.chk2.TabIndex = 9
        Me.chk2.Text = "Detect services"
        Me.chk2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chk2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chk2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chk2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chk3
        '
        Me.chk3.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton
        Me.chk3.BackColor = System.Drawing.Color.Transparent
        Me.chk3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.chk3.BoxBackColor = System.Drawing.Color.White
        Me.chk3.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.chk3.CheckMarkColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(4, Byte), Integer))
        Me.chk3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chk3.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.chk3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chk3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chk3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.chk3.HoverBorderColor = System.Drawing.Color.Empty
        Me.chk3.Location = New System.Drawing.Point(360, 123)
        Me.chk3.Name = "chk3"
        Me.chk3.Size = New System.Drawing.Size(120, 21)
        Me.chk3.TabIndex = 10
        Me.chk3.Text = "Scan UDP"
        Me.chk3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chk3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chk3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chk3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTo
        '
        Me.lblTo.AnimationColor = System.Drawing.Color.Empty
        Me.lblTo.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTo.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTo.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTo.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTo.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblTo.GlowColor = System.Drawing.Color.Empty
        Me.lblTo.HighlightColor = System.Drawing.Color.Empty
        Me.lblTo.LineColor = System.Drawing.Color.Empty
        Me.lblTo.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTo.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTo.Location = New System.Drawing.Point(489, 123)
        Me.lblTo.Name = "lblTo"
        Me.lblTo.OutlineColor = System.Drawing.Color.Empty
        Me.lblTo.ShadowColor = System.Drawing.Color.Empty
        Me.lblTo.Size = New System.Drawing.Size(60, 21)
        Me.lblTo.TabIndex = 11
        Me.lblTo.Text = "Timeout"
        Me.lblTo.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTo.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTo.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTo.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTo.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tbTimeout
        '
        Me.tbTimeout.AccentColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.tbTimeout.BubbleColor = System.Drawing.Color.Empty
        Me.tbTimeout.BubbleTextColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tbTimeout.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tbTimeout.FillColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.tbTimeout.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.tbTimeout.LabelColor = System.Drawing.Color.Empty
        Me.tbTimeout.Location = New System.Drawing.Point(540, 120)
        Me.tbTimeout.Name = "tbTimeout"
        Me.tbTimeout.Size = New System.Drawing.Size(77, 28)
        Me.tbTimeout.TabIndex = 12
        Me.tbTimeout.ThumbBorderColor = System.Drawing.Color.Empty
        Me.tbTimeout.ThumbColor = System.Drawing.Color.White
        Me.tbTimeout.TickColor = System.Drawing.Color.Empty
        Me.tbTimeout.TickLabels = New String(-1) {}
        Me.tbTimeout.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tbTimeout.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tbTimeout.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tbTimeout.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tbTimeout.TrackBorderColor = System.Drawing.Color.Empty
        Me.tbTimeout.TrackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(54, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.tbTimeout.Value = 40
        '
        'btnScan
        '
        Me.btnScan.BackColor = System.Drawing.Color.Transparent
        Me.btnScan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnScan.BorderRadius = 14
        Me.btnScan.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnScan.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnScan.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnScan.FillColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.btnScan.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.btnScan.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Bold)
        Me.btnScan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(4, Byte), Integer))
        Me.btnScan.HoverColor = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(77, Byte), Integer))
        Me.btnScan.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(212, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.btnScan.HoverTextColor = System.Drawing.Color.Empty
        Me.btnScan.Location = New System.Drawing.Point(21, 161)
        Me.btnScan.Name = "btnScan"
        Me.btnScan.PressedColor = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(10, Byte), Integer))
        Me.btnScan.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(135, Byte), Integer))
        Me.btnScan.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnScan.Size = New System.Drawing.Size(146, 40)
        Me.btnScan.TabIndex = 13
        Me.btnScan.Text = "Start scan"
        Me.btnScan.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnScan.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnScan.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnScan.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnStop
        '
        Me.btnStop.BackColor = System.Drawing.Color.Transparent
        Me.btnStop.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnStop.BorderRadius = 14
        Me.btnStop.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnStop.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnStop.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnStop.FillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(88, Byte), Integer))
        Me.btnStop.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.btnStop.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnStop.ForeColor = System.Drawing.Color.White
        Me.btnStop.HoverColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(124, Byte), Integer))
        Me.btnStop.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.btnStop.HoverTextColor = System.Drawing.Color.Empty
        Me.btnStop.Location = New System.Drawing.Point(175, 161)
        Me.btnStop.Name = "btnStop"
        Me.btnStop.PressedColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnStop.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.btnStop.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnStop.Size = New System.Drawing.Size(94, 40)
        Me.btnStop.TabIndex = 14
        Me.btnStop.Text = "Stop"
        Me.btnStop.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnStop.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnStop.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnStop.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pbScan
        '
        Me.pbScan.BackColor = System.Drawing.Color.Transparent
        Me.pbScan.BarColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pbScan.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pbScan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pbScan.BorderRadius = 8
        Me.pbScan.BufferColor = System.Drawing.Color.Empty
        Me.pbScan.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pbScan.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pbScan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pbScan.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pbScan.Location = New System.Drawing.Point(285, 173)
        Me.pbScan.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbScan.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pbScan.Name = "pbScan"
        Me.pbScan.Size = New System.Drawing.Size(240, 14)
        Me.pbScan.Striped = True
        Me.pbScan.TabIndex = 15
        Me.pbScan.TextColorOnBar = System.Drawing.Color.White
        Me.pbScan.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pbScan.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pbScan.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pbScan.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbScan.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.pbScan.Value = 64.0!
        '
        'lblPct
        '
        Me.lblPct.AnimationColor = System.Drawing.Color.Empty
        Me.lblPct.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPct.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPct.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPct.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPct.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblPct.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lblPct.GlowColor = System.Drawing.Color.Empty
        Me.lblPct.HighlightColor = System.Drawing.Color.Empty
        Me.lblPct.LineColor = System.Drawing.Color.Empty
        Me.lblPct.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPct.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPct.Location = New System.Drawing.Point(533, 168)
        Me.lblPct.Name = "lblPct"
        Me.lblPct.OutlineColor = System.Drawing.Color.Empty
        Me.lblPct.ShadowColor = System.Drawing.Color.Empty
        Me.lblPct.Size = New System.Drawing.Size(86, 24)
        Me.lblPct.TabIndex = 16
        Me.lblPct.Text = "64 %"
        Me.lblPct.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblPct.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPct.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPct.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPct.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPct.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pOpen
        '
        Me.pOpen.AnimationColor = System.Drawing.Color.Empty
        Me.pOpen.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.pOpen.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pOpen.BorderRadius = 13
        Me.pOpen.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pOpen.DisabledForeColor = System.Drawing.Color.Empty
        Me.pOpen.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pOpen.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.pOpen.GlowColor = System.Drawing.Color.Empty
        Me.pOpen.HighlightColor = System.Drawing.Color.Empty
        Me.pOpen.LineColor = System.Drawing.Color.Empty
        Me.pOpen.LineGradientColor = System.Drawing.Color.Empty
        Me.pOpen.LinkHoverColor = System.Drawing.Color.Empty
        Me.pOpen.Location = New System.Drawing.Point(21, 215)
        Me.pOpen.Name = "pOpen"
        Me.pOpen.OutlineColor = System.Drawing.Color.Empty
        Me.pOpen.ShadowColor = System.Drawing.Color.Empty
        Me.pOpen.Size = New System.Drawing.Size(94, 23)
        Me.pOpen.TabIndex = 17
        Me.pOpen.Text = "6  open"
        Me.pOpen.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pOpen.TextGradientColor = System.Drawing.Color.Empty
        Me.pOpen.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pOpen.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pOpen.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pOpen.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pClosed
        '
        Me.pClosed.AnimationColor = System.Drawing.Color.Empty
        Me.pClosed.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.pClosed.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pClosed.BorderRadius = 13
        Me.pClosed.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pClosed.DisabledForeColor = System.Drawing.Color.Empty
        Me.pClosed.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pClosed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.pClosed.GlowColor = System.Drawing.Color.Empty
        Me.pClosed.HighlightColor = System.Drawing.Color.Empty
        Me.pClosed.LineColor = System.Drawing.Color.Empty
        Me.pClosed.LineGradientColor = System.Drawing.Color.Empty
        Me.pClosed.LinkHoverColor = System.Drawing.Color.Empty
        Me.pClosed.Location = New System.Drawing.Point(122, 215)
        Me.pClosed.Name = "pClosed"
        Me.pClosed.OutlineColor = System.Drawing.Color.Empty
        Me.pClosed.ShadowColor = System.Drawing.Color.Empty
        Me.pClosed.Size = New System.Drawing.Size(111, 23)
        Me.pClosed.TabIndex = 18
        Me.pClosed.Text = "1,012  closed"
        Me.pClosed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pClosed.TextGradientColor = System.Drawing.Color.Empty
        Me.pClosed.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pClosed.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pClosed.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pClosed.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pFilt
        '
        Me.pFilt.AnimationColor = System.Drawing.Color.Empty
        Me.pFilt.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(27, Byte), Integer))
        Me.pFilt.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pFilt.BorderRadius = 13
        Me.pFilt.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pFilt.DisabledForeColor = System.Drawing.Color.Empty
        Me.pFilt.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pFilt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pFilt.GlowColor = System.Drawing.Color.Empty
        Me.pFilt.HighlightColor = System.Drawing.Color.Empty
        Me.pFilt.LineColor = System.Drawing.Color.Empty
        Me.pFilt.LineGradientColor = System.Drawing.Color.Empty
        Me.pFilt.LinkHoverColor = System.Drawing.Color.Empty
        Me.pFilt.Location = New System.Drawing.Point(240, 215)
        Me.pFilt.Name = "pFilt"
        Me.pFilt.OutlineColor = System.Drawing.Color.Empty
        Me.pFilt.ShadowColor = System.Drawing.Color.Empty
        Me.pFilt.Size = New System.Drawing.Size(103, 23)
        Me.pFilt.TabIndex = 19
        Me.pFilt.Text = "6  filtered"
        Me.pFilt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pFilt.TextGradientColor = System.Drawing.Color.Empty
        Me.pFilt.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pFilt.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pFilt.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pFilt.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lnkEx0
        '
        Me.lnkEx0.BackColor = System.Drawing.Color.Transparent
        Me.lnkEx0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lnkEx0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lnkEx0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lnkEx0.LinkColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.lnkEx0.LinkDisabledColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.lnkEx0.LinkHoverColor = System.Drawing.Color.White
        Me.lnkEx0.LinkVisitedColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.lnkEx0.Location = New System.Drawing.Point(463, 217)
        Me.lnkEx0.Name = "lnkEx0"
        Me.lnkEx0.Size = New System.Drawing.Size(77, 21)
        Me.lnkEx0.TabIndex = 20
        Me.lnkEx0.Text = "Export CSV"
        Me.lnkEx0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lnkEx0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lnkEx0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lnkEx0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lnkEx0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lnkEx1
        '
        Me.lnkEx1.BackColor = System.Drawing.Color.Transparent
        Me.lnkEx1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lnkEx1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lnkEx1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lnkEx1.LinkColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.lnkEx1.LinkDisabledColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.lnkEx1.LinkHoverColor = System.Drawing.Color.White
        Me.lnkEx1.LinkVisitedColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.lnkEx1.Location = New System.Drawing.Point(542, 217)
        Me.lnkEx1.Name = "lnkEx1"
        Me.lnkEx1.Size = New System.Drawing.Size(77, 21)
        Me.lnkEx1.TabIndex = 21
        Me.lnkEx1.Text = "Copy results"
        Me.lnkEx1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lnkEx1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lnkEx1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lnkEx1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lnkEx1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepScan
        '
        Me.sepScan.BackColor = System.Drawing.Color.Transparent
        Me.sepScan.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepScan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepScan.HoverColor = System.Drawing.Color.Empty
        Me.sepScan.LineColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(98, Byte), Integer))
        Me.sepScan.Location = New System.Drawing.Point(19, 248)
        Me.sepScan.Name = "sepScan"
        Me.sepScan.OrnamentColor = System.Drawing.Color.Empty
        Me.sepScan.Size = New System.Drawing.Size(600, 9)
        Me.sepScan.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepScan.TabIndex = 22
        Me.sepScan.TabStop = False
        Me.sepScan.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepScan.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepScan.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepScan.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hd0
        '
        Me.hd0.AnimationColor = System.Drawing.Color.Empty
        Me.hd0.BackGradientColor = System.Drawing.Color.Empty
        Me.hd0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.hd0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hd0.DisabledForeColor = System.Drawing.Color.Empty
        Me.hd0.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.hd0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.hd0.GlowColor = System.Drawing.Color.Empty
        Me.hd0.HighlightColor = System.Drawing.Color.Empty
        Me.hd0.LineColor = System.Drawing.Color.Empty
        Me.hd0.LineGradientColor = System.Drawing.Color.Empty
        Me.hd0.LinkHoverColor = System.Drawing.Color.Empty
        Me.hd0.Location = New System.Drawing.Point(26, 257)
        Me.hd0.Name = "hd0"
        Me.hd0.OutlineColor = System.Drawing.Color.Empty
        Me.hd0.ShadowColor = System.Drawing.Color.Empty
        Me.hd0.Size = New System.Drawing.Size(60, 16)
        Me.hd0.TabIndex = 23
        Me.hd0.Text = "PORT"
        Me.hd0.TextGradientColor = System.Drawing.Color.Empty
        Me.hd0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hd0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hd0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hd0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hd1
        '
        Me.hd1.AnimationColor = System.Drawing.Color.Empty
        Me.hd1.BackGradientColor = System.Drawing.Color.Empty
        Me.hd1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.hd1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hd1.DisabledForeColor = System.Drawing.Color.Empty
        Me.hd1.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.hd1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.hd1.GlowColor = System.Drawing.Color.Empty
        Me.hd1.HighlightColor = System.Drawing.Color.Empty
        Me.hd1.LineColor = System.Drawing.Color.Empty
        Me.hd1.LineGradientColor = System.Drawing.Color.Empty
        Me.hd1.LinkHoverColor = System.Drawing.Color.Empty
        Me.hd1.Location = New System.Drawing.Point(99, 257)
        Me.hd1.Name = "hd1"
        Me.hd1.OutlineColor = System.Drawing.Color.Empty
        Me.hd1.ShadowColor = System.Drawing.Color.Empty
        Me.hd1.Size = New System.Drawing.Size(77, 16)
        Me.hd1.TabIndex = 24
        Me.hd1.Text = "STATE"
        Me.hd1.TextGradientColor = System.Drawing.Color.Empty
        Me.hd1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hd1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hd1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hd1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hd2
        '
        Me.hd2.AnimationColor = System.Drawing.Color.Empty
        Me.hd2.BackGradientColor = System.Drawing.Color.Empty
        Me.hd2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.hd2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hd2.DisabledForeColor = System.Drawing.Color.Empty
        Me.hd2.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.hd2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.hd2.GlowColor = System.Drawing.Color.Empty
        Me.hd2.HighlightColor = System.Drawing.Color.Empty
        Me.hd2.LineColor = System.Drawing.Color.Empty
        Me.hd2.LineGradientColor = System.Drawing.Color.Empty
        Me.hd2.LinkHoverColor = System.Drawing.Color.Empty
        Me.hd2.Location = New System.Drawing.Point(194, 257)
        Me.hd2.Name = "hd2"
        Me.hd2.OutlineColor = System.Drawing.Color.Empty
        Me.hd2.ShadowColor = System.Drawing.Color.Empty
        Me.hd2.Size = New System.Drawing.Size(137, 16)
        Me.hd2.TabIndex = 25
        Me.hd2.Text = "SERVICE"
        Me.hd2.TextGradientColor = System.Drawing.Color.Empty
        Me.hd2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hd2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hd2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hd2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hd3
        '
        Me.hd3.AnimationColor = System.Drawing.Color.Empty
        Me.hd3.BackGradientColor = System.Drawing.Color.Empty
        Me.hd3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.hd3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hd3.DisabledForeColor = System.Drawing.Color.Empty
        Me.hd3.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.hd3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.hd3.GlowColor = System.Drawing.Color.Empty
        Me.hd3.HighlightColor = System.Drawing.Color.Empty
        Me.hd3.LineColor = System.Drawing.Color.Empty
        Me.hd3.LineGradientColor = System.Drawing.Color.Empty
        Me.hd3.LinkHoverColor = System.Drawing.Color.Empty
        Me.hd3.Location = New System.Drawing.Point(339, 257)
        Me.hd3.Name = "hd3"
        Me.hd3.OutlineColor = System.Drawing.Color.Empty
        Me.hd3.ShadowColor = System.Drawing.Color.Empty
        Me.hd3.Size = New System.Drawing.Size(77, 16)
        Me.hd3.TabIndex = 26
        Me.hd3.Text = "PROTOCOL"
        Me.hd3.TextGradientColor = System.Drawing.Color.Empty
        Me.hd3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hd3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hd3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hd3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hd4
        '
        Me.hd4.AnimationColor = System.Drawing.Color.Empty
        Me.hd4.BackGradientColor = System.Drawing.Color.Empty
        Me.hd4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.hd4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hd4.DisabledForeColor = System.Drawing.Color.Empty
        Me.hd4.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.hd4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.hd4.GlowColor = System.Drawing.Color.Empty
        Me.hd4.HighlightColor = System.Drawing.Color.Empty
        Me.hd4.LineColor = System.Drawing.Color.Empty
        Me.hd4.LineGradientColor = System.Drawing.Color.Empty
        Me.hd4.LinkHoverColor = System.Drawing.Color.Empty
        Me.hd4.Location = New System.Drawing.Point(429, 257)
        Me.hd4.Name = "hd4"
        Me.hd4.OutlineColor = System.Drawing.Color.Empty
        Me.hd4.ShadowColor = System.Drawing.Color.Empty
        Me.hd4.Size = New System.Drawing.Size(69, 16)
        Me.hd4.TabIndex = 27
        Me.hd4.Text = "LATENCY"
        Me.hd4.TextGradientColor = System.Drawing.Color.Empty
        Me.hd4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hd4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hd4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hd4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hd5
        '
        Me.hd5.AnimationColor = System.Drawing.Color.Empty
        Me.hd5.BackGradientColor = System.Drawing.Color.Empty
        Me.hd5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.hd5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hd5.DisabledForeColor = System.Drawing.Color.Empty
        Me.hd5.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.hd5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.hd5.GlowColor = System.Drawing.Color.Empty
        Me.hd5.HighlightColor = System.Drawing.Color.Empty
        Me.hd5.LineColor = System.Drawing.Color.Empty
        Me.hd5.LineGradientColor = System.Drawing.Color.Empty
        Me.hd5.LinkHoverColor = System.Drawing.Color.Empty
        Me.hd5.Location = New System.Drawing.Point(511, 257)
        Me.hd5.Name = "hd5"
        Me.hd5.OutlineColor = System.Drawing.Color.Empty
        Me.hd5.ShadowColor = System.Drawing.Color.Empty
        Me.hd5.Size = New System.Drawing.Size(103, 16)
        Me.hd5.TabIndex = 28
        Me.hd5.Text = "BANNER"
        Me.hd5.TextGradientColor = System.Drawing.Color.Empty
        Me.hd5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hd5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hd5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hd5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rw0
        '
        Me.rw0.BackColor = System.Drawing.Color.Transparent
        Me.rw0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rw0.BorderGradientColor = System.Drawing.Color.Empty
        Me.rw0.BorderRadius = 12
        Me.rw0.BorderThickness = 0
        Me.rw0.Controls.Add(Me.pt0)
        Me.rw0.Controls.Add(Me.st0)
        Me.rw0.Controls.Add(Me.sv0)
        Me.rw0.Controls.Add(Me.pr0)
        Me.rw0.Controls.Add(Me.lt0)
        Me.rw0.Controls.Add(Me.bn0)
        Me.rw0.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rw0.FillGradientColor = System.Drawing.Color.Empty
        Me.rw0.HoverBorderColor = System.Drawing.Color.Empty
        Me.rw0.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.rw0.Location = New System.Drawing.Point(12, 277)
        Me.rw0.Name = "rw0"
        Me.rw0.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rw0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rw0.Size = New System.Drawing.Size(614, 38)
        Me.rw0.TabIndex = 29
        '
        'pt0
        '
        Me.pt0.AnimationColor = System.Drawing.Color.Empty
        Me.pt0.BackGradientColor = System.Drawing.Color.Empty
        Me.pt0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pt0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pt0.DisabledForeColor = System.Drawing.Color.Empty
        Me.pt0.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.pt0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pt0.GlowColor = System.Drawing.Color.Empty
        Me.pt0.HighlightColor = System.Drawing.Color.Empty
        Me.pt0.LineColor = System.Drawing.Color.Empty
        Me.pt0.LineGradientColor = System.Drawing.Color.Empty
        Me.pt0.LinkHoverColor = System.Drawing.Color.Empty
        Me.pt0.Location = New System.Drawing.Point(14, 7)
        Me.pt0.Name = "pt0"
        Me.pt0.OutlineColor = System.Drawing.Color.Empty
        Me.pt0.ShadowColor = System.Drawing.Color.Empty
        Me.pt0.Size = New System.Drawing.Size(60, 24)
        Me.pt0.TabIndex = 0
        Me.pt0.Text = "22"
        Me.pt0.TextGradientColor = System.Drawing.Color.Empty
        Me.pt0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pt0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pt0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pt0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st0
        '
        Me.st0.AnimationColor = System.Drawing.Color.Empty
        Me.st0.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.st0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.st0.BorderRadius = 11
        Me.st0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.st0.DisabledForeColor = System.Drawing.Color.Empty
        Me.st0.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.st0.GlowColor = System.Drawing.Color.Empty
        Me.st0.HighlightColor = System.Drawing.Color.Empty
        Me.st0.LineColor = System.Drawing.Color.Empty
        Me.st0.LineGradientColor = System.Drawing.Color.Empty
        Me.st0.LinkHoverColor = System.Drawing.Color.Empty
        Me.st0.Location = New System.Drawing.Point(87, 9)
        Me.st0.Name = "st0"
        Me.st0.OutlineColor = System.Drawing.Color.Empty
        Me.st0.ShadowColor = System.Drawing.Color.Empty
        Me.st0.Size = New System.Drawing.Size(69, 19)
        Me.st0.TabIndex = 1
        Me.st0.Text = "Open"
        Me.st0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.st0.TextGradientColor = System.Drawing.Color.Empty
        Me.st0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.st0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.st0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.st0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sv0
        '
        Me.sv0.AnimationColor = System.Drawing.Color.Empty
        Me.sv0.BackGradientColor = System.Drawing.Color.Empty
        Me.sv0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sv0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sv0.DisabledForeColor = System.Drawing.Color.Empty
        Me.sv0.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.sv0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.sv0.GlowColor = System.Drawing.Color.Empty
        Me.sv0.HighlightColor = System.Drawing.Color.Empty
        Me.sv0.LineColor = System.Drawing.Color.Empty
        Me.sv0.LineGradientColor = System.Drawing.Color.Empty
        Me.sv0.LinkHoverColor = System.Drawing.Color.Empty
        Me.sv0.Location = New System.Drawing.Point(182, 7)
        Me.sv0.Name = "sv0"
        Me.sv0.OutlineColor = System.Drawing.Color.Empty
        Me.sv0.ShadowColor = System.Drawing.Color.Empty
        Me.sv0.Size = New System.Drawing.Size(137, 24)
        Me.sv0.TabIndex = 2
        Me.sv0.Text = "SSH"
        Me.sv0.TextGradientColor = System.Drawing.Color.Empty
        Me.sv0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sv0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sv0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sv0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pr0
        '
        Me.pr0.AnimationColor = System.Drawing.Color.Empty
        Me.pr0.BackGradientColor = System.Drawing.Color.Empty
        Me.pr0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pr0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pr0.DisabledForeColor = System.Drawing.Color.Empty
        Me.pr0.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pr0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.pr0.GlowColor = System.Drawing.Color.Empty
        Me.pr0.HighlightColor = System.Drawing.Color.Empty
        Me.pr0.LineColor = System.Drawing.Color.Empty
        Me.pr0.LineGradientColor = System.Drawing.Color.Empty
        Me.pr0.LinkHoverColor = System.Drawing.Color.Empty
        Me.pr0.Location = New System.Drawing.Point(327, 7)
        Me.pr0.Name = "pr0"
        Me.pr0.OutlineColor = System.Drawing.Color.Empty
        Me.pr0.ShadowColor = System.Drawing.Color.Empty
        Me.pr0.Size = New System.Drawing.Size(77, 24)
        Me.pr0.TabIndex = 3
        Me.pr0.Text = "TCP"
        Me.pr0.TextGradientColor = System.Drawing.Color.Empty
        Me.pr0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pr0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pr0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pr0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lt0
        '
        Me.lt0.AnimationColor = System.Drawing.Color.Empty
        Me.lt0.BackGradientColor = System.Drawing.Color.Empty
        Me.lt0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lt0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lt0.DisabledForeColor = System.Drawing.Color.Empty
        Me.lt0.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lt0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lt0.GlowColor = System.Drawing.Color.Empty
        Me.lt0.HighlightColor = System.Drawing.Color.Empty
        Me.lt0.LineColor = System.Drawing.Color.Empty
        Me.lt0.LineGradientColor = System.Drawing.Color.Empty
        Me.lt0.LinkHoverColor = System.Drawing.Color.Empty
        Me.lt0.Location = New System.Drawing.Point(417, 7)
        Me.lt0.Name = "lt0"
        Me.lt0.OutlineColor = System.Drawing.Color.Empty
        Me.lt0.ShadowColor = System.Drawing.Color.Empty
        Me.lt0.Size = New System.Drawing.Size(69, 24)
        Me.lt0.TabIndex = 4
        Me.lt0.Text = "1.2 ms"
        Me.lt0.TextGradientColor = System.Drawing.Color.Empty
        Me.lt0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lt0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lt0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lt0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bn0
        '
        Me.bn0.AnimationColor = System.Drawing.Color.Empty
        Me.bn0.BackGradientColor = System.Drawing.Color.Empty
        Me.bn0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.bn0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.bn0.DisabledForeColor = System.Drawing.Color.Empty
        Me.bn0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.bn0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.bn0.GlowColor = System.Drawing.Color.Empty
        Me.bn0.HighlightColor = System.Drawing.Color.Empty
        Me.bn0.LineColor = System.Drawing.Color.Empty
        Me.bn0.LineGradientColor = System.Drawing.Color.Empty
        Me.bn0.LinkHoverColor = System.Drawing.Color.Empty
        Me.bn0.Location = New System.Drawing.Point(499, 7)
        Me.bn0.Name = "bn0"
        Me.bn0.OutlineColor = System.Drawing.Color.Empty
        Me.bn0.ShadowColor = System.Drawing.Color.Empty
        Me.bn0.Size = New System.Drawing.Size(110, 24)
        Me.bn0.TabIndex = 5
        Me.bn0.Text = "OpenSSH 8.9"
        Me.bn0.TextGradientColor = System.Drawing.Color.Empty
        Me.bn0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.bn0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.bn0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.bn0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rw1
        '
        Me.rw1.BackColor = System.Drawing.Color.Transparent
        Me.rw1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rw1.BorderGradientColor = System.Drawing.Color.Empty
        Me.rw1.BorderRadius = 12
        Me.rw1.BorderThickness = 0
        Me.rw1.Controls.Add(Me.pt1)
        Me.rw1.Controls.Add(Me.st1)
        Me.rw1.Controls.Add(Me.sv1)
        Me.rw1.Controls.Add(Me.pr1)
        Me.rw1.Controls.Add(Me.lt1)
        Me.rw1.Controls.Add(Me.bn1)
        Me.rw1.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rw1.FillGradientColor = System.Drawing.Color.Empty
        Me.rw1.HoverBorderColor = System.Drawing.Color.Empty
        Me.rw1.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.rw1.Location = New System.Drawing.Point(12, 321)
        Me.rw1.Name = "rw1"
        Me.rw1.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rw1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rw1.Size = New System.Drawing.Size(614, 38)
        Me.rw1.TabIndex = 30
        '
        'pt1
        '
        Me.pt1.AnimationColor = System.Drawing.Color.Empty
        Me.pt1.BackGradientColor = System.Drawing.Color.Empty
        Me.pt1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pt1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pt1.DisabledForeColor = System.Drawing.Color.Empty
        Me.pt1.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.pt1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pt1.GlowColor = System.Drawing.Color.Empty
        Me.pt1.HighlightColor = System.Drawing.Color.Empty
        Me.pt1.LineColor = System.Drawing.Color.Empty
        Me.pt1.LineGradientColor = System.Drawing.Color.Empty
        Me.pt1.LinkHoverColor = System.Drawing.Color.Empty
        Me.pt1.Location = New System.Drawing.Point(14, 7)
        Me.pt1.Name = "pt1"
        Me.pt1.OutlineColor = System.Drawing.Color.Empty
        Me.pt1.ShadowColor = System.Drawing.Color.Empty
        Me.pt1.Size = New System.Drawing.Size(60, 24)
        Me.pt1.TabIndex = 0
        Me.pt1.Text = "53"
        Me.pt1.TextGradientColor = System.Drawing.Color.Empty
        Me.pt1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pt1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pt1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pt1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st1
        '
        Me.st1.AnimationColor = System.Drawing.Color.Empty
        Me.st1.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.st1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.st1.BorderRadius = 11
        Me.st1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.st1.DisabledForeColor = System.Drawing.Color.Empty
        Me.st1.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.st1.GlowColor = System.Drawing.Color.Empty
        Me.st1.HighlightColor = System.Drawing.Color.Empty
        Me.st1.LineColor = System.Drawing.Color.Empty
        Me.st1.LineGradientColor = System.Drawing.Color.Empty
        Me.st1.LinkHoverColor = System.Drawing.Color.Empty
        Me.st1.Location = New System.Drawing.Point(87, 9)
        Me.st1.Name = "st1"
        Me.st1.OutlineColor = System.Drawing.Color.Empty
        Me.st1.ShadowColor = System.Drawing.Color.Empty
        Me.st1.Size = New System.Drawing.Size(69, 19)
        Me.st1.TabIndex = 1
        Me.st1.Text = "Open"
        Me.st1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.st1.TextGradientColor = System.Drawing.Color.Empty
        Me.st1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.st1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.st1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.st1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sv1
        '
        Me.sv1.AnimationColor = System.Drawing.Color.Empty
        Me.sv1.BackGradientColor = System.Drawing.Color.Empty
        Me.sv1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sv1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sv1.DisabledForeColor = System.Drawing.Color.Empty
        Me.sv1.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.sv1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.sv1.GlowColor = System.Drawing.Color.Empty
        Me.sv1.HighlightColor = System.Drawing.Color.Empty
        Me.sv1.LineColor = System.Drawing.Color.Empty
        Me.sv1.LineGradientColor = System.Drawing.Color.Empty
        Me.sv1.LinkHoverColor = System.Drawing.Color.Empty
        Me.sv1.Location = New System.Drawing.Point(182, 7)
        Me.sv1.Name = "sv1"
        Me.sv1.OutlineColor = System.Drawing.Color.Empty
        Me.sv1.ShadowColor = System.Drawing.Color.Empty
        Me.sv1.Size = New System.Drawing.Size(137, 24)
        Me.sv1.TabIndex = 2
        Me.sv1.Text = "DNS"
        Me.sv1.TextGradientColor = System.Drawing.Color.Empty
        Me.sv1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sv1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sv1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sv1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pr1
        '
        Me.pr1.AnimationColor = System.Drawing.Color.Empty
        Me.pr1.BackGradientColor = System.Drawing.Color.Empty
        Me.pr1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pr1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pr1.DisabledForeColor = System.Drawing.Color.Empty
        Me.pr1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pr1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.pr1.GlowColor = System.Drawing.Color.Empty
        Me.pr1.HighlightColor = System.Drawing.Color.Empty
        Me.pr1.LineColor = System.Drawing.Color.Empty
        Me.pr1.LineGradientColor = System.Drawing.Color.Empty
        Me.pr1.LinkHoverColor = System.Drawing.Color.Empty
        Me.pr1.Location = New System.Drawing.Point(327, 7)
        Me.pr1.Name = "pr1"
        Me.pr1.OutlineColor = System.Drawing.Color.Empty
        Me.pr1.ShadowColor = System.Drawing.Color.Empty
        Me.pr1.Size = New System.Drawing.Size(77, 24)
        Me.pr1.TabIndex = 3
        Me.pr1.Text = "UDP"
        Me.pr1.TextGradientColor = System.Drawing.Color.Empty
        Me.pr1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pr1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pr1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pr1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lt1
        '
        Me.lt1.AnimationColor = System.Drawing.Color.Empty
        Me.lt1.BackGradientColor = System.Drawing.Color.Empty
        Me.lt1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lt1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lt1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lt1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lt1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lt1.GlowColor = System.Drawing.Color.Empty
        Me.lt1.HighlightColor = System.Drawing.Color.Empty
        Me.lt1.LineColor = System.Drawing.Color.Empty
        Me.lt1.LineGradientColor = System.Drawing.Color.Empty
        Me.lt1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lt1.Location = New System.Drawing.Point(417, 7)
        Me.lt1.Name = "lt1"
        Me.lt1.OutlineColor = System.Drawing.Color.Empty
        Me.lt1.ShadowColor = System.Drawing.Color.Empty
        Me.lt1.Size = New System.Drawing.Size(69, 24)
        Me.lt1.TabIndex = 4
        Me.lt1.Text = "0.9 ms"
        Me.lt1.TextGradientColor = System.Drawing.Color.Empty
        Me.lt1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lt1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lt1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lt1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bn1
        '
        Me.bn1.AnimationColor = System.Drawing.Color.Empty
        Me.bn1.BackGradientColor = System.Drawing.Color.Empty
        Me.bn1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.bn1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.bn1.DisabledForeColor = System.Drawing.Color.Empty
        Me.bn1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.bn1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.bn1.GlowColor = System.Drawing.Color.Empty
        Me.bn1.HighlightColor = System.Drawing.Color.Empty
        Me.bn1.LineColor = System.Drawing.Color.Empty
        Me.bn1.LineGradientColor = System.Drawing.Color.Empty
        Me.bn1.LinkHoverColor = System.Drawing.Color.Empty
        Me.bn1.Location = New System.Drawing.Point(499, 7)
        Me.bn1.Name = "bn1"
        Me.bn1.OutlineColor = System.Drawing.Color.Empty
        Me.bn1.ShadowColor = System.Drawing.Color.Empty
        Me.bn1.Size = New System.Drawing.Size(110, 24)
        Me.bn1.TabIndex = 5
        Me.bn1.Text = "dnsmasq 2.89"
        Me.bn1.TextGradientColor = System.Drawing.Color.Empty
        Me.bn1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.bn1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.bn1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.bn1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rw2
        '
        Me.rw2.BackColor = System.Drawing.Color.Transparent
        Me.rw2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.rw2.BorderGradientColor = System.Drawing.Color.Empty
        Me.rw2.BorderRadius = 12
        Me.rw2.Controls.Add(Me.pt2)
        Me.rw2.Controls.Add(Me.st2)
        Me.rw2.Controls.Add(Me.sv2)
        Me.rw2.Controls.Add(Me.pr2)
        Me.rw2.Controls.Add(Me.lt2)
        Me.rw2.Controls.Add(Me.bn2)
        Me.rw2.FillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.rw2.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.rw2.GradientAngle = 30.0!
        Me.rw2.HoverBorderColor = System.Drawing.Color.Empty
        Me.rw2.HoverFillColor = System.Drawing.Color.Empty
        Me.rw2.Location = New System.Drawing.Point(12, 364)
        Me.rw2.Name = "rw2"
        Me.rw2.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rw2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rw2.Size = New System.Drawing.Size(614, 38)
        Me.rw2.TabIndex = 31
        '
        'pt2
        '
        Me.pt2.AnimationColor = System.Drawing.Color.Empty
        Me.pt2.BackGradientColor = System.Drawing.Color.Empty
        Me.pt2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pt2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pt2.DisabledForeColor = System.Drawing.Color.Empty
        Me.pt2.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.pt2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pt2.GlowColor = System.Drawing.Color.Empty
        Me.pt2.HighlightColor = System.Drawing.Color.Empty
        Me.pt2.LineColor = System.Drawing.Color.Empty
        Me.pt2.LineGradientColor = System.Drawing.Color.Empty
        Me.pt2.LinkHoverColor = System.Drawing.Color.Empty
        Me.pt2.Location = New System.Drawing.Point(14, 7)
        Me.pt2.Name = "pt2"
        Me.pt2.OutlineColor = System.Drawing.Color.Empty
        Me.pt2.ShadowColor = System.Drawing.Color.Empty
        Me.pt2.Size = New System.Drawing.Size(60, 24)
        Me.pt2.TabIndex = 0
        Me.pt2.Text = "80"
        Me.pt2.TextGradientColor = System.Drawing.Color.Empty
        Me.pt2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pt2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pt2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pt2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st2
        '
        Me.st2.AnimationColor = System.Drawing.Color.Empty
        Me.st2.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.st2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.st2.BorderRadius = 11
        Me.st2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.st2.DisabledForeColor = System.Drawing.Color.Empty
        Me.st2.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.st2.GlowColor = System.Drawing.Color.Empty
        Me.st2.HighlightColor = System.Drawing.Color.Empty
        Me.st2.LineColor = System.Drawing.Color.Empty
        Me.st2.LineGradientColor = System.Drawing.Color.Empty
        Me.st2.LinkHoverColor = System.Drawing.Color.Empty
        Me.st2.Location = New System.Drawing.Point(87, 9)
        Me.st2.Name = "st2"
        Me.st2.OutlineColor = System.Drawing.Color.Empty
        Me.st2.ShadowColor = System.Drawing.Color.Empty
        Me.st2.Size = New System.Drawing.Size(69, 19)
        Me.st2.TabIndex = 1
        Me.st2.Text = "Open"
        Me.st2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.st2.TextGradientColor = System.Drawing.Color.Empty
        Me.st2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.st2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.st2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.st2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sv2
        '
        Me.sv2.AnimationColor = System.Drawing.Color.Empty
        Me.sv2.BackGradientColor = System.Drawing.Color.Empty
        Me.sv2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sv2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sv2.DisabledForeColor = System.Drawing.Color.Empty
        Me.sv2.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.sv2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.sv2.GlowColor = System.Drawing.Color.Empty
        Me.sv2.HighlightColor = System.Drawing.Color.Empty
        Me.sv2.LineColor = System.Drawing.Color.Empty
        Me.sv2.LineGradientColor = System.Drawing.Color.Empty
        Me.sv2.LinkHoverColor = System.Drawing.Color.Empty
        Me.sv2.Location = New System.Drawing.Point(182, 7)
        Me.sv2.Name = "sv2"
        Me.sv2.OutlineColor = System.Drawing.Color.Empty
        Me.sv2.ShadowColor = System.Drawing.Color.Empty
        Me.sv2.Size = New System.Drawing.Size(137, 24)
        Me.sv2.TabIndex = 2
        Me.sv2.Text = "HTTP"
        Me.sv2.TextGradientColor = System.Drawing.Color.Empty
        Me.sv2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sv2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sv2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sv2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pr2
        '
        Me.pr2.AnimationColor = System.Drawing.Color.Empty
        Me.pr2.BackGradientColor = System.Drawing.Color.Empty
        Me.pr2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pr2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pr2.DisabledForeColor = System.Drawing.Color.Empty
        Me.pr2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pr2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.pr2.GlowColor = System.Drawing.Color.Empty
        Me.pr2.HighlightColor = System.Drawing.Color.Empty
        Me.pr2.LineColor = System.Drawing.Color.Empty
        Me.pr2.LineGradientColor = System.Drawing.Color.Empty
        Me.pr2.LinkHoverColor = System.Drawing.Color.Empty
        Me.pr2.Location = New System.Drawing.Point(327, 7)
        Me.pr2.Name = "pr2"
        Me.pr2.OutlineColor = System.Drawing.Color.Empty
        Me.pr2.ShadowColor = System.Drawing.Color.Empty
        Me.pr2.Size = New System.Drawing.Size(77, 24)
        Me.pr2.TabIndex = 3
        Me.pr2.Text = "TCP"
        Me.pr2.TextGradientColor = System.Drawing.Color.Empty
        Me.pr2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pr2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pr2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pr2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lt2
        '
        Me.lt2.AnimationColor = System.Drawing.Color.Empty
        Me.lt2.BackGradientColor = System.Drawing.Color.Empty
        Me.lt2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lt2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lt2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lt2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lt2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lt2.GlowColor = System.Drawing.Color.Empty
        Me.lt2.HighlightColor = System.Drawing.Color.Empty
        Me.lt2.LineColor = System.Drawing.Color.Empty
        Me.lt2.LineGradientColor = System.Drawing.Color.Empty
        Me.lt2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lt2.Location = New System.Drawing.Point(417, 7)
        Me.lt2.Name = "lt2"
        Me.lt2.OutlineColor = System.Drawing.Color.Empty
        Me.lt2.ShadowColor = System.Drawing.Color.Empty
        Me.lt2.Size = New System.Drawing.Size(69, 24)
        Me.lt2.TabIndex = 4
        Me.lt2.Text = "1.4 ms"
        Me.lt2.TextGradientColor = System.Drawing.Color.Empty
        Me.lt2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lt2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lt2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lt2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bn2
        '
        Me.bn2.AnimationColor = System.Drawing.Color.Empty
        Me.bn2.BackGradientColor = System.Drawing.Color.Empty
        Me.bn2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.bn2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.bn2.DisabledForeColor = System.Drawing.Color.Empty
        Me.bn2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.bn2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.bn2.GlowColor = System.Drawing.Color.Empty
        Me.bn2.HighlightColor = System.Drawing.Color.Empty
        Me.bn2.LineColor = System.Drawing.Color.Empty
        Me.bn2.LineGradientColor = System.Drawing.Color.Empty
        Me.bn2.LinkHoverColor = System.Drawing.Color.Empty
        Me.bn2.Location = New System.Drawing.Point(499, 7)
        Me.bn2.Name = "bn2"
        Me.bn2.OutlineColor = System.Drawing.Color.Empty
        Me.bn2.ShadowColor = System.Drawing.Color.Empty
        Me.bn2.Size = New System.Drawing.Size(110, 24)
        Me.bn2.TabIndex = 5
        Me.bn2.Text = "nginx 1.24"
        Me.bn2.TextGradientColor = System.Drawing.Color.Empty
        Me.bn2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.bn2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.bn2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.bn2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rw3
        '
        Me.rw3.BackColor = System.Drawing.Color.Transparent
        Me.rw3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rw3.BorderGradientColor = System.Drawing.Color.Empty
        Me.rw3.BorderRadius = 12
        Me.rw3.BorderThickness = 0
        Me.rw3.Controls.Add(Me.pt3)
        Me.rw3.Controls.Add(Me.st3)
        Me.rw3.Controls.Add(Me.sv3)
        Me.rw3.Controls.Add(Me.pr3)
        Me.rw3.Controls.Add(Me.lt3)
        Me.rw3.Controls.Add(Me.bn3)
        Me.rw3.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rw3.FillGradientColor = System.Drawing.Color.Empty
        Me.rw3.HoverBorderColor = System.Drawing.Color.Empty
        Me.rw3.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.rw3.Location = New System.Drawing.Point(12, 407)
        Me.rw3.Name = "rw3"
        Me.rw3.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rw3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rw3.Size = New System.Drawing.Size(614, 38)
        Me.rw3.TabIndex = 32
        '
        'pt3
        '
        Me.pt3.AnimationColor = System.Drawing.Color.Empty
        Me.pt3.BackGradientColor = System.Drawing.Color.Empty
        Me.pt3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pt3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pt3.DisabledForeColor = System.Drawing.Color.Empty
        Me.pt3.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.pt3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pt3.GlowColor = System.Drawing.Color.Empty
        Me.pt3.HighlightColor = System.Drawing.Color.Empty
        Me.pt3.LineColor = System.Drawing.Color.Empty
        Me.pt3.LineGradientColor = System.Drawing.Color.Empty
        Me.pt3.LinkHoverColor = System.Drawing.Color.Empty
        Me.pt3.Location = New System.Drawing.Point(14, 7)
        Me.pt3.Name = "pt3"
        Me.pt3.OutlineColor = System.Drawing.Color.Empty
        Me.pt3.ShadowColor = System.Drawing.Color.Empty
        Me.pt3.Size = New System.Drawing.Size(60, 24)
        Me.pt3.TabIndex = 0
        Me.pt3.Text = "443"
        Me.pt3.TextGradientColor = System.Drawing.Color.Empty
        Me.pt3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pt3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pt3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pt3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st3
        '
        Me.st3.AnimationColor = System.Drawing.Color.Empty
        Me.st3.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.st3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.st3.BorderRadius = 11
        Me.st3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.st3.DisabledForeColor = System.Drawing.Color.Empty
        Me.st3.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.st3.GlowColor = System.Drawing.Color.Empty
        Me.st3.HighlightColor = System.Drawing.Color.Empty
        Me.st3.LineColor = System.Drawing.Color.Empty
        Me.st3.LineGradientColor = System.Drawing.Color.Empty
        Me.st3.LinkHoverColor = System.Drawing.Color.Empty
        Me.st3.Location = New System.Drawing.Point(87, 9)
        Me.st3.Name = "st3"
        Me.st3.OutlineColor = System.Drawing.Color.Empty
        Me.st3.ShadowColor = System.Drawing.Color.Empty
        Me.st3.Size = New System.Drawing.Size(69, 19)
        Me.st3.TabIndex = 1
        Me.st3.Text = "Open"
        Me.st3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.st3.TextGradientColor = System.Drawing.Color.Empty
        Me.st3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.st3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.st3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.st3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sv3
        '
        Me.sv3.AnimationColor = System.Drawing.Color.Empty
        Me.sv3.BackGradientColor = System.Drawing.Color.Empty
        Me.sv3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sv3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sv3.DisabledForeColor = System.Drawing.Color.Empty
        Me.sv3.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.sv3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.sv3.GlowColor = System.Drawing.Color.Empty
        Me.sv3.HighlightColor = System.Drawing.Color.Empty
        Me.sv3.LineColor = System.Drawing.Color.Empty
        Me.sv3.LineGradientColor = System.Drawing.Color.Empty
        Me.sv3.LinkHoverColor = System.Drawing.Color.Empty
        Me.sv3.Location = New System.Drawing.Point(182, 7)
        Me.sv3.Name = "sv3"
        Me.sv3.OutlineColor = System.Drawing.Color.Empty
        Me.sv3.ShadowColor = System.Drawing.Color.Empty
        Me.sv3.Size = New System.Drawing.Size(137, 24)
        Me.sv3.TabIndex = 2
        Me.sv3.Text = "HTTPS"
        Me.sv3.TextGradientColor = System.Drawing.Color.Empty
        Me.sv3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sv3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sv3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sv3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pr3
        '
        Me.pr3.AnimationColor = System.Drawing.Color.Empty
        Me.pr3.BackGradientColor = System.Drawing.Color.Empty
        Me.pr3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pr3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pr3.DisabledForeColor = System.Drawing.Color.Empty
        Me.pr3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pr3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.pr3.GlowColor = System.Drawing.Color.Empty
        Me.pr3.HighlightColor = System.Drawing.Color.Empty
        Me.pr3.LineColor = System.Drawing.Color.Empty
        Me.pr3.LineGradientColor = System.Drawing.Color.Empty
        Me.pr3.LinkHoverColor = System.Drawing.Color.Empty
        Me.pr3.Location = New System.Drawing.Point(327, 7)
        Me.pr3.Name = "pr3"
        Me.pr3.OutlineColor = System.Drawing.Color.Empty
        Me.pr3.ShadowColor = System.Drawing.Color.Empty
        Me.pr3.Size = New System.Drawing.Size(77, 24)
        Me.pr3.TabIndex = 3
        Me.pr3.Text = "TCP"
        Me.pr3.TextGradientColor = System.Drawing.Color.Empty
        Me.pr3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pr3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pr3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pr3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lt3
        '
        Me.lt3.AnimationColor = System.Drawing.Color.Empty
        Me.lt3.BackGradientColor = System.Drawing.Color.Empty
        Me.lt3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lt3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lt3.DisabledForeColor = System.Drawing.Color.Empty
        Me.lt3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lt3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lt3.GlowColor = System.Drawing.Color.Empty
        Me.lt3.HighlightColor = System.Drawing.Color.Empty
        Me.lt3.LineColor = System.Drawing.Color.Empty
        Me.lt3.LineGradientColor = System.Drawing.Color.Empty
        Me.lt3.LinkHoverColor = System.Drawing.Color.Empty
        Me.lt3.Location = New System.Drawing.Point(417, 7)
        Me.lt3.Name = "lt3"
        Me.lt3.OutlineColor = System.Drawing.Color.Empty
        Me.lt3.ShadowColor = System.Drawing.Color.Empty
        Me.lt3.Size = New System.Drawing.Size(69, 24)
        Me.lt3.TabIndex = 4
        Me.lt3.Text = "1.6 ms"
        Me.lt3.TextGradientColor = System.Drawing.Color.Empty
        Me.lt3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lt3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lt3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lt3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bn3
        '
        Me.bn3.AnimationColor = System.Drawing.Color.Empty
        Me.bn3.BackGradientColor = System.Drawing.Color.Empty
        Me.bn3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.bn3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.bn3.DisabledForeColor = System.Drawing.Color.Empty
        Me.bn3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.bn3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.bn3.GlowColor = System.Drawing.Color.Empty
        Me.bn3.HighlightColor = System.Drawing.Color.Empty
        Me.bn3.LineColor = System.Drawing.Color.Empty
        Me.bn3.LineGradientColor = System.Drawing.Color.Empty
        Me.bn3.LinkHoverColor = System.Drawing.Color.Empty
        Me.bn3.Location = New System.Drawing.Point(499, 7)
        Me.bn3.Name = "bn3"
        Me.bn3.OutlineColor = System.Drawing.Color.Empty
        Me.bn3.ShadowColor = System.Drawing.Color.Empty
        Me.bn3.Size = New System.Drawing.Size(110, 24)
        Me.bn3.TabIndex = 5
        Me.bn3.Text = "nginx 1.24"
        Me.bn3.TextGradientColor = System.Drawing.Color.Empty
        Me.bn3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.bn3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.bn3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.bn3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rw4
        '
        Me.rw4.BackColor = System.Drawing.Color.Transparent
        Me.rw4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rw4.BorderGradientColor = System.Drawing.Color.Empty
        Me.rw4.BorderRadius = 12
        Me.rw4.BorderThickness = 0
        Me.rw4.Controls.Add(Me.pt4)
        Me.rw4.Controls.Add(Me.st4)
        Me.rw4.Controls.Add(Me.sv4)
        Me.rw4.Controls.Add(Me.pr4)
        Me.rw4.Controls.Add(Me.lt4)
        Me.rw4.Controls.Add(Me.bn4)
        Me.rw4.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rw4.FillGradientColor = System.Drawing.Color.Empty
        Me.rw4.HoverBorderColor = System.Drawing.Color.Empty
        Me.rw4.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.rw4.Location = New System.Drawing.Point(12, 451)
        Me.rw4.Name = "rw4"
        Me.rw4.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rw4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rw4.Size = New System.Drawing.Size(614, 38)
        Me.rw4.TabIndex = 33
        '
        'pt4
        '
        Me.pt4.AnimationColor = System.Drawing.Color.Empty
        Me.pt4.BackGradientColor = System.Drawing.Color.Empty
        Me.pt4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pt4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pt4.DisabledForeColor = System.Drawing.Color.Empty
        Me.pt4.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.pt4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pt4.GlowColor = System.Drawing.Color.Empty
        Me.pt4.HighlightColor = System.Drawing.Color.Empty
        Me.pt4.LineColor = System.Drawing.Color.Empty
        Me.pt4.LineGradientColor = System.Drawing.Color.Empty
        Me.pt4.LinkHoverColor = System.Drawing.Color.Empty
        Me.pt4.Location = New System.Drawing.Point(14, 7)
        Me.pt4.Name = "pt4"
        Me.pt4.OutlineColor = System.Drawing.Color.Empty
        Me.pt4.ShadowColor = System.Drawing.Color.Empty
        Me.pt4.Size = New System.Drawing.Size(60, 24)
        Me.pt4.TabIndex = 0
        Me.pt4.Text = "445"
        Me.pt4.TextGradientColor = System.Drawing.Color.Empty
        Me.pt4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pt4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pt4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pt4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st4
        '
        Me.st4.AnimationColor = System.Drawing.Color.Empty
        Me.st4.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(27, Byte), Integer))
        Me.st4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.st4.BorderRadius = 11
        Me.st4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.st4.DisabledForeColor = System.Drawing.Color.Empty
        Me.st4.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.st4.GlowColor = System.Drawing.Color.Empty
        Me.st4.HighlightColor = System.Drawing.Color.Empty
        Me.st4.LineColor = System.Drawing.Color.Empty
        Me.st4.LineGradientColor = System.Drawing.Color.Empty
        Me.st4.LinkHoverColor = System.Drawing.Color.Empty
        Me.st4.Location = New System.Drawing.Point(87, 9)
        Me.st4.Name = "st4"
        Me.st4.OutlineColor = System.Drawing.Color.Empty
        Me.st4.ShadowColor = System.Drawing.Color.Empty
        Me.st4.Size = New System.Drawing.Size(69, 19)
        Me.st4.TabIndex = 1
        Me.st4.Text = "Filtered"
        Me.st4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.st4.TextGradientColor = System.Drawing.Color.Empty
        Me.st4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.st4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.st4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.st4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sv4
        '
        Me.sv4.AnimationColor = System.Drawing.Color.Empty
        Me.sv4.BackGradientColor = System.Drawing.Color.Empty
        Me.sv4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sv4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sv4.DisabledForeColor = System.Drawing.Color.Empty
        Me.sv4.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.sv4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.sv4.GlowColor = System.Drawing.Color.Empty
        Me.sv4.HighlightColor = System.Drawing.Color.Empty
        Me.sv4.LineColor = System.Drawing.Color.Empty
        Me.sv4.LineGradientColor = System.Drawing.Color.Empty
        Me.sv4.LinkHoverColor = System.Drawing.Color.Empty
        Me.sv4.Location = New System.Drawing.Point(182, 7)
        Me.sv4.Name = "sv4"
        Me.sv4.OutlineColor = System.Drawing.Color.Empty
        Me.sv4.ShadowColor = System.Drawing.Color.Empty
        Me.sv4.Size = New System.Drawing.Size(137, 24)
        Me.sv4.TabIndex = 2
        Me.sv4.Text = "SMB"
        Me.sv4.TextGradientColor = System.Drawing.Color.Empty
        Me.sv4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sv4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sv4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sv4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pr4
        '
        Me.pr4.AnimationColor = System.Drawing.Color.Empty
        Me.pr4.BackGradientColor = System.Drawing.Color.Empty
        Me.pr4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pr4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pr4.DisabledForeColor = System.Drawing.Color.Empty
        Me.pr4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pr4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.pr4.GlowColor = System.Drawing.Color.Empty
        Me.pr4.HighlightColor = System.Drawing.Color.Empty
        Me.pr4.LineColor = System.Drawing.Color.Empty
        Me.pr4.LineGradientColor = System.Drawing.Color.Empty
        Me.pr4.LinkHoverColor = System.Drawing.Color.Empty
        Me.pr4.Location = New System.Drawing.Point(327, 7)
        Me.pr4.Name = "pr4"
        Me.pr4.OutlineColor = System.Drawing.Color.Empty
        Me.pr4.ShadowColor = System.Drawing.Color.Empty
        Me.pr4.Size = New System.Drawing.Size(77, 24)
        Me.pr4.TabIndex = 3
        Me.pr4.Text = "TCP"
        Me.pr4.TextGradientColor = System.Drawing.Color.Empty
        Me.pr4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pr4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pr4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pr4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lt4
        '
        Me.lt4.AnimationColor = System.Drawing.Color.Empty
        Me.lt4.BackGradientColor = System.Drawing.Color.Empty
        Me.lt4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lt4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lt4.DisabledForeColor = System.Drawing.Color.Empty
        Me.lt4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lt4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lt4.GlowColor = System.Drawing.Color.Empty
        Me.lt4.HighlightColor = System.Drawing.Color.Empty
        Me.lt4.LineColor = System.Drawing.Color.Empty
        Me.lt4.LineGradientColor = System.Drawing.Color.Empty
        Me.lt4.LinkHoverColor = System.Drawing.Color.Empty
        Me.lt4.Location = New System.Drawing.Point(417, 7)
        Me.lt4.Name = "lt4"
        Me.lt4.OutlineColor = System.Drawing.Color.Empty
        Me.lt4.ShadowColor = System.Drawing.Color.Empty
        Me.lt4.Size = New System.Drawing.Size(69, 24)
        Me.lt4.TabIndex = 4
        Me.lt4.Text = "-"
        Me.lt4.TextGradientColor = System.Drawing.Color.Empty
        Me.lt4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lt4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lt4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lt4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bn4
        '
        Me.bn4.AnimationColor = System.Drawing.Color.Empty
        Me.bn4.BackGradientColor = System.Drawing.Color.Empty
        Me.bn4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.bn4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.bn4.DisabledForeColor = System.Drawing.Color.Empty
        Me.bn4.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.bn4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.bn4.GlowColor = System.Drawing.Color.Empty
        Me.bn4.HighlightColor = System.Drawing.Color.Empty
        Me.bn4.LineColor = System.Drawing.Color.Empty
        Me.bn4.LineGradientColor = System.Drawing.Color.Empty
        Me.bn4.LinkHoverColor = System.Drawing.Color.Empty
        Me.bn4.Location = New System.Drawing.Point(499, 7)
        Me.bn4.Name = "bn4"
        Me.bn4.OutlineColor = System.Drawing.Color.Empty
        Me.bn4.ShadowColor = System.Drawing.Color.Empty
        Me.bn4.Size = New System.Drawing.Size(110, 24)
        Me.bn4.TabIndex = 5
        Me.bn4.Text = "-"
        Me.bn4.TextGradientColor = System.Drawing.Color.Empty
        Me.bn4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.bn4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.bn4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.bn4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rw5
        '
        Me.rw5.BackColor = System.Drawing.Color.Transparent
        Me.rw5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rw5.BorderGradientColor = System.Drawing.Color.Empty
        Me.rw5.BorderRadius = 12
        Me.rw5.BorderThickness = 0
        Me.rw5.Controls.Add(Me.pt5)
        Me.rw5.Controls.Add(Me.st5)
        Me.rw5.Controls.Add(Me.sv5)
        Me.rw5.Controls.Add(Me.pr5)
        Me.rw5.Controls.Add(Me.lt5)
        Me.rw5.Controls.Add(Me.bn5)
        Me.rw5.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rw5.FillGradientColor = System.Drawing.Color.Empty
        Me.rw5.HoverBorderColor = System.Drawing.Color.Empty
        Me.rw5.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.rw5.Location = New System.Drawing.Point(12, 494)
        Me.rw5.Name = "rw5"
        Me.rw5.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rw5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rw5.Size = New System.Drawing.Size(614, 38)
        Me.rw5.TabIndex = 34
        '
        'pt5
        '
        Me.pt5.AnimationColor = System.Drawing.Color.Empty
        Me.pt5.BackGradientColor = System.Drawing.Color.Empty
        Me.pt5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pt5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pt5.DisabledForeColor = System.Drawing.Color.Empty
        Me.pt5.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.pt5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pt5.GlowColor = System.Drawing.Color.Empty
        Me.pt5.HighlightColor = System.Drawing.Color.Empty
        Me.pt5.LineColor = System.Drawing.Color.Empty
        Me.pt5.LineGradientColor = System.Drawing.Color.Empty
        Me.pt5.LinkHoverColor = System.Drawing.Color.Empty
        Me.pt5.Location = New System.Drawing.Point(14, 7)
        Me.pt5.Name = "pt5"
        Me.pt5.OutlineColor = System.Drawing.Color.Empty
        Me.pt5.ShadowColor = System.Drawing.Color.Empty
        Me.pt5.Size = New System.Drawing.Size(60, 24)
        Me.pt5.TabIndex = 0
        Me.pt5.Text = "3306"
        Me.pt5.TextGradientColor = System.Drawing.Color.Empty
        Me.pt5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pt5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pt5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pt5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st5
        '
        Me.st5.AnimationColor = System.Drawing.Color.Empty
        Me.st5.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.st5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.st5.BorderRadius = 11
        Me.st5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.st5.DisabledForeColor = System.Drawing.Color.Empty
        Me.st5.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.st5.GlowColor = System.Drawing.Color.Empty
        Me.st5.HighlightColor = System.Drawing.Color.Empty
        Me.st5.LineColor = System.Drawing.Color.Empty
        Me.st5.LineGradientColor = System.Drawing.Color.Empty
        Me.st5.LinkHoverColor = System.Drawing.Color.Empty
        Me.st5.Location = New System.Drawing.Point(87, 9)
        Me.st5.Name = "st5"
        Me.st5.OutlineColor = System.Drawing.Color.Empty
        Me.st5.ShadowColor = System.Drawing.Color.Empty
        Me.st5.Size = New System.Drawing.Size(69, 19)
        Me.st5.TabIndex = 1
        Me.st5.Text = "Closed"
        Me.st5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.st5.TextGradientColor = System.Drawing.Color.Empty
        Me.st5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.st5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.st5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.st5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sv5
        '
        Me.sv5.AnimationColor = System.Drawing.Color.Empty
        Me.sv5.BackGradientColor = System.Drawing.Color.Empty
        Me.sv5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sv5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sv5.DisabledForeColor = System.Drawing.Color.Empty
        Me.sv5.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.sv5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.sv5.GlowColor = System.Drawing.Color.Empty
        Me.sv5.HighlightColor = System.Drawing.Color.Empty
        Me.sv5.LineColor = System.Drawing.Color.Empty
        Me.sv5.LineGradientColor = System.Drawing.Color.Empty
        Me.sv5.LinkHoverColor = System.Drawing.Color.Empty
        Me.sv5.Location = New System.Drawing.Point(182, 7)
        Me.sv5.Name = "sv5"
        Me.sv5.OutlineColor = System.Drawing.Color.Empty
        Me.sv5.ShadowColor = System.Drawing.Color.Empty
        Me.sv5.Size = New System.Drawing.Size(137, 24)
        Me.sv5.TabIndex = 2
        Me.sv5.Text = "MySQL"
        Me.sv5.TextGradientColor = System.Drawing.Color.Empty
        Me.sv5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sv5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sv5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sv5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pr5
        '
        Me.pr5.AnimationColor = System.Drawing.Color.Empty
        Me.pr5.BackGradientColor = System.Drawing.Color.Empty
        Me.pr5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pr5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pr5.DisabledForeColor = System.Drawing.Color.Empty
        Me.pr5.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pr5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.pr5.GlowColor = System.Drawing.Color.Empty
        Me.pr5.HighlightColor = System.Drawing.Color.Empty
        Me.pr5.LineColor = System.Drawing.Color.Empty
        Me.pr5.LineGradientColor = System.Drawing.Color.Empty
        Me.pr5.LinkHoverColor = System.Drawing.Color.Empty
        Me.pr5.Location = New System.Drawing.Point(327, 7)
        Me.pr5.Name = "pr5"
        Me.pr5.OutlineColor = System.Drawing.Color.Empty
        Me.pr5.ShadowColor = System.Drawing.Color.Empty
        Me.pr5.Size = New System.Drawing.Size(77, 24)
        Me.pr5.TabIndex = 3
        Me.pr5.Text = "TCP"
        Me.pr5.TextGradientColor = System.Drawing.Color.Empty
        Me.pr5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pr5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pr5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pr5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lt5
        '
        Me.lt5.AnimationColor = System.Drawing.Color.Empty
        Me.lt5.BackGradientColor = System.Drawing.Color.Empty
        Me.lt5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lt5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lt5.DisabledForeColor = System.Drawing.Color.Empty
        Me.lt5.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lt5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lt5.GlowColor = System.Drawing.Color.Empty
        Me.lt5.HighlightColor = System.Drawing.Color.Empty
        Me.lt5.LineColor = System.Drawing.Color.Empty
        Me.lt5.LineGradientColor = System.Drawing.Color.Empty
        Me.lt5.LinkHoverColor = System.Drawing.Color.Empty
        Me.lt5.Location = New System.Drawing.Point(417, 7)
        Me.lt5.Name = "lt5"
        Me.lt5.OutlineColor = System.Drawing.Color.Empty
        Me.lt5.ShadowColor = System.Drawing.Color.Empty
        Me.lt5.Size = New System.Drawing.Size(69, 24)
        Me.lt5.TabIndex = 4
        Me.lt5.Text = "-"
        Me.lt5.TextGradientColor = System.Drawing.Color.Empty
        Me.lt5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lt5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lt5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lt5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bn5
        '
        Me.bn5.AnimationColor = System.Drawing.Color.Empty
        Me.bn5.BackGradientColor = System.Drawing.Color.Empty
        Me.bn5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.bn5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.bn5.DisabledForeColor = System.Drawing.Color.Empty
        Me.bn5.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.bn5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.bn5.GlowColor = System.Drawing.Color.Empty
        Me.bn5.HighlightColor = System.Drawing.Color.Empty
        Me.bn5.LineColor = System.Drawing.Color.Empty
        Me.bn5.LineGradientColor = System.Drawing.Color.Empty
        Me.bn5.LinkHoverColor = System.Drawing.Color.Empty
        Me.bn5.Location = New System.Drawing.Point(499, 7)
        Me.bn5.Name = "bn5"
        Me.bn5.OutlineColor = System.Drawing.Color.Empty
        Me.bn5.ShadowColor = System.Drawing.Color.Empty
        Me.bn5.Size = New System.Drawing.Size(110, 24)
        Me.bn5.TabIndex = 5
        Me.bn5.Text = "-"
        Me.bn5.TextGradientColor = System.Drawing.Color.Empty
        Me.bn5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.bn5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.bn5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.bn5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rw6
        '
        Me.rw6.BackColor = System.Drawing.Color.Transparent
        Me.rw6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rw6.BorderGradientColor = System.Drawing.Color.Empty
        Me.rw6.BorderRadius = 12
        Me.rw6.BorderThickness = 0
        Me.rw6.Controls.Add(Me.pt6)
        Me.rw6.Controls.Add(Me.st6)
        Me.rw6.Controls.Add(Me.sv6)
        Me.rw6.Controls.Add(Me.pr6)
        Me.rw6.Controls.Add(Me.lt6)
        Me.rw6.Controls.Add(Me.bn6)
        Me.rw6.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rw6.FillGradientColor = System.Drawing.Color.Empty
        Me.rw6.HoverBorderColor = System.Drawing.Color.Empty
        Me.rw6.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.rw6.Location = New System.Drawing.Point(12, 537)
        Me.rw6.Name = "rw6"
        Me.rw6.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rw6.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rw6.Size = New System.Drawing.Size(614, 38)
        Me.rw6.TabIndex = 35
        '
        'pt6
        '
        Me.pt6.AnimationColor = System.Drawing.Color.Empty
        Me.pt6.BackGradientColor = System.Drawing.Color.Empty
        Me.pt6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pt6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pt6.DisabledForeColor = System.Drawing.Color.Empty
        Me.pt6.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.pt6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pt6.GlowColor = System.Drawing.Color.Empty
        Me.pt6.HighlightColor = System.Drawing.Color.Empty
        Me.pt6.LineColor = System.Drawing.Color.Empty
        Me.pt6.LineGradientColor = System.Drawing.Color.Empty
        Me.pt6.LinkHoverColor = System.Drawing.Color.Empty
        Me.pt6.Location = New System.Drawing.Point(14, 7)
        Me.pt6.Name = "pt6"
        Me.pt6.OutlineColor = System.Drawing.Color.Empty
        Me.pt6.ShadowColor = System.Drawing.Color.Empty
        Me.pt6.Size = New System.Drawing.Size(60, 24)
        Me.pt6.TabIndex = 0
        Me.pt6.Text = "3389"
        Me.pt6.TextGradientColor = System.Drawing.Color.Empty
        Me.pt6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pt6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pt6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pt6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st6
        '
        Me.st6.AnimationColor = System.Drawing.Color.Empty
        Me.st6.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.st6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.st6.BorderRadius = 11
        Me.st6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.st6.DisabledForeColor = System.Drawing.Color.Empty
        Me.st6.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.st6.GlowColor = System.Drawing.Color.Empty
        Me.st6.HighlightColor = System.Drawing.Color.Empty
        Me.st6.LineColor = System.Drawing.Color.Empty
        Me.st6.LineGradientColor = System.Drawing.Color.Empty
        Me.st6.LinkHoverColor = System.Drawing.Color.Empty
        Me.st6.Location = New System.Drawing.Point(87, 9)
        Me.st6.Name = "st6"
        Me.st6.OutlineColor = System.Drawing.Color.Empty
        Me.st6.ShadowColor = System.Drawing.Color.Empty
        Me.st6.Size = New System.Drawing.Size(69, 19)
        Me.st6.TabIndex = 1
        Me.st6.Text = "Closed"
        Me.st6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.st6.TextGradientColor = System.Drawing.Color.Empty
        Me.st6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.st6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.st6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.st6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sv6
        '
        Me.sv6.AnimationColor = System.Drawing.Color.Empty
        Me.sv6.BackGradientColor = System.Drawing.Color.Empty
        Me.sv6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sv6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sv6.DisabledForeColor = System.Drawing.Color.Empty
        Me.sv6.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.sv6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.sv6.GlowColor = System.Drawing.Color.Empty
        Me.sv6.HighlightColor = System.Drawing.Color.Empty
        Me.sv6.LineColor = System.Drawing.Color.Empty
        Me.sv6.LineGradientColor = System.Drawing.Color.Empty
        Me.sv6.LinkHoverColor = System.Drawing.Color.Empty
        Me.sv6.Location = New System.Drawing.Point(182, 7)
        Me.sv6.Name = "sv6"
        Me.sv6.OutlineColor = System.Drawing.Color.Empty
        Me.sv6.ShadowColor = System.Drawing.Color.Empty
        Me.sv6.Size = New System.Drawing.Size(137, 24)
        Me.sv6.TabIndex = 2
        Me.sv6.Text = "RDP"
        Me.sv6.TextGradientColor = System.Drawing.Color.Empty
        Me.sv6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sv6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sv6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sv6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pr6
        '
        Me.pr6.AnimationColor = System.Drawing.Color.Empty
        Me.pr6.BackGradientColor = System.Drawing.Color.Empty
        Me.pr6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pr6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pr6.DisabledForeColor = System.Drawing.Color.Empty
        Me.pr6.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pr6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.pr6.GlowColor = System.Drawing.Color.Empty
        Me.pr6.HighlightColor = System.Drawing.Color.Empty
        Me.pr6.LineColor = System.Drawing.Color.Empty
        Me.pr6.LineGradientColor = System.Drawing.Color.Empty
        Me.pr6.LinkHoverColor = System.Drawing.Color.Empty
        Me.pr6.Location = New System.Drawing.Point(327, 7)
        Me.pr6.Name = "pr6"
        Me.pr6.OutlineColor = System.Drawing.Color.Empty
        Me.pr6.ShadowColor = System.Drawing.Color.Empty
        Me.pr6.Size = New System.Drawing.Size(77, 24)
        Me.pr6.TabIndex = 3
        Me.pr6.Text = "TCP"
        Me.pr6.TextGradientColor = System.Drawing.Color.Empty
        Me.pr6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pr6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pr6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pr6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lt6
        '
        Me.lt6.AnimationColor = System.Drawing.Color.Empty
        Me.lt6.BackGradientColor = System.Drawing.Color.Empty
        Me.lt6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lt6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lt6.DisabledForeColor = System.Drawing.Color.Empty
        Me.lt6.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lt6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lt6.GlowColor = System.Drawing.Color.Empty
        Me.lt6.HighlightColor = System.Drawing.Color.Empty
        Me.lt6.LineColor = System.Drawing.Color.Empty
        Me.lt6.LineGradientColor = System.Drawing.Color.Empty
        Me.lt6.LinkHoverColor = System.Drawing.Color.Empty
        Me.lt6.Location = New System.Drawing.Point(417, 7)
        Me.lt6.Name = "lt6"
        Me.lt6.OutlineColor = System.Drawing.Color.Empty
        Me.lt6.ShadowColor = System.Drawing.Color.Empty
        Me.lt6.Size = New System.Drawing.Size(69, 24)
        Me.lt6.TabIndex = 4
        Me.lt6.Text = "-"
        Me.lt6.TextGradientColor = System.Drawing.Color.Empty
        Me.lt6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lt6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lt6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lt6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bn6
        '
        Me.bn6.AnimationColor = System.Drawing.Color.Empty
        Me.bn6.BackGradientColor = System.Drawing.Color.Empty
        Me.bn6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.bn6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.bn6.DisabledForeColor = System.Drawing.Color.Empty
        Me.bn6.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.bn6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.bn6.GlowColor = System.Drawing.Color.Empty
        Me.bn6.HighlightColor = System.Drawing.Color.Empty
        Me.bn6.LineColor = System.Drawing.Color.Empty
        Me.bn6.LineGradientColor = System.Drawing.Color.Empty
        Me.bn6.LinkHoverColor = System.Drawing.Color.Empty
        Me.bn6.Location = New System.Drawing.Point(499, 7)
        Me.bn6.Name = "bn6"
        Me.bn6.OutlineColor = System.Drawing.Color.Empty
        Me.bn6.ShadowColor = System.Drawing.Color.Empty
        Me.bn6.Size = New System.Drawing.Size(110, 24)
        Me.bn6.TabIndex = 5
        Me.bn6.Text = "-"
        Me.bn6.TextGradientColor = System.Drawing.Color.Empty
        Me.bn6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.bn6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.bn6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.bn6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rw7
        '
        Me.rw7.BackColor = System.Drawing.Color.Transparent
        Me.rw7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rw7.BorderGradientColor = System.Drawing.Color.Empty
        Me.rw7.BorderRadius = 12
        Me.rw7.BorderThickness = 0
        Me.rw7.Controls.Add(Me.pt7)
        Me.rw7.Controls.Add(Me.st7)
        Me.rw7.Controls.Add(Me.sv7)
        Me.rw7.Controls.Add(Me.pr7)
        Me.rw7.Controls.Add(Me.lt7)
        Me.rw7.Controls.Add(Me.bn7)
        Me.rw7.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rw7.FillGradientColor = System.Drawing.Color.Empty
        Me.rw7.HoverBorderColor = System.Drawing.Color.Empty
        Me.rw7.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.rw7.Location = New System.Drawing.Point(12, 581)
        Me.rw7.Name = "rw7"
        Me.rw7.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rw7.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rw7.Size = New System.Drawing.Size(614, 38)
        Me.rw7.TabIndex = 36
        '
        'pt7
        '
        Me.pt7.AnimationColor = System.Drawing.Color.Empty
        Me.pt7.BackGradientColor = System.Drawing.Color.Empty
        Me.pt7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pt7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pt7.DisabledForeColor = System.Drawing.Color.Empty
        Me.pt7.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.pt7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pt7.GlowColor = System.Drawing.Color.Empty
        Me.pt7.HighlightColor = System.Drawing.Color.Empty
        Me.pt7.LineColor = System.Drawing.Color.Empty
        Me.pt7.LineGradientColor = System.Drawing.Color.Empty
        Me.pt7.LinkHoverColor = System.Drawing.Color.Empty
        Me.pt7.Location = New System.Drawing.Point(14, 7)
        Me.pt7.Name = "pt7"
        Me.pt7.OutlineColor = System.Drawing.Color.Empty
        Me.pt7.ShadowColor = System.Drawing.Color.Empty
        Me.pt7.Size = New System.Drawing.Size(60, 24)
        Me.pt7.TabIndex = 0
        Me.pt7.Text = "5432"
        Me.pt7.TextGradientColor = System.Drawing.Color.Empty
        Me.pt7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pt7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pt7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pt7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st7
        '
        Me.st7.AnimationColor = System.Drawing.Color.Empty
        Me.st7.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.st7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.st7.BorderRadius = 11
        Me.st7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.st7.DisabledForeColor = System.Drawing.Color.Empty
        Me.st7.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.st7.GlowColor = System.Drawing.Color.Empty
        Me.st7.HighlightColor = System.Drawing.Color.Empty
        Me.st7.LineColor = System.Drawing.Color.Empty
        Me.st7.LineGradientColor = System.Drawing.Color.Empty
        Me.st7.LinkHoverColor = System.Drawing.Color.Empty
        Me.st7.Location = New System.Drawing.Point(87, 9)
        Me.st7.Name = "st7"
        Me.st7.OutlineColor = System.Drawing.Color.Empty
        Me.st7.ShadowColor = System.Drawing.Color.Empty
        Me.st7.Size = New System.Drawing.Size(69, 19)
        Me.st7.TabIndex = 1
        Me.st7.Text = "Open"
        Me.st7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.st7.TextGradientColor = System.Drawing.Color.Empty
        Me.st7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.st7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.st7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.st7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sv7
        '
        Me.sv7.AnimationColor = System.Drawing.Color.Empty
        Me.sv7.BackGradientColor = System.Drawing.Color.Empty
        Me.sv7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sv7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sv7.DisabledForeColor = System.Drawing.Color.Empty
        Me.sv7.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.sv7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.sv7.GlowColor = System.Drawing.Color.Empty
        Me.sv7.HighlightColor = System.Drawing.Color.Empty
        Me.sv7.LineColor = System.Drawing.Color.Empty
        Me.sv7.LineGradientColor = System.Drawing.Color.Empty
        Me.sv7.LinkHoverColor = System.Drawing.Color.Empty
        Me.sv7.Location = New System.Drawing.Point(182, 7)
        Me.sv7.Name = "sv7"
        Me.sv7.OutlineColor = System.Drawing.Color.Empty
        Me.sv7.ShadowColor = System.Drawing.Color.Empty
        Me.sv7.Size = New System.Drawing.Size(137, 24)
        Me.sv7.TabIndex = 2
        Me.sv7.Text = "PostgreSQL"
        Me.sv7.TextGradientColor = System.Drawing.Color.Empty
        Me.sv7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sv7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sv7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sv7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pr7
        '
        Me.pr7.AnimationColor = System.Drawing.Color.Empty
        Me.pr7.BackGradientColor = System.Drawing.Color.Empty
        Me.pr7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pr7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pr7.DisabledForeColor = System.Drawing.Color.Empty
        Me.pr7.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pr7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.pr7.GlowColor = System.Drawing.Color.Empty
        Me.pr7.HighlightColor = System.Drawing.Color.Empty
        Me.pr7.LineColor = System.Drawing.Color.Empty
        Me.pr7.LineGradientColor = System.Drawing.Color.Empty
        Me.pr7.LinkHoverColor = System.Drawing.Color.Empty
        Me.pr7.Location = New System.Drawing.Point(327, 7)
        Me.pr7.Name = "pr7"
        Me.pr7.OutlineColor = System.Drawing.Color.Empty
        Me.pr7.ShadowColor = System.Drawing.Color.Empty
        Me.pr7.Size = New System.Drawing.Size(77, 24)
        Me.pr7.TabIndex = 3
        Me.pr7.Text = "TCP"
        Me.pr7.TextGradientColor = System.Drawing.Color.Empty
        Me.pr7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pr7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pr7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pr7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lt7
        '
        Me.lt7.AnimationColor = System.Drawing.Color.Empty
        Me.lt7.BackGradientColor = System.Drawing.Color.Empty
        Me.lt7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lt7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lt7.DisabledForeColor = System.Drawing.Color.Empty
        Me.lt7.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lt7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lt7.GlowColor = System.Drawing.Color.Empty
        Me.lt7.HighlightColor = System.Drawing.Color.Empty
        Me.lt7.LineColor = System.Drawing.Color.Empty
        Me.lt7.LineGradientColor = System.Drawing.Color.Empty
        Me.lt7.LinkHoverColor = System.Drawing.Color.Empty
        Me.lt7.Location = New System.Drawing.Point(417, 7)
        Me.lt7.Name = "lt7"
        Me.lt7.OutlineColor = System.Drawing.Color.Empty
        Me.lt7.ShadowColor = System.Drawing.Color.Empty
        Me.lt7.Size = New System.Drawing.Size(69, 24)
        Me.lt7.TabIndex = 4
        Me.lt7.Text = "2.1 ms"
        Me.lt7.TextGradientColor = System.Drawing.Color.Empty
        Me.lt7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lt7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lt7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lt7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bn7
        '
        Me.bn7.AnimationColor = System.Drawing.Color.Empty
        Me.bn7.BackGradientColor = System.Drawing.Color.Empty
        Me.bn7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.bn7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.bn7.DisabledForeColor = System.Drawing.Color.Empty
        Me.bn7.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.bn7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.bn7.GlowColor = System.Drawing.Color.Empty
        Me.bn7.HighlightColor = System.Drawing.Color.Empty
        Me.bn7.LineColor = System.Drawing.Color.Empty
        Me.bn7.LineGradientColor = System.Drawing.Color.Empty
        Me.bn7.LinkHoverColor = System.Drawing.Color.Empty
        Me.bn7.Location = New System.Drawing.Point(499, 7)
        Me.bn7.Name = "bn7"
        Me.bn7.OutlineColor = System.Drawing.Color.Empty
        Me.bn7.ShadowColor = System.Drawing.Color.Empty
        Me.bn7.Size = New System.Drawing.Size(110, 24)
        Me.bn7.TabIndex = 5
        Me.bn7.Text = "PostgreSQL 15"
        Me.bn7.TextGradientColor = System.Drawing.Color.Empty
        Me.bn7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.bn7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.bn7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.bn7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rw8
        '
        Me.rw8.BackColor = System.Drawing.Color.Transparent
        Me.rw8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rw8.BorderGradientColor = System.Drawing.Color.Empty
        Me.rw8.BorderRadius = 12
        Me.rw8.BorderThickness = 0
        Me.rw8.Controls.Add(Me.pt8)
        Me.rw8.Controls.Add(Me.st8)
        Me.rw8.Controls.Add(Me.sv8)
        Me.rw8.Controls.Add(Me.pr8)
        Me.rw8.Controls.Add(Me.lt8)
        Me.rw8.Controls.Add(Me.bn8)
        Me.rw8.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rw8.FillGradientColor = System.Drawing.Color.Empty
        Me.rw8.HoverBorderColor = System.Drawing.Color.Empty
        Me.rw8.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.rw8.Location = New System.Drawing.Point(12, 624)
        Me.rw8.Name = "rw8"
        Me.rw8.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rw8.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rw8.Size = New System.Drawing.Size(614, 38)
        Me.rw8.TabIndex = 37
        '
        'pt8
        '
        Me.pt8.AnimationColor = System.Drawing.Color.Empty
        Me.pt8.BackGradientColor = System.Drawing.Color.Empty
        Me.pt8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pt8.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pt8.DisabledForeColor = System.Drawing.Color.Empty
        Me.pt8.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.pt8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pt8.GlowColor = System.Drawing.Color.Empty
        Me.pt8.HighlightColor = System.Drawing.Color.Empty
        Me.pt8.LineColor = System.Drawing.Color.Empty
        Me.pt8.LineGradientColor = System.Drawing.Color.Empty
        Me.pt8.LinkHoverColor = System.Drawing.Color.Empty
        Me.pt8.Location = New System.Drawing.Point(14, 7)
        Me.pt8.Name = "pt8"
        Me.pt8.OutlineColor = System.Drawing.Color.Empty
        Me.pt8.ShadowColor = System.Drawing.Color.Empty
        Me.pt8.Size = New System.Drawing.Size(60, 24)
        Me.pt8.TabIndex = 0
        Me.pt8.Text = "8080"
        Me.pt8.TextGradientColor = System.Drawing.Color.Empty
        Me.pt8.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pt8.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pt8.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pt8.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'st8
        '
        Me.st8.AnimationColor = System.Drawing.Color.Empty
        Me.st8.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.st8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.st8.BorderRadius = 11
        Me.st8.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.st8.DisabledForeColor = System.Drawing.Color.Empty
        Me.st8.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.st8.GlowColor = System.Drawing.Color.Empty
        Me.st8.HighlightColor = System.Drawing.Color.Empty
        Me.st8.LineColor = System.Drawing.Color.Empty
        Me.st8.LineGradientColor = System.Drawing.Color.Empty
        Me.st8.LinkHoverColor = System.Drawing.Color.Empty
        Me.st8.Location = New System.Drawing.Point(87, 9)
        Me.st8.Name = "st8"
        Me.st8.OutlineColor = System.Drawing.Color.Empty
        Me.st8.ShadowColor = System.Drawing.Color.Empty
        Me.st8.Size = New System.Drawing.Size(69, 19)
        Me.st8.TabIndex = 1
        Me.st8.Text = "Open"
        Me.st8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.st8.TextGradientColor = System.Drawing.Color.Empty
        Me.st8.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.st8.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.st8.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.st8.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sv8
        '
        Me.sv8.AnimationColor = System.Drawing.Color.Empty
        Me.sv8.BackGradientColor = System.Drawing.Color.Empty
        Me.sv8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sv8.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sv8.DisabledForeColor = System.Drawing.Color.Empty
        Me.sv8.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.sv8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.sv8.GlowColor = System.Drawing.Color.Empty
        Me.sv8.HighlightColor = System.Drawing.Color.Empty
        Me.sv8.LineColor = System.Drawing.Color.Empty
        Me.sv8.LineGradientColor = System.Drawing.Color.Empty
        Me.sv8.LinkHoverColor = System.Drawing.Color.Empty
        Me.sv8.Location = New System.Drawing.Point(182, 7)
        Me.sv8.Name = "sv8"
        Me.sv8.OutlineColor = System.Drawing.Color.Empty
        Me.sv8.ShadowColor = System.Drawing.Color.Empty
        Me.sv8.Size = New System.Drawing.Size(137, 24)
        Me.sv8.TabIndex = 2
        Me.sv8.Text = "HTTP-Alt"
        Me.sv8.TextGradientColor = System.Drawing.Color.Empty
        Me.sv8.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sv8.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sv8.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sv8.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pr8
        '
        Me.pr8.AnimationColor = System.Drawing.Color.Empty
        Me.pr8.BackGradientColor = System.Drawing.Color.Empty
        Me.pr8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pr8.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pr8.DisabledForeColor = System.Drawing.Color.Empty
        Me.pr8.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pr8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.pr8.GlowColor = System.Drawing.Color.Empty
        Me.pr8.HighlightColor = System.Drawing.Color.Empty
        Me.pr8.LineColor = System.Drawing.Color.Empty
        Me.pr8.LineGradientColor = System.Drawing.Color.Empty
        Me.pr8.LinkHoverColor = System.Drawing.Color.Empty
        Me.pr8.Location = New System.Drawing.Point(327, 7)
        Me.pr8.Name = "pr8"
        Me.pr8.OutlineColor = System.Drawing.Color.Empty
        Me.pr8.ShadowColor = System.Drawing.Color.Empty
        Me.pr8.Size = New System.Drawing.Size(77, 24)
        Me.pr8.TabIndex = 3
        Me.pr8.Text = "TCP"
        Me.pr8.TextGradientColor = System.Drawing.Color.Empty
        Me.pr8.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pr8.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pr8.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pr8.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lt8
        '
        Me.lt8.AnimationColor = System.Drawing.Color.Empty
        Me.lt8.BackGradientColor = System.Drawing.Color.Empty
        Me.lt8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lt8.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lt8.DisabledForeColor = System.Drawing.Color.Empty
        Me.lt8.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lt8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lt8.GlowColor = System.Drawing.Color.Empty
        Me.lt8.HighlightColor = System.Drawing.Color.Empty
        Me.lt8.LineColor = System.Drawing.Color.Empty
        Me.lt8.LineGradientColor = System.Drawing.Color.Empty
        Me.lt8.LinkHoverColor = System.Drawing.Color.Empty
        Me.lt8.Location = New System.Drawing.Point(417, 7)
        Me.lt8.Name = "lt8"
        Me.lt8.OutlineColor = System.Drawing.Color.Empty
        Me.lt8.ShadowColor = System.Drawing.Color.Empty
        Me.lt8.Size = New System.Drawing.Size(69, 24)
        Me.lt8.TabIndex = 4
        Me.lt8.Text = "1.8 ms"
        Me.lt8.TextGradientColor = System.Drawing.Color.Empty
        Me.lt8.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lt8.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lt8.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lt8.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bn8
        '
        Me.bn8.AnimationColor = System.Drawing.Color.Empty
        Me.bn8.BackGradientColor = System.Drawing.Color.Empty
        Me.bn8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.bn8.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.bn8.DisabledForeColor = System.Drawing.Color.Empty
        Me.bn8.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.bn8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.bn8.GlowColor = System.Drawing.Color.Empty
        Me.bn8.HighlightColor = System.Drawing.Color.Empty
        Me.bn8.LineColor = System.Drawing.Color.Empty
        Me.bn8.LineGradientColor = System.Drawing.Color.Empty
        Me.bn8.LinkHoverColor = System.Drawing.Color.Empty
        Me.bn8.Location = New System.Drawing.Point(499, 7)
        Me.bn8.Name = "bn8"
        Me.bn8.OutlineColor = System.Drawing.Color.Empty
        Me.bn8.ShadowColor = System.Drawing.Color.Empty
        Me.bn8.Size = New System.Drawing.Size(110, 24)
        Me.bn8.TabIndex = 5
        Me.bn8.Text = "Jetty 11"
        Me.bn8.TextGradientColor = System.Drawing.Color.Empty
        Me.bn8.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.bn8.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.bn8.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.bn8.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardPing
        '
        Me.cardPing.BackColor = System.Drawing.Color.Transparent
        Me.cardPing.BorderColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(54, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cardPing.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardPing.BorderRadius = 16
        Me.cardPing.Controls.Add(Me.lblPingT)
        Me.cardPing.Controls.Add(Me.pPing)
        Me.cardPing.Controls.Add(Me.gaPing)
        Me.cardPing.Controls.Add(Me.lblPk0)
        Me.cardPing.Controls.Add(Me.lblPv0)
        Me.cardPing.Controls.Add(Me.lblPk1)
        Me.cardPing.Controls.Add(Me.lblPv1)
        Me.cardPing.Controls.Add(Me.lblPk2)
        Me.cardPing.Controls.Add(Me.lblPv2)
        Me.cardPing.Controls.Add(Me.lblPk3)
        Me.cardPing.Controls.Add(Me.lblPv3)
        Me.cardPing.Controls.Add(Me.pb0)
        Me.cardPing.Controls.Add(Me.pb1)
        Me.cardPing.Controls.Add(Me.pb2)
        Me.cardPing.Controls.Add(Me.pb3)
        Me.cardPing.Controls.Add(Me.pb4)
        Me.cardPing.Controls.Add(Me.pb5)
        Me.cardPing.Controls.Add(Me.pb6)
        Me.cardPing.Controls.Add(Me.pb7)
        Me.cardPing.Controls.Add(Me.pb8)
        Me.cardPing.Controls.Add(Me.pb9)
        Me.cardPing.Controls.Add(Me.pb10)
        Me.cardPing.Controls.Add(Me.pb11)
        Me.cardPing.Controls.Add(Me.pb12)
        Me.cardPing.Controls.Add(Me.pb13)
        Me.cardPing.Controls.Add(Me.pb14)
        Me.cardPing.Controls.Add(Me.pb15)
        Me.cardPing.Controls.Add(Me.pb16)
        Me.cardPing.Controls.Add(Me.pb17)
        Me.cardPing.Controls.Add(Me.pb18)
        Me.cardPing.Controls.Add(Me.pb19)
        Me.cardPing.Controls.Add(Me.pb20)
        Me.cardPing.Controls.Add(Me.pb21)
        Me.cardPing.Controls.Add(Me.pb22)
        Me.cardPing.Controls.Add(Me.pb23)
        Me.cardPing.Controls.Add(Me.pb24)
        Me.cardPing.Controls.Add(Me.pb25)
        Me.cardPing.Controls.Add(Me.pb26)
        Me.cardPing.Controls.Add(Me.pb27)
        Me.cardPing.Controls.Add(Me.pb28)
        Me.cardPing.Controls.Add(Me.pb29)
        Me.cardPing.Controls.Add(Me.pb30)
        Me.cardPing.Controls.Add(Me.pb31)
        Me.cardPing.Controls.Add(Me.pb32)
        Me.cardPing.Controls.Add(Me.pb33)
        Me.cardPing.Controls.Add(Me.pb34)
        Me.cardPing.Controls.Add(Me.pb35)
        Me.cardPing.Controls.Add(Me.lblPg)
        Me.cardPing.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cardPing.FillGradientColor = System.Drawing.Color.Empty
        Me.cardPing.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardPing.HoverFillColor = System.Drawing.Color.Empty
        Me.cardPing.Location = New System.Drawing.Point(862, 10)
        Me.cardPing.Name = "cardPing"
        Me.cardPing.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardPing.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardPing.Size = New System.Drawing.Size(324, 286)
        Me.cardPing.TabIndex = 2
        '
        'lblPingT
        '
        Me.lblPingT.AnimationColor = System.Drawing.Color.Empty
        Me.lblPingT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPingT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPingT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPingT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPingT.Font = New System.Drawing.Font("Segoe UI", 12.5!, System.Drawing.FontStyle.Bold)
        Me.lblPingT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lblPingT.GlowColor = System.Drawing.Color.Empty
        Me.lblPingT.HighlightColor = System.Drawing.Color.Empty
        Me.lblPingT.LineColor = System.Drawing.Color.Empty
        Me.lblPingT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPingT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPingT.Location = New System.Drawing.Point(19, 10)
        Me.lblPingT.Name = "lblPingT"
        Me.lblPingT.OutlineColor = System.Drawing.Color.Empty
        Me.lblPingT.ShadowColor = System.Drawing.Color.Empty
        Me.lblPingT.Size = New System.Drawing.Size(189, 23)
        Me.lblPingT.TabIndex = 0
        Me.lblPingT.Text = "Live ping  -  8.8.8.8"
        Me.lblPingT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPingT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPingT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPingT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPingT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pPing
        '
        Me.pPing.AnimationColor = System.Drawing.Color.Empty
        Me.pPing.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.pPing.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pPing.BorderRadius = 11
        Me.pPing.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pPing.DisabledForeColor = System.Drawing.Color.Empty
        Me.pPing.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pPing.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.pPing.GlowColor = System.Drawing.Color.Empty
        Me.pPing.HighlightColor = System.Drawing.Color.Empty
        Me.pPing.LineColor = System.Drawing.Color.Empty
        Me.pPing.LineGradientColor = System.Drawing.Color.Empty
        Me.pPing.LinkHoverColor = System.Drawing.Color.Empty
        Me.pPing.Location = New System.Drawing.Point(245, 12)
        Me.pPing.Name = "pPing"
        Me.pPing.OutlineColor = System.Drawing.Color.Empty
        Me.pPing.ShadowColor = System.Drawing.Color.Empty
        Me.pPing.Size = New System.Drawing.Size(60, 19)
        Me.pPing.TabIndex = 1
        Me.pPing.Text = "Live"
        Me.pPing.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pPing.TextGradientColor = System.Drawing.Color.Empty
        Me.pPing.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pPing.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pPing.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pPing.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'gaPing
        '
        Me.gaPing.BackColor = System.Drawing.Color.Transparent
        Me.gaPing.Caption = "latency"
        Me.gaPing.CaptionFont = Nothing
        Me.gaPing.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gaPing.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.gaPing.Location = New System.Drawing.Point(17, 38)
        Me.gaPing.Maximum = 200.0!
        Me.gaPing.Name = "gaPing"
        Me.gaPing.SecondaryColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.gaPing.Size = New System.Drawing.Size(111, 113)
        Me.gaPing.Suffix = " ms"
        Me.gaPing.TabIndex = 2
        Me.gaPing.TabStop = False
        Me.gaPing.Thickness = 11
        Me.gaPing.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gaPing.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gaPing.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gaPing.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gaPing.TrackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(54, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.gaPing.Value = 18.0!
        Me.gaPing.ValueColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.gaPing.ValueFont = Nothing
        '
        'lblPk0
        '
        Me.lblPk0.AnimationColor = System.Drawing.Color.Empty
        Me.lblPk0.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPk0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPk0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPk0.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPk0.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPk0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblPk0.GlowColor = System.Drawing.Color.Empty
        Me.lblPk0.HighlightColor = System.Drawing.Color.Empty
        Me.lblPk0.LineColor = System.Drawing.Color.Empty
        Me.lblPk0.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPk0.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPk0.Location = New System.Drawing.Point(144, 45)
        Me.lblPk0.Name = "lblPk0"
        Me.lblPk0.OutlineColor = System.Drawing.Color.Empty
        Me.lblPk0.ShadowColor = System.Drawing.Color.Empty
        Me.lblPk0.Size = New System.Drawing.Size(77, 21)
        Me.lblPk0.TabIndex = 3
        Me.lblPk0.Text = "Average"
        Me.lblPk0.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPk0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPk0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPk0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPk0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPv0
        '
        Me.lblPv0.AnimationColor = System.Drawing.Color.Empty
        Me.lblPv0.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPv0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPv0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPv0.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPv0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblPv0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lblPv0.GlowColor = System.Drawing.Color.Empty
        Me.lblPv0.HighlightColor = System.Drawing.Color.Empty
        Me.lblPv0.LineColor = System.Drawing.Color.Empty
        Me.lblPv0.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPv0.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPv0.Location = New System.Drawing.Point(218, 45)
        Me.lblPv0.Name = "lblPv0"
        Me.lblPv0.OutlineColor = System.Drawing.Color.Empty
        Me.lblPv0.ShadowColor = System.Drawing.Color.Empty
        Me.lblPv0.Size = New System.Drawing.Size(86, 21)
        Me.lblPv0.TabIndex = 4
        Me.lblPv0.Text = "19 ms"
        Me.lblPv0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblPv0.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPv0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPv0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPv0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPv0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPk1
        '
        Me.lblPk1.AnimationColor = System.Drawing.Color.Empty
        Me.lblPk1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPk1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPk1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPk1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPk1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPk1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblPk1.GlowColor = System.Drawing.Color.Empty
        Me.lblPk1.HighlightColor = System.Drawing.Color.Empty
        Me.lblPk1.LineColor = System.Drawing.Color.Empty
        Me.lblPk1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPk1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPk1.Location = New System.Drawing.Point(144, 71)
        Me.lblPk1.Name = "lblPk1"
        Me.lblPk1.OutlineColor = System.Drawing.Color.Empty
        Me.lblPk1.ShadowColor = System.Drawing.Color.Empty
        Me.lblPk1.Size = New System.Drawing.Size(77, 21)
        Me.lblPk1.TabIndex = 5
        Me.lblPk1.Text = "Min / Max"
        Me.lblPk1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPk1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPk1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPk1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPk1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPv1
        '
        Me.lblPv1.AnimationColor = System.Drawing.Color.Empty
        Me.lblPv1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPv1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPv1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPv1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPv1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblPv1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lblPv1.GlowColor = System.Drawing.Color.Empty
        Me.lblPv1.HighlightColor = System.Drawing.Color.Empty
        Me.lblPv1.LineColor = System.Drawing.Color.Empty
        Me.lblPv1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPv1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPv1.Location = New System.Drawing.Point(218, 71)
        Me.lblPv1.Name = "lblPv1"
        Me.lblPv1.OutlineColor = System.Drawing.Color.Empty
        Me.lblPv1.ShadowColor = System.Drawing.Color.Empty
        Me.lblPv1.Size = New System.Drawing.Size(86, 21)
        Me.lblPv1.TabIndex = 6
        Me.lblPv1.Text = "11 / 48 ms"
        Me.lblPv1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblPv1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPv1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPv1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPv1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPv1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPk2
        '
        Me.lblPk2.AnimationColor = System.Drawing.Color.Empty
        Me.lblPk2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPk2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPk2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPk2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPk2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPk2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblPk2.GlowColor = System.Drawing.Color.Empty
        Me.lblPk2.HighlightColor = System.Drawing.Color.Empty
        Me.lblPk2.LineColor = System.Drawing.Color.Empty
        Me.lblPk2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPk2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPk2.Location = New System.Drawing.Point(144, 97)
        Me.lblPk2.Name = "lblPk2"
        Me.lblPk2.OutlineColor = System.Drawing.Color.Empty
        Me.lblPk2.ShadowColor = System.Drawing.Color.Empty
        Me.lblPk2.Size = New System.Drawing.Size(77, 21)
        Me.lblPk2.TabIndex = 7
        Me.lblPk2.Text = "Jitter"
        Me.lblPk2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPk2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPk2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPk2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPk2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPv2
        '
        Me.lblPv2.AnimationColor = System.Drawing.Color.Empty
        Me.lblPv2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPv2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPv2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPv2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPv2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblPv2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lblPv2.GlowColor = System.Drawing.Color.Empty
        Me.lblPv2.HighlightColor = System.Drawing.Color.Empty
        Me.lblPv2.LineColor = System.Drawing.Color.Empty
        Me.lblPv2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPv2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPv2.Location = New System.Drawing.Point(218, 97)
        Me.lblPv2.Name = "lblPv2"
        Me.lblPv2.OutlineColor = System.Drawing.Color.Empty
        Me.lblPv2.ShadowColor = System.Drawing.Color.Empty
        Me.lblPv2.Size = New System.Drawing.Size(86, 21)
        Me.lblPv2.TabIndex = 8
        Me.lblPv2.Text = "3.2 ms"
        Me.lblPv2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblPv2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPv2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPv2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPv2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPv2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPk3
        '
        Me.lblPk3.AnimationColor = System.Drawing.Color.Empty
        Me.lblPk3.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPk3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPk3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPk3.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPk3.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPk3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblPk3.GlowColor = System.Drawing.Color.Empty
        Me.lblPk3.HighlightColor = System.Drawing.Color.Empty
        Me.lblPk3.LineColor = System.Drawing.Color.Empty
        Me.lblPk3.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPk3.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPk3.Location = New System.Drawing.Point(144, 123)
        Me.lblPk3.Name = "lblPk3"
        Me.lblPk3.OutlineColor = System.Drawing.Color.Empty
        Me.lblPk3.ShadowColor = System.Drawing.Color.Empty
        Me.lblPk3.Size = New System.Drawing.Size(77, 21)
        Me.lblPk3.TabIndex = 9
        Me.lblPk3.Text = "Packet loss"
        Me.lblPk3.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPk3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPk3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPk3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPk3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPv3
        '
        Me.lblPv3.AnimationColor = System.Drawing.Color.Empty
        Me.lblPv3.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPv3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPv3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPv3.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPv3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblPv3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lblPv3.GlowColor = System.Drawing.Color.Empty
        Me.lblPv3.HighlightColor = System.Drawing.Color.Empty
        Me.lblPv3.LineColor = System.Drawing.Color.Empty
        Me.lblPv3.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPv3.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPv3.Location = New System.Drawing.Point(218, 123)
        Me.lblPv3.Name = "lblPv3"
        Me.lblPv3.OutlineColor = System.Drawing.Color.Empty
        Me.lblPv3.ShadowColor = System.Drawing.Color.Empty
        Me.lblPv3.Size = New System.Drawing.Size(86, 21)
        Me.lblPv3.TabIndex = 10
        Me.lblPv3.Text = "0 %"
        Me.lblPv3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblPv3.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPv3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPv3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPv3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPv3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pb0
        '
        Me.pb0.BackColor = System.Drawing.Color.Transparent
        Me.pb0.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb0.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb0.BorderRadius = 3
        Me.pb0.BufferColor = System.Drawing.Color.Empty
        Me.pb0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb0.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb0.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb0.Location = New System.Drawing.Point(19, 170)
        Me.pb0.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb0.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb0.Name = "pb0"
        Me.pb0.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb0.Size = New System.Drawing.Size(6, 73)
        Me.pb0.TabIndex = 11
        Me.pb0.TextColorOnBar = System.Drawing.Color.White
        Me.pb0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb0.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb0.Value = 31.0!
        '
        'pb1
        '
        Me.pb1.BackColor = System.Drawing.Color.Transparent
        Me.pb1.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb1.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb1.BorderRadius = 3
        Me.pb1.BufferColor = System.Drawing.Color.Empty
        Me.pb1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb1.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb1.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb1.Location = New System.Drawing.Point(27, 170)
        Me.pb1.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb1.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb1.Name = "pb1"
        Me.pb1.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb1.Size = New System.Drawing.Size(6, 73)
        Me.pb1.TabIndex = 12
        Me.pb1.TextColorOnBar = System.Drawing.Color.White
        Me.pb1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb1.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb1.Value = 29.0!
        '
        'pb2
        '
        Me.pb2.BackColor = System.Drawing.Color.Transparent
        Me.pb2.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb2.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb2.BorderRadius = 3
        Me.pb2.BufferColor = System.Drawing.Color.Empty
        Me.pb2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb2.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb2.Location = New System.Drawing.Point(35, 170)
        Me.pb2.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb2.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb2.Name = "pb2"
        Me.pb2.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb2.Size = New System.Drawing.Size(6, 73)
        Me.pb2.TabIndex = 13
        Me.pb2.TextColorOnBar = System.Drawing.Color.White
        Me.pb2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb2.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb2.Value = 25.0!
        '
        'pb3
        '
        Me.pb3.BackColor = System.Drawing.Color.Transparent
        Me.pb3.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb3.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb3.BorderRadius = 3
        Me.pb3.BufferColor = System.Drawing.Color.Empty
        Me.pb3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb3.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb3.Location = New System.Drawing.Point(44, 170)
        Me.pb3.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb3.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb3.Name = "pb3"
        Me.pb3.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb3.Size = New System.Drawing.Size(6, 73)
        Me.pb3.TabIndex = 14
        Me.pb3.TextColorOnBar = System.Drawing.Color.White
        Me.pb3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb3.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb3.Value = 24.0!
        '
        'pb4
        '
        Me.pb4.BackColor = System.Drawing.Color.Transparent
        Me.pb4.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb4.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb4.BorderRadius = 3
        Me.pb4.BufferColor = System.Drawing.Color.Empty
        Me.pb4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb4.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb4.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb4.Location = New System.Drawing.Point(51, 170)
        Me.pb4.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb4.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb4.Name = "pb4"
        Me.pb4.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb4.Size = New System.Drawing.Size(6, 73)
        Me.pb4.TabIndex = 15
        Me.pb4.TextColorOnBar = System.Drawing.Color.White
        Me.pb4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb4.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb4.Value = 29.0!
        '
        'pb5
        '
        Me.pb5.BackColor = System.Drawing.Color.Transparent
        Me.pb5.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb5.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb5.BorderRadius = 3
        Me.pb5.BufferColor = System.Drawing.Color.Empty
        Me.pb5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb5.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb5.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb5.Location = New System.Drawing.Point(60, 170)
        Me.pb5.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb5.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb5.Name = "pb5"
        Me.pb5.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb5.Size = New System.Drawing.Size(6, 73)
        Me.pb5.TabIndex = 16
        Me.pb5.TextColorOnBar = System.Drawing.Color.White
        Me.pb5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb5.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb5.Value = 37.0!
        '
        'pb6
        '
        Me.pb6.BackColor = System.Drawing.Color.Transparent
        Me.pb6.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb6.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb6.BorderRadius = 3
        Me.pb6.BufferColor = System.Drawing.Color.Empty
        Me.pb6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb6.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb6.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb6.Location = New System.Drawing.Point(69, 170)
        Me.pb6.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb6.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb6.Name = "pb6"
        Me.pb6.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb6.Size = New System.Drawing.Size(6, 73)
        Me.pb6.TabIndex = 17
        Me.pb6.TextColorOnBar = System.Drawing.Color.White
        Me.pb6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb6.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb6.Value = 41.0!
        '
        'pb7
        '
        Me.pb7.BackColor = System.Drawing.Color.Transparent
        Me.pb7.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb7.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb7.BorderRadius = 3
        Me.pb7.BufferColor = System.Drawing.Color.Empty
        Me.pb7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb7.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb7.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb7.Location = New System.Drawing.Point(76, 170)
        Me.pb7.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb7.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb7.Name = "pb7"
        Me.pb7.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb7.Size = New System.Drawing.Size(6, 73)
        Me.pb7.TabIndex = 18
        Me.pb7.TextColorOnBar = System.Drawing.Color.White
        Me.pb7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb7.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb7.Value = 36.0!
        '
        'pb8
        '
        Me.pb8.BackColor = System.Drawing.Color.Transparent
        Me.pb8.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb8.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb8.BorderRadius = 3
        Me.pb8.BufferColor = System.Drawing.Color.Empty
        Me.pb8.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb8.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb8.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb8.Location = New System.Drawing.Point(85, 170)
        Me.pb8.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb8.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb8.Name = "pb8"
        Me.pb8.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb8.Size = New System.Drawing.Size(6, 73)
        Me.pb8.TabIndex = 19
        Me.pb8.TextColorOnBar = System.Drawing.Color.White
        Me.pb8.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb8.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb8.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb8.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb8.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb8.Value = 24.0!
        '
        'pb9
        '
        Me.pb9.BackColor = System.Drawing.Color.Transparent
        Me.pb9.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb9.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb9.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb9.BorderRadius = 3
        Me.pb9.BufferColor = System.Drawing.Color.Empty
        Me.pb9.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb9.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb9.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb9.Location = New System.Drawing.Point(93, 170)
        Me.pb9.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb9.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb9.Name = "pb9"
        Me.pb9.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb9.Size = New System.Drawing.Size(6, 73)
        Me.pb9.TabIndex = 20
        Me.pb9.TextColorOnBar = System.Drawing.Color.White
        Me.pb9.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb9.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb9.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb9.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb9.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb9.Value = 10.0!
        '
        'pb10
        '
        Me.pb10.BackColor = System.Drawing.Color.Transparent
        Me.pb10.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb10.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb10.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb10.BorderRadius = 3
        Me.pb10.BufferColor = System.Drawing.Color.Empty
        Me.pb10.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb10.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb10.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb10.Location = New System.Drawing.Point(102, 170)
        Me.pb10.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb10.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb10.Name = "pb10"
        Me.pb10.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb10.Size = New System.Drawing.Size(6, 73)
        Me.pb10.TabIndex = 21
        Me.pb10.TextColorOnBar = System.Drawing.Color.White
        Me.pb10.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb10.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb10.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb10.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb10.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb10.Value = 6.0!
        '
        'pb11
        '
        Me.pb11.BackColor = System.Drawing.Color.Transparent
        Me.pb11.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb11.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb11.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb11.BorderRadius = 3
        Me.pb11.BufferColor = System.Drawing.Color.Empty
        Me.pb11.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb11.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb11.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb11.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb11.Location = New System.Drawing.Point(110, 170)
        Me.pb11.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb11.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb11.Name = "pb11"
        Me.pb11.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb11.Size = New System.Drawing.Size(6, 73)
        Me.pb11.TabIndex = 22
        Me.pb11.TextColorOnBar = System.Drawing.Color.White
        Me.pb11.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb11.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb11.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb11.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb11.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb11.Value = 6.0!
        '
        'pb12
        '
        Me.pb12.BackColor = System.Drawing.Color.Transparent
        Me.pb12.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb12.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb12.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb12.BorderRadius = 3
        Me.pb12.BufferColor = System.Drawing.Color.Empty
        Me.pb12.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb12.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb12.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb12.Location = New System.Drawing.Point(118, 170)
        Me.pb12.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb12.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb12.Name = "pb12"
        Me.pb12.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb12.Size = New System.Drawing.Size(6, 73)
        Me.pb12.TabIndex = 23
        Me.pb12.TextColorOnBar = System.Drawing.Color.White
        Me.pb12.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb12.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb12.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb12.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb12.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb12.Value = 11.0!
        '
        'pb13
        '
        Me.pb13.BackColor = System.Drawing.Color.Transparent
        Me.pb13.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb13.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb13.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb13.BorderRadius = 3
        Me.pb13.BufferColor = System.Drawing.Color.Empty
        Me.pb13.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb13.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb13.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb13.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb13.Location = New System.Drawing.Point(127, 170)
        Me.pb13.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb13.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb13.Name = "pb13"
        Me.pb13.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb13.Size = New System.Drawing.Size(6, 73)
        Me.pb13.TabIndex = 24
        Me.pb13.TextColorOnBar = System.Drawing.Color.White
        Me.pb13.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb13.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb13.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb13.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb13.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb13.Value = 18.0!
        '
        'pb14
        '
        Me.pb14.BackColor = System.Drawing.Color.Transparent
        Me.pb14.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb14.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb14.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb14.BorderRadius = 3
        Me.pb14.BufferColor = System.Drawing.Color.Empty
        Me.pb14.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb14.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb14.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb14.Location = New System.Drawing.Point(135, 170)
        Me.pb14.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb14.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb14.Name = "pb14"
        Me.pb14.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb14.Size = New System.Drawing.Size(6, 73)
        Me.pb14.TabIndex = 25
        Me.pb14.TextColorOnBar = System.Drawing.Color.White
        Me.pb14.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb14.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb14.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb14.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb14.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb14.Value = 19.0!
        '
        'pb15
        '
        Me.pb15.BackColor = System.Drawing.Color.Transparent
        Me.pb15.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb15.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb15.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb15.BorderRadius = 3
        Me.pb15.BufferColor = System.Drawing.Color.Empty
        Me.pb15.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb15.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb15.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb15.Location = New System.Drawing.Point(143, 170)
        Me.pb15.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb15.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb15.Name = "pb15"
        Me.pb15.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb15.Size = New System.Drawing.Size(6, 73)
        Me.pb15.TabIndex = 26
        Me.pb15.TextColorOnBar = System.Drawing.Color.White
        Me.pb15.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb15.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb15.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb15.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb15.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb15.Value = 15.0!
        '
        'pb16
        '
        Me.pb16.BackColor = System.Drawing.Color.Transparent
        Me.pb16.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb16.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb16.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb16.BorderRadius = 3
        Me.pb16.BufferColor = System.Drawing.Color.Empty
        Me.pb16.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb16.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb16.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb16.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb16.Location = New System.Drawing.Point(152, 170)
        Me.pb16.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb16.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb16.Name = "pb16"
        Me.pb16.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb16.Size = New System.Drawing.Size(6, 73)
        Me.pb16.TabIndex = 27
        Me.pb16.TextColorOnBar = System.Drawing.Color.White
        Me.pb16.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb16.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb16.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb16.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb16.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb16.Value = 12.0!
        '
        'pb17
        '
        Me.pb17.BackColor = System.Drawing.Color.Transparent
        Me.pb17.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb17.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb17.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb17.BorderRadius = 3
        Me.pb17.BufferColor = System.Drawing.Color.Empty
        Me.pb17.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb17.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb17.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb17.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb17.Location = New System.Drawing.Point(159, 170)
        Me.pb17.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb17.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb17.Name = "pb17"
        Me.pb17.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb17.Size = New System.Drawing.Size(6, 73)
        Me.pb17.TabIndex = 28
        Me.pb17.TextColorOnBar = System.Drawing.Color.White
        Me.pb17.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb17.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb17.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb17.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb17.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb17.Value = 15.0!
        '
        'pb18
        '
        Me.pb18.BackColor = System.Drawing.Color.Transparent
        Me.pb18.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb18.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb18.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb18.BorderRadius = 3
        Me.pb18.BufferColor = System.Drawing.Color.Empty
        Me.pb18.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb18.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb18.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb18.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb18.Location = New System.Drawing.Point(168, 170)
        Me.pb18.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb18.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb18.Name = "pb18"
        Me.pb18.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb18.Size = New System.Drawing.Size(6, 73)
        Me.pb18.TabIndex = 29
        Me.pb18.TextColorOnBar = System.Drawing.Color.White
        Me.pb18.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb18.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb18.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb18.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb18.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb18.Value = 25.0!
        '
        'pb19
        '
        Me.pb19.BackColor = System.Drawing.Color.Transparent
        Me.pb19.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb19.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb19.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb19.BorderRadius = 3
        Me.pb19.BufferColor = System.Drawing.Color.Empty
        Me.pb19.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb19.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb19.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb19.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb19.Location = New System.Drawing.Point(177, 170)
        Me.pb19.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb19.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb19.Name = "pb19"
        Me.pb19.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb19.Size = New System.Drawing.Size(6, 73)
        Me.pb19.TabIndex = 30
        Me.pb19.TextColorOnBar = System.Drawing.Color.White
        Me.pb19.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb19.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb19.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb19.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb19.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb19.Value = 38.0!
        '
        'pb20
        '
        Me.pb20.BackColor = System.Drawing.Color.Transparent
        Me.pb20.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb20.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb20.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb20.BorderRadius = 3
        Me.pb20.BufferColor = System.Drawing.Color.Empty
        Me.pb20.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb20.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb20.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb20.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb20.Location = New System.Drawing.Point(185, 170)
        Me.pb20.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb20.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb20.Name = "pb20"
        Me.pb20.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb20.Size = New System.Drawing.Size(6, 73)
        Me.pb20.TabIndex = 31
        Me.pb20.TextColorOnBar = System.Drawing.Color.White
        Me.pb20.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb20.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb20.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb20.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb20.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb20.Value = 45.0!
        '
        'pb21
        '
        Me.pb21.BackColor = System.Drawing.Color.Transparent
        Me.pb21.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb21.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb21.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb21.BorderRadius = 3
        Me.pb21.BufferColor = System.Drawing.Color.Empty
        Me.pb21.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb21.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb21.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb21.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb21.Location = New System.Drawing.Point(193, 170)
        Me.pb21.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb21.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb21.Name = "pb21"
        Me.pb21.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb21.Size = New System.Drawing.Size(6, 73)
        Me.pb21.TabIndex = 32
        Me.pb21.TextColorOnBar = System.Drawing.Color.White
        Me.pb21.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb21.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb21.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb21.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb21.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb21.Value = 43.0!
        '
        'pb22
        '
        Me.pb22.BackColor = System.Drawing.Color.Transparent
        Me.pb22.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb22.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb22.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb22.BorderRadius = 3
        Me.pb22.BufferColor = System.Drawing.Color.Empty
        Me.pb22.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb22.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb22.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb22.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb22.Location = New System.Drawing.Point(201, 170)
        Me.pb22.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb22.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb22.Name = "pb22"
        Me.pb22.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb22.Size = New System.Drawing.Size(6, 73)
        Me.pb22.TabIndex = 33
        Me.pb22.TextColorOnBar = System.Drawing.Color.White
        Me.pb22.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb22.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb22.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb22.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb22.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb22.Value = 33.0!
        '
        'pb23
        '
        Me.pb23.BackColor = System.Drawing.Color.Transparent
        Me.pb23.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb23.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb23.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb23.BorderRadius = 3
        Me.pb23.BufferColor = System.Drawing.Color.Empty
        Me.pb23.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb23.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb23.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb23.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb23.Location = New System.Drawing.Point(210, 170)
        Me.pb23.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb23.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb23.Name = "pb23"
        Me.pb23.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb23.Size = New System.Drawing.Size(6, 73)
        Me.pb23.TabIndex = 34
        Me.pb23.TextColorOnBar = System.Drawing.Color.White
        Me.pb23.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb23.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb23.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb23.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb23.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb23.Value = 21.0!
        '
        'pb24
        '
        Me.pb24.BackColor = System.Drawing.Color.Transparent
        Me.pb24.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb24.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb24.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb24.BorderRadius = 3
        Me.pb24.BufferColor = System.Drawing.Color.Empty
        Me.pb24.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb24.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb24.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb24.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb24.Location = New System.Drawing.Point(218, 170)
        Me.pb24.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb24.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb24.Name = "pb24"
        Me.pb24.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb24.Size = New System.Drawing.Size(6, 73)
        Me.pb24.TabIndex = 35
        Me.pb24.TextColorOnBar = System.Drawing.Color.White
        Me.pb24.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb24.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb24.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb24.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb24.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb24.Value = 15.0!
        '
        'pb25
        '
        Me.pb25.BackColor = System.Drawing.Color.Transparent
        Me.pb25.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb25.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb25.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb25.BorderRadius = 3
        Me.pb25.BufferColor = System.Drawing.Color.Empty
        Me.pb25.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb25.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb25.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb25.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb25.Location = New System.Drawing.Point(226, 170)
        Me.pb25.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb25.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb25.Name = "pb25"
        Me.pb25.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb25.Size = New System.Drawing.Size(6, 73)
        Me.pb25.TabIndex = 36
        Me.pb25.TextColorOnBar = System.Drawing.Color.White
        Me.pb25.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb25.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb25.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb25.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb25.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb25.Value = 15.0!
        '
        'pb26
        '
        Me.pb26.BackColor = System.Drawing.Color.Transparent
        Me.pb26.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb26.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb26.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb26.BorderRadius = 3
        Me.pb26.BufferColor = System.Drawing.Color.Empty
        Me.pb26.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb26.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb26.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb26.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb26.Location = New System.Drawing.Point(235, 170)
        Me.pb26.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb26.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb26.Name = "pb26"
        Me.pb26.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb26.Size = New System.Drawing.Size(6, 73)
        Me.pb26.TabIndex = 37
        Me.pb26.TextColorOnBar = System.Drawing.Color.White
        Me.pb26.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb26.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb26.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb26.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb26.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb26.Value = 19.0!
        '
        'pb27
        '
        Me.pb27.BackColor = System.Drawing.Color.Transparent
        Me.pb27.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb27.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb27.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb27.BorderRadius = 3
        Me.pb27.BufferColor = System.Drawing.Color.Empty
        Me.pb27.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb27.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb27.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb27.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb27.Location = New System.Drawing.Point(243, 170)
        Me.pb27.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb27.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb27.Name = "pb27"
        Me.pb27.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb27.Size = New System.Drawing.Size(6, 73)
        Me.pb27.TabIndex = 38
        Me.pb27.TextColorOnBar = System.Drawing.Color.White
        Me.pb27.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb27.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb27.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb27.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb27.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb27.Value = 20.0!
        '
        'pb28
        '
        Me.pb28.BackColor = System.Drawing.Color.Transparent
        Me.pb28.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb28.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb28.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb28.BorderRadius = 3
        Me.pb28.BufferColor = System.Drawing.Color.Empty
        Me.pb28.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb28.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb28.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb28.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb28.Location = New System.Drawing.Point(251, 170)
        Me.pb28.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb28.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb28.Name = "pb28"
        Me.pb28.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb28.Size = New System.Drawing.Size(6, 73)
        Me.pb28.TabIndex = 39
        Me.pb28.TextColorOnBar = System.Drawing.Color.White
        Me.pb28.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb28.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb28.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb28.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb28.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb28.Value = 15.0!
        '
        'pb29
        '
        Me.pb29.BackColor = System.Drawing.Color.Transparent
        Me.pb29.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb29.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb29.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb29.BorderRadius = 3
        Me.pb29.BufferColor = System.Drawing.Color.Empty
        Me.pb29.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb29.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb29.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb29.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb29.Location = New System.Drawing.Point(260, 170)
        Me.pb29.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb29.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb29.Name = "pb29"
        Me.pb29.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb29.Size = New System.Drawing.Size(6, 73)
        Me.pb29.TabIndex = 40
        Me.pb29.TextColorOnBar = System.Drawing.Color.White
        Me.pb29.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb29.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb29.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb29.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb29.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb29.Value = 7.0!
        '
        'pb30
        '
        Me.pb30.BackColor = System.Drawing.Color.Transparent
        Me.pb30.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb30.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb30.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb30.BorderRadius = 3
        Me.pb30.BufferColor = System.Drawing.Color.Empty
        Me.pb30.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb30.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb30.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb30.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb30.Location = New System.Drawing.Point(268, 170)
        Me.pb30.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb30.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb30.Name = "pb30"
        Me.pb30.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb30.Size = New System.Drawing.Size(6, 73)
        Me.pb30.TabIndex = 41
        Me.pb30.TextColorOnBar = System.Drawing.Color.White
        Me.pb30.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb30.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb30.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb30.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb30.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb30.Value = 6.0!
        '
        'pb31
        '
        Me.pb31.BackColor = System.Drawing.Color.Transparent
        Me.pb31.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb31.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb31.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb31.BorderRadius = 3
        Me.pb31.BufferColor = System.Drawing.Color.Empty
        Me.pb31.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb31.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb31.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb31.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb31.Location = New System.Drawing.Point(276, 170)
        Me.pb31.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb31.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb31.Name = "pb31"
        Me.pb31.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb31.Size = New System.Drawing.Size(6, 73)
        Me.pb31.TabIndex = 42
        Me.pb31.TextColorOnBar = System.Drawing.Color.White
        Me.pb31.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb31.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb31.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb31.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb31.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb31.Value = 6.0!
        '
        'pb32
        '
        Me.pb32.BackColor = System.Drawing.Color.Transparent
        Me.pb32.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb32.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb32.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb32.BorderRadius = 3
        Me.pb32.BufferColor = System.Drawing.Color.Empty
        Me.pb32.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb32.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb32.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb32.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb32.Location = New System.Drawing.Point(285, 170)
        Me.pb32.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb32.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb32.Name = "pb32"
        Me.pb32.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb32.Size = New System.Drawing.Size(6, 73)
        Me.pb32.TabIndex = 43
        Me.pb32.TextColorOnBar = System.Drawing.Color.White
        Me.pb32.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb32.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb32.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb32.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb32.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb32.Value = 15.0!
        '
        'pb33
        '
        Me.pb33.BackColor = System.Drawing.Color.Transparent
        Me.pb33.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb33.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb33.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb33.BorderRadius = 3
        Me.pb33.BufferColor = System.Drawing.Color.Empty
        Me.pb33.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb33.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb33.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb33.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb33.Location = New System.Drawing.Point(293, 170)
        Me.pb33.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb33.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb33.Name = "pb33"
        Me.pb33.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb33.Size = New System.Drawing.Size(6, 73)
        Me.pb33.TabIndex = 44
        Me.pb33.TextColorOnBar = System.Drawing.Color.White
        Me.pb33.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb33.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb33.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb33.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb33.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb33.Value = 29.0!
        '
        'pb34
        '
        Me.pb34.BackColor = System.Drawing.Color.Transparent
        Me.pb34.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb34.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb34.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb34.BorderRadius = 3
        Me.pb34.BufferColor = System.Drawing.Color.Empty
        Me.pb34.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb34.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb34.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb34.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb34.Location = New System.Drawing.Point(301, 170)
        Me.pb34.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb34.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb34.Name = "pb34"
        Me.pb34.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb34.Size = New System.Drawing.Size(6, 73)
        Me.pb34.TabIndex = 45
        Me.pb34.TextColorOnBar = System.Drawing.Color.White
        Me.pb34.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb34.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb34.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb34.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb34.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb34.Value = 38.0!
        '
        'pb35
        '
        Me.pb35.BackColor = System.Drawing.Color.Transparent
        Me.pb35.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb35.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pb35.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pb35.BorderRadius = 3
        Me.pb35.BufferColor = System.Drawing.Color.Empty
        Me.pb35.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pb35.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pb35.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pb35.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pb35.Location = New System.Drawing.Point(309, 170)
        Me.pb35.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pb35.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pb35.Name = "pb35"
        Me.pb35.Orientation = monstermcGuiDll.MProgressOrientation.Vertical
        Me.pb35.Size = New System.Drawing.Size(6, 73)
        Me.pb35.TabIndex = 46
        Me.pb35.TextColorOnBar = System.Drawing.Color.White
        Me.pb35.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pb35.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pb35.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pb35.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pb35.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pb35.Value = 39.0!
        '
        'lblPg
        '
        Me.lblPg.AnimationColor = System.Drawing.Color.Empty
        Me.lblPg.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPg.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPg.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPg.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPg.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblPg.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblPg.GlowColor = System.Drawing.Color.Empty
        Me.lblPg.HighlightColor = System.Drawing.Color.Empty
        Me.lblPg.LineColor = System.Drawing.Color.Empty
        Me.lblPg.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPg.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPg.Location = New System.Drawing.Point(19, 250)
        Me.lblPg.Name = "lblPg"
        Me.lblPg.OutlineColor = System.Drawing.Color.Empty
        Me.lblPg.ShadowColor = System.Drawing.Color.Empty
        Me.lblPg.Size = New System.Drawing.Size(286, 16)
        Me.lblPg.TabIndex = 47
        Me.lblPg.Text = "Last 36 replies"
        Me.lblPg.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPg.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPg.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPg.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPg.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardInfo
        '
        Me.cardInfo.BackColor = System.Drawing.Color.Transparent
        Me.cardInfo.BorderColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(54, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cardInfo.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardInfo.BorderRadius = 16
        Me.cardInfo.Controls.Add(Me.lblInfoT)
        Me.cardInfo.Controls.Add(Me.lblIk0)
        Me.cardInfo.Controls.Add(Me.lblIv0)
        Me.cardInfo.Controls.Add(Me.lblIk1)
        Me.cardInfo.Controls.Add(Me.lblIv1)
        Me.cardInfo.Controls.Add(Me.lblIk2)
        Me.cardInfo.Controls.Add(Me.lblIv2)
        Me.cardInfo.Controls.Add(Me.lblIk3)
        Me.cardInfo.Controls.Add(Me.lblIv3)
        Me.cardInfo.Controls.Add(Me.lblIk4)
        Me.cardInfo.Controls.Add(Me.lblIv4)
        Me.cardInfo.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cardInfo.FillGradientColor = System.Drawing.Color.Empty
        Me.cardInfo.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardInfo.HoverFillColor = System.Drawing.Color.Empty
        Me.cardInfo.Location = New System.Drawing.Point(862, 310)
        Me.cardInfo.Name = "cardInfo"
        Me.cardInfo.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardInfo.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardInfo.Size = New System.Drawing.Size(324, 198)
        Me.cardInfo.TabIndex = 3
        '
        'lblInfoT
        '
        Me.lblInfoT.AnimationColor = System.Drawing.Color.Empty
        Me.lblInfoT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblInfoT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblInfoT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblInfoT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblInfoT.Font = New System.Drawing.Font("Segoe UI", 12.5!, System.Drawing.FontStyle.Bold)
        Me.lblInfoT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lblInfoT.GlowColor = System.Drawing.Color.Empty
        Me.lblInfoT.HighlightColor = System.Drawing.Color.Empty
        Me.lblInfoT.LineColor = System.Drawing.Color.Empty
        Me.lblInfoT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblInfoT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblInfoT.Location = New System.Drawing.Point(19, 10)
        Me.lblInfoT.Name = "lblInfoT"
        Me.lblInfoT.OutlineColor = System.Drawing.Color.Empty
        Me.lblInfoT.ShadowColor = System.Drawing.Color.Empty
        Me.lblInfoT.Size = New System.Drawing.Size(189, 23)
        Me.lblInfoT.TabIndex = 0
        Me.lblInfoT.Text = "This connection"
        Me.lblInfoT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblInfoT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblInfoT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblInfoT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblInfoT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblIk0
        '
        Me.lblIk0.AnimationColor = System.Drawing.Color.Empty
        Me.lblIk0.BackGradientColor = System.Drawing.Color.Empty
        Me.lblIk0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblIk0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblIk0.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblIk0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblIk0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblIk0.GlowColor = System.Drawing.Color.Empty
        Me.lblIk0.HighlightColor = System.Drawing.Color.Empty
        Me.lblIk0.LineColor = System.Drawing.Color.Empty
        Me.lblIk0.LineGradientColor = System.Drawing.Color.Empty
        Me.lblIk0.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblIk0.Location = New System.Drawing.Point(19, 40)
        Me.lblIk0.Name = "lblIk0"
        Me.lblIk0.OutlineColor = System.Drawing.Color.Empty
        Me.lblIk0.ShadowColor = System.Drawing.Color.Empty
        Me.lblIk0.Size = New System.Drawing.Size(86, 23)
        Me.lblIk0.TabIndex = 1
        Me.lblIk0.Text = "IP address"
        Me.lblIk0.TextGradientColor = System.Drawing.Color.Empty
        Me.lblIk0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblIk0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblIk0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblIk0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblIv0
        '
        Me.lblIv0.AnimationColor = System.Drawing.Color.Empty
        Me.lblIv0.BackGradientColor = System.Drawing.Color.Empty
        Me.lblIv0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblIv0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblIv0.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblIv0.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblIv0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lblIv0.GlowColor = System.Drawing.Color.Empty
        Me.lblIv0.HighlightColor = System.Drawing.Color.Empty
        Me.lblIv0.LineColor = System.Drawing.Color.Empty
        Me.lblIv0.LineGradientColor = System.Drawing.Color.Empty
        Me.lblIv0.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblIv0.Location = New System.Drawing.Point(111, 40)
        Me.lblIv0.Name = "lblIv0"
        Me.lblIv0.OutlineColor = System.Drawing.Color.Empty
        Me.lblIv0.ShadowColor = System.Drawing.Color.Empty
        Me.lblIv0.Size = New System.Drawing.Size(194, 23)
        Me.lblIv0.TabIndex = 2
        Me.lblIv0.Text = "192.168.1.14"
        Me.lblIv0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblIv0.TextGradientColor = System.Drawing.Color.Empty
        Me.lblIv0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblIv0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblIv0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblIv0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblIk1
        '
        Me.lblIk1.AnimationColor = System.Drawing.Color.Empty
        Me.lblIk1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblIk1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblIk1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblIk1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblIk1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblIk1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblIk1.GlowColor = System.Drawing.Color.Empty
        Me.lblIk1.HighlightColor = System.Drawing.Color.Empty
        Me.lblIk1.LineColor = System.Drawing.Color.Empty
        Me.lblIk1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblIk1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblIk1.Location = New System.Drawing.Point(19, 69)
        Me.lblIk1.Name = "lblIk1"
        Me.lblIk1.OutlineColor = System.Drawing.Color.Empty
        Me.lblIk1.ShadowColor = System.Drawing.Color.Empty
        Me.lblIk1.Size = New System.Drawing.Size(86, 23)
        Me.lblIk1.TabIndex = 3
        Me.lblIk1.Text = "Gateway"
        Me.lblIk1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblIk1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblIk1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblIk1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblIk1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblIv1
        '
        Me.lblIv1.AnimationColor = System.Drawing.Color.Empty
        Me.lblIv1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblIv1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblIv1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblIv1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblIv1.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblIv1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lblIv1.GlowColor = System.Drawing.Color.Empty
        Me.lblIv1.HighlightColor = System.Drawing.Color.Empty
        Me.lblIv1.LineColor = System.Drawing.Color.Empty
        Me.lblIv1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblIv1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblIv1.Location = New System.Drawing.Point(111, 69)
        Me.lblIv1.Name = "lblIv1"
        Me.lblIv1.OutlineColor = System.Drawing.Color.Empty
        Me.lblIv1.ShadowColor = System.Drawing.Color.Empty
        Me.lblIv1.Size = New System.Drawing.Size(194, 23)
        Me.lblIv1.TabIndex = 4
        Me.lblIv1.Text = "192.168.1.1"
        Me.lblIv1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblIv1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblIv1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblIv1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblIv1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblIv1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblIk2
        '
        Me.lblIk2.AnimationColor = System.Drawing.Color.Empty
        Me.lblIk2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblIk2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblIk2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblIk2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblIk2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblIk2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblIk2.GlowColor = System.Drawing.Color.Empty
        Me.lblIk2.HighlightColor = System.Drawing.Color.Empty
        Me.lblIk2.LineColor = System.Drawing.Color.Empty
        Me.lblIk2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblIk2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblIk2.Location = New System.Drawing.Point(19, 99)
        Me.lblIk2.Name = "lblIk2"
        Me.lblIk2.OutlineColor = System.Drawing.Color.Empty
        Me.lblIk2.ShadowColor = System.Drawing.Color.Empty
        Me.lblIk2.Size = New System.Drawing.Size(86, 23)
        Me.lblIk2.TabIndex = 5
        Me.lblIk2.Text = "DNS"
        Me.lblIk2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblIk2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblIk2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblIk2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblIk2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblIv2
        '
        Me.lblIv2.AnimationColor = System.Drawing.Color.Empty
        Me.lblIv2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblIv2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblIv2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblIv2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblIv2.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblIv2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lblIv2.GlowColor = System.Drawing.Color.Empty
        Me.lblIv2.HighlightColor = System.Drawing.Color.Empty
        Me.lblIv2.LineColor = System.Drawing.Color.Empty
        Me.lblIv2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblIv2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblIv2.Location = New System.Drawing.Point(111, 99)
        Me.lblIv2.Name = "lblIv2"
        Me.lblIv2.OutlineColor = System.Drawing.Color.Empty
        Me.lblIv2.ShadowColor = System.Drawing.Color.Empty
        Me.lblIv2.Size = New System.Drawing.Size(194, 23)
        Me.lblIv2.TabIndex = 6
        Me.lblIv2.Text = "1.1.1.1  /  8.8.8.8"
        Me.lblIv2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblIv2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblIv2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblIv2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblIv2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblIv2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblIk3
        '
        Me.lblIk3.AnimationColor = System.Drawing.Color.Empty
        Me.lblIk3.BackGradientColor = System.Drawing.Color.Empty
        Me.lblIk3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblIk3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblIk3.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblIk3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblIk3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblIk3.GlowColor = System.Drawing.Color.Empty
        Me.lblIk3.HighlightColor = System.Drawing.Color.Empty
        Me.lblIk3.LineColor = System.Drawing.Color.Empty
        Me.lblIk3.LineGradientColor = System.Drawing.Color.Empty
        Me.lblIk3.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblIk3.Location = New System.Drawing.Point(19, 128)
        Me.lblIk3.Name = "lblIk3"
        Me.lblIk3.OutlineColor = System.Drawing.Color.Empty
        Me.lblIk3.ShadowColor = System.Drawing.Color.Empty
        Me.lblIk3.Size = New System.Drawing.Size(86, 23)
        Me.lblIk3.TabIndex = 7
        Me.lblIk3.Text = "MAC"
        Me.lblIk3.TextGradientColor = System.Drawing.Color.Empty
        Me.lblIk3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblIk3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblIk3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblIk3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblIv3
        '
        Me.lblIv3.AnimationColor = System.Drawing.Color.Empty
        Me.lblIv3.BackGradientColor = System.Drawing.Color.Empty
        Me.lblIv3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblIv3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblIv3.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblIv3.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblIv3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lblIv3.GlowColor = System.Drawing.Color.Empty
        Me.lblIv3.HighlightColor = System.Drawing.Color.Empty
        Me.lblIv3.LineColor = System.Drawing.Color.Empty
        Me.lblIv3.LineGradientColor = System.Drawing.Color.Empty
        Me.lblIv3.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblIv3.Location = New System.Drawing.Point(111, 128)
        Me.lblIv3.Name = "lblIv3"
        Me.lblIv3.OutlineColor = System.Drawing.Color.Empty
        Me.lblIv3.ShadowColor = System.Drawing.Color.Empty
        Me.lblIv3.Size = New System.Drawing.Size(194, 23)
        Me.lblIv3.TabIndex = 8
        Me.lblIv3.Text = "3C:22:FB:9A:51:07"
        Me.lblIv3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblIv3.TextGradientColor = System.Drawing.Color.Empty
        Me.lblIv3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblIv3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblIv3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblIv3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblIk4
        '
        Me.lblIk4.AnimationColor = System.Drawing.Color.Empty
        Me.lblIk4.BackGradientColor = System.Drawing.Color.Empty
        Me.lblIk4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblIk4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblIk4.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblIk4.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblIk4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblIk4.GlowColor = System.Drawing.Color.Empty
        Me.lblIk4.HighlightColor = System.Drawing.Color.Empty
        Me.lblIk4.LineColor = System.Drawing.Color.Empty
        Me.lblIk4.LineGradientColor = System.Drawing.Color.Empty
        Me.lblIk4.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblIk4.Location = New System.Drawing.Point(19, 158)
        Me.lblIk4.Name = "lblIk4"
        Me.lblIk4.OutlineColor = System.Drawing.Color.Empty
        Me.lblIk4.ShadowColor = System.Drawing.Color.Empty
        Me.lblIk4.Size = New System.Drawing.Size(86, 23)
        Me.lblIk4.TabIndex = 9
        Me.lblIk4.Text = "Public IP"
        Me.lblIk4.TextGradientColor = System.Drawing.Color.Empty
        Me.lblIk4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblIk4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblIk4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblIk4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblIv4
        '
        Me.lblIv4.AnimationColor = System.Drawing.Color.Empty
        Me.lblIv4.BackGradientColor = System.Drawing.Color.Empty
        Me.lblIv4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblIv4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblIv4.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblIv4.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblIv4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lblIv4.GlowColor = System.Drawing.Color.Empty
        Me.lblIv4.HighlightColor = System.Drawing.Color.Empty
        Me.lblIv4.LineColor = System.Drawing.Color.Empty
        Me.lblIv4.LineGradientColor = System.Drawing.Color.Empty
        Me.lblIv4.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblIv4.Location = New System.Drawing.Point(111, 158)
        Me.lblIv4.Name = "lblIv4"
        Me.lblIv4.OutlineColor = System.Drawing.Color.Empty
        Me.lblIv4.ShadowColor = System.Drawing.Color.Empty
        Me.lblIv4.Size = New System.Drawing.Size(194, 23)
        Me.lblIv4.TabIndex = 10
        Me.lblIv4.Text = "84.235.12.201"
        Me.lblIv4.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblIv4.TextGradientColor = System.Drawing.Color.Empty
        Me.lblIv4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblIv4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblIv4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblIv4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardTraf
        '
        Me.cardTraf.BackColor = System.Drawing.Color.Transparent
        Me.cardTraf.BorderColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(54, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cardTraf.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardTraf.BorderRadius = 16
        Me.cardTraf.Controls.Add(Me.lblTrT)
        Me.cardTraf.Controls.Add(Me.lblTr0)
        Me.cardTraf.Controls.Add(Me.lblTv0)
        Me.cardTraf.Controls.Add(Me.pbTr0)
        Me.cardTraf.Controls.Add(Me.lblTr1)
        Me.cardTraf.Controls.Add(Me.lblTv1)
        Me.cardTraf.Controls.Add(Me.pbTr1)
        Me.cardTraf.Controls.Add(Me.lblTrF)
        Me.cardTraf.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cardTraf.FillGradientColor = System.Drawing.Color.Empty
        Me.cardTraf.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardTraf.HoverFillColor = System.Drawing.Color.Empty
        Me.cardTraf.Location = New System.Drawing.Point(862, 522)
        Me.cardTraf.Name = "cardTraf"
        Me.cardTraf.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardTraf.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardTraf.Size = New System.Drawing.Size(324, 165)
        Me.cardTraf.TabIndex = 4
        '
        'lblTrT
        '
        Me.lblTrT.AnimationColor = System.Drawing.Color.Empty
        Me.lblTrT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTrT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTrT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTrT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTrT.Font = New System.Drawing.Font("Segoe UI", 12.5!, System.Drawing.FontStyle.Bold)
        Me.lblTrT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lblTrT.GlowColor = System.Drawing.Color.Empty
        Me.lblTrT.HighlightColor = System.Drawing.Color.Empty
        Me.lblTrT.LineColor = System.Drawing.Color.Empty
        Me.lblTrT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTrT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTrT.Location = New System.Drawing.Point(19, 10)
        Me.lblTrT.Name = "lblTrT"
        Me.lblTrT.OutlineColor = System.Drawing.Color.Empty
        Me.lblTrT.ShadowColor = System.Drawing.Color.Empty
        Me.lblTrT.Size = New System.Drawing.Size(189, 23)
        Me.lblTrT.TabIndex = 0
        Me.lblTrT.Text = "Traffic"
        Me.lblTrT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTrT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTrT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTrT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTrT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTr0
        '
        Me.lblTr0.AnimationColor = System.Drawing.Color.Empty
        Me.lblTr0.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTr0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTr0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTr0.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTr0.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblTr0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lblTr0.GlowColor = System.Drawing.Color.Empty
        Me.lblTr0.HighlightColor = System.Drawing.Color.Empty
        Me.lblTr0.LineColor = System.Drawing.Color.Empty
        Me.lblTr0.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTr0.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTr0.Location = New System.Drawing.Point(19, 43)
        Me.lblTr0.Name = "lblTr0"
        Me.lblTr0.OutlineColor = System.Drawing.Color.Empty
        Me.lblTr0.ShadowColor = System.Drawing.Color.Empty
        Me.lblTr0.Size = New System.Drawing.Size(77, 21)
        Me.lblTr0.TabIndex = 1
        Me.lblTr0.Text = "Download"
        Me.lblTr0.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTr0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTr0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTr0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTr0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTv0
        '
        Me.lblTv0.AnimationColor = System.Drawing.Color.Empty
        Me.lblTv0.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTv0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTv0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTv0.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTv0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblTv0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lblTv0.GlowColor = System.Drawing.Color.Empty
        Me.lblTv0.HighlightColor = System.Drawing.Color.Empty
        Me.lblTv0.LineColor = System.Drawing.Color.Empty
        Me.lblTv0.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTv0.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTv0.Location = New System.Drawing.Point(216, 43)
        Me.lblTv0.Name = "lblTv0"
        Me.lblTv0.OutlineColor = System.Drawing.Color.Empty
        Me.lblTv0.ShadowColor = System.Drawing.Color.Empty
        Me.lblTv0.Size = New System.Drawing.Size(89, 21)
        Me.lblTv0.TabIndex = 2
        Me.lblTv0.Text = "248 Mbps"
        Me.lblTv0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTv0.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTv0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTv0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTv0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTv0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pbTr0
        '
        Me.pbTr0.BackColor = System.Drawing.Color.Transparent
        Me.pbTr0.BarColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.pbTr0.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.pbTr0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pbTr0.BorderRadius = 6
        Me.pbTr0.BufferColor = System.Drawing.Color.Empty
        Me.pbTr0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pbTr0.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pbTr0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pbTr0.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pbTr0.Location = New System.Drawing.Point(19, 68)
        Me.pbTr0.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbTr0.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pbTr0.Name = "pbTr0"
        Me.pbTr0.Shimmer = True
        Me.pbTr0.Size = New System.Drawing.Size(286, 10)
        Me.pbTr0.TabIndex = 3
        Me.pbTr0.TextColorOnBar = System.Drawing.Color.White
        Me.pbTr0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pbTr0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pbTr0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pbTr0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbTr0.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pbTr0.Value = 72.0!
        '
        'lblTr1
        '
        Me.lblTr1.AnimationColor = System.Drawing.Color.Empty
        Me.lblTr1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTr1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTr1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTr1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTr1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblTr1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lblTr1.GlowColor = System.Drawing.Color.Empty
        Me.lblTr1.HighlightColor = System.Drawing.Color.Empty
        Me.lblTr1.LineColor = System.Drawing.Color.Empty
        Me.lblTr1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTr1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTr1.Location = New System.Drawing.Point(19, 87)
        Me.lblTr1.Name = "lblTr1"
        Me.lblTr1.OutlineColor = System.Drawing.Color.Empty
        Me.lblTr1.ShadowColor = System.Drawing.Color.Empty
        Me.lblTr1.Size = New System.Drawing.Size(77, 21)
        Me.lblTr1.TabIndex = 4
        Me.lblTr1.Text = "Upload"
        Me.lblTr1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTr1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTr1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTr1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTr1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTv1
        '
        Me.lblTv1.AnimationColor = System.Drawing.Color.Empty
        Me.lblTv1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTv1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTv1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTv1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTv1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblTv1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.lblTv1.GlowColor = System.Drawing.Color.Empty
        Me.lblTv1.HighlightColor = System.Drawing.Color.Empty
        Me.lblTv1.LineColor = System.Drawing.Color.Empty
        Me.lblTv1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTv1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTv1.Location = New System.Drawing.Point(216, 87)
        Me.lblTv1.Name = "lblTv1"
        Me.lblTv1.OutlineColor = System.Drawing.Color.Empty
        Me.lblTv1.ShadowColor = System.Drawing.Color.Empty
        Me.lblTv1.Size = New System.Drawing.Size(89, 21)
        Me.lblTv1.TabIndex = 5
        Me.lblTv1.Text = "46 Mbps"
        Me.lblTv1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTv1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTv1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTv1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTv1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTv1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pbTr1
        '
        Me.pbTr1.BackColor = System.Drawing.Color.Transparent
        Me.pbTr1.BarColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pbTr1.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        Me.pbTr1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pbTr1.BorderRadius = 6
        Me.pbTr1.BufferColor = System.Drawing.Color.Empty
        Me.pbTr1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pbTr1.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pbTr1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pbTr1.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pbTr1.Location = New System.Drawing.Point(19, 111)
        Me.pbTr1.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbTr1.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pbTr1.Name = "pbTr1"
        Me.pbTr1.Shimmer = True
        Me.pbTr1.Size = New System.Drawing.Size(286, 10)
        Me.pbTr1.TabIndex = 6
        Me.pbTr1.TextColorOnBar = System.Drawing.Color.White
        Me.pbTr1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pbTr1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pbTr1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pbTr1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbTr1.TrackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.pbTr1.Value = 34.0!
        '
        'lblTrF
        '
        Me.lblTrF.AnimationColor = System.Drawing.Color.Empty
        Me.lblTrF.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTrF.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTrF.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTrF.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTrF.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTrF.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblTrF.GlowColor = System.Drawing.Color.Empty
        Me.lblTrF.HighlightColor = System.Drawing.Color.Empty
        Me.lblTrF.LineColor = System.Drawing.Color.Empty
        Me.lblTrF.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTrF.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTrF.Location = New System.Drawing.Point(19, 132)
        Me.lblTrF.Name = "lblTrF"
        Me.lblTrF.OutlineColor = System.Drawing.Color.Empty
        Me.lblTrF.ShadowColor = System.Drawing.Color.Empty
        Me.lblTrF.Size = New System.Drawing.Size(286, 17)
        Me.lblTrF.TabIndex = 7
        Me.lblTrF.Text = "Session total  -  3.4 GB down  /  412 MB up"
        Me.lblTrF.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblTrF.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTrF.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTrF.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTrF.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTrF.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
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
        'FormNetTools
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(16, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1200, 745)
        Me.Controls.Add(Me.bg)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormNetTools"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Net Tools"
        Me.bg.ResumeLayout(False)
        Me.header.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.rail.ResumeLayout(False)
        Me.cardAd.ResumeLayout(False)
        Me.cardScan.ResumeLayout(False)
        Me.rw0.ResumeLayout(False)
        Me.rw1.ResumeLayout(False)
        Me.rw2.ResumeLayout(False)
        Me.rw3.ResumeLayout(False)
        Me.rw4.ResumeLayout(False)
        Me.rw5.ResumeLayout(False)
        Me.rw6.ResumeLayout(False)
        Me.rw7.ResumeLayout(False)
        Me.rw8.ResumeLayout(False)
        Me.cardPing.ResumeLayout(False)
        Me.cardInfo.ResumeLayout(False)
        Me.cardTraf.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents bg As monstermcGuiDll.MGradientPanel
    Friend WithEvents header As monstermcGuiDll.MPanel
    Friend WithEvents avBrand As monstermcGuiDll.MCircleButton
    Friend WithEvents lblBrand As monstermcGuiDll.MLabel
    Friend WithEvents lblBrandSub As monstermcGuiDll.MLabel
    Friend WithEvents pOnline As monstermcGuiDll.MLabel
    Friend WithEvents pAdapter As monstermcGuiDll.MLabel
    Friend WithEvents ctlBox As monstermcGuiDll.MControlBox
    Friend WithEvents pnlRoot As monstermcGuiDll.MContainer
    Friend WithEvents rail As monstermcGuiDll.MPanel
    Friend WithEvents lblTools As monstermcGuiDll.MLabel
    Friend WithEvents nav0 As monstermcGuiDll.MGradientButton
    Friend WithEvents nav1 As monstermcGuiDll.MGradientButton
    Friend WithEvents nav2 As monstermcGuiDll.MGradientButton
    Friend WithEvents nav3 As monstermcGuiDll.MGradientButton
    Friend WithEvents nav4 As monstermcGuiDll.MGradientButton
    Friend WithEvents nav5 As monstermcGuiDll.MGradientButton
    Friend WithEvents nav6 As monstermcGuiDll.MGradientButton
    Friend WithEvents nav7 As monstermcGuiDll.MGradientButton
    Friend WithEvents cardAd As monstermcGuiDll.MPanel
    Friend WithEvents lblAdT As monstermcGuiDll.MLabel
    Friend WithEvents lblAdS As monstermcGuiDll.MLabel
    Friend WithEvents gaSig As monstermcGuiDll.MRadialGauge
    Friend WithEvents cardScan As monstermcGuiDll.MPanel
    Friend WithEvents lblScanT As monstermcGuiDll.MLabel
    Friend WithEvents lblScanS As monstermcGuiDll.MLabel
    Friend WithEvents txtTarget As monstermcGuiDll.MTextBox
    Friend WithEvents lblFromTo As monstermcGuiDll.MLabel
    Friend WithEvents numFrom As monstermcGuiDll.MNumericUpDown
    Friend WithEvents lblDash As monstermcGuiDll.MLabel
    Friend WithEvents numTo As monstermcGuiDll.MNumericUpDown
    Friend WithEvents cmbScan As monstermcGuiDll.MComboBox
    Friend WithEvents chk1 As monstermcGuiDll.MCheckBox
    Friend WithEvents chk2 As monstermcGuiDll.MCheckBox
    Friend WithEvents chk3 As monstermcGuiDll.MCheckBox
    Friend WithEvents lblTo As monstermcGuiDll.MLabel
    Friend WithEvents tbTimeout As monstermcGuiDll.MTrackBar
    Friend WithEvents btnScan As monstermcGuiDll.MGradientButton
    Friend WithEvents btnStop As monstermcGuiDll.MGradientButton
    Friend WithEvents pbScan As monstermcGuiDll.MProgressBar
    Friend WithEvents lblPct As monstermcGuiDll.MLabel
    Friend WithEvents pOpen As monstermcGuiDll.MLabel
    Friend WithEvents pClosed As monstermcGuiDll.MLabel
    Friend WithEvents pFilt As monstermcGuiDll.MLabel
    Friend WithEvents lnkEx0 As monstermcGuiDll.MLinkLabel
    Friend WithEvents lnkEx1 As monstermcGuiDll.MLinkLabel
    Friend WithEvents sepScan As monstermcGuiDll.MHSeparator
    Friend WithEvents hd0 As monstermcGuiDll.MLabel
    Friend WithEvents hd1 As monstermcGuiDll.MLabel
    Friend WithEvents hd2 As monstermcGuiDll.MLabel
    Friend WithEvents hd3 As monstermcGuiDll.MLabel
    Friend WithEvents hd4 As monstermcGuiDll.MLabel
    Friend WithEvents hd5 As monstermcGuiDll.MLabel
    Friend WithEvents rw0 As monstermcGuiDll.MPanel
    Friend WithEvents pt0 As monstermcGuiDll.MLabel
    Friend WithEvents st0 As monstermcGuiDll.MLabel
    Friend WithEvents sv0 As monstermcGuiDll.MLabel
    Friend WithEvents pr0 As monstermcGuiDll.MLabel
    Friend WithEvents lt0 As monstermcGuiDll.MLabel
    Friend WithEvents bn0 As monstermcGuiDll.MLabel
    Friend WithEvents rw1 As monstermcGuiDll.MPanel
    Friend WithEvents pt1 As monstermcGuiDll.MLabel
    Friend WithEvents st1 As monstermcGuiDll.MLabel
    Friend WithEvents sv1 As monstermcGuiDll.MLabel
    Friend WithEvents pr1 As monstermcGuiDll.MLabel
    Friend WithEvents lt1 As monstermcGuiDll.MLabel
    Friend WithEvents bn1 As monstermcGuiDll.MLabel
    Friend WithEvents rw2 As monstermcGuiDll.MPanel
    Friend WithEvents pt2 As monstermcGuiDll.MLabel
    Friend WithEvents st2 As monstermcGuiDll.MLabel
    Friend WithEvents sv2 As monstermcGuiDll.MLabel
    Friend WithEvents pr2 As monstermcGuiDll.MLabel
    Friend WithEvents lt2 As monstermcGuiDll.MLabel
    Friend WithEvents bn2 As monstermcGuiDll.MLabel
    Friend WithEvents rw3 As monstermcGuiDll.MPanel
    Friend WithEvents pt3 As monstermcGuiDll.MLabel
    Friend WithEvents st3 As monstermcGuiDll.MLabel
    Friend WithEvents sv3 As monstermcGuiDll.MLabel
    Friend WithEvents pr3 As monstermcGuiDll.MLabel
    Friend WithEvents lt3 As monstermcGuiDll.MLabel
    Friend WithEvents bn3 As monstermcGuiDll.MLabel
    Friend WithEvents rw4 As monstermcGuiDll.MPanel
    Friend WithEvents pt4 As monstermcGuiDll.MLabel
    Friend WithEvents st4 As monstermcGuiDll.MLabel
    Friend WithEvents sv4 As monstermcGuiDll.MLabel
    Friend WithEvents pr4 As monstermcGuiDll.MLabel
    Friend WithEvents lt4 As monstermcGuiDll.MLabel
    Friend WithEvents bn4 As monstermcGuiDll.MLabel
    Friend WithEvents rw5 As monstermcGuiDll.MPanel
    Friend WithEvents pt5 As monstermcGuiDll.MLabel
    Friend WithEvents st5 As monstermcGuiDll.MLabel
    Friend WithEvents sv5 As monstermcGuiDll.MLabel
    Friend WithEvents pr5 As monstermcGuiDll.MLabel
    Friend WithEvents lt5 As monstermcGuiDll.MLabel
    Friend WithEvents bn5 As monstermcGuiDll.MLabel
    Friend WithEvents rw6 As monstermcGuiDll.MPanel
    Friend WithEvents pt6 As monstermcGuiDll.MLabel
    Friend WithEvents st6 As monstermcGuiDll.MLabel
    Friend WithEvents sv6 As monstermcGuiDll.MLabel
    Friend WithEvents pr6 As monstermcGuiDll.MLabel
    Friend WithEvents lt6 As monstermcGuiDll.MLabel
    Friend WithEvents bn6 As monstermcGuiDll.MLabel
    Friend WithEvents rw7 As monstermcGuiDll.MPanel
    Friend WithEvents pt7 As monstermcGuiDll.MLabel
    Friend WithEvents st7 As monstermcGuiDll.MLabel
    Friend WithEvents sv7 As monstermcGuiDll.MLabel
    Friend WithEvents pr7 As monstermcGuiDll.MLabel
    Friend WithEvents lt7 As monstermcGuiDll.MLabel
    Friend WithEvents bn7 As monstermcGuiDll.MLabel
    Friend WithEvents rw8 As monstermcGuiDll.MPanel
    Friend WithEvents pt8 As monstermcGuiDll.MLabel
    Friend WithEvents st8 As monstermcGuiDll.MLabel
    Friend WithEvents sv8 As monstermcGuiDll.MLabel
    Friend WithEvents pr8 As monstermcGuiDll.MLabel
    Friend WithEvents lt8 As monstermcGuiDll.MLabel
    Friend WithEvents bn8 As monstermcGuiDll.MLabel
    Friend WithEvents cardPing As monstermcGuiDll.MPanel
    Friend WithEvents lblPingT As monstermcGuiDll.MLabel
    Friend WithEvents pPing As monstermcGuiDll.MLabel
    Friend WithEvents gaPing As monstermcGuiDll.MRadialGauge
    Friend WithEvents lblPk0 As monstermcGuiDll.MLabel
    Friend WithEvents lblPv0 As monstermcGuiDll.MLabel
    Friend WithEvents lblPk1 As monstermcGuiDll.MLabel
    Friend WithEvents lblPv1 As monstermcGuiDll.MLabel
    Friend WithEvents lblPk2 As monstermcGuiDll.MLabel
    Friend WithEvents lblPv2 As monstermcGuiDll.MLabel
    Friend WithEvents lblPk3 As monstermcGuiDll.MLabel
    Friend WithEvents lblPv3 As monstermcGuiDll.MLabel
    Friend WithEvents pb0 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb1 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb2 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb3 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb4 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb5 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb6 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb7 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb8 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb9 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb10 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb11 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb12 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb13 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb14 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb15 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb16 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb17 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb18 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb19 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb20 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb21 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb22 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb23 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb24 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb25 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb26 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb27 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb28 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb29 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb30 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb31 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb32 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb33 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb34 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents pb35 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents lblPg As monstermcGuiDll.MLabel
    Friend WithEvents cardInfo As monstermcGuiDll.MPanel
    Friend WithEvents lblInfoT As monstermcGuiDll.MLabel
    Friend WithEvents lblIk0 As monstermcGuiDll.MLabel
    Friend WithEvents lblIv0 As monstermcGuiDll.MLabel
    Friend WithEvents lblIk1 As monstermcGuiDll.MLabel
    Friend WithEvents lblIv1 As monstermcGuiDll.MLabel
    Friend WithEvents lblIk2 As monstermcGuiDll.MLabel
    Friend WithEvents lblIv2 As monstermcGuiDll.MLabel
    Friend WithEvents lblIk3 As monstermcGuiDll.MLabel
    Friend WithEvents lblIv3 As monstermcGuiDll.MLabel
    Friend WithEvents lblIk4 As monstermcGuiDll.MLabel
    Friend WithEvents lblIv4 As monstermcGuiDll.MLabel
    Friend WithEvents cardTraf As monstermcGuiDll.MPanel
    Friend WithEvents lblTrT As monstermcGuiDll.MLabel
    Friend WithEvents lblTr0 As monstermcGuiDll.MLabel
    Friend WithEvents lblTv0 As monstermcGuiDll.MLabel
    Friend WithEvents pbTr0 As monstermcGuiDll.MProgressBar
    Friend WithEvents lblTr1 As monstermcGuiDll.MLabel
    Friend WithEvents lblTv1 As monstermcGuiDll.MLabel
    Friend WithEvents pbTr1 As monstermcGuiDll.MProgressBar
    Friend WithEvents lblTrF As monstermcGuiDll.MLabel
    Friend WithEvents shadow As monstermcGuiDll.MShadowForm
    Friend WithEvents resizer As monstermcGuiDll.MResizeForm
    Friend WithEvents dragger As monstermcGuiDll.MDragControl
    Friend WithEvents closer As monstermcGuiDll.MCloseForm
End Class