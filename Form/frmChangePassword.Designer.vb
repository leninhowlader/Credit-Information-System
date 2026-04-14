<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmChangePassword
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmChangePassword))
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.lblReTypePassword = New System.Windows.Forms.Label
        Me.lblNewPassword = New System.Windows.Forms.Label
        Me.lblOldPassword = New System.Windows.Forms.Label
        Me.lblUserId = New System.Windows.Forms.Label
        Me.txtNewPasswordRe = New System.Windows.Forms.TextBox
        Me.txtNewPassword = New System.Windows.Forms.TextBox
        Me.txtOldPassword = New System.Windows.Forms.TextBox
        Me.btnChange = New System.Windows.Forms.Button
        Me.btnClose = New System.Windows.Forms.Button
        Me.gpbNewPassword = New System.Windows.Forms.GroupBox
        Me.cmbUser = New System.Windows.Forms.ComboBox
        Me.gpbNewPassword.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(127, 26)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(10, 13)
        Me.Label8.TabIndex = 30
        Me.Label8.Text = ":"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(127, 56)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(10, 13)
        Me.Label7.TabIndex = 29
        Me.Label7.Text = ":"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(126, 85)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(10, 13)
        Me.Label6.TabIndex = 28
        Me.Label6.Text = ":"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(127, 111)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(10, 13)
        Me.Label5.TabIndex = 27
        Me.Label5.Text = ":"
        '
        'lblReTypePassword
        '
        Me.lblReTypePassword.AutoSize = True
        Me.lblReTypePassword.Location = New System.Drawing.Point(28, 114)
        Me.lblReTypePassword.Name = "lblReTypePassword"
        Me.lblReTypePassword.Size = New System.Drawing.Size(93, 13)
        Me.lblReTypePassword.TabIndex = 26
        Me.lblReTypePassword.Text = "Re type Password"
        '
        'lblNewPassword
        '
        Me.lblNewPassword.AutoSize = True
        Me.lblNewPassword.Location = New System.Drawing.Point(28, 85)
        Me.lblNewPassword.Name = "lblNewPassword"
        Me.lblNewPassword.Size = New System.Drawing.Size(78, 13)
        Me.lblNewPassword.TabIndex = 25
        Me.lblNewPassword.Text = "New Password"
        '
        'lblOldPassword
        '
        Me.lblOldPassword.AutoSize = True
        Me.lblOldPassword.Location = New System.Drawing.Point(28, 56)
        Me.lblOldPassword.Name = "lblOldPassword"
        Me.lblOldPassword.Size = New System.Drawing.Size(72, 13)
        Me.lblOldPassword.TabIndex = 24
        Me.lblOldPassword.Text = "Old Password"
        '
        'lblUserId
        '
        Me.lblUserId.AutoSize = True
        Me.lblUserId.Location = New System.Drawing.Point(28, 26)
        Me.lblUserId.Name = "lblUserId"
        Me.lblUserId.Size = New System.Drawing.Size(43, 13)
        Me.lblUserId.TabIndex = 23
        Me.lblUserId.Text = "User ID"
        '
        'txtNewPasswordRe
        '
        Me.txtNewPasswordRe.Location = New System.Drawing.Point(143, 111)
        Me.txtNewPasswordRe.Name = "txtNewPasswordRe"
        Me.txtNewPasswordRe.PasswordChar = Global.Microsoft.VisualBasic.ChrW(35)
        Me.txtNewPasswordRe.Size = New System.Drawing.Size(156, 20)
        Me.txtNewPasswordRe.TabIndex = 20
        Me.txtNewPasswordRe.UseSystemPasswordChar = True
        '
        'txtNewPassword
        '
        Me.txtNewPassword.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNewPassword.Location = New System.Drawing.Point(142, 82)
        Me.txtNewPassword.Name = "txtNewPassword"
        Me.txtNewPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(35)
        Me.txtNewPassword.Size = New System.Drawing.Size(157, 20)
        Me.txtNewPassword.TabIndex = 19
        Me.txtNewPassword.UseSystemPasswordChar = True
        '
        'txtOldPassword
        '
        Me.txtOldPassword.Location = New System.Drawing.Point(143, 53)
        Me.txtOldPassword.Name = "txtOldPassword"
        Me.txtOldPassword.Size = New System.Drawing.Size(156, 20)
        Me.txtOldPassword.TabIndex = 18
        Me.txtOldPassword.UseSystemPasswordChar = True
        '
        'btnChange
        '
        Me.btnChange.Location = New System.Drawing.Point(151, 177)
        Me.btnChange.Name = "btnChange"
        Me.btnChange.Size = New System.Drawing.Size(80, 26)
        Me.btnChange.TabIndex = 21
        Me.btnChange.Text = "Change"
        Me.btnChange.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(251, 177)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(80, 26)
        Me.btnClose.TabIndex = 22
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'gpbNewPassword
        '
        Me.gpbNewPassword.Controls.Add(Me.cmbUser)
        Me.gpbNewPassword.Controls.Add(Me.Label8)
        Me.gpbNewPassword.Controls.Add(Me.Label7)
        Me.gpbNewPassword.Controls.Add(Me.Label6)
        Me.gpbNewPassword.Controls.Add(Me.Label5)
        Me.gpbNewPassword.Controls.Add(Me.lblReTypePassword)
        Me.gpbNewPassword.Controls.Add(Me.lblNewPassword)
        Me.gpbNewPassword.Controls.Add(Me.lblOldPassword)
        Me.gpbNewPassword.Controls.Add(Me.lblUserId)
        Me.gpbNewPassword.Controls.Add(Me.txtNewPasswordRe)
        Me.gpbNewPassword.Controls.Add(Me.txtNewPassword)
        Me.gpbNewPassword.Controls.Add(Me.txtOldPassword)
        Me.gpbNewPassword.Location = New System.Drawing.Point(9, 15)
        Me.gpbNewPassword.Name = "gpbNewPassword"
        Me.gpbNewPassword.Size = New System.Drawing.Size(322, 145)
        Me.gpbNewPassword.TabIndex = 31
        Me.gpbNewPassword.TabStop = False
        '
        'cmbUser
        '
        Me.cmbUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbUser.FormattingEnabled = True
        Me.cmbUser.Location = New System.Drawing.Point(143, 23)
        Me.cmbUser.Name = "cmbUser"
        Me.cmbUser.Size = New System.Drawing.Size(155, 21)
        Me.cmbUser.TabIndex = 31
        '
        'frmChangePassword
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(349, 218)
        Me.Controls.Add(Me.gpbNewPassword)
        Me.Controls.Add(Me.btnChange)
        Me.Controls.Add(Me.btnClose)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmChangePassword"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Change Password"
        Me.gpbNewPassword.ResumeLayout(False)
        Me.gpbNewPassword.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents lblReTypePassword As System.Windows.Forms.Label
    Friend WithEvents lblNewPassword As System.Windows.Forms.Label
    Friend WithEvents lblOldPassword As System.Windows.Forms.Label
    Friend WithEvents lblUserId As System.Windows.Forms.Label
    Friend WithEvents txtNewPasswordRe As System.Windows.Forms.TextBox
    Friend WithEvents txtNewPassword As System.Windows.Forms.TextBox
    Friend WithEvents txtOldPassword As System.Windows.Forms.TextBox
    Friend WithEvents btnChange As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents gpbNewPassword As System.Windows.Forms.GroupBox
    Friend WithEvents cmbUser As System.Windows.Forms.ComboBox
End Class
