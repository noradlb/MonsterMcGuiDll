' monstermcGui Test Desgin Libary - Design 09: "System Dashboard" (dark, frameless, no theme frame)
' Window chrome is built from standalone components: MGradientPanel + MPanel header + MControlBox + MShadowForm + MResizeForm + MDragControl + MCloseForm.
' Add a Form named FormSysDashboard and replace its Designer file with this one.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormSysDashboard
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
        Me.pLive = New monstermcGuiDll.MLabel()
        Me.tbAlert = New monstermcGuiDll.MToggleSwitch()
        Me.lblAlertSw = New monstermcGuiDll.MLabel()
        Me.ctlBox = New monstermcGuiDll.MControlBox()
        Me.pnlRoot = New monstermcGuiDll.MContainer()
        Me.rail = New monstermcGuiDll.MPanel()
        Me.nav0 = New monstermcGuiDll.MGradientButton()
        Me.nav1 = New monstermcGuiDll.MGradientButton()
        Me.nav2 = New monstermcGuiDll.MGradientButton()
        Me.nav3 = New monstermcGuiDll.MGradientButton()
        Me.nav4 = New monstermcGuiDll.MGradientButton()
        Me.nav5 = New monstermcGuiDll.MGradientButton()
        Me.nav6 = New monstermcGuiDll.MGradientButton()
        Me.nav7 = New monstermcGuiDll.MGradientButton()
        Me.sysInfo = New monstermcGuiDll.MPanel()
        Me.lblSi0 = New monstermcGuiDll.MLabel()
        Me.lblSi1 = New monstermcGuiDll.MLabel()
        Me.lblSi2 = New monstermcGuiDll.MLabel()
        Me.btnReboot = New monstermcGuiDll.MButtonHoverEffect()
        Me.res0 = New monstermcGuiDll.MPanel()
        Me.gaRes0 = New monstermcGuiDll.MRadialGauge()
        Me.lblResT0 = New monstermcGuiDll.MLabel()
        Me.lblResV0 = New monstermcGuiDll.MLabel()
        Me.lblResS0 = New monstermcGuiDll.MLabel()
        Me.res1 = New monstermcGuiDll.MPanel()
        Me.gaRes1 = New monstermcGuiDll.MRadialGauge()
        Me.lblResT1 = New monstermcGuiDll.MLabel()
        Me.lblResV1 = New monstermcGuiDll.MLabel()
        Me.lblResS1 = New monstermcGuiDll.MLabel()
        Me.res2 = New monstermcGuiDll.MPanel()
        Me.gaRes2 = New monstermcGuiDll.MRadialGauge()
        Me.lblResT2 = New monstermcGuiDll.MLabel()
        Me.lblResV2 = New monstermcGuiDll.MLabel()
        Me.lblResS2 = New monstermcGuiDll.MLabel()
        Me.res3 = New monstermcGuiDll.MPanel()
        Me.gaRes3 = New monstermcGuiDll.MRadialGauge()
        Me.lblResT3 = New monstermcGuiDll.MLabel()
        Me.lblResV3 = New monstermcGuiDll.MLabel()
        Me.lblResS3 = New monstermcGuiDll.MLabel()
        Me.cardProc = New monstermcGuiDll.MPanel()
        Me.lblProcT = New monstermcGuiDll.MLabel()
        Me.btnRunTask = New monstermcGuiDll.MGradientButton()
        Me.btnEndTask = New monstermcGuiDll.MGradientButton()
        Me.sepProc = New monstermcGuiDll.MHSeparator()
        Me.hl0 = New monstermcGuiDll.MLabel()
        Me.hl1 = New monstermcGuiDll.MLabel()
        Me.hp2 = New monstermcGuiDll.MLabel()
        Me.hl2 = New monstermcGuiDll.MLabel()
        Me.hp3 = New monstermcGuiDll.MLabel()
        Me.hl3 = New monstermcGuiDll.MLabel()
        Me.hp4 = New monstermcGuiDll.MLabel()
        Me.hl4 = New monstermcGuiDll.MLabel()
        Me.hp5 = New monstermcGuiDll.MLabel()
        Me.hl5 = New monstermcGuiDll.MLabel()
        Me.pr0 = New monstermcGuiDll.MPanel()
        Me.av0 = New monstermcGuiDll.MCircleButton()
        Me.nm0 = New monstermcGuiDll.MLabel()
        Me.st0 = New monstermcGuiDll.MLabel()
        Me.cc0 = New monstermcGuiDll.MLabel()
        Me.cm0 = New monstermcGuiDll.MLabel()
        Me.cd0 = New monstermcGuiDll.MLabel()
        Me.cn0 = New monstermcGuiDll.MLabel()
        Me.pr1 = New monstermcGuiDll.MPanel()
        Me.av1 = New monstermcGuiDll.MCircleButton()
        Me.nm1 = New monstermcGuiDll.MLabel()
        Me.st1 = New monstermcGuiDll.MLabel()
        Me.cc1 = New monstermcGuiDll.MLabel()
        Me.cm1 = New monstermcGuiDll.MLabel()
        Me.cd1 = New monstermcGuiDll.MLabel()
        Me.cn1 = New monstermcGuiDll.MLabel()
        Me.pr2 = New monstermcGuiDll.MPanel()
        Me.av2 = New monstermcGuiDll.MCircleButton()
        Me.nm2 = New monstermcGuiDll.MLabel()
        Me.st2 = New monstermcGuiDll.MLabel()
        Me.cc2 = New monstermcGuiDll.MLabel()
        Me.cm2 = New monstermcGuiDll.MLabel()
        Me.cd2 = New monstermcGuiDll.MLabel()
        Me.cn2 = New monstermcGuiDll.MLabel()
        Me.pr3 = New monstermcGuiDll.MPanel()
        Me.av3 = New monstermcGuiDll.MCircleButton()
        Me.nm3 = New monstermcGuiDll.MLabel()
        Me.st3 = New monstermcGuiDll.MLabel()
        Me.cc3 = New monstermcGuiDll.MLabel()
        Me.cm3 = New monstermcGuiDll.MLabel()
        Me.cd3 = New monstermcGuiDll.MLabel()
        Me.cn3 = New monstermcGuiDll.MLabel()
        Me.pr4 = New monstermcGuiDll.MPanel()
        Me.av4 = New monstermcGuiDll.MCircleButton()
        Me.nm4 = New monstermcGuiDll.MLabel()
        Me.st4 = New monstermcGuiDll.MLabel()
        Me.cc4 = New monstermcGuiDll.MLabel()
        Me.cm4 = New monstermcGuiDll.MLabel()
        Me.cd4 = New monstermcGuiDll.MLabel()
        Me.cn4 = New monstermcGuiDll.MLabel()
        Me.pr5 = New monstermcGuiDll.MPanel()
        Me.av5 = New monstermcGuiDll.MCircleButton()
        Me.nm5 = New monstermcGuiDll.MLabel()
        Me.st5 = New monstermcGuiDll.MLabel()
        Me.cc5 = New monstermcGuiDll.MLabel()
        Me.cm5 = New monstermcGuiDll.MLabel()
        Me.cd5 = New monstermcGuiDll.MLabel()
        Me.cn5 = New monstermcGuiDll.MLabel()
        Me.pr6 = New monstermcGuiDll.MPanel()
        Me.av6 = New monstermcGuiDll.MCircleButton()
        Me.nm6 = New monstermcGuiDll.MLabel()
        Me.st6 = New monstermcGuiDll.MLabel()
        Me.cc6 = New monstermcGuiDll.MLabel()
        Me.cm6 = New monstermcGuiDll.MLabel()
        Me.cd6 = New monstermcGuiDll.MLabel()
        Me.cn6 = New monstermcGuiDll.MLabel()
        Me.pr7 = New monstermcGuiDll.MPanel()
        Me.av7 = New monstermcGuiDll.MCircleButton()
        Me.nm7 = New monstermcGuiDll.MLabel()
        Me.st7 = New monstermcGuiDll.MLabel()
        Me.cc7 = New monstermcGuiDll.MLabel()
        Me.cm7 = New monstermcGuiDll.MLabel()
        Me.cd7 = New monstermcGuiDll.MLabel()
        Me.cn7 = New monstermcGuiDll.MLabel()
        Me.pr8 = New monstermcGuiDll.MPanel()
        Me.av8 = New monstermcGuiDll.MCircleButton()
        Me.nm8 = New monstermcGuiDll.MLabel()
        Me.st8 = New monstermcGuiDll.MLabel()
        Me.cc8 = New monstermcGuiDll.MLabel()
        Me.cm8 = New monstermcGuiDll.MLabel()
        Me.cd8 = New monstermcGuiDll.MLabel()
        Me.cn8 = New monstermcGuiDll.MLabel()
        Me.cardNet = New monstermcGuiDll.MPanel()
        Me.lblNetT = New monstermcGuiDll.MLabel()
        Me.pNetUp = New monstermcGuiDll.MLabel()
        Me.lblAd1 = New monstermcGuiDll.MLabel()
        Me.ngb0 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb1 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb2 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb3 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb4 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb5 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb6 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb7 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb8 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb9 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb10 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb11 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb12 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb13 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb14 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb15 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb16 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb17 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb18 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb19 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb20 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb21 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb22 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb23 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb24 = New monstermcGuiDll.MVerticalProgressBar()
        Me.ngb25 = New monstermcGuiDll.MVerticalProgressBar()
        Me.lblNetGr = New monstermcGuiDll.MLabel()
        Me.lblDlT = New monstermcGuiDll.MLabel()
        Me.lblDlV = New monstermcGuiDll.MLabel()
        Me.pbDl = New monstermcGuiDll.MProgressBar()
        Me.cardAlert = New monstermcGuiDll.MPanel()
        Me.lblAlertT = New monstermcGuiDll.MLabel()
        Me.pAlertN = New monstermcGuiDll.MLabel()
        Me.al0 = New monstermcGuiDll.MPanel()
        Me.dotA0 = New monstermcGuiDll.MCircleButton()
        Me.alT0 = New monstermcGuiDll.MLabel()
        Me.alTs0 = New monstermcGuiDll.MLabel()
        Me.al1 = New monstermcGuiDll.MPanel()
        Me.dotA1 = New monstermcGuiDll.MCircleButton()
        Me.alT1 = New monstermcGuiDll.MLabel()
        Me.alTs1 = New monstermcGuiDll.MLabel()
        Me.al2 = New monstermcGuiDll.MPanel()
        Me.dotA2 = New monstermcGuiDll.MCircleButton()
        Me.alT2 = New monstermcGuiDll.MLabel()
        Me.alTs2 = New monstermcGuiDll.MLabel()
        Me.cardQuick = New monstermcGuiDll.MPanel()
        Me.lblQT = New monstermcGuiDll.MLabel()
        Me.btnScan = New monstermcGuiDll.MGradientButton()
        Me.btnClearCache = New monstermcGuiDll.MGradientButton()
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.bg.SuspendLayout()
        Me.header.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.rail.SuspendLayout()
        Me.sysInfo.SuspendLayout()
        Me.res0.SuspendLayout()
        Me.res1.SuspendLayout()
        Me.res2.SuspendLayout()
        Me.res3.SuspendLayout()
        Me.cardProc.SuspendLayout()
        Me.pr0.SuspendLayout()
        Me.pr1.SuspendLayout()
        Me.pr2.SuspendLayout()
        Me.pr3.SuspendLayout()
        Me.pr4.SuspendLayout()
        Me.pr5.SuspendLayout()
        Me.pr6.SuspendLayout()
        Me.pr7.SuspendLayout()
        Me.pr8.SuspendLayout()
        Me.cardNet.SuspendLayout()
        Me.cardAlert.SuspendLayout()
        Me.al0.SuspendLayout()
        Me.al1.SuspendLayout()
        Me.al2.SuspendLayout()
        Me.cardQuick.SuspendLayout()
        Me.SuspendLayout()
        '
        'bg
        '
        Me.bg.Controls.Add(Me.header)
        Me.bg.Controls.Add(Me.pnlRoot)
        Me.bg.BorderRadius = 0
        Me.bg.Dock = System.Windows.Forms.DockStyle.Fill
        Me.bg.EndColor = System.Drawing.Color.FromArgb(28, 26, 36)
        Me.bg.GradientAngle = 135.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Size = New System.Drawing.Size(1560, 920)
        Me.bg.StartColor = System.Drawing.Color.FromArgb(20, 22, 28)
        Me.bg.TabIndex = 0
        '
        'header
        '
        Me.header.Controls.Add(Me.avBrand)
        Me.header.Controls.Add(Me.lblBrand)
        Me.header.Controls.Add(Me.lblBrandSub)
        Me.header.Controls.Add(Me.txtSearch)
        Me.header.Controls.Add(Me.pLive)
        Me.header.Controls.Add(Me.tbAlert)
        Me.header.Controls.Add(Me.lblAlertSw)
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.BorderRadius = 0
        Me.header.BorderThickness = 0
        Me.header.Elevation = 2
        Me.header.FillColor = System.Drawing.Color.FromArgb(18, 23, 33)
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.ShadowSize = 8
        Me.header.ShowShadow = True
        Me.header.Size = New System.Drawing.Size(1560, 56)
        Me.header.TabIndex = 0
        '
        'avBrand
        '
        Me.avBrand.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.avBrand.ForeColor = System.Drawing.Color.White
        Me.avBrand.Location = New System.Drawing.Point(20, 6)
        Me.avBrand.Name = "avBrand"
        Me.avBrand.PlaceholderColor = System.Drawing.Color.FromArgb(38, 48, 70)
        Me.avBrand.RingColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.avBrand.RingColor2 = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.avBrand.RingThickness = 2
        Me.avBrand.Size = New System.Drawing.Size(44, 44)
        Me.avBrand.TabIndex = 0
        Me.avBrand.Text = "SD"
        '
        'lblBrand
        '
        Me.lblBrand.AutoSize = False
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblBrand.Location = New System.Drawing.Point(76, 10)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Size = New System.Drawing.Size(220, 36)
        Me.lblBrand.TabIndex = 1
        Me.lblBrand.Text = "System Dashboard"
        Me.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblBrandSub
        '
        Me.lblBrandSub.AutoSize = False
        Me.lblBrandSub.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(136, 148, 170)
        Me.lblBrandSub.Location = New System.Drawing.Point(76, 28)
        Me.lblBrandSub.Name = "lblBrandSub"
        Me.lblBrandSub.Size = New System.Drawing.Size(220, 18)
        Me.lblBrandSub.TabIndex = 2
        Me.lblBrandSub.Text = "live monitoring"
        Me.lblBrandSub.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtSearch
        '
        Me.txtSearch.CornerRadius = 19
        Me.txtSearch.FillColor = System.Drawing.Color.FromArgb(26, 32, 46)
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtSearch.LeftIcon = monstermcGuiDll.MTextIcon.Search
        Me.txtSearch.Location = New System.Drawing.Point(460, 9)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.PlaceholderText = "Search hosts, processes or alerts"
        Me.txtSearch.Preset = monstermcGuiDll.MTextBoxPreset.Dark
        Me.txtSearch.ShowClearButton = True
        Me.txtSearch.Size = New System.Drawing.Size(420, 38)
        Me.txtSearch.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtSearch.TabIndex = 3
        '
        'pLive
        '
        Me.pLive.AutoSize = False
        Me.pLive.BackGradientColor = System.Drawing.Color.FromArgb(17, 40, 35)
        Me.pLive.BorderRadius = 12
        Me.pLive.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pLive.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.pLive.Location = New System.Drawing.Point(900, 16)
        Me.pLive.Name = "pLive"
        Me.pLive.Size = New System.Drawing.Size(96, 24)
        Me.pLive.TabIndex = 4
        Me.pLive.Text = "All systems OK"
        Me.pLive.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'tbAlert
        '
        Me.tbAlert.Checked = True
        Me.tbAlert.Location = New System.Drawing.Point(1260, 15)
        Me.tbAlert.Name = "tbAlert"
        Me.tbAlert.Preset = monstermcGuiDll.MSwitchPreset.Blue
        Me.tbAlert.Size = New System.Drawing.Size(60, 26)
        Me.tbAlert.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.tbAlert.SwitchWidth = 50
        Me.tbAlert.TabIndex = 5
        Me.tbAlert.ThumbColorOff = System.Drawing.Color.White
        Me.tbAlert.TrackColorOff = System.Drawing.Color.FromArgb(60, 68, 90)
        '
        'lblAlertSw
        '
        Me.lblAlertSw.AutoSize = False
        Me.lblAlertSw.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblAlertSw.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.lblAlertSw.Location = New System.Drawing.Point(1170, 16)
        Me.lblAlertSw.Name = "lblAlertSw"
        Me.lblAlertSw.Size = New System.Drawing.Size(86, 26)
        Me.lblAlertSw.TabIndex = 6
        Me.lblAlertSw.Text = "Alerts"
        Me.lblAlertSw.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'ctlBox
        '
        Me.ctlBox.BoxStyle = monstermcGuiDll.MControlBoxStyle.Circles
        Me.ctlBox.Location = New System.Drawing.Point(1410, 8)
        Me.ctlBox.Name = "ctlBox"
        Me.ctlBox.ShowMaximize = False
        Me.ctlBox.Size = New System.Drawing.Size(140, 40)
        Me.ctlBox.TabIndex = 7
        '
        'pnlRoot
        '
        Me.pnlRoot.Controls.Add(Me.rail)
        Me.pnlRoot.Controls.Add(Me.res0)
        Me.pnlRoot.Controls.Add(Me.res1)
        Me.pnlRoot.Controls.Add(Me.res2)
        Me.pnlRoot.Controls.Add(Me.res3)
        Me.pnlRoot.Controls.Add(Me.cardProc)
        Me.pnlRoot.Controls.Add(Me.cardNet)
        Me.pnlRoot.Controls.Add(Me.cardAlert)
        Me.pnlRoot.Controls.Add(Me.cardQuick)
        Me.pnlRoot.BorderRadius = 0
        Me.pnlRoot.FillColor = System.Drawing.Color.Transparent
        Me.pnlRoot.Location = New System.Drawing.Point(0, 56)
        Me.pnlRoot.Name = "pnlRoot"
        Me.pnlRoot.Size = New System.Drawing.Size(1560, 864)
        Me.pnlRoot.TabIndex = 1
        '
        'rail
        '
        Me.rail.Controls.Add(Me.nav0)
        Me.rail.Controls.Add(Me.nav1)
        Me.rail.Controls.Add(Me.nav2)
        Me.rail.Controls.Add(Me.nav3)
        Me.rail.Controls.Add(Me.nav4)
        Me.rail.Controls.Add(Me.nav5)
        Me.rail.Controls.Add(Me.nav6)
        Me.rail.Controls.Add(Me.nav7)
        Me.rail.Controls.Add(Me.sysInfo)
        Me.rail.BorderRadius = 0
        Me.rail.BorderThickness = 0
        Me.rail.FillColor = System.Drawing.Color.FromArgb(18, 23, 33)
        Me.rail.Location = New System.Drawing.Point(0, 0)
        Me.rail.Name = "rail"
        Me.rail.Size = New System.Drawing.Size(210, 864)
        Me.rail.TabIndex = 0
        '
        'nav0
        '
        Me.nav0.BorderRadius = 12
        Me.nav0.FillColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.nav0.FillColor2 = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.nav0.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nav0.ForeColor = System.Drawing.Color.White
        Me.nav0.HoverColor = System.Drawing.Color.FromArgb(96, 210, 255)
        Me.nav0.HoverColor2 = System.Drawing.Color.FromArgb(129, 140, 248)
        Me.nav0.Location = New System.Drawing.Point(12, 16)
        Me.nav0.Name = "nav0"
        Me.nav0.PressedColor = System.Drawing.Color.FromArgb(30, 140, 200)
        Me.nav0.PressedColor2 = System.Drawing.Color.FromArgb(70, 70, 200)
        Me.nav0.Size = New System.Drawing.Size(186, 42)
        Me.nav0.TabIndex = 0
        Me.nav0.Text = "   Overview"
        Me.nav0.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav1
        '
        Me.nav1.BorderRadius = 12
        Me.nav1.FillColor = System.Drawing.Color.FromArgb(20, 25, 34)
        Me.nav1.FillColor2 = System.Drawing.Color.FromArgb(20, 25, 34)
        Me.nav1.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav1.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.nav1.HoverColor = System.Drawing.Color.FromArgb(34, 42, 58)
        Me.nav1.HoverColor2 = System.Drawing.Color.FromArgb(34, 42, 58)
        Me.nav1.Location = New System.Drawing.Point(12, 64)
        Me.nav1.Name = "nav1"
        Me.nav1.PressedColor = System.Drawing.Color.FromArgb(26, 32, 46)
        Me.nav1.PressedColor2 = System.Drawing.Color.FromArgb(26, 32, 46)
        Me.nav1.Size = New System.Drawing.Size(186, 42)
        Me.nav1.TabIndex = 1
        Me.nav1.Text = "   Processes"
        Me.nav1.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav2
        '
        Me.nav2.BorderRadius = 12
        Me.nav2.FillColor = System.Drawing.Color.FromArgb(20, 25, 34)
        Me.nav2.FillColor2 = System.Drawing.Color.FromArgb(20, 25, 34)
        Me.nav2.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav2.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.nav2.HoverColor = System.Drawing.Color.FromArgb(34, 42, 58)
        Me.nav2.HoverColor2 = System.Drawing.Color.FromArgb(34, 42, 58)
        Me.nav2.Location = New System.Drawing.Point(12, 112)
        Me.nav2.Name = "nav2"
        Me.nav2.PressedColor = System.Drawing.Color.FromArgb(26, 32, 46)
        Me.nav2.PressedColor2 = System.Drawing.Color.FromArgb(26, 32, 46)
        Me.nav2.Size = New System.Drawing.Size(186, 42)
        Me.nav2.TabIndex = 2
        Me.nav2.Text = "   Performance"
        Me.nav2.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav3
        '
        Me.nav3.BorderRadius = 12
        Me.nav3.FillColor = System.Drawing.Color.FromArgb(20, 25, 34)
        Me.nav3.FillColor2 = System.Drawing.Color.FromArgb(20, 25, 34)
        Me.nav3.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav3.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.nav3.HoverColor = System.Drawing.Color.FromArgb(34, 42, 58)
        Me.nav3.HoverColor2 = System.Drawing.Color.FromArgb(34, 42, 58)
        Me.nav3.Location = New System.Drawing.Point(12, 160)
        Me.nav3.Name = "nav3"
        Me.nav3.PressedColor = System.Drawing.Color.FromArgb(26, 32, 46)
        Me.nav3.PressedColor2 = System.Drawing.Color.FromArgb(26, 32, 46)
        Me.nav3.Size = New System.Drawing.Size(186, 42)
        Me.nav3.TabIndex = 3
        Me.nav3.Text = "   Network"
        Me.nav3.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav4
        '
        Me.nav4.BorderRadius = 12
        Me.nav4.FillColor = System.Drawing.Color.FromArgb(20, 25, 34)
        Me.nav4.FillColor2 = System.Drawing.Color.FromArgb(20, 25, 34)
        Me.nav4.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav4.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.nav4.HoverColor = System.Drawing.Color.FromArgb(34, 42, 58)
        Me.nav4.HoverColor2 = System.Drawing.Color.FromArgb(34, 42, 58)
        Me.nav4.Location = New System.Drawing.Point(12, 208)
        Me.nav4.Name = "nav4"
        Me.nav4.PressedColor = System.Drawing.Color.FromArgb(26, 32, 46)
        Me.nav4.PressedColor2 = System.Drawing.Color.FromArgb(26, 32, 46)
        Me.nav4.Size = New System.Drawing.Size(186, 42)
        Me.nav4.TabIndex = 4
        Me.nav4.Text = "   Storage"
        Me.nav4.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav5
        '
        Me.nav5.BorderRadius = 12
        Me.nav5.FillColor = System.Drawing.Color.FromArgb(20, 25, 34)
        Me.nav5.FillColor2 = System.Drawing.Color.FromArgb(20, 25, 34)
        Me.nav5.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav5.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.nav5.HoverColor = System.Drawing.Color.FromArgb(34, 42, 58)
        Me.nav5.HoverColor2 = System.Drawing.Color.FromArgb(34, 42, 58)
        Me.nav5.Location = New System.Drawing.Point(12, 256)
        Me.nav5.Name = "nav5"
        Me.nav5.PressedColor = System.Drawing.Color.FromArgb(26, 32, 46)
        Me.nav5.PressedColor2 = System.Drawing.Color.FromArgb(26, 32, 46)
        Me.nav5.Size = New System.Drawing.Size(186, 42)
        Me.nav5.TabIndex = 5
        Me.nav5.Text = "   Alerts"
        Me.nav5.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav6
        '
        Me.nav6.BorderRadius = 12
        Me.nav6.FillColor = System.Drawing.Color.FromArgb(20, 25, 34)
        Me.nav6.FillColor2 = System.Drawing.Color.FromArgb(20, 25, 34)
        Me.nav6.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav6.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.nav6.HoverColor = System.Drawing.Color.FromArgb(34, 42, 58)
        Me.nav6.HoverColor2 = System.Drawing.Color.FromArgb(34, 42, 58)
        Me.nav6.Location = New System.Drawing.Point(12, 304)
        Me.nav6.Name = "nav6"
        Me.nav6.PressedColor = System.Drawing.Color.FromArgb(26, 32, 46)
        Me.nav6.PressedColor2 = System.Drawing.Color.FromArgb(26, 32, 46)
        Me.nav6.Size = New System.Drawing.Size(186, 42)
        Me.nav6.TabIndex = 6
        Me.nav6.Text = "   Services"
        Me.nav6.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav7
        '
        Me.nav7.BorderRadius = 12
        Me.nav7.FillColor = System.Drawing.Color.FromArgb(20, 25, 34)
        Me.nav7.FillColor2 = System.Drawing.Color.FromArgb(20, 25, 34)
        Me.nav7.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav7.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.nav7.HoverColor = System.Drawing.Color.FromArgb(34, 42, 58)
        Me.nav7.HoverColor2 = System.Drawing.Color.FromArgb(34, 42, 58)
        Me.nav7.Location = New System.Drawing.Point(12, 352)
        Me.nav7.Name = "nav7"
        Me.nav7.PressedColor = System.Drawing.Color.FromArgb(26, 32, 46)
        Me.nav7.PressedColor2 = System.Drawing.Color.FromArgb(26, 32, 46)
        Me.nav7.Size = New System.Drawing.Size(186, 42)
        Me.nav7.TabIndex = 7
        Me.nav7.Text = "   Settings"
        Me.nav7.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'sysInfo
        '
        Me.sysInfo.Controls.Add(Me.lblSi0)
        Me.sysInfo.Controls.Add(Me.lblSi1)
        Me.sysInfo.Controls.Add(Me.lblSi2)
        Me.sysInfo.Controls.Add(Me.btnReboot)
        Me.sysInfo.BorderColor = System.Drawing.Color.FromArgb(40, 48, 64)
        Me.sysInfo.BorderRadius = 14
        Me.sysInfo.BorderThickness = 1
        Me.sysInfo.FillColor = System.Drawing.Color.FromArgb(16, 20, 28)
        Me.sysInfo.Location = New System.Drawing.Point(12, 744)
        Me.sysInfo.Name = "sysInfo"
        Me.sysInfo.Size = New System.Drawing.Size(186, 100)
        Me.sysInfo.TabIndex = 8
        '
        'lblSi0
        '
        Me.lblSi0.AutoSize = False
        Me.lblSi0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblSi0.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.lblSi0.Location = New System.Drawing.Point(14, 10)
        Me.lblSi0.Name = "lblSi0"
        Me.lblSi0.Size = New System.Drawing.Size(160, 18)
        Me.lblSi0.TabIndex = 0
        Me.lblSi0.Text = "DESKTOP-9F3K2L"
        Me.lblSi0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblSi1
        '
        Me.lblSi1.AutoSize = False
        Me.lblSi1.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblSi1.ForeColor = System.Drawing.Color.FromArgb(136, 148, 170)
        Me.lblSi1.Location = New System.Drawing.Point(14, 32)
        Me.lblSi1.Name = "lblSi1"
        Me.lblSi1.Size = New System.Drawing.Size(160, 16)
        Me.lblSi1.TabIndex = 1
        Me.lblSi1.Text = "Windows 11 Pro"
        Me.lblSi1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblSi2
        '
        Me.lblSi2.AutoSize = False
        Me.lblSi2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblSi2.ForeColor = System.Drawing.Color.FromArgb(136, 148, 170)
        Me.lblSi2.Location = New System.Drawing.Point(14, 52)
        Me.lblSi2.Name = "lblSi2"
        Me.lblSi2.Size = New System.Drawing.Size(160, 16)
        Me.lblSi2.TabIndex = 2
        Me.lblSi2.Text = "Uptime: 4d 12h 06m"
        Me.lblSi2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnReboot
        '
        Me.btnReboot.ColorHover = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.btnReboot.ColorNone = System.Drawing.Color.FromArgb(120, 130, 150)
        Me.btnReboot.CornerRadius = 8
        Me.btnReboot.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnReboot.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.btnReboot.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnReboot.Location = New System.Drawing.Point(14, 74)
        Me.btnReboot.Name = "btnReboot"
        Me.btnReboot.Size = New System.Drawing.Size(158, 24)
        Me.btnReboot.TabIndex = 3
        Me.btnReboot.Text = "Restart now"
        Me.btnReboot.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'res0
        '
        Me.res0.Controls.Add(Me.gaRes0)
        Me.res0.Controls.Add(Me.lblResT0)
        Me.res0.Controls.Add(Me.lblResV0)
        Me.res0.Controls.Add(Me.lblResS0)
        Me.res0.BorderColor = System.Drawing.Color.FromArgb(40, 48, 64)
        Me.res0.BorderRadius = 16
        Me.res0.BorderThickness = 1
        Me.res0.FillColor = System.Drawing.Color.FromArgb(21, 26, 36)
        Me.res0.Location = New System.Drawing.Point(222, 12)
        Me.res0.Name = "res0"
        Me.res0.Size = New System.Drawing.Size(312, 150)
        Me.res0.TabIndex = 1
        '
        'gaRes0
        '
        Me.gaRes0.Caption = "CPU"
        Me.gaRes0.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.gaRes0.Location = New System.Drawing.Point(16, 18)
        Me.gaRes0.Maximum = 100
        Me.gaRes0.Minimum = 0
        Me.gaRes0.Name = "gaRes0"
        Me.gaRes0.RoundCaps = True
        Me.gaRes0.SecondaryColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.gaRes0.ShowBackground = False
        Me.gaRes0.Size = New System.Drawing.Size(110, 110)
        Me.gaRes0.Suffix = " %"
        Me.gaRes0.TabIndex = 0
        Me.gaRes0.Thickness = 10
        Me.gaRes0.TrackColor = System.Drawing.Color.FromArgb(40, 46, 62)
        Me.gaRes0.Value = 23
        Me.gaRes0.ValueColor = System.Drawing.Color.FromArgb(56, 189, 248)
        '
        'lblResT0
        '
        Me.lblResT0.AutoSize = False
        Me.lblResT0.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblResT0.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.lblResT0.Location = New System.Drawing.Point(142, 24)
        Me.lblResT0.Name = "lblResT0"
        Me.lblResT0.Size = New System.Drawing.Size(154, 24)
        Me.lblResT0.TabIndex = 1
        Me.lblResT0.Text = "CPU"
        Me.lblResT0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblResV0
        '
        Me.lblResV0.AutoSize = False
        Me.lblResV0.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblResV0.ForeColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.lblResV0.Location = New System.Drawing.Point(142, 50)
        Me.lblResV0.Name = "lblResV0"
        Me.lblResV0.Size = New System.Drawing.Size(154, 30)
        Me.lblResV0.TabIndex = 2
        Me.lblResV0.Text = "23%"
        Me.lblResV0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblResS0
        '
        Me.lblResS0.AutoSize = False
        Me.lblResS0.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblResS0.ForeColor = System.Drawing.Color.FromArgb(136, 148, 170)
        Me.lblResS0.Location = New System.Drawing.Point(142, 100)
        Me.lblResS0.Name = "lblResS0"
        Me.lblResS0.Size = New System.Drawing.Size(160, 36)
        Me.lblResS0.TabIndex = 3
        Me.lblResS0.Text = "Intel Core i7-12700H"
        Me.lblResS0.TextAlign = System.Drawing.ContentAlignment.TopLeft
        '
        'res1
        '
        Me.res1.Controls.Add(Me.gaRes1)
        Me.res1.Controls.Add(Me.lblResT1)
        Me.res1.Controls.Add(Me.lblResV1)
        Me.res1.Controls.Add(Me.lblResS1)
        Me.res1.BorderColor = System.Drawing.Color.FromArgb(40, 48, 64)
        Me.res1.BorderRadius = 16
        Me.res1.BorderThickness = 1
        Me.res1.FillColor = System.Drawing.Color.FromArgb(21, 26, 36)
        Me.res1.Location = New System.Drawing.Point(554, 12)
        Me.res1.Name = "res1"
        Me.res1.Size = New System.Drawing.Size(312, 150)
        Me.res1.TabIndex = 2
        '
        'gaRes1
        '
        Me.gaRes1.Caption = "Memory"
        Me.gaRes1.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.gaRes1.Location = New System.Drawing.Point(16, 18)
        Me.gaRes1.Maximum = 100
        Me.gaRes1.Minimum = 0
        Me.gaRes1.Name = "gaRes1"
        Me.gaRes1.RoundCaps = True
        Me.gaRes1.SecondaryColor = System.Drawing.Color.FromArgb(16, 185, 129)
        Me.gaRes1.ShowBackground = False
        Me.gaRes1.Size = New System.Drawing.Size(110, 110)
        Me.gaRes1.Suffix = " %"
        Me.gaRes1.TabIndex = 0
        Me.gaRes1.Thickness = 10
        Me.gaRes1.TrackColor = System.Drawing.Color.FromArgb(40, 46, 62)
        Me.gaRes1.Value = 61
        Me.gaRes1.ValueColor = System.Drawing.Color.FromArgb(52, 211, 153)
        '
        'lblResT1
        '
        Me.lblResT1.AutoSize = False
        Me.lblResT1.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblResT1.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.lblResT1.Location = New System.Drawing.Point(142, 24)
        Me.lblResT1.Name = "lblResT1"
        Me.lblResT1.Size = New System.Drawing.Size(154, 24)
        Me.lblResT1.TabIndex = 1
        Me.lblResT1.Text = "Memory"
        Me.lblResT1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblResV1
        '
        Me.lblResV1.AutoSize = False
        Me.lblResV1.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblResV1.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.lblResV1.Location = New System.Drawing.Point(142, 50)
        Me.lblResV1.Name = "lblResV1"
        Me.lblResV1.Size = New System.Drawing.Size(154, 30)
        Me.lblResV1.TabIndex = 2
        Me.lblResV1.Text = "61%"
        Me.lblResV1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblResS1
        '
        Me.lblResS1.AutoSize = False
        Me.lblResS1.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblResS1.ForeColor = System.Drawing.Color.FromArgb(136, 148, 170)
        Me.lblResS1.Location = New System.Drawing.Point(142, 100)
        Me.lblResS1.Name = "lblResS1"
        Me.lblResS1.Size = New System.Drawing.Size(160, 36)
        Me.lblResS1.TabIndex = 3
        Me.lblResS1.Text = "24.0 GB total  -  14.6 used"
        Me.lblResS1.TextAlign = System.Drawing.ContentAlignment.TopLeft
        '
        'res2
        '
        Me.res2.Controls.Add(Me.gaRes2)
        Me.res2.Controls.Add(Me.lblResT2)
        Me.res2.Controls.Add(Me.lblResV2)
        Me.res2.Controls.Add(Me.lblResS2)
        Me.res2.BorderColor = System.Drawing.Color.FromArgb(40, 48, 64)
        Me.res2.BorderRadius = 16
        Me.res2.BorderThickness = 1
        Me.res2.FillColor = System.Drawing.Color.FromArgb(21, 26, 36)
        Me.res2.Location = New System.Drawing.Point(886, 12)
        Me.res2.Name = "res2"
        Me.res2.Size = New System.Drawing.Size(312, 150)
        Me.res2.TabIndex = 3
        '
        'gaRes2
        '
        Me.gaRes2.Caption = "Disk"
        Me.gaRes2.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.gaRes2.Location = New System.Drawing.Point(16, 18)
        Me.gaRes2.Maximum = 100
        Me.gaRes2.Minimum = 0
        Me.gaRes2.Name = "gaRes2"
        Me.gaRes2.RoundCaps = True
        Me.gaRes2.SecondaryColor = System.Drawing.Color.FromArgb(251, 146, 60)
        Me.gaRes2.ShowBackground = False
        Me.gaRes2.Size = New System.Drawing.Size(110, 110)
        Me.gaRes2.Suffix = " %"
        Me.gaRes2.TabIndex = 0
        Me.gaRes2.Thickness = 10
        Me.gaRes2.TrackColor = System.Drawing.Color.FromArgb(40, 46, 62)
        Me.gaRes2.Value = 4
        Me.gaRes2.ValueColor = System.Drawing.Color.FromArgb(251, 191, 36)
        '
        'lblResT2
        '
        Me.lblResT2.AutoSize = False
        Me.lblResT2.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblResT2.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.lblResT2.Location = New System.Drawing.Point(142, 24)
        Me.lblResT2.Name = "lblResT2"
        Me.lblResT2.Size = New System.Drawing.Size(154, 24)
        Me.lblResT2.TabIndex = 1
        Me.lblResT2.Text = "Disk"
        Me.lblResT2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblResV2
        '
        Me.lblResV2.AutoSize = False
        Me.lblResV2.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblResV2.ForeColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.lblResV2.Location = New System.Drawing.Point(142, 50)
        Me.lblResV2.Name = "lblResV2"
        Me.lblResV2.Size = New System.Drawing.Size(154, 30)
        Me.lblResV2.TabIndex = 2
        Me.lblResV2.Text = "4%"
        Me.lblResV2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblResS2
        '
        Me.lblResS2.AutoSize = False
        Me.lblResS2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblResS2.ForeColor = System.Drawing.Color.FromArgb(136, 148, 170)
        Me.lblResS2.Location = New System.Drawing.Point(142, 100)
        Me.lblResS2.Name = "lblResS2"
        Me.lblResS2.Size = New System.Drawing.Size(160, 36)
        Me.lblResS2.TabIndex = 3
        Me.lblResS2.Text = "NVMe SSD 1 TB  -  412 GB used"
        Me.lblResS2.TextAlign = System.Drawing.ContentAlignment.TopLeft
        '
        'res3
        '
        Me.res3.Controls.Add(Me.gaRes3)
        Me.res3.Controls.Add(Me.lblResT3)
        Me.res3.Controls.Add(Me.lblResV3)
        Me.res3.Controls.Add(Me.lblResS3)
        Me.res3.BorderColor = System.Drawing.Color.FromArgb(40, 48, 64)
        Me.res3.BorderRadius = 16
        Me.res3.BorderThickness = 1
        Me.res3.FillColor = System.Drawing.Color.FromArgb(21, 26, 36)
        Me.res3.Location = New System.Drawing.Point(1218, 12)
        Me.res3.Name = "res3"
        Me.res3.Size = New System.Drawing.Size(312, 150)
        Me.res3.TabIndex = 4
        '
        'gaRes3
        '
        Me.gaRes3.Caption = "Network"
        Me.gaRes3.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.gaRes3.Location = New System.Drawing.Point(16, 18)
        Me.gaRes3.Maximum = 100
        Me.gaRes3.Minimum = 0
        Me.gaRes3.Name = "gaRes3"
        Me.gaRes3.RoundCaps = True
        Me.gaRes3.SecondaryColor = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.gaRes3.ShowBackground = False
        Me.gaRes3.Size = New System.Drawing.Size(110, 110)
        Me.gaRes3.Suffix = " %"
        Me.gaRes3.TabIndex = 0
        Me.gaRes3.Thickness = 10
        Me.gaRes3.TrackColor = System.Drawing.Color.FromArgb(40, 46, 62)
        Me.gaRes3.Value = 18
        Me.gaRes3.ValueColor = System.Drawing.Color.FromArgb(167, 139, 250)
        '
        'lblResT3
        '
        Me.lblResT3.AutoSize = False
        Me.lblResT3.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblResT3.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.lblResT3.Location = New System.Drawing.Point(142, 24)
        Me.lblResT3.Name = "lblResT3"
        Me.lblResT3.Size = New System.Drawing.Size(154, 24)
        Me.lblResT3.TabIndex = 1
        Me.lblResT3.Text = "Network"
        Me.lblResT3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblResV3
        '
        Me.lblResV3.AutoSize = False
        Me.lblResV3.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblResV3.ForeColor = System.Drawing.Color.FromArgb(167, 139, 250)
        Me.lblResV3.Location = New System.Drawing.Point(142, 50)
        Me.lblResV3.Name = "lblResV3"
        Me.lblResV3.Size = New System.Drawing.Size(154, 30)
        Me.lblResV3.TabIndex = 2
        Me.lblResV3.Text = "18%"
        Me.lblResV3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblResS3
        '
        Me.lblResS3.AutoSize = False
        Me.lblResS3.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblResS3.ForeColor = System.Drawing.Color.FromArgb(136, 148, 170)
        Me.lblResS3.Location = New System.Drawing.Point(142, 100)
        Me.lblResS3.Name = "lblResS3"
        Me.lblResS3.Size = New System.Drawing.Size(160, 36)
        Me.lblResS3.TabIndex = 3
        Me.lblResS3.Text = "1.2 Gbps  -  142 Mbps now"
        Me.lblResS3.TextAlign = System.Drawing.ContentAlignment.TopLeft
        '
        'cardProc
        '
        Me.cardProc.Controls.Add(Me.lblProcT)
        Me.cardProc.Controls.Add(Me.btnRunTask)
        Me.cardProc.Controls.Add(Me.btnEndTask)
        Me.cardProc.Controls.Add(Me.sepProc)
        Me.cardProc.Controls.Add(Me.hl0)
        Me.cardProc.Controls.Add(Me.hl1)
        Me.cardProc.Controls.Add(Me.hp2)
        Me.cardProc.Controls.Add(Me.hl2)
        Me.cardProc.Controls.Add(Me.hp3)
        Me.cardProc.Controls.Add(Me.hl3)
        Me.cardProc.Controls.Add(Me.hp4)
        Me.cardProc.Controls.Add(Me.hl4)
        Me.cardProc.Controls.Add(Me.hp5)
        Me.cardProc.Controls.Add(Me.hl5)
        Me.cardProc.Controls.Add(Me.pr0)
        Me.cardProc.Controls.Add(Me.pr1)
        Me.cardProc.Controls.Add(Me.pr2)
        Me.cardProc.Controls.Add(Me.pr3)
        Me.cardProc.Controls.Add(Me.pr4)
        Me.cardProc.Controls.Add(Me.pr5)
        Me.cardProc.Controls.Add(Me.pr6)
        Me.cardProc.Controls.Add(Me.pr7)
        Me.cardProc.Controls.Add(Me.pr8)
        Me.cardProc.BorderColor = System.Drawing.Color.FromArgb(40, 48, 64)
        Me.cardProc.BorderRadius = 16
        Me.cardProc.BorderThickness = 1
        Me.cardProc.FillColor = System.Drawing.Color.FromArgb(21, 26, 36)
        Me.cardProc.Location = New System.Drawing.Point(222, 174)
        Me.cardProc.Name = "cardProc"
        Me.cardProc.Size = New System.Drawing.Size(804, 574)
        Me.cardProc.TabIndex = 5
        '
        'lblProcT
        '
        Me.lblProcT.AutoSize = False
        Me.lblProcT.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.lblProcT.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.lblProcT.Location = New System.Drawing.Point(22, 12)
        Me.lblProcT.Name = "lblProcT"
        Me.lblProcT.Size = New System.Drawing.Size(200, 32)
        Me.lblProcT.TabIndex = 0
        Me.lblProcT.Text = "Top processes"
        Me.lblProcT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnRunTask
        '
        Me.btnRunTask.BorderRadius = 10
        Me.btnRunTask.FillColor = System.Drawing.Color.FromArgb(34, 42, 58)
        Me.btnRunTask.FillColor2 = System.Drawing.Color.FromArgb(26, 32, 46)
        Me.btnRunTask.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnRunTask.ForeColor = System.Drawing.Color.White
        Me.btnRunTask.HoverColor = System.Drawing.Color.FromArgb(50, 60, 80)
        Me.btnRunTask.HoverColor2 = System.Drawing.Color.FromArgb(38, 46, 64)
        Me.btnRunTask.Location = New System.Drawing.Point(560, 10)
        Me.btnRunTask.Name = "btnRunTask"
        Me.btnRunTask.PressedColor = System.Drawing.Color.FromArgb(22, 28, 40)
        Me.btnRunTask.PressedColor2 = System.Drawing.Color.FromArgb(18, 22, 32)
        Me.btnRunTask.Size = New System.Drawing.Size(110, 36)
        Me.btnRunTask.TabIndex = 1
        Me.btnRunTask.Text = "Run new"
        '
        'btnEndTask
        '
        Me.btnEndTask.BorderRadius = 10
        Me.btnEndTask.FillColor = System.Drawing.Color.FromArgb(248, 113, 113)
        Me.btnEndTask.FillColor2 = System.Drawing.Color.FromArgb(220, 60, 80)
        Me.btnEndTask.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnEndTask.ForeColor = System.Drawing.Color.White
        Me.btnEndTask.HoverColor = System.Drawing.Color.FromArgb(252, 140, 140)
        Me.btnEndTask.HoverColor2 = System.Drawing.Color.FromArgb(238, 90, 105)
        Me.btnEndTask.Location = New System.Drawing.Point(678, 10)
        Me.btnEndTask.Name = "btnEndTask"
        Me.btnEndTask.PressedColor = System.Drawing.Color.FromArgb(190, 50, 70)
        Me.btnEndTask.PressedColor2 = System.Drawing.Color.FromArgb(160, 36, 56)
        Me.btnEndTask.Size = New System.Drawing.Size(124, 36)
        Me.btnEndTask.TabIndex = 2
        Me.btnEndTask.Text = "End task"
        '
        'sepProc
        '
        Me.sepProc.LineColor = System.Drawing.Color.FromArgb(62, 68, 86)
        Me.sepProc.Location = New System.Drawing.Point(18, 54)
        Me.sepProc.Name = "sepProc"
        Me.sepProc.Size = New System.Drawing.Size(768, 10)
        Me.sepProc.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepProc.TabIndex = 3
        '
        'hl0
        '
        Me.hl0.AutoSize = False
        Me.hl0.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.hl0.ForeColor = System.Drawing.Color.FromArgb(136, 148, 170)
        Me.hl0.Location = New System.Drawing.Point(20, 80)
        Me.hl0.Name = "hl0"
        Me.hl0.Size = New System.Drawing.Size(220, 20)
        Me.hl0.TabIndex = 4
        Me.hl0.Text = "Name"
        Me.hl0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hl1
        '
        Me.hl1.AutoSize = False
        Me.hl1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.hl1.ForeColor = System.Drawing.Color.FromArgb(136, 148, 170)
        Me.hl1.Location = New System.Drawing.Point(258, 80)
        Me.hl1.Name = "hl1"
        Me.hl1.Size = New System.Drawing.Size(82, 20)
        Me.hl1.TabIndex = 5
        Me.hl1.Text = "Status"
        Me.hl1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hp2
        '
        Me.hp2.AutoSize = False
        Me.hp2.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.hp2.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.hp2.Location = New System.Drawing.Point(360, 62)
        Me.hp2.Name = "hp2"
        Me.hp2.Size = New System.Drawing.Size(78, 28)
        Me.hp2.TabIndex = 6
        Me.hp2.Text = "23%"
        Me.hp2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'hl2
        '
        Me.hl2.AutoSize = False
        Me.hl2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.hl2.ForeColor = System.Drawing.Color.FromArgb(136, 148, 170)
        Me.hl2.Location = New System.Drawing.Point(360, 90)
        Me.hl2.Name = "hl2"
        Me.hl2.Size = New System.Drawing.Size(78, 18)
        Me.hl2.TabIndex = 7
        Me.hl2.Text = "CPU"
        Me.hl2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'hp3
        '
        Me.hp3.AutoSize = False
        Me.hp3.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.hp3.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.hp3.Location = New System.Drawing.Point(454, 62)
        Me.hp3.Name = "hp3"
        Me.hp3.Size = New System.Drawing.Size(92, 28)
        Me.hp3.TabIndex = 8
        Me.hp3.Text = "61%"
        Me.hp3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'hl3
        '
        Me.hl3.AutoSize = False
        Me.hl3.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.hl3.ForeColor = System.Drawing.Color.FromArgb(136, 148, 170)
        Me.hl3.Location = New System.Drawing.Point(454, 90)
        Me.hl3.Name = "hl3"
        Me.hl3.Size = New System.Drawing.Size(92, 18)
        Me.hl3.TabIndex = 9
        Me.hl3.Text = "Memory"
        Me.hl3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'hp4
        '
        Me.hp4.AutoSize = False
        Me.hp4.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.hp4.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.hp4.Location = New System.Drawing.Point(562, 62)
        Me.hp4.Name = "hp4"
        Me.hp4.Size = New System.Drawing.Size(78, 28)
        Me.hp4.TabIndex = 10
        Me.hp4.Text = "4%"
        Me.hp4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'hl4
        '
        Me.hl4.AutoSize = False
        Me.hl4.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.hl4.ForeColor = System.Drawing.Color.FromArgb(136, 148, 170)
        Me.hl4.Location = New System.Drawing.Point(562, 90)
        Me.hl4.Name = "hl4"
        Me.hl4.Size = New System.Drawing.Size(78, 18)
        Me.hl4.TabIndex = 11
        Me.hl4.Text = "Disk"
        Me.hl4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'hp5
        '
        Me.hp5.AutoSize = False
        Me.hp5.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.hp5.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.hp5.Location = New System.Drawing.Point(656, 62)
        Me.hp5.Name = "hp5"
        Me.hp5.Size = New System.Drawing.Size(100, 28)
        Me.hp5.TabIndex = 12
        Me.hp5.Text = "18%"
        Me.hp5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'hl5
        '
        Me.hl5.AutoSize = False
        Me.hl5.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.hl5.ForeColor = System.Drawing.Color.FromArgb(136, 148, 170)
        Me.hl5.Location = New System.Drawing.Point(656, 90)
        Me.hl5.Name = "hl5"
        Me.hl5.Size = New System.Drawing.Size(100, 18)
        Me.hl5.TabIndex = 13
        Me.hl5.Text = "Network"
        Me.hl5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pr0
        '
        Me.pr0.Controls.Add(Me.av0)
        Me.pr0.Controls.Add(Me.nm0)
        Me.pr0.Controls.Add(Me.st0)
        Me.pr0.Controls.Add(Me.cc0)
        Me.pr0.Controls.Add(Me.cm0)
        Me.pr0.Controls.Add(Me.cd0)
        Me.pr0.Controls.Add(Me.cn0)
        Me.pr0.BorderRadius = 12
        Me.pr0.BorderThickness = 0
        Me.pr0.FillColor = System.Drawing.Color.FromArgb(21, 26, 36)
        Me.pr0.HoverFillColor = System.Drawing.Color.FromArgb(32, 38, 52)
        Me.pr0.Location = New System.Drawing.Point(12, 118)
        Me.pr0.Name = "pr0"
        Me.pr0.Size = New System.Drawing.Size(780, 44)
        Me.pr0.TabIndex = 14
        '
        'av0
        '
        Me.av0.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av0.ForeColor = System.Drawing.Color.White
        Me.av0.Location = New System.Drawing.Point(8, 6)
        Me.av0.Name = "av0"
        Me.av0.PlaceholderColor = System.Drawing.Color.FromArgb(38, 48, 70)
        Me.av0.RingColor = System.Drawing.Color.FromArgb(250, 204, 21)
        Me.av0.RingColor2 = System.Drawing.Color.FromArgb(251, 146, 60)
        Me.av0.RingThickness = 2
        Me.av0.Size = New System.Drawing.Size(32, 32)
        Me.av0.TabIndex = 0
        Me.av0.Text = "CH"
        '
        'nm0
        '
        Me.nm0.AutoSize = False
        Me.nm0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.nm0.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.nm0.Location = New System.Drawing.Point(52, 8)
        Me.nm0.Name = "nm0"
        Me.nm0.Size = New System.Drawing.Size(196, 28)
        Me.nm0.TabIndex = 1
        Me.nm0.Text = "Chrome  (24)"
        Me.nm0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st0
        '
        Me.st0.AutoSize = False
        Me.st0.BackGradientColor = System.Drawing.Color.FromArgb(22, 48, 40)
        Me.st0.BorderRadius = 10
        Me.st0.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st0.ForeColor = System.Drawing.Color.FromArgb(120, 230, 160)
        Me.st0.Location = New System.Drawing.Point(246, 10)
        Me.st0.Name = "st0"
        Me.st0.Size = New System.Drawing.Size(82, 20)
        Me.st0.TabIndex = 2
        Me.st0.Text = "Running"
        Me.st0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cc0
        '
        Me.cc0.AutoSize = False
        Me.cc0.BackGradientColor = System.Drawing.Color.FromArgb(44, 70, 60)
        Me.cc0.BorderRadius = 8
        Me.cc0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc0.ForeColor = System.Drawing.Color.White
        Me.cc0.Location = New System.Drawing.Point(348, 7)
        Me.cc0.Name = "cc0"
        Me.cc0.Size = New System.Drawing.Size(78, 30)
        Me.cc0.TabIndex = 3
        Me.cc0.Text = "18.4%"
        Me.cc0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cm0
        '
        Me.cm0.AutoSize = False
        Me.cm0.BackGradientColor = System.Drawing.Color.FromArgb(120, 100, 24)
        Me.cm0.BorderRadius = 8
        Me.cm0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm0.ForeColor = System.Drawing.Color.White
        Me.cm0.Location = New System.Drawing.Point(442, 7)
        Me.cm0.Name = "cm0"
        Me.cm0.Size = New System.Drawing.Size(92, 30)
        Me.cm0.TabIndex = 4
        Me.cm0.Text = "2,184 MB"
        Me.cm0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cd0
        '
        Me.cd0.AutoSize = False
        Me.cd0.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cd0.BorderRadius = 8
        Me.cd0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd0.ForeColor = System.Drawing.Color.White
        Me.cd0.Location = New System.Drawing.Point(550, 7)
        Me.cd0.Name = "cd0"
        Me.cd0.Size = New System.Drawing.Size(78, 30)
        Me.cd0.TabIndex = 5
        Me.cd0.Text = "0.4 MB/s"
        Me.cd0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cn0
        '
        Me.cn0.AutoSize = False
        Me.cn0.BackGradientColor = System.Drawing.Color.FromArgb(44, 70, 60)
        Me.cn0.BorderRadius = 8
        Me.cn0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn0.ForeColor = System.Drawing.Color.White
        Me.cn0.Location = New System.Drawing.Point(644, 7)
        Me.cn0.Name = "cn0"
        Me.cn0.Size = New System.Drawing.Size(100, 30)
        Me.cn0.TabIndex = 6
        Me.cn0.Text = "142 Mbps"
        Me.cn0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pr1
        '
        Me.pr1.Controls.Add(Me.av1)
        Me.pr1.Controls.Add(Me.nm1)
        Me.pr1.Controls.Add(Me.st1)
        Me.pr1.Controls.Add(Me.cc1)
        Me.pr1.Controls.Add(Me.cm1)
        Me.pr1.Controls.Add(Me.cd1)
        Me.pr1.Controls.Add(Me.cn1)
        Me.pr1.BorderRadius = 12
        Me.pr1.BorderThickness = 0
        Me.pr1.FillColor = System.Drawing.Color.FromArgb(21, 26, 36)
        Me.pr1.HoverFillColor = System.Drawing.Color.FromArgb(32, 38, 52)
        Me.pr1.Location = New System.Drawing.Point(12, 166)
        Me.pr1.Name = "pr1"
        Me.pr1.Size = New System.Drawing.Size(780, 44)
        Me.pr1.TabIndex = 15
        '
        'av1
        '
        Me.av1.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av1.ForeColor = System.Drawing.Color.White
        Me.av1.Location = New System.Drawing.Point(8, 6)
        Me.av1.Name = "av1"
        Me.av1.PlaceholderColor = System.Drawing.Color.FromArgb(38, 48, 70)
        Me.av1.RingColor = System.Drawing.Color.FromArgb(124, 58, 237)
        Me.av1.RingColor2 = System.Drawing.Color.FromArgb(168, 85, 247)
        Me.av1.RingThickness = 2
        Me.av1.Size = New System.Drawing.Size(32, 32)
        Me.av1.TabIndex = 0
        Me.av1.Text = "VS"
        '
        'nm1
        '
        Me.nm1.AutoSize = False
        Me.nm1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.nm1.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.nm1.Location = New System.Drawing.Point(52, 8)
        Me.nm1.Name = "nm1"
        Me.nm1.Size = New System.Drawing.Size(196, 28)
        Me.nm1.TabIndex = 1
        Me.nm1.Text = "Visual Studio 2022"
        Me.nm1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st1
        '
        Me.st1.AutoSize = False
        Me.st1.BackGradientColor = System.Drawing.Color.FromArgb(22, 48, 40)
        Me.st1.BorderRadius = 10
        Me.st1.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st1.ForeColor = System.Drawing.Color.FromArgb(120, 230, 160)
        Me.st1.Location = New System.Drawing.Point(246, 10)
        Me.st1.Name = "st1"
        Me.st1.Size = New System.Drawing.Size(82, 20)
        Me.st1.TabIndex = 2
        Me.st1.Text = "Running"
        Me.st1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cc1
        '
        Me.cc1.AutoSize = False
        Me.cc1.BackGradientColor = System.Drawing.Color.FromArgb(44, 70, 60)
        Me.cc1.BorderRadius = 8
        Me.cc1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc1.ForeColor = System.Drawing.Color.White
        Me.cc1.Location = New System.Drawing.Point(348, 7)
        Me.cc1.Name = "cc1"
        Me.cc1.Size = New System.Drawing.Size(78, 30)
        Me.cc1.TabIndex = 3
        Me.cc1.Text = "9.2%"
        Me.cc1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cm1
        '
        Me.cm1.AutoSize = False
        Me.cm1.BackGradientColor = System.Drawing.Color.FromArgb(120, 100, 24)
        Me.cm1.BorderRadius = 8
        Me.cm1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm1.ForeColor = System.Drawing.Color.White
        Me.cm1.Location = New System.Drawing.Point(442, 7)
        Me.cm1.Name = "cm1"
        Me.cm1.Size = New System.Drawing.Size(92, 30)
        Me.cm1.TabIndex = 4
        Me.cm1.Text = "1,420 MB"
        Me.cm1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cd1
        '
        Me.cd1.AutoSize = False
        Me.cd1.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cd1.BorderRadius = 8
        Me.cd1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd1.ForeColor = System.Drawing.Color.White
        Me.cd1.Location = New System.Drawing.Point(550, 7)
        Me.cd1.Name = "cd1"
        Me.cd1.Size = New System.Drawing.Size(78, 30)
        Me.cd1.TabIndex = 5
        Me.cd1.Text = "0.1 MB/s"
        Me.cd1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cn1
        '
        Me.cn1.AutoSize = False
        Me.cn1.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cn1.BorderRadius = 8
        Me.cn1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn1.ForeColor = System.Drawing.Color.White
        Me.cn1.Location = New System.Drawing.Point(644, 7)
        Me.cn1.Name = "cn1"
        Me.cn1.Size = New System.Drawing.Size(100, 30)
        Me.cn1.TabIndex = 6
        Me.cn1.Text = "0 Mbps"
        Me.cn1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pr2
        '
        Me.pr2.Controls.Add(Me.av2)
        Me.pr2.Controls.Add(Me.nm2)
        Me.pr2.Controls.Add(Me.st2)
        Me.pr2.Controls.Add(Me.cc2)
        Me.pr2.Controls.Add(Me.cm2)
        Me.pr2.Controls.Add(Me.cd2)
        Me.pr2.Controls.Add(Me.cn2)
        Me.pr2.BorderRadius = 12
        Me.pr2.BorderThickness = 0
        Me.pr2.FillColor = System.Drawing.Color.FromArgb(21, 26, 36)
        Me.pr2.HoverFillColor = System.Drawing.Color.FromArgb(32, 38, 52)
        Me.pr2.Location = New System.Drawing.Point(12, 214)
        Me.pr2.Name = "pr2"
        Me.pr2.Size = New System.Drawing.Size(780, 44)
        Me.pr2.TabIndex = 16
        '
        'av2
        '
        Me.av2.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av2.ForeColor = System.Drawing.Color.White
        Me.av2.Location = New System.Drawing.Point(8, 6)
        Me.av2.Name = "av2"
        Me.av2.PlaceholderColor = System.Drawing.Color.FromArgb(38, 48, 70)
        Me.av2.RingColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.av2.RingColor2 = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.av2.RingThickness = 2
        Me.av2.Size = New System.Drawing.Size(32, 32)
        Me.av2.TabIndex = 0
        Me.av2.Text = "EX"
        '
        'nm2
        '
        Me.nm2.AutoSize = False
        Me.nm2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.nm2.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.nm2.Location = New System.Drawing.Point(52, 8)
        Me.nm2.Name = "nm2"
        Me.nm2.Size = New System.Drawing.Size(196, 28)
        Me.nm2.TabIndex = 1
        Me.nm2.Text = "Windows Explorer"
        Me.nm2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st2
        '
        Me.st2.AutoSize = False
        Me.st2.BackGradientColor = System.Drawing.Color.FromArgb(22, 48, 40)
        Me.st2.BorderRadius = 10
        Me.st2.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st2.ForeColor = System.Drawing.Color.FromArgb(120, 230, 160)
        Me.st2.Location = New System.Drawing.Point(246, 10)
        Me.st2.Name = "st2"
        Me.st2.Size = New System.Drawing.Size(82, 20)
        Me.st2.TabIndex = 2
        Me.st2.Text = "Running"
        Me.st2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cc2
        '
        Me.cc2.AutoSize = False
        Me.cc2.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cc2.BorderRadius = 8
        Me.cc2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc2.ForeColor = System.Drawing.Color.White
        Me.cc2.Location = New System.Drawing.Point(348, 7)
        Me.cc2.Name = "cc2"
        Me.cc2.Size = New System.Drawing.Size(78, 30)
        Me.cc2.TabIndex = 3
        Me.cc2.Text = "1.3%"
        Me.cc2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cm2
        '
        Me.cm2.AutoSize = False
        Me.cm2.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cm2.BorderRadius = 8
        Me.cm2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm2.ForeColor = System.Drawing.Color.White
        Me.cm2.Location = New System.Drawing.Point(442, 7)
        Me.cm2.Name = "cm2"
        Me.cm2.Size = New System.Drawing.Size(92, 30)
        Me.cm2.TabIndex = 4
        Me.cm2.Text = "96 MB"
        Me.cm2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cd2
        '
        Me.cd2.AutoSize = False
        Me.cd2.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cd2.BorderRadius = 8
        Me.cd2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd2.ForeColor = System.Drawing.Color.White
        Me.cd2.Location = New System.Drawing.Point(550, 7)
        Me.cd2.Name = "cd2"
        Me.cd2.Size = New System.Drawing.Size(78, 30)
        Me.cd2.TabIndex = 5
        Me.cd2.Text = "0.0 MB/s"
        Me.cd2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cn2
        '
        Me.cn2.AutoSize = False
        Me.cn2.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cn2.BorderRadius = 8
        Me.cn2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn2.ForeColor = System.Drawing.Color.White
        Me.cn2.Location = New System.Drawing.Point(644, 7)
        Me.cn2.Name = "cn2"
        Me.cn2.Size = New System.Drawing.Size(100, 30)
        Me.cn2.TabIndex = 6
        Me.cn2.Text = "0 Mbps"
        Me.cn2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pr3
        '
        Me.pr3.Controls.Add(Me.av3)
        Me.pr3.Controls.Add(Me.nm3)
        Me.pr3.Controls.Add(Me.st3)
        Me.pr3.Controls.Add(Me.cc3)
        Me.pr3.Controls.Add(Me.cm3)
        Me.pr3.Controls.Add(Me.cd3)
        Me.pr3.Controls.Add(Me.cn3)
        Me.pr3.BorderRadius = 12
        Me.pr3.BorderThickness = 0
        Me.pr3.FillColor = System.Drawing.Color.FromArgb(21, 26, 36)
        Me.pr3.HoverFillColor = System.Drawing.Color.FromArgb(32, 38, 52)
        Me.pr3.Location = New System.Drawing.Point(12, 262)
        Me.pr3.Name = "pr3"
        Me.pr3.Size = New System.Drawing.Size(780, 44)
        Me.pr3.TabIndex = 17
        '
        'av3
        '
        Me.av3.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av3.ForeColor = System.Drawing.Color.White
        Me.av3.Location = New System.Drawing.Point(8, 6)
        Me.av3.Name = "av3"
        Me.av3.PlaceholderColor = System.Drawing.Color.FromArgb(38, 48, 70)
        Me.av3.RingColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.av3.RingColor2 = System.Drawing.Color.FromArgb(14, 165, 233)
        Me.av3.RingThickness = 2
        Me.av3.Size = New System.Drawing.Size(32, 32)
        Me.av3.TabIndex = 0
        Me.av3.Text = "DK"
        '
        'nm3
        '
        Me.nm3.AutoSize = False
        Me.nm3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.nm3.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.nm3.Location = New System.Drawing.Point(52, 8)
        Me.nm3.Name = "nm3"
        Me.nm3.Size = New System.Drawing.Size(196, 28)
        Me.nm3.TabIndex = 1
        Me.nm3.Text = "Docker Desktop"
        Me.nm3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st3
        '
        Me.st3.AutoSize = False
        Me.st3.BackGradientColor = System.Drawing.Color.FromArgb(22, 48, 40)
        Me.st3.BorderRadius = 10
        Me.st3.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st3.ForeColor = System.Drawing.Color.FromArgb(120, 230, 160)
        Me.st3.Location = New System.Drawing.Point(246, 10)
        Me.st3.Name = "st3"
        Me.st3.Size = New System.Drawing.Size(82, 20)
        Me.st3.TabIndex = 2
        Me.st3.Text = "Running"
        Me.st3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cc3
        '
        Me.cc3.AutoSize = False
        Me.cc3.BackGradientColor = System.Drawing.Color.FromArgb(44, 70, 60)
        Me.cc3.BorderRadius = 8
        Me.cc3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc3.ForeColor = System.Drawing.Color.White
        Me.cc3.Location = New System.Drawing.Point(348, 7)
        Me.cc3.Name = "cc3"
        Me.cc3.Size = New System.Drawing.Size(78, 30)
        Me.cc3.TabIndex = 3
        Me.cc3.Text = "6.8%"
        Me.cc3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cm3
        '
        Me.cm3.AutoSize = False
        Me.cm3.BackGradientColor = System.Drawing.Color.FromArgb(120, 100, 24)
        Me.cm3.BorderRadius = 8
        Me.cm3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm3.ForeColor = System.Drawing.Color.White
        Me.cm3.Location = New System.Drawing.Point(442, 7)
        Me.cm3.Name = "cm3"
        Me.cm3.Size = New System.Drawing.Size(92, 30)
        Me.cm3.TabIndex = 4
        Me.cm3.Text = "980 MB"
        Me.cm3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cd3
        '
        Me.cd3.AutoSize = False
        Me.cd3.BackGradientColor = System.Drawing.Color.FromArgb(120, 100, 24)
        Me.cd3.BorderRadius = 8
        Me.cd3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd3.ForeColor = System.Drawing.Color.White
        Me.cd3.Location = New System.Drawing.Point(550, 7)
        Me.cd3.Name = "cd3"
        Me.cd3.Size = New System.Drawing.Size(78, 30)
        Me.cd3.TabIndex = 5
        Me.cd3.Text = "2.4 MB/s"
        Me.cd3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cn3
        '
        Me.cn3.AutoSize = False
        Me.cn3.BackGradientColor = System.Drawing.Color.FromArgb(44, 70, 60)
        Me.cn3.BorderRadius = 8
        Me.cn3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn3.ForeColor = System.Drawing.Color.White
        Me.cn3.Location = New System.Drawing.Point(644, 7)
        Me.cn3.Name = "cn3"
        Me.cn3.Size = New System.Drawing.Size(100, 30)
        Me.cn3.TabIndex = 6
        Me.cn3.Text = "8 Mbps"
        Me.cn3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pr4
        '
        Me.pr4.Controls.Add(Me.av4)
        Me.pr4.Controls.Add(Me.nm4)
        Me.pr4.Controls.Add(Me.st4)
        Me.pr4.Controls.Add(Me.cc4)
        Me.pr4.Controls.Add(Me.cm4)
        Me.pr4.Controls.Add(Me.cd4)
        Me.pr4.Controls.Add(Me.cn4)
        Me.pr4.BorderRadius = 12
        Me.pr4.BorderThickness = 0
        Me.pr4.FillColor = System.Drawing.Color.FromArgb(21, 26, 36)
        Me.pr4.HoverFillColor = System.Drawing.Color.FromArgb(32, 38, 52)
        Me.pr4.Location = New System.Drawing.Point(12, 310)
        Me.pr4.Name = "pr4"
        Me.pr4.Size = New System.Drawing.Size(780, 44)
        Me.pr4.TabIndex = 18
        '
        'av4
        '
        Me.av4.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av4.ForeColor = System.Drawing.Color.White
        Me.av4.Location = New System.Drawing.Point(8, 6)
        Me.av4.Name = "av4"
        Me.av4.PlaceholderColor = System.Drawing.Color.FromArgb(38, 48, 70)
        Me.av4.RingColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.av4.RingColor2 = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.av4.RingThickness = 2
        Me.av4.Size = New System.Drawing.Size(32, 32)
        Me.av4.TabIndex = 0
        Me.av4.Text = "SQ"
        '
        'nm4
        '
        Me.nm4.AutoSize = False
        Me.nm4.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.nm4.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.nm4.Location = New System.Drawing.Point(52, 8)
        Me.nm4.Name = "nm4"
        Me.nm4.Size = New System.Drawing.Size(196, 28)
        Me.nm4.TabIndex = 1
        Me.nm4.Text = "SQL Server"
        Me.nm4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st4
        '
        Me.st4.AutoSize = False
        Me.st4.BackGradientColor = System.Drawing.Color.FromArgb(22, 48, 40)
        Me.st4.BorderRadius = 10
        Me.st4.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st4.ForeColor = System.Drawing.Color.FromArgb(120, 230, 160)
        Me.st4.Location = New System.Drawing.Point(246, 10)
        Me.st4.Name = "st4"
        Me.st4.Size = New System.Drawing.Size(82, 20)
        Me.st4.TabIndex = 2
        Me.st4.Text = "Running"
        Me.st4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cc4
        '
        Me.cc4.AutoSize = False
        Me.cc4.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cc4.BorderRadius = 8
        Me.cc4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc4.ForeColor = System.Drawing.Color.White
        Me.cc4.Location = New System.Drawing.Point(348, 7)
        Me.cc4.Name = "cc4"
        Me.cc4.Size = New System.Drawing.Size(78, 30)
        Me.cc4.TabIndex = 3
        Me.cc4.Text = "4.1%"
        Me.cc4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cm4
        '
        Me.cm4.AutoSize = False
        Me.cm4.BackGradientColor = System.Drawing.Color.FromArgb(120, 100, 24)
        Me.cm4.BorderRadius = 8
        Me.cm4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm4.ForeColor = System.Drawing.Color.White
        Me.cm4.Location = New System.Drawing.Point(442, 7)
        Me.cm4.Name = "cm4"
        Me.cm4.Size = New System.Drawing.Size(92, 30)
        Me.cm4.TabIndex = 4
        Me.cm4.Text = "612 MB"
        Me.cm4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cd4
        '
        Me.cd4.AutoSize = False
        Me.cd4.BackGradientColor = System.Drawing.Color.FromArgb(44, 70, 60)
        Me.cd4.BorderRadius = 8
        Me.cd4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd4.ForeColor = System.Drawing.Color.White
        Me.cd4.Location = New System.Drawing.Point(550, 7)
        Me.cd4.Name = "cd4"
        Me.cd4.Size = New System.Drawing.Size(78, 30)
        Me.cd4.TabIndex = 5
        Me.cd4.Text = "1.1 MB/s"
        Me.cd4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cn4
        '
        Me.cn4.AutoSize = False
        Me.cn4.BackGradientColor = System.Drawing.Color.FromArgb(44, 70, 60)
        Me.cn4.BorderRadius = 8
        Me.cn4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn4.ForeColor = System.Drawing.Color.White
        Me.cn4.Location = New System.Drawing.Point(644, 7)
        Me.cn4.Name = "cn4"
        Me.cn4.Size = New System.Drawing.Size(100, 30)
        Me.cn4.TabIndex = 6
        Me.cn4.Text = "1 Mbps"
        Me.cn4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pr5
        '
        Me.pr5.Controls.Add(Me.av5)
        Me.pr5.Controls.Add(Me.nm5)
        Me.pr5.Controls.Add(Me.st5)
        Me.pr5.Controls.Add(Me.cc5)
        Me.pr5.Controls.Add(Me.cm5)
        Me.pr5.Controls.Add(Me.cd5)
        Me.pr5.Controls.Add(Me.cn5)
        Me.pr5.BorderRadius = 12
        Me.pr5.BorderThickness = 0
        Me.pr5.FillColor = System.Drawing.Color.FromArgb(21, 26, 36)
        Me.pr5.HoverFillColor = System.Drawing.Color.FromArgb(32, 38, 52)
        Me.pr5.Location = New System.Drawing.Point(12, 358)
        Me.pr5.Name = "pr5"
        Me.pr5.Size = New System.Drawing.Size(780, 44)
        Me.pr5.TabIndex = 19
        '
        'av5
        '
        Me.av5.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av5.ForeColor = System.Drawing.Color.White
        Me.av5.Location = New System.Drawing.Point(8, 6)
        Me.av5.Name = "av5"
        Me.av5.PlaceholderColor = System.Drawing.Color.FromArgb(38, 48, 70)
        Me.av5.RingColor = System.Drawing.Color.FromArgb(244, 63, 94)
        Me.av5.RingColor2 = System.Drawing.Color.FromArgb(251, 113, 133)
        Me.av5.RingThickness = 2
        Me.av5.Size = New System.Drawing.Size(32, 32)
        Me.av5.TabIndex = 0
        Me.av5.Text = "AM"
        '
        'nm5
        '
        Me.nm5.AutoSize = False
        Me.nm5.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.nm5.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.nm5.Location = New System.Drawing.Point(52, 8)
        Me.nm5.Name = "nm5"
        Me.nm5.Size = New System.Drawing.Size(196, 28)
        Me.nm5.TabIndex = 1
        Me.nm5.Text = "Antimalware Service"
        Me.nm5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st5
        '
        Me.st5.AutoSize = False
        Me.st5.BackGradientColor = System.Drawing.Color.FromArgb(22, 48, 40)
        Me.st5.BorderRadius = 10
        Me.st5.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st5.ForeColor = System.Drawing.Color.FromArgb(120, 230, 160)
        Me.st5.Location = New System.Drawing.Point(246, 10)
        Me.st5.Name = "st5"
        Me.st5.Size = New System.Drawing.Size(82, 20)
        Me.st5.TabIndex = 2
        Me.st5.Text = "Running"
        Me.st5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cc5
        '
        Me.cc5.AutoSize = False
        Me.cc5.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cc5.BorderRadius = 8
        Me.cc5.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc5.ForeColor = System.Drawing.Color.White
        Me.cc5.Location = New System.Drawing.Point(348, 7)
        Me.cc5.Name = "cc5"
        Me.cc5.Size = New System.Drawing.Size(78, 30)
        Me.cc5.TabIndex = 3
        Me.cc5.Text = "4.6%"
        Me.cc5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cm5
        '
        Me.cm5.AutoSize = False
        Me.cm5.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cm5.BorderRadius = 8
        Me.cm5.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm5.ForeColor = System.Drawing.Color.White
        Me.cm5.Location = New System.Drawing.Point(442, 7)
        Me.cm5.Name = "cm5"
        Me.cm5.Size = New System.Drawing.Size(92, 30)
        Me.cm5.TabIndex = 4
        Me.cm5.Text = "268 MB"
        Me.cm5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cd5
        '
        Me.cd5.AutoSize = False
        Me.cd5.BackGradientColor = System.Drawing.Color.FromArgb(44, 70, 60)
        Me.cd5.BorderRadius = 8
        Me.cd5.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd5.ForeColor = System.Drawing.Color.White
        Me.cd5.Location = New System.Drawing.Point(550, 7)
        Me.cd5.Name = "cd5"
        Me.cd5.Size = New System.Drawing.Size(78, 30)
        Me.cd5.TabIndex = 5
        Me.cd5.Text = "1.8 MB/s"
        Me.cd5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cn5
        '
        Me.cn5.AutoSize = False
        Me.cn5.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cn5.BorderRadius = 8
        Me.cn5.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn5.ForeColor = System.Drawing.Color.White
        Me.cn5.Location = New System.Drawing.Point(644, 7)
        Me.cn5.Name = "cn5"
        Me.cn5.Size = New System.Drawing.Size(100, 30)
        Me.cn5.TabIndex = 6
        Me.cn5.Text = "0 Mbps"
        Me.cn5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pr6
        '
        Me.pr6.Controls.Add(Me.av6)
        Me.pr6.Controls.Add(Me.nm6)
        Me.pr6.Controls.Add(Me.st6)
        Me.pr6.Controls.Add(Me.cc6)
        Me.pr6.Controls.Add(Me.cm6)
        Me.pr6.Controls.Add(Me.cd6)
        Me.pr6.Controls.Add(Me.cn6)
        Me.pr6.BorderRadius = 12
        Me.pr6.BorderThickness = 0
        Me.pr6.FillColor = System.Drawing.Color.FromArgb(21, 26, 36)
        Me.pr6.HoverFillColor = System.Drawing.Color.FromArgb(32, 38, 52)
        Me.pr6.Location = New System.Drawing.Point(12, 406)
        Me.pr6.Name = "pr6"
        Me.pr6.Size = New System.Drawing.Size(780, 44)
        Me.pr6.TabIndex = 20
        '
        'av6
        '
        Me.av6.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av6.ForeColor = System.Drawing.Color.White
        Me.av6.Location = New System.Drawing.Point(8, 6)
        Me.av6.Name = "av6"
        Me.av6.PlaceholderColor = System.Drawing.Color.FromArgb(38, 48, 70)
        Me.av6.RingColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.av6.RingColor2 = System.Drawing.Color.FromArgb(14, 165, 233)
        Me.av6.RingThickness = 2
        Me.av6.Size = New System.Drawing.Size(32, 32)
        Me.av6.TabIndex = 0
        Me.av6.Text = "DW"
        '
        'nm6
        '
        Me.nm6.AutoSize = False
        Me.nm6.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.nm6.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.nm6.Location = New System.Drawing.Point(52, 8)
        Me.nm6.Name = "nm6"
        Me.nm6.Size = New System.Drawing.Size(196, 28)
        Me.nm6.TabIndex = 1
        Me.nm6.Text = "Desktop Window Manager"
        Me.nm6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st6
        '
        Me.st6.AutoSize = False
        Me.st6.BackGradientColor = System.Drawing.Color.FromArgb(22, 48, 40)
        Me.st6.BorderRadius = 10
        Me.st6.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st6.ForeColor = System.Drawing.Color.FromArgb(120, 230, 160)
        Me.st6.Location = New System.Drawing.Point(246, 10)
        Me.st6.Name = "st6"
        Me.st6.Size = New System.Drawing.Size(82, 20)
        Me.st6.TabIndex = 2
        Me.st6.Text = "Running"
        Me.st6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cc6
        '
        Me.cc6.AutoSize = False
        Me.cc6.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cc6.BorderRadius = 8
        Me.cc6.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc6.ForeColor = System.Drawing.Color.White
        Me.cc6.Location = New System.Drawing.Point(348, 7)
        Me.cc6.Name = "cc6"
        Me.cc6.Size = New System.Drawing.Size(78, 30)
        Me.cc6.TabIndex = 3
        Me.cc6.Text = "3.4%"
        Me.cc6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cm6
        '
        Me.cm6.AutoSize = False
        Me.cm6.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cm6.BorderRadius = 8
        Me.cm6.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm6.ForeColor = System.Drawing.Color.White
        Me.cm6.Location = New System.Drawing.Point(442, 7)
        Me.cm6.Name = "cm6"
        Me.cm6.Size = New System.Drawing.Size(92, 30)
        Me.cm6.TabIndex = 4
        Me.cm6.Text = "214 MB"
        Me.cm6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cd6
        '
        Me.cd6.AutoSize = False
        Me.cd6.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cd6.BorderRadius = 8
        Me.cd6.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd6.ForeColor = System.Drawing.Color.White
        Me.cd6.Location = New System.Drawing.Point(550, 7)
        Me.cd6.Name = "cd6"
        Me.cd6.Size = New System.Drawing.Size(78, 30)
        Me.cd6.TabIndex = 5
        Me.cd6.Text = "0.0 MB/s"
        Me.cd6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cn6
        '
        Me.cn6.AutoSize = False
        Me.cn6.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cn6.BorderRadius = 8
        Me.cn6.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn6.ForeColor = System.Drawing.Color.White
        Me.cn6.Location = New System.Drawing.Point(644, 7)
        Me.cn6.Name = "cn6"
        Me.cn6.Size = New System.Drawing.Size(100, 30)
        Me.cn6.TabIndex = 6
        Me.cn6.Text = "0 Mbps"
        Me.cn6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pr7
        '
        Me.pr7.Controls.Add(Me.av7)
        Me.pr7.Controls.Add(Me.nm7)
        Me.pr7.Controls.Add(Me.st7)
        Me.pr7.Controls.Add(Me.cc7)
        Me.pr7.Controls.Add(Me.cm7)
        Me.pr7.Controls.Add(Me.cd7)
        Me.pr7.Controls.Add(Me.cn7)
        Me.pr7.BorderRadius = 12
        Me.pr7.BorderThickness = 0
        Me.pr7.FillColor = System.Drawing.Color.FromArgb(21, 26, 36)
        Me.pr7.HoverFillColor = System.Drawing.Color.FromArgb(32, 38, 52)
        Me.pr7.Location = New System.Drawing.Point(12, 454)
        Me.pr7.Name = "pr7"
        Me.pr7.Size = New System.Drawing.Size(780, 44)
        Me.pr7.TabIndex = 21
        '
        'av7
        '
        Me.av7.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av7.ForeColor = System.Drawing.Color.White
        Me.av7.Location = New System.Drawing.Point(8, 6)
        Me.av7.Name = "av7"
        Me.av7.PlaceholderColor = System.Drawing.Color.FromArgb(38, 48, 70)
        Me.av7.RingColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.av7.RingColor2 = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.av7.RingThickness = 2
        Me.av7.Size = New System.Drawing.Size(32, 32)
        Me.av7.TabIndex = 0
        Me.av7.Text = "MT"
        '
        'nm7
        '
        Me.nm7.AutoSize = False
        Me.nm7.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.nm7.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.nm7.Location = New System.Drawing.Point(52, 8)
        Me.nm7.Name = "nm7"
        Me.nm7.Size = New System.Drawing.Size(196, 28)
        Me.nm7.TabIndex = 1
        Me.nm7.Text = "Microsoft Teams"
        Me.nm7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st7
        '
        Me.st7.AutoSize = False
        Me.st7.BackGradientColor = System.Drawing.Color.FromArgb(60, 48, 18)
        Me.st7.BorderRadius = 10
        Me.st7.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st7.ForeColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.st7.Location = New System.Drawing.Point(246, 10)
        Me.st7.Name = "st7"
        Me.st7.Size = New System.Drawing.Size(82, 20)
        Me.st7.TabIndex = 2
        Me.st7.Text = "Suspended"
        Me.st7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cc7
        '
        Me.cc7.AutoSize = False
        Me.cc7.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cc7.BorderRadius = 8
        Me.cc7.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc7.ForeColor = System.Drawing.Color.White
        Me.cc7.Location = New System.Drawing.Point(348, 7)
        Me.cc7.Name = "cc7"
        Me.cc7.Size = New System.Drawing.Size(78, 30)
        Me.cc7.TabIndex = 3
        Me.cc7.Text = "0.0%"
        Me.cc7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cm7
        '
        Me.cm7.AutoSize = False
        Me.cm7.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cm7.BorderRadius = 8
        Me.cm7.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm7.ForeColor = System.Drawing.Color.White
        Me.cm7.Location = New System.Drawing.Point(442, 7)
        Me.cm7.Name = "cm7"
        Me.cm7.Size = New System.Drawing.Size(92, 30)
        Me.cm7.TabIndex = 4
        Me.cm7.Text = "188 MB"
        Me.cm7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cd7
        '
        Me.cd7.AutoSize = False
        Me.cd7.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cd7.BorderRadius = 8
        Me.cd7.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd7.ForeColor = System.Drawing.Color.White
        Me.cd7.Location = New System.Drawing.Point(550, 7)
        Me.cd7.Name = "cd7"
        Me.cd7.Size = New System.Drawing.Size(78, 30)
        Me.cd7.TabIndex = 5
        Me.cd7.Text = "0.0 MB/s"
        Me.cd7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cn7
        '
        Me.cn7.AutoSize = False
        Me.cn7.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cn7.BorderRadius = 8
        Me.cn7.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn7.ForeColor = System.Drawing.Color.White
        Me.cn7.Location = New System.Drawing.Point(644, 7)
        Me.cn7.Name = "cn7"
        Me.cn7.Size = New System.Drawing.Size(100, 30)
        Me.cn7.TabIndex = 6
        Me.cn7.Text = "0 Mbps"
        Me.cn7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pr8
        '
        Me.pr8.Controls.Add(Me.av8)
        Me.pr8.Controls.Add(Me.nm8)
        Me.pr8.Controls.Add(Me.st8)
        Me.pr8.Controls.Add(Me.cc8)
        Me.pr8.Controls.Add(Me.cm8)
        Me.pr8.Controls.Add(Me.cd8)
        Me.pr8.Controls.Add(Me.cn8)
        Me.pr8.BorderColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.pr8.BorderRadius = 12
        Me.pr8.BorderThickness = 1
        Me.pr8.FillColor = System.Drawing.Color.FromArgb(18, 40, 58)
        Me.pr8.FillGradientColor = System.Drawing.Color.FromArgb(16, 32, 50)
        Me.pr8.GradientAngle = 30.0!
        Me.pr8.Location = New System.Drawing.Point(12, 502)
        Me.pr8.Name = "pr8"
        Me.pr8.Size = New System.Drawing.Size(780, 44)
        Me.pr8.TabIndex = 22
        '
        'av8
        '
        Me.av8.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av8.ForeColor = System.Drawing.Color.White
        Me.av8.Location = New System.Drawing.Point(8, 6)
        Me.av8.Name = "av8"
        Me.av8.PlaceholderColor = System.Drawing.Color.FromArgb(38, 48, 70)
        Me.av8.RingColor = System.Drawing.Color.FromArgb(132, 204, 22)
        Me.av8.RingColor2 = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.av8.RingThickness = 2
        Me.av8.Size = New System.Drawing.Size(32, 32)
        Me.av8.TabIndex = 0
        Me.av8.Text = "NJ"
        '
        'nm8
        '
        Me.nm8.AutoSize = False
        Me.nm8.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.nm8.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.nm8.Location = New System.Drawing.Point(52, 8)
        Me.nm8.Name = "nm8"
        Me.nm8.Size = New System.Drawing.Size(196, 28)
        Me.nm8.TabIndex = 1
        Me.nm8.Text = "Node.js server"
        Me.nm8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st8
        '
        Me.st8.AutoSize = False
        Me.st8.BackGradientColor = System.Drawing.Color.FromArgb(22, 48, 40)
        Me.st8.BorderRadius = 10
        Me.st8.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st8.ForeColor = System.Drawing.Color.FromArgb(120, 230, 160)
        Me.st8.Location = New System.Drawing.Point(246, 10)
        Me.st8.Name = "st8"
        Me.st8.Size = New System.Drawing.Size(82, 20)
        Me.st8.TabIndex = 2
        Me.st8.Text = "Running"
        Me.st8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cc8
        '
        Me.cc8.AutoSize = False
        Me.cc8.BackGradientColor = System.Drawing.Color.FromArgb(120, 100, 24)
        Me.cc8.BorderRadius = 8
        Me.cc8.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc8.ForeColor = System.Drawing.Color.White
        Me.cc8.Location = New System.Drawing.Point(348, 7)
        Me.cc8.Name = "cc8"
        Me.cc8.Size = New System.Drawing.Size(78, 30)
        Me.cc8.TabIndex = 3
        Me.cc8.Text = "31.5%"
        Me.cc8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cm8
        '
        Me.cm8.AutoSize = False
        Me.cm8.BackGradientColor = System.Drawing.Color.FromArgb(120, 100, 24)
        Me.cm8.BorderRadius = 8
        Me.cm8.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm8.ForeColor = System.Drawing.Color.White
        Me.cm8.Location = New System.Drawing.Point(442, 7)
        Me.cm8.Name = "cm8"
        Me.cm8.Size = New System.Drawing.Size(92, 30)
        Me.cm8.TabIndex = 4
        Me.cm8.Text = "540 MB"
        Me.cm8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cd8
        '
        Me.cd8.AutoSize = False
        Me.cd8.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cd8.BorderRadius = 8
        Me.cd8.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd8.ForeColor = System.Drawing.Color.White
        Me.cd8.Location = New System.Drawing.Point(550, 7)
        Me.cd8.Name = "cd8"
        Me.cd8.Size = New System.Drawing.Size(78, 30)
        Me.cd8.TabIndex = 5
        Me.cd8.Text = "0.0 MB/s"
        Me.cd8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cn8
        '
        Me.cn8.AutoSize = False
        Me.cn8.BackGradientColor = System.Drawing.Color.FromArgb(44, 70, 60)
        Me.cn8.BorderRadius = 8
        Me.cn8.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn8.ForeColor = System.Drawing.Color.White
        Me.cn8.Location = New System.Drawing.Point(644, 7)
        Me.cn8.Name = "cn8"
        Me.cn8.Size = New System.Drawing.Size(100, 30)
        Me.cn8.TabIndex = 6
        Me.cn8.Text = "2 Mbps"
        Me.cn8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cardNet
        '
        Me.cardNet.Controls.Add(Me.lblNetT)
        Me.cardNet.Controls.Add(Me.pNetUp)
        Me.cardNet.Controls.Add(Me.lblAd1)
        Me.cardNet.Controls.Add(Me.ngb0)
        Me.cardNet.Controls.Add(Me.ngb1)
        Me.cardNet.Controls.Add(Me.ngb2)
        Me.cardNet.Controls.Add(Me.ngb3)
        Me.cardNet.Controls.Add(Me.ngb4)
        Me.cardNet.Controls.Add(Me.ngb5)
        Me.cardNet.Controls.Add(Me.ngb6)
        Me.cardNet.Controls.Add(Me.ngb7)
        Me.cardNet.Controls.Add(Me.ngb8)
        Me.cardNet.Controls.Add(Me.ngb9)
        Me.cardNet.Controls.Add(Me.ngb10)
        Me.cardNet.Controls.Add(Me.ngb11)
        Me.cardNet.Controls.Add(Me.ngb12)
        Me.cardNet.Controls.Add(Me.ngb13)
        Me.cardNet.Controls.Add(Me.ngb14)
        Me.cardNet.Controls.Add(Me.ngb15)
        Me.cardNet.Controls.Add(Me.ngb16)
        Me.cardNet.Controls.Add(Me.ngb17)
        Me.cardNet.Controls.Add(Me.ngb18)
        Me.cardNet.Controls.Add(Me.ngb19)
        Me.cardNet.Controls.Add(Me.ngb20)
        Me.cardNet.Controls.Add(Me.ngb21)
        Me.cardNet.Controls.Add(Me.ngb22)
        Me.cardNet.Controls.Add(Me.ngb23)
        Me.cardNet.Controls.Add(Me.ngb24)
        Me.cardNet.Controls.Add(Me.ngb25)
        Me.cardNet.Controls.Add(Me.lblNetGr)
        Me.cardNet.Controls.Add(Me.lblDlT)
        Me.cardNet.Controls.Add(Me.lblDlV)
        Me.cardNet.Controls.Add(Me.pbDl)
        Me.cardNet.BorderColor = System.Drawing.Color.FromArgb(40, 48, 64)
        Me.cardNet.BorderRadius = 16
        Me.cardNet.BorderThickness = 1
        Me.cardNet.FillColor = System.Drawing.Color.FromArgb(21, 26, 36)
        Me.cardNet.Location = New System.Drawing.Point(1038, 174)
        Me.cardNet.Name = "cardNet"
        Me.cardNet.Size = New System.Drawing.Size(300, 282)
        Me.cardNet.TabIndex = 6
        '
        'lblNetT
        '
        Me.lblNetT.AutoSize = False
        Me.lblNetT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblNetT.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.lblNetT.Location = New System.Drawing.Point(20, 12)
        Me.lblNetT.Name = "lblNetT"
        Me.lblNetT.Size = New System.Drawing.Size(200, 26)
        Me.lblNetT.TabIndex = 0
        Me.lblNetT.Text = "Network"
        Me.lblNetT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pNetUp
        '
        Me.pNetUp.AutoSize = False
        Me.pNetUp.BackGradientColor = System.Drawing.Color.FromArgb(16, 40, 32)
        Me.pNetUp.BorderRadius = 11
        Me.pNetUp.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pNetUp.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.pNetUp.Location = New System.Drawing.Point(150, 42)
        Me.pNetUp.Name = "pNetUp"
        Me.pNetUp.Size = New System.Drawing.Size(106, 22)
        Me.pNetUp.TabIndex = 1
        Me.pNetUp.Text = "Connected"
        Me.pNetUp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblAd1
        '
        Me.lblAd1.AutoSize = False
        Me.lblAd1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblAd1.ForeColor = System.Drawing.Color.FromArgb(136, 148, 170)
        Me.lblAd1.Location = New System.Drawing.Point(20, 78)
        Me.lblAd1.Name = "lblAd1"
        Me.lblAd1.Size = New System.Drawing.Size(200, 18)
        Me.lblAd1.TabIndex = 2
        Me.lblAd1.Text = "Wi-Fi  -  Home-5G"
        Me.lblAd1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ngb0
        '
        Me.ngb0.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb0.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb0.BorderRadius = 3
        Me.ngb0.Location = New System.Drawing.Point(20, 160)
        Me.ngb0.Maximum = 100
        Me.ngb0.Minimum = 0
        Me.ngb0.Name = "ngb0"
        Me.ngb0.Size = New System.Drawing.Size(7, 70)
        Me.ngb0.TabIndex = 3
        Me.ngb0.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb0.Value = 28.0!
        '
        'ngb1
        '
        Me.ngb1.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb1.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb1.BorderRadius = 3
        Me.ngb1.Location = New System.Drawing.Point(30, 160)
        Me.ngb1.Maximum = 100
        Me.ngb1.Minimum = 0
        Me.ngb1.Name = "ngb1"
        Me.ngb1.Size = New System.Drawing.Size(7, 70)
        Me.ngb1.TabIndex = 4
        Me.ngb1.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb1.Value = 35.0!
        '
        'ngb2
        '
        Me.ngb2.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb2.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb2.BorderRadius = 3
        Me.ngb2.Location = New System.Drawing.Point(40, 160)
        Me.ngb2.Maximum = 100
        Me.ngb2.Minimum = 0
        Me.ngb2.Name = "ngb2"
        Me.ngb2.Size = New System.Drawing.Size(7, 70)
        Me.ngb2.TabIndex = 5
        Me.ngb2.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb2.Value = 35.0!
        '
        'ngb3
        '
        Me.ngb3.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb3.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb3.BorderRadius = 3
        Me.ngb3.Location = New System.Drawing.Point(50, 160)
        Me.ngb3.Maximum = 100
        Me.ngb3.Minimum = 0
        Me.ngb3.Name = "ngb3"
        Me.ngb3.Size = New System.Drawing.Size(7, 70)
        Me.ngb3.TabIndex = 6
        Me.ngb3.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb3.Value = 29.0!
        '
        'ngb4
        '
        Me.ngb4.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb4.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb4.BorderRadius = 3
        Me.ngb4.Location = New System.Drawing.Point(60, 160)
        Me.ngb4.Maximum = 100
        Me.ngb4.Minimum = 0
        Me.ngb4.Name = "ngb4"
        Me.ngb4.Size = New System.Drawing.Size(7, 70)
        Me.ngb4.TabIndex = 7
        Me.ngb4.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb4.Value = 25.0!
        '
        'ngb5
        '
        Me.ngb5.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb5.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb5.BorderRadius = 3
        Me.ngb5.Location = New System.Drawing.Point(70, 160)
        Me.ngb5.Maximum = 100
        Me.ngb5.Minimum = 0
        Me.ngb5.Name = "ngb5"
        Me.ngb5.Size = New System.Drawing.Size(7, 70)
        Me.ngb5.TabIndex = 8
        Me.ngb5.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb5.Value = 27.0!
        '
        'ngb6
        '
        Me.ngb6.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb6.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb6.BorderRadius = 3
        Me.ngb6.Location = New System.Drawing.Point(80, 160)
        Me.ngb6.Maximum = 100
        Me.ngb6.Minimum = 0
        Me.ngb6.Name = "ngb6"
        Me.ngb6.Size = New System.Drawing.Size(7, 70)
        Me.ngb6.TabIndex = 9
        Me.ngb6.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb6.Value = 31.0!
        '
        'ngb7
        '
        Me.ngb7.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb7.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb7.BorderRadius = 3
        Me.ngb7.Location = New System.Drawing.Point(90, 160)
        Me.ngb7.Maximum = 100
        Me.ngb7.Minimum = 0
        Me.ngb7.Name = "ngb7"
        Me.ngb7.Size = New System.Drawing.Size(7, 70)
        Me.ngb7.TabIndex = 10
        Me.ngb7.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb7.Value = 32.0!
        '
        'ngb8
        '
        Me.ngb8.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb8.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb8.BorderRadius = 3
        Me.ngb8.Location = New System.Drawing.Point(100, 160)
        Me.ngb8.Maximum = 100
        Me.ngb8.Minimum = 0
        Me.ngb8.Name = "ngb8"
        Me.ngb8.Size = New System.Drawing.Size(7, 70)
        Me.ngb8.TabIndex = 11
        Me.ngb8.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb8.Value = 26.0!
        '
        'ngb9
        '
        Me.ngb9.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb9.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb9.BorderRadius = 3
        Me.ngb9.Location = New System.Drawing.Point(110, 160)
        Me.ngb9.Maximum = 100
        Me.ngb9.Minimum = 0
        Me.ngb9.Name = "ngb9"
        Me.ngb9.Size = New System.Drawing.Size(7, 70)
        Me.ngb9.TabIndex = 12
        Me.ngb9.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb9.Value = 13.0!
        '
        'ngb10
        '
        Me.ngb10.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb10.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb10.BorderRadius = 3
        Me.ngb10.Location = New System.Drawing.Point(120, 160)
        Me.ngb10.Maximum = 100
        Me.ngb10.Minimum = 0
        Me.ngb10.Name = "ngb10"
        Me.ngb10.Size = New System.Drawing.Size(7, 70)
        Me.ngb10.TabIndex = 13
        Me.ngb10.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb10.Value = 6.0!
        '
        'ngb11
        '
        Me.ngb11.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb11.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb11.BorderRadius = 3
        Me.ngb11.Location = New System.Drawing.Point(130, 160)
        Me.ngb11.Maximum = 100
        Me.ngb11.Minimum = 0
        Me.ngb11.Name = "ngb11"
        Me.ngb11.Size = New System.Drawing.Size(7, 70)
        Me.ngb11.TabIndex = 14
        Me.ngb11.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb11.Value = 6.0!
        '
        'ngb12
        '
        Me.ngb12.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb12.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb12.BorderRadius = 3
        Me.ngb12.Location = New System.Drawing.Point(140, 160)
        Me.ngb12.Maximum = 100
        Me.ngb12.Minimum = 0
        Me.ngb12.Name = "ngb12"
        Me.ngb12.Size = New System.Drawing.Size(7, 70)
        Me.ngb12.TabIndex = 15
        Me.ngb12.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb12.Value = 6.0!
        '
        'ngb13
        '
        Me.ngb13.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb13.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb13.BorderRadius = 3
        Me.ngb13.Location = New System.Drawing.Point(150, 160)
        Me.ngb13.Maximum = 100
        Me.ngb13.Minimum = 0
        Me.ngb13.Name = "ngb13"
        Me.ngb13.Size = New System.Drawing.Size(7, 70)
        Me.ngb13.TabIndex = 16
        Me.ngb13.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb13.Value = 10.0!
        '
        'ngb14
        '
        Me.ngb14.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb14.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb14.BorderRadius = 3
        Me.ngb14.Location = New System.Drawing.Point(160, 160)
        Me.ngb14.Maximum = 100
        Me.ngb14.Minimum = 0
        Me.ngb14.Name = "ngb14"
        Me.ngb14.Size = New System.Drawing.Size(7, 70)
        Me.ngb14.TabIndex = 17
        Me.ngb14.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb14.Value = 22.0!
        '
        'ngb15
        '
        Me.ngb15.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb15.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb15.BorderRadius = 3
        Me.ngb15.Location = New System.Drawing.Point(170, 160)
        Me.ngb15.Maximum = 100
        Me.ngb15.Minimum = 0
        Me.ngb15.Name = "ngb15"
        Me.ngb15.Size = New System.Drawing.Size(7, 70)
        Me.ngb15.TabIndex = 18
        Me.ngb15.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb15.Value = 28.0!
        '
        'ngb16
        '
        Me.ngb16.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb16.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb16.BorderRadius = 3
        Me.ngb16.Location = New System.Drawing.Point(180, 160)
        Me.ngb16.Maximum = 100
        Me.ngb16.Minimum = 0
        Me.ngb16.Name = "ngb16"
        Me.ngb16.Size = New System.Drawing.Size(7, 70)
        Me.ngb16.TabIndex = 19
        Me.ngb16.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb16.Value = 27.0!
        '
        'ngb17
        '
        Me.ngb17.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb17.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb17.BorderRadius = 3
        Me.ngb17.Location = New System.Drawing.Point(190, 160)
        Me.ngb17.Maximum = 100
        Me.ngb17.Minimum = 0
        Me.ngb17.Name = "ngb17"
        Me.ngb17.Size = New System.Drawing.Size(7, 70)
        Me.ngb17.TabIndex = 20
        Me.ngb17.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb17.Value = 24.0!
        '
        'ngb18
        '
        Me.ngb18.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb18.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb18.BorderRadius = 3
        Me.ngb18.Location = New System.Drawing.Point(200, 160)
        Me.ngb18.Maximum = 100
        Me.ngb18.Minimum = 0
        Me.ngb18.Name = "ngb18"
        Me.ngb18.Size = New System.Drawing.Size(7, 70)
        Me.ngb18.TabIndex = 21
        Me.ngb18.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb18.Value = 25.0!
        '
        'ngb19
        '
        Me.ngb19.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb19.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb19.BorderRadius = 3
        Me.ngb19.Location = New System.Drawing.Point(210, 160)
        Me.ngb19.Maximum = 100
        Me.ngb19.Minimum = 0
        Me.ngb19.Name = "ngb19"
        Me.ngb19.Size = New System.Drawing.Size(7, 70)
        Me.ngb19.TabIndex = 22
        Me.ngb19.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb19.Value = 30.0!
        '
        'ngb20
        '
        Me.ngb20.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb20.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb20.BorderRadius = 3
        Me.ngb20.Location = New System.Drawing.Point(220, 160)
        Me.ngb20.Maximum = 100
        Me.ngb20.Minimum = 0
        Me.ngb20.Name = "ngb20"
        Me.ngb20.Size = New System.Drawing.Size(7, 70)
        Me.ngb20.TabIndex = 23
        Me.ngb20.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb20.Value = 37.0!
        '
        'ngb21
        '
        Me.ngb21.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb21.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb21.BorderRadius = 3
        Me.ngb21.Location = New System.Drawing.Point(230, 160)
        Me.ngb21.Maximum = 100
        Me.ngb21.Minimum = 0
        Me.ngb21.Name = "ngb21"
        Me.ngb21.Size = New System.Drawing.Size(7, 70)
        Me.ngb21.TabIndex = 24
        Me.ngb21.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb21.Value = 39.0!
        '
        'ngb22
        '
        Me.ngb22.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb22.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb22.BorderRadius = 3
        Me.ngb22.Location = New System.Drawing.Point(240, 160)
        Me.ngb22.Maximum = 100
        Me.ngb22.Minimum = 0
        Me.ngb22.Name = "ngb22"
        Me.ngb22.Size = New System.Drawing.Size(7, 70)
        Me.ngb22.TabIndex = 25
        Me.ngb22.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb22.Value = 32.0!
        '
        'ngb23
        '
        Me.ngb23.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb23.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb23.BorderRadius = 3
        Me.ngb23.Location = New System.Drawing.Point(250, 160)
        Me.ngb23.Maximum = 100
        Me.ngb23.Minimum = 0
        Me.ngb23.Name = "ngb23"
        Me.ngb23.Size = New System.Drawing.Size(7, 70)
        Me.ngb23.TabIndex = 26
        Me.ngb23.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb23.Value = 18.0!
        '
        'ngb24
        '
        Me.ngb24.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb24.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb24.BorderRadius = 3
        Me.ngb24.Location = New System.Drawing.Point(260, 160)
        Me.ngb24.Maximum = 100
        Me.ngb24.Minimum = 0
        Me.ngb24.Name = "ngb24"
        Me.ngb24.Size = New System.Drawing.Size(7, 70)
        Me.ngb24.TabIndex = 27
        Me.ngb24.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb24.Value = 6.0!
        '
        'ngb25
        '
        Me.ngb25.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.ngb25.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ngb25.BorderRadius = 3
        Me.ngb25.Location = New System.Drawing.Point(270, 160)
        Me.ngb25.Maximum = 100
        Me.ngb25.Minimum = 0
        Me.ngb25.Name = "ngb25"
        Me.ngb25.Size = New System.Drawing.Size(7, 70)
        Me.ngb25.TabIndex = 28
        Me.ngb25.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.ngb25.Value = 6.0!
        '
        'lblNetGr
        '
        Me.lblNetGr.AutoSize = False
        Me.lblNetGr.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblNetGr.ForeColor = System.Drawing.Color.FromArgb(136, 148, 170)
        Me.lblNetGr.Location = New System.Drawing.Point(20, 236)
        Me.lblNetGr.Name = "lblNetGr"
        Me.lblNetGr.Size = New System.Drawing.Size(260, 18)
        Me.lblNetGr.TabIndex = 29
        Me.lblNetGr.Text = "Throughput over 60 seconds"
        Me.lblNetGr.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblDlT
        '
        Me.lblDlT.AutoSize = False
        Me.lblDlT.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblDlT.ForeColor = System.Drawing.Color.FromArgb(136, 148, 170)
        Me.lblDlT.Location = New System.Drawing.Point(20, 258)
        Me.lblDlT.Name = "lblDlT"
        Me.lblDlT.Size = New System.Drawing.Size(130, 18)
        Me.lblDlT.TabIndex = 30
        Me.lblDlT.Text = "Download"
        Me.lblDlT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblDlV
        '
        Me.lblDlV.AutoSize = False
        Me.lblDlV.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblDlV.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.lblDlV.Location = New System.Drawing.Point(150, 258)
        Me.lblDlV.Name = "lblDlV"
        Me.lblDlV.Size = New System.Drawing.Size(130, 18)
        Me.lblDlV.TabIndex = 31
        Me.lblDlV.Text = "142 Mbps"
        Me.lblDlV.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pbDl
        '
        Me.pbDl.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.pbDl.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.pbDl.BorderRadius = 4
        Me.pbDl.Location = New System.Drawing.Point(20, 278)
        Me.pbDl.Name = "pbDl"
        Me.pbDl.Size = New System.Drawing.Size(260, 8)
        Me.pbDl.TabIndex = 32
        Me.pbDl.TrackColor = System.Drawing.Color.FromArgb(36, 42, 58)
        Me.pbDl.Value = 71.0!
        '
        'cardAlert
        '
        Me.cardAlert.Controls.Add(Me.lblAlertT)
        Me.cardAlert.Controls.Add(Me.pAlertN)
        Me.cardAlert.Controls.Add(Me.al0)
        Me.cardAlert.Controls.Add(Me.al1)
        Me.cardAlert.Controls.Add(Me.al2)
        Me.cardAlert.BorderColor = System.Drawing.Color.FromArgb(40, 48, 64)
        Me.cardAlert.BorderRadius = 16
        Me.cardAlert.BorderThickness = 1
        Me.cardAlert.FillColor = System.Drawing.Color.FromArgb(21, 26, 36)
        Me.cardAlert.Location = New System.Drawing.Point(1038, 468)
        Me.cardAlert.Name = "cardAlert"
        Me.cardAlert.Size = New System.Drawing.Size(300, 280)
        Me.cardAlert.TabIndex = 7
        '
        'lblAlertT
        '
        Me.lblAlertT.AutoSize = False
        Me.lblAlertT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblAlertT.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.lblAlertT.Location = New System.Drawing.Point(20, 12)
        Me.lblAlertT.Name = "lblAlertT"
        Me.lblAlertT.Size = New System.Drawing.Size(200, 26)
        Me.lblAlertT.TabIndex = 0
        Me.lblAlertT.Text = "Alerts"
        Me.lblAlertT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pAlertN
        '
        Me.pAlertN.AutoSize = False
        Me.pAlertN.BackGradientColor = System.Drawing.Color.FromArgb(60, 48, 16)
        Me.pAlertN.BorderRadius = 11
        Me.pAlertN.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pAlertN.ForeColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.pAlertN.Location = New System.Drawing.Point(234, 15)
        Me.pAlertN.Name = "pAlertN"
        Me.pAlertN.Size = New System.Drawing.Size(48, 22)
        Me.pAlertN.TabIndex = 1
        Me.pAlertN.Text = "3"
        Me.pAlertN.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'al0
        '
        Me.al0.Controls.Add(Me.dotA0)
        Me.al0.Controls.Add(Me.alT0)
        Me.al0.Controls.Add(Me.alTs0)
        Me.al0.BorderColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.al0.BorderRadius = 12
        Me.al0.BorderThickness = 1
        Me.al0.FillColor = System.Drawing.Color.FromArgb(60, 48, 16)
        Me.al0.Location = New System.Drawing.Point(16, 48)
        Me.al0.Name = "al0"
        Me.al0.Size = New System.Drawing.Size(268, 64)
        Me.al0.TabIndex = 2
        '
        'dotA0
        '
        Me.dotA0.Location = New System.Drawing.Point(10, 10)
        Me.dotA0.Name = "dotA0"
        Me.dotA0.PlaceholderColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.dotA0.RingThickness = 0
        Me.dotA0.Size = New System.Drawing.Size(10, 10)
        Me.dotA0.TabIndex = 0
        '
        'alT0
        '
        Me.alT0.AutoSize = False
        Me.alT0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.alT0.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.alT0.Location = New System.Drawing.Point(30, 8)
        Me.alT0.Name = "alT0"
        Me.alT0.Size = New System.Drawing.Size(222, 32)
        Me.alT0.TabIndex = 1
        Me.alT0.Text = "Disk space low on D:"
        Me.alT0.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.alT0.WordWrap = True
        '
        'alTs0
        '
        Me.alTs0.AutoSize = False
        Me.alTs0.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.alTs0.ForeColor = System.Drawing.Color.FromArgb(136, 148, 170)
        Me.alTs0.Location = New System.Drawing.Point(30, 40)
        Me.alTs0.Name = "alTs0"
        Me.alTs0.Size = New System.Drawing.Size(200, 18)
        Me.alTs0.TabIndex = 2
        Me.alTs0.Text = "12 min ago"
        Me.alTs0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'al1
        '
        Me.al1.Controls.Add(Me.dotA1)
        Me.al1.Controls.Add(Me.alT1)
        Me.al1.Controls.Add(Me.alTs1)
        Me.al1.BorderColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.al1.BorderRadius = 12
        Me.al1.BorderThickness = 1
        Me.al1.FillColor = System.Drawing.Color.FromArgb(16, 32, 48)
        Me.al1.Location = New System.Drawing.Point(16, 122)
        Me.al1.Name = "al1"
        Me.al1.Size = New System.Drawing.Size(268, 64)
        Me.al1.TabIndex = 3
        '
        'dotA1
        '
        Me.dotA1.Location = New System.Drawing.Point(10, 10)
        Me.dotA1.Name = "dotA1"
        Me.dotA1.PlaceholderColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.dotA1.RingThickness = 0
        Me.dotA1.Size = New System.Drawing.Size(10, 10)
        Me.dotA1.TabIndex = 0
        '
        'alT1
        '
        Me.alT1.AutoSize = False
        Me.alT1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.alT1.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.alT1.Location = New System.Drawing.Point(30, 8)
        Me.alT1.Name = "alT1"
        Me.alT1.Size = New System.Drawing.Size(222, 32)
        Me.alT1.TabIndex = 1
        Me.alT1.Text = "Windows Update ready"
        Me.alT1.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.alT1.WordWrap = True
        '
        'alTs1
        '
        Me.alTs1.AutoSize = False
        Me.alTs1.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.alTs1.ForeColor = System.Drawing.Color.FromArgb(136, 148, 170)
        Me.alTs1.Location = New System.Drawing.Point(30, 40)
        Me.alTs1.Name = "alTs1"
        Me.alTs1.Size = New System.Drawing.Size(200, 18)
        Me.alTs1.TabIndex = 2
        Me.alTs1.Text = "1 hour ago"
        Me.alTs1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'al2
        '
        Me.al2.Controls.Add(Me.dotA2)
        Me.al2.Controls.Add(Me.alT2)
        Me.al2.Controls.Add(Me.alTs2)
        Me.al2.BorderColor = System.Drawing.Color.FromArgb(248, 113, 113)
        Me.al2.BorderRadius = 12
        Me.al2.BorderThickness = 1
        Me.al2.FillColor = System.Drawing.Color.FromArgb(58, 24, 28)
        Me.al2.Location = New System.Drawing.Point(16, 196)
        Me.al2.Name = "al2"
        Me.al2.Size = New System.Drawing.Size(268, 64)
        Me.al2.TabIndex = 4
        '
        'dotA2
        '
        Me.dotA2.Location = New System.Drawing.Point(10, 10)
        Me.dotA2.Name = "dotA2"
        Me.dotA2.PlaceholderColor = System.Drawing.Color.FromArgb(248, 113, 113)
        Me.dotA2.RingThickness = 0
        Me.dotA2.Size = New System.Drawing.Size(10, 10)
        Me.dotA2.TabIndex = 0
        '
        'alT2
        '
        Me.alT2.AutoSize = False
        Me.alT2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.alT2.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.alT2.Location = New System.Drawing.Point(30, 8)
        Me.alT2.Name = "alT2"
        Me.alT2.Size = New System.Drawing.Size(222, 32)
        Me.alT2.TabIndex = 1
        Me.alT2.Text = "Unusual login attempt blocked"
        Me.alT2.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.alT2.WordWrap = True
        '
        'alTs2
        '
        Me.alTs2.AutoSize = False
        Me.alTs2.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.alTs2.ForeColor = System.Drawing.Color.FromArgb(136, 148, 170)
        Me.alTs2.Location = New System.Drawing.Point(30, 40)
        Me.alTs2.Name = "alTs2"
        Me.alTs2.Size = New System.Drawing.Size(200, 18)
        Me.alTs2.TabIndex = 2
        Me.alTs2.Text = "3 hours ago"
        Me.alTs2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cardQuick
        '
        Me.cardQuick.Controls.Add(Me.lblQT)
        Me.cardQuick.Controls.Add(Me.btnScan)
        Me.cardQuick.Controls.Add(Me.btnClearCache)
        Me.cardQuick.BorderColor = System.Drawing.Color.FromArgb(40, 48, 64)
        Me.cardQuick.BorderRadius = 16
        Me.cardQuick.BorderThickness = 1
        Me.cardQuick.FillColor = System.Drawing.Color.FromArgb(21, 26, 36)
        Me.cardQuick.Location = New System.Drawing.Point(1038, 760)
        Me.cardQuick.Name = "cardQuick"
        Me.cardQuick.Size = New System.Drawing.Size(300, 86)
        Me.cardQuick.TabIndex = 8
        '
        'lblQT
        '
        Me.lblQT.AutoSize = False
        Me.lblQT.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblQT.ForeColor = System.Drawing.Color.FromArgb(226, 234, 246)
        Me.lblQT.Location = New System.Drawing.Point(16, 10)
        Me.lblQT.Name = "lblQT"
        Me.lblQT.Size = New System.Drawing.Size(200, 20)
        Me.lblQT.TabIndex = 0
        Me.lblQT.Text = "Quick actions"
        Me.lblQT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnScan
        '
        Me.btnScan.BorderRadius = 10
        Me.btnScan.FillColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.btnScan.FillColor2 = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.btnScan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnScan.ForeColor = System.Drawing.Color.White
        Me.btnScan.HoverColor = System.Drawing.Color.FromArgb(96, 210, 255)
        Me.btnScan.HoverColor2 = System.Drawing.Color.FromArgb(129, 140, 248)
        Me.btnScan.Location = New System.Drawing.Point(16, 38)
        Me.btnScan.Name = "btnScan"
        Me.btnScan.PressedColor = System.Drawing.Color.FromArgb(30, 140, 200)
        Me.btnScan.PressedColor2 = System.Drawing.Color.FromArgb(70, 70, 200)
        Me.btnScan.Size = New System.Drawing.Size(130, 36)
        Me.btnScan.TabIndex = 1
        Me.btnScan.Text = "Run scan"
        '
        'btnClearCache
        '
        Me.btnClearCache.BorderRadius = 10
        Me.btnClearCache.FillColor = System.Drawing.Color.FromArgb(34, 42, 58)
        Me.btnClearCache.FillColor2 = System.Drawing.Color.FromArgb(26, 32, 46)
        Me.btnClearCache.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnClearCache.ForeColor = System.Drawing.Color.White
        Me.btnClearCache.HoverColor = System.Drawing.Color.FromArgb(50, 60, 80)
        Me.btnClearCache.HoverColor2 = System.Drawing.Color.FromArgb(38, 46, 64)
        Me.btnClearCache.Location = New System.Drawing.Point(154, 38)
        Me.btnClearCache.Name = "btnClearCache"
        Me.btnClearCache.PressedColor = System.Drawing.Color.FromArgb(22, 28, 40)
        Me.btnClearCache.PressedColor2 = System.Drawing.Color.FromArgb(18, 22, 32)
        Me.btnClearCache.Size = New System.Drawing.Size(130, 36)
        Me.btnClearCache.TabIndex = 2
        Me.btnClearCache.Text = "Clear cache"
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
        'FormSysDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(13, 17, 23)
        Me.ClientSize = New System.Drawing.Size(1560, 920)
        Me.Controls.Add(Me.bg)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormSysDashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "System Dashboard"
        Me.bg.ResumeLayout(False)
        Me.header.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.rail.ResumeLayout(False)
        Me.sysInfo.ResumeLayout(False)
        Me.res0.ResumeLayout(False)
        Me.res1.ResumeLayout(False)
        Me.res2.ResumeLayout(False)
        Me.res3.ResumeLayout(False)
        Me.cardProc.ResumeLayout(False)
        Me.pr0.ResumeLayout(False)
        Me.pr1.ResumeLayout(False)
        Me.pr2.ResumeLayout(False)
        Me.pr3.ResumeLayout(False)
        Me.pr4.ResumeLayout(False)
        Me.pr5.ResumeLayout(False)
        Me.pr6.ResumeLayout(False)
        Me.pr7.ResumeLayout(False)
        Me.pr8.ResumeLayout(False)
        Me.cardNet.ResumeLayout(False)
        Me.cardAlert.ResumeLayout(False)
        Me.al0.ResumeLayout(False)
        Me.al1.ResumeLayout(False)
        Me.al2.ResumeLayout(False)
        Me.cardQuick.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents bg As monstermcGuiDll.MGradientPanel
    Friend WithEvents header As monstermcGuiDll.MPanel
    Friend WithEvents avBrand As monstermcGuiDll.MCircleButton
    Friend WithEvents lblBrand As monstermcGuiDll.MLabel
    Friend WithEvents lblBrandSub As monstermcGuiDll.MLabel
    Friend WithEvents txtSearch As monstermcGuiDll.MTextBox
    Friend WithEvents pLive As monstermcGuiDll.MLabel
    Friend WithEvents tbAlert As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblAlertSw As monstermcGuiDll.MLabel
    Friend WithEvents ctlBox As monstermcGuiDll.MControlBox
    Friend WithEvents pnlRoot As monstermcGuiDll.MContainer
    Friend WithEvents rail As monstermcGuiDll.MPanel
    Friend WithEvents nav0 As monstermcGuiDll.MGradientButton
    Friend WithEvents nav1 As monstermcGuiDll.MGradientButton
    Friend WithEvents nav2 As monstermcGuiDll.MGradientButton
    Friend WithEvents nav3 As monstermcGuiDll.MGradientButton
    Friend WithEvents nav4 As monstermcGuiDll.MGradientButton
    Friend WithEvents nav5 As monstermcGuiDll.MGradientButton
    Friend WithEvents nav6 As monstermcGuiDll.MGradientButton
    Friend WithEvents nav7 As monstermcGuiDll.MGradientButton
    Friend WithEvents sysInfo As monstermcGuiDll.MPanel
    Friend WithEvents lblSi0 As monstermcGuiDll.MLabel
    Friend WithEvents lblSi1 As monstermcGuiDll.MLabel
    Friend WithEvents lblSi2 As monstermcGuiDll.MLabel
    Friend WithEvents btnReboot As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents res0 As monstermcGuiDll.MPanel
    Friend WithEvents gaRes0 As monstermcGuiDll.MRadialGauge
    Friend WithEvents lblResT0 As monstermcGuiDll.MLabel
    Friend WithEvents lblResV0 As monstermcGuiDll.MLabel
    Friend WithEvents lblResS0 As monstermcGuiDll.MLabel
    Friend WithEvents res1 As monstermcGuiDll.MPanel
    Friend WithEvents gaRes1 As monstermcGuiDll.MRadialGauge
    Friend WithEvents lblResT1 As monstermcGuiDll.MLabel
    Friend WithEvents lblResV1 As monstermcGuiDll.MLabel
    Friend WithEvents lblResS1 As monstermcGuiDll.MLabel
    Friend WithEvents res2 As monstermcGuiDll.MPanel
    Friend WithEvents gaRes2 As monstermcGuiDll.MRadialGauge
    Friend WithEvents lblResT2 As monstermcGuiDll.MLabel
    Friend WithEvents lblResV2 As monstermcGuiDll.MLabel
    Friend WithEvents lblResS2 As monstermcGuiDll.MLabel
    Friend WithEvents res3 As monstermcGuiDll.MPanel
    Friend WithEvents gaRes3 As monstermcGuiDll.MRadialGauge
    Friend WithEvents lblResT3 As monstermcGuiDll.MLabel
    Friend WithEvents lblResV3 As monstermcGuiDll.MLabel
    Friend WithEvents lblResS3 As monstermcGuiDll.MLabel
    Friend WithEvents cardProc As monstermcGuiDll.MPanel
    Friend WithEvents lblProcT As monstermcGuiDll.MLabel
    Friend WithEvents btnRunTask As monstermcGuiDll.MGradientButton
    Friend WithEvents btnEndTask As monstermcGuiDll.MGradientButton
    Friend WithEvents sepProc As monstermcGuiDll.MHSeparator
    Friend WithEvents hl0 As monstermcGuiDll.MLabel
    Friend WithEvents hl1 As monstermcGuiDll.MLabel
    Friend WithEvents hp2 As monstermcGuiDll.MLabel
    Friend WithEvents hl2 As monstermcGuiDll.MLabel
    Friend WithEvents hp3 As monstermcGuiDll.MLabel
    Friend WithEvents hl3 As monstermcGuiDll.MLabel
    Friend WithEvents hp4 As monstermcGuiDll.MLabel
    Friend WithEvents hl4 As monstermcGuiDll.MLabel
    Friend WithEvents hp5 As monstermcGuiDll.MLabel
    Friend WithEvents hl5 As monstermcGuiDll.MLabel
    Friend WithEvents pr0 As monstermcGuiDll.MPanel
    Friend WithEvents av0 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm0 As monstermcGuiDll.MLabel
    Friend WithEvents st0 As monstermcGuiDll.MLabel
    Friend WithEvents cc0 As monstermcGuiDll.MLabel
    Friend WithEvents cm0 As monstermcGuiDll.MLabel
    Friend WithEvents cd0 As monstermcGuiDll.MLabel
    Friend WithEvents cn0 As monstermcGuiDll.MLabel
    Friend WithEvents pr1 As monstermcGuiDll.MPanel
    Friend WithEvents av1 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm1 As monstermcGuiDll.MLabel
    Friend WithEvents st1 As monstermcGuiDll.MLabel
    Friend WithEvents cc1 As monstermcGuiDll.MLabel
    Friend WithEvents cm1 As monstermcGuiDll.MLabel
    Friend WithEvents cd1 As monstermcGuiDll.MLabel
    Friend WithEvents cn1 As monstermcGuiDll.MLabel
    Friend WithEvents pr2 As monstermcGuiDll.MPanel
    Friend WithEvents av2 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm2 As monstermcGuiDll.MLabel
    Friend WithEvents st2 As monstermcGuiDll.MLabel
    Friend WithEvents cc2 As monstermcGuiDll.MLabel
    Friend WithEvents cm2 As monstermcGuiDll.MLabel
    Friend WithEvents cd2 As monstermcGuiDll.MLabel
    Friend WithEvents cn2 As monstermcGuiDll.MLabel
    Friend WithEvents pr3 As monstermcGuiDll.MPanel
    Friend WithEvents av3 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm3 As monstermcGuiDll.MLabel
    Friend WithEvents st3 As monstermcGuiDll.MLabel
    Friend WithEvents cc3 As monstermcGuiDll.MLabel
    Friend WithEvents cm3 As monstermcGuiDll.MLabel
    Friend WithEvents cd3 As monstermcGuiDll.MLabel
    Friend WithEvents cn3 As monstermcGuiDll.MLabel
    Friend WithEvents pr4 As monstermcGuiDll.MPanel
    Friend WithEvents av4 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm4 As monstermcGuiDll.MLabel
    Friend WithEvents st4 As monstermcGuiDll.MLabel
    Friend WithEvents cc4 As monstermcGuiDll.MLabel
    Friend WithEvents cm4 As monstermcGuiDll.MLabel
    Friend WithEvents cd4 As monstermcGuiDll.MLabel
    Friend WithEvents cn4 As monstermcGuiDll.MLabel
    Friend WithEvents pr5 As monstermcGuiDll.MPanel
    Friend WithEvents av5 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm5 As monstermcGuiDll.MLabel
    Friend WithEvents st5 As monstermcGuiDll.MLabel
    Friend WithEvents cc5 As monstermcGuiDll.MLabel
    Friend WithEvents cm5 As monstermcGuiDll.MLabel
    Friend WithEvents cd5 As monstermcGuiDll.MLabel
    Friend WithEvents cn5 As monstermcGuiDll.MLabel
    Friend WithEvents pr6 As monstermcGuiDll.MPanel
    Friend WithEvents av6 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm6 As monstermcGuiDll.MLabel
    Friend WithEvents st6 As monstermcGuiDll.MLabel
    Friend WithEvents cc6 As monstermcGuiDll.MLabel
    Friend WithEvents cm6 As monstermcGuiDll.MLabel
    Friend WithEvents cd6 As monstermcGuiDll.MLabel
    Friend WithEvents cn6 As monstermcGuiDll.MLabel
    Friend WithEvents pr7 As monstermcGuiDll.MPanel
    Friend WithEvents av7 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm7 As monstermcGuiDll.MLabel
    Friend WithEvents st7 As monstermcGuiDll.MLabel
    Friend WithEvents cc7 As monstermcGuiDll.MLabel
    Friend WithEvents cm7 As monstermcGuiDll.MLabel
    Friend WithEvents cd7 As monstermcGuiDll.MLabel
    Friend WithEvents cn7 As monstermcGuiDll.MLabel
    Friend WithEvents pr8 As monstermcGuiDll.MPanel
    Friend WithEvents av8 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm8 As monstermcGuiDll.MLabel
    Friend WithEvents st8 As monstermcGuiDll.MLabel
    Friend WithEvents cc8 As monstermcGuiDll.MLabel
    Friend WithEvents cm8 As monstermcGuiDll.MLabel
    Friend WithEvents cd8 As monstermcGuiDll.MLabel
    Friend WithEvents cn8 As monstermcGuiDll.MLabel
    Friend WithEvents cardNet As monstermcGuiDll.MPanel
    Friend WithEvents lblNetT As monstermcGuiDll.MLabel
    Friend WithEvents pNetUp As monstermcGuiDll.MLabel
    Friend WithEvents lblAd1 As monstermcGuiDll.MLabel
    Friend WithEvents ngb0 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb1 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb2 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb3 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb4 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb5 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb6 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb7 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb8 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb9 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb10 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb11 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb12 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb13 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb14 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb15 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb16 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb17 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb18 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb19 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb20 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb21 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb22 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb23 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb24 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents ngb25 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents lblNetGr As monstermcGuiDll.MLabel
    Friend WithEvents lblDlT As monstermcGuiDll.MLabel
    Friend WithEvents lblDlV As monstermcGuiDll.MLabel
    Friend WithEvents pbDl As monstermcGuiDll.MProgressBar
    Friend WithEvents cardAlert As monstermcGuiDll.MPanel
    Friend WithEvents lblAlertT As monstermcGuiDll.MLabel
    Friend WithEvents pAlertN As monstermcGuiDll.MLabel
    Friend WithEvents al0 As monstermcGuiDll.MPanel
    Friend WithEvents dotA0 As monstermcGuiDll.MCircleButton
    Friend WithEvents alT0 As monstermcGuiDll.MLabel
    Friend WithEvents alTs0 As monstermcGuiDll.MLabel
    Friend WithEvents al1 As monstermcGuiDll.MPanel
    Friend WithEvents dotA1 As monstermcGuiDll.MCircleButton
    Friend WithEvents alT1 As monstermcGuiDll.MLabel
    Friend WithEvents alTs1 As monstermcGuiDll.MLabel
    Friend WithEvents al2 As monstermcGuiDll.MPanel
    Friend WithEvents dotA2 As monstermcGuiDll.MCircleButton
    Friend WithEvents alT2 As monstermcGuiDll.MLabel
    Friend WithEvents alTs2 As monstermcGuiDll.MLabel
    Friend WithEvents cardQuick As monstermcGuiDll.MPanel
    Friend WithEvents lblQT As monstermcGuiDll.MLabel
    Friend WithEvents btnScan As monstermcGuiDll.MGradientButton
    Friend WithEvents btnClearCache As monstermcGuiDll.MGradientButton
    Friend WithEvents shadow As monstermcGuiDll.MShadowForm
    Friend WithEvents resizer As monstermcGuiDll.MResizeForm
    Friend WithEvents dragger As monstermcGuiDll.MDragControl
    Friend WithEvents closer As monstermcGuiDll.MCloseForm
End Class