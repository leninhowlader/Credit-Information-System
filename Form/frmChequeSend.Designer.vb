<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmChequeSend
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
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.lblNoOfRecords = New System.Windows.Forms.Label
        Me.chkAllSelect = New System.Windows.Forms.CheckBox
        Me.gpbSearchOption = New System.Windows.Forms.GroupBox
        Me.cmbChequeBank = New System.Windows.Forms.ComboBox
        Me.cmbLoanNumber = New System.Windows.Forms.ComboBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.lblFindLoan = New System.Windows.Forms.Label
        Me.lblSearchOption = New System.Windows.Forms.Label
        Me.lblChequeBank = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.cmbProduct = New System.Windows.Forms.ComboBox
        Me.lblProduct = New System.Windows.Forms.Label
        Me.cmbBranchName = New System.Windows.Forms.ComboBox
        Me.lblBranchName = New System.Windows.Forms.Label
        Me.dgvChequeList = New System.Windows.Forms.DataGridView
        Me.dtpFromDate = New System.Windows.Forms.DateTimePicker
        Me.dtpToDate = New System.Windows.Forms.DateTimePicker
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.btnShow = New System.Windows.Forms.Button
        Me.gpbChequeList = New System.Windows.Forms.GroupBox
        Me.lblTotalAmount = New System.Windows.Forms.Label
        Me.txtSelectXrow = New System.Windows.Forms.TextBox
        Me.lblSelectRow = New System.Windows.Forms.Label
        Me.lblSelectFirstXRows = New System.Windows.Forms.Label
        Me.lblCheckedCount = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.lblLabel11 = New System.Windows.Forms.Label
        Me.lblLabel10 = New System.Windows.Forms.Label
        Me.lblLabel9 = New System.Windows.Forms.Label
        Me.lblLabel8 = New System.Windows.Forms.Label
        Me.lblLabel7 = New System.Windows.Forms.Label
        Me.lblLabel6 = New System.Windows.Forms.Label
        Me.lblLabel5 = New System.Windows.Forms.Label
        Me.lblLabel4 = New System.Windows.Forms.Label
        Me.lblValueChequeDate = New System.Windows.Forms.Label
        Me.lblChequeDate = New System.Windows.Forms.Label
        Me.lblValueBranch = New System.Windows.Forms.Label
        Me.lblBranch = New System.Windows.Forms.Label
        Me.lblValueBank = New System.Windows.Forms.Label
        Me.lblBank = New System.Windows.Forms.Label
        Me.lblValueChequeNumber = New System.Windows.Forms.Label
        Me.lblChequeNumber = New System.Windows.Forms.Label
        Me.lblValuePurpose = New System.Windows.Forms.Label
        Me.lblPurpose = New System.Windows.Forms.Label
        Me.lblValueInstallNumber = New System.Windows.Forms.Label
        Me.lblInstallNumber = New System.Windows.Forms.Label
        Me.lblValueClientName = New System.Windows.Forms.Label
        Me.lblClientName = New System.Windows.Forms.Label
        Me.lblValueLoanNumber = New System.Windows.Forms.Label
        Me.lblLoanNumber = New System.Windows.Forms.Label
        Me.dtpDepositDate = New System.Windows.Forms.DateTimePicker
        Me.lblDepositDate = New System.Windows.Forms.Label
        Me.lblDepositBank = New System.Windows.Forms.Label
        Me.lblRecordCount = New System.Windows.Forms.Label
        Me.cmbDepositBank = New System.Windows.Forms.ComboBox
        Me.btnProcess = New System.Windows.Forms.Button
        Me.btnClose = New System.Windows.Forms.Button
        Me.rbtFreshCheque = New System.Windows.Forms.RadioButton
        Me.rbtDishonorCheque = New System.Windows.Forms.RadioButton
        Me.Label8 = New System.Windows.Forms.Label
        Me.panelCheque = New System.Windows.Forms.Panel
        Me.gpbChequeInfo = New System.Windows.Forms.GroupBox
        Me.txtEditACNumber = New System.Windows.Forms.TextBox
        Me.txtEditBranch = New System.Windows.Forms.TextBox
        Me.txtEditBank = New System.Windows.Forms.TextBox
        Me.txtEditChequeNumber = New System.Windows.Forms.TextBox
        Me.txtEditAmount = New System.Windows.Forms.TextBox
        Me.dtpEditDate = New System.Windows.Forms.DateTimePicker
        Me.lblEditACNumber = New System.Windows.Forms.Label
        Me.lblEditBranch = New System.Windows.Forms.Label
        Me.lblColon17 = New System.Windows.Forms.Label
        Me.lblColon16 = New System.Windows.Forms.Label
        Me.lblColon14 = New System.Windows.Forms.Label
        Me.lblColon13 = New System.Windows.Forms.Label
        Me.lblColon12 = New System.Windows.Forms.Label
        Me.lblColon15 = New System.Windows.Forms.Label
        Me.lblEditBank = New System.Windows.Forms.Label
        Me.lblEditChqNumber = New System.Windows.Forms.Label
        Me.lblEditAmount = New System.Windows.Forms.Label
        Me.lblEditDate = New System.Windows.Forms.Label
        Me.btnUpdate = New System.Windows.Forms.Button
        Me.btnCancel = New System.Windows.Forms.Button
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.gpbSearchOption.SuspendLayout()
        CType(Me.dgvChequeList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gpbChequeList.SuspendLayout()
        Me.panelCheque.SuspendLayout()
        Me.gpbChequeInfo.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblNoOfRecords
        '
        Me.lblNoOfRecords.AutoSize = True
        Me.lblNoOfRecords.Location = New System.Drawing.Point(11, 17)
        Me.lblNoOfRecords.Name = "lblNoOfRecords"
        Me.lblNoOfRecords.Size = New System.Drawing.Size(88, 13)
        Me.lblNoOfRecords.TabIndex = 10
        Me.lblNoOfRecords.Text = "No. of Records  :"
        '
        'chkAllSelect
        '
        Me.chkAllSelect.AutoSize = True
        Me.chkAllSelect.Location = New System.Drawing.Point(43, 43)
        Me.chkAllSelect.Name = "chkAllSelect"
        Me.chkAllSelect.Size = New System.Drawing.Size(15, 14)
        Me.chkAllSelect.TabIndex = 12
        Me.chkAllSelect.TabStop = False
        Me.chkAllSelect.UseVisualStyleBackColor = True
        '
        'gpbSearchOption
        '
        Me.gpbSearchOption.Controls.Add(Me.cmbChequeBank)
        Me.gpbSearchOption.Controls.Add(Me.cmbLoanNumber)
        Me.gpbSearchOption.Controls.Add(Me.Label1)
        Me.gpbSearchOption.Controls.Add(Me.lblFindLoan)
        Me.gpbSearchOption.Controls.Add(Me.lblSearchOption)
        Me.gpbSearchOption.Controls.Add(Me.lblChequeBank)
        Me.gpbSearchOption.Location = New System.Drawing.Point(452, 29)
        Me.gpbSearchOption.Name = "gpbSearchOption"
        Me.gpbSearchOption.Size = New System.Drawing.Size(243, 93)
        Me.gpbSearchOption.TabIndex = 23
        Me.gpbSearchOption.TabStop = False
        '
        'cmbChequeBank
        '
        Me.cmbChequeBank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbChequeBank.Enabled = False
        Me.cmbChequeBank.FormattingEnabled = True
        Me.cmbChequeBank.Location = New System.Drawing.Point(15, 64)
        Me.cmbChequeBank.Name = "cmbChequeBank"
        Me.cmbChequeBank.Size = New System.Drawing.Size(215, 21)
        Me.cmbChequeBank.TabIndex = 33
        '
        'cmbLoanNumber
        '
        Me.cmbLoanNumber.FormattingEnabled = True
        Me.cmbLoanNumber.Location = New System.Drawing.Point(106, 20)
        Me.cmbLoanNumber.Name = "cmbLoanNumber"
        Me.cmbLoanNumber.Size = New System.Drawing.Size(123, 21)
        Me.cmbLoanNumber.TabIndex = 32
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(90, 23)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(10, 13)
        Me.Label1.TabIndex = 31
        Me.Label1.Text = ":"
        '
        'lblFindLoan
        '
        Me.lblFindLoan.AutoSize = True
        Me.lblFindLoan.Location = New System.Drawing.Point(12, 23)
        Me.lblFindLoan.Name = "lblFindLoan"
        Me.lblFindLoan.Size = New System.Drawing.Size(51, 13)
        Me.lblFindLoan.TabIndex = 30
        Me.lblFindLoan.Text = "Loan No."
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
        'lblChequeBank
        '
        Me.lblChequeBank.AutoSize = True
        Me.lblChequeBank.Location = New System.Drawing.Point(11, 45)
        Me.lblChequeBank.Name = "lblChequeBank"
        Me.lblChequeBank.Size = New System.Drawing.Size(63, 13)
        Me.lblChequeBank.TabIndex = 27
        Me.lblChequeBank.Text = "Bank Name"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(87, 45)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(10, 13)
        Me.Label6.TabIndex = 28
        Me.Label6.Text = ":"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(87, 16)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(10, 13)
        Me.Label5.TabIndex = 25
        Me.Label5.Text = ":"
        '
        'cmbProduct
        '
        Me.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbProduct.FormattingEnabled = True
        Me.cmbProduct.Location = New System.Drawing.Point(103, 39)
        Me.cmbProduct.Name = "cmbProduct"
        Me.cmbProduct.Size = New System.Drawing.Size(205, 21)
        Me.cmbProduct.TabIndex = 29
        '
        'lblProduct
        '
        Me.lblProduct.AutoSize = True
        Me.lblProduct.Location = New System.Drawing.Point(11, 45)
        Me.lblProduct.Name = "lblProduct"
        Me.lblProduct.Size = New System.Drawing.Size(44, 13)
        Me.lblProduct.TabIndex = 27
        Me.lblProduct.Text = "Product"
        '
        'cmbBranchName
        '
        Me.cmbBranchName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBranchName.FormattingEnabled = True
        Me.cmbBranchName.Location = New System.Drawing.Point(103, 13)
        Me.cmbBranchName.Name = "cmbBranchName"
        Me.cmbBranchName.Size = New System.Drawing.Size(205, 21)
        Me.cmbBranchName.TabIndex = 26
        '
        'lblBranchName
        '
        Me.lblBranchName.AutoSize = True
        Me.lblBranchName.Location = New System.Drawing.Point(11, 16)
        Me.lblBranchName.Name = "lblBranchName"
        Me.lblBranchName.Size = New System.Drawing.Size(72, 13)
        Me.lblBranchName.TabIndex = 24
        Me.lblBranchName.Text = "Branch Name"
        '
        'dgvChequeList
        '
        Me.dgvChequeList.AllowUserToAddRows = False
        Me.dgvChequeList.AllowUserToDeleteRows = False
        Me.dgvChequeList.AllowUserToResizeColumns = False
        Me.dgvChequeList.AllowUserToResizeRows = False
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvChequeList.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.dgvChequeList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvChequeList.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvChequeList.Location = New System.Drawing.Point(14, 37)
        Me.dgvChequeList.MultiSelect = False
        Me.dgvChequeList.Name = "dgvChequeList"
        Me.dgvChequeList.RowHeadersWidth = 25
        Me.dgvChequeList.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.dgvChequeList.RowTemplate.Height = 18
        Me.dgvChequeList.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvChequeList.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgvChequeList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvChequeList.Size = New System.Drawing.Size(399, 170)
        Me.dgvChequeList.TabIndex = 13
        Me.dgvChequeList.TabStop = False
        '
        'dtpFromDate
        '
        Me.dtpFromDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFromDate.Location = New System.Drawing.Point(104, 66)
        Me.dtpFromDate.Name = "dtpFromDate"
        Me.dtpFromDate.Size = New System.Drawing.Size(85, 20)
        Me.dtpFromDate.TabIndex = 5
        '
        'dtpToDate
        '
        Me.dtpToDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpToDate.Location = New System.Drawing.Point(223, 66)
        Me.dtpToDate.Name = "dtpToDate"
        Me.dtpToDate.Size = New System.Drawing.Size(85, 20)
        Me.dtpToDate.TabIndex = 7
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(11, 69)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(70, 13)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Cheque Date"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(195, 69)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(20, 13)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "To"
        '
        'btnShow
        '
        Me.btnShow.Location = New System.Drawing.Point(333, 60)
        Me.btnShow.Name = "btnShow"
        Me.btnShow.Size = New System.Drawing.Size(80, 26)
        Me.btnShow.TabIndex = 8
        Me.btnShow.Text = "Show"
        Me.btnShow.UseVisualStyleBackColor = True
        '
        'gpbChequeList
        '
        Me.gpbChequeList.Controls.Add(Me.lblTotalAmount)
        Me.gpbChequeList.Controls.Add(Me.txtSelectXrow)
        Me.gpbChequeList.Controls.Add(Me.lblSelectRow)
        Me.gpbChequeList.Controls.Add(Me.lblSelectFirstXRows)
        Me.gpbChequeList.Controls.Add(Me.lblCheckedCount)
        Me.gpbChequeList.Controls.Add(Me.Label7)
        Me.gpbChequeList.Controls.Add(Me.Label4)
        Me.gpbChequeList.Controls.Add(Me.lblLabel11)
        Me.gpbChequeList.Controls.Add(Me.lblLabel10)
        Me.gpbChequeList.Controls.Add(Me.lblLabel9)
        Me.gpbChequeList.Controls.Add(Me.lblLabel8)
        Me.gpbChequeList.Controls.Add(Me.lblLabel7)
        Me.gpbChequeList.Controls.Add(Me.lblLabel6)
        Me.gpbChequeList.Controls.Add(Me.lblLabel5)
        Me.gpbChequeList.Controls.Add(Me.lblLabel4)
        Me.gpbChequeList.Controls.Add(Me.lblValueChequeDate)
        Me.gpbChequeList.Controls.Add(Me.lblChequeDate)
        Me.gpbChequeList.Controls.Add(Me.lblValueBranch)
        Me.gpbChequeList.Controls.Add(Me.lblBranch)
        Me.gpbChequeList.Controls.Add(Me.lblValueBank)
        Me.gpbChequeList.Controls.Add(Me.lblBank)
        Me.gpbChequeList.Controls.Add(Me.lblValueChequeNumber)
        Me.gpbChequeList.Controls.Add(Me.lblChequeNumber)
        Me.gpbChequeList.Controls.Add(Me.lblValuePurpose)
        Me.gpbChequeList.Controls.Add(Me.lblPurpose)
        Me.gpbChequeList.Controls.Add(Me.lblValueInstallNumber)
        Me.gpbChequeList.Controls.Add(Me.lblInstallNumber)
        Me.gpbChequeList.Controls.Add(Me.lblValueClientName)
        Me.gpbChequeList.Controls.Add(Me.lblClientName)
        Me.gpbChequeList.Controls.Add(Me.lblValueLoanNumber)
        Me.gpbChequeList.Controls.Add(Me.lblLoanNumber)
        Me.gpbChequeList.Controls.Add(Me.dtpDepositDate)
        Me.gpbChequeList.Controls.Add(Me.lblDepositDate)
        Me.gpbChequeList.Controls.Add(Me.lblDepositBank)
        Me.gpbChequeList.Controls.Add(Me.lblRecordCount)
        Me.gpbChequeList.Controls.Add(Me.cmbDepositBank)
        Me.gpbChequeList.Controls.Add(Me.lblNoOfRecords)
        Me.gpbChequeList.Controls.Add(Me.chkAllSelect)
        Me.gpbChequeList.Controls.Add(Me.dgvChequeList)
        Me.gpbChequeList.Location = New System.Drawing.Point(12, 128)
        Me.gpbChequeList.Name = "gpbChequeList"
        Me.gpbChequeList.Size = New System.Drawing.Size(683, 283)
        Me.gpbChequeList.TabIndex = 9
        Me.gpbChequeList.TabStop = False
        '
        'lblTotalAmount
        '
        Me.lblTotalAmount.Location = New System.Drawing.Point(167, 210)
        Me.lblTotalAmount.Name = "lblTotalAmount"
        Me.lblTotalAmount.Size = New System.Drawing.Size(228, 13)
        Me.lblTotalAmount.TabIndex = 34
        Me.lblTotalAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtSelectXrow
        '
        Me.txtSelectXrow.Location = New System.Drawing.Point(339, 14)
        Me.txtSelectXrow.Name = "txtSelectXrow"
        Me.txtSelectXrow.Size = New System.Drawing.Size(39, 20)
        Me.txtSelectXrow.TabIndex = 33
        '
        'lblSelectRow
        '
        Me.lblSelectRow.AutoSize = True
        Me.lblSelectRow.Location = New System.Drawing.Point(381, 17)
        Me.lblSelectRow.Name = "lblSelectRow"
        Me.lblSelectRow.Size = New System.Drawing.Size(35, 13)
        Me.lblSelectRow.TabIndex = 32
        Me.lblSelectRow.Text = "row(s)"
        '
        'lblSelectFirstXRows
        '
        Me.lblSelectFirstXRows.AutoSize = True
        Me.lblSelectFirstXRows.Location = New System.Drawing.Point(281, 17)
        Me.lblSelectFirstXRows.Name = "lblSelectFirstXRows"
        Me.lblSelectFirstXRows.Size = New System.Drawing.Size(56, 13)
        Me.lblSelectFirstXRows.TabIndex = 32
        Me.lblSelectFirstXRows.Text = "Select first"
        '
        'lblCheckedCount
        '
        Me.lblCheckedCount.Location = New System.Drawing.Point(11, 210)
        Me.lblCheckedCount.Name = "lblCheckedCount"
        Me.lblCheckedCount.Size = New System.Drawing.Size(178, 13)
        Me.lblCheckedCount.TabIndex = 31
        Me.lblCheckedCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(89, 233)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(10, 13)
        Me.Label7.TabIndex = 29
        Me.Label7.Text = ":"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(89, 257)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(10, 13)
        Me.Label4.TabIndex = 28
        Me.Label4.Text = ":"
        '
        'lblLabel11
        '
        Me.lblLabel11.AutoSize = True
        Me.lblLabel11.Location = New System.Drawing.Point(510, 191)
        Me.lblLabel11.Name = "lblLabel11"
        Me.lblLabel11.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel11.TabIndex = 27
        Me.lblLabel11.Text = ":"
        '
        'lblLabel10
        '
        Me.lblLabel10.AutoSize = True
        Me.lblLabel10.Location = New System.Drawing.Point(511, 170)
        Me.lblLabel10.Name = "lblLabel10"
        Me.lblLabel10.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel10.TabIndex = 27
        Me.lblLabel10.Text = ":"
        '
        'lblLabel9
        '
        Me.lblLabel9.AutoSize = True
        Me.lblLabel9.Location = New System.Drawing.Point(510, 149)
        Me.lblLabel9.Name = "lblLabel9"
        Me.lblLabel9.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel9.TabIndex = 27
        Me.lblLabel9.Text = ":"
        '
        'lblLabel8
        '
        Me.lblLabel8.AutoSize = True
        Me.lblLabel8.Location = New System.Drawing.Point(510, 128)
        Me.lblLabel8.Name = "lblLabel8"
        Me.lblLabel8.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel8.TabIndex = 27
        Me.lblLabel8.Text = ":"
        '
        'lblLabel7
        '
        Me.lblLabel7.AutoSize = True
        Me.lblLabel7.Location = New System.Drawing.Point(510, 107)
        Me.lblLabel7.Name = "lblLabel7"
        Me.lblLabel7.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel7.TabIndex = 27
        Me.lblLabel7.Text = ":"
        '
        'lblLabel6
        '
        Me.lblLabel6.AutoSize = True
        Me.lblLabel6.Location = New System.Drawing.Point(510, 86)
        Me.lblLabel6.Name = "lblLabel6"
        Me.lblLabel6.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel6.TabIndex = 27
        Me.lblLabel6.Text = ":"
        '
        'lblLabel5
        '
        Me.lblLabel5.AutoSize = True
        Me.lblLabel5.Location = New System.Drawing.Point(510, 65)
        Me.lblLabel5.Name = "lblLabel5"
        Me.lblLabel5.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel5.TabIndex = 27
        Me.lblLabel5.Text = ":"
        '
        'lblLabel4
        '
        Me.lblLabel4.AutoSize = True
        Me.lblLabel4.Location = New System.Drawing.Point(510, 44)
        Me.lblLabel4.Name = "lblLabel4"
        Me.lblLabel4.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel4.TabIndex = 27
        Me.lblLabel4.Text = ":"
        '
        'lblValueChequeDate
        '
        Me.lblValueChequeDate.AutoSize = True
        Me.lblValueChequeDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblValueChequeDate.Location = New System.Drawing.Point(526, 191)
        Me.lblValueChequeDate.Name = "lblValueChequeDate"
        Me.lblValueChequeDate.Size = New System.Drawing.Size(70, 13)
        Me.lblValueChequeDate.TabIndex = 26
        Me.lblValueChequeDate.Text = "Cheque Date"
        '
        'lblChequeDate
        '
        Me.lblChequeDate.AutoSize = True
        Me.lblChequeDate.Location = New System.Drawing.Point(430, 191)
        Me.lblChequeDate.Name = "lblChequeDate"
        Me.lblChequeDate.Size = New System.Drawing.Size(70, 13)
        Me.lblChequeDate.TabIndex = 26
        Me.lblChequeDate.Text = "Cheque Date"
        '
        'lblValueBranch
        '
        Me.lblValueBranch.Location = New System.Drawing.Point(526, 170)
        Me.lblValueBranch.Name = "lblValueBranch"
        Me.lblValueBranch.Size = New System.Drawing.Size(145, 13)
        Me.lblValueBranch.TabIndex = 25
        Me.lblValueBranch.Text = "Branch"
        '
        'lblBranch
        '
        Me.lblBranch.AutoSize = True
        Me.lblBranch.Location = New System.Drawing.Point(430, 170)
        Me.lblBranch.Name = "lblBranch"
        Me.lblBranch.Size = New System.Drawing.Size(41, 13)
        Me.lblBranch.TabIndex = 25
        Me.lblBranch.Text = "Branch"
        '
        'lblValueBank
        '
        Me.lblValueBank.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblValueBank.Location = New System.Drawing.Point(526, 149)
        Me.lblValueBank.Name = "lblValueBank"
        Me.lblValueBank.Size = New System.Drawing.Size(145, 13)
        Me.lblValueBank.TabIndex = 24
        Me.lblValueBank.Text = "Bank"
        '
        'lblBank
        '
        Me.lblBank.AutoSize = True
        Me.lblBank.Location = New System.Drawing.Point(430, 149)
        Me.lblBank.Name = "lblBank"
        Me.lblBank.Size = New System.Drawing.Size(32, 13)
        Me.lblBank.TabIndex = 24
        Me.lblBank.Text = "Bank"
        '
        'lblValueChequeNumber
        '
        Me.lblValueChequeNumber.Location = New System.Drawing.Point(526, 128)
        Me.lblValueChequeNumber.Name = "lblValueChequeNumber"
        Me.lblValueChequeNumber.Size = New System.Drawing.Size(145, 13)
        Me.lblValueChequeNumber.TabIndex = 23
        Me.lblValueChequeNumber.Text = "Cheque Number"
        '
        'lblChequeNumber
        '
        Me.lblChequeNumber.AutoSize = True
        Me.lblChequeNumber.Location = New System.Drawing.Point(430, 128)
        Me.lblChequeNumber.Name = "lblChequeNumber"
        Me.lblChequeNumber.Size = New System.Drawing.Size(84, 13)
        Me.lblChequeNumber.TabIndex = 23
        Me.lblChequeNumber.Text = "Cheque Number"
        '
        'lblValuePurpose
        '
        Me.lblValuePurpose.AutoSize = True
        Me.lblValuePurpose.Location = New System.Drawing.Point(526, 107)
        Me.lblValuePurpose.Name = "lblValuePurpose"
        Me.lblValuePurpose.Size = New System.Drawing.Size(46, 13)
        Me.lblValuePurpose.TabIndex = 22
        Me.lblValuePurpose.Text = "Purpose"
        '
        'lblPurpose
        '
        Me.lblPurpose.AutoSize = True
        Me.lblPurpose.Location = New System.Drawing.Point(430, 107)
        Me.lblPurpose.Name = "lblPurpose"
        Me.lblPurpose.Size = New System.Drawing.Size(46, 13)
        Me.lblPurpose.TabIndex = 22
        Me.lblPurpose.Text = "Purpose"
        '
        'lblValueInstallNumber
        '
        Me.lblValueInstallNumber.AutoSize = True
        Me.lblValueInstallNumber.Location = New System.Drawing.Point(526, 86)
        Me.lblValueInstallNumber.Name = "lblValueInstallNumber"
        Me.lblValueInstallNumber.Size = New System.Drawing.Size(74, 13)
        Me.lblValueInstallNumber.TabIndex = 21
        Me.lblValueInstallNumber.Text = "Install Number"
        '
        'lblInstallNumber
        '
        Me.lblInstallNumber.AutoSize = True
        Me.lblInstallNumber.Location = New System.Drawing.Point(430, 86)
        Me.lblInstallNumber.Name = "lblInstallNumber"
        Me.lblInstallNumber.Size = New System.Drawing.Size(74, 13)
        Me.lblInstallNumber.TabIndex = 21
        Me.lblInstallNumber.Text = "Install Number"
        '
        'lblValueClientName
        '
        Me.lblValueClientName.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblValueClientName.Location = New System.Drawing.Point(526, 65)
        Me.lblValueClientName.Name = "lblValueClientName"
        Me.lblValueClientName.Size = New System.Drawing.Size(145, 13)
        Me.lblValueClientName.TabIndex = 20
        Me.lblValueClientName.Text = "Client Name"
        '
        'lblClientName
        '
        Me.lblClientName.AutoSize = True
        Me.lblClientName.Location = New System.Drawing.Point(430, 65)
        Me.lblClientName.Name = "lblClientName"
        Me.lblClientName.Size = New System.Drawing.Size(64, 13)
        Me.lblClientName.TabIndex = 20
        Me.lblClientName.Text = "Client Name"
        '
        'lblValueLoanNumber
        '
        Me.lblValueLoanNumber.AutoSize = True
        Me.lblValueLoanNumber.Location = New System.Drawing.Point(526, 44)
        Me.lblValueLoanNumber.Name = "lblValueLoanNumber"
        Me.lblValueLoanNumber.Size = New System.Drawing.Size(71, 13)
        Me.lblValueLoanNumber.TabIndex = 19
        Me.lblValueLoanNumber.Text = "Loan Number"
        '
        'lblLoanNumber
        '
        Me.lblLoanNumber.AutoSize = True
        Me.lblLoanNumber.Location = New System.Drawing.Point(430, 44)
        Me.lblLoanNumber.Name = "lblLoanNumber"
        Me.lblLoanNumber.Size = New System.Drawing.Size(71, 13)
        Me.lblLoanNumber.TabIndex = 19
        Me.lblLoanNumber.Text = "Loan Number"
        '
        'dtpDepositDate
        '
        Me.dtpDepositDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpDepositDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDepositDate.Location = New System.Drawing.Point(104, 232)
        Me.dtpDepositDate.Name = "dtpDepositDate"
        Me.dtpDepositDate.Size = New System.Drawing.Size(85, 20)
        Me.dtpDepositDate.TabIndex = 16
        '
        'lblDepositDate
        '
        Me.lblDepositDate.AutoSize = True
        Me.lblDepositDate.Location = New System.Drawing.Point(11, 233)
        Me.lblDepositDate.Name = "lblDepositDate"
        Me.lblDepositDate.Size = New System.Drawing.Size(69, 13)
        Me.lblDepositDate.TabIndex = 15
        Me.lblDepositDate.Text = "Deposit Date"
        '
        'lblDepositBank
        '
        Me.lblDepositBank.AutoSize = True
        Me.lblDepositBank.Location = New System.Drawing.Point(11, 257)
        Me.lblDepositBank.Name = "lblDepositBank"
        Me.lblDepositBank.Size = New System.Drawing.Size(71, 13)
        Me.lblDepositBank.TabIndex = 17
        Me.lblDepositBank.Text = "Choose Bank"
        '
        'lblRecordCount
        '
        Me.lblRecordCount.AutoSize = True
        Me.lblRecordCount.Location = New System.Drawing.Point(102, 17)
        Me.lblRecordCount.Name = "lblRecordCount"
        Me.lblRecordCount.Size = New System.Drawing.Size(13, 13)
        Me.lblRecordCount.TabIndex = 11
        Me.lblRecordCount.Text = "0"
        '
        'cmbDepositBank
        '
        Me.cmbDepositBank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDepositBank.FormattingEnabled = True
        Me.cmbDepositBank.ItemHeight = 13
        Me.cmbDepositBank.Location = New System.Drawing.Point(105, 254)
        Me.cmbDepositBank.Name = "cmbDepositBank"
        Me.cmbDepositBank.Size = New System.Drawing.Size(308, 21)
        Me.cmbDepositBank.TabIndex = 18
        '
        'btnProcess
        '
        Me.btnProcess.Location = New System.Drawing.Point(517, 418)
        Me.btnProcess.Name = "btnProcess"
        Me.btnProcess.Size = New System.Drawing.Size(80, 26)
        Me.btnProcess.TabIndex = 20
        Me.btnProcess.Text = "Process"
        Me.btnProcess.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(603, 418)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(80, 26)
        Me.btnClose.TabIndex = 21
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'rbtFreshCheque
        '
        Me.rbtFreshCheque.AutoSize = True
        Me.rbtFreshCheque.Checked = True
        Me.rbtFreshCheque.Location = New System.Drawing.Point(26, 12)
        Me.rbtFreshCheque.Name = "rbtFreshCheque"
        Me.rbtFreshCheque.Size = New System.Drawing.Size(91, 17)
        Me.rbtFreshCheque.TabIndex = 0
        Me.rbtFreshCheque.TabStop = True
        Me.rbtFreshCheque.Text = "Fresh Cheque"
        Me.rbtFreshCheque.UseVisualStyleBackColor = True
        '
        'rbtDishonorCheque
        '
        Me.rbtDishonorCheque.AutoSize = True
        Me.rbtDishonorCheque.Location = New System.Drawing.Point(148, 12)
        Me.rbtDishonorCheque.Name = "rbtDishonorCheque"
        Me.rbtDishonorCheque.Size = New System.Drawing.Size(119, 17)
        Me.rbtDishonorCheque.TabIndex = 1
        Me.rbtDishonorCheque.Text = "Dishonored Cheque"
        Me.rbtDishonorCheque.UseVisualStyleBackColor = True
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(87, 67)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(10, 13)
        Me.Label8.TabIndex = 25
        Me.Label8.Text = ":"
        '
        'panelCheque
        '
        Me.panelCheque.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.panelCheque.Controls.Add(Me.gpbChequeInfo)
        Me.panelCheque.Controls.Add(Me.btnUpdate)
        Me.panelCheque.Controls.Add(Me.btnCancel)
        Me.panelCheque.Location = New System.Drawing.Point(208, 187)
        Me.panelCheque.Name = "panelCheque"
        Me.panelCheque.Size = New System.Drawing.Size(482, 152)
        Me.panelCheque.TabIndex = 26
        '
        'gpbChequeInfo
        '
        Me.gpbChequeInfo.Controls.Add(Me.txtEditACNumber)
        Me.gpbChequeInfo.Controls.Add(Me.txtEditBranch)
        Me.gpbChequeInfo.Controls.Add(Me.txtEditBank)
        Me.gpbChequeInfo.Controls.Add(Me.txtEditChequeNumber)
        Me.gpbChequeInfo.Controls.Add(Me.txtEditAmount)
        Me.gpbChequeInfo.Controls.Add(Me.dtpEditDate)
        Me.gpbChequeInfo.Controls.Add(Me.lblEditACNumber)
        Me.gpbChequeInfo.Controls.Add(Me.lblEditBranch)
        Me.gpbChequeInfo.Controls.Add(Me.lblColon17)
        Me.gpbChequeInfo.Controls.Add(Me.lblColon16)
        Me.gpbChequeInfo.Controls.Add(Me.lblColon14)
        Me.gpbChequeInfo.Controls.Add(Me.lblColon13)
        Me.gpbChequeInfo.Controls.Add(Me.lblColon12)
        Me.gpbChequeInfo.Controls.Add(Me.lblColon15)
        Me.gpbChequeInfo.Controls.Add(Me.lblEditBank)
        Me.gpbChequeInfo.Controls.Add(Me.lblEditChqNumber)
        Me.gpbChequeInfo.Controls.Add(Me.lblEditAmount)
        Me.gpbChequeInfo.Controls.Add(Me.lblEditDate)
        Me.gpbChequeInfo.Location = New System.Drawing.Point(9, 5)
        Me.gpbChequeInfo.Name = "gpbChequeInfo"
        Me.gpbChequeInfo.Size = New System.Drawing.Size(459, 105)
        Me.gpbChequeInfo.TabIndex = 1
        Me.gpbChequeInfo.TabStop = False
        '
        'txtEditACNumber
        '
        Me.txtEditACNumber.Location = New System.Drawing.Point(321, 75)
        Me.txtEditACNumber.Name = "txtEditACNumber"
        Me.txtEditACNumber.Size = New System.Drawing.Size(124, 20)
        Me.txtEditACNumber.TabIndex = 3
        '
        'txtEditBranch
        '
        Me.txtEditBranch.Location = New System.Drawing.Point(321, 46)
        Me.txtEditBranch.Name = "txtEditBranch"
        Me.txtEditBranch.Size = New System.Drawing.Size(124, 20)
        Me.txtEditBranch.TabIndex = 3
        '
        'txtEditBank
        '
        Me.txtEditBank.Location = New System.Drawing.Point(321, 17)
        Me.txtEditBank.Name = "txtEditBank"
        Me.txtEditBank.Size = New System.Drawing.Size(124, 20)
        Me.txtEditBank.TabIndex = 3
        '
        'txtEditChequeNumber
        '
        Me.txtEditChequeNumber.Location = New System.Drawing.Point(108, 75)
        Me.txtEditChequeNumber.Name = "txtEditChequeNumber"
        Me.txtEditChequeNumber.Size = New System.Drawing.Size(113, 20)
        Me.txtEditChequeNumber.TabIndex = 3
        '
        'txtEditAmount
        '
        Me.txtEditAmount.Location = New System.Drawing.Point(108, 46)
        Me.txtEditAmount.Name = "txtEditAmount"
        Me.txtEditAmount.Size = New System.Drawing.Size(113, 20)
        Me.txtEditAmount.TabIndex = 3
        '
        'dtpEditDate
        '
        Me.dtpEditDate.CustomFormat = "dd-MMM-yyyyy"
        Me.dtpEditDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpEditDate.Location = New System.Drawing.Point(108, 17)
        Me.dtpEditDate.Name = "dtpEditDate"
        Me.dtpEditDate.Size = New System.Drawing.Size(89, 20)
        Me.dtpEditDate.TabIndex = 2
        '
        'lblEditACNumber
        '
        Me.lblEditACNumber.AutoSize = True
        Me.lblEditACNumber.Location = New System.Drawing.Point(235, 78)
        Me.lblEditACNumber.Name = "lblEditACNumber"
        Me.lblEditACNumber.Size = New System.Drawing.Size(66, 13)
        Me.lblEditACNumber.TabIndex = 1
        Me.lblEditACNumber.Text = "A/C Number"
        '
        'lblEditBranch
        '
        Me.lblEditBranch.AutoSize = True
        Me.lblEditBranch.Location = New System.Drawing.Point(235, 49)
        Me.lblEditBranch.Name = "lblEditBranch"
        Me.lblEditBranch.Size = New System.Drawing.Size(41, 13)
        Me.lblEditBranch.TabIndex = 1
        Me.lblEditBranch.Text = "Branch"
        '
        'lblColon17
        '
        Me.lblColon17.AutoSize = True
        Me.lblColon17.Location = New System.Drawing.Point(306, 78)
        Me.lblColon17.Name = "lblColon17"
        Me.lblColon17.Size = New System.Drawing.Size(10, 13)
        Me.lblColon17.TabIndex = 1
        Me.lblColon17.Text = ":"
        '
        'lblColon16
        '
        Me.lblColon16.AutoSize = True
        Me.lblColon16.Location = New System.Drawing.Point(305, 49)
        Me.lblColon16.Name = "lblColon16"
        Me.lblColon16.Size = New System.Drawing.Size(10, 13)
        Me.lblColon16.TabIndex = 1
        Me.lblColon16.Text = ":"
        '
        'lblColon14
        '
        Me.lblColon14.AutoSize = True
        Me.lblColon14.Location = New System.Drawing.Point(92, 78)
        Me.lblColon14.Name = "lblColon14"
        Me.lblColon14.Size = New System.Drawing.Size(10, 13)
        Me.lblColon14.TabIndex = 1
        Me.lblColon14.Text = ":"
        '
        'lblColon13
        '
        Me.lblColon13.AutoSize = True
        Me.lblColon13.Location = New System.Drawing.Point(92, 49)
        Me.lblColon13.Name = "lblColon13"
        Me.lblColon13.Size = New System.Drawing.Size(10, 13)
        Me.lblColon13.TabIndex = 1
        Me.lblColon13.Text = ":"
        '
        'lblColon12
        '
        Me.lblColon12.AutoSize = True
        Me.lblColon12.Location = New System.Drawing.Point(92, 18)
        Me.lblColon12.Name = "lblColon12"
        Me.lblColon12.Size = New System.Drawing.Size(10, 13)
        Me.lblColon12.TabIndex = 1
        Me.lblColon12.Text = ":"
        '
        'lblColon15
        '
        Me.lblColon15.AutoSize = True
        Me.lblColon15.Location = New System.Drawing.Point(305, 17)
        Me.lblColon15.Name = "lblColon15"
        Me.lblColon15.Size = New System.Drawing.Size(10, 13)
        Me.lblColon15.TabIndex = 1
        Me.lblColon15.Text = ":"
        '
        'lblEditBank
        '
        Me.lblEditBank.AutoSize = True
        Me.lblEditBank.Location = New System.Drawing.Point(235, 17)
        Me.lblEditBank.Name = "lblEditBank"
        Me.lblEditBank.Size = New System.Drawing.Size(32, 13)
        Me.lblEditBank.TabIndex = 1
        Me.lblEditBank.Text = "Bank"
        '
        'lblEditChqNumber
        '
        Me.lblEditChqNumber.AutoSize = True
        Me.lblEditChqNumber.Location = New System.Drawing.Point(11, 78)
        Me.lblEditChqNumber.Name = "lblEditChqNumber"
        Me.lblEditChqNumber.Size = New System.Drawing.Size(84, 13)
        Me.lblEditChqNumber.TabIndex = 0
        Me.lblEditChqNumber.Text = "Cheque Number"
        '
        'lblEditAmount
        '
        Me.lblEditAmount.AutoSize = True
        Me.lblEditAmount.Location = New System.Drawing.Point(11, 48)
        Me.lblEditAmount.Name = "lblEditAmount"
        Me.lblEditAmount.Size = New System.Drawing.Size(43, 13)
        Me.lblEditAmount.TabIndex = 0
        Me.lblEditAmount.Text = "Amount"
        '
        'lblEditDate
        '
        Me.lblEditDate.AutoSize = True
        Me.lblEditDate.Location = New System.Drawing.Point(11, 18)
        Me.lblEditDate.Name = "lblEditDate"
        Me.lblEditDate.Size = New System.Drawing.Size(70, 13)
        Me.lblEditDate.TabIndex = 0
        Me.lblEditDate.Text = "Cheque Date"
        '
        'btnUpdate
        '
        Me.btnUpdate.Location = New System.Drawing.Point(286, 116)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(80, 26)
        Me.btnUpdate.TabIndex = 0
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'btnCancel
        '
        Me.btnCancel.Location = New System.Drawing.Point(374, 116)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(80, 26)
        Me.btnCancel.TabIndex = 0
        Me.btnCancel.Text = "Cancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblBranchName)
        Me.GroupBox1.Controls.Add(Me.dtpFromDate)
        Me.GroupBox1.Controls.Add(Me.btnShow)
        Me.GroupBox1.Controls.Add(Me.dtpToDate)
        Me.GroupBox1.Controls.Add(Me.cmbBranchName)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.lblProduct)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.cmbProduct)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 29)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(427, 93)
        Me.GroupBox1.TabIndex = 30
        Me.GroupBox1.TabStop = False
        '
        'frmChequeSend
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(707, 454)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.panelCheque)
        Me.Controls.Add(Me.rbtDishonorCheque)
        Me.Controls.Add(Me.rbtFreshCheque)
        Me.Controls.Add(Me.btnProcess)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.gpbChequeList)
        Me.Controls.Add(Me.gpbSearchOption)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmChequeSend"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Cheque Send to Bank"
        Me.gpbSearchOption.ResumeLayout(False)
        Me.gpbSearchOption.PerformLayout()
        CType(Me.dgvChequeList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gpbChequeList.ResumeLayout(False)
        Me.gpbChequeList.PerformLayout()
        Me.panelCheque.ResumeLayout(False)
        Me.gpbChequeInfo.ResumeLayout(False)
        Me.gpbChequeInfo.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblNoOfRecords As System.Windows.Forms.Label
    Friend WithEvents chkAllSelect As System.Windows.Forms.CheckBox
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
    Friend WithEvents dgvChequeList As System.Windows.Forms.DataGridView
    Friend WithEvents dtpFromDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpToDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents gpbChequeList As System.Windows.Forms.GroupBox
    Friend WithEvents btnProcess As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents rbtFreshCheque As System.Windows.Forms.RadioButton
    Friend WithEvents rbtDishonorCheque As System.Windows.Forms.RadioButton
    Friend WithEvents btnShow As System.Windows.Forms.Button
    Friend WithEvents lblRecordCount As System.Windows.Forms.Label
    Friend WithEvents lblDepositDate As System.Windows.Forms.Label
    Friend WithEvents dtpDepositDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblDepositBank As System.Windows.Forms.Label
    Friend WithEvents cmbDepositBank As System.Windows.Forms.ComboBox
    Friend WithEvents lblLoanNumber As System.Windows.Forms.Label
    Friend WithEvents lblChequeDate As System.Windows.Forms.Label
    Friend WithEvents lblBranch As System.Windows.Forms.Label
    Friend WithEvents lblBank As System.Windows.Forms.Label
    Friend WithEvents lblChequeNumber As System.Windows.Forms.Label
    Friend WithEvents lblPurpose As System.Windows.Forms.Label
    Friend WithEvents lblInstallNumber As System.Windows.Forms.Label
    Friend WithEvents lblClientName As System.Windows.Forms.Label
    Friend WithEvents lblLabel11 As System.Windows.Forms.Label
    Friend WithEvents lblLabel10 As System.Windows.Forms.Label
    Friend WithEvents lblLabel9 As System.Windows.Forms.Label
    Friend WithEvents lblLabel8 As System.Windows.Forms.Label
    Friend WithEvents lblLabel7 As System.Windows.Forms.Label
    Friend WithEvents lblLabel6 As System.Windows.Forms.Label
    Friend WithEvents lblLabel5 As System.Windows.Forms.Label
    Friend WithEvents lblLabel4 As System.Windows.Forms.Label
    Friend WithEvents lblValueChequeDate As System.Windows.Forms.Label
    Friend WithEvents lblValueBranch As System.Windows.Forms.Label
    Friend WithEvents lblValueBank As System.Windows.Forms.Label
    Friend WithEvents lblValueChequeNumber As System.Windows.Forms.Label
    Friend WithEvents lblValuePurpose As System.Windows.Forms.Label
    Friend WithEvents lblValueInstallNumber As System.Windows.Forms.Label
    Friend WithEvents lblValueClientName As System.Windows.Forms.Label
    Friend WithEvents lblValueLoanNumber As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents cmbChequeBank As System.Windows.Forms.ComboBox
    Friend WithEvents lblChequeBank As System.Windows.Forms.Label
    Friend WithEvents panelCheque As System.Windows.Forms.Panel
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents gpbChequeInfo As System.Windows.Forms.GroupBox
    Friend WithEvents lblEditChqNumber As System.Windows.Forms.Label
    Friend WithEvents lblEditAmount As System.Windows.Forms.Label
    Friend WithEvents lblEditDate As System.Windows.Forms.Label
    Friend WithEvents txtEditACNumber As System.Windows.Forms.TextBox
    Friend WithEvents txtEditBranch As System.Windows.Forms.TextBox
    Friend WithEvents txtEditBank As System.Windows.Forms.TextBox
    Friend WithEvents txtEditChequeNumber As System.Windows.Forms.TextBox
    Friend WithEvents txtEditAmount As System.Windows.Forms.TextBox
    Friend WithEvents dtpEditDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblEditACNumber As System.Windows.Forms.Label
    Friend WithEvents lblEditBranch As System.Windows.Forms.Label
    Friend WithEvents lblEditBank As System.Windows.Forms.Label
    Friend WithEvents lblColon17 As System.Windows.Forms.Label
    Friend WithEvents lblColon16 As System.Windows.Forms.Label
    Friend WithEvents lblColon14 As System.Windows.Forms.Label
    Friend WithEvents lblColon13 As System.Windows.Forms.Label
    Friend WithEvents lblColon12 As System.Windows.Forms.Label
    Friend WithEvents lblColon15 As System.Windows.Forms.Label
    Friend WithEvents lblCheckedCount As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents txtSelectXrow As System.Windows.Forms.TextBox
    Friend WithEvents lblSelectRow As System.Windows.Forms.Label
    Friend WithEvents lblSelectFirstXRows As System.Windows.Forms.Label
    Friend WithEvents lblTotalAmount As System.Windows.Forms.Label
End Class
