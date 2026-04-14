Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared


Public Class frmPemiSchedule
    Private pvtUser As User
    Private pvtLoan As Loan
    Private pvtBasicList As DataTable
    Private pvtDisburseList As DataTable
    Private pvtInterestAmount As Decimal

    Public Sub New()
        InitializeComponent()
        Me.pvtUser = New User()
        Me.pvtLoan = New Loan()
        Me.pvtBasicList = New DataTable()
        Me.InitBasicList(Me.pvtBasicList)
        Me.pvtDisburseList = New DataTable()
        Me.InitDisburseList(Me.pvtDisburseList)
        Me.pvtInterestAmount = -1.0
    End Sub

    Public Sub New(ByRef user As User)
        InitializeComponent()
        Me.pvtUser = user
        Me.pvtLoan = New Loan()
        Me.pvtBasicList = New DataTable()
        Me.InitBasicList(Me.pvtBasicList)
        Me.pvtDisburseList = New DataTable()
        Me.InitDisburseList(Me.pvtDisburseList)
        Me.pvtInterestAmount = -1.0
    End Sub

    Private Sub InitBasicList(ByRef list As DataTable)
        Dim column As DataColumn = New DataColumn("Loan No.")
        column.DataType = System.Type.GetType("System.String")
        column.Unique = True
        column.ReadOnly = True
        column.AutoIncrement = False
        list.Columns.Add(column)

        column = New DataColumn("Client Name")
        column.DataType = System.Type.GetType("System.String")
        column.Unique = False
        column.ReadOnly = True
        column.AutoIncrement = False
        list.Columns.Add(column)

        column = New DataColumn("Rate")
        column.DataType = System.Type.GetType("System.Decimal")
        column.Unique = False
        column.ReadOnly = True
        column.AutoIncrement = False
        list.Columns.Add(column)

        column = New DataColumn("DTIC")
        column.DataType = System.Type.GetType("System.DateTime")
        column.Unique = False
        column.ReadOnly = True
        column.AutoIncrement = False
        list.Columns.Add(column)
    End Sub

    Private Sub InitDisburseList(ByRef list As DataTable)
        Dim column As DataColumn = New DataColumn("Disburse Date")
        column.DataType = System.Type.GetType("System.DateTime")
        column.ReadOnly = True
        column.AutoIncrement = False
        list.Columns.Add(column)

        column = New DataColumn("Amount")
        column.DataType = System.Type.GetType("System.Double")
        column.ReadOnly = True
        column.AutoIncrement = False
        list.Columns.Add(column)
    End Sub

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property

    Private Sub frmPemiSchedule_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.txtLoanNo.Visible = rbtIrregular.Checked
        Me.LoadBasicData()
        Me.dgvLoanList.DataSource = Me.pvtBasicList
        Me.dgvLoanList.Columns(0).Width = 74
        Me.dgvLoanList.Columns(1).Width = 106
        Me.dgvLoanList.Columns(2).Width = 39
        Me.dgvLoanList.Columns(3).Width = 68
        Me.dgvLoanList.Columns(3).DefaultCellStyle.Format = "dd-MMM-yyyy"

        Me.dgvDisbursementList.DataSource = Me.pvtDisburseList
        Me.dgvDisbursementList.Columns(0).Width = 81
        Me.dgvDisbursementList.Columns(1).Width = 103
        Me.dgvDisbursementList.Columns(0).DefaultCellStyle.Format = "dd-MMM-yyyy"
        Me.dgvDisbursementList.Columns(1).DefaultCellStyle.Format = "Tk'.' #,##0.00"
        Me.dgvDisbursementList.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.dgvDisbursementList.Columns(1).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight

        Me.panelLoanNumber.Visible = False

        If Me.User.IsPermitted("Create Schedule") Then Me.btnSave.Visible = True
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If Me.pvtInterestAmount > 0 Then
            Dim intTilldate As DateTime

            If rbtRegular.Checked Then
                intTilldate = DateSerial(Year(Me.dtpCalculationDate.Value.Date) _
                                                          , Month(Me.dtpCalculationDate.Value.Date) + 1, 0)
            Else
                intTilldate = Me.dtpCalculationDate.Value.Date
            End If

            If DataReadWrite.PemiOrIdcpSchedule(Me.dgvLoanList.CurrentRow.Cells(0).Value, Me.pvtInterestAmount, intTilldate, Me.pvtUser) > 0 Then
                MsgBox("Pemi/Idcp interest schedule has been created successfully.", MsgBoxStyle.Information, Me.Text)
                If Me.rbtRegular.Checked Then
                    Me.LoadBasicData()
                Else
                    Me.pvtBasicList.Clear()
                    Me.pvtDisburseList.Clear()
                    Me.txtLoanNo.Clear()
                    Me.txtTotalReceivable.Text = "Tk. 0.00"
                End If


            Else
                MsgBox("Schedule could not be saved!", MsgBoxStyle.Information, Me.Text)
            End If
        End If
    End Sub

    Private Sub rbtIrregular_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtIrregular.CheckedChanged
        If rbtIrregular.Checked Then
            Me.txtLoanNo.Visible = True
            Me.pvtBasicList.Clear()
            Me.pvtDisburseList.Clear()
            Me.pvtInterestAmount = -1
            Me.txtTotalReceivable.Text = "Tk. 0.00"
            Me.dgvLoanList.Enabled = False
        Else
            Me.txtLoanNo.Text = ""
            Me.LoadBasicData()
            Me.txtLoanNo.Visible = False
            Me.dgvLoanList.Enabled = True
        End If
    End Sub

    Private Sub dtpCalculationDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpCalculationDate.ValueChanged
        If rbtIrregular.Checked Then
            Me.txtLoanNo_KeyPress(sender, New KeyPressEventArgs(Chr(Keys.Enter)))
        Else
            Me.LoadBasicData()
        End If
    End Sub

    Private Sub LoadBasicData()
        Me.pvtBasicList.Clear()

        For Each row As DataRow In DataReadWrite.PemiOrIdcpLoanBasic(Me.dtpCalculationDate.Value.Date).Rows
            Dim newrow As DataRow = Me.pvtBasicList.NewRow()
            newrow.Item(0) = row.Item(0)
            newrow.Item(1) = row.Item(1)
            newrow.Item(2) = row.Item(2)
            newrow.Item(3) = row.Item(3)
            Me.pvtBasicList.Rows.Add(newrow)
        Next
    End Sub

    Private Sub dgvLoanList_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvLoanList.CellContentClick

    End Sub

    Private Sub LoadPemiOrIdcpAmount()
        Me.pvtDisburseList.Clear()
        For Each row As DataRow In DataReadWrite.PemiOrIdcpAmountList(dgvLoanList.CurrentRow.Cells(0).Value).Rows
            Dim newrow As DataRow = Me.pvtDisburseList.NewRow()
            newrow.Item(0) = row.Item(0)
            newrow.Item(1) = row.Item(1)
            Me.pvtDisburseList.Rows.Add(newrow)
        Next
    End Sub

    Private Sub dgvLoanList_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgvLoanList.SelectionChanged
        If Me.dgvLoanList.RowCount > 0 Then
            Dim intStartDate As DateTime, intTillDate As DateTime
            Me.LoadPemiOrIdcpAmount()

            If rbtRegular.Checked Then
                intTillDate = DateSerial(Year(Me.dtpCalculationDate.Value.Date), Month(Me.dtpCalculationDate.Value.Date) + 1, 0)
            Else
                intTillDate = Me.dtpCalculationDate.Value.Date
            End If

            Try
                intStartDate = Me.dgvLoanList.CurrentRow.Cells(3).Value
                If intStartDate.Date < intTillDate.Date Then
                    Me.pvtInterestAmount = Me.PemiOrIdcpAmount(Me.pvtDisburseList, Me.dgvLoanList.CurrentRow.Cells(2).Value, intStartDate, intTillDate)
                Else : Me.pvtInterestAmount = 0.0
                End If
            Catch ex As Exception
                intStartDate = CDate(Me.dtpCalculationDate.Value.Month & "/1/" & Me.dtpCalculationDate.Value.Year)
                Me.pvtInterestAmount = Me.PemiOrIdcpAmount(Me.pvtDisburseList, Me.dgvLoanList.CurrentRow.Cells(2).Value, intStartDate, intTillDate)
            End Try

            Me.pvtInterestAmount = Decimal.Round(Me.pvtInterestAmount)
            txtTotalReceivable.Text = Format(Me.pvtInterestAmount, "Tk'.' #,##0.00")
        End If
    End Sub

    Private Function PemiOrIdcpAmount(ByRef data As DataTable, ByVal rate As Decimal, ByVal intStartDate As DateTime, ByVal intTillDate As DateTime) As Double
        Dim interest As Double = 0.0
        Dim days As Integer = DateDiff(DateInterval.Day, intStartDate, intTillDate)

        For Each row As DataRow In data.Rows
            If row.Item(0) <= intStartDate Then
                interest += FindInterest(row.Item(1), rate, days + 1)
            Else
                interest += FindInterest(row.Item(1), rate, DateDiff(DateInterval.Day, row.Item(0), intTillDate) + 1)
            End If
        Next

        Return interest
    End Function

    Private Function FindInterest(ByVal amount As Double, ByVal rate As Decimal, ByVal numberOfDays As Integer) As Double
        Return (amount * rate * numberOfDays * 0.01 / 360)
    End Function

    Private Sub txtLoanNo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtLoanNo.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            If Me.txtLoanNo.Text.Trim <> "" Then
                Me.pvtBasicList.Clear()
                Dim view As DataView = New DataView(DataReadWrite.PemiOrIdcpLoanBasic(Me.dtpCalculationDate.Value.Date))
                view.RowFilter = "LoanNo = '" & Me.txtLoanNo.Text.Trim & "'"
                For Each row As DataRow In view.ToTable().Rows
                    Dim newrow As DataRow = Me.pvtBasicList.NewRow()
                    newrow.Item(0) = row.Item(0)
                    newrow.Item(1) = row.Item(1)
                    newrow.Item(2) = row.Item(2)
                    newrow.Item(3) = row.Item(3)
                    Me.pvtBasicList.Rows.Add(newrow)
                Next
            End If
        End If
    End Sub

    Private Sub txtLoanNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLoanNo.TextChanged
        Me.pvtBasicList.Clear()
        Me.pvtDisburseList.Clear()
        Me.txtTotalReceivable.Text = "Tk. 0.00"
        Me.pvtInterestAmount = -1.0
    End Sub

    Private Sub btnPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        Me.panelLoanNumber.Visible = True
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Me.panelLoanNumber.Visible = False
    End Sub

    Private Sub btnOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOk.Click
        If Me.txtPrintLoan.Text <> "" Then
            Dim report As reportPEMISchedule = New reportPEMISchedule
            Dim rptViewer As frmReportViewer = New frmReportViewer

            PrjDataBase.SetReportDataSource(report)
            rptViewer.rvrReport.ReportSource = report
            rptViewer.rvrReport.SelectionFormula = "{V_InterestSheet.Loanno}= '" & txtPrintLoan.Text.Trim & "' and " _
                                                    & "{V_InterestSheet.Purpose}='Pre-Installment'"

            rptViewer.MdiParent = frmHome
            rptViewer.Dock = DockStyle.Fill
            rptViewer.Show()
        Else
            MsgBox("Please insert loan number.", MsgBoxStyle.Information, Me.Text)
            Me.txtPrintLoan.Focus()
            Exit Sub
        End If

        Me.panelLoanNumber.Visible = False
    End Sub
End Class