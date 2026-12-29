<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmHostelBilling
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
        lblStudentName = New Label()
        txtStudentName = New TextBox()
        lblRoomCategory = New Label()
        cmbRoomCategory = New ComboBox()
        lblWeeks = New Label()
        txtWeeks = New TextBox()
        chkLaundry = New CheckBox()
        chkInternet = New CheckBox()
        chkCleaning = New CheckBox()
        btnCalculate = New Button()
        btnClear = New Button()
        btnBack = New Button()
        lblBillSummary = New Label()
        txtResult = New TextBox()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(197, 9)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(337, 30)
        lblTitle.TabIndex = 0
        lblTitle.Text = "HOSTEL BILLING MANAGEMENT"
        ' 
        ' lblStudentName
        ' 
        lblStudentName.AutoSize = True
        lblStudentName.Location = New Point(27, 55)
        lblStudentName.Name = "lblStudentName"
        lblStudentName.Size = New Size(83, 15)
        lblStudentName.TabIndex = 1
        lblStudentName.Text = "Student Name"
        ' 
        ' txtStudentName
        ' 
        txtStudentName.Location = New Point(144, 55)
        txtStudentName.Name = "txtStudentName"
        txtStudentName.Size = New Size(163, 23)
        txtStudentName.TabIndex = 2
        ' 
        ' lblRoomCategory
        ' 
        lblRoomCategory.AutoSize = True
        lblRoomCategory.Location = New Point(20, 105)
        lblRoomCategory.Name = "lblRoomCategory"
        lblRoomCategory.Size = New Size(90, 15)
        lblRoomCategory.TabIndex = 3
        lblRoomCategory.Text = "Room Category"
        ' 
        ' cmbRoomCategory
        ' 
        cmbRoomCategory.FormattingEnabled = True
        cmbRoomCategory.Location = New Point(144, 105)
        cmbRoomCategory.Name = "cmbRoomCategory"
        cmbRoomCategory.Size = New Size(163, 23)
        cmbRoomCategory.TabIndex = 4
        ' 
        ' lblWeeks
        ' 
        lblWeeks.AutoSize = True
        lblWeeks.Location = New Point(8, 156)
        lblWeeks.Name = "lblWeeks"
        lblWeeks.Size = New Size(102, 15)
        lblWeeks.TabIndex = 5
        lblWeeks.Text = "Number of Weeks"
        ' 
        ' txtWeeks
        ' 
        txtWeeks.Location = New Point(144, 156)
        txtWeeks.Name = "txtWeeks"
        txtWeeks.Size = New Size(163, 23)
        txtWeeks.TabIndex = 6
        ' 
        ' chkLaundry
        ' 
        chkLaundry.AutoSize = True
        chkLaundry.Location = New Point(16, 207)
        chkLaundry.Name = "chkLaundry"
        chkLaundry.Size = New Size(157, 19)
        chkLaundry.TabIndex = 7
        chkLaundry.Text = "Laundry Service (GHC60)"
        chkLaundry.UseVisualStyleBackColor = True
        ' 
        ' chkInternet
        ' 
        chkInternet.AutoSize = True
        chkInternet.Location = New Point(16, 242)
        chkInternet.Name = "chkInternet"
        chkInternet.Size = New Size(154, 19)
        chkInternet.TabIndex = 8
        chkInternet.Text = "Internet Access (GHC40)"
        chkInternet.UseVisualStyleBackColor = True
        ' 
        ' chkCleaning
        ' 
        chkCleaning.AutoSize = True
        chkCleaning.Location = New Point(16, 283)
        chkCleaning.Name = "chkCleaning"
        chkCleaning.Size = New Size(161, 19)
        chkCleaning.TabIndex = 9
        chkCleaning.Text = "Cleaning Service (GHC50)"
        chkCleaning.UseVisualStyleBackColor = True
        ' 
        ' btnCalculate
        ' 
        btnCalculate.Location = New Point(56, 336)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(117, 35)
        btnCalculate.TabIndex = 10
        btnCalculate.Text = "Calculate Bill"
        btnCalculate.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(257, 336)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(136, 35)
        btnClear.TabIndex = 11
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnBack
        ' 
        btnBack.Location = New Point(495, 336)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(119, 35)
        btnBack.TabIndex = 12
        btnBack.Text = "Back"
        btnBack.UseVisualStyleBackColor = True
        ' 
        ' lblBillSummary
        ' 
        lblBillSummary.AutoSize = True
        lblBillSummary.Location = New Point(73, 405)
        lblBillSummary.Name = "lblBillSummary"
        lblBillSummary.Size = New Size(90, 15)
        lblBillSummary.TabIndex = 13
        lblBillSummary.Text = "BILL SUMMARY"
        ' 
        ' txtResult
        ' 
        txtResult.Font = New Font("Consolas", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtResult.Location = New Point(43, 435)
        txtResult.Multiline = True
        txtResult.Name = "txtResult"
        txtResult.ReadOnly = True
        txtResult.ScrollBars = ScrollBars.Vertical
        txtResult.Size = New Size(213, 77)
        txtResult.TabIndex = 14
        ' 
        ' frmHostelBilling
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(834, 561)
        Controls.Add(txtResult)
        Controls.Add(lblBillSummary)
        Controls.Add(btnBack)
        Controls.Add(btnClear)
        Controls.Add(btnCalculate)
        Controls.Add(chkCleaning)
        Controls.Add(chkInternet)
        Controls.Add(chkLaundry)
        Controls.Add(txtWeeks)
        Controls.Add(lblWeeks)
        Controls.Add(cmbRoomCategory)
        Controls.Add(lblRoomCategory)
        Controls.Add(txtStudentName)
        Controls.Add(lblStudentName)
        Controls.Add(lblTitle)
        Name = "frmHostelBilling"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Hostel Billing Management"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblStudentName As Label
    Friend WithEvents txtStudentName As TextBox
    Friend WithEvents lblRoomCategory As Label
    Friend WithEvents cmbRoomCategory As ComboBox
    Friend WithEvents lblWeeks As Label
    Friend WithEvents txtWeeks As TextBox
    Friend WithEvents chkLaundry As CheckBox
    Friend WithEvents chkInternet As CheckBox
    Friend WithEvents chkCleaning As CheckBox
    Friend WithEvents btnCalculate As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnBack As Button
    Friend WithEvents lblBillSummary As Label
    Friend WithEvents txtResult As TextBox
End Class
