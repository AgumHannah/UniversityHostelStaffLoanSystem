Public Class frmDashboard
    Private Sub btnHostelBilling_Click(sender As Object, e As EventArgs) Handles btnHostelBilling.Click
        frmHostelBilling.Show()
        Me.Hide()

    End Sub

    Private Sub btnStaffLoan_Click(sender As Object, e As EventArgs) Handles btnStaffLoan.Click
        frmStaffLoan.show()
        Me.Hide()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        frmLogin.show()
        Me.Hide()
    End Sub
End Class