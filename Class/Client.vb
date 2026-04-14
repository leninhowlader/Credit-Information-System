Imports System.Data.Common

Public MustInherit Class Client
    Public db As PrjDataBase
    Public cmd As DbCommand

    Public Sub New()
        db = New PrjDataBase
        cmd = db.MyCommand
    End Sub

    Public MustOverride Property ID() As String
    Public MustOverride Property Name() As Name
    Public MustOverride Property Address() As Address
    Public MustOverride Property AdditionalAddress() As Address
    Public MustOverride Property Phone() As String
    Public MustOverride Property AlternativePhone() As String
    Public MustOverride Property Email() As String

    Public MustOverride Function Update() As Boolean
    Public MustOverride Function Insert() As Boolean
    Public MustOverride Function Delete() As Boolean
    Public MustOverride Function Build(ByVal id As String) As Boolean
    Public MustOverride Function Search(Optional ByVal searchKey As String = "", Optional ByVal searchOption As String = "") As DataTable
    Public MustOverride Function Exist() As Boolean
End Class
