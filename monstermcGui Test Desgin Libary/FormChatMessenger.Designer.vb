' monstermcGui Test Desgin Libary - "Messages" (dark, frameless, no theme frame)
' Window chrome is built from standalone components: MGradientPanel + MPanel header + MControlBox + MShadowForm + MResizeForm + MDragControl + MCloseForm.
' Add a Form named FormChatMessenger and replace its Designer file with this one.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormChatMessenger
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
        Me.ctlBox = New monstermcGuiDll.MControlBox()
        Me.pnlRoot = New monstermcGuiDll.MContainer()
        Me.sidebar = New monstermcGuiDll.MPanel()
        Me.avatarSelf = New monstermcGuiDll.MCircleButton()
        Me.btnNewChat = New monstermcGuiDll.MButtonHoverEffect()
        Me.btnMenu = New monstermcGuiDll.MButtonHoverEffect()
        Me.txtFilter = New monstermcGuiDll.MTextBox()
        Me.chipAll = New monstermcGuiDll.MChip()
        Me.chipUnread = New monstermcGuiDll.MChip()
        Me.chipGroups = New monstermcGuiDll.MChip()
        Me.sepList = New monstermcGuiDll.MHSeparator()
        Me.rowLayla = New monstermcGuiDll.MPanel()
        Me.accentLayla = New monstermcGuiDll.MPanel()
        Me.avatarLayla = New monstermcGuiDll.MCircleButton()
        Me.lblNameLayla = New monstermcGuiDll.MLabel()
        Me.lblPreviewLayla = New monstermcGuiDll.MLabel()
        Me.lblTimeLayla = New monstermcGuiDll.MLabel()
        Me.badgeLayla = New monstermcGuiDll.MBadge()
        Me.rowMarketing = New monstermcGuiDll.MPanel()
        Me.avatarMarketing = New monstermcGuiDll.MCircleButton()
        Me.lblNameMarketing = New monstermcGuiDll.MLabel()
        Me.lblPreviewMarketing = New monstermcGuiDll.MLabel()
        Me.lblTimeMarketing = New monstermcGuiDll.MLabel()
        Me.rowOmar = New monstermcGuiDll.MPanel()
        Me.avatarOmar = New monstermcGuiDll.MCircleButton()
        Me.lblNameOmar = New monstermcGuiDll.MLabel()
        Me.lblPreviewOmar = New monstermcGuiDll.MLabel()
        Me.lblTimeOmar = New monstermcGuiDll.MLabel()
        Me.rowMama = New monstermcGuiDll.MPanel()
        Me.avatarMama = New monstermcGuiDll.MCircleButton()
        Me.lblNameMama = New monstermcGuiDll.MLabel()
        Me.lblPreviewMama = New monstermcGuiDll.MLabel()
        Me.lblTimeMama = New monstermcGuiDll.MLabel()
        Me.badgeMama = New monstermcGuiDll.MBadge()
        Me.rowDevSupport = New monstermcGuiDll.MPanel()
        Me.avatarDevSupport = New monstermcGuiDll.MCircleButton()
        Me.lblNameDevSupport = New monstermcGuiDll.MLabel()
        Me.lblPreviewDevSupport = New monstermcGuiDll.MLabel()
        Me.lblTimeDevSupport = New monstermcGuiDll.MLabel()
        Me.rowNovaStudio = New monstermcGuiDll.MPanel()
        Me.avatarNovaStudio = New monstermcGuiDll.MCircleButton()
        Me.lblNameNovaStudio = New monstermcGuiDll.MLabel()
        Me.lblPreviewNovaStudio = New monstermcGuiDll.MLabel()
        Me.lblTimeNovaStudio = New monstermcGuiDll.MLabel()
        Me.conversation = New monstermcGuiDll.MPanel()
        Me.bubbleb1 = New monstermcGuiDll.MPanel()
        Me.lblTextb1 = New monstermcGuiDll.MLabel()
        Me.lblTimeb1 = New monstermcGuiDll.MLabel()
        Me.bubbleb2 = New monstermcGuiDll.MPanel()
        Me.lblTextb2 = New monstermcGuiDll.MLabel()
        Me.lblTimeb2 = New monstermcGuiDll.MLabel()
        Me.bubbleb3 = New monstermcGuiDll.MPanel()
        Me.lblTextb3 = New monstermcGuiDll.MLabel()
        Me.lblTimeb3 = New monstermcGuiDll.MLabel()
        Me.bubbleb4 = New monstermcGuiDll.MPanel()
        Me.lblTextb4 = New monstermcGuiDll.MLabel()
        Me.lblTimeb4 = New monstermcGuiDll.MLabel()
        Me.bubbleb5 = New monstermcGuiDll.MPanel()
        Me.lblTextb5 = New monstermcGuiDll.MLabel()
        Me.btnPlayVoice = New monstermcGuiDll.MCircleButton()
        Me.barVoice = New monstermcGuiDll.MProgressBar()
        Me.lblVoiceDur = New monstermcGuiDll.MLabel()
        Me.lblTimeb5 = New monstermcGuiDll.MLabel()
        Me.bubbleb6 = New monstermcGuiDll.MPanel()
        Me.lblTextb6 = New monstermcGuiDll.MLabel()
        Me.lblTimeb6 = New monstermcGuiDll.MLabel()
        Me.convInputBar = New monstermcGuiDll.MPanel()
        Me.btnEmoji = New monstermcGuiDll.MButtonHoverEffect()
        Me.btnAttach = New monstermcGuiDll.MButtonHoverEffect()
        Me.txtMessage = New monstermcGuiDll.MTextBox()
        Me.btnSend = New monstermcGuiDll.MGradientButton()
        Me.convHeader = New monstermcGuiDll.MPanel()
        Me.avatarActive = New monstermcGuiDll.MCircleButton()
        Me.lblActiveName = New monstermcGuiDll.MLabel()
        Me.pillOnline = New monstermcGuiDll.MLabel()
        Me.btnCallVideo = New monstermcGuiDll.MButtonHoverEffect()
        Me.btnCallVoice = New monstermcGuiDll.MButtonHoverEffect()
        Me.btnSearchChat = New monstermcGuiDll.MButtonHoverEffect()
        Me.sepHeader = New monstermcGuiDll.MHSeparator()
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.bg.SuspendLayout()
        Me.header.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.sidebar.SuspendLayout()
        Me.rowLayla.SuspendLayout()
        Me.rowMarketing.SuspendLayout()
        Me.rowOmar.SuspendLayout()
        Me.rowMama.SuspendLayout()
        Me.rowDevSupport.SuspendLayout()
        Me.rowNovaStudio.SuspendLayout()
        Me.conversation.SuspendLayout()
        Me.bubbleb1.SuspendLayout()
        Me.bubbleb2.SuspendLayout()
        Me.bubbleb3.SuspendLayout()
        Me.bubbleb4.SuspendLayout()
        Me.bubbleb5.SuspendLayout()
        Me.bubbleb6.SuspendLayout()
        Me.convInputBar.SuspendLayout()
        Me.convHeader.SuspendLayout()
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
        Me.bg.EndColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(25, Byte), Integer))
        Me.bg.GradientAngle = 135.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bg.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bg.Size = New System.Drawing.Size(1200, 745)
        Me.bg.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bg.StartColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(13, Byte), Integer), CType(CType(15, Byte), Integer))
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
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.Elevation = 2
        Me.header.FillColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(51, Byte), Integer))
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
        Me.avBrand.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avBrand.PressedColor = System.Drawing.Color.Transparent
        Me.avBrand.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avBrand.RingColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(132, Byte), Integer))
        Me.avBrand.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.avBrand.RingThickness = 2
        Me.avBrand.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.Size = New System.Drawing.Size(38, 38)
        Me.avBrand.TabIndex = 0
        Me.avBrand.Text = "W"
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
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.lblBrand.GlowColor = System.Drawing.Color.Empty
        Me.lblBrand.HighlightColor = System.Drawing.Color.Empty
        Me.lblBrand.LineColor = System.Drawing.Color.Empty
        Me.lblBrand.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBrand.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBrand.Location = New System.Drawing.Point(65, 7)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.OutlineColor = System.Drawing.Color.Empty
        Me.lblBrand.ShadowColor = System.Drawing.Color.Empty
        Me.lblBrand.Size = New System.Drawing.Size(189, 28)
        Me.lblBrand.TabIndex = 1
        Me.lblBrand.Text = "Messages"
        Me.lblBrand.TextGradientColor = System.Drawing.Color.Empty
        Me.lblBrand.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBrand.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBrand.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBrand.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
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
        Me.ctlBox.TabIndex = 2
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
        Me.pnlRoot.Controls.Add(Me.sidebar)
        Me.pnlRoot.Controls.Add(Me.conversation)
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
        'sidebar
        '
        Me.sidebar.BackColor = System.Drawing.Color.Transparent
        Me.sidebar.BorderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.sidebar.BorderGradientColor = System.Drawing.Color.Empty
        Me.sidebar.BorderRadius = 16
        Me.sidebar.Controls.Add(Me.avatarSelf)
        Me.sidebar.Controls.Add(Me.btnNewChat)
        Me.sidebar.Controls.Add(Me.btnMenu)
        Me.sidebar.Controls.Add(Me.txtFilter)
        Me.sidebar.Controls.Add(Me.chipAll)
        Me.sidebar.Controls.Add(Me.chipUnread)
        Me.sidebar.Controls.Add(Me.chipGroups)
        Me.sidebar.Controls.Add(Me.sepList)
        Me.sidebar.Controls.Add(Me.rowLayla)
        Me.sidebar.Controls.Add(Me.rowMarketing)
        Me.sidebar.Controls.Add(Me.rowOmar)
        Me.sidebar.Controls.Add(Me.rowMama)
        Me.sidebar.Controls.Add(Me.rowDevSupport)
        Me.sidebar.Controls.Add(Me.rowNovaStudio)
        Me.sidebar.FillColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.sidebar.FillGradientColor = System.Drawing.Color.Empty
        Me.sidebar.HoverBorderColor = System.Drawing.Color.Empty
        Me.sidebar.HoverFillColor = System.Drawing.Color.Empty
        Me.sidebar.Location = New System.Drawing.Point(14, 10)
        Me.sidebar.Name = "sidebar"
        Me.sidebar.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.sidebar.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.sidebar.Size = New System.Drawing.Size(326, 676)
        Me.sidebar.TabIndex = 0
        '
        'avatarSelf
        '
        Me.avatarSelf.BackColor = System.Drawing.Color.Transparent
        Me.avatarSelf.BadgeBorderColor = System.Drawing.Color.White
        Me.avatarSelf.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avatarSelf.BadgeTextColor = System.Drawing.Color.White
        Me.avatarSelf.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avatarSelf.BorderRadius = 9999
        Me.avatarSelf.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avatarSelf.CheckedRingColor = System.Drawing.Color.Empty
        Me.avatarSelf.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avatarSelf.Circular = True
        Me.avatarSelf.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avatarSelf.ClipImage = True
        Me.avatarSelf.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avatarSelf.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avatarSelf.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avatarSelf.FillColor = System.Drawing.Color.Transparent
        Me.avatarSelf.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.avatarSelf.ForeColor = System.Drawing.Color.White
        Me.avatarSelf.HoverColor = System.Drawing.Color.Transparent
        Me.avatarSelf.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarSelf.HoverRingColor = System.Drawing.Color.Empty
        Me.avatarSelf.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avatarSelf.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avatarSelf.ImagePadding = 0
        Me.avatarSelf.Location = New System.Drawing.Point(14, 12)
        Me.avatarSelf.Name = "avatarSelf"
        Me.avatarSelf.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avatarSelf.PressedColor = System.Drawing.Color.Transparent
        Me.avatarSelf.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarSelf.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avatarSelf.RingColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(132, Byte), Integer))
        Me.avatarSelf.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.avatarSelf.RingThickness = 2
        Me.avatarSelf.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarSelf.Size = New System.Drawing.Size(35, 35)
        Me.avatarSelf.TabIndex = 0
        Me.avatarSelf.Text = "Y"
        Me.avatarSelf.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avatarSelf.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avatarSelf.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avatarSelf.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnNewChat
        '
        Me.btnNewChat.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnNewChat.ColorHover = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnNewChat.ColorNone = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnNewChat.CornerRadius = 17
        Me.btnNewChat.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnNewChat.FillHoverColor = System.Drawing.Color.Empty
        Me.btnNewChat.ForeColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.btnNewChat.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnNewChat.Location = New System.Drawing.Point(249, 14)
        Me.btnNewChat.Name = "btnNewChat"
        Me.btnNewChat.Size = New System.Drawing.Size(29, 29)
        Me.btnNewChat.TabIndex = 1
        Me.btnNewChat.Text = "✏"
        Me.btnNewChat.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.btnNewChat.TextHoverColor = System.Drawing.Color.Empty
        Me.btnNewChat.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnNewChat.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnNewChat.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnNewChat.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnMenu
        '
        Me.btnMenu.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnMenu.ColorHover = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnMenu.ColorNone = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnMenu.CornerRadius = 17
        Me.btnMenu.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnMenu.FillHoverColor = System.Drawing.Color.Empty
        Me.btnMenu.ForeColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.btnMenu.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnMenu.Location = New System.Drawing.Point(283, 14)
        Me.btnMenu.Name = "btnMenu"
        Me.btnMenu.Size = New System.Drawing.Size(29, 29)
        Me.btnMenu.TabIndex = 2
        Me.btnMenu.Text = "⋮"
        Me.btnMenu.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.btnMenu.TextHoverColor = System.Drawing.Color.Empty
        Me.btnMenu.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnMenu.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnMenu.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnMenu.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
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
        Me.txtFilter.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtFilter.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtFilter.HelperColor = System.Drawing.Color.Empty
        Me.txtFilter.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtFilter.HoverFillColor = System.Drawing.Color.Empty
        Me.txtFilter.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtFilter.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtFilter.LeftIcon = monstermcGuiDll.MTextIcon.Search
        Me.txtFilter.Location = New System.Drawing.Point(14, 57)
        Me.txtFilter.Name = "txtFilter"
        Me.txtFilter.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtFilter.PlaceholderText = "Search or start new chat"
        Me.txtFilter.ShowClearButton = True
        Me.txtFilter.Size = New System.Drawing.Size(298, 31)
        Me.txtFilter.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtFilter.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtFilter.TabIndex = 3
        Me.txtFilter.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtFilter.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtFilter.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtFilter.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtFilter.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'chipAll
        '
        Me.chipAll.BackColor = System.Drawing.Color.Transparent
        Me.chipAll.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chipAll.BorderRadius = 15
        Me.chipAll.Checkable = True
        Me.chipAll.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chipAll.CloseColor = System.Drawing.Color.Empty
        Me.chipAll.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipAll.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipAll.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chipAll.FillColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.chipAll.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipAll.ForeColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.chipAll.HoverColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.chipAll.ImageSize = 18
        Me.chipAll.ImageSpacing = 6
        Me.chipAll.Location = New System.Drawing.Point(14, 97)
        Me.chipAll.Name = "chipAll"
        Me.chipAll.PressedColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.chipAll.Selected = True
        Me.chipAll.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(132, Byte), Integer))
        Me.chipAll.SelectedTextColor = System.Drawing.Color.White
        Me.chipAll.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipAll.Size = New System.Drawing.Size(63, 26)
        Me.chipAll.TabIndex = 4
        Me.chipAll.Text = "All"
        Me.chipAll.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipAll.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chipAll.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipAll.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chipUnread
        '
        Me.chipUnread.BackColor = System.Drawing.Color.Transparent
        Me.chipUnread.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chipUnread.BorderRadius = 15
        Me.chipUnread.Checkable = True
        Me.chipUnread.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chipUnread.CloseColor = System.Drawing.Color.Empty
        Me.chipUnread.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipUnread.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipUnread.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chipUnread.FillColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.chipUnread.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipUnread.ForeColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.chipUnread.HoverColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.chipUnread.ImageSize = 18
        Me.chipUnread.ImageSpacing = 6
        Me.chipUnread.Location = New System.Drawing.Point(84, 97)
        Me.chipUnread.Name = "chipUnread"
        Me.chipUnread.PressedColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.chipUnread.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(132, Byte), Integer))
        Me.chipUnread.SelectedTextColor = System.Drawing.Color.White
        Me.chipUnread.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipUnread.Size = New System.Drawing.Size(74, 26)
        Me.chipUnread.TabIndex = 5
        Me.chipUnread.Text = "Unread"
        Me.chipUnread.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipUnread.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chipUnread.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipUnread.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chipGroups
        '
        Me.chipGroups.BackColor = System.Drawing.Color.Transparent
        Me.chipGroups.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chipGroups.BorderRadius = 15
        Me.chipGroups.Checkable = True
        Me.chipGroups.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chipGroups.CloseColor = System.Drawing.Color.Empty
        Me.chipGroups.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipGroups.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipGroups.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chipGroups.FillColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.chipGroups.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipGroups.ForeColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.chipGroups.HoverColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.chipGroups.ImageSize = 18
        Me.chipGroups.ImageSpacing = 6
        Me.chipGroups.Location = New System.Drawing.Point(168, 97)
        Me.chipGroups.Name = "chipGroups"
        Me.chipGroups.PressedColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.chipGroups.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(132, Byte), Integer))
        Me.chipGroups.SelectedTextColor = System.Drawing.Color.White
        Me.chipGroups.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipGroups.Size = New System.Drawing.Size(74, 26)
        Me.chipGroups.TabIndex = 6
        Me.chipGroups.Text = "Groups"
        Me.chipGroups.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipGroups.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chipGroups.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipGroups.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepList
        '
        Me.sepList.BackColor = System.Drawing.Color.Transparent
        Me.sepList.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepList.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepList.HoverColor = System.Drawing.Color.Empty
        Me.sepList.LineColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.sepList.Location = New System.Drawing.Point(14, 133)
        Me.sepList.Name = "sepList"
        Me.sepList.OrnamentColor = System.Drawing.Color.Empty
        Me.sepList.Size = New System.Drawing.Size(298, 7)
        Me.sepList.TabIndex = 7
        Me.sepList.TabStop = False
        Me.sepList.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepList.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepList.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepList.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rowLayla
        '
        Me.rowLayla.BackColor = System.Drawing.Color.Transparent
        Me.rowLayla.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rowLayla.BorderGradientColor = System.Drawing.Color.Empty
        Me.rowLayla.BorderRadius = 12
        Me.rowLayla.BorderThickness = 0
        Me.rowLayla.Controls.Add(Me.accentLayla)
        Me.rowLayla.Controls.Add(Me.avatarLayla)
        Me.rowLayla.Controls.Add(Me.lblNameLayla)
        Me.rowLayla.Controls.Add(Me.lblPreviewLayla)
        Me.rowLayla.Controls.Add(Me.lblTimeLayla)
        Me.rowLayla.Controls.Add(Me.badgeLayla)
        Me.rowLayla.FillColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(57, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.rowLayla.FillGradientColor = System.Drawing.Color.Empty
        Me.rowLayla.HoverBorderColor = System.Drawing.Color.Empty
        Me.rowLayla.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.rowLayla.Location = New System.Drawing.Point(14, 146)
        Me.rowLayla.Name = "rowLayla"
        Me.rowLayla.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rowLayla.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rowLayla.Size = New System.Drawing.Size(298, 55)
        Me.rowLayla.TabIndex = 8
        '
        'accentLayla
        '
        Me.accentLayla.BackColor = System.Drawing.Color.Transparent
        Me.accentLayla.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.accentLayla.BorderGradientColor = System.Drawing.Color.Empty
        Me.accentLayla.BorderRadius = 0
        Me.accentLayla.BorderThickness = 0
        Me.accentLayla.FillColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.accentLayla.FillGradientColor = System.Drawing.Color.Empty
        Me.accentLayla.HoverBorderColor = System.Drawing.Color.Empty
        Me.accentLayla.HoverFillColor = System.Drawing.Color.Empty
        Me.accentLayla.Location = New System.Drawing.Point(0, 0)
        Me.accentLayla.Name = "accentLayla"
        Me.accentLayla.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.accentLayla.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.accentLayla.Size = New System.Drawing.Size(7, 55)
        Me.accentLayla.TabIndex = 0
        '
        'avatarLayla
        '
        Me.avatarLayla.BackColor = System.Drawing.Color.Transparent
        Me.avatarLayla.BadgeBorderColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(57, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.avatarLayla.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.avatarLayla.BadgeSize = 12
        Me.avatarLayla.BadgeTextColor = System.Drawing.Color.White
        Me.avatarLayla.BadgeVisible = True
        Me.avatarLayla.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avatarLayla.BorderRadius = 9999
        Me.avatarLayla.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avatarLayla.CheckedRingColor = System.Drawing.Color.Empty
        Me.avatarLayla.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avatarLayla.Circular = True
        Me.avatarLayla.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avatarLayla.ClipImage = True
        Me.avatarLayla.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avatarLayla.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avatarLayla.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avatarLayla.FillColor = System.Drawing.Color.Transparent
        Me.avatarLayla.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.avatarLayla.ForeColor = System.Drawing.Color.White
        Me.avatarLayla.HoverColor = System.Drawing.Color.Transparent
        Me.avatarLayla.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarLayla.HoverRingColor = System.Drawing.Color.Empty
        Me.avatarLayla.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avatarLayla.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avatarLayla.ImagePadding = 0
        Me.avatarLayla.Location = New System.Drawing.Point(9, 8)
        Me.avatarLayla.Name = "avatarLayla"
        Me.avatarLayla.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avatarLayla.PressedColor = System.Drawing.Color.Transparent
        Me.avatarLayla.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarLayla.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avatarLayla.RingColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(136, Byte), Integer))
        Me.avatarLayla.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(221, Byte), Integer), CType(CType(193, Byte), Integer))
        Me.avatarLayla.RingThickness = 2
        Me.avatarLayla.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarLayla.Size = New System.Drawing.Size(40, 40)
        Me.avatarLayla.TabIndex = 1
        Me.avatarLayla.Text = "LH"
        Me.avatarLayla.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avatarLayla.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avatarLayla.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avatarLayla.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblNameLayla
        '
        Me.lblNameLayla.AnimationColor = System.Drawing.Color.Empty
        Me.lblNameLayla.BackGradientColor = System.Drawing.Color.Empty
        Me.lblNameLayla.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblNameLayla.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblNameLayla.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblNameLayla.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblNameLayla.ForeColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.lblNameLayla.GlowColor = System.Drawing.Color.Empty
        Me.lblNameLayla.HighlightColor = System.Drawing.Color.Empty
        Me.lblNameLayla.LineColor = System.Drawing.Color.Empty
        Me.lblNameLayla.LineGradientColor = System.Drawing.Color.Empty
        Me.lblNameLayla.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblNameLayla.Location = New System.Drawing.Point(57, 7)
        Me.lblNameLayla.Name = "lblNameLayla"
        Me.lblNameLayla.OutlineColor = System.Drawing.Color.Empty
        Me.lblNameLayla.ShadowColor = System.Drawing.Color.Empty
        Me.lblNameLayla.Size = New System.Drawing.Size(180, 17)
        Me.lblNameLayla.TabIndex = 2
        Me.lblNameLayla.Text = "Layla Hammoud"
        Me.lblNameLayla.TextGradientColor = System.Drawing.Color.Empty
        Me.lblNameLayla.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblNameLayla.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblNameLayla.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblNameLayla.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPreviewLayla
        '
        Me.lblPreviewLayla.AnimationColor = System.Drawing.Color.Empty
        Me.lblPreviewLayla.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPreviewLayla.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPreviewLayla.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPreviewLayla.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPreviewLayla.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblPreviewLayla.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblPreviewLayla.GlowColor = System.Drawing.Color.Empty
        Me.lblPreviewLayla.HighlightColor = System.Drawing.Color.Empty
        Me.lblPreviewLayla.LineColor = System.Drawing.Color.Empty
        Me.lblPreviewLayla.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPreviewLayla.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPreviewLayla.Location = New System.Drawing.Point(57, 26)
        Me.lblPreviewLayla.Name = "lblPreviewLayla"
        Me.lblPreviewLayla.OutlineColor = System.Drawing.Color.Empty
        Me.lblPreviewLayla.ShadowColor = System.Drawing.Color.Empty
        Me.lblPreviewLayla.Size = New System.Drawing.Size(180, 16)
        Me.lblPreviewLayla.TabIndex = 3
        Me.lblPreviewLayla.Text = "Ok shu ra2yak bel design?"
        Me.lblPreviewLayla.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPreviewLayla.TextTrimming = System.Drawing.StringTrimming.EllipsisCharacter
        Me.lblPreviewLayla.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPreviewLayla.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPreviewLayla.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPreviewLayla.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTimeLayla
        '
        Me.lblTimeLayla.AnimationColor = System.Drawing.Color.Empty
        Me.lblTimeLayla.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTimeLayla.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTimeLayla.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTimeLayla.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTimeLayla.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.lblTimeLayla.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblTimeLayla.GlowColor = System.Drawing.Color.Empty
        Me.lblTimeLayla.HighlightColor = System.Drawing.Color.Empty
        Me.lblTimeLayla.LineColor = System.Drawing.Color.Empty
        Me.lblTimeLayla.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTimeLayla.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTimeLayla.Location = New System.Drawing.Point(242, 7)
        Me.lblTimeLayla.Name = "lblTimeLayla"
        Me.lblTimeLayla.OutlineColor = System.Drawing.Color.Empty
        Me.lblTimeLayla.ShadowColor = System.Drawing.Color.Empty
        Me.lblTimeLayla.Size = New System.Drawing.Size(51, 14)
        Me.lblTimeLayla.TabIndex = 4
        Me.lblTimeLayla.Text = "9:41 AM"
        Me.lblTimeLayla.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeLayla.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTimeLayla.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTimeLayla.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTimeLayla.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTimeLayla.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'badgeLayla
        '
        Me.badgeLayla.AnchorControl = Me.avatarLayla
        Me.badgeLayla.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.badgeLayla.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.badgeLayla.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.badgeLayla.ForeColor = System.Drawing.Color.White
        Me.badgeLayla.Location = New System.Drawing.Point(34, -1)
        Me.badgeLayla.Name = "badgeLayla"
        Me.badgeLayla.RingColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(57, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.badgeLayla.Size = New System.Drawing.Size(15, 16)
        Me.badgeLayla.TabIndex = 5
        Me.badgeLayla.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.badgeLayla.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.badgeLayla.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.badgeLayla.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.badgeLayla.Value = 2
        Me.badgeLayla.Visible = False
        '
        'rowMarketing
        '
        Me.rowMarketing.BackColor = System.Drawing.Color.Transparent
        Me.rowMarketing.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rowMarketing.BorderGradientColor = System.Drawing.Color.Empty
        Me.rowMarketing.BorderRadius = 12
        Me.rowMarketing.BorderThickness = 0
        Me.rowMarketing.Controls.Add(Me.avatarMarketing)
        Me.rowMarketing.Controls.Add(Me.lblNameMarketing)
        Me.rowMarketing.Controls.Add(Me.lblPreviewMarketing)
        Me.rowMarketing.Controls.Add(Me.lblTimeMarketing)
        Me.rowMarketing.FillColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.rowMarketing.FillGradientColor = System.Drawing.Color.Empty
        Me.rowMarketing.HoverBorderColor = System.Drawing.Color.Empty
        Me.rowMarketing.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.rowMarketing.Location = New System.Drawing.Point(14, 206)
        Me.rowMarketing.Name = "rowMarketing"
        Me.rowMarketing.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rowMarketing.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rowMarketing.Size = New System.Drawing.Size(298, 55)
        Me.rowMarketing.TabIndex = 9
        '
        'avatarMarketing
        '
        Me.avatarMarketing.BackColor = System.Drawing.Color.Transparent
        Me.avatarMarketing.BadgeBorderColor = System.Drawing.Color.White
        Me.avatarMarketing.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avatarMarketing.BadgeTextColor = System.Drawing.Color.White
        Me.avatarMarketing.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avatarMarketing.BorderRadius = 9999
        Me.avatarMarketing.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avatarMarketing.CheckedRingColor = System.Drawing.Color.Empty
        Me.avatarMarketing.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avatarMarketing.Circular = True
        Me.avatarMarketing.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avatarMarketing.ClipImage = True
        Me.avatarMarketing.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avatarMarketing.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avatarMarketing.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avatarMarketing.FillColor = System.Drawing.Color.Transparent
        Me.avatarMarketing.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.avatarMarketing.ForeColor = System.Drawing.Color.White
        Me.avatarMarketing.HoverColor = System.Drawing.Color.Transparent
        Me.avatarMarketing.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarMarketing.HoverRingColor = System.Drawing.Color.Empty
        Me.avatarMarketing.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avatarMarketing.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avatarMarketing.ImagePadding = 0
        Me.avatarMarketing.Location = New System.Drawing.Point(9, 8)
        Me.avatarMarketing.Name = "avatarMarketing"
        Me.avatarMarketing.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avatarMarketing.PressedColor = System.Drawing.Color.Transparent
        Me.avatarMarketing.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarMarketing.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avatarMarketing.RingColor = System.Drawing.Color.FromArgb(CType(CType(85, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(47, Byte), Integer))
        Me.avatarMarketing.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(174, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.avatarMarketing.RingThickness = 2
        Me.avatarMarketing.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarMarketing.Size = New System.Drawing.Size(40, 40)
        Me.avatarMarketing.TabIndex = 0
        Me.avatarMarketing.Text = "MT"
        Me.avatarMarketing.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avatarMarketing.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avatarMarketing.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avatarMarketing.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblNameMarketing
        '
        Me.lblNameMarketing.AnimationColor = System.Drawing.Color.Empty
        Me.lblNameMarketing.BackGradientColor = System.Drawing.Color.Empty
        Me.lblNameMarketing.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblNameMarketing.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblNameMarketing.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblNameMarketing.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblNameMarketing.ForeColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.lblNameMarketing.GlowColor = System.Drawing.Color.Empty
        Me.lblNameMarketing.HighlightColor = System.Drawing.Color.Empty
        Me.lblNameMarketing.LineColor = System.Drawing.Color.Empty
        Me.lblNameMarketing.LineGradientColor = System.Drawing.Color.Empty
        Me.lblNameMarketing.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblNameMarketing.Location = New System.Drawing.Point(57, 7)
        Me.lblNameMarketing.Name = "lblNameMarketing"
        Me.lblNameMarketing.OutlineColor = System.Drawing.Color.Empty
        Me.lblNameMarketing.ShadowColor = System.Drawing.Color.Empty
        Me.lblNameMarketing.Size = New System.Drawing.Size(180, 17)
        Me.lblNameMarketing.TabIndex = 1
        Me.lblNameMarketing.Text = "Marketing Team"
        Me.lblNameMarketing.TextGradientColor = System.Drawing.Color.Empty
        Me.lblNameMarketing.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblNameMarketing.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblNameMarketing.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblNameMarketing.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPreviewMarketing
        '
        Me.lblPreviewMarketing.AnimationColor = System.Drawing.Color.Empty
        Me.lblPreviewMarketing.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPreviewMarketing.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPreviewMarketing.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPreviewMarketing.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPreviewMarketing.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblPreviewMarketing.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblPreviewMarketing.GlowColor = System.Drawing.Color.Empty
        Me.lblPreviewMarketing.HighlightColor = System.Drawing.Color.Empty
        Me.lblPreviewMarketing.LineColor = System.Drawing.Color.Empty
        Me.lblPreviewMarketing.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPreviewMarketing.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPreviewMarketing.Location = New System.Drawing.Point(57, 26)
        Me.lblPreviewMarketing.Name = "lblPreviewMarketing"
        Me.lblPreviewMarketing.OutlineColor = System.Drawing.Color.Empty
        Me.lblPreviewMarketing.ShadowColor = System.Drawing.Color.Empty
        Me.lblPreviewMarketing.Size = New System.Drawing.Size(180, 16)
        Me.lblPreviewMarketing.TabIndex = 2
        Me.lblPreviewMarketing.Text = "Sarah: sent the invoice"
        Me.lblPreviewMarketing.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPreviewMarketing.TextTrimming = System.Drawing.StringTrimming.EllipsisCharacter
        Me.lblPreviewMarketing.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPreviewMarketing.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPreviewMarketing.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPreviewMarketing.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTimeMarketing
        '
        Me.lblTimeMarketing.AnimationColor = System.Drawing.Color.Empty
        Me.lblTimeMarketing.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTimeMarketing.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTimeMarketing.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTimeMarketing.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTimeMarketing.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.lblTimeMarketing.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblTimeMarketing.GlowColor = System.Drawing.Color.Empty
        Me.lblTimeMarketing.HighlightColor = System.Drawing.Color.Empty
        Me.lblTimeMarketing.LineColor = System.Drawing.Color.Empty
        Me.lblTimeMarketing.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTimeMarketing.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTimeMarketing.Location = New System.Drawing.Point(242, 7)
        Me.lblTimeMarketing.Name = "lblTimeMarketing"
        Me.lblTimeMarketing.OutlineColor = System.Drawing.Color.Empty
        Me.lblTimeMarketing.ShadowColor = System.Drawing.Color.Empty
        Me.lblTimeMarketing.Size = New System.Drawing.Size(51, 14)
        Me.lblTimeMarketing.TabIndex = 3
        Me.lblTimeMarketing.Text = "9:10 AM"
        Me.lblTimeMarketing.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeMarketing.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTimeMarketing.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTimeMarketing.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTimeMarketing.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTimeMarketing.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rowOmar
        '
        Me.rowOmar.BackColor = System.Drawing.Color.Transparent
        Me.rowOmar.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rowOmar.BorderGradientColor = System.Drawing.Color.Empty
        Me.rowOmar.BorderRadius = 12
        Me.rowOmar.BorderThickness = 0
        Me.rowOmar.Controls.Add(Me.avatarOmar)
        Me.rowOmar.Controls.Add(Me.lblNameOmar)
        Me.rowOmar.Controls.Add(Me.lblPreviewOmar)
        Me.rowOmar.Controls.Add(Me.lblTimeOmar)
        Me.rowOmar.FillColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.rowOmar.FillGradientColor = System.Drawing.Color.Empty
        Me.rowOmar.HoverBorderColor = System.Drawing.Color.Empty
        Me.rowOmar.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.rowOmar.Location = New System.Drawing.Point(14, 267)
        Me.rowOmar.Name = "rowOmar"
        Me.rowOmar.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rowOmar.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rowOmar.Size = New System.Drawing.Size(298, 55)
        Me.rowOmar.TabIndex = 10
        '
        'avatarOmar
        '
        Me.avatarOmar.BackColor = System.Drawing.Color.Transparent
        Me.avatarOmar.BadgeBorderColor = System.Drawing.Color.White
        Me.avatarOmar.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avatarOmar.BadgeTextColor = System.Drawing.Color.White
        Me.avatarOmar.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avatarOmar.BorderRadius = 9999
        Me.avatarOmar.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avatarOmar.CheckedRingColor = System.Drawing.Color.Empty
        Me.avatarOmar.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avatarOmar.Circular = True
        Me.avatarOmar.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avatarOmar.ClipImage = True
        Me.avatarOmar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avatarOmar.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avatarOmar.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avatarOmar.FillColor = System.Drawing.Color.Transparent
        Me.avatarOmar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.avatarOmar.ForeColor = System.Drawing.Color.White
        Me.avatarOmar.HoverColor = System.Drawing.Color.Transparent
        Me.avatarOmar.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarOmar.HoverRingColor = System.Drawing.Color.Empty
        Me.avatarOmar.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avatarOmar.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avatarOmar.ImagePadding = 0
        Me.avatarOmar.Location = New System.Drawing.Point(9, 8)
        Me.avatarOmar.Name = "avatarOmar"
        Me.avatarOmar.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avatarOmar.PressedColor = System.Drawing.Color.Transparent
        Me.avatarOmar.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarOmar.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avatarOmar.RingColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.avatarOmar.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(175, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.avatarOmar.RingThickness = 2
        Me.avatarOmar.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarOmar.Size = New System.Drawing.Size(40, 40)
        Me.avatarOmar.TabIndex = 0
        Me.avatarOmar.Text = "OK"
        Me.avatarOmar.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avatarOmar.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avatarOmar.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avatarOmar.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblNameOmar
        '
        Me.lblNameOmar.AnimationColor = System.Drawing.Color.Empty
        Me.lblNameOmar.BackGradientColor = System.Drawing.Color.Empty
        Me.lblNameOmar.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblNameOmar.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblNameOmar.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblNameOmar.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblNameOmar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.lblNameOmar.GlowColor = System.Drawing.Color.Empty
        Me.lblNameOmar.HighlightColor = System.Drawing.Color.Empty
        Me.lblNameOmar.LineColor = System.Drawing.Color.Empty
        Me.lblNameOmar.LineGradientColor = System.Drawing.Color.Empty
        Me.lblNameOmar.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblNameOmar.Location = New System.Drawing.Point(57, 7)
        Me.lblNameOmar.Name = "lblNameOmar"
        Me.lblNameOmar.OutlineColor = System.Drawing.Color.Empty
        Me.lblNameOmar.ShadowColor = System.Drawing.Color.Empty
        Me.lblNameOmar.Size = New System.Drawing.Size(180, 17)
        Me.lblNameOmar.TabIndex = 1
        Me.lblNameOmar.Text = "Omar Khalil"
        Me.lblNameOmar.TextGradientColor = System.Drawing.Color.Empty
        Me.lblNameOmar.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblNameOmar.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblNameOmar.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblNameOmar.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPreviewOmar
        '
        Me.lblPreviewOmar.AnimationColor = System.Drawing.Color.Empty
        Me.lblPreviewOmar.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPreviewOmar.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPreviewOmar.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPreviewOmar.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPreviewOmar.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblPreviewOmar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblPreviewOmar.GlowColor = System.Drawing.Color.Empty
        Me.lblPreviewOmar.HighlightColor = System.Drawing.Color.Empty
        Me.lblPreviewOmar.LineColor = System.Drawing.Color.Empty
        Me.lblPreviewOmar.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPreviewOmar.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPreviewOmar.Location = New System.Drawing.Point(57, 26)
        Me.lblPreviewOmar.Name = "lblPreviewOmar"
        Me.lblPreviewOmar.OutlineColor = System.Drawing.Color.Empty
        Me.lblPreviewOmar.ShadowColor = System.Drawing.Color.Empty
        Me.lblPreviewOmar.Size = New System.Drawing.Size(180, 16)
        Me.lblPreviewOmar.TabIndex = 2
        Me.lblPreviewOmar.Text = "👍"
        Me.lblPreviewOmar.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPreviewOmar.TextTrimming = System.Drawing.StringTrimming.EllipsisCharacter
        Me.lblPreviewOmar.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPreviewOmar.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPreviewOmar.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPreviewOmar.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTimeOmar
        '
        Me.lblTimeOmar.AnimationColor = System.Drawing.Color.Empty
        Me.lblTimeOmar.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTimeOmar.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTimeOmar.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTimeOmar.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTimeOmar.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.lblTimeOmar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblTimeOmar.GlowColor = System.Drawing.Color.Empty
        Me.lblTimeOmar.HighlightColor = System.Drawing.Color.Empty
        Me.lblTimeOmar.LineColor = System.Drawing.Color.Empty
        Me.lblTimeOmar.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTimeOmar.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTimeOmar.Location = New System.Drawing.Point(242, 7)
        Me.lblTimeOmar.Name = "lblTimeOmar"
        Me.lblTimeOmar.OutlineColor = System.Drawing.Color.Empty
        Me.lblTimeOmar.ShadowColor = System.Drawing.Color.Empty
        Me.lblTimeOmar.Size = New System.Drawing.Size(51, 14)
        Me.lblTimeOmar.TabIndex = 3
        Me.lblTimeOmar.Text = "Yesterday"
        Me.lblTimeOmar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeOmar.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTimeOmar.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTimeOmar.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTimeOmar.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTimeOmar.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rowMama
        '
        Me.rowMama.BackColor = System.Drawing.Color.Transparent
        Me.rowMama.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rowMama.BorderGradientColor = System.Drawing.Color.Empty
        Me.rowMama.BorderRadius = 12
        Me.rowMama.BorderThickness = 0
        Me.rowMama.Controls.Add(Me.avatarMama)
        Me.rowMama.Controls.Add(Me.lblNameMama)
        Me.rowMama.Controls.Add(Me.lblPreviewMama)
        Me.rowMama.Controls.Add(Me.lblTimeMama)
        Me.rowMama.Controls.Add(Me.badgeMama)
        Me.rowMama.FillColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.rowMama.FillGradientColor = System.Drawing.Color.Empty
        Me.rowMama.HoverBorderColor = System.Drawing.Color.Empty
        Me.rowMama.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.rowMama.Location = New System.Drawing.Point(14, 328)
        Me.rowMama.Name = "rowMama"
        Me.rowMama.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rowMama.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rowMama.Size = New System.Drawing.Size(298, 55)
        Me.rowMama.TabIndex = 11
        '
        'avatarMama
        '
        Me.avatarMama.BackColor = System.Drawing.Color.Transparent
        Me.avatarMama.BadgeBorderColor = System.Drawing.Color.White
        Me.avatarMama.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avatarMama.BadgeTextColor = System.Drawing.Color.White
        Me.avatarMama.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avatarMama.BorderRadius = 9999
        Me.avatarMama.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avatarMama.CheckedRingColor = System.Drawing.Color.Empty
        Me.avatarMama.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avatarMama.Circular = True
        Me.avatarMama.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avatarMama.ClipImage = True
        Me.avatarMama.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avatarMama.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avatarMama.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avatarMama.FillColor = System.Drawing.Color.Transparent
        Me.avatarMama.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.avatarMama.ForeColor = System.Drawing.Color.White
        Me.avatarMama.HoverColor = System.Drawing.Color.Transparent
        Me.avatarMama.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarMama.HoverRingColor = System.Drawing.Color.Empty
        Me.avatarMama.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avatarMama.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avatarMama.ImagePadding = 0
        Me.avatarMama.Location = New System.Drawing.Point(9, 8)
        Me.avatarMama.Name = "avatarMama"
        Me.avatarMama.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avatarMama.PressedColor = System.Drawing.Color.Transparent
        Me.avatarMama.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarMama.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avatarMama.RingColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(132, Byte), Integer))
        Me.avatarMama.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.avatarMama.RingThickness = 2
        Me.avatarMama.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarMama.Size = New System.Drawing.Size(40, 40)
        Me.avatarMama.TabIndex = 0
        Me.avatarMama.Text = "M"
        Me.avatarMama.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avatarMama.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avatarMama.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avatarMama.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblNameMama
        '
        Me.lblNameMama.AnimationColor = System.Drawing.Color.Empty
        Me.lblNameMama.BackGradientColor = System.Drawing.Color.Empty
        Me.lblNameMama.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblNameMama.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblNameMama.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblNameMama.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblNameMama.ForeColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.lblNameMama.GlowColor = System.Drawing.Color.Empty
        Me.lblNameMama.HighlightColor = System.Drawing.Color.Empty
        Me.lblNameMama.LineColor = System.Drawing.Color.Empty
        Me.lblNameMama.LineGradientColor = System.Drawing.Color.Empty
        Me.lblNameMama.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblNameMama.Location = New System.Drawing.Point(57, 7)
        Me.lblNameMama.Name = "lblNameMama"
        Me.lblNameMama.OutlineColor = System.Drawing.Color.Empty
        Me.lblNameMama.ShadowColor = System.Drawing.Color.Empty
        Me.lblNameMama.Size = New System.Drawing.Size(180, 17)
        Me.lblNameMama.TabIndex = 1
        Me.lblNameMama.Text = "Mama ❤"
        Me.lblNameMama.TextGradientColor = System.Drawing.Color.Empty
        Me.lblNameMama.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblNameMama.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblNameMama.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblNameMama.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPreviewMama
        '
        Me.lblPreviewMama.AnimationColor = System.Drawing.Color.Empty
        Me.lblPreviewMama.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPreviewMama.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPreviewMama.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPreviewMama.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPreviewMama.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblPreviewMama.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblPreviewMama.GlowColor = System.Drawing.Color.Empty
        Me.lblPreviewMama.HighlightColor = System.Drawing.Color.Empty
        Me.lblPreviewMama.LineColor = System.Drawing.Color.Empty
        Me.lblPreviewMama.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPreviewMama.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPreviewMama.Location = New System.Drawing.Point(57, 26)
        Me.lblPreviewMama.Name = "lblPreviewMama"
        Me.lblPreviewMama.OutlineColor = System.Drawing.Color.Empty
        Me.lblPreviewMama.ShadowColor = System.Drawing.Color.Empty
        Me.lblPreviewMama.Size = New System.Drawing.Size(180, 16)
        Me.lblPreviewMama.TabIndex = 2
        Me.lblPreviewMama.Text = "Call me when you land"
        Me.lblPreviewMama.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPreviewMama.TextTrimming = System.Drawing.StringTrimming.EllipsisCharacter
        Me.lblPreviewMama.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPreviewMama.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPreviewMama.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPreviewMama.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTimeMama
        '
        Me.lblTimeMama.AnimationColor = System.Drawing.Color.Empty
        Me.lblTimeMama.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTimeMama.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTimeMama.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTimeMama.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTimeMama.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.lblTimeMama.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblTimeMama.GlowColor = System.Drawing.Color.Empty
        Me.lblTimeMama.HighlightColor = System.Drawing.Color.Empty
        Me.lblTimeMama.LineColor = System.Drawing.Color.Empty
        Me.lblTimeMama.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTimeMama.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTimeMama.Location = New System.Drawing.Point(242, 7)
        Me.lblTimeMama.Name = "lblTimeMama"
        Me.lblTimeMama.OutlineColor = System.Drawing.Color.Empty
        Me.lblTimeMama.ShadowColor = System.Drawing.Color.Empty
        Me.lblTimeMama.Size = New System.Drawing.Size(51, 14)
        Me.lblTimeMama.TabIndex = 3
        Me.lblTimeMama.Text = "Yesterday"
        Me.lblTimeMama.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeMama.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTimeMama.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTimeMama.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTimeMama.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTimeMama.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'badgeMama
        '
        Me.badgeMama.AnchorControl = Me.avatarMama
        Me.badgeMama.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.badgeMama.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.badgeMama.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.badgeMama.ForeColor = System.Drawing.Color.White
        Me.badgeMama.Location = New System.Drawing.Point(34, -1)
        Me.badgeMama.Name = "badgeMama"
        Me.badgeMama.RingColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.badgeMama.Size = New System.Drawing.Size(15, 16)
        Me.badgeMama.TabIndex = 4
        Me.badgeMama.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.badgeMama.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.badgeMama.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.badgeMama.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.badgeMama.Value = 1
        Me.badgeMama.Visible = False
        '
        'rowDevSupport
        '
        Me.rowDevSupport.BackColor = System.Drawing.Color.Transparent
        Me.rowDevSupport.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rowDevSupport.BorderGradientColor = System.Drawing.Color.Empty
        Me.rowDevSupport.BorderRadius = 12
        Me.rowDevSupport.BorderThickness = 0
        Me.rowDevSupport.Controls.Add(Me.avatarDevSupport)
        Me.rowDevSupport.Controls.Add(Me.lblNameDevSupport)
        Me.rowDevSupport.Controls.Add(Me.lblPreviewDevSupport)
        Me.rowDevSupport.Controls.Add(Me.lblTimeDevSupport)
        Me.rowDevSupport.FillColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.rowDevSupport.FillGradientColor = System.Drawing.Color.Empty
        Me.rowDevSupport.HoverBorderColor = System.Drawing.Color.Empty
        Me.rowDevSupport.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.rowDevSupport.Location = New System.Drawing.Point(14, 388)
        Me.rowDevSupport.Name = "rowDevSupport"
        Me.rowDevSupport.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rowDevSupport.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rowDevSupport.Size = New System.Drawing.Size(298, 55)
        Me.rowDevSupport.TabIndex = 12
        '
        'avatarDevSupport
        '
        Me.avatarDevSupport.BackColor = System.Drawing.Color.Transparent
        Me.avatarDevSupport.BadgeBorderColor = System.Drawing.Color.White
        Me.avatarDevSupport.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avatarDevSupport.BadgeTextColor = System.Drawing.Color.White
        Me.avatarDevSupport.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avatarDevSupport.BorderRadius = 9999
        Me.avatarDevSupport.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avatarDevSupport.CheckedRingColor = System.Drawing.Color.Empty
        Me.avatarDevSupport.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avatarDevSupport.Circular = True
        Me.avatarDevSupport.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avatarDevSupport.ClipImage = True
        Me.avatarDevSupport.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avatarDevSupport.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avatarDevSupport.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avatarDevSupport.FillColor = System.Drawing.Color.Transparent
        Me.avatarDevSupport.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.avatarDevSupport.ForeColor = System.Drawing.Color.White
        Me.avatarDevSupport.HoverColor = System.Drawing.Color.Transparent
        Me.avatarDevSupport.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarDevSupport.HoverRingColor = System.Drawing.Color.Empty
        Me.avatarDevSupport.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avatarDevSupport.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avatarDevSupport.ImagePadding = 0
        Me.avatarDevSupport.Location = New System.Drawing.Point(9, 8)
        Me.avatarDevSupport.Name = "avatarDevSupport"
        Me.avatarDevSupport.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avatarDevSupport.PressedColor = System.Drawing.Color.Transparent
        Me.avatarDevSupport.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarDevSupport.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avatarDevSupport.RingColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.avatarDevSupport.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(29, Byte), Integer), CType(CType(233, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.avatarDevSupport.RingThickness = 2
        Me.avatarDevSupport.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarDevSupport.Size = New System.Drawing.Size(40, 40)
        Me.avatarDevSupport.TabIndex = 0
        Me.avatarDevSupport.Text = "DS"
        Me.avatarDevSupport.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avatarDevSupport.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avatarDevSupport.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avatarDevSupport.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblNameDevSupport
        '
        Me.lblNameDevSupport.AnimationColor = System.Drawing.Color.Empty
        Me.lblNameDevSupport.BackGradientColor = System.Drawing.Color.Empty
        Me.lblNameDevSupport.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblNameDevSupport.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblNameDevSupport.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblNameDevSupport.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblNameDevSupport.ForeColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.lblNameDevSupport.GlowColor = System.Drawing.Color.Empty
        Me.lblNameDevSupport.HighlightColor = System.Drawing.Color.Empty
        Me.lblNameDevSupport.LineColor = System.Drawing.Color.Empty
        Me.lblNameDevSupport.LineGradientColor = System.Drawing.Color.Empty
        Me.lblNameDevSupport.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblNameDevSupport.Location = New System.Drawing.Point(57, 7)
        Me.lblNameDevSupport.Name = "lblNameDevSupport"
        Me.lblNameDevSupport.OutlineColor = System.Drawing.Color.Empty
        Me.lblNameDevSupport.ShadowColor = System.Drawing.Color.Empty
        Me.lblNameDevSupport.Size = New System.Drawing.Size(180, 17)
        Me.lblNameDevSupport.TabIndex = 1
        Me.lblNameDevSupport.Text = "Dev Support"
        Me.lblNameDevSupport.TextGradientColor = System.Drawing.Color.Empty
        Me.lblNameDevSupport.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblNameDevSupport.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblNameDevSupport.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblNameDevSupport.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPreviewDevSupport
        '
        Me.lblPreviewDevSupport.AnimationColor = System.Drawing.Color.Empty
        Me.lblPreviewDevSupport.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPreviewDevSupport.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPreviewDevSupport.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPreviewDevSupport.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPreviewDevSupport.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblPreviewDevSupport.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblPreviewDevSupport.GlowColor = System.Drawing.Color.Empty
        Me.lblPreviewDevSupport.HighlightColor = System.Drawing.Color.Empty
        Me.lblPreviewDevSupport.LineColor = System.Drawing.Color.Empty
        Me.lblPreviewDevSupport.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPreviewDevSupport.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPreviewDevSupport.Location = New System.Drawing.Point(57, 26)
        Me.lblPreviewDevSupport.Name = "lblPreviewDevSupport"
        Me.lblPreviewDevSupport.OutlineColor = System.Drawing.Color.Empty
        Me.lblPreviewDevSupport.ShadowColor = System.Drawing.Color.Empty
        Me.lblPreviewDevSupport.Size = New System.Drawing.Size(180, 16)
        Me.lblPreviewDevSupport.TabIndex = 2
        Me.lblPreviewDevSupport.Text = "Fixed in the new build"
        Me.lblPreviewDevSupport.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPreviewDevSupport.TextTrimming = System.Drawing.StringTrimming.EllipsisCharacter
        Me.lblPreviewDevSupport.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPreviewDevSupport.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPreviewDevSupport.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPreviewDevSupport.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTimeDevSupport
        '
        Me.lblTimeDevSupport.AnimationColor = System.Drawing.Color.Empty
        Me.lblTimeDevSupport.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTimeDevSupport.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTimeDevSupport.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTimeDevSupport.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTimeDevSupport.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.lblTimeDevSupport.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblTimeDevSupport.GlowColor = System.Drawing.Color.Empty
        Me.lblTimeDevSupport.HighlightColor = System.Drawing.Color.Empty
        Me.lblTimeDevSupport.LineColor = System.Drawing.Color.Empty
        Me.lblTimeDevSupport.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTimeDevSupport.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTimeDevSupport.Location = New System.Drawing.Point(242, 7)
        Me.lblTimeDevSupport.Name = "lblTimeDevSupport"
        Me.lblTimeDevSupport.OutlineColor = System.Drawing.Color.Empty
        Me.lblTimeDevSupport.ShadowColor = System.Drawing.Color.Empty
        Me.lblTimeDevSupport.Size = New System.Drawing.Size(51, 14)
        Me.lblTimeDevSupport.TabIndex = 3
        Me.lblTimeDevSupport.Text = "Tuesday"
        Me.lblTimeDevSupport.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeDevSupport.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTimeDevSupport.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTimeDevSupport.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTimeDevSupport.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTimeDevSupport.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rowNovaStudio
        '
        Me.rowNovaStudio.BackColor = System.Drawing.Color.Transparent
        Me.rowNovaStudio.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rowNovaStudio.BorderGradientColor = System.Drawing.Color.Empty
        Me.rowNovaStudio.BorderRadius = 12
        Me.rowNovaStudio.BorderThickness = 0
        Me.rowNovaStudio.Controls.Add(Me.avatarNovaStudio)
        Me.rowNovaStudio.Controls.Add(Me.lblNameNovaStudio)
        Me.rowNovaStudio.Controls.Add(Me.lblPreviewNovaStudio)
        Me.rowNovaStudio.Controls.Add(Me.lblTimeNovaStudio)
        Me.rowNovaStudio.FillColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.rowNovaStudio.FillGradientColor = System.Drawing.Color.Empty
        Me.rowNovaStudio.HoverBorderColor = System.Drawing.Color.Empty
        Me.rowNovaStudio.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.rowNovaStudio.Location = New System.Drawing.Point(14, 449)
        Me.rowNovaStudio.Name = "rowNovaStudio"
        Me.rowNovaStudio.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rowNovaStudio.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rowNovaStudio.Size = New System.Drawing.Size(298, 55)
        Me.rowNovaStudio.TabIndex = 13
        '
        'avatarNovaStudio
        '
        Me.avatarNovaStudio.BackColor = System.Drawing.Color.Transparent
        Me.avatarNovaStudio.BadgeBorderColor = System.Drawing.Color.White
        Me.avatarNovaStudio.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avatarNovaStudio.BadgeTextColor = System.Drawing.Color.White
        Me.avatarNovaStudio.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avatarNovaStudio.BorderRadius = 9999
        Me.avatarNovaStudio.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avatarNovaStudio.CheckedRingColor = System.Drawing.Color.Empty
        Me.avatarNovaStudio.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avatarNovaStudio.Circular = True
        Me.avatarNovaStudio.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avatarNovaStudio.ClipImage = True
        Me.avatarNovaStudio.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avatarNovaStudio.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avatarNovaStudio.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avatarNovaStudio.FillColor = System.Drawing.Color.Transparent
        Me.avatarNovaStudio.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.avatarNovaStudio.ForeColor = System.Drawing.Color.White
        Me.avatarNovaStudio.HoverColor = System.Drawing.Color.Transparent
        Me.avatarNovaStudio.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarNovaStudio.HoverRingColor = System.Drawing.Color.Empty
        Me.avatarNovaStudio.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avatarNovaStudio.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avatarNovaStudio.ImagePadding = 0
        Me.avatarNovaStudio.Location = New System.Drawing.Point(9, 8)
        Me.avatarNovaStudio.Name = "avatarNovaStudio"
        Me.avatarNovaStudio.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avatarNovaStudio.PressedColor = System.Drawing.Color.Transparent
        Me.avatarNovaStudio.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarNovaStudio.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avatarNovaStudio.RingColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(83, Byte), Integer))
        Me.avatarNovaStudio.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(157, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.avatarNovaStudio.RingThickness = 2
        Me.avatarNovaStudio.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarNovaStudio.Size = New System.Drawing.Size(40, 40)
        Me.avatarNovaStudio.TabIndex = 0
        Me.avatarNovaStudio.Text = "NS"
        Me.avatarNovaStudio.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avatarNovaStudio.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avatarNovaStudio.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avatarNovaStudio.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblNameNovaStudio
        '
        Me.lblNameNovaStudio.AnimationColor = System.Drawing.Color.Empty
        Me.lblNameNovaStudio.BackGradientColor = System.Drawing.Color.Empty
        Me.lblNameNovaStudio.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblNameNovaStudio.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblNameNovaStudio.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblNameNovaStudio.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblNameNovaStudio.ForeColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.lblNameNovaStudio.GlowColor = System.Drawing.Color.Empty
        Me.lblNameNovaStudio.HighlightColor = System.Drawing.Color.Empty
        Me.lblNameNovaStudio.LineColor = System.Drawing.Color.Empty
        Me.lblNameNovaStudio.LineGradientColor = System.Drawing.Color.Empty
        Me.lblNameNovaStudio.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblNameNovaStudio.Location = New System.Drawing.Point(57, 7)
        Me.lblNameNovaStudio.Name = "lblNameNovaStudio"
        Me.lblNameNovaStudio.OutlineColor = System.Drawing.Color.Empty
        Me.lblNameNovaStudio.ShadowColor = System.Drawing.Color.Empty
        Me.lblNameNovaStudio.Size = New System.Drawing.Size(180, 17)
        Me.lblNameNovaStudio.TabIndex = 1
        Me.lblNameNovaStudio.Text = "Nova Studio"
        Me.lblNameNovaStudio.TextGradientColor = System.Drawing.Color.Empty
        Me.lblNameNovaStudio.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblNameNovaStudio.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblNameNovaStudio.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblNameNovaStudio.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPreviewNovaStudio
        '
        Me.lblPreviewNovaStudio.AnimationColor = System.Drawing.Color.Empty
        Me.lblPreviewNovaStudio.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPreviewNovaStudio.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPreviewNovaStudio.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPreviewNovaStudio.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPreviewNovaStudio.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblPreviewNovaStudio.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblPreviewNovaStudio.GlowColor = System.Drawing.Color.Empty
        Me.lblPreviewNovaStudio.HighlightColor = System.Drawing.Color.Empty
        Me.lblPreviewNovaStudio.LineColor = System.Drawing.Color.Empty
        Me.lblPreviewNovaStudio.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPreviewNovaStudio.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPreviewNovaStudio.Location = New System.Drawing.Point(57, 26)
        Me.lblPreviewNovaStudio.Name = "lblPreviewNovaStudio"
        Me.lblPreviewNovaStudio.OutlineColor = System.Drawing.Color.Empty
        Me.lblPreviewNovaStudio.ShadowColor = System.Drawing.Color.Empty
        Me.lblPreviewNovaStudio.Size = New System.Drawing.Size(180, 16)
        Me.lblPreviewNovaStudio.TabIndex = 2
        Me.lblPreviewNovaStudio.Text = "Invoice #1045 - $3,200"
        Me.lblPreviewNovaStudio.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPreviewNovaStudio.TextTrimming = System.Drawing.StringTrimming.EllipsisCharacter
        Me.lblPreviewNovaStudio.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPreviewNovaStudio.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPreviewNovaStudio.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPreviewNovaStudio.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTimeNovaStudio
        '
        Me.lblTimeNovaStudio.AnimationColor = System.Drawing.Color.Empty
        Me.lblTimeNovaStudio.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTimeNovaStudio.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTimeNovaStudio.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTimeNovaStudio.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTimeNovaStudio.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.lblTimeNovaStudio.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblTimeNovaStudio.GlowColor = System.Drawing.Color.Empty
        Me.lblTimeNovaStudio.HighlightColor = System.Drawing.Color.Empty
        Me.lblTimeNovaStudio.LineColor = System.Drawing.Color.Empty
        Me.lblTimeNovaStudio.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTimeNovaStudio.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTimeNovaStudio.Location = New System.Drawing.Point(242, 7)
        Me.lblTimeNovaStudio.Name = "lblTimeNovaStudio"
        Me.lblTimeNovaStudio.OutlineColor = System.Drawing.Color.Empty
        Me.lblTimeNovaStudio.ShadowColor = System.Drawing.Color.Empty
        Me.lblTimeNovaStudio.Size = New System.Drawing.Size(51, 14)
        Me.lblTimeNovaStudio.TabIndex = 3
        Me.lblTimeNovaStudio.Text = "Monday"
        Me.lblTimeNovaStudio.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeNovaStudio.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTimeNovaStudio.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTimeNovaStudio.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTimeNovaStudio.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTimeNovaStudio.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'conversation
        '
        Me.conversation.BackColor = System.Drawing.Color.Transparent
        Me.conversation.BorderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.conversation.BorderGradientColor = System.Drawing.Color.Empty
        Me.conversation.BorderRadius = 16
        Me.conversation.Controls.Add(Me.bubbleb1)
        Me.conversation.Controls.Add(Me.bubbleb2)
        Me.conversation.Controls.Add(Me.bubbleb3)
        Me.conversation.Controls.Add(Me.bubbleb4)
        Me.conversation.Controls.Add(Me.bubbleb5)
        Me.conversation.Controls.Add(Me.bubbleb6)
        Me.conversation.Controls.Add(Me.convInputBar)
        Me.conversation.Controls.Add(Me.convHeader)
        Me.conversation.Controls.Add(Me.sepHeader)
        Me.conversation.FillColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.conversation.FillGradientColor = System.Drawing.Color.Empty
        Me.conversation.HoverBorderColor = System.Drawing.Color.Empty
        Me.conversation.HoverFillColor = System.Drawing.Color.Empty
        Me.conversation.Location = New System.Drawing.Point(353, 10)
        Me.conversation.Name = "conversation"
        Me.conversation.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.conversation.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.conversation.Size = New System.Drawing.Size(833, 676)
        Me.conversation.TabIndex = 1
        '
        'bubbleb1
        '
        Me.bubbleb1.BackColor = System.Drawing.Color.Transparent
        Me.bubbleb1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.bubbleb1.BorderGradientColor = System.Drawing.Color.Empty
        Me.bubbleb1.BorderRadius = 12
        Me.bubbleb1.BorderThickness = 0
        Me.bubbleb1.Controls.Add(Me.lblTextb1)
        Me.bubbleb1.Controls.Add(Me.lblTimeb1)
        Me.bubbleb1.Elevation = 1
        Me.bubbleb1.FillColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.bubbleb1.FillGradientColor = System.Drawing.Color.Empty
        Me.bubbleb1.HoverBorderColor = System.Drawing.Color.Empty
        Me.bubbleb1.HoverFillColor = System.Drawing.Color.Empty
        Me.bubbleb1.Location = New System.Drawing.Point(14, 80)
        Me.bubbleb1.Name = "bubbleb1"
        Me.bubbleb1.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bubbleb1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bubbleb1.ShadowOffsetY = 2
        Me.bubbleb1.ShadowSize = 4
        Me.bubbleb1.ShowShadow = True
        Me.bubbleb1.Size = New System.Drawing.Size(223, 43)
        Me.bubbleb1.TabIndex = 0
        '
        'lblTextb1
        '
        Me.lblTextb1.AnimationColor = System.Drawing.Color.Empty
        Me.lblTextb1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTextb1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTextb1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTextb1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTextb1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTextb1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.lblTextb1.GlowColor = System.Drawing.Color.Empty
        Me.lblTextb1.HighlightColor = System.Drawing.Color.Empty
        Me.lblTextb1.LineColor = System.Drawing.Color.Empty
        Me.lblTextb1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTextb1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTextb1.Location = New System.Drawing.Point(9, 7)
        Me.lblTextb1.Name = "lblTextb1"
        Me.lblTextb1.OutlineColor = System.Drawing.Color.Empty
        Me.lblTextb1.ShadowColor = System.Drawing.Color.Empty
        Me.lblTextb1.Size = New System.Drawing.Size(206, 23)
        Me.lblTextb1.TabIndex = 0
        Me.lblTextb1.Text = "Hey! Shu akhbarak? 👋"
        Me.lblTextb1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTextb1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTextb1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTextb1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTextb1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTimeb1
        '
        Me.lblTimeb1.AnimationColor = System.Drawing.Color.Empty
        Me.lblTimeb1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTimeb1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTimeb1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTimeb1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTimeb1.Font = New System.Drawing.Font("Segoe UI", 7.0!)
        Me.lblTimeb1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblTimeb1.GlowColor = System.Drawing.Color.Empty
        Me.lblTimeb1.HighlightColor = System.Drawing.Color.Empty
        Me.lblTimeb1.LineColor = System.Drawing.Color.Empty
        Me.lblTimeb1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTimeb1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTimeb1.Location = New System.Drawing.Point(9, 28)
        Me.lblTimeb1.Name = "lblTimeb1"
        Me.lblTimeb1.OutlineColor = System.Drawing.Color.Empty
        Me.lblTimeb1.ShadowColor = System.Drawing.Color.Empty
        Me.lblTimeb1.Size = New System.Drawing.Size(206, 12)
        Me.lblTimeb1.TabIndex = 1
        Me.lblTimeb1.Text = "9:30 AM"
        Me.lblTimeb1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeb1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTimeb1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTimeb1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTimeb1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTimeb1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bubbleb2
        '
        Me.bubbleb2.BackColor = System.Drawing.Color.Transparent
        Me.bubbleb2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.bubbleb2.BorderGradientColor = System.Drawing.Color.Empty
        Me.bubbleb2.BorderRadius = 12
        Me.bubbleb2.BorderThickness = 0
        Me.bubbleb2.Controls.Add(Me.lblTextb2)
        Me.bubbleb2.Controls.Add(Me.lblTimeb2)
        Me.bubbleb2.Elevation = 1
        Me.bubbleb2.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.bubbleb2.FillGradientColor = System.Drawing.Color.Empty
        Me.bubbleb2.HoverBorderColor = System.Drawing.Color.Empty
        Me.bubbleb2.HoverFillColor = System.Drawing.Color.Empty
        Me.bubbleb2.Location = New System.Drawing.Point(622, 133)
        Me.bubbleb2.Name = "bubbleb2"
        Me.bubbleb2.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bubbleb2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bubbleb2.ShadowOffsetY = 2
        Me.bubbleb2.ShadowSize = 4
        Me.bubbleb2.ShowShadow = True
        Me.bubbleb2.Size = New System.Drawing.Size(197, 40)
        Me.bubbleb2.TabIndex = 1
        '
        'lblTextb2
        '
        Me.lblTextb2.AnimationColor = System.Drawing.Color.Empty
        Me.lblTextb2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTextb2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTextb2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTextb2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTextb2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTextb2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.lblTextb2.GlowColor = System.Drawing.Color.Empty
        Me.lblTextb2.HighlightColor = System.Drawing.Color.Empty
        Me.lblTextb2.LineColor = System.Drawing.Color.Empty
        Me.lblTextb2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTextb2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTextb2.Location = New System.Drawing.Point(9, 7)
        Me.lblTextb2.Name = "lblTextb2"
        Me.lblTextb2.OutlineColor = System.Drawing.Color.Empty
        Me.lblTextb2.ShadowColor = System.Drawing.Color.Empty
        Me.lblTextb2.Size = New System.Drawing.Size(180, 19)
        Me.lblTextb2.TabIndex = 0
        Me.lblTextb2.Text = "Mnih hamdellah, ente?"
        Me.lblTextb2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTextb2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTextb2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTextb2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTextb2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTimeb2
        '
        Me.lblTimeb2.AnimationColor = System.Drawing.Color.Empty
        Me.lblTimeb2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTimeb2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTimeb2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTimeb2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTimeb2.Font = New System.Drawing.Font("Segoe UI", 7.0!)
        Me.lblTimeb2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(83, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.lblTimeb2.GlowColor = System.Drawing.Color.Empty
        Me.lblTimeb2.HighlightColor = System.Drawing.Color.Empty
        Me.lblTimeb2.LineColor = System.Drawing.Color.Empty
        Me.lblTimeb2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTimeb2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTimeb2.Location = New System.Drawing.Point(9, 24)
        Me.lblTimeb2.Name = "lblTimeb2"
        Me.lblTimeb2.OutlineColor = System.Drawing.Color.Empty
        Me.lblTimeb2.ShadowColor = System.Drawing.Color.Empty
        Me.lblTimeb2.Size = New System.Drawing.Size(180, 12)
        Me.lblTimeb2.TabIndex = 1
        Me.lblTimeb2.Text = "9:31 AM  ✓✓"
        Me.lblTimeb2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeb2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTimeb2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTimeb2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTimeb2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTimeb2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bubbleb3
        '
        Me.bubbleb3.BackColor = System.Drawing.Color.Transparent
        Me.bubbleb3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.bubbleb3.BorderGradientColor = System.Drawing.Color.Empty
        Me.bubbleb3.BorderRadius = 12
        Me.bubbleb3.BorderThickness = 0
        Me.bubbleb3.Controls.Add(Me.lblTextb3)
        Me.bubbleb3.Controls.Add(Me.lblTimeb3)
        Me.bubbleb3.Elevation = 1
        Me.bubbleb3.FillColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.bubbleb3.FillGradientColor = System.Drawing.Color.Empty
        Me.bubbleb3.HoverBorderColor = System.Drawing.Color.Empty
        Me.bubbleb3.HoverFillColor = System.Drawing.Color.Empty
        Me.bubbleb3.Location = New System.Drawing.Point(14, 187)
        Me.bubbleb3.Name = "bubbleb3"
        Me.bubbleb3.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bubbleb3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bubbleb3.ShadowOffsetY = 2
        Me.bubbleb3.ShadowSize = 4
        Me.bubbleb3.ShowShadow = True
        Me.bubbleb3.Size = New System.Drawing.Size(257, 43)
        Me.bubbleb3.TabIndex = 2
        '
        'lblTextb3
        '
        Me.lblTextb3.AnimationColor = System.Drawing.Color.Empty
        Me.lblTextb3.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTextb3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTextb3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTextb3.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTextb3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTextb3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.lblTextb3.GlowColor = System.Drawing.Color.Empty
        Me.lblTextb3.HighlightColor = System.Drawing.Color.Empty
        Me.lblTextb3.LineColor = System.Drawing.Color.Empty
        Me.lblTextb3.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTextb3.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTextb3.Location = New System.Drawing.Point(9, 7)
        Me.lblTextb3.Name = "lblTextb3"
        Me.lblTextb3.OutlineColor = System.Drawing.Color.Empty
        Me.lblTextb3.ShadowColor = System.Drawing.Color.Empty
        Me.lblTextb3.Size = New System.Drawing.Size(240, 23)
        Me.lblTextb3.TabIndex = 0
        Me.lblTextb3.Text = "Tamam! Shayef el design el jdeed?"
        Me.lblTextb3.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTextb3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTextb3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTextb3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTextb3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTimeb3
        '
        Me.lblTimeb3.AnimationColor = System.Drawing.Color.Empty
        Me.lblTimeb3.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTimeb3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTimeb3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTimeb3.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTimeb3.Font = New System.Drawing.Font("Segoe UI", 7.0!)
        Me.lblTimeb3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblTimeb3.GlowColor = System.Drawing.Color.Empty
        Me.lblTimeb3.HighlightColor = System.Drawing.Color.Empty
        Me.lblTimeb3.LineColor = System.Drawing.Color.Empty
        Me.lblTimeb3.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTimeb3.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTimeb3.Location = New System.Drawing.Point(9, 28)
        Me.lblTimeb3.Name = "lblTimeb3"
        Me.lblTimeb3.OutlineColor = System.Drawing.Color.Empty
        Me.lblTimeb3.ShadowColor = System.Drawing.Color.Empty
        Me.lblTimeb3.Size = New System.Drawing.Size(240, 12)
        Me.lblTimeb3.TabIndex = 1
        Me.lblTimeb3.Text = "9:35 AM"
        Me.lblTimeb3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeb3.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTimeb3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTimeb3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTimeb3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTimeb3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bubbleb4
        '
        Me.bubbleb4.BackColor = System.Drawing.Color.Transparent
        Me.bubbleb4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.bubbleb4.BorderGradientColor = System.Drawing.Color.Empty
        Me.bubbleb4.BorderRadius = 12
        Me.bubbleb4.BorderThickness = 0
        Me.bubbleb4.Controls.Add(Me.lblTextb4)
        Me.bubbleb4.Controls.Add(Me.lblTimeb4)
        Me.bubbleb4.Elevation = 1
        Me.bubbleb4.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.bubbleb4.FillGradientColor = System.Drawing.Color.Empty
        Me.bubbleb4.HoverBorderColor = System.Drawing.Color.Empty
        Me.bubbleb4.HoverFillColor = System.Drawing.Color.Empty
        Me.bubbleb4.Location = New System.Drawing.Point(622, 241)
        Me.bubbleb4.Name = "bubbleb4"
        Me.bubbleb4.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bubbleb4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bubbleb4.ShadowOffsetY = 2
        Me.bubbleb4.ShadowSize = 4
        Me.bubbleb4.ShowShadow = True
        Me.bubbleb4.Size = New System.Drawing.Size(197, 40)
        Me.bubbleb4.TabIndex = 3
        '
        'lblTextb4
        '
        Me.lblTextb4.AnimationColor = System.Drawing.Color.Empty
        Me.lblTextb4.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTextb4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTextb4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTextb4.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTextb4.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTextb4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.lblTextb4.GlowColor = System.Drawing.Color.Empty
        Me.lblTextb4.HighlightColor = System.Drawing.Color.Empty
        Me.lblTextb4.LineColor = System.Drawing.Color.Empty
        Me.lblTextb4.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTextb4.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTextb4.Location = New System.Drawing.Point(9, 7)
        Me.lblTextb4.Name = "lblTextb4"
        Me.lblTextb4.OutlineColor = System.Drawing.Color.Empty
        Me.lblTextb4.ShadowColor = System.Drawing.Color.Empty
        Me.lblTextb4.Size = New System.Drawing.Size(180, 19)
        Me.lblTextb4.TabIndex = 0
        Me.lblTextb4.Text = "Ah shayfo, mumtaz! 🔥"
        Me.lblTextb4.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTextb4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTextb4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTextb4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTextb4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTimeb4
        '
        Me.lblTimeb4.AnimationColor = System.Drawing.Color.Empty
        Me.lblTimeb4.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTimeb4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTimeb4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTimeb4.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTimeb4.Font = New System.Drawing.Font("Segoe UI", 7.0!)
        Me.lblTimeb4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(83, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.lblTimeb4.GlowColor = System.Drawing.Color.Empty
        Me.lblTimeb4.HighlightColor = System.Drawing.Color.Empty
        Me.lblTimeb4.LineColor = System.Drawing.Color.Empty
        Me.lblTimeb4.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTimeb4.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTimeb4.Location = New System.Drawing.Point(9, 24)
        Me.lblTimeb4.Name = "lblTimeb4"
        Me.lblTimeb4.OutlineColor = System.Drawing.Color.Empty
        Me.lblTimeb4.ShadowColor = System.Drawing.Color.Empty
        Me.lblTimeb4.Size = New System.Drawing.Size(180, 12)
        Me.lblTimeb4.TabIndex = 1
        Me.lblTimeb4.Text = "9:36 AM  ✓✓"
        Me.lblTimeb4.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeb4.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTimeb4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTimeb4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTimeb4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTimeb4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bubbleb5
        '
        Me.bubbleb5.BackColor = System.Drawing.Color.Transparent
        Me.bubbleb5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.bubbleb5.BorderGradientColor = System.Drawing.Color.Empty
        Me.bubbleb5.BorderRadius = 12
        Me.bubbleb5.BorderThickness = 0
        Me.bubbleb5.Controls.Add(Me.lblTextb5)
        Me.bubbleb5.Controls.Add(Me.btnPlayVoice)
        Me.bubbleb5.Controls.Add(Me.barVoice)
        Me.bubbleb5.Controls.Add(Me.lblVoiceDur)
        Me.bubbleb5.Controls.Add(Me.lblTimeb5)
        Me.bubbleb5.Elevation = 1
        Me.bubbleb5.FillColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.bubbleb5.FillGradientColor = System.Drawing.Color.Empty
        Me.bubbleb5.HoverBorderColor = System.Drawing.Color.Empty
        Me.bubbleb5.HoverFillColor = System.Drawing.Color.Empty
        Me.bubbleb5.Location = New System.Drawing.Point(14, 295)
        Me.bubbleb5.Name = "bubbleb5"
        Me.bubbleb5.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bubbleb5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bubbleb5.ShadowOffsetY = 2
        Me.bubbleb5.ShadowSize = 4
        Me.bubbleb5.ShowShadow = True
        Me.bubbleb5.Size = New System.Drawing.Size(180, 43)
        Me.bubbleb5.TabIndex = 4
        '
        'lblTextb5
        '
        Me.lblTextb5.AnimationColor = System.Drawing.Color.Empty
        Me.lblTextb5.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTextb5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTextb5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTextb5.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTextb5.GlowColor = System.Drawing.Color.Empty
        Me.lblTextb5.HighlightColor = System.Drawing.Color.Empty
        Me.lblTextb5.LineColor = System.Drawing.Color.Empty
        Me.lblTextb5.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTextb5.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTextb5.Location = New System.Drawing.Point(0, 0)
        Me.lblTextb5.Name = "lblTextb5"
        Me.lblTextb5.OutlineColor = System.Drawing.Color.Empty
        Me.lblTextb5.ShadowColor = System.Drawing.Color.Empty
        Me.lblTextb5.Size = New System.Drawing.Size(86, 20)
        Me.lblTextb5.TabIndex = 0
        Me.lblTextb5.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTextb5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTextb5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTextb5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTextb5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.lblTextb5.Visible = False
        '
        'btnPlayVoice
        '
        Me.btnPlayVoice.BackColor = System.Drawing.Color.Transparent
        Me.btnPlayVoice.BadgeBorderColor = System.Drawing.Color.White
        Me.btnPlayVoice.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnPlayVoice.BadgeTextColor = System.Drawing.Color.White
        Me.btnPlayVoice.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnPlayVoice.BorderRadius = 9999
        Me.btnPlayVoice.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.btnPlayVoice.CheckedRingColor = System.Drawing.Color.Empty
        Me.btnPlayVoice.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.btnPlayVoice.Circular = True
        Me.btnPlayVoice.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnPlayVoice.ClipImage = True
        Me.btnPlayVoice.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPlayVoice.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnPlayVoice.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnPlayVoice.FillColor = System.Drawing.Color.Transparent
        Me.btnPlayVoice.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnPlayVoice.ForeColor = System.Drawing.Color.White
        Me.btnPlayVoice.HoverColor = System.Drawing.Color.Transparent
        Me.btnPlayVoice.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnPlayVoice.HoverRingColor = System.Drawing.Color.Empty
        Me.btnPlayVoice.HoverRingColor2 = System.Drawing.Color.Empty
        Me.btnPlayVoice.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.btnPlayVoice.ImagePadding = 0
        Me.btnPlayVoice.Location = New System.Drawing.Point(9, 8)
        Me.btnPlayVoice.Name = "btnPlayVoice"
        Me.btnPlayVoice.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(132, Byte), Integer))
        Me.btnPlayVoice.PressedColor = System.Drawing.Color.Transparent
        Me.btnPlayVoice.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnPlayVoice.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnPlayVoice.RingColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(132, Byte), Integer))
        Me.btnPlayVoice.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnPlayVoice.RingThickness = 2
        Me.btnPlayVoice.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnPlayVoice.Size = New System.Drawing.Size(28, 28)
        Me.btnPlayVoice.TabIndex = 1
        Me.btnPlayVoice.Text = "▶"
        Me.btnPlayVoice.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnPlayVoice.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnPlayVoice.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnPlayVoice.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'barVoice
        '
        Me.barVoice.BackColor = System.Drawing.Color.Transparent
        Me.barVoice.BarColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.barVoice.BarGradientColor = System.Drawing.Color.Empty
        Me.barVoice.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.barVoice.BorderRadius = 3
        Me.barVoice.BufferColor = System.Drawing.Color.Empty
        Me.barVoice.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.barVoice.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.barVoice.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.barVoice.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.barVoice.Location = New System.Drawing.Point(45, 12)
        Me.barVoice.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.barVoice.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.barVoice.Name = "barVoice"
        Me.barVoice.Size = New System.Drawing.Size(120, 5)
        Me.barVoice.TabIndex = 2
        Me.barVoice.TextColorOnBar = System.Drawing.Color.White
        Me.barVoice.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.barVoice.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.barVoice.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.barVoice.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.barVoice.TrackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.barVoice.Value = 38.0!
        '
        'lblVoiceDur
        '
        Me.lblVoiceDur.AnimationColor = System.Drawing.Color.Empty
        Me.lblVoiceDur.BackGradientColor = System.Drawing.Color.Empty
        Me.lblVoiceDur.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblVoiceDur.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblVoiceDur.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblVoiceDur.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.lblVoiceDur.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblVoiceDur.GlowColor = System.Drawing.Color.Empty
        Me.lblVoiceDur.HighlightColor = System.Drawing.Color.Empty
        Me.lblVoiceDur.LineColor = System.Drawing.Color.Empty
        Me.lblVoiceDur.LineGradientColor = System.Drawing.Color.Empty
        Me.lblVoiceDur.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblVoiceDur.Location = New System.Drawing.Point(45, 21)
        Me.lblVoiceDur.Name = "lblVoiceDur"
        Me.lblVoiceDur.OutlineColor = System.Drawing.Color.Empty
        Me.lblVoiceDur.ShadowColor = System.Drawing.Color.Empty
        Me.lblVoiceDur.Size = New System.Drawing.Size(43, 14)
        Me.lblVoiceDur.TabIndex = 3
        Me.lblVoiceDur.Text = "0:14"
        Me.lblVoiceDur.TextGradientColor = System.Drawing.Color.Empty
        Me.lblVoiceDur.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblVoiceDur.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblVoiceDur.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblVoiceDur.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTimeb5
        '
        Me.lblTimeb5.AnimationColor = System.Drawing.Color.Empty
        Me.lblTimeb5.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTimeb5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTimeb5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTimeb5.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTimeb5.Font = New System.Drawing.Font("Segoe UI", 7.0!)
        Me.lblTimeb5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblTimeb5.GlowColor = System.Drawing.Color.Empty
        Me.lblTimeb5.HighlightColor = System.Drawing.Color.Empty
        Me.lblTimeb5.LineColor = System.Drawing.Color.Empty
        Me.lblTimeb5.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTimeb5.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTimeb5.Location = New System.Drawing.Point(129, 28)
        Me.lblTimeb5.Name = "lblTimeb5"
        Me.lblTimeb5.OutlineColor = System.Drawing.Color.Empty
        Me.lblTimeb5.ShadowColor = System.Drawing.Color.Empty
        Me.lblTimeb5.Size = New System.Drawing.Size(206, 12)
        Me.lblTimeb5.TabIndex = 4
        Me.lblTimeb5.Text = "9:41 AM"
        Me.lblTimeb5.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeb5.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTimeb5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTimeb5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTimeb5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTimeb5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bubbleb6
        '
        Me.bubbleb6.BackColor = System.Drawing.Color.Transparent
        Me.bubbleb6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.bubbleb6.BorderGradientColor = System.Drawing.Color.Empty
        Me.bubbleb6.BorderRadius = 12
        Me.bubbleb6.BorderThickness = 0
        Me.bubbleb6.Controls.Add(Me.lblTextb6)
        Me.bubbleb6.Controls.Add(Me.lblTimeb6)
        Me.bubbleb6.Elevation = 1
        Me.bubbleb6.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.bubbleb6.FillGradientColor = System.Drawing.Color.Empty
        Me.bubbleb6.HoverBorderColor = System.Drawing.Color.Empty
        Me.bubbleb6.HoverFillColor = System.Drawing.Color.Empty
        Me.bubbleb6.Location = New System.Drawing.Point(511, 348)
        Me.bubbleb6.Name = "bubbleb6"
        Me.bubbleb6.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bubbleb6.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bubbleb6.ShadowOffsetY = 2
        Me.bubbleb6.ShadowSize = 4
        Me.bubbleb6.ShowShadow = True
        Me.bubbleb6.Size = New System.Drawing.Size(309, 55)
        Me.bubbleb6.TabIndex = 5
        '
        'lblTextb6
        '
        Me.lblTextb6.AnimationColor = System.Drawing.Color.Empty
        Me.lblTextb6.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTextb6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTextb6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTextb6.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTextb6.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTextb6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.lblTextb6.GlowColor = System.Drawing.Color.Empty
        Me.lblTextb6.HighlightColor = System.Drawing.Color.Empty
        Me.lblTextb6.LineColor = System.Drawing.Color.Empty
        Me.lblTextb6.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTextb6.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTextb6.Location = New System.Drawing.Point(9, 7)
        Me.lblTextb6.Name = "lblTextb6"
        Me.lblTextb6.OutlineColor = System.Drawing.Color.Empty
        Me.lblTextb6.ShadowColor = System.Drawing.Color.Empty
        Me.lblTextb6.Size = New System.Drawing.Size(291, 35)
        Me.lblTextb6.TabIndex = 0
        Me.lblTextb6.Text = "Keef badi nehki 3 features jdeeda ma3ak"
        Me.lblTextb6.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTextb6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTextb6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTextb6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTextb6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTimeb6
        '
        Me.lblTimeb6.AnimationColor = System.Drawing.Color.Empty
        Me.lblTimeb6.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTimeb6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTimeb6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTimeb6.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTimeb6.Font = New System.Drawing.Font("Segoe UI", 7.0!)
        Me.lblTimeb6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(83, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.lblTimeb6.GlowColor = System.Drawing.Color.Empty
        Me.lblTimeb6.HighlightColor = System.Drawing.Color.Empty
        Me.lblTimeb6.LineColor = System.Drawing.Color.Empty
        Me.lblTimeb6.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTimeb6.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTimeb6.Location = New System.Drawing.Point(9, 40)
        Me.lblTimeb6.Name = "lblTimeb6"
        Me.lblTimeb6.OutlineColor = System.Drawing.Color.Empty
        Me.lblTimeb6.ShadowColor = System.Drawing.Color.Empty
        Me.lblTimeb6.Size = New System.Drawing.Size(291, 12)
        Me.lblTimeb6.TabIndex = 1
        Me.lblTimeb6.Text = "9:42 AM  ✓✓"
        Me.lblTimeb6.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeb6.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTimeb6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTimeb6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTimeb6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTimeb6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'convInputBar
        '
        Me.convInputBar.BackColor = System.Drawing.Color.Transparent
        Me.convInputBar.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.convInputBar.BorderGradientColor = System.Drawing.Color.Empty
        Me.convInputBar.BorderRadius = 0
        Me.convInputBar.BorderThickness = 0
        Me.convInputBar.Controls.Add(Me.btnEmoji)
        Me.convInputBar.Controls.Add(Me.btnAttach)
        Me.convInputBar.Controls.Add(Me.txtMessage)
        Me.convInputBar.Controls.Add(Me.btnSend)
        Me.convInputBar.FillColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.convInputBar.FillGradientColor = System.Drawing.Color.Empty
        Me.convInputBar.HoverBorderColor = System.Drawing.Color.Empty
        Me.convInputBar.HoverFillColor = System.Drawing.Color.Empty
        Me.convInputBar.Location = New System.Drawing.Point(0, 621)
        Me.convInputBar.Name = "convInputBar"
        Me.convInputBar.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.convInputBar.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.convInputBar.Size = New System.Drawing.Size(833, 55)
        Me.convInputBar.TabIndex = 6
        '
        'btnEmoji
        '
        Me.btnEmoji.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnEmoji.ColorHover = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnEmoji.ColorNone = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnEmoji.CornerRadius = 17
        Me.btnEmoji.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnEmoji.FillHoverColor = System.Drawing.Color.Empty
        Me.btnEmoji.ForeColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.btnEmoji.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnEmoji.Location = New System.Drawing.Point(10, 13)
        Me.btnEmoji.Name = "btnEmoji"
        Me.btnEmoji.Size = New System.Drawing.Size(29, 29)
        Me.btnEmoji.TabIndex = 0
        Me.btnEmoji.Text = "😊"
        Me.btnEmoji.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.btnEmoji.TextHoverColor = System.Drawing.Color.Empty
        Me.btnEmoji.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnEmoji.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnEmoji.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnEmoji.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnAttach
        '
        Me.btnAttach.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnAttach.ColorHover = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnAttach.ColorNone = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnAttach.CornerRadius = 17
        Me.btnAttach.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnAttach.FillHoverColor = System.Drawing.Color.Empty
        Me.btnAttach.ForeColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.btnAttach.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnAttach.Location = New System.Drawing.Point(43, 13)
        Me.btnAttach.Name = "btnAttach"
        Me.btnAttach.Size = New System.Drawing.Size(29, 29)
        Me.btnAttach.TabIndex = 1
        Me.btnAttach.Text = "📎"
        Me.btnAttach.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.btnAttach.TextHoverColor = System.Drawing.Color.Empty
        Me.btnAttach.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnAttach.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnAttach.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnAttach.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'txtMessage
        '
        Me.txtMessage.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtMessage.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtMessage.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtMessage.CornerRadius = 20
        Me.txtMessage.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.txtMessage.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtMessage.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtMessage.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtMessage.FocusFillColor = System.Drawing.Color.Empty
        Me.txtMessage.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtMessage.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtMessage.HelperColor = System.Drawing.Color.Empty
        Me.txtMessage.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtMessage.HoverFillColor = System.Drawing.Color.Empty
        Me.txtMessage.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtMessage.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtMessage.LeftIcon = monstermcGuiDll.MTextIcon.Edit
        Me.txtMessage.Location = New System.Drawing.Point(81, 10)
        Me.txtMessage.Name = "txtMessage"
        Me.txtMessage.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtMessage.PlaceholderText = "Type a message"
        Me.txtMessage.Size = New System.Drawing.Size(698, 35)
        Me.txtMessage.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtMessage.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtMessage.TabIndex = 2
        Me.txtMessage.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtMessage.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtMessage.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtMessage.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtMessage.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'btnSend
        '
        Me.btnSend.BackColor = System.Drawing.Color.Transparent
        Me.btnSend.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnSend.BorderRadius = 20
        Me.btnSend.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnSend.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnSend.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnSend.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(132, Byte), Integer))
        Me.btnSend.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnSend.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnSend.ForeColor = System.Drawing.Color.White
        Me.btnSend.HoverColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(188, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.btnSend.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.btnSend.HoverTextColor = System.Drawing.Color.Empty
        Me.btnSend.Location = New System.Drawing.Point(785, 10)
        Me.btnSend.Name = "btnSend"
        Me.btnSend.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnSend.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.btnSend.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnSend.Size = New System.Drawing.Size(34, 35)
        Me.btnSend.TabIndex = 3
        Me.btnSend.Text = "➤"
        Me.btnSend.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnSend.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnSend.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnSend.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'convHeader
        '
        Me.convHeader.BackColor = System.Drawing.Color.Transparent
        Me.convHeader.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.convHeader.BorderGradientColor = System.Drawing.Color.Empty
        Me.convHeader.BorderRadius = 0
        Me.convHeader.BorderThickness = 0
        Me.convHeader.Controls.Add(Me.avatarActive)
        Me.convHeader.Controls.Add(Me.lblActiveName)
        Me.convHeader.Controls.Add(Me.pillOnline)
        Me.convHeader.Controls.Add(Me.btnCallVideo)
        Me.convHeader.Controls.Add(Me.btnCallVoice)
        Me.convHeader.Controls.Add(Me.btnSearchChat)
        Me.convHeader.FillColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.convHeader.FillGradientColor = System.Drawing.Color.Empty
        Me.convHeader.HoverBorderColor = System.Drawing.Color.Empty
        Me.convHeader.HoverFillColor = System.Drawing.Color.Empty
        Me.convHeader.Location = New System.Drawing.Point(0, 0)
        Me.convHeader.Name = "convHeader"
        Me.convHeader.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.convHeader.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.convHeader.Size = New System.Drawing.Size(833, 55)
        Me.convHeader.TabIndex = 7
        '
        'avatarActive
        '
        Me.avatarActive.BackColor = System.Drawing.Color.Transparent
        Me.avatarActive.BadgeBorderColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.avatarActive.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.avatarActive.BadgeSize = 14
        Me.avatarActive.BadgeTextColor = System.Drawing.Color.White
        Me.avatarActive.BadgeVisible = True
        Me.avatarActive.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avatarActive.BorderRadius = 9999
        Me.avatarActive.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avatarActive.CheckedRingColor = System.Drawing.Color.Empty
        Me.avatarActive.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avatarActive.Circular = True
        Me.avatarActive.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avatarActive.ClipImage = True
        Me.avatarActive.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avatarActive.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avatarActive.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avatarActive.FillColor = System.Drawing.Color.Transparent
        Me.avatarActive.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.avatarActive.ForeColor = System.Drawing.Color.White
        Me.avatarActive.HoverColor = System.Drawing.Color.Transparent
        Me.avatarActive.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarActive.HoverRingColor = System.Drawing.Color.Empty
        Me.avatarActive.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avatarActive.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avatarActive.ImagePadding = 0
        Me.avatarActive.Location = New System.Drawing.Point(14, 10)
        Me.avatarActive.Name = "avatarActive"
        Me.avatarActive.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avatarActive.PressedColor = System.Drawing.Color.Transparent
        Me.avatarActive.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarActive.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avatarActive.RingColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(136, Byte), Integer))
        Me.avatarActive.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(221, Byte), Integer), CType(CType(193, Byte), Integer))
        Me.avatarActive.RingThickness = 2
        Me.avatarActive.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarActive.Size = New System.Drawing.Size(35, 35)
        Me.avatarActive.TabIndex = 0
        Me.avatarActive.Text = "LH"
        Me.avatarActive.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avatarActive.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avatarActive.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avatarActive.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblActiveName
        '
        Me.lblActiveName.AnimationColor = System.Drawing.Color.Empty
        Me.lblActiveName.BackGradientColor = System.Drawing.Color.Empty
        Me.lblActiveName.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblActiveName.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblActiveName.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblActiveName.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblActiveName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.lblActiveName.GlowColor = System.Drawing.Color.Empty
        Me.lblActiveName.HighlightColor = System.Drawing.Color.Empty
        Me.lblActiveName.LineColor = System.Drawing.Color.Empty
        Me.lblActiveName.LineGradientColor = System.Drawing.Color.Empty
        Me.lblActiveName.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblActiveName.Location = New System.Drawing.Point(58, 7)
        Me.lblActiveName.Name = "lblActiveName"
        Me.lblActiveName.OutlineColor = System.Drawing.Color.Empty
        Me.lblActiveName.ShadowColor = System.Drawing.Color.Empty
        Me.lblActiveName.Size = New System.Drawing.Size(189, 19)
        Me.lblActiveName.TabIndex = 1
        Me.lblActiveName.Text = "Layla Hammoud"
        Me.lblActiveName.TextGradientColor = System.Drawing.Color.Empty
        Me.lblActiveName.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblActiveName.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblActiveName.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblActiveName.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pillOnline
        '
        Me.pillOnline.AnimationColor = System.Drawing.Color.Empty
        Me.pillOnline.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.pillOnline.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pillOnline.BorderRadius = 10
        Me.pillOnline.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pillOnline.DisabledForeColor = System.Drawing.Color.Empty
        Me.pillOnline.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.pillOnline.ForeColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.pillOnline.GlowColor = System.Drawing.Color.Empty
        Me.pillOnline.HighlightColor = System.Drawing.Color.Empty
        Me.pillOnline.LineColor = System.Drawing.Color.Empty
        Me.pillOnline.LineGradientColor = System.Drawing.Color.Empty
        Me.pillOnline.LinkHoverColor = System.Drawing.Color.Empty
        Me.pillOnline.Location = New System.Drawing.Point(58, 28)
        Me.pillOnline.Name = "pillOnline"
        Me.pillOnline.OutlineColor = System.Drawing.Color.Empty
        Me.pillOnline.ShadowColor = System.Drawing.Color.Empty
        Me.pillOnline.Size = New System.Drawing.Size(48, 16)
        Me.pillOnline.TabIndex = 2
        Me.pillOnline.Text = "Online"
        Me.pillOnline.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pillOnline.TextGradientColor = System.Drawing.Color.Empty
        Me.pillOnline.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pillOnline.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pillOnline.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pillOnline.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnCallVideo
        '
        Me.btnCallVideo.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnCallVideo.ColorHover = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnCallVideo.ColorNone = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnCallVideo.CornerRadius = 17
        Me.btnCallVideo.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnCallVideo.FillHoverColor = System.Drawing.Color.Empty
        Me.btnCallVideo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.btnCallVideo.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnCallVideo.Location = New System.Drawing.Point(720, 13)
        Me.btnCallVideo.Name = "btnCallVideo"
        Me.btnCallVideo.Size = New System.Drawing.Size(29, 29)
        Me.btnCallVideo.TabIndex = 3
        Me.btnCallVideo.Text = "🎥"
        Me.btnCallVideo.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.btnCallVideo.TextHoverColor = System.Drawing.Color.Empty
        Me.btnCallVideo.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnCallVideo.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnCallVideo.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnCallVideo.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnCallVoice
        '
        Me.btnCallVoice.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnCallVoice.ColorHover = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnCallVoice.ColorNone = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnCallVoice.CornerRadius = 17
        Me.btnCallVoice.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnCallVoice.FillHoverColor = System.Drawing.Color.Empty
        Me.btnCallVoice.ForeColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.btnCallVoice.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnCallVoice.Location = New System.Drawing.Point(756, 13)
        Me.btnCallVoice.Name = "btnCallVoice"
        Me.btnCallVoice.Size = New System.Drawing.Size(29, 29)
        Me.btnCallVoice.TabIndex = 4
        Me.btnCallVoice.Text = "📞"
        Me.btnCallVoice.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.btnCallVoice.TextHoverColor = System.Drawing.Color.Empty
        Me.btnCallVoice.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnCallVoice.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnCallVoice.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnCallVoice.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnSearchChat
        '
        Me.btnSearchChat.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnSearchChat.ColorHover = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnSearchChat.ColorNone = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnSearchChat.CornerRadius = 17
        Me.btnSearchChat.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnSearchChat.FillHoverColor = System.Drawing.Color.Empty
        Me.btnSearchChat.ForeColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.btnSearchChat.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnSearchChat.Location = New System.Drawing.Point(792, 13)
        Me.btnSearchChat.Name = "btnSearchChat"
        Me.btnSearchChat.Size = New System.Drawing.Size(29, 29)
        Me.btnSearchChat.TabIndex = 5
        Me.btnSearchChat.Text = "🔍"
        Me.btnSearchChat.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.btnSearchChat.TextHoverColor = System.Drawing.Color.Empty
        Me.btnSearchChat.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnSearchChat.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnSearchChat.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnSearchChat.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepHeader
        '
        Me.sepHeader.BackColor = System.Drawing.Color.Transparent
        Me.sepHeader.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepHeader.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepHeader.HoverColor = System.Drawing.Color.Empty
        Me.sepHeader.LineColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.sepHeader.Location = New System.Drawing.Point(14, 55)
        Me.sepHeader.Name = "sepHeader"
        Me.sepHeader.OrnamentColor = System.Drawing.Color.Empty
        Me.sepHeader.Size = New System.Drawing.Size(806, 7)
        Me.sepHeader.TabIndex = 8
        Me.sepHeader.TabStop = False
        Me.sepHeader.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepHeader.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepHeader.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepHeader.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'shadow
        '
        Me.shadow.CornerRadius = 16
        Me.shadow.OffsetY = 20
        Me.shadow.ShadowOpacity = 34
        Me.shadow.Target = Me
        '
        'resizer
        '
        Me.resizer.CornerRadius = 16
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
        'FormChatMessenger
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(12, Byte), Integer), CType(CType(14, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1200, 745)
        Me.Controls.Add(Me.bg)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormChatMessenger"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Messages"
        Me.bg.ResumeLayout(False)
        Me.header.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.sidebar.ResumeLayout(False)
        Me.rowLayla.ResumeLayout(False)
        Me.rowMarketing.ResumeLayout(False)
        Me.rowOmar.ResumeLayout(False)
        Me.rowMama.ResumeLayout(False)
        Me.rowDevSupport.ResumeLayout(False)
        Me.rowNovaStudio.ResumeLayout(False)
        Me.conversation.ResumeLayout(False)
        Me.bubbleb1.ResumeLayout(False)
        Me.bubbleb2.ResumeLayout(False)
        Me.bubbleb3.ResumeLayout(False)
        Me.bubbleb4.ResumeLayout(False)
        Me.bubbleb5.ResumeLayout(False)
        Me.bubbleb6.ResumeLayout(False)
        Me.convInputBar.ResumeLayout(False)
        Me.convHeader.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents bg As monstermcGuiDll.MGradientPanel
    Friend WithEvents header As monstermcGuiDll.MPanel
    Friend WithEvents avBrand As monstermcGuiDll.MCircleButton
    Friend WithEvents lblBrand As monstermcGuiDll.MLabel
    Friend WithEvents ctlBox As monstermcGuiDll.MControlBox
    Friend WithEvents pnlRoot As monstermcGuiDll.MContainer
    Friend WithEvents sidebar As monstermcGuiDll.MPanel
    Friend WithEvents avatarSelf As monstermcGuiDll.MCircleButton
    Friend WithEvents btnNewChat As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents btnMenu As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents txtFilter As monstermcGuiDll.MTextBox
    Friend WithEvents chipAll As monstermcGuiDll.MChip
    Friend WithEvents chipUnread As monstermcGuiDll.MChip
    Friend WithEvents chipGroups As monstermcGuiDll.MChip
    Friend WithEvents sepList As monstermcGuiDll.MHSeparator
    Friend WithEvents rowLayla As monstermcGuiDll.MPanel
    Friend WithEvents accentLayla As monstermcGuiDll.MPanel
    Friend WithEvents avatarLayla As monstermcGuiDll.MCircleButton
    Friend WithEvents lblNameLayla As monstermcGuiDll.MLabel
    Friend WithEvents lblPreviewLayla As monstermcGuiDll.MLabel
    Friend WithEvents lblTimeLayla As monstermcGuiDll.MLabel
    Friend WithEvents rowMarketing As monstermcGuiDll.MPanel
    Friend WithEvents avatarMarketing As monstermcGuiDll.MCircleButton
    Friend WithEvents lblNameMarketing As monstermcGuiDll.MLabel
    Friend WithEvents lblPreviewMarketing As monstermcGuiDll.MLabel
    Friend WithEvents lblTimeMarketing As monstermcGuiDll.MLabel
    Friend WithEvents rowOmar As monstermcGuiDll.MPanel
    Friend WithEvents avatarOmar As monstermcGuiDll.MCircleButton
    Friend WithEvents lblNameOmar As monstermcGuiDll.MLabel
    Friend WithEvents lblPreviewOmar As monstermcGuiDll.MLabel
    Friend WithEvents lblTimeOmar As monstermcGuiDll.MLabel
    Friend WithEvents rowMama As monstermcGuiDll.MPanel
    Friend WithEvents avatarMama As monstermcGuiDll.MCircleButton
    Friend WithEvents lblNameMama As monstermcGuiDll.MLabel
    Friend WithEvents lblPreviewMama As monstermcGuiDll.MLabel
    Friend WithEvents lblTimeMama As monstermcGuiDll.MLabel
    Friend WithEvents rowDevSupport As monstermcGuiDll.MPanel
    Friend WithEvents avatarDevSupport As monstermcGuiDll.MCircleButton
    Friend WithEvents lblNameDevSupport As monstermcGuiDll.MLabel
    Friend WithEvents lblPreviewDevSupport As monstermcGuiDll.MLabel
    Friend WithEvents lblTimeDevSupport As monstermcGuiDll.MLabel
    Friend WithEvents rowNovaStudio As monstermcGuiDll.MPanel
    Friend WithEvents avatarNovaStudio As monstermcGuiDll.MCircleButton
    Friend WithEvents lblNameNovaStudio As monstermcGuiDll.MLabel
    Friend WithEvents lblPreviewNovaStudio As monstermcGuiDll.MLabel
    Friend WithEvents lblTimeNovaStudio As monstermcGuiDll.MLabel
    Friend WithEvents badgeLayla As monstermcGuiDll.MBadge
    Friend WithEvents badgeMama As monstermcGuiDll.MBadge
    Friend WithEvents conversation As monstermcGuiDll.MPanel
    Friend WithEvents convHeader As monstermcGuiDll.MPanel
    Friend WithEvents avatarActive As monstermcGuiDll.MCircleButton
    Friend WithEvents lblActiveName As monstermcGuiDll.MLabel
    Friend WithEvents pillOnline As monstermcGuiDll.MLabel
    Friend WithEvents btnCallVideo As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents btnCallVoice As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents btnSearchChat As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents sepHeader As monstermcGuiDll.MHSeparator
    Friend WithEvents bubbleb1 As monstermcGuiDll.MPanel
    Friend WithEvents lblTextb1 As monstermcGuiDll.MLabel
    Friend WithEvents lblTimeb1 As monstermcGuiDll.MLabel
    Friend WithEvents bubbleb2 As monstermcGuiDll.MPanel
    Friend WithEvents lblTextb2 As monstermcGuiDll.MLabel
    Friend WithEvents lblTimeb2 As monstermcGuiDll.MLabel
    Friend WithEvents bubbleb3 As monstermcGuiDll.MPanel
    Friend WithEvents lblTextb3 As monstermcGuiDll.MLabel
    Friend WithEvents lblTimeb3 As monstermcGuiDll.MLabel
    Friend WithEvents bubbleb4 As monstermcGuiDll.MPanel
    Friend WithEvents lblTextb4 As monstermcGuiDll.MLabel
    Friend WithEvents lblTimeb4 As monstermcGuiDll.MLabel
    Friend WithEvents bubbleb5 As monstermcGuiDll.MPanel
    Friend WithEvents lblTextb5 As monstermcGuiDll.MLabel
    Friend WithEvents lblTimeb5 As monstermcGuiDll.MLabel
    Friend WithEvents btnPlayVoice As monstermcGuiDll.MCircleButton
    Friend WithEvents barVoice As monstermcGuiDll.MProgressBar
    Friend WithEvents lblVoiceDur As monstermcGuiDll.MLabel
    Friend WithEvents bubbleb6 As monstermcGuiDll.MPanel
    Friend WithEvents lblTextb6 As monstermcGuiDll.MLabel
    Friend WithEvents lblTimeb6 As monstermcGuiDll.MLabel
    Friend WithEvents convInputBar As monstermcGuiDll.MPanel
    Friend WithEvents btnEmoji As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents btnAttach As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents txtMessage As monstermcGuiDll.MTextBox
    Friend WithEvents btnSend As monstermcGuiDll.MGradientButton
    Friend WithEvents shadow As monstermcGuiDll.MShadowForm
    Friend WithEvents resizer As monstermcGuiDll.MResizeForm
    Friend WithEvents dragger As monstermcGuiDll.MDragControl
    Friend WithEvents closer As monstermcGuiDll.MCloseForm
End Class