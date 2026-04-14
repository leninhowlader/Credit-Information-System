<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPemiSchedule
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
        Me.dtpCalculationDate = New System.Windows.Forms.DateTimePicker
        Me.lblCalculationDate = New System.Windows.Forms.Label
        Me.dgvLoanList = New System.Windows.Forms.DataGridView
        Me.dgvDisbursementList = New System.Windows.Forms.DataGridView
        Me.gpbLoanList = New System.Windows.Forms.GroupBox
        Me.lblDtic = New System.Windows.Forms.Label
        Me.lblLoanTitle = New System.Windows.Forms.Label
        Me.gpbDisbursement = New System.Windows.Forms.GroupBox
        Me.lblDisbursementTitle = New System.Windows.Forms.Label
        Me.lblTotalReceivable = New System.Windows.Forms.Label
        Me.txtTotalReceivable = New System.Windows.Forms.TextBox
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnSave = New System.Windows.Forms.Button
        Me.gpbReceivableAmount = New System.Windows.Forms.GroupBox
        Me.lblLabel3 = New System.Windows.Forms.Label
        Me.lblLabel1 = New System.Windows.Forms.Label
        Me.rbtRegular = New System.Windows.Forms.RadioButton
        Me.rbtIrregular = New System.Windows.Forms.RadioButton
        Me.txtLoanNo = New System.Windows.Forms.TextBox
        Me.btnPrint = New System.Windows.Forms.Button
        Me.panelLoanNumber = New System.Windows.Forms.Panel
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.lblColon1 = New System.Windows.Forms.Label
        Me.txtPrintLoan = New System.Windows.Forms.TextBox
        Me.lblLoanNo = New System.Windows.Forms.Label
        Me.btnCancel = New System.Windows.Forms.Button
        Me.btnOk = New System.Windows.Forms.Button
        CType(Me.dgvLoanList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvDisbursementList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gpbLoanList.SuspendLayout()
        Me.gpbDisbursement.SuspendLayout()
        Me.gpbReceivableAmount.SuspendLayout()
        Me.panelLoanNumber.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'dtpCalculationDate
        '
        Me.dtpCalculationDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpCalculationDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpCalculationDate.Location = New System.Drawing.Point(550, 10)
        Me.dtpCalculationDate.Name = "dtpCalculationDate"
        Me.dtpCalculationDate.Size = New System.Drawing.Size(88, 20)
        Me.dtpCalculationDate.TabIndex = 0
        '
        'lblCalculationDate
        '
        Me.lblCalculationDate.AutoSize = True
        Me.lblCalculationDate.Location = New System.Drawing.Point(408, 12)
        Me.lblCalculationDate.Name = "lblCalculationDate"
        Me.lblCalculationDate.Size = New System.Drawing.Size(85, 13)
        Me.lblCalculationDate.TabIndex = 2
        Me.lblCalculationDate.Text = "Calculation Date"
        '
        'dgvLoanList
        '
        Me.dgvLoanList.AllowUserToAddRows = False
        Me.dgvLoanList.AllowUserToDeleteRows = False
        Me.dgvLoanList.AllowUserToResizeRows = False
        Me.dgvLoanList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvLoanList.Location = New System.Drawing.Point(13, 22)
        Me.dgvLoanList.Name = "dgvLoanList"
        Me.dgvLoanList.RowHeadersWidth = 28
        Me.dgvLoanList.RowTemplate.Height = 20
        Me.dgvLoanList.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgvLoanList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvLoanList.Size = New System.Drawing.Size(334, 183)
        Me.dgvLoanList.TabIndex = 3
        '
        'dgvDisbursementList
        '
        Me.dgvDisbursementList.AllowUserToAddRows = False
        Me.dgvDisbursementList.AllowUserToDeleteRows = False
        Me.dgvDisbursementList.AllowUserToResizeRows = False
        Me.dgvDisbursementList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvDisbursementList.Location = New System.Drawing.Point(16, 19)
        Me.dgvDisbursementList.Name = "dgvDisbursementList"
        Me.dgvDisbursementList.RowHeadersWidth = 28
        Me.dgvDisbursementList.RowTemplate.Height = 20
        Me.dgvDisbursementList.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgvDisbursementList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvDisbursementList.Size = New System.Drawing.Size(227, 146)
        Me.dgvDisbursementList.TabIndex = 4
        '
        'gpbLoanList
        '
        Me.gpbLoanList.Controls.Add(Me.lblDtic)
        Me.gpbLoanList.Controls.Add(Me.dgvLoanList)
        Me.gpbLoanList.Controls.Add(Me.lblLoanTitle)
        Me.gpbLoanList.Location = New System.Drawing.Point(12, 68)
        Me.gpbLoanList.Name = "gpbLoanList"
        Me.gpbLoanList.Size = New System.Drawing.Size(367, 239)
        Me.gpbLoanList.TabIndex = 5
        Me.gpbLoanList.TabStop = False
        '
        'lblDtic
        '
        Me.lblDtic.AutoSize = True
        Me.lblDtic.Location = New System.Drawing.Point(13, 210)
        Me.lblDtic.Name = "lblDtic"
        Me.lblDtic.Size = New System.Drawing.Size(158, 13)
        Me.lblDtic.TabIndex = 4
        Me.lblDtic.Text = "[DTIC: Date till interest charged]"
        '
        'lblLoanTitle
        '
        Me.lblLoanTitle.AutoSize = True
        Me.lblLoanTitle.Location = New System.Drawing.Point(10, 0)
        Me.lblLoanTitle.Name = "lblLoanTitle"
        Me.lblLoanTitle.Size = New System.Drawing.Size(191, 13)
        Me.lblLoanTitle.TabIndex = 2
        Me.lblLoanTitle.Text = "Loan Number under PEMI/IDCP Stage"
        '
        'gpbDisbursement
        '
        Me.gpbDisbursement.Controls.Add(Me.lblDisbursementTitle)
        Me.gpbDisbursement.Controls.Add(Me.dgvDisbursementList)
        Me.gpbDisbursement.Location = New System.Drawing.Point(395, 68)
        Me.gpbDisbursement.Name = "gpbDisbursement"
        Me.gpbDisbursement.Size = New System.Drawing.Size(263, 184)
        Me.gpbDisbursement.TabIndex = 5
        Me.gpbDisbursement.TabStop = False
        '
        'lblDisbursementTitle
        '
        Me.lblDisbursementTitle.AutoSize = True
        Me.lblDisbursementTitle.Location = New System.Drawing.Point(13, 0)
        Me.lblDisbursementTitle.Name = "lblDisbursementTitle"
        Me.lblDisbursementTitle.Size = New System.Drawing.Size(71, 13)
        Me.lblDisbursementTitle.TabIndex = 2
        Me.lblDisbursementTitle.Text = "Disbursement"
        '
        'lblTotalReceivable
        '
        Me.lblTotalReceivable.AutoSize = True
        Me.lblTotalReceivable.Location = New System.Drawing.Point(13, 22)
        Me.lblTotalReceivable.Name = "lblTotalReceivable"
        Me.lblTotalReceivable.Size = New System.Drawing.Size(88, 13)
        Me.lblTotalReceivable.TabIndex = 6
        Me.lblTotalReceivable.Text = "Total Receivable"
        '
        'txtTotalReceivable
        '
        Me.txtTotalReceivable.BackColor = System.Drawing.Color.White
        Me.txtTotalReceivable.Location = New System.Drawing.Point(155, 19)
        Me.txtTotalReceivable.Name = "txtTotalReceivable"
        Me.txtTotalReceivable.ReadOnly = True
        Me.txtTotalReceivable.Size = New System.Drawing.Size(88, 20)
        Me.txtTotalReceivable.TabIndex = 1
        Me.txtTotalReceivable.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(577, 323)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(80, 26)
        Me.btnClose.TabIndex = 7
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(486, 323)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(80, 26)
        Me.btnSave.TabIndex = 7
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'gpbReceivableAmount
        '
        Me.gpbReceivableAmount.Controls.Add(Me.txtTotalReceivable)
        Me.gpbReceivableAmount.Controls.Add(Me.lblTotalReceivable)
        Me.gpbReceivableAmount.Controls.Add(Me.lblLabel3)
        Me.gpbReceivableAmount.Location = New System.Drawing.Point(395, 258)
        Me.gpbReceivableAmount.Name = "gpbReceivableAmount"
        Me.gpbReceivableAmount.Size = New System.Drawing.Size(263, 49)
        Me.gpbReceivableAmount.TabIndex = 8
        Me.gpbReceivableAmount.TabStop = False
        '
        'lblLabel3
        '
        Me.lblLabel3.AutoSize = True
        Me.lblLabel3.Location = New System.Drawing.Point(137, 22)
        Me.lblLabel3.Name = "lblLabel3"
        Me.lblLabel3.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel3.TabIndex = 2
        Me.lblLabel3.Text = ":"
        '
        'lblLabel1
        '
        Me.lblLabel1.AutoSize = True
        Me.lblLabel1.Location = New System.Drawing.Point(532, 12)
        Me.lblLabel1.Name = "lblLabel1"
        Me.lblLabel1.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel1.TabIndex = 2
        Me.lblLabel1.Text = ":"
        '
        'rbtRegular
        '
        Me.rbtRegular.AutoSize = True
        Me.rbtRegular.Checked = True
        Me.rbtRegular.Location = New System.Drawing.Point(25, 10)
        Me.rbtRegular.Name = "rbtRegular"
        Me.rbtRegular.Size = New System.Drawing.Size(62, 17)
        Me.rbtRegular.TabIndex = 9
        Me.rbtRegular.TabStop = True
        Me.rbtRegular.Text = "Regular"
        Me.rbtRegular.UseVisualStyleBackColor = True
        '
        'rbtIrregular
        '
        Me.rbtIrregular.AutoSize = True
        Me.rbtIrregular.Location = New System.Drawing.Point(25, 34)
        Me.rbtIrregular.Name = "rbtIrregular"
        Me.rbtIrregular.Size = New System.Drawing.Size(63, 17)
        Me.rbtIrregular.TabIndex = 9
        Me.rbtIrregular.Text = "Irregular"
        Me.rbtIrregular.UseVisualStyleBackColor = True
        '
        'txtLoanNo
        '
        Me.txtLoanNo.Location = New System.Drawing.Point(111, 34)
        Me.txtLoanNo.Name = "txtLoanNo"
        Me.txtLoanNo.Size = New System.Drawing.Size(71, 20)
        Me.txtLoanNo.TabIndex = 10
        '
        'btnPrint
        '
        Me.btnPrint.Location = New System.Drawing.Point(395, 323)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(80, 26)
        Me.btnPrint.TabIndex = 7
        Me.btnPrint.Text = "Print"
        Me.btnPrint.UseVisualStyleBackColor = True
        '
        'panelLoanNumber
        '
        Me.panelLoanNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.panelLoanNumber.Controls.Add(Me.GroupBox1)
        Me.panelLoanNumber.Controls.Add(Me.btnCancel)
        Me.panelLoanNumber.Controls.Add(Me.btnOk)
        Me.panelLoanNumber.Location = New System.Drawing.Point(250, 251)
        Me.panelLoanNumber.Name = "panelLoanNumber"
        Me.panelLoanNumber.Size = New System.Drawing.Size(224, 97)
        Me.panelLoanNumber.TabIndex = 11
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblColon1)
        Me.GroupBox1.Controls.Add(Me.txtPrintLoan)
        Me.GroupBox1.Controls.Add(Me.lblLoanNo)
        Me.GroupBox1.Location = New System.Drawing.Point(8, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(206, 47)
        Me.GroupBox1.TabIndex = 3
        Me.GroupBox1.TabStop = False
        '
        'lblColon1
        '
        Me.lblColon1.AutoSize = True
        Me.lblColon1.Location = New System.Drawing.Point(89, 22)
        Me.lblColon1.Name = "lblColon1"
        Me.lblColon1.Size = New System.Drawing.Size(10, 13)
        Me.lblColon1.TabIndex = 2
        Me.lblColon1.Text = ":"
        '
        'txtPrintLoan
        '
        Me.txtPrintLoan.Location = New System.Drawing.Point(105, 19)
        Me.txtPrintLoan.Name = "txtPrintLoan"
        Me.txtPrintLoan.Size = New System.Drawing.Size(91, 20)
        Me.txtPrintLoan.TabIndex = 1
        '
        'lblLoanNo
        '
        Me.lblLoanNo.AutoSize = True
        Me.lblLoanNo.Location = New System.Drawing.Point(12, 22)
        Me.lblLoanNo.Name = "lblLoanNo"
        Me.lblLoanNo.Size = New System.Drawing.Size(51, 13)
        Me.lblLoanNo.TabIndex = 0
        Me.lblLoanNo.Text = "Loan No."
        '
        'btnCancel
        '
        Me.btnCancel.Location = New System.Drawing.Point(134, 60)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(80, 26)
        Me.btnCancel.TabIndex = 2
        Me.btnCancel.Text = "Cancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'btnOk
        '
        Me.btnOk.Location = New System.Drawing.Point(48, 60)
        Me.btnOk.Name = "btnOk"
        Me.btnOk.Size = New System.Drawing.Size(80, 26)
        Me.btnOk.TabIndex = 2
        Me.btnOk.Text = "OK"
        Me.btnOk.UseVisualStyleBackColor = True
        '
        'frmPemiSchedule
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(673, 359)
        Me.Controls.Add(Me.panelLoanNumber)
        Me.Controls.Add(Me.txtLoanNo)
        Me.Controls.Add(Me.rbtIrregular)
        Me.Controls.Add(Me.rbtRegular)
        Me.Controls.Add(Me.gpbReceivableAmount)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.gpbDisbursement)
        Me.Controls.Add(Me.gpbLoanList)
        Me.Controls.Add(Me.lblLabel1)
        Me.Controls.Add(Me.lblCalculationDate)
        Me.Controls.Add(Me.dtpCalculationDate)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.Name = "frmPemiSchedule"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "PEMI/IDCP Schedule"
        CType(Me.dgvLoanList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvDisbursementList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gpbLoanList.ResumeLayout(False)
        Me.gpbLoanList.PerformLayout()
        Me.gpbDisbursement.ResumeLayout(False)
        Me.gpbDisbursement.PerformLayout()
        Me.gpbReceivableAmount.ResumeLayout(False)
        Me.gpbReceivableAmount.PerformLayout()
        Me.panelLoanNumber.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dtpCalculationDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblCalculationDate As System.Windows.Forms.Label
    Friend WithEvents dgvLoanList As System.Windows.Forms.DataGridView
    Friend WithEvents dgvDisbursementList As System.Windows.Forms.DataGridView
    Friend WithEvents gpbLoanList As System.Windows.Forms.GroupBox
    Friend WithEvents lblLoanTitle As System.Windows.Forms.Label
    Friend WithEvents gpbDisbursement As System.Windows.Forms.GroupBox
    Friend WithEvents lblDisbursementTitle As System.Windows.Forms.Label
    Friend WithEvents lblTotalReceivable As System.Windows.Forms.Label
    Friend WithEvents txtTotalReceivable As System.Windows.Forms.TextBox
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents gpbReceivableAmount As System.Windows.Forms.GroupBox
    Friend WithEvents lblLabel3 As System.Windows.Forms.Label
    Friend WithEvents lblLabel1 As System.Windows.Forms.Label
    Friend WithEvents rbtRegular As System.Windows.Forms.RadioButton
    Friend WithEvents rbtIrregular As System.Windows.Forms.RadioButton
    Friend WithEvents txtLoanNo As System.Windows.Forms.TextBox
    Friend WithEvents lblDtic As System.Windows.Forms.Label
    Friend WithEvents btnPrint As System.Windows.Forms.Button
    Friend WithEvents panelLoanNumber As System.Windows.Forms.Panel
    Friend WithEvents txtPrintLoan As System.Windows.Forms.TextBox
    Friend WithEvents lblLoanNo As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents lblColon1 As System.Windows.Forms.Label
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents btnOk As System.Windows.Forms.Button
End Class
