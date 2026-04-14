
Imports System.Data.SqlClient
Imports System.Data.Common
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared

<Serializable()> Public Class PrjDataBase
    Private Shared databaseObject As DatabaseClass
    Private Shared encryptPassword As String = "probesh chabi"

    Public Sub New()
        If PrjDataBase.databaseObject Is Nothing Then
            Dim dbInfoList As List(Of String) = New List(Of String)
            Dim wrapper As New Encryption(PrjDataBase.encryptPassword)
            Dim FRead As System.IO.StreamReader
            Dim sucRpt As Boolean = True
            Try
                FRead = IO.File.OpenText(My.Application.Info.DirectoryPath + "\Dbinfo.zkm")
                While FRead.Peek <> -1
                    Dim plainText As String = ""
                    Try
                        plainText = wrapper.DecryptData(FRead.ReadLine())
                    Catch ex As Exception
                        sucRpt = False
                        MsgBox("Database informaiton can not be retrieved!" & vbCrLf & _
                           "" & vbCrLf & _
                           "A window will appear within a short time to configure database connection.", MsgBoxStyle.Critical, "Database Connection Failure")
                    End Try
                    dbInfoList.Add(plainText)
                End While
            Catch ex As Exception
                sucRpt = False
                MsgBox("Database informaiton can not be retrieved!" & vbCrLf & _
                                           "" & vbCrLf & _
                                           "A window will appear within a short time to configure database connection.", MsgBoxStyle.Critical, "Database Connection Failure")
            End Try

            If sucRpt Then
                If dbInfoList.Count >= 4 Then
                    Dim serverName As String = dbInfoList.Item(0)
                    Dim databaseName As String = dbInfoList.Item(1)
                    Dim userId As String = dbInfoList.Item(2)
                    Dim password As String = dbInfoList.Item(3)

                    If True Then ' place condition
                        PrjDataBase.databaseObject = New MicrosoftSQLServer(serverName, databaseName, userId, password)
                    End If
                End If
            Else
                If True Then
                    PrjDataBase.databaseObject = New MicrosoftSQLServer()
                End If
                'End
                'Dim conForm As New frmServerConnection
                'conForm.Show()
                'Close()
            End If
        End If
    End Sub
    Public Function Connect() As Boolean
        Return PrjDataBase.databaseObject.Connect
    End Function

    Public Overloads Function MyCommand() As DbCommand
        Return databaseObject.MyCommand()
    End Function

    Public Function MyConnection() As DbConnection
        Return PrjDataBase.databaseObject.MyConnection
    End Function

    Public Overloads Sub Close()
        PrjDataBase.databaseObject.Close()
    End Sub

    Public Overloads Sub Close(ByVal Destroy As Boolean)
        PrjDataBase.databaseObject.Close(Destroy)
    End Sub

    Public Function MyDataAdapter(ByVal commandString As String, ByRef connection As DbConnection) As DbDataAdapter
        Return PrjDataBase.databaseObject.MyDataAdapter(commandString, connection)
    End Function

    Public Overloads Function MyCommand(ByVal commandString As String) As DbCommand
        Return PrjDataBase.databaseObject.MyCommand(commandString)
    End Function

    Public Function MyParameter() As DbParameter
        Return PrjDataBase.databaseObject.MyParameter
    End Function

    Public Shared Property ServerName() As String
        Get
            Return PrjDataBase.databaseObject.ServerName
        End Get
        Set(ByVal serverName As String)
            PrjDataBase.databaseObject.ServerName = serverName
        End Set
    End Property
    Public Shared Property DatabaseName() As String
        Get
            Return PrjDataBase.databaseObject.DatabaseName
        End Get
        Set(ByVal databaseName As String)
            PrjDataBase.databaseObject.DatabaseName = databaseName
        End Set
    End Property

    Public Shared Property UserName() As String
        Get
            Return PrjDataBase.databaseObject.UserName
        End Get
        Set(ByVal userName As String)
            PrjDataBase.databaseObject.UserName = userName
        End Set
    End Property

    Public Shared Property Password() As String
        Get
            Return PrjDataBase.databaseObject.Password
        End Get
        Set(ByVal password As String)
            PrjDataBase.databaseObject.Password = password
        End Set
    End Property

    Public Overloads Shared Sub SetReportDataSource(ByRef report As ReportDocument)
        Dim connInfo As New ConnectionInfo
        With connInfo
            .ServerName = PrjDataBase.databaseObject.ServerName
            .DatabaseName = PrjDataBase.databaseObject.DatabaseName
            .UserID = PrjDataBase.databaseObject.UserName
            .Password = PrjDataBase.databaseObject.Password
        End With

        Dim CrTables As Tables = report.Database.Tables

        For Each CrTable As Table In CrTables
            Dim logOnInfo As TableLogOnInfo = CrTable.LogOnInfo
            logOnInfo.ConnectionInfo = connInfo
            CrTable.ApplyLogOnInfo(logOnInfo)
        Next
    End Sub

    Public Overloads Shared Sub SetReportDataSource(ByRef report As ReportDocument, ByVal tableName As String)
        Dim connInfo As New ConnectionInfo
        With connInfo
            .ServerName = PrjDataBase.databaseObject.ServerName
            .DatabaseName = PrjDataBase.databaseObject.DatabaseName
            .UserID = PrjDataBase.databaseObject.UserName
            .Password = PrjDataBase.databaseObject.Password
        End With

        Dim logOnInfo As TableLogOnInfo = report.Database.Tables(tableName).LogOnInfo
        logOnInfo.ConnectionInfo = connInfo
        report.Database.Tables(tableName).ApplyLogOnInfo(logOnInfo)
    End Sub
End Class

