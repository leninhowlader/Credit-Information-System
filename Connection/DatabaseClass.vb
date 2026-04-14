Imports System.Data.Common

<Serializable()> Public MustInherit Class DatabaseClass

    Public MustOverride Function Connect() As Boolean
    Public MustOverride Overloads Function Close() As Boolean
    Public MustOverride Overloads Function Close(ByVal destroy As Boolean) As Boolean
    Public MustOverride Overloads Function MyCommand() As DbCommand
    Public MustOverride Function MyConnection() As DbConnection
    Public MustOverride Function MyDataAdapter(ByVal commandString As String, ByRef connection As DbConnection) As DbDataAdapter
    Public MustOverride Overloads Function MyCommand(ByVal commandString As String) As DbCommand
    Public MustOverride Function MyParameter() As DbParameter
    Public MustOverride Property ServerName() As String
    Public MustOverride Property DatabaseName() As String
    Public MustOverride Property UserName() As String
    Public MustOverride Property Password() As String
End Class
