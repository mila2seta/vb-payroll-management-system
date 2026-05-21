Public Class frmMain


    ' ------------------------
    ' Buttons
    ' ------------------------

    Private Sub btnSalaried_Click(sender As Object, e As EventArgs) Handles btnSalaried.Click
        Dim frmSalariedEmployee As New frmSalaried
        frmSalariedEmployee.ShowDialog()
    End Sub

    Private Sub btnHourly_Click(sender As Object, e As EventArgs) Handles btnHourly.Click
        Dim frmHourlyEmployee As New frmHourly
        frmHourlyEmployee.ShowDialog()
    End Sub

    Private Sub btnShowTotals_Click(sender As Object, e As EventArgs) Handles btnShowTotals.Click
        MessageBox.Show("Total Gross Pay: " & dblTotalGrossPay.ToString("C") &
                        vbNewLine & "Total Net Pay: " & dblTotalNetPay.ToString("C"),
                        "Daily Totals",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information)
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub



    ' ------------------------
    ' Menu (mimic the buttons)
    ' ------------------------

    Private Sub mnuSalaried_Click(sender As Object, e As EventArgs) Handles mnuSalaried.Click
        btnSalaried.PerformClick()
    End Sub

    Private Sub mnuHourly_Click(sender As Object, e As EventArgs) Handles mnuHourly.Click
        btnHourly.PerformClick()
    End Sub

    Private Sub mnuShowTotals_Click(sender As Object, e As EventArgs) Handles mnuShowTotals.Click
        btnShowTotals.PerformClick()
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        btnExit.PerformClick()
    End Sub


End Class