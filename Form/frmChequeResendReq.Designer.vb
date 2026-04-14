<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmChequeResendReq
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.cmbYear = New System.Windows.Forms.ComboBox
        Me.cmbMonth = New System.Windows.Forms.ComboBox
        Me.rbtLoanNo = New System.Windows.Forms.RadioButton
        Me.rbtMonth = New System.Windows.Forms.RadioButton
        Me.gpbChequeList = New System.Windows.Forms.GroupBox
        Me.lblLabel6 = New System.Windows.Forms.Label
        Me.lblLabel5 = New System.Windows.Forms.Label
        Me.lblLabel3 = New System.Windows.Forms.Label
        Me.lblLabel8 = New System.Windows.Forms.Label
        Me.lblLabel4 = New System.Windows.Forms.Label
        Me.lblChequeDate = New System.Windows.Forms.Label
        Me.lblAccountNo = New System.Windows.Forms.Label
        Me.lblChequeNo = New System.Windows.Forms.Label
        Me.lblBankName = New System.Windows.Forms.Label
        Me.lblBranch = New System.Windows.Forms.Label
        Me.lblBrnName = New System.Windows.Forms.Label
        Me.lblBnkName = New System.Windows.Forms.Label
        Me.lblChqDate = New System.Windows.Forms.Label
        Me.lblAccNo = New System.Windows.Forms.Label
        Me.lblChqNo = New System.Windows.Forms.Label
        Me.chkAllSelect = New System.Windows.Forms.CheckBox
        Me.lblLabel1 = New System.Windows.Forms.Label
        Me.lblLabel2 = New System.Windows.Forms.Label
        Me.txtLoanNo = New System.Windows.Forms.TextBox
        Me.lblNoOfRecords = New System.Windows.Forms.Label
        Me.dgvChequeList = New System.Windows.Forms.DataGridView
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnResend = New System.Windows.Forms.Button
        Me.lblPromisedDate = New System.Windows.Forms.Label
        Me.lblLabel7 = New System.Windows.Forms.Label
        Me.dtpPromisedDate = New System.Windows.Forms.DateTimePicker
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.gpbChequeList.SuspendLayout()
        CType(Me.dgvChequeList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'cmbYear
        '
        Me.cmbYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbYear.FormattingEnabled = True
        Me.cmbYear.Location = New System.Drawing.Point(211, 28)
        Me.cmbYear.Name = "cmbYear"
        Me.cmbYear.Size = New System.Drawing.Size(57, 21)
        Me.cmbYear.TabIndex = 10
        '
        'cmbMonth
        '
        Me.cmbMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbMonth.FormattingEnabled = True
        Me.cmbMonth.Items.AddRange(New Object() {"Month", "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"})
        Me.cmbMonth.Location = New System.Drawing.Point(117, 28)
        Me.cmbMonth.Name = "cmbMonth"
        Me.cmbMonth.Size = New System.Drawing.Size(89, 21)
        Me.cmbMonth.TabIndex = 10
        '
        'rbtLoanNo
        '
        Me.rbtLoanNo.AutoSize = True
        Me.rbtLoanNo.Location = New System.Drawing.Point(14, 60)
        Me.rbtLoanNo.Name = "rbtLoanNo"
        Me.rbtLoanNo.Size = New System.Drawing.Size(69, 17)
        Me.rbtLoanNo.TabIndex = 9
        Me.rbtLoanNo.Text = "Loan No."
        Me.rbtLoanNo.UseVisualStyleBackColor = True
        '
        'rbtMonth
        '
        Me.rbtMonth.AutoSize = True
        Me.rbtMonth.Checked = True
        Me.rbtMonth.Location = New System.Drawing.Point(14, 29)
        Me.rbtMonth.Name = "rbtMonth"
        Me.rbtMonth.Size = New System.Drawing.Size(78, 17)
        Me.rbtMonth.TabIndex = 9
        Me.rbtMonth.TabStop = True
        Me.rbtMonth.Text = "Due Month"
        Me.rbtMonth.UseVisualStyleBackColor = True
        '
        'gpbChequeList
        '
        Me.gpbChequeList.Controls.Add(Me.lblLabel6)
        Me.gpbChequeList.Controls.Add(Me.lblLabel5)
        Me.gpbChequeList.Controls.Add(Me.lblLabel3)
        Me.gpbChequeList.Controls.Add(Me.lblLabel8)
        Me.gpbChequeList.Controls.Add(Me.lblLabel4)
        Me.gpbChequeList.Controls.Add(Me.lblChequeDate)
        Me.gpbChequeList.Controls.Add(Me.lblAccountNo)
        Me.gpbChequeList.Controls.Add(Me.lblChequeNo)
        Me.gpbChequeList.Controls.Add(Me.lblBankName)
        Me.gpbChequeList.Controls.Add(Me.lblBranch)
        Me.gpbChequeList.Controls.Add(Me.lblBrnName)
        Me.gpbChequeList.Controls.Add(Me.lblBnkName)
        Me.gpbChequeList.Controls.Add(Me.lblChqDate)
        Me.gpbChequeList.Controls.Add(Me.lblAccNo)
        Me.gpbChequeList.Controls.Add(Me.lblChqNo)
        Me.gpbChequeList.Controls.Add(Me.chkAllSelect)
        Me.gpbChequeList.Controls.Add(Me.lblLabel1)
        Me.gpbChequeList.Controls.Add(Me.lblLabel2)
        Me.gpbChequeList.Controls.Add(Me.txtLoanNo)
        Me.gpbChequeList.Controls.Add(Me.rbtLoanNo)
        Me.gpbChequeList.Controls.Add(Me.lblNoOfRecords)
        Me.gpbChequeList.Controls.Add(Me.cmbYear)
        Me.gpbChequeList.Controls.Add(Me.cmbMonth)
        Me.gpbChequeList.Controls.Add(Me.dgvChequeList)
        Me.gpbChequeList.Controls.Add(Me.rbtMonth)
        Me.gpbChequeList.Location = New System.Drawing.Point(12, 6)
        Me.gpbChequeList.Name = "gpbChequeList"
        Me.gpbChequeList.Size = New System.Drawing.Size(535, 332)
        Me.gpbChequeList.TabIndex = 28
        Me.gpbChequeList.TabStop = False
        '
        'lblLabel6
        '
        Me.lblLabel6.AutoSize = True
        Me.lblLabel6.Location = New System.Drawing.Point(339, 287)
        Me.lblLabel6.Name = "lblLabel6"
        Me.lblLabel6.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel6.TabIndex = 17
        Me.lblLabel6.Text = ":"
        '
        'lblLabel5
        '
        Me.lblLabel5.AutoSize = True
        Me.lblLabel5.Location = New System.Drawing.Point(339, 266)
        Me.lblLabel5.Name = "lblLabel5"
        Me.lblLabel5.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel5.TabIndex = 17
        Me.lblLabel5.Text = ":"
        '
        'lblLabel3
        '
        Me.lblLabel3.AutoSize = True
        Me.lblLabel3.Location = New System.Drawing.Point(110, 266)
        Me.lblLabel3.Name = "lblLabel3"
        Me.lblLabel3.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel3.TabIndex = 17
        Me.lblLabel3.Text = ":"
        '
        'lblLabel8
        '
        Me.lblLabel8.AutoSize = True
        Me.lblLabel8.Location = New System.Drawing.Point(110, 307)
        Me.lblLabel8.Name = "lblLabel8"
        Me.lblLabel8.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel8.TabIndex = 17
        Me.lblLabel8.Text = ":"
        '
        'lblLabel4
        '
        Me.lblLabel4.AutoSize = True
        Me.lblLabel4.Location = New System.Drawing.Point(110, 287)
        Me.lblLabel4.Name = "lblLabel4"
        Me.lblLabel4.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel4.TabIndex = 17
        Me.lblLabel4.Text = ":"
        '
        'lblChequeDate
        '
        Me.lblChequeDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblChequeDate.Location = New System.Drawing.Point(119, 307)
        Me.lblChequeDate.Name = "lblChequeDate"
        Me.lblChequeDate.Size = New System.Drawing.Size(127, 20)
        Me.lblChequeDate.TabIndex = 17
        Me.lblChequeDate.Text = "Cheque Date"
        '
        'lblAccountNo
        '
        Me.lblAccountNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAccountNo.Location = New System.Drawing.Point(119, 287)
        Me.lblAccountNo.Name = "lblAccountNo"
        Me.lblAccountNo.Size = New System.Drawing.Size(127, 20)
        Me.lblAccountNo.TabIndex = 17
        Me.lblAccountNo.Text = "Account Number"
        '
        'lblChequeNo
        '
        Me.lblChequeNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblChequeNo.Location = New System.Drawing.Point(119, 266)
        Me.lblChequeNo.Name = "lblChequeNo"
        Me.lblChequeNo.Size = New System.Drawing.Size(127, 21)
        Me.lblChequeNo.TabIndex = 17
        Me.lblChequeNo.Text = "Cheque Number"
        '
        'lblBankName
        '
        Me.lblBankName.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBankName.Location = New System.Drawing.Point(352, 266)
        Me.lblBankName.Name = "lblBankName"
        Me.lblBankName.Size = New System.Drawing.Size(169, 21)
        Me.lblBankName.TabIndex = 17
        Me.lblBankName.Text = "Bank Name"
        '
        'lblBranch
        '
        Me.lblBranch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBranch.Location = New System.Drawing.Point(352, 287)
        Me.lblBranch.Name = "lblBranch"
        Me.lblBranch.Size = New System.Drawing.Size(169, 20)
        Me.lblBranch.TabIndex = 17
        Me.lblBranch.Text = "Branch"
        '
        'lblBrnName
        '
        Me.lblBrnName.AutoSize = True
        Me.lblBrnName.Location = New System.Drawing.Point(261, 287)
        Me.lblBrnName.Name = "lblBrnName"
        Me.lblBrnName.Size = New System.Drawing.Size(41, 13)
        Me.lblBrnName.TabIndex = 17
        Me.lblBrnName.Text = "Branch"
        '
        'lblBnkName
        '
        Me.lblBnkName.AutoSize = True
        Me.lblBnkName.Location = New System.Drawing.Point(261, 266)
        Me.lblBnkName.Name = "lblBnkName"
        Me.lblBnkName.Size = New System.Drawing.Size(63, 13)
        Me.lblBnkName.TabIndex = 17
        Me.lblBnkName.Text = "Bank Name"
        '
        'lblChqDate
        '
        Me.lblChqDate.AutoSize = True
        Me.lblChqDate.Location = New System.Drawing.Point(11, 307)
        Me.lblChqDate.Name = "lblChqDate"
        Me.lblChqDate.Size = New System.Drawing.Size(70, 13)
        Me.lblChqDate.TabIndex = 17
        Me.lblChqDate.Text = "Cheque Date"
        '
        'lblAccNo
        '
        Me.lblAccNo.AutoSize = True
        Me.lblAccNo.Location = New System.Drawing.Point(11, 287)
        Me.lblAccNo.Name = "lblAccNo"
        Me.lblAccNo.Size = New System.Drawing.Size(67, 13)
        Me.lblAccNo.TabIndex = 17
        Me.lblAccNo.Text = "Account No."
        '
        'lblChqNo
        '
        Me.lblChqNo.AutoSize = True
        Me.lblChqNo.Location = New System.Drawing.Point(11, 266)
        Me.lblChqNo.Name = "lblChqNo"
        Me.lblChqNo.Size = New System.Drawing.Size(64, 13)
        Me.lblChqNo.TabIndex = 17
        Me.lblChqNo.Text = "Cheque No."
        '
        'chkAllSelect
        '
        Me.chkAllSelect.AutoSize = True
        Me.chkAllSelect.Location = New System.Drawing.Point(49, 98)
        Me.chkAllSelect.Name = "chkAllSelect"
        Me.chkAllSelect.Size = New System.Drawing.Size(15, 14)
        Me.chkAllSelect.TabIndex = 12
        Me.chkAllSelect.TabStop = False
        Me.chkAllSelect.UseVisualStyleBackColor = True
        '
        'lblLabel1
        '
        Me.lblLabel1.AutoSize = True
        Me.lblLabel1.Location = New System.Drawing.Point(104, 30)
        Me.lblLabel1.Name = "lblLabel1"
        Me.lblLabel1.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel1.TabIndex = 16
        Me.lblLabel1.Text = ":"
        '
        'lblLabel2
        '
        Me.lblLabel2.AutoSize = True
        Me.lblLabel2.Location = New System.Drawing.Point(105, 61)
        Me.lblLabel2.Name = "lblLabel2"
        Me.lblLabel2.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel2.TabIndex = 15
        Me.lblLabel2.Text = ":"
        '
        'txtLoanNo
        '
        Me.txtLoanNo.Location = New System.Drawing.Point(117, 59)
        Me.txtLoanNo.Name = "txtLoanNo"
        Me.txtLoanNo.Size = New System.Drawing.Size(89, 20)
        Me.txtLoanNo.TabIndex = 11
        '
        'lblNoOfRecords
        '
        Me.lblNoOfRecords.AutoSize = True
        Me.lblNoOfRecords.Location = New System.Drawing.Point(427, 66)
        Me.lblNoOfRecords.Name = "lblNoOfRecords"
        Me.lblNoOfRecords.Size = New System.Drawing.Size(94, 13)
        Me.lblNoOfRecords.TabIndex = 10
        Me.lblNoOfRecords.Text = "No. of Records:  0"
        Me.lblNoOfRecords.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'dgvChequeList
        '
        Me.dgvChequeList.AllowUserToAddRows = False
        Me.dgvChequeList.AllowUserToDeleteRows = False
        Me.dgvChequeList.AllowUserToResizeRows = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvChequeList.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvChequeList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvChequeList.Location = New System.Drawing.Point(14, 92)
        Me.dgvChequeList.Name = "dgvChequeList"
        Me.dgvChequeList.RowHeadersWidth = 27
        Me.dgvChequeList.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.dgvChequeList.RowTemplate.Height = 18
        Me.dgvChequeList.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvChequeList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvChequeList.Size = New System.Drawing.Size(507, 167)
        Me.dgvChequeList.TabIndex = 13
        Me.dgvChequeList.TabStop = False
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(453, 387)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(80, 26)
        Me.btnClose.TabIndex = 29
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'btnResend
        '
        Me.btnResend.Location = New System.Drawing.Point(367, 387)
        Me.btnResend.Name = "btnResend"
        Me.btnResend.Size = New System.Drawing.Size(80, 26)
        Me.btnResend.TabIndex = 29
        Me.btnResend.Text = " Re-Send"
        Me.btnResend.UseVisualStyleBackColor = True
        '
        'lblPromisedDate
        '
        Me.lblPromisedDate.AutoSize = True
        Me.lblPromisedDate.Location = New System.Drawing.Point(11, 18)
        Me.lblPromisedDate.Name = "lblPromisedDate"
        Me.lblPromisedDate.Size = New System.Drawing.Size(76, 13)
        Me.lblPromisedDate.TabIndex = 0
        Me.lblPromisedDate.Text = "Promised Date"
        '
        'lblLabel7
        '
        Me.lblLabel7.AutoSize = True
        Me.lblLabel7.Location = New System.Drawing.Point(110, 18)
        Me.lblLabel7.Name = "lblLabel7"
        Me.lblLabel7.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel7.TabIndex = 1
        Me.lblLabel7.Text = ":"
        '
        'dtpPromisedDate
        '
        Me.dtpPromisedDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpPromisedDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpPromisedDate.Location = New System.Drawing.Point(122, 15)
        Me.dtpPromisedDate.Name = "dtpPromisedDate"
        Me.dtpPromisedDate.Size = New System.Drawing.Size(87, 20)
        Me.dtpPromisedDate.TabIndex = 2
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dtpPromisedDate)
        Me.GroupBox1.Controls.Add(Me.lblLabel7)
        Me.GroupBox1.Controls.Add(Me.lblPromisedDate)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 329)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(535, 44)
        Me.GroupBox1.TabIndex = 30
        Me.GroupBox1.TabStop = False
        '
        'frmChequeResendReq
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(560, 431)
        Me.Controls.Add(Me.gpbChequeList)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.btnResend)
        Me.Controls.Add(Me.btnClose)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmChequeResendReq"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Resend Request"
        Me.gpbChequeList.ResumeLayout(False)
        Me.gpbChequeList.PerformLayout()
        CType(Me.dgvChequeList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents cmbYear As System.Windows.Forms.ComboBox
    Friend WithEvents cmbMonth As System.Windows.Forms.ComboBox
    Friend WithEvents rbtLoanNo As System.Windows.Forms.RadioButton
    Friend WithEvents rbtMonth As System.Windows.Forms.RadioButton
    Friend WithEvents gpbChequeList As System.Windows.Forms.GroupBox
    Friend WithEvents chkAllSelect As System.Windows.Forms.CheckBox
    Friend WithEvents lblNoOfRecords As System.Windows.Forms.Label
    Friend WithEvents dgvChequeList As System.Windows.Forms.DataGridView
    Friend WithEvents txtLoanNo As System.Windows.Forms.TextBox
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnResend As System.Windows.Forms.Button
    Friend WithEvents dtpPromisedDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblLabel7 As System.Windows.Forms.Label
    Friend WithEvents lblPromisedDate As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents lblLabel1 As System.Windows.Forms.Label
    Friend WithEvents lblLabel2 As System.Windows.Forms.Label
    Friend WithEvents lblChqNo As System.Windows.Forms.Label
    Friend WithEvents lblAccNo As System.Windows.Forms.Label
    Friend WithEvents lblLabel6 As System.Windows.Forms.Label
    Friend WithEvents lblLabel5 As System.Windows.Forms.Label
    Friend WithEvents lblLabel3 As System.Windows.Forms.Label
    Friend WithEvents lblLabel4 As System.Windows.Forms.Label
    Friend WithEvents lblAccountNo As System.Windows.Forms.Label
    Friend WithEvents lblChequeNo As System.Windows.Forms.Label
    Friend WithEvents lblBankName As System.Windows.Forms.Label
    Friend WithEvents lblBranch As System.Windows.Forms.Label
    Friend WithEvents lblBrnName As System.Windows.Forms.Label
    Friend WithEvents lblBnkName As System.Windows.Forms.Label
    Friend WithEvents lblLabel8 As System.Windows.Forms.Label
    Friend WithEvents lblChqDate As System.Windows.Forms.Label
    Friend WithEvents lblChequeDate As System.Windows.Forms.Label
End Class
