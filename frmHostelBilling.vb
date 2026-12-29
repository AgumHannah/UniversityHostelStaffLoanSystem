Public Class frmHostelBilling
    Private Sub frmHostelBilling_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbRoomCategory.Items.Clear()
        cmbRoomCategory.Items.Add("Four in a Room")
        cmbRoomCategory.Items.Add("Three in a Room")
        cmbRoomCategory.Items.Add("Two in a Room")
        cmbRoomCategory.Items.Add("One in a Room")

        cmbRoomCategory.SelectedIndex = 0


    End Sub

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        'Check student name
        If txtStudentName.Text.Trim() = "" Then
            MessageBox.Show("Please enter student name.")
            Exit Sub
        End If

        'Check number of weeks
        Dim weeks As Integer

        If Not Integer.TryParse(txtWeeks.Text, weeks) OrElse weeks <= 0 Then
            MessageBox.Show("Enter a valid number of weeks.")
            Exit Sub
        End If

        'Declare room rate
        Dim roomRate As Decimal = 0

        'Get room rate
        Select Case cmbRoomCategory.Text

            Case "Four in a Room"
                roomRate = 80

            Case "Three in a Room"
                roomRate = 100

            Case "Two in a Room"
                roomRate = 150

            Case "One in a Room"
                roomRate = 250

            Case Else
                MessageBox.Show("Please select a room category.")
                Exit Sub

        End Select

        'Calculate accommodation charges
        Dim accommodation As Decimal = roomRate * weeks

        'Calculate additional facilities
        Dim facilities As Decimal = 0

        If chkLaundry.Checked Then
            facilities += 60
        End If

        If chkInternet.Checked Then
            facilities += 40
        End If

        If chkCleaning.Checked Then
            facilities += 50
        End If

        'Calculate subtotal
        Dim subtotal As Decimal = accommodation + facilities

        'Calculate VAT
        Dim vat As Decimal = subtotal * 0.12D

        'Calculate final bill
        Dim finalBill As Decimal = subtotal + vat

        'Display bill summary
        txtResult.Text = "HOSTEL BILL SUMMARY" & vbCrLf &
                     "----------------------------" & vbCrLf &
                     "Student Name: " & txtStudentName.Text & vbCrLf &
                     "Room Category: " & cmbRoomCategory.Text & vbCrLf &
                     "Number of Weeks: " & weeks & vbCrLf &
                     "----------------------------" & vbCrLf &
                     "Accommodation Charges: GH₵" & accommodation.ToString("N2") & vbCrLf &
                     "Additional Facilities: GH₵" & facilities.ToString("N2") & vbCrLf &
                     "Subtotal: GH₵" & subtotal.ToString("N2") & vbCrLf &
                     "VAT (12%): GH₵" & vat.ToString("N2") & vbCrLf &
                     "----------------------------" & vbCrLf &
                     "FINAL BILL: GH₵" & finalBill.ToString("N2")

        'Check premium category
        If finalBill > 3000 Then
            MessageBox.Show("Premium Hostel Accommodation Category")
        End If

    End Sub
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtStudentName.Clear()
        txtWeeks.Clear()

        cmbRoomCategory.SelectedIndex = 0

        chkLaundry.Checked = False
        chkInternet.Checked = False
        chkCleaning.Checked = False

        txtResult.Clear()
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        frmDashboard.Show()
        Me.Close()

    End Sub
End Class