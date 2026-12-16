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
        Me.bg.BackColor = System.Drawing.Color.Transparent
        Me.bg.BorderColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bg.BorderGradientColor = System.Drawing.Color.Empty
        Me.bg.BorderRadius = 0
        Me.bg.Controls.Add(Me.header)
        Me.bg.Controls.Add(Me.pnlRoot)
        Me.bg.Dock = System.Windows.Forms.DockStyle.Fill
        Me.bg.EndColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.bg.GradientAngle = 135.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bg.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bg.Size = New System.Drawing.Size(1166, 711)
        Me.bg.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bg.StartColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(255, Byte), Integer))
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
        Me.header.Elevation = 3
        Me.header.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.header.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.header.GradientAngle = 30.0!
        Me.header.HoverBorderColor = System.Drawing.Color.Empty
        Me.header.HoverFillColor = System.Drawing.Color.Empty
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.header.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.header.ShadowOffsetY = 4
        Me.header.ShadowSize = 10
        Me.header.ShowShadow = True
        Me.header.Size = New System.Drawing.Size(1166, 113)
        Me.header.TabIndex = 0
        '
        'tab0
        '
        Me.tab0.BackColor = System.Drawing.Color.Transparent
        Me.tab0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tab0.BorderRadius = 12
        Me.tab0.Checkable = True
        Me.tab0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tab0.CloseColor = System.Drawing.Color.Empty
        Me.tab0.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tab0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tab0.FillColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.tab0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.tab0.ForeColor = System.Drawing.Color.White
        Me.tab0.HoverColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(156, Byte), Integer))
        Me.tab0.ImageSize = 18
        Me.tab0.ImageSpacing = 6
        Me.tab0.Location = New System.Drawing.Point(17, 9)
        Me.tab0.Name = "tab0"
        Me.tab0.PressedColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(106, Byte), Integer))
        Me.tab0.Selected = True
        Me.tab0.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tab0.SelectedTextColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.tab0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab0.Size = New System.Drawing.Size(129, 28)
        Me.tab0.TabIndex = 0
        Me.tab0.Text = "Start page"
        Me.tab0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tab0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tab0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tab0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tab1
        '
        Me.tab1.BackColor = System.Drawing.Color.Transparent
        Me.tab1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tab1.BorderRadius = 12
        Me.tab1.Checkable = True
        Me.tab1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tab1.CloseColor = System.Drawing.Color.Empty
        Me.tab1.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tab1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tab1.FillColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.tab1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.tab1.ForeColor = System.Drawing.Color.White
        Me.tab1.HoverColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(156, Byte), Integer))
        Me.tab1.ImageSize = 18
        Me.tab1.ImageSpacing = 6
        Me.tab1.Location = New System.Drawing.Point(153, 9)
        Me.tab1.Name = "tab1"
        Me.tab1.PressedColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(106, Byte), Integer))
        Me.tab1.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tab1.SelectedTextColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.tab1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab1.Size = New System.Drawing.Size(129, 28)
        Me.tab1.TabIndex = 1
        Me.tab1.Text = "GitHub"
        Me.tab1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tab1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tab1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tab1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tab2
        '
        Me.tab2.BackColor = System.Drawing.Color.Transparent
        Me.tab2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tab2.BorderRadius = 12
        Me.tab2.Checkable = True
        Me.tab2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tab2.CloseColor = System.Drawing.Color.Empty
        Me.tab2.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tab2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tab2.FillColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.tab2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.tab2.ForeColor = System.Drawing.Color.White
        Me.tab2.HoverColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(156, Byte), Integer))
        Me.tab2.ImageSize = 18
        Me.tab2.ImageSpacing = 6
        Me.tab2.Location = New System.Drawing.Point(288, 9)
        Me.tab2.Name = "tab2"
        Me.tab2.PressedColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(106, Byte), Integer))
        Me.tab2.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tab2.SelectedTextColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.tab2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab2.Size = New System.Drawing.Size(129, 28)
        Me.tab2.TabIndex = 2
        Me.tab2.Text = "Inbox  (3)"
        Me.tab2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tab2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tab2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tab2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tab3
        '
        Me.tab3.BackColor = System.Drawing.Color.Transparent
        Me.tab3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tab3.BorderRadius = 12
        Me.tab3.Checkable = True
        Me.tab3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tab3.CloseColor = System.Drawing.Color.Empty
        Me.tab3.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tab3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tab3.FillColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.tab3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.tab3.ForeColor = System.Drawing.Color.White
        Me.tab3.HoverColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(156, Byte), Integer))
        Me.tab3.ImageSize = 18
        Me.tab3.ImageSpacing = 6
        Me.tab3.Location = New System.Drawing.Point(423, 9)
        Me.tab3.Name = "tab3"
        Me.tab3.PressedColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(106, Byte), Integer))
        Me.tab3.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tab3.SelectedTextColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.tab3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tab3.Size = New System.Drawing.Size(129, 28)
        Me.tab3.TabIndex = 3
        Me.tab3.Text = "Design docs"
        Me.tab3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tab3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tab3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tab3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnNewTab
        '
        Me.btnNewTab.BackColor = System.Drawing.Color.Transparent
        Me.btnNewTab.BadgeBorderColor = System.Drawing.Color.White
        Me.btnNewTab.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnNewTab.BadgeTextColor = System.Drawing.Color.White
        Me.btnNewTab.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnNewTab.BorderRadius = 9999
        Me.btnNewTab.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.btnNewTab.CheckedRingColor = System.Drawing.Color.Empty
        Me.btnNewTab.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.btnNewTab.Circular = True
        Me.btnNewTab.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnNewTab.ClipImage = True
        Me.btnNewTab.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNewTab.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnNewTab.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnNewTab.FillColor = System.Drawing.Color.Transparent
        Me.btnNewTab.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.btnNewTab.ForeColor = System.Drawing.Color.White
        Me.btnNewTab.HoverColor = System.Drawing.Color.Transparent
        Me.btnNewTab.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnNewTab.HoverRingColor = System.Drawing.Color.Empty
        Me.btnNewTab.HoverRingColor2 = System.Drawing.Color.Empty
        Me.btnNewTab.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.btnNewTab.ImagePadding = 0
        Me.btnNewTab.Location = New System.Drawing.Point(559, 7)
        Me.btnNewTab.Name = "btnNewTab"
        Me.btnNewTab.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(66, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnNewTab.PressedColor = System.Drawing.Color.Transparent
        Me.btnNewTab.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnNewTab.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnNewTab.RingColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.btnNewTab.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.btnNewTab.RingThickness = 2
        Me.btnNewTab.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnNewTab.Size = New System.Drawing.Size(31, 31)
        Me.btnNewTab.TabIndex = 4
        Me.btnNewTab.Text = "+"
        Me.btnNewTab.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnNewTab.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnNewTab.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnNewTab.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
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
        Me.ctlBox.Location = New System.Drawing.Point(1037, 3)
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
        'btnBack
        '
        Me.btnBack.BackColor = System.Drawing.Color.Transparent
        Me.btnBack.BadgeBorderColor = System.Drawing.Color.White
        Me.btnBack.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnBack.BadgeTextColor = System.Drawing.Color.White
        Me.btnBack.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnBack.BorderRadius = 9999
        Me.btnBack.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.btnBack.CheckedRingColor = System.Drawing.Color.Empty
        Me.btnBack.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.btnBack.Circular = True
        Me.btnBack.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnBack.ClipImage = True
        Me.btnBack.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBack.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnBack.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnBack.FillColor = System.Drawing.Color.Transparent
        Me.btnBack.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnBack.ForeColor = System.Drawing.Color.White
        Me.btnBack.HoverColor = System.Drawing.Color.Transparent
        Me.btnBack.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnBack.HoverRingColor = System.Drawing.Color.Empty
        Me.btnBack.HoverRingColor2 = System.Drawing.Color.Empty
        Me.btnBack.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.btnBack.ImagePadding = 0
        Me.btnBack.Location = New System.Drawing.Point(17, 45)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(66, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnBack.PressedColor = System.Drawing.Color.Transparent
        Me.btnBack.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnBack.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnBack.RingColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnBack.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnBack.RingThickness = 2
        Me.btnBack.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnBack.Size = New System.Drawing.Size(33, 33)
        Me.btnBack.TabIndex = 6
        Me.btnBack.Text = "<"
        Me.btnBack.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnBack.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnBack.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnBack.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnFwd
        '
        Me.btnFwd.BackColor = System.Drawing.Color.Transparent
        Me.btnFwd.BadgeBorderColor = System.Drawing.Color.White
        Me.btnFwd.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnFwd.BadgeTextColor = System.Drawing.Color.White
        Me.btnFwd.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnFwd.BorderRadius = 9999
        Me.btnFwd.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.btnFwd.CheckedRingColor = System.Drawing.Color.Empty
        Me.btnFwd.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.btnFwd.Circular = True
        Me.btnFwd.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnFwd.ClipImage = True
        Me.btnFwd.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFwd.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnFwd.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnFwd.FillColor = System.Drawing.Color.Transparent
        Me.btnFwd.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnFwd.ForeColor = System.Drawing.Color.White
        Me.btnFwd.HoverColor = System.Drawing.Color.Transparent
        Me.btnFwd.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnFwd.HoverRingColor = System.Drawing.Color.Empty
        Me.btnFwd.HoverRingColor2 = System.Drawing.Color.Empty
        Me.btnFwd.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.btnFwd.ImagePadding = 0
        Me.btnFwd.Location = New System.Drawing.Point(57, 45)
        Me.btnFwd.Name = "btnFwd"
        Me.btnFwd.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(66, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnFwd.PressedColor = System.Drawing.Color.Transparent
        Me.btnFwd.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnFwd.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnFwd.RingColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnFwd.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnFwd.RingThickness = 2
        Me.btnFwd.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnFwd.Size = New System.Drawing.Size(33, 33)
        Me.btnFwd.TabIndex = 7
        Me.btnFwd.Text = ">"
        Me.btnFwd.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnFwd.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnFwd.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnFwd.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnReload
        '
        Me.btnReload.BackColor = System.Drawing.Color.Transparent
        Me.btnReload.BadgeBorderColor = System.Drawing.Color.White
        Me.btnReload.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnReload.BadgeTextColor = System.Drawing.Color.White
        Me.btnReload.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnReload.BorderRadius = 9999
        Me.btnReload.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.btnReload.CheckedRingColor = System.Drawing.Color.Empty
        Me.btnReload.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.btnReload.Circular = True
        Me.btnReload.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnReload.ClipImage = True
        Me.btnReload.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReload.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnReload.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnReload.FillColor = System.Drawing.Color.Transparent
        Me.btnReload.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnReload.ForeColor = System.Drawing.Color.White
        Me.btnReload.HoverColor = System.Drawing.Color.Transparent
        Me.btnReload.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnReload.HoverRingColor = System.Drawing.Color.Empty
        Me.btnReload.HoverRingColor2 = System.Drawing.Color.Empty
        Me.btnReload.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.btnReload.ImagePadding = 0
        Me.btnReload.Location = New System.Drawing.Point(96, 45)
        Me.btnReload.Name = "btnReload"
        Me.btnReload.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(66, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnReload.PressedColor = System.Drawing.Color.Transparent
        Me.btnReload.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnReload.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnReload.RingColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.btnReload.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.btnReload.RingThickness = 2
        Me.btnReload.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnReload.Size = New System.Drawing.Size(33, 33)
        Me.btnReload.TabIndex = 8
        Me.btnReload.Text = "R"
        Me.btnReload.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnReload.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnReload.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnReload.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'txtAddress
        '
        Me.txtAddress.AccentColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.txtAddress.BorderColor = System.Drawing.Color.FromArgb(CType(CType(203, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtAddress.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtAddress.CornerRadius = 21
        Me.txtAddress.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.txtAddress.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtAddress.FillColor = System.Drawing.Color.White
        Me.txtAddress.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtAddress.FocusFillColor = System.Drawing.Color.Empty
        Me.txtAddress.FocusGlow = True
        Me.txtAddress.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtAddress.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtAddress.HelperColor = System.Drawing.Color.Empty
        Me.txtAddress.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtAddress.HoverFillColor = System.Drawing.Color.Empty
        Me.txtAddress.IconColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtAddress.LabelColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtAddress.LeftIcon = monstermcGuiDll.MTextIcon.Lock
        Me.txtAddress.Location = New System.Drawing.Point(141, 43)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtAddress.PlaceholderText = "Search or enter address"
        Me.txtAddress.ShowClearButton = True
        Me.txtAddress.Size = New System.Drawing.Size(771, 36)
        Me.txtAddress.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtAddress.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtAddress.TabIndex = 9
        Me.txtAddress.Text = "nova://start"
        Me.txtAddress.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtAddress.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtAddress.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtAddress.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtAddress.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'btnStar
        '
        Me.btnStar.BackColor = System.Drawing.Color.Transparent
        Me.btnStar.BadgeBorderColor = System.Drawing.Color.White
        Me.btnStar.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnStar.BadgeTextColor = System.Drawing.Color.White
        Me.btnStar.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnStar.BorderRadius = 9999
        Me.btnStar.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.btnStar.CheckedRingColor = System.Drawing.Color.Empty
        Me.btnStar.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.btnStar.Circular = True
        Me.btnStar.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnStar.ClipImage = True
        Me.btnStar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnStar.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnStar.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnStar.FillColor = System.Drawing.Color.Transparent
        Me.btnStar.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.btnStar.ForeColor = System.Drawing.Color.White
        Me.btnStar.HoverColor = System.Drawing.Color.Transparent
        Me.btnStar.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnStar.HoverRingColor = System.Drawing.Color.Empty
        Me.btnStar.HoverRingColor2 = System.Drawing.Color.Empty
        Me.btnStar.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.btnStar.ImagePadding = 0
        Me.btnStar.Location = New System.Drawing.Point(922, 45)
        Me.btnStar.Name = "btnStar"
        Me.btnStar.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(66, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnStar.PressedColor = System.Drawing.Color.Transparent
        Me.btnStar.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnStar.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnStar.RingColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(21, Byte), Integer))
        Me.btnStar.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnStar.RingThickness = 2
        Me.btnStar.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnStar.Size = New System.Drawing.Size(33, 33)
        Me.btnStar.TabIndex = 10
        Me.btnStar.Text = "Fav"
        Me.btnStar.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnStar.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnStar.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnStar.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnDown
        '
        Me.btnDown.BackColor = System.Drawing.Color.Transparent
        Me.btnDown.BadgeBorderColor = System.Drawing.Color.White
        Me.btnDown.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnDown.BadgeTextColor = System.Drawing.Color.White
        Me.btnDown.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnDown.BorderRadius = 9999
        Me.btnDown.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.btnDown.CheckedRingColor = System.Drawing.Color.Empty
        Me.btnDown.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.btnDown.Circular = True
        Me.btnDown.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnDown.ClipImage = True
        Me.btnDown.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDown.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnDown.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnDown.FillColor = System.Drawing.Color.Transparent
        Me.btnDown.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnDown.ForeColor = System.Drawing.Color.White
        Me.btnDown.HoverColor = System.Drawing.Color.Transparent
        Me.btnDown.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnDown.HoverRingColor = System.Drawing.Color.Empty
        Me.btnDown.HoverRingColor2 = System.Drawing.Color.Empty
        Me.btnDown.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.btnDown.ImagePadding = 0
        Me.btnDown.Location = New System.Drawing.Point(962, 45)
        Me.btnDown.Name = "btnDown"
        Me.btnDown.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(66, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnDown.PressedColor = System.Drawing.Color.Transparent
        Me.btnDown.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnDown.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnDown.RingColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.btnDown.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.btnDown.RingThickness = 2
        Me.btnDown.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnDown.Size = New System.Drawing.Size(33, 33)
        Me.btnDown.TabIndex = 11
        Me.btnDown.Text = "Dl"
        Me.btnDown.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnDown.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnDown.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnDown.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnMenu
        '
        Me.btnMenu.BackColor = System.Drawing.Color.Transparent
        Me.btnMenu.BadgeBorderColor = System.Drawing.Color.White
        Me.btnMenu.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnMenu.BadgeTextColor = System.Drawing.Color.White
        Me.btnMenu.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnMenu.BorderRadius = 9999
        Me.btnMenu.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.btnMenu.CheckedRingColor = System.Drawing.Color.Empty
        Me.btnMenu.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.btnMenu.Circular = True
        Me.btnMenu.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnMenu.ClipImage = True
        Me.btnMenu.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenu.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnMenu.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnMenu.FillColor = System.Drawing.Color.Transparent
        Me.btnMenu.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnMenu.ForeColor = System.Drawing.Color.White
        Me.btnMenu.HoverColor = System.Drawing.Color.Transparent
        Me.btnMenu.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnMenu.HoverRingColor = System.Drawing.Color.Empty
        Me.btnMenu.HoverRingColor2 = System.Drawing.Color.Empty
        Me.btnMenu.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.btnMenu.ImagePadding = 0
        Me.btnMenu.Location = New System.Drawing.Point(1001, 45)
        Me.btnMenu.Name = "btnMenu"
        Me.btnMenu.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(66, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnMenu.PressedColor = System.Drawing.Color.Transparent
        Me.btnMenu.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnMenu.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnMenu.RingColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnMenu.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnMenu.RingThickness = 2
        Me.btnMenu.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnMenu.Size = New System.Drawing.Size(33, 33)
        Me.btnMenu.TabIndex = 12
        Me.btnMenu.Text = "..."
        Me.btnMenu.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnMenu.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnMenu.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnMenu.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnProfile
        '
        Me.btnProfile.BackColor = System.Drawing.Color.Transparent
        Me.btnProfile.BadgeBorderColor = System.Drawing.Color.White
        Me.btnProfile.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnProfile.BadgeTextColor = System.Drawing.Color.White
        Me.btnProfile.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnProfile.BorderRadius = 9999
        Me.btnProfile.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.btnProfile.CheckedRingColor = System.Drawing.Color.Empty
        Me.btnProfile.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.btnProfile.Circular = True
        Me.btnProfile.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnProfile.ClipImage = True
        Me.btnProfile.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnProfile.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnProfile.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnProfile.FillColor = System.Drawing.Color.Transparent
        Me.btnProfile.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnProfile.ForeColor = System.Drawing.Color.White
        Me.btnProfile.HoverColor = System.Drawing.Color.Transparent
        Me.btnProfile.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnProfile.HoverRingColor = System.Drawing.Color.Empty
        Me.btnProfile.HoverRingColor2 = System.Drawing.Color.Empty
        Me.btnProfile.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.btnProfile.ImagePadding = 0
        Me.btnProfile.Location = New System.Drawing.Point(1041, 45)
        Me.btnProfile.Name = "btnProfile"
        Me.btnProfile.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(66, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnProfile.PressedColor = System.Drawing.Color.Transparent
        Me.btnProfile.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnProfile.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnProfile.RingColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.btnProfile.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.btnProfile.RingThickness = 2
        Me.btnProfile.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnProfile.Size = New System.Drawing.Size(33, 33)
        Me.btnProfile.TabIndex = 13
        Me.btnProfile.Text = "AM"
        Me.btnProfile.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnProfile.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnProfile.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnProfile.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bm0
        '
        Me.bm0.BackColor = System.Drawing.Color.Transparent
        Me.bm0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.bm0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.bm0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.bm0.LinkColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bm0.LinkDisabledColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.bm0.LinkHoverColor = System.Drawing.Color.White
        Me.bm0.LinkVisitedColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.bm0.Location = New System.Drawing.Point(21, 85)
        Me.bm0.Name = "bm0"
        Me.bm0.Size = New System.Drawing.Size(82, 21)
        Me.bm0.TabIndex = 14
        Me.bm0.Text = "Mail"
        Me.bm0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.bm0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.bm0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.bm0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bm1
        '
        Me.bm1.BackColor = System.Drawing.Color.Transparent
        Me.bm1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.bm1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.bm1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.bm1.LinkColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bm1.LinkDisabledColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.bm1.LinkHoverColor = System.Drawing.Color.White
        Me.bm1.LinkVisitedColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.bm1.Location = New System.Drawing.Point(110, 85)
        Me.bm1.Name = "bm1"
        Me.bm1.Size = New System.Drawing.Size(82, 21)
        Me.bm1.TabIndex = 15
        Me.bm1.Text = "Calendar"
        Me.bm1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.bm1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.bm1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.bm1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bm2
        '
        Me.bm2.BackColor = System.Drawing.Color.Transparent
        Me.bm2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.bm2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.bm2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.bm2.LinkColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bm2.LinkDisabledColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.bm2.LinkHoverColor = System.Drawing.Color.White
        Me.bm2.LinkVisitedColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.bm2.Location = New System.Drawing.Point(199, 85)
        Me.bm2.Name = "bm2"
        Me.bm2.Size = New System.Drawing.Size(82, 21)
        Me.bm2.TabIndex = 16
        Me.bm2.Text = "GitHub"
        Me.bm2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.bm2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.bm2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.bm2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bm3
        '
        Me.bm3.BackColor = System.Drawing.Color.Transparent
        Me.bm3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.bm3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.bm3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.bm3.LinkColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bm3.LinkDisabledColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.bm3.LinkHoverColor = System.Drawing.Color.White
        Me.bm3.LinkVisitedColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.bm3.Location = New System.Drawing.Point(288, 85)
        Me.bm3.Name = "bm3"
        Me.bm3.Size = New System.Drawing.Size(82, 21)
        Me.bm3.TabIndex = 17
        Me.bm3.Text = "News"
        Me.bm3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.bm3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.bm3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.bm3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bm4
        '
        Me.bm4.BackColor = System.Drawing.Color.Transparent
        Me.bm4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.bm4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.bm4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.bm4.LinkColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bm4.LinkDisabledColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.bm4.LinkHoverColor = System.Drawing.Color.White
        Me.bm4.LinkVisitedColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.bm4.Location = New System.Drawing.Point(377, 85)
        Me.bm4.Name = "bm4"
        Me.bm4.Size = New System.Drawing.Size(82, 21)
        Me.bm4.TabIndex = 18
        Me.bm4.Text = "Maps"
        Me.bm4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.bm4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.bm4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.bm4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bm5
        '
        Me.bm5.BackColor = System.Drawing.Color.Transparent
        Me.bm5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.bm5.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.bm5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.bm5.LinkColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bm5.LinkDisabledColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.bm5.LinkHoverColor = System.Drawing.Color.White
        Me.bm5.LinkVisitedColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.bm5.Location = New System.Drawing.Point(466, 85)
        Me.bm5.Name = "bm5"
        Me.bm5.Size = New System.Drawing.Size(82, 21)
        Me.bm5.TabIndex = 19
        Me.bm5.Text = "Music"
        Me.bm5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.bm5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.bm5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.bm5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'bm6
        '
        Me.bm6.BackColor = System.Drawing.Color.Transparent
        Me.bm6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.bm6.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.bm6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.bm6.LinkColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bm6.LinkDisabledColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.bm6.LinkHoverColor = System.Drawing.Color.White
        Me.bm6.LinkVisitedColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.bm6.Location = New System.Drawing.Point(555, 85)
        Me.bm6.Name = "bm6"
        Me.bm6.Size = New System.Drawing.Size(82, 21)
        Me.bm6.TabIndex = 20
        Me.bm6.Text = "Shop"
        Me.bm6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.bm6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.bm6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.bm6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pbLoad
        '
        Me.pbLoad.BackColor = System.Drawing.Color.Transparent
        Me.pbLoad.BarColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.pbLoad.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.pbLoad.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pbLoad.BorderRadius = 0
        Me.pbLoad.BufferColor = System.Drawing.Color.Empty
        Me.pbLoad.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pbLoad.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pbLoad.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pbLoad.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pbLoad.Location = New System.Drawing.Point(0, 109)
        Me.pbLoad.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbLoad.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pbLoad.Name = "pbLoad"
        Me.pbLoad.Shimmer = True
        Me.pbLoad.Size = New System.Drawing.Size(1166, 3)
        Me.pbLoad.TabIndex = 21
        Me.pbLoad.TextColorOnBar = System.Drawing.Color.White
        Me.pbLoad.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pbLoad.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pbLoad.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pbLoad.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbLoad.TrackColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.pbLoad.Value = 64.0!
        '
        'pnlRoot
        '
        Me.pnlRoot.AccentColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlRoot.BackColor = System.Drawing.Color.Transparent
        Me.pnlRoot.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.pnlRoot.BorderRadius = 0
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
        Me.pnlRoot.FillColor = System.Drawing.Color.Transparent
        Me.pnlRoot.FillGradientColor = System.Drawing.Color.Empty
        Me.pnlRoot.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pnlRoot.HeaderFont = Nothing
        Me.pnlRoot.HeaderImage = Nothing
        Me.pnlRoot.HeaderTextColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.pnlRoot.Location = New System.Drawing.Point(0, 113)
        Me.pnlRoot.Name = "pnlRoot"
        Me.pnlRoot.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.pnlRoot.PatternColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.pnlRoot.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pnlRoot.Size = New System.Drawing.Size(1166, 598)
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
        Me.rail.Controls.Add(Me.navSet)
        Me.rail.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.rail.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(16, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.rail.GradientAngle = 30.0!
        Me.rail.HoverBorderColor = System.Drawing.Color.Empty
        Me.rail.HoverFillColor = System.Drawing.Color.Empty
        Me.rail.Location = New System.Drawing.Point(0, 0)
        Me.rail.Name = "rail"
        Me.rail.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.rail.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rail.Size = New System.Drawing.Size(55, 598)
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
        Me.nav0.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.nav0.ForeColor = System.Drawing.Color.White
        Me.nav0.HoverColor = System.Drawing.Color.Transparent
        Me.nav0.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav0.HoverRingColor = System.Drawing.Color.Empty
        Me.nav0.HoverRingColor2 = System.Drawing.Color.Empty
        Me.nav0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.nav0.ImagePadding = 0
        Me.nav0.Location = New System.Drawing.Point(9, 14)
        Me.nav0.Name = "nav0"
        Me.nav0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(66, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.nav0.PressedColor = System.Drawing.Color.Transparent
        Me.nav0.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav0.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.nav0.RingColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.nav0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.nav0.RingThickness = 2
        Me.nav0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav0.Size = New System.Drawing.Size(38, 38)
        Me.nav0.TabIndex = 0
        Me.nav0.Text = "Home"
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
        Me.nav1.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.nav1.ForeColor = System.Drawing.Color.White
        Me.nav1.HoverColor = System.Drawing.Color.Transparent
        Me.nav1.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav1.HoverRingColor = System.Drawing.Color.Empty
        Me.nav1.HoverRingColor2 = System.Drawing.Color.Empty
        Me.nav1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.nav1.ImagePadding = 0
        Me.nav1.Location = New System.Drawing.Point(9, 62)
        Me.nav1.Name = "nav1"
        Me.nav1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(66, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.nav1.PressedColor = System.Drawing.Color.Transparent
        Me.nav1.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav1.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.nav1.RingColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.nav1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.nav1.RingThickness = 2
        Me.nav1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav1.Size = New System.Drawing.Size(38, 38)
        Me.nav1.TabIndex = 1
        Me.nav1.Text = "Hist"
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
        Me.nav2.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.nav2.ForeColor = System.Drawing.Color.White
        Me.nav2.HoverColor = System.Drawing.Color.Transparent
        Me.nav2.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav2.HoverRingColor = System.Drawing.Color.Empty
        Me.nav2.HoverRingColor2 = System.Drawing.Color.Empty
        Me.nav2.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.nav2.ImagePadding = 0
        Me.nav2.Location = New System.Drawing.Point(9, 111)
        Me.nav2.Name = "nav2"
        Me.nav2.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(66, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.nav2.PressedColor = System.Drawing.Color.Transparent
        Me.nav2.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav2.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.nav2.RingColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.nav2.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.nav2.RingThickness = 2
        Me.nav2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav2.Size = New System.Drawing.Size(38, 38)
        Me.nav2.TabIndex = 2
        Me.nav2.Text = "Book"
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
        Me.nav3.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.nav3.ForeColor = System.Drawing.Color.White
        Me.nav3.HoverColor = System.Drawing.Color.Transparent
        Me.nav3.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav3.HoverRingColor = System.Drawing.Color.Empty
        Me.nav3.HoverRingColor2 = System.Drawing.Color.Empty
        Me.nav3.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.nav3.ImagePadding = 0
        Me.nav3.Location = New System.Drawing.Point(9, 159)
        Me.nav3.Name = "nav3"
        Me.nav3.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(66, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.nav3.PressedColor = System.Drawing.Color.Transparent
        Me.nav3.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav3.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.nav3.RingColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.nav3.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.nav3.RingThickness = 2
        Me.nav3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav3.Size = New System.Drawing.Size(38, 38)
        Me.nav3.TabIndex = 3
        Me.nav3.Text = "Down"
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
        Me.nav4.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.nav4.ForeColor = System.Drawing.Color.White
        Me.nav4.HoverColor = System.Drawing.Color.Transparent
        Me.nav4.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav4.HoverRingColor = System.Drawing.Color.Empty
        Me.nav4.HoverRingColor2 = System.Drawing.Color.Empty
        Me.nav4.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.nav4.ImagePadding = 0
        Me.nav4.Location = New System.Drawing.Point(9, 208)
        Me.nav4.Name = "nav4"
        Me.nav4.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(66, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.nav4.PressedColor = System.Drawing.Color.Transparent
        Me.nav4.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav4.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.nav4.RingColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.nav4.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.nav4.RingThickness = 2
        Me.nav4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.nav4.Size = New System.Drawing.Size(38, 38)
        Me.nav4.TabIndex = 4
        Me.nav4.Text = "Ext"
        Me.nav4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nav4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nav4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nav4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'navSet
        '
        Me.navSet.BackColor = System.Drawing.Color.Transparent
        Me.navSet.BadgeBorderColor = System.Drawing.Color.White
        Me.navSet.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.navSet.BadgeTextColor = System.Drawing.Color.White
        Me.navSet.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.navSet.BorderRadius = 9999
        Me.navSet.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.navSet.CheckedRingColor = System.Drawing.Color.Empty
        Me.navSet.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.navSet.Circular = True
        Me.navSet.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.navSet.ClipImage = True
        Me.navSet.Cursor = System.Windows.Forms.Cursors.Hand
        Me.navSet.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.navSet.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.navSet.FillColor = System.Drawing.Color.Transparent
        Me.navSet.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.navSet.ForeColor = System.Drawing.Color.White
        Me.navSet.HoverColor = System.Drawing.Color.Transparent
        Me.navSet.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.navSet.HoverRingColor = System.Drawing.Color.Empty
        Me.navSet.HoverRingColor2 = System.Drawing.Color.Empty
        Me.navSet.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.navSet.ImagePadding = 0
        Me.navSet.Location = New System.Drawing.Point(9, 543)
        Me.navSet.Name = "navSet"
        Me.navSet.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(66, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.navSet.PressedColor = System.Drawing.Color.Transparent
        Me.navSet.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.navSet.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.navSet.RingColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.navSet.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.navSet.RingThickness = 2
        Me.navSet.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.navSet.Size = New System.Drawing.Size(38, 38)
        Me.navSet.TabIndex = 5
        Me.navSet.Text = "Set"
        Me.navSet.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.navSet.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.navSet.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.navSet.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblHello
        '
        Me.lblHello.AnimationColor = System.Drawing.Color.Empty
        Me.lblHello.BackGradientColor = System.Drawing.Color.Empty
        Me.lblHello.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblHello.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblHello.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblHello.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold)
        Me.lblHello.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.lblHello.GlowColor = System.Drawing.Color.Empty
        Me.lblHello.HighlightColor = System.Drawing.Color.Empty
        Me.lblHello.LineColor = System.Drawing.Color.Empty
        Me.lblHello.LineGradientColor = System.Drawing.Color.Empty
        Me.lblHello.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblHello.Location = New System.Drawing.Point(79, 12)
        Me.lblHello.Name = "lblHello"
        Me.lblHello.OutlineColor = System.Drawing.Color.Empty
        Me.lblHello.ShadowColor = System.Drawing.Color.Empty
        Me.lblHello.Size = New System.Drawing.Size(480, 35)
        Me.lblHello.TabIndex = 1
        Me.lblHello.Text = "Good evening, Alex"
        Me.lblHello.TextGradientColor = System.Drawing.Color.Empty
        Me.lblHello.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblHello.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblHello.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblHello.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblDate
        '
        Me.lblDate.AnimationColor = System.Drawing.Color.Empty
        Me.lblDate.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDate.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDate.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDate.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDate.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblDate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.lblDate.GlowColor = System.Drawing.Color.Empty
        Me.lblDate.HighlightColor = System.Drawing.Color.Empty
        Me.lblDate.LineColor = System.Drawing.Color.Empty
        Me.lblDate.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDate.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDate.Location = New System.Drawing.Point(79, 45)
        Me.lblDate.Name = "lblDate"
        Me.lblDate.OutlineColor = System.Drawing.Color.Empty
        Me.lblDate.ShadowColor = System.Drawing.Color.Empty
        Me.lblDate.Size = New System.Drawing.Size(343, 19)
        Me.lblDate.TabIndex = 2
        Me.lblDate.Text = "Monday, 30 November  -  Amman"
        Me.lblDate.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDate.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDate.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDate.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDate.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblClock
        '
        Me.lblClock.AnimationColor = System.Drawing.Color.Empty
        Me.lblClock.BackGradientColor = System.Drawing.Color.Empty
        Me.lblClock.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblClock.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblClock.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblClock.Font = New System.Drawing.Font("Segoe UI", 34.0!, System.Drawing.FontStyle.Bold)
        Me.lblClock.ForeColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.lblClock.GlowColor = System.Drawing.Color.Empty
        Me.lblClock.HighlightColor = System.Drawing.Color.Empty
        Me.lblClock.LineColor = System.Drawing.Color.Empty
        Me.lblClock.LineGradientColor = System.Drawing.Color.Empty
        Me.lblClock.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblClock.Location = New System.Drawing.Point(891, 9)
        Me.lblClock.Name = "lblClock"
        Me.lblClock.OutlineColor = System.Drawing.Color.Empty
        Me.lblClock.ShadowColor = System.Drawing.Color.Empty
        Me.lblClock.Size = New System.Drawing.Size(249, 50)
        Me.lblClock.TabIndex = 3
        Me.lblClock.Text = "21:47"
        Me.lblClock.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblClock.TextGradientColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblClock.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblClock.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblClock.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblClock.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'txtSearch
        '
        Me.txtSearch.AccentColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.txtSearch.BorderColor = System.Drawing.Color.FromArgb(CType(CType(203, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtSearch.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtSearch.CornerRadius = 27
        Me.txtSearch.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.txtSearch.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtSearch.FillColor = System.Drawing.Color.White
        Me.txtSearch.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtSearch.FocusFillColor = System.Drawing.Color.Empty
        Me.txtSearch.FocusGlow = True
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtSearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtSearch.HelperColor = System.Drawing.Color.Empty
        Me.txtSearch.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtSearch.HoverFillColor = System.Drawing.Color.Empty
        Me.txtSearch.IconColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtSearch.LabelColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtSearch.LeftIcon = monstermcGuiDll.MTextIcon.Search
        Me.txtSearch.Location = New System.Drawing.Point(79, 75)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtSearch.PlaceholderText = "Search the web or type a URL"
        Me.txtSearch.Size = New System.Drawing.Size(669, 47)
        Me.txtSearch.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtSearch.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtSearch.TabIndex = 4
        Me.txtSearch.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtSearch.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtSearch.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtSearch.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtSearch.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'btnSearch
        '
        Me.btnSearch.BackColor = System.Drawing.Color.Transparent
        Me.btnSearch.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnSearch.BorderRadius = 27
        Me.btnSearch.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnSearch.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnSearch.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnSearch.FillColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.btnSearch.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.btnSearch.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnSearch.ForeColor = System.Drawing.Color.White
        Me.btnSearch.HoverColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.btnSearch.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.btnSearch.HoverTextColor = System.Drawing.Color.Empty
        Me.btnSearch.Location = New System.Drawing.Point(758, 75)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.PressedColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.btnSearch.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.btnSearch.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnSearch.Size = New System.Drawing.Size(111, 47)
        Me.btnSearch.TabIndex = 5
        Me.btnSearch.Text = "Search"
        Me.btnSearch.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnSearch.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnSearch.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnSearch.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'dial0
        '
        Me.dial0.BackColor = System.Drawing.Color.Transparent
        Me.dial0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.dial0.BorderRadius = 18
        Me.dial0.CheckedBorderColor = System.Drawing.Color.White
        Me.dial0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.dial0.CountBackColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dial0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.dial0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.dial0.FillColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.dial0.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.dial0.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.dial0.ForeColor = System.Drawing.Color.White
        Me.dial0.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dial0.HoverColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.dial0.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.dial0.ImageSize = 40
        Me.dial0.Location = New System.Drawing.Point(79, 142)
        Me.dial0.Name = "dial0"
        Me.dial0.PressedColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(96, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.dial0.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.dial0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dial0.Size = New System.Drawing.Size(90, 75)
        Me.dial0.SubtitleColor = System.Drawing.Color.Empty
        Me.dial0.TabIndex = 6
        Me.dial0.Text = "Mail"
        Me.dial0.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.dial0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.dial0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.dial0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dial0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'dial1
        '
        Me.dial1.BackColor = System.Drawing.Color.Transparent
        Me.dial1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.dial1.BorderRadius = 18
        Me.dial1.CheckedBorderColor = System.Drawing.Color.White
        Me.dial1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.dial1.CountBackColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dial1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.dial1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.dial1.FillColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.dial1.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dial1.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.dial1.ForeColor = System.Drawing.Color.White
        Me.dial1.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dial1.HoverColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dial1.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.dial1.ImageSize = 40
        Me.dial1.Location = New System.Drawing.Point(177, 142)
        Me.dial1.Name = "dial1"
        Me.dial1.PressedColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(96, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.dial1.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.dial1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dial1.Size = New System.Drawing.Size(90, 75)
        Me.dial1.SubtitleColor = System.Drawing.Color.Empty
        Me.dial1.TabIndex = 7
        Me.dial1.Text = "Calendar"
        Me.dial1.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.dial1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.dial1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.dial1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dial1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'dial2
        '
        Me.dial2.BackColor = System.Drawing.Color.Transparent
        Me.dial2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.dial2.BorderRadius = 18
        Me.dial2.CheckedBorderColor = System.Drawing.Color.White
        Me.dial2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.dial2.CountBackColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dial2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.dial2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.dial2.FillColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.dial2.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.dial2.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.dial2.ForeColor = System.Drawing.Color.White
        Me.dial2.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dial2.HoverColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.dial2.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.dial2.ImageSize = 40
        Me.dial2.Location = New System.Drawing.Point(276, 142)
        Me.dial2.Name = "dial2"
        Me.dial2.PressedColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(96, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.dial2.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.dial2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dial2.Size = New System.Drawing.Size(90, 75)
        Me.dial2.SubtitleColor = System.Drawing.Color.Empty
        Me.dial2.TabIndex = 8
        Me.dial2.Text = "GitHub"
        Me.dial2.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.dial2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.dial2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.dial2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dial2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'dial3
        '
        Me.dial3.BackColor = System.Drawing.Color.Transparent
        Me.dial3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.dial3.BorderRadius = 18
        Me.dial3.CheckedBorderColor = System.Drawing.Color.White
        Me.dial3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.dial3.CountBackColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dial3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.dial3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.dial3.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.dial3.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.dial3.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.dial3.ForeColor = System.Drawing.Color.White
        Me.dial3.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dial3.HoverColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.dial3.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.dial3.ImageSize = 40
        Me.dial3.Location = New System.Drawing.Point(375, 142)
        Me.dial3.Name = "dial3"
        Me.dial3.PressedColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(96, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.dial3.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.dial3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dial3.Size = New System.Drawing.Size(90, 75)
        Me.dial3.SubtitleColor = System.Drawing.Color.Empty
        Me.dial3.TabIndex = 9
        Me.dial3.Text = "News"
        Me.dial3.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.dial3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.dial3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.dial3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dial3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'dial4
        '
        Me.dial4.BackColor = System.Drawing.Color.Transparent
        Me.dial4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.dial4.BorderRadius = 18
        Me.dial4.CheckedBorderColor = System.Drawing.Color.White
        Me.dial4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.dial4.CountBackColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dial4.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.dial4.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.dial4.FillColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.dial4.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.dial4.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.dial4.ForeColor = System.Drawing.Color.White
        Me.dial4.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dial4.HoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.dial4.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.dial4.ImageSize = 40
        Me.dial4.Location = New System.Drawing.Point(473, 142)
        Me.dial4.Name = "dial4"
        Me.dial4.PressedColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(96, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.dial4.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.dial4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dial4.Size = New System.Drawing.Size(90, 75)
        Me.dial4.SubtitleColor = System.Drawing.Color.Empty
        Me.dial4.TabIndex = 10
        Me.dial4.Text = "Maps"
        Me.dial4.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.dial4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.dial4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.dial4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dial4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'dial5
        '
        Me.dial5.BackColor = System.Drawing.Color.Transparent
        Me.dial5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.dial5.BorderRadius = 18
        Me.dial5.CheckedBorderColor = System.Drawing.Color.White
        Me.dial5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.dial5.CountBackColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dial5.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.dial5.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.dial5.FillColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(22, Byte), Integer))
        Me.dial5.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.dial5.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.dial5.ForeColor = System.Drawing.Color.White
        Me.dial5.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dial5.HoverColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.dial5.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(22, Byte), Integer))
        Me.dial5.ImageSize = 40
        Me.dial5.Location = New System.Drawing.Point(572, 142)
        Me.dial5.Name = "dial5"
        Me.dial5.PressedColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(96, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.dial5.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.dial5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dial5.Size = New System.Drawing.Size(90, 75)
        Me.dial5.SubtitleColor = System.Drawing.Color.Empty
        Me.dial5.TabIndex = 11
        Me.dial5.Text = "Music"
        Me.dial5.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.dial5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.dial5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.dial5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dial5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'dial6
        '
        Me.dial6.BackColor = System.Drawing.Color.Transparent
        Me.dial6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.dial6.BorderRadius = 18
        Me.dial6.CheckedBorderColor = System.Drawing.Color.White
        Me.dial6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.dial6.CountBackColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dial6.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.dial6.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.dial6.FillColor = System.Drawing.Color.FromArgb(CType(CType(234, Byte), Integer), CType(CType(179, Byte), Integer), CType(CType(8, Byte), Integer))
        Me.dial6.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(21, Byte), Integer))
        Me.dial6.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.dial6.ForeColor = System.Drawing.Color.White
        Me.dial6.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dial6.HoverColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(21, Byte), Integer))
        Me.dial6.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(234, Byte), Integer), CType(CType(179, Byte), Integer), CType(CType(8, Byte), Integer))
        Me.dial6.ImageSize = 40
        Me.dial6.Location = New System.Drawing.Point(670, 142)
        Me.dial6.Name = "dial6"
        Me.dial6.PressedColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(96, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.dial6.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.dial6.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dial6.Size = New System.Drawing.Size(90, 75)
        Me.dial6.SubtitleColor = System.Drawing.Color.Empty
        Me.dial6.TabIndex = 12
        Me.dial6.Text = "Photos"
        Me.dial6.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.dial6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.dial6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.dial6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dial6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'dial7
        '
        Me.dial7.BackColor = System.Drawing.Color.Transparent
        Me.dial7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.dial7.BorderRadius = 18
        Me.dial7.CheckedBorderColor = System.Drawing.Color.White
        Me.dial7.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.dial7.CountBackColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dial7.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.dial7.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.dial7.FillColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.dial7.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.dial7.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.dial7.ForeColor = System.Drawing.Color.White
        Me.dial7.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dial7.HoverColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.dial7.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.dial7.ImageSize = 40
        Me.dial7.Location = New System.Drawing.Point(769, 142)
        Me.dial7.Name = "dial7"
        Me.dial7.PressedColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(96, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.dial7.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.dial7.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dial7.Size = New System.Drawing.Size(90, 75)
        Me.dial7.SubtitleColor = System.Drawing.Color.Empty
        Me.dial7.TabIndex = 13
        Me.dial7.Text = "Shop"
        Me.dial7.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.dial7.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.dial7.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.dial7.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dial7.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nc0
        '
        Me.nc0.BackColor = System.Drawing.Color.Transparent
        Me.nc0.Controls.Add(Me.cv0)
        Me.nc0.Controls.Add(Me.ct0)
        Me.nc0.Controls.Add(Me.nt0)
        Me.nc0.Controls.Add(Me.nm0)
        Me.nc0.Controls.Add(Me.nh0)
        Me.nc0.Controls.Add(Me.rt0)
        Me.nc0.FillColor2 = System.Drawing.Color.Empty
        Me.nc0.HoverFillColor = System.Drawing.Color.Empty
        Me.nc0.LightColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.nc0.Location = New System.Drawing.Point(72, 237)
        Me.nc0.Name = "nc0"
        Me.nc0.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.nc0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.nc0.ShadowOffsetY = 4
        Me.nc0.ShadowOpacity = 20
        Me.nc0.ShadowSize = 8
        Me.nc0.Size = New System.Drawing.Size(271, 274)
        Me.nc0.TabIndex = 14
        '
        'cv0
        '
        Me.cv0.BackColor = System.Drawing.Color.Transparent
        Me.cv0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.cv0.BorderGradientColor = System.Drawing.Color.Empty
        Me.cv0.BorderRadius = 14
        Me.cv0.BorderThickness = 0
        Me.cv0.FillColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.cv0.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.cv0.GradientAngle = 30.0!
        Me.cv0.HoverBorderColor = System.Drawing.Color.Empty
        Me.cv0.HoverFillColor = System.Drawing.Color.Empty
        Me.cv0.Location = New System.Drawing.Point(17, 14)
        Me.cv0.Name = "cv0"
        Me.cv0.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cv0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cv0.Size = New System.Drawing.Size(237, 111)
        Me.cv0.TabIndex = 0
        '
        'ct0
        '
        Me.ct0.AnimationColor = System.Drawing.Color.Empty
        Me.ct0.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.ct0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ct0.BorderRadius = 11
        Me.ct0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ct0.DisabledForeColor = System.Drawing.Color.Empty
        Me.ct0.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.ct0.ForeColor = System.Drawing.Color.White
        Me.ct0.GlowColor = System.Drawing.Color.Empty
        Me.ct0.HighlightColor = System.Drawing.Color.Empty
        Me.ct0.LineColor = System.Drawing.Color.Empty
        Me.ct0.LineGradientColor = System.Drawing.Color.Empty
        Me.ct0.LinkHoverColor = System.Drawing.Color.Empty
        Me.ct0.Location = New System.Drawing.Point(27, 24)
        Me.ct0.Name = "ct0"
        Me.ct0.OutlineColor = System.Drawing.Color.Empty
        Me.ct0.ShadowColor = System.Drawing.Color.Empty
        Me.ct0.Size = New System.Drawing.Size(60, 19)
        Me.ct0.TabIndex = 1
        Me.ct0.Text = "Design"
        Me.ct0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ct0.TextGradientColor = System.Drawing.Color.Empty
        Me.ct0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ct0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ct0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ct0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nt0
        '
        Me.nt0.AnimationColor = System.Drawing.Color.Empty
        Me.nt0.BackGradientColor = System.Drawing.Color.Empty
        Me.nt0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nt0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nt0.DisabledForeColor = System.Drawing.Color.Empty
        Me.nt0.Font = New System.Drawing.Font("Segoe UI", 13.0!)
        Me.nt0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.nt0.GlowColor = System.Drawing.Color.Empty
        Me.nt0.HighlightColor = System.Drawing.Color.Empty
        Me.nt0.LineColor = System.Drawing.Color.Empty
        Me.nt0.LineGradientColor = System.Drawing.Color.Empty
        Me.nt0.LinkHoverColor = System.Drawing.Color.Empty
        Me.nt0.Location = New System.Drawing.Point(21, 135)
        Me.nt0.Name = "nt0"
        Me.nt0.OutlineColor = System.Drawing.Color.Empty
        Me.nt0.ShadowColor = System.Drawing.Color.Empty
        Me.nt0.Size = New System.Drawing.Size(230, 52)
        Me.nt0.TabIndex = 2
        Me.nt0.Text = "How glass interfaces came back"
        Me.nt0.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.nt0.TextGradientColor = System.Drawing.Color.Empty
        Me.nt0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nt0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nt0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nt0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.nt0.WordWrap = True
        '
        'nm0
        '
        Me.nm0.AnimationColor = System.Drawing.Color.Empty
        Me.nm0.BackGradientColor = System.Drawing.Color.Empty
        Me.nm0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nm0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nm0.DisabledForeColor = System.Drawing.Color.Empty
        Me.nm0.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.nm0.GlowColor = System.Drawing.Color.Empty
        Me.nm0.HighlightColor = System.Drawing.Color.Empty
        Me.nm0.LineColor = System.Drawing.Color.Empty
        Me.nm0.LineGradientColor = System.Drawing.Color.Empty
        Me.nm0.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm0.Location = New System.Drawing.Point(21, 189)
        Me.nm0.Name = "nm0"
        Me.nm0.OutlineColor = System.Drawing.Color.Empty
        Me.nm0.ShadowColor = System.Drawing.Color.Empty
        Me.nm0.Size = New System.Drawing.Size(230, 17)
        Me.nm0.TabIndex = 3
        Me.nm0.Text = "The Verge  -  4 min"
        Me.nm0.TextGradientColor = System.Drawing.Color.Empty
        Me.nm0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nh0
        '
        Me.nh0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nh0.ColorHover = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.nh0.ColorNone = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(180, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.nh0.CornerRadius = 10
        Me.nh0.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.nh0.FillHoverColor = System.Drawing.Color.Empty
        Me.nh0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.nh0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.nh0.HoverEffect = monstermcGuiDll.MHoverEffectStyle.SlideFill
        Me.nh0.Location = New System.Drawing.Point(21, 218)
        Me.nh0.Name = "nh0"
        Me.nh0.Size = New System.Drawing.Size(103, 29)
        Me.nh0.TabIndex = 4
        Me.nh0.Text = "Read more"
        Me.nh0.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.nh0.TextHoverColor = System.Drawing.Color.Empty
        Me.nh0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nh0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nh0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nh0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rt0
        '
        Me.rt0.BackColor = System.Drawing.Color.Transparent
        Me.rt0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rt0.EmptyColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.rt0.FilledColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rt0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.rt0.HoverColor = System.Drawing.Color.Empty
        Me.rt0.Location = New System.Drawing.Point(158, 222)
        Me.rt0.Name = "rt0"
        Me.rt0.SecondaryColor = System.Drawing.Color.Empty
        Me.rt0.Size = New System.Drawing.Size(86, 23)
        Me.rt0.StarSize = 16
        Me.rt0.TabIndex = 5
        Me.rt0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rt0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rt0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rt0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.rt0.Value = 4.0!
        '
        'nc1
        '
        Me.nc1.BackColor = System.Drawing.Color.Transparent
        Me.nc1.Controls.Add(Me.cv1)
        Me.nc1.Controls.Add(Me.ct1)
        Me.nc1.Controls.Add(Me.nt1)
        Me.nc1.Controls.Add(Me.nm1)
        Me.nc1.Controls.Add(Me.nh1)
        Me.nc1.Controls.Add(Me.rt1)
        Me.nc1.FillColor2 = System.Drawing.Color.Empty
        Me.nc1.HoverFillColor = System.Drawing.Color.Empty
        Me.nc1.LightColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.nc1.Location = New System.Drawing.Point(343, 237)
        Me.nc1.Name = "nc1"
        Me.nc1.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.nc1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.nc1.ShadowOffsetY = 4
        Me.nc1.ShadowOpacity = 20
        Me.nc1.ShadowSize = 8
        Me.nc1.Size = New System.Drawing.Size(271, 274)
        Me.nc1.TabIndex = 15
        '
        'cv1
        '
        Me.cv1.BackColor = System.Drawing.Color.Transparent
        Me.cv1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.cv1.BorderGradientColor = System.Drawing.Color.Empty
        Me.cv1.BorderRadius = 14
        Me.cv1.BorderThickness = 0
        Me.cv1.FillColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.cv1.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.cv1.GradientAngle = 30.0!
        Me.cv1.HoverBorderColor = System.Drawing.Color.Empty
        Me.cv1.HoverFillColor = System.Drawing.Color.Empty
        Me.cv1.Location = New System.Drawing.Point(17, 14)
        Me.cv1.Name = "cv1"
        Me.cv1.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cv1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cv1.Size = New System.Drawing.Size(237, 111)
        Me.cv1.TabIndex = 0
        '
        'ct1
        '
        Me.ct1.AnimationColor = System.Drawing.Color.Empty
        Me.ct1.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.ct1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ct1.BorderRadius = 11
        Me.ct1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ct1.DisabledForeColor = System.Drawing.Color.Empty
        Me.ct1.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.ct1.ForeColor = System.Drawing.Color.White
        Me.ct1.GlowColor = System.Drawing.Color.Empty
        Me.ct1.HighlightColor = System.Drawing.Color.Empty
        Me.ct1.LineColor = System.Drawing.Color.Empty
        Me.ct1.LineGradientColor = System.Drawing.Color.Empty
        Me.ct1.LinkHoverColor = System.Drawing.Color.Empty
        Me.ct1.Location = New System.Drawing.Point(27, 24)
        Me.ct1.Name = "ct1"
        Me.ct1.OutlineColor = System.Drawing.Color.Empty
        Me.ct1.ShadowColor = System.Drawing.Color.Empty
        Me.ct1.Size = New System.Drawing.Size(60, 19)
        Me.ct1.TabIndex = 1
        Me.ct1.Text = "Tech"
        Me.ct1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ct1.TextGradientColor = System.Drawing.Color.Empty
        Me.ct1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ct1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ct1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ct1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nt1
        '
        Me.nt1.AnimationColor = System.Drawing.Color.Empty
        Me.nt1.BackGradientColor = System.Drawing.Color.Empty
        Me.nt1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nt1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nt1.DisabledForeColor = System.Drawing.Color.Empty
        Me.nt1.Font = New System.Drawing.Font("Segoe UI", 13.0!)
        Me.nt1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.nt1.GlowColor = System.Drawing.Color.Empty
        Me.nt1.HighlightColor = System.Drawing.Color.Empty
        Me.nt1.LineColor = System.Drawing.Color.Empty
        Me.nt1.LineGradientColor = System.Drawing.Color.Empty
        Me.nt1.LinkHoverColor = System.Drawing.Color.Empty
        Me.nt1.Location = New System.Drawing.Point(21, 135)
        Me.nt1.Name = "nt1"
        Me.nt1.OutlineColor = System.Drawing.Color.Empty
        Me.nt1.ShadowColor = System.Drawing.Color.Empty
        Me.nt1.Size = New System.Drawing.Size(230, 52)
        Me.nt1.TabIndex = 2
        Me.nt1.Text = "A faster way to render in .NET"
        Me.nt1.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.nt1.TextGradientColor = System.Drawing.Color.Empty
        Me.nt1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nt1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nt1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nt1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.nt1.WordWrap = True
        '
        'nm1
        '
        Me.nm1.AnimationColor = System.Drawing.Color.Empty
        Me.nm1.BackGradientColor = System.Drawing.Color.Empty
        Me.nm1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nm1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nm1.DisabledForeColor = System.Drawing.Color.Empty
        Me.nm1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.nm1.GlowColor = System.Drawing.Color.Empty
        Me.nm1.HighlightColor = System.Drawing.Color.Empty
        Me.nm1.LineColor = System.Drawing.Color.Empty
        Me.nm1.LineGradientColor = System.Drawing.Color.Empty
        Me.nm1.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm1.Location = New System.Drawing.Point(21, 189)
        Me.nm1.Name = "nm1"
        Me.nm1.OutlineColor = System.Drawing.Color.Empty
        Me.nm1.ShadowColor = System.Drawing.Color.Empty
        Me.nm1.Size = New System.Drawing.Size(230, 17)
        Me.nm1.TabIndex = 3
        Me.nm1.Text = "Dev Weekly  -  6 min"
        Me.nm1.TextGradientColor = System.Drawing.Color.Empty
        Me.nm1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nh1
        '
        Me.nh1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nh1.ColorHover = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.nh1.ColorNone = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(180, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.nh1.CornerRadius = 10
        Me.nh1.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.nh1.FillHoverColor = System.Drawing.Color.Empty
        Me.nh1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.nh1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.nh1.HoverEffect = monstermcGuiDll.MHoverEffectStyle.SlideFill
        Me.nh1.Location = New System.Drawing.Point(21, 218)
        Me.nh1.Name = "nh1"
        Me.nh1.Size = New System.Drawing.Size(103, 29)
        Me.nh1.TabIndex = 4
        Me.nh1.Text = "Read more"
        Me.nh1.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.nh1.TextHoverColor = System.Drawing.Color.Empty
        Me.nh1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nh1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nh1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nh1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rt1
        '
        Me.rt1.BackColor = System.Drawing.Color.Transparent
        Me.rt1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rt1.EmptyColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.rt1.FilledColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rt1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.rt1.HoverColor = System.Drawing.Color.Empty
        Me.rt1.Location = New System.Drawing.Point(158, 222)
        Me.rt1.Name = "rt1"
        Me.rt1.SecondaryColor = System.Drawing.Color.Empty
        Me.rt1.Size = New System.Drawing.Size(86, 23)
        Me.rt1.StarSize = 16
        Me.rt1.TabIndex = 5
        Me.rt1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rt1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rt1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rt1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.rt1.Value = 5.0!
        '
        'nc2
        '
        Me.nc2.BackColor = System.Drawing.Color.Transparent
        Me.nc2.Controls.Add(Me.cv2)
        Me.nc2.Controls.Add(Me.ct2)
        Me.nc2.Controls.Add(Me.nt2)
        Me.nc2.Controls.Add(Me.nm2)
        Me.nc2.Controls.Add(Me.nh2)
        Me.nc2.Controls.Add(Me.rt2)
        Me.nc2.FillColor2 = System.Drawing.Color.Empty
        Me.nc2.HoverFillColor = System.Drawing.Color.Empty
        Me.nc2.LightColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.nc2.Location = New System.Drawing.Point(614, 237)
        Me.nc2.Name = "nc2"
        Me.nc2.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.nc2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.nc2.ShadowOffsetY = 4
        Me.nc2.ShadowOpacity = 20
        Me.nc2.ShadowSize = 8
        Me.nc2.Size = New System.Drawing.Size(271, 274)
        Me.nc2.TabIndex = 16
        '
        'cv2
        '
        Me.cv2.BackColor = System.Drawing.Color.Transparent
        Me.cv2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.cv2.BorderGradientColor = System.Drawing.Color.Empty
        Me.cv2.BorderRadius = 14
        Me.cv2.BorderThickness = 0
        Me.cv2.FillColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.cv2.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(21, Byte), Integer))
        Me.cv2.GradientAngle = 30.0!
        Me.cv2.HoverBorderColor = System.Drawing.Color.Empty
        Me.cv2.HoverFillColor = System.Drawing.Color.Empty
        Me.cv2.Location = New System.Drawing.Point(17, 14)
        Me.cv2.Name = "cv2"
        Me.cv2.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cv2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cv2.Size = New System.Drawing.Size(237, 111)
        Me.cv2.TabIndex = 0
        '
        'ct2
        '
        Me.ct2.AnimationColor = System.Drawing.Color.Empty
        Me.ct2.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.ct2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ct2.BorderRadius = 11
        Me.ct2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ct2.DisabledForeColor = System.Drawing.Color.Empty
        Me.ct2.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.ct2.ForeColor = System.Drawing.Color.White
        Me.ct2.GlowColor = System.Drawing.Color.Empty
        Me.ct2.HighlightColor = System.Drawing.Color.Empty
        Me.ct2.LineColor = System.Drawing.Color.Empty
        Me.ct2.LineGradientColor = System.Drawing.Color.Empty
        Me.ct2.LinkHoverColor = System.Drawing.Color.Empty
        Me.ct2.Location = New System.Drawing.Point(27, 24)
        Me.ct2.Name = "ct2"
        Me.ct2.OutlineColor = System.Drawing.Color.Empty
        Me.ct2.ShadowColor = System.Drawing.Color.Empty
        Me.ct2.Size = New System.Drawing.Size(60, 19)
        Me.ct2.TabIndex = 1
        Me.ct2.Text = "Travel"
        Me.ct2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ct2.TextGradientColor = System.Drawing.Color.Empty
        Me.ct2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ct2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ct2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ct2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nt2
        '
        Me.nt2.AnimationColor = System.Drawing.Color.Empty
        Me.nt2.BackGradientColor = System.Drawing.Color.Empty
        Me.nt2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nt2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nt2.DisabledForeColor = System.Drawing.Color.Empty
        Me.nt2.Font = New System.Drawing.Font("Segoe UI", 13.0!)
        Me.nt2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.nt2.GlowColor = System.Drawing.Color.Empty
        Me.nt2.HighlightColor = System.Drawing.Color.Empty
        Me.nt2.LineColor = System.Drawing.Color.Empty
        Me.nt2.LineGradientColor = System.Drawing.Color.Empty
        Me.nt2.LinkHoverColor = System.Drawing.Color.Empty
        Me.nt2.Location = New System.Drawing.Point(21, 135)
        Me.nt2.Name = "nt2"
        Me.nt2.OutlineColor = System.Drawing.Color.Empty
        Me.nt2.ShadowColor = System.Drawing.Color.Empty
        Me.nt2.Size = New System.Drawing.Size(230, 52)
        Me.nt2.TabIndex = 2
        Me.nt2.Text = "Hidden cafes of old Amman"
        Me.nt2.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.nt2.TextGradientColor = System.Drawing.Color.Empty
        Me.nt2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nt2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nt2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nt2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.nt2.WordWrap = True
        '
        'nm2
        '
        Me.nm2.AnimationColor = System.Drawing.Color.Empty
        Me.nm2.BackGradientColor = System.Drawing.Color.Empty
        Me.nm2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.nm2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nm2.DisabledForeColor = System.Drawing.Color.Empty
        Me.nm2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.nm2.GlowColor = System.Drawing.Color.Empty
        Me.nm2.HighlightColor = System.Drawing.Color.Empty
        Me.nm2.LineColor = System.Drawing.Color.Empty
        Me.nm2.LineGradientColor = System.Drawing.Color.Empty
        Me.nm2.LinkHoverColor = System.Drawing.Color.Empty
        Me.nm2.Location = New System.Drawing.Point(21, 189)
        Me.nm2.Name = "nm2"
        Me.nm2.OutlineColor = System.Drawing.Color.Empty
        Me.nm2.ShadowColor = System.Drawing.Color.Empty
        Me.nm2.Size = New System.Drawing.Size(230, 17)
        Me.nm2.TabIndex = 3
        Me.nm2.Text = "Journeys  -  3 min"
        Me.nm2.TextGradientColor = System.Drawing.Color.Empty
        Me.nm2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nm2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nm2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nm2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'nh2
        '
        Me.nh2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.nh2.ColorHover = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.nh2.ColorNone = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(180, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.nh2.CornerRadius = 10
        Me.nh2.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.nh2.FillHoverColor = System.Drawing.Color.Empty
        Me.nh2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.nh2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.nh2.HoverEffect = monstermcGuiDll.MHoverEffectStyle.SlideFill
        Me.nh2.Location = New System.Drawing.Point(21, 218)
        Me.nh2.Name = "nh2"
        Me.nh2.Size = New System.Drawing.Size(103, 29)
        Me.nh2.TabIndex = 4
        Me.nh2.Text = "Read more"
        Me.nh2.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.nh2.TextHoverColor = System.Drawing.Color.Empty
        Me.nh2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.nh2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.nh2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.nh2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rt2
        '
        Me.rt2.BackColor = System.Drawing.Color.Transparent
        Me.rt2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rt2.EmptyColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.rt2.FilledColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rt2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.rt2.HoverColor = System.Drawing.Color.Empty
        Me.rt2.Location = New System.Drawing.Point(158, 222)
        Me.rt2.Name = "rt2"
        Me.rt2.SecondaryColor = System.Drawing.Color.Empty
        Me.rt2.Size = New System.Drawing.Size(86, 23)
        Me.rt2.StarSize = 16
        Me.rt2.TabIndex = 5
        Me.rt2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rt2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rt2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rt2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.rt2.Value = 4.0!
        '
        'banner
        '
        Me.banner.BackColor = System.Drawing.Color.Transparent
        Me.banner.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.banner.BorderGradientColor = System.Drawing.Color.Empty
        Me.banner.BorderRadius = 18
        Me.banner.BorderThickness = 0
        Me.banner.Controls.Add(Me.lblBan)
        Me.banner.Controls.Add(Me.lblBan2)
        Me.banner.Controls.Add(Me.btnDefault)
        Me.banner.FillColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.banner.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.banner.GradientAngle = 30.0!
        Me.banner.HoverBorderColor = System.Drawing.Color.Empty
        Me.banner.HoverFillColor = System.Drawing.Color.Empty
        Me.banner.Location = New System.Drawing.Point(79, 525)
        Me.banner.Name = "banner"
        Me.banner.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.banner.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.banner.Size = New System.Drawing.Size(799, 62)
        Me.banner.TabIndex = 17
        '
        'lblBan
        '
        Me.lblBan.AnimationColor = System.Drawing.Color.Empty
        Me.lblBan.BackGradientColor = System.Drawing.Color.Empty
        Me.lblBan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblBan.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblBan.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblBan.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblBan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblBan.GlowColor = System.Drawing.Color.Empty
        Me.lblBan.HighlightColor = System.Drawing.Color.Empty
        Me.lblBan.LineColor = System.Drawing.Color.Empty
        Me.lblBan.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBan.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBan.Location = New System.Drawing.Point(21, 9)
        Me.lblBan.Name = "lblBan"
        Me.lblBan.OutlineColor = System.Drawing.Color.Empty
        Me.lblBan.ShadowColor = System.Drawing.Color.Empty
        Me.lblBan.Size = New System.Drawing.Size(480, 24)
        Me.lblBan.TabIndex = 0
        Me.lblBan.Text = "Make Nova your default browser"
        Me.lblBan.TextGradientColor = System.Drawing.Color.Empty
        Me.lblBan.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBan.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBan.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBan.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblBan2
        '
        Me.lblBan2.AnimationColor = System.Drawing.Color.Empty
        Me.lblBan2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblBan2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblBan2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblBan2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblBan2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblBan2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblBan2.GlowColor = System.Drawing.Color.Empty
        Me.lblBan2.HighlightColor = System.Drawing.Color.Empty
        Me.lblBan2.LineColor = System.Drawing.Color.Empty
        Me.lblBan2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBan2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBan2.Location = New System.Drawing.Point(21, 33)
        Me.lblBan2.Name = "lblBan2"
        Me.lblBan2.OutlineColor = System.Drawing.Color.Empty
        Me.lblBan2.ShadowColor = System.Drawing.Color.Empty
        Me.lblBan2.Size = New System.Drawing.Size(480, 19)
        Me.lblBan2.TabIndex = 1
        Me.lblBan2.Text = "Faster pages, built-in tracker blocking and sync across devices."
        Me.lblBan2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblBan2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBan2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBan2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBan2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnDefault
        '
        Me.btnDefault.BackColor = System.Drawing.Color.Transparent
        Me.btnDefault.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnDefault.BorderRadius = 20
        Me.btnDefault.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnDefault.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnDefault.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnDefault.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnDefault.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnDefault.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnDefault.ForeColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.btnDefault.HoverColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnDefault.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnDefault.HoverTextColor = System.Drawing.Color.Empty
        Me.btnDefault.Location = New System.Drawing.Point(626, 14)
        Me.btnDefault.Name = "btnDefault"
        Me.btnDefault.PressedColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.btnDefault.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(215, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.btnDefault.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnDefault.Size = New System.Drawing.Size(151, 35)
        Me.btnDefault.TabIndex = 2
        Me.btnDefault.Text = "Set as default"
        Me.btnDefault.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnDefault.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnDefault.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnDefault.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardWx
        '
        Me.cardWx.BackColor = System.Drawing.Color.Transparent
        Me.cardWx.Controls.Add(Me.lblWxT)
        Me.cardWx.Controls.Add(Me.gaWx)
        Me.cardWx.Controls.Add(Me.lblWx1)
        Me.cardWx.Controls.Add(Me.lblWx2)
        Me.cardWx.Controls.Add(Me.lblWx3)
        Me.cardWx.Controls.Add(Me.wxd0)
        Me.cardWx.Controls.Add(Me.wxd1)
        Me.cardWx.Controls.Add(Me.wxd2)
        Me.cardWx.FillColor2 = System.Drawing.Color.Empty
        Me.cardWx.HoverFillColor = System.Drawing.Color.Empty
        Me.cardWx.LightColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardWx.Location = New System.Drawing.Point(888, 139)
        Me.cardWx.Name = "cardWx"
        Me.cardWx.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.cardWx.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.cardWx.ShadowOffsetY = 4
        Me.cardWx.ShadowOpacity = 20
        Me.cardWx.ShadowSize = 8
        Me.cardWx.Size = New System.Drawing.Size(271, 215)
        Me.cardWx.TabIndex = 18
        '
        'lblWxT
        '
        Me.lblWxT.AnimationColor = System.Drawing.Color.Empty
        Me.lblWxT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblWxT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblWxT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblWxT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblWxT.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblWxT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.lblWxT.GlowColor = System.Drawing.Color.Empty
        Me.lblWxT.HighlightColor = System.Drawing.Color.Empty
        Me.lblWxT.LineColor = System.Drawing.Color.Empty
        Me.lblWxT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblWxT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblWxT.Location = New System.Drawing.Point(22, 14)
        Me.lblWxT.Name = "lblWxT"
        Me.lblWxT.OutlineColor = System.Drawing.Color.Empty
        Me.lblWxT.ShadowColor = System.Drawing.Color.Empty
        Me.lblWxT.Size = New System.Drawing.Size(171, 21)
        Me.lblWxT.TabIndex = 0
        Me.lblWxT.Text = "Weather"
        Me.lblWxT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblWxT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblWxT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblWxT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblWxT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'gaWx
        '
        Me.gaWx.BackColor = System.Drawing.Color.Transparent
        Me.gaWx.Caption = "Amman"
        Me.gaWx.CaptionFont = Nothing
        Me.gaWx.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gaWx.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.gaWx.Location = New System.Drawing.Point(19, 38)
        Me.gaWx.Maximum = 50.0!
        Me.gaWx.Name = "gaWx"
        Me.gaWx.SecondaryColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.gaWx.Size = New System.Drawing.Size(120, 121)
        Me.gaWx.Suffix = " C"
        Me.gaWx.TabIndex = 1
        Me.gaWx.TabStop = False
        Me.gaWx.Thickness = 11
        Me.gaWx.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gaWx.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gaWx.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gaWx.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gaWx.TrackColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.gaWx.Value = 24.0!
        Me.gaWx.ValueColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.gaWx.ValueFont = Nothing
        '
        'lblWx1
        '
        Me.lblWx1.AnimationColor = System.Drawing.Color.Empty
        Me.lblWx1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblWx1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblWx1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblWx1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblWx1.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblWx1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.lblWx1.GlowColor = System.Drawing.Color.Empty
        Me.lblWx1.HighlightColor = System.Drawing.Color.Empty
        Me.lblWx1.LineColor = System.Drawing.Color.Empty
        Me.lblWx1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblWx1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblWx1.Location = New System.Drawing.Point(144, 55)
        Me.lblWx1.Name = "lblWx1"
        Me.lblWx1.OutlineColor = System.Drawing.Color.Empty
        Me.lblWx1.ShadowColor = System.Drawing.Color.Empty
        Me.lblWx1.Size = New System.Drawing.Size(103, 21)
        Me.lblWx1.TabIndex = 2
        Me.lblWx1.Text = "Partly cloudy"
        Me.lblWx1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblWx1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblWx1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblWx1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblWx1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblWx2
        '
        Me.lblWx2.AnimationColor = System.Drawing.Color.Empty
        Me.lblWx2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblWx2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblWx2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblWx2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblWx2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblWx2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.lblWx2.GlowColor = System.Drawing.Color.Empty
        Me.lblWx2.HighlightColor = System.Drawing.Color.Empty
        Me.lblWx2.LineColor = System.Drawing.Color.Empty
        Me.lblWx2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblWx2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblWx2.Location = New System.Drawing.Point(144, 78)
        Me.lblWx2.Name = "lblWx2"
        Me.lblWx2.OutlineColor = System.Drawing.Color.Empty
        Me.lblWx2.ShadowColor = System.Drawing.Color.Empty
        Me.lblWx2.Size = New System.Drawing.Size(103, 17)
        Me.lblWx2.TabIndex = 3
        Me.lblWx2.Text = "High 27  -  Low 16"
        Me.lblWx2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblWx2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblWx2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblWx2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblWx2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblWx3
        '
        Me.lblWx3.AnimationColor = System.Drawing.Color.Empty
        Me.lblWx3.BackGradientColor = System.Drawing.Color.Empty
        Me.lblWx3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblWx3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblWx3.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblWx3.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblWx3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.lblWx3.GlowColor = System.Drawing.Color.Empty
        Me.lblWx3.HighlightColor = System.Drawing.Color.Empty
        Me.lblWx3.LineColor = System.Drawing.Color.Empty
        Me.lblWx3.LineGradientColor = System.Drawing.Color.Empty
        Me.lblWx3.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblWx3.Location = New System.Drawing.Point(144, 95)
        Me.lblWx3.Name = "lblWx3"
        Me.lblWx3.OutlineColor = System.Drawing.Color.Empty
        Me.lblWx3.ShadowColor = System.Drawing.Color.Empty
        Me.lblWx3.Size = New System.Drawing.Size(103, 17)
        Me.lblWx3.TabIndex = 4
        Me.lblWx3.Text = "Humidity 42 %"
        Me.lblWx3.TextGradientColor = System.Drawing.Color.Empty
        Me.lblWx3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblWx3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblWx3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblWx3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'wxd0
        '
        Me.wxd0.AnimationColor = System.Drawing.Color.Empty
        Me.wxd0.BackGradientColor = System.Drawing.Color.Empty
        Me.wxd0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.wxd0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.wxd0.DisabledForeColor = System.Drawing.Color.Empty
        Me.wxd0.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.wxd0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.wxd0.GlowColor = System.Drawing.Color.Empty
        Me.wxd0.HighlightColor = System.Drawing.Color.Empty
        Me.wxd0.LineColor = System.Drawing.Color.Empty
        Me.wxd0.LineGradientColor = System.Drawing.Color.Empty
        Me.wxd0.LinkHoverColor = System.Drawing.Color.Empty
        Me.wxd0.Location = New System.Drawing.Point(22, 165)
        Me.wxd0.Name = "wxd0"
        Me.wxd0.OutlineColor = System.Drawing.Color.Empty
        Me.wxd0.ShadowColor = System.Drawing.Color.Empty
        Me.wxd0.Size = New System.Drawing.Size(72, 19)
        Me.wxd0.TabIndex = 5
        Me.wxd0.Text = "Tue  26 C"
        Me.wxd0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.wxd0.TextGradientColor = System.Drawing.Color.Empty
        Me.wxd0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.wxd0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.wxd0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.wxd0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'wxd1
        '
        Me.wxd1.AnimationColor = System.Drawing.Color.Empty
        Me.wxd1.BackGradientColor = System.Drawing.Color.Empty
        Me.wxd1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.wxd1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.wxd1.DisabledForeColor = System.Drawing.Color.Empty
        Me.wxd1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.wxd1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.wxd1.GlowColor = System.Drawing.Color.Empty
        Me.wxd1.HighlightColor = System.Drawing.Color.Empty
        Me.wxd1.LineColor = System.Drawing.Color.Empty
        Me.wxd1.LineGradientColor = System.Drawing.Color.Empty
        Me.wxd1.LinkHoverColor = System.Drawing.Color.Empty
        Me.wxd1.Location = New System.Drawing.Point(98, 165)
        Me.wxd1.Name = "wxd1"
        Me.wxd1.OutlineColor = System.Drawing.Color.Empty
        Me.wxd1.ShadowColor = System.Drawing.Color.Empty
        Me.wxd1.Size = New System.Drawing.Size(72, 19)
        Me.wxd1.TabIndex = 6
        Me.wxd1.Text = "Wed  25 C"
        Me.wxd1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.wxd1.TextGradientColor = System.Drawing.Color.Empty
        Me.wxd1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.wxd1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.wxd1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.wxd1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'wxd2
        '
        Me.wxd2.AnimationColor = System.Drawing.Color.Empty
        Me.wxd2.BackGradientColor = System.Drawing.Color.Empty
        Me.wxd2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.wxd2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.wxd2.DisabledForeColor = System.Drawing.Color.Empty
        Me.wxd2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.wxd2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.wxd2.GlowColor = System.Drawing.Color.Empty
        Me.wxd2.HighlightColor = System.Drawing.Color.Empty
        Me.wxd2.LineColor = System.Drawing.Color.Empty
        Me.wxd2.LineGradientColor = System.Drawing.Color.Empty
        Me.wxd2.LinkHoverColor = System.Drawing.Color.Empty
        Me.wxd2.Location = New System.Drawing.Point(173, 165)
        Me.wxd2.Name = "wxd2"
        Me.wxd2.OutlineColor = System.Drawing.Color.Empty
        Me.wxd2.ShadowColor = System.Drawing.Color.Empty
        Me.wxd2.Size = New System.Drawing.Size(72, 19)
        Me.wxd2.TabIndex = 7
        Me.wxd2.Text = "Thu  22 C"
        Me.wxd2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.wxd2.TextGradientColor = System.Drawing.Color.Empty
        Me.wxd2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.wxd2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.wxd2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.wxd2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardPv
        '
        Me.cardPv.BackColor = System.Drawing.Color.Transparent
        Me.cardPv.Controls.Add(Me.lblPvT)
        Me.cardPv.Controls.Add(Me.lblPvN)
        Me.cardPv.Controls.Add(Me.lblPvS)
        Me.cardPv.Controls.Add(Me.lblPv0)
        Me.cardPv.Controls.Add(Me.swPv0)
        Me.cardPv.Controls.Add(Me.lblPv1)
        Me.cardPv.Controls.Add(Me.swPv1)
        Me.cardPv.Controls.Add(Me.lblPv2)
        Me.cardPv.Controls.Add(Me.swPv2)
        Me.cardPv.FillColor2 = System.Drawing.Color.Empty
        Me.cardPv.HoverFillColor = System.Drawing.Color.Empty
        Me.cardPv.LightColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardPv.Location = New System.Drawing.Point(888, 354)
        Me.cardPv.Name = "cardPv"
        Me.cardPv.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.cardPv.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.cardPv.ShadowOffsetY = 4
        Me.cardPv.ShadowOpacity = 20
        Me.cardPv.ShadowSize = 8
        Me.cardPv.Size = New System.Drawing.Size(271, 177)
        Me.cardPv.TabIndex = 19
        '
        'lblPvT
        '
        Me.lblPvT.AnimationColor = System.Drawing.Color.Empty
        Me.lblPvT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPvT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPvT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPvT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPvT.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblPvT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.lblPvT.GlowColor = System.Drawing.Color.Empty
        Me.lblPvT.HighlightColor = System.Drawing.Color.Empty
        Me.lblPvT.LineColor = System.Drawing.Color.Empty
        Me.lblPvT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPvT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPvT.Location = New System.Drawing.Point(22, 14)
        Me.lblPvT.Name = "lblPvT"
        Me.lblPvT.OutlineColor = System.Drawing.Color.Empty
        Me.lblPvT.ShadowColor = System.Drawing.Color.Empty
        Me.lblPvT.Size = New System.Drawing.Size(171, 21)
        Me.lblPvT.TabIndex = 0
        Me.lblPvT.Text = "Privacy shield"
        Me.lblPvT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPvT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPvT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPvT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPvT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPvN
        '
        Me.lblPvN.AnimationColor = System.Drawing.Color.Empty
        Me.lblPvN.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPvN.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPvN.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPvN.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPvN.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblPvN.ForeColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.lblPvN.GlowColor = System.Drawing.Color.Empty
        Me.lblPvN.HighlightColor = System.Drawing.Color.Empty
        Me.lblPvN.LineColor = System.Drawing.Color.Empty
        Me.lblPvN.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPvN.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPvN.Location = New System.Drawing.Point(22, 35)
        Me.lblPvN.Name = "lblPvN"
        Me.lblPvN.OutlineColor = System.Drawing.Color.Empty
        Me.lblPvN.ShadowColor = System.Drawing.Color.Empty
        Me.lblPvN.Size = New System.Drawing.Size(86, 35)
        Me.lblPvN.TabIndex = 1
        Me.lblPvN.Text = "1,284"
        Me.lblPvN.TextGradientColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblPvN.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPvN.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPvN.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPvN.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPvS
        '
        Me.lblPvS.AnimationColor = System.Drawing.Color.Empty
        Me.lblPvS.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPvS.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPvS.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPvS.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPvS.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblPvS.ForeColor = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.lblPvS.GlowColor = System.Drawing.Color.Empty
        Me.lblPvS.HighlightColor = System.Drawing.Color.Empty
        Me.lblPvS.LineColor = System.Drawing.Color.Empty
        Me.lblPvS.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPvS.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPvS.Location = New System.Drawing.Point(110, 43)
        Me.lblPvS.Name = "lblPvS"
        Me.lblPvS.OutlineColor = System.Drawing.Color.Empty
        Me.lblPvS.ShadowColor = System.Drawing.Color.Empty
        Me.lblPvS.Size = New System.Drawing.Size(137, 19)
        Me.lblPvS.TabIndex = 2
        Me.lblPvS.Text = "trackers blocked today"
        Me.lblPvS.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPvS.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPvS.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPvS.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPvS.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPv0
        '
        Me.lblPv0.AnimationColor = System.Drawing.Color.Empty
        Me.lblPv0.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPv0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPv0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPv0.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPv0.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblPv0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.lblPv0.GlowColor = System.Drawing.Color.Empty
        Me.lblPv0.HighlightColor = System.Drawing.Color.Empty
        Me.lblPv0.LineColor = System.Drawing.Color.Empty
        Me.lblPv0.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPv0.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPv0.Location = New System.Drawing.Point(22, 76)
        Me.lblPv0.Name = "lblPv0"
        Me.lblPv0.OutlineColor = System.Drawing.Color.Empty
        Me.lblPv0.ShadowColor = System.Drawing.Color.Empty
        Me.lblPv0.Size = New System.Drawing.Size(146, 23)
        Me.lblPv0.TabIndex = 3
        Me.lblPv0.Text = "Block trackers"
        Me.lblPv0.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPv0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPv0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPv0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPv0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swPv0
        '
        Me.swPv0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swPv0.Checked = True
        Me.swPv0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swPv0.GlowColor = System.Drawing.Color.Empty
        Me.swPv0.LabelColor = System.Drawing.Color.Empty
        Me.swPv0.Location = New System.Drawing.Point(194, 76)
        Me.swPv0.Name = "swPv0"
        Me.swPv0.Size = New System.Drawing.Size(51, 23)
        Me.swPv0.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swPv0.SwitchWidth = 50
        Me.swPv0.TabIndex = 4
        Me.swPv0.TextColor = System.Drawing.Color.White
        Me.swPv0.ThumbColorOff = System.Drawing.Color.White
        Me.swPv0.ThumbColorOn = System.Drawing.Color.Empty
        Me.swPv0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swPv0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swPv0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swPv0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swPv0.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.swPv0.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPv1
        '
        Me.lblPv1.AnimationColor = System.Drawing.Color.Empty
        Me.lblPv1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPv1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPv1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPv1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPv1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblPv1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.lblPv1.GlowColor = System.Drawing.Color.Empty
        Me.lblPv1.HighlightColor = System.Drawing.Color.Empty
        Me.lblPv1.LineColor = System.Drawing.Color.Empty
        Me.lblPv1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPv1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPv1.Location = New System.Drawing.Point(22, 106)
        Me.lblPv1.Name = "lblPv1"
        Me.lblPv1.OutlineColor = System.Drawing.Color.Empty
        Me.lblPv1.ShadowColor = System.Drawing.Color.Empty
        Me.lblPv1.Size = New System.Drawing.Size(146, 23)
        Me.lblPv1.TabIndex = 5
        Me.lblPv1.Text = "HTTPS only"
        Me.lblPv1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPv1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPv1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPv1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPv1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swPv1
        '
        Me.swPv1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swPv1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swPv1.GlowColor = System.Drawing.Color.Empty
        Me.swPv1.LabelColor = System.Drawing.Color.Empty
        Me.swPv1.Location = New System.Drawing.Point(194, 106)
        Me.swPv1.Name = "swPv1"
        Me.swPv1.Size = New System.Drawing.Size(51, 23)
        Me.swPv1.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swPv1.SwitchWidth = 50
        Me.swPv1.TabIndex = 6
        Me.swPv1.TextColor = System.Drawing.Color.White
        Me.swPv1.ThumbColorOff = System.Drawing.Color.White
        Me.swPv1.ThumbColorOn = System.Drawing.Color.Empty
        Me.swPv1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swPv1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swPv1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swPv1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swPv1.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.swPv1.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPv2
        '
        Me.lblPv2.AnimationColor = System.Drawing.Color.Empty
        Me.lblPv2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPv2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPv2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPv2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPv2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblPv2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.lblPv2.GlowColor = System.Drawing.Color.Empty
        Me.lblPv2.HighlightColor = System.Drawing.Color.Empty
        Me.lblPv2.LineColor = System.Drawing.Color.Empty
        Me.lblPv2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPv2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPv2.Location = New System.Drawing.Point(22, 135)
        Me.lblPv2.Name = "lblPv2"
        Me.lblPv2.OutlineColor = System.Drawing.Color.Empty
        Me.lblPv2.ShadowColor = System.Drawing.Color.Empty
        Me.lblPv2.Size = New System.Drawing.Size(146, 23)
        Me.lblPv2.TabIndex = 7
        Me.lblPv2.Text = "Block pop-ups"
        Me.lblPv2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPv2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPv2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPv2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPv2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swPv2
        '
        Me.swPv2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swPv2.Checked = True
        Me.swPv2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swPv2.GlowColor = System.Drawing.Color.Empty
        Me.swPv2.LabelColor = System.Drawing.Color.Empty
        Me.swPv2.Location = New System.Drawing.Point(194, 135)
        Me.swPv2.Name = "swPv2"
        Me.swPv2.Size = New System.Drawing.Size(51, 23)
        Me.swPv2.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swPv2.SwitchWidth = 50
        Me.swPv2.TabIndex = 8
        Me.swPv2.TextColor = System.Drawing.Color.White
        Me.swPv2.ThumbColorOff = System.Drawing.Color.White
        Me.swPv2.ThumbColorOn = System.Drawing.Color.Empty
        Me.swPv2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swPv2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swPv2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swPv2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swPv2.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.swPv2.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardDlb
        '
        Me.cardDlb.BackColor = System.Drawing.Color.Transparent
        Me.cardDlb.Controls.Add(Me.dlBrowser)
        Me.cardDlb.FillColor2 = System.Drawing.Color.Empty
        Me.cardDlb.HoverFillColor = System.Drawing.Color.Empty
        Me.cardDlb.LightColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardDlb.Location = New System.Drawing.Point(888, 530)
        Me.cardDlb.Name = "cardDlb"
        Me.cardDlb.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.cardDlb.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.cardDlb.ShadowOffsetY = 4
        Me.cardDlb.ShadowOpacity = 20
        Me.cardDlb.ShadowSize = 8
        Me.cardDlb.Size = New System.Drawing.Size(271, 68)
        Me.cardDlb.TabIndex = 20
        '
        'dlBrowser
        '
        Me.dlBrowser.BackColorButton = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.dlBrowser.BackColorButton2 = System.Drawing.Color.Empty
        Me.dlBrowser.BackColorProgress = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.dlBrowser.BorderColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dlBrowser.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.dlBrowser.CompletedColor = System.Drawing.Color.FromArgb(CType(CType(187, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.dlBrowser.CornerRadius = 14
        Me.dlBrowser.DefaultTextColor = System.Drawing.Color.White
        Me.dlBrowser.DoneBackColor = System.Drawing.Color.Empty
        Me.dlBrowser.DownTextColor = System.Drawing.Color.White
        Me.dlBrowser.FailedColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(202, Byte), Integer))
        Me.dlBrowser.ForColorProgress = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dlBrowser.Location = New System.Drawing.Point(17, 11)
        Me.dlBrowser.Name = "dlBrowser"
        Me.dlBrowser.ShowIcon = True
        Me.dlBrowser.Size = New System.Drawing.Size(237, 38)
        Me.dlBrowser.TabIndex = 0
        Me.dlBrowser.TextIdle = "Nova update 5.2"
        Me.dlBrowser.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.dlBrowser.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.dlBrowser.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dlBrowser.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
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
        'FormNovaBrowser
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1166, 711)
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