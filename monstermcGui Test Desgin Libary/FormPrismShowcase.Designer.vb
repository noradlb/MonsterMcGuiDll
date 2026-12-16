' monstermcGui Test Desgin Libary - Design 04: "Prism Showcase" (light, frameless, no theme frame)
' Window chrome is built from standalone components: MGradientPanel + MPanel header + MControlBox + MShadowForm + MResizeForm + MDragControl + MCloseForm.
' Add a Form named FormPrismShowcase and replace its Designer file with this one.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormPrismShowcase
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
        Dim MComboItem1 As monstermcGuiDll.MComboItem = New monstermcGuiDll.MComboItem()
        Dim MComboItem2 As monstermcGuiDll.MComboItem = New monstermcGuiDll.MComboItem()
        Dim MComboItem3 As monstermcGuiDll.MComboItem = New monstermcGuiDll.MComboItem()
        Me.bg = New monstermcGuiDll.MGradientPanel()
        Me.header = New monstermcGuiDll.MPanel()
        Me.lblBrand = New monstermcGuiDll.MLabel()
        Me.lnkA = New monstermcGuiDll.MLinkLabel()
        Me.lnkB = New monstermcGuiDll.MLinkLabel()
        Me.lnkC = New monstermcGuiDll.MLinkLabel()
        Me.btnGetStarted = New monstermcGuiDll.MGradientButton()
        Me.ctlBox = New monstermcGuiDll.MControlBox()
        Me.pnlRoot = New monstermcGuiDll.MContainer()
        Me.cardIn = New monstermcGuiDll.MShadowPanel()
        Me.lblInT = New monstermcGuiDll.MLabel()
        Me.sepIn = New monstermcGuiDll.MHSeparator()
        Me.txtOutlined = New monstermcGuiDll.MTextBox()
        Me.txtFilled = New monstermcGuiDll.MTextBox()
        Me.txtUnderline = New monstermcGuiDll.MTextBox()
        Me.txtSoft = New monstermcGuiDll.MTextBox()
        Me.txtPass = New monstermcGuiDll.MTextBox()
        Me.numAmount = New monstermcGuiDll.MNumericUpDown()
        Me.cmbPlan = New monstermcGuiDll.MComboBox()
        Me.dtpStart = New monstermcGuiDll.MDateTimePicker()
        Me.btnSave = New monstermcGuiDll.MGradientButton()
        Me.lblSaveHint = New monstermcGuiDll.MLabel()
        Me.cardDl = New monstermcGuiDll.MShadowPanel()
        Me.lblDlT = New monstermcGuiDll.MLabel()
        Me.dlA = New monstermcGuiDll.MDownloadButton()
        Me.dlB = New monstermcGuiDll.MDownloadButton()
        Me.cardSw = New monstermcGuiDll.MShadowPanel()
        Me.lblSwT = New monstermcGuiDll.MLabel()
        Me.sepSw = New monstermcGuiDll.MHSeparator()
        Me.lblSw0 = New monstermcGuiDll.MLabel()
        Me.swS0 = New monstermcGuiDll.MToggleSwitch()
        Me.lblSw1 = New monstermcGuiDll.MLabel()
        Me.swS1 = New monstermcGuiDll.MToggleSwitch()
        Me.lblSw2 = New monstermcGuiDll.MLabel()
        Me.swS2 = New monstermcGuiDll.MToggleSwitch()
        Me.lblSw3 = New monstermcGuiDll.MLabel()
        Me.swS3 = New monstermcGuiDll.MToggleSwitch()
        Me.lblSw4 = New monstermcGuiDll.MLabel()
        Me.swS4 = New monstermcGuiDll.MToggleSwitch()
        Me.lblSw5 = New monstermcGuiDll.MLabel()
        Me.swS5 = New monstermcGuiDll.MToggleSwitch()
        Me.sepSw2 = New monstermcGuiDll.MHSeparator()
        Me.chkA = New monstermcGuiDll.MCheckBox()
        Me.chkB = New monstermcGuiDll.MCheckBox()
        Me.rdo0 = New monstermcGuiDll.MRadioButton()
        Me.rdo1 = New monstermcGuiDll.MRadioButton()
        Me.rdo2 = New monstermcGuiDll.MRadioButton()
        Me.rdo3 = New monstermcGuiDll.MRadioButton()
        Me.cardProg = New monstermcGuiDll.MShadowPanel()
        Me.lblProgT = New monstermcGuiDll.MLabel()
        Me.sepProg = New monstermcGuiDll.MHSeparator()
        Me.pbStripe = New monstermcGuiDll.MProgressBar()
        Me.pbValue = New monstermcGuiDll.MProgressBar()
        Me.pbSeg = New monstermcGuiDll.MProgressBar()
        Me.pbBusy = New monstermcGuiDll.MProgressBar()
        Me.lblInd = New monstermcGuiDll.MLabel()
        Me.ind0 = New monstermcGuiDll.MProgressIndicator()
        Me.ind1 = New monstermcGuiDll.MProgressIndicator()
        Me.ind2 = New monstermcGuiDll.MProgressIndicator()
        Me.ind3 = New monstermcGuiDll.MProgressIndicator()
        Me.ind4 = New monstermcGuiDll.MProgressIndicator()
        Me.ind5 = New monstermcGuiDll.MProgressIndicator()
        Me.sepProg2 = New monstermcGuiDll.MHSeparator()
        Me.rateA = New monstermcGuiDll.MRatingStar()
        Me.lblRate = New monstermcGuiDll.MLabel()
        Me.cardGauge = New monstermcGuiDll.MShadowPanel()
        Me.lblGaT = New monstermcGuiDll.MLabel()
        Me.gaCpu = New monstermcGuiDll.MRadialGauge()
        Me.gaRam = New monstermcGuiDll.MRadialGauge()
        Me.tbVol = New monstermcGuiDll.MTrackBar()
        Me.lblTb1 = New monstermcGuiDll.MLabel()
        Me.lblTb2 = New monstermcGuiDll.MLabel()
        Me.cardTimer = New monstermcGuiDll.MShadowPanel()
        Me.lblTmT = New monstermcGuiDll.MLabel()
        Me.tmFocus = New monstermcGuiDll.MTimerDisplay()
        Me.grpPrefs = New monstermcGuiDll.MGroupBox()
        Me.chkG1 = New monstermcGuiDll.MCheckBox()
        Me.chkG2 = New monstermcGuiDll.MCheckBox()
        Me.chkG3 = New monstermcGuiDll.MCheckBox()
        Me.btnGroup = New monstermcGuiDll.MGradientButton()
        Me.profile = New monstermcGuiDll.MUserProfile()
        Me.cardAct = New monstermcGuiDll.MShadowPanel()
        Me.lblAcT = New monstermcGuiDll.MLabel()
        Me.hov0 = New monstermcGuiDll.MButtonHoverEffect()
        Me.hov1 = New monstermcGuiDll.MButtonHoverEffect()
        Me.hov2 = New monstermcGuiDll.MButtonHoverEffect()
        Me.hov3 = New monstermcGuiDll.MButtonHoverEffect()
        Me.tile1 = New monstermcGuiDll.MTileButton()
        Me.tile2 = New monstermcGuiDll.MGradientTileButton()
        Me.lblOrn = New monstermcGuiDll.MLabelPlus()
        Me.sepX0 = New monstermcGuiDll.MHSeparator()
        Me.sepX1 = New monstermcGuiDll.MHSeparator()
        Me.sepX2 = New monstermcGuiDll.MHSeparator()
        Me.sepX3 = New monstermcGuiDll.MHSeparator()
        Me.lblFoot = New monstermcGuiDll.MLabel()
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.bg.SuspendLayout()
        Me.header.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.cardIn.SuspendLayout()
        Me.cardDl.SuspendLayout()
        Me.cardSw.SuspendLayout()
        Me.cardProg.SuspendLayout()
        Me.cardGauge.SuspendLayout()
        Me.cardTimer.SuspendLayout()
        Me.grpPrefs.SuspendLayout()
        Me.cardAct.SuspendLayout()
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
        Me.bg.EndColor = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.bg.GradientAngle = 135.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bg.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bg.Size = New System.Drawing.Size(1286, 797)
        Me.bg.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bg.StartColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(255, Byte), Integer))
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
        Me.header.Controls.Add(Me.lblBrand)
        Me.header.Controls.Add(Me.lnkA)
        Me.header.Controls.Add(Me.lnkB)
        Me.header.Controls.Add(Me.lnkC)
        Me.header.Controls.Add(Me.btnGetStarted)
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.Elevation = 2
        Me.header.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.header.FillGradientColor = System.Drawing.Color.Empty
        Me.header.HoverBorderColor = System.Drawing.Color.Empty
        Me.header.HoverFillColor = System.Drawing.Color.Empty
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.header.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.header.ShadowSize = 10
        Me.header.ShowShadow = True
        Me.header.Size = New System.Drawing.Size(1286, 52)
        Me.header.TabIndex = 0
        '
        'lblBrand
        '
        Me.lblBrand.AnimationColor = System.Drawing.Color.Empty
        Me.lblBrand.BackGradientColor = System.Drawing.Color.Empty
        Me.lblBrand.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblBrand.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblBrand.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.lblBrand.GlowColor = System.Drawing.Color.Empty
        Me.lblBrand.HighlightColor = System.Drawing.Color.Empty
        Me.lblBrand.LineColor = System.Drawing.Color.Empty
        Me.lblBrand.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBrand.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBrand.Location = New System.Drawing.Point(21, 10)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.OutlineColor = System.Drawing.Color.Empty
        Me.lblBrand.ShadowColor = System.Drawing.Color.Empty
        Me.lblBrand.Size = New System.Drawing.Size(223, 31)
        Me.lblBrand.TabIndex = 0
        Me.lblBrand.Text = "monstermcGui"
        Me.lblBrand.TextGradientColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblBrand.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBrand.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBrand.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBrand.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lnkA
        '
        Me.lnkA.BackColor = System.Drawing.Color.Transparent
        Me.lnkA.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lnkA.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lnkA.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lnkA.LinkColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.lnkA.LinkDisabledColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.lnkA.LinkHoverColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.lnkA.LinkVisitedColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.lnkA.Location = New System.Drawing.Point(283, 16)
        Me.lnkA.Name = "lnkA"
        Me.lnkA.Size = New System.Drawing.Size(77, 23)
        Me.lnkA.TabIndex = 1
        Me.lnkA.Text = "Overview"
        Me.lnkA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lnkA.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lnkA.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lnkA.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lnkA.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lnkB
        '
        Me.lnkB.BackColor = System.Drawing.Color.Transparent
        Me.lnkB.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lnkB.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lnkB.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lnkB.LinkColor = System.Drawing.Color.FromArgb(CType(CType(104, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(146, Byte), Integer))
        Me.lnkB.LinkDisabledColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.lnkB.LinkHoverColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.lnkB.LinkVisitedColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.lnkB.Location = New System.Drawing.Point(369, 16)
        Me.lnkB.Name = "lnkB"
        Me.lnkB.Size = New System.Drawing.Size(94, 23)
        Me.lnkB.TabIndex = 2
        Me.lnkB.Text = "Components"
        Me.lnkB.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lnkB.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lnkB.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lnkB.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lnkB.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lnkC
        '
        Me.lnkC.BackColor = System.Drawing.Color.Transparent
        Me.lnkC.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lnkC.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lnkC.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lnkC.LinkColor = System.Drawing.Color.FromArgb(CType(CType(104, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(146, Byte), Integer))
        Me.lnkC.LinkDisabledColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.lnkC.LinkHoverColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.lnkC.LinkVisitedColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.lnkC.Location = New System.Drawing.Point(471, 16)
        Me.lnkC.Name = "lnkC"
        Me.lnkC.Size = New System.Drawing.Size(77, 23)
        Me.lnkC.TabIndex = 3
        Me.lnkC.Text = "Pricing"
        Me.lnkC.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lnkC.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lnkC.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lnkC.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lnkC.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnGetStarted
        '
        Me.btnGetStarted.BackColor = System.Drawing.Color.Transparent
        Me.btnGetStarted.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnGetStarted.BorderRadius = 18
        Me.btnGetStarted.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnGetStarted.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnGetStarted.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnGetStarted.FillColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.btnGetStarted.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.btnGetStarted.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnGetStarted.ForeColor = System.Drawing.Color.White
        Me.btnGetStarted.HoverColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.btnGetStarted.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.btnGetStarted.HoverTextColor = System.Drawing.Color.Empty
        Me.btnGetStarted.Location = New System.Drawing.Point(1029, 10)
        Me.btnGetStarted.Name = "btnGetStarted"
        Me.btnGetStarted.PressedColor = System.Drawing.Color.FromArgb(CType(CType(62, Byte), Integer), CType(CType(54, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.btnGetStarted.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnGetStarted.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnGetStarted.Size = New System.Drawing.Size(111, 31)
        Me.btnGetStarted.TabIndex = 4
        Me.btnGetStarted.Text = "Get started"
        Me.btnGetStarted.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnGetStarted.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnGetStarted.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnGetStarted.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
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
        Me.ctlBox.Location = New System.Drawing.Point(1157, 9)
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
        'pnlRoot
        '
        Me.pnlRoot.AccentColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlRoot.BackColor = System.Drawing.Color.Transparent
        Me.pnlRoot.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.pnlRoot.BorderRadius = 0
        Me.pnlRoot.Controls.Add(Me.cardIn)
        Me.pnlRoot.Controls.Add(Me.cardDl)
        Me.pnlRoot.Controls.Add(Me.cardSw)
        Me.pnlRoot.Controls.Add(Me.cardProg)
        Me.pnlRoot.Controls.Add(Me.cardGauge)
        Me.pnlRoot.Controls.Add(Me.cardTimer)
        Me.pnlRoot.Controls.Add(Me.grpPrefs)
        Me.pnlRoot.Controls.Add(Me.profile)
        Me.pnlRoot.Controls.Add(Me.cardAct)
        Me.pnlRoot.Controls.Add(Me.lblFoot)
        Me.pnlRoot.FillColor = System.Drawing.Color.Transparent
        Me.pnlRoot.FillGradientColor = System.Drawing.Color.Empty
        Me.pnlRoot.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pnlRoot.HeaderFont = Nothing
        Me.pnlRoot.HeaderImage = Nothing
        Me.pnlRoot.HeaderTextColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.pnlRoot.Location = New System.Drawing.Point(0, 55)
        Me.pnlRoot.Name = "pnlRoot"
        Me.pnlRoot.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.pnlRoot.PatternColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.pnlRoot.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pnlRoot.Size = New System.Drawing.Size(1286, 742)
        Me.pnlRoot.TabIndex = 1
        '
        'cardIn
        '
        Me.cardIn.BackColor = System.Drawing.Color.Transparent
        Me.cardIn.Controls.Add(Me.lblInT)
        Me.cardIn.Controls.Add(Me.sepIn)
        Me.cardIn.Controls.Add(Me.txtOutlined)
        Me.cardIn.Controls.Add(Me.txtFilled)
        Me.cardIn.Controls.Add(Me.txtUnderline)
        Me.cardIn.Controls.Add(Me.txtSoft)
        Me.cardIn.Controls.Add(Me.txtPass)
        Me.cardIn.Controls.Add(Me.numAmount)
        Me.cardIn.Controls.Add(Me.cmbPlan)
        Me.cardIn.Controls.Add(Me.dtpStart)
        Me.cardIn.Controls.Add(Me.btnSave)
        Me.cardIn.Controls.Add(Me.lblSaveHint)
        Me.cardIn.FillColor2 = System.Drawing.Color.Empty
        Me.cardIn.HoverFillColor = System.Drawing.Color.Empty
        Me.cardIn.LightColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardIn.Location = New System.Drawing.Point(7, 7)
        Me.cardIn.Name = "cardIn"
        Me.cardIn.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.cardIn.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.cardIn.ShadowOffsetY = 4
        Me.cardIn.ShadowOpacity = 22
        Me.cardIn.ShadowSize = 8
        Me.cardIn.Size = New System.Drawing.Size(312, 543)
        Me.cardIn.TabIndex = 0
        '
        'lblInT
        '
        Me.lblInT.AnimationColor = System.Drawing.Color.Empty
        Me.lblInT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblInT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblInT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblInT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblInT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblInT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.lblInT.GlowColor = System.Drawing.Color.Empty
        Me.lblInT.HighlightColor = System.Drawing.Color.Empty
        Me.lblInT.LineColor = System.Drawing.Color.Empty
        Me.lblInT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblInT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblInT.Location = New System.Drawing.Point(24, 16)
        Me.lblInT.Name = "lblInT"
        Me.lblInT.OutlineColor = System.Drawing.Color.Empty
        Me.lblInT.ShadowColor = System.Drawing.Color.Empty
        Me.lblInT.Size = New System.Drawing.Size(257, 23)
        Me.lblInT.TabIndex = 0
        Me.lblInT.Text = "Inputs"
        Me.lblInT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblInT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblInT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblInT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblInT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepIn
        '
        Me.sepIn.BackColor = System.Drawing.Color.Transparent
        Me.sepIn.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepIn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepIn.HoverColor = System.Drawing.Color.Empty
        Me.sepIn.Location = New System.Drawing.Point(22, 43)
        Me.sepIn.Name = "sepIn"
        Me.sepIn.OrnamentColor = System.Drawing.Color.Empty
        Me.sepIn.Size = New System.Drawing.Size(267, 9)
        Me.sepIn.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepIn.TabIndex = 1
        Me.sepIn.TabStop = False
        Me.sepIn.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepIn.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepIn.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepIn.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'txtOutlined
        '
        Me.txtOutlined.AccentColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.txtOutlined.BorderColor = System.Drawing.Color.FromArgb(CType(CType(203, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtOutlined.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtOutlined.CornerRadius = 10
        Me.txtOutlined.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.txtOutlined.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtOutlined.FillColor = System.Drawing.Color.White
        Me.txtOutlined.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtOutlined.FocusFillColor = System.Drawing.Color.Empty
        Me.txtOutlined.FocusGlow = True
        Me.txtOutlined.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtOutlined.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtOutlined.HelperColor = System.Drawing.Color.Empty
        Me.txtOutlined.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtOutlined.HoverFillColor = System.Drawing.Color.Empty
        Me.txtOutlined.IconColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtOutlined.LabelColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtOutlined.LeftIcon = monstermcGuiDll.MTextIcon.User
        Me.txtOutlined.Location = New System.Drawing.Point(24, 54)
        Me.txtOutlined.Name = "txtOutlined"
        Me.txtOutlined.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtOutlined.PlaceholderText = "Outlined  -  username"
        Me.txtOutlined.ShowClearButton = True
        Me.txtOutlined.Size = New System.Drawing.Size(264, 38)
        Me.txtOutlined.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtOutlined.TabIndex = 2
        Me.txtOutlined.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtOutlined.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtOutlined.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtOutlined.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtOutlined.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'txtFilled
        '
        Me.txtFilled.AccentColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.txtFilled.BorderColor = System.Drawing.Color.FromArgb(CType(CType(203, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtFilled.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtFilled.CornerRadius = 10
        Me.txtFilled.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.txtFilled.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtFilled.FillColor = System.Drawing.Color.White
        Me.txtFilled.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtFilled.FocusFillColor = System.Drawing.Color.Empty
        Me.txtFilled.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtFilled.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtFilled.HelperColor = System.Drawing.Color.Empty
        Me.txtFilled.HelperText = "We never share your email"
        Me.txtFilled.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtFilled.HoverFillColor = System.Drawing.Color.Empty
        Me.txtFilled.IconColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtFilled.LabelColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtFilled.LeftIcon = monstermcGuiDll.MTextIcon.Mail
        Me.txtFilled.Location = New System.Drawing.Point(24, 101)
        Me.txtFilled.Name = "txtFilled"
        Me.txtFilled.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtFilled.PlaceholderText = "Filled  -  email"
        Me.txtFilled.Size = New System.Drawing.Size(264, 38)
        Me.txtFilled.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtFilled.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtFilled.TabIndex = 3
        Me.txtFilled.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtFilled.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtFilled.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtFilled.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtFilled.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'txtUnderline
        '
        Me.txtUnderline.AccentColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.txtUnderline.BorderColor = System.Drawing.Color.FromArgb(CType(CType(203, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtUnderline.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtUnderline.CornerRadius = 10
        Me.txtUnderline.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.txtUnderline.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtUnderline.FillColor = System.Drawing.Color.White
        Me.txtUnderline.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtUnderline.FocusFillColor = System.Drawing.Color.Empty
        Me.txtUnderline.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtUnderline.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtUnderline.HelperColor = System.Drawing.Color.Empty
        Me.txtUnderline.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtUnderline.HoverFillColor = System.Drawing.Color.Empty
        Me.txtUnderline.IconColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtUnderline.LabelColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtUnderline.LeftIcon = monstermcGuiDll.MTextIcon.Phone
        Me.txtUnderline.Location = New System.Drawing.Point(24, 147)
        Me.txtUnderline.Name = "txtUnderline"
        Me.txtUnderline.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtUnderline.PlaceholderText = "Underline  -  phone"
        Me.txtUnderline.Size = New System.Drawing.Size(264, 38)
        Me.txtUnderline.Style = monstermcGuiDll.MTextBoxStyle.Underline
        Me.txtUnderline.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtUnderline.TabIndex = 4
        Me.txtUnderline.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtUnderline.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtUnderline.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtUnderline.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtUnderline.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'txtSoft
        '
        Me.txtSoft.AccentColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.txtSoft.BorderColor = System.Drawing.Color.FromArgb(CType(CType(203, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtSoft.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtSoft.CornerRadius = 10
        Me.txtSoft.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.txtSoft.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtSoft.FillColor = System.Drawing.Color.White
        Me.txtSoft.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtSoft.FocusFillColor = System.Drawing.Color.Empty
        Me.txtSoft.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtSoft.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtSoft.HelperColor = System.Drawing.Color.Empty
        Me.txtSoft.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtSoft.HoverFillColor = System.Drawing.Color.Empty
        Me.txtSoft.IconColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtSoft.LabelColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtSoft.LeftIcon = monstermcGuiDll.MTextIcon.Search
        Me.txtSoft.Location = New System.Drawing.Point(24, 194)
        Me.txtSoft.Name = "txtSoft"
        Me.txtSoft.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtSoft.PlaceholderText = "Soft  -  search"
        Me.txtSoft.ShowClearButton = True
        Me.txtSoft.Size = New System.Drawing.Size(264, 38)
        Me.txtSoft.Style = monstermcGuiDll.MTextBoxStyle.Soft
        Me.txtSoft.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtSoft.TabIndex = 5
        Me.txtSoft.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtSoft.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtSoft.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtSoft.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtSoft.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'txtPass
        '
        Me.txtPass.AccentColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.txtPass.BorderColor = System.Drawing.Color.FromArgb(CType(CType(203, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtPass.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtPass.CornerRadius = 10
        Me.txtPass.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.txtPass.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtPass.FillColor = System.Drawing.Color.White
        Me.txtPass.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtPass.FocusFillColor = System.Drawing.Color.Empty
        Me.txtPass.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtPass.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtPass.HelperColor = System.Drawing.Color.Empty
        Me.txtPass.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtPass.HoverFillColor = System.Drawing.Color.Empty
        Me.txtPass.IconColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtPass.LabelColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtPass.LeftIcon = monstermcGuiDll.MTextIcon.Lock
        Me.txtPass.Location = New System.Drawing.Point(24, 241)
        Me.txtPass.MaxLength = 24
        Me.txtPass.Name = "txtPass"
        Me.txtPass.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtPass.PlaceholderText = "Password"
        Me.txtPass.ShowCounter = True
        Me.txtPass.ShowPasswordToggle = True
        Me.txtPass.Size = New System.Drawing.Size(264, 38)
        Me.txtPass.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtPass.TabIndex = 6
        Me.txtPass.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtPass.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtPass.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtPass.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtPass.UseSystemPasswordChar = True
        Me.txtPass.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'numAmount
        '
        Me.numAmount.AccentColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.numAmount.AffixColor = System.Drawing.Color.Empty
        Me.numAmount.BackColor = System.Drawing.Color.Transparent
        Me.numAmount.BorderColor = System.Drawing.Color.FromArgb(CType(CType(203, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.numAmount.ButtonColor = System.Drawing.Color.Empty
        Me.numAmount.ButtonHoverColor = System.Drawing.Color.Empty
        Me.numAmount.ButtonIconColor = System.Drawing.Color.Empty
        Me.numAmount.ButtonLayout = monstermcGuiDll.MNumButtonLayout.Split
        Me.numAmount.ButtonPressedColor = System.Drawing.Color.Empty
        Me.numAmount.ButtonShape = monstermcGuiDll.MNumButtonShape.Circle
        Me.numAmount.ButtonStyle = monstermcGuiDll.MNumButtonStyle.PlusMinus
        Me.numAmount.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.numAmount.CornerRadius = 12
        Me.numAmount.DisabledForeColor = System.Drawing.Color.Empty
        Me.numAmount.FillColor = System.Drawing.Color.White
        Me.numAmount.FocusBorderColor = System.Drawing.Color.Empty
        Me.numAmount.FocusFillColor = System.Drawing.Color.Empty
        Me.numAmount.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.numAmount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.numAmount.HoverBorderColor = System.Drawing.Color.Empty
        Me.numAmount.HoverFillColor = System.Drawing.Color.Empty
        Me.numAmount.Increment = New Decimal(New Integer() {25, 0, 0, 0})
        Me.numAmount.Location = New System.Drawing.Point(24, 295)
        Me.numAmount.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        Me.numAmount.Name = "numAmount"
        Me.numAmount.Prefix = "$ "
        Me.numAmount.ProgressColor = System.Drawing.Color.Empty
        Me.numAmount.ShowProgress = True
        Me.numAmount.Size = New System.Drawing.Size(264, 38)
        Me.numAmount.TabIndex = 7
        Me.numAmount.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.numAmount.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.numAmount.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.numAmount.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.numAmount.ValidationColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.numAmount.Value = New Decimal(New Integer() {250, 0, 0, 0})
        '
        'cmbPlan
        '
        Me.cmbPlan.ArrowColor = System.Drawing.Color.Empty
        Me.cmbPlan.BackColor = System.Drawing.Color.Transparent
        Me.cmbPlan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.cmbPlan.BorderRadius = 10
        Me.cmbPlan.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cmbPlan.ComboStyle = monstermcGuiDll.MComboStyle.Filled
        Me.cmbPlan.DescriptionColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.cmbPlan.DropDownBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbPlan.DropDownBorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.cmbPlan.FieldColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbPlan.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbPlan.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cmbPlan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cmbPlan.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.cmbPlan.ItemHoverColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(255, Byte), Integer))
        MComboItem1.Accent = System.Drawing.Color.Empty
        MComboItem1.Description = "Free forever"
        MComboItem1.Image = Nothing
        MComboItem1.Text = "Starter"
        MComboItem2.Accent = System.Drawing.Color.Empty
        MComboItem2.Description = "Best for teams"
        MComboItem2.Image = Nothing
        MComboItem2.Text = "Pro"
        MComboItem3.Accent = System.Drawing.Color.Empty
        MComboItem3.Description = "Unlimited seats"
        MComboItem3.Image = Nothing
        MComboItem3.Text = "Studio"
        Me.cmbPlan.Items.AddRange(New monstermcGuiDll.MComboItem() {MComboItem1, MComboItem2, MComboItem3})
        Me.cmbPlan.ItemSelectedColor = System.Drawing.Color.Empty
        Me.cmbPlan.ItemTextColor = System.Drawing.Color.Empty
        Me.cmbPlan.Location = New System.Drawing.Point(24, 343)
        Me.cmbPlan.Name = "cmbPlan"
        Me.cmbPlan.PlaceholderColor = System.Drawing.Color.Empty
        Me.cmbPlan.PlaceholderText = "Choose a plan"
        Me.cmbPlan.SelectedItemTextColor = System.Drawing.Color.Empty
        Me.cmbPlan.ShowAccentBar = True
        Me.cmbPlan.Size = New System.Drawing.Size(264, 38)
        Me.cmbPlan.TabIndex = 8
        Me.cmbPlan.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cmbPlan.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cmbPlan.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmbPlan.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'dtpStart
        '
        Me.dtpStart.AccentColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.dtpStart.AccentColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.dtpStart.BackColor = System.Drawing.Color.Transparent
        Me.dtpStart.BorderRadius = 10
        Me.dtpStart.BoxBackColor = System.Drawing.Color.White
        Me.dtpStart.BoxBorderColor = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.dtpStart.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.dtpStart.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dtpStart.Format = monstermcGuiDll.MDateFormat.LongDate
        Me.dtpStart.HighlightWeekends = True
        Me.dtpStart.HoverColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.dtpStart.Location = New System.Drawing.Point(24, 392)
        Me.dtpStart.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.dtpStart.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.dtpStart.Name = "dtpStart"
        Me.dtpStart.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(156, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.dtpStart.PopupBackColor = System.Drawing.Color.White
        Me.dtpStart.PopupBorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.dtpStart.PopupMutedColor = System.Drawing.Color.FromArgb(CType(CType(165, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.dtpStart.PopupTextColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.dtpStart.Size = New System.Drawing.Size(264, 38)
        Me.dtpStart.TabIndex = 9
        Me.dtpStart.TextColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.dtpStart.Theme = monstermcGuiDll.MCalendarTheme.Blue
        Me.dtpStart.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.dtpStart.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.dtpStart.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dtpStart.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.dtpStart.Value = New Date(2026, 12, 1, 0, 0, 0, 0)
        Me.dtpStart.WeekendColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(90, Byte), Integer))
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.Color.Transparent
        Me.btnSave.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnSave.BorderRadius = 12
        Me.btnSave.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnSave.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnSave.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnSave.FillColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.btnSave.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Bold)
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.HoverColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.btnSave.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.btnSave.HoverTextColor = System.Drawing.Color.Empty
        Me.btnSave.Location = New System.Drawing.Point(24, 445)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.PressedColor = System.Drawing.Color.FromArgb(CType(CType(62, Byte), Integer), CType(CType(54, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.btnSave.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnSave.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnSave.Size = New System.Drawing.Size(264, 42)
        Me.btnSave.TabIndex = 10
        Me.btnSave.Text = "Save changes"
        Me.btnSave.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnSave.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnSave.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnSave.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblSaveHint
        '
        Me.lblSaveHint.AnimationColor = System.Drawing.Color.Empty
        Me.lblSaveHint.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSaveHint.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSaveHint.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSaveHint.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSaveHint.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSaveHint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(104, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(146, Byte), Integer))
        Me.lblSaveHint.GlowColor = System.Drawing.Color.Empty
        Me.lblSaveHint.HighlightColor = System.Drawing.Color.Empty
        Me.lblSaveHint.LineColor = System.Drawing.Color.Empty
        Me.lblSaveHint.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSaveHint.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSaveHint.Location = New System.Drawing.Point(24, 494)
        Me.lblSaveHint.Name = "lblSaveHint"
        Me.lblSaveHint.OutlineColor = System.Drawing.Color.Empty
        Me.lblSaveHint.ShadowColor = System.Drawing.Color.Empty
        Me.lblSaveHint.Size = New System.Drawing.Size(264, 19)
        Me.lblSaveHint.TabIndex = 11
        Me.lblSaveHint.Text = "Eight input styles from one library"
        Me.lblSaveHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblSaveHint.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSaveHint.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSaveHint.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSaveHint.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSaveHint.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardDl
        '
        Me.cardDl.BackColor = System.Drawing.Color.Transparent
        Me.cardDl.Controls.Add(Me.lblDlT)
        Me.cardDl.Controls.Add(Me.dlA)
        Me.cardDl.Controls.Add(Me.dlB)
        Me.cardDl.FillColor2 = System.Drawing.Color.Empty
        Me.cardDl.HoverFillColor = System.Drawing.Color.Empty
        Me.cardDl.LightColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardDl.Location = New System.Drawing.Point(7, 549)
        Me.cardDl.Name = "cardDl"
        Me.cardDl.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.cardDl.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.cardDl.ShadowOffsetY = 4
        Me.cardDl.ShadowOpacity = 22
        Me.cardDl.ShadowSize = 8
        Me.cardDl.Size = New System.Drawing.Size(312, 184)
        Me.cardDl.TabIndex = 1
        '
        'lblDlT
        '
        Me.lblDlT.AnimationColor = System.Drawing.Color.Empty
        Me.lblDlT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDlT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDlT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDlT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDlT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblDlT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.lblDlT.GlowColor = System.Drawing.Color.Empty
        Me.lblDlT.HighlightColor = System.Drawing.Color.Empty
        Me.lblDlT.LineColor = System.Drawing.Color.Empty
        Me.lblDlT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDlT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDlT.Location = New System.Drawing.Point(24, 14)
        Me.lblDlT.Name = "lblDlT"
        Me.lblDlT.OutlineColor = System.Drawing.Color.Empty
        Me.lblDlT.ShadowColor = System.Drawing.Color.Empty
        Me.lblDlT.Size = New System.Drawing.Size(257, 23)
        Me.lblDlT.TabIndex = 0
        Me.lblDlT.Text = "Download buttons"
        Me.lblDlT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDlT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDlT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDlT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDlT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'dlA
        '
        Me.dlA.AnimatedStripes = True
        Me.dlA.BackColorButton = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.dlA.BackColorButton2 = System.Drawing.Color.Empty
        Me.dlA.BackColorProgress = System.Drawing.Color.FromArgb(CType(CType(29, Byte), Integer), CType(CType(78, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.dlA.BorderColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dlA.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.dlA.CompletedColor = System.Drawing.Color.FromArgb(CType(CType(187, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.dlA.CornerRadius = 12
        Me.dlA.DefaultTextColor = System.Drawing.Color.White
        Me.dlA.DoneBackColor = System.Drawing.Color.Empty
        Me.dlA.DownTextColor = System.Drawing.Color.White
        Me.dlA.FailedColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(202, Byte), Integer))
        Me.dlA.ForColorProgress = System.Drawing.Color.White
        Me.dlA.Location = New System.Drawing.Point(24, 47)
        Me.dlA.Name = "dlA"
        Me.dlA.ShowIcon = True
        Me.dlA.Size = New System.Drawing.Size(264, 43)
        Me.dlA.TabIndex = 1
        Me.dlA.TextIdle = "Download update"
        Me.dlA.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.dlA.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.dlA.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dlA.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'dlB
        '
        Me.dlB.BackColorButton = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.dlB.BackColorButton2 = System.Drawing.Color.Empty
        Me.dlB.BackColorProgress = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.dlB.BorderColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dlB.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.dlB.CompletedColor = System.Drawing.Color.FromArgb(CType(CType(187, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.dlB.CornerRadius = 25
        Me.dlB.DefaultTextColor = System.Drawing.Color.White
        Me.dlB.DoneBackColor = System.Drawing.Color.Empty
        Me.dlB.DownTextColor = System.Drawing.Color.White
        Me.dlB.FailedColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(202, Byte), Integer))
        Me.dlB.ForColorProgress = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dlB.Location = New System.Drawing.Point(24, 102)
        Me.dlB.Name = "dlB"
        Me.dlB.ShowIcon = True
        Me.dlB.Size = New System.Drawing.Size(264, 43)
        Me.dlB.Style = monstermcGuiDll.MDownloadStyle.Fill
        Me.dlB.TabIndex = 2
        Me.dlB.TextIdle = "Get the full pack"
        Me.dlB.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.dlB.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.dlB.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dlB.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardSw
        '
        Me.cardSw.BackColor = System.Drawing.Color.Transparent
        Me.cardSw.Controls.Add(Me.lblSwT)
        Me.cardSw.Controls.Add(Me.sepSw)
        Me.cardSw.Controls.Add(Me.lblSw0)
        Me.cardSw.Controls.Add(Me.swS0)
        Me.cardSw.Controls.Add(Me.lblSw1)
        Me.cardSw.Controls.Add(Me.swS1)
        Me.cardSw.Controls.Add(Me.lblSw2)
        Me.cardSw.Controls.Add(Me.swS2)
        Me.cardSw.Controls.Add(Me.lblSw3)
        Me.cardSw.Controls.Add(Me.swS3)
        Me.cardSw.Controls.Add(Me.lblSw4)
        Me.cardSw.Controls.Add(Me.swS4)
        Me.cardSw.Controls.Add(Me.lblSw5)
        Me.cardSw.Controls.Add(Me.swS5)
        Me.cardSw.Controls.Add(Me.sepSw2)
        Me.cardSw.Controls.Add(Me.chkA)
        Me.cardSw.Controls.Add(Me.chkB)
        Me.cardSw.Controls.Add(Me.rdo0)
        Me.cardSw.Controls.Add(Me.rdo1)
        Me.cardSw.Controls.Add(Me.rdo2)
        Me.cardSw.Controls.Add(Me.rdo3)
        Me.cardSw.FillColor2 = System.Drawing.Color.Empty
        Me.cardSw.HoverFillColor = System.Drawing.Color.Empty
        Me.cardSw.LightColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardSw.Location = New System.Drawing.Point(319, 7)
        Me.cardSw.Name = "cardSw"
        Me.cardSw.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.cardSw.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.cardSw.ShadowOffsetY = 4
        Me.cardSw.ShadowOpacity = 22
        Me.cardSw.ShadowSize = 8
        Me.cardSw.Size = New System.Drawing.Size(312, 387)
        Me.cardSw.TabIndex = 2
        '
        'lblSwT
        '
        Me.lblSwT.AnimationColor = System.Drawing.Color.Empty
        Me.lblSwT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSwT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSwT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSwT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSwT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblSwT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.lblSwT.GlowColor = System.Drawing.Color.Empty
        Me.lblSwT.HighlightColor = System.Drawing.Color.Empty
        Me.lblSwT.LineColor = System.Drawing.Color.Empty
        Me.lblSwT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSwT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSwT.Location = New System.Drawing.Point(24, 16)
        Me.lblSwT.Name = "lblSwT"
        Me.lblSwT.OutlineColor = System.Drawing.Color.Empty
        Me.lblSwT.ShadowColor = System.Drawing.Color.Empty
        Me.lblSwT.Size = New System.Drawing.Size(257, 23)
        Me.lblSwT.TabIndex = 0
        Me.lblSwT.Text = "Switches and choices"
        Me.lblSwT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSwT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSwT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSwT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSwT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepSw
        '
        Me.sepSw.BackColor = System.Drawing.Color.Transparent
        Me.sepSw.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepSw.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepSw.HoverColor = System.Drawing.Color.Empty
        Me.sepSw.Location = New System.Drawing.Point(22, 43)
        Me.sepSw.Name = "sepSw"
        Me.sepSw.OrnamentColor = System.Drawing.Color.Empty
        Me.sepSw.Size = New System.Drawing.Size(267, 9)
        Me.sepSw.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepSw.TabIndex = 1
        Me.sepSw.TabStop = False
        Me.sepSw.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepSw.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepSw.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepSw.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblSw0
        '
        Me.lblSw0.AnimationColor = System.Drawing.Color.Empty
        Me.lblSw0.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSw0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSw0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSw0.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSw0.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblSw0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.lblSw0.GlowColor = System.Drawing.Color.Empty
        Me.lblSw0.HighlightColor = System.Drawing.Color.Empty
        Me.lblSw0.LineColor = System.Drawing.Color.Empty
        Me.lblSw0.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSw0.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSw0.Location = New System.Drawing.Point(24, 54)
        Me.lblSw0.Name = "lblSw0"
        Me.lblSw0.OutlineColor = System.Drawing.Color.Empty
        Me.lblSw0.ShadowColor = System.Drawing.Color.Empty
        Me.lblSw0.Size = New System.Drawing.Size(171, 24)
        Me.lblSw0.TabIndex = 2
        Me.lblSw0.Text = "iOS  -  Green"
        Me.lblSw0.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSw0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSw0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSw0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSw0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swS0
        '
        Me.swS0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swS0.Checked = True
        Me.swS0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swS0.GlowColor = System.Drawing.Color.Empty
        Me.swS0.LabelColor = System.Drawing.Color.Empty
        Me.swS0.Location = New System.Drawing.Point(209, 54)
        Me.swS0.Name = "swS0"
        Me.swS0.Size = New System.Drawing.Size(79, 24)
        Me.swS0.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swS0.SwitchWidth = 58
        Me.swS0.TabIndex = 3
        Me.swS0.TextColor = System.Drawing.Color.White
        Me.swS0.ThumbColorOff = System.Drawing.Color.White
        Me.swS0.ThumbColorOn = System.Drawing.Color.Empty
        Me.swS0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swS0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swS0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swS0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swS0.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(212, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.swS0.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(89, Byte), Integer))
        '
        'lblSw1
        '
        Me.lblSw1.AnimationColor = System.Drawing.Color.Empty
        Me.lblSw1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSw1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSw1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSw1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSw1.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblSw1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.lblSw1.GlowColor = System.Drawing.Color.Empty
        Me.lblSw1.HighlightColor = System.Drawing.Color.Empty
        Me.lblSw1.LineColor = System.Drawing.Color.Empty
        Me.lblSw1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSw1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSw1.Location = New System.Drawing.Point(24, 87)
        Me.lblSw1.Name = "lblSw1"
        Me.lblSw1.OutlineColor = System.Drawing.Color.Empty
        Me.lblSw1.ShadowColor = System.Drawing.Color.Empty
        Me.lblSw1.Size = New System.Drawing.Size(171, 24)
        Me.lblSw1.TabIndex = 4
        Me.lblSw1.Text = "Material  -  Purple"
        Me.lblSw1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSw1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSw1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSw1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSw1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swS1
        '
        Me.swS1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swS1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swS1.GlowColor = System.Drawing.Color.Empty
        Me.swS1.LabelColor = System.Drawing.Color.Empty
        Me.swS1.Location = New System.Drawing.Point(209, 87)
        Me.swS1.Name = "swS1"
        Me.swS1.Size = New System.Drawing.Size(79, 24)
        Me.swS1.Style = monstermcGuiDll.MSwitchStyle.Material
        Me.swS1.SwitchWidth = 58
        Me.swS1.TabIndex = 5
        Me.swS1.TextColor = System.Drawing.Color.White
        Me.swS1.ThumbColorOff = System.Drawing.Color.White
        Me.swS1.ThumbColorOn = System.Drawing.Color.Empty
        Me.swS1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swS1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swS1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swS1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swS1.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(212, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.swS1.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblSw2
        '
        Me.lblSw2.AnimationColor = System.Drawing.Color.Empty
        Me.lblSw2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSw2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSw2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSw2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSw2.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblSw2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.lblSw2.GlowColor = System.Drawing.Color.Empty
        Me.lblSw2.HighlightColor = System.Drawing.Color.Empty
        Me.lblSw2.LineColor = System.Drawing.Color.Empty
        Me.lblSw2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSw2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSw2.Location = New System.Drawing.Point(24, 120)
        Me.lblSw2.Name = "lblSw2"
        Me.lblSw2.OutlineColor = System.Drawing.Color.Empty
        Me.lblSw2.ShadowColor = System.Drawing.Color.Empty
        Me.lblSw2.Size = New System.Drawing.Size(171, 24)
        Me.lblSw2.TabIndex = 6
        Me.lblSw2.Text = "Ring  -  Pink"
        Me.lblSw2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSw2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSw2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSw2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSw2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swS2
        '
        Me.swS2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swS2.Checked = True
        Me.swS2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swS2.GlowColor = System.Drawing.Color.Empty
        Me.swS2.LabelColor = System.Drawing.Color.Empty
        Me.swS2.Location = New System.Drawing.Point(209, 120)
        Me.swS2.Name = "swS2"
        Me.swS2.Size = New System.Drawing.Size(79, 24)
        Me.swS2.Style = monstermcGuiDll.MSwitchStyle.Ring
        Me.swS2.SwitchWidth = 58
        Me.swS2.TabIndex = 7
        Me.swS2.TextColor = System.Drawing.Color.White
        Me.swS2.ThumbColorOff = System.Drawing.Color.White
        Me.swS2.ThumbColorOn = System.Drawing.Color.Empty
        Me.swS2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swS2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swS2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swS2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swS2.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(212, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.swS2.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        '
        'lblSw3
        '
        Me.lblSw3.AnimationColor = System.Drawing.Color.Empty
        Me.lblSw3.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSw3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSw3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSw3.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSw3.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblSw3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.lblSw3.GlowColor = System.Drawing.Color.Empty
        Me.lblSw3.HighlightColor = System.Drawing.Color.Empty
        Me.lblSw3.LineColor = System.Drawing.Color.Empty
        Me.lblSw3.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSw3.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSw3.Location = New System.Drawing.Point(24, 153)
        Me.lblSw3.Name = "lblSw3"
        Me.lblSw3.OutlineColor = System.Drawing.Color.Empty
        Me.lblSw3.ShadowColor = System.Drawing.Color.Empty
        Me.lblSw3.Size = New System.Drawing.Size(171, 24)
        Me.lblSw3.TabIndex = 8
        Me.lblSw3.Text = "Square  -  Orange"
        Me.lblSw3.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSw3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSw3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSw3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSw3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swS3
        '
        Me.swS3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swS3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swS3.GlowColor = System.Drawing.Color.Empty
        Me.swS3.LabelColor = System.Drawing.Color.Empty
        Me.swS3.Location = New System.Drawing.Point(209, 153)
        Me.swS3.Name = "swS3"
        Me.swS3.Size = New System.Drawing.Size(79, 24)
        Me.swS3.Style = monstermcGuiDll.MSwitchStyle.Square
        Me.swS3.SwitchWidth = 58
        Me.swS3.TabIndex = 9
        Me.swS3.TextColor = System.Drawing.Color.White
        Me.swS3.ThumbColorOff = System.Drawing.Color.White
        Me.swS3.ThumbColorOn = System.Drawing.Color.Empty
        Me.swS3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swS3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swS3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swS3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swS3.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(212, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.swS3.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(22, Byte), Integer))
        '
        'lblSw4
        '
        Me.lblSw4.AnimationColor = System.Drawing.Color.Empty
        Me.lblSw4.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSw4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSw4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSw4.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSw4.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblSw4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.lblSw4.GlowColor = System.Drawing.Color.Empty
        Me.lblSw4.HighlightColor = System.Drawing.Color.Empty
        Me.lblSw4.LineColor = System.Drawing.Color.Empty
        Me.lblSw4.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSw4.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSw4.Location = New System.Drawing.Point(24, 185)
        Me.lblSw4.Name = "lblSw4"
        Me.lblSw4.OutlineColor = System.Drawing.Color.Empty
        Me.lblSw4.ShadowColor = System.Drawing.Color.Empty
        Me.lblSw4.Size = New System.Drawing.Size(171, 24)
        Me.lblSw4.TabIndex = 10
        Me.lblSw4.Text = "Outline  -  Blue"
        Me.lblSw4.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSw4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSw4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSw4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSw4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swS4
        '
        Me.swS4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swS4.Checked = True
        Me.swS4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swS4.GlowColor = System.Drawing.Color.Empty
        Me.swS4.LabelColor = System.Drawing.Color.Empty
        Me.swS4.Location = New System.Drawing.Point(209, 185)
        Me.swS4.Name = "swS4"
        Me.swS4.Size = New System.Drawing.Size(79, 24)
        Me.swS4.Style = monstermcGuiDll.MSwitchStyle.Outline
        Me.swS4.SwitchWidth = 58
        Me.swS4.TabIndex = 11
        Me.swS4.TextColor = System.Drawing.Color.White
        Me.swS4.ThumbColorOff = System.Drawing.Color.White
        Me.swS4.ThumbColorOn = System.Drawing.Color.Empty
        Me.swS4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swS4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swS4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swS4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swS4.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(212, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.swS4.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblSw5
        '
        Me.lblSw5.AnimationColor = System.Drawing.Color.Empty
        Me.lblSw5.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSw5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSw5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSw5.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSw5.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblSw5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.lblSw5.GlowColor = System.Drawing.Color.Empty
        Me.lblSw5.HighlightColor = System.Drawing.Color.Empty
        Me.lblSw5.LineColor = System.Drawing.Color.Empty
        Me.lblSw5.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSw5.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSw5.Location = New System.Drawing.Point(24, 218)
        Me.lblSw5.Name = "lblSw5"
        Me.lblSw5.OutlineColor = System.Drawing.Color.Empty
        Me.lblSw5.ShadowColor = System.Drawing.Color.Empty
        Me.lblSw5.Size = New System.Drawing.Size(171, 24)
        Me.lblSw5.TabIndex = 12
        Me.lblSw5.Text = "Neon  -  with text"
        Me.lblSw5.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSw5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSw5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSw5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSw5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swS5
        '
        Me.swS5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swS5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swS5.GlowColor = System.Drawing.Color.Empty
        Me.swS5.LabelColor = System.Drawing.Color.Empty
        Me.swS5.Location = New System.Drawing.Point(209, 218)
        Me.swS5.Name = "swS5"
        Me.swS5.ShowText = True
        Me.swS5.Size = New System.Drawing.Size(79, 24)
        Me.swS5.Style = monstermcGuiDll.MSwitchStyle.Neon
        Me.swS5.SwitchWidth = 66
        Me.swS5.TabIndex = 13
        Me.swS5.TextColor = System.Drawing.Color.White
        Me.swS5.ThumbColorOff = System.Drawing.Color.White
        Me.swS5.ThumbColorOn = System.Drawing.Color.White
        Me.swS5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swS5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swS5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swS5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swS5.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(212, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.swS5.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(200, Byte), Integer))
        '
        'sepSw2
        '
        Me.sepSw2.BackColor = System.Drawing.Color.Transparent
        Me.sepSw2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepSw2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepSw2.HoverColor = System.Drawing.Color.Empty
        Me.sepSw2.Location = New System.Drawing.Point(22, 257)
        Me.sepSw2.Name = "sepSw2"
        Me.sepSw2.OrnamentColor = System.Drawing.Color.Empty
        Me.sepSw2.Size = New System.Drawing.Size(267, 9)
        Me.sepSw2.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepSw2.TabIndex = 14
        Me.sepSw2.TabStop = False
        Me.sepSw2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepSw2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepSw2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepSw2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chkA
        '
        Me.chkA.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton
        Me.chkA.BackColor = System.Drawing.Color.Transparent
        Me.chkA.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.chkA.BoxBackColor = System.Drawing.Color.White
        Me.chkA.Checked = True
        Me.chkA.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.chkA.CheckMarkColor = System.Drawing.Color.White
        Me.chkA.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkA.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chkA.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.chkA.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chkA.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.chkA.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.chkA.HoverBorderColor = System.Drawing.Color.Empty
        Me.chkA.Location = New System.Drawing.Point(24, 269)
        Me.chkA.Name = "chkA"
        Me.chkA.Size = New System.Drawing.Size(129, 23)
        Me.chkA.TabIndex = 15
        Me.chkA.Text = "Rounded box"
        Me.chkA.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chkA.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chkA.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chkA.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chkB
        '
        Me.chkB.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton
        Me.chkB.BackColor = System.Drawing.Color.Transparent
        Me.chkB.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.chkB.BoxBackColor = System.Drawing.Color.White
        Me.chkB.BoxShape = monstermcGuiDll.MCheckShape.Circle
        Me.chkB.Checked = True
        Me.chkB.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.chkB.CheckMarkColor = System.Drawing.Color.White
        Me.chkB.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkB.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chkB.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.chkB.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chkB.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.chkB.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.chkB.HoverBorderColor = System.Drawing.Color.Empty
        Me.chkB.Location = New System.Drawing.Point(161, 269)
        Me.chkB.Name = "chkB"
        Me.chkB.Size = New System.Drawing.Size(129, 23)
        Me.chkB.TabIndex = 16
        Me.chkB.Text = "Circle box"
        Me.chkB.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chkB.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chkB.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chkB.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rdo0
        '
        Me.rdo0.AccessibleRole = System.Windows.Forms.AccessibleRole.RadioButton
        Me.rdo0.BackColor = System.Drawing.Color.Transparent
        Me.rdo0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.rdo0.Checked = True
        Me.rdo0.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.rdo0.CircleBackColor = System.Drawing.Color.White
        Me.rdo0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rdo0.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.rdo0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.rdo0.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rdo0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.rdo0.GroupName = "grpStyle"
        Me.rdo0.HoverBorderColor = System.Drawing.Color.Empty
        Me.rdo0.Location = New System.Drawing.Point(24, 302)
        Me.rdo0.MarkColor = System.Drawing.Color.White
        Me.rdo0.Name = "rdo0"
        Me.rdo0.ShowGlow = True
        Me.rdo0.Size = New System.Drawing.Size(129, 23)
        Me.rdo0.TabIndex = 17
        Me.rdo0.Text = "Dot style"
        Me.rdo0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rdo0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rdo0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rdo0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rdo1
        '
        Me.rdo1.AccessibleRole = System.Windows.Forms.AccessibleRole.RadioButton
        Me.rdo1.BackColor = System.Drawing.Color.Transparent
        Me.rdo1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.rdo1.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.rdo1.CircleBackColor = System.Drawing.Color.White
        Me.rdo1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rdo1.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.rdo1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.rdo1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rdo1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.rdo1.GroupName = "grpStyle"
        Me.rdo1.HoverBorderColor = System.Drawing.Color.Empty
        Me.rdo1.Location = New System.Drawing.Point(161, 302)
        Me.rdo1.MarkColor = System.Drawing.Color.White
        Me.rdo1.Name = "rdo1"
        Me.rdo1.RadioStyle = monstermcGuiDll.MRadioStyle.Ring
        Me.rdo1.ShowGlow = True
        Me.rdo1.Size = New System.Drawing.Size(129, 23)
        Me.rdo1.TabIndex = 18
        Me.rdo1.Text = "Ring style"
        Me.rdo1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rdo1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rdo1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rdo1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rdo2
        '
        Me.rdo2.AccessibleRole = System.Windows.Forms.AccessibleRole.RadioButton
        Me.rdo2.BackColor = System.Drawing.Color.Transparent
        Me.rdo2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.rdo2.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.rdo2.CircleBackColor = System.Drawing.Color.White
        Me.rdo2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rdo2.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.rdo2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.rdo2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rdo2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.rdo2.GroupName = "grpStyle"
        Me.rdo2.HoverBorderColor = System.Drawing.Color.Empty
        Me.rdo2.Location = New System.Drawing.Point(24, 329)
        Me.rdo2.MarkColor = System.Drawing.Color.White
        Me.rdo2.Name = "rdo2"
        Me.rdo2.RadioStyle = monstermcGuiDll.MRadioStyle.Square
        Me.rdo2.ShowGlow = True
        Me.rdo2.Size = New System.Drawing.Size(129, 23)
        Me.rdo2.TabIndex = 19
        Me.rdo2.Text = "Square style"
        Me.rdo2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rdo2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rdo2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rdo2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rdo3
        '
        Me.rdo3.AccessibleRole = System.Windows.Forms.AccessibleRole.RadioButton
        Me.rdo3.BackColor = System.Drawing.Color.Transparent
        Me.rdo3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.rdo3.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.rdo3.CircleBackColor = System.Drawing.Color.White
        Me.rdo3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rdo3.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.rdo3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.rdo3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rdo3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.rdo3.GroupName = "grpStyle"
        Me.rdo3.HoverBorderColor = System.Drawing.Color.Empty
        Me.rdo3.Location = New System.Drawing.Point(161, 329)
        Me.rdo3.MarkColor = System.Drawing.Color.White
        Me.rdo3.Name = "rdo3"
        Me.rdo3.RadioStyle = monstermcGuiDll.MRadioStyle.Tick
        Me.rdo3.ShowGlow = True
        Me.rdo3.Size = New System.Drawing.Size(129, 23)
        Me.rdo3.TabIndex = 20
        Me.rdo3.Text = "Tick style"
        Me.rdo3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rdo3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rdo3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rdo3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardProg
        '
        Me.cardProg.BackColor = System.Drawing.Color.Transparent
        Me.cardProg.Controls.Add(Me.lblProgT)
        Me.cardProg.Controls.Add(Me.sepProg)
        Me.cardProg.Controls.Add(Me.pbStripe)
        Me.cardProg.Controls.Add(Me.pbValue)
        Me.cardProg.Controls.Add(Me.pbSeg)
        Me.cardProg.Controls.Add(Me.pbBusy)
        Me.cardProg.Controls.Add(Me.lblInd)
        Me.cardProg.Controls.Add(Me.ind0)
        Me.cardProg.Controls.Add(Me.ind1)
        Me.cardProg.Controls.Add(Me.ind2)
        Me.cardProg.Controls.Add(Me.ind3)
        Me.cardProg.Controls.Add(Me.ind4)
        Me.cardProg.Controls.Add(Me.ind5)
        Me.cardProg.Controls.Add(Me.sepProg2)
        Me.cardProg.Controls.Add(Me.rateA)
        Me.cardProg.Controls.Add(Me.lblRate)
        Me.cardProg.FillColor2 = System.Drawing.Color.Empty
        Me.cardProg.HoverFillColor = System.Drawing.Color.Empty
        Me.cardProg.LightColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardProg.Location = New System.Drawing.Point(319, 393)
        Me.cardProg.Name = "cardProg"
        Me.cardProg.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.cardProg.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.cardProg.ShadowOffsetY = 4
        Me.cardProg.ShadowOpacity = 22
        Me.cardProg.ShadowSize = 8
        Me.cardProg.Size = New System.Drawing.Size(312, 340)
        Me.cardProg.TabIndex = 3
        '
        'lblProgT
        '
        Me.lblProgT.AnimationColor = System.Drawing.Color.Empty
        Me.lblProgT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblProgT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblProgT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblProgT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblProgT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblProgT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.lblProgT.GlowColor = System.Drawing.Color.Empty
        Me.lblProgT.HighlightColor = System.Drawing.Color.Empty
        Me.lblProgT.LineColor = System.Drawing.Color.Empty
        Me.lblProgT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblProgT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblProgT.Location = New System.Drawing.Point(24, 16)
        Me.lblProgT.Name = "lblProgT"
        Me.lblProgT.OutlineColor = System.Drawing.Color.Empty
        Me.lblProgT.ShadowColor = System.Drawing.Color.Empty
        Me.lblProgT.Size = New System.Drawing.Size(257, 23)
        Me.lblProgT.TabIndex = 0
        Me.lblProgT.Text = "Progress"
        Me.lblProgT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblProgT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblProgT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblProgT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblProgT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepProg
        '
        Me.sepProg.BackColor = System.Drawing.Color.Transparent
        Me.sepProg.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepProg.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepProg.HoverColor = System.Drawing.Color.Empty
        Me.sepProg.Location = New System.Drawing.Point(22, 43)
        Me.sepProg.Name = "sepProg"
        Me.sepProg.OrnamentColor = System.Drawing.Color.Empty
        Me.sepProg.Size = New System.Drawing.Size(267, 9)
        Me.sepProg.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepProg.TabIndex = 1
        Me.sepProg.TabStop = False
        Me.sepProg.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepProg.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepProg.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepProg.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pbStripe
        '
        Me.pbStripe.BackColor = System.Drawing.Color.Transparent
        Me.pbStripe.BarColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.pbStripe.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.pbStripe.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pbStripe.BorderRadius = 12
        Me.pbStripe.BufferColor = System.Drawing.Color.Empty
        Me.pbStripe.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pbStripe.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pbStripe.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pbStripe.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pbStripe.Location = New System.Drawing.Point(24, 55)
        Me.pbStripe.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbStripe.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pbStripe.Name = "pbStripe"
        Me.pbStripe.ShowText = True
        Me.pbStripe.Size = New System.Drawing.Size(264, 21)
        Me.pbStripe.Striped = True
        Me.pbStripe.TabIndex = 2
        Me.pbStripe.TextColorOnBar = System.Drawing.Color.White
        Me.pbStripe.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pbStripe.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pbStripe.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pbStripe.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbStripe.TrackColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbStripe.Value = 72.0!
        '
        'pbValue
        '
        Me.pbValue.BackColor = System.Drawing.Color.Transparent
        Me.pbValue.BarColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pbValue.BarGradientColor = System.Drawing.Color.Empty
        Me.pbValue.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pbValue.BorderRadius = 12
        Me.pbValue.BufferColor = System.Drawing.Color.Empty
        Me.pbValue.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pbValue.ColorByValue = True
        Me.pbValue.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pbValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pbValue.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pbValue.Location = New System.Drawing.Point(24, 88)
        Me.pbValue.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbValue.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pbValue.Name = "pbValue"
        Me.pbValue.ShowText = True
        Me.pbValue.Size = New System.Drawing.Size(264, 21)
        Me.pbValue.TabIndex = 3
        Me.pbValue.TextColorOnBar = System.Drawing.Color.White
        Me.pbValue.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pbValue.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pbValue.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pbValue.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbValue.TrackColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbValue.Value = 38.0!
        '
        'pbSeg
        '
        Me.pbSeg.BackColor = System.Drawing.Color.Transparent
        Me.pbSeg.BarColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.pbSeg.BarGradientColor = System.Drawing.Color.Empty
        Me.pbSeg.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pbSeg.BorderRadius = 6
        Me.pbSeg.BufferColor = System.Drawing.Color.Empty
        Me.pbSeg.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pbSeg.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pbSeg.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pbSeg.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pbSeg.Location = New System.Drawing.Point(24, 121)
        Me.pbSeg.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbSeg.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pbSeg.Name = "pbSeg"
        Me.pbSeg.SegmentCount = 14
        Me.pbSeg.Size = New System.Drawing.Size(264, 21)
        Me.pbSeg.TabIndex = 4
        Me.pbSeg.TextColorOnBar = System.Drawing.Color.White
        Me.pbSeg.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pbSeg.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pbSeg.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pbSeg.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbSeg.TrackColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbSeg.Value = 64.0!
        '
        'pbBusy
        '
        Me.pbBusy.BackColor = System.Drawing.Color.Transparent
        Me.pbBusy.BarColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.pbBusy.BarGradientColor = System.Drawing.Color.Empty
        Me.pbBusy.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pbBusy.BorderRadius = 6
        Me.pbBusy.BufferColor = System.Drawing.Color.Empty
        Me.pbBusy.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pbBusy.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pbBusy.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pbBusy.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pbBusy.Indeterminate = True
        Me.pbBusy.Location = New System.Drawing.Point(24, 154)
        Me.pbBusy.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbBusy.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pbBusy.Name = "pbBusy"
        Me.pbBusy.Size = New System.Drawing.Size(264, 10)
        Me.pbBusy.TabIndex = 5
        Me.pbBusy.TextColorOnBar = System.Drawing.Color.White
        Me.pbBusy.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pbBusy.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pbBusy.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pbBusy.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbBusy.TrackColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblInd
        '
        Me.lblInd.AnimationColor = System.Drawing.Color.Empty
        Me.lblInd.BackGradientColor = System.Drawing.Color.Empty
        Me.lblInd.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblInd.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblInd.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblInd.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblInd.ForeColor = System.Drawing.Color.FromArgb(CType(CType(104, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(146, Byte), Integer))
        Me.lblInd.GlowColor = System.Drawing.Color.Empty
        Me.lblInd.HighlightColor = System.Drawing.Color.Empty
        Me.lblInd.LineColor = System.Drawing.Color.Empty
        Me.lblInd.LineGradientColor = System.Drawing.Color.Empty
        Me.lblInd.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblInd.Location = New System.Drawing.Point(24, 180)
        Me.lblInd.Name = "lblInd"
        Me.lblInd.OutlineColor = System.Drawing.Color.Empty
        Me.lblInd.ShadowColor = System.Drawing.Color.Empty
        Me.lblInd.Size = New System.Drawing.Size(257, 17)
        Me.lblInd.TabIndex = 6
        Me.lblInd.Text = "Indicators"
        Me.lblInd.TextGradientColor = System.Drawing.Color.Empty
        Me.lblInd.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblInd.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblInd.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblInd.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ind0
        '
        Me.ind0.BackColor = System.Drawing.Color.Transparent
        Me.ind0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ind0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.ind0.Location = New System.Drawing.Point(24, 203)
        Me.ind0.Name = "ind0"
        Me.ind0.Running = True
        Me.ind0.SecondaryColor = System.Drawing.Color.Empty
        Me.ind0.Size = New System.Drawing.Size(39, 40)
        Me.ind0.TabIndex = 7
        Me.ind0.TabStop = False
        Me.ind0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ind0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ind0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ind0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ind1
        '
        Me.ind1.BackColor = System.Drawing.Color.Transparent
        Me.ind1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ind1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.ind1.IndicatorColor = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.ind1.Location = New System.Drawing.Point(69, 203)
        Me.ind1.Name = "ind1"
        Me.ind1.Running = True
        Me.ind1.SecondaryColor = System.Drawing.Color.Empty
        Me.ind1.Size = New System.Drawing.Size(39, 40)
        Me.ind1.Style = monstermcGuiDll.MIndicatorStyle.Dots
        Me.ind1.TabIndex = 8
        Me.ind1.TabStop = False
        Me.ind1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ind1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ind1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ind1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.ind1.TrackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(233, Byte), Integer), CType(CType(254, Byte), Integer))
        '
        'ind2
        '
        Me.ind2.BackColor = System.Drawing.Color.Transparent
        Me.ind2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ind2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.ind2.IndicatorColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.ind2.Location = New System.Drawing.Point(113, 203)
        Me.ind2.Name = "ind2"
        Me.ind2.Running = True
        Me.ind2.SecondaryColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.ind2.Size = New System.Drawing.Size(39, 40)
        Me.ind2.Style = monstermcGuiDll.MIndicatorStyle.Orbit
        Me.ind2.TabIndex = 9
        Me.ind2.TabStop = False
        Me.ind2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ind2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ind2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ind2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.ind2.TrackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(70, Byte), Integer))
        '
        'ind3
        '
        Me.ind3.BackColor = System.Drawing.Color.Transparent
        Me.ind3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ind3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.ind3.IndicatorColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.ind3.Location = New System.Drawing.Point(158, 203)
        Me.ind3.Name = "ind3"
        Me.ind3.Running = True
        Me.ind3.SecondaryColor = System.Drawing.Color.Empty
        Me.ind3.Size = New System.Drawing.Size(39, 40)
        Me.ind3.Style = monstermcGuiDll.MIndicatorStyle.Wave
        Me.ind3.TabIndex = 10
        Me.ind3.TabStop = False
        Me.ind3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ind3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ind3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ind3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.ind3.TrackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(231, Byte), Integer))
        '
        'ind4
        '
        Me.ind4.BackColor = System.Drawing.Color.Transparent
        Me.ind4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ind4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.ind4.IndicatorColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(22, Byte), Integer))
        Me.ind4.Location = New System.Drawing.Point(202, 203)
        Me.ind4.Name = "ind4"
        Me.ind4.Running = True
        Me.ind4.SecondaryColor = System.Drawing.Color.Empty
        Me.ind4.Size = New System.Drawing.Size(39, 40)
        Me.ind4.Style = monstermcGuiDll.MIndicatorStyle.Bars
        Me.ind4.TabIndex = 11
        Me.ind4.TabStop = False
        Me.ind4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ind4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ind4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ind4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.ind4.TrackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(213, Byte), Integer))
        '
        'ind5
        '
        Me.ind5.BackColor = System.Drawing.Color.Transparent
        Me.ind5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ind5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.ind5.IndicatorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.ind5.Location = New System.Drawing.Point(247, 203)
        Me.ind5.Name = "ind5"
        Me.ind5.Running = True
        Me.ind5.SecondaryColor = System.Drawing.Color.Empty
        Me.ind5.Size = New System.Drawing.Size(39, 40)
        Me.ind5.Style = monstermcGuiDll.MIndicatorStyle.Pulse
        Me.ind5.TabIndex = 12
        Me.ind5.TabStop = False
        Me.ind5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ind5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ind5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ind5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.ind5.TrackColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        '
        'sepProg2
        '
        Me.sepProg2.BackColor = System.Drawing.Color.Transparent
        Me.sepProg2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepProg2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepProg2.HoverColor = System.Drawing.Color.Empty
        Me.sepProg2.Location = New System.Drawing.Point(22, 257)
        Me.sepProg2.Name = "sepProg2"
        Me.sepProg2.OrnamentColor = System.Drawing.Color.Empty
        Me.sepProg2.Size = New System.Drawing.Size(267, 9)
        Me.sepProg2.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepProg2.TabIndex = 13
        Me.sepProg2.TabStop = False
        Me.sepProg2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepProg2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepProg2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepProg2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rateA
        '
        Me.rateA.BackColor = System.Drawing.Color.Transparent
        Me.rateA.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rateA.EmptyColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.rateA.FilledColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.rateA.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.rateA.HoverColor = System.Drawing.Color.Empty
        Me.rateA.Location = New System.Drawing.Point(24, 270)
        Me.rateA.Name = "rateA"
        Me.rateA.SecondaryColor = System.Drawing.Color.Empty
        Me.rateA.Size = New System.Drawing.Size(137, 24)
        Me.rateA.StarSize = 22
        Me.rateA.TabIndex = 14
        Me.rateA.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rateA.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rateA.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rateA.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.rateA.Value = 4.0!
        '
        'lblRate
        '
        Me.lblRate.AnimationColor = System.Drawing.Color.Empty
        Me.lblRate.BackGradientColor = System.Drawing.Color.Empty
        Me.lblRate.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblRate.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblRate.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblRate.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblRate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.lblRate.GlowColor = System.Drawing.Color.Empty
        Me.lblRate.HighlightColor = System.Drawing.Color.Empty
        Me.lblRate.LineColor = System.Drawing.Color.Empty
        Me.lblRate.LineGradientColor = System.Drawing.Color.Empty
        Me.lblRate.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblRate.Location = New System.Drawing.Point(170, 270)
        Me.lblRate.Name = "lblRate"
        Me.lblRate.OutlineColor = System.Drawing.Color.Empty
        Me.lblRate.ShadowColor = System.Drawing.Color.Empty
        Me.lblRate.Size = New System.Drawing.Size(118, 24)
        Me.lblRate.TabIndex = 15
        Me.lblRate.Text = "4.0 / 5"
        Me.lblRate.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblRate.TextGradientColor = System.Drawing.Color.Empty
        Me.lblRate.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblRate.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblRate.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblRate.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardGauge
        '
        Me.cardGauge.BackColor = System.Drawing.Color.Transparent
        Me.cardGauge.Controls.Add(Me.lblGaT)
        Me.cardGauge.Controls.Add(Me.gaCpu)
        Me.cardGauge.Controls.Add(Me.gaRam)
        Me.cardGauge.Controls.Add(Me.tbVol)
        Me.cardGauge.Controls.Add(Me.lblTb1)
        Me.cardGauge.Controls.Add(Me.lblTb2)
        Me.cardGauge.FillColor2 = System.Drawing.Color.Empty
        Me.cardGauge.HoverFillColor = System.Drawing.Color.Empty
        Me.cardGauge.LightColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardGauge.Location = New System.Drawing.Point(631, 7)
        Me.cardGauge.Name = "cardGauge"
        Me.cardGauge.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.cardGauge.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.cardGauge.ShadowOffsetY = 4
        Me.cardGauge.ShadowOpacity = 22
        Me.cardGauge.ShadowSize = 8
        Me.cardGauge.Size = New System.Drawing.Size(312, 274)
        Me.cardGauge.TabIndex = 4
        '
        'lblGaT
        '
        Me.lblGaT.AnimationColor = System.Drawing.Color.Empty
        Me.lblGaT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblGaT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblGaT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblGaT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblGaT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblGaT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.lblGaT.GlowColor = System.Drawing.Color.Empty
        Me.lblGaT.HighlightColor = System.Drawing.Color.Empty
        Me.lblGaT.LineColor = System.Drawing.Color.Empty
        Me.lblGaT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblGaT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblGaT.Location = New System.Drawing.Point(24, 16)
        Me.lblGaT.Name = "lblGaT"
        Me.lblGaT.OutlineColor = System.Drawing.Color.Empty
        Me.lblGaT.ShadowColor = System.Drawing.Color.Empty
        Me.lblGaT.Size = New System.Drawing.Size(257, 23)
        Me.lblGaT.TabIndex = 0
        Me.lblGaT.Text = "Gauges and sliders"
        Me.lblGaT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblGaT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblGaT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblGaT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblGaT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'gaCpu
        '
        Me.gaCpu.BackColor = System.Drawing.Color.Transparent
        Me.gaCpu.Caption = "CPU"
        Me.gaCpu.CaptionFont = Nothing
        Me.gaCpu.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gaCpu.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.gaCpu.Location = New System.Drawing.Point(21, 43)
        Me.gaCpu.Name = "gaCpu"
        Me.gaCpu.SecondaryColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.gaCpu.Size = New System.Drawing.Size(129, 130)
        Me.gaCpu.Suffix = " %"
        Me.gaCpu.TabIndex = 1
        Me.gaCpu.TabStop = False
        Me.gaCpu.Thickness = 12
        Me.gaCpu.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gaCpu.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gaCpu.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gaCpu.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gaCpu.TrackColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gaCpu.Value = 58.0!
        Me.gaCpu.ValueColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.gaCpu.ValueFont = Nothing
        '
        'gaRam
        '
        Me.gaRam.BackColor = System.Drawing.Color.Transparent
        Me.gaRam.Caption = "Memory"
        Me.gaRam.CaptionFont = Nothing
        Me.gaRam.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gaRam.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.gaRam.Location = New System.Drawing.Point(163, 43)
        Me.gaRam.Name = "gaRam"
        Me.gaRam.SecondaryColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.gaRam.Size = New System.Drawing.Size(129, 130)
        Me.gaRam.Suffix = " %"
        Me.gaRam.TabIndex = 2
        Me.gaRam.TabStop = False
        Me.gaRam.Thickness = 12
        Me.gaRam.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gaRam.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gaRam.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gaRam.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gaRam.TrackColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gaRam.Value = 81.0!
        Me.gaRam.ValueColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.gaRam.ValueFont = Nothing
        '
        'tbVol
        '
        Me.tbVol.AccentColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.tbVol.BubbleColor = System.Drawing.Color.Empty
        Me.tbVol.BubbleTextColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tbVol.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tbVol.FillColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.tbVol.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.tbVol.LabelColor = System.Drawing.Color.Empty
        Me.tbVol.Location = New System.Drawing.Point(24, 189)
        Me.tbVol.Name = "tbVol"
        Me.tbVol.Size = New System.Drawing.Size(264, 29)
        Me.tbVol.TabIndex = 3
        Me.tbVol.ThumbBorderColor = System.Drawing.Color.Empty
        Me.tbVol.ThumbColor = System.Drawing.Color.White
        Me.tbVol.TickColor = System.Drawing.Color.Empty
        Me.tbVol.TickLabels = New String(-1) {}
        Me.tbVol.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tbVol.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tbVol.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tbVol.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tbVol.TrackBorderColor = System.Drawing.Color.Empty
        Me.tbVol.TrackColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tbVol.Value = 45
        '
        'lblTb1
        '
        Me.lblTb1.AnimationColor = System.Drawing.Color.Empty
        Me.lblTb1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTb1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTb1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTb1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTb1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTb1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(104, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(146, Byte), Integer))
        Me.lblTb1.GlowColor = System.Drawing.Color.Empty
        Me.lblTb1.HighlightColor = System.Drawing.Color.Empty
        Me.lblTb1.LineColor = System.Drawing.Color.Empty
        Me.lblTb1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTb1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTb1.Location = New System.Drawing.Point(24, 222)
        Me.lblTb1.Name = "lblTb1"
        Me.lblTb1.OutlineColor = System.Drawing.Color.Empty
        Me.lblTb1.ShadowColor = System.Drawing.Color.Empty
        Me.lblTb1.Size = New System.Drawing.Size(137, 17)
        Me.lblTb1.TabIndex = 4
        Me.lblTb1.Text = "Brightness"
        Me.lblTb1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTb1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTb1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTb1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTb1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTb2
        '
        Me.lblTb2.AnimationColor = System.Drawing.Color.Empty
        Me.lblTb2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTb2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTb2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTb2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTb2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTb2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(104, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(146, Byte), Integer))
        Me.lblTb2.GlowColor = System.Drawing.Color.Empty
        Me.lblTb2.HighlightColor = System.Drawing.Color.Empty
        Me.lblTb2.LineColor = System.Drawing.Color.Empty
        Me.lblTb2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTb2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTb2.Location = New System.Drawing.Point(170, 222)
        Me.lblTb2.Name = "lblTb2"
        Me.lblTb2.OutlineColor = System.Drawing.Color.Empty
        Me.lblTb2.ShadowColor = System.Drawing.Color.Empty
        Me.lblTb2.Size = New System.Drawing.Size(118, 17)
        Me.lblTb2.TabIndex = 5
        Me.lblTb2.Text = "45 %"
        Me.lblTb2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTb2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTb2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTb2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTb2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTb2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardTimer
        '
        Me.cardTimer.BackColor = System.Drawing.Color.Transparent
        Me.cardTimer.Controls.Add(Me.lblTmT)
        Me.cardTimer.Controls.Add(Me.tmFocus)
        Me.cardTimer.FillColor2 = System.Drawing.Color.Empty
        Me.cardTimer.HoverFillColor = System.Drawing.Color.Empty
        Me.cardTimer.LightColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardTimer.Location = New System.Drawing.Point(631, 281)
        Me.cardTimer.Name = "cardTimer"
        Me.cardTimer.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.cardTimer.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.cardTimer.ShadowOffsetY = 4
        Me.cardTimer.ShadowOpacity = 22
        Me.cardTimer.ShadowSize = 8
        Me.cardTimer.Size = New System.Drawing.Size(312, 231)
        Me.cardTimer.TabIndex = 5
        '
        'lblTmT
        '
        Me.lblTmT.AnimationColor = System.Drawing.Color.Empty
        Me.lblTmT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTmT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTmT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTmT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTmT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTmT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.lblTmT.GlowColor = System.Drawing.Color.Empty
        Me.lblTmT.HighlightColor = System.Drawing.Color.Empty
        Me.lblTmT.LineColor = System.Drawing.Color.Empty
        Me.lblTmT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTmT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTmT.Location = New System.Drawing.Point(24, 14)
        Me.lblTmT.Name = "lblTmT"
        Me.lblTmT.OutlineColor = System.Drawing.Color.Empty
        Me.lblTmT.ShadowColor = System.Drawing.Color.Empty
        Me.lblTmT.Size = New System.Drawing.Size(257, 23)
        Me.lblTmT.TabIndex = 0
        Me.lblTmT.Text = "Focus timer"
        Me.lblTmT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTmT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTmT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTmT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTmT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tmFocus
        '
        Me.tmFocus.AccentColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.tmFocus.AccentColor2 = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.tmFocus.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tmFocus.Caption = "Deep work"
        Me.tmFocus.Duration = System.TimeSpan.Parse("00:25:00")
        Me.tmFocus.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.tmFocus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.tmFocus.Location = New System.Drawing.Point(27, 43)
        Me.tmFocus.Name = "tmFocus"
        Me.tmFocus.RingThickness = 10
        Me.tmFocus.ShowGlow = True
        Me.tmFocus.Size = New System.Drawing.Size(257, 165)
        Me.tmFocus.TabIndex = 1
        Me.tmFocus.TrackColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tmFocus.WarningColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(99, Byte), Integer))
        '
        'grpPrefs
        '
        Me.grpPrefs.ArrowColor = System.Drawing.Color.White
        Me.grpPrefs.BackColor = System.Drawing.Color.Transparent
        Me.grpPrefs.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.grpPrefs.BorderRadius = 16
        Me.grpPrefs.Collapsible = True
        Me.grpPrefs.Controls.Add(Me.chkG1)
        Me.grpPrefs.Controls.Add(Me.chkG2)
        Me.grpPrefs.Controls.Add(Me.chkG3)
        Me.grpPrefs.Controls.Add(Me.btnGroup)
        Me.grpPrefs.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.grpPrefs.FillGradientColor = System.Drawing.Color.Empty
        Me.grpPrefs.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.grpPrefs.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.grpPrefs.HoverTitleBackColor = System.Drawing.Color.Empty
        Me.grpPrefs.Location = New System.Drawing.Point(638, 515)
        Me.grpPrefs.Name = "grpPrefs"
        Me.grpPrefs.Padding = New System.Windows.Forms.Padding(9, 7, 9, 9)
        Me.grpPrefs.Size = New System.Drawing.Size(298, 208)
        Me.grpPrefs.TabIndex = 6
        Me.grpPrefs.Text = "Preferences"
        Me.grpPrefs.TitleBackColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.grpPrefs.TitleColor = System.Drawing.Color.White
        Me.grpPrefs.TitleFont = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.grpPrefs.TitleGradientColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.grpPrefs.TitleStyle = monstermcGuiDll.MGroupBoxStyle.Pill
        '
        'chkG1
        '
        Me.chkG1.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton
        Me.chkG1.BackColor = System.Drawing.Color.Transparent
        Me.chkG1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.chkG1.BoxBackColor = System.Drawing.Color.White
        Me.chkG1.Checked = True
        Me.chkG1.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.chkG1.CheckMarkColor = System.Drawing.Color.White
        Me.chkG1.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkG1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chkG1.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.chkG1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chkG1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.chkG1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.chkG1.HoverBorderColor = System.Drawing.Color.Empty
        Me.chkG1.Location = New System.Drawing.Point(17, 45)
        Me.chkG1.Name = "chkG1"
        Me.chkG1.Size = New System.Drawing.Size(257, 23)
        Me.chkG1.TabIndex = 0
        Me.chkG1.Text = "Show notifications"
        Me.chkG1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chkG1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chkG1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chkG1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chkG2
        '
        Me.chkG2.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton
        Me.chkG2.BackColor = System.Drawing.Color.Transparent
        Me.chkG2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.chkG2.BoxBackColor = System.Drawing.Color.White
        Me.chkG2.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.chkG2.CheckMarkColor = System.Drawing.Color.White
        Me.chkG2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chkG2.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.chkG2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chkG2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.chkG2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.chkG2.HoverBorderColor = System.Drawing.Color.Empty
        Me.chkG2.Location = New System.Drawing.Point(17, 76)
        Me.chkG2.Name = "chkG2"
        Me.chkG2.Size = New System.Drawing.Size(257, 23)
        Me.chkG2.TabIndex = 1
        Me.chkG2.Text = "Sync across devices"
        Me.chkG2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chkG2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chkG2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chkG2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chkG3
        '
        Me.chkG3.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton
        Me.chkG3.BackColor = System.Drawing.Color.Transparent
        Me.chkG3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.chkG3.BoxBackColor = System.Drawing.Color.White
        Me.chkG3.Checked = True
        Me.chkG3.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.chkG3.CheckMarkColor = System.Drawing.Color.White
        Me.chkG3.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkG3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chkG3.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.chkG3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chkG3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.chkG3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.chkG3.HoverBorderColor = System.Drawing.Color.Empty
        Me.chkG3.Location = New System.Drawing.Point(17, 107)
        Me.chkG3.Name = "chkG3"
        Me.chkG3.Size = New System.Drawing.Size(257, 23)
        Me.chkG3.TabIndex = 2
        Me.chkG3.Text = "Check for updates"
        Me.chkG3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chkG3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chkG3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chkG3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnGroup
        '
        Me.btnGroup.BackColor = System.Drawing.Color.Transparent
        Me.btnGroup.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnGroup.BorderRadius = 12
        Me.btnGroup.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnGroup.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnGroup.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnGroup.FillColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.btnGroup.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.btnGroup.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnGroup.ForeColor = System.Drawing.Color.White
        Me.btnGroup.HoverColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.btnGroup.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.btnGroup.HoverTextColor = System.Drawing.Color.Empty
        Me.btnGroup.Location = New System.Drawing.Point(17, 147)
        Me.btnGroup.Name = "btnGroup"
        Me.btnGroup.PressedColor = System.Drawing.Color.FromArgb(CType(CType(62, Byte), Integer), CType(CType(54, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.btnGroup.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnGroup.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnGroup.Size = New System.Drawing.Size(264, 35)
        Me.btnGroup.TabIndex = 3
        Me.btnGroup.Text = "Apply"
        Me.btnGroup.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnGroup.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnGroup.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnGroup.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'profile
        '
        Me.profile.AccentColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.profile.Avatar = Nothing
        Me.profile.AvatarBackColor = System.Drawing.Color.Empty
        Me.profile.AvatarBorderColor = System.Drawing.Color.Empty
        Me.profile.Bio = "Product designer building calm, fast interfaces."
        Me.profile.BioColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.profile.BioFont = New System.Drawing.Font("Microsoft Sans Serif", 7.59!)
        Me.profile.BorderColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.profile.CardColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.profile.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.profile.HeaderColor1 = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.profile.HeaderColor2 = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.profile.HeaderImage = Nothing
        Me.profile.HeaderStyle = monstermcGuiDll.MProfileHeaderStyle.Wave
        Me.profile.Location = New System.Drawing.Point(950, 10)
        Me.profile.Name = "profile"
        Me.profile.NameColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.profile.NameFont = New System.Drawing.Font("Microsoft Sans Serif", 11.55!, System.Drawing.FontStyle.Bold)
        Me.profile.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(101, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.profile.ShadowColor = System.Drawing.Color.Empty
        Me.profile.ShowButtons = True
        Me.profile.ShowProgress = True
        Me.profile.ShowStats = True
        Me.profile.ShowStatus = True
        Me.profile.ShowVerified = True
        Me.profile.Size = New System.Drawing.Size(298, 322)
        Me.profile.Stat1Value = "248"
        Me.profile.Stat2Value = "12.4k"
        Me.profile.Stat3Value = "318"
        Me.profile.StatusColor = System.Drawing.Color.Empty
        Me.profile.Subtitle = "Lead designer  -  Amman"
        Me.profile.SubtitleColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.profile.SubtitleFont = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.profile.TabIndex = 7
        Me.profile.Text = "Layla Haddad"
        Me.profile.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.profile.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.profile.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.profile.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.profile.Value = 76
        Me.profile.VerifiedColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardAct
        '
        Me.cardAct.BackColor = System.Drawing.Color.Transparent
        Me.cardAct.Controls.Add(Me.lblAcT)
        Me.cardAct.Controls.Add(Me.hov0)
        Me.cardAct.Controls.Add(Me.hov1)
        Me.cardAct.Controls.Add(Me.hov2)
        Me.cardAct.Controls.Add(Me.hov3)
        Me.cardAct.Controls.Add(Me.tile1)
        Me.cardAct.Controls.Add(Me.tile2)
        Me.cardAct.Controls.Add(Me.lblOrn)
        Me.cardAct.Controls.Add(Me.sepX0)
        Me.cardAct.Controls.Add(Me.sepX1)
        Me.cardAct.Controls.Add(Me.sepX2)
        Me.cardAct.Controls.Add(Me.sepX3)
        Me.cardAct.FillColor2 = System.Drawing.Color.Empty
        Me.cardAct.HoverFillColor = System.Drawing.Color.Empty
        Me.cardAct.LightColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardAct.Location = New System.Drawing.Point(943, 343)
        Me.cardAct.Name = "cardAct"
        Me.cardAct.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.cardAct.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.cardAct.ShadowOffsetY = 4
        Me.cardAct.ShadowOpacity = 22
        Me.cardAct.ShadowSize = 8
        Me.cardAct.Size = New System.Drawing.Size(312, 390)
        Me.cardAct.TabIndex = 8
        '
        'lblAcT
        '
        Me.lblAcT.AnimationColor = System.Drawing.Color.Empty
        Me.lblAcT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblAcT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblAcT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblAcT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblAcT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblAcT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.lblAcT.GlowColor = System.Drawing.Color.Empty
        Me.lblAcT.HighlightColor = System.Drawing.Color.Empty
        Me.lblAcT.LineColor = System.Drawing.Color.Empty
        Me.lblAcT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblAcT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblAcT.Location = New System.Drawing.Point(24, 14)
        Me.lblAcT.Name = "lblAcT"
        Me.lblAcT.OutlineColor = System.Drawing.Color.Empty
        Me.lblAcT.ShadowColor = System.Drawing.Color.Empty
        Me.lblAcT.Size = New System.Drawing.Size(257, 23)
        Me.lblAcT.TabIndex = 0
        Me.lblAcT.Text = "Buttons and text"
        Me.lblAcT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblAcT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblAcT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblAcT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblAcT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hov0
        '
        Me.hov0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hov0.ColorHover = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.hov0.ColorNone = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.hov0.CornerRadius = 10
        Me.hov0.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.hov0.FillHoverColor = System.Drawing.Color.Empty
        Me.hov0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.hov0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.hov0.Location = New System.Drawing.Point(24, 50)
        Me.hov0.Name = "hov0"
        Me.hov0.Size = New System.Drawing.Size(129, 42)
        Me.hov0.TabIndex = 1
        Me.hov0.Text = "Line draw"
        Me.hov0.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.hov0.TextHoverColor = System.Drawing.Color.Empty
        Me.hov0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hov0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hov0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hov0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hov1
        '
        Me.hov1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hov1.ColorHover = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.hov1.ColorNone = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.hov1.CornerRadius = 10
        Me.hov1.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.hov1.FillHoverColor = System.Drawing.Color.Empty
        Me.hov1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.hov1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.hov1.HoverEffect = monstermcGuiDll.MHoverEffectStyle.Corners
        Me.hov1.Location = New System.Drawing.Point(159, 50)
        Me.hov1.Name = "hov1"
        Me.hov1.Size = New System.Drawing.Size(129, 42)
        Me.hov1.TabIndex = 2
        Me.hov1.Text = "Corners"
        Me.hov1.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.hov1.TextHoverColor = System.Drawing.Color.Empty
        Me.hov1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hov1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hov1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hov1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hov2
        '
        Me.hov2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hov2.ColorHover = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.hov2.ColorNone = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.hov2.CornerRadius = 10
        Me.hov2.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.hov2.FillHoverColor = System.Drawing.Color.Empty
        Me.hov2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.hov2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.hov2.HoverEffect = monstermcGuiDll.MHoverEffectStyle.SlideFill
        Me.hov2.Location = New System.Drawing.Point(24, 101)
        Me.hov2.Name = "hov2"
        Me.hov2.Size = New System.Drawing.Size(129, 42)
        Me.hov2.TabIndex = 3
        Me.hov2.Text = "Slide fill"
        Me.hov2.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.hov2.TextHoverColor = System.Drawing.Color.Empty
        Me.hov2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hov2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hov2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hov2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'hov3
        '
        Me.hov3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.hov3.ColorHover = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.hov3.ColorNone = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.hov3.CornerRadius = 10
        Me.hov3.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.hov3.FillHoverColor = System.Drawing.Color.Empty
        Me.hov3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.hov3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.hov3.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hov3.Location = New System.Drawing.Point(159, 101)
        Me.hov3.Name = "hov3"
        Me.hov3.Size = New System.Drawing.Size(129, 42)
        Me.hov3.TabIndex = 4
        Me.hov3.Text = "Trace"
        Me.hov3.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.hov3.TextHoverColor = System.Drawing.Color.Empty
        Me.hov3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.hov3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.hov3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.hov3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tile1
        '
        Me.tile1.BackColor = System.Drawing.Color.Transparent
        Me.tile1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tile1.BorderRadius = 14
        Me.tile1.CheckedBorderColor = System.Drawing.Color.White
        Me.tile1.CheckOnClick = True
        Me.tile1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tile1.CountBackColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.tile1.CountText = "12"
        Me.tile1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tile1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tile1.FillColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.tile1.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.tile1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.tile1.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tile1.HoverColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(233, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.tile1.ImageSize = 40
        Me.tile1.Location = New System.Drawing.Point(24, 158)
        Me.tile1.Name = "tile1"
        Me.tile1.PressedColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(96, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.tile1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tile1.Size = New System.Drawing.Size(129, 95)
        Me.tile1.Subtitle = "12 new items"
        Me.tile1.SubtitleColor = System.Drawing.Color.FromArgb(CType(CType(104, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(146, Byte), Integer))
        Me.tile1.TabIndex = 5
        Me.tile1.Text = "Inbox"
        Me.tile1.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.tile1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tile1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tile1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tile1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tile2
        '
        Me.tile2.BackColor = System.Drawing.Color.Transparent
        Me.tile2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tile2.BorderRadius = 14
        Me.tile2.CheckedBorderColor = System.Drawing.Color.White
        Me.tile2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tile2.CountBackColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tile2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tile2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tile2.FillColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.tile2.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.tile2.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.tile2.ForeColor = System.Drawing.Color.White
        Me.tile2.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tile2.HoverColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.tile2.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.tile2.ImageSize = 40
        Me.tile2.Location = New System.Drawing.Point(159, 158)
        Me.tile2.Name = "tile2"
        Me.tile2.PressedColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(96, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.tile2.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.tile2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tile2.Size = New System.Drawing.Size(129, 95)
        Me.tile2.Subtitle = "Shared with you"
        Me.tile2.SubtitleColor = System.Drawing.Color.Empty
        Me.tile2.TabIndex = 6
        Me.tile2.Text = "Projects"
        Me.tile2.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.tile2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tile2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tile2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tile2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblOrn
        '
        Me.lblOrn.AnimationColor = System.Drawing.Color.Empty
        Me.lblOrn.BackGradientColor = System.Drawing.Color.Empty
        Me.lblOrn.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblOrn.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblOrn.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblOrn.FirstLetterColor = System.Drawing.Color.Empty
        Me.lblOrn.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblOrn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.lblOrn.GlowColor = System.Drawing.Color.Empty
        Me.lblOrn.HighlightColor = System.Drawing.Color.Empty
        Me.lblOrn.LineColor = System.Drawing.Color.Empty
        Me.lblOrn.LineGradientColor = System.Drawing.Color.Empty
        Me.lblOrn.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblOrn.Location = New System.Drawing.Point(24, 270)
        Me.lblOrn.Name = "lblOrn"
        Me.lblOrn.OrnamentColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblOrn.OrnamentStyle = monstermcGuiDll.MOrnament.Stars
        Me.lblOrn.OutlineColor = System.Drawing.Color.Empty
        Me.lblOrn.ShadowColor = System.Drawing.Color.Empty
        Me.lblOrn.Size = New System.Drawing.Size(264, 26)
        Me.lblOrn.TabIndex = 7
        Me.lblOrn.Text = "monstermcGui"
        Me.lblOrn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblOrn.TextGradientColor = System.Drawing.Color.Empty
        Me.lblOrn.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblOrn.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblOrn.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblOrn.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepX0
        '
        Me.sepX0.BackColor = System.Drawing.Color.Transparent
        Me.sepX0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepX0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepX0.HoverColor = System.Drawing.Color.Empty
        Me.sepX0.LineColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.sepX0.LineColor2 = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.sepX0.Location = New System.Drawing.Point(24, 312)
        Me.sepX0.Name = "sepX0"
        Me.sepX0.OrnamentColor = System.Drawing.Color.Empty
        Me.sepX0.Size = New System.Drawing.Size(129, 14)
        Me.sepX0.Style = monstermcGuiDll.MSeparatorStyle.Wave
        Me.sepX0.TabIndex = 8
        Me.sepX0.TabStop = False
        Me.sepX0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepX0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepX0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepX0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepX1
        '
        Me.sepX1.BackColor = System.Drawing.Color.Transparent
        Me.sepX1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepX1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepX1.HoverColor = System.Drawing.Color.Empty
        Me.sepX1.LineColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.sepX1.LineColor2 = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.sepX1.Location = New System.Drawing.Point(159, 312)
        Me.sepX1.Name = "sepX1"
        Me.sepX1.OrnamentColor = System.Drawing.Color.Empty
        Me.sepX1.Size = New System.Drawing.Size(129, 14)
        Me.sepX1.Style = monstermcGuiDll.MSeparatorStyle.ZigZag
        Me.sepX1.TabIndex = 9
        Me.sepX1.TabStop = False
        Me.sepX1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepX1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepX1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepX1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepX2
        '
        Me.sepX2.BackColor = System.Drawing.Color.Transparent
        Me.sepX2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepX2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepX2.HoverColor = System.Drawing.Color.Empty
        Me.sepX2.LineColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.sepX2.LineColor2 = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.sepX2.Location = New System.Drawing.Point(24, 335)
        Me.sepX2.Name = "sepX2"
        Me.sepX2.OrnamentColor = System.Drawing.Color.Empty
        Me.sepX2.Size = New System.Drawing.Size(129, 14)
        Me.sepX2.Style = monstermcGuiDll.MSeparatorStyle.Glow
        Me.sepX2.TabIndex = 10
        Me.sepX2.TabStop = False
        Me.sepX2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepX2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepX2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepX2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepX3
        '
        Me.sepX3.BackColor = System.Drawing.Color.Transparent
        Me.sepX3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepX3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepX3.HoverColor = System.Drawing.Color.Empty
        Me.sepX3.LineColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.sepX3.LineColor2 = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.sepX3.Location = New System.Drawing.Point(159, 335)
        Me.sepX3.Name = "sepX3"
        Me.sepX3.OrnamentColor = System.Drawing.Color.Empty
        Me.sepX3.Size = New System.Drawing.Size(129, 14)
        Me.sepX3.Style = monstermcGuiDll.MSeparatorStyle.Tapered
        Me.sepX3.TabIndex = 11
        Me.sepX3.TabStop = False
        Me.sepX3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepX3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepX3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepX3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblFoot
        '
        Me.lblFoot.AnimationColor = System.Drawing.Color.Empty
        Me.lblFoot.BackGradientColor = System.Drawing.Color.Empty
        Me.lblFoot.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblFoot.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblFoot.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblFoot.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblFoot.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblFoot.GlowColor = System.Drawing.Color.Empty
        Me.lblFoot.HighlightColor = System.Drawing.Color.Empty
        Me.lblFoot.LineColor = System.Drawing.Color.Empty
        Me.lblFoot.LineGradientColor = System.Drawing.Color.Empty
        Me.lblFoot.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblFoot.Location = New System.Drawing.Point(14, 737)
        Me.lblFoot.Name = "lblFoot"
        Me.lblFoot.OutlineColor = System.Drawing.Color.Empty
        Me.lblFoot.ShadowColor = System.Drawing.Color.Empty
        Me.lblFoot.Size = New System.Drawing.Size(1234, 17)
        Me.lblFoot.TabIndex = 9
        Me.lblFoot.Text = "Designed with monstermcGui"
        Me.lblFoot.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblFoot.TextGradientColor = System.Drawing.Color.Empty
        Me.lblFoot.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblFoot.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblFoot.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblFoot.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'shadow
        '
        Me.shadow.CornerRadius = 14
        Me.shadow.OffsetY = 20
        Me.shadow.ShadowOpacity = 34
        Me.shadow.ShadowSize = 26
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
        'FormPrismShowcase
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1286, 797)
        Me.Controls.Add(Me.bg)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormPrismShowcase"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Prism Showcase"
        Me.bg.ResumeLayout(False)
        Me.header.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.cardIn.ResumeLayout(False)
        Me.cardDl.ResumeLayout(False)
        Me.cardSw.ResumeLayout(False)
        Me.cardProg.ResumeLayout(False)
        Me.cardGauge.ResumeLayout(False)
        Me.cardTimer.ResumeLayout(False)
        Me.grpPrefs.ResumeLayout(False)
        Me.cardAct.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents bg As monstermcGuiDll.MGradientPanel
    Friend WithEvents header As monstermcGuiDll.MPanel
    Friend WithEvents lblBrand As monstermcGuiDll.MLabel
    Friend WithEvents lnkA As monstermcGuiDll.MLinkLabel
    Friend WithEvents lnkB As monstermcGuiDll.MLinkLabel
    Friend WithEvents lnkC As monstermcGuiDll.MLinkLabel
    Friend WithEvents btnGetStarted As monstermcGuiDll.MGradientButton
    Friend WithEvents ctlBox As monstermcGuiDll.MControlBox
    Friend WithEvents pnlRoot As monstermcGuiDll.MContainer
    Friend WithEvents cardIn As monstermcGuiDll.MShadowPanel
    Friend WithEvents lblInT As monstermcGuiDll.MLabel
    Friend WithEvents sepIn As monstermcGuiDll.MHSeparator
    Friend WithEvents txtOutlined As monstermcGuiDll.MTextBox
    Friend WithEvents txtFilled As monstermcGuiDll.MTextBox
    Friend WithEvents txtUnderline As monstermcGuiDll.MTextBox
    Friend WithEvents txtSoft As monstermcGuiDll.MTextBox
    Friend WithEvents txtPass As monstermcGuiDll.MTextBox
    Friend WithEvents numAmount As monstermcGuiDll.MNumericUpDown
    Friend WithEvents cmbPlan As monstermcGuiDll.MComboBox
    Friend WithEvents dtpStart As monstermcGuiDll.MDateTimePicker
    Friend WithEvents btnSave As monstermcGuiDll.MGradientButton
    Friend WithEvents lblSaveHint As monstermcGuiDll.MLabel
    Friend WithEvents cardDl As monstermcGuiDll.MShadowPanel
    Friend WithEvents lblDlT As monstermcGuiDll.MLabel
    Friend WithEvents dlA As monstermcGuiDll.MDownloadButton
    Friend WithEvents dlB As monstermcGuiDll.MDownloadButton
    Friend WithEvents cardSw As monstermcGuiDll.MShadowPanel
    Friend WithEvents lblSwT As monstermcGuiDll.MLabel
    Friend WithEvents sepSw As monstermcGuiDll.MHSeparator
    Friend WithEvents lblSw0 As monstermcGuiDll.MLabel
    Friend WithEvents swS0 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblSw1 As monstermcGuiDll.MLabel
    Friend WithEvents swS1 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblSw2 As monstermcGuiDll.MLabel
    Friend WithEvents swS2 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblSw3 As monstermcGuiDll.MLabel
    Friend WithEvents swS3 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblSw4 As monstermcGuiDll.MLabel
    Friend WithEvents swS4 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblSw5 As monstermcGuiDll.MLabel
    Friend WithEvents swS5 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents sepSw2 As monstermcGuiDll.MHSeparator
    Friend WithEvents chkA As monstermcGuiDll.MCheckBox
    Friend WithEvents chkB As monstermcGuiDll.MCheckBox
    Friend WithEvents rdo0 As monstermcGuiDll.MRadioButton
    Friend WithEvents rdo1 As monstermcGuiDll.MRadioButton
    Friend WithEvents rdo2 As monstermcGuiDll.MRadioButton
    Friend WithEvents rdo3 As monstermcGuiDll.MRadioButton
    Friend WithEvents cardProg As monstermcGuiDll.MShadowPanel
    Friend WithEvents lblProgT As monstermcGuiDll.MLabel
    Friend WithEvents sepProg As monstermcGuiDll.MHSeparator
    Friend WithEvents pbStripe As monstermcGuiDll.MProgressBar
    Friend WithEvents pbValue As monstermcGuiDll.MProgressBar
    Friend WithEvents pbSeg As monstermcGuiDll.MProgressBar
    Friend WithEvents pbBusy As monstermcGuiDll.MProgressBar
    Friend WithEvents lblInd As monstermcGuiDll.MLabel
    Friend WithEvents ind0 As monstermcGuiDll.MProgressIndicator
    Friend WithEvents ind1 As monstermcGuiDll.MProgressIndicator
    Friend WithEvents ind2 As monstermcGuiDll.MProgressIndicator
    Friend WithEvents ind3 As monstermcGuiDll.MProgressIndicator
    Friend WithEvents ind4 As monstermcGuiDll.MProgressIndicator
    Friend WithEvents ind5 As monstermcGuiDll.MProgressIndicator
    Friend WithEvents sepProg2 As monstermcGuiDll.MHSeparator
    Friend WithEvents rateA As monstermcGuiDll.MRatingStar
    Friend WithEvents lblRate As monstermcGuiDll.MLabel
    Friend WithEvents cardGauge As monstermcGuiDll.MShadowPanel
    Friend WithEvents lblGaT As monstermcGuiDll.MLabel
    Friend WithEvents gaCpu As monstermcGuiDll.MRadialGauge
    Friend WithEvents gaRam As monstermcGuiDll.MRadialGauge
    Friend WithEvents tbVol As monstermcGuiDll.MTrackBar
    Friend WithEvents lblTb1 As monstermcGuiDll.MLabel
    Friend WithEvents lblTb2 As monstermcGuiDll.MLabel
    Friend WithEvents cardTimer As monstermcGuiDll.MShadowPanel
    Friend WithEvents lblTmT As monstermcGuiDll.MLabel
    Friend WithEvents tmFocus As monstermcGuiDll.MTimerDisplay
    Friend WithEvents grpPrefs As monstermcGuiDll.MGroupBox
    Friend WithEvents chkG1 As monstermcGuiDll.MCheckBox
    Friend WithEvents chkG2 As monstermcGuiDll.MCheckBox
    Friend WithEvents chkG3 As monstermcGuiDll.MCheckBox
    Friend WithEvents btnGroup As monstermcGuiDll.MGradientButton
    Friend WithEvents profile As monstermcGuiDll.MUserProfile
    Friend WithEvents cardAct As monstermcGuiDll.MShadowPanel
    Friend WithEvents lblAcT As monstermcGuiDll.MLabel
    Friend WithEvents hov0 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents hov1 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents hov2 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents hov3 As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents tile1 As monstermcGuiDll.MTileButton
    Friend WithEvents tile2 As monstermcGuiDll.MGradientTileButton
    Friend WithEvents lblOrn As monstermcGuiDll.MLabelPlus
    Friend WithEvents sepX0 As monstermcGuiDll.MHSeparator
    Friend WithEvents sepX1 As monstermcGuiDll.MHSeparator
    Friend WithEvents sepX2 As monstermcGuiDll.MHSeparator
    Friend WithEvents sepX3 As monstermcGuiDll.MHSeparator
    Friend WithEvents lblFoot As monstermcGuiDll.MLabel
    Friend WithEvents shadow As monstermcGuiDll.MShadowForm
    Friend WithEvents resizer As monstermcGuiDll.MResizeForm
    Friend WithEvents dragger As monstermcGuiDll.MDragControl
    Friend WithEvents closer As monstermcGuiDll.MCloseForm
End Class