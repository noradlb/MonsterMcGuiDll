Imports System.Drawing
Imports System.Windows.Forms
Imports monstermcGuiDll

''' <summary>
''' Accounting / money-management dashboard built entirely from existing monstermcGuiDll controls.
''' All control creation/layout lives in AccountingDashboardForm.Designer.vb (fully flat,
''' View-Designer-safe code), exactly like the rest of the forms in this project.
''' This file only holds the runtime-only logic the Designer surface can't parse:
''' populating grid rows/columns, chart series, and the language manager - none of these
''' can be expressed as flat InitializeComponent statements because they use loops /
''' ParamArray collection methods.
''' </summary>
Public Class AccountingDashboardForm

    Private Shared ReadOnly SampleRows As Object()() = {
        New Object() {"Dec 10, 2026", "Grocery Mart", "Groceries", -86.4D, "Completed"},
        New Object() {"Dec 09, 2026", "Client Payment - Acme Co.", "Income", 2400D, "Completed"},
        New Object() {"Dec 08, 2026", "Electric Company", "Utilities", -112.75D, "Completed"},
        New Object() {"Dec 06, 2026", "Rent Payment", "Rent", -950D, "Completed"},
        New Object() {"Dec 05, 2026", "Coffee Shop", "Entertainment", -14.2D, "Completed"},
        New Object() {"Dec 03, 2026", "Freelance Invoice - Nova Studio", "Income", 1150D, "Pending"},
        New Object() {"Dec 01, 2026", "Gas Station", "Transport", -46.5D, "Completed"}
    }

    Private Sub AccountingDashboardForm_Load(sender As Object, e As EventArgs) Handles Me.Load
        SetupGrid(txGrid)
        SetupGrid(gridTransactions)

        chartIncomeExpense.Series.Add("Income", 6200, 7100, 6800, 7400, 7900, 8250)
        chartIncomeExpense.Series.Add("Expenses", 3400, 3100, 3600, 2950, 3300, 3120)

        chartCategory.Series.Add("Share", 950, 860, 460, 340, 310)

        chartReports.Series.Add("Income", 5800, 5950, 6100, 6300, 6250, 6400, 6700, 6900, 7100, 7400, 7900, 8250)
        chartReports.Series.Add("Expenses", 3100, 3250, 3000, 3400, 3350, 3200, 3600, 3450, 3600, 2950, 3300, 3120)

        Dim langManager As New MLanguageManager()
        langManager.Languages.Add("en", "English", False)
        langManager.Languages.Add("ar", "العربية", True)
        switcher.LanguageManager = langManager

        MGui.EnableHighDpi()
    End Sub

    Private Sub SetupGrid(grid As MDataGridView)
        grid.Columns.Add("colDate", "Date")
        grid.Columns.Add("colDesc", "Description")
        grid.Columns.Add("colCategory", "Category")
        grid.Columns.Add("colAmount", "Amount")
        grid.Columns.Add("colStatus", "Status")

        For Each r As Object() In SampleRows
            grid.Rows.Add(r)
        Next
    End Sub

    Private Sub txtTransSearch_Search(sender As Object, e As MSearchEventArgs) Handles txtTransSearch.Search
        Dim term As String = e.Text
        For Each row As DataGridViewRow In gridTransactions.Rows
            Dim desc As String = Convert.ToString(row.Cells("colDesc").Value)
            Dim cat As String = Convert.ToString(row.Cells("colCategory").Value)
            Dim matches As Boolean = String.IsNullOrEmpty(term) OrElse
                desc.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                cat.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0
            row.Visible = matches
        Next
    End Sub

    Private Sub toggleDarkMode_CheckedChanged(sender As Object, e As EventArgs) Handles toggleDarkMode.CheckedChanged
        ' Placeholder for a future theme switch; left as a no-op for now.
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        MessageBox.Show("Export started.", "Finance Manager", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

End Class