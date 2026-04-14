<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmNoCheque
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
        Me.btnProcess = New System.Windows.Forms.Button
        Me.btnClose = New System.Windows.Forms.Button
        Me.gpbChequeList = New System.Windows.Forms.GroupBox
        Me.chkAllSelect = New System.Windows.Forms.CheckBox
        Me.lblRecordCount = New System.Windows.Forms.Label
        Me.lblNoOfRecords = New System.Windows.Forms.Label
        Me.dgvChequeList = New System.Windows.Forms.DataGridView
        Me.gpbChequeDuedate = New System.Windows.Forms.GroupBox
        Me.cmbYear = New System.Windows.Forms.ComboBox
        Me.cmbMonth = New System.Windows.Forms.ComboBox
        Me.rbtDateRange = New System.Windows.Forms.RadioButton
        Me.rbtMonth = New System.Windows.Forms.RadioButton
        Me.btnShow = New System.Windows.Forms.Button
        Me.lblChequeDuedate = New System.Windows.Forms.Label
        Me.lblTo = New System.Windows.Forms.Label
        Me.lblFrom = New System.Windows.Forms.Label
        Me.dtpToDate = New System.Windows.Forms.DateTimePicker
        Me.dtpFromDate = New System.Windows.Forms.DateTimePicker
        Me.gpbSearchOption = New System.Windows.Forms.GroupBox
        Me.cmbLoanNumber = New System.Windows.Forms.ComboBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.lblFindLoan = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.lblSearchOption = New System.Windows.Forms.Label
        Me.cmbProduct = New System.Windows.Forms.ComboBox
        Me.lblProduct = New System.Windows.Forms.Label
        Me.cmbBranchName = New System.Windows.Forms.ComboBox
        Me.lblBranchName = New System.Windows.Forms.Label
        Me.btnPrint = New System.Windows.Forms.Button
        Me.gpbChequeList.SuspendLayout()
        CType(Me.dgvChequeList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gpbChequeDuedate.SuspendLayout()
        Me.gpbSearchOption.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnProcess
        '
        Me.btnProcess.Location = New System.Drawing.Point(347, 365)
        Me.btnProcess.Name = "btnProcess"
        Me.btnProcess.Size = New System.Drawing.Size(89, 26)
        Me.btnProcess.TabIndex = 28
        Me.btnProcess.Text = "Mark Overdue"
        Me.btnProcess.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(442, 365)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(89, 26)
        Me.btnClose.TabIndex = 29
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'gpbChequeList
        '
        Me.gpbChequeList.Controls.Add(Me.chkAllSelect)
        Me.gpbChequeList.Controls.Add(Me.lblRecordCount)
        Me.gpbChequeList.Controls.Add(Me.lblNoOfRecords)
        Me.gpbChequeList.Controls.Add(Me.dgvChequeList)
        Me.gpbChequeList.Location = New System.Drawing.Point(10, 128)
        Me.gpbChequeList.Name = "gpbChequeList"
        Me.gpbChequeList.Size = New System.Drawing.Size(535, 222)
        Me.gpbChequeList.TabIndex = 27
        Me.gpbChequeList.TabStop = False
        '
        'chkAllSelect
        '
        Me.chkAllSelect.AutoSize = True
        Me.chkAllSelect.Location = New System.Drawing.Point(49, 44)
        Me.chkAllSelect.Name = "chkAllSelect"
        Me.chkAllSelect.Size = New System.Drawing.Size(15, 14)
        Me.chkAllSelect.TabIndex = 12
        Me.chkAllSelect.TabStop = False
        Me.chkAllSelect.UseVisualStyleBackColor = True
        '
        'lblRecordCount
        '
        Me.lblRecordCount.AutoSize = True
        Me.lblRecordCount.Location = New System.Drawing.Point(106, 20)
        Me.lblRecordCount.Name = "lblRecordCount"
        Me.lblRecordCount.Size = New System.Drawing.Size(13, 13)
        Me.lblRecordCount.TabIndex = 11
        Me.lblRecordCount.Text = "0"
        '
        'lblNoOfRecords
        '
        Me.lblNoOfRecords.AutoSize = True
        Me.lblNoOfRecords.Location = New System.Drawing.Point(18, 20)
        Me.lblNoOfRecords.Name = "lblNoOfRecords"
        Me.lblNoOfRecords.Size = New System.Drawing.Size(82, 13)
        Me.lblNoOfRecords.TabIndex = 10
        Me.lblNoOfRecords.Text = "No. of Records:"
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
        Me.dgvChequeList.Location = New System.Drawing.Point(14, 38)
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
        'gpbChequeDuedate
        '
        Me.gpbChequeDuedate.Controls.Add(Me.cmbYear)
        Me.gpbChequeDuedate.Controls.Add(Me.cmbMonth)
        Me.gpbChequeDuedate.Controls.Add(Me.rbtDateRange)
        Me.gpbChequeDuedate.Controls.Add(Me.rbtMonth)
        Me.gpbChequeDuedate.Controls.Add(Me.btnShow)
        Me.gpbChequeDuedate.Controls.Add(Me.lblChequeDuedate)
        Me.gpbChequeDuedate.Controls.Add(Me.lblTo)
        Me.gpbChequeDuedate.Controls.Add(Me.lblFrom)
        Me.gpbChequeDuedate.Controls.Add(Me.dtpToDate)
        Me.gpbChequeDuedate.Controls.Add(Me.dtpFromDate)
        Me.gpbChequeDuedate.Location = New System.Drawing.Point(10, 5)
        Me.gpbChequeDuedate.Name = "gpbChequeDuedate"
        Me.gpbChequeDuedate.Size = New System.Drawing.Size(269, 121)
        Me.gpbChequeDuedate.TabIndex = 26
        Me.gpbChequeDuedate.TabStop = False
        '
        'cmbYear
        '
        Me.cmbYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbYear.FormattingEnabled = True
        Me.cmbYear.Location = New System.Drawing.Point(83, 95)
        Me.cmbYear.Name = "cmbYear"
        Me.cmbYear.Size = New System.Drawing.Size(89, 21)
        Me.cmbYear.TabIndex = 10
        '
        'cmbMonth
        '
        Me.cmbMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbMonth.FormattingEnabled = True
        Me.cmbMonth.Items.AddRange(New Object() {"January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"})
        Me.cmbMonth.Location = New System.Drawing.Point(50, 88)
        Me.cmbMonth.Name = "cmbMonth"
        Me.cmbMonth.Size = New System.Drawing.Size(89, 21)
        Me.cmbMonth.TabIndex = 10
        '
        'rbtDateRange
        '
        Me.rbtDateRange.AutoSize = True
        Me.rbtDateRange.Location = New System.Drawing.Point(168, 30)
        Me.rbtDateRange.Name = "rbtDateRange"
        Me.rbtDateRange.Size = New System.Drawing.Size(78, 17)
        Me.rbtDateRange.TabIndex = 9
        Me.rbtDateRange.Text = "Date range"
        Me.rbtDateRange.UseVisualStyleBackColor = True
        '
        'rbtMonth
        '
        Me.rbtMonth.AutoSize = True
        Me.rbtMonth.Checked = True
        Me.rbtMonth.Location = New System.Drawing.Point(18, 30)
        Me.rbtMonth.Name = "rbtMonth"
        Me.rbtMonth.Size = New System.Drawing.Size(96, 17)
        Me.rbtMonth.TabIndex = 9
        Me.rbtMonth.TabStop = True
        Me.rbtMonth.Text = "Specific Month"
        Me.rbtMonth.UseVisualStyleBackColor = True
        '
        'btnShow
        '
        Me.btnShow.Location = New System.Drawing.Point(178, 85)
        Me.btnShow.Name = "btnShow"
        Me.btnShow.Size = New System.Drawing.Size(80, 26)
        Me.btnShow.TabIndex = 8
        Me.btnShow.Text = "Show"
        Me.btnShow.UseVisualStyleBackColor = True
        '
        'lblChequeDuedate
        '
        Me.lblChequeDuedate.AutoSize = True
        Me.lblChequeDuedate.ForeColor = System.Drawing.SystemColors.Highlight
        Me.lblChequeDuedate.Location = New System.Drawing.Point(11, 0)
        Me.lblChequeDuedate.Name = "lblChequeDuedate"
        Me.lblChequeDuedate.Size = New System.Drawing.Size(53, 13)
        Me.lblChequeDuedate.TabIndex = 2
        Me.lblChequeDuedate.Text = "Due Date"
        '
        'lblTo
        '
        Me.lblTo.AutoSize = True
        Me.lblTo.Location = New System.Drawing.Point(144, 61)
        Me.lblTo.Name = "lblTo"
        Me.lblTo.Size = New System.Drawing.Size(20, 13)
        Me.lblTo.TabIndex = 6
        Me.lblTo.Text = "To"
        '
        'lblFrom
        '
        Me.lblFrom.AutoSize = True
        Me.lblFrom.Location = New System.Drawing.Point(16, 61)
        Me.lblFrom.Name = "lblFrom"
        Me.lblFrom.Size = New System.Drawing.Size(30, 13)
        Me.lblFrom.TabIndex = 4
        Me.lblFrom.Text = "From"
        '
        'dtpToDate
        '
        Me.dtpToDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpToDate.Location = New System.Drawing.Point(168, 59)
        Me.dtpToDate.Name = "dtpToDate"
        Me.dtpToDate.Size = New System.Drawing.Size(90, 20)
        Me.dtpToDate.TabIndex = 7
        '
        'dtpFromDate
        '
        Me.dtpFromDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFromDate.Location = New System.Drawing.Point(50, 57)
        Me.dtpFromDate.Name = "dtpFromDate"
        Me.dtpFromDate.Size = New System.Drawing.Size(90, 20)
        Me.dtpFromDate.TabIndex = 5
        '
        'gpbSearchOption
        '
        Me.gpbSearchOption.Controls.Add(Me.cmbLoanNumber)
        Me.gpbSearchOption.Controls.Add(Me.Label1)
        Me.gpbSearchOption.Controls.Add(Me.lblFindLoan)
        Me.gpbSearchOption.Controls.Add(Me.Label6)
        Me.gpbSearchOption.Controls.Add(Me.Label5)
        Me.gpbSearchOption.Controls.Add(Me.lblSearchOption)
        Me.gpbSearchOption.Controls.Add(Me.cmbProduct)
        Me.gpbSearchOption.Controls.Add(Me.lblProduct)
        Me.gpbSearchOption.Controls.Add(Me.cmbBranchName)
        Me.gpbSearchOption.Controls.Add(Me.lblBranchName)
        Me.gpbSearchOption.Location = New System.Drawing.Point(285, 6)
        Me.gpbSearchOption.Name = "gpbSearchOption"
        Me.gpbSearchOption.Size = New System.Drawing.Size(260, 121)
        Me.gpbSearchOption.TabIndex = 30
        Me.gpbSearchOption.TabStop = False
        '
        'cmbLoanNumber
        '
        Me.cmbLoanNumber.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbLoanNumber.FormattingEnabled = True
        Me.cmbLoanNumber.Location = New System.Drawing.Point(107, 86)
        Me.cmbLoanNumber.Name = "cmbLoanNumber"
        Me.cmbLoanNumber.Size = New System.Drawing.Size(139, 21)
        Me.cmbLoanNumber.TabIndex = 32
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(85, 89)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(10, 13)
        Me.Label1.TabIndex = 31
        Me.Label1.Text = ":"
        '
        'lblFindLoan
        '
        Me.lblFindLoan.AutoSize = True
        Me.lblFindLoan.Location = New System.Drawing.Point(11, 89)
        Me.lblFindLoan.Name = "lblFindLoan"
        Me.lblFindLoan.Size = New System.Drawing.Size(71, 13)
        Me.lblFindLoan.TabIndex = 30
        Me.lblFindLoan.Text = "Loan Number"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(85, 61)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(10, 13)
        Me.Label6.TabIndex = 28
        Me.Label6.Text = ":"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(85, 34)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(10, 13)
        Me.Label5.TabIndex = 25
        Me.Label5.Text = ":"
        '
        'lblSearchOption
        '
        Me.lblSearchOption.AutoSize = True
        Me.lblSearchOption.ForeColor = System.Drawing.SystemColors.Highlight
        Me.lblSearchOption.Location = New System.Drawing.Point(11, 0)
        Me.lblSearchOption.Name = "lblSearchOption"
        Me.lblSearchOption.Size = New System.Drawing.Size(71, 13)
        Me.lblSearchOption.TabIndex = 22
        Me.lblSearchOption.Text = "Select Option"
        '
        'cmbProduct
        '
        Me.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbProduct.FormattingEnabled = True
        Me.cmbProduct.Location = New System.Drawing.Point(107, 60)
        Me.cmbProduct.Name = "cmbProduct"
        Me.cmbProduct.Size = New System.Drawing.Size(139, 21)
        Me.cmbProduct.TabIndex = 29
        '
        'lblProduct
        '
        Me.lblProduct.AutoSize = True
        Me.lblProduct.Location = New System.Drawing.Point(11, 61)
        Me.lblProduct.Name = "lblProduct"
        Me.lblProduct.Size = New System.Drawing.Size(44, 13)
        Me.lblProduct.TabIndex = 27
        Me.lblProduct.Text = "Product"
        '
        'cmbBranchName
        '
        Me.cmbBranchName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBranchName.FormattingEnabled = True
        Me.cmbBranchName.Location = New System.Drawing.Point(107, 29)
        Me.cmbBranchName.Name = "cmbBranchName"
        Me.cmbBranchName.Size = New System.Drawing.Size(139, 21)
        Me.cmbBranchName.TabIndex = 26
        '
        'lblBranchName
        '
        Me.lblBranchName.AutoSize = True
        Me.lblBranchName.Location = New System.Drawing.Point(9, 34)
        Me.lblBranchName.Name = "lblBranchName"
        Me.lblBranchName.Size = New System.Drawing.Size(72, 13)
        Me.lblBranchName.TabIndex = 24
        Me.lblBranchName.Text = "Branch Name"
        '
        'btnPrint
        '
        Me.btnPrint.Location = New System.Drawing.Point(251, 366)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(89, 26)
        Me.btnPrint.TabIndex = 28
        Me.btnPrint.Text = "Print"
        Me.btnPrint.UseVisualStyleBackColor = True
        '
        'frmNoCheque
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(557, 408)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.btnProcess)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.gpbChequeList)
        Me.Controls.Add(Me.gpbChequeDuedate)
        Me.Controls.Add(Me.gpbSearchOption)
        Me.MaximizeBox = False
        Me.Name = "frmNoCheque"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "No Cheque"
        Me.gpbChequeList.ResumeLayout(False)
        Me.gpbChequeList.PerformLayout()
        CType(Me.dgvChequeList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gpbChequeDuedate.ResumeLayout(False)
        Me.gpbChequeDuedate.PerformLayout()
        Me.gpbSearchOption.ResumeLayout(False)
        Me.gpbSearchOption.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnProcess As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents gpbChequeList As System.Windows.Forms.GroupBox
    Friend WithEvents lblRecordCount As System.Windows.Forms.Label
    Friend WithEvents lblNoOfRecords As System.Windows.Forms.Label
    Friend WithEvents chkAllSelect As System.Windows.Forms.CheckBox
    Friend WithEvents dgvChequeList As System.Windows.Forms.DataGridView
    Friend WithEvents gpbChequeDuedate As System.Windows.Forms.GroupBox
    Friend WithEvents btnShow As System.Windows.Forms.Button
    Friend WithEvents lblTo As System.Windows.Forms.Label
    Friend WithEvents lblFrom As System.Windows.Forms.Label
    Friend WithEvents dtpToDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpFromDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents gpbSearchOption As System.Windows.Forms.GroupBox
    Friend WithEvents cmbLoanNumber As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lblFindLoan As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents lblSearchOption As System.Windows.Forms.Label
    Friend WithEvents cmbProduct As System.Windows.Forms.ComboBox
    Friend WithEvents lblProduct As System.Windows.Forms.Label
    Friend WithEvents cmbBranchName As System.Windows.Forms.ComboBox
    Friend WithEvents lblBranchName As System.Windows.Forms.Label
    Friend WithEvents lblChequeDuedate As System.Windows.Forms.Label
    Friend WithEvents cmbYear As System.Windows.Forms.ComboBox
    Friend WithEvents cmbMonth As System.Windows.Forms.ComboBox
    Friend WithEvents rbtDateRange As System.Windows.Forms.RadioButton
    Friend WithEvents rbtMonth As System.Windows.Forms.RadioButton
    Friend WithEvents btnPrint As System.Windows.Forms.Button
End Class
