Imports System.Data.SqlClient
Imports System.Data.Common

<Serializable()> Public Class MicrosoftSQLServer
    Inherits DatabaseClass

    Private Shared pvtServerName As String
    Private Shared pvtDatabaseName As String
    Private Shared pvtUserId As String
    Private Shared pvtPassword As String

    Private Shared pvtConnection As SqlConnection
    Private Shared pvtCommand As SqlCommand
    Private Shared pvtConnectionString As String

    Public Sub New()
        MicrosoftSQLServer.pvtServerName = ""
        MicrosoftSQLServer.pvtDatabaseName = ""
        MicrosoftSQLServer.pvtUserId = ""
        MicrosoftSQLServer.pvtPassword = ""

        MicrosoftSQLServer.pvtConnection = New SqlConnection
        MicrosoftSQLServer.pvtCommand = New SqlCommand
        MicrosoftSQLServer.pvtConnectionString = ""
    End Sub

    Public Sub New(ByVal serverName As String, ByVal databaseName As String, ByVal userId As String, ByVal password As String)
        MicrosoftSQLServer.pvtConnection = New SqlConnection
        MicrosoftSQLServer.pvtConnection.ConnectionString = MicrosoftSQLServer.pvtConnectionString
        MicrosoftSQLServer.pvtCommand = New SqlCommand

        If serverName <> "" AndAlso databaseName <> "" AndAlso userId <> "" AndAlso password <> "" Then
            MicrosoftSQLServer.pvtServerName = serverName
            MicrosoftSQLServer.pvtDatabaseName = databaseName
            MicrosoftSQLServer.pvtUserId = userId
            MicrosoftSQLServer.pvtPassword = password

            MicrosoftSQLServer.pvtConnectionString = GenerateConnectionSqlString(serverName, databaseName, userId, password)

        Else
            MicrosoftSQLServer.pvtServerName = ""
            MicrosoftSQLServer.pvtDatabaseName = ""
            MicrosoftSQLServer.pvtUserId = ""
            MicrosoftSQLServer.pvtPassword = ""

            MicrosoftSQLServer.pvtConnectionString = ""
        End If
    End Sub

    Private Overloads Function GenerateConnectionSqlString(ByVal serverName As String, ByVal databaseName As String, _
                                                           ByVal userId As String, ByVal password As String) As String
        Dim conStr As String = ""

        If MicrosoftSQLServer.pvtConnectionString = "" Then
            conStr = "Data Source=" & MicrosoftSQLServer.pvtServerName & ";Initial Catalog=" & MicrosoftSQLServer.pvtDatabaseName _
                                            & ";User ID=" & MicrosoftSQLServer.pvtUserId & ";password=" & MicrosoftSQLServer.pvtPassword & ";"
        Else
            conStr = MicrosoftSQLServer.pvtConnectionString
        End If

        Return conStr
    End Function
    Private Overloads Function GenerateConnectionSqlString() As String
        Dim conStr As String = ""

        If MicrosoftSQLServer.pvtServerName <> "" AndAlso MicrosoftSQLServer.pvtDatabaseName <> "" _
                        AndAlso MicrosoftSQLServer.pvtUserId <> "" AndAlso MicrosoftSQLServer.pvtPassword <> "" Then
            conStr = "Data Source=" & MicrosoftSQLServer.pvtServerName & ";Initial Catalog=" & MicrosoftSQLServer.pvtDatabaseName _
                                            & ";User ID=" & MicrosoftSQLServer.pvtUserId & ";password=" & MicrosoftSQLServer.pvtPassword & ";"
        End If

        Return conStr
    End Function

    'Private Overloads Function GenerateConnectionSqlString() As String
    '    Dim sqlStr As String = ""

    '    If (svrName = "" Or dbName = "" Or userID = "" Or psWord = "") Then
    '        'if no data is supplied by the user, data has to be retrieved form the stored encrypted file
    '        Dim FRead As System.IO.StreamReader

    '        Try
    '            FRead = IO.File.OpenText(My.Application.Info.DirectoryPath + "\Database.zkm")
    '        Catch ex As Exception
    '            'MsgBox("File not found!")
    '            Return sqlStr
    '            Exit Function
    '        End Try

    '        Dim DBInfo As String() = {"", "", "", ""}
    '        Static EncryptPass As String = "probesh chabi"
    '        Dim wrapper As New Encryption(EncryptPass)

    '        ' DecryptData throws if the wrong password is used.
    '        Dim i As Integer = 0
    '        Try
    '            While FRead.Peek <> -1
    '                Dim plainText As String = ""
    '                Try
    '                    plainText = wrapper.DecryptData(FRead.ReadLine())
    '                Catch ex As Exception
    '                    'MsgBox(ex.Message)
    '                End Try
    '                DBInfo(i) = plainText
    '                i = i + 1
    '            End While
    '        Catch ex As System.Security.Cryptography.CryptographicException
    '            'MsgBox("The data could not be decrypted with the password.")
    '        End Try
    '        ServerName() = DBInfo(0)
    '        DatabaseName() = DBInfo(1)
    '        UserName() = DBInfo(2)
    '        Password() = DBInfo(3)

    '        sqlStr = "Data Source=" + DBInfo(0) + ";Initial Catalog=" + DBInfo(1) _
    '                            + ";User ID=" + DBInfo(2) + ";password=" + DBInfo(3) + ";"
    '    Else
    '        sqlStr = "Data Source=" + svrName + ";Initial Catalog=" + dbName + ";User ID=" + userID + ";password=" + psWord + ";"
    '    End If
    '    Return sqlStr
    'End Function

    Public Overloads Overrides Function Connect() As Boolean
        Dim sucRpt As Boolean = False
        If MicrosoftSQLServer.pvtConnectionString <> "" Then
            If MicrosoftSQLServer.pvtConnection.State <> ConnectionState.Open Then
                Try
                    MicrosoftSQLServer.pvtConnection.ConnectionString = MicrosoftSQLServer.pvtConnectionString
                    MicrosoftSQLServer.pvtConnection.Open()
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            End If
            If MicrosoftSQLServer.pvtConnection.State = ConnectionState.Open Then sucRpt = True
        Else
            If GenerateConnectionSqlString() <> "" Then
                sucRpt = Me.Connect()
            End If
        End If

        Return sucRpt
    End Function

    'Public Overloads Function Connect(ByVal SrvNm As String, ByVal DBNm As String, ByVal UId As String, ByVal Pword As String) As Boolean
    '    Dim result As Boolean = False
    '    If Not (svrName = "" Or dbName = "" Or userID = "" Or psWord = "") Then
    '        con.ConnectionString = genSqlStr(SrvNm, DBNm, UId, Pword)
    '    End If
    '    Try
    '        con.Open()
    '        If con.State = ConnectionState.Open Then
    '            result = True
    '        End If
    '    Catch ex As Exception
    '        'MsgBox(ex.Message)
    '    End Try
    '    Return result
    'End Function

    'Public Sub putValues(ByVal SrvNm As String, ByVal DBNm As String, ByVal UId As String, ByVal Pword As String)
    '    If Not (SrvNm = "" Or DBNm = "" Or UId = "" Or Pword = "") Then
    '        ServerName() = SrvNm
    '        DatabaseName() = DBNm
    '        UserName() = UId
    '        Password() = psWord
    '    End If
    'End Sub

    Public Overloads Overrides Function Close(ByVal Destroy As Boolean) As Boolean
        If Destroy Then
            MicrosoftSQLServer.pvtConnection.Close()
            ' not sure which would be more appropriate
            Try
                MicrosoftSQLServer.pvtConnection.Dispose()

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        Else
            MicrosoftSQLServer.pvtConnection.Close()
        End If
    End Function

    Public Overloads Overrides Function Close() As Boolean
        MicrosoftSQLServer.pvtConnection.Close()
    End Function

    Public Overrides Function MyConnection() As DbConnection
        Return MicrosoftSQLServer.pvtConnection 
    End Function

    Public Overloads Overrides Function MyCommand() As DbCommand
        Return MicrosoftSQLServer.pvtCommand
    End Function

    Public Overrides Function MyDataAdapter(ByVal commandString As String, ByRef connection As DbConnection) As DbDataAdapter
        Dim dataAdapter As SqlDataAdapter = New SqlDataAdapter(commandString, connection)
        Return dataAdapter
    End Function
    Public Overloads Overrides Function MyCommand(ByVal commandString As String) As System.Data.Common.DbCommand
        Dim MyCmd As SqlCommand = New SqlCommand(commandString)
        MyCmd.Connection = MicrosoftSQLServer.pvtConnection
        Return MyCmd
    End Function

    Public Overrides Function MyParameter() As System.Data.Common.DbParameter
        Dim parameter As New SqlParameter
        Return parameter
    End Function

    Public Overrides Property ServerName() As String
        Get
            Return pvtServerName
        End Get
        Set(ByVal serverName As String)
            MicrosoftSQLServer.pvtServerName = serverName
            MicrosoftSQLServer.pvtConnectionString = ""
        End Set
    End Property

    Public Overrides Property DatabaseName() As String
        Get
            Return pvtDatabaseName
        End Get
        Set(ByVal databaseName As String)
            MicrosoftSQLServer.pvtDatabaseName = databaseName
            MicrosoftSQLServer.pvtConnectionString = ""
        End Set
    End Property

    Public Overrides Property UserName() As String
        Get
            Return pvtUserId
        End Get
        Set(ByVal userId As String)
            MicrosoftSQLServer.pvtUserId = userId
            MicrosoftSQLServer.pvtConnectionString = ""
        End Set
    End Property

    Public Overrides Property Password() As String
        Get
            Return pvtPassword
        End Get
        Set(ByVal password As String)
            MicrosoftSQLServer.pvtPassword = password
            MicrosoftSQLServer.pvtConnectionString = ""
        End Set
    End Property
End Class
