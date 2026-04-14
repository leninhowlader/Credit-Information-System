Public Class ScheduleAdjustment
    Private varLoan As Loan
    Private varAdjType As Integer
    Private varMode As String
    Private varTokenId As String
    Private varDate As Date
    Private varAmount As Double

    Public Sub New()
        Me.varLoan = New Loan()
        Me.varAdjType = -1
        Me.varMode = ""
        Me.varTokenId = ""
        Me.varDate = New DateTime
        Me.varAmount = -1.0
    End Sub

    Public Sub SetRefLoan(ByRef loan As Loan)
        Me.varLoan = loan
    End Sub

    Public Function GetRefLoan() As Loan
        Return Me.varLoan
    End Function

    Public Property AdjustmentType() As Integer
        Get
            Return Me.varAdjType
        End Get
        Set(ByVal type As Integer)
            Me.varAdjType = type
        End Set
    End Property

    Public Property mode() As String
        Get
            Return Me.varMode
        End Get
        Set(ByVal mode As String)
            Me.varMode = mode
        End Set
    End Property

    Public Property TokenId() As String
        Get
            Return Me.varTokenId
        End Get
        Set(ByVal tokenId As String)
            Me.varTokenId = tokenId
        End Set
    End Property

    Public Property [Date]() As DateTime
        Get
            Return Me.varDate
        End Get
        Set(ByVal [date] As DateTime)
            Me.varDate = [date]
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
End Class
