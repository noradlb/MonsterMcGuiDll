' monstermcGui Test Desgin Libary - Design 08: "Nova Browser" (two-tone, frameless, no theme frame)
' Window chrome is built from standalone components: MGradientPanel + MPanel header + MControlBox + MShadowForm + MResizeForm + MDragControl + MCloseForm.
' Add a Form named FormNovaBrowser and replace its Designer file with this one.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormNovaBrowser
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
        Me.tab0 = New monstermcGuiDll.MChip()
        Me.tab1 = New monstermcGuiDll.MChip()
        Me.tab2 = New monstermcGuiDll.MChip()
        Me.tab3 = New monstermcGuiDll.MChip()
        Me.btnNewTab = New monstermcGuiDll.MCircleButton()
        Me.ctlBox = New monstermcGuiDll.MControlBox()
        Me.btnBack = New monstermcGuiDll.MCircleButton()
        Me.btnFwd = New monstermcGuiDll.MCircleButton()
        Me.btnReload = New monstermcGuiDll.MCircleButton()
        Me.txtAddress = New monstermcGuiDll.MTextBox()
        Me.btnStar = New monstermcGuiDll.MCircleButton()
        Me.btnDown = New monstermcGuiDll.MCircleButton()
        Me.btnMenu = New monstermcGuiDll.MCircleButton()
        Me.btnProfile = New monstermcGuiDll.MCircleButton()
        Me.bm0 = New monstermcGuiDll.MLinkLabel()
        Me.bm1 = New monstermcGuiDll.MLinkLabel()
        Me.bm2 = New monstermcGuiDll.MLinkLabel()
        Me.bm3 = New monstermcGuiDll.MLinkLabel()
        Me.bm4 = New monstermcGuiDll.MLinkLabel()
        Me.bm5 = New monstermcGuiDll.MLinkLabel()
        Me.bm6 = New monstermcGuiDll.MLinkLabel()
        Me.pbLoad = New monstermcGuiDll.MProgressBar()
        Me.pnlRoot = New monstermcGuiDll.MContainer()
        Me.rail = New monstermcGuiDll.MPanel()
        Me.nav0 = New monstermcGuiDll.MCircleButton()
        Me.nav1 = New monstermcGuiDll.MCircleButton()
        Me.nav2 = New monstermcGuiDll.MCircleButton()
        Me.nav3 = New monstermcGuiDll.MCircleButton()
        Me.nav4 = New monstermcGuiDll.MCircleButton()
        Me.navSet = New monstermcGuiDll.MCircleButton()
        Me.lblHello = New monstermcGuiDll.MLabel()
        Me.lblDate = New monstermcGuiDll.MLabel()
        Me.lblClock = New monstermcGuiDll.MLabel()
        Me.txtSearch = New monstermcGuiDll.MTextBox()
        Me.btnSearch = New monstermcGuiDll.MGradientButton()
        Me.dial0 = New monstermcGuiDll.MGradientTileButton()
        Me.dial1 = New monstermcGuiDll.MGradientTileButton()
        Me.dial2 = New monstermcGuiDll.MGradientTileButton()
        Me.dial3 = New monstermcGuiDll.MGradientTileButton()
        Me.dial4 = New monstermcGuiDll.MGradientTileButton()
        Me.dial5 = New monstermcGuiDll.MGradientTileButton()
        Me.dial6 = New monstermcGuiDll.MGradientTileButton()
        Me.dial7 = New monstermcGuiDll.MGradientTileButton()
        Me.nc0 = New monstermcGuiDll.MShadowPanel()
        Me.cv0 = New monstermcGuiDll.MPanel()
        Me.ct0 = New monstermcGuiDll.MLabel()
        Me.nt0 = New monstermcGuiDll.MLabel()
        Me.nm0 = New monstermcGuiDll.MLabel()
        Me.nh0 = New monstermcGuiDll.MButtonHoverEffect()
        Me.rt0 = New monstermcGuiDll.MRatingStar()
        Me.nc1 = New monstermcGuiDll.MShadowPanel()
        Me.cv1 = New monstermcGuiDll.MPanel()
        Me.ct1 = New monstermcGuiDll.MLabel()
        Me.nt1 = New monstermcGuiDll.MLabel()
        Me.nm1 = New monstermcGuiDll.MLabel()
        Me.nh1 = New monstermcGuiDll.MButtonHoverEffect()
        Me.rt1 = New monstermcGuiDll.MRatingStar()
        Me.nc2 = New monstermcGuiDll.MShadowPanel()
        Me.cv2 = New monstermcGuiDll.MPanel()
        Me.ct2 = New monstermcGuiDll.MLabel()
        Me.nt2 = New monstermcGuiDll.MLabel()
        Me.nm2 = New monstermcGuiDll.MLabel()
        Me.nh2 = New monstermcGuiDll.MButtonHoverEffect()
        Me.rt2 = New monstermcGuiDll.MRatingStar()
        Me.banner = New monstermcGuiDll.MPanel()
        Me.lblBan = New monstermcGuiDll.MLabel()
        Me.lblBan2 = New monstermcGuiDll.MLabel()
        Me.btnDefault = New monstermcGuiDll.MGradientButton()
        Me.cardWx = New monstermcGuiDll.MShadowPanel()
        Me.lblWxT = New monstermcGuiDll.MLabel()
        Me.gaWx = New monstermcGuiDll.MRadialGauge()
        Me.lblWx1 = New monstermcGuiDll.MLabel()
        Me.lblWx2 = New monstermcGuiDll.MLabel()
        Me.lblWx3 = New monstermcGuiDll.MLabel()
        Me.wxd0 = New monstermcGuiDll.MLabel()
        Me.wxd1 = New monstermcGuiDll.MLabel()
        Me.wxd2 = New monstermcGuiDll.MLabel()
        Me.cardPv = New monstermcGuiDll.MShadowPanel()
        Me.lblPvT = New monstermcGuiDll.MLabel()
        Me.lblPvN = New monstermcGuiDll.MLabel()
        Me.lblPvS = New monstermcGuiDll.MLabel()
        Me.lblPv0 = New monstermcGuiDll.MLabel()
        Me.swPv0 = New monstermcGuiDll.MToggleSwitch()
        Me.lblPv1 = New monstermcGuiDll.MLabel()
        Me.swPv1 = New monstermcGuiDll.MToggleSwitch()
        Me.lblPv2 = New monstermcGuiDll.MLabel()
        Me.swPv2 = New monstermcGuiDll.MToggleSwitch()
        Me.cardDlb = New monstermcGuiDll.MShadowPanel()
        Me.dlBrowser = New monstermcGuiDll.MDownloadButton()
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.bg.SuspendLayout()
        Me.header.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.rail.SuspendLayout()
        Me.nc0.SuspendLayout()
        Me.nc1.SuspendLayout()
        Me.nc2.SuspendLayout()
        Me.banner.SuspendLayout()
        Me.cardWx.SuspendLayout()
        Me.cardPv.SuspendLayout()
        Me.cardDlb.SuspendLayout()
        Me.SuspendLayout()
        '
        'bg
        '
        Me.bg.Controls.Add(Me.header)
        Me.bg.Controls.Add(Me.pnlRoot)
        Me.bg.BorderRadius = 0
        Me.bg.Dock = System.Windows.Forms.DockStyle.Fill
        Me.bg.EndColor = System.Drawing.Color.FromArgb(255, 243, 250)
        Me.bg.GradientAngle = 135.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Size = New System.Drawing.Size(1360, 820)
        Me.bg.StartColor = System.Drawing.Color.FromArgb(240, 236, 255)
        Me.bg.TabIndex = 0
        '
        'header
        '
        Me.header.Controls.Add(Me.tab0)
        Me.header.Controls.Add(Me.tab1)
        Me.header.Controls.Add(Me.tab2)
        Me.header.Controls.Add(Me.tab3)
        Me.header.Controls.Add(Me.btnNewTab)
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.Controls.Add(Me.btnBack)
        Me.header.Controls.Add(Me.btnFwd)
        Me.header.Controls.Add(Me.btnReload)
        Me.header.Controls.Add(Me.txtAddress)
        Me.header.Controls.Add(Me.btnStar)
        Me.header.Controls.Add(Me.btnDown)
        Me.header.Controls.Add(Me.btnMenu)
        Me.header.Controls.Add(Me.btnProfile)
        Me.header.Controls.Add(Me.bm0)
        Me.header.Controls.Add(Me.bm1)
        Me.header.Controls.Add(Me.bm2)
        Me.header.Controls.Add(Me.bm3)
        Me.header.Controls.Add(Me.bm4)
        Me.header.Controls.Add(Me.bm5)
        Me.header.Controls.Add(Me.bm6)
        Me.header.Controls.Add(Me.pbLoad)
        Me.header.BorderRadius = 0
        Me.header.BorderThickness = 0
        Me.header.Elevation = 3
        Me.header.FillColor = System.Drawing.Color.FromArgb(38, 22, 84)
        Me.header.FillGradientColor = System.Drawing.Color.FromArgb(56, 28, 118)
        Me.header.GradientAngle = 30.0!
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.ShadowSize = 10
        Me.header.ShowShadow = True
        Me.header.Size = New System.Drawing.Size(1360, 130)
        Me.header.TabIndex = 0
        '
        'tab0
        '
        Me.tab0.BorderRadius = 12
        Me.tab0.Checkable = True
        Me.tab0.FillColor = System.Drawing.Color.FromArgb(64, 40, 128)
        Me.tab0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.tab0.ForeColor = System.Drawing.Color.White
        Me.tab0.HoverColor = System.Drawing.Color.FromArgb(84, 56, 156)
        Me.tab0.Location = New System.Drawing.Point(20, 10)
        Me.tab0.Name = "tab0"
        Me.tab0.PressedColor = System.Drawing.Color.FromArgb(52, 32, 106)
        Me.tab0.Selected = True
        Me.tab0.SelectedFillColor = System.Drawing.Color.FromArgb(246, 243, 255)
        Me.tab0.SelectedTextColor = System.Drawing.Color.FromArgb(30, 27, 60)
        Me.tab0.Size = New System.Drawing.Size(150, 32)
        Me.tab0.TabIndex = 0
        Me.tab0.Text = "Start page"
        '
        'tab1
        '
        Me.tab1.BorderRadius = 12
        Me.tab1.Checkable = True
        Me.tab1.FillColor = System.Drawing.Color.FromArgb(64, 40, 128)
        Me.tab1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.tab1.ForeColor = System.Drawing.Color.White
        Me.tab1.HoverColor = System.Drawing.Color.FromArgb(84, 56, 156)
        Me.tab1.Location = New System.Drawing.Point(178, 10)
        Me.tab1.Name = "tab1"
        Me.tab1.PressedColor = System.Drawing.Color.FromArgb(52, 32, 106)
        Me.tab1.Selected = False
        Me.tab1.SelectedFillColor = System.Drawing.Color.FromArgb(246, 243, 255)
        Me.tab1.SelectedTextColor = System.Drawing.Color.FromArgb(30, 27, 60)
        Me.tab1.Size = New System.Drawing.Size(150, 32)
        Me.tab1.TabIndex = 1
        Me.tab1.Text = "GitHub"
        '
        'tab2
        '
        Me.tab2.BorderRadius = 12
        Me.tab2.Checkable = True
        Me.tab2.FillColor = System.Drawing.Color.FromArgb(64, 40, 128)
        Me.tab2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.tab2.ForeColor = System.Drawing.Color.White
        Me.tab2.HoverColor = System.Drawing.Color.FromArgb(84, 56, 156)
        Me.tab2.Location = New System.Drawing.Point(336, 10)
        Me.tab2.Name = "tab2"
        Me.tab2.PressedColor = System.Drawing.Color.FromArgb(52, 32, 106)
        Me.tab2.Selected = False
        Me.tab2.SelectedFillColor = System.Drawing.Color.FromArgb(246, 243, 255)
        Me.tab2.SelectedTextColor = System.Drawing.Color.FromArgb(30, 27, 60)
        Me.tab2.Size = New System.Drawing.Size(150, 32)
        Me.tab2.TabIndex = 2
        Me.tab2.Text = "Inbox  (3)"
        '
        'tab3
        '
        Me.tab3.BorderRadius = 12
        Me.tab3.Checkable = True
        Me.tab3.FillColor = System.Drawing.Color.FromArgb(64, 40, 128)
        Me.tab3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.tab3.ForeColor = System.Drawing.Color.White
        Me.tab3.HoverColor = System.Drawing.Color.FromArgb(84, 56, 156)
        Me.tab3.Location = New System.Drawing.Point(494, 10)
        Me.tab3.Name = "tab3"
        Me.tab3.PressedColor = System.Drawing.Color.FromArgb(52, 32, 106)
        Me.tab3.Selected = False
        Me.tab3.SelectedFillColor = System.Drawing.Color.FromArgb(246, 243, 255)
        Me.tab3.SelectedTextColor = System.Drawing.Color.FromArgb(30, 27, 60)
        Me.tab3.Size = New System.Drawing.Size(150, 32)
        Me.tab3.TabIndex = 3
        Me.tab3.Text = "Design docs"
        '
        'btnNewTab
        '
        Me.btnNewTab.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.btnNewTab.ForeColor = System.Drawing.Color.White
        Me.btnNewTab.Location = New System.Drawing.Point(652, 8)
        Me.btnNewTab.Name = "btnNewTab"
        Me.btnNewTab.PlaceholderColor = System.Drawing.Color.FromArgb(66, 40, 128)
        Me.btnNewTab.RingColor = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.btnNewTab.RingColor2 = System.Drawing.Color.FromArgb(124, 58, 237)
        Me.btnNewTab.RingThickness = 2
        Me.btnNewTab.Size = New System.Drawing.Size(36, 36)
        Me.btnNewTab.TabIndex = 4
        Me.btnNewTab.Text = "+"
        '
        'ctlBox
        '
        Me.ctlBox.BoxStyle = monstermcGuiDll.MControlBoxStyle.Circles
        Me.ctlBox.Location = New System.Drawing.Point(1210, 4)
        Me.ctlBox.Name = "ctlBox"
        Me.ctlBox.ShowMaximize = False
        Me.ctlBox.Size = New System.Drawing.Size(140, 40)
        Me.ctlBox.TabIndex = 5
        '
        'btnBack
        '
        Me.btnBack.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnBack.ForeColor = System.Drawing.Color.White
        Me.btnBack.Location = New System.Drawing.Point(20, 52)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.PlaceholderColor = System.Drawing.Color.FromArgb(66, 40, 128)
        Me.btnBack.RingColor = System.Drawing.Color.FromArgb(150, 120, 230)
        Me.btnBack.RingColor2 = System.Drawing.Color.FromArgb(150, 120, 230)
        Me.btnBack.RingThickness = 2
        Me.btnBack.Size = New System.Drawing.Size(38, 38)
        Me.btnBack.TabIndex = 6
        Me.btnBack.Text = "<"
        '
        'btnFwd
        '
        Me.btnFwd.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnFwd.ForeColor = System.Drawing.Color.White
        Me.btnFwd.Location = New System.Drawing.Point(66, 52)
        Me.btnFwd.Name = "btnFwd"
        Me.btnFwd.PlaceholderColor = System.Drawing.Color.FromArgb(66, 40, 128)
        Me.btnFwd.RingColor = System.Drawing.Color.FromArgb(150, 120, 230)
        Me.btnFwd.RingColor2 = System.Drawing.Color.FromArgb(150, 120, 230)
        Me.btnFwd.RingThickness = 2
        Me.btnFwd.Size = New System.Drawing.Size(38, 38)
        Me.btnFwd.TabIndex = 7
        Me.btnFwd.Text = ">"
        '
        'btnReload
        '
        Me.btnReload.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnReload.ForeColor = System.Drawing.Color.White
        Me.btnReload.Location = New System.Drawing.Point(112, 52)
        Me.btnReload.Name = "btnReload"
        Me.btnReload.PlaceholderColor = System.Drawing.Color.FromArgb(66, 40, 128)
        Me.btnReload.RingColor = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.btnReload.RingColor2 = System.Drawing.Color.FromArgb(124, 58, 237)
        Me.btnReload.RingThickness = 2
        Me.btnReload.Size = New System.Drawing.Size(38, 38)
        Me.btnReload.TabIndex = 8
        Me.btnReload.Text = "R"
        '
        'txtAddress
        '
        Me.txtAddress.CornerRadius = 21
        Me.txtAddress.FillColor = System.Drawing.Color.FromArgb(250, 248, 255)
        Me.txtAddress.FocusGlow = True
        Me.txtAddress.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtAddress.ForeColor = System.Drawing.Color.FromArgb(30, 27, 60)
        Me.txtAddress.LeftIcon = monstermcGuiDll.MTextIcon.Lock
        Me.txtAddress.Location = New System.Drawing.Point(164, 50)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.PlaceholderText = "Search or enter address"
        Me.txtAddress.Preset = monstermcGuiDll.MTextBoxPreset.Light
        Me.txtAddress.ShowClearButton = True
        Me.txtAddress.Size = New System.Drawing.Size(900, 42)
        Me.txtAddress.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtAddress.TabIndex = 9
        Me.txtAddress.Text = "nova://start"
        '
        'btnStar
        '
        Me.btnStar.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.btnStar.ForeColor = System.Drawing.Color.White
        Me.btnStar.Location = New System.Drawing.Point(1076, 52)
        Me.btnStar.Name = "btnStar"
        Me.btnStar.PlaceholderColor = System.Drawing.Color.FromArgb(66, 40, 128)
        Me.btnStar.RingColor = System.Drawing.Color.FromArgb(250, 204, 21)
        Me.btnStar.RingColor2 = System.Drawing.Color.FromArgb(251, 146, 60)
        Me.btnStar.RingThickness = 2
        Me.btnStar.Size = New System.Drawing.Size(38, 38)
        Me.btnStar.TabIndex = 10
        Me.btnStar.Text = "Fav"
        '
        'btnDown
        '
        Me.btnDown.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnDown.ForeColor = System.Drawing.Color.White
        Me.btnDown.Location = New System.Drawing.Point(1122, 52)
        Me.btnDown.Name = "btnDown"
        Me.btnDown.PlaceholderColor = System.Drawing.Color.FromArgb(66, 40, 128)
        Me.btnDown.RingColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.btnDown.RingColor2 = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.btnDown.RingThickness = 2
        Me.btnDown.Size = New System.Drawing.Size(38, 38)
        Me.btnDown.TabIndex = 11
        Me.btnDown.Text = "Dl"
        '
        'btnMenu
        '
        Me.btnMenu.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnMenu.ForeColor = System.Drawing.Color.White
        Me.btnMenu.Location = New System.Drawing.Point(1168, 52)
        Me.btnMenu.Name = "btnMenu"
        Me.btnMenu.PlaceholderColor = System.Drawing.Color.FromArgb(66, 40, 128)
        Me.btnMenu.RingColor = System.Drawing.Color.FromArgb(150, 120, 230)
        Me.btnMenu.RingColor2 = System.Drawing.Color.FromArgb(150, 120, 230)
        Me.btnMenu.RingThickness = 2
        Me.btnMenu.Size = New System.Drawing.Size(38, 38)
        Me.btnMenu.TabIndex = 12
        Me.btnMenu.Text = "..."
        '
        'btnProfile
        '
        Me.btnProfile.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnProfile.ForeColor = System.Drawing.Color.White
        Me.btnProfile.Location = New System.Drawing.Point(1214, 52)
        Me.btnProfile.Name = "btnProfile"
        Me.btnProfile.PlaceholderColor = System.Drawing.Color.FromArgb(66, 40, 128)
        Me.btnProfile.RingColor = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.btnProfile.RingColor2 = System.Drawing.Color.FromArgb(124, 58, 237)
        Me.btnProfile.RingThickness = 2
        Me.btnProfile.Size = New System.Drawing.Size(38, 38)
        Me.btnProfile.TabIndex = 13
        Me.btnProfile.Text = "AM"
        '
        'bm0
        '
        Me.bm0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.bm0.LinkColor = System.Drawing.Color.FromArgb(214, 204, 255)
        Me.bm0.LinkHoverColor = System.Drawing.Color.White
        Me.bm0.Location = New System.Drawing.Point(24, 98)
        Me.bm0.Name = "bm0"
        Me.bm0.OpenUrlOnClick = False
        Me.bm0.Size = New System.Drawing.Size(96, 24)
        Me.bm0.TabIndex = 14
        Me.bm0.Text = "Mail"
        Me.bm0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.bm0.WholeTextLink = True
        '
        'bm1
        '
        Me.bm1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.bm1.LinkColor = System.Drawing.Color.FromArgb(214, 204, 255)
        Me.bm1.LinkHoverColor = System.Drawing.Color.White
        Me.bm1.Location = New System.Drawing.Point(128, 98)
        Me.bm1.Name = "bm1"
        Me.bm1.OpenUrlOnClick = False
        Me.bm1.Size = New System.Drawing.Size(96, 24)
        Me.bm1.TabIndex = 15
        Me.bm1.Text = "Calendar"
        Me.bm1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.bm1.WholeTextLink = True
        '
        'bm2
        '
        Me.bm2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.bm2.LinkColor = System.Drawing.Color.FromArgb(214, 204, 255)
        Me.bm2.LinkHoverColor = System.Drawing.Color.White
        Me.bm2.Location = New System.Drawing.Point(232, 98)
        Me.bm2.Name = "bm2"
        Me.bm2.OpenUrlOnClick = False
        Me.bm2.Size = New System.Drawing.Size(96, 24)
        Me.bm2.TabIndex = 16
        Me.bm2.Text = "GitHub"
        Me.bm2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.bm2.WholeTextLink = True
        '
        'bm3
        '
        Me.bm3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.bm3.LinkColor = System.Drawing.Color.FromArgb(214, 204, 255)
        Me.bm3.LinkHoverColor = System.Drawing.Color.White
        Me.bm3.Location = New System.Drawing.Point(336, 98)
        Me.bm3.Name = "bm3"
        Me.bm3.OpenUrlOnClick = False
        Me.bm3.Size = New System.Drawing.Size(96, 24)
        Me.bm3.TabIndex = 17
        Me.bm3.Text = "News"
        Me.bm3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.bm3.WholeTextLink = True
        '
        'bm4
        '
        Me.bm4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.bm4.LinkColor = System.Drawing.Color.FromArgb(214, 204, 255)
        Me.bm4.LinkHoverColor = System.Drawing.Color.White
        Me.bm4.Location = New System.Drawing.Point(440, 98)
        Me.bm4.Name = "bm4"
        Me.bm4.OpenUrlOnClick = False
        Me.bm4.Size = New System.Drawing.Size(96, 24)
        Me.bm4.TabIndex = 18
        Me.bm4.Text = "Maps"
        Me.bm4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.bm4.WholeTextLink = True
        '
        'bm5
        '
        Me.bm5.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.bm5.LinkColor = System.Drawing.Color.FromArgb(214, 204, 255)
        Me.bm5.LinkHoverColor = System.Drawing.Color.White
        Me.bm5.Location = New System.Drawing.Point(544, 98)
        Me.bm5.Name = "bm5"
        Me.bm5.OpenUrlOnClick = False
        Me.bm5.Size = New System.Drawing.Size(96, 24)
        Me.bm5.TabIndex = 19
        Me.bm5.Text = "Music"
        Me.bm5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.bm5.WholeTextLink = True
        '
        'bm6
        '
        Me.bm6.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.bm6.LinkColor = System.Drawing.Color.FromArgb(214, 204, 255)
        Me.bm6.LinkHoverColor = System.Drawing.Color.White
        Me.bm6.Location = New System.Drawing.Point(648, 98)
        Me.bm6.Name = "bm6"
        Me.bm6.OpenUrlOnClick = False
        Me.bm6.Size = New System.Drawing.Size(96, 24)
        Me.bm6.TabIndex = 20
        Me.bm6.Text = "Shop"
        Me.bm6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.bm6.WholeTextLink = True
        '
        'pbLoad
        '
        Me.pbLoad.BarColor = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.pbLoad.BarGradientColor = System.Drawing.Color.FromArgb(124, 58, 237)
        Me.pbLoad.BorderRadius = 0
        Me.pbLoad.Location = New System.Drawing.Point(0, 126)
        Me.pbLoad.Name = "pbLoad"
        Me.pbLoad.Shimmer = True
        Me.pbLoad.Size = New System.Drawing.Size(1360, 4)
        Me.pbLoad.TabIndex = 21
        Me.pbLoad.TrackColor = System.Drawing.Color.FromArgb(56, 28, 118)
        Me.pbLoad.Value = 64.0!
        '
        'pnlRoot
        '
        Me.pnlRoot.Controls.Add(Me.rail)
        Me.pnlRoot.Controls.Add(Me.lblHello)
        Me.pnlRoot.Controls.Add(Me.lblDate)
        Me.pnlRoot.Controls.Add(Me.lblClock)
        Me.pnlRoot.Controls.Add(Me.txtSearch)
        Me.pnlRoot.Controls.Add(Me.btnSearch)
        Me.pnlRoot.Controls.Add(Me.dial0)
        Me.pnlRoot.Controls.Add(Me.dial1)
        Me.pnlRoot.Controls.Add(Me.dial2)
        Me.pnlRoot.Controls.Add(Me.dial3)
        Me.pnlRoot.Controls.Add(Me.dial4)
        Me.pnlRoot.Controls.Add(Me.dial5)
        Me.pnlRoot.Controls.Add(Me.dial6)
        Me.pnlRoot.Controls.Add(Me.dial7)
        Me.pnlRoot.Controls.Add(Me.nc0)
        Me.pnlRoot.Controls.Add(Me.nc1)
        Me.pnlRoot.Controls.Add(Me.nc2)
        Me.pnlRoot.Controls.Add(Me.banner)
        Me.pnlRoot.Controls.Add(Me.cardWx)
        Me.pnlRoot.Controls.Add(Me.cardPv)
        Me.pnlRoot.Controls.Add(Me.cardDlb)
        Me.pnlRoot.BorderRadius = 0
        Me.pnlRoot.FillColor = System.Drawing.Color.Transparent
        Me.pnlRoot.Location = New System.Drawing.Point(0, 130)
        Me.pnlRoot.Name = "pnlRoot"
        Me.pnlRoot.Size = New System.Drawing.Size(1360, 690)
        Me.pnlRoot.TabIndex = 1
        '
        'rail
        '
        Me.rail.Controls.Add(Me.nav0)
        Me.rail.Controls.Add(Me.nav1)
        Me.rail.Controls.Add(Me.nav2)
        Me.rail.Controls.Add(Me.nav3)
        Me.rail.Controls.Add(Me.nav4)
        Me.rail.Controls.Add(Me.navSet)
        Me.rail.BorderRadius = 0
        Me.rail.BorderThickness = 0
        Me.rail.FillColor = System.Drawing.Color.FromArgb(38, 22, 84)
        Me.rail.FillGradientColor = System.Drawing.Color.FromArgb(30, 16, 70)
        Me.rail.GradientAngle = 30.0!
        Me.rail.Location = New System.Drawing.Point(0, 0)
        Me.rail.Name = "rail"
        Me.rail.Size = New System.Drawing.Size(64, 690)
        Me.rail.TabIndex = 0
        '
        'nav0
        '
        Me.nav0.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.nav0.ForeColor = System.Drawing.Color.White
        Me.nav0.Location = New System.Drawing.Point(10, 16)
        Me.nav0.Name = "nav0"
        Me.nav0.PlaceholderColor = System.Drawing.Color.FromArgb(66, 40, 128)
        Me.nav0.RingColor = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.nav0.RingColor2 = System.Drawing.Color.FromArgb(124, 58, 237)
        Me.nav0.RingThickness = 2
        Me.nav0.Size = New System.Drawing.Size(44, 44)
        Me.nav0.TabIndex = 0
        Me.nav0.Text = "Home"
        '
        'nav1
        '
        Me.nav1.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.nav1.ForeColor = System.Drawing.Color.White
        Me.nav1.Location = New System.Drawing.Point(10, 72)
        Me.nav1.Name = "nav1"
        Me.nav1.PlaceholderColor = System.Drawing.Color.FromArgb(66, 40, 128)
        Me.nav1.RingColor = System.Drawing.Color.FromArgb(110, 84, 180)
        Me.nav1.RingColor2 = System.Drawing.Color.FromArgb(110, 84, 180)
        Me.nav1.RingThickness = 2
        Me.nav1.Size = New System.Drawing.Size(44, 44)
        Me.nav1.TabIndex = 1
        Me.nav1.Text = "Hist"
        '
        'nav2
        '
        Me.nav2.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.nav2.ForeColor = System.Drawing.Color.White
        Me.nav2.Location = New System.Drawing.Point(10, 128)
        Me.nav2.Name = "nav2"
        Me.nav2.PlaceholderColor = System.Drawing.Color.FromArgb(66, 40, 128)
        Me.nav2.RingColor = System.Drawing.Color.FromArgb(110, 84, 180)
        Me.nav2.RingColor2 = System.Drawing.Color.FromArgb(110, 84, 180)
        Me.nav2.RingThickness = 2
        Me.nav2.Size = New System.Drawing.Size(44, 44)
        Me.nav2.TabIndex = 2
        Me.nav2.Text = "Book"
        '
        'nav3
        '
        Me.nav3.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.nav3.ForeColor = System.Drawing.Color.White
        Me.nav3.Location = New System.Drawing.Point(10, 184)
        Me.nav3.Name = "nav3"
        Me.nav3.PlaceholderColor = System.Drawing.Color.FromArgb(66, 40, 128)
        Me.nav3.RingColor = System.Drawing.Color.FromArgb(110, 84, 180)
        Me.nav3.RingColor2 = System.Drawing.Color.FromArgb(110, 84, 180)
        Me.nav3.RingThickness = 2
        Me.nav3.Size = New System.Drawing.Size(44, 44)
        Me.nav3.TabIndex = 3
        Me.nav3.Text = "Down"
        '
        'nav4
        '
        Me.nav4.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.nav4.ForeColor = System.Drawing.Color.White
        Me.nav4.Location = New System.Drawing.Point(10, 240)
        Me.nav4.Name = "nav4"
        Me.nav4.PlaceholderColor = System.Drawing.Color.FromArgb(66, 40, 128)
        Me.nav4.RingColor = System.Drawing.Color.FromArgb(110, 84, 180)
        Me.nav4.RingColor2 = System.Drawing.Color.FromArgb(110, 84, 180)
        Me.nav4.RingThickness = 2
        Me.nav4.Size = New System.Drawing.Size(44, 44)
        Me.nav4.TabIndex = 4
        Me.nav4.Text = "Ext"
        '
        'navSet
        '
        Me.navSet.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.navSet.ForeColor = System.Drawing.Color.White
        Me.navSet.Location = New System.Drawing.Point(10, 626)
        Me.navSet.Name = "navSet"
        Me.navSet.PlaceholderColor = System.Drawing.Color.FromArgb(66, 40, 128)
        Me.navSet.RingColor = System.Drawing.Color.FromArgb(110, 84, 180)
        Me.navSet.RingColor2 = System.Drawing.Color.FromArgb(110, 84, 180)
        Me.navSet.RingThickness = 2
        Me.navSet.Size = New System.Drawing.Size(44, 44)
        Me.navSet.TabIndex = 5
        Me.navSet.Text = "Set"
        '
        'lblHello
        '
        Me.lblHello.AutoSize = False
        Me.lblHello.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold)
        Me.lblHello.ForeColor = System.Drawing.Color.FromArgb(30, 27, 60)
        Me.lblHello.Location = New System.Drawing.Point(92, 14)
        Me.lblHello.Name = "lblHello"
        Me.lblHello.Size = New System.Drawing.Size(560, 40)
        Me.lblHello.TabIndex = 1
        Me.lblHello.Text = "Good evening, Alex"
        Me.lblHello.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblDate
        '
        Me.lblDate.AutoSize = False
        Me.lblDate.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblDate.ForeColor = System.Drawing.Color.FromArgb(112, 106, 150)
        Me.lblDate.Location = New System.Drawing.Point(92, 52)
        Me.lblDate.Name = "lblDate"
        Me.lblDate.Size = New System.Drawing.Size(400, 22)
        Me.lblDate.TabIndex = 2
        Me.lblDate.Text = "Monday, 30 November  -  Amman"
        Me.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblClock
        '
        Me.lblClock.AutoSize = False
        Me.lblClock.Font = New System.Drawing.Font("Segoe UI", 34.0!, System.Drawing.FontStyle.Bold)
        Me.lblClock.ForeColor = System.Drawing.Color.FromArgb(124, 58, 237)
        Me.lblClock.Location = New System.Drawing.Point(1040, 10)
        Me.lblClock.Name = "lblClock"
        Me.lblClock.Size = New System.Drawing.Size(290, 58)
        Me.lblClock.TabIndex = 3
        Me.lblClock.Text = "21:47"
        Me.lblClock.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblClock.TextGradientColor = System.Drawing.Color.FromArgb(236, 72, 153)
        '
        'txtSearch
        '
        Me.txtSearch.CornerRadius = 27
        Me.txtSearch.FillColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.txtSearch.FocusGlow = True
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtSearch.ForeColor = System.Drawing.Color.FromArgb(30, 27, 60)
        Me.txtSearch.LeftIcon = monstermcGuiDll.MTextIcon.Search
        Me.txtSearch.Location = New System.Drawing.Point(92, 86)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.PlaceholderText = "Search the web or type a URL"
        Me.txtSearch.Preset = monstermcGuiDll.MTextBoxPreset.Light
        Me.txtSearch.Size = New System.Drawing.Size(780, 54)
        Me.txtSearch.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtSearch.TabIndex = 4
        '
        'btnSearch
        '
        Me.btnSearch.BorderRadius = 27
        Me.btnSearch.FillColor = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.btnSearch.FillColor2 = System.Drawing.Color.FromArgb(124, 58, 237)
        Me.btnSearch.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnSearch.ForeColor = System.Drawing.Color.White
        Me.btnSearch.HoverColor = System.Drawing.Color.FromArgb(244, 114, 182)
        Me.btnSearch.HoverColor2 = System.Drawing.Color.FromArgb(150, 100, 250)
        Me.btnSearch.Location = New System.Drawing.Point(884, 86)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.PressedColor = System.Drawing.Color.FromArgb(200, 50, 125)
        Me.btnSearch.PressedColor2 = System.Drawing.Color.FromArgb(100, 40, 210)
        Me.btnSearch.Size = New System.Drawing.Size(130, 54)
        Me.btnSearch.TabIndex = 5
        Me.btnSearch.Text = "Search"
        '
        'dial0
        '
        Me.dial0.BorderRadius = 18
        Me.dial0.FillColor = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.dial0.FillColor2 = System.Drawing.Color.FromArgb(251, 113, 133)
        Me.dial0.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.dial0.ForeColor = System.Drawing.Color.White
        Me.dial0.GradientAngle = 45.0!
        Me.dial0.HoverColor = System.Drawing.Color.FromArgb(251, 113, 133)
        Me.dial0.HoverColor2 = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.dial0.Location = New System.Drawing.Point(92, 164)
        Me.dial0.Name = "dial0"
        Me.dial0.Size = New System.Drawing.Size(105, 86)
        Me.dial0.TabIndex = 6
        Me.dial0.Text = "Mail"
        Me.dial0.TileSize = monstermcGuiDll.MTileSize.Custom
        '
        'dial1
        '
        Me.dial1.BorderRadius = 18
        Me.dial1.FillColor = System.Drawing.Color.FromArgb(124, 58, 237)
        Me.dial1.FillColor2 = System.Drawing.Color.FromArgb(168, 85, 247)
        Me.dial1.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.dial1.ForeColor = System.Drawing.Color.White
        Me.dial1.GradientAngle = 45.0!
        Me.dial1.HoverColor = System.Drawing.Color.FromArgb(168, 85, 247)
        Me.dial1.HoverColor2 = System.Drawing.Color.FromArgb(124, 58, 237)
        Me.dial1.Location = New System.Drawing.Point(207, 164)
        Me.dial1.Name = "dial1"
        Me.dial1.Size = New System.Drawing.Size(105, 86)
        Me.dial1.TabIndex = 7
        Me.dial1.Text = "Calendar"
        Me.dial1.TileSize = monstermcGuiDll.MTileSize.Custom
        '
        'dial2
        '
        Me.dial2.BorderRadius = 18
        Me.dial2.FillColor = System.Drawing.Color.FromArgb(51, 65, 85)
        Me.dial2.FillColor2 = System.Drawing.Color.FromArgb(30, 41, 59)
        Me.dial2.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.dial2.ForeColor = System.Drawing.Color.White
        Me.dial2.GradientAngle = 45.0!
        Me.dial2.HoverColor = System.Drawing.Color.FromArgb(30, 41, 59)
        Me.dial2.HoverColor2 = System.Drawing.Color.FromArgb(51, 65, 85)
        Me.dial2.Location = New System.Drawing.Point(322, 164)
        Me.dial2.Name = "dial2"
        Me.dial2.Size = New System.Drawing.Size(105, 86)
        Me.dial2.TabIndex = 8
        Me.dial2.Text = "GitHub"
        Me.dial2.TileSize = monstermcGuiDll.MTileSize.Custom
        '
        'dial3
        '
        Me.dial3.BorderRadius = 18
        Me.dial3.FillColor = System.Drawing.Color.FromArgb(14, 165, 233)
        Me.dial3.FillColor2 = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.dial3.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.dial3.ForeColor = System.Drawing.Color.White
        Me.dial3.GradientAngle = 45.0!
        Me.dial3.HoverColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.dial3.HoverColor2 = System.Drawing.Color.FromArgb(14, 165, 233)
        Me.dial3.Location = New System.Drawing.Point(437, 164)
        Me.dial3.Name = "dial3"
        Me.dial3.Size = New System.Drawing.Size(105, 86)
        Me.dial3.TabIndex = 9
        Me.dial3.Text = "News"
        Me.dial3.TileSize = monstermcGuiDll.MTileSize.Custom
        '
        'dial4
        '
        Me.dial4.BorderRadius = 18
        Me.dial4.FillColor = System.Drawing.Color.FromArgb(16, 185, 129)
        Me.dial4.FillColor2 = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.dial4.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.dial4.ForeColor = System.Drawing.Color.White
        Me.dial4.GradientAngle = 45.0!
        Me.dial4.HoverColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.dial4.HoverColor2 = System.Drawing.Color.FromArgb(16, 185, 129)
        Me.dial4.Location = New System.Drawing.Point(552, 164)
        Me.dial4.Name = "dial4"
        Me.dial4.Size = New System.Drawing.Size(105, 86)
        Me.dial4.TabIndex = 10
        Me.dial4.Text = "Maps"
        Me.dial4.TileSize = monstermcGuiDll.MTileSize.Custom
        '
        'dial5
        '
        Me.dial5.BorderRadius = 18
        Me.dial5.FillColor = System.Drawing.Color.FromArgb(249, 115, 22)
        Me.dial5.FillColor2 = System.Drawing.Color.FromArgb(251, 146, 60)
        Me.dial5.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.dial5.ForeColor = System.Drawing.Color.White
        Me.dial5.GradientAngle = 45.0!
        Me.dial5.HoverColor = System.Drawing.Color.FromArgb(251, 146, 60)
        Me.dial5.HoverColor2 = System.Drawing.Color.FromArgb(249, 115, 22)
        Me.dial5.Location = New System.Drawing.Point(667, 164)
        Me.dial5.Name = "dial5"
        Me.dial5.Size = New System.Drawing.Size(105, 86)
        Me.dial5.TabIndex = 11
        Me.dial5.Text = "Music"
        Me.dial5.TileSize = monstermcGuiDll.MTileSize.Custom
        '
        'dial6
        '
        Me.dial6.BorderRadius = 18
        Me.dial6.FillColor = System.Drawing.Color.FromArgb(234, 179, 8)
        Me.dial6.FillColor2 = System.Drawing.Color.FromArgb(250, 204, 21)
        Me.dial6.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.dial6.ForeColor = System.Drawing.Color.White
        Me.dial6.GradientAngle = 45.0!
        Me.dial6.HoverColor = System.Drawing.Color.FromArgb(250, 204, 21)
        Me.dial6.HoverColor2 = System.Drawing.Color.FromArgb(234, 179, 8)
        Me.dial6.Location = New System.Drawing.Point(782, 164)
        Me.dial6.Name = "dial6"
        Me.dial6.Size = New System.Drawing.Size(105, 86)
        Me.dial6.TabIndex = 12
        Me.dial6.Text = "Photos"
        Me.dial6.TileSize = monstermcGuiDll.MTileSize.Custom
        '
        'dial7
        '
        Me.dial7.BorderRadius = 18
        Me.dial7.FillColor = System.Drawing.Color.FromArgb(244, 63, 94)
        Me.dial7.FillColor2 = System.Drawing.Color.FromArgb(251, 113, 133)
        Me.dial7.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.dial7.ForeColor = System.Drawing.Color.White
        Me.dial7.GradientAngle = 45.0!
        Me.dial7.HoverColor = System.Drawing.Color.FromArgb(251, 113, 133)
        Me.dial7.HoverColor2 = System.Drawing.Color.FromArgb(244, 63, 94)
        Me.dial7.Location = New System.Drawing.Point(897, 164)
        Me.dial7.Name = "dial7"
        Me.dial7.Size = New System.Drawing.Size(105, 86)
        Me.dial7.TabIndex = 13
        Me.dial7.Text = "Shop"
        Me.dial7.TileSize = monstermcGuiDll.MTileSize.Custom
        '
        'nc0
        '
        Me.nc0.Controls.Add(Me.cv0)
        Me.nc0.Controls.Add(Me.ct0)
        Me.nc0.Controls.Add(Me.nt0)
        Me.nc0.Controls.Add(Me.nm0)
        Me.nc0.Controls.Add(Me.nh0)
        Me.nc0.Controls.Add(Me.rt0)
        Me.nc0.BorderColor = System.Drawing.Color.FromArgb(232, 226, 248)
        Me.nc0.BorderWidth = 1
        Me.nc0.CornerRadius = 18
        Me.nc0.FillColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.nc0.Location = New System.Drawing.Point(84, 274)
        Me.nc0.Name = "nc0"
        Me.nc0.Preset = monstermcGuiDll.MShadowPanelPreset.Card
        Me.nc0.ShadowColor = System.Drawing.Color.FromArgb(70, 40, 140)
        Me.nc0.ShadowOffsetY = 4
        Me.nc0.ShadowOpacity = 20
        Me.nc0.ShadowSize = 8
        Me.nc0.ShadowSpread = 0
        Me.nc0.Size = New System.Drawing.Size(316, 316)
        Me.nc0.TabIndex = 14
        '
        'cv0
        '
        Me.cv0.BorderRadius = 14
        Me.cv0.BorderThickness = 0
        Me.cv0.FillColor = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.cv0.FillGradientColor = System.Drawing.Color.FromArgb(251, 146, 60)
        Me.cv0.GradientAngle = 30.0!
        Me.cv0.Location = New System.Drawing.Point(20, 16)
        Me.cv0.Name = "cv0"
        Me.cv0.Size = New System.Drawing.Size(276, 128)
        Me.cv0.TabIndex = 0
        '
        'ct0
        '
        Me.ct0.AutoSize = False
        Me.ct0.BackGradientColor = System.Drawing.Color.FromArgb(30, 27, 60)
        Me.ct0.BorderRadius = 11
        Me.ct0.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.ct0.ForeColor = System.Drawing.Color.White
        Me.ct0.Location = New System.Drawing.Point(32, 28)
        Me.ct0.Name = "ct0"
        Me.ct0.Size = New System.Drawing.Size(70, 22)
        Me.ct0.TabIndex = 1
        Me.ct0.Text = "Design"
        Me.ct0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'nt0
        '
        Me.nt0.AutoSize = False
        Me.nt0.Font = New System.Drawing.Font("Segoe UI", 13.0!)
        Me.nt0.ForeColor = System.Drawing.Color.FromArgb(30, 27, 60)
        Me.nt0.Location = New System.Drawing.Point(24, 156)
        Me.nt0.Name = "nt0"
        Me.nt0.Size = New System.Drawing.Size(268, 60)
        Me.nt0.TabIndex = 2
        Me.nt0.Text = "How glass interfaces came back"
        Me.nt0.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.nt0.WordWrap = True
        '
        'nm0
        '
        Me.nm0.AutoSize = False
        Me.nm0.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm0.ForeColor = System.Drawing.Color.FromArgb(112, 106, 150)
        Me.nm0.Location = New System.Drawing.Point(24, 218)
        Me.nm0.Name = "nm0"
        Me.nm0.Size = New System.Drawing.Size(268, 20)
        Me.nm0.TabIndex = 3
        Me.nm0.Text = "The Verge  -  4 min"
        Me.nm0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'nh0
        '
        Me.nh0.ColorHover = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.nh0.ColorNone = System.Drawing.Color.FromArgb(190, 180, 225)
        Me.nh0.CornerRadius = 10
        Me.nh0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.nh0.ForeColor = System.Drawing.Color.FromArgb(30, 27, 60)
        Me.nh0.HoverEffect = monstermcGuiDll.MHoverEffectStyle.SlideFill
        Me.nh0.Location = New System.Drawing.Point(24, 252)
        Me.nh0.Name = "nh0"
        Me.nh0.Size = New System.Drawing.Size(120, 34)
        Me.nh0.TabIndex = 4
        Me.nh0.Text = "Read more"
        Me.nh0.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'rt0
        '
        Me.rt0.EmptyColor = System.Drawing.Color.FromArgb(228, 222, 244)
        Me.rt0.FilledColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.rt0.Location = New System.Drawing.Point(184, 256)
        Me.rt0.MaximumStars = 5
        Me.rt0.Name = "rt0"
        Me.rt0.ShowBorder = False
        Me.rt0.Size = New System.Drawing.Size(100, 26)
        Me.rt0.StarSize = 16
        Me.rt0.TabIndex = 5
        Me.rt0.Value = 4
        '
        'nc1
        '
        Me.nc1.Controls.Add(Me.cv1)
        Me.nc1.Controls.Add(Me.ct1)
        Me.nc1.Controls.Add(Me.nt1)
        Me.nc1.Controls.Add(Me.nm1)
        Me.nc1.Controls.Add(Me.nh1)
        Me.nc1.Controls.Add(Me.rt1)
        Me.nc1.BorderColor = System.Drawing.Color.FromArgb(232, 226, 248)
        Me.nc1.BorderWidth = 1
        Me.nc1.CornerRadius = 18
        Me.nc1.FillColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.nc1.Location = New System.Drawing.Point(400, 274)
        Me.nc1.Name = "nc1"
        Me.nc1.Preset = monstermcGuiDll.MShadowPanelPreset.Card
        Me.nc1.ShadowColor = System.Drawing.Color.FromArgb(70, 40, 140)
        Me.nc1.ShadowOffsetY = 4
        Me.nc1.ShadowOpacity = 20
        Me.nc1.ShadowSize = 8
        Me.nc1.ShadowSpread = 0
        Me.nc1.Size = New System.Drawing.Size(316, 316)
        Me.nc1.TabIndex = 15
        '
        'cv1
        '
        Me.cv1.BorderRadius = 14
        Me.cv1.BorderThickness = 0
        Me.cv1.FillColor = System.Drawing.Color.FromArgb(124, 58, 237)
        Me.cv1.FillGradientColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.cv1.GradientAngle = 30.0!
        Me.cv1.Location = New System.Drawing.Point(20, 16)
        Me.cv1.Name = "cv1"
        Me.cv1.Size = New System.Drawing.Size(276, 128)
        Me.cv1.TabIndex = 0
        '
        'ct1
        '
        Me.ct1.AutoSize = False
        Me.ct1.BackGradientColor = System.Drawing.Color.FromArgb(30, 27, 60)
        Me.ct1.BorderRadius = 11
        Me.ct1.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.ct1.ForeColor = System.Drawing.Color.White
        Me.ct1.Location = New System.Drawing.Point(32, 28)
        Me.ct1.Name = "ct1"
        Me.ct1.Size = New System.Drawing.Size(70, 22)
        Me.ct1.TabIndex = 1
        Me.ct1.Text = "Tech"
        Me.ct1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'nt1
        '
        Me.nt1.AutoSize = False
        Me.nt1.Font = New System.Drawing.Font("Segoe UI", 13.0!)
        Me.nt1.ForeColor = System.Drawing.Color.FromArgb(30, 27, 60)
        Me.nt1.Location = New System.Drawing.Point(24, 156)
        Me.nt1.Name = "nt1"
        Me.nt1.Size = New System.Drawing.Size(268, 60)
        Me.nt1.TabIndex = 2
        Me.nt1.Text = "A faster way to render in .NET"
        Me.nt1.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.nt1.WordWrap = True
        '
        'nm1
        '
        Me.nm1.AutoSize = False
        Me.nm1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm1.ForeColor = System.Drawing.Color.FromArgb(112, 106, 150)
        Me.nm1.Location = New System.Drawing.Point(24, 218)
        Me.nm1.Name = "nm1"
        Me.nm1.Size = New System.Drawing.Size(268, 20)
        Me.nm1.TabIndex = 3
        Me.nm1.Text = "Dev Weekly  -  6 min"
        Me.nm1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'nh1
        '
        Me.nh1.ColorHover = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.nh1.ColorNone = System.Drawing.Color.FromArgb(190, 180, 225)
        Me.nh1.CornerRadius = 10
        Me.nh1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.nh1.ForeColor = System.Drawing.Color.FromArgb(30, 27, 60)
        Me.nh1.HoverEffect = monstermcGuiDll.MHoverEffectStyle.SlideFill
        Me.nh1.Location = New System.Drawing.Point(24, 252)
        Me.nh1.Name = "nh1"
        Me.nh1.Size = New System.Drawing.Size(120, 34)
        Me.nh1.TabIndex = 4
        Me.nh1.Text = "Read more"
        Me.nh1.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'rt1
        '
        Me.rt1.EmptyColor = System.Drawing.Color.FromArgb(228, 222, 244)
        Me.rt1.FilledColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.rt1.Location = New System.Drawing.Point(184, 256)
        Me.rt1.MaximumStars = 5
        Me.rt1.Name = "rt1"
        Me.rt1.ShowBorder = False
        Me.rt1.Size = New System.Drawing.Size(100, 26)
        Me.rt1.StarSize = 16
        Me.rt1.TabIndex = 5
        Me.rt1.Value = 5
        '
        'nc2
        '
        Me.nc2.Controls.Add(Me.cv2)
        Me.nc2.Controls.Add(Me.ct2)
        Me.nc2.Controls.Add(Me.nt2)
        Me.nc2.Controls.Add(Me.nm2)
        Me.nc2.Controls.Add(Me.nh2)
        Me.nc2.Controls.Add(Me.rt2)
        Me.nc2.BorderColor = System.Drawing.Color.FromArgb(232, 226, 248)
        Me.nc2.BorderWidth = 1
        Me.nc2.CornerRadius = 18
        Me.nc2.FillColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.nc2.Location = New System.Drawing.Point(716, 274)
        Me.nc2.Name = "nc2"
        Me.nc2.Preset = monstermcGuiDll.MShadowPanelPreset.Card
        Me.nc2.ShadowColor = System.Drawing.Color.FromArgb(70, 40, 140)
        Me.nc2.ShadowOffsetY = 4
        Me.nc2.ShadowOpacity = 20
        Me.nc2.ShadowSize = 8
        Me.nc2.ShadowSpread = 0
        Me.nc2.Size = New System.Drawing.Size(316, 316)
        Me.nc2.TabIndex = 16
        '
        'cv2
        '
        Me.cv2.BorderRadius = 14
        Me.cv2.BorderThickness = 0
        Me.cv2.FillColor = System.Drawing.Color.FromArgb(16, 185, 129)
        Me.cv2.FillGradientColor = System.Drawing.Color.FromArgb(250, 204, 21)
        Me.cv2.GradientAngle = 30.0!
        Me.cv2.Location = New System.Drawing.Point(20, 16)
        Me.cv2.Name = "cv2"
        Me.cv2.Size = New System.Drawing.Size(276, 128)
        Me.cv2.TabIndex = 0
        '
        'ct2
        '
        Me.ct2.AutoSize = False
        Me.ct2.BackGradientColor = System.Drawing.Color.FromArgb(30, 27, 60)
        Me.ct2.BorderRadius = 11
        Me.ct2.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.ct2.ForeColor = System.Drawing.Color.White
        Me.ct2.Location = New System.Drawing.Point(32, 28)
        Me.ct2.Name = "ct2"
        Me.ct2.Size = New System.Drawing.Size(70, 22)
        Me.ct2.TabIndex = 1
        Me.ct2.Text = "Travel"
        Me.ct2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'nt2
        '
        Me.nt2.AutoSize = False
        Me.nt2.Font = New System.Drawing.Font("Segoe UI", 13.0!)
        Me.nt2.ForeColor = System.Drawing.Color.FromArgb(30, 27, 60)
        Me.nt2.Location = New System.Drawing.Point(24, 156)
        Me.nt2.Name = "nt2"
        Me.nt2.Size = New System.Drawing.Size(268, 60)
        Me.nt2.TabIndex = 2
        Me.nt2.Text = "Hidden cafes of old Amman"
        Me.nt2.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.nt2.WordWrap = True
        '
        'nm2
        '
        Me.nm2.AutoSize = False
        Me.nm2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm2.ForeColor = System.Drawing.Color.FromArgb(112, 106, 150)
        Me.nm2.Location = New System.Drawing.Point(24, 218)
        Me.nm2.Name = "nm2"
        Me.nm2.Size = New System.Drawing.Size(268, 20)
        Me.nm2.TabIndex = 3
        Me.nm2.Text = "Journeys  -  3 min"
        Me.nm2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'nh2
        '
        Me.nh2.ColorHover = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.nh2.ColorNone = System.Drawing.Color.FromArgb(190, 180, 225)
        Me.nh2.CornerRadius = 10
        Me.nh2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.nh2.ForeColor = System.Drawing.Color.FromArgb(30, 27, 60)
        Me.nh2.HoverEffect = monstermcGuiDll.MHoverEffectStyle.SlideFill
        Me.nh2.Location = New System.Drawing.Point(24, 252)
        Me.nh2.Name = "nh2"
        Me.nh2.Size = New System.Drawing.Size(120, 34)
        Me.nh2.TabIndex = 4
        Me.nh2.Text = "Read more"
        Me.nh2.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'rt2
        '
        Me.rt2.EmptyColor = System.Drawing.Color.FromArgb(228, 222, 244)
        Me.rt2.FilledColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.rt2.Location = New System.Drawing.Point(184, 256)
        Me.rt2.MaximumStars = 5
        Me.rt2.Name = "rt2"
        Me.rt2.ShowBorder = False
        Me.rt2.Size = New System.Drawing.Size(100, 26)
        Me.rt2.StarSize = 16
        Me.rt2.TabIndex = 5
        Me.rt2.Value = 4
        '
        'banner
        '
        Me.banner.Controls.Add(Me.lblBan)
        Me.banner.Controls.Add(Me.lblBan2)
        Me.banner.Controls.Add(Me.btnDefault)
        Me.banner.BorderRadius = 18
        Me.banner.BorderThickness = 0
        Me.banner.FillColor = System.Drawing.Color.FromArgb(124, 58, 237)
        Me.banner.FillGradientColor = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.banner.GradientAngle = 30.0!
        Me.banner.Location = New System.Drawing.Point(92, 606)
        Me.banner.Name = "banner"
        Me.banner.Size = New System.Drawing.Size(932, 72)
        Me.banner.TabIndex = 17
        '
        'lblBan
        '
        Me.lblBan.AutoSize = False
        Me.lblBan.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblBan.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblBan.Location = New System.Drawing.Point(24, 10)
        Me.lblBan.Name = "lblBan"
        Me.lblBan.Size = New System.Drawing.Size(560, 28)
        Me.lblBan.TabIndex = 0
        Me.lblBan.Text = "Make Nova your default browser"
        Me.lblBan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblBan2
        '
        Me.lblBan2.AutoSize = False
        Me.lblBan2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblBan2.ForeColor = System.Drawing.Color.FromArgb(240, 230, 255)
        Me.lblBan2.Location = New System.Drawing.Point(24, 38)
        Me.lblBan2.Name = "lblBan2"
        Me.lblBan2.Size = New System.Drawing.Size(560, 22)
        Me.lblBan2.TabIndex = 1
        Me.lblBan2.Text = "Faster pages, built-in tracker blocking and sync across devices."
        Me.lblBan2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnDefault
        '
        Me.btnDefault.BorderRadius = 20
        Me.btnDefault.FillColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnDefault.FillColor2 = System.Drawing.Color.FromArgb(245, 240, 255)
        Me.btnDefault.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnDefault.ForeColor = System.Drawing.Color.FromArgb(124, 58, 237)
        Me.btnDefault.HoverColor = System.Drawing.Color.FromArgb(250, 245, 255)
        Me.btnDefault.HoverColor2 = System.Drawing.Color.FromArgb(235, 225, 255)
        Me.btnDefault.Location = New System.Drawing.Point(730, 16)
        Me.btnDefault.Name = "btnDefault"
        Me.btnDefault.PressedColor = System.Drawing.Color.FromArgb(225, 215, 250)
        Me.btnDefault.PressedColor2 = System.Drawing.Color.FromArgb(215, 205, 245)
        Me.btnDefault.Size = New System.Drawing.Size(176, 40)
        Me.btnDefault.TabIndex = 2
        Me.btnDefault.Text = "Set as default"
        '
        'cardWx
        '
        Me.cardWx.Controls.Add(Me.lblWxT)
        Me.cardWx.Controls.Add(Me.gaWx)
        Me.cardWx.Controls.Add(Me.lblWx1)
        Me.cardWx.Controls.Add(Me.lblWx2)
        Me.cardWx.Controls.Add(Me.lblWx3)
        Me.cardWx.Controls.Add(Me.wxd0)
        Me.cardWx.Controls.Add(Me.wxd1)
        Me.cardWx.Controls.Add(Me.wxd2)
        Me.cardWx.BorderColor = System.Drawing.Color.FromArgb(232, 226, 248)
        Me.cardWx.BorderWidth = 1
        Me.cardWx.CornerRadius = 18
        Me.cardWx.FillColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.cardWx.Location = New System.Drawing.Point(1036, 160)
        Me.cardWx.Name = "cardWx"
        Me.cardWx.Preset = monstermcGuiDll.MShadowPanelPreset.Card
        Me.cardWx.ShadowColor = System.Drawing.Color.FromArgb(70, 40, 140)
        Me.cardWx.ShadowOffsetY = 4
        Me.cardWx.ShadowOpacity = 20
        Me.cardWx.ShadowSize = 8
        Me.cardWx.ShadowSpread = 0
        Me.cardWx.Size = New System.Drawing.Size(316, 248)
        Me.cardWx.TabIndex = 18
        '
        'lblWxT
        '
        Me.lblWxT.AutoSize = False
        Me.lblWxT.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblWxT.ForeColor = System.Drawing.Color.FromArgb(30, 27, 60)
        Me.lblWxT.Location = New System.Drawing.Point(26, 16)
        Me.lblWxT.Name = "lblWxT"
        Me.lblWxT.Size = New System.Drawing.Size(200, 24)
        Me.lblWxT.TabIndex = 0
        Me.lblWxT.Text = "Weather"
        Me.lblWxT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'gaWx
        '
        Me.gaWx.Caption = "Amman"
        Me.gaWx.ForeColor = System.Drawing.Color.FromArgb(30, 27, 60)
        Me.gaWx.Location = New System.Drawing.Point(22, 44)
        Me.gaWx.Maximum = 50
        Me.gaWx.Minimum = 0
        Me.gaWx.Name = "gaWx"
        Me.gaWx.RoundCaps = True
        Me.gaWx.SecondaryColor = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.gaWx.ShowBackground = False
        Me.gaWx.Size = New System.Drawing.Size(140, 140)
        Me.gaWx.Suffix = " C"
        Me.gaWx.TabIndex = 1
        Me.gaWx.Thickness = 11
        Me.gaWx.TrackColor = System.Drawing.Color.FromArgb(236, 232, 248)
        Me.gaWx.Value = 24
        Me.gaWx.ValueColor = System.Drawing.Color.FromArgb(251, 146, 60)
        '
        'lblWx1
        '
        Me.lblWx1.AutoSize = False
        Me.lblWx1.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblWx1.ForeColor = System.Drawing.Color.FromArgb(30, 27, 60)
        Me.lblWx1.Location = New System.Drawing.Point(168, 64)
        Me.lblWx1.Name = "lblWx1"
        Me.lblWx1.Size = New System.Drawing.Size(120, 24)
        Me.lblWx1.TabIndex = 2
        Me.lblWx1.Text = "Partly cloudy"
        Me.lblWx1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblWx2
        '
        Me.lblWx2.AutoSize = False
        Me.lblWx2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblWx2.ForeColor = System.Drawing.Color.FromArgb(112, 106, 150)
        Me.lblWx2.Location = New System.Drawing.Point(168, 90)
        Me.lblWx2.Name = "lblWx2"
        Me.lblWx2.Size = New System.Drawing.Size(120, 20)
        Me.lblWx2.TabIndex = 3
        Me.lblWx2.Text = "High 27  -  Low 16"
        Me.lblWx2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblWx3
        '
        Me.lblWx3.AutoSize = False
        Me.lblWx3.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblWx3.ForeColor = System.Drawing.Color.FromArgb(112, 106, 150)
        Me.lblWx3.Location = New System.Drawing.Point(168, 110)
        Me.lblWx3.Name = "lblWx3"
        Me.lblWx3.Size = New System.Drawing.Size(120, 20)
        Me.lblWx3.TabIndex = 4
        Me.lblWx3.Text = "Humidity 42 %"
        Me.lblWx3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'wxd0
        '
        Me.wxd0.AutoSize = False
        Me.wxd0.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.wxd0.ForeColor = System.Drawing.Color.FromArgb(112, 106, 150)
        Me.wxd0.Location = New System.Drawing.Point(26, 190)
        Me.wxd0.Name = "wxd0"
        Me.wxd0.Size = New System.Drawing.Size(84, 22)
        Me.wxd0.TabIndex = 5
        Me.wxd0.Text = "Tue  26 C"
        Me.wxd0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'wxd1
        '
        Me.wxd1.AutoSize = False
        Me.wxd1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.wxd1.ForeColor = System.Drawing.Color.FromArgb(112, 106, 150)
        Me.wxd1.Location = New System.Drawing.Point(114, 190)
        Me.wxd1.Name = "wxd1"
        Me.wxd1.Size = New System.Drawing.Size(84, 22)
        Me.wxd1.TabIndex = 6
        Me.wxd1.Text = "Wed  25 C"
        Me.wxd1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'wxd2
        '
        Me.wxd2.AutoSize = False
        Me.wxd2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.wxd2.ForeColor = System.Drawing.Color.FromArgb(112, 106, 150)
        Me.wxd2.Location = New System.Drawing.Point(202, 190)
        Me.wxd2.Name = "wxd2"
        Me.wxd2.Size = New System.Drawing.Size(84, 22)
        Me.wxd2.TabIndex = 7
        Me.wxd2.Text = "Thu  22 C"
        Me.wxd2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cardPv
        '
        Me.cardPv.Controls.Add(Me.lblPvT)
        Me.cardPv.Controls.Add(Me.lblPvN)
        Me.cardPv.Controls.Add(Me.lblPvS)
        Me.cardPv.Controls.Add(Me.lblPv0)
        Me.cardPv.Controls.Add(Me.swPv0)
        Me.cardPv.Controls.Add(Me.lblPv1)
        Me.cardPv.Controls.Add(Me.swPv1)
        Me.cardPv.Controls.Add(Me.lblPv2)
        Me.cardPv.Controls.Add(Me.swPv2)
        Me.cardPv.BorderColor = System.Drawing.Color.FromArgb(232, 226, 248)
        Me.cardPv.BorderWidth = 1
        Me.cardPv.CornerRadius = 18
        Me.cardPv.FillColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.cardPv.Location = New System.Drawing.Point(1036, 408)
        Me.cardPv.Name = "cardPv"
        Me.cardPv.Preset = monstermcGuiDll.MShadowPanelPreset.Card
        Me.cardPv.ShadowColor = System.Drawing.Color.FromArgb(70, 40, 140)
        Me.cardPv.ShadowOffsetY = 4
        Me.cardPv.ShadowOpacity = 20
        Me.cardPv.ShadowSize = 8
        Me.cardPv.ShadowSpread = 0
        Me.cardPv.Size = New System.Drawing.Size(316, 204)
        Me.cardPv.TabIndex = 19
        '
        'lblPvT
        '
        Me.lblPvT.AutoSize = False
        Me.lblPvT.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblPvT.ForeColor = System.Drawing.Color.FromArgb(30, 27, 60)
        Me.lblPvT.Location = New System.Drawing.Point(26, 16)
        Me.lblPvT.Name = "lblPvT"
        Me.lblPvT.Size = New System.Drawing.Size(200, 24)
        Me.lblPvT.TabIndex = 0
        Me.lblPvT.Text = "Privacy shield"
        Me.lblPvT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblPvN
        '
        Me.lblPvN.AutoSize = False
        Me.lblPvN.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblPvN.ForeColor = System.Drawing.Color.FromArgb(124, 58, 237)
        Me.lblPvN.Location = New System.Drawing.Point(26, 40)
        Me.lblPvN.Name = "lblPvN"
        Me.lblPvN.Size = New System.Drawing.Size(100, 40)
        Me.lblPvN.TabIndex = 1
        Me.lblPvN.Text = "1,284"
        Me.lblPvN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblPvN.TextGradientColor = System.Drawing.Color.FromArgb(236, 72, 153)
        '
        'lblPvS
        '
        Me.lblPvS.AutoSize = False
        Me.lblPvS.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblPvS.ForeColor = System.Drawing.Color.FromArgb(112, 106, 150)
        Me.lblPvS.Location = New System.Drawing.Point(128, 50)
        Me.lblPvS.Name = "lblPvS"
        Me.lblPvS.Size = New System.Drawing.Size(160, 22)
        Me.lblPvS.TabIndex = 2
        Me.lblPvS.Text = "trackers blocked today"
        Me.lblPvS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblPv0
        '
        Me.lblPv0.AutoSize = False
        Me.lblPv0.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblPv0.ForeColor = System.Drawing.Color.FromArgb(30, 27, 60)
        Me.lblPv0.Location = New System.Drawing.Point(26, 88)
        Me.lblPv0.Name = "lblPv0"
        Me.lblPv0.Size = New System.Drawing.Size(170, 26)
        Me.lblPv0.TabIndex = 3
        Me.lblPv0.Text = "Block trackers"
        Me.lblPv0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swPv0
        '
        Me.swPv0.Checked = True
        Me.swPv0.Location = New System.Drawing.Point(226, 88)
        Me.swPv0.Name = "swPv0"
        Me.swPv0.Preset = monstermcGuiDll.MSwitchPreset.Purple
        Me.swPv0.Size = New System.Drawing.Size(60, 26)
        Me.swPv0.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swPv0.SwitchWidth = 50
        Me.swPv0.TabIndex = 4
        Me.swPv0.ThumbColorOff = System.Drawing.Color.White
        Me.swPv0.TrackColorOff = System.Drawing.Color.FromArgb(205, 200, 230)
        '
        'lblPv1
        '
        Me.lblPv1.AutoSize = False
        Me.lblPv1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblPv1.ForeColor = System.Drawing.Color.FromArgb(30, 27, 60)
        Me.lblPv1.Location = New System.Drawing.Point(26, 122)
        Me.lblPv1.Name = "lblPv1"
        Me.lblPv1.Size = New System.Drawing.Size(170, 26)
        Me.lblPv1.TabIndex = 5
        Me.lblPv1.Text = "HTTPS only"
        Me.lblPv1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swPv1
        '
        Me.swPv1.Checked = False
        Me.swPv1.Location = New System.Drawing.Point(226, 122)
        Me.swPv1.Name = "swPv1"
        Me.swPv1.Preset = monstermcGuiDll.MSwitchPreset.Purple
        Me.swPv1.Size = New System.Drawing.Size(60, 26)
        Me.swPv1.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swPv1.SwitchWidth = 50
        Me.swPv1.TabIndex = 6
        Me.swPv1.ThumbColorOff = System.Drawing.Color.White
        Me.swPv1.TrackColorOff = System.Drawing.Color.FromArgb(205, 200, 230)
        '
        'lblPv2
        '
        Me.lblPv2.AutoSize = False
        Me.lblPv2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblPv2.ForeColor = System.Drawing.Color.FromArgb(30, 27, 60)
        Me.lblPv2.Location = New System.Drawing.Point(26, 156)
        Me.lblPv2.Name = "lblPv2"
        Me.lblPv2.Size = New System.Drawing.Size(170, 26)
        Me.lblPv2.TabIndex = 7
        Me.lblPv2.Text = "Block pop-ups"
        Me.lblPv2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swPv2
        '
        Me.swPv2.Checked = True
        Me.swPv2.Location = New System.Drawing.Point(226, 156)
        Me.swPv2.Name = "swPv2"
        Me.swPv2.Preset = monstermcGuiDll.MSwitchPreset.Purple
        Me.swPv2.Size = New System.Drawing.Size(60, 26)
        Me.swPv2.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swPv2.SwitchWidth = 50
        Me.swPv2.TabIndex = 8
        Me.swPv2.ThumbColorOff = System.Drawing.Color.White
        Me.swPv2.TrackColorOff = System.Drawing.Color.FromArgb(205, 200, 230)
        '
        'cardDlb
        '
        Me.cardDlb.Controls.Add(Me.dlBrowser)
        Me.cardDlb.BorderColor = System.Drawing.Color.FromArgb(232, 226, 248)
        Me.cardDlb.BorderWidth = 1
        Me.cardDlb.CornerRadius = 18
        Me.cardDlb.FillColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.cardDlb.Location = New System.Drawing.Point(1036, 612)
        Me.cardDlb.Name = "cardDlb"
        Me.cardDlb.Preset = monstermcGuiDll.MShadowPanelPreset.Card
        Me.cardDlb.ShadowColor = System.Drawing.Color.FromArgb(70, 40, 140)
        Me.cardDlb.ShadowOffsetY = 4
        Me.cardDlb.ShadowOpacity = 20
        Me.cardDlb.ShadowSize = 8
        Me.cardDlb.ShadowSpread = 0
        Me.cardDlb.Size = New System.Drawing.Size(316, 78)
        Me.cardDlb.TabIndex = 20
        '
        'dlBrowser
        '
        Me.dlBrowser.CornerRadius = 14
        Me.dlBrowser.Location = New System.Drawing.Point(20, 13)
        Me.dlBrowser.Name = "dlBrowser"
        Me.dlBrowser.Preset = monstermcGuiDll.MDownloadPreset.Purple
        Me.dlBrowser.ShowIcon = True
        Me.dlBrowser.Size = New System.Drawing.Size(276, 44)
        Me.dlBrowser.Style = monstermcGuiDll.MDownloadStyle.Bar
        Me.dlBrowser.TabIndex = 0
        Me.dlBrowser.TextIdle = "Nova update 5.2"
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
        'FormNovaBrowser
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(246, 243, 255)
        Me.ClientSize = New System.Drawing.Size(1360, 820)
        Me.Controls.Add(Me.bg)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormNovaBrowser"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Nova Browser"
        Me.bg.ResumeLayout(False)
        Me.header.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.rail.ResumeLayout(False)
        Me.nc0.ResumeLayout(False)
        Me.nc1.ResumeLayout(False)
        Me.nc2.ResumeLayout(False)
        Me.banner.ResumeLayout(False)
        Me.cardWx.ResumeLayout(False)
        Me.cardPv.ResumeLayout(False)
        Me.cardDlb.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents bg As monstermcGuiDll.MGradientPanel
    Friend WithEvents header As monstermcGuiDll.MPanel
    Friend WithEvents tab0 As monstermcGuiDll.MChip
    Friend WithEvents tab1 As monstermcGuiDll.MChip
    Friend WithEvents tab2 As monstermcGuiDll.MChip
    Friend WithEvents tab3 As monstermcGuiDll.MChip
    Friend WithEvents btnNewTab As monstermcGuiDll.MCircleButton
    Friend WithEvents ctlBox As monstermcGuiDll.MControlBox
    Friend WithEvents btnBack As monstermcGuiDll.MCircleButton
    Friend WithEvents btnFwd As monstermcGuiDll.MCircleButton
    Friend WithEvents btnReload As monstermcGuiDll.MCircleButton
    Friend WithEvents txtAddress As monstermcGuiDll.MTextBox
    Friend WithEvents btnStar As monstermcGuiDll.MCircleButton
    Friend WithEvents btnDown As monstermcGuiDll.MCircleButton
    Friend WithEvents btnMenu As monstermcGuiDll.MCircleButton
    Friend WithEvents btnProfile As monstermcGuiDll.MCircleButton
    Friend WithEvents bm0 As monstermcGuiDll.MLinkLabel
    Friend WithEvents bm1 As monstermcGuiDll.MLinkLabel
    Friend WithEvents bm2 As monstermcGuiDll.MLinkLabel
    Friend WithEvents bm3 As monstermcGuiDll.MLinkLabel
    Friend WithEvents bm4 As monstermcGuiDll.MLinkLabel
    Friend WithEvents bm5 As monstermcGuiDll.MLinkLabel
    Friend WithEvents bm6 As monstermcGuiDll.MLinkLabel
    Friend WithEvents pbLoad As monstermcGuiDll.MProgressBar
    Friend WithEvents pnlRoot As monstermcGuiDll.MContainer
    Friend WithEvents rail As monstermcGuiDll.MPanel
    Friend WithEvents nav0 As monstermcGuiDll.MCircleButton
    Friend WithEvents nav1 As monstermcGuiDll.MCircleButton
    Friend WithEvents nav2 As monstermcGuiDll.MCircleButton
    Friend WithEvents nav3 As monstermcGuiDll.MCircleButton
    Friend WithEvents nav4 As monstermcGuiDll.MCircleButton
    Friend WithEvents navSet As monstermcGuiDll.MCircleButton
    Friend WithEvents lblHello As monstermcGuiDll.MLabel
    Friend WithEvents lblDate As monstermcGuiDll.MLabel
    Friend WithEvents lblClock As monstermcGuiDll.MLabel
    Friend WithEvents txtSearch As monstermcGuiDll.MTextBox
    Friend WithEvents btnSearch As monstermcGuiDll.MGradientButton
    Friend WithEvents dial0 As monstermcGuiDll.MGradientTileButton
    Friend WithEvents dial1 As monstermcGuiDll.MGradientTileButton
    Friend WithEvents dial2 As monstermcGuiDll.MGradientTileButton
    Friend WithEvents dial3 As monstermcGuiDll.MGradientTileButton
    Friend WithEvents dial4 As monstermcGuiDll.MGradientTileButton
    Friend WithEvents dial5 As monstermcGuiDll.MGradientTileButton
    Friend WithEvents dial6 As monstermcGuiDll.MGradientTileButton
    Friend WithEvents dial7 As monstermcGuiDll.MGradientTileButton
    Friend WithEvents nc0 As monstermcGuiDll.MShadowPanel
    Friend WithEvents cv0 As monstermcGuiDll.MPanel
    Friend WithEvents ct0 As monstermcGuiDll.MLabel
    Friend WithEvents nt0 As monstermcGuiDll.MLabel
    Friend WithEvents nm0 As monstermcGuiDll.MLabel
    Friend WithEvents nh0 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents rt0 As monstermcGuiDll.MRatingStar
    Friend WithEvents nc1 As monstermcGuiDll.MShadowPanel
    Friend WithEvents cv1 As monstermcGuiDll.MPanel
    Friend WithEvents ct1 As monstermcGuiDll.MLabel
    Friend WithEvents nt1 As monstermcGuiDll.MLabel
    Friend WithEvents nm1 As monstermcGuiDll.MLabel
    Friend WithEvents nh1 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents rt1 As monstermcGuiDll.MRatingStar
    Friend WithEvents nc2 As monstermcGuiDll.MShadowPanel
    Friend WithEvents cv2 As monstermcGuiDll.MPanel
    Friend WithEvents ct2 As monstermcGuiDll.MLabel
    Friend WithEvents nt2 As monstermcGuiDll.MLabel
    Friend WithEvents nm2 As monstermcGuiDll.MLabel
    Friend WithEvents nh2 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents rt2 As monstermcGuiDll.MRatingStar
    Friend WithEvents banner As monstermcGuiDll.MPanel
    Friend WithEvents lblBan As monstermcGuiDll.MLabel
    Friend WithEvents lblBan2 As monstermcGuiDll.MLabel
    Friend WithEvents btnDefault As monstermcGuiDll.MGradientButton
    Friend WithEvents cardWx As monstermcGuiDll.MShadowPanel
    Friend WithEvents lblWxT As monstermcGuiDll.MLabel
    Friend WithEvents gaWx As monstermcGuiDll.MRadialGauge
    Friend WithEvents lblWx1 As monstermcGuiDll.MLabel
    Friend WithEvents lblWx2 As monstermcGuiDll.MLabel
    Friend WithEvents lblWx3 As monstermcGuiDll.MLabel
    Friend WithEvents wxd0 As monstermcGuiDll.MLabel
    Friend WithEvents wxd1 As monstermcGuiDll.MLabel
    Friend WithEvents wxd2 As monstermcGuiDll.MLabel
    Friend WithEvents cardPv As monstermcGuiDll.MShadowPanel
    Friend WithEvents lblPvT As monstermcGuiDll.MLabel
    Friend WithEvents lblPvN As monstermcGuiDll.MLabel
    Friend WithEvents lblPvS As monstermcGuiDll.MLabel
    Friend WithEvents lblPv0 As monstermcGuiDll.MLabel
    Friend WithEvents swPv0 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblPv1 As monstermcGuiDll.MLabel
    Friend WithEvents swPv1 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblPv2 As monstermcGuiDll.MLabel
    Friend WithEvents swPv2 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents cardDlb As monstermcGuiDll.MShadowPanel
    Friend WithEvents dlBrowser As monstermcGuiDll.MDownloadButton
    Friend WithEvents shadow As monstermcGuiDll.MShadowForm
    Friend WithEvents resizer As monstermcGuiDll.MResizeForm
    Friend WithEvents dragger As monstermcGuiDll.MDragControl
    Friend WithEvents closer As monstermcGuiDll.MCloseForm
End Class