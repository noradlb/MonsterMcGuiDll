' monstermcGui Test Desgin Libary - Design 07: "Remote Admin Tool" (dark, frameless, no theme frame)
' Window chrome is built from standalone components: MGradientPanel + MPanel header + MControlBox + MShadowForm + MResizeForm + MDragControl + MCloseForm.
' Add a Form named FormRemoteAdminTool and replace its Designer file with this one.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormRemoteAdminTool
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormRemoteAdminTool))
        Me.bg = New monstermcGuiDll.MGradientPanel()
        Me.header = New monstermcGuiDll.MPanel()
        Me.avBrand = New monstermcGuiDll.MCircleButton()
        Me.lblBrand = New monstermcGuiDll.MLabel()
        Me.tab0 = New monstermcGuiDll.MChip()
        Me.tab1 = New monstermcGuiDll.MChip()
        Me.tab2 = New monstermcGuiDll.MChip()
        Me.tab3 = New monstermcGuiDll.MChip()
        Me.tab4 = New monstermcGuiDll.MChip()
        Me.pillAdmin = New monstermcGuiDll.MLabel()
        Me.ctlBox = New monstermcGuiDll.MControlBox()
        Me.pnlRoot = New monstermcGuiDll.MContainer()
        Me.st0 = New monstermcGuiDll.MPanel()
        Me.stT0 = New monstermcGuiDll.MLabel()
        Me.stV0 = New monstermcGuiDll.MLabel()
        Me.stS0 = New monstermcGuiDll.MLabel()
        Me.stR0 = New monstermcGuiDll.MCircleProgressBar()
        Me.st1 = New monstermcGuiDll.MPanel()
        Me.stT1 = New monstermcGuiDll.MLabel()
        Me.stV1 = New monstermcGuiDll.MLabel()
        Me.stS1 = New monstermcGuiDll.MLabel()
        Me.stR1 = New monstermcGuiDll.MCircleProgressBar()
        Me.st2 = New monstermcGuiDll.MPanel()
        Me.stT2 = New monstermcGuiDll.MLabel()
        Me.stV2 = New monstermcGuiDll.MLabel()
        Me.stS2 = New monstermcGuiDll.MLabel()
        Me.stR2 = New monstermcGuiDll.MCircleProgressBar()
        Me.st3 = New monstermcGuiDll.MPanel()
        Me.stT3 = New monstermcGuiDll.MLabel()
        Me.stV3 = New monstermcGuiDll.MLabel()
        Me.stS3 = New monstermcGuiDll.MLabel()
        Me.stR3 = New monstermcGuiDll.MCircleProgressBar()
        Me.cardFleet = New monstermcGuiDll.MPanel()
        Me.lblFleetT = New monstermcGuiDll.MLabel()
        Me.txtFilter = New monstermcGuiDll.MTextBox()
        Me.chipF0 = New monstermcGuiDll.MChip()
        Me.chipF1 = New monstermcGuiDll.MChip()
        Me.chipF2 = New monstermcGuiDll.MChip()
        Me.chipF3 = New monstermcGuiDll.MChip()
        Me.sepFleet = New monstermcGuiDll.MHSeparator()
        Me.hd0 = New monstermcGuiDll.MLabel()
        Me.hd1 = New monstermcGuiDll.MLabel()
        Me.hd2 = New monstermcGuiDll.MLabel()
        Me.hd3 = New monstermcGuiDll.MLabel()
        Me.hd4 = New monstermcGuiDll.MLabel()
        Me.hd5 = New monstermcGuiDll.MLabel()
        Me.mr0 = New monstermcGuiDll.MPanel()
        Me.av0 = New monstermcGuiDll.MCircleButton()
        Me.nm0 = New monstermcGuiDll.MLabel()
        Me.sb0 = New monstermcGuiDll.MLabel()
        Me.pl0 = New monstermcGuiDll.MLabel()
        Me.cpu0 = New monstermcGuiDll.MProgressBar()
        Me.cl0 = New monstermcGuiDll.MLabel()
        Me.rm0 = New monstermcGuiDll.MLabel()
        Me.pg0 = New monstermcGuiDll.MLabel()
        Me.os0 = New monstermcGuiDll.MLabel()
        Me.hov0 = New monstermcGuiDll.MButtonHoverEffect()
        Me.mr1 = New monstermcGuiDll.MPanel()
        Me.av1 = New monstermcGuiDll.MCircleButton()
        Me.nm1 = New monstermcGuiDll.MLabel()
        Me.sb1 = New monstermcGuiDll.MLabel()
        Me.pl1 = New monstermcGuiDll.MLabel()
        Me.cpu1 = New monstermcGuiDll.MProgressBar()
        Me.cl1 = New monstermcGuiDll.MLabel()
        Me.rm1 = New monstermcGuiDll.MLabel()
        Me.pg1 = New monstermcGuiDll.MLabel()
        Me.os1 = New monstermcGuiDll.MLabel()
        Me.hov1 = New monstermcGuiDll.MButtonHoverEffect()
        Me.mr2 = New monstermcGuiDll.MPanel()
        Me.av2 = New monstermcGuiDll.MCircleButton()
        Me.nm2 = New monstermcGuiDll.MLabel()
        Me.sb2 = New monstermcGuiDll.MLabel()
        Me.pl2 = New monstermcGuiDll.MLabel()
        Me.cpu2 = New monstermcGuiDll.MProgressBar()
        Me.cl2 = New monstermcGuiDll.MLabel()
        Me.rm2 = New monstermcGuiDll.MLabel()
        Me.pg2 = New monstermcGuiDll.MLabel()
        Me.os2 = New monstermcGuiDll.MLabel()
        Me.hov2 = New monstermcGuiDll.MButtonHoverEffect()
        Me.mr3 = New monstermcGuiDll.MPanel()
        Me.av3 = New monstermcGuiDll.MCircleButton()
        Me.nm3 = New monstermcGuiDll.MLabel()
        Me.sb3 = New monstermcGuiDll.MLabel()
        Me.pl3 = New monstermcGuiDll.MLabel()
        Me.cpu3 = New monstermcGuiDll.MProgressBar()
        Me.cl3 = New monstermcGuiDll.MLabel()
        Me.rm3 = New monstermcGuiDll.MLabel()
        Me.pg3 = New monstermcGuiDll.MLabel()
        Me.os3 = New monstermcGuiDll.MLabel()
        Me.hov3 = New monstermcGuiDll.MButtonHoverEffect()
        Me.mr4 = New monstermcGuiDll.MPanel()
        Me.av4 = New monstermcGuiDll.MCircleButton()
        Me.nm4 = New monstermcGuiDll.MLabel()
        Me.sb4 = New monstermcGuiDll.MLabel()
        Me.pl4 = New monstermcGuiDll.MLabel()
        Me.cpu4 = New monstermcGuiDll.MProgressBar()
        Me.cl4 = New monstermcGuiDll.MLabel()
        Me.rm4 = New monstermcGuiDll.MLabel()
        Me.pg4 = New monstermcGuiDll.MLabel()
        Me.os4 = New monstermcGuiDll.MLabel()
        Me.hov4 = New monstermcGuiDll.MButtonHoverEffect()
        Me.mr5 = New monstermcGuiDll.MPanel()
        Me.av5 = New monstermcGuiDll.MCircleButton()
        Me.nm5 = New monstermcGuiDll.MLabel()
        Me.sb5 = New monstermcGuiDll.MLabel()
        Me.pl5 = New monstermcGuiDll.MLabel()
        Me.cpu5 = New monstermcGuiDll.MProgressBar()
        Me.cl5 = New monstermcGuiDll.MLabel()
        Me.rm5 = New monstermcGuiDll.MLabel()
        Me.pg5 = New monstermcGuiDll.MLabel()
        Me.os5 = New monstermcGuiDll.MLabel()
        Me.hov5 = New monstermcGuiDll.MButtonHoverEffect()
        Me.mr6 = New monstermcGuiDll.MPanel()
        Me.av6 = New monstermcGuiDll.MCircleButton()
        Me.nm6 = New monstermcGuiDll.MLabel()
        Me.sb6 = New monstermcGuiDll.MLabel()
        Me.pl6 = New monstermcGuiDll.MLabel()
        Me.cpu6 = New monstermcGuiDll.MProgressBar()
        Me.cl6 = New monstermcGuiDll.MLabel()
        Me.rm6 = New monstermcGuiDll.MLabel()
        Me.pg6 = New monstermcGuiDll.MLabel()
        Me.os6 = New monstermcGuiDll.MLabel()
        Me.hov6 = New monstermcGuiDll.MButtonHoverEffect()
        Me.mr7 = New monstermcGuiDll.MPanel()
        Me.av7 = New monstermcGuiDll.MCircleButton()
        Me.nm7 = New monstermcGuiDll.MLabel()
        Me.sb7 = New monstermcGuiDll.MLabel()
        Me.pl7 = New monstermcGuiDll.MLabel()
        Me.cpu7 = New monstermcGuiDll.MProgressBar()
        Me.cl7 = New monstermcGuiDll.MLabel()
        Me.rm7 = New monstermcGuiDll.MLabel()
        Me.pg7 = New monstermcGuiDll.MLabel()
        Me.os7 = New monstermcGuiDll.MLabel()
        Me.hov7 = New monstermcGuiDll.MButtonHoverEffect()
        Me.lblPage = New monstermcGuiDll.MLabel()
        Me.pbSync = New monstermcGuiDll.MProgressBar()
        Me.lblSync = New monstermcGuiDll.MLabel()
        Me.cardSel = New monstermcGuiDll.MPanel()
        Me.lblSelT = New monstermcGuiDll.MLabel()
        Me.plSel = New monstermcGuiDll.MLabel()
        Me.avSel = New monstermcGuiDll.MCircleButton()
        Me.lblSelN = New monstermcGuiDll.MLabel()
        Me.lblSelI = New monstermcGuiDll.MLabel()
        Me.lblSelU = New monstermcGuiDll.MLabel()
        Me.rgCpu = New monstermcGuiDll.MCircleProgressBar()
        Me.rgRam = New monstermcGuiDll.MCircleProgressBar()
        Me.rgDisk = New monstermcGuiDll.MCircleProgressBar()
        Me.act0 = New monstermcGuiDll.MGradientButton()
        Me.act1 = New monstermcGuiDll.MGradientButton()
        Me.act2 = New monstermcGuiDll.MGradientButton()
        Me.act3 = New monstermcGuiDll.MGradientButton()
        Me.cardTerm = New monstermcGuiDll.MPanel()
        Me.lblTermT = New monstermcGuiDll.MLabel()
        Me.plTerm = New monstermcGuiDll.MLabel()
        Me.txtTerm = New monstermcGuiDll.MTextBox()
        Me.txtCmd = New monstermcGuiDll.MTextBox()
        Me.btnRun = New monstermcGuiDll.MGradientButton()
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.bg.SuspendLayout()
        Me.header.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.st0.SuspendLayout()
        Me.st1.SuspendLayout()
        Me.st2.SuspendLayout()
        Me.st3.SuspendLayout()
        Me.cardFleet.SuspendLayout()
        Me.mr0.SuspendLayout()
        Me.mr1.SuspendLayout()
        Me.mr2.SuspendLayout()
        Me.mr3.SuspendLayout()
        Me.mr4.SuspendLayout()
        Me.mr5.SuspendLayout()
        Me.mr6.SuspendLayout()
        Me.mr7.SuspendLayout()
        Me.cardSel.SuspendLayout()
        Me.cardTerm.SuspendLayout()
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
        Me.bg.EndColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(16, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.bg.GradientAngle = 135.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bg.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bg.Size = New System.Drawing.Size(1200, 711)
        Me.bg.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bg.StartColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(11, Byte), Integer), CType(CType(20, Byte), Integer))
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
        Me.header.Controls.Add(Me.tab0)
        Me.header.Controls.Add(Me.tab1)
        Me.header.Controls.Add(Me.tab2)
        Me.header.Controls.Add(Me.tab3)
        Me.header.Controls.Add(Me.tab4)
        Me.header.Controls.Add(Me.pillAdmin)
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.Elevation = 2
        Me.header.FillColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(30, Byte), Integer))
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
        Me.avBrand.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.avBrand.ForeColor = System.Drawing.Color.White
        Me.avBrand.HoverColor = System.Drawing.Color.Transparent
        Me.avBrand.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.HoverRingColor = System.Drawing.Color.Empty
        Me.avBrand.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avBrand.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avBrand.ImagePadding = 0
        Me.avBrand.Location = New System.Drawing.Point(17, 5)
        Me.avBrand.Name = "avBrand"
        Me.avBrand.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.avBrand.PressedColor = System.Drawing.Color.Transparent
        Me.avBrand.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avBrand.RingColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.avBrand.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.avBrand.RingThickness = 2
        Me.avBrand.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.Size = New System.Drawing.Size(38, 38)
        Me.avBrand.TabIndex = 0
        Me.avBrand.Text = "RA"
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
        Me.lblBrand.Size = New System.Drawing.Size(171, 31)
        Me.lblBrand.TabIndex = 1
        Me.lblBrand.Text = "RemoteAdmin"
        Me.lblBrand.TextGradientColor = System.Drawing.Color.Empty
        Me.lblBrand.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBrand.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBrand.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBrand.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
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
        Me.tab0.FillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.tab0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab0.ForeColor = System.Drawing.Color.White
        Me.tab0.HoverColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.tab0.ImageSize = 18
        Me.tab0.ImageSpacing = 6
        Me.tab0.Location = New System.Drawing.Point(283, 11)
        Me.tab0.Name = "tab0"
        Me.tab0.PressedColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tab0.Selected = True
        Me.tab0.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tab0.SelectedTextColor = System.Drawing.Color.White
        Me.tab0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab0.Size = New System.Drawing.Size(89, 28)
        Me.tab0.TabIndex = 2
        Me.tab0.Text = "Fleet"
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
        Me.tab1.FillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.tab1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab1.ForeColor = System.Drawing.Color.White
        Me.tab1.HoverColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.tab1.ImageSize = 18
        Me.tab1.ImageSpacing = 6
        Me.tab1.Location = New System.Drawing.Point(379, 11)
        Me.tab1.Name = "tab1"
        Me.tab1.PressedColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tab1.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tab1.SelectedTextColor = System.Drawing.Color.White
        Me.tab1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab1.Size = New System.Drawing.Size(89, 28)
        Me.tab1.TabIndex = 3
        Me.tab1.Text = "Processes"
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
        Me.tab2.FillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.tab2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab2.ForeColor = System.Drawing.Color.White
        Me.tab2.HoverColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.tab2.ImageSize = 18
        Me.tab2.ImageSpacing = 6
        Me.tab2.Location = New System.Drawing.Point(475, 11)
        Me.tab2.Name = "tab2"
        Me.tab2.PressedColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tab2.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tab2.SelectedTextColor = System.Drawing.Color.White
        Me.tab2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab2.Size = New System.Drawing.Size(89, 28)
        Me.tab2.TabIndex = 4
        Me.tab2.Text = "Files"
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
        Me.tab3.FillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.tab3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab3.ForeColor = System.Drawing.Color.White
        Me.tab3.HoverColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.tab3.ImageSize = 18
        Me.tab3.ImageSpacing = 6
        Me.tab3.Location = New System.Drawing.Point(571, 11)
        Me.tab3.Name = "tab3"
        Me.tab3.PressedColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tab3.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tab3.SelectedTextColor = System.Drawing.Color.White
        Me.tab3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab3.Size = New System.Drawing.Size(89, 28)
        Me.tab3.TabIndex = 5
        Me.tab3.Text = "Terminal"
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
        Me.tab4.FillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.tab4.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab4.ForeColor = System.Drawing.Color.White
        Me.tab4.HoverColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.tab4.ImageSize = 18
        Me.tab4.ImageSpacing = 6
        Me.tab4.Location = New System.Drawing.Point(667, 11)
        Me.tab4.Name = "tab4"
        Me.tab4.PressedColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tab4.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tab4.SelectedTextColor = System.Drawing.Color.White
        Me.tab4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab4.Size = New System.Drawing.Size(89, 28)
        Me.tab4.TabIndex = 6
        Me.tab4.Text = "Logs"
        Me.tab4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tab4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tab4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tab4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pillAdmin
        '
        Me.pillAdmin.AnimationColor = System.Drawing.Color.Empty
        Me.pillAdmin.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.pillAdmin.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pillAdmin.BorderRadius = 11
        Me.pillAdmin.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pillAdmin.DisabledForeColor = System.Drawing.Color.Empty
        Me.pillAdmin.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pillAdmin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pillAdmin.GlowColor = System.Drawing.Color.Empty
        Me.pillAdmin.HighlightColor = System.Drawing.Color.Empty
        Me.pillAdmin.LineColor = System.Drawing.Color.Empty
        Me.pillAdmin.LineGradientColor = System.Drawing.Color.Empty
        Me.pillAdmin.LinkHoverColor = System.Drawing.Color.Empty
        Me.pillAdmin.Location = New System.Drawing.Point(943, 15)
        Me.pillAdmin.Name = "pillAdmin"
        Me.pillAdmin.OutlineColor = System.Drawing.Color.Empty
        Me.pillAdmin.ShadowColor = System.Drawing.Color.Empty
        Me.pillAdmin.Size = New System.Drawing.Size(86, 19)
        Me.pillAdmin.TabIndex = 7
        Me.pillAdmin.Text = "admin@corp"
        Me.pillAdmin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pillAdmin.TextGradientColor = System.Drawing.Color.Empty
        Me.pillAdmin.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pillAdmin.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pillAdmin.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pillAdmin.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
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
        Me.pnlRoot.Controls.Add(Me.st0)
        Me.pnlRoot.Controls.Add(Me.st1)
        Me.pnlRoot.Controls.Add(Me.st2)
        Me.pnlRoot.Controls.Add(Me.st3)
        Me.pnlRoot.Controls.Add(Me.cardFleet)
        Me.pnlRoot.Controls.Add(Me.cardSel)
        Me.pnlRoot.Controls.Add(Me.cardTerm)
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
        Me.pnlRoot.Size = New System.Drawing.Size(1200, 662)
        Me.pnlRoot.TabIndex = 1
        '
        'st0
        '
        Me.st0.BackColor = System.Drawing.Color.Transparent
        Me.st0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.st0.BorderGradientColor = System.Drawing.Color.Empty
        Me.st0.BorderRadius = 16
        Me.st0.Controls.Add(Me.stT0)
        Me.st0.Controls.Add(Me.stV0)
        Me.st0.Controls.Add(Me.stS0)
        Me.st0.Controls.Add(Me.stR0)
        Me.st0.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.st0.FillGradientColor = System.Drawing.Color.Empty
        Me.st0.HoverBorderColor = System.Drawing.Color.Empty
        Me.st0.HoverFillColor = System.Drawing.Color.Empty
        Me.st0.Location = New System.Drawing.Point(14, 10)
        Me.st0.Name = "st0"
        Me.st0.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.st0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.st0.Size = New System.Drawing.Size(201, 90)
        Me.st0.TabIndex = 0
        '
        'stT0
        '
        Me.stT0.AnimationColor = System.Drawing.Color.Empty
        Me.stT0.BackGradientColor = System.Drawing.Color.Empty
        Me.stT0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.stT0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stT0.DisabledForeColor = System.Drawing.Color.Empty
        Me.stT0.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stT0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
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
        Me.stT0.Text = "Machines online"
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
        Me.stV0.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.stV0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.stV0.GlowColor = System.Drawing.Color.Empty
        Me.stV0.HighlightColor = System.Drawing.Color.Empty
        Me.stV0.LineColor = System.Drawing.Color.Empty
        Me.stV0.LineGradientColor = System.Drawing.Color.Empty
        Me.stV0.LinkHoverColor = System.Drawing.Color.Empty
        Me.stV0.Location = New System.Drawing.Point(15, 28)
        Me.stV0.Name = "stV0"
        Me.stV0.OutlineColor = System.Drawing.Color.Empty
        Me.stV0.ShadowColor = System.Drawing.Color.Empty
        Me.stV0.Size = New System.Drawing.Size(111, 35)
        Me.stV0.TabIndex = 1
        Me.stV0.Text = "128"
        Me.stV0.TextGradientColor = System.Drawing.Color.Empty
        Me.stV0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stV0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stV0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stV0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'stS0
        '
        Me.stS0.AnimationColor = System.Drawing.Color.Empty
        Me.stS0.BackGradientColor = System.Drawing.Color.Empty
        Me.stS0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.stS0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stS0.DisabledForeColor = System.Drawing.Color.Empty
        Me.stS0.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.stS0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.stS0.GlowColor = System.Drawing.Color.Empty
        Me.stS0.HighlightColor = System.Drawing.Color.Empty
        Me.stS0.LineColor = System.Drawing.Color.Empty
        Me.stS0.LineGradientColor = System.Drawing.Color.Empty
        Me.stS0.LinkHoverColor = System.Drawing.Color.Empty
        Me.stS0.Location = New System.Drawing.Point(15, 64)
        Me.stS0.Name = "stS0"
        Me.stS0.OutlineColor = System.Drawing.Color.Empty
        Me.stS0.ShadowColor = System.Drawing.Color.Empty
        Me.stS0.Size = New System.Drawing.Size(120, 17)
        Me.stS0.TabIndex = 2
        Me.stS0.Text = "of 150 managed"
        Me.stS0.TextGradientColor = System.Drawing.Color.Empty
        Me.stS0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stS0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stS0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stS0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'stR0
        '
        Me.stR0.BackColor = System.Drawing.Color.Transparent
        Me.stR0.BarColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.stR0.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.stR0.BufferColor = System.Drawing.Color.Empty
        Me.stR0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stR0.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.stR0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.stR0.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.stR0.InnerColor = System.Drawing.Color.Empty
        Me.stR0.Location = New System.Drawing.Point(129, 19)
        Me.stR0.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.stR0.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.stR0.Name = "stR0"
        Me.stR0.Size = New System.Drawing.Size(55, 55)
        Me.stR0.SubTextColor = System.Drawing.Color.Empty
        Me.stR0.TabIndex = 3
        Me.stR0.Thickness = 6
        Me.stR0.TickColor = System.Drawing.Color.Empty
        Me.stR0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stR0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stR0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stR0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.stR0.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.stR0.Value = 85.0!
        '
        'st1
        '
        Me.st1.BackColor = System.Drawing.Color.Transparent
        Me.st1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.st1.BorderGradientColor = System.Drawing.Color.Empty
        Me.st1.BorderRadius = 16
        Me.st1.Controls.Add(Me.stT1)
        Me.st1.Controls.Add(Me.stV1)
        Me.st1.Controls.Add(Me.stS1)
        Me.st1.Controls.Add(Me.stR1)
        Me.st1.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.st1.FillGradientColor = System.Drawing.Color.Empty
        Me.st1.HoverBorderColor = System.Drawing.Color.Empty
        Me.st1.HoverFillColor = System.Drawing.Color.Empty
        Me.st1.Location = New System.Drawing.Point(228, 10)
        Me.st1.Name = "st1"
        Me.st1.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.st1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.st1.Size = New System.Drawing.Size(201, 90)
        Me.st1.TabIndex = 1
        '
        'stT1
        '
        Me.stT1.AnimationColor = System.Drawing.Color.Empty
        Me.stT1.BackGradientColor = System.Drawing.Color.Empty
        Me.stT1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.stT1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stT1.DisabledForeColor = System.Drawing.Color.Empty
        Me.stT1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stT1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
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
        Me.stT1.Text = "Active alerts"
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
        Me.stV1.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.stV1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.stV1.GlowColor = System.Drawing.Color.Empty
        Me.stV1.HighlightColor = System.Drawing.Color.Empty
        Me.stV1.LineColor = System.Drawing.Color.Empty
        Me.stV1.LineGradientColor = System.Drawing.Color.Empty
        Me.stV1.LinkHoverColor = System.Drawing.Color.Empty
        Me.stV1.Location = New System.Drawing.Point(15, 28)
        Me.stV1.Name = "stV1"
        Me.stV1.OutlineColor = System.Drawing.Color.Empty
        Me.stV1.ShadowColor = System.Drawing.Color.Empty
        Me.stV1.Size = New System.Drawing.Size(111, 35)
        Me.stV1.TabIndex = 1
        Me.stV1.Text = "7"
        Me.stV1.TextGradientColor = System.Drawing.Color.Empty
        Me.stV1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stV1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stV1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stV1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'stS1
        '
        Me.stS1.AnimationColor = System.Drawing.Color.Empty
        Me.stS1.BackGradientColor = System.Drawing.Color.Empty
        Me.stS1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.stS1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stS1.DisabledForeColor = System.Drawing.Color.Empty
        Me.stS1.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.stS1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.stS1.GlowColor = System.Drawing.Color.Empty
        Me.stS1.HighlightColor = System.Drawing.Color.Empty
        Me.stS1.LineColor = System.Drawing.Color.Empty
        Me.stS1.LineGradientColor = System.Drawing.Color.Empty
        Me.stS1.LinkHoverColor = System.Drawing.Color.Empty
        Me.stS1.Location = New System.Drawing.Point(15, 64)
        Me.stS1.Name = "stS1"
        Me.stS1.OutlineColor = System.Drawing.Color.Empty
        Me.stS1.ShadowColor = System.Drawing.Color.Empty
        Me.stS1.Size = New System.Drawing.Size(120, 17)
        Me.stS1.TabIndex = 2
        Me.stS1.Text = "3 critical"
        Me.stS1.TextGradientColor = System.Drawing.Color.Empty
        Me.stS1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stS1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stS1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stS1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'stR1
        '
        Me.stR1.BackColor = System.Drawing.Color.Transparent
        Me.stR1.BarColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.stR1.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.stR1.BufferColor = System.Drawing.Color.Empty
        Me.stR1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stR1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.stR1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.stR1.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.stR1.InnerColor = System.Drawing.Color.Empty
        Me.stR1.Location = New System.Drawing.Point(129, 19)
        Me.stR1.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.stR1.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.stR1.Name = "stR1"
        Me.stR1.Size = New System.Drawing.Size(55, 55)
        Me.stR1.SubTextColor = System.Drawing.Color.Empty
        Me.stR1.TabIndex = 3
        Me.stR1.Thickness = 6
        Me.stR1.TickColor = System.Drawing.Color.Empty
        Me.stR1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stR1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stR1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stR1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.stR1.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.stR1.Value = 35.0!
        '
        'st2
        '
        Me.st2.BackColor = System.Drawing.Color.Transparent
        Me.st2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.st2.BorderGradientColor = System.Drawing.Color.Empty
        Me.st2.BorderRadius = 16
        Me.st2.Controls.Add(Me.stT2)
        Me.st2.Controls.Add(Me.stV2)
        Me.st2.Controls.Add(Me.stS2)
        Me.st2.Controls.Add(Me.stR2)
        Me.st2.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.st2.FillGradientColor = System.Drawing.Color.Empty
        Me.st2.HoverBorderColor = System.Drawing.Color.Empty
        Me.st2.HoverFillColor = System.Drawing.Color.Empty
        Me.st2.Location = New System.Drawing.Point(442, 10)
        Me.st2.Name = "st2"
        Me.st2.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.st2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.st2.Size = New System.Drawing.Size(201, 90)
        Me.st2.TabIndex = 2
        '
        'stT2
        '
        Me.stT2.AnimationColor = System.Drawing.Color.Empty
        Me.stT2.BackGradientColor = System.Drawing.Color.Empty
        Me.stT2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.stT2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stT2.DisabledForeColor = System.Drawing.Color.Empty
        Me.stT2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stT2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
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
        Me.stT2.Text = "Average CPU"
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
        Me.stV2.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.stV2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.stV2.GlowColor = System.Drawing.Color.Empty
        Me.stV2.HighlightColor = System.Drawing.Color.Empty
        Me.stV2.LineColor = System.Drawing.Color.Empty
        Me.stV2.LineGradientColor = System.Drawing.Color.Empty
        Me.stV2.LinkHoverColor = System.Drawing.Color.Empty
        Me.stV2.Location = New System.Drawing.Point(15, 28)
        Me.stV2.Name = "stV2"
        Me.stV2.OutlineColor = System.Drawing.Color.Empty
        Me.stV2.ShadowColor = System.Drawing.Color.Empty
        Me.stV2.Size = New System.Drawing.Size(111, 35)
        Me.stV2.TabIndex = 1
        Me.stV2.Text = "42%"
        Me.stV2.TextGradientColor = System.Drawing.Color.Empty
        Me.stV2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stV2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stV2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stV2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'stS2
        '
        Me.stS2.AnimationColor = System.Drawing.Color.Empty
        Me.stS2.BackGradientColor = System.Drawing.Color.Empty
        Me.stS2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.stS2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stS2.DisabledForeColor = System.Drawing.Color.Empty
        Me.stS2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.stS2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.stS2.GlowColor = System.Drawing.Color.Empty
        Me.stS2.HighlightColor = System.Drawing.Color.Empty
        Me.stS2.LineColor = System.Drawing.Color.Empty
        Me.stS2.LineGradientColor = System.Drawing.Color.Empty
        Me.stS2.LinkHoverColor = System.Drawing.Color.Empty
        Me.stS2.Location = New System.Drawing.Point(15, 64)
        Me.stS2.Name = "stS2"
        Me.stS2.OutlineColor = System.Drawing.Color.Empty
        Me.stS2.ShadowColor = System.Drawing.Color.Empty
        Me.stS2.Size = New System.Drawing.Size(120, 17)
        Me.stS2.TabIndex = 2
        Me.stS2.Text = "last 15 minutes"
        Me.stS2.TextGradientColor = System.Drawing.Color.Empty
        Me.stS2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stS2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stS2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stS2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'stR2
        '
        Me.stR2.BackColor = System.Drawing.Color.Transparent
        Me.stR2.BarColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.stR2.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.stR2.BufferColor = System.Drawing.Color.Empty
        Me.stR2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stR2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.stR2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.stR2.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.stR2.InnerColor = System.Drawing.Color.Empty
        Me.stR2.Location = New System.Drawing.Point(129, 19)
        Me.stR2.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.stR2.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.stR2.Name = "stR2"
        Me.stR2.Size = New System.Drawing.Size(55, 55)
        Me.stR2.SubTextColor = System.Drawing.Color.Empty
        Me.stR2.TabIndex = 3
        Me.stR2.Thickness = 6
        Me.stR2.TickColor = System.Drawing.Color.Empty
        Me.stR2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stR2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stR2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stR2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.stR2.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.stR2.Value = 42.0!
        '
        'st3
        '
        Me.st3.BackColor = System.Drawing.Color.Transparent
        Me.st3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.st3.BorderGradientColor = System.Drawing.Color.Empty
        Me.st3.BorderRadius = 16
        Me.st3.Controls.Add(Me.stT3)
        Me.st3.Controls.Add(Me.stV3)
        Me.st3.Controls.Add(Me.stS3)
        Me.st3.Controls.Add(Me.stR3)
        Me.st3.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.st3.FillGradientColor = System.Drawing.Color.Empty
        Me.st3.HoverBorderColor = System.Drawing.Color.Empty
        Me.st3.HoverFillColor = System.Drawing.Color.Empty
        Me.st3.Location = New System.Drawing.Point(657, 10)
        Me.st3.Name = "st3"
        Me.st3.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.st3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.st3.Size = New System.Drawing.Size(201, 90)
        Me.st3.TabIndex = 3
        '
        'stT3
        '
        Me.stT3.AnimationColor = System.Drawing.Color.Empty
        Me.stT3.BackGradientColor = System.Drawing.Color.Empty
        Me.stT3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.stT3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stT3.DisabledForeColor = System.Drawing.Color.Empty
        Me.stT3.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stT3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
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
        Me.stT3.Text = "Network traffic"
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
        Me.stV3.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.stV3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.stV3.GlowColor = System.Drawing.Color.Empty
        Me.stV3.HighlightColor = System.Drawing.Color.Empty
        Me.stV3.LineColor = System.Drawing.Color.Empty
        Me.stV3.LineGradientColor = System.Drawing.Color.Empty
        Me.stV3.LinkHoverColor = System.Drawing.Color.Empty
        Me.stV3.Location = New System.Drawing.Point(15, 28)
        Me.stV3.Name = "stV3"
        Me.stV3.OutlineColor = System.Drawing.Color.Empty
        Me.stV3.ShadowColor = System.Drawing.Color.Empty
        Me.stV3.Size = New System.Drawing.Size(111, 35)
        Me.stV3.TabIndex = 1
        Me.stV3.Text = "1.8"
        Me.stV3.TextGradientColor = System.Drawing.Color.Empty
        Me.stV3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stV3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stV3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stV3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'stS3
        '
        Me.stS3.AnimationColor = System.Drawing.Color.Empty
        Me.stS3.BackGradientColor = System.Drawing.Color.Empty
        Me.stS3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.stS3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stS3.DisabledForeColor = System.Drawing.Color.Empty
        Me.stS3.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.stS3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.stS3.GlowColor = System.Drawing.Color.Empty
        Me.stS3.HighlightColor = System.Drawing.Color.Empty
        Me.stS3.LineColor = System.Drawing.Color.Empty
        Me.stS3.LineGradientColor = System.Drawing.Color.Empty
        Me.stS3.LinkHoverColor = System.Drawing.Color.Empty
        Me.stS3.Location = New System.Drawing.Point(15, 64)
        Me.stS3.Name = "stS3"
        Me.stS3.OutlineColor = System.Drawing.Color.Empty
        Me.stS3.ShadowColor = System.Drawing.Color.Empty
        Me.stS3.Size = New System.Drawing.Size(120, 17)
        Me.stS3.TabIndex = 2
        Me.stS3.Text = "Gbps total"
        Me.stS3.TextGradientColor = System.Drawing.Color.Empty
        Me.stS3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stS3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stS3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stS3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'stR3
        '
        Me.stR3.BackColor = System.Drawing.Color.Transparent
        Me.stR3.BarColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.stR3.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.stR3.BufferColor = System.Drawing.Color.Empty
        Me.stR3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.stR3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.stR3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.stR3.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.stR3.InnerColor = System.Drawing.Color.Empty
        Me.stR3.Location = New System.Drawing.Point(129, 19)
        Me.stR3.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.stR3.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.stR3.Name = "stR3"
        Me.stR3.Size = New System.Drawing.Size(55, 55)
        Me.stR3.SubTextColor = System.Drawing.Color.Empty
        Me.stR3.TabIndex = 3
        Me.stR3.Thickness = 6
        Me.stR3.TickColor = System.Drawing.Color.Empty
        Me.stR3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.stR3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.stR3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stR3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.stR3.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.stR3.Value = 64.0!
        '
        'cardFleet
        '
        Me.cardFleet.BackColor = System.Drawing.Color.Transparent
        Me.cardFleet.BorderColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cardFleet.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardFleet.BorderRadius = 16
        Me.cardFleet.Controls.Add(Me.lblFleetT)
        Me.cardFleet.Controls.Add(Me.txtFilter)
        Me.cardFleet.Controls.Add(Me.chipF0)
        Me.cardFleet.Controls.Add(Me.chipF1)
        Me.cardFleet.Controls.Add(Me.chipF2)
        Me.cardFleet.Controls.Add(Me.chipF3)
        Me.cardFleet.Controls.Add(Me.sepFleet)
        Me.cardFleet.Controls.Add(Me.hd0)
        Me.cardFleet.Controls.Add(Me.hd1)
        Me.cardFleet.Controls.Add(Me.hd2)
        Me.cardFleet.Controls.Add(Me.hd3)
        Me.cardFleet.Controls.Add(Me.hd4)
        Me.cardFleet.Controls.Add(Me.hd5)
        Me.cardFleet.Controls.Add(Me.mr0)
        Me.cardFleet.Controls.Add(Me.mr1)
        Me.cardFleet.Controls.Add(Me.mr2)
        Me.cardFleet.Controls.Add(Me.mr3)
        Me.cardFleet.Controls.Add(Me.mr4)
        Me.cardFleet.Controls.Add(Me.mr5)
        Me.cardFleet.Controls.Add(Me.mr6)
        Me.cardFleet.Controls.Add(Me.mr7)
        Me.cardFleet.Controls.Add(Me.lblPage)
        Me.cardFleet.Controls.Add(Me.pbSync)
        Me.cardFleet.Controls.Add(Me.lblSync)
        Me.cardFleet.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.cardFleet.FillGradientColor = System.Drawing.Color.Empty
        Me.cardFleet.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardFleet.HoverFillColor = System.Drawing.Color.Empty
        Me.cardFleet.Location = New System.Drawing.Point(14, 114)
        Me.cardFleet.Name = "cardFleet"
        Me.cardFleet.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardFleet.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardFleet.Size = New System.Drawing.Size(843, 541)
        Me.cardFleet.TabIndex = 4
        '
        'lblFleetT
        '
        Me.lblFleetT.AnimationColor = System.Drawing.Color.Empty
        Me.lblFleetT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblFleetT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblFleetT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblFleetT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblFleetT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblFleetT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblFleetT.GlowColor = System.Drawing.Color.Empty
        Me.lblFleetT.HighlightColor = System.Drawing.Color.Empty
        Me.lblFleetT.LineColor = System.Drawing.Color.Empty
        Me.lblFleetT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblFleetT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblFleetT.Location = New System.Drawing.Point(19, 12)
        Me.lblFleetT.Name = "lblFleetT"
        Me.lblFleetT.OutlineColor = System.Drawing.Color.Empty
        Me.lblFleetT.ShadowColor = System.Drawing.Color.Empty
        Me.lblFleetT.Size = New System.Drawing.Size(223, 24)
        Me.lblFleetT.TabIndex = 0
        Me.lblFleetT.Text = "Managed machines"
        Me.lblFleetT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblFleetT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblFleetT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblFleetT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblFleetT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'txtFilter
        '
        Me.txtFilter.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtFilter.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtFilter.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtFilter.CornerRadius = 10
        Me.txtFilter.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.txtFilter.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtFilter.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtFilter.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtFilter.FocusFillColor = System.Drawing.Color.Empty
        Me.txtFilter.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtFilter.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtFilter.HelperColor = System.Drawing.Color.Empty
        Me.txtFilter.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtFilter.HoverFillColor = System.Drawing.Color.Empty
        Me.txtFilter.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtFilter.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtFilter.LeftIcon = monstermcGuiDll.MTextIcon.Search
        Me.txtFilter.Location = New System.Drawing.Point(374, 10)
        Me.txtFilter.Name = "txtFilter"
        Me.txtFilter.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtFilter.PlaceholderText = "Search hostname or IP"
        Me.txtFilter.ShowClearButton = True
        Me.txtFilter.Size = New System.Drawing.Size(206, 31)
        Me.txtFilter.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtFilter.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtFilter.TabIndex = 1
        Me.txtFilter.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtFilter.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtFilter.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtFilter.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtFilter.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'chipF0
        '
        Me.chipF0.BackColor = System.Drawing.Color.Transparent
        Me.chipF0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chipF0.BorderRadius = 16
        Me.chipF0.Checkable = True
        Me.chipF0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chipF0.CloseColor = System.Drawing.Color.Empty
        Me.chipF0.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipF0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipF0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chipF0.FillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.chipF0.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipF0.ForeColor = System.Drawing.Color.White
        Me.chipF0.HoverColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.chipF0.ImageSize = 18
        Me.chipF0.ImageSpacing = 6
        Me.chipF0.Location = New System.Drawing.Point(591, 12)
        Me.chipF0.Name = "chipF0"
        Me.chipF0.PressedColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipF0.Selected = True
        Me.chipF0.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.chipF0.SelectedTextColor = System.Drawing.Color.White
        Me.chipF0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipF0.Size = New System.Drawing.Size(57, 28)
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
        Me.chipF1.BorderRadius = 16
        Me.chipF1.Checkable = True
        Me.chipF1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chipF1.CloseColor = System.Drawing.Color.Empty
        Me.chipF1.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipF1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipF1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chipF1.FillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.chipF1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipF1.ForeColor = System.Drawing.Color.White
        Me.chipF1.HoverColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.chipF1.ImageSize = 18
        Me.chipF1.ImageSpacing = 6
        Me.chipF1.Location = New System.Drawing.Point(651, 12)
        Me.chipF1.Name = "chipF1"
        Me.chipF1.PressedColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipF1.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.chipF1.SelectedTextColor = System.Drawing.Color.White
        Me.chipF1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipF1.Size = New System.Drawing.Size(57, 28)
        Me.chipF1.TabIndex = 3
        Me.chipF1.Text = "Online"
        Me.chipF1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipF1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chipF1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipF1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chipF2
        '
        Me.chipF2.BackColor = System.Drawing.Color.Transparent
        Me.chipF2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chipF2.BorderRadius = 16
        Me.chipF2.Checkable = True
        Me.chipF2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chipF2.CloseColor = System.Drawing.Color.Empty
        Me.chipF2.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipF2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipF2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chipF2.FillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.chipF2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipF2.ForeColor = System.Drawing.Color.White
        Me.chipF2.HoverColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.chipF2.ImageSize = 18
        Me.chipF2.ImageSpacing = 6
        Me.chipF2.Location = New System.Drawing.Point(711, 12)
        Me.chipF2.Name = "chipF2"
        Me.chipF2.PressedColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipF2.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.chipF2.SelectedTextColor = System.Drawing.Color.White
        Me.chipF2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipF2.Size = New System.Drawing.Size(57, 28)
        Me.chipF2.TabIndex = 4
        Me.chipF2.Text = "Offline"
        Me.chipF2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipF2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chipF2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipF2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chipF3
        '
        Me.chipF3.BackColor = System.Drawing.Color.Transparent
        Me.chipF3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chipF3.BorderRadius = 16
        Me.chipF3.Checkable = True
        Me.chipF3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chipF3.CloseColor = System.Drawing.Color.Empty
        Me.chipF3.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipF3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipF3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chipF3.FillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.chipF3.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipF3.ForeColor = System.Drawing.Color.White
        Me.chipF3.HoverColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.chipF3.ImageSize = 18
        Me.chipF3.ImageSpacing = 6
        Me.chipF3.Location = New System.Drawing.Point(771, 12)
        Me.chipF3.Name = "chipF3"
        Me.chipF3.PressedColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipF3.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.chipF3.SelectedTextColor = System.Drawing.Color.White
        Me.chipF3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipF3.Size = New System.Drawing.Size(57, 28)
        Me.chipF3.TabIndex = 5
        Me.chipF3.Text = "Alerts"
        Me.chipF3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipF3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chipF3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipF3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepFleet
        '
        Me.sepFleet.BackColor = System.Drawing.Color.Transparent
        Me.sepFleet.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepFleet.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepFleet.HoverColor = System.Drawing.Color.Empty
        Me.sepFleet.LineColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.sepFleet.Location = New System.Drawing.Point(17, 49)
        Me.sepFleet.Name = "sepFleet"
        Me.sepFleet.OrnamentColor = System.Drawing.Color.Empty
        Me.sepFleet.Size = New System.Drawing.Size(809, 9)
        Me.sepFleet.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepFleet.TabIndex = 6
        Me.sepFleet.TabStop = False
        Me.sepFleet.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepFleet.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepFleet.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepFleet.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hd0
        '
        Me.hd0.AnimationColor = System.Drawing.Color.Empty
        Me.hd0.BackGradientColor = System.Drawing.Color.Empty
        Me.hd0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.hd0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hd0.DisabledForeColor = System.Drawing.Color.Empty
        Me.hd0.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.hd0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.hd0.GlowColor = System.Drawing.Color.Empty
        Me.hd0.HighlightColor = System.Drawing.Color.Empty
        Me.hd0.LineColor = System.Drawing.Color.Empty
        Me.hd0.LineGradientColor = System.Drawing.Color.Empty
        Me.hd0.LinkHoverColor = System.Drawing.Color.Empty
        Me.hd0.Location = New System.Drawing.Point(65, 55)
        Me.hd0.Name = "hd0"
        Me.hd0.OutlineColor = System.Drawing.Color.Empty
        Me.hd0.ShadowColor = System.Drawing.Color.Empty
        Me.hd0.Size = New System.Drawing.Size(69, 16)
        Me.hd0.TabIndex = 7
        Me.hd0.Text = "MACHINE"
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
        Me.hd1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.hd1.GlowColor = System.Drawing.Color.Empty
        Me.hd1.HighlightColor = System.Drawing.Color.Empty
        Me.hd1.LineColor = System.Drawing.Color.Empty
        Me.hd1.LineGradientColor = System.Drawing.Color.Empty
        Me.hd1.LinkHoverColor = System.Drawing.Color.Empty
        Me.hd1.Location = New System.Drawing.Point(257, 55)
        Me.hd1.Name = "hd1"
        Me.hd1.OutlineColor = System.Drawing.Color.Empty
        Me.hd1.ShadowColor = System.Drawing.Color.Empty
        Me.hd1.Size = New System.Drawing.Size(57, 16)
        Me.hd1.TabIndex = 8
        Me.hd1.Text = "STATUS"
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
        Me.hd2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.hd2.GlowColor = System.Drawing.Color.Empty
        Me.hd2.HighlightColor = System.Drawing.Color.Empty
        Me.hd2.LineColor = System.Drawing.Color.Empty
        Me.hd2.LineGradientColor = System.Drawing.Color.Empty
        Me.hd2.LinkHoverColor = System.Drawing.Color.Empty
        Me.hd2.Location = New System.Drawing.Point(343, 55)
        Me.hd2.Name = "hd2"
        Me.hd2.OutlineColor = System.Drawing.Color.Empty
        Me.hd2.ShadowColor = System.Drawing.Color.Empty
        Me.hd2.Size = New System.Drawing.Size(57, 16)
        Me.hd2.TabIndex = 9
        Me.hd2.Text = "CPU"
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
        Me.hd3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.hd3.GlowColor = System.Drawing.Color.Empty
        Me.hd3.HighlightColor = System.Drawing.Color.Empty
        Me.hd3.LineColor = System.Drawing.Color.Empty
        Me.hd3.LineGradientColor = System.Drawing.Color.Empty
        Me.hd3.LinkHoverColor = System.Drawing.Color.Empty
        Me.hd3.Location = New System.Drawing.Point(495, 55)
        Me.hd3.Name = "hd3"
        Me.hd3.OutlineColor = System.Drawing.Color.Empty
        Me.hd3.ShadowColor = System.Drawing.Color.Empty
        Me.hd3.Size = New System.Drawing.Size(57, 16)
        Me.hd3.TabIndex = 10
        Me.hd3.Text = "MEMORY"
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
        Me.hd4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.hd4.GlowColor = System.Drawing.Color.Empty
        Me.hd4.HighlightColor = System.Drawing.Color.Empty
        Me.hd4.LineColor = System.Drawing.Color.Empty
        Me.hd4.LineGradientColor = System.Drawing.Color.Empty
        Me.hd4.LinkHoverColor = System.Drawing.Color.Empty
        Me.hd4.Location = New System.Drawing.Point(561, 55)
        Me.hd4.Name = "hd4"
        Me.hd4.OutlineColor = System.Drawing.Color.Empty
        Me.hd4.ShadowColor = System.Drawing.Color.Empty
        Me.hd4.Size = New System.Drawing.Size(57, 16)
        Me.hd4.TabIndex = 11
        Me.hd4.Text = "PING"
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
        Me.hd5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.hd5.GlowColor = System.Drawing.Color.Empty
        Me.hd5.HighlightColor = System.Drawing.Color.Empty
        Me.hd5.LineColor = System.Drawing.Color.Empty
        Me.hd5.LineGradientColor = System.Drawing.Color.Empty
        Me.hd5.LinkHoverColor = System.Drawing.Color.Empty
        Me.hd5.Location = New System.Drawing.Point(626, 55)
        Me.hd5.Name = "hd5"
        Me.hd5.OutlineColor = System.Drawing.Color.Empty
        Me.hd5.ShadowColor = System.Drawing.Color.Empty
        Me.hd5.Size = New System.Drawing.Size(57, 16)
        Me.hd5.TabIndex = 12
        Me.hd5.Text = "SYSTEM"
        Me.hd5.TextGradientColor = System.Drawing.Color.Empty
        Me.hd5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hd5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hd5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hd5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'mr0
        '
        Me.mr0.BackColor = System.Drawing.Color.Transparent
        Me.mr0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.mr0.BorderGradientColor = System.Drawing.Color.Empty
        Me.mr0.BorderRadius = 14
        Me.mr0.BorderThickness = 0
        Me.mr0.Controls.Add(Me.av0)
        Me.mr0.Controls.Add(Me.nm0)
        Me.mr0.Controls.Add(Me.sb0)
        Me.mr0.Controls.Add(Me.pl0)
        Me.mr0.Controls.Add(Me.cpu0)
        Me.mr0.Controls.Add(Me.cl0)
        Me.mr0.Controls.Add(Me.rm0)
        Me.mr0.Controls.Add(Me.pg0)
        Me.mr0.Controls.Add(Me.os0)
        Me.mr0.Controls.Add(Me.hov0)
        Me.mr0.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.mr0.FillGradientColor = System.Drawing.Color.Empty
        Me.mr0.HoverBorderColor = System.Drawing.Color.Empty
        Me.mr0.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.mr0.Location = New System.Drawing.Point(10, 78)
        Me.mr0.Name = "mr0"
        Me.mr0.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.mr0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.mr0.Size = New System.Drawing.Size(823, 50)
        Me.mr0.TabIndex = 13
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
        Me.av0.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.av0.ForeColor = System.Drawing.Color.White
        Me.av0.HoverColor = System.Drawing.Color.Transparent
        Me.av0.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av0.HoverRingColor = System.Drawing.Color.Empty
        Me.av0.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av0.ImagePadding = 0
        Me.av0.Location = New System.Drawing.Point(10, 8)
        Me.av0.Name = "av0"
        Me.av0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.av0.PressedColor = System.Drawing.Color.Transparent
        Me.av0.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av0.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av0.RingColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.av0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.av0.RingThickness = 2
        Me.av0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av0.Size = New System.Drawing.Size(35, 35)
        Me.av0.TabIndex = 0
        Me.av0.Text = "WN"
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
        Me.nm0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.nm0.GlowColor = System.Drawing.Color.Empty
        Me.nm0.HighlightColor = System.Drawing.Color.Empty
        Me.nm0.LineColor = System.Drawing.Color.Empty
        Me.nm0.LineGradientColor = System.Drawing.Color.Empty
        Me.nm0.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm0.Location = New System.Drawing.Point(55, 7)
        Me.nm0.Name = "nm0"
        Me.nm0.OutlineColor = System.Drawing.Color.Empty
        Me.nm0.ShadowColor = System.Drawing.Color.Empty
        Me.nm0.Size = New System.Drawing.Size(197, 19)
        Me.nm0.TabIndex = 1
        Me.nm0.Text = "DESK-AMMAN-07"
        Me.nm0.TextGradientColor = System.Drawing.Color.Empty
        Me.nm0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sb0
        '
        Me.sb0.AnimationColor = System.Drawing.Color.Empty
        Me.sb0.BackGradientColor = System.Drawing.Color.Empty
        Me.sb0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sb0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sb0.DisabledForeColor = System.Drawing.Color.Empty
        Me.sb0.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.sb0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.sb0.GlowColor = System.Drawing.Color.Empty
        Me.sb0.HighlightColor = System.Drawing.Color.Empty
        Me.sb0.LineColor = System.Drawing.Color.Empty
        Me.sb0.LineGradientColor = System.Drawing.Color.Empty
        Me.sb0.LinkHoverColor = System.Drawing.Color.Empty
        Me.sb0.Location = New System.Drawing.Point(55, 26)
        Me.sb0.Name = "sb0"
        Me.sb0.OutlineColor = System.Drawing.Color.Empty
        Me.sb0.ShadowColor = System.Drawing.Color.Empty
        Me.sb0.Size = New System.Drawing.Size(197, 17)
        Me.sb0.TabIndex = 2
        Me.sb0.Text = "Layla H.  -  192.168.1.24"
        Me.sb0.TextGradientColor = System.Drawing.Color.Empty
        Me.sb0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sb0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sb0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sb0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pl0
        '
        Me.pl0.AnimationColor = System.Drawing.Color.Empty
        Me.pl0.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.pl0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pl0.BorderRadius = 11
        Me.pl0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pl0.DisabledForeColor = System.Drawing.Color.Empty
        Me.pl0.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pl0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.pl0.GlowColor = System.Drawing.Color.Empty
        Me.pl0.HighlightColor = System.Drawing.Color.Empty
        Me.pl0.LineColor = System.Drawing.Color.Empty
        Me.pl0.LineGradientColor = System.Drawing.Color.Empty
        Me.pl0.LinkHoverColor = System.Drawing.Color.Empty
        Me.pl0.Location = New System.Drawing.Point(247, 16)
        Me.pl0.Name = "pl0"
        Me.pl0.OutlineColor = System.Drawing.Color.Empty
        Me.pl0.ShadowColor = System.Drawing.Color.Empty
        Me.pl0.Size = New System.Drawing.Size(60, 19)
        Me.pl0.TabIndex = 3
        Me.pl0.Text = "Online"
        Me.pl0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pl0.TextGradientColor = System.Drawing.Color.Empty
        Me.pl0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pl0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pl0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pl0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cpu0
        '
        Me.cpu0.BackColor = System.Drawing.Color.Transparent
        Me.cpu0.BarColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cpu0.BarGradientColor = System.Drawing.Color.Empty
        Me.cpu0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.cpu0.BorderRadius = 7
        Me.cpu0.BufferColor = System.Drawing.Color.Empty
        Me.cpu0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cpu0.ColorByValue = True
        Me.cpu0.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.cpu0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cpu0.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.cpu0.Location = New System.Drawing.Point(333, 19)
        Me.cpu0.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cpu0.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cpu0.Name = "cpu0"
        Me.cpu0.Size = New System.Drawing.Size(103, 12)
        Me.cpu0.TabIndex = 4
        Me.cpu0.TextColorOnBar = System.Drawing.Color.White
        Me.cpu0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cpu0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cpu0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cpu0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.cpu0.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.cpu0.Value = 38.0!
        '
        'cl0
        '
        Me.cl0.AnimationColor = System.Drawing.Color.Empty
        Me.cl0.BackGradientColor = System.Drawing.Color.Empty
        Me.cl0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cl0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cl0.DisabledForeColor = System.Drawing.Color.Empty
        Me.cl0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cl0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.cl0.GlowColor = System.Drawing.Color.Empty
        Me.cl0.HighlightColor = System.Drawing.Color.Empty
        Me.cl0.LineColor = System.Drawing.Color.Empty
        Me.cl0.LineGradientColor = System.Drawing.Color.Empty
        Me.cl0.LinkHoverColor = System.Drawing.Color.Empty
        Me.cl0.Location = New System.Drawing.Point(441, 15)
        Me.cl0.Name = "cl0"
        Me.cl0.OutlineColor = System.Drawing.Color.Empty
        Me.cl0.ShadowColor = System.Drawing.Color.Empty
        Me.cl0.Size = New System.Drawing.Size(39, 21)
        Me.cl0.TabIndex = 5
        Me.cl0.Text = "38%"
        Me.cl0.TextGradientColor = System.Drawing.Color.Empty
        Me.cl0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cl0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cl0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cl0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rm0
        '
        Me.rm0.AnimationColor = System.Drawing.Color.Empty
        Me.rm0.BackGradientColor = System.Drawing.Color.Empty
        Me.rm0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.rm0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rm0.DisabledForeColor = System.Drawing.Color.Empty
        Me.rm0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rm0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.rm0.GlowColor = System.Drawing.Color.Empty
        Me.rm0.HighlightColor = System.Drawing.Color.Empty
        Me.rm0.LineColor = System.Drawing.Color.Empty
        Me.rm0.LineGradientColor = System.Drawing.Color.Empty
        Me.rm0.LinkHoverColor = System.Drawing.Color.Empty
        Me.rm0.Location = New System.Drawing.Point(485, 15)
        Me.rm0.Name = "rm0"
        Me.rm0.OutlineColor = System.Drawing.Color.Empty
        Me.rm0.ShadowColor = System.Drawing.Color.Empty
        Me.rm0.Size = New System.Drawing.Size(62, 21)
        Me.rm0.TabIndex = 6
        Me.rm0.Text = "4.2 GB"
        Me.rm0.TextGradientColor = System.Drawing.Color.Empty
        Me.rm0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rm0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rm0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rm0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pg0
        '
        Me.pg0.AnimationColor = System.Drawing.Color.Empty
        Me.pg0.BackGradientColor = System.Drawing.Color.Empty
        Me.pg0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pg0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pg0.DisabledForeColor = System.Drawing.Color.Empty
        Me.pg0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.pg0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.pg0.GlowColor = System.Drawing.Color.Empty
        Me.pg0.HighlightColor = System.Drawing.Color.Empty
        Me.pg0.LineColor = System.Drawing.Color.Empty
        Me.pg0.LineGradientColor = System.Drawing.Color.Empty
        Me.pg0.LinkHoverColor = System.Drawing.Color.Empty
        Me.pg0.Location = New System.Drawing.Point(550, 15)
        Me.pg0.Name = "pg0"
        Me.pg0.OutlineColor = System.Drawing.Color.Empty
        Me.pg0.ShadowColor = System.Drawing.Color.Empty
        Me.pg0.Size = New System.Drawing.Size(60, 21)
        Me.pg0.TabIndex = 7
        Me.pg0.Text = "12 ms"
        Me.pg0.TextGradientColor = System.Drawing.Color.Empty
        Me.pg0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pg0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pg0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pg0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'os0
        '
        Me.os0.AnimationColor = System.Drawing.Color.Empty
        Me.os0.BackGradientColor = System.Drawing.Color.Empty
        Me.os0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.os0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.os0.DisabledForeColor = System.Drawing.Color.Empty
        Me.os0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.os0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.os0.GlowColor = System.Drawing.Color.Empty
        Me.os0.HighlightColor = System.Drawing.Color.Empty
        Me.os0.LineColor = System.Drawing.Color.Empty
        Me.os0.LineGradientColor = System.Drawing.Color.Empty
        Me.os0.LinkHoverColor = System.Drawing.Color.Empty
        Me.os0.Location = New System.Drawing.Point(615, 15)
        Me.os0.Name = "os0"
        Me.os0.OutlineColor = System.Drawing.Color.Empty
        Me.os0.ShadowColor = System.Drawing.Color.Empty
        Me.os0.Size = New System.Drawing.Size(111, 21)
        Me.os0.TabIndex = 8
        Me.os0.Text = "Windows 11"
        Me.os0.TextGradientColor = System.Drawing.Color.Empty
        Me.os0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.os0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.os0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.os0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hov0
        '
        Me.hov0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hov0.ColorHover = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.hov0.ColorNone = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.hov0.CornerRadius = 10
        Me.hov0.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.hov0.FillHoverColor = System.Drawing.Color.Empty
        Me.hov0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hov0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.hov0.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hov0.Location = New System.Drawing.Point(730, 11)
        Me.hov0.Name = "hov0"
        Me.hov0.Size = New System.Drawing.Size(82, 28)
        Me.hov0.TabIndex = 9
        Me.hov0.Text = "Manage"
        Me.hov0.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.hov0.TextHoverColor = System.Drawing.Color.Empty
        Me.hov0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hov0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hov0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hov0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'mr1
        '
        Me.mr1.BackColor = System.Drawing.Color.Transparent
        Me.mr1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.mr1.BorderGradientColor = System.Drawing.Color.Empty
        Me.mr1.BorderRadius = 14
        Me.mr1.Controls.Add(Me.av1)
        Me.mr1.Controls.Add(Me.nm1)
        Me.mr1.Controls.Add(Me.sb1)
        Me.mr1.Controls.Add(Me.pl1)
        Me.mr1.Controls.Add(Me.cpu1)
        Me.mr1.Controls.Add(Me.cl1)
        Me.mr1.Controls.Add(Me.rm1)
        Me.mr1.Controls.Add(Me.pg1)
        Me.mr1.Controls.Add(Me.os1)
        Me.mr1.Controls.Add(Me.hov1)
        Me.mr1.FillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.mr1.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.mr1.GradientAngle = 30.0!
        Me.mr1.HoverBorderColor = System.Drawing.Color.Empty
        Me.mr1.HoverFillColor = System.Drawing.Color.Empty
        Me.mr1.Location = New System.Drawing.Point(10, 133)
        Me.mr1.Name = "mr1"
        Me.mr1.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.mr1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.mr1.Size = New System.Drawing.Size(823, 50)
        Me.mr1.TabIndex = 14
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
        Me.av1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.av1.ForeColor = System.Drawing.Color.White
        Me.av1.HoverColor = System.Drawing.Color.Transparent
        Me.av1.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av1.HoverRingColor = System.Drawing.Color.Empty
        Me.av1.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av1.ImagePadding = 0
        Me.av1.Location = New System.Drawing.Point(10, 8)
        Me.av1.Name = "av1"
        Me.av1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.av1.PressedColor = System.Drawing.Color.Transparent
        Me.av1.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av1.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av1.RingColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.av1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.av1.RingThickness = 2
        Me.av1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av1.Size = New System.Drawing.Size(35, 35)
        Me.av1.TabIndex = 0
        Me.av1.Text = "SV"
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
        Me.nm1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.nm1.GlowColor = System.Drawing.Color.Empty
        Me.nm1.HighlightColor = System.Drawing.Color.Empty
        Me.nm1.LineColor = System.Drawing.Color.Empty
        Me.nm1.LineGradientColor = System.Drawing.Color.Empty
        Me.nm1.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm1.Location = New System.Drawing.Point(55, 7)
        Me.nm1.Name = "nm1"
        Me.nm1.OutlineColor = System.Drawing.Color.Empty
        Me.nm1.ShadowColor = System.Drawing.Color.Empty
        Me.nm1.Size = New System.Drawing.Size(197, 19)
        Me.nm1.TabIndex = 1
        Me.nm1.Text = "SRV-DB-02"
        Me.nm1.TextGradientColor = System.Drawing.Color.Empty
        Me.nm1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sb1
        '
        Me.sb1.AnimationColor = System.Drawing.Color.Empty
        Me.sb1.BackGradientColor = System.Drawing.Color.Empty
        Me.sb1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sb1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sb1.DisabledForeColor = System.Drawing.Color.Empty
        Me.sb1.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.sb1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.sb1.GlowColor = System.Drawing.Color.Empty
        Me.sb1.HighlightColor = System.Drawing.Color.Empty
        Me.sb1.LineColor = System.Drawing.Color.Empty
        Me.sb1.LineGradientColor = System.Drawing.Color.Empty
        Me.sb1.LinkHoverColor = System.Drawing.Color.Empty
        Me.sb1.Location = New System.Drawing.Point(55, 26)
        Me.sb1.Name = "sb1"
        Me.sb1.OutlineColor = System.Drawing.Color.Empty
        Me.sb1.ShadowColor = System.Drawing.Color.Empty
        Me.sb1.Size = New System.Drawing.Size(197, 17)
        Me.sb1.TabIndex = 2
        Me.sb1.Text = "Production  -  10.0.4.12"
        Me.sb1.TextGradientColor = System.Drawing.Color.Empty
        Me.sb1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sb1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sb1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sb1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pl1
        '
        Me.pl1.AnimationColor = System.Drawing.Color.Empty
        Me.pl1.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(49, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.pl1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pl1.BorderRadius = 11
        Me.pl1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pl1.DisabledForeColor = System.Drawing.Color.Empty
        Me.pl1.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pl1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.pl1.GlowColor = System.Drawing.Color.Empty
        Me.pl1.HighlightColor = System.Drawing.Color.Empty
        Me.pl1.LineColor = System.Drawing.Color.Empty
        Me.pl1.LineGradientColor = System.Drawing.Color.Empty
        Me.pl1.LinkHoverColor = System.Drawing.Color.Empty
        Me.pl1.Location = New System.Drawing.Point(247, 16)
        Me.pl1.Name = "pl1"
        Me.pl1.OutlineColor = System.Drawing.Color.Empty
        Me.pl1.ShadowColor = System.Drawing.Color.Empty
        Me.pl1.Size = New System.Drawing.Size(60, 19)
        Me.pl1.TabIndex = 3
        Me.pl1.Text = "Alert"
        Me.pl1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pl1.TextGradientColor = System.Drawing.Color.Empty
        Me.pl1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pl1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pl1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pl1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cpu1
        '
        Me.cpu1.BackColor = System.Drawing.Color.Transparent
        Me.cpu1.BarColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cpu1.BarGradientColor = System.Drawing.Color.Empty
        Me.cpu1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.cpu1.BorderRadius = 7
        Me.cpu1.BufferColor = System.Drawing.Color.Empty
        Me.cpu1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cpu1.ColorByValue = True
        Me.cpu1.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.cpu1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cpu1.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.cpu1.Location = New System.Drawing.Point(333, 19)
        Me.cpu1.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cpu1.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cpu1.Name = "cpu1"
        Me.cpu1.Size = New System.Drawing.Size(103, 12)
        Me.cpu1.TabIndex = 4
        Me.cpu1.TextColorOnBar = System.Drawing.Color.White
        Me.cpu1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cpu1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cpu1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cpu1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.cpu1.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.cpu1.Value = 92.0!
        '
        'cl1
        '
        Me.cl1.AnimationColor = System.Drawing.Color.Empty
        Me.cl1.BackGradientColor = System.Drawing.Color.Empty
        Me.cl1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cl1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cl1.DisabledForeColor = System.Drawing.Color.Empty
        Me.cl1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cl1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.cl1.GlowColor = System.Drawing.Color.Empty
        Me.cl1.HighlightColor = System.Drawing.Color.Empty
        Me.cl1.LineColor = System.Drawing.Color.Empty
        Me.cl1.LineGradientColor = System.Drawing.Color.Empty
        Me.cl1.LinkHoverColor = System.Drawing.Color.Empty
        Me.cl1.Location = New System.Drawing.Point(441, 15)
        Me.cl1.Name = "cl1"
        Me.cl1.OutlineColor = System.Drawing.Color.Empty
        Me.cl1.ShadowColor = System.Drawing.Color.Empty
        Me.cl1.Size = New System.Drawing.Size(39, 21)
        Me.cl1.TabIndex = 5
        Me.cl1.Text = "92%"
        Me.cl1.TextGradientColor = System.Drawing.Color.Empty
        Me.cl1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cl1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cl1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cl1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rm1
        '
        Me.rm1.AnimationColor = System.Drawing.Color.Empty
        Me.rm1.BackGradientColor = System.Drawing.Color.Empty
        Me.rm1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.rm1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rm1.DisabledForeColor = System.Drawing.Color.Empty
        Me.rm1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rm1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.rm1.GlowColor = System.Drawing.Color.Empty
        Me.rm1.HighlightColor = System.Drawing.Color.Empty
        Me.rm1.LineColor = System.Drawing.Color.Empty
        Me.rm1.LineGradientColor = System.Drawing.Color.Empty
        Me.rm1.LinkHoverColor = System.Drawing.Color.Empty
        Me.rm1.Location = New System.Drawing.Point(485, 15)
        Me.rm1.Name = "rm1"
        Me.rm1.OutlineColor = System.Drawing.Color.Empty
        Me.rm1.ShadowColor = System.Drawing.Color.Empty
        Me.rm1.Size = New System.Drawing.Size(62, 21)
        Me.rm1.TabIndex = 6
        Me.rm1.Text = "28.4 GB"
        Me.rm1.TextGradientColor = System.Drawing.Color.Empty
        Me.rm1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rm1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rm1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rm1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pg1
        '
        Me.pg1.AnimationColor = System.Drawing.Color.Empty
        Me.pg1.BackGradientColor = System.Drawing.Color.Empty
        Me.pg1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pg1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pg1.DisabledForeColor = System.Drawing.Color.Empty
        Me.pg1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.pg1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.pg1.GlowColor = System.Drawing.Color.Empty
        Me.pg1.HighlightColor = System.Drawing.Color.Empty
        Me.pg1.LineColor = System.Drawing.Color.Empty
        Me.pg1.LineGradientColor = System.Drawing.Color.Empty
        Me.pg1.LinkHoverColor = System.Drawing.Color.Empty
        Me.pg1.Location = New System.Drawing.Point(550, 15)
        Me.pg1.Name = "pg1"
        Me.pg1.OutlineColor = System.Drawing.Color.Empty
        Me.pg1.ShadowColor = System.Drawing.Color.Empty
        Me.pg1.Size = New System.Drawing.Size(60, 21)
        Me.pg1.TabIndex = 7
        Me.pg1.Text = "3 ms"
        Me.pg1.TextGradientColor = System.Drawing.Color.Empty
        Me.pg1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pg1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pg1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pg1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'os1
        '
        Me.os1.AnimationColor = System.Drawing.Color.Empty
        Me.os1.BackGradientColor = System.Drawing.Color.Empty
        Me.os1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.os1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.os1.DisabledForeColor = System.Drawing.Color.Empty
        Me.os1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.os1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.os1.GlowColor = System.Drawing.Color.Empty
        Me.os1.HighlightColor = System.Drawing.Color.Empty
        Me.os1.LineColor = System.Drawing.Color.Empty
        Me.os1.LineGradientColor = System.Drawing.Color.Empty
        Me.os1.LinkHoverColor = System.Drawing.Color.Empty
        Me.os1.Location = New System.Drawing.Point(615, 15)
        Me.os1.Name = "os1"
        Me.os1.OutlineColor = System.Drawing.Color.Empty
        Me.os1.ShadowColor = System.Drawing.Color.Empty
        Me.os1.Size = New System.Drawing.Size(111, 21)
        Me.os1.TabIndex = 8
        Me.os1.Text = "Ubuntu 22.04"
        Me.os1.TextGradientColor = System.Drawing.Color.Empty
        Me.os1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.os1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.os1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.os1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hov1
        '
        Me.hov1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hov1.ColorHover = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.hov1.ColorNone = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.hov1.CornerRadius = 10
        Me.hov1.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.hov1.FillHoverColor = System.Drawing.Color.Empty
        Me.hov1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hov1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.hov1.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hov1.Location = New System.Drawing.Point(730, 11)
        Me.hov1.Name = "hov1"
        Me.hov1.Size = New System.Drawing.Size(82, 28)
        Me.hov1.TabIndex = 9
        Me.hov1.Text = "Manage"
        Me.hov1.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.hov1.TextHoverColor = System.Drawing.Color.Empty
        Me.hov1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hov1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hov1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hov1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'mr2
        '
        Me.mr2.BackColor = System.Drawing.Color.Transparent
        Me.mr2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.mr2.BorderGradientColor = System.Drawing.Color.Empty
        Me.mr2.BorderRadius = 14
        Me.mr2.BorderThickness = 0
        Me.mr2.Controls.Add(Me.av2)
        Me.mr2.Controls.Add(Me.nm2)
        Me.mr2.Controls.Add(Me.sb2)
        Me.mr2.Controls.Add(Me.pl2)
        Me.mr2.Controls.Add(Me.cpu2)
        Me.mr2.Controls.Add(Me.cl2)
        Me.mr2.Controls.Add(Me.rm2)
        Me.mr2.Controls.Add(Me.pg2)
        Me.mr2.Controls.Add(Me.os2)
        Me.mr2.Controls.Add(Me.hov2)
        Me.mr2.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.mr2.FillGradientColor = System.Drawing.Color.Empty
        Me.mr2.HoverBorderColor = System.Drawing.Color.Empty
        Me.mr2.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.mr2.Location = New System.Drawing.Point(10, 189)
        Me.mr2.Name = "mr2"
        Me.mr2.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.mr2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.mr2.Size = New System.Drawing.Size(823, 50)
        Me.mr2.TabIndex = 15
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
        Me.av2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.av2.ForeColor = System.Drawing.Color.White
        Me.av2.HoverColor = System.Drawing.Color.Transparent
        Me.av2.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av2.HoverRingColor = System.Drawing.Color.Empty
        Me.av2.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av2.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av2.ImagePadding = 0
        Me.av2.Location = New System.Drawing.Point(10, 8)
        Me.av2.Name = "av2"
        Me.av2.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.av2.PressedColor = System.Drawing.Color.Transparent
        Me.av2.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av2.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av2.RingColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.av2.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.av2.RingThickness = 2
        Me.av2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av2.Size = New System.Drawing.Size(35, 35)
        Me.av2.TabIndex = 0
        Me.av2.Text = "WN"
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
        Me.nm2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.nm2.GlowColor = System.Drawing.Color.Empty
        Me.nm2.HighlightColor = System.Drawing.Color.Empty
        Me.nm2.LineColor = System.Drawing.Color.Empty
        Me.nm2.LineGradientColor = System.Drawing.Color.Empty
        Me.nm2.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm2.Location = New System.Drawing.Point(55, 7)
        Me.nm2.Name = "nm2"
        Me.nm2.OutlineColor = System.Drawing.Color.Empty
        Me.nm2.ShadowColor = System.Drawing.Color.Empty
        Me.nm2.Size = New System.Drawing.Size(197, 19)
        Me.nm2.TabIndex = 1
        Me.nm2.Text = "DESK-DUBAI-13"
        Me.nm2.TextGradientColor = System.Drawing.Color.Empty
        Me.nm2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sb2
        '
        Me.sb2.AnimationColor = System.Drawing.Color.Empty
        Me.sb2.BackGradientColor = System.Drawing.Color.Empty
        Me.sb2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sb2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sb2.DisabledForeColor = System.Drawing.Color.Empty
        Me.sb2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.sb2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.sb2.GlowColor = System.Drawing.Color.Empty
        Me.sb2.HighlightColor = System.Drawing.Color.Empty
        Me.sb2.LineColor = System.Drawing.Color.Empty
        Me.sb2.LineGradientColor = System.Drawing.Color.Empty
        Me.sb2.LinkHoverColor = System.Drawing.Color.Empty
        Me.sb2.Location = New System.Drawing.Point(55, 26)
        Me.sb2.Name = "sb2"
        Me.sb2.OutlineColor = System.Drawing.Color.Empty
        Me.sb2.ShadowColor = System.Drawing.Color.Empty
        Me.sb2.Size = New System.Drawing.Size(197, 17)
        Me.sb2.TabIndex = 2
        Me.sb2.Text = "Omar K.  -  192.168.7.51"
        Me.sb2.TextGradientColor = System.Drawing.Color.Empty
        Me.sb2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sb2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sb2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sb2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pl2
        '
        Me.pl2.AnimationColor = System.Drawing.Color.Empty
        Me.pl2.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.pl2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pl2.BorderRadius = 11
        Me.pl2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pl2.DisabledForeColor = System.Drawing.Color.Empty
        Me.pl2.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pl2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.pl2.GlowColor = System.Drawing.Color.Empty
        Me.pl2.HighlightColor = System.Drawing.Color.Empty
        Me.pl2.LineColor = System.Drawing.Color.Empty
        Me.pl2.LineGradientColor = System.Drawing.Color.Empty
        Me.pl2.LinkHoverColor = System.Drawing.Color.Empty
        Me.pl2.Location = New System.Drawing.Point(247, 16)
        Me.pl2.Name = "pl2"
        Me.pl2.OutlineColor = System.Drawing.Color.Empty
        Me.pl2.ShadowColor = System.Drawing.Color.Empty
        Me.pl2.Size = New System.Drawing.Size(60, 19)
        Me.pl2.TabIndex = 3
        Me.pl2.Text = "Online"
        Me.pl2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pl2.TextGradientColor = System.Drawing.Color.Empty
        Me.pl2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pl2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pl2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pl2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cpu2
        '
        Me.cpu2.BackColor = System.Drawing.Color.Transparent
        Me.cpu2.BarColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cpu2.BarGradientColor = System.Drawing.Color.Empty
        Me.cpu2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.cpu2.BorderRadius = 7
        Me.cpu2.BufferColor = System.Drawing.Color.Empty
        Me.cpu2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cpu2.ColorByValue = True
        Me.cpu2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.cpu2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cpu2.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.cpu2.Location = New System.Drawing.Point(333, 19)
        Me.cpu2.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cpu2.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cpu2.Name = "cpu2"
        Me.cpu2.Size = New System.Drawing.Size(103, 12)
        Me.cpu2.TabIndex = 4
        Me.cpu2.TextColorOnBar = System.Drawing.Color.White
        Me.cpu2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cpu2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cpu2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cpu2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.cpu2.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.cpu2.Value = 21.0!
        '
        'cl2
        '
        Me.cl2.AnimationColor = System.Drawing.Color.Empty
        Me.cl2.BackGradientColor = System.Drawing.Color.Empty
        Me.cl2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cl2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cl2.DisabledForeColor = System.Drawing.Color.Empty
        Me.cl2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cl2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.cl2.GlowColor = System.Drawing.Color.Empty
        Me.cl2.HighlightColor = System.Drawing.Color.Empty
        Me.cl2.LineColor = System.Drawing.Color.Empty
        Me.cl2.LineGradientColor = System.Drawing.Color.Empty
        Me.cl2.LinkHoverColor = System.Drawing.Color.Empty
        Me.cl2.Location = New System.Drawing.Point(441, 15)
        Me.cl2.Name = "cl2"
        Me.cl2.OutlineColor = System.Drawing.Color.Empty
        Me.cl2.ShadowColor = System.Drawing.Color.Empty
        Me.cl2.Size = New System.Drawing.Size(39, 21)
        Me.cl2.TabIndex = 5
        Me.cl2.Text = "21%"
        Me.cl2.TextGradientColor = System.Drawing.Color.Empty
        Me.cl2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cl2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cl2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cl2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rm2
        '
        Me.rm2.AnimationColor = System.Drawing.Color.Empty
        Me.rm2.BackGradientColor = System.Drawing.Color.Empty
        Me.rm2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.rm2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rm2.DisabledForeColor = System.Drawing.Color.Empty
        Me.rm2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rm2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.rm2.GlowColor = System.Drawing.Color.Empty
        Me.rm2.HighlightColor = System.Drawing.Color.Empty
        Me.rm2.LineColor = System.Drawing.Color.Empty
        Me.rm2.LineGradientColor = System.Drawing.Color.Empty
        Me.rm2.LinkHoverColor = System.Drawing.Color.Empty
        Me.rm2.Location = New System.Drawing.Point(485, 15)
        Me.rm2.Name = "rm2"
        Me.rm2.OutlineColor = System.Drawing.Color.Empty
        Me.rm2.ShadowColor = System.Drawing.Color.Empty
        Me.rm2.Size = New System.Drawing.Size(62, 21)
        Me.rm2.TabIndex = 6
        Me.rm2.Text = "3.1 GB"
        Me.rm2.TextGradientColor = System.Drawing.Color.Empty
        Me.rm2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rm2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rm2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rm2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pg2
        '
        Me.pg2.AnimationColor = System.Drawing.Color.Empty
        Me.pg2.BackGradientColor = System.Drawing.Color.Empty
        Me.pg2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pg2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pg2.DisabledForeColor = System.Drawing.Color.Empty
        Me.pg2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.pg2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.pg2.GlowColor = System.Drawing.Color.Empty
        Me.pg2.HighlightColor = System.Drawing.Color.Empty
        Me.pg2.LineColor = System.Drawing.Color.Empty
        Me.pg2.LineGradientColor = System.Drawing.Color.Empty
        Me.pg2.LinkHoverColor = System.Drawing.Color.Empty
        Me.pg2.Location = New System.Drawing.Point(550, 15)
        Me.pg2.Name = "pg2"
        Me.pg2.OutlineColor = System.Drawing.Color.Empty
        Me.pg2.ShadowColor = System.Drawing.Color.Empty
        Me.pg2.Size = New System.Drawing.Size(60, 21)
        Me.pg2.TabIndex = 7
        Me.pg2.Text = "48 ms"
        Me.pg2.TextGradientColor = System.Drawing.Color.Empty
        Me.pg2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pg2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pg2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pg2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'os2
        '
        Me.os2.AnimationColor = System.Drawing.Color.Empty
        Me.os2.BackGradientColor = System.Drawing.Color.Empty
        Me.os2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.os2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.os2.DisabledForeColor = System.Drawing.Color.Empty
        Me.os2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.os2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.os2.GlowColor = System.Drawing.Color.Empty
        Me.os2.HighlightColor = System.Drawing.Color.Empty
        Me.os2.LineColor = System.Drawing.Color.Empty
        Me.os2.LineGradientColor = System.Drawing.Color.Empty
        Me.os2.LinkHoverColor = System.Drawing.Color.Empty
        Me.os2.Location = New System.Drawing.Point(615, 15)
        Me.os2.Name = "os2"
        Me.os2.OutlineColor = System.Drawing.Color.Empty
        Me.os2.ShadowColor = System.Drawing.Color.Empty
        Me.os2.Size = New System.Drawing.Size(111, 21)
        Me.os2.TabIndex = 8
        Me.os2.Text = "Windows 10"
        Me.os2.TextGradientColor = System.Drawing.Color.Empty
        Me.os2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.os2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.os2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.os2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hov2
        '
        Me.hov2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hov2.ColorHover = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.hov2.ColorNone = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.hov2.CornerRadius = 10
        Me.hov2.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.hov2.FillHoverColor = System.Drawing.Color.Empty
        Me.hov2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hov2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.hov2.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hov2.Location = New System.Drawing.Point(730, 11)
        Me.hov2.Name = "hov2"
        Me.hov2.Size = New System.Drawing.Size(82, 28)
        Me.hov2.TabIndex = 9
        Me.hov2.Text = "Manage"
        Me.hov2.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.hov2.TextHoverColor = System.Drawing.Color.Empty
        Me.hov2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hov2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hov2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hov2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'mr3
        '
        Me.mr3.BackColor = System.Drawing.Color.Transparent
        Me.mr3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.mr3.BorderGradientColor = System.Drawing.Color.Empty
        Me.mr3.BorderRadius = 14
        Me.mr3.BorderThickness = 0
        Me.mr3.Controls.Add(Me.av3)
        Me.mr3.Controls.Add(Me.nm3)
        Me.mr3.Controls.Add(Me.sb3)
        Me.mr3.Controls.Add(Me.pl3)
        Me.mr3.Controls.Add(Me.cpu3)
        Me.mr3.Controls.Add(Me.cl3)
        Me.mr3.Controls.Add(Me.rm3)
        Me.mr3.Controls.Add(Me.pg3)
        Me.mr3.Controls.Add(Me.os3)
        Me.mr3.Controls.Add(Me.hov3)
        Me.mr3.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.mr3.FillGradientColor = System.Drawing.Color.Empty
        Me.mr3.HoverBorderColor = System.Drawing.Color.Empty
        Me.mr3.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.mr3.Location = New System.Drawing.Point(10, 244)
        Me.mr3.Name = "mr3"
        Me.mr3.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.mr3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.mr3.Size = New System.Drawing.Size(823, 50)
        Me.mr3.TabIndex = 16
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
        Me.av3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.av3.ForeColor = System.Drawing.Color.White
        Me.av3.HoverColor = System.Drawing.Color.Transparent
        Me.av3.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av3.HoverRingColor = System.Drawing.Color.Empty
        Me.av3.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av3.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av3.ImagePadding = 0
        Me.av3.Location = New System.Drawing.Point(10, 8)
        Me.av3.Name = "av3"
        Me.av3.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.av3.PressedColor = System.Drawing.Color.Transparent
        Me.av3.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av3.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av3.RingColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(21, Byte), Integer))
        Me.av3.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.av3.RingThickness = 2
        Me.av3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av3.Size = New System.Drawing.Size(35, 35)
        Me.av3.TabIndex = 0
        Me.av3.Text = "MC"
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
        Me.nm3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.nm3.GlowColor = System.Drawing.Color.Empty
        Me.nm3.HighlightColor = System.Drawing.Color.Empty
        Me.nm3.LineColor = System.Drawing.Color.Empty
        Me.nm3.LineGradientColor = System.Drawing.Color.Empty
        Me.nm3.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm3.Location = New System.Drawing.Point(55, 7)
        Me.nm3.Name = "nm3"
        Me.nm3.OutlineColor = System.Drawing.Color.Empty
        Me.nm3.ShadowColor = System.Drawing.Color.Empty
        Me.nm3.Size = New System.Drawing.Size(197, 19)
        Me.nm3.TabIndex = 1
        Me.nm3.Text = "MAC-DESIGN-04"
        Me.nm3.TextGradientColor = System.Drawing.Color.Empty
        Me.nm3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sb3
        '
        Me.sb3.AnimationColor = System.Drawing.Color.Empty
        Me.sb3.BackGradientColor = System.Drawing.Color.Empty
        Me.sb3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sb3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sb3.DisabledForeColor = System.Drawing.Color.Empty
        Me.sb3.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.sb3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.sb3.GlowColor = System.Drawing.Color.Empty
        Me.sb3.HighlightColor = System.Drawing.Color.Empty
        Me.sb3.LineColor = System.Drawing.Color.Empty
        Me.sb3.LineGradientColor = System.Drawing.Color.Empty
        Me.sb3.LinkHoverColor = System.Drawing.Color.Empty
        Me.sb3.Location = New System.Drawing.Point(55, 26)
        Me.sb3.Name = "sb3"
        Me.sb3.OutlineColor = System.Drawing.Color.Empty
        Me.sb3.ShadowColor = System.Drawing.Color.Empty
        Me.sb3.Size = New System.Drawing.Size(197, 17)
        Me.sb3.TabIndex = 2
        Me.sb3.Text = "Sara N.  -  192.168.2.77"
        Me.sb3.TextGradientColor = System.Drawing.Color.Empty
        Me.sb3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sb3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sb3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sb3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pl3
        '
        Me.pl3.AnimationColor = System.Drawing.Color.Empty
        Me.pl3.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.pl3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pl3.BorderRadius = 11
        Me.pl3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pl3.DisabledForeColor = System.Drawing.Color.Empty
        Me.pl3.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pl3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.pl3.GlowColor = System.Drawing.Color.Empty
        Me.pl3.HighlightColor = System.Drawing.Color.Empty
        Me.pl3.LineColor = System.Drawing.Color.Empty
        Me.pl3.LineGradientColor = System.Drawing.Color.Empty
        Me.pl3.LinkHoverColor = System.Drawing.Color.Empty
        Me.pl3.Location = New System.Drawing.Point(247, 16)
        Me.pl3.Name = "pl3"
        Me.pl3.OutlineColor = System.Drawing.Color.Empty
        Me.pl3.ShadowColor = System.Drawing.Color.Empty
        Me.pl3.Size = New System.Drawing.Size(60, 19)
        Me.pl3.TabIndex = 3
        Me.pl3.Text = "Online"
        Me.pl3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pl3.TextGradientColor = System.Drawing.Color.Empty
        Me.pl3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pl3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pl3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pl3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cpu3
        '
        Me.cpu3.BackColor = System.Drawing.Color.Transparent
        Me.cpu3.BarColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cpu3.BarGradientColor = System.Drawing.Color.Empty
        Me.cpu3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.cpu3.BorderRadius = 7
        Me.cpu3.BufferColor = System.Drawing.Color.Empty
        Me.cpu3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cpu3.ColorByValue = True
        Me.cpu3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.cpu3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cpu3.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.cpu3.Location = New System.Drawing.Point(333, 19)
        Me.cpu3.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cpu3.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cpu3.Name = "cpu3"
        Me.cpu3.Size = New System.Drawing.Size(103, 12)
        Me.cpu3.TabIndex = 4
        Me.cpu3.TextColorOnBar = System.Drawing.Color.White
        Me.cpu3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cpu3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cpu3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cpu3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.cpu3.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.cpu3.Value = 55.0!
        '
        'cl3
        '
        Me.cl3.AnimationColor = System.Drawing.Color.Empty
        Me.cl3.BackGradientColor = System.Drawing.Color.Empty
        Me.cl3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cl3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cl3.DisabledForeColor = System.Drawing.Color.Empty
        Me.cl3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cl3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.cl3.GlowColor = System.Drawing.Color.Empty
        Me.cl3.HighlightColor = System.Drawing.Color.Empty
        Me.cl3.LineColor = System.Drawing.Color.Empty
        Me.cl3.LineGradientColor = System.Drawing.Color.Empty
        Me.cl3.LinkHoverColor = System.Drawing.Color.Empty
        Me.cl3.Location = New System.Drawing.Point(441, 15)
        Me.cl3.Name = "cl3"
        Me.cl3.OutlineColor = System.Drawing.Color.Empty
        Me.cl3.ShadowColor = System.Drawing.Color.Empty
        Me.cl3.Size = New System.Drawing.Size(39, 21)
        Me.cl3.TabIndex = 5
        Me.cl3.Text = "55%"
        Me.cl3.TextGradientColor = System.Drawing.Color.Empty
        Me.cl3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cl3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cl3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cl3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rm3
        '
        Me.rm3.AnimationColor = System.Drawing.Color.Empty
        Me.rm3.BackGradientColor = System.Drawing.Color.Empty
        Me.rm3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.rm3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rm3.DisabledForeColor = System.Drawing.Color.Empty
        Me.rm3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rm3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.rm3.GlowColor = System.Drawing.Color.Empty
        Me.rm3.HighlightColor = System.Drawing.Color.Empty
        Me.rm3.LineColor = System.Drawing.Color.Empty
        Me.rm3.LineGradientColor = System.Drawing.Color.Empty
        Me.rm3.LinkHoverColor = System.Drawing.Color.Empty
        Me.rm3.Location = New System.Drawing.Point(485, 15)
        Me.rm3.Name = "rm3"
        Me.rm3.OutlineColor = System.Drawing.Color.Empty
        Me.rm3.ShadowColor = System.Drawing.Color.Empty
        Me.rm3.Size = New System.Drawing.Size(62, 21)
        Me.rm3.TabIndex = 6
        Me.rm3.Text = "9.8 GB"
        Me.rm3.TextGradientColor = System.Drawing.Color.Empty
        Me.rm3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rm3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rm3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rm3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pg3
        '
        Me.pg3.AnimationColor = System.Drawing.Color.Empty
        Me.pg3.BackGradientColor = System.Drawing.Color.Empty
        Me.pg3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pg3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pg3.DisabledForeColor = System.Drawing.Color.Empty
        Me.pg3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.pg3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.pg3.GlowColor = System.Drawing.Color.Empty
        Me.pg3.HighlightColor = System.Drawing.Color.Empty
        Me.pg3.LineColor = System.Drawing.Color.Empty
        Me.pg3.LineGradientColor = System.Drawing.Color.Empty
        Me.pg3.LinkHoverColor = System.Drawing.Color.Empty
        Me.pg3.Location = New System.Drawing.Point(550, 15)
        Me.pg3.Name = "pg3"
        Me.pg3.OutlineColor = System.Drawing.Color.Empty
        Me.pg3.ShadowColor = System.Drawing.Color.Empty
        Me.pg3.Size = New System.Drawing.Size(60, 21)
        Me.pg3.TabIndex = 7
        Me.pg3.Text = "18 ms"
        Me.pg3.TextGradientColor = System.Drawing.Color.Empty
        Me.pg3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pg3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pg3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pg3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'os3
        '
        Me.os3.AnimationColor = System.Drawing.Color.Empty
        Me.os3.BackGradientColor = System.Drawing.Color.Empty
        Me.os3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.os3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.os3.DisabledForeColor = System.Drawing.Color.Empty
        Me.os3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.os3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.os3.GlowColor = System.Drawing.Color.Empty
        Me.os3.HighlightColor = System.Drawing.Color.Empty
        Me.os3.LineColor = System.Drawing.Color.Empty
        Me.os3.LineGradientColor = System.Drawing.Color.Empty
        Me.os3.LinkHoverColor = System.Drawing.Color.Empty
        Me.os3.Location = New System.Drawing.Point(615, 15)
        Me.os3.Name = "os3"
        Me.os3.OutlineColor = System.Drawing.Color.Empty
        Me.os3.ShadowColor = System.Drawing.Color.Empty
        Me.os3.Size = New System.Drawing.Size(111, 21)
        Me.os3.TabIndex = 8
        Me.os3.Text = "macOS 14"
        Me.os3.TextGradientColor = System.Drawing.Color.Empty
        Me.os3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.os3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.os3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.os3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hov3
        '
        Me.hov3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hov3.ColorHover = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.hov3.ColorNone = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.hov3.CornerRadius = 10
        Me.hov3.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.hov3.FillHoverColor = System.Drawing.Color.Empty
        Me.hov3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hov3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.hov3.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hov3.Location = New System.Drawing.Point(730, 11)
        Me.hov3.Name = "hov3"
        Me.hov3.Size = New System.Drawing.Size(82, 28)
        Me.hov3.TabIndex = 9
        Me.hov3.Text = "Manage"
        Me.hov3.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.hov3.TextHoverColor = System.Drawing.Color.Empty
        Me.hov3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hov3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hov3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hov3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'mr4
        '
        Me.mr4.BackColor = System.Drawing.Color.Transparent
        Me.mr4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.mr4.BorderGradientColor = System.Drawing.Color.Empty
        Me.mr4.BorderRadius = 14
        Me.mr4.BorderThickness = 0
        Me.mr4.Controls.Add(Me.av4)
        Me.mr4.Controls.Add(Me.nm4)
        Me.mr4.Controls.Add(Me.sb4)
        Me.mr4.Controls.Add(Me.pl4)
        Me.mr4.Controls.Add(Me.cpu4)
        Me.mr4.Controls.Add(Me.cl4)
        Me.mr4.Controls.Add(Me.rm4)
        Me.mr4.Controls.Add(Me.pg4)
        Me.mr4.Controls.Add(Me.os4)
        Me.mr4.Controls.Add(Me.hov4)
        Me.mr4.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.mr4.FillGradientColor = System.Drawing.Color.Empty
        Me.mr4.HoverBorderColor = System.Drawing.Color.Empty
        Me.mr4.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.mr4.Location = New System.Drawing.Point(10, 300)
        Me.mr4.Name = "mr4"
        Me.mr4.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.mr4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.mr4.Size = New System.Drawing.Size(823, 50)
        Me.mr4.TabIndex = 17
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
        Me.av4.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.av4.ForeColor = System.Drawing.Color.White
        Me.av4.HoverColor = System.Drawing.Color.Transparent
        Me.av4.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av4.HoverRingColor = System.Drawing.Color.Empty
        Me.av4.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av4.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av4.ImagePadding = 0
        Me.av4.Location = New System.Drawing.Point(10, 8)
        Me.av4.Name = "av4"
        Me.av4.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.av4.PressedColor = System.Drawing.Color.Transparent
        Me.av4.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av4.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av4.RingColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.av4.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.av4.RingThickness = 2
        Me.av4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av4.Size = New System.Drawing.Size(35, 35)
        Me.av4.TabIndex = 0
        Me.av4.Text = "SV"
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
        Me.nm4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.nm4.GlowColor = System.Drawing.Color.Empty
        Me.nm4.HighlightColor = System.Drawing.Color.Empty
        Me.nm4.LineColor = System.Drawing.Color.Empty
        Me.nm4.LineGradientColor = System.Drawing.Color.Empty
        Me.nm4.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm4.Location = New System.Drawing.Point(55, 7)
        Me.nm4.Name = "nm4"
        Me.nm4.OutlineColor = System.Drawing.Color.Empty
        Me.nm4.ShadowColor = System.Drawing.Color.Empty
        Me.nm4.Size = New System.Drawing.Size(197, 19)
        Me.nm4.TabIndex = 1
        Me.nm4.Text = "SRV-WEB-01"
        Me.nm4.TextGradientColor = System.Drawing.Color.Empty
        Me.nm4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sb4
        '
        Me.sb4.AnimationColor = System.Drawing.Color.Empty
        Me.sb4.BackGradientColor = System.Drawing.Color.Empty
        Me.sb4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sb4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sb4.DisabledForeColor = System.Drawing.Color.Empty
        Me.sb4.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.sb4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.sb4.GlowColor = System.Drawing.Color.Empty
        Me.sb4.HighlightColor = System.Drawing.Color.Empty
        Me.sb4.LineColor = System.Drawing.Color.Empty
        Me.sb4.LineGradientColor = System.Drawing.Color.Empty
        Me.sb4.LinkHoverColor = System.Drawing.Color.Empty
        Me.sb4.Location = New System.Drawing.Point(55, 26)
        Me.sb4.Name = "sb4"
        Me.sb4.OutlineColor = System.Drawing.Color.Empty
        Me.sb4.ShadowColor = System.Drawing.Color.Empty
        Me.sb4.Size = New System.Drawing.Size(197, 17)
        Me.sb4.TabIndex = 2
        Me.sb4.Text = "Production  -  10.0.4.10"
        Me.sb4.TextGradientColor = System.Drawing.Color.Empty
        Me.sb4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sb4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sb4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sb4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pl4
        '
        Me.pl4.AnimationColor = System.Drawing.Color.Empty
        Me.pl4.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(49, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(26, Byte), Integer))
        Me.pl4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pl4.BorderRadius = 11
        Me.pl4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pl4.DisabledForeColor = System.Drawing.Color.Empty
        Me.pl4.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pl4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pl4.GlowColor = System.Drawing.Color.Empty
        Me.pl4.HighlightColor = System.Drawing.Color.Empty
        Me.pl4.LineColor = System.Drawing.Color.Empty
        Me.pl4.LineGradientColor = System.Drawing.Color.Empty
        Me.pl4.LinkHoverColor = System.Drawing.Color.Empty
        Me.pl4.Location = New System.Drawing.Point(247, 16)
        Me.pl4.Name = "pl4"
        Me.pl4.OutlineColor = System.Drawing.Color.Empty
        Me.pl4.ShadowColor = System.Drawing.Color.Empty
        Me.pl4.Size = New System.Drawing.Size(60, 19)
        Me.pl4.TabIndex = 3
        Me.pl4.Text = "Warning"
        Me.pl4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pl4.TextGradientColor = System.Drawing.Color.Empty
        Me.pl4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pl4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pl4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pl4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cpu4
        '
        Me.cpu4.BackColor = System.Drawing.Color.Transparent
        Me.cpu4.BarColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cpu4.BarGradientColor = System.Drawing.Color.Empty
        Me.cpu4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.cpu4.BorderRadius = 7
        Me.cpu4.BufferColor = System.Drawing.Color.Empty
        Me.cpu4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cpu4.ColorByValue = True
        Me.cpu4.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.cpu4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cpu4.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.cpu4.Location = New System.Drawing.Point(333, 19)
        Me.cpu4.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cpu4.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cpu4.Name = "cpu4"
        Me.cpu4.Size = New System.Drawing.Size(103, 12)
        Me.cpu4.TabIndex = 4
        Me.cpu4.TextColorOnBar = System.Drawing.Color.White
        Me.cpu4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cpu4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cpu4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cpu4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.cpu4.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.cpu4.Value = 74.0!
        '
        'cl4
        '
        Me.cl4.AnimationColor = System.Drawing.Color.Empty
        Me.cl4.BackGradientColor = System.Drawing.Color.Empty
        Me.cl4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cl4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cl4.DisabledForeColor = System.Drawing.Color.Empty
        Me.cl4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cl4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.cl4.GlowColor = System.Drawing.Color.Empty
        Me.cl4.HighlightColor = System.Drawing.Color.Empty
        Me.cl4.LineColor = System.Drawing.Color.Empty
        Me.cl4.LineGradientColor = System.Drawing.Color.Empty
        Me.cl4.LinkHoverColor = System.Drawing.Color.Empty
        Me.cl4.Location = New System.Drawing.Point(441, 15)
        Me.cl4.Name = "cl4"
        Me.cl4.OutlineColor = System.Drawing.Color.Empty
        Me.cl4.ShadowColor = System.Drawing.Color.Empty
        Me.cl4.Size = New System.Drawing.Size(39, 21)
        Me.cl4.TabIndex = 5
        Me.cl4.Text = "74%"
        Me.cl4.TextGradientColor = System.Drawing.Color.Empty
        Me.cl4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cl4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cl4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cl4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rm4
        '
        Me.rm4.AnimationColor = System.Drawing.Color.Empty
        Me.rm4.BackGradientColor = System.Drawing.Color.Empty
        Me.rm4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.rm4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rm4.DisabledForeColor = System.Drawing.Color.Empty
        Me.rm4.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rm4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.rm4.GlowColor = System.Drawing.Color.Empty
        Me.rm4.HighlightColor = System.Drawing.Color.Empty
        Me.rm4.LineColor = System.Drawing.Color.Empty
        Me.rm4.LineGradientColor = System.Drawing.Color.Empty
        Me.rm4.LinkHoverColor = System.Drawing.Color.Empty
        Me.rm4.Location = New System.Drawing.Point(485, 15)
        Me.rm4.Name = "rm4"
        Me.rm4.OutlineColor = System.Drawing.Color.Empty
        Me.rm4.ShadowColor = System.Drawing.Color.Empty
        Me.rm4.Size = New System.Drawing.Size(62, 21)
        Me.rm4.TabIndex = 6
        Me.rm4.Text = "14.2 GB"
        Me.rm4.TextGradientColor = System.Drawing.Color.Empty
        Me.rm4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rm4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rm4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rm4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pg4
        '
        Me.pg4.AnimationColor = System.Drawing.Color.Empty
        Me.pg4.BackGradientColor = System.Drawing.Color.Empty
        Me.pg4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pg4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pg4.DisabledForeColor = System.Drawing.Color.Empty
        Me.pg4.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.pg4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.pg4.GlowColor = System.Drawing.Color.Empty
        Me.pg4.HighlightColor = System.Drawing.Color.Empty
        Me.pg4.LineColor = System.Drawing.Color.Empty
        Me.pg4.LineGradientColor = System.Drawing.Color.Empty
        Me.pg4.LinkHoverColor = System.Drawing.Color.Empty
        Me.pg4.Location = New System.Drawing.Point(550, 15)
        Me.pg4.Name = "pg4"
        Me.pg4.OutlineColor = System.Drawing.Color.Empty
        Me.pg4.ShadowColor = System.Drawing.Color.Empty
        Me.pg4.Size = New System.Drawing.Size(60, 21)
        Me.pg4.TabIndex = 7
        Me.pg4.Text = "4 ms"
        Me.pg4.TextGradientColor = System.Drawing.Color.Empty
        Me.pg4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pg4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pg4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pg4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'os4
        '
        Me.os4.AnimationColor = System.Drawing.Color.Empty
        Me.os4.BackGradientColor = System.Drawing.Color.Empty
        Me.os4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.os4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.os4.DisabledForeColor = System.Drawing.Color.Empty
        Me.os4.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.os4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.os4.GlowColor = System.Drawing.Color.Empty
        Me.os4.HighlightColor = System.Drawing.Color.Empty
        Me.os4.LineColor = System.Drawing.Color.Empty
        Me.os4.LineGradientColor = System.Drawing.Color.Empty
        Me.os4.LinkHoverColor = System.Drawing.Color.Empty
        Me.os4.Location = New System.Drawing.Point(615, 15)
        Me.os4.Name = "os4"
        Me.os4.OutlineColor = System.Drawing.Color.Empty
        Me.os4.ShadowColor = System.Drawing.Color.Empty
        Me.os4.Size = New System.Drawing.Size(111, 21)
        Me.os4.TabIndex = 8
        Me.os4.Text = "Debian 12"
        Me.os4.TextGradientColor = System.Drawing.Color.Empty
        Me.os4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.os4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.os4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.os4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hov4
        '
        Me.hov4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hov4.ColorHover = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.hov4.ColorNone = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.hov4.CornerRadius = 10
        Me.hov4.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.hov4.FillHoverColor = System.Drawing.Color.Empty
        Me.hov4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hov4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.hov4.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hov4.Location = New System.Drawing.Point(730, 11)
        Me.hov4.Name = "hov4"
        Me.hov4.Size = New System.Drawing.Size(82, 28)
        Me.hov4.TabIndex = 9
        Me.hov4.Text = "Manage"
        Me.hov4.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.hov4.TextHoverColor = System.Drawing.Color.Empty
        Me.hov4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hov4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hov4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hov4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'mr5
        '
        Me.mr5.BackColor = System.Drawing.Color.Transparent
        Me.mr5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.mr5.BorderGradientColor = System.Drawing.Color.Empty
        Me.mr5.BorderRadius = 14
        Me.mr5.BorderThickness = 0
        Me.mr5.Controls.Add(Me.av5)
        Me.mr5.Controls.Add(Me.nm5)
        Me.mr5.Controls.Add(Me.sb5)
        Me.mr5.Controls.Add(Me.pl5)
        Me.mr5.Controls.Add(Me.cpu5)
        Me.mr5.Controls.Add(Me.cl5)
        Me.mr5.Controls.Add(Me.rm5)
        Me.mr5.Controls.Add(Me.pg5)
        Me.mr5.Controls.Add(Me.os5)
        Me.mr5.Controls.Add(Me.hov5)
        Me.mr5.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.mr5.FillGradientColor = System.Drawing.Color.Empty
        Me.mr5.HoverBorderColor = System.Drawing.Color.Empty
        Me.mr5.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.mr5.Location = New System.Drawing.Point(10, 355)
        Me.mr5.Name = "mr5"
        Me.mr5.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.mr5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.mr5.Size = New System.Drawing.Size(823, 50)
        Me.mr5.TabIndex = 18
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
        Me.av5.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.av5.ForeColor = System.Drawing.Color.White
        Me.av5.HoverColor = System.Drawing.Color.Transparent
        Me.av5.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av5.HoverRingColor = System.Drawing.Color.Empty
        Me.av5.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av5.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av5.ImagePadding = 0
        Me.av5.Location = New System.Drawing.Point(10, 8)
        Me.av5.Name = "av5"
        Me.av5.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.av5.PressedColor = System.Drawing.Color.Transparent
        Me.av5.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av5.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av5.RingColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.av5.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.av5.RingThickness = 2
        Me.av5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av5.Size = New System.Drawing.Size(35, 35)
        Me.av5.TabIndex = 0
        Me.av5.Text = "WN"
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
        Me.nm5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.nm5.GlowColor = System.Drawing.Color.Empty
        Me.nm5.HighlightColor = System.Drawing.Color.Empty
        Me.nm5.LineColor = System.Drawing.Color.Empty
        Me.nm5.LineGradientColor = System.Drawing.Color.Empty
        Me.nm5.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm5.Location = New System.Drawing.Point(55, 7)
        Me.nm5.Name = "nm5"
        Me.nm5.OutlineColor = System.Drawing.Color.Empty
        Me.nm5.ShadowColor = System.Drawing.Color.Empty
        Me.nm5.Size = New System.Drawing.Size(197, 19)
        Me.nm5.TabIndex = 1
        Me.nm5.Text = "DESK-CAIRO-02"
        Me.nm5.TextGradientColor = System.Drawing.Color.Empty
        Me.nm5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sb5
        '
        Me.sb5.AnimationColor = System.Drawing.Color.Empty
        Me.sb5.BackGradientColor = System.Drawing.Color.Empty
        Me.sb5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sb5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sb5.DisabledForeColor = System.Drawing.Color.Empty
        Me.sb5.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.sb5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.sb5.GlowColor = System.Drawing.Color.Empty
        Me.sb5.HighlightColor = System.Drawing.Color.Empty
        Me.sb5.LineColor = System.Drawing.Color.Empty
        Me.sb5.LineGradientColor = System.Drawing.Color.Empty
        Me.sb5.LinkHoverColor = System.Drawing.Color.Empty
        Me.sb5.Location = New System.Drawing.Point(55, 26)
        Me.sb5.Name = "sb5"
        Me.sb5.OutlineColor = System.Drawing.Color.Empty
        Me.sb5.ShadowColor = System.Drawing.Color.Empty
        Me.sb5.Size = New System.Drawing.Size(197, 17)
        Me.sb5.TabIndex = 2
        Me.sb5.Text = "Youssef F.  -  172.16.3.9"
        Me.sb5.TextGradientColor = System.Drawing.Color.Empty
        Me.sb5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sb5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sb5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sb5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pl5
        '
        Me.pl5.AnimationColor = System.Drawing.Color.Empty
        Me.pl5.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.pl5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pl5.BorderRadius = 11
        Me.pl5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pl5.DisabledForeColor = System.Drawing.Color.Empty
        Me.pl5.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pl5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.pl5.GlowColor = System.Drawing.Color.Empty
        Me.pl5.HighlightColor = System.Drawing.Color.Empty
        Me.pl5.LineColor = System.Drawing.Color.Empty
        Me.pl5.LineGradientColor = System.Drawing.Color.Empty
        Me.pl5.LinkHoverColor = System.Drawing.Color.Empty
        Me.pl5.Location = New System.Drawing.Point(247, 16)
        Me.pl5.Name = "pl5"
        Me.pl5.OutlineColor = System.Drawing.Color.Empty
        Me.pl5.ShadowColor = System.Drawing.Color.Empty
        Me.pl5.Size = New System.Drawing.Size(60, 19)
        Me.pl5.TabIndex = 3
        Me.pl5.Text = "Offline"
        Me.pl5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pl5.TextGradientColor = System.Drawing.Color.Empty
        Me.pl5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pl5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pl5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pl5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cpu5
        '
        Me.cpu5.BackColor = System.Drawing.Color.Transparent
        Me.cpu5.BarColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cpu5.BarGradientColor = System.Drawing.Color.Empty
        Me.cpu5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.cpu5.BorderRadius = 7
        Me.cpu5.BufferColor = System.Drawing.Color.Empty
        Me.cpu5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cpu5.ColorByValue = True
        Me.cpu5.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.cpu5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cpu5.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.cpu5.Location = New System.Drawing.Point(333, 19)
        Me.cpu5.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cpu5.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cpu5.Name = "cpu5"
        Me.cpu5.Size = New System.Drawing.Size(103, 12)
        Me.cpu5.TabIndex = 4
        Me.cpu5.TextColorOnBar = System.Drawing.Color.White
        Me.cpu5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cpu5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cpu5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cpu5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.cpu5.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(70, Byte), Integer))
        '
        'cl5
        '
        Me.cl5.AnimationColor = System.Drawing.Color.Empty
        Me.cl5.BackGradientColor = System.Drawing.Color.Empty
        Me.cl5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cl5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cl5.DisabledForeColor = System.Drawing.Color.Empty
        Me.cl5.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cl5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.cl5.GlowColor = System.Drawing.Color.Empty
        Me.cl5.HighlightColor = System.Drawing.Color.Empty
        Me.cl5.LineColor = System.Drawing.Color.Empty
        Me.cl5.LineGradientColor = System.Drawing.Color.Empty
        Me.cl5.LinkHoverColor = System.Drawing.Color.Empty
        Me.cl5.Location = New System.Drawing.Point(441, 15)
        Me.cl5.Name = "cl5"
        Me.cl5.OutlineColor = System.Drawing.Color.Empty
        Me.cl5.ShadowColor = System.Drawing.Color.Empty
        Me.cl5.Size = New System.Drawing.Size(39, 21)
        Me.cl5.TabIndex = 5
        Me.cl5.Text = "-"
        Me.cl5.TextGradientColor = System.Drawing.Color.Empty
        Me.cl5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cl5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cl5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cl5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rm5
        '
        Me.rm5.AnimationColor = System.Drawing.Color.Empty
        Me.rm5.BackGradientColor = System.Drawing.Color.Empty
        Me.rm5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.rm5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rm5.DisabledForeColor = System.Drawing.Color.Empty
        Me.rm5.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rm5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.rm5.GlowColor = System.Drawing.Color.Empty
        Me.rm5.HighlightColor = System.Drawing.Color.Empty
        Me.rm5.LineColor = System.Drawing.Color.Empty
        Me.rm5.LineGradientColor = System.Drawing.Color.Empty
        Me.rm5.LinkHoverColor = System.Drawing.Color.Empty
        Me.rm5.Location = New System.Drawing.Point(485, 15)
        Me.rm5.Name = "rm5"
        Me.rm5.OutlineColor = System.Drawing.Color.Empty
        Me.rm5.ShadowColor = System.Drawing.Color.Empty
        Me.rm5.Size = New System.Drawing.Size(62, 21)
        Me.rm5.TabIndex = 6
        Me.rm5.Text = "-"
        Me.rm5.TextGradientColor = System.Drawing.Color.Empty
        Me.rm5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rm5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rm5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rm5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pg5
        '
        Me.pg5.AnimationColor = System.Drawing.Color.Empty
        Me.pg5.BackGradientColor = System.Drawing.Color.Empty
        Me.pg5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pg5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pg5.DisabledForeColor = System.Drawing.Color.Empty
        Me.pg5.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.pg5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.pg5.GlowColor = System.Drawing.Color.Empty
        Me.pg5.HighlightColor = System.Drawing.Color.Empty
        Me.pg5.LineColor = System.Drawing.Color.Empty
        Me.pg5.LineGradientColor = System.Drawing.Color.Empty
        Me.pg5.LinkHoverColor = System.Drawing.Color.Empty
        Me.pg5.Location = New System.Drawing.Point(550, 15)
        Me.pg5.Name = "pg5"
        Me.pg5.OutlineColor = System.Drawing.Color.Empty
        Me.pg5.ShadowColor = System.Drawing.Color.Empty
        Me.pg5.Size = New System.Drawing.Size(60, 21)
        Me.pg5.TabIndex = 7
        Me.pg5.Text = "-"
        Me.pg5.TextGradientColor = System.Drawing.Color.Empty
        Me.pg5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pg5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pg5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pg5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'os5
        '
        Me.os5.AnimationColor = System.Drawing.Color.Empty
        Me.os5.BackGradientColor = System.Drawing.Color.Empty
        Me.os5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.os5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.os5.DisabledForeColor = System.Drawing.Color.Empty
        Me.os5.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.os5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.os5.GlowColor = System.Drawing.Color.Empty
        Me.os5.HighlightColor = System.Drawing.Color.Empty
        Me.os5.LineColor = System.Drawing.Color.Empty
        Me.os5.LineGradientColor = System.Drawing.Color.Empty
        Me.os5.LinkHoverColor = System.Drawing.Color.Empty
        Me.os5.Location = New System.Drawing.Point(615, 15)
        Me.os5.Name = "os5"
        Me.os5.OutlineColor = System.Drawing.Color.Empty
        Me.os5.ShadowColor = System.Drawing.Color.Empty
        Me.os5.Size = New System.Drawing.Size(111, 21)
        Me.os5.TabIndex = 8
        Me.os5.Text = "Windows 11"
        Me.os5.TextGradientColor = System.Drawing.Color.Empty
        Me.os5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.os5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.os5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.os5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hov5
        '
        Me.hov5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hov5.ColorHover = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.hov5.ColorNone = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.hov5.CornerRadius = 10
        Me.hov5.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.hov5.FillHoverColor = System.Drawing.Color.Empty
        Me.hov5.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hov5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.hov5.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hov5.Location = New System.Drawing.Point(730, 11)
        Me.hov5.Name = "hov5"
        Me.hov5.Size = New System.Drawing.Size(82, 28)
        Me.hov5.TabIndex = 9
        Me.hov5.Text = "Manage"
        Me.hov5.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.hov5.TextHoverColor = System.Drawing.Color.Empty
        Me.hov5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hov5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hov5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hov5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'mr6
        '
        Me.mr6.BackColor = System.Drawing.Color.Transparent
        Me.mr6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.mr6.BorderGradientColor = System.Drawing.Color.Empty
        Me.mr6.BorderRadius = 14
        Me.mr6.BorderThickness = 0
        Me.mr6.Controls.Add(Me.av6)
        Me.mr6.Controls.Add(Me.nm6)
        Me.mr6.Controls.Add(Me.sb6)
        Me.mr6.Controls.Add(Me.pl6)
        Me.mr6.Controls.Add(Me.cpu6)
        Me.mr6.Controls.Add(Me.cl6)
        Me.mr6.Controls.Add(Me.rm6)
        Me.mr6.Controls.Add(Me.pg6)
        Me.mr6.Controls.Add(Me.os6)
        Me.mr6.Controls.Add(Me.hov6)
        Me.mr6.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.mr6.FillGradientColor = System.Drawing.Color.Empty
        Me.mr6.HoverBorderColor = System.Drawing.Color.Empty
        Me.mr6.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.mr6.Location = New System.Drawing.Point(10, 411)
        Me.mr6.Name = "mr6"
        Me.mr6.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.mr6.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.mr6.Size = New System.Drawing.Size(823, 50)
        Me.mr6.TabIndex = 19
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
        Me.av6.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.av6.ForeColor = System.Drawing.Color.White
        Me.av6.HoverColor = System.Drawing.Color.Transparent
        Me.av6.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av6.HoverRingColor = System.Drawing.Color.Empty
        Me.av6.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av6.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av6.ImagePadding = 0
        Me.av6.Location = New System.Drawing.Point(10, 8)
        Me.av6.Name = "av6"
        Me.av6.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.av6.PressedColor = System.Drawing.Color.Transparent
        Me.av6.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av6.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av6.RingColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.av6.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.av6.RingThickness = 2
        Me.av6.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av6.Size = New System.Drawing.Size(35, 35)
        Me.av6.TabIndex = 0
        Me.av6.Text = "LX"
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
        Me.nm6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.nm6.GlowColor = System.Drawing.Color.Empty
        Me.nm6.HighlightColor = System.Drawing.Color.Empty
        Me.nm6.LineColor = System.Drawing.Color.Empty
        Me.nm6.LineGradientColor = System.Drawing.Color.Empty
        Me.nm6.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm6.Location = New System.Drawing.Point(55, 7)
        Me.nm6.Name = "nm6"
        Me.nm6.OutlineColor = System.Drawing.Color.Empty
        Me.nm6.ShadowColor = System.Drawing.Color.Empty
        Me.nm6.Size = New System.Drawing.Size(197, 19)
        Me.nm6.TabIndex = 1
        Me.nm6.Text = "DEV-BUILD-03"
        Me.nm6.TextGradientColor = System.Drawing.Color.Empty
        Me.nm6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sb6
        '
        Me.sb6.AnimationColor = System.Drawing.Color.Empty
        Me.sb6.BackGradientColor = System.Drawing.Color.Empty
        Me.sb6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sb6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sb6.DisabledForeColor = System.Drawing.Color.Empty
        Me.sb6.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.sb6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.sb6.GlowColor = System.Drawing.Color.Empty
        Me.sb6.HighlightColor = System.Drawing.Color.Empty
        Me.sb6.LineColor = System.Drawing.Color.Empty
        Me.sb6.LineGradientColor = System.Drawing.Color.Empty
        Me.sb6.LinkHoverColor = System.Drawing.Color.Empty
        Me.sb6.Location = New System.Drawing.Point(55, 26)
        Me.sb6.Name = "sb6"
        Me.sb6.OutlineColor = System.Drawing.Color.Empty
        Me.sb6.ShadowColor = System.Drawing.Color.Empty
        Me.sb6.Size = New System.Drawing.Size(197, 17)
        Me.sb6.TabIndex = 2
        Me.sb6.Text = "CI runner  -  10.0.8.31"
        Me.sb6.TextGradientColor = System.Drawing.Color.Empty
        Me.sb6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sb6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sb6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sb6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pl6
        '
        Me.pl6.AnimationColor = System.Drawing.Color.Empty
        Me.pl6.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.pl6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pl6.BorderRadius = 11
        Me.pl6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pl6.DisabledForeColor = System.Drawing.Color.Empty
        Me.pl6.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pl6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.pl6.GlowColor = System.Drawing.Color.Empty
        Me.pl6.HighlightColor = System.Drawing.Color.Empty
        Me.pl6.LineColor = System.Drawing.Color.Empty
        Me.pl6.LineGradientColor = System.Drawing.Color.Empty
        Me.pl6.LinkHoverColor = System.Drawing.Color.Empty
        Me.pl6.Location = New System.Drawing.Point(247, 16)
        Me.pl6.Name = "pl6"
        Me.pl6.OutlineColor = System.Drawing.Color.Empty
        Me.pl6.ShadowColor = System.Drawing.Color.Empty
        Me.pl6.Size = New System.Drawing.Size(60, 19)
        Me.pl6.TabIndex = 3
        Me.pl6.Text = "Online"
        Me.pl6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pl6.TextGradientColor = System.Drawing.Color.Empty
        Me.pl6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pl6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pl6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pl6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cpu6
        '
        Me.cpu6.BackColor = System.Drawing.Color.Transparent
        Me.cpu6.BarColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cpu6.BarGradientColor = System.Drawing.Color.Empty
        Me.cpu6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.cpu6.BorderRadius = 7
        Me.cpu6.BufferColor = System.Drawing.Color.Empty
        Me.cpu6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cpu6.ColorByValue = True
        Me.cpu6.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.cpu6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cpu6.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.cpu6.Location = New System.Drawing.Point(333, 19)
        Me.cpu6.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cpu6.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cpu6.Name = "cpu6"
        Me.cpu6.Size = New System.Drawing.Size(103, 12)
        Me.cpu6.TabIndex = 4
        Me.cpu6.TextColorOnBar = System.Drawing.Color.White
        Me.cpu6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cpu6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cpu6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cpu6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.cpu6.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.cpu6.Value = 63.0!
        '
        'cl6
        '
        Me.cl6.AnimationColor = System.Drawing.Color.Empty
        Me.cl6.BackGradientColor = System.Drawing.Color.Empty
        Me.cl6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cl6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cl6.DisabledForeColor = System.Drawing.Color.Empty
        Me.cl6.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cl6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.cl6.GlowColor = System.Drawing.Color.Empty
        Me.cl6.HighlightColor = System.Drawing.Color.Empty
        Me.cl6.LineColor = System.Drawing.Color.Empty
        Me.cl6.LineGradientColor = System.Drawing.Color.Empty
        Me.cl6.LinkHoverColor = System.Drawing.Color.Empty
        Me.cl6.Location = New System.Drawing.Point(441, 15)
        Me.cl6.Name = "cl6"
        Me.cl6.OutlineColor = System.Drawing.Color.Empty
        Me.cl6.ShadowColor = System.Drawing.Color.Empty
        Me.cl6.Size = New System.Drawing.Size(39, 21)
        Me.cl6.TabIndex = 5
        Me.cl6.Text = "63%"
        Me.cl6.TextGradientColor = System.Drawing.Color.Empty
        Me.cl6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cl6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cl6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cl6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rm6
        '
        Me.rm6.AnimationColor = System.Drawing.Color.Empty
        Me.rm6.BackGradientColor = System.Drawing.Color.Empty
        Me.rm6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.rm6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rm6.DisabledForeColor = System.Drawing.Color.Empty
        Me.rm6.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rm6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.rm6.GlowColor = System.Drawing.Color.Empty
        Me.rm6.HighlightColor = System.Drawing.Color.Empty
        Me.rm6.LineColor = System.Drawing.Color.Empty
        Me.rm6.LineGradientColor = System.Drawing.Color.Empty
        Me.rm6.LinkHoverColor = System.Drawing.Color.Empty
        Me.rm6.Location = New System.Drawing.Point(485, 15)
        Me.rm6.Name = "rm6"
        Me.rm6.OutlineColor = System.Drawing.Color.Empty
        Me.rm6.ShadowColor = System.Drawing.Color.Empty
        Me.rm6.Size = New System.Drawing.Size(62, 21)
        Me.rm6.TabIndex = 6
        Me.rm6.Text = "11.6 GB"
        Me.rm6.TextGradientColor = System.Drawing.Color.Empty
        Me.rm6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rm6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rm6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rm6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pg6
        '
        Me.pg6.AnimationColor = System.Drawing.Color.Empty
        Me.pg6.BackGradientColor = System.Drawing.Color.Empty
        Me.pg6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pg6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pg6.DisabledForeColor = System.Drawing.Color.Empty
        Me.pg6.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.pg6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.pg6.GlowColor = System.Drawing.Color.Empty
        Me.pg6.HighlightColor = System.Drawing.Color.Empty
        Me.pg6.LineColor = System.Drawing.Color.Empty
        Me.pg6.LineGradientColor = System.Drawing.Color.Empty
        Me.pg6.LinkHoverColor = System.Drawing.Color.Empty
        Me.pg6.Location = New System.Drawing.Point(550, 15)
        Me.pg6.Name = "pg6"
        Me.pg6.OutlineColor = System.Drawing.Color.Empty
        Me.pg6.ShadowColor = System.Drawing.Color.Empty
        Me.pg6.Size = New System.Drawing.Size(60, 21)
        Me.pg6.TabIndex = 7
        Me.pg6.Text = "6 ms"
        Me.pg6.TextGradientColor = System.Drawing.Color.Empty
        Me.pg6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pg6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pg6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pg6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'os6
        '
        Me.os6.AnimationColor = System.Drawing.Color.Empty
        Me.os6.BackGradientColor = System.Drawing.Color.Empty
        Me.os6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.os6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.os6.DisabledForeColor = System.Drawing.Color.Empty
        Me.os6.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.os6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.os6.GlowColor = System.Drawing.Color.Empty
        Me.os6.HighlightColor = System.Drawing.Color.Empty
        Me.os6.LineColor = System.Drawing.Color.Empty
        Me.os6.LineGradientColor = System.Drawing.Color.Empty
        Me.os6.LinkHoverColor = System.Drawing.Color.Empty
        Me.os6.Location = New System.Drawing.Point(615, 15)
        Me.os6.Name = "os6"
        Me.os6.OutlineColor = System.Drawing.Color.Empty
        Me.os6.ShadowColor = System.Drawing.Color.Empty
        Me.os6.Size = New System.Drawing.Size(111, 21)
        Me.os6.TabIndex = 8
        Me.os6.Text = "Fedora 39"
        Me.os6.TextGradientColor = System.Drawing.Color.Empty
        Me.os6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.os6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.os6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.os6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hov6
        '
        Me.hov6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hov6.ColorHover = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.hov6.ColorNone = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.hov6.CornerRadius = 10
        Me.hov6.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.hov6.FillHoverColor = System.Drawing.Color.Empty
        Me.hov6.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hov6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.hov6.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hov6.Location = New System.Drawing.Point(730, 11)
        Me.hov6.Name = "hov6"
        Me.hov6.Size = New System.Drawing.Size(82, 28)
        Me.hov6.TabIndex = 9
        Me.hov6.Text = "Manage"
        Me.hov6.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.hov6.TextHoverColor = System.Drawing.Color.Empty
        Me.hov6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hov6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hov6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hov6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'mr7
        '
        Me.mr7.BackColor = System.Drawing.Color.Transparent
        Me.mr7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.mr7.BorderGradientColor = System.Drawing.Color.Empty
        Me.mr7.BorderRadius = 14
        Me.mr7.BorderThickness = 0
        Me.mr7.Controls.Add(Me.av7)
        Me.mr7.Controls.Add(Me.nm7)
        Me.mr7.Controls.Add(Me.sb7)
        Me.mr7.Controls.Add(Me.pl7)
        Me.mr7.Controls.Add(Me.cpu7)
        Me.mr7.Controls.Add(Me.cl7)
        Me.mr7.Controls.Add(Me.rm7)
        Me.mr7.Controls.Add(Me.pg7)
        Me.mr7.Controls.Add(Me.os7)
        Me.mr7.Controls.Add(Me.hov7)
        Me.mr7.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.mr7.FillGradientColor = System.Drawing.Color.Empty
        Me.mr7.HoverBorderColor = System.Drawing.Color.Empty
        Me.mr7.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.mr7.Location = New System.Drawing.Point(10, 466)
        Me.mr7.Name = "mr7"
        Me.mr7.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.mr7.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.mr7.Size = New System.Drawing.Size(823, 50)
        Me.mr7.TabIndex = 20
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
        Me.av7.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.av7.ForeColor = System.Drawing.Color.White
        Me.av7.HoverColor = System.Drawing.Color.Transparent
        Me.av7.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av7.HoverRingColor = System.Drawing.Color.Empty
        Me.av7.HoverRingColor2 = System.Drawing.Color.Empty
        Me.av7.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.av7.ImagePadding = 0
        Me.av7.Location = New System.Drawing.Point(10, 8)
        Me.av7.Name = "av7"
        Me.av7.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.av7.PressedColor = System.Drawing.Color.Transparent
        Me.av7.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av7.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.av7.RingColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.av7.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.av7.RingThickness = 2
        Me.av7.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.av7.Size = New System.Drawing.Size(35, 35)
        Me.av7.TabIndex = 0
        Me.av7.Text = "WN"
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
        Me.nm7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.nm7.GlowColor = System.Drawing.Color.Empty
        Me.nm7.HighlightColor = System.Drawing.Color.Empty
        Me.nm7.LineColor = System.Drawing.Color.Empty
        Me.nm7.LineGradientColor = System.Drawing.Color.Empty
        Me.nm7.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm7.Location = New System.Drawing.Point(55, 7)
        Me.nm7.Name = "nm7"
        Me.nm7.OutlineColor = System.Drawing.Color.Empty
        Me.nm7.ShadowColor = System.Drawing.Color.Empty
        Me.nm7.Size = New System.Drawing.Size(197, 19)
        Me.nm7.TabIndex = 1
        Me.nm7.Text = "DESK-RIYADH-11"
        Me.nm7.TextGradientColor = System.Drawing.Color.Empty
        Me.nm7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sb7
        '
        Me.sb7.AnimationColor = System.Drawing.Color.Empty
        Me.sb7.BackGradientColor = System.Drawing.Color.Empty
        Me.sb7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.sb7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sb7.DisabledForeColor = System.Drawing.Color.Empty
        Me.sb7.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.sb7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.sb7.GlowColor = System.Drawing.Color.Empty
        Me.sb7.HighlightColor = System.Drawing.Color.Empty
        Me.sb7.LineColor = System.Drawing.Color.Empty
        Me.sb7.LineGradientColor = System.Drawing.Color.Empty
        Me.sb7.LinkHoverColor = System.Drawing.Color.Empty
        Me.sb7.Location = New System.Drawing.Point(55, 26)
        Me.sb7.Name = "sb7"
        Me.sb7.OutlineColor = System.Drawing.Color.Empty
        Me.sb7.ShadowColor = System.Drawing.Color.Empty
        Me.sb7.Size = New System.Drawing.Size(197, 17)
        Me.sb7.TabIndex = 2
        Me.sb7.Text = "Rana M.  -  192.168.9.40"
        Me.sb7.TextGradientColor = System.Drawing.Color.Empty
        Me.sb7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sb7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sb7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sb7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pl7
        '
        Me.pl7.AnimationColor = System.Drawing.Color.Empty
        Me.pl7.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.pl7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pl7.BorderRadius = 11
        Me.pl7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pl7.DisabledForeColor = System.Drawing.Color.Empty
        Me.pl7.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pl7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.pl7.GlowColor = System.Drawing.Color.Empty
        Me.pl7.HighlightColor = System.Drawing.Color.Empty
        Me.pl7.LineColor = System.Drawing.Color.Empty
        Me.pl7.LineGradientColor = System.Drawing.Color.Empty
        Me.pl7.LinkHoverColor = System.Drawing.Color.Empty
        Me.pl7.Location = New System.Drawing.Point(247, 16)
        Me.pl7.Name = "pl7"
        Me.pl7.OutlineColor = System.Drawing.Color.Empty
        Me.pl7.ShadowColor = System.Drawing.Color.Empty
        Me.pl7.Size = New System.Drawing.Size(60, 19)
        Me.pl7.TabIndex = 3
        Me.pl7.Text = "Online"
        Me.pl7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pl7.TextGradientColor = System.Drawing.Color.Empty
        Me.pl7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pl7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pl7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pl7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cpu7
        '
        Me.cpu7.BackColor = System.Drawing.Color.Transparent
        Me.cpu7.BarColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cpu7.BarGradientColor = System.Drawing.Color.Empty
        Me.cpu7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.cpu7.BorderRadius = 7
        Me.cpu7.BufferColor = System.Drawing.Color.Empty
        Me.cpu7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cpu7.ColorByValue = True
        Me.cpu7.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.cpu7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cpu7.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.cpu7.Location = New System.Drawing.Point(333, 19)
        Me.cpu7.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cpu7.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cpu7.Name = "cpu7"
        Me.cpu7.Size = New System.Drawing.Size(103, 12)
        Me.cpu7.TabIndex = 4
        Me.cpu7.TextColorOnBar = System.Drawing.Color.White
        Me.cpu7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cpu7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cpu7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cpu7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.cpu7.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.cpu7.Value = 29.0!
        '
        'cl7
        '
        Me.cl7.AnimationColor = System.Drawing.Color.Empty
        Me.cl7.BackGradientColor = System.Drawing.Color.Empty
        Me.cl7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cl7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cl7.DisabledForeColor = System.Drawing.Color.Empty
        Me.cl7.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cl7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.cl7.GlowColor = System.Drawing.Color.Empty
        Me.cl7.HighlightColor = System.Drawing.Color.Empty
        Me.cl7.LineColor = System.Drawing.Color.Empty
        Me.cl7.LineGradientColor = System.Drawing.Color.Empty
        Me.cl7.LinkHoverColor = System.Drawing.Color.Empty
        Me.cl7.Location = New System.Drawing.Point(441, 15)
        Me.cl7.Name = "cl7"
        Me.cl7.OutlineColor = System.Drawing.Color.Empty
        Me.cl7.ShadowColor = System.Drawing.Color.Empty
        Me.cl7.Size = New System.Drawing.Size(39, 21)
        Me.cl7.TabIndex = 5
        Me.cl7.Text = "29%"
        Me.cl7.TextGradientColor = System.Drawing.Color.Empty
        Me.cl7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cl7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cl7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cl7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rm7
        '
        Me.rm7.AnimationColor = System.Drawing.Color.Empty
        Me.rm7.BackGradientColor = System.Drawing.Color.Empty
        Me.rm7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.rm7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rm7.DisabledForeColor = System.Drawing.Color.Empty
        Me.rm7.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rm7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.rm7.GlowColor = System.Drawing.Color.Empty
        Me.rm7.HighlightColor = System.Drawing.Color.Empty
        Me.rm7.LineColor = System.Drawing.Color.Empty
        Me.rm7.LineGradientColor = System.Drawing.Color.Empty
        Me.rm7.LinkHoverColor = System.Drawing.Color.Empty
        Me.rm7.Location = New System.Drawing.Point(485, 15)
        Me.rm7.Name = "rm7"
        Me.rm7.OutlineColor = System.Drawing.Color.Empty
        Me.rm7.ShadowColor = System.Drawing.Color.Empty
        Me.rm7.Size = New System.Drawing.Size(62, 21)
        Me.rm7.TabIndex = 6
        Me.rm7.Text = "5.5 GB"
        Me.rm7.TextGradientColor = System.Drawing.Color.Empty
        Me.rm7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rm7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rm7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rm7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pg7
        '
        Me.pg7.AnimationColor = System.Drawing.Color.Empty
        Me.pg7.BackGradientColor = System.Drawing.Color.Empty
        Me.pg7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pg7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pg7.DisabledForeColor = System.Drawing.Color.Empty
        Me.pg7.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.pg7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.pg7.GlowColor = System.Drawing.Color.Empty
        Me.pg7.HighlightColor = System.Drawing.Color.Empty
        Me.pg7.LineColor = System.Drawing.Color.Empty
        Me.pg7.LineGradientColor = System.Drawing.Color.Empty
        Me.pg7.LinkHoverColor = System.Drawing.Color.Empty
        Me.pg7.Location = New System.Drawing.Point(550, 15)
        Me.pg7.Name = "pg7"
        Me.pg7.OutlineColor = System.Drawing.Color.Empty
        Me.pg7.ShadowColor = System.Drawing.Color.Empty
        Me.pg7.Size = New System.Drawing.Size(60, 21)
        Me.pg7.TabIndex = 7
        Me.pg7.Text = "61 ms"
        Me.pg7.TextGradientColor = System.Drawing.Color.Empty
        Me.pg7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pg7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pg7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pg7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'os7
        '
        Me.os7.AnimationColor = System.Drawing.Color.Empty
        Me.os7.BackGradientColor = System.Drawing.Color.Empty
        Me.os7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.os7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.os7.DisabledForeColor = System.Drawing.Color.Empty
        Me.os7.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.os7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.os7.GlowColor = System.Drawing.Color.Empty
        Me.os7.HighlightColor = System.Drawing.Color.Empty
        Me.os7.LineColor = System.Drawing.Color.Empty
        Me.os7.LineGradientColor = System.Drawing.Color.Empty
        Me.os7.LinkHoverColor = System.Drawing.Color.Empty
        Me.os7.Location = New System.Drawing.Point(615, 15)
        Me.os7.Name = "os7"
        Me.os7.OutlineColor = System.Drawing.Color.Empty
        Me.os7.ShadowColor = System.Drawing.Color.Empty
        Me.os7.Size = New System.Drawing.Size(111, 21)
        Me.os7.TabIndex = 8
        Me.os7.Text = "Windows 11"
        Me.os7.TextGradientColor = System.Drawing.Color.Empty
        Me.os7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.os7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.os7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.os7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hov7
        '
        Me.hov7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hov7.ColorHover = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.hov7.ColorNone = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.hov7.CornerRadius = 10
        Me.hov7.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.hov7.FillHoverColor = System.Drawing.Color.Empty
        Me.hov7.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hov7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.hov7.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hov7.Location = New System.Drawing.Point(730, 11)
        Me.hov7.Name = "hov7"
        Me.hov7.Size = New System.Drawing.Size(82, 28)
        Me.hov7.TabIndex = 9
        Me.hov7.Text = "Manage"
        Me.hov7.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.hov7.TextHoverColor = System.Drawing.Color.Empty
        Me.hov7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hov7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hov7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hov7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPage
        '
        Me.lblPage.AnimationColor = System.Drawing.Color.Empty
        Me.lblPage.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPage.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPage.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPage.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPage.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPage.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblPage.GlowColor = System.Drawing.Color.Empty
        Me.lblPage.HighlightColor = System.Drawing.Color.Empty
        Me.lblPage.LineColor = System.Drawing.Color.Empty
        Me.lblPage.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPage.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPage.Location = New System.Drawing.Point(19, 517)
        Me.lblPage.Name = "lblPage"
        Me.lblPage.OutlineColor = System.Drawing.Color.Empty
        Me.lblPage.ShadowColor = System.Drawing.Color.Empty
        Me.lblPage.Size = New System.Drawing.Size(257, 17)
        Me.lblPage.TabIndex = 21
        Me.lblPage.Text = "Showing 8 of 150 machines"
        Me.lblPage.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPage.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPage.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPage.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPage.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pbSync
        '
        Me.pbSync.BackColor = System.Drawing.Color.Transparent
        Me.pbSync.BarColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pbSync.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pbSync.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pbSync.BorderRadius = 5
        Me.pbSync.BufferColor = System.Drawing.Color.Empty
        Me.pbSync.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pbSync.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pbSync.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pbSync.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pbSync.Location = New System.Drawing.Point(600, 521)
        Me.pbSync.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbSync.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pbSync.Name = "pbSync"
        Me.pbSync.Shimmer = True
        Me.pbSync.Size = New System.Drawing.Size(129, 9)
        Me.pbSync.TabIndex = 22
        Me.pbSync.TextColorOnBar = System.Drawing.Color.White
        Me.pbSync.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pbSync.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pbSync.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pbSync.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbSync.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.pbSync.Value = 100.0!
        '
        'lblSync
        '
        Me.lblSync.AnimationColor = System.Drawing.Color.Empty
        Me.lblSync.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSync.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSync.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSync.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSync.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSync.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblSync.GlowColor = System.Drawing.Color.Empty
        Me.lblSync.HighlightColor = System.Drawing.Color.Empty
        Me.lblSync.LineColor = System.Drawing.Color.Empty
        Me.lblSync.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSync.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSync.Location = New System.Drawing.Point(735, 517)
        Me.lblSync.Name = "lblSync"
        Me.lblSync.OutlineColor = System.Drawing.Color.Empty
        Me.lblSync.ShadowColor = System.Drawing.Color.Empty
        Me.lblSync.Size = New System.Drawing.Size(94, 17)
        Me.lblSync.TabIndex = 23
        Me.lblSync.Text = "Live sync"
        Me.lblSync.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblSync.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSync.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSync.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSync.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSync.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardSel
        '
        Me.cardSel.BackColor = System.Drawing.Color.Transparent
        Me.cardSel.BorderColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cardSel.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardSel.BorderRadius = 16
        Me.cardSel.Controls.Add(Me.lblSelT)
        Me.cardSel.Controls.Add(Me.plSel)
        Me.cardSel.Controls.Add(Me.avSel)
        Me.cardSel.Controls.Add(Me.lblSelN)
        Me.cardSel.Controls.Add(Me.lblSelI)
        Me.cardSel.Controls.Add(Me.lblSelU)
        Me.cardSel.Controls.Add(Me.rgCpu)
        Me.cardSel.Controls.Add(Me.rgRam)
        Me.cardSel.Controls.Add(Me.rgDisk)
        Me.cardSel.Controls.Add(Me.act0)
        Me.cardSel.Controls.Add(Me.act1)
        Me.cardSel.Controls.Add(Me.act2)
        Me.cardSel.Controls.Add(Me.act3)
        Me.cardSel.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.cardSel.FillGradientColor = System.Drawing.Color.Empty
        Me.cardSel.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardSel.HoverFillColor = System.Drawing.Color.Empty
        Me.cardSel.Location = New System.Drawing.Point(871, 10)
        Me.cardSel.Name = "cardSel"
        Me.cardSel.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardSel.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardSel.Size = New System.Drawing.Size(315, 291)
        Me.cardSel.TabIndex = 5
        '
        'lblSelT
        '
        Me.lblSelT.AnimationColor = System.Drawing.Color.Empty
        Me.lblSelT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSelT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSelT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSelT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSelT.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblSelT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblSelT.GlowColor = System.Drawing.Color.Empty
        Me.lblSelT.HighlightColor = System.Drawing.Color.Empty
        Me.lblSelT.LineColor = System.Drawing.Color.Empty
        Me.lblSelT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSelT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSelT.Location = New System.Drawing.Point(19, 10)
        Me.lblSelT.Name = "lblSelT"
        Me.lblSelT.OutlineColor = System.Drawing.Color.Empty
        Me.lblSelT.ShadowColor = System.Drawing.Color.Empty
        Me.lblSelT.Size = New System.Drawing.Size(214, 21)
        Me.lblSelT.TabIndex = 0
        Me.lblSelT.Text = "Selected machine"
        Me.lblSelT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSelT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSelT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSelT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSelT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'plSel
        '
        Me.plSel.AnimationColor = System.Drawing.Color.Empty
        Me.plSel.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(49, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.plSel.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.plSel.BorderRadius = 11
        Me.plSel.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.plSel.DisabledForeColor = System.Drawing.Color.Empty
        Me.plSel.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.plSel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.plSel.GlowColor = System.Drawing.Color.Empty
        Me.plSel.HighlightColor = System.Drawing.Color.Empty
        Me.plSel.LineColor = System.Drawing.Color.Empty
        Me.plSel.LineGradientColor = System.Drawing.Color.Empty
        Me.plSel.LinkHoverColor = System.Drawing.Color.Empty
        Me.plSel.Location = New System.Drawing.Point(231, 12)
        Me.plSel.Name = "plSel"
        Me.plSel.OutlineColor = System.Drawing.Color.Empty
        Me.plSel.ShadowColor = System.Drawing.Color.Empty
        Me.plSel.Size = New System.Drawing.Size(65, 19)
        Me.plSel.TabIndex = 1
        Me.plSel.Text = "Alert"
        Me.plSel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.plSel.TextGradientColor = System.Drawing.Color.Empty
        Me.plSel.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.plSel.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.plSel.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.plSel.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'avSel
        '
        Me.avSel.BackColor = System.Drawing.Color.Transparent
        Me.avSel.BadgeBorderColor = System.Drawing.Color.White
        Me.avSel.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avSel.BadgeTextColor = System.Drawing.Color.White
        Me.avSel.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avSel.BorderRadius = 9999
        Me.avSel.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avSel.CheckedRingColor = System.Drawing.Color.Empty
        Me.avSel.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avSel.Circular = True
        Me.avSel.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avSel.ClipImage = True
        Me.avSel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avSel.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avSel.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avSel.FillColor = System.Drawing.Color.Transparent
        Me.avSel.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.avSel.ForeColor = System.Drawing.Color.White
        Me.avSel.HoverColor = System.Drawing.Color.Transparent
        Me.avSel.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avSel.HoverRingColor = System.Drawing.Color.Empty
        Me.avSel.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avSel.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avSel.ImagePadding = 0
        Me.avSel.Location = New System.Drawing.Point(19, 43)
        Me.avSel.Name = "avSel"
        Me.avSel.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.avSel.PressedColor = System.Drawing.Color.Transparent
        Me.avSel.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avSel.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avSel.RingColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.avSel.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.avSel.RingThickness = 2
        Me.avSel.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avSel.Size = New System.Drawing.Size(55, 55)
        Me.avSel.TabIndex = 2
        Me.avSel.Text = "SV"
        Me.avSel.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avSel.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avSel.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avSel.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblSelN
        '
        Me.lblSelN.AnimationColor = System.Drawing.Color.Empty
        Me.lblSelN.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSelN.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSelN.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSelN.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSelN.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblSelN.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblSelN.GlowColor = System.Drawing.Color.Empty
        Me.lblSelN.HighlightColor = System.Drawing.Color.Empty
        Me.lblSelN.LineColor = System.Drawing.Color.Empty
        Me.lblSelN.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSelN.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSelN.Location = New System.Drawing.Point(84, 45)
        Me.lblSelN.Name = "lblSelN"
        Me.lblSelN.OutlineColor = System.Drawing.Color.Empty
        Me.lblSelN.ShadowColor = System.Drawing.Color.Empty
        Me.lblSelN.Size = New System.Drawing.Size(214, 23)
        Me.lblSelN.TabIndex = 3
        Me.lblSelN.Text = "SRV-DB-02"
        Me.lblSelN.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSelN.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSelN.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSelN.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSelN.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblSelI
        '
        Me.lblSelI.AnimationColor = System.Drawing.Color.Empty
        Me.lblSelI.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSelI.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSelI.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSelI.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSelI.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSelI.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblSelI.GlowColor = System.Drawing.Color.Empty
        Me.lblSelI.HighlightColor = System.Drawing.Color.Empty
        Me.lblSelI.LineColor = System.Drawing.Color.Empty
        Me.lblSelI.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSelI.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSelI.Location = New System.Drawing.Point(84, 69)
        Me.lblSelI.Name = "lblSelI"
        Me.lblSelI.OutlineColor = System.Drawing.Color.Empty
        Me.lblSelI.ShadowColor = System.Drawing.Color.Empty
        Me.lblSelI.Size = New System.Drawing.Size(214, 17)
        Me.lblSelI.TabIndex = 4
        Me.lblSelI.Text = "10.0.4.12  -  Ubuntu 22.04"
        Me.lblSelI.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSelI.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSelI.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSelI.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSelI.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblSelU
        '
        Me.lblSelU.AnimationColor = System.Drawing.Color.Empty
        Me.lblSelU.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSelU.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSelU.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSelU.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSelU.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSelU.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblSelU.GlowColor = System.Drawing.Color.Empty
        Me.lblSelU.HighlightColor = System.Drawing.Color.Empty
        Me.lblSelU.LineColor = System.Drawing.Color.Empty
        Me.lblSelU.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSelU.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSelU.Location = New System.Drawing.Point(84, 87)
        Me.lblSelU.Name = "lblSelU"
        Me.lblSelU.OutlineColor = System.Drawing.Color.Empty
        Me.lblSelU.ShadowColor = System.Drawing.Color.Empty
        Me.lblSelU.Size = New System.Drawing.Size(214, 17)
        Me.lblSelU.TabIndex = 5
        Me.lblSelU.Text = "Uptime 41 days 6 h"
        Me.lblSelU.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSelU.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSelU.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSelU.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSelU.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rgCpu
        '
        Me.rgCpu.BackColor = System.Drawing.Color.Transparent
        Me.rgCpu.BarColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.rgCpu.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.rgCpu.BufferColor = System.Drawing.Color.Empty
        Me.rgCpu.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rgCpu.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.rgCpu.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.rgCpu.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.rgCpu.InnerColor = System.Drawing.Color.Empty
        Me.rgCpu.Location = New System.Drawing.Point(19, 120)
        Me.rgCpu.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rgCpu.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.rgCpu.Name = "rgCpu"
        Me.rgCpu.Size = New System.Drawing.Size(72, 73)
        Me.rgCpu.SubText = "CPU"
        Me.rgCpu.SubTextColor = System.Drawing.Color.Empty
        Me.rgCpu.TabIndex = 6
        Me.rgCpu.Thickness = 6
        Me.rgCpu.TickColor = System.Drawing.Color.Empty
        Me.rgCpu.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rgCpu.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rgCpu.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rgCpu.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.rgCpu.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.rgCpu.Value = 92.0!
        '
        'rgRam
        '
        Me.rgRam.BackColor = System.Drawing.Color.Transparent
        Me.rgRam.BarColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.rgRam.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.rgRam.BufferColor = System.Drawing.Color.Empty
        Me.rgRam.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rgRam.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.rgRam.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.rgRam.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.rgRam.InnerColor = System.Drawing.Color.Empty
        Me.rgRam.Location = New System.Drawing.Point(122, 120)
        Me.rgRam.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rgRam.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.rgRam.Name = "rgRam"
        Me.rgRam.Size = New System.Drawing.Size(72, 73)
        Me.rgRam.SubText = "RAM"
        Me.rgRam.SubTextColor = System.Drawing.Color.Empty
        Me.rgRam.TabIndex = 7
        Me.rgRam.Thickness = 6
        Me.rgRam.TickColor = System.Drawing.Color.Empty
        Me.rgRam.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rgRam.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rgRam.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rgRam.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.rgRam.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.rgRam.Value = 68.0!
        '
        'rgDisk
        '
        Me.rgDisk.BackColor = System.Drawing.Color.Transparent
        Me.rgDisk.BarColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.rgDisk.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.rgDisk.BufferColor = System.Drawing.Color.Empty
        Me.rgDisk.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rgDisk.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.rgDisk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.rgDisk.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.rgDisk.InnerColor = System.Drawing.Color.Empty
        Me.rgDisk.Location = New System.Drawing.Point(225, 120)
        Me.rgDisk.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rgDisk.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.rgDisk.Name = "rgDisk"
        Me.rgDisk.Size = New System.Drawing.Size(72, 73)
        Me.rgDisk.SubText = "Disk"
        Me.rgDisk.SubTextColor = System.Drawing.Color.Empty
        Me.rgDisk.TabIndex = 8
        Me.rgDisk.Thickness = 6
        Me.rgDisk.TickColor = System.Drawing.Color.Empty
        Me.rgDisk.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rgDisk.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rgDisk.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rgDisk.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.rgDisk.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.rgDisk.Value = 41.0!
        '
        'act0
        '
        Me.act0.BackColor = System.Drawing.Color.Transparent
        Me.act0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.act0.BorderRadius = 11
        Me.act0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.act0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.act0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.act0.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.act0.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.act0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.act0.ForeColor = System.Drawing.Color.White
        Me.act0.HoverColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.act0.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.act0.HoverTextColor = System.Drawing.Color.Empty
        Me.act0.Location = New System.Drawing.Point(19, 205)
        Me.act0.Name = "act0"
        Me.act0.PressedColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(147, Byte), Integer))
        Me.act0.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(147, Byte), Integer))
        Me.act0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.act0.Size = New System.Drawing.Size(141, 35)
        Me.act0.TabIndex = 9
        Me.act0.Text = "Restart"
        Me.act0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.act0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.act0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.act0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'act1
        '
        Me.act1.BackColor = System.Drawing.Color.Transparent
        Me.act1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.act1.BorderRadius = 11
        Me.act1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.act1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.act1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.act1.FillColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.act1.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.act1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.act1.ForeColor = System.Drawing.Color.White
        Me.act1.HoverColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.act1.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.act1.HoverTextColor = System.Drawing.Color.Empty
        Me.act1.Location = New System.Drawing.Point(165, 205)
        Me.act1.Name = "act1"
        Me.act1.PressedColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.act1.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.act1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.act1.Size = New System.Drawing.Size(141, 35)
        Me.act1.TabIndex = 10
        Me.act1.Text = "Lock"
        Me.act1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.act1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.act1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.act1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'act2
        '
        Me.act2.BackColor = System.Drawing.Color.Transparent
        Me.act2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.act2.BorderRadius = 11
        Me.act2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.act2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.act2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.act2.FillColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.act2.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.act2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.act2.ForeColor = System.Drawing.Color.White
        Me.act2.HoverColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.act2.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.act2.HoverTextColor = System.Drawing.Color.Empty
        Me.act2.Location = New System.Drawing.Point(19, 246)
        Me.act2.Name = "act2"
        Me.act2.PressedColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.act2.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.act2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.act2.Size = New System.Drawing.Size(141, 35)
        Me.act2.TabIndex = 11
        Me.act2.Text = "Message"
        Me.act2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.act2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.act2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.act2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'act3
        '
        Me.act3.BackColor = System.Drawing.Color.Transparent
        Me.act3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.act3.BorderRadius = 11
        Me.act3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.act3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.act3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.act3.FillColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.act3.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.act3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.act3.ForeColor = System.Drawing.Color.White
        Me.act3.HoverColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(143, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.act3.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.act3.HoverTextColor = System.Drawing.Color.Empty
        Me.act3.Location = New System.Drawing.Point(165, 246)
        Me.act3.Name = "act3"
        Me.act3.PressedColor = System.Drawing.Color.FromArgb(CType(CType(144, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(76, Byte), Integer))
        Me.act3.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.act3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.act3.Size = New System.Drawing.Size(141, 35)
        Me.act3.TabIndex = 12
        Me.act3.Text = "Shutdown"
        Me.act3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.act3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.act3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.act3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardTerm
        '
        Me.cardTerm.BackColor = System.Drawing.Color.Transparent
        Me.cardTerm.BorderColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cardTerm.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardTerm.BorderRadius = 16
        Me.cardTerm.Controls.Add(Me.lblTermT)
        Me.cardTerm.Controls.Add(Me.plTerm)
        Me.cardTerm.Controls.Add(Me.txtTerm)
        Me.cardTerm.Controls.Add(Me.txtCmd)
        Me.cardTerm.Controls.Add(Me.btnRun)
        Me.cardTerm.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.cardTerm.FillGradientColor = System.Drawing.Color.Empty
        Me.cardTerm.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardTerm.HoverFillColor = System.Drawing.Color.Empty
        Me.cardTerm.Location = New System.Drawing.Point(871, 315)
        Me.cardTerm.Name = "cardTerm"
        Me.cardTerm.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardTerm.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardTerm.Size = New System.Drawing.Size(315, 340)
        Me.cardTerm.TabIndex = 6
        '
        'lblTermT
        '
        Me.lblTermT.AnimationColor = System.Drawing.Color.Empty
        Me.lblTermT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTermT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTermT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTermT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTermT.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblTermT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblTermT.GlowColor = System.Drawing.Color.Empty
        Me.lblTermT.HighlightColor = System.Drawing.Color.Empty
        Me.lblTermT.LineColor = System.Drawing.Color.Empty
        Me.lblTermT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTermT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTermT.Location = New System.Drawing.Point(19, 10)
        Me.lblTermT.Name = "lblTermT"
        Me.lblTermT.OutlineColor = System.Drawing.Color.Empty
        Me.lblTermT.ShadowColor = System.Drawing.Color.Empty
        Me.lblTermT.Size = New System.Drawing.Size(214, 21)
        Me.lblTermT.TabIndex = 0
        Me.lblTermT.Text = "Terminal"
        Me.lblTermT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTermT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTermT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTermT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTermT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'plTerm
        '
        Me.plTerm.AnimationColor = System.Drawing.Color.Empty
        Me.plTerm.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.plTerm.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.plTerm.BorderRadius = 11
        Me.plTerm.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.plTerm.DisabledForeColor = System.Drawing.Color.Empty
        Me.plTerm.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.plTerm.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.plTerm.GlowColor = System.Drawing.Color.Empty
        Me.plTerm.HighlightColor = System.Drawing.Color.Empty
        Me.plTerm.LineColor = System.Drawing.Color.Empty
        Me.plTerm.LineGradientColor = System.Drawing.Color.Empty
        Me.plTerm.LinkHoverColor = System.Drawing.Color.Empty
        Me.plTerm.Location = New System.Drawing.Point(214, 12)
        Me.plTerm.Name = "plTerm"
        Me.plTerm.OutlineColor = System.Drawing.Color.Empty
        Me.plTerm.ShadowColor = System.Drawing.Color.Empty
        Me.plTerm.Size = New System.Drawing.Size(82, 19)
        Me.plTerm.TabIndex = 1
        Me.plTerm.Text = "Secure"
        Me.plTerm.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.plTerm.TextGradientColor = System.Drawing.Color.Empty
        Me.plTerm.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.plTerm.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.plTerm.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.plTerm.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'txtTerm
        '
        Me.txtTerm.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtTerm.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtTerm.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtTerm.CornerRadius = 10
        Me.txtTerm.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.txtTerm.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtTerm.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtTerm.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtTerm.FocusFillColor = System.Drawing.Color.Empty
        Me.txtTerm.Font = New System.Drawing.Font("Consolas", 9.5!)
        Me.txtTerm.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtTerm.HelperColor = System.Drawing.Color.Empty
        Me.txtTerm.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtTerm.HoverFillColor = System.Drawing.Color.Empty
        Me.txtTerm.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtTerm.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtTerm.Location = New System.Drawing.Point(14, 40)
        Me.txtTerm.Multiline = True
        Me.txtTerm.Name = "txtTerm"
        Me.txtTerm.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtTerm.ReadOnly = True
        Me.txtTerm.Size = New System.Drawing.Size(288, 231)
        Me.txtTerm.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtTerm.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtTerm.TabIndex = 2
        Me.txtTerm.Text = resources.GetString("txtTerm.Text")
        Me.txtTerm.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtTerm.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtTerm.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtTerm.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtTerm.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'txtCmd
        '
        Me.txtCmd.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtCmd.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtCmd.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtCmd.CornerRadius = 10
        Me.txtCmd.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.txtCmd.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtCmd.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtCmd.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtCmd.FocusFillColor = System.Drawing.Color.Empty
        Me.txtCmd.FocusGlow = True
        Me.txtCmd.Font = New System.Drawing.Font("Consolas", 10.0!)
        Me.txtCmd.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtCmd.HelperColor = System.Drawing.Color.Empty
        Me.txtCmd.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtCmd.HoverFillColor = System.Drawing.Color.Empty
        Me.txtCmd.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtCmd.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtCmd.LeftIcon = monstermcGuiDll.MTextIcon.Edit
        Me.txtCmd.Location = New System.Drawing.Point(14, 283)
        Me.txtCmd.Name = "txtCmd"
        Me.txtCmd.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtCmd.PlaceholderText = "Type a command"
        Me.txtCmd.Size = New System.Drawing.Size(204, 35)
        Me.txtCmd.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtCmd.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtCmd.TabIndex = 3
        Me.txtCmd.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtCmd.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtCmd.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtCmd.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtCmd.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'btnRun
        '
        Me.btnRun.BackColor = System.Drawing.Color.Transparent
        Me.btnRun.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnRun.BorderRadius = 10
        Me.btnRun.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnRun.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnRun.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnRun.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnRun.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnRun.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnRun.ForeColor = System.Drawing.Color.White
        Me.btnRun.HoverColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnRun.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnRun.HoverTextColor = System.Drawing.Color.Empty
        Me.btnRun.Location = New System.Drawing.Point(225, 283)
        Me.btnRun.Name = "btnRun"
        Me.btnRun.PressedColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.btnRun.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.btnRun.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnRun.Size = New System.Drawing.Size(77, 35)
        Me.btnRun.TabIndex = 4
        Me.btnRun.Text = "Run"
        Me.btnRun.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnRun.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnRun.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnRun.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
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
        'FormRemoteAdminTool
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(12, Byte), Integer), CType(CType(22, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1200, 711)
        Me.Controls.Add(Me.bg)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormRemoteAdminTool"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Remote Admin Tool"
        Me.bg.ResumeLayout(False)
        Me.header.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.st0.ResumeLayout(False)
        Me.st1.ResumeLayout(False)
        Me.st2.ResumeLayout(False)
        Me.st3.ResumeLayout(False)
        Me.cardFleet.ResumeLayout(False)
        Me.mr0.ResumeLayout(False)
        Me.mr1.ResumeLayout(False)
        Me.mr2.ResumeLayout(False)
        Me.mr3.ResumeLayout(False)
        Me.mr4.ResumeLayout(False)
        Me.mr5.ResumeLayout(False)
        Me.mr6.ResumeLayout(False)
        Me.mr7.ResumeLayout(False)
        Me.cardSel.ResumeLayout(False)
        Me.cardTerm.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents bg As monstermcGuiDll.MGradientPanel
    Friend WithEvents header As monstermcGuiDll.MPanel
    Friend WithEvents avBrand As monstermcGuiDll.MCircleButton
    Friend WithEvents lblBrand As monstermcGuiDll.MLabel
    Friend WithEvents tab0 As monstermcGuiDll.MChip
    Friend WithEvents tab1 As monstermcGuiDll.MChip
    Friend WithEvents tab2 As monstermcGuiDll.MChip
    Friend WithEvents tab3 As monstermcGuiDll.MChip
    Friend WithEvents tab4 As monstermcGuiDll.MChip
    Friend WithEvents pillAdmin As monstermcGuiDll.MLabel
    Friend WithEvents ctlBox As monstermcGuiDll.MControlBox
    Friend WithEvents pnlRoot As monstermcGuiDll.MContainer
    Friend WithEvents st0 As monstermcGuiDll.MPanel
    Friend WithEvents stT0 As monstermcGuiDll.MLabel
    Friend WithEvents stV0 As monstermcGuiDll.MLabel
    Friend WithEvents stS0 As monstermcGuiDll.MLabel
    Friend WithEvents stR0 As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents st1 As monstermcGuiDll.MPanel
    Friend WithEvents stT1 As monstermcGuiDll.MLabel
    Friend WithEvents stV1 As monstermcGuiDll.MLabel
    Friend WithEvents stS1 As monstermcGuiDll.MLabel
    Friend WithEvents stR1 As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents st2 As monstermcGuiDll.MPanel
    Friend WithEvents stT2 As monstermcGuiDll.MLabel
    Friend WithEvents stV2 As monstermcGuiDll.MLabel
    Friend WithEvents stS2 As monstermcGuiDll.MLabel
    Friend WithEvents stR2 As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents st3 As monstermcGuiDll.MPanel
    Friend WithEvents stT3 As monstermcGuiDll.MLabel
    Friend WithEvents stV3 As monstermcGuiDll.MLabel
    Friend WithEvents stS3 As monstermcGuiDll.MLabel
    Friend WithEvents stR3 As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents cardFleet As monstermcGuiDll.MPanel
    Friend WithEvents lblFleetT As monstermcGuiDll.MLabel
    Friend WithEvents txtFilter As monstermcGuiDll.MTextBox
    Friend WithEvents chipF0 As monstermcGuiDll.MChip
    Friend WithEvents chipF1 As monstermcGuiDll.MChip
    Friend WithEvents chipF2 As monstermcGuiDll.MChip
    Friend WithEvents chipF3 As monstermcGuiDll.MChip
    Friend WithEvents sepFleet As monstermcGuiDll.MHSeparator
    Friend WithEvents hd0 As monstermcGuiDll.MLabel
    Friend WithEvents hd1 As monstermcGuiDll.MLabel
    Friend WithEvents hd2 As monstermcGuiDll.MLabel
    Friend WithEvents hd3 As monstermcGuiDll.MLabel
    Friend WithEvents hd4 As monstermcGuiDll.MLabel
    Friend WithEvents hd5 As monstermcGuiDll.MLabel
    Friend WithEvents mr0 As monstermcGuiDll.MPanel
    Friend WithEvents av0 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm0 As monstermcGuiDll.MLabel
    Friend WithEvents sb0 As monstermcGuiDll.MLabel
    Friend WithEvents pl0 As monstermcGuiDll.MLabel
    Friend WithEvents cpu0 As monstermcGuiDll.MProgressBar
    Friend WithEvents cl0 As monstermcGuiDll.MLabel
    Friend WithEvents rm0 As monstermcGuiDll.MLabel
    Friend WithEvents pg0 As monstermcGuiDll.MLabel
    Friend WithEvents os0 As monstermcGuiDll.MLabel
    Friend WithEvents hov0 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents mr1 As monstermcGuiDll.MPanel
    Friend WithEvents av1 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm1 As monstermcGuiDll.MLabel
    Friend WithEvents sb1 As monstermcGuiDll.MLabel
    Friend WithEvents pl1 As monstermcGuiDll.MLabel
    Friend WithEvents cpu1 As monstermcGuiDll.MProgressBar
    Friend WithEvents cl1 As monstermcGuiDll.MLabel
    Friend WithEvents rm1 As monstermcGuiDll.MLabel
    Friend WithEvents pg1 As monstermcGuiDll.MLabel
    Friend WithEvents os1 As monstermcGuiDll.MLabel
    Friend WithEvents hov1 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents mr2 As monstermcGuiDll.MPanel
    Friend WithEvents av2 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm2 As monstermcGuiDll.MLabel
    Friend WithEvents sb2 As monstermcGuiDll.MLabel
    Friend WithEvents pl2 As monstermcGuiDll.MLabel
    Friend WithEvents cpu2 As monstermcGuiDll.MProgressBar
    Friend WithEvents cl2 As monstermcGuiDll.MLabel
    Friend WithEvents rm2 As monstermcGuiDll.MLabel
    Friend WithEvents pg2 As monstermcGuiDll.MLabel
    Friend WithEvents os2 As monstermcGuiDll.MLabel
    Friend WithEvents hov2 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents mr3 As monstermcGuiDll.MPanel
    Friend WithEvents av3 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm3 As monstermcGuiDll.MLabel
    Friend WithEvents sb3 As monstermcGuiDll.MLabel
    Friend WithEvents pl3 As monstermcGuiDll.MLabel
    Friend WithEvents cpu3 As monstermcGuiDll.MProgressBar
    Friend WithEvents cl3 As monstermcGuiDll.MLabel
    Friend WithEvents rm3 As monstermcGuiDll.MLabel
    Friend WithEvents pg3 As monstermcGuiDll.MLabel
    Friend WithEvents os3 As monstermcGuiDll.MLabel
    Friend WithEvents hov3 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents mr4 As monstermcGuiDll.MPanel
    Friend WithEvents av4 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm4 As monstermcGuiDll.MLabel
    Friend WithEvents sb4 As monstermcGuiDll.MLabel
    Friend WithEvents pl4 As monstermcGuiDll.MLabel
    Friend WithEvents cpu4 As monstermcGuiDll.MProgressBar
    Friend WithEvents cl4 As monstermcGuiDll.MLabel
    Friend WithEvents rm4 As monstermcGuiDll.MLabel
    Friend WithEvents pg4 As monstermcGuiDll.MLabel
    Friend WithEvents os4 As monstermcGuiDll.MLabel
    Friend WithEvents hov4 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents mr5 As monstermcGuiDll.MPanel
    Friend WithEvents av5 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm5 As monstermcGuiDll.MLabel
    Friend WithEvents sb5 As monstermcGuiDll.MLabel
    Friend WithEvents pl5 As monstermcGuiDll.MLabel
    Friend WithEvents cpu5 As monstermcGuiDll.MProgressBar
    Friend WithEvents cl5 As monstermcGuiDll.MLabel
    Friend WithEvents rm5 As monstermcGuiDll.MLabel
    Friend WithEvents pg5 As monstermcGuiDll.MLabel
    Friend WithEvents os5 As monstermcGuiDll.MLabel
    Friend WithEvents hov5 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents mr6 As monstermcGuiDll.MPanel
    Friend WithEvents av6 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm6 As monstermcGuiDll.MLabel
    Friend WithEvents sb6 As monstermcGuiDll.MLabel
    Friend WithEvents pl6 As monstermcGuiDll.MLabel
    Friend WithEvents cpu6 As monstermcGuiDll.MProgressBar
    Friend WithEvents cl6 As monstermcGuiDll.MLabel
    Friend WithEvents rm6 As monstermcGuiDll.MLabel
    Friend WithEvents pg6 As monstermcGuiDll.MLabel
    Friend WithEvents os6 As monstermcGuiDll.MLabel
    Friend WithEvents hov6 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents mr7 As monstermcGuiDll.MPanel
    Friend WithEvents av7 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm7 As monstermcGuiDll.MLabel
    Friend WithEvents sb7 As monstermcGuiDll.MLabel
    Friend WithEvents pl7 As monstermcGuiDll.MLabel
    Friend WithEvents cpu7 As monstermcGuiDll.MProgressBar
    Friend WithEvents cl7 As monstermcGuiDll.MLabel
    Friend WithEvents rm7 As monstermcGuiDll.MLabel
    Friend WithEvents pg7 As monstermcGuiDll.MLabel
    Friend WithEvents os7 As monstermcGuiDll.MLabel
    Friend WithEvents hov7 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents lblPage As monstermcGuiDll.MLabel
    Friend WithEvents pbSync As monstermcGuiDll.MProgressBar
    Friend WithEvents lblSync As monstermcGuiDll.MLabel
    Friend WithEvents cardSel As monstermcGuiDll.MPanel
    Friend WithEvents lblSelT As monstermcGuiDll.MLabel
    Friend WithEvents plSel As monstermcGuiDll.MLabel
    Friend WithEvents avSel As monstermcGuiDll.MCircleButton
    Friend WithEvents lblSelN As monstermcGuiDll.MLabel
    Friend WithEvents lblSelI As monstermcGuiDll.MLabel
    Friend WithEvents lblSelU As monstermcGuiDll.MLabel
    Friend WithEvents rgCpu As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents rgRam As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents rgDisk As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents act0 As monstermcGuiDll.MGradientButton
    Friend WithEvents act1 As monstermcGuiDll.MGradientButton
    Friend WithEvents act2 As monstermcGuiDll.MGradientButton
    Friend WithEvents act3 As monstermcGuiDll.MGradientButton
    Friend WithEvents cardTerm As monstermcGuiDll.MPanel
    Friend WithEvents lblTermT As monstermcGuiDll.MLabel
    Friend WithEvents plTerm As monstermcGuiDll.MLabel
    Friend WithEvents txtTerm As monstermcGuiDll.MTextBox
    Friend WithEvents txtCmd As monstermcGuiDll.MTextBox
    Friend WithEvents btnRun As monstermcGuiDll.MGradientButton
    Friend WithEvents shadow As monstermcGuiDll.MShadowForm
    Friend WithEvents resizer As monstermcGuiDll.MResizeForm
    Friend WithEvents dragger As monstermcGuiDll.MDragControl
    Friend WithEvents closer As monstermcGuiDll.MCloseForm
End Class