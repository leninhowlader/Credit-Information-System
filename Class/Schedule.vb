Imports System.Data.Common

Public Class Schedule
    Private Shared domainSchedulePurpose As DataTable = Domain.DomainChequePurpose()
    Private Shared domainAdjustmentType As DataTable = Domain.DomainAdjustmentType()
    Private Shared domainScheduleStatus As DataTable = Domain.DomainScheduleStatus()

    Private varLoan As Loan
    Private varScheduleId As String
    Private varInstallmentNo As Integer
    Private varInterestPart As Double
    Private varPrincipalPart As Double
    Private varOutstanding As Double
    Private varDueDate As DateTime
    Private varPurpose As Integer
    Private varSdlStatus As Integer

    Private varChequeId As String


    Public Sub New()
        Me.varPurpose = -1
        Me.varLoan = New Loan()
    End Sub

    Public Sub New(ByRef loan As Loan)
        Me.varLoan = loan
        Me.varPurpose = -1
    End Sub

    Public Function Loan() As Loan
        Return Me.varLoan
    End Function

    Public Property ScheduleId() As String
        Get
            Return Me.varScheduleId
        End Get
        Set(ByVal scheduleId As String)
            Me.varScheduleId = scheduleId
        End Set
    End Property

    Public Property InstallmentNumber() As Integer
        Get
            Return Me.varInstallmentNo
        End Get
        Set(ByVal instalNo As Integer)
            Me.varInstallmentNo = instalNo
        End Set
    End Property

    Public Overloads WriteOnly Property SetPurpose() As Int32
        Set(ByVal purpose As Int32)
            Me.varPurpose = purpose
        End Set
    End Property

    Public ReadOnly Property Purpose() As String
        Get
            If Me.varInstallmentNo > 0 Then
                Return Schedule.GetSchedulePurpose(Me.varPurpose)
            Else
                Return Schedule.GetAdjustmentType(Me.varPurpose)
            End If
        End Get
    End Property

    Public Function GetPurpose() As Integer
        Return Me.varPurpose
    End Function

    Public Property PaymentDueDate() As DateTime
        Get
            Return Me.varDueDate
        End Get
        Set(ByVal dueDate As DateTime)
            Me.varDueDate = dueDate
        End Set
    End Property

    Public Property InterestPart() As Double
        Get
            Return Me.varInterestPart
        End Get
        Set(ByVal intPart As Double)
            Me.varInterestPart = intPart
        End Set
    End Property

    Public Property PrincipalPart() As Double
        Get
            Return Me.varPrincipalPart
        End Get
        Set(ByVal prnPart As Double)
            Me.varPrincipalPart = prnPart
        End Set
    End Property

    Public ReadOnly Property InstallmentSize() As Double
        Get
            Return Me.varPrincipalPart + Me.varInterestPart
        End Get
    End Property

    Public Property Outstanding() As Double
        Get
            Return Me.varOutstanding
        End Get
        Set(ByVal outstanding As Double)
            Me.varOutstanding = outstanding
        End Set
    End Property

    Public WriteOnly Property SetStatus() As Integer
        Set(ByVal status As Integer)
            Me.varSdlStatus = status
        End Set
    End Property

    Public ReadOnly Property Status() As String
        Get
            Return Schedule.GetScheduleStatus(Me.varSdlStatus)
        End Get
    End Property

    Public Property ChequeId() As String
        Get
            Return Me.varChequeId
        End Get
        Set(ByVal chequeId As String)
            Me.varChequeId = chequeId
        End Set
    End Property

    Public Shared Function FindLoanTerm(ByVal loanAmount As Double, ByVal interestRate As Decimal, ByVal interestRest As Integer, _
                                  ByVal paymentInterval As Integer, ByVal installmentSize As Double, ByVal gracePeriod As Integer, _
                                  ByVal graceRest As Integer, ByVal annuity As Boolean, ByVal serial As Boolean, ByVal eom As Boolean, _
                                  ByVal bom As Boolean) As Integer

        Dim loanTerm As Integer = 0
        Dim P As Double = loanAmount
        Dim r As Integer = interestRest
        Dim v As Integer = paymentInterval
        Dim A As Double = 0.0

        Try
            If v > 0 Then
                A = installmentSize * r / v
            Else
                Exit Function
            End If

            Dim i As Decimal = 0.01 * interestRate * r / 12

            Dim gp As Integer = gracePeriod
            Dim gr As Integer = graceRest

            P = PrincipalAfterGracePeriod(P, i / r, gp, gr)

            If annuity AndAlso eom Then
                If A > 0 Then
                    If (A / (A - i * P)) < 0 Then
                        MsgBox("Installment size is too small to calculate loan term.", MsgBoxStyle.Critical, "Math Error!")
                    ElseIf (A - i * P) > 0 Then
                        Dim n As Double = Math.Log(A / (A - i * P)) / Math.Log(1 + i)
                        n = (n * r)
                        loanTerm = Decimal.Ceiling(CDec(n)).ToString
                    Else
                        MsgBox("Installment size is too small to calculate loan term.", MsgBoxStyle.Critical, "Math Error")
                    End If
                End If
            ElseIf annuity AndAlso bom Then
                If A > 0 Then
                    If (A * (1 + i) - P * i) > 0 Then

                        Dim n As Double = (Math.Log(A * (1 + i)) - Math.Log(A * (1 + i) - P * i)) / Math.Log(1 + i)
                        n = (n * r)
                        loanTerm = Decimal.Ceiling(CDec(n)).ToString
                    Else
                        MsgBox("Installment size is too small to calculate loan term.", MsgBoxStyle.Critical, "Math Error!")
                    End If
                End If
            ElseIf serial AndAlso eom Then
                If A > 0 Then
                    Dim n As Double = P / A
                    n = (n * r)
                    loanTerm = Decimal.Ceiling(CDec(n)).ToString
                End If
            ElseIf serial AndAlso bom Then
                If A > 0 Then
                    Dim n As Double = (P - A / 12) / A
                    n = (n * r)
                    loanTerm = Decimal.Ceiling(CDec(n)).ToString
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error!")
            loanTerm = 0
        End Try

        Return loanTerm
    End Function

    Private Shared Function PrincipalAfterGracePeriod(ByVal Principal As Double, ByVal monthlyInterestRate As Decimal, ByVal gracePeriod As Integer, _
                                               ByVal intRest As Integer) As Double
        Dim accumulatedInterestAmount As Double = 0.0
        For i As Integer = 1 To gracePeriod
            accumulatedInterestAmount += Principal * monthlyInterestRate
            If i Mod intRest = 0 Then
                Principal += accumulatedInterestAmount
                accumulatedInterestAmount = 0
            End If
        Next
        Return Principal + accumulatedInterestAmount
    End Function

    Public Shared Function FindEffectiveInterestRate(ByVal loanAmount As Double, ByVal installmentSize As Double, ByVal loanTerm As Integer, _
                                                     ByVal paymentInterval As Integer, ByVal gracePeriod As Integer, ByVal bom As Boolean) As Decimal
        Dim trail As Integer = 0

        If loanAmount <> 0 And loanTerm <> 0 And paymentInterval <> 0 And installmentSize <> 0 Then
            Dim count As Integer = loanTerm + gracePeriod
            If bom Then count -= 1

            Dim CF(count) As Double
            Dim i As Integer = 0
            CF(i) = loanAmount * -1

            i = gracePeriod

            If bom Then
                CF(i) += installmentSize
                loanTerm -= 1
            End If

            i += paymentInterval
            While i <= count
                CF(i) = installmentSize
                i += paymentInterval
            End While

            Dim rTerm As Integer = i - loanTerm
            If rTerm < paymentInterval Then
                CF(loanTerm) = installmentSize * (paymentInterval - rTerm)
            End If

            Dim dtTable As New DataTable
            Dim monCol As New DataColumn("Month No")
            dtTable.Columns.Add(monCol)
            Dim cfCol As New DataColumn("Cash Flow")
            dtTable.Columns.Add(cfCol)

            For i = 0 To CF.Count - 1
                Dim r As DataRow = dtTable.NewRow
                r.Item("Month No") = i
                r.Item("Cash Flow") = CF(i)
                dtTable.Rows.Add(r)
            Next

            Dim min_rate As Double = 0.0 / 12
            Dim max_rate As Double = 1.0 / 12
            Dim cur_rate As Double = 0.0
            Dim pv As Double = -1

            While Decimal.Round(CDec(pv), 5) <> 0
                pv = 0
                cur_rate = (min_rate + max_rate) / 2
                For i = 0 To CF.Count - 1
                    pv += CF(i) * ((1 + cur_rate) ^ -i)
                Next
                If pv > 0 Then
                    min_rate = cur_rate
                ElseIf pv < 0 Then
                    max_rate = cur_rate
                End If

                trail += 1
                If trail > 100 Then
                    MsgBox("100 trails failed. Interest rate cann't be calculated!")
                    Exit Function
                End If
            End While

            Return CStr(cur_rate * 12 * 100)
        Else
            Return 0
        End If

    End Function

    Public Shared Function FindInstallmentSize(ByVal loanAmount As Double, ByVal loanTerm As Integer, ByVal interestRate As Decimal, _
                                               ByVal interestRest As Integer, ByVal paymentInterval As Integer, ByVal gracePeriod As Integer, _
                                               ByVal graceRest As Integer, ByVal annuity As Boolean, ByVal serial As Boolean, _
                                               ByVal eom As Boolean, ByVal bom As Boolean) As Double


        Dim installment As Double = 0.0

        If annuity AndAlso eom Then
            Dim P As Double = loanAmount                                'P = Principle
            Dim v As Integer = paymentInterval                          'v = Interval
            Dim r As Integer = interestRest                             'r = Interest Rest

            Dim i As Decimal = 0.01 * interestRate * r / 12             'i = Periodic interest rate
            Dim gp As Integer = gracePeriod
            Dim gr As Integer = graceRest

            Dim n As Decimal = loanTerm / r

            P = PrincipalAfterGracePeriod(P, i / r, gp, gr)

            If P > 0 AndAlso i > 0 AndAlso n > 0 AndAlso r > 0 AndAlso v > 0 Then
                installment = P * i * v / ((1 - (1 + i) ^ -n) * r)
            End If

            Return Math.Round(installment, 0).ToString()
        ElseIf annuity AndAlso bom Then
            Dim P As Double = loanAmount
            Dim v As Integer = paymentInterval
            Dim r As Integer = interestRest

            Dim i As Decimal = 0.01 * interestRate * r / 12
            Dim gp As Integer = gracePeriod
            Dim gr As Integer = graceRest

            Dim n As Decimal = (loanTerm - gp)

            P = PrincipalAfterGracePeriod(P, i / r, gp, gr)

            If P > 0 AndAlso i > 0 AndAlso n > 0 AndAlso r > 0 AndAlso v > 0 Then
                installment = (P * i * v) / (r * (1 - (1 + i) ^ (-n / r)) * (1 + i))
            End If

            Return Math.Round(installment, 0).ToString()
        ElseIf serial AndAlso eom Then
            Dim P As Double = loanAmount
            Dim n As Integer = loanTerm
            Dim gp As Integer = gracePeriod
            Dim gr As Integer = graceRest
            Dim i As Decimal = 0.01 * interestRate / 12
            Dim v As Integer = paymentInterval
            P = PrincipalAfterGracePeriod(P, i, gp, gr)

            installment = v * P / n

            Return Math.Round(installment, 0).ToString
        ElseIf serial AndAlso bom Then
            Dim P As Double = loanAmount
            Dim n As Integer = loanTerm
            Dim gp As Integer = gracePeriod
            Dim gr As Integer = graceRest
            Dim i As Decimal = 0.01 * interestRate / 12
            Dim v As Integer = paymentInterval

            P = PrincipalAfterGracePeriod(P, i, gp, gr)

            installment = v * P / n

            Return Math.Round(installment, 0).ToString

        Else
            Return 0.0
        End If

    End Function

    Public Shared Function GenerateScheduleForAnnuty(ByVal startPosition As Integer, ByVal productType As String, ByVal loanAmount As Double, ByVal installmentSize As Double, _
                                    ByVal loanTerm As Integer, ByVal interestRate As Decimal, ByVal interestRest As Integer, _
                                    ByVal paymentInterval As Integer, ByVal gracePeriod As Integer, ByVal graceRest As Integer, _
                                    ByVal startDate As DateTime, ByVal Bom As Boolean, ByRef loan As Loan, ByVal purpose As Integer) As List(Of Schedule)

        Dim listOfSchedule As List(Of Schedule) = New List(Of Schedule)

        Dim i As Decimal = -1.0

        If productType = "HML" OrElse productType = "PML" OrElse productType = "CML" Then
            i = interestRate
        Else
            i = Schedule.FindEffectiveInterestRate(loanAmount, installmentSize, loanTerm, _
                                                   paymentInterval, gracePeriod, Bom).ToString
        End If

        Dim start_date As Date = startDate
        Dim due_date As Date = start_date

        Dim P As Double = loanAmount
        Dim n As Integer = loanTerm


        Dim gp As Integer = gracePeriod

        If gp > 0 Then
            Dim intRest As Integer = graceRest
            P = PrincipalAfterGracePeriod(P, i / 1200, gp, intRest)
            due_date = due_date.AddMonths(gp)
        End If

        Dim A As Double = installmentSize



        Dim int_prt As Decimal = 0.0
        Dim prn_prt As Decimal = 0.0

        Dim cur_prn As Double = P
        Dim cum_prn As Double = 0.0

        Dim sl_no As Integer = startPosition

        Dim interval As Integer = paymentInterval

        Dim rest As Integer = interestRest
        Dim count As Integer = 1

        If Bom Then
            Dim schedule As Schedule = New Schedule(loan)
            schedule.InstallmentNumber = 1
            schedule.PrincipalPart = A
            schedule.InterestPart = 0
            'schedule.InstallmentSize = A
            'Modified Date: 03/01/2012
            'Start
            schedule.SetPurpose = purpose
            'End
            schedule.Outstanding = P - A
            schedule.PaymentDueDate = due_date
            schedule.SetStatus = 1
            listOfSchedule.Add(schedule)

            cur_prn = cur_prn - A
            cum_prn = A
            sl_no += 1
            n -= 1
        End If

        A /= interval
        Dim interval_interest As Decimal = 0
        Dim interval_principle As Decimal = 0
        Dim inv As Integer = interval


        Dim changed As Boolean = False
        While n > 0
            Dim r As Integer = rest
            int_prt = Decimal.Round(cur_prn * i / 1200)
            prn_prt = A - int_prt

            While r > 0

                If cur_prn > 0 Then
                    changed = True
                    cum_prn += prn_prt
                    cur_prn -= prn_prt

                    interval_interest += int_prt
                    interval_principle += prn_prt

                    If inv = 1 Then
                        sl_no += 1
                        due_date = start_date.AddMonths(interval * sl_no)

                        Dim schedule As Schedule = New Schedule(loan)
                        schedule.InstallmentNumber = sl_no
                        schedule.PrincipalPart = interval_principle
                        schedule.InterestPart = interval_interest
                        'schedule.InstallmentSize = A
                        'Modified Date: 03/01/2012
                        'Start
                        schedule.SetPurpose = purpose
                        'End
                        schedule.Outstanding = P - cum_prn
                        schedule.PaymentDueDate = due_date
                        schedule.SetStatus = 1
                        listOfSchedule.Add(schedule)

                        inv = interval
                        interval_interest = 0
                        interval_principle = 0
                        changed = False
                    Else
                        inv -= 1
                    End If
                    r -= 1
                    n -= 1
                    'modified for test only
                    If r > 0 AndAlso (sl_no Mod rest) = 0 Then
                        Exit While
                    End If
                    ''end of modification
                Else
                    n = -1
                    r = -1
                End If

            End While
        End While



        If changed Then
            sl_no += 1
            due_date = start_date.AddMonths(loanTerm)

            Dim schedule As Schedule = New Schedule(loan)
            schedule.InstallmentNumber = sl_no
            schedule.PrincipalPart = interval_principle
            schedule.InterestPart = interval_interest
            'schedule.InstallmentSize = A
            'Modified Date: 03/01/2012
            'Start
            schedule.SetPurpose = purpose
            'End
            schedule.Outstanding = P - cum_prn
            schedule.PaymentDueDate = due_date
            schedule.SetStatus = 1
            listOfSchedule.Add(schedule)
        End If

        If cum_prn <> P Then
            Dim amnt_diff As Decimal = 0.0
            amnt_diff = P - cum_prn

            'scheduleList.Item(scheduleList.Count - 1).InstallmentSize += amnt_diff
            listOfSchedule.Item(listOfSchedule.Count - 1).PrincipalPart += amnt_diff
            listOfSchedule.Item(listOfSchedule.Count - 1).Outstanding -= amnt_diff
        End If

        Return listOfSchedule
    End Function


    Public Shared Function GenerateScheduleForSerial(ByVal Start_Position As Integer, ByVal loanAmount As Double, ByVal fixedPrnPart As Double, _
                                           ByVal loanTerm As Integer, ByVal interestRate As Decimal, ByVal paymentInterval As Integer, ByVal gracePeriod As Integer, ByVal graceRest As Integer, _
                                           ByVal startDate As DateTime, ByVal Bom As Boolean, ByRef loan As Loan, ByVal purpose As Integer) As List(Of Schedule)

        Dim listOfSchedule As List(Of Schedule) = New List(Of Schedule)

        Dim i As Decimal = interestRate

        Dim start_date As Date = startDate
        Dim due_date As Date = start_date

        Dim P As Double = loanAmount
        Dim n As Integer = loanTerm


        Dim gp As Integer = gracePeriod

        If gp > 0 Then
            Dim intRest As Integer = graceRest
            P = PrincipalAfterGracePeriod(P, i / 1200, gp, intRest)
            due_date = due_date.AddMonths(gp)
        End If

        Dim A As Double = fixedPrnPart

        Dim int_prt As Decimal = 0.0
        Dim prn_prt As Decimal = 0.0

        Dim cur_prn As Double = P
        Dim cum_prn As Double = 0.0

        Dim sl_no As Integer = Start_Position

        Dim interval As Integer = paymentInterval

        Dim count As Integer = 1

        If Bom Then
            Dim schedule As Schedule = New Schedule(loan)
            schedule.InstallmentNumber = 1
            schedule.PaymentDueDate = due_date
            schedule.PrincipalPart = A
            schedule.SetPurpose = purpose
            schedule.InterestPart = 0
            'schedule.InstallmentSize = A
            schedule.Outstanding = P - A

            schedule.SetStatus = 1
            listOfSchedule.Add(schedule)

            cur_prn -= A
            cum_prn = A
            sl_no += 1
            n -= 1
        End If

        While n > 0 AndAlso cur_prn / A > 0.5
            prn_prt = A
            int_prt = Decimal.Round(cur_prn * i / 1200)

            If cur_prn > 0 Then
                sl_no += 1

                cur_prn -= prn_prt
                cum_prn += A
                due_date = due_date.AddMonths(interval)

                Dim schedule As Schedule = New Schedule(loan)
                schedule.InstallmentNumber = sl_no
                schedule.PrincipalPart = prn_prt
                schedule.InterestPart = int_prt
                'schedule.InstallmentSize = prn_prt + int_prt
                schedule.SetPurpose = purpose
                schedule.Outstanding = P - cum_prn
                schedule.PaymentDueDate = due_date
                schedule.SetStatus = 1
                listOfSchedule.Add(schedule)

                n -= interval
            End If
        End While

        If cum_prn <> P Then
            Dim amnt_diff As Decimal = 0.0
            amnt_diff = P - cum_prn

            'scheduleList.Item(scheduleList.Count - 1).InstallmentSize += amnt_diff
            listOfSchedule.Item(listOfSchedule.Count - 1).PrincipalPart += amnt_diff
            listOfSchedule.Item(listOfSchedule.Count - 1).Outstanding -= amnt_diff
        End If

        Return listOfSchedule
    End Function

    Public Shared Function GetAdjustmentType(ByVal code As Integer) As String
        Dim type As String = ""

        Dim view As DataView = New DataView(Schedule.domainAdjustmentType)
        view.RowFilter = "Code=" & code.ToString

        type = view.ToTable().Rows(0).Item(1)

        Return type
    End Function

    Public Shared Function GetSchedulePurpose(ByVal code As Integer) As String
        Dim purpose As String = ""

        Dim view As DataView = New DataView(Schedule.domainSchedulePurpose)
        view.RowFilter = "Code=" & code.ToString

        purpose = view.ToTable().Rows(0).Item(1)

        Return purpose
    End Function

    Public Shared Function GetScheduleStatus(ByVal code As Integer) As String
        Dim status As String = ""

        Dim view As DataView = New DataView(Schedule.domainScheduleStatus)
        view.RowFilter = "Code=" & code.ToString

        status = view.ToTable().Rows(0).Item(1)

        Return status
    End Function
End Class
