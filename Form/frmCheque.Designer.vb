<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCheque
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
        Me.btnClose = New System.Windows.Forms.Button
        Me.tbcCheque = New System.Windows.Forms.TabControl
        Me.tbpCheque = New System.Windows.Forms.TabPage
        Me.dgvChequeList = New System.Windows.Forms.DataGridView
        Me.lblValueAccNumber = New System.Windows.Forms.Label
        Me.lblAccNumber = New System.Windows.Forms.Label
        Me.Label17 = New System.Windows.Forms.Label
        Me.lblLabel11 = New System.Windows.Forms.Label
        Me.Label16 = New System.Windows.Forms.Label
        Me.lblLabel10 = New System.Windows.Forms.Label
        Me.lblLabel9 = New System.Windows.Forms.Label
        Me.lblLabel8 = New System.Windows.Forms.Label
        Me.lblLabel7 = New System.Windows.Forms.Label
        Me.lblValueEntryDate = New System.Windows.Forms.Label
        Me.lblValueChequeStatus = New System.Windows.Forms.Label
        Me.lblEntryDate = New System.Windows.Forms.Label
        Me.lblChequeStatus = New System.Windows.Forms.Label
        Me.lblValueEntryBy = New System.Windows.Forms.Label
        Me.lblValueBranch = New System.Windows.Forms.Label
        Me.lblEntryBy = New System.Windows.Forms.Label
        Me.lblBranch = New System.Windows.Forms.Label
        Me.lblValueBank = New System.Windows.Forms.Label
        Me.lblBank = New System.Windows.Forms.Label
        Me.lblValueChequeNumber = New System.Windows.Forms.Label
        Me.lblChequeNumber = New System.Windows.Forms.Label
        Me.tbpStatistics = New System.Windows.Forms.TabPage
        Me.btnPrint = New System.Windows.Forms.Button
        Me.dgvAcknowledge = New System.Windows.Forms.DataGridView
        Me.gpbChqInfo = New System.Windows.Forms.GroupBox
        Me.rbtNonInstall = New System.Windows.Forms.RadioButton
        Me.rbtMultiInstall = New System.Windows.Forms.RadioButton
        Me.rbtSingleInstall = New System.Windows.Forms.RadioButton
        Me.Label27 = New System.Windows.Forms.Label
        Me.Label11 = New System.Windows.Forms.Label
        Me.Label26 = New System.Windows.Forms.Label
        Me.Label25 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label23 = New System.Windows.Forms.Label
        Me.Label22 = New System.Windows.Forms.Label
        Me.btnSelectInstallment = New System.Windows.Forms.Button
        Me.Label20 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.lblChqDate = New System.Windows.Forms.Label
        Me.txtChqAmount = New System.Windows.Forms.TextBox
        Me.lblChqAmount = New System.Windows.Forms.Label
        Me.lblInstallNo = New System.Windows.Forms.Label
        Me.lblChqNumber = New System.Windows.Forms.Label
        Me.lblAccNo = New System.Windows.Forms.Label
        Me.lblBranchName = New System.Windows.Forms.Label
        Me.lblBankName = New System.Windows.Forms.Label
        Me.txtAccNo = New System.Windows.Forms.TextBox
        Me.txtChqNumber = New System.Windows.Forms.TextBox
        Me.dtpChqDate = New System.Windows.Forms.DateTimePicker
        Me.cmbBranchList = New System.Windows.Forms.ComboBox
        Me.cmbBankList = New System.Windows.Forms.ComboBox
        Me.Label21 = New System.Windows.Forms.Label
        Me.lblClientName = New System.Windows.Forms.Label
        Me.txtLoanNo = New System.Windows.Forms.TextBox
        Me.lblLoanNo = New System.Windows.Forms.Label
        Me.btnNewRow = New System.Windows.Forms.Button
        Me.btnEdit = New System.Windows.Forms.Button
        Me.btnAdd = New System.Windows.Forms.Button
        Me.btnDelete = New System.Windows.Forms.Button
        Me.panelSchedule = New System.Windows.Forms.Panel
        Me.rbtPreInstallment = New System.Windows.Forms.RadioButton
        Me.rbtInstallment = New System.Windows.Forms.RadioButton
        Me.txtCheckNext = New System.Windows.Forms.TextBox
        Me.ckbCheckNext = New System.Windows.Forms.CheckBox
        Me.ckbSelectAll = New System.Windows.Forms.CheckBox
        Me.lblCount = New System.Windows.Forms.Label
        Me.lblSelectedItem = New System.Windows.Forms.Label
        Me.btnOk = New System.Windows.Forms.Button
        Me.btnCancel = New System.Windows.Forms.Button
        Me.dgvSchedule = New System.Windows.Forms.DataGridView
        Me.Check = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.btnPrintCheque = New System.Windows.Forms.Button
        Me.tbcCheque.SuspendLayout()
        Me.tbpCheque.SuspendLayout()
        CType(Me.dgvChequeList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tbpStatistics.SuspendLayout()
        CType(Me.dgvAcknowledge, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gpbChqInfo.SuspendLayout()
        Me.panelSchedule.SuspendLayout()
        CType(Me.dgvSchedule, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(482, 458)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(80, 26)
        Me.btnClose.TabIndex = 34
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'tbcCheque
        '
        Me.tbcCheque.Controls.Add(Me.tbpCheque)
        Me.tbcCheque.Controls.Add(Me.tbpStatistics)
        Me.tbcCheque.Location = New System.Drawing.Point(12, 222)
        Me.tbcCheque.Name = "tbcCheque"
        Me.tbcCheque.SelectedIndex = 0
        Me.tbcCheque.Size = New System.Drawing.Size(568, 230)
        Me.tbcCheque.TabIndex = 30
        '
        'tbpCheque
        '
        Me.tbpCheque.Controls.Add(Me.dgvChequeList)
        Me.tbpCheque.Controls.Add(Me.lblValueAccNumber)
        Me.tbpCheque.Controls.Add(Me.lblAccNumber)
        Me.tbpCheque.Controls.Add(Me.Label17)
        Me.tbpCheque.Controls.Add(Me.lblLabel11)
        Me.tbpCheque.Controls.Add(Me.Label16)
        Me.tbpCheque.Controls.Add(Me.lblLabel10)
        Me.tbpCheque.Controls.Add(Me.lblLabel9)
        Me.tbpCheque.Controls.Add(Me.lblLabel8)
        Me.tbpCheque.Controls.Add(Me.lblLabel7)
        Me.tbpCheque.Controls.Add(Me.lblValueEntryDate)
        Me.tbpCheque.Controls.Add(Me.lblValueChequeStatus)
        Me.tbpCheque.Controls.Add(Me.lblEntryDate)
        Me.tbpCheque.Controls.Add(Me.lblChequeStatus)
        Me.tbpCheque.Controls.Add(Me.lblValueEntryBy)
        Me.tbpCheque.Controls.Add(Me.lblValueBranch)
        Me.tbpCheque.Controls.Add(Me.lblEntryBy)
        Me.tbpCheque.Controls.Add(Me.lblBranch)
        Me.tbpCheque.Controls.Add(Me.lblValueBank)
        Me.tbpCheque.Controls.Add(Me.lblBank)
        Me.tbpCheque.Controls.Add(Me.lblValueChequeNumber)
        Me.tbpCheque.Controls.Add(Me.lblChequeNumber)
        Me.tbpCheque.Location = New System.Drawing.Point(4, 22)
        Me.tbpCheque.Name = "tbpCheque"
        Me.tbpCheque.Padding = New System.Windows.Forms.Padding(3)
        Me.tbpCheque.Size = New System.Drawing.Size(560, 204)
        Me.tbpCheque.TabIndex = 0
        Me.tbpCheque.Text = "Bank Cheque"
        Me.tbpCheque.UseVisualStyleBackColor = True
        '
        'dgvChequeList
        '
        Me.dgvChequeList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvChequeList.Location = New System.Drawing.Point(10, 11)
        Me.dgvChequeList.MultiSelect = False
        Me.dgvChequeList.Name = "dgvChequeList"
        Me.dgvChequeList.RowHeadersWidth = 28
        Me.dgvChequeList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvChequeList.Size = New System.Drawing.Size(298, 182)
        Me.dgvChequeList.TabIndex = 53
        '
        'lblValueAccNumber
        '
        Me.lblValueAccNumber.AutoSize = True
        Me.lblValueAccNumber.Location = New System.Drawing.Point(414, 110)
        Me.lblValueAccNumber.Name = "lblValueAccNumber"
        Me.lblValueAccNumber.Size = New System.Drawing.Size(66, 13)
        Me.lblValueAccNumber.TabIndex = 52
        Me.lblValueAccNumber.Text = "A/C Number"
        '
        'lblAccNumber
        '
        Me.lblAccNumber.AutoSize = True
        Me.lblAccNumber.Location = New System.Drawing.Point(319, 110)
        Me.lblAccNumber.Name = "lblAccNumber"
        Me.lblAccNumber.Size = New System.Drawing.Size(66, 13)
        Me.lblAccNumber.TabIndex = 52
        Me.lblAccNumber.Text = "A/C Number"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(399, 170)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(10, 13)
        Me.Label17.TabIndex = 46
        Me.Label17.Text = ":"
        '
        'lblLabel11
        '
        Me.lblLabel11.AutoSize = True
        Me.lblLabel11.Location = New System.Drawing.Point(399, 130)
        Me.lblLabel11.Name = "lblLabel11"
        Me.lblLabel11.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel11.TabIndex = 46
        Me.lblLabel11.Text = ":"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(398, 150)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(10, 13)
        Me.Label16.TabIndex = 47
        Me.Label16.Text = ":"
        '
        'lblLabel10
        '
        Me.lblLabel10.AutoSize = True
        Me.lblLabel10.Location = New System.Drawing.Point(398, 110)
        Me.lblLabel10.Name = "lblLabel10"
        Me.lblLabel10.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel10.TabIndex = 47
        Me.lblLabel10.Text = ":"
        '
        'lblLabel9
        '
        Me.lblLabel9.AutoSize = True
        Me.lblLabel9.Location = New System.Drawing.Point(398, 90)
        Me.lblLabel9.Name = "lblLabel9"
        Me.lblLabel9.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel9.TabIndex = 44
        Me.lblLabel9.Text = ":"
        '
        'lblLabel8
        '
        Me.lblLabel8.AutoSize = True
        Me.lblLabel8.Location = New System.Drawing.Point(398, 70)
        Me.lblLabel8.Name = "lblLabel8"
        Me.lblLabel8.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel8.TabIndex = 45
        Me.lblLabel8.Text = ":"
        '
        'lblLabel7
        '
        Me.lblLabel7.AutoSize = True
        Me.lblLabel7.Location = New System.Drawing.Point(399, 50)
        Me.lblLabel7.Name = "lblLabel7"
        Me.lblLabel7.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel7.TabIndex = 50
        Me.lblLabel7.Text = ":"
        '
        'lblValueEntryDate
        '
        Me.lblValueEntryDate.AutoSize = True
        Me.lblValueEntryDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblValueEntryDate.Location = New System.Drawing.Point(415, 170)
        Me.lblValueEntryDate.Name = "lblValueEntryDate"
        Me.lblValueEntryDate.Size = New System.Drawing.Size(57, 13)
        Me.lblValueEntryDate.TabIndex = 42
        Me.lblValueEntryDate.Text = "Entry Date"
        '
        'lblValueChequeStatus
        '
        Me.lblValueChequeStatus.AutoSize = True
        Me.lblValueChequeStatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblValueChequeStatus.Location = New System.Drawing.Point(415, 130)
        Me.lblValueChequeStatus.Name = "lblValueChequeStatus"
        Me.lblValueChequeStatus.Size = New System.Drawing.Size(90, 13)
        Me.lblValueChequeStatus.TabIndex = 42
        Me.lblValueChequeStatus.Text = "Cheque Status"
        '
        'lblEntryDate
        '
        Me.lblEntryDate.AutoSize = True
        Me.lblEntryDate.Location = New System.Drawing.Point(319, 170)
        Me.lblEntryDate.Name = "lblEntryDate"
        Me.lblEntryDate.Size = New System.Drawing.Size(57, 13)
        Me.lblEntryDate.TabIndex = 43
        Me.lblEntryDate.Text = "Entry Date"
        '
        'lblChequeStatus
        '
        Me.lblChequeStatus.AutoSize = True
        Me.lblChequeStatus.Location = New System.Drawing.Point(319, 130)
        Me.lblChequeStatus.Name = "lblChequeStatus"
        Me.lblChequeStatus.Size = New System.Drawing.Size(77, 13)
        Me.lblChequeStatus.TabIndex = 43
        Me.lblChequeStatus.Text = "Cheque Status"
        '
        'lblValueEntryBy
        '
        Me.lblValueEntryBy.Location = New System.Drawing.Point(415, 150)
        Me.lblValueEntryBy.Name = "lblValueEntryBy"
        Me.lblValueEntryBy.Size = New System.Drawing.Size(145, 13)
        Me.lblValueEntryBy.TabIndex = 40
        Me.lblValueEntryBy.Text = "Entry By"
        '
        'lblValueBranch
        '
        Me.lblValueBranch.Location = New System.Drawing.Point(415, 90)
        Me.lblValueBranch.Name = "lblValueBranch"
        Me.lblValueBranch.Size = New System.Drawing.Size(145, 13)
        Me.lblValueBranch.TabIndex = 40
        Me.lblValueBranch.Text = "Branch"
        '
        'lblEntryBy
        '
        Me.lblEntryBy.AutoSize = True
        Me.lblEntryBy.Location = New System.Drawing.Point(319, 150)
        Me.lblEntryBy.Name = "lblEntryBy"
        Me.lblEntryBy.Size = New System.Drawing.Size(46, 13)
        Me.lblEntryBy.TabIndex = 41
        Me.lblEntryBy.Text = "Entry By"
        '
        'lblBranch
        '
        Me.lblBranch.AutoSize = True
        Me.lblBranch.Location = New System.Drawing.Point(319, 90)
        Me.lblBranch.Name = "lblBranch"
        Me.lblBranch.Size = New System.Drawing.Size(41, 13)
        Me.lblBranch.TabIndex = 41
        Me.lblBranch.Text = "Branch"
        '
        'lblValueBank
        '
        Me.lblValueBank.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblValueBank.Location = New System.Drawing.Point(415, 70)
        Me.lblValueBank.Name = "lblValueBank"
        Me.lblValueBank.Size = New System.Drawing.Size(145, 13)
        Me.lblValueBank.TabIndex = 38
        Me.lblValueBank.Text = "Bank"
        '
        'lblBank
        '
        Me.lblBank.AutoSize = True
        Me.lblBank.Location = New System.Drawing.Point(319, 70)
        Me.lblBank.Name = "lblBank"
        Me.lblBank.Size = New System.Drawing.Size(32, 13)
        Me.lblBank.TabIndex = 39
        Me.lblBank.Text = "Bank"
        '
        'lblValueChequeNumber
        '
        Me.lblValueChequeNumber.Location = New System.Drawing.Point(415, 50)
        Me.lblValueChequeNumber.Name = "lblValueChequeNumber"
        Me.lblValueChequeNumber.Size = New System.Drawing.Size(145, 13)
        Me.lblValueChequeNumber.TabIndex = 36
        Me.lblValueChequeNumber.Text = "Cheque Number"
        '
        'lblChequeNumber
        '
        Me.lblChequeNumber.AutoSize = True
        Me.lblChequeNumber.Location = New System.Drawing.Point(319, 50)
        Me.lblChequeNumber.Name = "lblChequeNumber"
        Me.lblChequeNumber.Size = New System.Drawing.Size(84, 13)
        Me.lblChequeNumber.TabIndex = 37
        Me.lblChequeNumber.Text = "Cheque Number"
        '
        'tbpStatistics
        '
        Me.tbpStatistics.Controls.Add(Me.btnPrintCheque)
        Me.tbpStatistics.Controls.Add(Me.btnPrint)
        Me.tbpStatistics.Controls.Add(Me.dgvAcknowledge)
        Me.tbpStatistics.Location = New System.Drawing.Point(4, 22)
        Me.tbpStatistics.Name = "tbpStatistics"
        Me.tbpStatistics.Padding = New System.Windows.Forms.Padding(3)
        Me.tbpStatistics.Size = New System.Drawing.Size(560, 204)
        Me.tbpStatistics.TabIndex = 1
        Me.tbpStatistics.Text = "Acknowledgement"
        Me.tbpStatistics.UseVisualStyleBackColor = True
        '
        'btnPrint
        '
        Me.btnPrint.Location = New System.Drawing.Point(413, 19)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(133, 26)
        Me.btnPrint.TabIndex = 1
        Me.btnPrint.Text = "Print Acknowledgement"
        Me.btnPrint.UseVisualStyleBackColor = True
        '
        'dgvAcknowledge
        '
        Me.dgvAcknowledge.AllowUserToAddRows = False
        Me.dgvAcknowledge.AllowUserToDeleteRows = False
        Me.dgvAcknowledge.AllowUserToResizeColumns = False
        Me.dgvAcknowledge.AllowUserToResizeRows = False
        Me.dgvAcknowledge.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvAcknowledge.Location = New System.Drawing.Point(11, 10)
        Me.dgvAcknowledge.Name = "dgvAcknowledge"
        Me.dgvAcknowledge.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvAcknowledge.Size = New System.Drawing.Size(385, 177)
        Me.dgvAcknowledge.TabIndex = 0
        '
        'gpbChqInfo
        '
        Me.gpbChqInfo.Controls.Add(Me.rbtNonInstall)
        Me.gpbChqInfo.Controls.Add(Me.rbtMultiInstall)
        Me.gpbChqInfo.Controls.Add(Me.rbtSingleInstall)
        Me.gpbChqInfo.Controls.Add(Me.Label27)
        Me.gpbChqInfo.Controls.Add(Me.Label11)
        Me.gpbChqInfo.Controls.Add(Me.Label26)
        Me.gpbChqInfo.Controls.Add(Me.Label25)
        Me.gpbChqInfo.Controls.Add(Me.Label2)
        Me.gpbChqInfo.Controls.Add(Me.Label23)
        Me.gpbChqInfo.Controls.Add(Me.Label22)
        Me.gpbChqInfo.Controls.Add(Me.btnSelectInstallment)
        Me.gpbChqInfo.Controls.Add(Me.Label20)
        Me.gpbChqInfo.Controls.Add(Me.Label1)
        Me.gpbChqInfo.Controls.Add(Me.lblChqDate)
        Me.gpbChqInfo.Controls.Add(Me.txtChqAmount)
        Me.gpbChqInfo.Controls.Add(Me.lblChqAmount)
        Me.gpbChqInfo.Controls.Add(Me.lblInstallNo)
        Me.gpbChqInfo.Controls.Add(Me.lblChqNumber)
        Me.gpbChqInfo.Controls.Add(Me.lblAccNo)
        Me.gpbChqInfo.Controls.Add(Me.lblBranchName)
        Me.gpbChqInfo.Controls.Add(Me.lblBankName)
        Me.gpbChqInfo.Controls.Add(Me.txtAccNo)
        Me.gpbChqInfo.Controls.Add(Me.txtChqNumber)
        Me.gpbChqInfo.Controls.Add(Me.dtpChqDate)
        Me.gpbChqInfo.Controls.Add(Me.cmbBranchList)
        Me.gpbChqInfo.Controls.Add(Me.cmbBankList)
        Me.gpbChqInfo.Location = New System.Drawing.Point(12, 37)
        Me.gpbChqInfo.Name = "gpbChqInfo"
        Me.gpbChqInfo.Size = New System.Drawing.Size(566, 166)
        Me.gpbChqInfo.TabIndex = 0
        Me.gpbChqInfo.TabStop = False
        '
        'rbtNonInstall
        '
        Me.rbtNonInstall.AutoSize = True
        Me.rbtNonInstall.Location = New System.Drawing.Point(337, 19)
        Me.rbtNonInstall.Name = "rbtNonInstall"
        Me.rbtNonInstall.Size = New System.Drawing.Size(98, 17)
        Me.rbtNonInstall.TabIndex = 31
        Me.rbtNonInstall.Text = "Non-Installment"
        Me.rbtNonInstall.UseVisualStyleBackColor = True
        '
        'rbtMultiInstall
        '
        Me.rbtMultiInstall.AutoSize = True
        Me.rbtMultiInstall.Location = New System.Drawing.Point(217, 19)
        Me.rbtMultiInstall.Name = "rbtMultiInstall"
        Me.rbtMultiInstall.Size = New System.Drawing.Size(114, 17)
        Me.rbtMultiInstall.TabIndex = 30
        Me.rbtMultiInstall.Text = "Multiple Installment"
        Me.rbtMultiInstall.UseVisualStyleBackColor = True
        '
        'rbtSingleInstall
        '
        Me.rbtSingleInstall.AutoSize = True
        Me.rbtSingleInstall.Checked = True
        Me.rbtSingleInstall.Location = New System.Drawing.Point(109, 19)
        Me.rbtSingleInstall.Name = "rbtSingleInstall"
        Me.rbtSingleInstall.Size = New System.Drawing.Size(107, 17)
        Me.rbtSingleInstall.TabIndex = 29
        Me.rbtSingleInstall.TabStop = True
        Me.rbtSingleInstall.Text = "Single Installment"
        Me.rbtSingleInstall.UseVisualStyleBackColor = True
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.Location = New System.Drawing.Point(94, 46)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(10, 13)
        Me.Label27.TabIndex = 25
        Me.Label27.Text = ":"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(346, 105)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(10, 13)
        Me.Label11.TabIndex = 22
        Me.Label11.Text = ":"
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Location = New System.Drawing.Point(346, 80)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(10, 13)
        Me.Label26.TabIndex = 22
        Me.Label26.Text = ":"
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Location = New System.Drawing.Point(346, 53)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(10, 13)
        Me.Label25.TabIndex = 19
        Me.Label25.Text = ":"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(94, 23)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(10, 13)
        Me.Label2.TabIndex = 16
        Me.Label2.Text = ":"
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Location = New System.Drawing.Point(94, 130)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(10, 13)
        Me.Label23.TabIndex = 12
        Me.Label23.Text = ":"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Location = New System.Drawing.Point(94, 102)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(10, 13)
        Me.Label22.TabIndex = 9
        Me.Label22.Text = ":"
        '
        'btnSelectInstallment
        '
        Me.btnSelectInstallment.Location = New System.Drawing.Point(110, 125)
        Me.btnSelectInstallment.Name = "btnSelectInstallment"
        Me.btnSelectInstallment.Size = New System.Drawing.Size(136, 22)
        Me.btnSelectInstallment.TabIndex = 14
        Me.btnSelectInstallment.Text = "Select Installment(s)"
        Me.btnSelectInstallment.UseVisualStyleBackColor = True
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(94, 75)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(10, 13)
        Me.Label20.TabIndex = 6
        Me.Label20.Text = ":"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 23)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(82, 13)
        Me.Label1.TabIndex = 15
        Me.Label1.Text = "Cheque Against"
        '
        'lblChqDate
        '
        Me.lblChqDate.AutoSize = True
        Me.lblChqDate.Location = New System.Drawing.Point(12, 46)
        Me.lblChqDate.Name = "lblChqDate"
        Me.lblChqDate.Size = New System.Drawing.Size(70, 13)
        Me.lblChqDate.TabIndex = 24
        Me.lblChqDate.Text = "Cheque Date"
        '
        'txtChqAmount
        '
        Me.txtChqAmount.Location = New System.Drawing.Point(110, 72)
        Me.txtChqAmount.Name = "txtChqAmount"
        Me.txtChqAmount.Size = New System.Drawing.Size(136, 20)
        Me.txtChqAmount.TabIndex = 7
        '
        'lblChqAmount
        '
        Me.lblChqAmount.AutoSize = True
        Me.lblChqAmount.Location = New System.Drawing.Point(11, 75)
        Me.lblChqAmount.Name = "lblChqAmount"
        Me.lblChqAmount.Size = New System.Drawing.Size(83, 13)
        Me.lblChqAmount.TabIndex = 5
        Me.lblChqAmount.Text = "Cheque Amount"
        '
        'lblInstallNo
        '
        Me.lblInstallNo.AutoSize = True
        Me.lblInstallNo.Location = New System.Drawing.Point(11, 130)
        Me.lblInstallNo.Name = "lblInstallNo"
        Me.lblInstallNo.Size = New System.Drawing.Size(77, 13)
        Me.lblInstallNo.TabIndex = 11
        Me.lblInstallNo.Text = "Installment No."
        '
        'lblChqNumber
        '
        Me.lblChqNumber.AutoSize = True
        Me.lblChqNumber.Location = New System.Drawing.Point(11, 102)
        Me.lblChqNumber.Name = "lblChqNumber"
        Me.lblChqNumber.Size = New System.Drawing.Size(64, 13)
        Me.lblChqNumber.TabIndex = 8
        Me.lblChqNumber.Text = "Cheque No."
        '
        'lblAccNo
        '
        Me.lblAccNo.AutoSize = True
        Me.lblAccNo.Location = New System.Drawing.Point(272, 105)
        Me.lblAccNo.Name = "lblAccNo"
        Me.lblAccNo.Size = New System.Drawing.Size(46, 13)
        Me.lblAccNo.TabIndex = 21
        Me.lblAccNo.Text = "A/C No."
        '
        'lblBranchName
        '
        Me.lblBranchName.AutoSize = True
        Me.lblBranchName.Location = New System.Drawing.Point(272, 80)
        Me.lblBranchName.Name = "lblBranchName"
        Me.lblBranchName.Size = New System.Drawing.Size(41, 13)
        Me.lblBranchName.TabIndex = 21
        Me.lblBranchName.Text = "Branch"
        '
        'lblBankName
        '
        Me.lblBankName.AutoSize = True
        Me.lblBankName.Location = New System.Drawing.Point(272, 53)
        Me.lblBankName.Name = "lblBankName"
        Me.lblBankName.Size = New System.Drawing.Size(63, 13)
        Me.lblBankName.TabIndex = 18
        Me.lblBankName.Text = "Bank Name"
        '
        'txtAccNo
        '
        Me.txtAccNo.Location = New System.Drawing.Point(362, 104)
        Me.txtAccNo.Name = "txtAccNo"
        Me.txtAccNo.Size = New System.Drawing.Size(188, 20)
        Me.txtAccNo.TabIndex = 10
        '
        'txtChqNumber
        '
        Me.txtChqNumber.Location = New System.Drawing.Point(110, 99)
        Me.txtChqNumber.Name = "txtChqNumber"
        Me.txtChqNumber.Size = New System.Drawing.Size(136, 20)
        Me.txtChqNumber.TabIndex = 10
        '
        'dtpChqDate
        '
        Me.dtpChqDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpChqDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpChqDate.Location = New System.Drawing.Point(110, 46)
        Me.dtpChqDate.Name = "dtpChqDate"
        Me.dtpChqDate.Size = New System.Drawing.Size(86, 20)
        Me.dtpChqDate.TabIndex = 26
        '
        'cmbBranchList
        '
        Me.cmbBranchList.FormattingEnabled = True
        Me.cmbBranchList.Location = New System.Drawing.Point(362, 77)
        Me.cmbBranchList.Name = "cmbBranchList"
        Me.cmbBranchList.Size = New System.Drawing.Size(188, 21)
        Me.cmbBranchList.TabIndex = 23
        '
        'cmbBankList
        '
        Me.cmbBankList.FormattingEnabled = True
        Me.cmbBankList.Location = New System.Drawing.Point(362, 50)
        Me.cmbBankList.Name = "cmbBankList"
        Me.cmbBankList.Size = New System.Drawing.Size(188, 21)
        Me.cmbBankList.TabIndex = 20
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Location = New System.Drawing.Point(106, 15)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(10, 13)
        Me.Label21.TabIndex = 2
        Me.Label21.Text = ":"
        '
        'lblClientName
        '
        Me.lblClientName.AutoSize = True
        Me.lblClientName.Location = New System.Drawing.Point(226, 15)
        Me.lblClientName.Name = "lblClientName"
        Me.lblClientName.Size = New System.Drawing.Size(64, 13)
        Me.lblClientName.TabIndex = 4
        Me.lblClientName.Text = "Client Name"
        '
        'txtLoanNo
        '
        Me.txtLoanNo.Location = New System.Drawing.Point(122, 12)
        Me.txtLoanNo.Name = "txtLoanNo"
        Me.txtLoanNo.Size = New System.Drawing.Size(86, 20)
        Me.txtLoanNo.TabIndex = 3
        '
        'lblLoanNo
        '
        Me.lblLoanNo.AutoSize = True
        Me.lblLoanNo.Location = New System.Drawing.Point(23, 15)
        Me.lblLoanNo.Name = "lblLoanNo"
        Me.lblLoanNo.Size = New System.Drawing.Size(51, 13)
        Me.lblLoanNo.TabIndex = 1
        Me.lblLoanNo.Text = "Loan No."
        '
        'btnNewRow
        '
        Me.btnNewRow.Location = New System.Drawing.Point(473, 210)
        Me.btnNewRow.Name = "btnNewRow"
        Me.btnNewRow.Size = New System.Drawing.Size(89, 24)
        Me.btnNewRow.TabIndex = 29
        Me.btnNewRow.Text = "Add Row"
        Me.btnNewRow.UseVisualStyleBackColor = True
        '
        'btnEdit
        '
        Me.btnEdit.Location = New System.Drawing.Point(387, 458)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(89, 26)
        Me.btnEdit.TabIndex = 33
        Me.btnEdit.Text = "Edit"
        Me.btnEdit.UseVisualStyleBackColor = True
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(296, 458)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(85, 26)
        Me.btnAdd.TabIndex = 32
        Me.btnAdd.Text = "Add"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(205, 458)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(85, 26)
        Me.btnDelete.TabIndex = 31
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'panelSchedule
        '
        Me.panelSchedule.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.panelSchedule.Controls.Add(Me.rbtPreInstallment)
        Me.panelSchedule.Controls.Add(Me.rbtInstallment)
        Me.panelSchedule.Controls.Add(Me.txtCheckNext)
        Me.panelSchedule.Controls.Add(Me.ckbCheckNext)
        Me.panelSchedule.Controls.Add(Me.ckbSelectAll)
        Me.panelSchedule.Controls.Add(Me.lblCount)
        Me.panelSchedule.Controls.Add(Me.lblSelectedItem)
        Me.panelSchedule.Controls.Add(Me.btnOk)
        Me.panelSchedule.Controls.Add(Me.btnCancel)
        Me.panelSchedule.Controls.Add(Me.dgvSchedule)
        Me.panelSchedule.Location = New System.Drawing.Point(608, 141)
        Me.panelSchedule.Name = "panelSchedule"
        Me.panelSchedule.Size = New System.Drawing.Size(356, 290)
        Me.panelSchedule.TabIndex = 35
        Me.panelSchedule.Visible = False
        '
        'rbtPreInstallment
        '
        Me.rbtPreInstallment.AutoSize = True
        Me.rbtPreInstallment.Location = New System.Drawing.Point(255, 5)
        Me.rbtPreInstallment.Name = "rbtPreInstallment"
        Me.rbtPreInstallment.Size = New System.Drawing.Size(94, 17)
        Me.rbtPreInstallment.TabIndex = 39
        Me.rbtPreInstallment.Text = "Pre-Installment"
        Me.rbtPreInstallment.UseVisualStyleBackColor = True
        '
        'rbtInstallment
        '
        Me.rbtInstallment.AutoSize = True
        Me.rbtInstallment.Checked = True
        Me.rbtInstallment.Location = New System.Drawing.Point(173, 5)
        Me.rbtInstallment.Name = "rbtInstallment"
        Me.rbtInstallment.Size = New System.Drawing.Size(75, 17)
        Me.rbtInstallment.TabIndex = 39
        Me.rbtInstallment.TabStop = True
        Me.rbtInstallment.Text = "Installment"
        Me.rbtInstallment.UseVisualStyleBackColor = True
        '
        'txtCheckNext
        '
        Me.txtCheckNext.Location = New System.Drawing.Point(269, 229)
        Me.txtCheckNext.Name = "txtCheckNext"
        Me.txtCheckNext.Size = New System.Drawing.Size(75, 20)
        Me.txtCheckNext.TabIndex = 38
        '
        'ckbCheckNext
        '
        Me.ckbCheckNext.AutoSize = True
        Me.ckbCheckNext.Location = New System.Drawing.Point(183, 231)
        Me.ckbCheckNext.Name = "ckbCheckNext"
        Me.ckbCheckNext.Size = New System.Drawing.Size(85, 17)
        Me.ckbCheckNext.TabIndex = 37
        Me.ckbCheckNext.Text = "Check Next "
        Me.ckbCheckNext.UseVisualStyleBackColor = True
        '
        'ckbSelectAll
        '
        Me.ckbSelectAll.AutoSize = True
        Me.ckbSelectAll.Location = New System.Drawing.Point(16, 31)
        Me.ckbSelectAll.Name = "ckbSelectAll"
        Me.ckbSelectAll.Size = New System.Drawing.Size(15, 14)
        Me.ckbSelectAll.TabIndex = 36
        Me.ckbSelectAll.UseVisualStyleBackColor = True
        '
        'lblCount
        '
        Me.lblCount.AutoSize = True
        Me.lblCount.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCount.Location = New System.Drawing.Point(104, 233)
        Me.lblCount.Name = "lblCount"
        Me.lblCount.Size = New System.Drawing.Size(14, 13)
        Me.lblCount.TabIndex = 3
        Me.lblCount.Text = "0"
        '
        'lblSelectedItem
        '
        Me.lblSelectedItem.AutoSize = True
        Me.lblSelectedItem.Location = New System.Drawing.Point(11, 232)
        Me.lblSelectedItem.Name = "lblSelectedItem"
        Me.lblSelectedItem.Size = New System.Drawing.Size(92, 13)
        Me.lblSelectedItem.TabIndex = 3
        Me.lblSelectedItem.Text = "Selected Item(s)  :"
        '
        'btnOk
        '
        Me.btnOk.Location = New System.Drawing.Point(183, 255)
        Me.btnOk.Name = "btnOk"
        Me.btnOk.Size = New System.Drawing.Size(80, 26)
        Me.btnOk.TabIndex = 2
        Me.btnOk.Text = "OK"
        Me.btnOk.UseVisualStyleBackColor = True
        '
        'btnCancel
        '
        Me.btnCancel.Location = New System.Drawing.Point(269, 255)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(80, 26)
        Me.btnCancel.TabIndex = 1
        Me.btnCancel.Text = "Cancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'dgvSchedule
        '
        Me.dgvSchedule.AllowUserToAddRows = False
        Me.dgvSchedule.AllowUserToDeleteRows = False
        Me.dgvSchedule.AllowUserToResizeColumns = False
        Me.dgvSchedule.AllowUserToResizeRows = False
        Me.dgvSchedule.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvSchedule.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Check})
        Me.dgvSchedule.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvSchedule.Location = New System.Drawing.Point(9, 27)
        Me.dgvSchedule.Name = "dgvSchedule"
        Me.dgvSchedule.RowHeadersVisible = False
        Me.dgvSchedule.RowHeadersWidth = 28
        Me.dgvSchedule.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.dgvSchedule.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvSchedule.Size = New System.Drawing.Size(335, 192)
        Me.dgvSchedule.TabIndex = 0
        '
        'Check
        '
        Me.Check.HeaderText = ""
        Me.Check.Name = "Check"
        Me.Check.Width = 25
        '
        'btnPrintCheque
        '
        Me.btnPrintCheque.Location = New System.Drawing.Point(413, 51)
        Me.btnPrintCheque.Name = "btnPrintCheque"
        Me.btnPrintCheque.Size = New System.Drawing.Size(133, 26)
        Me.btnPrintCheque.TabIndex = 2
        Me.btnPrintCheque.Text = "Print Cheque"
        Me.btnPrintCheque.UseVisualStyleBackColor = True
        '
        'frmCheque
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(590, 498)
        Me.Controls.Add(Me.panelSchedule)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.btnEdit)
        Me.Controls.Add(Me.btnNewRow)
        Me.Controls.Add(Me.gpbChqInfo)
        Me.Controls.Add(Me.tbcCheque)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.Label21)
        Me.Controls.Add(Me.txtLoanNo)
        Me.Controls.Add(Me.lblLoanNo)
        Me.Controls.Add(Me.lblClientName)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmCheque"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Cheque Receive"
        Me.tbcCheque.ResumeLayout(False)
        Me.tbpCheque.ResumeLayout(False)
        Me.tbpCheque.PerformLayout()
        CType(Me.dgvChequeList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tbpStatistics.ResumeLayout(False)
        CType(Me.dgvAcknowledge, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gpbChqInfo.ResumeLayout(False)
        Me.gpbChqInfo.PerformLayout()
        Me.panelSchedule.ResumeLayout(False)
        Me.panelSchedule.PerformLayout()
        CType(Me.dgvSchedule, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents tbcCheque As System.Windows.Forms.TabControl
    Friend WithEvents tbpCheque As System.Windows.Forms.TabPage
    Friend WithEvents tbpStatistics As System.Windows.Forms.TabPage
    Friend WithEvents gpbChqInfo As System.Windows.Forms.GroupBox
    Friend WithEvents lblChqDate As System.Windows.Forms.Label
    Friend WithEvents txtChqAmount As System.Windows.Forms.TextBox
    Friend WithEvents lblChqAmount As System.Windows.Forms.Label
    Friend WithEvents lblInstallNo As System.Windows.Forms.Label
    Friend WithEvents lblChqNumber As System.Windows.Forms.Label
    Friend WithEvents lblBranchName As System.Windows.Forms.Label
    Friend WithEvents lblBankName As System.Windows.Forms.Label
    Friend WithEvents txtChqNumber As System.Windows.Forms.TextBox
    Friend WithEvents dtpChqDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents cmbBranchList As System.Windows.Forms.ComboBox
    Friend WithEvents cmbBankList As System.Windows.Forms.ComboBox
    Friend WithEvents txtLoanNo As System.Windows.Forms.TextBox
    Friend WithEvents lblLoanNo As System.Windows.Forms.Label
    Friend WithEvents lblClientName As System.Windows.Forms.Label
    Friend WithEvents btnSelectInstallment As System.Windows.Forms.Button
    Friend WithEvents Label27 As System.Windows.Forms.Label
    Friend WithEvents Label26 As System.Windows.Forms.Label
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents btnNewRow As System.Windows.Forms.Button
    Friend WithEvents btnEdit As System.Windows.Forms.Button
    Friend WithEvents btnAdd As System.Windows.Forms.Button
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents lblAccNo As System.Windows.Forms.Label
    Friend WithEvents txtAccNo As System.Windows.Forms.TextBox
    Friend WithEvents dgvAcknowledge As System.Windows.Forms.DataGridView
    Friend WithEvents btnPrint As System.Windows.Forms.Button
    Friend WithEvents lblLabel10 As System.Windows.Forms.Label
    Friend WithEvents lblLabel9 As System.Windows.Forms.Label
    Friend WithEvents lblLabel8 As System.Windows.Forms.Label
    Friend WithEvents lblLabel7 As System.Windows.Forms.Label
    Friend WithEvents lblValueBranch As System.Windows.Forms.Label
    Friend WithEvents lblBranch As System.Windows.Forms.Label
    Friend WithEvents lblValueBank As System.Windows.Forms.Label
    Friend WithEvents lblBank As System.Windows.Forms.Label
    Friend WithEvents lblValueChequeNumber As System.Windows.Forms.Label
    Friend WithEvents lblChequeNumber As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents lblValueEntryDate As System.Windows.Forms.Label
    Friend WithEvents lblEntryDate As System.Windows.Forms.Label
    Friend WithEvents lblValueEntryBy As System.Windows.Forms.Label
    Friend WithEvents lblEntryBy As System.Windows.Forms.Label
    Friend WithEvents lblLabel11 As System.Windows.Forms.Label
    Friend WithEvents lblValueChequeStatus As System.Windows.Forms.Label
    Friend WithEvents lblChequeStatus As System.Windows.Forms.Label
    Friend WithEvents lblValueAccNumber As System.Windows.Forms.Label
    Friend WithEvents lblAccNumber As System.Windows.Forms.Label
    Friend WithEvents dgvChequeList As System.Windows.Forms.DataGridView
    Friend WithEvents rbtMultiInstall As System.Windows.Forms.RadioButton
    Friend WithEvents rbtSingleInstall As System.Windows.Forms.RadioButton
    Friend WithEvents rbtNonInstall As System.Windows.Forms.RadioButton
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents panelSchedule As System.Windows.Forms.Panel
    Friend WithEvents dgvSchedule As System.Windows.Forms.DataGridView
    Friend WithEvents lblCount As System.Windows.Forms.Label
    Friend WithEvents lblSelectedItem As System.Windows.Forms.Label
    Friend WithEvents btnOk As System.Windows.Forms.Button
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents Check As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents ckbSelectAll As System.Windows.Forms.CheckBox
    Friend WithEvents txtCheckNext As System.Windows.Forms.TextBox
    Friend WithEvents ckbCheckNext As System.Windows.Forms.CheckBox
    Friend WithEvents rbtPreInstallment As System.Windows.Forms.RadioButton
    Friend WithEvents rbtInstallment As System.Windows.Forms.RadioButton
    Friend WithEvents btnPrintCheque As System.Windows.Forms.Button
End Class
