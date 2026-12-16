' monstermcGui Test Desgin Libary - Design 03: "Sunset Studio"
' Built only with monstermcGui controls. Add a Form named FormSunsetStudio and replace its Designer file with this one.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormSunsetStudio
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
        Me.MFormThemePlus1 = New monstermcGuiDll.MFormThemePlus()
        Me.pnlRoot = New monstermcGuiDll.MContainer()
        Me.cardPlayer = New monstermcGuiDll.MContainer()
        Me.lblNP = New monstermcGuiDll.MLabel()
        Me.gaugeTrack = New monstermcGuiDll.MRadialGauge()
        Me.lblSong = New monstermcGuiDll.MLabel()
        Me.lblArtist = New monstermcGuiDll.MLabel()
        Me.rateSong = New monstermcGuiDll.MRatingStar()
        Me.tbSeek = New monstermcGuiDll.MTrackBar()
        Me.lblT1 = New monstermcGuiDll.MLabel()
        Me.lblT2 = New monstermcGuiDll.MLabel()
        Me.btnPlay = New monstermcGuiDll.MCircleButton()
        Me.btnPrev = New monstermcGuiDll.MGradientButton()
        Me.btnNext = New monstermcGuiDll.MGradientButton()
        Me.lblPlayFoot = New monstermcGuiDll.MLabel()
        Me.cardEq = New monstermcGuiDll.MContainer()
        Me.lblEqT = New monstermcGuiDll.MLabel()
        Me.swEq = New monstermcGuiDll.MToggleSwitch()
        Me.sepEq = New monstermcGuiDll.MHSeparator()
        Me.tbBand0 = New monstermcGuiDll.MTrackBar()
        Me.lblBand0 = New monstermcGuiDll.MLabel()
        Me.tbBand1 = New monstermcGuiDll.MTrackBar()
        Me.lblBand1 = New monstermcGuiDll.MLabel()
        Me.tbBand2 = New monstermcGuiDll.MTrackBar()
        Me.lblBand2 = New monstermcGuiDll.MLabel()
        Me.tbBand3 = New monstermcGuiDll.MTrackBar()
        Me.lblBand3 = New monstermcGuiDll.MLabel()
        Me.tbBand4 = New monstermcGuiDll.MTrackBar()
        Me.lblBand4 = New monstermcGuiDll.MLabel()
        Me.tbBand5 = New monstermcGuiDll.MTrackBar()
        Me.lblBand5 = New monstermcGuiDll.MLabel()
        Me.tbBand6 = New monstermcGuiDll.MTrackBar()
        Me.lblBand6 = New monstermcGuiDll.MLabel()
        Me.cardMood = New monstermcGuiDll.MContainer()
        Me.lblMoodT = New monstermcGuiDll.MLabel()
        Me.sepMood = New monstermcGuiDll.MHSeparator()
        Me.rdoMode0 = New monstermcGuiDll.MGradientRadioButton()
        Me.rdoMode1 = New monstermcGuiDll.MGradientRadioButton()
        Me.rdoMode2 = New monstermcGuiDll.MGradientRadioButton()
        Me.lblGenre = New monstermcGuiDll.MLabel()
        Me.chip0 = New monstermcGuiDll.MChip()
        Me.chip1 = New monstermcGuiDll.MChip()
        Me.chip2 = New monstermcGuiDll.MChip()
        Me.chip3 = New monstermcGuiDll.MChip()
        Me.chip4 = New monstermcGuiDll.MChip()
        Me.chip5 = New monstermcGuiDll.MChip()
        Me.lblBass = New monstermcGuiDll.MLabel()
        Me.swBass = New monstermcGuiDll.MToggleSwitch()
        Me.cardVol = New monstermcGuiDll.MContainer()
        Me.lblVolT = New monstermcGuiDll.MLabel()
        Me.gaugeVol = New monstermcGuiDll.MRadialGauge()
        Me.cardDl = New monstermcGuiDll.MContainer()
        Me.lblDlT = New monstermcGuiDll.MLabel()
        Me.sepDl = New monstermcGuiDll.MHSeparator()
        Me.lblDl0 = New monstermcGuiDll.MLabel()
        Me.pbDl0 = New monstermcGuiDll.MProgressBar()
        Me.lblDl1 = New monstermcGuiDll.MLabel()
        Me.pbDl1 = New monstermcGuiDll.MProgressBar()
        Me.lblDl2 = New monstermcGuiDll.MLabel()
        Me.pbDl2 = New monstermcGuiDll.MProgressBar()
        Me.lblDl3 = New monstermcGuiDll.MLabel()
        Me.pbDl3 = New monstermcGuiDll.MProgressBar()
        Me.btnAdd = New monstermcGuiDll.MGradientButton()
        Me.lblFoot = New monstermcGuiDll.MLabel()
        Me.MFormThemePlus1.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.cardPlayer.SuspendLayout()
        Me.cardEq.SuspendLayout()
        Me.cardMood.SuspendLayout()
        Me.cardVol.SuspendLayout()
        Me.cardDl.SuspendLayout()
        Me.SuspendLayout()
        '
        'MFormThemePlus1
        '
        Me.MFormThemePlus1.AccentColor = System.Drawing.Color.Empty
        Me.MFormThemePlus1.Animate = True
        Me.MFormThemePlus1.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.MFormThemePlus1.Caption = "monstermcGui  |  Sunset Studio"
        Me.MFormThemePlus1.ColorDark = System.Drawing.Color.Empty
        Me.MFormThemePlus1.ColorHigh = System.Drawing.Color.Empty
        Me.MFormThemePlus1.ColorLow = System.Drawing.Color.Empty
        Me.MFormThemePlus1.ColorMedium = System.Drawing.Color.Empty
        Me.MFormThemePlus1.Controls.Add(Me.pnlRoot)
        Me.MFormThemePlus1.CornerRadius = 10
        Me.MFormThemePlus1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MFormThemePlus1.DoubleClickMaximize = False
        Me.MFormThemePlus1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.MFormThemePlus1.HeaderHeight = 46
        Me.MFormThemePlus1.Location = New System.Drawing.Point(0, 0)
        Me.MFormThemePlus1.Name = "MFormThemePlus1"
        Me.MFormThemePlus1.PlusStyle = monstermcGuiDll.MFormPlusStyle.Neon
        Me.MFormThemePlus1.Resizable = False
        Me.MFormThemePlus1.RoundedWindow = True
        Me.MFormThemePlus1.ShowIcon = False
        Me.MFormThemePlus1.ShowIconSlot = False
        Me.MFormThemePlus1.ShowInnerPanel = False
        Me.MFormThemePlus1.ShowMaximizeButton = False
        Me.MFormThemePlus1.Size = New System.Drawing.Size(943, 607)
        Me.MFormThemePlus1.TabIndex = 0
        Me.MFormThemePlus1.ThemeStyle = monstermcGuiDll.MFormThemeStyle.Sunset
        Me.MFormThemePlus1.TitleColor = System.Drawing.Color.Empty
        '
        'pnlRoot
        '
        Me.pnlRoot.AccentColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlRoot.BackColor = System.Drawing.Color.Transparent
        Me.pnlRoot.BorderColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.pnlRoot.BorderRadius = 0
        Me.pnlRoot.Controls.Add(Me.cardPlayer)
        Me.pnlRoot.Controls.Add(Me.cardEq)
        Me.pnlRoot.Controls.Add(Me.cardMood)
        Me.pnlRoot.Controls.Add(Me.cardVol)
        Me.pnlRoot.Controls.Add(Me.cardDl)
        Me.pnlRoot.Controls.Add(Me.lblFoot)
        Me.pnlRoot.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRoot.FillColor = System.Drawing.Color.Transparent
        Me.pnlRoot.FillGradientColor = System.Drawing.Color.Empty
        Me.pnlRoot.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pnlRoot.HeaderFont = Nothing
        Me.pnlRoot.HeaderImage = Nothing
        Me.pnlRoot.HeaderTextColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.pnlRoot.Location = New System.Drawing.Point(2, 48)
        Me.pnlRoot.Name = "pnlRoot"
        Me.pnlRoot.Padding = New System.Windows.Forms.Padding(7)
        Me.pnlRoot.PatternColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.pnlRoot.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pnlRoot.Size = New System.Drawing.Size(939, 557)
        Me.pnlRoot.TabIndex = 0
        '
        'cardPlayer
        '
        Me.cardPlayer.AccentColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardPlayer.BackColor = System.Drawing.Color.Transparent
        Me.cardPlayer.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.cardPlayer.BorderRadius = 16
        Me.cardPlayer.Controls.Add(Me.lblNP)
        Me.cardPlayer.Controls.Add(Me.gaugeTrack)
        Me.cardPlayer.Controls.Add(Me.lblSong)
        Me.cardPlayer.Controls.Add(Me.lblArtist)
        Me.cardPlayer.Controls.Add(Me.rateSong)
        Me.cardPlayer.Controls.Add(Me.tbSeek)
        Me.cardPlayer.Controls.Add(Me.lblT1)
        Me.cardPlayer.Controls.Add(Me.lblT2)
        Me.cardPlayer.Controls.Add(Me.btnPlay)
        Me.cardPlayer.Controls.Add(Me.btnPrev)
        Me.cardPlayer.Controls.Add(Me.btnNext)
        Me.cardPlayer.Controls.Add(Me.lblPlayFoot)
        Me.cardPlayer.FillColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(18, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cardPlayer.FillGradientColor = System.Drawing.Color.Empty
        Me.cardPlayer.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.cardPlayer.HeaderFont = Nothing
        Me.cardPlayer.HeaderImage = Nothing
        Me.cardPlayer.HeaderTextColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.cardPlayer.Location = New System.Drawing.Point(14, 10)
        Me.cardPlayer.Name = "cardPlayer"
        Me.cardPlayer.Padding = New System.Windows.Forms.Padding(7)
        Me.cardPlayer.PatternColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.cardPlayer.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardPlayer.Size = New System.Drawing.Size(291, 529)
        Me.cardPlayer.TabIndex = 0
        '
        'lblNP
        '
        Me.lblNP.AnimationColor = System.Drawing.Color.Empty
        Me.lblNP.BackGradientColor = System.Drawing.Color.Empty
        Me.lblNP.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblNP.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblNP.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblNP.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblNP.ForeColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.lblNP.GlowColor = System.Drawing.Color.Empty
        Me.lblNP.HighlightColor = System.Drawing.Color.Empty
        Me.lblNP.LineColor = System.Drawing.Color.Empty
        Me.lblNP.LineGradientColor = System.Drawing.Color.Empty
        Me.lblNP.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblNP.Location = New System.Drawing.Point(17, 12)
        Me.lblNP.Name = "lblNP"
        Me.lblNP.OutlineColor = System.Drawing.Color.Empty
        Me.lblNP.ShadowColor = System.Drawing.Color.Empty
        Me.lblNP.Size = New System.Drawing.Size(257, 17)
        Me.lblNP.TabIndex = 0
        Me.lblNP.Text = "NOW PLAYING"
        Me.lblNP.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblNP.TextGradientColor = System.Drawing.Color.Empty
        Me.lblNP.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblNP.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblNP.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblNP.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'gaugeTrack
        '
        Me.gaugeTrack.BackColor = System.Drawing.Color.Transparent
        Me.gaugeTrack.Caption = "of 3:48"
        Me.gaugeTrack.CaptionFont = Nothing
        Me.gaugeTrack.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gaugeTrack.ForeColor = System.Drawing.Color.White
        Me.gaugeTrack.Location = New System.Drawing.Point(51, 35)
        Me.gaugeTrack.Name = "gaugeTrack"
        Me.gaugeTrack.SecondaryColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.gaugeTrack.ShowGlow = True
        Me.gaugeTrack.Size = New System.Drawing.Size(189, 191)
        Me.gaugeTrack.Suffix = " %"
        Me.gaugeTrack.TabIndex = 1
        Me.gaugeTrack.TabStop = False
        Me.gaugeTrack.Thickness = 16
        Me.gaugeTrack.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gaugeTrack.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gaugeTrack.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gaugeTrack.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gaugeTrack.TrackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gaugeTrack.Value = 62.0!
        Me.gaugeTrack.ValueColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gaugeTrack.ValueFont = Nothing
        '
        'lblSong
        '
        Me.lblSong.AnimationColor = System.Drawing.Color.Empty
        Me.lblSong.BackGradientColor = System.Drawing.Color.Empty
        Me.lblSong.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblSong.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblSong.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblSong.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold)
        Me.lblSong.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.lblSong.GlowColor = System.Drawing.Color.Empty
        Me.lblSong.HighlightColor = System.Drawing.Color.Empty
        Me.lblSong.LineColor = System.Drawing.Color.Empty
        Me.lblSong.LineGradientColor = System.Drawing.Color.Empty
        Me.lblSong.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblSong.Location = New System.Drawing.Point(17, 236)
        Me.lblSong.Name = "lblSong"
        Me.lblSong.OutlineColor = System.Drawing.Color.Empty
        Me.lblSong.ShadowColor = System.Drawing.Color.Empty
        Me.lblSong.Size = New System.Drawing.Size(257, 29)
        Me.lblSong.TabIndex = 2
        Me.lblSong.Text = "Midnight Drive"
        Me.lblSong.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblSong.TextGradientColor = System.Drawing.Color.Empty
        Me.lblSong.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSong.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSong.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSong.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblArtist
        '
        Me.lblArtist.AnimationColor = System.Drawing.Color.Empty
        Me.lblArtist.BackGradientColor = System.Drawing.Color.Empty
        Me.lblArtist.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblArtist.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblArtist.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblArtist.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblArtist.ForeColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.lblArtist.GlowColor = System.Drawing.Color.Empty
        Me.lblArtist.HighlightColor = System.Drawing.Color.Empty
        Me.lblArtist.LineColor = System.Drawing.Color.Empty
        Me.lblArtist.LineGradientColor = System.Drawing.Color.Empty
        Me.lblArtist.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblArtist.Location = New System.Drawing.Point(17, 263)
        Me.lblArtist.Name = "lblArtist"
        Me.lblArtist.OutlineColor = System.Drawing.Color.Empty
        Me.lblArtist.ShadowColor = System.Drawing.Color.Empty
        Me.lblArtist.Size = New System.Drawing.Size(257, 19)
        Me.lblArtist.TabIndex = 3
        Me.lblArtist.Text = "Luna Vega  -  Neon Skies"
        Me.lblArtist.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblArtist.TextGradientColor = System.Drawing.Color.Empty
        Me.lblArtist.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblArtist.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblArtist.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblArtist.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rateSong
        '
        Me.rateSong.BackColor = System.Drawing.Color.Transparent
        Me.rateSong.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rateSong.EmptyColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.rateSong.FilledColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.rateSong.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.rateSong.HoverColor = System.Drawing.Color.Empty
        Me.rateSong.Location = New System.Drawing.Point(77, 289)
        Me.rateSong.Name = "rateSong"
        Me.rateSong.SecondaryColor = System.Drawing.Color.Empty
        Me.rateSong.Size = New System.Drawing.Size(137, 24)
        Me.rateSong.StarSize = 22
        Me.rateSong.TabIndex = 4
        Me.rateSong.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rateSong.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rateSong.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rateSong.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.rateSong.Value = 4.0!
        '
        'tbSeek
        '
        Me.tbSeek.AccentColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbSeek.BubbleColor = System.Drawing.Color.Empty
        Me.tbSeek.BubbleTextColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tbSeek.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tbSeek.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbSeek.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.tbSeek.LabelColor = System.Drawing.Color.Empty
        Me.tbSeek.Location = New System.Drawing.Point(21, 329)
        Me.tbSeek.Name = "tbSeek"
        Me.tbSeek.Size = New System.Drawing.Size(250, 29)
        Me.tbSeek.TabIndex = 5
        Me.tbSeek.ThumbBorderColor = System.Drawing.Color.Empty
        Me.tbSeek.ThumbColor = System.Drawing.Color.White
        Me.tbSeek.TickColor = System.Drawing.Color.Empty
        Me.tbSeek.TickLabels = New String(-1) {}
        Me.tbSeek.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tbSeek.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tbSeek.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tbSeek.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tbSeek.TrackBorderColor = System.Drawing.Color.Empty
        Me.tbSeek.TrackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbSeek.Value = 62
        '
        'lblT1
        '
        Me.lblT1.AnimationColor = System.Drawing.Color.Empty
        Me.lblT1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblT1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblT1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblT1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblT1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblT1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.lblT1.GlowColor = System.Drawing.Color.Empty
        Me.lblT1.HighlightColor = System.Drawing.Color.Empty
        Me.lblT1.LineColor = System.Drawing.Color.Empty
        Me.lblT1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblT1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblT1.Location = New System.Drawing.Point(21, 359)
        Me.lblT1.Name = "lblT1"
        Me.lblT1.OutlineColor = System.Drawing.Color.Empty
        Me.lblT1.ShadowColor = System.Drawing.Color.Empty
        Me.lblT1.Size = New System.Drawing.Size(69, 17)
        Me.lblT1.TabIndex = 6
        Me.lblT1.Text = "2:21"
        Me.lblT1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblT1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblT1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblT1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblT1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblT2
        '
        Me.lblT2.AnimationColor = System.Drawing.Color.Empty
        Me.lblT2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblT2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblT2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblT2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblT2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblT2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.lblT2.GlowColor = System.Drawing.Color.Empty
        Me.lblT2.HighlightColor = System.Drawing.Color.Empty
        Me.lblT2.LineColor = System.Drawing.Color.Empty
        Me.lblT2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblT2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblT2.Location = New System.Drawing.Point(202, 359)
        Me.lblT2.Name = "lblT2"
        Me.lblT2.OutlineColor = System.Drawing.Color.Empty
        Me.lblT2.ShadowColor = System.Drawing.Color.Empty
        Me.lblT2.Size = New System.Drawing.Size(69, 17)
        Me.lblT2.TabIndex = 7
        Me.lblT2.Text = "3:48"
        Me.lblT2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblT2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblT2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblT2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblT2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblT2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnPlay
        '
        Me.btnPlay.BackColor = System.Drawing.Color.Transparent
        Me.btnPlay.BadgeBorderColor = System.Drawing.Color.White
        Me.btnPlay.BadgeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnPlay.BadgeTextColor = System.Drawing.Color.White
        Me.btnPlay.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnPlay.BorderRadius = 9999
        Me.btnPlay.CheckedBadgeColor = System.Drawing.Color.Empty
        Me.btnPlay.CheckedRingColor = System.Drawing.Color.Empty
        Me.btnPlay.CheckedRingColor2 = System.Drawing.Color.Empty
        Me.btnPlay.Circular = True
        Me.btnPlay.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnPlay.ClipImage = True
        Me.btnPlay.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPlay.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnPlay.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnPlay.FillColor = System.Drawing.Color.Transparent
        Me.btnPlay.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold)
        Me.btnPlay.ForeColor = System.Drawing.Color.White
        Me.btnPlay.HoverColor = System.Drawing.Color.Transparent
        Me.btnPlay.HoverOverlay = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnPlay.HoverRingColor = System.Drawing.Color.Empty
        Me.btnPlay.HoverRingColor2 = System.Drawing.Color.Empty
        Me.btnPlay.ImageFit = monstermcGuiDll.ImageFit.Cover
        Me.btnPlay.ImagePadding = 0
        Me.btnPlay.Location = New System.Drawing.Point(106, 390)
        Me.btnPlay.Name = "btnPlay"
        Me.btnPlay.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.btnPlay.PressedColor = System.Drawing.Color.Transparent
        Me.btnPlay.PressOverlay = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnPlay.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnPlay.RingColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.btnPlay.RingColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.btnPlay.RingThickness = 4
        Me.btnPlay.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnPlay.Size = New System.Drawing.Size(80, 80)
        Me.btnPlay.TabIndex = 8
        Me.btnPlay.Text = ">"
        Me.btnPlay.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnPlay.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnPlay.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnPlay.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnPrev
        '
        Me.btnPrev.BackColor = System.Drawing.Color.Transparent
        Me.btnPrev.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnPrev.BorderRadius = 12
        Me.btnPrev.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnPrev.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnPrev.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnPrev.FillColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.btnPrev.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.btnPrev.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnPrev.ForeColor = System.Drawing.Color.White
        Me.btnPrev.HoverColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnPrev.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(98, Byte), Integer))
        Me.btnPrev.HoverTextColor = System.Drawing.Color.Empty
        Me.btnPrev.Location = New System.Drawing.Point(24, 407)
        Me.btnPrev.Name = "btnPrev"
        Me.btnPrev.PressedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(18, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnPrev.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(12, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.btnPrev.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnPrev.Size = New System.Drawing.Size(62, 45)
        Me.btnPrev.TabIndex = 9
        Me.btnPrev.Text = "Prev"
        Me.btnPrev.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnPrev.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnPrev.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnPrev.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'btnNext
        '
        Me.btnNext.BackColor = System.Drawing.Color.Transparent
        Me.btnNext.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnNext.BorderRadius = 12
        Me.btnNext.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnNext.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnNext.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnNext.FillColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.btnNext.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.btnNext.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnNext.ForeColor = System.Drawing.Color.White
        Me.btnNext.HoverColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnNext.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(34, Byte), Integer), CType(CType(98, Byte), Integer))
        Me.btnNext.HoverTextColor = System.Drawing.Color.Empty
        Me.btnNext.Location = New System.Drawing.Point(206, 407)
        Me.btnNext.Name = "btnNext"
        Me.btnNext.PressedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(18, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnNext.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(12, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.btnNext.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnNext.Size = New System.Drawing.Size(62, 45)
        Me.btnNext.TabIndex = 10
        Me.btnNext.Text = "Next"
        Me.btnNext.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnNext.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnNext.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnNext.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblPlayFoot
        '
        Me.lblPlayFoot.AnimationColor = System.Drawing.Color.Empty
        Me.lblPlayFoot.BackGradientColor = System.Drawing.Color.Empty
        Me.lblPlayFoot.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblPlayFoot.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblPlayFoot.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblPlayFoot.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPlayFoot.ForeColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.lblPlayFoot.GlowColor = System.Drawing.Color.Empty
        Me.lblPlayFoot.HighlightColor = System.Drawing.Color.Empty
        Me.lblPlayFoot.LineColor = System.Drawing.Color.Empty
        Me.lblPlayFoot.LineGradientColor = System.Drawing.Color.Empty
        Me.lblPlayFoot.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblPlayFoot.Location = New System.Drawing.Point(17, 485)
        Me.lblPlayFoot.Name = "lblPlayFoot"
        Me.lblPlayFoot.OutlineColor = System.Drawing.Color.Empty
        Me.lblPlayFoot.ShadowColor = System.Drawing.Color.Empty
        Me.lblPlayFoot.Size = New System.Drawing.Size(257, 19)
        Me.lblPlayFoot.TabIndex = 11
        Me.lblPlayFoot.Text = "Lossless  -  48 kHz  -  24 bit"
        Me.lblPlayFoot.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblPlayFoot.TextGradientColor = System.Drawing.Color.Empty
        Me.lblPlayFoot.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPlayFoot.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblPlayFoot.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPlayFoot.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardEq
        '
        Me.cardEq.AccentColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardEq.BackColor = System.Drawing.Color.Transparent
        Me.cardEq.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.cardEq.BorderRadius = 16
        Me.cardEq.Controls.Add(Me.lblEqT)
        Me.cardEq.Controls.Add(Me.swEq)
        Me.cardEq.Controls.Add(Me.sepEq)
        Me.cardEq.Controls.Add(Me.tbBand0)
        Me.cardEq.Controls.Add(Me.lblBand0)
        Me.cardEq.Controls.Add(Me.tbBand1)
        Me.cardEq.Controls.Add(Me.lblBand1)
        Me.cardEq.Controls.Add(Me.tbBand2)
        Me.cardEq.Controls.Add(Me.lblBand2)
        Me.cardEq.Controls.Add(Me.tbBand3)
        Me.cardEq.Controls.Add(Me.lblBand3)
        Me.cardEq.Controls.Add(Me.tbBand4)
        Me.cardEq.Controls.Add(Me.lblBand4)
        Me.cardEq.Controls.Add(Me.tbBand5)
        Me.cardEq.Controls.Add(Me.lblBand5)
        Me.cardEq.Controls.Add(Me.tbBand6)
        Me.cardEq.Controls.Add(Me.lblBand6)
        Me.cardEq.FillColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(18, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cardEq.FillGradientColor = System.Drawing.Color.Empty
        Me.cardEq.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.cardEq.HeaderFont = Nothing
        Me.cardEq.HeaderImage = Nothing
        Me.cardEq.HeaderTextColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.cardEq.Location = New System.Drawing.Point(319, 10)
        Me.cardEq.Name = "cardEq"
        Me.cardEq.Padding = New System.Windows.Forms.Padding(7)
        Me.cardEq.PatternColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.cardEq.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardEq.Size = New System.Drawing.Size(357, 260)
        Me.cardEq.TabIndex = 1
        '
        'lblEqT
        '
        Me.lblEqT.AnimationColor = System.Drawing.Color.Empty
        Me.lblEqT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblEqT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblEqT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblEqT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblEqT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblEqT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.lblEqT.GlowColor = System.Drawing.Color.Empty
        Me.lblEqT.HighlightColor = System.Drawing.Color.Empty
        Me.lblEqT.LineColor = System.Drawing.Color.Empty
        Me.lblEqT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblEqT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblEqT.Location = New System.Drawing.Point(17, 12)
        Me.lblEqT.Name = "lblEqT"
        Me.lblEqT.OutlineColor = System.Drawing.Color.Empty
        Me.lblEqT.ShadowColor = System.Drawing.Color.Empty
        Me.lblEqT.Size = New System.Drawing.Size(223, 23)
        Me.lblEqT.TabIndex = 0
        Me.lblEqT.Text = "Equalizer"
        Me.lblEqT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblEqT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblEqT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblEqT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblEqT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swEq
        '
        Me.swEq.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swEq.Checked = True
        Me.swEq.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swEq.GlowColor = System.Drawing.Color.Empty
        Me.swEq.LabelColor = System.Drawing.Color.Empty
        Me.swEq.Location = New System.Drawing.Point(291, 14)
        Me.swEq.Name = "swEq"
        Me.swEq.Size = New System.Drawing.Size(43, 23)
        Me.swEq.TabIndex = 1
        Me.swEq.TextColor = System.Drawing.Color.White
        Me.swEq.ThumbColorOff = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.swEq.ThumbColorOn = System.Drawing.Color.Empty
        Me.swEq.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swEq.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swEq.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swEq.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swEq.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.swEq.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        '
        'sepEq
        '
        Me.sepEq.BackColor = System.Drawing.Color.Transparent
        Me.sepEq.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepEq.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepEq.HoverColor = System.Drawing.Color.Empty
        Me.sepEq.Location = New System.Drawing.Point(15, 42)
        Me.sepEq.Name = "sepEq"
        Me.sepEq.OrnamentColor = System.Drawing.Color.Empty
        Me.sepEq.Size = New System.Drawing.Size(326, 9)
        Me.sepEq.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepEq.TabIndex = 2
        Me.sepEq.TabStop = False
        Me.sepEq.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepEq.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepEq.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepEq.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tbBand0
        '
        Me.tbBand0.AccentColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbBand0.BubbleColor = System.Drawing.Color.Empty
        Me.tbBand0.BubbleTextColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tbBand0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tbBand0.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.tbBand0.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbBand0.LabelColor = System.Drawing.Color.Empty
        Me.tbBand0.Location = New System.Drawing.Point(19, 54)
        Me.tbBand0.Name = "tbBand0"
        Me.tbBand0.Orientation = System.Windows.Forms.Orientation.Vertical
        Me.tbBand0.Size = New System.Drawing.Size(34, 165)
        Me.tbBand0.TabIndex = 3
        Me.tbBand0.ThumbBorderColor = System.Drawing.Color.Empty
        Me.tbBand0.ThumbColor = System.Drawing.Color.White
        Me.tbBand0.TickColor = System.Drawing.Color.Empty
        Me.tbBand0.TickLabels = New String(-1) {}
        Me.tbBand0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tbBand0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tbBand0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tbBand0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tbBand0.TrackBorderColor = System.Drawing.Color.Empty
        Me.tbBand0.TrackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbBand0.Value = 70
        '
        'lblBand0
        '
        Me.lblBand0.AnimationColor = System.Drawing.Color.Empty
        Me.lblBand0.BackGradientColor = System.Drawing.Color.Empty
        Me.lblBand0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblBand0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblBand0.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblBand0.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBand0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.lblBand0.GlowColor = System.Drawing.Color.Empty
        Me.lblBand0.HighlightColor = System.Drawing.Color.Empty
        Me.lblBand0.LineColor = System.Drawing.Color.Empty
        Me.lblBand0.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBand0.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBand0.Location = New System.Drawing.Point(14, 224)
        Me.lblBand0.Name = "lblBand0"
        Me.lblBand0.OutlineColor = System.Drawing.Color.Empty
        Me.lblBand0.ShadowColor = System.Drawing.Color.Empty
        Me.lblBand0.Size = New System.Drawing.Size(45, 17)
        Me.lblBand0.TabIndex = 4
        Me.lblBand0.Text = "60"
        Me.lblBand0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblBand0.TextGradientColor = System.Drawing.Color.Empty
        Me.lblBand0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBand0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBand0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBand0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tbBand1
        '
        Me.tbBand1.AccentColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbBand1.BubbleColor = System.Drawing.Color.Empty
        Me.tbBand1.BubbleTextColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tbBand1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tbBand1.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.tbBand1.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbBand1.LabelColor = System.Drawing.Color.Empty
        Me.tbBand1.Location = New System.Drawing.Point(66, 54)
        Me.tbBand1.Name = "tbBand1"
        Me.tbBand1.Orientation = System.Windows.Forms.Orientation.Vertical
        Me.tbBand1.Size = New System.Drawing.Size(34, 165)
        Me.tbBand1.TabIndex = 5
        Me.tbBand1.ThumbBorderColor = System.Drawing.Color.Empty
        Me.tbBand1.ThumbColor = System.Drawing.Color.White
        Me.tbBand1.TickColor = System.Drawing.Color.Empty
        Me.tbBand1.TickLabels = New String(-1) {}
        Me.tbBand1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tbBand1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tbBand1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tbBand1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tbBand1.TrackBorderColor = System.Drawing.Color.Empty
        Me.tbBand1.TrackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbBand1.Value = 55
        '
        'lblBand1
        '
        Me.lblBand1.AnimationColor = System.Drawing.Color.Empty
        Me.lblBand1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblBand1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblBand1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblBand1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblBand1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBand1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.lblBand1.GlowColor = System.Drawing.Color.Empty
        Me.lblBand1.HighlightColor = System.Drawing.Color.Empty
        Me.lblBand1.LineColor = System.Drawing.Color.Empty
        Me.lblBand1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBand1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBand1.Location = New System.Drawing.Point(61, 224)
        Me.lblBand1.Name = "lblBand1"
        Me.lblBand1.OutlineColor = System.Drawing.Color.Empty
        Me.lblBand1.ShadowColor = System.Drawing.Color.Empty
        Me.lblBand1.Size = New System.Drawing.Size(45, 17)
        Me.lblBand1.TabIndex = 6
        Me.lblBand1.Text = "170"
        Me.lblBand1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblBand1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblBand1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBand1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBand1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBand1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tbBand2
        '
        Me.tbBand2.AccentColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbBand2.BubbleColor = System.Drawing.Color.Empty
        Me.tbBand2.BubbleTextColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tbBand2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tbBand2.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.tbBand2.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbBand2.LabelColor = System.Drawing.Color.Empty
        Me.tbBand2.Location = New System.Drawing.Point(113, 54)
        Me.tbBand2.Name = "tbBand2"
        Me.tbBand2.Orientation = System.Windows.Forms.Orientation.Vertical
        Me.tbBand2.Size = New System.Drawing.Size(34, 165)
        Me.tbBand2.TabIndex = 7
        Me.tbBand2.ThumbBorderColor = System.Drawing.Color.Empty
        Me.tbBand2.ThumbColor = System.Drawing.Color.White
        Me.tbBand2.TickColor = System.Drawing.Color.Empty
        Me.tbBand2.TickLabels = New String(-1) {}
        Me.tbBand2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tbBand2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tbBand2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tbBand2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tbBand2.TrackBorderColor = System.Drawing.Color.Empty
        Me.tbBand2.TrackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbBand2.Value = 40
        '
        'lblBand2
        '
        Me.lblBand2.AnimationColor = System.Drawing.Color.Empty
        Me.lblBand2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblBand2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblBand2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblBand2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblBand2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBand2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.lblBand2.GlowColor = System.Drawing.Color.Empty
        Me.lblBand2.HighlightColor = System.Drawing.Color.Empty
        Me.lblBand2.LineColor = System.Drawing.Color.Empty
        Me.lblBand2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBand2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBand2.Location = New System.Drawing.Point(108, 224)
        Me.lblBand2.Name = "lblBand2"
        Me.lblBand2.OutlineColor = System.Drawing.Color.Empty
        Me.lblBand2.ShadowColor = System.Drawing.Color.Empty
        Me.lblBand2.Size = New System.Drawing.Size(45, 17)
        Me.lblBand2.TabIndex = 8
        Me.lblBand2.Text = "400"
        Me.lblBand2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblBand2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblBand2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBand2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBand2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBand2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tbBand3
        '
        Me.tbBand3.AccentColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbBand3.BubbleColor = System.Drawing.Color.Empty
        Me.tbBand3.BubbleTextColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tbBand3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tbBand3.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.tbBand3.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbBand3.LabelColor = System.Drawing.Color.Empty
        Me.tbBand3.Location = New System.Drawing.Point(160, 54)
        Me.tbBand3.Name = "tbBand3"
        Me.tbBand3.Orientation = System.Windows.Forms.Orientation.Vertical
        Me.tbBand3.Size = New System.Drawing.Size(34, 165)
        Me.tbBand3.TabIndex = 9
        Me.tbBand3.ThumbBorderColor = System.Drawing.Color.Empty
        Me.tbBand3.ThumbColor = System.Drawing.Color.White
        Me.tbBand3.TickColor = System.Drawing.Color.Empty
        Me.tbBand3.TickLabels = New String(-1) {}
        Me.tbBand3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tbBand3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tbBand3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tbBand3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tbBand3.TrackBorderColor = System.Drawing.Color.Empty
        Me.tbBand3.TrackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbBand3.Value = 60
        '
        'lblBand3
        '
        Me.lblBand3.AnimationColor = System.Drawing.Color.Empty
        Me.lblBand3.BackGradientColor = System.Drawing.Color.Empty
        Me.lblBand3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblBand3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblBand3.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblBand3.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBand3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.lblBand3.GlowColor = System.Drawing.Color.Empty
        Me.lblBand3.HighlightColor = System.Drawing.Color.Empty
        Me.lblBand3.LineColor = System.Drawing.Color.Empty
        Me.lblBand3.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBand3.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBand3.Location = New System.Drawing.Point(155, 224)
        Me.lblBand3.Name = "lblBand3"
        Me.lblBand3.OutlineColor = System.Drawing.Color.Empty
        Me.lblBand3.ShadowColor = System.Drawing.Color.Empty
        Me.lblBand3.Size = New System.Drawing.Size(45, 17)
        Me.lblBand3.TabIndex = 10
        Me.lblBand3.Text = "1k"
        Me.lblBand3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblBand3.TextGradientColor = System.Drawing.Color.Empty
        Me.lblBand3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBand3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBand3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBand3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tbBand4
        '
        Me.tbBand4.AccentColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbBand4.BubbleColor = System.Drawing.Color.Empty
        Me.tbBand4.BubbleTextColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tbBand4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tbBand4.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.tbBand4.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbBand4.LabelColor = System.Drawing.Color.Empty
        Me.tbBand4.Location = New System.Drawing.Point(207, 54)
        Me.tbBand4.Name = "tbBand4"
        Me.tbBand4.Orientation = System.Windows.Forms.Orientation.Vertical
        Me.tbBand4.Size = New System.Drawing.Size(34, 165)
        Me.tbBand4.TabIndex = 11
        Me.tbBand4.ThumbBorderColor = System.Drawing.Color.Empty
        Me.tbBand4.ThumbColor = System.Drawing.Color.White
        Me.tbBand4.TickColor = System.Drawing.Color.Empty
        Me.tbBand4.TickLabels = New String(-1) {}
        Me.tbBand4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tbBand4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tbBand4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tbBand4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tbBand4.TrackBorderColor = System.Drawing.Color.Empty
        Me.tbBand4.TrackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbBand4.Value = 75
        '
        'lblBand4
        '
        Me.lblBand4.AnimationColor = System.Drawing.Color.Empty
        Me.lblBand4.BackGradientColor = System.Drawing.Color.Empty
        Me.lblBand4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblBand4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblBand4.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblBand4.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBand4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.lblBand4.GlowColor = System.Drawing.Color.Empty
        Me.lblBand4.HighlightColor = System.Drawing.Color.Empty
        Me.lblBand4.LineColor = System.Drawing.Color.Empty
        Me.lblBand4.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBand4.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBand4.Location = New System.Drawing.Point(202, 224)
        Me.lblBand4.Name = "lblBand4"
        Me.lblBand4.OutlineColor = System.Drawing.Color.Empty
        Me.lblBand4.ShadowColor = System.Drawing.Color.Empty
        Me.lblBand4.Size = New System.Drawing.Size(45, 17)
        Me.lblBand4.TabIndex = 12
        Me.lblBand4.Text = "3k"
        Me.lblBand4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblBand4.TextGradientColor = System.Drawing.Color.Empty
        Me.lblBand4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBand4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBand4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBand4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tbBand5
        '
        Me.tbBand5.AccentColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbBand5.BubbleColor = System.Drawing.Color.Empty
        Me.tbBand5.BubbleTextColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tbBand5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tbBand5.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.tbBand5.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbBand5.LabelColor = System.Drawing.Color.Empty
        Me.tbBand5.Location = New System.Drawing.Point(255, 54)
        Me.tbBand5.Name = "tbBand5"
        Me.tbBand5.Orientation = System.Windows.Forms.Orientation.Vertical
        Me.tbBand5.Size = New System.Drawing.Size(34, 165)
        Me.tbBand5.TabIndex = 13
        Me.tbBand5.ThumbBorderColor = System.Drawing.Color.Empty
        Me.tbBand5.ThumbColor = System.Drawing.Color.White
        Me.tbBand5.TickColor = System.Drawing.Color.Empty
        Me.tbBand5.TickLabels = New String(-1) {}
        Me.tbBand5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tbBand5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tbBand5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tbBand5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tbBand5.TrackBorderColor = System.Drawing.Color.Empty
        Me.tbBand5.TrackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbBand5.Value = 50
        '
        'lblBand5
        '
        Me.lblBand5.AnimationColor = System.Drawing.Color.Empty
        Me.lblBand5.BackGradientColor = System.Drawing.Color.Empty
        Me.lblBand5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblBand5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblBand5.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblBand5.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBand5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.lblBand5.GlowColor = System.Drawing.Color.Empty
        Me.lblBand5.HighlightColor = System.Drawing.Color.Empty
        Me.lblBand5.LineColor = System.Drawing.Color.Empty
        Me.lblBand5.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBand5.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBand5.Location = New System.Drawing.Point(249, 224)
        Me.lblBand5.Name = "lblBand5"
        Me.lblBand5.OutlineColor = System.Drawing.Color.Empty
        Me.lblBand5.ShadowColor = System.Drawing.Color.Empty
        Me.lblBand5.Size = New System.Drawing.Size(45, 17)
        Me.lblBand5.TabIndex = 14
        Me.lblBand5.Text = "8k"
        Me.lblBand5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblBand5.TextGradientColor = System.Drawing.Color.Empty
        Me.lblBand5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBand5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBand5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBand5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'tbBand6
        '
        Me.tbBand6.AccentColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbBand6.BubbleColor = System.Drawing.Color.Empty
        Me.tbBand6.BubbleTextColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tbBand6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.tbBand6.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.tbBand6.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbBand6.LabelColor = System.Drawing.Color.Empty
        Me.tbBand6.Location = New System.Drawing.Point(302, 54)
        Me.tbBand6.Name = "tbBand6"
        Me.tbBand6.Orientation = System.Windows.Forms.Orientation.Vertical
        Me.tbBand6.Size = New System.Drawing.Size(34, 165)
        Me.tbBand6.TabIndex = 15
        Me.tbBand6.ThumbBorderColor = System.Drawing.Color.Empty
        Me.tbBand6.ThumbColor = System.Drawing.Color.White
        Me.tbBand6.TickColor = System.Drawing.Color.Empty
        Me.tbBand6.TickLabels = New String(-1) {}
        Me.tbBand6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.tbBand6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.tbBand6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tbBand6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tbBand6.TrackBorderColor = System.Drawing.Color.Empty
        Me.tbBand6.TrackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.tbBand6.Value = 65
        '
        'lblBand6
        '
        Me.lblBand6.AnimationColor = System.Drawing.Color.Empty
        Me.lblBand6.BackGradientColor = System.Drawing.Color.Empty
        Me.lblBand6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblBand6.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblBand6.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblBand6.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBand6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.lblBand6.GlowColor = System.Drawing.Color.Empty
        Me.lblBand6.HighlightColor = System.Drawing.Color.Empty
        Me.lblBand6.LineColor = System.Drawing.Color.Empty
        Me.lblBand6.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBand6.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBand6.Location = New System.Drawing.Point(297, 224)
        Me.lblBand6.Name = "lblBand6"
        Me.lblBand6.OutlineColor = System.Drawing.Color.Empty
        Me.lblBand6.ShadowColor = System.Drawing.Color.Empty
        Me.lblBand6.Size = New System.Drawing.Size(45, 17)
        Me.lblBand6.TabIndex = 16
        Me.lblBand6.Text = "16k"
        Me.lblBand6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblBand6.TextGradientColor = System.Drawing.Color.Empty
        Me.lblBand6.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBand6.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBand6.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBand6.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'cardMood
        '
        Me.cardMood.AccentColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardMood.BackColor = System.Drawing.Color.Transparent
        Me.cardMood.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.cardMood.BorderRadius = 16
        Me.cardMood.Controls.Add(Me.lblMoodT)
        Me.cardMood.Controls.Add(Me.sepMood)
        Me.cardMood.Controls.Add(Me.rdoMode0)
        Me.cardMood.Controls.Add(Me.rdoMode1)
        Me.cardMood.Controls.Add(Me.rdoMode2)
        Me.cardMood.Controls.Add(Me.lblGenre)
        Me.cardMood.Controls.Add(Me.chip0)
        Me.cardMood.Controls.Add(Me.chip1)
        Me.cardMood.Controls.Add(Me.chip2)
        Me.cardMood.Controls.Add(Me.chip3)
        Me.cardMood.Controls.Add(Me.chip4)
        Me.cardMood.Controls.Add(Me.chip5)
        Me.cardMood.Controls.Add(Me.lblBass)
        Me.cardMood.Controls.Add(Me.swBass)
        Me.cardMood.FillColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(18, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cardMood.FillGradientColor = System.Drawing.Color.Empty
        Me.cardMood.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.cardMood.HeaderFont = Nothing
        Me.cardMood.HeaderImage = Nothing
        Me.cardMood.HeaderTextColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.cardMood.Location = New System.Drawing.Point(319, 284)
        Me.cardMood.Name = "cardMood"
        Me.cardMood.Padding = New System.Windows.Forms.Padding(7)
        Me.cardMood.PatternColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.cardMood.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardMood.Size = New System.Drawing.Size(357, 255)
        Me.cardMood.TabIndex = 2
        '
        'lblMoodT
        '
        Me.lblMoodT.AnimationColor = System.Drawing.Color.Empty
        Me.lblMoodT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblMoodT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblMoodT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblMoodT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblMoodT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblMoodT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.lblMoodT.GlowColor = System.Drawing.Color.Empty
        Me.lblMoodT.HighlightColor = System.Drawing.Color.Empty
        Me.lblMoodT.LineColor = System.Drawing.Color.Empty
        Me.lblMoodT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblMoodT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblMoodT.Location = New System.Drawing.Point(17, 12)
        Me.lblMoodT.Name = "lblMoodT"
        Me.lblMoodT.OutlineColor = System.Drawing.Color.Empty
        Me.lblMoodT.ShadowColor = System.Drawing.Color.Empty
        Me.lblMoodT.Size = New System.Drawing.Size(223, 23)
        Me.lblMoodT.TabIndex = 0
        Me.lblMoodT.Text = "Sound mode"
        Me.lblMoodT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblMoodT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblMoodT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblMoodT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblMoodT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepMood
        '
        Me.sepMood.BackColor = System.Drawing.Color.Transparent
        Me.sepMood.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepMood.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepMood.HoverColor = System.Drawing.Color.Empty
        Me.sepMood.Location = New System.Drawing.Point(15, 42)
        Me.sepMood.Name = "sepMood"
        Me.sepMood.OrnamentColor = System.Drawing.Color.Empty
        Me.sepMood.Size = New System.Drawing.Size(326, 9)
        Me.sepMood.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepMood.TabIndex = 1
        Me.sepMood.TabStop = False
        Me.sepMood.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepMood.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepMood.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepMood.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rdoMode0
        '
        Me.rdoMode0.AccessibleRole = System.Windows.Forms.AccessibleRole.RadioButton
        Me.rdoMode0.BackColor = System.Drawing.Color.Transparent
        Me.rdoMode0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.rdoMode0.CardColor = System.Drawing.Color.White
        Me.rdoMode0.Checked = True
        Me.rdoMode0.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.rdoMode0.CircleBackColor = System.Drawing.Color.White
        Me.rdoMode0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rdoMode0.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.rdoMode0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.rdoMode0.EndColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.rdoMode0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.rdoMode0.ForeColor = System.Drawing.Color.White
        Me.rdoMode0.GradientMarkColor = System.Drawing.Color.White
        Me.rdoMode0.HoverBorderColor = System.Drawing.Color.Empty
        Me.rdoMode0.Location = New System.Drawing.Point(17, 55)
        Me.rdoMode0.MarkColor = System.Drawing.Color.White
        Me.rdoMode0.MiddleColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.rdoMode0.Name = "rdoMode0"
        Me.rdoMode0.Preset = monstermcGuiDll.MRadioGradientPreset.Custom
        Me.rdoMode0.Size = New System.Drawing.Size(103, 35)
        Me.rdoMode0.StartColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rdoMode0.TabIndex = 2
        Me.rdoMode0.Text = "Studio"
        Me.rdoMode0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rdoMode0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rdoMode0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rdoMode0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rdoMode1
        '
        Me.rdoMode1.AccessibleRole = System.Windows.Forms.AccessibleRole.RadioButton
        Me.rdoMode1.BackColor = System.Drawing.Color.Transparent
        Me.rdoMode1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.rdoMode1.CardColor = System.Drawing.Color.White
        Me.rdoMode1.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.rdoMode1.CircleBackColor = System.Drawing.Color.White
        Me.rdoMode1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rdoMode1.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.rdoMode1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.rdoMode1.EndColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.rdoMode1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.rdoMode1.ForeColor = System.Drawing.Color.White
        Me.rdoMode1.GradientMarkColor = System.Drawing.Color.White
        Me.rdoMode1.HoverBorderColor = System.Drawing.Color.Empty
        Me.rdoMode1.Location = New System.Drawing.Point(129, 55)
        Me.rdoMode1.MarkColor = System.Drawing.Color.White
        Me.rdoMode1.MiddleColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.rdoMode1.Name = "rdoMode1"
        Me.rdoMode1.Preset = monstermcGuiDll.MRadioGradientPreset.Custom
        Me.rdoMode1.Size = New System.Drawing.Size(103, 35)
        Me.rdoMode1.StartColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rdoMode1.TabIndex = 3
        Me.rdoMode1.Text = "Live"
        Me.rdoMode1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rdoMode1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rdoMode1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rdoMode1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'rdoMode2
        '
        Me.rdoMode2.AccessibleRole = System.Windows.Forms.AccessibleRole.RadioButton
        Me.rdoMode2.BackColor = System.Drawing.Color.Transparent
        Me.rdoMode2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.rdoMode2.CardColor = System.Drawing.Color.White
        Me.rdoMode2.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.rdoMode2.CircleBackColor = System.Drawing.Color.White
        Me.rdoMode2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.rdoMode2.DisabledColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.rdoMode2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.rdoMode2.EndColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.rdoMode2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.rdoMode2.ForeColor = System.Drawing.Color.White
        Me.rdoMode2.GradientMarkColor = System.Drawing.Color.White
        Me.rdoMode2.HoverBorderColor = System.Drawing.Color.Empty
        Me.rdoMode2.Location = New System.Drawing.Point(240, 55)
        Me.rdoMode2.MarkColor = System.Drawing.Color.White
        Me.rdoMode2.MiddleColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.rdoMode2.Name = "rdoMode2"
        Me.rdoMode2.Preset = monstermcGuiDll.MRadioGradientPreset.Custom
        Me.rdoMode2.Size = New System.Drawing.Size(103, 35)
        Me.rdoMode2.StartColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.rdoMode2.TabIndex = 4
        Me.rdoMode2.Text = "Chill"
        Me.rdoMode2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.rdoMode2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.rdoMode2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rdoMode2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblGenre
        '
        Me.lblGenre.AnimationColor = System.Drawing.Color.Empty
        Me.lblGenre.BackGradientColor = System.Drawing.Color.Empty
        Me.lblGenre.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblGenre.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblGenre.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblGenre.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblGenre.ForeColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.lblGenre.GlowColor = System.Drawing.Color.Empty
        Me.lblGenre.HighlightColor = System.Drawing.Color.Empty
        Me.lblGenre.LineColor = System.Drawing.Color.Empty
        Me.lblGenre.LineGradientColor = System.Drawing.Color.Empty
        Me.lblGenre.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblGenre.Location = New System.Drawing.Point(17, 106)
        Me.lblGenre.Name = "lblGenre"
        Me.lblGenre.OutlineColor = System.Drawing.Color.Empty
        Me.lblGenre.ShadowColor = System.Drawing.Color.Empty
        Me.lblGenre.Size = New System.Drawing.Size(257, 17)
        Me.lblGenre.TabIndex = 5
        Me.lblGenre.Text = "Genres"
        Me.lblGenre.TextGradientColor = System.Drawing.Color.Empty
        Me.lblGenre.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblGenre.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblGenre.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblGenre.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chip0
        '
        Me.chip0.BackColor = System.Drawing.Color.Transparent
        Me.chip0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chip0.BorderRadius = 17
        Me.chip0.Checkable = True
        Me.chip0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chip0.CloseColor = System.Drawing.Color.Empty
        Me.chip0.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip0.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chip0.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chip0.FillColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.chip0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chip0.ForeColor = System.Drawing.Color.White
        Me.chip0.HoverColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.chip0.ImageSize = 18
        Me.chip0.ImageSpacing = 6
        Me.chip0.Location = New System.Drawing.Point(17, 128)
        Me.chip0.Name = "chip0"
        Me.chip0.PressedColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.chip0.Selected = True
        Me.chip0.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.chip0.SelectedTextColor = System.Drawing.Color.White
        Me.chip0.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip0.Size = New System.Drawing.Size(103, 29)
        Me.chip0.TabIndex = 6
        Me.chip0.Text = "Synthwave"
        Me.chip0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chip0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chip0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chip1
        '
        Me.chip1.BackColor = System.Drawing.Color.Transparent
        Me.chip1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chip1.BorderRadius = 17
        Me.chip1.Checkable = True
        Me.chip1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chip1.CloseColor = System.Drawing.Color.Empty
        Me.chip1.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip1.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chip1.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chip1.FillColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.chip1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chip1.ForeColor = System.Drawing.Color.White
        Me.chip1.HoverColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.chip1.ImageSize = 18
        Me.chip1.ImageSpacing = 6
        Me.chip1.Location = New System.Drawing.Point(129, 128)
        Me.chip1.Name = "chip1"
        Me.chip1.PressedColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.chip1.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.chip1.SelectedTextColor = System.Drawing.Color.White
        Me.chip1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip1.Size = New System.Drawing.Size(103, 29)
        Me.chip1.TabIndex = 7
        Me.chip1.Text = "Lo-fi"
        Me.chip1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chip1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chip1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chip2
        '
        Me.chip2.BackColor = System.Drawing.Color.Transparent
        Me.chip2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chip2.BorderRadius = 17
        Me.chip2.Checkable = True
        Me.chip2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chip2.CloseColor = System.Drawing.Color.Empty
        Me.chip2.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip2.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chip2.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chip2.FillColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.chip2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chip2.ForeColor = System.Drawing.Color.White
        Me.chip2.HoverColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.chip2.ImageSize = 18
        Me.chip2.ImageSpacing = 6
        Me.chip2.Location = New System.Drawing.Point(240, 128)
        Me.chip2.Name = "chip2"
        Me.chip2.PressedColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.chip2.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.chip2.SelectedTextColor = System.Drawing.Color.White
        Me.chip2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip2.Size = New System.Drawing.Size(103, 29)
        Me.chip2.TabIndex = 8
        Me.chip2.Text = "Jazz"
        Me.chip2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chip2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chip2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chip3
        '
        Me.chip3.BackColor = System.Drawing.Color.Transparent
        Me.chip3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chip3.BorderRadius = 17
        Me.chip3.Checkable = True
        Me.chip3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chip3.CloseColor = System.Drawing.Color.Empty
        Me.chip3.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip3.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chip3.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chip3.FillColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.chip3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chip3.ForeColor = System.Drawing.Color.White
        Me.chip3.HoverColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.chip3.ImageSize = 18
        Me.chip3.ImageSpacing = 6
        Me.chip3.Location = New System.Drawing.Point(17, 166)
        Me.chip3.Name = "chip3"
        Me.chip3.PressedColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.chip3.Selected = True
        Me.chip3.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.chip3.SelectedTextColor = System.Drawing.Color.White
        Me.chip3.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip3.Size = New System.Drawing.Size(103, 29)
        Me.chip3.TabIndex = 9
        Me.chip3.Text = "Electronic"
        Me.chip3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chip3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chip3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chip4
        '
        Me.chip4.BackColor = System.Drawing.Color.Transparent
        Me.chip4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chip4.BorderRadius = 17
        Me.chip4.Checkable = True
        Me.chip4.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chip4.CloseColor = System.Drawing.Color.Empty
        Me.chip4.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip4.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chip4.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chip4.FillColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.chip4.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chip4.ForeColor = System.Drawing.Color.White
        Me.chip4.HoverColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.chip4.ImageSize = 18
        Me.chip4.ImageSpacing = 6
        Me.chip4.Location = New System.Drawing.Point(129, 166)
        Me.chip4.Name = "chip4"
        Me.chip4.PressedColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.chip4.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.chip4.SelectedTextColor = System.Drawing.Color.White
        Me.chip4.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip4.Size = New System.Drawing.Size(103, 29)
        Me.chip4.TabIndex = 10
        Me.chip4.Text = "Indie"
        Me.chip4.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chip4.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chip4.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip4.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'chip5
        '
        Me.chip5.BackColor = System.Drawing.Color.Transparent
        Me.chip5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.chip5.BorderRadius = 17
        Me.chip5.Checkable = True
        Me.chip5.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.chip5.CloseColor = System.Drawing.Color.Empty
        Me.chip5.CloseHoverColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip5.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.chip5.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.chip5.FillColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.chip5.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chip5.ForeColor = System.Drawing.Color.White
        Me.chip5.HoverColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.chip5.ImageSize = 18
        Me.chip5.ImageSpacing = 6
        Me.chip5.Location = New System.Drawing.Point(240, 166)
        Me.chip5.Name = "chip5"
        Me.chip5.PressedColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.chip5.SelectedFillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.chip5.SelectedTextColor = System.Drawing.Color.White
        Me.chip5.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chip5.Size = New System.Drawing.Size(103, 29)
        Me.chip5.TabIndex = 11
        Me.chip5.Text = "Ambient"
        Me.chip5.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.chip5.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chip5.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chip5.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblBass
        '
        Me.lblBass.AnimationColor = System.Drawing.Color.Empty
        Me.lblBass.BackGradientColor = System.Drawing.Color.Empty
        Me.lblBass.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblBass.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblBass.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblBass.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblBass.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.lblBass.GlowColor = System.Drawing.Color.Empty
        Me.lblBass.HighlightColor = System.Drawing.Color.Empty
        Me.lblBass.LineColor = System.Drawing.Color.Empty
        Me.lblBass.LineGradientColor = System.Drawing.Color.Empty
        Me.lblBass.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblBass.Location = New System.Drawing.Point(17, 213)
        Me.lblBass.Name = "lblBass"
        Me.lblBass.OutlineColor = System.Drawing.Color.Empty
        Me.lblBass.ShadowColor = System.Drawing.Color.Empty
        Me.lblBass.Size = New System.Drawing.Size(214, 23)
        Me.lblBass.TabIndex = 12
        Me.lblBass.Text = "Bass boost"
        Me.lblBass.TextGradientColor = System.Drawing.Color.Empty
        Me.lblBass.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBass.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblBass.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBass.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'swBass
        '
        Me.swBass.BorderColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.swBass.Checked = True
        Me.swBass.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.swBass.GlowColor = System.Drawing.Color.Empty
        Me.swBass.LabelColor = System.Drawing.Color.Empty
        Me.swBass.Location = New System.Drawing.Point(291, 213)
        Me.swBass.Name = "swBass"
        Me.swBass.Size = New System.Drawing.Size(43, 23)
        Me.swBass.TabIndex = 13
        Me.swBass.TextColor = System.Drawing.Color.White
        Me.swBass.ThumbColorOff = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.swBass.ThumbColorOn = System.Drawing.Color.Empty
        Me.swBass.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.swBass.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.swBass.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.swBass.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.swBass.TrackColorOff = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.swBass.TrackColorOn = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        '
        'cardVol
        '
        Me.cardVol.AccentColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardVol.BackColor = System.Drawing.Color.Transparent
        Me.cardVol.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.cardVol.BorderRadius = 16
        Me.cardVol.Controls.Add(Me.lblVolT)
        Me.cardVol.Controls.Add(Me.gaugeVol)
        Me.cardVol.FillColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(18, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cardVol.FillGradientColor = System.Drawing.Color.Empty
        Me.cardVol.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.cardVol.HeaderFont = Nothing
        Me.cardVol.HeaderImage = Nothing
        Me.cardVol.HeaderTextColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.cardVol.Location = New System.Drawing.Point(689, 10)
        Me.cardVol.Name = "cardVol"
        Me.cardVol.Padding = New System.Windows.Forms.Padding(7)
        Me.cardVol.PatternColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.cardVol.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardVol.Size = New System.Drawing.Size(240, 227)
        Me.cardVol.TabIndex = 3
        '
        'lblVolT
        '
        Me.lblVolT.AnimationColor = System.Drawing.Color.Empty
        Me.lblVolT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblVolT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblVolT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblVolT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblVolT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblVolT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.lblVolT.GlowColor = System.Drawing.Color.Empty
        Me.lblVolT.HighlightColor = System.Drawing.Color.Empty
        Me.lblVolT.LineColor = System.Drawing.Color.Empty
        Me.lblVolT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblVolT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblVolT.Location = New System.Drawing.Point(17, 12)
        Me.lblVolT.Name = "lblVolT"
        Me.lblVolT.OutlineColor = System.Drawing.Color.Empty
        Me.lblVolT.ShadowColor = System.Drawing.Color.Empty
        Me.lblVolT.Size = New System.Drawing.Size(171, 23)
        Me.lblVolT.TabIndex = 0
        Me.lblVolT.Text = "Volume"
        Me.lblVolT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblVolT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblVolT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblVolT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblVolT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'gaugeVol
        '
        Me.gaugeVol.BackColor = System.Drawing.Color.Transparent
        Me.gaugeVol.Caption = "master"
        Me.gaugeVol.CaptionFont = Nothing
        Me.gaugeVol.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.gaugeVol.ForeColor = System.Drawing.Color.White
        Me.gaugeVol.Interactive = True
        Me.gaugeVol.Location = New System.Drawing.Point(43, 40)
        Me.gaugeVol.Name = "gaugeVol"
        Me.gaugeVol.SecondaryColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.gaugeVol.Size = New System.Drawing.Size(154, 156)
        Me.gaugeVol.Suffix = " %"
        Me.gaugeVol.TabIndex = 1
        Me.gaugeVol.Thickness = 12
        Me.gaugeVol.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.gaugeVol.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.gaugeVol.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gaugeVol.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.gaugeVol.TrackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.gaugeVol.Value = 72.0!
        Me.gaugeVol.ValueColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.gaugeVol.ValueFont = Nothing
        '
        'cardDl
        '
        Me.cardDl.AccentColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cardDl.BackColor = System.Drawing.Color.Transparent
        Me.cardDl.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.cardDl.BorderRadius = 16
        Me.cardDl.Controls.Add(Me.lblDlT)
        Me.cardDl.Controls.Add(Me.sepDl)
        Me.cardDl.Controls.Add(Me.lblDl0)
        Me.cardDl.Controls.Add(Me.pbDl0)
        Me.cardDl.Controls.Add(Me.lblDl1)
        Me.cardDl.Controls.Add(Me.pbDl1)
        Me.cardDl.Controls.Add(Me.lblDl2)
        Me.cardDl.Controls.Add(Me.pbDl2)
        Me.cardDl.Controls.Add(Me.lblDl3)
        Me.cardDl.Controls.Add(Me.pbDl3)
        Me.cardDl.Controls.Add(Me.btnAdd)
        Me.cardDl.FillColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(18, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.cardDl.FillGradientColor = System.Drawing.Color.Empty
        Me.cardDl.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.cardDl.HeaderFont = Nothing
        Me.cardDl.HeaderImage = Nothing
        Me.cardDl.HeaderTextColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.cardDl.Location = New System.Drawing.Point(689, 251)
        Me.cardDl.Name = "cardDl"
        Me.cardDl.Padding = New System.Windows.Forms.Padding(7)
        Me.cardDl.PatternColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.cardDl.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.cardDl.Size = New System.Drawing.Size(240, 288)
        Me.cardDl.TabIndex = 4
        '
        'lblDlT
        '
        Me.lblDlT.AnimationColor = System.Drawing.Color.Empty
        Me.lblDlT.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDlT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDlT.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDlT.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDlT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblDlT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.lblDlT.GlowColor = System.Drawing.Color.Empty
        Me.lblDlT.HighlightColor = System.Drawing.Color.Empty
        Me.lblDlT.LineColor = System.Drawing.Color.Empty
        Me.lblDlT.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDlT.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDlT.Location = New System.Drawing.Point(17, 12)
        Me.lblDlT.Name = "lblDlT"
        Me.lblDlT.OutlineColor = System.Drawing.Color.Empty
        Me.lblDlT.ShadowColor = System.Drawing.Color.Empty
        Me.lblDlT.Size = New System.Drawing.Size(171, 23)
        Me.lblDlT.TabIndex = 0
        Me.lblDlT.Text = "Downloads"
        Me.lblDlT.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDlT.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDlT.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDlT.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDlT.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'sepDl
        '
        Me.sepDl.BackColor = System.Drawing.Color.Transparent
        Me.sepDl.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.sepDl.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.sepDl.HoverColor = System.Drawing.Color.Empty
        Me.sepDl.Location = New System.Drawing.Point(15, 42)
        Me.sepDl.Name = "sepDl"
        Me.sepDl.OrnamentColor = System.Drawing.Color.Empty
        Me.sepDl.Size = New System.Drawing.Size(209, 9)
        Me.sepDl.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepDl.TabIndex = 1
        Me.sepDl.TabStop = False
        Me.sepDl.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.sepDl.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.sepDl.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sepDl.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblDl0
        '
        Me.lblDl0.AnimationColor = System.Drawing.Color.Empty
        Me.lblDl0.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDl0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDl0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDl0.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDl0.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblDl0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.lblDl0.GlowColor = System.Drawing.Color.Empty
        Me.lblDl0.HighlightColor = System.Drawing.Color.Empty
        Me.lblDl0.LineColor = System.Drawing.Color.Empty
        Me.lblDl0.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDl0.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDl0.Location = New System.Drawing.Point(17, 54)
        Me.lblDl0.Name = "lblDl0"
        Me.lblDl0.OutlineColor = System.Drawing.Color.Empty
        Me.lblDl0.ShadowColor = System.Drawing.Color.Empty
        Me.lblDl0.Size = New System.Drawing.Size(206, 17)
        Me.lblDl0.TabIndex = 2
        Me.lblDl0.Text = "Neon Skies"
        Me.lblDl0.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDl0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDl0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDl0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDl0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pbDl0
        '
        Me.pbDl0.BackColor = System.Drawing.Color.Transparent
        Me.pbDl0.BarColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbDl0.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.pbDl0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pbDl0.BorderRadius = 8
        Me.pbDl0.BufferColor = System.Drawing.Color.Empty
        Me.pbDl0.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pbDl0.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pbDl0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pbDl0.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pbDl0.Location = New System.Drawing.Point(17, 75)
        Me.pbDl0.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbDl0.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pbDl0.Name = "pbDl0"
        Me.pbDl0.Shimmer = True
        Me.pbDl0.Size = New System.Drawing.Size(206, 14)
        Me.pbDl0.TabIndex = 3
        Me.pbDl0.TextColorOnBar = System.Drawing.Color.White
        Me.pbDl0.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pbDl0.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pbDl0.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pbDl0.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbDl0.TrackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbDl0.Value = 92.0!
        '
        'lblDl1
        '
        Me.lblDl1.AnimationColor = System.Drawing.Color.Empty
        Me.lblDl1.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDl1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDl1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDl1.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDl1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblDl1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.lblDl1.GlowColor = System.Drawing.Color.Empty
        Me.lblDl1.HighlightColor = System.Drawing.Color.Empty
        Me.lblDl1.LineColor = System.Drawing.Color.Empty
        Me.lblDl1.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDl1.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDl1.Location = New System.Drawing.Point(17, 104)
        Me.lblDl1.Name = "lblDl1"
        Me.lblDl1.OutlineColor = System.Drawing.Color.Empty
        Me.lblDl1.ShadowColor = System.Drawing.Color.Empty
        Me.lblDl1.Size = New System.Drawing.Size(206, 17)
        Me.lblDl1.TabIndex = 4
        Me.lblDl1.Text = "Afterglow"
        Me.lblDl1.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDl1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDl1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDl1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDl1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pbDl1
        '
        Me.pbDl1.BackColor = System.Drawing.Color.Transparent
        Me.pbDl1.BarColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbDl1.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.pbDl1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pbDl1.BorderRadius = 8
        Me.pbDl1.BufferColor = System.Drawing.Color.Empty
        Me.pbDl1.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pbDl1.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pbDl1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pbDl1.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pbDl1.Location = New System.Drawing.Point(17, 125)
        Me.pbDl1.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbDl1.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pbDl1.Name = "pbDl1"
        Me.pbDl1.Shimmer = True
        Me.pbDl1.Size = New System.Drawing.Size(206, 14)
        Me.pbDl1.TabIndex = 5
        Me.pbDl1.TextColorOnBar = System.Drawing.Color.White
        Me.pbDl1.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pbDl1.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pbDl1.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pbDl1.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbDl1.TrackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbDl1.Value = 64.0!
        '
        'lblDl2
        '
        Me.lblDl2.AnimationColor = System.Drawing.Color.Empty
        Me.lblDl2.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDl2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDl2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDl2.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDl2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblDl2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.lblDl2.GlowColor = System.Drawing.Color.Empty
        Me.lblDl2.HighlightColor = System.Drawing.Color.Empty
        Me.lblDl2.LineColor = System.Drawing.Color.Empty
        Me.lblDl2.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDl2.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDl2.Location = New System.Drawing.Point(17, 154)
        Me.lblDl2.Name = "lblDl2"
        Me.lblDl2.OutlineColor = System.Drawing.Color.Empty
        Me.lblDl2.ShadowColor = System.Drawing.Color.Empty
        Me.lblDl2.Size = New System.Drawing.Size(206, 17)
        Me.lblDl2.TabIndex = 6
        Me.lblDl2.Text = "City Lights"
        Me.lblDl2.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDl2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDl2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDl2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDl2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pbDl2
        '
        Me.pbDl2.BackColor = System.Drawing.Color.Transparent
        Me.pbDl2.BarColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbDl2.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.pbDl2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pbDl2.BorderRadius = 8
        Me.pbDl2.BufferColor = System.Drawing.Color.Empty
        Me.pbDl2.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pbDl2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pbDl2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pbDl2.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pbDl2.Location = New System.Drawing.Point(17, 175)
        Me.pbDl2.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbDl2.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pbDl2.Name = "pbDl2"
        Me.pbDl2.Shimmer = True
        Me.pbDl2.Size = New System.Drawing.Size(206, 14)
        Me.pbDl2.TabIndex = 7
        Me.pbDl2.TextColorOnBar = System.Drawing.Color.White
        Me.pbDl2.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pbDl2.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pbDl2.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pbDl2.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbDl2.TrackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbDl2.Value = 38.0!
        '
        'lblDl3
        '
        Me.lblDl3.AnimationColor = System.Drawing.Color.Empty
        Me.lblDl3.BackGradientColor = System.Drawing.Color.Empty
        Me.lblDl3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblDl3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblDl3.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblDl3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblDl3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.lblDl3.GlowColor = System.Drawing.Color.Empty
        Me.lblDl3.HighlightColor = System.Drawing.Color.Empty
        Me.lblDl3.LineColor = System.Drawing.Color.Empty
        Me.lblDl3.LineGradientColor = System.Drawing.Color.Empty
        Me.lblDl3.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblDl3.Location = New System.Drawing.Point(17, 205)
        Me.lblDl3.Name = "lblDl3"
        Me.lblDl3.OutlineColor = System.Drawing.Color.Empty
        Me.lblDl3.ShadowColor = System.Drawing.Color.Empty
        Me.lblDl3.Size = New System.Drawing.Size(206, 17)
        Me.lblDl3.TabIndex = 8
        Me.lblDl3.Text = "Blue Hour"
        Me.lblDl3.TextGradientColor = System.Drawing.Color.Empty
        Me.lblDl3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDl3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDl3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDl3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'pbDl3
        '
        Me.pbDl3.BackColor = System.Drawing.Color.Transparent
        Me.pbDl3.BarColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbDl3.BarGradientColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.pbDl3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pbDl3.BorderRadius = 8
        Me.pbDl3.BufferColor = System.Drawing.Color.Empty
        Me.pbDl3.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.pbDl3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.pbDl3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.pbDl3.HighColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pbDl3.Location = New System.Drawing.Point(17, 225)
        Me.pbDl3.LowColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbDl3.MidColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pbDl3.Name = "pbDl3"
        Me.pbDl3.Shimmer = True
        Me.pbDl3.Size = New System.Drawing.Size(206, 14)
        Me.pbDl3.TabIndex = 9
        Me.pbDl3.TextColorOnBar = System.Drawing.Color.White
        Me.pbDl3.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pbDl3.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.pbDl3.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pbDl3.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pbDl3.TrackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pbDl3.Value = 15.0!
        '
        'btnAdd
        '
        Me.btnAdd.BackColor = System.Drawing.Color.Transparent
        Me.btnAdd.BorderColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnAdd.BorderRadius = 12
        Me.btnAdd.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.btnAdd.DisabledFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnAdd.DisabledTextColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnAdd.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.btnAdd.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.btnAdd.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnAdd.ForeColor = System.Drawing.Color.White
        Me.btnAdd.HoverColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(175, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.btnAdd.HoverColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.btnAdd.HoverTextColor = System.Drawing.Color.Empty
        Me.btnAdd.Location = New System.Drawing.Point(17, 246)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.PressedColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.btnAdd.PressedColor2 = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(115, Byte), Integer))
        Me.btnAdd.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnAdd.Size = New System.Drawing.Size(209, 33)
        Me.btnAdd.TabIndex = 10
        Me.btnAdd.Text = "Add to library"
        Me.btnAdd.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnAdd.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.btnAdd.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnAdd.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'lblFoot
        '
        Me.lblFoot.AnimationColor = System.Drawing.Color.Empty
        Me.lblFoot.BackGradientColor = System.Drawing.Color.Empty
        Me.lblFoot.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.lblFoot.ClickAnimation.Color = System.Drawing.Color.Empty
        Me.lblFoot.DisabledForeColor = System.Drawing.Color.Empty
        Me.lblFoot.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblFoot.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.lblFoot.GlowColor = System.Drawing.Color.Empty
        Me.lblFoot.HighlightColor = System.Drawing.Color.Empty
        Me.lblFoot.LineColor = System.Drawing.Color.Empty
        Me.lblFoot.LineGradientColor = System.Drawing.Color.Empty
        Me.lblFoot.LinkHoverColor = System.Drawing.Color.Empty
        Me.lblFoot.Location = New System.Drawing.Point(14, 551)
        Me.lblFoot.Name = "lblFoot"
        Me.lblFoot.OutlineColor = System.Drawing.Color.Empty
        Me.lblFoot.ShadowColor = System.Drawing.Color.Empty
        Me.lblFoot.Size = New System.Drawing.Size(915, 17)
        Me.lblFoot.TabIndex = 5
        Me.lblFoot.Text = "Designed with monstermcGui"
        Me.lblFoot.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblFoot.TextGradientColor = System.Drawing.Color.Empty
        Me.lblFoot.ToolTipStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblFoot.ToolTipStyle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblFoot.ToolTipStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblFoot.ToolTipStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        '
        'FormSunsetStudio
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(943, 607)
        Me.Controls.Add(Me.MFormThemePlus1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormSunsetStudio"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sunset Studio"
        Me.MFormThemePlus1.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.cardPlayer.ResumeLayout(False)
        Me.cardEq.ResumeLayout(False)
        Me.cardMood.ResumeLayout(False)
        Me.cardVol.ResumeLayout(False)
        Me.cardDl.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents MFormThemePlus1 As monstermcGuiDll.MFormThemePlus
    Friend WithEvents pnlRoot As monstermcGuiDll.MContainer
    Friend WithEvents cardPlayer As monstermcGuiDll.MContainer
    Friend WithEvents lblNP As monstermcGuiDll.MLabel
    Friend WithEvents gaugeTrack As monstermcGuiDll.MRadialGauge
    Friend WithEvents lblSong As monstermcGuiDll.MLabel
    Friend WithEvents lblArtist As monstermcGuiDll.MLabel
    Friend WithEvents rateSong As monstermcGuiDll.MRatingStar
    Friend WithEvents tbSeek As monstermcGuiDll.MTrackBar
    Friend WithEvents lblT1 As monstermcGuiDll.MLabel
    Friend WithEvents lblT2 As monstermcGuiDll.MLabel
    Friend WithEvents btnPlay As monstermcGuiDll.MCircleButton
    Friend WithEvents btnPrev As monstermcGuiDll.MGradientButton
    Friend WithEvents btnNext As monstermcGuiDll.MGradientButton
    Friend WithEvents lblPlayFoot As monstermcGuiDll.MLabel
    Friend WithEvents cardEq As monstermcGuiDll.MContainer
    Friend WithEvents lblEqT As monstermcGuiDll.MLabel
    Friend WithEvents swEq As monstermcGuiDll.MToggleSwitch
    Friend WithEvents sepEq As monstermcGuiDll.MHSeparator
    Friend WithEvents tbBand0 As monstermcGuiDll.MTrackBar
    Friend WithEvents lblBand0 As monstermcGuiDll.MLabel
    Friend WithEvents tbBand1 As monstermcGuiDll.MTrackBar
    Friend WithEvents lblBand1 As monstermcGuiDll.MLabel
    Friend WithEvents tbBand2 As monstermcGuiDll.MTrackBar
    Friend WithEvents lblBand2 As monstermcGuiDll.MLabel
    Friend WithEvents tbBand3 As monstermcGuiDll.MTrackBar
    Friend WithEvents lblBand3 As monstermcGuiDll.MLabel
    Friend WithEvents tbBand4 As monstermcGuiDll.MTrackBar
    Friend WithEvents lblBand4 As monstermcGuiDll.MLabel
    Friend WithEvents tbBand5 As monstermcGuiDll.MTrackBar
    Friend WithEvents lblBand5 As monstermcGuiDll.MLabel
    Friend WithEvents tbBand6 As monstermcGuiDll.MTrackBar
    Friend WithEvents lblBand6 As monstermcGuiDll.MLabel
    Friend WithEvents cardMood As monstermcGuiDll.MContainer
    Friend WithEvents lblMoodT As monstermcGuiDll.MLabel
    Friend WithEvents sepMood As monstermcGuiDll.MHSeparator
    Friend WithEvents rdoMode0 As monstermcGuiDll.MGradientRadioButton
    Friend WithEvents rdoMode1 As monstermcGuiDll.MGradientRadioButton
    Friend WithEvents rdoMode2 As monstermcGuiDll.MGradientRadioButton
    Friend WithEvents lblGenre As monstermcGuiDll.MLabel
    Friend WithEvents chip0 As monstermcGuiDll.MChip
    Friend WithEvents chip1 As monstermcGuiDll.MChip
    Friend WithEvents chip2 As monstermcGuiDll.MChip
    Friend WithEvents chip3 As monstermcGuiDll.MChip
    Friend WithEvents chip4 As monstermcGuiDll.MChip
    Friend WithEvents chip5 As monstermcGuiDll.MChip
    Friend WithEvents lblBass As monstermcGuiDll.MLabel
    Friend WithEvents swBass As monstermcGuiDll.MToggleSwitch
    Friend WithEvents cardVol As monstermcGuiDll.MContainer
    Friend WithEvents lblVolT As monstermcGuiDll.MLabel
    Friend WithEvents gaugeVol As monstermcGuiDll.MRadialGauge
    Friend WithEvents cardDl As monstermcGuiDll.MContainer
    Friend WithEvents lblDlT As monstermcGuiDll.MLabel
    Friend WithEvents sepDl As monstermcGuiDll.MHSeparator
    Friend WithEvents lblDl0 As monstermcGuiDll.MLabel
    Friend WithEvents pbDl0 As monstermcGuiDll.MProgressBar
    Friend WithEvents lblDl1 As monstermcGuiDll.MLabel
    Friend WithEvents pbDl1 As monstermcGuiDll.MProgressBar
    Friend WithEvents lblDl2 As monstermcGuiDll.MLabel
    Friend WithEvents pbDl2 As monstermcGuiDll.MProgressBar
    Friend WithEvents lblDl3 As monstermcGuiDll.MLabel
    Friend WithEvents pbDl3 As monstermcGuiDll.MProgressBar
    Friend WithEvents btnAdd As monstermcGuiDll.MGradientButton
    Friend WithEvents lblFoot As monstermcGuiDll.MLabel
End Class