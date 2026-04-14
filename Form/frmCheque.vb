''' <summary>
''' ''' Cheque status:
''' 1. Received
''' 2. Send to Bank
''' 3. Cleared
''' 4. Bounced
''' 5. Canceled
''' </summary>
''' <remarks></remarks>
Public Class frmCheque
    Private systemDatetime As DateTime = DataReadWrite.GetSystemDate()
    Private pvtUser As User

    Private loan As Loan
    Private listOfCheque As List(Of Cheque)
    Private listOfSchedule As List(Of Schedule)

    Private sidList As List(Of String)

    Public Sub New()
        InitializeComponent()
        Me.loan = New Loan()
        Me.listOfCheque = New List(Of Cheque)
        Me.listOfSchedule = New List(Of Schedule)
        Me.sidList = New List(Of String)

        Me.pvtUser = New User()
    End Sub

    Public Sub New(ByRef user As User)
        InitializeComponent()
        Me.loan = New Loan()
        Me.listOfCheque = New List(Of Cheque)
        Me.listOfSchedule = New List(Of Schedule)
        Me.sidList = New List(Of String)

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

    Private Sub DesignChequeDatagrid()
        Me.dgvChequeList.Columns(0).Visible = False
        Me.dgvChequeList.Columns(1).Visible = False
        Me.dgvChequeList.Columns(5).Visible = False
        Me.dgvChequeList.Columns(6).Visible = False
        Me.dgvChequeList.Columns(7).Visible = False
        Me.dgvChequeList.Columns(8).Visible = False
        Me.dgvChequeList.Columns(9).Visible = False
        Me.dgvChequeList.Columns(10).Visible = False

        Me.dgvChequeList.Columns(2).HeaderText = "Chq No."
        Me.dgvChequeList.Columns(2).Width = 69
        Me.dgvChequeList.Columns(3).HeaderText = "Date"
        Me.dgvChequeList.Columns(3).Width = 82
        Me.dgvChequeList.Columns(3).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        Me.dgvChequeList.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        Me.dgvChequeList.Columns(3).DefaultCellStyle.Format = "dd-MMM-yyyy"
        Me.dgvChequeList.Columns(4).HeaderText = "Amount"
        Me.dgvChequeList.Columns(4).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.dgvChequeList.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.dgvChequeList.Columns(4).DefaultCellStyle.Format = "Tk'.' #,##0.00"
    End Sub

    Private Sub frmChequeEntry_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.dgvChequeList.DataSource = New List(Of Cheque)
        Me.DesignChequeDatagrid()

        Me.dgvSchedule.DataSource = New List(Of Schedule)
        Me.DesignScheduleDatagrid()

        Dim list As DataTable = Domain.getBankList()
        For Each row As DataRow In list.Rows
            cmbBankList.Items.Add(row.Item("BankName"))
        Next

        Me.cmbBranchList.Items.Clear()
        list = Domain.getBankBranchList()
        For Each row As DataRow In list.Rows
            cmbBranchList.Items.Add(row.Item(0))
        Next

        Me.InitLebelText()
        Me.InitInputText()

        Me.LockComponent(True)

        btnEdit.Enabled = False
        btnAdd.Enabled = False
        btnNewRow.Enabled = False
        btnDelete.Enabled = False

        ckbCheckNext.Enabled = False
        txtCheckNext.Enabled = False

        If Not Me.pvtUser.IsPermitted("Add Cheque") Then btnAdd.Visible = False
        If Not Me.pvtUser.IsPermitted("Delete Cheque") Then btnDelete.Visible = False
        If Not Me.pvtUser.IsPermitted("Edit Cheque") Then btnEdit.Visible = False

        If (btnDelete.Visible) AndAlso (btnAdd.Visible) AndAlso (Not btnEdit.Visible) Then
            btnDelete.Left = btnAdd.Left
            btnAdd.Left = btnEdit.Left
        ElseIf (btnDelete.Visible) AndAlso (Not btnAdd.Visible) AndAlso (Not btnEdit.Visible) Then
            btnDelete.Left = btnEdit.Left
        ElseIf (btnDelete.Visible) AndAlso (Not btnAdd.Visible) AndAlso (btnEdit.Visible) Then
            btnDelete.Left = btnAdd.Left
        ElseIf (Not btnDelete.Visible) AndAlso (btnAdd.Visible) AndAlso (Not btnEdit.Visible) Then
            btnAdd.Left = btnEdit.Left
        End If
    End Sub

    Private Sub InitLebelText()
        lblValueChequeNumber.Text = ""
        lblValueBank.Text = ""
        lblValueBranch.Text = ""
        lblValueAccNumber.Text = ""
        lblValueChequeStatus.Text = ""
        lblValueEntryBy.Text = ""
        lblValueEntryDate.Text = ""

        lblClientName.Text = ""
    End Sub

    Private Sub InitInputText()
        Me.dtpChqDate.Value = Me.systemDatetime
        Me.txtChqAmount.Text = ""
        Me.txtChqNumber.Text = ""
        Me.cmbBankList.Text = ""
        Me.cmbBranchList.Text = ""
        Me.txtAccNo.Text = ""
    End Sub

    Private Sub DesignScheduleDatagrid()
        Me.dgvSchedule.Columns(1).Visible = False
        Me.dgvSchedule.Columns(8).Visible = False
        Me.dgvSchedule.Columns(5).Visible = False
        Me.dgvSchedule.Columns(6).Visible = False
        Me.dgvSchedule.Columns(7).Visible = False
        Me.dgvSchedule.Columns(10).Visible = False

        Me.dgvSchedule.Columns(2).Width = 50
        Me.dgvSchedule.Columns(3).Width = 90
        Me.dgvSchedule.Columns(4).Width = 80
        Me.dgvSchedule.Columns(9).Width = 70

        Me.dgvSchedule.Columns(2).HeaderText = "No."
        Me.dgvSchedule.Columns(4).HeaderText = "Due date"
        Me.dgvSchedule.Columns(4).DefaultCellStyle.Format = "dd-MMM-yyyy"
    End Sub

    Private Sub ButtonVisibilityControl(ByVal action As String)
        If LCase(action) = "add" Then
            btnAdd.Text = "Save"
            btnClose.Text = "Cancel"

            btnDelete.Enabled = False
            btnEdit.Enabled = False
        ElseIf LCase(action) = "save" OrElse _
               LCase(action) = "update" OrElse _
               LCase(action) = "cancel" Then
            btnAdd.Text = "Add"
            btnClose.Text = "Close"
            btnEdit.Text = "Edit"
            btnNewRow.Text = "Add Row"

            btnDelete.Enabled = True
            btnAdd.Enabled = True
            btnEdit.Enabled = True
            btnEdit.Enabled = True
            rbtSingleInstall.Enabled = True
            rbtMultiInstall.Enabled = True
            rbtNonInstall.Enabled = True
            btnSelectInstallment.Enabled = True
        ElseIf LCase(action) = "edit" Then
            btnEdit.Text = "Update"
            btnClose.Text = "Cancel"
            btnNewRow.Text = "Edit Row"

            btnDelete.Enabled = False
            btnAdd.Enabled = False
            rbtSingleInstall.Enabled = False
            rbtMultiInstall.Enabled = False
            rbtNonInstall.Enabled = False
            btnSelectInstallment.Enabled = False
        End If
    End Sub

    Private Sub AddNewChequeToGrid(ByVal installNumber As Integer, ByVal bank As String, ByVal chequeDate As DateTime, ByVal amount As Decimal, _
                       ByVal branch As String, ByVal accNumber As String, ByVal chequeNumber As String, ByVal chequePurpose As String, ByVal chequeStatus As String)
        Dim gridrow As DataGridViewRow = New DataGridViewRow()
        gridrow.CreateCells(dgvChequeList)
        gridrow.Cells(0).Value = ""
        gridrow.Cells(1).Value = installNumber
        gridrow.Cells(2).Value = bank
        gridrow.Cells(3).Value = chequeDate
        gridrow.Cells(4).Value = amount
        gridrow.Cells(5).Value = branch
        gridrow.Cells(6).Value = accNumber
        gridrow.Cells(7).Value = chequeNumber
        gridrow.Cells(8).Value = chequePurpose
        gridrow.Cells(9).Value = chequeStatus
        gridrow.Cells(10).Value = pvtUser.UserName
        gridrow.Cells(11).Value = Today.Date
        gridrow.DefaultCellStyle.BackColor = Color.White
        dgvChequeList.Rows.Add(gridrow)
    End Sub

    Private Sub LockComponent(ByVal Lock As Boolean)
        gpbChqInfo.Enabled = Not Lock
        btnNewRow.Enabled = Not Lock
    End Sub

    Private Sub cmbBankList_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbBankList.SelectedIndexChanged
        'cmbBranchList.Items.Clear()
        'cmbBranchList.ResetText()

        'If cmbBankList.SelectedIndex <> -1 Then
        '    Dim branchList As DataTable = New DataTable
        'branchList = Domain.getBankBranchList(Domain.getBankCode(cmbBankList.Text))

        '    For i As Integer = 0 To branchList.Rows.Count - 1
        '        cmbBranchList.Items.Add(branchList.Rows(i).Item("BranchName"))
        '    Next
        'End If

    End Sub

    Private Sub txtLoanNo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtLoanNo.KeyPress
        If e.KeyChar = Chr(Keys.Enter) AndAlso txtLoanNo.Text <> "" Then
            Me.loan = New Loan(txtLoanNo.Text)
            Me.listOfCheque.Clear()
            Me.listOfSchedule.Clear()

            If Me.loan.Valid Then
                lblClientName.Text = Me.loan.Client.Name.FullName
                Me.dgvChequeList.DataSource = Nothing
                DataReadWrite.Assemble(Me.listOfCheque, Me.loan)

                Me.dgvChequeList.DataSource = Me.listOfCheque
                Me.DesignChequeDatagrid()

                DataReadWrite.AssembleAllSchedule(Me.listOfSchedule, Me.loan)

                btnSelectInstallment.Enabled = True
                btnAdd.Enabled = True
                btnNewRow.Enabled = False
                If Me.listOfCheque.Count > 0 Then
                    btnDelete.Enabled = True
                    btnEdit.Enabled = True
                Else
                    btnDelete.Enabled = False
                    btnEdit.Enabled = False
                    Me.InitInputText()
                End If
            Else
                Me.loan = Nothing
                lblClientName.Text = ""
            End If
            ReceivedChequeSummary()
        End If
    End Sub

    Private Sub txtChqAmount_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtChqAmount.KeyPress
        If e.KeyChar <> Chr(Keys.Enter) Then
            If e.KeyChar <> Chr(Keys.Back) Then
                Dim str As String = txtChqAmount.Text
                Dim selPos As Integer = txtChqAmount.SelectionStart
                Dim selLen As Integer = txtChqAmount.SelectionLength

                str = str.Remove(selPos, selLen).Insert(selPos, e.KeyChar)
                If DataValidation.LoanAmount(str) = False Then
                    e.KeyChar = Chr(Keys.None)
                ElseIf e.KeyChar = Chr(Keys.Space) Then
                    e.KeyChar = Chr(Keys.None)
                End If
            End If
        End If
    End Sub

    Private Sub txtChqNumber_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtChqNumber.KeyPress, txtAccNo.KeyPress
        If e.KeyChar <> Chr(Keys.Enter) Then
            If e.KeyChar <> Chr(Keys.Back) Then
                Dim str As String = txtChqNumber.Text
                Dim selPos As Integer = txtChqNumber.SelectionStart
                Dim selLen As Integer = txtChqNumber.SelectionLength

                str = str.Remove(selPos, selLen).Insert(selPos, e.KeyChar)
                If Len(str) > 20 Then
                    e.KeyChar = Chr(Keys.None)
                End If
            End If
        End If
    End Sub

    Private Sub btnAddToGrid_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNewRow.Click
        If btnNewRow.Text = "Add Row" Then
            If txtChqAmount.Text = "" AndAlso rbtNonInstall.Checked = False Then
                MsgBox("Please enter cheque amount.", MsgBoxStyle.Information, Me.Text)
                txtChqAmount.Focus()
            ElseIf txtChqNumber.Text = "" Then
                MsgBox("Please enter cheque number.", MsgBoxStyle.Information, Me.Text)
                txtChqNumber.Focus()
            ElseIf cmbBankList.Text = "" Then
                MsgBox("Please select bank name.", MsgBoxStyle.Information, Me.Text)
                cmbBankList.Focus()
            ElseIf cmbBranchList.Text = "" Then
                MsgBox("Please select branch name.", MsgBoxStyle.Information, Me.Text)
                cmbBranchList.Focus()
            ElseIf txtAccNo.Text = "" Then
                MsgBox("Please enter client's bank account number.", MsgBoxStyle.Information, Me.Text)
                txtAccNo.Focus()
            ElseIf (Not Me.rbtNonInstall.Checked) And Me.sidList.Count = 0 Then
                MsgBox("Please select installment(s) from the list.", MsgBoxStyle.Information, Me.Text)
                Me.btnSelectInstallment_Click(sender, New EventArgs)
            Else
                Dim chqDate As DateTime = Me.dtpChqDate.Value.Date
                Dim amount As Double = 0.0
                If txtChqAmount.Text.Trim <> "" Then
                    amount = CDbl(Me.txtChqAmount.Text.Trim)
                End If
                Dim chequeNumber As String = txtChqNumber.Text.Trim
                Dim bank As String = cmbBankList.Text.Trim
                Dim branch As String = cmbBranchList.Text.Trim
                Dim accountNumber As String = txtAccNo.Text.Trim

                If Me.rbtSingleInstall.Checked Then
                    Dim list As List(Of String) = New List(Of String)
                    For Each item As String In Me.sidList
                        If chequeNumber = "" Then
                            MsgBox("Auto-generated cheque number is out of range. Cheque can not be added.", _
                                   MsgBoxStyle.Information, Me.Text)
                            Exit For
                        End If

                        list.Add(item)
                        Dim cheque As Cheque = New Cheque()
                        cheque.SetRefLoan(Me.loan)
                        cheque.SetChequeType(1)
                        cheque.ChequeNumber = chequeNumber
                        cheque.ChequeDate = chqDate
                        cheque.ChequeAmount = amount
                        cheque.Bank = bank
                        cheque.Branch = branch
                        cheque.AccountNumber = accountNumber
                        cheque.SetStatus(1)
                        cheque.SetSidList(list)
                        Me.listOfCheque.Add(cheque)

                        For Each schedule As Schedule In Me.listOfSchedule
                            If schedule.ScheduleId = item Then
                                schedule.ChequeId = "0"
                                Exit For
                            End If
                        Next

                        list.Clear()
                        chqDate = chqDate.AddMonths(1)
                        chequeNumber = NextChequeNumber(chequeNumber)
                    Next
                ElseIf Me.rbtMultiInstall.Checked Then
                    Dim cheque As Cheque = New Cheque()
                    cheque.SetRefLoan(Me.loan)
                    cheque.SetChequeType(1)
                    cheque.ChequeNumber = chequeNumber
                    cheque.ChequeDate = chqDate
                    cheque.ChequeAmount = amount
                    cheque.Bank = bank
                    cheque.Branch = branch
                    cheque.AccountNumber = accountNumber
                    cheque.SetStatus(1)
                    cheque.SetSidList(Me.sidList)
                    Me.listOfCheque.Add(cheque)

                    For Each item As String In Me.sidList
                        For Each schedule As Schedule In Me.listOfSchedule
                            schedule.ChequeId = "0"
                            Exit For
                        Next
                    Next
                ElseIf Me.rbtNonInstall.Checked Then
                    Dim cheque As Cheque = New Cheque()
                    cheque.SetRefLoan(Me.loan)
                    cheque.SetChequeType(1)
                    cheque.ChequeNumber = chequeNumber
                    cheque.ChequeDate = "01/01/1900"
                    cheque.ChequeAmount = amount
                    cheque.Bank = bank
                    cheque.Branch = branch
                    cheque.AccountNumber = accountNumber
                    cheque.SetStatus(1)
                    Me.listOfCheque.Add(cheque)
                End If

                Me.sidList.Clear()
                Me.lblCount.Text = "0"
                Me.dgvChequeList.DataSource = 0
                Me.dgvChequeList.DataSource = Me.listOfCheque
                Me.DesignChequeDatagrid()
                Me.dgvChequeList.Enabled = True
                Me.InitInputText()
            End If
        ElseIf btnNewRow.Text = "Edit Row" Then
            If txtChqAmount.Text = "" Then
                MsgBox("Please enter cheque amount.", MsgBoxStyle.Information, Me.Text)
                txtChqAmount.Focus()
            ElseIf txtChqNumber.Text = "" Then
                MsgBox("Please enter cheque number.", MsgBoxStyle.Information, Me.Text)
                txtChqNumber.Focus()
            ElseIf cmbBankList.Text = "" Then
                MsgBox("Please select bank name.", MsgBoxStyle.Information, Me.Text)
                cmbBankList.Focus()
            ElseIf cmbBranchList.Text = "" Then
                MsgBox("Please select branch name.", MsgBoxStyle.Information, Me.Text)
                cmbBranchList.Focus()
            ElseIf txtAccNo.Text = "" Then
                MsgBox("Please enter client's bank account number.", MsgBoxStyle.Information, Me.Text)
                txtAccNo.Focus()
            Else
                Dim chequeId As String = Me.dgvChequeList.SelectedRows(0).Cells(0).Value

                For Each cheque As Cheque In Me.listOfCheque
                    If cheque.ChequeId = chequeId Then
                        cheque.ChequeDate = dtpChqDate.Value.Date
                        cheque.ChequeAmount = CDbl(txtChqAmount.Text)
                        cheque.ChequeNumber = txtChqNumber.Text.Trim
                        cheque.Bank = cmbBankList.Text
                        cheque.Branch = cmbBranchList.Text
                        cheque.AccountNumber = txtAccNo.Text.Trim
                        Exit For
                    End If
                Next

                Me.dgvChequeList.DataSource = 0
                Me.dgvChequeList.DataSource = Me.listOfCheque
                Me.DesignChequeDatagrid()
            End If
        End If
    End Sub

    Private Function SearchScheduleList(ByVal installNumber As Integer, ByVal purpose As String) As Boolean
        Dim found As Boolean = False

        For Each schedule As Schedule In Me.listOfSchedule
            If schedule.InstallmentNumber = installNumber And schedule.Purpose = purpose Then
                found = True
                Exit For
            End If
        Next

        Return found
    End Function

    Private Function NextChequeNumber(ByVal currentChequeNumber As String) As String
        Dim ndx As Integer = 0

        Dim numericPart As String = currentChequeNumber
        Dim initLenOfNumericPart As Integer = numericPart.Length

        While Not IsNumeric(numericPart)
            ndx += 1
            numericPart = Microsoft.VisualBasic.Right(currentChequeNumber, currentChequeNumber.Length - ndx)
            initLenOfNumericPart = numericPart.Length
        End While

        If IsNumeric(numericPart) Then
            numericPart = (CInt(numericPart) + 1).ToString
            If numericPart.Length > initLenOfNumericPart Then
                numericPart = ""
            End If
        End If

        If numericPart = "" Then
            Return numericPart
        Else
            Return Microsoft.VisualBasic.Left(currentChequeNumber, ndx) & numericPart
        End If

    End Function


    Private Sub txtLoanNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLoanNo.TextChanged
        Me.loan = New Loan()
        Me.dgvChequeList.DataSource = New List(Of Cheque)
        Me.DesignChequeDatagrid()
        Me.dgvAcknowledge.DataSource = 0

        Me.sidList.Clear()
        Me.listOfCheque.Clear()
        Me.listOfSchedule.Clear()

        InitLebelText()
        InitInputText()

        LockComponent(True)

        btnDelete.Enabled = False
        btnAdd.Enabled = False
        btnEdit.Enabled = False
    End Sub

    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click
        If btnEdit.Text = "Edit" Then
            Me.tbcCheque.SelectedIndex = 0
            Me.txtLoanNo.Enabled = False
            Me.ButtonVisibilityControl("Edit")
            Me.LockComponent(False)
            Me.btnNewRow.Text = "Edit Row"
            Me.dgvChequeList_SelectionChanged(sender, New EventArgs)
        ElseIf btnEdit.Text = "Update" Then

            If Me.UpdateCheque() Then
                MsgBox("Cheque(s) has been successfully updated.", MsgBoxStyle.Information, Me.Text)
            Else
                MsgBox("Cheque(s) coult not be updated.", MsgBoxStyle.Information, Me.Text)
                Exit Sub
            End If

            Me.ButtonVisibilityControl("Update")
            Me.LockComponent(True)

            Me.txtLoanNo_KeyPress(sender, New KeyPressEventArgs(Chr(Keys.Enter)))
            Me.InitInputText()
            Me.txtLoanNo.Enabled = True
        End If
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        If btnClose.Text = "Close" Then
            Close()
        ElseIf btnClose.Text = "Cancel" Then
            Me.LockComponent(True)
            Me.ButtonVisibilityControl("Cancel")
            Me.InitInputText()
            Me.txtLoanNo_KeyPress(sender, New KeyPressEventArgs(Chr(Keys.Enter)))
            dgvChequeList.Enabled = True
            Me.txtLoanNo.Enabled = True
            Me.panelSchedule.Visible = False
            Me.btnCancel_Click(sender, e)
        End If
    End Sub

    Private Sub btnSelectInstallment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelectInstallment.Click
        If Me.loan.Valid Then
            Me.panelSchedule.Left = 122
            Me.panelSchedule.Top = 162
            Me.panelSchedule.Visible = True
            Me.btnOk.Visible = True

            Dim list As List(Of Schedule) = New List(Of Schedule)
            If rbtInstallment.Checked Then
                For Each schedule As Schedule In Me.listOfSchedule
                    If schedule.GetPurpose = 1 AndAlso schedule.ChequeId = "" Then
                        list.Add(schedule)
                    End If
                Next
            Else
                For Each schedule As Schedule In Me.listOfSchedule
                    If schedule.GetPurpose = 2 AndAlso schedule.ChequeId = "" Then
                        list.Add(schedule)
                    End If
                Next
            End If

            Me.dgvSchedule.DataSource = list
            Me.DesignScheduleDatagrid()

            If Me.sidList.Count > 0 Then
                For Each row As DataGridViewRow In Me.dgvSchedule.Rows
                    If Me.sidList.IndexOf(row.Cells(1).Value) >= 0 Then
                        row.Cells(0).Value = True
                    End If
                Next
                Me.lblCount.Text = Me.sidList.Count.ToString
            End If
        End If
    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If btnAdd.Text = "Add" Then
            Me.txtLoanNo.Enabled = False
            Me.LockComponent(False)
            Me.ButtonVisibilityControl("Add")
        ElseIf btnAdd.Text = "Save" Then
            If Me.sidList.Count > 1 Then
                If MsgBox("You have not added cheque for " & Me.sidList.Count & " selected installment(s). " _
                          & " Do you want to continue without adding cheque(s) for selected Installment(s)?", _
                          MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.No Then
                    Exit Sub
                End If
            End If

            Dim count As Integer = 0
            For Each cheque As Cheque In Me.listOfCheque
                If cheque.ChequeId = "" Then
                    count += 1
                End If
            Next

            If count = 0 Then
                MsgBox("You have not added any cheque.", MsgBoxStyle.Information, Me.Text)
                Exit Sub
            End If

            count = Me.SaveCheque()
            If count > 0 Then
                MsgBox(count.ToString & " cheque(s) has been successfully saved.", MsgBoxStyle.Information, Me.Text)
            Else
                MsgBox("Cheque(s) coult not be saved.", MsgBoxStyle.Information, Me.Text)
                Exit Sub
            End If

            Me.LockComponent(True)
            Me.ButtonVisibilityControl("Save")
            Me.sidList.Clear()
            Me.txtLoanNo_KeyPress(sender, New KeyPressEventArgs(Chr(Keys.Enter)))
            Me.txtLoanNo.Enabled = True
        End If
    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If MsgBox("Do you want to delete selected cheque(s)?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
            If MsgBox("This action will result permanent deletion from database. Do you want to continue?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then

                Dim deleteList As DataTable = New DataTable
                Dim column As DataColumn = New DataColumn("Value")
                column.DataType = System.Type.GetType("System.String")
                deleteList.Columns.Add(column)

                For Each row As DataGridViewRow In dgvChequeList.SelectedRows
                    Dim newrow As DataRow = deleteList.NewRow()
                    newrow.Item(0) = row.Cells(0).Value
                    deleteList.Rows.Add(newrow)

                    'dgvChequeList.Rows.Remove(row)
                Next

                If DataReadWrite.Remove(deleteList) > 0 Then
                    Dim userlog As UserLog = New UserLog(Me.pvtUser, Me.pvtUser.GetTask("Delete Cheque"), "Install Number or loan number '" & Me.loan.ID & "' has been deleted")
                    userlog.Add()

                    txtLoanNo_KeyPress(sender, New KeyPressEventArgs(Chr(Keys.Enter)))
                    btnNewRow.Enabled = False
                    If Me.listOfCheque.Count > 0 Then
                        btnDelete.Enabled = True
                        btnEdit.Enabled = True
                    Else
                        btnDelete.Enabled = False
                        btnEdit.Enabled = False
                    End If

                    LockComponent(True)
                End If
            End If
        End If
    End Sub

    Private Sub ReceivedChequeSummary()
        Dim gridData As DataTable = New DataTable

        dgvAcknowledge.DataSource = DataReadWrite.ReceivedChequeSummary(Me.loan)
        If dgvAcknowledge.RowCount > 0 Then
            dgvAcknowledge.Columns(0).DefaultCellStyle.Format = "dd-MMM-yyyy"
            dgvAcknowledge.Columns(0).HeaderText = "Received Date"
            dgvAcknowledge.Columns(0).Width = 120
            dgvAcknowledge.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvAcknowledge.Columns(1).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvAcknowledge.Columns(1).Width = 90
            dgvAcknowledge.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvAcknowledge.Columns(2).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvAcknowledge.Columns(2).Width = 130
        End If
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click

        If dgvAcknowledge.RowCount > 0 Then
            Dim cryRpt As rptChqRcvAcknowledge = New rptChqRcvAcknowledge
            Dim rptForm As frmReportViewer = New frmReportViewer
            PrjDataBase.SetReportDataSource(cryRpt)
            rptForm.rvrReport.ReportSource = cryRpt

            Dim ReceivedDate As DateTime = dgvAcknowledge.CurrentRow.Cells(0).Value
            rptForm.rvrReport.SelectionFormula = "{tbl_Cheque.LoanNo}= '" & txtLoanNo.Text & "' and {tbl_Cheque.ReceiveDate} = #" & dgvAcknowledge.CurrentRow.Cells(0).Value & "# " _
                                                    & " and {tbl_Cheque.ReceivedBy} = '" & Domain.UserId(dgvAcknowledge.CurrentRow.Cells(2).Value) & "'"

            rptForm.rvrReport.Refresh()
            rptForm.Text = "Acknowledgement Preview"
            rptForm.MdiParent = frmHome
            rptForm.Dock = DockStyle.Fill

            rptForm.Show()
        End If
    End Sub

    Private Sub dgvChequeList_CellContentDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvChequeList.CellContentDoubleClick
        If Me.dgvChequeList.RowCount > 0 Then
            Dim chequeId As String = Me.dgvChequeList.CurrentRow.Cells(0).Value
            Dim sidList As List(Of String) = New List(Of String)

            For Each cheque As Cheque In Me.listOfCheque
                If cheque.ChequeId = chequeId Then
                    sidList = cheque.GetSidList()
                    Exit For
                End If
            Next

            Dim scheduleList As List(Of Schedule) = New List(Of Schedule)
            For Each item As String In sidList
                For Each schedule As Schedule In Me.listOfSchedule
                    If schedule.ScheduleId = item Then
                        scheduleList.Add(schedule)
                        Exit For
                    End If
                Next
            Next

            Me.dgvSchedule.DataSource = scheduleList
            Me.DesignScheduleDatagrid()

            Me.panelSchedule.Visible = True
            Me.panelSchedule.Top = 162
            Me.panelSchedule.Left = 122
            Me.btnOk.Visible = False
            Me.rbtInstallment.Visible = False
            Me.rbtPreInstallment.Visible = False
        End If
    End Sub

    Private Sub dgvChequeList_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgvChequeList.SelectionChanged
        Try
            If Me.dgvChequeList.RowCount > 0 Then
                lblValueChequeNumber.Text = Me.dgvChequeList.SelectedRows(0).Cells(2).Value
                lblValueBank.Text = Me.dgvChequeList.SelectedRows(0).Cells(5).Value
                lblValueBranch.Text = Me.dgvChequeList.SelectedRows(0).Cells(6).Value
                lblValueAccNumber.Text = Me.dgvChequeList.SelectedRows(0).Cells(7).Value
                lblValueChequeStatus.Text = Me.dgvChequeList.SelectedRows(0).Cells(8).Value
                If Me.dgvChequeList.SelectedRows(0).Cells(9).Value = "" Then
                    lblValueEntryBy.Text = Me.pvtUser.UserName
                Else
                    lblValueEntryBy.Text = Me.dgvChequeList.SelectedRows(0).Cells(9).Value
                End If
                If Me.dgvChequeList.SelectedRows(0).Cells(10).Value = New DateTime Then
                    lblValueEntryDate.Text = Format(Today, "dd-MMM-yyyy")
                Else
                    lblValueEntryDate.Text = Format(Me.dgvChequeList.SelectedRows(0).Cells(10).Value, "dd-MMM-yyyy")
                End If

                If btnEdit.Text = "Update" Then
                    dtpChqDate.Value = Me.dgvChequeList.SelectedRows(0).Cells(3).Value
                    txtChqAmount.Text = Me.dgvChequeList.SelectedRows(0).Cells(4).Value.ToString
                    txtChqNumber.Text = Me.dgvChequeList.SelectedRows(0).Cells(2).Value
                    cmbBankList.Text = Me.dgvChequeList.SelectedRows(0).Cells(5).Value
                    cmbBranchList.Text = Me.dgvChequeList.SelectedRows(0).Cells(6).Value
                    txtAccNo.Text = Me.dgvChequeList.SelectedRows(0).Cells(7).Value
                End If
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub RadioButton1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtSingleInstall.CheckedChanged

    End Sub

    Private Sub dgvSchedule_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvSchedule.CellContentClick
        If Me.dgvSchedule.CurrentCell.ColumnIndex = 0 Then
            Me.dgvSchedule.CurrentCell.Value = Not Me.dgvSchedule.CurrentCell.Value
            Me.lblCount.Text = CountSelectedItem()
        End If
    End Sub

    Private Function CountSelectedItem() As Integer
        Dim count As Integer = 0
        For Each row As DataGridViewRow In Me.dgvSchedule.Rows
            If row.Cells(0).Value = True Then
                count += 1
            End If
        Next
        Return count
    End Function

    Private Sub btnOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOk.Click
        Me.sidList.Clear()
        For Each row As DataGridViewRow In Me.dgvSchedule.Rows
            If row.Cells(0).Value Then
                Me.sidList.Add(row.Cells(1).Value)
            End If
        Next
        Me.panelSchedule.Visible = False
        Me.dgvSchedule.DataSource = 1
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Me.sidList.Clear()
        Me.dgvSchedule.DataSource = 1
        Me.lblCount.Text = "0"
        Me.panelSchedule.Visible = False
        Me.rbtInstallment.Visible = True
        Me.rbtPreInstallment.Visible = True
    End Sub

    Private Sub dgvChequeList_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvChequeList.CellContentClick

    End Sub

    Private Function MergeCheque() As Boolean
        
        Return True
    End Function

    Private Function SaveCheque() As Int32
        Dim list As DataTable = ChequeDatatable()
        Dim sngSdlList As DataTable = ChequeDatatable()
        Dim mltSdlList As DataTable = ChequeDatatable()
        Dim nonSdlList As DataTable = ChequeDatatable()

        For Each cheque As Cheque In Me.listOfCheque
            If cheque.ChequeId = "" Then
                If cheque.GetSidList.Count = 0 Then
                    Dim row As DataRow = nonSdlList.NewRow()
                    row.Item("ChequeId") = cheque.ChequeId
                    row.Item("Type") = cheque.GetTypeCode()
                    row.Item("ChequeNo") = cheque.ChequeNumber
                    row.Item("Bank") = cheque.Bank
                    row.Item("Branch") = cheque.Branch
                    row.Item("AccNumber") = cheque.AccountNumber
                    row.Item("Date") = cheque.ChequeDate
                    row.Item("Amount") = cheque.ChequeAmount
                    row.Item("Status") = cheque.GetStatusCode()
                    nonSdlList.Rows.Add(row)
                ElseIf cheque.GetSidList.Count = 1 Then
                    Dim row As DataRow = sngSdlList.NewRow()
                    row.Item("ChequeId") = cheque.ChequeId
                    row.Item("Type") = cheque.GetTypeCode()
                    row.Item("ChequeNo") = cheque.ChequeNumber
                    row.Item("Bank") = cheque.Bank
                    row.Item("Branch") = cheque.Branch
                    row.Item("AccNumber") = cheque.AccountNumber
                    row.Item("Date") = cheque.ChequeDate
                    row.Item("Amount") = cheque.ChequeAmount
                    row.Item("Status") = cheque.GetStatusCode()
                    row.Item("SidText") = cheque.GetSidText()
                    sngSdlList.Rows.Add(row)
                ElseIf cheque.GetSidList.Count > 1 Then
                    Dim row As DataRow = mltSdlList.NewRow()
                    row.Item("ChequeId") = cheque.ChequeId
                    row.Item("Type") = cheque.GetTypeCode()
                    row.Item("ChequeNo") = cheque.ChequeNumber
                    row.Item("Bank") = cheque.Bank
                    row.Item("Branch") = cheque.Branch
                    row.Item("AccNumber") = cheque.AccountNumber
                    row.Item("Date") = cheque.ChequeDate
                    row.Item("Amount") = cheque.ChequeAmount
                    row.Item("Status") = cheque.GetStatusCode()
                    row.Item("SidText") = cheque.GetSidText()
                    mltSdlList.Rows.Add(row)
                End If
            End If
        Next

        Dim count As Int32 = 0
        If sngSdlList.Rows.Count > 0 Then
            count += DataReadWrite.SaveCheque_SingleScheduled(Me.loan, Me.pvtUser, sngSdlList)
        End If

        If mltSdlList.Rows.Count > 0 Then
            count += DataReadWrite.SaveCheque_MultipleScheduled(Me.loan, Me.pvtUser, mltSdlList)
        End If

        If nonSdlList.Rows.Count > 0 Then
            count += DataReadWrite.SaveCheque_NonScheduled(Me.loan, Me.pvtUser, nonSdlList)
        End If

        Return count
    End Function

    Private Function UpdateCheque() As Boolean
        Dim list As DataTable = ChequeDatatable()

        For Each cheque As Cheque In Me.listOfCheque
            If cheque.ChequeId <> "" Then
                Dim row As DataRow = list.NewRow()
                row.Item("ChequeId") = cheque.ChequeId
                row.Item("ChequeNo") = cheque.ChequeNumber
                row.Item("Bank") = cheque.Bank
                row.Item("Branch") = cheque.Branch
                row.Item("AccNumber") = cheque.AccountNumber
                row.Item("Date") = cheque.ChequeDate
                row.Item("Amount") = cheque.ChequeAmount
                list.Rows.Add(row)
            End If
        Next

        Return DataReadWrite.EditCheque(Me.pvtUser, List)
    End Function

    Private Function ChequeDatatable() As DataTable
        Dim list As DataTable = New DataTable()

        Dim column As DataColumn = New DataColumn("ChequeId")
        column.DataType = System.Type.GetType("System.String")
        list.Columns.Add(column)

        column = New DataColumn("Type")
        column.DataType = System.Type.GetType("System.Int32")
        list.Columns.Add(column)

        column = New DataColumn("ChequeNo")
        column.DataType = System.Type.GetType("System.String")
        list.Columns.Add(column)

        column = New DataColumn("Bank")
        column.DataType = System.Type.GetType("System.String")
        list.Columns.Add(column)

        column = New DataColumn("Branch")
        column.DataType = System.Type.GetType("System.String")
        list.Columns.Add(column)

        column = New DataColumn("AccNumber")
        column.DataType = System.Type.GetType("System.String")
        list.Columns.Add(column)

        column = New DataColumn("Date")
        column.DataType = System.Type.GetType("System.DateTime")
        list.Columns.Add(column)

        column = New DataColumn("Amount")
        column.DataType = System.Type.GetType("System.Double")
        list.Columns.Add(column)

        column = New DataColumn("Status")
        column.DataType = System.Type.GetType("System.Int32")
        list.Columns.Add(column)

        column = New DataColumn("SidText")
        column.DataType = System.Type.GetType("System.String")
        list.Columns.Add(column)

        Return list
    End Function

    Private Sub rbtNonInstall_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtNonInstall.CheckedChanged
        btnSelectInstallment.Enabled = Not rbtNonInstall.Checked
    End Sub

    Private Sub lblCount_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles lblCount.TextChanged
        If CInt(lblCount.Text) = 1 Then
            ckbCheckNext.Enabled = True
        Else
            ckbCheckNext.Enabled = False
            ckbCheckNext.Checked = False
            txtCheckNext.Text = ""
            txtCheckNext.Enabled = False
        End If
    End Sub

    Private Sub ckbCheckNext_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ckbCheckNext.CheckedChanged
        If ckbCheckNext.Checked Then
            txtCheckNext.Enabled = True
        Else
            txtCheckNext.Enabled = False
            txtCheckNext.Text = ""
        End If
    End Sub

    Private Sub txtCheckNext_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtCheckNext.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            Dim rowindex As Integer = -1

            For Each row As DataGridViewRow In Me.dgvSchedule.Rows
                If row.Cells(0).Value Then
                    rowindex = row.Index
                End If
            Next

            For i As Integer = rowindex To rowindex + CInt(txtCheckNext.Text)
                Me.dgvSchedule.Rows(i).Cells(0).Value = True
            Next

            Me.lblCount.Text = CountSelectedItem()
        End If
    End Sub

    Private Sub txtCheckNext_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCheckNext.TextChanged

    End Sub

    Private Sub rbtPreInstallment_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtPreInstallment.CheckedChanged
        Me.btnSelectInstallment_Click(sender, e)
    End Sub


    Private Sub btnPrintCheque_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrintCheque.Click

        Dim cryRpt As ReportChequePrint = New ReportChequePrint
        Dim rptForm As frmReportViewer = New frmReportViewer
        rptForm.MdiParent = frmHome

        rptForm.Dock = DockStyle.Fill
        PrjDataBase.SetReportDataSource(cryRpt)
        rptForm.rvrReport.ReportSource = cryRpt

        cryRpt.SetParameterValue(0, txtLoanNo.Text.Trim)
        cryRpt.SetParameterValue(1, dgvAcknowledge.CurrentRow.Cells(0).Value)
        cryRpt.SetParameterValue(2, dgvAcknowledge.CurrentRow.Cells(2).Value)

        rptForm.Text = "Cheque Print Preview"

        rptForm.Show()
    End Sub
End Class

