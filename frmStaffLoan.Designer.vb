<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStaffLoan
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        lblTitle = New Label()
        lblEmployeeName = New Label()
        txtEmployeeName = New TextBox()
        lblSalary = New Label()
        txtSalary = New TextBox()
        lblYears = New Label()
        txtYears = New TextBox()
        lblLoanAmount = New Label()
        txtLoanAmount = New TextBox()
        btnCheckEligibility = New Button()
        btnClear = New Button()
        btnBack = New Button()
        lblLoanResult = New Label()
        txtLoanResult = New TextBox()
        btnLoanRepayment = New Button()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(250, 9)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(296, 30)
        lblTitle.TabIndex = 0
        lblTitle.Text = "STAFF LOAN MANAGEMENT"
        ' 
        ' lblEmployeeName
        ' 
        lblEmployeeName.AutoSize = True
        lblEmployeeName.Location = New Point(23, 78)
        lblEmployeeName.Name = "lblEmployeeName"
        lblEmployeeName.Size = New Size(94, 15)
        lblEmployeeName.TabIndex = 1
        lblEmployeeName.Text = "Employee Name"
        ' 
        ' txtEmployeeName
        ' 
        txtEmployeeName.Location = New Point(178, 74)
        txtEmployeeName.Name = "txtEmployeeName"
        txtEmployeeName.Size = New Size(234, 23)
        txtEmployeeName.TabIndex = 2
        ' 
        ' lblSalary
        ' 
        lblSalary.AutoSize = True
        lblSalary.Location = New Point(23, 155)
        lblSalary.Name = "lblSalary"
        lblSalary.Size = New Size(122, 15)
        lblSalary.TabIndex = 3
        lblSalary.Text = "Monthly Salary (GHC)"
        ' 
        ' txtSalary
        ' 
        txtSalary.Location = New Point(178, 147)
        txtSalary.Name = "txtSalary"
        txtSalary.Size = New Size(234, 23)
        txtSalary.TabIndex = 4
        ' 
        ' lblYears
        ' 
        lblYears.AutoSize = True
        lblYears.Location = New Point(23, 229)
        lblYears.Name = "lblYears"
        lblYears.Size = New Size(87, 15)
        lblYears.TabIndex = 5
        lblYears.Text = "Years in Service"
        ' 
        ' txtYears
        ' 
        txtYears.Location = New Point(178, 221)
        txtYears.Name = "txtYears"
        txtYears.Size = New Size(234, 23)
        txtYears.TabIndex = 6
        ' 
        ' lblLoanAmount
        ' 
        lblLoanAmount.AutoSize = True
        lblLoanAmount.Location = New Point(23, 289)
        lblLoanAmount.Name = "lblLoanAmount"
        lblLoanAmount.Size = New Size(174, 15)
        lblLoanAmount.TabIndex = 7
        lblLoanAmount.Text = "Loan Amount Requested (GHC)"
        ' 
        ' txtLoanAmount
        ' 
        txtLoanAmount.Location = New Point(244, 281)
        txtLoanAmount.Name = "txtLoanAmount"
        txtLoanAmount.Size = New Size(168, 23)
        txtLoanAmount.TabIndex = 8
        ' 
        ' btnCheckEligibility
        ' 
        btnCheckEligibility.Location = New Point(52, 361)
        btnCheckEligibility.Name = "btnCheckEligibility"
        btnCheckEligibility.Size = New Size(102, 35)
        btnCheckEligibility.TabIndex = 9
        btnCheckEligibility.Text = "Check Eligibility"
        btnCheckEligibility.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(432, 363)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(104, 36)
        btnClear.TabIndex = 10
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnBack
        ' 
        btnBack.Location = New Point(625, 363)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(97, 36)
        btnBack.TabIndex = 11
        btnBack.Text = "Back"
        btnBack.UseVisualStyleBackColor = True
        ' 
        ' lblLoanResult
        ' 
        lblLoanResult.AutoSize = True
        lblLoanResult.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblLoanResult.Location = New Point(23, 427)
        lblLoanResult.Name = "lblLoanResult"
        lblLoanResult.Size = New Size(193, 20)
        lblLoanResult.TabIndex = 12
        lblLoanResult.Text = "LOAN APPLICATION RESULT"
        ' 
        ' txtLoanResult
        ' 
        txtLoanResult.Location = New Point(23, 467)
        txtLoanResult.Multiline = True
        txtLoanResult.Name = "txtLoanResult"
        txtLoanResult.ReadOnly = True
        txtLoanResult.ScrollBars = ScrollBars.Vertical
        txtLoanResult.Size = New Size(570, 82)
        txtLoanResult.TabIndex = 13
        ' 
        ' btnLoanRepayment
        ' 
        btnLoanRepayment.Enabled = False
        btnLoanRepayment.Location = New Point(244, 361)
        btnLoanRepayment.Name = "btnLoanRepayment"
        btnLoanRepayment.Size = New Size(99, 38)
        btnLoanRepayment.TabIndex = 14
        btnLoanRepayment.Text = "Loan Repayment"
        btnLoanRepayment.UseVisualStyleBackColor = True
        ' 
        ' frmStaffLoan
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(834, 561)
        Controls.Add(btnLoanRepayment)
        Controls.Add(txtLoanResult)
        Controls.Add(lblLoanResult)
        Controls.Add(btnBack)
        Controls.Add(btnClear)
        Controls.Add(btnCheckEligibility)
        Controls.Add(txtLoanAmount)
        Controls.Add(lblLoanAmount)
        Controls.Add(txtYears)
        Controls.Add(lblYears)
        Controls.Add(txtSalary)
        Controls.Add(lblSalary)
        Controls.Add(txtEmployeeName)
        Controls.Add(lblEmployeeName)
        Controls.Add(lblTitle)
        Name = "frmStaffLoan"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Staff Loan Management"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblEmployeeName As Label
    Friend WithEvents txtEmployeeName As TextBox
    Friend WithEvents lblSalary As Label
    Friend WithEvents txtSalary As TextBox
    Friend WithEvents lblYears As Label
    Friend WithEvents txtYears As TextBox
    Friend WithEvents lblLoanAmount As Label
    Friend WithEvents txtLoanAmount As TextBox
    Friend WithEvents btnCheckEligibility As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnBack As Button
    Friend WithEvents lblLoanResult As Label
    Friend WithEvents txtLoanResult As TextBox
    Friend WithEvents btnLoanRepayment As Button
End Class
