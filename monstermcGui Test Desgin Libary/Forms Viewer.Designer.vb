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
        Me.lblFooter = New monstermcGuiDll.MLabel()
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
        Me.shadow = New monstermcGuiDll.MShadowForm(Me.components)
        Me.resizer = New monstermcGuiDll.MResizeForm(Me.components)
        Me.dragger = New monstermcGuiDll.MDragControl(Me.components)
        Me.closer = New monstermcGuiDll.MCloseForm(Me.components)
        Me.hero.SuspendLayout()
        Me.hero.BorderRadius = 0
        Me.hero.StartColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.hero.EndColor = System.Drawing.Color.FromArgb(147, 51, 234)
        Me.hero.GradientAngle = 35
        Me.hero.Location = New System.Drawing.Point(0, 0)
        Me.hero.Size = New System.Drawing.Size(1180, 170)
        Me.hero.Name = "hero"
        Me.logoBadge.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.logoBadge.ForeColor = System.Drawing.Color.White
        Me.logoBadge.Location = New System.Drawing.Point(28, 24)
        Me.logoBadge.Size = New System.Drawing.Size(56, 56)
        Me.logoBadge.PlaceholderColor = System.Drawing.Color.FromArgb(40, 255, 255, 255)
        Me.logoBadge.RingColor = System.Drawing.Color.White
        Me.logoBadge.RingColor2 = System.Drawing.Color.FromArgb(160, 255, 255, 255)
        Me.logoBadge.RingThickness = 2
        Me.logoBadge.Text = "M"
        Me.logoBadge.Name = "logoBadge"
        Me.lblHeroTitle.AutoSize = False
        Me.lblHeroTitle.Text = "monstermcGui"
        Me.lblHeroTitle.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeroTitle.ForeColor = System.Drawing.Color.White
        Me.lblHeroTitle.Location = New System.Drawing.Point(96, 20)
        Me.lblHeroTitle.Size = New System.Drawing.Size(420, 34)
        Me.lblHeroTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblHeroTitle.Name = "lblHeroTitle"
        Me.lblHeroTag.AutoSize = False
        Me.lblHeroTag.Text = "The complete WinForms UI toolkit — gradients, glass panels, smooth animations and more"
        Me.lblHeroTag.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblHeroTag.ForeColor = System.Drawing.Color.FromArgb(210, 255, 255, 255)
        Me.lblHeroTag.Location = New System.Drawing.Point(97, 56)
        Me.lblHeroTag.Size = New System.Drawing.Size(560, 20)
        Me.lblHeroTag.Name = "lblHeroTag"
        Me.chipStat1.BorderRadius = 9
        Me.chipStat1.Text = "20+ Demo Apps"
        Me.chipStat1.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.chipStat1.Size = New System.Drawing.Size(137, 28)
        Me.chipStat1.Location = New System.Drawing.Point(96, 92)
        Me.chipStat1.Selected = True
        Me.chipStat1.SelectedFillColor = System.Drawing.Color.FromArgb(35, 255, 255, 255)
        Me.chipStat1.SelectedTextColor = System.Drawing.Color.White
        Me.chipStat1.Name = "chipStat1"
        Me.chipStat2.BorderRadius = 9
        Me.chipStat2.Text = "Frameless Windows"
        Me.chipStat2.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.chipStat2.Size = New System.Drawing.Size(165, 28)
        Me.chipStat2.Location = New System.Drawing.Point(243, 92)
        Me.chipStat2.Selected = True
        Me.chipStat2.SelectedFillColor = System.Drawing.Color.FromArgb(35, 255, 255, 255)
        Me.chipStat2.SelectedTextColor = System.Drawing.Color.White
        Me.chipStat2.Name = "chipStat2"
        Me.chipStat3.BorderRadius = 9
        Me.chipStat3.Text = "Built-in Animations"
        Me.chipStat3.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.chipStat3.Size = New System.Drawing.Size(179, 28)
        Me.chipStat3.Location = New System.Drawing.Point(418, 92)
        Me.chipStat3.Selected = True
        Me.chipStat3.SelectedFillColor = System.Drawing.Color.FromArgb(35, 255, 255, 255)
        Me.chipStat3.SelectedTextColor = System.Drawing.Color.White
        Me.chipStat3.Name = "chipStat3"
        Me.ButtonForms_Viewer.BorderRadius = 14
        Me.ButtonForms_Viewer.FillColor = System.Drawing.Color.White
        Me.ButtonForms_Viewer.FillColor2 = System.Drawing.Color.FromArgb(240, 240, 255)
        Me.ButtonForms_Viewer.GradientAngle = 90
        Me.ButtonForms_Viewer.HoverColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.ButtonForms_Viewer.HoverColor2 = System.Drawing.Color.FromArgb(147, 51, 234)
        Me.ButtonForms_Viewer.HoverTextColor = System.Drawing.Color.White
        Me.ButtonForms_Viewer.ForeColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.ButtonForms_Viewer.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonForms_Viewer.Text = "📨  Join on Telegram" & vbCrLf & "@MONSTERMC"
        Me.ButtonForms_Viewer.Location = New System.Drawing.Point(936, 50)
        Me.ButtonForms_Viewer.Size = New System.Drawing.Size(212, 68)
        Me.ButtonForms_Viewer.Name = "ButtonForms_Viewer"
        Me.ctlBox.BoxStyle = monstermcGuiDll.MControlBoxStyle.Circles
        Me.ctlBox.ShowMaximize = False
        Me.ctlBox.Location = New System.Drawing.Point(1024, 16)
        Me.ctlBox.Size = New System.Drawing.Size(130, 32)
        Me.ctlBox.Name = "ctlBox"
        Me.hero.Controls.Add(Me.logoBadge)
        Me.hero.Controls.Add(Me.lblHeroTitle)
        Me.hero.Controls.Add(Me.lblHeroTag)
        Me.hero.Controls.Add(Me.chipStat1)
        Me.hero.Controls.Add(Me.chipStat2)
        Me.hero.Controls.Add(Me.chipStat3)
        Me.hero.Controls.Add(Me.ButtonForms_Viewer)
        Me.hero.Controls.Add(Me.ctlBox)
        Me.hero.ResumeLayout(False)
        Me.lblSection.AutoSize = False
        Me.lblSection.Text = "Explore the Library"
        Me.lblSection.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblSection.ForeColor = System.Drawing.Color.FromArgb(240, 241, 245)
        Me.lblSection.Location = New System.Drawing.Point(28, 188)
        Me.lblSection.Size = New System.Drawing.Size(400, 28)
        Me.lblSection.Name = "lblSection"
        Me.lblSectionSub.AutoSize = False
        Me.lblSectionSub.Text = "Click any demo below to launch it instantly"
        Me.lblSectionSub.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSectionSub.ForeColor = System.Drawing.Color.FromArgb(165, 168, 180)
        Me.lblSectionSub.Location = New System.Drawing.Point(28, 218)
        Me.lblSectionSub.Size = New System.Drawing.Size(400, 20)
        Me.lblSectionSub.Name = "lblSectionSub"
        Me.ButtonAccountingDashboardForm.BorderRadius = 14
        Me.ButtonAccountingDashboardForm.FillColor = System.Drawing.Color.FromArgb(16, 122, 78)
        Me.ButtonAccountingDashboardForm.FillColor2 = System.Drawing.Color.FromArgb(5, 150, 105)
        Me.ButtonAccountingDashboardForm.GradientAngle = 125
        Me.ButtonAccountingDashboardForm.HoverColor = System.Drawing.Color.FromArgb(51, 157, 113)
        Me.ButtonAccountingDashboardForm.HoverColor2 = System.Drawing.Color.FromArgb(40, 185, 140)
        Me.ButtonAccountingDashboardForm.ForeColor = System.Drawing.Color.White
        Me.ButtonAccountingDashboardForm.HoverTextColor = System.Drawing.Color.White
        Me.ButtonAccountingDashboardForm.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonAccountingDashboardForm.Text = "💰" & vbCrLf & "Accounting Dashboard"
        Me.ButtonAccountingDashboardForm.Location = New System.Drawing.Point(28, 250)
        Me.ButtonAccountingDashboardForm.Size = New System.Drawing.Size(216, 100)
        Me.ButtonAccountingDashboardForm.Name = "ButtonAccountingDashboardForm"
        Me.buttonFormAuroraSignIn.BorderRadius = 14
        Me.buttonFormAuroraSignIn.FillColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.buttonFormAuroraSignIn.FillColor2 = System.Drawing.Color.FromArgb(147, 51, 234)
        Me.buttonFormAuroraSignIn.GradientAngle = 125
        Me.buttonFormAuroraSignIn.HoverColor = System.Drawing.Color.FromArgb(114, 105, 255)
        Me.buttonFormAuroraSignIn.HoverColor2 = System.Drawing.Color.FromArgb(182, 86, 255)
        Me.buttonFormAuroraSignIn.ForeColor = System.Drawing.Color.White
        Me.buttonFormAuroraSignIn.HoverTextColor = System.Drawing.Color.White
        Me.buttonFormAuroraSignIn.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.buttonFormAuroraSignIn.Text = "🌌" & vbCrLf & "Aurora Sign-In"
        Me.buttonFormAuroraSignIn.Location = New System.Drawing.Point(258, 250)
        Me.buttonFormAuroraSignIn.Size = New System.Drawing.Size(216, 100)
        Me.buttonFormAuroraSignIn.Name = "buttonFormAuroraSignIn"
        Me.ButtonFormChatMessenger.BorderRadius = 14
        Me.ButtonFormChatMessenger.FillColor = System.Drawing.Color.FromArgb(0, 128, 105)
        Me.ButtonFormChatMessenger.FillColor2 = System.Drawing.Color.FromArgb(37, 211, 102)
        Me.ButtonFormChatMessenger.GradientAngle = 125
        Me.ButtonFormChatMessenger.HoverColor = System.Drawing.Color.FromArgb(35, 163, 140)
        Me.ButtonFormChatMessenger.HoverColor2 = System.Drawing.Color.FromArgb(72, 246, 137)
        Me.ButtonFormChatMessenger.ForeColor = System.Drawing.Color.White
        Me.ButtonFormChatMessenger.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormChatMessenger.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormChatMessenger.Text = "💬" & vbCrLf & "Chat Messenger"
        Me.ButtonFormChatMessenger.Location = New System.Drawing.Point(488, 250)
        Me.ButtonFormChatMessenger.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormChatMessenger.Name = "ButtonFormChatMessenger"
        Me.ButtonFormCleanPulse.BorderRadius = 14
        Me.ButtonFormCleanPulse.FillColor = System.Drawing.Color.FromArgb(2, 132, 199)
        Me.ButtonFormCleanPulse.FillColor2 = System.Drawing.Color.FromArgb(14, 165, 233)
        Me.ButtonFormCleanPulse.GradientAngle = 125
        Me.ButtonFormCleanPulse.HoverColor = System.Drawing.Color.FromArgb(37, 167, 234)
        Me.ButtonFormCleanPulse.HoverColor2 = System.Drawing.Color.FromArgb(49, 200, 255)
        Me.ButtonFormCleanPulse.ForeColor = System.Drawing.Color.White
        Me.ButtonFormCleanPulse.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormCleanPulse.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormCleanPulse.Text = "🧹" & vbCrLf & "Clean Pulse"
        Me.ButtonFormCleanPulse.Location = New System.Drawing.Point(718, 250)
        Me.ButtonFormCleanPulse.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormCleanPulse.Name = "ButtonFormCleanPulse"
        Me.ButtonFormNovaBrowser.BorderRadius = 14
        Me.ButtonFormNovaBrowser.FillColor = System.Drawing.Color.FromArgb(37, 99, 235)
        Me.ButtonFormNovaBrowser.FillColor2 = System.Drawing.Color.FromArgb(99, 102, 241)
        Me.ButtonFormNovaBrowser.GradientAngle = 125
        Me.ButtonFormNovaBrowser.HoverColor = System.Drawing.Color.FromArgb(72, 134, 255)
        Me.ButtonFormNovaBrowser.HoverColor2 = System.Drawing.Color.FromArgb(134, 137, 255)
        Me.ButtonFormNovaBrowser.ForeColor = System.Drawing.Color.White
        Me.ButtonFormNovaBrowser.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormNovaBrowser.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormNovaBrowser.Text = "🌐" & vbCrLf & "Nova Browser"
        Me.ButtonFormNovaBrowser.Location = New System.Drawing.Point(948, 250)
        Me.ButtonFormNovaBrowser.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormNovaBrowser.Name = "ButtonFormNovaBrowser"
        Me.ButtonFormNetTools.BorderRadius = 14
        Me.ButtonFormNetTools.FillColor = System.Drawing.Color.FromArgb(71, 85, 105)
        Me.ButtonFormNetTools.FillColor2 = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.ButtonFormNetTools.GradientAngle = 125
        Me.ButtonFormNetTools.HoverColor = System.Drawing.Color.FromArgb(106, 120, 140)
        Me.ButtonFormNetTools.HoverColor2 = System.Drawing.Color.FromArgb(135, 151, 174)
        Me.ButtonFormNetTools.ForeColor = System.Drawing.Color.White
        Me.ButtonFormNetTools.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormNetTools.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormNetTools.Text = "🛠" & vbCrLf & "Net Tools"
        Me.ButtonFormNetTools.Location = New System.Drawing.Point(28, 366)
        Me.ButtonFormNetTools.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormNetTools.Name = "ButtonFormNetTools"
        Me.ButtonFormLuminaWalls.BorderRadius = 14
        Me.ButtonFormLuminaWalls.FillColor = System.Drawing.Color.FromArgb(219, 39, 119)
        Me.ButtonFormLuminaWalls.FillColor2 = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.ButtonFormLuminaWalls.GradientAngle = 125
        Me.ButtonFormLuminaWalls.HoverColor = System.Drawing.Color.FromArgb(254, 74, 154)
        Me.ButtonFormLuminaWalls.HoverColor2 = System.Drawing.Color.FromArgb(255, 107, 188)
        Me.ButtonFormLuminaWalls.ForeColor = System.Drawing.Color.White
        Me.ButtonFormLuminaWalls.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormLuminaWalls.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormLuminaWalls.Text = "🖼" & vbCrLf & "Lumina Walls"
        Me.ButtonFormLuminaWalls.Location = New System.Drawing.Point(258, 366)
        Me.ButtonFormLuminaWalls.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormLuminaWalls.Name = "ButtonFormLuminaWalls"
        Me.ButtonFormLinkForge.BorderRadius = 14
        Me.ButtonFormLinkForge.FillColor = System.Drawing.Color.FromArgb(217, 119, 6)
        Me.ButtonFormLinkForge.FillColor2 = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.ButtonFormLinkForge.GradientAngle = 125
        Me.ButtonFormLinkForge.HoverColor = System.Drawing.Color.FromArgb(252, 154, 41)
        Me.ButtonFormLinkForge.HoverColor2 = System.Drawing.Color.FromArgb(255, 193, 46)
        Me.ButtonFormLinkForge.ForeColor = System.Drawing.Color.White
        Me.ButtonFormLinkForge.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormLinkForge.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormLinkForge.Text = "🔗" & vbCrLf & "Link Forge"
        Me.ButtonFormLinkForge.Location = New System.Drawing.Point(488, 366)
        Me.ButtonFormLinkForge.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormLinkForge.Name = "ButtonFormLinkForge"
        Me.ButtonFormRemoteAdminTool.BorderRadius = 14
        Me.ButtonFormRemoteAdminTool.FillColor = System.Drawing.Color.FromArgb(127, 29, 29)
        Me.ButtonFormRemoteAdminTool.FillColor2 = System.Drawing.Color.FromArgb(185, 28, 28)
        Me.ButtonFormRemoteAdminTool.GradientAngle = 125
        Me.ButtonFormRemoteAdminTool.HoverColor = System.Drawing.Color.FromArgb(162, 64, 64)
        Me.ButtonFormRemoteAdminTool.HoverColor2 = System.Drawing.Color.FromArgb(220, 63, 63)
        Me.ButtonFormRemoteAdminTool.ForeColor = System.Drawing.Color.White
        Me.ButtonFormRemoteAdminTool.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormRemoteAdminTool.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormRemoteAdminTool.Text = "🖥" & vbCrLf & "Remote Admin Tool"
        Me.ButtonFormRemoteAdminTool.Location = New System.Drawing.Point(718, 366)
        Me.ButtonFormRemoteAdminTool.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormRemoteAdminTool.Name = "ButtonFormRemoteAdminTool"
        Me.ButtonFormPulseChat.BorderRadius = 14
        Me.ButtonFormPulseChat.FillColor = System.Drawing.Color.FromArgb(190, 24, 93)
        Me.ButtonFormPulseChat.FillColor2 = System.Drawing.Color.FromArgb(236, 72, 153)
        Me.ButtonFormPulseChat.GradientAngle = 125
        Me.ButtonFormPulseChat.HoverColor = System.Drawing.Color.FromArgb(225, 59, 128)
        Me.ButtonFormPulseChat.HoverColor2 = System.Drawing.Color.FromArgb(255, 107, 188)
        Me.ButtonFormPulseChat.ForeColor = System.Drawing.Color.White
        Me.ButtonFormPulseChat.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormPulseChat.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormPulseChat.Text = "💓" & vbCrLf & "Pulse Chat"
        Me.ButtonFormPulseChat.Location = New System.Drawing.Point(948, 366)
        Me.ButtonFormPulseChat.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormPulseChat.Name = "ButtonFormPulseChat"
        Me.ButtonFormPrismShowcase.BorderRadius = 14
        Me.ButtonFormPrismShowcase.FillColor = System.Drawing.Color.FromArgb(147, 51, 234)
        Me.ButtonFormPrismShowcase.FillColor2 = System.Drawing.Color.FromArgb(217, 70, 239)
        Me.ButtonFormPrismShowcase.GradientAngle = 125
        Me.ButtonFormPrismShowcase.HoverColor = System.Drawing.Color.FromArgb(182, 86, 255)
        Me.ButtonFormPrismShowcase.HoverColor2 = System.Drawing.Color.FromArgb(252, 105, 255)
        Me.ButtonFormPrismShowcase.ForeColor = System.Drawing.Color.White
        Me.ButtonFormPrismShowcase.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormPrismShowcase.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormPrismShowcase.Text = "🔺" & vbCrLf & "Prism Showcase"
        Me.ButtonFormPrismShowcase.Location = New System.Drawing.Point(28, 482)
        Me.ButtonFormPrismShowcase.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormPrismShowcase.Name = "ButtonFormPrismShowcase"
        Me.ButtonFormNovaDashboard.BorderRadius = 14
        Me.ButtonFormNovaDashboard.FillColor = System.Drawing.Color.FromArgb(8, 47, 73)
        Me.ButtonFormNovaDashboard.FillColor2 = System.Drawing.Color.FromArgb(3, 105, 161)
        Me.ButtonFormNovaDashboard.GradientAngle = 125
        Me.ButtonFormNovaDashboard.HoverColor = System.Drawing.Color.FromArgb(43, 82, 108)
        Me.ButtonFormNovaDashboard.HoverColor2 = System.Drawing.Color.FromArgb(38, 140, 196)
        Me.ButtonFormNovaDashboard.ForeColor = System.Drawing.Color.White
        Me.ButtonFormNovaDashboard.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormNovaDashboard.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormNovaDashboard.Text = "📊" & vbCrLf & "Nova Dashboard"
        Me.ButtonFormNovaDashboard.Location = New System.Drawing.Point(258, 482)
        Me.ButtonFormNovaDashboard.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormNovaDashboard.Name = "ButtonFormNovaDashboard"
        Me.ButtonFormSunsetStudio.BorderRadius = 14
        Me.ButtonFormSunsetStudio.FillColor = System.Drawing.Color.FromArgb(194, 65, 12)
        Me.ButtonFormSunsetStudio.FillColor2 = System.Drawing.Color.FromArgb(249, 115, 22)
        Me.ButtonFormSunsetStudio.GradientAngle = 125
        Me.ButtonFormSunsetStudio.HoverColor = System.Drawing.Color.FromArgb(229, 100, 47)
        Me.ButtonFormSunsetStudio.HoverColor2 = System.Drawing.Color.FromArgb(255, 150, 57)
        Me.ButtonFormSunsetStudio.ForeColor = System.Drawing.Color.White
        Me.ButtonFormSunsetStudio.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormSunsetStudio.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormSunsetStudio.Text = "🌇" & vbCrLf & "Sunset Studio"
        Me.ButtonFormSunsetStudio.Location = New System.Drawing.Point(488, 482)
        Me.ButtonFormSunsetStudio.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormSunsetStudio.Name = "ButtonFormSunsetStudio"
        Me.ButtonFormSandwichPOS.BorderRadius = 14
        Me.ButtonFormSandwichPOS.FillColor = System.Drawing.Color.FromArgb(146, 64, 14)
        Me.ButtonFormSandwichPOS.FillColor2 = System.Drawing.Color.FromArgb(217, 119, 6)
        Me.ButtonFormSandwichPOS.GradientAngle = 125
        Me.ButtonFormSandwichPOS.HoverColor = System.Drawing.Color.FromArgb(181, 99, 49)
        Me.ButtonFormSandwichPOS.HoverColor2 = System.Drawing.Color.FromArgb(252, 154, 41)
        Me.ButtonFormSandwichPOS.ForeColor = System.Drawing.Color.White
        Me.ButtonFormSandwichPOS.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormSandwichPOS.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormSandwichPOS.Text = "🥪" & vbCrLf & "Sandwich POS"
        Me.ButtonFormSandwichPOS.Location = New System.Drawing.Point(718, 482)
        Me.ButtonFormSandwichPOS.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormSandwichPOS.Name = "ButtonFormSandwichPOS"
        Me.ButtonFormRemoteTool.BorderRadius = 14
        Me.ButtonFormRemoteTool.FillColor = System.Drawing.Color.FromArgb(51, 65, 85)
        Me.ButtonFormRemoteTool.FillColor2 = System.Drawing.Color.FromArgb(71, 85, 105)
        Me.ButtonFormRemoteTool.GradientAngle = 125
        Me.ButtonFormRemoteTool.HoverColor = System.Drawing.Color.FromArgb(86, 100, 120)
        Me.ButtonFormRemoteTool.HoverColor2 = System.Drawing.Color.FromArgb(106, 120, 140)
        Me.ButtonFormRemoteTool.ForeColor = System.Drawing.Color.White
        Me.ButtonFormRemoteTool.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormRemoteTool.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormRemoteTool.Text = "🖧" & vbCrLf & "Remote Tool"
        Me.ButtonFormRemoteTool.Location = New System.Drawing.Point(948, 482)
        Me.ButtonFormRemoteTool.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormRemoteTool.Name = "ButtonFormRemoteTool"
        Me.ButtonFormProjectHub.BorderRadius = 14
        Me.ButtonFormProjectHub.FillColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.ButtonFormProjectHub.FillColor2 = System.Drawing.Color.FromArgb(139, 92, 246)
        Me.ButtonFormProjectHub.GradientAngle = 125
        Me.ButtonFormProjectHub.HoverColor = System.Drawing.Color.FromArgb(114, 105, 255)
        Me.ButtonFormProjectHub.HoverColor2 = System.Drawing.Color.FromArgb(174, 127, 255)
        Me.ButtonFormProjectHub.ForeColor = System.Drawing.Color.White
        Me.ButtonFormProjectHub.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormProjectHub.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormProjectHub.Text = "📁" & vbCrLf & "Project Hub"
        Me.ButtonFormProjectHub.Location = New System.Drawing.Point(28, 598)
        Me.ButtonFormProjectHub.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormProjectHub.Name = "ButtonFormProjectHub"
        Me.ButtonFormTopRanking.BorderRadius = 14
        Me.ButtonFormTopRanking.FillColor = System.Drawing.Color.FromArgb(180, 83, 9)
        Me.ButtonFormTopRanking.FillColor2 = System.Drawing.Color.FromArgb(217, 119, 6)
        Me.ButtonFormTopRanking.GradientAngle = 125
        Me.ButtonFormTopRanking.HoverColor = System.Drawing.Color.FromArgb(215, 118, 44)
        Me.ButtonFormTopRanking.HoverColor2 = System.Drawing.Color.FromArgb(252, 154, 41)
        Me.ButtonFormTopRanking.ForeColor = System.Drawing.Color.White
        Me.ButtonFormTopRanking.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormTopRanking.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormTopRanking.Text = "🏆" & vbCrLf & "Top Ranking"
        Me.ButtonFormTopRanking.Location = New System.Drawing.Point(258, 598)
        Me.ButtonFormTopRanking.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormTopRanking.Name = "ButtonFormTopRanking"
        Me.ButtonFormTaskManager.BorderRadius = 14
        Me.ButtonFormTaskManager.FillColor = System.Drawing.Color.FromArgb(21, 128, 61)
        Me.ButtonFormTaskManager.FillColor2 = System.Drawing.Color.FromArgb(34, 197, 94)
        Me.ButtonFormTaskManager.GradientAngle = 125
        Me.ButtonFormTaskManager.HoverColor = System.Drawing.Color.FromArgb(56, 163, 96)
        Me.ButtonFormTaskManager.HoverColor2 = System.Drawing.Color.FromArgb(69, 232, 129)
        Me.ButtonFormTaskManager.ForeColor = System.Drawing.Color.White
        Me.ButtonFormTaskManager.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormTaskManager.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormTaskManager.Text = "✅" & vbCrLf & "Task Manager"
        Me.ButtonFormTaskManager.Location = New System.Drawing.Point(488, 598)
        Me.ButtonFormTaskManager.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormTaskManager.Name = "ButtonFormTaskManager"
        Me.ButtonFormSysDashboard.BorderRadius = 14
        Me.ButtonFormSysDashboard.FillColor = System.Drawing.Color.FromArgb(17, 94, 89)
        Me.ButtonFormSysDashboard.FillColor2 = System.Drawing.Color.FromArgb(13, 148, 136)
        Me.ButtonFormSysDashboard.GradientAngle = 125
        Me.ButtonFormSysDashboard.HoverColor = System.Drawing.Color.FromArgb(52, 129, 124)
        Me.ButtonFormSysDashboard.HoverColor2 = System.Drawing.Color.FromArgb(48, 183, 171)
        Me.ButtonFormSysDashboard.ForeColor = System.Drawing.Color.White
        Me.ButtonFormSysDashboard.HoverTextColor = System.Drawing.Color.White
        Me.ButtonFormSysDashboard.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonFormSysDashboard.Text = "🖥" & vbCrLf & "Sys Dashboard"
        Me.ButtonFormSysDashboard.Location = New System.Drawing.Point(718, 598)
        Me.ButtonFormSysDashboard.Size = New System.Drawing.Size(216, 100)
        Me.ButtonFormSysDashboard.Name = "ButtonFormSysDashboard"
        Me.lblFooter.AutoSize = False
        Me.lblFooter.Text = "monstermcGui  ·  Crafted for real products  ·  Built with monstermcGui itself"
        Me.lblFooter.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblFooter.ForeColor = System.Drawing.Color.FromArgb(120, 124, 138)
        Me.lblFooter.Location = New System.Drawing.Point(0, 790)
        Me.lblFooter.Size = New System.Drawing.Size(1180, 20)
        Me.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblFooter.Name = "lblFooter"
        Me.bg.SuspendLayout()
        Me.bg.BorderRadius = 0
        Me.bg.Dock = System.Windows.Forms.DockStyle.Fill
        Me.bg.StartColor = System.Drawing.Color.FromArgb(12, 13, 18)
        Me.bg.EndColor = System.Drawing.Color.FromArgb(8, 9, 13)
        Me.bg.GradientAngle = 90
        Me.bg.Location = New System.Drawing.Point(0, 0)
        Me.bg.Size = New System.Drawing.Size(1180, 840)
        Me.bg.Name = "bg"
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
        Me.bg.ResumeLayout(False)
        Me.Controls.Add(Me.bg)
        Me.shadow.Target = Me
        Me.shadow.Preset = monstermcGuiDll.MShadowPreset.Floating
        Me.shadow.CornerRadius = 16
        Me.shadow.ShadowSize = 24
        Me.resizer.Form = Me
        Me.resizer.AllowResize = True
        Me.resizer.CornerRadius = 16
        Me.resizer.MoveControl = Me.hero
        Me.resizer.DoubleClickToMaximize = False
        Me.resizer.ShowBorder = False
        Me.dragger.TargetControl = Me.hero
        Me.dragger.DragMode = monstermcGuiDll.MDragMode.Form
        Me.closer.TargetForm = Me
        Me.closer.Style = monstermcGuiDll.MCloseStyle.Fade
        Me.closer.Duration = 260
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(8, 9, 13)
        Me.ClientSize = New System.Drawing.Size(1180, 840)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Forms_Viewer"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Forms_Viewer"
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