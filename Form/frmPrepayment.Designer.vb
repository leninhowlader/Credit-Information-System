<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPrepayment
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
        Me.gpbAddSubstract = New System.Windows.Forms.GroupBox
        Me.lblLabel4 = New System.Windows.Forms.Label
        Me.lblLabel5 = New System.Windows.Forms.Label
        Me.btnAddToGrid = New System.Windows.Forms.Button
        Me.txtAddSubtractAmount = New System.Windows.Forms.TextBox
        Me.lblAddSubtractAmount = New System.Windows.Forms.Label
        Me.lblLedgerHead = New System.Windows.Forms.Label
        Me.lblAddSubtract = New System.Windows.Forms.Label
        Me.cmbLedger = New System.Windows.Forms.ComboBox
        Me.ckbAllSelect = New System.Windows.Forms.CheckBox
        Me.dgvOutstandingList = New System.Windows.Forms.DataGridView
        Me.txtLoanNo = New System.Windows.Forms.TextBox
        Me.lblLabel1 = New System.Windows.Forms.Label
        Me.lblDate = New System.Windows.Forms.Label
        Me.dtpDate = New System.Windows.Forms.DateTimePicker
        Me.lblLabel2 = New System.Windows.Forms.Label
        Me.lblLoanNo = New System.Windows.Forms.Label
        Me.rbtPrepayment = New System.Windows.Forms.RadioButton
        Me.rbtLoanClose = New System.Windows.Forms.RadioButton
        Me.btnPost = New System.Windows.Forms.Button
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnPrint = New System.Windows.Forms.Button
        Me.lblClientName = New System.Windows.Forms.Label
        Me.txtOutstandingTotal = New System.Windows.Forms.TextBox
        Me.gpbPrepayment = New System.Windows.Forms.GroupBox
        Me.lblEmiStartDate = New System.Windows.Forms.Label
        Me.lblLabel6 = New System.Windows.Forms.Label
        Me.lblPaymentTotal = New System.Windows.Forms.Label
        Me.txtTotalAmountPrepayment = New System.Windows.Forms.TextBox
        Me.txtPrepaymentAmount = New System.Windows.Forms.TextBox
        Me.lblPrepaymentAmount = New System.Windows.Forms.Label
        Me.dgvPrepayment = New System.Windows.Forms.DataGridView
        Me.lblPercent = New System.Windows.Forms.Label
        Me.lblPrepaymentCharge = New System.Windows.Forms.Label
        Me.txtPerpaymentRate = New System.Windows.Forms.TextBox
        Me.cmbPrepaymentType = New System.Windows.Forms.ComboBox
        Me.gpbOutstanding = New System.Windows.Forms.GroupBox
        Me.lblLabel3 = New System.Windows.Forms.Label
        Me.lblOutstandingTotal = New System.Windows.Forms.Label
        Me.gpbOtherCost = New System.Windows.Forms.GroupBox
        Me.lblLabel7 = New System.Windows.Forms.Label
        Me.lblLabel8 = New System.Windows.Forms.Label
        Me.btnAddCost = New System.Windows.Forms.Button
        Me.txtCostAmount = New System.Windows.Forms.TextBox
        Me.lblCostAmount = New System.Windows.Forms.Label
        Me.lblCostTitle = New System.Windows.Forms.Label
        Me.lblASPrepaymentAmount = New System.Windows.Forms.Label
        Me.cmbOtherCost = New System.Windows.Forms.ComboBox
        Me.pnlSelectBank = New System.Windows.Forms.Panel
        Me.gpbAdditionalInput = New System.Windows.Forms.GroupBox
        Me.cmbPaymentMode = New System.Windows.Forms.ComboBox
        Me.lblPaymentMode = New System.Windows.Forms.Label
        Me.btnOk = New System.Windows.Forms.Button
        Me.btnCancel = New System.Windows.Forms.Button
        Me.cmbBank = New System.Windows.Forms.ComboBox
        Me.lblLabel10 = New System.Windows.Forms.Label
        Me.lblLabel9 = New System.Windows.Forms.Label
        Me.lblSelectBank = New System.Windows.Forms.Label
        Me.lblTokenId = New System.Windows.Forms.Label
        Me.lblColon11 = New System.Windows.Forms.Label
        Me.txtTokenId = New System.Windows.Forms.TextBox
        Me.gpbAddSubstract.SuspendLayout()
        CType(Me.dgvOutstandingList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gpbPrepayment.SuspendLayout()
        CType(Me.dgvPrepayment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gpbOutstanding.SuspendLayout()
        Me.gpbOtherCost.SuspendLayout()
        Me.pnlSelectBank.SuspendLayout()
        Me.gpbAdditionalInput.SuspendLayout()
        Me.SuspendLayout()
        '
        'gpbAddSubstract
        '
        Me.gpbAddSubstract.Controls.Add(Me.lblLabel4)
        Me.gpbAddSubstract.Controls.Add(Me.lblLabel5)
        Me.gpbAddSubstract.Controls.Add(Me.btnAddToGrid)
        Me.gpbAddSubstract.Controls.Add(Me.txtAddSubtractAmount)
        Me.gpbAddSubstract.Controls.Add(Me.lblAddSubtractAmount)
        Me.gpbAddSubstract.Controls.Add(Me.lblLedgerHead)
        Me.gpbAddSubstract.Controls.Add(Me.lblAddSubtract)
        Me.gpbAddSubstract.Controls.Add(Me.cmbLedger)
        Me.gpbAddSubstract.Location = New System.Drawing.Point(12, 261)
        Me.gpbAddSubstract.Name = "gpbAddSubstract"
        Me.gpbAddSubstract.Size = New System.Drawing.Size(351, 93)
        Me.gpbAddSubstract.TabIndex = 201
        Me.gpbAddSubstract.TabStop = False
        '
        'lblLabel4
        '
        Me.lblLabel4.AutoSize = True
        Me.lblLabel4.Location = New System.Drawing.Point(89, 31)
        Me.lblLabel4.Name = "lblLabel4"
        Me.lblLabel4.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel4.TabIndex = 158
        Me.lblLabel4.Text = ":"
        '
        'lblLabel5
        '
        Me.lblLabel5.AutoSize = True
        Me.lblLabel5.Location = New System.Drawing.Point(89, 64)
        Me.lblLabel5.Name = "lblLabel5"
        Me.lblLabel5.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel5.TabIndex = 158
        Me.lblLabel5.Text = ":"
        '
        'btnAddToGrid
        '
        Me.btnAddToGrid.Location = New System.Drawing.Point(246, 58)
        Me.btnAddToGrid.Name = "btnAddToGrid"
        Me.btnAddToGrid.Size = New System.Drawing.Size(89, 24)
        Me.btnAddToGrid.TabIndex = 154
        Me.btnAddToGrid.Text = "Add to Grid"
        Me.btnAddToGrid.UseVisualStyleBackColor = True
        '
        'txtAddSubtractAmount
        '
        Me.txtAddSubtractAmount.Location = New System.Drawing.Point(105, 61)
        Me.txtAddSubtractAmount.Name = "txtAddSubtractAmount"
        Me.txtAddSubtractAmount.Size = New System.Drawing.Size(109, 20)
        Me.txtAddSubtractAmount.TabIndex = 157
        '
        'lblAddSubtractAmount
        '
        Me.lblAddSubtractAmount.AutoSize = True
        Me.lblAddSubtractAmount.Location = New System.Drawing.Point(12, 64)
        Me.lblAddSubtractAmount.Name = "lblAddSubtractAmount"
        Me.lblAddSubtractAmount.Size = New System.Drawing.Size(43, 13)
        Me.lblAddSubtractAmount.TabIndex = 156
        Me.lblAddSubtractAmount.Text = "Amount"
        '
        'lblLedgerHead
        '
        Me.lblLedgerHead.AutoSize = True
        Me.lblLedgerHead.Location = New System.Drawing.Point(9, 31)
        Me.lblLedgerHead.Name = "lblLedgerHead"
        Me.lblLedgerHead.Size = New System.Drawing.Size(72, 13)
        Me.lblLedgerHead.TabIndex = 155
        Me.lblLedgerHead.Text = "Ledger Head "
        '
        'lblAddSubtract
        '
        Me.lblAddSubtract.AutoSize = True
        Me.lblAddSubtract.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.lblAddSubtract.Location = New System.Drawing.Point(10, 0)
        Me.lblAddSubtract.Name = "lblAddSubtract"
        Me.lblAddSubtract.Size = New System.Drawing.Size(110, 13)
        Me.lblAddSubtract.TabIndex = 154
        Me.lblAddSubtract.Text = "Add/Subtract Amount"
        '
        'cmbLedger
        '
        Me.cmbLedger.FormattingEnabled = True
        Me.cmbLedger.IntegralHeight = False
        Me.cmbLedger.ItemHeight = 13
        Me.cmbLedger.Items.AddRange(New Object() {"Additional Interest", "Additional Interest (A/R)", "Administration Fees", "Application Fees", "Application, Processing and Documentation Fees", "Cheque Dishon. Charge receivable", "Cheque Dishonored Charge", "Commercial Mortgage Loan", "Delayed Interest", "Delayed Interest Receivable", "Delinquent Charge", "Delinquent Charge Lease finan - VH", "Delinquent Charge Lease financ -IE", "Delinquent Charge Lease financ -TL", "Deliquent Charge Receivable", "Documentation Charge", "EMI (CML) Interest Receivable", "EMI (HML) Interest Receivable", "EMI (PML) Interest Receivable", "Excies Duty Payable", "Excise Duty", "Fees On Home Mortgage Loan", "Fees on Lease Finance", "Gross Lease rental Receivable - IE", "Gross Lease Rental Receivable - VH", "Home Mortgage Loan", "IDCP Receivable ", "Interest on Home Mortgage Loan", "Interest on Lease Finance - IE", "Interest on Lease Finance - VH", "Interest on Term Finance", "Legal & Professional Fees", "Legal & Professional Fees (A/P)", "Legal Charges", "PEMI (HML) Interest Receivable", "PEMI (Project Mortgage) (A/R)", "Prepayment Charge", "Prepayment charge CML (A/R)", "Prepayment Charge Receivable", "Prepayment CML Interest (A/R)", "Prepayment HML Interest (A/R)", "Prepayment Interest", "Prepayment PML Interest (A/R)", "Project Mortgage Loan", "SME Loan", "SME Loan Interest", "Term Finance", "Unearned Lease Interest - IE", "Unearned Lease Interest - VH", "Unearned Lease Rental - IE", "Unearned Lease Rental - VH", "VAT Payable", "VAT Payable - Loan Fees"})
        Me.cmbLedger.Location = New System.Drawing.Point(105, 28)
        Me.cmbLedger.MaxDropDownItems = 20
        Me.cmbLedger.Name = "cmbLedger"
        Me.cmbLedger.Size = New System.Drawing.Size(230, 21)
        Me.cmbLedger.TabIndex = 151
        '
        'ckbAllSelect
        '
        Me.ckbAllSelect.AutoSize = True
        Me.ckbAllSelect.Location = New System.Drawing.Point(46, 54)
        Me.ckbAllSelect.Name = "ckbAllSelect"
        Me.ckbAllSelect.Size = New System.Drawing.Size(15, 14)
        Me.ckbAllSelect.TabIndex = 192
        Me.ckbAllSelect.UseVisualStyleBackColor = True
        '
        'dgvOutstandingList
        '
        Me.dgvOutstandingList.AllowUserToAddRows = False
        Me.dgvOutstandingList.AllowUserToDeleteRows = False
        Me.dgvOutstandingList.AllowUserToResizeRows = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvOutstandingList.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvOutstandingList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvOutstandingList.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvOutstandingList.Location = New System.Drawing.Point(14, 48)
        Me.dgvOutstandingList.MultiSelect = False
        Me.dgvOutstandingList.Name = "dgvOutstandingList"
        Me.dgvOutstandingList.RowHeadersWidth = 28
        Me.dgvOutstandingList.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.dgvOutstandingList.RowTemplate.Height = 18
        Me.dgvOutstandingList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvOutstandingList.Size = New System.Drawing.Size(323, 133)
        Me.dgvOutstandingList.TabIndex = 189
        '
        'txtLoanNo
        '
        Me.txtLoanNo.Location = New System.Drawing.Point(87, 16)
        Me.txtLoanNo.Name = "txtLoanNo"
        Me.txtLoanNo.Size = New System.Drawing.Size(91, 20)
        Me.txtLoanNo.TabIndex = 196
        '
        'lblLabel1
        '
        Me.lblLabel1.AutoSize = True
        Me.lblLabel1.Location = New System.Drawing.Point(617, 14)
        Me.lblLabel1.Name = "lblLabel1"
        Me.lblLabel1.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel1.TabIndex = 182
        Me.lblLabel1.Text = ":"
        '
        'lblDate
        '
        Me.lblDate.Location = New System.Drawing.Point(515, 14)
        Me.lblDate.Name = "lblDate"
        Me.lblDate.Size = New System.Drawing.Size(105, 13)
        Me.lblDate.TabIndex = 181
        Me.lblDate.Text = "Loan Close Date"
        Me.lblDate.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'dtpDate
        '
        Me.dtpDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDate.Location = New System.Drawing.Point(631, 11)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(91, 20)
        Me.dtpDate.TabIndex = 180
        '
        'lblLabel2
        '
        Me.lblLabel2.AutoSize = True
        Me.lblLabel2.Location = New System.Drawing.Point(71, 19)
        Me.lblLabel2.Name = "lblLabel2"
        Me.lblLabel2.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel2.TabIndex = 174
        Me.lblLabel2.Text = ":"
        '
        'lblLoanNo
        '
        Me.lblLoanNo.AutoSize = True
        Me.lblLoanNo.Location = New System.Drawing.Point(13, 19)
        Me.lblLoanNo.Name = "lblLoanNo"
        Me.lblLoanNo.Size = New System.Drawing.Size(51, 13)
        Me.lblLoanNo.TabIndex = 172
        Me.lblLoanNo.Text = "Loan No."
        '
        'rbtPrepayment
        '
        Me.rbtPrepayment.AutoSize = True
        Me.rbtPrepayment.Location = New System.Drawing.Point(117, 12)
        Me.rbtPrepayment.Name = "rbtPrepayment"
        Me.rbtPrepayment.Size = New System.Drawing.Size(81, 17)
        Me.rbtPrepayment.TabIndex = 202
        Me.rbtPrepayment.Text = "Prepayment"
        Me.rbtPrepayment.UseVisualStyleBackColor = True
        '
        'rbtLoanClose
        '
        Me.rbtLoanClose.AutoSize = True
        Me.rbtLoanClose.Checked = True
        Me.rbtLoanClose.Location = New System.Drawing.Point(23, 12)
        Me.rbtLoanClose.Name = "rbtLoanClose"
        Me.rbtLoanClose.Size = New System.Drawing.Size(78, 17)
        Me.rbtLoanClose.TabIndex = 203
        Me.rbtLoanClose.TabStop = True
        Me.rbtLoanClose.Text = "Loan Close"
        Me.rbtLoanClose.UseVisualStyleBackColor = True
        '
        'btnPost
        '
        Me.btnPost.Location = New System.Drawing.Point(540, 368)
        Me.btnPost.Name = "btnPost"
        Me.btnPost.Size = New System.Drawing.Size(80, 26)
        Me.btnPost.TabIndex = 204
        Me.btnPost.Text = "Post"
        Me.btnPost.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(630, 368)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(80, 26)
        Me.btnClose.TabIndex = 205
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'btnPrint
        '
        Me.btnPrint.Location = New System.Drawing.Point(448, 368)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(80, 26)
        Me.btnPrint.TabIndex = 204
        Me.btnPrint.Text = "Print"
        Me.btnPrint.UseVisualStyleBackColor = True
        '
        'lblClientName
        '
        Me.lblClientName.Location = New System.Drawing.Point(184, 19)
        Me.lblClientName.Name = "lblClientName"
        Me.lblClientName.Size = New System.Drawing.Size(153, 23)
        Me.lblClientName.TabIndex = 206
        Me.lblClientName.Text = "Client Name"
        '
        'txtOutstandingTotal
        '
        Me.txtOutstandingTotal.Location = New System.Drawing.Point(203, 192)
        Me.txtOutstandingTotal.Name = "txtOutstandingTotal"
        Me.txtOutstandingTotal.ReadOnly = True
        Me.txtOutstandingTotal.Size = New System.Drawing.Size(112, 20)
        Me.txtOutstandingTotal.TabIndex = 211
        Me.txtOutstandingTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'gpbPrepayment
        '
        Me.gpbPrepayment.Controls.Add(Me.lblEmiStartDate)
        Me.gpbPrepayment.Controls.Add(Me.lblLabel6)
        Me.gpbPrepayment.Controls.Add(Me.lblPaymentTotal)
        Me.gpbPrepayment.Controls.Add(Me.txtTotalAmountPrepayment)
        Me.gpbPrepayment.Controls.Add(Me.txtPrepaymentAmount)
        Me.gpbPrepayment.Controls.Add(Me.lblPrepaymentAmount)
        Me.gpbPrepayment.Controls.Add(Me.dgvPrepayment)
        Me.gpbPrepayment.Controls.Add(Me.lblPercent)
        Me.gpbPrepayment.Controls.Add(Me.lblPrepaymentCharge)
        Me.gpbPrepayment.Controls.Add(Me.txtPerpaymentRate)
        Me.gpbPrepayment.Location = New System.Drawing.Point(373, 34)
        Me.gpbPrepayment.Name = "gpbPrepayment"
        Me.gpbPrepayment.Size = New System.Drawing.Size(351, 221)
        Me.gpbPrepayment.TabIndex = 201
        Me.gpbPrepayment.TabStop = False
        '
        'lblEmiStartDate
        '
        Me.lblEmiStartDate.AutoSize = True
        Me.lblEmiStartDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 6.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEmiStartDate.Location = New System.Drawing.Point(12, 182)
        Me.lblEmiStartDate.Name = "lblEmiStartDate"
        Me.lblEmiStartDate.Size = New System.Drawing.Size(127, 12)
        Me.lblEmiStartDate.TabIndex = 234
        Me.lblEmiStartDate.Text = "(Emi Start Date: 01-Jan-2006)"
        '
        'lblLabel6
        '
        Me.lblLabel6.AutoSize = True
        Me.lblLabel6.Location = New System.Drawing.Point(191, 196)
        Me.lblLabel6.Name = "lblLabel6"
        Me.lblLabel6.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel6.TabIndex = 233
        Me.lblLabel6.Text = ":"
        '
        'lblPaymentTotal
        '
        Me.lblPaymentTotal.AutoSize = True
        Me.lblPaymentTotal.Location = New System.Drawing.Point(154, 196)
        Me.lblPaymentTotal.Name = "lblPaymentTotal"
        Me.lblPaymentTotal.Size = New System.Drawing.Size(31, 13)
        Me.lblPaymentTotal.TabIndex = 232
        Me.lblPaymentTotal.Text = "Total"
        '
        'txtTotalAmountPrepayment
        '
        Me.txtTotalAmountPrepayment.Location = New System.Drawing.Point(207, 193)
        Me.txtTotalAmountPrepayment.Name = "txtTotalAmountPrepayment"
        Me.txtTotalAmountPrepayment.ReadOnly = True
        Me.txtTotalAmountPrepayment.Size = New System.Drawing.Size(112, 20)
        Me.txtTotalAmountPrepayment.TabIndex = 231
        Me.txtTotalAmountPrepayment.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtPrepaymentAmount
        '
        Me.txtPrepaymentAmount.Location = New System.Drawing.Point(63, 17)
        Me.txtPrepaymentAmount.Name = "txtPrepaymentAmount"
        Me.txtPrepaymentAmount.Size = New System.Drawing.Size(96, 20)
        Me.txtPrepaymentAmount.TabIndex = 230
        '
        'lblPrepaymentAmount
        '
        Me.lblPrepaymentAmount.AutoSize = True
        Me.lblPrepaymentAmount.Location = New System.Drawing.Point(11, 20)
        Me.lblPrepaymentAmount.Name = "lblPrepaymentAmount"
        Me.lblPrepaymentAmount.Size = New System.Drawing.Size(52, 13)
        Me.lblPrepaymentAmount.TabIndex = 228
        Me.lblPrepaymentAmount.Text = "Amount  :"
        '
        'dgvPrepayment
        '
        Me.dgvPrepayment.AllowUserToAddRows = False
        Me.dgvPrepayment.AllowUserToDeleteRows = False
        Me.dgvPrepayment.AllowUserToResizeRows = False
        Me.dgvPrepayment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPrepayment.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvPrepayment.Location = New System.Drawing.Point(14, 49)
        Me.dgvPrepayment.Name = "dgvPrepayment"
        Me.dgvPrepayment.RowHeadersWidth = 28
        Me.dgvPrepayment.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.dgvPrepayment.RowTemplate.Height = 18
        Me.dgvPrepayment.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPrepayment.Size = New System.Drawing.Size(323, 133)
        Me.dgvPrepayment.TabIndex = 225
        '
        'lblPercent
        '
        Me.lblPercent.AutoSize = True
        Me.lblPercent.Location = New System.Drawing.Point(322, 20)
        Me.lblPercent.Name = "lblPercent"
        Me.lblPercent.Size = New System.Drawing.Size(15, 13)
        Me.lblPercent.TabIndex = 216
        Me.lblPercent.Text = "%"
        '
        'lblPrepaymentCharge
        '
        Me.lblPrepaymentCharge.AutoSize = True
        Me.lblPrepaymentCharge.Location = New System.Drawing.Point(164, 20)
        Me.lblPrepaymentCharge.Name = "lblPrepaymentCharge"
        Me.lblPrepaymentCharge.Size = New System.Drawing.Size(123, 13)
        Me.lblPrepaymentCharge.TabIndex = 212
        Me.lblPrepaymentCharge.Text = "Prepayment Charge @  :"
        '
        'txtPerpaymentRate
        '
        Me.txtPerpaymentRate.Location = New System.Drawing.Point(286, 17)
        Me.txtPerpaymentRate.Name = "txtPerpaymentRate"
        Me.txtPerpaymentRate.Size = New System.Drawing.Size(32, 20)
        Me.txtPerpaymentRate.TabIndex = 213
        '
        'cmbPrepaymentType
        '
        Me.cmbPrepaymentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPrepaymentType.FormattingEnabled = True
        Me.cmbPrepaymentType.Items.AddRange(New Object() {"Fixed Amount", "Accumulated Amount"})
        Me.cmbPrepaymentType.Location = New System.Drawing.Point(215, 10)
        Me.cmbPrepaymentType.Name = "cmbPrepaymentType"
        Me.cmbPrepaymentType.Size = New System.Drawing.Size(148, 21)
        Me.cmbPrepaymentType.TabIndex = 224
        '
        'gpbOutstanding
        '
        Me.gpbOutstanding.Controls.Add(Me.lblLabel3)
        Me.gpbOutstanding.Controls.Add(Me.ckbAllSelect)
        Me.gpbOutstanding.Controls.Add(Me.lblOutstandingTotal)
        Me.gpbOutstanding.Controls.Add(Me.lblClientName)
        Me.gpbOutstanding.Controls.Add(Me.dgvOutstandingList)
        Me.gpbOutstanding.Controls.Add(Me.txtOutstandingTotal)
        Me.gpbOutstanding.Controls.Add(Me.txtLoanNo)
        Me.gpbOutstanding.Controls.Add(Me.lblLabel2)
        Me.gpbOutstanding.Controls.Add(Me.lblLoanNo)
        Me.gpbOutstanding.Location = New System.Drawing.Point(12, 35)
        Me.gpbOutstanding.Name = "gpbOutstanding"
        Me.gpbOutstanding.Size = New System.Drawing.Size(351, 220)
        Me.gpbOutstanding.TabIndex = 214
        Me.gpbOutstanding.TabStop = False
        '
        'lblLabel3
        '
        Me.lblLabel3.AutoSize = True
        Me.lblLabel3.Location = New System.Drawing.Point(187, 195)
        Me.lblLabel3.Name = "lblLabel3"
        Me.lblLabel3.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel3.TabIndex = 216
        Me.lblLabel3.Text = ":"
        '
        'lblOutstandingTotal
        '
        Me.lblOutstandingTotal.AutoSize = True
        Me.lblOutstandingTotal.Location = New System.Drawing.Point(153, 195)
        Me.lblOutstandingTotal.Name = "lblOutstandingTotal"
        Me.lblOutstandingTotal.Size = New System.Drawing.Size(31, 13)
        Me.lblOutstandingTotal.TabIndex = 215
        Me.lblOutstandingTotal.Text = "Total"
        '
        'gpbOtherCost
        '
        Me.gpbOtherCost.Controls.Add(Me.lblLabel7)
        Me.gpbOtherCost.Controls.Add(Me.lblLabel8)
        Me.gpbOtherCost.Controls.Add(Me.btnAddCost)
        Me.gpbOtherCost.Controls.Add(Me.txtCostAmount)
        Me.gpbOtherCost.Controls.Add(Me.lblCostAmount)
        Me.gpbOtherCost.Controls.Add(Me.lblCostTitle)
        Me.gpbOtherCost.Controls.Add(Me.lblASPrepaymentAmount)
        Me.gpbOtherCost.Controls.Add(Me.cmbOtherCost)
        Me.gpbOtherCost.Location = New System.Drawing.Point(373, 261)
        Me.gpbOtherCost.Name = "gpbOtherCost"
        Me.gpbOtherCost.Size = New System.Drawing.Size(351, 93)
        Me.gpbOtherCost.TabIndex = 201
        Me.gpbOtherCost.TabStop = False
        '
        'lblLabel7
        '
        Me.lblLabel7.AutoSize = True
        Me.lblLabel7.Location = New System.Drawing.Point(89, 31)
        Me.lblLabel7.Name = "lblLabel7"
        Me.lblLabel7.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel7.TabIndex = 158
        Me.lblLabel7.Text = ":"
        '
        'lblLabel8
        '
        Me.lblLabel8.AutoSize = True
        Me.lblLabel8.Location = New System.Drawing.Point(89, 64)
        Me.lblLabel8.Name = "lblLabel8"
        Me.lblLabel8.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel8.TabIndex = 158
        Me.lblLabel8.Text = ":"
        '
        'btnAddCost
        '
        Me.btnAddCost.Location = New System.Drawing.Point(246, 58)
        Me.btnAddCost.Name = "btnAddCost"
        Me.btnAddCost.Size = New System.Drawing.Size(89, 24)
        Me.btnAddCost.TabIndex = 154
        Me.btnAddCost.Text = "Add to Grid"
        Me.btnAddCost.UseVisualStyleBackColor = True
        '
        'txtCostAmount
        '
        Me.txtCostAmount.Location = New System.Drawing.Point(105, 61)
        Me.txtCostAmount.Name = "txtCostAmount"
        Me.txtCostAmount.Size = New System.Drawing.Size(109, 20)
        Me.txtCostAmount.TabIndex = 157
        '
        'lblCostAmount
        '
        Me.lblCostAmount.AutoSize = True
        Me.lblCostAmount.Location = New System.Drawing.Point(12, 64)
        Me.lblCostAmount.Name = "lblCostAmount"
        Me.lblCostAmount.Size = New System.Drawing.Size(43, 13)
        Me.lblCostAmount.TabIndex = 156
        Me.lblCostAmount.Text = "Amount"
        '
        'lblCostTitle
        '
        Me.lblCostTitle.AutoSize = True
        Me.lblCostTitle.Location = New System.Drawing.Point(9, 31)
        Me.lblCostTitle.Name = "lblCostTitle"
        Me.lblCostTitle.Size = New System.Drawing.Size(57, 13)
        Me.lblCostTitle.TabIndex = 155
        Me.lblCostTitle.Text = "Other Cost"
        '
        'lblASPrepaymentAmount
        '
        Me.lblASPrepaymentAmount.AutoSize = True
        Me.lblASPrepaymentAmount.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.lblASPrepaymentAmount.Location = New System.Drawing.Point(10, 0)
        Me.lblASPrepaymentAmount.Name = "lblASPrepaymentAmount"
        Me.lblASPrepaymentAmount.Size = New System.Drawing.Size(124, 13)
        Me.lblASPrepaymentAmount.TabIndex = 154
        Me.lblASPrepaymentAmount.Text = "Add/Subtract Other Cost"
        '
        'cmbOtherCost
        '
        Me.cmbOtherCost.FormattingEnabled = True
        Me.cmbOtherCost.IntegralHeight = False
        Me.cmbOtherCost.ItemHeight = 13
        Me.cmbOtherCost.Items.AddRange(New Object() {"Stamp Cost"})
        Me.cmbOtherCost.Location = New System.Drawing.Point(105, 28)
        Me.cmbOtherCost.MaxDropDownItems = 20
        Me.cmbOtherCost.Name = "cmbOtherCost"
        Me.cmbOtherCost.Size = New System.Drawing.Size(230, 21)
        Me.cmbOtherCost.TabIndex = 151
        '
        'pnlSelectBank
        '
        Me.pnlSelectBank.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlSelectBank.Controls.Add(Me.gpbAdditionalInput)
        Me.pnlSelectBank.Controls.Add(Me.btnOk)
        Me.pnlSelectBank.Controls.Add(Me.btnCancel)
        Me.pnlSelectBank.Location = New System.Drawing.Point(231, 242)
        Me.pnlSelectBank.Name = "pnlSelectBank"
        Me.pnlSelectBank.Size = New System.Drawing.Size(388, 151)
        Me.pnlSelectBank.TabIndex = 225
        '
        'gpbAdditionalInput
        '
        Me.gpbAdditionalInput.Controls.Add(Me.txtTokenId)
        Me.gpbAdditionalInput.Controls.Add(Me.lblTokenId)
        Me.gpbAdditionalInput.Controls.Add(Me.cmbPaymentMode)
        Me.gpbAdditionalInput.Controls.Add(Me.lblPaymentMode)
        Me.gpbAdditionalInput.Controls.Add(Me.cmbBank)
        Me.gpbAdditionalInput.Controls.Add(Me.lblColon11)
        Me.gpbAdditionalInput.Controls.Add(Me.lblLabel10)
        Me.gpbAdditionalInput.Controls.Add(Me.lblLabel9)
        Me.gpbAdditionalInput.Controls.Add(Me.lblSelectBank)
        Me.gpbAdditionalInput.Location = New System.Drawing.Point(10, 3)
        Me.gpbAdditionalInput.Name = "gpbAdditionalInput"
        Me.gpbAdditionalInput.Size = New System.Drawing.Size(366, 103)
        Me.gpbAdditionalInput.TabIndex = 2
        Me.gpbAdditionalInput.TabStop = False
        '
        'cmbPaymentMode
        '
        Me.cmbPaymentMode.FormattingEnabled = True
        Me.cmbPaymentMode.Items.AddRange(New Object() {"Cheque", "Cash"})
        Me.cmbPaymentMode.Location = New System.Drawing.Point(120, 44)
        Me.cmbPaymentMode.Name = "cmbPaymentMode"
        Me.cmbPaymentMode.Size = New System.Drawing.Size(121, 21)
        Me.cmbPaymentMode.TabIndex = 6
        '
        'lblPaymentMode
        '
        Me.lblPaymentMode.AutoSize = True
        Me.lblPaymentMode.Location = New System.Drawing.Point(16, 49)
        Me.lblPaymentMode.Name = "lblPaymentMode"
        Me.lblPaymentMode.Size = New System.Drawing.Size(78, 13)
        Me.lblPaymentMode.TabIndex = 5
        Me.lblPaymentMode.Text = "Payment Mode"
        '
        'btnOk
        '
        Me.btnOk.Location = New System.Drawing.Point(210, 115)
        Me.btnOk.Name = "btnOk"
        Me.btnOk.Size = New System.Drawing.Size(80, 26)
        Me.btnOk.TabIndex = 4
        Me.btnOk.Text = "OK"
        Me.btnOk.UseVisualStyleBackColor = True
        '
        'btnCancel
        '
        Me.btnCancel.Location = New System.Drawing.Point(296, 114)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(80, 26)
        Me.btnCancel.TabIndex = 3
        Me.btnCancel.Text = "Cancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'cmbBank
        '
        Me.cmbBank.FormattingEnabled = True
        Me.cmbBank.Location = New System.Drawing.Point(120, 17)
        Me.cmbBank.Name = "cmbBank"
        Me.cmbBank.Size = New System.Drawing.Size(229, 21)
        Me.cmbBank.TabIndex = 2
        '
        'lblLabel10
        '
        Me.lblLabel10.AutoSize = True
        Me.lblLabel10.Location = New System.Drawing.Point(104, 48)
        Me.lblLabel10.Name = "lblLabel10"
        Me.lblLabel10.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel10.TabIndex = 1
        Me.lblLabel10.Text = ":"
        '
        'lblLabel9
        '
        Me.lblLabel9.AutoSize = True
        Me.lblLabel9.Location = New System.Drawing.Point(104, 20)
        Me.lblLabel9.Name = "lblLabel9"
        Me.lblLabel9.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel9.TabIndex = 1
        Me.lblLabel9.Text = ":"
        '
        'lblSelectBank
        '
        Me.lblSelectBank.AutoSize = True
        Me.lblSelectBank.Location = New System.Drawing.Point(16, 20)
        Me.lblSelectBank.Name = "lblSelectBank"
        Me.lblSelectBank.Size = New System.Drawing.Size(65, 13)
        Me.lblSelectBank.TabIndex = 0
        Me.lblSelectBank.Text = "Select Bank"
        '
        'lblTokenId
        '
        Me.lblTokenId.AutoSize = True
        Me.lblTokenId.Location = New System.Drawing.Point(16, 78)
        Me.lblTokenId.Name = "lblTokenId"
        Me.lblTokenId.Size = New System.Drawing.Size(79, 13)
        Me.lblTokenId.TabIndex = 7
        Me.lblTokenId.Text = "Pay Token No."
        '
        'lblColon11
        '
        Me.lblColon11.AutoSize = True
        Me.lblColon11.Location = New System.Drawing.Point(104, 78)
        Me.lblColon11.Name = "lblColon11"
        Me.lblColon11.Size = New System.Drawing.Size(10, 13)
        Me.lblColon11.TabIndex = 1
        Me.lblColon11.Text = ":"
        '
        'txtTokenId
        '
        Me.txtTokenId.Location = New System.Drawing.Point(120, 73)
        Me.txtTokenId.Name = "txtTokenId"
        Me.txtTokenId.Size = New System.Drawing.Size(121, 20)
        Me.txtTokenId.TabIndex = 8
        '
        'frmPrepayment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(733, 407)
        Me.Controls.Add(Me.pnlSelectBank)
        Me.Controls.Add(Me.gpbOutstanding)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.btnPost)
        Me.Controls.Add(Me.rbtLoanClose)
        Me.Controls.Add(Me.rbtPrepayment)
        Me.Controls.Add(Me.gpbPrepayment)
        Me.Controls.Add(Me.cmbPrepaymentType)
        Me.Controls.Add(Me.gpbOtherCost)
        Me.Controls.Add(Me.gpbAddSubstract)
        Me.Controls.Add(Me.lblLabel1)
        Me.Controls.Add(Me.lblDate)
        Me.Controls.Add(Me.dtpDate)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmPrepayment"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Prepayment"
        Me.gpbAddSubstract.ResumeLayout(False)
        Me.gpbAddSubstract.PerformLayout()
        CType(Me.dgvOutstandingList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gpbPrepayment.ResumeLayout(False)
        Me.gpbPrepayment.PerformLayout()
        CType(Me.dgvPrepayment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gpbOutstanding.ResumeLayout(False)
        Me.gpbOutstanding.PerformLayout()
        Me.gpbOtherCost.ResumeLayout(False)
        Me.gpbOtherCost.PerformLayout()
        Me.pnlSelectBank.ResumeLayout(False)
        Me.gpbAdditionalInput.ResumeLayout(False)
        Me.gpbAdditionalInput.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents gpbAddSubstract As System.Windows.Forms.GroupBox
    Friend WithEvents btnAddToGrid As System.Windows.Forms.Button
    Friend WithEvents txtAddSubtractAmount As System.Windows.Forms.TextBox
    Friend WithEvents lblAddSubtractAmount As System.Windows.Forms.Label
    Friend WithEvents lblLedgerHead As System.Windows.Forms.Label
    Friend WithEvents lblAddSubtract As System.Windows.Forms.Label
    Friend WithEvents cmbLedger As System.Windows.Forms.ComboBox
    Friend WithEvents txtLoanNo As System.Windows.Forms.TextBox
    Friend WithEvents lblLabel1 As System.Windows.Forms.Label
    Friend WithEvents lblDate As System.Windows.Forms.Label
    Friend WithEvents dtpDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblLabel2 As System.Windows.Forms.Label
    Friend WithEvents lblLoanNo As System.Windows.Forms.Label
    Friend WithEvents rbtPrepayment As System.Windows.Forms.RadioButton
    Friend WithEvents rbtLoanClose As System.Windows.Forms.RadioButton
    Friend WithEvents ckbAllSelect As System.Windows.Forms.CheckBox
    Friend WithEvents dgvOutstandingList As System.Windows.Forms.DataGridView
    Friend WithEvents btnPost As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnPrint As System.Windows.Forms.Button
    Friend WithEvents lblClientName As System.Windows.Forms.Label
    Friend WithEvents txtOutstandingTotal As System.Windows.Forms.TextBox
    Friend WithEvents gpbPrepayment As System.Windows.Forms.GroupBox
    Friend WithEvents txtPrepaymentAmount As System.Windows.Forms.TextBox
    Friend WithEvents lblPrepaymentAmount As System.Windows.Forms.Label
    Friend WithEvents dgvPrepayment As System.Windows.Forms.DataGridView
    Friend WithEvents cmbPrepaymentType As System.Windows.Forms.ComboBox
    Friend WithEvents lblPercent As System.Windows.Forms.Label
    Friend WithEvents lblPrepaymentCharge As System.Windows.Forms.Label
    Friend WithEvents txtPerpaymentRate As System.Windows.Forms.TextBox
    Friend WithEvents gpbOutstanding As System.Windows.Forms.GroupBox
    Friend WithEvents lblLabel3 As System.Windows.Forms.Label
    Friend WithEvents lblOutstandingTotal As System.Windows.Forms.Label
    Friend WithEvents lblLabel6 As System.Windows.Forms.Label
    Friend WithEvents lblPaymentTotal As System.Windows.Forms.Label
    Friend WithEvents txtTotalAmountPrepayment As System.Windows.Forms.TextBox
    Friend WithEvents lblLabel4 As System.Windows.Forms.Label
    Friend WithEvents lblLabel5 As System.Windows.Forms.Label
    Friend WithEvents gpbOtherCost As System.Windows.Forms.GroupBox
    Friend WithEvents lblLabel7 As System.Windows.Forms.Label
    Friend WithEvents lblLabel8 As System.Windows.Forms.Label
    Friend WithEvents btnAddCost As System.Windows.Forms.Button
    Friend WithEvents txtCostAmount As System.Windows.Forms.TextBox
    Friend WithEvents lblCostAmount As System.Windows.Forms.Label
    Friend WithEvents lblCostTitle As System.Windows.Forms.Label
    Friend WithEvents lblASPrepaymentAmount As System.Windows.Forms.Label
    Friend WithEvents cmbOtherCost As System.Windows.Forms.ComboBox
    Friend WithEvents lblEmiStartDate As System.Windows.Forms.Label
    Friend WithEvents pnlSelectBank As System.Windows.Forms.Panel
    Friend WithEvents gpbAdditionalInput As System.Windows.Forms.GroupBox
    Friend WithEvents btnOk As System.Windows.Forms.Button
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents cmbBank As System.Windows.Forms.ComboBox
    Friend WithEvents lblLabel9 As System.Windows.Forms.Label
    Friend WithEvents lblSelectBank As System.Windows.Forms.Label
    Friend WithEvents cmbPaymentMode As System.Windows.Forms.ComboBox
    Friend WithEvents lblPaymentMode As System.Windows.Forms.Label
    Friend WithEvents lblLabel10 As System.Windows.Forms.Label
    Friend WithEvents txtTokenId As System.Windows.Forms.TextBox
    Friend WithEvents lblTokenId As System.Windows.Forms.Label
    Friend WithEvents lblColon11 As System.Windows.Forms.Label
End Class
