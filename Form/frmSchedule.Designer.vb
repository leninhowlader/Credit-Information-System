<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSchedule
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
        Me.gpbLoanInfo = New System.Windows.Forms.GroupBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.ckbTenthCeiling = New System.Windows.Forms.CheckBox
        Me.cmbProduct = New System.Windows.Forms.ComboBox
        Me.Label17 = New System.Windows.Forms.Label
        Me.Label16 = New System.Windows.Forms.Label
        Me.Label15 = New System.Windows.Forms.Label
        Me.Label14 = New System.Windows.Forms.Label
        Me.Label13 = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.Label11 = New System.Windows.Forms.Label
        Me.Label10 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.lblPaymentInterval = New System.Windows.Forms.Label
        Me.txtPaymentInterval = New System.Windows.Forms.TextBox
        Me.lblGracePeriodRest = New System.Windows.Forms.Label
        Me.lblGraceUnit = New System.Windows.Forms.Label
        Me.lblGracePeriod = New System.Windows.Forms.Label
        Me.txtGraceRest = New System.Windows.Forms.TextBox
        Me.lblStartDate = New System.Windows.Forms.Label
        Me.txtInGracePrd = New System.Windows.Forms.TextBox
        Me.dtpStartDate = New System.Windows.Forms.DateTimePicker
        Me.lblName = New System.Windows.Forms.Label
        Me.txtInterestRest = New System.Windows.Forms.TextBox
        Me.lblInterestRest = New System.Windows.Forms.Label
        Me.lblLoanNo = New System.Windows.Forms.Label
        Me.txtLoanNo = New System.Windows.Forms.TextBox
        Me.lblPercent = New System.Windows.Forms.Label
        Me.lblTermUnit = New System.Windows.Forms.Label
        Me.txtInstallmentSize = New System.Windows.Forms.TextBox
        Me.txtInterestRate = New System.Windows.Forms.TextBox
        Me.txtLoanTerm = New System.Windows.Forms.TextBox
        Me.lblInstallmentSize = New System.Windows.Forms.Label
        Me.lblInterestRate = New System.Windows.Forms.Label
        Me.lblLoanTerm = New System.Windows.Forms.Label
        Me.lblLoanAmount = New System.Windows.Forms.Label
        Me.txtLoanAmount = New System.Windows.Forms.TextBox
        Me.tbcSchedule = New System.Windows.Forms.TabControl
        Me.TabPage1 = New System.Windows.Forms.TabPage
        Me.dgvSchedule = New System.Windows.Forms.DataGridView
        Me.gpbScheduleMethod = New System.Windows.Forms.GroupBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.rbtSerial = New System.Windows.Forms.RadioButton
        Me.rbtAnnuity = New System.Windows.Forms.RadioButton
        Me.gpbPaymentMode = New System.Windows.Forms.GroupBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.rbtEndOfMonth = New System.Windows.Forms.RadioButton
        Me.rbtBeginningOfMonth = New System.Windows.Forms.RadioButton
        Me.gpbCalculationOption = New System.Windows.Forms.GroupBox
        Me.rbtInterestRate = New System.Windows.Forms.RadioButton
        Me.rbtLoanTerm = New System.Windows.Forms.RadioButton
        Me.rbtInstallment = New System.Windows.Forms.RadioButton
        Me.Label5 = New System.Windows.Forms.Label
        Me.cmdClose = New System.Windows.Forms.Button
        Me.btnSave = New System.Windows.Forms.Button
        Me.cmdPrint = New System.Windows.Forms.Button
        Me.btnSchedule = New System.Windows.Forms.Button
        Me.rbtPlainSchedule = New System.Windows.Forms.RadioButton
        Me.rbtZeroInterest = New System.Windows.Forms.RadioButton
        Me.rbtTermEndDownpay = New System.Windows.Forms.RadioButton
        Me.rbtFullSchedule = New System.Windows.Forms.RadioButton
        Me.rbtSelectedSchedule = New System.Windows.Forms.RadioButton
        Me.txtFrom = New System.Windows.Forms.TextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtTo = New System.Windows.Forms.TextBox
        Me.grpPrintOption = New System.Windows.Forms.GroupBox
        Me.lblFrom = New System.Windows.Forms.Label
        Me.pnlPrint = New System.Windows.Forms.Panel
        Me.btnCancel = New System.Windows.Forms.Button
        Me.btnOk = New System.Windows.Forms.Button
        Me.gpbLoanInfo.SuspendLayout()
        Me.tbcSchedule.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        CType(Me.dgvSchedule, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gpbScheduleMethod.SuspendLayout()
        Me.gpbPaymentMode.SuspendLayout()
        Me.gpbCalculationOption.SuspendLayout()
        Me.grpPrintOption.SuspendLayout()
        Me.pnlPrint.SuspendLayout()
        Me.SuspendLayout()
        '
        'gpbLoanInfo
        '
        Me.gpbLoanInfo.Controls.Add(Me.Label2)
        Me.gpbLoanInfo.Controls.Add(Me.Label1)
        Me.gpbLoanInfo.Controls.Add(Me.ckbTenthCeiling)
        Me.gpbLoanInfo.Controls.Add(Me.cmbProduct)
        Me.gpbLoanInfo.Controls.Add(Me.Label17)
        Me.gpbLoanInfo.Controls.Add(Me.Label16)
        Me.gpbLoanInfo.Controls.Add(Me.Label15)
        Me.gpbLoanInfo.Controls.Add(Me.Label14)
        Me.gpbLoanInfo.Controls.Add(Me.Label13)
        Me.gpbLoanInfo.Controls.Add(Me.Label12)
        Me.gpbLoanInfo.Controls.Add(Me.Label11)
        Me.gpbLoanInfo.Controls.Add(Me.Label10)
        Me.gpbLoanInfo.Controls.Add(Me.Label9)
        Me.gpbLoanInfo.Controls.Add(Me.Label8)
        Me.gpbLoanInfo.Controls.Add(Me.lblPaymentInterval)
        Me.gpbLoanInfo.Controls.Add(Me.txtPaymentInterval)
        Me.gpbLoanInfo.Controls.Add(Me.lblGracePeriodRest)
        Me.gpbLoanInfo.Controls.Add(Me.lblGraceUnit)
        Me.gpbLoanInfo.Controls.Add(Me.lblGracePeriod)
        Me.gpbLoanInfo.Controls.Add(Me.txtGraceRest)
        Me.gpbLoanInfo.Controls.Add(Me.lblStartDate)
        Me.gpbLoanInfo.Controls.Add(Me.txtInGracePrd)
        Me.gpbLoanInfo.Controls.Add(Me.dtpStartDate)
        Me.gpbLoanInfo.Controls.Add(Me.lblName)
        Me.gpbLoanInfo.Controls.Add(Me.txtInterestRest)
        Me.gpbLoanInfo.Controls.Add(Me.lblInterestRest)
        Me.gpbLoanInfo.Controls.Add(Me.lblLoanNo)
        Me.gpbLoanInfo.Controls.Add(Me.txtLoanNo)
        Me.gpbLoanInfo.Controls.Add(Me.lblPercent)
        Me.gpbLoanInfo.Controls.Add(Me.lblTermUnit)
        Me.gpbLoanInfo.Controls.Add(Me.txtInstallmentSize)
        Me.gpbLoanInfo.Controls.Add(Me.txtInterestRate)
        Me.gpbLoanInfo.Controls.Add(Me.txtLoanTerm)
        Me.gpbLoanInfo.Controls.Add(Me.lblInstallmentSize)
        Me.gpbLoanInfo.Controls.Add(Me.lblInterestRate)
        Me.gpbLoanInfo.Controls.Add(Me.lblLoanTerm)
        Me.gpbLoanInfo.Controls.Add(Me.lblLoanAmount)
        Me.gpbLoanInfo.Controls.Add(Me.txtLoanAmount)
        Me.gpbLoanInfo.Location = New System.Drawing.Point(13, 10)
        Me.gpbLoanInfo.Name = "gpbLoanInfo"
        Me.gpbLoanInfo.Size = New System.Drawing.Size(476, 218)
        Me.gpbLoanInfo.TabIndex = 0
        Me.gpbLoanInfo.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(303, 24)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(10, 13)
        Me.Label2.TabIndex = 25
        Me.Label2.Text = ":"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(242, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 13)
        Me.Label1.TabIndex = 24
        Me.Label1.Text = "Product "
        '
        'ckbTenthCeiling
        '
        Me.ckbTenthCeiling.AutoSize = True
        Me.ckbTenthCeiling.Location = New System.Drawing.Point(220, 182)
        Me.ckbTenthCeiling.Name = "ckbTenthCeiling"
        Me.ckbTenthCeiling.Size = New System.Drawing.Size(159, 17)
        Me.ckbTenthCeiling.TabIndex = 37
        Me.ckbTenthCeiling.Text = "Ceiling (with significance 10)"
        Me.ckbTenthCeiling.UseVisualStyleBackColor = True
        '
        'cmbProduct
        '
        Me.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbProduct.FormattingEnabled = True
        Me.cmbProduct.Location = New System.Drawing.Point(319, 16)
        Me.cmbProduct.Name = "cmbProduct"
        Me.cmbProduct.Size = New System.Drawing.Size(146, 21)
        Me.cmbProduct.TabIndex = 26
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(356, 157)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(10, 13)
        Me.Label17.TabIndex = 35
        Me.Label17.Text = ":"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(356, 131)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(10, 13)
        Me.Label16.TabIndex = 32
        Me.Label16.Text = ":"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(356, 105)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(10, 13)
        Me.Label15.TabIndex = 28
        Me.Label15.Text = ":"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(99, 183)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(10, 13)
        Me.Label14.TabIndex = 22
        Me.Label14.Text = ":"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(99, 131)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(10, 13)
        Me.Label13.TabIndex = 16
        Me.Label13.Text = ":"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(99, 105)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(10, 13)
        Me.Label12.TabIndex = 12
        Me.Label12.Text = ":"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(99, 79)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(10, 13)
        Me.Label11.TabIndex = 8
        Me.Label11.Text = ":"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(99, 53)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(10, 13)
        Me.Label10.TabIndex = 5
        Me.Label10.Text = ":"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(99, 27)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(10, 13)
        Me.Label9.TabIndex = 2
        Me.Label9.Text = ":"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(99, 157)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(10, 13)
        Me.Label8.TabIndex = 19
        Me.Label8.Text = ":"
        '
        'lblPaymentInterval
        '
        Me.lblPaymentInterval.AutoSize = True
        Me.lblPaymentInterval.Location = New System.Drawing.Point(12, 157)
        Me.lblPaymentInterval.Name = "lblPaymentInterval"
        Me.lblPaymentInterval.Size = New System.Drawing.Size(86, 13)
        Me.lblPaymentInterval.TabIndex = 18
        Me.lblPaymentInterval.Text = "Payment Interval"
        '
        'txtPaymentInterval
        '
        Me.txtPaymentInterval.Location = New System.Drawing.Point(116, 154)
        Me.txtPaymentInterval.Name = "txtPaymentInterval"
        Me.txtPaymentInterval.Size = New System.Drawing.Size(41, 20)
        Me.txtPaymentInterval.TabIndex = 20
        Me.txtPaymentInterval.Text = "0"
        '
        'lblGracePeriodRest
        '
        Me.lblGracePeriodRest.AutoSize = True
        Me.lblGracePeriodRest.Location = New System.Drawing.Point(236, 131)
        Me.lblGracePeriodRest.Name = "lblGracePeriodRest"
        Me.lblGracePeriodRest.Size = New System.Drawing.Size(94, 13)
        Me.lblGracePeriodRest.TabIndex = 31
        Me.lblGracePeriodRest.Text = "Grace Period Rest"
        '
        'lblGraceUnit
        '
        Me.lblGraceUnit.AutoSize = True
        Me.lblGraceUnit.Location = New System.Drawing.Point(412, 105)
        Me.lblGraceUnit.Name = "lblGraceUnit"
        Me.lblGraceUnit.Size = New System.Drawing.Size(53, 13)
        Me.lblGraceUnit.TabIndex = 30
        Me.lblGraceUnit.Text = "(in month)"
        '
        'lblGracePeriod
        '
        Me.lblGracePeriod.AutoSize = True
        Me.lblGracePeriod.Location = New System.Drawing.Point(236, 105)
        Me.lblGracePeriod.Name = "lblGracePeriod"
        Me.lblGracePeriod.Size = New System.Drawing.Size(96, 13)
        Me.lblGracePeriod.TabIndex = 27
        Me.lblGracePeriod.Text = "Initial Grace Period"
        '
        'txtGraceRest
        '
        Me.txtGraceRest.Location = New System.Drawing.Point(372, 128)
        Me.txtGraceRest.Name = "txtGraceRest"
        Me.txtGraceRest.Size = New System.Drawing.Size(39, 20)
        Me.txtGraceRest.TabIndex = 33
        Me.txtGraceRest.Text = "1"
        '
        'lblStartDate
        '
        Me.lblStartDate.AutoSize = True
        Me.lblStartDate.Location = New System.Drawing.Point(236, 157)
        Me.lblStartDate.Name = "lblStartDate"
        Me.lblStartDate.Size = New System.Drawing.Size(108, 13)
        Me.lblStartDate.TabIndex = 34
        Me.lblStartDate.Text = "Installment Start Date"
        '
        'txtInGracePrd
        '
        Me.txtInGracePrd.Location = New System.Drawing.Point(372, 102)
        Me.txtInGracePrd.Name = "txtInGracePrd"
        Me.txtInGracePrd.Size = New System.Drawing.Size(39, 20)
        Me.txtInGracePrd.TabIndex = 29
        Me.txtInGracePrd.Text = "0"
        '
        'dtpStartDate
        '
        Me.dtpStartDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpStartDate.Location = New System.Drawing.Point(372, 154)
        Me.dtpStartDate.Name = "dtpStartDate"
        Me.dtpStartDate.Size = New System.Drawing.Size(93, 20)
        Me.dtpStartDate.TabIndex = 36
        '
        'lblName
        '
        Me.lblName.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.lblName.Location = New System.Drawing.Point(236, 27)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(224, 15)
        Me.lblName.TabIndex = 21
        '
        'txtInterestRest
        '
        Me.txtInterestRest.Location = New System.Drawing.Point(116, 128)
        Me.txtInterestRest.Name = "txtInterestRest"
        Me.txtInterestRest.Size = New System.Drawing.Size(39, 20)
        Me.txtInterestRest.TabIndex = 17
        Me.txtInterestRest.Text = "12"
        '
        'lblInterestRest
        '
        Me.lblInterestRest.AutoSize = True
        Me.lblInterestRest.Location = New System.Drawing.Point(12, 131)
        Me.lblInterestRest.Name = "lblInterestRest"
        Me.lblInterestRest.Size = New System.Drawing.Size(70, 13)
        Me.lblInterestRest.TabIndex = 15
        Me.lblInterestRest.Text = "Comp. Period"
        '
        'lblLoanNo
        '
        Me.lblLoanNo.AutoSize = True
        Me.lblLoanNo.Location = New System.Drawing.Point(12, 27)
        Me.lblLoanNo.Name = "lblLoanNo"
        Me.lblLoanNo.Size = New System.Drawing.Size(51, 13)
        Me.lblLoanNo.TabIndex = 1
        Me.lblLoanNo.Text = "Loan No."
        '
        'txtLoanNo
        '
        Me.txtLoanNo.Location = New System.Drawing.Point(116, 24)
        Me.txtLoanNo.Name = "txtLoanNo"
        Me.txtLoanNo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtLoanNo.Size = New System.Drawing.Size(92, 20)
        Me.txtLoanNo.TabIndex = 3
        '
        'lblPercent
        '
        Me.lblPercent.AutoSize = True
        Me.lblPercent.Location = New System.Drawing.Point(158, 105)
        Me.lblPercent.Name = "lblPercent"
        Me.lblPercent.Size = New System.Drawing.Size(21, 13)
        Me.lblPercent.TabIndex = 14
        Me.lblPercent.Text = "(%)"
        '
        'lblTermUnit
        '
        Me.lblTermUnit.AutoSize = True
        Me.lblTermUnit.Location = New System.Drawing.Point(158, 79)
        Me.lblTermUnit.Name = "lblTermUnit"
        Me.lblTermUnit.Size = New System.Drawing.Size(53, 13)
        Me.lblTermUnit.TabIndex = 10
        Me.lblTermUnit.Text = "(in month)"
        '
        'txtInstallmentSize
        '
        Me.txtInstallmentSize.Location = New System.Drawing.Point(115, 180)
        Me.txtInstallmentSize.Name = "txtInstallmentSize"
        Me.txtInstallmentSize.Size = New System.Drawing.Size(93, 20)
        Me.txtInstallmentSize.TabIndex = 23
        Me.txtInstallmentSize.Text = "0"
        '
        'txtInterestRate
        '
        Me.txtInterestRate.Location = New System.Drawing.Point(115, 102)
        Me.txtInterestRate.Name = "txtInterestRate"
        Me.txtInterestRate.Size = New System.Drawing.Size(40, 20)
        Me.txtInterestRate.TabIndex = 13
        Me.txtInterestRate.Text = "0"
        '
        'txtLoanTerm
        '
        Me.txtLoanTerm.Location = New System.Drawing.Point(116, 76)
        Me.txtLoanTerm.Name = "txtLoanTerm"
        Me.txtLoanTerm.Size = New System.Drawing.Size(40, 20)
        Me.txtLoanTerm.TabIndex = 9
        Me.txtLoanTerm.Text = "0"
        '
        'lblInstallmentSize
        '
        Me.lblInstallmentSize.AutoSize = True
        Me.lblInstallmentSize.Location = New System.Drawing.Point(12, 183)
        Me.lblInstallmentSize.Name = "lblInstallmentSize"
        Me.lblInstallmentSize.Size = New System.Drawing.Size(80, 13)
        Me.lblInstallmentSize.TabIndex = 21
        Me.lblInstallmentSize.Text = "Installment Size"
        '
        'lblInterestRate
        '
        Me.lblInterestRate.AutoSize = True
        Me.lblInterestRate.Location = New System.Drawing.Point(12, 105)
        Me.lblInterestRate.Name = "lblInterestRate"
        Me.lblInterestRate.Size = New System.Drawing.Size(68, 13)
        Me.lblInterestRate.TabIndex = 11
        Me.lblInterestRate.Text = "Interest Rate"
        '
        'lblLoanTerm
        '
        Me.lblLoanTerm.AutoSize = True
        Me.lblLoanTerm.Location = New System.Drawing.Point(12, 79)
        Me.lblLoanTerm.Name = "lblLoanTerm"
        Me.lblLoanTerm.Size = New System.Drawing.Size(58, 13)
        Me.lblLoanTerm.TabIndex = 7
        Me.lblLoanTerm.Text = "Loan Term"
        '
        'lblLoanAmount
        '
        Me.lblLoanAmount.AutoSize = True
        Me.lblLoanAmount.Location = New System.Drawing.Point(12, 53)
        Me.lblLoanAmount.Name = "lblLoanAmount"
        Me.lblLoanAmount.Size = New System.Drawing.Size(70, 13)
        Me.lblLoanAmount.TabIndex = 4
        Me.lblLoanAmount.Text = "Loan Amount"
        '
        'txtLoanAmount
        '
        Me.txtLoanAmount.Location = New System.Drawing.Point(116, 50)
        Me.txtLoanAmount.Name = "txtLoanAmount"
        Me.txtLoanAmount.Size = New System.Drawing.Size(92, 20)
        Me.txtLoanAmount.TabIndex = 6
        Me.txtLoanAmount.Text = "0"
        '
        'tbcSchedule
        '
        Me.tbcSchedule.Controls.Add(Me.TabPage1)
        Me.tbcSchedule.Location = New System.Drawing.Point(13, 245)
        Me.tbcSchedule.Name = "tbcSchedule"
        Me.tbcSchedule.SelectedIndex = 0
        Me.tbcSchedule.Size = New System.Drawing.Size(631, 221)
        Me.tbcSchedule.TabIndex = 43
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.dgvSchedule)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(623, 195)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Schedule"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'dgvSchedule
        '
        Me.dgvSchedule.AllowUserToAddRows = False
        Me.dgvSchedule.AllowUserToDeleteRows = False
        Me.dgvSchedule.AllowUserToResizeColumns = False
        Me.dgvSchedule.AllowUserToResizeRows = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvSchedule.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvSchedule.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvSchedule.Location = New System.Drawing.Point(11, 12)
        Me.dgvSchedule.Name = "dgvSchedule"
        Me.dgvSchedule.RowHeadersWidth = 27
        Me.dgvSchedule.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.dgvSchedule.RowTemplate.Height = 21
        Me.dgvSchedule.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvSchedule.Size = New System.Drawing.Size(599, 171)
        Me.dgvSchedule.TabIndex = 44
        Me.dgvSchedule.TabStop = False
        '
        'gpbScheduleMethod
        '
        Me.gpbScheduleMethod.Controls.Add(Me.Label4)
        Me.gpbScheduleMethod.Controls.Add(Me.rbtSerial)
        Me.gpbScheduleMethod.Controls.Add(Me.rbtAnnuity)
        Me.gpbScheduleMethod.Location = New System.Drawing.Point(504, 95)
        Me.gpbScheduleMethod.Name = "gpbScheduleMethod"
        Me.gpbScheduleMethod.Size = New System.Drawing.Size(136, 62)
        Me.gpbScheduleMethod.TabIndex = 54
        Me.gpbScheduleMethod.TabStop = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(10, 2)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(91, 13)
        Me.Label4.TabIndex = 53
        Me.Label4.Text = "Schedule Method"
        '
        'rbtSerial
        '
        Me.rbtSerial.AutoSize = True
        Me.rbtSerial.Location = New System.Drawing.Point(14, 37)
        Me.rbtSerial.Name = "rbtSerial"
        Me.rbtSerial.Size = New System.Drawing.Size(51, 17)
        Me.rbtSerial.TabIndex = 56
        Me.rbtSerial.Text = "Serial"
        Me.rbtSerial.UseVisualStyleBackColor = True
        '
        'rbtAnnuity
        '
        Me.rbtAnnuity.AutoSize = True
        Me.rbtAnnuity.Checked = True
        Me.rbtAnnuity.Location = New System.Drawing.Point(14, 18)
        Me.rbtAnnuity.Name = "rbtAnnuity"
        Me.rbtAnnuity.Size = New System.Drawing.Size(60, 17)
        Me.rbtAnnuity.TabIndex = 55
        Me.rbtAnnuity.TabStop = True
        Me.rbtAnnuity.Text = "Annuity"
        Me.rbtAnnuity.UseVisualStyleBackColor = True
        '
        'gpbPaymentMode
        '
        Me.gpbPaymentMode.Controls.Add(Me.Label6)
        Me.gpbPaymentMode.Controls.Add(Me.rbtEndOfMonth)
        Me.gpbPaymentMode.Controls.Add(Me.rbtBeginningOfMonth)
        Me.gpbPaymentMode.Location = New System.Drawing.Point(504, 164)
        Me.gpbPaymentMode.Name = "gpbPaymentMode"
        Me.gpbPaymentMode.Size = New System.Drawing.Size(136, 63)
        Me.gpbPaymentMode.TabIndex = 57
        Me.gpbPaymentMode.TabStop = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(11, 1)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(78, 13)
        Me.Label6.TabIndex = 57
        Me.Label6.Text = "Payment Mode"
        '
        'rbtEndOfMonth
        '
        Me.rbtEndOfMonth.AutoSize = True
        Me.rbtEndOfMonth.Checked = True
        Me.rbtEndOfMonth.Location = New System.Drawing.Point(14, 20)
        Me.rbtEndOfMonth.Name = "rbtEndOfMonth"
        Me.rbtEndOfMonth.Size = New System.Drawing.Size(89, 17)
        Me.rbtEndOfMonth.TabIndex = 59
        Me.rbtEndOfMonth.TabStop = True
        Me.rbtEndOfMonth.Text = "End of Month"
        Me.rbtEndOfMonth.UseVisualStyleBackColor = True
        '
        'rbtBeginningOfMonth
        '
        Me.rbtBeginningOfMonth.AutoSize = True
        Me.rbtBeginningOfMonth.Location = New System.Drawing.Point(14, 37)
        Me.rbtBeginningOfMonth.Name = "rbtBeginningOfMonth"
        Me.rbtBeginningOfMonth.Size = New System.Drawing.Size(116, 17)
        Me.rbtBeginningOfMonth.TabIndex = 60
        Me.rbtBeginningOfMonth.Text = "Beginning of month"
        Me.rbtBeginningOfMonth.UseVisualStyleBackColor = True
        '
        'gpbCalculationOption
        '
        Me.gpbCalculationOption.Controls.Add(Me.rbtInterestRate)
        Me.gpbCalculationOption.Controls.Add(Me.rbtLoanTerm)
        Me.gpbCalculationOption.Controls.Add(Me.rbtInstallment)
        Me.gpbCalculationOption.Controls.Add(Me.Label5)
        Me.gpbCalculationOption.Location = New System.Drawing.Point(504, 10)
        Me.gpbCalculationOption.Name = "gpbCalculationOption"
        Me.gpbCalculationOption.Size = New System.Drawing.Size(136, 77)
        Me.gpbCalculationOption.TabIndex = 49
        Me.gpbCalculationOption.TabStop = False
        '
        'rbtInterestRate
        '
        Me.rbtInterestRate.AutoSize = True
        Me.rbtInterestRate.Location = New System.Drawing.Point(14, 53)
        Me.rbtInterestRate.Name = "rbtInterestRate"
        Me.rbtInterestRate.Size = New System.Drawing.Size(86, 17)
        Me.rbtInterestRate.TabIndex = 52
        Me.rbtInterestRate.TabStop = True
        Me.rbtInterestRate.Text = "Interest Rate"
        Me.rbtInterestRate.UseVisualStyleBackColor = True
        '
        'rbtLoanTerm
        '
        Me.rbtLoanTerm.AutoSize = True
        Me.rbtLoanTerm.Location = New System.Drawing.Point(14, 34)
        Me.rbtLoanTerm.Name = "rbtLoanTerm"
        Me.rbtLoanTerm.Size = New System.Drawing.Size(76, 17)
        Me.rbtLoanTerm.TabIndex = 51
        Me.rbtLoanTerm.TabStop = True
        Me.rbtLoanTerm.Text = "Loan Term"
        Me.rbtLoanTerm.UseVisualStyleBackColor = True
        '
        'rbtInstallment
        '
        Me.rbtInstallment.AutoSize = True
        Me.rbtInstallment.Checked = True
        Me.rbtInstallment.Location = New System.Drawing.Point(14, 16)
        Me.rbtInstallment.Name = "rbtInstallment"
        Me.rbtInstallment.Size = New System.Drawing.Size(75, 17)
        Me.rbtInstallment.TabIndex = 50
        Me.rbtInstallment.TabStop = True
        Me.rbtInstallment.Text = "Installment"
        Me.rbtInstallment.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(11, 1)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(93, 13)
        Me.Label5.TabIndex = 48
        Me.Label5.Text = "Calculation Option"
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(558, 481)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(80, 26)
        Me.cmdClose.TabIndex = 47
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(385, 481)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(80, 26)
        Me.btnSave.TabIndex = 45
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'cmdPrint
        '
        Me.cmdPrint.Location = New System.Drawing.Point(472, 481)
        Me.cmdPrint.Name = "cmdPrint"
        Me.cmdPrint.Size = New System.Drawing.Size(80, 26)
        Me.cmdPrint.TabIndex = 46
        Me.cmdPrint.Text = "Print"
        Me.cmdPrint.UseVisualStyleBackColor = True
        '
        'btnSchedule
        '
        Me.btnSchedule.Location = New System.Drawing.Point(505, 234)
        Me.btnSchedule.Name = "btnSchedule"
        Me.btnSchedule.Size = New System.Drawing.Size(135, 24)
        Me.btnSchedule.TabIndex = 42
        Me.btnSchedule.Text = "Create Schedule"
        Me.btnSchedule.UseVisualStyleBackColor = True
        '
        'rbtPlainSchedule
        '
        Me.rbtPlainSchedule.AutoSize = True
        Me.rbtPlainSchedule.Location = New System.Drawing.Point(160, 236)
        Me.rbtPlainSchedule.Name = "rbtPlainSchedule"
        Me.rbtPlainSchedule.Size = New System.Drawing.Size(96, 17)
        Me.rbtPlainSchedule.TabIndex = 39
        Me.rbtPlainSchedule.Text = "Plain Schedule"
        Me.rbtPlainSchedule.UseVisualStyleBackColor = True
        '
        'rbtZeroInterest
        '
        Me.rbtZeroInterest.AutoSize = True
        Me.rbtZeroInterest.Location = New System.Drawing.Point(258, 236)
        Me.rbtZeroInterest.Name = "rbtZeroInterest"
        Me.rbtZeroInterest.Size = New System.Drawing.Size(85, 17)
        Me.rbtZeroInterest.TabIndex = 40
        Me.rbtZeroInterest.Text = "Zero Interest"
        Me.rbtZeroInterest.UseVisualStyleBackColor = True
        '
        'rbtTermEndDownpay
        '
        Me.rbtTermEndDownpay.AutoSize = True
        Me.rbtTermEndDownpay.Location = New System.Drawing.Point(345, 236)
        Me.rbtTermEndDownpay.Name = "rbtTermEndDownpay"
        Me.rbtTermEndDownpay.Size = New System.Drawing.Size(146, 17)
        Me.rbtTermEndDownpay.TabIndex = 41
        Me.rbtTermEndDownpay.Text = "Term End Down Payment"
        Me.rbtTermEndDownpay.UseVisualStyleBackColor = True
        '
        'rbtFullSchedule
        '
        Me.rbtFullSchedule.AutoSize = True
        Me.rbtFullSchedule.Checked = True
        Me.rbtFullSchedule.Location = New System.Drawing.Point(10, 18)
        Me.rbtFullSchedule.Name = "rbtFullSchedule"
        Me.rbtFullSchedule.Size = New System.Drawing.Size(89, 17)
        Me.rbtFullSchedule.TabIndex = 58
        Me.rbtFullSchedule.TabStop = True
        Me.rbtFullSchedule.Text = "Full Schedule"
        Me.rbtFullSchedule.UseVisualStyleBackColor = True
        '
        'rbtSelectedSchedule
        '
        Me.rbtSelectedSchedule.AutoSize = True
        Me.rbtSelectedSchedule.Location = New System.Drawing.Point(10, 44)
        Me.rbtSelectedSchedule.Name = "rbtSelectedSchedule"
        Me.rbtSelectedSchedule.Size = New System.Drawing.Size(115, 17)
        Me.rbtSelectedSchedule.TabIndex = 59
        Me.rbtSelectedSchedule.Text = "Selected Schedule"
        Me.rbtSelectedSchedule.UseVisualStyleBackColor = True
        '
        'txtFrom
        '
        Me.txtFrom.Enabled = False
        Me.txtFrom.Location = New System.Drawing.Point(178, 43)
        Me.txtFrom.Name = "txtFrom"
        Me.txtFrom.Size = New System.Drawing.Size(29, 20)
        Me.txtFrom.TabIndex = 60
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(213, 46)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(20, 13)
        Me.Label3.TabIndex = 61
        Me.Label3.Text = "To"
        '
        'txtTo
        '
        Me.txtTo.Enabled = False
        Me.txtTo.Location = New System.Drawing.Point(238, 43)
        Me.txtTo.Name = "txtTo"
        Me.txtTo.Size = New System.Drawing.Size(29, 20)
        Me.txtTo.TabIndex = 62
        '
        'grpPrintOption
        '
        Me.grpPrintOption.Controls.Add(Me.lblFrom)
        Me.grpPrintOption.Controls.Add(Me.txtTo)
        Me.grpPrintOption.Controls.Add(Me.Label3)
        Me.grpPrintOption.Controls.Add(Me.txtFrom)
        Me.grpPrintOption.Controls.Add(Me.rbtSelectedSchedule)
        Me.grpPrintOption.Controls.Add(Me.rbtFullSchedule)
        Me.grpPrintOption.Location = New System.Drawing.Point(12, 7)
        Me.grpPrintOption.Name = "grpPrintOption"
        Me.grpPrintOption.Size = New System.Drawing.Size(273, 72)
        Me.grpPrintOption.TabIndex = 63
        Me.grpPrintOption.TabStop = False
        '
        'lblFrom
        '
        Me.lblFrom.AutoSize = True
        Me.lblFrom.Location = New System.Drawing.Point(142, 46)
        Me.lblFrom.Name = "lblFrom"
        Me.lblFrom.Size = New System.Drawing.Size(30, 13)
        Me.lblFrom.TabIndex = 63
        Me.lblFrom.Text = "From"
        '
        'pnlPrint
        '
        Me.pnlPrint.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlPrint.Controls.Add(Me.btnCancel)
        Me.pnlPrint.Controls.Add(Me.btnOk)
        Me.pnlPrint.Controls.Add(Me.grpPrintOption)
        Me.pnlPrint.Location = New System.Drawing.Point(253, 385)
        Me.pnlPrint.Name = "pnlPrint"
        Me.pnlPrint.Size = New System.Drawing.Size(298, 121)
        Me.pnlPrint.TabIndex = 45
        '
        'btnCancel
        '
        Me.btnCancel.Location = New System.Drawing.Point(205, 85)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(80, 26)
        Me.btnCancel.TabIndex = 64
        Me.btnCancel.Text = "Cancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'btnOk
        '
        Me.btnOk.Location = New System.Drawing.Point(119, 85)
        Me.btnOk.Name = "btnOk"
        Me.btnOk.Size = New System.Drawing.Size(80, 26)
        Me.btnOk.TabIndex = 64
        Me.btnOk.Text = "OK"
        Me.btnOk.UseVisualStyleBackColor = True
        '
        'frmSchedule
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(653, 519)
        Me.Controls.Add(Me.pnlPrint)
        Me.Controls.Add(Me.rbtTermEndDownpay)
        Me.Controls.Add(Me.rbtZeroInterest)
        Me.Controls.Add(Me.rbtPlainSchedule)
        Me.Controls.Add(Me.btnSchedule)
        Me.Controls.Add(Me.cmdPrint)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.gpbCalculationOption)
        Me.Controls.Add(Me.gpbPaymentMode)
        Me.Controls.Add(Me.gpbScheduleMethod)
        Me.Controls.Add(Me.tbcSchedule)
        Me.Controls.Add(Me.gpbLoanInfo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmSchedule"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Schedule"
        Me.gpbLoanInfo.ResumeLayout(False)
        Me.gpbLoanInfo.PerformLayout()
        Me.tbcSchedule.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        CType(Me.dgvSchedule, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gpbScheduleMethod.ResumeLayout(False)
        Me.gpbScheduleMethod.PerformLayout()
        Me.gpbPaymentMode.ResumeLayout(False)
        Me.gpbPaymentMode.PerformLayout()
        Me.gpbCalculationOption.ResumeLayout(False)
        Me.gpbCalculationOption.PerformLayout()
        Me.grpPrintOption.ResumeLayout(False)
        Me.grpPrintOption.PerformLayout()
        Me.pnlPrint.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents gpbLoanInfo As System.Windows.Forms.GroupBox
    Friend WithEvents lblInterestRate As System.Windows.Forms.Label
    Friend WithEvents lblLoanTerm As System.Windows.Forms.Label
    Friend WithEvents lblLoanAmount As System.Windows.Forms.Label
    Friend WithEvents txtLoanAmount As System.Windows.Forms.TextBox
    Friend WithEvents dtpStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtInstallmentSize As System.Windows.Forms.TextBox
    Friend WithEvents txtInterestRate As System.Windows.Forms.TextBox
    Friend WithEvents txtLoanTerm As System.Windows.Forms.TextBox
    Friend WithEvents lblStartDate As System.Windows.Forms.Label
    Friend WithEvents lblInstallmentSize As System.Windows.Forms.Label
    Friend WithEvents lblPercent As System.Windows.Forms.Label
    Friend WithEvents lblTermUnit As System.Windows.Forms.Label
    Friend WithEvents tbcSchedule As System.Windows.Forms.TabControl
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
    Friend WithEvents txtLoanNo As System.Windows.Forms.TextBox
    Friend WithEvents dgvSchedule As System.Windows.Forms.DataGridView
    Friend WithEvents lblInterestRest As System.Windows.Forms.Label
    Friend WithEvents txtInterestRest As System.Windows.Forms.TextBox
    Friend WithEvents lblLoanNo As System.Windows.Forms.Label
    Friend WithEvents gpbScheduleMethod As System.Windows.Forms.GroupBox
    Friend WithEvents rbtSerial As System.Windows.Forms.RadioButton
    Friend WithEvents rbtAnnuity As System.Windows.Forms.RadioButton
    Friend WithEvents gpbPaymentMode As System.Windows.Forms.GroupBox
    Friend WithEvents rbtEndOfMonth As System.Windows.Forms.RadioButton
    Friend WithEvents rbtBeginningOfMonth As System.Windows.Forms.RadioButton
    Friend WithEvents txtInGracePrd As System.Windows.Forms.TextBox
    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents txtPaymentInterval As System.Windows.Forms.TextBox
    Friend WithEvents lblGracePeriodRest As System.Windows.Forms.Label
    Friend WithEvents lblGraceUnit As System.Windows.Forms.Label
    Friend WithEvents lblGracePeriod As System.Windows.Forms.Label
    Friend WithEvents txtGraceRest As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents gpbCalculationOption As System.Windows.Forms.GroupBox
    Friend WithEvents rbtInstallment As System.Windows.Forms.RadioButton
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents rbtInterestRate As System.Windows.Forms.RadioButton
    Friend WithEvents rbtLoanTerm As System.Windows.Forms.RadioButton
    Friend WithEvents lblPaymentInterval As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents cmdPrint As System.Windows.Forms.Button
    Friend WithEvents btnSchedule As System.Windows.Forms.Button
    Friend WithEvents cmbProduct As System.Windows.Forms.ComboBox
    Friend WithEvents ckbTenthCeiling As System.Windows.Forms.CheckBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents rbtPlainSchedule As System.Windows.Forms.RadioButton
    Friend WithEvents rbtZeroInterest As System.Windows.Forms.RadioButton
    Friend WithEvents rbtTermEndDownpay As System.Windows.Forms.RadioButton
    Friend WithEvents rbtFullSchedule As System.Windows.Forms.RadioButton
    Friend WithEvents rbtSelectedSchedule As System.Windows.Forms.RadioButton
    Friend WithEvents txtFrom As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtTo As System.Windows.Forms.TextBox
    Friend WithEvents grpPrintOption As System.Windows.Forms.GroupBox
    Friend WithEvents pnlPrint As System.Windows.Forms.Panel
    Friend WithEvents btnOk As System.Windows.Forms.Button
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents lblFrom As System.Windows.Forms.Label
End Class
