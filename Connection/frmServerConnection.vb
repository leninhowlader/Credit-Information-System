Imports Microsoft.SqlServer
Imports Microsoft.SqlServer.Server
Imports Microsoft.SqlServer.Management
Imports Microsoft.SqlServer.Management.Smo
Imports Microsoft.SqlServer.Management.Common

Public Class frmServerConnection

    Dim Srvr As ServerConnection
    'Dim WithEvents Bk As New Backup
    'Dim WithEvents Rs As New Restore
    Dim Sqr As Server
    Dim Dbs As Microsoft.SqlServer.Management.Smo.Database
    Dim Logged As Boolean

    Private Sub frmServerConnection_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadServersOnNetwork()
    End Sub


    Private Sub LoadDatabases()
        lstData.Items.Clear()
        If Logged Then
            Try
                For Each database As Database In Sqr.Databases
                    lstData.Items.Add(database.Name)
                Next
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub


    Private Sub cmdLogin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdLogin.Click
        If txtUser.Text = "" Then

            MsgBox("Enter SQL server User ID", MsgBoxStyle.Information, "Login")
            txtUser.Focus()
        Else

            If Logged Then
                Srvr.Disconnect()
                Sqr = Nothing
                Srvr = Nothing
                Logged = False
                cmdLogin.Text = "Login"
            Else
                Srvr = New ServerConnection()
                Srvr.LoginSecure = False
                Srvr.ServerInstance = comServer.Text
                Srvr.Login = txtUser.Text
                Srvr.Password = txtPassword.Text
                Try
                    Srvr.Connect()
                    Sqr = New Server(Srvr)
                    Logged = True
                    cmdLogin.Text = "Logout"
                Catch Ex As SystemException
                    MsgBox(Ex.Message)
                End Try
            End If
            txtPassword.ReadOnly = Logged
            txtUser.ReadOnly = Logged
            comServer.Enabled = Not Logged
            LoadDatabases()
        End If
    End Sub


    Private Sub LoadServersOnNetwork()
        If comServer.Items.Count = 0 Then
            Dim dataTable = SmoApplication.EnumAvailableSqlServers(False)
            comServer.ValueMember = "Name"
            comServer.DataSource = dataTable
        End If
    End Sub

    Private Sub SaveEncodedData(ByVal plainText() As String)
        Dim password As String = "probesh chabi"
        Dim FWrite As System.IO.StreamWriter = IO.File.CreateText(My.Application.Info.DirectoryPath + "\dbinfo.zkm")

        For Each txtObjects As String In plainText
            Dim wrapper As New Encryption(password)
            Dim cipherText As String = wrapper.EncryptData(txtObjects)
            FWrite.WriteLine(cipherText)
        Next
        FWrite.Close()
        MsgBox("Database informaiton has been set successfully! Please restart the program.")
        'frmLogin.Show()
        Close()
    End Sub

    Private Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click
        Dim Str() As String = {"", "", "", ""}
        Str(0) = comServer.Text
        Str(1) = lstData.Text
        Str(2) = txtUser.Text
        Str(3) = txtPassword.Text

        Call SaveEncodedData(Str)


    End Sub

    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
        End
    End Sub
End Class