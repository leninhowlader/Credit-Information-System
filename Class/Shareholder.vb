Imports System.Data.Common

Public Class Shareholder
    Private db As PrjDataBase
    Private cmd As DbCommand

    Private shareholder As Client
    Private role As Integer
    Private isCompany As Boolean
    Private company As Company

    Public Sub New()
        Me.shareholder = Nothing
        Me.role = ""
        Me.isCompany = False
        Me.company = Nothing

        Me.db = New PrjDataBase
        Me.cmd = Me.db.MyCommand
    End Sub

    Public Sub New(ByRef company As Company, ByRef shareholder As Person, ByVal role As Integer)
        Me.shareholder = shareholder
        Me.role = role
        Me.isCompany = False
        Me.company = company

        Me.db = New PrjDataBase
        Me.cmd = Me.db.MyCommand
    End Sub

    Public Sub New(ByRef company As Company, ByRef shareholder As Company, ByVal role As Integer)
        Me.shareholder = shareholder
        Me.role = role
        Me.isCompany = True
        Me.company = company

        Me.db = New PrjDataBase
        Me.cmd = Me.db.MyCommand
    End Sub

    'Public Sub New(ByRef company As Company, ByRef shareholder As Client, ByVal isCompany As Boolean, ByVal role As Integer)
    '    Me.shareholder = shareholder
    '    Me.role = role
    '    Me.isCompany = True
    '    Me.company = company
    'End Sub

    Public Sub New(ByRef company As Company, ByVal id As String, ByVal isCompany As Boolean, ByVal role As Integer)
        Dim shareholder As Client

        If isCompany Then
            shareholder = New Company(id)
        Else
            shareholder = New Person(id)
        End If

        Me.company = company
        Me.shareholder = shareholder
        Me.role = role
        Me.isCompany = isCompany

        Me.db = New PrjDataBase
        Me.cmd = Me.db.MyCommand
    End Sub

    Public ReadOnly Property MyCompany() As Company
        Get
            Return Me.company
        End Get
    End Property

    Public ReadOnly Property MySelf() As Client
        Get
            Return Me.shareholder
        End Get
    End Property

    Public ReadOnly Property amICompany()
        Get
            Return Me.isCompany
        End Get
    End Property

    Public ReadOnly Property MyRole()
        Get
            Return Me.role
        End Get
    End Property

    Public Function Insert() As Boolean
        Dim sucRpt As Boolean = True

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Insert Into  tbl_Shareholder (CompanyID, ShareHolderID, Role, IsCompany) " _
                                & "Values ('" & company.ID & "', '" & Me.shareholder.ID & "', '" & Me.role & "','" _
                                & Me.isCompany & "')"
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            sucRpt = False
            MsgBox(ex.Message)
        Finally
            db.Close()
        End Try

        Return sucRpt
    End Function

    Public Function Update() As Boolean
        Dim sucRpt As Boolean = True

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Update tbl_Shareholder Set Role = '" & Me.role & "', IsCompany = '" & Me.isCompany _
                                & "' Where CompanyID = '" & Me.company.ID & "' And ShareholderID = '" & Me.shareholder.ID & "'"
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            sucRpt = False
            MsgBox(ex.Message)
        Finally
            db.Close()
        End Try

        Return sucRpt
    End Function

    Public Function Delete() As Boolean
        Dim sucRpt As Boolean = True

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Delete From tbl_Shareholder Where CompanyID = '" & Me.company.ID & "' " _
                                & "And ShareholderID = '" & Me.shareholder.ID & "'"
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            sucRpt = False
            MsgBox(ex.Message)
        Finally
            db.Close()
        End Try

        Return sucRpt
    End Function

    Public Function Exist() As Boolean
        Dim record As Integer = -1

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Select count(ShareholderID) From tbl_Shareholder Where CompanyID = '" & Me.company.ID & "' " _
                                & "And ShareholderID = '" & Me.shareholder.ID & "'"
            record = cmd.ExecuteScalar
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            db.Close()
        End Try

        If record > 0 Then
            Return True
        Else : Return False
        End If
    End Function

    Public Sub Suicide()
        ' Kill MySelf
    End Sub
End Class
