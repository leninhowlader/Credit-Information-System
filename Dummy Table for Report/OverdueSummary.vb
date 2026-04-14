Public Class OverdueSummary
    Private varLoanNo As String
    Private varCustomerId As String
    Private varCustomerName As String
    Private varOverdueNumber As Int32
    Private varOverdueAmount As Double
    Private varProductName As String
    Private varBranchName As String

    Public Property LoanNo() As String
        Get
            Return Me.varLoanNo
        End Get
        Set(ByVal loanno As String)
            Me.varLoanNo = loanno
        End Set
    End Property

    Public Property CustomerId() As String
        Get
            Return Me.varCustomerId
        End Get
        Set(ByVal id As String)
            Me.varCustomerId = id
        End Set
    End Property

    Public Property CustomerName() As String
        Get
            Return Me.varCustomerName
        End Get
        Set(ByVal name As String)
            Me.varCustomerName = name
        End Set
    End Property

    Public Property OverdueNumber() As Int32
        Get
            Return Me.varOverdueNumber
        End Get
        Set(ByVal number As Int32)
            Me.varOverdueNumber = number
        End Set
    End Property

    Public Property OverdueAmount() As Double
        Get
            Return Me.varOverdueAmount
        End Get
        Set(ByVal amount As Double)
            Me.varOverdueAmount = amount
        End Set
    End Property

    Public Property ProductName() As String
        Get
            Return Me.varProductName
        End Get
        Set(ByVal productName As String)
            Me.varProductName = productName
        End Set
    End Property

    Public Property BranchName() As String
        Get
            Return Me.varBranchName
        End Get
        Set(ByVal branchName As String)
            Me.varBranchName = branchName
        End Set
    End Property
End Class
