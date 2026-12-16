' monstermcGui Test Desgin Libary - "Top Picks" (dark, frameless, no theme frame)
' Window chrome is built from standalone components: MGradientPanel + MPanel header + MControlBox + MShadowForm + MResizeForm + MDragControl + MCloseForm.
' Add a Form named FormTopRanking and replace its Designer file with this one.
' NOTE: app names/icons below are original placeholders (generic glyphs), not real trademarked logos - swap in your own art/names freely.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormTopRanking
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
        Me.lblTitle = New monstermcGuiDll.MLabel()
        Me.lblSubtitle = New monstermcGuiDll.MLabel()
        Me.ctlBox = New monstermcGuiDll.MControlBox()
        Me.accentBar = New monstermcGuiDll.MGradientPanel()
        Me.pnlRoot = New monstermcGuiDll.MContainer()
        Me.card1 = New monstermcGuiDll.MPanel()
        Me.iconBadge1 = New monstermcGuiDll.MPanel()
        Me.lblIcon1 = New monstermcGuiDll.MLabel()
        Me.lblName1 = New monstermcGuiDll.MLabel()
        Me.rank1 = New monstermcGuiDll.MCircleButton()
        Me.card2 = New monstermcGuiDll.MPanel()
        Me.iconBadge2 = New monstermcGuiDll.MPanel()
        Me.lblIcon2 = New monstermcGuiDll.MLabel()
        Me.lblName2 = New monstermcGuiDll.MLabel()
        Me.rank2 = New monstermcGuiDll.MCircleButton()
        Me.card3 = New monstermcGuiDll.MPanel()
        Me.iconBadge3 = New monstermcGuiDll.MPanel()
        Me.lblIcon3 = New monstermcGuiDll.MLabel()
        Me.lblName3 = New monstermcGuiDll.MLabel()
        Me.rank3 = New monstermcGuiDll.MCircleButton()
        Me.card4 = New monstermcGuiDll.MPanel()
        Me.iconBadge4 = New monstermcGuiDll.MPanel()
        Me.lblIcon4 = New monstermcGuiDll.MLabel()
        Me.lblName4 = New monstermcGuiDll.MLabel()
        Me.rank4 = New monstermcGuiDll.MCircleButton()
        Me.card5 = New monstermcGuiDll.MPanel()
        Me.iconBadge5 = New monstermcGuiDll.MPanel()
        Me.lblIcon5 = New monstermcGuiDll.MLabel()
        Me.lblName5 = New monstermcGuiDll.MLabel()
        Me.rank5 = New monstermcGuiDll.MCircleButton()
        Me.card6 = New monstermcGuiDll.MPanel()
        Me.iconBadge6 = New monstermcGuiDll.MPanel()
        Me.lblIcon6 = New monstermcGuiDll.MLabel()
        Me.lblName6 = New monstermcGuiDll.MLabel()
        Me.rank6 = New monstermcGuiDll.MCircleButton()
        Me.card7 = New monstermcGuiDll.MPanel()
        Me.iconBadge7 = New monstermcGuiDll.MPanel()
        Me.lblIcon7 = New monstermcGuiDll.MLabel()
        Me.lblName7 = New monstermcGuiDll.MLabel()
        Me.rank7 = New monstermcGuiDll.MCircleButton()
        Me.card8 = New monstermcGuiDll.MPanel()
        Me.iconBadge8 = New monstermcGuiDll.MPanel()
        Me.lblIcon8 = New monstermcGuiDll.MLabel()
        Me.lblName8 = New monstermcGuiDll.MLabel()
        Me.rank8 = New monstermcGuiDll.MCircleButton()
        Me.card9 = New monstermcGuiDll.MPanel()
        Me.iconBadge9 = New monstermcGuiDll.MPanel()
        Me.lblIcon9 = New monstermcGuiDll.MLabel()
        Me.lblName9 = New monstermcGuiDll.MLabel()
        Me.rank9 = New monstermcGuiDll.MCircleButton()
        Me.card10 = New monstermcGuiDll.MPanel()
        Me.iconBadge10 = New monstermcGuiDll.MPanel()
        Me.lblIcon10 = New monstermcGuiDll.MLabel()
        Me.lblName10 = New monstermcGuiDll.MLabel()
        Me.rank10 = New monstermcGuiDll.MCircleButton()
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.bg.SuspendLayout()
        Me.header.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.card1.SuspendLayout()
        Me.iconBadge1.SuspendLayout()
        Me.card2.SuspendLayout()
        Me.iconBadge2.SuspendLayout()
        Me.card3.SuspendLayout()
        Me.iconBadge3.SuspendLayout()
        Me.card4.SuspendLayout()
        Me.iconBadge4.SuspendLayout()
        Me.card5.SuspendLayout()
        Me.iconBadge5.SuspendLayout()
        Me.card6.SuspendLayout()
        Me.iconBadge6.SuspendLayout()
        Me.card7.SuspendLayout()
        Me.iconBadge7.SuspendLayout()
        Me.card8.SuspendLayout()
        Me.iconBadge8.SuspendLayout()
        Me.card9.SuspendLayout()
        Me.iconBadge9.SuspendLayout()
        Me.card10.SuspendLayout()
        Me.iconBadge10.SuspendLayout()
        Me.SuspendLayout()
        '
        'bg
        '
        Me.bg.BackColor = System.Drawing.Color.Transparent
        Me.bg.BorderRadius = 0
        Me.bg.Controls.Add(Me.header)
        Me.bg.Controls.Add(Me.accentBar)
        Me.bg.Controls.Add(Me.pnlRoot)
        Me.bg.Dock = System.Windows.Forms.DockStyle.Fill
        Me.bg.EndColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(11, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.bg.GradientAngle = 90.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Padding = New System.Windows.Forms.Padding(6)
        Me.bg.Size = New System.Drawing.Size(1000, 620)
        Me.bg.StartColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(26, Byte), Integer))
        Me.bg.TabIndex = 0
        '
        'header
        '
        Me.header.BackColor = System.Drawing.Color.Transparent
        Me.header.BorderRadius = 0
        Me.header.BorderThickness = 0
        Me.header.Controls.Add(Me.lblTitle)
        Me.header.Controls.Add(Me.lblSubtitle)
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.Elevation = 2
        Me.header.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.Padding = New System.Windows.Forms.Padding(6)
        Me.header.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.header.ShowShadow = True
        Me.header.Size = New System.Drawing.Size(1000, 90)
        Me.header.TabIndex = 0
        '
        'lblTitle
        '
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.lblTitle.Location = New System.Drawing.Point(28, 14)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(360, 32)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "🏆  Top 10 Picks"
        '
        'lblSubtitle
        '
        Me.lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(155, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.lblSubtitle.Location = New System.Drawing.Point(30, 48)
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.Size = New System.Drawing.Size(420, 20)
        Me.lblSubtitle.TabIndex = 1
        Me.lblSubtitle.Text = "Most popular this week - pick one to continue"
        '
        'ctlBox
        '
        Me.ctlBox.BackColor = System.Drawing.Color.Transparent
        Me.ctlBox.BoxStyle = monstermcGuiDll.MControlBoxStyle.Circles
        Me.ctlBox.Location = New System.Drawing.Point(850, 25)
        Me.ctlBox.Name = "ctlBox"
        Me.ctlBox.ShowMaximize = False
        Me.ctlBox.Size = New System.Drawing.Size(52, 40)
        Me.ctlBox.TabIndex = 2
        '
        'accentBar
        '
        Me.accentBar.BackColor = System.Drawing.Color.Transparent
        Me.accentBar.BorderRadius = 0
        Me.accentBar.EndColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.accentBar.GradientAngle = 0!
        Me.accentBar.Location = New System.Drawing.Point(0, 90)
        Me.accentBar.Name = "accentBar"
        Me.accentBar.Padding = New System.Windows.Forms.Padding(6)
        Me.accentBar.Size = New System.Drawing.Size(1000, 4)
        Me.accentBar.StartColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.accentBar.TabIndex = 1
        '
        'pnlRoot
        '
        Me.pnlRoot.BackColor = System.Drawing.Color.Transparent
        Me.pnlRoot.BorderRadius = 0
        Me.pnlRoot.BorderThickness = 0
        Me.pnlRoot.Controls.Add(Me.card1)
        Me.pnlRoot.Controls.Add(Me.card2)
        Me.pnlRoot.Controls.Add(Me.card3)
        Me.pnlRoot.Controls.Add(Me.card4)
        Me.pnlRoot.Controls.Add(Me.card5)
        Me.pnlRoot.Controls.Add(Me.card6)
        Me.pnlRoot.Controls.Add(Me.card7)
        Me.pnlRoot.Controls.Add(Me.card8)
        Me.pnlRoot.Controls.Add(Me.card9)
        Me.pnlRoot.Controls.Add(Me.card10)
        Me.pnlRoot.FillColor = System.Drawing.Color.Transparent
        Me.pnlRoot.Location = New System.Drawing.Point(0, 94)
        Me.pnlRoot.Name = "pnlRoot"
        Me.pnlRoot.Padding = New System.Windows.Forms.Padding(8)
        Me.pnlRoot.Size = New System.Drawing.Size(1000, 543)
        Me.pnlRoot.TabIndex = 2
        '
        'card1
        '
        Me.card1.BackColor = System.Drawing.Color.Transparent
        Me.card1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.card1.BorderRadius = 18
        Me.card1.BorderThickness = 2
        Me.card1.Controls.Add(Me.iconBadge1)
        Me.card1.Controls.Add(Me.lblName1)
        Me.card1.Controls.Add(Me.rank1)
        Me.card1.Elevation = 2
        Me.card1.FillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(164, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.card1.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(95, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.card1.GradientAngle = 135.0!
        Me.card1.HoverBorderColor = System.Drawing.Color.White
        Me.card1.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.card1.HoverLift = True
        Me.card1.Location = New System.Drawing.Point(25, 76)
        Me.card1.Name = "card1"
        Me.card1.Padding = New System.Windows.Forms.Padding(6)
        Me.card1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.card1.ShadowSize = 10
        Me.card1.ShowShadow = True
        Me.card1.Size = New System.Drawing.Size(170, 210)
        Me.card1.TabIndex = 0
        '
        'iconBadge1
        '
        Me.iconBadge1.BackColor = System.Drawing.Color.Transparent
        Me.iconBadge1.BorderRadius = 20
        Me.iconBadge1.BorderThickness = 0
        Me.iconBadge1.Controls.Add(Me.lblIcon1)
        Me.iconBadge1.FillColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.iconBadge1.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.iconBadge1.Location = New System.Drawing.Point(53, 22)
        Me.iconBadge1.Name = "iconBadge1"
        Me.iconBadge1.Padding = New System.Windows.Forms.Padding(6)
        Me.iconBadge1.Size = New System.Drawing.Size(64, 64)
        Me.iconBadge1.TabIndex = 0
        '
        'lblIcon1
        '
        Me.lblIcon1.Font = New System.Drawing.Font("Segoe UI Emoji", 20.0!)
        Me.lblIcon1.ForeColor = System.Drawing.Color.White
        Me.lblIcon1.Location = New System.Drawing.Point(0, 0)
        Me.lblIcon1.Name = "lblIcon1"
        Me.lblIcon1.Size = New System.Drawing.Size(64, 64)
        Me.lblIcon1.TabIndex = 0
        Me.lblIcon1.Text = "🧊"
        Me.lblIcon1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblName1
        '
        Me.lblName1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblName1.ForeColor = System.Drawing.Color.White
        Me.lblName1.Location = New System.Drawing.Point(8, 96)
        Me.lblName1.Name = "lblName1"
        Me.lblName1.Size = New System.Drawing.Size(154, 40)
        Me.lblName1.TabIndex = 1
        Me.lblName1.Text = "Cube Rush"
        Me.lblName1.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'rank1
        '
        Me.rank1.BackColor = System.Drawing.Color.Transparent
        Me.rank1.BorderRadius = 9999
        Me.rank1.CheckedRingColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.rank1.CheckedRingColor2 = System.Drawing.Color.White
        Me.rank1.Circular = True
        Me.rank1.ClipImage = True
        Me.rank1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rank1.FillColor = System.Drawing.Color.Transparent
        Me.rank1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.rank1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(10, Byte), Integer))
        Me.rank1.HoverColor = System.Drawing.Color.Transparent
        Me.rank1.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.rank1.HoverRingColor = System.Drawing.Color.White
        Me.rank1.HoverRingColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.rank1.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.rank1.ImagePadding = 0
        Me.rank1.Location = New System.Drawing.Point(63, 152)
        Me.rank1.Name = "rank1"
        Me.rank1.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.rank1.PressedColor = System.Drawing.Color.Transparent
        Me.rank1.RingColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.rank1.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.rank1.Size = New System.Drawing.Size(44, 44)
        Me.rank1.TabIndex = 2
        Me.rank1.Text = "1"
        '
        'card2
        '
        Me.card2.BackColor = System.Drawing.Color.Transparent
        Me.card2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.card2.BorderRadius = 18
        Me.card2.BorderThickness = 2
        Me.card2.Controls.Add(Me.iconBadge2)
        Me.card2.Controls.Add(Me.lblName2)
        Me.card2.Controls.Add(Me.rank2)
        Me.card2.Elevation = 2
        Me.card2.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.card2.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.card2.GradientAngle = 135.0!
        Me.card2.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.card2.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.card2.HoverLift = True
        Me.card2.Location = New System.Drawing.Point(215, 76)
        Me.card2.Name = "card2"
        Me.card2.Padding = New System.Windows.Forms.Padding(6)
        Me.card2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.card2.ShadowSize = 10
        Me.card2.ShowShadow = True
        Me.card2.Size = New System.Drawing.Size(170, 210)
        Me.card2.TabIndex = 1
        '
        'iconBadge2
        '
        Me.iconBadge2.BackColor = System.Drawing.Color.Transparent
        Me.iconBadge2.BorderRadius = 20
        Me.iconBadge2.BorderThickness = 0
        Me.iconBadge2.Controls.Add(Me.lblIcon2)
        Me.iconBadge2.FillColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.iconBadge2.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.iconBadge2.Location = New System.Drawing.Point(53, 22)
        Me.iconBadge2.Name = "iconBadge2"
        Me.iconBadge2.Padding = New System.Windows.Forms.Padding(6)
        Me.iconBadge2.Size = New System.Drawing.Size(64, 64)
        Me.iconBadge2.TabIndex = 0
        '
        'lblIcon2
        '
        Me.lblIcon2.Font = New System.Drawing.Font("Segoe UI Emoji", 20.0!)
        Me.lblIcon2.ForeColor = System.Drawing.Color.White
        Me.lblIcon2.Location = New System.Drawing.Point(0, 0)
        Me.lblIcon2.Name = "lblIcon2"
        Me.lblIcon2.Size = New System.Drawing.Size(64, 64)
        Me.lblIcon2.TabIndex = 0
        Me.lblIcon2.Text = "💬"
        Me.lblIcon2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblName2
        '
        Me.lblName2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblName2.ForeColor = System.Drawing.Color.White
        Me.lblName2.Location = New System.Drawing.Point(8, 96)
        Me.lblName2.Name = "lblName2"
        Me.lblName2.Size = New System.Drawing.Size(154, 40)
        Me.lblName2.TabIndex = 1
        Me.lblName2.Text = "Turbo Chat"
        Me.lblName2.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'rank2
        '
        Me.rank2.BackColor = System.Drawing.Color.Transparent
        Me.rank2.BorderRadius = 9999
        Me.rank2.CheckedRingColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.rank2.CheckedRingColor2 = System.Drawing.Color.White
        Me.rank2.Circular = True
        Me.rank2.ClipImage = True
        Me.rank2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rank2.FillColor = System.Drawing.Color.Transparent
        Me.rank2.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.rank2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(10, Byte), Integer))
        Me.rank2.HoverColor = System.Drawing.Color.Transparent
        Me.rank2.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.rank2.HoverRingColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.rank2.HoverRingColor2 = System.Drawing.Color.White
        Me.rank2.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.rank2.ImagePadding = 0
        Me.rank2.Location = New System.Drawing.Point(63, 152)
        Me.rank2.Name = "rank2"
        Me.rank2.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.rank2.PressedColor = System.Drawing.Color.Transparent
        Me.rank2.RingColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.rank2.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.rank2.Size = New System.Drawing.Size(44, 44)
        Me.rank2.TabIndex = 2
        Me.rank2.Text = "2"
        '
        'card3
        '
        Me.card3.BackColor = System.Drawing.Color.Transparent
        Me.card3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(106, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(154, Byte), Integer))
        Me.card3.BorderRadius = 18
        Me.card3.BorderThickness = 2
        Me.card3.Controls.Add(Me.iconBadge3)
        Me.card3.Controls.Add(Me.lblName3)
        Me.card3.Controls.Add(Me.rank3)
        Me.card3.Elevation = 2
        Me.card3.FillColor = System.Drawing.Color.FromArgb(CType(CType(106, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(154, Byte), Integer))
        Me.card3.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(49, Byte), Integer), CType(CType(8, Byte), Integer), CType(CType(88, Byte), Integer))
        Me.card3.GradientAngle = 135.0!
        Me.card3.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.card3.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(189, Byte), Integer))
        Me.card3.HoverLift = True
        Me.card3.Location = New System.Drawing.Point(405, 76)
        Me.card3.Name = "card3"
        Me.card3.Padding = New System.Windows.Forms.Padding(6)
        Me.card3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.card3.ShadowSize = 10
        Me.card3.ShowShadow = True
        Me.card3.Size = New System.Drawing.Size(170, 210)
        Me.card3.TabIndex = 2
        '
        'iconBadge3
        '
        Me.iconBadge3.BackColor = System.Drawing.Color.Transparent
        Me.iconBadge3.BorderRadius = 20
        Me.iconBadge3.BorderThickness = 0
        Me.iconBadge3.Controls.Add(Me.lblIcon3)
        Me.iconBadge3.FillColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.iconBadge3.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.iconBadge3.Location = New System.Drawing.Point(53, 22)
        Me.iconBadge3.Name = "iconBadge3"
        Me.iconBadge3.Padding = New System.Windows.Forms.Padding(6)
        Me.iconBadge3.Size = New System.Drawing.Size(64, 64)
        Me.iconBadge3.TabIndex = 0
        '
        'lblIcon3
        '
        Me.lblIcon3.Font = New System.Drawing.Font("Segoe UI Emoji", 20.0!)
        Me.lblIcon3.ForeColor = System.Drawing.Color.White
        Me.lblIcon3.Location = New System.Drawing.Point(0, 0)
        Me.lblIcon3.Name = "lblIcon3"
        Me.lblIcon3.Size = New System.Drawing.Size(64, 64)
        Me.lblIcon3.TabIndex = 0
        Me.lblIcon3.Text = "⚔"
        Me.lblIcon3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblName3
        '
        Me.lblName3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblName3.ForeColor = System.Drawing.Color.White
        Me.lblName3.Location = New System.Drawing.Point(8, 96)
        Me.lblName3.Name = "lblName3"
        Me.lblName3.Size = New System.Drawing.Size(154, 40)
        Me.lblName3.TabIndex = 1
        Me.lblName3.Text = "Kingdom Clash"
        Me.lblName3.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'rank3
        '
        Me.rank3.BackColor = System.Drawing.Color.Transparent
        Me.rank3.BorderRadius = 9999
        Me.rank3.CheckedRingColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.rank3.CheckedRingColor2 = System.Drawing.Color.White
        Me.rank3.Circular = True
        Me.rank3.ClipImage = True
        Me.rank3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rank3.FillColor = System.Drawing.Color.Transparent
        Me.rank3.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.rank3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(10, Byte), Integer))
        Me.rank3.HoverColor = System.Drawing.Color.Transparent
        Me.rank3.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.rank3.HoverRingColor = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(87, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.rank3.HoverRingColor2 = System.Drawing.Color.White
        Me.rank3.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.rank3.ImagePadding = 0
        Me.rank3.Location = New System.Drawing.Point(63, 152)
        Me.rank3.Name = "rank3"
        Me.rank3.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.rank3.PressedColor = System.Drawing.Color.Transparent
        Me.rank3.RingColor = System.Drawing.Color.FromArgb(CType(CType(49, Byte), Integer), CType(CType(8, Byte), Integer), CType(CType(88, Byte), Integer))
        Me.rank3.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(106, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(154, Byte), Integer))
        Me.rank3.Size = New System.Drawing.Size(44, 44)
        Me.rank3.TabIndex = 2
        Me.rank3.Text = "3"
        '
        'card4
        '
        Me.card4.BackColor = System.Drawing.Color.Transparent
        Me.card4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.card4.BorderRadius = 18
        Me.card4.BorderThickness = 2
        Me.card4.Controls.Add(Me.iconBadge4)
        Me.card4.Controls.Add(Me.lblName4)
        Me.card4.Controls.Add(Me.rank4)
        Me.card4.Elevation = 2
        Me.card4.FillColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.card4.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.card4.GradientAngle = 135.0!
        Me.card4.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.card4.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(136, Byte), Integer), CType(CType(227, Byte), Integer))
        Me.card4.HoverLift = True
        Me.card4.Location = New System.Drawing.Point(595, 76)
        Me.card4.Name = "card4"
        Me.card4.Padding = New System.Windows.Forms.Padding(6)
        Me.card4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.card4.ShadowSize = 10
        Me.card4.ShowShadow = True
        Me.card4.Size = New System.Drawing.Size(170, 210)
        Me.card4.TabIndex = 3
        '
        'iconBadge4
        '
        Me.iconBadge4.BackColor = System.Drawing.Color.Transparent
        Me.iconBadge4.BorderRadius = 20
        Me.iconBadge4.BorderThickness = 0
        Me.iconBadge4.Controls.Add(Me.lblIcon4)
        Me.iconBadge4.FillColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.iconBadge4.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.iconBadge4.Location = New System.Drawing.Point(53, 22)
        Me.iconBadge4.Name = "iconBadge4"
        Me.iconBadge4.Padding = New System.Windows.Forms.Padding(6)
        Me.iconBadge4.Size = New System.Drawing.Size(64, 64)
        Me.iconBadge4.TabIndex = 0
        '
        'lblIcon4
        '
        Me.lblIcon4.Font = New System.Drawing.Font("Segoe UI Emoji", 20.0!)
        Me.lblIcon4.ForeColor = System.Drawing.Color.White
        Me.lblIcon4.Location = New System.Drawing.Point(0, 0)
        Me.lblIcon4.Name = "lblIcon4"
        Me.lblIcon4.Size = New System.Drawing.Size(64, 64)
        Me.lblIcon4.TabIndex = 0
        Me.lblIcon4.Text = "🎯"
        Me.lblIcon4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblName4
        '
        Me.lblName4.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblName4.ForeColor = System.Drawing.Color.White
        Me.lblName4.Location = New System.Drawing.Point(8, 96)
        Me.lblName4.Name = "lblName4"
        Me.lblName4.Size = New System.Drawing.Size(154, 40)
        Me.lblName4.TabIndex = 1
        Me.lblName4.Text = "Battle Zone"
        Me.lblName4.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'rank4
        '
        Me.rank4.BackColor = System.Drawing.Color.Transparent
        Me.rank4.BorderRadius = 9999
        Me.rank4.CheckedRingColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.rank4.CheckedRingColor2 = System.Drawing.Color.White
        Me.rank4.Circular = True
        Me.rank4.ClipImage = True
        Me.rank4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rank4.FillColor = System.Drawing.Color.Transparent
        Me.rank4.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.rank4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(10, Byte), Integer))
        Me.rank4.HoverColor = System.Drawing.Color.Transparent
        Me.rank4.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.rank4.HoverRingColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(161, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.rank4.HoverRingColor2 = System.Drawing.Color.White
        Me.rank4.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.rank4.ImagePadding = 0
        Me.rank4.Location = New System.Drawing.Point(63, 152)
        Me.rank4.Name = "rank4"
        Me.rank4.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.rank4.PressedColor = System.Drawing.Color.Transparent
        Me.rank4.RingColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.rank4.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.rank4.Size = New System.Drawing.Size(44, 44)
        Me.rank4.TabIndex = 2
        Me.rank4.Text = "4"
        '
        'card5
        '
        Me.card5.BackColor = System.Drawing.Color.Transparent
        Me.card5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(97, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.card5.BorderRadius = 18
        Me.card5.BorderThickness = 2
        Me.card5.Controls.Add(Me.iconBadge5)
        Me.card5.Controls.Add(Me.lblName5)
        Me.card5.Controls.Add(Me.rank5)
        Me.card5.Elevation = 2
        Me.card5.FillColor = System.Drawing.Color.FromArgb(CType(CType(97, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.card5.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.card5.GradientAngle = 135.0!
        Me.card5.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.card5.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(132, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(95, Byte), Integer))
        Me.card5.HoverLift = True
        Me.card5.Location = New System.Drawing.Point(785, 76)
        Me.card5.Name = "card5"
        Me.card5.Padding = New System.Windows.Forms.Padding(6)
        Me.card5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.card5.ShadowSize = 10
        Me.card5.ShowShadow = True
        Me.card5.Size = New System.Drawing.Size(170, 210)
        Me.card5.TabIndex = 4
        '
        'iconBadge5
        '
        Me.iconBadge5.BackColor = System.Drawing.Color.Transparent
        Me.iconBadge5.BorderRadius = 20
        Me.iconBadge5.BorderThickness = 0
        Me.iconBadge5.Controls.Add(Me.lblIcon5)
        Me.iconBadge5.FillColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.iconBadge5.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.iconBadge5.Location = New System.Drawing.Point(53, 22)
        Me.iconBadge5.Name = "iconBadge5"
        Me.iconBadge5.Padding = New System.Windows.Forms.Padding(6)
        Me.iconBadge5.Size = New System.Drawing.Size(64, 64)
        Me.iconBadge5.TabIndex = 0
        '
        'lblIcon5
        '
        Me.lblIcon5.Font = New System.Drawing.Font("Segoe UI Emoji", 20.0!)
        Me.lblIcon5.ForeColor = System.Drawing.Color.White
        Me.lblIcon5.Location = New System.Drawing.Point(0, 0)
        Me.lblIcon5.Name = "lblIcon5"
        Me.lblIcon5.Size = New System.Drawing.Size(64, 64)
        Me.lblIcon5.TabIndex = 0
        Me.lblIcon5.Text = "❄"
        Me.lblIcon5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblName5
        '
        Me.lblName5.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblName5.ForeColor = System.Drawing.Color.White
        Me.lblName5.Location = New System.Drawing.Point(8, 96)
        Me.lblName5.Name = "lblName5"
        Me.lblName5.Size = New System.Drawing.Size(154, 40)
        Me.lblName5.TabIndex = 1
        Me.lblName5.Text = "Frost Realm"
        Me.lblName5.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'rank5
        '
        Me.rank5.BackColor = System.Drawing.Color.Transparent
        Me.rank5.BorderRadius = 9999
        Me.rank5.CheckedRingColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.rank5.CheckedRingColor2 = System.Drawing.Color.White
        Me.rank5.Circular = True
        Me.rank5.ClipImage = True
        Me.rank5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rank5.FillColor = System.Drawing.Color.Transparent
        Me.rank5.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.rank5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(10, Byte), Integer))
        Me.rank5.HoverColor = System.Drawing.Color.Transparent
        Me.rank5.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.rank5.HoverRingColor = System.Drawing.Color.FromArgb(CType(CType(157, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.rank5.HoverRingColor2 = System.Drawing.Color.White
        Me.rank5.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.rank5.ImagePadding = 0
        Me.rank5.Location = New System.Drawing.Point(63, 152)
        Me.rank5.Name = "rank5"
        Me.rank5.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.rank5.PressedColor = System.Drawing.Color.Transparent
        Me.rank5.RingColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.rank5.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(97, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.rank5.Size = New System.Drawing.Size(44, 44)
        Me.rank5.TabIndex = 2
        Me.rank5.Text = "5"
        '
        'card6
        '
        Me.card6.BackColor = System.Drawing.Color.Transparent
        Me.card6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(198, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.card6.BorderRadius = 18
        Me.card6.BorderThickness = 2
        Me.card6.Controls.Add(Me.iconBadge6)
        Me.card6.Controls.Add(Me.lblName6)
        Me.card6.Controls.Add(Me.rank6)
        Me.card6.Elevation = 2
        Me.card6.FillColor = System.Drawing.Color.FromArgb(CType(CType(198, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.card6.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(10, Byte), Integer))
        Me.card6.GradientAngle = 135.0!
        Me.card6.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.card6.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.card6.HoverLift = True
        Me.card6.Location = New System.Drawing.Point(25, 308)
        Me.card6.Name = "card6"
        Me.card6.Padding = New System.Windows.Forms.Padding(6)
        Me.card6.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.card6.ShadowSize = 10
        Me.card6.ShowShadow = True
        Me.card6.Size = New System.Drawing.Size(170, 210)
        Me.card6.TabIndex = 5
        '
        'iconBadge6
        '
        Me.iconBadge6.BackColor = System.Drawing.Color.Transparent
        Me.iconBadge6.BorderRadius = 20
        Me.iconBadge6.BorderThickness = 0
        Me.iconBadge6.Controls.Add(Me.lblIcon6)
        Me.iconBadge6.FillColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.iconBadge6.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.iconBadge6.Location = New System.Drawing.Point(53, 22)
        Me.iconBadge6.Name = "iconBadge6"
        Me.iconBadge6.Padding = New System.Windows.Forms.Padding(6)
        Me.iconBadge6.Size = New System.Drawing.Size(64, 64)
        Me.iconBadge6.TabIndex = 0
        '
        'lblIcon6
        '
        Me.lblIcon6.Font = New System.Drawing.Font("Segoe UI Emoji", 20.0!)
        Me.lblIcon6.ForeColor = System.Drawing.Color.White
        Me.lblIcon6.Location = New System.Drawing.Point(0, 0)
        Me.lblIcon6.Name = "lblIcon6"
        Me.lblIcon6.Size = New System.Drawing.Size(64, 64)
        Me.lblIcon6.TabIndex = 0
        Me.lblIcon6.Text = "🏃"
        Me.lblIcon6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblName6
        '
        Me.lblName6.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblName6.ForeColor = System.Drawing.Color.White
        Me.lblName6.Location = New System.Drawing.Point(8, 96)
        Me.lblName6.Name = "lblName6"
        Me.lblName6.Size = New System.Drawing.Size(154, 40)
        Me.lblName6.TabIndex = 1
        Me.lblName6.Text = "Sprint Dash"
        Me.lblName6.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'rank6
        '
        Me.rank6.BackColor = System.Drawing.Color.Transparent
        Me.rank6.BorderRadius = 9999
        Me.rank6.CheckedRingColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.rank6.CheckedRingColor2 = System.Drawing.Color.White
        Me.rank6.Circular = True
        Me.rank6.ClipImage = True
        Me.rank6.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rank6.FillColor = System.Drawing.Color.Transparent
        Me.rank6.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.rank6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(10, Byte), Integer))
        Me.rank6.HoverColor = System.Drawing.Color.Transparent
        Me.rank6.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.rank6.HoverRingColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.rank6.HoverRingColor2 = System.Drawing.Color.White
        Me.rank6.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.rank6.ImagePadding = 0
        Me.rank6.Location = New System.Drawing.Point(63, 152)
        Me.rank6.Name = "rank6"
        Me.rank6.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.rank6.PressedColor = System.Drawing.Color.Transparent
        Me.rank6.RingColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(10, Byte), Integer))
        Me.rank6.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(198, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.rank6.Size = New System.Drawing.Size(44, 44)
        Me.rank6.TabIndex = 2
        Me.rank6.Text = "6"
        '
        'card7
        '
        Me.card7.BackColor = System.Drawing.Color.Transparent
        Me.card7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.card7.BorderRadius = 18
        Me.card7.BorderThickness = 2
        Me.card7.Controls.Add(Me.iconBadge7)
        Me.card7.Controls.Add(Me.lblName7)
        Me.card7.Controls.Add(Me.rank7)
        Me.card7.Elevation = 2
        Me.card7.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.card7.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(5, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.card7.GradientAngle = 135.0!
        Me.card7.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.card7.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.card7.HoverLift = True
        Me.card7.Location = New System.Drawing.Point(215, 308)
        Me.card7.Name = "card7"
        Me.card7.Padding = New System.Windows.Forms.Padding(6)
        Me.card7.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.card7.ShadowSize = 10
        Me.card7.ShowShadow = True
        Me.card7.Size = New System.Drawing.Size(170, 210)
        Me.card7.TabIndex = 6
        '
        'iconBadge7
        '
        Me.iconBadge7.BackColor = System.Drawing.Color.Transparent
        Me.iconBadge7.BorderRadius = 20
        Me.iconBadge7.BorderThickness = 0
        Me.iconBadge7.Controls.Add(Me.lblIcon7)
        Me.iconBadge7.FillColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.iconBadge7.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.iconBadge7.Location = New System.Drawing.Point(53, 22)
        Me.iconBadge7.Name = "iconBadge7"
        Me.iconBadge7.Padding = New System.Windows.Forms.Padding(6)
        Me.iconBadge7.Size = New System.Drawing.Size(64, 64)
        Me.iconBadge7.TabIndex = 0
        '
        'lblIcon7
        '
        Me.lblIcon7.Font = New System.Drawing.Font("Segoe UI Emoji", 20.0!)
        Me.lblIcon7.ForeColor = System.Drawing.Color.White
        Me.lblIcon7.Location = New System.Drawing.Point(0, 0)
        Me.lblIcon7.Name = "lblIcon7"
        Me.lblIcon7.Size = New System.Drawing.Size(64, 64)
        Me.lblIcon7.TabIndex = 0
        Me.lblIcon7.Text = "🪖"
        Me.lblIcon7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblName7
        '
        Me.lblName7.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblName7.ForeColor = System.Drawing.Color.White
        Me.lblName7.Location = New System.Drawing.Point(8, 96)
        Me.lblName7.Name = "lblName7"
        Me.lblName7.Size = New System.Drawing.Size(154, 40)
        Me.lblName7.TabIndex = 1
        Me.lblName7.Text = "Combat Ops"
        Me.lblName7.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'rank7
        '
        Me.rank7.BackColor = System.Drawing.Color.Transparent
        Me.rank7.BorderRadius = 9999
        Me.rank7.CheckedRingColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.rank7.CheckedRingColor2 = System.Drawing.Color.White
        Me.rank7.Circular = True
        Me.rank7.ClipImage = True
        Me.rank7.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rank7.FillColor = System.Drawing.Color.Transparent
        Me.rank7.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.rank7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(10, Byte), Integer))
        Me.rank7.HoverColor = System.Drawing.Color.Transparent
        Me.rank7.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.rank7.HoverRingColor = System.Drawing.Color.FromArgb(CType(CType(75, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.rank7.HoverRingColor2 = System.Drawing.Color.White
        Me.rank7.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.rank7.ImagePadding = 0
        Me.rank7.Location = New System.Drawing.Point(63, 152)
        Me.rank7.Name = "rank7"
        Me.rank7.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.rank7.PressedColor = System.Drawing.Color.Transparent
        Me.rank7.RingColor = System.Drawing.Color.FromArgb(CType(CType(5, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.rank7.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.rank7.Size = New System.Drawing.Size(44, 44)
        Me.rank7.TabIndex = 2
        Me.rank7.Text = "7"
        '
        'card8
        '
        Me.card8.BackColor = System.Drawing.Color.Transparent
        Me.card8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.card8.BorderRadius = 18
        Me.card8.BorderThickness = 2
        Me.card8.Controls.Add(Me.iconBadge8)
        Me.card8.Controls.Add(Me.lblName8)
        Me.card8.Controls.Add(Me.rank8)
        Me.card8.Elevation = 2
        Me.card8.FillColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.card8.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(5, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.card8.GradientAngle = 135.0!
        Me.card8.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.card8.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(175, Byte), Integer), CType(CType(55, Byte), Integer), CType(CType(155, Byte), Integer))
        Me.card8.HoverLift = True
        Me.card8.Location = New System.Drawing.Point(405, 308)
        Me.card8.Name = "card8"
        Me.card8.Padding = New System.Windows.Forms.Padding(6)
        Me.card8.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.card8.ShadowSize = 10
        Me.card8.ShowShadow = True
        Me.card8.Size = New System.Drawing.Size(170, 210)
        Me.card8.TabIndex = 7
        '
        'iconBadge8
        '
        Me.iconBadge8.BackColor = System.Drawing.Color.Transparent
        Me.iconBadge8.BorderRadius = 20
        Me.iconBadge8.BorderThickness = 0
        Me.iconBadge8.Controls.Add(Me.lblIcon8)
        Me.iconBadge8.FillColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.iconBadge8.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.iconBadge8.Location = New System.Drawing.Point(53, 22)
        Me.iconBadge8.Name = "iconBadge8"
        Me.iconBadge8.Padding = New System.Windows.Forms.Padding(6)
        Me.iconBadge8.Size = New System.Drawing.Size(64, 64)
        Me.iconBadge8.TabIndex = 0
        '
        'lblIcon8
        '
        Me.lblIcon8.Font = New System.Drawing.Font("Segoe UI Emoji", 20.0!)
        Me.lblIcon8.ForeColor = System.Drawing.Color.White
        Me.lblIcon8.Location = New System.Drawing.Point(0, 0)
        Me.lblIcon8.Name = "lblIcon8"
        Me.lblIcon8.Size = New System.Drawing.Size(64, 64)
        Me.lblIcon8.TabIndex = 0
        Me.lblIcon8.Text = "🗨"
        Me.lblIcon8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblName8
        '
        Me.lblName8.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblName8.ForeColor = System.Drawing.Color.White
        Me.lblName8.Location = New System.Drawing.Point(8, 96)
        Me.lblName8.Name = "lblName8"
        Me.lblName8.Size = New System.Drawing.Size(154, 40)
        Me.lblName8.TabIndex = 1
        Me.lblName8.Text = "Talk Circle"
        Me.lblName8.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'rank8
        '
        Me.rank8.BackColor = System.Drawing.Color.Transparent
        Me.rank8.BorderRadius = 9999
        Me.rank8.CheckedRingColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.rank8.CheckedRingColor2 = System.Drawing.Color.White
        Me.rank8.Circular = True
        Me.rank8.ClipImage = True
        Me.rank8.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rank8.FillColor = System.Drawing.Color.Transparent
        Me.rank8.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.rank8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(10, Byte), Integer))
        Me.rank8.HoverColor = System.Drawing.Color.Transparent
        Me.rank8.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.rank8.HoverRingColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.rank8.HoverRingColor2 = System.Drawing.Color.White
        Me.rank8.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.rank8.ImagePadding = 0
        Me.rank8.Location = New System.Drawing.Point(63, 152)
        Me.rank8.Name = "rank8"
        Me.rank8.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.rank8.PressedColor = System.Drawing.Color.Transparent
        Me.rank8.RingColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(5, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.rank8.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.rank8.Size = New System.Drawing.Size(44, 44)
        Me.rank8.TabIndex = 2
        Me.rank8.Text = "8"
        '
        'card9
        '
        Me.card9.BackColor = System.Drawing.Color.Transparent
        Me.card9.BorderColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.card9.BorderRadius = 18
        Me.card9.BorderThickness = 2
        Me.card9.Controls.Add(Me.iconBadge9)
        Me.card9.Controls.Add(Me.lblName9)
        Me.card9.Controls.Add(Me.rank9)
        Me.card9.Elevation = 2
        Me.card9.FillColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.card9.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(5, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.card9.GradientAngle = 135.0!
        Me.card9.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.card9.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.card9.HoverLift = True
        Me.card9.Location = New System.Drawing.Point(595, 308)
        Me.card9.Name = "card9"
        Me.card9.Padding = New System.Windows.Forms.Padding(6)
        Me.card9.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.card9.ShadowSize = 10
        Me.card9.ShowShadow = True
        Me.card9.Size = New System.Drawing.Size(170, 200)
        Me.card9.TabIndex = 8
        '
        'iconBadge9
        '
        Me.iconBadge9.BackColor = System.Drawing.Color.Transparent
        Me.iconBadge9.BorderRadius = 20
        Me.iconBadge9.BorderThickness = 0
        Me.iconBadge9.Controls.Add(Me.lblIcon9)
        Me.iconBadge9.FillColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.iconBadge9.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.iconBadge9.Location = New System.Drawing.Point(53, 22)
        Me.iconBadge9.Name = "iconBadge9"
        Me.iconBadge9.Padding = New System.Windows.Forms.Padding(6)
        Me.iconBadge9.Size = New System.Drawing.Size(64, 64)
        Me.iconBadge9.TabIndex = 0
        '
        'lblIcon9
        '
        Me.lblIcon9.Font = New System.Drawing.Font("Segoe UI Emoji", 20.0!)
        Me.lblIcon9.ForeColor = System.Drawing.Color.White
        Me.lblIcon9.Location = New System.Drawing.Point(0, 0)
        Me.lblIcon9.Name = "lblIcon9"
        Me.lblIcon9.Size = New System.Drawing.Size(64, 64)
        Me.lblIcon9.TabIndex = 0
        Me.lblIcon9.Text = "💥"
        Me.lblIcon9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblName9
        '
        Me.lblName9.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblName9.ForeColor = System.Drawing.Color.White
        Me.lblName9.Location = New System.Drawing.Point(8, 96)
        Me.lblName9.Name = "lblName9"
        Me.lblName9.Size = New System.Drawing.Size(154, 40)
        Me.lblName9.TabIndex = 1
        Me.lblName9.Text = "Warfare GO"
        Me.lblName9.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'rank9
        '
        Me.rank9.BackColor = System.Drawing.Color.Transparent
        Me.rank9.BorderRadius = 9999
        Me.rank9.CheckedRingColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.rank9.CheckedRingColor2 = System.Drawing.Color.White
        Me.rank9.Circular = True
        Me.rank9.ClipImage = True
        Me.rank9.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rank9.FillColor = System.Drawing.Color.Transparent
        Me.rank9.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.rank9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(10, Byte), Integer))
        Me.rank9.HoverColor = System.Drawing.Color.Transparent
        Me.rank9.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.rank9.HoverRingColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.rank9.HoverRingColor2 = System.Drawing.Color.White
        Me.rank9.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.rank9.ImagePadding = 0
        Me.rank9.Location = New System.Drawing.Point(63, 152)
        Me.rank9.Name = "rank9"
        Me.rank9.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.rank9.PressedColor = System.Drawing.Color.Transparent
        Me.rank9.RingColor = System.Drawing.Color.FromArgb(CType(CType(5, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.rank9.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.rank9.Size = New System.Drawing.Size(44, 44)
        Me.rank9.TabIndex = 2
        Me.rank9.Text = "9"
        '
        'card10
        '
        Me.card10.BackColor = System.Drawing.Color.Transparent
        Me.card10.BorderColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.card10.BorderRadius = 18
        Me.card10.BorderThickness = 2
        Me.card10.Controls.Add(Me.iconBadge10)
        Me.card10.Controls.Add(Me.lblName10)
        Me.card10.Controls.Add(Me.rank10)
        Me.card10.Elevation = 2
        Me.card10.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.card10.FillGradientColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.card10.GradientAngle = 135.0!
        Me.card10.HoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.card10.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(145, Byte), Integer))
        Me.card10.HoverLift = True
        Me.card10.Location = New System.Drawing.Point(785, 308)
        Me.card10.Name = "card10"
        Me.card10.Padding = New System.Windows.Forms.Padding(6)
        Me.card10.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.card10.ShadowSize = 10
        Me.card10.ShowShadow = True
        Me.card10.Size = New System.Drawing.Size(170, 210)
        Me.card10.TabIndex = 9
        '
        'iconBadge10
        '
        Me.iconBadge10.BackColor = System.Drawing.Color.Transparent
        Me.iconBadge10.BorderRadius = 20
        Me.iconBadge10.BorderThickness = 0
        Me.iconBadge10.Controls.Add(Me.lblIcon10)
        Me.iconBadge10.FillColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.iconBadge10.HoverFillColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.iconBadge10.Location = New System.Drawing.Point(53, 22)
        Me.iconBadge10.Name = "iconBadge10"
        Me.iconBadge10.Padding = New System.Windows.Forms.Padding(6)
        Me.iconBadge10.Size = New System.Drawing.Size(64, 64)
        Me.iconBadge10.TabIndex = 0
        '
        'lblIcon10
        '
        Me.lblIcon10.Font = New System.Drawing.Font("Segoe UI Emoji", 20.0!)
        Me.lblIcon10.ForeColor = System.Drawing.Color.White
        Me.lblIcon10.Location = New System.Drawing.Point(0, 0)
        Me.lblIcon10.Name = "lblIcon10"
        Me.lblIcon10.Size = New System.Drawing.Size(64, 64)
        Me.lblIcon10.TabIndex = 0
        Me.lblIcon10.Text = "🟩"
        Me.lblIcon10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblName10
        '
        Me.lblName10.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblName10.ForeColor = System.Drawing.Color.White
        Me.lblName10.Location = New System.Drawing.Point(8, 96)
        Me.lblName10.Name = "lblName10"
        Me.lblName10.Size = New System.Drawing.Size(154, 40)
        Me.lblName10.TabIndex = 1
        Me.lblName10.Text = "Block Puzzle"
        Me.lblName10.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'rank10
        '
        Me.rank10.BackColor = System.Drawing.Color.Transparent
        Me.rank10.BorderRadius = 9999
        Me.rank10.CheckedRingColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.rank10.CheckedRingColor2 = System.Drawing.Color.White
        Me.rank10.Circular = True
        Me.rank10.ClipImage = True
        Me.rank10.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rank10.FillColor = System.Drawing.Color.Transparent
        Me.rank10.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.rank10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(10, Byte), Integer))
        Me.rank10.HoverColor = System.Drawing.Color.Transparent
        Me.rank10.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.rank10.HoverRingColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.rank10.HoverRingColor2 = System.Drawing.Color.White
        Me.rank10.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.rank10.ImagePadding = 0
        Me.rank10.Location = New System.Drawing.Point(63, 152)
        Me.rank10.Name = "rank10"
        Me.rank10.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.rank10.PressedColor = System.Drawing.Color.Transparent
        Me.rank10.RingColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.rank10.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.rank10.Size = New System.Drawing.Size(44, 44)
        Me.rank10.TabIndex = 2
        Me.rank10.Text = "10"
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
        'FormTopRanking
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(11, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1000, 620)
        Me.Controls.Add(Me.bg)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormTopRanking"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Top Picks"
        Me.bg.ResumeLayout(False)
        Me.header.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.card1.ResumeLayout(False)
        Me.iconBadge1.ResumeLayout(False)
        Me.card2.ResumeLayout(False)
        Me.iconBadge2.ResumeLayout(False)
        Me.card3.ResumeLayout(False)
        Me.iconBadge3.ResumeLayout(False)
        Me.card4.ResumeLayout(False)
        Me.iconBadge4.ResumeLayout(False)
        Me.card5.ResumeLayout(False)
        Me.iconBadge5.ResumeLayout(False)
        Me.card6.ResumeLayout(False)
        Me.iconBadge6.ResumeLayout(False)
        Me.card7.ResumeLayout(False)
        Me.iconBadge7.ResumeLayout(False)
        Me.card8.ResumeLayout(False)
        Me.iconBadge8.ResumeLayout(False)
        Me.card9.ResumeLayout(False)
        Me.iconBadge9.ResumeLayout(False)
        Me.card10.ResumeLayout(False)
        Me.iconBadge10.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents bg As monstermcGuiDll.MGradientPanel
    Friend WithEvents header As monstermcGuiDll.MPanel
    Friend WithEvents lblTitle As monstermcGuiDll.MLabel
    Friend WithEvents lblSubtitle As monstermcGuiDll.MLabel
    Friend WithEvents ctlBox As monstermcGuiDll.MControlBox
    Friend WithEvents accentBar As monstermcGuiDll.MGradientPanel
    Friend WithEvents pnlRoot As monstermcGuiDll.MContainer
    Friend WithEvents card1 As monstermcGuiDll.MPanel
    Friend WithEvents iconBadge1 As monstermcGuiDll.MPanel
    Friend WithEvents lblIcon1 As monstermcGuiDll.MLabel
    Friend WithEvents lblName1 As monstermcGuiDll.MLabel
    Friend WithEvents rank1 As monstermcGuiDll.MCircleButton
    Friend WithEvents card2 As monstermcGuiDll.MPanel
    Friend WithEvents iconBadge2 As monstermcGuiDll.MPanel
    Friend WithEvents lblIcon2 As monstermcGuiDll.MLabel
    Friend WithEvents lblName2 As monstermcGuiDll.MLabel
    Friend WithEvents rank2 As monstermcGuiDll.MCircleButton
    Friend WithEvents card3 As monstermcGuiDll.MPanel
    Friend WithEvents iconBadge3 As monstermcGuiDll.MPanel
    Friend WithEvents lblIcon3 As monstermcGuiDll.MLabel
    Friend WithEvents lblName3 As monstermcGuiDll.MLabel
    Friend WithEvents rank3 As monstermcGuiDll.MCircleButton
    Friend WithEvents card4 As monstermcGuiDll.MPanel
    Friend WithEvents iconBadge4 As monstermcGuiDll.MPanel
    Friend WithEvents lblIcon4 As monstermcGuiDll.MLabel
    Friend WithEvents lblName4 As monstermcGuiDll.MLabel
    Friend WithEvents rank4 As monstermcGuiDll.MCircleButton
    Friend WithEvents card5 As monstermcGuiDll.MPanel
    Friend WithEvents iconBadge5 As monstermcGuiDll.MPanel
    Friend WithEvents lblIcon5 As monstermcGuiDll.MLabel
    Friend WithEvents lblName5 As monstermcGuiDll.MLabel
    Friend WithEvents rank5 As monstermcGuiDll.MCircleButton
    Friend WithEvents card6 As monstermcGuiDll.MPanel
    Friend WithEvents iconBadge6 As monstermcGuiDll.MPanel
    Friend WithEvents lblIcon6 As monstermcGuiDll.MLabel
    Friend WithEvents lblName6 As monstermcGuiDll.MLabel
    Friend WithEvents rank6 As monstermcGuiDll.MCircleButton
    Friend WithEvents card7 As monstermcGuiDll.MPanel
    Friend WithEvents iconBadge7 As monstermcGuiDll.MPanel
    Friend WithEvents lblIcon7 As monstermcGuiDll.MLabel
    Friend WithEvents lblName7 As monstermcGuiDll.MLabel
    Friend WithEvents rank7 As monstermcGuiDll.MCircleButton
    Friend WithEvents card8 As monstermcGuiDll.MPanel
    Friend WithEvents iconBadge8 As monstermcGuiDll.MPanel
    Friend WithEvents lblIcon8 As monstermcGuiDll.MLabel
    Friend WithEvents lblName8 As monstermcGuiDll.MLabel
    Friend WithEvents rank8 As monstermcGuiDll.MCircleButton
    Friend WithEvents card9 As monstermcGuiDll.MPanel
    Friend WithEvents iconBadge9 As monstermcGuiDll.MPanel
    Friend WithEvents lblIcon9 As monstermcGuiDll.MLabel
    Friend WithEvents lblName9 As monstermcGuiDll.MLabel
    Friend WithEvents rank9 As monstermcGuiDll.MCircleButton
    Friend WithEvents card10 As monstermcGuiDll.MPanel
    Friend WithEvents iconBadge10 As monstermcGuiDll.MPanel
    Friend WithEvents lblIcon10 As monstermcGuiDll.MLabel
    Friend WithEvents lblName10 As monstermcGuiDll.MLabel
    Friend WithEvents rank10 As monstermcGuiDll.MCircleButton
    Friend WithEvents shadow As monstermcGuiDll.MShadowForm
    Friend WithEvents resizer As monstermcGuiDll.MResizeForm
    Friend WithEvents dragger As monstermcGuiDll.MDragControl
    Friend WithEvents closer As monstermcGuiDll.MCloseForm
End Class