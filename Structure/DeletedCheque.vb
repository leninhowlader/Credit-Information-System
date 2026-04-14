
Public Structure DeletedCheque
    Private loanId As String
    Private instnumber As Integer

    Public Property LoanNumber() As String
        Get
            Return Me.loanId
        End Get
        Set(ByVal loanId As String)
            Me.loanId = loanId
        End Set
    End Property

    Public Property InstallmentNumber() As Integer
        Get
            Return Me.instnumber
        End Get
        Set(ByVal instnumber As Integer)
            Me.instnumber = instnumber
        End Set
    End Property
End Structure
