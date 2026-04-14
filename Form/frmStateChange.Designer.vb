<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStateChange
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
        Me.txtLoanNo = New System.Windows.Forms.TextBox
        Me.txtCurrentState = New System.Windows.Forms.TextBox
        Me.cmbNewState = New System.Windows.Forms.ComboBox
        Me.lblClientName = New System.Windows.Forms.Label
        Me.lblLoanNo = New System.Windows.Forms.Label
        Me.lblCurrentState = New System.Windows.Forms.Label
        Me.lblNewState = New System.Windows.Forms.Label
        Me.lblLabel1 = New System.Windows.Forms.Label
        Me.dgvOutstanding = New System.Windows.Forms.DataGridView
        Me.btnChange = New System.Windows.Forms.Button
        Me.btnClose = New System.Windows.Forms.Button
        Me.gpbStateChange = New System.Windows.Forms.GroupBox
        Me.lblChangeDate = New System.Windows.Forms.Label
        Me.lblLabel2 = New System.Windows.Forms.Label
        Me.dtpChangeDate = New System.Windows.Forms.DateTimePicker
        CType(Me.dgvOutstanding, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gpbStateChange.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtLoanNo
        '
        Me.txtLoanNo.Location = New System.Drawing.Point(94, 16)
        Me.txtLoanNo.Name = "txtLoanNo"
        Me.txtLoanNo.Size = New System.Drawing.Size(92, 20)
        Me.txtLoanNo.TabIndex = 0
        '
        'txtCurrentState
        '
        Me.txtCurrentState.Location = New System.Drawing.Point(99, 198)
        Me.txtCurrentState.Name = "txtCurrentState"
        Me.txtCurrentState.Size = New System.Drawing.Size(86, 20)
        Me.txtCurrentState.TabIndex = 1
        '
        'cmbNewState
        '
        Me.cmbNewState.FormattingEnabled = True
        Me.cmbNewState.Location = New System.Drawing.Point(296, 197)
        Me.cmbNewState.Name = "cmbNewState"
        Me.cmbNewState.Size = New System.Drawing.Size(86, 21)
        Me.cmbNewState.TabIndex = 2
        '
        'lblClientName
        '
        Me.lblClientName.Location = New System.Drawing.Point(206, 19)
        Me.lblClientName.Name = "lblClientName"
        Me.lblClientName.Size = New System.Drawing.Size(188, 13)
        Me.lblClientName.TabIndex = 3
        Me.lblClientName.Text = "Md. Ziaul Karim and H M Lenin"
        '
        'lblLoanNo
        '
        Me.lblLoanNo.AutoSize = True
        Me.lblLoanNo.Location = New System.Drawing.Point(24, 19)
        Me.lblLoanNo.Name = "lblLoanNo"
        Me.lblLoanNo.Size = New System.Drawing.Size(48, 13)
        Me.lblLoanNo.TabIndex = 4
        Me.lblLoanNo.Text = "Loan No"
        '
        'lblCurrentState
        '
        Me.lblCurrentState.AutoSize = True
        Me.lblCurrentState.Location = New System.Drawing.Point(12, 200)
        Me.lblCurrentState.Name = "lblCurrentState"
        Me.lblCurrentState.Size = New System.Drawing.Size(78, 13)
        Me.lblCurrentState.TabIndex = 4
        Me.lblCurrentState.Text = "Current State  :"
        '
        'lblNewState
        '
        Me.lblNewState.AutoSize = True
        Me.lblNewState.Location = New System.Drawing.Point(215, 201)
        Me.lblNewState.Name = "lblNewState"
        Me.lblNewState.Size = New System.Drawing.Size(66, 13)
        Me.lblNewState.TabIndex = 4
        Me.lblNewState.Text = "New State  :"
        '
        'lblLabel1
        '
        Me.lblLabel1.AutoSize = True
        Me.lblLabel1.Location = New System.Drawing.Point(78, 19)
        Me.lblLabel1.Name = "lblLabel1"
        Me.lblLabel1.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel1.TabIndex = 4
        Me.lblLabel1.Text = ":"
        '
        'dgvOutstanding
        '
        Me.dgvOutstanding.AllowUserToAddRows = False
        Me.dgvOutstanding.AllowUserToDeleteRows = False
        Me.dgvOutstanding.AllowUserToResizeColumns = False
        Me.dgvOutstanding.AllowUserToResizeRows = False
        Me.dgvOutstanding.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvOutstanding.Location = New System.Drawing.Point(15, 22)
        Me.dgvOutstanding.Name = "dgvOutstanding"
        Me.dgvOutstanding.RowHeadersWidth = 28
        Me.dgvOutstanding.RowTemplate.Height = 20
        Me.dgvOutstanding.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgvOutstanding.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvOutstanding.Size = New System.Drawing.Size(367, 166)
        Me.dgvOutstanding.TabIndex = 5
        '
        'btnChange
        '
        Me.btnChange.Location = New System.Drawing.Point(233, 303)
        Me.btnChange.Name = "btnChange"
        Me.btnChange.Size = New System.Drawing.Size(80, 26)
        Me.btnChange.TabIndex = 6
        Me.btnChange.Text = "Change"
        Me.btnChange.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(314, 303)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(80, 26)
        Me.btnClose.TabIndex = 6
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'gpbStateChange
        '
        Me.gpbStateChange.Controls.Add(Me.dtpChangeDate)
        Me.gpbStateChange.Controls.Add(Me.lblLabel2)
        Me.gpbStateChange.Controls.Add(Me.lblChangeDate)
        Me.gpbStateChange.Controls.Add(Me.dgvOutstanding)
        Me.gpbStateChange.Controls.Add(Me.lblNewState)
        Me.gpbStateChange.Controls.Add(Me.lblCurrentState)
        Me.gpbStateChange.Controls.Add(Me.cmbNewState)
        Me.gpbStateChange.Controls.Add(Me.txtCurrentState)
        Me.gpbStateChange.Location = New System.Drawing.Point(12, 37)
        Me.gpbStateChange.Name = "gpbStateChange"
        Me.gpbStateChange.Size = New System.Drawing.Size(399, 253)
        Me.gpbStateChange.TabIndex = 7
        Me.gpbStateChange.TabStop = False
        '
        'lblChangeDate
        '
        Me.lblChangeDate.AutoSize = True
        Me.lblChangeDate.Location = New System.Drawing.Point(218, 227)
        Me.lblChangeDate.Name = "lblChangeDate"
        Me.lblChangeDate.Size = New System.Drawing.Size(30, 13)
        Me.lblChangeDate.TabIndex = 6
        Me.lblChangeDate.Text = "Date"
        '
        'lblLabel2
        '
        Me.lblLabel2.AutoSize = True
        Me.lblLabel2.Location = New System.Drawing.Point(271, 227)
        Me.lblLabel2.Name = "lblLabel2"
        Me.lblLabel2.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel2.TabIndex = 7
        Me.lblLabel2.Text = ":"
        '
        'dtpChangeDate
        '
        Me.dtpChangeDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpChangeDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpChangeDate.Location = New System.Drawing.Point(299, 223)
        Me.dtpChangeDate.Name = "dtpChangeDate"
        Me.dtpChangeDate.Size = New System.Drawing.Size(83, 20)
        Me.dtpChangeDate.TabIndex = 8
        '
        'frmStateChange
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(426, 341)
        Me.Controls.Add(Me.gpbStateChange)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnChange)
        Me.Controls.Add(Me.lblLabel1)
        Me.Controls.Add(Me.lblLoanNo)
        Me.Controls.Add(Me.txtLoanNo)
        Me.Controls.Add(Me.lblClientName)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmStateChange"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Loan State Change"
        CType(Me.dgvOutstanding, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gpbStateChange.ResumeLayout(False)
        Me.gpbStateChange.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtLoanNo As System.Windows.Forms.TextBox
    Friend WithEvents txtCurrentState As System.Windows.Forms.TextBox
    Friend WithEvents cmbNewState As System.Windows.Forms.ComboBox
    Friend WithEvents lblClientName As System.Windows.Forms.Label
    Friend WithEvents lblLoanNo As System.Windows.Forms.Label
    Friend WithEvents lblCurrentState As System.Windows.Forms.Label
    Friend WithEvents lblNewState As System.Windows.Forms.Label
    Friend WithEvents lblLabel1 As System.Windows.Forms.Label
    Friend WithEvents dgvOutstanding As System.Windows.Forms.DataGridView
    Friend WithEvents btnChange As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents gpbStateChange As System.Windows.Forms.GroupBox
    Friend WithEvents dtpChangeDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblLabel2 As System.Windows.Forms.Label
    Friend WithEvents lblChangeDate As System.Windows.Forms.Label
End Class
