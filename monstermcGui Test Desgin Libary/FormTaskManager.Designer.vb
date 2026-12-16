' monstermcGui Test Desgin Libary - Design 09: "Task Manager" (dark, frameless, no theme frame)
' Window chrome is built from standalone components: MGradientPanel + MPanel header + MControlBox + MShadowForm + MResizeForm + MDragControl + MCloseForm.
' Add a Form named FormTaskManager and replace its Designer file with this one.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormTaskManager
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
        Me.txtSearch = New monstermcGuiDll.MTextBox()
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
        Me.navSet = New monstermcGuiDll.MGradientButton()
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
        Me.pr9 = New monstermcGuiDll.MPanel()
        Me.av9 = New monstermcGuiDll.MCircleButton()
        Me.nm9 = New monstermcGuiDll.MLabel()
        Me.st9 = New monstermcGuiDll.MLabel()
        Me.cc9 = New monstermcGuiDll.MLabel()
        Me.cm9 = New monstermcGuiDll.MLabel()
        Me.cd9 = New monstermcGuiDll.MLabel()
        Me.cn9 = New monstermcGuiDll.MLabel()
        Me.pr10 = New monstermcGuiDll.MPanel()
        Me.av10 = New monstermcGuiDll.MCircleButton()
        Me.nm10 = New monstermcGuiDll.MLabel()
        Me.st10 = New monstermcGuiDll.MLabel()
        Me.cc10 = New monstermcGuiDll.MLabel()
        Me.cm10 = New monstermcGuiDll.MLabel()
        Me.cd10 = New monstermcGuiDll.MLabel()
        Me.cn10 = New monstermcGuiDll.MLabel()
        Me.cardPerf = New monstermcGuiDll.MPanel()
        Me.lblPerfT = New monstermcGuiDll.MLabel()
        Me.lblCpuM = New monstermcGuiDll.MLabel()
        Me.gaCpu = New monstermcGuiDll.MRadialGauge()
        Me.lblSpd = New monstermcGuiDll.MLabel()
        Me.lblSpd2 = New monstermcGuiDll.MLabel()
        Me.lblProcN = New monstermcGuiDll.MLabel()
        Me.lblProcN2 = New monstermcGuiDll.MLabel()
        Me.gb0 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb1 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb2 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb3 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb4 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb5 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb6 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb7 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb8 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb9 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb10 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb11 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb12 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb13 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb14 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb15 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb16 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb17 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb18 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb19 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb20 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb21 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb22 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb23 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb24 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb25 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb26 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb27 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb28 = New monstermcGuiDll.MVerticalProgressBar()
        Me.gb29 = New monstermcGuiDll.MVerticalProgressBar()
        Me.lblGr = New monstermcGuiDll.MLabel()
        Me.lblRs0 = New monstermcGuiDll.MLabel()
        Me.pbRs0 = New monstermcGuiDll.MProgressBar()
        Me.lblRs1 = New monstermcGuiDll.MLabel()
        Me.pbRs1 = New monstermcGuiDll.MProgressBar()
        Me.lblRs2 = New monstermcGuiDll.MLabel()
        Me.pbRs2 = New monstermcGuiDll.MProgressBar()
        Me.cardSel = New monstermcGuiDll.MPanel()
        Me.lblSelT = New monstermcGuiDll.MLabel()
        Me.plSelHi = New monstermcGuiDll.MLabel()
        Me.lblK0 = New monstermcGuiDll.MLabel()
        Me.lblV0 = New monstermcGuiDll.MLabel()
        Me.lblK1 = New monstermcGuiDll.MLabel()
        Me.lblV1 = New monstermcGuiDll.MLabel()
        Me.lblK2 = New monstermcGuiDll.MLabel()
        Me.lblV2 = New monstermcGuiDll.MLabel()
        Me.lblK3 = New monstermcGuiDll.MLabel()
        Me.lblV3 = New monstermcGuiDll.MLabel()
        Me.lblK4 = New monstermcGuiDll.MLabel()
        Me.lblV4 = New monstermcGuiDll.MLabel()
        Me.sepSel = New monstermcGuiDll.MHSeparator()
        Me.chkTop = New monstermcGuiDll.MCheckBox()
        Me.lblEff = New monstermcGuiDll.MLabel()
        Me.swEff = New monstermcGuiDll.MToggleSwitch()
        Me.btnEnd2 = New monstermcGuiDll.MGradientButton()
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.bg.SuspendLayout()
        Me.header.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.rail.SuspendLayout()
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
        Me.pr9.SuspendLayout()
        Me.pr10.SuspendLayout()
        Me.cardPerf.SuspendLayout()
        Me.cardSel.SuspendLayout()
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
        Me.bg.Size = New System.Drawing.Size(1360, 820)
        Me.bg.StartColor = System.Drawing.Color.FromArgb(20, 22, 28)
        Me.bg.TabIndex = 0
        '
        'header
        '
        Me.header.Controls.Add(Me.avBrand)
        Me.header.Controls.Add(Me.lblBrand)
        Me.header.Controls.Add(Me.txtSearch)
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.BorderRadius = 0
        Me.header.BorderThickness = 0
        Me.header.Elevation = 2
        Me.header.FillColor = System.Drawing.Color.FromArgb(26, 28, 36)
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.ShadowSize = 8
        Me.header.ShowShadow = True
        Me.header.Size = New System.Drawing.Size(1360, 56)
        Me.header.TabIndex = 0
        '
        'avBrand
        '
        Me.avBrand.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.avBrand.ForeColor = System.Drawing.Color.White
        Me.avBrand.Location = New System.Drawing.Point(20, 6)
        Me.avBrand.Name = "avBrand"
        Me.avBrand.PlaceholderColor = System.Drawing.Color.FromArgb(44, 48, 60)
        Me.avBrand.RingColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.avBrand.RingColor2 = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.avBrand.RingThickness = 2
        Me.avBrand.Size = New System.Drawing.Size(44, 44)
        Me.avBrand.TabIndex = 0
        Me.avBrand.Text = "TM"
        '
        'lblBrand
        '
        Me.lblBrand.AutoSize = False
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblBrand.Location = New System.Drawing.Point(76, 10)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Size = New System.Drawing.Size(200, 36)
        Me.lblBrand.TabIndex = 1
        Me.lblBrand.Text = "Task Manager"
        Me.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtSearch
        '
        Me.txtSearch.CornerRadius = 19
        Me.txtSearch.FillColor = System.Drawing.Color.FromArgb(40, 44, 56)
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtSearch.LeftIcon = monstermcGuiDll.MTextIcon.Search
        Me.txtSearch.Location = New System.Drawing.Point(420, 9)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.PlaceholderText = "Type a name, publisher or PID to search"
        Me.txtSearch.Preset = monstermcGuiDll.MTextBoxPreset.Dark
        Me.txtSearch.ShowClearButton = True
        Me.txtSearch.Size = New System.Drawing.Size(460, 38)
        Me.txtSearch.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtSearch.TabIndex = 2
        '
        'ctlBox
        '
        Me.ctlBox.BoxStyle = monstermcGuiDll.MControlBoxStyle.Circles
        Me.ctlBox.Location = New System.Drawing.Point(1210, 8)
        Me.ctlBox.Name = "ctlBox"
        Me.ctlBox.ShowMaximize = False
        Me.ctlBox.Size = New System.Drawing.Size(140, 40)
        Me.ctlBox.TabIndex = 3
        '
        'pnlRoot
        '
        Me.pnlRoot.Controls.Add(Me.rail)
        Me.pnlRoot.Controls.Add(Me.cardProc)
        Me.pnlRoot.Controls.Add(Me.cardPerf)
        Me.pnlRoot.Controls.Add(Me.cardSel)
        Me.pnlRoot.BorderRadius = 0
        Me.pnlRoot.FillColor = System.Drawing.Color.Transparent
        Me.pnlRoot.Location = New System.Drawing.Point(0, 56)
        Me.pnlRoot.Name = "pnlRoot"
        Me.pnlRoot.Size = New System.Drawing.Size(1360, 764)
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
        Me.rail.Controls.Add(Me.navSet)
        Me.rail.BorderRadius = 0
        Me.rail.BorderThickness = 0
        Me.rail.FillColor = System.Drawing.Color.FromArgb(26, 28, 36)
        Me.rail.Location = New System.Drawing.Point(0, 0)
        Me.rail.Name = "rail"
        Me.rail.Size = New System.Drawing.Size(200, 764)
        Me.rail.TabIndex = 0
        '
        'nav0
        '
        Me.nav0.BorderRadius = 12
        Me.nav0.FillColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.nav0.FillColor2 = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.nav0.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nav0.ForeColor = System.Drawing.Color.FromArgb(18, 30, 10)
        Me.nav0.HoverColor = System.Drawing.Color.FromArgb(190, 242, 100)
        Me.nav0.HoverColor2 = System.Drawing.Color.FromArgb(74, 222, 128)
        Me.nav0.Location = New System.Drawing.Point(12, 16)
        Me.nav0.Name = "nav0"
        Me.nav0.PressedColor = System.Drawing.Color.FromArgb(110, 180, 20)
        Me.nav0.PressedColor2 = System.Drawing.Color.FromArgb(22, 150, 70)
        Me.nav0.Size = New System.Drawing.Size(176, 42)
        Me.nav0.TabIndex = 0
        Me.nav0.Text = "   Processes"
        Me.nav0.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav1
        '
        Me.nav1.BorderRadius = 12
        Me.nav1.FillColor = System.Drawing.Color.FromArgb(26, 28, 36)
        Me.nav1.FillColor2 = System.Drawing.Color.FromArgb(26, 28, 36)
        Me.nav1.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav1.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.nav1.HoverColor = System.Drawing.Color.FromArgb(44, 48, 62)
        Me.nav1.HoverColor2 = System.Drawing.Color.FromArgb(44, 48, 62)
        Me.nav1.Location = New System.Drawing.Point(12, 66)
        Me.nav1.Name = "nav1"
        Me.nav1.PressedColor = System.Drawing.Color.FromArgb(36, 38, 50)
        Me.nav1.PressedColor2 = System.Drawing.Color.FromArgb(36, 38, 50)
        Me.nav1.Size = New System.Drawing.Size(176, 42)
        Me.nav1.TabIndex = 1
        Me.nav1.Text = "   Performance"
        Me.nav1.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav2
        '
        Me.nav2.BorderRadius = 12
        Me.nav2.FillColor = System.Drawing.Color.FromArgb(26, 28, 36)
        Me.nav2.FillColor2 = System.Drawing.Color.FromArgb(26, 28, 36)
        Me.nav2.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav2.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.nav2.HoverColor = System.Drawing.Color.FromArgb(44, 48, 62)
        Me.nav2.HoverColor2 = System.Drawing.Color.FromArgb(44, 48, 62)
        Me.nav2.Location = New System.Drawing.Point(12, 116)
        Me.nav2.Name = "nav2"
        Me.nav2.PressedColor = System.Drawing.Color.FromArgb(36, 38, 50)
        Me.nav2.PressedColor2 = System.Drawing.Color.FromArgb(36, 38, 50)
        Me.nav2.Size = New System.Drawing.Size(176, 42)
        Me.nav2.TabIndex = 2
        Me.nav2.Text = "   App history"
        Me.nav2.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav3
        '
        Me.nav3.BorderRadius = 12
        Me.nav3.FillColor = System.Drawing.Color.FromArgb(26, 28, 36)
        Me.nav3.FillColor2 = System.Drawing.Color.FromArgb(26, 28, 36)
        Me.nav3.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav3.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.nav3.HoverColor = System.Drawing.Color.FromArgb(44, 48, 62)
        Me.nav3.HoverColor2 = System.Drawing.Color.FromArgb(44, 48, 62)
        Me.nav3.Location = New System.Drawing.Point(12, 166)
        Me.nav3.Name = "nav3"
        Me.nav3.PressedColor = System.Drawing.Color.FromArgb(36, 38, 50)
        Me.nav3.PressedColor2 = System.Drawing.Color.FromArgb(36, 38, 50)
        Me.nav3.Size = New System.Drawing.Size(176, 42)
        Me.nav3.TabIndex = 3
        Me.nav3.Text = "   Startup apps"
        Me.nav3.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav4
        '
        Me.nav4.BorderRadius = 12
        Me.nav4.FillColor = System.Drawing.Color.FromArgb(26, 28, 36)
        Me.nav4.FillColor2 = System.Drawing.Color.FromArgb(26, 28, 36)
        Me.nav4.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav4.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.nav4.HoverColor = System.Drawing.Color.FromArgb(44, 48, 62)
        Me.nav4.HoverColor2 = System.Drawing.Color.FromArgb(44, 48, 62)
        Me.nav4.Location = New System.Drawing.Point(12, 216)
        Me.nav4.Name = "nav4"
        Me.nav4.PressedColor = System.Drawing.Color.FromArgb(36, 38, 50)
        Me.nav4.PressedColor2 = System.Drawing.Color.FromArgb(36, 38, 50)
        Me.nav4.Size = New System.Drawing.Size(176, 42)
        Me.nav4.TabIndex = 4
        Me.nav4.Text = "   Users"
        Me.nav4.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav5
        '
        Me.nav5.BorderRadius = 12
        Me.nav5.FillColor = System.Drawing.Color.FromArgb(26, 28, 36)
        Me.nav5.FillColor2 = System.Drawing.Color.FromArgb(26, 28, 36)
        Me.nav5.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav5.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.nav5.HoverColor = System.Drawing.Color.FromArgb(44, 48, 62)
        Me.nav5.HoverColor2 = System.Drawing.Color.FromArgb(44, 48, 62)
        Me.nav5.Location = New System.Drawing.Point(12, 266)
        Me.nav5.Name = "nav5"
        Me.nav5.PressedColor = System.Drawing.Color.FromArgb(36, 38, 50)
        Me.nav5.PressedColor2 = System.Drawing.Color.FromArgb(36, 38, 50)
        Me.nav5.Size = New System.Drawing.Size(176, 42)
        Me.nav5.TabIndex = 5
        Me.nav5.Text = "   Details"
        Me.nav5.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav6
        '
        Me.nav6.BorderRadius = 12
        Me.nav6.FillColor = System.Drawing.Color.FromArgb(26, 28, 36)
        Me.nav6.FillColor2 = System.Drawing.Color.FromArgb(26, 28, 36)
        Me.nav6.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav6.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.nav6.HoverColor = System.Drawing.Color.FromArgb(44, 48, 62)
        Me.nav6.HoverColor2 = System.Drawing.Color.FromArgb(44, 48, 62)
        Me.nav6.Location = New System.Drawing.Point(12, 316)
        Me.nav6.Name = "nav6"
        Me.nav6.PressedColor = System.Drawing.Color.FromArgb(36, 38, 50)
        Me.nav6.PressedColor2 = System.Drawing.Color.FromArgb(36, 38, 50)
        Me.nav6.Size = New System.Drawing.Size(176, 42)
        Me.nav6.TabIndex = 6
        Me.nav6.Text = "   Services"
        Me.nav6.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'navSet
        '
        Me.navSet.BorderRadius = 12
        Me.navSet.FillColor = System.Drawing.Color.FromArgb(26, 28, 36)
        Me.navSet.FillColor2 = System.Drawing.Color.FromArgb(26, 28, 36)
        Me.navSet.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.navSet.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.navSet.HoverColor = System.Drawing.Color.FromArgb(44, 48, 62)
        Me.navSet.HoverColor2 = System.Drawing.Color.FromArgb(44, 48, 62)
        Me.navSet.Location = New System.Drawing.Point(12, 700)
        Me.navSet.Name = "navSet"
        Me.navSet.PressedColor = System.Drawing.Color.FromArgb(36, 38, 50)
        Me.navSet.PressedColor2 = System.Drawing.Color.FromArgb(36, 38, 50)
        Me.navSet.Size = New System.Drawing.Size(176, 42)
        Me.navSet.TabIndex = 7
        Me.navSet.Text = "   Settings"
        Me.navSet.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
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
        Me.cardProc.Controls.Add(Me.pr9)
        Me.cardProc.Controls.Add(Me.pr10)
        Me.cardProc.BorderColor = System.Drawing.Color.FromArgb(52, 56, 70)
        Me.cardProc.BorderRadius = 16
        Me.cardProc.BorderThickness = 1
        Me.cardProc.FillColor = System.Drawing.Color.FromArgb(31, 34, 43)
        Me.cardProc.Location = New System.Drawing.Point(216, 12)
        Me.cardProc.Name = "cardProc"
        Me.cardProc.Size = New System.Drawing.Size(808, 740)
        Me.cardProc.TabIndex = 1
        '
        'lblProcT
        '
        Me.lblProcT.AutoSize = False
        Me.lblProcT.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblProcT.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.lblProcT.Location = New System.Drawing.Point(22, 12)
        Me.lblProcT.Name = "lblProcT"
        Me.lblProcT.Size = New System.Drawing.Size(200, 32)
        Me.lblProcT.TabIndex = 0
        Me.lblProcT.Text = "Processes"
        Me.lblProcT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnRunTask
        '
        Me.btnRunTask.BorderRadius = 10
        Me.btnRunTask.FillColor = System.Drawing.Color.FromArgb(60, 66, 86)
        Me.btnRunTask.FillColor2 = System.Drawing.Color.FromArgb(46, 50, 68)
        Me.btnRunTask.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnRunTask.ForeColor = System.Drawing.Color.White
        Me.btnRunTask.HoverColor = System.Drawing.Color.FromArgb(84, 92, 118)
        Me.btnRunTask.HoverColor2 = System.Drawing.Color.FromArgb(62, 68, 90)
        Me.btnRunTask.Location = New System.Drawing.Point(470, 10)
        Me.btnRunTask.Name = "btnRunTask"
        Me.btnRunTask.PressedColor = System.Drawing.Color.FromArgb(40, 44, 60)
        Me.btnRunTask.PressedColor2 = System.Drawing.Color.FromArgb(32, 36, 50)
        Me.btnRunTask.Size = New System.Drawing.Size(150, 36)
        Me.btnRunTask.TabIndex = 1
        Me.btnRunTask.Text = "Run new task"
        '
        'btnEndTask
        '
        Me.btnEndTask.BorderRadius = 10
        Me.btnEndTask.FillColor = System.Drawing.Color.FromArgb(248, 113, 113)
        Me.btnEndTask.FillColor2 = System.Drawing.Color.FromArgb(220, 60, 80)
        Me.btnEndTask.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnEndTask.ForeColor = System.Drawing.Color.White
        Me.btnEndTask.HoverColor = System.Drawing.Color.FromArgb(252, 140, 140)
        Me.btnEndTask.HoverColor2 = System.Drawing.Color.FromArgb(238, 90, 105)
        Me.btnEndTask.Location = New System.Drawing.Point(630, 10)
        Me.btnEndTask.Name = "btnEndTask"
        Me.btnEndTask.PressedColor = System.Drawing.Color.FromArgb(190, 50, 70)
        Me.btnEndTask.PressedColor2 = System.Drawing.Color.FromArgb(160, 36, 56)
        Me.btnEndTask.Size = New System.Drawing.Size(150, 36)
        Me.btnEndTask.TabIndex = 2
        Me.btnEndTask.Text = "End task"
        '
        'sepProc
        '
        Me.sepProc.LineColor = System.Drawing.Color.FromArgb(62, 68, 86)
        Me.sepProc.Location = New System.Drawing.Point(18, 54)
        Me.sepProc.Name = "sepProc"
        Me.sepProc.Size = New System.Drawing.Size(772, 10)
        Me.sepProc.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepProc.TabIndex = 3
        '
        'hl0
        '
        Me.hl0.AutoSize = False
        Me.hl0.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.hl0.ForeColor = System.Drawing.Color.FromArgb(140, 148, 166)
        Me.hl0.Location = New System.Drawing.Point(20, 82)
        Me.hl0.Name = "hl0"
        Me.hl0.Size = New System.Drawing.Size(230, 20)
        Me.hl0.TabIndex = 4
        Me.hl0.Text = "Name"
        Me.hl0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hl1
        '
        Me.hl1.AutoSize = False
        Me.hl1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.hl1.ForeColor = System.Drawing.Color.FromArgb(140, 148, 166)
        Me.hl1.Location = New System.Drawing.Point(276, 82)
        Me.hl1.Name = "hl1"
        Me.hl1.Size = New System.Drawing.Size(84, 20)
        Me.hl1.TabIndex = 5
        Me.hl1.Text = "Status"
        Me.hl1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hp2
        '
        Me.hp2.AutoSize = False
        Me.hp2.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.hp2.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.hp2.Location = New System.Drawing.Point(380, 62)
        Me.hp2.Name = "hp2"
        Me.hp2.Size = New System.Drawing.Size(84, 30)
        Me.hp2.TabIndex = 6
        Me.hp2.Text = "23%"
        Me.hp2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'hl2
        '
        Me.hl2.AutoSize = False
        Me.hl2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.hl2.ForeColor = System.Drawing.Color.FromArgb(140, 148, 166)
        Me.hl2.Location = New System.Drawing.Point(380, 92)
        Me.hl2.Name = "hl2"
        Me.hl2.Size = New System.Drawing.Size(84, 18)
        Me.hl2.TabIndex = 7
        Me.hl2.Text = "CPU"
        Me.hl2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'hp3
        '
        Me.hp3.AutoSize = False
        Me.hp3.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.hp3.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.hp3.Location = New System.Drawing.Point(478, 62)
        Me.hp3.Name = "hp3"
        Me.hp3.Size = New System.Drawing.Size(94, 30)
        Me.hp3.TabIndex = 8
        Me.hp3.Text = "61%"
        Me.hp3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'hl3
        '
        Me.hl3.AutoSize = False
        Me.hl3.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.hl3.ForeColor = System.Drawing.Color.FromArgb(140, 148, 166)
        Me.hl3.Location = New System.Drawing.Point(478, 92)
        Me.hl3.Name = "hl3"
        Me.hl3.Size = New System.Drawing.Size(94, 18)
        Me.hl3.TabIndex = 9
        Me.hl3.Text = "Memory"
        Me.hl3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'hp4
        '
        Me.hp4.AutoSize = False
        Me.hp4.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.hp4.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.hp4.Location = New System.Drawing.Point(586, 62)
        Me.hp4.Name = "hp4"
        Me.hp4.Size = New System.Drawing.Size(84, 30)
        Me.hp4.TabIndex = 10
        Me.hp4.Text = "2%"
        Me.hp4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'hl4
        '
        Me.hl4.AutoSize = False
        Me.hl4.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.hl4.ForeColor = System.Drawing.Color.FromArgb(140, 148, 166)
        Me.hl4.Location = New System.Drawing.Point(586, 92)
        Me.hl4.Name = "hl4"
        Me.hl4.Size = New System.Drawing.Size(84, 18)
        Me.hl4.TabIndex = 11
        Me.hl4.Text = "Disk"
        Me.hl4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'hp5
        '
        Me.hp5.AutoSize = False
        Me.hp5.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.hp5.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.hp5.Location = New System.Drawing.Point(684, 62)
        Me.hp5.Name = "hp5"
        Me.hp5.Size = New System.Drawing.Size(100, 30)
        Me.hp5.TabIndex = 12
        Me.hp5.Text = "0%"
        Me.hp5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'hl5
        '
        Me.hl5.AutoSize = False
        Me.hl5.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.hl5.ForeColor = System.Drawing.Color.FromArgb(140, 148, 166)
        Me.hl5.Location = New System.Drawing.Point(684, 92)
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
        Me.pr0.FillColor = System.Drawing.Color.FromArgb(31, 34, 43)
        Me.pr0.HoverFillColor = System.Drawing.Color.FromArgb(40, 44, 56)
        Me.pr0.Location = New System.Drawing.Point(12, 120)
        Me.pr0.Name = "pr0"
        Me.pr0.Size = New System.Drawing.Size(784, 50)
        Me.pr0.TabIndex = 14
        '
        'av0
        '
        Me.av0.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av0.ForeColor = System.Drawing.Color.White
        Me.av0.Location = New System.Drawing.Point(8, 9)
        Me.av0.Name = "av0"
        Me.av0.PlaceholderColor = System.Drawing.Color.FromArgb(44, 48, 60)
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
        Me.nm0.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm0.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.nm0.Location = New System.Drawing.Point(52, 10)
        Me.nm0.Name = "nm0"
        Me.nm0.Size = New System.Drawing.Size(210, 30)
        Me.nm0.TabIndex = 1
        Me.nm0.Text = "Chrome  (24)"
        Me.nm0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st0
        '
        Me.st0.AutoSize = False
        Me.st0.BackGradientColor = System.Drawing.Color.FromArgb(30, 60, 48)
        Me.st0.BorderRadius = 11
        Me.st0.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st0.ForeColor = System.Drawing.Color.FromArgb(120, 230, 160)
        Me.st0.Location = New System.Drawing.Point(264, 14)
        Me.st0.Name = "st0"
        Me.st0.Size = New System.Drawing.Size(84, 22)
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
        Me.cc0.Location = New System.Drawing.Point(368, 10)
        Me.cc0.Name = "cc0"
        Me.cc0.Size = New System.Drawing.Size(84, 30)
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
        Me.cm0.Location = New System.Drawing.Point(466, 10)
        Me.cm0.Name = "cm0"
        Me.cm0.Size = New System.Drawing.Size(94, 30)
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
        Me.cd0.Location = New System.Drawing.Point(574, 10)
        Me.cd0.Name = "cd0"
        Me.cd0.Size = New System.Drawing.Size(84, 30)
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
        Me.cn0.Location = New System.Drawing.Point(672, 10)
        Me.cn0.Name = "cn0"
        Me.cn0.Size = New System.Drawing.Size(100, 30)
        Me.cn0.TabIndex = 6
        Me.cn0.Text = "1.2 Mbps"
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
        Me.pr1.FillColor = System.Drawing.Color.FromArgb(31, 34, 43)
        Me.pr1.HoverFillColor = System.Drawing.Color.FromArgb(40, 44, 56)
        Me.pr1.Location = New System.Drawing.Point(12, 176)
        Me.pr1.Name = "pr1"
        Me.pr1.Size = New System.Drawing.Size(784, 50)
        Me.pr1.TabIndex = 15
        '
        'av1
        '
        Me.av1.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av1.ForeColor = System.Drawing.Color.White
        Me.av1.Location = New System.Drawing.Point(8, 9)
        Me.av1.Name = "av1"
        Me.av1.PlaceholderColor = System.Drawing.Color.FromArgb(44, 48, 60)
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
        Me.nm1.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm1.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.nm1.Location = New System.Drawing.Point(52, 10)
        Me.nm1.Name = "nm1"
        Me.nm1.Size = New System.Drawing.Size(210, 30)
        Me.nm1.TabIndex = 1
        Me.nm1.Text = "Visual Studio 2022"
        Me.nm1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st1
        '
        Me.st1.AutoSize = False
        Me.st1.BackGradientColor = System.Drawing.Color.FromArgb(30, 60, 48)
        Me.st1.BorderRadius = 11
        Me.st1.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st1.ForeColor = System.Drawing.Color.FromArgb(120, 230, 160)
        Me.st1.Location = New System.Drawing.Point(264, 14)
        Me.st1.Name = "st1"
        Me.st1.Size = New System.Drawing.Size(84, 22)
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
        Me.cc1.Location = New System.Drawing.Point(368, 10)
        Me.cc1.Name = "cc1"
        Me.cc1.Size = New System.Drawing.Size(84, 30)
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
        Me.cm1.Location = New System.Drawing.Point(466, 10)
        Me.cm1.Name = "cm1"
        Me.cm1.Size = New System.Drawing.Size(94, 30)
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
        Me.cd1.Location = New System.Drawing.Point(574, 10)
        Me.cd1.Name = "cd1"
        Me.cd1.Size = New System.Drawing.Size(84, 30)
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
        Me.cn1.Location = New System.Drawing.Point(672, 10)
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
        Me.pr2.FillColor = System.Drawing.Color.FromArgb(31, 34, 43)
        Me.pr2.HoverFillColor = System.Drawing.Color.FromArgb(40, 44, 56)
        Me.pr2.Location = New System.Drawing.Point(12, 232)
        Me.pr2.Name = "pr2"
        Me.pr2.Size = New System.Drawing.Size(784, 50)
        Me.pr2.TabIndex = 16
        '
        'av2
        '
        Me.av2.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av2.ForeColor = System.Drawing.Color.White
        Me.av2.Location = New System.Drawing.Point(8, 9)
        Me.av2.Name = "av2"
        Me.av2.PlaceholderColor = System.Drawing.Color.FromArgb(44, 48, 60)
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
        Me.nm2.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm2.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.nm2.Location = New System.Drawing.Point(52, 10)
        Me.nm2.Name = "nm2"
        Me.nm2.Size = New System.Drawing.Size(210, 30)
        Me.nm2.TabIndex = 1
        Me.nm2.Text = "Windows Explorer"
        Me.nm2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st2
        '
        Me.st2.AutoSize = False
        Me.st2.BackGradientColor = System.Drawing.Color.FromArgb(30, 60, 48)
        Me.st2.BorderRadius = 11
        Me.st2.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st2.ForeColor = System.Drawing.Color.FromArgb(120, 230, 160)
        Me.st2.Location = New System.Drawing.Point(264, 14)
        Me.st2.Name = "st2"
        Me.st2.Size = New System.Drawing.Size(84, 22)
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
        Me.cc2.Location = New System.Drawing.Point(368, 10)
        Me.cc2.Name = "cc2"
        Me.cc2.Size = New System.Drawing.Size(84, 30)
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
        Me.cm2.Location = New System.Drawing.Point(466, 10)
        Me.cm2.Name = "cm2"
        Me.cm2.Size = New System.Drawing.Size(94, 30)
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
        Me.cd2.Location = New System.Drawing.Point(574, 10)
        Me.cd2.Name = "cd2"
        Me.cd2.Size = New System.Drawing.Size(84, 30)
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
        Me.cn2.Location = New System.Drawing.Point(672, 10)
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
        Me.pr3.FillColor = System.Drawing.Color.FromArgb(31, 34, 43)
        Me.pr3.HoverFillColor = System.Drawing.Color.FromArgb(40, 44, 56)
        Me.pr3.Location = New System.Drawing.Point(12, 288)
        Me.pr3.Name = "pr3"
        Me.pr3.Size = New System.Drawing.Size(784, 50)
        Me.pr3.TabIndex = 17
        '
        'av3
        '
        Me.av3.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av3.ForeColor = System.Drawing.Color.White
        Me.av3.Location = New System.Drawing.Point(8, 9)
        Me.av3.Name = "av3"
        Me.av3.PlaceholderColor = System.Drawing.Color.FromArgb(44, 48, 60)
        Me.av3.RingColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.av3.RingColor2 = System.Drawing.Color.FromArgb(139, 92, 246)
        Me.av3.RingThickness = 2
        Me.av3.Size = New System.Drawing.Size(32, 32)
        Me.av3.TabIndex = 0
        Me.av3.Text = "DC"
        '
        'nm3
        '
        Me.nm3.AutoSize = False
        Me.nm3.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm3.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.nm3.Location = New System.Drawing.Point(52, 10)
        Me.nm3.Name = "nm3"
        Me.nm3.Size = New System.Drawing.Size(210, 30)
        Me.nm3.TabIndex = 1
        Me.nm3.Text = "Discord  (6)"
        Me.nm3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st3
        '
        Me.st3.AutoSize = False
        Me.st3.BackGradientColor = System.Drawing.Color.FromArgb(44, 60, 24)
        Me.st3.BorderRadius = 11
        Me.st3.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st3.ForeColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.st3.Location = New System.Drawing.Point(264, 14)
        Me.st3.Name = "st3"
        Me.st3.Size = New System.Drawing.Size(84, 22)
        Me.st3.TabIndex = 2
        Me.st3.Text = "Efficiency"
        Me.st3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cc3
        '
        Me.cc3.AutoSize = False
        Me.cc3.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cc3.BorderRadius = 8
        Me.cc3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc3.ForeColor = System.Drawing.Color.White
        Me.cc3.Location = New System.Drawing.Point(368, 10)
        Me.cc3.Name = "cc3"
        Me.cc3.Size = New System.Drawing.Size(84, 30)
        Me.cc3.TabIndex = 3
        Me.cc3.Text = "0.8%"
        Me.cc3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cm3
        '
        Me.cm3.AutoSize = False
        Me.cm3.BackGradientColor = System.Drawing.Color.FromArgb(120, 100, 24)
        Me.cm3.BorderRadius = 8
        Me.cm3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm3.ForeColor = System.Drawing.Color.White
        Me.cm3.Location = New System.Drawing.Point(466, 10)
        Me.cm3.Name = "cm3"
        Me.cm3.Size = New System.Drawing.Size(94, 30)
        Me.cm3.TabIndex = 4
        Me.cm3.Text = "412 MB"
        Me.cm3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cd3
        '
        Me.cd3.AutoSize = False
        Me.cd3.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cd3.BorderRadius = 8
        Me.cd3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd3.ForeColor = System.Drawing.Color.White
        Me.cd3.Location = New System.Drawing.Point(574, 10)
        Me.cd3.Name = "cd3"
        Me.cd3.Size = New System.Drawing.Size(84, 30)
        Me.cd3.TabIndex = 5
        Me.cd3.Text = "0.2 MB/s"
        Me.cd3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cn3
        '
        Me.cn3.AutoSize = False
        Me.cn3.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cn3.BorderRadius = 8
        Me.cn3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn3.ForeColor = System.Drawing.Color.White
        Me.cn3.Location = New System.Drawing.Point(672, 10)
        Me.cn3.Name = "cn3"
        Me.cn3.Size = New System.Drawing.Size(100, 30)
        Me.cn3.TabIndex = 6
        Me.cn3.Text = "0.3 Mbps"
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
        Me.pr4.FillColor = System.Drawing.Color.FromArgb(31, 34, 43)
        Me.pr4.HoverFillColor = System.Drawing.Color.FromArgb(40, 44, 56)
        Me.pr4.Location = New System.Drawing.Point(12, 344)
        Me.pr4.Name = "pr4"
        Me.pr4.Size = New System.Drawing.Size(784, 50)
        Me.pr4.TabIndex = 18
        '
        'av4
        '
        Me.av4.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av4.ForeColor = System.Drawing.Color.White
        Me.av4.Location = New System.Drawing.Point(8, 9)
        Me.av4.Name = "av4"
        Me.av4.PlaceholderColor = System.Drawing.Color.FromArgb(44, 48, 60)
        Me.av4.RingColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.av4.RingColor2 = System.Drawing.Color.FromArgb(16, 185, 129)
        Me.av4.RingThickness = 2
        Me.av4.Size = New System.Drawing.Size(32, 32)
        Me.av4.TabIndex = 0
        Me.av4.Text = "SP"
        '
        'nm4
        '
        Me.nm4.AutoSize = False
        Me.nm4.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm4.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.nm4.Location = New System.Drawing.Point(52, 10)
        Me.nm4.Name = "nm4"
        Me.nm4.Size = New System.Drawing.Size(210, 30)
        Me.nm4.TabIndex = 1
        Me.nm4.Text = "Spotify"
        Me.nm4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st4
        '
        Me.st4.AutoSize = False
        Me.st4.BackGradientColor = System.Drawing.Color.FromArgb(30, 60, 48)
        Me.st4.BorderRadius = 11
        Me.st4.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st4.ForeColor = System.Drawing.Color.FromArgb(120, 230, 160)
        Me.st4.Location = New System.Drawing.Point(264, 14)
        Me.st4.Name = "st4"
        Me.st4.Size = New System.Drawing.Size(84, 22)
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
        Me.cc4.Location = New System.Drawing.Point(368, 10)
        Me.cc4.Name = "cc4"
        Me.cc4.Size = New System.Drawing.Size(84, 30)
        Me.cc4.TabIndex = 3
        Me.cc4.Text = "2.1%"
        Me.cc4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cm4
        '
        Me.cm4.AutoSize = False
        Me.cm4.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cm4.BorderRadius = 8
        Me.cm4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm4.ForeColor = System.Drawing.Color.White
        Me.cm4.Location = New System.Drawing.Point(466, 10)
        Me.cm4.Name = "cm4"
        Me.cm4.Size = New System.Drawing.Size(94, 30)
        Me.cm4.TabIndex = 4
        Me.cm4.Text = "305 MB"
        Me.cm4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cd4
        '
        Me.cd4.AutoSize = False
        Me.cd4.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cd4.BorderRadius = 8
        Me.cd4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd4.ForeColor = System.Drawing.Color.White
        Me.cd4.Location = New System.Drawing.Point(574, 10)
        Me.cd4.Name = "cd4"
        Me.cd4.Size = New System.Drawing.Size(84, 30)
        Me.cd4.TabIndex = 5
        Me.cd4.Text = "0.0 MB/s"
        Me.cd4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cn4
        '
        Me.cn4.AutoSize = False
        Me.cn4.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cn4.BorderRadius = 8
        Me.cn4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn4.ForeColor = System.Drawing.Color.White
        Me.cn4.Location = New System.Drawing.Point(672, 10)
        Me.cn4.Name = "cn4"
        Me.cn4.Size = New System.Drawing.Size(100, 30)
        Me.cn4.TabIndex = 6
        Me.cn4.Text = "0.1 Mbps"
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
        Me.pr5.FillColor = System.Drawing.Color.FromArgb(31, 34, 43)
        Me.pr5.HoverFillColor = System.Drawing.Color.FromArgb(40, 44, 56)
        Me.pr5.Location = New System.Drawing.Point(12, 400)
        Me.pr5.Name = "pr5"
        Me.pr5.Size = New System.Drawing.Size(784, 50)
        Me.pr5.TabIndex = 19
        '
        'av5
        '
        Me.av5.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av5.ForeColor = System.Drawing.Color.White
        Me.av5.Location = New System.Drawing.Point(8, 9)
        Me.av5.Name = "av5"
        Me.av5.PlaceholderColor = System.Drawing.Color.FromArgb(44, 48, 60)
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
        Me.nm5.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm5.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.nm5.Location = New System.Drawing.Point(52, 10)
        Me.nm5.Name = "nm5"
        Me.nm5.Size = New System.Drawing.Size(210, 30)
        Me.nm5.TabIndex = 1
        Me.nm5.Text = "Antimalware Service"
        Me.nm5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st5
        '
        Me.st5.AutoSize = False
        Me.st5.BackGradientColor = System.Drawing.Color.FromArgb(30, 60, 48)
        Me.st5.BorderRadius = 11
        Me.st5.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st5.ForeColor = System.Drawing.Color.FromArgb(120, 230, 160)
        Me.st5.Location = New System.Drawing.Point(264, 14)
        Me.st5.Name = "st5"
        Me.st5.Size = New System.Drawing.Size(84, 22)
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
        Me.cc5.Location = New System.Drawing.Point(368, 10)
        Me.cc5.Name = "cc5"
        Me.cc5.Size = New System.Drawing.Size(84, 30)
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
        Me.cm5.Location = New System.Drawing.Point(466, 10)
        Me.cm5.Name = "cm5"
        Me.cm5.Size = New System.Drawing.Size(94, 30)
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
        Me.cd5.Location = New System.Drawing.Point(574, 10)
        Me.cd5.Name = "cd5"
        Me.cd5.Size = New System.Drawing.Size(84, 30)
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
        Me.cn5.Location = New System.Drawing.Point(672, 10)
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
        Me.pr6.FillColor = System.Drawing.Color.FromArgb(31, 34, 43)
        Me.pr6.HoverFillColor = System.Drawing.Color.FromArgb(40, 44, 56)
        Me.pr6.Location = New System.Drawing.Point(12, 456)
        Me.pr6.Name = "pr6"
        Me.pr6.Size = New System.Drawing.Size(784, 50)
        Me.pr6.TabIndex = 20
        '
        'av6
        '
        Me.av6.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av6.ForeColor = System.Drawing.Color.White
        Me.av6.Location = New System.Drawing.Point(8, 9)
        Me.av6.Name = "av6"
        Me.av6.PlaceholderColor = System.Drawing.Color.FromArgb(44, 48, 60)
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
        Me.nm6.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm6.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.nm6.Location = New System.Drawing.Point(52, 10)
        Me.nm6.Name = "nm6"
        Me.nm6.Size = New System.Drawing.Size(210, 30)
        Me.nm6.TabIndex = 1
        Me.nm6.Text = "Desktop Window Manager"
        Me.nm6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st6
        '
        Me.st6.AutoSize = False
        Me.st6.BackGradientColor = System.Drawing.Color.FromArgb(30, 60, 48)
        Me.st6.BorderRadius = 11
        Me.st6.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st6.ForeColor = System.Drawing.Color.FromArgb(120, 230, 160)
        Me.st6.Location = New System.Drawing.Point(264, 14)
        Me.st6.Name = "st6"
        Me.st6.Size = New System.Drawing.Size(84, 22)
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
        Me.cc6.Location = New System.Drawing.Point(368, 10)
        Me.cc6.Name = "cc6"
        Me.cc6.Size = New System.Drawing.Size(84, 30)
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
        Me.cm6.Location = New System.Drawing.Point(466, 10)
        Me.cm6.Name = "cm6"
        Me.cm6.Size = New System.Drawing.Size(94, 30)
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
        Me.cd6.Location = New System.Drawing.Point(574, 10)
        Me.cd6.Name = "cd6"
        Me.cd6.Size = New System.Drawing.Size(84, 30)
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
        Me.cn6.Location = New System.Drawing.Point(672, 10)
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
        Me.pr7.FillColor = System.Drawing.Color.FromArgb(31, 34, 43)
        Me.pr7.HoverFillColor = System.Drawing.Color.FromArgb(40, 44, 56)
        Me.pr7.Location = New System.Drawing.Point(12, 512)
        Me.pr7.Name = "pr7"
        Me.pr7.Size = New System.Drawing.Size(784, 50)
        Me.pr7.TabIndex = 21
        '
        'av7
        '
        Me.av7.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av7.ForeColor = System.Drawing.Color.White
        Me.av7.Location = New System.Drawing.Point(8, 9)
        Me.av7.Name = "av7"
        Me.av7.PlaceholderColor = System.Drawing.Color.FromArgb(44, 48, 60)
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
        Me.nm7.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm7.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.nm7.Location = New System.Drawing.Point(52, 10)
        Me.nm7.Name = "nm7"
        Me.nm7.Size = New System.Drawing.Size(210, 30)
        Me.nm7.TabIndex = 1
        Me.nm7.Text = "Microsoft Teams"
        Me.nm7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st7
        '
        Me.st7.AutoSize = False
        Me.st7.BackGradientColor = System.Drawing.Color.FromArgb(66, 52, 20)
        Me.st7.BorderRadius = 11
        Me.st7.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st7.ForeColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.st7.Location = New System.Drawing.Point(264, 14)
        Me.st7.Name = "st7"
        Me.st7.Size = New System.Drawing.Size(84, 22)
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
        Me.cc7.Location = New System.Drawing.Point(368, 10)
        Me.cc7.Name = "cc7"
        Me.cc7.Size = New System.Drawing.Size(84, 30)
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
        Me.cm7.Location = New System.Drawing.Point(466, 10)
        Me.cm7.Name = "cm7"
        Me.cm7.Size = New System.Drawing.Size(94, 30)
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
        Me.cd7.Location = New System.Drawing.Point(574, 10)
        Me.cd7.Name = "cd7"
        Me.cd7.Size = New System.Drawing.Size(84, 30)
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
        Me.cn7.Location = New System.Drawing.Point(672, 10)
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
        Me.pr8.BorderRadius = 12
        Me.pr8.BorderThickness = 0
        Me.pr8.FillColor = System.Drawing.Color.FromArgb(31, 34, 43)
        Me.pr8.HoverFillColor = System.Drawing.Color.FromArgb(40, 44, 56)
        Me.pr8.Location = New System.Drawing.Point(12, 568)
        Me.pr8.Name = "pr8"
        Me.pr8.Size = New System.Drawing.Size(784, 50)
        Me.pr8.TabIndex = 22
        '
        'av8
        '
        Me.av8.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av8.ForeColor = System.Drawing.Color.White
        Me.av8.Location = New System.Drawing.Point(8, 9)
        Me.av8.Name = "av8"
        Me.av8.PlaceholderColor = System.Drawing.Color.FromArgb(44, 48, 60)
        Me.av8.RingColor = System.Drawing.Color.FromArgb(148, 163, 184)
        Me.av8.RingColor2 = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.av8.RingThickness = 2
        Me.av8.Size = New System.Drawing.Size(32, 32)
        Me.av8.TabIndex = 0
        Me.av8.Text = "SY"
        '
        'nm8
        '
        Me.nm8.AutoSize = False
        Me.nm8.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm8.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.nm8.Location = New System.Drawing.Point(52, 10)
        Me.nm8.Name = "nm8"
        Me.nm8.Size = New System.Drawing.Size(210, 30)
        Me.nm8.TabIndex = 1
        Me.nm8.Text = "System"
        Me.nm8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st8
        '
        Me.st8.AutoSize = False
        Me.st8.BackGradientColor = System.Drawing.Color.FromArgb(30, 60, 48)
        Me.st8.BorderRadius = 11
        Me.st8.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st8.ForeColor = System.Drawing.Color.FromArgb(120, 230, 160)
        Me.st8.Location = New System.Drawing.Point(264, 14)
        Me.st8.Name = "st8"
        Me.st8.Size = New System.Drawing.Size(84, 22)
        Me.st8.TabIndex = 2
        Me.st8.Text = "Running"
        Me.st8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cc8
        '
        Me.cc8.AutoSize = False
        Me.cc8.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cc8.BorderRadius = 8
        Me.cc8.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc8.ForeColor = System.Drawing.Color.White
        Me.cc8.Location = New System.Drawing.Point(368, 10)
        Me.cc8.Name = "cc8"
        Me.cc8.Size = New System.Drawing.Size(84, 30)
        Me.cc8.TabIndex = 3
        Me.cc8.Text = "0.6%"
        Me.cc8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cm8
        '
        Me.cm8.AutoSize = False
        Me.cm8.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cm8.BorderRadius = 8
        Me.cm8.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm8.ForeColor = System.Drawing.Color.White
        Me.cm8.Location = New System.Drawing.Point(466, 10)
        Me.cm8.Name = "cm8"
        Me.cm8.Size = New System.Drawing.Size(94, 30)
        Me.cm8.TabIndex = 4
        Me.cm8.Text = "0.1 MB"
        Me.cm8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cd8
        '
        Me.cd8.AutoSize = False
        Me.cd8.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cd8.BorderRadius = 8
        Me.cd8.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd8.ForeColor = System.Drawing.Color.White
        Me.cd8.Location = New System.Drawing.Point(574, 10)
        Me.cd8.Name = "cd8"
        Me.cd8.Size = New System.Drawing.Size(84, 30)
        Me.cd8.TabIndex = 5
        Me.cd8.Text = "0.2 MB/s"
        Me.cd8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cn8
        '
        Me.cn8.AutoSize = False
        Me.cn8.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cn8.BorderRadius = 8
        Me.cn8.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn8.ForeColor = System.Drawing.Color.White
        Me.cn8.Location = New System.Drawing.Point(672, 10)
        Me.cn8.Name = "cn8"
        Me.cn8.Size = New System.Drawing.Size(100, 30)
        Me.cn8.TabIndex = 6
        Me.cn8.Text = "0 Mbps"
        Me.cn8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pr9
        '
        Me.pr9.Controls.Add(Me.av9)
        Me.pr9.Controls.Add(Me.nm9)
        Me.pr9.Controls.Add(Me.st9)
        Me.pr9.Controls.Add(Me.cc9)
        Me.pr9.Controls.Add(Me.cm9)
        Me.pr9.Controls.Add(Me.cd9)
        Me.pr9.Controls.Add(Me.cn9)
        Me.pr9.BorderColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.pr9.BorderRadius = 12
        Me.pr9.BorderThickness = 1
        Me.pr9.FillColor = System.Drawing.Color.FromArgb(48, 56, 36)
        Me.pr9.FillGradientColor = System.Drawing.Color.FromArgb(36, 60, 44)
        Me.pr9.GradientAngle = 30.0!
        Me.pr9.Location = New System.Drawing.Point(12, 624)
        Me.pr9.Name = "pr9"
        Me.pr9.Size = New System.Drawing.Size(784, 50)
        Me.pr9.TabIndex = 23
        '
        'av9
        '
        Me.av9.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av9.ForeColor = System.Drawing.Color.White
        Me.av9.Location = New System.Drawing.Point(8, 9)
        Me.av9.Name = "av9"
        Me.av9.PlaceholderColor = System.Drawing.Color.FromArgb(44, 48, 60)
        Me.av9.RingColor = System.Drawing.Color.FromArgb(132, 204, 22)
        Me.av9.RingColor2 = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.av9.RingThickness = 2
        Me.av9.Size = New System.Drawing.Size(32, 32)
        Me.av9.TabIndex = 0
        Me.av9.Text = "NJ"
        '
        'nm9
        '
        Me.nm9.AutoSize = False
        Me.nm9.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm9.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.nm9.Location = New System.Drawing.Point(52, 10)
        Me.nm9.Name = "nm9"
        Me.nm9.Size = New System.Drawing.Size(210, 30)
        Me.nm9.TabIndex = 1
        Me.nm9.Text = "Node.js JavaScript"
        Me.nm9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st9
        '
        Me.st9.AutoSize = False
        Me.st9.BackGradientColor = System.Drawing.Color.FromArgb(30, 60, 48)
        Me.st9.BorderRadius = 11
        Me.st9.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st9.ForeColor = System.Drawing.Color.FromArgb(120, 230, 160)
        Me.st9.Location = New System.Drawing.Point(264, 14)
        Me.st9.Name = "st9"
        Me.st9.Size = New System.Drawing.Size(84, 22)
        Me.st9.TabIndex = 2
        Me.st9.Text = "Running"
        Me.st9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cc9
        '
        Me.cc9.AutoSize = False
        Me.cc9.BackGradientColor = System.Drawing.Color.FromArgb(120, 100, 24)
        Me.cc9.BorderRadius = 8
        Me.cc9.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc9.ForeColor = System.Drawing.Color.White
        Me.cc9.Location = New System.Drawing.Point(368, 10)
        Me.cc9.Name = "cc9"
        Me.cc9.Size = New System.Drawing.Size(84, 30)
        Me.cc9.TabIndex = 3
        Me.cc9.Text = "31.5%"
        Me.cc9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cm9
        '
        Me.cm9.AutoSize = False
        Me.cm9.BackGradientColor = System.Drawing.Color.FromArgb(120, 100, 24)
        Me.cm9.BorderRadius = 8
        Me.cm9.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm9.ForeColor = System.Drawing.Color.White
        Me.cm9.Location = New System.Drawing.Point(466, 10)
        Me.cm9.Name = "cm9"
        Me.cm9.Size = New System.Drawing.Size(94, 30)
        Me.cm9.TabIndex = 4
        Me.cm9.Text = "540 MB"
        Me.cm9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cd9
        '
        Me.cd9.AutoSize = False
        Me.cd9.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cd9.BorderRadius = 8
        Me.cd9.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd9.ForeColor = System.Drawing.Color.White
        Me.cd9.Location = New System.Drawing.Point(574, 10)
        Me.cd9.Name = "cd9"
        Me.cd9.Size = New System.Drawing.Size(84, 30)
        Me.cd9.TabIndex = 5
        Me.cd9.Text = "0.0 MB/s"
        Me.cd9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cn9
        '
        Me.cn9.AutoSize = False
        Me.cn9.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cn9.BorderRadius = 8
        Me.cn9.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn9.ForeColor = System.Drawing.Color.White
        Me.cn9.Location = New System.Drawing.Point(672, 10)
        Me.cn9.Name = "cn9"
        Me.cn9.Size = New System.Drawing.Size(100, 30)
        Me.cn9.TabIndex = 6
        Me.cn9.Text = "0 Mbps"
        Me.cn9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pr10
        '
        Me.pr10.Controls.Add(Me.av10)
        Me.pr10.Controls.Add(Me.nm10)
        Me.pr10.Controls.Add(Me.st10)
        Me.pr10.Controls.Add(Me.cc10)
        Me.pr10.Controls.Add(Me.cm10)
        Me.pr10.Controls.Add(Me.cd10)
        Me.pr10.Controls.Add(Me.cn10)
        Me.pr10.BorderRadius = 12
        Me.pr10.BorderThickness = 0
        Me.pr10.FillColor = System.Drawing.Color.FromArgb(31, 34, 43)
        Me.pr10.HoverFillColor = System.Drawing.Color.FromArgb(40, 44, 56)
        Me.pr10.Location = New System.Drawing.Point(12, 680)
        Me.pr10.Name = "pr10"
        Me.pr10.Size = New System.Drawing.Size(784, 50)
        Me.pr10.TabIndex = 24
        '
        'av10
        '
        Me.av10.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.av10.ForeColor = System.Drawing.Color.White
        Me.av10.Location = New System.Drawing.Point(8, 9)
        Me.av10.Name = "av10"
        Me.av10.PlaceholderColor = System.Drawing.Color.FromArgb(44, 48, 60)
        Me.av10.RingColor = System.Drawing.Color.FromArgb(14, 165, 233)
        Me.av10.RingColor2 = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.av10.RingThickness = 2
        Me.av10.Size = New System.Drawing.Size(32, 32)
        Me.av10.TabIndex = 0
        Me.av10.Text = "OD"
        '
        'nm10
        '
        Me.nm10.AutoSize = False
        Me.nm10.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm10.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.nm10.Location = New System.Drawing.Point(52, 10)
        Me.nm10.Name = "nm10"
        Me.nm10.Size = New System.Drawing.Size(210, 30)
        Me.nm10.TabIndex = 1
        Me.nm10.Text = "OneDrive"
        Me.nm10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'st10
        '
        Me.st10.AutoSize = False
        Me.st10.BackGradientColor = System.Drawing.Color.FromArgb(30, 60, 48)
        Me.st10.BorderRadius = 11
        Me.st10.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.st10.ForeColor = System.Drawing.Color.FromArgb(120, 230, 160)
        Me.st10.Location = New System.Drawing.Point(264, 14)
        Me.st10.Name = "st10"
        Me.st10.Size = New System.Drawing.Size(84, 22)
        Me.st10.TabIndex = 2
        Me.st10.Text = "Running"
        Me.st10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cc10
        '
        Me.cc10.AutoSize = False
        Me.cc10.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cc10.BorderRadius = 8
        Me.cc10.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cc10.ForeColor = System.Drawing.Color.White
        Me.cc10.Location = New System.Drawing.Point(368, 10)
        Me.cc10.Name = "cc10"
        Me.cc10.Size = New System.Drawing.Size(84, 30)
        Me.cc10.TabIndex = 3
        Me.cc10.Text = "0.4%"
        Me.cc10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cm10
        '
        Me.cm10.AutoSize = False
        Me.cm10.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cm10.BorderRadius = 8
        Me.cm10.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cm10.ForeColor = System.Drawing.Color.White
        Me.cm10.Location = New System.Drawing.Point(466, 10)
        Me.cm10.Name = "cm10"
        Me.cm10.Size = New System.Drawing.Size(94, 30)
        Me.cm10.TabIndex = 4
        Me.cm10.Text = "98 MB"
        Me.cm10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cd10
        '
        Me.cd10.AutoSize = False
        Me.cd10.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cd10.BorderRadius = 8
        Me.cd10.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cd10.ForeColor = System.Drawing.Color.White
        Me.cd10.Location = New System.Drawing.Point(574, 10)
        Me.cd10.Name = "cd10"
        Me.cd10.Size = New System.Drawing.Size(84, 30)
        Me.cd10.TabIndex = 5
        Me.cd10.Text = "0.0 MB/s"
        Me.cd10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cn10
        '
        Me.cn10.AutoSize = False
        Me.cn10.BackGradientColor = System.Drawing.Color.FromArgb(36, 40, 52)
        Me.cn10.BorderRadius = 8
        Me.cn10.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cn10.ForeColor = System.Drawing.Color.White
        Me.cn10.Location = New System.Drawing.Point(672, 10)
        Me.cn10.Name = "cn10"
        Me.cn10.Size = New System.Drawing.Size(100, 30)
        Me.cn10.TabIndex = 6
        Me.cn10.Text = "0.6 Mbps"
        Me.cn10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cardPerf
        '
        Me.cardPerf.Controls.Add(Me.lblPerfT)
        Me.cardPerf.Controls.Add(Me.lblCpuM)
        Me.cardPerf.Controls.Add(Me.gaCpu)
        Me.cardPerf.Controls.Add(Me.lblSpd)
        Me.cardPerf.Controls.Add(Me.lblSpd2)
        Me.cardPerf.Controls.Add(Me.lblProcN)
        Me.cardPerf.Controls.Add(Me.lblProcN2)
        Me.cardPerf.Controls.Add(Me.gb0)
        Me.cardPerf.Controls.Add(Me.gb1)
        Me.cardPerf.Controls.Add(Me.gb2)
        Me.cardPerf.Controls.Add(Me.gb3)
        Me.cardPerf.Controls.Add(Me.gb4)
        Me.cardPerf.Controls.Add(Me.gb5)
        Me.cardPerf.Controls.Add(Me.gb6)
        Me.cardPerf.Controls.Add(Me.gb7)
        Me.cardPerf.Controls.Add(Me.gb8)
        Me.cardPerf.Controls.Add(Me.gb9)
        Me.cardPerf.Controls.Add(Me.gb10)
        Me.cardPerf.Controls.Add(Me.gb11)
        Me.cardPerf.Controls.Add(Me.gb12)
        Me.cardPerf.Controls.Add(Me.gb13)
        Me.cardPerf.Controls.Add(Me.gb14)
        Me.cardPerf.Controls.Add(Me.gb15)
        Me.cardPerf.Controls.Add(Me.gb16)
        Me.cardPerf.Controls.Add(Me.gb17)
        Me.cardPerf.Controls.Add(Me.gb18)
        Me.cardPerf.Controls.Add(Me.gb19)
        Me.cardPerf.Controls.Add(Me.gb20)
        Me.cardPerf.Controls.Add(Me.gb21)
        Me.cardPerf.Controls.Add(Me.gb22)
        Me.cardPerf.Controls.Add(Me.gb23)
        Me.cardPerf.Controls.Add(Me.gb24)
        Me.cardPerf.Controls.Add(Me.gb25)
        Me.cardPerf.Controls.Add(Me.gb26)
        Me.cardPerf.Controls.Add(Me.gb27)
        Me.cardPerf.Controls.Add(Me.gb28)
        Me.cardPerf.Controls.Add(Me.gb29)
        Me.cardPerf.Controls.Add(Me.lblGr)
        Me.cardPerf.Controls.Add(Me.lblRs0)
        Me.cardPerf.Controls.Add(Me.pbRs0)
        Me.cardPerf.Controls.Add(Me.lblRs1)
        Me.cardPerf.Controls.Add(Me.pbRs1)
        Me.cardPerf.Controls.Add(Me.lblRs2)
        Me.cardPerf.Controls.Add(Me.pbRs2)
        Me.cardPerf.BorderColor = System.Drawing.Color.FromArgb(52, 56, 70)
        Me.cardPerf.BorderRadius = 16
        Me.cardPerf.BorderThickness = 1
        Me.cardPerf.FillColor = System.Drawing.Color.FromArgb(31, 34, 43)
        Me.cardPerf.Location = New System.Drawing.Point(1040, 12)
        Me.cardPerf.Name = "cardPerf"
        Me.cardPerf.Size = New System.Drawing.Size(304, 392)
        Me.cardPerf.TabIndex = 2
        '
        'lblPerfT
        '
        Me.lblPerfT.AutoSize = False
        Me.lblPerfT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblPerfT.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.lblPerfT.Location = New System.Drawing.Point(20, 12)
        Me.lblPerfT.Name = "lblPerfT"
        Me.lblPerfT.Size = New System.Drawing.Size(200, 26)
        Me.lblPerfT.TabIndex = 0
        Me.lblPerfT.Text = "Performance"
        Me.lblPerfT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblCpuM
        '
        Me.lblCpuM.AutoSize = False
        Me.lblCpuM.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblCpuM.ForeColor = System.Drawing.Color.FromArgb(140, 148, 166)
        Me.lblCpuM.Location = New System.Drawing.Point(20, 40)
        Me.lblCpuM.Name = "lblCpuM"
        Me.lblCpuM.Size = New System.Drawing.Size(264, 18)
        Me.lblCpuM.TabIndex = 1
        Me.lblCpuM.Text = "CPU  -  Intel Core i7-12700H"
        Me.lblCpuM.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'gaCpu
        '
        Me.gaCpu.Caption = "CPU"
        Me.gaCpu.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.gaCpu.Location = New System.Drawing.Point(16, 62)
        Me.gaCpu.Maximum = 100
        Me.gaCpu.Minimum = 0
        Me.gaCpu.Name = "gaCpu"
        Me.gaCpu.RoundCaps = True
        Me.gaCpu.SecondaryColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gaCpu.ShowBackground = False
        Me.gaCpu.Size = New System.Drawing.Size(128, 128)
        Me.gaCpu.Suffix = " %"
        Me.gaCpu.TabIndex = 2
        Me.gaCpu.Thickness = 11
        Me.gaCpu.TrackColor = System.Drawing.Color.FromArgb(48, 52, 68)
        Me.gaCpu.Value = 23
        Me.gaCpu.ValueColor = System.Drawing.Color.FromArgb(163, 230, 53)
        '
        'lblSpd
        '
        Me.lblSpd.AutoSize = False
        Me.lblSpd.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblSpd.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.lblSpd.Location = New System.Drawing.Point(156, 72)
        Me.lblSpd.Name = "lblSpd"
        Me.lblSpd.Size = New System.Drawing.Size(130, 22)
        Me.lblSpd.TabIndex = 3
        Me.lblSpd.Text = "3.42 GHz"
        Me.lblSpd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblSpd2
        '
        Me.lblSpd2.AutoSize = False
        Me.lblSpd2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblSpd2.ForeColor = System.Drawing.Color.FromArgb(140, 148, 166)
        Me.lblSpd2.Location = New System.Drawing.Point(156, 96)
        Me.lblSpd2.Name = "lblSpd2"
        Me.lblSpd2.Size = New System.Drawing.Size(130, 18)
        Me.lblSpd2.TabIndex = 4
        Me.lblSpd2.Text = "Speed"
        Me.lblSpd2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblProcN
        '
        Me.lblProcN.AutoSize = False
        Me.lblProcN.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblProcN.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.lblProcN.Location = New System.Drawing.Point(156, 122)
        Me.lblProcN.Name = "lblProcN"
        Me.lblProcN.Size = New System.Drawing.Size(130, 22)
        Me.lblProcN.TabIndex = 5
        Me.lblProcN.Text = "214  /  3,120"
        Me.lblProcN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblProcN2
        '
        Me.lblProcN2.AutoSize = False
        Me.lblProcN2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblProcN2.ForeColor = System.Drawing.Color.FromArgb(140, 148, 166)
        Me.lblProcN2.Location = New System.Drawing.Point(156, 144)
        Me.lblProcN2.Name = "lblProcN2"
        Me.lblProcN2.Size = New System.Drawing.Size(130, 18)
        Me.lblProcN2.TabIndex = 6
        Me.lblProcN2.Text = "Processes / Threads"
        Me.lblProcN2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'gb0
        '
        Me.gb0.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb0.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb0.BorderRadius = 3
        Me.gb0.Location = New System.Drawing.Point(20, 208)
        Me.gb0.Maximum = 100
        Me.gb0.Minimum = 0
        Me.gb0.Name = "gb0"
        Me.gb0.Size = New System.Drawing.Size(7, 60)
        Me.gb0.TabIndex = 7
        Me.gb0.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb0.Value = 39.0!
        '
        'gb1
        '
        Me.gb1.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb1.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb1.BorderRadius = 3
        Me.gb1.Location = New System.Drawing.Point(29, 208)
        Me.gb1.Maximum = 100
        Me.gb1.Minimum = 0
        Me.gb1.Name = "gb1"
        Me.gb1.Size = New System.Drawing.Size(7, 60)
        Me.gb1.TabIndex = 8
        Me.gb1.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb1.Value = 48.0!
        '
        'gb2
        '
        Me.gb2.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb2.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb2.BorderRadius = 3
        Me.gb2.Location = New System.Drawing.Point(38, 208)
        Me.gb2.Maximum = 100
        Me.gb2.Minimum = 0
        Me.gb2.Name = "gb2"
        Me.gb2.Size = New System.Drawing.Size(7, 60)
        Me.gb2.TabIndex = 9
        Me.gb2.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb2.Value = 49.0!
        '
        'gb3
        '
        Me.gb3.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb3.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb3.BorderRadius = 3
        Me.gb3.Location = New System.Drawing.Point(47, 208)
        Me.gb3.Maximum = 100
        Me.gb3.Minimum = 0
        Me.gb3.Name = "gb3"
        Me.gb3.Size = New System.Drawing.Size(7, 60)
        Me.gb3.TabIndex = 10
        Me.gb3.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb3.Value = 44.0!
        '
        'gb4
        '
        Me.gb4.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb4.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb4.BorderRadius = 3
        Me.gb4.Location = New System.Drawing.Point(56, 208)
        Me.gb4.Maximum = 100
        Me.gb4.Minimum = 0
        Me.gb4.Name = "gb4"
        Me.gb4.Size = New System.Drawing.Size(7, 60)
        Me.gb4.TabIndex = 11
        Me.gb4.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb4.Value = 38.0!
        '
        'gb5
        '
        Me.gb5.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb5.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb5.BorderRadius = 3
        Me.gb5.Location = New System.Drawing.Point(65, 208)
        Me.gb5.Maximum = 100
        Me.gb5.Minimum = 0
        Me.gb5.Name = "gb5"
        Me.gb5.Size = New System.Drawing.Size(7, 60)
        Me.gb5.TabIndex = 12
        Me.gb5.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb5.Value = 36.0!
        '
        'gb6
        '
        Me.gb6.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb6.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb6.BorderRadius = 3
        Me.gb6.Location = New System.Drawing.Point(74, 208)
        Me.gb6.Maximum = 100
        Me.gb6.Minimum = 0
        Me.gb6.Name = "gb6"
        Me.gb6.Size = New System.Drawing.Size(7, 60)
        Me.gb6.TabIndex = 13
        Me.gb6.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb6.Value = 39.0!
        '
        'gb7
        '
        Me.gb7.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb7.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb7.BorderRadius = 3
        Me.gb7.Location = New System.Drawing.Point(83, 208)
        Me.gb7.Maximum = 100
        Me.gb7.Minimum = 0
        Me.gb7.Name = "gb7"
        Me.gb7.Size = New System.Drawing.Size(7, 60)
        Me.gb7.TabIndex = 14
        Me.gb7.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb7.Value = 45.0!
        '
        'gb8
        '
        Me.gb8.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb8.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb8.BorderRadius = 3
        Me.gb8.Location = New System.Drawing.Point(92, 208)
        Me.gb8.Maximum = 100
        Me.gb8.Minimum = 0
        Me.gb8.Name = "gb8"
        Me.gb8.Size = New System.Drawing.Size(7, 60)
        Me.gb8.TabIndex = 15
        Me.gb8.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb8.Value = 48.0!
        '
        'gb9
        '
        Me.gb9.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb9.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb9.BorderRadius = 3
        Me.gb9.Location = New System.Drawing.Point(101, 208)
        Me.gb9.Maximum = 100
        Me.gb9.Minimum = 0
        Me.gb9.Name = "gb9"
        Me.gb9.Size = New System.Drawing.Size(7, 60)
        Me.gb9.TabIndex = 16
        Me.gb9.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb9.Value = 45.0!
        '
        'gb10
        '
        Me.gb10.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb10.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb10.BorderRadius = 3
        Me.gb10.Location = New System.Drawing.Point(110, 208)
        Me.gb10.Maximum = 100
        Me.gb10.Minimum = 0
        Me.gb10.Name = "gb10"
        Me.gb10.Size = New System.Drawing.Size(7, 60)
        Me.gb10.TabIndex = 17
        Me.gb10.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb10.Value = 33.0!
        '
        'gb11
        '
        Me.gb11.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb11.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb11.BorderRadius = 3
        Me.gb11.Location = New System.Drawing.Point(119, 208)
        Me.gb11.Maximum = 100
        Me.gb11.Minimum = 0
        Me.gb11.Name = "gb11"
        Me.gb11.Size = New System.Drawing.Size(7, 60)
        Me.gb11.TabIndex = 18
        Me.gb11.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb11.Value = 16.0!
        '
        'gb12
        '
        Me.gb12.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb12.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb12.BorderRadius = 3
        Me.gb12.Location = New System.Drawing.Point(128, 208)
        Me.gb12.Maximum = 100
        Me.gb12.Minimum = 0
        Me.gb12.Name = "gb12"
        Me.gb12.Size = New System.Drawing.Size(7, 60)
        Me.gb12.TabIndex = 19
        Me.gb12.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb12.Value = 6.0!
        '
        'gb13
        '
        Me.gb13.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb13.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb13.BorderRadius = 3
        Me.gb13.Location = New System.Drawing.Point(137, 208)
        Me.gb13.Maximum = 100
        Me.gb13.Minimum = 0
        Me.gb13.Name = "gb13"
        Me.gb13.Size = New System.Drawing.Size(7, 60)
        Me.gb13.TabIndex = 20
        Me.gb13.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb13.Value = 6.0!
        '
        'gb14
        '
        Me.gb14.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb14.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb14.BorderRadius = 3
        Me.gb14.Location = New System.Drawing.Point(146, 208)
        Me.gb14.Maximum = 100
        Me.gb14.Minimum = 0
        Me.gb14.Name = "gb14"
        Me.gb14.Size = New System.Drawing.Size(7, 60)
        Me.gb14.TabIndex = 21
        Me.gb14.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb14.Value = 6.0!
        '
        'gb15
        '
        Me.gb15.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb15.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb15.BorderRadius = 3
        Me.gb15.Location = New System.Drawing.Point(155, 208)
        Me.gb15.Maximum = 100
        Me.gb15.Minimum = 0
        Me.gb15.Name = "gb15"
        Me.gb15.Size = New System.Drawing.Size(7, 60)
        Me.gb15.TabIndex = 22
        Me.gb15.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb15.Value = 6.0!
        '
        'gb16
        '
        Me.gb16.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb16.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb16.BorderRadius = 3
        Me.gb16.Location = New System.Drawing.Point(164, 208)
        Me.gb16.Maximum = 100
        Me.gb16.Minimum = 0
        Me.gb16.Name = "gb16"
        Me.gb16.Size = New System.Drawing.Size(7, 60)
        Me.gb16.TabIndex = 23
        Me.gb16.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb16.Value = 19.0!
        '
        'gb17
        '
        Me.gb17.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb17.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb17.BorderRadius = 3
        Me.gb17.Location = New System.Drawing.Point(173, 208)
        Me.gb17.Maximum = 100
        Me.gb17.Minimum = 0
        Me.gb17.Name = "gb17"
        Me.gb17.Size = New System.Drawing.Size(7, 60)
        Me.gb17.TabIndex = 24
        Me.gb17.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb17.Value = 29.0!
        '
        'gb18
        '
        Me.gb18.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb18.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb18.BorderRadius = 3
        Me.gb18.Location = New System.Drawing.Point(182, 208)
        Me.gb18.Maximum = 100
        Me.gb18.Minimum = 0
        Me.gb18.Name = "gb18"
        Me.gb18.Size = New System.Drawing.Size(7, 60)
        Me.gb18.TabIndex = 25
        Me.gb18.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb18.Value = 32.0!
        '
        'gb19
        '
        Me.gb19.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb19.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb19.BorderRadius = 3
        Me.gb19.Location = New System.Drawing.Point(191, 208)
        Me.gb19.Maximum = 100
        Me.gb19.Minimum = 0
        Me.gb19.Name = "gb19"
        Me.gb19.Size = New System.Drawing.Size(7, 60)
        Me.gb19.TabIndex = 26
        Me.gb19.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb19.Value = 30.0!
        '
        'gb20
        '
        Me.gb20.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb20.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb20.BorderRadius = 3
        Me.gb20.Location = New System.Drawing.Point(200, 208)
        Me.gb20.Maximum = 100
        Me.gb20.Minimum = 0
        Me.gb20.Name = "gb20"
        Me.gb20.Size = New System.Drawing.Size(7, 60)
        Me.gb20.TabIndex = 27
        Me.gb20.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb20.Value = 27.0!
        '
        'gb21
        '
        Me.gb21.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb21.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb21.BorderRadius = 3
        Me.gb21.Location = New System.Drawing.Point(209, 208)
        Me.gb21.Maximum = 100
        Me.gb21.Minimum = 0
        Me.gb21.Name = "gb21"
        Me.gb21.Size = New System.Drawing.Size(7, 60)
        Me.gb21.TabIndex = 28
        Me.gb21.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb21.Value = 28.0!
        '
        'gb22
        '
        Me.gb22.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb22.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb22.BorderRadius = 3
        Me.gb22.Location = New System.Drawing.Point(218, 208)
        Me.gb22.Maximum = 100
        Me.gb22.Minimum = 0
        Me.gb22.Name = "gb22"
        Me.gb22.Size = New System.Drawing.Size(7, 60)
        Me.gb22.TabIndex = 29
        Me.gb22.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb22.Value = 35.0!
        '
        'gb23
        '
        Me.gb23.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb23.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb23.BorderRadius = 3
        Me.gb23.Location = New System.Drawing.Point(227, 208)
        Me.gb23.Maximum = 100
        Me.gb23.Minimum = 0
        Me.gb23.Name = "gb23"
        Me.gb23.Size = New System.Drawing.Size(7, 60)
        Me.gb23.TabIndex = 30
        Me.gb23.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb23.Value = 47.0!
        '
        'gb24
        '
        Me.gb24.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb24.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb24.BorderRadius = 3
        Me.gb24.Location = New System.Drawing.Point(236, 208)
        Me.gb24.Maximum = 100
        Me.gb24.Minimum = 0
        Me.gb24.Name = "gb24"
        Me.gb24.Size = New System.Drawing.Size(7, 60)
        Me.gb24.TabIndex = 31
        Me.gb24.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb24.Value = 57.0!
        '
        'gb25
        '
        Me.gb25.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb25.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb25.BorderRadius = 3
        Me.gb25.Location = New System.Drawing.Point(245, 208)
        Me.gb25.Maximum = 100
        Me.gb25.Minimum = 0
        Me.gb25.Name = "gb25"
        Me.gb25.Size = New System.Drawing.Size(7, 60)
        Me.gb25.TabIndex = 32
        Me.gb25.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb25.Value = 61.0!
        '
        'gb26
        '
        Me.gb26.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb26.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb26.BorderRadius = 3
        Me.gb26.Location = New System.Drawing.Point(254, 208)
        Me.gb26.Maximum = 100
        Me.gb26.Minimum = 0
        Me.gb26.Name = "gb26"
        Me.gb26.Size = New System.Drawing.Size(7, 60)
        Me.gb26.TabIndex = 33
        Me.gb26.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb26.Value = 54.0!
        '
        'gb27
        '
        Me.gb27.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb27.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb27.BorderRadius = 3
        Me.gb27.Location = New System.Drawing.Point(263, 208)
        Me.gb27.Maximum = 100
        Me.gb27.Minimum = 0
        Me.gb27.Name = "gb27"
        Me.gb27.Size = New System.Drawing.Size(7, 60)
        Me.gb27.TabIndex = 34
        Me.gb27.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb27.Value = 40.0!
        '
        'gb28
        '
        Me.gb28.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb28.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb28.BorderRadius = 3
        Me.gb28.Location = New System.Drawing.Point(272, 208)
        Me.gb28.Maximum = 100
        Me.gb28.Minimum = 0
        Me.gb28.Name = "gb28"
        Me.gb28.Size = New System.Drawing.Size(7, 60)
        Me.gb28.TabIndex = 35
        Me.gb28.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb28.Value = 22.0!
        '
        'gb29
        '
        Me.gb29.BarColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.gb29.BarGradientColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.gb29.BorderRadius = 3
        Me.gb29.Location = New System.Drawing.Point(281, 208)
        Me.gb29.Maximum = 100
        Me.gb29.Minimum = 0
        Me.gb29.Name = "gb29"
        Me.gb29.Size = New System.Drawing.Size(7, 60)
        Me.gb29.TabIndex = 36
        Me.gb29.TrackColor = System.Drawing.Color.FromArgb(40, 44, 58)
        Me.gb29.Value = 9.0!
        '
        'lblGr
        '
        Me.lblGr.AutoSize = False
        Me.lblGr.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblGr.ForeColor = System.Drawing.Color.FromArgb(140, 148, 166)
        Me.lblGr.Location = New System.Drawing.Point(20, 272)
        Me.lblGr.Name = "lblGr"
        Me.lblGr.Size = New System.Drawing.Size(264, 18)
        Me.lblGr.TabIndex = 37
        Me.lblGr.Text = "Utilization over 60 seconds"
        Me.lblGr.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblRs0
        '
        Me.lblRs0.AutoSize = False
        Me.lblRs0.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblRs0.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.lblRs0.Location = New System.Drawing.Point(20, 300)
        Me.lblRs0.Name = "lblRs0"
        Me.lblRs0.Size = New System.Drawing.Size(100, 20)
        Me.lblRs0.TabIndex = 38
        Me.lblRs0.Text = "Memory  61%"
        Me.lblRs0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pbRs0
        '
        Me.pbRs0.BarColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.pbRs0.BarGradientColor = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.pbRs0.BorderRadius = 5
        Me.pbRs0.Location = New System.Drawing.Point(126, 305)
        Me.pbRs0.Name = "pbRs0"
        Me.pbRs0.Size = New System.Drawing.Size(158, 10)
        Me.pbRs0.TabIndex = 39
        Me.pbRs0.TrackColor = System.Drawing.Color.FromArgb(48, 52, 68)
        Me.pbRs0.Value = 61.0!
        '
        'lblRs1
        '
        Me.lblRs1.AutoSize = False
        Me.lblRs1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblRs1.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.lblRs1.Location = New System.Drawing.Point(20, 330)
        Me.lblRs1.Name = "lblRs1"
        Me.lblRs1.Size = New System.Drawing.Size(100, 20)
        Me.lblRs1.TabIndex = 40
        Me.lblRs1.Text = "Disk  2%"
        Me.lblRs1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pbRs1
        '
        Me.pbRs1.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.pbRs1.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.pbRs1.BorderRadius = 5
        Me.pbRs1.Location = New System.Drawing.Point(126, 335)
        Me.pbRs1.Name = "pbRs1"
        Me.pbRs1.Size = New System.Drawing.Size(158, 10)
        Me.pbRs1.TabIndex = 41
        Me.pbRs1.TrackColor = System.Drawing.Color.FromArgb(48, 52, 68)
        Me.pbRs1.Value = 2.0!
        '
        'lblRs2
        '
        Me.lblRs2.AutoSize = False
        Me.lblRs2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblRs2.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.lblRs2.Location = New System.Drawing.Point(20, 360)
        Me.lblRs2.Name = "lblRs2"
        Me.lblRs2.Size = New System.Drawing.Size(100, 20)
        Me.lblRs2.TabIndex = 42
        Me.lblRs2.Text = "Network  0%"
        Me.lblRs2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pbRs2
        '
        Me.pbRs2.BarColor = System.Drawing.Color.FromArgb(250, 204, 21)
        Me.pbRs2.BarGradientColor = System.Drawing.Color.FromArgb(251, 146, 60)
        Me.pbRs2.BorderRadius = 5
        Me.pbRs2.Location = New System.Drawing.Point(126, 365)
        Me.pbRs2.Name = "pbRs2"
        Me.pbRs2.Size = New System.Drawing.Size(158, 10)
        Me.pbRs2.TabIndex = 43
        Me.pbRs2.TrackColor = System.Drawing.Color.FromArgb(48, 52, 68)
        Me.pbRs2.Value = 0.0!
        '
        'cardSel
        '
        Me.cardSel.Controls.Add(Me.lblSelT)
        Me.cardSel.Controls.Add(Me.plSelHi)
        Me.cardSel.Controls.Add(Me.lblK0)
        Me.cardSel.Controls.Add(Me.lblV0)
        Me.cardSel.Controls.Add(Me.lblK1)
        Me.cardSel.Controls.Add(Me.lblV1)
        Me.cardSel.Controls.Add(Me.lblK2)
        Me.cardSel.Controls.Add(Me.lblV2)
        Me.cardSel.Controls.Add(Me.lblK3)
        Me.cardSel.Controls.Add(Me.lblV3)
        Me.cardSel.Controls.Add(Me.lblK4)
        Me.cardSel.Controls.Add(Me.lblV4)
        Me.cardSel.Controls.Add(Me.sepSel)
        Me.cardSel.Controls.Add(Me.chkTop)
        Me.cardSel.Controls.Add(Me.lblEff)
        Me.cardSel.Controls.Add(Me.swEff)
        Me.cardSel.Controls.Add(Me.btnEnd2)
        Me.cardSel.BorderColor = System.Drawing.Color.FromArgb(52, 56, 70)
        Me.cardSel.BorderRadius = 16
        Me.cardSel.BorderThickness = 1
        Me.cardSel.FillColor = System.Drawing.Color.FromArgb(31, 34, 43)
        Me.cardSel.Location = New System.Drawing.Point(1040, 420)
        Me.cardSel.Name = "cardSel"
        Me.cardSel.Size = New System.Drawing.Size(304, 332)
        Me.cardSel.TabIndex = 3
        '
        'lblSelT
        '
        Me.lblSelT.AutoSize = False
        Me.lblSelT.Font = New System.Drawing.Font("Segoe UI", 12.5!, System.Drawing.FontStyle.Bold)
        Me.lblSelT.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.lblSelT.Location = New System.Drawing.Point(20, 12)
        Me.lblSelT.Name = "lblSelT"
        Me.lblSelT.Size = New System.Drawing.Size(200, 26)
        Me.lblSelT.TabIndex = 0
        Me.lblSelT.Text = "Node.js JavaScript"
        Me.lblSelT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'plSelHi
        '
        Me.plSelHi.AutoSize = False
        Me.plSelHi.BackGradientColor = System.Drawing.Color.FromArgb(80, 56, 20)
        Me.plSelHi.BorderRadius = 11
        Me.plSelHi.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.plSelHi.ForeColor = System.Drawing.Color.FromArgb(255, 200, 100)
        Me.plSelHi.Location = New System.Drawing.Point(208, 14)
        Me.plSelHi.Name = "plSelHi"
        Me.plSelHi.Size = New System.Drawing.Size(76, 22)
        Me.plSelHi.TabIndex = 1
        Me.plSelHi.Text = "High CPU"
        Me.plSelHi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblK0
        '
        Me.lblK0.AutoSize = False
        Me.lblK0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblK0.ForeColor = System.Drawing.Color.FromArgb(140, 148, 166)
        Me.lblK0.Location = New System.Drawing.Point(20, 52)
        Me.lblK0.Name = "lblK0"
        Me.lblK0.Size = New System.Drawing.Size(80, 24)
        Me.lblK0.TabIndex = 2
        Me.lblK0.Text = "PID"
        Me.lblK0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblV0
        '
        Me.lblV0.AutoSize = False
        Me.lblV0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblV0.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.lblV0.Location = New System.Drawing.Point(100, 52)
        Me.lblV0.Name = "lblV0"
        Me.lblV0.Size = New System.Drawing.Size(184, 24)
        Me.lblV0.TabIndex = 3
        Me.lblV0.Text = "14820"
        Me.lblV0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblK1
        '
        Me.lblK1.AutoSize = False
        Me.lblK1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblK1.ForeColor = System.Drawing.Color.FromArgb(140, 148, 166)
        Me.lblK1.Location = New System.Drawing.Point(20, 82)
        Me.lblK1.Name = "lblK1"
        Me.lblK1.Size = New System.Drawing.Size(80, 24)
        Me.lblK1.TabIndex = 4
        Me.lblK1.Text = "User"
        Me.lblK1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblV1
        '
        Me.lblV1.AutoSize = False
        Me.lblV1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblV1.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.lblV1.Location = New System.Drawing.Point(100, 82)
        Me.lblV1.Name = "lblV1"
        Me.lblV1.Size = New System.Drawing.Size(184, 24)
        Me.lblV1.TabIndex = 5
        Me.lblV1.Text = "alex"
        Me.lblV1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblK2
        '
        Me.lblK2.AutoSize = False
        Me.lblK2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblK2.ForeColor = System.Drawing.Color.FromArgb(140, 148, 166)
        Me.lblK2.Location = New System.Drawing.Point(20, 112)
        Me.lblK2.Name = "lblK2"
        Me.lblK2.Size = New System.Drawing.Size(80, 24)
        Me.lblK2.TabIndex = 6
        Me.lblK2.Text = "Threads"
        Me.lblK2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblV2
        '
        Me.lblV2.AutoSize = False
        Me.lblV2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblV2.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.lblV2.Location = New System.Drawing.Point(100, 112)
        Me.lblV2.Name = "lblV2"
        Me.lblV2.Size = New System.Drawing.Size(184, 24)
        Me.lblV2.TabIndex = 7
        Me.lblV2.Text = "42"
        Me.lblV2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblK3
        '
        Me.lblK3.AutoSize = False
        Me.lblK3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblK3.ForeColor = System.Drawing.Color.FromArgb(140, 148, 166)
        Me.lblK3.Location = New System.Drawing.Point(20, 142)
        Me.lblK3.Name = "lblK3"
        Me.lblK3.Size = New System.Drawing.Size(80, 24)
        Me.lblK3.TabIndex = 8
        Me.lblK3.Text = "Started"
        Me.lblK3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblV3
        '
        Me.lblV3.AutoSize = False
        Me.lblV3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblV3.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.lblV3.Location = New System.Drawing.Point(100, 142)
        Me.lblV3.Name = "lblV3"
        Me.lblV3.Size = New System.Drawing.Size(184, 24)
        Me.lblV3.TabIndex = 9
        Me.lblV3.Text = "09:12"
        Me.lblV3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblK4
        '
        Me.lblK4.AutoSize = False
        Me.lblK4.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblK4.ForeColor = System.Drawing.Color.FromArgb(140, 148, 166)
        Me.lblK4.Location = New System.Drawing.Point(20, 172)
        Me.lblK4.Name = "lblK4"
        Me.lblK4.Size = New System.Drawing.Size(80, 24)
        Me.lblK4.TabIndex = 10
        Me.lblK4.Text = "Path"
        Me.lblK4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblV4
        '
        Me.lblV4.AutoSize = False
        Me.lblV4.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblV4.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.lblV4.Location = New System.Drawing.Point(100, 172)
        Me.lblV4.Name = "lblV4"
        Me.lblV4.Size = New System.Drawing.Size(184, 24)
        Me.lblV4.TabIndex = 11
        Me.lblV4.Text = "C:\Program Files\nodejs"
        Me.lblV4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sepSel
        '
        Me.sepSel.LineColor = System.Drawing.Color.FromArgb(62, 68, 86)
        Me.sepSel.Location = New System.Drawing.Point(18, 208)
        Me.sepSel.Name = "sepSel"
        Me.sepSel.Size = New System.Drawing.Size(268, 10)
        Me.sepSel.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepSel.TabIndex = 12
        '
        'chkTop
        '
        Me.chkTop.CheckMarkColor = System.Drawing.Color.FromArgb(18, 30, 10)
        Me.chkTop.Checked = True
        Me.chkTop.CheckedColor = System.Drawing.Color.FromArgb(163, 230, 53)
        Me.chkTop.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.chkTop.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.chkTop.HoverHalo = True
        Me.chkTop.Location = New System.Drawing.Point(20, 222)
        Me.chkTop.Name = "chkTop"
        Me.chkTop.Size = New System.Drawing.Size(260, 24)
        Me.chkTop.TabIndex = 13
        Me.chkTop.Text = "Always on top"
        '
        'lblEff
        '
        Me.lblEff.AutoSize = False
        Me.lblEff.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblEff.ForeColor = System.Drawing.Color.FromArgb(240, 243, 248)
        Me.lblEff.Location = New System.Drawing.Point(20, 254)
        Me.lblEff.Name = "lblEff"
        Me.lblEff.Size = New System.Drawing.Size(170, 26)
        Me.lblEff.TabIndex = 14
        Me.lblEff.Text = "Efficiency mode"
        Me.lblEff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swEff
        '
        Me.swEff.Checked = False
        Me.swEff.Location = New System.Drawing.Point(224, 254)
        Me.swEff.Name = "swEff"
        Me.swEff.Preset = monstermcGuiDll.MSwitchPreset.Green
        Me.swEff.Size = New System.Drawing.Size(60, 26)
        Me.swEff.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swEff.SwitchWidth = 50
        Me.swEff.TabIndex = 15
        Me.swEff.ThumbColorOff = System.Drawing.Color.White
        Me.swEff.TrackColorOff = System.Drawing.Color.FromArgb(70, 76, 96)
        '
        'btnEnd2
        '
        Me.btnEnd2.BorderRadius = 10
        Me.btnEnd2.FillColor = System.Drawing.Color.FromArgb(248, 113, 113)
        Me.btnEnd2.FillColor2 = System.Drawing.Color.FromArgb(220, 60, 80)
        Me.btnEnd2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnEnd2.ForeColor = System.Drawing.Color.White
        Me.btnEnd2.HoverColor = System.Drawing.Color.FromArgb(252, 140, 140)
        Me.btnEnd2.HoverColor2 = System.Drawing.Color.FromArgb(238, 90, 105)
        Me.btnEnd2.Location = New System.Drawing.Point(20, 286)
        Me.btnEnd2.Name = "btnEnd2"
        Me.btnEnd2.PressedColor = System.Drawing.Color.FromArgb(190, 50, 70)
        Me.btnEnd2.PressedColor2 = System.Drawing.Color.FromArgb(160, 36, 56)
        Me.btnEnd2.Size = New System.Drawing.Size(264, 36)
        Me.btnEnd2.TabIndex = 16
        Me.btnEnd2.Text = "End task"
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
        'FormTaskManager
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(22, 24, 30)
        Me.ClientSize = New System.Drawing.Size(1360, 820)
        Me.Controls.Add(Me.bg)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormTaskManager"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Task Manager"
        Me.bg.ResumeLayout(False)
        Me.header.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.rail.ResumeLayout(False)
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
        Me.pr9.ResumeLayout(False)
        Me.pr10.ResumeLayout(False)
        Me.cardPerf.ResumeLayout(False)
        Me.cardSel.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents bg As monstermcGuiDll.MGradientPanel
    Friend WithEvents header As monstermcGuiDll.MPanel
    Friend WithEvents avBrand As monstermcGuiDll.MCircleButton
    Friend WithEvents lblBrand As monstermcGuiDll.MLabel
    Friend WithEvents txtSearch As monstermcGuiDll.MTextBox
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
    Friend WithEvents navSet As monstermcGuiDll.MGradientButton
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
    Friend WithEvents pr9 As monstermcGuiDll.MPanel
    Friend WithEvents av9 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm9 As monstermcGuiDll.MLabel
    Friend WithEvents st9 As monstermcGuiDll.MLabel
    Friend WithEvents cc9 As monstermcGuiDll.MLabel
    Friend WithEvents cm9 As monstermcGuiDll.MLabel
    Friend WithEvents cd9 As monstermcGuiDll.MLabel
    Friend WithEvents cn9 As monstermcGuiDll.MLabel
    Friend WithEvents pr10 As monstermcGuiDll.MPanel
    Friend WithEvents av10 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm10 As monstermcGuiDll.MLabel
    Friend WithEvents st10 As monstermcGuiDll.MLabel
    Friend WithEvents cc10 As monstermcGuiDll.MLabel
    Friend WithEvents cm10 As monstermcGuiDll.MLabel
    Friend WithEvents cd10 As monstermcGuiDll.MLabel
    Friend WithEvents cn10 As monstermcGuiDll.MLabel
    Friend WithEvents cardPerf As monstermcGuiDll.MPanel
    Friend WithEvents lblPerfT As monstermcGuiDll.MLabel
    Friend WithEvents lblCpuM As monstermcGuiDll.MLabel
    Friend WithEvents gaCpu As monstermcGuiDll.MRadialGauge
    Friend WithEvents lblSpd As monstermcGuiDll.MLabel
    Friend WithEvents lblSpd2 As monstermcGuiDll.MLabel
    Friend WithEvents lblProcN As monstermcGuiDll.MLabel
    Friend WithEvents lblProcN2 As monstermcGuiDll.MLabel
    Friend WithEvents gb0 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb1 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb2 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb3 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb4 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb5 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb6 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb7 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb8 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb9 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb10 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb11 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb12 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb13 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb14 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb15 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb16 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb17 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb18 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb19 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb20 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb21 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb22 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb23 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb24 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb25 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb26 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb27 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb28 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents gb29 As monstermcGuiDll.MVerticalProgressBar
    Friend WithEvents lblGr As monstermcGuiDll.MLabel
    Friend WithEvents lblRs0 As monstermcGuiDll.MLabel
    Friend WithEvents pbRs0 As monstermcGuiDll.MProgressBar
    Friend WithEvents lblRs1 As monstermcGuiDll.MLabel
    Friend WithEvents pbRs1 As monstermcGuiDll.MProgressBar
    Friend WithEvents lblRs2 As monstermcGuiDll.MLabel
    Friend WithEvents pbRs2 As monstermcGuiDll.MProgressBar
    Friend WithEvents cardSel As monstermcGuiDll.MPanel
    Friend WithEvents lblSelT As monstermcGuiDll.MLabel
    Friend WithEvents plSelHi As monstermcGuiDll.MLabel
    Friend WithEvents lblK0 As monstermcGuiDll.MLabel
    Friend WithEvents lblV0 As monstermcGuiDll.MLabel
    Friend WithEvents lblK1 As monstermcGuiDll.MLabel
    Friend WithEvents lblV1 As monstermcGuiDll.MLabel
    Friend WithEvents lblK2 As monstermcGuiDll.MLabel
    Friend WithEvents lblV2 As monstermcGuiDll.MLabel
    Friend WithEvents lblK3 As monstermcGuiDll.MLabel
    Friend WithEvents lblV3 As monstermcGuiDll.MLabel
    Friend WithEvents lblK4 As monstermcGuiDll.MLabel
    Friend WithEvents lblV4 As monstermcGuiDll.MLabel
    Friend WithEvents sepSel As monstermcGuiDll.MHSeparator
    Friend WithEvents chkTop As monstermcGuiDll.MCheckBox
    Friend WithEvents lblEff As monstermcGuiDll.MLabel
    Friend WithEvents swEff As monstermcGuiDll.MToggleSwitch
    Friend WithEvents btnEnd2 As monstermcGuiDll.MGradientButton
    Friend WithEvents shadow As monstermcGuiDll.MShadowForm
    Friend WithEvents resizer As monstermcGuiDll.MResizeForm
    Friend WithEvents dragger As monstermcGuiDll.MDragControl
    Friend WithEvents closer As monstermcGuiDll.MCloseForm
End Class