Imports CrystalDecisions.CrystalReports.Engine

Public Class frmChequeDishonor
    Private listOfBundle As DataTable
    Private listOfCheque As DataTable
    Private pvtUser As User

    Private listOfDishonorReason As DataTable
    Public Sub New()
        InitializeComponent()
        Me.listOfBundle = New DataTable()
        Me.InitBundleList()
        Me.listOfCheque = New DataTable()
        Me.InitChequeList()
        Me.listOfDishonorReason = New DataTable
        Me.pvtUser = New User
    End Sub
    Public Sub New(ByRef user As User)
        InitializeComponent()
        Me.listOfBundle = New DataTable()
        Me.InitBundleList()

        Me.listOfCheque = New DataTable()
        Me.InitChequeList()

        Me.listOfDishonorReason = New DataTable
        Me.pvtUser = user
    End Sub
    Private Sub InitBundleList()
        Dim column As DataColumn = New DataColumn("ID")
        column.DataType = System.Type.GetType("System.Int32")
        column.Unique = True
        column.AutoIncrement = False
        column.ReadOnly = True
        Me.listOfBundle.Columns.Add(column)

        column = New DataColumn("Send Date")
        column.DataType = System.Type.GetType("System.DateTime")
        column.Unique = False
        column.AutoIncrement = False
        column.ReadOnly = True
        Me.listOfBundle.Columns.Add(column)
    End Sub

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property
    Private Sub InitChequeList()
        Dim column As DataColumn = New DataColumn("Tick")
        column.DataType = System.Type.GetType("System.Boolean")
        column.Unique = False
        column.AutoIncrement = False
        column.ReadOnly = False
        Me.listOfCheque.Columns.Add(column)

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

        'column = New DataColumn("Date")
        'column.DataType = System.Type.GetType("System.DateTime")
        'column.Unique = False
        'column.AutoIncrement = False
        'column.ReadOnly = True
        'Me.listOfCheque.Columns.Add(column)

        column = New DataColumn("Bank")
        column.DataType = System.Type.GetType("System.String")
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

        column = New DataColumn("Amount")
        column.DataType = System.Type.GetType("System.Double")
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
    End Sub
    Private Sub frmChequeReturn_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Dim listOfDepositBank As DataTable = DataReadWrite.DepositBank()
        For Each row As DataRow In listOfDepositBank.Rows
            cmbDepositBank.Items.Add(row.Item(0))
        Next

        cmbBranch.Items.Add("All Branches")
        Dim listOfBranch As DataTable = Domain.getBranchList()
        For Each row As DataRow In listOfBranch.Rows
            cmbBranch.Items.Add(row.Item(0))
        Next

        cmbProduct.Items.Add("All Products")
        Dim listOfProduct As DataTable = Domain.getProductGroupNameList()
        For Each row As DataRow In listOfProduct.Rows
            cmbProduct.Items.Add(row.Item(0))
        Next

        Me.listOfDishonorReason = Domain.DishonourReasonList()


        Me.dgvBundleList.DataSource = Me.listOfBundle
        dgvBundleList.Columns(0).Width = 60
        dgvBundleList.Columns(1).Width = 73
        dgvBundleList.Columns(1).DefaultCellStyle.Format = "dd-MMM-yyyy"
        dgvBundleList.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvBundleList.Columns(1).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvBundleList.Columns(1).DefaultCellStyle.Format = "dd-MMM-yyyy"

        Me.dgvDetail.DataSource = Me.listOfCheque
        Me.dgvDetail.Columns(0).HeaderText = ""
        dgvDetail.Columns(7).Visible = False
        dgvDetail.Columns(8).Visible = False
        dgvDetail.Columns(9).Visible = False
        dgvDetail.Columns(0).Width = 22
        dgvDetail.Columns(1).Width = 85
        dgvDetail.Columns(2).Width = 80
        'dgvDetail.Columns(3).Width = 70
        dgvDetail.Columns(4).Width = 85
        dgvDetail.Columns(5).Width = 90
        'dgvDetail.Columns(3).DefaultCellStyle.Format = "dd-MMM-yyyy"
        dgvDetail.Columns(5).DefaultCellStyle.Format = "Tk'.' #,###.00"
        dgvDetail.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvDetail.Columns(5).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight

        ListOfChequeBundle()

        If Not Me.pvtUser.IsPermitted("Receive Returned Cheque") Then btnMarkDishonour.Visible = False
    End Sub

    Private Overloads Sub ListOfChequeBundle()
        Me.listOfBundle.Clear()
        If txtBundleId.Text.Trim <> "" Then
            For Each row As DataRow In DataReadWrite.ListOfChequeBundle(txtBundleId.Text.Trim).Rows
                Dim newrow As DataRow = Me.listOfBundle.NewRow()
                newrow.Item(0) = row.Item(0)
                newrow.Item(1) = row.Item(1)
                Me.listOfBundle.Rows.Add(newrow)
            Next
            Me.cmbDepositBank.SelectedIndex = -1
        ElseIf cmbDepositBank.Text.Trim <> "" Then
            DataReadWrite.ListOfChequeBundle(dtpFromDate.Value.Date, dtpToDate.Value.Date, cmbDepositBank.Text, Me.listOfBundle)
            Me.txtBundleId.Text = ""
        Else
            DataReadWrite.ListOfChequeBundle(dtpFromDate.Value.Date, dtpToDate.Value.Date, Me.listOfBundle)
            Me.cmbDepositBank.SelectedIndex = -1
            Me.txtBundleId.Text = ""
        End If

        If Me.dgvBundleList.RowCount > 0 Then
            Me.dgvBundleList_SelectionChanged(New Object, New System.EventArgs)
        Else
            Me.listOfCheque.Clear()
        End If
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Dispose()
    End Sub

    Private Sub cmbDepositBank_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
        If e.KeyChar = Chr(Keys.Enter) Then ListOfChequeBundle()
    End Sub

    Private Sub dtpToDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpToDate.ValueChanged
        Me.txtBundleId.Text = ""
        Me.cmbDepositBank.SelectedIndex = -1
        Me.ListOfChequeBundle()
    End Sub

    Private Sub dtpFromDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpFromDate.ValueChanged
        Me.txtBundleId.Text = ""
        Me.cmbDepositBank.SelectedIndex = -1
        Me.ListOfChequeBundle()
    End Sub

    Private Sub cmbDepositBank_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbDepositBank.SelectedIndexChanged
        If cmbDepositBank.SelectedIndex <> -1 Then
            Me.txtBundleId.Text = ""
            Me.ListOfChequeBundle()
        End If

    End Sub

    Private Sub txtBundleId_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtBundleId.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            Me.cmbDepositBank.SelectedIndex = -1
            Me.ListOfChequeBundle()
        End If

    End Sub

    Private Sub dgvBundleList_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgvBundleList.SelectionChanged
        If Me.dgvBundleList.RowCount > 0 Then
            Me.listOfCheque.Clear()
            DataReadWrite.ListOfChequeInBundle(dgvBundleList.CurrentRow.Cells(0).Value, Me.listOfCheque)
            'dgvDetail.DataSource = Me.listOfCheque

            cmbBranch.SelectedIndex = 0
            cmbProduct.SelectedIndex = 0
        End If
    End Sub

    Private Sub cmbBranch_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbBranch.SelectedIndexChanged
        SeletedCheque()
    End Sub

    Private Sub SeletedCheque()
        Dim view As DataView = New DataView(Me.listOfCheque)
        If cmbBranch.SelectedIndex > 0 Then
            Dim branch As Integer = Domain.getBranchID(cmbBranch.Text)
            If cmbProduct.SelectedIndex > 0 Then
                view.RowFilter = "Branch = '" & branch & "' And Product = '" & cmbProduct.Text & "'"
            Else
                view.RowFilter = "Branch = '" & branch & "'"
            End If
        Else
            If cmbProduct.SelectedIndex > 0 Then
                view.RowFilter = "Product = '" & cmbProduct.Text & "'"
            End If
        End If

        dgvDetail.DataSource = view
    End Sub

    Private Sub cmbProduct_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbProduct.SelectedIndexChanged
        SeletedCheque()
    End Sub

    Private Sub dgvDetail_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles dgvDetail.MouseClick
        If Me.dgvDetail.RowCount > 0 Then
            If e.Button = Windows.Forms.MouseButtons.Right Then
                If Me.dgvDetail.CurrentRow.Cells(0).Value Then
                    Dim xPosition As Integer = Me.Left + Me.GroupBox1.Left + Me.dgvDetail.Left + e.X
                    Dim yPosition As Integer = Me.Top + Me.GroupBox1.Top + Me.dgvDetail.Top + e.Y + 100

                    Me.dgvDetail.Item(7, Me.dgvDetail.SelectedRows(0).Index).ContextMenuStrip = Me.cntxMenuStrip
                    Me.dgvDetail.Item(7, Me.dgvDetail.SelectedRows(0).Index).ContextMenuStrip.Show(xPosition, yPosition)
                End If
            End If
        End If
    End Sub

    Private Sub cntxMenuStrip_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles cntxMenuStrip.ItemClicked
        'Dim view As DataView = New DataView(Me.listOfCheque)
        'view.RowFilter = "ChequeId = '" & Me.dgvDetail.CurrentRow.Cells(7).Value & "'"
        'view.Item(0).Item(6) = e.ClickedItem.Text

        'Me.dgvDetail.DataSource = Me.listOfCheque
        Me.dgvDetail.CurrentRow.Cells(6).Value = e.ClickedItem.Text
    End Sub

    Private Sub cntxMenuStrip_Opening(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles cntxMenuStrip.Opening
        Me.cntxMenuStrip.Items.Clear()
        For Each row As DataRow In Me.listOfDishonorReason.Rows
            Me.cntxMenuStrip.Items.Add(row.Item(0))
        Next
    End Sub

    Private Sub btnMarkDishonour_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMarkDishonour.Click
        If dgvDetail.RowCount > 0 Then
            Dim list As DataTable = New DataTable()

            Dim column As DataColumn
            column = New DataColumn("BundleId")
            column.DataType = System.Type.GetType("System.String")
            list.Columns.Add(column)

            column = New DataColumn("ChequeId")
            column.DataType = System.Type.GetType("System.String")
            list.Columns.Add(column)

            column = New DataColumn("Remarks")
            column.DataType = System.Type.GetType("System.String")
            list.Columns.Add(column)

            Dim view As DataView = New DataView(Me.listOfCheque)
            view.RowFilter = "Tick = 1"

            Dim bundleId As String = dgvBundleList.CurrentRow.Cells(0).Value.ToString
            For i As Integer = 0 To view.Count - 1
                Dim datarow As DataRow = list.NewRow()
                datarow.Item("BundleId") = bundleId
                datarow.Item("ChequeId") = view.Item(i).Item("ChequeId")
                If view.Item(i).Item("Reason") = "" Then
                    MsgBox("Please input dishonour reason to all selected check(s).", MsgBoxStyle.Information, Me.Text)
                    Exit Sub
                End If
                datarow.Item("Remarks") = view.Item(i).Item("Reason")
                list.Rows.Add(datarow)
            Next
            If list.Rows.Count > 0 Then
                If DataReadWrite.MarkDishonor(list) Then
                    Dim userlog As UserLog = New UserLog(Me.pvtUser, Me.pvtUser.GetTask("Cheque Return"), "Cheque(s) marked as Overdue.")
                    userlog.Add()

                    MsgBox("Selected cheque(s) has been processed successfully", MsgBoxStyle.Information, Me.Text)
                    Me.dgvBundleList_SelectionChanged(sender, New EventArgs)
                End If
            End If
        End If
    End Sub

    Private Sub dgvBundleList_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvBundleList.CellContentClick

    End Sub

    Private Sub txtBundleId_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBundleId.TextChanged
        If Me.dgvBundleList.RowCount > 0 Then
            Me.listOfBundle.Clear()
            Me.listOfCheque.Clear()
        End If
    End Sub

    Private Sub dgvDetail_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvDetail.CellContentClick
        If Me.dgvDetail.RowCount > 0 Then
            If Me.dgvDetail.CurrentCell.ColumnIndex = 0 Then
                Me.dgvDetail.CurrentCell.Value = Not Me.dgvDetail.CurrentCell.Value
                If Me.dgvDetail.CurrentCell.Value = False Then
                    Me.dgvDetail.CurrentRow.Cells(6).Value = ""
                End If
            End If
        End If
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        Dim bundleId As String = dgvBundleList.CurrentRow.Cells(0).Value
        Dim sendDate As String = dgvBundleList.CurrentRow.Cells(1).Value

        Dim report As reportDishonorChequeList = New reportDishonorChequeList
        Dim rptForm As frmReportViewer = New frmReportViewer
        rptForm.MdiParent = frmHome
        rptForm.Dock = DockStyle.Fill
        PrjDataBase.SetReportDataSource(report)
        rptForm.rvrReport.ReportSource = report

        report.SetParameterValue(0, sendDate)
        report.SetParameterValue(1, Today.Date)
        rptForm.rvrReport.SelectionFormula = "{DishoniredChequeList;1.BundleId}= " & bundleId


        CType(report.Section1.ReportObjects("Text20"), TextObject).Text = "Bundle Id :  " & bundleId

        rptForm.Text = "Dishonored Cheque List Preview"

        rptForm.Show()
    End Sub
End Class