' monstermcGui Test Desgin Libary - Design 01: "Aurora Sign In"
' Built only with monstermcGui controls. Add this file to a WinForms project that references monstermcGui.dll,
' together with an empty form class:   Public Class FormAuroraSignIn : End Class   (or just add a new form and replace its Designer file).

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormAuroraSignIn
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
        Me.lblTitle = New monstermcGuiDll.MLabel()
        Me.lblSubtitle = New monstermcGuiDll.MLabel()
        Me.cardMain = New monstermcGuiDll.MContainer()
        Me.txtUser = New monstermcGuiDll.MTextBox()
        Me.txtPass = New monstermcGuiDll.MTextBox()
        Me.chkRemember = New monstermcGuiDll.MCheckBox()
        Me.lnkForgot = New monstermcGuiDll.MLinkLabel()
        Me.btnSignIn = New monstermcGuiDll.MGradientButton()
        Me.sepOr = New monstermcGuiDll.MHSeparator()
        Me.btnTelegram = New monstermcGuiDll.MGradientButton()
        Me.btnGitHub = New monstermcGuiDll.MGradientButton()
        Me.lblNew = New monstermcGuiDll.MLabel()
        Me.lnkCreate = New monstermcGuiDll.MLinkLabel()
        Me.lblFooter = New monstermcGuiDll.MLabel()
        Me.MFormThemePlus1.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.cardMain.SuspendLayout()
        Me.SuspendLayout()
        '
        'MFormThemePlus1
        '
        Me.MFormThemePlus1.Animate = True
        Me.MFormThemePlus1.BackColor = System.Drawing.Color.FromArgb(14, 16, 44)
        Me.MFormThemePlus1.Caption = "monstermcGui  |  Sign in"
        Me.MFormThemePlus1.Controls.Add(Me.pnlRoot)
        Me.MFormThemePlus1.CornerRadius = 10
        Me.MFormThemePlus1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MFormThemePlus1.DoubleClickMaximize = False
        Me.MFormThemePlus1.FramePadding = 14
        Me.MFormThemePlus1.HeaderHeight = 46
        Me.MFormThemePlus1.Location = New System.Drawing.Point(0, 0)
        Me.MFormThemePlus1.Name = "MFormThemePlus1"
        Me.MFormThemePlus1.PlusStyle = monstermcGuiDll.MFormPlusStyle.Aurora
        Me.MFormThemePlus1.Resizable = False
        Me.MFormThemePlus1.RoundedWindow = True
        Me.MFormThemePlus1.ShowIcon = False
        Me.MFormThemePlus1.ShowIconSlot = False
        Me.MFormThemePlus1.ShowInnerPanel = False
        Me.MFormThemePlus1.ShowMaximizeButton = False
        Me.MFormThemePlus1.Size = New System.Drawing.Size(420, 600)
        Me.MFormThemePlus1.TabIndex = 0
        Me.MFormThemePlus1.ThemeChildren = False
        Me.MFormThemePlus1.ThemeStyle = monstermcGuiDll.MFormThemeStyle.Midnight
        '
        'pnlRoot
        '
        Me.pnlRoot.Controls.Add(Me.lblTitle)
        Me.pnlRoot.Controls.Add(Me.lblSubtitle)
        Me.pnlRoot.Controls.Add(Me.cardMain)
        Me.pnlRoot.Controls.Add(Me.lblNew)
        Me.pnlRoot.Controls.Add(Me.lnkCreate)
        Me.pnlRoot.Controls.Add(Me.lblFooter)
        Me.pnlRoot.BorderRadius = 0
        Me.pnlRoot.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRoot.FillColor = System.Drawing.Color.Transparent
        Me.pnlRoot.Location = New System.Drawing.Point(0, 0)
        Me.pnlRoot.Name = "pnlRoot"
        Me.pnlRoot.Size = New System.Drawing.Size(420, 600)
        Me.pnlRoot.TabIndex = 0
        '
        'lblTitle
        '
        Me.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblTitle.AutoSize = False
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(30, 10)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.ShadowColor = System.Drawing.Color.FromArgb(120, 70, 50, 200)
        Me.lblTitle.ShadowOffset = New System.Drawing.Point(0, 3)
        Me.lblTitle.Size = New System.Drawing.Size(360, 46)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Welcome back"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblSubtitle
        '
        Me.lblSubtitle.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblSubtitle.AutoSize = False
        Me.lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(170, 185, 230)
        Me.lblSubtitle.Location = New System.Drawing.Point(30, 56)
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.Size = New System.Drawing.Size(360, 24)
        Me.lblSubtitle.TabIndex = 1
        Me.lblSubtitle.Text = "Sign in to continue to your workspace"
        Me.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cardMain
        '
        Me.cardMain.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.cardMain.BorderColor = System.Drawing.Color.FromArgb(90, 150, 160, 255)
        Me.cardMain.BorderRadius = 16
        Me.cardMain.Controls.Add(Me.txtUser)
        Me.cardMain.Controls.Add(Me.txtPass)
        Me.cardMain.Controls.Add(Me.chkRemember)
        Me.cardMain.Controls.Add(Me.lnkForgot)
        Me.cardMain.Controls.Add(Me.btnSignIn)
        Me.cardMain.Controls.Add(Me.sepOr)
        Me.cardMain.Controls.Add(Me.btnTelegram)
        Me.cardMain.Controls.Add(Me.btnGitHub)
        Me.cardMain.FillColor = System.Drawing.Color.FromArgb(70, 12, 14, 40)
        Me.cardMain.Location = New System.Drawing.Point(30, 96)
        Me.cardMain.Name = "cardMain"
        Me.cardMain.ShowShadow = False
        Me.cardMain.Size = New System.Drawing.Size(360, 330)
        Me.cardMain.TabIndex = 2
        '
        'txtUser
        '
        Me.txtUser.CornerRadius = 10
        Me.txtUser.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtUser.LeftIcon = monstermcGuiDll.MTextIcon.User
        Me.txtUser.Location = New System.Drawing.Point(24, 24)
        Me.txtUser.Name = "txtUser"
        Me.txtUser.PlaceholderText = "Username or email"
        Me.txtUser.Preset = monstermcGuiDll.MTextBoxPreset.Dark
        Me.txtUser.Size = New System.Drawing.Size(312, 42)
        Me.txtUser.TabIndex = 0
        '
        'txtPass
        '
        Me.txtPass.CornerRadius = 10
        Me.txtPass.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtPass.LeftIcon = monstermcGuiDll.MTextIcon.Lock
        Me.txtPass.Location = New System.Drawing.Point(24, 78)
        Me.txtPass.Name = "txtPass"
        Me.txtPass.PlaceholderText = "Password"
        Me.txtPass.Preset = monstermcGuiDll.MTextBoxPreset.Dark
        Me.txtPass.ShowPasswordToggle = True
        Me.txtPass.Size = New System.Drawing.Size(312, 42)
        Me.txtPass.TabIndex = 1
        Me.txtPass.UseSystemPasswordChar = True
        '
        'chkRemember
        '
        Me.chkRemember.AutoSize = False
        Me.chkRemember.CheckedColor = System.Drawing.Color.FromArgb(120, 130, 255)
        Me.chkRemember.Checked = True
        Me.chkRemember.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chkRemember.ForeColor = System.Drawing.Color.FromArgb(205, 215, 245)
        Me.chkRemember.Location = New System.Drawing.Point(24, 134)
        Me.chkRemember.Name = "chkRemember"
        Me.chkRemember.Size = New System.Drawing.Size(160, 24)
        Me.chkRemember.TabIndex = 2
        Me.chkRemember.Text = "Remember me"
        '
        'lnkForgot
        '
        Me.lnkForgot.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lnkForgot.LinkColor = System.Drawing.Color.FromArgb(140, 160, 255)
        Me.lnkForgot.LinkHoverColor = System.Drawing.Color.White
        Me.lnkForgot.Location = New System.Drawing.Point(196, 134)
        Me.lnkForgot.Name = "lnkForgot"
        Me.lnkForgot.OpenUrlOnClick = False
        Me.lnkForgot.Size = New System.Drawing.Size(140, 24)
        Me.lnkForgot.TabIndex = 3
        Me.lnkForgot.Text = "Forgot password?"
        Me.lnkForgot.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lnkForgot.WholeTextLink = True
        '
        'btnSignIn
        '
        Me.btnSignIn.BorderRadius = 12
        Me.btnSignIn.FillColor = System.Drawing.Color.FromArgb(110, 140, 255)
        Me.btnSignIn.FillColor2 = System.Drawing.Color.FromArgb(170, 100, 255)
        Me.btnSignIn.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Bold)
        Me.btnSignIn.ForeColor = System.Drawing.Color.White
        Me.btnSignIn.HoverColor = System.Drawing.Color.FromArgb(140, 165, 255)
        Me.btnSignIn.HoverColor2 = System.Drawing.Color.FromArgb(195, 130, 255)
        Me.btnSignIn.Location = New System.Drawing.Point(24, 174)
        Me.btnSignIn.Name = "btnSignIn"
        Me.btnSignIn.PressedColor = System.Drawing.Color.FromArgb(80, 110, 225)
        Me.btnSignIn.PressedColor2 = System.Drawing.Color.FromArgb(135, 75, 225)
        Me.btnSignIn.Size = New System.Drawing.Size(312, 46)
        Me.btnSignIn.TabIndex = 4
        Me.btnSignIn.Text = "Sign in"
        '
        'sepOr
        '
        Me.sepOr.Location = New System.Drawing.Point(24, 238)
        Me.sepOr.Name = "sepOr"
        Me.sepOr.Size = New System.Drawing.Size(312, 24)
        Me.sepOr.Style = monstermcGuiDll.MSeparatorStyle.Fade
        Me.sepOr.TabIndex = 5
        Me.sepOr.Text = "or continue with"
        Me.sepOr.TextAlign = monstermcGuiDll.MSeparatorAlign.Center
        '
        'btnTelegram
        '
        Me.btnTelegram.BorderRadius = 10
        Me.btnTelegram.FillColor = System.Drawing.Color.FromArgb(46, 120, 190)
        Me.btnTelegram.FillColor2 = System.Drawing.Color.FromArgb(34, 80, 150)
        Me.btnTelegram.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnTelegram.ForeColor = System.Drawing.Color.White
        Me.btnTelegram.HoverColor = System.Drawing.Color.FromArgb(70, 150, 225)
        Me.btnTelegram.HoverColor2 = System.Drawing.Color.FromArgb(48, 104, 185)
        Me.btnTelegram.Location = New System.Drawing.Point(24, 274)
        Me.btnTelegram.Name = "btnTelegram"
        Me.btnTelegram.Size = New System.Drawing.Size(150, 38)
        Me.btnTelegram.TabIndex = 6
        Me.btnTelegram.Text = "Telegram"
        '
        'btnGitHub
        '
        Me.btnGitHub.BorderRadius = 10
        Me.btnGitHub.FillColor = System.Drawing.Color.FromArgb(70, 76, 110)
        Me.btnGitHub.FillColor2 = System.Drawing.Color.FromArgb(40, 44, 72)
        Me.btnGitHub.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnGitHub.ForeColor = System.Drawing.Color.White
        Me.btnGitHub.HoverColor = System.Drawing.Color.FromArgb(100, 108, 150)
        Me.btnGitHub.HoverColor2 = System.Drawing.Color.FromArgb(58, 64, 100)
        Me.btnGitHub.Location = New System.Drawing.Point(186, 274)
        Me.btnGitHub.Name = "btnGitHub"
        Me.btnGitHub.Size = New System.Drawing.Size(150, 38)
        Me.btnGitHub.TabIndex = 7
        Me.btnGitHub.Text = "GitHub"
        '
        'lblNew
        '
        Me.lblNew.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblNew.AutoSize = False
        Me.lblNew.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblNew.ForeColor = System.Drawing.Color.FromArgb(170, 185, 230)
        Me.lblNew.Location = New System.Drawing.Point(80, 446)
        Me.lblNew.Name = "lblNew"
        Me.lblNew.Size = New System.Drawing.Size(130, 26)
        Me.lblNew.TabIndex = 3
        Me.lblNew.Text = "New here?"
        Me.lblNew.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lnkCreate
        '
        Me.lnkCreate.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lnkCreate.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lnkCreate.LinkColor = System.Drawing.Color.FromArgb(140, 160, 255)
        Me.lnkCreate.LinkHoverColor = System.Drawing.Color.White
        Me.lnkCreate.Location = New System.Drawing.Point(214, 446)
        Me.lnkCreate.Name = "lnkCreate"
        Me.lnkCreate.OpenUrlOnClick = False
        Me.lnkCreate.Size = New System.Drawing.Size(130, 26)
        Me.lnkCreate.TabIndex = 4
        Me.lnkCreate.Text = "Create an account"
        Me.lnkCreate.WholeTextLink = True
        '
        'lblFooter
        '
        Me.lblFooter.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblFooter.AutoSize = False
        Me.lblFooter.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblFooter.ForeColor = System.Drawing.Color.FromArgb(120, 135, 185)
        Me.lblFooter.Location = New System.Drawing.Point(30, 498)
        Me.lblFooter.Name = "lblFooter"
        Me.lblFooter.Size = New System.Drawing.Size(360, 22)
        Me.lblFooter.TabIndex = 5
        Me.lblFooter.Text = "Designed with monstermcGui"
        Me.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'FormAuroraSignIn
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(14, 16, 44)
        Me.ClientSize = New System.Drawing.Size(420, 600)
        Me.Controls.Add(Me.MFormThemePlus1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormAuroraSignIn"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Aurora Sign In"
        Me.MFormThemePlus1.ResumeLayout(False)
        Me.pnlRoot.ResumeLayout(False)
        Me.cardMain.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents MFormThemePlus1 As monstermcGuiDll.MFormThemePlus
    Friend WithEvents pnlRoot As monstermcGuiDll.MContainer
    Friend WithEvents lblTitle As monstermcGuiDll.MLabel
    Friend WithEvents lblSubtitle As monstermcGuiDll.MLabel
    Friend WithEvents cardMain As monstermcGuiDll.MContainer
    Friend WithEvents txtUser As monstermcGuiDll.MTextBox
    Friend WithEvents txtPass As monstermcGuiDll.MTextBox
    Friend WithEvents chkRemember As monstermcGuiDll.MCheckBox
    Friend WithEvents lnkForgot As monstermcGuiDll.MLinkLabel
    Friend WithEvents btnSignIn As monstermcGuiDll.MGradientButton
    Friend WithEvents sepOr As monstermcGuiDll.MHSeparator
    Friend WithEvents btnTelegram As monstermcGuiDll.MGradientButton
    Friend WithEvents btnGitHub As monstermcGuiDll.MGradientButton
    Friend WithEvents lblNew As monstermcGuiDll.MLabel
    Friend WithEvents lnkCreate As monstermcGuiDll.MLinkLabel
    Friend WithEvents lblFooter As monstermcGuiDll.MLabel
End Class