Public Class Followup
    Private varLoan As Loan
    Private varFollowupId As String
    Private varSerial As Integer
    Private varType As String
    Private varContactDate As DateTime
    Private varContactMode As String
    Private varContactWith As String
    Private varReceiverName As String
    Private varRelationWithBorrower As String
    Private varDiscussionWithBorrower As String
    Private varOutcome As String
    Private varOtherOutcome As String
    Private varOutcomeId As String
    Private varPromiseDate As DateTime
    Private varContactBy As User

    Public Sub New(ByRef loan As Loan, ByRef user As User)
        Me.varLoan = loan
    End Sub

    Private Property [Type]() As String
        Get
            Return Me.varType
        End Get
        Set(ByVal [type] As String)
            Me.varType = [type]
        End Set
    End Property

    Private Property DataOfContact() As DateTime
        Get
            Return Me.varContactDate
        End Get
        Set(ByVal [date] As DateTime)
            Me.varContactDate = [date]
        End Set
    End Property

    Private Property ModeOfContact() As String
        Get
            Return Me.varContactMode
        End Get
        Set(ByVal mode As String)
            Me.varContactMode = mode
        End Set
    End Property

    Private Property ContactWith() As String
        Get
            Return Me.varContactWith
        End Get
        Set(ByVal contactWith As String)
            Me.varContactWith = contactWith
        End Set
    End Property

    Private Property ReceiverName() As String
        Get
            Return Me.varReceiverName
        End Get
        Set(ByVal name As String)
            Me.varReceiverName = name
        End Set
    End Property

    Private Property RelationWithBorrower() As String
        Get
            Return Me.varRelationWithBorrower
        End Get
        Set(ByVal relation As String)
            Me.varRelationWithBorrower = relation
        End Set
    End Property

    Private Property Outcome() As String
        Get
            Return Me.varOutcome
        End Get
        Set(ByVal outcome As String)
            Me.varOutcome = outcome
        End Set
    End Property

    Private Property OtherOutcome() As String
        Get
            Return Me.varOtherOutcome
        End Get
        Set(ByVal outcome As String)
            Me.varOtherOutcome = outcome
        End Set
    End Property

    Private Property PromiseDate() As DateTime
        Get
            Return Me.varPromiseDate
        End Get
        Set(ByVal promiseDate As DateTime)
            Me.varPromiseDate = promiseDate
        End Set
    End Property

End Class
