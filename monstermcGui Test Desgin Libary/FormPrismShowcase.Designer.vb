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
        Me.bg.Controls.Add(Me.header)
        Me.bg.Controls.Add(Me.pnlRoot)
        Me.bg.BorderRadius = 0
        Me.bg.Dock = System.Windows.Forms.DockStyle.Fill
        Me.bg.EndColor = System.Drawing.Color.FromArgb(252, 240, 250)
        Me.bg.GradientAngle = 135.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Size = New System.Drawing.Size(1500, 920)
        Me.bg.StartColor = System.Drawing.Color.FromArgb(232, 236, 255)
        Me.bg.TabIndex = 0
        '
        'header
        '
        Me.header.Controls.Add(Me.lblBrand)
        Me.header.Controls.Add(Me.lnkA)
        Me.header.Controls.Add(Me.lnkB)
        Me.header.Controls.Add(Me.lnkC)
        Me.header.Controls.Add(Me.btnGetStarted)
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.BorderRadius = 0
        Me.header.BorderThickness = 0
        Me.header.Elevation = 2
        Me.header.FillColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.ShadowSize = 10
        Me.header.ShowShadow = True
        Me.header.Size = New System.Drawing.Size(1500, 60)
        Me.header.TabIndex = 0
        '
        'lblBrand
        '
        Me.lblBrand.AutoSize = False
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.lblBrand.Location = New System.Drawing.Point(24, 12)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Size = New System.Drawing.Size(260, 36)
        Me.lblBrand.TabIndex = 0
        Me.lblBrand.Text = "monstermcGui"
        Me.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblBrand.TextGradientColor = System.Drawing.Color.FromArgb(236, 72, 153)
        '
        'lnkA
        '
        Me.lnkA.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lnkA.LinkColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.lnkA.LinkHoverColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.lnkA.Location = New System.Drawing.Point(330, 18)
        Me.lnkA.Name = "lnkA"
        Me.lnkA.OpenUrlOnClick = False
        Me.lnkA.Size = New System.Drawing.Size(90, 26)
        Me.lnkA.TabIndex = 1
        Me.lnkA.Text = "Overview"
        Me.lnkA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lnkA.WholeTextLink = True
        '
        'lnkB
        '
        Me.lnkB.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lnkB.LinkColor = System.Drawing.Color.FromArgb(104, 112, 146)
        Me.lnkB.LinkHoverColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.lnkB.Location = New System.Drawing.Point(430, 18)
        Me.lnkB.Name = "lnkB"
        Me.lnkB.OpenUrlOnClick = False
        Me.lnkB.Size = New System.Drawing.Size(110, 26)
        Me.lnkB.TabIndex = 2
        Me.lnkB.Text = "Components"
        Me.lnkB.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lnkB.WholeTextLink = True
        '
        'lnkC
        '
        Me.lnkC.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lnkC.LinkColor = System.Drawing.Color.FromArgb(104, 112, 146)
        Me.lnkC.LinkHoverColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.lnkC.Location = New System.Drawing.Point(550, 18)
        Me.lnkC.Name = "lnkC"
        Me.lnkC.OpenUrlOnClick = False
        Me.lnkC.Size = New System.Drawing.Size(90, 26)
        Me.lnkC.TabIndex = 3
        Me.lnkC.Text = "Pricing"
        Me.lnkC.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lnkC.WholeTextLink = True
        '
        'btnGetStarted
        '
        Me.btnGetStarted.BorderRadius = 18
        Me.btnGetStarted.FillColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.btnGetStarted.FillColor2 = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.btnGetStarted.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnGetStarted.ForeColor = System.Drawing.Color.White
        Me.btnGetStarted.HoverColor = System.Drawing.Color.FromArgb(99, 90, 245)
        Me.btnGetStarted.HoverColor2 = System.Drawing.Color.FromArgb(246, 100, 170)
        Me.btnGetStarted.Location = New System.Drawing.Point(1200, 12)
        Me.btnGetStarted.Name = "btnGetStarted"
        Me.btnGetStarted.PressedColor = System.Drawing.Color.FromArgb(62, 54, 200)
        Me.btnGetStarted.PressedColor2 = System.Drawing.Color.FromArgb(200, 50, 130)
        Me.btnGetStarted.Size = New System.Drawing.Size(130, 36)
        Me.btnGetStarted.TabIndex = 4
        Me.btnGetStarted.Text = "Get started"
        '
        'ctlBox
        '
        Me.ctlBox.BoxStyle = monstermcGuiDll.MControlBoxStyle.Circles
        Me.ctlBox.Location = New System.Drawing.Point(1350, 10)
        Me.ctlBox.Name = "ctlBox"
        Me.ctlBox.ShowMaximize = False
        Me.ctlBox.Size = New System.Drawing.Size(140, 40)
        Me.ctlBox.TabIndex = 5
        '
        'pnlRoot
        '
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
        Me.pnlRoot.BorderRadius = 0
        Me.pnlRoot.FillColor = System.Drawing.Color.Transparent
        Me.pnlRoot.Location = New System.Drawing.Point(0, 64)
        Me.pnlRoot.Name = "pnlRoot"
        Me.pnlRoot.Size = New System.Drawing.Size(1500, 856)
        Me.pnlRoot.TabIndex = 1
        '
        'cardIn
        '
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
        Me.cardIn.BorderColor = System.Drawing.Color.FromArgb(228, 232, 246)
        Me.cardIn.BorderWidth = 1
        Me.cardIn.CornerRadius = 18
        Me.cardIn.FillColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.cardIn.Location = New System.Drawing.Point(8, 8)
        Me.cardIn.Name = "cardIn"
        Me.cardIn.Preset = monstermcGuiDll.MShadowPanelPreset.Card
        Me.cardIn.ShadowColor = System.Drawing.Color.FromArgb(60, 60, 140)
        Me.cardIn.ShadowOffsetY = 4
        Me.cardIn.ShadowOpacity = 22
        Me.cardIn.ShadowSize = 8
        Me.cardIn.ShadowSpread = 0
        Me.cardIn.Size = New System.Drawing.Size(364, 626)
        Me.cardIn.TabIndex = 0
        '
        'lblInT
        '
        Me.lblInT.AutoSize = False
        Me.lblInT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblInT.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.lblInT.Location = New System.Drawing.Point(28, 18)
        Me.lblInT.Name = "lblInT"
        Me.lblInT.Size = New System.Drawing.Size(300, 26)
        Me.lblInT.TabIndex = 0
        Me.lblInT.Text = "Inputs"
        Me.lblInT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sepIn
        '
        Me.sepIn.Location = New System.Drawing.Point(26, 50)
        Me.sepIn.Name = "sepIn"
        Me.sepIn.Size = New System.Drawing.Size(312, 10)
        Me.sepIn.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepIn.TabIndex = 1
        '
        'txtOutlined
        '
        Me.txtOutlined.CornerRadius = 10
        Me.txtOutlined.FocusGlow = True
        Me.txtOutlined.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtOutlined.LeftIcon = monstermcGuiDll.MTextIcon.User
        Me.txtOutlined.Location = New System.Drawing.Point(28, 62)
        Me.txtOutlined.Name = "txtOutlined"
        Me.txtOutlined.PlaceholderText = "Outlined  -  username"
        Me.txtOutlined.Preset = monstermcGuiDll.MTextBoxPreset.Light
        Me.txtOutlined.ShowClearButton = True
        Me.txtOutlined.Size = New System.Drawing.Size(308, 44)
        Me.txtOutlined.Style = monstermcGuiDll.MTextBoxStyle.Outlined
        Me.txtOutlined.TabIndex = 2
        '
        'txtFilled
        '
        Me.txtFilled.CornerRadius = 10
        Me.txtFilled.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtFilled.HelperText = "We never share your email"
        Me.txtFilled.LeftIcon = monstermcGuiDll.MTextIcon.Mail
        Me.txtFilled.Location = New System.Drawing.Point(28, 116)
        Me.txtFilled.Name = "txtFilled"
        Me.txtFilled.PlaceholderText = "Filled  -  email"
        Me.txtFilled.Preset = monstermcGuiDll.MTextBoxPreset.Light
        Me.txtFilled.Size = New System.Drawing.Size(308, 44)
        Me.txtFilled.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtFilled.TabIndex = 3
        '
        'txtUnderline
        '
        Me.txtUnderline.CornerRadius = 10
        Me.txtUnderline.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtUnderline.LeftIcon = monstermcGuiDll.MTextIcon.Phone
        Me.txtUnderline.Location = New System.Drawing.Point(28, 170)
        Me.txtUnderline.Name = "txtUnderline"
        Me.txtUnderline.PlaceholderText = "Underline  -  phone"
        Me.txtUnderline.Preset = monstermcGuiDll.MTextBoxPreset.Light
        Me.txtUnderline.Size = New System.Drawing.Size(308, 44)
        Me.txtUnderline.Style = monstermcGuiDll.MTextBoxStyle.Underline
        Me.txtUnderline.TabIndex = 4
        '
        'txtSoft
        '
        Me.txtSoft.CornerRadius = 10
        Me.txtSoft.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtSoft.LeftIcon = monstermcGuiDll.MTextIcon.Search
        Me.txtSoft.Location = New System.Drawing.Point(28, 224)
        Me.txtSoft.Name = "txtSoft"
        Me.txtSoft.PlaceholderText = "Soft  -  search"
        Me.txtSoft.Preset = monstermcGuiDll.MTextBoxPreset.Light
        Me.txtSoft.ShowClearButton = True
        Me.txtSoft.Size = New System.Drawing.Size(308, 44)
        Me.txtSoft.Style = monstermcGuiDll.MTextBoxStyle.Soft
        Me.txtSoft.TabIndex = 5
        '
        'txtPass
        '
        Me.txtPass.CornerRadius = 10
        Me.txtPass.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtPass.LeftIcon = monstermcGuiDll.MTextIcon.Lock
        Me.txtPass.Location = New System.Drawing.Point(28, 278)
        Me.txtPass.MaxLength = 24
        Me.txtPass.Name = "txtPass"
        Me.txtPass.PlaceholderText = "Password"
        Me.txtPass.Preset = monstermcGuiDll.MTextBoxPreset.Light
        Me.txtPass.ShowCounter = True
        Me.txtPass.ShowPasswordToggle = True
        Me.txtPass.Size = New System.Drawing.Size(308, 44)
        Me.txtPass.Style = monstermcGuiDll.MTextBoxStyle.Outlined
        Me.txtPass.TabIndex = 6
        Me.txtPass.UseSystemPasswordChar = True
        '
        'numAmount
        '
        Me.numAmount.ButtonLayout = monstermcGuiDll.MNumButtonLayout.Split
        Me.numAmount.ButtonShape = monstermcGuiDll.MNumButtonShape.Circle
        Me.numAmount.ButtonStyle = monstermcGuiDll.MNumButtonStyle.PlusMinus
        Me.numAmount.CornerRadius = 12
        Me.numAmount.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.numAmount.Increment = 25D
        Me.numAmount.Location = New System.Drawing.Point(28, 340)
        Me.numAmount.Maximum = 1000D
        Me.numAmount.Minimum = 0D
        Me.numAmount.Name = "numAmount"
        Me.numAmount.Prefix = "$ "
        Me.numAmount.Preset = monstermcGuiDll.MNumPreset.Light
        Me.numAmount.ShowProgress = True
        Me.numAmount.Size = New System.Drawing.Size(308, 44)
        Me.numAmount.TabIndex = 7
        Me.numAmount.Value = 250D
        '
        'cmbPlan
        '
        Me.cmbPlan.ArrowStyle = monstermcGuiDll.MComboArrow.Chevron
        Me.cmbPlan.BorderRadius = 10
        Me.cmbPlan.ComboStyle = monstermcGuiDll.MComboStyle.Filled
        Me.cmbPlan.DropDownAnimation = monstermcGuiDll.MDropAnimation.FadeSlide
        Me.cmbPlan.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cmbPlan.ItemsText = "Starter|Free forever" & vbLf & "Pro|Best for teams" & vbLf & "Studio|Unlimited seats"
        Me.cmbPlan.Location = New System.Drawing.Point(28, 396)
        Me.cmbPlan.Name = "cmbPlan"
        Me.cmbPlan.PlaceholderText = "Choose a plan"
        Me.cmbPlan.ShowAccentBar = True
        Me.cmbPlan.ShowDescriptions = True
        Me.cmbPlan.Size = New System.Drawing.Size(308, 44)
        Me.cmbPlan.TabIndex = 8
        '
        'dtpStart
        '
        Me.dtpStart.BorderRadius = 10
        Me.dtpStart.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dtpStart.Format = monstermcGuiDll.MDateFormat.LongDate
        Me.dtpStart.HighlightWeekends = True
        Me.dtpStart.Location = New System.Drawing.Point(28, 452)
        Me.dtpStart.Name = "dtpStart"
        Me.dtpStart.ShowIcon = True
        Me.dtpStart.ShowTodayButton = True
        Me.dtpStart.Size = New System.Drawing.Size(308, 44)
        Me.dtpStart.TabIndex = 9
        Me.dtpStart.Theme = monstermcGuiDll.MCalendarTheme.Blue
        Me.dtpStart.Value = New System.DateTime(2026, 12, 1, 0, 0, 0, 0)
        '
        'btnSave
        '
        Me.btnSave.BorderRadius = 12
        Me.btnSave.FillColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.btnSave.FillColor2 = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Bold)
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.HoverColor = System.Drawing.Color.FromArgb(99, 90, 245)
        Me.btnSave.HoverColor2 = System.Drawing.Color.FromArgb(246, 100, 170)
        Me.btnSave.Location = New System.Drawing.Point(28, 514)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.PressedColor = System.Drawing.Color.FromArgb(62, 54, 200)
        Me.btnSave.PressedColor2 = System.Drawing.Color.FromArgb(200, 50, 130)
        Me.btnSave.Size = New System.Drawing.Size(308, 48)
        Me.btnSave.TabIndex = 10
        Me.btnSave.Text = "Save changes"
        '
        'lblSaveHint
        '
        Me.lblSaveHint.AutoSize = False
        Me.lblSaveHint.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSaveHint.ForeColor = System.Drawing.Color.FromArgb(104, 112, 146)
        Me.lblSaveHint.Location = New System.Drawing.Point(28, 570)
        Me.lblSaveHint.Name = "lblSaveHint"
        Me.lblSaveHint.Size = New System.Drawing.Size(308, 22)
        Me.lblSaveHint.TabIndex = 11
        Me.lblSaveHint.Text = "Eight input styles from one library"
        Me.lblSaveHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cardDl
        '
        Me.cardDl.Controls.Add(Me.lblDlT)
        Me.cardDl.Controls.Add(Me.dlA)
        Me.cardDl.Controls.Add(Me.dlB)
        Me.cardDl.BorderColor = System.Drawing.Color.FromArgb(228, 232, 246)
        Me.cardDl.BorderWidth = 1
        Me.cardDl.CornerRadius = 18
        Me.cardDl.FillColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.cardDl.Location = New System.Drawing.Point(8, 634)
        Me.cardDl.Name = "cardDl"
        Me.cardDl.Preset = monstermcGuiDll.MShadowPanelPreset.Card
        Me.cardDl.ShadowColor = System.Drawing.Color.FromArgb(60, 60, 140)
        Me.cardDl.ShadowOffsetY = 4
        Me.cardDl.ShadowOpacity = 22
        Me.cardDl.ShadowSize = 8
        Me.cardDl.ShadowSpread = 0
        Me.cardDl.Size = New System.Drawing.Size(364, 212)
        Me.cardDl.TabIndex = 1
        '
        'lblDlT
        '
        Me.lblDlT.AutoSize = False
        Me.lblDlT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblDlT.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.lblDlT.Location = New System.Drawing.Point(28, 16)
        Me.lblDlT.Name = "lblDlT"
        Me.lblDlT.Size = New System.Drawing.Size(300, 26)
        Me.lblDlT.TabIndex = 0
        Me.lblDlT.Text = "Download buttons"
        Me.lblDlT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'dlA
        '
        Me.dlA.AnimatedStripes = True
        Me.dlA.CornerRadius = 12
        Me.dlA.Location = New System.Drawing.Point(28, 54)
        Me.dlA.Name = "dlA"
        Me.dlA.Preset = monstermcGuiDll.MDownloadPreset.Blue
        Me.dlA.ShowIcon = True
        Me.dlA.Size = New System.Drawing.Size(308, 50)
        Me.dlA.Style = monstermcGuiDll.MDownloadStyle.Bar
        Me.dlA.TabIndex = 1
        Me.dlA.TextIdle = "Download update"
        '
        'dlB
        '
        Me.dlB.CornerRadius = 25
        Me.dlB.Location = New System.Drawing.Point(28, 118)
        Me.dlB.Name = "dlB"
        Me.dlB.Preset = monstermcGuiDll.MDownloadPreset.Purple
        Me.dlB.ShowIcon = True
        Me.dlB.Size = New System.Drawing.Size(308, 50)
        Me.dlB.Style = monstermcGuiDll.MDownloadStyle.Fill
        Me.dlB.TabIndex = 2
        Me.dlB.TextIdle = "Get the full pack"
        '
        'cardSw
        '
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
        Me.cardSw.BorderColor = System.Drawing.Color.FromArgb(228, 232, 246)
        Me.cardSw.BorderWidth = 1
        Me.cardSw.CornerRadius = 18
        Me.cardSw.FillColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.cardSw.Location = New System.Drawing.Point(372, 8)
        Me.cardSw.Name = "cardSw"
        Me.cardSw.Preset = monstermcGuiDll.MShadowPanelPreset.Card
        Me.cardSw.ShadowColor = System.Drawing.Color.FromArgb(60, 60, 140)
        Me.cardSw.ShadowOffsetY = 4
        Me.cardSw.ShadowOpacity = 22
        Me.cardSw.ShadowSize = 8
        Me.cardSw.ShadowSpread = 0
        Me.cardSw.Size = New System.Drawing.Size(364, 446)
        Me.cardSw.TabIndex = 2
        '
        'lblSwT
        '
        Me.lblSwT.AutoSize = False
        Me.lblSwT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblSwT.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.lblSwT.Location = New System.Drawing.Point(28, 18)
        Me.lblSwT.Name = "lblSwT"
        Me.lblSwT.Size = New System.Drawing.Size(300, 26)
        Me.lblSwT.TabIndex = 0
        Me.lblSwT.Text = "Switches and choices"
        Me.lblSwT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sepSw
        '
        Me.sepSw.Location = New System.Drawing.Point(26, 50)
        Me.sepSw.Name = "sepSw"
        Me.sepSw.Size = New System.Drawing.Size(312, 10)
        Me.sepSw.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepSw.TabIndex = 1
        '
        'lblSw0
        '
        Me.lblSw0.AutoSize = False
        Me.lblSw0.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblSw0.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.lblSw0.Location = New System.Drawing.Point(28, 62)
        Me.lblSw0.Name = "lblSw0"
        Me.lblSw0.Size = New System.Drawing.Size(200, 28)
        Me.lblSw0.TabIndex = 2
        Me.lblSw0.Text = "iOS  -  Green"
        Me.lblSw0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swS0
        '
        Me.swS0.Checked = True
        Me.swS0.Location = New System.Drawing.Point(244, 62)
        Me.swS0.Name = "swS0"
        Me.swS0.Preset = monstermcGuiDll.MSwitchPreset.Green
        Me.swS0.Size = New System.Drawing.Size(92, 28)
        Me.swS0.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swS0.SwitchWidth = 58
        Me.swS0.TabIndex = 3
        Me.swS0.ThumbColorOff = System.Drawing.Color.White
        Me.swS0.TrackColorOff = System.Drawing.Color.FromArgb(205, 212, 235)
        '
        'lblSw1
        '
        Me.lblSw1.AutoSize = False
        Me.lblSw1.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblSw1.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.lblSw1.Location = New System.Drawing.Point(28, 100)
        Me.lblSw1.Name = "lblSw1"
        Me.lblSw1.Size = New System.Drawing.Size(200, 28)
        Me.lblSw1.TabIndex = 4
        Me.lblSw1.Text = "Material  -  Purple"
        Me.lblSw1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swS1
        '
        Me.swS1.Checked = False
        Me.swS1.Location = New System.Drawing.Point(244, 100)
        Me.swS1.Name = "swS1"
        Me.swS1.Preset = monstermcGuiDll.MSwitchPreset.Purple
        Me.swS1.Size = New System.Drawing.Size(92, 28)
        Me.swS1.Style = monstermcGuiDll.MSwitchStyle.Material
        Me.swS1.SwitchWidth = 58
        Me.swS1.TabIndex = 5
        Me.swS1.ThumbColorOff = System.Drawing.Color.White
        Me.swS1.TrackColorOff = System.Drawing.Color.FromArgb(205, 212, 235)
        '
        'lblSw2
        '
        Me.lblSw2.AutoSize = False
        Me.lblSw2.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblSw2.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.lblSw2.Location = New System.Drawing.Point(28, 138)
        Me.lblSw2.Name = "lblSw2"
        Me.lblSw2.Size = New System.Drawing.Size(200, 28)
        Me.lblSw2.TabIndex = 6
        Me.lblSw2.Text = "Ring  -  Pink"
        Me.lblSw2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swS2
        '
        Me.swS2.Checked = True
        Me.swS2.Location = New System.Drawing.Point(244, 138)
        Me.swS2.Name = "swS2"
        Me.swS2.Preset = monstermcGuiDll.MSwitchPreset.Pink
        Me.swS2.Size = New System.Drawing.Size(92, 28)
        Me.swS2.Style = monstermcGuiDll.MSwitchStyle.Ring
        Me.swS2.SwitchWidth = 58
        Me.swS2.TabIndex = 7
        Me.swS2.ThumbColorOff = System.Drawing.Color.White
        Me.swS2.TrackColorOff = System.Drawing.Color.FromArgb(205, 212, 235)
        '
        'lblSw3
        '
        Me.lblSw3.AutoSize = False
        Me.lblSw3.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblSw3.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.lblSw3.Location = New System.Drawing.Point(28, 176)
        Me.lblSw3.Name = "lblSw3"
        Me.lblSw3.Size = New System.Drawing.Size(200, 28)
        Me.lblSw3.TabIndex = 8
        Me.lblSw3.Text = "Square  -  Orange"
        Me.lblSw3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swS3
        '
        Me.swS3.Checked = False
        Me.swS3.Location = New System.Drawing.Point(244, 176)
        Me.swS3.Name = "swS3"
        Me.swS3.Preset = monstermcGuiDll.MSwitchPreset.Orange
        Me.swS3.Size = New System.Drawing.Size(92, 28)
        Me.swS3.Style = monstermcGuiDll.MSwitchStyle.Square
        Me.swS3.SwitchWidth = 58
        Me.swS3.TabIndex = 9
        Me.swS3.ThumbColorOff = System.Drawing.Color.White
        Me.swS3.TrackColorOff = System.Drawing.Color.FromArgb(205, 212, 235)
        '
        'lblSw4
        '
        Me.lblSw4.AutoSize = False
        Me.lblSw4.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblSw4.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.lblSw4.Location = New System.Drawing.Point(28, 214)
        Me.lblSw4.Name = "lblSw4"
        Me.lblSw4.Size = New System.Drawing.Size(200, 28)
        Me.lblSw4.TabIndex = 10
        Me.lblSw4.Text = "Outline  -  Blue"
        Me.lblSw4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swS4
        '
        Me.swS4.Checked = True
        Me.swS4.Location = New System.Drawing.Point(244, 214)
        Me.swS4.Name = "swS4"
        Me.swS4.Preset = monstermcGuiDll.MSwitchPreset.Blue
        Me.swS4.Size = New System.Drawing.Size(92, 28)
        Me.swS4.Style = monstermcGuiDll.MSwitchStyle.Outline
        Me.swS4.SwitchWidth = 58
        Me.swS4.TabIndex = 11
        Me.swS4.ThumbColorOff = System.Drawing.Color.White
        Me.swS4.TrackColorOff = System.Drawing.Color.FromArgb(205, 212, 235)
        '
        'lblSw5
        '
        Me.lblSw5.AutoSize = False
        Me.lblSw5.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblSw5.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.lblSw5.Location = New System.Drawing.Point(28, 252)
        Me.lblSw5.Name = "lblSw5"
        Me.lblSw5.Size = New System.Drawing.Size(200, 28)
        Me.lblSw5.TabIndex = 12
        Me.lblSw5.Text = "Neon  -  with text"
        Me.lblSw5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swS5
        '
        Me.swS5.Checked = False
        Me.swS5.Location = New System.Drawing.Point(244, 252)
        Me.swS5.Name = "swS5"
        Me.swS5.Preset = monstermcGuiDll.MSwitchPreset.Neon
        Me.swS5.ShowText = True
        Me.swS5.Size = New System.Drawing.Size(92, 28)
        Me.swS5.Style = monstermcGuiDll.MSwitchStyle.Neon
        Me.swS5.SwitchWidth = 66
        Me.swS5.TabIndex = 13
        Me.swS5.TextOff = "OFF"
        Me.swS5.TextOn = "ON"
        Me.swS5.ThumbColorOff = System.Drawing.Color.White
        Me.swS5.TrackColorOff = System.Drawing.Color.FromArgb(205, 212, 235)
        '
        'sepSw2
        '
        Me.sepSw2.Location = New System.Drawing.Point(26, 296)
        Me.sepSw2.Name = "sepSw2"
        Me.sepSw2.Size = New System.Drawing.Size(312, 10)
        Me.sepSw2.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepSw2.TabIndex = 14
        '
        'chkA
        '
        Me.chkA.BoxShape = monstermcGuiDll.MCheckShape.Rounded
        Me.chkA.Checked = True
        Me.chkA.CheckedColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.chkA.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.chkA.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.chkA.HoverHalo = True
        Me.chkA.Location = New System.Drawing.Point(28, 310)
        Me.chkA.Name = "chkA"
        Me.chkA.Size = New System.Drawing.Size(150, 26)
        Me.chkA.TabIndex = 15
        Me.chkA.Text = "Rounded box"
        '
        'chkB
        '
        Me.chkB.BoxShape = monstermcGuiDll.MCheckShape.Circle
        Me.chkB.Checked = True
        Me.chkB.CheckedColor = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.chkB.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.chkB.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.chkB.HoverHalo = True
        Me.chkB.Location = New System.Drawing.Point(188, 310)
        Me.chkB.Name = "chkB"
        Me.chkB.Size = New System.Drawing.Size(150, 26)
        Me.chkB.TabIndex = 16
        Me.chkB.Text = "Circle box"
        '
        'rdo0
        '
        Me.rdo0.Checked = True
        Me.rdo0.CheckedColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.rdo0.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rdo0.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.rdo0.GroupName = "grpStyle"
        Me.rdo0.Location = New System.Drawing.Point(28, 348)
        Me.rdo0.Name = "rdo0"
        Me.rdo0.RadioStyle = monstermcGuiDll.MRadioStyle.Dot
        Me.rdo0.ShowGlow = True
        Me.rdo0.Size = New System.Drawing.Size(150, 26)
        Me.rdo0.TabIndex = 17
        Me.rdo0.Text = "Dot style"
        '
        'rdo1
        '
        Me.rdo1.Checked = False
        Me.rdo1.CheckedColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.rdo1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rdo1.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.rdo1.GroupName = "grpStyle"
        Me.rdo1.Location = New System.Drawing.Point(188, 348)
        Me.rdo1.Name = "rdo1"
        Me.rdo1.RadioStyle = monstermcGuiDll.MRadioStyle.Ring
        Me.rdo1.ShowGlow = True
        Me.rdo1.Size = New System.Drawing.Size(150, 26)
        Me.rdo1.TabIndex = 18
        Me.rdo1.Text = "Ring style"
        '
        'rdo2
        '
        Me.rdo2.Checked = False
        Me.rdo2.CheckedColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.rdo2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rdo2.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.rdo2.GroupName = "grpStyle"
        Me.rdo2.Location = New System.Drawing.Point(28, 380)
        Me.rdo2.Name = "rdo2"
        Me.rdo2.RadioStyle = monstermcGuiDll.MRadioStyle.Square
        Me.rdo2.ShowGlow = True
        Me.rdo2.Size = New System.Drawing.Size(150, 26)
        Me.rdo2.TabIndex = 19
        Me.rdo2.Text = "Square style"
        '
        'rdo3
        '
        Me.rdo3.Checked = False
        Me.rdo3.CheckedColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.rdo3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rdo3.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.rdo3.GroupName = "grpStyle"
        Me.rdo3.Location = New System.Drawing.Point(188, 380)
        Me.rdo3.Name = "rdo3"
        Me.rdo3.RadioStyle = monstermcGuiDll.MRadioStyle.Tick
        Me.rdo3.ShowGlow = True
        Me.rdo3.Size = New System.Drawing.Size(150, 26)
        Me.rdo3.TabIndex = 20
        Me.rdo3.Text = "Tick style"
        '
        'cardProg
        '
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
        Me.cardProg.BorderColor = System.Drawing.Color.FromArgb(228, 232, 246)
        Me.cardProg.BorderWidth = 1
        Me.cardProg.CornerRadius = 18
        Me.cardProg.FillColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.cardProg.Location = New System.Drawing.Point(372, 454)
        Me.cardProg.Name = "cardProg"
        Me.cardProg.Preset = monstermcGuiDll.MShadowPanelPreset.Card
        Me.cardProg.ShadowColor = System.Drawing.Color.FromArgb(60, 60, 140)
        Me.cardProg.ShadowOffsetY = 4
        Me.cardProg.ShadowOpacity = 22
        Me.cardProg.ShadowSize = 8
        Me.cardProg.ShadowSpread = 0
        Me.cardProg.Size = New System.Drawing.Size(364, 392)
        Me.cardProg.TabIndex = 3
        '
        'lblProgT
        '
        Me.lblProgT.AutoSize = False
        Me.lblProgT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblProgT.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.lblProgT.Location = New System.Drawing.Point(28, 18)
        Me.lblProgT.Name = "lblProgT"
        Me.lblProgT.Size = New System.Drawing.Size(300, 26)
        Me.lblProgT.TabIndex = 0
        Me.lblProgT.Text = "Progress"
        Me.lblProgT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sepProg
        '
        Me.sepProg.Location = New System.Drawing.Point(26, 50)
        Me.sepProg.Name = "sepProg"
        Me.sepProg.Size = New System.Drawing.Size(312, 10)
        Me.sepProg.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepProg.TabIndex = 1
        '
        'pbStripe
        '
        Me.pbStripe.BarColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.pbStripe.BarGradientColor = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.pbStripe.BorderRadius = 12
        Me.pbStripe.Location = New System.Drawing.Point(28, 64)
        Me.pbStripe.Name = "pbStripe"
        Me.pbStripe.ShowText = True
        Me.pbStripe.Size = New System.Drawing.Size(308, 24)
        Me.pbStripe.Striped = True
        Me.pbStripe.StripesAnimated = True
        Me.pbStripe.TabIndex = 2
        Me.pbStripe.TrackColor = System.Drawing.Color.FromArgb(226, 230, 246)
        Me.pbStripe.Value = 72.0!
        '
        'pbValue
        '
        Me.pbValue.BorderRadius = 12
        Me.pbValue.ColorByValue = True
        Me.pbValue.Location = New System.Drawing.Point(28, 102)
        Me.pbValue.Name = "pbValue"
        Me.pbValue.ShowText = True
        Me.pbValue.Size = New System.Drawing.Size(308, 24)
        Me.pbValue.TabIndex = 3
        Me.pbValue.TrackColor = System.Drawing.Color.FromArgb(226, 230, 246)
        Me.pbValue.Value = 38.0!
        '
        'pbSeg
        '
        Me.pbSeg.BarColor = System.Drawing.Color.FromArgb(90, 230, 170)
        Me.pbSeg.BorderRadius = 6
        Me.pbSeg.Location = New System.Drawing.Point(28, 140)
        Me.pbSeg.Name = "pbSeg"
        Me.pbSeg.SegmentCount = 14
        Me.pbSeg.SegmentGap = 3
        Me.pbSeg.Size = New System.Drawing.Size(308, 24)
        Me.pbSeg.TabIndex = 4
        Me.pbSeg.TrackColor = System.Drawing.Color.FromArgb(226, 230, 246)
        Me.pbSeg.Value = 64.0!
        '
        'pbBusy
        '
        Me.pbBusy.BarColor = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.pbBusy.BorderRadius = 6
        Me.pbBusy.Indeterminate = True
        Me.pbBusy.Location = New System.Drawing.Point(28, 178)
        Me.pbBusy.Name = "pbBusy"
        Me.pbBusy.Size = New System.Drawing.Size(308, 12)
        Me.pbBusy.TabIndex = 5
        Me.pbBusy.TrackColor = System.Drawing.Color.FromArgb(226, 230, 246)
        '
        'lblInd
        '
        Me.lblInd.AutoSize = False
        Me.lblInd.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblInd.ForeColor = System.Drawing.Color.FromArgb(104, 112, 146)
        Me.lblInd.Location = New System.Drawing.Point(28, 208)
        Me.lblInd.Name = "lblInd"
        Me.lblInd.Size = New System.Drawing.Size(300, 20)
        Me.lblInd.TabIndex = 6
        Me.lblInd.Text = "Indicators"
        Me.lblInd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ind0
        '
        Me.ind0.Location = New System.Drawing.Point(28, 234)
        Me.ind0.Name = "ind0"
        Me.ind0.Preset = monstermcGuiDll.MIndicatorPreset.Blue
        Me.ind0.Running = True
        Me.ind0.Size = New System.Drawing.Size(46, 46)
        Me.ind0.Style = monstermcGuiDll.MIndicatorStyle.Arc
        Me.ind0.TabIndex = 7
        '
        'ind1
        '
        Me.ind1.Location = New System.Drawing.Point(80, 234)
        Me.ind1.Name = "ind1"
        Me.ind1.Preset = monstermcGuiDll.MIndicatorPreset.Purple
        Me.ind1.Running = True
        Me.ind1.Size = New System.Drawing.Size(46, 46)
        Me.ind1.Style = monstermcGuiDll.MIndicatorStyle.Dots
        Me.ind1.TabIndex = 8
        '
        'ind2
        '
        Me.ind2.Location = New System.Drawing.Point(132, 234)
        Me.ind2.Name = "ind2"
        Me.ind2.Preset = monstermcGuiDll.MIndicatorPreset.Neon
        Me.ind2.Running = True
        Me.ind2.Size = New System.Drawing.Size(46, 46)
        Me.ind2.Style = monstermcGuiDll.MIndicatorStyle.Orbit
        Me.ind2.TabIndex = 9
        '
        'ind3
        '
        Me.ind3.Location = New System.Drawing.Point(184, 234)
        Me.ind3.Name = "ind3"
        Me.ind3.Preset = monstermcGuiDll.MIndicatorPreset.Green
        Me.ind3.Running = True
        Me.ind3.Size = New System.Drawing.Size(46, 46)
        Me.ind3.Style = monstermcGuiDll.MIndicatorStyle.Wave
        Me.ind3.TabIndex = 10
        '
        'ind4
        '
        Me.ind4.Location = New System.Drawing.Point(236, 234)
        Me.ind4.Name = "ind4"
        Me.ind4.Preset = monstermcGuiDll.MIndicatorPreset.Orange
        Me.ind4.Running = True
        Me.ind4.Size = New System.Drawing.Size(46, 46)
        Me.ind4.Style = monstermcGuiDll.MIndicatorStyle.Bars
        Me.ind4.TabIndex = 11
        '
        'ind5
        '
        Me.ind5.Location = New System.Drawing.Point(288, 234)
        Me.ind5.Name = "ind5"
        Me.ind5.Preset = monstermcGuiDll.MIndicatorPreset.Red
        Me.ind5.Running = True
        Me.ind5.Size = New System.Drawing.Size(46, 46)
        Me.ind5.Style = monstermcGuiDll.MIndicatorStyle.Pulse
        Me.ind5.TabIndex = 12
        '
        'sepProg2
        '
        Me.sepProg2.Location = New System.Drawing.Point(26, 296)
        Me.sepProg2.Name = "sepProg2"
        Me.sepProg2.Size = New System.Drawing.Size(312, 10)
        Me.sepProg2.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepProg2.TabIndex = 13
        '
        'rateA
        '
        Me.rateA.EmptyColor = System.Drawing.Color.FromArgb(214, 220, 240)
        Me.rateA.FilledColor = System.Drawing.Color.FromArgb(255, 200, 70)
        Me.rateA.Location = New System.Drawing.Point(28, 312)
        Me.rateA.MaximumStars = 5
        Me.rateA.Name = "rateA"
        Me.rateA.ShowBorder = False
        Me.rateA.Size = New System.Drawing.Size(160, 28)
        Me.rateA.StarSize = 22
        Me.rateA.TabIndex = 14
        Me.rateA.Value = 4
        '
        'lblRate
        '
        Me.lblRate.AutoSize = False
        Me.lblRate.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblRate.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.lblRate.Location = New System.Drawing.Point(198, 312)
        Me.lblRate.Name = "lblRate"
        Me.lblRate.Size = New System.Drawing.Size(138, 28)
        Me.lblRate.TabIndex = 15
        Me.lblRate.Text = "4.0 / 5"
        Me.lblRate.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'cardGauge
        '
        Me.cardGauge.Controls.Add(Me.lblGaT)
        Me.cardGauge.Controls.Add(Me.gaCpu)
        Me.cardGauge.Controls.Add(Me.gaRam)
        Me.cardGauge.Controls.Add(Me.tbVol)
        Me.cardGauge.Controls.Add(Me.lblTb1)
        Me.cardGauge.Controls.Add(Me.lblTb2)
        Me.cardGauge.BorderColor = System.Drawing.Color.FromArgb(228, 232, 246)
        Me.cardGauge.BorderWidth = 1
        Me.cardGauge.CornerRadius = 18
        Me.cardGauge.FillColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.cardGauge.Location = New System.Drawing.Point(736, 8)
        Me.cardGauge.Name = "cardGauge"
        Me.cardGauge.Preset = monstermcGuiDll.MShadowPanelPreset.Card
        Me.cardGauge.ShadowColor = System.Drawing.Color.FromArgb(60, 60, 140)
        Me.cardGauge.ShadowOffsetY = 4
        Me.cardGauge.ShadowOpacity = 22
        Me.cardGauge.ShadowSize = 8
        Me.cardGauge.ShadowSpread = 0
        Me.cardGauge.Size = New System.Drawing.Size(364, 316)
        Me.cardGauge.TabIndex = 4
        '
        'lblGaT
        '
        Me.lblGaT.AutoSize = False
        Me.lblGaT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblGaT.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.lblGaT.Location = New System.Drawing.Point(28, 18)
        Me.lblGaT.Name = "lblGaT"
        Me.lblGaT.Size = New System.Drawing.Size(300, 26)
        Me.lblGaT.TabIndex = 0
        Me.lblGaT.Text = "Gauges and sliders"
        Me.lblGaT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'gaCpu
        '
        Me.gaCpu.Caption = "CPU"
        Me.gaCpu.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.gaCpu.Location = New System.Drawing.Point(24, 50)
        Me.gaCpu.Maximum = 100
        Me.gaCpu.Minimum = 0
        Me.gaCpu.Name = "gaCpu"
        Me.gaCpu.RoundCaps = True
        Me.gaCpu.SecondaryColor = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.gaCpu.ShowBackground = False
        Me.gaCpu.Size = New System.Drawing.Size(150, 150)
        Me.gaCpu.Suffix = " %"
        Me.gaCpu.TabIndex = 1
        Me.gaCpu.Thickness = 12
        Me.gaCpu.TrackColor = System.Drawing.Color.FromArgb(226, 230, 246)
        Me.gaCpu.Value = 58
        Me.gaCpu.ValueColor = System.Drawing.Color.FromArgb(79, 70, 229)
        '
        'gaRam
        '
        Me.gaRam.Caption = "Memory"
        Me.gaRam.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.gaRam.Location = New System.Drawing.Point(190, 50)
        Me.gaRam.Maximum = 100
        Me.gaRam.Minimum = 0
        Me.gaRam.Name = "gaRam"
        Me.gaRam.RoundCaps = True
        Me.gaRam.SecondaryColor = System.Drawing.Color.FromArgb(255, 90, 140)
        Me.gaRam.ShowBackground = False
        Me.gaRam.Size = New System.Drawing.Size(150, 150)
        Me.gaRam.Suffix = " %"
        Me.gaRam.TabIndex = 2
        Me.gaRam.Thickness = 12
        Me.gaRam.TrackColor = System.Drawing.Color.FromArgb(226, 230, 246)
        Me.gaRam.Value = 81
        Me.gaRam.ValueColor = System.Drawing.Color.FromArgb(255, 170, 70)
        '
        'tbVol
        '
        Me.tbVol.AccentColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.tbVol.FillColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.tbVol.FillColor2 = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.tbVol.Location = New System.Drawing.Point(28, 218)
        Me.tbVol.Maximum = 100
        Me.tbVol.Minimum = 0
        Me.tbVol.Name = "tbVol"
        Me.tbVol.Size = New System.Drawing.Size(308, 34)
        Me.tbVol.TabIndex = 3
        Me.tbVol.ThumbColor = System.Drawing.Color.White
        Me.tbVol.TrackColor = System.Drawing.Color.FromArgb(226, 230, 246)
        Me.tbVol.Value = 45
        '
        'lblTb1
        '
        Me.lblTb1.AutoSize = False
        Me.lblTb1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTb1.ForeColor = System.Drawing.Color.FromArgb(104, 112, 146)
        Me.lblTb1.Location = New System.Drawing.Point(28, 256)
        Me.lblTb1.Name = "lblTb1"
        Me.lblTb1.Size = New System.Drawing.Size(160, 20)
        Me.lblTb1.TabIndex = 4
        Me.lblTb1.Text = "Brightness"
        Me.lblTb1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblTb2
        '
        Me.lblTb2.AutoSize = False
        Me.lblTb2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTb2.ForeColor = System.Drawing.Color.FromArgb(104, 112, 146)
        Me.lblTb2.Location = New System.Drawing.Point(198, 256)
        Me.lblTb2.Name = "lblTb2"
        Me.lblTb2.Size = New System.Drawing.Size(138, 20)
        Me.lblTb2.TabIndex = 5
        Me.lblTb2.Text = "45 %"
        Me.lblTb2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'cardTimer
        '
        Me.cardTimer.Controls.Add(Me.lblTmT)
        Me.cardTimer.Controls.Add(Me.tmFocus)
        Me.cardTimer.BorderColor = System.Drawing.Color.FromArgb(228, 232, 246)
        Me.cardTimer.BorderWidth = 1
        Me.cardTimer.CornerRadius = 18
        Me.cardTimer.FillColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.cardTimer.Location = New System.Drawing.Point(736, 324)
        Me.cardTimer.Name = "cardTimer"
        Me.cardTimer.Preset = monstermcGuiDll.MShadowPanelPreset.Card
        Me.cardTimer.ShadowColor = System.Drawing.Color.FromArgb(60, 60, 140)
        Me.cardTimer.ShadowOffsetY = 4
        Me.cardTimer.ShadowOpacity = 22
        Me.cardTimer.ShadowSize = 8
        Me.cardTimer.ShadowSpread = 0
        Me.cardTimer.Size = New System.Drawing.Size(364, 266)
        Me.cardTimer.TabIndex = 5
        '
        'lblTmT
        '
        Me.lblTmT.AutoSize = False
        Me.lblTmT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTmT.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.lblTmT.Location = New System.Drawing.Point(28, 16)
        Me.lblTmT.Name = "lblTmT"
        Me.lblTmT.Size = New System.Drawing.Size(300, 26)
        Me.lblTmT.TabIndex = 0
        Me.lblTmT.Text = "Focus timer"
        Me.lblTmT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tmFocus
        '
        Me.tmFocus.AccentColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.tmFocus.AccentColor2 = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.tmFocus.BackColor = System.Drawing.Color.FromArgb(246, 247, 255)
        Me.tmFocus.Caption = "Deep work"
        Me.tmFocus.Duration = New System.TimeSpan(0, 0, 25, 0, 0)
        Me.tmFocus.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.tmFocus.Location = New System.Drawing.Point(32, 50)
        Me.tmFocus.Mode = monstermcGuiDll.MTimerMode.Countdown
        Me.tmFocus.Name = "tmFocus"
        Me.tmFocus.RingThickness = 10
        Me.tmFocus.ShowButtons = True
        Me.tmFocus.ShowGlow = True
        Me.tmFocus.Size = New System.Drawing.Size(300, 190)
        Me.tmFocus.TabIndex = 1
        Me.tmFocus.TimerStyle = monstermcGuiDll.MTimerStyle.Ring
        Me.tmFocus.TrackColor = System.Drawing.Color.FromArgb(226, 230, 246)
        '
        'grpPrefs
        '
        Me.grpPrefs.Controls.Add(Me.chkG1)
        Me.grpPrefs.Controls.Add(Me.chkG2)
        Me.grpPrefs.Controls.Add(Me.chkG3)
        Me.grpPrefs.Controls.Add(Me.btnGroup)
        Me.grpPrefs.ArrowColor = System.Drawing.Color.White
        Me.grpPrefs.BorderColor = System.Drawing.Color.FromArgb(214, 220, 240)
        Me.grpPrefs.BorderRadius = 16
        Me.grpPrefs.BorderThickness = 1
        Me.grpPrefs.Collapsible = True
        Me.grpPrefs.Expanded = True
        Me.grpPrefs.FillColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.grpPrefs.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.grpPrefs.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.grpPrefs.Location = New System.Drawing.Point(744, 594)
        Me.grpPrefs.Name = "grpPrefs"
        Me.grpPrefs.Size = New System.Drawing.Size(348, 240)
        Me.grpPrefs.TabIndex = 6
        Me.grpPrefs.Text = "Preferences"
        Me.grpPrefs.TitleAlignment = monstermcGuiDll.MTitleAlignment.Left
        Me.grpPrefs.TitleBackColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.grpPrefs.TitleColor = System.Drawing.Color.White
        Me.grpPrefs.TitleGradientColor = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.grpPrefs.TitleStyle = monstermcGuiDll.MGroupBoxStyle.Pill
        '
        'chkG1
        '
        Me.chkG1.Checked = True
        Me.chkG1.CheckedColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.chkG1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.chkG1.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.chkG1.Location = New System.Drawing.Point(20, 52)
        Me.chkG1.Name = "chkG1"
        Me.chkG1.Size = New System.Drawing.Size(300, 26)
        Me.chkG1.TabIndex = 0
        Me.chkG1.Text = "Show notifications"
        '
        'chkG2
        '
        Me.chkG2.Checked = False
        Me.chkG2.CheckedColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.chkG2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.chkG2.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.chkG2.Location = New System.Drawing.Point(20, 88)
        Me.chkG2.Name = "chkG2"
        Me.chkG2.Size = New System.Drawing.Size(300, 26)
        Me.chkG2.TabIndex = 1
        Me.chkG2.Text = "Sync across devices"
        '
        'chkG3
        '
        Me.chkG3.Checked = True
        Me.chkG3.CheckedColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.chkG3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.chkG3.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.chkG3.Location = New System.Drawing.Point(20, 124)
        Me.chkG3.Name = "chkG3"
        Me.chkG3.Size = New System.Drawing.Size(300, 26)
        Me.chkG3.TabIndex = 2
        Me.chkG3.Text = "Check for updates"
        '
        'btnGroup
        '
        Me.btnGroup.BorderRadius = 12
        Me.btnGroup.FillColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.btnGroup.FillColor2 = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.btnGroup.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnGroup.ForeColor = System.Drawing.Color.White
        Me.btnGroup.HoverColor = System.Drawing.Color.FromArgb(99, 90, 245)
        Me.btnGroup.HoverColor2 = System.Drawing.Color.FromArgb(246, 100, 170)
        Me.btnGroup.Location = New System.Drawing.Point(20, 170)
        Me.btnGroup.Name = "btnGroup"
        Me.btnGroup.PressedColor = System.Drawing.Color.FromArgb(62, 54, 200)
        Me.btnGroup.PressedColor2 = System.Drawing.Color.FromArgb(200, 50, 130)
        Me.btnGroup.Size = New System.Drawing.Size(308, 40)
        Me.btnGroup.TabIndex = 3
        Me.btnGroup.Text = "Apply"
        '
        'profile
        '
        Me.profile.Bio = "Product designer building calm, fast interfaces."
        Me.profile.Button1Text = "Follow"
        Me.profile.Button2Text = "Message"
        Me.profile.HeaderStyle = monstermcGuiDll.MProfileHeaderStyle.Wave
        Me.profile.Location = New System.Drawing.Point(1108, 12)
        Me.profile.Name = "profile"
        Me.profile.Preset = monstermcGuiDll.MProfilePreset.Light
        Me.profile.ShowButtons = True
        Me.profile.ShowProgress = True
        Me.profile.ShowStats = True
        Me.profile.ShowStatus = True
        Me.profile.ShowVerified = True
        Me.profile.Size = New System.Drawing.Size(348, 372)
        Me.profile.Stat1Label = "Posts"
        Me.profile.Stat1Value = "248"
        Me.profile.Stat2Label = "Followers"
        Me.profile.Stat2Value = "12.4k"
        Me.profile.Stat3Label = "Following"
        Me.profile.Stat3Value = "318"
        Me.profile.Status = monstermcGuiDll.MProfileStatus.Online
        Me.profile.Subtitle = "Lead designer  -  Amman"
        Me.profile.TabIndex = 7
        Me.profile.Text = "Layla Haddad"
        Me.profile.Value = 76
        '
        'cardAct
        '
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
        Me.cardAct.BorderColor = System.Drawing.Color.FromArgb(228, 232, 246)
        Me.cardAct.BorderWidth = 1
        Me.cardAct.CornerRadius = 18
        Me.cardAct.FillColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.cardAct.Location = New System.Drawing.Point(1100, 396)
        Me.cardAct.Name = "cardAct"
        Me.cardAct.Preset = monstermcGuiDll.MShadowPanelPreset.Card
        Me.cardAct.ShadowColor = System.Drawing.Color.FromArgb(60, 60, 140)
        Me.cardAct.ShadowOffsetY = 4
        Me.cardAct.ShadowOpacity = 22
        Me.cardAct.ShadowSize = 8
        Me.cardAct.ShadowSpread = 0
        Me.cardAct.Size = New System.Drawing.Size(364, 450)
        Me.cardAct.TabIndex = 8
        '
        'lblAcT
        '
        Me.lblAcT.AutoSize = False
        Me.lblAcT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblAcT.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.lblAcT.Location = New System.Drawing.Point(28, 16)
        Me.lblAcT.Name = "lblAcT"
        Me.lblAcT.Size = New System.Drawing.Size(300, 26)
        Me.lblAcT.TabIndex = 0
        Me.lblAcT.Text = "Buttons and text"
        Me.lblAcT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'hov0
        '
        Me.hov0.ColorHover = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.hov0.ColorNone = System.Drawing.Color.FromArgb(150, 158, 190)
        Me.hov0.CornerRadius = 10
        Me.hov0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.hov0.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.hov0.HoverEffect = monstermcGuiDll.MHoverEffectStyle.LineDraw
        Me.hov0.Location = New System.Drawing.Point(28, 58)
        Me.hov0.Name = "hov0"
        Me.hov0.Size = New System.Drawing.Size(150, 48)
        Me.hov0.TabIndex = 1
        Me.hov0.Text = "Line draw"
        Me.hov0.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'hov1
        '
        Me.hov1.ColorHover = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.hov1.ColorNone = System.Drawing.Color.FromArgb(150, 158, 190)
        Me.hov1.CornerRadius = 10
        Me.hov1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.hov1.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.hov1.HoverEffect = monstermcGuiDll.MHoverEffectStyle.Corners
        Me.hov1.Location = New System.Drawing.Point(186, 58)
        Me.hov1.Name = "hov1"
        Me.hov1.Size = New System.Drawing.Size(150, 48)
        Me.hov1.TabIndex = 2
        Me.hov1.Text = "Corners"
        Me.hov1.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'hov2
        '
        Me.hov2.ColorHover = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.hov2.ColorNone = System.Drawing.Color.FromArgb(150, 158, 190)
        Me.hov2.CornerRadius = 10
        Me.hov2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.hov2.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.hov2.HoverEffect = monstermcGuiDll.MHoverEffectStyle.SlideFill
        Me.hov2.Location = New System.Drawing.Point(28, 116)
        Me.hov2.Name = "hov2"
        Me.hov2.Size = New System.Drawing.Size(150, 48)
        Me.hov2.TabIndex = 3
        Me.hov2.Text = "Slide fill"
        Me.hov2.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'hov3
        '
        Me.hov3.ColorHover = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.hov3.ColorNone = System.Drawing.Color.FromArgb(150, 158, 190)
        Me.hov3.CornerRadius = 10
        Me.hov3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.hov3.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.hov3.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.hov3.Location = New System.Drawing.Point(186, 116)
        Me.hov3.Name = "hov3"
        Me.hov3.Size = New System.Drawing.Size(150, 48)
        Me.hov3.TabIndex = 4
        Me.hov3.Text = "Trace"
        Me.hov3.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        '
        'tile1
        '
        Me.tile1.BorderRadius = 14
        Me.tile1.CheckOnClick = True
        Me.tile1.CountBackColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.tile1.CountText = "12"
        Me.tile1.FillColor = System.Drawing.Color.FromArgb(240, 243, 252)
        Me.tile1.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.tile1.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.tile1.HoverColor = System.Drawing.Color.FromArgb(228, 233, 250)
        Me.tile1.Location = New System.Drawing.Point(28, 182)
        Me.tile1.Name = "tile1"
        Me.tile1.Size = New System.Drawing.Size(150, 110)
        Me.tile1.Subtitle = "12 new items"
        Me.tile1.SubtitleColor = System.Drawing.Color.FromArgb(104, 112, 146)
        Me.tile1.TabIndex = 5
        Me.tile1.Text = "Inbox"
        Me.tile1.TileSize = monstermcGuiDll.MTileSize.Custom
        '
        'tile2
        '
        Me.tile2.BorderRadius = 14
        Me.tile2.FillColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.tile2.FillColor2 = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.tile2.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.tile2.ForeColor = System.Drawing.Color.White
        Me.tile2.GradientAngle = 45.0!
        Me.tile2.HoverColor = System.Drawing.Color.FromArgb(99, 90, 245)
        Me.tile2.HoverColor2 = System.Drawing.Color.FromArgb(246, 100, 170)
        Me.tile2.Location = New System.Drawing.Point(186, 182)
        Me.tile2.Name = "tile2"
        Me.tile2.Size = New System.Drawing.Size(150, 110)
        Me.tile2.Subtitle = "Shared with you"
        Me.tile2.TabIndex = 6
        Me.tile2.Text = "Projects"
        Me.tile2.TileSize = monstermcGuiDll.MTileSize.Custom
        '
        'lblOrn
        '
        Me.lblOrn.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblOrn.ForeColor = System.Drawing.Color.FromArgb(24, 28, 54)
        Me.lblOrn.Location = New System.Drawing.Point(28, 312)
        Me.lblOrn.Name = "lblOrn"
        Me.lblOrn.OrnamentColor = System.Drawing.Color.FromArgb(255, 200, 70)
        Me.lblOrn.OrnamentStyle = monstermcGuiDll.MOrnament.Stars
        Me.lblOrn.Size = New System.Drawing.Size(308, 30)
        Me.lblOrn.TabIndex = 7
        Me.lblOrn.Text = "monstermcGui"
        Me.lblOrn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'sepX0
        '
        Me.sepX0.LineColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.sepX0.LineColor2 = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.sepX0.Location = New System.Drawing.Point(28, 360)
        Me.sepX0.Name = "sepX0"
        Me.sepX0.Size = New System.Drawing.Size(150, 16)
        Me.sepX0.Style = monstermcGuiDll.MSeparatorStyle.Wave
        Me.sepX0.TabIndex = 8
        '
        'sepX1
        '
        Me.sepX1.LineColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.sepX1.LineColor2 = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.sepX1.Location = New System.Drawing.Point(186, 360)
        Me.sepX1.Name = "sepX1"
        Me.sepX1.Size = New System.Drawing.Size(150, 16)
        Me.sepX1.Style = monstermcGuiDll.MSeparatorStyle.ZigZag
        Me.sepX1.TabIndex = 9
        '
        'sepX2
        '
        Me.sepX2.LineColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.sepX2.LineColor2 = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.sepX2.Location = New System.Drawing.Point(28, 386)
        Me.sepX2.Name = "sepX2"
        Me.sepX2.Size = New System.Drawing.Size(150, 16)
        Me.sepX2.Style = monstermcGuiDll.MSeparatorStyle.Glow
        Me.sepX2.TabIndex = 10
        '
        'sepX3
        '
        Me.sepX3.LineColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.sepX3.LineColor2 = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.sepX3.Location = New System.Drawing.Point(186, 386)
        Me.sepX3.Name = "sepX3"
        Me.sepX3.Size = New System.Drawing.Size(150, 16)
        Me.sepX3.Style = monstermcGuiDll.MSeparatorStyle.Tapered
        Me.sepX3.TabIndex = 11
        '
        'lblFoot
        '
        Me.lblFoot.AutoSize = False
        Me.lblFoot.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblFoot.ForeColor = System.Drawing.Color.FromArgb(140, 150, 185)
        Me.lblFoot.Location = New System.Drawing.Point(16, 850)
        Me.lblFoot.Name = "lblFoot"
        Me.lblFoot.Size = New System.Drawing.Size(1440, 20)
        Me.lblFoot.TabIndex = 9
        Me.lblFoot.Text = "Designed with monstermcGui"
        Me.lblFoot.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'shadow
        '
        Me.shadow.Target = Me
        Me.shadow.Preset = monstermcGuiDll.MShadowPreset.Floating
        Me.shadow.CornerRadius = 14
        Me.shadow.ShadowSize = 26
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
        'FormPrismShowcase
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(240, 243, 252)
        Me.ClientSize = New System.Drawing.Size(1500, 920)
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