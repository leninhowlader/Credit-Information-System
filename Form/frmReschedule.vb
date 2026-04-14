Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared


Public Class frmReSchedule
    Private pvtUser As User
    Private varLoan As Loan
    Private listOfSchedule As List(Of Schedule)

    Private OutstandingList As DataTable
    Private RemainingTermList As DataTable
    Private varReconciliation As DataTable
    Private varAdjustment As ScheduleAdjustment

    Private varCalculatedOutstanding As Double
    Private varLastduedate As DateTime

    Public Sub New()
        InitializeComponent()
        Me.varCalculatedOutstanding = 0.0
        Me.varLastduedate = New DateTime()

        Me.varAdjustment = New ScheduleAdjustment
        Me.listOfSchedule = New List(Of Schedule)

        Me.OutstandingList = New DataTable()
        Dim newCol As DataColumn = New DataColumn("LoanNo")
        newCol.DataType = System.Type.GetType("System.String")
        newCol.Unique = False
        newCol.ReadOnly = False
        newCol.AutoIncrement = False
        Me.OutstandingList.Columns.Add(newCol)

        newCol = New DataColumn("Outstanding")
        newCol.DataType = System.Type.GetType("System.Double")
        newCol.Unique = False
        newCol.ReadOnly = False
        newCol.AutoIncrement = False
        Me.OutstandingList.Columns.Add(newCol)

        Me.RemainingTermList = New DataTable()
        newCol = New DataColumn("LoanNo")
        newCol.DataType = System.Type.GetType("System.String")
        newCol.Unique = False
        newCol.ReadOnly = False
        newCol.AutoIncrement = False
        Me.RemainingTermList.Columns.Add(newCol)

        newCol = New DataColumn("LoanTerm")
        newCol.DataType = System.Type.GetType("System.Int32")
        newCol.Unique = False
        newCol.ReadOnly = False
        newCol.AutoIncrement = False
        Me.RemainingTermList.Columns.Add(newCol)

        Me.pvtUser = New User

        Me.varReconciliation = New DataTable()
        newCol = New DataColumn("LoanNo")
        newCol.DataType = System.Type.GetType("System.String")
        Me.varReconciliation.Columns.Add(newCol)

        newCol = New DataColumn("AccountingOutstanding")
        newCol.DataType = System.Type.GetType("System.Double")
        Me.varReconciliation.Columns.Add(newCol)

        newCol = New DataColumn("OverduePrincipalOutstanding")
        newCol.DataType = System.Type.GetType("System.Double")
        Me.varReconciliation.Columns.Add(newCol)

        newCol = New DataColumn("CalculatedOutstanding")
        newCol.DataType = System.Type.GetType("System.Double")
        Me.varReconciliation.Columns.Add(newCol)

        newCol = New DataColumn("ScheduledOutstanding")
        newCol.DataType = System.Type.GetType("System.Double")
        Me.varReconciliation.Columns.Add(newCol)

        newCol = New DataColumn("OutstandingDeviation")
        newCol.DataType = System.Type.GetType("System.Double")
        Me.varReconciliation.Columns.Add(newCol)

    End Sub

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property

    Private Sub frmSchedule_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        PrintPanel.Visible = False

        cmbProduct.Items.Clear()
        Dim dtTable As DataTable = Domain.getProductListLoan
        For i As Integer = 0 To dtTable.Rows.Count - 1
            cmbProduct.Items.Add(dtTable.Rows(i).Item(0))
        Next

        If Not Me.pvtUser.IsPermitted("Create Schedule") Then btnSave.Visible = False

        cmbYear.Visible = False
        cmbMonth.Visible = False
        lblMonth.Visible = False
        lblYear.Visible = False
        lblLabel18.Visible = False
        lblLabel19.Visible = False
        lblNewRate.Visible = False
        lblLabel20.Visible = False
        txtNewRate.Visible = False

        cmbMonth.SelectedIndex = -1
        cmbYear.SelectedIndex = -1

        rbtInstallmentChange.Enabled = False
        rbtTermChange.Enabled = False

        LockFormComponent(True)

        btnReschedule.Enabled = False
        rbtPlainSchedule.Enabled = False
        rbtZeroInterest.Enabled = False
        rbtTermEndDownpay.Enabled = False
        btnSave.Enabled = False
        cmdPrint.Enabled = False
        grpPrintOption.Enabled = False

        txtInstallmentSize.Enabled = False
        btnDetails.Visible = False
    End Sub

    Private Sub LockFormComponent(ByVal Lock As Boolean)
        Me.txtLoanAmount.Enabled = Not Lock
        Me.txtLoanTerm.Enabled = Not Lock
        Me.txtInterestRate.Enabled = Not Lock
        Me.txtInterestRest.Enabled = Not Lock
        Me.txtPaymentInterval.Enabled = Not Lock
        Me.txtInstallmentSize.Enabled = Not Lock
        'Me.dtpRescheduleDate.Enabled = Not Lock
        Me.ckbTenthCeiling.Enabled = Not Lock

        Me.tbcSchedule.Enabled = True
        Me.btnReschedule.Enabled = True
        rbtPlainSchedule.Enabled = True
        rbtZeroInterest.Enabled = True
        rbtTermEndDownpay.Enabled = True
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
        'txtRoundDigit.Enabled = False
        ckbTenthCeiling.Checked = False
        cmbProduct.SelectedIndex = -1
        txtInGracePrd.Text = "0"
        txtGraceRest.Text = "1"
        dtpRescheduleDate.Value = Today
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

    Private Sub btnReschedule_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReschedule.Click
        If cmbProduct.Text = "" Then
            MsgBox("Please Select a product name from product list.", MsgBoxStyle.Critical, "Insufficient Data!")
            cmbProduct.Focus()
        ElseIf CDbl(txtLoanAmount.Text) < 1.0 Then
            MsgBox("Please enter loan amount.", MsgBoxStyle.Critical, "Insufficient Data!")
            txtLoanAmount.Focus()
        ElseIf CInt(txtLoanTerm.Text) < 1.0 Then
            MsgBox("Please enter loan term.", MsgBoxStyle.Critical, "Insufficient Data!")
            txtLoanTerm.Focus()
        ElseIf CInt(txtInterestRest.Text) < 1.0 Then
            MsgBox("Please enter interest rest.", MsgBoxStyle.Critical, "Insufficient Data!")
            txtInterestRest.Focus()
        ElseIf CInt(txtPaymentInterval.Text) < 1.0 Then
            MsgBox("Please enter payment interval.", MsgBoxStyle.Critical, "Insufficient Data!")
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
            Dim startDate As DateTime = Me.varLoan.EMIStartDate.Date

            Dim bom As Boolean = rbtBeginningOfMonth.Checked
            Dim purpose As Integer = 1 'Domain.SchedulePurposeCode("Installment")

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

            'reschedule start (16-05-2012)
            Dim strtndx As Int32 = 0

            Dim latestDuedate As DateTime = "06/01/1999"
            Dim latestInstall As Integer = -1
            Dim outstanding As Double = -1.0

            For Each schedule As Schedule In Me.listOfSchedule
                If schedule.Status <> "Not Due" Then
                    If schedule.PaymentDueDate > latestDuedate Then
                        latestDuedate = schedule.PaymentDueDate
                        'outstanding = schedule.Outstanding
                    End If
                End If
            Next

            If latestDuedate.Date > Me.dtpRescheduleDate.Value.Date Then
                MsgBox("Reschedule date (" & Format(Me.dtpRescheduleDate.Value.Date, "dd-MMM-yyyy") _
                       & ") cann't be less than the latest due date (" _
                       & Format(latestDuedate.Date, "dd-MMM-yyyy") & "). " _
                       & "Please check reschedule date.", MsgBoxStyle.Information, Me.Text)
                Exit Sub
            End If

            If Not latestDuedate.Date > "06/01/1999" Then
                latestDuedate = Me.dgvSchedule.CurrentRow.Cells(3).Value
                outstanding = Me.dgvSchedule.CurrentRow.Cells(7).Value
            Else
                If dtpRescheduleDate.Value.Date > latestDuedate Then
                    latestDuedate = dtpRescheduleDate.Value.Date
                End If
            End If

            Me.dgvSchedule.DataSource = 0
            Dim ndx As Integer = Me.listOfSchedule.Count - 1

            While ndx >= 0
                Dim schedule As Schedule = Me.listOfSchedule.Item(ndx)
                If schedule.PaymentDueDate > latestDuedate Then
                    Me.listOfSchedule.RemoveAt(ndx)
                End If
                ndx -= 1
            End While

            For Each schedule As Schedule In Me.listOfSchedule
                If schedule.PaymentDueDate <= latestDuedate Then
                    If schedule.InstallmentNumber <> 0 Then
                        If schedule.InstallmentNumber > latestInstall Then
                            latestInstall = schedule.InstallmentNumber
                            outstanding = schedule.Outstanding
                        End If
                    End If
                End If
            Next

            ' Adjustment Entry
            Me.varAdjustment.SetRefLoan(Me.varLoan)
            Me.varAdjustment.AdjustmentType = 2
            Me.varAdjustment.mode = "DIR"
            Me.varAdjustment.TokenId = ""
            Me.varAdjustment.Date = dtpRescheduleDate.Value.Date.AddDays(1)
            Me.varAdjustment.Amount = outstanding - CDbl(txtLoanAmount.Text.Trim)
            'End Adjustment Entry

            If rbtAnnuity.Checked = True Then
                Dim list As List(Of Schedule) = New List(Of Schedule)
                list = Schedule.GenerateScheduleForAnnuty(latestInstall, productCategory, loanAmount, installmentSize, loanTerm, _
                                                                            interestRate, interestRest, paymentInterval, gracePeriod, _
                                                                            graceRest, startDate, bom, Me.varLoan, purpose)
                For Each schedule As Schedule In list
                    'schedule.InstallmentNumber += strtndx
                    Me.listOfSchedule.Add(schedule)
                Next
            Else
                Dim strISize As String = installmentSize.ToString
                Dim fixedPrincipalPart As Double = CDbl(strISize.Substring(0, strISize.IndexOf("+")).Trim)
                Dim list As List(Of Schedule) = New List(Of Schedule)

                list = Schedule.GenerateScheduleForSerial(latestInstall, loanAmount, fixedPrincipalPart, loanTerm, _
                                                                            interestRate, paymentInterval, gracePeriod, graceRest, _
                                                                            startDate, bom, Me.varLoan, purpose)
                For Each schedule As Schedule In list
                    'schedule.InstallmentNumber += strtndx
                    Me.listOfSchedule.Add(schedule)
                Next
            End If

            Me.dgvSchedule.DataSource = Me.listOfSchedule
            Me.FormatDatagridView()

            btnSave.Enabled = True
        End If
    End Sub
    ''' <summary>
    ''' This subroutine appends new schedules into schedule list(me.scheduleList). 
    ''' <param name="listOfSchedule"></param>
    ''' </summary>
    ''' <remarks>Initially this subroutine was not included.</remarks>

    Private Overloads Sub AppendScheduleList(ByRef listOfSchedule As List(Of Schedule), ByRef destListOfSchedule As ListOfSchedule)
        For Each schdl As Schedule In listOfSchedule
            destListOfSchedule.Add(schdl)
        Next
    End Sub
    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="sourcelistOfSchedule"></param>
    ''' <param name="destListOfSchedule"></param>
    ''' <remarks></remarks>
    Private Overloads Sub AppendScheduleList(ByRef sourcelistOfSchedule As ListOfSchedule, ByRef destListOfSchedule As ListOfSchedule)
        For i As Integer = 0 To sourcelistOfSchedule.Count - 1
            Dim schedule As Schedule = sourcelistOfSchedule.Item(i)
            destListOfSchedule.Add(schedule)
        Next
    End Sub
    ''' <summary>
    ''' 
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FormatDatagrid(ByRef sourceScheduleList As ListOfSchedule)
        If dgvSchedule.RowCount > 0 Then
            dgvSchedule.Columns("Due Date").DefaultCellStyle.Format = "dd-MMM-yyyy"
            dgvSchedule.Columns("Principal").DefaultCellStyle.Format = "#,##0.00"
            dgvSchedule.Columns("Interest").DefaultCellStyle.Format = "#,##0.00"
            dgvSchedule.Columns("Installment").DefaultCellStyle.Format = "#,##0.00"
            dgvSchedule.Columns("Outstanding").DefaultCellStyle.Format = "#,##0.00"
            dgvSchedule.Columns("Principal").Width = 91
            dgvSchedule.Columns("Interest").Width = 91
            dgvSchedule.Columns("SL No.").Width = 71
        End If

        For Each row As DataGridViewRow In dgvSchedule.Rows
            If sourceScheduleList.Item(row.Index).Status <> "Not Due" Then
                row.DefaultCellStyle.BackColor = Color.Khaki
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
    'Private Sub txtRoundDigit_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtRoundDigit.TextChanged
    '    If IsNumeric(txtRoundDigit.Text) Then
    '        txtInstallmentSize.Text = CustomFunction.Round(CDbl(txtInstallmentSize.Text), CInt(txtRoundDigit.Text))
    '    End If
    'End Sub

    Private Sub cmdPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPrint.Click
        If Me.varLoan.Valid Then
            PrintPanel.Visible = True
            rbtFullSchedule.Checked = True
        End If
    End Sub

    Public Sub txtLoanNo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtLoanNo.KeyPress, txtNewRate.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            Me.varLoan = New Loan(Me.txtLoanNo.Text.Trim)
            If Me.varLoan.Valid Then
                If Me.varLoan.LoanStatus = 7 OrElse Me.varLoan.LoanStatus = 8 _
                OrElse Me.varLoan.LoanStatus = 10 Then
                    MsgBox("The loan is either closed or all operations have been haulted.", MsgBoxStyle.Information, Me.Text)
                    btnReschedule.Enabled = False
                    rbtPlainSchedule.Enabled = False
                    rbtZeroInterest.Enabled = False
                    rbtTermEndDownpay.Enabled = False
                    ckbTenthCeiling.Enabled = True
                    Exit Sub
                End If

                DataReadWrite.Assemble(Me.listOfSchedule, Me.varLoan)

                If Me.listOfSchedule.Count > 0 Then
                    Me.varLastduedate = Me.LastDueDate(listOfSchedule)
                    Me.varCalculatedOutstanding = DataReadWrite.RescheduleingAmount(Me.varLoan)

                    Me.dtpRescheduleDate.Value = Me.varLastduedate
                    Me.txtLoanTerm.Text = Me.varLoan.RemainingTerm(Me.dtpRescheduleDate.Value.Date)
                    Me.txtLoanAmount.Text = Me.varCalculatedOutstanding

                    Me.dgvSchedule.DataSource = listOfSchedule
                    Me.FormatDatagridView()

                    btnReschedule.Enabled = True
                    rbtPlainSchedule.Enabled = True
                    rbtZeroInterest.Enabled = True
                    rbtTermEndDownpay.Enabled = True
                    Me.LockFormComponent(False)
                Else
                    btnReschedule.Enabled = False
                    rbtPlainSchedule.Enabled = False
                    rbtZeroInterest.Enabled = False
                    rbtTermEndDownpay.Enabled = False
                    ckbTenthCeiling.Enabled = True
                End If

                Me.ShowLoanInfo()

            Else
                Me.ResetValues()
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

    Private Function LastDueDate(ByRef scheduleList As List(Of Schedule)) As DateTime
        Dim [date] As DateTime = "06/01/1999"

        For Each schedule As Schedule In scheduleList
            If schedule.GetPurpose() = 1 Or schedule.GetPurpose() = 2 Then
                If schedule.Status <> "Not Due" Then
                    If schedule.PaymentDueDate.Date > [date] Then
                        [date] = schedule.PaymentDueDate
                    End If
                End If
            End If
        Next

        Return [date]
    End Function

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

    Private Sub ShowLoanInfo()
        'If Me.varLoan.DisburseAmount > 0 Then
        '    txtLoanAmount.Text = Me.varLoan.DisburseAmount
        'Else : txtLoanAmount.Text = "0"
        'End If

        'If Me.varLoan.LoanTerm > 0 Then
        '    txtLoanTerm.Text = Me.varLoan.LoanTerm
        'Else : txtLoanTerm.Text = "0"
        'End If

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

        'If Not Me.varLoan.EMIStartDate = New DateTime Then
        '    dtpRescheduleDate.CustomFormat = Format("dd-MMM-yyyy")
        '    dtpRescheduleDate.Value = Me.varLoan.EMIStartDate.Date
        'Else
        '    dtpRescheduleDate.CustomFormat = Format("'Not Set'")
        'End If

        cmbProduct.Text = Me.varLoan.ProductGroupName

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
        If Not Me.varLoan.Valid Then
            MsgBox("Please provide loan no.", MsgBoxStyle.Critical, "Error!")
        Else
            Dim sucRpt As Integer = 0

            Try
                If Me.listOfSchedule.Count > 0 Then
                    Dim result As Integer = 0
                    DataReadWrite.AddPaymentAdjustment(Me.varAdjustment, Me.pvtUser)
                    result = DataReadWrite.Merge(Me.listOfSchedule, Me.varLoan)
                    If result > 0 Then
                        Dim userlog As UserLog = New UserLog(Me.pvtUser, Me.pvtUser.GetTask("Add Schedule"), "Schedule of loan number '" & Me.varLoan.ID & "' has been changed.")
                        userlog.Add()
                        MsgBox("New schedule has been successfully saved.", MsgBoxStyle.Information, Me.Text)
                        DataReadWrite.AddRescheduleData(txtLoanNo.Text, CInt(txtLoanTerm.Text), CDbl(txtInstallmentSize.Text), CDec(txtInterestRate.Text))
                    End If
                End If

                btnSave.Enabled = False
                rbtPlainSchedule.Enabled = False
                rbtZeroInterest.Enabled = False
                rbtTermEndDownpay.Enabled = False
                lstLoan.Items.Remove(lstLoan.SelectedItem)
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Information, Me.Text)
            End Try
        End If
    End Sub

    Private Sub txtLoanNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLoanNo.TextChanged, txtNewRate.TextChanged
        Me.varLoan = New Loan()
        Me.listOfSchedule.Clear()
        btnReschedule.Enabled = False
        rbtPlainSchedule.Enabled = False
        rbtZeroInterest.Enabled = False
        rbtTermEndDownpay.Enabled = False

        ResetValues()
        LockFormComponent(True)
        Me.dgvSchedule.DataSource = 0
        Me.varCalculatedOutstanding = 0.0
        Me.varLastduedate = New DateTime()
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

    Private Sub dtpStartDate_MouseEnter(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpRescheduleDate.MouseEnter
        If dtpRescheduleDate.Enabled Then
            dtpRescheduleDate.CustomFormat = Format("dd-MMM-yyyy")
        End If
    End Sub

    Private Sub dtpStartDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpRescheduleDate.ValueChanged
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


    Private Sub lstLoan_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstLoan.SelectedIndexChanged
        If cmbRescheduleType.SelectedIndex = 0 Then
            txtLoanNo.Text = lstLoan.SelectedItem
            txtLoanNo_KeyPress(sender, New System.Windows.Forms.KeyPressEventArgs(Chr(Keys.Enter)))
            Dim view As DataView = New DataView(Me.OutstandingList)
            view.RowFilter = "LoanNo = '" & txtLoanNo.Text & "'"
            Dim installment As String = txtInstallmentSize.Text
            If view.Count > 0 Then txtLoanAmount.Text = view.Item(0).Item(1)
            If txtNewRate.Text <> "" Then txtInterestRate.Text = txtNewRate.Text
            If rbtTermChange.Checked Then
                txtLoanTerm.Text = Schedule.FindLoanTerm(CDbl(txtLoanAmount.Text), CDec(txtInterestRate.Text), CInt(txtInterestRest.Text), _
                                                         CInt(txtPaymentInterval.Text), CDbl(installment), CInt(txtInGracePrd.Text), _
                                                         CInt(txtGraceRest.Text), rbtAnnuity.Checked, rbtSerial.Checked, rbtEndOfMonth.Checked, _
                                                         rbtBeginningOfMonth.Checked).ToString


                txtInstallmentSize.Text = installment
            ElseIf rbtInstallmentChange.Checked Then
                view = New DataView(Me.RemainingTermList)
                view.RowFilter = "LoanNo = '" & txtLoanNo.Text & "'"
                If view.Count > 0 Then txtLoanTerm.Text = view.Item(0).Item(1).ToString


                txtInstallmentSize.Text = Schedule.FindInstallmentSize(CDbl(txtLoanAmount.Text), CInt(txtLoanTerm.Text), CDec(txtInterestRate.Text), _
                                                                       CInt(txtInterestRest.Text), CInt(txtPaymentInterval.Text), CInt(txtInGracePrd.Text), _
                                                                       CInt(txtGraceRest.Text), rbtAnnuity.Checked, rbtSerial.Checked, rbtEndOfMonth.Checked, _
                                                                       rbtBeginningOfMonth.Checked).ToString
            End If
        ElseIf Me.cmbRescheduleType.SelectedIndex = 1 Then
            txtLoanNo.Text = lstLoan.SelectedItem
            txtLoanNo_KeyPress(sender, New System.Windows.Forms.KeyPressEventArgs(Chr(Keys.Enter)))
        End If
    End Sub

    Private Sub rbtPlainSchedule_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtPlainSchedule.CheckedChanged
        If rbtPlainSchedule.Checked Then
            FindResult()
            dtpRescheduleDate.CustomFormat = Format("dd-MMM-yyyy")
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
                dtpRescheduleDate.CustomFormat = Format("dd-MMM-yyyy")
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
                dtpRescheduleDate.CustomFormat = Format("dd-MMM-yyyy")
            End If
        End If
    End Sub

    Private Sub cmbRescheduleType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbRescheduleType.SelectedIndexChanged
        If cmbRescheduleType.SelectedIndex = 0 Then
            lblYear.Text = "Rate"

            cmbYear.Items.Clear()
            Dim list As DataTable = DataReadWrite.RatesOfActiveLoans()
            For Each row As DataRow In list.Rows
                cmbYear.Items.Add(row.Item(0).ToString)
            Next
            cmbYear.SelectedIndex = -1

            lblYear.Visible = True
            lblLabel18.Visible = True
            cmbYear.Visible = True
            cmbMonth.Visible = False
            lblMonth.Visible = False
            lblLabel19.Visible = False

            txtNewRate.Text = ""
            lblNewRate.Top = lblMonth.Top
            lblLabel20.Top = lblMonth.Top
            txtNewRate.Top = lblMonth.Top - 2

            lblNewRate.Visible = True
            lblLabel20.Visible = True
            txtNewRate.Visible = True

            rbtInstallmentChange.Enabled = True
            rbtTermChange.Enabled = True

            btnDetails.Visible = False
            lstLoan.Height = 290

        ElseIf cmbRescheduleType.SelectedIndex = 1 Then
            lblYear.Text = "Year"

            cmbYear.Items.Clear()
            Dim sysDate As DateTime = DataReadWrite.GetSystemDate().Date
            If sysDate.Year - 2012 > 10 Then
                For i As Integer = sysDate.Year - 10 To sysDate.Year
                    cmbYear.Items.Add(i.ToString)
                Next
            Else
                For i As Integer = 2012 To sysDate.Year
                    cmbYear.Items.Add(i.ToString)
                Next
            End If
            cmbYear.Text = sysDate.Year.ToString
            cmbMonth.SelectedIndex = sysDate.Month.ToString + 1

            'cmbRescheduleType.SelectedIndex = -1
            lblYear.Visible = True
            lblLabel18.Visible = True
            cmbYear.Visible = True
            cmbMonth.Visible = True
            lblMonth.Visible = True
            lblLabel19.Visible = True
            lblNewRate.Visible = False
            lblLabel20.Visible = False
            txtNewRate.Visible = False

            rbtInstallmentChange.Enabled = False
            rbtTermChange.Enabled = False

            btnDetails.Visible = True
            lstLoan.Height = 251

        Else
            lblYear.Visible = False
            lblLabel18.Visible = False
            cmbYear.Visible = False
            cmbMonth.Visible = False
            lblMonth.Visible = False
            lblLabel19.Visible = False
            lblNewRate.Visible = False
            lblLabel20.Visible = False
            txtNewRate.Visible = False

            rbtInstallmentChange.Enabled = False
            rbtTermChange.Enabled = False
        End If
    End Sub

    Private Sub cmbYear_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbYear.SelectedIndexChanged
        If cmbRescheduleType.SelectedIndex = 0 Then
            lstLoan.Items.Clear()
            Dim list As DataTable = DataReadWrite.FindLoanList(CDec(cmbYear.Text))
            For Each row As DataRow In list.Rows()
                lstLoan.Items.Add(row.Item(0).ToString)
            Next

            Dim view As DataView = New DataView(list)

            Me.OutstandingList.Rows.Clear()
            Dim outstdTable As DataTable = DataReadWrite.OutstandingList(cmbYear.Text)
            For Each row As DataRow In outstdTable.Rows
                Dim newRow As DataRow = Me.OutstandingList.NewRow()
                newRow.Item(0) = row.Item(0)
                newRow.Item(1) = row.Item(1)
                Me.OutstandingList.Rows.Add(newRow)
            Next

            Me.RemainingTermList.Rows.Clear()
            For Each row As DataRow In DataReadWrite.RemainingLoanTerm(view.ToTable(True, "LoanNo")).Rows
                Dim dtRow As DataRow = Me.RemainingTermList.NewRow()
                dtRow.Item(0) = row.Item(0)
                dtRow.Item(1) = row.Item(1)
                Me.RemainingTermList.Rows.Add(dtRow)
            Next

        ElseIf cmbRescheduleType.SelectedIndex = 1 Then
            lstLoan.Items.Clear()
            OutstandingReconciliation()
            For Each row As DataRow In Me.varReconciliation.Rows
                lstLoan.Items.Add(row.Item(0))
            Next

            txtLoanNo.Text = ""
        End If
    End Sub

    Private Sub rbtSelectedSchedule_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtSelectedSchedule.CheckedChanged
        txtFrom.Enabled = True
        txtTo.Enabled = True
        txtFrom.Focus()
    End Sub

    Private Sub rbtFullSchedule_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtFullSchedule.CheckedChanged
        txtFrom.Text = ""
        txtTo.Text = ""
        txtFrom.Enabled = False
        txtTo.Enabled = False
    End Sub

    Private Sub OutstandingReconciliation()
        If cmbMonth.SelectedIndex >= 0 AndAlso CInt(cmbYear.Text) > 2010 Then
            Me.varReconciliation.Clear()
            Dim table As DataTable = DataReadWrite.OutstandingReconciliation( _
                                    CDate(cmbMonth.SelectedIndex.ToString & "/01/" & cmbYear.Text))
            For Each row As DataRow In table.Rows
                Dim newrow As DataRow = Me.varReconciliation.NewRow()
                newrow.Item(0) = row.Item(0)
                newrow.Item(1) = row.Item(1)
                newrow.Item(2) = row.Item(2)
                newrow.Item(3) = row.Item(3)
                newrow.Item(4) = row.Item(4)
                newrow.Item(5) = row.Item(5)
                Me.varReconciliation.Rows.Add(newrow)
            Next
        End If
    End Sub

    Private Sub cmbMonth_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbMonth.SelectedIndexChanged
        If cmbRescheduleType.SelectedIndex = 0 Then
        ElseIf cmbRescheduleType.SelectedIndex = 1 Then
            lstLoan.Items.Clear()
            OutstandingReconciliation()
            For Each row As DataRow In Me.varReconciliation.Rows
                lstLoan.Items.Add(row.Item(0))
            Next

            txtLoanNo.Text = ""
        End If
    End Sub

    Private Sub btnDetails_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDetails.Click
        If Me.varReconciliation.Rows.Count > 0 Then
            Dim report As reportReconcileOutstanding = New reportReconcileOutstanding
            Dim reportViewer As frmReportViewer = New frmReportViewer

            report.SetDataSource(Me.varReconciliation)
            PrjDataBase.SetReportDataSource(report, "tbl_ComInfo")
            reportViewer.rvrReport.ReportSource = report

            reportViewer.MdiParent = frmHome
            reportViewer.Dock = DockStyle.Fill
            reportViewer.rvrReport.Refresh()
            reportViewer.Show()
        End If
    End Sub

    Private Sub btnOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOk.Click
        Dim report As reportSchedule = New reportSchedule
        Dim rptViewer As frmReportViewer = New frmReportViewer
        Dim scheduleAmount As Double = -0.0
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
                CType(report.ReportDefinition.ReportObjects("lblAmount"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = Format(scheduleAmount, "Tk'.' #,###.00")
                CType(report.ReportDefinition.ReportObjects("lblRate"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = txtInterestRate.Text
                CType(report.ReportDefinition.ReportObjects("lblTerm"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = txtLoanTerm.Text
                CType(report.ReportDefinition.ReportObjects("lblEMIStartDate"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = Format(Me.varLoan.EMIStartDate, "dd-MMM-yyyy")
            End If
        Else

            report.SetDataSource(scheduleData)
            PrjDataBase.SetReportDataSource(report, "tbl_ComInfo")
            rptViewer.rvrReport.ReportSource = report

            CType(report.ReportDefinition.ReportObjects("lblCustomerID"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = Me.varLoan.ClientID
            CType(report.ReportDefinition.ReportObjects("lblCustomerName"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = lblName.Text
            CType(report.ReportDefinition.ReportObjects("lblLoanNo"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = txtLoanNo.Text
            CType(report.ReportDefinition.ReportObjects("lblAmount"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = Format(scheduleAmount, "Tk'.' #,###.00")
            CType(report.ReportDefinition.ReportObjects("lblRate"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = txtInterestRate.Text
            CType(report.ReportDefinition.ReportObjects("lblTerm"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = txtLoanTerm.Text
            CType(report.ReportDefinition.ReportObjects("lblEMIStartDate"), CrystalDecisions.CrystalReports.Engine.TextObject).Text = Format(Me.varLoan.EMIStartDate, "dd-MMM-yyyy")
        End If
        rptViewer.MdiParent = frmHome
        rptViewer.Dock = DockStyle.Fill
        rptViewer.Show()

        PrintPanel.Visible = False
        rbtFullSchedule.Checked = True
    End Sub
    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        PrintPanel.Visible = False
    End Sub

    Private Sub dgvSchedule_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvSchedule.CellContentClick

    End Sub

 
    Private Sub ckbReconcile_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ckbReconcile.CheckedChanged
        gbxListOfLoan.Enabled = ckbReconcile.Checked
        txtLoanNo.Enabled = Not ckbReconcile.Checked

        If ckbReconcile.Enabled Then
            lstLoan.Items.Clear()
            cmbRescheduleType.SelectedIndex = -1
            cmbYear.SelectedIndex = -1
            cmbMonth.SelectedIndex = -1
        End If
    End Sub

    Private Sub dgvSchedule_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgvSchedule.SelectionChanged
        If dgvSchedule.RowCount > 0 Then
            If dgvSchedule.CurrentRow.Cells("PaymentDueDate").Value > Me.varLastduedate.Date Then
                Dim schedulePrincipalSum As Double = 0.0

                dtpRescheduleDate.Value = dgvSchedule.CurrentRow.Cells("PaymentDueDate").Value
                Me.txtLoanTerm.Text = Me.varLoan.RemainingTerm(dtpRescheduleDate.Value.Date).ToString()

                For Each schedule As Schedule In Me.listOfSchedule
                    If schedule.PaymentDueDate > Me.varLastduedate And schedule.PaymentDueDate <= dtpRescheduleDate.Value.Date Then
                        schedulePrincipalSum += schedule.PrincipalPart
                    End If
                Next

                Me.txtLoanAmount.Text = (Me.varCalculatedOutstanding - schedulePrincipalSum).ToString()
                Me.txtInstallmentSize.Text = Me.varLoan.InstallmentSize.ToString()
            Else
                dtpRescheduleDate.Value = Me.varLastduedate
                Me.txtLoanAmount.Text = Me.varCalculatedOutstanding.ToString()
                Me.txtLoanTerm.Text = Me.varLoan.RemainingTerm(Me.varLastduedate).ToString()
                Me.txtInstallmentSize.Text = Me.varLoan.InstallmentSize.ToString()
            End If
        End If
    End Sub
End Class