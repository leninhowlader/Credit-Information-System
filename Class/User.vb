Public Class User
    Private pvtSessionId As Int64
    Private pvtUserId As String
    Private pvtUserName As String
    Private pvtPassword As String
    Private pvtUserType As String
    Private pvtDepartment As String
    Private pvtManagerId As String
    Private pvtTaskList As List(Of UserTask)

    Public Sub New()
        Me.pvtSessionId = -1
        Me.pvtUserId = ""
        Me.pvtUserName = ""
        Me.Password = ""
        Me.pvtUserType = ""

        pvtTaskList = New List(Of UserTask)
    End Sub

    Public Sub New(ByVal userId As String)
        Me.pvtSessionId = -1
        Me.pvtUserId = userId
        Me.pvtUserName = ""
        Me.Password = ""
        Me.pvtUserType = ""
    End Sub

    Public Sub New(ByVal userId As String, ByVal userName As String, ByVal password As String, ByVal userType As String)
        Me.pvtSessionId = -1
        Me.pvtUserId = userId
        Me.pvtUserName = userName
        Me.Password = password
        Me.pvtUserType = userType
    End Sub

    Public Property SessionId() As Int64
        Get
            Return Me.pvtSessionId
        End Get
        Set(ByVal id As Int64)
            Me.pvtSessionId = id
        End Set
    End Property

    Public ReadOnly Property UserId() As String
        Get
            Return Me.pvtUserId
        End Get
    End Property

    Public Property UserName() As String
        Get
            Return Me.pvtUserName
        End Get
        Set(ByVal name As String)
            Me.pvtUserName = name
        End Set
    End Property

    Public Property Password() As String
        Get
            Dim wrapper As New Encryption(My.Application.StringType)
            Return wrapper.DecryptData(Me.pvtPassword)
        End Get
        Set(ByVal password As String)
            Dim wrapper As New Encryption(My.Application.StringType)
            Me.pvtPassword = wrapper.EncryptData(password)
        End Set
    End Property

    Public Property UserType() As String
        Get
            Return Me.pvtUserType
        End Get
        Set(ByVal type As String)
            Me.pvtUserType = type
        End Set
    End Property

    Public Property Department() As String
        Get
            Return Me.pvtDepartment
        End Get
        Set(ByVal department As String)
            Me.pvtDepartment = department
        End Set
    End Property

    Public Property Manager() As String
        Get
            Return Me.pvtManagerId
        End Get
        Set(ByVal manager As String)
            Me.pvtManagerId = manager
        End Set
    End Property
    Public Property ListOfTaskPermitted() As List(Of UserTask)
        Get
            Return Me.pvtTaskList
        End Get
        Set(ByVal list As List(Of UserTask))
            Me.pvtTaskList = list
        End Set
    End Property

    Public Shared Function UserExclusivityTest(ByVal userId As String) As Boolean
        Dim rpt As Boolean = False
        If DataReadWrite.UserExclusivityTest(userId) = 0 Then
            rpt = True
        End If

        Return rpt
    End Function

    Public Shared Function Remove(ByRef user As User) As Boolean
        Return DataReadWrite.Remove(user)
    End Function

    Public Function Assemble() As Boolean
        Return DataReadWrite.Assemble(Me)
    End Function

    Public Function Add() As Boolean
        Return DataReadWrite.Add(Me)
    End Function

    Public Sub GenereateTasklist()
        Me.pvtTaskList = DataReadWrite.TaskList(Me)
    End Sub

    Public Overloads Function GetTask(ByVal taskName As String) As Task
        Dim rsltTask As Task = New Task()

        For Each usertask As UserTask In Me.pvtTaskList
            If usertask.Task.TaskName = taskName Then
                rsltTask = usertask.Task
                Exit For
            End If
        Next
        Return rsltTask
    End Function

    Public Overloads Function GetTask(ByVal taskId As Integer) As Task
        Dim rsltTask As Task = New Task()
        For Each usertask As UserTask In Me.pvtTaskList
            If usertask.Task.TaskId = taskId Then
                rsltTask = usertask.Task
                Exit For
            End If
        Next
        Return rsltTask
    End Function

    Public Overloads Function IsPermitted(ByVal taskName As String) As Boolean
        Dim rslt As Boolean = False
        For Each usertask As UserTask In Me.pvtTaskList
            If usertask.Task.TaskName = taskName Then
                rslt = True
                Exit For
            End If
        Next
        Return rslt
    End Function

    Public Overloads Function IsPermitted(ByVal taskId As Integer) As Boolean
        Dim rslt As Boolean = False
        For Each usertask As UserTask In Me.pvtTaskList
            If usertask.Task.TaskId = taskId Then
                rslt = True
                Exit For
            End If
        Next
        Return rslt
    End Function
End Class
