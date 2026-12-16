' monstermcGui Test Desgin Libary - Design 06: "Remote Tool" (dark, frameless, no theme frame)
' Window chrome is built from standalone components: MGradientPanel + MPanel header + MControlBox + MShadowForm + MResizeForm + MDragControl + MCloseForm.
' Add a Form named FormRemoteTool and replace its Designer file with this one.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormRemoteTool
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
        Me.ctlBox = New monstermcGuiDll.MControlBox()
        Me.pnlRoot = New monstermcGuiDll.MContainer()
        Me.cardDev = New monstermcGuiDll.MPanel()
        Me.lblDevT = New monstermcGuiDll.MLabel()
        Me.lblDevN = New monstermcGuiDll.MLabel()
        Me.lblIdCap = New monstermcGuiDll.MLabel()
        Me.lblId = New monstermcGuiDll.MLabel()
        Me.lblPwCap = New monstermcGuiDll.MLabel()
        Me.txtPw = New monstermcGuiDll.MTextBox()
        Me.btnCopy = New monstermcGuiDll.MGradientButton()
        Me.btnNewPw = New monstermcGuiDll.MGradientButton()
        Me.indReady = New monstermcGuiDll.MProgressIndicator()
        Me.lblReady = New monstermcGuiDll.MLabel()
        Me.cardPerm = New monstermcGuiDll.MPanel()
        Me.lblPermT = New monstermcGuiDll.MLabel()
        Me.sepPerm = New monstermcGuiDll.MHSeparator()
        Me.lblPm0 = New monstermcGuiDll.MLabel()
        Me.swPm0 = New monstermcGuiDll.MToggleSwitch()
        Me.lblPm1 = New monstermcGuiDll.MLabel()
        Me.swPm1 = New monstermcGuiDll.MToggleSwitch()
        Me.lblPm2 = New monstermcGuiDll.MLabel()
        Me.swPm2 = New monstermcGuiDll.MToggleSwitch()
        Me.lblPm3 = New monstermcGuiDll.MLabel()
        Me.swPm3 = New monstermcGuiDll.MToggleSwitch()
        Me.lblPm4 = New monstermcGuiDll.MLabel()
        Me.swPm4 = New monstermcGuiDll.MToggleSwitch()
        Me.lblPm5 = New monstermcGuiDll.MLabel()
        Me.swPm5 = New monstermcGuiDll.MToggleSwitch()
        Me.cardConn = New monstermcGuiDll.MPanel()
        Me.lblConT = New monstermcGuiDll.MLabel()
        Me.sepCon = New monstermcGuiDll.MHSeparator()
        Me.txtRemote = New monstermcGuiDll.MTextBox()
        Me.txtRemotePw = New monstermcGuiDll.MTextBox()
        Me.cmbMode = New monstermcGuiDll.MComboBox()
        Me.lblQual = New monstermcGuiDll.MLabel()
        Me.rdoQ0 = New monstermcGuiDll.MRadioButton()
        Me.rdoQ1 = New monstermcGuiDll.MRadioButton()
        Me.rdoQ2 = New monstermcGuiDll.MRadioButton()
        Me.chkRem = New monstermcGuiDll.MCheckBox()
        Me.btnConnect = New monstermcGuiDll.MGradientButton()
        Me.cardRecent = New monstermcGuiDll.MPanel()
        Me.lblRecT = New monstermcGuiDll.MLabel()
        Me.rec0 = New monstermcGuiDll.MPanel()
        Me.avRec0 = New monstermcGuiDll.MCircleButton()
        Me.nmRec0 = New monstermcGuiDll.MLabel()
        Me.idRec0 = New monstermcGuiDll.MLabel()
        Me.hovRec0 = New monstermcGuiDll.MButtonHoverEffect()
        Me.rec1 = New monstermcGuiDll.MPanel()
        Me.avRec1 = New monstermcGuiDll.MCircleButton()
        Me.nmRec1 = New monstermcGuiDll.MLabel()
        Me.idRec1 = New monstermcGuiDll.MLabel()
        Me.hovRec1 = New monstermcGuiDll.MButtonHoverEffect()
        Me.rec2 = New monstermcGuiDll.MPanel()
        Me.avRec2 = New monstermcGuiDll.MCircleButton()
        Me.nmRec2 = New monstermcGuiDll.MLabel()
        Me.idRec2 = New monstermcGuiDll.MLabel()
        Me.hovRec2 = New monstermcGuiDll.MButtonHoverEffect()
        Me.rec3 = New monstermcGuiDll.MPanel()
        Me.avRec3 = New monstermcGuiDll.MCircleButton()
        Me.nmRec3 = New monstermcGuiDll.MLabel()
        Me.idRec3 = New monstermcGuiDll.MLabel()
        Me.hovRec3 = New monstermcGuiDll.MButtonHoverEffect()
        Me.cardScreen = New monstermcGuiDll.MPanel()
        Me.lblScrT = New monstermcGuiDll.MLabel()
        Me.lblScrSt = New monstermcGuiDll.MLabel()
        Me.screen = New monstermcGuiDll.MPanel()
        Me.indScreen = New monstermcGuiDll.MProgressIndicator()
        Me.lblScreen = New monstermcGuiDll.MLabel()
        Me.lblScreen2 = New monstermcGuiDll.MLabel()
        Me.cardTool = New monstermcGuiDll.MPanel()
        Me.lblToolT = New monstermcGuiDll.MLabel()
        Me.tool0 = New monstermcGuiDll.MCircleButton()
        Me.tool1 = New monstermcGuiDll.MCircleButton()
        Me.tool2 = New monstermcGuiDll.MCircleButton()
        Me.tool3 = New monstermcGuiDll.MCircleButton()
        Me.tool4 = New monstermcGuiDll.MCircleButton()
        Me.tool5 = New monstermcGuiDll.MCircleButton()
        Me.cardHealth = New monstermcGuiDll.MPanel()
        Me.lblHeT = New monstermcGuiDll.MLabel()
        Me.gaPing = New monstermcGuiDll.MRadialGauge()
        Me.tmSession = New monstermcGuiDll.MTimerDisplay()
        Me.lblUp = New monstermcGuiDll.MLabel()
        Me.pbUp = New monstermcGuiDll.MProgressBar()
        Me.lblDown = New monstermcGuiDll.MLabel()
        Me.pbDown = New monstermcGuiDll.MProgressBar()
        Me.lblFps = New monstermcGuiDll.MLabel()
        Me.tbFps = New monstermcGuiDll.MTrackBar()
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.bg.SuspendLayout()
        Me.header.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.cardDev.SuspendLayout()
        Me.cardPerm.SuspendLayout()
        Me.cardConn.SuspendLayout()
        Me.cardRecent.SuspendLayout()
        Me.rec0.SuspendLayout()
        Me.rec1.SuspendLayout()
        Me.rec2.SuspendLayout()
        Me.rec3.SuspendLayout()
        Me.cardScreen.SuspendLayout()
        Me.screen.SuspendLayout()
        Me.cardTool.SuspendLayout()
        Me.cardHealth.SuspendLayout()
        Me.SuspendLayout()
        '
        'bg
        '
        Me.bg.Controls.Add(Me.header)
        Me.bg.Controls.Add(Me.pnlRoot)
        Me.bg.BorderRadius = 0
        Me.bg.Dock = System.Windows.Forms.DockStyle.Fill
        Me.bg.EndColor = System.Drawing.Color.FromArgb(30, 18, 34)
        Me.bg.GradientAngle = 135.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Size = New System.Drawing.Size(1180, 760)
        Me.bg.StartColor = System.Drawing.Color.FromArgb(18, 16, 26)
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
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.BorderRadius = 0
        Me.header.BorderThickness = 0
        Me.header.Elevation = 2
        Me.header.FillColor = System.Drawing.Color.FromArgb(22, 20, 32)
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.ShadowSize = 8
        Me.header.ShowShadow = True
        Me.header.Size = New System.Drawing.Size(1180, 56)
        Me.header.TabIndex = 0
        '
        'avBrand
        '
        Me.avBrand.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.avBrand.ForeColor = System.Drawing.Color.White
        Me.avBrand.Location = New System.Drawing.Point(20, 6)
        Me.avBrand.Name = "avBrand"
        Me.avBrand.PlaceholderColor = System.Drawing.Color.FromArgb(42, 38, 60)
        Me.avBrand.RingColor = System.Drawing.Color.FromArgb(255, 138, 0)
        Me.avBrand.RingColor2 = System.Drawing.Color.FromArgb(255, 59, 92)
        Me.avBrand.RingThickness = 2
        Me.avBrand.Size = New System.Drawing.Size(44, 44)
        Me.avBrand.TabIndex = 0
        Me.avBrand.Text = "R"
        '
        'lblBrand
        '
        Me.lblBrand.AutoSize = False
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblBrand.Location = New System.Drawing.Point(76, 10)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Size = New System.Drawing.Size(150, 36)
        Me.lblBrand.TabIndex = 1
        Me.lblBrand.Text = "RemoteX"
        Me.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tab0
        '
        Me.tab0.BorderRadius = 16
        Me.tab0.Checkable = True
        Me.tab0.FillColor = System.Drawing.Color.FromArgb(34, 30, 50)
        Me.tab0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab0.ForeColor = System.Drawing.Color.White
        Me.tab0.HoverColor = System.Drawing.Color.FromArgb(52, 46, 76)
        Me.tab0.Location = New System.Drawing.Point(300, 13)
        Me.tab0.Name = "tab0"
        Me.tab0.PressedColor = System.Drawing.Color.FromArgb(28, 24, 42)
        Me.tab0.Selected = True
        Me.tab0.SelectedFillColor = System.Drawing.Color.FromArgb(255, 138, 0)
        Me.tab0.SelectedTextColor = System.Drawing.Color.White
        Me.tab0.Size = New System.Drawing.Size(100, 32)
        Me.tab0.TabIndex = 2
        Me.tab0.Text = "Remote"
        '
        'tab1
        '
        Me.tab1.BorderRadius = 16
        Me.tab1.Checkable = True
        Me.tab1.FillColor = System.Drawing.Color.FromArgb(34, 30, 50)
        Me.tab1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab1.ForeColor = System.Drawing.Color.White
        Me.tab1.HoverColor = System.Drawing.Color.FromArgb(52, 46, 76)
        Me.tab1.Location = New System.Drawing.Point(408, 13)
        Me.tab1.Name = "tab1"
        Me.tab1.PressedColor = System.Drawing.Color.FromArgb(28, 24, 42)
        Me.tab1.Selected = False
        Me.tab1.SelectedFillColor = System.Drawing.Color.FromArgb(255, 138, 0)
        Me.tab1.SelectedTextColor = System.Drawing.Color.White
        Me.tab1.Size = New System.Drawing.Size(100, 32)
        Me.tab1.TabIndex = 3
        Me.tab1.Text = "Files"
        '
        'tab2
        '
        Me.tab2.BorderRadius = 16
        Me.tab2.Checkable = True
        Me.tab2.FillColor = System.Drawing.Color.FromArgb(34, 30, 50)
        Me.tab2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab2.ForeColor = System.Drawing.Color.White
        Me.tab2.HoverColor = System.Drawing.Color.FromArgb(52, 46, 76)
        Me.tab2.Location = New System.Drawing.Point(516, 13)
        Me.tab2.Name = "tab2"
        Me.tab2.PressedColor = System.Drawing.Color.FromArgb(28, 24, 42)
        Me.tab2.Selected = False
        Me.tab2.SelectedFillColor = System.Drawing.Color.FromArgb(255, 138, 0)
        Me.tab2.SelectedTextColor = System.Drawing.Color.White
        Me.tab2.Size = New System.Drawing.Size(100, 32)
        Me.tab2.TabIndex = 4
        Me.tab2.Text = "Chat"
        '
        'tab3
        '
        Me.tab3.BorderRadius = 16
        Me.tab3.Checkable = True
        Me.tab3.FillColor = System.Drawing.Color.FromArgb(34, 30, 50)
        Me.tab3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab3.ForeColor = System.Drawing.Color.White
        Me.tab3.HoverColor = System.Drawing.Color.FromArgb(52, 46, 76)
        Me.tab3.Location = New System.Drawing.Point(624, 13)
        Me.tab3.Name = "tab3"
        Me.tab3.PressedColor = System.Drawing.Color.FromArgb(28, 24, 42)
        Me.tab3.Selected = False
        Me.tab3.SelectedFillColor = System.Drawing.Color.FromArgb(255, 138, 0)
        Me.tab3.SelectedTextColor = System.Drawing.Color.White
        Me.tab3.Size = New System.Drawing.Size(100, 32)
        Me.tab3.TabIndex = 5
        Me.tab3.Text = "Settings"
        '
        'ctlBox
        '
        Me.ctlBox.BoxStyle = monstermcGuiDll.MControlBoxStyle.Circles
        Me.ctlBox.Location = New System.Drawing.Point(1030, 8)
        Me.ctlBox.Name = "ctlBox"
        Me.ctlBox.ShowMaximize = False
        Me.ctlBox.Size = New System.Drawing.Size(140, 40)
        Me.ctlBox.TabIndex = 6
        '
        'pnlRoot
        '
        Me.pnlRoot.Controls.Add(Me.cardDev)
        Me.pnlRoot.Controls.Add(Me.cardPerm)
        Me.pnlRoot.Controls.Add(Me.cardConn)
        Me.pnlRoot.Controls.Add(Me.cardRecent)
        Me.pnlRoot.Controls.Add(Me.cardScreen)
        Me.pnlRoot.Controls.Add(Me.cardTool)
        Me.pnlRoot.Controls.Add(Me.cardHealth)
        Me.pnlRoot.BorderRadius = 0
        Me.pnlRoot.FillColor = System.Drawing.Color.Transparent
        Me.pnlRoot.Location = New System.Drawing.Point(0, 56)
        Me.pnlRoot.Name = "pnlRoot"
        Me.pnlRoot.Size = New System.Drawing.Size(1180, 704)
        Me.pnlRoot.TabIndex = 1
        '
        'cardDev
        '
        Me.cardDev.Controls.Add(Me.lblDevT)
        Me.cardDev.Controls.Add(Me.lblDevN)
        Me.cardDev.Controls.Add(Me.lblIdCap)
        Me.cardDev.Controls.Add(Me.lblId)
        Me.cardDev.Controls.Add(Me.lblPwCap)
        Me.cardDev.Controls.Add(Me.txtPw)
        Me.cardDev.Controls.Add(Me.btnCopy)
        Me.cardDev.Controls.Add(Me.btnNewPw)
        Me.cardDev.Controls.Add(Me.indReady)
        Me.cardDev.Controls.Add(Me.lblReady)
        Me.cardDev.BorderColor = System.Drawing.Color.FromArgb(58, 52, 80)
        Me.cardDev.BorderRadius = 18
        Me.cardDev.BorderThickness = 1
        Me.cardDev.FillColor = System.Drawing.Color.FromArgb(26, 24, 38)
        Me.cardDev.Location = New System.Drawing.Point(16, 12)
        Me.cardDev.Name = "cardDev"
        Me.cardDev.Size = New System.Drawing.Size(376, 326)
        Me.cardDev.TabIndex = 0
        '
        'lblDevT
        '
        Me.lblDevT.AutoSize = False
        Me.lblDevT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblDevT.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.lblDevT.Location = New System.Drawing.Point(22, 14)
        Me.lblDevT.Name = "lblDevT"
        Me.lblDevT.Size = New System.Drawing.Size(240, 26)
        Me.lblDevT.TabIndex = 0
        Me.lblDevT.Text = "This device"
        Me.lblDevT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblDevN
        '
        Me.lblDevN.AutoSize = False
        Me.lblDevN.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDevN.ForeColor = System.Drawing.Color.FromArgb(150, 146, 172)
        Me.lblDevN.Location = New System.Drawing.Point(22, 40)
        Me.lblDevN.Name = "lblDevN"
        Me.lblDevN.Size = New System.Drawing.Size(250, 20)
        Me.lblDevN.TabIndex = 1
        Me.lblDevN.Text = "Workstation-AMMAN-07  -  Windows 11"
        Me.lblDevN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblIdCap
        '
        Me.lblIdCap.AutoSize = False
        Me.lblIdCap.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblIdCap.ForeColor = System.Drawing.Color.FromArgb(150, 146, 172)
        Me.lblIdCap.Location = New System.Drawing.Point(22, 76)
        Me.lblIdCap.Name = "lblIdCap"
        Me.lblIdCap.Size = New System.Drawing.Size(200, 18)
        Me.lblIdCap.TabIndex = 2
        Me.lblIdCap.Text = "YOUR ID"
        Me.lblIdCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblId
        '
        Me.lblId.AutoSize = False
        Me.lblId.Font = New System.Drawing.Font("Segoe UI", 32.0!, System.Drawing.FontStyle.Bold)
        Me.lblId.ForeColor = System.Drawing.Color.FromArgb(255, 138, 0)
        Me.lblId.Location = New System.Drawing.Point(22, 94)
        Me.lblId.Name = "lblId"
        Me.lblId.Size = New System.Drawing.Size(330, 56)
        Me.lblId.TabIndex = 3
        Me.lblId.Text = "482 913 705"
        Me.lblId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblId.TextGradientColor = System.Drawing.Color.FromArgb(255, 59, 92)
        '
        'lblPwCap
        '
        Me.lblPwCap.AutoSize = False
        Me.lblPwCap.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblPwCap.ForeColor = System.Drawing.Color.FromArgb(150, 146, 172)
        Me.lblPwCap.Location = New System.Drawing.Point(22, 160)
        Me.lblPwCap.Name = "lblPwCap"
        Me.lblPwCap.Size = New System.Drawing.Size(200, 18)
        Me.lblPwCap.TabIndex = 4
        Me.lblPwCap.Text = "ONE-TIME PASSWORD"
        Me.lblPwCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtPw
        '
        Me.txtPw.CornerRadius = 12
        Me.txtPw.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtPw.LeftIcon = monstermcGuiDll.MTextIcon.Key
        Me.txtPw.Location = New System.Drawing.Point(22, 180)
        Me.txtPw.Name = "txtPw"
        Me.txtPw.PlaceholderText = "Password"
        Me.txtPw.Preset = monstermcGuiDll.MTextBoxPreset.Dark
        Me.txtPw.ShowPasswordToggle = True
        Me.txtPw.Size = New System.Drawing.Size(330, 44)
        Me.txtPw.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtPw.TabIndex = 5
        Me.txtPw.Text = "x7Qp-29aD"
        Me.txtPw.UseSystemPasswordChar = True
        '
        'btnCopy
        '
        Me.btnCopy.BorderRadius = 12
        Me.btnCopy.FillColor = System.Drawing.Color.FromArgb(255, 138, 0)
        Me.btnCopy.FillColor2 = System.Drawing.Color.FromArgb(255, 59, 92)
        Me.btnCopy.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnCopy.ForeColor = System.Drawing.Color.White
        Me.btnCopy.HoverColor = System.Drawing.Color.FromArgb(255, 166, 50)
        Me.btnCopy.HoverColor2 = System.Drawing.Color.FromArgb(255, 100, 125)
        Me.btnCopy.Location = New System.Drawing.Point(22, 238)
        Me.btnCopy.Name = "btnCopy"
        Me.btnCopy.PressedColor = System.Drawing.Color.FromArgb(220, 110, 0)
        Me.btnCopy.PressedColor2 = System.Drawing.Color.FromArgb(215, 40, 75)
        Me.btnCopy.Size = New System.Drawing.Size(160, 42)
        Me.btnCopy.TabIndex = 6
        Me.btnCopy.Text = "Copy ID"
        '
        'btnNewPw
        '
        Me.btnNewPw.BorderRadius = 12
        Me.btnNewPw.FillColor = System.Drawing.Color.FromArgb(60, 54, 86)
        Me.btnNewPw.FillColor2 = System.Drawing.Color.FromArgb(46, 42, 68)
        Me.btnNewPw.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnNewPw.ForeColor = System.Drawing.Color.White
        Me.btnNewPw.HoverColor = System.Drawing.Color.FromArgb(84, 76, 118)
        Me.btnNewPw.HoverColor2 = System.Drawing.Color.FromArgb(62, 56, 90)
        Me.btnNewPw.Location = New System.Drawing.Point(192, 238)
        Me.btnNewPw.Name = "btnNewPw"
        Me.btnNewPw.PressedColor = System.Drawing.Color.FromArgb(40, 36, 60)
        Me.btnNewPw.PressedColor2 = System.Drawing.Color.FromArgb(32, 28, 50)
        Me.btnNewPw.Size = New System.Drawing.Size(160, 42)
        Me.btnNewPw.TabIndex = 7
        Me.btnNewPw.Text = "New password"
        '
        'indReady
        '
        Me.indReady.Location = New System.Drawing.Point(22, 290)
        Me.indReady.Name = "indReady"
        Me.indReady.Preset = monstermcGuiDll.MIndicatorPreset.Green
        Me.indReady.Running = True
        Me.indReady.Size = New System.Drawing.Size(24, 24)
        Me.indReady.Style = monstermcGuiDll.MIndicatorStyle.Pulse
        Me.indReady.TabIndex = 8
        '
        'lblReady
        '
        Me.lblReady.AutoSize = False
        Me.lblReady.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblReady.ForeColor = System.Drawing.Color.FromArgb(90, 220, 160)
        Me.lblReady.Location = New System.Drawing.Point(52, 290)
        Me.lblReady.Name = "lblReady"
        Me.lblReady.Size = New System.Drawing.Size(300, 24)
        Me.lblReady.TabIndex = 9
        Me.lblReady.Text = "Ready  -  end-to-end encrypted"
        Me.lblReady.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cardPerm
        '
        Me.cardPerm.Controls.Add(Me.lblPermT)
        Me.cardPerm.Controls.Add(Me.sepPerm)
        Me.cardPerm.Controls.Add(Me.lblPm0)
        Me.cardPerm.Controls.Add(Me.swPm0)
        Me.cardPerm.Controls.Add(Me.lblPm1)
        Me.cardPerm.Controls.Add(Me.swPm1)
        Me.cardPerm.Controls.Add(Me.lblPm2)
        Me.cardPerm.Controls.Add(Me.swPm2)
        Me.cardPerm.Controls.Add(Me.lblPm3)
        Me.cardPerm.Controls.Add(Me.swPm3)
        Me.cardPerm.Controls.Add(Me.lblPm4)
        Me.cardPerm.Controls.Add(Me.swPm4)
        Me.cardPerm.Controls.Add(Me.lblPm5)
        Me.cardPerm.Controls.Add(Me.swPm5)
        Me.cardPerm.BorderColor = System.Drawing.Color.FromArgb(58, 52, 80)
        Me.cardPerm.BorderRadius = 18
        Me.cardPerm.BorderThickness = 1
        Me.cardPerm.FillColor = System.Drawing.Color.FromArgb(26, 24, 38)
        Me.cardPerm.Location = New System.Drawing.Point(16, 354)
        Me.cardPerm.Name = "cardPerm"
        Me.cardPerm.Size = New System.Drawing.Size(376, 338)
        Me.cardPerm.TabIndex = 1
        '
        'lblPermT
        '
        Me.lblPermT.AutoSize = False
        Me.lblPermT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblPermT.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.lblPermT.Location = New System.Drawing.Point(22, 14)
        Me.lblPermT.Name = "lblPermT"
        Me.lblPermT.Size = New System.Drawing.Size(300, 26)
        Me.lblPermT.TabIndex = 0
        Me.lblPermT.Text = "Access permissions"
        Me.lblPermT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sepPerm
        '
        Me.sepPerm.LineColor = System.Drawing.Color.FromArgb(74, 68, 100)
        Me.sepPerm.Location = New System.Drawing.Point(20, 46)
        Me.sepPerm.Name = "sepPerm"
        Me.sepPerm.Size = New System.Drawing.Size(336, 10)
        Me.sepPerm.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepPerm.TabIndex = 1
        '
        'lblPm0
        '
        Me.lblPm0.AutoSize = False
        Me.lblPm0.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblPm0.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.lblPm0.Location = New System.Drawing.Point(22, 60)
        Me.lblPm0.Name = "lblPm0"
        Me.lblPm0.Size = New System.Drawing.Size(240, 28)
        Me.lblPm0.TabIndex = 2
        Me.lblPm0.Text = "Unattended access"
        Me.lblPm0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swPm0
        '
        Me.swPm0.Checked = True
        Me.swPm0.Location = New System.Drawing.Point(286, 60)
        Me.swPm0.Name = "swPm0"
        Me.swPm0.Preset = monstermcGuiDll.MSwitchPreset.Orange
        Me.swPm0.Size = New System.Drawing.Size(66, 26)
        Me.swPm0.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swPm0.SwitchWidth = 52
        Me.swPm0.TabIndex = 3
        Me.swPm0.ThumbColorOff = System.Drawing.Color.White
        Me.swPm0.TrackColorOff = System.Drawing.Color.FromArgb(70, 64, 96)
        '
        'lblPm1
        '
        Me.lblPm1.AutoSize = False
        Me.lblPm1.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblPm1.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.lblPm1.Location = New System.Drawing.Point(22, 104)
        Me.lblPm1.Name = "lblPm1"
        Me.lblPm1.Size = New System.Drawing.Size(240, 28)
        Me.lblPm1.TabIndex = 4
        Me.lblPm1.Text = "Allow file transfer"
        Me.lblPm1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swPm1
        '
        Me.swPm1.Checked = True
        Me.swPm1.Location = New System.Drawing.Point(286, 104)
        Me.swPm1.Name = "swPm1"
        Me.swPm1.Preset = monstermcGuiDll.MSwitchPreset.Orange
        Me.swPm1.Size = New System.Drawing.Size(66, 26)
        Me.swPm1.Style = monstermcGuiDll.MSwitchStyle.Material
        Me.swPm1.SwitchWidth = 52
        Me.swPm1.TabIndex = 5
        Me.swPm1.ThumbColorOff = System.Drawing.Color.White
        Me.swPm1.TrackColorOff = System.Drawing.Color.FromArgb(70, 64, 96)
        '
        'lblPm2
        '
        Me.lblPm2.AutoSize = False
        Me.lblPm2.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblPm2.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.lblPm2.Location = New System.Drawing.Point(22, 148)
        Me.lblPm2.Name = "lblPm2"
        Me.lblPm2.Size = New System.Drawing.Size(240, 28)
        Me.lblPm2.TabIndex = 6
        Me.lblPm2.Text = "Allow audio and mic"
        Me.lblPm2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swPm2
        '
        Me.swPm2.Checked = False
        Me.swPm2.Location = New System.Drawing.Point(286, 148)
        Me.swPm2.Name = "swPm2"
        Me.swPm2.Preset = monstermcGuiDll.MSwitchPreset.Orange
        Me.swPm2.Size = New System.Drawing.Size(66, 26)
        Me.swPm2.Style = monstermcGuiDll.MSwitchStyle.Ring
        Me.swPm2.SwitchWidth = 52
        Me.swPm2.TabIndex = 7
        Me.swPm2.ThumbColorOff = System.Drawing.Color.White
        Me.swPm2.TrackColorOff = System.Drawing.Color.FromArgb(70, 64, 96)
        '
        'lblPm3
        '
        Me.lblPm3.AutoSize = False
        Me.lblPm3.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblPm3.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.lblPm3.Location = New System.Drawing.Point(22, 192)
        Me.lblPm3.Name = "lblPm3"
        Me.lblPm3.Size = New System.Drawing.Size(240, 28)
        Me.lblPm3.TabIndex = 8
        Me.lblPm3.Text = "Clipboard sync"
        Me.lblPm3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swPm3
        '
        Me.swPm3.Checked = True
        Me.swPm3.Location = New System.Drawing.Point(286, 192)
        Me.swPm3.Name = "swPm3"
        Me.swPm3.Preset = monstermcGuiDll.MSwitchPreset.Orange
        Me.swPm3.Size = New System.Drawing.Size(66, 26)
        Me.swPm3.Style = monstermcGuiDll.MSwitchStyle.Square
        Me.swPm3.SwitchWidth = 52
        Me.swPm3.TabIndex = 9
        Me.swPm3.ThumbColorOff = System.Drawing.Color.White
        Me.swPm3.TrackColorOff = System.Drawing.Color.FromArgb(70, 64, 96)
        '
        'lblPm4
        '
        Me.lblPm4.AutoSize = False
        Me.lblPm4.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblPm4.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.lblPm4.Location = New System.Drawing.Point(22, 236)
        Me.lblPm4.Name = "lblPm4"
        Me.lblPm4.Size = New System.Drawing.Size(240, 28)
        Me.lblPm4.TabIndex = 10
        Me.lblPm4.Text = "Lock screen on exit"
        Me.lblPm4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swPm4
        '
        Me.swPm4.Checked = True
        Me.swPm4.Location = New System.Drawing.Point(286, 236)
        Me.swPm4.Name = "swPm4"
        Me.swPm4.Preset = monstermcGuiDll.MSwitchPreset.Orange
        Me.swPm4.Size = New System.Drawing.Size(66, 26)
        Me.swPm4.Style = monstermcGuiDll.MSwitchStyle.Outline
        Me.swPm4.SwitchWidth = 52
        Me.swPm4.TabIndex = 11
        Me.swPm4.ThumbColorOff = System.Drawing.Color.White
        Me.swPm4.TrackColorOff = System.Drawing.Color.FromArgb(70, 64, 96)
        '
        'lblPm5
        '
        Me.lblPm5.AutoSize = False
        Me.lblPm5.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblPm5.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.lblPm5.Location = New System.Drawing.Point(22, 280)
        Me.lblPm5.Name = "lblPm5"
        Me.lblPm5.Size = New System.Drawing.Size(240, 28)
        Me.lblPm5.TabIndex = 12
        Me.lblPm5.Text = "Privacy mode"
        Me.lblPm5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swPm5
        '
        Me.swPm5.Checked = False
        Me.swPm5.Location = New System.Drawing.Point(286, 280)
        Me.swPm5.Name = "swPm5"
        Me.swPm5.Preset = monstermcGuiDll.MSwitchPreset.Orange
        Me.swPm5.Size = New System.Drawing.Size(66, 26)
        Me.swPm5.Style = monstermcGuiDll.MSwitchStyle.Neon
        Me.swPm5.SwitchWidth = 52
        Me.swPm5.TabIndex = 13
        Me.swPm5.ThumbColorOff = System.Drawing.Color.White
        Me.swPm5.TrackColorOff = System.Drawing.Color.FromArgb(70, 64, 96)
        '
        'cardConn
        '
        Me.cardConn.Controls.Add(Me.lblConT)
        Me.cardConn.Controls.Add(Me.sepCon)
        Me.cardConn.Controls.Add(Me.txtRemote)
        Me.cardConn.Controls.Add(Me.txtRemotePw)
        Me.cardConn.Controls.Add(Me.cmbMode)
        Me.cardConn.Controls.Add(Me.lblQual)
        Me.cardConn.Controls.Add(Me.rdoQ0)
        Me.cardConn.Controls.Add(Me.rdoQ1)
        Me.cardConn.Controls.Add(Me.rdoQ2)
        Me.cardConn.Controls.Add(Me.chkRem)
        Me.cardConn.Controls.Add(Me.btnConnect)
        Me.cardConn.BorderColor = System.Drawing.Color.FromArgb(58, 52, 80)
        Me.cardConn.BorderRadius = 18
        Me.cardConn.BorderThickness = 1
        Me.cardConn.FillColor = System.Drawing.Color.FromArgb(26, 24, 38)
        Me.cardConn.Location = New System.Drawing.Point(408, 12)
        Me.cardConn.Name = "cardConn"
        Me.cardConn.Size = New System.Drawing.Size(380, 372)
        Me.cardConn.TabIndex = 2
        '
        'lblConT
        '
        Me.lblConT.AutoSize = False
        Me.lblConT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblConT.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.lblConT.Location = New System.Drawing.Point(22, 14)
        Me.lblConT.Name = "lblConT"
        Me.lblConT.Size = New System.Drawing.Size(300, 26)
        Me.lblConT.TabIndex = 0
        Me.lblConT.Text = "Connect to a remote device"
        Me.lblConT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sepCon
        '
        Me.sepCon.LineColor = System.Drawing.Color.FromArgb(74, 68, 100)
        Me.sepCon.Location = New System.Drawing.Point(20, 46)
        Me.sepCon.Name = "sepCon"
        Me.sepCon.Size = New System.Drawing.Size(340, 10)
        Me.sepCon.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepCon.TabIndex = 1
        '
        'txtRemote
        '
        Me.txtRemote.CornerRadius = 12
        Me.txtRemote.FocusGlow = True
        Me.txtRemote.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtRemote.LeftIcon = monstermcGuiDll.MTextIcon.Globe
        Me.txtRemote.Location = New System.Drawing.Point(22, 60)
        Me.txtRemote.Name = "txtRemote"
        Me.txtRemote.PlaceholderText = "Remote ID  -  e.g. 123 456 789"
        Me.txtRemote.Preset = monstermcGuiDll.MTextBoxPreset.Dark
        Me.txtRemote.ShowClearButton = True
        Me.txtRemote.Size = New System.Drawing.Size(336, 44)
        Me.txtRemote.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtRemote.TabIndex = 2
        '
        'txtRemotePw
        '
        Me.txtRemotePw.CornerRadius = 12
        Me.txtRemotePw.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtRemotePw.LeftIcon = monstermcGuiDll.MTextIcon.Lock
        Me.txtRemotePw.Location = New System.Drawing.Point(22, 114)
        Me.txtRemotePw.Name = "txtRemotePw"
        Me.txtRemotePw.PlaceholderText = "Password (optional)"
        Me.txtRemotePw.Preset = monstermcGuiDll.MTextBoxPreset.Dark
        Me.txtRemotePw.ShowPasswordToggle = True
        Me.txtRemotePw.Size = New System.Drawing.Size(336, 44)
        Me.txtRemotePw.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtRemotePw.TabIndex = 3
        Me.txtRemotePw.UseSystemPasswordChar = True
        '
        'cmbMode
        '
        Me.cmbMode.ArrowColor = System.Drawing.Color.FromArgb(150, 146, 172)
        Me.cmbMode.BorderColor = System.Drawing.Color.FromArgb(40, 36, 58)
        Me.cmbMode.BorderRadius = 12
        Me.cmbMode.ComboStyle = monstermcGuiDll.MComboStyle.Filled
        Me.cmbMode.DescriptionColor = System.Drawing.Color.FromArgb(150, 146, 172)
        Me.cmbMode.DropDownAnimation = monstermcGuiDll.MDropAnimation.FadeSlide
        Me.cmbMode.DropDownBackColor = System.Drawing.Color.FromArgb(34, 30, 50)
        Me.cmbMode.DropDownBorderColor = System.Drawing.Color.FromArgb(70, 62, 100)
        Me.cmbMode.FieldColor = System.Drawing.Color.FromArgb(40, 36, 58)
        Me.cmbMode.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cmbMode.ForeColor = System.Drawing.Color.White
        Me.cmbMode.ItemHoverColor = System.Drawing.Color.FromArgb(52, 46, 76)
        Me.cmbMode.ItemSelectedColor = System.Drawing.Color.FromArgb(70, 50, 70)
        Me.cmbMode.ItemTextColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.cmbMode.ItemsText = "Remote control|Full keyboard and mouse" & vbLf & "View only|Watch without control" & vbLf & "File transfer|Browse and copy files" & vbLf & "Secure tunnel|Private network access"
        Me.cmbMode.Location = New System.Drawing.Point(22, 168)
        Me.cmbMode.Name = "cmbMode"
        Me.cmbMode.PlaceholderColor = System.Drawing.Color.FromArgb(150, 146, 172)
        Me.cmbMode.PlaceholderText = "Connection mode"
        Me.cmbMode.SelectedItemTextColor = System.Drawing.Color.White
        Me.cmbMode.ShowAccentBar = True
        Me.cmbMode.ShowDescriptions = True
        Me.cmbMode.Size = New System.Drawing.Size(336, 44)
        Me.cmbMode.TabIndex = 4
        '
        'lblQual
        '
        Me.lblQual.AutoSize = False
        Me.lblQual.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblQual.ForeColor = System.Drawing.Color.FromArgb(150, 146, 172)
        Me.lblQual.Location = New System.Drawing.Point(22, 226)
        Me.lblQual.Name = "lblQual"
        Me.lblQual.Size = New System.Drawing.Size(200, 20)
        Me.lblQual.TabIndex = 5
        Me.lblQual.Text = "Quality"
        Me.lblQual.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rdoQ0
        '
        Me.rdoQ0.Checked = False
        Me.rdoQ0.CheckedColor = System.Drawing.Color.FromArgb(255, 138, 0)
        Me.rdoQ0.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rdoQ0.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.rdoQ0.GroupName = "grpQ"
        Me.rdoQ0.Location = New System.Drawing.Point(22, 248)
        Me.rdoQ0.Name = "rdoQ0"
        Me.rdoQ0.RadioStyle = monstermcGuiDll.MRadioStyle.Ring
        Me.rdoQ0.ShowGlow = True
        Me.rdoQ0.Size = New System.Drawing.Size(108, 26)
        Me.rdoQ0.TabIndex = 6
        Me.rdoQ0.Text = "Speed"
        '
        'rdoQ1
        '
        Me.rdoQ1.Checked = True
        Me.rdoQ1.CheckedColor = System.Drawing.Color.FromArgb(255, 138, 0)
        Me.rdoQ1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rdoQ1.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.rdoQ1.GroupName = "grpQ"
        Me.rdoQ1.Location = New System.Drawing.Point(134, 248)
        Me.rdoQ1.Name = "rdoQ1"
        Me.rdoQ1.RadioStyle = monstermcGuiDll.MRadioStyle.Ring
        Me.rdoQ1.ShowGlow = True
        Me.rdoQ1.Size = New System.Drawing.Size(108, 26)
        Me.rdoQ1.TabIndex = 7
        Me.rdoQ1.Text = "Balanced"
        '
        'rdoQ2
        '
        Me.rdoQ2.Checked = False
        Me.rdoQ2.CheckedColor = System.Drawing.Color.FromArgb(255, 138, 0)
        Me.rdoQ2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rdoQ2.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.rdoQ2.GroupName = "grpQ"
        Me.rdoQ2.Location = New System.Drawing.Point(246, 248)
        Me.rdoQ2.Name = "rdoQ2"
        Me.rdoQ2.RadioStyle = monstermcGuiDll.MRadioStyle.Ring
        Me.rdoQ2.ShowGlow = True
        Me.rdoQ2.Size = New System.Drawing.Size(108, 26)
        Me.rdoQ2.TabIndex = 8
        Me.rdoQ2.Text = "Quality"
        '
        'chkRem
        '
        Me.chkRem.Checked = True
        Me.chkRem.CheckedColor = System.Drawing.Color.FromArgb(255, 138, 0)
        Me.chkRem.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.chkRem.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.chkRem.HoverHalo = True
        Me.chkRem.Location = New System.Drawing.Point(22, 284)
        Me.chkRem.Name = "chkRem"
        Me.chkRem.Size = New System.Drawing.Size(200, 24)
        Me.chkRem.TabIndex = 9
        Me.chkRem.Text = "Remember this device"
        '
        'btnConnect
        '
        Me.btnConnect.BorderRadius = 14
        Me.btnConnect.FillColor = System.Drawing.Color.FromArgb(255, 138, 0)
        Me.btnConnect.FillColor2 = System.Drawing.Color.FromArgb(255, 59, 92)
        Me.btnConnect.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnConnect.ForeColor = System.Drawing.Color.White
        Me.btnConnect.HoverColor = System.Drawing.Color.FromArgb(255, 166, 50)
        Me.btnConnect.HoverColor2 = System.Drawing.Color.FromArgb(255, 100, 125)
        Me.btnConnect.Location = New System.Drawing.Point(22, 318)
        Me.btnConnect.Name = "btnConnect"
        Me.btnConnect.PressedColor = System.Drawing.Color.FromArgb(220, 110, 0)
        Me.btnConnect.PressedColor2 = System.Drawing.Color.FromArgb(215, 40, 75)
        Me.btnConnect.Size = New System.Drawing.Size(336, 44)
        Me.btnConnect.TabIndex = 10
        Me.btnConnect.Text = "Connect"
        '
        'cardRecent
        '
        Me.cardRecent.Controls.Add(Me.lblRecT)
        Me.cardRecent.Controls.Add(Me.rec0)
        Me.cardRecent.Controls.Add(Me.rec1)
        Me.cardRecent.Controls.Add(Me.rec2)
        Me.cardRecent.Controls.Add(Me.rec3)
        Me.cardRecent.BorderColor = System.Drawing.Color.FromArgb(58, 52, 80)
        Me.cardRecent.BorderRadius = 18
        Me.cardRecent.BorderThickness = 1
        Me.cardRecent.FillColor = System.Drawing.Color.FromArgb(26, 24, 38)
        Me.cardRecent.Location = New System.Drawing.Point(408, 400)
        Me.cardRecent.Name = "cardRecent"
        Me.cardRecent.Size = New System.Drawing.Size(380, 292)
        Me.cardRecent.TabIndex = 3
        '
        'lblRecT
        '
        Me.lblRecT.AutoSize = False
        Me.lblRecT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblRecT.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.lblRecT.Location = New System.Drawing.Point(22, 14)
        Me.lblRecT.Name = "lblRecT"
        Me.lblRecT.Size = New System.Drawing.Size(300, 26)
        Me.lblRecT.TabIndex = 0
        Me.lblRecT.Text = "Recent sessions"
        Me.lblRecT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rec0
        '
        Me.rec0.Controls.Add(Me.avRec0)
        Me.rec0.Controls.Add(Me.nmRec0)
        Me.rec0.Controls.Add(Me.idRec0)
        Me.rec0.Controls.Add(Me.hovRec0)
        Me.rec0.BorderRadius = 14
        Me.rec0.BorderThickness = 0
        Me.rec0.FillColor = System.Drawing.Color.FromArgb(34, 30, 50)
        Me.rec0.HoverFillColor = System.Drawing.Color.FromArgb(46, 42, 66)
        Me.rec0.Location = New System.Drawing.Point(14, 52)
        Me.rec0.Name = "rec0"
        Me.rec0.Size = New System.Drawing.Size(352, 52)
        Me.rec0.TabIndex = 1
        '
        'avRec0
        '
        Me.avRec0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.avRec0.ForeColor = System.Drawing.Color.White
        Me.avRec0.Location = New System.Drawing.Point(8, 6)
        Me.avRec0.Name = "avRec0"
        Me.avRec0.PlaceholderColor = System.Drawing.Color.FromArgb(42, 38, 60)
        Me.avRec0.RingColor = System.Drawing.Color.FromArgb(255, 170, 70)
        Me.avRec0.RingColor2 = System.Drawing.Color.FromArgb(255, 90, 140)
        Me.avRec0.RingThickness = 2
        Me.avRec0.Size = New System.Drawing.Size(40, 40)
        Me.avRec0.TabIndex = 0
        Me.avRec0.Text = "OF"
        '
        'nmRec0
        '
        Me.nmRec0.AutoSize = False
        Me.nmRec0.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nmRec0.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.nmRec0.Location = New System.Drawing.Point(58, 6)
        Me.nmRec0.Name = "nmRec0"
        Me.nmRec0.Size = New System.Drawing.Size(160, 22)
        Me.nmRec0.TabIndex = 1
        Me.nmRec0.Text = "Office PC"
        Me.nmRec0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'idRec0
        '
        Me.idRec0.AutoSize = False
        Me.idRec0.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.idRec0.ForeColor = System.Drawing.Color.FromArgb(150, 146, 172)
        Me.idRec0.Location = New System.Drawing.Point(58, 27)
        Me.idRec0.Name = "idRec0"
        Me.idRec0.Size = New System.Drawing.Size(160, 20)
        Me.idRec0.TabIndex = 2
        Me.idRec0.Text = "204 118 773  -  online"
        Me.idRec0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hovRec0
        '
        Me.hovRec0.ColorHover = System.Drawing.Color.FromArgb(255, 138, 0)
        Me.hovRec0.ColorNone = System.Drawing.Color.FromArgb(120, 114, 150)
        Me.hovRec0.CornerRadius = 10
        Me.hovRec0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hovRec0.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.hovRec0.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hovRec0.Location = New System.Drawing.Point(254, 10)
        Me.hovRec0.Name = "hovRec0"
        Me.hovRec0.Size = New System.Drawing.Size(88, 32)
        Me.hovRec0.TabIndex = 3
        Me.hovRec0.Text = "Connect"
        Me.hovRec0.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'rec1
        '
        Me.rec1.Controls.Add(Me.avRec1)
        Me.rec1.Controls.Add(Me.nmRec1)
        Me.rec1.Controls.Add(Me.idRec1)
        Me.rec1.Controls.Add(Me.hovRec1)
        Me.rec1.BorderRadius = 14
        Me.rec1.BorderThickness = 0
        Me.rec1.FillColor = System.Drawing.Color.FromArgb(34, 30, 50)
        Me.rec1.HoverFillColor = System.Drawing.Color.FromArgb(46, 42, 66)
        Me.rec1.Location = New System.Drawing.Point(14, 110)
        Me.rec1.Name = "rec1"
        Me.rec1.Size = New System.Drawing.Size(352, 52)
        Me.rec1.TabIndex = 2
        '
        'avRec1
        '
        Me.avRec1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.avRec1.ForeColor = System.Drawing.Color.White
        Me.avRec1.Location = New System.Drawing.Point(8, 6)
        Me.avRec1.Name = "avRec1"
        Me.avRec1.PlaceholderColor = System.Drawing.Color.FromArgb(42, 38, 60)
        Me.avRec1.RingColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.avRec1.RingColor2 = System.Drawing.Color.FromArgb(168, 85, 247)
        Me.avRec1.RingThickness = 2
        Me.avRec1.Size = New System.Drawing.Size(40, 40)
        Me.avRec1.TabIndex = 0
        Me.avRec1.Text = "LP"
        '
        'nmRec1
        '
        Me.nmRec1.AutoSize = False
        Me.nmRec1.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nmRec1.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.nmRec1.Location = New System.Drawing.Point(58, 6)
        Me.nmRec1.Name = "nmRec1"
        Me.nmRec1.Size = New System.Drawing.Size(160, 22)
        Me.nmRec1.TabIndex = 1
        Me.nmRec1.Text = "Laptop - Sara"
        Me.nmRec1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'idRec1
        '
        Me.idRec1.AutoSize = False
        Me.idRec1.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.idRec1.ForeColor = System.Drawing.Color.FromArgb(150, 146, 172)
        Me.idRec1.Location = New System.Drawing.Point(58, 27)
        Me.idRec1.Name = "idRec1"
        Me.idRec1.Size = New System.Drawing.Size(160, 20)
        Me.idRec1.TabIndex = 2
        Me.idRec1.Text = "551 902 114  -  online"
        Me.idRec1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hovRec1
        '
        Me.hovRec1.ColorHover = System.Drawing.Color.FromArgb(255, 138, 0)
        Me.hovRec1.ColorNone = System.Drawing.Color.FromArgb(120, 114, 150)
        Me.hovRec1.CornerRadius = 10
        Me.hovRec1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hovRec1.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.hovRec1.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hovRec1.Location = New System.Drawing.Point(254, 10)
        Me.hovRec1.Name = "hovRec1"
        Me.hovRec1.Size = New System.Drawing.Size(88, 32)
        Me.hovRec1.TabIndex = 3
        Me.hovRec1.Text = "Connect"
        Me.hovRec1.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'rec2
        '
        Me.rec2.Controls.Add(Me.avRec2)
        Me.rec2.Controls.Add(Me.nmRec2)
        Me.rec2.Controls.Add(Me.idRec2)
        Me.rec2.Controls.Add(Me.hovRec2)
        Me.rec2.BorderRadius = 14
        Me.rec2.BorderThickness = 0
        Me.rec2.FillColor = System.Drawing.Color.FromArgb(34, 30, 50)
        Me.rec2.HoverFillColor = System.Drawing.Color.FromArgb(46, 42, 66)
        Me.rec2.Location = New System.Drawing.Point(14, 168)
        Me.rec2.Name = "rec2"
        Me.rec2.Size = New System.Drawing.Size(352, 52)
        Me.rec2.TabIndex = 3
        '
        'avRec2
        '
        Me.avRec2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.avRec2.ForeColor = System.Drawing.Color.White
        Me.avRec2.Location = New System.Drawing.Point(8, 6)
        Me.avRec2.Name = "avRec2"
        Me.avRec2.PlaceholderColor = System.Drawing.Color.FromArgb(42, 38, 60)
        Me.avRec2.RingColor = System.Drawing.Color.FromArgb(255, 138, 0)
        Me.avRec2.RingColor2 = System.Drawing.Color.FromArgb(255, 59, 92)
        Me.avRec2.RingThickness = 2
        Me.avRec2.Size = New System.Drawing.Size(40, 40)
        Me.avRec2.TabIndex = 0
        Me.avRec2.Text = "SV"
        '
        'nmRec2
        '
        Me.nmRec2.AutoSize = False
        Me.nmRec2.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nmRec2.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.nmRec2.Location = New System.Drawing.Point(58, 6)
        Me.nmRec2.Name = "nmRec2"
        Me.nmRec2.Size = New System.Drawing.Size(160, 22)
        Me.nmRec2.TabIndex = 1
        Me.nmRec2.Text = "Server 02"
        Me.nmRec2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'idRec2
        '
        Me.idRec2.AutoSize = False
        Me.idRec2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.idRec2.ForeColor = System.Drawing.Color.FromArgb(150, 146, 172)
        Me.idRec2.Location = New System.Drawing.Point(58, 27)
        Me.idRec2.Name = "idRec2"
        Me.idRec2.Size = New System.Drawing.Size(160, 20)
        Me.idRec2.TabIndex = 2
        Me.idRec2.Text = "390 447 028  -  away"
        Me.idRec2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hovRec2
        '
        Me.hovRec2.ColorHover = System.Drawing.Color.FromArgb(255, 138, 0)
        Me.hovRec2.ColorNone = System.Drawing.Color.FromArgb(120, 114, 150)
        Me.hovRec2.CornerRadius = 10
        Me.hovRec2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hovRec2.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.hovRec2.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hovRec2.Location = New System.Drawing.Point(254, 10)
        Me.hovRec2.Name = "hovRec2"
        Me.hovRec2.Size = New System.Drawing.Size(88, 32)
        Me.hovRec2.TabIndex = 3
        Me.hovRec2.Text = "Connect"
        Me.hovRec2.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'rec3
        '
        Me.rec3.Controls.Add(Me.avRec3)
        Me.rec3.Controls.Add(Me.nmRec3)
        Me.rec3.Controls.Add(Me.idRec3)
        Me.rec3.Controls.Add(Me.hovRec3)
        Me.rec3.BorderRadius = 14
        Me.rec3.BorderThickness = 0
        Me.rec3.FillColor = System.Drawing.Color.FromArgb(34, 30, 50)
        Me.rec3.HoverFillColor = System.Drawing.Color.FromArgb(46, 42, 66)
        Me.rec3.Location = New System.Drawing.Point(14, 226)
        Me.rec3.Name = "rec3"
        Me.rec3.Size = New System.Drawing.Size(352, 52)
        Me.rec3.TabIndex = 4
        '
        'avRec3
        '
        Me.avRec3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.avRec3.ForeColor = System.Drawing.Color.White
        Me.avRec3.Location = New System.Drawing.Point(8, 6)
        Me.avRec3.Name = "avRec3"
        Me.avRec3.PlaceholderColor = System.Drawing.Color.FromArgb(42, 38, 60)
        Me.avRec3.RingColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.avRec3.RingColor2 = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.avRec3.RingThickness = 2
        Me.avRec3.Size = New System.Drawing.Size(40, 40)
        Me.avRec3.TabIndex = 0
        Me.avRec3.Text = "HM"
        '
        'nmRec3
        '
        Me.nmRec3.AutoSize = False
        Me.nmRec3.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.nmRec3.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.nmRec3.Location = New System.Drawing.Point(58, 6)
        Me.nmRec3.Name = "nmRec3"
        Me.nmRec3.Size = New System.Drawing.Size(160, 22)
        Me.nmRec3.TabIndex = 1
        Me.nmRec3.Text = "Home Mac"
        Me.nmRec3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'idRec3
        '
        Me.idRec3.AutoSize = False
        Me.idRec3.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.idRec3.ForeColor = System.Drawing.Color.FromArgb(150, 146, 172)
        Me.idRec3.Location = New System.Drawing.Point(58, 27)
        Me.idRec3.Name = "idRec3"
        Me.idRec3.Size = New System.Drawing.Size(160, 20)
        Me.idRec3.TabIndex = 2
        Me.idRec3.Text = "712 365 940  -  offline"
        Me.idRec3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hovRec3
        '
        Me.hovRec3.ColorHover = System.Drawing.Color.FromArgb(255, 138, 0)
        Me.hovRec3.ColorNone = System.Drawing.Color.FromArgb(120, 114, 150)
        Me.hovRec3.CornerRadius = 10
        Me.hovRec3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.hovRec3.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.hovRec3.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hovRec3.Location = New System.Drawing.Point(254, 10)
        Me.hovRec3.Name = "hovRec3"
        Me.hovRec3.Size = New System.Drawing.Size(88, 32)
        Me.hovRec3.TabIndex = 3
        Me.hovRec3.Text = "Connect"
        Me.hovRec3.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'cardScreen
        '
        Me.cardScreen.Controls.Add(Me.lblScrT)
        Me.cardScreen.Controls.Add(Me.lblScrSt)
        Me.cardScreen.Controls.Add(Me.screen)
        Me.cardScreen.BorderColor = System.Drawing.Color.FromArgb(58, 52, 80)
        Me.cardScreen.BorderRadius = 18
        Me.cardScreen.BorderThickness = 1
        Me.cardScreen.FillColor = System.Drawing.Color.FromArgb(26, 24, 38)
        Me.cardScreen.Location = New System.Drawing.Point(804, 12)
        Me.cardScreen.Name = "cardScreen"
        Me.cardScreen.Size = New System.Drawing.Size(360, 244)
        Me.cardScreen.TabIndex = 4
        '
        'lblScrT
        '
        Me.lblScrT.AutoSize = False
        Me.lblScrT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblScrT.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.lblScrT.Location = New System.Drawing.Point(22, 12)
        Me.lblScrT.Name = "lblScrT"
        Me.lblScrT.Size = New System.Drawing.Size(250, 26)
        Me.lblScrT.TabIndex = 0
        Me.lblScrT.Text = "Remote screen"
        Me.lblScrT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblScrSt
        '
        Me.lblScrSt.AutoSize = False
        Me.lblScrSt.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblScrSt.ForeColor = System.Drawing.Color.FromArgb(150, 146, 172)
        Me.lblScrSt.Location = New System.Drawing.Point(230, 14)
        Me.lblScrSt.Name = "lblScrSt"
        Me.lblScrSt.Size = New System.Drawing.Size(110, 22)
        Me.lblScrSt.TabIndex = 1
        Me.lblScrSt.Text = "No session"
        Me.lblScrSt.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'screen
        '
        Me.screen.Controls.Add(Me.indScreen)
        Me.screen.Controls.Add(Me.lblScreen)
        Me.screen.Controls.Add(Me.lblScreen2)
        Me.screen.BorderColor = System.Drawing.Color.FromArgb(70, 62, 100)
        Me.screen.BorderRadius = 12
        Me.screen.BorderThickness = 1
        Me.screen.FillColor = System.Drawing.Color.FromArgb(12, 10, 20)
        Me.screen.FillGradientColor = System.Drawing.Color.FromArgb(30, 20, 42)
        Me.screen.GradientAngle = 30.0!
        Me.screen.Location = New System.Drawing.Point(16, 46)
        Me.screen.Name = "screen"
        Me.screen.Size = New System.Drawing.Size(328, 182)
        Me.screen.TabIndex = 2
        '
        'indScreen
        '
        Me.indScreen.Location = New System.Drawing.Point(138, 34)
        Me.indScreen.Name = "indScreen"
        Me.indScreen.Preset = monstermcGuiDll.MIndicatorPreset.Orange
        Me.indScreen.Running = True
        Me.indScreen.Size = New System.Drawing.Size(52, 52)
        Me.indScreen.Style = monstermcGuiDll.MIndicatorStyle.Orbit
        Me.indScreen.TabIndex = 0
        '
        'lblScreen
        '
        Me.lblScreen.AutoSize = False
        Me.lblScreen.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblScreen.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.lblScreen.Location = New System.Drawing.Point(14, 100)
        Me.lblScreen.Name = "lblScreen"
        Me.lblScreen.Size = New System.Drawing.Size(300, 26)
        Me.lblScreen.TabIndex = 1
        Me.lblScreen.Text = "Waiting for a connection"
        Me.lblScreen.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblScreen2
        '
        Me.lblScreen2.AutoSize = False
        Me.lblScreen2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblScreen2.ForeColor = System.Drawing.Color.FromArgb(150, 146, 172)
        Me.lblScreen2.Location = New System.Drawing.Point(14, 126)
        Me.lblScreen2.Name = "lblScreen2"
        Me.lblScreen2.Size = New System.Drawing.Size(300, 20)
        Me.lblScreen2.TabIndex = 2
        Me.lblScreen2.Text = "Enter a remote ID to start"
        Me.lblScreen2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cardTool
        '
        Me.cardTool.Controls.Add(Me.lblToolT)
        Me.cardTool.Controls.Add(Me.tool0)
        Me.cardTool.Controls.Add(Me.tool1)
        Me.cardTool.Controls.Add(Me.tool2)
        Me.cardTool.Controls.Add(Me.tool3)
        Me.cardTool.Controls.Add(Me.tool4)
        Me.cardTool.Controls.Add(Me.tool5)
        Me.cardTool.BorderColor = System.Drawing.Color.FromArgb(58, 52, 80)
        Me.cardTool.BorderRadius = 18
        Me.cardTool.BorderThickness = 1
        Me.cardTool.FillColor = System.Drawing.Color.FromArgb(26, 24, 38)
        Me.cardTool.Location = New System.Drawing.Point(804, 272)
        Me.cardTool.Name = "cardTool"
        Me.cardTool.Size = New System.Drawing.Size(360, 104)
        Me.cardTool.TabIndex = 5
        '
        'lblToolT
        '
        Me.lblToolT.AutoSize = False
        Me.lblToolT.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblToolT.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.lblToolT.Location = New System.Drawing.Point(22, 10)
        Me.lblToolT.Name = "lblToolT"
        Me.lblToolT.Size = New System.Drawing.Size(250, 24)
        Me.lblToolT.TabIndex = 0
        Me.lblToolT.Text = "Session toolbar"
        Me.lblToolT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tool0
        '
        Me.tool0.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tool0.ForeColor = System.Drawing.Color.White
        Me.tool0.Location = New System.Drawing.Point(22, 42)
        Me.tool0.Name = "tool0"
        Me.tool0.PlaceholderColor = System.Drawing.Color.FromArgb(42, 38, 60)
        Me.tool0.RingColor = System.Drawing.Color.FromArgb(255, 138, 0)
        Me.tool0.RingColor2 = System.Drawing.Color.FromArgb(255, 59, 92)
        Me.tool0.RingThickness = 2
        Me.tool0.Size = New System.Drawing.Size(46, 46)
        Me.tool0.TabIndex = 1
        Me.tool0.Text = "Mou"
        '
        'tool1
        '
        Me.tool1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tool1.ForeColor = System.Drawing.Color.White
        Me.tool1.Location = New System.Drawing.Point(76, 42)
        Me.tool1.Name = "tool1"
        Me.tool1.PlaceholderColor = System.Drawing.Color.FromArgb(42, 38, 60)
        Me.tool1.RingColor = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.tool1.RingColor2 = System.Drawing.Color.FromArgb(168, 85, 247)
        Me.tool1.RingThickness = 2
        Me.tool1.Size = New System.Drawing.Size(46, 46)
        Me.tool1.TabIndex = 2
        Me.tool1.Text = "Key"
        '
        'tool2
        '
        Me.tool2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tool2.ForeColor = System.Drawing.Color.White
        Me.tool2.Location = New System.Drawing.Point(130, 42)
        Me.tool2.Name = "tool2"
        Me.tool2.PlaceholderColor = System.Drawing.Color.FromArgb(42, 38, 60)
        Me.tool2.RingColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.tool2.RingColor2 = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.tool2.RingThickness = 2
        Me.tool2.Size = New System.Drawing.Size(46, 46)
        Me.tool2.TabIndex = 3
        Me.tool2.Text = "Clip"
        '
        'tool3
        '
        Me.tool3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tool3.ForeColor = System.Drawing.Color.White
        Me.tool3.Location = New System.Drawing.Point(184, 42)
        Me.tool3.Name = "tool3"
        Me.tool3.PlaceholderColor = System.Drawing.Color.FromArgb(42, 38, 60)
        Me.tool3.RingColor = System.Drawing.Color.FromArgb(90, 220, 160)
        Me.tool3.RingColor2 = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.tool3.RingThickness = 2
        Me.tool3.Size = New System.Drawing.Size(46, 46)
        Me.tool3.TabIndex = 4
        Me.tool3.Text = "Aud"
        '
        'tool4
        '
        Me.tool4.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tool4.ForeColor = System.Drawing.Color.White
        Me.tool4.Location = New System.Drawing.Point(238, 42)
        Me.tool4.Name = "tool4"
        Me.tool4.PlaceholderColor = System.Drawing.Color.FromArgb(42, 38, 60)
        Me.tool4.RingColor = System.Drawing.Color.FromArgb(250, 204, 21)
        Me.tool4.RingColor2 = System.Drawing.Color.FromArgb(251, 146, 60)
        Me.tool4.RingThickness = 2
        Me.tool4.Size = New System.Drawing.Size(46, 46)
        Me.tool4.TabIndex = 5
        Me.tool4.Text = "File"
        '
        'tool5
        '
        Me.tool5.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tool5.ForeColor = System.Drawing.Color.White
        Me.tool5.Location = New System.Drawing.Point(292, 42)
        Me.tool5.Name = "tool5"
        Me.tool5.PlaceholderColor = System.Drawing.Color.FromArgb(42, 38, 60)
        Me.tool5.RingColor = System.Drawing.Color.FromArgb(244, 63, 94)
        Me.tool5.RingColor2 = System.Drawing.Color.FromArgb(190, 30, 60)
        Me.tool5.RingThickness = 2
        Me.tool5.Size = New System.Drawing.Size(46, 46)
        Me.tool5.TabIndex = 6
        Me.tool5.Text = "End"
        '
        'cardHealth
        '
        Me.cardHealth.Controls.Add(Me.lblHeT)
        Me.cardHealth.Controls.Add(Me.gaPing)
        Me.cardHealth.Controls.Add(Me.tmSession)
        Me.cardHealth.Controls.Add(Me.lblUp)
        Me.cardHealth.Controls.Add(Me.pbUp)
        Me.cardHealth.Controls.Add(Me.lblDown)
        Me.cardHealth.Controls.Add(Me.pbDown)
        Me.cardHealth.Controls.Add(Me.lblFps)
        Me.cardHealth.Controls.Add(Me.tbFps)
        Me.cardHealth.BorderColor = System.Drawing.Color.FromArgb(58, 52, 80)
        Me.cardHealth.BorderRadius = 18
        Me.cardHealth.BorderThickness = 1
        Me.cardHealth.FillColor = System.Drawing.Color.FromArgb(26, 24, 38)
        Me.cardHealth.Location = New System.Drawing.Point(804, 392)
        Me.cardHealth.Name = "cardHealth"
        Me.cardHealth.Size = New System.Drawing.Size(360, 300)
        Me.cardHealth.TabIndex = 6
        '
        'lblHeT
        '
        Me.lblHeT.AutoSize = False
        Me.lblHeT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeT.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.lblHeT.Location = New System.Drawing.Point(22, 12)
        Me.lblHeT.Name = "lblHeT"
        Me.lblHeT.Size = New System.Drawing.Size(250, 26)
        Me.lblHeT.TabIndex = 0
        Me.lblHeT.Text = "Connection health"
        Me.lblHeT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'gaPing
        '
        Me.gaPing.Caption = "latency"
        Me.gaPing.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.gaPing.Location = New System.Drawing.Point(16, 42)
        Me.gaPing.Maximum = 200
        Me.gaPing.Minimum = 0
        Me.gaPing.Name = "gaPing"
        Me.gaPing.RoundCaps = True
        Me.gaPing.SecondaryColor = System.Drawing.Color.FromArgb(255, 138, 0)
        Me.gaPing.ShowBackground = False
        Me.gaPing.Size = New System.Drawing.Size(140, 140)
        Me.gaPing.Suffix = " ms"
        Me.gaPing.TabIndex = 1
        Me.gaPing.Thickness = 11
        Me.gaPing.TrackColor = System.Drawing.Color.FromArgb(50, 44, 76)
        Me.gaPing.Value = 34
        Me.gaPing.ValueColor = System.Drawing.Color.FromArgb(90, 220, 160)
        '
        'tmSession
        '
        Me.tmSession.AccentColor = System.Drawing.Color.FromArgb(255, 138, 0)
        Me.tmSession.AccentColor2 = System.Drawing.Color.FromArgb(255, 59, 92)
        Me.tmSession.BackColor = System.Drawing.Color.FromArgb(26, 24, 38)
        Me.tmSession.Caption = "Session time"
        Me.tmSession.ForeColor = System.Drawing.Color.FromArgb(244, 242, 248)
        Me.tmSession.Location = New System.Drawing.Point(170, 48)
        Me.tmSession.Mode = monstermcGuiDll.MTimerMode.Stopwatch
        Me.tmSession.Name = "tmSession"
        Me.tmSession.RingThickness = 8
        Me.tmSession.ShowButtons = False
        Me.tmSession.Size = New System.Drawing.Size(176, 128)
        Me.tmSession.TabIndex = 2
        Me.tmSession.TimerStyle = monstermcGuiDll.MTimerStyle.Ring
        Me.tmSession.TrackColor = System.Drawing.Color.FromArgb(50, 44, 76)
        '
        'lblUp
        '
        Me.lblUp.AutoSize = False
        Me.lblUp.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblUp.ForeColor = System.Drawing.Color.FromArgb(150, 146, 172)
        Me.lblUp.Location = New System.Drawing.Point(22, 190)
        Me.lblUp.Name = "lblUp"
        Me.lblUp.Size = New System.Drawing.Size(100, 20)
        Me.lblUp.TabIndex = 3
        Me.lblUp.Text = "Upload"
        Me.lblUp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pbUp
        '
        Me.pbUp.BarColor = System.Drawing.Color.FromArgb(255, 138, 0)
        Me.pbUp.BarGradientColor = System.Drawing.Color.FromArgb(255, 59, 92)
        Me.pbUp.BorderRadius = 6
        Me.pbUp.Location = New System.Drawing.Point(110, 193)
        Me.pbUp.Name = "pbUp"
        Me.pbUp.Size = New System.Drawing.Size(228, 12)
        Me.pbUp.TabIndex = 4
        Me.pbUp.TrackColor = System.Drawing.Color.FromArgb(50, 44, 76)
        Me.pbUp.Value = 38.0!
        '
        'lblDown
        '
        Me.lblDown.AutoSize = False
        Me.lblDown.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblDown.ForeColor = System.Drawing.Color.FromArgb(150, 146, 172)
        Me.lblDown.Location = New System.Drawing.Point(22, 216)
        Me.lblDown.Name = "lblDown"
        Me.lblDown.Size = New System.Drawing.Size(100, 20)
        Me.lblDown.TabIndex = 5
        Me.lblDown.Text = "Download"
        Me.lblDown.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pbDown
        '
        Me.pbDown.BarColor = System.Drawing.Color.FromArgb(90, 220, 160)
        Me.pbDown.BarGradientColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.pbDown.BorderRadius = 6
        Me.pbDown.Location = New System.Drawing.Point(110, 219)
        Me.pbDown.Name = "pbDown"
        Me.pbDown.Shimmer = True
        Me.pbDown.Size = New System.Drawing.Size(228, 12)
        Me.pbDown.TabIndex = 6
        Me.pbDown.TrackColor = System.Drawing.Color.FromArgb(50, 44, 76)
        Me.pbDown.Value = 72.0!
        '
        'lblFps
        '
        Me.lblFps.AutoSize = False
        Me.lblFps.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblFps.ForeColor = System.Drawing.Color.FromArgb(150, 146, 172)
        Me.lblFps.Location = New System.Drawing.Point(22, 244)
        Me.lblFps.Name = "lblFps"
        Me.lblFps.Size = New System.Drawing.Size(100, 20)
        Me.lblFps.TabIndex = 7
        Me.lblFps.Text = "Frame rate"
        Me.lblFps.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tbFps
        '
        Me.tbFps.AccentColor = System.Drawing.Color.FromArgb(255, 138, 0)
        Me.tbFps.FillColor = System.Drawing.Color.FromArgb(255, 138, 0)
        Me.tbFps.FillColor2 = System.Drawing.Color.FromArgb(255, 59, 92)
        Me.tbFps.Location = New System.Drawing.Point(110, 238)
        Me.tbFps.Maximum = 60
        Me.tbFps.Minimum = 10
        Me.tbFps.Name = "tbFps"
        Me.tbFps.Size = New System.Drawing.Size(228, 34)
        Me.tbFps.TabIndex = 8
        Me.tbFps.ThumbColor = System.Drawing.Color.White
        Me.tbFps.TrackColor = System.Drawing.Color.FromArgb(50, 44, 76)
        Me.tbFps.Value = 30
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
        'FormRemoteTool
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(18, 16, 26)
        Me.ClientSize = New System.Drawing.Size(1180, 760)
        Me.Controls.Add(Me.bg)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormRemoteTool"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Remote Tool"
        Me.bg.ResumeLayout(False)
        Me.header.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.cardDev.ResumeLayout(False)
        Me.cardPerm.ResumeLayout(False)
        Me.cardConn.ResumeLayout(False)
        Me.cardRecent.ResumeLayout(False)
        Me.rec0.ResumeLayout(False)
        Me.rec1.ResumeLayout(False)
        Me.rec2.ResumeLayout(False)
        Me.rec3.ResumeLayout(False)
        Me.cardScreen.ResumeLayout(False)
        Me.screen.ResumeLayout(False)
        Me.cardTool.ResumeLayout(False)
        Me.cardHealth.ResumeLayout(False)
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
    Friend WithEvents ctlBox As monstermcGuiDll.MControlBox
    Friend WithEvents pnlRoot As monstermcGuiDll.MContainer
    Friend WithEvents cardDev As monstermcGuiDll.MPanel
    Friend WithEvents lblDevT As monstermcGuiDll.MLabel
    Friend WithEvents lblDevN As monstermcGuiDll.MLabel
    Friend WithEvents lblIdCap As monstermcGuiDll.MLabel
    Friend WithEvents lblId As monstermcGuiDll.MLabel
    Friend WithEvents lblPwCap As monstermcGuiDll.MLabel
    Friend WithEvents txtPw As monstermcGuiDll.MTextBox
    Friend WithEvents btnCopy As monstermcGuiDll.MGradientButton
    Friend WithEvents btnNewPw As monstermcGuiDll.MGradientButton
    Friend WithEvents indReady As monstermcGuiDll.MProgressIndicator
    Friend WithEvents lblReady As monstermcGuiDll.MLabel
    Friend WithEvents cardPerm As monstermcGuiDll.MPanel
    Friend WithEvents lblPermT As monstermcGuiDll.MLabel
    Friend WithEvents sepPerm As monstermcGuiDll.MHSeparator
    Friend WithEvents lblPm0 As monstermcGuiDll.MLabel
    Friend WithEvents swPm0 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblPm1 As monstermcGuiDll.MLabel
    Friend WithEvents swPm1 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblPm2 As monstermcGuiDll.MLabel
    Friend WithEvents swPm2 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblPm3 As monstermcGuiDll.MLabel
    Friend WithEvents swPm3 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblPm4 As monstermcGuiDll.MLabel
    Friend WithEvents swPm4 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblPm5 As monstermcGuiDll.MLabel
    Friend WithEvents swPm5 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents cardConn As monstermcGuiDll.MPanel
    Friend WithEvents lblConT As monstermcGuiDll.MLabel
    Friend WithEvents sepCon As monstermcGuiDll.MHSeparator
    Friend WithEvents txtRemote As monstermcGuiDll.MTextBox
    Friend WithEvents txtRemotePw As monstermcGuiDll.MTextBox
    Friend WithEvents cmbMode As monstermcGuiDll.MComboBox
    Friend WithEvents lblQual As monstermcGuiDll.MLabel
    Friend WithEvents rdoQ0 As monstermcGuiDll.MRadioButton
    Friend WithEvents rdoQ1 As monstermcGuiDll.MRadioButton
    Friend WithEvents rdoQ2 As monstermcGuiDll.MRadioButton
    Friend WithEvents chkRem As monstermcGuiDll.MCheckBox
    Friend WithEvents btnConnect As monstermcGuiDll.MGradientButton
    Friend WithEvents cardRecent As monstermcGuiDll.MPanel
    Friend WithEvents lblRecT As monstermcGuiDll.MLabel
    Friend WithEvents rec0 As monstermcGuiDll.MPanel
    Friend WithEvents avRec0 As monstermcGuiDll.MCircleButton
    Friend WithEvents nmRec0 As monstermcGuiDll.MLabel
    Friend WithEvents idRec0 As monstermcGuiDll.MLabel
    Friend WithEvents hovRec0 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents rec1 As monstermcGuiDll.MPanel
    Friend WithEvents avRec1 As monstermcGuiDll.MCircleButton
    Friend WithEvents nmRec1 As monstermcGuiDll.MLabel
    Friend WithEvents idRec1 As monstermcGuiDll.MLabel
    Friend WithEvents hovRec1 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents rec2 As monstermcGuiDll.MPanel
    Friend WithEvents avRec2 As monstermcGuiDll.MCircleButton
    Friend WithEvents nmRec2 As monstermcGuiDll.MLabel
    Friend WithEvents idRec2 As monstermcGuiDll.MLabel
    Friend WithEvents hovRec2 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents rec3 As monstermcGuiDll.MPanel
    Friend WithEvents avRec3 As monstermcGuiDll.MCircleButton
    Friend WithEvents nmRec3 As monstermcGuiDll.MLabel
    Friend WithEvents idRec3 As monstermcGuiDll.MLabel
    Friend WithEvents hovRec3 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents cardScreen As monstermcGuiDll.MPanel
    Friend WithEvents lblScrT As monstermcGuiDll.MLabel
    Friend WithEvents lblScrSt As monstermcGuiDll.MLabel
    Friend WithEvents screen As monstermcGuiDll.MPanel
    Friend WithEvents indScreen As monstermcGuiDll.MProgressIndicator
    Friend WithEvents lblScreen As monstermcGuiDll.MLabel
    Friend WithEvents lblScreen2 As monstermcGuiDll.MLabel
    Friend WithEvents cardTool As monstermcGuiDll.MPanel
    Friend WithEvents lblToolT As monstermcGuiDll.MLabel
    Friend WithEvents tool0 As monstermcGuiDll.MCircleButton
    Friend WithEvents tool1 As monstermcGuiDll.MCircleButton
    Friend WithEvents tool2 As monstermcGuiDll.MCircleButton
    Friend WithEvents tool3 As monstermcGuiDll.MCircleButton
    Friend WithEvents tool4 As monstermcGuiDll.MCircleButton
    Friend WithEvents tool5 As monstermcGuiDll.MCircleButton
    Friend WithEvents cardHealth As monstermcGuiDll.MPanel
    Friend WithEvents lblHeT As monstermcGuiDll.MLabel
    Friend WithEvents gaPing As monstermcGuiDll.MRadialGauge
    Friend WithEvents tmSession As monstermcGuiDll.MTimerDisplay
    Friend WithEvents lblUp As monstermcGuiDll.MLabel
    Friend WithEvents pbUp As monstermcGuiDll.MProgressBar
    Friend WithEvents lblDown As monstermcGuiDll.MLabel
    Friend WithEvents pbDown As monstermcGuiDll.MProgressBar
    Friend WithEvents lblFps As monstermcGuiDll.MLabel
    Friend WithEvents tbFps As monstermcGuiDll.MTrackBar
    Friend WithEvents shadow As monstermcGuiDll.MShadowForm
    Friend WithEvents resizer As monstermcGuiDll.MResizeForm
    Friend WithEvents dragger As monstermcGuiDll.MDragControl
    Friend WithEvents closer As monstermcGuiDll.MCloseForm
End Class