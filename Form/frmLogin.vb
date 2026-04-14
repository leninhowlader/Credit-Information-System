Imports System.Data.SqlClient
Imports System.Data.Common

Public Class frmLogin
    Private pvtUser As User
    Private pvtIsFirstTime As Boolean

    Public Sub New()
        InitializeComponent()
        Me.pvtUser = New User()
        Me.pvtIsFirstTime = True
    End Sub

    Public WriteOnly Property IsFirstTime() As Boolean
        Set(ByVal value As Boolean)
            Me.pvtIsFirstTime = value
        End Set
    End Property

    Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOK.Click
        If txtUserId.Text.Trim = "" Then
            MsgBox("User ID is blank! Insert User Id.", MsgBoxStyle.Information, "User Login")
        ElseIf txtPassword.Text.Trim = "" Then
            MsgBox("Password is blank! Insert Password.", MsgBoxStyle.Information, "User Login")
        Else
            Me.pvtUser = New User(txtUserId.Text.Trim)
            Me.pvtUser.Assemble()
            Me.pvtUser.GenereateTasklist()

            If String.Compare(Me.pvtUser.Password, txtPassword.Text.Trim) = 0 Then
                Me.pvtUser.SessionId = DataReadWrite.NewSessionId(Me.pvtUser)
                If Me.pvtUser.SessionId = 0 Then
                    MsgBox("You have already logged in from another session.! You are not permitted to create multiple session.'")
                ElseIf Me.pvtUser.SessionId > 0 Then
                    Dim log As UserLog = New UserLog(Me.pvtUser, Me.pvtUser.getTask("Log in"), "Loged in")
                    If log.Add() Then
                        frmHome.User = Me.pvtUser
                        If Me.pvtIsFirstTime = False Then frmHome.ActivateHome()
                        Me.Hide()
                        frmHome.Show()
                    End If
                End If
            Else
                MsgBox("User id or password is invalid. Try again", MsgBoxStyle.Information, "User Login")
            End If
        End If
    End Sub

    Private Sub txtUserId_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtUserId.KeyPress
        Dim keyascii As Integer = AscW(e.KeyChar)

        If keyascii = 13 Then
            If Trim(txtPassword.Text) = "" Then
                txtPassword.BackColor = Color.White
                txtPassword.Focus()
            Else
                btnOK.Focus()
                cmdOK_Click(sender, e)
            End If
        End If
    End Sub

    Private Sub txtUserId_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtUserId.TextChanged
        If btnOK.Enabled = False Then
            If txtUserId.Text.Trim <> "" And txtPassword.Text.Trim <> "" Then
                btnOK.Enabled = True
            End If
        End If
    End Sub

    Private Sub txtPassword_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPassword.KeyPress
        Dim keyascii As Integer = AscW(e.KeyChar)
        If keyascii = 13 Then
            If Trim(txtUserId.Text) = "" Then
                txtUserId.BackColor = Color.White
                txtUserId.Focus()
            Else
                btnOK.Focus()
                cmdOK_Click(sender, e)
            End If
        End If
    End Sub

    Private Sub txtPassword_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPassword.TextChanged
        If btnOK.Enabled = False Then
            If txtUserId.Text.Trim <> "" And txtPassword.Text.Trim <> "" Then
                btnOK.Enabled = True
            End If
        End If
    End Sub

    Private Sub frmLogin_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        btnOK.Enabled = False
    End Sub

    Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        If Me.pvtIsFirstTime Then
            End
        Else
            Me.Hide()
        End If
    End Sub
End Class
