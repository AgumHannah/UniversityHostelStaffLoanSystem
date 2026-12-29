<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDashboard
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
        btnHostelBilling = New Button()
        btnStaffLoan = New Button()
        btnLogout = New Button()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(84, 9)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(581, 25)
        lblTitle.TabIndex = 0
        lblTitle.Text = "UNIVERSITY HOSTEL AND STAFF LOAN MANAGEMENT SYSTEM"
        ' 
        ' btnHostelBilling
        ' 
        btnHostelBilling.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnHostelBilling.Location = New Point(35, 58)
        btnHostelBilling.Name = "btnHostelBilling"
        btnHostelBilling.Size = New Size(221, 41)
        btnHostelBilling.TabIndex = 1
        btnHostelBilling.Text = "Hostel Billing"
        btnHostelBilling.UseVisualStyleBackColor = True
        ' 
        ' btnStaffLoan
        ' 
        btnStaffLoan.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnStaffLoan.Location = New Point(35, 162)
        btnStaffLoan.Name = "btnStaffLoan"
        btnStaffLoan.Size = New Size(221, 46)
        btnStaffLoan.TabIndex = 2
        btnStaffLoan.Text = "Staff Loan Management"
        btnStaffLoan.UseVisualStyleBackColor = True
        ' 
        ' btnLogout
        ' 
        btnLogout.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogout.Location = New Point(35, 262)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(221, 53)
        btnLogout.TabIndex = 3
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = True
        ' 
        ' frmDashboard
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(784, 461)
        Controls.Add(btnLogout)
        Controls.Add(btnStaffLoan)
        Controls.Add(btnHostelBilling)
        Controls.Add(lblTitle)
        Name = "frmDashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = "University Hostel and Staff Loan Management Dashboard"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents btnHostelBilling As Button
    Friend WithEvents btnStaffLoan As Button
    Friend WithEvents btnLogout As Button
End Class
