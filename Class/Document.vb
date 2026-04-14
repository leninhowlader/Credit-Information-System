Imports System.Data.Common

Public Class Document
    Private db As PrjDataBase
    Private cmd As DbCommand

    Private person As Person
    Private slno As Integer
    <VBFixedString(30)> Private docType As String
    <VBFixedString(20)> Private docNumber As String
    <VBFixedString(50)> Private issueOrg As String
    Private issueDate As DateTime
    <VBFixedString(2)> Private issueCountryCode As String

    Public Sub New()
        db = New PrjDataBase
        cmd = db.MyCommand

        Me.person = Nothing
        Me.slno = -1
        Me.docType = ""
        Me.docNumber = ""
        Me.issueDate = New DateTime
        Me.issueOrg = ""
        Me.issueCountryCode = ""
    End Sub

    Public Sub New(ByRef person As Person, ByVal slno As Integer, ByVal docType As String, _
                   ByVal docNumber As String, ByVal issueDate As DateTime, ByVal issueOrg As String, _
                   ByVal issueCountryCode As String)

        db = New PrjDataBase
        cmd = db.MyCommand

        Me.person = person
        Me.slno = slno
        Me.docType = docType
        Me.docNumber = docNumber
        Me.issueDate = issueDate
        Me.issueOrg = issueOrg
        Me.issueCountryCode = issueCountryCode
    End Sub

    Public Function Insert() As Boolean
        Dim i As Integer = -1

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Insert into tbl_Document(PersonID, SLNo, DocType, DocNumber, IssueDate, IssueOrg, IssuingCountryCode)" _
                                        & " values('" & Me.person.ID & "','" & Me.slno & "','" & Me.docType _
                                        & "','" & Me.docNumber & "','" & Me.issueDate & "','" & Me.issueOrg _
                                        & "','" & Me.issueCountryCode & "')"
            i = cmd.ExecuteNonQuery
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

    Public Function Delete() As Boolean
        Dim i As Integer = -1

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Delete From tbl_Document Where PersonID " & Me.person.ID & "And SLNo = " & Me.slno
            i = cmd.ExecuteNonQuery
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

    Public Function Update(Optional ByVal slno As Integer = -1) As Boolean
        Dim i As Integer = -1
        Dim cmdText As String = ""
        If slno > 0 Then
            cmdText = "Update tbl_Document Set DocType = '" & Me.docType & "', DocNumber = '" & Me.docNumber & "', " _
                                    & "IssueDate = '" & Me.issueDate & "', IssueOrg = '" & Me.issueOrg _
                                    & "', IssuingCountryCode = '" & Me.issueCountryCode & "', SLNo =" & slno _
                                    & " Where PersonID = '" & Me.person.ID & "' And SLNo = " & Me.slno

        Else : cmdText = "Update tbl_Document Set DocType = '" & Me.docType & "', DocNumber = '" & Me.docNumber & "', " _
                                    & "IssueDate = '" & Me.issueDate & "', IssueOrg = '" & Me.issueOrg _
                                    & "', IssuingCountryCode = '" & Me.issueCountryCode & "' " _
                                    & "Where PersonID = '" & Me.person.ID & "' And SLNo = " & Me.slno
        End If

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = cmdText
            i = cmd.ExecuteNonQuery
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

    Public Function Exist() As Boolean
        Dim i As Integer = -1

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Select count(slno) From tbl_Document Where PersonID = '" _
                                    & Me.person.ID & "' And SLNo = " & Me.slno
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

    Public Property SerialNumber() As Integer
        Get
            Return Me.slno
        End Get
        Set(ByVal serialNumber As Integer)
            Me.slno = serialNumber
        End Set
    End Property

    Public Property Number() As String
        Get
            Return Me.docNumber
        End Get
        Set(ByVal docNumber As String)
            Me.docNumber = docNumber
        End Set
    End Property

    Public Property [Date]() As DateTime
        Get
            Return Me.issueDate
        End Get
        Set(ByVal [date] As DateTime)
            Me.issueDate = [date]
        End Set
    End Property

    Public Property Organization() As String
        Get
            Return Me.issueOrg
        End Get
        Set(ByVal organization As String)
            Me.issueOrg = organization
        End Set
    End Property

    Public Property Type() As String
        Get
            Return Me.docType
        End Get
        Set(ByVal docType As String)
            Me.docType = docType
        End Set
    End Property

    Public Property Country() As String
        Get
            Return Me.issueCountryCode
        End Get
        Set(ByVal countryCode As String)
            Me.issueCountryCode = countryCode
        End Set
    End Property
End Class
