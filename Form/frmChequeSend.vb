Public Class frmChequeSend
    Private WithEvents listOfCheque As DataTable
    Private pvtUser As User

    Public Sub New()
        ' This call is required by the Windows Form Designer.
        InitializeComponent()
        Me.listOfCheque = New DataTable()
        Me.InitChequeList()
        cmbBranchName.Enabled = False
        cmbProduct.Enabled = False
        cmbLoanNumber.Enabled = False

        Me.pvtUser = New User()
    End Sub

    Public Sub New(ByRef user As User)
        ' This call is required by the Windows Form Designer.
        InitializeComponent()
        ' Add any initialization after the InitializeComponent() call.


        Me.listOfCheque = New DataTable()
        Me.InitChequeList()

        'cmbBranchName.Enabled = False
        'cmbProduct.Enabled = False
        cmbLoanNumber.Enabled = False

        Me.pvtUser = user
    End Sub

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property

    Private Sub InitChequeList()
        Dim column As DataColumn = New DataColumn("Check")
        column.DataType = System.Type.GetType("System.Boolean")
        column.DefaultValue = True
        column.Unique = False
        column.AutoIncrement = False
        column.ReadOnly = False
        Me.listOfCheque.Columns.Add(column)

        column = New DataColumn("LoanNo")
        column.DataType = System.Type.GetType("System.String")
        column.Unique = False
        column.AutoIncrement = False
        column.ReadOnly = True
        Me.listOfCheque.Columns.Add(column)

        column = New DataColumn("Client Name")
        column.DataType = System.Type.GetType("System.String")
        column.Unique = False
        column.AutoIncrement = False
        column.ReadOnly = True
        Me.listOfCheque.Columns.Add(column)

        column = New DataColumn("Inst No.")
        column.DataType = System.Type.GetType("System.Int32")
        column.Unique = False
        column.AutoIncrement = False
        column.ReadOnly = True
        Me.listOfCheque.Columns.Add(column)

        column = New DataColumn("Purpose")
        column.DataType = System.Type.GetType("System.String")
        column.Unique = False
        column.AutoIncrement = False
        column.ReadOnly = True
        Me.listOfCheque.Columns.Add(column)

        column = New DataColumn("Chq No.")
        column.DataType = System.Type.GetType("System.String")
        column.Unique = False
        column.AutoIncrement = False
        Me.listOfCheque.Columns.Add(column)

        column = New DataColumn("Bank")
        column.DataType = System.Type.GetType("System.String")
        column.Unique = False
        column.AutoIncrement = False
        'column.ReadOnly = True
        Me.listOfCheque.Columns.Add(column)

        column = New DataColumn("Amount")
        column.DataType = System.Type.GetType("System.Decimal")
        column.Unique = False
        column.AutoIncrement = False
        'column.ReadOnly = True
        Me.listOfCheque.Columns.Add(column)

        column = New DataColumn("Chq Date")
        column.DataType = System.Type.GetType("System.DateTime")
        column.Unique = False
        column.AutoIncrement = False
        'column.ReadOnly = True
        Me.listOfCheque.Columns.Add(column)

        column = New DataColumn("Deposit Bank")
        column.DataType = System.Type.GetType("System.String")
        column.Unique = False
        column.AutoIncrement = False
        column.ReadOnly = False
        Me.listOfCheque.Columns.Add(column)

        column = New DataColumn("Branch")
        column.DataType = System.Type.GetType("System.String")
        column.Unique = False
        column.AutoIncrement = False
        column.ReadOnly = False
        Me.listOfCheque.Columns.Add(column)

        column = New DataColumn("Product")
        column.DataType = System.Type.GetType("System.String")
        column.Unique = False
        column.AutoIncrement = False
        column.ReadOnly = False
        Me.listOfCheque.Columns.Add(column)

        column = New DataColumn("Cheque Id")
        column.DataType = System.Type.GetType("System.String")
        column.Unique = False
        column.AutoIncrement = False
        column.ReadOnly = True
        Me.listOfCheque.Columns.Add(column)

        column = New DataColumn("A/C Number")
        column.DataType = System.Type.GetType("System.String")
        column.Unique = False
        column.AutoIncrement = False
        'column.ReadOnly = True
        Me.listOfCheque.Columns.Add(column)

        column = New DataColumn("Cheque Branch")
        column.DataType = System.Type.GetType("System.String")
        column.Unique = False
        column.AutoIncrement = False
        'column.ReadOnly = True
        Me.listOfCheque.Columns.Add(column)
    End Sub

    Private Sub frmChequeSend_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.panelCheque.Visible = False
        Dim listOfBank As DataTable = DataReadWrite.DepositBank()

        If listOfBank IsNot Nothing Then
            For Each row As DataRow In listOfBank.Rows
                cmbDepositBank.Items.Add(row.Item(0))
            Next
        End If

        Dim listOfBranch As DataTable = Domain.getBranchList
        cmbBranchName.Items.Add("All Branch")
        If listOfBranch IsNot Nothing Then
            For Each row As DataRow In listOfBranch.Rows
                cmbBranchName.Items.Add(row.Item(0))
            Next
        End If

        Dim listOfProduct As DataTable = Domain.getProductGroupNameList
        cmbProduct.Items.Add("All Product")
        If listOfProduct IsNot Nothing Then
            For Each row As DataRow In listOfProduct.Rows
                cmbProduct.Items.Add(row.Item(0))
            Next
        End If

        dgvChequeList.DataSource = Me.listOfCheque
        dgvChequeList.Columns(0).Width = 20
        Me.dgvChequeList.Columns(0).HeaderText = ""
        dgvChequeList.Columns(1).Width = 95
        dgvChequeList.Columns(5).Width = 125
        dgvChequeList.Columns(7).Width = 115

        dgvChequeList.Columns(2).Visible = False
        dgvChequeList.Columns(3).Visible = False
        dgvChequeList.Columns(4).Visible = False
        dgvChequeList.Columns(6).Visible = False
        dgvChequeList.Columns(8).Visible = False

        dgvChequeList.Columns(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvChequeList.Columns(7).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight

        dgvChequeList.Columns(7).DefaultCellStyle.Format = "Tk #,###.00"

        dgvChequeList.Columns(9).Visible = False
        dgvChequeList.Columns(10).Visible = False
        dgvChequeList.Columns(11).Visible = False
        dgvChequeList.Columns(12).Visible = False
        dgvChequeList.Columns(13).Visible = False
        dgvChequeList.Columns(14).Visible = False

        lblValueLoanNumber.Text = ""
        lblValueClientName.Text = ""
        lblValueInstallNumber.Text = ""
        lblValuePurpose.Text = ""
        lblValueChequeNumber.Text = ""
        lblValueBank.Text = ""
        lblValueBranch.Text = ""
        lblValueChequeDate.Text = ""

        If Not Me.pvtUser.IsPermitted("Cheque Encashment") Then
            btnProcess.Visible = False
            dtpDepositDate.Enabled = False
            cmbDepositBank.Enabled = False
        End If

    End Sub

    Private Sub btnShow_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnShow.Click
        If cmbBranchName.SelectedIndex = -1 Then
            MsgBox("Please select branch name.", MsgBoxStyle.Information, Me.Text)
            cmbBranchName.Focus()
        ElseIf cmbProduct.SelectedIndex = -1 Then
            MsgBox("Please select product name.", MsgBoxStyle.Information, Me.Text)
            cmbProduct.Focus()
        Else
            Me.listOfCheque.Clear()
            If Me.rbtFreshCheque.Checked Then
                DataReadWrite.ListOfChequeForEncash(cmbBranchName.Text, cmbProduct.Text, dtpFromDate.Value.Date, dtpToDate.Value.Date, Me.listOfCheque)
            ElseIf Me.rbtDishonorCheque.Checked Then
                DataReadWrite.ListOfDishonouredChequeForEncash(cmbBranchName.Text, cmbProduct.Text, dtpFromDate.Value.Date, dtpToDate.Value.Date, Me.listOfCheque)
            End If

            If Me.listOfCheque.Rows.Count > 0 Then
                cmbBranchName.Enabled = True
                cmbLoanNumber.Enabled = True
                cmbProduct.Enabled = True
                cmbChequeBank.Enabled = True

                Me.lblCheckedCount.Text = Me.CountSelectedRows().ToString & " Cheque(s) Selected"
                Me.lblTotalAmount.Text = "Total Amount  :  " & Format(Me.AmountTotal(), "Tk'.' #,##0.00")
                'cmbBranchName.SelectedIndex = 0
                'cmbProduct.SelectedIndex = 0
                chkAllSelect.Checked = False

                Dim distinctTable As DataTable = Me.listOfCheque.DefaultView.ToTable(True, "LoanNo")
                cmbLoanNumber.Items.Clear()
                If distinctTable.Rows.Count > 0 Then
                    For Each row As DataRow In distinctTable.Rows
                        cmbLoanNumber.Items.Add(row.Item(0))
                    Next
                End If

                cmbChequeBank.Items.Clear()
                cmbChequeBank.Items.Add("All Banks")
                distinctTable = Me.listOfCheque.DefaultView.ToTable(True, "Bank")
                If distinctTable.Rows.Count > 0 Then
                    For Each row As DataRow In distinctTable.Rows
                        cmbChequeBank.Items.Add(row.Item(0))
                    Next
                End If
                Me.cmbChequeBank.SelectedIndex = 0
            Else
                Me.lblCheckedCount.Text = Me.CountSelectedRows().ToString & " Cheque(s) Selected"
                Me.lblTotalAmount.Text = "Total Amount  :  " & Format(Me.AmountTotal(), "Tk'.' #,##0.00")
                'cmbBranchName.Enabled = False
                cmbLoanNumber.Enabled = False
                'cmbProduct.Enabled = False
                cmbChequeBank.Enabled = False
            End If
        End If
    End Sub

    Private Sub SelectChequeList()
        If Me.listOfCheque.Rows.Count > 0 Then
            Dim view As DataView = New DataView(Me.listOfCheque)
            'If cmbBranchName.SelectedIndex > 0 Then
            '    view.RowFilter = "Branch = '" & cmbBranchName.Text & "'"
            'End If

            'If cmbProduct.SelectedIndex > 0 Then
            '    If view.RowFilter <> "" Then
            '        view.RowFilter &= " And Product = '" & cmbProduct.Text & "'"
            '    Else
            '        view.RowFilter &= "Product = '" & cmbProduct.Text & "'"
            '    End If
            'End If

            If cmbChequeBank.SelectedIndex > 0 Then
                view.RowFilter = "Bank='" & cmbChequeBank.SelectedItem & "'"
                'If view.RowFilter <> "" Then
                '    view.RowFilter &= " And Bank='" & cmbChequeBank.SelectedItem & "'"
                'Else
                '    view.RowFilter = "Bank='" & cmbChequeBank.SelectedItem & "'"
                'End If
            End If

            dgvChequeList.DataSource = view

            'lblRecordCount.Text = dgvChequeList.RowCount.ToString
            'Else
            'lblRecordCount.Text = "0"

            Me.cmbLoanNumber.Text = ""
        End If

    End Sub

    Private Sub cmbLoanNumber_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbLoanNumber.SelectedIndexChanged
        If Me.listOfCheque.Rows.Count > 0 Then
            'cmbBranchName.SelectedIndex = 0
            'cmbProduct.SelectedIndex = 0

            Dim view As DataView = New DataView(Me.listOfCheque)
            view.RowFilter = "LoanNo = '" & cmbLoanNumber.Text & "'"
            dgvChequeList.DataSource = view

            If dgvChequeList.RowCount > 0 Then
                lblRecordCount.Text = dgvChequeList.RowCount.ToString
                Me.lblCheckedCount.Text = Me.CountSelectedRows().ToString
            Else
                Me.lblCheckedCount.Text = Me.CountSelectedRows().ToString & " Cheque(s) Selected"
                Me.lblTotalAmount.Text = "Total Amount  :  " & Format(Me.AmountTotal(), "Tk'.' #,##0.00")
            End If
        End If
    End Sub

    Private Sub btnProcess_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProcess.Click
        Dim view As DataView = New DataView(Me.listOfCheque)
        view.RowFilter = "[Check] = 1"
        If view.Count > 0 Then
            If cmbDepositBank.Text = "" Then
                MsgBox("Please select a name of Deposit Bank.", MsgBoxStyle.Information, Me.Text)
            Else

                If DataReadWrite.EncashCheque(Me.listOfCheque, Me.cmbDepositBank.Text, Me.dtpDepositDate.Value.Date, _
                                              Me.rbtFreshCheque.Checked) Then
                    Dim userlog As UserLog = New UserLog(Me.pvtUser, Me.pvtUser.GetTask("Cheque Send"), "Cheque Send to Bank.")
                    userlog.Add()

                    MsgBox("The selected cheque(s) has been posted successfully for further processing.", MsgBoxStyle.Information, Me.Text)
                    Me.listOfCheque.Clear()
                    Me.dgvChequeList.DataSource = Me.listOfCheque
                    Me.cmbDepositBank.SelectedIndex = -1
                    Me.lblCheckedCount.Text = "0"
                End If
            End If
        End If
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Dispose()
    End Sub

    'Private Sub cmbDepositBank_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbDepositBank.SelectedIndexChanged
    '    If dgvChequeList.RowCount = 0 Then
    '        MsgBox("There is no cheque to send bank.", MsgBoxStyle.Critical, Me.Text)
    '    ElseIf cmbDepositBank.SelectedIndex = -1 Then
    '        MsgBox("Please select a depost bank from drop-down list.", MsgBoxStyle.Information, Me.Text)
    '    Else

    '        Dim depositBank As String = cmbDepositBank.Text
    '        For Each row As DataRow In listOfCheque.Rows
    '            If row.Item(0) Then
    '                If row.Item(9) = "" Then
    '                    row.Item(9) = depositBank
    '                Else
    '                    Dim msg As String = "Cheque No. " & row.Item("Chq No.") & " of loan number " & row.Item(1) _
    '                                        & " has already assigned for beign placed in " & row.Item(9) & ". Do you want" _
    '                                        & " to change the previous assignment?"
    '                    If MsgBox(msg, MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
    '                        row.Item(9) = depositBank
    '                    End If
    '                End If
    '            Else
    '                If row.Item(9) <> "" Then
    '                    row.Item(9) = ""
    '                End If
    '            End If
    '        Next
    '    End If
    'End Sub

    Private Sub dgvChequeList_CellContentDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvChequeList.CellContentDoubleClick
        If Me.dgvChequeList.RowCount > 0 Then
            Me.panelCheque.Visible = True
            If Me.dgvChequeList.CurrentRow.Cells(12).Value <> "" Then
                Me.dtpEditDate.MinDate = Me.dgvChequeList.CurrentRow.Cells(8).Value
                Me.dtpEditDate.Value = Me.dgvChequeList.CurrentRow.Cells(8).Value
                Me.txtEditAmount.Text = Format(Me.dgvChequeList.CurrentRow.Cells(7).Value, "#.00")
                Me.txtEditChequeNumber.Text = Me.dgvChequeList.CurrentRow.Cells(5).Value
                Me.txtEditBank.Text = Me.dgvChequeList.CurrentRow.Cells(6).Value
                Me.txtEditBranch.Text = Me.dgvChequeList.CurrentRow.Cells(14).Value
                Me.txtEditACNumber.Text = Me.dgvChequeList.CurrentRow.Cells(13).Value
                Me.dgvChequeList.Enabled = False
                Me.dtpEditDate.Focus()
            End If
        End If
    End Sub

    Private Sub dgvChequeList_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgvChequeList.SelectionChanged
        If dgvChequeList.RowCount > 0 Then
            lblValueLoanNumber.Text = dgvChequeList.CurrentRow.Cells(1).Value
            lblValueClientName.Text = dgvChequeList.CurrentRow.Cells(2).Value
            lblValueInstallNumber.Text = dgvChequeList.CurrentRow.Cells(3).Value
            lblValuePurpose.Text = dgvChequeList.CurrentRow.Cells(4).Value
            lblValueChequeNumber.Text = dgvChequeList.CurrentRow.Cells(5).Value
            lblValueBank.Text = dgvChequeList.CurrentRow.Cells(6).Value
            lblValueBranch.Text = dgvChequeList.CurrentRow.Cells(14).Value
            lblValueChequeDate.Text = Format(dgvChequeList.CurrentRow.Cells(8).Value, "dd-MMM-yyyy")
        End If
    End Sub

    Private Sub chkAllSelect_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllSelect.CheckedChanged
        For Each row As DataGridViewRow In Me.dgvChequeList.Rows
            Dim view As DataView = New DataView(Me.listOfCheque)
            view.RowFilter = "[Cheque Id] = '" & row.Cells("Cheque Id").Value & "'"
            view.Item(0).Item(0) = chkAllSelect.Checked
        Next

        Me.lblCheckedCount.Text = Me.CountSelectedRows().ToString & " Cheque(s) Selected"
        Me.lblTotalAmount.Text = "Total Amount  :  " & Format(Me.AmountTotal(), "Tk'.' #,##0.00")
    End Sub

    Private Sub cmbChequeBank_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbChequeBank.SelectedIndexChanged
        Me.SelectChequeList()
        Me.lblCheckedCount.Text = "0 Cheque(s) Selected"
        Me.lblTotalAmount.Text = "Total Amount  :  Tk. 0.00"
    End Sub

    Private Sub dgvChequeList_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvChequeList.CellContentClick
        If Me.dgvChequeList.RowCount > 0 Then
            If Me.dgvChequeList.CurrentCell.ColumnIndex = 0 Then
                Me.dgvChequeList.CurrentCell.Value = Not Me.dgvChequeList.CurrentCell.Value

                Dim view As DataView = New DataView(Me.listOfCheque)
                view.RowFilter = "[Cheque Id]='" & Me.dgvChequeList.CurrentRow.Cells(12).Value & "'"
                If view.Count > 1 Then
                    Dim chequeId As String = Me.dgvChequeList.CurrentRow.Cells(12).Value
                    For Each row As DataGridViewRow In Me.dgvChequeList.Rows()
                        If row.Cells(12).Value = chequeId Then
                            row.Cells(0).Value = Me.dgvChequeList.CurrentCell.Value
                        End If
                    Next
                End If
                Me.lblCheckedCount.Text = CountSelectedRows().ToString & "  Cheque(s) Selected"
                Me.lblTotalAmount.Text = "Total Amount  :  " & Format(AmountTotal(), "Tk'.' #,##0.00")
            End If
        End If
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Me.panelCheque.Visible = False
        Me.dtpEditDate.MinDate = Me.dtpFromDate.Value.Date
        Me.dtpEditDate.Value = Me.dtpFromDate.Value.Date
        Me.txtEditAmount.Text = ""
        Me.txtEditChequeNumber.Text = ""
        Me.txtEditBank.Text = ""
        Me.txtEditBranch.Text = ""
        Me.txtEditACNumber.Text = ""
        Me.dgvChequeList.Enabled = True
    End Sub

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Dim result As Integer = DataReadWrite.EditSingleCheque(Me.dgvChequeList.CurrentRow.Cells(12).Value, dtpEditDate.Value.Date, _
                                                               CDbl(txtEditAmount.Text), txtEditChequeNumber.Text, txtEditBank.Text, _
                                                               txtEditBranch.Text, txtEditACNumber.Text, Me.pvtUser)
        If result > 0 Then
            If Me.dtpEditDate.Value.Date <= Me.dtpToDate.Value.Date Then
                Me.dgvChequeList.CurrentRow.Cells(8).Value = Me.dtpEditDate.Value.Date
                Me.dgvChequeList.CurrentRow.Cells(7).Value = CDbl(Me.txtEditAmount.Text)
                Me.dgvChequeList.CurrentRow.Cells(5).Value = Me.txtEditChequeNumber.Text
                Me.dgvChequeList.CurrentRow.Cells(6).Value = Me.txtEditBank.Text
                Me.dgvChequeList.CurrentRow.Cells(14).Value = Me.txtEditBranch.Text
                Me.dgvChequeList.CurrentRow.Cells(13).Value = Me.txtEditACNumber.Text

                Me.dgvChequeList_SelectionChanged(sender, e)
            Else
                Me.dgvChequeList.Rows.Remove(Me.dgvChequeList.CurrentRow)
            End If

            Me.panelCheque.Visible = False
            Me.dtpEditDate.MinDate = Me.dtpFromDate.Value.Date
            Me.dtpEditDate.Value = Me.dtpFromDate.Value.Date
            Me.txtEditAmount.Text = ""
            Me.txtEditChequeNumber.Text = ""
            Me.txtEditBank.Text = ""
            Me.txtEditBranch.Text = ""
            Me.txtEditACNumber.Text = ""
            Me.dgvChequeList.Enabled = True

            Me.lblCheckedCount.Text = Me.CountSelectedRows().ToString
            Me.lblRecordCount.Text = Me.dgvChequeList.RowCount.ToString
        End If
    End Sub

    Private Sub dgvChequeList_DataSourceChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgvChequeList.DataSourceChanged
        Me.lblRecordCount.Text = Me.dgvChequeList.RowCount.ToString
    End Sub

    Private Function CountSelectedRows() As Integer
        Dim count As Integer = 0
        For Each row As DataGridViewRow In Me.dgvChequeList.Rows
            If row.Cells(0).Value Then
                count += 1
            End If
        Next

        Return count
    End Function

    Private Function AmountTotal() As Double
        Dim amount As Double = 0.0
        For Each row As DataGridViewRow In Me.dgvChequeList.Rows
            If row.Cells(0).Value Then
                amount += row.Cells(7).Value
            End If
        Next

        Return amount
    End Function

    Private Sub dtpFromDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpFromDate.ValueChanged
        Me.listOfCheque.Clear()
        Me.cmbChequeBank.Items.Clear()
        Me.cmbChequeBank.SelectedIndex = -1
        Me.cmbLoanNumber.Text = ""
        lblValueLoanNumber.Text = ""
        lblValueClientName.Text = ""
        lblValueInstallNumber.Text = ""
        lblValuePurpose.Text = ""
        lblValueChequeNumber.Text = ""
        lblValueBank.Text = ""
        lblValueBranch.Text = ""
        lblValueChequeDate.Text = ""
        Me.cmbDepositBank.SelectedIndex = -1
        Me.lblCheckedCount.Text = "0 Cheque(s) Selected"
        Me.lblTotalAmount.Text = "Total Amount  :  Tk. 0.00"
    End Sub

    Private Sub dtpToDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpToDate.ValueChanged
        Me.listOfCheque.Clear()
        Me.cmbChequeBank.Items.Clear()
        Me.cmbChequeBank.SelectedIndex = -1
        Me.cmbLoanNumber.Text = ""
        lblValueLoanNumber.Text = ""
        lblValueClientName.Text = ""
        lblValueInstallNumber.Text = ""
        lblValuePurpose.Text = ""
        lblValueChequeNumber.Text = ""
        lblValueBank.Text = ""
        lblValueBranch.Text = ""
        lblValueChequeDate.Text = ""
        Me.cmbDepositBank.SelectedIndex = -1
        Me.lblCheckedCount.Text = "0 Cheque(s) Selected"
        Me.lblTotalAmount.Text = "Total Amount  :  Tk. 0.00"
    End Sub

    Private Sub cmbBranchName_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbBranchName.SelectedIndexChanged
        Me.listOfCheque.Clear()
        Me.cmbChequeBank.Items.Clear()
        Me.cmbChequeBank.SelectedIndex = -1
        Me.cmbLoanNumber.Text = ""
        lblValueLoanNumber.Text = ""
        lblValueClientName.Text = ""
        lblValueInstallNumber.Text = ""
        lblValuePurpose.Text = ""
        lblValueChequeNumber.Text = ""
        lblValueBank.Text = ""
        lblValueBranch.Text = ""
        lblValueChequeDate.Text = ""
        Me.cmbDepositBank.SelectedIndex = -1
        Me.lblCheckedCount.Text = "0 Cheque(s) Selected"
        Me.lblTotalAmount.Text = "Total Amount  :  Tk. 0.00"
    End Sub

    Private Sub cmbProduct_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbProduct.SelectedIndexChanged
        Me.listOfCheque.Clear()
        Me.cmbChequeBank.Items.Clear()
        Me.cmbLoanNumber.Text = ""
        lblValueLoanNumber.Text = ""
        lblValueClientName.Text = ""
        lblValueInstallNumber.Text = ""
        lblValuePurpose.Text = ""
        lblValueChequeNumber.Text = ""
        lblValueBank.Text = ""
        lblValueBranch.Text = ""
        lblValueChequeDate.Text = ""
        Me.cmbDepositBank.SelectedIndex = -1
        Me.lblCheckedCount.Text = "0 Cheque(s) Selected"
        Me.lblTotalAmount.Text = "Total Amount  :  Tk. 0.00"
    End Sub

    Private Sub txtSelectXrow_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtSelectXrow.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            If IsNumeric(txtSelectXrow.Text.Trim) Then
                Dim count As Integer = CInt(txtSelectXrow.Text.Trim)
                If count > CInt(lblRecordCount.Text) Then
                    Me.txtSelectXrow.Text = Me.dgvChequeList.RowCount.ToString
                    Me.chkAllSelect.Checked = True
                Else
                    Me.chkAllSelect.Checked = False
                    Me.chkAllSelect_CheckedChanged(sender, e)
                    For i As Integer = 0 To count - 1
                        Me.dgvChequeList.Rows(i).Cells(0).Value = True
                    Next

                    Me.lblCheckedCount.Text = Me.CountSelectedRows().ToString
                End If

            Else
                MsgBox("Please input a number.", MsgBoxStyle.Information, Me.Text)
                Me.txtSelectXrow.Text = ""
                Me.txtSelectXrow.Focus()
            End If
        End If
    End Sub

    Private Sub txtSelectXrow_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSelectXrow.LostFocus
        Me.txtSelectXrow.Text = ""
    End Sub

    Private Sub txtSelectXrow_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSelectXrow.TextChanged

    End Sub

    Private Sub rbtDishonorCheque_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtDishonorCheque.CheckedChanged
        If rbtDishonorCheque.Checked Then
            Me.Label2.Text = "Dishond. Date"
            Me.ClearRecord()
        Else
            Me.Label2.Text = "Cheque Date"
            Me.ClearRecord()
        End If
    End Sub

    Private Sub ClearRecord()
        Me.listOfCheque.Clear()
        Me.cmbChequeBank.Items.Clear()
        Me.cmbChequeBank.SelectedIndex = -1
        Me.cmbLoanNumber.Text = ""
        lblValueLoanNumber.Text = ""
        lblValueClientName.Text = ""
        lblValueInstallNumber.Text = ""
        lblValuePurpose.Text = ""
        lblValueChequeNumber.Text = ""
        lblValueBank.Text = ""
        lblValueBranch.Text = ""
        lblValueChequeDate.Text = ""
        Me.lblCheckedCount.Text = "0 Cheque(s) Selected"
        Me.lblTotalAmount.Text = "Total Amount  :  Tk. 0.00"
        Me.cmbDepositBank.SelectedIndex = -1
    End Sub
End Class