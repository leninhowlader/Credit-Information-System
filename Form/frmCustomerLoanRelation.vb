Public Class frmCustomerLoanRelation
    Private pvtUser As User

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Dispose()
    End Sub

    Private Sub txtLoanNo_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtLoanNo.GotFocus
        txtCustomerId.Text = ""
        txtCustomerName.Text = ""
    End Sub

    Private Sub txtLoanNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLoanNo.TextChanged
        If txtLoanNo.Text.Trim <> "" Then
            dgvCustomerList.DataSource = DataReadWrite.CustomerLoanRelation(txtLoanNo.Text.Trim, txtCustomerId.Text.Trim, _
                                                                        txtCustomerName.Text.Trim)
            dgvCustomerList.Columns(2).Visible = False
            dgvCustomerList.Columns(0).Width = 90
            dgvCustomerList.Columns(1).Width = 90
            dgvCustomerList.Columns(3).Width = 120
            dgvCustomerList.Columns(4).Width = 85
        End If
    End Sub

    Private Sub txtCustomerId_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCustomerId.GotFocus
        txtLoanNo.Text = ""
        txtCustomerName.Text = ""
    End Sub

    Private Sub txtCustomerId_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCustomerId.TextChanged
        If txtCustomerId.Text.Trim <> "" Then
            dgvCustomerList.DataSource = DataReadWrite.CustomerLoanRelation(txtLoanNo.Text.Trim, txtCustomerId.Text.Trim, _
                                                                        txtCustomerName.Text.Trim)
            dgvCustomerList.Columns(2).Visible = False
            dgvCustomerList.Columns(2).Visible = False
            dgvCustomerList.Columns(0).Width = 90
            dgvCustomerList.Columns(1).Width = 90
            dgvCustomerList.Columns(3).Width = 120
            dgvCustomerList.Columns(4).Width = 85
        End If
    End Sub

    Private Sub txtCustomerName_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCustomerName.GotFocus
        txtLoanNo.Text = ""
        txtCustomerId.Text = ""
    End Sub

    Private Sub txtCustomerName_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCustomerName.TextChanged
        If txtCustomerName.Text.Trim <> "" Then
            dgvCustomerList.DataSource = DataReadWrite.CustomerLoanRelation(txtLoanNo.Text.Trim, txtCustomerId.Text.Trim, _
                                                                        txtCustomerName.Text.Trim)
            dgvCustomerList.Columns(2).Visible = False
            dgvCustomerList.Columns(2).Visible = False
            dgvCustomerList.Columns(0).Width = 90
            dgvCustomerList.Columns(1).Width = 90
            dgvCustomerList.Columns(3).Width = 120
            dgvCustomerList.Columns(4).Width = 85
        End If
    End Sub

    Private Sub btnViewLoan_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnViewLoan.Click
        If dgvCustomerList.RowCount > 0 Then
            Dim myform As frmLoan = New frmLoan()
            myform.MdiParent = frmHome

            myform.User = Me.pvtUser
            myform.txtLoanNumber.Text = dgvCustomerList.CurrentRow.Cells("Loan No").Value
            myform.Show()
            myform.txtLoanNumber_KeyPress(sender, New System.Windows.Forms.KeyPressEventArgs(Chr(Keys.Enter)))
        End If
    End Sub

    Private Sub btnViewCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnViewCustomer.Click
        If dgvCustomerList.RowCount > 0 Then
            If dgvCustomerList.CurrentRow.Cells("C_Type").Value = "P" Then
                Dim PForm As frmPerson = New frmPerson()
                PForm.MdiParent = frmHome

                PForm.User = Me.pvtUser
                PForm.Show()
                PForm.txtSearch.Text = dgvCustomerList.CurrentRow.Cells(1).Value
            ElseIf dgvCustomerList.CurrentRow.Cells("C_Type").Value = "C" Then
                Dim myform As frmCompany = New frmCompany()
                myform.MdiParent = frmHome

                myform.User = Me.pvtUser
                myform.Show()
                myform.txtSearch.Text = dgvCustomerList.CurrentRow.Cells(1).Value
            End If
        End If
    End Sub

    Private Sub frmCustomerLoanRelation_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class