Imports CrystalDecisions.CrystalReports.Engine

Public Class frmNoCheque
    Private pvtUser As User
    Private varNCList As DataTable
    Private srcStop As Boolean

    Public Sub New()
        InitializeComponent()
        Me.pvtUser = New User()
        Me.varNCList = New DataTable()
        Me.NoChequeListSetup()
        Me.srcStop = False
    End Sub

    Public Sub New(ByRef user As User)
        InitializeComponent()
        Me.pvtUser = user
        Me.varNCList = New DataTable()
        Me.NoChequeListSetup()
        Me.srcStop = False
    End Sub

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property

    Private Sub NoChequeListSetup()
        Dim column As DataColumn = New DataColumn("Check")
        column.DataType = System.Type.GetType("System.Boolean")
        column.ReadOnly = False
        Me.varNCList.Columns.Add(column)

        column = New DataColumn("LoanNo")
        column.DataType = System.Type.GetType("System.String")
        column.ReadOnly = True
        Me.varNCList.Columns.Add(column)

        column = New DataColumn("Name")
        column.DataType = System.Type.GetType("System.String")
        column.ReadOnly = True
        Me.varNCList.Columns.Add(column)

        column = New DataColumn("DueDate")
        column.DataType = System.Type.GetType("System.DateTime")
        column.ReadOnly = True
        Me.varNCList.Columns.Add(column)

        column = New DataColumn("Amount")
        column.DataType = System.Type.GetType("System.Decimal")
        column.ReadOnly = True
        Me.varNCList.Columns.Add(column)

        column = New DataColumn("Branch")
        column.DataType = System.Type.GetType("System.String")
        column.ReadOnly = True
        Me.varNCList.Columns.Add(column)

        column = New DataColumn("Product")
        column.DataType = System.Type.GetType("System.String")
        column.ReadOnly = True
        Me.varNCList.Columns.Add(column)

        column = New DataColumn("ScheduleId")
        column.DataType = System.Type.GetType("System.String")
        column.ReadOnly = True
        Me.varNCList.Columns.Add(column)

        column = New DataColumn("SdlStatus")
        column.DataType = System.Type.GetType("System.String")
        column.ReadOnly = True
        Me.varNCList.Columns.Add(column)
    End Sub
    Private Sub NoChequeListLoad(ByVal dataList As DataTable)
        Me.varNCList.Clear()
        For Each dataListRow As DataRow In dataList.Rows
            Dim noChqRow As DataRow = Me.varNCList.NewRow()
            noChqRow.Item(0) = dataListRow.Item(0)
            noChqRow.Item(1) = dataListRow.Item(1)
            noChqRow.Item(2) = dataListRow.Item(2)
            noChqRow.Item(3) = dataListRow.Item(3)
            noChqRow.Item(4) = dataListRow.Item(4)
            noChqRow.Item(5) = dataListRow.Item(5)
            noChqRow.Item(6) = dataListRow.Item(6)
            noChqRow.Item(7) = dataListRow.Item(7)
            noChqRow.Item(8) = dataListRow.Item(8)
            Me.varNCList.Rows.Add(noChqRow)
        Next
    End Sub
    Private Sub frmNoCheque_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        dtpFromDate.Visible = False
        dtpToDate.Visible = False

        cmbMonth.Top = dtpFromDate.Top
        cmbMonth.Left = dtpFromDate.Left + 2

        cmbYear.Top = dtpToDate.Top
        cmbYear.Left = dtpToDate.Left

        lblFrom.Text = "Month"
        lblTo.Text = "Year"
        lblTo.Left -= 2

        Dim curDate As DateTime = DataReadWrite.GetSystemDate()
        If Year(curDate) - 2012 > 10 Then
            For i As Integer = Year(curDate) - 10 To Year(curDate) + 1
                cmbYear.Items.Add(i.ToString)
            Next
        Else
            For i As Integer = 2012 To Year(curDate) + 1
                cmbYear.Items.Add(i.ToString)
            Next
        End If
        cmbMonth.SelectedIndex = Month(curDate) - 1
        cmbYear.Text = Year(curDate)

        Dim list As DataTable = Domain.getBranchList()
        cmbBranchName.Items.Add("All Branches")
        For Each row As DataRow In list.Rows
            cmbBranchName.Items.Add(row.Item(0))
        Next

        list = Domain.getProductGroupNameList()
        cmbProduct.Items.Add("All Products")
        For Each row As DataRow In list.Rows
            cmbProduct.Items.Add(row.Item(0))
        Next

        gpbSearchOption.Enabled = False
        chkAllSelect.Visible = False

        If Not Me.pvtUser.IsPermitted("Process NC Overdue") Then
            btnProcess.Visible = False
            btnPrint.Left = btnProcess.Left
        End If

    End Sub

    Private Sub rbtMonth_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtMonth.CheckedChanged
        If rbtMonth.Checked Then
            cmbMonth.Visible = True
            cmbYear.Visible = True
            dtpFromDate.Visible = False
            dtpToDate.Visible = False

            cmbMonth.Top = dtpFromDate.Top
            cmbMonth.Left = dtpFromDate.Left + 2

            cmbYear.Top = dtpToDate.Top
            cmbYear.Left = dtpToDate.Left

            lblFrom.Text = "Month"
            lblTo.Text = "Year"
            lblTo.Left -= 2
        Else
            dtpFromDate.Visible = True
            dtpToDate.Visible = True
            cmbMonth.Visible = False
            cmbYear.Visible = False

            lblFrom.Text = "From"
            lblTo.Text = "To"
            lblTo.Left = 140
        End If
        lblRecordCount.Text = "0"

        dgvChequeList.DataSource = 0

        gpbSearchOption.Enabled = False
        chkAllSelect.Visible = False
        btnShow.Enabled = True

        Me.srcStop = True
        cmbProduct.SelectedIndex = -1
        cmbBranchName.SelectedIndex = -1
        Me.srcStop = False
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnShow_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnShow.Click
        Dim fromDate, toDate As DateTime

        If rbtDateRange.Checked Then
            fromDate = dtpFromDate.Value.Date
            toDate = dtpToDate.Value.Date
            NoChequeListLoad(DataReadWrite.NoChequeList(fromDate, toDate))

            dgvChequeList.DataSource = Me.varNCList
            GridViewFormat()

            lblRecordCount.Text = Me.dgvChequeList.RowCount.ToString()
            If Me.varNCList.Rows.Count > 0 Then
                gpbSearchOption.Enabled = True

                Me.srcStop = True
                cmbBranchName.SelectedIndex = 0
                cmbProduct.SelectedIndex = 0
                Me.srcStop = False

                chkAllSelect.Visible = True
                chkAllSelect.Checked = True

                btnShow.Enabled = False
            Else
                gpbSearchOption.Enabled = False
                chkAllSelect.Visible = False
            End If
        ElseIf rbtMonth.Checked Then
            fromDate = CDate((cmbMonth.SelectedIndex + 1).ToString & "/01/" & cmbYear.Text)
            toDate = DateAndTime.DateSerial(Year(fromDate), Month(fromDate) + 1, 0)
            NoChequeListLoad(DataReadWrite.NoChequeList(fromDate, toDate))

            dgvChequeList.DataSource = Me.varNCList
            GridViewFormat()

            lblRecordCount.Text = Me.dgvChequeList.RowCount.ToString()

            If Me.varNCList.Rows.Count > 0 Then
                gpbSearchOption.Enabled = True

                Me.srcStop = True
                cmbBranchName.SelectedIndex = 0
                cmbProduct.SelectedIndex = 0
                Me.srcStop = False

                btnShow.Enabled = False

                Dim view As DataView = New DataView(Me.varNCList)
                For Each row As DataRow In view.ToTable(True, "LoanNo").Rows
                    cmbLoanNumber.Items.Add(row.Item(0))
                Next

                chkAllSelect.Visible = True
                chkAllSelect.Checked = True
            Else
                gpbSearchOption.Enabled = False
                chkAllSelect.Visible = False
            End If

        End If
    End Sub

    Private Sub GridViewFormat()
        dgvChequeList.Columns(0).HeaderText = ""

        dgvChequeList.Columns(0).Width = 28
        dgvChequeList.Columns(1).Width = 90
        dgvChequeList.Columns(2).Width = 165
        dgvChequeList.Columns(3).Width = 85
        dgvChequeList.Columns(4).Width = 93

        dgvChequeList.Columns(3).DefaultCellStyle.Format = "dd-MMM-yyyy"
        dgvChequeList.Columns(4).DefaultCellStyle.Format = "Tk'.' #,###.00"

        dgvChequeList.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvChequeList.Columns(3).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvChequeList.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvChequeList.Columns(4).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight

        dgvChequeList.Columns(5).Visible = False
        dgvChequeList.Columns(6).Visible = False
        dgvChequeList.Columns(7).Visible = False
        dgvChequeList.Columns(8).Visible = False

        For Each row As DataGridViewRow In dgvChequeList.Rows
            If row.Cells(8).Value = "Not Paid" Then
                row.DefaultCellStyle.BackColor = Color.AntiqueWhite
                row.Cells(0).Value = 0
            End If
        Next
    End Sub

    Private Sub dtpFromDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpFromDate.ValueChanged
        lblRecordCount.Text = "0"
        dgvChequeList.DataSource = 0
        gpbSearchOption.Enabled = False

        Me.srcStop = True
        cmbProduct.SelectedIndex = -1
        cmbBranchName.SelectedIndex = -1
        Me.srcStop = False

        chkAllSelect.Visible = False
        btnShow.Enabled = True
    End Sub

    Private Sub dtpToDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpToDate.ValueChanged
        lblRecordCount.Text = "0"
        dgvChequeList.DataSource = 0
        gpbSearchOption.Enabled = False

        Me.srcStop = True
        cmbProduct.SelectedIndex = -1
        cmbBranchName.SelectedIndex = -1
        Me.srcStop = False

        chkAllSelect.Visible = False
        btnShow.Enabled = True
    End Sub

    Private Sub cmbMonth_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbMonth.SelectedIndexChanged
        lblRecordCount.Text = "0"
        dgvChequeList.DataSource = 0
        gpbSearchOption.Enabled = False

        Me.srcStop = True
        cmbProduct.SelectedIndex = -1
        cmbBranchName.SelectedIndex = -1
        Me.srcStop = False

        chkAllSelect.Visible = False
        btnShow.Enabled = True
    End Sub

    Private Sub cmbYear_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbYear.SelectedIndexChanged
        lblRecordCount.Text = "0"
        dgvChequeList.DataSource = 0
        gpbSearchOption.Enabled = False
        chkAllSelect.Visible = False

        Me.srcStop = True
        cmbProduct.SelectedIndex = -1
        cmbBranchName.SelectedIndex = -1
        Me.srcStop = False

        btnShow.Enabled = True
    End Sub

    Private Sub chkAllSelect_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllSelect.CheckedChanged
        For Each row As DataGridViewRow In dgvChequeList.Rows
            row.Cells(0).Value = chkAllSelect.Checked
        Next
    End Sub

    Private Sub cmbLoanNumber_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbLoanNumber.SelectedIndexChanged
        If cmbLoanNumber.SelectedIndex <> -1 Then
            Me.srcStop = True
            Dim view As DataView = New DataView(Me.varNCList)
            view.RowFilter = "[LoanNo] = '" & cmbLoanNumber.Text & "'"
            Me.dgvChequeList.DataSource = view
            cmbBranchName.Text = dgvChequeList.Rows(0).Cells(5).Value
            cmbProduct.Text = dgvChequeList.Rows(0).Cells(6).Value
            lblRecordCount.Text = view.Count()
            Me.srcStop = False
        End If
    End Sub


    Private Sub QueryList()
        Dim view As DataView = New DataView(Me.varNCList)

        If cmbBranchName.Text <> "All Branches" Then
            If cmbProduct.Text <> "All Products" Then
                view.RowFilter = "[Branch] = '" & cmbBranchName.Text & "' And " & "[Product] = '" & cmbProduct.Text & "'"
            Else
                view.RowFilter = "[Branch] = '" & cmbBranchName.Text & "'"
            End If
        Else
            If cmbProduct.Text <> "All Products" Then
                view.RowFilter = "[Product] = '" & cmbProduct.Text & "'"
            End If
        End If

        dgvChequeList.DataSource = view
        GridViewFormat()

        lblRecordCount.Text = Me.dgvChequeList.RowCount.ToString()

        cmbLoanNumber.SelectedIndex = -1

        If Me.dgvChequeList.RowCount > 0 Then
            gpbSearchOption.Enabled = True
            chkAllSelect.Visible = True
            chkAllSelect.Checked = True
        End If

    End Sub

    Private Sub cmbBranchName_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbBranchName.SelectedIndexChanged
        If srcStop = False Then QueryList()
    End Sub

    Private Sub cmbProduct_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbProduct.SelectedIndexChanged
        If srcStop = False Then QueryList()
    End Sub


    Private Sub btnProcess_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProcess.Click
        Dim view As DataView = New DataView(Me.varNCList)
        view.RowFilter = "[Check]=1"
        If view.Count > 0 Then
            If DataReadWrite.OverdueResultedFromChequeShortage(view.ToTable(True, "ScheduleId")) Then
                Dim userlog As UserLog = New UserLog(Me.pvtUser, Me.pvtUser.GetTask("NC to Overdue"), "NC has been marked as overdue.")
                userlog.Add()

                MsgBox("Selected schedule(s) has been successfully marked as overdue.", MsgBoxStyle.Information, Me.Text)
            End If
        End If
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click

        Dim filterText As String = ""

        filterText = "[Check] = 1"
        If cmbBranchName.Text <> "All Branches" Then
            filterText &= " And [Branch] = '" & cmbBranchName.Text & "'"
            If cmbProduct.Text <> "All Products" Then
                filterText &= " And [Product] = '" & cmbProduct.Text & "'"
            End If
        Else
            If cmbProduct.Text <> "All Products" Then
                filterText &= " And [Product] = '" & cmbProduct.Text & "'"
            End If
        End If

        Dim title As String = ""
        If rbtMonth.Checked Then
            title = "Cheque Required (" & cmbMonth.Text & "-" & cmbYear.Text & ")"
        Else
            title = "Cheque Required (" & dtpFromDate.Text & " to " & dtpToDate.Text & ")"
        End If

        Dim view As DataView = New DataView(varNCList)
        view.RowFilter = filterText
        Dim columnList As String() = {"LoanNo", "DueDate", "Amount", "Branch", "Product"}

        Dim noChequeList As DataTable = view.ToTable(False, columnList)

        Dim column As DataColumn = New DataColumn("SerialField")
        column.DataType = System.Type.GetType("System.Int32")
        noChequeList.Columns.Add(column)

        For Each row As DataRow In noChequeList.Rows
            If IsNumeric(row.Item(0)) Then
                row.Item("SerialField") = CInt(row.Item(0))
            Else
                row.Item("SerialField") = 0
            End If
        Next

        If noChequeList.Rows.Count > 0 Then
            Dim contactList As DataTable = DataReadWrite.ContactList(New DataView(noChequeList).ToTable(True, "LoanNo"))

            Dim report As reportNoCheque = New reportNoCheque
            Dim reportViewer As frmReportViewer = New frmReportViewer
            PrjDataBase.SetReportDataSource(report, "tbl_ComInfo")
            report.Database.Tables("IntegratedSystem_NoChequeList").SetDataSource(noChequeList)
            report.Database.Tables("IntegratedSystem_ContactList").SetDataSource(contactList)

            CType(report.Section1.ReportObjects("lblTitle"), TextObject).Text = title
            CType(report.Section1.ReportObjects("lblProduct"), TextObject).Text = cmbProduct.Text
            CType(report.Section1.ReportObjects("lblBranch"), TextObject).Text = "Branch  : " & cmbBranchName.Text
            reportViewer.Text = "Cheque Required List"
            reportViewer.rvrReport.ReportSource = report
            reportViewer.MdiParent = frmHome
            reportViewer.Dock = DockStyle.Fill

            reportViewer.Show()
        End If
    End Sub
End Class