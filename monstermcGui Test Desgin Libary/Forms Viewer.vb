Imports monstermcGuiDll

Public Class Forms_Viewer
    Private Sub ButtonFormTopRanking_Click(sender As Object, e As EventArgs) Handles ButtonFormTopRanking.Click
        FormTopRanking.Show()
    End Sub

    Private Sub ButtonFormTaskManager_Click(sender As Object, e As EventArgs) Handles ButtonFormTaskManager.Click
        FormTaskManager.Show()
    End Sub

    Private Sub ButtonFormSysDashboard_Click(sender As Object, e As EventArgs) Handles ButtonFormSysDashboard.Click
        FormSysDashboard.Show()
    End Sub

    Private Sub ButtonFormSunsetStudio_Click(sender As Object, e As EventArgs) Handles ButtonFormSunsetStudio.Click
        FormSunsetStudio.Show()
    End Sub

    Private Sub ButtonFormSandwichPOS_Click(sender As Object, e As EventArgs) Handles ButtonFormSandwichPOS.Click
        FormSandwichPOS.Show()
    End Sub

    Private Sub ButtonForms_Viewer_Click(sender As Object, e As EventArgs) Handles ButtonForms_Viewer.Click
        MsgBox("Telegram:@MONSTERMC")
    End Sub

    Private Sub ButtonFormRemoteTool_Click(sender As Object, e As EventArgs) Handles ButtonFormRemoteTool.Click
        FormRemoteTool.Show()
    End Sub

    Private Sub ButtonFormRemoteAdminTool_Click(sender As Object, e As EventArgs) Handles ButtonFormRemoteAdminTool.Click
        FormRemoteAdminTool.Show()
    End Sub

    Private Sub ButtonFormPulseChat_Click(sender As Object, e As EventArgs) Handles ButtonFormPulseChat.Click
        FormPulseChat.Show()
    End Sub

    Private Sub ButtonFormPrismShowcase_Click(sender As Object, e As EventArgs) Handles ButtonFormPrismShowcase.Click
        FormPrismShowcase.Show()
    End Sub

    Private Sub ButtonFormNovaDashboard_Click(sender As Object, e As EventArgs) Handles ButtonFormNovaDashboard.Click
        FormNovaDashboard.Show()
    End Sub

    Private Sub ButtonFormNovaBrowser_Click(sender As Object, e As EventArgs) Handles ButtonFormNovaBrowser.Click
        FormNovaBrowser.Show()
    End Sub

    Private Sub ButtonFormNetTools_Click(sender As Object, e As EventArgs) Handles ButtonFormNetTools.Click
        FormNetTools.Show()
    End Sub

    Private Sub ButtonFormLuminaWalls_Click(sender As Object, e As EventArgs) Handles ButtonFormLuminaWalls.Click
        FormLuminaWalls.Show()
    End Sub

    Private Sub ButtonFormLinkForge_Click(sender As Object, e As EventArgs) Handles ButtonFormLinkForge.Click
        FormLinkForge.Show()
    End Sub

    Private Sub ButtonFormCleanPulse_Click(sender As Object, e As EventArgs) Handles ButtonFormCleanPulse.Click
        FormCleanPulse.Show()
    End Sub

    Private Sub ButtonFormChatMessenger_Click(sender As Object, e As EventArgs) Handles ButtonFormChatMessenger.Click
        FormChatMessenger.Show()
    End Sub

    Private Sub buttonFormAuroraSignIn_Click(sender As Object, e As EventArgs) Handles buttonFormAuroraSignIn.Click
        FormAuroraSignIn.Show()
    End Sub

    Private Sub ButtonAccountingDashboardForm_Click(sender As Object, e As EventArgs) Handles ButtonAccountingDashboardForm.Click
        AccountingDashboardForm.Show()
    End Sub

    Private Sub ButtonFormProjectHub_Click(sender As Object, e As EventArgs) Handles ButtonFormProjectHub.Click
        FormProjectHub.Show()
    End Sub

    Private Sub Forms_Viewer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MGui.EnableHighDpi()
    End Sub
End Class