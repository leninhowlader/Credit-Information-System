Public Class ContactList
    Private varLoanNo As String
    Private varClientName As String
    Private varRole As String
    Private varPhoneNumber As String

    Public Property LoanNo() As String
        Get
            Return Me.varLoanNo
        End Get
        Set(ByVal loanNo As String)
            Me.varLoanNo = loanNo
        End Set
    End Property

    Public Property ClientName() As String
        Get
            Return Me.varClientName
        End Get
        Set(ByVal name As String)
            Me.varClientName = name
        End Set
    End Property

    Public Property [Role]() As String
        Get
            Return Me.varRole
        End Get
        Set(ByVal role As String)
            Me.varRole = role
        End Set
    End Property

    Public Property PhoneNumber() As String
        Get
            Return Me.varPhoneNumber
        End Get
        Set(ByVal phoneNumber As String)
            Me.varPhoneNumber = phoneNumber
        End Set
    End Property
End Class
