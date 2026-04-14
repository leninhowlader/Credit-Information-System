<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmClearOverdue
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
        Me.dgvOverdueData = New System.Windows.Forms.DataGridView
        Me.lblPaymentMode = New System.Windows.Forms.Label
        Me.cmbPaymentMode = New System.Windows.Forms.ComboBox
        Me.btnMarkPaid = New System.Windows.Forms.Button
        Me.btnClose = New System.Windows.Forms.Button
        Me.gpbSearchOption = New System.Windows.Forms.GroupBox
        Me.cmbLoanNumber = New System.Windows.Forms.ComboBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.lblFindLoan = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.lblSearchOption = New System.Windows.Forms.Label
        Me.cmbProduct = New System.Windows.Forms.ComboBox
        Me.lblProduct = New System.Windows.Forms.Label
        Me.cmbBranchName = New System.Windows.Forms.ComboBox
        Me.lblBranchName = New System.Windows.Forms.Label
        Me.gpbOverdueData = New System.Windows.Forms.GroupBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.rbtAllOverdue = New System.Windows.Forms.RadioButton
        Me.rbtDateRange = New System.Windows.Forms.RadioButton
        Me.dtpFromDate = New System.Windows.Forms.DateTimePicker
        Me.dtpToDate = New System.Windows.Forms.DateTimePicker
        Me.lblTo = New System.Windows.Forms.Label
        Me.btnShow = New System.Windows.Forms.Button
        CType(Me.dgvOverdueData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gpbSearchOption.SuspendLayout()
        Me.gpbOverdueData.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgvOverdueData
        '
        Me.dgvOverdueData.AllowUserToAddRows = False
        Me.dgvOverdueData.AllowUserToDeleteRows = False
        Me.dgvOverdueData.AllowUserToResizeColumns = False
        Me.dgvOverdueData.AllowUserToResizeRows = False
        Me.dgvOverdueData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvOverdueData.Location = New System.Drawing.Point(13, 21)
        Me.dgvOverdueData.MultiSelect = False
        Me.dgvOverdueData.Name = "dgvOverdueData"
        Me.dgvOverdueData.RowHeadersWidth = 27
        Me.dgvOverdueData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvOverdueData.Size = New System.Drawing.Size(471, 200)
        Me.dgvOverdueData.TabIndex = 0
        '
        'lblPaymentMode
        '
        Me.lblPaymentMode.AutoSize = True
        Me.lblPaymentMode.Location = New System.Drawing.Point(22, 394)
        Me.lblPaymentMode.Name = "lblPaymentMode"
        Me.lblPaymentMode.Size = New System.Drawing.Size(89, 13)
        Me.lblPaymentMode.TabIndex = 1
        Me.lblPaymentMode.Text = "Mode of payment"
        '
        'cmbPaymentMode
        '
        Me.cmbPaymentMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPaymentMode.FormattingEnabled = True
        Me.cmbPaymentMode.Items.AddRange(New Object() {"Cheque", "Cash"})
        Me.cmbPaymentMode.Location = New System.Drawing.Point(132, 391)
        Me.cmbPaymentMode.Name = "cmbPaymentMode"
        Me.cmbPaymentMode.Size = New System.Drawing.Size(147, 21)
        Me.cmbPaymentMode.TabIndex = 2
        '
        'btnMarkPaid
        '
        Me.btnMarkPaid.Location = New System.Drawing.Point(318, 387)
        Me.btnMarkPaid.Name = "btnMarkPaid"
        Me.btnMarkPaid.Size = New System.Drawing.Size(80, 26)
        Me.btnMarkPaid.TabIndex = 3
        Me.btnMarkPaid.Text = "Mark Paid"
        Me.btnMarkPaid.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(416, 387)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(80, 26)
        Me.btnClose.TabIndex = 3
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'gpbSearchOption
        '
        Me.gpbSearchOption.Controls.Add(Me.cmbLoanNumber)
        Me.gpbSearchOption.Controls.Add(Me.Label2)
        Me.gpbSearchOption.Controls.Add(Me.lblFindLoan)
        Me.gpbSearchOption.Controls.Add(Me.Label6)
        Me.gpbSearchOption.Controls.Add(Me.Label5)
        Me.gpbSearchOption.Controls.Add(Me.lblSearchOption)
        Me.gpbSearchOption.Controls.Add(Me.cmbProduct)
        Me.gpbSearchOption.Controls.Add(Me.lblProduct)
        Me.gpbSearchOption.Controls.Add(Me.cmbBranchName)
        Me.gpbSearchOption.Controls.Add(Me.lblBranchName)
        Me.gpbSearchOption.Location = New System.Drawing.Point(241, 12)
        Me.gpbSearchOption.Name = "gpbSearchOption"
        Me.gpbSearchOption.Size = New System.Drawing.Size(268, 114)
        Me.gpbSearchOption.TabIndex = 24
        Me.gpbSearchOption.TabStop = False
        '
        'cmbLoanNumber
        '
        Me.cmbLoanNumber.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbLoanNumber.FormattingEnabled = True
        Me.cmbLoanNumber.Location = New System.Drawing.Point(116, 75)
        Me.cmbLoanNumber.Name = "cmbLoanNumber"
        Me.cmbLoanNumber.Size = New System.Drawing.Size(139, 21)
        Me.cmbLoanNumber.TabIndex = 32
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(88, 78)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(10, 13)
        Me.Label2.TabIndex = 31
        Me.Label2.Text = ":"
        '
        'lblFindLoan
        '
        Me.lblFindLoan.AutoSize = True
        Me.lblFindLoan.Location = New System.Drawing.Point(14, 78)
        Me.lblFindLoan.Name = "lblFindLoan"
        Me.lblFindLoan.Size = New System.Drawing.Size(71, 13)
        Me.lblFindLoan.TabIndex = 30
        Me.lblFindLoan.Text = "Loan Number"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(88, 50)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(10, 13)
        Me.Label6.TabIndex = 28
        Me.Label6.Text = ":"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(88, 23)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(10, 13)
        Me.Label5.TabIndex = 25
        Me.Label5.Text = ":"
        '
        'lblSearchOption
        '
        Me.lblSearchOption.AutoSize = True
        Me.lblSearchOption.ForeColor = System.Drawing.SystemColors.Highlight
        Me.lblSearchOption.Location = New System.Drawing.Point(12, 0)
        Me.lblSearchOption.Name = "lblSearchOption"
        Me.lblSearchOption.Size = New System.Drawing.Size(71, 13)
        Me.lblSearchOption.TabIndex = 22
        Me.lblSearchOption.Text = "Select Option"
        '
        'cmbProduct
        '
        Me.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbProduct.FormattingEnabled = True
        Me.cmbProduct.Location = New System.Drawing.Point(116, 47)
        Me.cmbProduct.Name = "cmbProduct"
        Me.cmbProduct.Size = New System.Drawing.Size(139, 21)
        Me.cmbProduct.TabIndex = 29
        '
        'lblProduct
        '
        Me.lblProduct.AutoSize = True
        Me.lblProduct.Location = New System.Drawing.Point(14, 50)
        Me.lblProduct.Name = "lblProduct"
        Me.lblProduct.Size = New System.Drawing.Size(44, 13)
        Me.lblProduct.TabIndex = 27
        Me.lblProduct.Text = "Product"
        '
        'cmbBranchName
        '
        Me.cmbBranchName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBranchName.FormattingEnabled = True
        Me.cmbBranchName.Location = New System.Drawing.Point(117, 20)
        Me.cmbBranchName.Name = "cmbBranchName"
        Me.cmbBranchName.Size = New System.Drawing.Size(138, 21)
        Me.cmbBranchName.TabIndex = 26
        '
        'lblBranchName
        '
        Me.lblBranchName.AutoSize = True
        Me.lblBranchName.Location = New System.Drawing.Point(12, 23)
        Me.lblBranchName.Name = "lblBranchName"
        Me.lblBranchName.Size = New System.Drawing.Size(72, 13)
        Me.lblBranchName.TabIndex = 24
        Me.lblBranchName.Text = "Branch Name"
        '
        'gpbOverdueData
        '
        Me.gpbOverdueData.Controls.Add(Me.dgvOverdueData)
        Me.gpbOverdueData.Location = New System.Drawing.Point(12, 132)
        Me.gpbOverdueData.Name = "gpbOverdueData"
        Me.gpbOverdueData.Size = New System.Drawing.Size(497, 238)
        Me.gpbOverdueData.TabIndex = 25
        Me.gpbOverdueData.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(117, 394)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(10, 13)
        Me.Label3.TabIndex = 26
        Me.Label3.Text = ":"
        '
        'rbtAllOverdue
        '
        Me.rbtAllOverdue.AutoSize = True
        Me.rbtAllOverdue.Checked = True
        Me.rbtAllOverdue.Location = New System.Drawing.Point(132, 33)
        Me.rbtAllOverdue.Name = "rbtAllOverdue"
        Me.rbtAllOverdue.Size = New System.Drawing.Size(80, 17)
        Me.rbtAllOverdue.TabIndex = 27
        Me.rbtAllOverdue.TabStop = True
        Me.rbtAllOverdue.Text = "All Overdue"
        Me.rbtAllOverdue.UseVisualStyleBackColor = True
        '
        'rbtDateRange
        '
        Me.rbtDateRange.AutoSize = True
        Me.rbtDateRange.Location = New System.Drawing.Point(25, 33)
        Me.rbtDateRange.Name = "rbtDateRange"
        Me.rbtDateRange.Size = New System.Drawing.Size(83, 17)
        Me.rbtDateRange.TabIndex = 27
        Me.rbtDateRange.Text = "Date Range"
        Me.rbtDateRange.UseVisualStyleBackColor = True
        '
        'dtpFromDate
        '
        Me.dtpFromDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFromDate.Location = New System.Drawing.Point(25, 62)
        Me.dtpFromDate.Name = "dtpFromDate"
        Me.dtpFromDate.Size = New System.Drawing.Size(85, 20)
        Me.dtpFromDate.TabIndex = 28
        '
        'dtpToDate
        '
        Me.dtpToDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpToDate.Location = New System.Drawing.Point(132, 62)
        Me.dtpToDate.Name = "dtpToDate"
        Me.dtpToDate.Size = New System.Drawing.Size(85, 20)
        Me.dtpToDate.TabIndex = 28
        '
        'lblTo
        '
        Me.lblTo.AutoSize = True
        Me.lblTo.Location = New System.Drawing.Point(114, 64)
        Me.lblTo.Name = "lblTo"
        Me.lblTo.Size = New System.Drawing.Size(16, 13)
        Me.lblTo.TabIndex = 29
        Me.lblTo.Text = "to"
        '
        'btnShow
        '
        Me.btnShow.Location = New System.Drawing.Point(26, 90)
        Me.btnShow.Name = "btnShow"
        Me.btnShow.Size = New System.Drawing.Size(85, 26)
        Me.btnShow.TabIndex = 3
        Me.btnShow.Text = "Show"
        Me.btnShow.UseVisualStyleBackColor = True
        '
        'frmClearOverdue
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(523, 431)
        Me.Controls.Add(Me.lblTo)
        Me.Controls.Add(Me.dtpToDate)
        Me.Controls.Add(Me.dtpFromDate)
        Me.Controls.Add(Me.rbtDateRange)
        Me.Controls.Add(Me.rbtAllOverdue)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.gpbOverdueData)
        Me.Controls.Add(Me.gpbSearchOption)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnShow)
        Me.Controls.Add(Me.btnMarkPaid)
        Me.Controls.Add(Me.cmbPaymentMode)
        Me.Controls.Add(Me.lblPaymentMode)
        Me.MaximizeBox = False
        Me.Name = "frmClearOverdue"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Clear Overdue"
        CType(Me.dgvOverdueData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gpbSearchOption.ResumeLayout(False)
        Me.gpbSearchOption.PerformLayout()
        Me.gpbOverdueData.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dgvOverdueData As System.Windows.Forms.DataGridView
    Friend WithEvents lblPaymentMode As System.Windows.Forms.Label
    Friend WithEvents cmbPaymentMode As System.Windows.Forms.ComboBox
    Friend WithEvents btnMarkPaid As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents gpbSearchOption As System.Windows.Forms.GroupBox
    Friend WithEvents cmbLoanNumber As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents lblFindLoan As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents lblSearchOption As System.Windows.Forms.Label
    Friend WithEvents cmbProduct As System.Windows.Forms.ComboBox
    Friend WithEvents lblProduct As System.Windows.Forms.Label
    Friend WithEvents cmbBranchName As System.Windows.Forms.ComboBox
    Friend WithEvents lblBranchName As System.Windows.Forms.Label
    Friend WithEvents gpbOverdueData As System.Windows.Forms.GroupBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents rbtAllOverdue As System.Windows.Forms.RadioButton
    Friend WithEvents rbtDateRange As System.Windows.Forms.RadioButton
    Friend WithEvents dtpFromDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpToDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblTo As System.Windows.Forms.Label
    Friend WithEvents btnShow As System.Windows.Forms.Button
End Class
