' monstermcGui Test Desgin Libary - Design 06: "Remote Tool" (dark, frameless, no theme frame)
' Window chrome is built from standalone components: MGradientPanel + MPanel header + MControlBox + MShadowForm + MResizeForm + MDragControl + MCloseForm.
' Add a Form named FormRemoteTool and replace its Designer file with this one.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormRemoteTool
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
        Dim MComboItem4 As monstermcGuiDll.MComboItem = New monstermcGuiDll.MComboItem()
        Me.bg = New monstermcGuiDll.MGradientPanel()
        Me.header = New monstermcGuiDll.MPanel()
        Me.avBrand = New monstermcGuiDll.MCircleButton()
        Me.lblBrand = New monstermcGuiDll.MLabel()
        Me.tab0 = New monstermcGuiDll.MChip()
        Me.tab1 = New monstermcGuiDll.MChip()
        Me.tab2 = New monstermcGuiDll.MChip()
        Me.tab3 = New monstermcGuiDll.MChip()
        Me.ctlBox = New monstermcGuiDll.MControlBox()
        Me.pnlRoot = New monstermcGuiDll.MContainer()
        Me.cardDev = New monstermcGuiDll.MPanel()
        Me.lblDevT = New monstermcGuiDll.MLabel()
        Me.lblDevN = New monstermcGuiDll.MLabel()
        Me.lblIdCap = New monstermcGuiDll.MLabel()
        Me.lblId = New monstermcGuiDll.MLabel()
        Me.lblPwCap = New monstermcGuiDll.MLabel()
        Me.txtPw = New monstermcGuiDll.MTextBox()
        Me.btnCopy = New monstermcGuiDll.MGradientButton()
        Me.btnNewPw = New monstermcGuiDll.MGradientButton()
        Me.indReady = New monstermcGuiDll.MProgressIndicator()
        Me.lblReady = New monstermcGuiDll.MLabel()
        Me.cardPerm = New monstermcGuiDll.MPanel()
        Me.lblPermT = New monstermcGuiDll.MLabel()
        Me.sepPerm = New monstermcGuiDll.MHSeparator()
        Me.lblPm0 = New monstermcGuiDll.MLabel()
        Me.swPm0 = New monstermcGuiDll.MToggleSwitch()
        Me.lblPm1 = New monstermcGuiDll.MLabel()
        Me.swPm1 = New monstermcGuiDll.MToggleSwitch()
        Me.lblPm2 = New monstermcGuiDll.MLabel()
        Me.swPm2 = New monstermcGuiDll.MToggleSwitch()
        Me.lblPm3 = New monstermcGuiDll.MLabel()
        Me.swPm3 = New monstermcGuiDll.MToggleSwitch()
        Me.lblPm4 = New monstermcGuiDll.MLabel()
        Me.swPm4 = New monstermcGuiDll.MToggleSwitch()
        Me.lblPm5 = New monstermcGuiDll.MLabel()
        Me.swPm5 = New monstermcGuiDll.MToggleSwitch()
        Me.cardConn = New monstermcGuiDll.MPanel()
        Me.lblConT = New monstermcGuiDll.MLabel()
        Me.sepCon = New monstermcGuiDll.MHSeparator()
        Me.txtRemote = New monstermcGuiDll.MTextBox()
        Me.txtRemotePw = New monstermcGuiDll.MTextBox()
        Me.cmbMode = New monstermcGuiDll.MComboBox()
        Me.lblQual = New monstermcGuiDll.MLabel()
        Me.rdoQ0 = New monstermcGuiDll.MRadioButton()
        Me.rdoQ1 = New monstermcGuiDll.MRadioButton()
        Me.rdoQ2 = New monstermcGuiDll.MRadioButton()
        Me.chkRem = New monstermcGuiDll.MCheckBox()
        Me.btnConnect = New monstermcGuiDll.MGradientButton()
        Me.cardRecent = New monstermcGuiDll.MPanel()
        Me.lblRecT = New monstermcGuiDll.MLabel()
        Me.rec0 = New monstermcGuiDll.MPanel()
        Me.avRec0 = New monstermcGuiDll.MCircleButton()
        Me.nmRec0 = New monstermcGuiDll.MLabel()
        Me.idRec0 = New monstermcGuiDll.MLabel()
        Me.hovRec0 = New monstermcGuiDll.MButtonHoverEffect()
        Me.rec1 = New monstermcGuiDll.MPanel()
        Me.avRec1 = New monstermcGuiDll.MCircleButton()
        Me.nmRec1 = New monstermcGuiDll.MLabel()
        Me.idRec1 = New monstermcGuiDll.MLabel()
        Me.hovRec1 = New monstermcGuiDll.MButtonHoverEffect()
        Me.rec2 = New monstermcGuiDll.MPanel()
        Me.avRec2 = New monstermcGuiDll.MCircleButton()
        Me.nmRec2 = New monstermcGuiDll.MLabel()
        Me.idRec2 = New monstermcGuiDll.MLabel()
        Me.hovRec2 = New monstermcGuiDll.MButtonHoverEffect()
        Me.rec3 = New monstermcGuiDll.MPanel()
        Me.avRec3 = New monstermcGuiDll.MCircleButton()
        Me.nmRec3 = New monstermcGuiDll.MLabel()
        Me.idRec3 = New monstermcGuiDll.MLabel()
        Me.hovRec3 = New monstermcGuiDll.MButtonHoverEffect()
        Me.cardScreen = New monstermcGuiDll.MPanel()
        Me.lblScrT = New monstermcGuiDll.MLabel()
        Me.lblScrSt = New monstermcGuiDll.MLabel()
        Me.screen = New monstermcGuiDll.MPanel()
        Me.indScreen = New monstermcGuiDll.MProgressIndicator()
        Me.lblScreen = New monstermcGuiDll.MLabel()
        Me.lblScreen2 = New monstermcGuiDll.MLabel()
        Me.cardTool = New monstermcGuiDll.MPanel()
        Me.lblToolT = New monstermcGuiDll.MLabel()
        Me.tool0 = New monstermcGuiDll.MCircleButton()
        Me.tool1 = New monstermcGuiDll.MCircleButton()
        Me.tool2 = New monstermcGuiDll.MCircleButton()
        Me.tool3 = New monstermcGuiDll.MCircleButton()
        Me.tool4 = New monstermcGuiDll.MCircleButton()
        Me.tool5 = New monstermcGuiDll.MCircleButton()
        Me.cardHealth = New monstermcGuiDll.MPanel()
        Me.lblHeT = New monstermcGuiDll.MLabel()
        Me.gaPing = New monstermcGuiDll.MRadialGauge()
        Me.tmSession = New monstermcGuiDll.MTimerDisplay()
        Me.lblUp = New monstermcGuiDll.MLabel()
        Me.pbUp = New monstermcGuiDll.MProgressBar()
        Me.lblDown = New monstermcGuiDll.MLabel()
        Me.pbDown = New monstermcGuiDll.MProgressBar()
        Me.lblFps = New monstermcGuiDll.MLabel()
        Me.tbFps = New monstermcGuiDll.MTrackBar()
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.bg.SuspendLayout()
        Me.header.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.cardDev.SuspendLayout()
        Me.cardPerm.SuspendLayout()
        Me.cardConn.SuspendLayout()
        Me.cardRecent.SuspendLayout()
        Me.rec0.SuspendLayout()
        Me.rec1.SuspendLayout()
        Me.rec2.SuspendLayout()
        Me.rec3.SuspendLayout()
        Me.cardScreen.SuspendLayout()
        Me.screen.SuspendLayout()
        Me.cardTool.SuspendLayout()
        Me.cardHealth.SuspendLayout()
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
        Me.bg.EndColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(18, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.bg.GradientAngle = 135.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bg.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bg.Size = New System.Drawing.Size(1011, 659)
        Me.bg.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bg.StartColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(16, Byte), Integer), CType(CType(26, Byte), Integer))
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
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.Elevation = 2
        Me.header.FillColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.header.FillGradientColor = System.Drawing.Color.Empty
        Me.header.HoverBorderColor = System.Drawing.Color.Empty
        Me.header.HoverFillColor = System.Drawing.Color.Empty
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.header.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.header.ShowShadow = True
        Me.header.Size = New System.Drawing.Size(1011, 49)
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
        Me.avBrand.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.avBrand.PressedColor = System.Drawing.Color.Transparent
        Me.avBrand.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avBrand.RingColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.avBrand.RingThickness = 2
        Me.avBrand.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.Size = New System.Drawing.Size(38, 38)
        Me.avBrand.TabIndex = 0
        Me.avBrand.Text = "R"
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
        Me.lblBrand.Size = New System.Drawing.Size(129, 31)
        Me.lblBrand.TabIndex = 1
        Me.lblBrand.Text = "RemoteX"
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
        Me.tab0.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.tab0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab0.ForeColor = System.Drawing.Color.White
        Me.tab0.HoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(76, Byte), Integer))
        Me.tab0.ImageSize = 18
        Me.tab0.ImageSpacing = 6
        Me.tab0.Location = New System.Drawing.Point(257, 11)
        Me.tab0.Name = "tab0"
        Me.tab0.PressedColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.tab0.Selected = True
        Me.tab0.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab0.SelectedTextColor = System.Drawing.Color.White
        Me.tab0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab0.Size = New System.Drawing.Size(86, 28)
        Me.tab0.TabIndex = 2
        Me.tab0.Text = "Remote"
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
        Me.tab1.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.tab1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab1.ForeColor = System.Drawing.Color.White
        Me.tab1.HoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(76, Byte), Integer))
        Me.tab1.ImageSize = 18
        Me.tab1.ImageSpacing = 6
        Me.tab1.Location = New System.Drawing.Point(350, 11)
        Me.tab1.Name = "tab1"
        Me.tab1.PressedColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.tab1.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab1.SelectedTextColor = System.Drawing.Color.White
        Me.tab1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab1.Size = New System.Drawing.Size(86, 28)
        Me.tab1.TabIndex = 3
        Me.tab1.Text = "Files"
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
        Me.tab2.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.tab2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab2.ForeColor = System.Drawing.Color.White
        Me.tab2.HoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(76, Byte), Integer))
        Me.tab2.ImageSize = 18
        Me.tab2.ImageSpacing = 6
        Me.tab2.Location = New System.Drawing.Point(442, 11)
        Me.tab2.Name = "tab2"
        Me.tab2.PressedColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.tab2.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab2.SelectedTextColor = System.Drawing.Color.White
        Me.tab2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab2.Size = New System.Drawing.Size(86, 28)
        Me.tab2.TabIndex = 4
        Me.tab2.Text = "Chat"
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
        Me.tab3.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.tab3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab3.ForeColor = System.Drawing.Color.White
        Me.tab3.HoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(76, Byte), Integer))
        Me.tab3.ImageSize = 18
        Me.tab3.ImageSpacing = 6
        Me.tab3.Location = New System.Drawing.Point(535, 11)
        Me.tab3.Name = "tab3"
        Me.tab3.PressedColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.tab3.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab3.SelectedTextColor = System.Drawing.Color.White
        Me.tab3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab3.Size = New System.Drawing.Size(86, 28)
        Me.tab3.TabIndex = 5
        Me.tab3.Text = "Settings"
        Me.tab3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tab3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tab3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tab3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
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
        Me.ctlBox.Location = New System.Drawing.Point(883, 7)
        Me.ctlBox.MaximizeDotColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ctlBox.MinimizeDotColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(188, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.ctlBox.Name = "ctlBox"
        Me.ctlBox.OutlineColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.ctlBox.PressedColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ctlBox.ShowMaximize = False
        Me.ctlBox.Size = New System.Drawing.Size(45, 35)
        Me.ctlBox.TabIndex = 6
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
        Me.pnlRoot.Controls.Add(Me.cardDev)
        Me.pnlRoot.Controls.Add(Me.cardPerm)
        Me.pnlRoot.Controls.Add(Me.cardConn)
        Me.pnlRoot.Controls.Add(Me.cardRecent)
        Me.pnlRoot.Controls.Add(Me.cardScreen)
        Me.pnlRoot.Controls.Add(Me.cardTool)
        Me.pnlRoot.Controls.Add(Me.cardHealth)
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
        Me.pnlRoot.Size = New System.Drawing.Size(1011, 610)
        Me.pnlRoot.TabIndex = 1
        '
        'cardDev
        '
        Me.cardDev.BackColor = System.Drawing.Color.Transparent
        Me.cardDev.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardDev.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardDev.BorderRadius = 18
        Me.cardDev.Controls.Add(Me.lblDevT)
        Me.cardDev.Controls.Add(Me.lblDevN)
        Me.cardDev.Controls.Add(Me.lblIdCap)
        Me.cardDev.Controls.Add(Me.lblId)
        Me.cardDev.Controls.Add(Me.lblPwCap)
        Me.cardDev.Controls.Add(Me.txtPw)
        Me.cardDev.Controls.Add(Me.btnCopy)
        Me.cardDev.Controls.Add(Me.btnNewPw)
        Me.cardDev.Controls.Add(Me.indReady)
        Me.cardDev.Controls.Add(Me.lblReady)
        Me.cardDev.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.cardDev.FillGradientColor = System.Drawing.Color.Empty
        Me.cardDev.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardDev.HoverFillColor = System.Drawing.Color.Empty
        Me.cardDev.Location = New System.Drawing.Point(14, 10)
        Me.cardDev.Name = "cardDev"
        Me.cardDev.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardDev.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardDev.Size = New System.Drawing.Size(322, 283)
        Me.cardDev.TabIndex = 0
        '
        'lblDevT
        '
        Me.lblDevT.AnimationColor = System.Drawing.Color.Empty
        Me.lblDevT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDevT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDevT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDevT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDevT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblDevT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblDevT.GlowColor = System.Drawing.Color.Empty
        Me.lblDevT.HighlightColor = System.Drawing.Color.Empty
        Me.lblDevT.LineColor = System.Drawing.Color.Empty
        Me.lblDevT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDevT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDevT.Location = New System.Drawing.Point(19, 12)
        Me.lblDevT.Name = "lblDevT"
        Me.lblDevT.OutlineColor = System.Drawing.Color.Empty
        Me.lblDevT.ShadowColor = System.Drawing.Color.Empty
        Me.lblDevT.Size = New System.Drawing.Size(206, 23)
        Me.lblDevT.TabIndex = 0
        Me.lblDevT.Text = "This device"
        Me.lblDevT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDevT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDevT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDevT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDevT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblDevN
        '
        Me.lblDevN.AnimationColor = System.Drawing.Color.Empty
        Me.lblDevN.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDevN.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDevN.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDevN.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDevN.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDevN.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.lblDevN.GlowColor = System.Drawing.Color.Empty
        Me.lblDevN.HighlightColor = System.Drawing.Color.Empty
        Me.lblDevN.LineColor = System.Drawing.Color.Empty
        Me.lblDevN.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDevN.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDevN.Location = New System.Drawing.Point(19, 35)
        Me.lblDevN.Name = "lblDevN"
        Me.lblDevN.OutlineColor = System.Drawing.Color.Empty
        Me.lblDevN.ShadowColor = System.Drawing.Color.Empty
        Me.lblDevN.Size = New System.Drawing.Size(214, 17)
        Me.lblDevN.TabIndex = 1
        Me.lblDevN.Text = "Workstation-AMMAN-07  -  Windows 11"
        Me.lblDevN.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDevN.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDevN.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDevN.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDevN.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblIdCap
        '
        Me.lblIdCap.AnimationColor = System.Drawing.Color.Empty
        Me.lblIdCap.BackGradientColor = System.Drawing.Color.Empty
        Me.lblIdCap.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblIdCap.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblIdCap.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblIdCap.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblIdCap.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.lblIdCap.GlowColor = System.Drawing.Color.Empty
        Me.lblIdCap.HighlightColor = System.Drawing.Color.Empty
        Me.lblIdCap.LineColor = System.Drawing.Color.Empty
        Me.lblIdCap.LineGradientColor = System.Drawing.Color.Empty
        Me.lblIdCap.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblIdCap.Location = New System.Drawing.Point(19, 66)
        Me.lblIdCap.Name = "lblIdCap"
        Me.lblIdCap.OutlineColor = System.Drawing.Color.Empty
        Me.lblIdCap.ShadowColor = System.Drawing.Color.Empty
        Me.lblIdCap.Size = New System.Drawing.Size(171, 16)
        Me.lblIdCap.TabIndex = 2
        Me.lblIdCap.Text = "YOUR ID"
        Me.lblIdCap.TextGradientColor = System.Drawing.Color.Empty
        Me.lblIdCap.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblIdCap.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblIdCap.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblIdCap.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblId
        '
        Me.lblId.AnimationColor = System.Drawing.Color.Empty
        Me.lblId.BackGradientColor = System.Drawing.Color.Empty
        Me.lblId.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblId.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblId.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblId.Font = New System.Drawing.Font("Segoe UI", 32.0!, System.Drawing.FontStyle.Bold)
        Me.lblId.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblId.GlowColor = System.Drawing.Color.Empty
        Me.lblId.HighlightColor = System.Drawing.Color.Empty
        Me.lblId.LineColor = System.Drawing.Color.Empty
        Me.lblId.LineGradientColor = System.Drawing.Color.Empty
        Me.lblId.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblId.Location = New System.Drawing.Point(19, 81)
        Me.lblId.Name = "lblId"
        Me.lblId.OutlineColor = System.Drawing.Color.Empty
        Me.lblId.ShadowColor = System.Drawing.Color.Empty
        Me.lblId.Size = New System.Drawing.Size(283, 49)
        Me.lblId.TabIndex = 3
        Me.lblId.Text = "482 913 705"
        Me.lblId.TextGradientColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblId.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblId.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblId.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblId.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPwCap
        '
        Me.lblPwCap.AnimationColor = System.Drawing.Color.Empty
        Me.lblPwCap.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPwCap.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPwCap.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPwCap.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPwCap.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblPwCap.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.lblPwCap.GlowColor = System.Drawing.Color.Empty
        Me.lblPwCap.HighlightColor = System.Drawing.Color.Empty
        Me.lblPwCap.LineColor = System.Drawing.Color.Empty
        Me.lblPwCap.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPwCap.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPwCap.Location = New System.Drawing.Point(19, 139)
        Me.lblPwCap.Name = "lblPwCap"
        Me.lblPwCap.OutlineColor = System.Drawing.Color.Empty
        Me.lblPwCap.ShadowColor = System.Drawing.Color.Empty
        Me.lblPwCap.Size = New System.Drawing.Size(171, 16)
        Me.lblPwCap.TabIndex = 4
        Me.lblPwCap.Text = "ONE-TIME PASSWORD"
        Me.lblPwCap.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPwCap.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPwCap.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPwCap.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPwCap.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'txtPw
        '
        Me.txtPw.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtPw.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtPw.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtPw.CornerRadius = 12
        Me.txtPw.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.txtPw.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtPw.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtPw.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtPw.FocusFillColor = System.Drawing.Color.Empty
        Me.txtPw.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtPw.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtPw.HelperColor = System.Drawing.Color.Empty
        Me.txtPw.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtPw.HoverFillColor = System.Drawing.Color.Empty
        Me.txtPw.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtPw.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtPw.LeftIcon = monstermcGuiDll.MTextIcon.Key
        Me.txtPw.Location = New System.Drawing.Point(19, 156)
        Me.txtPw.Name = "txtPw"
        Me.txtPw.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtPw.PlaceholderText = "Password"
        Me.txtPw.ShowPasswordToggle = True
        Me.txtPw.Size = New System.Drawing.Size(283, 38)
        Me.txtPw.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtPw.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtPw.TabIndex = 5
        Me.txtPw.Text = "x7Qp-29aD"
        Me.txtPw.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtPw.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtPw.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtPw.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtPw.UseSystemPasswordChar = True
        Me.txtPw.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'btnCopy
        '
        Me.btnCopy.BackColor = System.Drawing.Color.Transparent
        Me.btnCopy.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnCopy.BorderRadius = 12
        Me.btnCopy.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnCopy.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnCopy.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnCopy.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnCopy.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.btnCopy.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnCopy.ForeColor = System.Drawing.Color.White
        Me.btnCopy.HoverColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.btnCopy.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.btnCopy.HoverTextColor = System.Drawing.Color.Empty
        Me.btnCopy.Location = New System.Drawing.Point(19, 206)
        Me.btnCopy.Name = "btnCopy"
        Me.btnCopy.PressedColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnCopy.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(215, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnCopy.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnCopy.Size = New System.Drawing.Size(137, 36)
        Me.btnCopy.TabIndex = 6
        Me.btnCopy.Text = "Copy ID"
        Me.btnCopy.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnCopy.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnCopy.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnCopy.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnNewPw
        '
        Me.btnNewPw.BackColor = System.Drawing.Color.Transparent
        Me.btnNewPw.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnNewPw.BorderRadius = 12
        Me.btnNewPw.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnNewPw.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnNewPw.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnNewPw.FillColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(54, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnNewPw.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.btnNewPw.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnNewPw.ForeColor = System.Drawing.Color.White
        Me.btnNewPw.HoverColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.btnNewPw.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(62, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnNewPw.HoverTextColor = System.Drawing.Color.Empty
        Me.btnNewPw.Location = New System.Drawing.Point(165, 206)
        Me.btnNewPw.Name = "btnNewPw"
        Me.btnNewPw.PressedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnNewPw.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.btnNewPw.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnNewPw.Size = New System.Drawing.Size(137, 36)
        Me.btnNewPw.TabIndex = 7
        Me.btnNewPw.Text = "New password"
        Me.btnNewPw.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnNewPw.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnNewPw.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnNewPw.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'indReady
        '
        Me.indReady.BackColor = System.Drawing.Color.Transparent
        Me.indReady.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.indReady.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.indReady.IndicatorColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.indReady.Location = New System.Drawing.Point(19, 251)
        Me.indReady.Name = "indReady"
        Me.indReady.Running = True
        Me.indReady.SecondaryColor = System.Drawing.Color.Empty
        Me.indReady.Size = New System.Drawing.Size(21, 21)
        Me.indReady.Style = monstermcGuiDll.MIndicatorStyle.Pulse
        Me.indReady.TabIndex = 8
        Me.indReady.TabStop = False
        Me.indReady.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.indReady.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.indReady.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.indReady.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.indReady.TrackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(231, Byte), Integer))
        '
        'lblReady
        '
        Me.lblReady.AnimationColor = System.Drawing.Color.Empty
        Me.lblReady.BackGradientColor = System.Drawing.Color.Empty
        Me.lblReady.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblReady.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblReady.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblReady.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblReady.ForeColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblReady.GlowColor = System.Drawing.Color.Empty
        Me.lblReady.HighlightColor = System.Drawing.Color.Empty
        Me.lblReady.LineColor = System.Drawing.Color.Empty
        Me.lblReady.LineGradientColor = System.Drawing.Color.Empty
        Me.lblReady.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblReady.Location = New System.Drawing.Point(45, 251)
        Me.lblReady.Name = "lblReady"
        Me.lblReady.OutlineColor = System.Drawing.Color.Empty
        Me.lblReady.ShadowColor = System.Drawing.Color.Empty
        Me.lblReady.Size = New System.Drawing.Size(257, 21)
        Me.lblReady.TabIndex = 9
        Me.lblReady.Text = "Ready  -  end-to-end encrypted"
        Me.lblReady.TextGradientColor = System.Drawing.Color.Empty
        Me.lblReady.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblReady.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblReady.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblReady.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardPerm
        '
        Me.cardPerm.BackColor = System.Drawing.Color.Transparent
        Me.cardPerm.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardPerm.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardPerm.BorderRadius = 18
        Me.cardPerm.Controls.Add(Me.lblPermT)
        Me.cardPerm.Controls.Add(Me.sepPerm)
        Me.cardPerm.Controls.Add(Me.lblPm0)
        Me.cardPerm.Controls.Add(Me.swPm0)
        Me.cardPerm.Controls.Add(Me.lblPm1)
        Me.cardPerm.Controls.Add(Me.swPm1)
        Me.cardPerm.Controls.Add(Me.lblPm2)
        Me.cardPerm.Controls.Add(Me.swPm2)
        Me.cardPerm.Controls.Add(Me.lblPm3)
        Me.cardPerm.Controls.Add(Me.swPm3)
        Me.cardPerm.Controls.Add(Me.lblPm4)
        Me.cardPerm.Controls.Add(Me.swPm4)
        Me.cardPerm.Controls.Add(Me.lblPm5)
        Me.cardPerm.Controls.Add(Me.swPm5)
        Me.cardPerm.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.cardPerm.FillGradientColor = System.Drawing.Color.Empty
        Me.cardPerm.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardPerm.HoverFillColor = System.Drawing.Color.Empty
        Me.cardPerm.Location = New System.Drawing.Point(14, 307)
        Me.cardPerm.Name = "cardPerm"
        Me.cardPerm.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardPerm.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardPerm.Size = New System.Drawing.Size(322, 293)
        Me.cardPerm.TabIndex = 1
        '
        'lblPermT
        '
        Me.lblPermT.AnimationColor = System.Drawing.Color.Empty
        Me.lblPermT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPermT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPermT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPermT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPermT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblPermT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblPermT.GlowColor = System.Drawing.Color.Empty
        Me.lblPermT.HighlightColor = System.Drawing.Color.Empty
        Me.lblPermT.LineColor = System.Drawing.Color.Empty
        Me.lblPermT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPermT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPermT.Location = New System.Drawing.Point(19, 12)
        Me.lblPermT.Name = "lblPermT"
        Me.lblPermT.OutlineColor = System.Drawing.Color.Empty
        Me.lblPermT.ShadowColor = System.Drawing.Color.Empty
        Me.lblPermT.Size = New System.Drawing.Size(257, 23)
        Me.lblPermT.TabIndex = 0
        Me.lblPermT.Text = "Access permissions"
        Me.lblPermT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPermT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPermT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPermT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPermT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepPerm
        '
        Me.sepPerm.BackColor = System.Drawing.Color.Transparent
        Me.sepPerm.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepPerm.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepPerm.HoverColor = System.Drawing.Color.Empty
        Me.sepPerm.LineColor = System.Drawing.Color.FromArgb(CType(CType(74, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.sepPerm.Location = New System.Drawing.Point(17, 40)
        Me.sepPerm.Name = "sepPerm"
        Me.sepPerm.OrnamentColor = System.Drawing.Color.Empty
        Me.sepPerm.Size = New System.Drawing.Size(288, 9)
        Me.sepPerm.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepPerm.TabIndex = 1
        Me.sepPerm.TabStop = False
        Me.sepPerm.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepPerm.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepPerm.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepPerm.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPm0
        '
        Me.lblPm0.AnimationColor = System.Drawing.Color.Empty
        Me.lblPm0.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPm0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPm0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPm0.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPm0.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblPm0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblPm0.GlowColor = System.Drawing.Color.Empty
        Me.lblPm0.HighlightColor = System.Drawing.Color.Empty
        Me.lblPm0.LineColor = System.Drawing.Color.Empty
        Me.lblPm0.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPm0.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPm0.Location = New System.Drawing.Point(19, 52)
        Me.lblPm0.Name = "lblPm0"
        Me.lblPm0.OutlineColor = System.Drawing.Color.Empty
        Me.lblPm0.ShadowColor = System.Drawing.Color.Empty
        Me.lblPm0.Size = New System.Drawing.Size(206, 24)
        Me.lblPm0.TabIndex = 2
        Me.lblPm0.Text = "Unattended access"
        Me.lblPm0.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPm0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPm0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPm0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPm0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swPm0
        '
        Me.swPm0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swPm0.Checked = True
        Me.swPm0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swPm0.GlowColor = System.Drawing.Color.Empty
        Me.swPm0.LabelColor = System.Drawing.Color.Empty
        Me.swPm0.Location = New System.Drawing.Point(245, 52)
        Me.swPm0.Name = "swPm0"
        Me.swPm0.Size = New System.Drawing.Size(57, 23)
        Me.swPm0.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swPm0.SwitchWidth = 52
        Me.swPm0.TabIndex = 3
        Me.swPm0.TextColor = System.Drawing.Color.White
        Me.swPm0.ThumbColorOff = System.Drawing.Color.White
        Me.swPm0.ThumbColorOn = System.Drawing.Color.Empty
        Me.swPm0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swPm0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swPm0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swPm0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swPm0.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.swPm0.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(22, Byte), Integer))
        '
        'lblPm1
        '
        Me.lblPm1.AnimationColor = System.Drawing.Color.Empty
        Me.lblPm1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPm1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPm1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPm1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPm1.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblPm1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblPm1.GlowColor = System.Drawing.Color.Empty
        Me.lblPm1.HighlightColor = System.Drawing.Color.Empty
        Me.lblPm1.LineColor = System.Drawing.Color.Empty
        Me.lblPm1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPm1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPm1.Location = New System.Drawing.Point(19, 90)
        Me.lblPm1.Name = "lblPm1"
        Me.lblPm1.OutlineColor = System.Drawing.Color.Empty
        Me.lblPm1.ShadowColor = System.Drawing.Color.Empty
        Me.lblPm1.Size = New System.Drawing.Size(206, 24)
        Me.lblPm1.TabIndex = 4
        Me.lblPm1.Text = "Allow file transfer"
        Me.lblPm1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPm1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPm1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPm1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPm1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swPm1
        '
        Me.swPm1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swPm1.Checked = True
        Me.swPm1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swPm1.GlowColor = System.Drawing.Color.Empty
        Me.swPm1.LabelColor = System.Drawing.Color.Empty
        Me.swPm1.Location = New System.Drawing.Point(245, 90)
        Me.swPm1.Name = "swPm1"
        Me.swPm1.Size = New System.Drawing.Size(57, 23)
        Me.swPm1.Style = monstermcGuiDll.MSwitchStyle.Material
        Me.swPm1.SwitchWidth = 52
        Me.swPm1.TabIndex = 5
        Me.swPm1.TextColor = System.Drawing.Color.White
        Me.swPm1.ThumbColorOff = System.Drawing.Color.White
        Me.swPm1.ThumbColorOn = System.Drawing.Color.Empty
        Me.swPm1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swPm1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swPm1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swPm1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swPm1.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.swPm1.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(22, Byte), Integer))
        '
        'lblPm2
        '
        Me.lblPm2.AnimationColor = System.Drawing.Color.Empty
        Me.lblPm2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPm2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPm2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPm2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPm2.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblPm2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblPm2.GlowColor = System.Drawing.Color.Empty
        Me.lblPm2.HighlightColor = System.Drawing.Color.Empty
        Me.lblPm2.LineColor = System.Drawing.Color.Empty
        Me.lblPm2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPm2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPm2.Location = New System.Drawing.Point(19, 128)
        Me.lblPm2.Name = "lblPm2"
        Me.lblPm2.OutlineColor = System.Drawing.Color.Empty
        Me.lblPm2.ShadowColor = System.Drawing.Color.Empty
        Me.lblPm2.Size = New System.Drawing.Size(206, 24)
        Me.lblPm2.TabIndex = 6
        Me.lblPm2.Text = "Allow audio and mic"
        Me.lblPm2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPm2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPm2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPm2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPm2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swPm2
        '
        Me.swPm2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swPm2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swPm2.GlowColor = System.Drawing.Color.Empty
        Me.swPm2.LabelColor = System.Drawing.Color.Empty
        Me.swPm2.Location = New System.Drawing.Point(245, 128)
        Me.swPm2.Name = "swPm2"
        Me.swPm2.Size = New System.Drawing.Size(57, 23)
        Me.swPm2.Style = monstermcGuiDll.MSwitchStyle.Ring
        Me.swPm2.SwitchWidth = 52
        Me.swPm2.TabIndex = 7
        Me.swPm2.TextColor = System.Drawing.Color.White
        Me.swPm2.ThumbColorOff = System.Drawing.Color.White
        Me.swPm2.ThumbColorOn = System.Drawing.Color.Empty
        Me.swPm2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swPm2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swPm2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swPm2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swPm2.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.swPm2.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(22, Byte), Integer))
        '
        'lblPm3
        '
        Me.lblPm3.AnimationColor = System.Drawing.Color.Empty
        Me.lblPm3.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPm3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPm3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPm3.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPm3.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblPm3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblPm3.GlowColor = System.Drawing.Color.Empty
        Me.lblPm3.HighlightColor = System.Drawing.Color.Empty
        Me.lblPm3.LineColor = System.Drawing.Color.Empty
        Me.lblPm3.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPm3.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPm3.Location = New System.Drawing.Point(19, 166)
        Me.lblPm3.Name = "lblPm3"
        Me.lblPm3.OutlineColor = System.Drawing.Color.Empty
        Me.lblPm3.ShadowColor = System.Drawing.Color.Empty
        Me.lblPm3.Size = New System.Drawing.Size(206, 24)
        Me.lblPm3.TabIndex = 8
        Me.lblPm3.Text = "Clipboard sync"
        Me.lblPm3.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPm3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPm3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPm3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPm3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swPm3
        '
        Me.swPm3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swPm3.Checked = True
        Me.swPm3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swPm3.GlowColor = System.Drawing.Color.Empty
        Me.swPm3.LabelColor = System.Drawing.Color.Empty
        Me.swPm3.Location = New System.Drawing.Point(245, 166)
        Me.swPm3.Name = "swPm3"
        Me.swPm3.Size = New System.Drawing.Size(57, 23)
        Me.swPm3.Style = monstermcGuiDll.MSwitchStyle.Square
        Me.swPm3.SwitchWidth = 52
        Me.swPm3.TabIndex = 9
        Me.swPm3.TextColor = System.Drawing.Color.White
        Me.swPm3.ThumbColorOff = System.Drawing.Color.White
        Me.swPm3.ThumbColorOn = System.Drawing.Color.Empty
        Me.swPm3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swPm3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swPm3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swPm3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swPm3.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.swPm3.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(22, Byte), Integer))
        '
        'lblPm4
        '
        Me.lblPm4.AnimationColor = System.Drawing.Color.Empty
        Me.lblPm4.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPm4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPm4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPm4.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPm4.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblPm4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblPm4.GlowColor = System.Drawing.Color.Empty
        Me.lblPm4.HighlightColor = System.Drawing.Color.Empty
        Me.lblPm4.LineColor = System.Drawing.Color.Empty
        Me.lblPm4.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPm4.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPm4.Location = New System.Drawing.Point(19, 205)
        Me.lblPm4.Name = "lblPm4"
        Me.lblPm4.OutlineColor = System.Drawing.Color.Empty
        Me.lblPm4.ShadowColor = System.Drawing.Color.Empty
        Me.lblPm4.Size = New System.Drawing.Size(206, 24)
        Me.lblPm4.TabIndex = 10
        Me.lblPm4.Text = "Lock screen on exit"
        Me.lblPm4.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPm4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPm4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPm4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPm4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swPm4
        '
        Me.swPm4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swPm4.Checked = True
        Me.swPm4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swPm4.GlowColor = System.Drawing.Color.Empty
        Me.swPm4.LabelColor = System.Drawing.Color.Empty
        Me.swPm4.Location = New System.Drawing.Point(245, 205)
        Me.swPm4.Name = "swPm4"
        Me.swPm4.Size = New System.Drawing.Size(57, 23)
        Me.swPm4.Style = monstermcGuiDll.MSwitchStyle.Outline
        Me.swPm4.SwitchWidth = 52
        Me.swPm4.TabIndex = 11
        Me.swPm4.TextColor = System.Drawing.Color.White
        Me.swPm4.ThumbColorOff = System.Drawing.Color.White
        Me.swPm4.ThumbColorOn = System.Drawing.Color.Empty
        Me.swPm4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swPm4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swPm4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swPm4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swPm4.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.swPm4.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(22, Byte), Integer))
        '
        'lblPm5
        '
        Me.lblPm5.AnimationColor = System.Drawing.Color.Empty
        Me.lblPm5.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPm5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPm5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPm5.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPm5.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblPm5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblPm5.GlowColor = System.Drawing.Color.Empty
        Me.lblPm5.HighlightColor = System.Drawing.Color.Empty
        Me.lblPm5.LineColor = System.Drawing.Color.Empty
        Me.lblPm5.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPm5.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPm5.Location = New System.Drawing.Point(19, 243)
        Me.lblPm5.Name = "lblPm5"
        Me.lblPm5.OutlineColor = System.Drawing.Color.Empty
        Me.lblPm5.ShadowColor = System.Drawing.Color.Empty
        Me.lblPm5.Size = New System.Drawing.Size(206, 24)
        Me.lblPm5.TabIndex = 12
        Me.lblPm5.Text = "Privacy mode"
        Me.lblPm5.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPm5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPm5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPm5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPm5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swPm5
        '
        Me.swPm5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swPm5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swPm5.GlowColor = System.Drawing.Color.Empty
        Me.swPm5.LabelColor = System.Drawing.Color.Empty
        Me.swPm5.Location = New System.Drawing.Point(245, 243)
        Me.swPm5.Name = "swPm5"
        Me.swPm5.Size = New System.Drawing.Size(57, 23)
        Me.swPm5.Style = monstermcGuiDll.MSwitchStyle.Neon
        Me.swPm5.SwitchWidth = 52
        Me.swPm5.TabIndex = 13
        Me.swPm5.TextColor = System.Drawing.Color.White
        Me.swPm5.ThumbColorOff = System.Drawing.Color.White
        Me.swPm5.ThumbColorOn = System.Drawing.Color.Empty
        Me.swPm5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swPm5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swPm5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swPm5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swPm5.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.swPm5.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(22, Byte), Integer))
        '
        'cardConn
        '
        Me.cardConn.BackColor = System.Drawing.Color.Transparent
        Me.cardConn.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardConn.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardConn.BorderRadius = 18
        Me.cardConn.Controls.Add(Me.lblConT)
        Me.cardConn.Controls.Add(Me.sepCon)
        Me.cardConn.Controls.Add(Me.txtRemote)
        Me.cardConn.Controls.Add(Me.txtRemotePw)
        Me.cardConn.Controls.Add(Me.cmbMode)
        Me.cardConn.Controls.Add(Me.lblQual)
        Me.cardConn.Controls.Add(Me.rdoQ0)
        Me.cardConn.Controls.Add(Me.rdoQ1)
        Me.cardConn.Controls.Add(Me.rdoQ2)
        Me.cardConn.Controls.Add(Me.chkRem)
        Me.cardConn.Controls.Add(Me.btnConnect)
        Me.cardConn.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.cardConn.FillGradientColor = System.Drawing.Color.Empty
        Me.cardConn.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardConn.HoverFillColor = System.Drawing.Color.Empty
        Me.cardConn.Location = New System.Drawing.Point(350, 10)
        Me.cardConn.Name = "cardConn"
        Me.cardConn.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardConn.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardConn.Size = New System.Drawing.Size(326, 322)
        Me.cardConn.TabIndex = 2
        '
        'lblConT
        '
        Me.lblConT.AnimationColor = System.Drawing.Color.Empty
        Me.lblConT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblConT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblConT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblConT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblConT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblConT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblConT.GlowColor = System.Drawing.Color.Empty
        Me.lblConT.HighlightColor = System.Drawing.Color.Empty
        Me.lblConT.LineColor = System.Drawing.Color.Empty
        Me.lblConT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblConT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblConT.Location = New System.Drawing.Point(19, 12)
        Me.lblConT.Name = "lblConT"
        Me.lblConT.OutlineColor = System.Drawing.Color.Empty
        Me.lblConT.ShadowColor = System.Drawing.Color.Empty
        Me.lblConT.Size = New System.Drawing.Size(257, 23)
        Me.lblConT.TabIndex = 0
        Me.lblConT.Text = "Connect to a remote device"
        Me.lblConT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblConT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblConT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblConT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblConT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepCon
        '
        Me.sepCon.BackColor = System.Drawing.Color.Transparent
        Me.sepCon.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepCon.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepCon.HoverColor = System.Drawing.Color.Empty
        Me.sepCon.LineColor = System.Drawing.Color.FromArgb(CType(CType(74, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.sepCon.Location = New System.Drawing.Point(17, 40)
        Me.sepCon.Name = "sepCon"
        Me.sepCon.OrnamentColor = System.Drawing.Color.Empty
        Me.sepCon.Size = New System.Drawing.Size(291, 9)
        Me.sepCon.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepCon.TabIndex = 1
        Me.sepCon.TabStop = False
        Me.sepCon.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepCon.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepCon.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepCon.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'txtRemote
        '
        Me.txtRemote.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtRemote.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtRemote.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtRemote.CornerRadius = 12
        Me.txtRemote.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.txtRemote.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtRemote.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtRemote.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtRemote.FocusFillColor = System.Drawing.Color.Empty
        Me.txtRemote.FocusGlow = True
        Me.txtRemote.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtRemote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtRemote.HelperColor = System.Drawing.Color.Empty
        Me.txtRemote.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtRemote.HoverFillColor = System.Drawing.Color.Empty
        Me.txtRemote.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtRemote.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtRemote.LeftIcon = monstermcGuiDll.MTextIcon.Globe
        Me.txtRemote.Location = New System.Drawing.Point(19, 52)
        Me.txtRemote.Name = "txtRemote"
        Me.txtRemote.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtRemote.PlaceholderText = "Remote ID  -  e.g. 123 456 789"
        Me.txtRemote.ShowClearButton = True
        Me.txtRemote.Size = New System.Drawing.Size(288, 38)
        Me.txtRemote.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtRemote.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtRemote.TabIndex = 2
        Me.txtRemote.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtRemote.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtRemote.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtRemote.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtRemote.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'txtRemotePw
        '
        Me.txtRemotePw.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtRemotePw.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtRemotePw.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtRemotePw.CornerRadius = 12
        Me.txtRemotePw.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.txtRemotePw.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtRemotePw.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtRemotePw.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtRemotePw.FocusFillColor = System.Drawing.Color.Empty
        Me.txtRemotePw.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtRemotePw.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtRemotePw.HelperColor = System.Drawing.Color.Empty
        Me.txtRemotePw.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtRemotePw.HoverFillColor = System.Drawing.Color.Empty
        Me.txtRemotePw.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtRemotePw.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtRemotePw.LeftIcon = monstermcGuiDll.MTextIcon.Lock
        Me.txtRemotePw.Location = New System.Drawing.Point(19, 99)
        Me.txtRemotePw.Name = "txtRemotePw"
        Me.txtRemotePw.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtRemotePw.PlaceholderText = "Password (optional)"
        Me.txtRemotePw.ShowPasswordToggle = True
        Me.txtRemotePw.Size = New System.Drawing.Size(288, 38)
        Me.txtRemotePw.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtRemotePw.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtRemotePw.TabIndex = 3
        Me.txtRemotePw.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtRemotePw.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtRemotePw.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtRemotePw.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtRemotePw.UseSystemPasswordChar = True
        Me.txtRemotePw.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'cmbMode
        '
        Me.cmbMode.ArrowColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.cmbMode.BackColor = System.Drawing.Color.Transparent
        Me.cmbMode.BorderColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.cmbMode.BorderRadius = 12
        Me.cmbMode.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cmbMode.ComboStyle = monstermcGuiDll.MComboStyle.Filled
        Me.cmbMode.DescriptionColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.cmbMode.DropDownBackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.cmbMode.DropDownBorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.cmbMode.FieldColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.cmbMode.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbMode.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cmbMode.ForeColor = System.Drawing.Color.White
        Me.cmbMode.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.cmbMode.ItemHoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(76, Byte), Integer))
        MComboItem1.Accent = System.Drawing.Color.Empty
        MComboItem1.Description = "Full keyboard and mouse"
        MComboItem1.Image = Nothing
        MComboItem1.Text = "Remote control"
        MComboItem2.Accent = System.Drawing.Color.Empty
        MComboItem2.Description = "Watch without control"
        MComboItem2.Image = Nothing
        MComboItem2.Text = "View only"
        MComboItem3.Accent = System.Drawing.Color.Empty
        MComboItem3.Description = "Browse and copy files"
        MComboItem3.Image = Nothing
        MComboItem3.Text = "File transfer"
        MComboItem4.Accent = System.Drawing.Color.Empty
        MComboItem4.Description = "Private network access"
        MComboItem4.Image = Nothing
        MComboItem4.Text = "Secure tunnel"
        Me.cmbMode.Items.AddRange(New monstermcGuiDll.MComboItem() {MComboItem1, MComboItem2, MComboItem3, MComboItem4})
        Me.cmbMode.ItemSelectedColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.cmbMode.ItemTextColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.cmbMode.Location = New System.Drawing.Point(19, 146)
        Me.cmbMode.Name = "cmbMode"
        Me.cmbMode.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.cmbMode.PlaceholderText = "Connection mode"
        Me.cmbMode.SelectedItemTextColor = System.Drawing.Color.White
        Me.cmbMode.ShowAccentBar = True
        Me.cmbMode.Size = New System.Drawing.Size(288, 38)
        Me.cmbMode.TabIndex = 4
        Me.cmbMode.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cmbMode.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cmbMode.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmbMode.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblQual
        '
        Me.lblQual.AnimationColor = System.Drawing.Color.Empty
        Me.lblQual.BackGradientColor = System.Drawing.Color.Empty
        Me.lblQual.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblQual.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblQual.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblQual.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblQual.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.lblQual.GlowColor = System.Drawing.Color.Empty
        Me.lblQual.HighlightColor = System.Drawing.Color.Empty
        Me.lblQual.LineColor = System.Drawing.Color.Empty
        Me.lblQual.LineGradientColor = System.Drawing.Color.Empty
        Me.lblQual.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblQual.Location = New System.Drawing.Point(19, 196)
        Me.lblQual.Name = "lblQual"
        Me.lblQual.OutlineColor = System.Drawing.Color.Empty
        Me.lblQual.ShadowColor = System.Drawing.Color.Empty
        Me.lblQual.Size = New System.Drawing.Size(171, 17)
        Me.lblQual.TabIndex = 5
        Me.lblQual.Text = "Quality"
        Me.lblQual.TextGradientColor = System.Drawing.Color.Empty
        Me.lblQual.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblQual.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblQual.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblQual.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rdoQ0
        '
        Me.rdoQ0.AccessibleRole = System.Windows.Forms.AccessibleRole.RadioButton
        Me.rdoQ0.BackColor = System.Drawing.Color.Transparent
        Me.rdoQ0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.rdoQ0.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.rdoQ0.CircleBackColor = System.Drawing.Color.White
        Me.rdoQ0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rdoQ0.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.rdoQ0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.rdoQ0.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rdoQ0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.rdoQ0.GroupName = "grpQ"
        Me.rdoQ0.HoverBorderColor = System.Drawing.Color.Empty
        Me.rdoQ0.Location = New System.Drawing.Point(19, 215)
        Me.rdoQ0.MarkColor = System.Drawing.Color.White
        Me.rdoQ0.Name = "rdoQ0"
        Me.rdoQ0.RadioStyle = monstermcGuiDll.MRadioStyle.Ring
        Me.rdoQ0.ShowGlow = True
        Me.rdoQ0.Size = New System.Drawing.Size(93, 23)
        Me.rdoQ0.TabIndex = 6
        Me.rdoQ0.Text = "Speed"
        Me.rdoQ0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rdoQ0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rdoQ0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rdoQ0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rdoQ1
        '
        Me.rdoQ1.AccessibleRole = System.Windows.Forms.AccessibleRole.RadioButton
        Me.rdoQ1.BackColor = System.Drawing.Color.Transparent
        Me.rdoQ1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.rdoQ1.Checked = True
        Me.rdoQ1.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.rdoQ1.CircleBackColor = System.Drawing.Color.White
        Me.rdoQ1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rdoQ1.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.rdoQ1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.rdoQ1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rdoQ1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.rdoQ1.GroupName = "grpQ"
        Me.rdoQ1.HoverBorderColor = System.Drawing.Color.Empty
        Me.rdoQ1.Location = New System.Drawing.Point(115, 215)
        Me.rdoQ1.MarkColor = System.Drawing.Color.White
        Me.rdoQ1.Name = "rdoQ1"
        Me.rdoQ1.RadioStyle = monstermcGuiDll.MRadioStyle.Ring
        Me.rdoQ1.ShowGlow = True
        Me.rdoQ1.Size = New System.Drawing.Size(93, 23)
        Me.rdoQ1.TabIndex = 7
        Me.rdoQ1.Text = "Balanced"
        Me.rdoQ1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rdoQ1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rdoQ1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rdoQ1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rdoQ2
        '
        Me.rdoQ2.AccessibleRole = System.Windows.Forms.AccessibleRole.RadioButton
        Me.rdoQ2.BackColor = System.Drawing.Color.Transparent
        Me.rdoQ2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.rdoQ2.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.rdoQ2.CircleBackColor = System.Drawing.Color.White
        Me.rdoQ2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rdoQ2.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.rdoQ2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.rdoQ2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rdoQ2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.rdoQ2.GroupName = "grpQ"
        Me.rdoQ2.HoverBorderColor = System.Drawing.Color.Empty
        Me.rdoQ2.Location = New System.Drawing.Point(211, 215)
        Me.rdoQ2.MarkColor = System.Drawing.Color.White
        Me.rdoQ2.Name = "rdoQ2"
        Me.rdoQ2.RadioStyle = monstermcGuiDll.MRadioStyle.Ring
        Me.rdoQ2.ShowGlow = True
        Me.rdoQ2.Size = New System.Drawing.Size(93, 23)
        Me.rdoQ2.TabIndex = 8
        Me.rdoQ2.Text = "Quality"
        Me.rdoQ2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rdoQ2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rdoQ2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rdoQ2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chkRem
        '
        Me.chkRem.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton
        Me.chkRem.BackColor = System.Drawing.Color.Transparent
        Me.chkRem.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.chkRem.BoxBackColor = System.Drawing.Color.White
        Me.chkRem.Checked = True
        Me.chkRem.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chkRem.CheckMarkColor = System.Drawing.Color.White
        Me.chkRem.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkRem.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chkRem.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.chkRem.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chkRem.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.chkRem.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.chkRem.HoverBorderColor = System.Drawing.Color.Empty
        Me.chkRem.Location = New System.Drawing.Point(19, 246)
        Me.chkRem.Name = "chkRem"
        Me.chkRem.Size = New System.Drawing.Size(171, 21)
        Me.chkRem.TabIndex = 9
        Me.chkRem.Text = "Remember this device"
        Me.chkRem.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chkRem.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chkRem.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chkRem.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnConnect
        '
        Me.btnConnect.BackColor = System.Drawing.Color.Transparent
        Me.btnConnect.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnConnect.BorderRadius = 14
        Me.btnConnect.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnConnect.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnConnect.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnConnect.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnConnect.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.btnConnect.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnConnect.ForeColor = System.Drawing.Color.White
        Me.btnConnect.HoverColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.btnConnect.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.btnConnect.HoverTextColor = System.Drawing.Color.Empty
        Me.btnConnect.Location = New System.Drawing.Point(19, 276)
        Me.btnConnect.Name = "btnConnect"
        Me.btnConnect.PressedColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnConnect.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(215, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnConnect.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnConnect.Size = New System.Drawing.Size(288, 38)
        Me.btnConnect.TabIndex = 10
        Me.btnConnect.Text = "Connect"
        Me.btnConnect.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnConnect.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnConnect.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnConnect.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardRecent
        '
        Me.cardRecent.BackColor = System.Drawing.Color.Transparent
        Me.cardRecent.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardRecent.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardRecent.BorderRadius = 18
        Me.cardRecent.Controls.Add(Me.lblRecT)
        Me.cardRecent.Controls.Add(Me.rec0)
        Me.cardRecent.Controls.Add(Me.rec1)
        Me.cardRecent.Controls.Add(Me.rec2)
        Me.cardRecent.Controls.Add(Me.rec3)
        Me.cardRecent.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.cardRecent.FillGradientColor = System.Drawing.Color.Empty
        Me.cardRecent.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardRecent.HoverFillColor = System.Drawing.Color.Empty
        Me.cardRecent.Location = New System.Drawing.Point(350, 347)
        Me.cardRecent.Name = "cardRecent"
        Me.cardRecent.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardRecent.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardRecent.Size = New System.Drawing.Size(326, 253)
        Me.cardRecent.TabIndex = 3
        '
        'lblRecT
        '
        Me.lblRecT.AnimationColor = System.Drawing.Color.Empty
        Me.lblRecT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblRecT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblRecT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblRecT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblRecT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblRecT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblRecT.GlowColor = System.Drawing.Color.Empty
        Me.lblRecT.HighlightColor = System.Drawing.Color.Empty
        Me.lblRecT.LineColor = System.Drawing.Color.Empty
        Me.lblRecT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblRecT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblRecT.Location = New System.Drawing.Point(19, 12)
        Me.lblRecT.Name = "lblRecT"
        Me.lblRecT.OutlineColor = System.Drawing.Color.Empty
        Me.lblRecT.ShadowColor = System.Drawing.Color.Empty
        Me.lblRecT.Size = New System.Drawing.Size(257, 23)
        Me.lblRecT.TabIndex = 0
        Me.lblRecT.Text = "Recent sessions"
        Me.lblRecT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblRecT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblRecT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblRecT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblRecT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rec0
        '
        Me.rec0.BackColor = System.Drawing.Color.Transparent
        Me.rec0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rec0.BorderGradientColor = System.Drawing.Color.Empty
        Me.rec0.BorderRadius = 14
        Me.rec0.BorderThickness = 0
        Me.rec0.Controls.Add(Me.avRec0)
        Me.rec0.Controls.Add(Me.nmRec0)
        Me.rec0.Controls.Add(Me.idRec0)
        Me.rec0.Controls.Add(Me.hovRec0)
        Me.rec0.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.rec0.FillGradientColor = System.Drawing.Color.Empty
        Me.rec0.HoverBorderColor = System.Drawing.Color.Empty
        Me.rec0.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.rec0.Location = New System.Drawing.Point(12, 45)
        Me.rec0.Name = "rec0"
        Me.rec0.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rec0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rec0.Size = New System.Drawing.Size(302, 45)
        Me.rec0.TabIndex = 1
        '
        'avRec0
        '
        Me.avRec0.BackColor = System.Drawing.Color.Transparent
        Me.avRec0.BadgeBorderColor = System.Drawing.Color.White
        Me.avRec0.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avRec0.BadgeTextColor = System.Drawing.Color.White
        Me.avRec0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avRec0.BorderRadius = 9999
        Me.avRec0.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avRec0.CheckedRingColor = System.Drawing.Color.Empty
        Me.avRec0.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avRec0.Circular = True
        Me.avRec0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avRec0.ClipImage = True
        Me.avRec0.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avRec0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avRec0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avRec0.FillColor = System.Drawing.Color.Transparent
        Me.avRec0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.avRec0.ForeColor = System.Drawing.Color.White
        Me.avRec0.HoverColor = System.Drawing.Color.Transparent
        Me.avRec0.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avRec0.HoverRingColor = System.Drawing.Color.Empty
        Me.avRec0.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avRec0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avRec0.ImagePadding = 0
        Me.avRec0.Location = New System.Drawing.Point(7, 5)
        Me.avRec0.Name = "avRec0"
        Me.avRec0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.avRec0.PressedColor = System.Drawing.Color.Transparent
        Me.avRec0.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avRec0.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avRec0.RingColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.avRec0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.avRec0.RingThickness = 2
        Me.avRec0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avRec0.Size = New System.Drawing.Size(35, 35)
        Me.avRec0.TabIndex = 0
        Me.avRec0.Text = "OF"
        Me.avRec0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avRec0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avRec0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avRec0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nmRec0
        '
        Me.nmRec0.AnimationColor = System.Drawing.Color.Empty
        Me.nmRec0.BackGradientColor = System.Drawing.Color.Empty
        Me.nmRec0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nmRec0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nmRec0.DisabledForeColor = System.Drawing.Color.Empty
        Me.nmRec0.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nmRec0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.nmRec0.GlowColor = System.Drawing.Color.Empty
        Me.nmRec0.HighlightColor = System.Drawing.Color.Empty
        Me.nmRec0.LineColor = System.Drawing.Color.Empty
        Me.nmRec0.LineGradientColor = System.Drawing.Color.Empty
        Me.nmRec0.LinkHoverColor = System.Drawing.Color.Empty
        Me.nmRec0.Location = New System.Drawing.Point(50, 5)
        Me.nmRec0.Name = "nmRec0"
        Me.nmRec0.OutlineColor = System.Drawing.Color.Empty
        Me.nmRec0.ShadowColor = System.Drawing.Color.Empty
        Me.nmRec0.Size = New System.Drawing.Size(137, 19)
        Me.nmRec0.TabIndex = 1
        Me.nmRec0.Text = "Office PC"
        Me.nmRec0.TextGradientColor = System.Drawing.Color.Empty
        Me.nmRec0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nmRec0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nmRec0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nmRec0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'idRec0
        '
        Me.idRec0.AnimationColor = System.Drawing.Color.Empty
        Me.idRec0.BackGradientColor = System.Drawing.Color.Empty
        Me.idRec0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.idRec0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.idRec0.DisabledForeColor = System.Drawing.Color.Empty
        Me.idRec0.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.idRec0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.idRec0.GlowColor = System.Drawing.Color.Empty
        Me.idRec0.HighlightColor = System.Drawing.Color.Empty
        Me.idRec0.LineColor = System.Drawing.Color.Empty
        Me.idRec0.LineGradientColor = System.Drawing.Color.Empty
        Me.idRec0.LinkHoverColor = System.Drawing.Color.Empty
        Me.idRec0.Location = New System.Drawing.Point(50, 23)
        Me.idRec0.Name = "idRec0"
        Me.idRec0.OutlineColor = System.Drawing.Color.Empty
        Me.idRec0.ShadowColor = System.Drawing.Color.Empty
        Me.idRec0.Size = New System.Drawing.Size(137, 17)
        Me.idRec0.TabIndex = 2
        Me.idRec0.Text = "204 118 773  -  online"
        Me.idRec0.TextGradientColor = System.Drawing.Color.Empty
        Me.idRec0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.idRec0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.idRec0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.idRec0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hovRec0
        '
        Me.hovRec0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hovRec0.ColorHover = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.hovRec0.ColorNone = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.hovRec0.CornerRadius = 10
        Me.hovRec0.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.hovRec0.FillHoverColor = System.Drawing.Color.Empty
        Me.hovRec0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hovRec0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.hovRec0.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hovRec0.Location = New System.Drawing.Point(218, 9)
        Me.hovRec0.Name = "hovRec0"
        Me.hovRec0.Size = New System.Drawing.Size(75, 28)
        Me.hovRec0.TabIndex = 3
        Me.hovRec0.Text = "Connect"
        Me.hovRec0.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.hovRec0.TextHoverColor = System.Drawing.Color.Empty
        Me.hovRec0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hovRec0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hovRec0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hovRec0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rec1
        '
        Me.rec1.BackColor = System.Drawing.Color.Transparent
        Me.rec1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rec1.BorderGradientColor = System.Drawing.Color.Empty
        Me.rec1.BorderRadius = 14
        Me.rec1.BorderThickness = 0
        Me.rec1.Controls.Add(Me.avRec1)
        Me.rec1.Controls.Add(Me.nmRec1)
        Me.rec1.Controls.Add(Me.idRec1)
        Me.rec1.Controls.Add(Me.hovRec1)
        Me.rec1.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.rec1.FillGradientColor = System.Drawing.Color.Empty
        Me.rec1.HoverBorderColor = System.Drawing.Color.Empty
        Me.rec1.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.rec1.Location = New System.Drawing.Point(12, 95)
        Me.rec1.Name = "rec1"
        Me.rec1.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rec1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rec1.Size = New System.Drawing.Size(302, 45)
        Me.rec1.TabIndex = 2
        '
        'avRec1
        '
        Me.avRec1.BackColor = System.Drawing.Color.Transparent
        Me.avRec1.BadgeBorderColor = System.Drawing.Color.White
        Me.avRec1.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avRec1.BadgeTextColor = System.Drawing.Color.White
        Me.avRec1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avRec1.BorderRadius = 9999
        Me.avRec1.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avRec1.CheckedRingColor = System.Drawing.Color.Empty
        Me.avRec1.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avRec1.Circular = True
        Me.avRec1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avRec1.ClipImage = True
        Me.avRec1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avRec1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avRec1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avRec1.FillColor = System.Drawing.Color.Transparent
        Me.avRec1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.avRec1.ForeColor = System.Drawing.Color.White
        Me.avRec1.HoverColor = System.Drawing.Color.Transparent
        Me.avRec1.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avRec1.HoverRingColor = System.Drawing.Color.Empty
        Me.avRec1.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avRec1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avRec1.ImagePadding = 0
        Me.avRec1.Location = New System.Drawing.Point(7, 5)
        Me.avRec1.Name = "avRec1"
        Me.avRec1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.avRec1.PressedColor = System.Drawing.Color.Transparent
        Me.avRec1.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avRec1.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avRec1.RingColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.avRec1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.avRec1.RingThickness = 2
        Me.avRec1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avRec1.Size = New System.Drawing.Size(35, 35)
        Me.avRec1.TabIndex = 0
        Me.avRec1.Text = "LP"
        Me.avRec1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avRec1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avRec1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avRec1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nmRec1
        '
        Me.nmRec1.AnimationColor = System.Drawing.Color.Empty
        Me.nmRec1.BackGradientColor = System.Drawing.Color.Empty
        Me.nmRec1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nmRec1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nmRec1.DisabledForeColor = System.Drawing.Color.Empty
        Me.nmRec1.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nmRec1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.nmRec1.GlowColor = System.Drawing.Color.Empty
        Me.nmRec1.HighlightColor = System.Drawing.Color.Empty
        Me.nmRec1.LineColor = System.Drawing.Color.Empty
        Me.nmRec1.LineGradientColor = System.Drawing.Color.Empty
        Me.nmRec1.LinkHoverColor = System.Drawing.Color.Empty
        Me.nmRec1.Location = New System.Drawing.Point(50, 5)
        Me.nmRec1.Name = "nmRec1"
        Me.nmRec1.OutlineColor = System.Drawing.Color.Empty
        Me.nmRec1.ShadowColor = System.Drawing.Color.Empty
        Me.nmRec1.Size = New System.Drawing.Size(137, 19)
        Me.nmRec1.TabIndex = 1
        Me.nmRec1.Text = "Laptop - Sara"
        Me.nmRec1.TextGradientColor = System.Drawing.Color.Empty
        Me.nmRec1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nmRec1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nmRec1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nmRec1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'idRec1
        '
        Me.idRec1.AnimationColor = System.Drawing.Color.Empty
        Me.idRec1.BackGradientColor = System.Drawing.Color.Empty
        Me.idRec1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.idRec1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.idRec1.DisabledForeColor = System.Drawing.Color.Empty
        Me.idRec1.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.idRec1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.idRec1.GlowColor = System.Drawing.Color.Empty
        Me.idRec1.HighlightColor = System.Drawing.Color.Empty
        Me.idRec1.LineColor = System.Drawing.Color.Empty
        Me.idRec1.LineGradientColor = System.Drawing.Color.Empty
        Me.idRec1.LinkHoverColor = System.Drawing.Color.Empty
        Me.idRec1.Location = New System.Drawing.Point(50, 23)
        Me.idRec1.Name = "idRec1"
        Me.idRec1.OutlineColor = System.Drawing.Color.Empty
        Me.idRec1.ShadowColor = System.Drawing.Color.Empty
        Me.idRec1.Size = New System.Drawing.Size(137, 17)
        Me.idRec1.TabIndex = 2
        Me.idRec1.Text = "551 902 114  -  online"
        Me.idRec1.TextGradientColor = System.Drawing.Color.Empty
        Me.idRec1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.idRec1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.idRec1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.idRec1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hovRec1
        '
        Me.hovRec1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hovRec1.ColorHover = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.hovRec1.ColorNone = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.hovRec1.CornerRadius = 10
        Me.hovRec1.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.hovRec1.FillHoverColor = System.Drawing.Color.Empty
        Me.hovRec1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hovRec1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.hovRec1.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hovRec1.Location = New System.Drawing.Point(218, 9)
        Me.hovRec1.Name = "hovRec1"
        Me.hovRec1.Size = New System.Drawing.Size(75, 28)
        Me.hovRec1.TabIndex = 3
        Me.hovRec1.Text = "Connect"
        Me.hovRec1.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.hovRec1.TextHoverColor = System.Drawing.Color.Empty
        Me.hovRec1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hovRec1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hovRec1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hovRec1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rec2
        '
        Me.rec2.BackColor = System.Drawing.Color.Transparent
        Me.rec2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rec2.BorderGradientColor = System.Drawing.Color.Empty
        Me.rec2.BorderRadius = 14
        Me.rec2.BorderThickness = 0
        Me.rec2.Controls.Add(Me.avRec2)
        Me.rec2.Controls.Add(Me.nmRec2)
        Me.rec2.Controls.Add(Me.idRec2)
        Me.rec2.Controls.Add(Me.hovRec2)
        Me.rec2.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.rec2.FillGradientColor = System.Drawing.Color.Empty
        Me.rec2.HoverBorderColor = System.Drawing.Color.Empty
        Me.rec2.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.rec2.Location = New System.Drawing.Point(12, 146)
        Me.rec2.Name = "rec2"
        Me.rec2.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rec2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rec2.Size = New System.Drawing.Size(302, 45)
        Me.rec2.TabIndex = 3
        '
        'avRec2
        '
        Me.avRec2.BackColor = System.Drawing.Color.Transparent
        Me.avRec2.BadgeBorderColor = System.Drawing.Color.White
        Me.avRec2.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avRec2.BadgeTextColor = System.Drawing.Color.White
        Me.avRec2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avRec2.BorderRadius = 9999
        Me.avRec2.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avRec2.CheckedRingColor = System.Drawing.Color.Empty
        Me.avRec2.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avRec2.Circular = True
        Me.avRec2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avRec2.ClipImage = True
        Me.avRec2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avRec2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avRec2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avRec2.FillColor = System.Drawing.Color.Transparent
        Me.avRec2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.avRec2.ForeColor = System.Drawing.Color.White
        Me.avRec2.HoverColor = System.Drawing.Color.Transparent
        Me.avRec2.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avRec2.HoverRingColor = System.Drawing.Color.Empty
        Me.avRec2.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avRec2.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avRec2.ImagePadding = 0
        Me.avRec2.Location = New System.Drawing.Point(7, 5)
        Me.avRec2.Name = "avRec2"
        Me.avRec2.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.avRec2.PressedColor = System.Drawing.Color.Transparent
        Me.avRec2.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avRec2.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avRec2.RingColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avRec2.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.avRec2.RingThickness = 2
        Me.avRec2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avRec2.Size = New System.Drawing.Size(35, 35)
        Me.avRec2.TabIndex = 0
        Me.avRec2.Text = "SV"
        Me.avRec2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avRec2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avRec2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avRec2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nmRec2
        '
        Me.nmRec2.AnimationColor = System.Drawing.Color.Empty
        Me.nmRec2.BackGradientColor = System.Drawing.Color.Empty
        Me.nmRec2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nmRec2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nmRec2.DisabledForeColor = System.Drawing.Color.Empty
        Me.nmRec2.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nmRec2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.nmRec2.GlowColor = System.Drawing.Color.Empty
        Me.nmRec2.HighlightColor = System.Drawing.Color.Empty
        Me.nmRec2.LineColor = System.Drawing.Color.Empty
        Me.nmRec2.LineGradientColor = System.Drawing.Color.Empty
        Me.nmRec2.LinkHoverColor = System.Drawing.Color.Empty
        Me.nmRec2.Location = New System.Drawing.Point(50, 5)
        Me.nmRec2.Name = "nmRec2"
        Me.nmRec2.OutlineColor = System.Drawing.Color.Empty
        Me.nmRec2.ShadowColor = System.Drawing.Color.Empty
        Me.nmRec2.Size = New System.Drawing.Size(137, 19)
        Me.nmRec2.TabIndex = 1
        Me.nmRec2.Text = "Server 02"
        Me.nmRec2.TextGradientColor = System.Drawing.Color.Empty
        Me.nmRec2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nmRec2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nmRec2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nmRec2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'idRec2
        '
        Me.idRec2.AnimationColor = System.Drawing.Color.Empty
        Me.idRec2.BackGradientColor = System.Drawing.Color.Empty
        Me.idRec2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.idRec2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.idRec2.DisabledForeColor = System.Drawing.Color.Empty
        Me.idRec2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.idRec2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.idRec2.GlowColor = System.Drawing.Color.Empty
        Me.idRec2.HighlightColor = System.Drawing.Color.Empty
        Me.idRec2.LineColor = System.Drawing.Color.Empty
        Me.idRec2.LineGradientColor = System.Drawing.Color.Empty
        Me.idRec2.LinkHoverColor = System.Drawing.Color.Empty
        Me.idRec2.Location = New System.Drawing.Point(50, 23)
        Me.idRec2.Name = "idRec2"
        Me.idRec2.OutlineColor = System.Drawing.Color.Empty
        Me.idRec2.ShadowColor = System.Drawing.Color.Empty
        Me.idRec2.Size = New System.Drawing.Size(137, 17)
        Me.idRec2.TabIndex = 2
        Me.idRec2.Text = "390 447 028  -  away"
        Me.idRec2.TextGradientColor = System.Drawing.Color.Empty
        Me.idRec2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.idRec2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.idRec2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.idRec2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hovRec2
        '
        Me.hovRec2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hovRec2.ColorHover = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.hovRec2.ColorNone = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.hovRec2.CornerRadius = 10
        Me.hovRec2.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.hovRec2.FillHoverColor = System.Drawing.Color.Empty
        Me.hovRec2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hovRec2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.hovRec2.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hovRec2.Location = New System.Drawing.Point(218, 9)
        Me.hovRec2.Name = "hovRec2"
        Me.hovRec2.Size = New System.Drawing.Size(75, 28)
        Me.hovRec2.TabIndex = 3
        Me.hovRec2.Text = "Connect"
        Me.hovRec2.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.hovRec2.TextHoverColor = System.Drawing.Color.Empty
        Me.hovRec2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hovRec2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hovRec2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hovRec2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rec3
        '
        Me.rec3.BackColor = System.Drawing.Color.Transparent
        Me.rec3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rec3.BorderGradientColor = System.Drawing.Color.Empty
        Me.rec3.BorderRadius = 14
        Me.rec3.BorderThickness = 0
        Me.rec3.Controls.Add(Me.avRec3)
        Me.rec3.Controls.Add(Me.nmRec3)
        Me.rec3.Controls.Add(Me.idRec3)
        Me.rec3.Controls.Add(Me.hovRec3)
        Me.rec3.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.rec3.FillGradientColor = System.Drawing.Color.Empty
        Me.rec3.HoverBorderColor = System.Drawing.Color.Empty
        Me.rec3.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.rec3.Location = New System.Drawing.Point(12, 196)
        Me.rec3.Name = "rec3"
        Me.rec3.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rec3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rec3.Size = New System.Drawing.Size(302, 45)
        Me.rec3.TabIndex = 4
        '
        'avRec3
        '
        Me.avRec3.BackColor = System.Drawing.Color.Transparent
        Me.avRec3.BadgeBorderColor = System.Drawing.Color.White
        Me.avRec3.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avRec3.BadgeTextColor = System.Drawing.Color.White
        Me.avRec3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avRec3.BorderRadius = 9999
        Me.avRec3.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avRec3.CheckedRingColor = System.Drawing.Color.Empty
        Me.avRec3.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avRec3.Circular = True
        Me.avRec3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avRec3.ClipImage = True
        Me.avRec3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avRec3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avRec3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avRec3.FillColor = System.Drawing.Color.Transparent
        Me.avRec3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.avRec3.ForeColor = System.Drawing.Color.White
        Me.avRec3.HoverColor = System.Drawing.Color.Transparent
        Me.avRec3.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avRec3.HoverRingColor = System.Drawing.Color.Empty
        Me.avRec3.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avRec3.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avRec3.ImagePadding = 0
        Me.avRec3.Location = New System.Drawing.Point(7, 5)
        Me.avRec3.Name = "avRec3"
        Me.avRec3.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.avRec3.PressedColor = System.Drawing.Color.Transparent
        Me.avRec3.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avRec3.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avRec3.RingColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.avRec3.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.avRec3.RingThickness = 2
        Me.avRec3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avRec3.Size = New System.Drawing.Size(35, 35)
        Me.avRec3.TabIndex = 0
        Me.avRec3.Text = "HM"
        Me.avRec3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avRec3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avRec3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avRec3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nmRec3
        '
        Me.nmRec3.AnimationColor = System.Drawing.Color.Empty
        Me.nmRec3.BackGradientColor = System.Drawing.Color.Empty
        Me.nmRec3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nmRec3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nmRec3.DisabledForeColor = System.Drawing.Color.Empty
        Me.nmRec3.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nmRec3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.nmRec3.GlowColor = System.Drawing.Color.Empty
        Me.nmRec3.HighlightColor = System.Drawing.Color.Empty
        Me.nmRec3.LineColor = System.Drawing.Color.Empty
        Me.nmRec3.LineGradientColor = System.Drawing.Color.Empty
        Me.nmRec3.LinkHoverColor = System.Drawing.Color.Empty
        Me.nmRec3.Location = New System.Drawing.Point(50, 5)
        Me.nmRec3.Name = "nmRec3"
        Me.nmRec3.OutlineColor = System.Drawing.Color.Empty
        Me.nmRec3.ShadowColor = System.Drawing.Color.Empty
        Me.nmRec3.Size = New System.Drawing.Size(137, 19)
        Me.nmRec3.TabIndex = 1
        Me.nmRec3.Text = "Home Mac"
        Me.nmRec3.TextGradientColor = System.Drawing.Color.Empty
        Me.nmRec3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nmRec3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nmRec3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nmRec3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'idRec3
        '
        Me.idRec3.AnimationColor = System.Drawing.Color.Empty
        Me.idRec3.BackGradientColor = System.Drawing.Color.Empty
        Me.idRec3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.idRec3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.idRec3.DisabledForeColor = System.Drawing.Color.Empty
        Me.idRec3.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.idRec3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.idRec3.GlowColor = System.Drawing.Color.Empty
        Me.idRec3.HighlightColor = System.Drawing.Color.Empty
        Me.idRec3.LineColor = System.Drawing.Color.Empty
        Me.idRec3.LineGradientColor = System.Drawing.Color.Empty
        Me.idRec3.LinkHoverColor = System.Drawing.Color.Empty
        Me.idRec3.Location = New System.Drawing.Point(50, 23)
        Me.idRec3.Name = "idRec3"
        Me.idRec3.OutlineColor = System.Drawing.Color.Empty
        Me.idRec3.ShadowColor = System.Drawing.Color.Empty
        Me.idRec3.Size = New System.Drawing.Size(137, 17)
        Me.idRec3.TabIndex = 2
        Me.idRec3.Text = "712 365 940  -  offline"
        Me.idRec3.TextGradientColor = System.Drawing.Color.Empty
        Me.idRec3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.idRec3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.idRec3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.idRec3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hovRec3
        '
        Me.hovRec3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hovRec3.ColorHover = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.hovRec3.ColorNone = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.hovRec3.CornerRadius = 10
        Me.hovRec3.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.hovRec3.FillHoverColor = System.Drawing.Color.Empty
        Me.hovRec3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hovRec3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.hovRec3.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hovRec3.Location = New System.Drawing.Point(218, 9)
        Me.hovRec3.Name = "hovRec3"
        Me.hovRec3.Size = New System.Drawing.Size(75, 28)
        Me.hovRec3.TabIndex = 3
        Me.hovRec3.Text = "Connect"
        Me.hovRec3.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.hovRec3.TextHoverColor = System.Drawing.Color.Empty
        Me.hovRec3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hovRec3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hovRec3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hovRec3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardScreen
        '
        Me.cardScreen.BackColor = System.Drawing.Color.Transparent
        Me.cardScreen.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardScreen.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardScreen.BorderRadius = 18
        Me.cardScreen.Controls.Add(Me.lblScrT)
        Me.cardScreen.Controls.Add(Me.lblScrSt)
        Me.cardScreen.Controls.Add(Me.screen)
        Me.cardScreen.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.cardScreen.FillGradientColor = System.Drawing.Color.Empty
        Me.cardScreen.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardScreen.HoverFillColor = System.Drawing.Color.Empty
        Me.cardScreen.Location = New System.Drawing.Point(689, 10)
        Me.cardScreen.Name = "cardScreen"
        Me.cardScreen.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardScreen.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardScreen.Size = New System.Drawing.Size(309, 211)
        Me.cardScreen.TabIndex = 4
        '
        'lblScrT
        '
        Me.lblScrT.AnimationColor = System.Drawing.Color.Empty
        Me.lblScrT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblScrT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblScrT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblScrT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblScrT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblScrT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblScrT.GlowColor = System.Drawing.Color.Empty
        Me.lblScrT.HighlightColor = System.Drawing.Color.Empty
        Me.lblScrT.LineColor = System.Drawing.Color.Empty
        Me.lblScrT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblScrT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblScrT.Location = New System.Drawing.Point(19, 10)
        Me.lblScrT.Name = "lblScrT"
        Me.lblScrT.OutlineColor = System.Drawing.Color.Empty
        Me.lblScrT.ShadowColor = System.Drawing.Color.Empty
        Me.lblScrT.Size = New System.Drawing.Size(214, 23)
        Me.lblScrT.TabIndex = 0
        Me.lblScrT.Text = "Remote screen"
        Me.lblScrT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblScrT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblScrT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblScrT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblScrT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblScrSt
        '
        Me.lblScrSt.AnimationColor = System.Drawing.Color.Empty
        Me.lblScrSt.BackGradientColor = System.Drawing.Color.Empty
        Me.lblScrSt.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblScrSt.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblScrSt.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblScrSt.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblScrSt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.lblScrSt.GlowColor = System.Drawing.Color.Empty
        Me.lblScrSt.HighlightColor = System.Drawing.Color.Empty
        Me.lblScrSt.LineColor = System.Drawing.Color.Empty
        Me.lblScrSt.LineGradientColor = System.Drawing.Color.Empty
        Me.lblScrSt.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblScrSt.Location = New System.Drawing.Point(197, 12)
        Me.lblScrSt.Name = "lblScrSt"
        Me.lblScrSt.OutlineColor = System.Drawing.Color.Empty
        Me.lblScrSt.ShadowColor = System.Drawing.Color.Empty
        Me.lblScrSt.Size = New System.Drawing.Size(94, 19)
        Me.lblScrSt.TabIndex = 1
        Me.lblScrSt.Text = "No session"
        Me.lblScrSt.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblScrSt.TextGradientColor = System.Drawing.Color.Empty
        Me.lblScrSt.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblScrSt.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblScrSt.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblScrSt.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'screen
        '
        Me.screen.BackColor = System.Drawing.Color.Transparent
        Me.screen.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.screen.BorderGradientColor = System.Drawing.Color.Empty
        Me.screen.BorderRadius = 12
        Me.screen.Controls.Add(Me.indScreen)
        Me.screen.Controls.Add(Me.lblScreen)
        Me.screen.Controls.Add(Me.lblScreen2)
        Me.screen.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.screen.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.screen.GradientAngle = 30.0!
        Me.screen.HoverBorderColor = System.Drawing.Color.Empty
        Me.screen.HoverFillColor = System.Drawing.Color.Empty
        Me.screen.Location = New System.Drawing.Point(14, 40)
        Me.screen.Name = "screen"
        Me.screen.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.screen.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.screen.Size = New System.Drawing.Size(281, 158)
        Me.screen.TabIndex = 2
        '
        'indScreen
        '
        Me.indScreen.BackColor = System.Drawing.Color.Transparent
        Me.indScreen.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.indScreen.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.indScreen.IndicatorColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(22, Byte), Integer))
        Me.indScreen.Location = New System.Drawing.Point(118, 29)
        Me.indScreen.Name = "indScreen"
        Me.indScreen.Running = True
        Me.indScreen.SecondaryColor = System.Drawing.Color.Empty
        Me.indScreen.Size = New System.Drawing.Size(45, 45)
        Me.indScreen.Style = monstermcGuiDll.MIndicatorStyle.Orbit
        Me.indScreen.TabIndex = 0
        Me.indScreen.TabStop = False
        Me.indScreen.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.indScreen.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.indScreen.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.indScreen.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.indScreen.TrackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(213, Byte), Integer))
        '
        'lblScreen
        '
        Me.lblScreen.AnimationColor = System.Drawing.Color.Empty
        Me.lblScreen.BackGradientColor = System.Drawing.Color.Empty
        Me.lblScreen.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblScreen.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblScreen.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblScreen.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblScreen.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblScreen.GlowColor = System.Drawing.Color.Empty
        Me.lblScreen.HighlightColor = System.Drawing.Color.Empty
        Me.lblScreen.LineColor = System.Drawing.Color.Empty
        Me.lblScreen.LineGradientColor = System.Drawing.Color.Empty
        Me.lblScreen.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblScreen.Location = New System.Drawing.Point(12, 87)
        Me.lblScreen.Name = "lblScreen"
        Me.lblScreen.OutlineColor = System.Drawing.Color.Empty
        Me.lblScreen.ShadowColor = System.Drawing.Color.Empty
        Me.lblScreen.Size = New System.Drawing.Size(257, 23)
        Me.lblScreen.TabIndex = 1
        Me.lblScreen.Text = "Waiting for a connection"
        Me.lblScreen.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblScreen.TextGradientColor = System.Drawing.Color.Empty
        Me.lblScreen.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblScreen.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblScreen.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblScreen.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblScreen2
        '
        Me.lblScreen2.AnimationColor = System.Drawing.Color.Empty
        Me.lblScreen2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblScreen2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblScreen2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblScreen2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblScreen2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblScreen2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.lblScreen2.GlowColor = System.Drawing.Color.Empty
        Me.lblScreen2.HighlightColor = System.Drawing.Color.Empty
        Me.lblScreen2.LineColor = System.Drawing.Color.Empty
        Me.lblScreen2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblScreen2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblScreen2.Location = New System.Drawing.Point(12, 109)
        Me.lblScreen2.Name = "lblScreen2"
        Me.lblScreen2.OutlineColor = System.Drawing.Color.Empty
        Me.lblScreen2.ShadowColor = System.Drawing.Color.Empty
        Me.lblScreen2.Size = New System.Drawing.Size(257, 17)
        Me.lblScreen2.TabIndex = 2
        Me.lblScreen2.Text = "Enter a remote ID to start"
        Me.lblScreen2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblScreen2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblScreen2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblScreen2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblScreen2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblScreen2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardTool
        '
        Me.cardTool.BackColor = System.Drawing.Color.Transparent
        Me.cardTool.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardTool.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardTool.BorderRadius = 18
        Me.cardTool.Controls.Add(Me.lblToolT)
        Me.cardTool.Controls.Add(Me.tool0)
        Me.cardTool.Controls.Add(Me.tool1)
        Me.cardTool.Controls.Add(Me.tool2)
        Me.cardTool.Controls.Add(Me.tool3)
        Me.cardTool.Controls.Add(Me.tool4)
        Me.cardTool.Controls.Add(Me.tool5)
        Me.cardTool.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.cardTool.FillGradientColor = System.Drawing.Color.Empty
        Me.cardTool.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardTool.HoverFillColor = System.Drawing.Color.Empty
        Me.cardTool.Location = New System.Drawing.Point(689, 236)
        Me.cardTool.Name = "cardTool"
        Me.cardTool.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardTool.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardTool.Size = New System.Drawing.Size(309, 90)
        Me.cardTool.TabIndex = 5
        '
        'lblToolT
        '
        Me.lblToolT.AnimationColor = System.Drawing.Color.Empty
        Me.lblToolT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblToolT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblToolT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblToolT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblToolT.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblToolT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblToolT.GlowColor = System.Drawing.Color.Empty
        Me.lblToolT.HighlightColor = System.Drawing.Color.Empty
        Me.lblToolT.LineColor = System.Drawing.Color.Empty
        Me.lblToolT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblToolT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblToolT.Location = New System.Drawing.Point(19, 9)
        Me.lblToolT.Name = "lblToolT"
        Me.lblToolT.OutlineColor = System.Drawing.Color.Empty
        Me.lblToolT.ShadowColor = System.Drawing.Color.Empty
        Me.lblToolT.Size = New System.Drawing.Size(214, 21)
        Me.lblToolT.TabIndex = 0
        Me.lblToolT.Text = "Session toolbar"
        Me.lblToolT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblToolT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblToolT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblToolT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblToolT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tool0
        '
        Me.tool0.BackColor = System.Drawing.Color.Transparent
        Me.tool0.BadgeBorderColor = System.Drawing.Color.White
        Me.tool0.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.tool0.BadgeTextColor = System.Drawing.Color.White
        Me.tool0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tool0.BorderRadius = 9999
        Me.tool0.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.tool0.CheckedRingColor = System.Drawing.Color.Empty
        Me.tool0.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.tool0.Circular = True
        Me.tool0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tool0.ClipImage = True
        Me.tool0.Cursor = System.Windows.Forms.Cursors.Hand
        Me.tool0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tool0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tool0.FillColor = System.Drawing.Color.Transparent
        Me.tool0.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tool0.ForeColor = System.Drawing.Color.White
        Me.tool0.HoverColor = System.Drawing.Color.Transparent
        Me.tool0.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tool0.HoverRingColor = System.Drawing.Color.Empty
        Me.tool0.HoverRingColor2 = System.Drawing.Color.Empty
        Me.tool0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.tool0.ImagePadding = 0
        Me.tool0.Location = New System.Drawing.Point(19, 36)
        Me.tool0.Name = "tool0"
        Me.tool0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.tool0.PressedColor = System.Drawing.Color.Transparent
        Me.tool0.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tool0.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.tool0.RingColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tool0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.tool0.RingThickness = 2
        Me.tool0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tool0.Size = New System.Drawing.Size(40, 40)
        Me.tool0.TabIndex = 1
        Me.tool0.Text = "Mou"
        Me.tool0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tool0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tool0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tool0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tool1
        '
        Me.tool1.BackColor = System.Drawing.Color.Transparent
        Me.tool1.BadgeBorderColor = System.Drawing.Color.White
        Me.tool1.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.tool1.BadgeTextColor = System.Drawing.Color.White
        Me.tool1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tool1.BorderRadius = 9999
        Me.tool1.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.tool1.CheckedRingColor = System.Drawing.Color.Empty
        Me.tool1.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.tool1.Circular = True
        Me.tool1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tool1.ClipImage = True
        Me.tool1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.tool1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tool1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tool1.FillColor = System.Drawing.Color.Transparent
        Me.tool1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tool1.ForeColor = System.Drawing.Color.White
        Me.tool1.HoverColor = System.Drawing.Color.Transparent
        Me.tool1.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tool1.HoverRingColor = System.Drawing.Color.Empty
        Me.tool1.HoverRingColor2 = System.Drawing.Color.Empty
        Me.tool1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.tool1.ImagePadding = 0
        Me.tool1.Location = New System.Drawing.Point(65, 36)
        Me.tool1.Name = "tool1"
        Me.tool1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.tool1.PressedColor = System.Drawing.Color.Transparent
        Me.tool1.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tool1.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.tool1.RingColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.tool1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.tool1.RingThickness = 2
        Me.tool1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tool1.Size = New System.Drawing.Size(40, 40)
        Me.tool1.TabIndex = 2
        Me.tool1.Text = "Key"
        Me.tool1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tool1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tool1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tool1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tool2
        '
        Me.tool2.BackColor = System.Drawing.Color.Transparent
        Me.tool2.BadgeBorderColor = System.Drawing.Color.White
        Me.tool2.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.tool2.BadgeTextColor = System.Drawing.Color.White
        Me.tool2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tool2.BorderRadius = 9999
        Me.tool2.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.tool2.CheckedRingColor = System.Drawing.Color.Empty
        Me.tool2.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.tool2.Circular = True
        Me.tool2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tool2.ClipImage = True
        Me.tool2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.tool2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tool2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tool2.FillColor = System.Drawing.Color.Transparent
        Me.tool2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tool2.ForeColor = System.Drawing.Color.White
        Me.tool2.HoverColor = System.Drawing.Color.Transparent
        Me.tool2.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tool2.HoverRingColor = System.Drawing.Color.Empty
        Me.tool2.HoverRingColor2 = System.Drawing.Color.Empty
        Me.tool2.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.tool2.ImagePadding = 0
        Me.tool2.Location = New System.Drawing.Point(111, 36)
        Me.tool2.Name = "tool2"
        Me.tool2.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.tool2.PressedColor = System.Drawing.Color.Transparent
        Me.tool2.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tool2.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.tool2.RingColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.tool2.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.tool2.RingThickness = 2
        Me.tool2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tool2.Size = New System.Drawing.Size(40, 40)
        Me.tool2.TabIndex = 3
        Me.tool2.Text = "Clip"
        Me.tool2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tool2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tool2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tool2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tool3
        '
        Me.tool3.BackColor = System.Drawing.Color.Transparent
        Me.tool3.BadgeBorderColor = System.Drawing.Color.White
        Me.tool3.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.tool3.BadgeTextColor = System.Drawing.Color.White
        Me.tool3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tool3.BorderRadius = 9999
        Me.tool3.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.tool3.CheckedRingColor = System.Drawing.Color.Empty
        Me.tool3.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.tool3.Circular = True
        Me.tool3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tool3.ClipImage = True
        Me.tool3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.tool3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tool3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tool3.FillColor = System.Drawing.Color.Transparent
        Me.tool3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tool3.ForeColor = System.Drawing.Color.White
        Me.tool3.HoverColor = System.Drawing.Color.Transparent
        Me.tool3.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tool3.HoverRingColor = System.Drawing.Color.Empty
        Me.tool3.HoverRingColor2 = System.Drawing.Color.Empty
        Me.tool3.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.tool3.ImagePadding = 0
        Me.tool3.Location = New System.Drawing.Point(158, 36)
        Me.tool3.Name = "tool3"
        Me.tool3.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.tool3.PressedColor = System.Drawing.Color.Transparent
        Me.tool3.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tool3.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.tool3.RingColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tool3.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.tool3.RingThickness = 2
        Me.tool3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tool3.Size = New System.Drawing.Size(40, 40)
        Me.tool3.TabIndex = 4
        Me.tool3.Text = "Aud"
        Me.tool3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tool3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tool3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tool3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tool4
        '
        Me.tool4.BackColor = System.Drawing.Color.Transparent
        Me.tool4.BadgeBorderColor = System.Drawing.Color.White
        Me.tool4.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.tool4.BadgeTextColor = System.Drawing.Color.White
        Me.tool4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tool4.BorderRadius = 9999
        Me.tool4.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.tool4.CheckedRingColor = System.Drawing.Color.Empty
        Me.tool4.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.tool4.Circular = True
        Me.tool4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tool4.ClipImage = True
        Me.tool4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.tool4.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tool4.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tool4.FillColor = System.Drawing.Color.Transparent
        Me.tool4.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tool4.ForeColor = System.Drawing.Color.White
        Me.tool4.HoverColor = System.Drawing.Color.Transparent
        Me.tool4.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tool4.HoverRingColor = System.Drawing.Color.Empty
        Me.tool4.HoverRingColor2 = System.Drawing.Color.Empty
        Me.tool4.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.tool4.ImagePadding = 0
        Me.tool4.Location = New System.Drawing.Point(204, 36)
        Me.tool4.Name = "tool4"
        Me.tool4.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.tool4.PressedColor = System.Drawing.Color.Transparent
        Me.tool4.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tool4.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.tool4.RingColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(21, Byte), Integer))
        Me.tool4.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.tool4.RingThickness = 2
        Me.tool4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tool4.Size = New System.Drawing.Size(40, 40)
        Me.tool4.TabIndex = 5
        Me.tool4.Text = "File"
        Me.tool4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tool4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tool4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tool4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tool5
        '
        Me.tool5.BackColor = System.Drawing.Color.Transparent
        Me.tool5.BadgeBorderColor = System.Drawing.Color.White
        Me.tool5.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.tool5.BadgeTextColor = System.Drawing.Color.White
        Me.tool5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tool5.BorderRadius = 9999
        Me.tool5.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.tool5.CheckedRingColor = System.Drawing.Color.Empty
        Me.tool5.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.tool5.Circular = True
        Me.tool5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tool5.ClipImage = True
        Me.tool5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.tool5.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tool5.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tool5.FillColor = System.Drawing.Color.Transparent
        Me.tool5.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tool5.ForeColor = System.Drawing.Color.White
        Me.tool5.HoverColor = System.Drawing.Color.Transparent
        Me.tool5.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tool5.HoverRingColor = System.Drawing.Color.Empty
        Me.tool5.HoverRingColor2 = System.Drawing.Color.Empty
        Me.tool5.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.tool5.ImagePadding = 0
        Me.tool5.Location = New System.Drawing.Point(250, 36)
        Me.tool5.Name = "tool5"
        Me.tool5.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.tool5.PressedColor = System.Drawing.Color.Transparent
        Me.tool5.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tool5.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.tool5.RingColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.tool5.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.tool5.RingThickness = 2
        Me.tool5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tool5.Size = New System.Drawing.Size(40, 40)
        Me.tool5.TabIndex = 6
        Me.tool5.Text = "End"
        Me.tool5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tool5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tool5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tool5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardHealth
        '
        Me.cardHealth.BackColor = System.Drawing.Color.Transparent
        Me.cardHealth.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardHealth.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardHealth.BorderRadius = 18
        Me.cardHealth.Controls.Add(Me.lblHeT)
        Me.cardHealth.Controls.Add(Me.gaPing)
        Me.cardHealth.Controls.Add(Me.tmSession)
        Me.cardHealth.Controls.Add(Me.lblUp)
        Me.cardHealth.Controls.Add(Me.pbUp)
        Me.cardHealth.Controls.Add(Me.lblDown)
        Me.cardHealth.Controls.Add(Me.pbDown)
        Me.cardHealth.Controls.Add(Me.lblFps)
        Me.cardHealth.Controls.Add(Me.tbFps)
        Me.cardHealth.FillColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.cardHealth.FillGradientColor = System.Drawing.Color.Empty
        Me.cardHealth.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardHealth.HoverFillColor = System.Drawing.Color.Empty
        Me.cardHealth.Location = New System.Drawing.Point(689, 340)
        Me.cardHealth.Name = "cardHealth"
        Me.cardHealth.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardHealth.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardHealth.Size = New System.Drawing.Size(309, 260)
        Me.cardHealth.TabIndex = 6
        '
        'lblHeT
        '
        Me.lblHeT.AnimationColor = System.Drawing.Color.Empty
        Me.lblHeT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblHeT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblHeT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblHeT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblHeT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblHeT.GlowColor = System.Drawing.Color.Empty
        Me.lblHeT.HighlightColor = System.Drawing.Color.Empty
        Me.lblHeT.LineColor = System.Drawing.Color.Empty
        Me.lblHeT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblHeT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblHeT.Location = New System.Drawing.Point(19, 10)
        Me.lblHeT.Name = "lblHeT"
        Me.lblHeT.OutlineColor = System.Drawing.Color.Empty
        Me.lblHeT.ShadowColor = System.Drawing.Color.Empty
        Me.lblHeT.Size = New System.Drawing.Size(214, 23)
        Me.lblHeT.TabIndex = 0
        Me.lblHeT.Text = "Connection health"
        Me.lblHeT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblHeT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblHeT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblHeT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblHeT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'gaPing
        '
        Me.gaPing.BackColor = System.Drawing.Color.Transparent
        Me.gaPing.Caption = "latency"
        Me.gaPing.CaptionFont = Nothing
        Me.gaPing.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gaPing.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.gaPing.Location = New System.Drawing.Point(14, 36)
        Me.gaPing.Maximum = 200.0!
        Me.gaPing.Name = "gaPing"
        Me.gaPing.SecondaryColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.gaPing.Size = New System.Drawing.Size(120, 121)
        Me.gaPing.Suffix = " ms"
        Me.gaPing.TabIndex = 1
        Me.gaPing.TabStop = False
        Me.gaPing.Thickness = 11
        Me.gaPing.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gaPing.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gaPing.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gaPing.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gaPing.TrackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(76, Byte), Integer))
        Me.gaPing.Value = 34.0!
        Me.gaPing.ValueColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.gaPing.ValueFont = Nothing
        '
        'tmSession
        '
        Me.tmSession.AccentColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tmSession.AccentColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.tmSession.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.tmSession.Caption = "Session time"
        Me.tmSession.Duration = System.TimeSpan.Parse("00:01:00")
        Me.tmSession.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.tmSession.ForeColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.tmSession.Location = New System.Drawing.Point(146, 42)
        Me.tmSession.Mode = monstermcGuiDll.MTimerMode.Stopwatch
        Me.tmSession.Name = "tmSession"
        Me.tmSession.RingThickness = 8
        Me.tmSession.ShowButtons = False
        Me.tmSession.Size = New System.Drawing.Size(151, 111)
        Me.tmSession.TabIndex = 2
        Me.tmSession.TrackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(76, Byte), Integer))
        Me.tmSession.WarningColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(99, Byte), Integer))
        '
        'lblUp
        '
        Me.lblUp.AnimationColor = System.Drawing.Color.Empty
        Me.lblUp.BackGradientColor = System.Drawing.Color.Empty
        Me.lblUp.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblUp.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblUp.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblUp.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblUp.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.lblUp.GlowColor = System.Drawing.Color.Empty
        Me.lblUp.HighlightColor = System.Drawing.Color.Empty
        Me.lblUp.LineColor = System.Drawing.Color.Empty
        Me.lblUp.LineGradientColor = System.Drawing.Color.Empty
        Me.lblUp.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblUp.Location = New System.Drawing.Point(19, 165)
        Me.lblUp.Name = "lblUp"
        Me.lblUp.OutlineColor = System.Drawing.Color.Empty
        Me.lblUp.ShadowColor = System.Drawing.Color.Empty
        Me.lblUp.Size = New System.Drawing.Size(86, 17)
        Me.lblUp.TabIndex = 3
        Me.lblUp.Text = "Upload"
        Me.lblUp.TextGradientColor = System.Drawing.Color.Empty
        Me.lblUp.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblUp.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblUp.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblUp.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pbUp
        '
        Me.pbUp.BackColor = System.Drawing.Color.Transparent
        Me.pbUp.BarColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pbUp.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.pbUp.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pbUp.BorderRadius = 6
        Me.pbUp.BufferColor = System.Drawing.Color.Empty
        Me.pbUp.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pbUp.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pbUp.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pbUp.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pbUp.Location = New System.Drawing.Point(94, 167)
        Me.pbUp.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbUp.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pbUp.Name = "pbUp"
        Me.pbUp.Size = New System.Drawing.Size(195, 10)
        Me.pbUp.TabIndex = 4
        Me.pbUp.TextColorOnBar = System.Drawing.Color.White
        Me.pbUp.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pbUp.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pbUp.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pbUp.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbUp.TrackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(76, Byte), Integer))
        Me.pbUp.Value = 38.0!
        '
        'lblDown
        '
        Me.lblDown.AnimationColor = System.Drawing.Color.Empty
        Me.lblDown.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDown.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDown.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDown.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDown.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblDown.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.lblDown.GlowColor = System.Drawing.Color.Empty
        Me.lblDown.HighlightColor = System.Drawing.Color.Empty
        Me.lblDown.LineColor = System.Drawing.Color.Empty
        Me.lblDown.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDown.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDown.Location = New System.Drawing.Point(19, 187)
        Me.lblDown.Name = "lblDown"
        Me.lblDown.OutlineColor = System.Drawing.Color.Empty
        Me.lblDown.ShadowColor = System.Drawing.Color.Empty
        Me.lblDown.Size = New System.Drawing.Size(86, 17)
        Me.lblDown.TabIndex = 5
        Me.lblDown.Text = "Download"
        Me.lblDown.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDown.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDown.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDown.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDown.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pbDown
        '
        Me.pbDown.BackColor = System.Drawing.Color.Transparent
        Me.pbDown.BarColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.pbDown.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.pbDown.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pbDown.BorderRadius = 6
        Me.pbDown.BufferColor = System.Drawing.Color.Empty
        Me.pbDown.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pbDown.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pbDown.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pbDown.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pbDown.Location = New System.Drawing.Point(94, 190)
        Me.pbDown.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbDown.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pbDown.Name = "pbDown"
        Me.pbDown.Shimmer = True
        Me.pbDown.Size = New System.Drawing.Size(195, 10)
        Me.pbDown.TabIndex = 6
        Me.pbDown.TextColorOnBar = System.Drawing.Color.White
        Me.pbDown.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pbDown.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pbDown.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pbDown.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbDown.TrackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(76, Byte), Integer))
        Me.pbDown.Value = 72.0!
        '
        'lblFps
        '
        Me.lblFps.AnimationColor = System.Drawing.Color.Empty
        Me.lblFps.BackGradientColor = System.Drawing.Color.Empty
        Me.lblFps.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblFps.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblFps.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblFps.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblFps.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.lblFps.GlowColor = System.Drawing.Color.Empty
        Me.lblFps.HighlightColor = System.Drawing.Color.Empty
        Me.lblFps.LineColor = System.Drawing.Color.Empty
        Me.lblFps.LineGradientColor = System.Drawing.Color.Empty
        Me.lblFps.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblFps.Location = New System.Drawing.Point(19, 211)
        Me.lblFps.Name = "lblFps"
        Me.lblFps.OutlineColor = System.Drawing.Color.Empty
        Me.lblFps.ShadowColor = System.Drawing.Color.Empty
        Me.lblFps.Size = New System.Drawing.Size(86, 17)
        Me.lblFps.TabIndex = 7
        Me.lblFps.Text = "Frame rate"
        Me.lblFps.TextGradientColor = System.Drawing.Color.Empty
        Me.lblFps.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblFps.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblFps.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblFps.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tbFps
        '
        Me.tbFps.AccentColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tbFps.BubbleColor = System.Drawing.Color.Empty
        Me.tbFps.BubbleTextColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tbFps.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tbFps.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tbFps.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.tbFps.LabelColor = System.Drawing.Color.Empty
        Me.tbFps.Location = New System.Drawing.Point(94, 206)
        Me.tbFps.Maximum = 60
        Me.tbFps.Minimum = 10
        Me.tbFps.Name = "tbFps"
        Me.tbFps.Size = New System.Drawing.Size(195, 29)
        Me.tbFps.TabIndex = 8
        Me.tbFps.ThumbBorderColor = System.Drawing.Color.Empty
        Me.tbFps.ThumbColor = System.Drawing.Color.White
        Me.tbFps.TickColor = System.Drawing.Color.Empty
        Me.tbFps.TickLabels = New String(-1) {}
        Me.tbFps.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tbFps.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tbFps.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tbFps.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tbFps.TrackBorderColor = System.Drawing.Color.Empty
        Me.tbFps.TrackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(76, Byte), Integer))
        Me.tbFps.Value = 30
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
        'FormRemoteTool
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(16, Byte), Integer), CType(CType(26, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1011, 659)
        Me.Controls.Add(Me.bg)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormRemoteTool"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Remote Tool"
        Me.bg.ResumeLayout(False)
        Me.header.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.cardDev.ResumeLayout(False)
        Me.cardPerm.ResumeLayout(False)
        Me.cardConn.ResumeLayout(False)
        Me.cardRecent.ResumeLayout(False)
        Me.rec0.ResumeLayout(False)
        Me.rec1.ResumeLayout(False)
        Me.rec2.ResumeLayout(False)
        Me.rec3.ResumeLayout(False)
        Me.cardScreen.ResumeLayout(False)
        Me.screen.ResumeLayout(False)
        Me.cardTool.ResumeLayout(False)
        Me.cardHealth.ResumeLayout(False)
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
    Friend WithEvents ctlBox As monstermcGuiDll.MControlBox
    Friend WithEvents pnlRoot As monstermcGuiDll.MContainer
    Friend WithEvents cardDev As monstermcGuiDll.MPanel
    Friend WithEvents lblDevT As monstermcGuiDll.MLabel
    Friend WithEvents lblDevN As monstermcGuiDll.MLabel
    Friend WithEvents lblIdCap As monstermcGuiDll.MLabel
    Friend WithEvents lblId As monstermcGuiDll.MLabel
    Friend WithEvents lblPwCap As monstermcGuiDll.MLabel
    Friend WithEvents txtPw As monstermcGuiDll.MTextBox
    Friend WithEvents btnCopy As monstermcGuiDll.MGradientButton
    Friend WithEvents btnNewPw As monstermcGuiDll.MGradientButton
    Friend WithEvents indReady As monstermcGuiDll.MProgressIndicator
    Friend WithEvents lblReady As monstermcGuiDll.MLabel
    Friend WithEvents cardPerm As monstermcGuiDll.MPanel
    Friend WithEvents lblPermT As monstermcGuiDll.MLabel
    Friend WithEvents sepPerm As monstermcGuiDll.MHSeparator
    Friend WithEvents lblPm0 As monstermcGuiDll.MLabel
    Friend WithEvents swPm0 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblPm1 As monstermcGuiDll.MLabel
    Friend WithEvents swPm1 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblPm2 As monstermcGuiDll.MLabel
    Friend WithEvents swPm2 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblPm3 As monstermcGuiDll.MLabel
    Friend WithEvents swPm3 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblPm4 As monstermcGuiDll.MLabel
    Friend WithEvents swPm4 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblPm5 As monstermcGuiDll.MLabel
    Friend WithEvents swPm5 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents cardConn As monstermcGuiDll.MPanel
    Friend WithEvents lblConT As monstermcGuiDll.MLabel
    Friend WithEvents sepCon As monstermcGuiDll.MHSeparator
    Friend WithEvents txtRemote As monstermcGuiDll.MTextBox
    Friend WithEvents txtRemotePw As monstermcGuiDll.MTextBox
    Friend WithEvents cmbMode As monstermcGuiDll.MComboBox
    Friend WithEvents lblQual As monstermcGuiDll.MLabel
    Friend WithEvents rdoQ0 As monstermcGuiDll.MRadioButton
    Friend WithEvents rdoQ1 As monstermcGuiDll.MRadioButton
    Friend WithEvents rdoQ2 As monstermcGuiDll.MRadioButton
    Friend WithEvents chkRem As monstermcGuiDll.MCheckBox
    Friend WithEvents btnConnect As monstermcGuiDll.MGradientButton
    Friend WithEvents cardRecent As monstermcGuiDll.MPanel
    Friend WithEvents lblRecT As monstermcGuiDll.MLabel
    Friend WithEvents rec0 As monstermcGuiDll.MPanel
    Friend WithEvents avRec0 As monstermcGuiDll.MCircleButton
    Friend WithEvents nmRec0 As monstermcGuiDll.MLabel
    Friend WithEvents idRec0 As monstermcGuiDll.MLabel
    Friend WithEvents hovRec0 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents rec1 As monstermcGuiDll.MPanel
    Friend WithEvents avRec1 As monstermcGuiDll.MCircleButton
    Friend WithEvents nmRec1 As monstermcGuiDll.MLabel
    Friend WithEvents idRec1 As monstermcGuiDll.MLabel
    Friend WithEvents hovRec1 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents rec2 As monstermcGuiDll.MPanel
    Friend WithEvents avRec2 As monstermcGuiDll.MCircleButton
    Friend WithEvents nmRec2 As monstermcGuiDll.MLabel
    Friend WithEvents idRec2 As monstermcGuiDll.MLabel
    Friend WithEvents hovRec2 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents rec3 As monstermcGuiDll.MPanel
    Friend WithEvents avRec3 As monstermcGuiDll.MCircleButton
    Friend WithEvents nmRec3 As monstermcGuiDll.MLabel
    Friend WithEvents idRec3 As monstermcGuiDll.MLabel
    Friend WithEvents hovRec3 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents cardScreen As monstermcGuiDll.MPanel
    Friend WithEvents lblScrT As monstermcGuiDll.MLabel
    Friend WithEvents lblScrSt As monstermcGuiDll.MLabel
    Friend WithEvents screen As monstermcGuiDll.MPanel
    Friend WithEvents indScreen As monstermcGuiDll.MProgressIndicator
    Friend WithEvents lblScreen As monstermcGuiDll.MLabel
    Friend WithEvents lblScreen2 As monstermcGuiDll.MLabel
    Friend WithEvents cardTool As monstermcGuiDll.MPanel
    Friend WithEvents lblToolT As monstermcGuiDll.MLabel
    Friend WithEvents tool0 As monstermcGuiDll.MCircleButton
    Friend WithEvents tool1 As monstermcGuiDll.MCircleButton
    Friend WithEvents tool2 As monstermcGuiDll.MCircleButton
    Friend WithEvents tool3 As monstermcGuiDll.MCircleButton
    Friend WithEvents tool4 As monstermcGuiDll.MCircleButton
    Friend WithEvents tool5 As monstermcGuiDll.MCircleButton
    Friend WithEvents cardHealth As monstermcGuiDll.MPanel
    Friend WithEvents lblHeT As monstermcGuiDll.MLabel
    Friend WithEvents gaPing As monstermcGuiDll.MRadialGauge
    Friend WithEvents tmSession As monstermcGuiDll.MTimerDisplay
    Friend WithEvents lblUp As monstermcGuiDll.MLabel
    Friend WithEvents pbUp As monstermcGuiDll.MProgressBar
    Friend WithEvents lblDown As monstermcGuiDll.MLabel
    Friend WithEvents pbDown As monstermcGuiDll.MProgressBar
    Friend WithEvents lblFps As monstermcGuiDll.MLabel
    Friend WithEvents tbFps As monstermcGuiDll.MTrackBar
    Friend WithEvents shadow As monstermcGuiDll.MShadowForm
    Friend WithEvents resizer As monstermcGuiDll.MResizeForm
    Friend WithEvents dragger As monstermcGuiDll.MDragControl
    Friend WithEvents closer As monstermcGuiDll.MCloseForm
End Class