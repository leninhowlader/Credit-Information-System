Public Class UserTask
    Private pvtTask As Task
    Private pvtPermitedDate As DateTime
    Private pvtCanForward As Boolean

    Public Sub New()
        Me.pvtTask = New Task
        Me.pvtPermitedDate = New DateTime()
        Me.pvtCanForward = False
    End Sub

    Public Sub New(ByRef task As Task, ByVal permitDate As DateTime, ByVal canForward As Boolean)
        Me.pvtTask = task
        Me.pvtPermitedDate = permitDate
        Me.pvtCanForward = canForward
    End Sub

    Public Property Task() As Task
        Get
            Return Me.pvtTask
        End Get
        Set(ByVal task As Task)
            Me.pvtTask = task
        End Set
    End Property

    Public Property PermitDate() As DateTime
        Get
            Return Me.pvtPermitedDate
        End Get
        Set(ByVal permitDate As DateTime)
            Me.pvtPermitedDate = permitDate
        End Set
    End Property

    Public Property CanForward() As Boolean
        Get
            Return Me.pvtCanForward
        End Get
        Set(ByVal canForward As Boolean)
            Me.pvtCanForward = canForward
        End Set
    End Property
End Class
