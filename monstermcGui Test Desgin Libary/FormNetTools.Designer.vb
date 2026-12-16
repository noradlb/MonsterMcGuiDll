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
        Me.bg.Controls.Add(Me.header)
        Me.bg.Controls.Add(Me.pnlRoot)
        Me.bg.BorderRadius = 0
        Me.bg.Dock = System.Windows.Forms.DockStyle.Fill
        Me.bg.EndColor = System.Drawing.Color.FromArgb(12, 22, 38)
        Me.bg.GradientAngle = 135.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Size = New System.Drawing.Size(1400, 860)
        Me.bg.StartColor = System.Drawing.Color.FromArgb(7, 14, 26)
        Me.bg.TabIndex = 0
        '
        'header
        '
        Me.header.Controls.Add(Me.avBrand)
        Me.header.Controls.Add(Me.lblBrand)
        Me.header.Controls.Add(Me.lblBrandSub)
        Me.header.Controls.Add(Me.pOnline)
        Me.header.Controls.Add(Me.pAdapter)
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.BorderRadius = 0
        Me.header.BorderThickness = 0
        Me.header.Elevation = 2
        Me.header.FillColor = System.Drawing.Color.FromArgb(11, 20, 36)
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.ShadowSize = 8
        Me.header.ShowShadow = True
        Me.header.Size = New System.Drawing.Size(1400, 56)
        Me.header.TabIndex = 0
        '
        'avBrand
        '
        Me.avBrand.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.avBrand.ForeColor = System.Drawing.Color.White
        Me.avBrand.Location = New System.Drawing.Point(20, 6)
        Me.avBrand.Name = "avBrand"
        Me.avBrand.PlaceholderColor = System.Drawing.Color.FromArgb(30, 44, 68)
        Me.avBrand.RingColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.avBrand.RingColor2 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.avBrand.RingThickness = 2
        Me.avBrand.Size = New System.Drawing.Size(44, 44)
        Me.avBrand.TabIndex = 0
        Me.avBrand.Text = "NT"
        '
        'lblBrand
        '
        Me.lblBrand.AutoSize = False
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblBrand.Location = New System.Drawing.Point(76, 10)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Size = New System.Drawing.Size(92, 36)
        Me.lblBrand.TabIndex = 1
        Me.lblBrand.Text = "NetTools"
        Me.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblBrandSub
        '
        Me.lblBrandSub.AutoSize = False
        Me.lblBrandSub.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.lblBrandSub.Location = New System.Drawing.Point(172, 10)
        Me.lblBrandSub.Name = "lblBrandSub"
        Me.lblBrandSub.Size = New System.Drawing.Size(200, 36)
        Me.lblBrandSub.TabIndex = 2
        Me.lblBrandSub.Text = "network toolkit"
        Me.lblBrandSub.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pOnline
        '
        Me.pOnline.AutoSize = False
        Me.pOnline.BackGradientColor = System.Drawing.Color.FromArgb(15, 44, 43)
        Me.pOnline.BorderRadius = 12
        Me.pOnline.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pOnline.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.pOnline.Location = New System.Drawing.Point(980, 17)
        Me.pOnline.Name = "pOnline"
        Me.pOnline.Size = New System.Drawing.Size(150, 24)
        Me.pOnline.TabIndex = 3
        Me.pOnline.Text = "Online  -  192.168.1.14"
        Me.pOnline.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pAdapter
        '
        Me.pAdapter.AutoSize = False
        Me.pAdapter.BackGradientColor = System.Drawing.Color.FromArgb(16, 41, 57)
        Me.pAdapter.BorderRadius = 12
        Me.pAdapter.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pAdapter.ForeColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.pAdapter.Location = New System.Drawing.Point(1142, 17)
        Me.pAdapter.Name = "pAdapter"
        Me.pAdapter.Size = New System.Drawing.Size(92, 24)
        Me.pAdapter.TabIndex = 4
        Me.pAdapter.Text = "Wi-Fi 6"
        Me.pAdapter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'ctlBox
        '
        Me.ctlBox.BoxStyle = monstermcGuiDll.MControlBoxStyle.Circles
        Me.ctlBox.Location = New System.Drawing.Point(1250, 8)
        Me.ctlBox.Name = "ctlBox"
        Me.ctlBox.ShowMaximize = False
        Me.ctlBox.Size = New System.Drawing.Size(140, 40)
        Me.ctlBox.TabIndex = 5
        '
        'pnlRoot
        '
        Me.pnlRoot.Controls.Add(Me.rail)
        Me.pnlRoot.Controls.Add(Me.cardScan)
        Me.pnlRoot.Controls.Add(Me.cardPing)
        Me.pnlRoot.Controls.Add(Me.cardInfo)
        Me.pnlRoot.Controls.Add(Me.cardTraf)
        Me.pnlRoot.BorderRadius = 0
        Me.pnlRoot.FillColor = System.Drawing.Color.Transparent
        Me.pnlRoot.Location = New System.Drawing.Point(0, 56)
        Me.pnlRoot.Name = "pnlRoot"
        Me.pnlRoot.Size = New System.Drawing.Size(1400, 804)
        Me.pnlRoot.TabIndex = 1
        '
        'rail
        '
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
        Me.rail.BorderRadius = 0
        Me.rail.BorderThickness = 0
        Me.rail.FillColor = System.Drawing.Color.FromArgb(11, 20, 36)
        Me.rail.Location = New System.Drawing.Point(0, 0)
        Me.rail.Name = "rail"
        Me.rail.Size = New System.Drawing.Size(230, 804)
        Me.rail.TabIndex = 0
        '
        'lblTools
        '
        Me.lblTools.AutoSize = False
        Me.lblTools.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblTools.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.lblTools.Location = New System.Drawing.Point(22, 16)
        Me.lblTools.Name = "lblTools"
        Me.lblTools.Size = New System.Drawing.Size(180, 20)
        Me.lblTools.TabIndex = 0
        Me.lblTools.Text = "TOOLS"
        Me.lblTools.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'nav0
        '
        Me.nav0.BorderRadius = 12
        Me.nav0.FillColor = System.Drawing.Color.FromArgb(14, 24, 40)
        Me.nav0.FillColor2 = System.Drawing.Color.FromArgb(14, 24, 40)
        Me.nav0.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav0.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.nav0.HoverColor = System.Drawing.Color.FromArgb(26, 42, 66)
        Me.nav0.HoverColor2 = System.Drawing.Color.FromArgb(26, 42, 66)
        Me.nav0.Location = New System.Drawing.Point(12, 44)
        Me.nav0.Name = "nav0"
        Me.nav0.PressedColor = System.Drawing.Color.FromArgb(20, 34, 56)
        Me.nav0.PressedColor2 = System.Drawing.Color.FromArgb(20, 34, 56)
        Me.nav0.Size = New System.Drawing.Size(206, 42)
        Me.nav0.TabIndex = 1
        Me.nav0.Text = "   Dashboard"
        Me.nav0.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav1
        '
        Me.nav1.BorderRadius = 12
        Me.nav1.FillColor = System.Drawing.Color.FromArgb(14, 24, 40)
        Me.nav1.FillColor2 = System.Drawing.Color.FromArgb(14, 24, 40)
        Me.nav1.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav1.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.nav1.HoverColor = System.Drawing.Color.FromArgb(26, 42, 66)
        Me.nav1.HoverColor2 = System.Drawing.Color.FromArgb(26, 42, 66)
        Me.nav1.Location = New System.Drawing.Point(12, 94)
        Me.nav1.Name = "nav1"
        Me.nav1.PressedColor = System.Drawing.Color.FromArgb(20, 34, 56)
        Me.nav1.PressedColor2 = System.Drawing.Color.FromArgb(20, 34, 56)
        Me.nav1.Size = New System.Drawing.Size(206, 42)
        Me.nav1.TabIndex = 2
        Me.nav1.Text = "   Ping"
        Me.nav1.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav2
        '
        Me.nav2.BorderRadius = 12
        Me.nav2.FillColor = System.Drawing.Color.FromArgb(14, 24, 40)
        Me.nav2.FillColor2 = System.Drawing.Color.FromArgb(14, 24, 40)
        Me.nav2.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav2.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.nav2.HoverColor = System.Drawing.Color.FromArgb(26, 42, 66)
        Me.nav2.HoverColor2 = System.Drawing.Color.FromArgb(26, 42, 66)
        Me.nav2.Location = New System.Drawing.Point(12, 144)
        Me.nav2.Name = "nav2"
        Me.nav2.PressedColor = System.Drawing.Color.FromArgb(20, 34, 56)
        Me.nav2.PressedColor2 = System.Drawing.Color.FromArgb(20, 34, 56)
        Me.nav2.Size = New System.Drawing.Size(206, 42)
        Me.nav2.TabIndex = 3
        Me.nav2.Text = "   Traceroute"
        Me.nav2.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav3
        '
        Me.nav3.BorderRadius = 12
        Me.nav3.FillColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.nav3.FillColor2 = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.nav3.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nav3.ForeColor = System.Drawing.Color.FromArgb(30, 24, 4)
        Me.nav3.HoverColor = System.Drawing.Color.FromArgb(253, 211, 77)
        Me.nav3.HoverColor2 = System.Drawing.Color.FromArgb(251, 175, 36)
        Me.nav3.Location = New System.Drawing.Point(12, 194)
        Me.nav3.Name = "nav3"
        Me.nav3.PressedColor = System.Drawing.Color.FromArgb(217, 160, 10)
        Me.nav3.PressedColor2 = System.Drawing.Color.FromArgb(200, 130, 8)
        Me.nav3.Size = New System.Drawing.Size(206, 42)
        Me.nav3.TabIndex = 4
        Me.nav3.Text = "   Port scanner"
        Me.nav3.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav4
        '
        Me.nav4.BorderRadius = 12
        Me.nav4.FillColor = System.Drawing.Color.FromArgb(14, 24, 40)
        Me.nav4.FillColor2 = System.Drawing.Color.FromArgb(14, 24, 40)
        Me.nav4.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav4.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.nav4.HoverColor = System.Drawing.Color.FromArgb(26, 42, 66)
        Me.nav4.HoverColor2 = System.Drawing.Color.FromArgb(26, 42, 66)
        Me.nav4.Location = New System.Drawing.Point(12, 244)
        Me.nav4.Name = "nav4"
        Me.nav4.PressedColor = System.Drawing.Color.FromArgb(20, 34, 56)
        Me.nav4.PressedColor2 = System.Drawing.Color.FromArgb(20, 34, 56)
        Me.nav4.Size = New System.Drawing.Size(206, 42)
        Me.nav4.TabIndex = 5
        Me.nav4.Text = "   DNS lookup"
        Me.nav4.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav5
        '
        Me.nav5.BorderRadius = 12
        Me.nav5.FillColor = System.Drawing.Color.FromArgb(14, 24, 40)
        Me.nav5.FillColor2 = System.Drawing.Color.FromArgb(14, 24, 40)
        Me.nav5.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav5.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.nav5.HoverColor = System.Drawing.Color.FromArgb(26, 42, 66)
        Me.nav5.HoverColor2 = System.Drawing.Color.FromArgb(26, 42, 66)
        Me.nav5.Location = New System.Drawing.Point(12, 294)
        Me.nav5.Name = "nav5"
        Me.nav5.PressedColor = System.Drawing.Color.FromArgb(20, 34, 56)
        Me.nav5.PressedColor2 = System.Drawing.Color.FromArgb(20, 34, 56)
        Me.nav5.Size = New System.Drawing.Size(206, 42)
        Me.nav5.TabIndex = 6
        Me.nav5.Text = "   Whois"
        Me.nav5.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav6
        '
        Me.nav6.BorderRadius = 12
        Me.nav6.FillColor = System.Drawing.Color.FromArgb(14, 24, 40)
        Me.nav6.FillColor2 = System.Drawing.Color.FromArgb(14, 24, 40)
        Me.nav6.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav6.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.nav6.HoverColor = System.Drawing.Color.FromArgb(26, 42, 66)
        Me.nav6.HoverColor2 = System.Drawing.Color.FromArgb(26, 42, 66)
        Me.nav6.Location = New System.Drawing.Point(12, 344)
        Me.nav6.Name = "nav6"
        Me.nav6.PressedColor = System.Drawing.Color.FromArgb(20, 34, 56)
        Me.nav6.PressedColor2 = System.Drawing.Color.FromArgb(20, 34, 56)
        Me.nav6.Size = New System.Drawing.Size(206, 42)
        Me.nav6.TabIndex = 7
        Me.nav6.Text = "   Wake on LAN"
        Me.nav6.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav7
        '
        Me.nav7.BorderRadius = 12
        Me.nav7.FillColor = System.Drawing.Color.FromArgb(14, 24, 40)
        Me.nav7.FillColor2 = System.Drawing.Color.FromArgb(14, 24, 40)
        Me.nav7.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav7.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.nav7.HoverColor = System.Drawing.Color.FromArgb(26, 42, 66)
        Me.nav7.HoverColor2 = System.Drawing.Color.FromArgb(26, 42, 66)
        Me.nav7.Location = New System.Drawing.Point(12, 394)
        Me.nav7.Name = "nav7"
        Me.nav7.PressedColor = System.Drawing.Color.FromArgb(20, 34, 56)
        Me.nav7.PressedColor2 = System.Drawing.Color.FromArgb(20, 34, 56)
        Me.nav7.Size = New System.Drawing.Size(206, 42)
        Me.nav7.TabIndex = 8
        Me.nav7.Text = "   Subnet calculator"
        Me.nav7.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'cardAd
        '
        Me.cardAd.Controls.Add(Me.lblAdT)
        Me.cardAd.Controls.Add(Me.lblAdS)
        Me.cardAd.Controls.Add(Me.gaSig)
        Me.cardAd.BorderColor = System.Drawing.Color.FromArgb(36, 54, 82)
        Me.cardAd.BorderRadius = 16
        Me.cardAd.BorderThickness = 1
        Me.cardAd.FillColor = System.Drawing.Color.FromArgb(15, 26, 44)
        Me.cardAd.Location = New System.Drawing.Point(12, 634)
        Me.cardAd.Name = "cardAd"
        Me.cardAd.Size = New System.Drawing.Size(206, 154)
        Me.cardAd.TabIndex = 9
        '
        'lblAdT
        '
        Me.lblAdT.AutoSize = False
        Me.lblAdT.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblAdT.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lblAdT.Location = New System.Drawing.Point(16, 12)
        Me.lblAdT.Name = "lblAdT"
        Me.lblAdT.Size = New System.Drawing.Size(170, 22)
        Me.lblAdT.TabIndex = 0
        Me.lblAdT.Text = "Wi-Fi  -  Home-5G"
        Me.lblAdT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblAdS
        '
        Me.lblAdS.AutoSize = False
        Me.lblAdS.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblAdS.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.lblAdS.Location = New System.Drawing.Point(16, 34)
        Me.lblAdS.Name = "lblAdS"
        Me.lblAdS.Size = New System.Drawing.Size(170, 18)
        Me.lblAdS.TabIndex = 1
        Me.lblAdS.Text = "Signal  -  excellent"
        Me.lblAdS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'gaSig
        '
        Me.gaSig.Caption = "signal"
        Me.gaSig.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.gaSig.Location = New System.Drawing.Point(52, 54)
        Me.gaSig.Maximum = 100
        Me.gaSig.Minimum = 0
        Me.gaSig.Name = "gaSig"
        Me.gaSig.RoundCaps = True
        Me.gaSig.SecondaryColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.gaSig.ShowBackground = False
        Me.gaSig.Size = New System.Drawing.Size(100, 92)
        Me.gaSig.Suffix = "%"
        Me.gaSig.TabIndex = 2
        Me.gaSig.Thickness = 9
        Me.gaSig.TrackColor = System.Drawing.Color.FromArgb(36, 54, 82)
        Me.gaSig.Value = 86
        Me.gaSig.ValueColor = System.Drawing.Color.FromArgb(20, 184, 166)
        '
        'cardScan
        '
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
        Me.cardScan.BorderColor = System.Drawing.Color.FromArgb(36, 54, 82)
        Me.cardScan.BorderRadius = 16
        Me.cardScan.BorderThickness = 1
        Me.cardScan.FillColor = System.Drawing.Color.FromArgb(15, 26, 44)
        Me.cardScan.Location = New System.Drawing.Point(246, 12)
        Me.cardScan.Name = "cardScan"
        Me.cardScan.Size = New System.Drawing.Size(744, 780)
        Me.cardScan.TabIndex = 1
        '
        'lblScanT
        '
        Me.lblScanT.AutoSize = False
        Me.lblScanT.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold)
        Me.lblScanT.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lblScanT.Location = New System.Drawing.Point(24, 12)
        Me.lblScanT.Name = "lblScanT"
        Me.lblScanT.Size = New System.Drawing.Size(400, 30)
        Me.lblScanT.TabIndex = 0
        Me.lblScanT.Text = "Port scanner"
        Me.lblScanT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblScanS
        '
        Me.lblScanS.AutoSize = False
        Me.lblScanS.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblScanS.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.lblScanS.Location = New System.Drawing.Point(24, 44)
        Me.lblScanS.Name = "lblScanS"
        Me.lblScanS.Size = New System.Drawing.Size(500, 20)
        Me.lblScanS.TabIndex = 1
        Me.lblScanS.Text = "Find open ports and running services on any host"
        Me.lblScanS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtTarget
        '
        Me.txtTarget.CornerRadius = 12
        Me.txtTarget.FillColor = System.Drawing.Color.FromArgb(22, 38, 62)
        Me.txtTarget.FocusGlow = True
        Me.txtTarget.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtTarget.LeftIcon = monstermcGuiDll.MTextIcon.Globe
        Me.txtTarget.Location = New System.Drawing.Point(24, 82)
        Me.txtTarget.Name = "txtTarget"
        Me.txtTarget.PlaceholderText = "Host or IP address"
        Me.txtTarget.Preset = monstermcGuiDll.MTextBoxPreset.Dark
        Me.txtTarget.ShowClearButton = True
        Me.txtTarget.Size = New System.Drawing.Size(300, 44)
        Me.txtTarget.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtTarget.TabIndex = 2
        Me.txtTarget.Text = "192.168.1.1"
        '
        'lblFromTo
        '
        Me.lblFromTo.AutoSize = False
        Me.lblFromTo.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblFromTo.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.lblFromTo.Location = New System.Drawing.Point(338, 92)
        Me.lblFromTo.Name = "lblFromTo"
        Me.lblFromTo.Size = New System.Drawing.Size(40, 24)
        Me.lblFromTo.TabIndex = 3
        Me.lblFromTo.Text = "Ports"
        Me.lblFromTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'numFrom
        '
        Me.numFrom.ButtonLayout = monstermcGuiDll.MNumButtonLayout.Right
        Me.numFrom.ButtonShape = monstermcGuiDll.MNumButtonShape.Merged
        Me.numFrom.ButtonStyle = monstermcGuiDll.MNumButtonStyle.Arrows
        Me.numFrom.CornerRadius = 12
        Me.numFrom.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.numFrom.Location = New System.Drawing.Point(384, 82)
        Me.numFrom.Maximum = 65535D
        Me.numFrom.Minimum = 1D
        Me.numFrom.Name = "numFrom"
        Me.numFrom.Preset = monstermcGuiDll.MNumPreset.Dark
        Me.numFrom.Size = New System.Drawing.Size(100, 44)
        Me.numFrom.TabIndex = 4
        Me.numFrom.Value = 1D
        '
        'lblDash
        '
        Me.lblDash.AutoSize = False
        Me.lblDash.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.lblDash.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.lblDash.Location = New System.Drawing.Point(488, 92)
        Me.lblDash.Name = "lblDash"
        Me.lblDash.Size = New System.Drawing.Size(16, 24)
        Me.lblDash.TabIndex = 5
        Me.lblDash.Text = "-"
        Me.lblDash.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'numTo
        '
        Me.numTo.ButtonLayout = monstermcGuiDll.MNumButtonLayout.Right
        Me.numTo.ButtonShape = monstermcGuiDll.MNumButtonShape.Merged
        Me.numTo.ButtonStyle = monstermcGuiDll.MNumButtonStyle.Arrows
        Me.numTo.CornerRadius = 12
        Me.numTo.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.numTo.Location = New System.Drawing.Point(508, 82)
        Me.numTo.Maximum = 65535D
        Me.numTo.Minimum = 1D
        Me.numTo.Name = "numTo"
        Me.numTo.Preset = monstermcGuiDll.MNumPreset.Dark
        Me.numTo.Size = New System.Drawing.Size(110, 44)
        Me.numTo.TabIndex = 6
        Me.numTo.Value = 1024D
        '
        'cmbScan
        '
        Me.cmbScan.ArrowColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.cmbScan.BorderColor = System.Drawing.Color.FromArgb(22, 38, 62)
        Me.cmbScan.BorderRadius = 12
        Me.cmbScan.ComboStyle = monstermcGuiDll.MComboStyle.Filled
        Me.cmbScan.DescriptionColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.cmbScan.DropDownBackColor = System.Drawing.Color.FromArgb(18, 32, 54)
        Me.cmbScan.DropDownBorderColor = System.Drawing.Color.FromArgb(50, 72, 104)
        Me.cmbScan.FieldColor = System.Drawing.Color.FromArgb(22, 38, 62)
        Me.cmbScan.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cmbScan.ForeColor = System.Drawing.Color.White
        Me.cmbScan.ItemHoverColor = System.Drawing.Color.FromArgb(32, 52, 82)
        Me.cmbScan.ItemSelectedColor = System.Drawing.Color.FromArgb(46, 66, 70)
        Me.cmbScan.ItemTextColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.cmbScan.ItemsText = "TCP|Connect scan" & vbLf & "SYN|Half-open scan" & vbLf & "UDP|Datagram scan"
        Me.cmbScan.Location = New System.Drawing.Point(632, 82)
        Me.cmbScan.Name = "cmbScan"
        Me.cmbScan.PlaceholderColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.cmbScan.SelectedIndex = 0
        Me.cmbScan.SelectedItemTextColor = System.Drawing.Color.White
        Me.cmbScan.Size = New System.Drawing.Size(88, 44)
        Me.cmbScan.TabIndex = 7
        '
        'chk1
        '
        Me.chk1.CheckMarkColor = System.Drawing.Color.FromArgb(30, 24, 4)
        Me.chk1.Checked = True
        Me.chk1.CheckedColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.chk1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chk1.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.chk1.HoverHalo = True
        Me.chk1.Location = New System.Drawing.Point(24, 142)
        Me.chk1.Name = "chk1"
        Me.chk1.Size = New System.Drawing.Size(200, 24)
        Me.chk1.TabIndex = 8
        Me.chk1.Text = "Resolve hostnames"
        '
        'chk2
        '
        Me.chk2.CheckMarkColor = System.Drawing.Color.FromArgb(30, 24, 4)
        Me.chk2.Checked = True
        Me.chk2.CheckedColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.chk2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chk2.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.chk2.HoverHalo = True
        Me.chk2.Location = New System.Drawing.Point(230, 142)
        Me.chk2.Name = "chk2"
        Me.chk2.Size = New System.Drawing.Size(200, 24)
        Me.chk2.TabIndex = 9
        Me.chk2.Text = "Detect services"
        '
        'chk3
        '
        Me.chk3.CheckMarkColor = System.Drawing.Color.FromArgb(30, 24, 4)
        Me.chk3.Checked = False
        Me.chk3.CheckedColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.chk3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chk3.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.chk3.HoverHalo = True
        Me.chk3.Location = New System.Drawing.Point(420, 142)
        Me.chk3.Name = "chk3"
        Me.chk3.Size = New System.Drawing.Size(140, 24)
        Me.chk3.TabIndex = 10
        Me.chk3.Text = "Scan UDP"
        '
        'lblTo
        '
        Me.lblTo.AutoSize = False
        Me.lblTo.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTo.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.lblTo.Location = New System.Drawing.Point(570, 142)
        Me.lblTo.Name = "lblTo"
        Me.lblTo.Size = New System.Drawing.Size(70, 24)
        Me.lblTo.TabIndex = 11
        Me.lblTo.Text = "Timeout"
        Me.lblTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tbTimeout
        '
        Me.tbTimeout.AccentColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.tbTimeout.FillColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.tbTimeout.FillColor2 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.tbTimeout.Location = New System.Drawing.Point(630, 138)
        Me.tbTimeout.Maximum = 100
        Me.tbTimeout.Minimum = 0
        Me.tbTimeout.Name = "tbTimeout"
        Me.tbTimeout.Size = New System.Drawing.Size(90, 32)
        Me.tbTimeout.TabIndex = 12
        Me.tbTimeout.ThumbColor = System.Drawing.Color.White
        Me.tbTimeout.TrackColor = System.Drawing.Color.FromArgb(36, 54, 82)
        Me.tbTimeout.Value = 40
        '
        'btnScan
        '
        Me.btnScan.BorderRadius = 14
        Me.btnScan.FillColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.btnScan.FillColor2 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnScan.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Bold)
        Me.btnScan.ForeColor = System.Drawing.Color.FromArgb(30, 24, 4)
        Me.btnScan.HoverColor = System.Drawing.Color.FromArgb(253, 211, 77)
        Me.btnScan.HoverColor2 = System.Drawing.Color.FromArgb(45, 212, 191)
        Me.btnScan.Location = New System.Drawing.Point(24, 186)
        Me.btnScan.Name = "btnScan"
        Me.btnScan.PressedColor = System.Drawing.Color.FromArgb(217, 160, 10)
        Me.btnScan.PressedColor2 = System.Drawing.Color.FromArgb(15, 150, 135)
        Me.btnScan.Size = New System.Drawing.Size(170, 46)
        Me.btnScan.TabIndex = 13
        Me.btnScan.Text = "Start scan"
        '
        'btnStop
        '
        Me.btnStop.BorderRadius = 14
        Me.btnStop.FillColor = System.Drawing.Color.FromArgb(40, 58, 88)
        Me.btnStop.FillColor2 = System.Drawing.Color.FromArgb(30, 44, 70)
        Me.btnStop.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnStop.ForeColor = System.Drawing.Color.White
        Me.btnStop.HoverColor = System.Drawing.Color.FromArgb(60, 84, 124)
        Me.btnStop.HoverColor2 = System.Drawing.Color.FromArgb(44, 62, 96)
        Me.btnStop.Location = New System.Drawing.Point(204, 186)
        Me.btnStop.Name = "btnStop"
        Me.btnStop.PressedColor = System.Drawing.Color.FromArgb(26, 38, 60)
        Me.btnStop.PressedColor2 = System.Drawing.Color.FromArgb(20, 30, 50)
        Me.btnStop.Size = New System.Drawing.Size(110, 46)
        Me.btnStop.TabIndex = 14
        Me.btnStop.Text = "Stop"
        '
        'pbScan
        '
        Me.pbScan.BarColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.pbScan.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pbScan.BorderRadius = 8
        Me.pbScan.Location = New System.Drawing.Point(332, 200)
        Me.pbScan.Name = "pbScan"
        Me.pbScan.Size = New System.Drawing.Size(280, 16)
        Me.pbScan.Striped = True
        Me.pbScan.StripesAnimated = True
        Me.pbScan.TabIndex = 15
        Me.pbScan.TrackColor = System.Drawing.Color.FromArgb(30, 46, 72)
        Me.pbScan.Value = 64.0!
        '
        'lblPct
        '
        Me.lblPct.AutoSize = False
        Me.lblPct.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblPct.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lblPct.Location = New System.Drawing.Point(622, 194)
        Me.lblPct.Name = "lblPct"
        Me.lblPct.Size = New System.Drawing.Size(100, 28)
        Me.lblPct.TabIndex = 16
        Me.lblPct.Text = "64 %"
        Me.lblPct.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pOpen
        '
        Me.pOpen.AutoSize = False
        Me.pOpen.BackGradientColor = System.Drawing.Color.FromArgb(15, 44, 43)
        Me.pOpen.BorderRadius = 13
        Me.pOpen.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pOpen.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.pOpen.Location = New System.Drawing.Point(24, 248)
        Me.pOpen.Name = "pOpen"
        Me.pOpen.Size = New System.Drawing.Size(110, 26)
        Me.pOpen.TabIndex = 17
        Me.pOpen.Text = "6  open"
        Me.pOpen.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pClosed
        '
        Me.pClosed.AutoSize = False
        Me.pClosed.BackGradientColor = System.Drawing.Color.FromArgb(25, 34, 46)
        Me.pClosed.BorderRadius = 13
        Me.pClosed.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pClosed.ForeColor = System.Drawing.Color.FromArgb(120, 140, 168)
        Me.pClosed.Location = New System.Drawing.Point(142, 248)
        Me.pClosed.Name = "pClosed"
        Me.pClosed.Size = New System.Drawing.Size(130, 26)
        Me.pClosed.TabIndex = 18
        Me.pClosed.Text = "1,012  closed"
        Me.pClosed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pFilt
        '
        Me.pFilt.AutoSize = False
        Me.pFilt.BackGradientColor = System.Drawing.Color.FromArgb(43, 41, 27)
        Me.pFilt.BorderRadius = 13
        Me.pFilt.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pFilt.ForeColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.pFilt.Location = New System.Drawing.Point(280, 248)
        Me.pFilt.Name = "pFilt"
        Me.pFilt.Size = New System.Drawing.Size(120, 26)
        Me.pFilt.TabIndex = 19
        Me.pFilt.Text = "6  filtered"
        Me.pFilt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lnkEx0
        '
        Me.lnkEx0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lnkEx0.LinkColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.lnkEx0.LinkHoverColor = System.Drawing.Color.White
        Me.lnkEx0.Location = New System.Drawing.Point(540, 250)
        Me.lnkEx0.Name = "lnkEx0"
        Me.lnkEx0.OpenUrlOnClick = False
        Me.lnkEx0.Size = New System.Drawing.Size(90, 24)
        Me.lnkEx0.TabIndex = 20
        Me.lnkEx0.Text = "Export CSV"
        Me.lnkEx0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lnkEx0.WholeTextLink = True
        '
        'lnkEx1
        '
        Me.lnkEx1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lnkEx1.LinkColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.lnkEx1.LinkHoverColor = System.Drawing.Color.White
        Me.lnkEx1.Location = New System.Drawing.Point(632, 250)
        Me.lnkEx1.Name = "lnkEx1"
        Me.lnkEx1.OpenUrlOnClick = False
        Me.lnkEx1.Size = New System.Drawing.Size(90, 24)
        Me.lnkEx1.TabIndex = 21
        Me.lnkEx1.Text = "Copy results"
        Me.lnkEx1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lnkEx1.WholeTextLink = True
        '
        'sepScan
        '
        Me.sepScan.LineColor = System.Drawing.Color.FromArgb(52, 70, 98)
        Me.sepScan.Location = New System.Drawing.Point(22, 286)
        Me.sepScan.Name = "sepScan"
        Me.sepScan.Size = New System.Drawing.Size(700, 10)
        Me.sepScan.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepScan.TabIndex = 22
        '
        'hd0
        '
        Me.hd0.AutoSize = False
        Me.hd0.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.hd0.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.hd0.Location = New System.Drawing.Point(30, 296)
        Me.hd0.Name = "hd0"
        Me.hd0.Size = New System.Drawing.Size(70, 18)
        Me.hd0.TabIndex = 23
        Me.hd0.Text = "PORT"
        Me.hd0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hd1
        '
        Me.hd1.AutoSize = False
        Me.hd1.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.hd1.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.hd1.Location = New System.Drawing.Point(116, 296)
        Me.hd1.Name = "hd1"
        Me.hd1.Size = New System.Drawing.Size(90, 18)
        Me.hd1.TabIndex = 24
        Me.hd1.Text = "STATE"
        Me.hd1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hd2
        '
        Me.hd2.AutoSize = False
        Me.hd2.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.hd2.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.hd2.Location = New System.Drawing.Point(226, 296)
        Me.hd2.Name = "hd2"
        Me.hd2.Size = New System.Drawing.Size(160, 18)
        Me.hd2.TabIndex = 25
        Me.hd2.Text = "SERVICE"
        Me.hd2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hd3
        '
        Me.hd3.AutoSize = False
        Me.hd3.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.hd3.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.hd3.Location = New System.Drawing.Point(396, 296)
        Me.hd3.Name = "hd3"
        Me.hd3.Size = New System.Drawing.Size(90, 18)
        Me.hd3.TabIndex = 26
        Me.hd3.Text = "PROTOCOL"
        Me.hd3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hd4
        '
        Me.hd4.AutoSize = False
        Me.hd4.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.hd4.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.hd4.Location = New System.Drawing.Point(500, 296)
        Me.hd4.Name = "hd4"
        Me.hd4.Size = New System.Drawing.Size(80, 18)
        Me.hd4.TabIndex = 27
        Me.hd4.Text = "LATENCY"
        Me.hd4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hd5
        '
        Me.hd5.AutoSize = False
        Me.hd5.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.hd5.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.hd5.Location = New System.Drawing.Point(596, 296)
        Me.hd5.Name = "hd5"
        Me.hd5.Size = New System.Drawing.Size(120, 18)
        Me.hd5.TabIndex = 28
        Me.hd5.Text = "BANNER"
        Me.hd5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rw0
        '
        Me.rw0.Controls.Add(Me.pt0)
        Me.rw0.Controls.Add(Me.st0)
        Me.rw0.Controls.Add(Me.sv0)
        Me.rw0.Controls.Add(Me.pr0)
        Me.rw0.Controls.Add(Me.lt0)
        Me.rw0.Controls.Add(Me.bn0)
        Me.rw0.BorderRadius = 12
        Me.rw0.BorderThickness = 0
        Me.rw0.FillColor = System.Drawing.Color.FromArgb(15, 26, 44)
        Me.rw0.HoverFillColor = System.Drawing.Color.FromArgb(22, 38, 62)
        Me.rw0.Location = New System.Drawing.Point(14, 320)
        Me.rw0.Name = "rw0"
        Me.rw0.Size = New System.Drawing.Size(716, 44)
        Me.rw0.TabIndex = 29
        '
        'pt0
        '
        Me.pt0.AutoSize = False
        Me.pt0.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.pt0.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.pt0.Location = New System.Drawing.Point(16, 8)
        Me.pt0.Name = "pt0"
        Me.pt0.Size = New System.Drawing.Size(70, 28)
        Me.pt0.TabIndex = 0
        Me.pt0.Text = "22"
        Me.pt0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st0
        '
        Me.st0.AutoSize = False
        Me.st0.BackGradientColor = System.Drawing.Color.FromArgb(15, 44, 43)
        Me.st0.BorderRadius = 11
        Me.st0.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st0.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.st0.Location = New System.Drawing.Point(102, 10)
        Me.st0.Name = "st0"
        Me.st0.Size = New System.Drawing.Size(80, 22)
        Me.st0.TabIndex = 1
        Me.st0.Text = "Open"
        Me.st0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'sv0
        '
        Me.sv0.AutoSize = False
        Me.sv0.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.sv0.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.sv0.Location = New System.Drawing.Point(212, 8)
        Me.sv0.Name = "sv0"
        Me.sv0.Size = New System.Drawing.Size(160, 28)
        Me.sv0.TabIndex = 2
        Me.sv0.Text = "SSH"
        Me.sv0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pr0
        '
        Me.pr0.AutoSize = False
        Me.pr0.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pr0.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.pr0.Location = New System.Drawing.Point(382, 8)
        Me.pr0.Name = "pr0"
        Me.pr0.Size = New System.Drawing.Size(90, 28)
        Me.pr0.TabIndex = 3
        Me.pr0.Text = "TCP"
        Me.pr0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lt0
        '
        Me.lt0.AutoSize = False
        Me.lt0.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lt0.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lt0.Location = New System.Drawing.Point(486, 8)
        Me.lt0.Name = "lt0"
        Me.lt0.Size = New System.Drawing.Size(80, 28)
        Me.lt0.TabIndex = 4
        Me.lt0.Text = "1.2 ms"
        Me.lt0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'bn0
        '
        Me.bn0.AutoSize = False
        Me.bn0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.bn0.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.bn0.Location = New System.Drawing.Point(582, 8)
        Me.bn0.Name = "bn0"
        Me.bn0.Size = New System.Drawing.Size(128, 28)
        Me.bn0.TabIndex = 5
        Me.bn0.Text = "OpenSSH 8.9"
        Me.bn0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rw1
        '
        Me.rw1.Controls.Add(Me.pt1)
        Me.rw1.Controls.Add(Me.st1)
        Me.rw1.Controls.Add(Me.sv1)
        Me.rw1.Controls.Add(Me.pr1)
        Me.rw1.Controls.Add(Me.lt1)
        Me.rw1.Controls.Add(Me.bn1)
        Me.rw1.BorderRadius = 12
        Me.rw1.BorderThickness = 0
        Me.rw1.FillColor = System.Drawing.Color.FromArgb(15, 26, 44)
        Me.rw1.HoverFillColor = System.Drawing.Color.FromArgb(22, 38, 62)
        Me.rw1.Location = New System.Drawing.Point(14, 370)
        Me.rw1.Name = "rw1"
        Me.rw1.Size = New System.Drawing.Size(716, 44)
        Me.rw1.TabIndex = 30
        '
        'pt1
        '
        Me.pt1.AutoSize = False
        Me.pt1.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.pt1.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.pt1.Location = New System.Drawing.Point(16, 8)
        Me.pt1.Name = "pt1"
        Me.pt1.Size = New System.Drawing.Size(70, 28)
        Me.pt1.TabIndex = 0
        Me.pt1.Text = "53"
        Me.pt1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st1
        '
        Me.st1.AutoSize = False
        Me.st1.BackGradientColor = System.Drawing.Color.FromArgb(15, 44, 43)
        Me.st1.BorderRadius = 11
        Me.st1.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st1.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.st1.Location = New System.Drawing.Point(102, 10)
        Me.st1.Name = "st1"
        Me.st1.Size = New System.Drawing.Size(80, 22)
        Me.st1.TabIndex = 1
        Me.st1.Text = "Open"
        Me.st1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'sv1
        '
        Me.sv1.AutoSize = False
        Me.sv1.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.sv1.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.sv1.Location = New System.Drawing.Point(212, 8)
        Me.sv1.Name = "sv1"
        Me.sv1.Size = New System.Drawing.Size(160, 28)
        Me.sv1.TabIndex = 2
        Me.sv1.Text = "DNS"
        Me.sv1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pr1
        '
        Me.pr1.AutoSize = False
        Me.pr1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pr1.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.pr1.Location = New System.Drawing.Point(382, 8)
        Me.pr1.Name = "pr1"
        Me.pr1.Size = New System.Drawing.Size(90, 28)
        Me.pr1.TabIndex = 3
        Me.pr1.Text = "UDP"
        Me.pr1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lt1
        '
        Me.lt1.AutoSize = False
        Me.lt1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lt1.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lt1.Location = New System.Drawing.Point(486, 8)
        Me.lt1.Name = "lt1"
        Me.lt1.Size = New System.Drawing.Size(80, 28)
        Me.lt1.TabIndex = 4
        Me.lt1.Text = "0.9 ms"
        Me.lt1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'bn1
        '
        Me.bn1.AutoSize = False
        Me.bn1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.bn1.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.bn1.Location = New System.Drawing.Point(582, 8)
        Me.bn1.Name = "bn1"
        Me.bn1.Size = New System.Drawing.Size(128, 28)
        Me.bn1.TabIndex = 5
        Me.bn1.Text = "dnsmasq 2.89"
        Me.bn1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rw2
        '
        Me.rw2.Controls.Add(Me.pt2)
        Me.rw2.Controls.Add(Me.st2)
        Me.rw2.Controls.Add(Me.sv2)
        Me.rw2.Controls.Add(Me.pr2)
        Me.rw2.Controls.Add(Me.lt2)
        Me.rw2.Controls.Add(Me.bn2)
        Me.rw2.BorderColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.rw2.BorderRadius = 12
        Me.rw2.BorderThickness = 1
        Me.rw2.FillColor = System.Drawing.Color.FromArgb(24, 42, 70)
        Me.rw2.FillGradientColor = System.Drawing.Color.FromArgb(20, 48, 62)
        Me.rw2.GradientAngle = 30.0!
        Me.rw2.Location = New System.Drawing.Point(14, 420)
        Me.rw2.Name = "rw2"
        Me.rw2.Size = New System.Drawing.Size(716, 44)
        Me.rw2.TabIndex = 31
        '
        'pt2
        '
        Me.pt2.AutoSize = False
        Me.pt2.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.pt2.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.pt2.Location = New System.Drawing.Point(16, 8)
        Me.pt2.Name = "pt2"
        Me.pt2.Size = New System.Drawing.Size(70, 28)
        Me.pt2.TabIndex = 0
        Me.pt2.Text = "80"
        Me.pt2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st2
        '
        Me.st2.AutoSize = False
        Me.st2.BackGradientColor = System.Drawing.Color.FromArgb(15, 44, 43)
        Me.st2.BorderRadius = 11
        Me.st2.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st2.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.st2.Location = New System.Drawing.Point(102, 10)
        Me.st2.Name = "st2"
        Me.st2.Size = New System.Drawing.Size(80, 22)
        Me.st2.TabIndex = 1
        Me.st2.Text = "Open"
        Me.st2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'sv2
        '
        Me.sv2.AutoSize = False
        Me.sv2.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.sv2.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.sv2.Location = New System.Drawing.Point(212, 8)
        Me.sv2.Name = "sv2"
        Me.sv2.Size = New System.Drawing.Size(160, 28)
        Me.sv2.TabIndex = 2
        Me.sv2.Text = "HTTP"
        Me.sv2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pr2
        '
        Me.pr2.AutoSize = False
        Me.pr2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pr2.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.pr2.Location = New System.Drawing.Point(382, 8)
        Me.pr2.Name = "pr2"
        Me.pr2.Size = New System.Drawing.Size(90, 28)
        Me.pr2.TabIndex = 3
        Me.pr2.Text = "TCP"
        Me.pr2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lt2
        '
        Me.lt2.AutoSize = False
        Me.lt2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lt2.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lt2.Location = New System.Drawing.Point(486, 8)
        Me.lt2.Name = "lt2"
        Me.lt2.Size = New System.Drawing.Size(80, 28)
        Me.lt2.TabIndex = 4
        Me.lt2.Text = "1.4 ms"
        Me.lt2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'bn2
        '
        Me.bn2.AutoSize = False
        Me.bn2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.bn2.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.bn2.Location = New System.Drawing.Point(582, 8)
        Me.bn2.Name = "bn2"
        Me.bn2.Size = New System.Drawing.Size(128, 28)
        Me.bn2.TabIndex = 5
        Me.bn2.Text = "nginx 1.24"
        Me.bn2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rw3
        '
        Me.rw3.Controls.Add(Me.pt3)
        Me.rw3.Controls.Add(Me.st3)
        Me.rw3.Controls.Add(Me.sv3)
        Me.rw3.Controls.Add(Me.pr3)
        Me.rw3.Controls.Add(Me.lt3)
        Me.rw3.Controls.Add(Me.bn3)
        Me.rw3.BorderRadius = 12
        Me.rw3.BorderThickness = 0
        Me.rw3.FillColor = System.Drawing.Color.FromArgb(15, 26, 44)
        Me.rw3.HoverFillColor = System.Drawing.Color.FromArgb(22, 38, 62)
        Me.rw3.Location = New System.Drawing.Point(14, 470)
        Me.rw3.Name = "rw3"
        Me.rw3.Size = New System.Drawing.Size(716, 44)
        Me.rw3.TabIndex = 32
        '
        'pt3
        '
        Me.pt3.AutoSize = False
        Me.pt3.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.pt3.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.pt3.Location = New System.Drawing.Point(16, 8)
        Me.pt3.Name = "pt3"
        Me.pt3.Size = New System.Drawing.Size(70, 28)
        Me.pt3.TabIndex = 0
        Me.pt3.Text = "443"
        Me.pt3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st3
        '
        Me.st3.AutoSize = False
        Me.st3.BackGradientColor = System.Drawing.Color.FromArgb(15, 44, 43)
        Me.st3.BorderRadius = 11
        Me.st3.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st3.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.st3.Location = New System.Drawing.Point(102, 10)
        Me.st3.Name = "st3"
        Me.st3.Size = New System.Drawing.Size(80, 22)
        Me.st3.TabIndex = 1
        Me.st3.Text = "Open"
        Me.st3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'sv3
        '
        Me.sv3.AutoSize = False
        Me.sv3.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.sv3.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.sv3.Location = New System.Drawing.Point(212, 8)
        Me.sv3.Name = "sv3"
        Me.sv3.Size = New System.Drawing.Size(160, 28)
        Me.sv3.TabIndex = 2
        Me.sv3.Text = "HTTPS"
        Me.sv3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pr3
        '
        Me.pr3.AutoSize = False
        Me.pr3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pr3.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.pr3.Location = New System.Drawing.Point(382, 8)
        Me.pr3.Name = "pr3"
        Me.pr3.Size = New System.Drawing.Size(90, 28)
        Me.pr3.TabIndex = 3
        Me.pr3.Text = "TCP"
        Me.pr3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lt3
        '
        Me.lt3.AutoSize = False
        Me.lt3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lt3.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lt3.Location = New System.Drawing.Point(486, 8)
        Me.lt3.Name = "lt3"
        Me.lt3.Size = New System.Drawing.Size(80, 28)
        Me.lt3.TabIndex = 4
        Me.lt3.Text = "1.6 ms"
        Me.lt3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'bn3
        '
        Me.bn3.AutoSize = False
        Me.bn3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.bn3.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.bn3.Location = New System.Drawing.Point(582, 8)
        Me.bn3.Name = "bn3"
        Me.bn3.Size = New System.Drawing.Size(128, 28)
        Me.bn3.TabIndex = 5
        Me.bn3.Text = "nginx 1.24"
        Me.bn3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rw4
        '
        Me.rw4.Controls.Add(Me.pt4)
        Me.rw4.Controls.Add(Me.st4)
        Me.rw4.Controls.Add(Me.sv4)
        Me.rw4.Controls.Add(Me.pr4)
        Me.rw4.Controls.Add(Me.lt4)
        Me.rw4.Controls.Add(Me.bn4)
        Me.rw4.BorderRadius = 12
        Me.rw4.BorderThickness = 0
        Me.rw4.FillColor = System.Drawing.Color.FromArgb(15, 26, 44)
        Me.rw4.HoverFillColor = System.Drawing.Color.FromArgb(22, 38, 62)
        Me.rw4.Location = New System.Drawing.Point(14, 520)
        Me.rw4.Name = "rw4"
        Me.rw4.Size = New System.Drawing.Size(716, 44)
        Me.rw4.TabIndex = 33
        '
        'pt4
        '
        Me.pt4.AutoSize = False
        Me.pt4.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.pt4.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.pt4.Location = New System.Drawing.Point(16, 8)
        Me.pt4.Name = "pt4"
        Me.pt4.Size = New System.Drawing.Size(70, 28)
        Me.pt4.TabIndex = 0
        Me.pt4.Text = "445"
        Me.pt4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st4
        '
        Me.st4.AutoSize = False
        Me.st4.BackGradientColor = System.Drawing.Color.FromArgb(43, 41, 27)
        Me.st4.BorderRadius = 11
        Me.st4.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st4.ForeColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.st4.Location = New System.Drawing.Point(102, 10)
        Me.st4.Name = "st4"
        Me.st4.Size = New System.Drawing.Size(80, 22)
        Me.st4.TabIndex = 1
        Me.st4.Text = "Filtered"
        Me.st4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'sv4
        '
        Me.sv4.AutoSize = False
        Me.sv4.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.sv4.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.sv4.Location = New System.Drawing.Point(212, 8)
        Me.sv4.Name = "sv4"
        Me.sv4.Size = New System.Drawing.Size(160, 28)
        Me.sv4.TabIndex = 2
        Me.sv4.Text = "SMB"
        Me.sv4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pr4
        '
        Me.pr4.AutoSize = False
        Me.pr4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pr4.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.pr4.Location = New System.Drawing.Point(382, 8)
        Me.pr4.Name = "pr4"
        Me.pr4.Size = New System.Drawing.Size(90, 28)
        Me.pr4.TabIndex = 3
        Me.pr4.Text = "TCP"
        Me.pr4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lt4
        '
        Me.lt4.AutoSize = False
        Me.lt4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lt4.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lt4.Location = New System.Drawing.Point(486, 8)
        Me.lt4.Name = "lt4"
        Me.lt4.Size = New System.Drawing.Size(80, 28)
        Me.lt4.TabIndex = 4
        Me.lt4.Text = "-"
        Me.lt4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'bn4
        '
        Me.bn4.AutoSize = False
        Me.bn4.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.bn4.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.bn4.Location = New System.Drawing.Point(582, 8)
        Me.bn4.Name = "bn4"
        Me.bn4.Size = New System.Drawing.Size(128, 28)
        Me.bn4.TabIndex = 5
        Me.bn4.Text = "-"
        Me.bn4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rw5
        '
        Me.rw5.Controls.Add(Me.pt5)
        Me.rw5.Controls.Add(Me.st5)
        Me.rw5.Controls.Add(Me.sv5)
        Me.rw5.Controls.Add(Me.pr5)
        Me.rw5.Controls.Add(Me.lt5)
        Me.rw5.Controls.Add(Me.bn5)
        Me.rw5.BorderRadius = 12
        Me.rw5.BorderThickness = 0
        Me.rw5.FillColor = System.Drawing.Color.FromArgb(15, 26, 44)
        Me.rw5.HoverFillColor = System.Drawing.Color.FromArgb(22, 38, 62)
        Me.rw5.Location = New System.Drawing.Point(14, 570)
        Me.rw5.Name = "rw5"
        Me.rw5.Size = New System.Drawing.Size(716, 44)
        Me.rw5.TabIndex = 34
        '
        'pt5
        '
        Me.pt5.AutoSize = False
        Me.pt5.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.pt5.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.pt5.Location = New System.Drawing.Point(16, 8)
        Me.pt5.Name = "pt5"
        Me.pt5.Size = New System.Drawing.Size(70, 28)
        Me.pt5.TabIndex = 0
        Me.pt5.Text = "3306"
        Me.pt5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st5
        '
        Me.st5.AutoSize = False
        Me.st5.BackGradientColor = System.Drawing.Color.FromArgb(25, 34, 46)
        Me.st5.BorderRadius = 11
        Me.st5.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st5.ForeColor = System.Drawing.Color.FromArgb(120, 140, 168)
        Me.st5.Location = New System.Drawing.Point(102, 10)
        Me.st5.Name = "st5"
        Me.st5.Size = New System.Drawing.Size(80, 22)
        Me.st5.TabIndex = 1
        Me.st5.Text = "Closed"
        Me.st5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'sv5
        '
        Me.sv5.AutoSize = False
        Me.sv5.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.sv5.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.sv5.Location = New System.Drawing.Point(212, 8)
        Me.sv5.Name = "sv5"
        Me.sv5.Size = New System.Drawing.Size(160, 28)
        Me.sv5.TabIndex = 2
        Me.sv5.Text = "MySQL"
        Me.sv5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pr5
        '
        Me.pr5.AutoSize = False
        Me.pr5.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pr5.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.pr5.Location = New System.Drawing.Point(382, 8)
        Me.pr5.Name = "pr5"
        Me.pr5.Size = New System.Drawing.Size(90, 28)
        Me.pr5.TabIndex = 3
        Me.pr5.Text = "TCP"
        Me.pr5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lt5
        '
        Me.lt5.AutoSize = False
        Me.lt5.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lt5.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lt5.Location = New System.Drawing.Point(486, 8)
        Me.lt5.Name = "lt5"
        Me.lt5.Size = New System.Drawing.Size(80, 28)
        Me.lt5.TabIndex = 4
        Me.lt5.Text = "-"
        Me.lt5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'bn5
        '
        Me.bn5.AutoSize = False
        Me.bn5.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.bn5.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.bn5.Location = New System.Drawing.Point(582, 8)
        Me.bn5.Name = "bn5"
        Me.bn5.Size = New System.Drawing.Size(128, 28)
        Me.bn5.TabIndex = 5
        Me.bn5.Text = "-"
        Me.bn5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rw6
        '
        Me.rw6.Controls.Add(Me.pt6)
        Me.rw6.Controls.Add(Me.st6)
        Me.rw6.Controls.Add(Me.sv6)
        Me.rw6.Controls.Add(Me.pr6)
        Me.rw6.Controls.Add(Me.lt6)
        Me.rw6.Controls.Add(Me.bn6)
        Me.rw6.BorderRadius = 12
        Me.rw6.BorderThickness = 0
        Me.rw6.FillColor = System.Drawing.Color.FromArgb(15, 26, 44)
        Me.rw6.HoverFillColor = System.Drawing.Color.FromArgb(22, 38, 62)
        Me.rw6.Location = New System.Drawing.Point(14, 620)
        Me.rw6.Name = "rw6"
        Me.rw6.Size = New System.Drawing.Size(716, 44)
        Me.rw6.TabIndex = 35
        '
        'pt6
        '
        Me.pt6.AutoSize = False
        Me.pt6.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.pt6.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.pt6.Location = New System.Drawing.Point(16, 8)
        Me.pt6.Name = "pt6"
        Me.pt6.Size = New System.Drawing.Size(70, 28)
        Me.pt6.TabIndex = 0
        Me.pt6.Text = "3389"
        Me.pt6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st6
        '
        Me.st6.AutoSize = False
        Me.st6.BackGradientColor = System.Drawing.Color.FromArgb(25, 34, 46)
        Me.st6.BorderRadius = 11
        Me.st6.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st6.ForeColor = System.Drawing.Color.FromArgb(120, 140, 168)
        Me.st6.Location = New System.Drawing.Point(102, 10)
        Me.st6.Name = "st6"
        Me.st6.Size = New System.Drawing.Size(80, 22)
        Me.st6.TabIndex = 1
        Me.st6.Text = "Closed"
        Me.st6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'sv6
        '
        Me.sv6.AutoSize = False
        Me.sv6.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.sv6.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.sv6.Location = New System.Drawing.Point(212, 8)
        Me.sv6.Name = "sv6"
        Me.sv6.Size = New System.Drawing.Size(160, 28)
        Me.sv6.TabIndex = 2
        Me.sv6.Text = "RDP"
        Me.sv6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pr6
        '
        Me.pr6.AutoSize = False
        Me.pr6.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pr6.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.pr6.Location = New System.Drawing.Point(382, 8)
        Me.pr6.Name = "pr6"
        Me.pr6.Size = New System.Drawing.Size(90, 28)
        Me.pr6.TabIndex = 3
        Me.pr6.Text = "TCP"
        Me.pr6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lt6
        '
        Me.lt6.AutoSize = False
        Me.lt6.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lt6.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lt6.Location = New System.Drawing.Point(486, 8)
        Me.lt6.Name = "lt6"
        Me.lt6.Size = New System.Drawing.Size(80, 28)
        Me.lt6.TabIndex = 4
        Me.lt6.Text = "-"
        Me.lt6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'bn6
        '
        Me.bn6.AutoSize = False
        Me.bn6.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.bn6.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.bn6.Location = New System.Drawing.Point(582, 8)
        Me.bn6.Name = "bn6"
        Me.bn6.Size = New System.Drawing.Size(128, 28)
        Me.bn6.TabIndex = 5
        Me.bn6.Text = "-"
        Me.bn6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rw7
        '
        Me.rw7.Controls.Add(Me.pt7)
        Me.rw7.Controls.Add(Me.st7)
        Me.rw7.Controls.Add(Me.sv7)
        Me.rw7.Controls.Add(Me.pr7)
        Me.rw7.Controls.Add(Me.lt7)
        Me.rw7.Controls.Add(Me.bn7)
        Me.rw7.BorderRadius = 12
        Me.rw7.BorderThickness = 0
        Me.rw7.FillColor = System.Drawing.Color.FromArgb(15, 26, 44)
        Me.rw7.HoverFillColor = System.Drawing.Color.FromArgb(22, 38, 62)
        Me.rw7.Location = New System.Drawing.Point(14, 670)
        Me.rw7.Name = "rw7"
        Me.rw7.Size = New System.Drawing.Size(716, 44)
        Me.rw7.TabIndex = 36
        '
        'pt7
        '
        Me.pt7.AutoSize = False
        Me.pt7.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.pt7.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.pt7.Location = New System.Drawing.Point(16, 8)
        Me.pt7.Name = "pt7"
        Me.pt7.Size = New System.Drawing.Size(70, 28)
        Me.pt7.TabIndex = 0
        Me.pt7.Text = "5432"
        Me.pt7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st7
        '
        Me.st7.AutoSize = False
        Me.st7.BackGradientColor = System.Drawing.Color.FromArgb(15, 44, 43)
        Me.st7.BorderRadius = 11
        Me.st7.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st7.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.st7.Location = New System.Drawing.Point(102, 10)
        Me.st7.Name = "st7"
        Me.st7.Size = New System.Drawing.Size(80, 22)
        Me.st7.TabIndex = 1
        Me.st7.Text = "Open"
        Me.st7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'sv7
        '
        Me.sv7.AutoSize = False
        Me.sv7.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.sv7.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.sv7.Location = New System.Drawing.Point(212, 8)
        Me.sv7.Name = "sv7"
        Me.sv7.Size = New System.Drawing.Size(160, 28)
        Me.sv7.TabIndex = 2
        Me.sv7.Text = "PostgreSQL"
        Me.sv7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pr7
        '
        Me.pr7.AutoSize = False
        Me.pr7.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pr7.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.pr7.Location = New System.Drawing.Point(382, 8)
        Me.pr7.Name = "pr7"
        Me.pr7.Size = New System.Drawing.Size(90, 28)
        Me.pr7.TabIndex = 3
        Me.pr7.Text = "TCP"
        Me.pr7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lt7
        '
        Me.lt7.AutoSize = False
        Me.lt7.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lt7.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lt7.Location = New System.Drawing.Point(486, 8)
        Me.lt7.Name = "lt7"
        Me.lt7.Size = New System.Drawing.Size(80, 28)
        Me.lt7.TabIndex = 4
        Me.lt7.Text = "2.1 ms"
        Me.lt7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'bn7
        '
        Me.bn7.AutoSize = False
        Me.bn7.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.bn7.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.bn7.Location = New System.Drawing.Point(582, 8)
        Me.bn7.Name = "bn7"
        Me.bn7.Size = New System.Drawing.Size(128, 28)
        Me.bn7.TabIndex = 5
        Me.bn7.Text = "PostgreSQL 15"
        Me.bn7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rw8
        '
        Me.rw8.Controls.Add(Me.pt8)
        Me.rw8.Controls.Add(Me.st8)
        Me.rw8.Controls.Add(Me.sv8)
        Me.rw8.Controls.Add(Me.pr8)
        Me.rw8.Controls.Add(Me.lt8)
        Me.rw8.Controls.Add(Me.bn8)
        Me.rw8.BorderRadius = 12
        Me.rw8.BorderThickness = 0
        Me.rw8.FillColor = System.Drawing.Color.FromArgb(15, 26, 44)
        Me.rw8.HoverFillColor = System.Drawing.Color.FromArgb(22, 38, 62)
        Me.rw8.Location = New System.Drawing.Point(14, 720)
        Me.rw8.Name = "rw8"
        Me.rw8.Size = New System.Drawing.Size(716, 44)
        Me.rw8.TabIndex = 37
        '
        'pt8
        '
        Me.pt8.AutoSize = False
        Me.pt8.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.pt8.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.pt8.Location = New System.Drawing.Point(16, 8)
        Me.pt8.Name = "pt8"
        Me.pt8.Size = New System.Drawing.Size(70, 28)
        Me.pt8.TabIndex = 0
        Me.pt8.Text = "8080"
        Me.pt8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st8
        '
        Me.st8.AutoSize = False
        Me.st8.BackGradientColor = System.Drawing.Color.FromArgb(15, 44, 43)
        Me.st8.BorderRadius = 11
        Me.st8.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st8.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.st8.Location = New System.Drawing.Point(102, 10)
        Me.st8.Name = "st8"
        Me.st8.Size = New System.Drawing.Size(80, 22)
        Me.st8.TabIndex = 1
        Me.st8.Text = "Open"
        Me.st8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'sv8
        '
        Me.sv8.AutoSize = False
        Me.sv8.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.sv8.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.sv8.Location = New System.Drawing.Point(212, 8)
        Me.sv8.Name = "sv8"
        Me.sv8.Size = New System.Drawing.Size(160, 28)
        Me.sv8.TabIndex = 2
        Me.sv8.Text = "HTTP-Alt"
        Me.sv8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pr8
        '
        Me.pr8.AutoSize = False
        Me.pr8.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pr8.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.pr8.Location = New System.Drawing.Point(382, 8)
        Me.pr8.Name = "pr8"
        Me.pr8.Size = New System.Drawing.Size(90, 28)
        Me.pr8.TabIndex = 3
        Me.pr8.Text = "TCP"
        Me.pr8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lt8
        '
        Me.lt8.AutoSize = False
        Me.lt8.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lt8.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lt8.Location = New System.Drawing.Point(486, 8)
        Me.lt8.Name = "lt8"
        Me.lt8.Size = New System.Drawing.Size(80, 28)
        Me.lt8.TabIndex = 4
        Me.lt8.Text = "1.8 ms"
        Me.lt8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'bn8
        '
        Me.bn8.AutoSize = False
        Me.bn8.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.bn8.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.bn8.Location = New System.Drawing.Point(582, 8)
        Me.bn8.Name = "bn8"
        Me.bn8.Size = New System.Drawing.Size(128, 28)
        Me.bn8.TabIndex = 5
        Me.bn8.Text = "Jetty 11"
        Me.bn8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cardPing
        '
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
        Me.cardPing.BorderColor = System.Drawing.Color.FromArgb(36, 54, 82)
        Me.cardPing.BorderRadius = 16
        Me.cardPing.BorderThickness = 1
        Me.cardPing.FillColor = System.Drawing.Color.FromArgb(15, 26, 44)
        Me.cardPing.Location = New System.Drawing.Point(1006, 12)
        Me.cardPing.Name = "cardPing"
        Me.cardPing.Size = New System.Drawing.Size(378, 330)
        Me.cardPing.TabIndex = 2
        '
        'lblPingT
        '
        Me.lblPingT.AutoSize = False
        Me.lblPingT.Font = New System.Drawing.Font("Segoe UI", 12.5!, System.Drawing.FontStyle.Bold)
        Me.lblPingT.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lblPingT.Location = New System.Drawing.Point(22, 12)
        Me.lblPingT.Name = "lblPingT"
        Me.lblPingT.Size = New System.Drawing.Size(220, 26)
        Me.lblPingT.TabIndex = 0
        Me.lblPingT.Text = "Live ping  -  8.8.8.8"
        Me.lblPingT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pPing
        '
        Me.pPing.AutoSize = False
        Me.pPing.BackGradientColor = System.Drawing.Color.FromArgb(15, 44, 43)
        Me.pPing.BorderRadius = 11
        Me.pPing.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pPing.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.pPing.Location = New System.Drawing.Point(286, 14)
        Me.pPing.Name = "pPing"
        Me.pPing.Size = New System.Drawing.Size(70, 22)
        Me.pPing.TabIndex = 1
        Me.pPing.Text = "Live"
        Me.pPing.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'gaPing
        '
        Me.gaPing.Caption = "latency"
        Me.gaPing.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.gaPing.Location = New System.Drawing.Point(20, 44)
        Me.gaPing.Maximum = 200
        Me.gaPing.Minimum = 0
        Me.gaPing.Name = "gaPing"
        Me.gaPing.RoundCaps = True
        Me.gaPing.SecondaryColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.gaPing.ShowBackground = False
        Me.gaPing.Size = New System.Drawing.Size(130, 130)
        Me.gaPing.Suffix = " ms"
        Me.gaPing.TabIndex = 2
        Me.gaPing.Thickness = 11
        Me.gaPing.TrackColor = System.Drawing.Color.FromArgb(36, 54, 82)
        Me.gaPing.Value = 18
        Me.gaPing.ValueColor = System.Drawing.Color.FromArgb(52, 211, 153)
        '
        'lblPk0
        '
        Me.lblPk0.AutoSize = False
        Me.lblPk0.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPk0.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.lblPk0.Location = New System.Drawing.Point(168, 52)
        Me.lblPk0.Name = "lblPk0"
        Me.lblPk0.Size = New System.Drawing.Size(90, 24)
        Me.lblPk0.TabIndex = 3
        Me.lblPk0.Text = "Average"
        Me.lblPk0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblPv0
        '
        Me.lblPv0.AutoSize = False
        Me.lblPv0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblPv0.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lblPv0.Location = New System.Drawing.Point(254, 52)
        Me.lblPv0.Name = "lblPv0"
        Me.lblPv0.Size = New System.Drawing.Size(100, 24)
        Me.lblPv0.TabIndex = 4
        Me.lblPv0.Text = "19 ms"
        Me.lblPv0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblPk1
        '
        Me.lblPk1.AutoSize = False
        Me.lblPk1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPk1.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.lblPk1.Location = New System.Drawing.Point(168, 82)
        Me.lblPk1.Name = "lblPk1"
        Me.lblPk1.Size = New System.Drawing.Size(90, 24)
        Me.lblPk1.TabIndex = 5
        Me.lblPk1.Text = "Min / Max"
        Me.lblPk1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblPv1
        '
        Me.lblPv1.AutoSize = False
        Me.lblPv1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblPv1.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lblPv1.Location = New System.Drawing.Point(254, 82)
        Me.lblPv1.Name = "lblPv1"
        Me.lblPv1.Size = New System.Drawing.Size(100, 24)
        Me.lblPv1.TabIndex = 6
        Me.lblPv1.Text = "11 / 48 ms"
        Me.lblPv1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblPk2
        '
        Me.lblPk2.AutoSize = False
        Me.lblPk2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPk2.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.lblPk2.Location = New System.Drawing.Point(168, 112)
        Me.lblPk2.Name = "lblPk2"
        Me.lblPk2.Size = New System.Drawing.Size(90, 24)
        Me.lblPk2.TabIndex = 7
        Me.lblPk2.Text = "Jitter"
        Me.lblPk2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblPv2
        '
        Me.lblPv2.AutoSize = False
        Me.lblPv2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblPv2.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lblPv2.Location = New System.Drawing.Point(254, 112)
        Me.lblPv2.Name = "lblPv2"
        Me.lblPv2.Size = New System.Drawing.Size(100, 24)
        Me.lblPv2.TabIndex = 8
        Me.lblPv2.Text = "3.2 ms"
        Me.lblPv2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblPk3
        '
        Me.lblPk3.AutoSize = False
        Me.lblPk3.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPk3.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.lblPk3.Location = New System.Drawing.Point(168, 142)
        Me.lblPk3.Name = "lblPk3"
        Me.lblPk3.Size = New System.Drawing.Size(90, 24)
        Me.lblPk3.TabIndex = 9
        Me.lblPk3.Text = "Packet loss"
        Me.lblPk3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblPv3
        '
        Me.lblPv3.AutoSize = False
        Me.lblPv3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblPv3.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lblPv3.Location = New System.Drawing.Point(254, 142)
        Me.lblPv3.Name = "lblPv3"
        Me.lblPv3.Size = New System.Drawing.Size(100, 24)
        Me.lblPv3.TabIndex = 10
        Me.lblPv3.Text = "0 %"
        Me.lblPv3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pb0
        '
        Me.pb0.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb0.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb0.BorderRadius = 3
        Me.pb0.Location = New System.Drawing.Point(22, 196)
        Me.pb0.Maximum = 100
        Me.pb0.Minimum = 0
        Me.pb0.Name = "pb0"
        Me.pb0.Size = New System.Drawing.Size(7, 84)
        Me.pb0.TabIndex = 11
        Me.pb0.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb0.Value = 31.0!
        '
        'pb1
        '
        Me.pb1.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb1.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb1.BorderRadius = 3
        Me.pb1.Location = New System.Drawing.Point(31, 196)
        Me.pb1.Maximum = 100
        Me.pb1.Minimum = 0
        Me.pb1.Name = "pb1"
        Me.pb1.Size = New System.Drawing.Size(7, 84)
        Me.pb1.TabIndex = 12
        Me.pb1.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb1.Value = 29.0!
        '
        'pb2
        '
        Me.pb2.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb2.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb2.BorderRadius = 3
        Me.pb2.Location = New System.Drawing.Point(41, 196)
        Me.pb2.Maximum = 100
        Me.pb2.Minimum = 0
        Me.pb2.Name = "pb2"
        Me.pb2.Size = New System.Drawing.Size(7, 84)
        Me.pb2.TabIndex = 13
        Me.pb2.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb2.Value = 25.0!
        '
        'pb3
        '
        Me.pb3.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb3.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb3.BorderRadius = 3
        Me.pb3.Location = New System.Drawing.Point(51, 196)
        Me.pb3.Maximum = 100
        Me.pb3.Minimum = 0
        Me.pb3.Name = "pb3"
        Me.pb3.Size = New System.Drawing.Size(7, 84)
        Me.pb3.TabIndex = 14
        Me.pb3.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb3.Value = 24.0!
        '
        'pb4
        '
        Me.pb4.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb4.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb4.BorderRadius = 3
        Me.pb4.Location = New System.Drawing.Point(60, 196)
        Me.pb4.Maximum = 100
        Me.pb4.Minimum = 0
        Me.pb4.Name = "pb4"
        Me.pb4.Size = New System.Drawing.Size(7, 84)
        Me.pb4.TabIndex = 15
        Me.pb4.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb4.Value = 29.0!
        '
        'pb5
        '
        Me.pb5.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb5.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb5.BorderRadius = 3
        Me.pb5.Location = New System.Drawing.Point(70, 196)
        Me.pb5.Maximum = 100
        Me.pb5.Minimum = 0
        Me.pb5.Name = "pb5"
        Me.pb5.Size = New System.Drawing.Size(7, 84)
        Me.pb5.TabIndex = 16
        Me.pb5.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb5.Value = 37.0!
        '
        'pb6
        '
        Me.pb6.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb6.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb6.BorderRadius = 3
        Me.pb6.Location = New System.Drawing.Point(80, 196)
        Me.pb6.Maximum = 100
        Me.pb6.Minimum = 0
        Me.pb6.Name = "pb6"
        Me.pb6.Size = New System.Drawing.Size(7, 84)
        Me.pb6.TabIndex = 17
        Me.pb6.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb6.Value = 41.0!
        '
        'pb7
        '
        Me.pb7.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb7.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb7.BorderRadius = 3
        Me.pb7.Location = New System.Drawing.Point(89, 196)
        Me.pb7.Maximum = 100
        Me.pb7.Minimum = 0
        Me.pb7.Name = "pb7"
        Me.pb7.Size = New System.Drawing.Size(7, 84)
        Me.pb7.TabIndex = 18
        Me.pb7.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb7.Value = 36.0!
        '
        'pb8
        '
        Me.pb8.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb8.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb8.BorderRadius = 3
        Me.pb8.Location = New System.Drawing.Point(99, 196)
        Me.pb8.Maximum = 100
        Me.pb8.Minimum = 0
        Me.pb8.Name = "pb8"
        Me.pb8.Size = New System.Drawing.Size(7, 84)
        Me.pb8.TabIndex = 19
        Me.pb8.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb8.Value = 24.0!
        '
        'pb9
        '
        Me.pb9.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb9.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb9.BorderRadius = 3
        Me.pb9.Location = New System.Drawing.Point(109, 196)
        Me.pb9.Maximum = 100
        Me.pb9.Minimum = 0
        Me.pb9.Name = "pb9"
        Me.pb9.Size = New System.Drawing.Size(7, 84)
        Me.pb9.TabIndex = 20
        Me.pb9.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb9.Value = 10.0!
        '
        'pb10
        '
        Me.pb10.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb10.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb10.BorderRadius = 3
        Me.pb10.Location = New System.Drawing.Point(119, 196)
        Me.pb10.Maximum = 100
        Me.pb10.Minimum = 0
        Me.pb10.Name = "pb10"
        Me.pb10.Size = New System.Drawing.Size(7, 84)
        Me.pb10.TabIndex = 21
        Me.pb10.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb10.Value = 6.0!
        '
        'pb11
        '
        Me.pb11.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb11.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb11.BorderRadius = 3
        Me.pb11.Location = New System.Drawing.Point(128, 196)
        Me.pb11.Maximum = 100
        Me.pb11.Minimum = 0
        Me.pb11.Name = "pb11"
        Me.pb11.Size = New System.Drawing.Size(7, 84)
        Me.pb11.TabIndex = 22
        Me.pb11.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb11.Value = 6.0!
        '
        'pb12
        '
        Me.pb12.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb12.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb12.BorderRadius = 3
        Me.pb12.Location = New System.Drawing.Point(138, 196)
        Me.pb12.Maximum = 100
        Me.pb12.Minimum = 0
        Me.pb12.Name = "pb12"
        Me.pb12.Size = New System.Drawing.Size(7, 84)
        Me.pb12.TabIndex = 23
        Me.pb12.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb12.Value = 11.0!
        '
        'pb13
        '
        Me.pb13.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb13.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb13.BorderRadius = 3
        Me.pb13.Location = New System.Drawing.Point(148, 196)
        Me.pb13.Maximum = 100
        Me.pb13.Minimum = 0
        Me.pb13.Name = "pb13"
        Me.pb13.Size = New System.Drawing.Size(7, 84)
        Me.pb13.TabIndex = 24
        Me.pb13.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb13.Value = 18.0!
        '
        'pb14
        '
        Me.pb14.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb14.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb14.BorderRadius = 3
        Me.pb14.Location = New System.Drawing.Point(157, 196)
        Me.pb14.Maximum = 100
        Me.pb14.Minimum = 0
        Me.pb14.Name = "pb14"
        Me.pb14.Size = New System.Drawing.Size(7, 84)
        Me.pb14.TabIndex = 25
        Me.pb14.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb14.Value = 19.0!
        '
        'pb15
        '
        Me.pb15.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb15.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb15.BorderRadius = 3
        Me.pb15.Location = New System.Drawing.Point(167, 196)
        Me.pb15.Maximum = 100
        Me.pb15.Minimum = 0
        Me.pb15.Name = "pb15"
        Me.pb15.Size = New System.Drawing.Size(7, 84)
        Me.pb15.TabIndex = 26
        Me.pb15.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb15.Value = 15.0!
        '
        'pb16
        '
        Me.pb16.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb16.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb16.BorderRadius = 3
        Me.pb16.Location = New System.Drawing.Point(177, 196)
        Me.pb16.Maximum = 100
        Me.pb16.Minimum = 0
        Me.pb16.Name = "pb16"
        Me.pb16.Size = New System.Drawing.Size(7, 84)
        Me.pb16.TabIndex = 27
        Me.pb16.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb16.Value = 12.0!
        '
        'pb17
        '
        Me.pb17.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb17.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb17.BorderRadius = 3
        Me.pb17.Location = New System.Drawing.Point(186, 196)
        Me.pb17.Maximum = 100
        Me.pb17.Minimum = 0
        Me.pb17.Name = "pb17"
        Me.pb17.Size = New System.Drawing.Size(7, 84)
        Me.pb17.TabIndex = 28
        Me.pb17.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb17.Value = 15.0!
        '
        'pb18
        '
        Me.pb18.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb18.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb18.BorderRadius = 3
        Me.pb18.Location = New System.Drawing.Point(196, 196)
        Me.pb18.Maximum = 100
        Me.pb18.Minimum = 0
        Me.pb18.Name = "pb18"
        Me.pb18.Size = New System.Drawing.Size(7, 84)
        Me.pb18.TabIndex = 29
        Me.pb18.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb18.Value = 25.0!
        '
        'pb19
        '
        Me.pb19.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb19.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb19.BorderRadius = 3
        Me.pb19.Location = New System.Drawing.Point(206, 196)
        Me.pb19.Maximum = 100
        Me.pb19.Minimum = 0
        Me.pb19.Name = "pb19"
        Me.pb19.Size = New System.Drawing.Size(7, 84)
        Me.pb19.TabIndex = 30
        Me.pb19.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb19.Value = 38.0!
        '
        'pb20
        '
        Me.pb20.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb20.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb20.BorderRadius = 3
        Me.pb20.Location = New System.Drawing.Point(216, 196)
        Me.pb20.Maximum = 100
        Me.pb20.Minimum = 0
        Me.pb20.Name = "pb20"
        Me.pb20.Size = New System.Drawing.Size(7, 84)
        Me.pb20.TabIndex = 31
        Me.pb20.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb20.Value = 45.0!
        '
        'pb21
        '
        Me.pb21.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb21.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb21.BorderRadius = 3
        Me.pb21.Location = New System.Drawing.Point(225, 196)
        Me.pb21.Maximum = 100
        Me.pb21.Minimum = 0
        Me.pb21.Name = "pb21"
        Me.pb21.Size = New System.Drawing.Size(7, 84)
        Me.pb21.TabIndex = 32
        Me.pb21.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb21.Value = 43.0!
        '
        'pb22
        '
        Me.pb22.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb22.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb22.BorderRadius = 3
        Me.pb22.Location = New System.Drawing.Point(235, 196)
        Me.pb22.Maximum = 100
        Me.pb22.Minimum = 0
        Me.pb22.Name = "pb22"
        Me.pb22.Size = New System.Drawing.Size(7, 84)
        Me.pb22.TabIndex = 33
        Me.pb22.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb22.Value = 33.0!
        '
        'pb23
        '
        Me.pb23.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb23.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb23.BorderRadius = 3
        Me.pb23.Location = New System.Drawing.Point(245, 196)
        Me.pb23.Maximum = 100
        Me.pb23.Minimum = 0
        Me.pb23.Name = "pb23"
        Me.pb23.Size = New System.Drawing.Size(7, 84)
        Me.pb23.TabIndex = 34
        Me.pb23.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb23.Value = 21.0!
        '
        'pb24
        '
        Me.pb24.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb24.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb24.BorderRadius = 3
        Me.pb24.Location = New System.Drawing.Point(254, 196)
        Me.pb24.Maximum = 100
        Me.pb24.Minimum = 0
        Me.pb24.Name = "pb24"
        Me.pb24.Size = New System.Drawing.Size(7, 84)
        Me.pb24.TabIndex = 35
        Me.pb24.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb24.Value = 15.0!
        '
        'pb25
        '
        Me.pb25.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb25.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb25.BorderRadius = 3
        Me.pb25.Location = New System.Drawing.Point(264, 196)
        Me.pb25.Maximum = 100
        Me.pb25.Minimum = 0
        Me.pb25.Name = "pb25"
        Me.pb25.Size = New System.Drawing.Size(7, 84)
        Me.pb25.TabIndex = 36
        Me.pb25.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb25.Value = 15.0!
        '
        'pb26
        '
        Me.pb26.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb26.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb26.BorderRadius = 3
        Me.pb26.Location = New System.Drawing.Point(274, 196)
        Me.pb26.Maximum = 100
        Me.pb26.Minimum = 0
        Me.pb26.Name = "pb26"
        Me.pb26.Size = New System.Drawing.Size(7, 84)
        Me.pb26.TabIndex = 37
        Me.pb26.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb26.Value = 19.0!
        '
        'pb27
        '
        Me.pb27.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb27.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb27.BorderRadius = 3
        Me.pb27.Location = New System.Drawing.Point(283, 196)
        Me.pb27.Maximum = 100
        Me.pb27.Minimum = 0
        Me.pb27.Name = "pb27"
        Me.pb27.Size = New System.Drawing.Size(7, 84)
        Me.pb27.TabIndex = 38
        Me.pb27.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb27.Value = 20.0!
        '
        'pb28
        '
        Me.pb28.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb28.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb28.BorderRadius = 3
        Me.pb28.Location = New System.Drawing.Point(293, 196)
        Me.pb28.Maximum = 100
        Me.pb28.Minimum = 0
        Me.pb28.Name = "pb28"
        Me.pb28.Size = New System.Drawing.Size(7, 84)
        Me.pb28.TabIndex = 39
        Me.pb28.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb28.Value = 15.0!
        '
        'pb29
        '
        Me.pb29.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb29.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb29.BorderRadius = 3
        Me.pb29.Location = New System.Drawing.Point(303, 196)
        Me.pb29.Maximum = 100
        Me.pb29.Minimum = 0
        Me.pb29.Name = "pb29"
        Me.pb29.Size = New System.Drawing.Size(7, 84)
        Me.pb29.TabIndex = 40
        Me.pb29.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb29.Value = 7.0!
        '
        'pb30
        '
        Me.pb30.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb30.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb30.BorderRadius = 3
        Me.pb30.Location = New System.Drawing.Point(313, 196)
        Me.pb30.Maximum = 100
        Me.pb30.Minimum = 0
        Me.pb30.Name = "pb30"
        Me.pb30.Size = New System.Drawing.Size(7, 84)
        Me.pb30.TabIndex = 41
        Me.pb30.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb30.Value = 6.0!
        '
        'pb31
        '
        Me.pb31.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb31.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb31.BorderRadius = 3
        Me.pb31.Location = New System.Drawing.Point(322, 196)
        Me.pb31.Maximum = 100
        Me.pb31.Minimum = 0
        Me.pb31.Name = "pb31"
        Me.pb31.Size = New System.Drawing.Size(7, 84)
        Me.pb31.TabIndex = 42
        Me.pb31.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb31.Value = 6.0!
        '
        'pb32
        '
        Me.pb32.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb32.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb32.BorderRadius = 3
        Me.pb32.Location = New System.Drawing.Point(332, 196)
        Me.pb32.Maximum = 100
        Me.pb32.Minimum = 0
        Me.pb32.Name = "pb32"
        Me.pb32.Size = New System.Drawing.Size(7, 84)
        Me.pb32.TabIndex = 43
        Me.pb32.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb32.Value = 15.0!
        '
        'pb33
        '
        Me.pb33.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb33.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb33.BorderRadius = 3
        Me.pb33.Location = New System.Drawing.Point(342, 196)
        Me.pb33.Maximum = 100
        Me.pb33.Minimum = 0
        Me.pb33.Name = "pb33"
        Me.pb33.Size = New System.Drawing.Size(7, 84)
        Me.pb33.TabIndex = 44
        Me.pb33.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb33.Value = 29.0!
        '
        'pb34
        '
        Me.pb34.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb34.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb34.BorderRadius = 3
        Me.pb34.Location = New System.Drawing.Point(351, 196)
        Me.pb34.Maximum = 100
        Me.pb34.Minimum = 0
        Me.pb34.Name = "pb34"
        Me.pb34.Size = New System.Drawing.Size(7, 84)
        Me.pb34.TabIndex = 45
        Me.pb34.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb34.Value = 38.0!
        '
        'pb35
        '
        Me.pb35.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb35.BarGradientColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pb35.BorderRadius = 3
        Me.pb35.Location = New System.Drawing.Point(361, 196)
        Me.pb35.Maximum = 100
        Me.pb35.Minimum = 0
        Me.pb35.Name = "pb35"
        Me.pb35.Size = New System.Drawing.Size(7, 84)
        Me.pb35.TabIndex = 46
        Me.pb35.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pb35.Value = 39.0!
        '
        'lblPg
        '
        Me.lblPg.AutoSize = False
        Me.lblPg.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblPg.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.lblPg.Location = New System.Drawing.Point(22, 288)
        Me.lblPg.Name = "lblPg"
        Me.lblPg.Size = New System.Drawing.Size(334, 18)
        Me.lblPg.TabIndex = 47
        Me.lblPg.Text = "Last 36 replies"
        Me.lblPg.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cardInfo
        '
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
        Me.cardInfo.BorderColor = System.Drawing.Color.FromArgb(36, 54, 82)
        Me.cardInfo.BorderRadius = 16
        Me.cardInfo.BorderThickness = 1
        Me.cardInfo.FillColor = System.Drawing.Color.FromArgb(15, 26, 44)
        Me.cardInfo.Location = New System.Drawing.Point(1006, 358)
        Me.cardInfo.Name = "cardInfo"
        Me.cardInfo.Size = New System.Drawing.Size(378, 228)
        Me.cardInfo.TabIndex = 3
        '
        'lblInfoT
        '
        Me.lblInfoT.AutoSize = False
        Me.lblInfoT.Font = New System.Drawing.Font("Segoe UI", 12.5!, System.Drawing.FontStyle.Bold)
        Me.lblInfoT.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lblInfoT.Location = New System.Drawing.Point(22, 12)
        Me.lblInfoT.Name = "lblInfoT"
        Me.lblInfoT.Size = New System.Drawing.Size(220, 26)
        Me.lblInfoT.TabIndex = 0
        Me.lblInfoT.Text = "This connection"
        Me.lblInfoT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblIk0
        '
        Me.lblIk0.AutoSize = False
        Me.lblIk0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblIk0.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.lblIk0.Location = New System.Drawing.Point(22, 46)
        Me.lblIk0.Name = "lblIk0"
        Me.lblIk0.Size = New System.Drawing.Size(100, 26)
        Me.lblIk0.TabIndex = 1
        Me.lblIk0.Text = "IP address"
        Me.lblIk0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblIv0
        '
        Me.lblIv0.AutoSize = False
        Me.lblIv0.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblIv0.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lblIv0.Location = New System.Drawing.Point(130, 46)
        Me.lblIv0.Name = "lblIv0"
        Me.lblIv0.Size = New System.Drawing.Size(226, 26)
        Me.lblIv0.TabIndex = 2
        Me.lblIv0.Text = "192.168.1.14"
        Me.lblIv0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblIk1
        '
        Me.lblIk1.AutoSize = False
        Me.lblIk1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblIk1.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.lblIk1.Location = New System.Drawing.Point(22, 80)
        Me.lblIk1.Name = "lblIk1"
        Me.lblIk1.Size = New System.Drawing.Size(100, 26)
        Me.lblIk1.TabIndex = 3
        Me.lblIk1.Text = "Gateway"
        Me.lblIk1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblIv1
        '
        Me.lblIv1.AutoSize = False
        Me.lblIv1.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblIv1.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lblIv1.Location = New System.Drawing.Point(130, 80)
        Me.lblIv1.Name = "lblIv1"
        Me.lblIv1.Size = New System.Drawing.Size(226, 26)
        Me.lblIv1.TabIndex = 4
        Me.lblIv1.Text = "192.168.1.1"
        Me.lblIv1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblIk2
        '
        Me.lblIk2.AutoSize = False
        Me.lblIk2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblIk2.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.lblIk2.Location = New System.Drawing.Point(22, 114)
        Me.lblIk2.Name = "lblIk2"
        Me.lblIk2.Size = New System.Drawing.Size(100, 26)
        Me.lblIk2.TabIndex = 5
        Me.lblIk2.Text = "DNS"
        Me.lblIk2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblIv2
        '
        Me.lblIv2.AutoSize = False
        Me.lblIv2.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblIv2.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lblIv2.Location = New System.Drawing.Point(130, 114)
        Me.lblIv2.Name = "lblIv2"
        Me.lblIv2.Size = New System.Drawing.Size(226, 26)
        Me.lblIv2.TabIndex = 6
        Me.lblIv2.Text = "1.1.1.1  /  8.8.8.8"
        Me.lblIv2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblIk3
        '
        Me.lblIk3.AutoSize = False
        Me.lblIk3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblIk3.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.lblIk3.Location = New System.Drawing.Point(22, 148)
        Me.lblIk3.Name = "lblIk3"
        Me.lblIk3.Size = New System.Drawing.Size(100, 26)
        Me.lblIk3.TabIndex = 7
        Me.lblIk3.Text = "MAC"
        Me.lblIk3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblIv3
        '
        Me.lblIv3.AutoSize = False
        Me.lblIv3.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblIv3.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lblIv3.Location = New System.Drawing.Point(130, 148)
        Me.lblIv3.Name = "lblIv3"
        Me.lblIv3.Size = New System.Drawing.Size(226, 26)
        Me.lblIv3.TabIndex = 8
        Me.lblIv3.Text = "3C:22:FB:9A:51:07"
        Me.lblIv3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblIk4
        '
        Me.lblIk4.AutoSize = False
        Me.lblIk4.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblIk4.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.lblIk4.Location = New System.Drawing.Point(22, 182)
        Me.lblIk4.Name = "lblIk4"
        Me.lblIk4.Size = New System.Drawing.Size(100, 26)
        Me.lblIk4.TabIndex = 9
        Me.lblIk4.Text = "Public IP"
        Me.lblIk4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblIv4
        '
        Me.lblIv4.AutoSize = False
        Me.lblIv4.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblIv4.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lblIv4.Location = New System.Drawing.Point(130, 182)
        Me.lblIv4.Name = "lblIv4"
        Me.lblIv4.Size = New System.Drawing.Size(226, 26)
        Me.lblIv4.TabIndex = 10
        Me.lblIv4.Text = "84.235.12.201"
        Me.lblIv4.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'cardTraf
        '
        Me.cardTraf.Controls.Add(Me.lblTrT)
        Me.cardTraf.Controls.Add(Me.lblTr0)
        Me.cardTraf.Controls.Add(Me.lblTv0)
        Me.cardTraf.Controls.Add(Me.pbTr0)
        Me.cardTraf.Controls.Add(Me.lblTr1)
        Me.cardTraf.Controls.Add(Me.lblTv1)
        Me.cardTraf.Controls.Add(Me.pbTr1)
        Me.cardTraf.Controls.Add(Me.lblTrF)
        Me.cardTraf.BorderColor = System.Drawing.Color.FromArgb(36, 54, 82)
        Me.cardTraf.BorderRadius = 16
        Me.cardTraf.BorderThickness = 1
        Me.cardTraf.FillColor = System.Drawing.Color.FromArgb(15, 26, 44)
        Me.cardTraf.Location = New System.Drawing.Point(1006, 602)
        Me.cardTraf.Name = "cardTraf"
        Me.cardTraf.Size = New System.Drawing.Size(378, 190)
        Me.cardTraf.TabIndex = 4
        '
        'lblTrT
        '
        Me.lblTrT.AutoSize = False
        Me.lblTrT.Font = New System.Drawing.Font("Segoe UI", 12.5!, System.Drawing.FontStyle.Bold)
        Me.lblTrT.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lblTrT.Location = New System.Drawing.Point(22, 12)
        Me.lblTrT.Name = "lblTrT"
        Me.lblTrT.Size = New System.Drawing.Size(220, 26)
        Me.lblTrT.TabIndex = 0
        Me.lblTrT.Text = "Traffic"
        Me.lblTrT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblTr0
        '
        Me.lblTr0.AutoSize = False
        Me.lblTr0.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblTr0.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lblTr0.Location = New System.Drawing.Point(22, 50)
        Me.lblTr0.Name = "lblTr0"
        Me.lblTr0.Size = New System.Drawing.Size(90, 24)
        Me.lblTr0.TabIndex = 1
        Me.lblTr0.Text = "Download"
        Me.lblTr0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblTv0
        '
        Me.lblTv0.AutoSize = False
        Me.lblTv0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblTv0.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lblTv0.Location = New System.Drawing.Point(252, 50)
        Me.lblTv0.Name = "lblTv0"
        Me.lblTv0.Size = New System.Drawing.Size(104, 24)
        Me.lblTv0.TabIndex = 2
        Me.lblTv0.Text = "248 Mbps"
        Me.lblTv0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pbTr0
        '
        Me.pbTr0.BarColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pbTr0.BarGradientColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.pbTr0.BorderRadius = 6
        Me.pbTr0.Location = New System.Drawing.Point(22, 78)
        Me.pbTr0.Name = "pbTr0"
        Me.pbTr0.Shimmer = True
        Me.pbTr0.Size = New System.Drawing.Size(334, 12)
        Me.pbTr0.TabIndex = 3
        Me.pbTr0.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pbTr0.Value = 72.0!
        '
        'lblTr1
        '
        Me.lblTr1.AutoSize = False
        Me.lblTr1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblTr1.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lblTr1.Location = New System.Drawing.Point(22, 100)
        Me.lblTr1.Name = "lblTr1"
        Me.lblTr1.Size = New System.Drawing.Size(90, 24)
        Me.lblTr1.TabIndex = 4
        Me.lblTr1.Text = "Upload"
        Me.lblTr1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblTv1
        '
        Me.lblTv1.AutoSize = False
        Me.lblTv1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblTv1.ForeColor = System.Drawing.Color.FromArgb(236, 244, 250)
        Me.lblTv1.Location = New System.Drawing.Point(252, 100)
        Me.lblTv1.Name = "lblTv1"
        Me.lblTv1.Size = New System.Drawing.Size(104, 24)
        Me.lblTv1.TabIndex = 5
        Me.lblTv1.Text = "46 Mbps"
        Me.lblTv1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pbTr1
        '
        Me.pbTr1.BarColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.pbTr1.BarGradientColor = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.pbTr1.BorderRadius = 6
        Me.pbTr1.Location = New System.Drawing.Point(22, 128)
        Me.pbTr1.Name = "pbTr1"
        Me.pbTr1.Shimmer = True
        Me.pbTr1.Size = New System.Drawing.Size(334, 12)
        Me.pbTr1.TabIndex = 6
        Me.pbTr1.TrackColor = System.Drawing.Color.FromArgb(24, 40, 66)
        Me.pbTr1.Value = 34.0!
        '
        'lblTrF
        '
        Me.lblTrF.AutoSize = False
        Me.lblTrF.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTrF.ForeColor = System.Drawing.Color.FromArgb(130, 152, 176)
        Me.lblTrF.Location = New System.Drawing.Point(22, 152)
        Me.lblTrF.Name = "lblTrF"
        Me.lblTrF.Size = New System.Drawing.Size(334, 20)
        Me.lblTrF.TabIndex = 7
        Me.lblTrF.Text = "Session total  -  3.4 GB down  /  412 MB up"
        Me.lblTrF.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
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
        'FormNetTools
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(8, 16, 28)
        Me.ClientSize = New System.Drawing.Size(1400, 860)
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