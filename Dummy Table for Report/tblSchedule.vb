Public Class tblSchedule
    Private inst As Integer = -1
    Private dDate As DateTime = New DateTime
    Private pAmount As Double = -1.0
    Private iAmount As Double = -1.0
    Private iSize As Double = -1.0
    Private pOutstanding As Double = -1.0

    Public Property SLNo() As Integer
        Get
            Return Me.inst
        End Get
        Set(ByVal inst As Integer)
            Me.inst = inst
        End Set
    End Property

    Public Property Principal() As Double
        Get
            Return Me.pAmount
        End Get
        Set(ByVal pAmount As Double)
            Me.pAmount = pAmount
        End Set
    End Property

    Public Property Interest() As Double
        Get
            Return Me.iAmount
        End Get
        Set(ByVal iAmount As Double)
            Me.iAmount = iAmount
        End Set
    End Property

    Public Property Installment() As Double
        Get
            Return Me.iSize
        End Get
        Set(ByVal iSize As Double)
            Me.iSize = iSize
        End Set
    End Property

    Public Property Outstanding() As Double
        Get
            Return pOutstanding
        End Get
        Set(ByVal pOutstanding As Double)
            Me.pOutstanding = pOutstanding
        End Set
    End Property

    Public Property Due_Date() As DateTime
        Get
            Return Me.dDate
        End Get
        Set(ByVal dDate As DateTime)
            Me.dDate = dDate
        End Set
    End Property

End Class
