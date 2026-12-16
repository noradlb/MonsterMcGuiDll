' monstermcGui Test Desgin Libary - Design 12: "Clean Pulse" (dark, frameless, no theme frame)
' Window chrome is built from standalone components: MGradientPanel + MPanel header + MControlBox + MShadowForm + MResizeForm + MDragControl + MCloseForm.
' Add a Form named FormCleanPulse and replace its Designer file with this one.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormCleanPulse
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
        Me.pLic = New monstermcGuiDll.MLabel()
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
        Me.upg = New monstermcGuiDll.MPanel()
        Me.lblUp1 = New monstermcGuiDll.MLabel()
        Me.lblUp2 = New monstermcGuiDll.MLabel()
        Me.btnUp = New monstermcGuiDll.MGradientButton()
        Me.cardHero = New monstermcGuiDll.MPanel()
        Me.ringHealth = New monstermcGuiDll.MCircleProgressBar()
        Me.lblHeroT = New monstermcGuiDll.MLabel()
        Me.lblHeroS = New monstermcGuiDll.MLabel()
        Me.hp0 = New monstermcGuiDll.MLabel()
        Me.hp1 = New monstermcGuiDll.MLabel()
        Me.hp2 = New monstermcGuiDll.MLabel()
        Me.hp3 = New monstermcGuiDll.MLabel()
        Me.btnAnalyze = New monstermcGuiDll.MGradientButton()
        Me.btnRunNow = New monstermcGuiDll.MGradientButton()
        Me.lblLast = New monstermcGuiDll.MLabel()
        Me.lblNext = New monstermcGuiDll.MLabel()
        Me.tbSchedule = New monstermcGuiDll.MToggleSwitch()
        Me.lblSched = New monstermcGuiDll.MLabel()
        Me.st0 = New monstermcGuiDll.MPanel()
        Me.stT0 = New monstermcGuiDll.MLabel()
        Me.stV0 = New monstermcGuiDll.MLabel()
        Me.stR0 = New monstermcGuiDll.MCircleProgressBar()
        Me.stH0 = New monstermcGuiDll.MButtonHoverEffect()
        Me.st1 = New monstermcGuiDll.MPanel()
        Me.stT1 = New monstermcGuiDll.MLabel()
        Me.stV1 = New monstermcGuiDll.MLabel()
        Me.stR1 = New monstermcGuiDll.MCircleProgressBar()
        Me.stH1 = New monstermcGuiDll.MButtonHoverEffect()
        Me.st2 = New monstermcGuiDll.MPanel()
        Me.stT2 = New monstermcGuiDll.MLabel()
        Me.stV2 = New monstermcGuiDll.MLabel()
        Me.stR2 = New monstermcGuiDll.MCircleProgressBar()
        Me.stH2 = New monstermcGuiDll.MButtonHoverEffect()
        Me.st3 = New monstermcGuiDll.MPanel()
        Me.stT3 = New monstermcGuiDll.MLabel()
        Me.stV3 = New monstermcGuiDll.MLabel()
        Me.stR3 = New monstermcGuiDll.MCircleProgressBar()
        Me.stH3 = New monstermcGuiDll.MButtonHoverEffect()
        Me.cardClean = New monstermcGuiDll.MPanel()
        Me.lblCcT = New monstermcGuiDll.MLabel()
        Me.lnkSel = New monstermcGuiDll.MLinkLabel()
        Me.sepCc = New monstermcGuiDll.MHSeparator()
        Me.lblCol0 = New monstermcGuiDll.MLabel()
        Me.cb0_0 = New monstermcGuiDll.MCheckBox()
        Me.sz0_0 = New monstermcGuiDll.MLabel()
        Me.pb0_0 = New monstermcGuiDll.MProgressBar()
        Me.cb0_1 = New monstermcGuiDll.MCheckBox()
        Me.sz0_1 = New monstermcGuiDll.MLabel()
        Me.pb0_1 = New monstermcGuiDll.MProgressBar()
        Me.cb0_2 = New monstermcGuiDll.MCheckBox()
        Me.sz0_2 = New monstermcGuiDll.MLabel()
        Me.pb0_2 = New monstermcGuiDll.MProgressBar()
        Me.cb0_3 = New monstermcGuiDll.MCheckBox()
        Me.sz0_3 = New monstermcGuiDll.MLabel()
        Me.pb0_3 = New monstermcGuiDll.MProgressBar()
        Me.cb0_4 = New monstermcGuiDll.MCheckBox()
        Me.sz0_4 = New monstermcGuiDll.MLabel()
        Me.pb0_4 = New monstermcGuiDll.MProgressBar()
        Me.lblCol1 = New monstermcGuiDll.MLabel()
        Me.cb1_0 = New monstermcGuiDll.MCheckBox()
        Me.sz1_0 = New monstermcGuiDll.MLabel()
        Me.pb1_0 = New monstermcGuiDll.MProgressBar()
        Me.cb1_1 = New monstermcGuiDll.MCheckBox()
        Me.sz1_1 = New monstermcGuiDll.MLabel()
        Me.pb1_1 = New monstermcGuiDll.MProgressBar()
        Me.cb1_2 = New monstermcGuiDll.MCheckBox()
        Me.sz1_2 = New monstermcGuiDll.MLabel()
        Me.pb1_2 = New monstermcGuiDll.MProgressBar()
        Me.cb1_3 = New monstermcGuiDll.MCheckBox()
        Me.sz1_3 = New monstermcGuiDll.MLabel()
        Me.pb1_3 = New monstermcGuiDll.MProgressBar()
        Me.cb1_4 = New monstermcGuiDll.MCheckBox()
        Me.sz1_4 = New monstermcGuiDll.MLabel()
        Me.pb1_4 = New monstermcGuiDll.MProgressBar()
        Me.lblCcN = New monstermcGuiDll.MLabel()
        Me.swClose = New monstermcGuiDll.MToggleSwitch()
        Me.cardReady = New monstermcGuiDll.MPanel()
        Me.lblRdT = New monstermcGuiDll.MLabel()
        Me.ringReady = New monstermcGuiDll.MCircleProgressBar()
        Me.lblRdV = New monstermcGuiDll.MLabel()
        Me.lblRdS = New monstermcGuiDll.MLabel()
        Me.btnClean = New monstermcGuiDll.MGradientButton()
        Me.cardDrive = New monstermcGuiDll.MPanel()
        Me.lblDrT = New monstermcGuiDll.MLabel()
        Me.lblDn0 = New monstermcGuiDll.MLabel()
        Me.lblDu0 = New monstermcGuiDll.MLabel()
        Me.pbDr0 = New monstermcGuiDll.MProgressBar()
        Me.lblDn1 = New monstermcGuiDll.MLabel()
        Me.lblDu1 = New monstermcGuiDll.MLabel()
        Me.pbDr1 = New monstermcGuiDll.MProgressBar()
        Me.lblDn2 = New monstermcGuiDll.MLabel()
        Me.lblDu2 = New monstermcGuiDll.MLabel()
        Me.pbDr2 = New monstermcGuiDll.MProgressBar()
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.bg.SuspendLayout()
        Me.header.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.rail.SuspendLayout()
        Me.upg.SuspendLayout()
        Me.cardHero.SuspendLayout()
        Me.st0.SuspendLayout()
        Me.st1.SuspendLayout()
        Me.st2.SuspendLayout()
        Me.st3.SuspendLayout()
        Me.cardClean.SuspendLayout()
        Me.cardReady.SuspendLayout()
        Me.cardDrive.SuspendLayout()
        Me.SuspendLayout()
        '
        'bg
        '
        Me.bg.Controls.Add(Me.header)
        Me.bg.Controls.Add(Me.pnlRoot)
        Me.bg.BorderRadius = 0
        Me.bg.Dock = System.Windows.Forms.DockStyle.Fill
        Me.bg.EndColor = System.Drawing.Color.FromArgb(26, 12, 26)
        Me.bg.GradientAngle = 135.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Size = New System.Drawing.Size(1280, 870)
        Me.bg.StartColor = System.Drawing.Color.FromArgb(12, 10, 16)
        Me.bg.TabIndex = 0
        '
        'header
        '
        Me.header.Controls.Add(Me.avBrand)
        Me.header.Controls.Add(Me.lblBrand)
        Me.header.Controls.Add(Me.lblBrandSub)
        Me.header.Controls.Add(Me.pLic)
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.BorderRadius = 0
        Me.header.BorderThickness = 0
        Me.header.Elevation = 2
        Me.header.FillColor = System.Drawing.Color.FromArgb(20, 16, 24)
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.ShadowSize = 8
        Me.header.ShowShadow = True
        Me.header.Size = New System.Drawing.Size(1280, 56)
        Me.header.TabIndex = 0
        '
        'avBrand
        '
        Me.avBrand.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.avBrand.ForeColor = System.Drawing.Color.White
        Me.avBrand.Location = New System.Drawing.Point(20, 6)
        Me.avBrand.Name = "avBrand"
        Me.avBrand.PlaceholderColor = System.Drawing.Color.FromArgb(46, 38, 50)
        Me.avBrand.RingColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.avBrand.RingColor2 = System.Drawing.Color.FromArgb(244, 114, 182)
        Me.avBrand.RingThickness = 2
        Me.avBrand.Size = New System.Drawing.Size(44, 44)
        Me.avBrand.TabIndex = 0
        Me.avBrand.Text = "CP"
        '
        'lblBrand
        '
        Me.lblBrand.AutoSize = False
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblBrand.Location = New System.Drawing.Point(76, 10)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Size = New System.Drawing.Size(120, 36)
        Me.lblBrand.TabIndex = 1
        Me.lblBrand.Text = "CleanPulse"
        Me.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblBrandSub
        '
        Me.lblBrandSub.AutoSize = False
        Me.lblBrandSub.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(158, 142, 156)
        Me.lblBrandSub.Location = New System.Drawing.Point(196, 10)
        Me.lblBrandSub.Name = "lblBrandSub"
        Me.lblBrandSub.Size = New System.Drawing.Size(200, 36)
        Me.lblBrandSub.TabIndex = 2
        Me.lblBrandSub.Text = "pc care suite"
        Me.lblBrandSub.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pLic
        '
        Me.pLic.AutoSize = False
        Me.pLic.BackGradientColor = System.Drawing.Color.FromArgb(17, 40, 35)
        Me.pLic.BorderRadius = 12
        Me.pLic.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pLic.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.pLic.Location = New System.Drawing.Point(950, 17)
        Me.pLic.Name = "pLic"
        Me.pLic.Size = New System.Drawing.Size(110, 24)
        Me.pLic.TabIndex = 3
        Me.pLic.Text = "Pro  -  active"
        Me.pLic.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'ctlBox
        '
        Me.ctlBox.BoxStyle = monstermcGuiDll.MControlBoxStyle.Circles
        Me.ctlBox.Location = New System.Drawing.Point(1130, 8)
        Me.ctlBox.Name = "ctlBox"
        Me.ctlBox.ShowMaximize = False
        Me.ctlBox.Size = New System.Drawing.Size(140, 40)
        Me.ctlBox.TabIndex = 4
        '
        'pnlRoot
        '
        Me.pnlRoot.Controls.Add(Me.rail)
        Me.pnlRoot.Controls.Add(Me.cardHero)
        Me.pnlRoot.Controls.Add(Me.st0)
        Me.pnlRoot.Controls.Add(Me.st1)
        Me.pnlRoot.Controls.Add(Me.st2)
        Me.pnlRoot.Controls.Add(Me.st3)
        Me.pnlRoot.Controls.Add(Me.cardClean)
        Me.pnlRoot.Controls.Add(Me.cardReady)
        Me.pnlRoot.Controls.Add(Me.cardDrive)
        Me.pnlRoot.BorderRadius = 0
        Me.pnlRoot.FillColor = System.Drawing.Color.Transparent
        Me.pnlRoot.Location = New System.Drawing.Point(0, 56)
        Me.pnlRoot.Name = "pnlRoot"
        Me.pnlRoot.Size = New System.Drawing.Size(1280, 814)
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
        Me.rail.Controls.Add(Me.upg)
        Me.rail.BorderRadius = 0
        Me.rail.BorderThickness = 0
        Me.rail.FillColor = System.Drawing.Color.FromArgb(20, 16, 24)
        Me.rail.Location = New System.Drawing.Point(0, 0)
        Me.rail.Name = "rail"
        Me.rail.Size = New System.Drawing.Size(220, 814)
        Me.rail.TabIndex = 0
        '
        'nav0
        '
        Me.nav0.BorderRadius = 12
        Me.nav0.FillColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.nav0.FillColor2 = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.nav0.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nav0.ForeColor = System.Drawing.Color.White
        Me.nav0.HoverColor = System.Drawing.Color.FromArgb(244, 63, 110)
        Me.nav0.HoverColor2 = System.Drawing.Color.FromArgb(244, 114, 182)
        Me.nav0.Location = New System.Drawing.Point(12, 16)
        Me.nav0.Name = "nav0"
        Me.nav0.PressedColor = System.Drawing.Color.FromArgb(180, 20, 56)
        Me.nav0.PressedColor2 = System.Drawing.Color.FromArgb(200, 50, 130)
        Me.nav0.Size = New System.Drawing.Size(196, 44)
        Me.nav0.TabIndex = 0
        Me.nav0.Text = "   Health Check"
        Me.nav0.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav1
        '
        Me.nav1.BorderRadius = 12
        Me.nav1.FillColor = System.Drawing.Color.FromArgb(20, 17, 24)
        Me.nav1.FillColor2 = System.Drawing.Color.FromArgb(20, 17, 24)
        Me.nav1.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav1.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.nav1.HoverColor = System.Drawing.Color.FromArgb(40, 32, 46)
        Me.nav1.HoverColor2 = System.Drawing.Color.FromArgb(40, 32, 46)
        Me.nav1.Location = New System.Drawing.Point(12, 68)
        Me.nav1.Name = "nav1"
        Me.nav1.PressedColor = System.Drawing.Color.FromArgb(32, 26, 38)
        Me.nav1.PressedColor2 = System.Drawing.Color.FromArgb(32, 26, 38)
        Me.nav1.Size = New System.Drawing.Size(196, 44)
        Me.nav1.TabIndex = 1
        Me.nav1.Text = "   Custom Clean"
        Me.nav1.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav2
        '
        Me.nav2.BorderRadius = 12
        Me.nav2.FillColor = System.Drawing.Color.FromArgb(20, 17, 24)
        Me.nav2.FillColor2 = System.Drawing.Color.FromArgb(20, 17, 24)
        Me.nav2.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav2.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.nav2.HoverColor = System.Drawing.Color.FromArgb(40, 32, 46)
        Me.nav2.HoverColor2 = System.Drawing.Color.FromArgb(40, 32, 46)
        Me.nav2.Location = New System.Drawing.Point(12, 120)
        Me.nav2.Name = "nav2"
        Me.nav2.PressedColor = System.Drawing.Color.FromArgb(32, 26, 38)
        Me.nav2.PressedColor2 = System.Drawing.Color.FromArgb(32, 26, 38)
        Me.nav2.Size = New System.Drawing.Size(196, 44)
        Me.nav2.TabIndex = 2
        Me.nav2.Text = "   Registry"
        Me.nav2.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav3
        '
        Me.nav3.BorderRadius = 12
        Me.nav3.FillColor = System.Drawing.Color.FromArgb(20, 17, 24)
        Me.nav3.FillColor2 = System.Drawing.Color.FromArgb(20, 17, 24)
        Me.nav3.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav3.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.nav3.HoverColor = System.Drawing.Color.FromArgb(40, 32, 46)
        Me.nav3.HoverColor2 = System.Drawing.Color.FromArgb(40, 32, 46)
        Me.nav3.Location = New System.Drawing.Point(12, 172)
        Me.nav3.Name = "nav3"
        Me.nav3.PressedColor = System.Drawing.Color.FromArgb(32, 26, 38)
        Me.nav3.PressedColor2 = System.Drawing.Color.FromArgb(32, 26, 38)
        Me.nav3.Size = New System.Drawing.Size(196, 44)
        Me.nav3.TabIndex = 3
        Me.nav3.Text = "   Tools"
        Me.nav3.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav4
        '
        Me.nav4.BorderRadius = 12
        Me.nav4.FillColor = System.Drawing.Color.FromArgb(20, 17, 24)
        Me.nav4.FillColor2 = System.Drawing.Color.FromArgb(20, 17, 24)
        Me.nav4.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav4.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.nav4.HoverColor = System.Drawing.Color.FromArgb(40, 32, 46)
        Me.nav4.HoverColor2 = System.Drawing.Color.FromArgb(40, 32, 46)
        Me.nav4.Location = New System.Drawing.Point(12, 224)
        Me.nav4.Name = "nav4"
        Me.nav4.PressedColor = System.Drawing.Color.FromArgb(32, 26, 38)
        Me.nav4.PressedColor2 = System.Drawing.Color.FromArgb(32, 26, 38)
        Me.nav4.Size = New System.Drawing.Size(196, 44)
        Me.nav4.TabIndex = 4
        Me.nav4.Text = "   Performance"
        Me.nav4.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav5
        '
        Me.nav5.BorderRadius = 12
        Me.nav5.FillColor = System.Drawing.Color.FromArgb(20, 17, 24)
        Me.nav5.FillColor2 = System.Drawing.Color.FromArgb(20, 17, 24)
        Me.nav5.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav5.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.nav5.HoverColor = System.Drawing.Color.FromArgb(40, 32, 46)
        Me.nav5.HoverColor2 = System.Drawing.Color.FromArgb(40, 32, 46)
        Me.nav5.Location = New System.Drawing.Point(12, 276)
        Me.nav5.Name = "nav5"
        Me.nav5.PressedColor = System.Drawing.Color.FromArgb(32, 26, 38)
        Me.nav5.PressedColor2 = System.Drawing.Color.FromArgb(32, 26, 38)
        Me.nav5.Size = New System.Drawing.Size(196, 44)
        Me.nav5.TabIndex = 5
        Me.nav5.Text = "   Software update"
        Me.nav5.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'nav6
        '
        Me.nav6.BorderRadius = 12
        Me.nav6.FillColor = System.Drawing.Color.FromArgb(20, 17, 24)
        Me.nav6.FillColor2 = System.Drawing.Color.FromArgb(20, 17, 24)
        Me.nav6.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.nav6.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.nav6.HoverColor = System.Drawing.Color.FromArgb(40, 32, 46)
        Me.nav6.HoverColor2 = System.Drawing.Color.FromArgb(40, 32, 46)
        Me.nav6.Location = New System.Drawing.Point(12, 328)
        Me.nav6.Name = "nav6"
        Me.nav6.PressedColor = System.Drawing.Color.FromArgb(32, 26, 38)
        Me.nav6.PressedColor2 = System.Drawing.Color.FromArgb(32, 26, 38)
        Me.nav6.Size = New System.Drawing.Size(196, 44)
        Me.nav6.TabIndex = 6
        Me.nav6.Text = "   Settings"
        Me.nav6.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'upg
        '
        Me.upg.Controls.Add(Me.lblUp1)
        Me.upg.Controls.Add(Me.lblUp2)
        Me.upg.Controls.Add(Me.btnUp)
        Me.upg.BorderColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.upg.BorderRadius = 16
        Me.upg.BorderThickness = 1
        Me.upg.FillColor = System.Drawing.Color.FromArgb(60, 20, 50)
        Me.upg.FillGradientColor = System.Drawing.Color.FromArgb(120, 30, 70)
        Me.upg.GradientAngle = 30.0!
        Me.upg.Location = New System.Drawing.Point(12, 654)
        Me.upg.Name = "upg"
        Me.upg.Size = New System.Drawing.Size(196, 144)
        Me.upg.TabIndex = 7
        '
        'lblUp1
        '
        Me.lblUp1.AutoSize = False
        Me.lblUp1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblUp1.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblUp1.Location = New System.Drawing.Point(16, 12)
        Me.lblUp1.Name = "lblUp1"
        Me.lblUp1.Size = New System.Drawing.Size(164, 24)
        Me.lblUp1.TabIndex = 0
        Me.lblUp1.Text = "Go Premium"
        Me.lblUp1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblUp2
        '
        Me.lblUp2.AutoSize = False
        Me.lblUp2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblUp2.ForeColor = System.Drawing.Color.FromArgb(240, 210, 230)
        Me.lblUp2.Location = New System.Drawing.Point(16, 38)
        Me.lblUp2.Name = "lblUp2"
        Me.lblUp2.Size = New System.Drawing.Size(164, 38)
        Me.lblUp2.TabIndex = 1
        Me.lblUp2.Text = "Real-time monitoring and automatic updates"
        Me.lblUp2.WordWrap = True
        '
        'btnUp
        '
        Me.btnUp.BorderRadius = 10
        Me.btnUp.FillColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnUp.FillColor2 = System.Drawing.Color.FromArgb(250, 230, 240)
        Me.btnUp.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnUp.ForeColor = System.Drawing.Color.FromArgb(180, 20, 56)
        Me.btnUp.HoverColor = System.Drawing.Color.FromArgb(255, 245, 250)
        Me.btnUp.HoverColor2 = System.Drawing.Color.FromArgb(250, 215, 235)
        Me.btnUp.Location = New System.Drawing.Point(16, 92)
        Me.btnUp.Name = "btnUp"
        Me.btnUp.PressedColor = System.Drawing.Color.FromArgb(240, 215, 230)
        Me.btnUp.PressedColor2 = System.Drawing.Color.FromArgb(230, 200, 220)
        Me.btnUp.Size = New System.Drawing.Size(164, 36)
        Me.btnUp.TabIndex = 2
        Me.btnUp.Text = "Upgrade"
        '
        'cardHero
        '
        Me.cardHero.Controls.Add(Me.ringHealth)
        Me.cardHero.Controls.Add(Me.lblHeroT)
        Me.cardHero.Controls.Add(Me.lblHeroS)
        Me.cardHero.Controls.Add(Me.hp0)
        Me.cardHero.Controls.Add(Me.hp1)
        Me.cardHero.Controls.Add(Me.hp2)
        Me.cardHero.Controls.Add(Me.hp3)
        Me.cardHero.Controls.Add(Me.btnAnalyze)
        Me.cardHero.Controls.Add(Me.btnRunNow)
        Me.cardHero.Controls.Add(Me.lblLast)
        Me.cardHero.Controls.Add(Me.lblNext)
        Me.cardHero.Controls.Add(Me.tbSchedule)
        Me.cardHero.Controls.Add(Me.lblSched)
        Me.cardHero.BorderColor = System.Drawing.Color.FromArgb(52, 42, 56)
        Me.cardHero.BorderRadius = 18
        Me.cardHero.BorderThickness = 1
        Me.cardHero.FillColor = System.Drawing.Color.FromArgb(26, 22, 30)
        Me.cardHero.Location = New System.Drawing.Point(236, 12)
        Me.cardHero.Name = "cardHero"
        Me.cardHero.Size = New System.Drawing.Size(1028, 250)
        Me.cardHero.TabIndex = 1
        '
        'ringHealth
        '
        Me.ringHealth.BarColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.ringHealth.BarGradientColor = System.Drawing.Color.FromArgb(244, 114, 182)
        Me.ringHealth.Font = New System.Drawing.Font("Segoe UI", 26.0!, System.Drawing.FontStyle.Bold)
        Me.ringHealth.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.ringHealth.Location = New System.Drawing.Point(34, 36)
        Me.ringHealth.Name = "ringHealth"
        Me.ringHealth.ShowText = True
        Me.ringHealth.Size = New System.Drawing.Size(176, 176)
        Me.ringHealth.SubText = "Health score"
        Me.ringHealth.TabIndex = 0
        Me.ringHealth.Thickness = 14
        Me.ringHealth.TrackColor = System.Drawing.Color.FromArgb(48, 38, 54)
        Me.ringHealth.Value = 92
        '
        'lblHeroT
        '
        Me.lblHeroT.AutoSize = False
        Me.lblHeroT.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeroT.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.lblHeroT.Location = New System.Drawing.Point(244, 34)
        Me.lblHeroT.Name = "lblHeroT"
        Me.lblHeroT.Size = New System.Drawing.Size(560, 40)
        Me.lblHeroT.TabIndex = 1
        Me.lblHeroT.Text = "Your PC is running well"
        Me.lblHeroT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblHeroS
        '
        Me.lblHeroS.AutoSize = False
        Me.lblHeroS.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblHeroS.ForeColor = System.Drawing.Color.FromArgb(158, 142, 156)
        Me.lblHeroS.Location = New System.Drawing.Point(244, 76)
        Me.lblHeroS.Name = "lblHeroS"
        Me.lblHeroS.Size = New System.Drawing.Size(600, 24)
        Me.lblHeroS.TabIndex = 2
        Me.lblHeroS.Text = "We found 6.8 GB of files that can be safely removed."
        Me.lblHeroS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hp0
        '
        Me.hp0.AutoSize = False
        Me.hp0.BackGradientColor = System.Drawing.Color.FromArgb(17, 40, 35)
        Me.hp0.BorderRadius = 13
        Me.hp0.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.hp0.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.hp0.Location = New System.Drawing.Point(244, 116)
        Me.hp0.Name = "hp0"
        Me.hp0.Size = New System.Drawing.Size(110, 26)
        Me.hp0.TabIndex = 3
        Me.hp0.Text = "Junk files  OK"
        Me.hp0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'hp1
        '
        Me.hp1.AutoSize = False
        Me.hp1.BackGradientColor = System.Drawing.Color.FromArgb(45, 37, 19)
        Me.hp1.BorderRadius = 13
        Me.hp1.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.hp1.ForeColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.hp1.Location = New System.Drawing.Point(362, 116)
        Me.hp1.Name = "hp1"
        Me.hp1.Size = New System.Drawing.Size(110, 26)
        Me.hp1.TabIndex = 4
        Me.hp1.Text = "Privacy  Check"
        Me.hp1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'hp2
        '
        Me.hp2.AutoSize = False
        Me.hp2.BackGradientColor = System.Drawing.Color.FromArgb(45, 37, 19)
        Me.hp2.BorderRadius = 13
        Me.hp2.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.hp2.ForeColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.hp2.Location = New System.Drawing.Point(480, 116)
        Me.hp2.Name = "hp2"
        Me.hp2.Size = New System.Drawing.Size(110, 26)
        Me.hp2.TabIndex = 5
        Me.hp2.Text = "Startup  Check"
        Me.hp2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'hp3
        '
        Me.hp3.AutoSize = False
        Me.hp3.BackGradientColor = System.Drawing.Color.FromArgb(17, 40, 35)
        Me.hp3.BorderRadius = 13
        Me.hp3.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.hp3.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.hp3.Location = New System.Drawing.Point(598, 116)
        Me.hp3.Name = "hp3"
        Me.hp3.Size = New System.Drawing.Size(110, 26)
        Me.hp3.TabIndex = 6
        Me.hp3.Text = "Registry  OK"
        Me.hp3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnAnalyze
        '
        Me.btnAnalyze.BorderRadius = 16
        Me.btnAnalyze.FillColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.btnAnalyze.FillColor2 = System.Drawing.Color.FromArgb(244, 114, 182)
        Me.btnAnalyze.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.btnAnalyze.ForeColor = System.Drawing.Color.White
        Me.btnAnalyze.HoverColor = System.Drawing.Color.FromArgb(244, 63, 110)
        Me.btnAnalyze.HoverColor2 = System.Drawing.Color.FromArgb(249, 148, 200)
        Me.btnAnalyze.Location = New System.Drawing.Point(244, 164)
        Me.btnAnalyze.Name = "btnAnalyze"
        Me.btnAnalyze.PressedColor = System.Drawing.Color.FromArgb(180, 20, 56)
        Me.btnAnalyze.PressedColor2 = System.Drawing.Color.FromArgb(200, 80, 150)
        Me.btnAnalyze.Size = New System.Drawing.Size(230, 54)
        Me.btnAnalyze.TabIndex = 7
        Me.btnAnalyze.Text = "Analyze now"
        '
        'btnRunNow
        '
        Me.btnRunNow.BorderRadius = 16
        Me.btnRunNow.FillColor = System.Drawing.Color.FromArgb(56, 46, 62)
        Me.btnRunNow.FillColor2 = System.Drawing.Color.FromArgb(42, 34, 48)
        Me.btnRunNow.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Bold)
        Me.btnRunNow.ForeColor = System.Drawing.Color.White
        Me.btnRunNow.HoverColor = System.Drawing.Color.FromArgb(80, 66, 88)
        Me.btnRunNow.HoverColor2 = System.Drawing.Color.FromArgb(60, 48, 68)
        Me.btnRunNow.Location = New System.Drawing.Point(486, 164)
        Me.btnRunNow.Name = "btnRunNow"
        Me.btnRunNow.PressedColor = System.Drawing.Color.FromArgb(36, 28, 40)
        Me.btnRunNow.PressedColor2 = System.Drawing.Color.FromArgb(28, 22, 32)
        Me.btnRunNow.Size = New System.Drawing.Size(160, 54)
        Me.btnRunNow.TabIndex = 8
        Me.btnRunNow.Text = "Quick clean"
        '
        'lblLast
        '
        Me.lblLast.AutoSize = False
        Me.lblLast.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblLast.ForeColor = System.Drawing.Color.FromArgb(158, 142, 156)
        Me.lblLast.Location = New System.Drawing.Point(670, 164)
        Me.lblLast.Name = "lblLast"
        Me.lblLast.Size = New System.Drawing.Size(320, 26)
        Me.lblLast.TabIndex = 9
        Me.lblLast.Text = "Last scan: today at 09:14"
        Me.lblLast.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblNext
        '
        Me.lblNext.AutoSize = False
        Me.lblNext.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblNext.ForeColor = System.Drawing.Color.FromArgb(158, 142, 156)
        Me.lblNext.Location = New System.Drawing.Point(670, 190)
        Me.lblNext.Name = "lblNext"
        Me.lblNext.Size = New System.Drawing.Size(320, 26)
        Me.lblNext.TabIndex = 10
        Me.lblNext.Text = "Next scheduled scan: tomorrow 09:00"
        Me.lblNext.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'tbSchedule
        '
        Me.tbSchedule.Checked = True
        Me.tbSchedule.Location = New System.Drawing.Point(930, 80)
        Me.tbSchedule.Name = "tbSchedule"
        Me.tbSchedule.Preset = monstermcGuiDll.MSwitchPreset.Pink
        Me.tbSchedule.Size = New System.Drawing.Size(60, 26)
        Me.tbSchedule.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.tbSchedule.SwitchWidth = 50
        Me.tbSchedule.TabIndex = 11
        Me.tbSchedule.ThumbColorOff = System.Drawing.Color.White
        Me.tbSchedule.TrackColorOff = System.Drawing.Color.FromArgb(70, 56, 76)
        '
        'lblSched
        '
        Me.lblSched.AutoSize = False
        Me.lblSched.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblSched.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.lblSched.Location = New System.Drawing.Point(690, 80)
        Me.lblSched.Name = "lblSched"
        Me.lblSched.Size = New System.Drawing.Size(230, 26)
        Me.lblSched.TabIndex = 12
        Me.lblSched.Text = "Auto scan weekly"
        Me.lblSched.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'st0
        '
        Me.st0.Controls.Add(Me.stT0)
        Me.st0.Controls.Add(Me.stV0)
        Me.st0.Controls.Add(Me.stR0)
        Me.st0.Controls.Add(Me.stH0)
        Me.st0.BorderColor = System.Drawing.Color.FromArgb(52, 42, 56)
        Me.st0.BorderRadius = 18
        Me.st0.BorderThickness = 1
        Me.st0.FillColor = System.Drawing.Color.FromArgb(26, 22, 30)
        Me.st0.Location = New System.Drawing.Point(236, 278)
        Me.st0.Name = "st0"
        Me.st0.Size = New System.Drawing.Size(244, 120)
        Me.st0.TabIndex = 2
        '
        'stT0
        '
        Me.stT0.AutoSize = False
        Me.stT0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.stT0.ForeColor = System.Drawing.Color.FromArgb(158, 142, 156)
        Me.stT0.Location = New System.Drawing.Point(18, 12)
        Me.stT0.Name = "stT0"
        Me.stT0.Size = New System.Drawing.Size(140, 20)
        Me.stT0.TabIndex = 0
        Me.stT0.Text = "Junk files"
        Me.stT0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'stV0
        '
        Me.stV0.AutoSize = False
        Me.stV0.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.stV0.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.stV0.Location = New System.Drawing.Point(18, 34)
        Me.stV0.Name = "stV0"
        Me.stV0.Size = New System.Drawing.Size(130, 40)
        Me.stV0.TabIndex = 1
        Me.stV0.Text = "4.2 GB"
        Me.stV0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'stR0
        '
        Me.stR0.BarColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.stR0.BarGradientColor = System.Drawing.Color.FromArgb(244, 114, 182)
        Me.stR0.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.stR0.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.stR0.Location = New System.Drawing.Point(162, 16)
        Me.stR0.Name = "stR0"
        Me.stR0.ShowText = True
        Me.stR0.Size = New System.Drawing.Size(64, 64)
        Me.stR0.TabIndex = 2
        Me.stR0.Thickness = 6
        Me.stR0.TrackColor = System.Drawing.Color.FromArgb(48, 38, 54)
        Me.stR0.Value = 78
        '
        'stH0
        '
        Me.stH0.ColorHover = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.stH0.ColorNone = System.Drawing.Color.FromArgb(120, 106, 124)
        Me.stH0.CornerRadius = 9
        Me.stH0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.stH0.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.stH0.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.stH0.Location = New System.Drawing.Point(16, 80)
        Me.stH0.Name = "stH0"
        Me.stH0.Size = New System.Drawing.Size(104, 30)
        Me.stH0.TabIndex = 3
        Me.stH0.Text = "Review"
        Me.stH0.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'st1
        '
        Me.st1.Controls.Add(Me.stT1)
        Me.st1.Controls.Add(Me.stV1)
        Me.st1.Controls.Add(Me.stR1)
        Me.st1.Controls.Add(Me.stH1)
        Me.st1.BorderColor = System.Drawing.Color.FromArgb(52, 42, 56)
        Me.st1.BorderRadius = 18
        Me.st1.BorderThickness = 1
        Me.st1.FillColor = System.Drawing.Color.FromArgb(26, 22, 30)
        Me.st1.Location = New System.Drawing.Point(497, 278)
        Me.st1.Name = "st1"
        Me.st1.Size = New System.Drawing.Size(244, 120)
        Me.st1.TabIndex = 3
        '
        'stT1
        '
        Me.stT1.AutoSize = False
        Me.stT1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.stT1.ForeColor = System.Drawing.Color.FromArgb(158, 142, 156)
        Me.stT1.Location = New System.Drawing.Point(18, 12)
        Me.stT1.Name = "stT1"
        Me.stT1.Size = New System.Drawing.Size(140, 20)
        Me.stT1.TabIndex = 0
        Me.stT1.Text = "Privacy items"
        Me.stT1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'stV1
        '
        Me.stV1.AutoSize = False
        Me.stV1.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.stV1.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.stV1.Location = New System.Drawing.Point(18, 34)
        Me.stV1.Name = "stV1"
        Me.stV1.Size = New System.Drawing.Size(130, 40)
        Me.stV1.TabIndex = 1
        Me.stV1.Text = "1,284"
        Me.stV1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'stR1
        '
        Me.stR1.BarColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.stR1.BarGradientColor = System.Drawing.Color.FromArgb(251, 146, 60)
        Me.stR1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.stR1.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.stR1.Location = New System.Drawing.Point(162, 16)
        Me.stR1.Name = "stR1"
        Me.stR1.ShowText = True
        Me.stR1.Size = New System.Drawing.Size(64, 64)
        Me.stR1.TabIndex = 2
        Me.stR1.Thickness = 6
        Me.stR1.TrackColor = System.Drawing.Color.FromArgb(48, 38, 54)
        Me.stR1.Value = 46
        '
        'stH1
        '
        Me.stH1.ColorHover = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.stH1.ColorNone = System.Drawing.Color.FromArgb(120, 106, 124)
        Me.stH1.CornerRadius = 9
        Me.stH1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.stH1.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.stH1.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.stH1.Location = New System.Drawing.Point(16, 80)
        Me.stH1.Name = "stH1"
        Me.stH1.Size = New System.Drawing.Size(104, 30)
        Me.stH1.TabIndex = 3
        Me.stH1.Text = "Review"
        Me.stH1.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'st2
        '
        Me.st2.Controls.Add(Me.stT2)
        Me.st2.Controls.Add(Me.stV2)
        Me.st2.Controls.Add(Me.stR2)
        Me.st2.Controls.Add(Me.stH2)
        Me.st2.BorderColor = System.Drawing.Color.FromArgb(52, 42, 56)
        Me.st2.BorderRadius = 18
        Me.st2.BorderThickness = 1
        Me.st2.FillColor = System.Drawing.Color.FromArgb(26, 22, 30)
        Me.st2.Location = New System.Drawing.Point(758, 278)
        Me.st2.Name = "st2"
        Me.st2.Size = New System.Drawing.Size(244, 120)
        Me.st2.TabIndex = 4
        '
        'stT2
        '
        Me.stT2.AutoSize = False
        Me.stT2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.stT2.ForeColor = System.Drawing.Color.FromArgb(158, 142, 156)
        Me.stT2.Location = New System.Drawing.Point(18, 12)
        Me.stT2.Name = "stT2"
        Me.stT2.Size = New System.Drawing.Size(140, 20)
        Me.stT2.TabIndex = 0
        Me.stT2.Text = "Startup apps"
        Me.stT2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'stV2
        '
        Me.stV2.AutoSize = False
        Me.stV2.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.stV2.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.stV2.Location = New System.Drawing.Point(18, 34)
        Me.stV2.Name = "stV2"
        Me.stV2.Size = New System.Drawing.Size(130, 40)
        Me.stV2.TabIndex = 1
        Me.stV2.Text = "12"
        Me.stV2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'stR2
        '
        Me.stR2.BarColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.stR2.BarGradientColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.stR2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.stR2.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.stR2.Location = New System.Drawing.Point(162, 16)
        Me.stR2.Name = "stR2"
        Me.stR2.ShowText = True
        Me.stR2.Size = New System.Drawing.Size(64, 64)
        Me.stR2.TabIndex = 2
        Me.stR2.Thickness = 6
        Me.stR2.TrackColor = System.Drawing.Color.FromArgb(48, 38, 54)
        Me.stR2.Value = 60
        '
        'stH2
        '
        Me.stH2.ColorHover = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.stH2.ColorNone = System.Drawing.Color.FromArgb(120, 106, 124)
        Me.stH2.CornerRadius = 9
        Me.stH2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.stH2.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.stH2.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.stH2.Location = New System.Drawing.Point(16, 80)
        Me.stH2.Name = "stH2"
        Me.stH2.Size = New System.Drawing.Size(104, 30)
        Me.stH2.TabIndex = 3
        Me.stH2.Text = "Review"
        Me.stH2.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'st3
        '
        Me.st3.Controls.Add(Me.stT3)
        Me.st3.Controls.Add(Me.stV3)
        Me.st3.Controls.Add(Me.stR3)
        Me.st3.Controls.Add(Me.stH3)
        Me.st3.BorderColor = System.Drawing.Color.FromArgb(52, 42, 56)
        Me.st3.BorderRadius = 18
        Me.st3.BorderThickness = 1
        Me.st3.FillColor = System.Drawing.Color.FromArgb(26, 22, 30)
        Me.st3.Location = New System.Drawing.Point(1019, 278)
        Me.st3.Name = "st3"
        Me.st3.Size = New System.Drawing.Size(244, 120)
        Me.st3.TabIndex = 5
        '
        'stT3
        '
        Me.stT3.AutoSize = False
        Me.stT3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.stT3.ForeColor = System.Drawing.Color.FromArgb(158, 142, 156)
        Me.stT3.Location = New System.Drawing.Point(18, 12)
        Me.stT3.Name = "stT3"
        Me.stT3.Size = New System.Drawing.Size(140, 20)
        Me.stT3.TabIndex = 0
        Me.stT3.Text = "Registry issues"
        Me.stT3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'stV3
        '
        Me.stV3.AutoSize = False
        Me.stV3.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.stV3.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.stV3.Location = New System.Drawing.Point(18, 34)
        Me.stV3.Name = "stV3"
        Me.stV3.Size = New System.Drawing.Size(130, 40)
        Me.stV3.TabIndex = 1
        Me.stV3.Text = "36"
        Me.stV3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'stR3
        '
        Me.stR3.BarColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.stR3.BarGradientColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.stR3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.stR3.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.stR3.Location = New System.Drawing.Point(162, 16)
        Me.stR3.Name = "stR3"
        Me.stR3.ShowText = True
        Me.stR3.Size = New System.Drawing.Size(64, 64)
        Me.stR3.TabIndex = 2
        Me.stR3.Thickness = 6
        Me.stR3.TrackColor = System.Drawing.Color.FromArgb(48, 38, 54)
        Me.stR3.Value = 22
        '
        'stH3
        '
        Me.stH3.ColorHover = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.stH3.ColorNone = System.Drawing.Color.FromArgb(120, 106, 124)
        Me.stH3.CornerRadius = 9
        Me.stH3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.stH3.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.stH3.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.stH3.Location = New System.Drawing.Point(16, 80)
        Me.stH3.Name = "stH3"
        Me.stH3.Size = New System.Drawing.Size(104, 30)
        Me.stH3.TabIndex = 3
        Me.stH3.Text = "Review"
        Me.stH3.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'cardClean
        '
        Me.cardClean.Controls.Add(Me.lblCcT)
        Me.cardClean.Controls.Add(Me.lnkSel)
        Me.cardClean.Controls.Add(Me.sepCc)
        Me.cardClean.Controls.Add(Me.lblCol0)
        Me.cardClean.Controls.Add(Me.cb0_0)
        Me.cardClean.Controls.Add(Me.sz0_0)
        Me.cardClean.Controls.Add(Me.pb0_0)
        Me.cardClean.Controls.Add(Me.cb0_1)
        Me.cardClean.Controls.Add(Me.sz0_1)
        Me.cardClean.Controls.Add(Me.pb0_1)
        Me.cardClean.Controls.Add(Me.cb0_2)
        Me.cardClean.Controls.Add(Me.sz0_2)
        Me.cardClean.Controls.Add(Me.pb0_2)
        Me.cardClean.Controls.Add(Me.cb0_3)
        Me.cardClean.Controls.Add(Me.sz0_3)
        Me.cardClean.Controls.Add(Me.pb0_3)
        Me.cardClean.Controls.Add(Me.cb0_4)
        Me.cardClean.Controls.Add(Me.sz0_4)
        Me.cardClean.Controls.Add(Me.pb0_4)
        Me.cardClean.Controls.Add(Me.lblCol1)
        Me.cardClean.Controls.Add(Me.cb1_0)
        Me.cardClean.Controls.Add(Me.sz1_0)
        Me.cardClean.Controls.Add(Me.pb1_0)
        Me.cardClean.Controls.Add(Me.cb1_1)
        Me.cardClean.Controls.Add(Me.sz1_1)
        Me.cardClean.Controls.Add(Me.pb1_1)
        Me.cardClean.Controls.Add(Me.cb1_2)
        Me.cardClean.Controls.Add(Me.sz1_2)
        Me.cardClean.Controls.Add(Me.pb1_2)
        Me.cardClean.Controls.Add(Me.cb1_3)
        Me.cardClean.Controls.Add(Me.sz1_3)
        Me.cardClean.Controls.Add(Me.pb1_3)
        Me.cardClean.Controls.Add(Me.cb1_4)
        Me.cardClean.Controls.Add(Me.sz1_4)
        Me.cardClean.Controls.Add(Me.pb1_4)
        Me.cardClean.Controls.Add(Me.lblCcN)
        Me.cardClean.Controls.Add(Me.swClose)
        Me.cardClean.BorderColor = System.Drawing.Color.FromArgb(52, 42, 56)
        Me.cardClean.BorderRadius = 18
        Me.cardClean.BorderThickness = 1
        Me.cardClean.FillColor = System.Drawing.Color.FromArgb(26, 22, 30)
        Me.cardClean.Location = New System.Drawing.Point(236, 414)
        Me.cardClean.Name = "cardClean"
        Me.cardClean.Size = New System.Drawing.Size(640, 382)
        Me.cardClean.TabIndex = 6
        '
        'lblCcT
        '
        Me.lblCcT.AutoSize = False
        Me.lblCcT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblCcT.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.lblCcT.Location = New System.Drawing.Point(24, 12)
        Me.lblCcT.Name = "lblCcT"
        Me.lblCcT.Size = New System.Drawing.Size(300, 28)
        Me.lblCcT.TabIndex = 0
        Me.lblCcT.Text = "Custom Clean"
        Me.lblCcT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lnkSel
        '
        Me.lnkSel.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lnkSel.LinkColor = System.Drawing.Color.FromArgb(244, 114, 182)
        Me.lnkSel.LinkHoverColor = System.Drawing.Color.White
        Me.lnkSel.Location = New System.Drawing.Point(480, 16)
        Me.lnkSel.Name = "lnkSel"
        Me.lnkSel.OpenUrlOnClick = False
        Me.lnkSel.Size = New System.Drawing.Size(140, 24)
        Me.lnkSel.TabIndex = 1
        Me.lnkSel.Text = "Select all"
        Me.lnkSel.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lnkSel.WholeTextLink = True
        '
        'sepCc
        '
        Me.sepCc.LineColor = System.Drawing.Color.FromArgb(66, 52, 70)
        Me.sepCc.Location = New System.Drawing.Point(22, 48)
        Me.sepCc.Name = "sepCc"
        Me.sepCc.Size = New System.Drawing.Size(596, 10)
        Me.sepCc.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepCc.TabIndex = 2
        '
        'lblCol0
        '
        Me.lblCol0.AutoSize = False
        Me.lblCol0.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblCol0.ForeColor = System.Drawing.Color.FromArgb(158, 142, 156)
        Me.lblCol0.Location = New System.Drawing.Point(24, 58)
        Me.lblCol0.Name = "lblCol0"
        Me.lblCol0.Size = New System.Drawing.Size(200, 20)
        Me.lblCol0.TabIndex = 3
        Me.lblCol0.Text = "WINDOWS"
        Me.lblCol0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cb0_0
        '
        Me.cb0_0.CheckMarkColor = System.Drawing.Color.White
        Me.cb0_0.Checked = True
        Me.cb0_0.CheckedColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.cb0_0.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cb0_0.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.cb0_0.HoverHalo = True
        Me.cb0_0.Location = New System.Drawing.Point(22, 84)
        Me.cb0_0.Name = "cb0_0"
        Me.cb0_0.Size = New System.Drawing.Size(180, 26)
        Me.cb0_0.TabIndex = 4
        Me.cb0_0.Text = "Temporary files"
        '
        'sz0_0
        '
        Me.sz0_0.AutoSize = False
        Me.sz0_0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sz0_0.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.sz0_0.Location = New System.Drawing.Point(218, 84)
        Me.sz0_0.Name = "sz0_0"
        Me.sz0_0.Size = New System.Drawing.Size(84, 26)
        Me.sz0_0.TabIndex = 5
        Me.sz0_0.Text = "1.8 GB"
        Me.sz0_0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pb0_0
        '
        Me.pb0_0.BarColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.pb0_0.BarGradientColor = System.Drawing.Color.FromArgb(244, 114, 182)
        Me.pb0_0.BorderRadius = 3
        Me.pb0_0.Location = New System.Drawing.Point(26, 114)
        Me.pb0_0.Name = "pb0_0"
        Me.pb0_0.Size = New System.Drawing.Size(276, 6)
        Me.pb0_0.TabIndex = 6
        Me.pb0_0.TrackColor = System.Drawing.Color.FromArgb(48, 38, 54)
        Me.pb0_0.Value = 90.0!
        '
        'cb0_1
        '
        Me.cb0_1.CheckMarkColor = System.Drawing.Color.White
        Me.cb0_1.Checked = True
        Me.cb0_1.CheckedColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.cb0_1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cb0_1.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.cb0_1.HoverHalo = True
        Me.cb0_1.Location = New System.Drawing.Point(22, 138)
        Me.cb0_1.Name = "cb0_1"
        Me.cb0_1.Size = New System.Drawing.Size(180, 26)
        Me.cb0_1.TabIndex = 7
        Me.cb0_1.Text = "Recycle Bin"
        '
        'sz0_1
        '
        Me.sz0_1.AutoSize = False
        Me.sz0_1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sz0_1.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.sz0_1.Location = New System.Drawing.Point(218, 138)
        Me.sz0_1.Name = "sz0_1"
        Me.sz0_1.Size = New System.Drawing.Size(84, 26)
        Me.sz0_1.TabIndex = 8
        Me.sz0_1.Text = "640 MB"
        Me.sz0_1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pb0_1
        '
        Me.pb0_1.BarColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.pb0_1.BarGradientColor = System.Drawing.Color.FromArgb(244, 114, 182)
        Me.pb0_1.BorderRadius = 3
        Me.pb0_1.Location = New System.Drawing.Point(26, 168)
        Me.pb0_1.Name = "pb0_1"
        Me.pb0_1.Size = New System.Drawing.Size(276, 6)
        Me.pb0_1.TabIndex = 9
        Me.pb0_1.TrackColor = System.Drawing.Color.FromArgb(48, 38, 54)
        Me.pb0_1.Value = 60.0!
        '
        'cb0_2
        '
        Me.cb0_2.CheckMarkColor = System.Drawing.Color.White
        Me.cb0_2.Checked = False
        Me.cb0_2.CheckedColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.cb0_2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cb0_2.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.cb0_2.HoverHalo = True
        Me.cb0_2.Location = New System.Drawing.Point(22, 192)
        Me.cb0_2.Name = "cb0_2"
        Me.cb0_2.Size = New System.Drawing.Size(180, 26)
        Me.cb0_2.TabIndex = 10
        Me.cb0_2.Text = "Recent documents"
        '
        'sz0_2
        '
        Me.sz0_2.AutoSize = False
        Me.sz0_2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sz0_2.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.sz0_2.Location = New System.Drawing.Point(218, 192)
        Me.sz0_2.Name = "sz0_2"
        Me.sz0_2.Size = New System.Drawing.Size(84, 26)
        Me.sz0_2.TabIndex = 11
        Me.sz0_2.Text = "12 MB"
        Me.sz0_2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pb0_2
        '
        Me.pb0_2.BarColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.pb0_2.BarGradientColor = System.Drawing.Color.FromArgb(244, 114, 182)
        Me.pb0_2.BorderRadius = 3
        Me.pb0_2.Location = New System.Drawing.Point(26, 222)
        Me.pb0_2.Name = "pb0_2"
        Me.pb0_2.Size = New System.Drawing.Size(276, 6)
        Me.pb0_2.TabIndex = 12
        Me.pb0_2.TrackColor = System.Drawing.Color.FromArgb(48, 38, 54)
        Me.pb0_2.Value = 8.0!
        '
        'cb0_3
        '
        Me.cb0_3.CheckMarkColor = System.Drawing.Color.White
        Me.cb0_3.Checked = True
        Me.cb0_3.CheckedColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.cb0_3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cb0_3.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.cb0_3.HoverHalo = True
        Me.cb0_3.Location = New System.Drawing.Point(22, 246)
        Me.cb0_3.Name = "cb0_3"
        Me.cb0_3.Size = New System.Drawing.Size(180, 26)
        Me.cb0_3.TabIndex = 13
        Me.cb0_3.Text = "Memory dumps"
        '
        'sz0_3
        '
        Me.sz0_3.AutoSize = False
        Me.sz0_3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sz0_3.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.sz0_3.Location = New System.Drawing.Point(218, 246)
        Me.sz0_3.Name = "sz0_3"
        Me.sz0_3.Size = New System.Drawing.Size(84, 26)
        Me.sz0_3.TabIndex = 14
        Me.sz0_3.Text = "380 MB"
        Me.sz0_3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pb0_3
        '
        Me.pb0_3.BarColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.pb0_3.BarGradientColor = System.Drawing.Color.FromArgb(244, 114, 182)
        Me.pb0_3.BorderRadius = 3
        Me.pb0_3.Location = New System.Drawing.Point(26, 276)
        Me.pb0_3.Name = "pb0_3"
        Me.pb0_3.Size = New System.Drawing.Size(276, 6)
        Me.pb0_3.TabIndex = 15
        Me.pb0_3.TrackColor = System.Drawing.Color.FromArgb(48, 38, 54)
        Me.pb0_3.Value = 34.0!
        '
        'cb0_4
        '
        Me.cb0_4.CheckMarkColor = System.Drawing.Color.White
        Me.cb0_4.Checked = True
        Me.cb0_4.CheckedColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.cb0_4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cb0_4.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.cb0_4.HoverHalo = True
        Me.cb0_4.Location = New System.Drawing.Point(22, 300)
        Me.cb0_4.Name = "cb0_4"
        Me.cb0_4.Size = New System.Drawing.Size(180, 26)
        Me.cb0_4.TabIndex = 16
        Me.cb0_4.Text = "System logs"
        '
        'sz0_4
        '
        Me.sz0_4.AutoSize = False
        Me.sz0_4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sz0_4.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.sz0_4.Location = New System.Drawing.Point(218, 300)
        Me.sz0_4.Name = "sz0_4"
        Me.sz0_4.Size = New System.Drawing.Size(84, 26)
        Me.sz0_4.TabIndex = 17
        Me.sz0_4.Text = "96 MB"
        Me.sz0_4.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pb0_4
        '
        Me.pb0_4.BarColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.pb0_4.BarGradientColor = System.Drawing.Color.FromArgb(244, 114, 182)
        Me.pb0_4.BorderRadius = 3
        Me.pb0_4.Location = New System.Drawing.Point(26, 330)
        Me.pb0_4.Name = "pb0_4"
        Me.pb0_4.Size = New System.Drawing.Size(276, 6)
        Me.pb0_4.TabIndex = 18
        Me.pb0_4.TrackColor = System.Drawing.Color.FromArgb(48, 38, 54)
        Me.pb0_4.Value = 14.0!
        '
        'lblCol1
        '
        Me.lblCol1.AutoSize = False
        Me.lblCol1.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblCol1.ForeColor = System.Drawing.Color.FromArgb(158, 142, 156)
        Me.lblCol1.Location = New System.Drawing.Point(326, 58)
        Me.lblCol1.Name = "lblCol1"
        Me.lblCol1.Size = New System.Drawing.Size(200, 20)
        Me.lblCol1.TabIndex = 19
        Me.lblCol1.Text = "BROWSERS"
        Me.lblCol1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cb1_0
        '
        Me.cb1_0.CheckMarkColor = System.Drawing.Color.White
        Me.cb1_0.Checked = True
        Me.cb1_0.CheckedColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.cb1_0.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cb1_0.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.cb1_0.HoverHalo = True
        Me.cb1_0.Location = New System.Drawing.Point(324, 84)
        Me.cb1_0.Name = "cb1_0"
        Me.cb1_0.Size = New System.Drawing.Size(180, 26)
        Me.cb1_0.TabIndex = 20
        Me.cb1_0.Text = "Chrome cache"
        '
        'sz1_0
        '
        Me.sz1_0.AutoSize = False
        Me.sz1_0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sz1_0.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.sz1_0.Location = New System.Drawing.Point(520, 84)
        Me.sz1_0.Name = "sz1_0"
        Me.sz1_0.Size = New System.Drawing.Size(84, 26)
        Me.sz1_0.TabIndex = 21
        Me.sz1_0.Text = "1.1 GB"
        Me.sz1_0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pb1_0
        '
        Me.pb1_0.BarColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.pb1_0.BarGradientColor = System.Drawing.Color.FromArgb(244, 114, 182)
        Me.pb1_0.BorderRadius = 3
        Me.pb1_0.Location = New System.Drawing.Point(328, 114)
        Me.pb1_0.Name = "pb1_0"
        Me.pb1_0.Size = New System.Drawing.Size(276, 6)
        Me.pb1_0.TabIndex = 22
        Me.pb1_0.TrackColor = System.Drawing.Color.FromArgb(48, 38, 54)
        Me.pb1_0.Value = 72.0!
        '
        'cb1_1
        '
        Me.cb1_1.CheckMarkColor = System.Drawing.Color.White
        Me.cb1_1.Checked = False
        Me.cb1_1.CheckedColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.cb1_1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cb1_1.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.cb1_1.HoverHalo = True
        Me.cb1_1.Location = New System.Drawing.Point(324, 138)
        Me.cb1_1.Name = "cb1_1"
        Me.cb1_1.Size = New System.Drawing.Size(180, 26)
        Me.cb1_1.TabIndex = 23
        Me.cb1_1.Text = "Chrome cookies"
        '
        'sz1_1
        '
        Me.sz1_1.AutoSize = False
        Me.sz1_1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sz1_1.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.sz1_1.Location = New System.Drawing.Point(520, 138)
        Me.sz1_1.Name = "sz1_1"
        Me.sz1_1.Size = New System.Drawing.Size(84, 26)
        Me.sz1_1.TabIndex = 24
        Me.sz1_1.Text = "24 MB"
        Me.sz1_1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pb1_1
        '
        Me.pb1_1.BarColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.pb1_1.BarGradientColor = System.Drawing.Color.FromArgb(244, 114, 182)
        Me.pb1_1.BorderRadius = 3
        Me.pb1_1.Location = New System.Drawing.Point(328, 168)
        Me.pb1_1.Name = "pb1_1"
        Me.pb1_1.Size = New System.Drawing.Size(276, 6)
        Me.pb1_1.TabIndex = 25
        Me.pb1_1.TrackColor = System.Drawing.Color.FromArgb(48, 38, 54)
        Me.pb1_1.Value = 10.0!
        '
        'cb1_2
        '
        Me.cb1_2.CheckMarkColor = System.Drawing.Color.White
        Me.cb1_2.Checked = True
        Me.cb1_2.CheckedColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.cb1_2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cb1_2.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.cb1_2.HoverHalo = True
        Me.cb1_2.Location = New System.Drawing.Point(324, 192)
        Me.cb1_2.Name = "cb1_2"
        Me.cb1_2.Size = New System.Drawing.Size(180, 26)
        Me.cb1_2.TabIndex = 26
        Me.cb1_2.Text = "Edge cache"
        '
        'sz1_2
        '
        Me.sz1_2.AutoSize = False
        Me.sz1_2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sz1_2.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.sz1_2.Location = New System.Drawing.Point(520, 192)
        Me.sz1_2.Name = "sz1_2"
        Me.sz1_2.Size = New System.Drawing.Size(84, 26)
        Me.sz1_2.TabIndex = 27
        Me.sz1_2.Text = "460 MB"
        Me.sz1_2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pb1_2
        '
        Me.pb1_2.BarColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.pb1_2.BarGradientColor = System.Drawing.Color.FromArgb(244, 114, 182)
        Me.pb1_2.BorderRadius = 3
        Me.pb1_2.Location = New System.Drawing.Point(328, 222)
        Me.pb1_2.Name = "pb1_2"
        Me.pb1_2.Size = New System.Drawing.Size(276, 6)
        Me.pb1_2.TabIndex = 28
        Me.pb1_2.TrackColor = System.Drawing.Color.FromArgb(48, 38, 54)
        Me.pb1_2.Value = 40.0!
        '
        'cb1_3
        '
        Me.cb1_3.CheckMarkColor = System.Drawing.Color.White
        Me.cb1_3.Checked = True
        Me.cb1_3.CheckedColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.cb1_3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cb1_3.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.cb1_3.HoverHalo = True
        Me.cb1_3.Location = New System.Drawing.Point(324, 246)
        Me.cb1_3.Name = "cb1_3"
        Me.cb1_3.Size = New System.Drawing.Size(180, 26)
        Me.cb1_3.TabIndex = 29
        Me.cb1_3.Text = "Firefox cache"
        '
        'sz1_3
        '
        Me.sz1_3.AutoSize = False
        Me.sz1_3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sz1_3.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.sz1_3.Location = New System.Drawing.Point(520, 246)
        Me.sz1_3.Name = "sz1_3"
        Me.sz1_3.Size = New System.Drawing.Size(84, 26)
        Me.sz1_3.TabIndex = 30
        Me.sz1_3.Text = "210 MB"
        Me.sz1_3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pb1_3
        '
        Me.pb1_3.BarColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.pb1_3.BarGradientColor = System.Drawing.Color.FromArgb(244, 114, 182)
        Me.pb1_3.BorderRadius = 3
        Me.pb1_3.Location = New System.Drawing.Point(328, 276)
        Me.pb1_3.Name = "pb1_3"
        Me.pb1_3.Size = New System.Drawing.Size(276, 6)
        Me.pb1_3.TabIndex = 31
        Me.pb1_3.TrackColor = System.Drawing.Color.FromArgb(48, 38, 54)
        Me.pb1_3.Value = 22.0!
        '
        'cb1_4
        '
        Me.cb1_4.CheckMarkColor = System.Drawing.Color.White
        Me.cb1_4.Checked = False
        Me.cb1_4.CheckedColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.cb1_4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cb1_4.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.cb1_4.HoverHalo = True
        Me.cb1_4.Location = New System.Drawing.Point(324, 300)
        Me.cb1_4.Name = "cb1_4"
        Me.cb1_4.Size = New System.Drawing.Size(180, 26)
        Me.cb1_4.TabIndex = 32
        Me.cb1_4.Text = "Download history"
        '
        'sz1_4
        '
        Me.sz1_4.AutoSize = False
        Me.sz1_4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sz1_4.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.sz1_4.Location = New System.Drawing.Point(520, 300)
        Me.sz1_4.Name = "sz1_4"
        Me.sz1_4.Size = New System.Drawing.Size(84, 26)
        Me.sz1_4.TabIndex = 33
        Me.sz1_4.Text = "2 MB"
        Me.sz1_4.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pb1_4
        '
        Me.pb1_4.BarColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.pb1_4.BarGradientColor = System.Drawing.Color.FromArgb(244, 114, 182)
        Me.pb1_4.BorderRadius = 3
        Me.pb1_4.Location = New System.Drawing.Point(328, 330)
        Me.pb1_4.Name = "pb1_4"
        Me.pb1_4.Size = New System.Drawing.Size(276, 6)
        Me.pb1_4.TabIndex = 34
        Me.pb1_4.TrackColor = System.Drawing.Color.FromArgb(48, 38, 54)
        Me.pb1_4.Value = 4.0!
        '
        'lblCcN
        '
        Me.lblCcN.AutoSize = False
        Me.lblCcN.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblCcN.ForeColor = System.Drawing.Color.FromArgb(158, 142, 156)
        Me.lblCcN.Location = New System.Drawing.Point(24, 350)
        Me.lblCcN.Name = "lblCcN"
        Me.lblCcN.Size = New System.Drawing.Size(400, 22)
        Me.lblCcN.TabIndex = 35
        Me.lblCcN.Text = "Close browsers before cleaning for best results"
        Me.lblCcN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swClose
        '
        Me.swClose.Checked = True
        Me.swClose.Location = New System.Drawing.Point(550, 346)
        Me.swClose.Name = "swClose"
        Me.swClose.Preset = monstermcGuiDll.MSwitchPreset.Pink
        Me.swClose.Size = New System.Drawing.Size(60, 26)
        Me.swClose.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swClose.SwitchWidth = 50
        Me.swClose.TabIndex = 36
        Me.swClose.ThumbColorOff = System.Drawing.Color.White
        Me.swClose.TrackColorOff = System.Drawing.Color.FromArgb(70, 56, 76)
        '
        'cardReady
        '
        Me.cardReady.Controls.Add(Me.lblRdT)
        Me.cardReady.Controls.Add(Me.ringReady)
        Me.cardReady.Controls.Add(Me.lblRdV)
        Me.cardReady.Controls.Add(Me.lblRdS)
        Me.cardReady.Controls.Add(Me.btnClean)
        Me.cardReady.BorderColor = System.Drawing.Color.FromArgb(52, 42, 56)
        Me.cardReady.BorderRadius = 18
        Me.cardReady.BorderThickness = 1
        Me.cardReady.FillColor = System.Drawing.Color.FromArgb(26, 22, 30)
        Me.cardReady.Location = New System.Drawing.Point(892, 414)
        Me.cardReady.Name = "cardReady"
        Me.cardReady.Size = New System.Drawing.Size(372, 200)
        Me.cardReady.TabIndex = 7
        '
        'lblRdT
        '
        Me.lblRdT.AutoSize = False
        Me.lblRdT.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblRdT.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.lblRdT.Location = New System.Drawing.Point(22, 10)
        Me.lblRdT.Name = "lblRdT"
        Me.lblRdT.Size = New System.Drawing.Size(300, 26)
        Me.lblRdT.TabIndex = 0
        Me.lblRdT.Text = "Ready to clean"
        Me.lblRdT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ringReady
        '
        Me.ringReady.BarColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.ringReady.BarGradientColor = System.Drawing.Color.FromArgb(244, 114, 182)
        Me.ringReady.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.ringReady.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.ringReady.Location = New System.Drawing.Point(26, 40)
        Me.ringReady.Name = "ringReady"
        Me.ringReady.ShowText = True
        Me.ringReady.Size = New System.Drawing.Size(96, 96)
        Me.ringReady.TabIndex = 1
        Me.ringReady.Thickness = 10
        Me.ringReady.TrackColor = System.Drawing.Color.FromArgb(48, 38, 54)
        Me.ringReady.Value = 68
        '
        'lblRdV
        '
        Me.lblRdV.AutoSize = False
        Me.lblRdV.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblRdV.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.lblRdV.Location = New System.Drawing.Point(142, 52)
        Me.lblRdV.Name = "lblRdV"
        Me.lblRdV.Size = New System.Drawing.Size(208, 40)
        Me.lblRdV.TabIndex = 2
        Me.lblRdV.Text = "6.8 GB"
        Me.lblRdV.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblRdS
        '
        Me.lblRdS.AutoSize = False
        Me.lblRdS.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblRdS.ForeColor = System.Drawing.Color.FromArgb(158, 142, 156)
        Me.lblRdS.Location = New System.Drawing.Point(142, 94)
        Me.lblRdS.Name = "lblRdS"
        Me.lblRdS.Size = New System.Drawing.Size(208, 24)
        Me.lblRdS.TabIndex = 3
        Me.lblRdS.Text = "can be removed safely"
        Me.lblRdS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnClean
        '
        Me.btnClean.BorderRadius = 14
        Me.btnClean.FillColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.btnClean.FillColor2 = System.Drawing.Color.FromArgb(244, 114, 182)
        Me.btnClean.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnClean.ForeColor = System.Drawing.Color.White
        Me.btnClean.HoverColor = System.Drawing.Color.FromArgb(244, 63, 110)
        Me.btnClean.HoverColor2 = System.Drawing.Color.FromArgb(249, 148, 200)
        Me.btnClean.Location = New System.Drawing.Point(22, 144)
        Me.btnClean.Name = "btnClean"
        Me.btnClean.PressedColor = System.Drawing.Color.FromArgb(180, 20, 56)
        Me.btnClean.PressedColor2 = System.Drawing.Color.FromArgb(200, 80, 150)
        Me.btnClean.Size = New System.Drawing.Size(328, 42)
        Me.btnClean.TabIndex = 4
        Me.btnClean.Text = "Run cleaner"
        '
        'cardDrive
        '
        Me.cardDrive.Controls.Add(Me.lblDrT)
        Me.cardDrive.Controls.Add(Me.lblDn0)
        Me.cardDrive.Controls.Add(Me.lblDu0)
        Me.cardDrive.Controls.Add(Me.pbDr0)
        Me.cardDrive.Controls.Add(Me.lblDn1)
        Me.cardDrive.Controls.Add(Me.lblDu1)
        Me.cardDrive.Controls.Add(Me.pbDr1)
        Me.cardDrive.Controls.Add(Me.lblDn2)
        Me.cardDrive.Controls.Add(Me.lblDu2)
        Me.cardDrive.Controls.Add(Me.pbDr2)
        Me.cardDrive.BorderColor = System.Drawing.Color.FromArgb(52, 42, 56)
        Me.cardDrive.BorderRadius = 18
        Me.cardDrive.BorderThickness = 1
        Me.cardDrive.FillColor = System.Drawing.Color.FromArgb(26, 22, 30)
        Me.cardDrive.Location = New System.Drawing.Point(892, 630)
        Me.cardDrive.Name = "cardDrive"
        Me.cardDrive.Size = New System.Drawing.Size(372, 166)
        Me.cardDrive.TabIndex = 8
        '
        'lblDrT
        '
        Me.lblDrT.AutoSize = False
        Me.lblDrT.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblDrT.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.lblDrT.Location = New System.Drawing.Point(22, 8)
        Me.lblDrT.Name = "lblDrT"
        Me.lblDrT.Size = New System.Drawing.Size(300, 24)
        Me.lblDrT.TabIndex = 0
        Me.lblDrT.Text = "Drives"
        Me.lblDrT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblDn0
        '
        Me.lblDn0.AutoSize = False
        Me.lblDn0.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblDn0.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.lblDn0.Location = New System.Drawing.Point(22, 38)
        Me.lblDn0.Name = "lblDn0"
        Me.lblDn0.Size = New System.Drawing.Size(160, 20)
        Me.lblDn0.TabIndex = 1
        Me.lblDn0.Text = "C:  System"
        Me.lblDn0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblDu0
        '
        Me.lblDu0.AutoSize = False
        Me.lblDu0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblDu0.ForeColor = System.Drawing.Color.FromArgb(158, 142, 156)
        Me.lblDu0.Location = New System.Drawing.Point(200, 38)
        Me.lblDu0.Name = "lblDu0"
        Me.lblDu0.Size = New System.Drawing.Size(150, 20)
        Me.lblDu0.TabIndex = 2
        Me.lblDu0.Text = "412 / 512 GB"
        Me.lblDu0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pbDr0
        '
        Me.pbDr0.BarColor = System.Drawing.Color.FromArgb(225, 29, 72)
        Me.pbDr0.BarGradientColor = System.Drawing.Color.FromArgb(244, 114, 182)
        Me.pbDr0.BorderRadius = 5
        Me.pbDr0.Location = New System.Drawing.Point(22, 60)
        Me.pbDr0.Name = "pbDr0"
        Me.pbDr0.Size = New System.Drawing.Size(328, 10)
        Me.pbDr0.TabIndex = 3
        Me.pbDr0.TrackColor = System.Drawing.Color.FromArgb(48, 38, 54)
        Me.pbDr0.Value = 81.0!
        '
        'lblDn1
        '
        Me.lblDn1.AutoSize = False
        Me.lblDn1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblDn1.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.lblDn1.Location = New System.Drawing.Point(22, 80)
        Me.lblDn1.Name = "lblDn1"
        Me.lblDn1.Size = New System.Drawing.Size(160, 20)
        Me.lblDn1.TabIndex = 4
        Me.lblDn1.Text = "D:  Data"
        Me.lblDn1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblDu1
        '
        Me.lblDu1.AutoSize = False
        Me.lblDu1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblDu1.ForeColor = System.Drawing.Color.FromArgb(158, 142, 156)
        Me.lblDu1.Location = New System.Drawing.Point(200, 80)
        Me.lblDu1.Name = "lblDu1"
        Me.lblDu1.Size = New System.Drawing.Size(150, 20)
        Me.lblDu1.TabIndex = 5
        Me.lblDu1.Text = "640 / 2000 GB"
        Me.lblDu1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pbDr1
        '
        Me.pbDr1.BarColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.pbDr1.BarGradientColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.pbDr1.BorderRadius = 5
        Me.pbDr1.Location = New System.Drawing.Point(22, 102)
        Me.pbDr1.Name = "pbDr1"
        Me.pbDr1.Size = New System.Drawing.Size(328, 10)
        Me.pbDr1.TabIndex = 6
        Me.pbDr1.TrackColor = System.Drawing.Color.FromArgb(48, 38, 54)
        Me.pbDr1.Value = 32.0!
        '
        'lblDn2
        '
        Me.lblDn2.AutoSize = False
        Me.lblDn2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblDn2.ForeColor = System.Drawing.Color.FromArgb(246, 240, 244)
        Me.lblDn2.Location = New System.Drawing.Point(22, 122)
        Me.lblDn2.Name = "lblDn2"
        Me.lblDn2.Size = New System.Drawing.Size(160, 20)
        Me.lblDn2.TabIndex = 7
        Me.lblDn2.Text = "E:  Backup"
        Me.lblDn2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblDu2
        '
        Me.lblDu2.AutoSize = False
        Me.lblDu2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblDu2.ForeColor = System.Drawing.Color.FromArgb(158, 142, 156)
        Me.lblDu2.Location = New System.Drawing.Point(200, 122)
        Me.lblDu2.Name = "lblDu2"
        Me.lblDu2.Size = New System.Drawing.Size(150, 20)
        Me.lblDu2.TabIndex = 8
        Me.lblDu2.Text = "110 / 500 GB"
        Me.lblDu2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pbDr2
        '
        Me.pbDr2.BarColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.pbDr2.BarGradientColor = System.Drawing.Color.FromArgb(251, 146, 60)
        Me.pbDr2.BorderRadius = 5
        Me.pbDr2.Location = New System.Drawing.Point(22, 144)
        Me.pbDr2.Name = "pbDr2"
        Me.pbDr2.Size = New System.Drawing.Size(328, 10)
        Me.pbDr2.TabIndex = 9
        Me.pbDr2.TrackColor = System.Drawing.Color.FromArgb(48, 38, 54)
        Me.pbDr2.Value = 22.0!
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
        'FormCleanPulse
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(14, 12, 18)
        Me.ClientSize = New System.Drawing.Size(1280, 870)
        Me.Controls.Add(Me.bg)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormCleanPulse"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Clean Pulse"
        Me.bg.ResumeLayout(False)
        Me.header.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.rail.ResumeLayout(False)
        Me.upg.ResumeLayout(False)
        Me.cardHero.ResumeLayout(False)
        Me.st0.ResumeLayout(False)
        Me.st1.ResumeLayout(False)
        Me.st2.ResumeLayout(False)
        Me.st3.ResumeLayout(False)
        Me.cardClean.ResumeLayout(False)
        Me.cardReady.ResumeLayout(False)
        Me.cardDrive.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents bg As monstermcGuiDll.MGradientPanel
    Friend WithEvents header As monstermcGuiDll.MPanel
    Friend WithEvents avBrand As monstermcGuiDll.MCircleButton
    Friend WithEvents lblBrand As monstermcGuiDll.MLabel
    Friend WithEvents lblBrandSub As monstermcGuiDll.MLabel
    Friend WithEvents pLic As monstermcGuiDll.MLabel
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
    Friend WithEvents upg As monstermcGuiDll.MPanel
    Friend WithEvents lblUp1 As monstermcGuiDll.MLabel
    Friend WithEvents lblUp2 As monstermcGuiDll.MLabel
    Friend WithEvents btnUp As monstermcGuiDll.MGradientButton
    Friend WithEvents cardHero As monstermcGuiDll.MPanel
    Friend WithEvents ringHealth As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents lblHeroT As monstermcGuiDll.MLabel
    Friend WithEvents lblHeroS As monstermcGuiDll.MLabel
    Friend WithEvents hp0 As monstermcGuiDll.MLabel
    Friend WithEvents hp1 As monstermcGuiDll.MLabel
    Friend WithEvents hp2 As monstermcGuiDll.MLabel
    Friend WithEvents hp3 As monstermcGuiDll.MLabel
    Friend WithEvents btnAnalyze As monstermcGuiDll.MGradientButton
    Friend WithEvents btnRunNow As monstermcGuiDll.MGradientButton
    Friend WithEvents lblLast As monstermcGuiDll.MLabel
    Friend WithEvents lblNext As monstermcGuiDll.MLabel
    Friend WithEvents tbSchedule As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblSched As monstermcGuiDll.MLabel
    Friend WithEvents st0 As monstermcGuiDll.MPanel
    Friend WithEvents stT0 As monstermcGuiDll.MLabel
    Friend WithEvents stV0 As monstermcGuiDll.MLabel
    Friend WithEvents stR0 As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents stH0 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents st1 As monstermcGuiDll.MPanel
    Friend WithEvents stT1 As monstermcGuiDll.MLabel
    Friend WithEvents stV1 As monstermcGuiDll.MLabel
    Friend WithEvents stR1 As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents stH1 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents st2 As monstermcGuiDll.MPanel
    Friend WithEvents stT2 As monstermcGuiDll.MLabel
    Friend WithEvents stV2 As monstermcGuiDll.MLabel
    Friend WithEvents stR2 As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents stH2 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents st3 As monstermcGuiDll.MPanel
    Friend WithEvents stT3 As monstermcGuiDll.MLabel
    Friend WithEvents stV3 As monstermcGuiDll.MLabel
    Friend WithEvents stR3 As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents stH3 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents cardClean As monstermcGuiDll.MPanel
    Friend WithEvents lblCcT As monstermcGuiDll.MLabel
    Friend WithEvents lnkSel As monstermcGuiDll.MLinkLabel
    Friend WithEvents sepCc As monstermcGuiDll.MHSeparator
    Friend WithEvents lblCol0 As monstermcGuiDll.MLabel
    Friend WithEvents cb0_0 As monstermcGuiDll.MCheckBox
    Friend WithEvents sz0_0 As monstermcGuiDll.MLabel
    Friend WithEvents pb0_0 As monstermcGuiDll.MProgressBar
    Friend WithEvents cb0_1 As monstermcGuiDll.MCheckBox
    Friend WithEvents sz0_1 As monstermcGuiDll.MLabel
    Friend WithEvents pb0_1 As monstermcGuiDll.MProgressBar
    Friend WithEvents cb0_2 As monstermcGuiDll.MCheckBox
    Friend WithEvents sz0_2 As monstermcGuiDll.MLabel
    Friend WithEvents pb0_2 As monstermcGuiDll.MProgressBar
    Friend WithEvents cb0_3 As monstermcGuiDll.MCheckBox
    Friend WithEvents sz0_3 As monstermcGuiDll.MLabel
    Friend WithEvents pb0_3 As monstermcGuiDll.MProgressBar
    Friend WithEvents cb0_4 As monstermcGuiDll.MCheckBox
    Friend WithEvents sz0_4 As monstermcGuiDll.MLabel
    Friend WithEvents pb0_4 As monstermcGuiDll.MProgressBar
    Friend WithEvents lblCol1 As monstermcGuiDll.MLabel
    Friend WithEvents cb1_0 As monstermcGuiDll.MCheckBox
    Friend WithEvents sz1_0 As monstermcGuiDll.MLabel
    Friend WithEvents pb1_0 As monstermcGuiDll.MProgressBar
    Friend WithEvents cb1_1 As monstermcGuiDll.MCheckBox
    Friend WithEvents sz1_1 As monstermcGuiDll.MLabel
    Friend WithEvents pb1_1 As monstermcGuiDll.MProgressBar
    Friend WithEvents cb1_2 As monstermcGuiDll.MCheckBox
    Friend WithEvents sz1_2 As monstermcGuiDll.MLabel
    Friend WithEvents pb1_2 As monstermcGuiDll.MProgressBar
    Friend WithEvents cb1_3 As monstermcGuiDll.MCheckBox
    Friend WithEvents sz1_3 As monstermcGuiDll.MLabel
    Friend WithEvents pb1_3 As monstermcGuiDll.MProgressBar
    Friend WithEvents cb1_4 As monstermcGuiDll.MCheckBox
    Friend WithEvents sz1_4 As monstermcGuiDll.MLabel
    Friend WithEvents pb1_4 As monstermcGuiDll.MProgressBar
    Friend WithEvents lblCcN As monstermcGuiDll.MLabel
    Friend WithEvents swClose As monstermcGuiDll.MToggleSwitch
    Friend WithEvents cardReady As monstermcGuiDll.MPanel
    Friend WithEvents lblRdT As monstermcGuiDll.MLabel
    Friend WithEvents ringReady As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents lblRdV As monstermcGuiDll.MLabel
    Friend WithEvents lblRdS As monstermcGuiDll.MLabel
    Friend WithEvents btnClean As monstermcGuiDll.MGradientButton
    Friend WithEvents cardDrive As monstermcGuiDll.MPanel
    Friend WithEvents lblDrT As monstermcGuiDll.MLabel
    Friend WithEvents lblDn0 As monstermcGuiDll.MLabel
    Friend WithEvents lblDu0 As monstermcGuiDll.MLabel
    Friend WithEvents pbDr0 As monstermcGuiDll.MProgressBar
    Friend WithEvents lblDn1 As monstermcGuiDll.MLabel
    Friend WithEvents lblDu1 As monstermcGuiDll.MLabel
    Friend WithEvents pbDr1 As monstermcGuiDll.MProgressBar
    Friend WithEvents lblDn2 As monstermcGuiDll.MLabel
    Friend WithEvents lblDu2 As monstermcGuiDll.MLabel
    Friend WithEvents pbDr2 As monstermcGuiDll.MProgressBar
    Friend WithEvents shadow As monstermcGuiDll.MShadowForm
    Friend WithEvents resizer As monstermcGuiDll.MResizeForm
    Friend WithEvents dragger As monstermcGuiDll.MDragControl
    Friend WithEvents closer As monstermcGuiDll.MCloseForm
End Class