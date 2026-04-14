Public Class OverdueDetails
    Private varOverdueDate As DateTime
    Private varState As String
    Private varOverdueType As String
    Private varOverdueAmount As Double

    Public Property OverdueDate() As DateTime
        Get
            Return Me.varOverdueDate
        End Get
        Set(ByVal [date] As DateTime)
            Me.varOverdueDate = [date]
        End Set
    End Property

    Public Property State() As String
        Get
            Return Me.varState
        End Get
        Set(ByVal state As String)
            Me.varState = state
        End Set
    End Property

    Public Property OverdueType() As String
        Get
            Return Me.varOverdueType
        End Get
        Set(ByVal [type] As String)
            Me.varOverdueType = type
        End Set
    End Property

    Public Property Amount() As Double
        Get
            Return Me.varOverdueAmount
        End Get
        Set(ByVal amount As Double)
            Me.varOverdueAmount = amount
        End Set
    End Property
End Class
