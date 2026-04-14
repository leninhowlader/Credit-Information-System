Public Class frmPaymentAdjustment
    Private varLoan As Loan
    Private varUser As User

    Public Sub New()
        InitializeComponent()
        Me.varLoan = New Loan
        Me.varUser = New User
    End Sub

    Public Property User() As User
        Get
            Return Me.varUser
        End Get
        Set(ByVal user As User)
            Me.varUser = user
        End Set
    End Property

    Private Sub frmPaymentAdjustment_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.txtLoanNo.Text = ""

        Dim list As DataTable = New DataTable
        list = Domain.PaymentType()
        For Each row As DataRow In list.Rows
            Me.cmbPaymentType.Items.Add(row.Item(0))
        Next

        Me.cmbMode.Items.Add("Cheque")
        Me.cmbMode.Items.Add("Cash")

        Me.LockComponent(True)
    End Sub

    Private Sub LockComponent(ByVal lock As Boolean)
        Me.cmbPaymentType.Enabled = Not lock
        Me.cmbMode.Enabled = Not lock
        Me.txtPaymentId.Enabled = Not lock
        Me.dtpRecordDate.Enabled = Not lock
        Me.txtAmount.Enabled = Not lock
        Me.lblClientName.Visible = Not lock
        If lock Then Me.ClearComponent()
    End Sub

    Private Sub ClearComponent()
        Me.cmbPaymentType.SelectedIndex = -1
        Me.cmbMode.SelectedIndex = -1
        Me.txtPaymentId.Text = ""
        Me.dtpRecordDate.Value = Today
        Me.txtAmount.Text = ""
    End Sub

    Private Sub txtLoanNo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtLoanNo.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            Me.varLoan = New Loan(txtLoanNo.Text.Trim)
            If Me.varLoan.Valid Then
                Me.lblClientName.Text = Me.varLoan.Client.Name.FullName
                Me.LockComponent(False)
            End If
        End If
    End Sub

    Private Sub txtLoanNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLoanNo.TextChanged
        Me.LockComponent(True)
        Me.varLoan = New Loan()
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If Me.varLoan.Valid Then
            If cmbPaymentType.Text = "" Then
                MsgBox("Please select a type from payment type list.", MsgBoxStyle.Information, Me.Text)
                Me.cmbPaymentType.Focus()
            ElseIf txtAmount.Text = "" Then
                MsgBox("Please insert an amount in the field.", MsgBoxStyle.Information, Me.Text)
                Me.txtAmount.Focus()
            Else
                Dim [date] As DateTime = Me.dtpRecordDate.Value.Date
                Dim [type] As Integer = Domain.PaymentTypeCode(Me.cmbPaymentType.Text)
                Dim mode As String = ""
                If Me.cmbMode.Text = "Cheque" Then
                    mode = "CHQ"
                ElseIf Me.cmbMode.Text = "Cash" Then
                    mode = "DIR"
                End If
                Dim tokenId As String = txtPaymentId.Text.Trim
                Dim amount As String = CDbl(txtAmount.Text.Trim)

                If DataReadWrite.AddPaymentAdjustment(Me.varLoan, [type], [mode], [date], tokenId, amount, Me.varUser) > 0 Then
                    MsgBox("Adjusted amount has been recorded successfully.", MsgBoxStyle.Information, Me.Text)
                    Me.ClearComponent()
                Else
                    MsgBox("Please check input.", MsgBoxStyle.Information, Me.Text)
                End If
            End If
        End If
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class