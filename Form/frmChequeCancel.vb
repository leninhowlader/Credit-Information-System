Public Class frmChequeCancel
    Private pvtUser As User
    Private pvtLoan As Loan
    Private listOfCheque As List(Of Cheque)
    Private tmpChequeData As DataTable
    Private cancelSummary As DataTable

    Public Sub New()
        InitializeComponent()
        Me.pvtLoan = New Loan()
        Me.listOfCheque = New List(Of Cheque)
        Me.tmpChequeData = New DataTable
        Me.user = New User

        Dim column As DataColumn
        column = New DataColumn("Tick")
        column.DataType = System.Type.GetType("System.Boolean")
        Me.tmpChequeData.Columns.Add(column)

        column = New DataColumn("Cheque Number")
        column.DataType = System.Type.GetType("System.String")
        Me.tmpChequeData.Columns.Add(column)

        column = New DataColumn("Cheque Date")
        column.DataType = System.Type.GetType("System.DateTime")
        Me.tmpChequeData.Columns.Add(column)

        column = New DataColumn("Amount")
        column.DataType = System.Type.GetType("System.Decimal")
        Me.tmpChequeData.Columns.Add(column)

        column = New DataColumn("ChequeId")
        column.DataType = System.Type.GetType("System.String")
        Me.tmpChequeData.Columns.Add(column)

        Me.cancelSummary = New DataTable
        column = New DataColumn("Date")
        column.DataType = System.Type.GetType("System.DateTime")
        Me.cancelSummary.Columns.Add(column)

        column = New DataColumn("No. of Cheque")
        column.DataType = System.Type.GetType("System.Int32")
        Me.cancelSummary.Columns.Add(column)
    End Sub

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property
    Private Sub txtLoanNo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtLoanNo.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            Me.listOfCheque.Clear()

            Me.pvtLoan = New Loan(txtLoanNo.Text.Trim)
            If Me.pvtLoan.Valid Then
                lblName.Text = Me.pvtLoan.Client.Name.FullName
                DataReadWrite.Assemble(Me.listOfCheque, Me.pvtLoan)

                Me.tmpChequeData.Clear()
                For Each cheque As Cheque In Me.listOfCheque
                    If cheque.Status = "Fresh Cheque" Then
                        Dim row As DataRow = Me.tmpChequeData.NewRow()
                        row.Item(0) = False
                        row.Item(1) = cheque.ChequeNumber
                        row.Item(2) = cheque.ChequeDate
                        row.Item(3) = cheque.ChequeAmount
                        row.Item(4) = cheque.ChequeId
                        Me.tmpChequeData.Rows.Add(row)
                    End If
                Next

                Me.cancelSummary.Clear()
                For Each row As DataRow In DataReadWrite.CanceledChequeSummary(Me.pvtLoan).Rows
                    Dim newrow As DataRow = Me.cancelSummary.NewRow()
                    newrow.Item(0) = row.Item(0)
                    newrow.Item(1) = row.Item(1)
                    Me.cancelSummary.Rows.Add(newrow)
                Next
            End If
        End If
    End Sub

    Private Sub txtLoanNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLoanNo.TextChanged
        Me.tmpChequeData.Rows.Clear()
        Me.lblName.Text = ""
        Me.listOfCheque.Clear()
        Me.cancelSummary.Clear()
    End Sub

    Private Sub btnReturn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReturn.Click
        Dim view As DataView = New DataView(Me.tmpChequeData)
        view.RowFilter = "Tick = 1"

        If view.Count > 0 Then
            Dim listOfCanceledCheque As DataTable = New DataTable()

            Dim column As DataColumn
            column = New DataColumn("ChequeId")
            column.DataType = System.Type.GetType("System.String")
            listOfCanceledCheque.Columns.Add(column)

            For i As Integer = 0 To view.Count - 1
                Dim row As DataRow = listOfCanceledCheque.NewRow
                row.Item("ChequeId") = view.Item(i).Item("ChequeId")
                listOfCanceledCheque.Rows.Add(row)
            Next

            If DataReadWrite.ChequeCancel(listOfCanceledCheque, Me.User, Me.txtRemarks.Text.Trim) Then
                Dim detail As String = ""

                For Each cheque As Cheque In Me.listOfCheque
                    For Each row As DataRow In listOfCanceledCheque.Rows
                        If row.Item("ChequeId") = cheque.ChequeId Then
                            detail &= cheque.ChequeId & ","
                        End If
                    Next
                Next

                Dim userlog As UserLog = New UserLog(Me.pvtUser, Me.pvtUser.GetTask(""), "Cheque no. " & Microsoft.VisualBasic.Left(detail, detail.Length - 1) & " of loan number '" & Me.pvtLoan.ID & "' has been canceled.")
                userlog.Add()

                MsgBox("Selected cheque(s) has been canceled successfully.", MsgBoxStyle.Information, Me.Text)

                Me.txtLoanNo_KeyPress(sender, New KeyPressEventArgs(Chr(Keys.Enter)))
            End If
        End If
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnAcknowledgement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAcknowledgement.Click
        If dgvCanceledChqSummary.RowCount > 0 And txtLoanNo.Text <> "" Then
            Dim cryRpt As reportCalcelAcknowledgement = New reportCalcelAcknowledgement
            Dim rptForm As frmReportViewer = New frmReportViewer
            rptForm.MdiParent = frmHome
            rptForm.Dock = DockStyle.Fill


            PrjDataBase.SetReportDataSource(cryRpt)
            rptForm.rvrReport.ReportSource = cryRpt

            rptForm.rvrReport.SelectionFormula = "{V_ChqCalcelRpt.LoanNo}>= '" & txtLoanNo.Text.Trim & "' " _
                                                         & "and {V_ChqCalcelRpt.DateofCancelation}= #" & dgvCanceledChqSummary.CurrentRow.Cells(0).Value & "#"

            rptForm.rvrReport.Refresh()
            rptForm.Text = "Acknowledgement Preview"
            rptForm.Show()
        End If
    End Sub

    Private Sub frmChequeCancel_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'If Not Me.pvtUser.IsPermitted("Cancel Cheque") Then btnReturn.Visible = False

        Me.dgvFreshChequeList.DataSource = Me.tmpChequeData
        Me.dgvFreshChequeList.Columns(0).Width = 28
        Me.dgvFreshChequeList.Columns(1).Width = 120
        Me.dgvFreshChequeList.Columns(2).Width = 100
        Me.dgvFreshChequeList.Columns(3).Width = 115
        Me.dgvFreshChequeList.Columns(4).Visible = False

        Me.dgvFreshChequeList.Columns(0).HeaderText = ""
        Me.dgvFreshChequeList.Columns(2).DefaultCellStyle.Format = "dd-MMM-yyyy"
        Me.dgvFreshChequeList.Columns(3).DefaultCellStyle.Format = "Tk'.' #,##0.00"
        Me.dgvFreshChequeList.Columns(2).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        Me.dgvFreshChequeList.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        Me.dgvFreshChequeList.Columns(3).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.dgvFreshChequeList.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        Me.dgvCanceledChqSummary.DataSource = Me.cancelSummary
        Me.dgvCanceledChqSummary.Columns(0).Width = 80
        Me.dgvCanceledChqSummary.Columns(1).Width = 85

        Me.dgvCanceledChqSummary.Columns(0).DefaultCellStyle.Format = "dd-MMM-yyyy"
        Me.dgvCanceledChqSummary.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
    End Sub

    Private Sub dgvFreshChequeList_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvFreshChequeList.CellContentClick
        If Me.dgvFreshChequeList.RowCount > 0 Then
            If Me.dgvFreshChequeList.CurrentCell.ColumnIndex = 0 Then
                Me.dgvFreshChequeList.CurrentCell.Value = Not Me.dgvFreshChequeList.CurrentCell.Value
            End If
        End If
    End Sub
End Class
