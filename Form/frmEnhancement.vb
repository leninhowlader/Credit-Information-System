Public Class frmEnhancement
    Private loan As Loan
    Private pvtUser As User


    Public Sub New()
        InitializeComponent()
        Me.loan = Nothing
    End Sub

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property

    Private Sub txtLoanNo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtLoanNo.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            If txtLoanNo.Text.Trim = "" Then
                MsgBox("Please enter loan no.", MsgBoxStyle.Information, "Data Required")
            Else
                Me.loan = New Loan(txtLoanNo.Text.Trim)
                lblClientName.Text = Me.loan.Client.Name.FullName
                LoadGridData(Me.loan.ID)
            End If

        End If
    End Sub
    Private Sub LoadGridData(ByVal loanNo As String)
        dgvSanctionHistory.DataSource = DataReadWrite.SanctionHistory(loanNo)

        dgvSanctionHistory.Columns(0).Width = 100
        dgvSanctionHistory.Columns(1).Width = 130
        dgvSanctionHistory.Columns(2).Width = 150

        dgvSanctionHistory.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvSanctionHistory.Columns(1).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvSanctionHistory.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvSanctionHistory.Columns(2).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight

        dgvSanctionHistory.Columns(0).DefaultCellStyle.Format = "dd-MMM-yyyy"
        dgvSanctionHistory.Columns(1).DefaultCellStyle.Format = "Tk #,###.00"
        txtTotalSanction.Text = Format(TotalDisbursement, "Tk #,###.00")
    End Sub
    Private Function TotalDisbursement() As Decimal
        Dim sum As Decimal = 0.0
        For Each row As DataGridViewRow In dgvSanctionHistory.Rows
            sum += row.Cells(1).Value
        Next
        Return sum
    End Function

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If txtLoanNo.Text.Trim = "" Then
            MsgBox("Please insert loan number in the loan no. box and press enter!", MsgBoxStyle.Information, "Loan Enhancement")
            txtLoanNo.Focus()
        ElseIf txtSanctionAmount.Text.Trim = "" Then
            MsgBox("Please insert amount.", MsgBoxStyle.Information, "Loan Enhancement")
            txtSanctionAmount.Focus()
        ElseIf DataValidation.LoanAmount(txtSanctionAmount.Text.Trim) = False Then
            MsgBox("You entered amount is not in correct format", MsgBoxStyle.Information, "Loan Enhancement")
            txtSanctionAmount.Focus()
        Else
            If Me.loan IsNot Nothing Then
                If DataReadWrite.EnhanceSanction(Me.loan.ID, txtSanctionAmount.Text.Trim, dtpDate.Value) Then
                    MsgBox("Successfully saved", MsgBoxStyle.Information, "Loan Enhancement")
                    LoadGridData(Me.loan.ID)
                End If
            Else
                MsgBox("Please insert loan number in the loan no. box and press enter!", MsgBoxStyle.Information, "Loan Enhancement")
                txtLoanNo.Focus()
            End If
        End If

    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Dispose()
        Close()
    End Sub

    Private Sub txtLoanNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLoanNo.TextChanged
        dgvSanctionHistory.DataSource = 0
        lblClientName.Text = ""
        txtTotalSanction.Text = ""
        txtSanctionAmount.Text = ""
        dtpDate.Value = Today
    End Sub
End Class