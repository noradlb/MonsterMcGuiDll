' monstermcGui Test Desgin Libary - Design 09: "Sandwich POS" (dark, frameless, no theme frame)
' Window chrome is built from standalone components: MGradientPanel + MPanel header + MControlBox + MShadowForm + MResizeForm + MDragControl + MCloseForm.
' Add a Form named FormSandwichPOS and replace its Designer file with this one.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormSandwichPOS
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
        Me.txtSearch = New monstermcGuiDll.MTextBox()
        Me.ordType0 = New monstermcGuiDll.MChip()
        Me.ordType1 = New monstermcGuiDll.MChip()
        Me.ordType2 = New monstermcGuiDll.MChip()
        Me.avStaff = New monstermcGuiDll.MCircleButton()
        Me.ctlBox = New monstermcGuiDll.MControlBox()
        Me.pnlRoot = New monstermcGuiDll.MContainer()
        Me.rail = New monstermcGuiDll.MPanel()
        Me.cat0 = New monstermcGuiDll.MPanel()
        Me.catAv0 = New monstermcGuiDll.MCircleButton()
        Me.catL0 = New monstermcGuiDll.MLabel()
        Me.cat1 = New monstermcGuiDll.MPanel()
        Me.catAv1 = New monstermcGuiDll.MCircleButton()
        Me.catL1 = New monstermcGuiDll.MLabel()
        Me.cat2 = New monstermcGuiDll.MPanel()
        Me.catAv2 = New monstermcGuiDll.MCircleButton()
        Me.catL2 = New monstermcGuiDll.MLabel()
        Me.cat3 = New monstermcGuiDll.MPanel()
        Me.catAv3 = New monstermcGuiDll.MCircleButton()
        Me.catL3 = New monstermcGuiDll.MLabel()
        Me.cat4 = New monstermcGuiDll.MPanel()
        Me.catAv4 = New monstermcGuiDll.MCircleButton()
        Me.catL4 = New monstermcGuiDll.MLabel()
        Me.cat5 = New monstermcGuiDll.MPanel()
        Me.catAv5 = New monstermcGuiDll.MCircleButton()
        Me.catL5 = New monstermcGuiDll.MLabel()
        Me.cat6 = New monstermcGuiDll.MPanel()
        Me.catAv6 = New monstermcGuiDll.MCircleButton()
        Me.catL6 = New monstermcGuiDll.MLabel()
        Me.cardMenu = New monstermcGuiDll.MPanel()
        Me.lblMenuT = New monstermcGuiDll.MLabel()
        Me.pMenuN = New monstermcGuiDll.MLabel()
        Me.sepMenu = New monstermcGuiDll.MHSeparator()
        Me.mi0 = New monstermcGuiDll.MPanel()
        Me.miAv0 = New monstermcGuiDll.MCircleButton()
        Me.miN0 = New monstermcGuiDll.MLabel()
        Me.miD0 = New monstermcGuiDll.MLabel()
        Me.miP0 = New monstermcGuiDll.MLabel()
        Me.miAdd0 = New monstermcGuiDll.MGradientButton()
        Me.mi1 = New monstermcGuiDll.MPanel()
        Me.miAv1 = New monstermcGuiDll.MCircleButton()
        Me.miN1 = New monstermcGuiDll.MLabel()
        Me.miD1 = New monstermcGuiDll.MLabel()
        Me.miP1 = New monstermcGuiDll.MLabel()
        Me.miAdd1 = New monstermcGuiDll.MGradientButton()
        Me.mi2 = New monstermcGuiDll.MPanel()
        Me.miAv2 = New monstermcGuiDll.MCircleButton()
        Me.miN2 = New monstermcGuiDll.MLabel()
        Me.miD2 = New monstermcGuiDll.MLabel()
        Me.miP2 = New monstermcGuiDll.MLabel()
        Me.miAdd2 = New monstermcGuiDll.MGradientButton()
        Me.mi3 = New monstermcGuiDll.MPanel()
        Me.miAv3 = New monstermcGuiDll.MCircleButton()
        Me.miN3 = New monstermcGuiDll.MLabel()
        Me.miD3 = New monstermcGuiDll.MLabel()
        Me.miP3 = New monstermcGuiDll.MLabel()
        Me.miAdd3 = New monstermcGuiDll.MGradientButton()
        Me.mi4 = New monstermcGuiDll.MPanel()
        Me.miAv4 = New monstermcGuiDll.MCircleButton()
        Me.miN4 = New monstermcGuiDll.MLabel()
        Me.miD4 = New monstermcGuiDll.MLabel()
        Me.miP4 = New monstermcGuiDll.MLabel()
        Me.miAdd4 = New monstermcGuiDll.MGradientButton()
        Me.mi5 = New monstermcGuiDll.MPanel()
        Me.miAv5 = New monstermcGuiDll.MCircleButton()
        Me.miN5 = New monstermcGuiDll.MLabel()
        Me.miD5 = New monstermcGuiDll.MLabel()
        Me.miP5 = New monstermcGuiDll.MLabel()
        Me.miAdd5 = New monstermcGuiDll.MGradientButton()
        Me.mi6 = New monstermcGuiDll.MPanel()
        Me.miAv6 = New monstermcGuiDll.MCircleButton()
        Me.miN6 = New monstermcGuiDll.MLabel()
        Me.miD6 = New monstermcGuiDll.MLabel()
        Me.miP6 = New monstermcGuiDll.MLabel()
        Me.miAdd6 = New monstermcGuiDll.MGradientButton()
        Me.mi7 = New monstermcGuiDll.MPanel()
        Me.miAv7 = New monstermcGuiDll.MCircleButton()
        Me.miN7 = New monstermcGuiDll.MLabel()
        Me.miD7 = New monstermcGuiDll.MLabel()
        Me.miP7 = New monstermcGuiDll.MLabel()
        Me.miAdd7 = New monstermcGuiDll.MGradientButton()
        Me.mi8 = New monstermcGuiDll.MPanel()
        Me.miAv8 = New monstermcGuiDll.MCircleButton()
        Me.miN8 = New monstermcGuiDll.MLabel()
        Me.miD8 = New monstermcGuiDll.MLabel()
        Me.miP8 = New monstermcGuiDll.MLabel()
        Me.miAdd8 = New monstermcGuiDll.MGradientButton()
        Me.cardTicket = New monstermcGuiDll.MPanel()
        Me.lblTickT = New monstermcGuiDll.MLabel()
        Me.pTickOpen = New monstermcGuiDll.MLabel()
        Me.sepTick = New monstermcGuiDll.MHSeparator()
        Me.ol0 = New monstermcGuiDll.MPanel()
        Me.olAv0 = New monstermcGuiDll.MCircleButton()
        Me.olN0 = New monstermcGuiDll.MLabel()
        Me.olP0 = New monstermcGuiDll.MLabel()
        Me.olQ0 = New monstermcGuiDll.MNumericUpDown()
        Me.ol1 = New monstermcGuiDll.MPanel()
        Me.olAv1 = New monstermcGuiDll.MCircleButton()
        Me.olN1 = New monstermcGuiDll.MLabel()
        Me.olP1 = New monstermcGuiDll.MLabel()
        Me.olQ1 = New monstermcGuiDll.MNumericUpDown()
        Me.ol2 = New monstermcGuiDll.MPanel()
        Me.olAv2 = New monstermcGuiDll.MCircleButton()
        Me.olN2 = New monstermcGuiDll.MLabel()
        Me.olP2 = New monstermcGuiDll.MLabel()
        Me.olQ2 = New monstermcGuiDll.MNumericUpDown()
        Me.ol3 = New monstermcGuiDll.MPanel()
        Me.olAv3 = New monstermcGuiDll.MCircleButton()
        Me.olN3 = New monstermcGuiDll.MLabel()
        Me.olP3 = New monstermcGuiDll.MLabel()
        Me.olQ3 = New monstermcGuiDll.MNumericUpDown()
        Me.ol4 = New monstermcGuiDll.MPanel()
        Me.olAv4 = New monstermcGuiDll.MCircleButton()
        Me.olN4 = New monstermcGuiDll.MLabel()
        Me.olP4 = New monstermcGuiDll.MLabel()
        Me.olQ4 = New monstermcGuiDll.MNumericUpDown()
        Me.sepTick2 = New monstermcGuiDll.MHSeparator()
        Me.sk0 = New monstermcGuiDll.MLabel()
        Me.sv0 = New monstermcGuiDll.MLabel()
        Me.sk1 = New monstermcGuiDll.MLabel()
        Me.sv1 = New monstermcGuiDll.MLabel()
        Me.sk2 = New monstermcGuiDll.MLabel()
        Me.sv2 = New monstermcGuiDll.MLabel()
        Me.lblTotalK = New monstermcGuiDll.MLabel()
        Me.lblTotalV = New monstermcGuiDll.MLabel()
        Me.pay0 = New monstermcGuiDll.MChip()
        Me.pay1 = New monstermcGuiDll.MChip()
        Me.pay2 = New monstermcGuiDll.MChip()
        Me.btnCharge = New monstermcGuiDll.MGradientButton()
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.bg.SuspendLayout()
        Me.header.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.rail.SuspendLayout()
        Me.cat0.SuspendLayout()
        Me.cat1.SuspendLayout()
        Me.cat2.SuspendLayout()
        Me.cat3.SuspendLayout()
        Me.cat4.SuspendLayout()
        Me.cat5.SuspendLayout()
        Me.cat6.SuspendLayout()
        Me.cardMenu.SuspendLayout()
        Me.mi0.SuspendLayout()
        Me.mi1.SuspendLayout()
        Me.mi2.SuspendLayout()
        Me.mi3.SuspendLayout()
        Me.mi4.SuspendLayout()
        Me.mi5.SuspendLayout()
        Me.mi6.SuspendLayout()
        Me.mi7.SuspendLayout()
        Me.mi8.SuspendLayout()
        Me.cardTicket.SuspendLayout()
        Me.ol0.SuspendLayout()
        Me.ol1.SuspendLayout()
        Me.ol2.SuspendLayout()
        Me.ol3.SuspendLayout()
        Me.ol4.SuspendLayout()
        Me.SuspendLayout()
        '
        'bg
        '
        Me.bg.Controls.Add(Me.header)
        Me.bg.Controls.Add(Me.pnlRoot)
        Me.bg.BorderRadius = 0
        Me.bg.Dock = System.Windows.Forms.DockStyle.Fill
        Me.bg.EndColor = System.Drawing.Color.FromArgb(26, 16, 14)
        Me.bg.GradientAngle = 135.0!
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Name = "bg"
        Me.bg.Size = New System.Drawing.Size(1500, 900)
        Me.bg.StartColor = System.Drawing.Color.FromArgb(17, 13, 12)
        Me.bg.TabIndex = 0
        '
        'header
        '
        Me.header.Controls.Add(Me.avBrand)
        Me.header.Controls.Add(Me.lblBrand)
        Me.header.Controls.Add(Me.lblBrandSub)
        Me.header.Controls.Add(Me.txtSearch)
        Me.header.Controls.Add(Me.ordType0)
        Me.header.Controls.Add(Me.ordType1)
        Me.header.Controls.Add(Me.ordType2)
        Me.header.Controls.Add(Me.avStaff)
        Me.header.Controls.Add(Me.ctlBox)
        Me.header.BorderRadius = 0
        Me.header.BorderThickness = 0
        Me.header.Elevation = 2
        Me.header.FillColor = System.Drawing.Color.FromArgb(26, 20, 18)
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.ShadowSize = 8
        Me.header.ShowShadow = True
        Me.header.Size = New System.Drawing.Size(1500, 60)
        Me.header.TabIndex = 0
        '
        'avBrand
        '
        Me.avBrand.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.avBrand.ForeColor = System.Drawing.Color.White
        Me.avBrand.Location = New System.Drawing.Point(20, 8)
        Me.avBrand.Name = "avBrand"
        Me.avBrand.PlaceholderColor = System.Drawing.Color.FromArgb(58, 44, 36)
        Me.avBrand.RingColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.avBrand.RingColor2 = System.Drawing.Color.FromArgb(250, 189, 70)
        Me.avBrand.RingThickness = 2
        Me.avBrand.Size = New System.Drawing.Size(44, 44)
        Me.avBrand.TabIndex = 0
        Me.avBrand.Text = "UC"
        '
        'lblBrand
        '
        Me.lblBrand.AutoSize = False
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblBrand.Location = New System.Drawing.Point(76, 11)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Size = New System.Drawing.Size(220, 28)
        Me.lblBrand.TabIndex = 1
        Me.lblBrand.Text = "Urban Crust"
        Me.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblBrandSub
        '
        Me.lblBrandSub.AutoSize = False
        Me.lblBrandSub.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.lblBrandSub.Location = New System.Drawing.Point(76, 33)
        Me.lblBrandSub.Name = "lblBrandSub"
        Me.lblBrandSub.Size = New System.Drawing.Size(220, 20)
        Me.lblBrandSub.TabIndex = 2
        Me.lblBrandSub.Text = "sandwich counter POS"
        Me.lblBrandSub.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtSearch
        '
        Me.txtSearch.CornerRadius = 14
        Me.txtSearch.FillColor = System.Drawing.Color.FromArgb(38, 31, 28)
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtSearch.LeftIcon = monstermcGuiDll.MTextIcon.Search
        Me.txtSearch.Location = New System.Drawing.Point(400, 11)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.PlaceholderText = "Search the menu..."
        Me.txtSearch.Preset = monstermcGuiDll.MTextBoxPreset.Dark
        Me.txtSearch.ShowClearButton = True
        Me.txtSearch.Size = New System.Drawing.Size(300, 38)
        Me.txtSearch.Style = monstermcGuiDll.MTextBoxStyle.Filled
        Me.txtSearch.TabIndex = 3
        '
        'ordType0
        '
        Me.ordType0.BorderRadius = 17
        Me.ordType0.Checkable = True
        Me.ordType0.FillColor = System.Drawing.Color.FromArgb(38, 31, 28)
        Me.ordType0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.ordType0.ForeColor = System.Drawing.Color.White
        Me.ordType0.HoverColor = System.Drawing.Color.FromArgb(54, 44, 40)
        Me.ordType0.Location = New System.Drawing.Point(720, 13)
        Me.ordType0.Name = "ordType0"
        Me.ordType0.PressedColor = System.Drawing.Color.FromArgb(28, 22, 20)
        Me.ordType0.Selected = True
        Me.ordType0.SelectedFillColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.ordType0.SelectedTextColor = System.Drawing.Color.White
        Me.ordType0.Size = New System.Drawing.Size(100, 34)
        Me.ordType0.TabIndex = 4
        Me.ordType0.Text = "Dine-in"
        '
        'ordType1
        '
        Me.ordType1.BorderRadius = 17
        Me.ordType1.Checkable = True
        Me.ordType1.FillColor = System.Drawing.Color.FromArgb(38, 31, 28)
        Me.ordType1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.ordType1.ForeColor = System.Drawing.Color.White
        Me.ordType1.HoverColor = System.Drawing.Color.FromArgb(54, 44, 40)
        Me.ordType1.Location = New System.Drawing.Point(828, 13)
        Me.ordType1.Name = "ordType1"
        Me.ordType1.PressedColor = System.Drawing.Color.FromArgb(28, 22, 20)
        Me.ordType1.Selected = False
        Me.ordType1.SelectedFillColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.ordType1.SelectedTextColor = System.Drawing.Color.White
        Me.ordType1.Size = New System.Drawing.Size(100, 34)
        Me.ordType1.TabIndex = 5
        Me.ordType1.Text = "Takeaway"
        '
        'ordType2
        '
        Me.ordType2.BorderRadius = 17
        Me.ordType2.Checkable = True
        Me.ordType2.FillColor = System.Drawing.Color.FromArgb(38, 31, 28)
        Me.ordType2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.ordType2.ForeColor = System.Drawing.Color.White
        Me.ordType2.HoverColor = System.Drawing.Color.FromArgb(54, 44, 40)
        Me.ordType2.Location = New System.Drawing.Point(936, 13)
        Me.ordType2.Name = "ordType2"
        Me.ordType2.PressedColor = System.Drawing.Color.FromArgb(28, 22, 20)
        Me.ordType2.Selected = False
        Me.ordType2.SelectedFillColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.ordType2.SelectedTextColor = System.Drawing.Color.White
        Me.ordType2.Size = New System.Drawing.Size(100, 34)
        Me.ordType2.TabIndex = 6
        Me.ordType2.Text = "Delivery"
        '
        'avStaff
        '
        Me.avStaff.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.avStaff.ForeColor = System.Drawing.Color.White
        Me.avStaff.Location = New System.Drawing.Point(1350, 8)
        Me.avStaff.Name = "avStaff"
        Me.avStaff.PlaceholderColor = System.Drawing.Color.FromArgb(58, 44, 36)
        Me.avStaff.RingColor = System.Drawing.Color.FromArgb(45, 170, 160)
        Me.avStaff.RingColor2 = System.Drawing.Color.FromArgb(34, 140, 140)
        Me.avStaff.RingThickness = 2
        Me.avStaff.Size = New System.Drawing.Size(44, 44)
        Me.avStaff.TabIndex = 7
        Me.avStaff.Text = "RS"
        '
        'ctlBox
        '
        Me.ctlBox.BoxStyle = monstermcGuiDll.MControlBoxStyle.Circles
        Me.ctlBox.Location = New System.Drawing.Point(1404, 9)
        Me.ctlBox.Name = "ctlBox"
        Me.ctlBox.ShowMaximize = False
        Me.ctlBox.Size = New System.Drawing.Size(88, 40)
        Me.ctlBox.TabIndex = 8
        '
        'pnlRoot
        '
        Me.pnlRoot.Controls.Add(Me.rail)
        Me.pnlRoot.Controls.Add(Me.cardMenu)
        Me.pnlRoot.Controls.Add(Me.cardTicket)
        Me.pnlRoot.BorderRadius = 0
        Me.pnlRoot.FillColor = System.Drawing.Color.Transparent
        Me.pnlRoot.Location = New System.Drawing.Point(0, 60)
        Me.pnlRoot.Name = "pnlRoot"
        Me.pnlRoot.Size = New System.Drawing.Size(1500, 840)
        Me.pnlRoot.TabIndex = 1
        '
        'rail
        '
        Me.rail.Controls.Add(Me.cat0)
        Me.rail.Controls.Add(Me.cat1)
        Me.rail.Controls.Add(Me.cat2)
        Me.rail.Controls.Add(Me.cat3)
        Me.rail.Controls.Add(Me.cat4)
        Me.rail.Controls.Add(Me.cat5)
        Me.rail.Controls.Add(Me.cat6)
        Me.rail.BorderRadius = 0
        Me.rail.BorderThickness = 0
        Me.rail.FillColor = System.Drawing.Color.FromArgb(26, 20, 18)
        Me.rail.Location = New System.Drawing.Point(0, 0)
        Me.rail.Name = "rail"
        Me.rail.Size = New System.Drawing.Size(164, 840)
        Me.rail.TabIndex = 0
        '
        'cat0
        '
        Me.cat0.Controls.Add(Me.catAv0)
        Me.cat0.Controls.Add(Me.catL0)
        Me.cat0.BorderColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.cat0.BorderRadius = 16
        Me.cat0.BorderThickness = 1
        Me.cat0.FillColor = System.Drawing.Color.FromArgb(44, 32, 24)
        Me.cat0.Location = New System.Drawing.Point(12, 20)
        Me.cat0.Name = "cat0"
        Me.cat0.Size = New System.Drawing.Size(140, 64)
        Me.cat0.TabIndex = 0
        '
        'catAv0
        '
        Me.catAv0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.catAv0.ForeColor = System.Drawing.Color.White
        Me.catAv0.Location = New System.Drawing.Point(12, 10)
        Me.catAv0.Name = "catAv0"
        Me.catAv0.PlaceholderColor = System.Drawing.Color.FromArgb(58, 44, 36)
        Me.catAv0.RingColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.catAv0.RingColor2 = System.Drawing.Color.FromArgb(118, 59, 24)
        Me.catAv0.RingThickness = 2
        Me.catAv0.Size = New System.Drawing.Size(32, 32)
        Me.catAv0.TabIndex = 0
        Me.catAv0.Text = "S"
        '
        'catL0
        '
        Me.catL0.AutoSize = False
        Me.catL0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.catL0.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.catL0.Location = New System.Drawing.Point(52, 20)
        Me.catL0.Name = "catL0"
        Me.catL0.Size = New System.Drawing.Size(80, 22)
        Me.catL0.TabIndex = 1
        Me.catL0.Text = "Sandwiches"
        Me.catL0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cat1
        '
        Me.cat1.Controls.Add(Me.catAv1)
        Me.cat1.Controls.Add(Me.catL1)
        Me.cat1.BorderRadius = 16
        Me.cat1.BorderThickness = 0
        Me.cat1.FillColor = System.Drawing.Color.FromArgb(31, 25, 23)
        Me.cat1.HoverFillColor = System.Drawing.Color.FromArgb(40, 32, 28)
        Me.cat1.Location = New System.Drawing.Point(12, 98)
        Me.cat1.Name = "cat1"
        Me.cat1.Size = New System.Drawing.Size(140, 64)
        Me.cat1.TabIndex = 1
        '
        'catAv1
        '
        Me.catAv1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.catAv1.ForeColor = System.Drawing.Color.White
        Me.catAv1.Location = New System.Drawing.Point(12, 10)
        Me.catAv1.Name = "catAv1"
        Me.catAv1.PlaceholderColor = System.Drawing.Color.FromArgb(58, 44, 36)
        Me.catAv1.RingColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.catAv1.RingColor2 = System.Drawing.Color.FromArgb(118, 59, 24)
        Me.catAv1.RingThickness = 2
        Me.catAv1.Size = New System.Drawing.Size(32, 32)
        Me.catAv1.TabIndex = 0
        Me.catAv1.Text = "B"
        '
        'catL1
        '
        Me.catL1.AutoSize = False
        Me.catL1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.catL1.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.catL1.Location = New System.Drawing.Point(52, 20)
        Me.catL1.Name = "catL1"
        Me.catL1.Size = New System.Drawing.Size(80, 22)
        Me.catL1.TabIndex = 1
        Me.catL1.Text = "Burgers"
        Me.catL1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cat2
        '
        Me.cat2.Controls.Add(Me.catAv2)
        Me.cat2.Controls.Add(Me.catL2)
        Me.cat2.BorderRadius = 16
        Me.cat2.BorderThickness = 0
        Me.cat2.FillColor = System.Drawing.Color.FromArgb(31, 25, 23)
        Me.cat2.HoverFillColor = System.Drawing.Color.FromArgb(40, 32, 28)
        Me.cat2.Location = New System.Drawing.Point(12, 176)
        Me.cat2.Name = "cat2"
        Me.cat2.Size = New System.Drawing.Size(140, 64)
        Me.cat2.TabIndex = 2
        '
        'catAv2
        '
        Me.catAv2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.catAv2.ForeColor = System.Drawing.Color.White
        Me.catAv2.Location = New System.Drawing.Point(12, 10)
        Me.catAv2.Name = "catAv2"
        Me.catAv2.PlaceholderColor = System.Drawing.Color.FromArgb(58, 44, 36)
        Me.catAv2.RingColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.catAv2.RingColor2 = System.Drawing.Color.FromArgb(118, 59, 24)
        Me.catAv2.RingThickness = 2
        Me.catAv2.Size = New System.Drawing.Size(32, 32)
        Me.catAv2.TabIndex = 0
        Me.catAv2.Text = "W"
        '
        'catL2
        '
        Me.catL2.AutoSize = False
        Me.catL2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.catL2.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.catL2.Location = New System.Drawing.Point(52, 20)
        Me.catL2.Name = "catL2"
        Me.catL2.Size = New System.Drawing.Size(80, 22)
        Me.catL2.TabIndex = 1
        Me.catL2.Text = "Wraps"
        Me.catL2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cat3
        '
        Me.cat3.Controls.Add(Me.catAv3)
        Me.cat3.Controls.Add(Me.catL3)
        Me.cat3.BorderRadius = 16
        Me.cat3.BorderThickness = 0
        Me.cat3.FillColor = System.Drawing.Color.FromArgb(31, 25, 23)
        Me.cat3.HoverFillColor = System.Drawing.Color.FromArgb(40, 32, 28)
        Me.cat3.Location = New System.Drawing.Point(12, 254)
        Me.cat3.Name = "cat3"
        Me.cat3.Size = New System.Drawing.Size(140, 64)
        Me.cat3.TabIndex = 3
        '
        'catAv3
        '
        Me.catAv3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.catAv3.ForeColor = System.Drawing.Color.White
        Me.catAv3.Location = New System.Drawing.Point(12, 10)
        Me.catAv3.Name = "catAv3"
        Me.catAv3.PlaceholderColor = System.Drawing.Color.FromArgb(58, 44, 36)
        Me.catAv3.RingColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.catAv3.RingColor2 = System.Drawing.Color.FromArgb(118, 59, 24)
        Me.catAv3.RingThickness = 2
        Me.catAv3.Size = New System.Drawing.Size(32, 32)
        Me.catAv3.TabIndex = 0
        Me.catAv3.Text = "S"
        '
        'catL3
        '
        Me.catL3.AutoSize = False
        Me.catL3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.catL3.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.catL3.Location = New System.Drawing.Point(52, 20)
        Me.catL3.Name = "catL3"
        Me.catL3.Size = New System.Drawing.Size(80, 22)
        Me.catL3.TabIndex = 1
        Me.catL3.Text = "Sides"
        Me.catL3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cat4
        '
        Me.cat4.Controls.Add(Me.catAv4)
        Me.cat4.Controls.Add(Me.catL4)
        Me.cat4.BorderRadius = 16
        Me.cat4.BorderThickness = 0
        Me.cat4.FillColor = System.Drawing.Color.FromArgb(31, 25, 23)
        Me.cat4.HoverFillColor = System.Drawing.Color.FromArgb(40, 32, 28)
        Me.cat4.Location = New System.Drawing.Point(12, 332)
        Me.cat4.Name = "cat4"
        Me.cat4.Size = New System.Drawing.Size(140, 64)
        Me.cat4.TabIndex = 4
        '
        'catAv4
        '
        Me.catAv4.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.catAv4.ForeColor = System.Drawing.Color.White
        Me.catAv4.Location = New System.Drawing.Point(12, 10)
        Me.catAv4.Name = "catAv4"
        Me.catAv4.PlaceholderColor = System.Drawing.Color.FromArgb(58, 44, 36)
        Me.catAv4.RingColor = System.Drawing.Color.FromArgb(45, 170, 160)
        Me.catAv4.RingColor2 = System.Drawing.Color.FromArgb(22, 85, 80)
        Me.catAv4.RingThickness = 2
        Me.catAv4.Size = New System.Drawing.Size(32, 32)
        Me.catAv4.TabIndex = 0
        Me.catAv4.Text = "D"
        '
        'catL4
        '
        Me.catL4.AutoSize = False
        Me.catL4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.catL4.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.catL4.Location = New System.Drawing.Point(52, 20)
        Me.catL4.Name = "catL4"
        Me.catL4.Size = New System.Drawing.Size(80, 22)
        Me.catL4.TabIndex = 1
        Me.catL4.Text = "Drinks"
        Me.catL4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cat5
        '
        Me.cat5.Controls.Add(Me.catAv5)
        Me.cat5.Controls.Add(Me.catL5)
        Me.cat5.BorderRadius = 16
        Me.cat5.BorderThickness = 0
        Me.cat5.FillColor = System.Drawing.Color.FromArgb(31, 25, 23)
        Me.cat5.HoverFillColor = System.Drawing.Color.FromArgb(40, 32, 28)
        Me.cat5.Location = New System.Drawing.Point(12, 410)
        Me.cat5.Name = "cat5"
        Me.cat5.Size = New System.Drawing.Size(140, 64)
        Me.cat5.TabIndex = 5
        '
        'catAv5
        '
        Me.catAv5.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.catAv5.ForeColor = System.Drawing.Color.White
        Me.catAv5.Location = New System.Drawing.Point(12, 10)
        Me.catAv5.Name = "catAv5"
        Me.catAv5.PlaceholderColor = System.Drawing.Color.FromArgb(58, 44, 36)
        Me.catAv5.RingColor = System.Drawing.Color.FromArgb(216, 112, 160)
        Me.catAv5.RingColor2 = System.Drawing.Color.FromArgb(108, 56, 80)
        Me.catAv5.RingThickness = 2
        Me.catAv5.Size = New System.Drawing.Size(32, 32)
        Me.catAv5.TabIndex = 0
        Me.catAv5.Text = "D"
        '
        'catL5
        '
        Me.catL5.AutoSize = False
        Me.catL5.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.catL5.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.catL5.Location = New System.Drawing.Point(52, 20)
        Me.catL5.Name = "catL5"
        Me.catL5.Size = New System.Drawing.Size(80, 22)
        Me.catL5.TabIndex = 1
        Me.catL5.Text = "Desserts"
        Me.catL5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cat6
        '
        Me.cat6.Controls.Add(Me.catAv6)
        Me.cat6.Controls.Add(Me.catL6)
        Me.cat6.BorderRadius = 16
        Me.cat6.BorderThickness = 0
        Me.cat6.FillColor = System.Drawing.Color.FromArgb(31, 25, 23)
        Me.cat6.HoverFillColor = System.Drawing.Color.FromArgb(40, 32, 28)
        Me.cat6.Location = New System.Drawing.Point(12, 488)
        Me.cat6.Name = "cat6"
        Me.cat6.Size = New System.Drawing.Size(140, 64)
        Me.cat6.TabIndex = 6
        '
        'catAv6
        '
        Me.catAv6.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.catAv6.ForeColor = System.Drawing.Color.White
        Me.catAv6.Location = New System.Drawing.Point(12, 10)
        Me.catAv6.Name = "catAv6"
        Me.catAv6.PlaceholderColor = System.Drawing.Color.FromArgb(58, 44, 36)
        Me.catAv6.RingColor = System.Drawing.Color.FromArgb(250, 189, 70)
        Me.catAv6.RingColor2 = System.Drawing.Color.FromArgb(125, 94, 35)
        Me.catAv6.RingThickness = 2
        Me.catAv6.Size = New System.Drawing.Size(32, 32)
        Me.catAv6.TabIndex = 0
        Me.catAv6.Text = "C"
        '
        'catL6
        '
        Me.catL6.AutoSize = False
        Me.catL6.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.catL6.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.catL6.Location = New System.Drawing.Point(52, 20)
        Me.catL6.Name = "catL6"
        Me.catL6.Size = New System.Drawing.Size(80, 22)
        Me.catL6.TabIndex = 1
        Me.catL6.Text = "Combos"
        Me.catL6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cardMenu
        '
        Me.cardMenu.Controls.Add(Me.lblMenuT)
        Me.cardMenu.Controls.Add(Me.pMenuN)
        Me.cardMenu.Controls.Add(Me.sepMenu)
        Me.cardMenu.Controls.Add(Me.mi0)
        Me.cardMenu.Controls.Add(Me.mi1)
        Me.cardMenu.Controls.Add(Me.mi2)
        Me.cardMenu.Controls.Add(Me.mi3)
        Me.cardMenu.Controls.Add(Me.mi4)
        Me.cardMenu.Controls.Add(Me.mi5)
        Me.cardMenu.Controls.Add(Me.mi6)
        Me.cardMenu.Controls.Add(Me.mi7)
        Me.cardMenu.Controls.Add(Me.mi8)
        Me.cardMenu.BorderColor = System.Drawing.Color.FromArgb(56, 44, 38)
        Me.cardMenu.BorderRadius = 16
        Me.cardMenu.BorderThickness = 1
        Me.cardMenu.FillColor = System.Drawing.Color.FromArgb(31, 25, 23)
        Me.cardMenu.Location = New System.Drawing.Point(180, 16)
        Me.cardMenu.Name = "cardMenu"
        Me.cardMenu.Size = New System.Drawing.Size(836, 808)
        Me.cardMenu.TabIndex = 1
        '
        'lblMenuT
        '
        Me.lblMenuT.AutoSize = False
        Me.lblMenuT.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblMenuT.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.lblMenuT.Location = New System.Drawing.Point(22, 14)
        Me.lblMenuT.Name = "lblMenuT"
        Me.lblMenuT.Size = New System.Drawing.Size(260, 30)
        Me.lblMenuT.TabIndex = 0
        Me.lblMenuT.Text = "Sandwiches"
        Me.lblMenuT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pMenuN
        '
        Me.pMenuN.AutoSize = False
        Me.pMenuN.BackGradientColor = System.Drawing.Color.FromArgb(45, 37, 24)
        Me.pMenuN.BorderRadius = 13
        Me.pMenuN.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pMenuN.ForeColor = System.Drawing.Color.FromArgb(250, 189, 70)
        Me.pMenuN.Location = New System.Drawing.Point(260, 16)
        Me.pMenuN.Name = "pMenuN"
        Me.pMenuN.Size = New System.Drawing.Size(90, 26)
        Me.pMenuN.TabIndex = 1
        Me.pMenuN.Text = "12 items"
        Me.pMenuN.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'sepMenu
        '
        Me.sepMenu.LineColor = System.Drawing.Color.FromArgb(62, 68, 86)
        Me.sepMenu.Location = New System.Drawing.Point(20, 54)
        Me.sepMenu.Name = "sepMenu"
        Me.sepMenu.Size = New System.Drawing.Size(800, 10)
        Me.sepMenu.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepMenu.TabIndex = 2
        '
        'mi0
        '
        Me.mi0.Controls.Add(Me.miAv0)
        Me.mi0.Controls.Add(Me.miN0)
        Me.mi0.Controls.Add(Me.miD0)
        Me.mi0.Controls.Add(Me.miP0)
        Me.mi0.Controls.Add(Me.miAdd0)
        Me.mi0.BorderColor = System.Drawing.Color.FromArgb(56, 44, 38)
        Me.mi0.BorderRadius = 16
        Me.mi0.BorderThickness = 1
        Me.mi0.FillColor = System.Drawing.Color.FromArgb(38, 31, 28)
        Me.mi0.HoverFillColor = System.Drawing.Color.FromArgb(46, 38, 34)
        Me.mi0.Location = New System.Drawing.Point(20, 74)
        Me.mi0.Name = "mi0"
        Me.mi0.Size = New System.Drawing.Size(252, 138)
        Me.mi0.TabIndex = 3
        '
        'miAv0
        '
        Me.miAv0.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.miAv0.ForeColor = System.Drawing.Color.White
        Me.miAv0.Location = New System.Drawing.Point(14, 14)
        Me.miAv0.Name = "miAv0"
        Me.miAv0.PlaceholderColor = System.Drawing.Color.FromArgb(58, 44, 36)
        Me.miAv0.RingColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.miAv0.RingColor2 = System.Drawing.Color.FromArgb(250, 189, 70)
        Me.miAv0.RingThickness = 2
        Me.miAv0.Size = New System.Drawing.Size(46, 46)
        Me.miAv0.TabIndex = 0
        Me.miAv0.Text = "ST"
        '
        'miN0
        '
        Me.miN0.AutoSize = False
        Me.miN0.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.miN0.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.miN0.Location = New System.Drawing.Point(70, 14)
        Me.miN0.Name = "miN0"
        Me.miN0.Size = New System.Drawing.Size(170, 22)
        Me.miN0.TabIndex = 1
        Me.miN0.Text = "Smoked Turkey Club"
        Me.miN0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'miD0
        '
        Me.miD0.AutoSize = False
        Me.miD0.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.miD0.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.miD0.Location = New System.Drawing.Point(70, 38)
        Me.miD0.Name = "miD0"
        Me.miD0.Size = New System.Drawing.Size(170, 34)
        Me.miD0.TabIndex = 2
        Me.miD0.Text = "Turkey, bacon, avocado"
        Me.miD0.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.miD0.WordWrap = True
        '
        'miP0
        '
        Me.miP0.AutoSize = False
        Me.miP0.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.miP0.ForeColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.miP0.Location = New System.Drawing.Point(14, 96)
        Me.miP0.Name = "miP0"
        Me.miP0.Size = New System.Drawing.Size(90, 30)
        Me.miP0.TabIndex = 3
        Me.miP0.Text = "$8.50"
        Me.miP0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'miAdd0
        '
        Me.miAdd0.BorderRadius = 10
        Me.miAdd0.FillColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.miAdd0.FillColor2 = System.Drawing.Color.FromArgb(250, 189, 70)
        Me.miAdd0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.miAdd0.ForeColor = System.Drawing.Color.White
        Me.miAdd0.HoverColor = System.Drawing.Color.FromArgb(250, 150, 90)
        Me.miAdd0.HoverColor2 = System.Drawing.Color.FromArgb(252, 210, 110)
        Me.miAdd0.Location = New System.Drawing.Point(152, 98)
        Me.miAdd0.Name = "miAdd0"
        Me.miAdd0.PressedColor = System.Drawing.Color.FromArgb(190, 90, 30)
        Me.miAdd0.PressedColor2 = System.Drawing.Color.FromArgb(205, 150, 40)
        Me.miAdd0.Size = New System.Drawing.Size(86, 32)
        Me.miAdd0.TabIndex = 4
        Me.miAdd0.Text = "+ Add"
        '
        'mi1
        '
        Me.mi1.Controls.Add(Me.miAv1)
        Me.mi1.Controls.Add(Me.miN1)
        Me.mi1.Controls.Add(Me.miD1)
        Me.mi1.Controls.Add(Me.miP1)
        Me.mi1.Controls.Add(Me.miAdd1)
        Me.mi1.BorderColor = System.Drawing.Color.FromArgb(56, 44, 38)
        Me.mi1.BorderRadius = 16
        Me.mi1.BorderThickness = 1
        Me.mi1.FillColor = System.Drawing.Color.FromArgb(38, 31, 28)
        Me.mi1.HoverFillColor = System.Drawing.Color.FromArgb(46, 38, 34)
        Me.mi1.Location = New System.Drawing.Point(286, 74)
        Me.mi1.Name = "mi1"
        Me.mi1.Size = New System.Drawing.Size(252, 138)
        Me.mi1.TabIndex = 4
        '
        'miAv1
        '
        Me.miAv1.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.miAv1.ForeColor = System.Drawing.Color.White
        Me.miAv1.Location = New System.Drawing.Point(14, 14)
        Me.miAv1.Name = "miAv1"
        Me.miAv1.PlaceholderColor = System.Drawing.Color.FromArgb(58, 44, 36)
        Me.miAv1.RingColor = System.Drawing.Color.FromArgb(216, 112, 80)
        Me.miAv1.RingColor2 = System.Drawing.Color.FromArgb(238, 150, 90)
        Me.miAv1.RingThickness = 2
        Me.miAv1.Size = New System.Drawing.Size(46, 46)
        Me.miAv1.TabIndex = 0
        Me.miAv1.Text = "CR"
        '
        'miN1
        '
        Me.miN1.AutoSize = False
        Me.miN1.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.miN1.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.miN1.Location = New System.Drawing.Point(70, 14)
        Me.miN1.Name = "miN1"
        Me.miN1.Size = New System.Drawing.Size(170, 22)
        Me.miN1.TabIndex = 1
        Me.miN1.Text = "Classic Reuben"
        Me.miN1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'miD1
        '
        Me.miD1.AutoSize = False
        Me.miD1.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.miD1.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.miD1.Location = New System.Drawing.Point(70, 38)
        Me.miD1.Name = "miD1"
        Me.miD1.Size = New System.Drawing.Size(170, 34)
        Me.miD1.TabIndex = 2
        Me.miD1.Text = "Corned beef, kraut, swiss"
        Me.miD1.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.miD1.WordWrap = True
        '
        'miP1
        '
        Me.miP1.AutoSize = False
        Me.miP1.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.miP1.ForeColor = System.Drawing.Color.FromArgb(216, 112, 80)
        Me.miP1.Location = New System.Drawing.Point(14, 96)
        Me.miP1.Name = "miP1"
        Me.miP1.Size = New System.Drawing.Size(90, 30)
        Me.miP1.TabIndex = 3
        Me.miP1.Text = "$9.25"
        Me.miP1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'miAdd1
        '
        Me.miAdd1.BorderRadius = 10
        Me.miAdd1.FillColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.miAdd1.FillColor2 = System.Drawing.Color.FromArgb(250, 189, 70)
        Me.miAdd1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.miAdd1.ForeColor = System.Drawing.Color.White
        Me.miAdd1.HoverColor = System.Drawing.Color.FromArgb(250, 150, 90)
        Me.miAdd1.HoverColor2 = System.Drawing.Color.FromArgb(252, 210, 110)
        Me.miAdd1.Location = New System.Drawing.Point(152, 98)
        Me.miAdd1.Name = "miAdd1"
        Me.miAdd1.PressedColor = System.Drawing.Color.FromArgb(190, 90, 30)
        Me.miAdd1.PressedColor2 = System.Drawing.Color.FromArgb(205, 150, 40)
        Me.miAdd1.Size = New System.Drawing.Size(86, 32)
        Me.miAdd1.TabIndex = 4
        Me.miAdd1.Text = "+ Add"
        '
        'mi2
        '
        Me.mi2.Controls.Add(Me.miAv2)
        Me.mi2.Controls.Add(Me.miN2)
        Me.mi2.Controls.Add(Me.miD2)
        Me.mi2.Controls.Add(Me.miP2)
        Me.mi2.Controls.Add(Me.miAdd2)
        Me.mi2.BorderColor = System.Drawing.Color.FromArgb(56, 44, 38)
        Me.mi2.BorderRadius = 16
        Me.mi2.BorderThickness = 1
        Me.mi2.FillColor = System.Drawing.Color.FromArgb(38, 31, 28)
        Me.mi2.HoverFillColor = System.Drawing.Color.FromArgb(46, 38, 34)
        Me.mi2.Location = New System.Drawing.Point(552, 74)
        Me.mi2.Name = "mi2"
        Me.mi2.Size = New System.Drawing.Size(252, 138)
        Me.mi2.TabIndex = 5
        '
        'miAv2
        '
        Me.miAv2.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.miAv2.ForeColor = System.Drawing.Color.White
        Me.miAv2.Location = New System.Drawing.Point(14, 14)
        Me.miAv2.Name = "miAv2"
        Me.miAv2.PlaceholderColor = System.Drawing.Color.FromArgb(58, 44, 36)
        Me.miAv2.RingColor = System.Drawing.Color.FromArgb(45, 170, 160)
        Me.miAv2.RingColor2 = System.Drawing.Color.FromArgb(80, 200, 180)
        Me.miAv2.RingThickness = 2
        Me.miAv2.Size = New System.Drawing.Size(46, 46)
        Me.miAv2.TabIndex = 0
        Me.miAv2.Text = "CP"
        '
        'miN2
        '
        Me.miN2.AutoSize = False
        Me.miN2.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.miN2.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.miN2.Location = New System.Drawing.Point(70, 14)
        Me.miN2.Name = "miN2"
        Me.miN2.Size = New System.Drawing.Size(170, 22)
        Me.miN2.TabIndex = 1
        Me.miN2.Text = "Caprese Panini"
        Me.miN2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'miD2
        '
        Me.miD2.AutoSize = False
        Me.miD2.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.miD2.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.miD2.Location = New System.Drawing.Point(70, 38)
        Me.miD2.Name = "miD2"
        Me.miD2.Size = New System.Drawing.Size(170, 34)
        Me.miD2.TabIndex = 2
        Me.miD2.Text = "Mozzarella, tomato, basil"
        Me.miD2.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.miD2.WordWrap = True
        '
        'miP2
        '
        Me.miP2.AutoSize = False
        Me.miP2.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.miP2.ForeColor = System.Drawing.Color.FromArgb(45, 170, 160)
        Me.miP2.Location = New System.Drawing.Point(14, 96)
        Me.miP2.Name = "miP2"
        Me.miP2.Size = New System.Drawing.Size(90, 30)
        Me.miP2.TabIndex = 3
        Me.miP2.Text = "$7.75"
        Me.miP2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'miAdd2
        '
        Me.miAdd2.BorderRadius = 10
        Me.miAdd2.FillColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.miAdd2.FillColor2 = System.Drawing.Color.FromArgb(250, 189, 70)
        Me.miAdd2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.miAdd2.ForeColor = System.Drawing.Color.White
        Me.miAdd2.HoverColor = System.Drawing.Color.FromArgb(250, 150, 90)
        Me.miAdd2.HoverColor2 = System.Drawing.Color.FromArgb(252, 210, 110)
        Me.miAdd2.Location = New System.Drawing.Point(152, 98)
        Me.miAdd2.Name = "miAdd2"
        Me.miAdd2.PressedColor = System.Drawing.Color.FromArgb(190, 90, 30)
        Me.miAdd2.PressedColor2 = System.Drawing.Color.FromArgb(205, 150, 40)
        Me.miAdd2.Size = New System.Drawing.Size(86, 32)
        Me.miAdd2.TabIndex = 4
        Me.miAdd2.Text = "+ Add"
        '
        'mi3
        '
        Me.mi3.Controls.Add(Me.miAv3)
        Me.mi3.Controls.Add(Me.miN3)
        Me.mi3.Controls.Add(Me.miD3)
        Me.mi3.Controls.Add(Me.miP3)
        Me.mi3.Controls.Add(Me.miAdd3)
        Me.mi3.BorderColor = System.Drawing.Color.FromArgb(56, 44, 38)
        Me.mi3.BorderRadius = 16
        Me.mi3.BorderThickness = 1
        Me.mi3.FillColor = System.Drawing.Color.FromArgb(38, 31, 28)
        Me.mi3.HoverFillColor = System.Drawing.Color.FromArgb(46, 38, 34)
        Me.mi3.Location = New System.Drawing.Point(20, 224)
        Me.mi3.Name = "mi3"
        Me.mi3.Size = New System.Drawing.Size(252, 138)
        Me.mi3.TabIndex = 6
        '
        'miAv3
        '
        Me.miAv3.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.miAv3.ForeColor = System.Drawing.Color.White
        Me.miAv3.Location = New System.Drawing.Point(14, 14)
        Me.miAv3.Name = "miAv3"
        Me.miAv3.PlaceholderColor = System.Drawing.Color.FromArgb(58, 44, 36)
        Me.miAv3.RingColor = System.Drawing.Color.FromArgb(230, 90, 70)
        Me.miAv3.RingColor2 = System.Drawing.Color.FromArgb(240, 130, 90)
        Me.miAv3.RingThickness = 2
        Me.miAv3.Size = New System.Drawing.Size(46, 46)
        Me.miAv3.TabIndex = 0
        Me.miAv3.Text = "BC"
        '
        'miN3
        '
        Me.miN3.AutoSize = False
        Me.miN3.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.miN3.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.miN3.Location = New System.Drawing.Point(70, 14)
        Me.miN3.Name = "miN3"
        Me.miN3.Size = New System.Drawing.Size(170, 22)
        Me.miN3.TabIndex = 1
        Me.miN3.Text = "Buffalo Chicken"
        Me.miN3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'miD3
        '
        Me.miD3.AutoSize = False
        Me.miD3.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.miD3.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.miD3.Location = New System.Drawing.Point(70, 38)
        Me.miD3.Name = "miD3"
        Me.miD3.Size = New System.Drawing.Size(170, 34)
        Me.miD3.TabIndex = 2
        Me.miD3.Text = "Crispy chicken, buffalo sauce"
        Me.miD3.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.miD3.WordWrap = True
        '
        'miP3
        '
        Me.miP3.AutoSize = False
        Me.miP3.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.miP3.ForeColor = System.Drawing.Color.FromArgb(230, 90, 70)
        Me.miP3.Location = New System.Drawing.Point(14, 96)
        Me.miP3.Name = "miP3"
        Me.miP3.Size = New System.Drawing.Size(90, 30)
        Me.miP3.TabIndex = 3
        Me.miP3.Text = "$8.95"
        Me.miP3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'miAdd3
        '
        Me.miAdd3.BorderRadius = 10
        Me.miAdd3.FillColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.miAdd3.FillColor2 = System.Drawing.Color.FromArgb(250, 189, 70)
        Me.miAdd3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.miAdd3.ForeColor = System.Drawing.Color.White
        Me.miAdd3.HoverColor = System.Drawing.Color.FromArgb(250, 150, 90)
        Me.miAdd3.HoverColor2 = System.Drawing.Color.FromArgb(252, 210, 110)
        Me.miAdd3.Location = New System.Drawing.Point(152, 98)
        Me.miAdd3.Name = "miAdd3"
        Me.miAdd3.PressedColor = System.Drawing.Color.FromArgb(190, 90, 30)
        Me.miAdd3.PressedColor2 = System.Drawing.Color.FromArgb(205, 150, 40)
        Me.miAdd3.Size = New System.Drawing.Size(86, 32)
        Me.miAdd3.TabIndex = 4
        Me.miAdd3.Text = "+ Add"
        '
        'mi4
        '
        Me.mi4.Controls.Add(Me.miAv4)
        Me.mi4.Controls.Add(Me.miN4)
        Me.mi4.Controls.Add(Me.miD4)
        Me.mi4.Controls.Add(Me.miP4)
        Me.mi4.Controls.Add(Me.miAdd4)
        Me.mi4.BorderColor = System.Drawing.Color.FromArgb(56, 44, 38)
        Me.mi4.BorderRadius = 16
        Me.mi4.BorderThickness = 1
        Me.mi4.FillColor = System.Drawing.Color.FromArgb(38, 31, 28)
        Me.mi4.HoverFillColor = System.Drawing.Color.FromArgb(46, 38, 34)
        Me.mi4.Location = New System.Drawing.Point(286, 224)
        Me.mi4.Name = "mi4"
        Me.mi4.Size = New System.Drawing.Size(252, 138)
        Me.mi4.TabIndex = 7
        '
        'miAv4
        '
        Me.miAv4.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.miAv4.ForeColor = System.Drawing.Color.White
        Me.miAv4.Location = New System.Drawing.Point(14, 14)
        Me.miAv4.Name = "miAv4"
        Me.miAv4.PlaceholderColor = System.Drawing.Color.FromArgb(58, 44, 36)
        Me.miAv4.RingColor = System.Drawing.Color.FromArgb(120, 180, 90)
        Me.miAv4.RingColor2 = System.Drawing.Color.FromArgb(170, 210, 100)
        Me.miAv4.RingThickness = 2
        Me.miAv4.Size = New System.Drawing.Size(46, 46)
        Me.miAv4.TabIndex = 0
        Me.miAv4.Text = "VD"
        '
        'miN4
        '
        Me.miN4.AutoSize = False
        Me.miN4.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.miN4.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.miN4.Location = New System.Drawing.Point(70, 14)
        Me.miN4.Name = "miN4"
        Me.miN4.Size = New System.Drawing.Size(170, 22)
        Me.miN4.TabIndex = 1
        Me.miN4.Text = "Veggie Delight"
        Me.miN4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'miD4
        '
        Me.miD4.AutoSize = False
        Me.miD4.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.miD4.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.miD4.Location = New System.Drawing.Point(70, 38)
        Me.miD4.Name = "miD4"
        Me.miD4.Size = New System.Drawing.Size(170, 34)
        Me.miD4.TabIndex = 2
        Me.miD4.Text = "Hummus, roasted veg"
        Me.miD4.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.miD4.WordWrap = True
        '
        'miP4
        '
        Me.miP4.AutoSize = False
        Me.miP4.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.miP4.ForeColor = System.Drawing.Color.FromArgb(120, 180, 90)
        Me.miP4.Location = New System.Drawing.Point(14, 96)
        Me.miP4.Name = "miP4"
        Me.miP4.Size = New System.Drawing.Size(90, 30)
        Me.miP4.TabIndex = 3
        Me.miP4.Text = "$7.25"
        Me.miP4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'miAdd4
        '
        Me.miAdd4.BorderRadius = 10
        Me.miAdd4.FillColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.miAdd4.FillColor2 = System.Drawing.Color.FromArgb(250, 189, 70)
        Me.miAdd4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.miAdd4.ForeColor = System.Drawing.Color.White
        Me.miAdd4.HoverColor = System.Drawing.Color.FromArgb(250, 150, 90)
        Me.miAdd4.HoverColor2 = System.Drawing.Color.FromArgb(252, 210, 110)
        Me.miAdd4.Location = New System.Drawing.Point(152, 98)
        Me.miAdd4.Name = "miAdd4"
        Me.miAdd4.PressedColor = System.Drawing.Color.FromArgb(190, 90, 30)
        Me.miAdd4.PressedColor2 = System.Drawing.Color.FromArgb(205, 150, 40)
        Me.miAdd4.Size = New System.Drawing.Size(86, 32)
        Me.miAdd4.TabIndex = 4
        Me.miAdd4.Text = "+ Add"
        '
        'mi5
        '
        Me.mi5.Controls.Add(Me.miAv5)
        Me.mi5.Controls.Add(Me.miN5)
        Me.mi5.Controls.Add(Me.miD5)
        Me.mi5.Controls.Add(Me.miP5)
        Me.mi5.Controls.Add(Me.miAdd5)
        Me.mi5.BorderColor = System.Drawing.Color.FromArgb(56, 44, 38)
        Me.mi5.BorderRadius = 16
        Me.mi5.BorderThickness = 1
        Me.mi5.FillColor = System.Drawing.Color.FromArgb(38, 31, 28)
        Me.mi5.HoverFillColor = System.Drawing.Color.FromArgb(46, 38, 34)
        Me.mi5.Location = New System.Drawing.Point(552, 224)
        Me.mi5.Name = "mi5"
        Me.mi5.Size = New System.Drawing.Size(252, 138)
        Me.mi5.TabIndex = 8
        '
        'miAv5
        '
        Me.miAv5.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.miAv5.ForeColor = System.Drawing.Color.White
        Me.miAv5.Location = New System.Drawing.Point(14, 14)
        Me.miAv5.Name = "miAv5"
        Me.miAv5.PlaceholderColor = System.Drawing.Color.FromArgb(58, 44, 36)
        Me.miAv5.RingColor = System.Drawing.Color.FromArgb(190, 100, 60)
        Me.miAv5.RingColor2 = System.Drawing.Color.FromArgb(230, 150, 90)
        Me.miAv5.RingThickness = 2
        Me.miAv5.Size = New System.Drawing.Size(46, 46)
        Me.miAv5.TabIndex = 0
        Me.miAv5.Text = "PC"
        '
        'miN5
        '
        Me.miN5.AutoSize = False
        Me.miN5.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.miN5.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.miN5.Location = New System.Drawing.Point(70, 14)
        Me.miN5.Name = "miN5"
        Me.miN5.Size = New System.Drawing.Size(170, 22)
        Me.miN5.TabIndex = 1
        Me.miN5.Text = "Philly Cheesesteak"
        Me.miN5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'miD5
        '
        Me.miD5.AutoSize = False
        Me.miD5.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.miD5.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.miD5.Location = New System.Drawing.Point(70, 38)
        Me.miD5.Name = "miD5"
        Me.miD5.Size = New System.Drawing.Size(170, 34)
        Me.miD5.TabIndex = 2
        Me.miD5.Text = "Steak, peppers, provolone"
        Me.miD5.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.miD5.WordWrap = True
        '
        'miP5
        '
        Me.miP5.AutoSize = False
        Me.miP5.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.miP5.ForeColor = System.Drawing.Color.FromArgb(190, 100, 60)
        Me.miP5.Location = New System.Drawing.Point(14, 96)
        Me.miP5.Name = "miP5"
        Me.miP5.Size = New System.Drawing.Size(90, 30)
        Me.miP5.TabIndex = 3
        Me.miP5.Text = "$9.75"
        Me.miP5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'miAdd5
        '
        Me.miAdd5.BorderRadius = 10
        Me.miAdd5.FillColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.miAdd5.FillColor2 = System.Drawing.Color.FromArgb(250, 189, 70)
        Me.miAdd5.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.miAdd5.ForeColor = System.Drawing.Color.White
        Me.miAdd5.HoverColor = System.Drawing.Color.FromArgb(250, 150, 90)
        Me.miAdd5.HoverColor2 = System.Drawing.Color.FromArgb(252, 210, 110)
        Me.miAdd5.Location = New System.Drawing.Point(152, 98)
        Me.miAdd5.Name = "miAdd5"
        Me.miAdd5.PressedColor = System.Drawing.Color.FromArgb(190, 90, 30)
        Me.miAdd5.PressedColor2 = System.Drawing.Color.FromArgb(205, 150, 40)
        Me.miAdd5.Size = New System.Drawing.Size(86, 32)
        Me.miAdd5.TabIndex = 4
        Me.miAdd5.Text = "+ Add"
        '
        'mi6
        '
        Me.mi6.Controls.Add(Me.miAv6)
        Me.mi6.Controls.Add(Me.miN6)
        Me.mi6.Controls.Add(Me.miD6)
        Me.mi6.Controls.Add(Me.miP6)
        Me.mi6.Controls.Add(Me.miAdd6)
        Me.mi6.BorderColor = System.Drawing.Color.FromArgb(56, 44, 38)
        Me.mi6.BorderRadius = 16
        Me.mi6.BorderThickness = 1
        Me.mi6.FillColor = System.Drawing.Color.FromArgb(38, 31, 28)
        Me.mi6.HoverFillColor = System.Drawing.Color.FromArgb(46, 38, 34)
        Me.mi6.Location = New System.Drawing.Point(20, 374)
        Me.mi6.Name = "mi6"
        Me.mi6.Size = New System.Drawing.Size(252, 138)
        Me.mi6.TabIndex = 9
        '
        'miAv6
        '
        Me.miAv6.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.miAv6.ForeColor = System.Drawing.Color.White
        Me.miAv6.Location = New System.Drawing.Point(14, 14)
        Me.miAv6.Name = "miAv6"
        Me.miAv6.PlaceholderColor = System.Drawing.Color.FromArgb(58, 44, 36)
        Me.miAv6.RingColor = System.Drawing.Color.FromArgb(170, 110, 70)
        Me.miAv6.RingColor2 = System.Drawing.Color.FromArgb(216, 150, 90)
        Me.miAv6.RingThickness = 2
        Me.miAv6.Size = New System.Drawing.Size(46, 46)
        Me.miAv6.TabIndex = 0
        Me.miAv6.Text = "PR"
        '
        'miN6
        '
        Me.miN6.AutoSize = False
        Me.miN6.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.miN6.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.miN6.Location = New System.Drawing.Point(70, 14)
        Me.miN6.Name = "miN6"
        Me.miN6.Size = New System.Drawing.Size(170, 22)
        Me.miN6.TabIndex = 1
        Me.miN6.Text = "Pastrami Rye"
        Me.miN6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'miD6
        '
        Me.miD6.AutoSize = False
        Me.miD6.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.miD6.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.miD6.Location = New System.Drawing.Point(70, 38)
        Me.miD6.Name = "miD6"
        Me.miD6.Size = New System.Drawing.Size(170, 34)
        Me.miD6.TabIndex = 2
        Me.miD6.Text = "Pastrami, mustard, pickles"
        Me.miD6.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.miD6.WordWrap = True
        '
        'miP6
        '
        Me.miP6.AutoSize = False
        Me.miP6.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.miP6.ForeColor = System.Drawing.Color.FromArgb(170, 110, 70)
        Me.miP6.Location = New System.Drawing.Point(14, 96)
        Me.miP6.Name = "miP6"
        Me.miP6.Size = New System.Drawing.Size(90, 30)
        Me.miP6.TabIndex = 3
        Me.miP6.Text = "$8.75"
        Me.miP6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'miAdd6
        '
        Me.miAdd6.BorderRadius = 10
        Me.miAdd6.FillColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.miAdd6.FillColor2 = System.Drawing.Color.FromArgb(250, 189, 70)
        Me.miAdd6.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.miAdd6.ForeColor = System.Drawing.Color.White
        Me.miAdd6.HoverColor = System.Drawing.Color.FromArgb(250, 150, 90)
        Me.miAdd6.HoverColor2 = System.Drawing.Color.FromArgb(252, 210, 110)
        Me.miAdd6.Location = New System.Drawing.Point(152, 98)
        Me.miAdd6.Name = "miAdd6"
        Me.miAdd6.PressedColor = System.Drawing.Color.FromArgb(190, 90, 30)
        Me.miAdd6.PressedColor2 = System.Drawing.Color.FromArgb(205, 150, 40)
        Me.miAdd6.Size = New System.Drawing.Size(86, 32)
        Me.miAdd6.TabIndex = 4
        Me.miAdd6.Text = "+ Add"
        '
        'mi7
        '
        Me.mi7.Controls.Add(Me.miAv7)
        Me.mi7.Controls.Add(Me.miN7)
        Me.mi7.Controls.Add(Me.miD7)
        Me.mi7.Controls.Add(Me.miP7)
        Me.mi7.Controls.Add(Me.miAdd7)
        Me.mi7.BorderColor = System.Drawing.Color.FromArgb(56, 44, 38)
        Me.mi7.BorderRadius = 16
        Me.mi7.BorderThickness = 1
        Me.mi7.FillColor = System.Drawing.Color.FromArgb(38, 31, 28)
        Me.mi7.HoverFillColor = System.Drawing.Color.FromArgb(46, 38, 34)
        Me.mi7.Location = New System.Drawing.Point(286, 374)
        Me.mi7.Name = "mi7"
        Me.mi7.Size = New System.Drawing.Size(252, 138)
        Me.mi7.TabIndex = 10
        '
        'miAv7
        '
        Me.miAv7.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.miAv7.ForeColor = System.Drawing.Color.White
        Me.miAv7.Location = New System.Drawing.Point(14, 14)
        Me.miAv7.Name = "miAv7"
        Me.miAv7.PlaceholderColor = System.Drawing.Color.FromArgb(58, 44, 36)
        Me.miAv7.RingColor = System.Drawing.Color.FromArgb(250, 189, 70)
        Me.miAv7.RingColor2 = System.Drawing.Color.FromArgb(252, 210, 130)
        Me.miAv7.RingThickness = 2
        Me.miAv7.Size = New System.Drawing.Size(46, 46)
        Me.miAv7.TabIndex = 0
        Me.miAv7.Text = "BD"
        '
        'miN7
        '
        Me.miN7.AutoSize = False
        Me.miN7.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.miN7.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.miN7.Location = New System.Drawing.Point(70, 14)
        Me.miN7.Name = "miN7"
        Me.miN7.Size = New System.Drawing.Size(170, 22)
        Me.miN7.TabIndex = 1
        Me.miN7.Text = "BLT Deluxe"
        Me.miN7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'miD7
        '
        Me.miD7.AutoSize = False
        Me.miD7.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.miD7.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.miD7.Location = New System.Drawing.Point(70, 38)
        Me.miD7.Name = "miD7"
        Me.miD7.Size = New System.Drawing.Size(170, 34)
        Me.miD7.TabIndex = 2
        Me.miD7.Text = "Bacon, lettuce, tomato"
        Me.miD7.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.miD7.WordWrap = True
        '
        'miP7
        '
        Me.miP7.AutoSize = False
        Me.miP7.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.miP7.ForeColor = System.Drawing.Color.FromArgb(250, 189, 70)
        Me.miP7.Location = New System.Drawing.Point(14, 96)
        Me.miP7.Name = "miP7"
        Me.miP7.Size = New System.Drawing.Size(90, 30)
        Me.miP7.TabIndex = 3
        Me.miP7.Text = "$6.95"
        Me.miP7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'miAdd7
        '
        Me.miAdd7.BorderRadius = 10
        Me.miAdd7.FillColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.miAdd7.FillColor2 = System.Drawing.Color.FromArgb(250, 189, 70)
        Me.miAdd7.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.miAdd7.ForeColor = System.Drawing.Color.White
        Me.miAdd7.HoverColor = System.Drawing.Color.FromArgb(250, 150, 90)
        Me.miAdd7.HoverColor2 = System.Drawing.Color.FromArgb(252, 210, 110)
        Me.miAdd7.Location = New System.Drawing.Point(152, 98)
        Me.miAdd7.Name = "miAdd7"
        Me.miAdd7.PressedColor = System.Drawing.Color.FromArgb(190, 90, 30)
        Me.miAdd7.PressedColor2 = System.Drawing.Color.FromArgb(205, 150, 40)
        Me.miAdd7.Size = New System.Drawing.Size(86, 32)
        Me.miAdd7.TabIndex = 4
        Me.miAdd7.Text = "+ Add"
        '
        'mi8
        '
        Me.mi8.Controls.Add(Me.miAv8)
        Me.mi8.Controls.Add(Me.miN8)
        Me.mi8.Controls.Add(Me.miD8)
        Me.mi8.Controls.Add(Me.miP8)
        Me.mi8.Controls.Add(Me.miAdd8)
        Me.mi8.BorderColor = System.Drawing.Color.FromArgb(56, 44, 38)
        Me.mi8.BorderRadius = 16
        Me.mi8.BorderThickness = 1
        Me.mi8.FillColor = System.Drawing.Color.FromArgb(38, 31, 28)
        Me.mi8.HoverFillColor = System.Drawing.Color.FromArgb(46, 38, 34)
        Me.mi8.Location = New System.Drawing.Point(552, 374)
        Me.mi8.Name = "mi8"
        Me.mi8.Size = New System.Drawing.Size(252, 138)
        Me.mi8.TabIndex = 11
        '
        'miAv8
        '
        Me.miAv8.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.miAv8.ForeColor = System.Drawing.Color.White
        Me.miAv8.Location = New System.Drawing.Point(14, 14)
        Me.miAv8.Name = "miAv8"
        Me.miAv8.PlaceholderColor = System.Drawing.Color.FromArgb(58, 44, 36)
        Me.miAv8.RingColor = System.Drawing.Color.FromArgb(200, 70, 60)
        Me.miAv8.RingColor2 = System.Drawing.Color.FromArgb(240, 120, 100)
        Me.miAv8.RingThickness = 2
        Me.miAv8.Size = New System.Drawing.Size(46, 46)
        Me.miAv8.TabIndex = 0
        Me.miAv8.Text = "MM"
        '
        'miN8
        '
        Me.miN8.AutoSize = False
        Me.miN8.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.miN8.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.miN8.Location = New System.Drawing.Point(70, 14)
        Me.miN8.Name = "miN8"
        Me.miN8.Size = New System.Drawing.Size(170, 22)
        Me.miN8.TabIndex = 1
        Me.miN8.Text = "Meatball Marinara"
        Me.miN8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'miD8
        '
        Me.miD8.AutoSize = False
        Me.miD8.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.miD8.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.miD8.Location = New System.Drawing.Point(70, 38)
        Me.miD8.Name = "miD8"
        Me.miD8.Size = New System.Drawing.Size(170, 34)
        Me.miD8.TabIndex = 2
        Me.miD8.Text = "Meatballs, marinara, parmesan"
        Me.miD8.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.miD8.WordWrap = True
        '
        'miP8
        '
        Me.miP8.AutoSize = False
        Me.miP8.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.miP8.ForeColor = System.Drawing.Color.FromArgb(200, 70, 60)
        Me.miP8.Location = New System.Drawing.Point(14, 96)
        Me.miP8.Name = "miP8"
        Me.miP8.Size = New System.Drawing.Size(90, 30)
        Me.miP8.TabIndex = 3
        Me.miP8.Text = "$8.25"
        Me.miP8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'miAdd8
        '
        Me.miAdd8.BorderRadius = 10
        Me.miAdd8.FillColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.miAdd8.FillColor2 = System.Drawing.Color.FromArgb(250, 189, 70)
        Me.miAdd8.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.miAdd8.ForeColor = System.Drawing.Color.White
        Me.miAdd8.HoverColor = System.Drawing.Color.FromArgb(250, 150, 90)
        Me.miAdd8.HoverColor2 = System.Drawing.Color.FromArgb(252, 210, 110)
        Me.miAdd8.Location = New System.Drawing.Point(152, 98)
        Me.miAdd8.Name = "miAdd8"
        Me.miAdd8.PressedColor = System.Drawing.Color.FromArgb(190, 90, 30)
        Me.miAdd8.PressedColor2 = System.Drawing.Color.FromArgb(205, 150, 40)
        Me.miAdd8.Size = New System.Drawing.Size(86, 32)
        Me.miAdd8.TabIndex = 4
        Me.miAdd8.Text = "+ Add"
        '
        'cardTicket
        '
        Me.cardTicket.Controls.Add(Me.lblTickT)
        Me.cardTicket.Controls.Add(Me.pTickOpen)
        Me.cardTicket.Controls.Add(Me.sepTick)
        Me.cardTicket.Controls.Add(Me.ol0)
        Me.cardTicket.Controls.Add(Me.ol1)
        Me.cardTicket.Controls.Add(Me.ol2)
        Me.cardTicket.Controls.Add(Me.ol3)
        Me.cardTicket.Controls.Add(Me.ol4)
        Me.cardTicket.Controls.Add(Me.sepTick2)
        Me.cardTicket.Controls.Add(Me.sk0)
        Me.cardTicket.Controls.Add(Me.sv0)
        Me.cardTicket.Controls.Add(Me.sk1)
        Me.cardTicket.Controls.Add(Me.sv1)
        Me.cardTicket.Controls.Add(Me.sk2)
        Me.cardTicket.Controls.Add(Me.sv2)
        Me.cardTicket.Controls.Add(Me.lblTotalK)
        Me.cardTicket.Controls.Add(Me.lblTotalV)
        Me.cardTicket.Controls.Add(Me.pay0)
        Me.cardTicket.Controls.Add(Me.pay1)
        Me.cardTicket.Controls.Add(Me.pay2)
        Me.cardTicket.Controls.Add(Me.btnCharge)
        Me.cardTicket.BorderColor = System.Drawing.Color.FromArgb(56, 44, 38)
        Me.cardTicket.BorderRadius = 16
        Me.cardTicket.BorderThickness = 1
        Me.cardTicket.FillColor = System.Drawing.Color.FromArgb(31, 25, 23)
        Me.cardTicket.Location = New System.Drawing.Point(1032, 16)
        Me.cardTicket.Name = "cardTicket"
        Me.cardTicket.Size = New System.Drawing.Size(452, 808)
        Me.cardTicket.TabIndex = 2
        '
        'lblTickT
        '
        Me.lblTickT.AutoSize = False
        Me.lblTickT.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.lblTickT.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.lblTickT.Location = New System.Drawing.Point(20, 14)
        Me.lblTickT.Name = "lblTickT"
        Me.lblTickT.Size = New System.Drawing.Size(180, 28)
        Me.lblTickT.TabIndex = 0
        Me.lblTickT.Text = "Order  #0241"
        Me.lblTickT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pTickOpen
        '
        Me.pTickOpen.AutoSize = False
        Me.pTickOpen.BackGradientColor = System.Drawing.Color.FromArgb(45, 37, 24)
        Me.pTickOpen.BorderRadius = 12
        Me.pTickOpen.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pTickOpen.ForeColor = System.Drawing.Color.FromArgb(250, 189, 70)
        Me.pTickOpen.Location = New System.Drawing.Point(300, 16)
        Me.pTickOpen.Name = "pTickOpen"
        Me.pTickOpen.Size = New System.Drawing.Size(120, 24)
        Me.pTickOpen.TabIndex = 1
        Me.pTickOpen.Text = "Table 7  -  Open"
        Me.pTickOpen.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'sepTick
        '
        Me.sepTick.LineColor = System.Drawing.Color.FromArgb(62, 68, 86)
        Me.sepTick.Location = New System.Drawing.Point(18, 52)
        Me.sepTick.Name = "sepTick"
        Me.sepTick.Size = New System.Drawing.Size(416, 10)
        Me.sepTick.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepTick.TabIndex = 2
        '
        'ol0
        '
        Me.ol0.Controls.Add(Me.olAv0)
        Me.ol0.Controls.Add(Me.olN0)
        Me.ol0.Controls.Add(Me.olP0)
        Me.ol0.Controls.Add(Me.olQ0)
        Me.ol0.BorderRadius = 12
        Me.ol0.BorderThickness = 0
        Me.ol0.FillColor = System.Drawing.Color.FromArgb(31, 25, 23)
        Me.ol0.Location = New System.Drawing.Point(14, 66)
        Me.ol0.Name = "ol0"
        Me.ol0.Size = New System.Drawing.Size(424, 58)
        Me.ol0.TabIndex = 3
        '
        'olAv0
        '
        Me.olAv0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.olAv0.ForeColor = System.Drawing.Color.White
        Me.olAv0.Location = New System.Drawing.Point(8, 8)
        Me.olAv0.Name = "olAv0"
        Me.olAv0.PlaceholderColor = System.Drawing.Color.FromArgb(58, 44, 36)
        Me.olAv0.RingColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.olAv0.RingColor2 = System.Drawing.Color.FromArgb(118, 59, 24)
        Me.olAv0.RingThickness = 2
        Me.olAv0.Size = New System.Drawing.Size(40, 40)
        Me.olAv0.TabIndex = 0
        Me.olAv0.Text = "S"
        '
        'olN0
        '
        Me.olN0.AutoSize = False
        Me.olN0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.olN0.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.olN0.Location = New System.Drawing.Point(56, 6)
        Me.olN0.Name = "olN0"
        Me.olN0.Size = New System.Drawing.Size(220, 22)
        Me.olN0.TabIndex = 1
        Me.olN0.Text = "Smoked Turkey Club"
        Me.olN0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'olP0
        '
        Me.olP0.AutoSize = False
        Me.olP0.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.olP0.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.olP0.Location = New System.Drawing.Point(56, 28)
        Me.olP0.Name = "olP0"
        Me.olP0.Size = New System.Drawing.Size(220, 20)
        Me.olP0.TabIndex = 2
        Me.olP0.Text = "$8.50 each"
        Me.olP0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'olQ0
        '
        Me.olQ0.BorderColor = System.Drawing.Color.FromArgb(56, 44, 38)
        Me.olQ0.ButtonColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.olQ0.ButtonIconColor = System.Drawing.Color.White
        Me.olQ0.ButtonLayout = monstermcGuiDll.MNumButtonLayout.Split
        Me.olQ0.ButtonShape = monstermcGuiDll.MNumButtonShape.Rounded
        Me.olQ0.ButtonStyle = monstermcGuiDll.MNumButtonStyle.PlusMinus
        Me.olQ0.CornerRadius = 10
        Me.olQ0.FillColor = System.Drawing.Color.FromArgb(38, 31, 28)
        Me.olQ0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.olQ0.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.olQ0.Increment = 1D
        Me.olQ0.Location = New System.Drawing.Point(282, 12)
        Me.olQ0.Maximum = 20D
        Me.olQ0.Minimum = 1D
        Me.olQ0.Name = "olQ0"
        Me.olQ0.Size = New System.Drawing.Size(96, 34)
        Me.olQ0.TabIndex = 3
        Me.olQ0.Value = 1D
        '
        'ol1
        '
        Me.ol1.Controls.Add(Me.olAv1)
        Me.ol1.Controls.Add(Me.olN1)
        Me.ol1.Controls.Add(Me.olP1)
        Me.ol1.Controls.Add(Me.olQ1)
        Me.ol1.BorderRadius = 12
        Me.ol1.BorderThickness = 0
        Me.ol1.FillColor = System.Drawing.Color.FromArgb(31, 25, 23)
        Me.ol1.Location = New System.Drawing.Point(14, 132)
        Me.ol1.Name = "ol1"
        Me.ol1.Size = New System.Drawing.Size(424, 58)
        Me.ol1.TabIndex = 4
        '
        'olAv1
        '
        Me.olAv1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.olAv1.ForeColor = System.Drawing.Color.White
        Me.olAv1.Location = New System.Drawing.Point(8, 8)
        Me.olAv1.Name = "olAv1"
        Me.olAv1.PlaceholderColor = System.Drawing.Color.FromArgb(58, 44, 36)
        Me.olAv1.RingColor = System.Drawing.Color.FromArgb(216, 112, 80)
        Me.olAv1.RingColor2 = System.Drawing.Color.FromArgb(108, 56, 40)
        Me.olAv1.RingThickness = 2
        Me.olAv1.Size = New System.Drawing.Size(40, 40)
        Me.olAv1.TabIndex = 0
        Me.olAv1.Text = "C"
        '
        'olN1
        '
        Me.olN1.AutoSize = False
        Me.olN1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.olN1.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.olN1.Location = New System.Drawing.Point(56, 6)
        Me.olN1.Name = "olN1"
        Me.olN1.Size = New System.Drawing.Size(220, 22)
        Me.olN1.TabIndex = 1
        Me.olN1.Text = "Classic Reuben"
        Me.olN1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'olP1
        '
        Me.olP1.AutoSize = False
        Me.olP1.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.olP1.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.olP1.Location = New System.Drawing.Point(56, 28)
        Me.olP1.Name = "olP1"
        Me.olP1.Size = New System.Drawing.Size(220, 20)
        Me.olP1.TabIndex = 2
        Me.olP1.Text = "$9.25 each"
        Me.olP1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'olQ1
        '
        Me.olQ1.BorderColor = System.Drawing.Color.FromArgb(56, 44, 38)
        Me.olQ1.ButtonColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.olQ1.ButtonIconColor = System.Drawing.Color.White
        Me.olQ1.ButtonLayout = monstermcGuiDll.MNumButtonLayout.Split
        Me.olQ1.ButtonShape = monstermcGuiDll.MNumButtonShape.Rounded
        Me.olQ1.ButtonStyle = monstermcGuiDll.MNumButtonStyle.PlusMinus
        Me.olQ1.CornerRadius = 10
        Me.olQ1.FillColor = System.Drawing.Color.FromArgb(38, 31, 28)
        Me.olQ1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.olQ1.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.olQ1.Increment = 1D
        Me.olQ1.Location = New System.Drawing.Point(282, 12)
        Me.olQ1.Maximum = 20D
        Me.olQ1.Minimum = 1D
        Me.olQ1.Name = "olQ1"
        Me.olQ1.Size = New System.Drawing.Size(96, 34)
        Me.olQ1.TabIndex = 3
        Me.olQ1.Value = 2D
        '
        'ol2
        '
        Me.ol2.Controls.Add(Me.olAv2)
        Me.ol2.Controls.Add(Me.olN2)
        Me.ol2.Controls.Add(Me.olP2)
        Me.ol2.Controls.Add(Me.olQ2)
        Me.ol2.BorderRadius = 12
        Me.ol2.BorderThickness = 0
        Me.ol2.FillColor = System.Drawing.Color.FromArgb(31, 25, 23)
        Me.ol2.Location = New System.Drawing.Point(14, 198)
        Me.ol2.Name = "ol2"
        Me.ol2.Size = New System.Drawing.Size(424, 58)
        Me.ol2.TabIndex = 5
        '
        'olAv2
        '
        Me.olAv2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.olAv2.ForeColor = System.Drawing.Color.White
        Me.olAv2.Location = New System.Drawing.Point(8, 8)
        Me.olAv2.Name = "olAv2"
        Me.olAv2.PlaceholderColor = System.Drawing.Color.FromArgb(58, 44, 36)
        Me.olAv2.RingColor = System.Drawing.Color.FromArgb(45, 170, 160)
        Me.olAv2.RingColor2 = System.Drawing.Color.FromArgb(22, 85, 80)
        Me.olAv2.RingThickness = 2
        Me.olAv2.Size = New System.Drawing.Size(40, 40)
        Me.olAv2.TabIndex = 0
        Me.olAv2.Text = "C"
        '
        'olN2
        '
        Me.olN2.AutoSize = False
        Me.olN2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.olN2.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.olN2.Location = New System.Drawing.Point(56, 6)
        Me.olN2.Name = "olN2"
        Me.olN2.Size = New System.Drawing.Size(220, 22)
        Me.olN2.TabIndex = 1
        Me.olN2.Text = "Caprese Panini"
        Me.olN2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'olP2
        '
        Me.olP2.AutoSize = False
        Me.olP2.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.olP2.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.olP2.Location = New System.Drawing.Point(56, 28)
        Me.olP2.Name = "olP2"
        Me.olP2.Size = New System.Drawing.Size(220, 20)
        Me.olP2.TabIndex = 2
        Me.olP2.Text = "$7.75 each"
        Me.olP2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'olQ2
        '
        Me.olQ2.BorderColor = System.Drawing.Color.FromArgb(56, 44, 38)
        Me.olQ2.ButtonColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.olQ2.ButtonIconColor = System.Drawing.Color.White
        Me.olQ2.ButtonLayout = monstermcGuiDll.MNumButtonLayout.Split
        Me.olQ2.ButtonShape = monstermcGuiDll.MNumButtonShape.Rounded
        Me.olQ2.ButtonStyle = monstermcGuiDll.MNumButtonStyle.PlusMinus
        Me.olQ2.CornerRadius = 10
        Me.olQ2.FillColor = System.Drawing.Color.FromArgb(38, 31, 28)
        Me.olQ2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.olQ2.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.olQ2.Increment = 1D
        Me.olQ2.Location = New System.Drawing.Point(282, 12)
        Me.olQ2.Maximum = 20D
        Me.olQ2.Minimum = 1D
        Me.olQ2.Name = "olQ2"
        Me.olQ2.Size = New System.Drawing.Size(96, 34)
        Me.olQ2.TabIndex = 3
        Me.olQ2.Value = 1D
        '
        'ol3
        '
        Me.ol3.Controls.Add(Me.olAv3)
        Me.ol3.Controls.Add(Me.olN3)
        Me.ol3.Controls.Add(Me.olP3)
        Me.ol3.Controls.Add(Me.olQ3)
        Me.ol3.BorderRadius = 12
        Me.ol3.BorderThickness = 0
        Me.ol3.FillColor = System.Drawing.Color.FromArgb(31, 25, 23)
        Me.ol3.Location = New System.Drawing.Point(14, 264)
        Me.ol3.Name = "ol3"
        Me.ol3.Size = New System.Drawing.Size(424, 58)
        Me.ol3.TabIndex = 6
        '
        'olAv3
        '
        Me.olAv3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.olAv3.ForeColor = System.Drawing.Color.White
        Me.olAv3.Location = New System.Drawing.Point(8, 8)
        Me.olAv3.Name = "olAv3"
        Me.olAv3.PlaceholderColor = System.Drawing.Color.FromArgb(58, 44, 36)
        Me.olAv3.RingColor = System.Drawing.Color.FromArgb(170, 130, 200)
        Me.olAv3.RingColor2 = System.Drawing.Color.FromArgb(85, 65, 100)
        Me.olAv3.RingThickness = 2
        Me.olAv3.Size = New System.Drawing.Size(40, 40)
        Me.olAv3.TabIndex = 0
        Me.olAv3.Text = "I"
        '
        'olN3
        '
        Me.olN3.AutoSize = False
        Me.olN3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.olN3.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.olN3.Location = New System.Drawing.Point(56, 6)
        Me.olN3.Name = "olN3"
        Me.olN3.Size = New System.Drawing.Size(220, 22)
        Me.olN3.TabIndex = 1
        Me.olN3.Text = "Iced Latte"
        Me.olN3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'olP3
        '
        Me.olP3.AutoSize = False
        Me.olP3.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.olP3.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.olP3.Location = New System.Drawing.Point(56, 28)
        Me.olP3.Name = "olP3"
        Me.olP3.Size = New System.Drawing.Size(220, 20)
        Me.olP3.TabIndex = 2
        Me.olP3.Text = "$4.50 each"
        Me.olP3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'olQ3
        '
        Me.olQ3.BorderColor = System.Drawing.Color.FromArgb(56, 44, 38)
        Me.olQ3.ButtonColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.olQ3.ButtonIconColor = System.Drawing.Color.White
        Me.olQ3.ButtonLayout = monstermcGuiDll.MNumButtonLayout.Split
        Me.olQ3.ButtonShape = monstermcGuiDll.MNumButtonShape.Rounded
        Me.olQ3.ButtonStyle = monstermcGuiDll.MNumButtonStyle.PlusMinus
        Me.olQ3.CornerRadius = 10
        Me.olQ3.FillColor = System.Drawing.Color.FromArgb(38, 31, 28)
        Me.olQ3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.olQ3.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.olQ3.Increment = 1D
        Me.olQ3.Location = New System.Drawing.Point(282, 12)
        Me.olQ3.Maximum = 20D
        Me.olQ3.Minimum = 1D
        Me.olQ3.Name = "olQ3"
        Me.olQ3.Size = New System.Drawing.Size(96, 34)
        Me.olQ3.TabIndex = 3
        Me.olQ3.Value = 2D
        '
        'ol4
        '
        Me.ol4.Controls.Add(Me.olAv4)
        Me.ol4.Controls.Add(Me.olN4)
        Me.ol4.Controls.Add(Me.olP4)
        Me.ol4.Controls.Add(Me.olQ4)
        Me.ol4.BorderRadius = 12
        Me.ol4.BorderThickness = 0
        Me.ol4.FillColor = System.Drawing.Color.FromArgb(31, 25, 23)
        Me.ol4.Location = New System.Drawing.Point(14, 330)
        Me.ol4.Name = "ol4"
        Me.ol4.Size = New System.Drawing.Size(424, 58)
        Me.ol4.TabIndex = 7
        '
        'olAv4
        '
        Me.olAv4.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.olAv4.ForeColor = System.Drawing.Color.White
        Me.olAv4.Location = New System.Drawing.Point(8, 8)
        Me.olAv4.Name = "olAv4"
        Me.olAv4.PlaceholderColor = System.Drawing.Color.FromArgb(58, 44, 36)
        Me.olAv4.RingColor = System.Drawing.Color.FromArgb(120, 180, 90)
        Me.olAv4.RingColor2 = System.Drawing.Color.FromArgb(60, 90, 45)
        Me.olAv4.RingThickness = 2
        Me.olAv4.Size = New System.Drawing.Size(40, 40)
        Me.olAv4.TabIndex = 0
        Me.olAv4.Text = "S"
        '
        'olN4
        '
        Me.olN4.AutoSize = False
        Me.olN4.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.olN4.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.olN4.Location = New System.Drawing.Point(56, 6)
        Me.olN4.Name = "olN4"
        Me.olN4.Size = New System.Drawing.Size(220, 22)
        Me.olN4.TabIndex = 1
        Me.olN4.Text = "Side Salad"
        Me.olN4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'olP4
        '
        Me.olP4.AutoSize = False
        Me.olP4.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.olP4.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.olP4.Location = New System.Drawing.Point(56, 28)
        Me.olP4.Name = "olP4"
        Me.olP4.Size = New System.Drawing.Size(220, 20)
        Me.olP4.TabIndex = 2
        Me.olP4.Text = "$3.75 each"
        Me.olP4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'olQ4
        '
        Me.olQ4.BorderColor = System.Drawing.Color.FromArgb(56, 44, 38)
        Me.olQ4.ButtonColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.olQ4.ButtonIconColor = System.Drawing.Color.White
        Me.olQ4.ButtonLayout = monstermcGuiDll.MNumButtonLayout.Split
        Me.olQ4.ButtonShape = monstermcGuiDll.MNumButtonShape.Rounded
        Me.olQ4.ButtonStyle = monstermcGuiDll.MNumButtonStyle.PlusMinus
        Me.olQ4.CornerRadius = 10
        Me.olQ4.FillColor = System.Drawing.Color.FromArgb(38, 31, 28)
        Me.olQ4.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.olQ4.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.olQ4.Increment = 1D
        Me.olQ4.Location = New System.Drawing.Point(282, 12)
        Me.olQ4.Maximum = 20D
        Me.olQ4.Minimum = 1D
        Me.olQ4.Name = "olQ4"
        Me.olQ4.Size = New System.Drawing.Size(96, 34)
        Me.olQ4.TabIndex = 3
        Me.olQ4.Value = 1D
        '
        'sepTick2
        '
        Me.sepTick2.LineColor = System.Drawing.Color.FromArgb(62, 68, 86)
        Me.sepTick2.Location = New System.Drawing.Point(14, 400)
        Me.sepTick2.Name = "sepTick2"
        Me.sepTick2.Size = New System.Drawing.Size(424, 10)
        Me.sepTick2.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepTick2.TabIndex = 8
        '
        'sk0
        '
        Me.sk0.AutoSize = False
        Me.sk0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.sk0.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.sk0.Location = New System.Drawing.Point(16, 414)
        Me.sk0.Name = "sk0"
        Me.sk0.Size = New System.Drawing.Size(160, 22)
        Me.sk0.TabIndex = 9
        Me.sk0.Text = "Subtotal"
        Me.sk0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sv0
        '
        Me.sv0.AutoSize = False
        Me.sv0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sv0.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.sv0.Location = New System.Drawing.Point(260, 414)
        Me.sv0.Name = "sv0"
        Me.sv0.Size = New System.Drawing.Size(178, 22)
        Me.sv0.TabIndex = 10
        Me.sv0.Text = "$34.25"
        Me.sv0.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'sk1
        '
        Me.sk1.AutoSize = False
        Me.sk1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.sk1.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.sk1.Location = New System.Drawing.Point(16, 440)
        Me.sk1.Name = "sk1"
        Me.sk1.Size = New System.Drawing.Size(160, 22)
        Me.sk1.TabIndex = 11
        Me.sk1.Text = "Tax (8%)"
        Me.sk1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sv1
        '
        Me.sv1.AutoSize = False
        Me.sv1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sv1.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.sv1.Location = New System.Drawing.Point(260, 440)
        Me.sv1.Name = "sv1"
        Me.sv1.Size = New System.Drawing.Size(178, 22)
        Me.sv1.TabIndex = 12
        Me.sv1.Text = "$2.74"
        Me.sv1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'sk2
        '
        Me.sk2.AutoSize = False
        Me.sk2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.sk2.ForeColor = System.Drawing.Color.FromArgb(170, 150, 140)
        Me.sk2.Location = New System.Drawing.Point(16, 466)
        Me.sk2.Name = "sk2"
        Me.sk2.Size = New System.Drawing.Size(160, 22)
        Me.sk2.TabIndex = 13
        Me.sk2.Text = "Discount"
        Me.sk2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sv2
        '
        Me.sv2.AutoSize = False
        Me.sv2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.sv2.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.sv2.Location = New System.Drawing.Point(260, 466)
        Me.sv2.Name = "sv2"
        Me.sv2.Size = New System.Drawing.Size(178, 22)
        Me.sv2.TabIndex = 14
        Me.sv2.Text = "- $2.00"
        Me.sv2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblTotalK
        '
        Me.lblTotalK.AutoSize = False
        Me.lblTotalK.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalK.ForeColor = System.Drawing.Color.FromArgb(248, 240, 232)
        Me.lblTotalK.Location = New System.Drawing.Point(16, 504)
        Me.lblTotalK.Name = "lblTotalK"
        Me.lblTotalK.Size = New System.Drawing.Size(160, 34)
        Me.lblTotalK.TabIndex = 15
        Me.lblTotalK.Text = "Total"
        Me.lblTotalK.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblTotalV
        '
        Me.lblTotalV.AutoSize = False
        Me.lblTotalV.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalV.ForeColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.lblTotalV.Location = New System.Drawing.Point(220, 504)
        Me.lblTotalV.Name = "lblTotalV"
        Me.lblTotalV.Size = New System.Drawing.Size(218, 34)
        Me.lblTotalV.TabIndex = 16
        Me.lblTotalV.Text = "$34.99"
        Me.lblTotalV.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pay0
        '
        Me.pay0.BorderRadius = 18
        Me.pay0.Checkable = True
        Me.pay0.FillColor = System.Drawing.Color.FromArgb(38, 31, 28)
        Me.pay0.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.pay0.ForeColor = System.Drawing.Color.White
        Me.pay0.HoverColor = System.Drawing.Color.FromArgb(54, 44, 40)
        Me.pay0.Location = New System.Drawing.Point(16, 554)
        Me.pay0.Name = "pay0"
        Me.pay0.PressedColor = System.Drawing.Color.FromArgb(28, 22, 20)
        Me.pay0.Selected = True
        Me.pay0.SelectedFillColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.pay0.SelectedTextColor = System.Drawing.Color.White
        Me.pay0.Size = New System.Drawing.Size(130, 36)
        Me.pay0.TabIndex = 17
        Me.pay0.Text = "Cash"
        '
        'pay1
        '
        Me.pay1.BorderRadius = 18
        Me.pay1.Checkable = True
        Me.pay1.FillColor = System.Drawing.Color.FromArgb(38, 31, 28)
        Me.pay1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.pay1.ForeColor = System.Drawing.Color.White
        Me.pay1.HoverColor = System.Drawing.Color.FromArgb(54, 44, 40)
        Me.pay1.Location = New System.Drawing.Point(158, 554)
        Me.pay1.Name = "pay1"
        Me.pay1.PressedColor = System.Drawing.Color.FromArgb(28, 22, 20)
        Me.pay1.Selected = False
        Me.pay1.SelectedFillColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.pay1.SelectedTextColor = System.Drawing.Color.White
        Me.pay1.Size = New System.Drawing.Size(130, 36)
        Me.pay1.TabIndex = 18
        Me.pay1.Text = "Card"
        '
        'pay2
        '
        Me.pay2.BorderRadius = 18
        Me.pay2.Checkable = True
        Me.pay2.FillColor = System.Drawing.Color.FromArgb(38, 31, 28)
        Me.pay2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.pay2.ForeColor = System.Drawing.Color.White
        Me.pay2.HoverColor = System.Drawing.Color.FromArgb(54, 44, 40)
        Me.pay2.Location = New System.Drawing.Point(300, 554)
        Me.pay2.Name = "pay2"
        Me.pay2.PressedColor = System.Drawing.Color.FromArgb(28, 22, 20)
        Me.pay2.Selected = False
        Me.pay2.SelectedFillColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.pay2.SelectedTextColor = System.Drawing.Color.White
        Me.pay2.Size = New System.Drawing.Size(130, 36)
        Me.pay2.TabIndex = 19
        Me.pay2.Text = "Wallet"
        '
        'btnCharge
        '
        Me.btnCharge.BorderRadius = 16
        Me.btnCharge.FillColor = System.Drawing.Color.FromArgb(237, 118, 48)
        Me.btnCharge.FillColor2 = System.Drawing.Color.FromArgb(250, 189, 70)
        Me.btnCharge.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.btnCharge.ForeColor = System.Drawing.Color.White
        Me.btnCharge.HoverColor = System.Drawing.Color.FromArgb(250, 150, 90)
        Me.btnCharge.HoverColor2 = System.Drawing.Color.FromArgb(252, 210, 110)
        Me.btnCharge.Location = New System.Drawing.Point(16, 604)
        Me.btnCharge.Name = "btnCharge"
        Me.btnCharge.PressedColor = System.Drawing.Color.FromArgb(190, 90, 30)
        Me.btnCharge.PressedColor2 = System.Drawing.Color.FromArgb(205, 150, 40)
        Me.btnCharge.Size = New System.Drawing.Size(420, 56)
        Me.btnCharge.TabIndex = 20
        Me.btnCharge.Text = "Charge  -  $34.99"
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
        'FormSandwichPOS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(19, 15, 14)
        Me.ClientSize = New System.Drawing.Size(1500, 900)
        Me.Controls.Add(Me.bg)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormSandwichPOS"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sandwich POS"
        Me.bg.ResumeLayout(False)
        Me.header.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.rail.ResumeLayout(False)
        Me.cat0.ResumeLayout(False)
        Me.cat1.ResumeLayout(False)
        Me.cat2.ResumeLayout(False)
        Me.cat3.ResumeLayout(False)
        Me.cat4.ResumeLayout(False)
        Me.cat5.ResumeLayout(False)
        Me.cat6.ResumeLayout(False)
        Me.cardMenu.ResumeLayout(False)
        Me.mi0.ResumeLayout(False)
        Me.mi1.ResumeLayout(False)
        Me.mi2.ResumeLayout(False)
        Me.mi3.ResumeLayout(False)
        Me.mi4.ResumeLayout(False)
        Me.mi5.ResumeLayout(False)
        Me.mi6.ResumeLayout(False)
        Me.mi7.ResumeLayout(False)
        Me.mi8.ResumeLayout(False)
        Me.cardTicket.ResumeLayout(False)
        Me.ol0.ResumeLayout(False)
        Me.ol1.ResumeLayout(False)
        Me.ol2.ResumeLayout(False)
        Me.ol3.ResumeLayout(False)
        Me.ol4.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents bg As monstermcGuiDll.MGradientPanel
    Friend WithEvents header As monstermcGuiDll.MPanel
    Friend WithEvents avBrand As monstermcGuiDll.MCircleButton
    Friend WithEvents lblBrand As monstermcGuiDll.MLabel
    Friend WithEvents lblBrandSub As monstermcGuiDll.MLabel
    Friend WithEvents txtSearch As monstermcGuiDll.MTextBox
    Friend WithEvents ordType0 As monstermcGuiDll.MChip
    Friend WithEvents ordType1 As monstermcGuiDll.MChip
    Friend WithEvents ordType2 As monstermcGuiDll.MChip
    Friend WithEvents avStaff As monstermcGuiDll.MCircleButton
    Friend WithEvents ctlBox As monstermcGuiDll.MControlBox
    Friend WithEvents pnlRoot As monstermcGuiDll.MContainer
    Friend WithEvents rail As monstermcGuiDll.MPanel
    Friend WithEvents cat0 As monstermcGuiDll.MPanel
    Friend WithEvents catAv0 As monstermcGuiDll.MCircleButton
    Friend WithEvents catL0 As monstermcGuiDll.MLabel
    Friend WithEvents cat1 As monstermcGuiDll.MPanel
    Friend WithEvents catAv1 As monstermcGuiDll.MCircleButton
    Friend WithEvents catL1 As monstermcGuiDll.MLabel
    Friend WithEvents cat2 As monstermcGuiDll.MPanel
    Friend WithEvents catAv2 As monstermcGuiDll.MCircleButton
    Friend WithEvents catL2 As monstermcGuiDll.MLabel
    Friend WithEvents cat3 As monstermcGuiDll.MPanel
    Friend WithEvents catAv3 As monstermcGuiDll.MCircleButton
    Friend WithEvents catL3 As monstermcGuiDll.MLabel
    Friend WithEvents cat4 As monstermcGuiDll.MPanel
    Friend WithEvents catAv4 As monstermcGuiDll.MCircleButton
    Friend WithEvents catL4 As monstermcGuiDll.MLabel
    Friend WithEvents cat5 As monstermcGuiDll.MPanel
    Friend WithEvents catAv5 As monstermcGuiDll.MCircleButton
    Friend WithEvents catL5 As monstermcGuiDll.MLabel
    Friend WithEvents cat6 As monstermcGuiDll.MPanel
    Friend WithEvents catAv6 As monstermcGuiDll.MCircleButton
    Friend WithEvents catL6 As monstermcGuiDll.MLabel
    Friend WithEvents cardMenu As monstermcGuiDll.MPanel
    Friend WithEvents lblMenuT As monstermcGuiDll.MLabel
    Friend WithEvents pMenuN As monstermcGuiDll.MLabel
    Friend WithEvents sepMenu As monstermcGuiDll.MHSeparator
    Friend WithEvents mi0 As monstermcGuiDll.MPanel
    Friend WithEvents miAv0 As monstermcGuiDll.MCircleButton
    Friend WithEvents miN0 As monstermcGuiDll.MLabel
    Friend WithEvents miD0 As monstermcGuiDll.MLabel
    Friend WithEvents miP0 As monstermcGuiDll.MLabel
    Friend WithEvents miAdd0 As monstermcGuiDll.MGradientButton
    Friend WithEvents mi1 As monstermcGuiDll.MPanel
    Friend WithEvents miAv1 As monstermcGuiDll.MCircleButton
    Friend WithEvents miN1 As monstermcGuiDll.MLabel
    Friend WithEvents miD1 As monstermcGuiDll.MLabel
    Friend WithEvents miP1 As monstermcGuiDll.MLabel
    Friend WithEvents miAdd1 As monstermcGuiDll.MGradientButton
    Friend WithEvents mi2 As monstermcGuiDll.MPanel
    Friend WithEvents miAv2 As monstermcGuiDll.MCircleButton
    Friend WithEvents miN2 As monstermcGuiDll.MLabel
    Friend WithEvents miD2 As monstermcGuiDll.MLabel
    Friend WithEvents miP2 As monstermcGuiDll.MLabel
    Friend WithEvents miAdd2 As monstermcGuiDll.MGradientButton
    Friend WithEvents mi3 As monstermcGuiDll.MPanel
    Friend WithEvents miAv3 As monstermcGuiDll.MCircleButton
    Friend WithEvents miN3 As monstermcGuiDll.MLabel
    Friend WithEvents miD3 As monstermcGuiDll.MLabel
    Friend WithEvents miP3 As monstermcGuiDll.MLabel
    Friend WithEvents miAdd3 As monstermcGuiDll.MGradientButton
    Friend WithEvents mi4 As monstermcGuiDll.MPanel
    Friend WithEvents miAv4 As monstermcGuiDll.MCircleButton
    Friend WithEvents miN4 As monstermcGuiDll.MLabel
    Friend WithEvents miD4 As monstermcGuiDll.MLabel
    Friend WithEvents miP4 As monstermcGuiDll.MLabel
    Friend WithEvents miAdd4 As monstermcGuiDll.MGradientButton
    Friend WithEvents mi5 As monstermcGuiDll.MPanel
    Friend WithEvents miAv5 As monstermcGuiDll.MCircleButton
    Friend WithEvents miN5 As monstermcGuiDll.MLabel
    Friend WithEvents miD5 As monstermcGuiDll.MLabel
    Friend WithEvents miP5 As monstermcGuiDll.MLabel
    Friend WithEvents miAdd5 As monstermcGuiDll.MGradientButton
    Friend WithEvents mi6 As monstermcGuiDll.MPanel
    Friend WithEvents miAv6 As monstermcGuiDll.MCircleButton
    Friend WithEvents miN6 As monstermcGuiDll.MLabel
    Friend WithEvents miD6 As monstermcGuiDll.MLabel
    Friend WithEvents miP6 As monstermcGuiDll.MLabel
    Friend WithEvents miAdd6 As monstermcGuiDll.MGradientButton
    Friend WithEvents mi7 As monstermcGuiDll.MPanel
    Friend WithEvents miAv7 As monstermcGuiDll.MCircleButton
    Friend WithEvents miN7 As monstermcGuiDll.MLabel
    Friend WithEvents miD7 As monstermcGuiDll.MLabel
    Friend WithEvents miP7 As monstermcGuiDll.MLabel
    Friend WithEvents miAdd7 As monstermcGuiDll.MGradientButton
    Friend WithEvents mi8 As monstermcGuiDll.MPanel
    Friend WithEvents miAv8 As monstermcGuiDll.MCircleButton
    Friend WithEvents miN8 As monstermcGuiDll.MLabel
    Friend WithEvents miD8 As monstermcGuiDll.MLabel
    Friend WithEvents miP8 As monstermcGuiDll.MLabel
    Friend WithEvents miAdd8 As monstermcGuiDll.MGradientButton
    Friend WithEvents cardTicket As monstermcGuiDll.MPanel
    Friend WithEvents lblTickT As monstermcGuiDll.MLabel
    Friend WithEvents pTickOpen As monstermcGuiDll.MLabel
    Friend WithEvents sepTick As monstermcGuiDll.MHSeparator
    Friend WithEvents ol0 As monstermcGuiDll.MPanel
    Friend WithEvents olAv0 As monstermcGuiDll.MCircleButton
    Friend WithEvents olN0 As monstermcGuiDll.MLabel
    Friend WithEvents olP0 As monstermcGuiDll.MLabel
    Friend WithEvents olQ0 As monstermcGuiDll.MNumericUpDown
    Friend WithEvents ol1 As monstermcGuiDll.MPanel
    Friend WithEvents olAv1 As monstermcGuiDll.MCircleButton
    Friend WithEvents olN1 As monstermcGuiDll.MLabel
    Friend WithEvents olP1 As monstermcGuiDll.MLabel
    Friend WithEvents olQ1 As monstermcGuiDll.MNumericUpDown
    Friend WithEvents ol2 As monstermcGuiDll.MPanel
    Friend WithEvents olAv2 As monstermcGuiDll.MCircleButton
    Friend WithEvents olN2 As monstermcGuiDll.MLabel
    Friend WithEvents olP2 As monstermcGuiDll.MLabel
    Friend WithEvents olQ2 As monstermcGuiDll.MNumericUpDown
    Friend WithEvents ol3 As monstermcGuiDll.MPanel
    Friend WithEvents olAv3 As monstermcGuiDll.MCircleButton
    Friend WithEvents olN3 As monstermcGuiDll.MLabel
    Friend WithEvents olP3 As monstermcGuiDll.MLabel
    Friend WithEvents olQ3 As monstermcGuiDll.MNumericUpDown
    Friend WithEvents ol4 As monstermcGuiDll.MPanel
    Friend WithEvents olAv4 As monstermcGuiDll.MCircleButton
    Friend WithEvents olN4 As monstermcGuiDll.MLabel
    Friend WithEvents olP4 As monstermcGuiDll.MLabel
    Friend WithEvents olQ4 As monstermcGuiDll.MNumericUpDown
    Friend WithEvents sepTick2 As monstermcGuiDll.MHSeparator
    Friend WithEvents sk0 As monstermcGuiDll.MLabel
    Friend WithEvents sv0 As monstermcGuiDll.MLabel
    Friend WithEvents sk1 As monstermcGuiDll.MLabel
    Friend WithEvents sv1 As monstermcGuiDll.MLabel
    Friend WithEvents sk2 As monstermcGuiDll.MLabel
    Friend WithEvents sv2 As monstermcGuiDll.MLabel
    Friend WithEvents lblTotalK As monstermcGuiDll.MLabel
    Friend WithEvents lblTotalV As monstermcGuiDll.MLabel
    Friend WithEvents pay0 As monstermcGuiDll.MChip
    Friend WithEvents pay1 As monstermcGuiDll.MChip
    Friend WithEvents pay2 As monstermcGuiDll.MChip
    Friend WithEvents btnCharge As monstermcGuiDll.MGradientButton
    Friend WithEvents shadow As monstermcGuiDll.MShadowForm
    Friend WithEvents resizer As monstermcGuiDll.MResizeForm
    Friend WithEvents dragger As monstermcGuiDll.MDragControl
    Friend WithEvents closer As monstermcGuiDll.MCloseForm
End Class