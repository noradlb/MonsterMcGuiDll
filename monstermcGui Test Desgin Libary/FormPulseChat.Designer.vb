' monstermcGui Test Desgin Libary - Design 05: "Pulse Chat" (dark, frameless, no theme frame)
' Window chrome is built from standalone components: MGradientPanel + MPanel header + MControlBox + MShadowForm + MResizeForm + MDragControl + MCloseForm.
' Add a Form named FormPulseChat and replace its Designer file with this one.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormPulseChat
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
        Me.lblBrand = New monstermcGuiDll.MLabel()
        Me.lblBrandSub = New monstermcGuiDll.MLabel()
        Me.avBrand = New monstermcGuiDll.MCircleButton()
        Me.ctlBox = New monstermcGuiDll.MControlBox()
        Me.pnlRoot = New monstermcGuiDll.MContainer()
        Me.rail = New monstermcGuiDll.MPanel()
        Me.nav0 = New monstermcGuiDll.MCircleButton()
        Me.nav1 = New monstermcGuiDll.MCircleButton()
        Me.nav2 = New monstermcGuiDll.MCircleButton()
        Me.nav3 = New monstermcGuiDll.MCircleButton()
        Me.nav4 = New monstermcGuiDll.MCircleButton()
        Me.navMe = New monstermcGuiDll.MCircleButton()
        Me.convs = New monstermcGuiDll.MPanel()
        Me.lblChats = New monstermcGuiDll.MLabel()
        Me.txtSearch = New monstermcGuiDll.MTextBox()
        Me.chipF0 = New monstermcGuiDll.MChip()
        Me.chipF1 = New monstermcGuiDll.MChip()
        Me.chipF2 = New monstermcGuiDll.MChip()
        Me.row0 = New monstermcGuiDll.MPanel()
        Me.av0 = New monstermcGuiDll.MCircleButton()
        Me.nm0 = New monstermcGuiDll.MLabel()
        Me.pv0 = New monstermcGuiDll.MLabel()
        Me.tm0 = New monstermcGuiDll.MLabel()
        Me.bd0 = New monstermcGuiDll.MLabel()
        Me.row1 = New monstermcGuiDll.MPanel()
        Me.av1 = New monstermcGuiDll.MCircleButton()
        Me.nm1 = New monstermcGuiDll.MLabel()
        Me.pv1 = New monstermcGuiDll.MLabel()
        Me.tm1 = New monstermcGuiDll.MLabel()
        Me.row2 = New monstermcGuiDll.MPanel()
        Me.av2 = New monstermcGuiDll.MCircleButton()
        Me.nm2 = New monstermcGuiDll.MLabel()
        Me.pv2 = New monstermcGuiDll.MLabel()
        Me.tm2 = New monstermcGuiDll.MLabel()
        Me.bd2 = New monstermcGuiDll.MLabel()
        Me.row3 = New monstermcGuiDll.MPanel()
        Me.av3 = New monstermcGuiDll.MCircleButton()
        Me.nm3 = New monstermcGuiDll.MLabel()
        Me.pv3 = New monstermcGuiDll.MLabel()
        Me.tm3 = New monstermcGuiDll.MLabel()
        Me.row4 = New monstermcGuiDll.MPanel()
        Me.av4 = New monstermcGuiDll.MCircleButton()
        Me.nm4 = New monstermcGuiDll.MLabel()
        Me.pv4 = New monstermcGuiDll.MLabel()
        Me.tm4 = New monstermcGuiDll.MLabel()
        Me.bd4 = New monstermcGuiDll.MLabel()
        Me.row5 = New monstermcGuiDll.MPanel()
        Me.av5 = New monstermcGuiDll.MCircleButton()
        Me.nm5 = New monstermcGuiDll.MLabel()
        Me.pv5 = New monstermcGuiDll.MLabel()
        Me.tm5 = New monstermcGuiDll.MLabel()
        Me.chatTop = New monstermcGuiDll.MPanel()
        Me.avChat = New monstermcGuiDll.MCircleButton()
        Me.lblPeer = New monstermcGuiDll.MLabel()
        Me.lblPeerSt = New monstermcGuiDll.MLabel()
        Me.indTyping = New monstermcGuiDll.MProgressIndicator()
        Me.btnCall = New monstermcGuiDll.MCircleButton()
        Me.btnVideo = New monstermcGuiDll.MCircleButton()
        Me.sepToday = New monstermcGuiDll.MHSeparator()
        Me.bIn0 = New monstermcGuiDll.MPanel()
        Me.tIn0 = New monstermcGuiDll.MLabel()
        Me.mIn0 = New monstermcGuiDll.MLabel()
        Me.bOut0 = New monstermcGuiDll.MPanel()
        Me.tOut0 = New monstermcGuiDll.MLabel()
        Me.mOut0 = New monstermcGuiDll.MLabel()
        Me.bIn1 = New monstermcGuiDll.MPanel()
        Me.tIn1 = New monstermcGuiDll.MLabel()
        Me.mIn1 = New monstermcGuiDll.MLabel()
        Me.bFile = New monstermcGuiDll.MPanel()
        Me.dlFile = New monstermcGuiDll.MDownloadButton()
        Me.mFile = New monstermcGuiDll.MLabel()
        Me.bOut1 = New monstermcGuiDll.MPanel()
        Me.tOut1 = New monstermcGuiDll.MLabel()
        Me.mOut1 = New monstermcGuiDll.MLabel()
        Me.bIn2 = New monstermcGuiDll.MPanel()
        Me.tIn2 = New monstermcGuiDll.MLabel()
        Me.mIn2 = New monstermcGuiDll.MLabel()
        Me.bType = New monstermcGuiDll.MPanel()
        Me.indType = New monstermcGuiDll.MProgressIndicator()
        Me.composer = New monstermcGuiDll.MPanel()
        Me.btnAttach = New monstermcGuiDll.MCircleButton()
        Me.txtMsg = New monstermcGuiDll.MTextBox()
        Me.btnSend = New monstermcGuiDll.MGradientButton()
        Me.info = New monstermcGuiDll.MPanel()
        Me.profile = New monstermcGuiDll.MUserProfile()
        Me.sepInfo = New monstermcGuiDll.MHSeparator()
        Me.lblMute = New monstermcGuiDll.MLabel()
        Me.swMute = New monstermcGuiDll.MToggleSwitch()
        Me.lblPin = New monstermcGuiDll.MLabel()
        Me.swPin = New monstermcGuiDll.MToggleSwitch()
        Me.lblRead = New monstermcGuiDll.MLabel()
        Me.swRead = New monstermcGuiDll.MToggleSwitch()
        Me.sepInfo2 = New monstermcGuiDll.MHSeparator()
        Me.lblStore = New monstermcGuiDll.MLabel()
        Me.pbStore = New monstermcGuiDll.MProgressBar()
        Me.lblStore2 = New monstermcGuiDll.MLabel()
        Me.rate = New monstermcGuiDll.MRatingStar()
        Me.lblRate = New monstermcGuiDll.MLabel()
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.bg.SuspendLayout()
        Me.header.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.rail.SuspendLayout()
        Me.convs.SuspendLayout()
        Me.row0.SuspendLayout()
        Me.row1.SuspendLayout()
        Me.row2.SuspendLayout()
        Me.row3.SuspendLayout()
        Me.row4.SuspendLayout()
        Me.row5.SuspendLayout()
        Me.chatTop.SuspendLayout()
        Me.bIn0.SuspendLayout()
        Me.bOut0.SuspendLayout()
        Me.bIn1.SuspendLayout()
        Me.bFile.SuspendLayout()
        Me.bOut1.SuspendLayout()
        Me.bIn2.SuspendLayout()
        Me.bType.SuspendLayout()
        Me.composer.SuspendLayout()
        Me.info.SuspendLayout()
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
        Me.bg.EndColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(16, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.bg.GradientAngle = 135.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bg.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bg.Size = New System.Drawing.Size(1097, 693)
        Me.bg.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bg.StartColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(14, Byte), Integer), CType(CType(30, Byte), Integer))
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
        Me.header.Controls.Add(Me.lblBrand)
        Me.header.Controls.Add(Me.lblBrandSub)
        Me.header.Controls.Add(Me.avBrand)
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.Elevation = 2
        Me.header.FillColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(19, Byte), Integer), CType(CType(38, Byte), Integer))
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
        'lblBrand
        '
        Me.lblBrand.AnimationColor = System.Drawing.Color.Empty
        Me.lblBrand.BackGradientColor = System.Drawing.Color.Empty
        Me.lblBrand.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblBrand.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblBrand.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblBrand.GlowColor = System.Drawing.Color.Empty
        Me.lblBrand.HighlightColor = System.Drawing.Color.Empty
        Me.lblBrand.LineColor = System.Drawing.Color.Empty
        Me.lblBrand.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBrand.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBrand.Location = New System.Drawing.Point(72, 9)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.OutlineColor = System.Drawing.Color.Empty
        Me.lblBrand.ShadowColor = System.Drawing.Color.Empty
        Me.lblBrand.Size = New System.Drawing.Size(55, 31)
        Me.lblBrand.TabIndex = 0
        Me.lblBrand.Text = "Pulse"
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
        Me.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblBrandSub.GlowColor = System.Drawing.Color.Empty
        Me.lblBrandSub.HighlightColor = System.Drawing.Color.Empty
        Me.lblBrandSub.LineColor = System.Drawing.Color.Empty
        Me.lblBrandSub.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBrandSub.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBrandSub.Location = New System.Drawing.Point(129, 9)
        Me.lblBrandSub.Name = "lblBrandSub"
        Me.lblBrandSub.OutlineColor = System.Drawing.Color.Empty
        Me.lblBrandSub.ShadowColor = System.Drawing.Color.Empty
        Me.lblBrandSub.Size = New System.Drawing.Size(171, 31)
        Me.lblBrandSub.TabIndex = 1
        Me.lblBrandSub.Text = "team messenger"
        Me.lblBrandSub.TextGradientColor = System.Drawing.Color.Empty
        Me.lblBrandSub.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBrandSub.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBrandSub.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBrandSub.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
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
        Me.avBrand.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.avBrand.ForeColor = System.Drawing.Color.White
        Me.avBrand.HoverColor = System.Drawing.Color.Transparent
        Me.avBrand.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.HoverRingColor = System.Drawing.Color.Empty
        Me.avBrand.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avBrand.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avBrand.ImagePadding = 0
        Me.avBrand.Location = New System.Drawing.Point(19, 5)
        Me.avBrand.Name = "avBrand"
        Me.avBrand.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.avBrand.PressedColor = System.Drawing.Color.Transparent
        Me.avBrand.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avBrand.RingColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.avBrand.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(182, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.avBrand.RingThickness = 2
        Me.avBrand.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.Size = New System.Drawing.Size(38, 38)
        Me.avBrand.TabIndex = 2
        Me.avBrand.Text = "P"
        Me.avBrand.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avBrand.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avBrand.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avBrand.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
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
        Me.pnlRoot.Controls.Add(Me.convs)
        Me.pnlRoot.Controls.Add(Me.chatTop)
        Me.pnlRoot.Controls.Add(Me.sepToday)
        Me.pnlRoot.Controls.Add(Me.bIn0)
        Me.pnlRoot.Controls.Add(Me.bOut0)
        Me.pnlRoot.Controls.Add(Me.bIn1)
        Me.pnlRoot.Controls.Add(Me.bFile)
        Me.pnlRoot.Controls.Add(Me.bOut1)
        Me.pnlRoot.Controls.Add(Me.bIn2)
        Me.pnlRoot.Controls.Add(Me.bType)
        Me.pnlRoot.Controls.Add(Me.composer)
        Me.pnlRoot.Controls.Add(Me.info)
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
        Me.pnlRoot.Size = New System.Drawing.Size(1097, 645)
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
        Me.rail.Controls.Add(Me.navMe)
        Me.rail.FillColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(19, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.rail.FillGradientColor = System.Drawing.Color.Empty
        Me.rail.HoverBorderColor = System.Drawing.Color.Empty
        Me.rail.HoverFillColor = System.Drawing.Color.Empty
        Me.rail.Location = New System.Drawing.Point(0, 0)
        Me.rail.Name = "rail"
        Me.rail.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rail.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rail.Size = New System.Drawing.Size(62, 645)
        Me.rail.TabIndex = 0
        '
        'nav0
        '
        Me.nav0.BackColor = System.Drawing.Color.Transparent
        Me.nav0.BadgeBorderColor = System.Drawing.Color.White
        Me.nav0.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.nav0.BadgeTextColor = System.Drawing.Color.White
        Me.nav0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.nav0.BorderRadius = 9999
        Me.nav0.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.nav0.CheckedRingColor = System.Drawing.Color.Empty
        Me.nav0.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.nav0.Circular = True
        Me.nav0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nav0.ClipImage = True
        Me.nav0.Cursor = System.Windows.Forms.Cursors.Hand
        Me.nav0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nav0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.nav0.FillColor = System.Drawing.Color.Transparent
        Me.nav0.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.nav0.ForeColor = System.Drawing.Color.White
        Me.nav0.HoverColor = System.Drawing.Color.Transparent
        Me.nav0.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav0.HoverRingColor = System.Drawing.Color.Empty
        Me.nav0.HoverRingColor2 = System.Drawing.Color.Empty
        Me.nav0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.nav0.ImagePadding = 0
        Me.nav0.Location = New System.Drawing.Point(12, 17)
        Me.nav0.Name = "nav0"
        Me.nav0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.nav0.PressedColor = System.Drawing.Color.Transparent
        Me.nav0.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav0.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.nav0.RingColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.nav0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(182, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.nav0.RingThickness = 2
        Me.nav0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav0.Size = New System.Drawing.Size(38, 38)
        Me.nav0.TabIndex = 0
        Me.nav0.Text = "Chat"
        Me.nav0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nav0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nav0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nav0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nav1
        '
        Me.nav1.BackColor = System.Drawing.Color.Transparent
        Me.nav1.BadgeBorderColor = System.Drawing.Color.White
        Me.nav1.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.nav1.BadgeTextColor = System.Drawing.Color.White
        Me.nav1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.nav1.BorderRadius = 9999
        Me.nav1.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.nav1.CheckedRingColor = System.Drawing.Color.Empty
        Me.nav1.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.nav1.Circular = True
        Me.nav1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nav1.ClipImage = True
        Me.nav1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.nav1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nav1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.nav1.FillColor = System.Drawing.Color.Transparent
        Me.nav1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.nav1.ForeColor = System.Drawing.Color.White
        Me.nav1.HoverColor = System.Drawing.Color.Transparent
        Me.nav1.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav1.HoverRingColor = System.Drawing.Color.Empty
        Me.nav1.HoverRingColor2 = System.Drawing.Color.Empty
        Me.nav1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.nav1.ImagePadding = 0
        Me.nav1.Location = New System.Drawing.Point(12, 71)
        Me.nav1.Name = "nav1"
        Me.nav1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.nav1.PressedColor = System.Drawing.Color.Transparent
        Me.nav1.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav1.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.nav1.RingColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.nav1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.nav1.RingThickness = 2
        Me.nav1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav1.Size = New System.Drawing.Size(38, 38)
        Me.nav1.TabIndex = 1
        Me.nav1.Text = "Call"
        Me.nav1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nav1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nav1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nav1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nav2
        '
        Me.nav2.BackColor = System.Drawing.Color.Transparent
        Me.nav2.BadgeBorderColor = System.Drawing.Color.White
        Me.nav2.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.nav2.BadgeTextColor = System.Drawing.Color.White
        Me.nav2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.nav2.BorderRadius = 9999
        Me.nav2.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.nav2.CheckedRingColor = System.Drawing.Color.Empty
        Me.nav2.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.nav2.Circular = True
        Me.nav2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nav2.ClipImage = True
        Me.nav2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.nav2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nav2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.nav2.FillColor = System.Drawing.Color.Transparent
        Me.nav2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.nav2.ForeColor = System.Drawing.Color.White
        Me.nav2.HoverColor = System.Drawing.Color.Transparent
        Me.nav2.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav2.HoverRingColor = System.Drawing.Color.Empty
        Me.nav2.HoverRingColor2 = System.Drawing.Color.Empty
        Me.nav2.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.nav2.ImagePadding = 0
        Me.nav2.Location = New System.Drawing.Point(12, 125)
        Me.nav2.Name = "nav2"
        Me.nav2.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.nav2.PressedColor = System.Drawing.Color.Transparent
        Me.nav2.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav2.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.nav2.RingColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.nav2.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.nav2.RingThickness = 2
        Me.nav2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav2.Size = New System.Drawing.Size(38, 38)
        Me.nav2.TabIndex = 2
        Me.nav2.Text = "Team"
        Me.nav2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nav2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nav2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nav2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nav3
        '
        Me.nav3.BackColor = System.Drawing.Color.Transparent
        Me.nav3.BadgeBorderColor = System.Drawing.Color.White
        Me.nav3.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.nav3.BadgeTextColor = System.Drawing.Color.White
        Me.nav3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.nav3.BorderRadius = 9999
        Me.nav3.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.nav3.CheckedRingColor = System.Drawing.Color.Empty
        Me.nav3.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.nav3.Circular = True
        Me.nav3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nav3.ClipImage = True
        Me.nav3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.nav3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nav3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.nav3.FillColor = System.Drawing.Color.Transparent
        Me.nav3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.nav3.ForeColor = System.Drawing.Color.White
        Me.nav3.HoverColor = System.Drawing.Color.Transparent
        Me.nav3.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav3.HoverRingColor = System.Drawing.Color.Empty
        Me.nav3.HoverRingColor2 = System.Drawing.Color.Empty
        Me.nav3.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.nav3.ImagePadding = 0
        Me.nav3.Location = New System.Drawing.Point(12, 179)
        Me.nav3.Name = "nav3"
        Me.nav3.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.nav3.PressedColor = System.Drawing.Color.Transparent
        Me.nav3.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav3.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.nav3.RingColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.nav3.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.nav3.RingThickness = 2
        Me.nav3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav3.Size = New System.Drawing.Size(38, 38)
        Me.nav3.TabIndex = 3
        Me.nav3.Text = "File"
        Me.nav3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nav3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nav3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nav3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nav4
        '
        Me.nav4.BackColor = System.Drawing.Color.Transparent
        Me.nav4.BadgeBorderColor = System.Drawing.Color.White
        Me.nav4.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.nav4.BadgeTextColor = System.Drawing.Color.White
        Me.nav4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.nav4.BorderRadius = 9999
        Me.nav4.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.nav4.CheckedRingColor = System.Drawing.Color.Empty
        Me.nav4.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.nav4.Circular = True
        Me.nav4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nav4.ClipImage = True
        Me.nav4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.nav4.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nav4.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.nav4.FillColor = System.Drawing.Color.Transparent
        Me.nav4.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.nav4.ForeColor = System.Drawing.Color.White
        Me.nav4.HoverColor = System.Drawing.Color.Transparent
        Me.nav4.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav4.HoverRingColor = System.Drawing.Color.Empty
        Me.nav4.HoverRingColor2 = System.Drawing.Color.Empty
        Me.nav4.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.nav4.ImagePadding = 0
        Me.nav4.Location = New System.Drawing.Point(12, 232)
        Me.nav4.Name = "nav4"
        Me.nav4.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.nav4.PressedColor = System.Drawing.Color.Transparent
        Me.nav4.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav4.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.nav4.RingColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.nav4.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.nav4.RingThickness = 2
        Me.nav4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav4.Size = New System.Drawing.Size(38, 38)
        Me.nav4.TabIndex = 4
        Me.nav4.Text = "Sett"
        Me.nav4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nav4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nav4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nav4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'navMe
        '
        Me.navMe.BackColor = System.Drawing.Color.Transparent
        Me.navMe.BadgeBorderColor = System.Drawing.Color.White
        Me.navMe.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.navMe.BadgeTextColor = System.Drawing.Color.White
        Me.navMe.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.navMe.BorderRadius = 9999
        Me.navMe.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.navMe.CheckedRingColor = System.Drawing.Color.Empty
        Me.navMe.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.navMe.Circular = True
        Me.navMe.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.navMe.ClipImage = True
        Me.navMe.Cursor = System.Windows.Forms.Cursors.Hand
        Me.navMe.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.navMe.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.navMe.FillColor = System.Drawing.Color.Transparent
        Me.navMe.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.navMe.ForeColor = System.Drawing.Color.White
        Me.navMe.HoverColor = System.Drawing.Color.Transparent
        Me.navMe.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.navMe.HoverRingColor = System.Drawing.Color.Empty
        Me.navMe.HoverRingColor2 = System.Drawing.Color.Empty
        Me.navMe.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.navMe.ImagePadding = 0
        Me.navMe.Location = New System.Drawing.Point(12, 584)
        Me.navMe.Name = "navMe"
        Me.navMe.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.navMe.PressedColor = System.Drawing.Color.Transparent
        Me.navMe.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.navMe.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.navMe.RingColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.navMe.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.navMe.RingThickness = 2
        Me.navMe.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.navMe.Size = New System.Drawing.Size(38, 38)
        Me.navMe.TabIndex = 5
        Me.navMe.Text = "AM"
        Me.navMe.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.navMe.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.navMe.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.navMe.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'convs
        '
        Me.convs.BackColor = System.Drawing.Color.Transparent
        Me.convs.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.convs.BorderGradientColor = System.Drawing.Color.Empty
        Me.convs.BorderRadius = 0
        Me.convs.BorderThickness = 0
        Me.convs.Controls.Add(Me.lblChats)
        Me.convs.Controls.Add(Me.txtSearch)
        Me.convs.Controls.Add(Me.chipF0)
        Me.convs.Controls.Add(Me.chipF1)
        Me.convs.Controls.Add(Me.chipF2)
        Me.convs.Controls.Add(Me.row0)
        Me.convs.Controls.Add(Me.row1)
        Me.convs.Controls.Add(Me.row2)
        Me.convs.Controls.Add(Me.row3)
        Me.convs.Controls.Add(Me.row4)
        Me.convs.Controls.Add(Me.row5)
        Me.convs.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.convs.FillGradientColor = System.Drawing.Color.Empty
        Me.convs.HoverBorderColor = System.Drawing.Color.Empty
        Me.convs.HoverFillColor = System.Drawing.Color.Empty
        Me.convs.Location = New System.Drawing.Point(62, 0)
        Me.convs.Name = "convs"
        Me.convs.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.convs.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.convs.Size = New System.Drawing.Size(257, 645)
        Me.convs.TabIndex = 1
        '
        'lblChats
        '
        Me.lblChats.AnimationColor = System.Drawing.Color.Empty
        Me.lblChats.BackGradientColor = System.Drawing.Color.Empty
        Me.lblChats.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblChats.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblChats.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblChats.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblChats.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblChats.GlowColor = System.Drawing.Color.Empty
        Me.lblChats.HighlightColor = System.Drawing.Color.Empty
        Me.lblChats.LineColor = System.Drawing.Color.Empty
        Me.lblChats.LineGradientColor = System.Drawing.Color.Empty
        Me.lblChats.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblChats.Location = New System.Drawing.Point(15, 12)
        Me.lblChats.Name = "lblChats"
        Me.lblChats.OutlineColor = System.Drawing.Color.Empty
        Me.lblChats.ShadowColor = System.Drawing.Color.Empty
        Me.lblChats.Size = New System.Drawing.Size(171, 28)
        Me.lblChats.TabIndex = 0
        Me.lblChats.Text = "Messages"
        Me.lblChats.TextGradientColor = System.Drawing.Color.Empty
        Me.lblChats.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblChats.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblChats.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblChats.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'txtSearch
        '
        Me.txtSearch.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtSearch.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtSearch.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtSearch.CornerRadius = 12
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
        Me.txtSearch.Location = New System.Drawing.Point(14, 47)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtSearch.PlaceholderText = "Search conversations"
        Me.txtSearch.ShowClearButton = True
        Me.txtSearch.Size = New System.Drawing.Size(230, 35)
        Me.txtSearch.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtSearch.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtSearch.TabIndex = 1
        Me.txtSearch.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtSearch.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtSearch.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtSearch.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtSearch.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'chipF0
        '
        Me.chipF0.BackColor = System.Drawing.Color.Transparent
        Me.chipF0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chipF0.BorderRadius = 15
        Me.chipF0.Checkable = True
        Me.chipF0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chipF0.CloseColor = System.Drawing.Color.Empty
        Me.chipF0.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipF0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipF0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chipF0.FillColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.chipF0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chipF0.ForeColor = System.Drawing.Color.White
        Me.chipF0.HoverColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(98, Byte), Integer))
        Me.chipF0.ImageSize = 18
        Me.chipF0.ImageSpacing = 6
        Me.chipF0.Location = New System.Drawing.Point(14, 90)
        Me.chipF0.Name = "chipF0"
        Me.chipF0.PressedColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.chipF0.Selected = True
        Me.chipF0.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.chipF0.SelectedTextColor = System.Drawing.Color.White
        Me.chipF0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipF0.Size = New System.Drawing.Size(69, 26)
        Me.chipF0.TabIndex = 2
        Me.chipF0.Text = "All"
        Me.chipF0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipF0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chipF0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipF0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chipF1
        '
        Me.chipF1.BackColor = System.Drawing.Color.Transparent
        Me.chipF1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chipF1.BorderRadius = 15
        Me.chipF1.Checkable = True
        Me.chipF1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chipF1.CloseColor = System.Drawing.Color.Empty
        Me.chipF1.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipF1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipF1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chipF1.FillColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.chipF1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chipF1.ForeColor = System.Drawing.Color.White
        Me.chipF1.HoverColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(98, Byte), Integer))
        Me.chipF1.ImageSize = 18
        Me.chipF1.ImageSpacing = 6
        Me.chipF1.Location = New System.Drawing.Point(89, 90)
        Me.chipF1.Name = "chipF1"
        Me.chipF1.PressedColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.chipF1.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.chipF1.SelectedTextColor = System.Drawing.Color.White
        Me.chipF1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipF1.Size = New System.Drawing.Size(69, 26)
        Me.chipF1.TabIndex = 3
        Me.chipF1.Text = "Unread"
        Me.chipF1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipF1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chipF1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipF1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chipF2
        '
        Me.chipF2.BackColor = System.Drawing.Color.Transparent
        Me.chipF2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chipF2.BorderRadius = 15
        Me.chipF2.Checkable = True
        Me.chipF2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chipF2.CloseColor = System.Drawing.Color.Empty
        Me.chipF2.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipF2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipF2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chipF2.FillColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.chipF2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chipF2.ForeColor = System.Drawing.Color.White
        Me.chipF2.HoverColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(98, Byte), Integer))
        Me.chipF2.ImageSize = 18
        Me.chipF2.ImageSpacing = 6
        Me.chipF2.Location = New System.Drawing.Point(165, 90)
        Me.chipF2.Name = "chipF2"
        Me.chipF2.PressedColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.chipF2.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.chipF2.SelectedTextColor = System.Drawing.Color.White
        Me.chipF2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipF2.Size = New System.Drawing.Size(69, 26)
        Me.chipF2.TabIndex = 4
        Me.chipF2.Text = "Groups"
        Me.chipF2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipF2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chipF2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipF2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'row0
        '
        Me.row0.BackColor = System.Drawing.Color.Transparent
        Me.row0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.row0.BorderGradientColor = System.Drawing.Color.Empty
        Me.row0.BorderRadius = 14
        Me.row0.BorderThickness = 0
        Me.row0.Controls.Add(Me.av0)
        Me.row0.Controls.Add(Me.nm0)
        Me.row0.Controls.Add(Me.pv0)
        Me.row0.Controls.Add(Me.tm0)
        Me.row0.Controls.Add(Me.bd0)
        Me.row0.FillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.row0.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.row0.GradientAngle = 30.0!
        Me.row0.HoverBorderColor = System.Drawing.Color.Empty
        Me.row0.HoverFillColor = System.Drawing.Color.Empty
        Me.row0.Location = New System.Drawing.Point(9, 128)
        Me.row0.Name = "row0"
        Me.row0.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.row0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.row0.Size = New System.Drawing.Size(240, 61)
        Me.row0.TabIndex = 5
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
        Me.av0.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.av0.ForeColor = System.Drawing.Color.White
        Me.av0.HoverColor = System.Drawing.Color.Transparent
        Me.av0.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av0.HoverRingColor = System.Drawing.Color.Empty
        Me.av0.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av0.ImagePadding = 0
        Me.av0.Location = New System.Drawing.Point(10, 11)
        Me.av0.Name = "av0"
        Me.av0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.av0.PressedColor = System.Drawing.Color.Transparent
        Me.av0.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av0.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av0.RingColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.av0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.av0.RingThickness = 2
        Me.av0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av0.Size = New System.Drawing.Size(38, 38)
        Me.av0.TabIndex = 0
        Me.av0.Text = "LH"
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
        Me.nm0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.nm0.GlowColor = System.Drawing.Color.Empty
        Me.nm0.HighlightColor = System.Drawing.Color.Empty
        Me.nm0.LineColor = System.Drawing.Color.Empty
        Me.nm0.LineGradientColor = System.Drawing.Color.Empty
        Me.nm0.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm0.Location = New System.Drawing.Point(57, 9)
        Me.nm0.Name = "nm0"
        Me.nm0.OutlineColor = System.Drawing.Color.Empty
        Me.nm0.ShadowColor = System.Drawing.Color.Empty
        Me.nm0.Size = New System.Drawing.Size(129, 21)
        Me.nm0.TabIndex = 1
        Me.nm0.Text = "Layla Haddad"
        Me.nm0.TextGradientColor = System.Drawing.Color.Empty
        Me.nm0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pv0
        '
        Me.pv0.AnimationColor = System.Drawing.Color.Empty
        Me.pv0.BackGradientColor = System.Drawing.Color.Empty
        Me.pv0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pv0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pv0.DisabledForeColor = System.Drawing.Color.Empty
        Me.pv0.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pv0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.pv0.GlowColor = System.Drawing.Color.Empty
        Me.pv0.HighlightColor = System.Drawing.Color.Empty
        Me.pv0.LineColor = System.Drawing.Color.Empty
        Me.pv0.LineGradientColor = System.Drawing.Color.Empty
        Me.pv0.LinkHoverColor = System.Drawing.Color.Empty
        Me.pv0.Location = New System.Drawing.Point(57, 31)
        Me.pv0.Name = "pv0"
        Me.pv0.OutlineColor = System.Drawing.Color.Empty
        Me.pv0.ShadowColor = System.Drawing.Color.Empty
        Me.pv0.Size = New System.Drawing.Size(146, 19)
        Me.pv0.TabIndex = 2
        Me.pv0.Text = "Sounds good, see you at 5"
        Me.pv0.TextGradientColor = System.Drawing.Color.Empty
        Me.pv0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pv0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pv0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pv0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tm0
        '
        Me.tm0.AnimationColor = System.Drawing.Color.Empty
        Me.tm0.BackGradientColor = System.Drawing.Color.Empty
        Me.tm0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tm0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tm0.DisabledForeColor = System.Drawing.Color.Empty
        Me.tm0.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.tm0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.tm0.GlowColor = System.Drawing.Color.Empty
        Me.tm0.HighlightColor = System.Drawing.Color.Empty
        Me.tm0.LineColor = System.Drawing.Color.Empty
        Me.tm0.LineGradientColor = System.Drawing.Color.Empty
        Me.tm0.LinkHoverColor = System.Drawing.Color.Empty
        Me.tm0.Location = New System.Drawing.Point(177, 9)
        Me.tm0.Name = "tm0"
        Me.tm0.OutlineColor = System.Drawing.Color.Empty
        Me.tm0.ShadowColor = System.Drawing.Color.Empty
        Me.tm0.Size = New System.Drawing.Size(57, 17)
        Me.tm0.TabIndex = 3
        Me.tm0.Text = "09:41"
        Me.tm0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.tm0.TextGradientColor = System.Drawing.Color.Empty
        Me.tm0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tm0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tm0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tm0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bd0
        '
        Me.bd0.AnimationColor = System.Drawing.Color.Empty
        Me.bd0.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(182, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.bd0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.bd0.BorderRadius = 10
        Me.bd0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.bd0.DisabledForeColor = System.Drawing.Color.Empty
        Me.bd0.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.bd0.ForeColor = System.Drawing.Color.White
        Me.bd0.GlowColor = System.Drawing.Color.Empty
        Me.bd0.HighlightColor = System.Drawing.Color.Empty
        Me.bd0.LineColor = System.Drawing.Color.Empty
        Me.bd0.LineGradientColor = System.Drawing.Color.Empty
        Me.bd0.LinkHoverColor = System.Drawing.Color.Empty
        Me.bd0.Location = New System.Drawing.Point(207, 33)
        Me.bd0.Name = "bd0"
        Me.bd0.OutlineColor = System.Drawing.Color.Empty
        Me.bd0.ShadowColor = System.Drawing.Color.Empty
        Me.bd0.Size = New System.Drawing.Size(22, 17)
        Me.bd0.TabIndex = 4
        Me.bd0.Text = "3"
        Me.bd0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.bd0.TextGradientColor = System.Drawing.Color.Empty
        Me.bd0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.bd0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.bd0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.bd0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'row1
        '
        Me.row1.BackColor = System.Drawing.Color.Transparent
        Me.row1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.row1.BorderGradientColor = System.Drawing.Color.Empty
        Me.row1.BorderRadius = 14
        Me.row1.BorderThickness = 0
        Me.row1.Controls.Add(Me.av1)
        Me.row1.Controls.Add(Me.nm1)
        Me.row1.Controls.Add(Me.pv1)
        Me.row1.Controls.Add(Me.tm1)
        Me.row1.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.row1.FillGradientColor = System.Drawing.Color.Empty
        Me.row1.HoverBorderColor = System.Drawing.Color.Empty
        Me.row1.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.row1.Location = New System.Drawing.Point(9, 196)
        Me.row1.Name = "row1"
        Me.row1.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.row1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.row1.Size = New System.Drawing.Size(240, 61)
        Me.row1.TabIndex = 6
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
        Me.av1.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.av1.ForeColor = System.Drawing.Color.White
        Me.av1.HoverColor = System.Drawing.Color.Transparent
        Me.av1.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av1.HoverRingColor = System.Drawing.Color.Empty
        Me.av1.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av1.ImagePadding = 0
        Me.av1.Location = New System.Drawing.Point(10, 11)
        Me.av1.Name = "av1"
        Me.av1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.av1.PressedColor = System.Drawing.Color.Transparent
        Me.av1.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av1.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av1.RingColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.av1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.av1.RingThickness = 2
        Me.av1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av1.Size = New System.Drawing.Size(38, 38)
        Me.av1.TabIndex = 0
        Me.av1.Text = "OK"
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
        Me.nm1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.nm1.GlowColor = System.Drawing.Color.Empty
        Me.nm1.HighlightColor = System.Drawing.Color.Empty
        Me.nm1.LineColor = System.Drawing.Color.Empty
        Me.nm1.LineGradientColor = System.Drawing.Color.Empty
        Me.nm1.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm1.Location = New System.Drawing.Point(57, 9)
        Me.nm1.Name = "nm1"
        Me.nm1.OutlineColor = System.Drawing.Color.Empty
        Me.nm1.ShadowColor = System.Drawing.Color.Empty
        Me.nm1.Size = New System.Drawing.Size(129, 21)
        Me.nm1.TabIndex = 1
        Me.nm1.Text = "Omar Khalil"
        Me.nm1.TextGradientColor = System.Drawing.Color.Empty
        Me.nm1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pv1
        '
        Me.pv1.AnimationColor = System.Drawing.Color.Empty
        Me.pv1.BackGradientColor = System.Drawing.Color.Empty
        Me.pv1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pv1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pv1.DisabledForeColor = System.Drawing.Color.Empty
        Me.pv1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pv1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.pv1.GlowColor = System.Drawing.Color.Empty
        Me.pv1.HighlightColor = System.Drawing.Color.Empty
        Me.pv1.LineColor = System.Drawing.Color.Empty
        Me.pv1.LineGradientColor = System.Drawing.Color.Empty
        Me.pv1.LinkHoverColor = System.Drawing.Color.Empty
        Me.pv1.Location = New System.Drawing.Point(57, 31)
        Me.pv1.Name = "pv1"
        Me.pv1.OutlineColor = System.Drawing.Color.Empty
        Me.pv1.ShadowColor = System.Drawing.Color.Empty
        Me.pv1.Size = New System.Drawing.Size(146, 19)
        Me.pv1.TabIndex = 2
        Me.pv1.Text = "Sent you the design files"
        Me.pv1.TextGradientColor = System.Drawing.Color.Empty
        Me.pv1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pv1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pv1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pv1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tm1
        '
        Me.tm1.AnimationColor = System.Drawing.Color.Empty
        Me.tm1.BackGradientColor = System.Drawing.Color.Empty
        Me.tm1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tm1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tm1.DisabledForeColor = System.Drawing.Color.Empty
        Me.tm1.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.tm1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.tm1.GlowColor = System.Drawing.Color.Empty
        Me.tm1.HighlightColor = System.Drawing.Color.Empty
        Me.tm1.LineColor = System.Drawing.Color.Empty
        Me.tm1.LineGradientColor = System.Drawing.Color.Empty
        Me.tm1.LinkHoverColor = System.Drawing.Color.Empty
        Me.tm1.Location = New System.Drawing.Point(177, 9)
        Me.tm1.Name = "tm1"
        Me.tm1.OutlineColor = System.Drawing.Color.Empty
        Me.tm1.ShadowColor = System.Drawing.Color.Empty
        Me.tm1.Size = New System.Drawing.Size(57, 17)
        Me.tm1.TabIndex = 3
        Me.tm1.Text = "09:12"
        Me.tm1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.tm1.TextGradientColor = System.Drawing.Color.Empty
        Me.tm1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tm1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tm1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tm1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'row2
        '
        Me.row2.BackColor = System.Drawing.Color.Transparent
        Me.row2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.row2.BorderGradientColor = System.Drawing.Color.Empty
        Me.row2.BorderRadius = 14
        Me.row2.BorderThickness = 0
        Me.row2.Controls.Add(Me.av2)
        Me.row2.Controls.Add(Me.nm2)
        Me.row2.Controls.Add(Me.pv2)
        Me.row2.Controls.Add(Me.tm2)
        Me.row2.Controls.Add(Me.bd2)
        Me.row2.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.row2.FillGradientColor = System.Drawing.Color.Empty
        Me.row2.HoverBorderColor = System.Drawing.Color.Empty
        Me.row2.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.row2.Location = New System.Drawing.Point(9, 263)
        Me.row2.Name = "row2"
        Me.row2.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.row2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.row2.Size = New System.Drawing.Size(240, 61)
        Me.row2.TabIndex = 7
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
        Me.av2.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.av2.ForeColor = System.Drawing.Color.White
        Me.av2.HoverColor = System.Drawing.Color.Transparent
        Me.av2.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av2.HoverRingColor = System.Drawing.Color.Empty
        Me.av2.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av2.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av2.ImagePadding = 0
        Me.av2.Location = New System.Drawing.Point(10, 11)
        Me.av2.Name = "av2"
        Me.av2.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.av2.PressedColor = System.Drawing.Color.Transparent
        Me.av2.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av2.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av2.RingColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.av2.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(182, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.av2.RingThickness = 2
        Me.av2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av2.Size = New System.Drawing.Size(38, 38)
        Me.av2.TabIndex = 0
        Me.av2.Text = "DT"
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
        Me.nm2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.nm2.GlowColor = System.Drawing.Color.Empty
        Me.nm2.HighlightColor = System.Drawing.Color.Empty
        Me.nm2.LineColor = System.Drawing.Color.Empty
        Me.nm2.LineGradientColor = System.Drawing.Color.Empty
        Me.nm2.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm2.Location = New System.Drawing.Point(57, 9)
        Me.nm2.Name = "nm2"
        Me.nm2.OutlineColor = System.Drawing.Color.Empty
        Me.nm2.ShadowColor = System.Drawing.Color.Empty
        Me.nm2.Size = New System.Drawing.Size(129, 21)
        Me.nm2.TabIndex = 1
        Me.nm2.Text = "Design Team"
        Me.nm2.TextGradientColor = System.Drawing.Color.Empty
        Me.nm2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pv2
        '
        Me.pv2.AnimationColor = System.Drawing.Color.Empty
        Me.pv2.BackGradientColor = System.Drawing.Color.Empty
        Me.pv2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pv2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pv2.DisabledForeColor = System.Drawing.Color.Empty
        Me.pv2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pv2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.pv2.GlowColor = System.Drawing.Color.Empty
        Me.pv2.HighlightColor = System.Drawing.Color.Empty
        Me.pv2.LineColor = System.Drawing.Color.Empty
        Me.pv2.LineGradientColor = System.Drawing.Color.Empty
        Me.pv2.LinkHoverColor = System.Drawing.Color.Empty
        Me.pv2.Location = New System.Drawing.Point(57, 31)
        Me.pv2.Name = "pv2"
        Me.pv2.OutlineColor = System.Drawing.Color.Empty
        Me.pv2.ShadowColor = System.Drawing.Color.Empty
        Me.pv2.Size = New System.Drawing.Size(146, 19)
        Me.pv2.TabIndex = 2
        Me.pv2.Text = "Rana: new mockups are ready"
        Me.pv2.TextGradientColor = System.Drawing.Color.Empty
        Me.pv2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pv2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pv2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pv2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tm2
        '
        Me.tm2.AnimationColor = System.Drawing.Color.Empty
        Me.tm2.BackGradientColor = System.Drawing.Color.Empty
        Me.tm2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tm2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tm2.DisabledForeColor = System.Drawing.Color.Empty
        Me.tm2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.tm2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.tm2.GlowColor = System.Drawing.Color.Empty
        Me.tm2.HighlightColor = System.Drawing.Color.Empty
        Me.tm2.LineColor = System.Drawing.Color.Empty
        Me.tm2.LineGradientColor = System.Drawing.Color.Empty
        Me.tm2.LinkHoverColor = System.Drawing.Color.Empty
        Me.tm2.Location = New System.Drawing.Point(177, 9)
        Me.tm2.Name = "tm2"
        Me.tm2.OutlineColor = System.Drawing.Color.Empty
        Me.tm2.ShadowColor = System.Drawing.Color.Empty
        Me.tm2.Size = New System.Drawing.Size(57, 17)
        Me.tm2.TabIndex = 3
        Me.tm2.Text = "Yesterday"
        Me.tm2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.tm2.TextGradientColor = System.Drawing.Color.Empty
        Me.tm2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tm2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tm2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tm2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bd2
        '
        Me.bd2.AnimationColor = System.Drawing.Color.Empty
        Me.bd2.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(182, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.bd2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.bd2.BorderRadius = 10
        Me.bd2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.bd2.DisabledForeColor = System.Drawing.Color.Empty
        Me.bd2.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.bd2.ForeColor = System.Drawing.Color.White
        Me.bd2.GlowColor = System.Drawing.Color.Empty
        Me.bd2.HighlightColor = System.Drawing.Color.Empty
        Me.bd2.LineColor = System.Drawing.Color.Empty
        Me.bd2.LineGradientColor = System.Drawing.Color.Empty
        Me.bd2.LinkHoverColor = System.Drawing.Color.Empty
        Me.bd2.Location = New System.Drawing.Point(207, 33)
        Me.bd2.Name = "bd2"
        Me.bd2.OutlineColor = System.Drawing.Color.Empty
        Me.bd2.ShadowColor = System.Drawing.Color.Empty
        Me.bd2.Size = New System.Drawing.Size(22, 17)
        Me.bd2.TabIndex = 4
        Me.bd2.Text = "12"
        Me.bd2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.bd2.TextGradientColor = System.Drawing.Color.Empty
        Me.bd2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.bd2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.bd2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.bd2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'row3
        '
        Me.row3.BackColor = System.Drawing.Color.Transparent
        Me.row3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.row3.BorderGradientColor = System.Drawing.Color.Empty
        Me.row3.BorderRadius = 14
        Me.row3.BorderThickness = 0
        Me.row3.Controls.Add(Me.av3)
        Me.row3.Controls.Add(Me.nm3)
        Me.row3.Controls.Add(Me.pv3)
        Me.row3.Controls.Add(Me.tm3)
        Me.row3.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.row3.FillGradientColor = System.Drawing.Color.Empty
        Me.row3.HoverBorderColor = System.Drawing.Color.Empty
        Me.row3.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.row3.Location = New System.Drawing.Point(9, 331)
        Me.row3.Name = "row3"
        Me.row3.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.row3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.row3.Size = New System.Drawing.Size(240, 61)
        Me.row3.TabIndex = 8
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
        Me.av3.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.av3.ForeColor = System.Drawing.Color.White
        Me.av3.HoverColor = System.Drawing.Color.Transparent
        Me.av3.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av3.HoverRingColor = System.Drawing.Color.Empty
        Me.av3.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av3.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av3.ImagePadding = 0
        Me.av3.Location = New System.Drawing.Point(10, 11)
        Me.av3.Name = "av3"
        Me.av3.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.av3.PressedColor = System.Drawing.Color.Transparent
        Me.av3.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av3.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av3.RingColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(21, Byte), Integer))
        Me.av3.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.av3.RingThickness = 2
        Me.av3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av3.Size = New System.Drawing.Size(38, 38)
        Me.av3.TabIndex = 0
        Me.av3.Text = "SN"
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
        Me.nm3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.nm3.GlowColor = System.Drawing.Color.Empty
        Me.nm3.HighlightColor = System.Drawing.Color.Empty
        Me.nm3.LineColor = System.Drawing.Color.Empty
        Me.nm3.LineGradientColor = System.Drawing.Color.Empty
        Me.nm3.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm3.Location = New System.Drawing.Point(57, 9)
        Me.nm3.Name = "nm3"
        Me.nm3.OutlineColor = System.Drawing.Color.Empty
        Me.nm3.ShadowColor = System.Drawing.Color.Empty
        Me.nm3.Size = New System.Drawing.Size(129, 21)
        Me.nm3.TabIndex = 1
        Me.nm3.Text = "Sara Nasser"
        Me.nm3.TextGradientColor = System.Drawing.Color.Empty
        Me.nm3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pv3
        '
        Me.pv3.AnimationColor = System.Drawing.Color.Empty
        Me.pv3.BackGradientColor = System.Drawing.Color.Empty
        Me.pv3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pv3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pv3.DisabledForeColor = System.Drawing.Color.Empty
        Me.pv3.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pv3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.pv3.GlowColor = System.Drawing.Color.Empty
        Me.pv3.HighlightColor = System.Drawing.Color.Empty
        Me.pv3.LineColor = System.Drawing.Color.Empty
        Me.pv3.LineGradientColor = System.Drawing.Color.Empty
        Me.pv3.LinkHoverColor = System.Drawing.Color.Empty
        Me.pv3.Location = New System.Drawing.Point(57, 31)
        Me.pv3.Name = "pv3"
        Me.pv3.OutlineColor = System.Drawing.Color.Empty
        Me.pv3.ShadowColor = System.Drawing.Color.Empty
        Me.pv3.Size = New System.Drawing.Size(146, 19)
        Me.pv3.TabIndex = 2
        Me.pv3.Text = "Thanks a lot!"
        Me.pv3.TextGradientColor = System.Drawing.Color.Empty
        Me.pv3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pv3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pv3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pv3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tm3
        '
        Me.tm3.AnimationColor = System.Drawing.Color.Empty
        Me.tm3.BackGradientColor = System.Drawing.Color.Empty
        Me.tm3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tm3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tm3.DisabledForeColor = System.Drawing.Color.Empty
        Me.tm3.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.tm3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.tm3.GlowColor = System.Drawing.Color.Empty
        Me.tm3.HighlightColor = System.Drawing.Color.Empty
        Me.tm3.LineColor = System.Drawing.Color.Empty
        Me.tm3.LineGradientColor = System.Drawing.Color.Empty
        Me.tm3.LinkHoverColor = System.Drawing.Color.Empty
        Me.tm3.Location = New System.Drawing.Point(177, 9)
        Me.tm3.Name = "tm3"
        Me.tm3.OutlineColor = System.Drawing.Color.Empty
        Me.tm3.ShadowColor = System.Drawing.Color.Empty
        Me.tm3.Size = New System.Drawing.Size(57, 17)
        Me.tm3.TabIndex = 3
        Me.tm3.Text = "Yesterday"
        Me.tm3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.tm3.TextGradientColor = System.Drawing.Color.Empty
        Me.tm3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tm3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tm3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tm3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'row4
        '
        Me.row4.BackColor = System.Drawing.Color.Transparent
        Me.row4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.row4.BorderGradientColor = System.Drawing.Color.Empty
        Me.row4.BorderRadius = 14
        Me.row4.BorderThickness = 0
        Me.row4.Controls.Add(Me.av4)
        Me.row4.Controls.Add(Me.nm4)
        Me.row4.Controls.Add(Me.pv4)
        Me.row4.Controls.Add(Me.tm4)
        Me.row4.Controls.Add(Me.bd4)
        Me.row4.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.row4.FillGradientColor = System.Drawing.Color.Empty
        Me.row4.HoverBorderColor = System.Drawing.Color.Empty
        Me.row4.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.row4.Location = New System.Drawing.Point(9, 399)
        Me.row4.Name = "row4"
        Me.row4.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.row4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.row4.Size = New System.Drawing.Size(240, 61)
        Me.row4.TabIndex = 9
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
        Me.av4.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.av4.ForeColor = System.Drawing.Color.White
        Me.av4.HoverColor = System.Drawing.Color.Transparent
        Me.av4.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av4.HoverRingColor = System.Drawing.Color.Empty
        Me.av4.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av4.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av4.ImagePadding = 0
        Me.av4.Location = New System.Drawing.Point(10, 11)
        Me.av4.Name = "av4"
        Me.av4.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.av4.PressedColor = System.Drawing.Color.Transparent
        Me.av4.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av4.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av4.RingColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.av4.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.av4.RingThickness = 2
        Me.av4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av4.Size = New System.Drawing.Size(38, 38)
        Me.av4.TabIndex = 0
        Me.av4.Text = "YF"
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
        Me.nm4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.nm4.GlowColor = System.Drawing.Color.Empty
        Me.nm4.HighlightColor = System.Drawing.Color.Empty
        Me.nm4.LineColor = System.Drawing.Color.Empty
        Me.nm4.LineGradientColor = System.Drawing.Color.Empty
        Me.nm4.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm4.Location = New System.Drawing.Point(57, 9)
        Me.nm4.Name = "nm4"
        Me.nm4.OutlineColor = System.Drawing.Color.Empty
        Me.nm4.ShadowColor = System.Drawing.Color.Empty
        Me.nm4.Size = New System.Drawing.Size(129, 21)
        Me.nm4.TabIndex = 1
        Me.nm4.Text = "Youssef Farah"
        Me.nm4.TextGradientColor = System.Drawing.Color.Empty
        Me.nm4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pv4
        '
        Me.pv4.AnimationColor = System.Drawing.Color.Empty
        Me.pv4.BackGradientColor = System.Drawing.Color.Empty
        Me.pv4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pv4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pv4.DisabledForeColor = System.Drawing.Color.Empty
        Me.pv4.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pv4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.pv4.GlowColor = System.Drawing.Color.Empty
        Me.pv4.HighlightColor = System.Drawing.Color.Empty
        Me.pv4.LineColor = System.Drawing.Color.Empty
        Me.pv4.LineGradientColor = System.Drawing.Color.Empty
        Me.pv4.LinkHoverColor = System.Drawing.Color.Empty
        Me.pv4.Location = New System.Drawing.Point(57, 31)
        Me.pv4.Name = "pv4"
        Me.pv4.OutlineColor = System.Drawing.Color.Empty
        Me.pv4.ShadowColor = System.Drawing.Color.Empty
        Me.pv4.Size = New System.Drawing.Size(146, 19)
        Me.pv4.TabIndex = 2
        Me.pv4.Text = "Can we move the call?"
        Me.pv4.TextGradientColor = System.Drawing.Color.Empty
        Me.pv4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pv4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pv4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pv4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tm4
        '
        Me.tm4.AnimationColor = System.Drawing.Color.Empty
        Me.tm4.BackGradientColor = System.Drawing.Color.Empty
        Me.tm4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tm4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tm4.DisabledForeColor = System.Drawing.Color.Empty
        Me.tm4.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.tm4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.tm4.GlowColor = System.Drawing.Color.Empty
        Me.tm4.HighlightColor = System.Drawing.Color.Empty
        Me.tm4.LineColor = System.Drawing.Color.Empty
        Me.tm4.LineGradientColor = System.Drawing.Color.Empty
        Me.tm4.LinkHoverColor = System.Drawing.Color.Empty
        Me.tm4.Location = New System.Drawing.Point(177, 9)
        Me.tm4.Name = "tm4"
        Me.tm4.OutlineColor = System.Drawing.Color.Empty
        Me.tm4.ShadowColor = System.Drawing.Color.Empty
        Me.tm4.Size = New System.Drawing.Size(57, 17)
        Me.tm4.TabIndex = 3
        Me.tm4.Text = "Mon"
        Me.tm4.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.tm4.TextGradientColor = System.Drawing.Color.Empty
        Me.tm4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tm4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tm4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tm4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bd4
        '
        Me.bd4.AnimationColor = System.Drawing.Color.Empty
        Me.bd4.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(182, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.bd4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.bd4.BorderRadius = 10
        Me.bd4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.bd4.DisabledForeColor = System.Drawing.Color.Empty
        Me.bd4.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.bd4.ForeColor = System.Drawing.Color.White
        Me.bd4.GlowColor = System.Drawing.Color.Empty
        Me.bd4.HighlightColor = System.Drawing.Color.Empty
        Me.bd4.LineColor = System.Drawing.Color.Empty
        Me.bd4.LineGradientColor = System.Drawing.Color.Empty
        Me.bd4.LinkHoverColor = System.Drawing.Color.Empty
        Me.bd4.Location = New System.Drawing.Point(207, 33)
        Me.bd4.Name = "bd4"
        Me.bd4.OutlineColor = System.Drawing.Color.Empty
        Me.bd4.ShadowColor = System.Drawing.Color.Empty
        Me.bd4.Size = New System.Drawing.Size(22, 17)
        Me.bd4.TabIndex = 4
        Me.bd4.Text = "1"
        Me.bd4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.bd4.TextGradientColor = System.Drawing.Color.Empty
        Me.bd4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.bd4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.bd4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.bd4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'row5
        '
        Me.row5.BackColor = System.Drawing.Color.Transparent
        Me.row5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.row5.BorderGradientColor = System.Drawing.Color.Empty
        Me.row5.BorderRadius = 14
        Me.row5.BorderThickness = 0
        Me.row5.Controls.Add(Me.av5)
        Me.row5.Controls.Add(Me.nm5)
        Me.row5.Controls.Add(Me.pv5)
        Me.row5.Controls.Add(Me.tm5)
        Me.row5.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.row5.FillGradientColor = System.Drawing.Color.Empty
        Me.row5.HoverBorderColor = System.Drawing.Color.Empty
        Me.row5.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.row5.Location = New System.Drawing.Point(9, 466)
        Me.row5.Name = "row5"
        Me.row5.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.row5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.row5.Size = New System.Drawing.Size(240, 61)
        Me.row5.TabIndex = 10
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
        Me.av5.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.av5.ForeColor = System.Drawing.Color.White
        Me.av5.HoverColor = System.Drawing.Color.Transparent
        Me.av5.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av5.HoverRingColor = System.Drawing.Color.Empty
        Me.av5.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av5.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av5.ImagePadding = 0
        Me.av5.Location = New System.Drawing.Point(10, 11)
        Me.av5.Name = "av5"
        Me.av5.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.av5.PressedColor = System.Drawing.Color.Transparent
        Me.av5.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av5.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av5.RingColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.av5.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.av5.RingThickness = 2
        Me.av5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av5.Size = New System.Drawing.Size(38, 38)
        Me.av5.TabIndex = 0
        Me.av5.Text = "PR"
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
        Me.nm5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.nm5.GlowColor = System.Drawing.Color.Empty
        Me.nm5.HighlightColor = System.Drawing.Color.Empty
        Me.nm5.LineColor = System.Drawing.Color.Empty
        Me.nm5.LineGradientColor = System.Drawing.Color.Empty
        Me.nm5.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm5.Location = New System.Drawing.Point(57, 9)
        Me.nm5.Name = "nm5"
        Me.nm5.OutlineColor = System.Drawing.Color.Empty
        Me.nm5.ShadowColor = System.Drawing.Color.Empty
        Me.nm5.Size = New System.Drawing.Size(129, 21)
        Me.nm5.TabIndex = 1
        Me.nm5.Text = "Product Sync"
        Me.nm5.TextGradientColor = System.Drawing.Color.Empty
        Me.nm5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pv5
        '
        Me.pv5.AnimationColor = System.Drawing.Color.Empty
        Me.pv5.BackGradientColor = System.Drawing.Color.Empty
        Me.pv5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pv5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pv5.DisabledForeColor = System.Drawing.Color.Empty
        Me.pv5.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pv5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.pv5.GlowColor = System.Drawing.Color.Empty
        Me.pv5.HighlightColor = System.Drawing.Color.Empty
        Me.pv5.LineColor = System.Drawing.Color.Empty
        Me.pv5.LineGradientColor = System.Drawing.Color.Empty
        Me.pv5.LinkHoverColor = System.Drawing.Color.Empty
        Me.pv5.Location = New System.Drawing.Point(57, 31)
        Me.pv5.Name = "pv5"
        Me.pv5.OutlineColor = System.Drawing.Color.Empty
        Me.pv5.ShadowColor = System.Drawing.Color.Empty
        Me.pv5.Size = New System.Drawing.Size(146, 19)
        Me.pv5.TabIndex = 2
        Me.pv5.Text = "Meeting notes are attached"
        Me.pv5.TextGradientColor = System.Drawing.Color.Empty
        Me.pv5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pv5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pv5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pv5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tm5
        '
        Me.tm5.AnimationColor = System.Drawing.Color.Empty
        Me.tm5.BackGradientColor = System.Drawing.Color.Empty
        Me.tm5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tm5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tm5.DisabledForeColor = System.Drawing.Color.Empty
        Me.tm5.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.tm5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.tm5.GlowColor = System.Drawing.Color.Empty
        Me.tm5.HighlightColor = System.Drawing.Color.Empty
        Me.tm5.LineColor = System.Drawing.Color.Empty
        Me.tm5.LineGradientColor = System.Drawing.Color.Empty
        Me.tm5.LinkHoverColor = System.Drawing.Color.Empty
        Me.tm5.Location = New System.Drawing.Point(177, 9)
        Me.tm5.Name = "tm5"
        Me.tm5.OutlineColor = System.Drawing.Color.Empty
        Me.tm5.ShadowColor = System.Drawing.Color.Empty
        Me.tm5.Size = New System.Drawing.Size(57, 17)
        Me.tm5.TabIndex = 3
        Me.tm5.Text = "Sun"
        Me.tm5.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.tm5.TextGradientColor = System.Drawing.Color.Empty
        Me.tm5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tm5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tm5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tm5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chatTop
        '
        Me.chatTop.BackColor = System.Drawing.Color.Transparent
        Me.chatTop.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.chatTop.BorderGradientColor = System.Drawing.Color.Empty
        Me.chatTop.BorderRadius = 0
        Me.chatTop.BorderThickness = 0
        Me.chatTop.Controls.Add(Me.avChat)
        Me.chatTop.Controls.Add(Me.lblPeer)
        Me.chatTop.Controls.Add(Me.lblPeerSt)
        Me.chatTop.Controls.Add(Me.indTyping)
        Me.chatTop.Controls.Add(Me.btnCall)
        Me.chatTop.Controls.Add(Me.btnVideo)
        Me.chatTop.FillColor = System.Drawing.Color.FromArgb(CType(CType(19, Byte), Integer), CType(CType(21, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.chatTop.FillGradientColor = System.Drawing.Color.Empty
        Me.chatTop.HoverBorderColor = System.Drawing.Color.Empty
        Me.chatTop.HoverFillColor = System.Drawing.Color.Empty
        Me.chatTop.Location = New System.Drawing.Point(319, 0)
        Me.chatTop.Name = "chatTop"
        Me.chatTop.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.chatTop.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.chatTop.Size = New System.Drawing.Size(549, 62)
        Me.chatTop.TabIndex = 2
        '
        'avChat
        '
        Me.avChat.BackColor = System.Drawing.Color.Transparent
        Me.avChat.BadgeBorderColor = System.Drawing.Color.White
        Me.avChat.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avChat.BadgeTextColor = System.Drawing.Color.White
        Me.avChat.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avChat.BorderRadius = 9999
        Me.avChat.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avChat.CheckedRingColor = System.Drawing.Color.Empty
        Me.avChat.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avChat.Circular = True
        Me.avChat.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avChat.ClipImage = True
        Me.avChat.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avChat.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avChat.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avChat.FillColor = System.Drawing.Color.Transparent
        Me.avChat.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.avChat.ForeColor = System.Drawing.Color.White
        Me.avChat.HoverColor = System.Drawing.Color.Transparent
        Me.avChat.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avChat.HoverRingColor = System.Drawing.Color.Empty
        Me.avChat.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avChat.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avChat.ImagePadding = 0
        Me.avChat.Location = New System.Drawing.Point(17, 11)
        Me.avChat.Name = "avChat"
        Me.avChat.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.avChat.PressedColor = System.Drawing.Color.Transparent
        Me.avChat.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avChat.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avChat.RingColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.avChat.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.avChat.RingThickness = 2
        Me.avChat.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avChat.Size = New System.Drawing.Size(40, 40)
        Me.avChat.TabIndex = 0
        Me.avChat.Text = "LH"
        Me.avChat.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avChat.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avChat.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avChat.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPeer
        '
        Me.lblPeer.AnimationColor = System.Drawing.Color.Empty
        Me.lblPeer.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPeer.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPeer.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPeer.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPeer.Font = New System.Drawing.Font("Segoe UI", 12.5!, System.Drawing.FontStyle.Bold)
        Me.lblPeer.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblPeer.GlowColor = System.Drawing.Color.Empty
        Me.lblPeer.HighlightColor = System.Drawing.Color.Empty
        Me.lblPeer.LineColor = System.Drawing.Color.Empty
        Me.lblPeer.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPeer.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPeer.Location = New System.Drawing.Point(67, 10)
        Me.lblPeer.Name = "lblPeer"
        Me.lblPeer.OutlineColor = System.Drawing.Color.Empty
        Me.lblPeer.ShadowColor = System.Drawing.Color.Empty
        Me.lblPeer.Size = New System.Drawing.Size(257, 23)
        Me.lblPeer.TabIndex = 1
        Me.lblPeer.Text = "Layla Haddad"
        Me.lblPeer.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPeer.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPeer.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPeer.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPeer.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPeerSt
        '
        Me.lblPeerSt.AnimationColor = System.Drawing.Color.Empty
        Me.lblPeerSt.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPeerSt.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPeerSt.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPeerSt.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPeerSt.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPeerSt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.lblPeerSt.GlowColor = System.Drawing.Color.Empty
        Me.lblPeerSt.HighlightColor = System.Drawing.Color.Empty
        Me.lblPeerSt.LineColor = System.Drawing.Color.Empty
        Me.lblPeerSt.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPeerSt.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPeerSt.Location = New System.Drawing.Point(67, 33)
        Me.lblPeerSt.Name = "lblPeerSt"
        Me.lblPeerSt.OutlineColor = System.Drawing.Color.Empty
        Me.lblPeerSt.ShadowColor = System.Drawing.Color.Empty
        Me.lblPeerSt.Size = New System.Drawing.Size(171, 17)
        Me.lblPeerSt.TabIndex = 2
        Me.lblPeerSt.Text = "online  -  typing"
        Me.lblPeerSt.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPeerSt.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPeerSt.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPeerSt.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPeerSt.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'indTyping
        '
        Me.indTyping.BackColor = System.Drawing.Color.Transparent
        Me.indTyping.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.indTyping.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.indTyping.IndicatorColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.indTyping.Location = New System.Drawing.Point(163, 33)
        Me.indTyping.Name = "indTyping"
        Me.indTyping.Running = True
        Me.indTyping.SecondaryColor = System.Drawing.Color.Empty
        Me.indTyping.Size = New System.Drawing.Size(26, 16)
        Me.indTyping.Style = monstermcGuiDll.MIndicatorStyle.Dots
        Me.indTyping.TabIndex = 3
        Me.indTyping.TabStop = False
        Me.indTyping.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.indTyping.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.indTyping.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.indTyping.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.indTyping.TrackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(231, Byte), Integer))
        '
        'btnCall
        '
        Me.btnCall.BackColor = System.Drawing.Color.Transparent
        Me.btnCall.BadgeBorderColor = System.Drawing.Color.White
        Me.btnCall.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnCall.BadgeTextColor = System.Drawing.Color.White
        Me.btnCall.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnCall.BorderRadius = 9999
        Me.btnCall.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.btnCall.CheckedRingColor = System.Drawing.Color.Empty
        Me.btnCall.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.btnCall.Circular = True
        Me.btnCall.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnCall.ClipImage = True
        Me.btnCall.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCall.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnCall.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnCall.FillColor = System.Drawing.Color.Transparent
        Me.btnCall.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.btnCall.ForeColor = System.Drawing.Color.White
        Me.btnCall.HoverColor = System.Drawing.Color.Transparent
        Me.btnCall.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnCall.HoverRingColor = System.Drawing.Color.Empty
        Me.btnCall.HoverRingColor2 = System.Drawing.Color.Empty
        Me.btnCall.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.btnCall.ImagePadding = 0
        Me.btnCall.Location = New System.Drawing.Point(437, 12)
        Me.btnCall.Name = "btnCall"
        Me.btnCall.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.btnCall.PressedColor = System.Drawing.Color.Transparent
        Me.btnCall.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnCall.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnCall.RingColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.btnCall.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.btnCall.RingThickness = 2
        Me.btnCall.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnCall.Size = New System.Drawing.Size(38, 38)
        Me.btnCall.TabIndex = 4
        Me.btnCall.Text = "Call"
        Me.btnCall.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnCall.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnCall.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnCall.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnVideo
        '
        Me.btnVideo.BackColor = System.Drawing.Color.Transparent
        Me.btnVideo.BadgeBorderColor = System.Drawing.Color.White
        Me.btnVideo.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnVideo.BadgeTextColor = System.Drawing.Color.White
        Me.btnVideo.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnVideo.BorderRadius = 9999
        Me.btnVideo.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.btnVideo.CheckedRingColor = System.Drawing.Color.Empty
        Me.btnVideo.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.btnVideo.Circular = True
        Me.btnVideo.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnVideo.ClipImage = True
        Me.btnVideo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnVideo.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnVideo.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnVideo.FillColor = System.Drawing.Color.Transparent
        Me.btnVideo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnVideo.ForeColor = System.Drawing.Color.White
        Me.btnVideo.HoverColor = System.Drawing.Color.Transparent
        Me.btnVideo.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnVideo.HoverRingColor = System.Drawing.Color.Empty
        Me.btnVideo.HoverRingColor2 = System.Drawing.Color.Empty
        Me.btnVideo.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.btnVideo.ImagePadding = 0
        Me.btnVideo.Location = New System.Drawing.Point(487, 12)
        Me.btnVideo.Name = "btnVideo"
        Me.btnVideo.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.btnVideo.PressedColor = System.Drawing.Color.Transparent
        Me.btnVideo.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnVideo.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnVideo.RingColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btnVideo.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(182, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnVideo.RingThickness = 2
        Me.btnVideo.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnVideo.Size = New System.Drawing.Size(38, 38)
        Me.btnVideo.TabIndex = 5
        Me.btnVideo.Text = "Vid"
        Me.btnVideo.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnVideo.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnVideo.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnVideo.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepToday
        '
        Me.sepToday.BackColor = System.Drawing.Color.Transparent
        Me.sepToday.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepToday.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.sepToday.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.sepToday.HoverColor = System.Drawing.Color.Empty
        Me.sepToday.LineColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(78, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.sepToday.Location = New System.Drawing.Point(422, 73)
        Me.sepToday.Name = "sepToday"
        Me.sepToday.OrnamentColor = System.Drawing.Color.Empty
        Me.sepToday.Size = New System.Drawing.Size(343, 16)
        Me.sepToday.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepToday.TabIndex = 3
        Me.sepToday.TabStop = False
        Me.sepToday.Text = "Today"
        Me.sepToday.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepToday.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepToday.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepToday.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bIn0
        '
        Me.bIn0.BackColor = System.Drawing.Color.Transparent
        Me.bIn0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.bIn0.BorderGradientColor = System.Drawing.Color.Empty
        Me.bIn0.BorderRadius = 16
        Me.bIn0.BorderThickness = 0
        Me.bIn0.Controls.Add(Me.tIn0)
        Me.bIn0.Controls.Add(Me.mIn0)
        Me.bIn0.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.bIn0.FillGradientColor = System.Drawing.Color.Empty
        Me.bIn0.HoverBorderColor = System.Drawing.Color.Empty
        Me.bIn0.HoverFillColor = System.Drawing.Color.Empty
        Me.bIn0.Location = New System.Drawing.Point(336, 99)
        Me.bIn0.Name = "bIn0"
        Me.bIn0.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bIn0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bIn0.Size = New System.Drawing.Size(283, 66)
        Me.bIn0.TabIndex = 4
        '
        'tIn0
        '
        Me.tIn0.AnimationColor = System.Drawing.Color.Empty
        Me.tIn0.BackGradientColor = System.Drawing.Color.Empty
        Me.tIn0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tIn0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tIn0.DisabledForeColor = System.Drawing.Color.Empty
        Me.tIn0.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.tIn0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.tIn0.GlowColor = System.Drawing.Color.Empty
        Me.tIn0.HighlightColor = System.Drawing.Color.Empty
        Me.tIn0.LineColor = System.Drawing.Color.Empty
        Me.tIn0.LineGradientColor = System.Drawing.Color.Empty
        Me.tIn0.LinkHoverColor = System.Drawing.Color.Empty
        Me.tIn0.Location = New System.Drawing.Point(12, 9)
        Me.tIn0.Name = "tIn0"
        Me.tIn0.OutlineColor = System.Drawing.Color.Empty
        Me.tIn0.ShadowColor = System.Drawing.Color.Empty
        Me.tIn0.Size = New System.Drawing.Size(259, 36)
        Me.tIn0.TabIndex = 0
        Me.tIn0.Text = "Hey! Did you get a chance to look at the new dashboard design?"
        Me.tIn0.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.tIn0.TextGradientColor = System.Drawing.Color.Empty
        Me.tIn0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tIn0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tIn0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tIn0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tIn0.WordWrap = True
        '
        'mIn0
        '
        Me.mIn0.AnimationColor = System.Drawing.Color.Empty
        Me.mIn0.BackGradientColor = System.Drawing.Color.Empty
        Me.mIn0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.mIn0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.mIn0.DisabledForeColor = System.Drawing.Color.Empty
        Me.mIn0.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.mIn0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.mIn0.GlowColor = System.Drawing.Color.Empty
        Me.mIn0.HighlightColor = System.Drawing.Color.Empty
        Me.mIn0.LineColor = System.Drawing.Color.Empty
        Me.mIn0.LineGradientColor = System.Drawing.Color.Empty
        Me.mIn0.LinkHoverColor = System.Drawing.Color.Empty
        Me.mIn0.Location = New System.Drawing.Point(214, 45)
        Me.mIn0.Name = "mIn0"
        Me.mIn0.OutlineColor = System.Drawing.Color.Empty
        Me.mIn0.ShadowColor = System.Drawing.Color.Empty
        Me.mIn0.Size = New System.Drawing.Size(58, 16)
        Me.mIn0.TabIndex = 1
        Me.mIn0.Text = "09:30"
        Me.mIn0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.mIn0.TextGradientColor = System.Drawing.Color.Empty
        Me.mIn0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.mIn0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.mIn0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.mIn0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bOut0
        '
        Me.bOut0.BackColor = System.Drawing.Color.Transparent
        Me.bOut0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.bOut0.BorderGradientColor = System.Drawing.Color.Empty
        Me.bOut0.BorderRadius = 16
        Me.bOut0.BorderThickness = 0
        Me.bOut0.Controls.Add(Me.tOut0)
        Me.bOut0.Controls.Add(Me.mOut0)
        Me.bOut0.FillColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.bOut0.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(182, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.bOut0.GradientAngle = 30.0!
        Me.bOut0.HoverBorderColor = System.Drawing.Color.Empty
        Me.bOut0.HoverFillColor = System.Drawing.Color.Empty
        Me.bOut0.Location = New System.Drawing.Point(593, 175)
        Me.bOut0.Name = "bOut0"
        Me.bOut0.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bOut0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bOut0.Size = New System.Drawing.Size(257, 66)
        Me.bOut0.TabIndex = 5
        '
        'tOut0
        '
        Me.tOut0.AnimationColor = System.Drawing.Color.Empty
        Me.tOut0.BackGradientColor = System.Drawing.Color.Empty
        Me.tOut0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tOut0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tOut0.DisabledForeColor = System.Drawing.Color.Empty
        Me.tOut0.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.tOut0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tOut0.GlowColor = System.Drawing.Color.Empty
        Me.tOut0.HighlightColor = System.Drawing.Color.Empty
        Me.tOut0.LineColor = System.Drawing.Color.Empty
        Me.tOut0.LineGradientColor = System.Drawing.Color.Empty
        Me.tOut0.LinkHoverColor = System.Drawing.Color.Empty
        Me.tOut0.Location = New System.Drawing.Point(12, 9)
        Me.tOut0.Name = "tOut0"
        Me.tOut0.OutlineColor = System.Drawing.Color.Empty
        Me.tOut0.ShadowColor = System.Drawing.Color.Empty
        Me.tOut0.Size = New System.Drawing.Size(233, 36)
        Me.tOut0.TabIndex = 0
        Me.tOut0.Text = "Yes, it looks great. The gradients feel really clean."
        Me.tOut0.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.tOut0.TextGradientColor = System.Drawing.Color.Empty
        Me.tOut0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tOut0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tOut0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tOut0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tOut0.WordWrap = True
        '
        'mOut0
        '
        Me.mOut0.AnimationColor = System.Drawing.Color.Empty
        Me.mOut0.BackGradientColor = System.Drawing.Color.Empty
        Me.mOut0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.mOut0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.mOut0.DisabledForeColor = System.Drawing.Color.Empty
        Me.mOut0.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.mOut0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.mOut0.GlowColor = System.Drawing.Color.Empty
        Me.mOut0.HighlightColor = System.Drawing.Color.Empty
        Me.mOut0.LineColor = System.Drawing.Color.Empty
        Me.mOut0.LineGradientColor = System.Drawing.Color.Empty
        Me.mOut0.LinkHoverColor = System.Drawing.Color.Empty
        Me.mOut0.Location = New System.Drawing.Point(173, 45)
        Me.mOut0.Name = "mOut0"
        Me.mOut0.OutlineColor = System.Drawing.Color.Empty
        Me.mOut0.ShadowColor = System.Drawing.Color.Empty
        Me.mOut0.Size = New System.Drawing.Size(74, 16)
        Me.mOut0.TabIndex = 1
        Me.mOut0.Text = "09:32  read"
        Me.mOut0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.mOut0.TextGradientColor = System.Drawing.Color.Empty
        Me.mOut0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.mOut0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.mOut0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.mOut0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bIn1
        '
        Me.bIn1.BackColor = System.Drawing.Color.Transparent
        Me.bIn1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.bIn1.BorderGradientColor = System.Drawing.Color.Empty
        Me.bIn1.BorderRadius = 16
        Me.bIn1.BorderThickness = 0
        Me.bIn1.Controls.Add(Me.tIn1)
        Me.bIn1.Controls.Add(Me.mIn1)
        Me.bIn1.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.bIn1.FillGradientColor = System.Drawing.Color.Empty
        Me.bIn1.HoverBorderColor = System.Drawing.Color.Empty
        Me.bIn1.HoverFillColor = System.Drawing.Color.Empty
        Me.bIn1.Location = New System.Drawing.Point(336, 251)
        Me.bIn1.Name = "bIn1"
        Me.bIn1.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bIn1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bIn1.Size = New System.Drawing.Size(309, 66)
        Me.bIn1.TabIndex = 6
        '
        'tIn1
        '
        Me.tIn1.AnimationColor = System.Drawing.Color.Empty
        Me.tIn1.BackGradientColor = System.Drawing.Color.Empty
        Me.tIn1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tIn1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tIn1.DisabledForeColor = System.Drawing.Color.Empty
        Me.tIn1.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.tIn1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.tIn1.GlowColor = System.Drawing.Color.Empty
        Me.tIn1.HighlightColor = System.Drawing.Color.Empty
        Me.tIn1.LineColor = System.Drawing.Color.Empty
        Me.tIn1.LineGradientColor = System.Drawing.Color.Empty
        Me.tIn1.LinkHoverColor = System.Drawing.Color.Empty
        Me.tIn1.Location = New System.Drawing.Point(12, 9)
        Me.tIn1.Name = "tIn1"
        Me.tIn1.OutlineColor = System.Drawing.Color.Empty
        Me.tIn1.ShadowColor = System.Drawing.Color.Empty
        Me.tIn1.Size = New System.Drawing.Size(285, 36)
        Me.tIn1.TabIndex = 0
        Me.tIn1.Text = "Perfect. I exported everything, here is the pack with all the screens."
        Me.tIn1.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.tIn1.TextGradientColor = System.Drawing.Color.Empty
        Me.tIn1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tIn1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tIn1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tIn1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tIn1.WordWrap = True
        '
        'mIn1
        '
        Me.mIn1.AnimationColor = System.Drawing.Color.Empty
        Me.mIn1.BackGradientColor = System.Drawing.Color.Empty
        Me.mIn1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.mIn1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.mIn1.DisabledForeColor = System.Drawing.Color.Empty
        Me.mIn1.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.mIn1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.mIn1.GlowColor = System.Drawing.Color.Empty
        Me.mIn1.HighlightColor = System.Drawing.Color.Empty
        Me.mIn1.LineColor = System.Drawing.Color.Empty
        Me.mIn1.LineGradientColor = System.Drawing.Color.Empty
        Me.mIn1.LinkHoverColor = System.Drawing.Color.Empty
        Me.mIn1.Location = New System.Drawing.Point(240, 45)
        Me.mIn1.Name = "mIn1"
        Me.mIn1.OutlineColor = System.Drawing.Color.Empty
        Me.mIn1.ShadowColor = System.Drawing.Color.Empty
        Me.mIn1.Size = New System.Drawing.Size(58, 16)
        Me.mIn1.TabIndex = 1
        Me.mIn1.Text = "09:35"
        Me.mIn1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.mIn1.TextGradientColor = System.Drawing.Color.Empty
        Me.mIn1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.mIn1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.mIn1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.mIn1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bFile
        '
        Me.bFile.BackColor = System.Drawing.Color.Transparent
        Me.bFile.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.bFile.BorderGradientColor = System.Drawing.Color.Empty
        Me.bFile.BorderRadius = 16
        Me.bFile.BorderThickness = 0
        Me.bFile.Controls.Add(Me.dlFile)
        Me.bFile.Controls.Add(Me.mFile)
        Me.bFile.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.bFile.FillGradientColor = System.Drawing.Color.Empty
        Me.bFile.HoverBorderColor = System.Drawing.Color.Empty
        Me.bFile.HoverFillColor = System.Drawing.Color.Empty
        Me.bFile.Location = New System.Drawing.Point(336, 328)
        Me.bFile.Name = "bFile"
        Me.bFile.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bFile.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bFile.Size = New System.Drawing.Size(283, 80)
        Me.bFile.TabIndex = 7
        '
        'dlFile
        '
        Me.dlFile.BackColorButton = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(73, Byte), Integer))
        Me.dlFile.BackColorButton2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.dlFile.BackColorProgress = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.dlFile.BorderColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dlFile.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.dlFile.CompletedColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.dlFile.CornerRadius = 12
        Me.dlFile.DefaultTextColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dlFile.DoneBackColor = System.Drawing.Color.Empty
        Me.dlFile.DownTextColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dlFile.FailedColor = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.dlFile.ForColorProgress = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.dlFile.Location = New System.Drawing.Point(12, 10)
        Me.dlFile.Name = "dlFile"
        Me.dlFile.ShowIcon = True
        Me.dlFile.Size = New System.Drawing.Size(257, 42)
        Me.dlFile.TabIndex = 0
        Me.dlFile.TextIdle = "design-pack.zip  -  24 MB"
        Me.dlFile.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.dlFile.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.dlFile.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dlFile.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'mFile
        '
        Me.mFile.AnimationColor = System.Drawing.Color.Empty
        Me.mFile.BackGradientColor = System.Drawing.Color.Empty
        Me.mFile.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.mFile.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.mFile.DisabledForeColor = System.Drawing.Color.Empty
        Me.mFile.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.mFile.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.mFile.GlowColor = System.Drawing.Color.Empty
        Me.mFile.HighlightColor = System.Drawing.Color.Empty
        Me.mFile.LineColor = System.Drawing.Color.Empty
        Me.mFile.LineGradientColor = System.Drawing.Color.Empty
        Me.mFile.LinkHoverColor = System.Drawing.Color.Empty
        Me.mFile.Location = New System.Drawing.Point(214, 57)
        Me.mFile.Name = "mFile"
        Me.mFile.OutlineColor = System.Drawing.Color.Empty
        Me.mFile.ShadowColor = System.Drawing.Color.Empty
        Me.mFile.Size = New System.Drawing.Size(58, 16)
        Me.mFile.TabIndex = 1
        Me.mFile.Text = "09:36"
        Me.mFile.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.mFile.TextGradientColor = System.Drawing.Color.Empty
        Me.mFile.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.mFile.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.mFile.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.mFile.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bOut1
        '
        Me.bOut1.BackColor = System.Drawing.Color.Transparent
        Me.bOut1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.bOut1.BorderGradientColor = System.Drawing.Color.Empty
        Me.bOut1.BorderRadius = 16
        Me.bOut1.BorderThickness = 0
        Me.bOut1.Controls.Add(Me.tOut1)
        Me.bOut1.Controls.Add(Me.mOut1)
        Me.bOut1.FillColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.bOut1.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(182, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.bOut1.GradientAngle = 30.0!
        Me.bOut1.HoverBorderColor = System.Drawing.Color.Empty
        Me.bOut1.HoverFillColor = System.Drawing.Color.Empty
        Me.bOut1.Location = New System.Drawing.Point(636, 418)
        Me.bOut1.Name = "bOut1"
        Me.bOut1.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bOut1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bOut1.Size = New System.Drawing.Size(214, 54)
        Me.bOut1.TabIndex = 8
        '
        'tOut1
        '
        Me.tOut1.AnimationColor = System.Drawing.Color.Empty
        Me.tOut1.BackGradientColor = System.Drawing.Color.Empty
        Me.tOut1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tOut1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tOut1.DisabledForeColor = System.Drawing.Color.Empty
        Me.tOut1.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.tOut1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tOut1.GlowColor = System.Drawing.Color.Empty
        Me.tOut1.HighlightColor = System.Drawing.Color.Empty
        Me.tOut1.LineColor = System.Drawing.Color.Empty
        Me.tOut1.LineGradientColor = System.Drawing.Color.Empty
        Me.tOut1.LinkHoverColor = System.Drawing.Color.Empty
        Me.tOut1.Location = New System.Drawing.Point(12, 9)
        Me.tOut1.Name = "tOut1"
        Me.tOut1.OutlineColor = System.Drawing.Color.Empty
        Me.tOut1.ShadowColor = System.Drawing.Color.Empty
        Me.tOut1.Size = New System.Drawing.Size(190, 24)
        Me.tOut1.TabIndex = 0
        Me.tOut1.Text = "Downloading now. Thank you!"
        Me.tOut1.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.tOut1.TextGradientColor = System.Drawing.Color.Empty
        Me.tOut1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tOut1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tOut1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tOut1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tOut1.WordWrap = True
        '
        'mOut1
        '
        Me.mOut1.AnimationColor = System.Drawing.Color.Empty
        Me.mOut1.BackGradientColor = System.Drawing.Color.Empty
        Me.mOut1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.mOut1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.mOut1.DisabledForeColor = System.Drawing.Color.Empty
        Me.mOut1.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.mOut1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.mOut1.GlowColor = System.Drawing.Color.Empty
        Me.mOut1.HighlightColor = System.Drawing.Color.Empty
        Me.mOut1.LineColor = System.Drawing.Color.Empty
        Me.mOut1.LineGradientColor = System.Drawing.Color.Empty
        Me.mOut1.LinkHoverColor = System.Drawing.Color.Empty
        Me.mOut1.Location = New System.Drawing.Point(130, 33)
        Me.mOut1.Name = "mOut1"
        Me.mOut1.OutlineColor = System.Drawing.Color.Empty
        Me.mOut1.ShadowColor = System.Drawing.Color.Empty
        Me.mOut1.Size = New System.Drawing.Size(74, 16)
        Me.mOut1.TabIndex = 1
        Me.mOut1.Text = "09:38  read"
        Me.mOut1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.mOut1.TextGradientColor = System.Drawing.Color.Empty
        Me.mOut1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.mOut1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.mOut1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.mOut1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bIn2
        '
        Me.bIn2.BackColor = System.Drawing.Color.Transparent
        Me.bIn2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.bIn2.BorderGradientColor = System.Drawing.Color.Empty
        Me.bIn2.BorderRadius = 16
        Me.bIn2.BorderThickness = 0
        Me.bIn2.Controls.Add(Me.tIn2)
        Me.bIn2.Controls.Add(Me.mIn2)
        Me.bIn2.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.bIn2.FillGradientColor = System.Drawing.Color.Empty
        Me.bIn2.HoverBorderColor = System.Drawing.Color.Empty
        Me.bIn2.HoverFillColor = System.Drawing.Color.Empty
        Me.bIn2.Location = New System.Drawing.Point(336, 482)
        Me.bIn2.Name = "bIn2"
        Me.bIn2.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bIn2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bIn2.Size = New System.Drawing.Size(257, 54)
        Me.bIn2.TabIndex = 9
        '
        'tIn2
        '
        Me.tIn2.AnimationColor = System.Drawing.Color.Empty
        Me.tIn2.BackGradientColor = System.Drawing.Color.Empty
        Me.tIn2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tIn2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tIn2.DisabledForeColor = System.Drawing.Color.Empty
        Me.tIn2.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.tIn2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.tIn2.GlowColor = System.Drawing.Color.Empty
        Me.tIn2.HighlightColor = System.Drawing.Color.Empty
        Me.tIn2.LineColor = System.Drawing.Color.Empty
        Me.tIn2.LineGradientColor = System.Drawing.Color.Empty
        Me.tIn2.LinkHoverColor = System.Drawing.Color.Empty
        Me.tIn2.Location = New System.Drawing.Point(12, 9)
        Me.tIn2.Name = "tIn2"
        Me.tIn2.OutlineColor = System.Drawing.Color.Empty
        Me.tIn2.ShadowColor = System.Drawing.Color.Empty
        Me.tIn2.Size = New System.Drawing.Size(233, 24)
        Me.tIn2.TabIndex = 0
        Me.tIn2.Text = "Sounds good, see you at 5."
        Me.tIn2.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.tIn2.TextGradientColor = System.Drawing.Color.Empty
        Me.tIn2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tIn2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tIn2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tIn2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tIn2.WordWrap = True
        '
        'mIn2
        '
        Me.mIn2.AnimationColor = System.Drawing.Color.Empty
        Me.mIn2.BackGradientColor = System.Drawing.Color.Empty
        Me.mIn2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.mIn2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.mIn2.DisabledForeColor = System.Drawing.Color.Empty
        Me.mIn2.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.mIn2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.mIn2.GlowColor = System.Drawing.Color.Empty
        Me.mIn2.HighlightColor = System.Drawing.Color.Empty
        Me.mIn2.LineColor = System.Drawing.Color.Empty
        Me.mIn2.LineGradientColor = System.Drawing.Color.Empty
        Me.mIn2.LinkHoverColor = System.Drawing.Color.Empty
        Me.mIn2.Location = New System.Drawing.Point(189, 33)
        Me.mIn2.Name = "mIn2"
        Me.mIn2.OutlineColor = System.Drawing.Color.Empty
        Me.mIn2.ShadowColor = System.Drawing.Color.Empty
        Me.mIn2.Size = New System.Drawing.Size(58, 16)
        Me.mIn2.TabIndex = 1
        Me.mIn2.Text = "09:41"
        Me.mIn2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.mIn2.TextGradientColor = System.Drawing.Color.Empty
        Me.mIn2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.mIn2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.mIn2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.mIn2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bType
        '
        Me.bType.BackColor = System.Drawing.Color.Transparent
        Me.bType.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.bType.BorderGradientColor = System.Drawing.Color.Empty
        Me.bType.BorderRadius = 16
        Me.bType.BorderThickness = 0
        Me.bType.Controls.Add(Me.indType)
        Me.bType.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.bType.FillGradientColor = System.Drawing.Color.Empty
        Me.bType.HoverBorderColor = System.Drawing.Color.Empty
        Me.bType.HoverFillColor = System.Drawing.Color.Empty
        Me.bType.Location = New System.Drawing.Point(336, 539)
        Me.bType.Name = "bType"
        Me.bType.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bType.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bType.Size = New System.Drawing.Size(72, 29)
        Me.bType.TabIndex = 10
        '
        'indType
        '
        Me.indType.BackColor = System.Drawing.Color.Transparent
        Me.indType.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.indType.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.indType.IndicatorColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.indType.Location = New System.Drawing.Point(12, 3)
        Me.indType.Name = "indType"
        Me.indType.Running = True
        Me.indType.SecondaryColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.indType.Size = New System.Drawing.Size(48, 24)
        Me.indType.Style = monstermcGuiDll.MIndicatorStyle.Bounce
        Me.indType.TabIndex = 0
        Me.indType.TabStop = False
        Me.indType.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.indType.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.indType.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.indType.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.indType.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(70, Byte), Integer))
        '
        'composer
        '
        Me.composer.BackColor = System.Drawing.Color.Transparent
        Me.composer.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.composer.BorderGradientColor = System.Drawing.Color.Empty
        Me.composer.BorderRadius = 0
        Me.composer.BorderThickness = 0
        Me.composer.Controls.Add(Me.btnAttach)
        Me.composer.Controls.Add(Me.txtMsg)
        Me.composer.Controls.Add(Me.btnSend)
        Me.composer.FillColor = System.Drawing.Color.FromArgb(CType(CType(19, Byte), Integer), CType(CType(21, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.composer.FillGradientColor = System.Drawing.Color.Empty
        Me.composer.HoverBorderColor = System.Drawing.Color.Empty
        Me.composer.HoverFillColor = System.Drawing.Color.Empty
        Me.composer.Location = New System.Drawing.Point(319, 572)
        Me.composer.Name = "composer"
        Me.composer.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.composer.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.composer.Size = New System.Drawing.Size(549, 73)
        Me.composer.TabIndex = 11
        '
        'btnAttach
        '
        Me.btnAttach.BackColor = System.Drawing.Color.Transparent
        Me.btnAttach.BadgeBorderColor = System.Drawing.Color.White
        Me.btnAttach.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnAttach.BadgeTextColor = System.Drawing.Color.White
        Me.btnAttach.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnAttach.BorderRadius = 9999
        Me.btnAttach.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.btnAttach.CheckedRingColor = System.Drawing.Color.Empty
        Me.btnAttach.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.btnAttach.Circular = True
        Me.btnAttach.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnAttach.ClipImage = True
        Me.btnAttach.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAttach.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnAttach.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnAttach.FillColor = System.Drawing.Color.Transparent
        Me.btnAttach.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnAttach.ForeColor = System.Drawing.Color.White
        Me.btnAttach.HoverColor = System.Drawing.Color.Transparent
        Me.btnAttach.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnAttach.HoverRingColor = System.Drawing.Color.Empty
        Me.btnAttach.HoverRingColor2 = System.Drawing.Color.Empty
        Me.btnAttach.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.btnAttach.ImagePadding = 0
        Me.btnAttach.Location = New System.Drawing.Point(15, 17)
        Me.btnAttach.Name = "btnAttach"
        Me.btnAttach.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.btnAttach.PressedColor = System.Drawing.Color.Transparent
        Me.btnAttach.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnAttach.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnAttach.RingColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.btnAttach.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.btnAttach.RingThickness = 2
        Me.btnAttach.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnAttach.Size = New System.Drawing.Size(38, 38)
        Me.btnAttach.TabIndex = 0
        Me.btnAttach.Text = "Add"
        Me.btnAttach.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnAttach.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnAttach.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnAttach.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'txtMsg
        '
        Me.txtMsg.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtMsg.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtMsg.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtMsg.CornerRadius = 21
        Me.txtMsg.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.txtMsg.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtMsg.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtMsg.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtMsg.FocusFillColor = System.Drawing.Color.Empty
        Me.txtMsg.FocusGlow = True
        Me.txtMsg.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtMsg.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtMsg.HelperColor = System.Drawing.Color.Empty
        Me.txtMsg.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtMsg.HoverFillColor = System.Drawing.Color.Empty
        Me.txtMsg.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtMsg.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtMsg.LeftIcon = monstermcGuiDll.MTextIcon.Edit
        Me.txtMsg.Location = New System.Drawing.Point(63, 19)
        Me.txtMsg.Name = "txtMsg"
        Me.txtMsg.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtMsg.PlaceholderText = "Write a message..."
        Me.txtMsg.Size = New System.Drawing.Size(382, 36)
        Me.txtMsg.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtMsg.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtMsg.TabIndex = 1
        Me.txtMsg.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtMsg.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtMsg.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtMsg.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtMsg.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'btnSend
        '
        Me.btnSend.BackColor = System.Drawing.Color.Transparent
        Me.btnSend.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnSend.BorderRadius = 21
        Me.btnSend.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnSend.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnSend.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnSend.FillColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btnSend.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(182, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnSend.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnSend.ForeColor = System.Drawing.Color.White
        Me.btnSend.HoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.btnSend.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.btnSend.HoverTextColor = System.Drawing.Color.Empty
        Me.btnSend.Location = New System.Drawing.Point(456, 19)
        Me.btnSend.Name = "btnSend"
        Me.btnSend.PressedColor = System.Drawing.Color.FromArgb(CType(CType(5, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.btnSend.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(145, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.btnSend.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnSend.Size = New System.Drawing.Size(77, 36)
        Me.btnSend.TabIndex = 2
        Me.btnSend.Text = "Send"
        Me.btnSend.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnSend.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnSend.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnSend.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'info
        '
        Me.info.BackColor = System.Drawing.Color.Transparent
        Me.info.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.info.BorderGradientColor = System.Drawing.Color.Empty
        Me.info.BorderRadius = 0
        Me.info.BorderThickness = 0
        Me.info.Controls.Add(Me.profile)
        Me.info.Controls.Add(Me.sepInfo)
        Me.info.Controls.Add(Me.lblMute)
        Me.info.Controls.Add(Me.swMute)
        Me.info.Controls.Add(Me.lblPin)
        Me.info.Controls.Add(Me.swPin)
        Me.info.Controls.Add(Me.lblRead)
        Me.info.Controls.Add(Me.swRead)
        Me.info.Controls.Add(Me.sepInfo2)
        Me.info.Controls.Add(Me.lblStore)
        Me.info.Controls.Add(Me.pbStore)
        Me.info.Controls.Add(Me.lblStore2)
        Me.info.Controls.Add(Me.rate)
        Me.info.Controls.Add(Me.lblRate)
        Me.info.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.info.FillGradientColor = System.Drawing.Color.Empty
        Me.info.HoverBorderColor = System.Drawing.Color.Empty
        Me.info.HoverFillColor = System.Drawing.Color.Empty
        Me.info.Location = New System.Drawing.Point(867, 0)
        Me.info.Name = "info"
        Me.info.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.info.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.info.Size = New System.Drawing.Size(230, 645)
        Me.info.TabIndex = 12
        '
        'profile
        '
        Me.profile.AccentColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.profile.Avatar = Nothing
        Me.profile.AvatarBackColor = System.Drawing.Color.Empty
        Me.profile.AvatarBorderColor = System.Drawing.Color.Empty
        Me.profile.AvatarSize = 64
        Me.profile.Bio = "Product designer building calm, fast interfaces."
        Me.profile.BioColor = System.Drawing.Color.FromArgb(CType(CType(203, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.profile.BioFont = New System.Drawing.Font("Microsoft Sans Serif", 7.59!)
        Me.profile.BorderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.profile.CardColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.profile.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.profile.HeaderColor1 = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.profile.HeaderColor2 = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.profile.HeaderHeight = 80
        Me.profile.HeaderImage = Nothing
        Me.profile.HeaderStyle = monstermcGuiDll.MProfileHeaderStyle.Wave
        Me.profile.Location = New System.Drawing.Point(12, 12)
        Me.profile.Name = "profile"
        Me.profile.NameColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.profile.NameFont = New System.Drawing.Font("Microsoft Sans Serif", 11.55!, System.Drawing.FontStyle.Bold)
        Me.profile.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(101, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.profile.ShadowColor = System.Drawing.Color.Empty
        Me.profile.ShowStats = True
        Me.profile.ShowStatus = True
        Me.profile.ShowVerified = True
        Me.profile.Size = New System.Drawing.Size(206, 253)
        Me.profile.Stat1Label = "Files"
        Me.profile.Stat1Value = "48"
        Me.profile.Stat2Label = "Links"
        Me.profile.Stat2Value = "23"
        Me.profile.Stat3Label = "Media"
        Me.profile.Stat3Value = "112"
        Me.profile.StatusColor = System.Drawing.Color.Empty
        Me.profile.Subtitle = "Lead designer"
        Me.profile.SubtitleColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.profile.SubtitleFont = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.profile.TabIndex = 0
        Me.profile.Text = "Layla Haddad"
        Me.profile.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.profile.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.profile.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.profile.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.profile.VerifiedColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepInfo
        '
        Me.sepInfo.BackColor = System.Drawing.Color.Transparent
        Me.sepInfo.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepInfo.HoverColor = System.Drawing.Color.Empty
        Me.sepInfo.LineColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(78, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.sepInfo.Location = New System.Drawing.Point(12, 279)
        Me.sepInfo.Name = "sepInfo"
        Me.sepInfo.OrnamentColor = System.Drawing.Color.Empty
        Me.sepInfo.Size = New System.Drawing.Size(206, 9)
        Me.sepInfo.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepInfo.TabIndex = 1
        Me.sepInfo.TabStop = False
        Me.sepInfo.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepInfo.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepInfo.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepInfo.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblMute
        '
        Me.lblMute.AnimationColor = System.Drawing.Color.Empty
        Me.lblMute.BackGradientColor = System.Drawing.Color.Empty
        Me.lblMute.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblMute.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblMute.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblMute.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblMute.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblMute.GlowColor = System.Drawing.Color.Empty
        Me.lblMute.HighlightColor = System.Drawing.Color.Empty
        Me.lblMute.LineColor = System.Drawing.Color.Empty
        Me.lblMute.LineGradientColor = System.Drawing.Color.Empty
        Me.lblMute.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblMute.Location = New System.Drawing.Point(15, 293)
        Me.lblMute.Name = "lblMute"
        Me.lblMute.OutlineColor = System.Drawing.Color.Empty
        Me.lblMute.ShadowColor = System.Drawing.Color.Empty
        Me.lblMute.Size = New System.Drawing.Size(129, 23)
        Me.lblMute.TabIndex = 2
        Me.lblMute.Text = "Mute notifications"
        Me.lblMute.TextGradientColor = System.Drawing.Color.Empty
        Me.lblMute.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblMute.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblMute.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblMute.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swMute
        '
        Me.swMute.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swMute.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swMute.GlowColor = System.Drawing.Color.Empty
        Me.swMute.LabelColor = System.Drawing.Color.Empty
        Me.swMute.Location = New System.Drawing.Point(163, 293)
        Me.swMute.Name = "swMute"
        Me.swMute.Size = New System.Drawing.Size(55, 23)
        Me.swMute.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swMute.SwitchWidth = 50
        Me.swMute.TabIndex = 3
        Me.swMute.TextColor = System.Drawing.Color.White
        Me.swMute.ThumbColorOff = System.Drawing.Color.White
        Me.swMute.ThumbColorOn = System.Drawing.Color.Empty
        Me.swMute.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swMute.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swMute.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swMute.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swMute.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.swMute.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(89, Byte), Integer))
        '
        'lblPin
        '
        Me.lblPin.AnimationColor = System.Drawing.Color.Empty
        Me.lblPin.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPin.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPin.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPin.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPin.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblPin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblPin.GlowColor = System.Drawing.Color.Empty
        Me.lblPin.HighlightColor = System.Drawing.Color.Empty
        Me.lblPin.LineColor = System.Drawing.Color.Empty
        Me.lblPin.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPin.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPin.Location = New System.Drawing.Point(15, 326)
        Me.lblPin.Name = "lblPin"
        Me.lblPin.OutlineColor = System.Drawing.Color.Empty
        Me.lblPin.ShadowColor = System.Drawing.Color.Empty
        Me.lblPin.Size = New System.Drawing.Size(129, 23)
        Me.lblPin.TabIndex = 4
        Me.lblPin.Text = "Pin conversation"
        Me.lblPin.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPin.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPin.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPin.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPin.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swPin
        '
        Me.swPin.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swPin.Checked = True
        Me.swPin.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swPin.GlowColor = System.Drawing.Color.Empty
        Me.swPin.LabelColor = System.Drawing.Color.Empty
        Me.swPin.Location = New System.Drawing.Point(163, 326)
        Me.swPin.Name = "swPin"
        Me.swPin.Size = New System.Drawing.Size(55, 23)
        Me.swPin.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swPin.SwitchWidth = 50
        Me.swPin.TabIndex = 5
        Me.swPin.TextColor = System.Drawing.Color.White
        Me.swPin.ThumbColorOff = System.Drawing.Color.White
        Me.swPin.ThumbColorOn = System.Drawing.Color.Empty
        Me.swPin.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swPin.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swPin.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swPin.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swPin.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.swPin.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(89, Byte), Integer))
        '
        'lblRead
        '
        Me.lblRead.AnimationColor = System.Drawing.Color.Empty
        Me.lblRead.BackGradientColor = System.Drawing.Color.Empty
        Me.lblRead.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblRead.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblRead.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblRead.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblRead.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblRead.GlowColor = System.Drawing.Color.Empty
        Me.lblRead.HighlightColor = System.Drawing.Color.Empty
        Me.lblRead.LineColor = System.Drawing.Color.Empty
        Me.lblRead.LineGradientColor = System.Drawing.Color.Empty
        Me.lblRead.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblRead.Location = New System.Drawing.Point(15, 359)
        Me.lblRead.Name = "lblRead"
        Me.lblRead.OutlineColor = System.Drawing.Color.Empty
        Me.lblRead.ShadowColor = System.Drawing.Color.Empty
        Me.lblRead.Size = New System.Drawing.Size(129, 23)
        Me.lblRead.TabIndex = 6
        Me.lblRead.Text = "Read receipts"
        Me.lblRead.TextGradientColor = System.Drawing.Color.Empty
        Me.lblRead.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblRead.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblRead.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblRead.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swRead
        '
        Me.swRead.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swRead.Checked = True
        Me.swRead.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swRead.GlowColor = System.Drawing.Color.Empty
        Me.swRead.LabelColor = System.Drawing.Color.Empty
        Me.swRead.Location = New System.Drawing.Point(163, 359)
        Me.swRead.Name = "swRead"
        Me.swRead.Size = New System.Drawing.Size(55, 23)
        Me.swRead.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swRead.SwitchWidth = 50
        Me.swRead.TabIndex = 7
        Me.swRead.TextColor = System.Drawing.Color.White
        Me.swRead.ThumbColorOff = System.Drawing.Color.White
        Me.swRead.ThumbColorOn = System.Drawing.Color.Empty
        Me.swRead.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swRead.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swRead.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swRead.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swRead.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.swRead.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(89, Byte), Integer))
        '
        'sepInfo2
        '
        Me.sepInfo2.BackColor = System.Drawing.Color.Transparent
        Me.sepInfo2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepInfo2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepInfo2.HoverColor = System.Drawing.Color.Empty
        Me.sepInfo2.LineColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(78, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.sepInfo2.Location = New System.Drawing.Point(12, 395)
        Me.sepInfo2.Name = "sepInfo2"
        Me.sepInfo2.OrnamentColor = System.Drawing.Color.Empty
        Me.sepInfo2.Size = New System.Drawing.Size(206, 9)
        Me.sepInfo2.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepInfo2.TabIndex = 8
        Me.sepInfo2.TabStop = False
        Me.sepInfo2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepInfo2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepInfo2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepInfo2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblStore
        '
        Me.lblStore.AnimationColor = System.Drawing.Color.Empty
        Me.lblStore.BackGradientColor = System.Drawing.Color.Empty
        Me.lblStore.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblStore.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblStore.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblStore.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblStore.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblStore.GlowColor = System.Drawing.Color.Empty
        Me.lblStore.HighlightColor = System.Drawing.Color.Empty
        Me.lblStore.LineColor = System.Drawing.Color.Empty
        Me.lblStore.LineGradientColor = System.Drawing.Color.Empty
        Me.lblStore.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblStore.Location = New System.Drawing.Point(15, 409)
        Me.lblStore.Name = "lblStore"
        Me.lblStore.OutlineColor = System.Drawing.Color.Empty
        Me.lblStore.ShadowColor = System.Drawing.Color.Empty
        Me.lblStore.Size = New System.Drawing.Size(171, 19)
        Me.lblStore.TabIndex = 9
        Me.lblStore.Text = "Shared storage"
        Me.lblStore.TextGradientColor = System.Drawing.Color.Empty
        Me.lblStore.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblStore.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblStore.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStore.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pbStore
        '
        Me.pbStore.BackColor = System.Drawing.Color.Transparent
        Me.pbStore.BarColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.pbStore.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(182, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.pbStore.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pbStore.BorderRadius = 7
        Me.pbStore.BufferColor = System.Drawing.Color.Empty
        Me.pbStore.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pbStore.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pbStore.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pbStore.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pbStore.Location = New System.Drawing.Point(15, 433)
        Me.pbStore.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbStore.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pbStore.Name = "pbStore"
        Me.pbStore.Size = New System.Drawing.Size(199, 12)
        Me.pbStore.TabIndex = 10
        Me.pbStore.TextColorOnBar = System.Drawing.Color.White
        Me.pbStore.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pbStore.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pbStore.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pbStore.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbStore.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.pbStore.Value = 64.0!
        '
        'lblStore2
        '
        Me.lblStore2.AnimationColor = System.Drawing.Color.Empty
        Me.lblStore2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblStore2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblStore2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblStore2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblStore2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStore2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblStore2.GlowColor = System.Drawing.Color.Empty
        Me.lblStore2.HighlightColor = System.Drawing.Color.Empty
        Me.lblStore2.LineColor = System.Drawing.Color.Empty
        Me.lblStore2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblStore2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblStore2.Location = New System.Drawing.Point(15, 451)
        Me.lblStore2.Name = "lblStore2"
        Me.lblStore2.OutlineColor = System.Drawing.Color.Empty
        Me.lblStore2.ShadowColor = System.Drawing.Color.Empty
        Me.lblStore2.Size = New System.Drawing.Size(199, 17)
        Me.lblStore2.TabIndex = 11
        Me.lblStore2.Text = "3.2 GB of 5 GB used"
        Me.lblStore2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblStore2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblStore2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblStore2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStore2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rate
        '
        Me.rate.BackColor = System.Drawing.Color.Transparent
        Me.rate.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rate.EmptyColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.rate.FilledColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.rate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.rate.HoverColor = System.Drawing.Color.Empty
        Me.rate.Location = New System.Drawing.Point(15, 482)
        Me.rate.Name = "rate"
        Me.rate.SecondaryColor = System.Drawing.Color.Empty
        Me.rate.Size = New System.Drawing.Size(137, 24)
        Me.rate.StarSize = 22
        Me.rate.TabIndex = 12
        Me.rate.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rate.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rate.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rate.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.rate.Value = 5.0!
        '
        'lblRate
        '
        Me.lblRate.AnimationColor = System.Drawing.Color.Empty
        Me.lblRate.BackGradientColor = System.Drawing.Color.Empty
        Me.lblRate.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblRate.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblRate.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblRate.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblRate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblRate.GlowColor = System.Drawing.Color.Empty
        Me.lblRate.HighlightColor = System.Drawing.Color.Empty
        Me.lblRate.LineColor = System.Drawing.Color.Empty
        Me.lblRate.LineGradientColor = System.Drawing.Color.Empty
        Me.lblRate.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblRate.Location = New System.Drawing.Point(15, 508)
        Me.lblRate.Name = "lblRate"
        Me.lblRate.OutlineColor = System.Drawing.Color.Empty
        Me.lblRate.ShadowColor = System.Drawing.Color.Empty
        Me.lblRate.Size = New System.Drawing.Size(199, 17)
        Me.lblRate.TabIndex = 13
        Me.lblRate.Text = "Rated by the team"
        Me.lblRate.TextGradientColor = System.Drawing.Color.Empty
        Me.lblRate.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblRate.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblRate.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblRate.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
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
        'FormPulseChat
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(16, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1097, 693)
        Me.Controls.Add(Me.bg)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormPulseChat"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pulse Chat"
        Me.bg.ResumeLayout(False)
        Me.header.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.rail.ResumeLayout(False)
        Me.convs.ResumeLayout(False)
        Me.row0.ResumeLayout(False)
        Me.row1.ResumeLayout(False)
        Me.row2.ResumeLayout(False)
        Me.row3.ResumeLayout(False)
        Me.row4.ResumeLayout(False)
        Me.row5.ResumeLayout(False)
        Me.chatTop.ResumeLayout(False)
        Me.bIn0.ResumeLayout(False)
        Me.bOut0.ResumeLayout(False)
        Me.bIn1.ResumeLayout(False)
        Me.bFile.ResumeLayout(False)
        Me.bOut1.ResumeLayout(False)
        Me.bIn2.ResumeLayout(False)
        Me.bType.ResumeLayout(False)
        Me.composer.ResumeLayout(False)
        Me.info.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents bg As monstermcGuiDll.MGradientPanel
    Friend WithEvents header As monstermcGuiDll.MPanel
    Friend WithEvents lblBrand As monstermcGuiDll.MLabel
    Friend WithEvents lblBrandSub As monstermcGuiDll.MLabel
    Friend WithEvents avBrand As monstermcGuiDll.MCircleButton
    Friend WithEvents ctlBox As monstermcGuiDll.MControlBox
    Friend WithEvents pnlRoot As monstermcGuiDll.MContainer
    Friend WithEvents rail As monstermcGuiDll.MPanel
    Friend WithEvents nav0 As monstermcGuiDll.MCircleButton
    Friend WithEvents nav1 As monstermcGuiDll.MCircleButton
    Friend WithEvents nav2 As monstermcGuiDll.MCircleButton
    Friend WithEvents nav3 As monstermcGuiDll.MCircleButton
    Friend WithEvents nav4 As monstermcGuiDll.MCircleButton
    Friend WithEvents navMe As monstermcGuiDll.MCircleButton
    Friend WithEvents convs As monstermcGuiDll.MPanel
    Friend WithEvents lblChats As monstermcGuiDll.MLabel
    Friend WithEvents txtSearch As monstermcGuiDll.MTextBox
    Friend WithEvents chipF0 As monstermcGuiDll.MChip
    Friend WithEvents chipF1 As monstermcGuiDll.MChip
    Friend WithEvents chipF2 As monstermcGuiDll.MChip
    Friend WithEvents row0 As monstermcGuiDll.MPanel
    Friend WithEvents av0 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm0 As monstermcGuiDll.MLabel
    Friend WithEvents pv0 As monstermcGuiDll.MLabel
    Friend WithEvents tm0 As monstermcGuiDll.MLabel
    Friend WithEvents bd0 As monstermcGuiDll.MLabel
    Friend WithEvents row1 As monstermcGuiDll.MPanel
    Friend WithEvents av1 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm1 As monstermcGuiDll.MLabel
    Friend WithEvents pv1 As monstermcGuiDll.MLabel
    Friend WithEvents tm1 As monstermcGuiDll.MLabel
    Friend WithEvents row2 As monstermcGuiDll.MPanel
    Friend WithEvents av2 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm2 As monstermcGuiDll.MLabel
    Friend WithEvents pv2 As monstermcGuiDll.MLabel
    Friend WithEvents tm2 As monstermcGuiDll.MLabel
    Friend WithEvents bd2 As monstermcGuiDll.MLabel
    Friend WithEvents row3 As monstermcGuiDll.MPanel
    Friend WithEvents av3 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm3 As monstermcGuiDll.MLabel
    Friend WithEvents pv3 As monstermcGuiDll.MLabel
    Friend WithEvents tm3 As monstermcGuiDll.MLabel
    Friend WithEvents row4 As monstermcGuiDll.MPanel
    Friend WithEvents av4 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm4 As monstermcGuiDll.MLabel
    Friend WithEvents pv4 As monstermcGuiDll.MLabel
    Friend WithEvents tm4 As monstermcGuiDll.MLabel
    Friend WithEvents bd4 As monstermcGuiDll.MLabel
    Friend WithEvents row5 As monstermcGuiDll.MPanel
    Friend WithEvents av5 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm5 As monstermcGuiDll.MLabel
    Friend WithEvents pv5 As monstermcGuiDll.MLabel
    Friend WithEvents tm5 As monstermcGuiDll.MLabel
    Friend WithEvents chatTop As monstermcGuiDll.MPanel
    Friend WithEvents avChat As monstermcGuiDll.MCircleButton
    Friend WithEvents lblPeer As monstermcGuiDll.MLabel
    Friend WithEvents lblPeerSt As monstermcGuiDll.MLabel
    Friend WithEvents indTyping As monstermcGuiDll.MProgressIndicator
    Friend WithEvents btnCall As monstermcGuiDll.MCircleButton
    Friend WithEvents btnVideo As monstermcGuiDll.MCircleButton
    Friend WithEvents sepToday As monstermcGuiDll.MHSeparator
    Friend WithEvents bIn0 As monstermcGuiDll.MPanel
    Friend WithEvents tIn0 As monstermcGuiDll.MLabel
    Friend WithEvents mIn0 As monstermcGuiDll.MLabel
    Friend WithEvents bOut0 As monstermcGuiDll.MPanel
    Friend WithEvents tOut0 As monstermcGuiDll.MLabel
    Friend WithEvents mOut0 As monstermcGuiDll.MLabel
    Friend WithEvents bIn1 As monstermcGuiDll.MPanel
    Friend WithEvents tIn1 As monstermcGuiDll.MLabel
    Friend WithEvents mIn1 As monstermcGuiDll.MLabel
    Friend WithEvents bFile As monstermcGuiDll.MPanel
    Friend WithEvents dlFile As monstermcGuiDll.MDownloadButton
    Friend WithEvents mFile As monstermcGuiDll.MLabel
    Friend WithEvents bOut1 As monstermcGuiDll.MPanel
    Friend WithEvents tOut1 As monstermcGuiDll.MLabel
    Friend WithEvents mOut1 As monstermcGuiDll.MLabel
    Friend WithEvents bIn2 As monstermcGuiDll.MPanel
    Friend WithEvents tIn2 As monstermcGuiDll.MLabel
    Friend WithEvents mIn2 As monstermcGuiDll.MLabel
    Friend WithEvents bType As monstermcGuiDll.MPanel
    Friend WithEvents indType As monstermcGuiDll.MProgressIndicator
    Friend WithEvents composer As monstermcGuiDll.MPanel
    Friend WithEvents btnAttach As monstermcGuiDll.MCircleButton
    Friend WithEvents txtMsg As monstermcGuiDll.MTextBox
    Friend WithEvents btnSend As monstermcGuiDll.MGradientButton
    Friend WithEvents info As monstermcGuiDll.MPanel
    Friend WithEvents profile As monstermcGuiDll.MUserProfile
    Friend WithEvents sepInfo As monstermcGuiDll.MHSeparator
    Friend WithEvents lblMute As monstermcGuiDll.MLabel
    Friend WithEvents swMute As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblPin As monstermcGuiDll.MLabel
    Friend WithEvents swPin As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblRead As monstermcGuiDll.MLabel
    Friend WithEvents swRead As monstermcGuiDll.MToggleSwitch
    Friend WithEvents sepInfo2 As monstermcGuiDll.MHSeparator
    Friend WithEvents lblStore As monstermcGuiDll.MLabel
    Friend WithEvents pbStore As monstermcGuiDll.MProgressBar
    Friend WithEvents lblStore2 As monstermcGuiDll.MLabel
    Friend WithEvents rate As monstermcGuiDll.MRatingStar
    Friend WithEvents lblRate As monstermcGuiDll.MLabel
    Friend WithEvents shadow As monstermcGuiDll.MShadowForm
    Friend WithEvents resizer As monstermcGuiDll.MResizeForm
    Friend WithEvents dragger As monstermcGuiDll.MDragControl
    Friend WithEvents closer As monstermcGuiDll.MCloseForm
End Class