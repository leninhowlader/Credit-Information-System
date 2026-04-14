Public Class UserLog
    Private pvtUser As User
    Private pvtTask As Task
    Private pvtDatetime As DateTime
    Private pvtDetail As String

    Public Sub New()
        Me.pvtUser = New User()
        Me.pvtTask = New Task()
        Me.pvtDatetime = New DateTime()
        Me.pvtDatetime = ""
    End Sub
    Public Sub New(ByRef user As User, ByRef task As Task, ByVal detail As String)
        Me.pvtUser = user
        Me.pvtTask = task
        Me.pvtDatetime = New DateTime()
        Me.pvtDetail = detail
    End Sub
    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property

    Public Property Task() As Task
        Get
            Return Me.pvtTask
        End Get
        Set(ByVal task As Task)
            Me.pvtTask = task
        End Set
    End Property

    Public Property AccomplishedDatetime() As DateTime
        Get
            Return Me.pvtDatetime
        End Get
        Set(ByVal datetime As DateTime)
            Me.pvtDatetime = datetime
        End Set
    End Property

    Public Property Detail() As String
        Get
            Return Me.pvtDetail
        End Get
        Set(ByVal detail As String)
            Me.pvtDetail = detail
        End Set
    End Property

    Public Function Add() As Boolean
        Return DataReadWrite.Add(Me)
    End Function
End Class
