Imports System.Data.Common


Public Class LoanSecurity
    Private db As PrjDataBase
    Private cmd As DbCommand

    Private slNo As Integer
    Private loan As Loan
    Private secType As Integer
    Private secValue As Double
    <VBFixedString(250)> Private secDesc As String

    Public Sub New()
        Me.slNo = -1
        Me.loan = Nothing
        Me.secType = -1
        secValue = -1.0
        secDesc = ""

        db = New PrjDataBase
        cmd = db.MyCommand
    End Sub
    Public Sub New(ByRef loan As Loan, ByVal slNo As Integer, ByVal type As Integer, _
                   ByVal value As Double, ByVal description As String)
        Me.slNo = slNo
        Me.loan = loan
        Me.secType = type
        Me.secValue = value
        Me.secDesc = description

        db = New PrjDataBase
        cmd = db.MyCommand
    End Sub
    Public Function Insert() As Boolean
        Dim sucRpt As Boolean = False

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Insert into tbl_Security (LoanNo, SlNo, Type, Value, Description) " _
                                    & "values ('" + Me.loan.ID + "'," & Me.slNo & "," & Me.secType & "," _
                                    & Me.secValue & ",'" & Me.secDesc & "')"
            sucRpt = cmd.ExecuteNonQuery
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            db.Close()
        End Try

        Return sucRpt
    End Function

    Public Function Update() As Boolean
        Dim sucRpt As Boolean = False

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Update tbl_Security Set type = '" & Me.secType & "', value = '" & Me.secValue _
                                    & "', description = '" & Me.secDesc & "' Where LoanNo = '" & Me.loan.ID _
                                    & "' And SlNo = " & Me.slNo
            sucRpt = cmd.ExecuteNonQuery
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            db.Close()
        End Try

        Return sucRpt
    End Function

    Public Function Delete() As Boolean
        Dim sucRpt As Boolean = False

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Delete From tbl_Security Where LoanNo = '" & Me.loan.ID & "' And SlNo = " & Me.slNo
            sucRpt = cmd.ExecuteNonQuery
        Catch ex As Exception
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
            cmd.CommandText = "Select Count(*) From tbl_Security Where LoanNo = '" & Me.loan.ID & _
                                "' and SLNo = '" & Me.SerialNo & "'"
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

    Public ReadOnly Property ReferenceLoan() As Loan
        Get
            Return Me.loan
        End Get
    End Property
    Public Property SerialNo() As Integer
        Get
            Return Me.slNo
        End Get
        Set(ByVal serial As Integer)
            Me.slNo = serial
        End Set
    End Property

    Public Property Type() As String
        Get
            Return Me.secType
        End Get
        Set(ByVal type As String)
            Me.secType = type
        End Set
    End Property

    Public Property Value() As Double
        Get
            Return Me.secValue
        End Get
        Set(ByVal value As Double)
            Me.secValue = value
        End Set
    End Property

    Public Property Description() As String
        Get
            Return Me.secDesc
        End Get
        Set(ByVal description As String)
            Me.secDesc = description
        End Set
    End Property
End Class
