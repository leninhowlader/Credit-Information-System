Imports System.Data.Common

Public Class ClientAlly
    Private db As PrjDataBase
    Private cmd As DbCommand

    Private pvtAlly As Client
    Private pvtRole As String
    Private pvtIsCompany As Boolean
    Private pvtLoan As Loan

    Public Sub New()
        Me.db = New PrjDataBase
        Me.cmd = Me.db.MyCommand

        Me.pvtAlly = Nothing
        Me.pvtLoan = Nothing
        Me.pvtIsCompany = False
        Me.pvtRole = ""
    End Sub

    Public Sub New(ByRef company As Company, ByVal role As String, ByRef loan As Loan)
        Me.db = New PrjDataBase
        Me.cmd = Me.db.MyCommand

        Me.pvtAlly = company
        Me.pvtRole = role
        Me.pvtIsCompany = True
        Me.pvtLoan = loan
    End Sub

    Public Sub New(ByRef person As Person, ByVal role As String, ByRef loan As Loan)
        Me.db = New PrjDataBase
        Me.cmd = Me.db.MyCommand

        Me.pvtAlly = person
        Me.pvtRole = role
        Me.pvtIsCompany = False
        Me.pvtLoan = loan
    End Sub

    Public Sub New(ByVal id As String, ByVal isCompany As Boolean, _
                   ByVal role As String, ByRef loan As Loan)
        Me.db = New PrjDataBase
        Me.cmd = Me.db.MyCommand

        Me.pvtIsCompany = isCompany
        If Not isCompany Then
            Me.pvtAlly = New Person(id)
        Else
            Me.pvtAlly = New Company(id)
        End If

        Me.pvtRole = role
        Me.pvtLoan = loan
    End Sub

    Public Sub New(ByVal id As String, ByVal isCompany As Boolean, _
                   ByVal role As String, ByVal loanId As String)
        Me.db = New PrjDataBase
        Me.cmd = Me.db.MyCommand

        Me.pvtIsCompany = isCompany
        If isCompany Then
            Me.pvtAlly = New Company(id)
        Else
            Me.pvtAlly = New Person(id)
        End If

        Me.pvtRole = role
        Me.pvtLoan = New Loan(loanId)
    End Sub

    Public Function Insert() As Boolean
        Dim sucRpt As Boolean = True
        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Insert into tbl_CoborrowerGuarantor (LoanNo, AllyID, isCompany, Role) Values " _
                                    & "('" & Me.pvtLoan.ID & "', '" & Me.pvtAlly.ID & "', '" & Me.pvtIsCompany & "', '" _
                                    & Me.pvtRole & "')"
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            sucRpt = False
            MsgBox(ex.Message)
        Finally
            db.Close()
        End Try

        Return sucRpt
    End Function

    Public Function update() As Boolean
        Dim sucRpt As Boolean = True
        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Update tbl_CoborrowerGuarantor Set Role = '" & Me.pvtRole & "', isCompany = '" & Me.pvtIsCompany & "' " _
                                    & "Where AllyID = '" & Me.pvtAlly.ID & "' And LoanNo = '" & Me.pvtLoan.ID & "'"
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
            cmd.CommandText = "Delete From tbl_CoborrowerGuarantor Where AllyID = '" & Me.pvtAlly.ID & "' " _
                                    & "And LoanNo = '" & Me.pvtLoan.ID & "'"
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
        Dim i As Integer = -1

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Select count(*) From tbl_CoborrowerGuarantor Where AllyID = '" & Me.pvtAlly.ID & "'" _
                                & " And LoanNo = '" & Me.pvtLoan.ID & "'"
            i = cmd.ExecuteScalar
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            db.Close()
        End Try

        If i > 0 Then
            Return True
        Else : Return False
        End If
    End Function
    Public ReadOnly Property MySelf() As Client
        Get
            Return Me.pvtAlly
        End Get
    End Property

    Public ReadOnly Property MyLoan() As Loan
        Get
            Return Me.pvtLoan
        End Get
    End Property

    Public ReadOnly Property Role() As String
        Get
            Return Me.pvtRole
        End Get
    End Property

    Public ReadOnly Property IsCompany() As Boolean
        Get
            Return Me.pvtIsCompany
        End Get
    End Property
End Class
