Public Class frmChequeResendReq
    Private pvtUser As User
    Private dateSetFlag As Boolean
    Private chequeList As DataTable
    Private systemdate As DateTime

    Public Sub New()
        InitializeComponent()

        Me.pvtUser = New User()
        Me.dateSetFlag = False
        Me.chequeList = New DataTable
        ChequeListSetup()
        Me.systemdate = DataReadWrite.GetSystemDate()
    End Sub

    Public Sub New(ByRef user As User)
        InitializeComponent()

        Me.pvtUser = user
        Me.dateSetFlag = False
        Me.chequeList = New DataTable
        ChequeListSetup()
        Me.systemdate = DataReadWrite.GetSystemDate()
    End Sub

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property

    Private Sub ChequeListSetup()
        Dim column As DataColumn = New DataColumn("Check")
        column.DataType = System.Type.GetType("System.Boolean")
        column.ReadOnly = False
        Me.chequeList.Columns.Add(column)

        column = New DataColumn("Loan No")
        column.DataType = System.Type.GetType("System.String")
        column.ReadOnly = True
        Me.chequeList.Columns.Add(column)

        column = New DataColumn("Name")
        column.DataType = System.Type.GetType("System.String")
        column.ReadOnly = True
        Me.chequeList.Columns.Add(column)

        column = New DataColumn("Due Month")
        column.DataType = System.Type.GetType("System.DateTime")
        column.ReadOnly = True
        Me.chequeList.Columns.Add(column)

        column = New DataColumn("Amount")
        column.DataType = System.Type.GetType("System.Decimal")
        column.ReadOnly = True
        Me.chequeList.Columns.Add(column)

        column = New DataColumn("Cheque No.")
        column.DataType = System.Type.GetType("System.String")
        column.ReadOnly = True
        Me.chequeList.Columns.Add(column)

        column = New DataColumn("Account No.")
        column.DataType = System.Type.GetType("System.String")
        column.ReadOnly = True
        Me.chequeList.Columns.Add(column)

        column = New DataColumn("Bank")
        column.DataType = System.Type.GetType("System.String")
        column.ReadOnly = True
        Me.chequeList.Columns.Add(column)

        column = New DataColumn("Branch")
        column.DataType = System.Type.GetType("System.String")
        column.ReadOnly = True
        Me.chequeList.Columns.Add(column)

        column = New DataColumn("Cheque Date")
        column.DataType = System.Type.GetType("System.DateTime")
        column.ReadOnly = True
        Me.chequeList.Columns.Add(column)

        column = New DataColumn("ChequeId")
        column.DataType = System.Type.GetType("System.String")
        column.ReadOnly = True
        Me.chequeList.Columns.Add(column)
    End Sub

    Private Sub ChequeListLoad(ByRef dataList As DataTable)
        Me.chequeList.Clear()

        For Each datalistrow As DataRow In dataList.Rows
            Dim chequelistrow As DataRow = Me.chequeList.NewRow()
            chequelistrow.Item(0) = datalistrow.Item(0)
            chequelistrow.Item(1) = datalistrow.Item(1)
            chequelistrow.Item(2) = datalistrow.Item(2)
            chequelistrow.Item(3) = datalistrow.Item(3)
            chequelistrow.Item(4) = datalistrow.Item(4)
            chequelistrow.Item(5) = datalistrow.Item(5)
            chequelistrow.Item(6) = datalistrow.Item(6)
            chequelistrow.Item(7) = datalistrow.Item(7)
            chequelistrow.Item(8) = datalistrow.Item(8)
            chequelistrow.Item(9) = datalistrow.Item(9)
            chequelistrow.Item(10) = datalistrow.Item(10)
            Me.chequeList.Rows.Add(chequelistrow)
        Next

    End Sub

    Private Sub frmChequeResendReq_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim curDate As DateTime = systemdate
        cmbYear.Items.Add("Year")
        If Year(curDate) - 2012 > 10 Then
            For i As Integer = Year(curDate) - 10 To Year(curDate)
                cmbYear.Items.Add(i.ToString)
            Next
        Else
            For i As Integer = 2012 To Year(curDate)
                cmbYear.Items.Add(i.ToString)
            Next
        End If
        cmbMonth.SelectedIndex = 0
        cmbYear.SelectedIndex = 0

        txtLoanNo.Enabled = False
        chkAllSelect.Visible = False

        lblChequeNo.Text = ""
        lblAccountNo.Text = ""
        lblBankName.Text = ""
        lblBranch.Text = ""
        lblChequeDate.Text = ""

    End Sub

    Private Sub dtpPromisedDate_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpPromisedDate.Enter
        Me.dateSetFlag = True
    End Sub

    Private Sub cmbMonth_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbMonth.SelectedIndexChanged
        dgvChequeList.DataSource = 0
        lblChequeNo.Text = ""
        lblAccountNo.Text = ""
        lblBankName.Text = ""
        lblBranch.Text = ""
        lblChequeDate.Text = ""

        Me.dateSetFlag = False
        dtpPromisedDate.Value = systemdate

        MonthlyDishonorList()
    End Sub

    Private Sub cmbYear_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbYear.SelectedIndexChanged
        dgvChequeList.DataSource = 0
        lblChequeNo.Text = ""
        lblAccountNo.Text = ""
        lblBankName.Text = ""
        lblBranch.Text = ""
        lblChequeDate.Text = ""

        Me.dateSetFlag = False
        dtpPromisedDate.Value = systemdate

        MonthlyDishonorList()
    End Sub

    Private Sub txtLoanNo_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtLoanNo.Enter
        Me.dateSetFlag = False
        dtpPromisedDate.Value = systemdate
    End Sub

    Private Sub txtLoanNo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtLoanNo.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            MonthlyDishonorList()
        End If
    End Sub

    Private Sub txtLoanNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLoanNo.TextChanged
        dgvChequeList.DataSource = 0
        lblChequeNo.Text = ""
        lblAccountNo.Text = ""
        lblBankName.Text = ""
        lblBranch.Text = ""
        lblChequeDate.Text = ""
    End Sub

    Private Sub rbtMonth_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtMonth.CheckedChanged
        dgvChequeList.DataSource = 0
        lblChequeNo.Text = ""
        lblAccountNo.Text = ""
        lblBankName.Text = ""
        lblBranch.Text = ""
        lblChequeDate.Text = ""

        cmbMonth.Enabled = rbtMonth.Checked
        cmbYear.Enabled = rbtMonth.Checked
        If cmbYear.Items.Count > 0 Then
            cmbMonth.SelectedIndex = 0
            cmbYear.SelectedIndex = 0
        End If
        If rbtMonth.Checked Then cmbMonth.Focus()
    End Sub

    Private Sub rbtLoanNo_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtLoanNo.CheckedChanged
        dgvChequeList.DataSource = 0
        lblChequeNo.Text = ""
        lblAccountNo.Text = ""
        lblBankName.Text = ""
        lblBranch.Text = ""
        lblChequeDate.Text = ""

        txtLoanNo.Enabled = rbtLoanNo.Checked
        txtLoanNo.Text = ""
        If rbtLoanNo.Checked Then txtLoanNo.Focus()
    End Sub

    Private Sub MonthlyDishonorList()
        If cmbMonth.Text <> "Month" AndAlso cmbYear.Text <> "Year" Then
            Dim monthdate As DateTime = CDate(cmbMonth.SelectedIndex.ToString & "/01/" & cmbYear.Text)
            ChequeListLoad(DataReadWrite.DishonoredChequeList(monthdate))
            dgvChequeList.DataSource = Me.chequeList
        ElseIf txtLoanNo.Text.Trim <> "" Then
            ChequeListLoad(DataReadWrite.DishonoredChequeList(txtLoanNo.Text))
            dgvChequeList.DataSource = Me.chequeList
        End If

        If dgvChequeList.RowCount > 0 Then
            dgvChequeList.Columns(0).Width = 28
            dgvChequeList.Columns(1).Width = 90
            dgvChequeList.Columns(2).Width = 165
            dgvChequeList.Columns(3).Width = 85
            dgvChequeList.Columns(4).Width = 93

            dgvChequeList.Columns(5).Visible = False
            dgvChequeList.Columns(6).Visible = False
            dgvChequeList.Columns(7).Visible = False
            dgvChequeList.Columns(8).Visible = False
            dgvChequeList.Columns(9).Visible = False
            dgvChequeList.Columns(10).Visible = False

            dgvChequeList.Columns(0).HeaderText = ""
            dgvChequeList.Columns(3).DefaultCellStyle.Format = "MMM-yyyy"
            dgvChequeList.Columns(4).DefaultCellStyle.Format = "Tk'.' #,###.00"

            dgvChequeList.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvChequeList.Columns(3).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvChequeList.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            dgvChequeList.Columns(4).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
        End If
    End Sub

    Private Sub dgvChequeList_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgvChequeList.SelectionChanged
        If dgvChequeList.RowCount > 0 And dgvChequeList.SelectedRows.Count > 0 Then
            lblChequeNo.Text = dgvChequeList.SelectedRows(0).Cells(5).Value
            lblAccountNo.Text = dgvChequeList.SelectedRows(0).Cells(6).Value
            lblBankName.Text = dgvChequeList.SelectedRows(0).Cells(7).Value
            lblBranch.Text = dgvChequeList.SelectedRows(0).Cells(8).Value
            lblChequeDate.Text = Format(dgvChequeList.SelectedRows(0).Cells(9).Value, "dd-MMM-yyyy")
        End If
    End Sub

    Private Sub btnResend_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnResend.Click
        Dim view As DataView = New DataView(Me.chequeList)
        view.RowFilter = "[Check] = 1"

        If view.Count > 0 Then
            If Me.dateSetFlag = False Then
                MsgBox("Please select a date before proceed.", MsgBoxStyle.Information, Me.Text)
            Else
                Dim promiseDate As DateTime = dtpPromisedDate.Value.Date
                If DataReadWrite.ChequeResendRequest(view.ToTable(True, "ChequeId"), promiseDate, Me.User) Then
                    MsgBox("Selected Cheque(s) has been processed successfully for re-sending.", MsgBoxStyle.Information, Me.Text)

                    view.RowFilter = "[Check] = 0"
                    ChequeListLoad(view.ToTable())
                    dgvChequeList.DataSource = Me.chequeList
                    If dgvChequeList.RowCount > 0 Then
                        dgvChequeList.Columns(0).Width = 28
                        dgvChequeList.Columns(1).Width = 90
                        dgvChequeList.Columns(2).Width = 165
                        dgvChequeList.Columns(3).Width = 85
                        dgvChequeList.Columns(4).Width = 93

                        dgvChequeList.Columns(5).Visible = False
                        dgvChequeList.Columns(6).Visible = False
                        dgvChequeList.Columns(7).Visible = False
                        dgvChequeList.Columns(8).Visible = False
                        dgvChequeList.Columns(9).Visible = False
                        dgvChequeList.Columns(10).Visible = False

                        dgvChequeList.Columns(0).HeaderText = ""
                        dgvChequeList.Columns(3).DefaultCellStyle.Format = "MMM-yyyy"
                        dgvChequeList.Columns(4).DefaultCellStyle.Format = "Tk'.' #,###.00"

                        dgvChequeList.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                        dgvChequeList.Columns(3).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                        dgvChequeList.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                        dgvChequeList.Columns(4).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class