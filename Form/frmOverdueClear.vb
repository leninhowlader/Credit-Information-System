Public Class frmClearOverdue
    Private overdueList As DataTable
    Private pvtUser As User

    Public Sub New()
        InitializeComponent()
        Me.overdueList = New DataTable()
        Me.pvtUser = New User

        OrganizeOverdueList()
        OverdueGridDesign()
    End Sub

    Public Sub New(ByRef user As User)
        InitializeComponent()
        Me.overdueList = New DataTable()
        Me.pvtUser = user

        OrganizeOverdueList()
        OverdueGridDesign()

    End Sub

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property

    Private Sub OrganizeOverdueList()
        Dim column As DataColumn = New DataColumn("Check")
        column.DataType = System.Type.GetType("System.Boolean")
        column.ReadOnly = False
        Me.overdueList.Columns.Add(column)

        column = New DataColumn("Loan No")
        column.DataType = System.Type.GetType("System.String")
        Me.overdueList.Columns.Add(column)

        column = New DataColumn("Client Name")
        column.DataType = System.Type.GetType("System.String")
        Me.overdueList.Columns.Add(column)

        column = New DataColumn("Inst.")
        column.DataType = System.Type.GetType("System.Int32")
        Me.overdueList.Columns.Add(column)

        column = New DataColumn("Date")
        column.DataType = System.Type.GetType("System.DateTime")
        Me.overdueList.Columns.Add(column)

        column = New DataColumn("Amount")
        column.DataType = System.Type.GetType("System.Decimal")
        Me.overdueList.Columns.Add(column)

        column = New DataColumn("Branch")
        column.DataType = System.Type.GetType("System.String")
        Me.overdueList.Columns.Add(column)

        column = New DataColumn("Product")
        column.DataType = System.Type.GetType("System.String")
        Me.overdueList.Columns.Add(column)
    End Sub

    Private Sub OverdueGridDesign()
        Me.dgvOverdueData.DataSource = Me.overdueList
        'temporary code
        Me.dgvOverdueData.Columns(0).ReadOnly = True
        '
        Me.dgvOverdueData.Columns(0).HeaderText = ""
        Me.dgvOverdueData.Columns(0).Width = 30
        Me.dgvOverdueData.Columns(1).Width = 75
        Me.dgvOverdueData.Columns(2).Width = 120
        Me.dgvOverdueData.Columns(3).Width = 35
        Me.dgvOverdueData.Columns(4).Width = 75
        Me.dgvOverdueData.Columns(5).Width = 90
        Me.dgvOverdueData.Columns(6).Visible = False
        Me.dgvOverdueData.Columns(7).Visible = False

        Me.dgvOverdueData.Columns(4).DefaultCellStyle.Format = "dd-MMM-yyyy"
        Me.dgvOverdueData.Columns(5).DefaultCellStyle.Format = "Tk'.' #,###.00"

        Me.dgvOverdueData.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        Me.dgvOverdueData.Columns(4).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        Me.dgvOverdueData.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.dgvOverdueData.Columns(5).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight

    End Sub
    Private Sub frmClearOverdue_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        dtpFromDate.Enabled = False
        dtpToDate.Enabled = False

        Dim list As DataTable = New DataTable()
        list = Domain.getBranchList()
        cmbBranchName.Items.Add("All Branches")
        For Each row As DataRow In list.Rows
            cmbBranchName.Items.Add(row.Item(0))
        Next

        list = Domain.getProductGroupNameList()
        cmbProduct.Items.Add("All Products")
        For Each row As DataRow In list.Rows
            cmbProduct.Items.Add(row.Item(0))
        Next

        cmbBranchName.Enabled = False
        cmbProduct.Enabled = False
        cmbLoanNumber.Enabled = False
    End Sub

    Private Sub rbtDateRange_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtDateRange.CheckedChanged
        dtpFromDate.Enabled = rbtDateRange.Checked
        dtpToDate.Enabled = rbtDateRange.Checked
        If rbtDateRange.Checked Then dtpFromDate.Focus()
    End Sub

    Private Sub btnShow_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnShow.Click
        If rbtDateRange.Checked Then
            Me.overdueList.Clear()
            Dim list As DataTable = DataReadWrite.OverdueList(dtpFromDate.Value.Date.ToString, dtpToDate.Value.Date.ToString)
            OverdueListLoad(list)
            dgvOverdueData.DataSource = Me.overdueList
        ElseIf rbtAllOverdue.Checked Then
            Me.overdueList.Clear()
            Dim list As DataTable = DataReadWrite.OverdueList()
            OverdueListLoad(list)
            dgvOverdueData.DataSource = Me.overdueList
        End If

        If Me.overdueList.Rows.Count > 0 Then
            cmbBranchName.Enabled = True
            cmbProduct.Enabled = True
            cmbLoanNumber.Enabled = True

            Dim view As DataView = New DataView(Me.overdueList)
            Dim loanList As DataTable = view.ToTable(True, "Loan No")
            cmbLoanNumber.Items.Clear()
            For Each row As DataRow In loanList.Rows
                cmbLoanNumber.Items.Add(row.Item(0))
            Next

            cmbBranchName.SelectedIndex = 0
            cmbProduct.SelectedIndex = 0
        Else
            cmbBranchName.Enabled = False
            cmbProduct.Enabled = False
            cmbLoanNumber.Enabled = False
        End If
    End Sub

    Private Sub OverdueListLoad(ByRef list As DataTable)
        For Each row As DataRow In list.Rows
            Dim datarow As DataRow = Me.overdueList.NewRow()
            datarow.Item(0) = row.Item(0)
            datarow.Item(1) = row.Item(1)
            datarow.Item(2) = row.Item(2)
            datarow.Item(3) = row.Item(3)
            datarow.Item(4) = row.Item(4)
            datarow.Item(5) = row.Item(5)
            datarow.Item(6) = row.Item(6)
            Me.overdueList.Rows.Add(datarow)
        Next
    End Sub

    Private Sub rbtAllOverdue_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtAllOverdue.CheckedChanged
        Try
            Me.overdueList.Rows.Clear()
            Me.dgvOverdueData.DataSource = Me.overdueList
        Catch ex As Exception
        End Try
    End Sub

    Private Sub cmbBranchName_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbBranchName.SelectedIndexChanged
        SelectedOverdueList()
    End Sub

    Private Sub SelectedOverdueList(Optional ByVal loanno As String = "")
        Dim view As DataView = New DataView(Me.overdueList)
        If loanno = "" Then
            If cmbBranchName.SelectedIndex <> 0 Then
                If cmbProduct.SelectedIndex <> 0 Then
                    view.RowFilter = "Branch='" & cmbBranchName.Text & "' And Product='" & cmbProduct.Text & "'"
                Else
                    view.RowFilter = "Branch='" & cmbBranchName.Text & "'"
                End If
            Else
                If cmbProduct.SelectedIndex <> 0 Then
                    view.RowFilter = "Product='" & cmbProduct.Text & "'"
                End If
            End If

        Else
            If cmbLoanNumber.SelectedIndex <> -1 Then
                view.RowFilter = "[Loan No] = '" & cmbLoanNumber.Text & "'"
            End If
        End If

        Me.dgvOverdueData.DataSource = view
    End Sub

    Private Sub cmbLoanNumber_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbLoanNumber.SelectedIndexChanged
        cmbBranchName.SelectedIndex = 0
        cmbProduct.SelectedIndex = 0
        SelectedOverdueList(cmbLoanNumber.Text)
    End Sub

    Private Sub cmbProduct_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbProduct.SelectedIndexChanged
        SelectedOverdueList()
    End Sub

    Private Sub btnMarkPaid_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMarkPaid.Click
        If dgvOverdueData.RowCount > 0 Then
            If cmbPaymentMode.Text = "" Then
                MsgBox("Please select payment mode.", MsgBoxStyle.Information, Me.Text)
            Else
                If cmbPaymentMode.Text = "Cheque" Then
                    If DataReadWrite.FindCheque(dgvOverdueData.SelectedRows.Item(0).Cells(1).Value.ToString, _
                                             dgvOverdueData.SelectedRows.Item(0).Cells(3).Value.ToString) <= 0 Then
                        MsgBox("There is no cheque in the vault against this installment number. Before proceed please insert the cheque.", _
                        MsgBoxStyle.Information, Me.Text)
                        Exit Sub
                    End If
                ElseIf cmbPaymentMode.Text = "Cash" Then
                    If DataReadWrite.FindCheque(dgvOverdueData.SelectedRows.Item(0).Cells(1).Value.ToString, _
                                             dgvOverdueData.SelectedRows.Item(0).Cells(3).Value.ToString) > 0 Then
                        MsgBox("You have not cancel the cheque. Before proceed please cancel the cheque associated with this installment number.", _
                        MsgBoxStyle.Information, Me.Text)
                        Exit Sub
                    End If
                End If

                If DataReadWrite.MarkOverduePaid(dgvOverdueData.SelectedRows.Item(0).Cells(1).Value.ToString, _
                                              dgvOverdueData.SelectedRows.Item(0).Cells(3).Value.ToString, _
                                              cmbPaymentMode.Text) Then
                    MsgBox("The selected overdue has been successfully cleared.", MsgBoxStyle.Information, Me.Text)
                    btnShow_Click(sender, e)
                End If

            End If
        End If
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class