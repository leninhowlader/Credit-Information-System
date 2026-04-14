Public Class frmPrepayment
    Private pvtUser As User
    Private WithEvents pvtOutstandingList As DataTable
    Private WithEvents pvtPaymentList As DataTable
    Private pvtLoan As Loan

    Public Sub New()
        InitializeComponent()
        Me.pvtUser = New User
        Me.pvtLoan = New Loan()
        Me.pvtOutstandingList = New DataTable
        Me.pvtPaymentList = New DataTable

        Dim newcolumn As DataColumn = New DataColumn("Check")
        newcolumn.DataType = System.Type.GetType("System.Boolean")
        newcolumn.Unique = False
        newcolumn.ReadOnly = False
        newcolumn.AutoIncrement = False
        Me.pvtOutstandingList.Columns.Add(newcolumn)

        newcolumn = New DataColumn("GL Name")
        newcolumn.DataType = System.Type.GetType("System.String")
        newcolumn.Unique = True
        newcolumn.ReadOnly = True
        newcolumn.AutoIncrement = False
        Me.pvtOutstandingList.Columns.Add(newcolumn)

        newcolumn = New DataColumn("Amount")
        newcolumn.DataType = System.Type.GetType("System.Double")
        newcolumn.Unique = False
        newcolumn.ReadOnly = False
        newcolumn.AutoIncrement = False
        Me.pvtOutstandingList.Columns.Add(newcolumn)

        newcolumn = New DataColumn("Check")
        newcolumn.DataType = System.Type.GetType("System.Boolean")
        newcolumn.Unique = False
        newcolumn.ReadOnly = False
        newcolumn.AutoIncrement = False
        Me.pvtPaymentList.Columns.Add(newcolumn)

        newcolumn = New DataColumn("GL Name")
        newcolumn.DataType = System.Type.GetType("System.String")
        newcolumn.Unique = True
        newcolumn.ReadOnly = True
        newcolumn.AutoIncrement = False
        Me.pvtPaymentList.Columns.Add(newcolumn)

        newcolumn = New DataColumn("Amount")
        newcolumn.DataType = System.Type.GetType("System.Double")
        newcolumn.Unique = False
        newcolumn.ReadOnly = False
        newcolumn.AutoIncrement = False
        Me.pvtPaymentList.Columns.Add(newcolumn)
    End Sub

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property

    Private Sub frmPrepayment_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.pnlSelectBank.Visible = False
        Me.cmbPrepaymentType.Visible = False
        Me.lblClientName.Text = ""

        Me.dgvOutstandingList.DataSource = Me.pvtOutstandingList
        Me.dgvOutstandingList.Columns(0).HeaderText = ""
        Me.dgvOutstandingList.Columns(0).Width = 22
        Me.dgvOutstandingList.Columns(1).Width = 145
        Me.dgvOutstandingList.Columns(2).Width = 110
        Me.dgvOutstandingList.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.dgvOutstandingList.Columns(2).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.dgvOutstandingList.Columns(2).DefaultCellStyle.Format = "Tk'.' #,##0.00"

        Me.dgvPrepayment.DataSource = Me.pvtPaymentList
        Me.dgvPrepayment.Columns(0).HeaderText = ""
        Me.dgvPrepayment.Columns(0).Width = 22
        Me.dgvPrepayment.Columns(1).Width = 145
        Me.dgvPrepayment.Columns(2).Width = 110
        Me.dgvPrepayment.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.dgvPrepayment.Columns(2).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.dgvPrepayment.Columns(2).DefaultCellStyle.Format = "Tk'.' #,##0.00"

        Me.gpbAddSubstract.Enabled = False
        Me.gpbPrepayment.Enabled = False
        Me.gpbOtherCost.Enabled = False
        Me.txtPerpaymentRate.Enabled = False

        Me.lblEmiStartDate.Text = ""
    End Sub


    Private Function ExciseDuty(ByVal prepaymentAmount As Double) As Double

        Dim amount As Double = 0.0
        Try
            If prepaymentAmount > 50000000 Then
                amount = 10000
            ElseIf prepaymentAmount > 10000000 Then
                amount = 5000
            ElseIf prepaymentAmount > 1000000 Then
                amount = 350
            ElseIf prepaymentAmount > 20000 Then
                amount = 120
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, Me.Text)
        End Try
        Return amount
    End Function

    Private Sub rbtPrepayment_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtPrepayment.CheckedChanged
        Try
            Me.cmbPrepaymentType.Visible = rbtPrepayment.Checked
            Me.cmbPrepaymentType.SelectedIndex = -1

            If Me.rbtPrepayment.Checked Then
                Me.txtPrepaymentAmount.Text = ""
                Me.txtPrepaymentAmount.Enabled = True

                If Me.dgvOutstandingList.RowCount > 0 Then
                    Me.txtOutstandingTotal.Text = Format(Me.TotalOutstanding, "Tk'.' #,##0.00")
                End If

            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, Me.Text)
        End Try
    End Sub

    Private Sub txtLoanNo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtLoanNo.KeyPress
        Try
            If e.KeyChar = Chr(Keys.Enter) Then
                Me.pvtOutstandingList.Clear()
                Me.pvtLoan = New Loan(Me.txtLoanNo.Text.Trim)
                If Me.pvtLoan.Client IsNot Nothing Then
                    Me.lblClientName.Text = Me.pvtLoan.Client.Name.FullName
                    For Each row As DataRow In DataReadWrite.OutstandingList(Me.pvtLoan, Me.dtpDate.Value.Date).Rows
                        Dim newrow As DataRow = Me.pvtOutstandingList.NewRow()
                        newrow.Item(0) = True
                        newrow.Item(1) = row.Item(0)
                        newrow.Item(2) = row.Item(1)
                        Me.pvtOutstandingList.Rows.Add(newrow)
                    Next

                    If Me.pvtLoan.EMIStartDate <> New DateTime Then
                        Me.lblEmiStartDate.Text = "(Emi Start Date: " & Format(Me.pvtLoan.EMIStartDate, "dd-MMM-yyyy") & ")"
                    Else : Me.lblEmiStartDate.Text = "(Emi Start Date: Not Found)"
                    End If

                    'Me.dgvOutstandingList.DataSource = Me.pvtOutstandingList
                    'Me.txtOutstandingTotal.Text = Format(Me.TotalOutstanding, "Tk'.' #,##0.00")

                    If Me.dgvOutstandingList.RowCount > 0 Then
                        Me.ckbAllSelect.Checked = True
                        Me.gpbAddSubstract.Enabled = True
                        Me.gpbOtherCost.Enabled = True
                    Else
                        Me.ckbAllSelect.Checked = False
                    End If

                    If Me.rbtPrepayment.Checked Then
                        For Each row As DataRow In Me.pvtOutstandingList.Rows
                            If row.Item(1) = "Home Mortgage Loan" OrElse row.Item(1) = "Commercial Mortgage Loan" _
                                OrElse row.Item(1) = "Project Mortgage Loan" Then
                                row.Item(0) = False
                            End If
                        Next
                    End If
                    Me.txtOutstandingTotal.Text = Format(Me.TotalOutstanding, "Tk'.' #,##0.00")
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, Me.Text)
        End Try
    End Sub


    Private Sub txtLoanNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLoanNo.TextChanged
        Try
            Me.pvtOutstandingList.Clear()
            Me.dgvOutstandingList.DataSource = Me.pvtOutstandingList
            Me.lblClientName.Text = ""
            Me.txtOutstandingTotal.Text = "Tk. 0.00"
            Me.pvtLoan = Nothing
            Me.ckbAllSelect.Checked = False
            Me.gpbAddSubstract.Enabled = False
            Me.gpbPrepayment.Enabled = False
            Me.gpbOtherCost.Enabled = False
            Me.txtTotalAmountPrepayment.Text = ""
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, Me.Text)
        End Try
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub rbtLoanClose_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtLoanClose.CheckedChanged
        Try
            If rbtLoanClose.Checked Then
                Me.lblDate.Text = "Loan Close Date"

                If Me.dgvOutstandingList.RowCount > 0 Then
                    For Each row As DataRow In Me.pvtOutstandingList.Rows
                        If row.Item(1) = "Home Mortgage Loan" OrElse row.Item(1) = "Commercial Mortgage Loan" _
                                    OrElse row.Item(1) = "Project Mortgage Loan" Then
                            row.Item(0) = True
                        End If
                    Next
                    Me.txtOutstandingTotal.Text = Format(Me.TotalOutstanding, "Tk'.' #,##0.00")
                End If


                'If Me.txtOutstandingTotal.Text <> "" Then
                '    Me.txtOutstandingTotal_TextChanged(sender, e)
                'End If
            Else
                Me.lblDate.Text = "Prepayment Date"
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, Me.Text)
        End Try
    End Sub

    Private Function TotalOutstanding() As Double
        Dim sumAmount As Double = 0.0
        Try
            If rbtLoanClose.Checked Then
                For Each gridrow As DataGridViewRow In Me.dgvOutstandingList.Rows
                    If gridrow.Cells(0).Value Then
                        sumAmount += gridrow.Cells(2).Value
                    End If
                Next
            Else
                For Each gridrow As DataGridViewRow In Me.dgvOutstandingList.Rows
                    If gridrow.Cells(0).Value Then
                        If gridrow.Cells(1).Value <> "Home Mortgage Loan" AndAlso gridrow.Cells(1).Value <> "Commercial Mortgage Loan" _
                          AndAlso gridrow.Cells(1).Value <> "Project Mortgage Loan" Then
                            sumAmount += gridrow.Cells(2).Value
                        End If
                    End If
                Next
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, Me.Text)
        End Try
        Return sumAmount
    End Function

    Private Sub dgvOutstandingList_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles dgvOutstandingList.MouseClick
        Try
            If e.Button = Windows.Forms.MouseButtons.Left And Me.dgvOutstandingList.CurrentCellAddress.X = 0 Then
                If Me.dgvOutstandingList.RowCount > 0 Then
                    Me.dgvOutstandingList.CurrentCell.Value = Not Me.dgvOutstandingList.CurrentCell.Value
                    Me.txtOutstandingTotal.Text = Format(Me.TotalOutstanding, "Tk'.' #,##0.00")
                    If Me.txtOutstandingTotal.Text = "Tk. 0.00" Then
                        Me.ckbAllSelect.Checked = False
                    Else : Me.ckbAllSelect.Checked = True
                    End If
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, Me.Text)
        End Try
    End Sub

    Private Sub btnAddToGrid_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddToGrid.Click
        Try
            If Me.dgvOutstandingList.RowCount > 0 Then
                If Me.cmbLedger.Text = "" Then
                    MsgBox("Please select a Ledger Head from the list.", MsgBoxStyle.Information, Me.Text)
                    Me.cmbLedger.Focus()
                ElseIf Me.txtAddSubtractAmount.Text = "" Then
                    MsgBox("Please insert amount.", MsgBoxStyle.Information, Me.Text)
                    Me.txtAddSubtractAmount.Focus()
                Else
                    Dim amount As Double = CDbl(Me.txtAddSubtractAmount.Text)

                    For Each gridrow As DataGridViewRow In Me.dgvOutstandingList.Rows
                        If gridrow.Cells(1).Value = cmbLedger.Text Then
                            gridrow.Cells(2).Value += amount
                            amount = 0.0
                            Exit For
                        End If
                    Next

                    If amount <> 0.0 Then
                        Dim row As DataRow = Me.pvtOutstandingList.NewRow()
                        row.Item(0) = True
                        row.Item(1) = cmbLedger.Text
                        row.Item(2) = amount
                        Me.pvtOutstandingList.Rows.Add(row)
                        Me.dgvOutstandingList.DataSource = Me.pvtOutstandingList
                        Me.ckbAllSelect.Checked = True
                    End If

                    Me.txtOutstandingTotal.Text = Format(Me.TotalOutstanding, "Tk'.' #,##0.00")
                    Me.cmbLedger.SelectedIndex = -1
                    Me.txtAddSubtractAmount.Text = ""
                    Me.txtPrepaymentAmount.Text = ""
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, Me.Text)
        End Try
    End Sub

    Private Sub txtOutstandingTotal_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtOutstandingTotal.TextChanged
        Try
            If dgvOutstandingList.RowCount > 0 Then
                Me.gpbPrepayment.Enabled = True

                Dim row As DataRow
                Me.pvtPaymentList.Clear()
                For Each gridrow As DataGridViewRow In Me.dgvOutstandingList.Rows
                    If gridrow.Cells(1).Value <> "Home Mortgage Loan" AndAlso gridrow.Cells(1).Value <> "Commercial Mortgage Loan" _
                    AndAlso gridrow.Cells(1).Value <> "Project Mortgage Loan" Then
                        If gridrow.Cells(0).Value Then
                            row = Me.pvtPaymentList.NewRow()
                            row.Item(0) = True
                            row.Item(1) = gridrow.Cells(1).Value
                            row.Item(2) = gridrow.Cells(2).Value
                            Me.pvtPaymentList.Rows.Add(row)
                        End If
                    End If
                Next

                If Me.rbtLoanClose.Checked Then
                    Me.txtPrepaymentAmount.Enabled = False
                    Me.txtPrepaymentAmount.Text = Me.txtOutstandingTotal.Text
                    'Else
                    'Me.txtPrepaymentAmount.Text = ""
                End If
                'Me.txtPrepaymentAmount_TextChanged(sender, e)
            Else
                Me.pvtPaymentList.Clear()
                Me.txtPrepaymentAmount.Text = ""
                Me.gpbPrepayment.Enabled = False

            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, Me.Text)
        End Try
    End Sub

    Private Sub txtPrepaymentAmount_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPrepaymentAmount.KeyPress
        If e.KeyChar <> Chr(Keys.Back) Then
            If DataValidation.DecimalOnly(txtPrepaymentAmount.Text & e.KeyChar, 2) = False Then
                e.KeyChar = Chr(Keys.None)
                Exit Sub
            ElseIf e.KeyChar = Chr(Keys.Space) Then
                e.KeyChar = Chr(Keys.None)
                Exit Sub
            End If
        End If
        Try
            If e.KeyChar <> Chr(Keys.Back) Then
                If cmbPrepaymentType.Text = "" Then
                    MsgBox("Please choose prepayment type.", MsgBoxStyle.Information, Me.Text)
                    cmbPrepaymentType.Focus()
                    e.KeyChar = Chr(Keys.None)
                Else
                    Dim principalOutstanding As Double = 0.0
                    For Each row As DataRow In Me.pvtOutstandingList.Rows
                        If row.Item(1) = "Home Mortgage Loan" OrElse row.Item(1) = "Commercial Mortgage Loan" _
                            OrElse row.Item(1) = "Project Mortgage Loan" Then
                            principalOutstanding = row.Item(2)
                        End If
                    Next
                    If rbtPrepayment.Checked AndAlso Me.txtPrepaymentAmount.Text <> "" AndAlso cmbPrepaymentType.Text = "Fixed Amount" Then
                        If CDbl(Me.txtPrepaymentAmount.Text) > principalOutstanding Then
                            If e.KeyChar <> Chr(Keys.Back) Then e.KeyChar = Chr(Keys.None)
                        End If
                    ElseIf rbtPrepayment.Checked AndAlso Me.txtPrepaymentAmount.Text <> "" AndAlso cmbPrepaymentType.Text = "Accumulated Amount" Then
                        Dim days As Integer = 0
                        If Me.pvtLoan.EMIStartDate <> New DateTime Then
                            days = Me.dtpDate.Value.Day - Me.pvtLoan.EMIStartDate.Day + 1
                        End If
                        If days < 0 Then days = 0

                        If CDbl(Me.txtPrepaymentAmount.Text) > Me.MaxAccumulatedAmount(principalOutstanding, Me.pvtLoan.InterestRate, _
                                                                                        CDec(txtPerpaymentRate.Text), days) Then
                            If e.KeyChar <> Chr(Keys.Back) Then e.KeyChar = Chr(Keys.None)
                        End If
                    End If
                End If
            Else
                If Me.txtPrepaymentAmount.Text <> "" Then Me.pvtPaymentList.Clear()
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, Me.Text)
        End Try
    End Sub

    Private Sub txtPrepaymentAmount_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPrepaymentAmount.TextChanged
        Try
            If txtPrepaymentAmount.Text <> "" Then
                Dim row As DataRow
                Me.txtPerpaymentRate.Enabled = True

                If Me.txtPerpaymentRate.Text.Trim = "" Then Me.txtPerpaymentRate.Text = "2"

                Dim prepaymentAmount As Double = 0.0
                Dim prepaymentChargeRate As Decimal = CDec(Me.txtPerpaymentRate.Text)
                Dim additionalDays As Integer = 0

                If Me.pvtLoan.EMIStartDate <> New DateTime Then
                    additionalDays = dtpDate.Value.Day - Me.pvtLoan.EMIStartDate.Day + 1
                    If additionalDays < 0 Then additionalDays = 0
                Else
                    additionalDays = dtpDate.Value.Day
                End If

                If Me.rbtPrepayment.Checked Then
                    If Me.cmbPrepaymentType.Text = "Fixed Amount" Then
                        prepaymentAmount = CDbl(txtPrepaymentAmount.Text.Replace("Tk.", "").Trim)
                    ElseIf Me.cmbPrepaymentType.Text = "Accumulated Amount" Then
                        Dim minusAmount As Double = 0.0
                        Dim cummulativeAmount As Double = CDbl(Me.txtPrepaymentAmount.Text.Replace("Tk.", "").Trim)
                        For Each row In Me.pvtOutstandingList.Rows
                            If row.Item(0) Then
                                If row.Item(1) <> "Home Mortgage Loan" AndAlso row.Item(1) <> "Commercial Mortgage Loan" _
                                    AndAlso row.Item(1) <> "Project Mortgage Loan" Then
                                    minusAmount += row.Item(2)
                                End If
                            End If
                        Next
                        If cummulativeAmount > minusAmount Then
                            prepaymentAmount = Me.PrepaymentAmount(cummulativeAmount - minusAmount, prepaymentChargeRate, Me.pvtLoan.InterestRate, additionalDays)
                        Else
                            prepaymentAmount = 0.0
                            Me.txtOutstandingTotal_TextChanged(sender, e)
                            Exit Sub
                        End If
                    Else
                        MsgBox("Please choose prepayment type.", MsgBoxStyle.Information, Me.Text)
                        Me.cmbPrepaymentType.Focus()
                        Exit Sub
                    End If
                ElseIf Me.rbtLoanClose.Checked Then
                    prepaymentAmount = CDbl(Me.txtPrepaymentAmount.Text.Replace("Tk. ", "").Trim)
                End If

                If prepaymentAmount <> 0 Then
                    Dim exists As Boolean = False
                    For Each row In Me.pvtPaymentList.Rows
                        If row.Item(1) = "Prepayment Amount" Then
                            row.Item(2) = prepaymentAmount
                            exists = True
                            Exit For
                        End If
                    Next

                    If Not exists Then
                        row = Me.pvtPaymentList.NewRow
                        row.Item(0) = True
                        row.Item(1) = "Prepayment Amount"
                        row.Item(2) = prepaymentAmount
                        Me.pvtPaymentList.Rows.Add(row)
                    End If

                    exists = False
                    For Each row In Me.pvtPaymentList.Rows
                        If row.Item(1) = "Daily Basis Interest" Then
                            row.Item(2) = Me.DailyBasisInterest(prepaymentAmount, Me.pvtLoan.InterestRate, additionalDays)
                            exists = True
                            Exit For
                        End If
                    Next

                    If Not exists Then
                        row = Me.pvtPaymentList.NewRow()
                        row.Item(0) = True
                        row.Item(1) = "Daily Basis Interest"
                        row.Item(2) = Me.DailyBasisInterest(prepaymentAmount, Me.pvtLoan.InterestRate, additionalDays)
                        Me.pvtPaymentList.Rows.Add(row)
                    End If

                    exists = False
                    For Each row In Me.pvtPaymentList.Rows
                        If row.Item(1) = "Prepayment Charge" Then
                            row.Item(2) = Me.PrepaymentCharge(prepaymentAmount, prepaymentChargeRate)
                            exists = True
                            Exit For
                        End If
                    Next

                    If Not exists Then
                        row = Me.pvtPaymentList.NewRow()
                        row.Item(0) = True
                        row.Item(1) = "Prepayment Charge"
                        row.Item(2) = Me.PrepaymentCharge(prepaymentAmount, prepaymentChargeRate)
                        Me.pvtPaymentList.Rows.Add(row)
                    End If

                    If Me.rbtLoanClose.Checked Then
                        For Each row In Me.pvtOutstandingList.Rows
                            If row.Item(1) = "Home Mortgage Loan" OrElse row.Item(1) = "Commercial Mortgage Loan" _
                                OrElse row.Item(1) = "Project Mortgage Loan" Then
                                prepaymentAmount = row.Item(2)
                            End If
                        Next
                    End If

                    exists = False
                    For Each row In Me.pvtPaymentList.Rows
                        If row.Item(1) = "Excise Duty" Then
                            row.Item(2) = Me.ExciseDuty(prepaymentAmount)
                            exists = True
                            Exit For
                        End If
                    Next

                    If Not exists Then
                        row = Me.pvtPaymentList.NewRow()
                        row.Item(0) = True
                        row.Item(1) = "Excise Duty"
                        row.Item(2) = Me.ExciseDuty(prepaymentAmount)
                        Me.pvtPaymentList.Rows.Add(row)
                    End If
                End If

                Dim sum As Double = 0
                For Each row In Me.pvtPaymentList.Rows
                    If row.Item(0) Then
                        sum += row.Item(2)
                    End If
                Next

                Me.txtTotalAmountPrepayment.Text = Format(sum, "Tk'.' #,##0.00")
            Else
                Me.txtPerpaymentRate.Text = ""
                Me.txtPerpaymentRate.Enabled = False
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, Me.Text)
        End Try
    End Sub

    Private Sub ckbAllSelect_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ckbAllSelect.Click
        Try
            If ckbAllSelect.Checked Then
                For Each gridrow As DataGridViewRow In Me.dgvOutstandingList.Rows
                    gridrow.Cells(0).Value = True
                Next
            Else
                For Each gridrow As DataGridViewRow In Me.dgvOutstandingList.Rows
                    gridrow.Cells(0).Value = False
                Next
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, Me.Text)
        End Try
        'Me.txtOutstandingTotal.Text = Format(Me.TotalOutstanding, "Tk'.' #,##0.00")
    End Sub

    Private Sub dgvPrepayment_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles dgvPrepayment.MouseClick
        Try
            If e.Button = Windows.Forms.MouseButtons.Left AndAlso Me.dgvPrepayment.CurrentCellAddress.X = 0 Then
                If Me.pvtPaymentList.Rows.Count > 0 Then
                    Me.dgvPrepayment.CurrentCell.Value = Not Me.dgvPrepayment.CurrentCell.Value

                    Dim sum As Double = 0.0
                    For Each row As DataRow In Me.pvtPaymentList.Rows
                        If row.Item(0) Then
                            sum += row.Item(2)
                        End If
                    Next

                    Me.txtTotalAmountPrepayment.Text = Format(sum, "Tk'.' #,##0.00")
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, Me.Text)
        End Try
    End Sub

    Private Sub dgvPrepayment_RowsAdded(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewRowsAddedEventArgs) Handles dgvPrepayment.RowsAdded
        Me.txtTotalAmountPrepayment.Text = Format(TotalPayment, "Tk'.' #,##0.00")
    End Sub

    Private Function TotalPayment() As Double
        Dim sumAmount As Double = 0.0
        Try
            For Each gridrow As DataGridViewRow In Me.dgvPrepayment.Rows
                sumAmount += gridrow.Cells(2).Value
            Next
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, Me.Text)
        End Try
        Return sumAmount
    End Function

    Private Function ClosingPrepaymentCharge1() As Double
        Dim rate As Double = 0.0
        Dim amount As Double = 0.0
        Dim charge As Double = 0.0
        Try
            If rbtLoanClose.Checked Then
                If Me.txtPerpaymentRate.Text <> "" Then rate = CDbl(txtPerpaymentRate.Text.Trim)
                If Me.txtOutstandingTotal.Text <> "" AndAlso Me.txtOutstandingTotal.Text <> "Tk. 0.00" Then
                    amount = CDbl(Me.txtOutstandingTotal.Text.Replace("Tk.", ""))
                End If
            End If

            If rate > 0 AndAlso amount > 0 Then
                charge = rate * amount / 100
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, Me.Text)
        End Try
        Return charge
    End Function

    'Private Function DailyBasisInterest(ByVal emiDate As DateTime, ByVal [date] As DateTime, _
    '                                    ByVal outstanding As Double, ByVal rate As Decimal) As Double
    '    Dim days As Integer = 0
    '    Dim amount As Double = 0.0

    '    days = [date].Day - emiDate.Day + 1
    '    If days < 0 Then days = 0
    '    amount = outstanding * days * rate * 0.01

    '    Return amount
    'End Function

    'Private Function PrepaymentCharge(ByVal rate As Double, ByVal outstanding As Double) As Double
    '    Dim amount As Double = 0.0
    '    amount = rate * outstanding * 0.01
    '    Return amount
    'End Function

    'Private Sub txtPerpaymentRate_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPerpaymentRate.KeyPress
    '    If e.KeyChar = Chr(Keys.Enter) Then
    '        If IsNumeric(Me.txtPerpaymentRate.Text) Then
    '            Dim prepaymentCharge As Double = Me.PrepaymentCharge(CDec(Me.txtPerpaymentRate.Text), CDbl(Me.txtPrepaymentAmount.Text.Replace("Tk.", "")))
    '            If prepaymentCharge > 0 Then
    '                For Each gridrow As DataGridViewRow In Me.dgvPrepayment.Rows
    '                    If gridrow.Cells(0).Value = "Prepayment Charge" Then
    '                        gridrow.Cells(1).Value = prepaymentCharge
    '                        prepaymentCharge = 0.0
    '                        Exit For
    '                    End If
    '                Next

    '                If prepaymentCharge > 0 Then
    '                    Dim row As DataRow = Me.pvtPaymentList.NewRow()
    '                    row.Item(0) = True
    '                    row.Item(1) = "Prepayment Charge"
    '                    row.Item(2) = prepaymentCharge
    '                    Me.pvtPaymentList.Rows.Add(row)
    '                End If
    '            End If
    '        End If
    '    End If
    'End Sub

    'Private Sub pvtOutstandingList_RowChanged() Handles pvtOutstandingList.
    '    Dim sum As Double = 0.0
    '    For Each row As DataRow In Me.pvtOutstandingList.Rows
    '        If row.Item(0) Then
    '            sum += row.Item(2)
    '        End If
    '    Next

    '    Me.txtOutstandingTotal.Text = Format(sum, "Tk'.' #,##0.00")
    'End Sub

    Private Function PrepaymentAmount(ByVal remainAmount As Double, ByVal prepaymentChargeRate As Decimal, _
                                      ByVal loanRate As Decimal, ByVal additionalDays As Integer) As Double
        Return Decimal.Round((360 * remainAmount / (360 + loanRate * additionalDays * 0.01 + 3.6 * prepaymentChargeRate)))
    End Function

    Private Function PrepaymentCharge(ByVal prepaymentAmount As Double, ByVal prepaymentChargeRate As Decimal) As Double
        Return Decimal.Round(prepaymentAmount * prepaymentChargeRate * 0.01)
    End Function

    Private Function DailyBasisInterest(ByVal prepaymentAmount As Double, ByVal loanRate As Decimal, ByVal additionalDays As Integer) As Double
        Return Decimal.Round((prepaymentAmount * loanRate * additionalDays * 0.01 / 360))
    End Function

    Private Function MaxAccumulatedAmount(ByVal principalOutstanding As Double, ByVal loanRate As Decimal, _
                                          ByVal prepaymentChargeRate As Decimal, ByVal additionalDays As Integer) As Double
        Dim maxAmount As Double = 0.0
        maxAmount += PrepaymentCharge(principalOutstanding, prepaymentChargeRate)
        maxAmount += DailyBasisInterest(principalOutstanding, loanRate, additionalDays)
        maxAmount += ExciseDuty(principalOutstanding)
        Return (principalOutstanding + maxAmount)
    End Function

    Private Sub txtPerpaymentRate_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPerpaymentRate.KeyPress
        If e.KeyChar <> Chr(Keys.Back) Then
            If DataValidation.DecimalOnly(txtPerpaymentRate.Text & e.KeyChar, 2) = False Then
                e.KeyChar = Chr(Keys.None)
                Exit Sub
            ElseIf e.KeyChar = Chr(Keys.Space) Then
                e.KeyChar = Chr(Keys.None)
                Exit Sub
            End If
        End If
        Try
            If e.KeyChar = Chr(Keys.Enter) Then
                Me.txtPrepaymentAmount_TextChanged(sender, New System.EventArgs)
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, Me.Text)
        End Try
    End Sub

    'Private Sub txtPerpaymentRate_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPerpaymentRate.TextChanged
    '    'Me.txtPrepaymentAmount_TextChanged(sender, e)
    'End Sub

    Private Sub cmbPrepaymentType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbPrepaymentType.SelectedIndexChanged
        Me.txtPrepaymentAmount_TextChanged(sender, New System.EventArgs)
    End Sub

    Private Sub dtpDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpDate.ValueChanged
        If Me.pvtOutstandingList.Rows.Count > 0 Then
            Me.txtPrepaymentAmount_TextChanged(sender, New System.EventArgs)
        End If
    End Sub

    Private Sub txtAddSubtractAmount_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtAddSubtractAmount.KeyPress
        If e.KeyChar <> Chr(Keys.Back) Then
            If DataValidation.DecimalOnly(txtAddSubtractAmount.Text & e.KeyChar, 2) = False Then
                e.KeyChar = Chr(Keys.None)
                Exit Sub
            ElseIf e.KeyChar = Chr(Keys.Space) Then
                e.KeyChar = Chr(Keys.None)
                Exit Sub
            End If
        End If
        If e.KeyChar = Chr(Keys.Enter) Then
            Me.btnAddToGrid_Click(sender, New System.EventArgs)
        End If
    End Sub

    Private Sub txtTotalAmountPrepayment_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTotalAmountPrepayment.TextChanged
        Try
            Me.cmbOtherCost.Items.Clear()
            Me.cmbOtherCost.Items.Add("Stamp Cost")

            Dim view As DataView = New DataView(Me.pvtPaymentList)
            For Each row As DataRow In view.ToTable(True, "GL Name").Rows
                Me.cmbOtherCost.Items.Add(row.Item(0))
            Next

            Me.cmbOtherCost.SelectedIndex = -1
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, Me.Text)
        End Try
    End Sub

    Private Sub btnAddCost_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddCost.Click
        Try
            If Me.pvtPaymentList.Rows.Count > 0 Then
                If Me.cmbOtherCost.Text = "" Then
                    MsgBox("Please choose an item from the list.", MsgBoxStyle.Information, Me.Text)
                    Me.cmbOtherCost.Focus()
                ElseIf Me.txtCostAmount.Text = "" Then
                    MsgBox("Please insert amount.", MsgBoxStyle.Information, Me.Text)
                    Me.txtCostAmount.Focus()
                Else
                    Dim addAmount As Double = CDbl(Me.txtCostAmount.Text)

                    Dim row As DataRow
                    For Each row In Me.pvtPaymentList.Rows
                        If row.Item(1) = Me.cmbOtherCost.Text Then
                            row.Item(2) += addAmount
                            addAmount = 0
                        End If
                    Next

                    If addAmount <> 0 Then
                        row = Me.pvtPaymentList.NewRow()
                        row.Item(0) = True
                        row.Item(1) = Me.cmbOtherCost.Text
                        row.Item(2) = addAmount
                        Me.pvtPaymentList.Rows.Add(row)
                    End If

                    Dim sum As Double = 0.0
                    For Each row In Me.pvtPaymentList.Rows
                        If row.Item(0) Then
                            sum += row.Item(2)
                        End If
                    Next
                    Me.txtTotalAmountPrepayment.Text = Format(sum, "Tk'.' #,##0.00")

                    Me.txtCostAmount.Text = ""
                    Me.cmbOtherCost.SelectedIndex = -1
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, Me.Text)
        End Try
    End Sub

    Private Sub txtCostAmount_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtCostAmount.KeyPress
        If e.KeyChar <> Chr(Keys.Back) Then
            If DataValidation.DecimalOnly(txtCostAmount.Text & e.KeyChar, 2) = False Then
                e.KeyChar = Chr(Keys.None)
                Exit Sub
            ElseIf e.KeyChar = Chr(Keys.Space) Then
                e.KeyChar = Chr(Keys.None)
                Exit Sub
            End If
        End If
        If e.KeyChar = Chr(Keys.Enter) Then Me.btnAddCost_Click(sender, New System.EventArgs)
    End Sub

    Private Sub btnPost_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPost.Click
        Me.pnlSelectBank.Visible = True

        Dim list As DataTable = DataReadWrite.DepositBank()
        For Each row As DataRow In list.Rows
            Me.cmbBank.Items.Add(row.Item(0))
        Next
        Me.cmbBank.SelectedIndex = -1
        Me.cmbPaymentMode.SelectedIndex = -1

        Me.btnPost.Enabled = False
        Me.btnClose.Enabled = False
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Me.btnPost.Enabled = True
        Me.btnClose.Enabled = True
        Me.pnlSelectBank.Visible = False
    End Sub

    Private Sub btnOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOk.Click
        If cmbBank.Text = "" Then
            MsgBox("Please select a bank from the list", MsgBoxStyle.Information, Me.Text)
            cmbBank.Focus()
        ElseIf cmbPaymentMode.Text = "" Then
            MsgBox("Please select payment mode.", MsgBoxStyle.Information, Me.Text)
            cmbPaymentMode.Focus()
        Else
            Dim list As DataTable = New DataTable()

            Dim newcolumn As DataColumn = New DataColumn("GL Name")
            newcolumn.DataType = System.Type.GetType("System.String")
            newcolumn.Unique = True
            newcolumn.ReadOnly = True
            newcolumn.AutoIncrement = False
            list.Columns.Add(newcolumn)

            newcolumn = New DataColumn("Amount")
            newcolumn.DataType = System.Type.GetType("System.Double")
            newcolumn.Unique = False
            newcolumn.ReadOnly = False
            newcolumn.AutoIncrement = False
            list.Columns.Add(newcolumn)

            Dim view As DataView = New DataView(Me.pvtPaymentList)
            view.RowFilter = "Check = 1"

            For i As Integer = 0 To view.Count - 1
                Dim row As DataRow = list.NewRow()
                row.Item(0) = view.Item(i).Item(1)
                row.Item(1) = view.Item(i).Item(2)
                list.Rows.Add(row)
            Next
            Dim paymentMode As String = "", depositBank As String = ""

            If cmbPaymentMode.Text = "Cheque" Then
                paymentMode = "CHQ"
            ElseIf cmbPaymentMode.Text = "Cash" Then
                paymentMode = "CSH"
            End If

            Dim tokenId As String = txtTokenId.Text.Trim
            depositBank = cmbBank.Text
            If DataReadWrite.PrePayment(Me.pvtUser, Me.pvtLoan, paymentMode, tokenId, list, depositBank) Then
                MsgBox("Your transaction has been processed successfully.", MsgBoxStyle.Information, Me.Text)
            Else
                MsgBox("Your transaction has not been processed. Please check all input data.", MsgBoxStyle.Information, Me.Text)
            End If
            pnlSelectBank.Visible = False
            btnClose.Enabled = True
            btnPost.Enabled = True
        End If
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        If txtPrepaymentAmount.Text.Trim <> "" Then
            Dim paymentList As DataTable = New DataTable

            Dim column As DataColumn = New DataColumn("LedgerName")
            column.DataType = System.Type.GetType("System.String")
            paymentList.Columns.Add(column)

            column = New DataColumn("Amount")
            column.DataType = System.Type.GetType("System.Double")
            paymentList.Columns.Add(column)

            For Each row As DataGridViewRow In Me.dgvPrepayment.Rows
                If row.Cells(0).Value Then
                    Dim newrow As DataRow = paymentList.NewRow()
                    newrow.Item(0) = row.Cells(1).Value
                    newrow.Item(1) = CDbl(row.Cells(2).Value.ToString.Replace("Tk.", ""))
                    paymentList.Rows.Add(newrow)
                End If
            Next

            Dim report As reportPrepayment = New reportPrepayment

            If Me.pvtLoan.Valid Then
                CType(report.ReportDefinition.ReportObjects("txtLoanNo"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = Me.pvtLoan.ID
                CType(report.ReportDefinition.ReportObjects("txtCustomerID"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = Me.pvtLoan.ClientID
                CType(report.ReportDefinition.ReportObjects("txtCustomerName"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = Me.pvtLoan.Client.Name.FullName
                CType(report.ReportDefinition.ReportObjects("txtAddress"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = Me.pvtLoan.Client.Address.SingleLineAddress
                CType(report.ReportDefinition.ReportObjects("txtUserName"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = Me.pvtUser.UserName

                Dim title As String = ""
                If rbtLoanClose.Checked Then
                    title = "Prepayment (Full)"
                Else
                    title = "Prepayment (Partial)"
                End If
                CType(report.ReportDefinition.ReportObjects("txtTitle"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = title
            End If

            Dim reportViewer As frmReportViewer = New frmReportViewer
            PrjDataBase.SetReportDataSource(report, "tbl_ComInfo")
            report.SetDataSource(paymentList)

            reportViewer.rvrReport.ReportSource = report
            reportViewer.MdiParent = frmHome
            reportViewer.Dock = DockStyle.Fill
            reportViewer.Show()
        End If
    End Sub
End Class