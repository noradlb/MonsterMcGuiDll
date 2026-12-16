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
        Me.bg.Size = New System.Drawing.Size(1500, 900)
        Me.bg.StartColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(14, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.bg.TabIndex = 0
        '
        'header
        '
        Me.header.BackColor = System.Drawing.Color.Transparent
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
        Me.logoBadge.BorderRadius = 9999
        Me.logoBadge.Circular = True
        Me.logoBadge.ClipImage = True
        Me.logoBadge.Cursor = System.Windows.Forms.Cursors.Hand
        Me.logoBadge.FillColor = System.Drawing.Color.Transparent
        Me.logoBadge.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.logoBadge.ForeColor = System.Drawing.Color.White
        Me.logoBadge.HoverColor = System.Drawing.Color.Transparent
        Me.logoBadge.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.logoBadge.ImagePadding = 0
        Me.logoBadge.Location = New System.Drawing.Point(16, 12)
        Me.logoBadge.Name = "logoBadge"
        Me.logoBadge.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.logoBadge.PressedColor = System.Drawing.Color.Transparent
        Me.logoBadge.RingColor = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.logoBadge.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.logoBadge.RingThickness = 2
        Me.logoBadge.Size = New System.Drawing.Size(40, 40)
        Me.logoBadge.TabIndex = 0
        Me.logoBadge.Text = "F"
        '
        'lblBrand
        '
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 12.5!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblBrand.Location = New System.Drawing.Point(64, 20)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Size = New System.Drawing.Size(140, 24)
        Me.lblBrand.TabIndex = 1
        Me.lblBrand.Text = "Flowboard"
        '
        'txtSearch
        '
        Me.txtSearch.AccentColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtSearch.BorderColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtSearch.CornerRadius = 10
        Me.txtSearch.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.txtSearch.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtSearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtSearch.IconColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtSearch.LabelColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtSearch.LeftIcon = monstermcGuiDll.MTextIcon.Search
        Me.txtSearch.Location = New System.Drawing.Point(550, 14)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.txtSearch.PlaceholderText = "Search or ask AI..."
        Me.txtSearch.Size = New System.Drawing.Size(400, 36)
        Me.txtSearch.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtSearch.TabIndex = 2
        '
        'btnNew
        '
        Me.btnNew.BackColor = System.Drawing.Color.Transparent
        Me.btnNew.BorderRadius = 10
        Me.btnNew.FillColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.btnNew.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.btnNew.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnNew.ForeColor = System.Drawing.Color.White
        Me.btnNew.HoverColor = System.Drawing.Color.FromArgb(CType(CType(119, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnNew.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnNew.Location = New System.Drawing.Point(1094, 14)
        Me.btnNew.Name = "btnNew"
        Me.btnNew.Size = New System.Drawing.Size(92, 36)
        Me.btnNew.TabIndex = 3
        Me.btnNew.Text = "+  New"
        '
        'btnCalendarTop
        '
        Me.btnCalendarTop.ColorHover = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.btnCalendarTop.ColorNone = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.btnCalendarTop.CornerRadius = 10
        Me.btnCalendarTop.Font = New System.Drawing.Font("Segoe UI Emoji", 10.0!)
        Me.btnCalendarTop.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnCalendarTop.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnCalendarTop.Location = New System.Drawing.Point(1206, 14)
        Me.btnCalendarTop.Name = "btnCalendarTop"
        Me.btnCalendarTop.Size = New System.Drawing.Size(36, 36)
        Me.btnCalendarTop.TabIndex = 4
        Me.btnCalendarTop.Text = "📅"
        Me.btnCalendarTop.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        '
        'btnNotifTop
        '
        Me.btnNotifTop.ColorHover = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.btnNotifTop.ColorNone = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.btnNotifTop.CornerRadius = 10
        Me.btnNotifTop.Font = New System.Drawing.Font("Segoe UI Emoji", 10.0!)
        Me.btnNotifTop.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnNotifTop.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnNotifTop.Location = New System.Drawing.Point(1250, 14)
        Me.btnNotifTop.Name = "btnNotifTop"
        Me.btnNotifTop.Size = New System.Drawing.Size(36, 36)
        Me.btnNotifTop.TabIndex = 5
        Me.btnNotifTop.Text = "🔔"
        Me.btnNotifTop.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        '
        'avatarMe
        '
        Me.avatarMe.BackColor = System.Drawing.Color.Transparent
        Me.avatarMe.BorderRadius = 9999
        Me.avatarMe.Circular = True
        Me.avatarMe.ClipImage = True
        Me.avatarMe.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avatarMe.FillColor = System.Drawing.Color.Transparent
        Me.avatarMe.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.avatarMe.ForeColor = System.Drawing.Color.White
        Me.avatarMe.HoverColor = System.Drawing.Color.Transparent
        Me.avatarMe.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avatarMe.ImagePadding = 0
        Me.avatarMe.Location = New System.Drawing.Point(1298, 12)
        Me.avatarMe.Name = "avatarMe"
        Me.avatarMe.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.avatarMe.PressedColor = System.Drawing.Color.Transparent
        Me.avatarMe.RingColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.avatarMe.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.avatarMe.RingThickness = 2
        Me.avatarMe.Size = New System.Drawing.Size(40, 40)
        Me.avatarMe.TabIndex = 6
        Me.avatarMe.Text = "Y"
        '
        'ctlBox
        '
        Me.ctlBox.BackColor = System.Drawing.Color.Transparent
        Me.ctlBox.BoxStyle = monstermcGuiDll.MControlBoxStyle.Circles
        Me.ctlBox.Location = New System.Drawing.Point(1354, 16)
        Me.ctlBox.Name = "ctlBox"
        Me.ctlBox.ShowMaximize = False
        Me.ctlBox.Size = New System.Drawing.Size(52, 36)
        Me.ctlBox.TabIndex = 7
        '
        'navRail
        '
        Me.navRail.BackColor = System.Drawing.Color.Transparent
        Me.navRail.BorderRadius = 0
        Me.navRail.BorderThickness = 0
        Me.navRail.Controls.Add(Me.navHome)
        Me.navRail.Controls.Add(Me.navInbox)
        Me.navRail.Controls.Add(Me.navTasks)
        Me.navRail.Controls.Add(Me.navDocs)
        Me.navRail.Controls.Add(Me.navGoals)
        Me.navRail.Controls.Add(Me.navSpaces)
        Me.navRail.FillColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(14, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.navRail.Location = New System.Drawing.Point(0, 64)
        Me.navRail.Name = "navRail"
        Me.navRail.Padding = New System.Windows.Forms.Padding(6)
        Me.navRail.Size = New System.Drawing.Size(64, 836)
        Me.navRail.TabIndex = 1
        '
        'navHome
        '
        Me.navHome.ColorHover = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.navHome.ColorNone = System.Drawing.Color.Transparent
        Me.navHome.CornerRadius = 12
        Me.navHome.Font = New System.Drawing.Font("Segoe UI Emoji", 13.0!)
        Me.navHome.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.navHome.HoverEffect = monstermcGuiDll.MHoverEffectStyle.SlideFill
        Me.navHome.Location = New System.Drawing.Point(12, 20)
        Me.navHome.Name = "navHome"
        Me.navHome.Size = New System.Drawing.Size(40, 40)
        Me.navHome.TabIndex = 0
        Me.navHome.Text = "🏠"
        Me.navHome.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        '
        'navInbox
        '
        Me.navInbox.ColorHover = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.navInbox.ColorNone = System.Drawing.Color.Transparent
        Me.navInbox.CornerRadius = 12
        Me.navInbox.Font = New System.Drawing.Font("Segoe UI Emoji", 13.0!)
        Me.navInbox.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.navInbox.HoverEffect = monstermcGuiDll.MHoverEffectStyle.SlideFill
        Me.navInbox.Location = New System.Drawing.Point(12, 76)
        Me.navInbox.Name = "navInbox"
        Me.navInbox.Size = New System.Drawing.Size(40, 40)
        Me.navInbox.TabIndex = 1
        Me.navInbox.Text = "📥"
        Me.navInbox.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        '
        'navTasks
        '
        Me.navTasks.ColorHover = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.navTasks.ColorNone = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.navTasks.CornerRadius = 12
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
        '
        'navDocs
        '
        Me.navDocs.ColorHover = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.navDocs.ColorNone = System.Drawing.Color.Transparent
        Me.navDocs.CornerRadius = 12
        Me.navDocs.Font = New System.Drawing.Font("Segoe UI Emoji", 13.0!)
        Me.navDocs.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.navDocs.HoverEffect = monstermcGuiDll.MHoverEffectStyle.SlideFill
        Me.navDocs.Location = New System.Drawing.Point(12, 188)
        Me.navDocs.Name = "navDocs"
        Me.navDocs.Size = New System.Drawing.Size(40, 40)
        Me.navDocs.TabIndex = 3
        Me.navDocs.Text = "📄"
        Me.navDocs.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        '
        'navGoals
        '
        Me.navGoals.ColorHover = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.navGoals.ColorNone = System.Drawing.Color.Transparent
        Me.navGoals.CornerRadius = 12
        Me.navGoals.Font = New System.Drawing.Font("Segoe UI Emoji", 13.0!)
        Me.navGoals.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.navGoals.HoverEffect = monstermcGuiDll.MHoverEffectStyle.SlideFill
        Me.navGoals.Location = New System.Drawing.Point(12, 244)
        Me.navGoals.Name = "navGoals"
        Me.navGoals.Size = New System.Drawing.Size(40, 40)
        Me.navGoals.TabIndex = 4
        Me.navGoals.Text = "🎯"
        Me.navGoals.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        '
        'navSpaces
        '
        Me.navSpaces.ColorHover = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.navSpaces.ColorNone = System.Drawing.Color.Transparent
        Me.navSpaces.CornerRadius = 12
        Me.navSpaces.Font = New System.Drawing.Font("Segoe UI Emoji", 13.0!)
        Me.navSpaces.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.navSpaces.HoverEffect = monstermcGuiDll.MHoverEffectStyle.SlideFill
        Me.navSpaces.Location = New System.Drawing.Point(12, 300)
        Me.navSpaces.Name = "navSpaces"
        Me.navSpaces.Size = New System.Drawing.Size(40, 40)
        Me.navSpaces.TabIndex = 5
        Me.navSpaces.Text = "🗂"
        Me.navSpaces.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        '
        'sidebar
        '
        Me.sidebar.BackColor = System.Drawing.Color.Transparent
        Me.sidebar.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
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
        Me.sidebar.Location = New System.Drawing.Point(64, 64)
        Me.sidebar.Name = "sidebar"
        Me.sidebar.Padding = New System.Windows.Forms.Padding(6)
        Me.sidebar.Size = New System.Drawing.Size(260, 836)
        Me.sidebar.TabIndex = 2
        '
        'rowPin1
        '
        Me.rowPin1.BackColor = System.Drawing.Color.Transparent
        Me.rowPin1.BorderThickness = 0
        Me.rowPin1.Controls.Add(Me.accentPin1)
        Me.rowPin1.Controls.Add(Me.iconPin1)
        Me.rowPin1.Controls.Add(Me.lblNamePin1)
        Me.rowPin1.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rowPin1.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rowPin1.Location = New System.Drawing.Point(12, 88)
        Me.rowPin1.Name = "rowPin1"
        Me.rowPin1.Padding = New System.Windows.Forms.Padding(6)
        Me.rowPin1.Size = New System.Drawing.Size(236, 52)
        Me.rowPin1.TabIndex = 0
        '
        'accentPin1
        '
        Me.accentPin1.BackColor = System.Drawing.Color.Transparent
        Me.accentPin1.BorderRadius = 0
        Me.accentPin1.BorderThickness = 0
        Me.accentPin1.FillColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.accentPin1.Location = New System.Drawing.Point(0, 0)
        Me.accentPin1.Name = "accentPin1"
        Me.accentPin1.Padding = New System.Windows.Forms.Padding(6)
        Me.accentPin1.Size = New System.Drawing.Size(8, 52)
        Me.accentPin1.TabIndex = 0
        '
        'iconPin1
        '
        Me.iconPin1.BackColor = System.Drawing.Color.Transparent
        Me.iconPin1.BorderRadius = 8
        Me.iconPin1.BorderThickness = 0
        Me.iconPin1.Controls.Add(Me.lblIcPin1)
        Me.iconPin1.FillColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.iconPin1.Location = New System.Drawing.Point(14, 12)
        Me.iconPin1.Name = "iconPin1"
        Me.iconPin1.Padding = New System.Windows.Forms.Padding(6)
        Me.iconPin1.Size = New System.Drawing.Size(28, 28)
        Me.iconPin1.TabIndex = 1
        '
        'lblIcPin1
        '
        Me.lblIcPin1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblIcPin1.ForeColor = System.Drawing.Color.White
        Me.lblIcPin1.Location = New System.Drawing.Point(0, 0)
        Me.lblIcPin1.Name = "lblIcPin1"
        Me.lblIcPin1.Size = New System.Drawing.Size(28, 28)
        Me.lblIcPin1.TabIndex = 0
        Me.lblIcPin1.Text = "W"
        Me.lblIcPin1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblNamePin1
        '
        Me.lblNamePin1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblNamePin1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblNamePin1.Location = New System.Drawing.Point(54, 16)
        Me.lblNamePin1.Name = "lblNamePin1"
        Me.lblNamePin1.Size = New System.Drawing.Size(140, 20)
        Me.lblNamePin1.TabIndex = 2
        Me.lblNamePin1.Text = "Website Redesign"
        '
        'rowPin2
        '
        Me.rowPin2.BackColor = System.Drawing.Color.Transparent
        Me.rowPin2.BorderThickness = 0
        Me.rowPin2.Controls.Add(Me.iconPin2)
        Me.rowPin2.Controls.Add(Me.lblNamePin2)
        Me.rowPin2.Controls.Add(Me.badgePin2)
        Me.rowPin2.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.rowPin2.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rowPin2.Location = New System.Drawing.Point(12, 146)
        Me.rowPin2.Name = "rowPin2"
        Me.rowPin2.Padding = New System.Windows.Forms.Padding(6)
        Me.rowPin2.Size = New System.Drawing.Size(236, 52)
        Me.rowPin2.TabIndex = 1
        '
        'iconPin2
        '
        Me.iconPin2.BackColor = System.Drawing.Color.Transparent
        Me.iconPin2.BorderRadius = 8
        Me.iconPin2.BorderThickness = 0
        Me.iconPin2.Controls.Add(Me.lblIcPin2)
        Me.iconPin2.FillColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.iconPin2.Location = New System.Drawing.Point(14, 12)
        Me.iconPin2.Name = "iconPin2"
        Me.iconPin2.Padding = New System.Windows.Forms.Padding(6)
        Me.iconPin2.Size = New System.Drawing.Size(28, 28)
        Me.iconPin2.TabIndex = 0
        '
        'lblIcPin2
        '
        Me.lblIcPin2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblIcPin2.ForeColor = System.Drawing.Color.White
        Me.lblIcPin2.Location = New System.Drawing.Point(0, 0)
        Me.lblIcPin2.Name = "lblIcPin2"
        Me.lblIcPin2.Size = New System.Drawing.Size(28, 28)
        Me.lblIcPin2.TabIndex = 0
        Me.lblIcPin2.Text = "M"
        Me.lblIcPin2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblNamePin2
        '
        Me.lblNamePin2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblNamePin2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblNamePin2.Location = New System.Drawing.Point(54, 16)
        Me.lblNamePin2.Name = "lblNamePin2"
        Me.lblNamePin2.Size = New System.Drawing.Size(140, 20)
        Me.lblNamePin2.TabIndex = 1
        Me.lblNamePin2.Text = "Mobile App"
        '
        'badgePin2
        '
        Me.badgePin2.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.badgePin2.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.badgePin2.ForeColor = System.Drawing.Color.White
        Me.badgePin2.Location = New System.Drawing.Point(206, 16)
        Me.badgePin2.Name = "badgePin2"
        Me.badgePin2.RingColor = System.Drawing.Color.White
        Me.badgePin2.Size = New System.Drawing.Size(20, 20)
        Me.badgePin2.TabIndex = 2
        Me.badgePin2.Value = 3
        Me.badgePin2.Visible = False
        '
        'rowProj1
        '
        Me.rowProj1.BackColor = System.Drawing.Color.Transparent
        Me.rowProj1.BorderThickness = 0
        Me.rowProj1.Controls.Add(Me.iconProj1)
        Me.rowProj1.Controls.Add(Me.lblNameProj1)
        Me.rowProj1.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.rowProj1.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rowProj1.Location = New System.Drawing.Point(12, 238)
        Me.rowProj1.Name = "rowProj1"
        Me.rowProj1.Padding = New System.Windows.Forms.Padding(6)
        Me.rowProj1.Size = New System.Drawing.Size(236, 52)
        Me.rowProj1.TabIndex = 2
        '
        'iconProj1
        '
        Me.iconProj1.BackColor = System.Drawing.Color.Transparent
        Me.iconProj1.BorderRadius = 8
        Me.iconProj1.BorderThickness = 0
        Me.iconProj1.Controls.Add(Me.lblIcProj1)
        Me.iconProj1.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.iconProj1.Location = New System.Drawing.Point(14, 12)
        Me.iconProj1.Name = "iconProj1"
        Me.iconProj1.Padding = New System.Windows.Forms.Padding(6)
        Me.iconProj1.Size = New System.Drawing.Size(28, 28)
        Me.iconProj1.TabIndex = 0
        '
        'lblIcProj1
        '
        Me.lblIcProj1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblIcProj1.ForeColor = System.Drawing.Color.White
        Me.lblIcProj1.Location = New System.Drawing.Point(0, 0)
        Me.lblIcProj1.Name = "lblIcProj1"
        Me.lblIcProj1.Size = New System.Drawing.Size(28, 28)
        Me.lblIcProj1.TabIndex = 0
        Me.lblIcProj1.Text = "M"
        Me.lblIcProj1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblNameProj1
        '
        Me.lblNameProj1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblNameProj1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblNameProj1.Location = New System.Drawing.Point(54, 16)
        Me.lblNameProj1.Name = "lblNameProj1"
        Me.lblNameProj1.Size = New System.Drawing.Size(140, 20)
        Me.lblNameProj1.TabIndex = 1
        Me.lblNameProj1.Text = "Marketing Site"
        '
        'rowProj2
        '
        Me.rowProj2.BackColor = System.Drawing.Color.Transparent
        Me.rowProj2.BorderThickness = 0
        Me.rowProj2.Controls.Add(Me.iconProj2)
        Me.rowProj2.Controls.Add(Me.lblNameProj2)
        Me.rowProj2.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.rowProj2.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rowProj2.Location = New System.Drawing.Point(12, 296)
        Me.rowProj2.Name = "rowProj2"
        Me.rowProj2.Padding = New System.Windows.Forms.Padding(6)
        Me.rowProj2.Size = New System.Drawing.Size(236, 52)
        Me.rowProj2.TabIndex = 3
        '
        'iconProj2
        '
        Me.iconProj2.BackColor = System.Drawing.Color.Transparent
        Me.iconProj2.BorderRadius = 8
        Me.iconProj2.BorderThickness = 0
        Me.iconProj2.Controls.Add(Me.lblIcProj2)
        Me.iconProj2.FillColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.iconProj2.Location = New System.Drawing.Point(14, 12)
        Me.iconProj2.Name = "iconProj2"
        Me.iconProj2.Padding = New System.Windows.Forms.Padding(6)
        Me.iconProj2.Size = New System.Drawing.Size(28, 28)
        Me.iconProj2.TabIndex = 0
        '
        'lblIcProj2
        '
        Me.lblIcProj2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblIcProj2.ForeColor = System.Drawing.Color.White
        Me.lblIcProj2.Location = New System.Drawing.Point(0, 0)
        Me.lblIcProj2.Name = "lblIcProj2"
        Me.lblIcProj2.Size = New System.Drawing.Size(28, 28)
        Me.lblIcProj2.TabIndex = 0
        Me.lblIcProj2.Text = "D"
        Me.lblIcProj2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblNameProj2
        '
        Me.lblNameProj2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblNameProj2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblNameProj2.Location = New System.Drawing.Point(54, 16)
        Me.lblNameProj2.Name = "lblNameProj2"
        Me.lblNameProj2.Size = New System.Drawing.Size(140, 20)
        Me.lblNameProj2.TabIndex = 1
        Me.lblNameProj2.Text = "Design System"
        '
        'rowProj3
        '
        Me.rowProj3.BackColor = System.Drawing.Color.Transparent
        Me.rowProj3.BorderThickness = 0
        Me.rowProj3.Controls.Add(Me.iconProj3)
        Me.rowProj3.Controls.Add(Me.lblNameProj3)
        Me.rowProj3.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.rowProj3.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rowProj3.Location = New System.Drawing.Point(12, 354)
        Me.rowProj3.Name = "rowProj3"
        Me.rowProj3.Padding = New System.Windows.Forms.Padding(6)
        Me.rowProj3.Size = New System.Drawing.Size(236, 52)
        Me.rowProj3.TabIndex = 4
        '
        'iconProj3
        '
        Me.iconProj3.BackColor = System.Drawing.Color.Transparent
        Me.iconProj3.BorderRadius = 8
        Me.iconProj3.BorderThickness = 0
        Me.iconProj3.Controls.Add(Me.lblIcProj3)
        Me.iconProj3.FillColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.iconProj3.Location = New System.Drawing.Point(14, 12)
        Me.iconProj3.Name = "iconProj3"
        Me.iconProj3.Padding = New System.Windows.Forms.Padding(6)
        Me.iconProj3.Size = New System.Drawing.Size(28, 28)
        Me.iconProj3.TabIndex = 0
        '
        'lblIcProj3
        '
        Me.lblIcProj3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblIcProj3.ForeColor = System.Drawing.Color.White
        Me.lblIcProj3.Location = New System.Drawing.Point(0, 0)
        Me.lblIcProj3.Name = "lblIcProj3"
        Me.lblIcProj3.Size = New System.Drawing.Size(28, 28)
        Me.lblIcProj3.TabIndex = 0
        Me.lblIcProj3.Text = "Q"
        Me.lblIcProj3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblNameProj3
        '
        Me.lblNameProj3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblNameProj3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblNameProj3.Location = New System.Drawing.Point(54, 16)
        Me.lblNameProj3.Name = "lblNameProj3"
        Me.lblNameProj3.Size = New System.Drawing.Size(140, 20)
        Me.lblNameProj3.TabIndex = 1
        Me.lblNameProj3.Text = "Q3 Roadmap"
        '
        'rowDm1
        '
        Me.rowDm1.BackColor = System.Drawing.Color.Transparent
        Me.rowDm1.BorderThickness = 0
        Me.rowDm1.Controls.Add(Me.avDm1)
        Me.rowDm1.Controls.Add(Me.lblNameDm1)
        Me.rowDm1.Controls.Add(Me.badgeDm1)
        Me.rowDm1.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.rowDm1.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rowDm1.Location = New System.Drawing.Point(12, 456)
        Me.rowDm1.Name = "rowDm1"
        Me.rowDm1.Padding = New System.Windows.Forms.Padding(6)
        Me.rowDm1.Size = New System.Drawing.Size(236, 48)
        Me.rowDm1.TabIndex = 5
        '
        'avDm1
        '
        Me.avDm1.BackColor = System.Drawing.Color.Transparent
        Me.avDm1.BorderRadius = 9999
        Me.avDm1.Circular = True
        Me.avDm1.ClipImage = True
        Me.avDm1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avDm1.FillColor = System.Drawing.Color.Transparent
        Me.avDm1.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.avDm1.ForeColor = System.Drawing.Color.White
        Me.avDm1.HoverColor = System.Drawing.Color.Transparent
        Me.avDm1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avDm1.ImagePadding = 0
        Me.avDm1.Location = New System.Drawing.Point(12, 10)
        Me.avDm1.Name = "avDm1"
        Me.avDm1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avDm1.PressedColor = System.Drawing.Color.Transparent
        Me.avDm1.RingColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.avDm1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.avDm1.RingThickness = 2
        Me.avDm1.Size = New System.Drawing.Size(28, 28)
        Me.avDm1.TabIndex = 0
        Me.avDm1.Text = "M"
        '
        'lblNameDm1
        '
        Me.lblNameDm1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblNameDm1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblNameDm1.Location = New System.Drawing.Point(52, 14)
        Me.lblNameDm1.Name = "lblNameDm1"
        Me.lblNameDm1.Size = New System.Drawing.Size(140, 20)
        Me.lblNameDm1.TabIndex = 1
        Me.lblNameDm1.Text = "Maya R."
        '
        'badgeDm1
        '
        Me.badgeDm1.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.badgeDm1.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.badgeDm1.ForeColor = System.Drawing.Color.White
        Me.badgeDm1.Location = New System.Drawing.Point(206, 14)
        Me.badgeDm1.Name = "badgeDm1"
        Me.badgeDm1.RingColor = System.Drawing.Color.White
        Me.badgeDm1.Size = New System.Drawing.Size(20, 20)
        Me.badgeDm1.TabIndex = 2
        Me.badgeDm1.Value = 1
        Me.badgeDm1.Visible = False
        '
        'rowDm2
        '
        Me.rowDm2.BackColor = System.Drawing.Color.Transparent
        Me.rowDm2.BorderThickness = 0
        Me.rowDm2.Controls.Add(Me.avDm2)
        Me.rowDm2.Controls.Add(Me.lblNameDm2)
        Me.rowDm2.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.rowDm2.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rowDm2.Location = New System.Drawing.Point(12, 510)
        Me.rowDm2.Name = "rowDm2"
        Me.rowDm2.Padding = New System.Windows.Forms.Padding(6)
        Me.rowDm2.Size = New System.Drawing.Size(236, 48)
        Me.rowDm2.TabIndex = 6
        '
        'avDm2
        '
        Me.avDm2.BackColor = System.Drawing.Color.Transparent
        Me.avDm2.BorderRadius = 9999
        Me.avDm2.Circular = True
        Me.avDm2.ClipImage = True
        Me.avDm2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avDm2.FillColor = System.Drawing.Color.Transparent
        Me.avDm2.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.avDm2.ForeColor = System.Drawing.Color.White
        Me.avDm2.HoverColor = System.Drawing.Color.Transparent
        Me.avDm2.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avDm2.ImagePadding = 0
        Me.avDm2.Location = New System.Drawing.Point(12, 10)
        Me.avDm2.Name = "avDm2"
        Me.avDm2.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avDm2.PressedColor = System.Drawing.Color.Transparent
        Me.avDm2.RingColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.avDm2.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.avDm2.RingThickness = 2
        Me.avDm2.Size = New System.Drawing.Size(28, 28)
        Me.avDm2.TabIndex = 0
        Me.avDm2.Text = "O"
        '
        'lblNameDm2
        '
        Me.lblNameDm2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblNameDm2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblNameDm2.Location = New System.Drawing.Point(52, 14)
        Me.lblNameDm2.Name = "lblNameDm2"
        Me.lblNameDm2.Size = New System.Drawing.Size(140, 20)
        Me.lblNameDm2.TabIndex = 1
        Me.lblNameDm2.Text = "Omar K."
        '
        'rowDm3
        '
        Me.rowDm3.BackColor = System.Drawing.Color.Transparent
        Me.rowDm3.BorderThickness = 0
        Me.rowDm3.Controls.Add(Me.avDm3)
        Me.rowDm3.Controls.Add(Me.lblNameDm3)
        Me.rowDm3.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.rowDm3.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rowDm3.Location = New System.Drawing.Point(12, 564)
        Me.rowDm3.Name = "rowDm3"
        Me.rowDm3.Padding = New System.Windows.Forms.Padding(6)
        Me.rowDm3.Size = New System.Drawing.Size(236, 48)
        Me.rowDm3.TabIndex = 7
        '
        'avDm3
        '
        Me.avDm3.BackColor = System.Drawing.Color.Transparent
        Me.avDm3.BorderRadius = 9999
        Me.avDm3.Circular = True
        Me.avDm3.ClipImage = True
        Me.avDm3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avDm3.FillColor = System.Drawing.Color.Transparent
        Me.avDm3.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.avDm3.ForeColor = System.Drawing.Color.White
        Me.avDm3.HoverColor = System.Drawing.Color.Transparent
        Me.avDm3.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avDm3.ImagePadding = 0
        Me.avDm3.Location = New System.Drawing.Point(12, 10)
        Me.avDm3.Name = "avDm3"
        Me.avDm3.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avDm3.PressedColor = System.Drawing.Color.Transparent
        Me.avDm3.RingColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.avDm3.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.avDm3.RingThickness = 2
        Me.avDm3.Size = New System.Drawing.Size(28, 28)
        Me.avDm3.TabIndex = 0
        Me.avDm3.Text = "N"
        '
        'lblNameDm3
        '
        Me.lblNameDm3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblNameDm3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblNameDm3.Location = New System.Drawing.Point(52, 14)
        Me.lblNameDm3.Name = "lblNameDm3"
        Me.lblNameDm3.Size = New System.Drawing.Size(140, 20)
        Me.lblNameDm3.TabIndex = 1
        Me.lblNameDm3.Text = "Nadia S."
        '
        'lblWorkspace
        '
        Me.lblWorkspace.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Bold)
        Me.lblWorkspace.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblWorkspace.Location = New System.Drawing.Point(16, 14)
        Me.lblWorkspace.Name = "lblWorkspace"
        Me.lblWorkspace.Size = New System.Drawing.Size(170, 24)
        Me.lblWorkspace.TabIndex = 8
        Me.lblWorkspace.Text = "Flow Space"
        '
        'btnAddProj
        '
        Me.btnAddProj.ColorHover = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.btnAddProj.ColorNone = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.btnAddProj.CornerRadius = 15
        Me.btnAddProj.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnAddProj.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnAddProj.HoverEffect = monstermcGuiDll.MHoverEffectStyle.CenterFill
        Me.btnAddProj.Location = New System.Drawing.Point(214, 12)
        Me.btnAddProj.Name = "btnAddProj"
        Me.btnAddProj.Size = New System.Drawing.Size(30, 30)
        Me.btnAddProj.TabIndex = 9
        Me.btnAddProj.Text = "+"
        Me.btnAddProj.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        '
        'sepSidebar1
        '
        Me.sepSidebar1.BackColor = System.Drawing.Color.Transparent
        Me.sepSidebar1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepSidebar1.LineColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.sepSidebar1.Location = New System.Drawing.Point(0, 52)
        Me.sepSidebar1.Name = "sepSidebar1"
        Me.sepSidebar1.Size = New System.Drawing.Size(260, 8)
        Me.sepSidebar1.TabIndex = 10
        Me.sepSidebar1.TabStop = False
        '
        'lblPinnedHdr
        '
        Me.lblPinnedHdr.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.lblPinnedHdr.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblPinnedHdr.Location = New System.Drawing.Point(16, 64)
        Me.lblPinnedHdr.Name = "lblPinnedHdr"
        Me.lblPinnedHdr.Size = New System.Drawing.Size(200, 18)
        Me.lblPinnedHdr.TabIndex = 11
        Me.lblPinnedHdr.Text = "PINNED"
        '
        'lblProjHdr
        '
        Me.lblProjHdr.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.lblProjHdr.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblProjHdr.Location = New System.Drawing.Point(16, 214)
        Me.lblProjHdr.Name = "lblProjHdr"
        Me.lblProjHdr.Size = New System.Drawing.Size(200, 18)
        Me.lblProjHdr.TabIndex = 12
        Me.lblProjHdr.Text = "PROJECTS"
        '
        'sepSidebar2
        '
        Me.sepSidebar2.BackColor = System.Drawing.Color.Transparent
        Me.sepSidebar2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepSidebar2.LineColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.sepSidebar2.Location = New System.Drawing.Point(16, 418)
        Me.sepSidebar2.Name = "sepSidebar2"
        Me.sepSidebar2.Size = New System.Drawing.Size(228, 2)
        Me.sepSidebar2.TabIndex = 13
        Me.sepSidebar2.TabStop = False
        '
        'lblDmHdr
        '
        Me.lblDmHdr.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.lblDmHdr.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblDmHdr.Location = New System.Drawing.Point(16, 432)
        Me.lblDmHdr.Name = "lblDmHdr"
        Me.lblDmHdr.Size = New System.Drawing.Size(200, 18)
        Me.lblDmHdr.TabIndex = 14
        Me.lblDmHdr.Text = "DIRECT MESSAGES"
        '
        'mainArea
        '
        Me.mainArea.BackColor = System.Drawing.Color.Transparent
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
        Me.mainArea.Location = New System.Drawing.Point(324, 64)
        Me.mainArea.Name = "mainArea"
        Me.mainArea.Padding = New System.Windows.Forms.Padding(8)
        Me.mainArea.Size = New System.Drawing.Size(816, 836)
        Me.mainArea.TabIndex = 3
        '
        'lblProjectTitle
        '
        Me.lblProjectTitle.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.lblProjectTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblProjectTitle.Location = New System.Drawing.Point(20, 12)
        Me.lblProjectTitle.Name = "lblProjectTitle"
        Me.lblProjectTitle.Size = New System.Drawing.Size(340, 26)
        Me.lblProjectTitle.TabIndex = 0
        Me.lblProjectTitle.Text = "Website Redesign"
        '
        'lblProjectMeta
        '
        Me.lblProjectMeta.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblProjectMeta.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblProjectMeta.Location = New System.Drawing.Point(20, 40)
        Me.lblProjectMeta.Name = "lblProjectMeta"
        Me.lblProjectMeta.Size = New System.Drawing.Size(300, 18)
        Me.lblProjectMeta.TabIndex = 1
        Me.lblProjectMeta.Text = "List in Flow Space  ·  Public"
        '
        'avStack1
        '
        Me.avStack1.BackColor = System.Drawing.Color.Transparent
        Me.avStack1.BorderRadius = 9999
        Me.avStack1.Circular = True
        Me.avStack1.ClipImage = True
        Me.avStack1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avStack1.FillColor = System.Drawing.Color.Transparent
        Me.avStack1.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.avStack1.ForeColor = System.Drawing.Color.White
        Me.avStack1.HoverColor = System.Drawing.Color.Transparent
        Me.avStack1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avStack1.ImagePadding = 0
        Me.avStack1.Location = New System.Drawing.Point(372, 17)
        Me.avStack1.Name = "avStack1"
        Me.avStack1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avStack1.PressedColor = System.Drawing.Color.Transparent
        Me.avStack1.RingColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.avStack1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.avStack1.RingThickness = 2
        Me.avStack1.Size = New System.Drawing.Size(30, 30)
        Me.avStack1.TabIndex = 2
        Me.avStack1.Text = "A"
        '
        'avStack2
        '
        Me.avStack2.BackColor = System.Drawing.Color.Transparent
        Me.avStack2.BorderRadius = 9999
        Me.avStack2.Circular = True
        Me.avStack2.ClipImage = True
        Me.avStack2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avStack2.FillColor = System.Drawing.Color.Transparent
        Me.avStack2.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.avStack2.ForeColor = System.Drawing.Color.White
        Me.avStack2.HoverColor = System.Drawing.Color.Transparent
        Me.avStack2.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avStack2.ImagePadding = 0
        Me.avStack2.Location = New System.Drawing.Point(392, 17)
        Me.avStack2.Name = "avStack2"
        Me.avStack2.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avStack2.PressedColor = System.Drawing.Color.Transparent
        Me.avStack2.RingColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.avStack2.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.avStack2.RingThickness = 2
        Me.avStack2.Size = New System.Drawing.Size(30, 30)
        Me.avStack2.TabIndex = 3
        Me.avStack2.Text = "B"
        '
        'avStack3
        '
        Me.avStack3.BackColor = System.Drawing.Color.Transparent
        Me.avStack3.BorderRadius = 9999
        Me.avStack3.Circular = True
        Me.avStack3.ClipImage = True
        Me.avStack3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avStack3.FillColor = System.Drawing.Color.Transparent
        Me.avStack3.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.avStack3.ForeColor = System.Drawing.Color.White
        Me.avStack3.HoverColor = System.Drawing.Color.Transparent
        Me.avStack3.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avStack3.ImagePadding = 0
        Me.avStack3.Location = New System.Drawing.Point(412, 17)
        Me.avStack3.Name = "avStack3"
        Me.avStack3.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avStack3.PressedColor = System.Drawing.Color.Transparent
        Me.avStack3.RingColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.avStack3.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.avStack3.RingThickness = 2
        Me.avStack3.Size = New System.Drawing.Size(30, 30)
        Me.avStack3.TabIndex = 4
        Me.avStack3.Text = "C"
        '
        'btnJoin
        '
        Me.btnJoin.ColorHover = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.btnJoin.ColorNone = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.btnJoin.CornerRadius = 10
        Me.btnJoin.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnJoin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnJoin.HoverEffect = monstermcGuiDll.MHoverEffectStyle.CenterFill
        Me.btnJoin.Location = New System.Drawing.Point(452, 16)
        Me.btnJoin.Name = "btnJoin"
        Me.btnJoin.Size = New System.Drawing.Size(70, 34)
        Me.btnJoin.TabIndex = 5
        Me.btnJoin.Text = "Join"
        Me.btnJoin.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        '
        'lblMembers
        '
        Me.lblMembers.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblMembers.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblMembers.Location = New System.Drawing.Point(538, 16)
        Me.lblMembers.Name = "lblMembers"
        Me.lblMembers.Size = New System.Drawing.Size(60, 34)
        Me.lblMembers.TabIndex = 6
        Me.lblMembers.Text = "👥 24"
        '
        'btnBellMain
        '
        Me.btnBellMain.ColorHover = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.btnBellMain.ColorNone = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.btnBellMain.CornerRadius = 10
        Me.btnBellMain.Font = New System.Drawing.Font("Segoe UI Emoji", 10.0!)
        Me.btnBellMain.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnBellMain.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnBellMain.Location = New System.Drawing.Point(602, 16)
        Me.btnBellMain.Name = "btnBellMain"
        Me.btnBellMain.Size = New System.Drawing.Size(36, 36)
        Me.btnBellMain.TabIndex = 7
        Me.btnBellMain.Text = "🔔"
        Me.btnBellMain.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        '
        'badgeBellMain
        '
        Me.badgeBellMain.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.badgeBellMain.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.badgeBellMain.ForeColor = System.Drawing.Color.White
        Me.badgeBellMain.Location = New System.Drawing.Point(638, 12)
        Me.badgeBellMain.Name = "badgeBellMain"
        Me.badgeBellMain.RingColor = System.Drawing.Color.White
        Me.badgeBellMain.Size = New System.Drawing.Size(18, 18)
        Me.badgeBellMain.TabIndex = 8
        Me.badgeBellMain.Value = 2
        Me.badgeBellMain.Visible = False
        '
        'btnShare
        '
        Me.btnShare.BackColor = System.Drawing.Color.Transparent
        Me.btnShare.BorderRadius = 10
        Me.btnShare.FillColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.btnShare.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.btnShare.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnShare.ForeColor = System.Drawing.Color.White
        Me.btnShare.HoverColor = System.Drawing.Color.FromArgb(CType(CType(119, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnShare.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnShare.Location = New System.Drawing.Point(660, 16)
        Me.btnShare.Name = "btnShare"
        Me.btnShare.Size = New System.Drawing.Size(84, 34)
        Me.btnShare.TabIndex = 9
        Me.btnShare.Text = "Share"
        '
        'btnPanelToggle
        '
        Me.btnPanelToggle.ColorHover = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.btnPanelToggle.ColorNone = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.btnPanelToggle.CornerRadius = 10
        Me.btnPanelToggle.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnPanelToggle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnPanelToggle.HoverEffect = monstermcGuiDll.MHoverEffectStyle.BorderTrace
        Me.btnPanelToggle.Location = New System.Drawing.Point(760, 16)
        Me.btnPanelToggle.Name = "btnPanelToggle"
        Me.btnPanelToggle.Size = New System.Drawing.Size(36, 36)
        Me.btnPanelToggle.TabIndex = 10
        Me.btnPanelToggle.Text = "▤"
        Me.btnPanelToggle.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        '
        'sepMainHeader
        '
        Me.sepMainHeader.BackColor = System.Drawing.Color.Transparent
        Me.sepMainHeader.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepMainHeader.LineColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.sepMainHeader.Location = New System.Drawing.Point(0, 72)
        Me.sepMainHeader.Name = "sepMainHeader"
        Me.sepMainHeader.Size = New System.Drawing.Size(816, 2)
        Me.sepMainHeader.TabIndex = 11
        Me.sepMainHeader.TabStop = False
        '
        'tabList
        '
        Me.tabList.BackColor = System.Drawing.Color.Transparent
        Me.tabList.Checkable = True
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
        Me.tabList.Size = New System.Drawing.Size(78, 32)
        Me.tabList.TabIndex = 12
        Me.tabList.Text = "List"
        '
        'tabBoard
        '
        Me.tabBoard.BackColor = System.Drawing.Color.Transparent
        Me.tabBoard.Checkable = True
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
        Me.tabBoard.Size = New System.Drawing.Size(84, 32)
        Me.tabBoard.TabIndex = 13
        Me.tabBoard.Text = "Board"
        '
        'tabGantt
        '
        Me.tabGantt.BackColor = System.Drawing.Color.Transparent
        Me.tabGantt.Checkable = True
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
        Me.tabGantt.Size = New System.Drawing.Size(84, 32)
        Me.tabGantt.TabIndex = 14
        Me.tabGantt.Text = "Gantt"
        '
        'tabCalendar
        '
        Me.tabCalendar.BackColor = System.Drawing.Color.Transparent
        Me.tabCalendar.Checkable = True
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
        Me.tabCalendar.Size = New System.Drawing.Size(102, 32)
        Me.tabCalendar.TabIndex = 15
        Me.tabCalendar.Text = "Calendar"
        '
        'tabDoc
        '
        Me.tabDoc.BackColor = System.Drawing.Color.Transparent
        Me.tabDoc.Checkable = True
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
        Me.tabDoc.Size = New System.Drawing.Size(72, 32)
        Me.tabDoc.TabIndex = 16
        Me.tabDoc.Text = "Doc"
        '
        'chipStatus
        '
        Me.chipStatus.BackColor = System.Drawing.Color.Transparent
        Me.chipStatus.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.chipStatus.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.chipStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.chipStatus.HoverColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipStatus.ImageSize = 18
        Me.chipStatus.ImageSpacing = 6
        Me.chipStatus.Location = New System.Drawing.Point(20, 130)
        Me.chipStatus.Name = "chipStatus"
        Me.chipStatus.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipStatus.Size = New System.Drawing.Size(92, 28)
        Me.chipStatus.TabIndex = 17
        Me.chipStatus.Text = "● Status"
        '
        'chipAssignee
        '
        Me.chipAssignee.BackColor = System.Drawing.Color.Transparent
        Me.chipAssignee.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.chipAssignee.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.chipAssignee.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.chipAssignee.HoverColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipAssignee.ImageSize = 18
        Me.chipAssignee.ImageSpacing = 6
        Me.chipAssignee.Location = New System.Drawing.Point(120, 130)
        Me.chipAssignee.Name = "chipAssignee"
        Me.chipAssignee.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipAssignee.Size = New System.Drawing.Size(106, 28)
        Me.chipAssignee.TabIndex = 18
        Me.chipAssignee.Text = "👤 Assignee"
        '
        'chipType
        '
        Me.chipType.BackColor = System.Drawing.Color.Transparent
        Me.chipType.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.chipType.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.chipType.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.chipType.HoverColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipType.ImageSize = 18
        Me.chipType.ImageSpacing = 6
        Me.chipType.Location = New System.Drawing.Point(234, 130)
        Me.chipType.Name = "chipType"
        Me.chipType.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipType.Size = New System.Drawing.Size(78, 28)
        Me.chipType.TabIndex = 19
        Me.chipType.Text = "🏷 Type"
        '
        'chipPriority
        '
        Me.chipPriority.BackColor = System.Drawing.Color.Transparent
        Me.chipPriority.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.chipPriority.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.chipPriority.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.chipPriority.HoverColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chipPriority.ImageSize = 18
        Me.chipPriority.ImageSpacing = 6
        Me.chipPriority.Location = New System.Drawing.Point(320, 130)
        Me.chipPriority.Name = "chipPriority"
        Me.chipPriority.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chipPriority.Size = New System.Drawing.Size(106, 28)
        Me.chipPriority.TabIndex = 20
        Me.chipPriority.Text = "⚠ Priority"
        '
        'task1
        '
        Me.task1.BackColor = System.Drawing.Color.Transparent
        Me.task1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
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
        Me.accentTask1.BorderRadius = 0
        Me.accentTask1.BorderThickness = 0
        Me.accentTask1.FillColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.accentTask1.Location = New System.Drawing.Point(0, 0)
        Me.accentTask1.Name = "accentTask1"
        Me.accentTask1.Padding = New System.Windows.Forms.Padding(6)
        Me.accentTask1.Size = New System.Drawing.Size(8, 64)
        Me.accentTask1.TabIndex = 0
        '
        'chkTask1
        '
        Me.chkTask1.BackColor = System.Drawing.Color.Transparent
        Me.chkTask1.BorderRadius = 9999
        Me.chkTask1.CheckOnClick = True
        Me.chkTask1.Circular = True
        Me.chkTask1.ClipImage = True
        Me.chkTask1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.chkTask1.FillColor = System.Drawing.Color.Transparent
        Me.chkTask1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.chkTask1.ForeColor = System.Drawing.Color.White
        Me.chkTask1.HoverColor = System.Drawing.Color.Transparent
        Me.chkTask1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.chkTask1.ImagePadding = 0
        Me.chkTask1.Location = New System.Drawing.Point(24, 20)
        Me.chkTask1.Name = "chkTask1"
        Me.chkTask1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.chkTask1.PressedColor = System.Drawing.Color.Transparent
        Me.chkTask1.RingColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.chkTask1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.chkTask1.RingThickness = 2
        Me.chkTask1.Size = New System.Drawing.Size(24, 24)
        Me.chkTask1.TabIndex = 1
        '
        'lblTaskName1
        '
        Me.lblTaskName1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblTaskName1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblTaskName1.Location = New System.Drawing.Point(62, 10)
        Me.lblTaskName1.Name = "lblTaskName1"
        Me.lblTaskName1.Size = New System.Drawing.Size(280, 20)
        Me.lblTaskName1.TabIndex = 2
        Me.lblTaskName1.Text = "Design new banner components"
        '
        'barProgress1
        '
        Me.barProgress1.BackColor = System.Drawing.Color.Transparent
        Me.barProgress1.BarColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.barProgress1.BorderRadius = 3
        Me.barProgress1.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.barProgress1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.barProgress1.Location = New System.Drawing.Point(62, 36)
        Me.barProgress1.Name = "barProgress1"
        Me.barProgress1.Size = New System.Drawing.Size(220, 6)
        Me.barProgress1.TabIndex = 3
        Me.barProgress1.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.barProgress1.Value = 65.0!
        '
        'pillStatus1
        '
        Me.pillStatus1.BackColor = System.Drawing.Color.Transparent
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
        Me.pillStatus1.Size = New System.Drawing.Size(120, 24)
        Me.pillStatus1.TabIndex = 4
        Me.pillStatus1.Text = "In Progress"
        '
        'avTask1_0
        '
        Me.avTask1_0.BackColor = System.Drawing.Color.Transparent
        Me.avTask1_0.BorderRadius = 9999
        Me.avTask1_0.Circular = True
        Me.avTask1_0.ClipImage = True
        Me.avTask1_0.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avTask1_0.FillColor = System.Drawing.Color.Transparent
        Me.avTask1_0.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.avTask1_0.ForeColor = System.Drawing.Color.White
        Me.avTask1_0.HoverColor = System.Drawing.Color.Transparent
        Me.avTask1_0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avTask1_0.ImagePadding = 0
        Me.avTask1_0.Location = New System.Drawing.Point(470, 19)
        Me.avTask1_0.Name = "avTask1_0"
        Me.avTask1_0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask1_0.PressedColor = System.Drawing.Color.Transparent
        Me.avTask1_0.RingColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.avTask1_0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.avTask1_0.RingThickness = 2
        Me.avTask1_0.Size = New System.Drawing.Size(26, 26)
        Me.avTask1_0.TabIndex = 5
        Me.avTask1_0.Text = "A"
        '
        'avTask1_1
        '
        Me.avTask1_1.BackColor = System.Drawing.Color.Transparent
        Me.avTask1_1.BorderRadius = 9999
        Me.avTask1_1.Circular = True
        Me.avTask1_1.ClipImage = True
        Me.avTask1_1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avTask1_1.FillColor = System.Drawing.Color.Transparent
        Me.avTask1_1.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.avTask1_1.ForeColor = System.Drawing.Color.White
        Me.avTask1_1.HoverColor = System.Drawing.Color.Transparent
        Me.avTask1_1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avTask1_1.ImagePadding = 0
        Me.avTask1_1.Location = New System.Drawing.Point(490, 19)
        Me.avTask1_1.Name = "avTask1_1"
        Me.avTask1_1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask1_1.PressedColor = System.Drawing.Color.Transparent
        Me.avTask1_1.RingColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.avTask1_1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.avTask1_1.RingThickness = 2
        Me.avTask1_1.Size = New System.Drawing.Size(26, 26)
        Me.avTask1_1.TabIndex = 6
        Me.avTask1_1.Text = "B"
        '
        'lblDue1
        '
        Me.lblDue1.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblDue1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblDue1.Location = New System.Drawing.Point(600, 23)
        Me.lblDue1.Name = "lblDue1"
        Me.lblDue1.Size = New System.Drawing.Size(60, 18)
        Me.lblDue1.TabIndex = 7
        Me.lblDue1.Text = "Apr 10"
        '
        'lblFlag1
        '
        Me.lblFlag1.Font = New System.Drawing.Font("Segoe UI Emoji", 10.0!)
        Me.lblFlag1.Location = New System.Drawing.Point(690, 22)
        Me.lblFlag1.Name = "lblFlag1"
        Me.lblFlag1.Size = New System.Drawing.Size(24, 20)
        Me.lblFlag1.TabIndex = 8
        Me.lblFlag1.Text = "🚩"
        '
        'task2
        '
        Me.task2.BackColor = System.Drawing.Color.Transparent
        Me.task2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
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
        Me.accentTask2.BorderRadius = 0
        Me.accentTask2.BorderThickness = 0
        Me.accentTask2.FillColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.accentTask2.Location = New System.Drawing.Point(0, 0)
        Me.accentTask2.Name = "accentTask2"
        Me.accentTask2.Padding = New System.Windows.Forms.Padding(6)
        Me.accentTask2.Size = New System.Drawing.Size(8, 64)
        Me.accentTask2.TabIndex = 0
        '
        'chkTask2
        '
        Me.chkTask2.BackColor = System.Drawing.Color.Transparent
        Me.chkTask2.BorderRadius = 9999
        Me.chkTask2.CheckOnClick = True
        Me.chkTask2.Circular = True
        Me.chkTask2.ClipImage = True
        Me.chkTask2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.chkTask2.FillColor = System.Drawing.Color.Transparent
        Me.chkTask2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.chkTask2.ForeColor = System.Drawing.Color.White
        Me.chkTask2.HoverColor = System.Drawing.Color.Transparent
        Me.chkTask2.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.chkTask2.ImagePadding = 0
        Me.chkTask2.Location = New System.Drawing.Point(24, 20)
        Me.chkTask2.Name = "chkTask2"
        Me.chkTask2.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.chkTask2.PressedColor = System.Drawing.Color.Transparent
        Me.chkTask2.RingColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.chkTask2.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.chkTask2.RingThickness = 2
        Me.chkTask2.Size = New System.Drawing.Size(24, 24)
        Me.chkTask2.TabIndex = 1
        '
        'lblTaskName2
        '
        Me.lblTaskName2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblTaskName2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblTaskName2.Location = New System.Drawing.Point(62, 10)
        Me.lblTaskName2.Name = "lblTaskName2"
        Me.lblTaskName2.Size = New System.Drawing.Size(280, 20)
        Me.lblTaskName2.TabIndex = 2
        Me.lblTaskName2.Text = "Fix SSO login bug"
        '
        'barProgress2
        '
        Me.barProgress2.BackColor = System.Drawing.Color.Transparent
        Me.barProgress2.BarColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.barProgress2.BorderRadius = 3
        Me.barProgress2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.barProgress2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.barProgress2.Location = New System.Drawing.Point(62, 36)
        Me.barProgress2.Name = "barProgress2"
        Me.barProgress2.Size = New System.Drawing.Size(220, 6)
        Me.barProgress2.TabIndex = 3
        Me.barProgress2.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.barProgress2.Value = 90.0!
        '
        'pillStatus2
        '
        Me.pillStatus2.BackColor = System.Drawing.Color.Transparent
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
        Me.pillStatus2.Size = New System.Drawing.Size(90, 24)
        Me.pillStatus2.TabIndex = 4
        Me.pillStatus2.Text = "Review"
        '
        'avTask2_0
        '
        Me.avTask2_0.BackColor = System.Drawing.Color.Transparent
        Me.avTask2_0.BorderRadius = 9999
        Me.avTask2_0.Circular = True
        Me.avTask2_0.ClipImage = True
        Me.avTask2_0.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avTask2_0.FillColor = System.Drawing.Color.Transparent
        Me.avTask2_0.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.avTask2_0.ForeColor = System.Drawing.Color.White
        Me.avTask2_0.HoverColor = System.Drawing.Color.Transparent
        Me.avTask2_0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avTask2_0.ImagePadding = 0
        Me.avTask2_0.Location = New System.Drawing.Point(470, 19)
        Me.avTask2_0.Name = "avTask2_0"
        Me.avTask2_0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask2_0.PressedColor = System.Drawing.Color.Transparent
        Me.avTask2_0.RingColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.avTask2_0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.avTask2_0.RingThickness = 2
        Me.avTask2_0.Size = New System.Drawing.Size(26, 26)
        Me.avTask2_0.TabIndex = 5
        Me.avTask2_0.Text = "A"
        '
        'lblDue2
        '
        Me.lblDue2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblDue2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblDue2.Location = New System.Drawing.Point(600, 23)
        Me.lblDue2.Name = "lblDue2"
        Me.lblDue2.Size = New System.Drawing.Size(60, 18)
        Me.lblDue2.TabIndex = 6
        Me.lblDue2.Text = "Apr 8"
        '
        'lblFlag2
        '
        Me.lblFlag2.Font = New System.Drawing.Font("Segoe UI Emoji", 10.0!)
        Me.lblFlag2.Location = New System.Drawing.Point(690, 22)
        Me.lblFlag2.Name = "lblFlag2"
        Me.lblFlag2.Size = New System.Drawing.Size(24, 20)
        Me.lblFlag2.TabIndex = 7
        Me.lblFlag2.Text = "🚩"
        '
        'task3
        '
        Me.task3.BackColor = System.Drawing.Color.Transparent
        Me.task3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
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
        Me.accentTask3.BorderRadius = 0
        Me.accentTask3.BorderThickness = 0
        Me.accentTask3.FillColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.accentTask3.Location = New System.Drawing.Point(0, 0)
        Me.accentTask3.Name = "accentTask3"
        Me.accentTask3.Padding = New System.Windows.Forms.Padding(6)
        Me.accentTask3.Size = New System.Drawing.Size(8, 64)
        Me.accentTask3.TabIndex = 0
        '
        'chkTask3
        '
        Me.chkTask3.BackColor = System.Drawing.Color.Transparent
        Me.chkTask3.BorderRadius = 9999
        Me.chkTask3.CheckOnClick = True
        Me.chkTask3.Circular = True
        Me.chkTask3.ClipImage = True
        Me.chkTask3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.chkTask3.FillColor = System.Drawing.Color.Transparent
        Me.chkTask3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.chkTask3.ForeColor = System.Drawing.Color.White
        Me.chkTask3.HoverColor = System.Drawing.Color.Transparent
        Me.chkTask3.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.chkTask3.ImagePadding = 0
        Me.chkTask3.Location = New System.Drawing.Point(24, 20)
        Me.chkTask3.Name = "chkTask3"
        Me.chkTask3.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.chkTask3.PressedColor = System.Drawing.Color.Transparent
        Me.chkTask3.RingColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.chkTask3.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.chkTask3.RingThickness = 2
        Me.chkTask3.Size = New System.Drawing.Size(24, 24)
        Me.chkTask3.TabIndex = 1
        '
        'lblTaskName3
        '
        Me.lblTaskName3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblTaskName3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblTaskName3.Location = New System.Drawing.Point(62, 10)
        Me.lblTaskName3.Name = "lblTaskName3"
        Me.lblTaskName3.Size = New System.Drawing.Size(280, 20)
        Me.lblTaskName3.TabIndex = 2
        Me.lblTaskName3.Text = "Update onboarding flow"
        '
        'barProgress3
        '
        Me.barProgress3.BackColor = System.Drawing.Color.Transparent
        Me.barProgress3.BarColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.barProgress3.BorderRadius = 3
        Me.barProgress3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.barProgress3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.barProgress3.Location = New System.Drawing.Point(62, 36)
        Me.barProgress3.Name = "barProgress3"
        Me.barProgress3.Size = New System.Drawing.Size(220, 6)
        Me.barProgress3.TabIndex = 3
        Me.barProgress3.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.barProgress3.Value = 10.0!
        '
        'pillStatus3
        '
        Me.pillStatus3.BackColor = System.Drawing.Color.Transparent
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
        Me.pillStatus3.Size = New System.Drawing.Size(84, 24)
        Me.pillStatus3.TabIndex = 4
        Me.pillStatus3.Text = "To Do"
        '
        'avTask3_0
        '
        Me.avTask3_0.BackColor = System.Drawing.Color.Transparent
        Me.avTask3_0.BorderRadius = 9999
        Me.avTask3_0.Circular = True
        Me.avTask3_0.ClipImage = True
        Me.avTask3_0.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avTask3_0.FillColor = System.Drawing.Color.Transparent
        Me.avTask3_0.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.avTask3_0.ForeColor = System.Drawing.Color.White
        Me.avTask3_0.HoverColor = System.Drawing.Color.Transparent
        Me.avTask3_0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avTask3_0.ImagePadding = 0
        Me.avTask3_0.Location = New System.Drawing.Point(470, 19)
        Me.avTask3_0.Name = "avTask3_0"
        Me.avTask3_0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask3_0.PressedColor = System.Drawing.Color.Transparent
        Me.avTask3_0.RingColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.avTask3_0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.avTask3_0.RingThickness = 2
        Me.avTask3_0.Size = New System.Drawing.Size(26, 26)
        Me.avTask3_0.TabIndex = 5
        Me.avTask3_0.Text = "A"
        '
        'lblDue3
        '
        Me.lblDue3.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblDue3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblDue3.Location = New System.Drawing.Point(600, 23)
        Me.lblDue3.Name = "lblDue3"
        Me.lblDue3.Size = New System.Drawing.Size(60, 18)
        Me.lblDue3.TabIndex = 6
        Me.lblDue3.Text = "Apr 14"
        '
        'task4
        '
        Me.task4.BackColor = System.Drawing.Color.Transparent
        Me.task4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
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
        Me.accentTask4.BorderRadius = 0
        Me.accentTask4.BorderThickness = 0
        Me.accentTask4.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.accentTask4.Location = New System.Drawing.Point(0, 0)
        Me.accentTask4.Name = "accentTask4"
        Me.accentTask4.Padding = New System.Windows.Forms.Padding(6)
        Me.accentTask4.Size = New System.Drawing.Size(8, 64)
        Me.accentTask4.TabIndex = 0
        '
        'chkTask4
        '
        Me.chkTask4.BackColor = System.Drawing.Color.Transparent
        Me.chkTask4.BorderRadius = 9999
        Me.chkTask4.CheckOnClick = True
        Me.chkTask4.Circular = True
        Me.chkTask4.ClipImage = True
        Me.chkTask4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.chkTask4.FillColor = System.Drawing.Color.Transparent
        Me.chkTask4.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.chkTask4.ForeColor = System.Drawing.Color.White
        Me.chkTask4.HoverColor = System.Drawing.Color.Transparent
        Me.chkTask4.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.chkTask4.ImagePadding = 0
        Me.chkTask4.Location = New System.Drawing.Point(24, 20)
        Me.chkTask4.Name = "chkTask4"
        Me.chkTask4.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.chkTask4.PressedColor = System.Drawing.Color.Transparent
        Me.chkTask4.RingColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.chkTask4.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.chkTask4.RingThickness = 2
        Me.chkTask4.Size = New System.Drawing.Size(24, 24)
        Me.chkTask4.TabIndex = 1
        Me.chkTask4.Text = "✓"
        '
        'lblTaskName4
        '
        Me.lblTaskName4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblTaskName4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblTaskName4.Location = New System.Drawing.Point(62, 10)
        Me.lblTaskName4.Name = "lblTaskName4"
        Me.lblTaskName4.Size = New System.Drawing.Size(280, 20)
        Me.lblTaskName4.TabIndex = 2
        Me.lblTaskName4.Text = "Write Q2 release notes"
        '
        'barProgress4
        '
        Me.barProgress4.BackColor = System.Drawing.Color.Transparent
        Me.barProgress4.BarColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.barProgress4.BorderRadius = 3
        Me.barProgress4.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.barProgress4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.barProgress4.Location = New System.Drawing.Point(62, 36)
        Me.barProgress4.Name = "barProgress4"
        Me.barProgress4.Size = New System.Drawing.Size(220, 6)
        Me.barProgress4.TabIndex = 3
        Me.barProgress4.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.barProgress4.Value = 100.0!
        '
        'pillStatus4
        '
        Me.pillStatus4.BackColor = System.Drawing.Color.Transparent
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
        Me.pillStatus4.Size = New System.Drawing.Size(78, 24)
        Me.pillStatus4.TabIndex = 4
        Me.pillStatus4.Text = "Done"
        '
        'avTask4_0
        '
        Me.avTask4_0.BackColor = System.Drawing.Color.Transparent
        Me.avTask4_0.BorderRadius = 9999
        Me.avTask4_0.Circular = True
        Me.avTask4_0.ClipImage = True
        Me.avTask4_0.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avTask4_0.FillColor = System.Drawing.Color.Transparent
        Me.avTask4_0.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.avTask4_0.ForeColor = System.Drawing.Color.White
        Me.avTask4_0.HoverColor = System.Drawing.Color.Transparent
        Me.avTask4_0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avTask4_0.ImagePadding = 0
        Me.avTask4_0.Location = New System.Drawing.Point(470, 19)
        Me.avTask4_0.Name = "avTask4_0"
        Me.avTask4_0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask4_0.PressedColor = System.Drawing.Color.Transparent
        Me.avTask4_0.RingColor = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.avTask4_0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.avTask4_0.RingThickness = 2
        Me.avTask4_0.Size = New System.Drawing.Size(26, 26)
        Me.avTask4_0.TabIndex = 5
        Me.avTask4_0.Text = "A"
        '
        'avTask4_1
        '
        Me.avTask4_1.BackColor = System.Drawing.Color.Transparent
        Me.avTask4_1.BorderRadius = 9999
        Me.avTask4_1.Circular = True
        Me.avTask4_1.ClipImage = True
        Me.avTask4_1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avTask4_1.FillColor = System.Drawing.Color.Transparent
        Me.avTask4_1.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.avTask4_1.ForeColor = System.Drawing.Color.White
        Me.avTask4_1.HoverColor = System.Drawing.Color.Transparent
        Me.avTask4_1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avTask4_1.ImagePadding = 0
        Me.avTask4_1.Location = New System.Drawing.Point(490, 19)
        Me.avTask4_1.Name = "avTask4_1"
        Me.avTask4_1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask4_1.PressedColor = System.Drawing.Color.Transparent
        Me.avTask4_1.RingColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.avTask4_1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(21, Byte), Integer))
        Me.avTask4_1.RingThickness = 2
        Me.avTask4_1.Size = New System.Drawing.Size(26, 26)
        Me.avTask4_1.TabIndex = 6
        Me.avTask4_1.Text = "B"
        '
        'lblDue4
        '
        Me.lblDue4.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblDue4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblDue4.Location = New System.Drawing.Point(600, 23)
        Me.lblDue4.Name = "lblDue4"
        Me.lblDue4.Size = New System.Drawing.Size(60, 18)
        Me.lblDue4.TabIndex = 7
        Me.lblDue4.Text = "Apr 5"
        '
        'task5
        '
        Me.task5.BackColor = System.Drawing.Color.Transparent
        Me.task5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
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
        Me.accentTask5.BorderRadius = 0
        Me.accentTask5.BorderThickness = 0
        Me.accentTask5.FillColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.accentTask5.Location = New System.Drawing.Point(0, 0)
        Me.accentTask5.Name = "accentTask5"
        Me.accentTask5.Padding = New System.Windows.Forms.Padding(6)
        Me.accentTask5.Size = New System.Drawing.Size(8, 64)
        Me.accentTask5.TabIndex = 0
        '
        'chkTask5
        '
        Me.chkTask5.BackColor = System.Drawing.Color.Transparent
        Me.chkTask5.BorderRadius = 9999
        Me.chkTask5.CheckOnClick = True
        Me.chkTask5.Circular = True
        Me.chkTask5.ClipImage = True
        Me.chkTask5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.chkTask5.FillColor = System.Drawing.Color.Transparent
        Me.chkTask5.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.chkTask5.ForeColor = System.Drawing.Color.White
        Me.chkTask5.HoverColor = System.Drawing.Color.Transparent
        Me.chkTask5.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.chkTask5.ImagePadding = 0
        Me.chkTask5.Location = New System.Drawing.Point(24, 20)
        Me.chkTask5.Name = "chkTask5"
        Me.chkTask5.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.chkTask5.PressedColor = System.Drawing.Color.Transparent
        Me.chkTask5.RingColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.chkTask5.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.chkTask5.RingThickness = 2
        Me.chkTask5.Size = New System.Drawing.Size(24, 24)
        Me.chkTask5.TabIndex = 1
        '
        'lblTaskName5
        '
        Me.lblTaskName5.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblTaskName5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblTaskName5.Location = New System.Drawing.Point(62, 10)
        Me.lblTaskName5.Name = "lblTaskName5"
        Me.lblTaskName5.Size = New System.Drawing.Size(280, 20)
        Me.lblTaskName5.TabIndex = 2
        Me.lblTaskName5.Text = "Mobile nav redesign"
        '
        'barProgress5
        '
        Me.barProgress5.BackColor = System.Drawing.Color.Transparent
        Me.barProgress5.BarColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.barProgress5.BorderRadius = 3
        Me.barProgress5.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.barProgress5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.barProgress5.Location = New System.Drawing.Point(62, 36)
        Me.barProgress5.Name = "barProgress5"
        Me.barProgress5.Size = New System.Drawing.Size(220, 6)
        Me.barProgress5.TabIndex = 3
        Me.barProgress5.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.barProgress5.Value = 40.0!
        '
        'pillStatus5
        '
        Me.pillStatus5.BackColor = System.Drawing.Color.Transparent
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
        Me.pillStatus5.Size = New System.Drawing.Size(120, 24)
        Me.pillStatus5.TabIndex = 4
        Me.pillStatus5.Text = "In Progress"
        '
        'avTask5_0
        '
        Me.avTask5_0.BackColor = System.Drawing.Color.Transparent
        Me.avTask5_0.BorderRadius = 9999
        Me.avTask5_0.Circular = True
        Me.avTask5_0.ClipImage = True
        Me.avTask5_0.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avTask5_0.FillColor = System.Drawing.Color.Transparent
        Me.avTask5_0.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.avTask5_0.ForeColor = System.Drawing.Color.White
        Me.avTask5_0.HoverColor = System.Drawing.Color.Transparent
        Me.avTask5_0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avTask5_0.ImagePadding = 0
        Me.avTask5_0.Location = New System.Drawing.Point(470, 19)
        Me.avTask5_0.Name = "avTask5_0"
        Me.avTask5_0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask5_0.PressedColor = System.Drawing.Color.Transparent
        Me.avTask5_0.RingColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.avTask5_0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.avTask5_0.RingThickness = 2
        Me.avTask5_0.Size = New System.Drawing.Size(26, 26)
        Me.avTask5_0.TabIndex = 5
        Me.avTask5_0.Text = "A"
        '
        'avTask5_1
        '
        Me.avTask5_1.BackColor = System.Drawing.Color.Transparent
        Me.avTask5_1.BorderRadius = 9999
        Me.avTask5_1.Circular = True
        Me.avTask5_1.ClipImage = True
        Me.avTask5_1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avTask5_1.FillColor = System.Drawing.Color.Transparent
        Me.avTask5_1.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.avTask5_1.ForeColor = System.Drawing.Color.White
        Me.avTask5_1.HoverColor = System.Drawing.Color.Transparent
        Me.avTask5_1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avTask5_1.ImagePadding = 0
        Me.avTask5_1.Location = New System.Drawing.Point(490, 19)
        Me.avTask5_1.Name = "avTask5_1"
        Me.avTask5_1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask5_1.PressedColor = System.Drawing.Color.Transparent
        Me.avTask5_1.RingColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.avTask5_1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.avTask5_1.RingThickness = 2
        Me.avTask5_1.Size = New System.Drawing.Size(26, 26)
        Me.avTask5_1.TabIndex = 6
        Me.avTask5_1.Text = "B"
        '
        'lblDue5
        '
        Me.lblDue5.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblDue5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblDue5.Location = New System.Drawing.Point(600, 23)
        Me.lblDue5.Name = "lblDue5"
        Me.lblDue5.Size = New System.Drawing.Size(60, 18)
        Me.lblDue5.TabIndex = 7
        Me.lblDue5.Text = "Apr 12"
        '
        'task6
        '
        Me.task6.BackColor = System.Drawing.Color.Transparent
        Me.task6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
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
        Me.accentTask6.BorderRadius = 0
        Me.accentTask6.BorderThickness = 0
        Me.accentTask6.FillColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.accentTask6.Location = New System.Drawing.Point(0, 0)
        Me.accentTask6.Name = "accentTask6"
        Me.accentTask6.Padding = New System.Windows.Forms.Padding(6)
        Me.accentTask6.Size = New System.Drawing.Size(8, 64)
        Me.accentTask6.TabIndex = 0
        '
        'chkTask6
        '
        Me.chkTask6.BackColor = System.Drawing.Color.Transparent
        Me.chkTask6.BorderRadius = 9999
        Me.chkTask6.CheckOnClick = True
        Me.chkTask6.Circular = True
        Me.chkTask6.ClipImage = True
        Me.chkTask6.Cursor = System.Windows.Forms.Cursors.Hand
        Me.chkTask6.FillColor = System.Drawing.Color.Transparent
        Me.chkTask6.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.chkTask6.ForeColor = System.Drawing.Color.White
        Me.chkTask6.HoverColor = System.Drawing.Color.Transparent
        Me.chkTask6.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.chkTask6.ImagePadding = 0
        Me.chkTask6.Location = New System.Drawing.Point(24, 20)
        Me.chkTask6.Name = "chkTask6"
        Me.chkTask6.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.chkTask6.PressedColor = System.Drawing.Color.Transparent
        Me.chkTask6.RingColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.chkTask6.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.chkTask6.RingThickness = 2
        Me.chkTask6.Size = New System.Drawing.Size(24, 24)
        Me.chkTask6.TabIndex = 1
        '
        'lblTaskName6
        '
        Me.lblTaskName6.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblTaskName6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblTaskName6.Location = New System.Drawing.Point(62, 10)
        Me.lblTaskName6.Name = "lblTaskName6"
        Me.lblTaskName6.Size = New System.Drawing.Size(280, 20)
        Me.lblTaskName6.TabIndex = 2
        Me.lblTaskName6.Text = "Collapsible threads spec"
        '
        'barProgress6
        '
        Me.barProgress6.BackColor = System.Drawing.Color.Transparent
        Me.barProgress6.BarColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.barProgress6.BorderRadius = 3
        Me.barProgress6.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.barProgress6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.barProgress6.Location = New System.Drawing.Point(62, 36)
        Me.barProgress6.Name = "barProgress6"
        Me.barProgress6.Size = New System.Drawing.Size(220, 6)
        Me.barProgress6.TabIndex = 3
        Me.barProgress6.TrackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        '
        'pillStatus6
        '
        Me.pillStatus6.BackColor = System.Drawing.Color.Transparent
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
        Me.pillStatus6.Size = New System.Drawing.Size(84, 24)
        Me.pillStatus6.TabIndex = 4
        Me.pillStatus6.Text = "To Do"
        '
        'avTask6_0
        '
        Me.avTask6_0.BackColor = System.Drawing.Color.Transparent
        Me.avTask6_0.BorderRadius = 9999
        Me.avTask6_0.Circular = True
        Me.avTask6_0.ClipImage = True
        Me.avTask6_0.Cursor = System.Windows.Forms.Cursors.Hand
        Me.avTask6_0.FillColor = System.Drawing.Color.Transparent
        Me.avTask6_0.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.avTask6_0.ForeColor = System.Drawing.Color.White
        Me.avTask6_0.HoverColor = System.Drawing.Color.Transparent
        Me.avTask6_0.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.avTask6_0.ImagePadding = 0
        Me.avTask6_0.Location = New System.Drawing.Point(470, 19)
        Me.avTask6_0.Name = "avTask6_0"
        Me.avTask6_0.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.avTask6_0.PressedColor = System.Drawing.Color.Transparent
        Me.avTask6_0.RingColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.avTask6_0.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.avTask6_0.RingThickness = 2
        Me.avTask6_0.Size = New System.Drawing.Size(26, 26)
        Me.avTask6_0.TabIndex = 5
        Me.avTask6_0.Text = "A"
        '
        'lblDue6
        '
        Me.lblDue6.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblDue6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblDue6.Location = New System.Drawing.Point(600, 23)
        Me.lblDue6.Name = "lblDue6"
        Me.lblDue6.Size = New System.Drawing.Size(60, 18)
        Me.lblDue6.TabIndex = 6
        Me.lblDue6.Text = "Apr 16"
        '
        'rightPanel
        '
        Me.rightPanel.BackColor = System.Drawing.Color.Transparent
        Me.rightPanel.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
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
        Me.rightPanel.Location = New System.Drawing.Point(1140, 64)
        Me.rightPanel.Name = "rightPanel"
        Me.rightPanel.Padding = New System.Windows.Forms.Padding(6)
        Me.rightPanel.Size = New System.Drawing.Size(360, 836)
        Me.rightPanel.TabIndex = 4
        '
        'conn1
        '
        Me.conn1.BackColor = System.Drawing.Color.Transparent
        Me.conn1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.conn1.BorderRadius = 12
        Me.conn1.Controls.Add(Me.dot1)
        Me.conn1.Controls.Add(Me.lblConnTitle1)
        Me.conn1.Controls.Add(Me.pillConn1)
        Me.conn1.Controls.Add(Me.lblConnSub1)
        Me.conn1.Controls.Add(Me.lblConnMeta1)
        Me.conn1.FillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.conn1.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.conn1.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.conn1.Location = New System.Drawing.Point(20, 166)
        Me.conn1.Name = "conn1"
        Me.conn1.Padding = New System.Windows.Forms.Padding(6)
        Me.conn1.Size = New System.Drawing.Size(320, 80)
        Me.conn1.TabIndex = 0
        '
        'dot1
        '
        Me.dot1.BackColor = System.Drawing.Color.Transparent
        Me.dot1.BorderRadius = 9999
        Me.dot1.Circular = True
        Me.dot1.ClipImage = True
        Me.dot1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.dot1.FillColor = System.Drawing.Color.Transparent
        Me.dot1.Font = New System.Drawing.Font("Segoe UI", 6.0!)
        Me.dot1.ForeColor = System.Drawing.Color.White
        Me.dot1.HoverColor = System.Drawing.Color.Transparent
        Me.dot1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.dot1.ImagePadding = 0
        Me.dot1.Location = New System.Drawing.Point(14, 14)
        Me.dot1.Name = "dot1"
        Me.dot1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.dot1.PressedColor = System.Drawing.Color.Transparent
        Me.dot1.RingColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.dot1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.dot1.RingThickness = 0
        Me.dot1.Size = New System.Drawing.Size(14, 14)
        Me.dot1.TabIndex = 0
        '
        'lblConnTitle1
        '
        Me.lblConnTitle1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblConnTitle1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblConnTitle1.Location = New System.Drawing.Point(38, 10)
        Me.lblConnTitle1.Name = "lblConnTitle1"
        Me.lblConnTitle1.Size = New System.Drawing.Size(190, 18)
        Me.lblConnTitle1.TabIndex = 1
        Me.lblConnTitle1.Text = "Login SSO Issues"
        '
        'pillConn1
        '
        Me.pillConn1.BackColor = System.Drawing.Color.Transparent
        Me.pillConn1.BorderRadius = 6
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
        Me.pillConn1.Size = New System.Drawing.Size(82, 20)
        Me.pillConn1.TabIndex = 2
        Me.pillConn1.Text = "ON HOLD"
        '
        'lblConnSub1
        '
        Me.lblConnSub1.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblConnSub1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblConnSub1.Location = New System.Drawing.Point(38, 30)
        Me.lblConnSub1.Name = "lblConnSub1"
        Me.lblConnSub1.Size = New System.Drawing.Size(270, 16)
        Me.lblConnSub1.TabIndex = 3
        Me.lblConnSub1.Text = "Milestone in Bugs Product"
        '
        'lblConnMeta1
        '
        Me.lblConnMeta1.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.lblConnMeta1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.lblConnMeta1.Location = New System.Drawing.Point(14, 54)
        Me.lblConnMeta1.Name = "lblConnMeta1"
        Me.lblConnMeta1.Size = New System.Drawing.Size(290, 16)
        Me.lblConnMeta1.TabIndex = 4
        Me.lblConnMeta1.Text = "Connected from Dean's Thread  ·  View message"
        '
        'conn2
        '
        Me.conn2.BackColor = System.Drawing.Color.Transparent
        Me.conn2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.conn2.BorderRadius = 12
        Me.conn2.Controls.Add(Me.dot2)
        Me.conn2.Controls.Add(Me.lblConnTitle2)
        Me.conn2.Controls.Add(Me.pillConn2)
        Me.conn2.Controls.Add(Me.lblConnSub2)
        Me.conn2.Controls.Add(Me.lblConnMeta2)
        Me.conn2.FillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.conn2.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.conn2.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.conn2.Location = New System.Drawing.Point(20, 256)
        Me.conn2.Name = "conn2"
        Me.conn2.Padding = New System.Windows.Forms.Padding(6)
        Me.conn2.Size = New System.Drawing.Size(320, 80)
        Me.conn2.TabIndex = 1
        '
        'dot2
        '
        Me.dot2.BackColor = System.Drawing.Color.Transparent
        Me.dot2.BorderRadius = 9999
        Me.dot2.Circular = True
        Me.dot2.ClipImage = True
        Me.dot2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.dot2.FillColor = System.Drawing.Color.Transparent
        Me.dot2.Font = New System.Drawing.Font("Segoe UI", 6.0!)
        Me.dot2.ForeColor = System.Drawing.Color.White
        Me.dot2.HoverColor = System.Drawing.Color.Transparent
        Me.dot2.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.dot2.ImagePadding = 0
        Me.dot2.Location = New System.Drawing.Point(14, 14)
        Me.dot2.Name = "dot2"
        Me.dot2.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.dot2.PressedColor = System.Drawing.Color.Transparent
        Me.dot2.RingColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.dot2.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.dot2.RingThickness = 0
        Me.dot2.Size = New System.Drawing.Size(14, 14)
        Me.dot2.TabIndex = 0
        '
        'lblConnTitle2
        '
        Me.lblConnTitle2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblConnTitle2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblConnTitle2.Location = New System.Drawing.Point(38, 10)
        Me.lblConnTitle2.Name = "lblConnTitle2"
        Me.lblConnTitle2.Size = New System.Drawing.Size(190, 18)
        Me.lblConnTitle2.TabIndex = 1
        Me.lblConnTitle2.Text = "E30A – Errors"
        '
        'pillConn2
        '
        Me.pillConn2.BackColor = System.Drawing.Color.Transparent
        Me.pillConn2.BorderRadius = 6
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
        Me.pillConn2.Size = New System.Drawing.Size(82, 20)
        Me.pillConn2.TabIndex = 2
        Me.pillConn2.Text = "TESTING"
        '
        'lblConnSub2
        '
        Me.lblConnSub2.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblConnSub2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblConnSub2.Location = New System.Drawing.Point(38, 30)
        Me.lblConnSub2.Name = "lblConnSub2"
        Me.lblConnSub2.Size = New System.Drawing.Size(270, 16)
        Me.lblConnSub2.TabIndex = 3
        Me.lblConnSub2.Text = "Task in Core – Bugs"
        '
        'lblConnMeta2
        '
        Me.lblConnMeta2.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.lblConnMeta2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.lblConnMeta2.Location = New System.Drawing.Point(14, 54)
        Me.lblConnMeta2.Name = "lblConnMeta2"
        Me.lblConnMeta2.Size = New System.Drawing.Size(290, 16)
        Me.lblConnMeta2.TabIndex = 4
        Me.lblConnMeta2.Text = "Connected from Zeb's Thread  ·  View message"
        '
        'conn3
        '
        Me.conn3.BackColor = System.Drawing.Color.Transparent
        Me.conn3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.conn3.BorderRadius = 12
        Me.conn3.Controls.Add(Me.dot3)
        Me.conn3.Controls.Add(Me.lblConnTitle3)
        Me.conn3.Controls.Add(Me.pillConn3)
        Me.conn3.Controls.Add(Me.lblConnSub3)
        Me.conn3.Controls.Add(Me.lblConnMeta3)
        Me.conn3.FillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.conn3.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.conn3.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.conn3.Location = New System.Drawing.Point(20, 378)
        Me.conn3.Name = "conn3"
        Me.conn3.Padding = New System.Windows.Forms.Padding(6)
        Me.conn3.Size = New System.Drawing.Size(320, 80)
        Me.conn3.TabIndex = 2
        '
        'dot3
        '
        Me.dot3.BackColor = System.Drawing.Color.Transparent
        Me.dot3.BorderRadius = 9999
        Me.dot3.Circular = True
        Me.dot3.ClipImage = True
        Me.dot3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.dot3.FillColor = System.Drawing.Color.Transparent
        Me.dot3.Font = New System.Drawing.Font("Segoe UI", 6.0!)
        Me.dot3.ForeColor = System.Drawing.Color.White
        Me.dot3.HoverColor = System.Drawing.Color.Transparent
        Me.dot3.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.dot3.ImagePadding = 0
        Me.dot3.Location = New System.Drawing.Point(14, 14)
        Me.dot3.Name = "dot3"
        Me.dot3.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dot3.PressedColor = System.Drawing.Color.Transparent
        Me.dot3.RingColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dot3.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dot3.RingThickness = 0
        Me.dot3.Size = New System.Drawing.Size(14, 14)
        Me.dot3.TabIndex = 0
        '
        'lblConnTitle3
        '
        Me.lblConnTitle3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblConnTitle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblConnTitle3.Location = New System.Drawing.Point(38, 10)
        Me.lblConnTitle3.Name = "lblConnTitle3"
        Me.lblConnTitle3.Size = New System.Drawing.Size(190, 18)
        Me.lblConnTitle3.TabIndex = 1
        Me.lblConnTitle3.Text = "Mobile Okta SSO Failing"
        '
        'pillConn3
        '
        Me.pillConn3.BackColor = System.Drawing.Color.Transparent
        Me.pillConn3.BorderRadius = 6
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
        Me.pillConn3.Size = New System.Drawing.Size(82, 20)
        Me.pillConn3.TabIndex = 2
        Me.pillConn3.Text = "BACKLOG"
        '
        'lblConnSub3
        '
        Me.lblConnSub3.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblConnSub3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblConnSub3.Location = New System.Drawing.Point(38, 30)
        Me.lblConnSub3.Name = "lblConnSub3"
        Me.lblConnSub3.Size = New System.Drawing.Size(270, 16)
        Me.lblConnSub3.TabIndex = 3
        Me.lblConnSub3.Text = "Task in Mobile"
        '
        'lblConnMeta3
        '
        Me.lblConnMeta3.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.lblConnMeta3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.lblConnMeta3.Location = New System.Drawing.Point(14, 54)
        Me.lblConnMeta3.Name = "lblConnMeta3"
        Me.lblConnMeta3.Size = New System.Drawing.Size(290, 16)
        Me.lblConnMeta3.TabIndex = 4
        Me.lblConnMeta3.Text = "Connected from Dean's Thread  ·  View message"
        '
        'conn4
        '
        Me.conn4.BackColor = System.Drawing.Color.Transparent
        Me.conn4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.conn4.BorderRadius = 12
        Me.conn4.Controls.Add(Me.dot4)
        Me.conn4.Controls.Add(Me.lblConnTitle4)
        Me.conn4.Controls.Add(Me.pillConn4)
        Me.conn4.Controls.Add(Me.lblConnSub4)
        Me.conn4.Controls.Add(Me.lblConnMeta4)
        Me.conn4.FillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.conn4.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.conn4.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.conn4.Location = New System.Drawing.Point(20, 468)
        Me.conn4.Name = "conn4"
        Me.conn4.Padding = New System.Windows.Forms.Padding(6)
        Me.conn4.Size = New System.Drawing.Size(320, 80)
        Me.conn4.TabIndex = 3
        '
        'dot4
        '
        Me.dot4.BackColor = System.Drawing.Color.Transparent
        Me.dot4.BorderRadius = 9999
        Me.dot4.Circular = True
        Me.dot4.ClipImage = True
        Me.dot4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.dot4.FillColor = System.Drawing.Color.Transparent
        Me.dot4.Font = New System.Drawing.Font("Segoe UI", 6.0!)
        Me.dot4.ForeColor = System.Drawing.Color.White
        Me.dot4.HoverColor = System.Drawing.Color.Transparent
        Me.dot4.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.dot4.ImagePadding = 0
        Me.dot4.Location = New System.Drawing.Point(14, 14)
        Me.dot4.Name = "dot4"
        Me.dot4.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.dot4.PressedColor = System.Drawing.Color.Transparent
        Me.dot4.RingColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.dot4.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.dot4.RingThickness = 0
        Me.dot4.Size = New System.Drawing.Size(14, 14)
        Me.dot4.TabIndex = 0
        '
        'lblConnTitle4
        '
        Me.lblConnTitle4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblConnTitle4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblConnTitle4.Location = New System.Drawing.Point(38, 10)
        Me.lblConnTitle4.Name = "lblConnTitle4"
        Me.lblConnTitle4.Size = New System.Drawing.Size(190, 18)
        Me.lblConnTitle4.TabIndex = 1
        Me.lblConnTitle4.Text = "Login SSO Issues"
        '
        'pillConn4
        '
        Me.pillConn4.BackColor = System.Drawing.Color.Transparent
        Me.pillConn4.BorderRadius = 6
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
        Me.pillConn4.Size = New System.Drawing.Size(100, 20)
        Me.pillConn4.TabIndex = 2
        Me.pillConn4.Text = "DEBUG MODE"
        '
        'lblConnSub4
        '
        Me.lblConnSub4.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblConnSub4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblConnSub4.Location = New System.Drawing.Point(38, 30)
        Me.lblConnSub4.Name = "lblConnSub4"
        Me.lblConnSub4.Size = New System.Drawing.Size(270, 16)
        Me.lblConnSub4.TabIndex = 3
        Me.lblConnSub4.Text = "Bug in Core Product"
        '
        'lblConnMeta4
        '
        Me.lblConnMeta4.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.lblConnMeta4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.lblConnMeta4.Location = New System.Drawing.Point(14, 54)
        Me.lblConnMeta4.Name = "lblConnMeta4"
        Me.lblConnMeta4.Size = New System.Drawing.Size(290, 16)
        Me.lblConnMeta4.TabIndex = 4
        Me.lblConnMeta4.Text = "Connected from Zeb's Thread  ·  View message"
        '
        'lblDetailsHdr
        '
        Me.lblDetailsHdr.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblDetailsHdr.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblDetailsHdr.Location = New System.Drawing.Point(20, 16)
        Me.lblDetailsHdr.Name = "lblDetailsHdr"
        Me.lblDetailsHdr.Size = New System.Drawing.Size(200, 26)
        Me.lblDetailsHdr.TabIndex = 4
        Me.lblDetailsHdr.Text = "Connections"
        '
        'btnCloseRight
        '
        Me.btnCloseRight.ColorHover = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnCloseRight.ColorNone = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.btnCloseRight.CornerRadius = 15
        Me.btnCloseRight.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnCloseRight.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.btnCloseRight.HoverEffect = monstermcGuiDll.MHoverEffectStyle.CenterFill
        Me.btnCloseRight.Location = New System.Drawing.Point(316, 14)
        Me.btnCloseRight.Name = "btnCloseRight"
        Me.btnCloseRight.Size = New System.Drawing.Size(30, 30)
        Me.btnCloseRight.TabIndex = 5
        Me.btnCloseRight.Text = "✕"
        Me.btnCloseRight.TextEffect = monstermcGuiDll.MHoverTextEffect.None
        '
        'tabLinked
        '
        Me.tabLinked.BackColor = System.Drawing.Color.Transparent
        Me.tabLinked.Checkable = True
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
        Me.tabLinked.Size = New System.Drawing.Size(85, 30)
        Me.tabLinked.TabIndex = 6
        Me.tabLinked.Text = "Tasks"
        '
        'tabRefs
        '
        Me.tabRefs.BackColor = System.Drawing.Color.Transparent
        Me.tabRefs.Checkable = True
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
        Me.tabRefs.Size = New System.Drawing.Size(120, 30)
        Me.tabRefs.TabIndex = 7
        Me.tabRefs.Text = "References"
        '
        'rchipStatus
        '
        Me.rchipStatus.BackColor = System.Drawing.Color.Transparent
        Me.rchipStatus.BorderRadius = 7
        Me.rchipStatus.FillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rchipStatus.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.rchipStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.rchipStatus.HoverColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rchipStatus.ImageSize = 18
        Me.rchipStatus.ImageSpacing = 6
        Me.rchipStatus.Location = New System.Drawing.Point(20, 96)
        Me.rchipStatus.Name = "rchipStatus"
        Me.rchipStatus.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.rchipStatus.Size = New System.Drawing.Size(76, 26)
        Me.rchipStatus.TabIndex = 8
        Me.rchipStatus.Text = "Status"
        '
        'rchipAssignee
        '
        Me.rchipAssignee.BackColor = System.Drawing.Color.Transparent
        Me.rchipAssignee.BorderRadius = 7
        Me.rchipAssignee.FillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rchipAssignee.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.rchipAssignee.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.rchipAssignee.HoverColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rchipAssignee.ImageSize = 18
        Me.rchipAssignee.ImageSpacing = 6
        Me.rchipAssignee.Location = New System.Drawing.Point(102, 96)
        Me.rchipAssignee.Name = "rchipAssignee"
        Me.rchipAssignee.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.rchipAssignee.Size = New System.Drawing.Size(90, 26)
        Me.rchipAssignee.TabIndex = 9
        Me.rchipAssignee.Text = "Assignee"
        '
        'rchipType
        '
        Me.rchipType.BackColor = System.Drawing.Color.Transparent
        Me.rchipType.BorderRadius = 7
        Me.rchipType.FillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rchipType.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.rchipType.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.rchipType.HoverColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rchipType.ImageSize = 18
        Me.rchipType.ImageSpacing = 6
        Me.rchipType.Location = New System.Drawing.Point(198, 96)
        Me.rchipType.Name = "rchipType"
        Me.rchipType.PressedColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.rchipType.Size = New System.Drawing.Size(97, 26)
        Me.rchipType.TabIndex = 10
        Me.rchipType.Text = "Task Type"
        '
        'sepRight1
        '
        Me.sepRight1.BackColor = System.Drawing.Color.Transparent
        Me.sepRight1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepRight1.LineColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.sepRight1.Location = New System.Drawing.Point(0, 132)
        Me.sepRight1.Name = "sepRight1"
        Me.sepRight1.Size = New System.Drawing.Size(360, 2)
        Me.sepRight1.TabIndex = 11
        Me.sepRight1.TabStop = False
        '
        'lblTodayHdr
        '
        Me.lblTodayHdr.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblTodayHdr.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblTodayHdr.Location = New System.Drawing.Point(20, 140)
        Me.lblTodayHdr.Name = "lblTodayHdr"
        Me.lblTodayHdr.Size = New System.Drawing.Size(200, 20)
        Me.lblTodayHdr.TabIndex = 12
        Me.lblTodayHdr.Text = "Today"
        '
        'lblYesterdayHdr
        '
        Me.lblYesterdayHdr.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblYesterdayHdr.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblYesterdayHdr.Location = New System.Drawing.Point(20, 352)
        Me.lblYesterdayHdr.Name = "lblYesterdayHdr"
        Me.lblYesterdayHdr.Size = New System.Drawing.Size(200, 20)
        Me.lblYesterdayHdr.TabIndex = 13
        Me.lblYesterdayHdr.Text = "Yesterday"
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
        Me.dragger.TargetControl = Me.header
        '
        'closer
        '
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