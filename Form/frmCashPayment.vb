Public Class frmCashPayment
    Private pvtLoan As Loan
    Private pvtPaymentList As DataTable
    Private pvtSum As Double
    Private pvtScheduleList As DataTable
    Private pvtUser As User
    Private pvtCurrentPaymentId As Integer

    Public Sub New()
        InitializeComponent()
        Me.pvtLoan = Nothing
        Me.pvtUser = New User()
        Me.pvtCurrentPaymentId = 0

        Me.pvtPaymentList = New DataTable
        Dim column As DataColumn = New DataColumn("Sl No.")
        column.DataType = System.Type.GetType("System.Int32")
        column.AutoIncrement = True
        column.ReadOnly = True
        Me.pvtPaymentList.Columns.Add(column)

        column = New DataColumn("Purpose")
        column.DataType = System.Type.GetType("System.String")
        column.AutoIncrement = False
        column.ReadOnly = True
        Me.pvtPaymentList.Columns.Add(column)

        column = New DataColumn("Due Month")
        column.DataType = System.Type.GetType("System.String")
        column.AutoIncrement = False
        column.ReadOnly = True
        column.AllowDBNull = True
        Me.pvtPaymentList.Columns.Add(column)

        column = New DataColumn("Amount")
        column.DataType = System.Type.GetType("System.Double")
        column.AutoIncrement = False
        column.ReadOnly = True
        Me.pvtPaymentList.Columns.Add(column)

        column = New DataColumn("ScheduleId")
        column.DataType = System.Type.GetType("System.String")
        column.AutoIncrement = False
        column.ReadOnly = True
        Me.pvtPaymentList.Columns.Add(column)

        Me.pvtSum = 0.0

        Me.pvtScheduleList = New DataTable()
    End Sub

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub ckbSelf_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ckbSelf.CheckedChanged
        txtPaymentBy.Enabled = Not ckbSelf.Checked
        txtPhoneNo.Enabled = Not ckbSelf.Checked
        txtAddress.Enabled = Not ckbSelf.Checked

        If ckbSelf.Checked Then
            If Not Me.pvtLoan.Client Is Nothing Then
                Me.txtPaymentBy.Text = Me.pvtLoan.Client.Name.FullName
                Me.txtPhoneNo.Text = Me.pvtLoan.Client.Phone
                Me.txtAddress.Text = Me.pvtLoan.Client.Address.SingleLineAddress
            End If
        Else
            Me.txtPaymentBy.Text = ""
            Me.txtPhoneNo.Text = ""
            Me.txtAddress.Text = ""
        End If
    End Sub

    Private Sub txtLoanNo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtLoanNo.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            Me.lblCustomerName.Text = ""
            Me.pvtLoan = New Loan(txtLoanNo.Text)

            If Me.pvtLoan.Valid Then
                Me.lblCustomerName.Text = Me.pvtLoan.Client.Name.FullName

                Me.pvtScheduleList.Clear()
                DataReadWrite.Assemble(Me.pvtScheduleList, Me.pvtLoan)

                Me.dgvScheduleList.DataSource = Me.pvtScheduleList
                Me.dgvScheduleList.Columns(0).Width = 50
                Me.dgvScheduleList.Columns(1).Width = 153
                Me.dgvScheduleList.Columns(2).Width = 70
                Me.dgvScheduleList.Columns(3).Width = 100
                Me.dgvScheduleList.Columns(4).Width = 60
                Me.dgvScheduleList.Columns(2).DefaultCellStyle.Format = "dd-MMM-yyyy"
                Me.dgvScheduleList.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                Me.dgvScheduleList.Columns(2).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                Me.dgvScheduleList.Columns(3).DefaultCellStyle.Format = "#,##0.00"
                Me.dgvScheduleList.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                Me.dgvScheduleList.Columns(3).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
                Me.dgvScheduleList.Columns(5).Visible = False

                Dim CountPaidSchedule As Integer = 0
                For Each gridrow As DataGridViewRow In Me.dgvScheduleList.Rows
                    If gridrow.Cells(4).Value = "Paid" Then
                        CountPaidSchedule += 1
                        gridrow.DefaultCellStyle.BackColor = Color.LightGreen
                    ElseIf gridrow.Cells(4).Value = "Not Paid" Then
                        gridrow.DefaultCellStyle.BackColor = Color.LightPink
                        Me.cmbDueMonth.Items.Add(Format(gridrow.Cells(2).Value, "MMM-yyyy"))
                    ElseIf gridrow.Cells(4).Value = "Due" Then
                        gridrow.DefaultCellStyle.BackColor = Color.LightGray
                        Me.cmbDueMonth.Items.Add(Format(gridrow.Cells(2).Value, "MMM-yyyy"))
                    ElseIf gridrow.Cells(4).Value = "Not Due" Then
                        gridrow.DefaultCellStyle.BackColor = Color.White
                        Me.cmbDueMonth.Items.Add(Format(gridrow.Cells(2).Value, "MMM-yyyy"))
                    End If
                Next

                If Me.pvtScheduleList.Rows.Count - CountPaidSchedule > 0 Then
                    Me.txtPaymentBy.Enabled = True
                    Me.txtPhoneNo.Enabled = True
                    Me.txtAddress.Enabled = True
                    Me.cmbPurpose.Enabled = True
                    'Me.cmbDueMonth.Enabled = True
                    Me.txtAmount.Enabled = True
                    Me.btnAddGrid.Enabled = True
                    Me.btnDelete.Enabled = True
                    Me.ckbSelf.Enabled = True

                    Me.cmbPurpose.SelectedIndex = -1
                    Me.cmbDueMonth.SelectedIndex = -1
                    Me.txtAmount.Text = ""
                End If
            End If
        End If
    End Sub

    Private Sub txtLoanNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLoanNo.TextChanged
        txtPaymentBy.Enabled = False
        txtPhoneNo.Enabled = False
        txtAddress.Enabled = False
        cmbPurpose.Enabled = False
        cmbDueMonth.Enabled = False
        txtAmount.Enabled = False
        btnAddGrid.Enabled = False
        btnDelete.Enabled = False
        ckbSelf.Enabled = False
        ckbSelf.Checked = False
        Me.cmbDueMonth.Items.Clear()
        Me.cmbDueMonth.SelectedIndex = -1
        Me.cmbPurpose.SelectedIndex = -1
        txtTotalAmount.Text = ""
        'txtTotalAmount.Enabled = False


        lblCustomerName.Text = ""
        Me.pvtLoan = New Loan()
        Me.pvtPaymentList.Clear()
        Me.dgvPaymentList.DataSource = Me.pvtPaymentList
        Me.pvtScheduleList.Clear()
        Me.dgvScheduleList.DataSource = Me.pvtScheduleList
    End Sub

    Private Sub frmCashPayment_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.dgvPaymentList.DataSource = Me.pvtPaymentList
        Me.txtTotalAmount.Text = Format(Me.pvtSum, "Tk'.' #,##0.00").ToString

        Me.dgvPaymentList.Columns(0).Width = 65
        Me.dgvPaymentList.Columns(1).Width = 148
        Me.dgvPaymentList.Columns(2).Width = 90
        Me.dgvPaymentList.Columns(3).Width = 100
        Me.dgvPaymentList.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.dgvPaymentList.Columns(3).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.dgvPaymentList.Columns(3).DefaultCellStyle.Format = "Tk'.' #,##0.00"
        Me.dgvPaymentList.Columns(4).Visible = False

        Dim listOfBank As DataTable = DataReadWrite.DepositBank()
        Me.cmbBankName.Items.Clear()
        For Each row As DataRow In listOfBank.Rows
            Me.cmbBankName.Items.Add(row.Item(0))
        Next

        Me.cmbBankName.SelectedIndex = -1
        Me.pnlBank.Visible = False

        txtPaymentBy.Enabled = False
        txtPhoneNo.Enabled = False
        txtAddress.Enabled = False
        cmbPurpose.Enabled = False
        cmbDueMonth.Enabled = False
        txtAmount.Enabled = False
        btnAddGrid.Enabled = False
        btnDelete.Enabled = False
        ckbSelf.Enabled = False

        Me.dtpPayDate.Value = DataReadWrite.GetSystemDate().Date
        Me.dtpPayDate.Enabled = False

    End Sub

    Private Sub cmbPurpose_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbPurpose.SelectedIndexChanged
        If cmbPurpose.Text = "Delayed Interest" Then
            lblDueMonth.Visible = False
            lblLabel5.Visible = False
            cmbDueMonth.Visible = False
            cmbDueMonth.SelectedIndex = -1
        Else
            lblDueMonth.Visible = True
            lblLabel5.Visible = True
            cmbDueMonth.Visible = True
        End If
    End Sub

    Private Sub btnAddGrid_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddGrid.Click
        If txtPaymentBy.Text = "" Then
            MsgBox("Please insert the payer name.", MsgBoxStyle.Information, Me.Text)
            txtPaymentBy.Focus()
        ElseIf txtAddress.Text = "" Then
            MsgBox("Please insert payer address.", MsgBoxStyle.Information, Me.Text)
            txtAddress.Focus()
        ElseIf cmbPurpose.Text = "" Then
            MsgBox("Plese select purpose from list", MsgBoxStyle.Information, Me.Text)
            cmbPurpose.Focus()
        ElseIf (cmbPurpose.Text = "Monthly Installment Payment" OrElse cmbPurpose.Text = "PEMI/IDCP Interest Payment") _
                AndAlso cmbDueMonth.Text = "" Then
            MsgBox("Please choose due month.", MsgBoxStyle.Information, Me.Text)
            cmbDueMonth.Focus()
        ElseIf txtAmount.Text = "" Then
            MsgBox("Please insert amount.", MsgBoxStyle.Information, Me.Text)
            txtAmount.Focus()
        Else
            Try
                For Each row As DataRow In Me.pvtPaymentList.Rows
                    If row.Item(2) = Me.cmbDueMonth.Text Then
                        MsgBox("You have already entered this amount.", MsgBoxStyle.Critical, Me.Text)
                        Exit Sub
                    End If
                Next

                Dim newrow As DataRow = Me.pvtPaymentList.NewRow()
                'row.Item(0) = Me.pvtPaymentList.Rows.Count + 1
                newrow.Item(1) = Me.cmbPurpose.Text
                newrow.Item(2) = Me.cmbDueMonth.Text
                newrow.Item(3) = CDbl(Me.txtAmount.Text)

                For Each gridrow As DataGridViewRow In Me.dgvScheduleList.Rows
                    If Format(gridrow.Cells(2).Value, "MMM-yyyy") = Me.cmbDueMonth.Text Then
                        gridrow.Cells(4).Value = "Added"
                        newrow.Item(4) = gridrow.Cells(5).Value
                        Exit For
                    End If
                Next

                Me.pvtPaymentList.Rows.Add(newrow)
                Me.pvtSum += newrow.Item(3)

                Me.dgvPaymentList.DataSource = Me.pvtPaymentList
                Me.txtTotalAmount.Text = Format(Me.pvtSum, "Tk'.' ##,##0.00")

                Me.cmbPurpose.SelectedIndex = -1
                Me.cmbDueMonth.SelectedIndex = -1
                Me.txtAmount.Text = ""
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Information, Me.Text)
            End Try
        End If
    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If Me.dgvPaymentList.SelectedRows.Count > 0 Then
            Me.pvtSum -= Me.dgvPaymentList.SelectedRows(0).Cells(3).Value
            Me.dgvPaymentList.Rows.Remove(Me.dgvPaymentList.SelectedRows(0))
            Me.txtTotalAmount.Text = Format(Me.pvtSum, "Tk'.' #,##0.00")

        End If
    End Sub

    Private Sub txtAmount_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtAmount.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            btnAddGrid_Click(sender, e)
        End If
    End Sub

    Private Sub dgvScheduleList_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgvScheduleList.SelectionChanged
        If Me.dgvScheduleList.SelectedRows.Count > 0 Then
            If Me.dgvScheduleList.SelectedRows(0).Cells(4).Value = "Paid" _
                OrElse Me.dgvScheduleList.SelectedRows(0).Cells(4).Value = "Added" _
                OrElse Me.dgvScheduleList.SelectedRows(0).Cells(4).Value = "Pending" Then
                Me.cmbPurpose.SelectedIndex = -1
                Me.cmbDueMonth.SelectedIndex = -1
                Me.txtAmount.Text = ""
            Else
                Select Case Me.dgvScheduleList.SelectedRows(0).Cells(1).Value
                    Case "Installment" : Me.cmbPurpose.SelectedIndex = 0
                    Case "Pre-Installment" : Me.cmbPurpose.SelectedIndex = 1
                    Case Else : Me.cmbPurpose.SelectedIndex = -1
                End Select
                Me.cmbDueMonth.Text = Format(Me.dgvScheduleList.SelectedRows(0).Cells(2).Value, "MMM-yyyy")
                Me.txtAmount.Text = Format(Me.dgvScheduleList.SelectedRows(0).Cells(3).Value, "#,##0.00")
            End If
        End If
    End Sub

    Private Sub btnPost_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPost.Click
        If Me.dgvPaymentList.RowCount > 0 Then
            Me.cmbBankName.SelectedIndex = -1
            Me.pnlBank.Visible = True
        End If
    End Sub

    Private Sub btnPrintReceipt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Me.pvtScheduleList.Rows.Count > 0 Then
            frmPaymentReceipt.MdiParent = frmHome
            frmPaymentReceipt.User = Me.pvtUser
            frmPaymentReceipt.txtLoanNo.Text = Me.txtLoanNo.Text
            frmPaymentReceipt.txtLoanNo_KeyPress(sender, New KeyPressEventArgs(Chr(Keys.Enter)))
            frmPaymentReceipt.Show()
        End If
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Me.cmbBankName.SelectedIndex = -1
        Me.pnlBank.Visible = False
    End Sub

    Private Sub btnOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOk.Click
        If cmbBankName.Text = "" Then
            MsgBox("Please choose a bank from the list.", MsgBoxStyle.Information, Me.Text)
            cmbBankName.Focus()
        Else
            If Me.pvtPaymentList.Rows.Count > 0 Then
                Dim list As DataTable = New DataTable()
                Dim datacolumn As DataColumn = New DataColumn("Purpose")
                datacolumn.DataType = System.Type.GetType("System.String")
                datacolumn.AutoIncrement = False
                datacolumn.Unique = False
                datacolumn.ReadOnly = False
                list.Columns.Add(datacolumn)

                datacolumn = New DataColumn("ScheduleId")
                datacolumn.DataType = System.Type.GetType("System.String")
                datacolumn.AutoIncrement = False
                datacolumn.Unique = False
                datacolumn.ReadOnly = False
                list.Columns.Add(datacolumn)

                datacolumn = New DataColumn("Amount")
                datacolumn.DataType = System.Type.GetType("System.Double")
                datacolumn.AutoIncrement = False
                datacolumn.Unique = False
                datacolumn.ReadOnly = False
                list.Columns.Add(datacolumn)

                For Each row As DataRow In Me.pvtPaymentList.Rows
                    Dim newrow As DataRow = list.NewRow()
                    newrow.Item(0) = row.Item("Purpose")
                    newrow.Item(1) = row.Item("ScheduleId")
                    newrow.Item(2) = row.Item("Amount")
                    list.Rows.Add(newrow)
                Next

                Dim paymentBy As String = "", address As String = "", phone As String = ""
                If Not ckbSelf.Checked Then
                    paymentBy = Me.txtPaymentBy.Text
                    address = Me.txtAddress.Text
                    phone = Me.txtPhoneNo.Text
                End If


                Me.pvtCurrentPaymentId = DataReadWrite.CashPayment(Me.pvtLoan.ID, Me.ckbSelf.Checked, paymentBy, address, _
                                         phone, list, cmbBankName.Text, Me.pvtUser)

                If Me.pvtCurrentPaymentId > 0 Then
                    Dim userlog As UserLog = New UserLog(Me.pvtUser, Me.pvtUser.GetTask("Cash Receive"), "Cash payment received against loan no. '" & Me.pvtLoan.ID & "'")
                    userlog.Add()
                    MsgBox("Successfully processed transaction.", MsgBoxStyle.Information, Me.Text)
                    txtLoanNo_KeyPress(sender, New KeyPressEventArgs(Chr(Keys.Enter)))
                    Me.pvtPaymentList.Clear()
                    Me.dgvPaymentList.DataSource = Me.pvtPaymentList

                    Me.pnlBank.Visible = False
                Else
                    MsgBox("Payment could not be received.", MsgBoxStyle.Information, Me.Text)
                End If
            End If
        End If
    End Sub

    Private Sub dgvScheduleList_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvScheduleList.CellContentClick

    End Sub
End Class