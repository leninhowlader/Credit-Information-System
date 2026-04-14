Public Class frmUser
    Private pvtUser As User

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property
    Private Sub txtUserId_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtUserId.LostFocus
        If txtUserId.Text <> "" Then
            If user.UserExclusivityTest(txtUserId.Text) = False Then
                MsgBox("This id is taken. Please change user id.", MsgBoxStyle.Critical, Me.Text)
                txtUserId.BackColor = Color.LavenderBlush
                txtUserId.Focus()
            Else
                txtUserId.BackColor = Color.White
            End If
        End If
    End Sub

    Private Sub txtRetypePassword_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtRetypePassword.LostFocus
        If txtPassword.Text <> "" And txtRetypePassword.Text <> "" Then
            If String.Compare(txtPassword.Text, txtRetypePassword.Text) <> 0 Then
                MsgBox("Password did not matched. Try again", MsgBoxStyle.Critical, Me.Text)
                txtRetypePassword.BackColor = Color.LavenderBlush
                txtPassword.BackColor = Color.LavenderBlush
            Else
                txtRetypePassword.BackColor = Color.White
                txtPassword.BackColor = Color.White
            End If
        End If
    End Sub

    Private Sub frmUser_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        btnSave.Enabled = False
        If Me.pvtUser.UserType = "Administrator" Then
            Dim list As DataTable = Domain.ManagerList()
            For Each row As DataRow In list.Rows
                cmbManager.Items.Add(row.Item(0))
            Next

            cmbUserType.Items.Add("Administrator")
            cmbUserType.Items.Add("User")
            cmbUserType.SelectedIndex = 1

            list = Domain.DepartmentList()
            For Each row As DataRow In list.Rows
                cmbDepartment.Items.Add(row.Item(0))
            Next


        Else
            cmbManager.Items.Add(Me.pvtUser.UserName)
            cmbManager.SelectedIndex = 0

            cmbUserType.Items.Add("User")
            cmbUserType.SelectedIndex = 0

            cmbDepartment.Items.Add(Me.pvtUser.Department)
            cmbDepartment.SelectedIndex = 0
        End If
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If btnSave.Enabled = True Then
            Dim user As User = New User(txtUserId.Text.Trim, txtUserName.Text.Trim, txtPassword.Text.Trim, cmbUserType.Text)
            user.Department = cmbDepartment.Text
            user.Manager = cmbManager.Text

            If user.Add() Then
                MsgBox("The user has been added successfully.", MsgBoxStyle.Information, "User Add")
                btnSave.Enabled = False
                txtUserId.Text = ""
                txtUserName.Text = ""
                txtPassword.Text = ""
                txtRetypePassword.Text = ""
                cmbUserType.SelectedIndex = -1
                cmbDepartment.SelectedIndex = -1
                cmbManager.SelectedIndex = -1
            Else
                MsgBox("The user was not added. Please check all input fields and try again.", MsgBoxStyle.Information, "User Add")
            End If
        End If
    End Sub

    Private Sub txtUserId_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtUserId.TextChanged
        If btnSave.Enabled = False Then
            If txtUserId.Text <> "" And txtUserName.Text.Trim <> "" And txtPassword.Text.Trim <> "" _
                    And txtRetypePassword.Text.Trim <> "" And cmbUserType.Text <> "" Then
                btnSave.Enabled = True
            End If
        End If
    End Sub

    Private Sub txtUserName_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtUserName.TextChanged
        If btnSave.Enabled = False Then
            If txtUserId.Text <> "" And txtUserName.Text.Trim <> "" And txtPassword.Text.Trim <> "" _
                    And txtRetypePassword.Text.Trim <> "" And cmbUserType.Text <> "" Then
                btnSave.Enabled = True
            End If
        End If
    End Sub

    Private Sub txtPassword_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPassword.TextChanged
        If btnSave.Enabled = False Then
            If txtUserId.Text <> "" And txtUserName.Text.Trim <> "" And txtPassword.Text.Trim <> "" _
                    And txtRetypePassword.Text.Trim <> "" And cmbUserType.Text <> "" Then
                btnSave.Enabled = True
            End If
        End If
    End Sub

    Private Sub txtRetypePassword_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtRetypePassword.TextChanged
        If btnSave.Enabled = False Then
            If txtUserId.Text <> "" And txtUserName.Text.Trim <> "" And txtPassword.Text.Trim <> "" _
                    And txtRetypePassword.Text.Trim <> "" And cmbUserType.Text <> "" Then
                btnSave.Enabled = True
            End If
        End If
    End Sub

    Private Sub cmbUserType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbUserType.SelectedIndexChanged, cmbManager.SelectedIndexChanged, cmbDepartment.SelectedIndexChanged
        If btnSave.Enabled = False Then
            If txtUserId.Text <> "" And txtUserName.Text.Trim <> "" And txtPassword.Text.Trim <> "" _
                    And txtRetypePassword.Text.Trim <> "" And cmbUserType.Text <> "" Then
                btnSave.Enabled = True
            End If
        End If
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Dispose()
    End Sub
End Class