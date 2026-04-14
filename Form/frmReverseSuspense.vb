Public Class frmReverseSuspense
    Private pvtUser As User
    Private pvtSuspenseList As DataTable

    Public Sub New()
        InitializeComponent()
        Me.pvtUser = New User()
        Me.pvtSuspenseList = New DataTable()

        Dim column As DataColumn = New DataColumn("Check")
        column.DataType = System.Type.GetType("System.Boolean")
        column.AutoIncrement = False
        column.ReadOnly = False
        column.Unique = False
        Me.pvtSuspenseList.Columns.Add(column)

        column = New DataColumn("Loan No.")
        column.DataType = System.Type.GetType("System.String")
        column.AutoIncrement = False
        column.ReadOnly = True
        column.Unique = False
        Me.pvtSuspenseList.Columns.Add(column)

        column = New DataColumn("Client Name")
        column.DataType = System.Type.GetType("System.String")
        column.AutoIncrement = False
        column.ReadOnly = True
        column.Unique = False
        Me.pvtSuspenseList.Columns.Add(column)

        column = New DataColumn("Overdue Number")
        column.DataType = System.Type.GetType("System.Int32")
        column.AutoIncrement = False
        column.ReadOnly = True
        column.Unique = False
        Me.pvtSuspenseList.Columns.Add(column)

        column = New DataColumn("Overdue Amount")
        column.DataType = System.Type.GetType("System.Double")
        column.AutoIncrement = False
        column.ReadOnly = True
        column.Unique = False
        Me.pvtSuspenseList.Columns.Add(column)

        column = New DataColumn("Suspense Amount")
        column.DataType = System.Type.GetType("System.Double")
        column.AutoIncrement = False
        column.ReadOnly = True
        column.Unique = False
        Me.pvtSuspenseList.Columns.Add(column)

        column = New DataColumn("Branch")
        column.DataType = System.Type.GetType("System.String")
        column.AllowDBNull = False
        column.ReadOnly = True
        column.Unique = False
        Me.pvtSuspenseList.Columns.Add(column)

        column = New DataColumn("Product")
        column.DataType = System.Type.GetType("System.String")
        column.AutoIncrement = False
        column.ReadOnly = True
        column.Unique = False
        Me.pvtSuspenseList.Columns.Add(column)

        column = New DataColumn("ScheduleId")
        column.DataType = System.Type.GetType("System.String")
        column.AutoIncrement = False
        column.ReadOnly = True
        column.Unique = True
        Me.pvtSuspenseList.Columns.Add(column)

    End Sub

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property

    Private Sub frmInterestSuspense_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim list As DataTable = Domain.getBranchList()
        Dim row As DataRow
        Dim sysdate As DateTime = DataReadWrite.GetSystemDate()

        For Each row In list.Rows
            Me.cmbBranchName.Items.Add(row.Item(0))
        Next

        For i As Integer = 2012 To Year(sysdate)
            Me.cmbYear.Items.Add(i.ToString)
        Next

        Me.cmbBranchName.SelectedIndex = -1
        Me.cmbMonth.SelectedIndex = -1
        Me.cmbYear.SelectedIndex = -1

        Me.dgvSuspenseList.DataSource = Me.pvtSuspenseList
        Me.dgvSuspenseList.Columns(0).Width = 27
        Me.dgvSuspenseList.Columns(1).Width = 91
        Me.dgvSuspenseList.Columns(2).Width = 127
        Me.dgvSuspenseList.Columns(3).Width = 111
        Me.dgvSuspenseList.Columns(4).Width = 112
        Me.dgvSuspenseList.Columns(5).Width = 116
        Me.dgvSuspenseList.Columns(0).HeaderText = ""

        Me.dgvSuspenseList.Columns(6).Visible = False
        Me.dgvSuspenseList.Columns(7).Visible = False
        Me.dgvSuspenseList.Columns(8).Visible = False

        Me.dgvSuspenseList.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        Me.dgvSuspenseList.Columns(3).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        Me.dgvSuspenseList.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.dgvSuspenseList.Columns(4).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.dgvSuspenseList.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.dgvSuspenseList.Columns(5).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight

        Me.dgvSuspenseList.Columns(4).DefaultCellStyle.Format = "Tk'.' #,##0.00"
        Me.dgvSuspenseList.Columns(5).DefaultCellStyle.Format = "Tk'.' #,##0.00"
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub cmbYear_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbYear.SelectedIndexChanged
        If cmbYear.SelectedIndex > -1 AndAlso cmbMonth.SelectedIndex > -1 Then
            Dim productionDate As Date = CDate((cmbMonth.SelectedIndex + 1).ToString & "/01/" & cmbYear.Text)
            Dim list As DataTable = DataReadWrite.ReverseInterestSuspense(productionDate)
            Dim sumAmount As Double = 0.0

            Me.pvtSuspenseList.Clear()
            Me.txtTotalAmount.Text = ""
            Me.cmbLoanNo.Items.Clear()
            For Each row As DataRow In list.Rows
                Dim newRow As DataRow = Me.pvtSuspenseList.NewRow()
                newRow.Item(0) = True
                newRow.Item(1) = row.Item(0)
                newRow.Item(2) = row.Item(1)
                newRow.Item(3) = row.Item(4)
                newRow.Item(4) = row.Item(5)
                newRow.Item(5) = row.Item(6)
                newRow.Item(6) = row.Item(3)
                newRow.Item(7) = row.Item(2)
                newRow.Item(8) = row.Item(7)
                Me.pvtSuspenseList.Rows.Add(newRow)
                sumAmount += row.Item(6)
            Next

            Me.ckbAllSelect.Checked = True
            Me.txtTotalAmount.Text = Format(sumAmount, "Tk'.' #,##0.00")

            Dim view As DataView = New DataView(Me.pvtSuspenseList)
            For Each row As DataRow In view.ToTable(True, "Loan No.").Rows
                Me.cmbLoanNo.Items.Add(row.Item(0))
            Next

            Me.dgvSuspenseList.DataSource = Me.pvtSuspenseList
            Me.cmbBranchName.SelectedIndex = -1
            Me.lblRecordNo.Text = Me.dgvSuspenseList.RowCount.ToString
        End If
    End Sub

    Private Sub cmbMonth_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbMonth.SelectedIndexChanged
        If cmbYear.SelectedIndex > -1 AndAlso cmbMonth.SelectedIndex > -1 Then
            Dim productionDate As Date = CDate((cmbMonth.SelectedIndex + 1).ToString & "/01/" & cmbYear.Text)
            Dim list As DataTable = DataReadWrite.reverseInterestSuspense(productionDate)
            Dim sumAmount As Double = 0.0

            Me.pvtSuspenseList.Clear()
            Me.txtTotalAmount.Text = ""
            For Each row As DataRow In list.Rows
                Dim newRow As DataRow = Me.pvtSuspenseList.NewRow()
                newRow.Item(0) = True
                newRow.Item(1) = row.Item(0)
                newRow.Item(2) = row.Item(1)
                newRow.Item(3) = row.Item(4)
                newRow.Item(4) = row.Item(5)
                newRow.Item(5) = row.Item(6)
                newRow.Item(6) = row.Item(3)
                newRow.Item(7) = row.Item(2)
                newRow.Item(8) = row.Item(7)
                Me.pvtSuspenseList.Rows.Add(newRow)
                sumAmount += row.Item(6)
            Next

            Me.ckbAllSelect.Checked = True
            Me.txtTotalAmount.Text = Format(sumAmount, "Tk'.' #,##0.00")

            Dim view As DataView = New DataView(Me.pvtSuspenseList)
            For Each row As DataRow In view.ToTable(True, "Loan No.").Rows
                Me.cmbLoanNo.Items.Add(row.Item(0))
            Next

            Me.dgvSuspenseList.DataSource = Me.pvtSuspenseList
            Me.cmbBranchName.SelectedIndex = -1
            Me.lblRecordNo.Text = Me.dgvSuspenseList.RowCount.ToString
        End If
    End Sub

    Private Sub cmbBranchName_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbBranchName.SelectedIndexChanged
        If cmbBranchName.SelectedIndex > -1 Then
            Dim view As DataView = New DataView(Me.pvtSuspenseList)
            view.RowFilter = "[Branch] = '" & cmbBranchName.Text & "'"
            Me.dgvSuspenseList.DataSource = view

            Me.txtTotalAmount.Text = ""
            Dim sumAmount As Double = 0.0
            For i As Integer = 0 To view.Count - 1
                sumAmount += view.Item(i).Item(5)
            Next
            Me.txtTotalAmount.Text = Format(sumAmount, "Tk'.' #,##0.00")

            Me.lblRecordNo.Text = Me.dgvSuspenseList.RowCount.ToString
        End If
    End Sub

    Private Sub cmbLoanNo_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbLoanNo.SelectedIndexChanged
        If cmbLoanNo.Text <> "" Then
            Dim view As DataView = New DataView(Me.pvtSuspenseList)
            view.RowFilter = "[Loan No.] = '" & cmbLoanNo.Text & "'"
            Me.dgvSuspenseList.DataSource = view

            Me.txtTotalAmount.Text = ""
            Dim sumAmount As Double = 0.0
            For i As Integer = 0 To view.Count - 1
                sumAmount += view.Item(i).Item(5)
            Next
            Me.txtTotalAmount.Text = Format(sumAmount, "Tk'.' #,##0.00")

            Me.lblRecordNo.Text = Me.dgvSuspenseList.RowCount.ToString
        End If
    End Sub

    Private Sub btnPost_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPost.Click
        If Me.pvtSuspenseList.Rows.Count > 0 Then
            Dim list As DataTable = New DataTable()
            Dim column As DataColumn = New DataColumn("ScheduleId")
            column.DataType = System.Type.GetType("System.String")
            column.Unique = True
            column.ReadOnly = True
            column.AutoIncrement = False
            list.Columns.Add(column)

            column = New DataColumn("Amount")
            column.DataType = System.Type.GetType("System.Double")
            column.ReadOnly = True
            column.Unique = False
            column.AutoIncrement = False
            list.Columns.Add(column)

            Dim view As DataView = New DataView(Me.pvtSuspenseList)
            view.RowFilter = "[Check]=1"

            For Each row As DataRow In view.ToTable().Rows
                Dim newRow As DataRow = list.NewRow()
                newRow.Item(0) = row.Item(8)
                newRow.Item(1) = row.Item(5)
                list.Rows.Add(newRow)
            Next

            If DataReadWrite.ReverseInterestSuspense(list) > 0 Then
                MsgBox("Interest suspense has been posted successfully.", MsgBoxStyle.Information, Me.Text)
                Me.pvtSuspenseList.Clear()
                Me.ckbAllSelect.Checked = False
            End If
        End If
    End Sub

    Private Sub dgvSuspenseList_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvSuspenseList.CellContentClick
        If dgvSuspenseList.CurrentCell.ColumnIndex = 0 Then
            dgvSuspenseList.CurrentCell.Value = Not dgvSuspenseList.CurrentCell.Value
        End If
    End Sub
End Class