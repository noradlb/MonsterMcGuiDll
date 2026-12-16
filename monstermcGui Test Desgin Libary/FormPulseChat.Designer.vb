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
        Me.bg.Controls.Add(Me.header)
        Me.bg.Controls.Add(Me.pnlRoot)
        Me.bg.BorderRadius = 0
        Me.bg.Dock = System.Windows.Forms.DockStyle.Fill
        Me.bg.EndColor = System.Drawing.Color.FromArgb(20, 16, 42)
        Me.bg.GradientAngle = 135.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Size = New System.Drawing.Size(1280, 800)
        Me.bg.StartColor = System.Drawing.Color.FromArgb(12, 14, 30)
        Me.bg.TabIndex = 0
        '
        'header
        '
        Me.header.Controls.Add(Me.lblBrand)
        Me.header.Controls.Add(Me.lblBrandSub)
        Me.header.Controls.Add(Me.avBrand)
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.BorderRadius = 0
        Me.header.BorderThickness = 0
        Me.header.Elevation = 2
        Me.header.FillColor = System.Drawing.Color.FromArgb(17, 19, 38)
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.ShadowSize = 8
        Me.header.ShowShadow = True
        Me.header.Size = New System.Drawing.Size(1280, 56)
        Me.header.TabIndex = 0
        '
        'lblBrand
        '
        Me.lblBrand.AutoSize = False
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblBrand.Location = New System.Drawing.Point(84, 10)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Size = New System.Drawing.Size(64, 36)
        Me.lblBrand.TabIndex = 0
        Me.lblBrand.Text = "Pulse"
        Me.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblBrandSub
        '
        Me.lblBrandSub.AutoSize = False
        Me.lblBrandSub.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(140, 150, 185)
        Me.lblBrandSub.Location = New System.Drawing.Point(150, 10)
        Me.lblBrandSub.Name = "lblBrandSub"
        Me.lblBrandSub.Size = New System.Drawing.Size(200, 36)
        Me.lblBrandSub.TabIndex = 1
        Me.lblBrandSub.Text = "team messenger"
        Me.lblBrandSub.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'avBrand
        '
        Me.avBrand.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.avBrand.ForeColor = System.Drawing.Color.White
        Me.avBrand.Location = New System.Drawing.Point(22, 6)
        Me.avBrand.Name = "avBrand"
        Me.avBrand.PlaceholderColor = System.Drawing.Color.FromArgb(38, 42, 74)
        Me.avBrand.RingColor = System.Drawing.Color.FromArgb(16, 185, 129)
        Me.avBrand.RingColor2 = System.Drawing.Color.FromArgb(6, 182, 212)
        Me.avBrand.RingThickness = 2
        Me.avBrand.Size = New System.Drawing.Size(44, 44)
        Me.avBrand.TabIndex = 2
        Me.avBrand.Text = "P"
        '
        'ctlBox
        '
        Me.ctlBox.BoxStyle = monstermcGuiDll.MControlBoxStyle.Circles
        Me.ctlBox.Location = New System.Drawing.Point(1130, 8)
        Me.ctlBox.Name = "ctlBox"
        Me.ctlBox.ShowMaximize = False
        Me.ctlBox.Size = New System.Drawing.Size(140, 40)
        Me.ctlBox.TabIndex = 3
        '
        'pnlRoot
        '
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
        Me.pnlRoot.BorderRadius = 0
        Me.pnlRoot.FillColor = System.Drawing.Color.Transparent
        Me.pnlRoot.Location = New System.Drawing.Point(0, 56)
        Me.pnlRoot.Name = "pnlRoot"
        Me.pnlRoot.Size = New System.Drawing.Size(1280, 744)
        Me.pnlRoot.TabIndex = 1
        '
        'rail
        '
        Me.rail.Controls.Add(Me.nav0)
        Me.rail.Controls.Add(Me.nav1)
        Me.rail.Controls.Add(Me.nav2)
        Me.rail.Controls.Add(Me.nav3)
        Me.rail.Controls.Add(Me.nav4)
        Me.rail.Controls.Add(Me.navMe)
        Me.rail.BorderRadius = 0
        Me.rail.BorderThickness = 0
        Me.rail.FillColor = System.Drawing.Color.FromArgb(17, 19, 38)
        Me.rail.Location = New System.Drawing.Point(0, 0)
        Me.rail.Name = "rail"
        Me.rail.Size = New System.Drawing.Size(72, 744)
        Me.rail.TabIndex = 0
        '
        'nav0
        '
        Me.nav0.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.nav0.ForeColor = System.Drawing.Color.White
        Me.nav0.Location = New System.Drawing.Point(14, 20)
        Me.nav0.Name = "nav0"
        Me.nav0.PlaceholderColor = System.Drawing.Color.FromArgb(38, 42, 74)
        Me.nav0.RingColor = System.Drawing.Color.FromArgb(16, 185, 129)
        Me.nav0.RingColor2 = System.Drawing.Color.FromArgb(6, 182, 212)
        Me.nav0.RingThickness = 2
        Me.nav0.Size = New System.Drawing.Size(44, 44)
        Me.nav0.TabIndex = 0
        Me.nav0.Text = "Chat"
        '
        'nav1
        '
        Me.nav1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.nav1.ForeColor = System.Drawing.Color.White
        Me.nav1.Location = New System.Drawing.Point(14, 82)
        Me.nav1.Name = "nav1"
        Me.nav1.PlaceholderColor = System.Drawing.Color.FromArgb(38, 42, 74)
        Me.nav1.RingColor = System.Drawing.Color.FromArgb(60, 66, 104)
        Me.nav1.RingColor2 = System.Drawing.Color.FromArgb(60, 66, 104)
        Me.nav1.RingThickness = 2
        Me.nav1.Size = New System.Drawing.Size(44, 44)
        Me.nav1.TabIndex = 1
        Me.nav1.Text = "Call"
        '
        'nav2
        '
        Me.nav2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.nav2.ForeColor = System.Drawing.Color.White
        Me.nav2.Location = New System.Drawing.Point(14, 144)
        Me.nav2.Name = "nav2"
        Me.nav2.PlaceholderColor = System.Drawing.Color.FromArgb(38, 42, 74)
        Me.nav2.RingColor = System.Drawing.Color.FromArgb(60, 66, 104)
        Me.nav2.RingColor2 = System.Drawing.Color.FromArgb(60, 66, 104)
        Me.nav2.RingThickness = 2
        Me.nav2.Size = New System.Drawing.Size(44, 44)
        Me.nav2.TabIndex = 2
        Me.nav2.Text = "Team"
        '
        'nav3
        '
        Me.nav3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.nav3.ForeColor = System.Drawing.Color.White
        Me.nav3.Location = New System.Drawing.Point(14, 206)
        Me.nav3.Name = "nav3"
        Me.nav3.PlaceholderColor = System.Drawing.Color.FromArgb(38, 42, 74)
        Me.nav3.RingColor = System.Drawing.Color.FromArgb(60, 66, 104)
        Me.nav3.RingColor2 = System.Drawing.Color.FromArgb(60, 66, 104)
        Me.nav3.RingThickness = 2
        Me.nav3.Size = New System.Drawing.Size(44, 44)
        Me.nav3.TabIndex = 3
        Me.nav3.Text = "File"
        '
        'nav4
        '
        Me.nav4.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.nav4.ForeColor = System.Drawing.Color.White
        Me.nav4.Location = New System.Drawing.Point(14, 268)
        Me.nav4.Name = "nav4"
        Me.nav4.PlaceholderColor = System.Drawing.Color.FromArgb(38, 42, 74)
        Me.nav4.RingColor = System.Drawing.Color.FromArgb(60, 66, 104)
        Me.nav4.RingColor2 = System.Drawing.Color.FromArgb(60, 66, 104)
        Me.nav4.RingThickness = 2
        Me.nav4.Size = New System.Drawing.Size(44, 44)
        Me.nav4.TabIndex = 4
        Me.nav4.Text = "Sett"
        '
        'navMe
        '
        Me.navMe.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.navMe.ForeColor = System.Drawing.Color.White
        Me.navMe.Location = New System.Drawing.Point(14, 674)
        Me.navMe.Name = "navMe"
        Me.navMe.PlaceholderColor = System.Drawing.Color.FromArgb(38, 42, 74)
        Me.navMe.RingColor = System.Drawing.Color.FromArgb(255, 170, 70)
        Me.navMe.RingColor2 = System.Drawing.Color.FromArgb(255, 90, 140)
        Me.navMe.RingThickness = 2
        Me.navMe.Size = New System.Drawing.Size(44, 44)
        Me.navMe.TabIndex = 5
        Me.navMe.Text = "AM"
        '
        'convs
        '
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
        Me.convs.BorderRadius = 0
        Me.convs.BorderThickness = 0
        Me.convs.FillColor = System.Drawing.Color.FromArgb(20, 23, 44)
        Me.convs.Location = New System.Drawing.Point(72, 0)
        Me.convs.Name = "convs"
        Me.convs.Size = New System.Drawing.Size(300, 744)
        Me.convs.TabIndex = 1
        '
        'lblChats
        '
        Me.lblChats.AutoSize = False
        Me.lblChats.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblChats.ForeColor = System.Drawing.Color.FromArgb(236, 240, 252)
        Me.lblChats.Location = New System.Drawing.Point(18, 14)
        Me.lblChats.Name = "lblChats"
        Me.lblChats.Size = New System.Drawing.Size(200, 32)
        Me.lblChats.TabIndex = 0
        Me.lblChats.Text = "Messages"
        Me.lblChats.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtSearch
        '
        Me.txtSearch.CornerRadius = 12
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtSearch.LeftIcon = monstermcGuiDll.MTextIcon.Search
        Me.txtSearch.Location = New System.Drawing.Point(16, 54)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.PlaceholderText = "Search conversations"
        Me.txtSearch.Preset = monstermcGuiDll.MTextBoxPreset.Dark
        Me.txtSearch.ShowClearButton = True
        Me.txtSearch.Size = New System.Drawing.Size(268, 40)
        Me.txtSearch.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtSearch.TabIndex = 1
        '
        'chipF0
        '
        Me.chipF0.BorderRadius = 15
        Me.chipF0.Checkable = True
        Me.chipF0.FillColor = System.Drawing.Color.FromArgb(36, 40, 72)
        Me.chipF0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chipF0.ForeColor = System.Drawing.Color.White
        Me.chipF0.HoverColor = System.Drawing.Color.FromArgb(50, 56, 98)
        Me.chipF0.Location = New System.Drawing.Point(16, 104)
        Me.chipF0.Name = "chipF0"
        Me.chipF0.PressedColor = System.Drawing.Color.FromArgb(28, 32, 60)
        Me.chipF0.Selected = True
        Me.chipF0.SelectedFillColor = System.Drawing.Color.FromArgb(16, 185, 129)
        Me.chipF0.SelectedTextColor = System.Drawing.Color.White
        Me.chipF0.Size = New System.Drawing.Size(80, 30)
        Me.chipF0.TabIndex = 2
        Me.chipF0.Text = "All"
        '
        'chipF1
        '
        Me.chipF1.BorderRadius = 15
        Me.chipF1.Checkable = True
        Me.chipF1.FillColor = System.Drawing.Color.FromArgb(36, 40, 72)
        Me.chipF1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chipF1.ForeColor = System.Drawing.Color.White
        Me.chipF1.HoverColor = System.Drawing.Color.FromArgb(50, 56, 98)
        Me.chipF1.Location = New System.Drawing.Point(104, 104)
        Me.chipF1.Name = "chipF1"
        Me.chipF1.PressedColor = System.Drawing.Color.FromArgb(28, 32, 60)
        Me.chipF1.Selected = False
        Me.chipF1.SelectedFillColor = System.Drawing.Color.FromArgb(16, 185, 129)
        Me.chipF1.SelectedTextColor = System.Drawing.Color.White
        Me.chipF1.Size = New System.Drawing.Size(80, 30)
        Me.chipF1.TabIndex = 3
        Me.chipF1.Text = "Unread"
        '
        'chipF2
        '
        Me.chipF2.BorderRadius = 15
        Me.chipF2.Checkable = True
        Me.chipF2.FillColor = System.Drawing.Color.FromArgb(36, 40, 72)
        Me.chipF2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chipF2.ForeColor = System.Drawing.Color.White
        Me.chipF2.HoverColor = System.Drawing.Color.FromArgb(50, 56, 98)
        Me.chipF2.Location = New System.Drawing.Point(192, 104)
        Me.chipF2.Name = "chipF2"
        Me.chipF2.PressedColor = System.Drawing.Color.FromArgb(28, 32, 60)
        Me.chipF2.Selected = False
        Me.chipF2.SelectedFillColor = System.Drawing.Color.FromArgb(16, 185, 129)
        Me.chipF2.SelectedTextColor = System.Drawing.Color.White
        Me.chipF2.Size = New System.Drawing.Size(80, 30)
        Me.chipF2.TabIndex = 4
        Me.chipF2.Text = "Groups"
        '
        'row0
        '
        Me.row0.Controls.Add(Me.av0)
        Me.row0.Controls.Add(Me.nm0)
        Me.row0.Controls.Add(Me.pv0)
        Me.row0.Controls.Add(Me.tm0)
        Me.row0.Controls.Add(Me.bd0)
        Me.row0.BorderRadius = 14
        Me.row0.BorderThickness = 0
        Me.row0.FillColor = System.Drawing.Color.FromArgb(40, 46, 84)
        Me.row0.FillGradientColor = System.Drawing.Color.FromArgb(36, 60, 84)
        Me.row0.GradientAngle = 30.0!
        Me.row0.Location = New System.Drawing.Point(10, 148)
        Me.row0.Name = "row0"
        Me.row0.Size = New System.Drawing.Size(280, 70)
        Me.row0.TabIndex = 5
        '
        'av0
        '
        Me.av0.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.av0.ForeColor = System.Drawing.Color.White
        Me.av0.Location = New System.Drawing.Point(12, 13)
        Me.av0.Name = "av0"
        Me.av0.PlaceholderColor = System.Drawing.Color.FromArgb(38, 42, 74)
        Me.av0.RingColor = System.Drawing.Color.FromArgb(255, 170, 70)
        Me.av0.RingColor2 = System.Drawing.Color.FromArgb(255, 90, 140)
        Me.av0.RingThickness = 2
        Me.av0.Size = New System.Drawing.Size(44, 44)
        Me.av0.TabIndex = 0
        Me.av0.Text = "LH"
        '
        'nm0
        '
        Me.nm0.AutoSize = False
        Me.nm0.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm0.ForeColor = System.Drawing.Color.FromArgb(236, 240, 252)
        Me.nm0.Location = New System.Drawing.Point(66, 10)
        Me.nm0.Name = "nm0"
        Me.nm0.Size = New System.Drawing.Size(150, 24)
        Me.nm0.TabIndex = 1
        Me.nm0.Text = "Layla Haddad"
        Me.nm0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pv0
        '
        Me.pv0.AutoSize = False
        Me.pv0.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pv0.ForeColor = System.Drawing.Color.FromArgb(140, 150, 185)
        Me.pv0.Location = New System.Drawing.Point(66, 36)
        Me.pv0.Name = "pv0"
        Me.pv0.Size = New System.Drawing.Size(170, 22)
        Me.pv0.TabIndex = 2
        Me.pv0.Text = "Sounds good, see you at 5"
        Me.pv0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tm0
        '
        Me.tm0.AutoSize = False
        Me.tm0.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.tm0.ForeColor = System.Drawing.Color.FromArgb(140, 150, 185)
        Me.tm0.Location = New System.Drawing.Point(206, 10)
        Me.tm0.Name = "tm0"
        Me.tm0.Size = New System.Drawing.Size(66, 20)
        Me.tm0.TabIndex = 3
        Me.tm0.Text = "09:41"
        Me.tm0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'bd0
        '
        Me.bd0.AutoSize = False
        Me.bd0.BackGradientColor = System.Drawing.Color.FromArgb(6, 182, 212)
        Me.bd0.BorderRadius = 10
        Me.bd0.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.bd0.ForeColor = System.Drawing.Color.White
        Me.bd0.Location = New System.Drawing.Point(242, 38)
        Me.bd0.Name = "bd0"
        Me.bd0.Size = New System.Drawing.Size(26, 20)
        Me.bd0.TabIndex = 4
        Me.bd0.Text = "3"
        Me.bd0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'row1
        '
        Me.row1.Controls.Add(Me.av1)
        Me.row1.Controls.Add(Me.nm1)
        Me.row1.Controls.Add(Me.pv1)
        Me.row1.Controls.Add(Me.tm1)
        Me.row1.BorderRadius = 14
        Me.row1.BorderThickness = 0
        Me.row1.FillColor = System.Drawing.Color.FromArgb(20, 23, 44)
        Me.row1.HoverFillColor = System.Drawing.Color.FromArgb(30, 34, 62)
        Me.row1.Location = New System.Drawing.Point(10, 226)
        Me.row1.Name = "row1"
        Me.row1.Size = New System.Drawing.Size(280, 70)
        Me.row1.TabIndex = 6
        '
        'av1
        '
        Me.av1.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.av1.ForeColor = System.Drawing.Color.White
        Me.av1.Location = New System.Drawing.Point(12, 13)
        Me.av1.Name = "av1"
        Me.av1.PlaceholderColor = System.Drawing.Color.FromArgb(38, 42, 74)
        Me.av1.RingColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.av1.RingColor2 = System.Drawing.Color.FromArgb(168, 85, 247)
        Me.av1.RingThickness = 2
        Me.av1.Size = New System.Drawing.Size(44, 44)
        Me.av1.TabIndex = 0
        Me.av1.Text = "OK"
        '
        'nm1
        '
        Me.nm1.AutoSize = False
        Me.nm1.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm1.ForeColor = System.Drawing.Color.FromArgb(236, 240, 252)
        Me.nm1.Location = New System.Drawing.Point(66, 10)
        Me.nm1.Name = "nm1"
        Me.nm1.Size = New System.Drawing.Size(150, 24)
        Me.nm1.TabIndex = 1
        Me.nm1.Text = "Omar Khalil"
        Me.nm1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pv1
        '
        Me.pv1.AutoSize = False
        Me.pv1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pv1.ForeColor = System.Drawing.Color.FromArgb(140, 150, 185)
        Me.pv1.Location = New System.Drawing.Point(66, 36)
        Me.pv1.Name = "pv1"
        Me.pv1.Size = New System.Drawing.Size(170, 22)
        Me.pv1.TabIndex = 2
        Me.pv1.Text = "Sent you the design files"
        Me.pv1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tm1
        '
        Me.tm1.AutoSize = False
        Me.tm1.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.tm1.ForeColor = System.Drawing.Color.FromArgb(140, 150, 185)
        Me.tm1.Location = New System.Drawing.Point(206, 10)
        Me.tm1.Name = "tm1"
        Me.tm1.Size = New System.Drawing.Size(66, 20)
        Me.tm1.TabIndex = 3
        Me.tm1.Text = "09:12"
        Me.tm1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'row2
        '
        Me.row2.Controls.Add(Me.av2)
        Me.row2.Controls.Add(Me.nm2)
        Me.row2.Controls.Add(Me.pv2)
        Me.row2.Controls.Add(Me.tm2)
        Me.row2.Controls.Add(Me.bd2)
        Me.row2.BorderRadius = 14
        Me.row2.BorderThickness = 0
        Me.row2.FillColor = System.Drawing.Color.FromArgb(20, 23, 44)
        Me.row2.HoverFillColor = System.Drawing.Color.FromArgb(30, 34, 62)
        Me.row2.Location = New System.Drawing.Point(10, 304)
        Me.row2.Name = "row2"
        Me.row2.Size = New System.Drawing.Size(280, 70)
        Me.row2.TabIndex = 7
        '
        'av2
        '
        Me.av2.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.av2.ForeColor = System.Drawing.Color.White
        Me.av2.Location = New System.Drawing.Point(12, 13)
        Me.av2.Name = "av2"
        Me.av2.PlaceholderColor = System.Drawing.Color.FromArgb(38, 42, 74)
        Me.av2.RingColor = System.Drawing.Color.FromArgb(16, 185, 129)
        Me.av2.RingColor2 = System.Drawing.Color.FromArgb(6, 182, 212)
        Me.av2.RingThickness = 2
        Me.av2.Size = New System.Drawing.Size(44, 44)
        Me.av2.TabIndex = 0
        Me.av2.Text = "DT"
        '
        'nm2
        '
        Me.nm2.AutoSize = False
        Me.nm2.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm2.ForeColor = System.Drawing.Color.FromArgb(236, 240, 252)
        Me.nm2.Location = New System.Drawing.Point(66, 10)
        Me.nm2.Name = "nm2"
        Me.nm2.Size = New System.Drawing.Size(150, 24)
        Me.nm2.TabIndex = 1
        Me.nm2.Text = "Design Team"
        Me.nm2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pv2
        '
        Me.pv2.AutoSize = False
        Me.pv2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pv2.ForeColor = System.Drawing.Color.FromArgb(140, 150, 185)
        Me.pv2.Location = New System.Drawing.Point(66, 36)
        Me.pv2.Name = "pv2"
        Me.pv2.Size = New System.Drawing.Size(170, 22)
        Me.pv2.TabIndex = 2
        Me.pv2.Text = "Rana: new mockups are ready"
        Me.pv2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tm2
        '
        Me.tm2.AutoSize = False
        Me.tm2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.tm2.ForeColor = System.Drawing.Color.FromArgb(140, 150, 185)
        Me.tm2.Location = New System.Drawing.Point(206, 10)
        Me.tm2.Name = "tm2"
        Me.tm2.Size = New System.Drawing.Size(66, 20)
        Me.tm2.TabIndex = 3
        Me.tm2.Text = "Yesterday"
        Me.tm2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'bd2
        '
        Me.bd2.AutoSize = False
        Me.bd2.BackGradientColor = System.Drawing.Color.FromArgb(6, 182, 212)
        Me.bd2.BorderRadius = 10
        Me.bd2.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.bd2.ForeColor = System.Drawing.Color.White
        Me.bd2.Location = New System.Drawing.Point(242, 38)
        Me.bd2.Name = "bd2"
        Me.bd2.Size = New System.Drawing.Size(26, 20)
        Me.bd2.TabIndex = 4
        Me.bd2.Text = "12"
        Me.bd2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'row3
        '
        Me.row3.Controls.Add(Me.av3)
        Me.row3.Controls.Add(Me.nm3)
        Me.row3.Controls.Add(Me.pv3)
        Me.row3.Controls.Add(Me.tm3)
        Me.row3.BorderRadius = 14
        Me.row3.BorderThickness = 0
        Me.row3.FillColor = System.Drawing.Color.FromArgb(20, 23, 44)
        Me.row3.HoverFillColor = System.Drawing.Color.FromArgb(30, 34, 62)
        Me.row3.Location = New System.Drawing.Point(10, 382)
        Me.row3.Name = "row3"
        Me.row3.Size = New System.Drawing.Size(280, 70)
        Me.row3.TabIndex = 8
        '
        'av3
        '
        Me.av3.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.av3.ForeColor = System.Drawing.Color.White
        Me.av3.Location = New System.Drawing.Point(12, 13)
        Me.av3.Name = "av3"
        Me.av3.PlaceholderColor = System.Drawing.Color.FromArgb(38, 42, 74)
        Me.av3.RingColor = System.Drawing.Color.FromArgb(250, 204, 21)
        Me.av3.RingColor2 = System.Drawing.Color.FromArgb(251, 146, 60)
        Me.av3.RingThickness = 2
        Me.av3.Size = New System.Drawing.Size(44, 44)
        Me.av3.TabIndex = 0
        Me.av3.Text = "SN"
        '
        'nm3
        '
        Me.nm3.AutoSize = False
        Me.nm3.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm3.ForeColor = System.Drawing.Color.FromArgb(236, 240, 252)
        Me.nm3.Location = New System.Drawing.Point(66, 10)
        Me.nm3.Name = "nm3"
        Me.nm3.Size = New System.Drawing.Size(150, 24)
        Me.nm3.TabIndex = 1
        Me.nm3.Text = "Sara Nasser"
        Me.nm3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pv3
        '
        Me.pv3.AutoSize = False
        Me.pv3.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pv3.ForeColor = System.Drawing.Color.FromArgb(140, 150, 185)
        Me.pv3.Location = New System.Drawing.Point(66, 36)
        Me.pv3.Name = "pv3"
        Me.pv3.Size = New System.Drawing.Size(170, 22)
        Me.pv3.TabIndex = 2
        Me.pv3.Text = "Thanks a lot!"
        Me.pv3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tm3
        '
        Me.tm3.AutoSize = False
        Me.tm3.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.tm3.ForeColor = System.Drawing.Color.FromArgb(140, 150, 185)
        Me.tm3.Location = New System.Drawing.Point(206, 10)
        Me.tm3.Name = "tm3"
        Me.tm3.Size = New System.Drawing.Size(66, 20)
        Me.tm3.TabIndex = 3
        Me.tm3.Text = "Yesterday"
        Me.tm3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'row4
        '
        Me.row4.Controls.Add(Me.av4)
        Me.row4.Controls.Add(Me.nm4)
        Me.row4.Controls.Add(Me.pv4)
        Me.row4.Controls.Add(Me.tm4)
        Me.row4.Controls.Add(Me.bd4)
        Me.row4.BorderRadius = 14
        Me.row4.BorderThickness = 0
        Me.row4.FillColor = System.Drawing.Color.FromArgb(20, 23, 44)
        Me.row4.HoverFillColor = System.Drawing.Color.FromArgb(30, 34, 62)
        Me.row4.Location = New System.Drawing.Point(10, 460)
        Me.row4.Name = "row4"
        Me.row4.Size = New System.Drawing.Size(280, 70)
        Me.row4.TabIndex = 9
        '
        'av4
        '
        Me.av4.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.av4.ForeColor = System.Drawing.Color.White
        Me.av4.Location = New System.Drawing.Point(12, 13)
        Me.av4.Name = "av4"
        Me.av4.PlaceholderColor = System.Drawing.Color.FromArgb(38, 42, 74)
        Me.av4.RingColor = System.Drawing.Color.FromArgb(244, 63, 94)
        Me.av4.RingColor2 = System.Drawing.Color.FromArgb(251, 113, 133)
        Me.av4.RingThickness = 2
        Me.av4.Size = New System.Drawing.Size(44, 44)
        Me.av4.TabIndex = 0
        Me.av4.Text = "YF"
        '
        'nm4
        '
        Me.nm4.AutoSize = False
        Me.nm4.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm4.ForeColor = System.Drawing.Color.FromArgb(236, 240, 252)
        Me.nm4.Location = New System.Drawing.Point(66, 10)
        Me.nm4.Name = "nm4"
        Me.nm4.Size = New System.Drawing.Size(150, 24)
        Me.nm4.TabIndex = 1
        Me.nm4.Text = "Youssef Farah"
        Me.nm4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pv4
        '
        Me.pv4.AutoSize = False
        Me.pv4.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pv4.ForeColor = System.Drawing.Color.FromArgb(140, 150, 185)
        Me.pv4.Location = New System.Drawing.Point(66, 36)
        Me.pv4.Name = "pv4"
        Me.pv4.Size = New System.Drawing.Size(170, 22)
        Me.pv4.TabIndex = 2
        Me.pv4.Text = "Can we move the call?"
        Me.pv4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tm4
        '
        Me.tm4.AutoSize = False
        Me.tm4.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.tm4.ForeColor = System.Drawing.Color.FromArgb(140, 150, 185)
        Me.tm4.Location = New System.Drawing.Point(206, 10)
        Me.tm4.Name = "tm4"
        Me.tm4.Size = New System.Drawing.Size(66, 20)
        Me.tm4.TabIndex = 3
        Me.tm4.Text = "Mon"
        Me.tm4.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'bd4
        '
        Me.bd4.AutoSize = False
        Me.bd4.BackGradientColor = System.Drawing.Color.FromArgb(6, 182, 212)
        Me.bd4.BorderRadius = 10
        Me.bd4.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.bd4.ForeColor = System.Drawing.Color.White
        Me.bd4.Location = New System.Drawing.Point(242, 38)
        Me.bd4.Name = "bd4"
        Me.bd4.Size = New System.Drawing.Size(26, 20)
        Me.bd4.TabIndex = 4
        Me.bd4.Text = "1"
        Me.bd4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'row5
        '
        Me.row5.Controls.Add(Me.av5)
        Me.row5.Controls.Add(Me.nm5)
        Me.row5.Controls.Add(Me.pv5)
        Me.row5.Controls.Add(Me.tm5)
        Me.row5.BorderRadius = 14
        Me.row5.BorderThickness = 0
        Me.row5.FillColor = System.Drawing.Color.FromArgb(20, 23, 44)
        Me.row5.HoverFillColor = System.Drawing.Color.FromArgb(30, 34, 62)
        Me.row5.Location = New System.Drawing.Point(10, 538)
        Me.row5.Name = "row5"
        Me.row5.Size = New System.Drawing.Size(280, 70)
        Me.row5.TabIndex = 10
        '
        'av5
        '
        Me.av5.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.av5.ForeColor = System.Drawing.Color.White
        Me.av5.Location = New System.Drawing.Point(12, 13)
        Me.av5.Name = "av5"
        Me.av5.PlaceholderColor = System.Drawing.Color.FromArgb(38, 42, 74)
        Me.av5.RingColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.av5.RingColor2 = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.av5.RingThickness = 2
        Me.av5.Size = New System.Drawing.Size(44, 44)
        Me.av5.TabIndex = 0
        Me.av5.Text = "PR"
        '
        'nm5
        '
        Me.nm5.AutoSize = False
        Me.nm5.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm5.ForeColor = System.Drawing.Color.FromArgb(236, 240, 252)
        Me.nm5.Location = New System.Drawing.Point(66, 10)
        Me.nm5.Name = "nm5"
        Me.nm5.Size = New System.Drawing.Size(150, 24)
        Me.nm5.TabIndex = 1
        Me.nm5.Text = "Product Sync"
        Me.nm5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pv5
        '
        Me.pv5.AutoSize = False
        Me.pv5.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pv5.ForeColor = System.Drawing.Color.FromArgb(140, 150, 185)
        Me.pv5.Location = New System.Drawing.Point(66, 36)
        Me.pv5.Name = "pv5"
        Me.pv5.Size = New System.Drawing.Size(170, 22)
        Me.pv5.TabIndex = 2
        Me.pv5.Text = "Meeting notes are attached"
        Me.pv5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tm5
        '
        Me.tm5.AutoSize = False
        Me.tm5.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.tm5.ForeColor = System.Drawing.Color.FromArgb(140, 150, 185)
        Me.tm5.Location = New System.Drawing.Point(206, 10)
        Me.tm5.Name = "tm5"
        Me.tm5.Size = New System.Drawing.Size(66, 20)
        Me.tm5.TabIndex = 3
        Me.tm5.Text = "Sun"
        Me.tm5.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'chatTop
        '
        Me.chatTop.Controls.Add(Me.avChat)
        Me.chatTop.Controls.Add(Me.lblPeer)
        Me.chatTop.Controls.Add(Me.lblPeerSt)
        Me.chatTop.Controls.Add(Me.indTyping)
        Me.chatTop.Controls.Add(Me.btnCall)
        Me.chatTop.Controls.Add(Me.btnVideo)
        Me.chatTop.BorderRadius = 0
        Me.chatTop.BorderThickness = 0
        Me.chatTop.FillColor = System.Drawing.Color.FromArgb(19, 21, 41)
        Me.chatTop.Location = New System.Drawing.Point(372, 0)
        Me.chatTop.Name = "chatTop"
        Me.chatTop.Size = New System.Drawing.Size(640, 72)
        Me.chatTop.TabIndex = 2
        '
        'avChat
        '
        Me.avChat.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.avChat.ForeColor = System.Drawing.Color.White
        Me.avChat.Location = New System.Drawing.Point(20, 13)
        Me.avChat.Name = "avChat"
        Me.avChat.PlaceholderColor = System.Drawing.Color.FromArgb(38, 42, 74)
        Me.avChat.RingColor = System.Drawing.Color.FromArgb(255, 170, 70)
        Me.avChat.RingColor2 = System.Drawing.Color.FromArgb(255, 90, 140)
        Me.avChat.RingThickness = 2
        Me.avChat.Size = New System.Drawing.Size(46, 46)
        Me.avChat.TabIndex = 0
        Me.avChat.Text = "LH"
        '
        'lblPeer
        '
        Me.lblPeer.AutoSize = False
        Me.lblPeer.Font = New System.Drawing.Font("Segoe UI", 12.5!, System.Drawing.FontStyle.Bold)
        Me.lblPeer.ForeColor = System.Drawing.Color.FromArgb(236, 240, 252)
        Me.lblPeer.Location = New System.Drawing.Point(78, 12)
        Me.lblPeer.Name = "lblPeer"
        Me.lblPeer.Size = New System.Drawing.Size(300, 26)
        Me.lblPeer.TabIndex = 1
        Me.lblPeer.Text = "Layla Haddad"
        Me.lblPeer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblPeerSt
        '
        Me.lblPeerSt.AutoSize = False
        Me.lblPeerSt.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPeerSt.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129)
        Me.lblPeerSt.Location = New System.Drawing.Point(78, 38)
        Me.lblPeerSt.Name = "lblPeerSt"
        Me.lblPeerSt.Size = New System.Drawing.Size(200, 20)
        Me.lblPeerSt.TabIndex = 2
        Me.lblPeerSt.Text = "online  -  typing"
        Me.lblPeerSt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'indTyping
        '
        Me.indTyping.Location = New System.Drawing.Point(190, 38)
        Me.indTyping.Name = "indTyping"
        Me.indTyping.Preset = monstermcGuiDll.MIndicatorPreset.Green
        Me.indTyping.Running = True
        Me.indTyping.Size = New System.Drawing.Size(30, 18)
        Me.indTyping.Style = monstermcGuiDll.MIndicatorStyle.Dots
        Me.indTyping.TabIndex = 3
        '
        'btnCall
        '
        Me.btnCall.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.btnCall.ForeColor = System.Drawing.Color.White
        Me.btnCall.Location = New System.Drawing.Point(510, 14)
        Me.btnCall.Name = "btnCall"
        Me.btnCall.PlaceholderColor = System.Drawing.Color.FromArgb(38, 42, 74)
        Me.btnCall.RingColor = System.Drawing.Color.FromArgb(60, 66, 104)
        Me.btnCall.RingColor2 = System.Drawing.Color.FromArgb(60, 66, 104)
        Me.btnCall.RingThickness = 2
        Me.btnCall.Size = New System.Drawing.Size(44, 44)
        Me.btnCall.TabIndex = 4
        Me.btnCall.Text = "Call"
        '
        'btnVideo
        '
        Me.btnVideo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnVideo.ForeColor = System.Drawing.Color.White
        Me.btnVideo.Location = New System.Drawing.Point(568, 14)
        Me.btnVideo.Name = "btnVideo"
        Me.btnVideo.PlaceholderColor = System.Drawing.Color.FromArgb(38, 42, 74)
        Me.btnVideo.RingColor = System.Drawing.Color.FromArgb(16, 185, 129)
        Me.btnVideo.RingColor2 = System.Drawing.Color.FromArgb(6, 182, 212)
        Me.btnVideo.RingThickness = 2
        Me.btnVideo.Size = New System.Drawing.Size(44, 44)
        Me.btnVideo.TabIndex = 5
        Me.btnVideo.Text = "Vid"
        '
        'sepToday
        '
        Me.sepToday.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.sepToday.ForeColor = System.Drawing.Color.FromArgb(140, 150, 185)
        Me.sepToday.LineColor = System.Drawing.Color.FromArgb(70, 78, 120)
        Me.sepToday.Location = New System.Drawing.Point(492, 84)
        Me.sepToday.Name = "sepToday"
        Me.sepToday.Size = New System.Drawing.Size(400, 18)
        Me.sepToday.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepToday.TabIndex = 3
        Me.sepToday.Text = "Today"
        Me.sepToday.TextAlign = monstermcGuiDll.MSeparatorAlign.Center
        '
        'bIn0
        '
        Me.bIn0.Controls.Add(Me.tIn0)
        Me.bIn0.Controls.Add(Me.mIn0)
        Me.bIn0.BorderRadius = 16
        Me.bIn0.BorderThickness = 0
        Me.bIn0.FillColor = System.Drawing.Color.FromArgb(38, 42, 74)
        Me.bIn0.Location = New System.Drawing.Point(392, 114)
        Me.bIn0.Name = "bIn0"
        Me.bIn0.Size = New System.Drawing.Size(330, 76)
        Me.bIn0.TabIndex = 4
        '
        'tIn0
        '
        Me.tIn0.AutoSize = False
        Me.tIn0.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.tIn0.ForeColor = System.Drawing.Color.FromArgb(236, 240, 252)
        Me.tIn0.Location = New System.Drawing.Point(14, 10)
        Me.tIn0.Name = "tIn0"
        Me.tIn0.Size = New System.Drawing.Size(302, 42)
        Me.tIn0.TabIndex = 0
        Me.tIn0.Text = "Hey! Did you get a chance to look at the new dashboard design?"
        Me.tIn0.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.tIn0.WordWrap = True
        '
        'mIn0
        '
        Me.mIn0.AutoSize = False
        Me.mIn0.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.mIn0.ForeColor = System.Drawing.Color.FromArgb(140, 150, 185)
        Me.mIn0.Location = New System.Drawing.Point(250, 52)
        Me.mIn0.Name = "mIn0"
        Me.mIn0.Size = New System.Drawing.Size(68, 18)
        Me.mIn0.TabIndex = 1
        Me.mIn0.Text = "09:30"
        Me.mIn0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'bOut0
        '
        Me.bOut0.Controls.Add(Me.tOut0)
        Me.bOut0.Controls.Add(Me.mOut0)
        Me.bOut0.BorderRadius = 16
        Me.bOut0.BorderThickness = 0
        Me.bOut0.FillColor = System.Drawing.Color.FromArgb(16, 185, 129)
        Me.bOut0.FillGradientColor = System.Drawing.Color.FromArgb(6, 182, 212)
        Me.bOut0.GradientAngle = 30.0!
        Me.bOut0.Location = New System.Drawing.Point(692, 202)
        Me.bOut0.Name = "bOut0"
        Me.bOut0.Size = New System.Drawing.Size(300, 76)
        Me.bOut0.TabIndex = 5
        '
        'tOut0
        '
        Me.tOut0.AutoSize = False
        Me.tOut0.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.tOut0.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.tOut0.Location = New System.Drawing.Point(14, 10)
        Me.tOut0.Name = "tOut0"
        Me.tOut0.Size = New System.Drawing.Size(272, 42)
        Me.tOut0.TabIndex = 0
        Me.tOut0.Text = "Yes, it looks great. The gradients feel really clean."
        Me.tOut0.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.tOut0.WordWrap = True
        '
        'mOut0
        '
        Me.mOut0.AutoSize = False
        Me.mOut0.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.mOut0.ForeColor = System.Drawing.Color.FromArgb(220, 255, 245)
        Me.mOut0.Location = New System.Drawing.Point(202, 52)
        Me.mOut0.Name = "mOut0"
        Me.mOut0.Size = New System.Drawing.Size(86, 18)
        Me.mOut0.TabIndex = 1
        Me.mOut0.Text = "09:32  read"
        Me.mOut0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'bIn1
        '
        Me.bIn1.Controls.Add(Me.tIn1)
        Me.bIn1.Controls.Add(Me.mIn1)
        Me.bIn1.BorderRadius = 16
        Me.bIn1.BorderThickness = 0
        Me.bIn1.FillColor = System.Drawing.Color.FromArgb(38, 42, 74)
        Me.bIn1.Location = New System.Drawing.Point(392, 290)
        Me.bIn1.Name = "bIn1"
        Me.bIn1.Size = New System.Drawing.Size(360, 76)
        Me.bIn1.TabIndex = 6
        '
        'tIn1
        '
        Me.tIn1.AutoSize = False
        Me.tIn1.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.tIn1.ForeColor = System.Drawing.Color.FromArgb(236, 240, 252)
        Me.tIn1.Location = New System.Drawing.Point(14, 10)
        Me.tIn1.Name = "tIn1"
        Me.tIn1.Size = New System.Drawing.Size(332, 42)
        Me.tIn1.TabIndex = 0
        Me.tIn1.Text = "Perfect. I exported everything, here is the pack with all the screens."
        Me.tIn1.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.tIn1.WordWrap = True
        '
        'mIn1
        '
        Me.mIn1.AutoSize = False
        Me.mIn1.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.mIn1.ForeColor = System.Drawing.Color.FromArgb(140, 150, 185)
        Me.mIn1.Location = New System.Drawing.Point(280, 52)
        Me.mIn1.Name = "mIn1"
        Me.mIn1.Size = New System.Drawing.Size(68, 18)
        Me.mIn1.TabIndex = 1
        Me.mIn1.Text = "09:35"
        Me.mIn1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'bFile
        '
        Me.bFile.Controls.Add(Me.dlFile)
        Me.bFile.Controls.Add(Me.mFile)
        Me.bFile.BorderRadius = 16
        Me.bFile.BorderThickness = 0
        Me.bFile.FillColor = System.Drawing.Color.FromArgb(38, 42, 74)
        Me.bFile.Location = New System.Drawing.Point(392, 378)
        Me.bFile.Name = "bFile"
        Me.bFile.Size = New System.Drawing.Size(330, 92)
        Me.bFile.TabIndex = 7
        '
        'dlFile
        '
        Me.dlFile.CornerRadius = 12
        Me.dlFile.Location = New System.Drawing.Point(14, 12)
        Me.dlFile.Name = "dlFile"
        Me.dlFile.Preset = monstermcGuiDll.MDownloadPreset.Ocean
        Me.dlFile.ShowIcon = True
        Me.dlFile.Size = New System.Drawing.Size(300, 48)
        Me.dlFile.Style = monstermcGuiDll.MDownloadStyle.Bar
        Me.dlFile.TabIndex = 0
        Me.dlFile.TextIdle = "design-pack.zip  -  24 MB"
        '
        'mFile
        '
        Me.mFile.AutoSize = False
        Me.mFile.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.mFile.ForeColor = System.Drawing.Color.FromArgb(140, 150, 185)
        Me.mFile.Location = New System.Drawing.Point(250, 66)
        Me.mFile.Name = "mFile"
        Me.mFile.Size = New System.Drawing.Size(68, 18)
        Me.mFile.TabIndex = 1
        Me.mFile.Text = "09:36"
        Me.mFile.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'bOut1
        '
        Me.bOut1.Controls.Add(Me.tOut1)
        Me.bOut1.Controls.Add(Me.mOut1)
        Me.bOut1.BorderRadius = 16
        Me.bOut1.BorderThickness = 0
        Me.bOut1.FillColor = System.Drawing.Color.FromArgb(16, 185, 129)
        Me.bOut1.FillGradientColor = System.Drawing.Color.FromArgb(6, 182, 212)
        Me.bOut1.GradientAngle = 30.0!
        Me.bOut1.Location = New System.Drawing.Point(742, 482)
        Me.bOut1.Name = "bOut1"
        Me.bOut1.Size = New System.Drawing.Size(250, 62)
        Me.bOut1.TabIndex = 8
        '
        'tOut1
        '
        Me.tOut1.AutoSize = False
        Me.tOut1.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.tOut1.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.tOut1.Location = New System.Drawing.Point(14, 10)
        Me.tOut1.Name = "tOut1"
        Me.tOut1.Size = New System.Drawing.Size(222, 28)
        Me.tOut1.TabIndex = 0
        Me.tOut1.Text = "Downloading now. Thank you!"
        Me.tOut1.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.tOut1.WordWrap = True
        '
        'mOut1
        '
        Me.mOut1.AutoSize = False
        Me.mOut1.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.mOut1.ForeColor = System.Drawing.Color.FromArgb(220, 255, 245)
        Me.mOut1.Location = New System.Drawing.Point(152, 38)
        Me.mOut1.Name = "mOut1"
        Me.mOut1.Size = New System.Drawing.Size(86, 18)
        Me.mOut1.TabIndex = 1
        Me.mOut1.Text = "09:38  read"
        Me.mOut1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'bIn2
        '
        Me.bIn2.Controls.Add(Me.tIn2)
        Me.bIn2.Controls.Add(Me.mIn2)
        Me.bIn2.BorderRadius = 16
        Me.bIn2.BorderThickness = 0
        Me.bIn2.FillColor = System.Drawing.Color.FromArgb(38, 42, 74)
        Me.bIn2.Location = New System.Drawing.Point(392, 556)
        Me.bIn2.Name = "bIn2"
        Me.bIn2.Size = New System.Drawing.Size(300, 62)
        Me.bIn2.TabIndex = 9
        '
        'tIn2
        '
        Me.tIn2.AutoSize = False
        Me.tIn2.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.tIn2.ForeColor = System.Drawing.Color.FromArgb(236, 240, 252)
        Me.tIn2.Location = New System.Drawing.Point(14, 10)
        Me.tIn2.Name = "tIn2"
        Me.tIn2.Size = New System.Drawing.Size(272, 28)
        Me.tIn2.TabIndex = 0
        Me.tIn2.Text = "Sounds good, see you at 5."
        Me.tIn2.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.tIn2.WordWrap = True
        '
        'mIn2
        '
        Me.mIn2.AutoSize = False
        Me.mIn2.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.mIn2.ForeColor = System.Drawing.Color.FromArgb(140, 150, 185)
        Me.mIn2.Location = New System.Drawing.Point(220, 38)
        Me.mIn2.Name = "mIn2"
        Me.mIn2.Size = New System.Drawing.Size(68, 18)
        Me.mIn2.TabIndex = 1
        Me.mIn2.Text = "09:41"
        Me.mIn2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'bType
        '
        Me.bType.Controls.Add(Me.indType)
        Me.bType.BorderRadius = 16
        Me.bType.BorderThickness = 0
        Me.bType.FillColor = System.Drawing.Color.FromArgb(38, 42, 74)
        Me.bType.Location = New System.Drawing.Point(392, 622)
        Me.bType.Name = "bType"
        Me.bType.Size = New System.Drawing.Size(84, 34)
        Me.bType.TabIndex = 10
        '
        'indType
        '
        Me.indType.Location = New System.Drawing.Point(14, 3)
        Me.indType.Name = "indType"
        Me.indType.Preset = monstermcGuiDll.MIndicatorPreset.Neon
        Me.indType.Running = True
        Me.indType.Size = New System.Drawing.Size(56, 28)
        Me.indType.Style = monstermcGuiDll.MIndicatorStyle.Bounce
        Me.indType.TabIndex = 0
        '
        'composer
        '
        Me.composer.Controls.Add(Me.btnAttach)
        Me.composer.Controls.Add(Me.txtMsg)
        Me.composer.Controls.Add(Me.btnSend)
        Me.composer.BorderRadius = 0
        Me.composer.BorderThickness = 0
        Me.composer.FillColor = System.Drawing.Color.FromArgb(19, 21, 41)
        Me.composer.Location = New System.Drawing.Point(372, 660)
        Me.composer.Name = "composer"
        Me.composer.Size = New System.Drawing.Size(640, 84)
        Me.composer.TabIndex = 11
        '
        'btnAttach
        '
        Me.btnAttach.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnAttach.ForeColor = System.Drawing.Color.White
        Me.btnAttach.Location = New System.Drawing.Point(18, 20)
        Me.btnAttach.Name = "btnAttach"
        Me.btnAttach.PlaceholderColor = System.Drawing.Color.FromArgb(38, 42, 74)
        Me.btnAttach.RingColor = System.Drawing.Color.FromArgb(60, 66, 104)
        Me.btnAttach.RingColor2 = System.Drawing.Color.FromArgb(60, 66, 104)
        Me.btnAttach.RingThickness = 2
        Me.btnAttach.Size = New System.Drawing.Size(44, 44)
        Me.btnAttach.TabIndex = 0
        Me.btnAttach.Text = "Add"
        '
        'txtMsg
        '
        Me.txtMsg.CornerRadius = 21
        Me.txtMsg.FocusGlow = True
        Me.txtMsg.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtMsg.LeftIcon = monstermcGuiDll.MTextIcon.Edit
        Me.txtMsg.Location = New System.Drawing.Point(74, 22)
        Me.txtMsg.Name = "txtMsg"
        Me.txtMsg.PlaceholderText = "Write a message..."
        Me.txtMsg.Preset = monstermcGuiDll.MTextBoxPreset.Dark
        Me.txtMsg.Size = New System.Drawing.Size(446, 42)
        Me.txtMsg.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtMsg.TabIndex = 1
        '
        'btnSend
        '
        Me.btnSend.BorderRadius = 21
        Me.btnSend.FillColor = System.Drawing.Color.FromArgb(16, 185, 129)
        Me.btnSend.FillColor2 = System.Drawing.Color.FromArgb(6, 182, 212)
        Me.btnSend.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnSend.ForeColor = System.Drawing.Color.White
        Me.btnSend.HoverColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.btnSend.HoverColor2 = System.Drawing.Color.FromArgb(34, 211, 238)
        Me.btnSend.Location = New System.Drawing.Point(532, 22)
        Me.btnSend.Name = "btnSend"
        Me.btnSend.PressedColor = System.Drawing.Color.FromArgb(5, 150, 105)
        Me.btnSend.PressedColor2 = System.Drawing.Color.FromArgb(8, 145, 178)
        Me.btnSend.Size = New System.Drawing.Size(90, 42)
        Me.btnSend.TabIndex = 2
        Me.btnSend.Text = "Send"
        '
        'info
        '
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
        Me.info.BorderRadius = 0
        Me.info.BorderThickness = 0
        Me.info.FillColor = System.Drawing.Color.FromArgb(20, 23, 44)
        Me.info.Location = New System.Drawing.Point(1012, 0)
        Me.info.Name = "info"
        Me.info.Size = New System.Drawing.Size(268, 744)
        Me.info.TabIndex = 12
        '
        'profile
        '
        Me.profile.AvatarSize = 64
        Me.profile.Bio = "Product designer building calm, fast interfaces."
        Me.profile.HeaderHeight = 80
        Me.profile.HeaderStyle = monstermcGuiDll.MProfileHeaderStyle.Wave
        Me.profile.Location = New System.Drawing.Point(14, 14)
        Me.profile.Name = "profile"
        Me.profile.Preset = monstermcGuiDll.MProfilePreset.Midnight
        Me.profile.ShowButtons = False
        Me.profile.ShowProgress = False
        Me.profile.ShowStats = True
        Me.profile.ShowStatus = True
        Me.profile.ShowVerified = True
        Me.profile.Size = New System.Drawing.Size(240, 292)
        Me.profile.Stat1Label = "Files"
        Me.profile.Stat1Value = "48"
        Me.profile.Stat2Label = "Links"
        Me.profile.Stat2Value = "23"
        Me.profile.Stat3Label = "Media"
        Me.profile.Stat3Value = "112"
        Me.profile.Status = monstermcGuiDll.MProfileStatus.Online
        Me.profile.Subtitle = "Lead designer"
        Me.profile.TabIndex = 0
        Me.profile.Text = "Layla Haddad"
        '
        'sepInfo
        '
        Me.sepInfo.LineColor = System.Drawing.Color.FromArgb(70, 78, 120)
        Me.sepInfo.Location = New System.Drawing.Point(14, 322)
        Me.sepInfo.Name = "sepInfo"
        Me.sepInfo.Size = New System.Drawing.Size(240, 10)
        Me.sepInfo.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepInfo.TabIndex = 1
        '
        'lblMute
        '
        Me.lblMute.AutoSize = False
        Me.lblMute.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblMute.ForeColor = System.Drawing.Color.FromArgb(236, 240, 252)
        Me.lblMute.Location = New System.Drawing.Point(18, 338)
        Me.lblMute.Name = "lblMute"
        Me.lblMute.Size = New System.Drawing.Size(150, 26)
        Me.lblMute.TabIndex = 2
        Me.lblMute.Text = "Mute notifications"
        Me.lblMute.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swMute
        '
        Me.swMute.Checked = False
        Me.swMute.Location = New System.Drawing.Point(190, 338)
        Me.swMute.Name = "swMute"
        Me.swMute.Preset = monstermcGuiDll.MSwitchPreset.Green
        Me.swMute.Size = New System.Drawing.Size(64, 26)
        Me.swMute.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swMute.SwitchWidth = 50
        Me.swMute.TabIndex = 3
        Me.swMute.ThumbColorOff = System.Drawing.Color.White
        Me.swMute.TrackColorOff = System.Drawing.Color.FromArgb(60, 66, 104)
        '
        'lblPin
        '
        Me.lblPin.AutoSize = False
        Me.lblPin.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblPin.ForeColor = System.Drawing.Color.FromArgb(236, 240, 252)
        Me.lblPin.Location = New System.Drawing.Point(18, 376)
        Me.lblPin.Name = "lblPin"
        Me.lblPin.Size = New System.Drawing.Size(150, 26)
        Me.lblPin.TabIndex = 4
        Me.lblPin.Text = "Pin conversation"
        Me.lblPin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swPin
        '
        Me.swPin.Checked = True
        Me.swPin.Location = New System.Drawing.Point(190, 376)
        Me.swPin.Name = "swPin"
        Me.swPin.Preset = monstermcGuiDll.MSwitchPreset.Green
        Me.swPin.Size = New System.Drawing.Size(64, 26)
        Me.swPin.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swPin.SwitchWidth = 50
        Me.swPin.TabIndex = 5
        Me.swPin.ThumbColorOff = System.Drawing.Color.White
        Me.swPin.TrackColorOff = System.Drawing.Color.FromArgb(60, 66, 104)
        '
        'lblRead
        '
        Me.lblRead.AutoSize = False
        Me.lblRead.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblRead.ForeColor = System.Drawing.Color.FromArgb(236, 240, 252)
        Me.lblRead.Location = New System.Drawing.Point(18, 414)
        Me.lblRead.Name = "lblRead"
        Me.lblRead.Size = New System.Drawing.Size(150, 26)
        Me.lblRead.TabIndex = 6
        Me.lblRead.Text = "Read receipts"
        Me.lblRead.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swRead
        '
        Me.swRead.Checked = True
        Me.swRead.Location = New System.Drawing.Point(190, 414)
        Me.swRead.Name = "swRead"
        Me.swRead.Preset = monstermcGuiDll.MSwitchPreset.Green
        Me.swRead.Size = New System.Drawing.Size(64, 26)
        Me.swRead.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swRead.SwitchWidth = 50
        Me.swRead.TabIndex = 7
        Me.swRead.ThumbColorOff = System.Drawing.Color.White
        Me.swRead.TrackColorOff = System.Drawing.Color.FromArgb(60, 66, 104)
        '
        'sepInfo2
        '
        Me.sepInfo2.LineColor = System.Drawing.Color.FromArgb(70, 78, 120)
        Me.sepInfo2.Location = New System.Drawing.Point(14, 456)
        Me.sepInfo2.Name = "sepInfo2"
        Me.sepInfo2.Size = New System.Drawing.Size(240, 10)
        Me.sepInfo2.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepInfo2.TabIndex = 8
        '
        'lblStore
        '
        Me.lblStore.AutoSize = False
        Me.lblStore.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblStore.ForeColor = System.Drawing.Color.FromArgb(140, 150, 185)
        Me.lblStore.Location = New System.Drawing.Point(18, 472)
        Me.lblStore.Name = "lblStore"
        Me.lblStore.Size = New System.Drawing.Size(200, 22)
        Me.lblStore.TabIndex = 9
        Me.lblStore.Text = "Shared storage"
        Me.lblStore.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pbStore
        '
        Me.pbStore.BarColor = System.Drawing.Color.FromArgb(16, 185, 129)
        Me.pbStore.BarGradientColor = System.Drawing.Color.FromArgb(6, 182, 212)
        Me.pbStore.BorderRadius = 7
        Me.pbStore.Location = New System.Drawing.Point(18, 500)
        Me.pbStore.Name = "pbStore"
        Me.pbStore.Size = New System.Drawing.Size(232, 14)
        Me.pbStore.TabIndex = 10
        Me.pbStore.TrackColor = System.Drawing.Color.FromArgb(40, 46, 84)
        Me.pbStore.Value = 64.0!
        '
        'lblStore2
        '
        Me.lblStore2.AutoSize = False
        Me.lblStore2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStore2.ForeColor = System.Drawing.Color.FromArgb(140, 150, 185)
        Me.lblStore2.Location = New System.Drawing.Point(18, 520)
        Me.lblStore2.Name = "lblStore2"
        Me.lblStore2.Size = New System.Drawing.Size(232, 20)
        Me.lblStore2.TabIndex = 11
        Me.lblStore2.Text = "3.2 GB of 5 GB used"
        Me.lblStore2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rate
        '
        Me.rate.EmptyColor = System.Drawing.Color.FromArgb(50, 56, 96)
        Me.rate.FilledColor = System.Drawing.Color.FromArgb(255, 200, 70)
        Me.rate.Location = New System.Drawing.Point(18, 556)
        Me.rate.MaximumStars = 5
        Me.rate.Name = "rate"
        Me.rate.ShowBorder = False
        Me.rate.Size = New System.Drawing.Size(160, 28)
        Me.rate.StarSize = 22
        Me.rate.TabIndex = 12
        Me.rate.Value = 5
        '
        'lblRate
        '
        Me.lblRate.AutoSize = False
        Me.lblRate.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblRate.ForeColor = System.Drawing.Color.FromArgb(140, 150, 185)
        Me.lblRate.Location = New System.Drawing.Point(18, 586)
        Me.lblRate.Name = "lblRate"
        Me.lblRate.Size = New System.Drawing.Size(232, 20)
        Me.lblRate.TabIndex = 13
        Me.lblRate.Text = "Rated by the team"
        Me.lblRate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'shadow
        '
        Me.shadow.Target = Me
        Me.shadow.Preset = monstermcGuiDll.MShadowPreset.Floating
        Me.shadow.CornerRadius = 14
        Me.shadow.ShadowSize = 24
        '
        'resizer
        '
        Me.resizer.Form = Me
        Me.resizer.AllowResize = True
        Me.resizer.CornerRadius = 14
        Me.resizer.MoveControl = Me.header
        Me.resizer.DoubleClickToMaximize = False
        Me.resizer.ShowBorder = False
        '
        'dragger
        '
        Me.dragger.TargetControl = Me.header
        Me.dragger.DragMode = monstermcGuiDll.MDragMode.Form
        '
        'closer
        '
        Me.closer.TargetForm = Me
        Me.closer.Style = monstermcGuiDll.MCloseStyle.Fade
        Me.closer.Duration = 260
        '
        'FormPulseChat
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(14, 16, 32)
        Me.ClientSize = New System.Drawing.Size(1280, 800)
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