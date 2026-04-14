Imports CrystalDecisions.CrystalReports.Engine

Public Class frmReportChequeSend
    Private listOfBundle As DataTable
    Private listOfCheque As DataTable
    Private pvtUser As User

    Public Sub New()
        InitializeComponent()

        Me.pvtUser = New User()
        Me.listOfBundle = New DataTable()
        Dim column As DataColumn = New DataColumn("ID")
        column.DataType = System.Type.GetType("System.Int32")
        column.Unique = True
        column.AutoIncrement = False
        column.ReadOnly = False
        Me.listOfBundle.Columns.Add(column)

        column = New DataColumn("Send Date")
        column.DataType = System.Type.GetType("System.DateTime")
        column.Unique = False
        column.AutoIncrement = False
        column.ReadOnly = False
        Me.listOfBundle.Columns.Add(column)

        Me.listOfCheque = New DataTable()
        Me.listOfCheque = New DataTable()

        column = New DataColumn("Loan No.")
        column.DataType = System.Type.GetType("System.String")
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

        column = New DataColumn("Date")
        column.DataType = System.Type.GetType("System.DateTime")
        column.Unique = False
        column.AutoIncrement = False
        column.ReadOnly = True
        Me.listOfCheque.Columns.Add(column)

        column = New DataColumn("Amount")
        column.DataType = System.Type.GetType("System.Double")
        column.Unique = False
        column.AutoIncrement = False
        column.ReadOnly = True
        Me.listOfCheque.Columns.Add(column)

        column = New DataColumn("Cheque No.")
        column.DataType = System.Type.GetType("System.String")
        column.Unique = False
        column.AutoIncrement = False
        column.ReadOnly = True
        Me.listOfCheque.Columns.Add(column)

        column = New DataColumn("Bank")
        column.DataType = System.Type.GetType("System.String")
        column.Unique = False
        column.AutoIncrement = False
        column.ReadOnly = True
        Me.listOfCheque.Columns.Add(column)


        column = New DataColumn("Reason")
        column.DataType = System.Type.GetType("System.String")
        column.Unique = False
        column.AutoIncrement = False
        column.ReadOnly = False
        Me.listOfCheque.Columns.Add(column)

        column = New DataColumn("ChequeId")
        column.DataType = System.Type.GetType("System.String")
        column.Unique = False
        column.AutoIncrement = False
        column.ReadOnly = True
        Me.listOfCheque.Columns.Add(column)

        column = New DataColumn("Branch")
        column.DataType = System.Type.GetType("System.Int32")
        column.Unique = False
        column.AutoIncrement = False
        column.ReadOnly = True
        Me.listOfCheque.Columns.Add(column)

        column = New DataColumn("Product")
        column.DataType = System.Type.GetType("System.String")
        column.Unique = False
        column.AutoIncrement = False
        column.ReadOnly = True
        Me.listOfCheque.Columns.Add(column)

        Me.InitDgvBundleList()
        Me.InitDgvDetail()
    End Sub

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property

    Private Sub frmReportChequeSend_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim list As DataTable = New DataTable()

        cmbDepositBank.Items.Add("All Bank")
        list = DataReadWrite.DepositBank()
        For Each row As DataRow In list.Rows
            cmbDepositBank.Items.Add(row.Item(0))
        Next

        Me.ListOfChequeBundle()
    End Sub

    Private Sub InitDgvBundleList()
        dgvBundleList.DataSource = Me.listOfBundle

        Me.dgvBundleList.Columns(0).HeaderText = "ID"
        Me.dgvBundleList.Columns(1).HeaderText = "Send Date"

        dgvBundleList.Columns(0).Width = 60
        dgvBundleList.Columns(1).Width = 73
        dgvBundleList.Columns(1).DefaultCellStyle.Format = "dd-MMM-yyyy"
        dgvBundleList.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvBundleList.Columns(1).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvBundleList.Columns(1).DefaultCellStyle.Format = "dd-MMM-yyyy"
    End Sub

    Private Sub InitDgvDetail()
        Me.dgvDetail.DataSource = Me.listOfCheque

        dgvDetail.Columns(6).Visible = False
        dgvDetail.Columns(7).Visible = False
        dgvDetail.Columns(8).Visible = False
        dgvDetail.Columns(9).Visible = False

        dgvDetail.Columns(0).Width = 85
        dgvDetail.Columns(1).Width = 55
        dgvDetail.Columns(2).Width = 70
        dgvDetail.Columns(3).Width = 90
        dgvDetail.Columns(4).Width = 85

        dgvDetail.Columns(2).DefaultCellStyle.Format = "dd-MMM-yyyy"
        dgvDetail.Columns(3).DefaultCellStyle.Format = "Tk'.' #,###.00"
        dgvDetail.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvDetail.Columns(3).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
    End Sub

    Private Sub cmbDepositBank_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbDepositBank.SelectedIndexChanged
        If cmbDepositBank.SelectedIndex >= 0 Then ListOfChequeBundle()
    End Sub

    Private Overloads Sub ListOfChequeBundle()
        Me.listOfBundle.Clear()
        Me.listOfCheque.Clear()
        If cmbDepositBank.SelectedIndex > 0 Then
            DataReadWrite.ListOfChequeBundle(dtpFromDate.Value.Date, dtpToDate.Value.Date, cmbDepositBank.Text, Me.listOfBundle)
        Else
            DataReadWrite.ListOfChequeBundle(dtpFromDate.Value.Date, dtpToDate.Value.Date, Me.listOfBundle)
            cmbDepositBank.SelectedIndex = -1
        End If

        If Me.listOfBundle.Rows.Count > 0 Then
            Me.dgvBundleList_SelectionChanged(Me, New EventArgs)
        End If
    End Sub

    Private Sub dgvBundleList_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgvBundleList.SelectionChanged
        If dgvBundleList.CurrentRow IsNot Nothing Then
            Me.listOfCheque.Clear()
            DataReadWrite.ListOfChequeInBundle(dgvBundleList.CurrentRow.Cells(0).Value, Me.listOfCheque)
        End If
    End Sub

    Private Sub dtpFromDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpFromDate.ValueChanged
        Me.cmbDepositBank.SelectedIndex = -1
        Me.ListOfChequeBundle()
    End Sub

    Private Sub dtpToDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpToDate.ValueChanged
        Me.cmbDepositBank.SelectedIndex = -1
        Me.ListOfChequeBundle()
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        If dgvBundleList.RowCount > 0 Then
            Dim report As ReportDocument = New ReportDocument()
            Dim reportviewer As frmReportViewer = New frmReportViewer()

            report = New rptChqSendtoBank()
            PrjDataBase.SetReportDataSource(report)
            reportviewer.rvrReport.ReportSource = report
            report.RecordSelectionFormula = "{V_ChequeSendToBank.BundleId} = " & dgvBundleList.CurrentRow.Cells(0).Value

            reportviewer.rvrReport.Refresh()
            reportviewer.Text = "Cheque Send to Bank Preview"
            reportviewer.MdiParent = frmHome
            reportviewer.Dock = DockStyle.Fill
            reportviewer.Show()
        End If
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class