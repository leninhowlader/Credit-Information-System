Public Class frmOverdueManipulation
    Private varLoan As Loan
    Private varUser As User
    Private varList As DataTable
    Private varMode As String

    Public Sub New()
        InitializeComponent()
        Me.varLoan = New Loan()
        Me.varUser = New User()
        Me.varList = New DataTable
        Me.InitList()
        Me.varMode = ""
    End Sub

    Public Property User() As User
        Get
            Return Me.varUser
        End Get
        Set(ByVal user As User)
            Me.varUser = user
        End Set
    End Property

    Private Sub InitList()
        Dim column As DataColumn = New DataColumn("Check")
        column.DataType = System.Type.GetType("System.Boolean")
        column.ReadOnly = False
        column.Unique = False
        Me.varList.Columns.Add(column)

        column = New DataColumn("Instl. No")
        column.DataType = System.Type.GetType("System.Int32")
        column.ReadOnly = True
        column.Unique = False
        Me.varList.Columns.Add(column)

        column = New DataColumn("Type")
        column.DataType = System.Type.GetType("System.String")
        column.ReadOnly = True
        column.Unique = False
        Me.varList.Columns.Add(column)

        column = New DataColumn("Due Month")
        column.DataType = System.Type.GetType("System.DateTime")
        column.ReadOnly = True
        column.Unique = False
        Me.varList.Columns.Add(column)

        column = New DataColumn("Amount")
        column.DataType = System.Type.GetType("System.Double")
        column.ReadOnly = True
        column.Unique = False
        Me.varList.Columns.Add(column)

        column = New DataColumn("ScheduleId")
        column.DataType = System.Type.GetType("System.String")
        column.ReadOnly = True
        column.Unique = False
        Me.varList.Columns.Add(column)
    End Sub

    Private Sub frmManipulationOverdue_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.txtLoanNo.Text = ""
        Me.lblClientName.Text = ""
        Me.OptionChange()

        Me.dgvDataList.DataSource = Me.varList
        EditGrid()
    End Sub

    Private Sub OptionChange()
        cmbMode.Items.Clear()
        If rbtClearOverdue.Checked Then
            lblMode.Text = "Payment Mode"
            cmbMode.Items.Add("Cash")
            cmbMode.Items.Add("Cheque")
            lblDate.Text = "Payment Date"
            btnExecute.Text = "Clear Overdue"
            Me.varMode = "Clear"
        Else
            lblMode.Text = "Overdue Type"
            cmbMode.Items.Add("Dishonor")
            cmbMode.Items.Add("No Cheque")
            lblDate.Text = "Date"
            btnExecute.Text = "Add Overdue"
            Me.varMode = "Add"
        End If

        Me.OverdueRecord()
    End Sub

    Private Sub OverdueRecord()
        Me.varList.Clear()
        If Me.varLoan.Valid Then
            For Each row As DataRow In DataReadWrite.OverdueManipulationRecord(Me.varLoan, Me.varMode).Rows
                Dim newrow As DataRow = Me.varList.NewRow()
                newrow.Item(0) = row.Item(0)
                newrow.Item(1) = row.Item(1)
                newrow.Item(2) = row.Item(2)
                newrow.Item(3) = row.Item(3)
                newrow.Item(4) = row.Item(4)
                newrow.Item(5) = row.Item(5)
                Me.varList.Rows.Add(newrow)
            Next
        End If
    End Sub

    Private Sub EditGrid()
        Me.dgvDataList.Columns(0).HeaderText = ""
        Me.dgvDataList.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        Me.dgvDataList.Columns(2).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        Me.dgvDataList.Columns(3).DefaultCellStyle.Format = "MMM-yyyy"
        Me.dgvDataList.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        Me.dgvDataList.Columns(3).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        Me.dgvDataList.Columns(4).DefaultCellStyle.Format = "Tk'.' #,##0.00"
        Me.dgvDataList.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.dgvDataList.Columns(4).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.dgvDataList.Columns(5).Visible = False

        Me.dgvDataList.Columns(0).Width = 25
        Me.dgvDataList.Columns(1).Width = 71
        Me.dgvDataList.Columns(2).Width = 80
        Me.dgvDataList.Columns(3).Width = 83
        Me.dgvDataList.Columns(4).Width = 100
    End Sub

    Private Sub rbtAddOverdue_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtAddOverdue.CheckedChanged
        Me.OptionChange()
    End Sub

    Private Sub txtLoanNo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtLoanNo.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            Me.varLoan = New Loan(Me.txtLoanNo.Text.Trim)
            If Me.varLoan.Valid Then
                Me.lblClientName.Text = Me.varLoan.Client.Name.FullName
                Me.OverdueRecord()
            End If
        End If
    End Sub

    Private Sub txtLoanNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLoanNo.TextChanged
        Me.varLoan = New Loan()
        Me.rbtClearOverdue.Checked = True
        Me.lblClientName.Text = ""

        If Me.varList IsNot Nothing Then
            Me.varList.Clear()
        End If
    End Sub

    Private Sub btnExecute_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExecute.Click
        If cmbMode.Text = "" Then
            If rbtClearOverdue.Checked Then
                MsgBox("Select payment mode from list.", MsgBoxStyle.Information, Me.Text)
            Else
                MsgBox("Select overdue reason from list.", MsgBoxStyle.Information, Me.Text)
            End If

            cmbMode.Focus()
        Else
            If Me.varLoan.Valid Then
                Dim view As DataView = New DataView(Me.varList)
                view.RowFilter = "[Check] = 1"
                If view.Count > 0 Then
                    Dim listOfSchedule As DataTable = New DataTable()
                    Dim column As DataColumn = New DataColumn("ScheduleId")
                    column.DataType = System.Type.GetType("System.String")
                    column.ReadOnly = True
                    column.Unique = True
                    listOfSchedule.Columns.Add(column)

                    For Each row As DataRow In view.ToTable().Rows
                        Dim newrow As DataRow = listOfSchedule.NewRow()
                        newrow.Item(0) = row.Item("ScheduleId")
                        listOfSchedule.Rows.Add(newrow)
                    Next

                    Dim result As Int32 = DataReadWrite.OverdueManipulation(Me.varLoan, listOfSchedule, Me.varMode, _
                                                                            cmbMode.Text, dtpDate.Value.Date, Me.varUser)
                    If result = 1 Then
                        MsgBox("Data has been successfully updated.", MsgBoxStyle.Information, Me.Text)
                        Me.OptionChange()
                    Else
                        MsgBox("Data could not be saved. Please check input", MsgBoxStyle.Information, Me.Text)
                    End If
                Else
                    MsgBox("You have not selected any item to proceed", MsgBoxStyle.Information, Me.Text)
                End If
            End If
        End If
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub dgvDataList_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvDataList.CellContentClick
        If Me.dgvDataList.CurrentCell.ColumnIndex = 0 Then
            Me.dgvDataList.CurrentCell.Value = Not Me.dgvDataList.CurrentCell.Value
        End If
    End Sub
End Class