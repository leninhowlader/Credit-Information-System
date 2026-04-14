Public Class OutstandingReconciliation
    Private varLoanNo As String
    Private varAccountingOutstanding As Double
    Private varOverduePrincipalOutstanding As Double
    Private varCalculatedOutstanding As Double
    Private varScheduledOutstanding As Double
    Private varOutstandingDeviation As Double

    Public Property LoanNo() As String
        Get
            Return Me.varLoanNo
        End Get
        Set(ByVal loanNo As String)
            Me.varLoanNo = loanNo
        End Set
    End Property

    Public Property AccountingOutstanding() As Double
        Get
            Return Me.varAccountingOutstanding
        End Get
        Set(ByVal outstanding As Double)
            Me.varAccountingOutstanding = outstanding
        End Set
    End Property

    Public Property OverduePrincipalOutstanding() As Double
        Get
            Return Me.varOverduePrincipalOutstanding
        End Get
        Set(ByVal outstanding As Double)
            Me.varOverduePrincipalOutstanding = outstanding
        End Set
    End Property

    Public Property CalculatedOutstanding() As Double
        Get
            Return Me.varCalculatedOutstanding
        End Get
        Set(ByVal outstanding As Double)
            Me.varCalculatedOutstanding = outstanding
        End Set
    End Property

    Public Property ScheduledOutstanding() As Double
        Get
            Return Me.varCalculatedOutstanding
        End Get
        Set(ByVal outstanding As Double)
            Me.varScheduledOutstanding = outstanding
        End Set
    End Property

    Public Property OutstandingDeviation() As Double
        Get
            Return Me.varOutstandingDeviation
        End Get
        Set(ByVal deviation As Double)
            Me.varOutstandingDeviation = deviation
        End Set
    End Property
End Class
