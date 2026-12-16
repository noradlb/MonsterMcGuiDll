' monstermcGui Test Desgin Libary - Design 13: "Link Forge" (dark, frameless, no theme frame)
' Window chrome is built from standalone components: MGradientPanel + MPanel header + MControlBox + MShadowForm + MResizeForm + MDragControl + MCloseForm.
' Add a Form named FormLinkForge and replace its Designer file with this one.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormLinkForge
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
        Dim MComboItem10 As monstermcGuiDll.MComboItem = New monstermcGuiDll.MComboItem()
        Dim MComboItem11 As monstermcGuiDll.MComboItem = New monstermcGuiDll.MComboItem()
        Dim MComboItem12 As monstermcGuiDll.MComboItem = New monstermcGuiDll.MComboItem()
        Dim MComboItem7 As monstermcGuiDll.MComboItem = New monstermcGuiDll.MComboItem()
        Dim MComboItem8 As monstermcGuiDll.MComboItem = New monstermcGuiDll.MComboItem()
        Dim MComboItem9 As monstermcGuiDll.MComboItem = New monstermcGuiDll.MComboItem()
        Me.bg = New monstermcGuiDll.MGradientPanel()
        Me.header = New monstermcGuiDll.MPanel()
        Me.avBrand = New monstermcGuiDll.MCircleButton()
        Me.lblBrand = New monstermcGuiDll.MLabel()
        Me.lblBrandSub = New monstermcGuiDll.MLabel()
        Me.cmbLang = New monstermcGuiDll.MComboBox()
        Me.lnkSite = New monstermcGuiDll.MLinkLabel()
        Me.ctlBox = New monstermcGuiDll.MControlBox()
        Me.pnlRoot = New monstermcGuiDll.MContainer()
        Me.cardSrc = New monstermcGuiDll.MPanel()
        Me.lblSrcT = New monstermcGuiDll.MLabel()
        Me.pSrc = New monstermcGuiDll.MLabel()
        Me.txtUrl = New monstermcGuiDll.MTextBox()
        Me.btnAdd = New monstermcGuiDll.MGradientButton()
        Me.txtHash = New monstermcGuiDll.MTextBox()
        Me.btnRemove = New monstermcGuiDll.MGradientButton()
        Me.txtAlt = New monstermcGuiDll.MTextBox()
        Me.sepSrc = New monstermcGuiDll.MHSeparator()
        Me.lblList = New monstermcGuiDll.MLabel()
        Me.cmbLinks = New monstermcGuiDll.MComboBox()
        Me.lblHint = New monstermcGuiDll.MLabel()
        Me.pbSrc = New monstermcGuiDll.MProgressBar()
        Me.grpName = New monstermcGuiDll.MGroupBox()
        Me.rbUrl = New monstermcGuiDll.MRadioButton()
        Me.rbCustom = New monstermcGuiDll.MRadioButton()
        Me.txtCustom = New monstermcGuiDll.MTextBox()
        Me.rbRandom = New monstermcGuiDll.MRadioButton()
        Me.cardOpt = New monstermcGuiDll.MPanel()
        Me.lblOptT = New monstermcGuiDll.MLabel()
        Me.swOpt0 = New monstermcGuiDll.MToggleSwitch()
        Me.lblOpt0 = New monstermcGuiDll.MLabel()
        Me.swOpt1 = New monstermcGuiDll.MToggleSwitch()
        Me.lblOpt1 = New monstermcGuiDll.MLabel()
        Me.swOpt2 = New monstermcGuiDll.MToggleSwitch()
        Me.lblOpt2 = New monstermcGuiDll.MLabel()
        Me.cardGo = New monstermcGuiDll.MPanel()
        Me.lblGoT = New monstermcGuiDll.MLabel()
        Me.chip0 = New monstermcGuiDll.MChip()
        Me.chip1 = New monstermcGuiDll.MChip()
        Me.chip2 = New monstermcGuiDll.MChip()
        Me.chip3 = New monstermcGuiDll.MChip()
        Me.txtOut = New monstermcGuiDll.MTextBox()
        Me.btnBrowse = New monstermcGuiDll.MButtonHoverEffect()
        Me.btnCreate = New monstermcGuiDll.MGradientButton()
        Me.btnBat = New monstermcGuiDll.MGradientButton()
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.bg.SuspendLayout()
        Me.header.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.cardSrc.SuspendLayout()
        Me.grpName.SuspendLayout()
        Me.cardOpt.SuspendLayout()
        Me.cardGo.SuspendLayout()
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
        Me.bg.EndColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(14, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.bg.GradientAngle = 135.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.bg.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bg.Size = New System.Drawing.Size(771, 607)
        Me.bg.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bg.StartColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(11, Byte), Integer), CType(CType(22, Byte), Integer))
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
        Me.header.Controls.Add(Me.avBrand)
        Me.header.Controls.Add(Me.lblBrand)
        Me.header.Controls.Add(Me.lblBrandSub)
        Me.header.Controls.Add(Me.cmbLang)
        Me.header.Controls.Add(Me.lnkSite)
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.Elevation = 2
        Me.header.FillColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(19, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.header.FillGradientColor = System.Drawing.Color.Empty
        Me.header.HoverBorderColor = System.Drawing.Color.Empty
        Me.header.HoverFillColor = System.Drawing.Color.Empty
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.header.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.header.ShowShadow = True
        Me.header.Size = New System.Drawing.Size(771, 49)
        Me.header.TabIndex = 0
        '
        'avBrand
        '
        Me.avBrand.BackColor = System.Drawing.Color.Transparent
        Me.avBrand.BadgeBorderColor = System.Drawing.Color.White
        Me.avBrand.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avBrand.BadgeTextColor = System.Drawing.Color.White
        Me.avBrand.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avBrand.BorderRadius = 9999
        Me.avBrand.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avBrand.CheckedRingColor = System.Drawing.Color.Empty
        Me.avBrand.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avBrand.Circular = True
        Me.avBrand.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avBrand.ClipImage = True
        Me.avBrand.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avBrand.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avBrand.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avBrand.FillColor = System.Drawing.Color.Transparent
        Me.avBrand.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.avBrand.ForeColor = System.Drawing.Color.White
        Me.avBrand.HoverColor = System.Drawing.Color.Transparent
        Me.avBrand.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.HoverRingColor = System.Drawing.Color.Empty
        Me.avBrand.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avBrand.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avBrand.ImagePadding = 0
        Me.avBrand.Location = New System.Drawing.Point(15, 5)
        Me.avBrand.Name = "avBrand"
        Me.avBrand.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.avBrand.PressedColor = System.Drawing.Color.Transparent
        Me.avBrand.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avBrand.RingColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.avBrand.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.avBrand.RingThickness = 2
        Me.avBrand.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avBrand.Size = New System.Drawing.Size(38, 38)
        Me.avBrand.TabIndex = 0
        Me.avBrand.Text = "LF"
        Me.avBrand.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avBrand.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avBrand.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avBrand.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblBrand
        '
        Me.lblBrand.AnimationColor = System.Drawing.Color.Empty
        Me.lblBrand.BackGradientColor = System.Drawing.Color.Empty
        Me.lblBrand.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblBrand.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblBrand.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblBrand.GlowColor = System.Drawing.Color.Empty
        Me.lblBrand.HighlightColor = System.Drawing.Color.Empty
        Me.lblBrand.LineColor = System.Drawing.Color.Empty
        Me.lblBrand.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBrand.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBrand.Location = New System.Drawing.Point(62, 9)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.OutlineColor = System.Drawing.Color.Empty
        Me.lblBrand.ShadowColor = System.Drawing.Color.Empty
        Me.lblBrand.Size = New System.Drawing.Size(103, 31)
        Me.lblBrand.TabIndex = 1
        Me.lblBrand.Text = "LinkForge"
        Me.lblBrand.TextGradientColor = System.Drawing.Color.Empty
        Me.lblBrand.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBrand.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBrand.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBrand.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblBrandSub
        '
        Me.lblBrandSub.AnimationColor = System.Drawing.Color.Empty
        Me.lblBrandSub.BackGradientColor = System.Drawing.Color.Empty
        Me.lblBrandSub.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblBrandSub.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblBrandSub.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblBrandSub.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblBrandSub.GlowColor = System.Drawing.Color.Empty
        Me.lblBrandSub.HighlightColor = System.Drawing.Color.Empty
        Me.lblBrandSub.LineColor = System.Drawing.Color.Empty
        Me.lblBrandSub.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBrandSub.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBrandSub.Location = New System.Drawing.Point(168, 9)
        Me.lblBrandSub.Name = "lblBrandSub"
        Me.lblBrandSub.OutlineColor = System.Drawing.Color.Empty
        Me.lblBrandSub.ShadowColor = System.Drawing.Color.Empty
        Me.lblBrandSub.Size = New System.Drawing.Size(223, 31)
        Me.lblBrandSub.TabIndex = 2
        Me.lblBrandSub.Text = "download script builder"
        Me.lblBrandSub.TextGradientColor = System.Drawing.Color.Empty
        Me.lblBrandSub.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBrandSub.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBrandSub.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBrandSub.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cmbLang
        '
        Me.cmbLang.ArrowColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.cmbLang.BackColor = System.Drawing.Color.Transparent
        Me.cmbLang.BorderColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.cmbLang.BorderRadius = 12
        Me.cmbLang.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cmbLang.ComboStyle = monstermcGuiDll.MComboStyle.Filled
        Me.cmbLang.DescriptionColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.cmbLang.DropDownBackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.cmbLang.DropDownBorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.cmbLang.FieldColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.cmbLang.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbLang.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbLang.ForeColor = System.Drawing.Color.White
        Me.cmbLang.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.cmbLang.ItemHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(82, Byte), Integer))
        MComboItem10.Accent = System.Drawing.Color.Empty
        MComboItem10.Image = Nothing
        MComboItem10.Text = "English"
        MComboItem11.Accent = System.Drawing.Color.Empty
        MComboItem11.Image = Nothing
        MComboItem11.Text = "Arabic"
        MComboItem12.Accent = System.Drawing.Color.Empty
        MComboItem12.Image = Nothing
        MComboItem12.Text = "Korean"
        Me.cmbLang.Items.AddRange(New monstermcGuiDll.MComboItem() {MComboItem10, MComboItem11, MComboItem12})
        Me.cmbLang.ItemSelectedColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.cmbLang.ItemTextColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.cmbLang.Location = New System.Drawing.Point(454, 7)
        Me.cmbLang.Name = "cmbLang"
        Me.cmbLang.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.cmbLang.SelectedIndex = 0
        Me.cmbLang.SelectedItemTextColor = System.Drawing.Color.White
        Me.cmbLang.Size = New System.Drawing.Size(129, 35)
        Me.cmbLang.TabIndex = 3
        Me.cmbLang.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cmbLang.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cmbLang.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmbLang.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lnkSite
        '
        Me.lnkSite.BackColor = System.Drawing.Color.Transparent
        Me.lnkSite.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lnkSite.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lnkSite.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lnkSite.LinkColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.lnkSite.LinkDisabledColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.lnkSite.LinkHoverColor = System.Drawing.Color.White
        Me.lnkSite.LinkVisitedColor = System.Drawing.Color.FromArgb(CType(CType(124, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.lnkSite.Location = New System.Drawing.Point(595, 14)
        Me.lnkSite.Name = "lnkSite"
        Me.lnkSite.Size = New System.Drawing.Size(86, 21)
        Me.lnkSite.TabIndex = 4
        Me.lnkSite.Text = "MONSTERMC"
        Me.lnkSite.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lnkSite.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lnkSite.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lnkSite.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lnkSite.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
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
        Me.ctlBox.Location = New System.Drawing.Point(686, 7)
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
        Me.pnlRoot.Controls.Add(Me.cardSrc)
        Me.pnlRoot.Controls.Add(Me.grpName)
        Me.pnlRoot.Controls.Add(Me.cardOpt)
        Me.pnlRoot.Controls.Add(Me.cardGo)
        Me.pnlRoot.FillColor = System.Drawing.Color.Transparent
        Me.pnlRoot.FillGradientColor = System.Drawing.Color.Empty
        Me.pnlRoot.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pnlRoot.HeaderFont = Nothing
        Me.pnlRoot.HeaderImage = Nothing
        Me.pnlRoot.HeaderTextColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.pnlRoot.Location = New System.Drawing.Point(0, 49)
        Me.pnlRoot.Name = "pnlRoot"
        Me.pnlRoot.Padding = New System.Windows.Forms.Padding(7, 7, 7, 7)
        Me.pnlRoot.PatternColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.pnlRoot.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pnlRoot.Size = New System.Drawing.Size(771, 558)
        Me.pnlRoot.TabIndex = 1
        '
        'cardSrc
        '
        Me.cardSrc.BackColor = System.Drawing.Color.Transparent
        Me.cardSrc.BorderColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.cardSrc.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardSrc.BorderRadius = 18
        Me.cardSrc.Controls.Add(Me.lblSrcT)
        Me.cardSrc.Controls.Add(Me.pSrc)
        Me.cardSrc.Controls.Add(Me.txtUrl)
        Me.cardSrc.Controls.Add(Me.btnAdd)
        Me.cardSrc.Controls.Add(Me.txtHash)
        Me.cardSrc.Controls.Add(Me.btnRemove)
        Me.cardSrc.Controls.Add(Me.txtAlt)
        Me.cardSrc.Controls.Add(Me.sepSrc)
        Me.cardSrc.Controls.Add(Me.lblList)
        Me.cardSrc.Controls.Add(Me.cmbLinks)
        Me.cardSrc.Controls.Add(Me.lblHint)
        Me.cardSrc.Controls.Add(Me.pbSrc)
        Me.cardSrc.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.cardSrc.FillGradientColor = System.Drawing.Color.Empty
        Me.cardSrc.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardSrc.HoverFillColor = System.Drawing.Color.Empty
        Me.cardSrc.Location = New System.Drawing.Point(14, 10)
        Me.cardSrc.Name = "cardSrc"
        Me.cardSrc.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardSrc.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardSrc.Size = New System.Drawing.Size(470, 350)
        Me.cardSrc.TabIndex = 0
        '
        'lblSrcT
        '
        Me.lblSrcT.AnimationColor = System.Drawing.Color.Empty
        Me.lblSrcT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSrcT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSrcT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSrcT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSrcT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblSrcT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblSrcT.GlowColor = System.Drawing.Color.Empty
        Me.lblSrcT.HighlightColor = System.Drawing.Color.Empty
        Me.lblSrcT.LineColor = System.Drawing.Color.Empty
        Me.lblSrcT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSrcT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSrcT.Location = New System.Drawing.Point(19, 10)
        Me.lblSrcT.Name = "lblSrcT"
        Me.lblSrcT.OutlineColor = System.Drawing.Color.Empty
        Me.lblSrcT.ShadowColor = System.Drawing.Color.Empty
        Me.lblSrcT.Size = New System.Drawing.Size(257, 24)
        Me.lblSrcT.TabIndex = 0
        Me.lblSrcT.Text = "Source links"
        Me.lblSrcT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSrcT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSrcT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSrcT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSrcT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pSrc
        '
        Me.pSrc.AnimationColor = System.Drawing.Color.Empty
        Me.pSrc.BackGradientColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.pSrc.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pSrc.BorderRadius = 12
        Me.pSrc.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pSrc.DisabledForeColor = System.Drawing.Color.Empty
        Me.pSrc.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pSrc.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.pSrc.GlowColor = System.Drawing.Color.Empty
        Me.pSrc.HighlightColor = System.Drawing.Color.Empty
        Me.pSrc.LineColor = System.Drawing.Color.Empty
        Me.pSrc.LineGradientColor = System.Drawing.Color.Empty
        Me.pSrc.LinkHoverColor = System.Drawing.Color.Empty
        Me.pSrc.Location = New System.Drawing.Point(377, 13)
        Me.pSrc.Name = "pSrc"
        Me.pSrc.OutlineColor = System.Drawing.Color.Empty
        Me.pSrc.ShadowColor = System.Drawing.Color.Empty
        Me.pSrc.Size = New System.Drawing.Size(74, 21)
        Me.pSrc.TabIndex = 1
        Me.pSrc.Text = "1 link added"
        Me.pSrc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pSrc.TextGradientColor = System.Drawing.Color.Empty
        Me.pSrc.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pSrc.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pSrc.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pSrc.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'txtUrl
        '
        Me.txtUrl.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtUrl.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtUrl.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtUrl.CornerRadius = 12
        Me.txtUrl.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.txtUrl.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtUrl.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtUrl.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtUrl.FocusFillColor = System.Drawing.Color.Empty
        Me.txtUrl.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtUrl.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtUrl.HelperColor = System.Drawing.Color.Empty
        Me.txtUrl.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtUrl.HoverFillColor = System.Drawing.Color.Empty
        Me.txtUrl.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtUrl.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtUrl.LeftIcon = monstermcGuiDll.MTextIcon.Link
        Me.txtUrl.Location = New System.Drawing.Point(19, 45)
        Me.txtUrl.Name = "txtUrl"
        Me.txtUrl.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtUrl.PlaceholderText = "Paste the download link here..."
        Me.txtUrl.ShowClearButton = True
        Me.txtUrl.Size = New System.Drawing.Size(333, 36)
        Me.txtUrl.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtUrl.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtUrl.TabIndex = 2
        Me.txtUrl.Text = "https://the.earth.li/~sgtatham/putty/latest/w64/putty.exe"
        Me.txtUrl.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtUrl.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtUrl.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtUrl.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtUrl.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'btnAdd
        '
        Me.btnAdd.BackColor = System.Drawing.Color.Transparent
        Me.btnAdd.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnAdd.BorderRadius = 14
        Me.btnAdd.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnAdd.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnAdd.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnAdd.FillColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.btnAdd.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.btnAdd.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnAdd.ForeColor = System.Drawing.Color.White
        Me.btnAdd.HoverColor = System.Drawing.Color.FromArgb(CType(CType(129, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.btnAdd.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(167, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.btnAdd.HoverTextColor = System.Drawing.Color.Empty
        Me.btnAdd.Location = New System.Drawing.Point(362, 45)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.PressedColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.btnAdd.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.btnAdd.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnAdd.Size = New System.Drawing.Size(89, 36)
        Me.btnAdd.TabIndex = 3
        Me.btnAdd.Text = "Add"
        Me.btnAdd.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnAdd.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnAdd.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnAdd.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'txtHash
        '
        Me.txtHash.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtHash.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtHash.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtHash.CornerRadius = 12
        Me.txtHash.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.txtHash.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtHash.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtHash.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtHash.FocusFillColor = System.Drawing.Color.Empty
        Me.txtHash.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtHash.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtHash.HelperColor = System.Drawing.Color.Empty
        Me.txtHash.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtHash.HoverFillColor = System.Drawing.Color.Empty
        Me.txtHash.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtHash.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtHash.LeftIcon = monstermcGuiDll.MTextIcon.Key
        Me.txtHash.Location = New System.Drawing.Point(19, 92)
        Me.txtHash.Name = "txtHash"
        Me.txtHash.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtHash.PlaceholderText = "SHA-256 (optional)..."
        Me.txtHash.ShowClearButton = True
        Me.txtHash.Size = New System.Drawing.Size(333, 36)
        Me.txtHash.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtHash.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtHash.TabIndex = 4
        Me.txtHash.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtHash.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtHash.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtHash.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtHash.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'btnRemove
        '
        Me.btnRemove.BackColor = System.Drawing.Color.Transparent
        Me.btnRemove.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnRemove.BorderRadius = 14
        Me.btnRemove.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnRemove.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnRemove.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnRemove.FillColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.btnRemove.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.btnRemove.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnRemove.ForeColor = System.Drawing.Color.White
        Me.btnRemove.HoverColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnRemove.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnRemove.HoverTextColor = System.Drawing.Color.Empty
        Me.btnRemove.Location = New System.Drawing.Point(362, 92)
        Me.btnRemove.Name = "btnRemove"
        Me.btnRemove.PressedColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.btnRemove.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.btnRemove.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnRemove.Size = New System.Drawing.Size(89, 36)
        Me.btnRemove.TabIndex = 5
        Me.btnRemove.Text = "Remove"
        Me.btnRemove.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnRemove.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnRemove.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnRemove.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'txtAlt
        '
        Me.txtAlt.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtAlt.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtAlt.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtAlt.CornerRadius = 12
        Me.txtAlt.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.txtAlt.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtAlt.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtAlt.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtAlt.FocusFillColor = System.Drawing.Color.Empty
        Me.txtAlt.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtAlt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtAlt.HelperColor = System.Drawing.Color.Empty
        Me.txtAlt.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtAlt.HoverFillColor = System.Drawing.Color.Empty
        Me.txtAlt.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtAlt.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtAlt.LeftIcon = monstermcGuiDll.MTextIcon.Globe
        Me.txtAlt.Location = New System.Drawing.Point(19, 139)
        Me.txtAlt.Name = "txtAlt"
        Me.txtAlt.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtAlt.PlaceholderText = "Alternative link (optional)..."
        Me.txtAlt.ShowClearButton = True
        Me.txtAlt.Size = New System.Drawing.Size(432, 36)
        Me.txtAlt.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtAlt.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtAlt.TabIndex = 6
        Me.txtAlt.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtAlt.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtAlt.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtAlt.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtAlt.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'sepSrc
        '
        Me.sepSrc.BackColor = System.Drawing.Color.Transparent
        Me.sepSrc.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepSrc.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.sepSrc.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.sepSrc.HoverColor = System.Drawing.Color.Empty
        Me.sepSrc.LineColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.sepSrc.Location = New System.Drawing.Point(19, 185)
        Me.sepSrc.Name = "sepSrc"
        Me.sepSrc.OrnamentColor = System.Drawing.Color.Empty
        Me.sepSrc.Size = New System.Drawing.Size(432, 16)
        Me.sepSrc.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepSrc.TabIndex = 7
        Me.sepSrc.TabStop = False
        Me.sepSrc.Text = "added links"
        Me.sepSrc.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepSrc.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepSrc.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepSrc.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblList
        '
        Me.lblList.AnimationColor = System.Drawing.Color.Empty
        Me.lblList.BackGradientColor = System.Drawing.Color.Empty
        Me.lblList.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblList.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblList.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblList.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblList.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblList.GlowColor = System.Drawing.Color.Empty
        Me.lblList.HighlightColor = System.Drawing.Color.Empty
        Me.lblList.LineColor = System.Drawing.Color.Empty
        Me.lblList.LineGradientColor = System.Drawing.Color.Empty
        Me.lblList.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblList.Location = New System.Drawing.Point(21, 206)
        Me.lblList.Name = "lblList"
        Me.lblList.OutlineColor = System.Drawing.Color.Empty
        Me.lblList.ShadowColor = System.Drawing.Color.Empty
        Me.lblList.Size = New System.Drawing.Size(257, 19)
        Me.lblList.TabIndex = 8
        Me.lblList.Text = "Added links:"
        Me.lblList.TextGradientColor = System.Drawing.Color.Empty
        Me.lblList.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblList.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblList.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblList.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cmbLinks
        '
        Me.cmbLinks.ArrowColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.cmbLinks.BackColor = System.Drawing.Color.Transparent
        Me.cmbLinks.BorderColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.cmbLinks.BorderRadius = 12
        Me.cmbLinks.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.cmbLinks.ComboStyle = monstermcGuiDll.MComboStyle.Filled
        Me.cmbLinks.DescriptionColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.cmbLinks.DropDownBackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.cmbLinks.DropDownBorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.cmbLinks.FieldColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.cmbLinks.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbLinks.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbLinks.ForeColor = System.Drawing.Color.White
        Me.cmbLinks.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.cmbLinks.ItemHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(82, Byte), Integer))
        MComboItem7.Accent = System.Drawing.Color.Empty
        MComboItem7.Description = "the.earth.li"
        MComboItem7.Image = Nothing
        MComboItem7.Text = "putty.exe"
        MComboItem8.Accent = System.Drawing.Color.Empty
        MComboItem8.Description = "7-zip.org"
        MComboItem8.Image = Nothing
        MComboItem8.Text = "7zip.exe"
        MComboItem9.Accent = System.Drawing.Color.Empty
        MComboItem9.Description = "videolan.org"
        MComboItem9.Image = Nothing
        MComboItem9.Text = "vlc.exe"
        Me.cmbLinks.Items.AddRange(New monstermcGuiDll.MComboItem() {MComboItem7, MComboItem8, MComboItem9})
        Me.cmbLinks.ItemSelectedColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.cmbLinks.ItemTextColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.cmbLinks.Location = New System.Drawing.Point(19, 227)
        Me.cmbLinks.Name = "cmbLinks"
        Me.cmbLinks.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.cmbLinks.SelectedIndex = 0
        Me.cmbLinks.SelectedItemTextColor = System.Drawing.Color.White
        Me.cmbLinks.Size = New System.Drawing.Size(432, 38)
        Me.cmbLinks.TabIndex = 9
        Me.cmbLinks.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.cmbLinks.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.cmbLinks.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmbLinks.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblHint
        '
        Me.lblHint.AnimationColor = System.Drawing.Color.Empty
        Me.lblHint.BackGradientColor = System.Drawing.Color.Empty
        Me.lblHint.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblHint.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblHint.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblHint.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblHint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblHint.GlowColor = System.Drawing.Color.Empty
        Me.lblHint.HighlightColor = System.Drawing.Color.Empty
        Me.lblHint.LineColor = System.Drawing.Color.Empty
        Me.lblHint.LineGradientColor = System.Drawing.Color.Empty
        Me.lblHint.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblHint.Location = New System.Drawing.Point(21, 279)
        Me.lblHint.Name = "lblHint"
        Me.lblHint.OutlineColor = System.Drawing.Color.Empty
        Me.lblHint.ShadowColor = System.Drawing.Color.Empty
        Me.lblHint.Size = New System.Drawing.Size(429, 35)
        Me.lblHint.TabIndex = 10
        Me.lblHint.Text = "When the list is empty, the link and alternative link typed above are used."
        Me.lblHint.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.lblHint.TextGradientColor = System.Drawing.Color.Empty
        Me.lblHint.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblHint.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblHint.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblHint.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pbSrc
        '
        Me.pbSrc.BackColor = System.Drawing.Color.Transparent
        Me.pbSrc.BarColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.pbSrc.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.pbSrc.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pbSrc.BorderRadius = 3
        Me.pbSrc.BufferColor = System.Drawing.Color.Empty
        Me.pbSrc.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pbSrc.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pbSrc.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pbSrc.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pbSrc.Location = New System.Drawing.Point(19, 322)
        Me.pbSrc.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbSrc.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pbSrc.Name = "pbSrc"
        Me.pbSrc.Size = New System.Drawing.Size(432, 5)
        Me.pbSrc.TabIndex = 11
        Me.pbSrc.TextColorOnBar = System.Drawing.Color.White
        Me.pbSrc.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pbSrc.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pbSrc.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pbSrc.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbSrc.TrackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.pbSrc.Value = 34.0!
        '
        'grpName
        '
        Me.grpName.ArrowColor = System.Drawing.Color.Empty
        Me.grpName.BackColor = System.Drawing.Color.Transparent
        Me.grpName.BorderColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.grpName.BorderRadius = 16
        Me.grpName.Controls.Add(Me.rbUrl)
        Me.grpName.Controls.Add(Me.rbCustom)
        Me.grpName.Controls.Add(Me.txtCustom)
        Me.grpName.Controls.Add(Me.rbRandom)
        Me.grpName.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.grpName.FillGradientColor = System.Drawing.Color.Empty
        Me.grpName.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.grpName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.grpName.HoverTitleBackColor = System.Drawing.Color.Empty
        Me.grpName.Location = New System.Drawing.Point(497, 10)
        Me.grpName.Name = "grpName"
        Me.grpName.Padding = New System.Windows.Forms.Padding(9, 7, 9, 9)
        Me.grpName.Size = New System.Drawing.Size(261, 173)
        Me.grpName.TabIndex = 1
        Me.grpName.Text = "Downloaded file name"
        Me.grpName.TitleBackColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.grpName.TitleColor = System.Drawing.Color.White
        Me.grpName.TitleFont = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.grpName.TitleGradientColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.grpName.TitleStyle = monstermcGuiDll.MGroupBoxStyle.Pill
        '
        'rbUrl
        '
        Me.rbUrl.AccessibleRole = System.Windows.Forms.AccessibleRole.RadioButton
        Me.rbUrl.BackColor = System.Drawing.Color.Transparent
        Me.rbUrl.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.rbUrl.Checked = True
        Me.rbUrl.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.rbUrl.CircleBackColor = System.Drawing.Color.White
        Me.rbUrl.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rbUrl.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.rbUrl.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.rbUrl.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rbUrl.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.rbUrl.GroupName = "grpName"
        Me.rbUrl.HoverBorderColor = System.Drawing.Color.Empty
        Me.rbUrl.Location = New System.Drawing.Point(14, 43)
        Me.rbUrl.MarkColor = System.Drawing.Color.White
        Me.rbUrl.Name = "rbUrl"
        Me.rbUrl.ShowGlow = True
        Me.rbUrl.Size = New System.Drawing.Size(223, 23)
        Me.rbUrl.TabIndex = 0
        Me.rbUrl.Text = "From the link (auto)"
        Me.rbUrl.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rbUrl.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rbUrl.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rbUrl.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rbCustom
        '
        Me.rbCustom.AccessibleRole = System.Windows.Forms.AccessibleRole.RadioButton
        Me.rbCustom.BackColor = System.Drawing.Color.Transparent
        Me.rbCustom.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.rbCustom.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.rbCustom.CircleBackColor = System.Drawing.Color.White
        Me.rbCustom.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rbCustom.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.rbCustom.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.rbCustom.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rbCustom.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.rbCustom.GroupName = "grpName"
        Me.rbCustom.HoverBorderColor = System.Drawing.Color.Empty
        Me.rbCustom.Location = New System.Drawing.Point(14, 71)
        Me.rbCustom.MarkColor = System.Drawing.Color.White
        Me.rbCustom.Name = "rbCustom"
        Me.rbCustom.ShowGlow = True
        Me.rbCustom.Size = New System.Drawing.Size(223, 23)
        Me.rbCustom.TabIndex = 1
        Me.rbCustom.Text = "Custom name:"
        Me.rbCustom.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rbCustom.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rbCustom.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rbCustom.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'txtCustom
        '
        Me.txtCustom.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtCustom.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtCustom.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtCustom.CornerRadius = 12
        Me.txtCustom.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.txtCustom.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtCustom.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtCustom.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtCustom.FocusFillColor = System.Drawing.Color.Empty
        Me.txtCustom.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtCustom.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtCustom.HelperColor = System.Drawing.Color.Empty
        Me.txtCustom.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtCustom.HoverFillColor = System.Drawing.Color.Empty
        Me.txtCustom.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtCustom.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtCustom.LeftIcon = monstermcGuiDll.MTextIcon.Edit
        Me.txtCustom.Location = New System.Drawing.Point(31, 97)
        Me.txtCustom.Name = "txtCustom"
        Me.txtCustom.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtCustom.PlaceholderText = "Type a custom name..."
        Me.txtCustom.ShowClearButton = True
        Me.txtCustom.Size = New System.Drawing.Size(214, 31)
        Me.txtCustom.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtCustom.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtCustom.TabIndex = 2
        Me.txtCustom.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtCustom.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtCustom.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtCustom.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtCustom.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'rbRandom
        '
        Me.rbRandom.AccessibleRole = System.Windows.Forms.AccessibleRole.RadioButton
        Me.rbRandom.BackColor = System.Drawing.Color.Transparent
        Me.rbRandom.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.rbRandom.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.rbRandom.CircleBackColor = System.Drawing.Color.White
        Me.rbRandom.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rbRandom.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.rbRandom.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.rbRandom.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rbRandom.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.rbRandom.GroupName = "grpName"
        Me.rbRandom.HoverBorderColor = System.Drawing.Color.Empty
        Me.rbRandom.Location = New System.Drawing.Point(14, 137)
        Me.rbRandom.MarkColor = System.Drawing.Color.White
        Me.rbRandom.Name = "rbRandom"
        Me.rbRandom.ShowGlow = True
        Me.rbRandom.Size = New System.Drawing.Size(231, 23)
        Me.rbRandom.TabIndex = 3
        Me.rbRandom.Text = "Random (5-10 letters)"
        Me.rbRandom.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rbRandom.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rbRandom.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rbRandom.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardOpt
        '
        Me.cardOpt.BackColor = System.Drawing.Color.Transparent
        Me.cardOpt.BorderColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.cardOpt.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardOpt.BorderRadius = 18
        Me.cardOpt.Controls.Add(Me.lblOptT)
        Me.cardOpt.Controls.Add(Me.swOpt0)
        Me.cardOpt.Controls.Add(Me.lblOpt0)
        Me.cardOpt.Controls.Add(Me.swOpt1)
        Me.cardOpt.Controls.Add(Me.lblOpt1)
        Me.cardOpt.Controls.Add(Me.swOpt2)
        Me.cardOpt.Controls.Add(Me.lblOpt2)
        Me.cardOpt.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.cardOpt.FillGradientColor = System.Drawing.Color.Empty
        Me.cardOpt.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardOpt.HoverFillColor = System.Drawing.Color.Empty
        Me.cardOpt.Location = New System.Drawing.Point(497, 198)
        Me.cardOpt.Name = "cardOpt"
        Me.cardOpt.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardOpt.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardOpt.Size = New System.Drawing.Size(261, 163)
        Me.cardOpt.TabIndex = 2
        '
        'lblOptT
        '
        Me.lblOptT.AnimationColor = System.Drawing.Color.Empty
        Me.lblOptT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblOptT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblOptT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblOptT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblOptT.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblOptT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblOptT.GlowColor = System.Drawing.Color.Empty
        Me.lblOptT.HighlightColor = System.Drawing.Color.Empty
        Me.lblOptT.LineColor = System.Drawing.Color.Empty
        Me.lblOptT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblOptT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblOptT.Location = New System.Drawing.Point(17, 9)
        Me.lblOptT.Name = "lblOptT"
        Me.lblOptT.OutlineColor = System.Drawing.Color.Empty
        Me.lblOptT.ShadowColor = System.Drawing.Color.Empty
        Me.lblOptT.Size = New System.Drawing.Size(223, 23)
        Me.lblOptT.TabIndex = 0
        Me.lblOptT.Text = "After download"
        Me.lblOptT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblOptT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblOptT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblOptT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblOptT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swOpt0
        '
        Me.swOpt0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swOpt0.Checked = True
        Me.swOpt0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swOpt0.GlowColor = System.Drawing.Color.Empty
        Me.swOpt0.LabelColor = System.Drawing.Color.Empty
        Me.swOpt0.Location = New System.Drawing.Point(17, 40)
        Me.swOpt0.Name = "swOpt0"
        Me.swOpt0.Size = New System.Drawing.Size(51, 23)
        Me.swOpt0.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swOpt0.SwitchWidth = 50
        Me.swOpt0.TabIndex = 1
        Me.swOpt0.TextColor = System.Drawing.Color.White
        Me.swOpt0.ThumbColorOff = System.Drawing.Color.White
        Me.swOpt0.ThumbColorOn = System.Drawing.Color.Empty
        Me.swOpt0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swOpt0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swOpt0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swOpt0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swOpt0.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.swOpt0.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblOpt0
        '
        Me.lblOpt0.AnimationColor = System.Drawing.Color.Empty
        Me.lblOpt0.BackGradientColor = System.Drawing.Color.Empty
        Me.lblOpt0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblOpt0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblOpt0.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblOpt0.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblOpt0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblOpt0.GlowColor = System.Drawing.Color.Empty
        Me.lblOpt0.HighlightColor = System.Drawing.Color.Empty
        Me.lblOpt0.LineColor = System.Drawing.Color.Empty
        Me.lblOpt0.LineGradientColor = System.Drawing.Color.Empty
        Me.lblOpt0.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblOpt0.Location = New System.Drawing.Point(79, 40)
        Me.lblOpt0.Name = "lblOpt0"
        Me.lblOpt0.OutlineColor = System.Drawing.Color.Empty
        Me.lblOpt0.ShadowColor = System.Drawing.Color.Empty
        Me.lblOpt0.Size = New System.Drawing.Size(171, 23)
        Me.lblOpt0.TabIndex = 2
        Me.lblOpt0.Text = "Run the file"
        Me.lblOpt0.TextGradientColor = System.Drawing.Color.Empty
        Me.lblOpt0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblOpt0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblOpt0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblOpt0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swOpt1
        '
        Me.swOpt1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swOpt1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swOpt1.GlowColor = System.Drawing.Color.Empty
        Me.swOpt1.LabelColor = System.Drawing.Color.Empty
        Me.swOpt1.Location = New System.Drawing.Point(17, 78)
        Me.swOpt1.Name = "swOpt1"
        Me.swOpt1.Size = New System.Drawing.Size(51, 23)
        Me.swOpt1.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swOpt1.SwitchWidth = 50
        Me.swOpt1.TabIndex = 3
        Me.swOpt1.TextColor = System.Drawing.Color.White
        Me.swOpt1.ThumbColorOff = System.Drawing.Color.White
        Me.swOpt1.ThumbColorOn = System.Drawing.Color.Empty
        Me.swOpt1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swOpt1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swOpt1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swOpt1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swOpt1.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.swOpt1.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblOpt1
        '
        Me.lblOpt1.AnimationColor = System.Drawing.Color.Empty
        Me.lblOpt1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblOpt1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblOpt1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblOpt1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblOpt1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblOpt1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblOpt1.GlowColor = System.Drawing.Color.Empty
        Me.lblOpt1.HighlightColor = System.Drawing.Color.Empty
        Me.lblOpt1.LineColor = System.Drawing.Color.Empty
        Me.lblOpt1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblOpt1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblOpt1.Location = New System.Drawing.Point(79, 78)
        Me.lblOpt1.Name = "lblOpt1"
        Me.lblOpt1.OutlineColor = System.Drawing.Color.Empty
        Me.lblOpt1.ShadowColor = System.Drawing.Color.Empty
        Me.lblOpt1.Size = New System.Drawing.Size(171, 23)
        Me.lblOpt1.TabIndex = 4
        Me.lblOpt1.Text = "Open the folder"
        Me.lblOpt1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblOpt1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblOpt1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblOpt1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblOpt1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swOpt2
        '
        Me.swOpt2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swOpt2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swOpt2.GlowColor = System.Drawing.Color.Empty
        Me.swOpt2.LabelColor = System.Drawing.Color.Empty
        Me.swOpt2.Location = New System.Drawing.Point(17, 116)
        Me.swOpt2.Name = "swOpt2"
        Me.swOpt2.Size = New System.Drawing.Size(51, 23)
        Me.swOpt2.Style = monstermcGuiDll.MSwitchStyle.IOS
        Me.swOpt2.SwitchWidth = 50
        Me.swOpt2.TabIndex = 5
        Me.swOpt2.TextColor = System.Drawing.Color.White
        Me.swOpt2.ThumbColorOff = System.Drawing.Color.White
        Me.swOpt2.ThumbColorOn = System.Drawing.Color.Empty
        Me.swOpt2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swOpt2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swOpt2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swOpt2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swOpt2.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.swOpt2.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblOpt2
        '
        Me.lblOpt2.AnimationColor = System.Drawing.Color.Empty
        Me.lblOpt2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblOpt2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblOpt2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblOpt2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblOpt2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblOpt2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblOpt2.GlowColor = System.Drawing.Color.Empty
        Me.lblOpt2.HighlightColor = System.Drawing.Color.Empty
        Me.lblOpt2.LineColor = System.Drawing.Color.Empty
        Me.lblOpt2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblOpt2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblOpt2.Location = New System.Drawing.Point(79, 116)
        Me.lblOpt2.Name = "lblOpt2"
        Me.lblOpt2.OutlineColor = System.Drawing.Color.Empty
        Me.lblOpt2.ShadowColor = System.Drawing.Color.Empty
        Me.lblOpt2.Size = New System.Drawing.Size(171, 23)
        Me.lblOpt2.TabIndex = 6
        Me.lblOpt2.Text = "Delete after a good run"
        Me.lblOpt2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblOpt2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblOpt2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblOpt2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblOpt2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardGo
        '
        Me.cardGo.BackColor = System.Drawing.Color.Transparent
        Me.cardGo.BorderColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.cardGo.BorderGradientColor = System.Drawing.Color.Empty
        Me.cardGo.BorderRadius = 18
        Me.cardGo.Controls.Add(Me.lblGoT)
        Me.cardGo.Controls.Add(Me.chip0)
        Me.cardGo.Controls.Add(Me.chip1)
        Me.cardGo.Controls.Add(Me.chip2)
        Me.cardGo.Controls.Add(Me.chip3)
        Me.cardGo.Controls.Add(Me.txtOut)
        Me.cardGo.Controls.Add(Me.btnBrowse)
        Me.cardGo.Controls.Add(Me.btnCreate)
        Me.cardGo.Controls.Add(Me.btnBat)
        Me.cardGo.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.cardGo.FillGradientColor = System.Drawing.Color.Empty
        Me.cardGo.HoverBorderColor = System.Drawing.Color.Empty
        Me.cardGo.HoverFillColor = System.Drawing.Color.Empty
        Me.cardGo.Location = New System.Drawing.Point(14, 374)
        Me.cardGo.Name = "cardGo"
        Me.cardGo.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.cardGo.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardGo.Size = New System.Drawing.Size(744, 173)
        Me.cardGo.TabIndex = 3
        '
        'lblGoT
        '
        Me.lblGoT.AnimationColor = System.Drawing.Color.Empty
        Me.lblGoT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblGoT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblGoT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblGoT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblGoT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblGoT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblGoT.GlowColor = System.Drawing.Color.Empty
        Me.lblGoT.HighlightColor = System.Drawing.Color.Empty
        Me.lblGoT.LineColor = System.Drawing.Color.Empty
        Me.lblGoT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblGoT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblGoT.Location = New System.Drawing.Point(19, 10)
        Me.lblGoT.Name = "lblGoT"
        Me.lblGoT.OutlineColor = System.Drawing.Color.Empty
        Me.lblGoT.ShadowColor = System.Drawing.Color.Empty
        Me.lblGoT.Size = New System.Drawing.Size(257, 24)
        Me.lblGoT.TabIndex = 0
        Me.lblGoT.Text = "Build script"
        Me.lblGoT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblGoT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblGoT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblGoT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblGoT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chip0
        '
        Me.chip0.BackColor = System.Drawing.Color.Transparent
        Me.chip0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chip0.BorderRadius = 14
        Me.chip0.Checkable = True
        Me.chip0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chip0.CloseColor = System.Drawing.Color.Empty
        Me.chip0.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chip0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chip0.FillColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.chip0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.chip0.ForeColor = System.Drawing.Color.White
        Me.chip0.HoverColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.chip0.ImageSize = 18
        Me.chip0.ImageSpacing = 6
        Me.chip0.Location = New System.Drawing.Point(480, 12)
        Me.chip0.Name = "chip0"
        Me.chip0.PressedColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.chip0.Selected = True
        Me.chip0.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.chip0.SelectedTextColor = System.Drawing.Color.White
        Me.chip0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip0.Size = New System.Drawing.Size(60, 24)
        Me.chip0.TabIndex = 1
        Me.chip0.Text = "JS"
        Me.chip0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chip0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chip0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chip1
        '
        Me.chip1.BackColor = System.Drawing.Color.Transparent
        Me.chip1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chip1.BorderRadius = 14
        Me.chip1.Checkable = True
        Me.chip1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chip1.CloseColor = System.Drawing.Color.Empty
        Me.chip1.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chip1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chip1.FillColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.chip1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.chip1.ForeColor = System.Drawing.Color.White
        Me.chip1.HoverColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.chip1.ImageSize = 18
        Me.chip1.ImageSpacing = 6
        Me.chip1.Location = New System.Drawing.Point(545, 12)
        Me.chip1.Name = "chip1"
        Me.chip1.PressedColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.chip1.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.chip1.SelectedTextColor = System.Drawing.Color.White
        Me.chip1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip1.Size = New System.Drawing.Size(60, 24)
        Me.chip1.TabIndex = 2
        Me.chip1.Text = "BAT"
        Me.chip1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chip1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chip1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chip2
        '
        Me.chip2.BackColor = System.Drawing.Color.Transparent
        Me.chip2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chip2.BorderRadius = 14
        Me.chip2.Checkable = True
        Me.chip2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chip2.CloseColor = System.Drawing.Color.Empty
        Me.chip2.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chip2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chip2.FillColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.chip2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.chip2.ForeColor = System.Drawing.Color.White
        Me.chip2.HoverColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.chip2.ImageSize = 18
        Me.chip2.ImageSpacing = 6
        Me.chip2.Location = New System.Drawing.Point(610, 12)
        Me.chip2.Name = "chip2"
        Me.chip2.PressedColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.chip2.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.chip2.SelectedTextColor = System.Drawing.Color.White
        Me.chip2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip2.Size = New System.Drawing.Size(60, 24)
        Me.chip2.TabIndex = 3
        Me.chip2.Text = "PS1"
        Me.chip2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chip2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chip2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chip3
        '
        Me.chip3.BackColor = System.Drawing.Color.Transparent
        Me.chip3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chip3.BorderRadius = 14
        Me.chip3.Checkable = True
        Me.chip3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chip3.CloseColor = System.Drawing.Color.Empty
        Me.chip3.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chip3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chip3.FillColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.chip3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.chip3.ForeColor = System.Drawing.Color.White
        Me.chip3.HoverColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.chip3.ImageSize = 18
        Me.chip3.ImageSpacing = 6
        Me.chip3.Location = New System.Drawing.Point(675, 12)
        Me.chip3.Name = "chip3"
        Me.chip3.PressedColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.chip3.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.chip3.SelectedTextColor = System.Drawing.Color.White
        Me.chip3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip3.Size = New System.Drawing.Size(60, 24)
        Me.chip3.TabIndex = 4
        Me.chip3.Text = "VBS"
        Me.chip3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chip3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chip3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'txtOut
        '
        Me.txtOut.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtOut.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtOut.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtOut.CornerRadius = 12
        Me.txtOut.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.txtOut.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtOut.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtOut.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtOut.FocusFillColor = System.Drawing.Color.Empty
        Me.txtOut.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtOut.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtOut.HelperColor = System.Drawing.Color.Empty
        Me.txtOut.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtOut.HoverFillColor = System.Drawing.Color.Empty
        Me.txtOut.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtOut.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtOut.LeftIcon = monstermcGuiDll.MTextIcon.Location
        Me.txtOut.Location = New System.Drawing.Point(19, 47)
        Me.txtOut.Name = "txtOut"
        Me.txtOut.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtOut.PlaceholderText = "Output folder"
        Me.txtOut.ShowClearButton = True
        Me.txtOut.Size = New System.Drawing.Size(566, 36)
        Me.txtOut.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtOut.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtOut.TabIndex = 5
        Me.txtOut.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtOut.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtOut.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtOut.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtOut.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'btnBrowse
        '
        Me.btnBrowse.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnBrowse.ColorHover = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.btnBrowse.ColorNone = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.btnBrowse.CornerRadius = 12
        Me.btnBrowse.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnBrowse.FillHoverColor = System.Drawing.Color.Empty
        Me.btnBrowse.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnBrowse.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.btnBrowse.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnBrowse.Location = New System.Drawing.Point(597, 47)
        Me.btnBrowse.Name = "btnBrowse"
        Me.btnBrowse.Size = New System.Drawing.Size(129, 36)
        Me.btnBrowse.TabIndex = 6
        Me.btnBrowse.Text = "Browse"
        Me.btnBrowse.TextEffect = monstermcGuiDll.MHoverTextEffect.Fade
        Me.btnBrowse.TextHoverColor = System.Drawing.Color.Empty
        Me.btnBrowse.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnBrowse.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnBrowse.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnBrowse.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnCreate
        '
        Me.btnCreate.BackColor = System.Drawing.Color.Transparent
        Me.btnCreate.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnCreate.BorderRadius = 14
        Me.btnCreate.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnCreate.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnCreate.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnCreate.FillColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.btnCreate.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.btnCreate.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.btnCreate.ForeColor = System.Drawing.Color.White
        Me.btnCreate.HoverColor = System.Drawing.Color.FromArgb(CType(CType(129, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.btnCreate.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(167, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.btnCreate.HoverTextColor = System.Drawing.Color.Empty
        Me.btnCreate.Location = New System.Drawing.Point(19, 97)
        Me.btnCreate.Name = "btnCreate"
        Me.btnCreate.PressedColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.btnCreate.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.btnCreate.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnCreate.Size = New System.Drawing.Size(343, 49)
        Me.btnCreate.TabIndex = 7
        Me.btnCreate.Text = "Create JS file"
        Me.btnCreate.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnCreate.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnCreate.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnCreate.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnBat
        '
        Me.btnBat.BackColor = System.Drawing.Color.Transparent
        Me.btnBat.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnBat.BorderRadius = 14
        Me.btnBat.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnBat.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnBat.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnBat.FillColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btnBat.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.btnBat.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.btnBat.ForeColor = System.Drawing.Color.White
        Me.btnBat.HoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.btnBat.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(103, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.btnBat.HoverTextColor = System.Drawing.Color.Empty
        Me.btnBat.Location = New System.Drawing.Point(382, 97)
        Me.btnBat.Name = "btnBat"
        Me.btnBat.PressedColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.btnBat.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.btnBat.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnBat.Size = New System.Drawing.Size(343, 49)
        Me.btnBat.TabIndex = 8
        Me.btnBat.Text = "Create BAT file"
        Me.btnBat.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnBat.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnBat.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnBat.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'shadow
        '
        Me.shadow.CornerRadius = 14
        Me.shadow.OffsetY = 20
        Me.shadow.ShadowOpacity = 34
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
        'FormLinkForge
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(13, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(771, 607)
        Me.Controls.Add(Me.bg)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormLinkForge"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Link Forge"
        Me.bg.ResumeLayout(False)
        Me.header.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.cardSrc.ResumeLayout(False)
        Me.grpName.ResumeLayout(False)
        Me.cardOpt.ResumeLayout(False)
        Me.cardGo.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents bg As monstermcGuiDll.MGradientPanel
    Friend WithEvents header As monstermcGuiDll.MPanel
    Friend WithEvents avBrand As monstermcGuiDll.MCircleButton
    Friend WithEvents lblBrand As monstermcGuiDll.MLabel
    Friend WithEvents lblBrandSub As monstermcGuiDll.MLabel
    Friend WithEvents cmbLang As monstermcGuiDll.MComboBox
    Friend WithEvents lnkSite As monstermcGuiDll.MLinkLabel
    Friend WithEvents ctlBox As monstermcGuiDll.MControlBox
    Friend WithEvents pnlRoot As monstermcGuiDll.MContainer
    Friend WithEvents cardSrc As monstermcGuiDll.MPanel
    Friend WithEvents lblSrcT As monstermcGuiDll.MLabel
    Friend WithEvents pSrc As monstermcGuiDll.MLabel
    Friend WithEvents txtUrl As monstermcGuiDll.MTextBox
    Friend WithEvents btnAdd As monstermcGuiDll.MGradientButton
    Friend WithEvents txtHash As monstermcGuiDll.MTextBox
    Friend WithEvents btnRemove As monstermcGuiDll.MGradientButton
    Friend WithEvents txtAlt As monstermcGuiDll.MTextBox
    Friend WithEvents sepSrc As monstermcGuiDll.MHSeparator
    Friend WithEvents lblList As monstermcGuiDll.MLabel
    Friend WithEvents cmbLinks As monstermcGuiDll.MComboBox
    Friend WithEvents lblHint As monstermcGuiDll.MLabel
    Friend WithEvents pbSrc As monstermcGuiDll.MProgressBar
    Friend WithEvents grpName As monstermcGuiDll.MGroupBox
    Friend WithEvents rbUrl As monstermcGuiDll.MRadioButton
    Friend WithEvents rbCustom As monstermcGuiDll.MRadioButton
    Friend WithEvents txtCustom As monstermcGuiDll.MTextBox
    Friend WithEvents rbRandom As monstermcGuiDll.MRadioButton
    Friend WithEvents cardOpt As monstermcGuiDll.MPanel
    Friend WithEvents lblOptT As monstermcGuiDll.MLabel
    Friend WithEvents swOpt0 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblOpt0 As monstermcGuiDll.MLabel
    Friend WithEvents swOpt1 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblOpt1 As monstermcGuiDll.MLabel
    Friend WithEvents swOpt2 As monstermcGuiDll.MToggleSwitch
    Friend WithEvents lblOpt2 As monstermcGuiDll.MLabel
    Friend WithEvents cardGo As monstermcGuiDll.MPanel
    Friend WithEvents lblGoT As monstermcGuiDll.MLabel
    Friend WithEvents chip0 As monstermcGuiDll.MChip
    Friend WithEvents chip1 As monstermcGuiDll.MChip
    Friend WithEvents chip2 As monstermcGuiDll.MChip
    Friend WithEvents chip3 As monstermcGuiDll.MChip
    Friend WithEvents txtOut As monstermcGuiDll.MTextBox
    Friend WithEvents btnBrowse As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents btnCreate As monstermcGuiDll.MGradientButton
    Friend WithEvents btnBat As monstermcGuiDll.MGradientButton
    Friend WithEvents shadow As monstermcGuiDll.MShadowForm
    Friend WithEvents resizer As monstermcGuiDll.MResizeForm
    Friend WithEvents dragger As monstermcGuiDll.MDragControl
    Friend WithEvents closer As monstermcGuiDll.MCloseForm
End Class