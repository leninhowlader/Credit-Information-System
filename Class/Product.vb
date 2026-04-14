Imports System.Data.Common

<Serializable()> Public MustInherit Class Product
    Public db As PrjDataBase
    Public cmd As DbCommand

    Public Sub New()
        Me.db = New PrjDataBase
        Me.cmd = Me.db.MyCommand
    End Sub
    Public MustOverride Property ID() As String
    Public MustOverride Function Update() As Boolean
    Public MustOverride Function Add() As Boolean
    Public MustOverride Function Delete() As Boolean
    Public MustOverride Function Build(ByVal id As String) As Boolean
    Public MustOverride Function Search(Optional ByVal searchKey As String = "", Optional ByVal searchOption As String = "") As DataTable
End Class
