Public Class frmDishonorListFollowup
    Private pvtItemCount As Integer
    Private pvtDishonorList As DataTable
    Private pvtUser As User
    Private pvtSysDateTime As DateTime
    Private varLoan As Loan
    Private varFollowup As Followup


    Public Sub New()
        InitializeComponent()
        Me.varLoan = New Loan()
        Me.pvtItemCount = 0
        Me.pvtDishonorList = New DataTable()
        Me.pvtUser = New User()
        Me.pvtSysDateTime = DataReadWrite.GetSystemDate()
        Me.varFollowup = New Followup(Me.varLoan, Me.pvtUser)

    End Sub

    Public Sub New(ByRef user As User)
        InitializeComponent()
        Me.pvtItemCount = 0
        Me.pvtDishonorList = New DataTable()
        Me.pvtUser = pvtUser
        Me.pvtSysDateTime = DataReadWrite.GetSystemDate()
    End Sub

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property
    Private Sub frmRecoveryFollowup_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.dtpFromDate.Value = DateSerial(Year(pvtSysDateTime), Month(pvtSysDateTime), 1)

        panelHistory.Left = 307
        Me.Width = 782
        panelHistory.Visible = False

        Dim list As DataTable = New DataTable()
        list = Domain.ContactModeList()

        For Each row As DataRow In list.Rows
            cmbContactMode.Items.Add(row.Item(0))
        Next

        list = Domain.ContactWithList()
        For Each row As DataRow In list.Rows()
            cmbContactWith.Items.Add(row.Item(0))
        Next

        list = Domain.ContactOutcomeList()
        For Each row As DataRow In list.Rows()
            cmbOutcome.Items.Add(row.Item(0))
        Next

        Dim font As Font = New Font("Arial", 11, FontStyle.Bold, GraphicsUnit.Pixel, New System.Byte)

        Dim item As ColumnHeader = New ColumnHeader()
        item.Text = "Contact Info"
        item.Width = 115


        Dim colon As ColumnHeader = New ColumnHeader
        colon.Text = ""
        colon.Width = 15

        Dim details As ColumnHeader = New ColumnHeader
        details.Text = ""
        details.Width = 278

        lsvContactList.Columns.Add(item)
        lsvContactList.Columns.Add(colon)
        lsvContactList.Columns.Add(details)

        lsvContactList.View = View.Details

        item = New ColumnHeader
        item.Text = "Loan Summary"
        item.Width = 115

        colon = New ColumnHeader
        colon.Text = ""
        colon.Width = 15

        details = New ColumnHeader
        details.Text = ""
        details.Width = 278

        lsvPaymentRecord.Columns.Add(item)
        lsvPaymentRecord.Columns.Add(colon)
        lsvPaymentRecord.Columns.Add(details)
        lsvPaymentRecord.View = View.Details

        item = New ColumnHeader
        item.Text = "ChequeInfo"
        item.Width = 115

        colon = New ColumnHeader
        colon.Text = ""
        colon.Width = 15

        details = New ColumnHeader
        details.Text = ""
        details.Width = 278

        lsvChequeInfo.Columns.Add(item)
        lsvChequeInfo.Columns.Add(colon)
        lsvChequeInfo.Columns.Add(details)
        lsvChequeInfo.View = View.Details

        If Not Me.pvtUser.IsPermitted("Add Followup") Then btnSave.Visible = False
    End Sub

    Private Sub txtLoanNo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtLoanNo.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            'Me.varLoan = New Loan(Me.txtLoanNo.Text.Trim)
            'Me.varFollowup = New Followup(Me.varLoan, Me.pvtUser)

            Dim list As DataTable = DataReadWrite.ClientInformationForFollowup(txtLoanNo.Text.Trim)
            Dim item As ListViewItem
            'Dim group As ListViewGroup
            'Dim subItem As ListViewItem.ListViewSubItem
            Dim font As Font = New Font("Arial", 11, FontStyle.Bold, GraphicsUnit.Pixel, New System.Byte)
            lsvContactList.Items.Clear()
            If list.Rows.Count > 0 Then
                Me.pvtItemCount = 0
                Dim view As DataView = New DataView(list)
                view.RowFilter = "ClientType='First Client'"
                If view.Count > 0 Then
                    item = New ListViewItem(New String() {"First Client", "", "___________________________________________"})
                    item.Font = New Font("Arial", 11, FontStyle.Underline + FontStyle.Bold, GraphicsUnit.Pixel, New System.Byte)
                    item.ForeColor = Color.Blue
                    lsvContactList.Items.Add(item)

                    For Each row As DataRow In view.ToTable().Rows
                        item = New ListViewItem(New String() {"Name", ":", row.Item("Name")})
                        item.Font = font
                        lsvContactList.Items.Add(item)
                        If row.Item("CType") = "P" Then
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Permanent Address", ":", row.Item("PermanentAddress")}))
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Contact Address", ":", row.Item("AdditionalAddress")}))
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Phone No.", ":", row.Item("PhoneNo")}))
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Cell Phone No.", ":", row.Item("PhoneNo2")}))
                        Else
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Business Address", ":", row.Item("PermanentAddress")}))
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Additional Address", ":", row.Item("AdditionalAddress")}))
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Phone No.", ":", row.Item("PhoneNo")}))
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Additional Phone No.", ":", row.Item("PhoneNo2")}))
                        End If
                    Next

                    view.RowFilter = "ClientType='Coborrower'"
                    For Each row As DataRow In view.ToTable().Rows
                        lsvContactList.Items.Add(New ListViewItem())
                        item = New ListViewItem(New String() {"Coborrower", "", "___________________________________________"})
                        item.Font = New Font("Arial", 11, FontStyle.Underline + FontStyle.Bold, GraphicsUnit.Pixel, New System.Byte)
                        item.ForeColor = Color.Blue
                        lsvContactList.Items.Add(item)

                        item = New ListViewItem(New String() {"Name", ":", row.Item("Name")})
                        item.Font = font
                        lsvContactList.Items.Add(item)
                        If row.Item("CType") = "P" Then
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Permanent Address", ":", row.Item("PermanentAddress")}))
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Contact Address", ":", row.Item("AdditionalAddress")}))
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Phone No.", ":", row.Item("PhoneNo")}))
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Cell Phone No.", ":", row.Item("PhoneNo2")}))
                        Else
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Business Address", ":", row.Item("PermanentAddress")}))
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Additional Address", ":", row.Item("AdditionalAddress")}))
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Phone No.", ":", row.Item("PhoneNo")}))
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Additional Phone No.", ":", row.Item("PhoneNo2")}))
                        End If
                    Next

                    view.RowFilter = "ClientType<>'Coborrower' and ClientType<>'First Client'"
                    For Each row As DataRow In view.ToTable().Rows
                        lsvContactList.Items.Add(New ListViewItem())
                        item = New ListViewItem(New String() {row.Item("ClientType"), "", "___________________________________________"})
                        item.Font = New Font("Arial", 11, FontStyle.Underline + FontStyle.Bold, GraphicsUnit.Pixel, New System.Byte)
                        item.ForeColor = Color.Blue
                        lsvContactList.Items.Add(item)

                        item = New ListViewItem(New String() {"Name", ":", row.Item("Name")})
                        item.Font = font
                        lsvContactList.Items.Add(item)
                        If row.Item("CType") = "P" Then
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Permanent Address", ":", row.Item("PermanentAddress")}))
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Contact Address", ":", row.Item("AdditionalAddress")}))
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Phone No.", ":", row.Item("PhoneNo")}))
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Cell Phone No.", ":", row.Item("PhoneNo2")}))
                        Else
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Business Address", ":", row.Item("PermanentAddress")}))
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Additional Address", ":", row.Item("AdditionalAddress")}))
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Phone No.", ":", row.Item("PhoneNo")}))
                            lsvContactList.Items.Add(New ListViewItem(New String() {"Additional Phone No.", ":", row.Item("PhoneNo2")}))
                        End If
                    Next
                End If
            End If

            list = DataReadWrite.PaymentBehaviorForRecovery(txtLoanNo.Text.Trim)
            lsvPaymentRecord.Items.Clear()
            If list.Rows.Count = 1 Then
                item = New ListViewItem(New String() {"Sanction & Disburse", "", "___________________________________________"})
                item.Font = New Font("Arial", 11, FontStyle.Underline + FontStyle.Bold, GraphicsUnit.Pixel, New System.Byte)
                lsvPaymentRecord.Items.Add(item)
                lsvPaymentRecord.Items.Add(New ListViewItem(New String() {"Total Sanction", ":", Format(list.Rows(0).Item("TotalSanction"), "Tk'.' #,##0.00")}))
                lsvPaymentRecord.Items.Add(New ListViewItem(New String() {"Disbursed Amount", ":", Format(list.Rows(0).Item("TotalDisburse"), "Tk'.' #,##0.00")}))
                'lsvPaymentRecord.Items.Add(New ListViewItem(New String() {"Outstanding", ":", list.Rows(0).Item("Outstanding")}))
                lsvPaymentRecord.Items.Add(New ListViewItem())
                item = New ListViewItem(New String() {"Execution Date", "", "___________________________________________"})
                item.Font = New Font("Arial", 11, FontStyle.Underline + FontStyle.Bold, GraphicsUnit.Pixel, New System.Byte)
                lsvPaymentRecord.Items.Add(item)
                lsvPaymentRecord.Items.Add(New ListViewItem(New String() {"Execution Date", ":", Format(list.Rows(0).Item("ExecutionDate"), "dd-MMM-yyyy")}))
                lsvPaymentRecord.Items.Add(New ListViewItem(New String() {"Loan Close Date", ":", Format(list.Rows(0).Item("LoanCloseDate"), "dd-MMM-yyyy")}))

                lsvPaymentRecord.Items.Add(New ListViewItem())
                item = New ListViewItem(New String() {"Overdue Info", "", "___________________________________________"})
                item.Font = New Font("Arial", 11, FontStyle.Underline + FontStyle.Bold, GraphicsUnit.Pixel, New System.Byte)
                lsvPaymentRecord.Items.Add(item)
                'lsvPaymentRecord.Items.Add(New ListViewItem(New String() {"Next Year End", ":", list.Rows(0).Item("NextYearEnd").ToString}))
                lsvPaymentRecord.Items.Add(New ListViewItem(New String() {"No. of Overdue", ":", list.Rows(0).Item("OverdueNumber")}))
                lsvPaymentRecord.Items.Add(New ListViewItem(New String() {"Overdue Amount", ":", Format(list.Rows(0).Item("OverdueAmount"), "Tk'.' #,##0.00")}))
                lsvPaymentRecord.Items.Add(New ListViewItem(New String() {"No. of Dishonors", ":", list.Rows(0).Item("NoOfDishonor")}))
                lsvPaymentRecord.Items.Add(New ListViewItem())
                item = New ListViewItem(New String() {"Remaining Cheque", "", "___________________________________________"})
                item.Font = New Font("Arial", 11, FontStyle.Underline + FontStyle.Bold, GraphicsUnit.Pixel, New System.Byte)
                lsvPaymentRecord.Items.Add(item)
                lsvPaymentRecord.Items.Add(New ListViewItem(New String() {"Remaining Chque(s)", ":", list.Rows(0).Item("NoOfFreshCheque").ToString}))
            End If
            list = DataReadWrite.OutstandingList(Me.varLoan, Me.pvtSysDateTime)
            If list.Rows.Count > 0 Then
                lsvPaymentRecord.Items.Add(New ListViewItem())
                item = New ListViewItem(New String() {"Outstanding", "", "___________________________________________"})
                item.Font = New Font("Arial", 11, FontStyle.Underline + FontStyle.Bold, GraphicsUnit.Pixel, New System.Byte)
                lsvPaymentRecord.Items.Add(item)

                For Each row As DataRow In list.Rows
                    lsvPaymentRecord.Items.Add(New ListViewItem(New String() {row.Item(0), ":", Format(row.Item(1), "Tk'.' #,##0.00")}))
                Next
            End If
        End If
    End Sub


    Private Sub txtLoanNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLoanNo.TextChanged
        lsvContactList.Items.Clear()
        lsvPaymentRecord.Items.Clear()
    End Sub

    Private Sub dtpFromDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpFromDate.ValueChanged
        Me.pvtDishonorList.Clear()
        Me.pvtDishonorList = DataReadWrite.Followup_DishonoredChequeList(dtpFromDate.Value.Date, dtpToDate.Value.Date)
        Me.dgvList.DataSource = Me.pvtDishonorList

        Me.OrganizeDatagrid()
    End Sub

    Private Sub dtpToDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpToDate.ValueChanged
        Me.pvtDishonorList.Clear()
        Me.pvtDishonorList = DataReadWrite.Followup_DishonoredChequeList(dtpFromDate.Value.Date, dtpToDate.Value.Date)
        Me.dgvList.DataSource = Me.pvtDishonorList

        Me.OrganizeDatagrid()
    End Sub

    Private Sub OrganizeDatagrid()
        Me.dgvList.Columns(2).Visible = False
        Me.dgvList.Columns(3).Visible = False
        Me.dgvList.Columns(5).Visible = False
        Me.dgvList.Columns(6).Visible = False
        Me.dgvList.Columns(7).Visible = False
        Me.dgvList.Columns(8).Visible = False
        Me.dgvList.Columns(9).Visible = False
        'Me.dgvList.Columns(10).Visible = False
        'Me.dgvList.Columns(11).Visible = False
    End Sub

    Private Sub dgvList_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgvList.SelectionChanged
        If Me.dgvList.RowCount > 0 Then
            txtLoanNo.Text = Me.dgvList.CurrentRow.Cells(0).Value
            lsvChequeInfo.Items.Clear()
            Dim item As ListViewItem
            Dim boldfont As Font = New Font("Microsoft Sans Serif", 10, FontStyle.Bold, GraphicsUnit.Pixel, New Byte)
            Dim font As Font = New Font("Microsoft Sans Serif", 10, FontStyle.Regular, GraphicsUnit.Pixel, New Byte)
            item = New ListViewItem(New String() {"Cheque No.", ":", Me.dgvList.CurrentRow.Cells(4).Value.ToString})
            item.Font = boldfont
            lsvChequeInfo.Items.Add(item)
            item = New ListViewItem(New String() {"Date", ":", Format(Me.dgvList.CurrentRow.Cells(5).Value, "dd-MMM-yyyy")})
            item.Font = boldfont
            lsvChequeInfo.Items.Add(item)
            item = New ListViewItem(New String() {"Amount", ":", Format(Me.dgvList.CurrentRow.Cells(6).Value, "Tk'.' #,##0.00")})
            item.Font = boldfont
            lsvChequeInfo.Items.Add(item)
            item = New ListViewItem(New String() {"Bank Name", ":", Me.dgvList.CurrentRow.Cells(7).Value.ToString})
            item.Font = font
            lsvChequeInfo.Items.Add(item)
            item = New ListViewItem(New String() {"Bank Branch", ":", Me.dgvList.CurrentRow.Cells(8).Value.ToString})
            item.Font = font
            lsvChequeInfo.Items.Add(item)
            item = New ListViewItem(New String() {"Bank ACC No.", ":", Me.dgvList.CurrentRow.Cells(9).Value.ToString})
            item.Font = font
            lsvChequeInfo.Items.Add(item)

            txtLoanNo_KeyPress(sender, New KeyPressEventArgs(Chr(Keys.Enter)))
        End If
    End Sub

    Private Sub btnHistory_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHistory.Click
        panelHistory.Visible = True
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If Me.dgvList.RowCount > 0 Then
            Dim followupId As Integer = 0
            Dim chequeId As String = Me.dgvList.CurrentRow.Cells("ChequeId").Value
            Dim contactMode As String = Me.cmbContactMode.Text
            Dim contactWith As String = Me.cmbContactWith.Text
            Dim discussionDetails As String = Me.txtDiscussionDetail.Text.Trim
            Dim outcome As String = Me.cmbOutcome.Text
            Dim promiseDate As DateTime = dtpPromiseDate.Value.Date

            If contactMode = "" Then
                MsgBox("Contact Mode is not chosen. Please choose Contact Mode.", MsgBoxStyle.Information, Me.Text)
                cmbContactMode.Focus()
            ElseIf contactWith = "" Then
                MsgBox("Relation with contact person with loan or loanee is not chosen. Please select relation.", MsgBoxStyle.Information, Me.Text)
                cmbContactWith.Focus()
            ElseIf discussionDetails = "" Then
                MsgBox("Discussion details is empty. Please insert key notes in this field.", MsgBoxStyle.Information, Me.Text)
                txtDiscussionDetail.Focus()
            ElseIf outcome = "" Then
                MsgBox("Outcome of the discussion has not been selected. Please choose outcome from the list.", MsgBoxStyle.Information, Me.Text)
                cmbOutcome.Focus()
            ElseIf promiseDate <= Me.pvtSysDateTime Then
                MsgBox("Promise date can't be equal or less than the Server Date. Please select a promise date.", MsgBoxStyle.Information, Me.Text)
                dtpPromiseDate.Focus()
            Else
                If DataReadWrite.Followup_AddFollowup(followupId, chequeId, contactMode, contactWith, discussionDetails, _
                                                        outcome, promiseDate, Me.pvtUser) Then
                    MsgBox("Followup has been successfully added.", MsgBoxStyle.Information, Me.Text)
                End If
            End If
        Else
            MsgBox("There is no item in dishonor list.", MsgBoxStyle.Information, Me.Text)
        End If
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        'lsvHistory.Columns(2).Width = 10

    End Sub

    Private Sub GroupBox2_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox2.Enter

    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        panelHistory.Visible = False
    End Sub

    Private Sub dgvList_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvList.CellContentClick

    End Sub
End Class