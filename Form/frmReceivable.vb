Imports System.Runtime.Serialization
Imports System.Runtime.Serialization.Formatters.Binary
Imports System.IO

Public Class frmReceivable
    Private receivableList As DataTable
    Private pvtUser As User
    Public Sub New()
        InitializeComponent()
        Me.pvtUser = New User
        Me.receivableList = New DataTable
    End Sub
    Public Sub New(ByRef user As User)
        ' This call is required by the Windows Form Designer.
        InitializeComponent()
        ' Add any initialization after the InitializeComponent() call.
        Me.pvtUser = user
        Me.receivableList = New DataTable

        Dim newColumn As DataColumn = New DataColumn(" ")
        newColumn.DataType = System.Type.GetType("System.Boolean")
        newColumn.DefaultValue = True
        newColumn.AutoIncrement = False
        newColumn.Unique = False
        newColumn.ReadOnly = False
        Me.receivableList.Columns.Add(newColumn)

        newColumn = New DataColumn("Loan Number")
        newColumn.DataType = System.Type.GetType("System.String")
        newColumn.Unique = False
        newColumn.AutoIncrement = False
        newColumn.ReadOnly = False
        newColumn.MaxLength = 13
        Me.receivableList.Columns.Add(newColumn)

        newColumn = New DataColumn("Client Name")
        newColumn.DataType = System.Type.GetType("System.String")
        newColumn.Unique = False
        newColumn.AutoIncrement = False
        newColumn.ReadOnly = False
        newColumn.MaxLength = 70
        Me.receivableList.Columns.Add(newColumn)

        newColumn = New DataColumn("Recv. Amount")
        newColumn.DataType = System.Type.GetType("System.Decimal")
        newColumn.Unique = False
        newColumn.AutoIncrement = False
        newColumn.ReadOnly = False
        Me.receivableList.Columns.Add(newColumn)

        newColumn = New DataColumn("Product Name")
        newColumn.DataType = System.Type.GetType("System.String")
        newColumn.Unique = False
        newColumn.AutoIncrement = False
        newColumn.ReadOnly = False
        newColumn.MaxLength = 30
        Me.receivableList.Columns.Add(newColumn)

        newColumn = New DataColumn("Branch")
        newColumn.DataType = System.Type.GetType("System.String")
        newColumn.Unique = False
        newColumn.AutoIncrement = False
        newColumn.ReadOnly = False
        newColumn.MaxLength = 50
        Me.receivableList.Columns.Add(newColumn)

        newColumn = New DataColumn("ScheduleId")
        newColumn.DataType = System.Type.GetType("System.String")
        newColumn.Unique = True
        newColumn.AutoIncrement = False
        newColumn.ReadOnly = False
        Me.receivableList.Columns.Add(newColumn)

        Me.dgvInterestReceivableInfo.DataSource = Me.receivableList
        'Setting column Visible property
        Me.dgvInterestReceivableInfo.Columns(4).Visible = False
        Me.dgvInterestReceivableInfo.Columns(5).Visible = False
        Me.dgvInterestReceivableInfo.Columns(6).Visible = False
        'Setting column ReadOnly property
        Me.dgvInterestReceivableInfo.Columns(0).ReadOnly = False
        Me.dgvInterestReceivableInfo.Columns(1).ReadOnly = True
        Me.dgvInterestReceivableInfo.Columns(2).ReadOnly = True
        Me.dgvInterestReceivableInfo.Columns(3).ReadOnly = True
        'Setting column Width property
        Me.dgvInterestReceivableInfo.Columns(0).Width = 25
        Me.dgvInterestReceivableInfo.Columns(1).Width = 114
        Me.dgvInterestReceivableInfo.Columns(2).Width = 240
        Me.dgvInterestReceivableInfo.Columns(3).Width = 110
        'Setting column Resizable property
        Me.dgvInterestReceivableInfo.Columns(0).Resizable = DataGridViewTriState.False
        Me.dgvInterestReceivableInfo.Columns(1).Resizable = DataGridViewTriState.False
        Me.dgvInterestReceivableInfo.Columns(2).Resizable = DataGridViewTriState.False
        Me.dgvInterestReceivableInfo.Columns(3).Resizable = DataGridViewTriState.False
        'Format amount column
        Me.dgvInterestReceivableInfo.Columns(3).DefaultCellStyle.Format = "#,###.00"
        Me.dgvInterestReceivableInfo.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
    End Sub

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property

    Private Sub dpRecDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpRecDate.ValueChanged
        Dim myDataGridView As DataGridView = New DataGridView
        Dim dgvColCheck As New System.Windows.Forms.DataGridViewCheckBoxColumn
        dgvColCheck.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells
        dgvColCheck.Name = "dgvColCheck"
        dgvColCheck.HeaderText = ""
        dgvColCheck.TrueValue = "1"
        dgvColCheck.FalseValue = "0"
        dgvColCheck.Width = 5
        myDataGridView.Columns.Add(dgvColCheck)

        Dim dgvColLoanNo As New System.Windows.Forms.DataGridView
    End Sub

    Private Sub btnProcess_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProcess.Click
        If Me.receivableList.Rows.Count > 0 Then
            If DataReadWrite.PostMonthlyInterestRecievable(dtpRecDate.Value.Date, Me.receivableList) Then
                Dim userlog As UserLog = New UserLog(Me.pvtUser, Me.pvtUser.GetTask(""), "Interest has been posted for '" & Month(dtpRecDate.Value).ToString & "' and year '" & Year(dtpRecDate.Value).ToString & "'.")
                userlog.Add()

                MsgBox("Successful", MsgBoxStyle.Information, Me.Text)
                Me.receivableList.Rows.Clear()
                Me.dgvInterestReceivableInfo.DataSource = Me.receivableList
                lblCount.Text = "0"
                cmbLoanNumber.Items.Clear()
                'cmbLoanNumber.Enabled = False
                'cmbBranchName.Enabled = False
                'cmbProduct.Enabled = False
            End If
        End If
        'MsgBox(Me.receivableList.Rows(0).Item(1).ToString)
    End Sub

    Private Sub btnShowLoan_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnShowLoan.Click
        Me.receivableList.Clear()
        Me.receivableList = DataReadWrite.FindMonthlyInterestReceivable(dtpRecDate.Value, Me.receivableList)

        dgvInterestReceivableInfo.DataSource = receivableList

        If Me.receivableList.Rows.Count > 0 Then
            chkAllSelect.Checked = True
        End If

        cmbLoanNumber.Items.Clear()
        For Each row As DataRow In Me.receivableList.Rows
            cmbLoanNumber.Items.Add(row.Item(1).ToString)
        Next
        cmbBranchName.SelectedItem = "All Branches"
        cmbProduct.SelectedItem = "All Products"
        lblCount.Text = Me.dgvInterestReceivableInfo.RowCount.ToString
        txtTotal.Text = Format(TotalReceivableAmount(), "Tk #,###.00")

    End Sub

    Private Sub frmReceivable_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        chkAllSelect.Checked = False

        'Load branch list
        cmbBranchName.Items.Add("All Branches")
        Dim branchList As DataTable = New DataTable
        branchList = Domain.getBranchList
        For Each row As DataRow In branchList.Rows
            cmbBranchName.Items.Add(row.Item(0).ToString)
        Next

        'Load product list
        cmbProduct.Items.Add("All Products")
        Dim productList As DataTable = New DataTable
        productList = Domain.getProductGroupNameList
        For Each row As DataRow In productList.Rows
            cmbProduct.Items.Add(row.Item(0).ToString)
        Next

        If Not Me.pvtUser.IsPermitted("Post Interest Receivable") Then btnProcess.Visible = False
    End Sub

    Private Sub cmbBranchName_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbBranchName.Click
        cmbLoanNumber.SelectedIndex = -1
    End Sub

    Private Sub cmbBranchName_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbBranchName.SelectedIndexChanged
        Me.SelectedList()
    End Sub
    Private Sub SelectedList()
        If cmbLoanNumber.SelectedIndex = -1 Then
            Dim view As DataView = New DataView(Me.receivableList)
            If cmbBranchName.SelectedIndex > 0 Then
                If cmbProduct.SelectedIndex > 0 Then
                    view.RowFilter = "Branch = '" & cmbBranchName.Text & "' and " & "[Product Name] = '" & cmbProduct.Text & "'"
                Else
                    view.RowFilter = "Branch = '" & cmbBranchName.Text & "'"
                End If
            Else
                If cmbProduct.SelectedIndex > 0 Then
                    view.RowFilter = "[Product Name] = '" & cmbProduct.Text & "'"
                End If
            End If

            dgvInterestReceivableInfo.DataSource = view
            lblCount.Text = dgvInterestReceivableInfo.RowCount.ToString
            txtTotal.Text = Format(TotalReceivableAmount(), "Tk #,###.00")
        End If
    End Sub

    Private Sub cmbProduct_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbProduct.Click
        cmbLoanNumber.SelectedIndex = -1
    End Sub

    Private Sub cmbProduct_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbProduct.GotFocus
        cmbLoanNumber.SelectedIndex = -1
    End Sub

    Private Sub cmbProduct_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbProduct.SelectedIndexChanged
        Me.SelectedList()
    End Sub

    Private Sub cmbLoanNumber_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbLoanNumber.SelectedIndexChanged
        Dim view As DataView = New DataView(Me.receivableList)
        view.RowFilter = "[Loan Number] = '" & cmbLoanNumber.Text & "'"

        If view.Count > 0 Then
            cmbBranchName.Text = view.Item(0).Item(5).ToString

            cmbProduct.Text = view.Item(0).Item(4).ToString
        End If

        dgvInterestReceivableInfo.DataSource = view
        lblCount.Text = dgvInterestReceivableInfo.RowCount.ToString

        txtTotal.Text = Format(TotalReceivableAmount(), "Tk #,###.00")

    End Sub

    Private Function TotalReceivableAmount() As Decimal
        Dim sum As Decimal = 0.0
        For Each dataRow As DataGridViewRow In Me.dgvInterestReceivableInfo.Rows
            If dataRow.Cells(0).Value = True Then
                sum += dataRow.Cells(3).Value
            End If
        Next
        Return sum
    End Function

    Private Sub dgvInterestReceivableInfo_CellMouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles dgvInterestReceivableInfo.CellMouseClick
        Try
            If e.Button = Windows.Forms.MouseButtons.Left Then
                If dgvInterestReceivableInfo.SelectedCells.Item(0).ColumnIndex = 0 Then
                    If dgvInterestReceivableInfo.SelectedCells.Count = 1 Then
                        Dim number As Decimal = 0.0
                        If dgvInterestReceivableInfo.SelectedCells.Item(0).EditedFormattedValue = True Then
                            number = Microsoft.VisualBasic.Right(txtTotal.Text, txtTotal.TextLength - 3) _
                                                - dgvInterestReceivableInfo.CurrentRow.Cells(3).Value
                        Else
                            number = Microsoft.VisualBasic.Right(txtTotal.Text, txtTotal.TextLength - 3) _
                                                + dgvInterestReceivableInfo.CurrentRow.Cells(3).Value

                        End If
                        txtTotal.Text = Format(number, "Tk #,###.00")
                    End If
                End If
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub dgvInterestReceivableInfo_CellMouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles dgvInterestReceivableInfo.CellMouseDoubleClick
        Try
            If e.Button = Windows.Forms.MouseButtons.Left Then
                If dgvInterestReceivableInfo.SelectedCells.Item(0).ColumnIndex = 0 Then
                    If dgvInterestReceivableInfo.SelectedCells.Count = 1 Then
                        Dim number As Decimal = 0.0
                        If dgvInterestReceivableInfo.SelectedCells.Item(0).EditedFormattedValue = True Then
                            number = Microsoft.VisualBasic.Right(txtTotal.Text, txtTotal.TextLength - 3) _
                                                - dgvInterestReceivableInfo.CurrentRow.Cells(3).Value
                        Else
                            number = Microsoft.VisualBasic.Right(txtTotal.Text, txtTotal.TextLength - 3) _
                                                + dgvInterestReceivableInfo.CurrentRow.Cells(3).Value

                        End If
                        txtTotal.Text = Format(number, "Tk #,###.00")
                    End If
                End If
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub dgvInterestReceivableInfo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles dgvInterestReceivableInfo.KeyPress
        Try
            If e.KeyChar = Chr(Keys.Space) Then
                If dgvInterestReceivableInfo.SelectedCells.Item(0).ColumnIndex = 0 Then
                    Dim number As Decimal = 0.0
                    If dgvInterestReceivableInfo.SelectedCells.Item(0).EditedFormattedValue = True Then
                        number = Microsoft.VisualBasic.Right(txtTotal.Text, txtTotal.TextLength - 3) _
                                            - dgvInterestReceivableInfo.CurrentRow.Cells(3).Value
                    Else
                        number = Microsoft.VisualBasic.Right(txtTotal.Text, txtTotal.TextLength - 3) _
                                            + dgvInterestReceivableInfo.CurrentRow.Cells(3).Value

                    End If
                    txtTotal.Text = Format(number, "Tk #,###.00")
                End If
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub chkAllSelect_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllSelect.CheckedChanged
        If chkAllSelect.Checked Then
            For Each row As DataGridViewRow In dgvInterestReceivableInfo.Rows
                row.Cells(0).Value = True
            Next
        Else
            For Each row As DataGridViewRow In dgvInterestReceivableInfo.Rows
                row.Cells(0).Value = False
            Next
        End If

        txtTotal.Text = Format(TotalReceivableAmount(), "Tk #,###.00")
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        DataReadWrite.PostMonthlyInterestRecievable(dtpRecDate.Value, Me.receivableList)
    End Sub
End Class