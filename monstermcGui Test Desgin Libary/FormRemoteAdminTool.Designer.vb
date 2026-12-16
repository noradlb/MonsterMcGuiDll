' monstermcGui Test Desgin Libary - Design 07: "Remote Admin Tool" (dark, frameless, no theme frame)
' Window chrome is built from standalone components: MGradientPanel + MPanel header + MControlBox + MShadowForm + MResizeForm + MDragControl + MCloseForm.
' Add a Form named FormRemoteAdminTool and replace its Designer file with this one.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormRemoteAdminTool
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
        Me.tab0 = New monstermcGuiDll.MChip()
        Me.tab1 = New monstermcGuiDll.MChip()
        Me.tab2 = New monstermcGuiDll.MChip()
        Me.tab3 = New monstermcGuiDll.MChip()
        Me.tab4 = New monstermcGuiDll.MChip()
        Me.pillAdmin = New monstermcGuiDll.MLabel()
        Me.ctlBox = New monstermcGuiDll.MControlBox()
        Me.pnlRoot = New monstermcGuiDll.MContainer()
        Me.st0 = New monstermcGuiDll.MPanel()
        Me.stT0 = New monstermcGuiDll.MLabel()
        Me.stV0 = New monstermcGuiDll.MLabel()
        Me.stS0 = New monstermcGuiDll.MLabel()
        Me.stR0 = New monstermcGuiDll.MCircleProgressBar()
        Me.st1 = New monstermcGuiDll.MPanel()
        Me.stT1 = New monstermcGuiDll.MLabel()
        Me.stV1 = New monstermcGuiDll.MLabel()
        Me.stS1 = New monstermcGuiDll.MLabel()
        Me.stR1 = New monstermcGuiDll.MCircleProgressBar()
        Me.st2 = New monstermcGuiDll.MPanel()
        Me.stT2 = New monstermcGuiDll.MLabel()
        Me.stV2 = New monstermcGuiDll.MLabel()
        Me.stS2 = New monstermcGuiDll.MLabel()
        Me.stR2 = New monstermcGuiDll.MCircleProgressBar()
        Me.st3 = New monstermcGuiDll.MPanel()
        Me.stT3 = New monstermcGuiDll.MLabel()
        Me.stV3 = New monstermcGuiDll.MLabel()
        Me.stS3 = New monstermcGuiDll.MLabel()
        Me.stR3 = New monstermcGuiDll.MCircleProgressBar()
        Me.cardFleet = New monstermcGuiDll.MPanel()
        Me.lblFleetT = New monstermcGuiDll.MLabel()
        Me.txtFilter = New monstermcGuiDll.MTextBox()
        Me.chipF0 = New monstermcGuiDll.MChip()
        Me.chipF1 = New monstermcGuiDll.MChip()
        Me.chipF2 = New monstermcGuiDll.MChip()
        Me.chipF3 = New monstermcGuiDll.MChip()
        Me.sepFleet = New monstermcGuiDll.MHSeparator()
        Me.hd0 = New monstermcGuiDll.MLabel()
        Me.hd1 = New monstermcGuiDll.MLabel()
        Me.hd2 = New monstermcGuiDll.MLabel()
        Me.hd3 = New monstermcGuiDll.MLabel()
        Me.hd4 = New monstermcGuiDll.MLabel()
        Me.hd5 = New monstermcGuiDll.MLabel()
        Me.mr0 = New monstermcGuiDll.MPanel()
        Me.av0 = New monstermcGuiDll.MCircleButton()
        Me.nm0 = New monstermcGuiDll.MLabel()
        Me.sb0 = New monstermcGuiDll.MLabel()
        Me.pl0 = New monstermcGuiDll.MLabel()
        Me.cpu0 = New monstermcGuiDll.MProgressBar()
        Me.cl0 = New monstermcGuiDll.MLabel()
        Me.rm0 = New monstermcGuiDll.MLabel()
        Me.pg0 = New monstermcGuiDll.MLabel()
        Me.os0 = New monstermcGuiDll.MLabel()
        Me.hov0 = New monstermcGuiDll.MButtonHoverEffect()
        Me.mr1 = New monstermcGuiDll.MPanel()
        Me.av1 = New monstermcGuiDll.MCircleButton()
        Me.nm1 = New monstermcGuiDll.MLabel()
        Me.sb1 = New monstermcGuiDll.MLabel()
        Me.pl1 = New monstermcGuiDll.MLabel()
        Me.cpu1 = New monstermcGuiDll.MProgressBar()
        Me.cl1 = New monstermcGuiDll.MLabel()
        Me.rm1 = New monstermcGuiDll.MLabel()
        Me.pg1 = New monstermcGuiDll.MLabel()
        Me.os1 = New monstermcGuiDll.MLabel()
        Me.hov1 = New monstermcGuiDll.MButtonHoverEffect()
        Me.mr2 = New monstermcGuiDll.MPanel()
        Me.av2 = New monstermcGuiDll.MCircleButton()
        Me.nm2 = New monstermcGuiDll.MLabel()
        Me.sb2 = New monstermcGuiDll.MLabel()
        Me.pl2 = New monstermcGuiDll.MLabel()
        Me.cpu2 = New monstermcGuiDll.MProgressBar()
        Me.cl2 = New monstermcGuiDll.MLabel()
        Me.rm2 = New monstermcGuiDll.MLabel()
        Me.pg2 = New monstermcGuiDll.MLabel()
        Me.os2 = New monstermcGuiDll.MLabel()
        Me.hov2 = New monstermcGuiDll.MButtonHoverEffect()
        Me.mr3 = New monstermcGuiDll.MPanel()
        Me.av3 = New monstermcGuiDll.MCircleButton()
        Me.nm3 = New monstermcGuiDll.MLabel()
        Me.sb3 = New monstermcGuiDll.MLabel()
        Me.pl3 = New monstermcGuiDll.MLabel()
        Me.cpu3 = New monstermcGuiDll.MProgressBar()
        Me.cl3 = New monstermcGuiDll.MLabel()
        Me.rm3 = New monstermcGuiDll.MLabel()
        Me.pg3 = New monstermcGuiDll.MLabel()
        Me.os3 = New monstermcGuiDll.MLabel()
        Me.hov3 = New monstermcGuiDll.MButtonHoverEffect()
        Me.mr4 = New monstermcGuiDll.MPanel()
        Me.av4 = New monstermcGuiDll.MCircleButton()
        Me.nm4 = New monstermcGuiDll.MLabel()
        Me.sb4 = New monstermcGuiDll.MLabel()
        Me.pl4 = New monstermcGuiDll.MLabel()
        Me.cpu4 = New monstermcGuiDll.MProgressBar()
        Me.cl4 = New monstermcGuiDll.MLabel()
        Me.rm4 = New monstermcGuiDll.MLabel()
        Me.pg4 = New monstermcGuiDll.MLabel()
        Me.os4 = New monstermcGuiDll.MLabel()
        Me.hov4 = New monstermcGuiDll.MButtonHoverEffect()
        Me.mr5 = New monstermcGuiDll.MPanel()
        Me.av5 = New monstermcGuiDll.MCircleButton()
        Me.nm5 = New monstermcGuiDll.MLabel()
        Me.sb5 = New monstermcGuiDll.MLabel()
        Me.pl5 = New monstermcGuiDll.MLabel()
        Me.cpu5 = New monstermcGuiDll.MProgressBar()
        Me.cl5 = New monstermcGuiDll.MLabel()
        Me.rm5 = New monstermcGuiDll.MLabel()
        Me.pg5 = New monstermcGuiDll.MLabel()
        Me.os5 = New monstermcGuiDll.MLabel()
        Me.hov5 = New monstermcGuiDll.MButtonHoverEffect()
        Me.mr6 = New monstermcGuiDll.MPanel()
        Me.av6 = New monstermcGuiDll.MCircleButton()
        Me.nm6 = New monstermcGuiDll.MLabel()
        Me.sb6 = New monstermcGuiDll.MLabel()
        Me.pl6 = New monstermcGuiDll.MLabel()
        Me.cpu6 = New monstermcGuiDll.MProgressBar()
        Me.cl6 = New monstermcGuiDll.MLabel()
        Me.rm6 = New monstermcGuiDll.MLabel()
        Me.pg6 = New monstermcGuiDll.MLabel()
        Me.os6 = New monstermcGuiDll.MLabel()
        Me.hov6 = New monstermcGuiDll.MButtonHoverEffect()
        Me.mr7 = New monstermcGuiDll.MPanel()
        Me.av7 = New monstermcGuiDll.MCircleButton()
        Me.nm7 = New monstermcGuiDll.MLabel()
        Me.sb7 = New monstermcGuiDll.MLabel()
        Me.pl7 = New monstermcGuiDll.MLabel()
        Me.cpu7 = New monstermcGuiDll.MProgressBar()
        Me.cl7 = New monstermcGuiDll.MLabel()
        Me.rm7 = New monstermcGuiDll.MLabel()
        Me.pg7 = New monstermcGuiDll.MLabel()
        Me.os7 = New monstermcGuiDll.MLabel()
        Me.hov7 = New monstermcGuiDll.MButtonHoverEffect()
        Me.lblPage = New monstermcGuiDll.MLabel()
        Me.pbSync = New monstermcGuiDll.MProgressBar()
        Me.lblSync = New monstermcGuiDll.MLabel()
        Me.cardSel = New monstermcGuiDll.MPanel()
        Me.lblSelT = New monstermcGuiDll.MLabel()
        Me.plSel = New monstermcGuiDll.MLabel()
        Me.avSel = New monstermcGuiDll.MCircleButton()
        Me.lblSelN = New monstermcGuiDll.MLabel()
        Me.lblSelI = New monstermcGuiDll.MLabel()
        Me.lblSelU = New monstermcGuiDll.MLabel()
        Me.rgCpu = New monstermcGuiDll.MCircleProgressBar()
        Me.rgRam = New monstermcGuiDll.MCircleProgressBar()
        Me.rgDisk = New monstermcGuiDll.MCircleProgressBar()
        Me.act0 = New monstermcGuiDll.MGradientButton()
        Me.act1 = New monstermcGuiDll.MGradientButton()
        Me.act2 = New monstermcGuiDll.MGradientButton()
        Me.act3 = New monstermcGuiDll.MGradientButton()
        Me.cardTerm = New monstermcGuiDll.MPanel()
        Me.lblTermT = New monstermcGuiDll.MLabel()
        Me.plTerm = New monstermcGuiDll.MLabel()
        Me.txtTerm = New monstermcGuiDll.MTextBox()
        Me.txtCmd = New monstermcGuiDll.MTextBox()
        Me.btnRun = New monstermcGuiDll.MGradientButton()
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.bg.SuspendLayout()
        Me.header.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.st0.SuspendLayout()
        Me.st1.SuspendLayout()
        Me.st2.SuspendLayout()
        Me.st3.SuspendLayout()
        Me.cardFleet.SuspendLayout()
        Me.mr0.SuspendLayout()
        Me.mr1.SuspendLayout()
        Me.mr2.SuspendLayout()
        Me.mr3.SuspendLayout()
        Me.mr4.SuspendLayout()
        Me.mr5.SuspendLayout()
        Me.mr6.SuspendLayout()
        Me.mr7.SuspendLayout()
        Me.cardSel.SuspendLayout()
        Me.cardTerm.SuspendLayout()
        Me.SuspendLayout()
        '
        'bg
        '
        Me.bg.Controls.Add(Me.header)
        Me.bg.Controls.Add(Me.pnlRoot)
        Me.bg.BorderRadius = 0
        Me.bg.Dock = System.Windows.Forms.DockStyle.Fill
        Me.bg.EndColor = System.Drawing.Color.FromArgb(12, 16, 34)
        Me.bg.GradientAngle = 135.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Size = New System.Drawing.Size(1400, 820)
        Me.bg.StartColor = System.Drawing.Color.FromArgb(7, 11, 20)
        Me.bg.TabIndex = 0
        '
        'header
        '
        Me.header.Controls.Add(Me.avBrand)
        Me.header.Controls.Add(Me.lblBrand)
        Me.header.Controls.Add(Me.tab0)
        Me.header.Controls.Add(Me.tab1)
        Me.header.Controls.Add(Me.tab2)
        Me.header.Controls.Add(Me.tab3)
        Me.header.Controls.Add(Me.tab4)
        Me.header.Controls.Add(Me.pillAdmin)
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.BorderRadius = 0
        Me.header.BorderThickness = 0
        Me.header.Elevation = 2
        Me.header.FillColor = System.Drawing.Color.FromArgb(11, 17, 30)
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.ShadowSize = 8
        Me.header.ShowShadow = True
        Me.header.Size = New System.Drawing.Size(1400, 56)
        Me.header.TabIndex = 0
        '
        'avBrand
        '
        Me.avBrand.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.avBrand.ForeColor = System.Drawing.Color.White
        Me.avBrand.Location = New System.Drawing.Point(20, 6)
        Me.avBrand.Name = "avBrand"
        Me.avBrand.PlaceholderColor = System.Drawing.Color.FromArgb(28, 38, 62)
        Me.avBrand.RingColor = System.Drawing.Color.FromArgb(0, 200, 255)
        Me.avBrand.RingColor2 = System.Drawing.Color.FromArgb(80, 120, 255)
        Me.avBrand.RingThickness = 2
        Me.avBrand.Size = New System.Drawing.Size(44, 44)
        Me.avBrand.TabIndex = 0
        Me.avBrand.Text = "RA"
        '
        'lblBrand
        '
        Me.lblBrand.AutoSize = False
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblBrand.Location = New System.Drawing.Point(76, 10)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Size = New System.Drawing.Size(200, 36)
        Me.lblBrand.TabIndex = 1
        Me.lblBrand.Text = "RemoteAdmin"
        Me.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tab0
        '
        Me.tab0.BorderRadius = 16
        Me.tab0.Checkable = True
        Me.tab0.FillColor = System.Drawing.Color.FromArgb(22, 32, 56)
        Me.tab0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab0.ForeColor = System.Drawing.Color.White
        Me.tab0.HoverColor = System.Drawing.Color.FromArgb(34, 48, 82)
        Me.tab0.Location = New System.Drawing.Point(330, 13)
        Me.tab0.Name = "tab0"
        Me.tab0.PressedColor = System.Drawing.Color.FromArgb(16, 24, 44)
        Me.tab0.Selected = True
        Me.tab0.SelectedFillColor = System.Drawing.Color.FromArgb(80, 120, 255)
        Me.tab0.SelectedTextColor = System.Drawing.Color.White
        Me.tab0.Size = New System.Drawing.Size(104, 32)
        Me.tab0.TabIndex = 2
        Me.tab0.Text = "Fleet"
        '
        'tab1
        '
        Me.tab1.BorderRadius = 16
        Me.tab1.Checkable = True
        Me.tab1.FillColor = System.Drawing.Color.FromArgb(22, 32, 56)
        Me.tab1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab1.ForeColor = System.Drawing.Color.White
        Me.tab1.HoverColor = System.Drawing.Color.FromArgb(34, 48, 82)
        Me.tab1.Location = New System.Drawing.Point(442, 13)
        Me.tab1.Name = "tab1"
        Me.tab1.PressedColor = System.Drawing.Color.FromArgb(16, 24, 44)
        Me.tab1.Selected = False
        Me.tab1.SelectedFillColor = System.Drawing.Color.FromArgb(80, 120, 255)
        Me.tab1.SelectedTextColor = System.Drawing.Color.White
        Me.tab1.Size = New System.Drawing.Size(104, 32)
        Me.tab1.TabIndex = 3
        Me.tab1.Text = "Processes"
        '
        'tab2
        '
        Me.tab2.BorderRadius = 16
        Me.tab2.Checkable = True
        Me.tab2.FillColor = System.Drawing.Color.FromArgb(22, 32, 56)
        Me.tab2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab2.ForeColor = System.Drawing.Color.White
        Me.tab2.HoverColor = System.Drawing.Color.FromArgb(34, 48, 82)
        Me.tab2.Location = New System.Drawing.Point(554, 13)
        Me.tab2.Name = "tab2"
        Me.tab2.PressedColor = System.Drawing.Color.FromArgb(16, 24, 44)
        Me.tab2.Selected = False
        Me.tab2.SelectedFillColor = System.Drawing.Color.FromArgb(80, 120, 255)
        Me.tab2.SelectedTextColor = System.Drawing.Color.White
        Me.tab2.Size = New System.Drawing.Size(104, 32)
        Me.tab2.TabIndex = 4
        Me.tab2.Text = "Files"
        '
        'tab3
        '
        Me.tab3.BorderRadius = 16
        Me.tab3.Checkable = True
        Me.tab3.FillColor = System.Drawing.Color.FromArgb(22, 32, 56)
        Me.tab3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab3.ForeColor = System.Drawing.Color.White
        Me.tab3.HoverColor = System.Drawing.Color.FromArgb(34, 48, 82)
        Me.tab3.Location = New System.Drawing.Point(666, 13)
        Me.tab3.Name = "tab3"
        Me.tab3.PressedColor = System.Drawing.Color.FromArgb(16, 24, 44)
        Me.tab3.Selected = False
        Me.tab3.SelectedFillColor = System.Drawing.Color.FromArgb(80, 120, 255)
        Me.tab3.SelectedTextColor = System.Drawing.Color.White
        Me.tab3.Size = New System.Drawing.Size(104, 32)
        Me.tab3.TabIndex = 5
        Me.tab3.Text = "Terminal"
        '
        'tab4
        '
        Me.tab4.BorderRadius = 16
        Me.tab4.Checkable = True
        Me.tab4.FillColor = System.Drawing.Color.FromArgb(22, 32, 56)
        Me.tab4.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab4.ForeColor = System.Drawing.Color.White
        Me.tab4.HoverColor = System.Drawing.Color.FromArgb(34, 48, 82)
        Me.tab4.Location = New System.Drawing.Point(778, 13)
        Me.tab4.Name = "tab4"
        Me.tab4.PressedColor = System.Drawing.Color.FromArgb(16, 24, 44)
        Me.tab4.Selected = False
        Me.tab4.SelectedFillColor = System.Drawing.Color.FromArgb(80, 120, 255)
        Me.tab4.SelectedTextColor = System.Drawing.Color.White
        Me.tab4.Size = New System.Drawing.Size(104, 32)
        Me.tab4.TabIndex = 6
        Me.tab4.Text = "Logs"
        '
        'pillAdmin
        '
        Me.pillAdmin.AutoSize = False
        Me.pillAdmin.BackGradientColor = System.Drawing.Color.FromArgb(8, 45, 62)
        Me.pillAdmin.BorderRadius = 11
        Me.pillAdmin.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pillAdmin.ForeColor = System.Drawing.Color.FromArgb(0, 200, 255)
        Me.pillAdmin.Location = New System.Drawing.Point(1100, 17)
        Me.pillAdmin.Name = "pillAdmin"
        Me.pillAdmin.Size = New System.Drawing.Size(100, 22)
        Me.pillAdmin.TabIndex = 7
        Me.pillAdmin.Text = "admin@corp"
        Me.pillAdmin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'ctlBox
        '
        Me.ctlBox.BoxStyle = monstermcGuiDll.MControlBoxStyle.Circles
        Me.ctlBox.Location = New System.Drawing.Point(1250, 8)
        Me.ctlBox.Name = "ctlBox"
        Me.ctlBox.ShowMaximize = False
        Me.ctlBox.Size = New System.Drawing.Size(140, 40)
        Me.ctlBox.TabIndex = 8
        '
        'pnlRoot
        '
        Me.pnlRoot.Controls.Add(Me.st0)
        Me.pnlRoot.Controls.Add(Me.st1)
        Me.pnlRoot.Controls.Add(Me.st2)
        Me.pnlRoot.Controls.Add(Me.st3)
        Me.pnlRoot.Controls.Add(Me.cardFleet)
        Me.pnlRoot.Controls.Add(Me.cardSel)
        Me.pnlRoot.Controls.Add(Me.cardTerm)
        Me.pnlRoot.BorderRadius = 0
        Me.pnlRoot.FillColor = System.Drawing.Color.Transparent
        Me.pnlRoot.Location = New System.Drawing.Point(0, 56)
        Me.pnlRoot.Name = "pnlRoot"
        Me.pnlRoot.Size = New System.Drawing.Size(1400, 764)
        Me.pnlRoot.TabIndex = 1
        '
        'st0
        '
        Me.st0.Controls.Add(Me.stT0)
        Me.st0.Controls.Add(Me.stV0)
        Me.st0.Controls.Add(Me.stS0)
        Me.st0.Controls.Add(Me.stR0)
        Me.st0.BorderColor = System.Drawing.Color.FromArgb(36, 50, 82)
        Me.st0.BorderRadius = 16
        Me.st0.BorderThickness = 1
        Me.st0.FillColor = System.Drawing.Color.FromArgb(15, 22, 38)
        Me.st0.Location = New System.Drawing.Point(16, 12)
        Me.st0.Name = "st0"
        Me.st0.Size = New System.Drawing.Size(234, 104)
        Me.st0.TabIndex = 0
        '
        'stT0
        '
        Me.stT0.AutoSize = False
        Me.stT0.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stT0.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.stT0.Location = New System.Drawing.Point(18, 12)
        Me.stT0.Name = "stT0"
        Me.stT0.Size = New System.Drawing.Size(140, 20)
        Me.stT0.TabIndex = 0
        Me.stT0.Text = "Machines online"
        Me.stT0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'stV0
        '
        Me.stV0.AutoSize = False
        Me.stV0.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.stV0.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.stV0.Location = New System.Drawing.Point(18, 32)
        Me.stV0.Name = "stV0"
        Me.stV0.Size = New System.Drawing.Size(130, 40)
        Me.stV0.TabIndex = 1
        Me.stV0.Text = "128"
        Me.stV0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'stS0
        '
        Me.stS0.AutoSize = False
        Me.stS0.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.stS0.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.stS0.Location = New System.Drawing.Point(18, 74)
        Me.stS0.Name = "stS0"
        Me.stS0.Size = New System.Drawing.Size(140, 20)
        Me.stS0.TabIndex = 2
        Me.stS0.Text = "of 150 managed"
        Me.stS0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'stR0
        '
        Me.stR0.BarColor = System.Drawing.Color.FromArgb(0, 200, 255)
        Me.stR0.BarGradientColor = System.Drawing.Color.FromArgb(80, 120, 255)
        Me.stR0.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.stR0.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.stR0.Location = New System.Drawing.Point(150, 22)
        Me.stR0.Name = "stR0"
        Me.stR0.ShowText = True
        Me.stR0.Size = New System.Drawing.Size(64, 64)
        Me.stR0.SubText = ""
        Me.stR0.TabIndex = 3
        Me.stR0.Thickness = 6
        Me.stR0.TrackColor = System.Drawing.Color.FromArgb(30, 42, 70)
        Me.stR0.Value = 85
        '
        'st1
        '
        Me.st1.Controls.Add(Me.stT1)
        Me.st1.Controls.Add(Me.stV1)
        Me.st1.Controls.Add(Me.stS1)
        Me.st1.Controls.Add(Me.stR1)
        Me.st1.BorderColor = System.Drawing.Color.FromArgb(36, 50, 82)
        Me.st1.BorderRadius = 16
        Me.st1.BorderThickness = 1
        Me.st1.FillColor = System.Drawing.Color.FromArgb(15, 22, 38)
        Me.st1.Location = New System.Drawing.Point(266, 12)
        Me.st1.Name = "st1"
        Me.st1.Size = New System.Drawing.Size(234, 104)
        Me.st1.TabIndex = 1
        '
        'stT1
        '
        Me.stT1.AutoSize = False
        Me.stT1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stT1.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.stT1.Location = New System.Drawing.Point(18, 12)
        Me.stT1.Name = "stT1"
        Me.stT1.Size = New System.Drawing.Size(140, 20)
        Me.stT1.TabIndex = 0
        Me.stT1.Text = "Active alerts"
        Me.stT1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'stV1
        '
        Me.stV1.AutoSize = False
        Me.stV1.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.stV1.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.stV1.Location = New System.Drawing.Point(18, 32)
        Me.stV1.Name = "stV1"
        Me.stV1.Size = New System.Drawing.Size(130, 40)
        Me.stV1.TabIndex = 1
        Me.stV1.Text = "7"
        Me.stV1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'stS1
        '
        Me.stS1.AutoSize = False
        Me.stS1.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.stS1.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.stS1.Location = New System.Drawing.Point(18, 74)
        Me.stS1.Name = "stS1"
        Me.stS1.Size = New System.Drawing.Size(140, 20)
        Me.stS1.TabIndex = 2
        Me.stS1.Text = "3 critical"
        Me.stS1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'stR1
        '
        Me.stR1.BarColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.stR1.BarGradientColor = System.Drawing.Color.FromArgb(251, 113, 60)
        Me.stR1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.stR1.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.stR1.Location = New System.Drawing.Point(150, 22)
        Me.stR1.Name = "stR1"
        Me.stR1.ShowText = True
        Me.stR1.Size = New System.Drawing.Size(64, 64)
        Me.stR1.SubText = ""
        Me.stR1.TabIndex = 3
        Me.stR1.Thickness = 6
        Me.stR1.TrackColor = System.Drawing.Color.FromArgb(30, 42, 70)
        Me.stR1.Value = 35
        '
        'st2
        '
        Me.st2.Controls.Add(Me.stT2)
        Me.st2.Controls.Add(Me.stV2)
        Me.st2.Controls.Add(Me.stS2)
        Me.st2.Controls.Add(Me.stR2)
        Me.st2.BorderColor = System.Drawing.Color.FromArgb(36, 50, 82)
        Me.st2.BorderRadius = 16
        Me.st2.BorderThickness = 1
        Me.st2.FillColor = System.Drawing.Color.FromArgb(15, 22, 38)
        Me.st2.Location = New System.Drawing.Point(516, 12)
        Me.st2.Name = "st2"
        Me.st2.Size = New System.Drawing.Size(234, 104)
        Me.st2.TabIndex = 2
        '
        'stT2
        '
        Me.stT2.AutoSize = False
        Me.stT2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stT2.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.stT2.Location = New System.Drawing.Point(18, 12)
        Me.stT2.Name = "stT2"
        Me.stT2.Size = New System.Drawing.Size(140, 20)
        Me.stT2.TabIndex = 0
        Me.stT2.Text = "Average CPU"
        Me.stT2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'stV2
        '
        Me.stV2.AutoSize = False
        Me.stV2.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.stV2.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.stV2.Location = New System.Drawing.Point(18, 32)
        Me.stV2.Name = "stV2"
        Me.stV2.Size = New System.Drawing.Size(130, 40)
        Me.stV2.TabIndex = 1
        Me.stV2.Text = "42%"
        Me.stV2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'stS2
        '
        Me.stS2.AutoSize = False
        Me.stS2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.stS2.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.stS2.Location = New System.Drawing.Point(18, 74)
        Me.stS2.Name = "stS2"
        Me.stS2.Size = New System.Drawing.Size(140, 20)
        Me.stS2.TabIndex = 2
        Me.stS2.Text = "last 15 minutes"
        Me.stS2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'stR2
        '
        Me.stR2.BarColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.stR2.BarGradientColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.stR2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.stR2.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.stR2.Location = New System.Drawing.Point(150, 22)
        Me.stR2.Name = "stR2"
        Me.stR2.ShowText = True
        Me.stR2.Size = New System.Drawing.Size(64, 64)
        Me.stR2.SubText = ""
        Me.stR2.TabIndex = 3
        Me.stR2.Thickness = 6
        Me.stR2.TrackColor = System.Drawing.Color.FromArgb(30, 42, 70)
        Me.stR2.Value = 42
        '
        'st3
        '
        Me.st3.Controls.Add(Me.stT3)
        Me.st3.Controls.Add(Me.stV3)
        Me.st3.Controls.Add(Me.stS3)
        Me.st3.Controls.Add(Me.stR3)
        Me.st3.BorderColor = System.Drawing.Color.FromArgb(36, 50, 82)
        Me.st3.BorderRadius = 16
        Me.st3.BorderThickness = 1
        Me.st3.FillColor = System.Drawing.Color.FromArgb(15, 22, 38)
        Me.st3.Location = New System.Drawing.Point(766, 12)
        Me.st3.Name = "st3"
        Me.st3.Size = New System.Drawing.Size(234, 104)
        Me.st3.TabIndex = 3
        '
        'stT3
        '
        Me.stT3.AutoSize = False
        Me.stT3.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stT3.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.stT3.Location = New System.Drawing.Point(18, 12)
        Me.stT3.Name = "stT3"
        Me.stT3.Size = New System.Drawing.Size(140, 20)
        Me.stT3.TabIndex = 0
        Me.stT3.Text = "Network traffic"
        Me.stT3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'stV3
        '
        Me.stV3.AutoSize = False
        Me.stV3.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.stV3.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.stV3.Location = New System.Drawing.Point(18, 32)
        Me.stV3.Name = "stV3"
        Me.stV3.Size = New System.Drawing.Size(130, 40)
        Me.stV3.TabIndex = 1
        Me.stV3.Text = "1.8"
        Me.stV3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'stS3
        '
        Me.stS3.AutoSize = False
        Me.stS3.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.stS3.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.stS3.Location = New System.Drawing.Point(18, 74)
        Me.stS3.Name = "stS3"
        Me.stS3.Size = New System.Drawing.Size(140, 20)
        Me.stS3.TabIndex = 2
        Me.stS3.Text = "Gbps total"
        Me.stS3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'stR3
        '
        Me.stR3.BarColor = System.Drawing.Color.FromArgb(168, 85, 247)
        Me.stR3.BarGradientColor = System.Drawing.Color.FromArgb(80, 120, 255)
        Me.stR3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.stR3.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.stR3.Location = New System.Drawing.Point(150, 22)
        Me.stR3.Name = "stR3"
        Me.stR3.ShowText = True
        Me.stR3.Size = New System.Drawing.Size(64, 64)
        Me.stR3.SubText = ""
        Me.stR3.TabIndex = 3
        Me.stR3.Thickness = 6
        Me.stR3.TrackColor = System.Drawing.Color.FromArgb(30, 42, 70)
        Me.stR3.Value = 64
        '
        'cardFleet
        '
        Me.cardFleet.Controls.Add(Me.lblFleetT)
        Me.cardFleet.Controls.Add(Me.txtFilter)
        Me.cardFleet.Controls.Add(Me.chipF0)
        Me.cardFleet.Controls.Add(Me.chipF1)
        Me.cardFleet.Controls.Add(Me.chipF2)
        Me.cardFleet.Controls.Add(Me.chipF3)
        Me.cardFleet.Controls.Add(Me.sepFleet)
        Me.cardFleet.Controls.Add(Me.hd0)
        Me.cardFleet.Controls.Add(Me.hd1)
        Me.cardFleet.Controls.Add(Me.hd2)
        Me.cardFleet.Controls.Add(Me.hd3)
        Me.cardFleet.Controls.Add(Me.hd4)
        Me.cardFleet.Controls.Add(Me.hd5)
        Me.cardFleet.Controls.Add(Me.mr0)
        Me.cardFleet.Controls.Add(Me.mr1)
        Me.cardFleet.Controls.Add(Me.mr2)
        Me.cardFleet.Controls.Add(Me.mr3)
        Me.cardFleet.Controls.Add(Me.mr4)
        Me.cardFleet.Controls.Add(Me.mr5)
        Me.cardFleet.Controls.Add(Me.mr6)
        Me.cardFleet.Controls.Add(Me.mr7)
        Me.cardFleet.Controls.Add(Me.lblPage)
        Me.cardFleet.Controls.Add(Me.pbSync)
        Me.cardFleet.Controls.Add(Me.lblSync)
        Me.cardFleet.BorderColor = System.Drawing.Color.FromArgb(36, 50, 82)
        Me.cardFleet.BorderRadius = 16
        Me.cardFleet.BorderThickness = 1
        Me.cardFleet.FillColor = System.Drawing.Color.FromArgb(15, 22, 38)
        Me.cardFleet.Location = New System.Drawing.Point(16, 132)
        Me.cardFleet.Name = "cardFleet"
        Me.cardFleet.Size = New System.Drawing.Size(984, 624)
        Me.cardFleet.TabIndex = 4
        '
        'lblFleetT
        '
        Me.lblFleetT.AutoSize = False
        Me.lblFleetT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblFleetT.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.lblFleetT.Location = New System.Drawing.Point(22, 14)
        Me.lblFleetT.Name = "lblFleetT"
        Me.lblFleetT.Size = New System.Drawing.Size(260, 28)
        Me.lblFleetT.TabIndex = 0
        Me.lblFleetT.Text = "Managed machines"
        Me.lblFleetT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtFilter
        '
        Me.txtFilter.CornerRadius = 10
        Me.txtFilter.FillColor = System.Drawing.Color.FromArgb(22, 32, 56)
        Me.txtFilter.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtFilter.LeftIcon = monstermcGuiDll.MTextIcon.Search
        Me.txtFilter.Location = New System.Drawing.Point(436, 12)
        Me.txtFilter.Name = "txtFilter"
        Me.txtFilter.PlaceholderText = "Search hostname or IP"
        Me.txtFilter.Preset = monstermcGuiDll.MTextBoxPreset.Dark
        Me.txtFilter.ShowClearButton = True
        Me.txtFilter.Size = New System.Drawing.Size(240, 36)
        Me.txtFilter.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtFilter.TabIndex = 1
        '
        'chipF0
        '
        Me.chipF0.BorderRadius = 16
        Me.chipF0.Checkable = True
        Me.chipF0.FillColor = System.Drawing.Color.FromArgb(22, 32, 56)
        Me.chipF0.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipF0.ForeColor = System.Drawing.Color.White
        Me.chipF0.HoverColor = System.Drawing.Color.FromArgb(34, 48, 82)
        Me.chipF0.Location = New System.Drawing.Point(690, 14)
        Me.chipF0.Name = "chipF0"
        Me.chipF0.PressedColor = System.Drawing.Color.FromArgb(16, 24, 44)
        Me.chipF0.Selected = True
        Me.chipF0.SelectedFillColor = System.Drawing.Color.FromArgb(80, 120, 255)
        Me.chipF0.SelectedTextColor = System.Drawing.Color.White
        Me.chipF0.Size = New System.Drawing.Size(66, 32)
        Me.chipF0.TabIndex = 2
        Me.chipF0.Text = "All"
        '
        'chipF1
        '
        Me.chipF1.BorderRadius = 16
        Me.chipF1.Checkable = True
        Me.chipF1.FillColor = System.Drawing.Color.FromArgb(22, 32, 56)
        Me.chipF1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipF1.ForeColor = System.Drawing.Color.White
        Me.chipF1.HoverColor = System.Drawing.Color.FromArgb(34, 48, 82)
        Me.chipF1.Location = New System.Drawing.Point(760, 14)
        Me.chipF1.Name = "chipF1"
        Me.chipF1.PressedColor = System.Drawing.Color.FromArgb(16, 24, 44)
        Me.chipF1.Selected = False
        Me.chipF1.SelectedFillColor = System.Drawing.Color.FromArgb(80, 120, 255)
        Me.chipF1.SelectedTextColor = System.Drawing.Color.White
        Me.chipF1.Size = New System.Drawing.Size(66, 32)
        Me.chipF1.TabIndex = 3
        Me.chipF1.Text = "Online"
        '
        'chipF2
        '
        Me.chipF2.BorderRadius = 16
        Me.chipF2.Checkable = True
        Me.chipF2.FillColor = System.Drawing.Color.FromArgb(22, 32, 56)
        Me.chipF2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipF2.ForeColor = System.Drawing.Color.White
        Me.chipF2.HoverColor = System.Drawing.Color.FromArgb(34, 48, 82)
        Me.chipF2.Location = New System.Drawing.Point(830, 14)
        Me.chipF2.Name = "chipF2"
        Me.chipF2.PressedColor = System.Drawing.Color.FromArgb(16, 24, 44)
        Me.chipF2.Selected = False
        Me.chipF2.SelectedFillColor = System.Drawing.Color.FromArgb(80, 120, 255)
        Me.chipF2.SelectedTextColor = System.Drawing.Color.White
        Me.chipF2.Size = New System.Drawing.Size(66, 32)
        Me.chipF2.TabIndex = 4
        Me.chipF2.Text = "Offline"
        '
        'chipF3
        '
        Me.chipF3.BorderRadius = 16
        Me.chipF3.Checkable = True
        Me.chipF3.FillColor = System.Drawing.Color.FromArgb(22, 32, 56)
        Me.chipF3.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipF3.ForeColor = System.Drawing.Color.White
        Me.chipF3.HoverColor = System.Drawing.Color.FromArgb(34, 48, 82)
        Me.chipF3.Location = New System.Drawing.Point(900, 14)
        Me.chipF3.Name = "chipF3"
        Me.chipF3.PressedColor = System.Drawing.Color.FromArgb(16, 24, 44)
        Me.chipF3.Selected = False
        Me.chipF3.SelectedFillColor = System.Drawing.Color.FromArgb(80, 120, 255)
        Me.chipF3.SelectedTextColor = System.Drawing.Color.White
        Me.chipF3.Size = New System.Drawing.Size(66, 32)
        Me.chipF3.TabIndex = 5
        Me.chipF3.Text = "Alerts"
        '
        'sepFleet
        '
        Me.sepFleet.LineColor = System.Drawing.Color.FromArgb(48, 64, 100)
        Me.sepFleet.Location = New System.Drawing.Point(20, 56)
        Me.sepFleet.Name = "sepFleet"
        Me.sepFleet.Size = New System.Drawing.Size(944, 10)
        Me.sepFleet.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepFleet.TabIndex = 6
        '
        'hd0
        '
        Me.hd0.AutoSize = False
        Me.hd0.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.hd0.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.hd0.Location = New System.Drawing.Point(76, 64)
        Me.hd0.Name = "hd0"
        Me.hd0.Size = New System.Drawing.Size(80, 18)
        Me.hd0.TabIndex = 7
        Me.hd0.Text = "MACHINE"
        Me.hd0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hd1
        '
        Me.hd1.AutoSize = False
        Me.hd1.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.hd1.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.hd1.Location = New System.Drawing.Point(300, 64)
        Me.hd1.Name = "hd1"
        Me.hd1.Size = New System.Drawing.Size(66, 18)
        Me.hd1.TabIndex = 8
        Me.hd1.Text = "STATUS"
        Me.hd1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hd2
        '
        Me.hd2.AutoSize = False
        Me.hd2.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.hd2.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.hd2.Location = New System.Drawing.Point(400, 64)
        Me.hd2.Name = "hd2"
        Me.hd2.Size = New System.Drawing.Size(66, 18)
        Me.hd2.TabIndex = 9
        Me.hd2.Text = "CPU"
        Me.hd2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hd3
        '
        Me.hd3.AutoSize = False
        Me.hd3.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.hd3.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.hd3.Location = New System.Drawing.Point(578, 64)
        Me.hd3.Name = "hd3"
        Me.hd3.Size = New System.Drawing.Size(66, 18)
        Me.hd3.TabIndex = 10
        Me.hd3.Text = "MEMORY"
        Me.hd3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hd4
        '
        Me.hd4.AutoSize = False
        Me.hd4.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.hd4.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.hd4.Location = New System.Drawing.Point(654, 64)
        Me.hd4.Name = "hd4"
        Me.hd4.Size = New System.Drawing.Size(66, 18)
        Me.hd4.TabIndex = 11
        Me.hd4.Text = "PING"
        Me.hd4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hd5
        '
        Me.hd5.AutoSize = False
        Me.hd5.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.hd5.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.hd5.Location = New System.Drawing.Point(730, 64)
        Me.hd5.Name = "hd5"
        Me.hd5.Size = New System.Drawing.Size(66, 18)
        Me.hd5.TabIndex = 12
        Me.hd5.Text = "SYSTEM"
        Me.hd5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'mr0
        '
        Me.mr0.Controls.Add(Me.av0)
        Me.mr0.Controls.Add(Me.nm0)
        Me.mr0.Controls.Add(Me.sb0)
        Me.mr0.Controls.Add(Me.pl0)
        Me.mr0.Controls.Add(Me.cpu0)
        Me.mr0.Controls.Add(Me.cl0)
        Me.mr0.Controls.Add(Me.rm0)
        Me.mr0.Controls.Add(Me.pg0)
        Me.mr0.Controls.Add(Me.os0)
        Me.mr0.Controls.Add(Me.hov0)
        Me.mr0.BorderRadius = 14
        Me.mr0.BorderThickness = 0
        Me.mr0.FillColor = System.Drawing.Color.FromArgb(15, 22, 38)
        Me.mr0.HoverFillColor = System.Drawing.Color.FromArgb(22, 32, 56)
        Me.mr0.Location = New System.Drawing.Point(12, 90)
        Me.mr0.Name = "mr0"
        Me.mr0.Size = New System.Drawing.Size(960, 58)
        Me.mr0.TabIndex = 13
        '
        'av0
        '
        Me.av0.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.av0.ForeColor = System.Drawing.Color.White
        Me.av0.Location = New System.Drawing.Point(12, 9)
        Me.av0.Name = "av0"
        Me.av0.PlaceholderColor = System.Drawing.Color.FromArgb(28, 38, 62)
        Me.av0.RingColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.av0.RingColor2 = System.Drawing.Color.FromArgb(168, 85, 247)
        Me.av0.RingThickness = 2
        Me.av0.Size = New System.Drawing.Size(40, 40)
        Me.av0.TabIndex = 0
        Me.av0.Text = "WN"
        '
        'nm0
        '
        Me.nm0.AutoSize = False
        Me.nm0.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm0.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.nm0.Location = New System.Drawing.Point(64, 8)
        Me.nm0.Name = "nm0"
        Me.nm0.Size = New System.Drawing.Size(230, 22)
        Me.nm0.TabIndex = 1
        Me.nm0.Text = "DESK-AMMAN-07"
        Me.nm0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sb0
        '
        Me.sb0.AutoSize = False
        Me.sb0.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.sb0.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.sb0.Location = New System.Drawing.Point(64, 30)
        Me.sb0.Name = "sb0"
        Me.sb0.Size = New System.Drawing.Size(230, 20)
        Me.sb0.TabIndex = 2
        Me.sb0.Text = "Layla H.  -  192.168.1.24"
        Me.sb0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pl0
        '
        Me.pl0.AutoSize = False
        Me.pl0.BackGradientColor = System.Drawing.Color.FromArgb(16, 47, 45)
        Me.pl0.BorderRadius = 11
        Me.pl0.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pl0.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.pl0.Location = New System.Drawing.Point(288, 18)
        Me.pl0.Name = "pl0"
        Me.pl0.Size = New System.Drawing.Size(70, 22)
        Me.pl0.TabIndex = 3
        Me.pl0.Text = "Online"
        Me.pl0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cpu0
        '
        Me.cpu0.BorderRadius = 7
        Me.cpu0.ColorByValue = True
        Me.cpu0.Location = New System.Drawing.Point(388, 22)
        Me.cpu0.Name = "cpu0"
        Me.cpu0.Size = New System.Drawing.Size(120, 14)
        Me.cpu0.TabIndex = 4
        Me.cpu0.TrackColor = System.Drawing.Color.FromArgb(30, 42, 70)
        Me.cpu0.Value = 38.0!
        '
        'cl0
        '
        Me.cl0.AutoSize = False
        Me.cl0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cl0.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.cl0.Location = New System.Drawing.Point(514, 17)
        Me.cl0.Name = "cl0"
        Me.cl0.Size = New System.Drawing.Size(46, 24)
        Me.cl0.TabIndex = 5
        Me.cl0.Text = "38%"
        Me.cl0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rm0
        '
        Me.rm0.AutoSize = False
        Me.rm0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rm0.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.rm0.Location = New System.Drawing.Point(566, 17)
        Me.rm0.Name = "rm0"
        Me.rm0.Size = New System.Drawing.Size(72, 24)
        Me.rm0.TabIndex = 6
        Me.rm0.Text = "4.2 GB"
        Me.rm0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pg0
        '
        Me.pg0.AutoSize = False
        Me.pg0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.pg0.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.pg0.Location = New System.Drawing.Point(642, 17)
        Me.pg0.Name = "pg0"
        Me.pg0.Size = New System.Drawing.Size(70, 24)
        Me.pg0.TabIndex = 7
        Me.pg0.Text = "12 ms"
        Me.pg0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'os0
        '
        Me.os0.AutoSize = False
        Me.os0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.os0.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.os0.Location = New System.Drawing.Point(718, 17)
        Me.os0.Name = "os0"
        Me.os0.Size = New System.Drawing.Size(130, 24)
        Me.os0.TabIndex = 8
        Me.os0.Text = "Windows 11"
        Me.os0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hov0
        '
        Me.hov0.ColorHover = System.Drawing.Color.FromArgb(0, 200, 255)
        Me.hov0.ColorNone = System.Drawing.Color.FromArgb(90, 106, 150)
        Me.hov0.CornerRadius = 10
        Me.hov0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hov0.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.hov0.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hov0.Location = New System.Drawing.Point(852, 13)
        Me.hov0.Name = "hov0"
        Me.hov0.Size = New System.Drawing.Size(96, 32)
        Me.hov0.TabIndex = 9
        Me.hov0.Text = "Manage"
        Me.hov0.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'mr1
        '
        Me.mr1.Controls.Add(Me.av1)
        Me.mr1.Controls.Add(Me.nm1)
        Me.mr1.Controls.Add(Me.sb1)
        Me.mr1.Controls.Add(Me.pl1)
        Me.mr1.Controls.Add(Me.cpu1)
        Me.mr1.Controls.Add(Me.cl1)
        Me.mr1.Controls.Add(Me.rm1)
        Me.mr1.Controls.Add(Me.pg1)
        Me.mr1.Controls.Add(Me.os1)
        Me.mr1.Controls.Add(Me.hov1)
        Me.mr1.BorderColor = System.Drawing.Color.FromArgb(80, 120, 255)
        Me.mr1.BorderRadius = 14
        Me.mr1.BorderThickness = 1
        Me.mr1.FillColor = System.Drawing.Color.FromArgb(24, 34, 62)
        Me.mr1.FillGradientColor = System.Drawing.Color.FromArgb(30, 28, 66)
        Me.mr1.GradientAngle = 30.0!
        Me.mr1.Location = New System.Drawing.Point(12, 154)
        Me.mr1.Name = "mr1"
        Me.mr1.Size = New System.Drawing.Size(960, 58)
        Me.mr1.TabIndex = 14
        '
        'av1
        '
        Me.av1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.av1.ForeColor = System.Drawing.Color.White
        Me.av1.Location = New System.Drawing.Point(12, 9)
        Me.av1.Name = "av1"
        Me.av1.PlaceholderColor = System.Drawing.Color.FromArgb(28, 38, 62)
        Me.av1.RingColor = System.Drawing.Color.FromArgb(244, 63, 94)
        Me.av1.RingColor2 = System.Drawing.Color.FromArgb(251, 113, 133)
        Me.av1.RingThickness = 2
        Me.av1.Size = New System.Drawing.Size(40, 40)
        Me.av1.TabIndex = 0
        Me.av1.Text = "SV"
        '
        'nm1
        '
        Me.nm1.AutoSize = False
        Me.nm1.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm1.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.nm1.Location = New System.Drawing.Point(64, 8)
        Me.nm1.Name = "nm1"
        Me.nm1.Size = New System.Drawing.Size(230, 22)
        Me.nm1.TabIndex = 1
        Me.nm1.Text = "SRV-DB-02"
        Me.nm1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sb1
        '
        Me.sb1.AutoSize = False
        Me.sb1.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.sb1.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.sb1.Location = New System.Drawing.Point(64, 30)
        Me.sb1.Name = "sb1"
        Me.sb1.Size = New System.Drawing.Size(230, 20)
        Me.sb1.TabIndex = 2
        Me.sb1.Text = "Production  -  10.0.4.12"
        Me.sb1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pl1
        '
        Me.pl1.AutoSize = False
        Me.pl1.BackGradientColor = System.Drawing.Color.FromArgb(49, 30, 38)
        Me.pl1.BorderRadius = 11
        Me.pl1.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pl1.ForeColor = System.Drawing.Color.FromArgb(248, 113, 113)
        Me.pl1.Location = New System.Drawing.Point(288, 18)
        Me.pl1.Name = "pl1"
        Me.pl1.Size = New System.Drawing.Size(70, 22)
        Me.pl1.TabIndex = 3
        Me.pl1.Text = "Alert"
        Me.pl1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cpu1
        '
        Me.cpu1.BorderRadius = 7
        Me.cpu1.ColorByValue = True
        Me.cpu1.Location = New System.Drawing.Point(388, 22)
        Me.cpu1.Name = "cpu1"
        Me.cpu1.Size = New System.Drawing.Size(120, 14)
        Me.cpu1.TabIndex = 4
        Me.cpu1.TrackColor = System.Drawing.Color.FromArgb(30, 42, 70)
        Me.cpu1.Value = 92.0!
        '
        'cl1
        '
        Me.cl1.AutoSize = False
        Me.cl1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cl1.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.cl1.Location = New System.Drawing.Point(514, 17)
        Me.cl1.Name = "cl1"
        Me.cl1.Size = New System.Drawing.Size(46, 24)
        Me.cl1.TabIndex = 5
        Me.cl1.Text = "92%"
        Me.cl1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rm1
        '
        Me.rm1.AutoSize = False
        Me.rm1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rm1.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.rm1.Location = New System.Drawing.Point(566, 17)
        Me.rm1.Name = "rm1"
        Me.rm1.Size = New System.Drawing.Size(72, 24)
        Me.rm1.TabIndex = 6
        Me.rm1.Text = "28.4 GB"
        Me.rm1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pg1
        '
        Me.pg1.AutoSize = False
        Me.pg1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.pg1.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.pg1.Location = New System.Drawing.Point(642, 17)
        Me.pg1.Name = "pg1"
        Me.pg1.Size = New System.Drawing.Size(70, 24)
        Me.pg1.TabIndex = 7
        Me.pg1.Text = "3 ms"
        Me.pg1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'os1
        '
        Me.os1.AutoSize = False
        Me.os1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.os1.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.os1.Location = New System.Drawing.Point(718, 17)
        Me.os1.Name = "os1"
        Me.os1.Size = New System.Drawing.Size(130, 24)
        Me.os1.TabIndex = 8
        Me.os1.Text = "Ubuntu 22.04"
        Me.os1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hov1
        '
        Me.hov1.ColorHover = System.Drawing.Color.FromArgb(0, 200, 255)
        Me.hov1.ColorNone = System.Drawing.Color.FromArgb(90, 106, 150)
        Me.hov1.CornerRadius = 10
        Me.hov1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hov1.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.hov1.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hov1.Location = New System.Drawing.Point(852, 13)
        Me.hov1.Name = "hov1"
        Me.hov1.Size = New System.Drawing.Size(96, 32)
        Me.hov1.TabIndex = 9
        Me.hov1.Text = "Manage"
        Me.hov1.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'mr2
        '
        Me.mr2.Controls.Add(Me.av2)
        Me.mr2.Controls.Add(Me.nm2)
        Me.mr2.Controls.Add(Me.sb2)
        Me.mr2.Controls.Add(Me.pl2)
        Me.mr2.Controls.Add(Me.cpu2)
        Me.mr2.Controls.Add(Me.cl2)
        Me.mr2.Controls.Add(Me.rm2)
        Me.mr2.Controls.Add(Me.pg2)
        Me.mr2.Controls.Add(Me.os2)
        Me.mr2.Controls.Add(Me.hov2)
        Me.mr2.BorderRadius = 14
        Me.mr2.BorderThickness = 0
        Me.mr2.FillColor = System.Drawing.Color.FromArgb(15, 22, 38)
        Me.mr2.HoverFillColor = System.Drawing.Color.FromArgb(22, 32, 56)
        Me.mr2.Location = New System.Drawing.Point(12, 218)
        Me.mr2.Name = "mr2"
        Me.mr2.Size = New System.Drawing.Size(960, 58)
        Me.mr2.TabIndex = 15
        '
        'av2
        '
        Me.av2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.av2.ForeColor = System.Drawing.Color.White
        Me.av2.Location = New System.Drawing.Point(12, 9)
        Me.av2.Name = "av2"
        Me.av2.PlaceholderColor = System.Drawing.Color.FromArgb(28, 38, 62)
        Me.av2.RingColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.av2.RingColor2 = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.av2.RingThickness = 2
        Me.av2.Size = New System.Drawing.Size(40, 40)
        Me.av2.TabIndex = 0
        Me.av2.Text = "WN"
        '
        'nm2
        '
        Me.nm2.AutoSize = False
        Me.nm2.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm2.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.nm2.Location = New System.Drawing.Point(64, 8)
        Me.nm2.Name = "nm2"
        Me.nm2.Size = New System.Drawing.Size(230, 22)
        Me.nm2.TabIndex = 1
        Me.nm2.Text = "DESK-DUBAI-13"
        Me.nm2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sb2
        '
        Me.sb2.AutoSize = False
        Me.sb2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.sb2.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.sb2.Location = New System.Drawing.Point(64, 30)
        Me.sb2.Name = "sb2"
        Me.sb2.Size = New System.Drawing.Size(230, 20)
        Me.sb2.TabIndex = 2
        Me.sb2.Text = "Omar K.  -  192.168.7.51"
        Me.sb2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pl2
        '
        Me.pl2.AutoSize = False
        Me.pl2.BackGradientColor = System.Drawing.Color.FromArgb(16, 47, 45)
        Me.pl2.BorderRadius = 11
        Me.pl2.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pl2.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.pl2.Location = New System.Drawing.Point(288, 18)
        Me.pl2.Name = "pl2"
        Me.pl2.Size = New System.Drawing.Size(70, 22)
        Me.pl2.TabIndex = 3
        Me.pl2.Text = "Online"
        Me.pl2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cpu2
        '
        Me.cpu2.BorderRadius = 7
        Me.cpu2.ColorByValue = True
        Me.cpu2.Location = New System.Drawing.Point(388, 22)
        Me.cpu2.Name = "cpu2"
        Me.cpu2.Size = New System.Drawing.Size(120, 14)
        Me.cpu2.TabIndex = 4
        Me.cpu2.TrackColor = System.Drawing.Color.FromArgb(30, 42, 70)
        Me.cpu2.Value = 21.0!
        '
        'cl2
        '
        Me.cl2.AutoSize = False
        Me.cl2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cl2.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.cl2.Location = New System.Drawing.Point(514, 17)
        Me.cl2.Name = "cl2"
        Me.cl2.Size = New System.Drawing.Size(46, 24)
        Me.cl2.TabIndex = 5
        Me.cl2.Text = "21%"
        Me.cl2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rm2
        '
        Me.rm2.AutoSize = False
        Me.rm2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rm2.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.rm2.Location = New System.Drawing.Point(566, 17)
        Me.rm2.Name = "rm2"
        Me.rm2.Size = New System.Drawing.Size(72, 24)
        Me.rm2.TabIndex = 6
        Me.rm2.Text = "3.1 GB"
        Me.rm2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pg2
        '
        Me.pg2.AutoSize = False
        Me.pg2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.pg2.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.pg2.Location = New System.Drawing.Point(642, 17)
        Me.pg2.Name = "pg2"
        Me.pg2.Size = New System.Drawing.Size(70, 24)
        Me.pg2.TabIndex = 7
        Me.pg2.Text = "48 ms"
        Me.pg2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'os2
        '
        Me.os2.AutoSize = False
        Me.os2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.os2.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.os2.Location = New System.Drawing.Point(718, 17)
        Me.os2.Name = "os2"
        Me.os2.Size = New System.Drawing.Size(130, 24)
        Me.os2.TabIndex = 8
        Me.os2.Text = "Windows 10"
        Me.os2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hov2
        '
        Me.hov2.ColorHover = System.Drawing.Color.FromArgb(0, 200, 255)
        Me.hov2.ColorNone = System.Drawing.Color.FromArgb(90, 106, 150)
        Me.hov2.CornerRadius = 10
        Me.hov2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hov2.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.hov2.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hov2.Location = New System.Drawing.Point(852, 13)
        Me.hov2.Name = "hov2"
        Me.hov2.Size = New System.Drawing.Size(96, 32)
        Me.hov2.TabIndex = 9
        Me.hov2.Text = "Manage"
        Me.hov2.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'mr3
        '
        Me.mr3.Controls.Add(Me.av3)
        Me.mr3.Controls.Add(Me.nm3)
        Me.mr3.Controls.Add(Me.sb3)
        Me.mr3.Controls.Add(Me.pl3)
        Me.mr3.Controls.Add(Me.cpu3)
        Me.mr3.Controls.Add(Me.cl3)
        Me.mr3.Controls.Add(Me.rm3)
        Me.mr3.Controls.Add(Me.pg3)
        Me.mr3.Controls.Add(Me.os3)
        Me.mr3.Controls.Add(Me.hov3)
        Me.mr3.BorderRadius = 14
        Me.mr3.BorderThickness = 0
        Me.mr3.FillColor = System.Drawing.Color.FromArgb(15, 22, 38)
        Me.mr3.HoverFillColor = System.Drawing.Color.FromArgb(22, 32, 56)
        Me.mr3.Location = New System.Drawing.Point(12, 282)
        Me.mr3.Name = "mr3"
        Me.mr3.Size = New System.Drawing.Size(960, 58)
        Me.mr3.TabIndex = 16
        '
        'av3
        '
        Me.av3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.av3.ForeColor = System.Drawing.Color.White
        Me.av3.Location = New System.Drawing.Point(12, 9)
        Me.av3.Name = "av3"
        Me.av3.PlaceholderColor = System.Drawing.Color.FromArgb(28, 38, 62)
        Me.av3.RingColor = System.Drawing.Color.FromArgb(250, 204, 21)
        Me.av3.RingColor2 = System.Drawing.Color.FromArgb(251, 146, 60)
        Me.av3.RingThickness = 2
        Me.av3.Size = New System.Drawing.Size(40, 40)
        Me.av3.TabIndex = 0
        Me.av3.Text = "MC"
        '
        'nm3
        '
        Me.nm3.AutoSize = False
        Me.nm3.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm3.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.nm3.Location = New System.Drawing.Point(64, 8)
        Me.nm3.Name = "nm3"
        Me.nm3.Size = New System.Drawing.Size(230, 22)
        Me.nm3.TabIndex = 1
        Me.nm3.Text = "MAC-DESIGN-04"
        Me.nm3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sb3
        '
        Me.sb3.AutoSize = False
        Me.sb3.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.sb3.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.sb3.Location = New System.Drawing.Point(64, 30)
        Me.sb3.Name = "sb3"
        Me.sb3.Size = New System.Drawing.Size(230, 20)
        Me.sb3.TabIndex = 2
        Me.sb3.Text = "Sara N.  -  192.168.2.77"
        Me.sb3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pl3
        '
        Me.pl3.AutoSize = False
        Me.pl3.BackGradientColor = System.Drawing.Color.FromArgb(16, 47, 45)
        Me.pl3.BorderRadius = 11
        Me.pl3.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pl3.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.pl3.Location = New System.Drawing.Point(288, 18)
        Me.pl3.Name = "pl3"
        Me.pl3.Size = New System.Drawing.Size(70, 22)
        Me.pl3.TabIndex = 3
        Me.pl3.Text = "Online"
        Me.pl3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cpu3
        '
        Me.cpu3.BorderRadius = 7
        Me.cpu3.ColorByValue = True
        Me.cpu3.Location = New System.Drawing.Point(388, 22)
        Me.cpu3.Name = "cpu3"
        Me.cpu3.Size = New System.Drawing.Size(120, 14)
        Me.cpu3.TabIndex = 4
        Me.cpu3.TrackColor = System.Drawing.Color.FromArgb(30, 42, 70)
        Me.cpu3.Value = 55.0!
        '
        'cl3
        '
        Me.cl3.AutoSize = False
        Me.cl3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cl3.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.cl3.Location = New System.Drawing.Point(514, 17)
        Me.cl3.Name = "cl3"
        Me.cl3.Size = New System.Drawing.Size(46, 24)
        Me.cl3.TabIndex = 5
        Me.cl3.Text = "55%"
        Me.cl3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rm3
        '
        Me.rm3.AutoSize = False
        Me.rm3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rm3.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.rm3.Location = New System.Drawing.Point(566, 17)
        Me.rm3.Name = "rm3"
        Me.rm3.Size = New System.Drawing.Size(72, 24)
        Me.rm3.TabIndex = 6
        Me.rm3.Text = "9.8 GB"
        Me.rm3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pg3
        '
        Me.pg3.AutoSize = False
        Me.pg3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.pg3.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.pg3.Location = New System.Drawing.Point(642, 17)
        Me.pg3.Name = "pg3"
        Me.pg3.Size = New System.Drawing.Size(70, 24)
        Me.pg3.TabIndex = 7
        Me.pg3.Text = "18 ms"
        Me.pg3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'os3
        '
        Me.os3.AutoSize = False
        Me.os3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.os3.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.os3.Location = New System.Drawing.Point(718, 17)
        Me.os3.Name = "os3"
        Me.os3.Size = New System.Drawing.Size(130, 24)
        Me.os3.TabIndex = 8
        Me.os3.Text = "macOS 14"
        Me.os3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hov3
        '
        Me.hov3.ColorHover = System.Drawing.Color.FromArgb(0, 200, 255)
        Me.hov3.ColorNone = System.Drawing.Color.FromArgb(90, 106, 150)
        Me.hov3.CornerRadius = 10
        Me.hov3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hov3.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.hov3.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hov3.Location = New System.Drawing.Point(852, 13)
        Me.hov3.Name = "hov3"
        Me.hov3.Size = New System.Drawing.Size(96, 32)
        Me.hov3.TabIndex = 9
        Me.hov3.Text = "Manage"
        Me.hov3.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'mr4
        '
        Me.mr4.Controls.Add(Me.av4)
        Me.mr4.Controls.Add(Me.nm4)
        Me.mr4.Controls.Add(Me.sb4)
        Me.mr4.Controls.Add(Me.pl4)
        Me.mr4.Controls.Add(Me.cpu4)
        Me.mr4.Controls.Add(Me.cl4)
        Me.mr4.Controls.Add(Me.rm4)
        Me.mr4.Controls.Add(Me.pg4)
        Me.mr4.Controls.Add(Me.os4)
        Me.mr4.Controls.Add(Me.hov4)
        Me.mr4.BorderRadius = 14
        Me.mr4.BorderThickness = 0
        Me.mr4.FillColor = System.Drawing.Color.FromArgb(15, 22, 38)
        Me.mr4.HoverFillColor = System.Drawing.Color.FromArgb(22, 32, 56)
        Me.mr4.Location = New System.Drawing.Point(12, 346)
        Me.mr4.Name = "mr4"
        Me.mr4.Size = New System.Drawing.Size(960, 58)
        Me.mr4.TabIndex = 17
        '
        'av4
        '
        Me.av4.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.av4.ForeColor = System.Drawing.Color.White
        Me.av4.Location = New System.Drawing.Point(12, 9)
        Me.av4.Name = "av4"
        Me.av4.PlaceholderColor = System.Drawing.Color.FromArgb(28, 38, 62)
        Me.av4.RingColor = System.Drawing.Color.FromArgb(251, 146, 60)
        Me.av4.RingColor2 = System.Drawing.Color.FromArgb(244, 63, 94)
        Me.av4.RingThickness = 2
        Me.av4.Size = New System.Drawing.Size(40, 40)
        Me.av4.TabIndex = 0
        Me.av4.Text = "SV"
        '
        'nm4
        '
        Me.nm4.AutoSize = False
        Me.nm4.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm4.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.nm4.Location = New System.Drawing.Point(64, 8)
        Me.nm4.Name = "nm4"
        Me.nm4.Size = New System.Drawing.Size(230, 22)
        Me.nm4.TabIndex = 1
        Me.nm4.Text = "SRV-WEB-01"
        Me.nm4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sb4
        '
        Me.sb4.AutoSize = False
        Me.sb4.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.sb4.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.sb4.Location = New System.Drawing.Point(64, 30)
        Me.sb4.Name = "sb4"
        Me.sb4.Size = New System.Drawing.Size(230, 20)
        Me.sb4.TabIndex = 2
        Me.sb4.Text = "Production  -  10.0.4.10"
        Me.sb4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pl4
        '
        Me.pl4.AutoSize = False
        Me.pl4.BackGradientColor = System.Drawing.Color.FromArgb(49, 43, 26)
        Me.pl4.BorderRadius = 11
        Me.pl4.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pl4.ForeColor = System.Drawing.Color.FromArgb(251, 191, 36)
        Me.pl4.Location = New System.Drawing.Point(288, 18)
        Me.pl4.Name = "pl4"
        Me.pl4.Size = New System.Drawing.Size(70, 22)
        Me.pl4.TabIndex = 3
        Me.pl4.Text = "Warning"
        Me.pl4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cpu4
        '
        Me.cpu4.BorderRadius = 7
        Me.cpu4.ColorByValue = True
        Me.cpu4.Location = New System.Drawing.Point(388, 22)
        Me.cpu4.Name = "cpu4"
        Me.cpu4.Size = New System.Drawing.Size(120, 14)
        Me.cpu4.TabIndex = 4
        Me.cpu4.TrackColor = System.Drawing.Color.FromArgb(30, 42, 70)
        Me.cpu4.Value = 74.0!
        '
        'cl4
        '
        Me.cl4.AutoSize = False
        Me.cl4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cl4.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.cl4.Location = New System.Drawing.Point(514, 17)
        Me.cl4.Name = "cl4"
        Me.cl4.Size = New System.Drawing.Size(46, 24)
        Me.cl4.TabIndex = 5
        Me.cl4.Text = "74%"
        Me.cl4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rm4
        '
        Me.rm4.AutoSize = False
        Me.rm4.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rm4.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.rm4.Location = New System.Drawing.Point(566, 17)
        Me.rm4.Name = "rm4"
        Me.rm4.Size = New System.Drawing.Size(72, 24)
        Me.rm4.TabIndex = 6
        Me.rm4.Text = "14.2 GB"
        Me.rm4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pg4
        '
        Me.pg4.AutoSize = False
        Me.pg4.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.pg4.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.pg4.Location = New System.Drawing.Point(642, 17)
        Me.pg4.Name = "pg4"
        Me.pg4.Size = New System.Drawing.Size(70, 24)
        Me.pg4.TabIndex = 7
        Me.pg4.Text = "4 ms"
        Me.pg4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'os4
        '
        Me.os4.AutoSize = False
        Me.os4.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.os4.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.os4.Location = New System.Drawing.Point(718, 17)
        Me.os4.Name = "os4"
        Me.os4.Size = New System.Drawing.Size(130, 24)
        Me.os4.TabIndex = 8
        Me.os4.Text = "Debian 12"
        Me.os4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hov4
        '
        Me.hov4.ColorHover = System.Drawing.Color.FromArgb(0, 200, 255)
        Me.hov4.ColorNone = System.Drawing.Color.FromArgb(90, 106, 150)
        Me.hov4.CornerRadius = 10
        Me.hov4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hov4.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.hov4.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hov4.Location = New System.Drawing.Point(852, 13)
        Me.hov4.Name = "hov4"
        Me.hov4.Size = New System.Drawing.Size(96, 32)
        Me.hov4.TabIndex = 9
        Me.hov4.Text = "Manage"
        Me.hov4.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'mr5
        '
        Me.mr5.Controls.Add(Me.av5)
        Me.mr5.Controls.Add(Me.nm5)
        Me.mr5.Controls.Add(Me.sb5)
        Me.mr5.Controls.Add(Me.pl5)
        Me.mr5.Controls.Add(Me.cpu5)
        Me.mr5.Controls.Add(Me.cl5)
        Me.mr5.Controls.Add(Me.rm5)
        Me.mr5.Controls.Add(Me.pg5)
        Me.mr5.Controls.Add(Me.os5)
        Me.mr5.Controls.Add(Me.hov5)
        Me.mr5.BorderRadius = 14
        Me.mr5.BorderThickness = 0
        Me.mr5.FillColor = System.Drawing.Color.FromArgb(15, 22, 38)
        Me.mr5.HoverFillColor = System.Drawing.Color.FromArgb(22, 32, 56)
        Me.mr5.Location = New System.Drawing.Point(12, 410)
        Me.mr5.Name = "mr5"
        Me.mr5.Size = New System.Drawing.Size(960, 58)
        Me.mr5.TabIndex = 18
        '
        'av5
        '
        Me.av5.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.av5.ForeColor = System.Drawing.Color.White
        Me.av5.Location = New System.Drawing.Point(12, 9)
        Me.av5.Name = "av5"
        Me.av5.PlaceholderColor = System.Drawing.Color.FromArgb(28, 38, 62)
        Me.av5.RingColor = System.Drawing.Color.FromArgb(90, 100, 130)
        Me.av5.RingColor2 = System.Drawing.Color.FromArgb(90, 100, 130)
        Me.av5.RingThickness = 2
        Me.av5.Size = New System.Drawing.Size(40, 40)
        Me.av5.TabIndex = 0
        Me.av5.Text = "WN"
        '
        'nm5
        '
        Me.nm5.AutoSize = False
        Me.nm5.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm5.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.nm5.Location = New System.Drawing.Point(64, 8)
        Me.nm5.Name = "nm5"
        Me.nm5.Size = New System.Drawing.Size(230, 22)
        Me.nm5.TabIndex = 1
        Me.nm5.Text = "DESK-CAIRO-02"
        Me.nm5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sb5
        '
        Me.sb5.AutoSize = False
        Me.sb5.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.sb5.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.sb5.Location = New System.Drawing.Point(64, 30)
        Me.sb5.Name = "sb5"
        Me.sb5.Size = New System.Drawing.Size(230, 20)
        Me.sb5.TabIndex = 2
        Me.sb5.Text = "Youssef F.  -  172.16.3.9"
        Me.sb5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pl5
        '
        Me.pl5.AutoSize = False
        Me.pl5.BackGradientColor = System.Drawing.Color.FromArgb(26, 32, 46)
        Me.pl5.BorderRadius = 11
        Me.pl5.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pl5.ForeColor = System.Drawing.Color.FromArgb(110, 124, 158)
        Me.pl5.Location = New System.Drawing.Point(288, 18)
        Me.pl5.Name = "pl5"
        Me.pl5.Size = New System.Drawing.Size(70, 22)
        Me.pl5.TabIndex = 3
        Me.pl5.Text = "Offline"
        Me.pl5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cpu5
        '
        Me.cpu5.BorderRadius = 7
        Me.cpu5.ColorByValue = True
        Me.cpu5.Location = New System.Drawing.Point(388, 22)
        Me.cpu5.Name = "cpu5"
        Me.cpu5.Size = New System.Drawing.Size(120, 14)
        Me.cpu5.TabIndex = 4
        Me.cpu5.TrackColor = System.Drawing.Color.FromArgb(30, 42, 70)
        Me.cpu5.Value = 0.0!
        '
        'cl5
        '
        Me.cl5.AutoSize = False
        Me.cl5.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cl5.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.cl5.Location = New System.Drawing.Point(514, 17)
        Me.cl5.Name = "cl5"
        Me.cl5.Size = New System.Drawing.Size(46, 24)
        Me.cl5.TabIndex = 5
        Me.cl5.Text = "-"
        Me.cl5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rm5
        '
        Me.rm5.AutoSize = False
        Me.rm5.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rm5.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.rm5.Location = New System.Drawing.Point(566, 17)
        Me.rm5.Name = "rm5"
        Me.rm5.Size = New System.Drawing.Size(72, 24)
        Me.rm5.TabIndex = 6
        Me.rm5.Text = "-"
        Me.rm5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pg5
        '
        Me.pg5.AutoSize = False
        Me.pg5.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.pg5.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.pg5.Location = New System.Drawing.Point(642, 17)
        Me.pg5.Name = "pg5"
        Me.pg5.Size = New System.Drawing.Size(70, 24)
        Me.pg5.TabIndex = 7
        Me.pg5.Text = "-"
        Me.pg5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'os5
        '
        Me.os5.AutoSize = False
        Me.os5.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.os5.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.os5.Location = New System.Drawing.Point(718, 17)
        Me.os5.Name = "os5"
        Me.os5.Size = New System.Drawing.Size(130, 24)
        Me.os5.TabIndex = 8
        Me.os5.Text = "Windows 11"
        Me.os5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hov5
        '
        Me.hov5.ColorHover = System.Drawing.Color.FromArgb(0, 200, 255)
        Me.hov5.ColorNone = System.Drawing.Color.FromArgb(90, 106, 150)
        Me.hov5.CornerRadius = 10
        Me.hov5.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hov5.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.hov5.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hov5.Location = New System.Drawing.Point(852, 13)
        Me.hov5.Name = "hov5"
        Me.hov5.Size = New System.Drawing.Size(96, 32)
        Me.hov5.TabIndex = 9
        Me.hov5.Text = "Manage"
        Me.hov5.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'mr6
        '
        Me.mr6.Controls.Add(Me.av6)
        Me.mr6.Controls.Add(Me.nm6)
        Me.mr6.Controls.Add(Me.sb6)
        Me.mr6.Controls.Add(Me.pl6)
        Me.mr6.Controls.Add(Me.cpu6)
        Me.mr6.Controls.Add(Me.cl6)
        Me.mr6.Controls.Add(Me.rm6)
        Me.mr6.Controls.Add(Me.pg6)
        Me.mr6.Controls.Add(Me.os6)
        Me.mr6.Controls.Add(Me.hov6)
        Me.mr6.BorderRadius = 14
        Me.mr6.BorderThickness = 0
        Me.mr6.FillColor = System.Drawing.Color.FromArgb(15, 22, 38)
        Me.mr6.HoverFillColor = System.Drawing.Color.FromArgb(22, 32, 56)
        Me.mr6.Location = New System.Drawing.Point(12, 474)
        Me.mr6.Name = "mr6"
        Me.mr6.Size = New System.Drawing.Size(960, 58)
        Me.mr6.TabIndex = 19
        '
        'av6
        '
        Me.av6.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.av6.ForeColor = System.Drawing.Color.White
        Me.av6.Location = New System.Drawing.Point(12, 9)
        Me.av6.Name = "av6"
        Me.av6.PlaceholderColor = System.Drawing.Color.FromArgb(28, 38, 62)
        Me.av6.RingColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.av6.RingColor2 = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.av6.RingThickness = 2
        Me.av6.Size = New System.Drawing.Size(40, 40)
        Me.av6.TabIndex = 0
        Me.av6.Text = "LX"
        '
        'nm6
        '
        Me.nm6.AutoSize = False
        Me.nm6.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm6.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.nm6.Location = New System.Drawing.Point(64, 8)
        Me.nm6.Name = "nm6"
        Me.nm6.Size = New System.Drawing.Size(230, 22)
        Me.nm6.TabIndex = 1
        Me.nm6.Text = "DEV-BUILD-03"
        Me.nm6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sb6
        '
        Me.sb6.AutoSize = False
        Me.sb6.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.sb6.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.sb6.Location = New System.Drawing.Point(64, 30)
        Me.sb6.Name = "sb6"
        Me.sb6.Size = New System.Drawing.Size(230, 20)
        Me.sb6.TabIndex = 2
        Me.sb6.Text = "CI runner  -  10.0.8.31"
        Me.sb6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pl6
        '
        Me.pl6.AutoSize = False
        Me.pl6.BackGradientColor = System.Drawing.Color.FromArgb(16, 47, 45)
        Me.pl6.BorderRadius = 11
        Me.pl6.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pl6.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.pl6.Location = New System.Drawing.Point(288, 18)
        Me.pl6.Name = "pl6"
        Me.pl6.Size = New System.Drawing.Size(70, 22)
        Me.pl6.TabIndex = 3
        Me.pl6.Text = "Online"
        Me.pl6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cpu6
        '
        Me.cpu6.BorderRadius = 7
        Me.cpu6.ColorByValue = True
        Me.cpu6.Location = New System.Drawing.Point(388, 22)
        Me.cpu6.Name = "cpu6"
        Me.cpu6.Size = New System.Drawing.Size(120, 14)
        Me.cpu6.TabIndex = 4
        Me.cpu6.TrackColor = System.Drawing.Color.FromArgb(30, 42, 70)
        Me.cpu6.Value = 63.0!
        '
        'cl6
        '
        Me.cl6.AutoSize = False
        Me.cl6.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cl6.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.cl6.Location = New System.Drawing.Point(514, 17)
        Me.cl6.Name = "cl6"
        Me.cl6.Size = New System.Drawing.Size(46, 24)
        Me.cl6.TabIndex = 5
        Me.cl6.Text = "63%"
        Me.cl6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rm6
        '
        Me.rm6.AutoSize = False
        Me.rm6.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rm6.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.rm6.Location = New System.Drawing.Point(566, 17)
        Me.rm6.Name = "rm6"
        Me.rm6.Size = New System.Drawing.Size(72, 24)
        Me.rm6.TabIndex = 6
        Me.rm6.Text = "11.6 GB"
        Me.rm6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pg6
        '
        Me.pg6.AutoSize = False
        Me.pg6.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.pg6.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.pg6.Location = New System.Drawing.Point(642, 17)
        Me.pg6.Name = "pg6"
        Me.pg6.Size = New System.Drawing.Size(70, 24)
        Me.pg6.TabIndex = 7
        Me.pg6.Text = "6 ms"
        Me.pg6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'os6
        '
        Me.os6.AutoSize = False
        Me.os6.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.os6.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.os6.Location = New System.Drawing.Point(718, 17)
        Me.os6.Name = "os6"
        Me.os6.Size = New System.Drawing.Size(130, 24)
        Me.os6.TabIndex = 8
        Me.os6.Text = "Fedora 39"
        Me.os6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hov6
        '
        Me.hov6.ColorHover = System.Drawing.Color.FromArgb(0, 200, 255)
        Me.hov6.ColorNone = System.Drawing.Color.FromArgb(90, 106, 150)
        Me.hov6.CornerRadius = 10
        Me.hov6.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hov6.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.hov6.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hov6.Location = New System.Drawing.Point(852, 13)
        Me.hov6.Name = "hov6"
        Me.hov6.Size = New System.Drawing.Size(96, 32)
        Me.hov6.TabIndex = 9
        Me.hov6.Text = "Manage"
        Me.hov6.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'mr7
        '
        Me.mr7.Controls.Add(Me.av7)
        Me.mr7.Controls.Add(Me.nm7)
        Me.mr7.Controls.Add(Me.sb7)
        Me.mr7.Controls.Add(Me.pl7)
        Me.mr7.Controls.Add(Me.cpu7)
        Me.mr7.Controls.Add(Me.cl7)
        Me.mr7.Controls.Add(Me.rm7)
        Me.mr7.Controls.Add(Me.pg7)
        Me.mr7.Controls.Add(Me.os7)
        Me.mr7.Controls.Add(Me.hov7)
        Me.mr7.BorderRadius = 14
        Me.mr7.BorderThickness = 0
        Me.mr7.FillColor = System.Drawing.Color.FromArgb(15, 22, 38)
        Me.mr7.HoverFillColor = System.Drawing.Color.FromArgb(22, 32, 56)
        Me.mr7.Location = New System.Drawing.Point(12, 538)
        Me.mr7.Name = "mr7"
        Me.mr7.Size = New System.Drawing.Size(960, 58)
        Me.mr7.TabIndex = 20
        '
        'av7
        '
        Me.av7.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.av7.ForeColor = System.Drawing.Color.White
        Me.av7.Location = New System.Drawing.Point(12, 9)
        Me.av7.Name = "av7"
        Me.av7.PlaceholderColor = System.Drawing.Color.FromArgb(28, 38, 62)
        Me.av7.RingColor = System.Drawing.Color.FromArgb(168, 85, 247)
        Me.av7.RingColor2 = System.Drawing.Color.FromArgb(80, 120, 255)
        Me.av7.RingThickness = 2
        Me.av7.Size = New System.Drawing.Size(40, 40)
        Me.av7.TabIndex = 0
        Me.av7.Text = "WN"
        '
        'nm7
        '
        Me.nm7.AutoSize = False
        Me.nm7.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nm7.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.nm7.Location = New System.Drawing.Point(64, 8)
        Me.nm7.Name = "nm7"
        Me.nm7.Size = New System.Drawing.Size(230, 22)
        Me.nm7.TabIndex = 1
        Me.nm7.Text = "DESK-RIYADH-11"
        Me.nm7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sb7
        '
        Me.sb7.AutoSize = False
        Me.sb7.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.sb7.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.sb7.Location = New System.Drawing.Point(64, 30)
        Me.sb7.Name = "sb7"
        Me.sb7.Size = New System.Drawing.Size(230, 20)
        Me.sb7.TabIndex = 2
        Me.sb7.Text = "Rana M.  -  192.168.9.40"
        Me.sb7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pl7
        '
        Me.pl7.AutoSize = False
        Me.pl7.BackGradientColor = System.Drawing.Color.FromArgb(16, 47, 45)
        Me.pl7.BorderRadius = 11
        Me.pl7.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pl7.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.pl7.Location = New System.Drawing.Point(288, 18)
        Me.pl7.Name = "pl7"
        Me.pl7.Size = New System.Drawing.Size(70, 22)
        Me.pl7.TabIndex = 3
        Me.pl7.Text = "Online"
        Me.pl7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cpu7
        '
        Me.cpu7.BorderRadius = 7
        Me.cpu7.ColorByValue = True
        Me.cpu7.Location = New System.Drawing.Point(388, 22)
        Me.cpu7.Name = "cpu7"
        Me.cpu7.Size = New System.Drawing.Size(120, 14)
        Me.cpu7.TabIndex = 4
        Me.cpu7.TrackColor = System.Drawing.Color.FromArgb(30, 42, 70)
        Me.cpu7.Value = 29.0!
        '
        'cl7
        '
        Me.cl7.AutoSize = False
        Me.cl7.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cl7.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.cl7.Location = New System.Drawing.Point(514, 17)
        Me.cl7.Name = "cl7"
        Me.cl7.Size = New System.Drawing.Size(46, 24)
        Me.cl7.TabIndex = 5
        Me.cl7.Text = "29%"
        Me.cl7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rm7
        '
        Me.rm7.AutoSize = False
        Me.rm7.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rm7.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.rm7.Location = New System.Drawing.Point(566, 17)
        Me.rm7.Name = "rm7"
        Me.rm7.Size = New System.Drawing.Size(72, 24)
        Me.rm7.TabIndex = 6
        Me.rm7.Text = "5.5 GB"
        Me.rm7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pg7
        '
        Me.pg7.AutoSize = False
        Me.pg7.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.pg7.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.pg7.Location = New System.Drawing.Point(642, 17)
        Me.pg7.Name = "pg7"
        Me.pg7.Size = New System.Drawing.Size(70, 24)
        Me.pg7.TabIndex = 7
        Me.pg7.Text = "61 ms"
        Me.pg7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'os7
        '
        Me.os7.AutoSize = False
        Me.os7.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.os7.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.os7.Location = New System.Drawing.Point(718, 17)
        Me.os7.Name = "os7"
        Me.os7.Size = New System.Drawing.Size(130, 24)
        Me.os7.TabIndex = 8
        Me.os7.Text = "Windows 11"
        Me.os7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hov7
        '
        Me.hov7.ColorHover = System.Drawing.Color.FromArgb(0, 200, 255)
        Me.hov7.ColorNone = System.Drawing.Color.FromArgb(90, 106, 150)
        Me.hov7.CornerRadius = 10
        Me.hov7.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hov7.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.hov7.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hov7.Location = New System.Drawing.Point(852, 13)
        Me.hov7.Name = "hov7"
        Me.hov7.Size = New System.Drawing.Size(96, 32)
        Me.hov7.TabIndex = 9
        Me.hov7.Text = "Manage"
        Me.hov7.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'lblPage
        '
        Me.lblPage.AutoSize = False
        Me.lblPage.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPage.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.lblPage.Location = New System.Drawing.Point(22, 596)
        Me.lblPage.Name = "lblPage"
        Me.lblPage.Size = New System.Drawing.Size(300, 20)
        Me.lblPage.TabIndex = 21
        Me.lblPage.Text = "Showing 8 of 150 machines"
        Me.lblPage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pbSync
        '
        Me.pbSync.BarColor = System.Drawing.Color.FromArgb(0, 200, 255)
        Me.pbSync.BarGradientColor = System.Drawing.Color.FromArgb(80, 120, 255)
        Me.pbSync.BorderRadius = 5
        Me.pbSync.Location = New System.Drawing.Point(700, 601)
        Me.pbSync.Name = "pbSync"
        Me.pbSync.Shimmer = True
        Me.pbSync.Size = New System.Drawing.Size(150, 10)
        Me.pbSync.TabIndex = 22
        Me.pbSync.TrackColor = System.Drawing.Color.FromArgb(30, 42, 70)
        Me.pbSync.Value = 100.0!
        '
        'lblSync
        '
        Me.lblSync.AutoSize = False
        Me.lblSync.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSync.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.lblSync.Location = New System.Drawing.Point(858, 596)
        Me.lblSync.Name = "lblSync"
        Me.lblSync.Size = New System.Drawing.Size(110, 20)
        Me.lblSync.TabIndex = 23
        Me.lblSync.Text = "Live sync"
        Me.lblSync.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'cardSel
        '
        Me.cardSel.Controls.Add(Me.lblSelT)
        Me.cardSel.Controls.Add(Me.plSel)
        Me.cardSel.Controls.Add(Me.avSel)
        Me.cardSel.Controls.Add(Me.lblSelN)
        Me.cardSel.Controls.Add(Me.lblSelI)
        Me.cardSel.Controls.Add(Me.lblSelU)
        Me.cardSel.Controls.Add(Me.rgCpu)
        Me.cardSel.Controls.Add(Me.rgRam)
        Me.cardSel.Controls.Add(Me.rgDisk)
        Me.cardSel.Controls.Add(Me.act0)
        Me.cardSel.Controls.Add(Me.act1)
        Me.cardSel.Controls.Add(Me.act2)
        Me.cardSel.Controls.Add(Me.act3)
        Me.cardSel.BorderColor = System.Drawing.Color.FromArgb(36, 50, 82)
        Me.cardSel.BorderRadius = 16
        Me.cardSel.BorderThickness = 1
        Me.cardSel.FillColor = System.Drawing.Color.FromArgb(15, 22, 38)
        Me.cardSel.Location = New System.Drawing.Point(1016, 12)
        Me.cardSel.Name = "cardSel"
        Me.cardSel.Size = New System.Drawing.Size(368, 336)
        Me.cardSel.TabIndex = 5
        '
        'lblSelT
        '
        Me.lblSelT.AutoSize = False
        Me.lblSelT.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblSelT.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.lblSelT.Location = New System.Drawing.Point(22, 12)
        Me.lblSelT.Name = "lblSelT"
        Me.lblSelT.Size = New System.Drawing.Size(250, 24)
        Me.lblSelT.TabIndex = 0
        Me.lblSelT.Text = "Selected machine"
        Me.lblSelT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'plSel
        '
        Me.plSel.AutoSize = False
        Me.plSel.BackGradientColor = System.Drawing.Color.FromArgb(49, 30, 38)
        Me.plSel.BorderRadius = 11
        Me.plSel.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.plSel.ForeColor = System.Drawing.Color.FromArgb(248, 113, 113)
        Me.plSel.Location = New System.Drawing.Point(270, 14)
        Me.plSel.Name = "plSel"
        Me.plSel.Size = New System.Drawing.Size(76, 22)
        Me.plSel.TabIndex = 1
        Me.plSel.Text = "Alert"
        Me.plSel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'avSel
        '
        Me.avSel.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.avSel.ForeColor = System.Drawing.Color.White
        Me.avSel.Location = New System.Drawing.Point(22, 50)
        Me.avSel.Name = "avSel"
        Me.avSel.PlaceholderColor = System.Drawing.Color.FromArgb(28, 38, 62)
        Me.avSel.RingColor = System.Drawing.Color.FromArgb(244, 63, 94)
        Me.avSel.RingColor2 = System.Drawing.Color.FromArgb(251, 113, 133)
        Me.avSel.RingThickness = 2
        Me.avSel.Size = New System.Drawing.Size(64, 64)
        Me.avSel.TabIndex = 2
        Me.avSel.Text = "SV"
        '
        'lblSelN
        '
        Me.lblSelN.AutoSize = False
        Me.lblSelN.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblSelN.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.lblSelN.Location = New System.Drawing.Point(98, 52)
        Me.lblSelN.Name = "lblSelN"
        Me.lblSelN.Size = New System.Drawing.Size(250, 26)
        Me.lblSelN.TabIndex = 3
        Me.lblSelN.Text = "SRV-DB-02"
        Me.lblSelN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblSelI
        '
        Me.lblSelI.AutoSize = False
        Me.lblSelI.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSelI.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.lblSelI.Location = New System.Drawing.Point(98, 80)
        Me.lblSelI.Name = "lblSelI"
        Me.lblSelI.Size = New System.Drawing.Size(250, 20)
        Me.lblSelI.TabIndex = 4
        Me.lblSelI.Text = "10.0.4.12  -  Ubuntu 22.04"
        Me.lblSelI.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblSelU
        '
        Me.lblSelU.AutoSize = False
        Me.lblSelU.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSelU.ForeColor = System.Drawing.Color.FromArgb(128, 146, 180)
        Me.lblSelU.Location = New System.Drawing.Point(98, 100)
        Me.lblSelU.Name = "lblSelU"
        Me.lblSelU.Size = New System.Drawing.Size(250, 20)
        Me.lblSelU.TabIndex = 5
        Me.lblSelU.Text = "Uptime 41 days 6 h"
        Me.lblSelU.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rgCpu
        '
        Me.rgCpu.BarColor = System.Drawing.Color.FromArgb(248, 113, 113)
        Me.rgCpu.BarGradientColor = System.Drawing.Color.FromArgb(251, 146, 60)
        Me.rgCpu.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.rgCpu.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.rgCpu.Location = New System.Drawing.Point(22, 138)
        Me.rgCpu.Name = "rgCpu"
        Me.rgCpu.ShowText = True
        Me.rgCpu.Size = New System.Drawing.Size(84, 84)
        Me.rgCpu.SubText = "CPU"
        Me.rgCpu.TabIndex = 6
        Me.rgCpu.Thickness = 6
        Me.rgCpu.TrackColor = System.Drawing.Color.FromArgb(30, 42, 70)
        Me.rgCpu.Value = 92
        '
        'rgRam
        '
        Me.rgRam.BarColor = System.Drawing.Color.FromArgb(0, 200, 255)
        Me.rgRam.BarGradientColor = System.Drawing.Color.FromArgb(80, 120, 255)
        Me.rgRam.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.rgRam.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.rgRam.Location = New System.Drawing.Point(142, 138)
        Me.rgRam.Name = "rgRam"
        Me.rgRam.ShowText = True
        Me.rgRam.Size = New System.Drawing.Size(84, 84)
        Me.rgRam.SubText = "RAM"
        Me.rgRam.TabIndex = 7
        Me.rgRam.Thickness = 6
        Me.rgRam.TrackColor = System.Drawing.Color.FromArgb(30, 42, 70)
        Me.rgRam.Value = 68
        '
        'rgDisk
        '
        Me.rgDisk.BarColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.rgDisk.BarGradientColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.rgDisk.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.rgDisk.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.rgDisk.Location = New System.Drawing.Point(262, 138)
        Me.rgDisk.Name = "rgDisk"
        Me.rgDisk.ShowText = True
        Me.rgDisk.Size = New System.Drawing.Size(84, 84)
        Me.rgDisk.SubText = "Disk"
        Me.rgDisk.TabIndex = 8
        Me.rgDisk.Thickness = 6
        Me.rgDisk.TrackColor = System.Drawing.Color.FromArgb(30, 42, 70)
        Me.rgDisk.Value = 41
        '
        'act0
        '
        Me.act0.BorderRadius = 11
        Me.act0.FillColor = System.Drawing.Color.FromArgb(0, 200, 255)
        Me.act0.FillColor2 = System.Drawing.Color.FromArgb(80, 120, 255)
        Me.act0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.act0.ForeColor = System.Drawing.Color.White
        Me.act0.HoverColor = System.Drawing.Color.FromArgb(30, 230, 255)
        Me.act0.HoverColor2 = System.Drawing.Color.FromArgb(110, 150, 255)
        Me.act0.Location = New System.Drawing.Point(22, 236)
        Me.act0.Name = "act0"
        Me.act0.PressedColor = System.Drawing.Color.FromArgb(20, 120, 147)
        Me.act0.PressedColor2 = System.Drawing.Color.FromArgb(60, 80, 147)
        Me.act0.Size = New System.Drawing.Size(164, 40)
        Me.act0.TabIndex = 9
        Me.act0.Text = "Restart"
        '
        'act1
        '
        Me.act1.BorderRadius = 11
        Me.act1.FillColor = System.Drawing.Color.FromArgb(60, 76, 120)
        Me.act1.FillColor2 = System.Drawing.Color.FromArgb(44, 56, 92)
        Me.act1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.act1.ForeColor = System.Drawing.Color.White
        Me.act1.HoverColor = System.Drawing.Color.FromArgb(90, 106, 150)
        Me.act1.HoverColor2 = System.Drawing.Color.FromArgb(74, 86, 122)
        Me.act1.Location = New System.Drawing.Point(192, 236)
        Me.act1.Name = "act1"
        Me.act1.PressedColor = System.Drawing.Color.FromArgb(50, 58, 80)
        Me.act1.PressedColor2 = System.Drawing.Color.FromArgb(42, 48, 66)
        Me.act1.Size = New System.Drawing.Size(164, 40)
        Me.act1.TabIndex = 10
        Me.act1.Text = "Lock"
        '
        'act2
        '
        Me.act2.BorderRadius = 11
        Me.act2.FillColor = System.Drawing.Color.FromArgb(60, 76, 120)
        Me.act2.FillColor2 = System.Drawing.Color.FromArgb(44, 56, 92)
        Me.act2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.act2.ForeColor = System.Drawing.Color.White
        Me.act2.HoverColor = System.Drawing.Color.FromArgb(90, 106, 150)
        Me.act2.HoverColor2 = System.Drawing.Color.FromArgb(74, 86, 122)
        Me.act2.Location = New System.Drawing.Point(22, 284)
        Me.act2.Name = "act2"
        Me.act2.PressedColor = System.Drawing.Color.FromArgb(50, 58, 80)
        Me.act2.PressedColor2 = System.Drawing.Color.FromArgb(42, 48, 66)
        Me.act2.Size = New System.Drawing.Size(164, 40)
        Me.act2.TabIndex = 11
        Me.act2.Text = "Message"
        '
        'act3
        '
        Me.act3.BorderRadius = 11
        Me.act3.FillColor = System.Drawing.Color.FromArgb(248, 113, 113)
        Me.act3.FillColor2 = System.Drawing.Color.FromArgb(220, 60, 80)
        Me.act3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.act3.ForeColor = System.Drawing.Color.White
        Me.act3.HoverColor = System.Drawing.Color.FromArgb(255, 143, 143)
        Me.act3.HoverColor2 = System.Drawing.Color.FromArgb(250, 90, 110)
        Me.act3.Location = New System.Drawing.Point(192, 284)
        Me.act3.Name = "act3"
        Me.act3.PressedColor = System.Drawing.Color.FromArgb(144, 76, 76)
        Me.act3.PressedColor2 = System.Drawing.Color.FromArgb(130, 50, 60)
        Me.act3.Size = New System.Drawing.Size(164, 40)
        Me.act3.TabIndex = 12
        Me.act3.Text = "Shutdown"
        '
        'cardTerm
        '
        Me.cardTerm.Controls.Add(Me.lblTermT)
        Me.cardTerm.Controls.Add(Me.plTerm)
        Me.cardTerm.Controls.Add(Me.txtTerm)
        Me.cardTerm.Controls.Add(Me.txtCmd)
        Me.cardTerm.Controls.Add(Me.btnRun)
        Me.cardTerm.BorderColor = System.Drawing.Color.FromArgb(36, 50, 82)
        Me.cardTerm.BorderRadius = 16
        Me.cardTerm.BorderThickness = 1
        Me.cardTerm.FillColor = System.Drawing.Color.FromArgb(15, 22, 38)
        Me.cardTerm.Location = New System.Drawing.Point(1016, 364)
        Me.cardTerm.Name = "cardTerm"
        Me.cardTerm.Size = New System.Drawing.Size(368, 392)
        Me.cardTerm.TabIndex = 6
        '
        'lblTermT
        '
        Me.lblTermT.AutoSize = False
        Me.lblTermT.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblTermT.ForeColor = System.Drawing.Color.FromArgb(232, 240, 252)
        Me.lblTermT.Location = New System.Drawing.Point(22, 12)
        Me.lblTermT.Name = "lblTermT"
        Me.lblTermT.Size = New System.Drawing.Size(250, 24)
        Me.lblTermT.TabIndex = 0
        Me.lblTermT.Text = "Terminal"
        Me.lblTermT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'plTerm
        '
        Me.plTerm.AutoSize = False
        Me.plTerm.BackGradientColor = System.Drawing.Color.FromArgb(16, 47, 45)
        Me.plTerm.BorderRadius = 11
        Me.plTerm.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.plTerm.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.plTerm.Location = New System.Drawing.Point(250, 14)
        Me.plTerm.Name = "plTerm"
        Me.plTerm.Size = New System.Drawing.Size(96, 22)
        Me.plTerm.TabIndex = 1
        Me.plTerm.Text = "Secure"
        Me.plTerm.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtTerm
        '
        Me.txtTerm.BorderColor = System.Drawing.Color.FromArgb(36, 50, 82)
        Me.txtTerm.CornerRadius = 10
        Me.txtTerm.FillColor = System.Drawing.Color.FromArgb(5, 8, 16)
        Me.txtTerm.Font = New System.Drawing.Font("Consolas", 9.5!)
        Me.txtTerm.ForeColor = System.Drawing.Color.FromArgb(120, 235, 190)
        Me.txtTerm.HideSelection = True
        Me.txtTerm.Location = New System.Drawing.Point(16, 46)
        Me.txtTerm.Multiline = True
        Me.txtTerm.Name = "txtTerm"
        Me.txtTerm.Preset = monstermcGuiDll.MTextBoxPreset.Dark
        Me.txtTerm.ReadOnly = True
        Me.txtTerm.SelectAllOnFocus = False
        Me.txtTerm.Size = New System.Drawing.Size(336, 266)
        Me.txtTerm.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtTerm.TabIndex = 2
        Me.txtTerm.Text = "admin@srv-db-02:~$ uptime" & vbCrLf & "14:02:11 up 41 days, load 3.82" & vbCrLf & "admin@srv-db-02:~$ df -h /" & vbCrLf & "/dev/sda1  500G  41G  459G  9%" & vbCrLf & "admin@srv-db-02:~$ systemctl status db" & vbCrLf & "db.service - Active (running)" & vbCrLf & "admin@srv-db-02:~$ _"
        '
        'txtCmd
        '
        Me.txtCmd.CornerRadius = 10
        Me.txtCmd.FillColor = System.Drawing.Color.FromArgb(22, 32, 56)
        Me.txtCmd.FocusGlow = True
        Me.txtCmd.Font = New System.Drawing.Font("Consolas", 10.0!)
        Me.txtCmd.LeftIcon = monstermcGuiDll.MTextIcon.Edit
        Me.txtCmd.Location = New System.Drawing.Point(16, 326)
        Me.txtCmd.Name = "txtCmd"
        Me.txtCmd.PlaceholderText = "Type a command"
        Me.txtCmd.Preset = monstermcGuiDll.MTextBoxPreset.Dark
        Me.txtCmd.Size = New System.Drawing.Size(238, 40)
        Me.txtCmd.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtCmd.TabIndex = 3
        '
        'btnRun
        '
        Me.btnRun.BorderRadius = 10
        Me.btnRun.FillColor = System.Drawing.Color.FromArgb(0, 200, 255)
        Me.btnRun.FillColor2 = System.Drawing.Color.FromArgb(80, 120, 255)
        Me.btnRun.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnRun.ForeColor = System.Drawing.Color.White
        Me.btnRun.HoverColor = System.Drawing.Color.FromArgb(60, 215, 255)
        Me.btnRun.HoverColor2 = System.Drawing.Color.FromArgb(120, 150, 255)
        Me.btnRun.Location = New System.Drawing.Point(262, 326)
        Me.btnRun.Name = "btnRun"
        Me.btnRun.PressedColor = System.Drawing.Color.FromArgb(0, 160, 215)
        Me.btnRun.PressedColor2 = System.Drawing.Color.FromArgb(55, 90, 220)
        Me.btnRun.Size = New System.Drawing.Size(90, 40)
        Me.btnRun.TabIndex = 4
        Me.btnRun.Text = "Run"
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
        'FormRemoteAdminTool
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(8, 12, 22)
        Me.ClientSize = New System.Drawing.Size(1400, 820)
        Me.Controls.Add(Me.bg)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormRemoteAdminTool"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Remote Admin Tool"
        Me.bg.ResumeLayout(False)
        Me.header.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.st0.ResumeLayout(False)
        Me.st1.ResumeLayout(False)
        Me.st2.ResumeLayout(False)
        Me.st3.ResumeLayout(False)
        Me.cardFleet.ResumeLayout(False)
        Me.mr0.ResumeLayout(False)
        Me.mr1.ResumeLayout(False)
        Me.mr2.ResumeLayout(False)
        Me.mr3.ResumeLayout(False)
        Me.mr4.ResumeLayout(False)
        Me.mr5.ResumeLayout(False)
        Me.mr6.ResumeLayout(False)
        Me.mr7.ResumeLayout(False)
        Me.cardSel.ResumeLayout(False)
        Me.cardTerm.ResumeLayout(False)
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
    Friend WithEvents tab4 As monstermcGuiDll.MChip
    Friend WithEvents pillAdmin As monstermcGuiDll.MLabel
    Friend WithEvents ctlBox As monstermcGuiDll.MControlBox
    Friend WithEvents pnlRoot As monstermcGuiDll.MContainer
    Friend WithEvents st0 As monstermcGuiDll.MPanel
    Friend WithEvents stT0 As monstermcGuiDll.MLabel
    Friend WithEvents stV0 As monstermcGuiDll.MLabel
    Friend WithEvents stS0 As monstermcGuiDll.MLabel
    Friend WithEvents stR0 As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents st1 As monstermcGuiDll.MPanel
    Friend WithEvents stT1 As monstermcGuiDll.MLabel
    Friend WithEvents stV1 As monstermcGuiDll.MLabel
    Friend WithEvents stS1 As monstermcGuiDll.MLabel
    Friend WithEvents stR1 As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents st2 As monstermcGuiDll.MPanel
    Friend WithEvents stT2 As monstermcGuiDll.MLabel
    Friend WithEvents stV2 As monstermcGuiDll.MLabel
    Friend WithEvents stS2 As monstermcGuiDll.MLabel
    Friend WithEvents stR2 As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents st3 As monstermcGuiDll.MPanel
    Friend WithEvents stT3 As monstermcGuiDll.MLabel
    Friend WithEvents stV3 As monstermcGuiDll.MLabel
    Friend WithEvents stS3 As monstermcGuiDll.MLabel
    Friend WithEvents stR3 As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents cardFleet As monstermcGuiDll.MPanel
    Friend WithEvents lblFleetT As monstermcGuiDll.MLabel
    Friend WithEvents txtFilter As monstermcGuiDll.MTextBox
    Friend WithEvents chipF0 As monstermcGuiDll.MChip
    Friend WithEvents chipF1 As monstermcGuiDll.MChip
    Friend WithEvents chipF2 As monstermcGuiDll.MChip
    Friend WithEvents chipF3 As monstermcGuiDll.MChip
    Friend WithEvents sepFleet As monstermcGuiDll.MHSeparator
    Friend WithEvents hd0 As monstermcGuiDll.MLabel
    Friend WithEvents hd1 As monstermcGuiDll.MLabel
    Friend WithEvents hd2 As monstermcGuiDll.MLabel
    Friend WithEvents hd3 As monstermcGuiDll.MLabel
    Friend WithEvents hd4 As monstermcGuiDll.MLabel
    Friend WithEvents hd5 As monstermcGuiDll.MLabel
    Friend WithEvents mr0 As monstermcGuiDll.MPanel
    Friend WithEvents av0 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm0 As monstermcGuiDll.MLabel
    Friend WithEvents sb0 As monstermcGuiDll.MLabel
    Friend WithEvents pl0 As monstermcGuiDll.MLabel
    Friend WithEvents cpu0 As monstermcGuiDll.MProgressBar
    Friend WithEvents cl0 As monstermcGuiDll.MLabel
    Friend WithEvents rm0 As monstermcGuiDll.MLabel
    Friend WithEvents pg0 As monstermcGuiDll.MLabel
    Friend WithEvents os0 As monstermcGuiDll.MLabel
    Friend WithEvents hov0 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents mr1 As monstermcGuiDll.MPanel
    Friend WithEvents av1 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm1 As monstermcGuiDll.MLabel
    Friend WithEvents sb1 As monstermcGuiDll.MLabel
    Friend WithEvents pl1 As monstermcGuiDll.MLabel
    Friend WithEvents cpu1 As monstermcGuiDll.MProgressBar
    Friend WithEvents cl1 As monstermcGuiDll.MLabel
    Friend WithEvents rm1 As monstermcGuiDll.MLabel
    Friend WithEvents pg1 As monstermcGuiDll.MLabel
    Friend WithEvents os1 As monstermcGuiDll.MLabel
    Friend WithEvents hov1 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents mr2 As monstermcGuiDll.MPanel
    Friend WithEvents av2 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm2 As monstermcGuiDll.MLabel
    Friend WithEvents sb2 As monstermcGuiDll.MLabel
    Friend WithEvents pl2 As monstermcGuiDll.MLabel
    Friend WithEvents cpu2 As monstermcGuiDll.MProgressBar
    Friend WithEvents cl2 As monstermcGuiDll.MLabel
    Friend WithEvents rm2 As monstermcGuiDll.MLabel
    Friend WithEvents pg2 As monstermcGuiDll.MLabel
    Friend WithEvents os2 As monstermcGuiDll.MLabel
    Friend WithEvents hov2 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents mr3 As monstermcGuiDll.MPanel
    Friend WithEvents av3 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm3 As monstermcGuiDll.MLabel
    Friend WithEvents sb3 As monstermcGuiDll.MLabel
    Friend WithEvents pl3 As monstermcGuiDll.MLabel
    Friend WithEvents cpu3 As monstermcGuiDll.MProgressBar
    Friend WithEvents cl3 As monstermcGuiDll.MLabel
    Friend WithEvents rm3 As monstermcGuiDll.MLabel
    Friend WithEvents pg3 As monstermcGuiDll.MLabel
    Friend WithEvents os3 As monstermcGuiDll.MLabel
    Friend WithEvents hov3 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents mr4 As monstermcGuiDll.MPanel
    Friend WithEvents av4 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm4 As monstermcGuiDll.MLabel
    Friend WithEvents sb4 As monstermcGuiDll.MLabel
    Friend WithEvents pl4 As monstermcGuiDll.MLabel
    Friend WithEvents cpu4 As monstermcGuiDll.MProgressBar
    Friend WithEvents cl4 As monstermcGuiDll.MLabel
    Friend WithEvents rm4 As monstermcGuiDll.MLabel
    Friend WithEvents pg4 As monstermcGuiDll.MLabel
    Friend WithEvents os4 As monstermcGuiDll.MLabel
    Friend WithEvents hov4 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents mr5 As monstermcGuiDll.MPanel
    Friend WithEvents av5 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm5 As monstermcGuiDll.MLabel
    Friend WithEvents sb5 As monstermcGuiDll.MLabel
    Friend WithEvents pl5 As monstermcGuiDll.MLabel
    Friend WithEvents cpu5 As monstermcGuiDll.MProgressBar
    Friend WithEvents cl5 As monstermcGuiDll.MLabel
    Friend WithEvents rm5 As monstermcGuiDll.MLabel
    Friend WithEvents pg5 As monstermcGuiDll.MLabel
    Friend WithEvents os5 As monstermcGuiDll.MLabel
    Friend WithEvents hov5 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents mr6 As monstermcGuiDll.MPanel
    Friend WithEvents av6 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm6 As monstermcGuiDll.MLabel
    Friend WithEvents sb6 As monstermcGuiDll.MLabel
    Friend WithEvents pl6 As monstermcGuiDll.MLabel
    Friend WithEvents cpu6 As monstermcGuiDll.MProgressBar
    Friend WithEvents cl6 As monstermcGuiDll.MLabel
    Friend WithEvents rm6 As monstermcGuiDll.MLabel
    Friend WithEvents pg6 As monstermcGuiDll.MLabel
    Friend WithEvents os6 As monstermcGuiDll.MLabel
    Friend WithEvents hov6 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents mr7 As monstermcGuiDll.MPanel
    Friend WithEvents av7 As monstermcGuiDll.MCircleButton
    Friend WithEvents nm7 As monstermcGuiDll.MLabel
    Friend WithEvents sb7 As monstermcGuiDll.MLabel
    Friend WithEvents pl7 As monstermcGuiDll.MLabel
    Friend WithEvents cpu7 As monstermcGuiDll.MProgressBar
    Friend WithEvents cl7 As monstermcGuiDll.MLabel
    Friend WithEvents rm7 As monstermcGuiDll.MLabel
    Friend WithEvents pg7 As monstermcGuiDll.MLabel
    Friend WithEvents os7 As monstermcGuiDll.MLabel
    Friend WithEvents hov7 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents lblPage As monstermcGuiDll.MLabel
    Friend WithEvents pbSync As monstermcGuiDll.MProgressBar
    Friend WithEvents lblSync As monstermcGuiDll.MLabel
    Friend WithEvents cardSel As monstermcGuiDll.MPanel
    Friend WithEvents lblSelT As monstermcGuiDll.MLabel
    Friend WithEvents plSel As monstermcGuiDll.MLabel
    Friend WithEvents avSel As monstermcGuiDll.MCircleButton
    Friend WithEvents lblSelN As monstermcGuiDll.MLabel
    Friend WithEvents lblSelI As monstermcGuiDll.MLabel
    Friend WithEvents lblSelU As monstermcGuiDll.MLabel
    Friend WithEvents rgCpu As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents rgRam As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents rgDisk As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents act0 As monstermcGuiDll.MGradientButton
    Friend WithEvents act1 As monstermcGuiDll.MGradientButton
    Friend WithEvents act2 As monstermcGuiDll.MGradientButton
    Friend WithEvents act3 As monstermcGuiDll.MGradientButton
    Friend WithEvents cardTerm As monstermcGuiDll.MPanel
    Friend WithEvents lblTermT As monstermcGuiDll.MLabel
    Friend WithEvents plTerm As monstermcGuiDll.MLabel
    Friend WithEvents txtTerm As monstermcGuiDll.MTextBox
    Friend WithEvents txtCmd As monstermcGuiDll.MTextBox
    Friend WithEvents btnRun As monstermcGuiDll.MGradientButton
    Friend WithEvents shadow As monstermcGuiDll.MShadowForm
    Friend WithEvents resizer As monstermcGuiDll.MResizeForm
    Friend WithEvents dragger As monstermcGuiDll.MDragControl
    Friend WithEvents closer As monstermcGuiDll.MCloseForm
End Class