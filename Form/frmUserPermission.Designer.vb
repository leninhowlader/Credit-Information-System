<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUserPermission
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
        Me.dgvTaskList = New System.Windows.Forms.DataGridView
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnGrant = New System.Windows.Forms.Button
        Me.dgvUserList = New System.Windows.Forms.DataGridView
        Me.lblTask = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        CType(Me.dgvTaskList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvUserList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvTaskList
        '
        Me.dgvTaskList.AllowUserToAddRows = False
        Me.dgvTaskList.AllowUserToDeleteRows = False
        Me.dgvTaskList.AllowUserToResizeColumns = False
        Me.dgvTaskList.AllowUserToResizeRows = False
        Me.dgvTaskList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTaskList.Location = New System.Drawing.Point(12, 163)
        Me.dgvTaskList.MultiSelect = False
        Me.dgvTaskList.Name = "dgvTaskList"
        Me.dgvTaskList.RowHeadersWidth = 28
        Me.dgvTaskList.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.dgvTaskList.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgvTaskList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvTaskList.Size = New System.Drawing.Size(342, 194)
        Me.dgvTaskList.TabIndex = 1
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(274, 369)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(80, 26)
        Me.btnClose.TabIndex = 2
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'btnGrant
        '
        Me.btnGrant.Location = New System.Drawing.Point(171, 369)
        Me.btnGrant.Name = "btnGrant"
        Me.btnGrant.Size = New System.Drawing.Size(80, 26)
        Me.btnGrant.TabIndex = 3
        Me.btnGrant.Text = "Grant"
        Me.btnGrant.UseVisualStyleBackColor = True
        '
        'dgvUserList
        '
        Me.dgvUserList.AllowUserToAddRows = False
        Me.dgvUserList.AllowUserToDeleteRows = False
        Me.dgvUserList.AllowUserToResizeColumns = False
        Me.dgvUserList.AllowUserToResizeRows = False
        Me.dgvUserList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvUserList.Location = New System.Drawing.Point(12, 28)
        Me.dgvUserList.MultiSelect = False
        Me.dgvUserList.Name = "dgvUserList"
        Me.dgvUserList.RowHeadersWidth = 28
        Me.dgvUserList.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.dgvUserList.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgvUserList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvUserList.Size = New System.Drawing.Size(342, 104)
        Me.dgvUserList.TabIndex = 4
        '
        'lblTask
        '
        Me.lblTask.AutoSize = True
        Me.lblTask.Location = New System.Drawing.Point(9, 148)
        Me.lblTask.Name = "lblTask"
        Me.lblTask.Size = New System.Drawing.Size(58, 13)
        Me.lblTask.TabIndex = 5
        Me.lblTask.Text = "List of task"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(9, 12)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(58, 13)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Employees"
        '
        'frmUserPermission
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(368, 405)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lblTask)
        Me.Controls.Add(Me.dgvUserList)
        Me.Controls.Add(Me.btnGrant)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.dgvTaskList)
        Me.MaximizeBox = False
        Me.Name = "frmUserPermission"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "User Permission"
        CType(Me.dgvTaskList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvUserList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dgvTaskList As System.Windows.Forms.DataGridView
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnGrant As System.Windows.Forms.Button
    Friend WithEvents dgvUserList As System.Windows.Forms.DataGridView
    Friend WithEvents lblTask As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
End Class
