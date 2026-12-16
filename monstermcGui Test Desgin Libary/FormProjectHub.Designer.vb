' monstermcGui Test Desgin Libary - "Project Hub" (dark, frameless, no theme frame)
' Window chrome is built from standalone components: MGradientPanel + MPanel header + MControlBox + MShadowForm + MResizeForm + MDragControl + MCloseForm.
' Add a Form named FormProjectHub and replace its Designer file with this one.
' NOTE: this is an original project-management UI (brand "Flowboard"), not a clone of any real product's branding/logo.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormProjectHub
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
        Me.logoBadge = New monstermcGuiDll.MCircleButton()
        Me.lblBrand = New monstermcGuiDll.MLabel()
        Me.txtSearch = New monstermcGuiDll.MTextBox()
        Me.btnNew = New monstermcGuiDll.MGradientButton()
        Me.btnCalendarTop = New monstermcGuiDll.MButtonHoverEffect()
        Me.btnNotifTop = New monstermcGuiDll.MButtonHoverEffect()
        Me.avatarMe = New monstermcGuiDll.MCircleButton()
        Me.ctlBox = New monstermcGuiDll.MControlBox()
        Me.navRail = New monstermcGuiDll.MPanel()
        Me.navHome = New monstermcGuiDll.MButtonHoverEffect()
        Me.navInbox = New monstermcGuiDll.MButtonHoverEffect()
        Me.navTasks = New monstermcGuiDll.MButtonHoverEffect()
        Me.navDocs = New monstermcGuiDll.MButtonHoverEffect()
        Me.navGoals = New monstermcGuiDll.MButtonHoverEffect()
        Me.navSpaces = New monstermcGuiDll.MButtonHoverEffect()
        Me.sidebar = New monstermcGuiDll.MPanel()
        Me.rowPin1 = New monstermcGuiDll.MPanel()
        Me.accentPin1 = New monstermcGuiDll.MPanel()
        Me.iconPin1 = New monstermcGuiDll.MPanel()
        Me.lblIcPin1 = New monstermcGuiDll.MLabel()
        Me.lblNamePin1 = New monstermcGuiDll.MLabel()
        Me.rowPin2 = New monstermcGuiDll.MPanel()
        Me.iconPin2 = New monstermcGuiDll.MPanel()
        Me.lblIcPin2 = New monstermcGuiDll.MLabel()
        Me.lblNamePin2 = New monstermcGuiDll.MLabel()
        Me.badgePin2 = New monstermcGuiDll.MBadge()
        Me.rowProj1 = New monstermcGuiDll.MPanel()
        Me.iconProj1 = New monstermcGuiDll.MPanel()
        Me.lblIcProj1 = New monstermcGuiDll.MLabel()
        Me.lblNameProj1 = New monstermcGuiDll.MLabel()
        Me.rowProj2 = New monstermcGuiDll.MPanel()
        Me.iconProj2 = New monstermcGuiDll.MPanel()
        Me.lblIcProj2 = New monstermcGuiDll.MLabel()
        Me.lblNameProj2 = New monstermcGuiDll.MLabel()
        Me.rowProj3 = New monstermcGuiDll.MPanel()
        Me.iconProj3 = New monstermcGuiDll.MPanel()
        Me.lblIcProj3 = New monstermcGuiDll.MLabel()
        Me.lblNameProj3 = New monstermcGuiDll.MLabel()
        Me.rowDm1 = New monstermcGuiDll.MPanel()
        Me.avDm1 = New monstermcGuiDll.MCircleButton()
        Me.lblNameDm1 = New monstermcGuiDll.MLabel()
        Me.badgeDm1 = New monstermcGuiDll.MBadge()
        Me.rowDm2 = New monstermcGuiDll.MPanel()
        Me.avDm2 = New monstermcGuiDll.MCircleButton()
        Me.lblNameDm2 = New monstermcGuiDll.MLabel()
        Me.rowDm3 = New monstermcGuiDll.MPanel()
        Me.avDm3 = New monstermcGuiDll.MCircleButton()
        Me.lblNameDm3 = New monstermcGuiDll.MLabel()
        Me.lblWorkspace = New monstermcGuiDll.MLabel()
        Me.btnAddProj = New monstermcGuiDll.MButtonHoverEffect()
        Me.sepSidebar1 = New monstermcGuiDll.MHSeparator()
        Me.lblPinnedHdr = New monstermcGuiDll.MLabel()
        Me.lblProjHdr = New monstermcGuiDll.MLabel()
        Me.sepSidebar2 = New monstermcGuiDll.MHSeparator()
        Me.lblDmHdr = New monstermcGuiDll.MLabel()
        Me.mainArea = New monstermcGuiDll.MContainer()
        Me.lblProjectTitle = New monstermcGuiDll.MLabel()
        Me.lblProjectMeta = New monstermcGuiDll.MLabel()
        Me.avStack1 = New monstermcGuiDll.MCircleButton()
        Me.avStack2 = New monstermcGuiDll.MCircleButton()
        Me.avStack3 = New monstermcGuiDll.MCircleButton()
        Me.btnJoin = New monstermcGuiDll.MButtonHoverEffect()
        Me.lblMembers = New monstermcGuiDll.MLabel()
        Me.btnBellMain = New monstermcGuiDll.MButtonHoverEffect()
        Me.badgeBellMain = New monstermcGuiDll.MBadge()
        Me.btnShare = New monstermcGuiDll.MGradientButton()
        Me.btnPanelToggle = New monstermcGuiDll.MButtonHoverEffect()
        Me.sepMainHeader = New monstermcGuiDll.MHSeparator()
        Me.tabList = New monstermcGuiDll.MChip()
        Me.tabBoard = New monstermcGuiDll.MChip()
        Me.tabGantt = New monstermcGuiDll.MChip()
        Me.tabCalendar = New monstermcGuiDll.MChip()
        Me.tabDoc = New monstermcGuiDll.MChip()
        Me.chipStatus = New monstermcGuiDll.MChip()
        Me.chipAssignee = New monstermcGuiDll.MChip()
        Me.chipType = New monstermcGuiDll.MChip()
        Me.chipPriority = New monstermcGuiDll.MChip()
        Me.task1 = New monstermcGuiDll.MPanel()
        Me.accentTask1 = New monstermcGuiDll.MPanel()
        Me.chkTask1 = New monstermcGuiDll.MCircleButton()
        Me.lblTaskName1 = New monstermcGuiDll.MLabel()
        Me.barProgress1 = New monstermcGuiDll.MProgressBar()
        Me.pillStatus1 = New monstermcGuiDll.MChip()
        Me.avTask1_0 = New monstermcGuiDll.MCircleButton()
        Me.avTask1_1 = New monstermcGuiDll.MCircleButton()
        Me.lblDue1 = New monstermcGuiDll.MLabel()
        Me.lblFlag1 = New monstermcGuiDll.MLabel()
        Me.task2 = New monstermcGuiDll.MPanel()
        Me.accentTask2 = New monstermcGuiDll.MPanel()
        Me.chkTask2 = New monstermcGuiDll.MCircleButton()
        Me.lblTaskName2 = New monstermcGuiDll.MLabel()
        Me.barProgress2 = New monstermcGuiDll.MProgressBar()
        Me.pillStatus2 = New monstermcGuiDll.MChip()
        Me.avTask2_0 = New monstermcGuiDll.MCircleButton()
        Me.lblDue2 = New monstermcGuiDll.MLabel()
        Me.lblFlag2 = New monstermcGuiDll.MLabel()
        Me.task3 = New monstermcGuiDll.MPanel()
        Me.accentTask3 = New monstermcGuiDll.MPanel()
        Me.chkTask3 = New monstermcGuiDll.MCircleButton()
        Me.lblTaskName3 = New monstermcGuiDll.MLabel()
        Me.barProgress3 = New monstermcGuiDll.MProgressBar()
        Me.pillStatus3 = New monstermcGuiDll.MChip()
        Me.avTask3_0 = New monstermcGuiDll.MCircleButton()
        Me.lblDue3 = New monstermcGuiDll.MLabel()
        Me.task4 = New monstermcGuiDll.MPanel()
        Me.accentTask4 = New monstermcGuiDll.MPanel()
        Me.chkTask4 = New monstermcGuiDll.MCircleButton()
        Me.lblTaskName4 = New monstermcGuiDll.MLabel()
        Me.barProgress4 = New monstermcGuiDll.MProgressBar()
        Me.pillStatus4 = New monstermcGuiDll.MChip()
        Me.avTask4_0 = New monstermcGuiDll.MCircleButton()
        Me.avTask4_1 = New monstermcGuiDll.MCircleButton()
        Me.lblDue4 = New monstermcGuiDll.MLabel()
        Me.task5 = New monstermcGuiDll.MPanel()
        Me.accentTask5 = New monstermcGuiDll.MPanel()
        Me.chkTask5 = New monstermcGuiDll.MCircleButton()
        Me.lblTaskName5 = New monstermcGuiDll.MLabel()
        Me.barProgress5 = New monstermcGuiDll.MProgressBar()
        Me.pillStatus5 = New monstermcGuiDll.MChip()
        Me.avTask5_0 = New monstermcGuiDll.MCircleButton()
        Me.avTask5_1 = New monstermcGuiDll.MCircleButton()
        Me.lblDue5 = New monstermcGuiDll.MLabel()
        Me.task6 = New monstermcGuiDll.MPanel()
        Me.accentTask6 = New monstermcGuiDll.MPanel()
        Me.chkTask6 = New monstermcGuiDll.MCircleButton()
        Me.lblTaskName6 = New monstermcGuiDll.MLabel()
        Me.barProgress6 = New monstermcGuiDll.MProgressBar()
        Me.pillStatus6 = New monstermcGuiDll.MChip()
        Me.avTask6_0 = New monstermcGuiDll.MCircleButton()
        Me.lblDue6 = New monstermcGuiDll.MLabel()
        Me.rightPanel = New monstermcGuiDll.MPanel()
        Me.conn1 = New monstermcGuiDll.MPanel()
        Me.dot1 = New monstermcGuiDll.MCircleButton()
        Me.lblConnTitle1 = New monstermcGuiDll.MLabel()
        Me.pillConn1 = New monstermcGuiDll.MChip()
        Me.lblConnSub1 = New monstermcGuiDll.MLabel()
        Me.lblConnMeta1 = New monstermcGuiDll.MLabel()
        Me.conn2 = New monstermcGuiDll.MPanel()
        Me.dot2 = New monstermcGuiDll.MCircleButton()
        Me.lblConnTitle2 = New monstermcGuiDll.MLabel()
        Me.pillConn2 = New monstermcGuiDll.MChip()
        Me.lblConnSub2 = New monstermcGuiDll.MLabel()
        Me.lblConnMeta2 = New monstermcGuiDll.MLabel()
        Me.conn3 = New monstermcGuiDll.MPanel()
        Me.dot3 = New monstermcGuiDll.MCircleButton()
        Me.lblConnTitle3 = New monstermcGuiDll.MLabel()
        Me.pillConn3 = New monstermcGuiDll.MChip()
        Me.lblConnSub3 = New monstermcGuiDll.MLabel()
        Me.lblConnMeta3 = New monstermcGuiDll.MLabel()
        Me.conn4 = New monstermcGuiDll.MPanel()
        Me.dot4 = New monstermcGuiDll.MCircleButton()
        Me.lblConnTitle4 = New monstermcGuiDll.MLabel()
        Me.pillConn4 = New monstermcGuiDll.MChip()
        Me.lblConnSub4 = New monstermcGuiDll.MLabel()
        Me.lblConnMeta4 = New monstermcGuiDll.MLabel()
        Me.lblDetailsHdr = New monstermcGuiDll.MLabel()
        Me.btnCloseRight = New monstermcGuiDll.MButtonHoverEffect()
        Me.tabLinked = New monstermcGuiDll.MChip()
        Me.tabRefs = New monstermcGuiDll.MChip()
        Me.rchipStatus = New monstermcGuiDll.MChip()
        Me.rchipAssignee = New monstermcGuiDll.MChip()
        Me.rchipType = New monstermcGuiDll.MChip()
        Me.sepRight1 = New monstermcGuiDll.MHSeparator()
        Me.lblTodayHdr = New monstermcGuiDll.MLabel()
        Me.lblYesterdayHdr = New monstermcGuiDll.MLabel()
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.bg.SuspendLayout()
        Me.header.SuspendLayout()
        Me.navRail.SuspendLayout()
        Me.sidebar.SuspendLayout()
        Me.rowPin1.SuspendLayout()
        Me.iconPin1.SuspendLayout()
        Me.rowPin2.SuspendLayout()
        Me.iconPin2.SuspendLayout()
        Me.rowProj1.SuspendLayout()
        Me.iconProj1.SuspendLayout()
        Me.rowProj2.SuspendLayout()
        Me.iconProj2.SuspendLayout()
        Me.rowProj3.SuspendLayout()
        Me.iconProj3.SuspendLayout()
        Me.rowDm1.SuspendLayout()
        Me.rowDm2.SuspendLayout()
        Me.rowDm3.SuspendLayout()
        Me.mainArea.SuspendLayout()
        Me.task1.SuspendLayout()
        Me.task2.SuspendLayout()
        Me.task3.SuspendLayout()
        Me.task4.SuspendLayout()
        Me.task5.SuspendLayout()
        Me.task6.SuspendLayout()
        Me.rightPanel.SuspendLayout()
        Me.conn1.SuspendLayout()
        Me.conn2.SuspendLayout()
        Me.conn3.SuspendLayout()
        Me.conn4.SuspendLayout()
        Me.SuspendLayout()
        '
        'bg
        '
        Me.bg.BackColor = System.Drawing.Color.Transparent
        Me.bg.BorderColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bg.BorderGradientColor = System.Drawing.Color.Empty
        Me.bg.BorderRadius = 0
        Me.bg.Controls.Add(Me.header)
        Me.bg.Controls.Add(Me.navRail)
        Me.bg.Controls.Add(Me.sidebar)
        Me.bg.Controls.Add(Me.mainArea)
        Me.bg.Controls.Add(Me.rightPanel)
        Me.bg.Dock = System.Windows.Forms.DockStyle.Fill
        Me.bg.EndColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(14, Byte), Integer))
        Me.bg.GradientAngle = 90.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Padding = New System.Windows.Forms.Padding(6)
        Me.bg.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.bg.Size = New System.Drawing.Size(1500, 900)
        Me.bg.SpotlightColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.bg.StartColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(14, Byte), Integer), CType(CType(20, Byte), Integer))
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
        Me.header.Controls.Add(Me.logoBadge)
        Me.header.Controls.Add(Me.lblBrand)
        Me.header.Controls.Add(Me.txtSearch)
        Me.header.Controls.Add(Me.btnNew)
        Me.header.Controls.Add(Me.btnCalendarTop)
        Me.header.Controls.Add(Me.btnNotifTop)
        Me.header.Controls.Add(Me.avatarMe)
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.Elevation = 2
        Me.header.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.header.FillGradientColor = System.Drawing.Color.Empty
        Me.header.HoverBorderColor = System.Drawing.Color.Empty
        Me.header.HoverFillColor = System.Drawing.Color.Empty
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.Padding = New System.Windows.Forms.Padding(6)
        Me.header.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.header.ShadowSize = 6
        Me.header.ShowShadow = True
        Me.header.Size = New System.Drawing.Size(1500, 64)
        Me.header.TabIndex = 0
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
        Me.logoBadge.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.logoBadge.ForeColor = System.Drawing.Color.White
        Me.logoBadge.HoverColor = System.Drawing.Color.Transparent
        Me.logoBadge.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.logoBadge.HoverRingColor = System.Drawing.Color.Empty
        Me.logoBadge.HoverRingColor2 = System.Drawing.Color.Empty
        Me.logoBadge.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.logoBadge.ImagePadding = 0
        Me.logoBadge.Location = New System.Drawing.Point(16, 12)
        Me.logoBadge.Name = "logoBadge"
        Me.logoBadge.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.logoBadge.PressedColor = System.Drawing.Color.Transparent
        Me.logoBadge.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.logoBadge.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.logoBadge.RingColor = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.logoBadge.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.logoBadge.RingThickness = 2
        Me.logoBadge.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.logoBadge.Size = New System.Drawing.Size(40, 40)
        Me.logoBadge.TabIndex = 0
        Me.logoBadge.Text = "F"
        Me.logoBadge.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.logoBadge.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.logoBadge.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.logoBadge.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblBrand
        '
        Me.lblBrand.AnimationColor = System.Drawing.Color.Empty
        Me.lblBrand.BackGradientColor = System.Drawing.Color.Empty
        Me.lblBrand.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblBrand.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblBrand.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 12.5!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblBrand.GlowColor = System.Drawing.Color.Empty
        Me.lblBrand.HighlightColor = System.Drawing.Color.Empty
        Me.lblBrand.LineColor = System.Drawing.Color.Empty
        Me.lblBrand.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBrand.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBrand.Location = New System.Drawing.Point(64, 20)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.OutlineColor = System.Drawing.Color.Empty
        Me.lblBrand.ShadowColor = System.Drawing.Color.Empty
        Me.lblBrand.Size = New System.Drawing.Size(140, 24)
        Me.lblBrand.TabIndex = 1
        Me.lblBrand.Text = "Flowboard"
        Me.lblBrand.TextGradientColor = System.Drawing.Color.Empty
        Me.lblBrand.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBrand.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBrand.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBrand.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'txtSearch
        '
        Me.txtSearch.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtSearch.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtSearch.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.txtSearch.CornerRadius = 10
        Me.txtSearch.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.txtSearch.ErrorColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.txtSearch.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtSearch.FocusBorderColor = System.Drawing.Color.Empty
        Me.txtSearch.FocusFillColor = System.Drawing.Color.Empty
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtSearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtSearch.HelperColor = System.Drawing.Color.Empty
        Me.txtSearch.HoverBorderColor = System.Drawing.Color.Empty
        Me.txtSearch.HoverFillColor = System.Drawing.Color.Empty
        Me.txtSearch.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtSearch.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtSearch.LeftIcon = monstermcGuiDll.MTextIcon.Search
        Me.txtSearch.Location = New System.Drawing.Point(550, 14)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtSearch.PlaceholderText = "Search or ask AI..."
        Me.txtSearch.Size = New System.Drawing.Size(400, 36)
        Me.txtSearch.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtSearch.SuccessColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.txtSearch.TabIndex = 2
        Me.txtSearch.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.txtSearch.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.txtSearch.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtSearch.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.txtSearch.WarningColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        '
        'btnNew
        '
        Me.btnNew.BackColor = System.Drawing.Color.Transparent
        Me.btnNew.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnNew.BorderRadius = 10
        Me.btnNew.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnNew.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnNew.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnNew.FillColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.btnNew.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.btnNew.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnNew.ForeColor = System.Drawing.Color.White
        Me.btnNew.HoverColor = System.Drawing.Color.FromArgb(CType(CType(119, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnNew.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnNew.HoverTextColor = System.Drawing.Color.Empty
        Me.btnNew.Location = New System.Drawing.Point(1094, 14)
        Me.btnNew.Name = "btnNew"
        Me.btnNew.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnNew.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.btnNew.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnNew.Size = New System.Drawing.Size(92, 36)
        Me.btnNew.TabIndex = 3
        Me.btnNew.Text = "+  New"
        Me.btnNew.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnNew.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnNew.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnNew.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnCalendarTop
        '
        Me.btnCalendarTop.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnCalendarTop.ColorHover = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.btnCalendarTop.ColorNone = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.btnCalendarTop.CornerRadius = 10
        Me.btnCalendarTop.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnCalendarTop.FillHoverColor = System.Drawing.Color.Empty
        Me.btnCalendarTop.Font = New System.Drawing.Font("Segoe UI Emoji", 10.0!)
        Me.btnCalendarTop.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnCalendarTop.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnCalendarTop.Location = New System.Drawing.Point(1206, 14)
        Me.btnCalendarTop.Name = "btnCalendarTop"
        Me.btnCalendarTop.Size = New System.Drawing.Size(36, 36)
        Me.btnCalendarTop.TabIndex = 4
        Me.btnCalendarTop.Text = "📅"
        Me.btnCalendarTop.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        Me.btnCalendarTop.TextHoverColor = System.Drawing.Color.Empty
        Me.btnCalendarTop.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnCalendarTop.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnCalendarTop.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnCalendarTop.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnNotifTop
        '
        Me.btnNotifTop.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnNotifTop.ColorHover = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.btnNotifTop.ColorNone = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.btnNotifTop.CornerRadius = 10
        Me.btnNotifTop.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnNotifTop.FillHoverColor = System.Drawing.Color.Empty
        Me.btnNotifTop.Font = New System.Drawing.Font("Segoe UI Emoji", 10.0!)
        Me.btnNotifTop.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnNotifTop.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnNotifTop.Location = New System.Drawing.Point(1250, 14)
        Me.btnNotifTop.Name = "btnNotifTop"
        Me.btnNotifTop.Size = New System.Drawing.Size(36, 36)
        Me.btnNotifTop.TabIndex = 5
        Me.btnNotifTop.Text = "🔔"
        Me.btnNotifTop.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        Me.btnNotifTop.TextHoverColor = System.Drawing.Color.Empty
        Me.btnNotifTop.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnNotifTop.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnNotifTop.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnNotifTop.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'avatarMe
        '
        Me.avatarMe.BackColor = System.Drawing.Color.Transparent
        Me.avatarMe.BadgeBorderColor = System.Drawing.Color.White
        Me.avatarMe.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avatarMe.BadgeTextColor = System.Drawing.Color.White
        Me.avatarMe.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avatarMe.BorderRadius = 9999
        Me.avatarMe.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avatarMe.CheckedRingColor = System.Drawing.Color.Empty
        Me.avatarMe.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avatarMe.Circular = True
        Me.avatarMe.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avatarMe.ClipImage = True
        Me.avatarMe.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avatarMe.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avatarMe.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avatarMe.FillColor = System.Drawing.Color.Transparent
        Me.avatarMe.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.avatarMe.ForeColor = System.Drawing.Color.White
        Me.avatarMe.HoverColor = System.Drawing.Color.Transparent
        Me.avatarMe.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarMe.HoverRingColor = System.Drawing.Color.Empty
        Me.avatarMe.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avatarMe.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avatarMe.ImagePadding = 0
        Me.avatarMe.Location = New System.Drawing.Point(1298, 12)
        Me.avatarMe.Name = "avatarMe"
        Me.avatarMe.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.avatarMe.PressedColor = System.Drawing.Color.Transparent
        Me.avatarMe.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarMe.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avatarMe.RingColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.avatarMe.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.avatarMe.RingThickness = 2
        Me.avatarMe.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avatarMe.Size = New System.Drawing.Size(40, 40)
        Me.avatarMe.TabIndex = 6
        Me.avatarMe.Text = "Y"
        Me.avatarMe.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avatarMe.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avatarMe.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avatarMe.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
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
        Me.ctlBox.Location = New System.Drawing.Point(1354, 16)
        Me.ctlBox.MaximizeDotColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ctlBox.MinimizeDotColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(188, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.ctlBox.Name = "ctlBox"
        Me.ctlBox.OutlineColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.ctlBox.PressedColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ctlBox.ShowMaximize = False
        Me.ctlBox.Size = New System.Drawing.Size(52, 36)
        Me.ctlBox.TabIndex = 7
        Me.ctlBox.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.ctlBox.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.ctlBox.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ctlBox.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'navRail
        '
        Me.navRail.BackColor = System.Drawing.Color.Transparent
        Me.navRail.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.navRail.BorderGradientColor = System.Drawing.Color.Empty
        Me.navRail.BorderRadius = 0
        Me.navRail.BorderThickness = 0
        Me.navRail.Controls.Add(Me.navHome)
        Me.navRail.Controls.Add(Me.navInbox)
        Me.navRail.Controls.Add(Me.navTasks)
        Me.navRail.Controls.Add(Me.navDocs)
        Me.navRail.Controls.Add(Me.navGoals)
        Me.navRail.Controls.Add(Me.navSpaces)
        Me.navRail.FillColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(14, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.navRail.FillGradientColor = System.Drawing.Color.Empty
        Me.navRail.HoverBorderColor = System.Drawing.Color.Empty
        Me.navRail.HoverFillColor = System.Drawing.Color.Empty
        Me.navRail.Location = New System.Drawing.Point(0, 64)
        Me.navRail.Name = "navRail"
        Me.navRail.Padding = New System.Windows.Forms.Padding(6)
        Me.navRail.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.navRail.Size = New System.Drawing.Size(64, 836)
        Me.navRail.TabIndex = 1
        '
        'navHome
        '
        Me.navHome.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.navHome.ColorHover = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.navHome.ColorNone = System.Drawing.Color.Transparent
        Me.navHome.CornerRadius = 12
        Me.navHome.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.navHome.FillHoverColor = System.Drawing.Color.Empty
        Me.navHome.Font = New System.Drawing.Font("Segoe UI Emoji", 13.0!)
        Me.navHome.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.navHome.HoverEffect = monstermcGuiDll.MHoverEffectStyle.SlideFill
        Me.navHome.Location = New System.Drawing.Point(12, 20)
        Me.navHome.Name = "navHome"
        Me.navHome.Size = New System.Drawing.Size(40, 40)
        Me.navHome.TabIndex = 0
        Me.navHome.Text = "🏠"
        Me.navHome.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        Me.navHome.TextHoverColor = System.Drawing.Color.Empty
        Me.navHome.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.navHome.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.navHome.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.navHome.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'navInbox
        '
        Me.navInbox.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.navInbox.ColorHover = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.navInbox.ColorNone = System.Drawing.Color.Transparent
        Me.navInbox.CornerRadius = 12
        Me.navInbox.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.navInbox.FillHoverColor = System.Drawing.Color.Empty
        Me.navInbox.Font = New System.Drawing.Font("Segoe UI Emoji", 13.0!)
        Me.navInbox.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.navInbox.HoverEffect = monstermcGuiDll.MHoverEffectStyle.SlideFill
        Me.navInbox.Location = New System.Drawing.Point(12, 76)
        Me.navInbox.Name = "navInbox"
        Me.navInbox.Size = New System.Drawing.Size(40, 40)
        Me.navInbox.TabIndex = 1
        Me.navInbox.Text = "📥"
        Me.navInbox.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        Me.navInbox.TextHoverColor = System.Drawing.Color.Empty
        Me.navInbox.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.navInbox.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.navInbox.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.navInbox.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'navTasks
        '
        Me.navTasks.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.navTasks.ColorHover = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.navTasks.ColorNone = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.navTasks.CornerRadius = 12
        Me.navTasks.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.navTasks.FillHoverColor = System.Drawing.Color.Empty
        Me.navTasks.Font = New System.Drawing.Font("Segoe UI Emoji", 13.0!)
        Me.navTasks.ForeColor = System.Drawing.Color.White
        Me.navTasks.HoverEffect = monstermcGuiDll.MHoverEffectStyle.SlideFill
        Me.navTasks.Location = New System.Drawing.Point(12, 132)
        Me.navTasks.Name = "navTasks"
        Me.navTasks.Selected = True
        Me.navTasks.Size = New System.Drawing.Size(40, 40)
        Me.navTasks.TabIndex = 2
        Me.navTasks.Text = "✓"
        Me.navTasks.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        Me.navTasks.TextHoverColor = System.Drawing.Color.Empty
        Me.navTasks.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.navTasks.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.navTasks.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.navTasks.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'navDocs
        '
        Me.navDocs.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.navDocs.ColorHover = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.navDocs.ColorNone = System.Drawing.Color.Transparent
        Me.navDocs.CornerRadius = 12
        Me.navDocs.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.navDocs.FillHoverColor = System.Drawing.Color.Empty
        Me.navDocs.Font = New System.Drawing.Font("Segoe UI Emoji", 13.0!)
        Me.navDocs.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.navDocs.HoverEffect = monstermcGuiDll.MHoverEffectStyle.SlideFill
        Me.navDocs.Location = New System.Drawing.Point(12, 188)
        Me.navDocs.Name = "navDocs"
        Me.navDocs.Size = New System.Drawing.Size(40, 40)
        Me.navDocs.TabIndex = 3
        Me.navDocs.Text = "📄"
        Me.navDocs.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        Me.navDocs.TextHoverColor = System.Drawing.Color.Empty
        Me.navDocs.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.navDocs.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.navDocs.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.navDocs.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'navGoals
        '
        Me.navGoals.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.navGoals.ColorHover = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.navGoals.ColorNone = System.Drawing.Color.Transparent
        Me.navGoals.CornerRadius = 12
        Me.navGoals.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.navGoals.FillHoverColor = System.Drawing.Color.Empty
        Me.navGoals.Font = New System.Drawing.Font("Segoe UI Emoji", 13.0!)
        Me.navGoals.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.navGoals.HoverEffect = monstermcGuiDll.MHoverEffectStyle.SlideFill
        Me.navGoals.Location = New System.Drawing.Point(12, 244)
        Me.navGoals.Name = "navGoals"
        Me.navGoals.Size = New System.Drawing.Size(40, 40)
        Me.navGoals.TabIndex = 4
        Me.navGoals.Text = "🎯"
        Me.navGoals.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        Me.navGoals.TextHoverColor = System.Drawing.Color.Empty
        Me.navGoals.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.navGoals.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.navGoals.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.navGoals.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'navSpaces
        '
        Me.navSpaces.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.navSpaces.ColorHover = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.navSpaces.ColorNone = System.Drawing.Color.Transparent
        Me.navSpaces.CornerRadius = 12
        Me.navSpaces.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.navSpaces.FillHoverColor = System.Drawing.Color.Empty
        Me.navSpaces.Font = New System.Drawing.Font("Segoe UI Emoji", 13.0!)
        Me.navSpaces.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.navSpaces.HoverEffect = monstermcGuiDll.MHoverEffectStyle.SlideFill
        Me.navSpaces.Location = New System.Drawing.Point(12, 300)
        Me.navSpaces.Name = "navSpaces"
        Me.navSpaces.Size = New System.Drawing.Size(40, 40)
        Me.navSpaces.TabIndex = 5
        Me.navSpaces.Text = "🗂"
        Me.navSpaces.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        Me.navSpaces.TextHoverColor = System.Drawing.Color.Empty
        Me.navSpaces.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.navSpaces.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.navSpaces.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.navSpaces.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sidebar
        '
        Me.sidebar.BackColor = System.Drawing.Color.Transparent
        Me.sidebar.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.sidebar.BorderGradientColor = System.Drawing.Color.Empty
        Me.sidebar.BorderRadius = 0
        Me.sidebar.Controls.Add(Me.rowPin1)
        Me.sidebar.Controls.Add(Me.rowPin2)
        Me.sidebar.Controls.Add(Me.rowProj1)
        Me.sidebar.Controls.Add(Me.rowProj2)
        Me.sidebar.Controls.Add(Me.rowProj3)
        Me.sidebar.Controls.Add(Me.rowDm1)
        Me.sidebar.Controls.Add(Me.rowDm2)
        Me.sidebar.Controls.Add(Me.rowDm3)
        Me.sidebar.Controls.Add(Me.lblWorkspace)
        Me.sidebar.Controls.Add(Me.btnAddProj)
        Me.sidebar.Controls.Add(Me.sepSidebar1)
        Me.sidebar.Controls.Add(Me.lblPinnedHdr)
        Me.sidebar.Controls.Add(Me.lblProjHdr)
        Me.sidebar.Controls.Add(Me.sepSidebar2)
        Me.sidebar.Controls.Add(Me.lblDmHdr)
        Me.sidebar.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.sidebar.FillGradientColor = System.Drawing.Color.Empty
        Me.sidebar.HoverBorderColor = System.Drawing.Color.Empty
        Me.sidebar.HoverFillColor = System.Drawing.Color.Empty
        Me.sidebar.Location = New System.Drawing.Point(64, 64)
        Me.sidebar.Name = "sidebar"
        Me.sidebar.Padding = New System.Windows.Forms.Padding(6)
        Me.sidebar.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.sidebar.Size = New System.Drawing.Size(260, 836)
        Me.sidebar.TabIndex = 2
        '
        'rowPin1
        '
        Me.rowPin1.BackColor = System.Drawing.Color.Transparent
        Me.rowPin1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rowPin1.BorderGradientColor = System.Drawing.Color.Empty
        Me.rowPin1.BorderThickness = 0
        Me.rowPin1.Controls.Add(Me.accentPin1)
        Me.rowPin1.Controls.Add(Me.iconPin1)
        Me.rowPin1.Controls.Add(Me.lblNamePin1)
        Me.rowPin1.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rowPin1.FillGradientColor = System.Drawing.Color.Empty
        Me.rowPin1.HoverBorderColor = System.Drawing.Color.Empty
        Me.rowPin1.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rowPin1.Location = New System.Drawing.Point(12, 88)
        Me.rowPin1.Name = "rowPin1"
        Me.rowPin1.Padding = New System.Windows.Forms.Padding(6)
        Me.rowPin1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rowPin1.Size = New System.Drawing.Size(236, 52)
        Me.rowPin1.TabIndex = 0
        '
        'accentPin1
        '
        Me.accentPin1.BackColor = System.Drawing.Color.Transparent
        Me.accentPin1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.accentPin1.BorderGradientColor = System.Drawing.Color.Empty
        Me.accentPin1.BorderRadius = 0
        Me.accentPin1.BorderThickness = 0
        Me.accentPin1.FillColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.accentPin1.FillGradientColor = System.Drawing.Color.Empty
        Me.accentPin1.HoverBorderColor = System.Drawing.Color.Empty
        Me.accentPin1.HoverFillColor = System.Drawing.Color.Empty
        Me.accentPin1.Location = New System.Drawing.Point(0, 0)
        Me.accentPin1.Name = "accentPin1"
        Me.accentPin1.Padding = New System.Windows.Forms.Padding(6)
        Me.accentPin1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.accentPin1.Size = New System.Drawing.Size(8, 52)
        Me.accentPin1.TabIndex = 0
        '
        'iconPin1
        '
        Me.iconPin1.BackColor = System.Drawing.Color.Transparent
        Me.iconPin1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.iconPin1.BorderGradientColor = System.Drawing.Color.Empty
        Me.iconPin1.BorderRadius = 8
        Me.iconPin1.BorderThickness = 0
        Me.iconPin1.Controls.Add(Me.lblIcPin1)
        Me.iconPin1.FillColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.iconPin1.FillGradientColor = System.Drawing.Color.Empty
        Me.iconPin1.HoverBorderColor = System.Drawing.Color.Empty
        Me.iconPin1.HoverFillColor = System.Drawing.Color.Empty
        Me.iconPin1.Location = New System.Drawing.Point(14, 12)
        Me.iconPin1.Name = "iconPin1"
        Me.iconPin1.Padding = New System.Windows.Forms.Padding(6)
        Me.iconPin1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.iconPin1.Size = New System.Drawing.Size(28, 28)
        Me.iconPin1.TabIndex = 1
        '
        'lblIcPin1
        '
        Me.lblIcPin1.AnimationColor = System.Drawing.Color.Empty
        Me.lblIcPin1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblIcPin1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblIcPin1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblIcPin1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblIcPin1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblIcPin1.ForeColor = System.Drawing.Color.White
        Me.lblIcPin1.GlowColor = System.Drawing.Color.Empty
        Me.lblIcPin1.HighlightColor = System.Drawing.Color.Empty
        Me.lblIcPin1.LineColor = System.Drawing.Color.Empty
        Me.lblIcPin1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblIcPin1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblIcPin1.Location = New System.Drawing.Point(0, 0)
        Me.lblIcPin1.Name = "lblIcPin1"
        Me.lblIcPin1.OutlineColor = System.Drawing.Color.Empty
        Me.lblIcPin1.ShadowColor = System.Drawing.Color.Empty
        Me.lblIcPin1.Size = New System.Drawing.Size(28, 28)
        Me.lblIcPin1.TabIndex = 0
        Me.lblIcPin1.Text = "W"
        Me.lblIcPin1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblIcPin1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblIcPin1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblIcPin1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblIcPin1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblIcPin1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblNamePin1
        '
        Me.lblNamePin1.AnimationColor = System.Drawing.Color.Empty
        Me.lblNamePin1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblNamePin1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblNamePin1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblNamePin1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblNamePin1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblNamePin1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblNamePin1.GlowColor = System.Drawing.Color.Empty
        Me.lblNamePin1.HighlightColor = System.Drawing.Color.Empty
        Me.lblNamePin1.LineColor = System.Drawing.Color.Empty
        Me.lblNamePin1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblNamePin1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblNamePin1.Location = New System.Drawing.Point(54, 16)
        Me.lblNamePin1.Name = "lblNamePin1"
        Me.lblNamePin1.OutlineColor = System.Drawing.Color.Empty
        Me.lblNamePin1.ShadowColor = System.Drawing.Color.Empty
        Me.lblNamePin1.Size = New System.Drawing.Size(140, 20)
        Me.lblNamePin1.TabIndex = 2
        Me.lblNamePin1.Text = "Website Redesign"
        Me.lblNamePin1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblNamePin1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblNamePin1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblNamePin1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblNamePin1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rowPin2
        '
        Me.rowPin2.BackColor = System.Drawing.Color.Transparent
        Me.rowPin2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rowPin2.BorderGradientColor = System.Drawing.Color.Empty
        Me.rowPin2.BorderThickness = 0
        Me.rowPin2.Controls.Add(Me.iconPin2)
        Me.rowPin2.Controls.Add(Me.lblNamePin2)
        Me.rowPin2.Controls.Add(Me.badgePin2)
        Me.rowPin2.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.rowPin2.FillGradientColor = System.Drawing.Color.Empty
        Me.rowPin2.HoverBorderColor = System.Drawing.Color.Empty
        Me.rowPin2.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rowPin2.Location = New System.Drawing.Point(12, 146)
        Me.rowPin2.Name = "rowPin2"
        Me.rowPin2.Padding = New System.Windows.Forms.Padding(6)
        Me.rowPin2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rowPin2.Size = New System.Drawing.Size(236, 52)
        Me.rowPin2.TabIndex = 1
        '
        'iconPin2
        '
        Me.iconPin2.BackColor = System.Drawing.Color.Transparent
        Me.iconPin2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.iconPin2.BorderGradientColor = System.Drawing.Color.Empty
        Me.iconPin2.BorderRadius = 8
        Me.iconPin2.BorderThickness = 0
        Me.iconPin2.Controls.Add(Me.lblIcPin2)
        Me.iconPin2.FillColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.iconPin2.FillGradientColor = System.Drawing.Color.Empty
        Me.iconPin2.HoverBorderColor = System.Drawing.Color.Empty
        Me.iconPin2.HoverFillColor = System.Drawing.Color.Empty
        Me.iconPin2.Location = New System.Drawing.Point(14, 12)
        Me.iconPin2.Name = "iconPin2"
        Me.iconPin2.Padding = New System.Windows.Forms.Padding(6)
        Me.iconPin2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.iconPin2.Size = New System.Drawing.Size(28, 28)
        Me.iconPin2.TabIndex = 0
        '
        'lblIcPin2
        '
        Me.lblIcPin2.AnimationColor = System.Drawing.Color.Empty
        Me.lblIcPin2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblIcPin2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblIcPin2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblIcPin2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblIcPin2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblIcPin2.ForeColor = System.Drawing.Color.White
        Me.lblIcPin2.GlowColor = System.Drawing.Color.Empty
        Me.lblIcPin2.HighlightColor = System.Drawing.Color.Empty
        Me.lblIcPin2.LineColor = System.Drawing.Color.Empty
        Me.lblIcPin2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblIcPin2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblIcPin2.Location = New System.Drawing.Point(0, 0)
        Me.lblIcPin2.Name = "lblIcPin2"
        Me.lblIcPin2.OutlineColor = System.Drawing.Color.Empty
        Me.lblIcPin2.ShadowColor = System.Drawing.Color.Empty
        Me.lblIcPin2.Size = New System.Drawing.Size(28, 28)
        Me.lblIcPin2.TabIndex = 0
        Me.lblIcPin2.Text = "M"
        Me.lblIcPin2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblIcPin2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblIcPin2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblIcPin2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblIcPin2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblIcPin2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblNamePin2
        '
        Me.lblNamePin2.AnimationColor = System.Drawing.Color.Empty
        Me.lblNamePin2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblNamePin2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblNamePin2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblNamePin2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblNamePin2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblNamePin2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblNamePin2.GlowColor = System.Drawing.Color.Empty
        Me.lblNamePin2.HighlightColor = System.Drawing.Color.Empty
        Me.lblNamePin2.LineColor = System.Drawing.Color.Empty
        Me.lblNamePin2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblNamePin2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblNamePin2.Location = New System.Drawing.Point(54, 16)
        Me.lblNamePin2.Name = "lblNamePin2"
        Me.lblNamePin2.OutlineColor = System.Drawing.Color.Empty
        Me.lblNamePin2.ShadowColor = System.Drawing.Color.Empty
        Me.lblNamePin2.Size = New System.Drawing.Size(140, 20)
        Me.lblNamePin2.TabIndex = 1
        Me.lblNamePin2.Text = "Mobile App"
        Me.lblNamePin2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblNamePin2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblNamePin2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblNamePin2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblNamePin2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'badgePin2
        '
        Me.badgePin2.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.badgePin2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.badgePin2.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.badgePin2.ForeColor = System.Drawing.Color.White
        Me.badgePin2.Location = New System.Drawing.Point(206, 16)
        Me.badgePin2.Name = "badgePin2"
        Me.badgePin2.RingColor = System.Drawing.Color.White
        Me.badgePin2.Size = New System.Drawing.Size(18, 18)
        Me.badgePin2.TabIndex = 2
        Me.badgePin2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.badgePin2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.badgePin2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.badgePin2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.badgePin2.Value = 3
        Me.badgePin2.Visible = False
        '
        'rowProj1
        '
        Me.rowProj1.BackColor = System.Drawing.Color.Transparent
        Me.rowProj1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rowProj1.BorderGradientColor = System.Drawing.Color.Empty
        Me.rowProj1.BorderThickness = 0
        Me.rowProj1.Controls.Add(Me.iconProj1)
        Me.rowProj1.Controls.Add(Me.lblNameProj1)
        Me.rowProj1.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.rowProj1.FillGradientColor = System.Drawing.Color.Empty
        Me.rowProj1.HoverBorderColor = System.Drawing.Color.Empty
        Me.rowProj1.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rowProj1.Location = New System.Drawing.Point(12, 238)
        Me.rowProj1.Name = "rowProj1"
        Me.rowProj1.Padding = New System.Windows.Forms.Padding(6)
        Me.rowProj1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rowProj1.Size = New System.Drawing.Size(236, 52)
        Me.rowProj1.TabIndex = 2
        '
        'iconProj1
        '
        Me.iconProj1.BackColor = System.Drawing.Color.Transparent
        Me.iconProj1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.iconProj1.BorderGradientColor = System.Drawing.Color.Empty
        Me.iconProj1.BorderRadius = 8
        Me.iconProj1.BorderThickness = 0
        Me.iconProj1.Controls.Add(Me.lblIcProj1)
        Me.iconProj1.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.iconProj1.FillGradientColor = System.Drawing.Color.Empty
        Me.iconProj1.HoverBorderColor = System.Drawing.Color.Empty
        Me.iconProj1.HoverFillColor = System.Drawing.Color.Empty
        Me.iconProj1.Location = New System.Drawing.Point(14, 12)
        Me.iconProj1.Name = "iconProj1"
        Me.iconProj1.Padding = New System.Windows.Forms.Padding(6)
        Me.iconProj1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.iconProj1.Size = New System.Drawing.Size(28, 28)
        Me.iconProj1.TabIndex = 0
        '
        'lblIcProj1
        '
        Me.lblIcProj1.AnimationColor = System.Drawing.Color.Empty
        Me.lblIcProj1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblIcProj1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblIcProj1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblIcProj1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblIcProj1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblIcProj1.ForeColor = System.Drawing.Color.White
        Me.lblIcProj1.GlowColor = System.Drawing.Color.Empty
        Me.lblIcProj1.HighlightColor = System.Drawing.Color.Empty
        Me.lblIcProj1.LineColor = System.Drawing.Color.Empty
        Me.lblIcProj1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblIcProj1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblIcProj1.Location = New System.Drawing.Point(0, 0)
        Me.lblIcProj1.Name = "lblIcProj1"
        Me.lblIcProj1.OutlineColor = System.Drawing.Color.Empty
        Me.lblIcProj1.ShadowColor = System.Drawing.Color.Empty
        Me.lblIcProj1.Size = New System.Drawing.Size(28, 28)
        Me.lblIcProj1.TabIndex = 0
        Me.lblIcProj1.Text = "M"
        Me.lblIcProj1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblIcProj1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblIcProj1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblIcProj1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblIcProj1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblIcProj1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblNameProj1
        '
        Me.lblNameProj1.AnimationColor = System.Drawing.Color.Empty
        Me.lblNameProj1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblNameProj1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblNameProj1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblNameProj1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblNameProj1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblNameProj1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblNameProj1.GlowColor = System.Drawing.Color.Empty
        Me.lblNameProj1.HighlightColor = System.Drawing.Color.Empty
        Me.lblNameProj1.LineColor = System.Drawing.Color.Empty
        Me.lblNameProj1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblNameProj1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblNameProj1.Location = New System.Drawing.Point(54, 16)
        Me.lblNameProj1.Name = "lblNameProj1"
        Me.lblNameProj1.OutlineColor = System.Drawing.Color.Empty
        Me.lblNameProj1.ShadowColor = System.Drawing.Color.Empty
        Me.lblNameProj1.Size = New System.Drawing.Size(140, 20)
        Me.lblNameProj1.TabIndex = 1
        Me.lblNameProj1.Text = "Marketing Site"
        Me.lblNameProj1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblNameProj1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblNameProj1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblNameProj1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblNameProj1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rowProj2
        '
        Me.rowProj2.BackColor = System.Drawing.Color.Transparent
        Me.rowProj2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rowProj2.BorderGradientColor = System.Drawing.Color.Empty
        Me.rowProj2.BorderThickness = 0
        Me.rowProj2.Controls.Add(Me.iconProj2)
        Me.rowProj2.Controls.Add(Me.lblNameProj2)
        Me.rowProj2.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.rowProj2.FillGradientColor = System.Drawing.Color.Empty
        Me.rowProj2.HoverBorderColor = System.Drawing.Color.Empty
        Me.rowProj2.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rowProj2.Location = New System.Drawing.Point(12, 296)
        Me.rowProj2.Name = "rowProj2"
        Me.rowProj2.Padding = New System.Windows.Forms.Padding(6)
        Me.rowProj2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rowProj2.Size = New System.Drawing.Size(236, 52)
        Me.rowProj2.TabIndex = 3
        '
        'iconProj2
        '
        Me.iconProj2.BackColor = System.Drawing.Color.Transparent
        Me.iconProj2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.iconProj2.BorderGradientColor = System.Drawing.Color.Empty
        Me.iconProj2.BorderRadius = 8
        Me.iconProj2.BorderThickness = 0
        Me.iconProj2.Controls.Add(Me.lblIcProj2)
        Me.iconProj2.FillColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.iconProj2.FillGradientColor = System.Drawing.Color.Empty
        Me.iconProj2.HoverBorderColor = System.Drawing.Color.Empty
        Me.iconProj2.HoverFillColor = System.Drawing.Color.Empty
        Me.iconProj2.Location = New System.Drawing.Point(14, 12)
        Me.iconProj2.Name = "iconProj2"
        Me.iconProj2.Padding = New System.Windows.Forms.Padding(6)
        Me.iconProj2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.iconProj2.Size = New System.Drawing.Size(28, 28)
        Me.iconProj2.TabIndex = 0
        '
        'lblIcProj2
        '
        Me.lblIcProj2.AnimationColor = System.Drawing.Color.Empty
        Me.lblIcProj2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblIcProj2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblIcProj2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblIcProj2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblIcProj2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblIcProj2.ForeColor = System.Drawing.Color.White
        Me.lblIcProj2.GlowColor = System.Drawing.Color.Empty
        Me.lblIcProj2.HighlightColor = System.Drawing.Color.Empty
        Me.lblIcProj2.LineColor = System.Drawing.Color.Empty
        Me.lblIcProj2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblIcProj2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblIcProj2.Location = New System.Drawing.Point(0, 0)
        Me.lblIcProj2.Name = "lblIcProj2"
        Me.lblIcProj2.OutlineColor = System.Drawing.Color.Empty
        Me.lblIcProj2.ShadowColor = System.Drawing.Color.Empty
        Me.lblIcProj2.Size = New System.Drawing.Size(28, 28)
        Me.lblIcProj2.TabIndex = 0
        Me.lblIcProj2.Text = "D"
        Me.lblIcProj2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblIcProj2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblIcProj2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblIcProj2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblIcProj2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblIcProj2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblNameProj2
        '
        Me.lblNameProj2.AnimationColor = System.Drawing.Color.Empty
        Me.lblNameProj2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblNameProj2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblNameProj2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblNameProj2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblNameProj2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblNameProj2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblNameProj2.GlowColor = System.Drawing.Color.Empty
        Me.lblNameProj2.HighlightColor = System.Drawing.Color.Empty
        Me.lblNameProj2.LineColor = System.Drawing.Color.Empty
        Me.lblNameProj2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblNameProj2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblNameProj2.Location = New System.Drawing.Point(54, 16)
        Me.lblNameProj2.Name = "lblNameProj2"
        Me.lblNameProj2.OutlineColor = System.Drawing.Color.Empty
        Me.lblNameProj2.ShadowColor = System.Drawing.Color.Empty
        Me.lblNameProj2.Size = New System.Drawing.Size(140, 20)
        Me.lblNameProj2.TabIndex = 1
        Me.lblNameProj2.Text = "Design System"
        Me.lblNameProj2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblNameProj2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblNameProj2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblNameProj2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblNameProj2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rowProj3
        '
        Me.rowProj3.BackColor = System.Drawing.Color.Transparent
        Me.rowProj3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rowProj3.BorderGradientColor = System.Drawing.Color.Empty
        Me.rowProj3.BorderThickness = 0
        Me.rowProj3.Controls.Add(Me.iconProj3)
        Me.rowProj3.Controls.Add(Me.lblNameProj3)
        Me.rowProj3.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.rowProj3.FillGradientColor = System.Drawing.Color.Empty
        Me.rowProj3.HoverBorderColor = System.Drawing.Color.Empty
        Me.rowProj3.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rowProj3.Location = New System.Drawing.Point(12, 354)
        Me.rowProj3.Name = "rowProj3"
        Me.rowProj3.Padding = New System.Windows.Forms.Padding(6)
        Me.rowProj3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rowProj3.Size = New System.Drawing.Size(236, 52)
        Me.rowProj3.TabIndex = 4
        '
        'iconProj3
        '
        Me.iconProj3.BackColor = System.Drawing.Color.Transparent
        Me.iconProj3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.iconProj3.BorderGradientColor = System.Drawing.Color.Empty
        Me.iconProj3.BorderRadius = 8
        Me.iconProj3.BorderThickness = 0
        Me.iconProj3.Controls.Add(Me.lblIcProj3)
        Me.iconProj3.FillColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.iconProj3.FillGradientColor = System.Drawing.Color.Empty
        Me.iconProj3.HoverBorderColor = System.Drawing.Color.Empty
        Me.iconProj3.HoverFillColor = System.Drawing.Color.Empty
        Me.iconProj3.Location = New System.Drawing.Point(14, 12)
        Me.iconProj3.Name = "iconProj3"
        Me.iconProj3.Padding = New System.Windows.Forms.Padding(6)
        Me.iconProj3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.iconProj3.Size = New System.Drawing.Size(28, 28)
        Me.iconProj3.TabIndex = 0
        '
        'lblIcProj3
        '
        Me.lblIcProj3.AnimationColor = System.Drawing.Color.Empty
        Me.lblIcProj3.BackGradientColor = System.Drawing.Color.Empty
        Me.lblIcProj3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblIcProj3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblIcProj3.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblIcProj3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblIcProj3.ForeColor = System.Drawing.Color.White
        Me.lblIcProj3.GlowColor = System.Drawing.Color.Empty
        Me.lblIcProj3.HighlightColor = System.Drawing.Color.Empty
        Me.lblIcProj3.LineColor = System.Drawing.Color.Empty
        Me.lblIcProj3.LineGradientColor = System.Drawing.Color.Empty
        Me.lblIcProj3.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblIcProj3.Location = New System.Drawing.Point(0, 0)
        Me.lblIcProj3.Name = "lblIcProj3"
        Me.lblIcProj3.OutlineColor = System.Drawing.Color.Empty
        Me.lblIcProj3.ShadowColor = System.Drawing.Color.Empty
        Me.lblIcProj3.Size = New System.Drawing.Size(28, 28)
        Me.lblIcProj3.TabIndex = 0
        Me.lblIcProj3.Text = "Q"
        Me.lblIcProj3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblIcProj3.TextGradientColor = System.Drawing.Color.Empty
        Me.lblIcProj3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblIcProj3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblIcProj3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblIcProj3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblNameProj3
        '
        Me.lblNameProj3.AnimationColor = System.Drawing.Color.Empty
        Me.lblNameProj3.BackGradientColor = System.Drawing.Color.Empty
        Me.lblNameProj3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblNameProj3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblNameProj3.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblNameProj3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblNameProj3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblNameProj3.GlowColor = System.Drawing.Color.Empty
        Me.lblNameProj3.HighlightColor = System.Drawing.Color.Empty
        Me.lblNameProj3.LineColor = System.Drawing.Color.Empty
        Me.lblNameProj3.LineGradientColor = System.Drawing.Color.Empty
        Me.lblNameProj3.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblNameProj3.Location = New System.Drawing.Point(54, 16)
        Me.lblNameProj3.Name = "lblNameProj3"
        Me.lblNameProj3.OutlineColor = System.Drawing.Color.Empty
        Me.lblNameProj3.ShadowColor = System.Drawing.Color.Empty
        Me.lblNameProj3.Size = New System.Drawing.Size(140, 20)
        Me.lblNameProj3.TabIndex = 1
        Me.lblNameProj3.Text = "Q3 Roadmap"
        Me.lblNameProj3.TextGradientColor = System.Drawing.Color.Empty
        Me.lblNameProj3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblNameProj3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblNameProj3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblNameProj3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rowDm1
        '
        Me.rowDm1.BackColor = System.Drawing.Color.Transparent
        Me.rowDm1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rowDm1.BorderGradientColor = System.Drawing.Color.Empty
        Me.rowDm1.BorderThickness = 0
        Me.rowDm1.Controls.Add(Me.avDm1)
        Me.rowDm1.Controls.Add(Me.lblNameDm1)
        Me.rowDm1.Controls.Add(Me.badgeDm1)
        Me.rowDm1.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.rowDm1.FillGradientColor = System.Drawing.Color.Empty
        Me.rowDm1.HoverBorderColor = System.Drawing.Color.Empty
        Me.rowDm1.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rowDm1.Location = New System.Drawing.Point(12, 456)
        Me.rowDm1.Name = "rowDm1"
        Me.rowDm1.Padding = New System.Windows.Forms.Padding(6)
        Me.rowDm1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rowDm1.Size = New System.Drawing.Size(236, 48)
        Me.rowDm1.TabIndex = 5
        '
        'avDm1
        '
        Me.avDm1.BackColor = System.Drawing.Color.Transparent
        Me.avDm1.BadgeBorderColor = System.Drawing.Color.White
        Me.avDm1.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avDm1.BadgeTextColor = System.Drawing.Color.White
        Me.avDm1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avDm1.BorderRadius = 9999
        Me.avDm1.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avDm1.CheckedRingColor = System.Drawing.Color.Empty
        Me.avDm1.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avDm1.Circular = True
        Me.avDm1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avDm1.ClipImage = True
        Me.avDm1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avDm1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avDm1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avDm1.FillColor = System.Drawing.Color.Transparent
        Me.avDm1.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.avDm1.ForeColor = System.Drawing.Color.White
        Me.avDm1.HoverColor = System.Drawing.Color.Transparent
        Me.avDm1.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avDm1.HoverRingColor = System.Drawing.Color.Empty
        Me.avDm1.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avDm1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avDm1.ImagePadding = 0
        Me.avDm1.Location = New System.Drawing.Point(12, 10)
        Me.avDm1.Name = "avDm1"
        Me.avDm1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avDm1.PressedColor = System.Drawing.Color.Transparent
        Me.avDm1.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avDm1.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avDm1.RingColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.avDm1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.avDm1.RingThickness = 2
        Me.avDm1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avDm1.Size = New System.Drawing.Size(28, 28)
        Me.avDm1.TabIndex = 0
        Me.avDm1.Text = "M"
        Me.avDm1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avDm1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avDm1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avDm1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblNameDm1
        '
        Me.lblNameDm1.AnimationColor = System.Drawing.Color.Empty
        Me.lblNameDm1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblNameDm1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblNameDm1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblNameDm1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblNameDm1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblNameDm1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblNameDm1.GlowColor = System.Drawing.Color.Empty
        Me.lblNameDm1.HighlightColor = System.Drawing.Color.Empty
        Me.lblNameDm1.LineColor = System.Drawing.Color.Empty
        Me.lblNameDm1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblNameDm1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblNameDm1.Location = New System.Drawing.Point(52, 14)
        Me.lblNameDm1.Name = "lblNameDm1"
        Me.lblNameDm1.OutlineColor = System.Drawing.Color.Empty
        Me.lblNameDm1.ShadowColor = System.Drawing.Color.Empty
        Me.lblNameDm1.Size = New System.Drawing.Size(140, 20)
        Me.lblNameDm1.TabIndex = 1
        Me.lblNameDm1.Text = "Maya R."
        Me.lblNameDm1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblNameDm1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblNameDm1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblNameDm1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblNameDm1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'badgeDm1
        '
        Me.badgeDm1.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.badgeDm1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.badgeDm1.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.badgeDm1.ForeColor = System.Drawing.Color.White
        Me.badgeDm1.Location = New System.Drawing.Point(206, 14)
        Me.badgeDm1.Name = "badgeDm1"
        Me.badgeDm1.RingColor = System.Drawing.Color.White
        Me.badgeDm1.Size = New System.Drawing.Size(18, 18)
        Me.badgeDm1.TabIndex = 2
        Me.badgeDm1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.badgeDm1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.badgeDm1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.badgeDm1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.badgeDm1.Value = 1
        Me.badgeDm1.Visible = False
        '
        'rowDm2
        '
        Me.rowDm2.BackColor = System.Drawing.Color.Transparent
        Me.rowDm2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rowDm2.BorderGradientColor = System.Drawing.Color.Empty
        Me.rowDm2.BorderThickness = 0
        Me.rowDm2.Controls.Add(Me.avDm2)
        Me.rowDm2.Controls.Add(Me.lblNameDm2)
        Me.rowDm2.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.rowDm2.FillGradientColor = System.Drawing.Color.Empty
        Me.rowDm2.HoverBorderColor = System.Drawing.Color.Empty
        Me.rowDm2.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rowDm2.Location = New System.Drawing.Point(12, 510)
        Me.rowDm2.Name = "rowDm2"
        Me.rowDm2.Padding = New System.Windows.Forms.Padding(6)
        Me.rowDm2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rowDm2.Size = New System.Drawing.Size(236, 48)
        Me.rowDm2.TabIndex = 6
        '
        'avDm2
        '
        Me.avDm2.BackColor = System.Drawing.Color.Transparent
        Me.avDm2.BadgeBorderColor = System.Drawing.Color.White
        Me.avDm2.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avDm2.BadgeTextColor = System.Drawing.Color.White
        Me.avDm2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avDm2.BorderRadius = 9999
        Me.avDm2.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avDm2.CheckedRingColor = System.Drawing.Color.Empty
        Me.avDm2.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avDm2.Circular = True
        Me.avDm2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avDm2.ClipImage = True
        Me.avDm2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avDm2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avDm2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avDm2.FillColor = System.Drawing.Color.Transparent
        Me.avDm2.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.avDm2.ForeColor = System.Drawing.Color.White
        Me.avDm2.HoverColor = System.Drawing.Color.Transparent
        Me.avDm2.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avDm2.HoverRingColor = System.Drawing.Color.Empty
        Me.avDm2.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avDm2.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avDm2.ImagePadding = 0
        Me.avDm2.Location = New System.Drawing.Point(12, 10)
        Me.avDm2.Name = "avDm2"
        Me.avDm2.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avDm2.PressedColor = System.Drawing.Color.Transparent
        Me.avDm2.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avDm2.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avDm2.RingColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.avDm2.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.avDm2.RingThickness = 2
        Me.avDm2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avDm2.Size = New System.Drawing.Size(28, 28)
        Me.avDm2.TabIndex = 0
        Me.avDm2.Text = "O"
        Me.avDm2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avDm2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avDm2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avDm2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblNameDm2
        '
        Me.lblNameDm2.AnimationColor = System.Drawing.Color.Empty
        Me.lblNameDm2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblNameDm2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblNameDm2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblNameDm2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblNameDm2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblNameDm2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblNameDm2.GlowColor = System.Drawing.Color.Empty
        Me.lblNameDm2.HighlightColor = System.Drawing.Color.Empty
        Me.lblNameDm2.LineColor = System.Drawing.Color.Empty
        Me.lblNameDm2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblNameDm2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblNameDm2.Location = New System.Drawing.Point(52, 14)
        Me.lblNameDm2.Name = "lblNameDm2"
        Me.lblNameDm2.OutlineColor = System.Drawing.Color.Empty
        Me.lblNameDm2.ShadowColor = System.Drawing.Color.Empty
        Me.lblNameDm2.Size = New System.Drawing.Size(140, 20)
        Me.lblNameDm2.TabIndex = 1
        Me.lblNameDm2.Text = "Omar K."
        Me.lblNameDm2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblNameDm2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblNameDm2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblNameDm2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblNameDm2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rowDm3
        '
        Me.rowDm3.BackColor = System.Drawing.Color.Transparent
        Me.rowDm3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.rowDm3.BorderGradientColor = System.Drawing.Color.Empty
        Me.rowDm3.BorderThickness = 0
        Me.rowDm3.Controls.Add(Me.avDm3)
        Me.rowDm3.Controls.Add(Me.lblNameDm3)
        Me.rowDm3.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.rowDm3.FillGradientColor = System.Drawing.Color.Empty
        Me.rowDm3.HoverBorderColor = System.Drawing.Color.Empty
        Me.rowDm3.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rowDm3.Location = New System.Drawing.Point(12, 564)
        Me.rowDm3.Name = "rowDm3"
        Me.rowDm3.Padding = New System.Windows.Forms.Padding(6)
        Me.rowDm3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rowDm3.Size = New System.Drawing.Size(236, 48)
        Me.rowDm3.TabIndex = 7
        '
        'avDm3
        '
        Me.avDm3.BackColor = System.Drawing.Color.Transparent
        Me.avDm3.BadgeBorderColor = System.Drawing.Color.White
        Me.avDm3.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avDm3.BadgeTextColor = System.Drawing.Color.White
        Me.avDm3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avDm3.BorderRadius = 9999
        Me.avDm3.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avDm3.CheckedRingColor = System.Drawing.Color.Empty
        Me.avDm3.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avDm3.Circular = True
        Me.avDm3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avDm3.ClipImage = True
        Me.avDm3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avDm3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avDm3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avDm3.FillColor = System.Drawing.Color.Transparent
        Me.avDm3.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.avDm3.ForeColor = System.Drawing.Color.White
        Me.avDm3.HoverColor = System.Drawing.Color.Transparent
        Me.avDm3.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avDm3.HoverRingColor = System.Drawing.Color.Empty
        Me.avDm3.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avDm3.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avDm3.ImagePadding = 0
        Me.avDm3.Location = New System.Drawing.Point(12, 10)
        Me.avDm3.Name = "avDm3"
        Me.avDm3.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avDm3.PressedColor = System.Drawing.Color.Transparent
        Me.avDm3.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avDm3.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avDm3.RingColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.avDm3.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.avDm3.RingThickness = 2
        Me.avDm3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avDm3.Size = New System.Drawing.Size(28, 28)
        Me.avDm3.TabIndex = 0
        Me.avDm3.Text = "N"
        Me.avDm3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avDm3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avDm3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avDm3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblNameDm3
        '
        Me.lblNameDm3.AnimationColor = System.Drawing.Color.Empty
        Me.lblNameDm3.BackGradientColor = System.Drawing.Color.Empty
        Me.lblNameDm3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblNameDm3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblNameDm3.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblNameDm3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblNameDm3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblNameDm3.GlowColor = System.Drawing.Color.Empty
        Me.lblNameDm3.HighlightColor = System.Drawing.Color.Empty
        Me.lblNameDm3.LineColor = System.Drawing.Color.Empty
        Me.lblNameDm3.LineGradientColor = System.Drawing.Color.Empty
        Me.lblNameDm3.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblNameDm3.Location = New System.Drawing.Point(52, 14)
        Me.lblNameDm3.Name = "lblNameDm3"
        Me.lblNameDm3.OutlineColor = System.Drawing.Color.Empty
        Me.lblNameDm3.ShadowColor = System.Drawing.Color.Empty
        Me.lblNameDm3.Size = New System.Drawing.Size(140, 20)
        Me.lblNameDm3.TabIndex = 1
        Me.lblNameDm3.Text = "Nadia S."
        Me.lblNameDm3.TextGradientColor = System.Drawing.Color.Empty
        Me.lblNameDm3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblNameDm3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblNameDm3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblNameDm3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblWorkspace
        '
        Me.lblWorkspace.AnimationColor = System.Drawing.Color.Empty
        Me.lblWorkspace.BackGradientColor = System.Drawing.Color.Empty
        Me.lblWorkspace.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblWorkspace.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblWorkspace.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblWorkspace.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Bold)
        Me.lblWorkspace.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblWorkspace.GlowColor = System.Drawing.Color.Empty
        Me.lblWorkspace.HighlightColor = System.Drawing.Color.Empty
        Me.lblWorkspace.LineColor = System.Drawing.Color.Empty
        Me.lblWorkspace.LineGradientColor = System.Drawing.Color.Empty
        Me.lblWorkspace.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblWorkspace.Location = New System.Drawing.Point(16, 14)
        Me.lblWorkspace.Name = "lblWorkspace"
        Me.lblWorkspace.OutlineColor = System.Drawing.Color.Empty
        Me.lblWorkspace.ShadowColor = System.Drawing.Color.Empty
        Me.lblWorkspace.Size = New System.Drawing.Size(170, 24)
        Me.lblWorkspace.TabIndex = 8
        Me.lblWorkspace.Text = "Flow Space"
        Me.lblWorkspace.TextGradientColor = System.Drawing.Color.Empty
        Me.lblWorkspace.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblWorkspace.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblWorkspace.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblWorkspace.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnAddProj
        '
        Me.btnAddProj.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnAddProj.ColorHover = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.btnAddProj.ColorNone = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.btnAddProj.CornerRadius = 15
        Me.btnAddProj.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnAddProj.FillHoverColor = System.Drawing.Color.Empty
        Me.btnAddProj.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnAddProj.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnAddProj.HoverEffect = monstermcGuiDll.MHoverEffectStyle.CenterFill
        Me.btnAddProj.Location = New System.Drawing.Point(214, 12)
        Me.btnAddProj.Name = "btnAddProj"
        Me.btnAddProj.Size = New System.Drawing.Size(30, 30)
        Me.btnAddProj.TabIndex = 9
        Me.btnAddProj.Text = "+"
        Me.btnAddProj.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        Me.btnAddProj.TextHoverColor = System.Drawing.Color.Empty
        Me.btnAddProj.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnAddProj.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnAddProj.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnAddProj.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepSidebar1
        '
        Me.sepSidebar1.BackColor = System.Drawing.Color.Transparent
        Me.sepSidebar1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepSidebar1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepSidebar1.HoverColor = System.Drawing.Color.Empty
        Me.sepSidebar1.LineColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.sepSidebar1.Location = New System.Drawing.Point(0, 52)
        Me.sepSidebar1.Name = "sepSidebar1"
        Me.sepSidebar1.OrnamentColor = System.Drawing.Color.Empty
        Me.sepSidebar1.Size = New System.Drawing.Size(260, 8)
        Me.sepSidebar1.TabIndex = 10
        Me.sepSidebar1.TabStop = False
        Me.sepSidebar1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepSidebar1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepSidebar1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepSidebar1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPinnedHdr
        '
        Me.lblPinnedHdr.AnimationColor = System.Drawing.Color.Empty
        Me.lblPinnedHdr.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPinnedHdr.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPinnedHdr.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPinnedHdr.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPinnedHdr.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.lblPinnedHdr.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblPinnedHdr.GlowColor = System.Drawing.Color.Empty
        Me.lblPinnedHdr.HighlightColor = System.Drawing.Color.Empty
        Me.lblPinnedHdr.LineColor = System.Drawing.Color.Empty
        Me.lblPinnedHdr.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPinnedHdr.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPinnedHdr.Location = New System.Drawing.Point(16, 64)
        Me.lblPinnedHdr.Name = "lblPinnedHdr"
        Me.lblPinnedHdr.OutlineColor = System.Drawing.Color.Empty
        Me.lblPinnedHdr.ShadowColor = System.Drawing.Color.Empty
        Me.lblPinnedHdr.Size = New System.Drawing.Size(200, 18)
        Me.lblPinnedHdr.TabIndex = 11
        Me.lblPinnedHdr.Text = "PINNED"
        Me.lblPinnedHdr.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPinnedHdr.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPinnedHdr.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPinnedHdr.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPinnedHdr.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblProjHdr
        '
        Me.lblProjHdr.AnimationColor = System.Drawing.Color.Empty
        Me.lblProjHdr.BackGradientColor = System.Drawing.Color.Empty
        Me.lblProjHdr.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblProjHdr.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblProjHdr.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblProjHdr.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.lblProjHdr.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblProjHdr.GlowColor = System.Drawing.Color.Empty
        Me.lblProjHdr.HighlightColor = System.Drawing.Color.Empty
        Me.lblProjHdr.LineColor = System.Drawing.Color.Empty
        Me.lblProjHdr.LineGradientColor = System.Drawing.Color.Empty
        Me.lblProjHdr.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblProjHdr.Location = New System.Drawing.Point(16, 214)
        Me.lblProjHdr.Name = "lblProjHdr"
        Me.lblProjHdr.OutlineColor = System.Drawing.Color.Empty
        Me.lblProjHdr.ShadowColor = System.Drawing.Color.Empty
        Me.lblProjHdr.Size = New System.Drawing.Size(200, 18)
        Me.lblProjHdr.TabIndex = 12
        Me.lblProjHdr.Text = "PROJECTS"
        Me.lblProjHdr.TextGradientColor = System.Drawing.Color.Empty
        Me.lblProjHdr.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblProjHdr.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblProjHdr.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblProjHdr.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepSidebar2
        '
        Me.sepSidebar2.BackColor = System.Drawing.Color.Transparent
        Me.sepSidebar2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepSidebar2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepSidebar2.HoverColor = System.Drawing.Color.Empty
        Me.sepSidebar2.LineColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.sepSidebar2.Location = New System.Drawing.Point(16, 418)
        Me.sepSidebar2.Name = "sepSidebar2"
        Me.sepSidebar2.OrnamentColor = System.Drawing.Color.Empty
        Me.sepSidebar2.Size = New System.Drawing.Size(228, 2)
        Me.sepSidebar2.TabIndex = 13
        Me.sepSidebar2.TabStop = False
        Me.sepSidebar2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepSidebar2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepSidebar2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepSidebar2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblDmHdr
        '
        Me.lblDmHdr.AnimationColor = System.Drawing.Color.Empty
        Me.lblDmHdr.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDmHdr.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDmHdr.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDmHdr.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDmHdr.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.lblDmHdr.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblDmHdr.GlowColor = System.Drawing.Color.Empty
        Me.lblDmHdr.HighlightColor = System.Drawing.Color.Empty
        Me.lblDmHdr.LineColor = System.Drawing.Color.Empty
        Me.lblDmHdr.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDmHdr.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDmHdr.Location = New System.Drawing.Point(16, 432)
        Me.lblDmHdr.Name = "lblDmHdr"
        Me.lblDmHdr.OutlineColor = System.Drawing.Color.Empty
        Me.lblDmHdr.ShadowColor = System.Drawing.Color.Empty
        Me.lblDmHdr.Size = New System.Drawing.Size(200, 18)
        Me.lblDmHdr.TabIndex = 14
        Me.lblDmHdr.Text = "DIRECT MESSAGES"
        Me.lblDmHdr.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDmHdr.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDmHdr.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDmHdr.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDmHdr.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'mainArea
        '
        Me.mainArea.AccentColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.mainArea.BackColor = System.Drawing.Color.Transparent
        Me.mainArea.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.mainArea.BorderRadius = 0
        Me.mainArea.BorderThickness = 0
        Me.mainArea.Controls.Add(Me.lblProjectTitle)
        Me.mainArea.Controls.Add(Me.lblProjectMeta)
        Me.mainArea.Controls.Add(Me.avStack1)
        Me.mainArea.Controls.Add(Me.avStack2)
        Me.mainArea.Controls.Add(Me.avStack3)
        Me.mainArea.Controls.Add(Me.btnJoin)
        Me.mainArea.Controls.Add(Me.lblMembers)
        Me.mainArea.Controls.Add(Me.btnBellMain)
        Me.mainArea.Controls.Add(Me.badgeBellMain)
        Me.mainArea.Controls.Add(Me.btnShare)
        Me.mainArea.Controls.Add(Me.btnPanelToggle)
        Me.mainArea.Controls.Add(Me.sepMainHeader)
        Me.mainArea.Controls.Add(Me.tabList)
        Me.mainArea.Controls.Add(Me.tabBoard)
        Me.mainArea.Controls.Add(Me.tabGantt)
        Me.mainArea.Controls.Add(Me.tabCalendar)
        Me.mainArea.Controls.Add(Me.tabDoc)
        Me.mainArea.Controls.Add(Me.chipStatus)
        Me.mainArea.Controls.Add(Me.chipAssignee)
        Me.mainArea.Controls.Add(Me.chipType)
        Me.mainArea.Controls.Add(Me.chipPriority)
        Me.mainArea.Controls.Add(Me.task1)
        Me.mainArea.Controls.Add(Me.task2)
        Me.mainArea.Controls.Add(Me.task3)
        Me.mainArea.Controls.Add(Me.task4)
        Me.mainArea.Controls.Add(Me.task5)
        Me.mainArea.Controls.Add(Me.task6)
        Me.mainArea.FillColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(14, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.mainArea.FillGradientColor = System.Drawing.Color.Empty
        Me.mainArea.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.mainArea.HeaderFont = Nothing
        Me.mainArea.HeaderImage = Nothing
        Me.mainArea.HeaderTextColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.mainArea.Location = New System.Drawing.Point(324, 64)
        Me.mainArea.Name = "mainArea"
        Me.mainArea.Padding = New System.Windows.Forms.Padding(8)
        Me.mainArea.PatternColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.mainArea.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.mainArea.Size = New System.Drawing.Size(816, 836)
        Me.mainArea.TabIndex = 3
        '
        'lblProjectTitle
        '
        Me.lblProjectTitle.AnimationColor = System.Drawing.Color.Empty
        Me.lblProjectTitle.BackGradientColor = System.Drawing.Color.Empty
        Me.lblProjectTitle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblProjectTitle.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblProjectTitle.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblProjectTitle.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.lblProjectTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblProjectTitle.GlowColor = System.Drawing.Color.Empty
        Me.lblProjectTitle.HighlightColor = System.Drawing.Color.Empty
        Me.lblProjectTitle.LineColor = System.Drawing.Color.Empty
        Me.lblProjectTitle.LineGradientColor = System.Drawing.Color.Empty
        Me.lblProjectTitle.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblProjectTitle.Location = New System.Drawing.Point(20, 12)
        Me.lblProjectTitle.Name = "lblProjectTitle"
        Me.lblProjectTitle.OutlineColor = System.Drawing.Color.Empty
        Me.lblProjectTitle.ShadowColor = System.Drawing.Color.Empty
        Me.lblProjectTitle.Size = New System.Drawing.Size(340, 26)
        Me.lblProjectTitle.TabIndex = 0
        Me.lblProjectTitle.Text = "Website Redesign"
        Me.lblProjectTitle.TextGradientColor = System.Drawing.Color.Empty
        Me.lblProjectTitle.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblProjectTitle.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblProjectTitle.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblProjectTitle.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblProjectMeta
        '
        Me.lblProjectMeta.AnimationColor = System.Drawing.Color.Empty
        Me.lblProjectMeta.BackGradientColor = System.Drawing.Color.Empty
        Me.lblProjectMeta.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblProjectMeta.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblProjectMeta.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblProjectMeta.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblProjectMeta.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblProjectMeta.GlowColor = System.Drawing.Color.Empty
        Me.lblProjectMeta.HighlightColor = System.Drawing.Color.Empty
        Me.lblProjectMeta.LineColor = System.Drawing.Color.Empty
        Me.lblProjectMeta.LineGradientColor = System.Drawing.Color.Empty
        Me.lblProjectMeta.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblProjectMeta.Location = New System.Drawing.Point(20, 40)
        Me.lblProjectMeta.Name = "lblProjectMeta"
        Me.lblProjectMeta.OutlineColor = System.Drawing.Color.Empty
        Me.lblProjectMeta.ShadowColor = System.Drawing.Color.Empty
        Me.lblProjectMeta.Size = New System.Drawing.Size(300, 18)
        Me.lblProjectMeta.TabIndex = 1
        Me.lblProjectMeta.Text = "List in Flow Space  ·  Public"
        Me.lblProjectMeta.TextGradientColor = System.Drawing.Color.Empty
        Me.lblProjectMeta.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblProjectMeta.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblProjectMeta.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblProjectMeta.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'avStack1
        '
        Me.avStack1.BackColor = System.Drawing.Color.Transparent
        Me.avStack1.BadgeBorderColor = System.Drawing.Color.White
        Me.avStack1.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avStack1.BadgeTextColor = System.Drawing.Color.White
        Me.avStack1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avStack1.BorderRadius = 9999
        Me.avStack1.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avStack1.CheckedRingColor = System.Drawing.Color.Empty
        Me.avStack1.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avStack1.Circular = True
        Me.avStack1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avStack1.ClipImage = True
        Me.avStack1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avStack1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avStack1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avStack1.FillColor = System.Drawing.Color.Transparent
        Me.avStack1.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.avStack1.ForeColor = System.Drawing.Color.White
        Me.avStack1.HoverColor = System.Drawing.Color.Transparent
        Me.avStack1.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avStack1.HoverRingColor = System.Drawing.Color.Empty
        Me.avStack1.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avStack1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avStack1.ImagePadding = 0
        Me.avStack1.Location = New System.Drawing.Point(372, 17)
        Me.avStack1.Name = "avStack1"
        Me.avStack1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avStack1.PressedColor = System.Drawing.Color.Transparent
        Me.avStack1.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avStack1.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avStack1.RingColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.avStack1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.avStack1.RingThickness = 2
        Me.avStack1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avStack1.Size = New System.Drawing.Size(30, 30)
        Me.avStack1.TabIndex = 2
        Me.avStack1.Text = "A"
        Me.avStack1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avStack1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avStack1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avStack1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'avStack2
        '
        Me.avStack2.BackColor = System.Drawing.Color.Transparent
        Me.avStack2.BadgeBorderColor = System.Drawing.Color.White
        Me.avStack2.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avStack2.BadgeTextColor = System.Drawing.Color.White
        Me.avStack2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avStack2.BorderRadius = 9999
        Me.avStack2.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avStack2.CheckedRingColor = System.Drawing.Color.Empty
        Me.avStack2.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avStack2.Circular = True
        Me.avStack2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avStack2.ClipImage = True
        Me.avStack2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avStack2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avStack2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avStack2.FillColor = System.Drawing.Color.Transparent
        Me.avStack2.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.avStack2.ForeColor = System.Drawing.Color.White
        Me.avStack2.HoverColor = System.Drawing.Color.Transparent
        Me.avStack2.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avStack2.HoverRingColor = System.Drawing.Color.Empty
        Me.avStack2.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avStack2.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avStack2.ImagePadding = 0
        Me.avStack2.Location = New System.Drawing.Point(392, 17)
        Me.avStack2.Name = "avStack2"
        Me.avStack2.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avStack2.PressedColor = System.Drawing.Color.Transparent
        Me.avStack2.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avStack2.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avStack2.RingColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.avStack2.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.avStack2.RingThickness = 2
        Me.avStack2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avStack2.Size = New System.Drawing.Size(30, 30)
        Me.avStack2.TabIndex = 3
        Me.avStack2.Text = "B"
        Me.avStack2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avStack2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avStack2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avStack2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'avStack3
        '
        Me.avStack3.BackColor = System.Drawing.Color.Transparent
        Me.avStack3.BadgeBorderColor = System.Drawing.Color.White
        Me.avStack3.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avStack3.BadgeTextColor = System.Drawing.Color.White
        Me.avStack3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avStack3.BorderRadius = 9999
        Me.avStack3.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avStack3.CheckedRingColor = System.Drawing.Color.Empty
        Me.avStack3.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avStack3.Circular = True
        Me.avStack3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avStack3.ClipImage = True
        Me.avStack3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avStack3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avStack3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avStack3.FillColor = System.Drawing.Color.Transparent
        Me.avStack3.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.avStack3.ForeColor = System.Drawing.Color.White
        Me.avStack3.HoverColor = System.Drawing.Color.Transparent
        Me.avStack3.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avStack3.HoverRingColor = System.Drawing.Color.Empty
        Me.avStack3.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avStack3.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avStack3.ImagePadding = 0
        Me.avStack3.Location = New System.Drawing.Point(412, 17)
        Me.avStack3.Name = "avStack3"
        Me.avStack3.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avStack3.PressedColor = System.Drawing.Color.Transparent
        Me.avStack3.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avStack3.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avStack3.RingColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.avStack3.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.avStack3.RingThickness = 2
        Me.avStack3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avStack3.Size = New System.Drawing.Size(30, 30)
        Me.avStack3.TabIndex = 4
        Me.avStack3.Text = "C"
        Me.avStack3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avStack3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avStack3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avStack3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnJoin
        '
        Me.btnJoin.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnJoin.ColorHover = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.btnJoin.ColorNone = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.btnJoin.CornerRadius = 10
        Me.btnJoin.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnJoin.FillHoverColor = System.Drawing.Color.Empty
        Me.btnJoin.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnJoin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnJoin.HoverEffect = monstermcGuiDll.MHoverEffectStyle.CenterFill
        Me.btnJoin.Location = New System.Drawing.Point(452, 16)
        Me.btnJoin.Name = "btnJoin"
        Me.btnJoin.Size = New System.Drawing.Size(70, 34)
        Me.btnJoin.TabIndex = 5
        Me.btnJoin.Text = "Join"
        Me.btnJoin.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        Me.btnJoin.TextHoverColor = System.Drawing.Color.Empty
        Me.btnJoin.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnJoin.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnJoin.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnJoin.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblMembers
        '
        Me.lblMembers.AnimationColor = System.Drawing.Color.Empty
        Me.lblMembers.BackGradientColor = System.Drawing.Color.Empty
        Me.lblMembers.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblMembers.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblMembers.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblMembers.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblMembers.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblMembers.GlowColor = System.Drawing.Color.Empty
        Me.lblMembers.HighlightColor = System.Drawing.Color.Empty
        Me.lblMembers.LineColor = System.Drawing.Color.Empty
        Me.lblMembers.LineGradientColor = System.Drawing.Color.Empty
        Me.lblMembers.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblMembers.Location = New System.Drawing.Point(538, 16)
        Me.lblMembers.Name = "lblMembers"
        Me.lblMembers.OutlineColor = System.Drawing.Color.Empty
        Me.lblMembers.ShadowColor = System.Drawing.Color.Empty
        Me.lblMembers.Size = New System.Drawing.Size(60, 34)
        Me.lblMembers.TabIndex = 6
        Me.lblMembers.Text = "👥 24"
        Me.lblMembers.TextGradientColor = System.Drawing.Color.Empty
        Me.lblMembers.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblMembers.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblMembers.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblMembers.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnBellMain
        '
        Me.btnBellMain.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnBellMain.ColorHover = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.btnBellMain.ColorNone = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.btnBellMain.CornerRadius = 10
        Me.btnBellMain.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnBellMain.FillHoverColor = System.Drawing.Color.Empty
        Me.btnBellMain.Font = New System.Drawing.Font("Segoe UI Emoji", 10.0!)
        Me.btnBellMain.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnBellMain.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnBellMain.Location = New System.Drawing.Point(602, 16)
        Me.btnBellMain.Name = "btnBellMain"
        Me.btnBellMain.Size = New System.Drawing.Size(36, 36)
        Me.btnBellMain.TabIndex = 7
        Me.btnBellMain.Text = "🔔"
        Me.btnBellMain.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        Me.btnBellMain.TextHoverColor = System.Drawing.Color.Empty
        Me.btnBellMain.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnBellMain.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnBellMain.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnBellMain.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'badgeBellMain
        '
        Me.badgeBellMain.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.badgeBellMain.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.badgeBellMain.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.badgeBellMain.ForeColor = System.Drawing.Color.White
        Me.badgeBellMain.Location = New System.Drawing.Point(638, 12)
        Me.badgeBellMain.Name = "badgeBellMain"
        Me.badgeBellMain.RingColor = System.Drawing.Color.White
        Me.badgeBellMain.Size = New System.Drawing.Size(18, 18)
        Me.badgeBellMain.TabIndex = 8
        Me.badgeBellMain.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.badgeBellMain.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.badgeBellMain.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.badgeBellMain.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.badgeBellMain.Value = 2
        Me.badgeBellMain.Visible = False
        '
        'btnShare
        '
        Me.btnShare.BackColor = System.Drawing.Color.Transparent
        Me.btnShare.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnShare.BorderRadius = 10
        Me.btnShare.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnShare.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnShare.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnShare.FillColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.btnShare.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.btnShare.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnShare.ForeColor = System.Drawing.Color.White
        Me.btnShare.HoverColor = System.Drawing.Color.FromArgb(CType(CType(119, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnShare.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnShare.HoverTextColor = System.Drawing.Color.Empty
        Me.btnShare.Location = New System.Drawing.Point(660, 16)
        Me.btnShare.Name = "btnShare"
        Me.btnShare.PressedColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnShare.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.btnShare.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnShare.Size = New System.Drawing.Size(84, 34)
        Me.btnShare.TabIndex = 9
        Me.btnShare.Text = "Share"
        Me.btnShare.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnShare.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnShare.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnShare.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnPanelToggle
        '
        Me.btnPanelToggle.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnPanelToggle.ColorHover = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.btnPanelToggle.ColorNone = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.btnPanelToggle.CornerRadius = 10
        Me.btnPanelToggle.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnPanelToggle.FillHoverColor = System.Drawing.Color.Empty
        Me.btnPanelToggle.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnPanelToggle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnPanelToggle.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnPanelToggle.Location = New System.Drawing.Point(760, 16)
        Me.btnPanelToggle.Name = "btnPanelToggle"
        Me.btnPanelToggle.Size = New System.Drawing.Size(36, 36)
        Me.btnPanelToggle.TabIndex = 10
        Me.btnPanelToggle.Text = "▤"
        Me.btnPanelToggle.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        Me.btnPanelToggle.TextHoverColor = System.Drawing.Color.Empty
        Me.btnPanelToggle.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnPanelToggle.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnPanelToggle.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnPanelToggle.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepMainHeader
        '
        Me.sepMainHeader.BackColor = System.Drawing.Color.Transparent
        Me.sepMainHeader.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepMainHeader.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepMainHeader.HoverColor = System.Drawing.Color.Empty
        Me.sepMainHeader.LineColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.sepMainHeader.Location = New System.Drawing.Point(0, 72)
        Me.sepMainHeader.Name = "sepMainHeader"
        Me.sepMainHeader.OrnamentColor = System.Drawing.Color.Empty
        Me.sepMainHeader.Size = New System.Drawing.Size(816, 2)
        Me.sepMainHeader.TabIndex = 11
        Me.sepMainHeader.TabStop = False
        Me.sepMainHeader.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepMainHeader.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepMainHeader.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepMainHeader.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tabList
        '
        Me.tabList.BackColor = System.Drawing.Color.Transparent
        Me.tabList.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tabList.BorderRadius = 999
        Me.tabList.Checkable = True
        Me.tabList.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tabList.CloseColor = System.Drawing.Color.Empty
        Me.tabList.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tabList.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tabList.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tabList.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.tabList.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tabList.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.tabList.HoverColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tabList.ImageSize = 18
        Me.tabList.ImageSpacing = 6
        Me.tabList.Location = New System.Drawing.Point(20, 86)
        Me.tabList.Name = "tabList"
        Me.tabList.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tabList.Selected = True
        Me.tabList.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.tabList.SelectedTextColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.tabList.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tabList.Size = New System.Drawing.Size(78, 32)
        Me.tabList.TabIndex = 12
        Me.tabList.Text = "List"
        Me.tabList.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tabList.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tabList.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tabList.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tabBoard
        '
        Me.tabBoard.BackColor = System.Drawing.Color.Transparent
        Me.tabBoard.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tabBoard.BorderRadius = 999
        Me.tabBoard.Checkable = True
        Me.tabBoard.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tabBoard.CloseColor = System.Drawing.Color.Empty
        Me.tabBoard.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tabBoard.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tabBoard.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tabBoard.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.tabBoard.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tabBoard.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.tabBoard.HoverColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tabBoard.ImageSize = 18
        Me.tabBoard.ImageSpacing = 6
        Me.tabBoard.Location = New System.Drawing.Point(106, 86)
        Me.tabBoard.Name = "tabBoard"
        Me.tabBoard.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tabBoard.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.tabBoard.SelectedTextColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.tabBoard.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tabBoard.Size = New System.Drawing.Size(84, 32)
        Me.tabBoard.TabIndex = 13
        Me.tabBoard.Text = "Board"
        Me.tabBoard.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tabBoard.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tabBoard.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tabBoard.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tabGantt
        '
        Me.tabGantt.BackColor = System.Drawing.Color.Transparent
        Me.tabGantt.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tabGantt.BorderRadius = 999
        Me.tabGantt.Checkable = True
        Me.tabGantt.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tabGantt.CloseColor = System.Drawing.Color.Empty
        Me.tabGantt.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tabGantt.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tabGantt.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tabGantt.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.tabGantt.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tabGantt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.tabGantt.HoverColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tabGantt.ImageSize = 18
        Me.tabGantt.ImageSpacing = 6
        Me.tabGantt.Location = New System.Drawing.Point(198, 86)
        Me.tabGantt.Name = "tabGantt"
        Me.tabGantt.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tabGantt.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.tabGantt.SelectedTextColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.tabGantt.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tabGantt.Size = New System.Drawing.Size(84, 32)
        Me.tabGantt.TabIndex = 14
        Me.tabGantt.Text = "Gantt"
        Me.tabGantt.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tabGantt.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tabGantt.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tabGantt.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tabCalendar
        '
        Me.tabCalendar.BackColor = System.Drawing.Color.Transparent
        Me.tabCalendar.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tabCalendar.BorderRadius = 999
        Me.tabCalendar.Checkable = True
        Me.tabCalendar.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tabCalendar.CloseColor = System.Drawing.Color.Empty
        Me.tabCalendar.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tabCalendar.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tabCalendar.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tabCalendar.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.tabCalendar.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tabCalendar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.tabCalendar.HoverColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tabCalendar.ImageSize = 18
        Me.tabCalendar.ImageSpacing = 6
        Me.tabCalendar.Location = New System.Drawing.Point(290, 86)
        Me.tabCalendar.Name = "tabCalendar"
        Me.tabCalendar.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tabCalendar.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.tabCalendar.SelectedTextColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.tabCalendar.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tabCalendar.Size = New System.Drawing.Size(102, 32)
        Me.tabCalendar.TabIndex = 15
        Me.tabCalendar.Text = "Calendar"
        Me.tabCalendar.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tabCalendar.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tabCalendar.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tabCalendar.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tabDoc
        '
        Me.tabDoc.BackColor = System.Drawing.Color.Transparent
        Me.tabDoc.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tabDoc.BorderRadius = 999
        Me.tabDoc.Checkable = True
        Me.tabDoc.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tabDoc.CloseColor = System.Drawing.Color.Empty
        Me.tabDoc.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tabDoc.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tabDoc.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tabDoc.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.tabDoc.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tabDoc.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.tabDoc.HoverColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tabDoc.ImageSize = 18
        Me.tabDoc.ImageSpacing = 6
        Me.tabDoc.Location = New System.Drawing.Point(400, 86)
        Me.tabDoc.Name = "tabDoc"
        Me.tabDoc.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tabDoc.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.tabDoc.SelectedTextColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.tabDoc.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tabDoc.Size = New System.Drawing.Size(72, 32)
        Me.tabDoc.TabIndex = 16
        Me.tabDoc.Text = "Doc"
        Me.tabDoc.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tabDoc.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tabDoc.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tabDoc.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chipStatus
        '
        Me.chipStatus.BackColor = System.Drawing.Color.Transparent
        Me.chipStatus.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chipStatus.BorderRadius = 999
        Me.chipStatus.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chipStatus.CloseColor = System.Drawing.Color.Empty
        Me.chipStatus.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipStatus.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipStatus.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chipStatus.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.chipStatus.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.chipStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.chipStatus.HoverColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipStatus.ImageSize = 18
        Me.chipStatus.ImageSpacing = 6
        Me.chipStatus.Location = New System.Drawing.Point(20, 130)
        Me.chipStatus.Name = "chipStatus"
        Me.chipStatus.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipStatus.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.chipStatus.SelectedTextColor = System.Drawing.Color.White
        Me.chipStatus.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipStatus.Size = New System.Drawing.Size(92, 28)
        Me.chipStatus.TabIndex = 17
        Me.chipStatus.Text = "● Status"
        Me.chipStatus.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipStatus.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chipStatus.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipStatus.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chipAssignee
        '
        Me.chipAssignee.BackColor = System.Drawing.Color.Transparent
        Me.chipAssignee.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chipAssignee.BorderRadius = 999
        Me.chipAssignee.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chipAssignee.CloseColor = System.Drawing.Color.Empty
        Me.chipAssignee.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipAssignee.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipAssignee.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chipAssignee.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.chipAssignee.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.chipAssignee.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.chipAssignee.HoverColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipAssignee.ImageSize = 18
        Me.chipAssignee.ImageSpacing = 6
        Me.chipAssignee.Location = New System.Drawing.Point(120, 130)
        Me.chipAssignee.Name = "chipAssignee"
        Me.chipAssignee.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipAssignee.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.chipAssignee.SelectedTextColor = System.Drawing.Color.White
        Me.chipAssignee.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipAssignee.Size = New System.Drawing.Size(106, 28)
        Me.chipAssignee.TabIndex = 18
        Me.chipAssignee.Text = "👤 Assignee"
        Me.chipAssignee.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipAssignee.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chipAssignee.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipAssignee.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chipType
        '
        Me.chipType.BackColor = System.Drawing.Color.Transparent
        Me.chipType.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chipType.BorderRadius = 999
        Me.chipType.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chipType.CloseColor = System.Drawing.Color.Empty
        Me.chipType.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipType.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipType.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chipType.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.chipType.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.chipType.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.chipType.HoverColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipType.ImageSize = 18
        Me.chipType.ImageSpacing = 6
        Me.chipType.Location = New System.Drawing.Point(234, 130)
        Me.chipType.Name = "chipType"
        Me.chipType.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipType.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.chipType.SelectedTextColor = System.Drawing.Color.White
        Me.chipType.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipType.Size = New System.Drawing.Size(78, 28)
        Me.chipType.TabIndex = 19
        Me.chipType.Text = "🏷 Type"
        Me.chipType.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipType.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chipType.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipType.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chipPriority
        '
        Me.chipPriority.BackColor = System.Drawing.Color.Transparent
        Me.chipPriority.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chipPriority.BorderRadius = 999
        Me.chipPriority.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chipPriority.CloseColor = System.Drawing.Color.Empty
        Me.chipPriority.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipPriority.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipPriority.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chipPriority.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.chipPriority.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.chipPriority.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.chipPriority.HoverColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipPriority.ImageSize = 18
        Me.chipPriority.ImageSpacing = 6
        Me.chipPriority.Location = New System.Drawing.Point(320, 130)
        Me.chipPriority.Name = "chipPriority"
        Me.chipPriority.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipPriority.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.chipPriority.SelectedTextColor = System.Drawing.Color.White
        Me.chipPriority.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chipPriority.Size = New System.Drawing.Size(106, 28)
        Me.chipPriority.TabIndex = 20
        Me.chipPriority.Text = "⚠ Priority"
        Me.chipPriority.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipPriority.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chipPriority.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chipPriority.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'task1
        '
        Me.task1.BackColor = System.Drawing.Color.Transparent
        Me.task1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.task1.BorderGradientColor = System.Drawing.Color.Empty
        Me.task1.BorderRadius = 12
        Me.task1.Controls.Add(Me.accentTask1)
        Me.task1.Controls.Add(Me.chkTask1)
        Me.task1.Controls.Add(Me.lblTaskName1)
        Me.task1.Controls.Add(Me.barProgress1)
        Me.task1.Controls.Add(Me.pillStatus1)
        Me.task1.Controls.Add(Me.avTask1_0)
        Me.task1.Controls.Add(Me.avTask1_1)
        Me.task1.Controls.Add(Me.lblDue1)
        Me.task1.Controls.Add(Me.lblFlag1)
        Me.task1.Elevation = 1
        Me.task1.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.task1.FillGradientColor = System.Drawing.Color.Empty
        Me.task1.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.task1.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.task1.Location = New System.Drawing.Point(20, 176)
        Me.task1.Name = "task1"
        Me.task1.Padding = New System.Windows.Forms.Padding(6)
        Me.task1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.task1.ShadowOffsetY = 2
        Me.task1.ShadowSize = 4
        Me.task1.ShowShadow = True
        Me.task1.Size = New System.Drawing.Size(776, 64)
        Me.task1.TabIndex = 21
        '
        'accentTask1
        '
        Me.accentTask1.BackColor = System.Drawing.Color.Transparent
        Me.accentTask1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.accentTask1.BorderGradientColor = System.Drawing.Color.Empty
        Me.accentTask1.BorderRadius = 0
        Me.accentTask1.BorderThickness = 0
        Me.accentTask1.FillColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.accentTask1.FillGradientColor = System.Drawing.Color.Empty
        Me.accentTask1.HoverBorderColor = System.Drawing.Color.Empty
        Me.accentTask1.HoverFillColor = System.Drawing.Color.Empty
        Me.accentTask1.Location = New System.Drawing.Point(0, 0)
        Me.accentTask1.Name = "accentTask1"
        Me.accentTask1.Padding = New System.Windows.Forms.Padding(6)
        Me.accentTask1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.accentTask1.Size = New System.Drawing.Size(8, 64)
        Me.accentTask1.TabIndex = 0
        '
        'chkTask1
        '
        Me.chkTask1.BackColor = System.Drawing.Color.Transparent
        Me.chkTask1.BadgeBorderColor = System.Drawing.Color.White
        Me.chkTask1.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.chkTask1.BadgeTextColor = System.Drawing.Color.White
        Me.chkTask1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chkTask1.BorderRadius = 9999
        Me.chkTask1.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.chkTask1.CheckedRingColor = System.Drawing.Color.Empty
        Me.chkTask1.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.chkTask1.CheckOnClick = True
        Me.chkTask1.Circular = True
        Me.chkTask1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chkTask1.ClipImage = True
        Me.chkTask1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.chkTask1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chkTask1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chkTask1.FillColor = System.Drawing.Color.Transparent
        Me.chkTask1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.chkTask1.ForeColor = System.Drawing.Color.White
        Me.chkTask1.HoverColor = System.Drawing.Color.Transparent
        Me.chkTask1.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chkTask1.HoverRingColor = System.Drawing.Color.Empty
        Me.chkTask1.HoverRingColor2 = System.Drawing.Color.Empty
        Me.chkTask1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.chkTask1.ImagePadding = 0
        Me.chkTask1.Location = New System.Drawing.Point(24, 20)
        Me.chkTask1.Name = "chkTask1"
        Me.chkTask1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.chkTask1.PressedColor = System.Drawing.Color.Transparent
        Me.chkTask1.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chkTask1.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.chkTask1.RingColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.chkTask1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.chkTask1.RingThickness = 2
        Me.chkTask1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chkTask1.Size = New System.Drawing.Size(24, 24)
        Me.chkTask1.TabIndex = 1
        Me.chkTask1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chkTask1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chkTask1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chkTask1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTaskName1
        '
        Me.lblTaskName1.AnimationColor = System.Drawing.Color.Empty
        Me.lblTaskName1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTaskName1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTaskName1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTaskName1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTaskName1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblTaskName1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblTaskName1.GlowColor = System.Drawing.Color.Empty
        Me.lblTaskName1.HighlightColor = System.Drawing.Color.Empty
        Me.lblTaskName1.LineColor = System.Drawing.Color.Empty
        Me.lblTaskName1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTaskName1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTaskName1.Location = New System.Drawing.Point(62, 10)
        Me.lblTaskName1.Name = "lblTaskName1"
        Me.lblTaskName1.OutlineColor = System.Drawing.Color.Empty
        Me.lblTaskName1.ShadowColor = System.Drawing.Color.Empty
        Me.lblTaskName1.Size = New System.Drawing.Size(280, 20)
        Me.lblTaskName1.TabIndex = 2
        Me.lblTaskName1.Text = "Design new banner components"
        Me.lblTaskName1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTaskName1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTaskName1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTaskName1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTaskName1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'barProgress1
        '
        Me.barProgress1.BackColor = System.Drawing.Color.Transparent
        Me.barProgress1.BarColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.barProgress1.BarGradientColor = System.Drawing.Color.Empty
        Me.barProgress1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.barProgress1.BorderRadius = 3
        Me.barProgress1.BufferColor = System.Drawing.Color.Empty
        Me.barProgress1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.barProgress1.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.barProgress1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.barProgress1.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.barProgress1.Location = New System.Drawing.Point(62, 36)
        Me.barProgress1.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.barProgress1.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.barProgress1.Name = "barProgress1"
        Me.barProgress1.Size = New System.Drawing.Size(220, 6)
        Me.barProgress1.TabIndex = 3
        Me.barProgress1.TextColorOnBar = System.Drawing.Color.White
        Me.barProgress1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.barProgress1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.barProgress1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.barProgress1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.barProgress1.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.barProgress1.Value = 65.0!
        '
        'pillStatus1
        '
        Me.pillStatus1.BackColor = System.Drawing.Color.Transparent
        Me.pillStatus1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.pillStatus1.BorderRadius = 999
        Me.pillStatus1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pillStatus1.CloseColor = System.Drawing.Color.Empty
        Me.pillStatus1.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pillStatus1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pillStatus1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.pillStatus1.FillColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.pillStatus1.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.pillStatus1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pillStatus1.HoverColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.pillStatus1.ImageSize = 18
        Me.pillStatus1.ImageSpacing = 6
        Me.pillStatus1.Location = New System.Drawing.Point(330, 20)
        Me.pillStatus1.Name = "pillStatus1"
        Me.pillStatus1.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pillStatus1.Selected = True
        Me.pillStatus1.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pillStatus1.SelectedTextColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pillStatus1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pillStatus1.Size = New System.Drawing.Size(120, 24)
        Me.pillStatus1.TabIndex = 4
        Me.pillStatus1.Text = "In Progress"
        Me.pillStatus1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pillStatus1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pillStatus1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pillStatus1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'avTask1_0
        '
        Me.avTask1_0.BackColor = System.Drawing.Color.Transparent
        Me.avTask1_0.BadgeBorderColor = System.Drawing.Color.White
        Me.avTask1_0.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avTask1_0.BadgeTextColor = System.Drawing.Color.White
        Me.avTask1_0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avTask1_0.BorderRadius = 9999
        Me.avTask1_0.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avTask1_0.CheckedRingColor = System.Drawing.Color.Empty
        Me.avTask1_0.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avTask1_0.Circular = True
        Me.avTask1_0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avTask1_0.ClipImage = True
        Me.avTask1_0.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avTask1_0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avTask1_0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avTask1_0.FillColor = System.Drawing.Color.Transparent
        Me.avTask1_0.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.avTask1_0.ForeColor = System.Drawing.Color.White
        Me.avTask1_0.HoverColor = System.Drawing.Color.Transparent
        Me.avTask1_0.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask1_0.HoverRingColor = System.Drawing.Color.Empty
        Me.avTask1_0.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avTask1_0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avTask1_0.ImagePadding = 0
        Me.avTask1_0.Location = New System.Drawing.Point(470, 19)
        Me.avTask1_0.Name = "avTask1_0"
        Me.avTask1_0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask1_0.PressedColor = System.Drawing.Color.Transparent
        Me.avTask1_0.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask1_0.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avTask1_0.RingColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.avTask1_0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.avTask1_0.RingThickness = 2
        Me.avTask1_0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask1_0.Size = New System.Drawing.Size(26, 26)
        Me.avTask1_0.TabIndex = 5
        Me.avTask1_0.Text = "A"
        Me.avTask1_0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask1_0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avTask1_0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avTask1_0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'avTask1_1
        '
        Me.avTask1_1.BackColor = System.Drawing.Color.Transparent
        Me.avTask1_1.BadgeBorderColor = System.Drawing.Color.White
        Me.avTask1_1.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avTask1_1.BadgeTextColor = System.Drawing.Color.White
        Me.avTask1_1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avTask1_1.BorderRadius = 9999
        Me.avTask1_1.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avTask1_1.CheckedRingColor = System.Drawing.Color.Empty
        Me.avTask1_1.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avTask1_1.Circular = True
        Me.avTask1_1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avTask1_1.ClipImage = True
        Me.avTask1_1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avTask1_1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avTask1_1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avTask1_1.FillColor = System.Drawing.Color.Transparent
        Me.avTask1_1.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.avTask1_1.ForeColor = System.Drawing.Color.White
        Me.avTask1_1.HoverColor = System.Drawing.Color.Transparent
        Me.avTask1_1.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask1_1.HoverRingColor = System.Drawing.Color.Empty
        Me.avTask1_1.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avTask1_1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avTask1_1.ImagePadding = 0
        Me.avTask1_1.Location = New System.Drawing.Point(490, 19)
        Me.avTask1_1.Name = "avTask1_1"
        Me.avTask1_1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask1_1.PressedColor = System.Drawing.Color.Transparent
        Me.avTask1_1.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask1_1.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avTask1_1.RingColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.avTask1_1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.avTask1_1.RingThickness = 2
        Me.avTask1_1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask1_1.Size = New System.Drawing.Size(26, 26)
        Me.avTask1_1.TabIndex = 6
        Me.avTask1_1.Text = "B"
        Me.avTask1_1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask1_1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avTask1_1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avTask1_1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblDue1
        '
        Me.lblDue1.AnimationColor = System.Drawing.Color.Empty
        Me.lblDue1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDue1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDue1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDue1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDue1.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblDue1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblDue1.GlowColor = System.Drawing.Color.Empty
        Me.lblDue1.HighlightColor = System.Drawing.Color.Empty
        Me.lblDue1.LineColor = System.Drawing.Color.Empty
        Me.lblDue1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDue1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDue1.Location = New System.Drawing.Point(600, 23)
        Me.lblDue1.Name = "lblDue1"
        Me.lblDue1.OutlineColor = System.Drawing.Color.Empty
        Me.lblDue1.ShadowColor = System.Drawing.Color.Empty
        Me.lblDue1.Size = New System.Drawing.Size(60, 18)
        Me.lblDue1.TabIndex = 7
        Me.lblDue1.Text = "Apr 10"
        Me.lblDue1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDue1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDue1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDue1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDue1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblFlag1
        '
        Me.lblFlag1.AnimationColor = System.Drawing.Color.Empty
        Me.lblFlag1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblFlag1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblFlag1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblFlag1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblFlag1.Font = New System.Drawing.Font("Segoe UI Emoji", 10.0!)
        Me.lblFlag1.GlowColor = System.Drawing.Color.Empty
        Me.lblFlag1.HighlightColor = System.Drawing.Color.Empty
        Me.lblFlag1.LineColor = System.Drawing.Color.Empty
        Me.lblFlag1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblFlag1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblFlag1.Location = New System.Drawing.Point(690, 22)
        Me.lblFlag1.Name = "lblFlag1"
        Me.lblFlag1.OutlineColor = System.Drawing.Color.Empty
        Me.lblFlag1.ShadowColor = System.Drawing.Color.Empty
        Me.lblFlag1.Size = New System.Drawing.Size(24, 20)
        Me.lblFlag1.TabIndex = 8
        Me.lblFlag1.Text = "🚩"
        Me.lblFlag1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblFlag1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblFlag1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblFlag1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblFlag1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'task2
        '
        Me.task2.BackColor = System.Drawing.Color.Transparent
        Me.task2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.task2.BorderGradientColor = System.Drawing.Color.Empty
        Me.task2.BorderRadius = 12
        Me.task2.Controls.Add(Me.accentTask2)
        Me.task2.Controls.Add(Me.chkTask2)
        Me.task2.Controls.Add(Me.lblTaskName2)
        Me.task2.Controls.Add(Me.barProgress2)
        Me.task2.Controls.Add(Me.pillStatus2)
        Me.task2.Controls.Add(Me.avTask2_0)
        Me.task2.Controls.Add(Me.lblDue2)
        Me.task2.Controls.Add(Me.lblFlag2)
        Me.task2.Elevation = 1
        Me.task2.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.task2.FillGradientColor = System.Drawing.Color.Empty
        Me.task2.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.task2.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.task2.Location = New System.Drawing.Point(20, 252)
        Me.task2.Name = "task2"
        Me.task2.Padding = New System.Windows.Forms.Padding(6)
        Me.task2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.task2.ShadowOffsetY = 2
        Me.task2.ShadowSize = 4
        Me.task2.ShowShadow = True
        Me.task2.Size = New System.Drawing.Size(776, 64)
        Me.task2.TabIndex = 22
        '
        'accentTask2
        '
        Me.accentTask2.BackColor = System.Drawing.Color.Transparent
        Me.accentTask2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.accentTask2.BorderGradientColor = System.Drawing.Color.Empty
        Me.accentTask2.BorderRadius = 0
        Me.accentTask2.BorderThickness = 0
        Me.accentTask2.FillColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.accentTask2.FillGradientColor = System.Drawing.Color.Empty
        Me.accentTask2.HoverBorderColor = System.Drawing.Color.Empty
        Me.accentTask2.HoverFillColor = System.Drawing.Color.Empty
        Me.accentTask2.Location = New System.Drawing.Point(0, 0)
        Me.accentTask2.Name = "accentTask2"
        Me.accentTask2.Padding = New System.Windows.Forms.Padding(6)
        Me.accentTask2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.accentTask2.Size = New System.Drawing.Size(8, 64)
        Me.accentTask2.TabIndex = 0
        '
        'chkTask2
        '
        Me.chkTask2.BackColor = System.Drawing.Color.Transparent
        Me.chkTask2.BadgeBorderColor = System.Drawing.Color.White
        Me.chkTask2.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.chkTask2.BadgeTextColor = System.Drawing.Color.White
        Me.chkTask2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chkTask2.BorderRadius = 9999
        Me.chkTask2.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.chkTask2.CheckedRingColor = System.Drawing.Color.Empty
        Me.chkTask2.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.chkTask2.CheckOnClick = True
        Me.chkTask2.Circular = True
        Me.chkTask2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chkTask2.ClipImage = True
        Me.chkTask2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.chkTask2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chkTask2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chkTask2.FillColor = System.Drawing.Color.Transparent
        Me.chkTask2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.chkTask2.ForeColor = System.Drawing.Color.White
        Me.chkTask2.HoverColor = System.Drawing.Color.Transparent
        Me.chkTask2.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chkTask2.HoverRingColor = System.Drawing.Color.Empty
        Me.chkTask2.HoverRingColor2 = System.Drawing.Color.Empty
        Me.chkTask2.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.chkTask2.ImagePadding = 0
        Me.chkTask2.Location = New System.Drawing.Point(24, 20)
        Me.chkTask2.Name = "chkTask2"
        Me.chkTask2.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.chkTask2.PressedColor = System.Drawing.Color.Transparent
        Me.chkTask2.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chkTask2.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.chkTask2.RingColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.chkTask2.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.chkTask2.RingThickness = 2
        Me.chkTask2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chkTask2.Size = New System.Drawing.Size(24, 24)
        Me.chkTask2.TabIndex = 1
        Me.chkTask2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chkTask2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chkTask2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chkTask2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTaskName2
        '
        Me.lblTaskName2.AnimationColor = System.Drawing.Color.Empty
        Me.lblTaskName2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTaskName2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTaskName2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTaskName2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTaskName2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblTaskName2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblTaskName2.GlowColor = System.Drawing.Color.Empty
        Me.lblTaskName2.HighlightColor = System.Drawing.Color.Empty
        Me.lblTaskName2.LineColor = System.Drawing.Color.Empty
        Me.lblTaskName2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTaskName2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTaskName2.Location = New System.Drawing.Point(62, 10)
        Me.lblTaskName2.Name = "lblTaskName2"
        Me.lblTaskName2.OutlineColor = System.Drawing.Color.Empty
        Me.lblTaskName2.ShadowColor = System.Drawing.Color.Empty
        Me.lblTaskName2.Size = New System.Drawing.Size(280, 20)
        Me.lblTaskName2.TabIndex = 2
        Me.lblTaskName2.Text = "Fix SSO login bug"
        Me.lblTaskName2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTaskName2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTaskName2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTaskName2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTaskName2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'barProgress2
        '
        Me.barProgress2.BackColor = System.Drawing.Color.Transparent
        Me.barProgress2.BarColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.barProgress2.BarGradientColor = System.Drawing.Color.Empty
        Me.barProgress2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.barProgress2.BorderRadius = 3
        Me.barProgress2.BufferColor = System.Drawing.Color.Empty
        Me.barProgress2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.barProgress2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.barProgress2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.barProgress2.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.barProgress2.Location = New System.Drawing.Point(62, 36)
        Me.barProgress2.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.barProgress2.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.barProgress2.Name = "barProgress2"
        Me.barProgress2.Size = New System.Drawing.Size(220, 6)
        Me.barProgress2.TabIndex = 3
        Me.barProgress2.TextColorOnBar = System.Drawing.Color.White
        Me.barProgress2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.barProgress2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.barProgress2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.barProgress2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.barProgress2.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.barProgress2.Value = 90.0!
        '
        'pillStatus2
        '
        Me.pillStatus2.BackColor = System.Drawing.Color.Transparent
        Me.pillStatus2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.pillStatus2.BorderRadius = 999
        Me.pillStatus2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pillStatus2.CloseColor = System.Drawing.Color.Empty
        Me.pillStatus2.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pillStatus2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pillStatus2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.pillStatus2.FillColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.pillStatus2.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.pillStatus2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pillStatus2.HoverColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.pillStatus2.ImageSize = 18
        Me.pillStatus2.ImageSpacing = 6
        Me.pillStatus2.Location = New System.Drawing.Point(330, 20)
        Me.pillStatus2.Name = "pillStatus2"
        Me.pillStatus2.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pillStatus2.Selected = True
        Me.pillStatus2.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.pillStatus2.SelectedTextColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.pillStatus2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pillStatus2.Size = New System.Drawing.Size(90, 24)
        Me.pillStatus2.TabIndex = 4
        Me.pillStatus2.Text = "Review"
        Me.pillStatus2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pillStatus2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pillStatus2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pillStatus2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'avTask2_0
        '
        Me.avTask2_0.BackColor = System.Drawing.Color.Transparent
        Me.avTask2_0.BadgeBorderColor = System.Drawing.Color.White
        Me.avTask2_0.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avTask2_0.BadgeTextColor = System.Drawing.Color.White
        Me.avTask2_0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avTask2_0.BorderRadius = 9999
        Me.avTask2_0.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avTask2_0.CheckedRingColor = System.Drawing.Color.Empty
        Me.avTask2_0.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avTask2_0.Circular = True
        Me.avTask2_0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avTask2_0.ClipImage = True
        Me.avTask2_0.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avTask2_0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avTask2_0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avTask2_0.FillColor = System.Drawing.Color.Transparent
        Me.avTask2_0.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.avTask2_0.ForeColor = System.Drawing.Color.White
        Me.avTask2_0.HoverColor = System.Drawing.Color.Transparent
        Me.avTask2_0.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask2_0.HoverRingColor = System.Drawing.Color.Empty
        Me.avTask2_0.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avTask2_0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avTask2_0.ImagePadding = 0
        Me.avTask2_0.Location = New System.Drawing.Point(470, 19)
        Me.avTask2_0.Name = "avTask2_0"
        Me.avTask2_0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask2_0.PressedColor = System.Drawing.Color.Transparent
        Me.avTask2_0.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask2_0.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avTask2_0.RingColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.avTask2_0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.avTask2_0.RingThickness = 2
        Me.avTask2_0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask2_0.Size = New System.Drawing.Size(26, 26)
        Me.avTask2_0.TabIndex = 5
        Me.avTask2_0.Text = "A"
        Me.avTask2_0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask2_0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avTask2_0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avTask2_0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblDue2
        '
        Me.lblDue2.AnimationColor = System.Drawing.Color.Empty
        Me.lblDue2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDue2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDue2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDue2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDue2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblDue2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblDue2.GlowColor = System.Drawing.Color.Empty
        Me.lblDue2.HighlightColor = System.Drawing.Color.Empty
        Me.lblDue2.LineColor = System.Drawing.Color.Empty
        Me.lblDue2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDue2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDue2.Location = New System.Drawing.Point(600, 23)
        Me.lblDue2.Name = "lblDue2"
        Me.lblDue2.OutlineColor = System.Drawing.Color.Empty
        Me.lblDue2.ShadowColor = System.Drawing.Color.Empty
        Me.lblDue2.Size = New System.Drawing.Size(60, 18)
        Me.lblDue2.TabIndex = 6
        Me.lblDue2.Text = "Apr 8"
        Me.lblDue2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDue2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDue2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDue2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDue2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblFlag2
        '
        Me.lblFlag2.AnimationColor = System.Drawing.Color.Empty
        Me.lblFlag2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblFlag2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblFlag2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblFlag2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblFlag2.Font = New System.Drawing.Font("Segoe UI Emoji", 10.0!)
        Me.lblFlag2.GlowColor = System.Drawing.Color.Empty
        Me.lblFlag2.HighlightColor = System.Drawing.Color.Empty
        Me.lblFlag2.LineColor = System.Drawing.Color.Empty
        Me.lblFlag2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblFlag2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblFlag2.Location = New System.Drawing.Point(690, 22)
        Me.lblFlag2.Name = "lblFlag2"
        Me.lblFlag2.OutlineColor = System.Drawing.Color.Empty
        Me.lblFlag2.ShadowColor = System.Drawing.Color.Empty
        Me.lblFlag2.Size = New System.Drawing.Size(24, 20)
        Me.lblFlag2.TabIndex = 7
        Me.lblFlag2.Text = "🚩"
        Me.lblFlag2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblFlag2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblFlag2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblFlag2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblFlag2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'task3
        '
        Me.task3.BackColor = System.Drawing.Color.Transparent
        Me.task3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.task3.BorderGradientColor = System.Drawing.Color.Empty
        Me.task3.BorderRadius = 12
        Me.task3.Controls.Add(Me.accentTask3)
        Me.task3.Controls.Add(Me.chkTask3)
        Me.task3.Controls.Add(Me.lblTaskName3)
        Me.task3.Controls.Add(Me.barProgress3)
        Me.task3.Controls.Add(Me.pillStatus3)
        Me.task3.Controls.Add(Me.avTask3_0)
        Me.task3.Controls.Add(Me.lblDue3)
        Me.task3.Elevation = 1
        Me.task3.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.task3.FillGradientColor = System.Drawing.Color.Empty
        Me.task3.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.task3.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.task3.Location = New System.Drawing.Point(20, 328)
        Me.task3.Name = "task3"
        Me.task3.Padding = New System.Windows.Forms.Padding(6)
        Me.task3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.task3.ShadowOffsetY = 2
        Me.task3.ShadowSize = 4
        Me.task3.ShowShadow = True
        Me.task3.Size = New System.Drawing.Size(776, 64)
        Me.task3.TabIndex = 23
        '
        'accentTask3
        '
        Me.accentTask3.BackColor = System.Drawing.Color.Transparent
        Me.accentTask3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.accentTask3.BorderGradientColor = System.Drawing.Color.Empty
        Me.accentTask3.BorderRadius = 0
        Me.accentTask3.BorderThickness = 0
        Me.accentTask3.FillColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.accentTask3.FillGradientColor = System.Drawing.Color.Empty
        Me.accentTask3.HoverBorderColor = System.Drawing.Color.Empty
        Me.accentTask3.HoverFillColor = System.Drawing.Color.Empty
        Me.accentTask3.Location = New System.Drawing.Point(0, 0)
        Me.accentTask3.Name = "accentTask3"
        Me.accentTask3.Padding = New System.Windows.Forms.Padding(6)
        Me.accentTask3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.accentTask3.Size = New System.Drawing.Size(8, 64)
        Me.accentTask3.TabIndex = 0
        '
        'chkTask3
        '
        Me.chkTask3.BackColor = System.Drawing.Color.Transparent
        Me.chkTask3.BadgeBorderColor = System.Drawing.Color.White
        Me.chkTask3.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.chkTask3.BadgeTextColor = System.Drawing.Color.White
        Me.chkTask3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chkTask3.BorderRadius = 9999
        Me.chkTask3.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.chkTask3.CheckedRingColor = System.Drawing.Color.Empty
        Me.chkTask3.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.chkTask3.CheckOnClick = True
        Me.chkTask3.Circular = True
        Me.chkTask3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chkTask3.ClipImage = True
        Me.chkTask3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.chkTask3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chkTask3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chkTask3.FillColor = System.Drawing.Color.Transparent
        Me.chkTask3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.chkTask3.ForeColor = System.Drawing.Color.White
        Me.chkTask3.HoverColor = System.Drawing.Color.Transparent
        Me.chkTask3.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chkTask3.HoverRingColor = System.Drawing.Color.Empty
        Me.chkTask3.HoverRingColor2 = System.Drawing.Color.Empty
        Me.chkTask3.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.chkTask3.ImagePadding = 0
        Me.chkTask3.Location = New System.Drawing.Point(24, 20)
        Me.chkTask3.Name = "chkTask3"
        Me.chkTask3.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.chkTask3.PressedColor = System.Drawing.Color.Transparent
        Me.chkTask3.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chkTask3.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.chkTask3.RingColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.chkTask3.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.chkTask3.RingThickness = 2
        Me.chkTask3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chkTask3.Size = New System.Drawing.Size(24, 24)
        Me.chkTask3.TabIndex = 1
        Me.chkTask3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chkTask3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chkTask3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chkTask3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTaskName3
        '
        Me.lblTaskName3.AnimationColor = System.Drawing.Color.Empty
        Me.lblTaskName3.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTaskName3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTaskName3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTaskName3.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTaskName3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblTaskName3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblTaskName3.GlowColor = System.Drawing.Color.Empty
        Me.lblTaskName3.HighlightColor = System.Drawing.Color.Empty
        Me.lblTaskName3.LineColor = System.Drawing.Color.Empty
        Me.lblTaskName3.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTaskName3.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTaskName3.Location = New System.Drawing.Point(62, 10)
        Me.lblTaskName3.Name = "lblTaskName3"
        Me.lblTaskName3.OutlineColor = System.Drawing.Color.Empty
        Me.lblTaskName3.ShadowColor = System.Drawing.Color.Empty
        Me.lblTaskName3.Size = New System.Drawing.Size(280, 20)
        Me.lblTaskName3.TabIndex = 2
        Me.lblTaskName3.Text = "Update onboarding flow"
        Me.lblTaskName3.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTaskName3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTaskName3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTaskName3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTaskName3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'barProgress3
        '
        Me.barProgress3.BackColor = System.Drawing.Color.Transparent
        Me.barProgress3.BarColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.barProgress3.BarGradientColor = System.Drawing.Color.Empty
        Me.barProgress3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.barProgress3.BorderRadius = 3
        Me.barProgress3.BufferColor = System.Drawing.Color.Empty
        Me.barProgress3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.barProgress3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.barProgress3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.barProgress3.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.barProgress3.Location = New System.Drawing.Point(62, 36)
        Me.barProgress3.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.barProgress3.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.barProgress3.Name = "barProgress3"
        Me.barProgress3.Size = New System.Drawing.Size(220, 6)
        Me.barProgress3.TabIndex = 3
        Me.barProgress3.TextColorOnBar = System.Drawing.Color.White
        Me.barProgress3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.barProgress3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.barProgress3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.barProgress3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.barProgress3.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.barProgress3.Value = 10.0!
        '
        'pillStatus3
        '
        Me.pillStatus3.BackColor = System.Drawing.Color.Transparent
        Me.pillStatus3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.pillStatus3.BorderRadius = 999
        Me.pillStatus3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pillStatus3.CloseColor = System.Drawing.Color.Empty
        Me.pillStatus3.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pillStatus3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pillStatus3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.pillStatus3.FillColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.pillStatus3.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.pillStatus3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pillStatus3.HoverColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.pillStatus3.ImageSize = 18
        Me.pillStatus3.ImageSpacing = 6
        Me.pillStatus3.Location = New System.Drawing.Point(330, 20)
        Me.pillStatus3.Name = "pillStatus3"
        Me.pillStatus3.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pillStatus3.Selected = True
        Me.pillStatus3.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.pillStatus3.SelectedTextColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.pillStatus3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pillStatus3.Size = New System.Drawing.Size(84, 24)
        Me.pillStatus3.TabIndex = 4
        Me.pillStatus3.Text = "To Do"
        Me.pillStatus3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pillStatus3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pillStatus3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pillStatus3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'avTask3_0
        '
        Me.avTask3_0.BackColor = System.Drawing.Color.Transparent
        Me.avTask3_0.BadgeBorderColor = System.Drawing.Color.White
        Me.avTask3_0.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avTask3_0.BadgeTextColor = System.Drawing.Color.White
        Me.avTask3_0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avTask3_0.BorderRadius = 9999
        Me.avTask3_0.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avTask3_0.CheckedRingColor = System.Drawing.Color.Empty
        Me.avTask3_0.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avTask3_0.Circular = True
        Me.avTask3_0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avTask3_0.ClipImage = True
        Me.avTask3_0.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avTask3_0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avTask3_0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avTask3_0.FillColor = System.Drawing.Color.Transparent
        Me.avTask3_0.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.avTask3_0.ForeColor = System.Drawing.Color.White
        Me.avTask3_0.HoverColor = System.Drawing.Color.Transparent
        Me.avTask3_0.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask3_0.HoverRingColor = System.Drawing.Color.Empty
        Me.avTask3_0.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avTask3_0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avTask3_0.ImagePadding = 0
        Me.avTask3_0.Location = New System.Drawing.Point(470, 19)
        Me.avTask3_0.Name = "avTask3_0"
        Me.avTask3_0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask3_0.PressedColor = System.Drawing.Color.Transparent
        Me.avTask3_0.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask3_0.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avTask3_0.RingColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.avTask3_0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.avTask3_0.RingThickness = 2
        Me.avTask3_0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask3_0.Size = New System.Drawing.Size(26, 26)
        Me.avTask3_0.TabIndex = 5
        Me.avTask3_0.Text = "A"
        Me.avTask3_0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask3_0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avTask3_0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avTask3_0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblDue3
        '
        Me.lblDue3.AnimationColor = System.Drawing.Color.Empty
        Me.lblDue3.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDue3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDue3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDue3.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDue3.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblDue3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblDue3.GlowColor = System.Drawing.Color.Empty
        Me.lblDue3.HighlightColor = System.Drawing.Color.Empty
        Me.lblDue3.LineColor = System.Drawing.Color.Empty
        Me.lblDue3.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDue3.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDue3.Location = New System.Drawing.Point(600, 23)
        Me.lblDue3.Name = "lblDue3"
        Me.lblDue3.OutlineColor = System.Drawing.Color.Empty
        Me.lblDue3.ShadowColor = System.Drawing.Color.Empty
        Me.lblDue3.Size = New System.Drawing.Size(60, 18)
        Me.lblDue3.TabIndex = 6
        Me.lblDue3.Text = "Apr 14"
        Me.lblDue3.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDue3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDue3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDue3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDue3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'task4
        '
        Me.task4.BackColor = System.Drawing.Color.Transparent
        Me.task4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.task4.BorderGradientColor = System.Drawing.Color.Empty
        Me.task4.BorderRadius = 12
        Me.task4.Controls.Add(Me.accentTask4)
        Me.task4.Controls.Add(Me.chkTask4)
        Me.task4.Controls.Add(Me.lblTaskName4)
        Me.task4.Controls.Add(Me.barProgress4)
        Me.task4.Controls.Add(Me.pillStatus4)
        Me.task4.Controls.Add(Me.avTask4_0)
        Me.task4.Controls.Add(Me.avTask4_1)
        Me.task4.Controls.Add(Me.lblDue4)
        Me.task4.Elevation = 1
        Me.task4.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.task4.FillGradientColor = System.Drawing.Color.Empty
        Me.task4.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.task4.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.task4.Location = New System.Drawing.Point(20, 404)
        Me.task4.Name = "task4"
        Me.task4.Padding = New System.Windows.Forms.Padding(6)
        Me.task4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.task4.ShadowOffsetY = 2
        Me.task4.ShadowSize = 4
        Me.task4.ShowShadow = True
        Me.task4.Size = New System.Drawing.Size(776, 64)
        Me.task4.TabIndex = 24
        '
        'accentTask4
        '
        Me.accentTask4.BackColor = System.Drawing.Color.Transparent
        Me.accentTask4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.accentTask4.BorderGradientColor = System.Drawing.Color.Empty
        Me.accentTask4.BorderRadius = 0
        Me.accentTask4.BorderThickness = 0
        Me.accentTask4.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.accentTask4.FillGradientColor = System.Drawing.Color.Empty
        Me.accentTask4.HoverBorderColor = System.Drawing.Color.Empty
        Me.accentTask4.HoverFillColor = System.Drawing.Color.Empty
        Me.accentTask4.Location = New System.Drawing.Point(0, 0)
        Me.accentTask4.Name = "accentTask4"
        Me.accentTask4.Padding = New System.Windows.Forms.Padding(6)
        Me.accentTask4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.accentTask4.Size = New System.Drawing.Size(8, 64)
        Me.accentTask4.TabIndex = 0
        '
        'chkTask4
        '
        Me.chkTask4.BackColor = System.Drawing.Color.Transparent
        Me.chkTask4.BadgeBorderColor = System.Drawing.Color.White
        Me.chkTask4.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.chkTask4.BadgeTextColor = System.Drawing.Color.White
        Me.chkTask4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chkTask4.BorderRadius = 9999
        Me.chkTask4.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.chkTask4.CheckedRingColor = System.Drawing.Color.Empty
        Me.chkTask4.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.chkTask4.CheckOnClick = True
        Me.chkTask4.Circular = True
        Me.chkTask4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chkTask4.ClipImage = True
        Me.chkTask4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.chkTask4.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chkTask4.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chkTask4.FillColor = System.Drawing.Color.Transparent
        Me.chkTask4.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.chkTask4.ForeColor = System.Drawing.Color.White
        Me.chkTask4.HoverColor = System.Drawing.Color.Transparent
        Me.chkTask4.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chkTask4.HoverRingColor = System.Drawing.Color.Empty
        Me.chkTask4.HoverRingColor2 = System.Drawing.Color.Empty
        Me.chkTask4.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.chkTask4.ImagePadding = 0
        Me.chkTask4.Location = New System.Drawing.Point(24, 20)
        Me.chkTask4.Name = "chkTask4"
        Me.chkTask4.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.chkTask4.PressedColor = System.Drawing.Color.Transparent
        Me.chkTask4.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chkTask4.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.chkTask4.RingColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.chkTask4.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.chkTask4.RingThickness = 2
        Me.chkTask4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chkTask4.Size = New System.Drawing.Size(24, 24)
        Me.chkTask4.TabIndex = 1
        Me.chkTask4.Text = "✓"
        Me.chkTask4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chkTask4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chkTask4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chkTask4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTaskName4
        '
        Me.lblTaskName4.AnimationColor = System.Drawing.Color.Empty
        Me.lblTaskName4.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTaskName4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTaskName4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTaskName4.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTaskName4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblTaskName4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblTaskName4.GlowColor = System.Drawing.Color.Empty
        Me.lblTaskName4.HighlightColor = System.Drawing.Color.Empty
        Me.lblTaskName4.LineColor = System.Drawing.Color.Empty
        Me.lblTaskName4.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTaskName4.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTaskName4.Location = New System.Drawing.Point(62, 10)
        Me.lblTaskName4.Name = "lblTaskName4"
        Me.lblTaskName4.OutlineColor = System.Drawing.Color.Empty
        Me.lblTaskName4.ShadowColor = System.Drawing.Color.Empty
        Me.lblTaskName4.Size = New System.Drawing.Size(280, 20)
        Me.lblTaskName4.TabIndex = 2
        Me.lblTaskName4.Text = "Write Q2 release notes"
        Me.lblTaskName4.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTaskName4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTaskName4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTaskName4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTaskName4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'barProgress4
        '
        Me.barProgress4.BackColor = System.Drawing.Color.Transparent
        Me.barProgress4.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.barProgress4.BarGradientColor = System.Drawing.Color.Empty
        Me.barProgress4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.barProgress4.BorderRadius = 3
        Me.barProgress4.BufferColor = System.Drawing.Color.Empty
        Me.barProgress4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.barProgress4.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.barProgress4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.barProgress4.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.barProgress4.Location = New System.Drawing.Point(62, 36)
        Me.barProgress4.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.barProgress4.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.barProgress4.Name = "barProgress4"
        Me.barProgress4.Size = New System.Drawing.Size(220, 6)
        Me.barProgress4.TabIndex = 3
        Me.barProgress4.TextColorOnBar = System.Drawing.Color.White
        Me.barProgress4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.barProgress4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.barProgress4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.barProgress4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.barProgress4.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.barProgress4.Value = 100.0!
        '
        'pillStatus4
        '
        Me.pillStatus4.BackColor = System.Drawing.Color.Transparent
        Me.pillStatus4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.pillStatus4.BorderRadius = 999
        Me.pillStatus4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pillStatus4.CloseColor = System.Drawing.Color.Empty
        Me.pillStatus4.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pillStatus4.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pillStatus4.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.pillStatus4.FillColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.pillStatus4.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.pillStatus4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pillStatus4.HoverColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.pillStatus4.ImageSize = 18
        Me.pillStatus4.ImageSpacing = 6
        Me.pillStatus4.Location = New System.Drawing.Point(330, 20)
        Me.pillStatus4.Name = "pillStatus4"
        Me.pillStatus4.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pillStatus4.Selected = True
        Me.pillStatus4.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.pillStatus4.SelectedTextColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.pillStatus4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pillStatus4.Size = New System.Drawing.Size(78, 24)
        Me.pillStatus4.TabIndex = 4
        Me.pillStatus4.Text = "Done"
        Me.pillStatus4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pillStatus4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pillStatus4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pillStatus4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'avTask4_0
        '
        Me.avTask4_0.BackColor = System.Drawing.Color.Transparent
        Me.avTask4_0.BadgeBorderColor = System.Drawing.Color.White
        Me.avTask4_0.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avTask4_0.BadgeTextColor = System.Drawing.Color.White
        Me.avTask4_0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avTask4_0.BorderRadius = 9999
        Me.avTask4_0.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avTask4_0.CheckedRingColor = System.Drawing.Color.Empty
        Me.avTask4_0.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avTask4_0.Circular = True
        Me.avTask4_0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avTask4_0.ClipImage = True
        Me.avTask4_0.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avTask4_0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avTask4_0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avTask4_0.FillColor = System.Drawing.Color.Transparent
        Me.avTask4_0.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.avTask4_0.ForeColor = System.Drawing.Color.White
        Me.avTask4_0.HoverColor = System.Drawing.Color.Transparent
        Me.avTask4_0.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask4_0.HoverRingColor = System.Drawing.Color.Empty
        Me.avTask4_0.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avTask4_0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avTask4_0.ImagePadding = 0
        Me.avTask4_0.Location = New System.Drawing.Point(470, 19)
        Me.avTask4_0.Name = "avTask4_0"
        Me.avTask4_0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask4_0.PressedColor = System.Drawing.Color.Transparent
        Me.avTask4_0.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask4_0.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avTask4_0.RingColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.avTask4_0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.avTask4_0.RingThickness = 2
        Me.avTask4_0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask4_0.Size = New System.Drawing.Size(26, 26)
        Me.avTask4_0.TabIndex = 5
        Me.avTask4_0.Text = "A"
        Me.avTask4_0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask4_0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avTask4_0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avTask4_0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'avTask4_1
        '
        Me.avTask4_1.BackColor = System.Drawing.Color.Transparent
        Me.avTask4_1.BadgeBorderColor = System.Drawing.Color.White
        Me.avTask4_1.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avTask4_1.BadgeTextColor = System.Drawing.Color.White
        Me.avTask4_1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avTask4_1.BorderRadius = 9999
        Me.avTask4_1.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avTask4_1.CheckedRingColor = System.Drawing.Color.Empty
        Me.avTask4_1.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avTask4_1.Circular = True
        Me.avTask4_1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avTask4_1.ClipImage = True
        Me.avTask4_1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avTask4_1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avTask4_1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avTask4_1.FillColor = System.Drawing.Color.Transparent
        Me.avTask4_1.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.avTask4_1.ForeColor = System.Drawing.Color.White
        Me.avTask4_1.HoverColor = System.Drawing.Color.Transparent
        Me.avTask4_1.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask4_1.HoverRingColor = System.Drawing.Color.Empty
        Me.avTask4_1.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avTask4_1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avTask4_1.ImagePadding = 0
        Me.avTask4_1.Location = New System.Drawing.Point(490, 19)
        Me.avTask4_1.Name = "avTask4_1"
        Me.avTask4_1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask4_1.PressedColor = System.Drawing.Color.Transparent
        Me.avTask4_1.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask4_1.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avTask4_1.RingColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.avTask4_1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(21, Byte), Integer))
        Me.avTask4_1.RingThickness = 2
        Me.avTask4_1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask4_1.Size = New System.Drawing.Size(26, 26)
        Me.avTask4_1.TabIndex = 6
        Me.avTask4_1.Text = "B"
        Me.avTask4_1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask4_1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avTask4_1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avTask4_1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblDue4
        '
        Me.lblDue4.AnimationColor = System.Drawing.Color.Empty
        Me.lblDue4.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDue4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDue4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDue4.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDue4.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblDue4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblDue4.GlowColor = System.Drawing.Color.Empty
        Me.lblDue4.HighlightColor = System.Drawing.Color.Empty
        Me.lblDue4.LineColor = System.Drawing.Color.Empty
        Me.lblDue4.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDue4.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDue4.Location = New System.Drawing.Point(600, 23)
        Me.lblDue4.Name = "lblDue4"
        Me.lblDue4.OutlineColor = System.Drawing.Color.Empty
        Me.lblDue4.ShadowColor = System.Drawing.Color.Empty
        Me.lblDue4.Size = New System.Drawing.Size(60, 18)
        Me.lblDue4.TabIndex = 7
        Me.lblDue4.Text = "Apr 5"
        Me.lblDue4.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDue4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDue4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDue4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDue4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'task5
        '
        Me.task5.BackColor = System.Drawing.Color.Transparent
        Me.task5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.task5.BorderGradientColor = System.Drawing.Color.Empty
        Me.task5.BorderRadius = 12
        Me.task5.Controls.Add(Me.accentTask5)
        Me.task5.Controls.Add(Me.chkTask5)
        Me.task5.Controls.Add(Me.lblTaskName5)
        Me.task5.Controls.Add(Me.barProgress5)
        Me.task5.Controls.Add(Me.pillStatus5)
        Me.task5.Controls.Add(Me.avTask5_0)
        Me.task5.Controls.Add(Me.avTask5_1)
        Me.task5.Controls.Add(Me.lblDue5)
        Me.task5.Elevation = 1
        Me.task5.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.task5.FillGradientColor = System.Drawing.Color.Empty
        Me.task5.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.task5.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.task5.Location = New System.Drawing.Point(20, 480)
        Me.task5.Name = "task5"
        Me.task5.Padding = New System.Windows.Forms.Padding(6)
        Me.task5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.task5.ShadowOffsetY = 2
        Me.task5.ShadowSize = 4
        Me.task5.ShowShadow = True
        Me.task5.Size = New System.Drawing.Size(776, 64)
        Me.task5.TabIndex = 25
        '
        'accentTask5
        '
        Me.accentTask5.BackColor = System.Drawing.Color.Transparent
        Me.accentTask5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.accentTask5.BorderGradientColor = System.Drawing.Color.Empty
        Me.accentTask5.BorderRadius = 0
        Me.accentTask5.BorderThickness = 0
        Me.accentTask5.FillColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.accentTask5.FillGradientColor = System.Drawing.Color.Empty
        Me.accentTask5.HoverBorderColor = System.Drawing.Color.Empty
        Me.accentTask5.HoverFillColor = System.Drawing.Color.Empty
        Me.accentTask5.Location = New System.Drawing.Point(0, 0)
        Me.accentTask5.Name = "accentTask5"
        Me.accentTask5.Padding = New System.Windows.Forms.Padding(6)
        Me.accentTask5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.accentTask5.Size = New System.Drawing.Size(8, 64)
        Me.accentTask5.TabIndex = 0
        '
        'chkTask5
        '
        Me.chkTask5.BackColor = System.Drawing.Color.Transparent
        Me.chkTask5.BadgeBorderColor = System.Drawing.Color.White
        Me.chkTask5.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.chkTask5.BadgeTextColor = System.Drawing.Color.White
        Me.chkTask5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chkTask5.BorderRadius = 9999
        Me.chkTask5.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.chkTask5.CheckedRingColor = System.Drawing.Color.Empty
        Me.chkTask5.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.chkTask5.CheckOnClick = True
        Me.chkTask5.Circular = True
        Me.chkTask5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chkTask5.ClipImage = True
        Me.chkTask5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.chkTask5.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chkTask5.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chkTask5.FillColor = System.Drawing.Color.Transparent
        Me.chkTask5.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.chkTask5.ForeColor = System.Drawing.Color.White
        Me.chkTask5.HoverColor = System.Drawing.Color.Transparent
        Me.chkTask5.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chkTask5.HoverRingColor = System.Drawing.Color.Empty
        Me.chkTask5.HoverRingColor2 = System.Drawing.Color.Empty
        Me.chkTask5.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.chkTask5.ImagePadding = 0
        Me.chkTask5.Location = New System.Drawing.Point(24, 20)
        Me.chkTask5.Name = "chkTask5"
        Me.chkTask5.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.chkTask5.PressedColor = System.Drawing.Color.Transparent
        Me.chkTask5.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chkTask5.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.chkTask5.RingColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.chkTask5.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.chkTask5.RingThickness = 2
        Me.chkTask5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chkTask5.Size = New System.Drawing.Size(24, 24)
        Me.chkTask5.TabIndex = 1
        Me.chkTask5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chkTask5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chkTask5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chkTask5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTaskName5
        '
        Me.lblTaskName5.AnimationColor = System.Drawing.Color.Empty
        Me.lblTaskName5.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTaskName5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTaskName5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTaskName5.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTaskName5.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblTaskName5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblTaskName5.GlowColor = System.Drawing.Color.Empty
        Me.lblTaskName5.HighlightColor = System.Drawing.Color.Empty
        Me.lblTaskName5.LineColor = System.Drawing.Color.Empty
        Me.lblTaskName5.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTaskName5.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTaskName5.Location = New System.Drawing.Point(62, 10)
        Me.lblTaskName5.Name = "lblTaskName5"
        Me.lblTaskName5.OutlineColor = System.Drawing.Color.Empty
        Me.lblTaskName5.ShadowColor = System.Drawing.Color.Empty
        Me.lblTaskName5.Size = New System.Drawing.Size(280, 20)
        Me.lblTaskName5.TabIndex = 2
        Me.lblTaskName5.Text = "Mobile nav redesign"
        Me.lblTaskName5.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTaskName5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTaskName5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTaskName5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTaskName5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'barProgress5
        '
        Me.barProgress5.BackColor = System.Drawing.Color.Transparent
        Me.barProgress5.BarColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.barProgress5.BarGradientColor = System.Drawing.Color.Empty
        Me.barProgress5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.barProgress5.BorderRadius = 3
        Me.barProgress5.BufferColor = System.Drawing.Color.Empty
        Me.barProgress5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.barProgress5.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.barProgress5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.barProgress5.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.barProgress5.Location = New System.Drawing.Point(62, 36)
        Me.barProgress5.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.barProgress5.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.barProgress5.Name = "barProgress5"
        Me.barProgress5.Size = New System.Drawing.Size(220, 6)
        Me.barProgress5.TabIndex = 3
        Me.barProgress5.TextColorOnBar = System.Drawing.Color.White
        Me.barProgress5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.barProgress5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.barProgress5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.barProgress5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.barProgress5.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.barProgress5.Value = 40.0!
        '
        'pillStatus5
        '
        Me.pillStatus5.BackColor = System.Drawing.Color.Transparent
        Me.pillStatus5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.pillStatus5.BorderRadius = 999
        Me.pillStatus5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pillStatus5.CloseColor = System.Drawing.Color.Empty
        Me.pillStatus5.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pillStatus5.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pillStatus5.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.pillStatus5.FillColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.pillStatus5.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.pillStatus5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pillStatus5.HoverColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.pillStatus5.ImageSize = 18
        Me.pillStatus5.ImageSpacing = 6
        Me.pillStatus5.Location = New System.Drawing.Point(330, 20)
        Me.pillStatus5.Name = "pillStatus5"
        Me.pillStatus5.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pillStatus5.Selected = True
        Me.pillStatus5.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pillStatus5.SelectedTextColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pillStatus5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pillStatus5.Size = New System.Drawing.Size(120, 24)
        Me.pillStatus5.TabIndex = 4
        Me.pillStatus5.Text = "In Progress"
        Me.pillStatus5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pillStatus5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pillStatus5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pillStatus5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'avTask5_0
        '
        Me.avTask5_0.BackColor = System.Drawing.Color.Transparent
        Me.avTask5_0.BadgeBorderColor = System.Drawing.Color.White
        Me.avTask5_0.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avTask5_0.BadgeTextColor = System.Drawing.Color.White
        Me.avTask5_0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avTask5_0.BorderRadius = 9999
        Me.avTask5_0.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avTask5_0.CheckedRingColor = System.Drawing.Color.Empty
        Me.avTask5_0.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avTask5_0.Circular = True
        Me.avTask5_0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avTask5_0.ClipImage = True
        Me.avTask5_0.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avTask5_0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avTask5_0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avTask5_0.FillColor = System.Drawing.Color.Transparent
        Me.avTask5_0.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.avTask5_0.ForeColor = System.Drawing.Color.White
        Me.avTask5_0.HoverColor = System.Drawing.Color.Transparent
        Me.avTask5_0.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask5_0.HoverRingColor = System.Drawing.Color.Empty
        Me.avTask5_0.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avTask5_0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avTask5_0.ImagePadding = 0
        Me.avTask5_0.Location = New System.Drawing.Point(470, 19)
        Me.avTask5_0.Name = "avTask5_0"
        Me.avTask5_0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask5_0.PressedColor = System.Drawing.Color.Transparent
        Me.avTask5_0.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask5_0.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avTask5_0.RingColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.avTask5_0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.avTask5_0.RingThickness = 2
        Me.avTask5_0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask5_0.Size = New System.Drawing.Size(26, 26)
        Me.avTask5_0.TabIndex = 5
        Me.avTask5_0.Text = "A"
        Me.avTask5_0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask5_0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avTask5_0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avTask5_0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'avTask5_1
        '
        Me.avTask5_1.BackColor = System.Drawing.Color.Transparent
        Me.avTask5_1.BadgeBorderColor = System.Drawing.Color.White
        Me.avTask5_1.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avTask5_1.BadgeTextColor = System.Drawing.Color.White
        Me.avTask5_1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avTask5_1.BorderRadius = 9999
        Me.avTask5_1.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avTask5_1.CheckedRingColor = System.Drawing.Color.Empty
        Me.avTask5_1.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avTask5_1.Circular = True
        Me.avTask5_1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avTask5_1.ClipImage = True
        Me.avTask5_1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avTask5_1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avTask5_1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avTask5_1.FillColor = System.Drawing.Color.Transparent
        Me.avTask5_1.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.avTask5_1.ForeColor = System.Drawing.Color.White
        Me.avTask5_1.HoverColor = System.Drawing.Color.Transparent
        Me.avTask5_1.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask5_1.HoverRingColor = System.Drawing.Color.Empty
        Me.avTask5_1.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avTask5_1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avTask5_1.ImagePadding = 0
        Me.avTask5_1.Location = New System.Drawing.Point(490, 19)
        Me.avTask5_1.Name = "avTask5_1"
        Me.avTask5_1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask5_1.PressedColor = System.Drawing.Color.Transparent
        Me.avTask5_1.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask5_1.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avTask5_1.RingColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.avTask5_1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.avTask5_1.RingThickness = 2
        Me.avTask5_1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask5_1.Size = New System.Drawing.Size(26, 26)
        Me.avTask5_1.TabIndex = 6
        Me.avTask5_1.Text = "B"
        Me.avTask5_1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask5_1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avTask5_1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avTask5_1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblDue5
        '
        Me.lblDue5.AnimationColor = System.Drawing.Color.Empty
        Me.lblDue5.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDue5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDue5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDue5.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDue5.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblDue5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblDue5.GlowColor = System.Drawing.Color.Empty
        Me.lblDue5.HighlightColor = System.Drawing.Color.Empty
        Me.lblDue5.LineColor = System.Drawing.Color.Empty
        Me.lblDue5.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDue5.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDue5.Location = New System.Drawing.Point(600, 23)
        Me.lblDue5.Name = "lblDue5"
        Me.lblDue5.OutlineColor = System.Drawing.Color.Empty
        Me.lblDue5.ShadowColor = System.Drawing.Color.Empty
        Me.lblDue5.Size = New System.Drawing.Size(60, 18)
        Me.lblDue5.TabIndex = 7
        Me.lblDue5.Text = "Apr 12"
        Me.lblDue5.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDue5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDue5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDue5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDue5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'task6
        '
        Me.task6.BackColor = System.Drawing.Color.Transparent
        Me.task6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.task6.BorderGradientColor = System.Drawing.Color.Empty
        Me.task6.BorderRadius = 12
        Me.task6.Controls.Add(Me.accentTask6)
        Me.task6.Controls.Add(Me.chkTask6)
        Me.task6.Controls.Add(Me.lblTaskName6)
        Me.task6.Controls.Add(Me.barProgress6)
        Me.task6.Controls.Add(Me.pillStatus6)
        Me.task6.Controls.Add(Me.avTask6_0)
        Me.task6.Controls.Add(Me.lblDue6)
        Me.task6.Elevation = 1
        Me.task6.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.task6.FillGradientColor = System.Drawing.Color.Empty
        Me.task6.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.task6.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.task6.Location = New System.Drawing.Point(20, 556)
        Me.task6.Name = "task6"
        Me.task6.Padding = New System.Windows.Forms.Padding(6)
        Me.task6.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.task6.ShadowOffsetY = 2
        Me.task6.ShadowSize = 4
        Me.task6.ShowShadow = True
        Me.task6.Size = New System.Drawing.Size(776, 64)
        Me.task6.TabIndex = 26
        '
        'accentTask6
        '
        Me.accentTask6.BackColor = System.Drawing.Color.Transparent
        Me.accentTask6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.accentTask6.BorderGradientColor = System.Drawing.Color.Empty
        Me.accentTask6.BorderRadius = 0
        Me.accentTask6.BorderThickness = 0
        Me.accentTask6.FillColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.accentTask6.FillGradientColor = System.Drawing.Color.Empty
        Me.accentTask6.HoverBorderColor = System.Drawing.Color.Empty
        Me.accentTask6.HoverFillColor = System.Drawing.Color.Empty
        Me.accentTask6.Location = New System.Drawing.Point(0, 0)
        Me.accentTask6.Name = "accentTask6"
        Me.accentTask6.Padding = New System.Windows.Forms.Padding(6)
        Me.accentTask6.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.accentTask6.Size = New System.Drawing.Size(8, 64)
        Me.accentTask6.TabIndex = 0
        '
        'chkTask6
        '
        Me.chkTask6.BackColor = System.Drawing.Color.Transparent
        Me.chkTask6.BadgeBorderColor = System.Drawing.Color.White
        Me.chkTask6.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.chkTask6.BadgeTextColor = System.Drawing.Color.White
        Me.chkTask6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chkTask6.BorderRadius = 9999
        Me.chkTask6.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.chkTask6.CheckedRingColor = System.Drawing.Color.Empty
        Me.chkTask6.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.chkTask6.CheckOnClick = True
        Me.chkTask6.Circular = True
        Me.chkTask6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chkTask6.ClipImage = True
        Me.chkTask6.Cursor = System.Windows.Forms.Cursors.Hand
        Me.chkTask6.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chkTask6.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chkTask6.FillColor = System.Drawing.Color.Transparent
        Me.chkTask6.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.chkTask6.ForeColor = System.Drawing.Color.White
        Me.chkTask6.HoverColor = System.Drawing.Color.Transparent
        Me.chkTask6.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chkTask6.HoverRingColor = System.Drawing.Color.Empty
        Me.chkTask6.HoverRingColor2 = System.Drawing.Color.Empty
        Me.chkTask6.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.chkTask6.ImagePadding = 0
        Me.chkTask6.Location = New System.Drawing.Point(24, 20)
        Me.chkTask6.Name = "chkTask6"
        Me.chkTask6.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.chkTask6.PressedColor = System.Drawing.Color.Transparent
        Me.chkTask6.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chkTask6.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.chkTask6.RingColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.chkTask6.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.chkTask6.RingThickness = 2
        Me.chkTask6.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chkTask6.Size = New System.Drawing.Size(24, 24)
        Me.chkTask6.TabIndex = 1
        Me.chkTask6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chkTask6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chkTask6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chkTask6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTaskName6
        '
        Me.lblTaskName6.AnimationColor = System.Drawing.Color.Empty
        Me.lblTaskName6.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTaskName6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTaskName6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTaskName6.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTaskName6.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblTaskName6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblTaskName6.GlowColor = System.Drawing.Color.Empty
        Me.lblTaskName6.HighlightColor = System.Drawing.Color.Empty
        Me.lblTaskName6.LineColor = System.Drawing.Color.Empty
        Me.lblTaskName6.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTaskName6.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTaskName6.Location = New System.Drawing.Point(62, 10)
        Me.lblTaskName6.Name = "lblTaskName6"
        Me.lblTaskName6.OutlineColor = System.Drawing.Color.Empty
        Me.lblTaskName6.ShadowColor = System.Drawing.Color.Empty
        Me.lblTaskName6.Size = New System.Drawing.Size(280, 20)
        Me.lblTaskName6.TabIndex = 2
        Me.lblTaskName6.Text = "Collapsible threads spec"
        Me.lblTaskName6.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTaskName6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTaskName6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTaskName6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTaskName6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'barProgress6
        '
        Me.barProgress6.BackColor = System.Drawing.Color.Transparent
        Me.barProgress6.BarColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.barProgress6.BarGradientColor = System.Drawing.Color.Empty
        Me.barProgress6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.barProgress6.BorderRadius = 3
        Me.barProgress6.BufferColor = System.Drawing.Color.Empty
        Me.barProgress6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.barProgress6.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.barProgress6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.barProgress6.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.barProgress6.Location = New System.Drawing.Point(62, 36)
        Me.barProgress6.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.barProgress6.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.barProgress6.Name = "barProgress6"
        Me.barProgress6.Size = New System.Drawing.Size(220, 6)
        Me.barProgress6.TabIndex = 3
        Me.barProgress6.TextColorOnBar = System.Drawing.Color.White
        Me.barProgress6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.barProgress6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.barProgress6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.barProgress6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.barProgress6.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        '
        'pillStatus6
        '
        Me.pillStatus6.BackColor = System.Drawing.Color.Transparent
        Me.pillStatus6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.pillStatus6.BorderRadius = 999
        Me.pillStatus6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pillStatus6.CloseColor = System.Drawing.Color.Empty
        Me.pillStatus6.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pillStatus6.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pillStatus6.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.pillStatus6.FillColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.pillStatus6.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.pillStatus6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pillStatus6.HoverColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.pillStatus6.ImageSize = 18
        Me.pillStatus6.ImageSpacing = 6
        Me.pillStatus6.Location = New System.Drawing.Point(330, 20)
        Me.pillStatus6.Name = "pillStatus6"
        Me.pillStatus6.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pillStatus6.Selected = True
        Me.pillStatus6.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.pillStatus6.SelectedTextColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.pillStatus6.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pillStatus6.Size = New System.Drawing.Size(84, 24)
        Me.pillStatus6.TabIndex = 4
        Me.pillStatus6.Text = "To Do"
        Me.pillStatus6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pillStatus6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pillStatus6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pillStatus6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'avTask6_0
        '
        Me.avTask6_0.BackColor = System.Drawing.Color.Transparent
        Me.avTask6_0.BadgeBorderColor = System.Drawing.Color.White
        Me.avTask6_0.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avTask6_0.BadgeTextColor = System.Drawing.Color.White
        Me.avTask6_0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.avTask6_0.BorderRadius = 9999
        Me.avTask6_0.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.avTask6_0.CheckedRingColor = System.Drawing.Color.Empty
        Me.avTask6_0.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.avTask6_0.Circular = True
        Me.avTask6_0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.avTask6_0.ClipImage = True
        Me.avTask6_0.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avTask6_0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.avTask6_0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.avTask6_0.FillColor = System.Drawing.Color.Transparent
        Me.avTask6_0.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.avTask6_0.ForeColor = System.Drawing.Color.White
        Me.avTask6_0.HoverColor = System.Drawing.Color.Transparent
        Me.avTask6_0.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask6_0.HoverRingColor = System.Drawing.Color.Empty
        Me.avTask6_0.HoverRingColor2 = System.Drawing.Color.Empty
        Me.avTask6_0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avTask6_0.ImagePadding = 0
        Me.avTask6_0.Location = New System.Drawing.Point(470, 19)
        Me.avTask6_0.Name = "avTask6_0"
        Me.avTask6_0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask6_0.PressedColor = System.Drawing.Color.Transparent
        Me.avTask6_0.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask6_0.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.avTask6_0.RingColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.avTask6_0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.avTask6_0.RingThickness = 2
        Me.avTask6_0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.avTask6_0.Size = New System.Drawing.Size(26, 26)
        Me.avTask6_0.TabIndex = 5
        Me.avTask6_0.Text = "A"
        Me.avTask6_0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask6_0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.avTask6_0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avTask6_0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblDue6
        '
        Me.lblDue6.AnimationColor = System.Drawing.Color.Empty
        Me.lblDue6.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDue6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDue6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDue6.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDue6.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblDue6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblDue6.GlowColor = System.Drawing.Color.Empty
        Me.lblDue6.HighlightColor = System.Drawing.Color.Empty
        Me.lblDue6.LineColor = System.Drawing.Color.Empty
        Me.lblDue6.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDue6.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDue6.Location = New System.Drawing.Point(600, 23)
        Me.lblDue6.Name = "lblDue6"
        Me.lblDue6.OutlineColor = System.Drawing.Color.Empty
        Me.lblDue6.ShadowColor = System.Drawing.Color.Empty
        Me.lblDue6.Size = New System.Drawing.Size(60, 18)
        Me.lblDue6.TabIndex = 6
        Me.lblDue6.Text = "Apr 16"
        Me.lblDue6.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDue6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDue6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDue6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDue6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rightPanel
        '
        Me.rightPanel.BackColor = System.Drawing.Color.Transparent
        Me.rightPanel.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rightPanel.BorderGradientColor = System.Drawing.Color.Empty
        Me.rightPanel.BorderRadius = 0
        Me.rightPanel.Controls.Add(Me.conn1)
        Me.rightPanel.Controls.Add(Me.conn2)
        Me.rightPanel.Controls.Add(Me.conn3)
        Me.rightPanel.Controls.Add(Me.conn4)
        Me.rightPanel.Controls.Add(Me.lblDetailsHdr)
        Me.rightPanel.Controls.Add(Me.btnCloseRight)
        Me.rightPanel.Controls.Add(Me.tabLinked)
        Me.rightPanel.Controls.Add(Me.tabRefs)
        Me.rightPanel.Controls.Add(Me.rchipStatus)
        Me.rightPanel.Controls.Add(Me.rchipAssignee)
        Me.rightPanel.Controls.Add(Me.rchipType)
        Me.rightPanel.Controls.Add(Me.sepRight1)
        Me.rightPanel.Controls.Add(Me.lblTodayHdr)
        Me.rightPanel.Controls.Add(Me.lblYesterdayHdr)
        Me.rightPanel.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.rightPanel.FillGradientColor = System.Drawing.Color.Empty
        Me.rightPanel.HoverBorderColor = System.Drawing.Color.Empty
        Me.rightPanel.HoverFillColor = System.Drawing.Color.Empty
        Me.rightPanel.Location = New System.Drawing.Point(1140, 64)
        Me.rightPanel.Name = "rightPanel"
        Me.rightPanel.Padding = New System.Windows.Forms.Padding(6)
        Me.rightPanel.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rightPanel.Size = New System.Drawing.Size(360, 836)
        Me.rightPanel.TabIndex = 4
        '
        'conn1
        '
        Me.conn1.BackColor = System.Drawing.Color.Transparent
        Me.conn1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.conn1.BorderGradientColor = System.Drawing.Color.Empty
        Me.conn1.BorderRadius = 12
        Me.conn1.Controls.Add(Me.dot1)
        Me.conn1.Controls.Add(Me.lblConnTitle1)
        Me.conn1.Controls.Add(Me.pillConn1)
        Me.conn1.Controls.Add(Me.lblConnSub1)
        Me.conn1.Controls.Add(Me.lblConnMeta1)
        Me.conn1.FillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.conn1.FillGradientColor = System.Drawing.Color.Empty
        Me.conn1.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.conn1.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.conn1.Location = New System.Drawing.Point(20, 166)
        Me.conn1.Name = "conn1"
        Me.conn1.Padding = New System.Windows.Forms.Padding(6)
        Me.conn1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.conn1.Size = New System.Drawing.Size(320, 80)
        Me.conn1.TabIndex = 0
        '
        'dot1
        '
        Me.dot1.BackColor = System.Drawing.Color.Transparent
        Me.dot1.BadgeBorderColor = System.Drawing.Color.White
        Me.dot1.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.dot1.BadgeTextColor = System.Drawing.Color.White
        Me.dot1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.dot1.BorderRadius = 9999
        Me.dot1.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.dot1.CheckedRingColor = System.Drawing.Color.Empty
        Me.dot1.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.dot1.Circular = True
        Me.dot1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.dot1.ClipImage = True
        Me.dot1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.dot1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.dot1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.dot1.FillColor = System.Drawing.Color.Transparent
        Me.dot1.Font = New System.Drawing.Font("Segoe UI", 6.0!)
        Me.dot1.ForeColor = System.Drawing.Color.White
        Me.dot1.HoverColor = System.Drawing.Color.Transparent
        Me.dot1.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dot1.HoverRingColor = System.Drawing.Color.Empty
        Me.dot1.HoverRingColor2 = System.Drawing.Color.Empty
        Me.dot1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.dot1.ImagePadding = 0
        Me.dot1.Location = New System.Drawing.Point(14, 14)
        Me.dot1.Name = "dot1"
        Me.dot1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.dot1.PressedColor = System.Drawing.Color.Transparent
        Me.dot1.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dot1.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.dot1.RingColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.dot1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.dot1.RingThickness = 0
        Me.dot1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dot1.Size = New System.Drawing.Size(14, 14)
        Me.dot1.TabIndex = 0
        Me.dot1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.dot1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.dot1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dot1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblConnTitle1
        '
        Me.lblConnTitle1.AnimationColor = System.Drawing.Color.Empty
        Me.lblConnTitle1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblConnTitle1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblConnTitle1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblConnTitle1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblConnTitle1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblConnTitle1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblConnTitle1.GlowColor = System.Drawing.Color.Empty
        Me.lblConnTitle1.HighlightColor = System.Drawing.Color.Empty
        Me.lblConnTitle1.LineColor = System.Drawing.Color.Empty
        Me.lblConnTitle1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblConnTitle1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblConnTitle1.Location = New System.Drawing.Point(38, 10)
        Me.lblConnTitle1.Name = "lblConnTitle1"
        Me.lblConnTitle1.OutlineColor = System.Drawing.Color.Empty
        Me.lblConnTitle1.ShadowColor = System.Drawing.Color.Empty
        Me.lblConnTitle1.Size = New System.Drawing.Size(190, 18)
        Me.lblConnTitle1.TabIndex = 1
        Me.lblConnTitle1.Text = "Login SSO Issues"
        Me.lblConnTitle1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblConnTitle1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblConnTitle1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblConnTitle1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblConnTitle1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pillConn1
        '
        Me.pillConn1.BackColor = System.Drawing.Color.Transparent
        Me.pillConn1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.pillConn1.BorderRadius = 6
        Me.pillConn1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pillConn1.CloseColor = System.Drawing.Color.Empty
        Me.pillConn1.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pillConn1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pillConn1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.pillConn1.FillColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.pillConn1.Font = New System.Drawing.Font("Segoe UI", 7.0!, System.Drawing.FontStyle.Bold)
        Me.pillConn1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pillConn1.HoverColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.pillConn1.ImageSize = 18
        Me.pillConn1.ImageSpacing = 6
        Me.pillConn1.Location = New System.Drawing.Point(230, 10)
        Me.pillConn1.Name = "pillConn1"
        Me.pillConn1.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pillConn1.Selected = True
        Me.pillConn1.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pillConn1.SelectedTextColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pillConn1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pillConn1.Size = New System.Drawing.Size(82, 20)
        Me.pillConn1.TabIndex = 2
        Me.pillConn1.Text = "ON HOLD"
        Me.pillConn1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pillConn1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pillConn1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pillConn1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblConnSub1
        '
        Me.lblConnSub1.AnimationColor = System.Drawing.Color.Empty
        Me.lblConnSub1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblConnSub1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblConnSub1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblConnSub1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblConnSub1.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblConnSub1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblConnSub1.GlowColor = System.Drawing.Color.Empty
        Me.lblConnSub1.HighlightColor = System.Drawing.Color.Empty
        Me.lblConnSub1.LineColor = System.Drawing.Color.Empty
        Me.lblConnSub1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblConnSub1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblConnSub1.Location = New System.Drawing.Point(38, 30)
        Me.lblConnSub1.Name = "lblConnSub1"
        Me.lblConnSub1.OutlineColor = System.Drawing.Color.Empty
        Me.lblConnSub1.ShadowColor = System.Drawing.Color.Empty
        Me.lblConnSub1.Size = New System.Drawing.Size(270, 16)
        Me.lblConnSub1.TabIndex = 3
        Me.lblConnSub1.Text = "Milestone in Bugs Product"
        Me.lblConnSub1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblConnSub1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblConnSub1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblConnSub1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblConnSub1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblConnMeta1
        '
        Me.lblConnMeta1.AnimationColor = System.Drawing.Color.Empty
        Me.lblConnMeta1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblConnMeta1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblConnMeta1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblConnMeta1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblConnMeta1.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.lblConnMeta1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.lblConnMeta1.GlowColor = System.Drawing.Color.Empty
        Me.lblConnMeta1.HighlightColor = System.Drawing.Color.Empty
        Me.lblConnMeta1.LineColor = System.Drawing.Color.Empty
        Me.lblConnMeta1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblConnMeta1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblConnMeta1.Location = New System.Drawing.Point(14, 54)
        Me.lblConnMeta1.Name = "lblConnMeta1"
        Me.lblConnMeta1.OutlineColor = System.Drawing.Color.Empty
        Me.lblConnMeta1.ShadowColor = System.Drawing.Color.Empty
        Me.lblConnMeta1.Size = New System.Drawing.Size(290, 16)
        Me.lblConnMeta1.TabIndex = 4
        Me.lblConnMeta1.Text = "Connected from Dean's Thread  ·  View message"
        Me.lblConnMeta1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblConnMeta1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblConnMeta1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblConnMeta1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblConnMeta1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'conn2
        '
        Me.conn2.BackColor = System.Drawing.Color.Transparent
        Me.conn2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.conn2.BorderGradientColor = System.Drawing.Color.Empty
        Me.conn2.BorderRadius = 12
        Me.conn2.Controls.Add(Me.dot2)
        Me.conn2.Controls.Add(Me.lblConnTitle2)
        Me.conn2.Controls.Add(Me.pillConn2)
        Me.conn2.Controls.Add(Me.lblConnSub2)
        Me.conn2.Controls.Add(Me.lblConnMeta2)
        Me.conn2.FillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.conn2.FillGradientColor = System.Drawing.Color.Empty
        Me.conn2.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.conn2.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.conn2.Location = New System.Drawing.Point(20, 256)
        Me.conn2.Name = "conn2"
        Me.conn2.Padding = New System.Windows.Forms.Padding(6)
        Me.conn2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.conn2.Size = New System.Drawing.Size(320, 80)
        Me.conn2.TabIndex = 1
        '
        'dot2
        '
        Me.dot2.BackColor = System.Drawing.Color.Transparent
        Me.dot2.BadgeBorderColor = System.Drawing.Color.White
        Me.dot2.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.dot2.BadgeTextColor = System.Drawing.Color.White
        Me.dot2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.dot2.BorderRadius = 9999
        Me.dot2.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.dot2.CheckedRingColor = System.Drawing.Color.Empty
        Me.dot2.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.dot2.Circular = True
        Me.dot2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.dot2.ClipImage = True
        Me.dot2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.dot2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.dot2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.dot2.FillColor = System.Drawing.Color.Transparent
        Me.dot2.Font = New System.Drawing.Font("Segoe UI", 6.0!)
        Me.dot2.ForeColor = System.Drawing.Color.White
        Me.dot2.HoverColor = System.Drawing.Color.Transparent
        Me.dot2.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dot2.HoverRingColor = System.Drawing.Color.Empty
        Me.dot2.HoverRingColor2 = System.Drawing.Color.Empty
        Me.dot2.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.dot2.ImagePadding = 0
        Me.dot2.Location = New System.Drawing.Point(14, 14)
        Me.dot2.Name = "dot2"
        Me.dot2.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.dot2.PressedColor = System.Drawing.Color.Transparent
        Me.dot2.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dot2.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.dot2.RingColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.dot2.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.dot2.RingThickness = 0
        Me.dot2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dot2.Size = New System.Drawing.Size(14, 14)
        Me.dot2.TabIndex = 0
        Me.dot2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.dot2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.dot2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dot2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblConnTitle2
        '
        Me.lblConnTitle2.AnimationColor = System.Drawing.Color.Empty
        Me.lblConnTitle2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblConnTitle2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblConnTitle2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblConnTitle2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblConnTitle2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblConnTitle2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblConnTitle2.GlowColor = System.Drawing.Color.Empty
        Me.lblConnTitle2.HighlightColor = System.Drawing.Color.Empty
        Me.lblConnTitle2.LineColor = System.Drawing.Color.Empty
        Me.lblConnTitle2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblConnTitle2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblConnTitle2.Location = New System.Drawing.Point(38, 10)
        Me.lblConnTitle2.Name = "lblConnTitle2"
        Me.lblConnTitle2.OutlineColor = System.Drawing.Color.Empty
        Me.lblConnTitle2.ShadowColor = System.Drawing.Color.Empty
        Me.lblConnTitle2.Size = New System.Drawing.Size(190, 18)
        Me.lblConnTitle2.TabIndex = 1
        Me.lblConnTitle2.Text = "E30A – Errors"
        Me.lblConnTitle2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblConnTitle2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblConnTitle2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblConnTitle2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblConnTitle2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pillConn2
        '
        Me.pillConn2.BackColor = System.Drawing.Color.Transparent
        Me.pillConn2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.pillConn2.BorderRadius = 6
        Me.pillConn2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pillConn2.CloseColor = System.Drawing.Color.Empty
        Me.pillConn2.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pillConn2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pillConn2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.pillConn2.FillColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.pillConn2.Font = New System.Drawing.Font("Segoe UI", 7.0!, System.Drawing.FontStyle.Bold)
        Me.pillConn2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pillConn2.HoverColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.pillConn2.ImageSize = 18
        Me.pillConn2.ImageSpacing = 6
        Me.pillConn2.Location = New System.Drawing.Point(230, 10)
        Me.pillConn2.Name = "pillConn2"
        Me.pillConn2.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pillConn2.Selected = True
        Me.pillConn2.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.pillConn2.SelectedTextColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.pillConn2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pillConn2.Size = New System.Drawing.Size(82, 20)
        Me.pillConn2.TabIndex = 2
        Me.pillConn2.Text = "TESTING"
        Me.pillConn2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pillConn2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pillConn2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pillConn2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblConnSub2
        '
        Me.lblConnSub2.AnimationColor = System.Drawing.Color.Empty
        Me.lblConnSub2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblConnSub2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblConnSub2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblConnSub2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblConnSub2.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblConnSub2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblConnSub2.GlowColor = System.Drawing.Color.Empty
        Me.lblConnSub2.HighlightColor = System.Drawing.Color.Empty
        Me.lblConnSub2.LineColor = System.Drawing.Color.Empty
        Me.lblConnSub2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblConnSub2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblConnSub2.Location = New System.Drawing.Point(38, 30)
        Me.lblConnSub2.Name = "lblConnSub2"
        Me.lblConnSub2.OutlineColor = System.Drawing.Color.Empty
        Me.lblConnSub2.ShadowColor = System.Drawing.Color.Empty
        Me.lblConnSub2.Size = New System.Drawing.Size(270, 16)
        Me.lblConnSub2.TabIndex = 3
        Me.lblConnSub2.Text = "Task in Core – Bugs"
        Me.lblConnSub2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblConnSub2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblConnSub2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblConnSub2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblConnSub2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblConnMeta2
        '
        Me.lblConnMeta2.AnimationColor = System.Drawing.Color.Empty
        Me.lblConnMeta2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblConnMeta2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblConnMeta2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblConnMeta2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblConnMeta2.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.lblConnMeta2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.lblConnMeta2.GlowColor = System.Drawing.Color.Empty
        Me.lblConnMeta2.HighlightColor = System.Drawing.Color.Empty
        Me.lblConnMeta2.LineColor = System.Drawing.Color.Empty
        Me.lblConnMeta2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblConnMeta2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblConnMeta2.Location = New System.Drawing.Point(14, 54)
        Me.lblConnMeta2.Name = "lblConnMeta2"
        Me.lblConnMeta2.OutlineColor = System.Drawing.Color.Empty
        Me.lblConnMeta2.ShadowColor = System.Drawing.Color.Empty
        Me.lblConnMeta2.Size = New System.Drawing.Size(290, 16)
        Me.lblConnMeta2.TabIndex = 4
        Me.lblConnMeta2.Text = "Connected from Zeb's Thread  ·  View message"
        Me.lblConnMeta2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblConnMeta2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblConnMeta2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblConnMeta2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblConnMeta2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'conn3
        '
        Me.conn3.BackColor = System.Drawing.Color.Transparent
        Me.conn3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.conn3.BorderGradientColor = System.Drawing.Color.Empty
        Me.conn3.BorderRadius = 12
        Me.conn3.Controls.Add(Me.dot3)
        Me.conn3.Controls.Add(Me.lblConnTitle3)
        Me.conn3.Controls.Add(Me.pillConn3)
        Me.conn3.Controls.Add(Me.lblConnSub3)
        Me.conn3.Controls.Add(Me.lblConnMeta3)
        Me.conn3.FillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.conn3.FillGradientColor = System.Drawing.Color.Empty
        Me.conn3.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.conn3.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.conn3.Location = New System.Drawing.Point(20, 378)
        Me.conn3.Name = "conn3"
        Me.conn3.Padding = New System.Windows.Forms.Padding(6)
        Me.conn3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.conn3.Size = New System.Drawing.Size(320, 80)
        Me.conn3.TabIndex = 2
        '
        'dot3
        '
        Me.dot3.BackColor = System.Drawing.Color.Transparent
        Me.dot3.BadgeBorderColor = System.Drawing.Color.White
        Me.dot3.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.dot3.BadgeTextColor = System.Drawing.Color.White
        Me.dot3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.dot3.BorderRadius = 9999
        Me.dot3.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.dot3.CheckedRingColor = System.Drawing.Color.Empty
        Me.dot3.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.dot3.Circular = True
        Me.dot3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.dot3.ClipImage = True
        Me.dot3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.dot3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.dot3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.dot3.FillColor = System.Drawing.Color.Transparent
        Me.dot3.Font = New System.Drawing.Font("Segoe UI", 6.0!)
        Me.dot3.ForeColor = System.Drawing.Color.White
        Me.dot3.HoverColor = System.Drawing.Color.Transparent
        Me.dot3.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dot3.HoverRingColor = System.Drawing.Color.Empty
        Me.dot3.HoverRingColor2 = System.Drawing.Color.Empty
        Me.dot3.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.dot3.ImagePadding = 0
        Me.dot3.Location = New System.Drawing.Point(14, 14)
        Me.dot3.Name = "dot3"
        Me.dot3.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dot3.PressedColor = System.Drawing.Color.Transparent
        Me.dot3.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dot3.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.dot3.RingColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dot3.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dot3.RingThickness = 0
        Me.dot3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dot3.Size = New System.Drawing.Size(14, 14)
        Me.dot3.TabIndex = 0
        Me.dot3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.dot3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.dot3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dot3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblConnTitle3
        '
        Me.lblConnTitle3.AnimationColor = System.Drawing.Color.Empty
        Me.lblConnTitle3.BackGradientColor = System.Drawing.Color.Empty
        Me.lblConnTitle3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblConnTitle3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblConnTitle3.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblConnTitle3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblConnTitle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblConnTitle3.GlowColor = System.Drawing.Color.Empty
        Me.lblConnTitle3.HighlightColor = System.Drawing.Color.Empty
        Me.lblConnTitle3.LineColor = System.Drawing.Color.Empty
        Me.lblConnTitle3.LineGradientColor = System.Drawing.Color.Empty
        Me.lblConnTitle3.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblConnTitle3.Location = New System.Drawing.Point(38, 10)
        Me.lblConnTitle3.Name = "lblConnTitle3"
        Me.lblConnTitle3.OutlineColor = System.Drawing.Color.Empty
        Me.lblConnTitle3.ShadowColor = System.Drawing.Color.Empty
        Me.lblConnTitle3.Size = New System.Drawing.Size(190, 18)
        Me.lblConnTitle3.TabIndex = 1
        Me.lblConnTitle3.Text = "Mobile Okta SSO Failing"
        Me.lblConnTitle3.TextGradientColor = System.Drawing.Color.Empty
        Me.lblConnTitle3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblConnTitle3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblConnTitle3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblConnTitle3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pillConn3
        '
        Me.pillConn3.BackColor = System.Drawing.Color.Transparent
        Me.pillConn3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.pillConn3.BorderRadius = 6
        Me.pillConn3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pillConn3.CloseColor = System.Drawing.Color.Empty
        Me.pillConn3.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pillConn3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pillConn3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.pillConn3.FillColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.pillConn3.Font = New System.Drawing.Font("Segoe UI", 7.0!, System.Drawing.FontStyle.Bold)
        Me.pillConn3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pillConn3.HoverColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.pillConn3.ImageSize = 18
        Me.pillConn3.ImageSpacing = 6
        Me.pillConn3.Location = New System.Drawing.Point(230, 10)
        Me.pillConn3.Name = "pillConn3"
        Me.pillConn3.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pillConn3.Selected = True
        Me.pillConn3.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.pillConn3.SelectedTextColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.pillConn3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pillConn3.Size = New System.Drawing.Size(82, 20)
        Me.pillConn3.TabIndex = 2
        Me.pillConn3.Text = "BACKLOG"
        Me.pillConn3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pillConn3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pillConn3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pillConn3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblConnSub3
        '
        Me.lblConnSub3.AnimationColor = System.Drawing.Color.Empty
        Me.lblConnSub3.BackGradientColor = System.Drawing.Color.Empty
        Me.lblConnSub3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblConnSub3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblConnSub3.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblConnSub3.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblConnSub3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblConnSub3.GlowColor = System.Drawing.Color.Empty
        Me.lblConnSub3.HighlightColor = System.Drawing.Color.Empty
        Me.lblConnSub3.LineColor = System.Drawing.Color.Empty
        Me.lblConnSub3.LineGradientColor = System.Drawing.Color.Empty
        Me.lblConnSub3.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblConnSub3.Location = New System.Drawing.Point(38, 30)
        Me.lblConnSub3.Name = "lblConnSub3"
        Me.lblConnSub3.OutlineColor = System.Drawing.Color.Empty
        Me.lblConnSub3.ShadowColor = System.Drawing.Color.Empty
        Me.lblConnSub3.Size = New System.Drawing.Size(270, 16)
        Me.lblConnSub3.TabIndex = 3
        Me.lblConnSub3.Text = "Task in Mobile"
        Me.lblConnSub3.TextGradientColor = System.Drawing.Color.Empty
        Me.lblConnSub3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblConnSub3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblConnSub3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblConnSub3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblConnMeta3
        '
        Me.lblConnMeta3.AnimationColor = System.Drawing.Color.Empty
        Me.lblConnMeta3.BackGradientColor = System.Drawing.Color.Empty
        Me.lblConnMeta3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblConnMeta3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblConnMeta3.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblConnMeta3.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.lblConnMeta3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.lblConnMeta3.GlowColor = System.Drawing.Color.Empty
        Me.lblConnMeta3.HighlightColor = System.Drawing.Color.Empty
        Me.lblConnMeta3.LineColor = System.Drawing.Color.Empty
        Me.lblConnMeta3.LineGradientColor = System.Drawing.Color.Empty
        Me.lblConnMeta3.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblConnMeta3.Location = New System.Drawing.Point(14, 54)
        Me.lblConnMeta3.Name = "lblConnMeta3"
        Me.lblConnMeta3.OutlineColor = System.Drawing.Color.Empty
        Me.lblConnMeta3.ShadowColor = System.Drawing.Color.Empty
        Me.lblConnMeta3.Size = New System.Drawing.Size(290, 16)
        Me.lblConnMeta3.TabIndex = 4
        Me.lblConnMeta3.Text = "Connected from Dean's Thread  ·  View message"
        Me.lblConnMeta3.TextGradientColor = System.Drawing.Color.Empty
        Me.lblConnMeta3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblConnMeta3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblConnMeta3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblConnMeta3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'conn4
        '
        Me.conn4.BackColor = System.Drawing.Color.Transparent
        Me.conn4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.conn4.BorderGradientColor = System.Drawing.Color.Empty
        Me.conn4.BorderRadius = 12
        Me.conn4.Controls.Add(Me.dot4)
        Me.conn4.Controls.Add(Me.lblConnTitle4)
        Me.conn4.Controls.Add(Me.pillConn4)
        Me.conn4.Controls.Add(Me.lblConnSub4)
        Me.conn4.Controls.Add(Me.lblConnMeta4)
        Me.conn4.FillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.conn4.FillGradientColor = System.Drawing.Color.Empty
        Me.conn4.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.conn4.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.conn4.Location = New System.Drawing.Point(20, 468)
        Me.conn4.Name = "conn4"
        Me.conn4.Padding = New System.Windows.Forms.Padding(6)
        Me.conn4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.conn4.Size = New System.Drawing.Size(320, 80)
        Me.conn4.TabIndex = 3
        '
        'dot4
        '
        Me.dot4.BackColor = System.Drawing.Color.Transparent
        Me.dot4.BadgeBorderColor = System.Drawing.Color.White
        Me.dot4.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.dot4.BadgeTextColor = System.Drawing.Color.White
        Me.dot4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.dot4.BorderRadius = 9999
        Me.dot4.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.dot4.CheckedRingColor = System.Drawing.Color.Empty
        Me.dot4.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.dot4.Circular = True
        Me.dot4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.dot4.ClipImage = True
        Me.dot4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.dot4.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.dot4.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.dot4.FillColor = System.Drawing.Color.Transparent
        Me.dot4.Font = New System.Drawing.Font("Segoe UI", 6.0!)
        Me.dot4.ForeColor = System.Drawing.Color.White
        Me.dot4.HoverColor = System.Drawing.Color.Transparent
        Me.dot4.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dot4.HoverRingColor = System.Drawing.Color.Empty
        Me.dot4.HoverRingColor2 = System.Drawing.Color.Empty
        Me.dot4.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.dot4.ImagePadding = 0
        Me.dot4.Location = New System.Drawing.Point(14, 14)
        Me.dot4.Name = "dot4"
        Me.dot4.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.dot4.PressedColor = System.Drawing.Color.Transparent
        Me.dot4.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dot4.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.dot4.RingColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.dot4.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.dot4.RingThickness = 0
        Me.dot4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.dot4.Size = New System.Drawing.Size(14, 14)
        Me.dot4.TabIndex = 0
        Me.dot4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.dot4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.dot4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dot4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblConnTitle4
        '
        Me.lblConnTitle4.AnimationColor = System.Drawing.Color.Empty
        Me.lblConnTitle4.BackGradientColor = System.Drawing.Color.Empty
        Me.lblConnTitle4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblConnTitle4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblConnTitle4.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblConnTitle4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblConnTitle4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblConnTitle4.GlowColor = System.Drawing.Color.Empty
        Me.lblConnTitle4.HighlightColor = System.Drawing.Color.Empty
        Me.lblConnTitle4.LineColor = System.Drawing.Color.Empty
        Me.lblConnTitle4.LineGradientColor = System.Drawing.Color.Empty
        Me.lblConnTitle4.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblConnTitle4.Location = New System.Drawing.Point(38, 10)
        Me.lblConnTitle4.Name = "lblConnTitle4"
        Me.lblConnTitle4.OutlineColor = System.Drawing.Color.Empty
        Me.lblConnTitle4.ShadowColor = System.Drawing.Color.Empty
        Me.lblConnTitle4.Size = New System.Drawing.Size(190, 18)
        Me.lblConnTitle4.TabIndex = 1
        Me.lblConnTitle4.Text = "Login SSO Issues"
        Me.lblConnTitle4.TextGradientColor = System.Drawing.Color.Empty
        Me.lblConnTitle4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblConnTitle4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblConnTitle4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblConnTitle4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pillConn4
        '
        Me.pillConn4.BackColor = System.Drawing.Color.Transparent
        Me.pillConn4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.pillConn4.BorderRadius = 6
        Me.pillConn4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pillConn4.CloseColor = System.Drawing.Color.Empty
        Me.pillConn4.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pillConn4.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pillConn4.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.pillConn4.FillColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.pillConn4.Font = New System.Drawing.Font("Segoe UI", 7.0!, System.Drawing.FontStyle.Bold)
        Me.pillConn4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pillConn4.HoverColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.pillConn4.ImageSize = 18
        Me.pillConn4.ImageSpacing = 6
        Me.pillConn4.Location = New System.Drawing.Point(230, 10)
        Me.pillConn4.Name = "pillConn4"
        Me.pillConn4.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pillConn4.Selected = True
        Me.pillConn4.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.pillConn4.SelectedTextColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.pillConn4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pillConn4.Size = New System.Drawing.Size(100, 20)
        Me.pillConn4.TabIndex = 2
        Me.pillConn4.Text = "DEBUG MODE"
        Me.pillConn4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pillConn4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pillConn4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pillConn4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblConnSub4
        '
        Me.lblConnSub4.AnimationColor = System.Drawing.Color.Empty
        Me.lblConnSub4.BackGradientColor = System.Drawing.Color.Empty
        Me.lblConnSub4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblConnSub4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblConnSub4.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblConnSub4.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblConnSub4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblConnSub4.GlowColor = System.Drawing.Color.Empty
        Me.lblConnSub4.HighlightColor = System.Drawing.Color.Empty
        Me.lblConnSub4.LineColor = System.Drawing.Color.Empty
        Me.lblConnSub4.LineGradientColor = System.Drawing.Color.Empty
        Me.lblConnSub4.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblConnSub4.Location = New System.Drawing.Point(38, 30)
        Me.lblConnSub4.Name = "lblConnSub4"
        Me.lblConnSub4.OutlineColor = System.Drawing.Color.Empty
        Me.lblConnSub4.ShadowColor = System.Drawing.Color.Empty
        Me.lblConnSub4.Size = New System.Drawing.Size(270, 16)
        Me.lblConnSub4.TabIndex = 3
        Me.lblConnSub4.Text = "Bug in Core Product"
        Me.lblConnSub4.TextGradientColor = System.Drawing.Color.Empty
        Me.lblConnSub4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblConnSub4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblConnSub4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblConnSub4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblConnMeta4
        '
        Me.lblConnMeta4.AnimationColor = System.Drawing.Color.Empty
        Me.lblConnMeta4.BackGradientColor = System.Drawing.Color.Empty
        Me.lblConnMeta4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblConnMeta4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblConnMeta4.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblConnMeta4.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.lblConnMeta4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.lblConnMeta4.GlowColor = System.Drawing.Color.Empty
        Me.lblConnMeta4.HighlightColor = System.Drawing.Color.Empty
        Me.lblConnMeta4.LineColor = System.Drawing.Color.Empty
        Me.lblConnMeta4.LineGradientColor = System.Drawing.Color.Empty
        Me.lblConnMeta4.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblConnMeta4.Location = New System.Drawing.Point(14, 54)
        Me.lblConnMeta4.Name = "lblConnMeta4"
        Me.lblConnMeta4.OutlineColor = System.Drawing.Color.Empty
        Me.lblConnMeta4.ShadowColor = System.Drawing.Color.Empty
        Me.lblConnMeta4.Size = New System.Drawing.Size(290, 16)
        Me.lblConnMeta4.TabIndex = 4
        Me.lblConnMeta4.Text = "Connected from Zeb's Thread  ·  View message"
        Me.lblConnMeta4.TextGradientColor = System.Drawing.Color.Empty
        Me.lblConnMeta4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblConnMeta4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblConnMeta4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblConnMeta4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblDetailsHdr
        '
        Me.lblDetailsHdr.AnimationColor = System.Drawing.Color.Empty
        Me.lblDetailsHdr.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDetailsHdr.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDetailsHdr.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDetailsHdr.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDetailsHdr.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblDetailsHdr.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblDetailsHdr.GlowColor = System.Drawing.Color.Empty
        Me.lblDetailsHdr.HighlightColor = System.Drawing.Color.Empty
        Me.lblDetailsHdr.LineColor = System.Drawing.Color.Empty
        Me.lblDetailsHdr.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDetailsHdr.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDetailsHdr.Location = New System.Drawing.Point(20, 16)
        Me.lblDetailsHdr.Name = "lblDetailsHdr"
        Me.lblDetailsHdr.OutlineColor = System.Drawing.Color.Empty
        Me.lblDetailsHdr.ShadowColor = System.Drawing.Color.Empty
        Me.lblDetailsHdr.Size = New System.Drawing.Size(200, 26)
        Me.lblDetailsHdr.TabIndex = 4
        Me.lblDetailsHdr.Text = "Connections"
        Me.lblDetailsHdr.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDetailsHdr.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDetailsHdr.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDetailsHdr.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDetailsHdr.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnCloseRight
        '
        Me.btnCloseRight.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnCloseRight.ColorHover = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnCloseRight.ColorNone = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.btnCloseRight.CornerRadius = 15
        Me.btnCloseRight.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnCloseRight.FillHoverColor = System.Drawing.Color.Empty
        Me.btnCloseRight.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnCloseRight.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.btnCloseRight.HoverEffect = monstermcGuiDll.MHoverEffectStyle.CenterFill
        Me.btnCloseRight.Location = New System.Drawing.Point(316, 14)
        Me.btnCloseRight.Name = "btnCloseRight"
        Me.btnCloseRight.Size = New System.Drawing.Size(30, 30)
        Me.btnCloseRight.TabIndex = 5
        Me.btnCloseRight.Text = "✕"
        Me.btnCloseRight.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        Me.btnCloseRight.TextHoverColor = System.Drawing.Color.Empty
        Me.btnCloseRight.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnCloseRight.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnCloseRight.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnCloseRight.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tabLinked
        '
        Me.tabLinked.BackColor = System.Drawing.Color.Transparent
        Me.tabLinked.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tabLinked.BorderRadius = 999
        Me.tabLinked.Checkable = True
        Me.tabLinked.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tabLinked.CloseColor = System.Drawing.Color.Empty
        Me.tabLinked.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tabLinked.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tabLinked.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tabLinked.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.tabLinked.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tabLinked.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.tabLinked.HoverColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tabLinked.ImageSize = 18
        Me.tabLinked.ImageSpacing = 6
        Me.tabLinked.Location = New System.Drawing.Point(20, 56)
        Me.tabLinked.Name = "tabLinked"
        Me.tabLinked.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tabLinked.Selected = True
        Me.tabLinked.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.tabLinked.SelectedTextColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.tabLinked.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tabLinked.Size = New System.Drawing.Size(85, 30)
        Me.tabLinked.TabIndex = 6
        Me.tabLinked.Text = "Tasks"
        Me.tabLinked.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tabLinked.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tabLinked.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tabLinked.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tabRefs
        '
        Me.tabRefs.BackColor = System.Drawing.Color.Transparent
        Me.tabRefs.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.tabRefs.BorderRadius = 999
        Me.tabRefs.Checkable = True
        Me.tabRefs.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tabRefs.CloseColor = System.Drawing.Color.Empty
        Me.tabRefs.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tabRefs.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tabRefs.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.tabRefs.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.tabRefs.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tabRefs.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.tabRefs.HoverColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tabRefs.ImageSize = 18
        Me.tabRefs.ImageSpacing = 6
        Me.tabRefs.Location = New System.Drawing.Point(113, 56)
        Me.tabRefs.Name = "tabRefs"
        Me.tabRefs.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.tabRefs.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.tabRefs.SelectedTextColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.tabRefs.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tabRefs.Size = New System.Drawing.Size(120, 30)
        Me.tabRefs.TabIndex = 7
        Me.tabRefs.Text = "References"
        Me.tabRefs.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tabRefs.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tabRefs.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tabRefs.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rchipStatus
        '
        Me.rchipStatus.BackColor = System.Drawing.Color.Transparent
        Me.rchipStatus.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.rchipStatus.BorderRadius = 7
        Me.rchipStatus.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rchipStatus.CloseColor = System.Drawing.Color.Empty
        Me.rchipStatus.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.rchipStatus.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.rchipStatus.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.rchipStatus.FillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rchipStatus.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.rchipStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.rchipStatus.HoverColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rchipStatus.ImageSize = 18
        Me.rchipStatus.ImageSpacing = 6
        Me.rchipStatus.Location = New System.Drawing.Point(20, 96)
        Me.rchipStatus.Name = "rchipStatus"
        Me.rchipStatus.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.rchipStatus.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.rchipStatus.SelectedTextColor = System.Drawing.Color.White
        Me.rchipStatus.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.rchipStatus.Size = New System.Drawing.Size(76, 26)
        Me.rchipStatus.TabIndex = 8
        Me.rchipStatus.Text = "Status"
        Me.rchipStatus.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rchipStatus.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rchipStatus.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rchipStatus.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rchipAssignee
        '
        Me.rchipAssignee.BackColor = System.Drawing.Color.Transparent
        Me.rchipAssignee.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.rchipAssignee.BorderRadius = 7
        Me.rchipAssignee.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rchipAssignee.CloseColor = System.Drawing.Color.Empty
        Me.rchipAssignee.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.rchipAssignee.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.rchipAssignee.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.rchipAssignee.FillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rchipAssignee.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.rchipAssignee.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.rchipAssignee.HoverColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rchipAssignee.ImageSize = 18
        Me.rchipAssignee.ImageSpacing = 6
        Me.rchipAssignee.Location = New System.Drawing.Point(102, 96)
        Me.rchipAssignee.Name = "rchipAssignee"
        Me.rchipAssignee.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.rchipAssignee.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.rchipAssignee.SelectedTextColor = System.Drawing.Color.White
        Me.rchipAssignee.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.rchipAssignee.Size = New System.Drawing.Size(90, 26)
        Me.rchipAssignee.TabIndex = 9
        Me.rchipAssignee.Text = "Assignee"
        Me.rchipAssignee.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rchipAssignee.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rchipAssignee.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rchipAssignee.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rchipType
        '
        Me.rchipType.BackColor = System.Drawing.Color.Transparent
        Me.rchipType.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.rchipType.BorderRadius = 7
        Me.rchipType.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rchipType.CloseColor = System.Drawing.Color.Empty
        Me.rchipType.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.rchipType.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.rchipType.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.rchipType.FillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rchipType.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.rchipType.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.rchipType.HoverColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rchipType.ImageSize = 18
        Me.rchipType.ImageSpacing = 6
        Me.rchipType.Location = New System.Drawing.Point(198, 96)
        Me.rchipType.Name = "rchipType"
        Me.rchipType.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.rchipType.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.rchipType.SelectedTextColor = System.Drawing.Color.White
        Me.rchipType.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.rchipType.Size = New System.Drawing.Size(97, 26)
        Me.rchipType.TabIndex = 10
        Me.rchipType.Text = "Task Type"
        Me.rchipType.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rchipType.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rchipType.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rchipType.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepRight1
        '
        Me.sepRight1.BackColor = System.Drawing.Color.Transparent
        Me.sepRight1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepRight1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepRight1.HoverColor = System.Drawing.Color.Empty
        Me.sepRight1.LineColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.sepRight1.Location = New System.Drawing.Point(0, 132)
        Me.sepRight1.Name = "sepRight1"
        Me.sepRight1.OrnamentColor = System.Drawing.Color.Empty
        Me.sepRight1.Size = New System.Drawing.Size(360, 2)
        Me.sepRight1.TabIndex = 11
        Me.sepRight1.TabStop = False
        Me.sepRight1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepRight1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepRight1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepRight1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblTodayHdr
        '
        Me.lblTodayHdr.AnimationColor = System.Drawing.Color.Empty
        Me.lblTodayHdr.BackGradientColor = System.Drawing.Color.Empty
        Me.lblTodayHdr.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblTodayHdr.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblTodayHdr.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblTodayHdr.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblTodayHdr.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblTodayHdr.GlowColor = System.Drawing.Color.Empty
        Me.lblTodayHdr.HighlightColor = System.Drawing.Color.Empty
        Me.lblTodayHdr.LineColor = System.Drawing.Color.Empty
        Me.lblTodayHdr.LineGradientColor = System.Drawing.Color.Empty
        Me.lblTodayHdr.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblTodayHdr.Location = New System.Drawing.Point(20, 140)
        Me.lblTodayHdr.Name = "lblTodayHdr"
        Me.lblTodayHdr.OutlineColor = System.Drawing.Color.Empty
        Me.lblTodayHdr.ShadowColor = System.Drawing.Color.Empty
        Me.lblTodayHdr.Size = New System.Drawing.Size(200, 20)
        Me.lblTodayHdr.TabIndex = 12
        Me.lblTodayHdr.Text = "Today"
        Me.lblTodayHdr.TextGradientColor = System.Drawing.Color.Empty
        Me.lblTodayHdr.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTodayHdr.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblTodayHdr.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTodayHdr.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblYesterdayHdr
        '
        Me.lblYesterdayHdr.AnimationColor = System.Drawing.Color.Empty
        Me.lblYesterdayHdr.BackGradientColor = System.Drawing.Color.Empty
        Me.lblYesterdayHdr.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblYesterdayHdr.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblYesterdayHdr.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblYesterdayHdr.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblYesterdayHdr.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblYesterdayHdr.GlowColor = System.Drawing.Color.Empty
        Me.lblYesterdayHdr.HighlightColor = System.Drawing.Color.Empty
        Me.lblYesterdayHdr.LineColor = System.Drawing.Color.Empty
        Me.lblYesterdayHdr.LineGradientColor = System.Drawing.Color.Empty
        Me.lblYesterdayHdr.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblYesterdayHdr.Location = New System.Drawing.Point(20, 352)
        Me.lblYesterdayHdr.Name = "lblYesterdayHdr"
        Me.lblYesterdayHdr.OutlineColor = System.Drawing.Color.Empty
        Me.lblYesterdayHdr.ShadowColor = System.Drawing.Color.Empty
        Me.lblYesterdayHdr.Size = New System.Drawing.Size(200, 20)
        Me.lblYesterdayHdr.TabIndex = 13
        Me.lblYesterdayHdr.Text = "Yesterday"
        Me.lblYesterdayHdr.TextGradientColor = System.Drawing.Color.Empty
        Me.lblYesterdayHdr.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblYesterdayHdr.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblYesterdayHdr.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblYesterdayHdr.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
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
        'FormProjectHub
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(14, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1500, 900)
        Me.Controls.Add(Me.bg)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormProjectHub"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Flowboard"
        Me.bg.ResumeLayout(False)
        Me.header.ResumeLayout(False)
        Me.navRail.ResumeLayout(False)
        Me.sidebar.ResumeLayout(False)
        Me.rowPin1.ResumeLayout(False)
        Me.iconPin1.ResumeLayout(False)
        Me.rowPin2.ResumeLayout(False)
        Me.iconPin2.ResumeLayout(False)
        Me.rowProj1.ResumeLayout(False)
        Me.iconProj1.ResumeLayout(False)
        Me.rowProj2.ResumeLayout(False)
        Me.iconProj2.ResumeLayout(False)
        Me.rowProj3.ResumeLayout(False)
        Me.iconProj3.ResumeLayout(False)
        Me.rowDm1.ResumeLayout(False)
        Me.rowDm2.ResumeLayout(False)
        Me.rowDm3.ResumeLayout(False)
        Me.mainArea.ResumeLayout(False)
        Me.task1.ResumeLayout(False)
        Me.task2.ResumeLayout(False)
        Me.task3.ResumeLayout(False)
        Me.task4.ResumeLayout(False)
        Me.task5.ResumeLayout(False)
        Me.task6.ResumeLayout(False)
        Me.rightPanel.ResumeLayout(False)
        Me.conn1.ResumeLayout(False)
        Me.conn2.ResumeLayout(False)
        Me.conn3.ResumeLayout(False)
        Me.conn4.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents bg As monstermcGuiDll.MGradientPanel
    Friend WithEvents header As monstermcGuiDll.MPanel
    Friend WithEvents logoBadge As monstermcGuiDll.MCircleButton
    Friend WithEvents lblBrand As monstermcGuiDll.MLabel
    Friend WithEvents txtSearch As monstermcGuiDll.MTextBox
    Friend WithEvents btnNew As monstermcGuiDll.MGradientButton
    Friend WithEvents btnCalendarTop As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents btnNotifTop As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents avatarMe As monstermcGuiDll.MCircleButton
    Friend WithEvents ctlBox As monstermcGuiDll.MControlBox
    Friend WithEvents navRail As monstermcGuiDll.MPanel
    Friend WithEvents navHome As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents navInbox As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents navTasks As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents navDocs As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents navGoals As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents navSpaces As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents sidebar As monstermcGuiDll.MPanel
    Friend WithEvents lblWorkspace As monstermcGuiDll.MLabel
    Friend WithEvents btnAddProj As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents sepSidebar1 As monstermcGuiDll.MHSeparator
    Friend WithEvents lblPinnedHdr As monstermcGuiDll.MLabel
    Friend WithEvents lblProjHdr As monstermcGuiDll.MLabel
    Friend WithEvents sepSidebar2 As monstermcGuiDll.MHSeparator
    Friend WithEvents lblDmHdr As monstermcGuiDll.MLabel
    Friend WithEvents rowPin1 As monstermcGuiDll.MPanel
    Friend WithEvents iconPin1 As monstermcGuiDll.MPanel
    Friend WithEvents lblIcPin1 As monstermcGuiDll.MLabel
    Friend WithEvents lblNamePin1 As monstermcGuiDll.MLabel
    Friend WithEvents accentPin1 As monstermcGuiDll.MPanel
    Friend WithEvents rowPin2 As monstermcGuiDll.MPanel
    Friend WithEvents iconPin2 As monstermcGuiDll.MPanel
    Friend WithEvents lblIcPin2 As monstermcGuiDll.MLabel
    Friend WithEvents lblNamePin2 As monstermcGuiDll.MLabel
    Friend WithEvents badgePin2 As monstermcGuiDll.MBadge
    Friend WithEvents rowProj1 As monstermcGuiDll.MPanel
    Friend WithEvents iconProj1 As monstermcGuiDll.MPanel
    Friend WithEvents lblIcProj1 As monstermcGuiDll.MLabel
    Friend WithEvents lblNameProj1 As monstermcGuiDll.MLabel
    Friend WithEvents rowProj2 As monstermcGuiDll.MPanel
    Friend WithEvents iconProj2 As monstermcGuiDll.MPanel
    Friend WithEvents lblIcProj2 As monstermcGuiDll.MLabel
    Friend WithEvents lblNameProj2 As monstermcGuiDll.MLabel
    Friend WithEvents rowProj3 As monstermcGuiDll.MPanel
    Friend WithEvents iconProj3 As monstermcGuiDll.MPanel
    Friend WithEvents lblIcProj3 As monstermcGuiDll.MLabel
    Friend WithEvents lblNameProj3 As monstermcGuiDll.MLabel
    Friend WithEvents rowDm1 As monstermcGuiDll.MPanel
    Friend WithEvents avDm1 As monstermcGuiDll.MCircleButton
    Friend WithEvents lblNameDm1 As monstermcGuiDll.MLabel
    Friend WithEvents badgeDm1 As monstermcGuiDll.MBadge
    Friend WithEvents rowDm2 As monstermcGuiDll.MPanel
    Friend WithEvents avDm2 As monstermcGuiDll.MCircleButton
    Friend WithEvents lblNameDm2 As monstermcGuiDll.MLabel
    Friend WithEvents rowDm3 As monstermcGuiDll.MPanel
    Friend WithEvents avDm3 As monstermcGuiDll.MCircleButton
    Friend WithEvents lblNameDm3 As monstermcGuiDll.MLabel
    Friend WithEvents mainArea As monstermcGuiDll.MContainer
    Friend WithEvents lblProjectTitle As monstermcGuiDll.MLabel
    Friend WithEvents lblProjectMeta As monstermcGuiDll.MLabel
    Friend WithEvents avStack1 As monstermcGuiDll.MCircleButton
    Friend WithEvents avStack2 As monstermcGuiDll.MCircleButton
    Friend WithEvents avStack3 As monstermcGuiDll.MCircleButton
    Friend WithEvents btnJoin As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents lblMembers As monstermcGuiDll.MLabel
    Friend WithEvents btnBellMain As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents badgeBellMain As monstermcGuiDll.MBadge
    Friend WithEvents btnShare As monstermcGuiDll.MGradientButton
    Friend WithEvents btnPanelToggle As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents sepMainHeader As monstermcGuiDll.MHSeparator
    Friend WithEvents tabList As monstermcGuiDll.MChip
    Friend WithEvents tabBoard As monstermcGuiDll.MChip
    Friend WithEvents tabGantt As monstermcGuiDll.MChip
    Friend WithEvents tabCalendar As monstermcGuiDll.MChip
    Friend WithEvents tabDoc As monstermcGuiDll.MChip
    Friend WithEvents chipStatus As monstermcGuiDll.MChip
    Friend WithEvents chipAssignee As monstermcGuiDll.MChip
    Friend WithEvents chipType As monstermcGuiDll.MChip
    Friend WithEvents chipPriority As monstermcGuiDll.MChip
    Friend WithEvents task1 As monstermcGuiDll.MPanel
    Friend WithEvents accentTask1 As monstermcGuiDll.MPanel
    Friend WithEvents chkTask1 As monstermcGuiDll.MCircleButton
    Friend WithEvents lblTaskName1 As monstermcGuiDll.MLabel
    Friend WithEvents barProgress1 As monstermcGuiDll.MProgressBar
    Friend WithEvents pillStatus1 As monstermcGuiDll.MChip
    Friend WithEvents avTask1_0 As monstermcGuiDll.MCircleButton
    Friend WithEvents avTask1_1 As monstermcGuiDll.MCircleButton
    Friend WithEvents lblDue1 As monstermcGuiDll.MLabel
    Friend WithEvents lblFlag1 As monstermcGuiDll.MLabel
    Friend WithEvents task2 As monstermcGuiDll.MPanel
    Friend WithEvents accentTask2 As monstermcGuiDll.MPanel
    Friend WithEvents chkTask2 As monstermcGuiDll.MCircleButton
    Friend WithEvents lblTaskName2 As monstermcGuiDll.MLabel
    Friend WithEvents barProgress2 As monstermcGuiDll.MProgressBar
    Friend WithEvents pillStatus2 As monstermcGuiDll.MChip
    Friend WithEvents avTask2_0 As monstermcGuiDll.MCircleButton
    Friend WithEvents lblDue2 As monstermcGuiDll.MLabel
    Friend WithEvents lblFlag2 As monstermcGuiDll.MLabel
    Friend WithEvents task3 As monstermcGuiDll.MPanel
    Friend WithEvents accentTask3 As monstermcGuiDll.MPanel
    Friend WithEvents chkTask3 As monstermcGuiDll.MCircleButton
    Friend WithEvents lblTaskName3 As monstermcGuiDll.MLabel
    Friend WithEvents barProgress3 As monstermcGuiDll.MProgressBar
    Friend WithEvents pillStatus3 As monstermcGuiDll.MChip
    Friend WithEvents avTask3_0 As monstermcGuiDll.MCircleButton
    Friend WithEvents lblDue3 As monstermcGuiDll.MLabel
    Friend WithEvents task4 As monstermcGuiDll.MPanel
    Friend WithEvents accentTask4 As monstermcGuiDll.MPanel
    Friend WithEvents chkTask4 As monstermcGuiDll.MCircleButton
    Friend WithEvents lblTaskName4 As monstermcGuiDll.MLabel
    Friend WithEvents barProgress4 As monstermcGuiDll.MProgressBar
    Friend WithEvents pillStatus4 As monstermcGuiDll.MChip
    Friend WithEvents avTask4_0 As monstermcGuiDll.MCircleButton
    Friend WithEvents avTask4_1 As monstermcGuiDll.MCircleButton
    Friend WithEvents lblDue4 As monstermcGuiDll.MLabel
    Friend WithEvents task5 As monstermcGuiDll.MPanel
    Friend WithEvents accentTask5 As monstermcGuiDll.MPanel
    Friend WithEvents chkTask5 As monstermcGuiDll.MCircleButton
    Friend WithEvents lblTaskName5 As monstermcGuiDll.MLabel
    Friend WithEvents barProgress5 As monstermcGuiDll.MProgressBar
    Friend WithEvents pillStatus5 As monstermcGuiDll.MChip
    Friend WithEvents avTask5_0 As monstermcGuiDll.MCircleButton
    Friend WithEvents avTask5_1 As monstermcGuiDll.MCircleButton
    Friend WithEvents lblDue5 As monstermcGuiDll.MLabel
    Friend WithEvents task6 As monstermcGuiDll.MPanel
    Friend WithEvents accentTask6 As monstermcGuiDll.MPanel
    Friend WithEvents chkTask6 As monstermcGuiDll.MCircleButton
    Friend WithEvents lblTaskName6 As monstermcGuiDll.MLabel
    Friend WithEvents barProgress6 As monstermcGuiDll.MProgressBar
    Friend WithEvents pillStatus6 As monstermcGuiDll.MChip
    Friend WithEvents avTask6_0 As monstermcGuiDll.MCircleButton
    Friend WithEvents lblDue6 As monstermcGuiDll.MLabel
    Friend WithEvents rightPanel As monstermcGuiDll.MPanel
    Friend WithEvents lblDetailsHdr As monstermcGuiDll.MLabel
    Friend WithEvents btnCloseRight As monstermcGuiDll.MButtonHoverEffect
    Friend WithEvents tabLinked As monstermcGuiDll.MChip
    Friend WithEvents tabRefs As monstermcGuiDll.MChip
    Friend WithEvents rchipStatus As monstermcGuiDll.MChip
    Friend WithEvents rchipAssignee As monstermcGuiDll.MChip
    Friend WithEvents rchipType As monstermcGuiDll.MChip
    Friend WithEvents sepRight1 As monstermcGuiDll.MHSeparator
    Friend WithEvents lblTodayHdr As monstermcGuiDll.MLabel
    Friend WithEvents lblYesterdayHdr As monstermcGuiDll.MLabel
    Friend WithEvents conn1 As monstermcGuiDll.MPanel
    Friend WithEvents dot1 As monstermcGuiDll.MCircleButton
    Friend WithEvents lblConnTitle1 As monstermcGuiDll.MLabel
    Friend WithEvents pillConn1 As monstermcGuiDll.MChip
    Friend WithEvents lblConnSub1 As monstermcGuiDll.MLabel
    Friend WithEvents lblConnMeta1 As monstermcGuiDll.MLabel
    Friend WithEvents conn2 As monstermcGuiDll.MPanel
    Friend WithEvents dot2 As monstermcGuiDll.MCircleButton
    Friend WithEvents lblConnTitle2 As monstermcGuiDll.MLabel
    Friend WithEvents pillConn2 As monstermcGuiDll.MChip
    Friend WithEvents lblConnSub2 As monstermcGuiDll.MLabel
    Friend WithEvents lblConnMeta2 As monstermcGuiDll.MLabel
    Friend WithEvents conn3 As monstermcGuiDll.MPanel
    Friend WithEvents dot3 As monstermcGuiDll.MCircleButton
    Friend WithEvents lblConnTitle3 As monstermcGuiDll.MLabel
    Friend WithEvents pillConn3 As monstermcGuiDll.MChip
    Friend WithEvents lblConnSub3 As monstermcGuiDll.MLabel
    Friend WithEvents lblConnMeta3 As monstermcGuiDll.MLabel
    Friend WithEvents conn4 As monstermcGuiDll.MPanel
    Friend WithEvents dot4 As monstermcGuiDll.MCircleButton
    Friend WithEvents lblConnTitle4 As monstermcGuiDll.MLabel
    Friend WithEvents pillConn4 As monstermcGuiDll.MChip
    Friend WithEvents lblConnSub4 As monstermcGuiDll.MLabel
    Friend WithEvents lblConnMeta4 As monstermcGuiDll.MLabel
    Friend WithEvents shadow As monstermcGuiDll.MShadowForm
    Friend WithEvents resizer As monstermcGuiDll.MResizeForm
    Friend WithEvents dragger As monstermcGuiDll.MDragControl
    Friend WithEvents closer As monstermcGuiDll.MCloseForm
End Class