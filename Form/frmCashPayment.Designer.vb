<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCashPayment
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
        Me.gpbMoneyReceipt = New System.Windows.Forms.GroupBox
        Me.ckbSelf = New System.Windows.Forms.CheckBox
        Me.cmbDueMonth = New System.Windows.Forms.ComboBox
        Me.lblLabel2 = New System.Windows.Forms.Label
        Me.btnAddGrid = New System.Windows.Forms.Button
        Me.btnDelete = New System.Windows.Forms.Button
        Me.lblLabel5 = New System.Windows.Forms.Label
        Me.lblDueMonth = New System.Windows.Forms.Label
        Me.dgvPaymentList = New System.Windows.Forms.DataGridView
        Me.lblTotalAmount = New System.Windows.Forms.Label
        Me.lblAmount = New System.Windows.Forms.Label
        Me.cmbPurpose = New System.Windows.Forms.ComboBox
        Me.lblPurpose = New System.Windows.Forms.Label
        Me.txtAddress = New System.Windows.Forms.TextBox
        Me.lblLabel4 = New System.Windows.Forms.Label
        Me.lblLabel3 = New System.Windows.Forms.Label
        Me.lblLabel1 = New System.Windows.Forms.Label
        Me.lblLabel7 = New System.Windows.Forms.Label
        Me.lblLabel6 = New System.Windows.Forms.Label
        Me.lblAddress = New System.Windows.Forms.Label
        Me.lblPhoneNo = New System.Windows.Forms.Label
        Me.lblPaymentBy = New System.Windows.Forms.Label
        Me.txtTotalAmount = New System.Windows.Forms.TextBox
        Me.txtAmount = New System.Windows.Forms.TextBox
        Me.txtPhoneNo = New System.Windows.Forms.TextBox
        Me.txtPaymentBy = New System.Windows.Forms.TextBox
        Me.lblMoneyReceipt = New System.Windows.Forms.Label
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnPost = New System.Windows.Forms.Button
        Me.lblLoanNo = New System.Windows.Forms.Label
        Me.dgvScheduleList = New System.Windows.Forms.DataGridView
        Me.txtLoanNo = New System.Windows.Forms.TextBox
        Me.dtpPayDate = New System.Windows.Forms.DateTimePicker
        Me.lblDate = New System.Windows.Forms.Label
        Me.lblCustomerName = New System.Windows.Forms.Label
        Me.pnlBank = New System.Windows.Forms.Panel
        Me.btnCancel = New System.Windows.Forms.Button
        Me.btnOk = New System.Windows.Forms.Button
        Me.cmbBankName = New System.Windows.Forms.ComboBox
        Me.lblBankName = New System.Windows.Forms.Label
        Me.gpbMoneyReceipt.SuspendLayout()
        CType(Me.dgvPaymentList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvScheduleList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlBank.SuspendLayout()
        Me.SuspendLayout()
        '
        'gpbMoneyReceipt
        '
        Me.gpbMoneyReceipt.Controls.Add(Me.ckbSelf)
        Me.gpbMoneyReceipt.Controls.Add(Me.cmbDueMonth)
        Me.gpbMoneyReceipt.Controls.Add(Me.lblLabel2)
        Me.gpbMoneyReceipt.Controls.Add(Me.btnAddGrid)
        Me.gpbMoneyReceipt.Controls.Add(Me.btnDelete)
        Me.gpbMoneyReceipt.Controls.Add(Me.lblLabel5)
        Me.gpbMoneyReceipt.Controls.Add(Me.lblDueMonth)
        Me.gpbMoneyReceipt.Controls.Add(Me.dgvPaymentList)
        Me.gpbMoneyReceipt.Controls.Add(Me.lblTotalAmount)
        Me.gpbMoneyReceipt.Controls.Add(Me.lblAmount)
        Me.gpbMoneyReceipt.Controls.Add(Me.cmbPurpose)
        Me.gpbMoneyReceipt.Controls.Add(Me.lblPurpose)
        Me.gpbMoneyReceipt.Controls.Add(Me.txtAddress)
        Me.gpbMoneyReceipt.Controls.Add(Me.lblLabel4)
        Me.gpbMoneyReceipt.Controls.Add(Me.lblLabel3)
        Me.gpbMoneyReceipt.Controls.Add(Me.lblLabel1)
        Me.gpbMoneyReceipt.Controls.Add(Me.lblLabel7)
        Me.gpbMoneyReceipt.Controls.Add(Me.lblLabel6)
        Me.gpbMoneyReceipt.Controls.Add(Me.lblAddress)
        Me.gpbMoneyReceipt.Controls.Add(Me.lblPhoneNo)
        Me.gpbMoneyReceipt.Controls.Add(Me.lblPaymentBy)
        Me.gpbMoneyReceipt.Controls.Add(Me.txtTotalAmount)
        Me.gpbMoneyReceipt.Controls.Add(Me.txtAmount)
        Me.gpbMoneyReceipt.Controls.Add(Me.txtPhoneNo)
        Me.gpbMoneyReceipt.Controls.Add(Me.txtPaymentBy)
        Me.gpbMoneyReceipt.Controls.Add(Me.lblMoneyReceipt)
        Me.gpbMoneyReceipt.Location = New System.Drawing.Point(12, 193)
        Me.gpbMoneyReceipt.Name = "gpbMoneyReceipt"
        Me.gpbMoneyReceipt.Size = New System.Drawing.Size(480, 278)
        Me.gpbMoneyReceipt.TabIndex = 0
        Me.gpbMoneyReceipt.TabStop = False
        '
        'ckbSelf
        '
        Me.ckbSelf.AutoSize = True
        Me.ckbSelf.Location = New System.Drawing.Point(229, 20)
        Me.ckbSelf.Name = "ckbSelf"
        Me.ckbSelf.Size = New System.Drawing.Size(44, 17)
        Me.ckbSelf.TabIndex = 17
        Me.ckbSelf.Text = "Self"
        Me.ckbSelf.UseVisualStyleBackColor = True
        '
        'cmbDueMonth
        '
        Me.cmbDueMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDueMonth.Enabled = False
        Me.cmbDueMonth.FormattingEnabled = True
        Me.cmbDueMonth.Location = New System.Drawing.Point(376, 71)
        Me.cmbDueMonth.Name = "cmbDueMonth"
        Me.cmbDueMonth.Size = New System.Drawing.Size(88, 21)
        Me.cmbDueMonth.TabIndex = 16
        '
        'lblLabel2
        '
        Me.lblLabel2.AutoSize = True
        Me.lblLabel2.Location = New System.Drawing.Point(363, 21)
        Me.lblLabel2.Name = "lblLabel2"
        Me.lblLabel2.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel2.TabIndex = 15
        Me.lblLabel2.Text = ":"
        '
        'btnAddGrid
        '
        Me.btnAddGrid.Location = New System.Drawing.Point(302, 99)
        Me.btnAddGrid.Name = "btnAddGrid"
        Me.btnAddGrid.Size = New System.Drawing.Size(76, 26)
        Me.btnAddGrid.TabIndex = 14
        Me.btnAddGrid.Text = "Add to Grid"
        Me.btnAddGrid.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(388, 98)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(76, 26)
        Me.btnDelete.TabIndex = 13
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'lblLabel5
        '
        Me.lblLabel5.AutoSize = True
        Me.lblLabel5.Location = New System.Drawing.Point(364, 73)
        Me.lblLabel5.Name = "lblLabel5"
        Me.lblLabel5.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel5.TabIndex = 12
        Me.lblLabel5.Text = ":"
        '
        'lblDueMonth
        '
        Me.lblDueMonth.AutoSize = True
        Me.lblDueMonth.Location = New System.Drawing.Point(299, 73)
        Me.lblDueMonth.Name = "lblDueMonth"
        Me.lblDueMonth.Size = New System.Drawing.Size(60, 13)
        Me.lblDueMonth.TabIndex = 10
        Me.lblDueMonth.Text = "Due Month"
        '
        'dgvPaymentList
        '
        Me.dgvPaymentList.AllowUserToAddRows = False
        Me.dgvPaymentList.AllowUserToDeleteRows = False
        Me.dgvPaymentList.AllowUserToResizeColumns = False
        Me.dgvPaymentList.AllowUserToResizeRows = False
        Me.dgvPaymentList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPaymentList.Location = New System.Drawing.Point(12, 133)
        Me.dgvPaymentList.MultiSelect = False
        Me.dgvPaymentList.Name = "dgvPaymentList"
        Me.dgvPaymentList.RowHeadersWidth = 28
        Me.dgvPaymentList.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.dgvPaymentList.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgvPaymentList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPaymentList.Size = New System.Drawing.Size(452, 107)
        Me.dgvPaymentList.TabIndex = 9
        '
        'lblTotalAmount
        '
        Me.lblTotalAmount.AutoSize = True
        Me.lblTotalAmount.Location = New System.Drawing.Point(251, 252)
        Me.lblTotalAmount.Name = "lblTotalAmount"
        Me.lblTotalAmount.Size = New System.Drawing.Size(73, 13)
        Me.lblTotalAmount.TabIndex = 9
        Me.lblTotalAmount.Text = "Total Amount "
        '
        'lblAmount
        '
        Me.lblAmount.AutoSize = True
        Me.lblAmount.Location = New System.Drawing.Point(9, 100)
        Me.lblAmount.Name = "lblAmount"
        Me.lblAmount.Size = New System.Drawing.Size(46, 13)
        Me.lblAmount.TabIndex = 9
        Me.lblAmount.Text = "Amount "
        '
        'cmbPurpose
        '
        Me.cmbPurpose.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPurpose.FormattingEnabled = True
        Me.cmbPurpose.Items.AddRange(New Object() {"Monthly Installment Payment", "PEMI/IDCP Interest Payment", "Delayed Interest"})
        Me.cmbPurpose.Location = New System.Drawing.Point(94, 70)
        Me.cmbPurpose.Name = "cmbPurpose"
        Me.cmbPurpose.Size = New System.Drawing.Size(191, 21)
        Me.cmbPurpose.TabIndex = 8
        '
        'lblPurpose
        '
        Me.lblPurpose.AutoSize = True
        Me.lblPurpose.Location = New System.Drawing.Point(9, 73)
        Me.lblPurpose.Name = "lblPurpose"
        Me.lblPurpose.Size = New System.Drawing.Size(46, 13)
        Me.lblPurpose.TabIndex = 7
        Me.lblPurpose.Text = "Purpose"
        '
        'txtAddress
        '
        Me.txtAddress.Location = New System.Drawing.Point(94, 44)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(370, 20)
        Me.txtAddress.TabIndex = 6
        '
        'lblLabel4
        '
        Me.lblLabel4.AutoSize = True
        Me.lblLabel4.Location = New System.Drawing.Point(78, 73)
        Me.lblLabel4.Name = "lblLabel4"
        Me.lblLabel4.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel4.TabIndex = 5
        Me.lblLabel4.Text = ":"
        '
        'lblLabel3
        '
        Me.lblLabel3.AutoSize = True
        Me.lblLabel3.Location = New System.Drawing.Point(78, 47)
        Me.lblLabel3.Name = "lblLabel3"
        Me.lblLabel3.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel3.TabIndex = 5
        Me.lblLabel3.Text = ":"
        '
        'lblLabel1
        '
        Me.lblLabel1.AutoSize = True
        Me.lblLabel1.Location = New System.Drawing.Point(78, 21)
        Me.lblLabel1.Name = "lblLabel1"
        Me.lblLabel1.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel1.TabIndex = 5
        Me.lblLabel1.Text = ":"
        '
        'lblLabel7
        '
        Me.lblLabel7.AutoSize = True
        Me.lblLabel7.Location = New System.Drawing.Point(330, 252)
        Me.lblLabel7.Name = "lblLabel7"
        Me.lblLabel7.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel7.TabIndex = 5
        Me.lblLabel7.Text = ":"
        '
        'lblLabel6
        '
        Me.lblLabel6.AutoSize = True
        Me.lblLabel6.Location = New System.Drawing.Point(78, 100)
        Me.lblLabel6.Name = "lblLabel6"
        Me.lblLabel6.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel6.TabIndex = 5
        Me.lblLabel6.Text = ":"
        '
        'lblAddress
        '
        Me.lblAddress.AutoSize = True
        Me.lblAddress.Location = New System.Drawing.Point(9, 47)
        Me.lblAddress.Name = "lblAddress"
        Me.lblAddress.Size = New System.Drawing.Size(45, 13)
        Me.lblAddress.TabIndex = 5
        Me.lblAddress.Text = "Address"
        '
        'lblPhoneNo
        '
        Me.lblPhoneNo.AutoSize = True
        Me.lblPhoneNo.Location = New System.Drawing.Point(299, 21)
        Me.lblPhoneNo.Name = "lblPhoneNo"
        Me.lblPhoneNo.Size = New System.Drawing.Size(58, 13)
        Me.lblPhoneNo.TabIndex = 4
        Me.lblPhoneNo.Text = "Phone No."
        '
        'lblPaymentBy
        '
        Me.lblPaymentBy.AutoSize = True
        Me.lblPaymentBy.Location = New System.Drawing.Point(9, 21)
        Me.lblPaymentBy.Name = "lblPaymentBy"
        Me.lblPaymentBy.Size = New System.Drawing.Size(62, 13)
        Me.lblPaymentBy.TabIndex = 2
        Me.lblPaymentBy.Text = "Payment by"
        '
        'txtTotalAmount
        '
        Me.txtTotalAmount.BackColor = System.Drawing.Color.White
        Me.txtTotalAmount.Location = New System.Drawing.Point(343, 249)
        Me.txtTotalAmount.Name = "txtTotalAmount"
        Me.txtTotalAmount.ReadOnly = True
        Me.txtTotalAmount.Size = New System.Drawing.Size(100, 20)
        Me.txtTotalAmount.TabIndex = 1
        Me.txtTotalAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtAmount
        '
        Me.txtAmount.Location = New System.Drawing.Point(94, 97)
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Size = New System.Drawing.Size(97, 20)
        Me.txtAmount.TabIndex = 1
        '
        'txtPhoneNo
        '
        Me.txtPhoneNo.Location = New System.Drawing.Point(376, 18)
        Me.txtPhoneNo.Name = "txtPhoneNo"
        Me.txtPhoneNo.Size = New System.Drawing.Size(88, 20)
        Me.txtPhoneNo.TabIndex = 1
        '
        'txtPaymentBy
        '
        Me.txtPaymentBy.Location = New System.Drawing.Point(94, 18)
        Me.txtPaymentBy.Name = "txtPaymentBy"
        Me.txtPaymentBy.Size = New System.Drawing.Size(131, 20)
        Me.txtPaymentBy.TabIndex = 1
        '
        'lblMoneyReceipt
        '
        Me.lblMoneyReceipt.AutoSize = True
        Me.lblMoneyReceipt.ForeColor = System.Drawing.SystemColors.Highlight
        Me.lblMoneyReceipt.Location = New System.Drawing.Point(9, 0)
        Me.lblMoneyReceipt.Name = "lblMoneyReceipt"
        Me.lblMoneyReceipt.Size = New System.Drawing.Size(79, 13)
        Me.lblMoneyReceipt.TabIndex = 0
        Me.lblMoneyReceipt.Text = "Money Receipt"
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(396, 481)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(80, 26)
        Me.btnClose.TabIndex = 1
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'btnPost
        '
        Me.btnPost.Location = New System.Drawing.Point(312, 481)
        Me.btnPost.Name = "btnPost"
        Me.btnPost.Size = New System.Drawing.Size(80, 26)
        Me.btnPost.TabIndex = 2
        Me.btnPost.Text = "Post"
        Me.btnPost.UseVisualStyleBackColor = True
        '
        'lblLoanNo
        '
        Me.lblLoanNo.AutoSize = True
        Me.lblLoanNo.Location = New System.Drawing.Point(9, 12)
        Me.lblLoanNo.Name = "lblLoanNo"
        Me.lblLoanNo.Size = New System.Drawing.Size(60, 13)
        Me.lblLoanNo.TabIndex = 1
        Me.lblLoanNo.Text = "Loan No.  :"
        '
        'dgvScheduleList
        '
        Me.dgvScheduleList.AllowUserToAddRows = False
        Me.dgvScheduleList.AllowUserToDeleteRows = False
        Me.dgvScheduleList.AllowUserToResizeColumns = False
        Me.dgvScheduleList.AllowUserToResizeRows = False
        Me.dgvScheduleList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvScheduleList.Location = New System.Drawing.Point(12, 35)
        Me.dgvScheduleList.MultiSelect = False
        Me.dgvScheduleList.Name = "dgvScheduleList"
        Me.dgvScheduleList.RowHeadersWidth = 28
        Me.dgvScheduleList.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.dgvScheduleList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvScheduleList.Size = New System.Drawing.Size(480, 150)
        Me.dgvScheduleList.TabIndex = 0
        '
        'txtLoanNo
        '
        Me.txtLoanNo.Location = New System.Drawing.Point(75, 9)
        Me.txtLoanNo.Name = "txtLoanNo"
        Me.txtLoanNo.Size = New System.Drawing.Size(101, 20)
        Me.txtLoanNo.TabIndex = 6
        '
        'dtpPayDate
        '
        Me.dtpPayDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpPayDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpPayDate.Location = New System.Drawing.Point(404, 9)
        Me.dtpPayDate.Name = "dtpPayDate"
        Me.dtpPayDate.Size = New System.Drawing.Size(88, 20)
        Me.dtpPayDate.TabIndex = 7
        '
        'lblDate
        '
        Me.lblDate.AutoSize = True
        Me.lblDate.Location = New System.Drawing.Point(356, 12)
        Me.lblDate.Name = "lblDate"
        Me.lblDate.Size = New System.Drawing.Size(39, 13)
        Me.lblDate.TabIndex = 8
        Me.lblDate.Text = "Date  :"
        '
        'lblCustomerName
        '
        Me.lblCustomerName.AutoSize = True
        Me.lblCustomerName.Location = New System.Drawing.Point(183, 12)
        Me.lblCustomerName.Name = "lblCustomerName"
        Me.lblCustomerName.Size = New System.Drawing.Size(0, 13)
        Me.lblCustomerName.TabIndex = 9
        '
        'pnlBank
        '
        Me.pnlBank.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlBank.Controls.Add(Me.btnCancel)
        Me.pnlBank.Controls.Add(Me.btnOk)
        Me.pnlBank.Controls.Add(Me.cmbBankName)
        Me.pnlBank.Controls.Add(Me.lblBankName)
        Me.pnlBank.Location = New System.Drawing.Point(36, 422)
        Me.pnlBank.Name = "pnlBank"
        Me.pnlBank.Size = New System.Drawing.Size(355, 84)
        Me.pnlBank.TabIndex = 10
        '
        'btnCancel
        '
        Me.btnCancel.Location = New System.Drawing.Point(255, 45)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(80, 26)
        Me.btnCancel.TabIndex = 3
        Me.btnCancel.Text = "Cancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'btnOk
        '
        Me.btnOk.Location = New System.Drawing.Point(169, 45)
        Me.btnOk.Name = "btnOk"
        Me.btnOk.Size = New System.Drawing.Size(80, 26)
        Me.btnOk.TabIndex = 2
        Me.btnOk.Text = "OK"
        Me.btnOk.UseVisualStyleBackColor = True
        '
        'cmbBankName
        '
        Me.cmbBankName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBankName.FormattingEnabled = True
        Me.cmbBankName.Location = New System.Drawing.Point(92, 15)
        Me.cmbBankName.Name = "cmbBankName"
        Me.cmbBankName.Size = New System.Drawing.Size(242, 21)
        Me.cmbBankName.TabIndex = 1
        '
        'lblBankName
        '
        Me.lblBankName.AutoSize = True
        Me.lblBankName.Location = New System.Drawing.Point(11, 16)
        Me.lblBankName.Name = "lblBankName"
        Me.lblBankName.Size = New System.Drawing.Size(72, 13)
        Me.lblBankName.TabIndex = 0
        Me.lblBankName.Text = "Bank Name  :"
        '
        'frmCashPayment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(506, 519)
        Me.Controls.Add(Me.pnlBank)
        Me.Controls.Add(Me.lblCustomerName)
        Me.Controls.Add(Me.lblDate)
        Me.Controls.Add(Me.dtpPayDate)
        Me.Controls.Add(Me.txtLoanNo)
        Me.Controls.Add(Me.dgvScheduleList)
        Me.Controls.Add(Me.lblLoanNo)
        Me.Controls.Add(Me.btnPost)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.gpbMoneyReceipt)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.Name = "frmCashPayment"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Cash Payment"
        Me.gpbMoneyReceipt.ResumeLayout(False)
        Me.gpbMoneyReceipt.PerformLayout()
        CType(Me.dgvPaymentList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvScheduleList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlBank.ResumeLayout(False)
        Me.pnlBank.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents gpbMoneyReceipt As System.Windows.Forms.GroupBox
    Friend WithEvents lblMoneyReceipt As System.Windows.Forms.Label
    Friend WithEvents lblAddress As System.Windows.Forms.Label
    Friend WithEvents lblPhoneNo As System.Windows.Forms.Label
    Friend WithEvents lblPaymentBy As System.Windows.Forms.Label
    Friend WithEvents txtPhoneNo As System.Windows.Forms.TextBox
    Friend WithEvents txtPaymentBy As System.Windows.Forms.TextBox
    Friend WithEvents txtAmount As System.Windows.Forms.TextBox
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnPost As System.Windows.Forms.Button
    Friend WithEvents lblLabel4 As System.Windows.Forms.Label
    Friend WithEvents lblLabel3 As System.Windows.Forms.Label
    Friend WithEvents lblLabel1 As System.Windows.Forms.Label
    Friend WithEvents lblLabel6 As System.Windows.Forms.Label
    Friend WithEvents dgvScheduleList As System.Windows.Forms.DataGridView
    Friend WithEvents lblLoanNo As System.Windows.Forms.Label
    Friend WithEvents txtLoanNo As System.Windows.Forms.TextBox
    Friend WithEvents dtpPayDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblDate As System.Windows.Forms.Label
    Friend WithEvents txtAddress As System.Windows.Forms.TextBox
    Friend WithEvents lblAmount As System.Windows.Forms.Label
    Friend WithEvents cmbPurpose As System.Windows.Forms.ComboBox
    Friend WithEvents lblPurpose As System.Windows.Forms.Label
    Friend WithEvents lblLabel5 As System.Windows.Forms.Label
    Friend WithEvents lblDueMonth As System.Windows.Forms.Label
    Friend WithEvents dgvPaymentList As System.Windows.Forms.DataGridView
    Friend WithEvents lblLabel2 As System.Windows.Forms.Label
    Friend WithEvents btnAddGrid As System.Windows.Forms.Button
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents cmbDueMonth As System.Windows.Forms.ComboBox
    Friend WithEvents ckbSelf As System.Windows.Forms.CheckBox
    Friend WithEvents lblCustomerName As System.Windows.Forms.Label
    Friend WithEvents lblTotalAmount As System.Windows.Forms.Label
    Friend WithEvents lblLabel7 As System.Windows.Forms.Label
    Friend WithEvents txtTotalAmount As System.Windows.Forms.TextBox
    Friend WithEvents pnlBank As System.Windows.Forms.Panel
    Friend WithEvents lblBankName As System.Windows.Forms.Label
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents btnOk As System.Windows.Forms.Button
    Friend WithEvents cmbBankName As System.Windows.Forms.ComboBox
End Class
