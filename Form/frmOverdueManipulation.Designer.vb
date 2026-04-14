<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmOverdueManipulation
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
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnExecute = New System.Windows.Forms.Button
        Me.cmbMode = New System.Windows.Forms.ComboBox
        Me.lblMode = New System.Windows.Forms.Label
        Me.lblLoanNo = New System.Windows.Forms.Label
        Me.txtLoanNo = New System.Windows.Forms.TextBox
        Me.lblClientName = New System.Windows.Forms.Label
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.lblDate = New System.Windows.Forms.Label
        Me.dtpDate = New System.Windows.Forms.DateTimePicker
        Me.rbtClearOverdue = New System.Windows.Forms.RadioButton
        Me.rbtAddOverdue = New System.Windows.Forms.RadioButton
        Me.dgvDataList = New System.Windows.Forms.DataGridView
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvDataList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(447, 279)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(90, 26)
        Me.btnClose.TabIndex = 30
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'btnExecute
        '
        Me.btnExecute.Location = New System.Drawing.Point(351, 279)
        Me.btnExecute.Name = "btnExecute"
        Me.btnExecute.Size = New System.Drawing.Size(90, 26)
        Me.btnExecute.TabIndex = 29
        Me.btnExecute.Text = "Clear Overdue"
        Me.btnExecute.UseVisualStyleBackColor = True
        '
        'cmbMode
        '
        Me.cmbMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbMode.FormattingEnabled = True
        Me.cmbMode.Items.AddRange(New Object() {"Cheque", "Cash"})
        Me.cmbMode.Location = New System.Drawing.Point(432, 65)
        Me.cmbMode.Name = "cmbMode"
        Me.cmbMode.Size = New System.Drawing.Size(90, 21)
        Me.cmbMode.TabIndex = 28
        '
        'lblMode
        '
        Me.lblMode.AutoSize = True
        Me.lblMode.Location = New System.Drawing.Point(429, 48)
        Me.lblMode.Name = "lblMode"
        Me.lblMode.Size = New System.Drawing.Size(55, 13)
        Me.lblMode.TabIndex = 27
        Me.lblMode.Text = "Pay Mode"
        '
        'lblLoanNo
        '
        Me.lblLoanNo.AutoSize = True
        Me.lblLoanNo.Location = New System.Drawing.Point(27, 16)
        Me.lblLoanNo.Name = "lblLoanNo"
        Me.lblLoanNo.Size = New System.Drawing.Size(80, 13)
        Me.lblLoanNo.TabIndex = 32
        Me.lblLoanNo.Text = "Loan Number  :"
        '
        'txtLoanNo
        '
        Me.txtLoanNo.Location = New System.Drawing.Point(113, 13)
        Me.txtLoanNo.Name = "txtLoanNo"
        Me.txtLoanNo.Size = New System.Drawing.Size(93, 20)
        Me.txtLoanNo.TabIndex = 33
        Me.txtLoanNo.Text = "SYN-000-00-VH"
        '
        'lblClientName
        '
        Me.lblClientName.AutoSize = True
        Me.lblClientName.Location = New System.Drawing.Point(222, 16)
        Me.lblClientName.Name = "lblClientName"
        Me.lblClientName.Size = New System.Drawing.Size(102, 13)
        Me.lblClientName.TabIndex = 34
        Me.lblClientName.Text = "Md. Client Howlader"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblDate)
        Me.GroupBox1.Controls.Add(Me.dtpDate)
        Me.GroupBox1.Controls.Add(Me.rbtClearOverdue)
        Me.GroupBox1.Controls.Add(Me.rbtAddOverdue)
        Me.GroupBox1.Controls.Add(Me.dgvDataList)
        Me.GroupBox1.Controls.Add(Me.cmbMode)
        Me.GroupBox1.Controls.Add(Me.lblMode)
        Me.GroupBox1.Location = New System.Drawing.Point(15, 41)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(535, 229)
        Me.GroupBox1.TabIndex = 35
        Me.GroupBox1.TabStop = False
        '
        'lblDate
        '
        Me.lblDate.AutoSize = True
        Me.lblDate.Location = New System.Drawing.Point(429, 90)
        Me.lblDate.Name = "lblDate"
        Me.lblDate.Size = New System.Drawing.Size(51, 13)
        Me.lblDate.TabIndex = 34
        Me.lblDate.Text = "Pay Date"
        '
        'dtpDate
        '
        Me.dtpDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDate.Location = New System.Drawing.Point(432, 107)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(90, 20)
        Me.dtpDate.TabIndex = 33
        '
        'rbtClearOverdue
        '
        Me.rbtClearOverdue.AutoSize = True
        Me.rbtClearOverdue.Checked = True
        Me.rbtClearOverdue.Location = New System.Drawing.Point(15, 19)
        Me.rbtClearOverdue.Name = "rbtClearOverdue"
        Me.rbtClearOverdue.Size = New System.Drawing.Size(93, 17)
        Me.rbtClearOverdue.TabIndex = 32
        Me.rbtClearOverdue.TabStop = True
        Me.rbtClearOverdue.Text = "Clear Overdue"
        Me.rbtClearOverdue.UseVisualStyleBackColor = True
        '
        'rbtAddOverdue
        '
        Me.rbtAddOverdue.AutoSize = True
        Me.rbtAddOverdue.Location = New System.Drawing.Point(130, 19)
        Me.rbtAddOverdue.Name = "rbtAddOverdue"
        Me.rbtAddOverdue.Size = New System.Drawing.Size(88, 17)
        Me.rbtAddOverdue.TabIndex = 32
        Me.rbtAddOverdue.Text = "Add Overdue"
        Me.rbtAddOverdue.UseVisualStyleBackColor = True
        '
        'dgvDataList
        '
        Me.dgvDataList.AllowUserToAddRows = False
        Me.dgvDataList.AllowUserToDeleteRows = False
        Me.dgvDataList.AllowUserToResizeColumns = False
        Me.dgvDataList.AllowUserToResizeRows = False
        Me.dgvDataList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDataList.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvDataList.Location = New System.Drawing.Point(15, 48)
        Me.dgvDataList.Name = "dgvDataList"
        Me.dgvDataList.RowHeadersWidth = 28
        Me.dgvDataList.RowTemplate.Height = 20
        Me.dgvDataList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvDataList.Size = New System.Drawing.Size(408, 163)
        Me.dgvDataList.TabIndex = 0
        '
        'frmOverdueManipulation
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(562, 316)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.lblClientName)
        Me.Controls.Add(Me.txtLoanNo)
        Me.Controls.Add(Me.lblLoanNo)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnExecute)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmOverdueManipulation"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Do/Undo Overdue"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dgvDataList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnExecute As System.Windows.Forms.Button
    Friend WithEvents cmbMode As System.Windows.Forms.ComboBox
    Friend WithEvents lblMode As System.Windows.Forms.Label
    Friend WithEvents lblLoanNo As System.Windows.Forms.Label
    Friend WithEvents txtLoanNo As System.Windows.Forms.TextBox
    Friend WithEvents lblClientName As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents dgvDataList As System.Windows.Forms.DataGridView
    Friend WithEvents rbtClearOverdue As System.Windows.Forms.RadioButton
    Friend WithEvents rbtAddOverdue As System.Windows.Forms.RadioButton
    Friend WithEvents lblDate As System.Windows.Forms.Label
    Friend WithEvents dtpDate As System.Windows.Forms.DateTimePicker
End Class
