Public Class frmDisbursement
    Private loan As Loan = Nothing
    Private pvtUser As User

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property
    Private Sub frmDisbursement_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub txtLoanNo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtLoanNo.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            If txtLoanNo.Text.Trim = "" Then

            Else
                Me.loan = New Loan(txtLoanNo.Text.Trim)
                lblClientName.Text = loan.Client.Name.FullName
            End If
        End If
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If Me.loan Is Nothing Then
            MsgBox("Please inser loan number and press enter.", MsgBoxStyle.Information, "Loan Disbursement")
            txtLoanNo.Focus()
        ElseIf cmbLoanStatus.SelectedIndex = -1 Then
            MsgBox("Please select an option from the list.", MsgBoxStyle.Information, "Loan Disbursement")
            cmbLoanStatus.Focus()
        ElseIf txtAmount.Text.Trim = "" Then
            MsgBox("Please enter disburse amount.", MsgBoxStyle.Information, "Loan Disbursement")
            txtAmount.Focus()
        ElseIf DataValidation.LoanAmount(txtAmount.Text.Trim) = False Then
            MsgBox("Inserted disburse amount is not in correct format. Please Correct input.", MsgBoxStyle.Information, "Loan Disbursement")
            txtAmount.Focus()
        Else
            Dim isPemi As Int32 = 0
            If cmbLoanStatus.Text = "PEMI" Then
                isPemi = 1
            End If

            If DataReadWrite.LoanDisburse(Me.loan, dtpDisburseDate.Value.Date, txtAmount.Text.Trim, txtRemarks.Text.Trim, isPemi) Then
                MsgBox("Data saved successfully", MsgBoxStyle.Information, "Loan Disbursement")
            End If
        End If
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Dispose()
    End Sub
End Class