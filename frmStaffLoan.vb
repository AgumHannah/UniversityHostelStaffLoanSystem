Public Class frmStaffLoan


    Private Sub btnCheckEligibility_Click(sender As Object, e As EventArgs) Handles btnCheckEligibility.Click
        'Declare variables
        Dim salary As Decimal
        Dim years As Integer
        Dim loanAmount As Decimal

        'Validate employee name
        If txtEmployeeName.Text.Trim() = "" Then
            MessageBox.Show("Please enter employee name.")
            Exit Sub
        End If

        'Validate salary
        If Not Decimal.TryParse(txtSalary.Text, salary) OrElse salary <= 0 Then
            MessageBox.Show("Enter a valid monthly salary.")
            Exit Sub
        End If

        'Validate years of service
        If Not Integer.TryParse(txtYears.Text, years) OrElse years < 0 Then
            MessageBox.Show("Enter valid years of service.")
            Exit Sub
        End If

        'Validate loan amount
        If Not Decimal.TryParse(txtLoanAmount.Text, loanAmount) OrElse loanAmount <= 0 Then
            MessageBox.Show("Enter a valid loan amount.")
            Exit Sub
        End If

        'Check loan eligibility
        If salary >= 3000 AndAlso years >= 4 Then
            btnLoanRepayment.Enabled = True


            'Loan calculation
            Dim annualRate As Decimal = 0.13D
            Dim monthlyRate As Double = 0.13 / 12
            Dim months As Integer = 36

            Dim r As Double = monthlyRate
            Dim n As Integer = months
            Dim p As Double = CDbl(loanAmount)

            Dim monthlyPayment As Double =
            p * r * Math.Pow(1 + r, n) /
            (Math.Pow(1 + r, n) - 1)

            Dim totalPayment As Double = monthlyPayment * months

            'Display results
            txtLoanResult.Text =
            "STAFF LOAN APPLICATION RESULT" & vbCrLf &
            "------------------------------" & vbCrLf &
            "Employee Name: " & txtEmployeeName.Text & vbCrLf &
            "Monthly Salary: GH₵" & salary.ToString("N2") & vbCrLf &
            "Years in Service: " & years & vbCrLf &
            "Loan Amount: GH₵" & loanAmount.ToString("N2") & vbCrLf &
            "Annual Interest Rate: 13%" & vbCrLf &
            "Loan Duration: 3 Years" & vbCrLf &
            "Monthly Repayment: GH₵" & monthlyPayment.ToString("N2") & vbCrLf &
            "Total Repayment: GH₵" & totalPayment.ToString("N2")

            MessageBox.Show("Loan Application Approved!")

        Else
            btnLoanRepayment.Enabled = False


            txtLoanResult.Text = "Loan Application Rejected"
            MessageBox.Show("Loan Application Rejected")

        End If


    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtEmployeeName.Clear()
        txtSalary.Clear()
        txtYears.Clear()
        txtLoanAmount.Clear()
        txtLoanResult.Clear()

        btnLoanRepayment.Enabled = False

    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click

        frmDashboard.Show()
        Me.Close()
    End Sub
End Class