Public Class frmPaymentReceipt
    Private pvtUser As User
    Private pvtPaymentList As DataTable
    Private pvtLoan As Loan

    Public Sub New()
        InitializeComponent()
        Me.pvtUser = New User()

        Me.pvtPaymentList = New DataTable()
        Dim datacolumn As DataColumn = New DataColumn("ID")
        datacolumn.DataType = System.Type.GetType("System.Int32")
        datacolumn.AutoIncrement = False
        datacolumn.Unique = True
        datacolumn.ReadOnly = True
        Me.pvtPaymentList.Columns.Add(datacolumn)

        datacolumn = New DataColumn("Rcv. Date")
        datacolumn.DataType = System.Type.GetType("System.DateTime")
        datacolumn.AutoIncrement = False
        datacolumn.Unique = False
        datacolumn.ReadOnly = True
        Me.pvtPaymentList.Columns.Add(datacolumn)

        datacolumn = New DataColumn("Amount")
        datacolumn.DataType = System.Type.GetType("System.Double")
        datacolumn.AutoIncrement = False
        datacolumn.Unique = False
        datacolumn.ReadOnly = True
        Me.pvtPaymentList.Columns.Add(datacolumn)

        datacolumn = New DataColumn("Received By")
        datacolumn.DataType = System.Type.GetType("System.String")
        datacolumn.AutoIncrement = False
        datacolumn.ReadOnly = True
        datacolumn.Unique = False
        Me.pvtPaymentList.Columns.Add(datacolumn)
    End Sub

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property

    Private Sub frmPaymentReceipt_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.dgvPaymentList.DataSource = Me.pvtPaymentList
        Me.dgvPaymentList.Columns(1).DefaultCellStyle.Format = "dd-MMM-yyyy"
        Me.dgvPaymentList.Columns(2).DefaultCellStyle.Format = "Tk'.' #,##0.00"
        Me.dgvPaymentList.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        Me.dgvPaymentList.Columns(1).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        Me.dgvPaymentList.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.dgvPaymentList.Columns(2).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.dgvPaymentList.Columns(0).Width = 55
        Me.dgvPaymentList.Columns(1).Width = 89
        Me.dgvPaymentList.Columns(2).Width = 110
        Me.dgvPaymentList.Columns(3).Width = 120
    End Sub

    Public Sub txtLoanNo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtLoanNo.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            Me.pvtLoan = New Loan(Me.txtLoanNo.Text.Trim)
            Me.lblClientName.Text = Me.pvtLoan.Client.Name.FullName

            If Me.pvtLoan.Client IsNot Nothing Then
                Me.pvtPaymentList.Clear()
                For Each row As DataRow In DataReadWrite.PaymentList(Me.pvtLoan).Rows
                    Dim newrow As DataRow = Me.pvtPaymentList.NewRow()
                    newrow.Item(0) = row.Item(0)
                    newrow.Item(1) = row.Item(1)
                    newrow.Item(2) = row.Item(2)
                    newrow.Item(3) = row.Item(3)
                    Me.pvtPaymentList.Rows.Add(newrow)
                Next

                Me.dgvPaymentList.DataSource = Me.pvtPaymentList
            End If
        End If
    End Sub

    Private Sub txtLoanNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLoanNo.TextChanged
        Me.pvtPaymentList.Clear()
        Me.dgvPaymentList.DataSource = Me.pvtPaymentList
        Me.lblClientName.Text = ""
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        Dim report As reportCashReceipt = New reportCashReceipt
        Dim form As frmReportViewer = New frmReportViewer
        PrjDataBase.SetReportDataSource(report)
        report.SetParameterValue(0, dgvPaymentList.CurrentRow.Cells(0).Value)
        form.rvrReport.ReportSource = report
        form.MdiParent = frmHome
        form.Dock = DockStyle.Fill
        form.Show()
    End Sub
End Class