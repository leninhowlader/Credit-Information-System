Public Class frmChangePassword
    Private pvtUser As User
    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property
    Private Sub frmChangePassword_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Me.user.UserType = "Administrator" Then
            Dim table As DataTable = New DataTable()
            table = Domain.UserList()

            For Each row As DataRow In table.Rows
                cmbUser.Items.Add(row.Item("UserId"))
            Next
        Else
            cmbUser.Items.Add(Me.user.UserId)
        End If

        btnChange.Enabled = False
    End Sub

    Private Sub cmbUser_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbUser.SelectedIndexChanged
        If Me.user.UserType = "Administrator" Then
            If cmbUser.Text <> Me.user.UserId Then
                txtOldPassword.ReadOnly = True
            Else
                txtOldPassword.ReadOnly = False
            End If
        Else
            txtOldPassword.ReadOnly = False
        End If
    End Sub

    Private Sub txtNewPasswordRe_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNewPasswordRe.LostFocus
        If txtNewPassword.Text <> "" And txtNewPasswordRe.Text <> "" Then
            If String.Compare(txtNewPassword.Text, txtNewPasswordRe.Text) <> 0 Then
                MsgBox("Password did not matched. Try again", MsgBoxStyle.Critical, Me.Text)
                txtNewPassword.BackColor = Color.LavenderBlush
                txtNewPasswordRe.BackColor = Color.LavenderBlush
            Else
                txtNewPassword.BackColor = Color.White
                txtNewPasswordRe.BackColor = Color.White
            End If
        End If
    End Sub


    Private Sub txtNewPasswordRe_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNewPasswordRe.TextChanged
        If cmbUser.SelectedIndex <> -1 And txtNewPassword.Text.Trim <> "" And txtNewPasswordRe.Text.Trim <> "" _
            And String.Compare(txtNewPassword.Text.Trim, txtNewPasswordRe.Text.Trim) = 0 Then
            btnChange.Enabled = True
        Else : btnChange.Enabled = False
        End If
    End Sub

    Private Sub btnChange_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnChange.Click
        If Me.user.UserType = "Administrator" Then
            If cmbUser.Text = Me.user.UserId Then
                If cmbUser.SelectedIndex <> -1 AndAlso txtNewPassword.Text.Trim <> "" AndAlso txtNewPasswordRe.Text.Trim <> "" _
                        AndAlso String.Compare(txtNewPassword.Text.Trim, txtNewPasswordRe.Text.Trim) = 0 _
                        AndAlso String.Compare(txtOldPassword.Text.Trim, Me.user.Password) = 0 Then
                    Me.user.Password = txtNewPassword.Text.Trim
                    DataReadWrite.Modify(Me.user)
                    MsgBox("Password has been changed successfully!", MsgBoxStyle.Information, Me.Text)
                    cmbUser.SelectedIndex = -1
                    txtNewPassword.Text = ""
                    txtNewPasswordRe.Text = ""
                    txtOldPassword.Text = ""
                    txtOldPassword.Enabled = True
                Else : MsgBox("Password changed failed. Please try again.", MsgBoxStyle.Information, Me.Text)
                End If
            Else
                If cmbUser.SelectedIndex <> -1 AndAlso txtNewPassword.Text.Trim <> "" AndAlso txtNewPasswordRe.Text.Trim <> "" _
                        AndAlso String.Compare(txtNewPassword.Text.Trim, txtNewPasswordRe.Text.Trim) = 0 Then
                    Dim EUser As User = New User(cmbUser.Text)
                    EUser.Assemble()
                    EUser.Password = txtNewPassword.Text.Trim
                    DataReadWrite.Modify(EUser)
                    MsgBox("Password has been changed successfully!", MsgBoxStyle.Information, Me.Text)
                    cmbUser.SelectedIndex = -1
                    txtNewPassword.Text = ""
                    txtNewPasswordRe.Text = ""
                    txtOldPassword.Text = ""
                    txtOldPassword.Enabled = True
                Else : MsgBox("Password changed failed. Please try again.", MsgBoxStyle.Information, Me.Text)
                End If
            End If
        Else
            If cmbUser.SelectedIndex <> -1 AndAlso txtNewPassword.Text.Trim <> "" AndAlso txtNewPasswordRe.Text.Trim <> "" _
                        AndAlso String.Compare(txtNewPassword.Text.Trim, txtNewPasswordRe.Text.Trim) = 0 _
                        AndAlso String.Compare(txtOldPassword.Text.Trim, Me.user.Password) = 0 Then
                Me.user.Password = txtNewPassword.Text.Trim
                DataReadWrite.Modify(Me.user)
                MsgBox("Password has been changed successfully!", MsgBoxStyle.Information, Me.Text)
                cmbUser.SelectedIndex = -1
                txtNewPassword.Text = ""
                txtNewPasswordRe.Text = ""
                txtOldPassword.Text = ""
                txtOldPassword.Enabled = True
            Else : MsgBox("Password changed failed. Please try again.", MsgBoxStyle.Information, Me.Text)
            End If
        End If
    End Sub

    Private Sub txtOldPassword_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtOldPassword.LostFocus
        If String.Compare(txtOldPassword.Text, Me.user.Password) <> 0 Then
            'MsgBox("User password is incorrect! Please try again", MsgBoxStyle.Information, Me.Text)
            txtOldPassword.Focus()
            txtOldPassword.BackColor = Color.LavenderBlush
        Else
            txtOldPassword.BackColor = Color.White
        End If
    End Sub

    Private Sub txtOldPassword_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtOldPassword.TextChanged
        If cmbUser.SelectedIndex <> -1 AndAlso txtNewPassword.Text.Trim <> "" AndAlso txtNewPasswordRe.Text.Trim <> "" _
            AndAlso String.Compare(txtNewPassword.Text.Trim, txtNewPasswordRe.Text.Trim) = 0 Then
            btnChange.Enabled = True
        Else : btnChange.Enabled = False
        End If
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Dispose()
    End Sub
End Class