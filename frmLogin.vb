Public Class frmLogin
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUsername.Text
        Dim password As String = txtPassword.Text

        If username = ("hosteladmin") And password = ("campus300") Then
            MessageBox.Show("Login Successful")
            Dim dashboard As New frmDashboard()
            dashboard.Show()
            Me.Hide()
        Else
            MessageBox.Show("Invalid Login Credentials")
        End If
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Dim answer As DialogResult
        answer = MessageBox.Show("Are you sure yoh want to exit?",
                                   "Exit System",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question)
        If answer = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub
End Class
