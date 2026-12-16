' monstermcGui Test Desgin Libary - Design 10: "Lumina Walls" (dark, frameless, no theme frame)
' Window chrome is built from standalone components: MGradientPanel + MPanel header + MControlBox + MShadowForm + MResizeForm + MDragControl + MCloseForm.
' Add a Form named FormLuminaWalls and replace its Designer file with this one.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormLuminaWalls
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
        Me.tab0 = New monstermcGuiDll.MChip()
        Me.tab1 = New monstermcGuiDll.MChip()
        Me.tab2 = New monstermcGuiDll.MChip()
        Me.tab3 = New monstermcGuiDll.MChip()
        Me.tab4 = New monstermcGuiDll.MChip()
        Me.txtSearch = New monstermcGuiDll.MTextBox()
        Me.ctlBox = New monstermcGuiDll.MControlBox()
        Me.pnlRoot = New monstermcGuiDll.MContainer()
        Me.hero = New monstermcGuiDll.MGradientPanel()
        Me.heroL1 = New monstermcGuiDll.MGradientPanel()
        Me.heroL2 = New monstermcGuiDll.MGradientPanel()
        Me.pFeat = New monstermcGuiDll.MLabel()
        Me.lblHT = New monstermcGuiDll.MLabel()
        Me.lblHS = New monstermcGuiDll.MLabel()
        Me.rateHero = New monstermcGuiDll.MRatingStar()
        Me.lblHRes = New monstermcGuiDll.MLabel()
        Me.btnSetWall = New monstermcGuiDll.MGradientButton()
        Me.btnHeart = New monstermcGuiDll.MCircleButton()
        Me.lblTrend = New monstermcGuiDll.MLabel()
        Me.chip0 = New monstermcGuiDll.MChip()
        Me.chip1 = New monstermcGuiDll.MChip()
        Me.chip2 = New monstermcGuiDll.MChip()
        Me.chip3 = New monstermcGuiDll.MChip()
        Me.chip4 = New monstermcGuiDll.MChip()
        Me.th0 = New monstermcGuiDll.MGradientPanel()
        Me.tn0 = New monstermcGuiDll.MLabel()
        Me.tr0 = New monstermcGuiDll.MLabel()
        Me.th1 = New monstermcGuiDll.MGradientPanel()
        Me.tn1 = New monstermcGuiDll.MLabel()
        Me.tr1 = New monstermcGuiDll.MLabel()
        Me.th2 = New monstermcGuiDll.MGradientPanel()
        Me.tn2 = New monstermcGuiDll.MLabel()
        Me.tr2 = New monstermcGuiDll.MLabel()
        Me.th3 = New monstermcGuiDll.MGradientPanel()
        Me.tn3 = New monstermcGuiDll.MLabel()
        Me.tr3 = New monstermcGuiDll.MLabel()
        Me.th4 = New monstermcGuiDll.MGradientPanel()
        Me.tn4 = New monstermcGuiDll.MLabel()
        Me.tr4 = New monstermcGuiDll.MLabel()
        Me.cardAuto = New monstermcGuiDll.MPanel()
        Me.lblAuto = New monstermcGuiDll.MLabel()
        Me.lblAuto2 = New monstermcGuiDll.MLabel()
        Me.swAuto = New monstermcGuiDll.MToggleSwitch()
        Me.cmbEvery = New monstermcGuiDll.MComboBox()
        Me.dlWall = New monstermcGuiDll.MDownloadButton()
        Me.cardPrev = New monstermcGuiDll.MPanel()
        Me.lblPrevT = New monstermcGuiDll.MLabel()
        Me.pPrev = New monstermcGuiDll.MLabel()
        Me.mon = New monstermcGuiDll.MPanel()
        Me.monScreen = New monstermcGuiDll.MGradientPanel()
        Me.tbar = New monstermcGuiDll.MPanel()
        Me.tbi0 = New monstermcGuiDll.MCircleButton()
        Me.tbi1 = New monstermcGuiDll.MCircleButton()
        Me.tbi2 = New monstermcGuiDll.MCircleButton()
        Me.tbi3 = New monstermcGuiDll.MCircleButton()
        Me.tbi4 = New monstermcGuiDll.MCircleButton()
        Me.standN = New monstermcGuiDll.MPanel()
        Me.standB = New monstermcGuiDll.MPanel()
        Me.lblPrevS = New monstermcGuiDll.MLabel()
        Me.cardAdj = New monstermcGuiDll.MPanel()
        Me.lblAdjT = New monstermcGuiDll.MLabel()
        Me.lblAd0 = New monstermcGuiDll.MLabel()
        Me.tbAd0 = New monstermcGuiDll.MTrackBar()
        Me.lblAv0 = New monstermcGuiDll.MLabel()
        Me.lblAd1 = New monstermcGuiDll.MLabel()
        Me.tbAd1 = New monstermcGuiDll.MTrackBar()
        Me.lblAv1 = New monstermcGuiDll.MLabel()
        Me.lblAd2 = New monstermcGuiDll.MLabel()
        Me.tbAd2 = New monstermcGuiDll.MTrackBar()
        Me.lblAv2 = New monstermcGuiDll.MLabel()
        Me.lblFit = New monstermcGuiDll.MLabel()
        Me.rdoFit0 = New monstermcGuiDll.MRadioButton()
        Me.rdoFit1 = New monstermcGuiDll.MRadioButton()
        Me.rdoFit2 = New monstermcGuiDll.MRadioButton()
        Me.rdoFit3 = New monstermcGuiDll.MRadioButton()
        Me.chkAll = New monstermcGuiDll.MCheckBox()
        Me.cardPal = New monstermcGuiDll.MPanel()
        Me.lblPalT = New monstermcGuiDll.MLabel()
        Me.sw0 = New monstermcGuiDll.MCircleButton()
        Me.sw1 = New monstermcGuiDll.MCircleButton()
        Me.sw2 = New monstermcGuiDll.MCircleButton()
        Me.sw3 = New monstermcGuiDll.MCircleButton()
        Me.sw4 = New monstermcGuiDll.MCircleButton()
        Me.sw5 = New monstermcGuiDll.MCircleButton()
        Me.sw6 = New monstermcGuiDll.MCircleButton()
        Me.lblPalH = New monstermcGuiDll.MLabel()
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.bg.SuspendLayout()
        Me.header.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.hero.SuspendLayout()
        Me.cardAuto.SuspendLayout()
        Me.cardPrev.SuspendLayout()
        Me.mon.SuspendLayout()
        Me.tbar.SuspendLayout()
        Me.cardAdj.SuspendLayout()
        Me.cardPal.SuspendLayout()
        Me.SuspendLayout()
        '
        'bg
        '
        Me.bg.Controls.Add(Me.header)
        Me.bg.Controls.Add(Me.pnlRoot)
        Me.bg.BorderRadius = 0
        Me.bg.Dock = System.Windows.Forms.DockStyle.Fill
        Me.bg.EndColor = System.Drawing.Color.FromArgb(30, 14, 44)
        Me.bg.GradientAngle = 135.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Size = New System.Drawing.Size(1400, 860)
        Me.bg.StartColor = System.Drawing.Color.FromArgb(14, 12, 26)
        Me.bg.TabIndex = 0
        '
        'header
        '
        Me.header.Controls.Add(Me.avBrand)
        Me.header.Controls.Add(Me.lblBrand)
        Me.header.Controls.Add(Me.lblBrandSub)
        Me.header.Controls.Add(Me.tab0)
        Me.header.Controls.Add(Me.tab1)
        Me.header.Controls.Add(Me.tab2)
        Me.header.Controls.Add(Me.tab3)
        Me.header.Controls.Add(Me.tab4)
        Me.header.Controls.Add(Me.txtSearch)
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.BorderRadius = 0
        Me.header.BorderThickness = 0
        Me.header.Elevation = 2
        Me.header.FillColor = System.Drawing.Color.FromArgb(20, 16, 36)
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.ShadowSize = 8
        Me.header.ShowShadow = True
        Me.header.Size = New System.Drawing.Size(1400, 56)
        Me.header.TabIndex = 0
        '
        'avBrand
        '
        Me.avBrand.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.avBrand.ForeColor = System.Drawing.Color.White
        Me.avBrand.Location = New System.Drawing.Point(20, 6)
        Me.avBrand.Name = "avBrand"
        Me.avBrand.PlaceholderColor = System.Drawing.Color.FromArgb(46, 38, 76)
        Me.avBrand.RingColor = System.Drawing.Color.FromArgb(244, 63, 150)
        Me.avBrand.RingColor2 = System.Drawing.Color.FromArgb(139, 92, 246)
        Me.avBrand.RingThickness = 2
        Me.avBrand.Size = New System.Drawing.Size(44, 44)
        Me.avBrand.TabIndex = 0
        Me.avBrand.Text = "L"
        '
        'lblBrand
        '
        Me.lblBrand.AutoSize = False
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblBrand.Location = New System.Drawing.Point(76, 10)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Size = New System.Drawing.Size(160, 36)
        Me.lblBrand.TabIndex = 1
        Me.lblBrand.Text = "Lumina"
        Me.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblBrandSub
        '
        Me.lblBrandSub.AutoSize = False
        Me.lblBrandSub.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(150, 142, 180)
        Me.lblBrandSub.Location = New System.Drawing.Point(146, 10)
        Me.lblBrandSub.Name = "lblBrandSub"
        Me.lblBrandSub.Size = New System.Drawing.Size(160, 36)
        Me.lblBrandSub.TabIndex = 2
        Me.lblBrandSub.Text = "wallpapers"
        Me.lblBrandSub.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tab0
        '
        Me.tab0.BorderRadius = 16
        Me.tab0.Checkable = True
        Me.tab0.FillColor = System.Drawing.Color.FromArgb(34, 28, 58)
        Me.tab0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab0.ForeColor = System.Drawing.Color.White
        Me.tab0.HoverColor = System.Drawing.Color.FromArgb(52, 44, 86)
        Me.tab0.Location = New System.Drawing.Point(360, 13)
        Me.tab0.Name = "tab0"
        Me.tab0.PressedColor = System.Drawing.Color.FromArgb(26, 20, 46)
        Me.tab0.Selected = True
        Me.tab0.SelectedFillColor = System.Drawing.Color.FromArgb(139, 92, 246)
        Me.tab0.SelectedTextColor = System.Drawing.Color.White
        Me.tab0.Size = New System.Drawing.Size(104, 32)
        Me.tab0.TabIndex = 3
        Me.tab0.Text = "Discover"
        '
        'tab1
        '
        Me.tab1.BorderRadius = 16
        Me.tab1.Checkable = True
        Me.tab1.FillColor = System.Drawing.Color.FromArgb(34, 28, 58)
        Me.tab1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab1.ForeColor = System.Drawing.Color.White
        Me.tab1.HoverColor = System.Drawing.Color.FromArgb(52, 44, 86)
        Me.tab1.Location = New System.Drawing.Point(472, 13)
        Me.tab1.Name = "tab1"
        Me.tab1.PressedColor = System.Drawing.Color.FromArgb(26, 20, 46)
        Me.tab1.Selected = False
        Me.tab1.SelectedFillColor = System.Drawing.Color.FromArgb(139, 92, 246)
        Me.tab1.SelectedTextColor = System.Drawing.Color.White
        Me.tab1.Size = New System.Drawing.Size(104, 32)
        Me.tab1.TabIndex = 4
        Me.tab1.Text = "Collections"
        '
        'tab2
        '
        Me.tab2.BorderRadius = 16
        Me.tab2.Checkable = True
        Me.tab2.FillColor = System.Drawing.Color.FromArgb(34, 28, 58)
        Me.tab2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab2.ForeColor = System.Drawing.Color.White
        Me.tab2.HoverColor = System.Drawing.Color.FromArgb(52, 44, 86)
        Me.tab2.Location = New System.Drawing.Point(584, 13)
        Me.tab2.Name = "tab2"
        Me.tab2.PressedColor = System.Drawing.Color.FromArgb(26, 20, 46)
        Me.tab2.Selected = False
        Me.tab2.SelectedFillColor = System.Drawing.Color.FromArgb(139, 92, 246)
        Me.tab2.SelectedTextColor = System.Drawing.Color.White
        Me.tab2.Size = New System.Drawing.Size(104, 32)
        Me.tab2.TabIndex = 5
        Me.tab2.Text = "Live"
        '
        'tab3
        '
        Me.tab3.BorderRadius = 16
        Me.tab3.Checkable = True
        Me.tab3.FillColor = System.Drawing.Color.FromArgb(34, 28, 58)
        Me.tab3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab3.ForeColor = System.Drawing.Color.White
        Me.tab3.HoverColor = System.Drawing.Color.FromArgb(52, 44, 86)
        Me.tab3.Location = New System.Drawing.Point(696, 13)
        Me.tab3.Name = "tab3"
        Me.tab3.PressedColor = System.Drawing.Color.FromArgb(26, 20, 46)
        Me.tab3.Selected = False
        Me.tab3.SelectedFillColor = System.Drawing.Color.FromArgb(139, 92, 246)
        Me.tab3.SelectedTextColor = System.Drawing.Color.White
        Me.tab3.Size = New System.Drawing.Size(104, 32)
        Me.tab3.TabIndex = 6
        Me.tab3.Text = "Favorites"
        '
        'tab4
        '
        Me.tab4.BorderRadius = 16
        Me.tab4.Checkable = True
        Me.tab4.FillColor = System.Drawing.Color.FromArgb(34, 28, 58)
        Me.tab4.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tab4.ForeColor = System.Drawing.Color.White
        Me.tab4.HoverColor = System.Drawing.Color.FromArgb(52, 44, 86)
        Me.tab4.Location = New System.Drawing.Point(808, 13)
        Me.tab4.Name = "tab4"
        Me.tab4.PressedColor = System.Drawing.Color.FromArgb(26, 20, 46)
        Me.tab4.Selected = False
        Me.tab4.SelectedFillColor = System.Drawing.Color.FromArgb(139, 92, 246)
        Me.tab4.SelectedTextColor = System.Drawing.Color.White
        Me.tab4.Size = New System.Drawing.Size(104, 32)
        Me.tab4.TabIndex = 7
        Me.tab4.Text = "Downloads"
        '
        'txtSearch
        '
        Me.txtSearch.CornerRadius = 18
        Me.txtSearch.FillColor = System.Drawing.Color.FromArgb(34, 28, 58)
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtSearch.LeftIcon = monstermcGuiDll.MTextIcon.Search
        Me.txtSearch.Location = New System.Drawing.Point(960, 10)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.PlaceholderText = "Search wallpapers"
        Me.txtSearch.Preset = monstermcGuiDll.MTextBoxPreset.Dark
        Me.txtSearch.ShowClearButton = True
        Me.txtSearch.Size = New System.Drawing.Size(260, 36)
        Me.txtSearch.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtSearch.TabIndex = 8
        '
        'ctlBox
        '
        Me.ctlBox.BoxStyle = monstermcGuiDll.MControlBoxStyle.Circles
        Me.ctlBox.Location = New System.Drawing.Point(1250, 8)
        Me.ctlBox.Name = "ctlBox"
        Me.ctlBox.ShowMaximize = False
        Me.ctlBox.Size = New System.Drawing.Size(140, 40)
        Me.ctlBox.TabIndex = 9
        '
        'pnlRoot
        '
        Me.pnlRoot.Controls.Add(Me.hero)
        Me.pnlRoot.Controls.Add(Me.heroL1)
        Me.pnlRoot.Controls.Add(Me.heroL2)
        Me.pnlRoot.Controls.Add(Me.lblTrend)
        Me.pnlRoot.Controls.Add(Me.chip0)
        Me.pnlRoot.Controls.Add(Me.chip1)
        Me.pnlRoot.Controls.Add(Me.chip2)
        Me.pnlRoot.Controls.Add(Me.chip3)
        Me.pnlRoot.Controls.Add(Me.chip4)
        Me.pnlRoot.Controls.Add(Me.th0)
        Me.pnlRoot.Controls.Add(Me.tn0)
        Me.pnlRoot.Controls.Add(Me.tr0)
        Me.pnlRoot.Controls.Add(Me.th1)
        Me.pnlRoot.Controls.Add(Me.tn1)
        Me.pnlRoot.Controls.Add(Me.tr1)
        Me.pnlRoot.Controls.Add(Me.th2)
        Me.pnlRoot.Controls.Add(Me.tn2)
        Me.pnlRoot.Controls.Add(Me.tr2)
        Me.pnlRoot.Controls.Add(Me.th3)
        Me.pnlRoot.Controls.Add(Me.tn3)
        Me.pnlRoot.Controls.Add(Me.tr3)
        Me.pnlRoot.Controls.Add(Me.th4)
        Me.pnlRoot.Controls.Add(Me.tn4)
        Me.pnlRoot.Controls.Add(Me.tr4)
        Me.pnlRoot.Controls.Add(Me.cardAuto)
        Me.pnlRoot.Controls.Add(Me.cardPrev)
        Me.pnlRoot.Controls.Add(Me.cardAdj)
        Me.pnlRoot.Controls.Add(Me.cardPal)
        Me.pnlRoot.BorderRadius = 0
        Me.pnlRoot.FillColor = System.Drawing.Color.Transparent
        Me.pnlRoot.Location = New System.Drawing.Point(0, 56)
        Me.pnlRoot.Name = "pnlRoot"
        Me.pnlRoot.Size = New System.Drawing.Size(1400, 804)
        Me.pnlRoot.TabIndex = 1
        '
        'hero
        '
        Me.hero.Controls.Add(Me.pFeat)
        Me.hero.Controls.Add(Me.lblHT)
        Me.hero.Controls.Add(Me.lblHS)
        Me.hero.Controls.Add(Me.rateHero)
        Me.hero.Controls.Add(Me.lblHRes)
        Me.hero.Controls.Add(Me.btnSetWall)
        Me.hero.Controls.Add(Me.btnHeart)
        Me.hero.BorderColor = System.Drawing.Color.FromArgb(90, 255, 255, 255)
        Me.hero.BorderRadius = 30
        Me.hero.BorderThickness = 1
        Me.hero.GradientAngle = 45.0!
        Me.hero.GradientType = monstermcGuiDll.MGradientType.Radial
        Me.hero.Location = New System.Drawing.Point(32, 48)
        Me.hero.Name = "hero"
        Me.hero.Preset = monstermcGuiDll.MGradientPreset.Aurora
        Me.hero.ShowShadow = False
        Me.hero.ShowSpotlight = True
        Me.hero.ShowVignette = True
        Me.hero.Size = New System.Drawing.Size(848, 392)
        Me.hero.SpotlightColor = System.Drawing.Color.FromArgb(60, 255, 255, 255)
        Me.hero.SpotlightRadius = 220
        Me.hero.TabIndex = 0
        Me.hero.VignetteColor = System.Drawing.Color.FromArgb(120, 0, 0, 0)
        '
        'heroL1
        '
        Me.heroL1.BorderRadius = 28
        Me.heroL1.GradientAngle = 60.0!
        Me.heroL1.GradientType = monstermcGuiDll.MGradientType.Linear
        Me.heroL1.Location = New System.Drawing.Point(58, 30)
        Me.heroL1.Name = "heroL1"
        Me.heroL1.Preset = monstermcGuiDll.MGradientPreset.Midnight
        Me.heroL1.ShowShadow = False
        Me.heroL1.Size = New System.Drawing.Size(796, 392)
        Me.heroL1.TabIndex = 1
        '
        'heroL2
        '
        Me.heroL2.BorderRadius = 26
        Me.heroL2.GradientAngle = 60.0!
        Me.heroL2.GradientType = monstermcGuiDll.MGradientType.Linear
        Me.heroL2.Location = New System.Drawing.Point(84, 12)
        Me.heroL2.Name = "heroL2"
        Me.heroL2.Preset = monstermcGuiDll.MGradientPreset.Ocean
        Me.heroL2.ShowShadow = False
        Me.heroL2.Size = New System.Drawing.Size(744, 392)
        Me.heroL2.TabIndex = 2
        '
        'pFeat
        '
        Me.pFeat.AutoSize = False
        Me.pFeat.BackGradientColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pFeat.BorderRadius = 12
        Me.pFeat.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pFeat.ForeColor = System.Drawing.Color.FromArgb(30, 20, 60)
        Me.pFeat.Location = New System.Drawing.Point(28, 26)
        Me.pFeat.Name = "pFeat"
        Me.pFeat.Size = New System.Drawing.Size(90, 24)
        Me.pFeat.TabIndex = 0
        Me.pFeat.Text = "Featured"
        Me.pFeat.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblHT
        '
        Me.lblHT.AutoSize = False
        Me.lblHT.Font = New System.Drawing.Font("Segoe UI", 30.0!, System.Drawing.FontStyle.Bold)
        Me.lblHT.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblHT.Location = New System.Drawing.Point(28, 260)
        Me.lblHT.Name = "lblHT"
        Me.lblHT.Size = New System.Drawing.Size(520, 50)
        Me.lblHT.TabIndex = 1
        Me.lblHT.Text = "Aurora Dreams"
        Me.lblHT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblHS
        '
        Me.lblHS.AutoSize = False
        Me.lblHS.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblHS.ForeColor = System.Drawing.Color.FromArgb(235, 228, 255)
        Me.lblHS.Location = New System.Drawing.Point(28, 308)
        Me.lblHS.Name = "lblHS"
        Me.lblHS.Size = New System.Drawing.Size(520, 24)
        Me.lblHS.TabIndex = 2
        Me.lblHS.Text = "Soft northern lights over a quiet night  -  by Mira Soleil"
        Me.lblHS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rateHero
        '
        Me.rateHero.EmptyColor = System.Drawing.Color.FromArgb(120, 110, 170)
        Me.rateHero.FilledColor = System.Drawing.Color.FromArgb(255, 210, 80)
        Me.rateHero.Location = New System.Drawing.Point(28, 344)
        Me.rateHero.MaximumStars = 5
        Me.rateHero.Name = "rateHero"
        Me.rateHero.ShowBorder = False
        Me.rateHero.Size = New System.Drawing.Size(130, 26)
        Me.rateHero.StarSize = 18
        Me.rateHero.TabIndex = 3
        Me.rateHero.Value = 5
        '
        'lblHRes
        '
        Me.lblHRes.AutoSize = False
        Me.lblHRes.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblHRes.ForeColor = System.Drawing.Color.FromArgb(235, 228, 255)
        Me.lblHRes.Location = New System.Drawing.Point(166, 344)
        Me.lblHRes.Name = "lblHRes"
        Me.lblHRes.Size = New System.Drawing.Size(160, 26)
        Me.lblHRes.TabIndex = 4
        Me.lblHRes.Text = "5120 x 2880  -  4.2 MB"
        Me.lblHRes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnSetWall
        '
        Me.btnSetWall.BorderRadius = 22
        Me.btnSetWall.FillColor = System.Drawing.Color.FromArgb(244, 63, 150)
        Me.btnSetWall.FillColor2 = System.Drawing.Color.FromArgb(139, 92, 246)
        Me.btnSetWall.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Bold)
        Me.btnSetWall.ForeColor = System.Drawing.Color.White
        Me.btnSetWall.HoverColor = System.Drawing.Color.FromArgb(255, 110, 180)
        Me.btnSetWall.HoverColor2 = System.Drawing.Color.FromArgb(167, 139, 250)
        Me.btnSetWall.Location = New System.Drawing.Point(600, 330)
        Me.btnSetWall.Name = "btnSetWall"
        Me.btnSetWall.PressedColor = System.Drawing.Color.FromArgb(200, 40, 120)
        Me.btnSetWall.PressedColor2 = System.Drawing.Color.FromArgb(110, 70, 220)
        Me.btnSetWall.Size = New System.Drawing.Size(210, 44)
        Me.btnSetWall.TabIndex = 5
        Me.btnSetWall.Text = "Set as wallpaper"
        '
        'btnHeart
        '
        Me.btnHeart.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.btnHeart.ForeColor = System.Drawing.Color.White
        Me.btnHeart.Location = New System.Drawing.Point(780, 26)
        Me.btnHeart.Name = "btnHeart"
        Me.btnHeart.PlaceholderColor = System.Drawing.Color.FromArgb(60, 30, 80)
        Me.btnHeart.RingColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnHeart.RingColor2 = System.Drawing.Color.FromArgb(244, 63, 150)
        Me.btnHeart.RingThickness = 2
        Me.btnHeart.Size = New System.Drawing.Size(44, 44)
        Me.btnHeart.TabIndex = 6
        Me.btnHeart.Text = "Fav"
        '
        'lblTrend
        '
        Me.lblTrend.AutoSize = False
        Me.lblTrend.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.lblTrend.ForeColor = System.Drawing.Color.FromArgb(244, 240, 252)
        Me.lblTrend.Location = New System.Drawing.Point(32, 466)
        Me.lblTrend.Name = "lblTrend"
        Me.lblTrend.Size = New System.Drawing.Size(300, 30)
        Me.lblTrend.TabIndex = 3
        Me.lblTrend.Text = "Trending now"
        Me.lblTrend.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'chip0
        '
        Me.chip0.BorderRadius = 14
        Me.chip0.Checkable = True
        Me.chip0.FillColor = System.Drawing.Color.FromArgb(34, 28, 58)
        Me.chip0.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip0.ForeColor = System.Drawing.Color.White
        Me.chip0.HoverColor = System.Drawing.Color.FromArgb(52, 44, 86)
        Me.chip0.Location = New System.Drawing.Point(500, 468)
        Me.chip0.Name = "chip0"
        Me.chip0.PressedColor = System.Drawing.Color.FromArgb(26, 20, 46)
        Me.chip0.Selected = True
        Me.chip0.SelectedFillColor = System.Drawing.Color.FromArgb(244, 63, 150)
        Me.chip0.SelectedTextColor = System.Drawing.Color.White
        Me.chip0.Size = New System.Drawing.Size(70, 28)
        Me.chip0.TabIndex = 4
        Me.chip0.Text = "All"
        '
        'chip1
        '
        Me.chip1.BorderRadius = 14
        Me.chip1.Checkable = True
        Me.chip1.FillColor = System.Drawing.Color.FromArgb(34, 28, 58)
        Me.chip1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip1.ForeColor = System.Drawing.Color.White
        Me.chip1.HoverColor = System.Drawing.Color.FromArgb(52, 44, 86)
        Me.chip1.Location = New System.Drawing.Point(576, 468)
        Me.chip1.Name = "chip1"
        Me.chip1.PressedColor = System.Drawing.Color.FromArgb(26, 20, 46)
        Me.chip1.Selected = False
        Me.chip1.SelectedFillColor = System.Drawing.Color.FromArgb(244, 63, 150)
        Me.chip1.SelectedTextColor = System.Drawing.Color.White
        Me.chip1.Size = New System.Drawing.Size(70, 28)
        Me.chip1.TabIndex = 5
        Me.chip1.Text = "Nature"
        '
        'chip2
        '
        Me.chip2.BorderRadius = 14
        Me.chip2.Checkable = True
        Me.chip2.FillColor = System.Drawing.Color.FromArgb(34, 28, 58)
        Me.chip2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip2.ForeColor = System.Drawing.Color.White
        Me.chip2.HoverColor = System.Drawing.Color.FromArgb(52, 44, 86)
        Me.chip2.Location = New System.Drawing.Point(652, 468)
        Me.chip2.Name = "chip2"
        Me.chip2.PressedColor = System.Drawing.Color.FromArgb(26, 20, 46)
        Me.chip2.Selected = False
        Me.chip2.SelectedFillColor = System.Drawing.Color.FromArgb(244, 63, 150)
        Me.chip2.SelectedTextColor = System.Drawing.Color.White
        Me.chip2.Size = New System.Drawing.Size(70, 28)
        Me.chip2.TabIndex = 6
        Me.chip2.Text = "Abstract"
        '
        'chip3
        '
        Me.chip3.BorderRadius = 14
        Me.chip3.Checkable = True
        Me.chip3.FillColor = System.Drawing.Color.FromArgb(34, 28, 58)
        Me.chip3.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip3.ForeColor = System.Drawing.Color.White
        Me.chip3.HoverColor = System.Drawing.Color.FromArgb(52, 44, 86)
        Me.chip3.Location = New System.Drawing.Point(728, 468)
        Me.chip3.Name = "chip3"
        Me.chip3.PressedColor = System.Drawing.Color.FromArgb(26, 20, 46)
        Me.chip3.Selected = False
        Me.chip3.SelectedFillColor = System.Drawing.Color.FromArgb(244, 63, 150)
        Me.chip3.SelectedTextColor = System.Drawing.Color.White
        Me.chip3.Size = New System.Drawing.Size(70, 28)
        Me.chip3.TabIndex = 7
        Me.chip3.Text = "Space"
        '
        'chip4
        '
        Me.chip4.BorderRadius = 14
        Me.chip4.Checkable = True
        Me.chip4.FillColor = System.Drawing.Color.FromArgb(34, 28, 58)
        Me.chip4.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip4.ForeColor = System.Drawing.Color.White
        Me.chip4.HoverColor = System.Drawing.Color.FromArgb(52, 44, 86)
        Me.chip4.Location = New System.Drawing.Point(804, 468)
        Me.chip4.Name = "chip4"
        Me.chip4.PressedColor = System.Drawing.Color.FromArgb(26, 20, 46)
        Me.chip4.Selected = False
        Me.chip4.SelectedFillColor = System.Drawing.Color.FromArgb(244, 63, 150)
        Me.chip4.SelectedTextColor = System.Drawing.Color.White
        Me.chip4.Size = New System.Drawing.Size(70, 28)
        Me.chip4.TabIndex = 8
        Me.chip4.Text = "Dark"
        '
        'th0
        '
        Me.th0.BorderRadius = 16
        Me.th0.GradientAngle = 45.0!
        Me.th0.GradientType = monstermcGuiDll.MGradientType.Linear
        Me.th0.Location = New System.Drawing.Point(16, 496)
        Me.th0.Name = "th0"
        Me.th0.Preset = monstermcGuiDll.MGradientPreset.Sunset
        Me.th0.ShadowColor = System.Drawing.Color.FromArgb(150, 0, 0, 0)
        Me.th0.ShadowOffsetY = 8
        Me.th0.ShadowSize = 16
        Me.th0.ShowShadow = True
        Me.th0.ShowSpotlight = True
        Me.th0.Size = New System.Drawing.Size(192, 136)
        Me.th0.SpotlightColor = System.Drawing.Color.FromArgb(70, 255, 255, 255)
        Me.th0.SpotlightRadius = 90
        Me.th0.TabIndex = 9
        '
        'tn0
        '
        Me.tn0.AutoSize = False
        Me.tn0.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.tn0.ForeColor = System.Drawing.Color.FromArgb(244, 240, 252)
        Me.tn0.Location = New System.Drawing.Point(34, 634)
        Me.tn0.Name = "tn0"
        Me.tn0.Size = New System.Drawing.Size(156, 22)
        Me.tn0.TabIndex = 10
        Me.tn0.Text = "Golden Hour"
        Me.tn0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tr0
        '
        Me.tr0.AutoSize = False
        Me.tr0.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.tr0.ForeColor = System.Drawing.Color.FromArgb(150, 142, 180)
        Me.tr0.Location = New System.Drawing.Point(34, 656)
        Me.tr0.Name = "tr0"
        Me.tr0.Size = New System.Drawing.Size(156, 18)
        Me.tr0.TabIndex = 11
        Me.tr0.Text = "3840 x 2160"
        Me.tr0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'th1
        '
        Me.th1.BorderRadius = 16
        Me.th1.GradientAngle = 45.0!
        Me.th1.GradientType = monstermcGuiDll.MGradientType.Radial
        Me.th1.Location = New System.Drawing.Point(188, 496)
        Me.th1.Name = "th1"
        Me.th1.Preset = monstermcGuiDll.MGradientPreset.Fire
        Me.th1.ShadowColor = System.Drawing.Color.FromArgb(150, 0, 0, 0)
        Me.th1.ShadowOffsetY = 8
        Me.th1.ShadowSize = 16
        Me.th1.ShowShadow = True
        Me.th1.ShowSpotlight = True
        Me.th1.Size = New System.Drawing.Size(192, 136)
        Me.th1.SpotlightColor = System.Drawing.Color.FromArgb(70, 255, 255, 255)
        Me.th1.SpotlightRadius = 90
        Me.th1.TabIndex = 12
        '
        'tn1
        '
        Me.tn1.AutoSize = False
        Me.tn1.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.tn1.ForeColor = System.Drawing.Color.FromArgb(244, 240, 252)
        Me.tn1.Location = New System.Drawing.Point(206, 634)
        Me.tn1.Name = "tn1"
        Me.tn1.Size = New System.Drawing.Size(156, 22)
        Me.tn1.TabIndex = 13
        Me.tn1.Text = "Ember Glow"
        Me.tn1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tr1
        '
        Me.tr1.AutoSize = False
        Me.tr1.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.tr1.ForeColor = System.Drawing.Color.FromArgb(150, 142, 180)
        Me.tr1.Location = New System.Drawing.Point(206, 656)
        Me.tr1.Name = "tr1"
        Me.tr1.Size = New System.Drawing.Size(156, 18)
        Me.tr1.TabIndex = 14
        Me.tr1.Text = "5120 x 2880"
        Me.tr1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'th2
        '
        Me.th2.BorderRadius = 16
        Me.th2.GradientAngle = 45.0!
        Me.th2.GradientType = monstermcGuiDll.MGradientType.Conic
        Me.th2.Location = New System.Drawing.Point(360, 496)
        Me.th2.Name = "th2"
        Me.th2.Preset = monstermcGuiDll.MGradientPreset.Mint
        Me.th2.ShadowColor = System.Drawing.Color.FromArgb(150, 0, 0, 0)
        Me.th2.ShadowOffsetY = 8
        Me.th2.ShadowSize = 16
        Me.th2.ShowShadow = True
        Me.th2.ShowSpotlight = True
        Me.th2.Size = New System.Drawing.Size(192, 136)
        Me.th2.SpotlightColor = System.Drawing.Color.FromArgb(70, 255, 255, 255)
        Me.th2.SpotlightRadius = 90
        Me.th2.TabIndex = 15
        '
        'tn2
        '
        Me.tn2.AutoSize = False
        Me.tn2.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.tn2.ForeColor = System.Drawing.Color.FromArgb(244, 240, 252)
        Me.tn2.Location = New System.Drawing.Point(378, 634)
        Me.tn2.Name = "tn2"
        Me.tn2.Size = New System.Drawing.Size(156, 22)
        Me.tn2.TabIndex = 16
        Me.tn2.Text = "Mint Swirl"
        Me.tn2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tr2
        '
        Me.tr2.AutoSize = False
        Me.tr2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.tr2.ForeColor = System.Drawing.Color.FromArgb(150, 142, 180)
        Me.tr2.Location = New System.Drawing.Point(378, 656)
        Me.tr2.Name = "tr2"
        Me.tr2.Size = New System.Drawing.Size(156, 18)
        Me.tr2.TabIndex = 17
        Me.tr2.Text = "3840 x 2160"
        Me.tr2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'th3
        '
        Me.th3.BorderRadius = 16
        Me.th3.GradientAngle = 120.0!
        Me.th3.GradientType = monstermcGuiDll.MGradientType.Linear
        Me.th3.Location = New System.Drawing.Point(532, 496)
        Me.th3.Name = "th3"
        Me.th3.Preset = monstermcGuiDll.MGradientPreset.Candy
        Me.th3.ShadowColor = System.Drawing.Color.FromArgb(150, 0, 0, 0)
        Me.th3.ShadowOffsetY = 8
        Me.th3.ShadowSize = 16
        Me.th3.ShowShadow = True
        Me.th3.ShowSpotlight = True
        Me.th3.Size = New System.Drawing.Size(192, 136)
        Me.th3.SpotlightColor = System.Drawing.Color.FromArgb(70, 255, 255, 255)
        Me.th3.SpotlightRadius = 90
        Me.th3.TabIndex = 18
        '
        'tn3
        '
        Me.tn3.AutoSize = False
        Me.tn3.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.tn3.ForeColor = System.Drawing.Color.FromArgb(244, 240, 252)
        Me.tn3.Location = New System.Drawing.Point(550, 634)
        Me.tn3.Name = "tn3"
        Me.tn3.Size = New System.Drawing.Size(156, 22)
        Me.tn3.TabIndex = 19
        Me.tn3.Text = "Cotton Sky"
        Me.tn3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tr3
        '
        Me.tr3.AutoSize = False
        Me.tr3.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.tr3.ForeColor = System.Drawing.Color.FromArgb(150, 142, 180)
        Me.tr3.Location = New System.Drawing.Point(550, 656)
        Me.tr3.Name = "tr3"
        Me.tr3.Size = New System.Drawing.Size(156, 18)
        Me.tr3.TabIndex = 20
        Me.tr3.Text = "2560 x 1440"
        Me.tr3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'th4
        '
        Me.th4.BorderRadius = 16
        Me.th4.GradientAngle = 45.0!
        Me.th4.GradientType = monstermcGuiDll.MGradientType.Diamond
        Me.th4.Location = New System.Drawing.Point(704, 496)
        Me.th4.Name = "th4"
        Me.th4.Preset = monstermcGuiDll.MGradientPreset.Gold
        Me.th4.ShadowColor = System.Drawing.Color.FromArgb(150, 0, 0, 0)
        Me.th4.ShadowOffsetY = 8
        Me.th4.ShadowSize = 16
        Me.th4.ShowShadow = True
        Me.th4.ShowSpotlight = True
        Me.th4.Size = New System.Drawing.Size(192, 136)
        Me.th4.SpotlightColor = System.Drawing.Color.FromArgb(70, 255, 255, 255)
        Me.th4.SpotlightRadius = 90
        Me.th4.TabIndex = 21
        '
        'tn4
        '
        Me.tn4.AutoSize = False
        Me.tn4.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.tn4.ForeColor = System.Drawing.Color.FromArgb(244, 240, 252)
        Me.tn4.Location = New System.Drawing.Point(722, 634)
        Me.tn4.Name = "tn4"
        Me.tn4.Size = New System.Drawing.Size(156, 22)
        Me.tn4.TabIndex = 22
        Me.tn4.Text = "Gold Dust"
        Me.tn4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tr4
        '
        Me.tr4.AutoSize = False
        Me.tr4.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.tr4.ForeColor = System.Drawing.Color.FromArgb(150, 142, 180)
        Me.tr4.Location = New System.Drawing.Point(722, 656)
        Me.tr4.Name = "tr4"
        Me.tr4.Size = New System.Drawing.Size(156, 18)
        Me.tr4.TabIndex = 23
        Me.tr4.Text = "3840 x 2160"
        Me.tr4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cardAuto
        '
        Me.cardAuto.Controls.Add(Me.lblAuto)
        Me.cardAuto.Controls.Add(Me.lblAuto2)
        Me.cardAuto.Controls.Add(Me.swAuto)
        Me.cardAuto.Controls.Add(Me.cmbEvery)
        Me.cardAuto.Controls.Add(Me.dlWall)
        Me.cardAuto.BorderColor = System.Drawing.Color.FromArgb(52, 44, 84)
        Me.cardAuto.BorderRadius = 18
        Me.cardAuto.BorderThickness = 1
        Me.cardAuto.FillColor = System.Drawing.Color.FromArgb(24, 20, 42)
        Me.cardAuto.Location = New System.Drawing.Point(32, 684)
        Me.cardAuto.Name = "cardAuto"
        Me.cardAuto.Size = New System.Drawing.Size(848, 96)
        Me.cardAuto.TabIndex = 24
        '
        'lblAuto
        '
        Me.lblAuto.AutoSize = False
        Me.lblAuto.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Bold)
        Me.lblAuto.ForeColor = System.Drawing.Color.FromArgb(244, 240, 252)
        Me.lblAuto.Location = New System.Drawing.Point(22, 14)
        Me.lblAuto.Name = "lblAuto"
        Me.lblAuto.Size = New System.Drawing.Size(240, 24)
        Me.lblAuto.TabIndex = 0
        Me.lblAuto.Text = "Auto change wallpaper"
        Me.lblAuto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblAuto2
        '
        Me.lblAuto2.AutoSize = False
        Me.lblAuto2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblAuto2.ForeColor = System.Drawing.Color.FromArgb(150, 142, 180)
        Me.lblAuto2.Location = New System.Drawing.Point(22, 40)
        Me.lblAuto2.Name = "lblAuto2"
        Me.lblAuto2.Size = New System.Drawing.Size(260, 20)
        Me.lblAuto2.TabIndex = 1
        Me.lblAuto2.Text = "Pick a new picture on a schedule"
        Me.lblAuto2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swAuto
        '
        Me.swAuto.Checked = True
        Me.swAuto.Location = New System.Drawing.Point(22, 62)
        Me.swAuto.Name = "swAuto"
        Me.swAuto.Preset = monstermcGuiDll.MSwitchPreset.Purple
        Me.swAuto.Size = New System.Drawing.Size(60, 26)
        Me.swAuto.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swAuto.SwitchWidth = 50
        Me.swAuto.TabIndex = 2
        Me.swAuto.ThumbColorOff = System.Drawing.Color.White
        Me.swAuto.TrackColorOff = System.Drawing.Color.FromArgb(70, 60, 110)
        '
        'cmbEvery
        '
        Me.cmbEvery.ArrowColor = System.Drawing.Color.FromArgb(150, 142, 180)
        Me.cmbEvery.BorderColor = System.Drawing.Color.FromArgb(38, 32, 64)
        Me.cmbEvery.BorderRadius = 12
        Me.cmbEvery.ComboStyle = monstermcGuiDll.MComboStyle.Filled
        Me.cmbEvery.DescriptionColor = System.Drawing.Color.FromArgb(150, 142, 180)
        Me.cmbEvery.DropDownBackColor = System.Drawing.Color.FromArgb(30, 24, 52)
        Me.cmbEvery.DropDownBorderColor = System.Drawing.Color.FromArgb(70, 60, 110)
        Me.cmbEvery.FieldColor = System.Drawing.Color.FromArgb(38, 32, 64)
        Me.cmbEvery.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cmbEvery.ForeColor = System.Drawing.Color.White
        Me.cmbEvery.ItemHoverColor = System.Drawing.Color.FromArgb(52, 44, 86)
        Me.cmbEvery.ItemSelectedColor = System.Drawing.Color.FromArgb(70, 50, 100)
        Me.cmbEvery.ItemTextColor = System.Drawing.Color.FromArgb(244, 240, 252)
        Me.cmbEvery.ItemsText = "Every 15 minutes" & vbLf & "Every hour" & vbLf & "Every day"
        Me.cmbEvery.Location = New System.Drawing.Point(320, 26)
        Me.cmbEvery.Name = "cmbEvery"
        Me.cmbEvery.PlaceholderColor = System.Drawing.Color.FromArgb(150, 142, 180)
        Me.cmbEvery.SelectedIndex = 1
        Me.cmbEvery.SelectedItemTextColor = System.Drawing.Color.White
        Me.cmbEvery.Size = New System.Drawing.Size(230, 44)
        Me.cmbEvery.TabIndex = 3
        '
        'dlWall
        '
        Me.dlWall.CornerRadius = 14
        Me.dlWall.Location = New System.Drawing.Point(580, 26)
        Me.dlWall.Name = "dlWall"
        Me.dlWall.Preset = monstermcGuiDll.MDownloadPreset.Purple
        Me.dlWall.ShowIcon = True
        Me.dlWall.Size = New System.Drawing.Size(244, 44)
        Me.dlWall.Style = monstermcGuiDll.MDownloadStyle.Bar
        Me.dlWall.TabIndex = 4
        Me.dlWall.TextIdle = "Download pack  -  120 pictures"
        '
        'cardPrev
        '
        Me.cardPrev.Controls.Add(Me.lblPrevT)
        Me.cardPrev.Controls.Add(Me.pPrev)
        Me.cardPrev.Controls.Add(Me.mon)
        Me.cardPrev.Controls.Add(Me.standN)
        Me.cardPrev.Controls.Add(Me.standB)
        Me.cardPrev.Controls.Add(Me.lblPrevS)
        Me.cardPrev.BorderColor = System.Drawing.Color.FromArgb(52, 44, 84)
        Me.cardPrev.BorderRadius = 18
        Me.cardPrev.BorderThickness = 1
        Me.cardPrev.FillColor = System.Drawing.Color.FromArgb(24, 20, 42)
        Me.cardPrev.Location = New System.Drawing.Point(908, 16)
        Me.cardPrev.Name = "cardPrev"
        Me.cardPrev.Size = New System.Drawing.Size(460, 326)
        Me.cardPrev.TabIndex = 25
        '
        'lblPrevT
        '
        Me.lblPrevT.AutoSize = False
        Me.lblPrevT.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblPrevT.ForeColor = System.Drawing.Color.FromArgb(244, 240, 252)
        Me.lblPrevT.Location = New System.Drawing.Point(24, 14)
        Me.lblPrevT.Name = "lblPrevT"
        Me.lblPrevT.Size = New System.Drawing.Size(240, 26)
        Me.lblPrevT.TabIndex = 0
        Me.lblPrevT.Text = "Live preview"
        Me.lblPrevT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pPrev
        '
        Me.pPrev.AutoSize = False
        Me.pPrev.BackGradientColor = System.Drawing.Color.FromArgb(139, 92, 246)
        Me.pPrev.BorderRadius = 12
        Me.pPrev.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pPrev.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pPrev.Location = New System.Drawing.Point(350, 16)
        Me.pPrev.Name = "pPrev"
        Me.pPrev.Size = New System.Drawing.Size(88, 24)
        Me.pPrev.TabIndex = 1
        Me.pPrev.Text = "On desktop"
        Me.pPrev.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'mon
        '
        Me.mon.Controls.Add(Me.monScreen)
        Me.mon.Controls.Add(Me.tbar)
        Me.mon.BorderColor = System.Drawing.Color.FromArgb(70, 60, 110)
        Me.mon.BorderRadius = 18
        Me.mon.BorderThickness = 2
        Me.mon.FillColor = System.Drawing.Color.FromArgb(8, 6, 16)
        Me.mon.Location = New System.Drawing.Point(50, 52)
        Me.mon.Name = "mon"
        Me.mon.Size = New System.Drawing.Size(360, 214)
        Me.mon.TabIndex = 2
        '
        'monScreen
        '
        Me.monScreen.BorderRadius = 10
        Me.monScreen.GradientAngle = 45.0!
        Me.monScreen.GradientType = monstermcGuiDll.MGradientType.Radial
        Me.monScreen.Location = New System.Drawing.Point(10, 10)
        Me.monScreen.Name = "monScreen"
        Me.monScreen.Preset = monstermcGuiDll.MGradientPreset.Aurora
        Me.monScreen.ShowShadow = False
        Me.monScreen.Size = New System.Drawing.Size(340, 168)
        Me.monScreen.TabIndex = 0
        '
        'tbar
        '
        Me.tbar.Controls.Add(Me.tbi0)
        Me.tbar.Controls.Add(Me.tbi1)
        Me.tbar.Controls.Add(Me.tbi2)
        Me.tbar.Controls.Add(Me.tbi3)
        Me.tbar.Controls.Add(Me.tbi4)
        Me.tbar.BorderRadius = 6
        Me.tbar.BorderThickness = 0
        Me.tbar.FillColor = System.Drawing.Color.FromArgb(20, 16, 36)
        Me.tbar.Location = New System.Drawing.Point(10, 184)
        Me.tbar.Name = "tbar"
        Me.tbar.Size = New System.Drawing.Size(340, 20)
        Me.tbar.TabIndex = 1
        '
        'tbi0
        '
        Me.tbi0.Location = New System.Drawing.Point(8, 3)
        Me.tbi0.Name = "tbi0"
        Me.tbi0.PlaceholderColor = System.Drawing.Color.FromArgb(244, 63, 150)
        Me.tbi0.RingColor = System.Drawing.Color.White
        Me.tbi0.RingColor2 = System.Drawing.Color.FromArgb(244, 63, 150)
        Me.tbi0.RingThickness = 2
        Me.tbi0.ShowInitials = False
        Me.tbi0.Size = New System.Drawing.Size(14, 14)
        Me.tbi0.TabIndex = 0
        Me.tbi0.Text = " "
        '
        'tbi1
        '
        Me.tbi1.Location = New System.Drawing.Point(34, 3)
        Me.tbi1.Name = "tbi1"
        Me.tbi1.PlaceholderColor = System.Drawing.Color.FromArgb(139, 92, 246)
        Me.tbi1.RingColor = System.Drawing.Color.White
        Me.tbi1.RingColor2 = System.Drawing.Color.FromArgb(139, 92, 246)
        Me.tbi1.RingThickness = 2
        Me.tbi1.ShowInitials = False
        Me.tbi1.Size = New System.Drawing.Size(14, 14)
        Me.tbi1.TabIndex = 1
        Me.tbi1.Text = " "
        '
        'tbi2
        '
        Me.tbi2.Location = New System.Drawing.Point(60, 3)
        Me.tbi2.Name = "tbi2"
        Me.tbi2.PlaceholderColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.tbi2.RingColor = System.Drawing.Color.White
        Me.tbi2.RingColor2 = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.tbi2.RingThickness = 2
        Me.tbi2.ShowInitials = False
        Me.tbi2.Size = New System.Drawing.Size(14, 14)
        Me.tbi2.TabIndex = 2
        Me.tbi2.Text = " "
        '
        'tbi3
        '
        Me.tbi3.Location = New System.Drawing.Point(86, 3)
        Me.tbi3.Name = "tbi3"
        Me.tbi3.PlaceholderColor = System.Drawing.Color.FromArgb(250, 204, 21)
        Me.tbi3.RingColor = System.Drawing.Color.White
        Me.tbi3.RingColor2 = System.Drawing.Color.FromArgb(250, 204, 21)
        Me.tbi3.RingThickness = 2
        Me.tbi3.ShowInitials = False
        Me.tbi3.Size = New System.Drawing.Size(14, 14)
        Me.tbi3.TabIndex = 3
        Me.tbi3.Text = " "
        '
        'tbi4
        '
        Me.tbi4.Location = New System.Drawing.Point(112, 3)
        Me.tbi4.Name = "tbi4"
        Me.tbi4.PlaceholderColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.tbi4.RingColor = System.Drawing.Color.White
        Me.tbi4.RingColor2 = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.tbi4.RingThickness = 2
        Me.tbi4.ShowInitials = False
        Me.tbi4.Size = New System.Drawing.Size(14, 14)
        Me.tbi4.TabIndex = 4
        Me.tbi4.Text = " "
        '
        'standN
        '
        Me.standN.BorderRadius = 6
        Me.standN.BorderThickness = 0
        Me.standN.FillColor = System.Drawing.Color.FromArgb(30, 24, 52)
        Me.standN.Location = New System.Drawing.Point(190, 268)
        Me.standN.Name = "standN"
        Me.standN.Size = New System.Drawing.Size(80, 14)
        Me.standN.TabIndex = 3
        '
        'standB
        '
        Me.standB.BorderRadius = 5
        Me.standB.BorderThickness = 0
        Me.standB.FillColor = System.Drawing.Color.FromArgb(40, 32, 68)
        Me.standB.Location = New System.Drawing.Point(150, 282)
        Me.standB.Name = "standB"
        Me.standB.Size = New System.Drawing.Size(160, 10)
        Me.standB.TabIndex = 4
        '
        'lblPrevS
        '
        Me.lblPrevS.AutoSize = False
        Me.lblPrevS.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPrevS.ForeColor = System.Drawing.Color.FromArgb(150, 142, 180)
        Me.lblPrevS.Location = New System.Drawing.Point(24, 296)
        Me.lblPrevS.Name = "lblPrevS"
        Me.lblPrevS.Size = New System.Drawing.Size(412, 20)
        Me.lblPrevS.TabIndex = 5
        Me.lblPrevS.Text = "Monitor 1  -  2560 x 1440  -  Fill"
        Me.lblPrevS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cardAdj
        '
        Me.cardAdj.Controls.Add(Me.lblAdjT)
        Me.cardAdj.Controls.Add(Me.lblAd0)
        Me.cardAdj.Controls.Add(Me.tbAd0)
        Me.cardAdj.Controls.Add(Me.lblAv0)
        Me.cardAdj.Controls.Add(Me.lblAd1)
        Me.cardAdj.Controls.Add(Me.tbAd1)
        Me.cardAdj.Controls.Add(Me.lblAv1)
        Me.cardAdj.Controls.Add(Me.lblAd2)
        Me.cardAdj.Controls.Add(Me.tbAd2)
        Me.cardAdj.Controls.Add(Me.lblAv2)
        Me.cardAdj.Controls.Add(Me.lblFit)
        Me.cardAdj.Controls.Add(Me.rdoFit0)
        Me.cardAdj.Controls.Add(Me.rdoFit1)
        Me.cardAdj.Controls.Add(Me.rdoFit2)
        Me.cardAdj.Controls.Add(Me.rdoFit3)
        Me.cardAdj.Controls.Add(Me.chkAll)
        Me.cardAdj.BorderColor = System.Drawing.Color.FromArgb(52, 44, 84)
        Me.cardAdj.BorderRadius = 18
        Me.cardAdj.BorderThickness = 1
        Me.cardAdj.FillColor = System.Drawing.Color.FromArgb(24, 20, 42)
        Me.cardAdj.Location = New System.Drawing.Point(908, 358)
        Me.cardAdj.Name = "cardAdj"
        Me.cardAdj.Size = New System.Drawing.Size(460, 262)
        Me.cardAdj.TabIndex = 26
        '
        'lblAdjT
        '
        Me.lblAdjT.AutoSize = False
        Me.lblAdjT.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblAdjT.ForeColor = System.Drawing.Color.FromArgb(244, 240, 252)
        Me.lblAdjT.Location = New System.Drawing.Point(24, 14)
        Me.lblAdjT.Name = "lblAdjT"
        Me.lblAdjT.Size = New System.Drawing.Size(240, 26)
        Me.lblAdjT.TabIndex = 0
        Me.lblAdjT.Text = "Adjust"
        Me.lblAdjT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblAd0
        '
        Me.lblAd0.AutoSize = False
        Me.lblAd0.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblAd0.ForeColor = System.Drawing.Color.FromArgb(244, 240, 252)
        Me.lblAd0.Location = New System.Drawing.Point(24, 50)
        Me.lblAd0.Name = "lblAd0"
        Me.lblAd0.Size = New System.Drawing.Size(100, 28)
        Me.lblAd0.TabIndex = 1
        Me.lblAd0.Text = "Brightness"
        Me.lblAd0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tbAd0
        '
        Me.tbAd0.AccentColor = System.Drawing.Color.FromArgb(244, 63, 150)
        Me.tbAd0.FillColor = System.Drawing.Color.FromArgb(244, 63, 150)
        Me.tbAd0.FillColor2 = System.Drawing.Color.FromArgb(139, 92, 246)
        Me.tbAd0.Location = New System.Drawing.Point(130, 48)
        Me.tbAd0.Maximum = 100
        Me.tbAd0.Minimum = 0
        Me.tbAd0.Name = "tbAd0"
        Me.tbAd0.Size = New System.Drawing.Size(230, 32)
        Me.tbAd0.TabIndex = 2
        Me.tbAd0.ThumbColor = System.Drawing.Color.White
        Me.tbAd0.TrackColor = System.Drawing.Color.FromArgb(50, 42, 84)
        Me.tbAd0.Value = 72
        '
        'lblAv0
        '
        Me.lblAv0.AutoSize = False
        Me.lblAv0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblAv0.ForeColor = System.Drawing.Color.FromArgb(150, 142, 180)
        Me.lblAv0.Location = New System.Drawing.Point(370, 50)
        Me.lblAv0.Name = "lblAv0"
        Me.lblAv0.Size = New System.Drawing.Size(66, 28)
        Me.lblAv0.TabIndex = 3
        Me.lblAv0.Text = "72 %"
        Me.lblAv0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblAd1
        '
        Me.lblAd1.AutoSize = False
        Me.lblAd1.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblAd1.ForeColor = System.Drawing.Color.FromArgb(244, 240, 252)
        Me.lblAd1.Location = New System.Drawing.Point(24, 94)
        Me.lblAd1.Name = "lblAd1"
        Me.lblAd1.Size = New System.Drawing.Size(100, 28)
        Me.lblAd1.TabIndex = 4
        Me.lblAd1.Text = "Blur"
        Me.lblAd1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tbAd1
        '
        Me.tbAd1.AccentColor = System.Drawing.Color.FromArgb(244, 63, 150)
        Me.tbAd1.FillColor = System.Drawing.Color.FromArgb(244, 63, 150)
        Me.tbAd1.FillColor2 = System.Drawing.Color.FromArgb(139, 92, 246)
        Me.tbAd1.Location = New System.Drawing.Point(130, 92)
        Me.tbAd1.Maximum = 100
        Me.tbAd1.Minimum = 0
        Me.tbAd1.Name = "tbAd1"
        Me.tbAd1.Size = New System.Drawing.Size(230, 32)
        Me.tbAd1.TabIndex = 5
        Me.tbAd1.ThumbColor = System.Drawing.Color.White
        Me.tbAd1.TrackColor = System.Drawing.Color.FromArgb(50, 42, 84)
        Me.tbAd1.Value = 18
        '
        'lblAv1
        '
        Me.lblAv1.AutoSize = False
        Me.lblAv1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblAv1.ForeColor = System.Drawing.Color.FromArgb(150, 142, 180)
        Me.lblAv1.Location = New System.Drawing.Point(370, 94)
        Me.lblAv1.Name = "lblAv1"
        Me.lblAv1.Size = New System.Drawing.Size(66, 28)
        Me.lblAv1.TabIndex = 6
        Me.lblAv1.Text = "18 %"
        Me.lblAv1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblAd2
        '
        Me.lblAd2.AutoSize = False
        Me.lblAd2.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblAd2.ForeColor = System.Drawing.Color.FromArgb(244, 240, 252)
        Me.lblAd2.Location = New System.Drawing.Point(24, 138)
        Me.lblAd2.Name = "lblAd2"
        Me.lblAd2.Size = New System.Drawing.Size(100, 28)
        Me.lblAd2.TabIndex = 7
        Me.lblAd2.Text = "Saturation"
        Me.lblAd2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tbAd2
        '
        Me.tbAd2.AccentColor = System.Drawing.Color.FromArgb(244, 63, 150)
        Me.tbAd2.FillColor = System.Drawing.Color.FromArgb(244, 63, 150)
        Me.tbAd2.FillColor2 = System.Drawing.Color.FromArgb(139, 92, 246)
        Me.tbAd2.Location = New System.Drawing.Point(130, 136)
        Me.tbAd2.Maximum = 100
        Me.tbAd2.Minimum = 0
        Me.tbAd2.Name = "tbAd2"
        Me.tbAd2.Size = New System.Drawing.Size(230, 32)
        Me.tbAd2.TabIndex = 8
        Me.tbAd2.ThumbColor = System.Drawing.Color.White
        Me.tbAd2.TrackColor = System.Drawing.Color.FromArgb(50, 42, 84)
        Me.tbAd2.Value = 64
        '
        'lblAv2
        '
        Me.lblAv2.AutoSize = False
        Me.lblAv2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblAv2.ForeColor = System.Drawing.Color.FromArgb(150, 142, 180)
        Me.lblAv2.Location = New System.Drawing.Point(370, 138)
        Me.lblAv2.Name = "lblAv2"
        Me.lblAv2.Size = New System.Drawing.Size(66, 28)
        Me.lblAv2.TabIndex = 9
        Me.lblAv2.Text = "64 %"
        Me.lblAv2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblFit
        '
        Me.lblFit.AutoSize = False
        Me.lblFit.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblFit.ForeColor = System.Drawing.Color.FromArgb(244, 240, 252)
        Me.lblFit.Location = New System.Drawing.Point(24, 188)
        Me.lblFit.Name = "lblFit"
        Me.lblFit.Size = New System.Drawing.Size(60, 24)
        Me.lblFit.TabIndex = 10
        Me.lblFit.Text = "Fit"
        Me.lblFit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rdoFit0
        '
        Me.rdoFit0.Checked = True
        Me.rdoFit0.CheckedColor = System.Drawing.Color.FromArgb(244, 63, 150)
        Me.rdoFit0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rdoFit0.ForeColor = System.Drawing.Color.FromArgb(244, 240, 252)
        Me.rdoFit0.GroupName = "grpFit"
        Me.rdoFit0.Location = New System.Drawing.Point(110, 190)
        Me.rdoFit0.Name = "rdoFit0"
        Me.rdoFit0.RadioStyle = monstermcGuiDll.MRadioStyle.Dot
        Me.rdoFit0.ShowGlow = True
        Me.rdoFit0.Size = New System.Drawing.Size(84, 24)
        Me.rdoFit0.TabIndex = 11
        Me.rdoFit0.Text = "Fill"
        '
        'rdoFit1
        '
        Me.rdoFit1.Checked = False
        Me.rdoFit1.CheckedColor = System.Drawing.Color.FromArgb(244, 63, 150)
        Me.rdoFit1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rdoFit1.ForeColor = System.Drawing.Color.FromArgb(244, 240, 252)
        Me.rdoFit1.GroupName = "grpFit"
        Me.rdoFit1.Location = New System.Drawing.Point(196, 190)
        Me.rdoFit1.Name = "rdoFit1"
        Me.rdoFit1.RadioStyle = monstermcGuiDll.MRadioStyle.Dot
        Me.rdoFit1.ShowGlow = True
        Me.rdoFit1.Size = New System.Drawing.Size(84, 24)
        Me.rdoFit1.TabIndex = 12
        Me.rdoFit1.Text = "Fit"
        '
        'rdoFit2
        '
        Me.rdoFit2.Checked = False
        Me.rdoFit2.CheckedColor = System.Drawing.Color.FromArgb(244, 63, 150)
        Me.rdoFit2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rdoFit2.ForeColor = System.Drawing.Color.FromArgb(244, 240, 252)
        Me.rdoFit2.GroupName = "grpFit"
        Me.rdoFit2.Location = New System.Drawing.Point(282, 190)
        Me.rdoFit2.Name = "rdoFit2"
        Me.rdoFit2.RadioStyle = monstermcGuiDll.MRadioStyle.Dot
        Me.rdoFit2.ShowGlow = True
        Me.rdoFit2.Size = New System.Drawing.Size(84, 24)
        Me.rdoFit2.TabIndex = 13
        Me.rdoFit2.Text = "Stretch"
        '
        'rdoFit3
        '
        Me.rdoFit3.Checked = False
        Me.rdoFit3.CheckedColor = System.Drawing.Color.FromArgb(244, 63, 150)
        Me.rdoFit3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rdoFit3.ForeColor = System.Drawing.Color.FromArgb(244, 240, 252)
        Me.rdoFit3.GroupName = "grpFit"
        Me.rdoFit3.Location = New System.Drawing.Point(368, 190)
        Me.rdoFit3.Name = "rdoFit3"
        Me.rdoFit3.RadioStyle = monstermcGuiDll.MRadioStyle.Dot
        Me.rdoFit3.ShowGlow = True
        Me.rdoFit3.Size = New System.Drawing.Size(84, 24)
        Me.rdoFit3.TabIndex = 14
        Me.rdoFit3.Text = "Tile"
        '
        'chkAll
        '
        Me.chkAll.Checked = True
        Me.chkAll.CheckedColor = System.Drawing.Color.FromArgb(244, 63, 150)
        Me.chkAll.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.chkAll.ForeColor = System.Drawing.Color.FromArgb(244, 240, 252)
        Me.chkAll.HoverHalo = True
        Me.chkAll.Location = New System.Drawing.Point(24, 224)
        Me.chkAll.Name = "chkAll"
        Me.chkAll.Size = New System.Drawing.Size(300, 24)
        Me.chkAll.TabIndex = 15
        Me.chkAll.Text = "Apply to all monitors"
        '
        'cardPal
        '
        Me.cardPal.Controls.Add(Me.lblPalT)
        Me.cardPal.Controls.Add(Me.sw0)
        Me.cardPal.Controls.Add(Me.sw1)
        Me.cardPal.Controls.Add(Me.sw2)
        Me.cardPal.Controls.Add(Me.sw3)
        Me.cardPal.Controls.Add(Me.sw4)
        Me.cardPal.Controls.Add(Me.sw5)
        Me.cardPal.Controls.Add(Me.sw6)
        Me.cardPal.Controls.Add(Me.lblPalH)
        Me.cardPal.BorderColor = System.Drawing.Color.FromArgb(52, 44, 84)
        Me.cardPal.BorderRadius = 18
        Me.cardPal.BorderThickness = 1
        Me.cardPal.FillColor = System.Drawing.Color.FromArgb(24, 20, 42)
        Me.cardPal.Location = New System.Drawing.Point(908, 636)
        Me.cardPal.Name = "cardPal"
        Me.cardPal.Size = New System.Drawing.Size(460, 144)
        Me.cardPal.TabIndex = 27
        '
        'lblPalT
        '
        Me.lblPalT.AutoSize = False
        Me.lblPalT.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblPalT.ForeColor = System.Drawing.Color.FromArgb(244, 240, 252)
        Me.lblPalT.Location = New System.Drawing.Point(24, 12)
        Me.lblPalT.Name = "lblPalT"
        Me.lblPalT.Size = New System.Drawing.Size(300, 26)
        Me.lblPalT.TabIndex = 0
        Me.lblPalT.Text = "Palette from this picture"
        Me.lblPalT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sw0
        '
        Me.sw0.Location = New System.Drawing.Point(24, 50)
        Me.sw0.Name = "sw0"
        Me.sw0.PlaceholderColor = System.Drawing.Color.FromArgb(244, 63, 150)
        Me.sw0.RingColor = System.Drawing.Color.White
        Me.sw0.RingColor2 = System.Drawing.Color.FromArgb(244, 63, 150)
        Me.sw0.RingThickness = 2
        Me.sw0.ShowInitials = False
        Me.sw0.Size = New System.Drawing.Size(48, 48)
        Me.sw0.TabIndex = 1
        Me.sw0.Text = " "
        '
        'sw1
        '
        Me.sw1.Location = New System.Drawing.Point(84, 50)
        Me.sw1.Name = "sw1"
        Me.sw1.PlaceholderColor = System.Drawing.Color.FromArgb(139, 92, 246)
        Me.sw1.RingColor = System.Drawing.Color.White
        Me.sw1.RingColor2 = System.Drawing.Color.FromArgb(139, 92, 246)
        Me.sw1.RingThickness = 2
        Me.sw1.ShowInitials = False
        Me.sw1.Size = New System.Drawing.Size(48, 48)
        Me.sw1.TabIndex = 2
        Me.sw1.Text = " "
        '
        'sw2
        '
        Me.sw2.Location = New System.Drawing.Point(144, 50)
        Me.sw2.Name = "sw2"
        Me.sw2.PlaceholderColor = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.sw2.RingColor = System.Drawing.Color.White
        Me.sw2.RingColor2 = System.Drawing.Color.FromArgb(56, 189, 248)
        Me.sw2.RingThickness = 2
        Me.sw2.ShowInitials = False
        Me.sw2.Size = New System.Drawing.Size(48, 48)
        Me.sw2.TabIndex = 3
        Me.sw2.Text = " "
        '
        'sw3
        '
        Me.sw3.Location = New System.Drawing.Point(204, 50)
        Me.sw3.Name = "sw3"
        Me.sw3.PlaceholderColor = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.sw3.RingColor = System.Drawing.Color.White
        Me.sw3.RingColor2 = System.Drawing.Color.FromArgb(52, 211, 153)
        Me.sw3.RingThickness = 2
        Me.sw3.ShowInitials = False
        Me.sw3.Size = New System.Drawing.Size(48, 48)
        Me.sw3.TabIndex = 4
        Me.sw3.Text = " "
        '
        'sw4
        '
        Me.sw4.Location = New System.Drawing.Point(264, 50)
        Me.sw4.Name = "sw4"
        Me.sw4.PlaceholderColor = System.Drawing.Color.FromArgb(250, 204, 21)
        Me.sw4.RingColor = System.Drawing.Color.White
        Me.sw4.RingColor2 = System.Drawing.Color.FromArgb(250, 204, 21)
        Me.sw4.RingThickness = 2
        Me.sw4.ShowInitials = False
        Me.sw4.Size = New System.Drawing.Size(48, 48)
        Me.sw4.TabIndex = 5
        Me.sw4.Text = " "
        '
        'sw5
        '
        Me.sw5.Location = New System.Drawing.Point(324, 50)
        Me.sw5.Name = "sw5"
        Me.sw5.PlaceholderColor = System.Drawing.Color.FromArgb(251, 113, 133)
        Me.sw5.RingColor = System.Drawing.Color.White
        Me.sw5.RingColor2 = System.Drawing.Color.FromArgb(251, 113, 133)
        Me.sw5.RingThickness = 2
        Me.sw5.ShowInitials = False
        Me.sw5.Size = New System.Drawing.Size(48, 48)
        Me.sw5.TabIndex = 6
        Me.sw5.Text = " "
        '
        'sw6
        '
        Me.sw6.Location = New System.Drawing.Point(384, 50)
        Me.sw6.Name = "sw6"
        Me.sw6.PlaceholderColor = System.Drawing.Color.FromArgb(30, 27, 75)
        Me.sw6.RingColor = System.Drawing.Color.White
        Me.sw6.RingColor2 = System.Drawing.Color.FromArgb(30, 27, 75)
        Me.sw6.RingThickness = 2
        Me.sw6.ShowInitials = False
        Me.sw6.Size = New System.Drawing.Size(48, 48)
        Me.sw6.TabIndex = 7
        Me.sw6.Text = " "
        '
        'lblPalH
        '
        Me.lblPalH.AutoSize = False
        Me.lblPalH.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPalH.ForeColor = System.Drawing.Color.FromArgb(150, 142, 180)
        Me.lblPalH.Location = New System.Drawing.Point(24, 108)
        Me.lblPalH.Name = "lblPalH"
        Me.lblPalH.Size = New System.Drawing.Size(412, 20)
        Me.lblPalH.TabIndex = 8
        Me.lblPalH.Text = "Tap a colour to find similar wallpapers"
        Me.lblPalH.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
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
        'FormLuminaWalls
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(14, 12, 26)
        Me.ClientSize = New System.Drawing.Size(1400, 860)
        Me.Controls.Add(Me.bg)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormLuminaWalls"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Lumina Walls"
        Me.bg.ResumeLayout(False)
        Me.header.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.hero.ResumeLayout(False)
        Me.cardAuto.ResumeLayout(False)
        Me.cardPrev.ResumeLayout(False)
        Me.mon.ResumeLayout(False)
        Me.tbar.ResumeLayout(False)
        Me.cardAdj.ResumeLayout(False)
        Me.cardPal.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents bg As monstermcGuiDll.MGradientPanel
    Friend WithEvents header As monstermcGuiDll.MPanel
    Friend WithEvents avBrand As monstermcGuiDll.MCircleButton
    Friend WithEvents lblBrand As monstermcGuiDll.MLabel
    Friend WithEvents lblBrandSub As monstermcGuiDll.MLabel
    Friend WithEvents tab0 As monstermcGuiDll.MChip
    Friend WithEvents tab1 As monstermcGuiDll.MChip
    Friend WithEvents tab2 As monstermcGuiDll.MChip
    Friend WithEvents tab3 As monstermcGuiDll.MChip
    Friend WithEvents tab4 As monstermcGuiDll.MChip
    Friend WithEvents txtSearch As monstermcGuiDll.MTextBox
    Friend WithEvents ctlBox As monstermcGuiDll.MControlBox
    Friend WithEvents pnlRoot As monstermcGuiDll.MContainer
    Friend WithEvents hero As monstermcGuiDll.MGradientPanel
    Friend WithEvents heroL1 As monstermcGuiDll.MGradientPanel
    Friend WithEvents heroL2 As monstermcGuiDll.MGradientPanel
    Friend WithEvents pFeat As monstermcGuiDll.MLabel
    Friend WithEvents lblHT As monstermcGuiDll.MLabel
    Friend WithEvents lblHS As monstermcGuiDll.MLabel
    Friend WithEvents rateHero As monstermcGuiDll.MRatingStar
    Friend WithEvents lblHRes As monstermcGuiDll.MLabel
    Friend WithEvents btnSetWall As monstermcGuiDll.MGradientButton
    Friend WithEvents btnHeart As monstermcGuiDll.MCircleButton
    Friend WithEvents lblTrend As monstermcGuiDll.MLabel
    Friend WithEvents chip0 As monstermcGuiDll.MChip
    Friend WithEvents chip1 As monstermcGuiDll.MChip
    Friend WithEvents chip2 As monstermcGuiDll.MChip
    Friend WithEvents chip3 As monstermcGuiDll.MChip
    Friend WithEvents chip4 As monstermcGuiDll.MChip
    Friend WithEvents th0 As monstermcGuiDll.MGradientPanel
    Friend WithEvents tn0 As monstermcGuiDll.MLabel
    Friend WithEvents tr0 As monstermcGuiDll.MLabel
    Friend WithEvents th1 As monstermcGuiDll.MGradientPanel
    Friend WithEvents tn1 As monstermcGuiDll.MLabel
    Friend WithEvents tr1 As monstermcGuiDll.MLabel
    Friend WithEvents th2 As monstermcGuiDll.MGradientPanel
    Friend WithEvents tn2 As monstermcGuiDll.MLabel
    Friend WithEvents tr2 As monstermcGuiDll.MLabel
    Friend WithEvents th3 As monstermcGuiDll.MGradientPanel
    Friend WithEvents tn3 As monstermcGuiDll.MLabel
    Friend WithEvents tr3 As monstermcGuiDll.MLabel
    Friend WithEvents th4 As monstermcGuiDll.MGradientPanel
    Friend WithEvents tn4 As monstermcGuiDll.MLabel
    Friend WithEvents tr4 As monstermcGuiDll.MLabel
    Friend WithEvents cardAuto As monstermcGuiDll.MPanel
    Friend WithEvents lblAuto As monstermcGuiDll.MLabel
    Friend WithEvents lblAuto2 As monstermcGuiDll.MLabel
    Friend WithEvents swAuto As monstermcGuiDll.MToggleSwitch
    Friend WithEvents cmbEvery As monstermcGuiDll.MComboBox
    Friend WithEvents dlWall As monstermcGuiDll.MDownloadButton
    Friend WithEvents cardPrev As monstermcGuiDll.MPanel
    Friend WithEvents lblPrevT As monstermcGuiDll.MLabel
    Friend WithEvents pPrev As monstermcGuiDll.MLabel
    Friend WithEvents mon As monstermcGuiDll.MPanel
    Friend WithEvents monScreen As monstermcGuiDll.MGradientPanel
    Friend WithEvents tbar As monstermcGuiDll.MPanel
    Friend WithEvents tbi0 As monstermcGuiDll.MCircleButton
    Friend WithEvents tbi1 As monstermcGuiDll.MCircleButton
    Friend WithEvents tbi2 As monstermcGuiDll.MCircleButton
    Friend WithEvents tbi3 As monstermcGuiDll.MCircleButton
    Friend WithEvents tbi4 As monstermcGuiDll.MCircleButton
    Friend WithEvents standN As monstermcGuiDll.MPanel
    Friend WithEvents standB As monstermcGuiDll.MPanel
    Friend WithEvents lblPrevS As monstermcGuiDll.MLabel
    Friend WithEvents cardAdj As monstermcGuiDll.MPanel
    Friend WithEvents lblAdjT As monstermcGuiDll.MLabel
    Friend WithEvents lblAd0 As monstermcGuiDll.MLabel
    Friend WithEvents tbAd0 As monstermcGuiDll.MTrackBar
    Friend WithEvents lblAv0 As monstermcGuiDll.MLabel
    Friend WithEvents lblAd1 As monstermcGuiDll.MLabel
    Friend WithEvents tbAd1 As monstermcGuiDll.MTrackBar
    Friend WithEvents lblAv1 As monstermcGuiDll.MLabel
    Friend WithEvents lblAd2 As monstermcGuiDll.MLabel
    Friend WithEvents tbAd2 As monstermcGuiDll.MTrackBar
    Friend WithEvents lblAv2 As monstermcGuiDll.MLabel
    Friend WithEvents lblFit As monstermcGuiDll.MLabel
    Friend WithEvents rdoFit0 As monstermcGuiDll.MRadioButton
    Friend WithEvents rdoFit1 As monstermcGuiDll.MRadioButton
    Friend WithEvents rdoFit2 As monstermcGuiDll.MRadioButton
    Friend WithEvents rdoFit3 As monstermcGuiDll.MRadioButton
    Friend WithEvents chkAll As monstermcGuiDll.MCheckBox
    Friend WithEvents cardPal As monstermcGuiDll.MPanel
    Friend WithEvents lblPalT As monstermcGuiDll.MLabel
    Friend WithEvents sw0 As monstermcGuiDll.MCircleButton
    Friend WithEvents sw1 As monstermcGuiDll.MCircleButton
    Friend WithEvents sw2 As monstermcGuiDll.MCircleButton
    Friend WithEvents sw3 As monstermcGuiDll.MCircleButton
    Friend WithEvents sw4 As monstermcGuiDll.MCircleButton
    Friend WithEvents sw5 As monstermcGuiDll.MCircleButton
    Friend WithEvents sw6 As monstermcGuiDll.MCircleButton
    Friend WithEvents lblPalH As monstermcGuiDll.MLabel
    Friend WithEvents shadow As monstermcGuiDll.MShadowForm
    Friend WithEvents resizer As monstermcGuiDll.MResizeForm
    Friend WithEvents dragger As monstermcGuiDll.MDragControl
    Friend WithEvents closer As monstermcGuiDll.MCloseForm
End Class