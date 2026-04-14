<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmReceivable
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
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.dtpRecDate = New System.Windows.Forms.DateTimePicker
        Me.lblReceivableDate = New System.Windows.Forms.Label
        Me.dgvInterestReceivableInfo = New System.Windows.Forms.DataGridView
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
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnProcess = New System.Windows.Forms.Button
        Me.btnShowLoan = New System.Windows.Forms.Button
        Me.chkAllSelect = New System.Windows.Forms.CheckBox
        Me.txtTotal = New System.Windows.Forms.TextBox
        Me.lblTotal = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.lblNoOfRecords = New System.Windows.Forms.Label
        Me.lblCount = New System.Windows.Forms.Label
        CType(Me.dgvInterestReceivableInfo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gpbSearchOption.SuspendLayout()
        Me.SuspendLayout()
        '
        'dtpRecDate
        '
        Me.dtpRecDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpRecDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpRecDate.Location = New System.Drawing.Point(17, 40)
        Me.dtpRecDate.Name = "dtpRecDate"
        Me.dtpRecDate.Size = New System.Drawing.Size(91, 20)
        Me.dtpRecDate.TabIndex = 1
        '
        'lblReceivableDate
        '
        Me.lblReceivableDate.AutoSize = True
        Me.lblReceivableDate.Location = New System.Drawing.Point(12, 21)
        Me.lblReceivableDate.Name = "lblReceivableDate"
        Me.lblReceivableDate.Size = New System.Drawing.Size(96, 13)
        Me.lblReceivableDate.TabIndex = 0
        Me.lblReceivableDate.Text = "Receivable Date  :"
        '
        'dgvInterestReceivableInfo
        '
        Me.dgvInterestReceivableInfo.AllowUserToAddRows = False
        Me.dgvInterestReceivableInfo.AllowUserToDeleteRows = False
        Me.dgvInterestReceivableInfo.AllowUserToResizeRows = False
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvInterestReceivableInfo.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvInterestReceivableInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvInterestReceivableInfo.Location = New System.Drawing.Point(12, 127)
        Me.dgvInterestReceivableInfo.Name = "dgvInterestReceivableInfo"
        Me.dgvInterestReceivableInfo.RowHeadersWidth = 27
        Me.dgvInterestReceivableInfo.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.dgvInterestReceivableInfo.RowTemplate.Height = 18
        Me.dgvInterestReceivableInfo.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvInterestReceivableInfo.Size = New System.Drawing.Size(535, 205)
        Me.dgvInterestReceivableInfo.TabIndex = 4
        Me.dgvInterestReceivableInfo.TabStop = False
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
        Me.gpbSearchOption.Location = New System.Drawing.Point(277, 7)
        Me.gpbSearchOption.Name = "gpbSearchOption"
        Me.gpbSearchOption.Size = New System.Drawing.Size(270, 111)
        Me.gpbSearchOption.TabIndex = 12
        Me.gpbSearchOption.TabStop = False
        '
        'cmbLoanNumber
        '
        Me.cmbLoanNumber.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbLoanNumber.FormattingEnabled = True
        Me.cmbLoanNumber.Location = New System.Drawing.Point(117, 76)
        Me.cmbLoanNumber.Name = "cmbLoanNumber"
        Me.cmbLoanNumber.Size = New System.Drawing.Size(139, 21)
        Me.cmbLoanNumber.TabIndex = 21
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(102, 78)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(10, 13)
        Me.Label1.TabIndex = 20
        Me.Label1.Text = ":"
        '
        'lblFindLoan
        '
        Me.lblFindLoan.AutoSize = True
        Me.lblFindLoan.Location = New System.Drawing.Point(11, 78)
        Me.lblFindLoan.Name = "lblFindLoan"
        Me.lblFindLoan.Size = New System.Drawing.Size(71, 13)
        Me.lblFindLoan.TabIndex = 19
        Me.lblFindLoan.Text = "Loan Number"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(101, 50)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(10, 13)
        Me.Label6.TabIndex = 17
        Me.Label6.Text = ":"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(102, 23)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(10, 13)
        Me.Label5.TabIndex = 14
        Me.Label5.Text = ":"
        '
        'lblSearchOption
        '
        Me.lblSearchOption.AutoSize = True
        Me.lblSearchOption.ForeColor = System.Drawing.SystemColors.Highlight
        Me.lblSearchOption.Location = New System.Drawing.Point(11, 0)
        Me.lblSearchOption.Name = "lblSearchOption"
        Me.lblSearchOption.Size = New System.Drawing.Size(71, 13)
        Me.lblSearchOption.TabIndex = 11
        Me.lblSearchOption.Text = "Select Option"
        '
        'cmbProduct
        '
        Me.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbProduct.FormattingEnabled = True
        Me.cmbProduct.Location = New System.Drawing.Point(117, 47)
        Me.cmbProduct.Name = "cmbProduct"
        Me.cmbProduct.Size = New System.Drawing.Size(139, 21)
        Me.cmbProduct.TabIndex = 18
        '
        'lblProduct
        '
        Me.lblProduct.AutoSize = True
        Me.lblProduct.Location = New System.Drawing.Point(11, 50)
        Me.lblProduct.Name = "lblProduct"
        Me.lblProduct.Size = New System.Drawing.Size(44, 13)
        Me.lblProduct.TabIndex = 16
        Me.lblProduct.Text = "Product"
        '
        'cmbBranchName
        '
        Me.cmbBranchName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBranchName.FormattingEnabled = True
        Me.cmbBranchName.Location = New System.Drawing.Point(118, 20)
        Me.cmbBranchName.Name = "cmbBranchName"
        Me.cmbBranchName.Size = New System.Drawing.Size(138, 21)
        Me.cmbBranchName.TabIndex = 15
        '
        'lblBranchName
        '
        Me.lblBranchName.AutoSize = True
        Me.lblBranchName.Location = New System.Drawing.Point(11, 23)
        Me.lblBranchName.Name = "lblBranchName"
        Me.lblBranchName.Size = New System.Drawing.Size(72, 13)
        Me.lblBranchName.TabIndex = 13
        Me.lblBranchName.Text = "Branch Name"
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(453, 382)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(80, 26)
        Me.btnClose.TabIndex = 10
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'btnProcess
        '
        Me.btnProcess.Location = New System.Drawing.Point(354, 382)
        Me.btnProcess.Name = "btnProcess"
        Me.btnProcess.Size = New System.Drawing.Size(80, 26)
        Me.btnProcess.TabIndex = 9
        Me.btnProcess.Text = "Process"
        Me.btnProcess.UseVisualStyleBackColor = True
        '
        'btnShowLoan
        '
        Me.btnShowLoan.Location = New System.Drawing.Point(126, 39)
        Me.btnShowLoan.Name = "btnShowLoan"
        Me.btnShowLoan.Size = New System.Drawing.Size(80, 26)
        Me.btnShowLoan.TabIndex = 2
        Me.btnShowLoan.Text = "Show"
        Me.btnShowLoan.UseVisualStyleBackColor = True
        '
        'chkAllSelect
        '
        Me.chkAllSelect.AutoSize = True
        Me.chkAllSelect.Location = New System.Drawing.Point(45, 131)
        Me.chkAllSelect.Name = "chkAllSelect"
        Me.chkAllSelect.Size = New System.Drawing.Size(15, 14)
        Me.chkAllSelect.TabIndex = 5
        Me.chkAllSelect.TabStop = False
        Me.chkAllSelect.UseVisualStyleBackColor = True
        '
        'txtTotal
        '
        Me.txtTotal.BackColor = System.Drawing.Color.White
        Me.txtTotal.Location = New System.Drawing.Point(415, 340)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.ReadOnly = True
        Me.txtTotal.Size = New System.Drawing.Size(117, 20)
        Me.txtTotal.TabIndex = 8
        Me.txtTotal.TabStop = False
        Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Location = New System.Drawing.Point(378, 343)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(31, 13)
        Me.lblTotal.TabIndex = 6
        Me.lblTotal.Text = "Total"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(405, 343)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(10, 13)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = ":"
        '
        'lblNoOfRecords
        '
        Me.lblNoOfRecords.AutoSize = True
        Me.lblNoOfRecords.Location = New System.Drawing.Point(14, 103)
        Me.lblNoOfRecords.Name = "lblNoOfRecords"
        Me.lblNoOfRecords.Size = New System.Drawing.Size(82, 13)
        Me.lblNoOfRecords.TabIndex = 3
        Me.lblNoOfRecords.Text = "No. of Records:"
        '
        'lblCount
        '
        Me.lblCount.AutoSize = True
        Me.lblCount.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCount.Location = New System.Drawing.Point(103, 105)
        Me.lblCount.Name = "lblCount"
        Me.lblCount.Size = New System.Drawing.Size(0, 13)
        Me.lblCount.TabIndex = 12
        '
        'frmReceivable
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(563, 416)
        Me.Controls.Add(Me.lblCount)
        Me.Controls.Add(Me.lblNoOfRecords)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lblTotal)
        Me.Controls.Add(Me.txtTotal)
        Me.Controls.Add(Me.chkAllSelect)
        Me.Controls.Add(Me.btnShowLoan)
        Me.Controls.Add(Me.btnProcess)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.gpbSearchOption)
        Me.Controls.Add(Me.dgvInterestReceivableInfo)
        Me.Controls.Add(Me.lblReceivableDate)
        Me.Controls.Add(Me.dtpRecDate)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmReceivable"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Charge Interest"
        CType(Me.dgvInterestReceivableInfo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gpbSearchOption.ResumeLayout(False)
        Me.gpbSearchOption.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dtpRecDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblReceivableDate As System.Windows.Forms.Label
    Friend WithEvents dgvInterestReceivableInfo As System.Windows.Forms.DataGridView
    Friend WithEvents gpbSearchOption As System.Windows.Forms.GroupBox
    Friend WithEvents cmbProduct As System.Windows.Forms.ComboBox
    Friend WithEvents lblProduct As System.Windows.Forms.Label
    Friend WithEvents cmbBranchName As System.Windows.Forms.ComboBox
    Friend WithEvents lblBranchName As System.Windows.Forms.Label
    Friend WithEvents lblSearchOption As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnProcess As System.Windows.Forms.Button
    Friend WithEvents btnShowLoan As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lblFindLoan As System.Windows.Forms.Label
    Friend WithEvents cmbLoanNumber As System.Windows.Forms.ComboBox
    Friend WithEvents chkAllSelect As System.Windows.Forms.CheckBox
    Friend WithEvents txtTotal As System.Windows.Forms.TextBox
    Friend WithEvents lblTotal As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents lblNoOfRecords As System.Windows.Forms.Label
    Friend WithEvents lblCount As System.Windows.Forms.Label
End Class
