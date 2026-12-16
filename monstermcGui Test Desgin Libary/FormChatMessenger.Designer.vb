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
        Me.badgeLayla = New monstermcGuiDll.MBadge()
        Me.badgeMama = New monstermcGuiDll.MBadge()
        Me.conversation = New monstermcGuiDll.MPanel()
        Me.convHeader = New monstermcGuiDll.MPanel()
        Me.avatarActive = New monstermcGuiDll.MCircleButton()
        Me.lblActiveName = New monstermcGuiDll.MLabel()
        Me.pillOnline = New monstermcGuiDll.MLabel()
        Me.btnCallVideo = New monstermcGuiDll.MButtonHoverEffect()
        Me.btnCallVoice = New monstermcGuiDll.MButtonHoverEffect()
        Me.btnSearchChat = New monstermcGuiDll.MButtonHoverEffect()
        Me.sepHeader = New monstermcGuiDll.MHSeparator()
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
        Me.btnPlayVoice = New monstermcGuiDll.MCircleButton()
        Me.barVoice = New monstermcGuiDll.MProgressBar()
        Me.lblVoiceDur = New monstermcGuiDll.MLabel()
        Me.lblTextb5 = New monstermcGuiDll.MLabel()
        Me.lblTimeb5 = New monstermcGuiDll.MLabel()
        Me.bubbleb6 = New monstermcGuiDll.MPanel()
        Me.lblTextb6 = New monstermcGuiDll.MLabel()
        Me.lblTimeb6 = New monstermcGuiDll.MLabel()
        Me.convInputBar = New monstermcGuiDll.MPanel()
        Me.btnEmoji = New monstermcGuiDll.MButtonHoverEffect()
        Me.btnAttach = New monstermcGuiDll.MButtonHoverEffect()
        Me.txtMessage = New monstermcGuiDll.MTextBox()
        Me.btnSend = New monstermcGuiDll.MGradientButton()
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.SuspendLayout()
        Me.bg.SuspendLayout()
        Me.bg.BorderRadius = 0
        Me.bg.Dock = System.Windows.Forms.DockStyle.Fill
        Me.bg.StartColor = System.Drawing.Color.FromArgb(8, 13, 15)
        Me.bg.EndColor = System.Drawing.Color.FromArgb(14, 22, 25)
        Me.bg.GradientAngle = 135.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Size = New System.Drawing.Size(1400, 860)
        Me.header.SuspendLayout()
        Me.header.BorderRadius = 0
        Me.header.BorderThickness = 0
        Me.header.Elevation = 2
        Me.header.ShowShadow = True
        Me.header.ShadowSize = 8
        Me.header.FillColor = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Size = New System.Drawing.Size(1400, 56)
        Me.header.Name = "header"
        Me.avBrand.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.avBrand.ForeColor = System.Drawing.Color.White
        Me.avBrand.Location = New System.Drawing.Point(20, 6)
        Me.avBrand.Size = New System.Drawing.Size(44, 44)
        Me.avBrand.PlaceholderColor = System.Drawing.Color.FromArgb(28, 38, 44)
        Me.avBrand.RingColor = System.Drawing.Color.FromArgb(0, 168, 132)
        Me.avBrand.RingColor2 = System.Drawing.Color.FromArgb(37, 211, 102)
        Me.avBrand.RingThickness = 2
        Me.avBrand.Text = "W"
        Me.avBrand.Name = "avBrand"
        Me.lblBrand.AutoSize = False
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(233, 237, 239)
        Me.lblBrand.Location = New System.Drawing.Point(76, 8)
        Me.lblBrand.Size = New System.Drawing.Size(220, 32)
        Me.lblBrand.Text = "Messages"
        Me.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblBrand.Name = "lblBrand"
        Me.ctlBox.BoxStyle = monstermcGuiDll.MControlBoxStyle.Circles
        Me.ctlBox.ShowMaximize = False
        Me.ctlBox.Location = New System.Drawing.Point(1250, 8)
        Me.ctlBox.Size = New System.Drawing.Size(140, 40)
        Me.ctlBox.Name = "ctlBox"
        Me.header.Controls.Add(Me.avBrand)
        Me.header.Controls.Add(Me.lblBrand)
        Me.header.Controls.Add(Me.ctlBox)
        Me.bg.Controls.Add(Me.header)
        Me.pnlRoot.SuspendLayout()
        Me.pnlRoot.BorderRadius = 0
        Me.pnlRoot.FillColor = System.Drawing.Color.Transparent
        Me.pnlRoot.Location = New System.Drawing.Point(0, 56)
        Me.pnlRoot.Size = New System.Drawing.Size(1400, 804)
        Me.pnlRoot.Name = "pnlRoot"
        Me.sidebar.SuspendLayout()
        Me.sidebar.BorderColor = System.Drawing.Color.FromArgb(38, 50, 56)
        Me.sidebar.BorderRadius = 16
        Me.sidebar.BorderThickness = 1
        Me.sidebar.FillColor = System.Drawing.Color.FromArgb(17, 27, 33)
        Me.sidebar.Location = New System.Drawing.Point(16, 12)
        Me.sidebar.Size = New System.Drawing.Size(380, 780)
        Me.sidebar.Name = "sidebar"
        Me.avatarSelf.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.avatarSelf.ForeColor = System.Drawing.Color.White
        Me.avatarSelf.Location = New System.Drawing.Point(16, 14)
        Me.avatarSelf.Size = New System.Drawing.Size(40, 40)
        Me.avatarSelf.PlaceholderColor = System.Drawing.Color.FromArgb(28, 38, 44)
        Me.avatarSelf.RingColor = System.Drawing.Color.FromArgb(0, 168, 132)
        Me.avatarSelf.RingColor2 = System.Drawing.Color.FromArgb(37, 211, 102)
        Me.avatarSelf.RingThickness = 2
        Me.avatarSelf.Text = "Y"
        Me.avatarSelf.Name = "avatarSelf"
        Me.btnNewChat.Text = "✏"
        Me.btnNewChat.Size = New System.Drawing.Size(34, 34)
        Me.btnNewChat.Location = New System.Drawing.Point(290, 16)
        Me.btnNewChat.CornerRadius = 17
        Me.btnNewChat.ColorNone = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.btnNewChat.ColorHover = System.Drawing.Color.FromArgb(37, 211, 102)
        Me.btnNewChat.ForeColor = System.Drawing.Color.FromArgb(233, 237, 239)
        Me.btnNewChat.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnNewChat.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.btnNewChat.Name = "btnNewChat"
        Me.btnMenu.Text = "⋮"
        Me.btnMenu.Size = New System.Drawing.Size(34, 34)
        Me.btnMenu.Location = New System.Drawing.Point(330, 16)
        Me.btnMenu.CornerRadius = 17
        Me.btnMenu.ColorNone = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.btnMenu.ColorHover = System.Drawing.Color.FromArgb(37, 211, 102)
        Me.btnMenu.ForeColor = System.Drawing.Color.FromArgb(233, 237, 239)
        Me.btnMenu.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnMenu.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.btnMenu.Name = "btnMenu"
        Me.txtFilter.CornerRadius = 10
        Me.txtFilter.FillColor = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.txtFilter.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtFilter.LeftIcon = monstermcGuiDll.MTextIcon.Search
        Me.txtFilter.Location = New System.Drawing.Point(16, 66)
        Me.txtFilter.Size = New System.Drawing.Size(348, 36)
        Me.txtFilter.PlaceholderText = "Search or start new chat"
        Me.txtFilter.Preset = monstermcGuiDll.MTextBoxPreset.Dark
        Me.txtFilter.ShowClearButton = True
        Me.txtFilter.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtFilter.Name = "txtFilter"
        Me.chipAll.BorderRadius = 15
        Me.chipAll.Checkable = True
        Me.chipAll.FillColor = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.chipAll.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipAll.ForeColor = System.Drawing.Color.FromArgb(233, 237, 239)
        Me.chipAll.HoverColor = System.Drawing.Color.FromArgb(44, 58, 66)
        Me.chipAll.Location = New System.Drawing.Point(16, 112)
        Me.chipAll.PressedColor = System.Drawing.Color.FromArgb(24, 34, 40)
        Me.chipAll.Selected = True
        Me.chipAll.SelectedFillColor = System.Drawing.Color.FromArgb(0, 168, 132)
        Me.chipAll.SelectedTextColor = System.Drawing.Color.White
        Me.chipAll.Size = New System.Drawing.Size(74, 30)
        Me.chipAll.Text = "All"
        Me.chipAll.Name = "chipAll"
        Me.chipUnread.BorderRadius = 15
        Me.chipUnread.Checkable = True
        Me.chipUnread.FillColor = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.chipUnread.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipUnread.ForeColor = System.Drawing.Color.FromArgb(233, 237, 239)
        Me.chipUnread.HoverColor = System.Drawing.Color.FromArgb(44, 58, 66)
        Me.chipUnread.Location = New System.Drawing.Point(98, 112)
        Me.chipUnread.PressedColor = System.Drawing.Color.FromArgb(24, 34, 40)
        Me.chipUnread.Selected = False
        Me.chipUnread.SelectedFillColor = System.Drawing.Color.FromArgb(0, 168, 132)
        Me.chipUnread.SelectedTextColor = System.Drawing.Color.White
        Me.chipUnread.Size = New System.Drawing.Size(86, 30)
        Me.chipUnread.Text = "Unread"
        Me.chipUnread.Name = "chipUnread"
        Me.chipGroups.BorderRadius = 15
        Me.chipGroups.Checkable = True
        Me.chipGroups.FillColor = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.chipGroups.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipGroups.ForeColor = System.Drawing.Color.FromArgb(233, 237, 239)
        Me.chipGroups.HoverColor = System.Drawing.Color.FromArgb(44, 58, 66)
        Me.chipGroups.Location = New System.Drawing.Point(196, 112)
        Me.chipGroups.PressedColor = System.Drawing.Color.FromArgb(24, 34, 40)
        Me.chipGroups.Selected = False
        Me.chipGroups.SelectedFillColor = System.Drawing.Color.FromArgb(0, 168, 132)
        Me.chipGroups.SelectedTextColor = System.Drawing.Color.White
        Me.chipGroups.Size = New System.Drawing.Size(86, 30)
        Me.chipGroups.Text = "Groups"
        Me.chipGroups.Name = "chipGroups"
        Me.sepList.LineColor = System.Drawing.Color.FromArgb(38, 50, 56)
        Me.sepList.Location = New System.Drawing.Point(16, 154)
        Me.sepList.Size = New System.Drawing.Size(348, 8)
        Me.sepList.Name = "sepList"
        Me.sidebar.Controls.Add(Me.avatarSelf)
        Me.sidebar.Controls.Add(Me.btnNewChat)
        Me.sidebar.Controls.Add(Me.btnMenu)
        Me.sidebar.Controls.Add(Me.txtFilter)
        Me.sidebar.Controls.Add(Me.chipAll)
        Me.sidebar.Controls.Add(Me.chipUnread)
        Me.sidebar.Controls.Add(Me.chipGroups)
        Me.sidebar.Controls.Add(Me.sepList)
        Me.rowLayla.SuspendLayout()
        Me.rowLayla.BorderRadius = 12
        Me.rowLayla.BorderThickness = 0
        Me.rowLayla.FillColor = System.Drawing.Color.FromArgb(42, 57, 66)
        Me.rowLayla.HoverFillColor = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.rowLayla.Location = New System.Drawing.Point(16, 168)
        Me.rowLayla.Size = New System.Drawing.Size(348, 64)
        Me.rowLayla.Name = "rowLayla"
        Me.accentLayla.BorderRadius = 0
        Me.accentLayla.BorderThickness = 0
        Me.accentLayla.FillColor = System.Drawing.Color.FromArgb(37, 211, 102)
        Me.accentLayla.Location = New System.Drawing.Point(0, 0)
        Me.accentLayla.Size = New System.Drawing.Size(8, 64)
        Me.accentLayla.Name = "accentLayla"
        Me.avatarLayla.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.avatarLayla.ForeColor = System.Drawing.Color.White
        Me.avatarLayla.Location = New System.Drawing.Point(10, 9)
        Me.avatarLayla.Size = New System.Drawing.Size(46, 46)
        Me.avatarLayla.PlaceholderColor = System.Drawing.Color.FromArgb(28, 38, 44)
        Me.avatarLayla.RingColor = System.Drawing.Color.FromArgb(0, 150, 136)
        Me.avatarLayla.RingColor2 = System.Drawing.Color.FromArgb(100, 221, 193)
        Me.avatarLayla.RingThickness = 2
        Me.avatarLayla.BadgeVisible = True
        Me.avatarLayla.BadgeColor = System.Drawing.Color.FromArgb(37, 211, 102)
        Me.avatarLayla.BadgeBorderColor = System.Drawing.Color.FromArgb(42, 57, 66)
        Me.avatarLayla.BadgeBorderWidth = 2
        Me.avatarLayla.BadgeSize = 12
        Me.avatarLayla.BadgeCorner = monstermcGuiDll.BadgePosition.BottomRight
        Me.avatarLayla.Text = "LH"
        Me.avatarLayla.Name = "avatarLayla"
        Me.lblNameLayla.AutoSize = False
        Me.lblNameLayla.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblNameLayla.ForeColor = System.Drawing.Color.FromArgb(233, 237, 239)
        Me.lblNameLayla.Location = New System.Drawing.Point(66, 8)
        Me.lblNameLayla.Size = New System.Drawing.Size(210, 20)
        Me.lblNameLayla.Text = "Layla Hammoud"
        Me.lblNameLayla.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblNameLayla.Name = "lblNameLayla"
        Me.lblPreviewLayla.AutoSize = False
        Me.lblPreviewLayla.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblPreviewLayla.ForeColor = System.Drawing.Color.FromArgb(134, 150, 160)
        Me.lblPreviewLayla.Location = New System.Drawing.Point(66, 30)
        Me.lblPreviewLayla.Size = New System.Drawing.Size(210, 18)
        Me.lblPreviewLayla.Text = "Ok shu ra2yak bel design?"
        Me.lblPreviewLayla.TextTrimming = System.Drawing.StringTrimming.EllipsisCharacter
        Me.lblPreviewLayla.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblPreviewLayla.Name = "lblPreviewLayla"
        Me.lblTimeLayla.AutoSize = False
        Me.lblTimeLayla.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.lblTimeLayla.ForeColor = System.Drawing.Color.FromArgb(134, 150, 160)
        Me.lblTimeLayla.Location = New System.Drawing.Point(282, 8)
        Me.lblTimeLayla.Size = New System.Drawing.Size(60, 16)
        Me.lblTimeLayla.Text = "9:41 AM"
        Me.lblTimeLayla.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeLayla.Name = "lblTimeLayla"
        Me.rowLayla.Controls.Add(Me.accentLayla)
        Me.rowLayla.Controls.Add(Me.avatarLayla)
        Me.rowLayla.Controls.Add(Me.lblNameLayla)
        Me.rowLayla.Controls.Add(Me.lblPreviewLayla)
        Me.rowLayla.Controls.Add(Me.lblTimeLayla)
        Me.badgeLayla.AnchorControl = Me.avatarLayla
        Me.badgeLayla.Value = 2
        Me.badgeLayla.RingColor = System.Drawing.Color.FromArgb(42, 57, 66)
        Me.badgeLayla.Name = "badgeLayla"
        Me.rowLayla.Controls.Add(Me.badgeLayla)
        Me.sidebar.Controls.Add(Me.rowLayla)
        Me.rowMarketing.SuspendLayout()
        Me.rowMarketing.BorderRadius = 12
        Me.rowMarketing.BorderThickness = 0
        Me.rowMarketing.FillColor = System.Drawing.Color.FromArgb(17, 27, 33)
        Me.rowMarketing.HoverFillColor = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.rowMarketing.Location = New System.Drawing.Point(16, 238)
        Me.rowMarketing.Size = New System.Drawing.Size(348, 64)
        Me.rowMarketing.Name = "rowMarketing"
        Me.avatarMarketing.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.avatarMarketing.ForeColor = System.Drawing.Color.White
        Me.avatarMarketing.Location = New System.Drawing.Point(10, 9)
        Me.avatarMarketing.Size = New System.Drawing.Size(46, 46)
        Me.avatarMarketing.PlaceholderColor = System.Drawing.Color.FromArgb(28, 38, 44)
        Me.avatarMarketing.RingColor = System.Drawing.Color.FromArgb(85, 139, 47)
        Me.avatarMarketing.RingColor2 = System.Drawing.Color.FromArgb(174, 213, 129)
        Me.avatarMarketing.RingThickness = 2
        Me.avatarMarketing.Text = "MT"
        Me.avatarMarketing.Name = "avatarMarketing"
        Me.lblNameMarketing.AutoSize = False
        Me.lblNameMarketing.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblNameMarketing.ForeColor = System.Drawing.Color.FromArgb(233, 237, 239)
        Me.lblNameMarketing.Location = New System.Drawing.Point(66, 8)
        Me.lblNameMarketing.Size = New System.Drawing.Size(210, 20)
        Me.lblNameMarketing.Text = "Marketing Team"
        Me.lblNameMarketing.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblNameMarketing.Name = "lblNameMarketing"
        Me.lblPreviewMarketing.AutoSize = False
        Me.lblPreviewMarketing.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblPreviewMarketing.ForeColor = System.Drawing.Color.FromArgb(134, 150, 160)
        Me.lblPreviewMarketing.Location = New System.Drawing.Point(66, 30)
        Me.lblPreviewMarketing.Size = New System.Drawing.Size(210, 18)
        Me.lblPreviewMarketing.Text = "Sarah: sent the invoice"
        Me.lblPreviewMarketing.TextTrimming = System.Drawing.StringTrimming.EllipsisCharacter
        Me.lblPreviewMarketing.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblPreviewMarketing.Name = "lblPreviewMarketing"
        Me.lblTimeMarketing.AutoSize = False
        Me.lblTimeMarketing.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.lblTimeMarketing.ForeColor = System.Drawing.Color.FromArgb(134, 150, 160)
        Me.lblTimeMarketing.Location = New System.Drawing.Point(282, 8)
        Me.lblTimeMarketing.Size = New System.Drawing.Size(60, 16)
        Me.lblTimeMarketing.Text = "9:10 AM"
        Me.lblTimeMarketing.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeMarketing.Name = "lblTimeMarketing"
        Me.rowMarketing.Controls.Add(Me.avatarMarketing)
        Me.rowMarketing.Controls.Add(Me.lblNameMarketing)
        Me.rowMarketing.Controls.Add(Me.lblPreviewMarketing)
        Me.rowMarketing.Controls.Add(Me.lblTimeMarketing)
        Me.sidebar.Controls.Add(Me.rowMarketing)
        Me.rowOmar.SuspendLayout()
        Me.rowOmar.BorderRadius = 12
        Me.rowOmar.BorderThickness = 0
        Me.rowOmar.FillColor = System.Drawing.Color.FromArgb(17, 27, 33)
        Me.rowOmar.HoverFillColor = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.rowOmar.Location = New System.Drawing.Point(16, 308)
        Me.rowOmar.Size = New System.Drawing.Size(348, 64)
        Me.rowOmar.Name = "rowOmar"
        Me.avatarOmar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.avatarOmar.ForeColor = System.Drawing.Color.White
        Me.avatarOmar.Location = New System.Drawing.Point(10, 9)
        Me.avatarOmar.Size = New System.Drawing.Size(46, 46)
        Me.avatarOmar.PlaceholderColor = System.Drawing.Color.FromArgb(28, 38, 44)
        Me.avatarOmar.RingColor = System.Drawing.Color.FromArgb(27, 94, 60)
        Me.avatarOmar.RingColor2 = System.Drawing.Color.FromArgb(76, 175, 120)
        Me.avatarOmar.RingThickness = 2
        Me.avatarOmar.Text = "OK"
        Me.avatarOmar.Name = "avatarOmar"
        Me.lblNameOmar.AutoSize = False
        Me.lblNameOmar.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblNameOmar.ForeColor = System.Drawing.Color.FromArgb(233, 237, 239)
        Me.lblNameOmar.Location = New System.Drawing.Point(66, 8)
        Me.lblNameOmar.Size = New System.Drawing.Size(210, 20)
        Me.lblNameOmar.Text = "Omar Khalil"
        Me.lblNameOmar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblNameOmar.Name = "lblNameOmar"
        Me.lblPreviewOmar.AutoSize = False
        Me.lblPreviewOmar.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblPreviewOmar.ForeColor = System.Drawing.Color.FromArgb(134, 150, 160)
        Me.lblPreviewOmar.Location = New System.Drawing.Point(66, 30)
        Me.lblPreviewOmar.Size = New System.Drawing.Size(210, 18)
        Me.lblPreviewOmar.Text = "👍"
        Me.lblPreviewOmar.TextTrimming = System.Drawing.StringTrimming.EllipsisCharacter
        Me.lblPreviewOmar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblPreviewOmar.Name = "lblPreviewOmar"
        Me.lblTimeOmar.AutoSize = False
        Me.lblTimeOmar.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.lblTimeOmar.ForeColor = System.Drawing.Color.FromArgb(134, 150, 160)
        Me.lblTimeOmar.Location = New System.Drawing.Point(282, 8)
        Me.lblTimeOmar.Size = New System.Drawing.Size(60, 16)
        Me.lblTimeOmar.Text = "Yesterday"
        Me.lblTimeOmar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeOmar.Name = "lblTimeOmar"
        Me.rowOmar.Controls.Add(Me.avatarOmar)
        Me.rowOmar.Controls.Add(Me.lblNameOmar)
        Me.rowOmar.Controls.Add(Me.lblPreviewOmar)
        Me.rowOmar.Controls.Add(Me.lblTimeOmar)
        Me.sidebar.Controls.Add(Me.rowOmar)
        Me.rowMama.SuspendLayout()
        Me.rowMama.BorderRadius = 12
        Me.rowMama.BorderThickness = 0
        Me.rowMama.FillColor = System.Drawing.Color.FromArgb(17, 27, 33)
        Me.rowMama.HoverFillColor = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.rowMama.Location = New System.Drawing.Point(16, 378)
        Me.rowMama.Size = New System.Drawing.Size(348, 64)
        Me.rowMama.Name = "rowMama"
        Me.avatarMama.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.avatarMama.ForeColor = System.Drawing.Color.White
        Me.avatarMama.Location = New System.Drawing.Point(10, 9)
        Me.avatarMama.Size = New System.Drawing.Size(46, 46)
        Me.avatarMama.PlaceholderColor = System.Drawing.Color.FromArgb(28, 38, 44)
        Me.avatarMama.RingColor = System.Drawing.Color.FromArgb(0, 168, 132)
        Me.avatarMama.RingColor2 = System.Drawing.Color.FromArgb(37, 211, 102)
        Me.avatarMama.RingThickness = 2
        Me.avatarMama.Text = "M"
        Me.avatarMama.Name = "avatarMama"
        Me.lblNameMama.AutoSize = False
        Me.lblNameMama.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblNameMama.ForeColor = System.Drawing.Color.FromArgb(233, 237, 239)
        Me.lblNameMama.Location = New System.Drawing.Point(66, 8)
        Me.lblNameMama.Size = New System.Drawing.Size(210, 20)
        Me.lblNameMama.Text = "Mama ❤"
        Me.lblNameMama.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblNameMama.Name = "lblNameMama"
        Me.lblPreviewMama.AutoSize = False
        Me.lblPreviewMama.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblPreviewMama.ForeColor = System.Drawing.Color.FromArgb(134, 150, 160)
        Me.lblPreviewMama.Location = New System.Drawing.Point(66, 30)
        Me.lblPreviewMama.Size = New System.Drawing.Size(210, 18)
        Me.lblPreviewMama.Text = "Call me when you land"
        Me.lblPreviewMama.TextTrimming = System.Drawing.StringTrimming.EllipsisCharacter
        Me.lblPreviewMama.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblPreviewMama.Name = "lblPreviewMama"
        Me.lblTimeMama.AutoSize = False
        Me.lblTimeMama.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.lblTimeMama.ForeColor = System.Drawing.Color.FromArgb(134, 150, 160)
        Me.lblTimeMama.Location = New System.Drawing.Point(282, 8)
        Me.lblTimeMama.Size = New System.Drawing.Size(60, 16)
        Me.lblTimeMama.Text = "Yesterday"
        Me.lblTimeMama.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeMama.Name = "lblTimeMama"
        Me.rowMama.Controls.Add(Me.avatarMama)
        Me.rowMama.Controls.Add(Me.lblNameMama)
        Me.rowMama.Controls.Add(Me.lblPreviewMama)
        Me.rowMama.Controls.Add(Me.lblTimeMama)
        Me.badgeMama.AnchorControl = Me.avatarMama
        Me.badgeMama.Value = 1
        Me.badgeMama.RingColor = System.Drawing.Color.FromArgb(17, 27, 33)
        Me.badgeMama.Name = "badgeMama"
        Me.rowMama.Controls.Add(Me.badgeMama)
        Me.sidebar.Controls.Add(Me.rowMama)
        Me.rowDevSupport.SuspendLayout()
        Me.rowDevSupport.BorderRadius = 12
        Me.rowDevSupport.BorderThickness = 0
        Me.rowDevSupport.FillColor = System.Drawing.Color.FromArgb(17, 27, 33)
        Me.rowDevSupport.HoverFillColor = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.rowDevSupport.Location = New System.Drawing.Point(16, 448)
        Me.rowDevSupport.Size = New System.Drawing.Size(348, 64)
        Me.rowDevSupport.Name = "rowDevSupport"
        Me.avatarDevSupport.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.avatarDevSupport.ForeColor = System.Drawing.Color.White
        Me.avatarDevSupport.Location = New System.Drawing.Point(10, 9)
        Me.avatarDevSupport.Size = New System.Drawing.Size(46, 46)
        Me.avatarDevSupport.PlaceholderColor = System.Drawing.Color.FromArgb(28, 38, 44)
        Me.avatarDevSupport.RingColor = System.Drawing.Color.FromArgb(0, 105, 92)
        Me.avatarDevSupport.RingColor2 = System.Drawing.Color.FromArgb(29, 233, 182)
        Me.avatarDevSupport.RingThickness = 2
        Me.avatarDevSupport.Text = "DS"
        Me.avatarDevSupport.Name = "avatarDevSupport"
        Me.lblNameDevSupport.AutoSize = False
        Me.lblNameDevSupport.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblNameDevSupport.ForeColor = System.Drawing.Color.FromArgb(233, 237, 239)
        Me.lblNameDevSupport.Location = New System.Drawing.Point(66, 8)
        Me.lblNameDevSupport.Size = New System.Drawing.Size(210, 20)
        Me.lblNameDevSupport.Text = "Dev Support"
        Me.lblNameDevSupport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblNameDevSupport.Name = "lblNameDevSupport"
        Me.lblPreviewDevSupport.AutoSize = False
        Me.lblPreviewDevSupport.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblPreviewDevSupport.ForeColor = System.Drawing.Color.FromArgb(134, 150, 160)
        Me.lblPreviewDevSupport.Location = New System.Drawing.Point(66, 30)
        Me.lblPreviewDevSupport.Size = New System.Drawing.Size(210, 18)
        Me.lblPreviewDevSupport.Text = "Fixed in the new build"
        Me.lblPreviewDevSupport.TextTrimming = System.Drawing.StringTrimming.EllipsisCharacter
        Me.lblPreviewDevSupport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblPreviewDevSupport.Name = "lblPreviewDevSupport"
        Me.lblTimeDevSupport.AutoSize = False
        Me.lblTimeDevSupport.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.lblTimeDevSupport.ForeColor = System.Drawing.Color.FromArgb(134, 150, 160)
        Me.lblTimeDevSupport.Location = New System.Drawing.Point(282, 8)
        Me.lblTimeDevSupport.Size = New System.Drawing.Size(60, 16)
        Me.lblTimeDevSupport.Text = "Tuesday"
        Me.lblTimeDevSupport.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeDevSupport.Name = "lblTimeDevSupport"
        Me.rowDevSupport.Controls.Add(Me.avatarDevSupport)
        Me.rowDevSupport.Controls.Add(Me.lblNameDevSupport)
        Me.rowDevSupport.Controls.Add(Me.lblPreviewDevSupport)
        Me.rowDevSupport.Controls.Add(Me.lblTimeDevSupport)
        Me.sidebar.Controls.Add(Me.rowDevSupport)
        Me.rowNovaStudio.SuspendLayout()
        Me.rowNovaStudio.BorderRadius = 12
        Me.rowNovaStudio.BorderThickness = 0
        Me.rowNovaStudio.FillColor = System.Drawing.Color.FromArgb(17, 27, 33)
        Me.rowNovaStudio.HoverFillColor = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.rowNovaStudio.Location = New System.Drawing.Point(16, 518)
        Me.rowNovaStudio.Size = New System.Drawing.Size(348, 64)
        Me.rowNovaStudio.Name = "rowNovaStudio"
        Me.avatarNovaStudio.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.avatarNovaStudio.ForeColor = System.Drawing.Color.White
        Me.avatarNovaStudio.Location = New System.Drawing.Point(10, 9)
        Me.avatarNovaStudio.Size = New System.Drawing.Size(46, 46)
        Me.avatarNovaStudio.PlaceholderColor = System.Drawing.Color.FromArgb(28, 38, 44)
        Me.avatarNovaStudio.RingColor = System.Drawing.Color.FromArgb(38, 90, 83)
        Me.avatarNovaStudio.RingColor2 = System.Drawing.Color.FromArgb(42, 157, 143)
        Me.avatarNovaStudio.RingThickness = 2
        Me.avatarNovaStudio.Text = "NS"
        Me.avatarNovaStudio.Name = "avatarNovaStudio"
        Me.lblNameNovaStudio.AutoSize = False
        Me.lblNameNovaStudio.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblNameNovaStudio.ForeColor = System.Drawing.Color.FromArgb(233, 237, 239)
        Me.lblNameNovaStudio.Location = New System.Drawing.Point(66, 8)
        Me.lblNameNovaStudio.Size = New System.Drawing.Size(210, 20)
        Me.lblNameNovaStudio.Text = "Nova Studio"
        Me.lblNameNovaStudio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblNameNovaStudio.Name = "lblNameNovaStudio"
        Me.lblPreviewNovaStudio.AutoSize = False
        Me.lblPreviewNovaStudio.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblPreviewNovaStudio.ForeColor = System.Drawing.Color.FromArgb(134, 150, 160)
        Me.lblPreviewNovaStudio.Location = New System.Drawing.Point(66, 30)
        Me.lblPreviewNovaStudio.Size = New System.Drawing.Size(210, 18)
        Me.lblPreviewNovaStudio.Text = "Invoice #1045 - $3,200"
        Me.lblPreviewNovaStudio.TextTrimming = System.Drawing.StringTrimming.EllipsisCharacter
        Me.lblPreviewNovaStudio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblPreviewNovaStudio.Name = "lblPreviewNovaStudio"
        Me.lblTimeNovaStudio.AutoSize = False
        Me.lblTimeNovaStudio.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.lblTimeNovaStudio.ForeColor = System.Drawing.Color.FromArgb(134, 150, 160)
        Me.lblTimeNovaStudio.Location = New System.Drawing.Point(282, 8)
        Me.lblTimeNovaStudio.Size = New System.Drawing.Size(60, 16)
        Me.lblTimeNovaStudio.Text = "Monday"
        Me.lblTimeNovaStudio.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeNovaStudio.Name = "lblTimeNovaStudio"
        Me.rowNovaStudio.Controls.Add(Me.avatarNovaStudio)
        Me.rowNovaStudio.Controls.Add(Me.lblNameNovaStudio)
        Me.rowNovaStudio.Controls.Add(Me.lblPreviewNovaStudio)
        Me.rowNovaStudio.Controls.Add(Me.lblTimeNovaStudio)
        Me.sidebar.Controls.Add(Me.rowNovaStudio)
        Me.conversation.SuspendLayout()
        Me.conversation.BorderColor = System.Drawing.Color.FromArgb(38, 50, 56)
        Me.conversation.BorderRadius = 16
        Me.conversation.BorderThickness = 1
        Me.conversation.FillColor = System.Drawing.Color.FromArgb(17, 27, 33)
        Me.conversation.Location = New System.Drawing.Point(412, 12)
        Me.conversation.Size = New System.Drawing.Size(972, 780)
        Me.conversation.Name = "conversation"
        Me.convHeader.SuspendLayout()
        Me.convHeader.BorderRadius = 0
        Me.convHeader.BorderThickness = 0
        Me.convHeader.FillColor = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.convHeader.Location = New System.Drawing.Point(0, 0)
        Me.convHeader.Size = New System.Drawing.Size(972, 64)
        Me.convHeader.Name = "convHeader"
        Me.avatarActive.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.avatarActive.ForeColor = System.Drawing.Color.White
        Me.avatarActive.Location = New System.Drawing.Point(16, 12)
        Me.avatarActive.Size = New System.Drawing.Size(40, 40)
        Me.avatarActive.PlaceholderColor = System.Drawing.Color.FromArgb(28, 38, 44)
        Me.avatarActive.RingColor = System.Drawing.Color.FromArgb(0, 150, 136)
        Me.avatarActive.RingColor2 = System.Drawing.Color.FromArgb(100, 221, 193)
        Me.avatarActive.RingThickness = 2
        Me.avatarActive.BadgeVisible = True
        Me.avatarActive.BadgeColor = System.Drawing.Color.FromArgb(37, 211, 102)
        Me.avatarActive.BadgeBorderColor = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.avatarActive.BadgeBorderWidth = 2
        Me.avatarActive.BadgeSize = 14
        Me.avatarActive.BadgeCorner = monstermcGuiDll.BadgePosition.BottomRight
        Me.avatarActive.Text = "LH"
        Me.avatarActive.Name = "avatarActive"
        Me.lblActiveName.AutoSize = False
        Me.lblActiveName.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblActiveName.ForeColor = System.Drawing.Color.FromArgb(233, 237, 239)
        Me.lblActiveName.Location = New System.Drawing.Point(68, 8)
        Me.lblActiveName.Size = New System.Drawing.Size(220, 22)
        Me.lblActiveName.Text = "Layla Hammoud"
        Me.lblActiveName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblActiveName.Name = "lblActiveName"
        Me.pillOnline.AutoSize = False
        Me.pillOnline.BackGradientColor = System.Drawing.Color.FromArgb(16, 47, 45)
        Me.pillOnline.BorderRadius = 10
        Me.pillOnline.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.pillOnline.ForeColor = System.Drawing.Color.FromArgb(37, 211, 102)
        Me.pillOnline.Location = New System.Drawing.Point(68, 32)
        Me.pillOnline.Size = New System.Drawing.Size(56, 18)
        Me.pillOnline.Text = "Online"
        Me.pillOnline.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pillOnline.Name = "pillOnline"
        Me.btnSearchChat.Text = "🔍"
        Me.btnSearchChat.Size = New System.Drawing.Size(34, 34)
        Me.btnSearchChat.Location = New System.Drawing.Point(924, 15)
        Me.btnSearchChat.CornerRadius = 17
        Me.btnSearchChat.ColorNone = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.btnSearchChat.ColorHover = System.Drawing.Color.FromArgb(37, 211, 102)
        Me.btnSearchChat.ForeColor = System.Drawing.Color.FromArgb(233, 237, 239)
        Me.btnSearchChat.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnSearchChat.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.btnSearchChat.Name = "btnSearchChat"
        Me.btnCallVoice.Text = "📞"
        Me.btnCallVoice.Size = New System.Drawing.Size(34, 34)
        Me.btnCallVoice.Location = New System.Drawing.Point(882, 15)
        Me.btnCallVoice.CornerRadius = 17
        Me.btnCallVoice.ColorNone = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.btnCallVoice.ColorHover = System.Drawing.Color.FromArgb(37, 211, 102)
        Me.btnCallVoice.ForeColor = System.Drawing.Color.FromArgb(233, 237, 239)
        Me.btnCallVoice.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnCallVoice.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.btnCallVoice.Name = "btnCallVoice"
        Me.btnCallVideo.Text = "🎥"
        Me.btnCallVideo.Size = New System.Drawing.Size(34, 34)
        Me.btnCallVideo.Location = New System.Drawing.Point(840, 15)
        Me.btnCallVideo.CornerRadius = 17
        Me.btnCallVideo.ColorNone = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.btnCallVideo.ColorHover = System.Drawing.Color.FromArgb(37, 211, 102)
        Me.btnCallVideo.ForeColor = System.Drawing.Color.FromArgb(233, 237, 239)
        Me.btnCallVideo.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnCallVideo.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.btnCallVideo.Name = "btnCallVideo"
        Me.convHeader.Controls.Add(Me.avatarActive)
        Me.convHeader.Controls.Add(Me.lblActiveName)
        Me.convHeader.Controls.Add(Me.pillOnline)
        Me.convHeader.Controls.Add(Me.btnCallVideo)
        Me.convHeader.Controls.Add(Me.btnCallVoice)
        Me.convHeader.Controls.Add(Me.btnSearchChat)
        Me.sepHeader.LineColor = System.Drawing.Color.FromArgb(38, 50, 56)
        Me.sepHeader.Location = New System.Drawing.Point(16, 64)
        Me.sepHeader.Size = New System.Drawing.Size(940, 8)
        Me.sepHeader.Name = "sepHeader"
        Me.bubbleb1.SuspendLayout()
        Me.bubbleb1.BorderRadius = 12
        Me.bubbleb1.BorderThickness = 0
        Me.bubbleb1.FillColor = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.bubbleb1.Elevation = 1
        Me.bubbleb1.ShowShadow = True
        Me.bubbleb1.ShadowSize = 4
        Me.bubbleb1.Location = New System.Drawing.Point(16, 92)
        Me.bubbleb1.Size = New System.Drawing.Size(260, 50)
        Me.bubbleb1.Name = "bubbleb1"
        Me.lblTextb1.AutoSize = False
        Me.lblTextb1.Text = "Hey! Shu akhbarak? 👋"
        Me.lblTextb1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTextb1.ForeColor = System.Drawing.Color.FromArgb(233, 237, 239)
        Me.lblTextb1.Size = New System.Drawing.Size(240, 26)
        Me.lblTextb1.Location = New System.Drawing.Point(10, 8)
        Me.lblTextb1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblTextb1.Name = "lblTextb1"
        Me.lblTimeb1.AutoSize = False
        Me.lblTimeb1.Text = "9:30 AM"
        Me.lblTimeb1.Font = New System.Drawing.Font("Segoe UI", 7.0!)
        Me.lblTimeb1.ForeColor = System.Drawing.Color.FromArgb(134, 150, 160)
        Me.lblTimeb1.Size = New System.Drawing.Size(240, 14)
        Me.lblTimeb1.Location = New System.Drawing.Point(10, 32)
        Me.lblTimeb1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeb1.Name = "lblTimeb1"
        Me.bubbleb1.Controls.Add(Me.lblTextb1)
        Me.bubbleb1.Controls.Add(Me.lblTimeb1)
        Me.conversation.Controls.Add(Me.bubbleb1)
        Me.bubbleb2.SuspendLayout()
        Me.bubbleb2.BorderRadius = 12
        Me.bubbleb2.BorderThickness = 0
        Me.bubbleb2.FillColor = System.Drawing.Color.FromArgb(0, 92, 75)
        Me.bubbleb2.Elevation = 1
        Me.bubbleb2.ShowShadow = True
        Me.bubbleb2.ShadowSize = 4
        Me.bubbleb2.Location = New System.Drawing.Point(726, 154)
        Me.bubbleb2.Size = New System.Drawing.Size(230, 46)
        Me.bubbleb2.Name = "bubbleb2"
        Me.lblTextb2.AutoSize = False
        Me.lblTextb2.Text = "Mnih hamdellah, ente?"
        Me.lblTextb2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTextb2.ForeColor = System.Drawing.Color.FromArgb(233, 237, 239)
        Me.lblTextb2.Size = New System.Drawing.Size(210, 22)
        Me.lblTextb2.Location = New System.Drawing.Point(10, 8)
        Me.lblTextb2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblTextb2.Name = "lblTextb2"
        Me.lblTimeb2.AutoSize = False
        Me.lblTimeb2.Text = "9:31 AM  ✓✓"
        Me.lblTimeb2.Font = New System.Drawing.Font("Segoe UI", 7.0!)
        Me.lblTimeb2.ForeColor = System.Drawing.Color.FromArgb(83, 189, 235)
        Me.lblTimeb2.Size = New System.Drawing.Size(210, 14)
        Me.lblTimeb2.Location = New System.Drawing.Point(10, 28)
        Me.lblTimeb2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeb2.Name = "lblTimeb2"
        Me.bubbleb2.Controls.Add(Me.lblTextb2)
        Me.bubbleb2.Controls.Add(Me.lblTimeb2)
        Me.conversation.Controls.Add(Me.bubbleb2)
        Me.bubbleb3.SuspendLayout()
        Me.bubbleb3.BorderRadius = 12
        Me.bubbleb3.BorderThickness = 0
        Me.bubbleb3.FillColor = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.bubbleb3.Elevation = 1
        Me.bubbleb3.ShowShadow = True
        Me.bubbleb3.ShadowSize = 4
        Me.bubbleb3.Location = New System.Drawing.Point(16, 216)
        Me.bubbleb3.Size = New System.Drawing.Size(300, 50)
        Me.bubbleb3.Name = "bubbleb3"
        Me.lblTextb3.AutoSize = False
        Me.lblTextb3.Text = "Tamam! Shayef el design el jdeed?"
        Me.lblTextb3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTextb3.ForeColor = System.Drawing.Color.FromArgb(233, 237, 239)
        Me.lblTextb3.Size = New System.Drawing.Size(280, 26)
        Me.lblTextb3.Location = New System.Drawing.Point(10, 8)
        Me.lblTextb3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblTextb3.Name = "lblTextb3"
        Me.lblTimeb3.AutoSize = False
        Me.lblTimeb3.Text = "9:35 AM"
        Me.lblTimeb3.Font = New System.Drawing.Font("Segoe UI", 7.0!)
        Me.lblTimeb3.ForeColor = System.Drawing.Color.FromArgb(134, 150, 160)
        Me.lblTimeb3.Size = New System.Drawing.Size(280, 14)
        Me.lblTimeb3.Location = New System.Drawing.Point(10, 32)
        Me.lblTimeb3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeb3.Name = "lblTimeb3"
        Me.bubbleb3.Controls.Add(Me.lblTextb3)
        Me.bubbleb3.Controls.Add(Me.lblTimeb3)
        Me.conversation.Controls.Add(Me.bubbleb3)
        Me.bubbleb4.SuspendLayout()
        Me.bubbleb4.BorderRadius = 12
        Me.bubbleb4.BorderThickness = 0
        Me.bubbleb4.FillColor = System.Drawing.Color.FromArgb(0, 92, 75)
        Me.bubbleb4.Elevation = 1
        Me.bubbleb4.ShowShadow = True
        Me.bubbleb4.ShadowSize = 4
        Me.bubbleb4.Location = New System.Drawing.Point(726, 278)
        Me.bubbleb4.Size = New System.Drawing.Size(230, 46)
        Me.bubbleb4.Name = "bubbleb4"
        Me.lblTextb4.AutoSize = False
        Me.lblTextb4.Text = "Ah shayfo, mumtaz! 🔥"
        Me.lblTextb4.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTextb4.ForeColor = System.Drawing.Color.FromArgb(233, 237, 239)
        Me.lblTextb4.Size = New System.Drawing.Size(210, 22)
        Me.lblTextb4.Location = New System.Drawing.Point(10, 8)
        Me.lblTextb4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblTextb4.Name = "lblTextb4"
        Me.lblTimeb4.AutoSize = False
        Me.lblTimeb4.Text = "9:36 AM  ✓✓"
        Me.lblTimeb4.Font = New System.Drawing.Font("Segoe UI", 7.0!)
        Me.lblTimeb4.ForeColor = System.Drawing.Color.FromArgb(83, 189, 235)
        Me.lblTimeb4.Size = New System.Drawing.Size(210, 14)
        Me.lblTimeb4.Location = New System.Drawing.Point(10, 28)
        Me.lblTimeb4.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeb4.Name = "lblTimeb4"
        Me.bubbleb4.Controls.Add(Me.lblTextb4)
        Me.bubbleb4.Controls.Add(Me.lblTimeb4)
        Me.conversation.Controls.Add(Me.bubbleb4)
        Me.bubbleb5.SuspendLayout()
        Me.bubbleb5.BorderRadius = 12
        Me.bubbleb5.BorderThickness = 0
        Me.bubbleb5.FillColor = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.bubbleb5.Elevation = 1
        Me.bubbleb5.ShowShadow = True
        Me.bubbleb5.ShadowSize = 4
        Me.bubbleb5.Location = New System.Drawing.Point(16, 340)
        Me.bubbleb5.Size = New System.Drawing.Size(210, 50)
        Me.bubbleb5.Name = "bubbleb5"
        Me.lblTextb5.Visible = False
        Me.lblTextb5.Name = "lblTextb5"
        Me.btnPlayVoice.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnPlayVoice.ForeColor = System.Drawing.Color.White
        Me.btnPlayVoice.Location = New System.Drawing.Point(10, 9)
        Me.btnPlayVoice.Size = New System.Drawing.Size(32, 32)
        Me.btnPlayVoice.PlaceholderColor = System.Drawing.Color.FromArgb(0, 168, 132)
        Me.btnPlayVoice.RingColor = System.Drawing.Color.FromArgb(0, 168, 132)
        Me.btnPlayVoice.RingColor2 = System.Drawing.Color.FromArgb(37, 211, 102)
        Me.btnPlayVoice.RingThickness = 2
        Me.btnPlayVoice.Text = ChrW(9654)
        Me.btnPlayVoice.Name = "btnPlayVoice"
        Me.barVoice.Value = 38
        Me.barVoice.Minimum = 0
        Me.barVoice.Maximum = 100
        Me.barVoice.BorderRadius = 3
        Me.barVoice.BarColor = System.Drawing.Color.FromArgb(37, 211, 102)
        Me.barVoice.TrackColor = System.Drawing.Color.FromArgb(50, 66, 75)
        Me.barVoice.Location = New System.Drawing.Point(52, 14)
        Me.barVoice.Size = New System.Drawing.Size(140, 6)
        Me.barVoice.Name = "barVoice"
        Me.lblVoiceDur.AutoSize = False
        Me.lblVoiceDur.Text = "0:14"
        Me.lblVoiceDur.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.lblVoiceDur.ForeColor = System.Drawing.Color.FromArgb(134, 150, 160)
        Me.lblVoiceDur.Size = New System.Drawing.Size(50, 16)
        Me.lblVoiceDur.Location = New System.Drawing.Point(52, 24)
        Me.lblVoiceDur.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblVoiceDur.Name = "lblVoiceDur"
        Me.lblTimeb5.AutoSize = False
        Me.lblTimeb5.Text = "9:41 AM"
        Me.lblTimeb5.Font = New System.Drawing.Font("Segoe UI", 7.0!)
        Me.lblTimeb5.ForeColor = System.Drawing.Color.FromArgb(134, 150, 160)
        Me.lblTimeb5.Size = New System.Drawing.Size(240, 14)
        Me.lblTimeb5.Location = New System.Drawing.Point(150, 32)
        Me.lblTimeb5.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeb5.Name = "lblTimeb5"
        Me.bubbleb5.Controls.Add(Me.lblTextb5)
        Me.bubbleb5.Controls.Add(Me.btnPlayVoice)
        Me.bubbleb5.Controls.Add(Me.barVoice)
        Me.bubbleb5.Controls.Add(Me.lblVoiceDur)
        Me.bubbleb5.Controls.Add(Me.lblTimeb5)
        Me.conversation.Controls.Add(Me.bubbleb5)
        Me.bubbleb6.SuspendLayout()
        Me.bubbleb6.BorderRadius = 12
        Me.bubbleb6.BorderThickness = 0
        Me.bubbleb6.FillColor = System.Drawing.Color.FromArgb(0, 92, 75)
        Me.bubbleb6.Elevation = 1
        Me.bubbleb6.ShowShadow = True
        Me.bubbleb6.ShadowSize = 4
        Me.bubbleb6.Location = New System.Drawing.Point(596, 402)
        Me.bubbleb6.Size = New System.Drawing.Size(360, 64)
        Me.bubbleb6.Name = "bubbleb6"
        Me.lblTextb6.AutoSize = False
        Me.lblTextb6.Text = "Keef badi nehki 3 features jdeeda ma3ak"
        Me.lblTextb6.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTextb6.ForeColor = System.Drawing.Color.FromArgb(233, 237, 239)
        Me.lblTextb6.Size = New System.Drawing.Size(340, 40)
        Me.lblTextb6.Location = New System.Drawing.Point(10, 8)
        Me.lblTextb6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblTextb6.Name = "lblTextb6"
        Me.lblTimeb6.AutoSize = False
        Me.lblTimeb6.Text = "9:42 AM  ✓✓"
        Me.lblTimeb6.Font = New System.Drawing.Font("Segoe UI", 7.0!)
        Me.lblTimeb6.ForeColor = System.Drawing.Color.FromArgb(83, 189, 235)
        Me.lblTimeb6.Size = New System.Drawing.Size(340, 14)
        Me.lblTimeb6.Location = New System.Drawing.Point(10, 46)
        Me.lblTimeb6.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTimeb6.Name = "lblTimeb6"
        Me.bubbleb6.Controls.Add(Me.lblTextb6)
        Me.bubbleb6.Controls.Add(Me.lblTimeb6)
        Me.conversation.Controls.Add(Me.bubbleb6)
        Me.convInputBar.SuspendLayout()
        Me.convInputBar.BorderRadius = 0
        Me.convInputBar.BorderThickness = 0
        Me.convInputBar.FillColor = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.convInputBar.Location = New System.Drawing.Point(0, 716)
        Me.convInputBar.Size = New System.Drawing.Size(972, 64)
        Me.convInputBar.Name = "convInputBar"
        Me.btnEmoji.Text = "😊"
        Me.btnEmoji.Size = New System.Drawing.Size(34, 34)
        Me.btnEmoji.Location = New System.Drawing.Point(12, 15)
        Me.btnEmoji.CornerRadius = 17
        Me.btnEmoji.ColorNone = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.btnEmoji.ColorHover = System.Drawing.Color.FromArgb(37, 211, 102)
        Me.btnEmoji.ForeColor = System.Drawing.Color.FromArgb(233, 237, 239)
        Me.btnEmoji.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnEmoji.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.btnEmoji.Name = "btnEmoji"
        Me.btnAttach.Text = "📎"
        Me.btnAttach.Size = New System.Drawing.Size(34, 34)
        Me.btnAttach.Location = New System.Drawing.Point(50, 15)
        Me.btnAttach.CornerRadius = 17
        Me.btnAttach.ColorNone = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.btnAttach.ColorHover = System.Drawing.Color.FromArgb(37, 211, 102)
        Me.btnAttach.ForeColor = System.Drawing.Color.FromArgb(233, 237, 239)
        Me.btnAttach.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnAttach.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.btnAttach.Name = "btnAttach"
        Me.txtMessage.CornerRadius = 20
        Me.txtMessage.FillColor = System.Drawing.Color.FromArgb(32, 44, 51)
        Me.txtMessage.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtMessage.LeftIcon = monstermcGuiDll.MTextIcon.Edit
        Me.txtMessage.Location = New System.Drawing.Point(94, 12)
        Me.txtMessage.Size = New System.Drawing.Size(814, 40)
        Me.txtMessage.PlaceholderText = "Type a message"
        Me.txtMessage.Preset = monstermcGuiDll.MTextBoxPreset.Dark
        Me.txtMessage.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtMessage.Name = "txtMessage"
        Me.btnSend.BorderRadius = 20
        Me.btnSend.FillColor = System.Drawing.Color.FromArgb(0, 168, 132)
        Me.btnSend.FillColor2 = System.Drawing.Color.FromArgb(37, 211, 102)
        Me.btnSend.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnSend.ForeColor = System.Drawing.Color.White
        Me.btnSend.HoverColor = System.Drawing.Color.FromArgb(10, 188, 150)
        Me.btnSend.HoverColor2 = System.Drawing.Color.FromArgb(60, 225, 120)
        Me.btnSend.Location = New System.Drawing.Point(916, 12)
        Me.btnSend.Size = New System.Drawing.Size(40, 40)
        Me.btnSend.Text = "➤"
        Me.btnSend.Name = "btnSend"
        Me.convInputBar.Controls.Add(Me.btnEmoji)
        Me.convInputBar.Controls.Add(Me.btnAttach)
        Me.convInputBar.Controls.Add(Me.txtMessage)
        Me.convInputBar.Controls.Add(Me.btnSend)
        Me.conversation.Controls.Add(Me.convInputBar)
        Me.conversation.Controls.Add(Me.convHeader)
        Me.conversation.Controls.Add(Me.sepHeader)
        Me.pnlRoot.Controls.Add(Me.sidebar)
        Me.pnlRoot.Controls.Add(Me.conversation)
        Me.bg.Controls.Add(Me.pnlRoot)
        Me.Controls.Add(Me.bg)
        Me.shadow.Target = Me
        Me.shadow.Preset = monstermcGuiDll.MShadowPreset.Floating
        Me.shadow.CornerRadius = 16
        Me.shadow.ShadowSize = 24
        Me.resizer.Form = Me
        Me.resizer.AllowResize = True
        Me.resizer.CornerRadius = 16
        Me.resizer.MoveControl = Me.header
        Me.resizer.DoubleClickToMaximize = False
        Me.resizer.ShowBorder = False
        Me.dragger.TargetControl = Me.header
        Me.dragger.DragMode = monstermcGuiDll.MDragMode.Form
        Me.closer.TargetForm = Me
        Me.closer.Style = monstermcGuiDll.MCloseStyle.Fade
        Me.closer.Duration = 260
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(8, 12, 14)
        Me.ClientSize = New System.Drawing.Size(1400, 860)
        Me.Controls.Add(Me.bg)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormChatMessenger"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Messages"
        Me.rowLayla.ResumeLayout(False)
        Me.rowMarketing.ResumeLayout(False)
        Me.rowOmar.ResumeLayout(False)
        Me.rowMama.ResumeLayout(False)
        Me.rowDevSupport.ResumeLayout(False)
        Me.rowNovaStudio.ResumeLayout(False)
        Me.sidebar.ResumeLayout(False)
        Me.convHeader.ResumeLayout(False)
        Me.bubbleb1.ResumeLayout(False)
        Me.bubbleb2.ResumeLayout(False)
        Me.bubbleb3.ResumeLayout(False)
        Me.bubbleb4.ResumeLayout(False)
        Me.bubbleb5.ResumeLayout(False)
        Me.bubbleb6.ResumeLayout(False)
        Me.convInputBar.ResumeLayout(False)
        Me.conversation.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.header.ResumeLayout(False)
        Me.bg.ResumeLayout(False)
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