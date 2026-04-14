Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared


Public Class frmScheduleLease
    Private varUser As User
    Private varLoan As Loan
    Private listOfSchedule As List(Of Schedule)

    Public Sub New()
        InitializeComponent()
        varUser = New User
        varLoan = New Loan
        listOfSchedule = New List(Of Schedule)
    End Sub

    Public Property User() As User
        Get
            Return Me.varUser
        End Get
        Set(ByVal user As User)
            Me.varUser = user
        End Set
    End Property

    Private Sub frmSchedule_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'Load product list in combo
        cmbProduct.Items.Clear()
        Dim dtTable As DataTable = Domain.getProductListLoan
        For i As Integer = 0 To dtTable.Rows.Count - 1
            cmbProduct.Items.Add(dtTable.Rows(i).Item(0))
        Next

        Me.Width = 660
        If Not Me.varUser.IsPermitted("Create Schedule") Then
            btnSave.Visible = False
        End If

        txtLoanAmount.Enabled = False
        txtLoanTerm.Enabled = False
        txtInterestRate.Enabled = False
        txtInterestRest.Enabled = False
        txtInstallmentSize.Enabled = False
        gpbCalculationOption.Enabled = False
        btnSchedule.Enabled = False

        btnSave.Enabled = False
        cmdPrint.Enabled = False
        grpPrintOption.Enabled = False
        Me.LockFormComponent(True)
        Me.pnlPrint.Visible = False
    End Sub

    Private Sub LockFormComponent(ByVal lock As Boolean)
        txtPaymentInterval.Enabled = Not lock
        cmbProduct.Enabled = Not lock
        ckbTenthCeiling.Enabled = Not lock
        txtInGracePrd.Enabled = Not lock
        txtGraceRest.Enabled = Not lock
        gpbScheduleMethod.Enabled = Not lock
        dtpStartDate.Enabled = Not lock
        gpbPaymentMode.Enabled = Not lock
        rbtPlainSchedule.Enabled = Not lock
        rbtZeroInterest.Enabled = Not lock
        rbtTermEndDownpay.Enabled = Not lock
        btnSchedule.Enabled = Not lock
    End Sub

    Private Sub FindResult()
        If rbtPlainSchedule.Checked Then
            Try
                Dim loanAmount As Double = -1
                Dim loanTerm As Integer = -1
                Dim rate As Decimal = -1
                Dim rest As Decimal = -1
                Dim pInterval As Integer = -1
                Dim iSize As Double = -1
                Dim grPeriod As Integer = -1
                Dim grRest As Integer = -1

                If txtLoanAmount.Text <> "" AndAlso IsNumeric(txtLoanAmount.Text) Then
                    loanAmount = CDbl(txtLoanAmount.Text)
                End If

                If txtLoanTerm.Text <> "" AndAlso IsNumeric(txtLoanTerm.Text) Then
                    loanTerm = CInt(txtLoanTerm.Text)
                End If

                If txtInterestRate.Text <> "" AndAlso IsNumeric(txtInterestRate.Text) Then
                    rate = CDec(txtInterestRate.Text)
                End If

                If txtInterestRest.Text <> "" AndAlso IsNumeric(txtInterestRest.Text) Then
                    rest = CInt(txtInterestRest.Text)
                End If

                If txtPaymentInterval.Text <> "" AndAlso IsNumeric(txtPaymentInterval.Text) Then
                    pInterval = CInt(txtPaymentInterval.Text)
                End If

                If txtInstallmentSize.Text <> "" Then
                    If IsNumeric(txtInstallmentSize.Text) Then
                        iSize = CDbl(txtInstallmentSize.Text)
                    Else
                        Dim str As String = txtInstallmentSize.Text
                        str = str.Replace(" + Interest", "")
                        If IsNumeric(str) Then
                            iSize = CDbl(str)
                        End If
                    End If

                End If

                If txtInGracePrd.Text <> "" AndAlso IsNumeric(txtInGracePrd.Text) Then
                    grPeriod = CInt(txtInGracePrd.Text)
                End If

                If txtGraceRest.Text <> "" AndAlso IsNumeric(txtGraceRest.Text) Then
                    grRest = CInt(txtGraceRest.Text)
                End If

                If rbtInstallment.Checked Then
                    If loanAmount > 0 AndAlso loanTerm > 0 AndAlso rate > 0 AndAlso rest > 0 AndAlso pInterval > 0 Then
                        If rbtAnnuity.Checked AndAlso rbtEndOfMonth.Checked Then
                            txtInstallmentSize.Text = Schedule.FindInstallmentSize(loanAmount, loanTerm, rate, rest, pInterval, grPeriod, grRest, True, False, True, False).ToString
                        ElseIf rbtAnnuity.Checked AndAlso rbtBeginningOfMonth.Checked Then
                            txtInstallmentSize.Text = Schedule.FindInstallmentSize(loanAmount, loanTerm, rate, rest, pInterval, grPeriod, grRest, True, False, False, True).ToString
                        ElseIf rbtSerial.Checked AndAlso rbtEndOfMonth.Checked Then
                            txtInstallmentSize.Text = Schedule.FindInstallmentSize(loanAmount, loanTerm, rate, rest, pInterval, grPeriod, grRest, False, True, True, False).ToString
                            txtInstallmentSize.Text &= " + Interest"
                        ElseIf rbtSerial.Checked AndAlso rbtBeginningOfMonth.Checked Then
                            txtInstallmentSize.Text = Schedule.FindInstallmentSize(loanAmount, loanTerm, rate, rest, pInterval, grPeriod, grRest, False, True, False, True).ToString
                            txtInstallmentSize.Text &= " + Interest"
                        End If
                    Else : txtInstallmentSize.Text = "0"
                    End If
                ElseIf rbtLoanTerm.Checked Then
                    If loanAmount > 0 AndAlso iSize > 0 AndAlso rate > 0 AndAlso rest > 0 AndAlso pInterval > 0 Then
                        If rbtAnnuity.Checked AndAlso rbtEndOfMonth.Checked Then
                            txtLoanTerm.Text = Schedule.FindLoanTerm(loanAmount, rate, rest, pInterval, iSize, grPeriod, grRest, True, False, True, False)
                        ElseIf rbtAnnuity.Checked AndAlso rbtBeginningOfMonth.Checked Then
                            txtLoanTerm.Text = Schedule.FindLoanTerm(loanAmount, rate, rest, pInterval, iSize, grPeriod, grRest, True, False, False, True)
                        ElseIf rbtSerial.Checked AndAlso rbtEndOfMonth.Checked Then
                            txtLoanTerm.Text = Schedule.FindLoanTerm(loanAmount, rate, rest, pInterval, iSize, grPeriod, grRest, False, True, True, False)
                        ElseIf rbtSerial.Checked AndAlso rbtBeginningOfMonth.Checked Then
                            txtLoanTerm.Text = Schedule.FindLoanTerm(loanAmount, rate, rest, pInterval, iSize, grPeriod, grRest, False, True, False, True)
                        End If
                    Else : txtLoanTerm.Text = "0"
                    End If
                ElseIf rbtInterestRate.Checked Then
                    If loanAmount > 0 AndAlso iSize > 0 AndAlso loanTerm > 0 AndAlso pInterval > 0 Then
                        If rbtAnnuity.Checked AndAlso rbtEndOfMonth.Checked Then
                            txtInterestRate.Text = Schedule.FindEffectiveInterestRate(loanAmount, iSize, loanTerm, pInterval, grPeriod, False)
                        ElseIf rbtAnnuity.Checked AndAlso rbtBeginningOfMonth.Checked Then
                            txtInterestRate.Text = Schedule.FindEffectiveInterestRate(loanAmount, iSize, loanTerm, pInterval, grPeriod, True)
                        End If
                    Else : txtInterestRate.Text = "0.0"
                    End If
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try

        Else : rbtPlainSchedule.Checked = True
        End If
    End Sub

    Private Sub ResetValues()
        lblName.Text = ""
        txtLoanAmount.Text = "0"
        txtLoanTerm.Text = "0"
        txtInterestRate.Text = "0.0"
        txtInterestRest.Text = "12"
        txtPaymentInterval.Text = "0"
        txtInstallmentSize.Text = "0"
        ckbTenthCeiling.Checked = False
        cmbProduct.SelectedIndex = -1
        txtInGracePrd.Text = "0"
        txtGraceRest.Text = "1"
        dtpStartDate.Value = Today
    End Sub

    Private Sub ControlOfCalcutingOptions()
        If rbtInstallment.Checked Then
            txtInstallmentSize.Enabled = False
            txtLoanTerm.Enabled = True
            txtInterestRate.Enabled = True
            rbtSerial.Enabled = True
            'rbtBeginningOfMonth.Enabled = True
            txtInterestRest.Enabled = True
            dgvSchedule.DataSource = Nothing

        ElseIf rbtLoanTerm.Checked Then
            txtInstallmentSize.Enabled = True
            txtLoanTerm.Enabled = False
            txtInterestRate.Enabled = True
            rbtSerial.Enabled = True
            'rbtBeginningOfMonth.Enabled = True
            txtInterestRest.Enabled = True
            dgvSchedule.DataSource = Nothing

        ElseIf rbtInterestRate.Checked Then
            txtInstallmentSize.Enabled = True
            txtLoanTerm.Enabled = True
            txtInterestRate.Enabled = False
            rbtSerial.Enabled = False
            'rbtBeginningOfMonth.Enabled = False
            txtInterestRest.Text = "1"
            txtInterestRest.Enabled = False
            'rbtEndOfMonth.Checked = True
            dgvSchedule.DataSource = Nothing
        End If

    End Sub

    Private Sub txtLoanAmount_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtLoanAmount.KeyPress
        If e.KeyChar <> Chr(Keys.Back) Then
            Dim str As String = txtLoanAmount.Text
            Dim selPos As Integer = txtLoanAmount.SelectionStart
            Dim selLen As Integer = txtLoanAmount.SelectionLength

            If DataValidation.LoanAmount(str.Remove(selPos, selLen).Insert(selPos, e.KeyChar)) = False Then
                e.KeyChar = Chr(Keys.None)
            ElseIf e.KeyChar = Chr(Keys.Space) Then
                e.KeyChar = Chr(Keys.None)
            End If
        End If
    End Sub

    Private Sub txtLoanAmount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtLoanAmount.LostFocus
        If txtLoanAmount.Text = "" Then
            txtLoanAmount.Text = "0"
        End If
    End Sub

    Private Sub txtLoanAmount_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLoanAmount.TextChanged
        ckbTenthCeiling.Checked = False
        Me.FindResult()
    End Sub

    'Private Function PrincipalAfterGracePeriod(ByVal Principal As Double, ByVal monthlyInterestRate As Decimal, ByVal gracePeriod As Integer, _
    '                                           ByVal intRest As Integer) As Double
    '    Dim accumulatedInterestAmount As Double = 0.0
    '    For i As Integer = 1 To gracePeriod
    '        accumulatedInterestAmount += Principal * monthlyInterestRate
    '        If i Mod intRest = 0 Then
    '            Principal += accumulatedInterestAmount
    '            accumulatedInterestAmount = 0
    '        End If
    '    Next
    '    Return Principal + accumulatedInterestAmount
    'End Function

    Private Sub txtLoanTerm_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtLoanTerm.KeyPress
        If e.KeyChar <> Chr(Keys.Back) Then
            Dim str As String = txtLoanTerm.Text
            Dim selPos As Integer = txtLoanTerm.SelectionStart
            Dim selLen As Integer = txtLoanTerm.SelectionLength

            str = str.Remove(selPos, selLen).Insert(selPos, e.KeyChar)
            If DataValidation.LoanTerm(str) = False Then
                e.KeyChar = Chr(Keys.None)
            ElseIf e.KeyChar = Chr(Keys.Space) Then
                e.KeyChar = Chr(Keys.None)
            ElseIf CInt(str) > 360 Then
                e.KeyChar = Chr(Keys.None)
            End If
        End If
    End Sub

    Private Sub txtLoanTerm_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtLoanTerm.LostFocus
        If txtLoanTerm.Text = "" Then
            txtLoanTerm.Text = "0"
        End If
    End Sub

    Private Sub txtLoanTerm_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLoanTerm.TextChanged
        ckbTenthCeiling.Checked = False

        Me.FindResult()
    End Sub

    Private Sub txtInterestRest_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtInterestRest.KeyPress
        If e.KeyChar <> Chr(Keys.Back) Then
            Dim str As String = txtInterestRest.Text
            Dim selPos As Integer = txtInterestRest.SelectionStart
            Dim selLen As Integer = txtInterestRest.SelectionLength

            str = str.Remove(selPos, selLen).Insert(selPos, e.KeyChar)
            If DataValidation.InterestRest(str) = False Then
                e.KeyChar = Chr(Keys.None)
            ElseIf e.KeyChar = Chr(Keys.Space) Then
                e.KeyChar = Chr(Keys.None)
            End If
        End If
    End Sub

    Private Sub txtInterestRest_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtInterestRest.LostFocus
        If txtInterestRest.Text = "" OrElse CInt(txtInterestRest.Text) = 0 Then
            txtInterestRest.Text = "12"
        End If
    End Sub

    Private Sub txtInterestRest_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtInterestRest.TextChanged
        ckbTenthCeiling.Checked = False
        Me.FindResult()
    End Sub

    Private Sub txtInterestRate_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtInterestRate.KeyPress
        If e.KeyChar <> Chr(Keys.Back) Then
            Dim str As String = txtInterestRate.Text
            Dim selPos As Integer = txtInterestRate.SelectionStart
            Dim selLen As Integer = txtInterestRate.SelectionLength

            str = str.Remove(selPos, selLen).Insert(selPos, e.KeyChar)
            If DataValidation.InterestRate(str, 2) = False Then
                e.KeyChar = Chr(Keys.None)
            ElseIf e.KeyChar = Chr(Keys.Space) Then
                e.KeyChar = Chr(Keys.None)
            ElseIf str.Length > 0 Then
                str = "0" + str
                If CDec(str) > 360 Then
                    e.KeyChar = Chr(Keys.None)
                End If
            End If
        End If
    End Sub

    Private Sub txtInterestRate_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtInterestRate.LostFocus
        If txtInterestRate.Text = "" Then
            txtInterestRate.Text = "0"
        End If
    End Sub

    Private Sub txtInterestRate_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtInterestRate.TextChanged
        ckbTenthCeiling.Checked = False
        Me.FindResult()
    End Sub

    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
        Close()
    End Sub

    Private Sub txtPaymentInterval_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPaymentInterval.KeyPress
        If e.KeyChar <> Chr(Keys.Back) Then
            Dim str As String = txtPaymentInterval.Text
            Dim selPos As Integer = txtPaymentInterval.SelectionStart
            Dim selLen As Integer = txtPaymentInterval.SelectionLength

            str = str.Remove(selPos, selLen).Insert(selPos, e.KeyChar)
            If DataValidation.PaymentInterval(str) = False Then
                e.KeyChar = Chr(Keys.None)
            ElseIf e.KeyChar = Chr(Keys.Space) Then
                e.KeyChar = Chr(Keys.None)
            End If
        End If
    End Sub

    Private Sub txtPaymentInterval_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPaymentInterval.LostFocus
        If txtPaymentInterval.Text = "" Then
            txtPaymentInterval.Text = "0"
        End If
    End Sub

    Private Sub txtPaymentInterval_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPaymentInterval.TextChanged
        ckbTenthCeiling.Checked = False
        Me.FindResult()

    End Sub

    Private Sub txtInstallmentSize_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtInstallmentSize.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            Me.FindResult()
        ElseIf e.KeyChar <> Chr(Keys.Back) Then
            Dim str As String = txtInstallmentSize.Text
            Dim selPos As Integer = txtInstallmentSize.SelectionStart
            Dim selLen As Integer = txtInstallmentSize.SelectionLength

            str = str.Remove(selPos, selLen).Insert(selPos, e.KeyChar)
            If DataValidation.LoanAmount(str) = False Then
                e.KeyChar = Chr(Keys.None)
            ElseIf e.KeyChar = Chr(Keys.Space) Then
                e.KeyChar = Chr(Keys.None)
            End If
        End If
    End Sub

    Private Sub btnSchedule_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSchedule.Click

        If cmbProduct.Text = "" Then
            MsgBox("Please Select a product name from product list.", MsgBoxStyle.Information, Me.Text)
            cmbProduct.Focus()
        ElseIf CDbl(txtLoanAmount.Text) < 1.0 Then
            MsgBox("Loan amount is zero.", MsgBoxStyle.Information, Me.Text)
        ElseIf CInt(txtLoanTerm.Text) < 1.0 Then
            MsgBox("Please enter loan term.", MsgBoxStyle.Information, Me.Text)
            txtLoanTerm.Focus()
        ElseIf CInt(txtInterestRest.Text) < 1.0 Then
            MsgBox("Please enter interest rest.", MsgBoxStyle.Information, Me.Text)
            txtInterestRest.Focus()
        ElseIf CInt(txtPaymentInterval.Text) < 1.0 Then
            MsgBox("Please enter payment interval.", MsgBoxStyle.Information, Me.Text)
            txtPaymentInterval.Focus()
        Else
            Dim productCategory As String = Domain.getProductCategory(cmbProduct.Text.Trim)
            Dim loanAmount As Double = CDbl(txtLoanAmount.Text)
            Dim loanTerm As Integer = CDbl(txtLoanTerm.Text)
            Dim interestRate As Single = CSng(txtInterestRate.Text)
            Dim interestRest As Integer = CInt(txtInterestRest.Text)
            Dim paymentInterval As Integer = CInt(txtPaymentInterval.Text)
            Dim installmentSize As Double = CDbl(txtInstallmentSize.Text)
            Dim gracePeriod As Integer = CInt(txtInGracePrd.Text)
            Dim graceRest As Integer = CInt(txtGraceRest.Text)
            Dim startDate As DateTime = dtpStartDate.Value.Date
            Dim bom As Boolean = rbtBeginningOfMonth.Checked
            Dim purpose As Integer = 1 'Domain.SchedulePurposeCode("EMI")

            If installmentSize <= 0 Then
                If rbtPlainSchedule.Checked Then
                    If CDbl(txtInterestRate.Text) < 1.0 Then
                        MsgBox("Please enter interest rate.", MsgBoxStyle.Critical, "Insufficient Data!")
                        txtInterestRate.Focus()
                        Exit Sub
                    End If

                    If loanAmount > 0 AndAlso loanTerm > 0 AndAlso interestRate > 0 AndAlso interestRest > 0 AndAlso paymentInterval > 0 Then
                        If rbtAnnuity.Checked AndAlso rbtEndOfMonth.Checked Then
                            installmentSize = Schedule.FindInstallmentSize(loanAmount, loanTerm, interestRate, interestRest, paymentInterval, gracePeriod, graceRest, True, False, True, False).ToString
                            txtInstallmentSize.Text = installmentSize.ToString
                        ElseIf rbtAnnuity.Checked AndAlso rbtBeginningOfMonth.Checked Then
                            installmentSize = Schedule.FindInstallmentSize(loanAmount, loanTerm, interestRate, interestRest, paymentInterval, gracePeriod, graceRest, True, False, False, True)
                            txtInstallmentSize.Text = installmentSize.ToString
                        ElseIf rbtSerial.Checked AndAlso rbtEndOfMonth.Checked Then
                            installmentSize = Schedule.FindInstallmentSize(loanAmount, loanTerm, interestRate, interestRest, paymentInterval, gracePeriod, graceRest, False, True, True, False)
                            txtInstallmentSize.Text = installmentSize.ToString & " + Interest"
                        ElseIf rbtSerial.Checked AndAlso rbtBeginningOfMonth.Checked Then
                            installmentSize = Schedule.FindInstallmentSize(loanAmount, loanTerm, interestRate, interestRest, paymentInterval, gracePeriod, graceRest, False, True, False, True)
                            txtInstallmentSize.Text = installmentSize.ToString & " + Interest"
                        End If
                    Else : txtInstallmentSize.Text = "0"
                    End If
                ElseIf rbtZeroInterest.Checked Then
                    installmentSize = loanAmount / loanTerm
                    txtInstallmentSize.Text = installmentSize.ToString
                ElseIf rbtTermEndDownpay.Checked Then
                    installmentSize = loanAmount * (interestRate / 1200) * paymentInterval
                    txtInstallmentSize.Text = installmentSize.ToString
                End If
            End If

            If rbtZeroInterest.Checked Then interestRate = 0

            Dim startSerial As Integer = 0
            
            If rbtAnnuity.Checked = True Then
                Me.listOfSchedule = Schedule.GenerateScheduleForAnnuty(startSerial, productCategory, loanAmount, installmentSize, loanTerm, _
                                                                            interestRate, interestRest, paymentInterval, gracePeriod, _
                                                                            graceRest, startDate, bom, Me.varLoan, purpose)
            Else
                Dim strISize As String = installmentSize.ToString
                Dim fixedPrincipalPart As Double = CDbl(strISize.Substring(0, strISize.IndexOf("+")).Trim)

                Me.listOfSchedule = Schedule.GenerateScheduleForSerial(startSerial, loanAmount, fixedPrincipalPart, loanTerm, _
                                                                            interestRate, paymentInterval, gracePeriod, graceRest, _
                                                                            startDate, bom, Me.varLoan, purpose)
            End If
            Me.dgvSchedule.DataSource = Me.listOfSchedule
            Me.FormatDatagridView()
            btnSave.Enabled = True
        End If

    End Sub

    ''' <summary>
    ''' 
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FormatDatagridView()
        Me.dgvSchedule.Columns(0).Visible = False
        Me.dgvSchedule.Columns(1).HeaderText = "No"
        Me.dgvSchedule.Columns(1).Width = 45

        Me.dgvSchedule.Columns(2).HeaderText = "Type"
        Me.dgvSchedule.Columns(2).Width = 70
        Me.dgvSchedule.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        Me.dgvSchedule.Columns(2).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

        Me.dgvSchedule.Columns(3).HeaderText = "Due Date"
        Me.dgvSchedule.Columns(3).Width = 75
        Me.dgvSchedule.Columns(3).DefaultCellStyle.Format = "dd-MMM-yyyy"

        Me.dgvSchedule.Columns(4).HeaderText = "Interest"
        Me.dgvSchedule.Columns(4).Width = 90
        Me.dgvSchedule.Columns(4).DefaultCellStyle.Format = "#,##0.00"
        Me.dgvSchedule.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.dgvSchedule.Columns(4).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight

        Me.dgvSchedule.Columns(5).HeaderText = "Principal"
        Me.dgvSchedule.Columns(5).Width = 90
        Me.dgvSchedule.Columns(5).DefaultCellStyle.Format = "#,##0.00"
        Me.dgvSchedule.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.dgvSchedule.Columns(5).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight

        Me.dgvSchedule.Columns(6).HeaderText = "EMI Amount"
        Me.dgvSchedule.Columns(6).Width = 90
        Me.dgvSchedule.Columns(6).DefaultCellStyle.Format = "#,##0.00"
        Me.dgvSchedule.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.dgvSchedule.Columns(6).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight

        Me.dgvSchedule.Columns(7).HeaderText = "Outstanding"
        Me.dgvSchedule.Columns(7).Width = 93
        Me.dgvSchedule.Columns(7).DefaultCellStyle.Format = "#,##0.00"
        Me.dgvSchedule.Columns(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.dgvSchedule.Columns(7).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight

        Me.dgvSchedule.Columns(8).Visible = False

        For Each row As DataGridViewRow In Me.dgvSchedule.Rows
            If row.Cells(2).Value = "Prepayment" Then
                row.DefaultCellStyle.BackColor = Color.LightGreen
            ElseIf row.Cells(2).Value = "Adjustment" Then
                row.DefaultCellStyle.BackColor = Color.LightSalmon
            Else
                If row.Cells(8).Value <> "Not Due" Then
                    row.DefaultCellStyle.BackColor = Color.LightBlue
                End If
            End If
        Next

    End Sub

    Private Sub txtInGracePrd_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtInGracePrd.KeyPress
        If e.KeyChar <> Chr(Keys.Back) Then
            Dim str As String = txtInGracePrd.Text
            Dim selPos As Integer = txtInGracePrd.SelectionStart
            Dim selLen As Integer = txtInGracePrd.SelectionLength

            str = str.Remove(selPos, selLen).Insert(selPos, e.KeyChar)
            If DataValidation.GracePeriod(str) = False Then
                e.KeyChar = Chr(Keys.None)
            ElseIf e.KeyChar = Chr(Keys.Space) Then
                e.KeyChar = Chr(Keys.None)
            End If
        End If
    End Sub

    Private Sub txtInGracePrd_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtInGracePrd.LostFocus
        If txtInGracePrd.Text = "" Then
            txtInGracePrd.Text = "0"
        End If
    End Sub

    Private Sub txtInGracePrd_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtInGracePrd.TextChanged
        ckbTenthCeiling.Checked = False
        Me.FindResult()
        dgvSchedule.DataSource = Nothing
    End Sub

    Private Sub txtGraceRest_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtGraceRest.KeyPress
        If e.KeyChar <> Chr(Keys.Back) Then
            Dim str As String = txtGraceRest.Text
            Dim selPos As Integer = txtGraceRest.SelectionStart
            Dim selLen As Integer = txtGraceRest.SelectionLength

            str = str.Remove(selPos, selLen).Insert(selPos, e.KeyChar)
            If DataValidation.InterestRest(str) = False Then
                e.KeyChar = Chr(Keys.None)
            ElseIf e.KeyChar = Chr(Keys.Space) Then
                e.KeyChar = Chr(Keys.None)
            End If
        End If
    End Sub

    Private Sub txtGraceRest_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGraceRest.LostFocus
        If txtGraceRest.Text = "" OrElse CInt(txtGraceRest.Text) = 0 Then
            txtGraceRest.Text = "1"
        End If
    End Sub

    Private Sub txtGraceRest_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtGraceRest.TextChanged
        ckbTenthCeiling.Checked = False
        Me.FindResult()
        dgvSchedule.DataSource = Nothing
    End Sub

    Private Sub rbtBeginningOfMonth_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtBeginningOfMonth.CheckedChanged
        Me.FindResult()
        txtInterestRest.Text = "1"
        dgvSchedule.DataSource = Nothing
    End Sub

    Private Sub rbtAnnuity_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtAnnuity.CheckedChanged
        Me.FindResult()
    End Sub


    Private Sub rbtInterestRate_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtInterestRate.CheckedChanged
        ControlOfCalcutingOptions()
        Me.FindResult()
    End Sub

    Private Sub rbtInstallment_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtInstallment.CheckedChanged
        ControlOfCalcutingOptions()
        Me.FindResult()
    End Sub

    Private Sub rbtLoanTerm_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtLoanTerm.CheckedChanged
        ControlOfCalcutingOptions()
        Me.FindResult()
    End Sub

    Private Sub rbtEndOfMonth_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtEndOfMonth.CheckedChanged
        Me.FindResult()
        If Me.varLoan IsNot Nothing Then
            txtInterestRest.Text = Me.varLoan.InterestRest
        End If
        dgvSchedule.DataSource = Nothing
    End Sub

    Private Sub ckbRound_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ckbTenthCeiling.CheckedChanged

        If ckbTenthCeiling.Checked Then
            'txtRoundDigit.Visible = True
            'ckbRound.Visible = True
            TenthCeiling(CDec(txtInstallmentSize.Text))
        Else
            'txtRoundDigit.Visible = False
            'ckbRound.Visible = False
            'txtRoundDigit.Clear()
            Dim payInterval As String = txtPaymentInterval.Text
            txtPaymentInterval.Text = ""
            txtPaymentInterval.Text = payInterval
        End If
    End Sub

    Private Sub TenthCeiling(ByVal amount As Decimal)
        txtInstallmentSize.Text = Decimal.Ceiling(amount / 10) * 10
    End Sub

    Private Sub cmdPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPrint.Click
        If Me.dgvSchedule.RowCount > 0 Then
            Me.pnlPrint.Visible = True
        End If
    End Sub

    Public Sub txtLoanNo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtLoanNo.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            Me.listOfSchedule.Clear()
            Me.varLoan = New Loan(Me.txtLoanNo.Text.Trim)

            If Me.varLoan.Valid Then
                Me.ShowLoanInfo()
                DataReadWrite.Assemble(Me.listOfSchedule, Me.varLoan)
                If Me.listOfSchedule.Count > 0 Then
                    Me.dgvSchedule.DataSource = Me.listOfSchedule
                    Me.FormatDatagridView()
                    Me.LockFormComponent(True)
                Else
                    Me.LockFormComponent(False)
                End If

            End If
            Else
                If e.KeyChar <> Chr(Keys.Back) Then
                    Dim str As String = txtLoanNo.Text
                    Dim selPos As Integer = txtLoanNo.SelectionStart
                    Dim selLen As Integer = txtLoanNo.SelectionLength

                    str = str.Remove(selPos, selLen).Insert(selPos, e.KeyChar)

                    If DataValidation.LoanNumber(str) = False Then
                        e.KeyChar = Chr(Keys.None)
                    ElseIf e.KeyChar = Chr(Keys.Space) Then
                        e.KeyChar = Chr(Keys.None)
                    End If
                End If
            End If
    End Sub
    Private Sub ShowLoanInfo()
        If Me.varLoan.DisburseAmount > 0 Then
            txtLoanAmount.Text = Me.varLoan.DisburseAmount
        Else : txtLoanAmount.Text = "0"
        End If

        If Me.varLoan.LoanTerm > 0 Then
            txtLoanTerm.Text = Me.varLoan.LoanTerm
        Else : txtLoanTerm.Text = "0"
        End If

        If Me.varLoan.InterestRate > 0 Then
            txtInterestRate.Text = Me.varLoan.InterestRate
        Else : txtInterestRate.Text = "0.0"
        End If

        If Me.varLoan.InterestRest > 0 Then
            txtInterestRest.Text = Me.varLoan.InterestRest
        Else : txtInterestRest.Text = "0"
        End If

        If Me.varLoan.PaymentInterval > 0 Then
            txtPaymentInterval.Text = Me.varLoan.PaymentInterval.ToString
        Else : txtPaymentInterval.Text = "0"
        End If

        If Me.varLoan.InstallmentSize > 0 Then
            txtInstallmentSize.Text = Me.varLoan.InstallmentSize.ToString
        Else : txtInstallmentSize.Text = "0"
        End If

        If Not Me.varLoan.EMIStartDate = New DateTime Then
            dtpStartDate.CustomFormat = Format("dd-MMM-yyyy")
            dtpStartDate.Value = Me.varLoan.EMIStartDate.Date
        Else
            dtpStartDate.CustomFormat = Format("'Not Set'")
        End If

        cmbProduct.Text = Me.varLoan.ProductGroupName

        'txtPaymentInterval.Text = "0"

        lblName.Text = Me.varLoan.Client.Name.FullName
    End Sub

    Private Sub txtInstallmentSize_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtInstallmentSize.LostFocus
        If txtInstallmentSize.Text = "" Then
            txtInstallmentSize.Text = "0"
        End If
    End Sub
    Private Sub rbtSerial_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtSerial.CheckedChanged
        Me.FindResult()
        dgvSchedule.DataSource = Nothing
    End Sub

    Private Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If Me.varLoan.Valid Then
            If Me.listOfSchedule.Count = 0 Then
                MsgBox("There is no schedule to save!", MsgBoxStyle.Information, Me.Text)
            Else
                If DataReadWrite.Merge(Me.listOfSchedule, Me.varLoan) > 0 Then
                    Dim userlog As UserLog = New UserLog(Me.varUser, Me.varUser.GetTask("Create Schedule"), "Schedule of loan number '" & Me.varLoan.ID & "' has been changed.")
                    userlog.Add()
                    MsgBox("Schedule has been saved successfully.", MsgBoxStyle.Information, Me.Text)
                    DataReadWrite.SaveAdditionalScheduleInfo(Me.varLoan.ID, CDbl(txtInstallmentSize.Text), dtpStartDate.Value.Date, 2, CInt(txtPaymentInterval.Text), _
                                                                   CInt(txtInterestRest.Text))
                    Me.txtLoanNo_KeyPress(sender, New KeyPressEventArgs(Chr(Keys.Enter)))
                End If

            End If
        Else
            MsgBox("Please enter loan no.", MsgBoxStyle.Information, Me.Text)
            Me.txtLoanNo.Focus()
        End If
    End Sub

    Private Sub txtLoanNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLoanNo.TextChanged
        Me.varLoan = New Loan()
        Me.listOfSchedule.Clear()
        ResetValues()
        LockFormComponent(True)
    End Sub

    Private Sub dgvSchedule_DataSourceChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgvSchedule.DataSourceChanged
        If dgvSchedule.RowCount > 0 Then
            cmdPrint.Enabled = True
            grpPrintOption.Enabled = True
        Else
            cmdPrint.Enabled = False
            grpPrintOption.Enabled = False
        End If

        If dgvSchedule.DataSource Is Nothing Then
            btnSave.Enabled = False
        End If
    End Sub

    Private Sub dtpStartDate_MouseEnter(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpStartDate.MouseEnter
        If dtpStartDate.Enabled Then
            dtpStartDate.CustomFormat = Format("dd-MMM-yyyy")
        End If
    End Sub

    Private Sub dtpStartDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpStartDate.ValueChanged
        If Me.Text = "Schedule" Then

            dgvSchedule.DataSource = Nothing
            'ElseIf Me.Text = "Reschedule" Then
        End If
    End Sub

    Private Sub dgvSchedule_RowEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvSchedule.RowEnter
        'If Me.Text = "Reschedule" Then
        '    MsgBox("OL")
        'End If

    End Sub

    Private Function SortList(ByRef list As List(Of String)) As List(Of String)
        Dim repeat As Boolean = True
        Dim i As Integer = 0
        Dim tmp As String = ""

        If IsNumeric(list(0)) Then
            While repeat
                repeat = False
                i = 0
                While i < list.Count - 1
                    If CLng(list(i)) > CLng(list(i + 1)) Then
                        tmp = list(i)
                        list(i) = list(i + 1)
                        list(i + 1) = tmp
                        repeat = True
                    End If
                    i += 1
                End While
            End While
        Else
            While repeat
                repeat = False
                i = 0
                While i < list.Count - 1
                    If list(i) > list(i + 1) Then
                        tmp = list(i)
                        list(i) = list(i + 1)
                        list(i + 1) = list(i)
                        repeat = True
                    End If
                End While
            End While
        End If

        Return list
    End Function



    Private Sub rbtPlainSchedule_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtPlainSchedule.CheckedChanged
        If rbtPlainSchedule.Checked Then
            FindResult()
            dtpStartDate.CustomFormat = Format("dd-MMM-yyyy")
        End If
    End Sub

    Private Sub rbtZeroInterest_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtZeroInterest.CheckedChanged
        If rbtZeroInterest.Checked Then
            Dim loanAmount As Double = CDbl(txtLoanAmount.Text)
            Dim loanTerm As Integer = CInt(txtLoanTerm.Text)
            Dim installmentSize As Double = 0.0

            If loanAmount <= 0 Then
                MsgBox("Insufficient Data!")
            ElseIf loanTerm <= 0 Then
                MsgBox("Insufficient Data!")
            Else
                installmentSize = Decimal.Round(loanAmount / loanTerm)
                txtInstallmentSize.Text = installmentSize.ToString
                dtpStartDate.CustomFormat = Format("dd-MMM-yyyy")
            End If
        End If
    End Sub

    Private Sub rbtTermEndDownpay_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtTermEndDownpay.CheckedChanged
        If rbtTermEndDownpay.Checked Then
            Dim loanAmount As Double = CDbl(txtLoanAmount.Text)
            Dim interestRate As Single = CSng(txtInterestRate.Text)
            Dim paymentInterval As Integer = CInt(txtPaymentInterval.Text)
            Dim installmentSize As Double = 0.0

            If loanAmount <= 0 Then
                MsgBox("Insufficient data!")
            ElseIf interestRate <= 0 Then
                MsgBox("Insufficient data!")
            ElseIf paymentInterval <= 0 Then
                MsgBox("Insufficient data!")
            Else
                installmentSize = Decimal.Round(loanAmount * (interestRate / 1200) * paymentInterval)
                txtInstallmentSize.Text = installmentSize.ToString
                dtpStartDate.CustomFormat = Format("dd-MMM-yyyy")
            End If
        End If
    End Sub

    Private Sub RadioButton2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtSelectedSchedule.CheckedChanged
        txtFrom.Enabled = True
        txtTo.Enabled = True
        txtFrom.Focus()
    End Sub


    Private Sub RadioButton1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtFullSchedule.CheckedChanged
        txtFrom.Text = ""
        txtTo.Text = ""
        txtFrom.Enabled = False
        txtTo.Enabled = False
    End Sub

    Private Sub btnOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOk.Click
        Dim report As reportSchedule = New reportSchedule
        Dim rptViewer As frmReportViewer = New frmReportViewer
        Dim scheduleAmount As Double = -1.0

        Dim scheduleData As DataTable = New DataTable

        Dim dtCol As DataColumn = New DataColumn("SLNo")
        dtCol.DataType = System.Type.GetType("System.Int32")
        dtCol.Unique = False
        dtCol.AutoIncrement = False
        dtCol.ReadOnly = True
        scheduleData.Columns.Add(dtCol)

        dtCol = New DataColumn("Due_Date")
        dtCol.DataType = System.Type.GetType("System.DateTime")
        dtCol.Unique = True
        dtCol.AutoIncrement = False
        dtCol.ReadOnly = True
        scheduleData.Columns.Add(dtCol)

        dtCol = New DataColumn("Principal")
        dtCol.DataType = System.Type.GetType("System.Double")
        dtCol.Unique = False
        dtCol.AutoIncrement = False
        dtCol.ReadOnly = True
        scheduleData.Columns.Add(dtCol)


        dtCol = New DataColumn("Interest")
        dtCol.DataType = System.Type.GetType("System.Double")
        dtCol.Unique = False
        dtCol.AutoIncrement = False
        dtCol.ReadOnly = True
        scheduleData.Columns.Add(dtCol)

        dtCol = New DataColumn("Installment")
        dtCol.DataType = System.Type.GetType("System.Double")
        dtCol.Unique = False
        dtCol.AutoIncrement = False
        dtCol.ReadOnly = True
        scheduleData.Columns.Add(dtCol)

        dtCol = New DataColumn("Outstanding")
        dtCol.DataType = System.Type.GetType("System.Double")
        dtCol.Unique = False
        dtCol.AutoIncrement = False
        dtCol.ReadOnly = True
        scheduleData.Columns.Add(dtCol)

        Dim lowestScheduleNo As Integer = 32500
        If Me.txtFrom.Text <> "" Then
            lowestScheduleNo = CInt(Me.txtFrom.Text)
        Else
            For Each schedule As Schedule In Me.listOfSchedule
                If schedule.InstallmentNumber <> 0 Then
                    If schedule.InstallmentNumber < lowestScheduleNo Then
                        lowestScheduleNo = schedule.InstallmentNumber
                    End If
                End If
            Next
        End If

        For Each schedule As Schedule In Me.listOfSchedule
            If schedule.InstallmentNumber <> 0 Then
                Dim dtRow As DataRow = scheduleData.NewRow
                dtRow.Item("SLNo") = schedule.InstallmentNumber
                dtRow.Item("Due_Date") = schedule.PaymentDueDate
                dtRow.Item("Principal") = schedule.PrincipalPart
                dtRow.Item("Interest") = schedule.InterestPart
                dtRow.Item("Installment") = schedule.InstallmentSize
                dtRow.Item("Outstanding") = schedule.Outstanding
                scheduleData.Rows.Add(dtRow)
                If schedule.InstallmentNumber = lowestScheduleNo Then
                    scheduleAmount = schedule.Outstanding + schedule.PrincipalPart
                End If
            End If
        Next

        If rbtSelectedSchedule.Checked = True Then
            If txtFrom.Text = "" Then
                MsgBox("Enter start installment number", MsgBoxStyle.Information, "Info")
                txtFrom.Focus()
            ElseIf txtTo.Text = "" Then
                MsgBox("Enter end installment number", MsgBoxStyle.Information, "Info")
                txtTo.Focus()
            ElseIf CInt(txtFrom.Text) > CInt(txtTo.Text) Then
                MsgBox("Wrong installment number", MsgBoxStyle.Critical, "Error!")
                txtFrom.Focus()
            Else
                report.SetDataSource(scheduleData)
                PrjDataBase.SetReportDataSource(report, "tbl_ComInfo")

                rptViewer.rvrReport.ReportSource = report
                rptViewer.rvrReport.SelectionFormula = "{IntegratedSystem_tblSchedule.SLNo}>= " & txtFrom.Text & " and " _
                                                     & "{IntegratedSystem_tblSchedule.SLNo}<= " & txtTo.Text & " "
                CType(report.ReportDefinition.ReportObjects("lblCustomerID"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = Me.varLoan.ClientID
                CType(report.ReportDefinition.ReportObjects("lblCustomerName"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = lblName.Text
                CType(report.ReportDefinition.ReportObjects("lblLoanNo"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = txtLoanNo.Text

                CType(report.ReportDefinition.ReportObjects("lblAmount"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = Format(scheduleAmount, "Tk'.' #,##0.00")
                CType(report.ReportDefinition.ReportObjects("lblRate"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = txtInterestRate.Text
                CType(report.ReportDefinition.ReportObjects("lblTerm"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = txtLoanTerm.Text
                CType(report.ReportDefinition.ReportObjects("lblEMIStartDate"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = Format(Me.varLoan.EMIStartDate, "dd-MMM-yyyy")

                rptViewer.MdiParent = frmHome
                rptViewer.Dock = DockStyle.Fill
                rptViewer.Show()

            End If

        Else
            report.SetDataSource(scheduleData)
            PrjDataBase.SetReportDataSource(report, "tbl_ComInfo")
            rptViewer.rvrReport.ReportSource = report
            CType(report.ReportDefinition.ReportObjects("lblCustomerID"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = Me.varLoan.ClientID
            CType(report.ReportDefinition.ReportObjects("lblCustomerName"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = lblName.Text
            CType(report.ReportDefinition.ReportObjects("lblLoanNo"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = txtLoanNo.Text

            CType(report.ReportDefinition.ReportObjects("lblAmount"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = Format(scheduleAmount, "Tk'.' #,##0.00")
            CType(report.ReportDefinition.ReportObjects("lblRate"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = txtInterestRate.Text
            CType(report.ReportDefinition.ReportObjects("lblTerm"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = txtLoanTerm.Text
            CType(report.ReportDefinition.ReportObjects("lblEMIStartDate"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = Format(Me.varLoan.EMIStartDate, "dd-MMM-yyyy")

            rptViewer.MdiParent = frmHome
            rptViewer.Dock = DockStyle.Fill
            rptViewer.Show()

            rbtFullSchedule.Checked = True
            Me.pnlPrint.Visible = False

        End If
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        rbtFullSchedule.Checked = True
        Me.pnlPrint.Visible = False
    End Sub
End Class