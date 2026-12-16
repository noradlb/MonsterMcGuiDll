' monstermcGui Test Desgin Libary - "Forms Viewer" (showcase launcher, dark, frameless)
' Window chrome is built from standalone components: MGradientPanel + MControlBox + MShadowForm + MResizeForm + MDragControl + MCloseForm.
' Replace Forms_Viewer's Designer file with this one. Field names are unchanged, so the existing Forms_Viewer.vb code-behind keeps working as-is.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Forms_Viewer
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
        Me.hero = New monstermcGuiDll.MGradientPanel()
        Me.logoBadge = New monstermcGuiDll.MCircleButton()
        Me.lblHeroTitle = New monstermcGuiDll.MLabel()
        Me.lblHeroTag = New monstermcGuiDll.MLabel()
        Me.chipStat1 = New monstermcGuiDll.MChip()
        Me.chipStat2 = New monstermcGuiDll.MChip()
        Me.chipStat3 = New monstermcGuiDll.MChip()
        Me.ButtonForms_Viewer = New monstermcGuiDll.MGradientButton()
        Me.ctlBox = New monstermcGuiDll.MControlBox()
        Me.lblSection = New monstermcGuiDll.MLabel()
        Me.lblSectionSub = New monstermcGuiDll.MLabel()
        Me.ButtonAccountingDashboardForm = New monstermcGuiDll.MGradientButton()
        Me.buttonFormAuroraSignIn = New monstermcGuiDll.MGradientButton()
        Me.ButtonFormChatMessenger = New monstermcGuiDll.MGradientButton()
        Me.ButtonFormCleanPulse = New monstermcGuiDll.MGradientButton()
        Me.ButtonFormNovaBrowser = New monstermcGuiDll.MGradientButton()
        Me.ButtonFormNetTools = New monstermcGuiDll.MGradientButton()
        Me.ButtonFormLuminaWalls = New monstermcGuiDll.MGradientButton()
        Me.ButtonFormLinkForge = New monstermcGuiDll.MGradientButton()
        Me.ButtonFormRemoteAdminTool = New monstermcGuiDll.MGradientButton()
        Me.ButtonFormPulseChat = New monstermcGuiDll.MGradientButton()
        Me.ButtonFormPrismShowcase = New monstermcGuiDll.MGradientButton()
        Me.ButtonFormNovaDashboard = New monstermcGuiDll.MGradientButton()
        Me.ButtonFormSunsetStudio = New monstermcGuiDll.MGradientButton()
        Me.ButtonFormSandwichPOS = New monstermcGuiDll.MGradientButton()
        Me.ButtonFormRemoteTool = New monstermcGuiDll.MGradientButton()
        Me.ButtonFormProjectHub = New monstermcGuiDll.MGradientButton()
        Me.ButtonFormTopRanking = New monstermcGuiDll.MGradientButton()
        Me.ButtonFormTaskManager = New monstermcGuiDll.MGradientButton()
        Me.ButtonFormSysDashboard = New monstermcGuiDll.MGradientButton()
        Me.lblFooter = New monstermcGuiDll.MLabel()
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.bg.SuspendLayout()
        Me.hero.SuspendLayout()
        Me.SuspendLayout()
        '
        'bg
        '
        Me.bg.BackColor = System.Drawing.Color.Transparent
        Me.bg.BorderColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bg.BorderGradientColor = System.Drawing.Color.Empty
        Me.bg.BorderRadius = 0
        Me.bg.Controls.Add(Me.hero)
        Me.bg.Controls.Add(Me.lblSection)
        Me.bg.Controls.Add(Me.lblSectionSub)
        Me.bg.Controls.Add(Me.ButtonAccountingDashboardForm)
        Me.bg.Controls.Add(Me.buttonFormAuroraSignIn)
        Me.bg.Controls.Add(Me.ButtonFormChatMessenger)
        Me.bg.Controls.Add(Me.ButtonFormCleanPulse)
        Me.bg.Controls.Add(Me.ButtonFormNovaBrowser)
        Me.bg.Controls.Add(Me.ButtonFormNetTools)
        Me.bg.Controls.Add(Me.ButtonFormLuminaWalls)
        Me.bg.Controls.Add(Me.ButtonFormLinkForge)
        Me.bg.Controls.Add(Me.ButtonFormRemoteAdminTool)
        Me.bg.Controls.Add(Me.ButtonFormPulseChat)
        Me.bg.Controls.Add(Me.ButtonFormPrismShowcase)
        Me.bg.Controls.Add(Me.ButtonFormNovaDashboard)
        Me.bg.Controls.Add(Me.ButtonFormSunsetStudio)
        Me.bg.Controls.Add(Me.ButtonFormSandwichPOS)
        Me.bg.Controls.Add(Me.ButtonFormRemoteTool)
        Me.bg.Controls.Add(Me.ButtonFormProjectHub)
        Me.bg.Controls.Add(Me.ButtonFormTopRanking)
        Me.bg.Controls.Add(Me.ButtonFormTaskManager)
        Me.bg.Controls.Add(Me.ButtonFormSysDashboard)
        Me.bg.Controls.Add(Me.lblFooter)
        Me.bg.Dock = System.Windows.Forms.DockStyle.Fill
        Me.bg.EndColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(9, Byte), Integer), CType(CType(13, Byte), Integer))
        Me.bg.GradientAngle = 90.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Padding = New System.Windows.Forms.Padding(6)
        Me.bg.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bg.Size = New System.Drawing.Size(1180, 840)
        Me.bg.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bg.StartColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(13, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.bg.TabIndex = 0
        Me.bg.VignetteColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        '
        'hero
        '
        Me.hero.BackColor = System.Drawing.Color.Transparent
        Me.hero.BorderColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.hero.BorderGradientColor = System.Drawing.Color.Empty
        Me.hero.BorderRadius = 0
        Me.hero.Controls.Add(Me.logoBadge)
        Me.hero.Controls.Add(Me.lblHeroTitle)
        Me.hero.Controls.Add(Me.lblHeroTag)
        Me.hero.Controls.Add(Me.chipStat1)
        Me.hero.Controls.Add(Me.chipStat2)
        Me.hero.Controls.Add(Me.chipStat3)
        Me.hero.Controls.Add(Me.ButtonForms_Viewer)
        Me.hero.Controls.Add(Me.ctlBox)
        Me.hero.EndColor = System.Drawing.Color.FromArgb(CType(CType(147, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.hero.GradientAngle = 35.0!
        Me.hero.Location = New System.Drawing.Point(0, 0)
        Me.hero.Name = "hero"
        Me.hero.Padding = New System.Windows.Forms.Padding(6)
        Me.hero.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.hero.Size = New System.Drawing.Size(1180, 170)
        Me.hero.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.hero.StartColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.hero.TabIndex = 0
        Me.hero.VignetteColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        '
        'logoBadge
        '
        Me.logoBadge.BackColor = System.Drawing.Color.Transparent
        Me.logoBadge.BadgeBorderColor = System.Drawing.Color.White
        Me.logoBadge.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.logoBadge.BadgeTextColor = System.Drawing.Color.White
        Me.logoBadge.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.logoBadge.BorderRadius = 9999
        Me.logoBadge.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.logoBadge.CheckedRingColor = System.Drawing.Color.Empty
        Me.logoBadge.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.logoBadge.Circular = True
        Me.logoBadge.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.logoBadge.ClipImage = True
        Me.logoBadge.Cursor = System.Windows.Forms.Cursors.Hand
        Me.logoBadge.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.logoBadge.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.logoBadge.FillColor = System.Drawing.Color.Transparent
        Me.logoBadge.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.logoBadge.ForeColor = System.Drawing.Color.White
        Me.logoBadge.HoverColor = System.Drawing.Color.Transparent
        Me.logoBadge.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.logoBadge.HoverRingColor = System.Drawing.Color.Empty
        Me.logoBadge.HoverRingColor2 = System.Drawing.Color.Empty
        Me.logoBadge.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.logoBadge.ImagePadding = 0
        Me.logoBadge.Location = New System.Drawing.Point(28, 24)
        Me.logoBadge.Name = "logoBadge"
        Me.logoBadge.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.logoBadge.PressedColor = System.Drawing.Color.Transparent
        Me.logoBadge.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.logoBadge.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.logoBadge.RingColor = System.Drawing.Color.White
        Me.logoBadge.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.logoBadge.RingThickness = 2
        Me.logoBadge.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.logoBadge.Size = New System.Drawing.Size(56, 56)
        Me.logoBadge.TabIndex = 0
        Me.logoBadge.Text = "M"
        Me.logoBadge.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.logoBadge.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.logoBadge.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.logoBadge.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblHeroTitle
        '
        Me.lblHeroTitle.AnimationColor = System.Drawing.Color.Empty
        Me.lblHeroTitle.BackGradientColor = System.Drawing.Color.Empty
        Me.lblHeroTitle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblHeroTitle.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblHeroTitle.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblHeroTitle.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeroTitle.ForeColor = System.Drawing.Color.White
        Me.lblHeroTitle.GlowColor = System.Drawing.Color.Empty
        Me.lblHeroTitle.HighlightColor = System.Drawing.Color.Empty
        Me.lblHeroTitle.LineColor = System.Drawing.Color.Empty
        Me.lblHeroTitle.LineGradientColor = System.Drawing.Color.Empty
        Me.lblHeroTitle.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblHeroTitle.Location = New System.Drawing.Point(96, 20)
        Me.lblHeroTitle.Name = "lblHeroTitle"
        Me.lblHeroTitle.OutlineColor = System.Drawing.Color.Empty
        Me.lblHeroTitle.ShadowColor = System.Drawing.Color.Empty
        Me.lblHeroTitle.Size = New System.Drawing.Size(420, 34)
        Me.lblHeroTitle.TabIndex = 1
        Me.lblHeroTitle.Text = "monstermcGui"
        Me.lblHeroTitle.TextGradientColor = System.Drawing.Color.Empty
        Me.lblHeroTitle.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblHeroTitle.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblHeroTitle.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblHeroTitle.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblHeroTag
        '
        Me.lblHeroTag.AnimationColor = System.Drawing.Color.Empty
        Me.lblHeroTag.BackGradientColor = System.Drawing.Color.Empty
        Me.lblHeroTag.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblHeroTag.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblHeroTag.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblHeroTag.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblHeroTag.ForeColor = System.Drawing.Color.FromArgb(CType(CType(210, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblHeroTag.GlowColor = System.Drawing.Color.Empty
        Me.lblHeroTag.HighlightColor = System.Drawing.Color.Empty
        Me.lblHeroTag.LineColor = System.Drawing.Color.Empty
        Me.lblHeroTag.LineGradientColor = System.Drawing.Color.Empty
        Me.lblHeroTag.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblHeroTag.Location = New System.Drawing.Point(97, 56)
        Me.lblHeroTag.Name = "lblHeroTag"
        Me.lblHeroTag.OutlineColor = System.Drawing.Color.Empty
        Me.lblHeroTag.ShadowColor = System.Drawing.Color.Empty
        Me.lblHeroTag.Size = New System.Drawing.Size(560, 20)
        Me.lblHeroTag.TabIndex = 2
        Me.lblHeroTag.Text = "The complete WinForms UI toolkit — gradients, glass panels, smooth animations and" &
    " more"
        Me.lblHeroTag.TextGradientColor = System.Drawing.Color.Empty
        Me.lblHeroTag.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblHeroTag.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblHeroTag.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblHeroTag.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chipStat1
        '
        Me.chipStat1.BackColor = System.Drawing.Color.Transparent
        Me.chipStat1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chipStat1.BorderRadius = 9
        Me.chipStat1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chipStat1.CloseColor = System.Drawing.Color.Empty
        Me.chipStat1.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipStat1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipStat1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chipStat1.FillColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.chipStat1.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.chipStat1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.chipStat1.HoverColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.chipStat1.ImageSize = 18
        Me.chipStat1.ImageSpacing = 6
        Me.chipStat1.Location = New System.Drawing.Point(96, 92)
        Me.chipStat1.Name = "chipStat1"
        Me.chipStat1.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipStat1.Selected = True
        Me.chipStat1.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.chipStat1.SelectedTextColor = System.Drawing.Color.White
        Me.chipStat1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipStat1.Size = New System.Drawing.Size(137, 28)
        Me.chipStat1.TabIndex = 3
        Me.chipStat1.Text = "20+ Demo Apps"
        Me.chipStat1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipStat1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chipStat1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipStat1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chipStat2
        '
        Me.chipStat2.BackColor = System.Drawing.Color.Transparent
        Me.chipStat2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chipStat2.BorderRadius = 9
        Me.chipStat2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chipStat2.CloseColor = System.Drawing.Color.Empty
        Me.chipStat2.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipStat2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipStat2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chipStat2.FillColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.chipStat2.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.chipStat2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.chipStat2.HoverColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.chipStat2.ImageSize = 18
        Me.chipStat2.ImageSpacing = 6
        Me.chipStat2.Location = New System.Drawing.Point(243, 92)
        Me.chipStat2.Name = "chipStat2"
        Me.chipStat2.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipStat2.Selected = True
        Me.chipStat2.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.chipStat2.SelectedTextColor = System.Drawing.Color.White
        Me.chipStat2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipStat2.Size = New System.Drawing.Size(165, 28)
        Me.chipStat2.TabIndex = 4
        Me.chipStat2.Text = "Frameless Windows"
        Me.chipStat2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipStat2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chipStat2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipStat2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chipStat3
        '
        Me.chipStat3.BackColor = System.Drawing.Color.Transparent
        Me.chipStat3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chipStat3.BorderRadius = 9
        Me.chipStat3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chipStat3.CloseColor = System.Drawing.Color.Empty
        Me.chipStat3.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipStat3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipStat3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chipStat3.FillColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.chipStat3.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.chipStat3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.chipStat3.HoverColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.chipStat3.ImageSize = 18
        Me.chipStat3.ImageSpacing = 6
        Me.chipStat3.Location = New System.Drawing.Point(418, 92)
        Me.chipStat3.Name = "chipStat3"
        Me.chipStat3.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipStat3.Selected = True
        Me.chipStat3.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.chipStat3.SelectedTextColor = System.Drawing.Color.White
        Me.chipStat3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipStat3.Size = New System.Drawing.Size(179, 28)
        Me.chipStat3.TabIndex = 5
        Me.chipStat3.Text = "Built-in Animations"
        Me.chipStat3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipStat3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chipStat3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipStat3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ButtonForms_Viewer
        '
        Me.ButtonForms_Viewer.BackColor = System.Drawing.Color.Transparent
        Me.ButtonForms_Viewer.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonForms_Viewer.BorderRadius = 14
        Me.ButtonForms_Viewer.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ButtonForms_Viewer.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ButtonForms_Viewer.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.ButtonForms_Viewer.FillColor = System.Drawing.Color.White
        Me.ButtonForms_Viewer.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonForms_Viewer.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonForms_Viewer.ForeColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.ButtonForms_Viewer.GradientAngle = 90.0!
        Me.ButtonForms_Viewer.HoverColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.ButtonForms_Viewer.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(147, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.ButtonForms_Viewer.HoverTextColor = System.Drawing.Color.White
        Me.ButtonForms_Viewer.Location = New System.Drawing.Point(936, 50)
        Me.ButtonForms_Viewer.Name = "ButtonForms_Viewer"
        Me.ButtonForms_Viewer.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonForms_Viewer.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.ButtonForms_Viewer.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonForms_Viewer.Size = New System.Drawing.Size(212, 68)
        Me.ButtonForms_Viewer.TabIndex = 6
        Me.ButtonForms_Viewer.Text = "📨  Join on Telegram" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "@MONSTERMC"
        Me.ButtonForms_Viewer.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ButtonForms_Viewer.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ButtonForms_Viewer.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ButtonForms_Viewer.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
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
        Me.ctlBox.Location = New System.Drawing.Point(1024, 16)
        Me.ctlBox.MaximizeDotColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ctlBox.MinimizeDotColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(188, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.ctlBox.Name = "ctlBox"
        Me.ctlBox.OutlineColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.ctlBox.PressedColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ctlBox.ShowMaximize = False
        Me.ctlBox.Size = New System.Drawing.Size(52, 32)
        Me.ctlBox.TabIndex = 7
        Me.ctlBox.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ctlBox.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ctlBox.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ctlBox.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblSection
        '
        Me.lblSection.AnimationColor = System.Drawing.Color.Empty
        Me.lblSection.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSection.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSection.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSection.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSection.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblSection.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.lblSection.GlowColor = System.Drawing.Color.Empty
        Me.lblSection.HighlightColor = System.Drawing.Color.Empty
        Me.lblSection.LineColor = System.Drawing.Color.Empty
        Me.lblSection.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSection.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSection.Location = New System.Drawing.Point(28, 188)
        Me.lblSection.Name = "lblSection"
        Me.lblSection.OutlineColor = System.Drawing.Color.Empty
        Me.lblSection.ShadowColor = System.Drawing.Color.Empty
        Me.lblSection.Size = New System.Drawing.Size(400, 28)
        Me.lblSection.TabIndex = 1
        Me.lblSection.Text = "Explore the Library"
        Me.lblSection.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSection.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSection.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSection.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSection.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblSectionSub
        '
        Me.lblSectionSub.AnimationColor = System.Drawing.Color.Empty
        Me.lblSectionSub.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSectionSub.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSectionSub.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSectionSub.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSectionSub.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSectionSub.ForeColor = System.Drawing.Color.FromArgb(CType(CType(165, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblSectionSub.GlowColor = System.Drawing.Color.Empty
        Me.lblSectionSub.HighlightColor = System.Drawing.Color.Empty
        Me.lblSectionSub.LineColor = System.Drawing.Color.Empty
        Me.lblSectionSub.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSectionSub.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSectionSub.Location = New System.Drawing.Point(28, 218)
        Me.lblSectionSub.Name = "lblSectionSub"
        Me.lblSectionSub.OutlineColor = System.Drawing.Color.Empty
        Me.lblSectionSub.ShadowColor = System.Drawing.Color.Empty
        Me.lblSectionSub.Size = New System.Drawing.Size(400, 20)
        Me.lblSectionSub.TabIndex = 2
        Me.lblSectionSub.Text = "Click any demo below to launch it instantly"
        Me.lblSectionSub.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSectionSub.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSectionSub.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSectionSub.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSectionSub.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ButtonAccountingDashboardForm
        '
        Me.ButtonAccountingDashboardForm.BackColor = System.Drawing.Color.Transparent
        Me.ButtonAccountingDashboardForm.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonAccountingDashboardForm.BorderRadius = 14
        Me.ButtonAccountingDashboardForm.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ButtonAccountingDashboardForm.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ButtonAccountingDashboardForm.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.ButtonAccountingDashboardForm.FillColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.ButtonAccountingDashboardForm.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(5, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.ButtonAccountingDashboardForm.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonAccountingDashboardForm.ForeColor = System.Drawing.Color.White
        Me.ButtonAccountingDashboardForm.GradientAngle = 125.0!
        Me.ButtonAccountingDashboardForm.HoverColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(157, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.ButtonAccountingDashboardForm.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.ButtonAccountingDashboardForm.HoverTextColor = System.Drawing.Color.White
        Me.ButtonAccountingDashboardForm.Location = New System.Drawing.Point(28, 250)
        Me.ButtonAccountingDashboardForm.Name = "ButtonAccountingDashboardForm"
        Me.ButtonAccountingDashboardForm.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonAccountingDashboardForm.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.ButtonAccountingDashboardForm.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonAccountingDashboardForm.Size = New System.Drawing.Size(216, 100)
        Me.ButtonAccountingDashboardForm.TabIndex = 3
        Me.ButtonAccountingDashboardForm.Text = "💰" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Accounting Dashboard"
        Me.ButtonAccountingDashboardForm.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ButtonAccountingDashboardForm.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ButtonAccountingDashboardForm.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ButtonAccountingDashboardForm.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'buttonFormAuroraSignIn
        '
        Me.buttonFormAuroraSignIn.BackColor = System.Drawing.Color.Transparent
        Me.buttonFormAuroraSignIn.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.buttonFormAuroraSignIn.BorderRadius = 14
        Me.buttonFormAuroraSignIn.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.buttonFormAuroraSignIn.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.buttonFormAuroraSignIn.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.buttonFormAuroraSignIn.FillColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.buttonFormAuroraSignIn.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(147, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.buttonFormAuroraSignIn.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.buttonFormAuroraSignIn.ForeColor = System.Drawing.Color.White
        Me.buttonFormAuroraSignIn.GradientAngle = 125.0!
        Me.buttonFormAuroraSignIn.HoverColor = System.Drawing.Color.FromArgb(CType(CType(114, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.buttonFormAuroraSignIn.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(182, Byte), Integer), CType(CType(86, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.buttonFormAuroraSignIn.HoverTextColor = System.Drawing.Color.White
        Me.buttonFormAuroraSignIn.Location = New System.Drawing.Point(258, 250)
        Me.buttonFormAuroraSignIn.Name = "buttonFormAuroraSignIn"
        Me.buttonFormAuroraSignIn.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.buttonFormAuroraSignIn.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.buttonFormAuroraSignIn.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.buttonFormAuroraSignIn.Size = New System.Drawing.Size(216, 100)
        Me.buttonFormAuroraSignIn.TabIndex = 4
        Me.buttonFormAuroraSignIn.Text = "🌌" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Aurora Sign-In"
        Me.buttonFormAuroraSignIn.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.buttonFormAuroraSignIn.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.buttonFormAuroraSignIn.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.buttonFormAuroraSignIn.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ButtonFormChatMessenger
        '
        Me.ButtonFormChatMessenger.BackColor = System.Drawing.Color.Transparent
        Me.ButtonFormChatMessenger.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormChatMessenger.BorderRadius = 14
        Me.ButtonFormChatMessenger.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ButtonFormChatMessenger.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ButtonFormChatMessenger.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.ButtonFormChatMessenger.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.ButtonFormChatMessenger.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.ButtonFormChatMessenger.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormChatMessenger.ForeColor = System.Drawing.Color.White
        Me.ButtonFormChatMessenger.GradientAngle = 125.0!
        Me.ButtonFormChatMessenger.HoverColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.ButtonFormChatMessenger.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(72, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(137, Byte), Integer))
        Me.ButtonFormChatMessenger.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormChatMessenger.Location = New System.Drawing.Point(488, 250)
        Me.ButtonFormChatMessenger.Name = "ButtonFormChatMessenger"
        Me.ButtonFormChatMessenger.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormChatMessenger.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.ButtonFormChatMessenger.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonFormChatMessenger.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormChatMessenger.TabIndex = 5
        Me.ButtonFormChatMessenger.Text = "💬" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Chat Messenger"
        Me.ButtonFormChatMessenger.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ButtonFormChatMessenger.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ButtonFormChatMessenger.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ButtonFormChatMessenger.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ButtonFormCleanPulse
        '
        Me.ButtonFormCleanPulse.BackColor = System.Drawing.Color.Transparent
        Me.ButtonFormCleanPulse.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormCleanPulse.BorderRadius = 14
        Me.ButtonFormCleanPulse.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ButtonFormCleanPulse.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ButtonFormCleanPulse.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.ButtonFormCleanPulse.FillColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(132, Byte), Integer), CType(CType(199, Byte), Integer))
        Me.ButtonFormCleanPulse.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.ButtonFormCleanPulse.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormCleanPulse.ForeColor = System.Drawing.Color.White
        Me.ButtonFormCleanPulse.GradientAngle = 125.0!
        Me.ButtonFormCleanPulse.HoverColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.ButtonFormCleanPulse.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(49, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonFormCleanPulse.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormCleanPulse.Location = New System.Drawing.Point(718, 250)
        Me.ButtonFormCleanPulse.Name = "ButtonFormCleanPulse"
        Me.ButtonFormCleanPulse.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormCleanPulse.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.ButtonFormCleanPulse.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonFormCleanPulse.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormCleanPulse.TabIndex = 6
        Me.ButtonFormCleanPulse.Text = "🧹" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Clean Pulse"
        Me.ButtonFormCleanPulse.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ButtonFormCleanPulse.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ButtonFormCleanPulse.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ButtonFormCleanPulse.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ButtonFormNovaBrowser
        '
        Me.ButtonFormNovaBrowser.BackColor = System.Drawing.Color.Transparent
        Me.ButtonFormNovaBrowser.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormNovaBrowser.BorderRadius = 14
        Me.ButtonFormNovaBrowser.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ButtonFormNovaBrowser.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ButtonFormNovaBrowser.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.ButtonFormNovaBrowser.FillColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.ButtonFormNovaBrowser.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.ButtonFormNovaBrowser.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormNovaBrowser.ForeColor = System.Drawing.Color.White
        Me.ButtonFormNovaBrowser.GradientAngle = 125.0!
        Me.ButtonFormNovaBrowser.HoverColor = System.Drawing.Color.FromArgb(CType(CType(72, Byte), Integer), CType(CType(134, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonFormNovaBrowser.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonFormNovaBrowser.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormNovaBrowser.Location = New System.Drawing.Point(948, 250)
        Me.ButtonFormNovaBrowser.Name = "ButtonFormNovaBrowser"
        Me.ButtonFormNovaBrowser.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormNovaBrowser.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.ButtonFormNovaBrowser.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonFormNovaBrowser.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormNovaBrowser.TabIndex = 7
        Me.ButtonFormNovaBrowser.Text = "🌐" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Nova Browser"
        Me.ButtonFormNovaBrowser.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ButtonFormNovaBrowser.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ButtonFormNovaBrowser.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ButtonFormNovaBrowser.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ButtonFormNetTools
        '
        Me.ButtonFormNetTools.BackColor = System.Drawing.Color.Transparent
        Me.ButtonFormNetTools.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormNetTools.BorderRadius = 14
        Me.ButtonFormNetTools.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ButtonFormNetTools.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ButtonFormNetTools.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.ButtonFormNetTools.FillColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.ButtonFormNetTools.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.ButtonFormNetTools.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormNetTools.ForeColor = System.Drawing.Color.White
        Me.ButtonFormNetTools.GradientAngle = 125.0!
        Me.ButtonFormNetTools.HoverColor = System.Drawing.Color.FromArgb(CType(CType(106, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.ButtonFormNetTools.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(135, Byte), Integer), CType(CType(151, Byte), Integer), CType(CType(174, Byte), Integer))
        Me.ButtonFormNetTools.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormNetTools.Location = New System.Drawing.Point(28, 366)
        Me.ButtonFormNetTools.Name = "ButtonFormNetTools"
        Me.ButtonFormNetTools.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormNetTools.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.ButtonFormNetTools.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonFormNetTools.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormNetTools.TabIndex = 8
        Me.ButtonFormNetTools.Text = "🛠" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Net Tools"
        Me.ButtonFormNetTools.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ButtonFormNetTools.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ButtonFormNetTools.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ButtonFormNetTools.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ButtonFormLuminaWalls
        '
        Me.ButtonFormLuminaWalls.BackColor = System.Drawing.Color.Transparent
        Me.ButtonFormLuminaWalls.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormLuminaWalls.BorderRadius = 14
        Me.ButtonFormLuminaWalls.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ButtonFormLuminaWalls.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ButtonFormLuminaWalls.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.ButtonFormLuminaWalls.FillColor = System.Drawing.Color.FromArgb(CType(CType(219, Byte), Integer), CType(CType(39, Byte), Integer), CType(CType(119, Byte), Integer))
        Me.ButtonFormLuminaWalls.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.ButtonFormLuminaWalls.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormLuminaWalls.ForeColor = System.Drawing.Color.White
        Me.ButtonFormLuminaWalls.GradientAngle = 125.0!
        Me.ButtonFormLuminaWalls.HoverColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(154, Byte), Integer))
        Me.ButtonFormLuminaWalls.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(188, Byte), Integer))
        Me.ButtonFormLuminaWalls.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormLuminaWalls.Location = New System.Drawing.Point(258, 366)
        Me.ButtonFormLuminaWalls.Name = "ButtonFormLuminaWalls"
        Me.ButtonFormLuminaWalls.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormLuminaWalls.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.ButtonFormLuminaWalls.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonFormLuminaWalls.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormLuminaWalls.TabIndex = 9
        Me.ButtonFormLuminaWalls.Text = "🖼" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Lumina Walls"
        Me.ButtonFormLuminaWalls.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ButtonFormLuminaWalls.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ButtonFormLuminaWalls.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ButtonFormLuminaWalls.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ButtonFormLinkForge
        '
        Me.ButtonFormLinkForge.BackColor = System.Drawing.Color.Transparent
        Me.ButtonFormLinkForge.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormLinkForge.BorderRadius = 14
        Me.ButtonFormLinkForge.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ButtonFormLinkForge.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ButtonFormLinkForge.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.ButtonFormLinkForge.FillColor = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(6, Byte), Integer))
        Me.ButtonFormLinkForge.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        Me.ButtonFormLinkForge.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormLinkForge.ForeColor = System.Drawing.Color.White
        Me.ButtonFormLinkForge.GradientAngle = 125.0!
        Me.ButtonFormLinkForge.HoverColor = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.ButtonFormLinkForge.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(193, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.ButtonFormLinkForge.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormLinkForge.Location = New System.Drawing.Point(488, 366)
        Me.ButtonFormLinkForge.Name = "ButtonFormLinkForge"
        Me.ButtonFormLinkForge.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormLinkForge.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.ButtonFormLinkForge.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonFormLinkForge.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormLinkForge.TabIndex = 10
        Me.ButtonFormLinkForge.Text = "🔗" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Link Forge"
        Me.ButtonFormLinkForge.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ButtonFormLinkForge.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ButtonFormLinkForge.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ButtonFormLinkForge.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ButtonFormRemoteAdminTool
        '
        Me.ButtonFormRemoteAdminTool.BackColor = System.Drawing.Color.Transparent
        Me.ButtonFormRemoteAdminTool.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormRemoteAdminTool.BorderRadius = 14
        Me.ButtonFormRemoteAdminTool.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ButtonFormRemoteAdminTool.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ButtonFormRemoteAdminTool.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.ButtonFormRemoteAdminTool.FillColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(29, Byte), Integer))
        Me.ButtonFormRemoteAdminTool.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(185, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.ButtonFormRemoteAdminTool.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormRemoteAdminTool.ForeColor = System.Drawing.Color.White
        Me.ButtonFormRemoteAdminTool.GradientAngle = 125.0!
        Me.ButtonFormRemoteAdminTool.HoverColor = System.Drawing.Color.FromArgb(CType(CType(162, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ButtonFormRemoteAdminTool.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(63, Byte), Integer))
        Me.ButtonFormRemoteAdminTool.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormRemoteAdminTool.Location = New System.Drawing.Point(718, 366)
        Me.ButtonFormRemoteAdminTool.Name = "ButtonFormRemoteAdminTool"
        Me.ButtonFormRemoteAdminTool.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormRemoteAdminTool.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.ButtonFormRemoteAdminTool.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonFormRemoteAdminTool.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormRemoteAdminTool.TabIndex = 11
        Me.ButtonFormRemoteAdminTool.Text = "🖥" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Remote Admin Tool"
        Me.ButtonFormRemoteAdminTool.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ButtonFormRemoteAdminTool.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ButtonFormRemoteAdminTool.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ButtonFormRemoteAdminTool.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ButtonFormPulseChat
        '
        Me.ButtonFormPulseChat.BackColor = System.Drawing.Color.Transparent
        Me.ButtonFormPulseChat.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormPulseChat.BorderRadius = 14
        Me.ButtonFormPulseChat.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ButtonFormPulseChat.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ButtonFormPulseChat.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.ButtonFormPulseChat.FillColor = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(93, Byte), Integer))
        Me.ButtonFormPulseChat.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.ButtonFormPulseChat.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormPulseChat.ForeColor = System.Drawing.Color.White
        Me.ButtonFormPulseChat.GradientAngle = 125.0!
        Me.ButtonFormPulseChat.HoverColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonFormPulseChat.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(188, Byte), Integer))
        Me.ButtonFormPulseChat.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormPulseChat.Location = New System.Drawing.Point(948, 366)
        Me.ButtonFormPulseChat.Name = "ButtonFormPulseChat"
        Me.ButtonFormPulseChat.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormPulseChat.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.ButtonFormPulseChat.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonFormPulseChat.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormPulseChat.TabIndex = 12
        Me.ButtonFormPulseChat.Text = "💓" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Pulse Chat"
        Me.ButtonFormPulseChat.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ButtonFormPulseChat.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ButtonFormPulseChat.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ButtonFormPulseChat.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ButtonFormPrismShowcase
        '
        Me.ButtonFormPrismShowcase.BackColor = System.Drawing.Color.Transparent
        Me.ButtonFormPrismShowcase.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormPrismShowcase.BorderRadius = 14
        Me.ButtonFormPrismShowcase.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ButtonFormPrismShowcase.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ButtonFormPrismShowcase.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.ButtonFormPrismShowcase.FillColor = System.Drawing.Color.FromArgb(CType(CType(147, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.ButtonFormPrismShowcase.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.ButtonFormPrismShowcase.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormPrismShowcase.ForeColor = System.Drawing.Color.White
        Me.ButtonFormPrismShowcase.GradientAngle = 125.0!
        Me.ButtonFormPrismShowcase.HoverColor = System.Drawing.Color.FromArgb(CType(CType(182, Byte), Integer), CType(CType(86, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonFormPrismShowcase.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonFormPrismShowcase.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormPrismShowcase.Location = New System.Drawing.Point(28, 482)
        Me.ButtonFormPrismShowcase.Name = "ButtonFormPrismShowcase"
        Me.ButtonFormPrismShowcase.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormPrismShowcase.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.ButtonFormPrismShowcase.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonFormPrismShowcase.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormPrismShowcase.TabIndex = 13
        Me.ButtonFormPrismShowcase.Text = "🔺" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Prism Showcase"
        Me.ButtonFormPrismShowcase.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ButtonFormPrismShowcase.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ButtonFormPrismShowcase.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ButtonFormPrismShowcase.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ButtonFormNovaDashboard
        '
        Me.ButtonFormNovaDashboard.BackColor = System.Drawing.Color.Transparent
        Me.ButtonFormNovaDashboard.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormNovaDashboard.BorderRadius = 14
        Me.ButtonFormNovaDashboard.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ButtonFormNovaDashboard.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ButtonFormNovaDashboard.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.ButtonFormNovaDashboard.FillColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(73, Byte), Integer))
        Me.ButtonFormNovaDashboard.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(161, Byte), Integer))
        Me.ButtonFormNovaDashboard.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormNovaDashboard.ForeColor = System.Drawing.Color.White
        Me.ButtonFormNovaDashboard.GradientAngle = 125.0!
        Me.ButtonFormNovaDashboard.HoverColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(108, Byte), Integer))
        Me.ButtonFormNovaDashboard.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(196, Byte), Integer))
        Me.ButtonFormNovaDashboard.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormNovaDashboard.Location = New System.Drawing.Point(258, 482)
        Me.ButtonFormNovaDashboard.Name = "ButtonFormNovaDashboard"
        Me.ButtonFormNovaDashboard.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormNovaDashboard.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.ButtonFormNovaDashboard.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonFormNovaDashboard.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormNovaDashboard.TabIndex = 14
        Me.ButtonFormNovaDashboard.Text = "📊" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Nova Dashboard"
        Me.ButtonFormNovaDashboard.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ButtonFormNovaDashboard.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ButtonFormNovaDashboard.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ButtonFormNovaDashboard.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ButtonFormSunsetStudio
        '
        Me.ButtonFormSunsetStudio.BackColor = System.Drawing.Color.Transparent
        Me.ButtonFormSunsetStudio.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormSunsetStudio.BorderRadius = 14
        Me.ButtonFormSunsetStudio.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ButtonFormSunsetStudio.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ButtonFormSunsetStudio.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.ButtonFormSunsetStudio.FillColor = System.Drawing.Color.FromArgb(CType(CType(194, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(12, Byte), Integer))
        Me.ButtonFormSunsetStudio.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(22, Byte), Integer))
        Me.ButtonFormSunsetStudio.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormSunsetStudio.ForeColor = System.Drawing.Color.White
        Me.ButtonFormSunsetStudio.GradientAngle = 125.0!
        Me.ButtonFormSunsetStudio.HoverColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(47, Byte), Integer))
        Me.ButtonFormSunsetStudio.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.ButtonFormSunsetStudio.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormSunsetStudio.Location = New System.Drawing.Point(488, 482)
        Me.ButtonFormSunsetStudio.Name = "ButtonFormSunsetStudio"
        Me.ButtonFormSunsetStudio.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormSunsetStudio.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.ButtonFormSunsetStudio.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonFormSunsetStudio.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormSunsetStudio.TabIndex = 15
        Me.ButtonFormSunsetStudio.Text = "🌇" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Sunset Studio"
        Me.ButtonFormSunsetStudio.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ButtonFormSunsetStudio.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ButtonFormSunsetStudio.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ButtonFormSunsetStudio.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ButtonFormSandwichPOS
        '
        Me.ButtonFormSandwichPOS.BackColor = System.Drawing.Color.Transparent
        Me.ButtonFormSandwichPOS.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormSandwichPOS.BorderRadius = 14
        Me.ButtonFormSandwichPOS.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ButtonFormSandwichPOS.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ButtonFormSandwichPOS.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.ButtonFormSandwichPOS.FillColor = System.Drawing.Color.FromArgb(CType(CType(146, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(14, Byte), Integer))
        Me.ButtonFormSandwichPOS.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(6, Byte), Integer))
        Me.ButtonFormSandwichPOS.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormSandwichPOS.ForeColor = System.Drawing.Color.White
        Me.ButtonFormSandwichPOS.GradientAngle = 125.0!
        Me.ButtonFormSandwichPOS.HoverColor = System.Drawing.Color.FromArgb(CType(CType(181, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.ButtonFormSandwichPOS.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.ButtonFormSandwichPOS.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormSandwichPOS.Location = New System.Drawing.Point(718, 482)
        Me.ButtonFormSandwichPOS.Name = "ButtonFormSandwichPOS"
        Me.ButtonFormSandwichPOS.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormSandwichPOS.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.ButtonFormSandwichPOS.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonFormSandwichPOS.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormSandwichPOS.TabIndex = 16
        Me.ButtonFormSandwichPOS.Text = "🥪" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Sandwich POS"
        Me.ButtonFormSandwichPOS.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ButtonFormSandwichPOS.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ButtonFormSandwichPOS.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ButtonFormSandwichPOS.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ButtonFormRemoteTool
        '
        Me.ButtonFormRemoteTool.BackColor = System.Drawing.Color.Transparent
        Me.ButtonFormRemoteTool.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormRemoteTool.BorderRadius = 14
        Me.ButtonFormRemoteTool.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ButtonFormRemoteTool.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ButtonFormRemoteTool.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.ButtonFormRemoteTool.FillColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.ButtonFormRemoteTool.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.ButtonFormRemoteTool.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormRemoteTool.ForeColor = System.Drawing.Color.White
        Me.ButtonFormRemoteTool.GradientAngle = 125.0!
        Me.ButtonFormRemoteTool.HoverColor = System.Drawing.Color.FromArgb(CType(CType(86, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.ButtonFormRemoteTool.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(106, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.ButtonFormRemoteTool.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormRemoteTool.Location = New System.Drawing.Point(948, 482)
        Me.ButtonFormRemoteTool.Name = "ButtonFormRemoteTool"
        Me.ButtonFormRemoteTool.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormRemoteTool.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.ButtonFormRemoteTool.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonFormRemoteTool.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormRemoteTool.TabIndex = 17
        Me.ButtonFormRemoteTool.Text = "🖧" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Remote Tool"
        Me.ButtonFormRemoteTool.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ButtonFormRemoteTool.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ButtonFormRemoteTool.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ButtonFormRemoteTool.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ButtonFormProjectHub
        '
        Me.ButtonFormProjectHub.BackColor = System.Drawing.Color.Transparent
        Me.ButtonFormProjectHub.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormProjectHub.BorderRadius = 14
        Me.ButtonFormProjectHub.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ButtonFormProjectHub.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ButtonFormProjectHub.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.ButtonFormProjectHub.FillColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.ButtonFormProjectHub.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.ButtonFormProjectHub.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormProjectHub.ForeColor = System.Drawing.Color.White
        Me.ButtonFormProjectHub.GradientAngle = 125.0!
        Me.ButtonFormProjectHub.HoverColor = System.Drawing.Color.FromArgb(CType(CType(114, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonFormProjectHub.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(174, Byte), Integer), CType(CType(127, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonFormProjectHub.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormProjectHub.Location = New System.Drawing.Point(28, 598)
        Me.ButtonFormProjectHub.Name = "ButtonFormProjectHub"
        Me.ButtonFormProjectHub.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormProjectHub.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.ButtonFormProjectHub.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonFormProjectHub.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormProjectHub.TabIndex = 18
        Me.ButtonFormProjectHub.Text = "📁" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Project Hub"
        Me.ButtonFormProjectHub.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ButtonFormProjectHub.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ButtonFormProjectHub.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ButtonFormProjectHub.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ButtonFormTopRanking
        '
        Me.ButtonFormTopRanking.BackColor = System.Drawing.Color.Transparent
        Me.ButtonFormTopRanking.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormTopRanking.BorderRadius = 14
        Me.ButtonFormTopRanking.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ButtonFormTopRanking.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ButtonFormTopRanking.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.ButtonFormTopRanking.FillColor = System.Drawing.Color.FromArgb(CType(CType(180, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(9, Byte), Integer))
        Me.ButtonFormTopRanking.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(6, Byte), Integer))
        Me.ButtonFormTopRanking.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormTopRanking.ForeColor = System.Drawing.Color.White
        Me.ButtonFormTopRanking.GradientAngle = 125.0!
        Me.ButtonFormTopRanking.HoverColor = System.Drawing.Color.FromArgb(CType(CType(215, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ButtonFormTopRanking.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.ButtonFormTopRanking.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormTopRanking.Location = New System.Drawing.Point(258, 598)
        Me.ButtonFormTopRanking.Name = "ButtonFormTopRanking"
        Me.ButtonFormTopRanking.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormTopRanking.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.ButtonFormTopRanking.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonFormTopRanking.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormTopRanking.TabIndex = 19
        Me.ButtonFormTopRanking.Text = "🏆" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Top Ranking"
        Me.ButtonFormTopRanking.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ButtonFormTopRanking.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ButtonFormTopRanking.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ButtonFormTopRanking.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ButtonFormTaskManager
        '
        Me.ButtonFormTaskManager.BackColor = System.Drawing.Color.Transparent
        Me.ButtonFormTaskManager.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormTaskManager.BorderRadius = 14
        Me.ButtonFormTaskManager.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ButtonFormTaskManager.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ButtonFormTaskManager.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.ButtonFormTaskManager.FillColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.ButtonFormTaskManager.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.ButtonFormTaskManager.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormTaskManager.ForeColor = System.Drawing.Color.White
        Me.ButtonFormTaskManager.GradientAngle = 125.0!
        Me.ButtonFormTaskManager.HoverColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.ButtonFormTaskManager.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(69, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ButtonFormTaskManager.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormTaskManager.Location = New System.Drawing.Point(488, 598)
        Me.ButtonFormTaskManager.Name = "ButtonFormTaskManager"
        Me.ButtonFormTaskManager.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormTaskManager.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.ButtonFormTaskManager.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonFormTaskManager.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormTaskManager.TabIndex = 20
        Me.ButtonFormTaskManager.Text = "✅" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Task Manager"
        Me.ButtonFormTaskManager.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ButtonFormTaskManager.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ButtonFormTaskManager.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ButtonFormTaskManager.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'ButtonFormSysDashboard
        '
        Me.ButtonFormSysDashboard.BackColor = System.Drawing.Color.Transparent
        Me.ButtonFormSysDashboard.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormSysDashboard.BorderRadius = 14
        Me.ButtonFormSysDashboard.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.ButtonFormSysDashboard.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.ButtonFormSysDashboard.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.ButtonFormSysDashboard.FillColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.ButtonFormSysDashboard.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(136, Byte), Integer))
        Me.ButtonFormSysDashboard.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormSysDashboard.ForeColor = System.Drawing.Color.White
        Me.ButtonFormSysDashboard.GradientAngle = 125.0!
        Me.ButtonFormSysDashboard.HoverColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(129, Byte), Integer), CType(CType(124, Byte), Integer))
        Me.ButtonFormSysDashboard.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(183, Byte), Integer), CType(CType(171, Byte), Integer))
        Me.ButtonFormSysDashboard.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormSysDashboard.Location = New System.Drawing.Point(718, 598)
        Me.ButtonFormSysDashboard.Name = "ButtonFormSysDashboard"
        Me.ButtonFormSysDashboard.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ButtonFormSysDashboard.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.ButtonFormSysDashboard.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonFormSysDashboard.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormSysDashboard.TabIndex = 21
        Me.ButtonFormSysDashboard.Text = "🖥" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Sys Dashboard"
        Me.ButtonFormSysDashboard.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ButtonFormSysDashboard.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ButtonFormSysDashboard.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ButtonFormSysDashboard.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblFooter
        '
        Me.lblFooter.AnimationColor = System.Drawing.Color.Empty
        Me.lblFooter.BackGradientColor = System.Drawing.Color.Empty
        Me.lblFooter.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblFooter.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblFooter.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblFooter.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblFooter.ForeColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.lblFooter.GlowColor = System.Drawing.Color.Empty
        Me.lblFooter.HighlightColor = System.Drawing.Color.Empty
        Me.lblFooter.LineColor = System.Drawing.Color.Empty
        Me.lblFooter.LineGradientColor = System.Drawing.Color.Empty
        Me.lblFooter.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblFooter.Location = New System.Drawing.Point(0, 790)
        Me.lblFooter.Name = "lblFooter"
        Me.lblFooter.OutlineColor = System.Drawing.Color.Empty
        Me.lblFooter.ShadowColor = System.Drawing.Color.Empty
        Me.lblFooter.Size = New System.Drawing.Size(1180, 20)
        Me.lblFooter.TabIndex = 22
        Me.lblFooter.Text = "monstermcGui  ·  Crafted for real products  ·  Built with monstermcGui itself"
        Me.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblFooter.TextGradientColor = System.Drawing.Color.Empty
        Me.lblFooter.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblFooter.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblFooter.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblFooter.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'shadow
        '
        Me.shadow.CornerRadius = 16
        Me.shadow.OffsetY = 20
        Me.shadow.ShadowOpacity = 34
        Me.shadow.Target = Me
        '
        'resizer
        '
        Me.resizer.CornerRadius = 16
        Me.resizer.Form = Me
        Me.resizer.MoveControl = Me.hero
        '
        'dragger
        '
        Me.dragger.DockIndicatorColor = System.Drawing.Color.White
        Me.dragger.TargetControl = Me.hero
        '
        'closer
        '
        Me.closer.AccentColor = System.Drawing.Color.White
        Me.closer.Duration = 260
        Me.closer.TargetForm = Me
        '
        'Forms_Viewer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(9, Byte), Integer), CType(CType(13, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1180, 840)
        Me.Controls.Add(Me.bg)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Forms_Viewer"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Forms_Viewer"
        Me.bg.ResumeLayout(False)
        Me.hero.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents bg As monstermcGuiDll.MGradientPanel
    Friend WithEvents hero As monstermcGuiDll.MGradientPanel
    Friend WithEvents logoBadge As monstermcGuiDll.MCircleButton
    Friend WithEvents lblHeroTitle As monstermcGuiDll.MLabel
    Friend WithEvents lblHeroTag As monstermcGuiDll.MLabel
    Friend WithEvents chipStat1 As monstermcGuiDll.MChip
    Friend WithEvents chipStat2 As monstermcGuiDll.MChip
    Friend WithEvents chipStat3 As monstermcGuiDll.MChip
    Friend WithEvents ButtonForms_Viewer As monstermcGuiDll.MGradientButton
    Friend WithEvents ctlBox As monstermcGuiDll.MControlBox
    Friend WithEvents lblSection As monstermcGuiDll.MLabel
    Friend WithEvents lblSectionSub As monstermcGuiDll.MLabel
    Friend WithEvents ButtonAccountingDashboardForm As monstermcGuiDll.MGradientButton
    Friend WithEvents buttonFormAuroraSignIn As monstermcGuiDll.MGradientButton
    Friend WithEvents ButtonFormChatMessenger As monstermcGuiDll.MGradientButton
    Friend WithEvents ButtonFormCleanPulse As monstermcGuiDll.MGradientButton
    Friend WithEvents ButtonFormNovaBrowser As monstermcGuiDll.MGradientButton
    Friend WithEvents ButtonFormNetTools As monstermcGuiDll.MGradientButton
    Friend WithEvents ButtonFormLuminaWalls As monstermcGuiDll.MGradientButton
    Friend WithEvents ButtonFormLinkForge As monstermcGuiDll.MGradientButton
    Friend WithEvents ButtonFormRemoteAdminTool As monstermcGuiDll.MGradientButton
    Friend WithEvents ButtonFormPulseChat As monstermcGuiDll.MGradientButton
    Friend WithEvents ButtonFormPrismShowcase As monstermcGuiDll.MGradientButton
    Friend WithEvents ButtonFormNovaDashboard As monstermcGuiDll.MGradientButton
    Friend WithEvents ButtonFormSunsetStudio As monstermcGuiDll.MGradientButton
    Friend WithEvents ButtonFormSandwichPOS As monstermcGuiDll.MGradientButton
    Friend WithEvents ButtonFormRemoteTool As monstermcGuiDll.MGradientButton
    Friend WithEvents ButtonFormProjectHub As monstermcGuiDll.MGradientButton
    Friend WithEvents ButtonFormTopRanking As monstermcGuiDll.MGradientButton
    Friend WithEvents ButtonFormTaskManager As monstermcGuiDll.MGradientButton
    Friend WithEvents ButtonFormSysDashboard As monstermcGuiDll.MGradientButton
    Friend WithEvents lblFooter As monstermcGuiDll.MLabel
    Friend WithEvents shadow As monstermcGuiDll.MShadowForm
    Friend WithEvents resizer As monstermcGuiDll.MResizeForm
    Friend WithEvents dragger As monstermcGuiDll.MDragControl
    Friend WithEvents closer As monstermcGuiDll.MCloseForm
End Class