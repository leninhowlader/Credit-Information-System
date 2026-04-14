Imports System.Data.SqlClient

Public Class Task
    Private pvtId As Integer
    Private pvtName As String
    Private pvtDescription As String

    'Public Shared listOfTask As List(Of Task)

    Public Sub New()
        Me.pvtId = -1
        Me.pvtName = ""
        Me.pvtDescription = ""
        'Task.listOfTask = New List(Of Task)
    End Sub

    Public Sub New(ByVal id As Integer, ByVal name As String)
        Me.pvtId = id
        Me.pvtName = name
        Me.pvtDescription = ""
        'Task.listOfTask = New List(Of Task)
    End Sub

    Public Sub New(ByVal id As Integer, ByVal name As String, ByVal description As String)
        Me.pvtId = id
        Me.pvtName = name
        Me.pvtDescription = description
        'Task.listOfTask = New List(Of Task)
    End Sub

    Public Property TaskId() As Integer
        Get
            Return Me.pvtId
        End Get
        Set(ByVal id As Integer)
            Me.pvtId = id
        End Set
    End Property

    Public Property TaskName() As String
        Get
            Return Me.pvtName
        End Get
        Set(ByVal name As String)
            Me.pvtName = name
        End Set
    End Property

    Public Property Description() As String
        Get
            Return Me.pvtDescription
        End Get
        Set(ByVal description As String)
            Me.pvtDescription = description
        End Set
    End Property
End Class
