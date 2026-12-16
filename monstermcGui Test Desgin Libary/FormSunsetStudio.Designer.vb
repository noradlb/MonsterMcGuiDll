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
        Me.components = New System.ComponentModel.Container()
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
        Me.MFormThemePlus1.Controls.Add(Me.pnlRoot)
        Me.MFormThemePlus1.Animate = True
        Me.MFormThemePlus1.BackColor = System.Drawing.Color.FromArgb(26, 10, 36)
        Me.MFormThemePlus1.Caption = "monstermcGui  |  Sunset Studio"
        Me.MFormThemePlus1.CornerRadius = 10
        Me.MFormThemePlus1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MFormThemePlus1.DoubleClickMaximize = False
        Me.MFormThemePlus1.FramePadding = 14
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
        Me.MFormThemePlus1.Size = New System.Drawing.Size(1100, 700)
        Me.MFormThemePlus1.TabIndex = 0
        Me.MFormThemePlus1.ThemeChildren = False
        Me.MFormThemePlus1.ThemeStyle = monstermcGuiDll.MFormThemeStyle.Sunset
        '
        'pnlRoot
        '
        Me.pnlRoot.Controls.Add(Me.cardPlayer)
        Me.pnlRoot.Controls.Add(Me.cardEq)
        Me.pnlRoot.Controls.Add(Me.cardMood)
        Me.pnlRoot.Controls.Add(Me.cardVol)
        Me.pnlRoot.Controls.Add(Me.cardDl)
        Me.pnlRoot.Controls.Add(Me.lblFoot)
        Me.pnlRoot.BorderRadius = 0
        Me.pnlRoot.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRoot.FillColor = System.Drawing.Color.Transparent
        Me.pnlRoot.Location = New System.Drawing.Point(0, 0)
        Me.pnlRoot.Name = "pnlRoot"
        Me.pnlRoot.Size = New System.Drawing.Size(1100, 700)
        Me.pnlRoot.TabIndex = 0
        '
        'cardPlayer
        '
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
        Me.cardPlayer.BorderColor = System.Drawing.Color.FromArgb(70, 255, 150, 120)
        Me.cardPlayer.BorderRadius = 16
        Me.cardPlayer.FillColor = System.Drawing.Color.FromArgb(70, 52, 18, 52)
        Me.cardPlayer.Location = New System.Drawing.Point(16, 12)
        Me.cardPlayer.Name = "cardPlayer"
        Me.cardPlayer.Size = New System.Drawing.Size(340, 610)
        Me.cardPlayer.TabIndex = 0
        '
        'lblNP
        '
        Me.lblNP.AutoSize = False
        Me.lblNP.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblNP.ForeColor = System.Drawing.Color.FromArgb(205, 160, 170)
        Me.lblNP.Location = New System.Drawing.Point(20, 14)
        Me.lblNP.Name = "lblNP"
        Me.lblNP.Size = New System.Drawing.Size(300, 20)
        Me.lblNP.TabIndex = 0
        Me.lblNP.Text = "NOW PLAYING"
        Me.lblNP.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'gaugeTrack
        '
        Me.gaugeTrack.Caption = "of 3:48"
        Me.gaugeTrack.ForeColor = System.Drawing.Color.White
        Me.gaugeTrack.Location = New System.Drawing.Point(60, 40)
        Me.gaugeTrack.Maximum = 100
        Me.gaugeTrack.Minimum = 0
        Me.gaugeTrack.Name = "gaugeTrack"
        Me.gaugeTrack.RoundCaps = True
        Me.gaugeTrack.SecondaryColor = System.Drawing.Color.FromArgb(255, 70, 140)
        Me.gaugeTrack.ShowBackground = False
        Me.gaugeTrack.ShowGlow = True
        Me.gaugeTrack.ShowTrack = True
        Me.gaugeTrack.Size = New System.Drawing.Size(220, 220)
        Me.gaugeTrack.Suffix = " %"
        Me.gaugeTrack.TabIndex = 1
        Me.gaugeTrack.Thickness = 16
        Me.gaugeTrack.TrackColor = System.Drawing.Color.FromArgb(70, 30, 80)
        Me.gaugeTrack.Value = 62
        Me.gaugeTrack.ValueColor = System.Drawing.Color.FromArgb(255, 140, 80)
        '
        'lblSong
        '
        Me.lblSong.AutoSize = False
        Me.lblSong.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold)
        Me.lblSong.ForeColor = System.Drawing.Color.FromArgb(255, 244, 236)
        Me.lblSong.Location = New System.Drawing.Point(20, 272)
        Me.lblSong.Name = "lblSong"
        Me.lblSong.Size = New System.Drawing.Size(300, 34)
        Me.lblSong.TabIndex = 2
        Me.lblSong.Text = "Midnight Drive"
        Me.lblSong.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblArtist
        '
        Me.lblArtist.AutoSize = False
        Me.lblArtist.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblArtist.ForeColor = System.Drawing.Color.FromArgb(205, 160, 170)
        Me.lblArtist.Location = New System.Drawing.Point(20, 304)
        Me.lblArtist.Name = "lblArtist"
        Me.lblArtist.Size = New System.Drawing.Size(300, 22)
        Me.lblArtist.TabIndex = 3
        Me.lblArtist.Text = "Luna Vega  -  Neon Skies"
        Me.lblArtist.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'rateSong
        '
        Me.rateSong.EmptyColor = System.Drawing.Color.FromArgb(90, 50, 100)
        Me.rateSong.FilledColor = System.Drawing.Color.FromArgb(255, 200, 70)
        Me.rateSong.Location = New System.Drawing.Point(90, 334)
        Me.rateSong.MaximumStars = 5
        Me.rateSong.Name = "rateSong"
        Me.rateSong.ShowBorder = False
        Me.rateSong.Size = New System.Drawing.Size(160, 28)
        Me.rateSong.StarSize = 22
        Me.rateSong.TabIndex = 4
        Me.rateSong.Value = 4
        '
        'tbSeek
        '
        Me.tbSeek.AccentColor = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.tbSeek.FillColor = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.tbSeek.FillColor2 = System.Drawing.Color.FromArgb(255, 70, 140)
        Me.tbSeek.Location = New System.Drawing.Point(24, 380)
        Me.tbSeek.Maximum = 100
        Me.tbSeek.Minimum = 0
        Me.tbSeek.Name = "tbSeek"
        Me.tbSeek.Size = New System.Drawing.Size(292, 34)
        Me.tbSeek.TabIndex = 5
        Me.tbSeek.ThumbColor = System.Drawing.Color.White
        Me.tbSeek.TrackColor = System.Drawing.Color.FromArgb(70, 30, 80)
        Me.tbSeek.Value = 62
        '
        'lblT1
        '
        Me.lblT1.AutoSize = False
        Me.lblT1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblT1.ForeColor = System.Drawing.Color.FromArgb(205, 160, 170)
        Me.lblT1.Location = New System.Drawing.Point(24, 414)
        Me.lblT1.Name = "lblT1"
        Me.lblT1.Size = New System.Drawing.Size(80, 20)
        Me.lblT1.TabIndex = 6
        Me.lblT1.Text = "2:21"
        Me.lblT1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblT2
        '
        Me.lblT2.AutoSize = False
        Me.lblT2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblT2.ForeColor = System.Drawing.Color.FromArgb(205, 160, 170)
        Me.lblT2.Location = New System.Drawing.Point(236, 414)
        Me.lblT2.Name = "lblT2"
        Me.lblT2.Size = New System.Drawing.Size(80, 20)
        Me.lblT2.TabIndex = 7
        Me.lblT2.Text = "3:48"
        Me.lblT2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'btnPlay
        '
        Me.btnPlay.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold)
        Me.btnPlay.ForeColor = System.Drawing.Color.White
        Me.btnPlay.Location = New System.Drawing.Point(124, 450)
        Me.btnPlay.Name = "btnPlay"
        Me.btnPlay.PlaceholderColor = System.Drawing.Color.FromArgb(96, 40, 120)
        Me.btnPlay.RingColor = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.btnPlay.RingColor2 = System.Drawing.Color.FromArgb(255, 70, 140)
        Me.btnPlay.RingThickness = 4
        Me.btnPlay.Size = New System.Drawing.Size(92, 92)
        Me.btnPlay.TabIndex = 8
        Me.btnPlay.Text = ">"
        '
        'btnPrev
        '
        Me.btnPrev.BorderRadius = 12
        Me.btnPrev.FillColor = System.Drawing.Color.FromArgb(70, 36, 92)
        Me.btnPrev.FillColor2 = System.Drawing.Color.FromArgb(46, 20, 68)
        Me.btnPrev.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnPrev.ForeColor = System.Drawing.Color.White
        Me.btnPrev.HoverColor = System.Drawing.Color.FromArgb(100, 52, 130)
        Me.btnPrev.HoverColor2 = System.Drawing.Color.FromArgb(70, 34, 98)
        Me.btnPrev.Location = New System.Drawing.Point(28, 470)
        Me.btnPrev.Name = "btnPrev"
        Me.btnPrev.PressedColor = System.Drawing.Color.FromArgb(40, 18, 60)
        Me.btnPrev.PressedColor2 = System.Drawing.Color.FromArgb(30, 12, 48)
        Me.btnPrev.Size = New System.Drawing.Size(72, 52)
        Me.btnPrev.TabIndex = 9
        Me.btnPrev.Text = "Prev"
        '
        'btnNext
        '
        Me.btnNext.BorderRadius = 12
        Me.btnNext.FillColor = System.Drawing.Color.FromArgb(70, 36, 92)
        Me.btnNext.FillColor2 = System.Drawing.Color.FromArgb(46, 20, 68)
        Me.btnNext.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnNext.ForeColor = System.Drawing.Color.White
        Me.btnNext.HoverColor = System.Drawing.Color.FromArgb(100, 52, 130)
        Me.btnNext.HoverColor2 = System.Drawing.Color.FromArgb(70, 34, 98)
        Me.btnNext.Location = New System.Drawing.Point(240, 470)
        Me.btnNext.Name = "btnNext"
        Me.btnNext.PressedColor = System.Drawing.Color.FromArgb(40, 18, 60)
        Me.btnNext.PressedColor2 = System.Drawing.Color.FromArgb(30, 12, 48)
        Me.btnNext.Size = New System.Drawing.Size(72, 52)
        Me.btnNext.TabIndex = 10
        Me.btnNext.Text = "Next"
        '
        'lblPlayFoot
        '
        Me.lblPlayFoot.AutoSize = False
        Me.lblPlayFoot.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPlayFoot.ForeColor = System.Drawing.Color.FromArgb(205, 160, 170)
        Me.lblPlayFoot.Location = New System.Drawing.Point(20, 560)
        Me.lblPlayFoot.Name = "lblPlayFoot"
        Me.lblPlayFoot.Size = New System.Drawing.Size(300, 22)
        Me.lblPlayFoot.TabIndex = 11
        Me.lblPlayFoot.Text = "Lossless  -  48 kHz  -  24 bit"
        Me.lblPlayFoot.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cardEq
        '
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
        Me.cardEq.BorderColor = System.Drawing.Color.FromArgb(70, 255, 150, 120)
        Me.cardEq.BorderRadius = 16
        Me.cardEq.FillColor = System.Drawing.Color.FromArgb(70, 52, 18, 52)
        Me.cardEq.Location = New System.Drawing.Point(372, 12)
        Me.cardEq.Name = "cardEq"
        Me.cardEq.Size = New System.Drawing.Size(416, 300)
        Me.cardEq.TabIndex = 1
        '
        'lblEqT
        '
        Me.lblEqT.AutoSize = False
        Me.lblEqT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblEqT.ForeColor = System.Drawing.Color.FromArgb(255, 244, 236)
        Me.lblEqT.Location = New System.Drawing.Point(20, 14)
        Me.lblEqT.Name = "lblEqT"
        Me.lblEqT.Size = New System.Drawing.Size(260, 26)
        Me.lblEqT.TabIndex = 0
        Me.lblEqT.Text = "Equalizer"
        Me.lblEqT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swEq
        '
        Me.swEq.Checked = True
        Me.swEq.Location = New System.Drawing.Point(340, 16)
        Me.swEq.Name = "swEq"
        Me.swEq.Size = New System.Drawing.Size(50, 26)
        Me.swEq.TabIndex = 1
        Me.swEq.TrackColorOff = System.Drawing.Color.FromArgb(60, 66, 118)
        Me.swEq.TrackColorOn = System.Drawing.Color.FromArgb(255, 140, 80)
        '
        'sepEq
        '
        Me.sepEq.Location = New System.Drawing.Point(18, 48)
        Me.sepEq.Name = "sepEq"
        Me.sepEq.Size = New System.Drawing.Size(380, 10)
        Me.sepEq.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepEq.TabIndex = 2
        '
        'tbBand0
        '
        Me.tbBand0.AccentColor = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.tbBand0.FillColor = System.Drawing.Color.FromArgb(255, 70, 140)
        Me.tbBand0.FillColor2 = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.tbBand0.Location = New System.Drawing.Point(22, 62)
        Me.tbBand0.Maximum = 100
        Me.tbBand0.Minimum = 0
        Me.tbBand0.Name = "tbBand0"
        Me.tbBand0.Orientation = System.Windows.Forms.Orientation.Vertical
        Me.tbBand0.Size = New System.Drawing.Size(40, 190)
        Me.tbBand0.TabIndex = 3
        Me.tbBand0.ThumbColor = System.Drawing.Color.White
        Me.tbBand0.TrackColor = System.Drawing.Color.FromArgb(70, 30, 80)
        Me.tbBand0.Value = 70
        '
        'lblBand0
        '
        Me.lblBand0.AutoSize = False
        Me.lblBand0.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBand0.ForeColor = System.Drawing.Color.FromArgb(205, 160, 170)
        Me.lblBand0.Location = New System.Drawing.Point(16, 258)
        Me.lblBand0.Name = "lblBand0"
        Me.lblBand0.Size = New System.Drawing.Size(52, 20)
        Me.lblBand0.TabIndex = 4
        Me.lblBand0.Text = "60"
        Me.lblBand0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'tbBand1
        '
        Me.tbBand1.AccentColor = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.tbBand1.FillColor = System.Drawing.Color.FromArgb(255, 70, 140)
        Me.tbBand1.FillColor2 = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.tbBand1.Location = New System.Drawing.Point(77, 62)
        Me.tbBand1.Maximum = 100
        Me.tbBand1.Minimum = 0
        Me.tbBand1.Name = "tbBand1"
        Me.tbBand1.Orientation = System.Windows.Forms.Orientation.Vertical
        Me.tbBand1.Size = New System.Drawing.Size(40, 190)
        Me.tbBand1.TabIndex = 5
        Me.tbBand1.ThumbColor = System.Drawing.Color.White
        Me.tbBand1.TrackColor = System.Drawing.Color.FromArgb(70, 30, 80)
        Me.tbBand1.Value = 55
        '
        'lblBand1
        '
        Me.lblBand1.AutoSize = False
        Me.lblBand1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBand1.ForeColor = System.Drawing.Color.FromArgb(205, 160, 170)
        Me.lblBand1.Location = New System.Drawing.Point(71, 258)
        Me.lblBand1.Name = "lblBand1"
        Me.lblBand1.Size = New System.Drawing.Size(52, 20)
        Me.lblBand1.TabIndex = 6
        Me.lblBand1.Text = "170"
        Me.lblBand1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'tbBand2
        '
        Me.tbBand2.AccentColor = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.tbBand2.FillColor = System.Drawing.Color.FromArgb(255, 70, 140)
        Me.tbBand2.FillColor2 = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.tbBand2.Location = New System.Drawing.Point(132, 62)
        Me.tbBand2.Maximum = 100
        Me.tbBand2.Minimum = 0
        Me.tbBand2.Name = "tbBand2"
        Me.tbBand2.Orientation = System.Windows.Forms.Orientation.Vertical
        Me.tbBand2.Size = New System.Drawing.Size(40, 190)
        Me.tbBand2.TabIndex = 7
        Me.tbBand2.ThumbColor = System.Drawing.Color.White
        Me.tbBand2.TrackColor = System.Drawing.Color.FromArgb(70, 30, 80)
        Me.tbBand2.Value = 40
        '
        'lblBand2
        '
        Me.lblBand2.AutoSize = False
        Me.lblBand2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBand2.ForeColor = System.Drawing.Color.FromArgb(205, 160, 170)
        Me.lblBand2.Location = New System.Drawing.Point(126, 258)
        Me.lblBand2.Name = "lblBand2"
        Me.lblBand2.Size = New System.Drawing.Size(52, 20)
        Me.lblBand2.TabIndex = 8
        Me.lblBand2.Text = "400"
        Me.lblBand2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'tbBand3
        '
        Me.tbBand3.AccentColor = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.tbBand3.FillColor = System.Drawing.Color.FromArgb(255, 70, 140)
        Me.tbBand3.FillColor2 = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.tbBand3.Location = New System.Drawing.Point(187, 62)
        Me.tbBand3.Maximum = 100
        Me.tbBand3.Minimum = 0
        Me.tbBand3.Name = "tbBand3"
        Me.tbBand3.Orientation = System.Windows.Forms.Orientation.Vertical
        Me.tbBand3.Size = New System.Drawing.Size(40, 190)
        Me.tbBand3.TabIndex = 9
        Me.tbBand3.ThumbColor = System.Drawing.Color.White
        Me.tbBand3.TrackColor = System.Drawing.Color.FromArgb(70, 30, 80)
        Me.tbBand3.Value = 60
        '
        'lblBand3
        '
        Me.lblBand3.AutoSize = False
        Me.lblBand3.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBand3.ForeColor = System.Drawing.Color.FromArgb(205, 160, 170)
        Me.lblBand3.Location = New System.Drawing.Point(181, 258)
        Me.lblBand3.Name = "lblBand3"
        Me.lblBand3.Size = New System.Drawing.Size(52, 20)
        Me.lblBand3.TabIndex = 10
        Me.lblBand3.Text = "1k"
        Me.lblBand3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'tbBand4
        '
        Me.tbBand4.AccentColor = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.tbBand4.FillColor = System.Drawing.Color.FromArgb(255, 70, 140)
        Me.tbBand4.FillColor2 = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.tbBand4.Location = New System.Drawing.Point(242, 62)
        Me.tbBand4.Maximum = 100
        Me.tbBand4.Minimum = 0
        Me.tbBand4.Name = "tbBand4"
        Me.tbBand4.Orientation = System.Windows.Forms.Orientation.Vertical
        Me.tbBand4.Size = New System.Drawing.Size(40, 190)
        Me.tbBand4.TabIndex = 11
        Me.tbBand4.ThumbColor = System.Drawing.Color.White
        Me.tbBand4.TrackColor = System.Drawing.Color.FromArgb(70, 30, 80)
        Me.tbBand4.Value = 75
        '
        'lblBand4
        '
        Me.lblBand4.AutoSize = False
        Me.lblBand4.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBand4.ForeColor = System.Drawing.Color.FromArgb(205, 160, 170)
        Me.lblBand4.Location = New System.Drawing.Point(236, 258)
        Me.lblBand4.Name = "lblBand4"
        Me.lblBand4.Size = New System.Drawing.Size(52, 20)
        Me.lblBand4.TabIndex = 12
        Me.lblBand4.Text = "3k"
        Me.lblBand4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'tbBand5
        '
        Me.tbBand5.AccentColor = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.tbBand5.FillColor = System.Drawing.Color.FromArgb(255, 70, 140)
        Me.tbBand5.FillColor2 = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.tbBand5.Location = New System.Drawing.Point(297, 62)
        Me.tbBand5.Maximum = 100
        Me.tbBand5.Minimum = 0
        Me.tbBand5.Name = "tbBand5"
        Me.tbBand5.Orientation = System.Windows.Forms.Orientation.Vertical
        Me.tbBand5.Size = New System.Drawing.Size(40, 190)
        Me.tbBand5.TabIndex = 13
        Me.tbBand5.ThumbColor = System.Drawing.Color.White
        Me.tbBand5.TrackColor = System.Drawing.Color.FromArgb(70, 30, 80)
        Me.tbBand5.Value = 50
        '
        'lblBand5
        '
        Me.lblBand5.AutoSize = False
        Me.lblBand5.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBand5.ForeColor = System.Drawing.Color.FromArgb(205, 160, 170)
        Me.lblBand5.Location = New System.Drawing.Point(291, 258)
        Me.lblBand5.Name = "lblBand5"
        Me.lblBand5.Size = New System.Drawing.Size(52, 20)
        Me.lblBand5.TabIndex = 14
        Me.lblBand5.Text = "8k"
        Me.lblBand5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'tbBand6
        '
        Me.tbBand6.AccentColor = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.tbBand6.FillColor = System.Drawing.Color.FromArgb(255, 70, 140)
        Me.tbBand6.FillColor2 = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.tbBand6.Location = New System.Drawing.Point(352, 62)
        Me.tbBand6.Maximum = 100
        Me.tbBand6.Minimum = 0
        Me.tbBand6.Name = "tbBand6"
        Me.tbBand6.Orientation = System.Windows.Forms.Orientation.Vertical
        Me.tbBand6.Size = New System.Drawing.Size(40, 190)
        Me.tbBand6.TabIndex = 15
        Me.tbBand6.ThumbColor = System.Drawing.Color.White
        Me.tbBand6.TrackColor = System.Drawing.Color.FromArgb(70, 30, 80)
        Me.tbBand6.Value = 65
        '
        'lblBand6
        '
        Me.lblBand6.AutoSize = False
        Me.lblBand6.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBand6.ForeColor = System.Drawing.Color.FromArgb(205, 160, 170)
        Me.lblBand6.Location = New System.Drawing.Point(346, 258)
        Me.lblBand6.Name = "lblBand6"
        Me.lblBand6.Size = New System.Drawing.Size(52, 20)
        Me.lblBand6.TabIndex = 16
        Me.lblBand6.Text = "16k"
        Me.lblBand6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cardMood
        '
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
        Me.cardMood.BorderColor = System.Drawing.Color.FromArgb(70, 255, 150, 120)
        Me.cardMood.BorderRadius = 16
        Me.cardMood.FillColor = System.Drawing.Color.FromArgb(70, 52, 18, 52)
        Me.cardMood.Location = New System.Drawing.Point(372, 328)
        Me.cardMood.Name = "cardMood"
        Me.cardMood.Size = New System.Drawing.Size(416, 294)
        Me.cardMood.TabIndex = 2
        '
        'lblMoodT
        '
        Me.lblMoodT.AutoSize = False
        Me.lblMoodT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblMoodT.ForeColor = System.Drawing.Color.FromArgb(255, 244, 236)
        Me.lblMoodT.Location = New System.Drawing.Point(20, 14)
        Me.lblMoodT.Name = "lblMoodT"
        Me.lblMoodT.Size = New System.Drawing.Size(260, 26)
        Me.lblMoodT.TabIndex = 0
        Me.lblMoodT.Text = "Sound mode"
        Me.lblMoodT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sepMood
        '
        Me.sepMood.Location = New System.Drawing.Point(18, 48)
        Me.sepMood.Name = "sepMood"
        Me.sepMood.Size = New System.Drawing.Size(380, 10)
        Me.sepMood.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepMood.TabIndex = 1
        '
        'rdoMode0
        '
        Me.rdoMode0.Checked = True
        Me.rdoMode0.EndColor = System.Drawing.Color.FromArgb(255, 70, 140)
        Me.rdoMode0.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.rdoMode0.ForeColor = System.Drawing.Color.White
        Me.rdoMode0.Location = New System.Drawing.Point(20, 64)
        Me.rdoMode0.Name = "rdoMode0"
        Me.rdoMode0.Size = New System.Drawing.Size(120, 40)
        Me.rdoMode0.StartColor = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.rdoMode0.TabIndex = 2
        Me.rdoMode0.Text = "Studio"
        '
        'rdoMode1
        '
        Me.rdoMode1.Checked = False
        Me.rdoMode1.EndColor = System.Drawing.Color.FromArgb(255, 70, 140)
        Me.rdoMode1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.rdoMode1.ForeColor = System.Drawing.Color.White
        Me.rdoMode1.Location = New System.Drawing.Point(150, 64)
        Me.rdoMode1.Name = "rdoMode1"
        Me.rdoMode1.Size = New System.Drawing.Size(120, 40)
        Me.rdoMode1.StartColor = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.rdoMode1.TabIndex = 3
        Me.rdoMode1.Text = "Live"
        '
        'rdoMode2
        '
        Me.rdoMode2.Checked = False
        Me.rdoMode2.EndColor = System.Drawing.Color.FromArgb(255, 70, 140)
        Me.rdoMode2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.rdoMode2.ForeColor = System.Drawing.Color.White
        Me.rdoMode2.Location = New System.Drawing.Point(280, 64)
        Me.rdoMode2.Name = "rdoMode2"
        Me.rdoMode2.Size = New System.Drawing.Size(120, 40)
        Me.rdoMode2.StartColor = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.rdoMode2.TabIndex = 4
        Me.rdoMode2.Text = "Chill"
        '
        'lblGenre
        '
        Me.lblGenre.AutoSize = False
        Me.lblGenre.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblGenre.ForeColor = System.Drawing.Color.FromArgb(205, 160, 170)
        Me.lblGenre.Location = New System.Drawing.Point(20, 122)
        Me.lblGenre.Name = "lblGenre"
        Me.lblGenre.Size = New System.Drawing.Size(300, 20)
        Me.lblGenre.TabIndex = 5
        Me.lblGenre.Text = "Genres"
        Me.lblGenre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'chip0
        '
        Me.chip0.BorderRadius = 17
        Me.chip0.Checkable = True
        Me.chip0.FillColor = System.Drawing.Color.FromArgb(70, 32, 90)
        Me.chip0.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chip0.ForeColor = System.Drawing.Color.White
        Me.chip0.HoverColor = System.Drawing.Color.FromArgb(96, 46, 120)
        Me.chip0.Location = New System.Drawing.Point(20, 148)
        Me.chip0.Name = "chip0"
        Me.chip0.PressedColor = System.Drawing.Color.FromArgb(50, 22, 66)
        Me.chip0.Selected = True
        Me.chip0.SelectedFillColor = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.chip0.SelectedTextColor = System.Drawing.Color.White
        Me.chip0.Size = New System.Drawing.Size(120, 34)
        Me.chip0.TabIndex = 6
        Me.chip0.Text = "Synthwave"
        '
        'chip1
        '
        Me.chip1.BorderRadius = 17
        Me.chip1.Checkable = True
        Me.chip1.FillColor = System.Drawing.Color.FromArgb(70, 32, 90)
        Me.chip1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chip1.ForeColor = System.Drawing.Color.White
        Me.chip1.HoverColor = System.Drawing.Color.FromArgb(96, 46, 120)
        Me.chip1.Location = New System.Drawing.Point(150, 148)
        Me.chip1.Name = "chip1"
        Me.chip1.PressedColor = System.Drawing.Color.FromArgb(50, 22, 66)
        Me.chip1.Selected = False
        Me.chip1.SelectedFillColor = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.chip1.SelectedTextColor = System.Drawing.Color.White
        Me.chip1.Size = New System.Drawing.Size(120, 34)
        Me.chip1.TabIndex = 7
        Me.chip1.Text = "Lo-fi"
        '
        'chip2
        '
        Me.chip2.BorderRadius = 17
        Me.chip2.Checkable = True
        Me.chip2.FillColor = System.Drawing.Color.FromArgb(70, 32, 90)
        Me.chip2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chip2.ForeColor = System.Drawing.Color.White
        Me.chip2.HoverColor = System.Drawing.Color.FromArgb(96, 46, 120)
        Me.chip2.Location = New System.Drawing.Point(280, 148)
        Me.chip2.Name = "chip2"
        Me.chip2.PressedColor = System.Drawing.Color.FromArgb(50, 22, 66)
        Me.chip2.Selected = False
        Me.chip2.SelectedFillColor = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.chip2.SelectedTextColor = System.Drawing.Color.White
        Me.chip2.Size = New System.Drawing.Size(120, 34)
        Me.chip2.TabIndex = 8
        Me.chip2.Text = "Jazz"
        '
        'chip3
        '
        Me.chip3.BorderRadius = 17
        Me.chip3.Checkable = True
        Me.chip3.FillColor = System.Drawing.Color.FromArgb(70, 32, 90)
        Me.chip3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chip3.ForeColor = System.Drawing.Color.White
        Me.chip3.HoverColor = System.Drawing.Color.FromArgb(96, 46, 120)
        Me.chip3.Location = New System.Drawing.Point(20, 192)
        Me.chip3.Name = "chip3"
        Me.chip3.PressedColor = System.Drawing.Color.FromArgb(50, 22, 66)
        Me.chip3.Selected = True
        Me.chip3.SelectedFillColor = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.chip3.SelectedTextColor = System.Drawing.Color.White
        Me.chip3.Size = New System.Drawing.Size(120, 34)
        Me.chip3.TabIndex = 9
        Me.chip3.Text = "Electronic"
        '
        'chip4
        '
        Me.chip4.BorderRadius = 17
        Me.chip4.Checkable = True
        Me.chip4.FillColor = System.Drawing.Color.FromArgb(70, 32, 90)
        Me.chip4.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chip4.ForeColor = System.Drawing.Color.White
        Me.chip4.HoverColor = System.Drawing.Color.FromArgb(96, 46, 120)
        Me.chip4.Location = New System.Drawing.Point(150, 192)
        Me.chip4.Name = "chip4"
        Me.chip4.PressedColor = System.Drawing.Color.FromArgb(50, 22, 66)
        Me.chip4.Selected = False
        Me.chip4.SelectedFillColor = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.chip4.SelectedTextColor = System.Drawing.Color.White
        Me.chip4.Size = New System.Drawing.Size(120, 34)
        Me.chip4.TabIndex = 10
        Me.chip4.Text = "Indie"
        '
        'chip5
        '
        Me.chip5.BorderRadius = 17
        Me.chip5.Checkable = True
        Me.chip5.FillColor = System.Drawing.Color.FromArgb(70, 32, 90)
        Me.chip5.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chip5.ForeColor = System.Drawing.Color.White
        Me.chip5.HoverColor = System.Drawing.Color.FromArgb(96, 46, 120)
        Me.chip5.Location = New System.Drawing.Point(280, 192)
        Me.chip5.Name = "chip5"
        Me.chip5.PressedColor = System.Drawing.Color.FromArgb(50, 22, 66)
        Me.chip5.Selected = False
        Me.chip5.SelectedFillColor = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.chip5.SelectedTextColor = System.Drawing.Color.White
        Me.chip5.Size = New System.Drawing.Size(120, 34)
        Me.chip5.TabIndex = 11
        Me.chip5.Text = "Ambient"
        '
        'lblBass
        '
        Me.lblBass.AutoSize = False
        Me.lblBass.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblBass.ForeColor = System.Drawing.Color.FromArgb(255, 244, 236)
        Me.lblBass.Location = New System.Drawing.Point(20, 246)
        Me.lblBass.Name = "lblBass"
        Me.lblBass.Size = New System.Drawing.Size(250, 26)
        Me.lblBass.TabIndex = 12
        Me.lblBass.Text = "Bass boost"
        Me.lblBass.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'swBass
        '
        Me.swBass.Checked = True
        Me.swBass.Location = New System.Drawing.Point(340, 246)
        Me.swBass.Name = "swBass"
        Me.swBass.Size = New System.Drawing.Size(50, 26)
        Me.swBass.TabIndex = 13
        Me.swBass.TrackColorOff = System.Drawing.Color.FromArgb(60, 66, 118)
        Me.swBass.TrackColorOn = System.Drawing.Color.FromArgb(255, 140, 80)
        '
        'cardVol
        '
        Me.cardVol.Controls.Add(Me.lblVolT)
        Me.cardVol.Controls.Add(Me.gaugeVol)
        Me.cardVol.BorderColor = System.Drawing.Color.FromArgb(70, 255, 150, 120)
        Me.cardVol.BorderRadius = 16
        Me.cardVol.FillColor = System.Drawing.Color.FromArgb(70, 52, 18, 52)
        Me.cardVol.Location = New System.Drawing.Point(804, 12)
        Me.cardVol.Name = "cardVol"
        Me.cardVol.Size = New System.Drawing.Size(280, 262)
        Me.cardVol.TabIndex = 3
        '
        'lblVolT
        '
        Me.lblVolT.AutoSize = False
        Me.lblVolT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblVolT.ForeColor = System.Drawing.Color.FromArgb(255, 244, 236)
        Me.lblVolT.Location = New System.Drawing.Point(20, 14)
        Me.lblVolT.Name = "lblVolT"
        Me.lblVolT.Size = New System.Drawing.Size(200, 26)
        Me.lblVolT.TabIndex = 0
        Me.lblVolT.Text = "Volume"
        Me.lblVolT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'gaugeVol
        '
        Me.gaugeVol.Caption = "master"
        Me.gaugeVol.ForeColor = System.Drawing.Color.White
        Me.gaugeVol.Interactive = True
        Me.gaugeVol.Location = New System.Drawing.Point(50, 46)
        Me.gaugeVol.Maximum = 100
        Me.gaugeVol.Minimum = 0
        Me.gaugeVol.Name = "gaugeVol"
        Me.gaugeVol.RoundCaps = True
        Me.gaugeVol.SecondaryColor = System.Drawing.Color.FromArgb(255, 70, 140)
        Me.gaugeVol.ShowBackground = False
        Me.gaugeVol.Size = New System.Drawing.Size(180, 180)
        Me.gaugeVol.Suffix = " %"
        Me.gaugeVol.TabIndex = 1
        Me.gaugeVol.Thickness = 12
        Me.gaugeVol.TrackColor = System.Drawing.Color.FromArgb(70, 30, 80)
        Me.gaugeVol.Value = 72
        Me.gaugeVol.ValueColor = System.Drawing.Color.FromArgb(255, 200, 70)
        '
        'cardDl
        '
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
        Me.cardDl.BorderColor = System.Drawing.Color.FromArgb(70, 255, 150, 120)
        Me.cardDl.BorderRadius = 16
        Me.cardDl.FillColor = System.Drawing.Color.FromArgb(70, 52, 18, 52)
        Me.cardDl.Location = New System.Drawing.Point(804, 290)
        Me.cardDl.Name = "cardDl"
        Me.cardDl.Size = New System.Drawing.Size(280, 332)
        Me.cardDl.TabIndex = 4
        '
        'lblDlT
        '
        Me.lblDlT.AutoSize = False
        Me.lblDlT.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblDlT.ForeColor = System.Drawing.Color.FromArgb(255, 244, 236)
        Me.lblDlT.Location = New System.Drawing.Point(20, 14)
        Me.lblDlT.Name = "lblDlT"
        Me.lblDlT.Size = New System.Drawing.Size(200, 26)
        Me.lblDlT.TabIndex = 0
        Me.lblDlT.Text = "Downloads"
        Me.lblDlT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sepDl
        '
        Me.sepDl.Location = New System.Drawing.Point(18, 48)
        Me.sepDl.Name = "sepDl"
        Me.sepDl.Size = New System.Drawing.Size(244, 10)
        Me.sepDl.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepDl.TabIndex = 1
        '
        'lblDl0
        '
        Me.lblDl0.AutoSize = False
        Me.lblDl0.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblDl0.ForeColor = System.Drawing.Color.FromArgb(255, 244, 236)
        Me.lblDl0.Location = New System.Drawing.Point(20, 62)
        Me.lblDl0.Name = "lblDl0"
        Me.lblDl0.Size = New System.Drawing.Size(240, 20)
        Me.lblDl0.TabIndex = 2
        Me.lblDl0.Text = "Neon Skies"
        Me.lblDl0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pbDl0
        '
        Me.pbDl0.BarColor = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.pbDl0.BarGradientColor = System.Drawing.Color.FromArgb(255, 70, 140)
        Me.pbDl0.BorderRadius = 8
        Me.pbDl0.Location = New System.Drawing.Point(20, 86)
        Me.pbDl0.Maximum = 100
        Me.pbDl0.Minimum = 0
        Me.pbDl0.Name = "pbDl0"
        Me.pbDl0.Shimmer = True
        Me.pbDl0.Size = New System.Drawing.Size(240, 16)
        Me.pbDl0.TabIndex = 3
        Me.pbDl0.TrackColor = System.Drawing.Color.FromArgb(70, 30, 80)
        Me.pbDl0.Value = 92
        '
        'lblDl1
        '
        Me.lblDl1.AutoSize = False
        Me.lblDl1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblDl1.ForeColor = System.Drawing.Color.FromArgb(255, 244, 236)
        Me.lblDl1.Location = New System.Drawing.Point(20, 120)
        Me.lblDl1.Name = "lblDl1"
        Me.lblDl1.Size = New System.Drawing.Size(240, 20)
        Me.lblDl1.TabIndex = 4
        Me.lblDl1.Text = "Afterglow"
        Me.lblDl1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pbDl1
        '
        Me.pbDl1.BarColor = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.pbDl1.BarGradientColor = System.Drawing.Color.FromArgb(255, 70, 140)
        Me.pbDl1.BorderRadius = 8
        Me.pbDl1.Location = New System.Drawing.Point(20, 144)
        Me.pbDl1.Maximum = 100
        Me.pbDl1.Minimum = 0
        Me.pbDl1.Name = "pbDl1"
        Me.pbDl1.Shimmer = True
        Me.pbDl1.Size = New System.Drawing.Size(240, 16)
        Me.pbDl1.TabIndex = 5
        Me.pbDl1.TrackColor = System.Drawing.Color.FromArgb(70, 30, 80)
        Me.pbDl1.Value = 64
        '
        'lblDl2
        '
        Me.lblDl2.AutoSize = False
        Me.lblDl2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblDl2.ForeColor = System.Drawing.Color.FromArgb(255, 244, 236)
        Me.lblDl2.Location = New System.Drawing.Point(20, 178)
        Me.lblDl2.Name = "lblDl2"
        Me.lblDl2.Size = New System.Drawing.Size(240, 20)
        Me.lblDl2.TabIndex = 6
        Me.lblDl2.Text = "City Lights"
        Me.lblDl2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pbDl2
        '
        Me.pbDl2.BarColor = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.pbDl2.BarGradientColor = System.Drawing.Color.FromArgb(255, 70, 140)
        Me.pbDl2.BorderRadius = 8
        Me.pbDl2.Location = New System.Drawing.Point(20, 202)
        Me.pbDl2.Maximum = 100
        Me.pbDl2.Minimum = 0
        Me.pbDl2.Name = "pbDl2"
        Me.pbDl2.Shimmer = True
        Me.pbDl2.Size = New System.Drawing.Size(240, 16)
        Me.pbDl2.TabIndex = 7
        Me.pbDl2.TrackColor = System.Drawing.Color.FromArgb(70, 30, 80)
        Me.pbDl2.Value = 38
        '
        'lblDl3
        '
        Me.lblDl3.AutoSize = False
        Me.lblDl3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblDl3.ForeColor = System.Drawing.Color.FromArgb(255, 244, 236)
        Me.lblDl3.Location = New System.Drawing.Point(20, 236)
        Me.lblDl3.Name = "lblDl3"
        Me.lblDl3.Size = New System.Drawing.Size(240, 20)
        Me.lblDl3.TabIndex = 8
        Me.lblDl3.Text = "Blue Hour"
        Me.lblDl3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pbDl3
        '
        Me.pbDl3.BarColor = System.Drawing.Color.FromArgb(255, 140, 80)
        Me.pbDl3.BarGradientColor = System.Drawing.Color.FromArgb(255, 70, 140)
        Me.pbDl3.BorderRadius = 8
        Me.pbDl3.Location = New System.Drawing.Point(20, 260)
        Me.pbDl3.Maximum = 100
        Me.pbDl3.Minimum = 0
        Me.pbDl3.Name = "pbDl3"
        Me.pbDl3.Shimmer = True
        Me.pbDl3.Size = New System.Drawing.Size(240, 16)
        Me.pbDl3.TabIndex = 9
        Me.pbDl3.TrackColor = System.Drawing.Color.FromArgb(70, 30, 80)
        Me.pbDl3.Value = 15
        '
        'btnAdd
        '
        Me.btnAdd.BorderRadius = 12
        Me.btnAdd.FillColor = System.Drawing.Color.FromArgb(255, 150, 70)
        Me.btnAdd.FillColor2 = System.Drawing.Color.FromArgb(255, 70, 140)
        Me.btnAdd.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnAdd.ForeColor = System.Drawing.Color.White
        Me.btnAdd.HoverColor = System.Drawing.Color.FromArgb(255, 175, 100)
        Me.btnAdd.HoverColor2 = System.Drawing.Color.FromArgb(255, 100, 165)
        Me.btnAdd.Location = New System.Drawing.Point(20, 284)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.PressedColor = System.Drawing.Color.FromArgb(225, 120, 50)
        Me.btnAdd.PressedColor2 = System.Drawing.Color.FromArgb(220, 50, 115)
        Me.btnAdd.Size = New System.Drawing.Size(244, 38)
        Me.btnAdd.TabIndex = 10
        Me.btnAdd.Text = "Add to library"
        '
        'lblFoot
        '
        Me.lblFoot.AutoSize = False
        Me.lblFoot.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblFoot.ForeColor = System.Drawing.Color.FromArgb(150, 110, 140)
        Me.lblFoot.Location = New System.Drawing.Point(16, 636)
        Me.lblFoot.Name = "lblFoot"
        Me.lblFoot.Size = New System.Drawing.Size(1068, 20)
        Me.lblFoot.TabIndex = 5
        Me.lblFoot.Text = "Designed with monstermcGui"
        Me.lblFoot.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'FormSunsetStudio
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(26, 10, 36)
        Me.ClientSize = New System.Drawing.Size(1100, 700)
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