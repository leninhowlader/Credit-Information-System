Imports System.Data.Common

Public Class Project
    Private db As PrjDataBase
    Private cmd As DbCommand

    Private loan As Loan
    Private developer As String
    Private prjName As String
    Public Sub New(ByRef loan As Loan)
        Me.db = New PrjDataBase
        Me.cmd = db.MyCommand
        Me.developer = ""
        Me.prjName = ""
        Me.loan = loan

        Build()
    End Sub

    Public Sub New(ByRef loan As Loan, ByVal developer As String, ByVal prjName As String)
        Me.developer = developer
        Me.prjName = prjName
        Me.loan = loan

        Me.db = New PrjDataBase
        Me.cmd = db.MyCommand
    End Sub

    Public Function Build() As Boolean
        Dim sucRpt As Boolean = True
        Dim dtTable As New DataTable

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Select DeveloperName, ProjectName From tbl_Project Where LoanNo = '" & Me.loan.ID & "'"
            dtTable.Load(cmd.ExecuteReader)
        Catch ex As Exception
            sucRpt = False
            MsgBox(ex.Message)
        Finally
            db.Close()
        End Try

        If dtTable.Rows.Count > 0 Then
            Me.developer = dtTable.Rows(0).Item("DeveloperName")
            Me.prjName = dtTable.Rows(0).Item("ProjectName")
        Else
            Me.developer = ""
            Me.prjName = ""
        End If

        Return sucRpt
    End Function
    Public Function Insert() As Boolean
        Dim sucRpt As Boolean = True
        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Insert into tbl_Project (LoanNo, DeveloperName, ProjectName) values('" _
                                & Me.loan.ID & "', '" & Me.developer & "','" & Me.prjName & "')"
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
            cmd.CommandText = "Update tbl_Project Set DeveloperName = '" & Me.developer & "'" _
                                        & ", ProjectName = '" & Me.prjName & "' Where LoanNo = '" & Me.loan.ID & "'"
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
            cmd.CommandText = "Delete From tbl_Project Where LoanNo = '" & Me.loan.ID & "'"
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
            cmd.CommandText = "Select Count(*) from tbl_Project Where LoanNo = '" & Me.loan.ID & "'"
            i = cmd.ExecuteScalar
        Catch ex As Exception
            i = -1
            MsgBox(ex.Message)
        Finally
            db.Close()
        End Try

        If i > 0 Then
            Return True
        Else : Return False
        End If
    End Function

    Public Property DeveloperName() As String
        Get
            Return Me.developer
        End Get
        Set(ByVal developer As String)
            Me.developer = developer
        End Set
    End Property

    Public Property ProjectName() As String
        Get
            Return Me.prjName
        End Get
        Set(ByVal prjName As String)
            Me.prjName = prjName
        End Set
    End Property

    Public ReadOnly Property MyLoan() As Loan
        Get
            Return Me.loan
        End Get
    End Property
End Class
