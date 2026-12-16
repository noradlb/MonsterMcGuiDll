' monstermcGui Test Desgin Libary - Design 02: "Nova Dashboard"
' Built only with monstermcGui controls. Add a Form named FormNovaDashboard and replace its Designer file with this one.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormNovaDashboard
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
        Me.MFormThemePlus1 = New monstermcGuiDll.MFormThemePlus()
        Me.pnlRoot = New monstermcGuiDll.MContainer()
        Me.cardSide = New monstermcGuiDll.MContainer()
        Me.lblBrand = New monstermcGuiDll.MLabel()
        Me.lblBrandSub = New monstermcGuiDll.MLabel()
        Me.sepSide1 = New monstermcGuiDll.MHSeparator()
        Me.btnNavHome = New monstermcGuiDll.MGradientButton()
        Me.btnNavStats = New monstermcGuiDll.MGradientButton()
        Me.btnNavTeam = New monstermcGuiDll.MGradientButton()
        Me.btnNavFiles = New monstermcGuiDll.MGradientButton()
        Me.btnNavSet = New monstermcGuiDll.MGradientButton()
        Me.sepSide2 = New monstermcGuiDll.MHSeparator()
        Me.lblPlan = New monstermcGuiDll.MLabel()
        Me.barStorage = New monstermcGuiDll.MCircleProgressBar()
        Me.btnUpgrade = New monstermcGuiDll.MGradientButton()
        Me.txtSearch = New monstermcGuiDll.MTextBox()
        Me.lblUser = New monstermcGuiDll.MLabel()
        Me.lblRole = New monstermcGuiDll.MLabel()
        Me.btnNotify = New monstermcGuiDll.MGradientButton()
        Me.lblHello = New monstermcGuiDll.MLabel()
        Me.lblHelloSub = New monstermcGuiDll.MLabel()
        Me.cardStatA = New monstermcGuiDll.MContainer()
        Me.lblStatTA = New monstermcGuiDll.MLabel()
        Me.lblStatVA = New monstermcGuiDll.MLabel()
        Me.lblStatDA = New monstermcGuiDll.MLabel()
        Me.ringStatA = New monstermcGuiDll.MCircleProgressBar()
        Me.cardStatB = New monstermcGuiDll.MContainer()
        Me.lblStatTB = New monstermcGuiDll.MLabel()
        Me.lblStatVB = New monstermcGuiDll.MLabel()
        Me.lblStatDB = New monstermcGuiDll.MLabel()
        Me.ringStatB = New monstermcGuiDll.MCircleProgressBar()
        Me.cardStatC = New monstermcGuiDll.MContainer()
        Me.lblStatTC = New monstermcGuiDll.MLabel()
        Me.lblStatVC = New monstermcGuiDll.MLabel()
        Me.lblStatDC = New monstermcGuiDll.MLabel()
        Me.ringStatC = New monstermcGuiDll.MCircleProgressBar()
        Me.cardSet = New monstermcGuiDll.MContainer()
        Me.lblSetT = New monstermcGuiDll.MLabel()
        Me.sepSet = New monstermcGuiDll.MHSeparator()
        Me.lblSw0 = New monstermcGuiDll.MLabel()
        Me.swQuick0 = New monstermcGuiDll.MToggleSwitch()
        Me.lblSw1 = New monstermcGuiDll.MLabel()
        Me.swQuick1 = New monstermcGuiDll.MToggleSwitch()
        Me.lblSw2 = New monstermcGuiDll.MLabel()
        Me.swQuick2 = New monstermcGuiDll.MToggleSwitch()
        Me.lblSw3 = New monstermcGuiDll.MLabel()
        Me.swQuick3 = New monstermcGuiDll.MToggleSwitch()
        Me.lblSw4 = New monstermcGuiDll.MLabel()
        Me.swQuick4 = New monstermcGuiDll.MToggleSwitch()
        Me.cardAct = New monstermcGuiDll.MContainer()
        Me.lblActT = New monstermcGuiDll.MLabel()
        Me.sepAct = New monstermcGuiDll.MHSeparator()
        Me.txtProject = New monstermcGuiDll.MTextBox()
        Me.txtOwner = New monstermcGuiDll.MTextBox()
        Me.txtPassP = New monstermcGuiDll.MTextBox()
        Me.btnCreate = New monstermcGuiDll.MGradientButton()
        Me.lblActHint = New monstermcGuiDll.MLabel()
        Me.lblFoot = New monstermcGuiDll.MLabel()
        Me.MFormThemePlus1.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.cardSide.SuspendLayout()
        Me.cardStatA.SuspendLayout()
        Me.cardStatB.SuspendLayout()
        Me.cardStatC.SuspendLayout()
        Me.cardSet.SuspendLayout()
        Me.cardAct.SuspendLayout()
        Me.SuspendLayout()
        '
        'MFormThemePlus1
        '
        Me.MFormThemePlus1.Controls.Add(Me.pnlRoot)
        Me.MFormThemePlus1.Animate = True
        Me.MFormThemePlus1.BackColor = System.Drawing.Color.FromArgb(14, 16, 44)
        Me.MFormThemePlus1.Caption = "monstermcGui  |  Nova"
        Me.MFormThemePlus1.CornerRadius = 10
        Me.MFormThemePlus1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MFormThemePlus1.DoubleClickMaximize = False
        Me.MFormThemePlus1.FramePadding = 14
        Me.MFormThemePlus1.HeaderHeight = 46
        Me.MFormThemePlus1.Location = New System.Drawing.Point(0, 0)
        Me.MFormThemePlus1.Name = "MFormThemePlus1"
        Me.MFormThemePlus1.PlusStyle = monstermcGuiDll.MFormPlusStyle.Aurora
        Me.MFormThemePlus1.Resizable = False
        Me.MFormThemePlus1.RoundedWindow = True
        Me.MFormThemePlus1.ShowIcon = False
        Me.MFormThemePlus1.ShowIconSlot = False
        Me.MFormThemePlus1.ShowInnerPanel = False
        Me.MFormThemePlus1.ShowMaximizeButton = False
        Me.MFormThemePlus1.Size = New System.Drawing.Size(1040, 680)
        Me.MFormThemePlus1.TabIndex = 0
        Me.MFormThemePlus1.ThemeChildren = False
        Me.MFormThemePlus1.ThemeStyle = monstermcGuiDll.MFormThemeStyle.Midnight
        '
        'pnlRoot
        '
        Me.pnlRoot.Controls.Add(Me.cardSide)
        Me.pnlRoot.Controls.Add(Me.txtSearch)
        Me.pnlRoot.Controls.Add(Me.lblUser)
        Me.pnlRoot.Controls.Add(Me.lblRole)
        Me.pnlRoot.Controls.Add(Me.btnNotify)
        Me.pnlRoot.Controls.Add(Me.lblHello)
        Me.pnlRoot.Controls.Add(Me.lblHelloSub)
        Me.pnlRoot.Controls.Add(Me.cardStatA)
        Me.pnlRoot.Controls.Add(Me.cardStatB)
        Me.pnlRoot.Controls.Add(Me.cardStatC)
        Me.pnlRoot.Controls.Add(Me.cardSet)
        Me.pnlRoot.Controls.Add(Me.cardAct)
        Me.pnlRoot.Controls.Add(Me.lblFoot)
        Me.pnlRoot.BorderRadius = 0
        Me.pnlRoot.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRoot.FillColor = System.Drawing.Color.Transparent
        Me.pnlRoot.Location = New System.Drawing.Point(0, 0)
        Me.pnlRoot.Name = "pnlRoot"
        Me.pnlRoot.Size = New System.Drawing.Size(1040, 680)
        Me.pnlRoot.TabIndex = 0
        '
        'cardSide
        '
        Me.cardSide.Controls.Add(Me.lblBrand)
        Me.cardSide.Controls.Add(Me.lblBrandSub)
        Me.cardSide.Controls.Add(Me.sepSide1)
        Me.cardSide.Controls.Add(Me.btnNavHome)
        Me.cardSide.Controls.Add(Me.btnNavStats)
        Me.cardSide.Controls.Add(Me.btnNavTeam)
        Me.cardSide.Controls.Add(Me.btnNavFiles)
        Me.cardSide.Controls.Add(Me.btnNavSet)
        Me.cardSide.Controls.Add(Me.sepSide2)
        Me.cardSide.Controls.Add(Me.lblPlan)
        Me.cardSide.Controls.Add(Me.barStorage)
        Me.cardSide.Controls.Add(Me.btnUpgrade)
        Me.cardSide.BorderColor = System.Drawing.Color.FromArgb(70, 150, 160, 255)
        Me.cardSide.BorderRadius = 16
        Me.cardSide.FillColor = System.Drawing.Color.FromArgb(70, 12, 14, 40)
        Me.cardSide.Location = New System.Drawing.Point(16, 12)
        Me.cardSide.Name = "cardSide"
        Me.cardSide.Size = New System.Drawing.Size(210, 590)
        Me.cardSide.TabIndex = 0
        '
        'lblBrand
        '
        Me.lblBrand.AutoSize = False
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(235, 240, 255)
        Me.lblBrand.Location = New System.Drawing.Point(18, 16)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Size = New System.Drawing.Size(174, 34)
        Me.lblBrand.TabIndex = 0
        Me.lblBrand.Text = "NOVA"
        Me.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblBrandSub
        '
        Me.lblBrandSub.AutoSize = False
        Me.lblBrandSub.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(150, 165, 215)
        Me.lblBrandSub.Location = New System.Drawing.Point(18, 48)
        Me.lblBrandSub.Name = "lblBrandSub"
        Me.lblBrandSub.Size = New System.Drawing.Size(174, 20)
        Me.lblBrandSub.TabIndex = 1
        Me.lblBrandSub.Text = "control center"
        Me.lblBrandSub.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sepSide1
        '
        Me.sepSide1.Location = New System.Drawing.Point(16, 78)
        Me.sepSide1.Name = "sepSide1"
        Me.sepSide1.Size = New System.Drawing.Size(178, 10)
        Me.sepSide1.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepSide1.TabIndex = 2
        '
        'btnNavHome
        '
        Me.btnNavHome.BorderRadius = 12
        Me.btnNavHome.FillColor = System.Drawing.Color.FromArgb(110, 140, 255)
        Me.btnNavHome.FillColor2 = System.Drawing.Color.FromArgb(170, 100, 255)
        Me.btnNavHome.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnNavHome.ForeColor = System.Drawing.Color.White
        Me.btnNavHome.HoverColor = System.Drawing.Color.FromArgb(140, 165, 255)
        Me.btnNavHome.HoverColor2 = System.Drawing.Color.FromArgb(195, 130, 255)
        Me.btnNavHome.Location = New System.Drawing.Point(16, 96)
        Me.btnNavHome.Name = "btnNavHome"
        Me.btnNavHome.PressedColor = System.Drawing.Color.FromArgb(80, 110, 225)
        Me.btnNavHome.PressedColor2 = System.Drawing.Color.FromArgb(135, 75, 225)
        Me.btnNavHome.Size = New System.Drawing.Size(178, 40)
        Me.btnNavHome.TabIndex = 3
        Me.btnNavHome.Text = "Overview"
        '
        'btnNavStats
        '
        Me.btnNavStats.BorderRadius = 12
        Me.btnNavStats.FillColor = System.Drawing.Color.FromArgb(34, 38, 78)
        Me.btnNavStats.FillColor2 = System.Drawing.Color.FromArgb(26, 29, 62)
        Me.btnNavStats.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnNavStats.ForeColor = System.Drawing.Color.White
        Me.btnNavStats.HoverColor = System.Drawing.Color.FromArgb(52, 58, 110)
        Me.btnNavStats.HoverColor2 = System.Drawing.Color.FromArgb(40, 44, 90)
        Me.btnNavStats.Location = New System.Drawing.Point(16, 144)
        Me.btnNavStats.Name = "btnNavStats"
        Me.btnNavStats.PressedColor = System.Drawing.Color.FromArgb(24, 27, 58)
        Me.btnNavStats.PressedColor2 = System.Drawing.Color.FromArgb(20, 22, 48)
        Me.btnNavStats.Size = New System.Drawing.Size(178, 40)
        Me.btnNavStats.TabIndex = 4
        Me.btnNavStats.Text = "Analytics"
        '
        'btnNavTeam
        '
        Me.btnNavTeam.BorderRadius = 12
        Me.btnNavTeam.FillColor = System.Drawing.Color.FromArgb(34, 38, 78)
        Me.btnNavTeam.FillColor2 = System.Drawing.Color.FromArgb(26, 29, 62)
        Me.btnNavTeam.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnNavTeam.ForeColor = System.Drawing.Color.White
        Me.btnNavTeam.HoverColor = System.Drawing.Color.FromArgb(52, 58, 110)
        Me.btnNavTeam.HoverColor2 = System.Drawing.Color.FromArgb(40, 44, 90)
        Me.btnNavTeam.Location = New System.Drawing.Point(16, 192)
        Me.btnNavTeam.Name = "btnNavTeam"
        Me.btnNavTeam.PressedColor = System.Drawing.Color.FromArgb(24, 27, 58)
        Me.btnNavTeam.PressedColor2 = System.Drawing.Color.FromArgb(20, 22, 48)
        Me.btnNavTeam.Size = New System.Drawing.Size(178, 40)
        Me.btnNavTeam.TabIndex = 5
        Me.btnNavTeam.Text = "Team"
        '
        'btnNavFiles
        '
        Me.btnNavFiles.BorderRadius = 12
        Me.btnNavFiles.FillColor = System.Drawing.Color.FromArgb(34, 38, 78)
        Me.btnNavFiles.FillColor2 = System.Drawing.Color.FromArgb(26, 29, 62)
        Me.btnNavFiles.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnNavFiles.ForeColor = System.Drawing.Color.White
        Me.btnNavFiles.HoverColor = System.Drawing.Color.FromArgb(52, 58, 110)
        Me.btnNavFiles.HoverColor2 = System.Drawing.Color.FromArgb(40, 44, 90)
        Me.btnNavFiles.Location = New System.Drawing.Point(16, 240)
        Me.btnNavFiles.Name = "btnNavFiles"
        Me.btnNavFiles.PressedColor = System.Drawing.Color.FromArgb(24, 27, 58)
        Me.btnNavFiles.PressedColor2 = System.Drawing.Color.FromArgb(20, 22, 48)
        Me.btnNavFiles.Size = New System.Drawing.Size(178, 40)
        Me.btnNavFiles.TabIndex = 6
        Me.btnNavFiles.Text = "Files"
        '
        'btnNavSet
        '
        Me.btnNavSet.BorderRadius = 12
        Me.btnNavSet.FillColor = System.Drawing.Color.FromArgb(34, 38, 78)
        Me.btnNavSet.FillColor2 = System.Drawing.Color.FromArgb(26, 29, 62)
        Me.btnNavSet.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnNavSet.ForeColor = System.Drawing.Color.White
        Me.btnNavSet.HoverColor = System.Drawing.Color.FromArgb(52, 58, 110)
        Me.btnNavSet.HoverColor2 = System.Drawing.Color.FromArgb(40, 44, 90)
        Me.btnNavSet.Location = New System.Drawing.Point(16, 288)
        Me.btnNavSet.Name = "btnNavSet"
        Me.btnNavSet.PressedColor = System.Drawing.Color.FromArgb(24, 27, 58)
        Me.btnNavSet.PressedColor2 = System.Drawing.Color.FromArgb(20, 22, 48)
        Me.btnNavSet.Size = New System.Drawing.Size(178, 40)
        Me.btnNavSet.TabIndex = 7
        Me.btnNavSet.Text = "Settings"
        '
        'sepSide2
        '
        Me.sepSide2.Location = New System.Drawing.Point(16, 352)
        Me.sepSide2.Name = "sepSide2"
        Me.sepSide2.Size = New System.Drawing.Size(178, 10)
        Me.sepSide2.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepSide2.TabIndex = 8
        '
        'lblPlan
        '
        Me.lblPlan.AutoSize = False
        Me.lblPlan.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblPlan.ForeColor = System.Drawing.Color.FromArgb(150, 165, 215)
        Me.lblPlan.Location = New System.Drawing.Point(18, 368)
        Me.lblPlan.Name = "lblPlan"
        Me.lblPlan.Size = New System.Drawing.Size(174, 20)
        Me.lblPlan.TabIndex = 9
        Me.lblPlan.Text = "Storage used"
        Me.lblPlan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'barStorage
        '
        Me.barStorage.BarColor = System.Drawing.Color.FromArgb(90, 220, 200)
        Me.barStorage.BarGradientColor = System.Drawing.Color.FromArgb(110, 140, 255)
        Me.barStorage.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.barStorage.ForeColor = System.Drawing.Color.White
        Me.barStorage.Location = New System.Drawing.Point(59, 396)
        Me.barStorage.Name = "barStorage"
        Me.barStorage.ShowText = True
        Me.barStorage.Size = New System.Drawing.Size(92, 92)
        Me.barStorage.SubText = "of 50 GB"
        Me.barStorage.TabIndex = 10
        Me.barStorage.Thickness = 9
        Me.barStorage.TrackColor = System.Drawing.Color.FromArgb(40, 46, 96)
        Me.barStorage.Value = 68
        '
        'btnUpgrade
        '
        Me.btnUpgrade.BorderRadius = 12
        Me.btnUpgrade.FillColor = System.Drawing.Color.FromArgb(255, 150, 90)
        Me.btnUpgrade.FillColor2 = System.Drawing.Color.FromArgb(255, 90, 140)
        Me.btnUpgrade.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnUpgrade.ForeColor = System.Drawing.Color.White
        Me.btnUpgrade.HoverColor = System.Drawing.Color.FromArgb(255, 175, 120)
        Me.btnUpgrade.HoverColor2 = System.Drawing.Color.FromArgb(255, 115, 160)
        Me.btnUpgrade.Location = New System.Drawing.Point(16, 520)
        Me.btnUpgrade.Name = "btnUpgrade"
        Me.btnUpgrade.PressedColor = System.Drawing.Color.FromArgb(225, 120, 70)
        Me.btnUpgrade.PressedColor2 = System.Drawing.Color.FromArgb(225, 70, 115)
        Me.btnUpgrade.Size = New System.Drawing.Size(178, 44)
        Me.btnUpgrade.TabIndex = 11
        Me.btnUpgrade.Text = "Upgrade plan"
        '
        'txtSearch
        '
        Me.txtSearch.CornerRadius = 10
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtSearch.LeftIcon = monstermcGuiDll.MTextIcon.Search
        Me.txtSearch.Location = New System.Drawing.Point(242, 12)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.PlaceholderText = "Search anything..."
        Me.txtSearch.Preset = monstermcGuiDll.MTextBoxPreset.Dark
        Me.txtSearch.Size = New System.Drawing.Size(420, 40)
        Me.txtSearch.TabIndex = 1
        '
        'lblUser
        '
        Me.lblUser.AutoSize = False
        Me.lblUser.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblUser.ForeColor = System.Drawing.Color.FromArgb(235, 240, 255)
        Me.lblUser.Location = New System.Drawing.Point(760, 12)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Size = New System.Drawing.Size(150, 20)
        Me.lblUser.TabIndex = 2
        Me.lblUser.Text = "Alex Morgan"
        Me.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblRole
        '
        Me.lblRole.AutoSize = False
        Me.lblRole.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblRole.ForeColor = System.Drawing.Color.FromArgb(150, 165, 215)
        Me.lblRole.Location = New System.Drawing.Point(760, 32)
        Me.lblRole.Name = "lblRole"
        Me.lblRole.Size = New System.Drawing.Size(150, 18)
        Me.lblRole.TabIndex = 3
        Me.lblRole.Text = "Administrator"
        Me.lblRole.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'btnNotify
        '
        Me.btnNotify.BorderRadius = 12
        Me.btnNotify.FillColor = System.Drawing.Color.FromArgb(110, 140, 255)
        Me.btnNotify.FillColor2 = System.Drawing.Color.FromArgb(170, 100, 255)
        Me.btnNotify.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnNotify.ForeColor = System.Drawing.Color.White
        Me.btnNotify.HoverColor = System.Drawing.Color.FromArgb(140, 165, 255)
        Me.btnNotify.HoverColor2 = System.Drawing.Color.FromArgb(195, 130, 255)
        Me.btnNotify.Location = New System.Drawing.Point(922, 12)
        Me.btnNotify.Name = "btnNotify"
        Me.btnNotify.PressedColor = System.Drawing.Color.FromArgb(80, 110, 225)
        Me.btnNotify.PressedColor2 = System.Drawing.Color.FromArgb(135, 75, 225)
        Me.btnNotify.Size = New System.Drawing.Size(90, 40)
        Me.btnNotify.TabIndex = 4
        Me.btnNotify.Text = "Alerts"
        '
        'lblHello
        '
        Me.lblHello.AutoSize = False
        Me.lblHello.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblHello.ForeColor = System.Drawing.Color.FromArgb(235, 240, 255)
        Me.lblHello.Location = New System.Drawing.Point(242, 70)
        Me.lblHello.Name = "lblHello"
        Me.lblHello.Size = New System.Drawing.Size(500, 36)
        Me.lblHello.TabIndex = 5
        Me.lblHello.Text = "Good evening, Alex"
        Me.lblHello.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblHelloSub
        '
        Me.lblHelloSub.AutoSize = False
        Me.lblHelloSub.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblHelloSub.ForeColor = System.Drawing.Color.FromArgb(150, 165, 215)
        Me.lblHelloSub.Location = New System.Drawing.Point(242, 104)
        Me.lblHelloSub.Name = "lblHelloSub"
        Me.lblHelloSub.Size = New System.Drawing.Size(500, 22)
        Me.lblHelloSub.TabIndex = 6
        Me.lblHelloSub.Text = "Here is what is happening across your workspace today."
        Me.lblHelloSub.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cardStatA
        '
        Me.cardStatA.Controls.Add(Me.lblStatTA)
        Me.cardStatA.Controls.Add(Me.lblStatVA)
        Me.cardStatA.Controls.Add(Me.lblStatDA)
        Me.cardStatA.Controls.Add(Me.ringStatA)
        Me.cardStatA.BorderColor = System.Drawing.Color.FromArgb(70, 150, 160, 255)
        Me.cardStatA.BorderRadius = 16
        Me.cardStatA.FillColor = System.Drawing.Color.FromArgb(70, 12, 14, 40)
        Me.cardStatA.Location = New System.Drawing.Point(242, 140)
        Me.cardStatA.Name = "cardStatA"
        Me.cardStatA.Size = New System.Drawing.Size(244, 128)
        Me.cardStatA.TabIndex = 7
        '
        'lblStatTA
        '
        Me.lblStatTA.AutoSize = False
        Me.lblStatTA.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblStatTA.ForeColor = System.Drawing.Color.FromArgb(150, 165, 215)
        Me.lblStatTA.Location = New System.Drawing.Point(18, 18)
        Me.lblStatTA.Name = "lblStatTA"
        Me.lblStatTA.Size = New System.Drawing.Size(120, 20)
        Me.lblStatTA.TabIndex = 0
        Me.lblStatTA.Text = "Revenue"
        Me.lblStatTA.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblStatVA
        '
        Me.lblStatVA.AutoSize = False
        Me.lblStatVA.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold)
        Me.lblStatVA.ForeColor = System.Drawing.Color.FromArgb(235, 240, 255)
        Me.lblStatVA.Location = New System.Drawing.Point(18, 44)
        Me.lblStatVA.Name = "lblStatVA"
        Me.lblStatVA.Size = New System.Drawing.Size(128, 36)
        Me.lblStatVA.TabIndex = 1
        Me.lblStatVA.Text = "$ 48.2k"
        Me.lblStatVA.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblStatDA
        '
        Me.lblStatDA.AutoSize = False
        Me.lblStatDA.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStatDA.ForeColor = System.Drawing.Color.FromArgb(150, 165, 215)
        Me.lblStatDA.Location = New System.Drawing.Point(18, 84)
        Me.lblStatDA.Name = "lblStatDA"
        Me.lblStatDA.Size = New System.Drawing.Size(128, 20)
        Me.lblStatDA.TabIndex = 2
        Me.lblStatDA.Text = "vs last week"
        Me.lblStatDA.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ringStatA
        '
        Me.ringStatA.BarColor = System.Drawing.Color.FromArgb(110, 140, 255)
        Me.ringStatA.BarGradientColor = System.Drawing.Color.FromArgb(170, 100, 255)
        Me.ringStatA.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.ringStatA.ForeColor = System.Drawing.Color.White
        Me.ringStatA.Location = New System.Drawing.Point(136, 18)
        Me.ringStatA.Name = "ringStatA"
        Me.ringStatA.ShowText = True
        Me.ringStatA.Size = New System.Drawing.Size(92, 92)
        Me.ringStatA.SubText = ""
        Me.ringStatA.TabIndex = 3
        Me.ringStatA.Thickness = 9
        Me.ringStatA.TrackColor = System.Drawing.Color.FromArgb(40, 46, 96)
        Me.ringStatA.Value = 82
        '
        'cardStatB
        '
        Me.cardStatB.Controls.Add(Me.lblStatTB)
        Me.cardStatB.Controls.Add(Me.lblStatVB)
        Me.cardStatB.Controls.Add(Me.lblStatDB)
        Me.cardStatB.Controls.Add(Me.ringStatB)
        Me.cardStatB.BorderColor = System.Drawing.Color.FromArgb(70, 150, 160, 255)
        Me.cardStatB.BorderRadius = 16
        Me.cardStatB.FillColor = System.Drawing.Color.FromArgb(70, 12, 14, 40)
        Me.cardStatB.Location = New System.Drawing.Point(500, 140)
        Me.cardStatB.Name = "cardStatB"
        Me.cardStatB.Size = New System.Drawing.Size(244, 128)
        Me.cardStatB.TabIndex = 8
        '
        'lblStatTB
        '
        Me.lblStatTB.AutoSize = False
        Me.lblStatTB.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblStatTB.ForeColor = System.Drawing.Color.FromArgb(150, 165, 215)
        Me.lblStatTB.Location = New System.Drawing.Point(18, 18)
        Me.lblStatTB.Name = "lblStatTB"
        Me.lblStatTB.Size = New System.Drawing.Size(120, 20)
        Me.lblStatTB.TabIndex = 0
        Me.lblStatTB.Text = "Active users"
        Me.lblStatTB.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblStatVB
        '
        Me.lblStatVB.AutoSize = False
        Me.lblStatVB.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold)
        Me.lblStatVB.ForeColor = System.Drawing.Color.FromArgb(235, 240, 255)
        Me.lblStatVB.Location = New System.Drawing.Point(18, 44)
        Me.lblStatVB.Name = "lblStatVB"
        Me.lblStatVB.Size = New System.Drawing.Size(128, 36)
        Me.lblStatVB.TabIndex = 1
        Me.lblStatVB.Text = "12,480"
        Me.lblStatVB.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblStatDB
        '
        Me.lblStatDB.AutoSize = False
        Me.lblStatDB.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStatDB.ForeColor = System.Drawing.Color.FromArgb(150, 165, 215)
        Me.lblStatDB.Location = New System.Drawing.Point(18, 84)
        Me.lblStatDB.Name = "lblStatDB"
        Me.lblStatDB.Size = New System.Drawing.Size(128, 20)
        Me.lblStatDB.TabIndex = 2
        Me.lblStatDB.Text = "vs last week"
        Me.lblStatDB.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ringStatB
        '
        Me.ringStatB.BarColor = System.Drawing.Color.FromArgb(90, 220, 200)
        Me.ringStatB.BarGradientColor = System.Drawing.Color.FromArgb(110, 140, 255)
        Me.ringStatB.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.ringStatB.ForeColor = System.Drawing.Color.White
        Me.ringStatB.Location = New System.Drawing.Point(136, 18)
        Me.ringStatB.Name = "ringStatB"
        Me.ringStatB.ShowText = True
        Me.ringStatB.Size = New System.Drawing.Size(92, 92)
        Me.ringStatB.SubText = ""
        Me.ringStatB.TabIndex = 3
        Me.ringStatB.Thickness = 9
        Me.ringStatB.TrackColor = System.Drawing.Color.FromArgb(40, 46, 96)
        Me.ringStatB.Value = 64
        '
        'cardStatC
        '
        Me.cardStatC.Controls.Add(Me.lblStatTC)
        Me.cardStatC.Controls.Add(Me.lblStatVC)
        Me.cardStatC.Controls.Add(Me.lblStatDC)
        Me.cardStatC.Controls.Add(Me.ringStatC)
        Me.cardStatC.BorderColor = System.Drawing.Color.FromArgb(70, 150, 160, 255)
        Me.cardStatC.BorderRadius = 16
        Me.cardStatC.FillColor = System.Drawing.Color.FromArgb(70, 12, 14, 40)
        Me.cardStatC.Location = New System.Drawing.Point(758, 140)
        Me.cardStatC.Name = "cardStatC"
        Me.cardStatC.Size = New System.Drawing.Size(244, 128)
        Me.cardStatC.TabIndex = 9
        '
        'lblStatTC
        '
        Me.lblStatTC.AutoSize = False
        Me.lblStatTC.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblStatTC.ForeColor = System.Drawing.Color.FromArgb(150, 165, 215)
        Me.lblStatTC.Location = New System.Drawing.Point(18, 18)
        Me.lblStatTC.Name = "lblStatTC"
        Me.lblStatTC.Size = New System.Drawing.Size(120, 20)
        Me.lblStatTC.TabIndex = 0
        Me.lblStatTC.Text = "Conversion"
        Me.lblStatTC.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblStatVC
        '
        Me.lblStatVC.AutoSize = False
        Me.lblStatVC.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold)
        Me.lblStatVC.ForeColor = System.Drawing.Color.FromArgb(235, 240, 255)
        Me.lblStatVC.Location = New System.Drawing.Point(18, 44)
        Me.lblStatVC.Name = "lblStatVC"
        Me.lblStatVC.Size = New System.Drawing.Size(128, 36)
        Me.lblStatVC.TabIndex = 1
        Me.lblStatVC.Text = "3.8 %"
        Me.lblStatVC.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblStatDC
        '
        Me.lblStatDC.AutoSize = False
        Me.lblStatDC.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStatDC.ForeColor = System.Drawing.Color.FromArgb(150, 165, 215)
        Me.lblStatDC.Location = New System.Drawing.Point(18, 84)
        Me.lblStatDC.Name = "lblStatDC"
        Me.lblStatDC.Size = New System.Drawing.Size(128, 20)
        Me.lblStatDC.TabIndex = 2
        Me.lblStatDC.Text = "vs last week"
        Me.lblStatDC.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ringStatC
        '
        Me.ringStatC.BarColor = System.Drawing.Color.FromArgb(255, 150, 90)
        Me.ringStatC.BarGradientColor = System.Drawing.Color.FromArgb(255, 90, 140)
        Me.ringStatC.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.ringStatC.ForeColor = System.Drawing.Color.White
        Me.ringStatC.Location = New System.Drawing.Point(136, 18)
        Me.ringStatC.Name = "ringStatC"
        Me.ringStatC.ShowText = True
        Me.ringStatC.Size = New System.Drawing.Size(92, 92)
        Me.ringStatC.SubText = ""
        Me.ringStatC.TabIndex = 3
        Me.ringStatC.Thickness = 9
        Me.ringStatC.TrackColor = System.Drawing.Color.FromArgb(40, 46, 96)
        Me.ringStatC.Value = 47
        '
        'cardSet
        '
        Me.cardSet.Controls.Add(Me.lblSetT)
        Me.cardSet.Controls.Add(Me.sepSet)
        Me.cardSet.Controls.Add(Me.lblSw0)
        Me.cardSet.Controls.Add(Me.swQuick0)
        Me.cardSet.Controls.Add(Me.lblSw1)
        Me.cardSet.Controls.Add(Me.swQuick1)
        Me.cardSet.Controls.Add(Me.lblSw2)
        Me.cardSet.Controls.Add(Me.swQuick2)
        Me.cardSet.Controls.Add(Me.lblSw3)
        Me.cardSet.Controls.Add(Me.swQuick3)
        Me.cardSet.Controls.Add(Me.lblSw4)
        Me.cardSet.Controls.Add(Me.swQuick4)
        Me.cardSet.BorderColor = System.Drawing.Color.FromArgb(70, 150, 160, 255)
        Me.cardSet.BorderRadius = 16
        Me.cardSet.FillColor = System.Drawing.Color.FromArgb(70, 12, 14, 40)
        Me.cardSet.Location = New System.Drawing.Point(242, 284)
        Me.cardSet.Name = "cardSet"
        Me.cardSet.Size = New System.Drawing.Size(380, 318)
        Me.cardSet.TabIndex = 10
        '
        'lblSetT
        '
        Me.lblSetT.AutoSize = False
        Me.lblSetT.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblSetT.ForeColor = System.Drawing.Color.FromArgb(235, 240, 255)
        Me.lblSetT.Location = New System.Drawing.Point(20, 16)
        Me.lblSetT.Name = "lblSetT"
        Me.lblSetT.Size = New System.Drawing.Size(340, 26)
        Me.lblSetT.TabIndex = 0
        Me.lblSetT.Text = "Quick settings"
        Me.lblSetT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sepSet
        '
        Me.sepSet.Location = New System.Drawing.Point(18, 46)
        Me.sepSet.Name = "sepSet"
        Me.sepSet.Size = New System.Drawing.Size(344, 10)
        Me.sepSet.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepSet.TabIndex = 1
        '
        'lblSw0
        '
        Me.lblSw0.AutoSize = False
        Me.lblSw0.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblSw0.ForeColor = System.Drawing.Color.FromArgb(235, 240, 255)
        Me.lblSw0.Location = New System.Drawing.Point(20, 62)
        Me.lblSw0.Name = "lblSw0"
        Me.lblSw0.Size = New System.Drawing.Size(250, 26)
        Me.lblSw0.TabIndex = 2
        Me.lblSw0.Text = "Email notifications"
        Me.lblSw0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swQuick0
        '
        Me.swQuick0.Checked = True
        Me.swQuick0.Location = New System.Drawing.Point(310, 62)
        Me.swQuick0.Name = "swQuick0"
        Me.swQuick0.Size = New System.Drawing.Size(50, 26)
        Me.swQuick0.TabIndex = 3
        Me.swQuick0.TrackColorOff = System.Drawing.Color.FromArgb(60, 66, 118)
        Me.swQuick0.TrackColorOn = System.Drawing.Color.FromArgb(120, 140, 255)
        '
        'lblSw1
        '
        Me.lblSw1.AutoSize = False
        Me.lblSw1.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblSw1.ForeColor = System.Drawing.Color.FromArgb(235, 240, 255)
        Me.lblSw1.Location = New System.Drawing.Point(20, 112)
        Me.lblSw1.Name = "lblSw1"
        Me.lblSw1.Size = New System.Drawing.Size(250, 26)
        Me.lblSw1.TabIndex = 4
        Me.lblSw1.Text = "Two-factor sign in"
        Me.lblSw1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swQuick1
        '
        Me.swQuick1.Checked = True
        Me.swQuick1.Location = New System.Drawing.Point(310, 112)
        Me.swQuick1.Name = "swQuick1"
        Me.swQuick1.Size = New System.Drawing.Size(50, 26)
        Me.swQuick1.TabIndex = 5
        Me.swQuick1.TrackColorOff = System.Drawing.Color.FromArgb(60, 66, 118)
        Me.swQuick1.TrackColorOn = System.Drawing.Color.FromArgb(120, 140, 255)
        '
        'lblSw2
        '
        Me.lblSw2.AutoSize = False
        Me.lblSw2.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblSw2.ForeColor = System.Drawing.Color.FromArgb(235, 240, 255)
        Me.lblSw2.Location = New System.Drawing.Point(20, 162)
        Me.lblSw2.Name = "lblSw2"
        Me.lblSw2.Size = New System.Drawing.Size(250, 26)
        Me.lblSw2.TabIndex = 6
        Me.lblSw2.Text = "Dark appearance"
        Me.lblSw2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swQuick2
        '
        Me.swQuick2.Checked = True
        Me.swQuick2.Location = New System.Drawing.Point(310, 162)
        Me.swQuick2.Name = "swQuick2"
        Me.swQuick2.Size = New System.Drawing.Size(50, 26)
        Me.swQuick2.TabIndex = 7
        Me.swQuick2.TrackColorOff = System.Drawing.Color.FromArgb(60, 66, 118)
        Me.swQuick2.TrackColorOn = System.Drawing.Color.FromArgb(120, 140, 255)
        '
        'lblSw3
        '
        Me.lblSw3.AutoSize = False
        Me.lblSw3.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblSw3.ForeColor = System.Drawing.Color.FromArgb(235, 240, 255)
        Me.lblSw3.Location = New System.Drawing.Point(20, 212)
        Me.lblSw3.Name = "lblSw3"
        Me.lblSw3.Size = New System.Drawing.Size(250, 26)
        Me.lblSw3.TabIndex = 8
        Me.lblSw3.Text = "Auto backup"
        Me.lblSw3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swQuick3
        '
        Me.swQuick3.Checked = False
        Me.swQuick3.Location = New System.Drawing.Point(310, 212)
        Me.swQuick3.Name = "swQuick3"
        Me.swQuick3.Size = New System.Drawing.Size(50, 26)
        Me.swQuick3.TabIndex = 9
        Me.swQuick3.TrackColorOff = System.Drawing.Color.FromArgb(60, 66, 118)
        Me.swQuick3.TrackColorOn = System.Drawing.Color.FromArgb(120, 140, 255)
        '
        'lblSw4
        '
        Me.lblSw4.AutoSize = False
        Me.lblSw4.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblSw4.ForeColor = System.Drawing.Color.FromArgb(235, 240, 255)
        Me.lblSw4.Location = New System.Drawing.Point(20, 262)
        Me.lblSw4.Name = "lblSw4"
        Me.lblSw4.Size = New System.Drawing.Size(250, 26)
        Me.lblSw4.TabIndex = 10
        Me.lblSw4.Text = "Share usage data"
        Me.lblSw4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swQuick4
        '
        Me.swQuick4.Checked = False
        Me.swQuick4.Location = New System.Drawing.Point(310, 262)
        Me.swQuick4.Name = "swQuick4"
        Me.swQuick4.Size = New System.Drawing.Size(50, 26)
        Me.swQuick4.TabIndex = 11
        Me.swQuick4.TrackColorOff = System.Drawing.Color.FromArgb(60, 66, 118)
        Me.swQuick4.TrackColorOn = System.Drawing.Color.FromArgb(120, 140, 255)
        '
        'cardAct
        '
        Me.cardAct.Controls.Add(Me.lblActT)
        Me.cardAct.Controls.Add(Me.sepAct)
        Me.cardAct.Controls.Add(Me.txtProject)
        Me.cardAct.Controls.Add(Me.txtOwner)
        Me.cardAct.Controls.Add(Me.txtPassP)
        Me.cardAct.Controls.Add(Me.btnCreate)
        Me.cardAct.Controls.Add(Me.lblActHint)
        Me.cardAct.BorderColor = System.Drawing.Color.FromArgb(70, 150, 160, 255)
        Me.cardAct.BorderRadius = 16
        Me.cardAct.FillColor = System.Drawing.Color.FromArgb(70, 12, 14, 40)
        Me.cardAct.Location = New System.Drawing.Point(638, 284)
        Me.cardAct.Name = "cardAct"
        Me.cardAct.Size = New System.Drawing.Size(374, 318)
        Me.cardAct.TabIndex = 11
        '
        'lblActT
        '
        Me.lblActT.AutoSize = False
        Me.lblActT.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblActT.ForeColor = System.Drawing.Color.FromArgb(235, 240, 255)
        Me.lblActT.Location = New System.Drawing.Point(20, 16)
        Me.lblActT.Name = "lblActT"
        Me.lblActT.Size = New System.Drawing.Size(330, 26)
        Me.lblActT.TabIndex = 0
        Me.lblActT.Text = "Create a project"
        Me.lblActT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sepAct
        '
        Me.sepAct.Location = New System.Drawing.Point(18, 46)
        Me.sepAct.Name = "sepAct"
        Me.sepAct.Size = New System.Drawing.Size(338, 10)
        Me.sepAct.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepAct.TabIndex = 1
        '
        'txtProject
        '
        Me.txtProject.CornerRadius = 10
        Me.txtProject.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtProject.LeftIcon = monstermcGuiDll.MTextIcon.Edit
        Me.txtProject.Location = New System.Drawing.Point(20, 62)
        Me.txtProject.Name = "txtProject"
        Me.txtProject.PlaceholderText = "Project name"
        Me.txtProject.Preset = monstermcGuiDll.MTextBoxPreset.Dark
        Me.txtProject.Size = New System.Drawing.Size(334, 40)
        Me.txtProject.TabIndex = 2
        '
        'txtOwner
        '
        Me.txtOwner.CornerRadius = 10
        Me.txtOwner.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtOwner.LeftIcon = monstermcGuiDll.MTextIcon.Mail
        Me.txtOwner.Location = New System.Drawing.Point(20, 112)
        Me.txtOwner.Name = "txtOwner"
        Me.txtOwner.PlaceholderText = "Owner email"
        Me.txtOwner.Preset = monstermcGuiDll.MTextBoxPreset.Dark
        Me.txtOwner.Size = New System.Drawing.Size(334, 40)
        Me.txtOwner.TabIndex = 3
        '
        'txtPassP
        '
        Me.txtPassP.CornerRadius = 10
        Me.txtPassP.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtPassP.LeftIcon = monstermcGuiDll.MTextIcon.Key
        Me.txtPassP.Location = New System.Drawing.Point(20, 162)
        Me.txtPassP.Name = "txtPassP"
        Me.txtPassP.PlaceholderText = "Access key"
        Me.txtPassP.Preset = monstermcGuiDll.MTextBoxPreset.Dark
        Me.txtPassP.ShowPasswordToggle = True
        Me.txtPassP.Size = New System.Drawing.Size(334, 40)
        Me.txtPassP.TabIndex = 4
        Me.txtPassP.UseSystemPasswordChar = True
        '
        'btnCreate
        '
        Me.btnCreate.BorderRadius = 12
        Me.btnCreate.FillColor = System.Drawing.Color.FromArgb(110, 140, 255)
        Me.btnCreate.FillColor2 = System.Drawing.Color.FromArgb(170, 100, 255)
        Me.btnCreate.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnCreate.ForeColor = System.Drawing.Color.White
        Me.btnCreate.HoverColor = System.Drawing.Color.FromArgb(140, 165, 255)
        Me.btnCreate.HoverColor2 = System.Drawing.Color.FromArgb(195, 130, 255)
        Me.btnCreate.Location = New System.Drawing.Point(20, 226)
        Me.btnCreate.Name = "btnCreate"
        Me.btnCreate.PressedColor = System.Drawing.Color.FromArgb(80, 110, 225)
        Me.btnCreate.PressedColor2 = System.Drawing.Color.FromArgb(135, 75, 225)
        Me.btnCreate.Size = New System.Drawing.Size(334, 46)
        Me.btnCreate.TabIndex = 5
        Me.btnCreate.Text = "Create project"
        '
        'lblActHint
        '
        Me.lblActHint.AutoSize = False
        Me.lblActHint.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblActHint.ForeColor = System.Drawing.Color.FromArgb(150, 165, 215)
        Me.lblActHint.Location = New System.Drawing.Point(20, 280)
        Me.lblActHint.Name = "lblActHint"
        Me.lblActHint.Size = New System.Drawing.Size(334, 22)
        Me.lblActHint.TabIndex = 6
        Me.lblActHint.Text = "Projects are private until you share them."
        Me.lblActHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblFoot
        '
        Me.lblFoot.AutoSize = False
        Me.lblFoot.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblFoot.ForeColor = System.Drawing.Color.FromArgb(120, 135, 185)
        Me.lblFoot.Location = New System.Drawing.Point(242, 610)
        Me.lblFoot.Name = "lblFoot"
        Me.lblFoot.Size = New System.Drawing.Size(770, 20)
        Me.lblFoot.TabIndex = 12
        Me.lblFoot.Text = "Designed with monstermcGui"
        Me.lblFoot.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'FormNovaDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(14, 16, 44)
        Me.ClientSize = New System.Drawing.Size(1040, 680)
        Me.Controls.Add(Me.MFormThemePlus1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormNovaDashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Nova Dashboard"
        Me.MFormThemePlus1.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.cardSide.ResumeLayout(False)
        Me.cardStatA.ResumeLayout(False)
        Me.cardStatB.ResumeLayout(False)
        Me.cardStatC.ResumeLayout(False)
        Me.cardSet.ResumeLayout(False)
        Me.cardAct.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents MFormThemePlus1 As monstermcGuiDll.MFormThemePlus
    Friend WithEvents pnlRoot As monstermcGuiDll.MContainer
    Friend WithEvents cardSide As monstermcGuiDll.MContainer
    Friend WithEvents lblBrand As monstermcGuiDll.MLabel
    Friend WithEvents lblBrandSub As monstermcGuiDll.MLabel
    Friend WithEvents sepSide1 As monstermcGuiDll.MHSeparator
    Friend WithEvents btnNavHome As monstermcGuiDll.MGradientButton
    Friend WithEvents btnNavStats As monstermcGuiDll.MGradientButton
    Friend WithEvents btnNavTeam As monstermcGuiDll.MGradientButton
    Friend WithEvents btnNavFiles As monstermcGuiDll.MGradientButton
    Friend WithEvents btnNavSet As monstermcGuiDll.MGradientButton
    Friend WithEvents sepSide2 As monstermcGuiDll.MHSeparator
    Friend WithEvents lblPlan As monstermcGuiDll.MLabel
    Friend WithEvents barStorage As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents btnUpgrade As monstermcGuiDll.MGradientButton
    Friend WithEvents txtSearch As monstermcGuiDll.MTextBox
    Friend WithEvents lblUser As monstermcGuiDll.MLabel
    Friend WithEvents lblRole As monstermcGuiDll.MLabel
    Friend WithEvents btnNotify As monstermcGuiDll.MGradientButton
    Friend WithEvents lblHello As monstermcGuiDll.MLabel
    Friend WithEvents lblHelloSub As monstermcGuiDll.MLabel
    Friend WithEvents cardStatA As monstermcGuiDll.MContainer
    Friend WithEvents lblStatTA As monstermcGuiDll.MLabel
    Friend WithEvents lblStatVA As monstermcGuiDll.MLabel
    Friend WithEvents lblStatDA As monstermcGuiDll.MLabel
    Friend WithEvents ringStatA As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents cardStatB As monstermcGuiDll.MContainer
    Friend WithEvents lblStatTB As monstermcGuiDll.MLabel
    Friend WithEvents lblStatVB As monstermcGuiDll.MLabel
    Friend WithEvents lblStatDB As monstermcGuiDll.MLabel
    Friend WithEvents ringStatB As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents cardStatC As monstermcGuiDll.MContainer
    Friend WithEvents lblStatTC As monstermcGuiDll.MLabel
    Friend WithEvents lblStatVC As monstermcGuiDll.MLabel
    Friend WithEvents lblStatDC As monstermcGuiDll.MLabel
    Friend WithEvents ringStatC As monstermcGuiDll.MCircleProgressBar
    Friend WithEvents cardSet As monstermcGuiDll.MContainer
    Friend WithEvents lblSetT As monstermcGuiDll.MLabel
    Friend WithEvents sepSet As monstermcGuiDll.MHSeparator
    Friend WithEvents lblSw0 As monstermcGuiDll.MLabel
    Friend WithEvents swQuick0 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblSw1 As monstermcGuiDll.MLabel
    Friend WithEvents swQuick1 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblSw2 As monstermcGuiDll.MLabel
    Friend WithEvents swQuick2 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblSw3 As monstermcGuiDll.MLabel
    Friend WithEvents swQuick3 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblSw4 As monstermcGuiDll.MLabel
    Friend WithEvents swQuick4 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents cardAct As monstermcGuiDll.MContainer
    Friend WithEvents lblActT As monstermcGuiDll.MLabel
    Friend WithEvents sepAct As monstermcGuiDll.MHSeparator
    Friend WithEvents txtProject As monstermcGuiDll.MTextBox
    Friend WithEvents txtOwner As monstermcGuiDll.MTextBox
    Friend WithEvents txtPassP As monstermcGuiDll.MTextBox
    Friend WithEvents btnCreate As monstermcGuiDll.MGradientButton
    Friend WithEvents lblActHint As monstermcGuiDll.MLabel
    Friend WithEvents lblFoot As monstermcGuiDll.MLabel
End Class