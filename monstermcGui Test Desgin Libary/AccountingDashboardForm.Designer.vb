<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AccountingDashboardForm
    Inherits System.Windows.Forms.Form

    ' Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.header = New System.Windows.Forms.Panel()
        Me.headerSep = New System.Windows.Forms.Panel()
        Me.lblTitle = New monstermcGuiDll.MLabel()
        Me.txtHeaderSearch = New monstermcGuiDll.MSearchBox()
        Me.btnBell = New monstermcGuiDll.MButton()
        Me.badgeBell = New monstermcGuiDll.MBadge()
        Me.avatarUser = New monstermcGuiDll.MCirclePictureBox()
        Me.lblUserName = New monstermcGuiDll.MLabel()
        Me.lblUserRole = New monstermcGuiDll.MLabel()
        Me.tabs = New monstermcGuiDll.MvTabControlPlus()
        Me.tabPageDashboard = New System.Windows.Forms.TabPage()
        Me.pnlBottomRow = New System.Windows.Forms.Panel()
        Me.txCard = New monstermcGuiDll.MShadowPanel()
        Me.txTitle = New monstermcGuiDll.MLabel()
        Me.txGrid = New monstermcGuiDll.MDataGridView()
        Me.gaugePanel = New monstermcGuiDll.MShadowPanel()
        Me.rowEntertainment = New System.Windows.Forms.Panel()
        Me.barEntertainment = New monstermcGuiDll.MProgressBar()
        Me.lblEntertainment = New monstermcGuiDll.MLabel()
        Me.rowRent = New System.Windows.Forms.Panel()
        Me.barRent = New monstermcGuiDll.MProgressBar()
        Me.lblRent = New monstermcGuiDll.MLabel()
        Me.rowGroceries = New System.Windows.Forms.Panel()
        Me.barGroceries = New monstermcGuiDll.MProgressBar()
        Me.lblGroceries = New monstermcGuiDll.MLabel()
        Me.gauge = New monstermcGuiDll.MRadialGaugePlus()
        Me.gaugeTitle = New monstermcGuiDll.MLabel()
        Me.pnlSpacer2 = New System.Windows.Forms.Panel()
        Me.pnlChartRow = New System.Windows.Forms.Panel()
        Me.chartIncomeExpense = New monstermcGuiDll.MChart()
        Me.chartCategory = New monstermcGuiDll.MChart()
        Me.pnlSpacer1 = New System.Windows.Forms.Panel()
        Me.pnlKpiRow = New System.Windows.Forms.Panel()
        Me.cardBalance = New monstermcGuiDll.MShadowPanel()
        Me.barBalance = New System.Windows.Forms.Panel()
        Me.lblBalanceCap = New monstermcGuiDll.MLabel()
        Me.lblBalanceVal = New monstermcGuiDll.MLabel()
        Me.lblBalanceSub = New monstermcGuiDll.MLabel()
        Me.cardIncome = New monstermcGuiDll.MShadowPanel()
        Me.barIncome = New System.Windows.Forms.Panel()
        Me.lblIncomeCap = New monstermcGuiDll.MLabel()
        Me.lblIncomeVal = New monstermcGuiDll.MLabel()
        Me.lblIncomeSub = New monstermcGuiDll.MLabel()
        Me.cardExpenses = New monstermcGuiDll.MShadowPanel()
        Me.barExpenses = New System.Windows.Forms.Panel()
        Me.lblExpensesCap = New monstermcGuiDll.MLabel()
        Me.lblExpensesVal = New monstermcGuiDll.MLabel()
        Me.lblExpensesSub = New monstermcGuiDll.MLabel()
        Me.cardSavings = New monstermcGuiDll.MShadowPanel()
        Me.barSavings = New System.Windows.Forms.Panel()
        Me.lblSavingsCap = New monstermcGuiDll.MLabel()
        Me.lblSavingsVal = New monstermcGuiDll.MLabel()
        Me.lblSavingsSub = New monstermcGuiDll.MLabel()
        Me.tabPageTransactions = New System.Windows.Forms.TabPage()
        Me.gridTransactions = New monstermcGuiDll.MDataGridView()
        Me.pnlTransSpacer = New System.Windows.Forms.Panel()
        Me.txtTransSearch = New monstermcGuiDll.MSearchBox()
        Me.tabPageInvoices = New System.Windows.Forms.TabPage()
        Me.flowInvoices = New System.Windows.Forms.FlowLayoutPanel()
        Me.cardInv1 = New monstermcGuiDll.MCard()
        Me.cardInv2 = New monstermcGuiDll.MCard()
        Me.cardInv3 = New monstermcGuiDll.MCard()
        Me.cardInv4 = New monstermcGuiDll.MCard()
        Me.tabPageReports = New System.Windows.Forms.TabPage()
        Me.chartReports = New monstermcGuiDll.MChart()
        Me.tabPageSettings = New System.Windows.Forms.TabPage()
        Me.lblLanguage = New monstermcGuiDll.MLabel()
        Me.switcher = New monstermcGuiDll.MLanguageSwitcher()
        Me.lblDarkMode = New monstermcGuiDll.MLabel()
        Me.toggleDarkMode = New monstermcGuiDll.MToggleSwitch()
        Me.btnExport = New monstermcGuiDll.MButton()
        Me.header.SuspendLayout()
        Me.tabs.SuspendLayout()
        Me.tabPageDashboard.SuspendLayout()
        Me.pnlBottomRow.SuspendLayout()
        Me.txCard.SuspendLayout()
        CType(Me.txGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gaugePanel.SuspendLayout()
        Me.rowEntertainment.SuspendLayout()
        Me.rowRent.SuspendLayout()
        Me.rowGroceries.SuspendLayout()
        Me.pnlChartRow.SuspendLayout()
        Me.pnlKpiRow.SuspendLayout()
        Me.cardBalance.SuspendLayout()
        Me.cardIncome.SuspendLayout()
        Me.cardExpenses.SuspendLayout()
        Me.cardSavings.SuspendLayout()
        Me.tabPageTransactions.SuspendLayout()
        CType(Me.gridTransactions, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabPageInvoices.SuspendLayout()
        Me.flowInvoices.SuspendLayout()
        Me.tabPageReports.SuspendLayout()
        Me.tabPageSettings.SuspendLayout()
        Me.SuspendLayout()
        '
        'header
        '
        Me.header.BackColor = System.Drawing.Color.White
        Me.header.Controls.Add(Me.headerSep)
        Me.header.Controls.Add(Me.lblTitle)
        Me.header.Controls.Add(Me.txtHeaderSearch)
        Me.header.Controls.Add(Me.btnBell)
        Me.header.Controls.Add(Me.badgeBell)
        Me.header.Controls.Add(Me.avatarUser)
        Me.header.Controls.Add(Me.lblUserName)
        Me.header.Controls.Add(Me.lblUserRole)
        Me.header.Dock = System.Windows.Forms.DockStyle.Top
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.Size = New System.Drawing.Size(1280, 50)
        Me.header.TabIndex = 0
        '
        'headerSep
        '
        Me.headerSep.BackColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.headerSep.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.headerSep.Location = New System.Drawing.Point(0, 49)
        Me.headerSep.Name = "headerSep"
        Me.headerSep.Size = New System.Drawing.Size(1280, 1)
        Me.headerSep.TabIndex = 0
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.BackColor = System.Drawing.Color.White
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.lblTitle.Location = New System.Drawing.Point(20, 18)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(141, 24)
        Me.lblTitle.TabIndex = 1
        Me.lblTitle.Text = "Finance Manager"
        '
        'txtHeaderSearch
        '
        Me.txtHeaderSearch.BackColor = System.Drawing.Color.White
        Me.txtHeaderSearch.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.txtHeaderSearch.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtHeaderSearch.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtHeaderSearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.txtHeaderSearch.IconColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.txtHeaderSearch.Location = New System.Drawing.Point(280, 13)
        Me.txtHeaderSearch.Name = "txtHeaderSearch"
        Me.txtHeaderSearch.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(155, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.txtHeaderSearch.PlaceholderText = "Search transactions, invoices..."
        Me.txtHeaderSearch.Size = New System.Drawing.Size(320, 36)
        Me.txtHeaderSearch.TabIndex = 2
        '
        'btnBell
        '
        Me.btnBell.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnBell.BackColor = System.Drawing.Color.Transparent
        Me.btnBell.BorderRadius = 20
        Me.btnBell.FillColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.btnBell.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.btnBell.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnBell.HoverColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.btnBell.Location = New System.Drawing.Point(2210, 11)
        Me.btnBell.Name = "btnBell"
        Me.btnBell.Size = New System.Drawing.Size(40, 40)
        Me.btnBell.TabIndex = 3
        Me.btnBell.Text = "🔔"
        '
        'badgeBell
        '
        Me.badgeBell.AnchorControl = Me.btnBell
        Me.badgeBell.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.badgeBell.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold)
        Me.badgeBell.ForeColor = System.Drawing.Color.White
        Me.badgeBell.Location = New System.Drawing.Point(2241, 2)
        Me.badgeBell.Name = "badgeBell"
        Me.badgeBell.RingColor = System.Drawing.Color.White
        Me.badgeBell.Size = New System.Drawing.Size(18, 18)
        Me.badgeBell.TabIndex = 4
        Me.badgeBell.Value = 3
        Me.badgeBell.Visible = False
        '
        'avatarUser
        '
        Me.avatarUser.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.avatarUser.BackColor = System.Drawing.Color.Transparent
        Me.avatarUser.Circle = True
        Me.avatarUser.CropCircle = True
        Me.avatarUser.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.avatarUser.ForeColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.avatarUser.Location = New System.Drawing.Point(2264, 12)
        Me.avatarUser.Name = "avatarUser"
        Me.avatarUser.PersonName = "Ahmad Khalil"
        Me.avatarUser.Size = New System.Drawing.Size(38, 38)
        Me.avatarUser.TabIndex = 5
        '
        'lblUserName
        '
        Me.lblUserName.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblUserName.AutoSize = True
        Me.lblUserName.BackColor = System.Drawing.Color.White
        Me.lblUserName.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblUserName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.lblUserName.Location = New System.Drawing.Point(2310, 12)
        Me.lblUserName.Name = "lblUserName"
        Me.lblUserName.Size = New System.Drawing.Size(77, 16)
        Me.lblUserName.TabIndex = 6
        Me.lblUserName.Text = "Ahmad Khalil"
        '
        'lblUserRole
        '
        Me.lblUserRole.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblUserRole.AutoSize = True
        Me.lblUserRole.BackColor = System.Drawing.Color.White
        Me.lblUserRole.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblUserRole.Location = New System.Drawing.Point(2310, 30)
        Me.lblUserRole.Name = "lblUserRole"
        Me.lblUserRole.Size = New System.Drawing.Size(55, 15)
        Me.lblUserRole.TabIndex = 7
        Me.lblUserRole.Text = "Accountant"
        '
        'tabs
        '
        Me.tabs.AccentColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tabs.Controls.Add(Me.tabPageDashboard)
        Me.tabs.Controls.Add(Me.tabPageTransactions)
        Me.tabs.Controls.Add(Me.tabPageInvoices)
        Me.tabs.Controls.Add(Me.tabPageReports)
        Me.tabs.Controls.Add(Me.tabPageSettings)
        Me.tabs.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabs.ItemSize = New System.Drawing.Size(46, 190)
        Me.tabs.Location = New System.Drawing.Point(0, 0)
        Me.tabs.Multiline = True
        Me.tabs.Name = "tabs"
        Me.tabs.Padding = New System.Drawing.Point(14, 3)
        Me.tabs.SelectedIndex = 0
        Me.tabs.SideWidth = 190
        Me.tabs.Size = New System.Drawing.Size(1280, 860)
        Me.tabs.SizeMode = System.Windows.Forms.TabSizeMode.Fixed
        Me.tabs.StripColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.tabs.Style = monstermcGuiDll.MTabStyle.Pill
        Me.tabs.TabForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.tabs.TabHeight = 40
        Me.tabs.TabIndex = 1
        Me.tabs.TabLength = 46
        Me.tabs.TabTextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'tabPageDashboard
        '
        Me.tabPageDashboard.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.tabPageDashboard.Controls.Add(Me.pnlBottomRow)
        Me.tabPageDashboard.Controls.Add(Me.pnlSpacer2)
        Me.tabPageDashboard.Controls.Add(Me.pnlChartRow)
        Me.tabPageDashboard.Controls.Add(Me.pnlSpacer1)
        Me.tabPageDashboard.Controls.Add(Me.pnlKpiRow)
        Me.tabPageDashboard.Location = New System.Drawing.Point(190, 0)
        Me.tabPageDashboard.Name = "tabPageDashboard"
        Me.tabPageDashboard.Padding = New System.Windows.Forms.Padding(20)
        Me.tabPageDashboard.Size = New System.Drawing.Size(1090, 860)
        Me.tabPageDashboard.TabIndex = 0
        Me.tabPageDashboard.Text = "Dashboard"
        '
        'pnlBottomRow
        '
        Me.pnlBottomRow.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.pnlBottomRow.Controls.Add(Me.txCard)
        Me.pnlBottomRow.Controls.Add(Me.gaugePanel)
        Me.pnlBottomRow.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlBottomRow.Location = New System.Drawing.Point(20, 406)
        Me.pnlBottomRow.Name = "pnlBottomRow"
        Me.pnlBottomRow.Size = New System.Drawing.Size(1050, 434)
        Me.pnlBottomRow.TabIndex = 0
        '
        'txCard
        '
        Me.txCard.BackColor = System.Drawing.Color.Transparent
        Me.txCard.Controls.Add(Me.txTitle)
        Me.txCard.Controls.Add(Me.txGrid)
        Me.txCard.CornerRadius = 12
        Me.txCard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txCard.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txCard.LightColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txCard.Location = New System.Drawing.Point(0, 0)
        Me.txCard.Name = "txCard"
        Me.txCard.Padding = New System.Windows.Forms.Padding(16)
        Me.txCard.Size = New System.Drawing.Size(790, 434)
        Me.txCard.TabIndex = 0
        '
        'txTitle
        '
        Me.txTitle.BackColor = System.Drawing.Color.White
        Me.txTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.txTitle.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.txTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.txTitle.Location = New System.Drawing.Point(25, 17)
        Me.txTitle.Name = "txTitle"
        Me.txTitle.Size = New System.Drawing.Size(740, 26)
        Me.txTitle.TabIndex = 0
        Me.txTitle.Text = "Recent Transactions"
        '
        'txGrid
        '
        Me.txGrid.AccentColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txGrid.AllowUserToAddRows = False
        Me.txGrid.AllowUserToDeleteRows = False
        Me.txGrid.AllowUserToResizeRows = False
        Me.txGrid.AlternateRowColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(251, Byte), Integer), CType(CType(253, Byte), Integer))
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(251, Byte), Integer), CType(CType(253, Byte), Integer))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.txGrid.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.txGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.txGrid.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txGrid.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.txGrid.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.txGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(80, Byte), Integer))
        DataGridViewCellStyle2.Padding = New System.Windows.Forms.Padding(10, 0, 10, 0)
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(80, Byte), Integer))
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.txGrid.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.txGrid.ColumnHeadersHeight = 38
        Me.txGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        DataGridViewCellStyle3.Padding = New System.Windows.Forms.Padding(10, 0, 10, 0)
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(140, Byte), Integer))
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.txGrid.DefaultCellStyle = DataGridViewCellStyle3
        Me.txGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txGrid.EnableHeadersVisualStyles = False
        Me.txGrid.GridColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.txGrid.GridLineColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.txGrid.HeaderBackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.txGrid.HeaderForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.txGrid.HeaderGradientColor = System.Drawing.Color.Empty
        Me.txGrid.HoverRowColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txGrid.Location = New System.Drawing.Point(25, 17)
        Me.txGrid.Name = "txGrid"
        Me.txGrid.Preset = monstermcGuiDll.MGridPreset.Custom
        Me.txGrid.RowBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txGrid.RowForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.txGrid.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer))
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(80, Byte), Integer))
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer))
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(80, Byte), Integer))
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.txGrid.RowHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.txGrid.RowHeadersVisible = False
        Me.txGrid.RowTemplate.Height = 34
        Me.txGrid.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txGrid.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.txGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.txGrid.ShowSelectionAccent = True
        Me.txGrid.ShowZebra = True
        Me.txGrid.Size = New System.Drawing.Size(740, 384)
        Me.txGrid.TabIndex = 1
        '
        'gaugePanel
        '
        Me.gaugePanel.BackColor = System.Drawing.Color.Transparent
        Me.gaugePanel.Controls.Add(Me.rowEntertainment)
        Me.gaugePanel.Controls.Add(Me.rowRent)
        Me.gaugePanel.Controls.Add(Me.rowGroceries)
        Me.gaugePanel.Controls.Add(Me.gauge)
        Me.gaugePanel.Controls.Add(Me.gaugeTitle)
        Me.gaugePanel.CornerRadius = 12
        Me.gaugePanel.Dock = System.Windows.Forms.DockStyle.Right
        Me.gaugePanel.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gaugePanel.LightColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gaugePanel.Location = New System.Drawing.Point(790, 0)
        Me.gaugePanel.Name = "gaugePanel"
        Me.gaugePanel.Padding = New System.Windows.Forms.Padding(16)
        Me.gaugePanel.Size = New System.Drawing.Size(260, 434)
        Me.gaugePanel.TabIndex = 1
        '
        'rowEntertainment
        '
        Me.rowEntertainment.BackColor = System.Drawing.Color.White
        Me.rowEntertainment.Controls.Add(Me.barEntertainment)
        Me.rowEntertainment.Controls.Add(Me.lblEntertainment)
        Me.rowEntertainment.Dock = System.Windows.Forms.DockStyle.Top
        Me.rowEntertainment.Location = New System.Drawing.Point(25, 265)
        Me.rowEntertainment.Name = "rowEntertainment"
        Me.rowEntertainment.Size = New System.Drawing.Size(210, 36)
        Me.rowEntertainment.TabIndex = 0
        '
        'barEntertainment
        '
        Me.barEntertainment.BackColor = System.Drawing.Color.Transparent
        Me.barEntertainment.BorderRadius = 5
        Me.barEntertainment.Dock = System.Windows.Forms.DockStyle.Top
        Me.barEntertainment.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.barEntertainment.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.barEntertainment.Location = New System.Drawing.Point(0, 16)
        Me.barEntertainment.Name = "barEntertainment"
        Me.barEntertainment.Size = New System.Drawing.Size(210, 10)
        Me.barEntertainment.TabIndex = 0
        Me.barEntertainment.TrackColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.barEntertainment.Value = 45.0!
        '
        'lblEntertainment
        '
        Me.lblEntertainment.BackColor = System.Drawing.Color.White
        Me.lblEntertainment.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblEntertainment.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblEntertainment.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.lblEntertainment.Location = New System.Drawing.Point(0, 0)
        Me.lblEntertainment.Name = "lblEntertainment"
        Me.lblEntertainment.Size = New System.Drawing.Size(210, 16)
        Me.lblEntertainment.TabIndex = 1
        Me.lblEntertainment.Text = "Entertainment - 45%"
        '
        'rowRent
        '
        Me.rowRent.BackColor = System.Drawing.Color.White
        Me.rowRent.Controls.Add(Me.barRent)
        Me.rowRent.Controls.Add(Me.lblRent)
        Me.rowRent.Dock = System.Windows.Forms.DockStyle.Top
        Me.rowRent.Location = New System.Drawing.Point(25, 229)
        Me.rowRent.Name = "rowRent"
        Me.rowRent.Size = New System.Drawing.Size(210, 36)
        Me.rowRent.TabIndex = 1
        '
        'barRent
        '
        Me.barRent.BackColor = System.Drawing.Color.Transparent
        Me.barRent.BarColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.barRent.BorderRadius = 5
        Me.barRent.Dock = System.Windows.Forms.DockStyle.Top
        Me.barRent.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.barRent.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.barRent.Location = New System.Drawing.Point(0, 16)
        Me.barRent.Name = "barRent"
        Me.barRent.Size = New System.Drawing.Size(210, 10)
        Me.barRent.TabIndex = 0
        Me.barRent.TrackColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.barRent.Value = 100.0!
        '
        'lblRent
        '
        Me.lblRent.BackColor = System.Drawing.Color.White
        Me.lblRent.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblRent.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblRent.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.lblRent.Location = New System.Drawing.Point(0, 0)
        Me.lblRent.Name = "lblRent"
        Me.lblRent.Size = New System.Drawing.Size(210, 16)
        Me.lblRent.TabIndex = 1
        Me.lblRent.Text = "Rent - 100%"
        '
        'rowGroceries
        '
        Me.rowGroceries.BackColor = System.Drawing.Color.White
        Me.rowGroceries.Controls.Add(Me.barGroceries)
        Me.rowGroceries.Controls.Add(Me.lblGroceries)
        Me.rowGroceries.Dock = System.Windows.Forms.DockStyle.Top
        Me.rowGroceries.Location = New System.Drawing.Point(25, 193)
        Me.rowGroceries.Name = "rowGroceries"
        Me.rowGroceries.Size = New System.Drawing.Size(210, 36)
        Me.rowGroceries.TabIndex = 2
        '
        'barGroceries
        '
        Me.barGroceries.BackColor = System.Drawing.Color.Transparent
        Me.barGroceries.BarColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(123, Byte), Integer))
        Me.barGroceries.BorderRadius = 5
        Me.barGroceries.Dock = System.Windows.Forms.DockStyle.Top
        Me.barGroceries.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.barGroceries.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.barGroceries.Location = New System.Drawing.Point(0, 16)
        Me.barGroceries.Name = "barGroceries"
        Me.barGroceries.Size = New System.Drawing.Size(210, 10)
        Me.barGroceries.TabIndex = 0
        Me.barGroceries.TrackColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.barGroceries.Value = 80.0!
        '
        'lblGroceries
        '
        Me.lblGroceries.BackColor = System.Drawing.Color.White
        Me.lblGroceries.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblGroceries.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblGroceries.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.lblGroceries.Location = New System.Drawing.Point(0, 0)
        Me.lblGroceries.Name = "lblGroceries"
        Me.lblGroceries.Size = New System.Drawing.Size(210, 16)
        Me.lblGroceries.TabIndex = 1
        Me.lblGroceries.Text = "Groceries - 80%"
        '
        'gauge
        '
        Me.gauge.BackColor = System.Drawing.Color.Transparent
        Me.gauge.Dock = System.Windows.Forms.DockStyle.Top
        Me.gauge.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.gauge.Location = New System.Drawing.Point(25, 43)
        Me.gauge.Name = "gauge"
        Me.gauge.Size = New System.Drawing.Size(210, 150)
        Me.gauge.TabIndex = 3
        Me.gauge.TabStop = False
        Me.gauge.Value = 68.0!
        '
        'gaugeTitle
        '
        Me.gaugeTitle.BackColor = System.Drawing.Color.White
        Me.gaugeTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.gaugeTitle.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.gaugeTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.gaugeTitle.Location = New System.Drawing.Point(25, 17)
        Me.gaugeTitle.Name = "gaugeTitle"
        Me.gaugeTitle.Size = New System.Drawing.Size(210, 26)
        Me.gaugeTitle.TabIndex = 4
        Me.gaugeTitle.Text = "Monthly Budget"
        '
        'pnlSpacer2
        '
        Me.pnlSpacer2.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.pnlSpacer2.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlSpacer2.Location = New System.Drawing.Point(20, 392)
        Me.pnlSpacer2.Name = "pnlSpacer2"
        Me.pnlSpacer2.Size = New System.Drawing.Size(1050, 14)
        Me.pnlSpacer2.TabIndex = 1
        '
        'pnlChartRow
        '
        Me.pnlChartRow.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.pnlChartRow.Controls.Add(Me.chartIncomeExpense)
        Me.pnlChartRow.Controls.Add(Me.chartCategory)
        Me.pnlChartRow.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlChartRow.Location = New System.Drawing.Point(20, 142)
        Me.pnlChartRow.Name = "pnlChartRow"
        Me.pnlChartRow.Size = New System.Drawing.Size(1050, 250)
        Me.pnlChartRow.TabIndex = 2
        '
        'chartIncomeExpense
        '
        Me.chartIncomeExpense.AxisColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chartIncomeExpense.BackColor = System.Drawing.Color.White
        Me.chartIncomeExpense.CategoryLabels = New String() {"Jul", "Aug", "Sep", "Oct", "Nov", "Dec"}
        Me.chartIncomeExpense.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.chartIncomeExpense.GridColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chartIncomeExpense.Location = New System.Drawing.Point(0, 0)
        Me.chartIncomeExpense.Name = "chartIncomeExpense"
        Me.chartIncomeExpense.Preset = monstermcGuiDll.MChartPreset.Custom
        Me.chartIncomeExpense.Size = New System.Drawing.Size(590, 250)
        Me.chartIncomeExpense.TabIndex = 0
        Me.chartIncomeExpense.TextColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.chartIncomeExpense.Title = "Income vs Expenses"
        '
        'chartCategory
        '
        Me.chartCategory.AxisColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chartCategory.BackColor = System.Drawing.Color.White
        Me.chartCategory.CategoryLabels = New String() {"Rent", "Groceries", "Transport", "Utilities", "Other"}
        Me.chartCategory.ChartType = monstermcGuiDll.MChartType.Donut
        Me.chartCategory.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.chartCategory.GridColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chartCategory.Location = New System.Drawing.Point(606, 0)
        Me.chartCategory.Name = "chartCategory"
        Me.chartCategory.Preset = monstermcGuiDll.MChartPreset.Custom
        Me.chartCategory.Size = New System.Drawing.Size(340, 250)
        Me.chartCategory.TabIndex = 1
        Me.chartCategory.TextColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.chartCategory.Title = "Expenses by Category"
        '
        'pnlSpacer1
        '
        Me.pnlSpacer1.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.pnlSpacer1.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlSpacer1.Location = New System.Drawing.Point(20, 128)
        Me.pnlSpacer1.Name = "pnlSpacer1"
        Me.pnlSpacer1.Size = New System.Drawing.Size(1050, 14)
        Me.pnlSpacer1.TabIndex = 3
        '
        'pnlKpiRow
        '
        Me.pnlKpiRow.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.pnlKpiRow.Controls.Add(Me.cardBalance)
        Me.pnlKpiRow.Controls.Add(Me.cardIncome)
        Me.pnlKpiRow.Controls.Add(Me.cardExpenses)
        Me.pnlKpiRow.Controls.Add(Me.cardSavings)
        Me.pnlKpiRow.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlKpiRow.Location = New System.Drawing.Point(20, 20)
        Me.pnlKpiRow.Name = "pnlKpiRow"
        Me.pnlKpiRow.Size = New System.Drawing.Size(1050, 108)
        Me.pnlKpiRow.TabIndex = 4
        '
        'cardBalance
        '
        Me.cardBalance.BackColor = System.Drawing.Color.Transparent
        Me.cardBalance.Controls.Add(Me.barBalance)
        Me.cardBalance.Controls.Add(Me.lblBalanceCap)
        Me.cardBalance.Controls.Add(Me.lblBalanceVal)
        Me.cardBalance.Controls.Add(Me.lblBalanceSub)
        Me.cardBalance.CornerRadius = 12
        Me.cardBalance.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardBalance.LightColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardBalance.Location = New System.Drawing.Point(0, 0)
        Me.cardBalance.Name = "cardBalance"
        Me.cardBalance.Padding = New System.Windows.Forms.Padding(8)
        Me.cardBalance.Size = New System.Drawing.Size(230, 100)
        Me.cardBalance.TabIndex = 0
        '
        'barBalance
        '
        Me.barBalance.BackColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.barBalance.Location = New System.Drawing.Point(0, 0)
        Me.barBalance.Name = "barBalance"
        Me.barBalance.Size = New System.Drawing.Size(5, 100)
        Me.barBalance.TabIndex = 0
        '
        'lblBalanceCap
        '
        Me.lblBalanceCap.AutoSize = True
        Me.lblBalanceCap.BackColor = System.Drawing.Color.White
        Me.lblBalanceCap.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblBalanceCap.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblBalanceCap.Location = New System.Drawing.Point(20, 16)
        Me.lblBalanceCap.Name = "lblBalanceCap"
        Me.lblBalanceCap.Size = New System.Drawing.Size(68, 16)
        Me.lblBalanceCap.TabIndex = 1
        Me.lblBalanceCap.Text = "Total Balance"
        '
        'lblBalanceVal
        '
        Me.lblBalanceVal.AutoSize = True
        Me.lblBalanceVal.BackColor = System.Drawing.Color.White
        Me.lblBalanceVal.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblBalanceVal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.lblBalanceVal.Location = New System.Drawing.Point(20, 36)
        Me.lblBalanceVal.Name = "lblBalanceVal"
        Me.lblBalanceVal.Size = New System.Drawing.Size(111, 29)
        Me.lblBalanceVal.TabIndex = 2
        Me.lblBalanceVal.Text = "$24,580.00"
        '
        'lblBalanceSub
        '
        Me.lblBalanceSub.AutoSize = True
        Me.lblBalanceSub.BackColor = System.Drawing.Color.White
        Me.lblBalanceSub.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblBalanceSub.ForeColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblBalanceSub.Location = New System.Drawing.Point(20, 70)
        Me.lblBalanceSub.Name = "lblBalanceSub"
        Me.lblBalanceSub.Size = New System.Drawing.Size(97, 15)
        Me.lblBalanceSub.TabIndex = 3
        Me.lblBalanceSub.Text = "+4.2% vs last month"
        '
        'cardIncome
        '
        Me.cardIncome.BackColor = System.Drawing.Color.Transparent
        Me.cardIncome.Controls.Add(Me.barIncome)
        Me.cardIncome.Controls.Add(Me.lblIncomeCap)
        Me.cardIncome.Controls.Add(Me.lblIncomeVal)
        Me.cardIncome.Controls.Add(Me.lblIncomeSub)
        Me.cardIncome.CornerRadius = 12
        Me.cardIncome.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardIncome.LightColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardIncome.Location = New System.Drawing.Point(244, 0)
        Me.cardIncome.Name = "cardIncome"
        Me.cardIncome.Padding = New System.Windows.Forms.Padding(8)
        Me.cardIncome.Size = New System.Drawing.Size(230, 100)
        Me.cardIncome.TabIndex = 1
        '
        'barIncome
        '
        Me.barIncome.BackColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(123, Byte), Integer))
        Me.barIncome.Location = New System.Drawing.Point(0, 0)
        Me.barIncome.Name = "barIncome"
        Me.barIncome.Size = New System.Drawing.Size(5, 100)
        Me.barIncome.TabIndex = 0
        '
        'lblIncomeCap
        '
        Me.lblIncomeCap.AutoSize = True
        Me.lblIncomeCap.BackColor = System.Drawing.Color.White
        Me.lblIncomeCap.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblIncomeCap.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblIncomeCap.Location = New System.Drawing.Point(20, 16)
        Me.lblIncomeCap.Name = "lblIncomeCap"
        Me.lblIncomeCap.Size = New System.Drawing.Size(102, 16)
        Me.lblIncomeCap.TabIndex = 1
        Me.lblIncomeCap.Text = "Income (this month)"
        '
        'lblIncomeVal
        '
        Me.lblIncomeVal.AutoSize = True
        Me.lblIncomeVal.BackColor = System.Drawing.Color.White
        Me.lblIncomeVal.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblIncomeVal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.lblIncomeVal.Location = New System.Drawing.Point(20, 36)
        Me.lblIncomeVal.Name = "lblIncomeVal"
        Me.lblIncomeVal.Size = New System.Drawing.Size(99, 29)
        Me.lblIncomeVal.TabIndex = 2
        Me.lblIncomeVal.Text = "$8,250.00"
        '
        'lblIncomeSub
        '
        Me.lblIncomeSub.AutoSize = True
        Me.lblIncomeSub.BackColor = System.Drawing.Color.White
        Me.lblIncomeSub.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblIncomeSub.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(123, Byte), Integer))
        Me.lblIncomeSub.Location = New System.Drawing.Point(20, 70)
        Me.lblIncomeSub.Name = "lblIncomeSub"
        Me.lblIncomeSub.Size = New System.Drawing.Size(67, 15)
        Me.lblIncomeSub.TabIndex = 3
        Me.lblIncomeSub.Text = "6 transactions"
        '
        'cardExpenses
        '
        Me.cardExpenses.BackColor = System.Drawing.Color.Transparent
        Me.cardExpenses.Controls.Add(Me.barExpenses)
        Me.cardExpenses.Controls.Add(Me.lblExpensesCap)
        Me.cardExpenses.Controls.Add(Me.lblExpensesVal)
        Me.cardExpenses.Controls.Add(Me.lblExpensesSub)
        Me.cardExpenses.CornerRadius = 12
        Me.cardExpenses.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardExpenses.LightColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardExpenses.Location = New System.Drawing.Point(488, 0)
        Me.cardExpenses.Name = "cardExpenses"
        Me.cardExpenses.Padding = New System.Windows.Forms.Padding(8)
        Me.cardExpenses.Size = New System.Drawing.Size(230, 100)
        Me.cardExpenses.TabIndex = 2
        '
        'barExpenses
        '
        Me.barExpenses.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.barExpenses.Location = New System.Drawing.Point(0, 0)
        Me.barExpenses.Name = "barExpenses"
        Me.barExpenses.Size = New System.Drawing.Size(5, 100)
        Me.barExpenses.TabIndex = 0
        '
        'lblExpensesCap
        '
        Me.lblExpensesCap.AutoSize = True
        Me.lblExpensesCap.BackColor = System.Drawing.Color.White
        Me.lblExpensesCap.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblExpensesCap.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblExpensesCap.Location = New System.Drawing.Point(20, 16)
        Me.lblExpensesCap.Name = "lblExpensesCap"
        Me.lblExpensesCap.Size = New System.Drawing.Size(111, 16)
        Me.lblExpensesCap.TabIndex = 1
        Me.lblExpensesCap.Text = "Expenses (this month)"
        '
        'lblExpensesVal
        '
        Me.lblExpensesVal.AutoSize = True
        Me.lblExpensesVal.BackColor = System.Drawing.Color.White
        Me.lblExpensesVal.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblExpensesVal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.lblExpensesVal.Location = New System.Drawing.Point(20, 36)
        Me.lblExpensesVal.Name = "lblExpensesVal"
        Me.lblExpensesVal.Size = New System.Drawing.Size(99, 29)
        Me.lblExpensesVal.TabIndex = 2
        Me.lblExpensesVal.Text = "$3,120.00"
        '
        'lblExpensesSub
        '
        Me.lblExpensesSub.AutoSize = True
        Me.lblExpensesSub.BackColor = System.Drawing.Color.White
        Me.lblExpensesSub.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblExpensesSub.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.lblExpensesSub.Location = New System.Drawing.Point(20, 70)
        Me.lblExpensesSub.Name = "lblExpensesSub"
        Me.lblExpensesSub.Size = New System.Drawing.Size(73, 15)
        Me.lblExpensesSub.TabIndex = 3
        Me.lblExpensesSub.Text = "18 transactions"
        '
        'cardSavings
        '
        Me.cardSavings.BackColor = System.Drawing.Color.Transparent
        Me.cardSavings.Controls.Add(Me.barSavings)
        Me.cardSavings.Controls.Add(Me.lblSavingsCap)
        Me.cardSavings.Controls.Add(Me.lblSavingsVal)
        Me.cardSavings.Controls.Add(Me.lblSavingsSub)
        Me.cardSavings.CornerRadius = 12
        Me.cardSavings.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardSavings.LightColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardSavings.Location = New System.Drawing.Point(732, 0)
        Me.cardSavings.Name = "cardSavings"
        Me.cardSavings.Padding = New System.Windows.Forms.Padding(8)
        Me.cardSavings.Size = New System.Drawing.Size(230, 100)
        Me.cardSavings.TabIndex = 3
        '
        'barSavings
        '
        Me.barSavings.BackColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.barSavings.Location = New System.Drawing.Point(0, 0)
        Me.barSavings.Name = "barSavings"
        Me.barSavings.Size = New System.Drawing.Size(5, 100)
        Me.barSavings.TabIndex = 0
        '
        'lblSavingsCap
        '
        Me.lblSavingsCap.AutoSize = True
        Me.lblSavingsCap.BackColor = System.Drawing.Color.White
        Me.lblSavingsCap.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblSavingsCap.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblSavingsCap.Location = New System.Drawing.Point(20, 16)
        Me.lblSavingsCap.Name = "lblSavingsCap"
        Me.lblSavingsCap.Size = New System.Drawing.Size(62, 16)
        Me.lblSavingsCap.TabIndex = 1
        Me.lblSavingsCap.Text = "Savings rate"
        '
        'lblSavingsVal
        '
        Me.lblSavingsVal.AutoSize = True
        Me.lblSavingsVal.BackColor = System.Drawing.Color.White
        Me.lblSavingsVal.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblSavingsVal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.lblSavingsVal.Location = New System.Drawing.Point(20, 36)
        Me.lblSavingsVal.Name = "lblSavingsVal"
        Me.lblSavingsVal.Size = New System.Drawing.Size(45, 29)
        Me.lblSavingsVal.TabIndex = 2
        Me.lblSavingsVal.Text = "62%"
        '
        'lblSavingsSub
        '
        Me.lblSavingsSub.AutoSize = True
        Me.lblSavingsSub.BackColor = System.Drawing.Color.White
        Me.lblSavingsSub.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblSavingsSub.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSavingsSub.Location = New System.Drawing.Point(20, 70)
        Me.lblSavingsSub.Name = "lblSavingsSub"
        Me.lblSavingsSub.Size = New System.Drawing.Size(90, 15)
        Me.lblSavingsSub.TabIndex = 3
        Me.lblSavingsSub.Text = "of monthly income"
        '
        'tabPageTransactions
        '
        Me.tabPageTransactions.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.tabPageTransactions.Controls.Add(Me.gridTransactions)
        Me.tabPageTransactions.Controls.Add(Me.pnlTransSpacer)
        Me.tabPageTransactions.Controls.Add(Me.txtTransSearch)
        Me.tabPageTransactions.Location = New System.Drawing.Point(190, 0)
        Me.tabPageTransactions.Name = "tabPageTransactions"
        Me.tabPageTransactions.Padding = New System.Windows.Forms.Padding(20)
        Me.tabPageTransactions.Size = New System.Drawing.Size(1090, 860)
        Me.tabPageTransactions.TabIndex = 1
        Me.tabPageTransactions.Text = "Transactions"
        '
        'gridTransactions
        '
        Me.gridTransactions.AccentColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gridTransactions.AllowUserToAddRows = False
        Me.gridTransactions.AllowUserToResizeRows = False
        Me.gridTransactions.AlternateRowColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(251, Byte), Integer), CType(CType(253, Byte), Integer))
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(251, Byte), Integer), CType(CType(253, Byte), Integer))
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.gridTransactions.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle5
        Me.gridTransactions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.gridTransactions.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gridTransactions.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.gridTransactions.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridTransactions.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.gridTransactions.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer))
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(80, Byte), Integer))
        DataGridViewCellStyle6.Padding = New System.Windows.Forms.Padding(10, 0, 10, 0)
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer))
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(80, Byte), Integer))
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.gridTransactions.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle6
        Me.gridTransactions.ColumnHeadersHeight = 38
        Me.gridTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        DataGridViewCellStyle7.Padding = New System.Windows.Forms.Padding(10, 0, 10, 0)
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(140, Byte), Integer))
        DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.gridTransactions.DefaultCellStyle = DataGridViewCellStyle7
        Me.gridTransactions.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridTransactions.EnableHeadersVisualStyles = False
        Me.gridTransactions.GridColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.gridTransactions.GridLineColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.gridTransactions.HeaderBackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.gridTransactions.HeaderForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gridTransactions.HeaderGradientColor = System.Drawing.Color.Empty
        Me.gridTransactions.HoverRowColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gridTransactions.Location = New System.Drawing.Point(20, 70)
        Me.gridTransactions.Name = "gridTransactions"
        Me.gridTransactions.Preset = monstermcGuiDll.MGridPreset.Custom
        Me.gridTransactions.RowBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gridTransactions.RowForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.gridTransactions.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer))
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(80, Byte), Integer))
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer))
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(80, Byte), Integer))
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.gridTransactions.RowHeadersDefaultCellStyle = DataGridViewCellStyle8
        Me.gridTransactions.RowHeadersVisible = False
        Me.gridTransactions.RowTemplate.Height = 34
        Me.gridTransactions.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gridTransactions.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.gridTransactions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.gridTransactions.ShowSelectionAccent = True
        Me.gridTransactions.ShowZebra = True
        Me.gridTransactions.Size = New System.Drawing.Size(1050, 770)
        Me.gridTransactions.TabIndex = 0
        '
        'pnlTransSpacer
        '
        Me.pnlTransSpacer.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.pnlTransSpacer.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTransSpacer.Location = New System.Drawing.Point(20, 58)
        Me.pnlTransSpacer.Name = "pnlTransSpacer"
        Me.pnlTransSpacer.Size = New System.Drawing.Size(1050, 12)
        Me.pnlTransSpacer.TabIndex = 1
        '
        'txtTransSearch
        '
        Me.txtTransSearch.BackColor = System.Drawing.Color.White
        Me.txtTransSearch.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.txtTransSearch.Dock = System.Windows.Forms.DockStyle.Top
        Me.txtTransSearch.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtTransSearch.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtTransSearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.txtTransSearch.IconColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.txtTransSearch.Location = New System.Drawing.Point(20, 20)
        Me.txtTransSearch.Name = "txtTransSearch"
        Me.txtTransSearch.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(155, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.txtTransSearch.PlaceholderText = "Filter by description or category..."
        Me.txtTransSearch.Size = New System.Drawing.Size(1050, 38)
        Me.txtTransSearch.TabIndex = 2
        '
        'tabPageInvoices
        '
        Me.tabPageInvoices.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.tabPageInvoices.Controls.Add(Me.flowInvoices)
        Me.tabPageInvoices.Location = New System.Drawing.Point(190, 0)
        Me.tabPageInvoices.Name = "tabPageInvoices"
        Me.tabPageInvoices.Padding = New System.Windows.Forms.Padding(20)
        Me.tabPageInvoices.Size = New System.Drawing.Size(1090, 860)
        Me.tabPageInvoices.TabIndex = 2
        Me.tabPageInvoices.Text = "Invoices"
        '
        'flowInvoices
        '
        Me.flowInvoices.AutoScroll = True
        Me.flowInvoices.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.flowInvoices.Controls.Add(Me.cardInv1)
        Me.flowInvoices.Controls.Add(Me.cardInv2)
        Me.flowInvoices.Controls.Add(Me.cardInv3)
        Me.flowInvoices.Controls.Add(Me.cardInv4)
        Me.flowInvoices.Dock = System.Windows.Forms.DockStyle.Fill
        Me.flowInvoices.Location = New System.Drawing.Point(20, 20)
        Me.flowInvoices.Name = "flowInvoices"
        Me.flowInvoices.Size = New System.Drawing.Size(1050, 820)
        Me.flowInvoices.TabIndex = 0
        '
        'cardInv1
        '
        Me.cardInv1.BackColor = System.Drawing.Color.Transparent
        Me.cardInv1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(233, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.cardInv1.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(123, Byte), Integer))
        Me.cardInv1.ButtonHoverColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.cardInv1.ButtonText = "Paid"
        Me.cardInv1.ButtonTextColor = System.Drawing.Color.White
        Me.cardInv1.CardColor = System.Drawing.Color.White
        Me.cardInv1.CornerRadius = 12
        Me.cardInv1.Description = "Amount due: $2,400.00"
        Me.cardInv1.DescriptionColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.cardInv1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cardInv1.Image = Nothing
        Me.cardInv1.Location = New System.Drawing.Point(0, 0)
        Me.cardInv1.Margin = New System.Windows.Forms.Padding(0, 0, 16, 16)
        Me.cardInv1.Name = "cardInv1"
        Me.cardInv1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cardInv1.Size = New System.Drawing.Size(270, 150)
        Me.cardInv1.TabIndex = 0
        Me.cardInv1.Title = "INV-1042 - Acme Co."
        Me.cardInv1.TitleColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        '
        'cardInv2
        '
        Me.cardInv2.BackColor = System.Drawing.Color.Transparent
        Me.cardInv2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(233, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.cardInv2.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cardInv2.ButtonHoverColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.cardInv2.ButtonText = "Pending"
        Me.cardInv2.ButtonTextColor = System.Drawing.Color.White
        Me.cardInv2.CardColor = System.Drawing.Color.White
        Me.cardInv2.CornerRadius = 12
        Me.cardInv2.Description = "Amount due: $1,150.00"
        Me.cardInv2.DescriptionColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.cardInv2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cardInv2.Image = Nothing
        Me.cardInv2.Location = New System.Drawing.Point(286, 0)
        Me.cardInv2.Margin = New System.Windows.Forms.Padding(0, 0, 16, 16)
        Me.cardInv2.Name = "cardInv2"
        Me.cardInv2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cardInv2.Size = New System.Drawing.Size(270, 150)
        Me.cardInv2.TabIndex = 1
        Me.cardInv2.Title = "INV-1043 - Blue Horizon LLC"
        Me.cardInv2.TitleColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        '
        'cardInv3
        '
        Me.cardInv3.BackColor = System.Drawing.Color.Transparent
        Me.cardInv3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(233, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.cardInv3.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.cardInv3.ButtonHoverColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.cardInv3.ButtonText = "Overdue"
        Me.cardInv3.ButtonTextColor = System.Drawing.Color.White
        Me.cardInv3.CardColor = System.Drawing.Color.White
        Me.cardInv3.CornerRadius = 12
        Me.cardInv3.Description = "Amount due: $875.00"
        Me.cardInv3.DescriptionColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.cardInv3.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cardInv3.Image = Nothing
        Me.cardInv3.Location = New System.Drawing.Point(572, 0)
        Me.cardInv3.Margin = New System.Windows.Forms.Padding(0, 0, 16, 16)
        Me.cardInv3.Name = "cardInv3"
        Me.cardInv3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cardInv3.Size = New System.Drawing.Size(270, 150)
        Me.cardInv3.TabIndex = 2
        Me.cardInv3.Title = "INV-1044 - Oak & Co."
        Me.cardInv3.TitleColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        '
        'cardInv4
        '
        Me.cardInv4.BackColor = System.Drawing.Color.Transparent
        Me.cardInv4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(233, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.cardInv4.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(123, Byte), Integer))
        Me.cardInv4.ButtonHoverColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.cardInv4.ButtonText = "Paid"
        Me.cardInv4.ButtonTextColor = System.Drawing.Color.White
        Me.cardInv4.CardColor = System.Drawing.Color.White
        Me.cardInv4.CornerRadius = 12
        Me.cardInv4.Description = "Amount due: $3,200.00"
        Me.cardInv4.DescriptionColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.cardInv4.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cardInv4.Image = Nothing
        Me.cardInv4.Location = New System.Drawing.Point(0, 166)
        Me.cardInv4.Margin = New System.Windows.Forms.Padding(0, 0, 16, 16)
        Me.cardInv4.Name = "cardInv4"
        Me.cardInv4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cardInv4.Size = New System.Drawing.Size(270, 150)
        Me.cardInv4.TabIndex = 3
        Me.cardInv4.Title = "INV-1045 - Nova Studio"
        Me.cardInv4.TitleColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        '
        'tabPageReports
        '
        Me.tabPageReports.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.tabPageReports.Controls.Add(Me.chartReports)
        Me.tabPageReports.Location = New System.Drawing.Point(190, 0)
        Me.tabPageReports.Name = "tabPageReports"
        Me.tabPageReports.Padding = New System.Windows.Forms.Padding(20)
        Me.tabPageReports.Size = New System.Drawing.Size(1090, 860)
        Me.tabPageReports.TabIndex = 3
        Me.tabPageReports.Text = "Reports"
        '
        'chartReports
        '
        Me.chartReports.AxisColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chartReports.BackColor = System.Drawing.Color.White
        Me.chartReports.CategoryLabels = New String() {"Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"}
        Me.chartReports.ChartType = monstermcGuiDll.MChartType.Line
        Me.chartReports.Dock = System.Windows.Forms.DockStyle.Fill
        Me.chartReports.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.chartReports.GridColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chartReports.Location = New System.Drawing.Point(20, 20)
        Me.chartReports.Name = "chartReports"
        Me.chartReports.Preset = monstermcGuiDll.MChartPreset.Custom
        Me.chartReports.Size = New System.Drawing.Size(1050, 820)
        Me.chartReports.Smooth = True
        Me.chartReports.TabIndex = 0
        Me.chartReports.TextColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.chartReports.Title = "Income vs Expenses - 12 Months"
        '
        'tabPageSettings
        '
        Me.tabPageSettings.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.tabPageSettings.Controls.Add(Me.lblLanguage)
        Me.tabPageSettings.Controls.Add(Me.switcher)
        Me.tabPageSettings.Controls.Add(Me.lblDarkMode)
        Me.tabPageSettings.Controls.Add(Me.toggleDarkMode)
        Me.tabPageSettings.Controls.Add(Me.btnExport)
        Me.tabPageSettings.Location = New System.Drawing.Point(190, 0)
        Me.tabPageSettings.Name = "tabPageSettings"
        Me.tabPageSettings.Padding = New System.Windows.Forms.Padding(20)
        Me.tabPageSettings.Size = New System.Drawing.Size(1090, 860)
        Me.tabPageSettings.TabIndex = 4
        Me.tabPageSettings.Text = "Settings"
        '
        'lblLanguage
        '
        Me.lblLanguage.AutoSize = True
        Me.lblLanguage.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.lblLanguage.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblLanguage.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.lblLanguage.Location = New System.Drawing.Point(0, 0)
        Me.lblLanguage.Name = "lblLanguage"
        Me.lblLanguage.Size = New System.Drawing.Size(59, 17)
        Me.lblLanguage.TabIndex = 0
        Me.lblLanguage.Text = "Language"
        '
        'switcher
        '
        Me.switcher.ActiveColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.switcher.ActiveTextColor = System.Drawing.Color.White
        Me.switcher.BackColor = System.Drawing.Color.Transparent
        Me.switcher.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.switcher.HoverColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(231, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.switcher.IdleColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.switcher.IdleTextColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.switcher.Location = New System.Drawing.Point(0, 28)
        Me.switcher.Name = "switcher"
        Me.switcher.Size = New System.Drawing.Size(200, 32)
        Me.switcher.TabIndex = 1
        '
        'lblDarkMode
        '
        Me.lblDarkMode.AutoSize = True
        Me.lblDarkMode.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.lblDarkMode.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblDarkMode.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.lblDarkMode.Location = New System.Drawing.Point(0, 84)
        Me.lblDarkMode.Name = "lblDarkMode"
        Me.lblDarkMode.Size = New System.Drawing.Size(67, 17)
        Me.lblDarkMode.TabIndex = 2
        Me.lblDarkMode.Text = "Dark mode"
        '
        'toggleDarkMode
        '
        Me.toggleDarkMode.Location = New System.Drawing.Point(0, 112)
        Me.toggleDarkMode.Name = "toggleDarkMode"
        Me.toggleDarkMode.Size = New System.Drawing.Size(60, 30)
        Me.toggleDarkMode.TabIndex = 3
        '
        'btnExport
        '
        Me.btnExport.BackColor = System.Drawing.Color.Transparent
        Me.btnExport.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.btnExport.ForeColor = System.Drawing.Color.White
        Me.btnExport.Location = New System.Drawing.Point(0, 164)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(160, 36)
        Me.btnExport.TabIndex = 4
        Me.btnExport.Text = "Export all data"
        '
        'AccountingDashboardForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1280, 860)
        Me.Controls.Add(Me.header)
        Me.Controls.Add(Me.tabs)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Name = "AccountingDashboardForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Finance Manager - Dashboard"
        Me.header.ResumeLayout(False)
        Me.header.PerformLayout()
        Me.tabs.ResumeLayout(False)
        Me.tabPageDashboard.ResumeLayout(False)
        Me.pnlBottomRow.ResumeLayout(False)
        Me.txCard.ResumeLayout(False)
        CType(Me.txGrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gaugePanel.ResumeLayout(False)
        Me.rowEntertainment.ResumeLayout(False)
        Me.rowRent.ResumeLayout(False)
        Me.rowGroceries.ResumeLayout(False)
        Me.pnlChartRow.ResumeLayout(False)
        Me.pnlKpiRow.ResumeLayout(False)
        Me.cardBalance.ResumeLayout(False)
        Me.cardBalance.PerformLayout()
        Me.cardIncome.ResumeLayout(False)
        Me.cardIncome.PerformLayout()
        Me.cardExpenses.ResumeLayout(False)
        Me.cardExpenses.PerformLayout()
        Me.cardSavings.ResumeLayout(False)
        Me.cardSavings.PerformLayout()
        Me.tabPageTransactions.ResumeLayout(False)
        CType(Me.gridTransactions, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabPageInvoices.ResumeLayout(False)
        Me.flowInvoices.ResumeLayout(False)
        Me.tabPageReports.ResumeLayout(False)
        Me.tabPageSettings.ResumeLayout(False)
        Me.tabPageSettings.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents header As System.Windows.Forms.Panel
    Friend WithEvents headerSep As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As monstermcGuiDll.MLabel
    Friend WithEvents txtHeaderSearch As monstermcGuiDll.MSearchBox
    Friend WithEvents btnBell As monstermcGuiDll.MButton
    Friend WithEvents badgeBell As monstermcGuiDll.MBadge
    Friend WithEvents avatarUser As monstermcGuiDll.MCirclePictureBox
    Friend WithEvents lblUserName As monstermcGuiDll.MLabel
    Friend WithEvents lblUserRole As monstermcGuiDll.MLabel
    Friend WithEvents tabs As monstermcGuiDll.MvTabControlPlus
    Friend WithEvents tabPageDashboard As System.Windows.Forms.TabPage
    Friend WithEvents tabPageTransactions As System.Windows.Forms.TabPage
    Friend WithEvents tabPageInvoices As System.Windows.Forms.TabPage
    Friend WithEvents tabPageReports As System.Windows.Forms.TabPage
    Friend WithEvents tabPageSettings As System.Windows.Forms.TabPage
    Friend WithEvents pnlKpiRow As System.Windows.Forms.Panel
    Friend WithEvents cardBalance As monstermcGuiDll.MShadowPanel
    Friend WithEvents barBalance As System.Windows.Forms.Panel
    Friend WithEvents lblBalanceCap As monstermcGuiDll.MLabel
    Friend WithEvents lblBalanceVal As monstermcGuiDll.MLabel
    Friend WithEvents lblBalanceSub As monstermcGuiDll.MLabel
    Friend WithEvents cardIncome As monstermcGuiDll.MShadowPanel
    Friend WithEvents barIncome As System.Windows.Forms.Panel
    Friend WithEvents lblIncomeCap As monstermcGuiDll.MLabel
    Friend WithEvents lblIncomeVal As monstermcGuiDll.MLabel
    Friend WithEvents lblIncomeSub As monstermcGuiDll.MLabel
    Friend WithEvents cardExpenses As monstermcGuiDll.MShadowPanel
    Friend WithEvents barExpenses As System.Windows.Forms.Panel
    Friend WithEvents lblExpensesCap As monstermcGuiDll.MLabel
    Friend WithEvents lblExpensesVal As monstermcGuiDll.MLabel
    Friend WithEvents lblExpensesSub As monstermcGuiDll.MLabel
    Friend WithEvents cardSavings As monstermcGuiDll.MShadowPanel
    Friend WithEvents barSavings As System.Windows.Forms.Panel
    Friend WithEvents lblSavingsCap As monstermcGuiDll.MLabel
    Friend WithEvents lblSavingsVal As monstermcGuiDll.MLabel
    Friend WithEvents lblSavingsSub As monstermcGuiDll.MLabel
    Friend WithEvents pnlSpacer1 As System.Windows.Forms.Panel
    Friend WithEvents pnlChartRow As System.Windows.Forms.Panel
    Friend WithEvents chartIncomeExpense As monstermcGuiDll.MChart
    Friend WithEvents chartCategory As monstermcGuiDll.MChart
    Friend WithEvents pnlSpacer2 As System.Windows.Forms.Panel
    Friend WithEvents pnlBottomRow As System.Windows.Forms.Panel
    Friend WithEvents txCard As monstermcGuiDll.MShadowPanel
    Friend WithEvents txTitle As monstermcGuiDll.MLabel
    Friend WithEvents txGrid As monstermcGuiDll.MDataGridView
    Friend WithEvents gaugePanel As monstermcGuiDll.MShadowPanel
    Friend WithEvents gaugeTitle As monstermcGuiDll.MLabel
    Friend WithEvents gauge As monstermcGuiDll.MRadialGaugePlus
    Friend WithEvents rowGroceries As System.Windows.Forms.Panel
    Friend WithEvents lblGroceries As monstermcGuiDll.MLabel
    Friend WithEvents barGroceries As monstermcGuiDll.MProgressBar
    Friend WithEvents rowRent As System.Windows.Forms.Panel
    Friend WithEvents lblRent As monstermcGuiDll.MLabel
    Friend WithEvents barRent As monstermcGuiDll.MProgressBar
    Friend WithEvents rowEntertainment As System.Windows.Forms.Panel
    Friend WithEvents lblEntertainment As monstermcGuiDll.MLabel
    Friend WithEvents barEntertainment As monstermcGuiDll.MProgressBar
    Friend WithEvents txtTransSearch As monstermcGuiDll.MSearchBox
    Friend WithEvents pnlTransSpacer As System.Windows.Forms.Panel
    Friend WithEvents gridTransactions As monstermcGuiDll.MDataGridView
    Friend WithEvents flowInvoices As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents cardInv1 As monstermcGuiDll.MCard
    Friend WithEvents cardInv2 As monstermcGuiDll.MCard
    Friend WithEvents cardInv3 As monstermcGuiDll.MCard
    Friend WithEvents cardInv4 As monstermcGuiDll.MCard
    Friend WithEvents chartReports As monstermcGuiDll.MChart
    Friend WithEvents lblLanguage As monstermcGuiDll.MLabel
    Friend WithEvents switcher As monstermcGuiDll.MLanguageSwitcher
    Friend WithEvents lblDarkMode As monstermcGuiDll.MLabel
    Friend WithEvents toggleDarkMode As monstermcGuiDll.MToggleSwitch
    Friend WithEvents btnExport As monstermcGuiDll.MButton
End Class