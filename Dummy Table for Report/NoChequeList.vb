Public Class NoChequeList
    Private varLoanNo As String
    Private varDuedate As DateTime
    Private varAmount As Double
    Private varBranch As String
    Private varProduct As String
    Private varSerialField As Integer

    Public Property LoanNo() As String
        Get
            Return Me.varLoanNo
        End Get
        Set(ByVal loanNo As String)
            Me.varLoanNo = loanNo
        End Set
    End Property

    Public Property DueDate() As DateTime
        Get
            Return Me.varDuedate
        End Get
        Set(ByVal duedate As DateTime)
            Me.varDuedate = duedate
        End Set
    End Property

    Public Property Amount() As Double
        Get
            Return Me.varAmount
        End Get
        Set(ByVal amount As Double)
            Me.varAmount = amount
        End Set
    End Property

    Public Property Branch() As String
        Get
            Return Me.varBranch
        End Get
        Set(ByVal branch As String)
            Me.varBranch = branch
        End Set
    End Property

    Public Property Product() As String
        Get
            Return Me.varProduct
        End Get
        Set(ByVal product As String)
            Me.varProduct = product
        End Set
    End Property

    Public Property SerialField() As Integer
        Get
            Return Me.varSerialField
        End Get
        Set(ByVal serialField As Integer)
            Me.varSerialField = serialField
        End Set
    End Property
End Class
