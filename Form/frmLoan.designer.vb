<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLoan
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
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.dpSanctionDate = New System.Windows.Forms.DateTimePicker
        Me.lblSanctionDate = New System.Windows.Forms.Label
        Me.comProductType = New System.Windows.Forms.ComboBox
        Me.lblProductType = New System.Windows.Forms.Label
        Me.lblLoanPurpose = New System.Windows.Forms.Label
        Me.comPurpose = New System.Windows.Forms.ComboBox
        Me.lblClientID = New System.Windows.Forms.Label
        Me.txtClientID = New System.Windows.Forms.TextBox
        Me.cmdBrowse = New System.Windows.Forms.Button
        Me.lblClientType = New System.Windows.Forms.Label
        Me.comClientType = New System.Windows.Forms.ComboBox
        Me.lblInvestmentSector = New System.Windows.Forms.Label
        Me.comInvestSector = New System.Windows.Forms.ComboBox
        Me.lblApprovalAuthority = New System.Windows.Forms.Label
        Me.comAppAuthority = New System.Windows.Forms.ComboBox
        Me.lblMeetingNo = New System.Windows.Forms.Label
        Me.txtMeetingNo = New System.Windows.Forms.TextBox
        Me.lblCounselorName = New System.Windows.Forms.Label
        Me.comCounselor = New System.Windows.Forms.ComboBox
        Me.lblSourceType = New System.Windows.Forms.Label
        Me.lblSourceName = New System.Windows.Forms.Label
        Me.comSourceType = New System.Windows.Forms.ComboBox
        Me.comSourceName = New System.Windows.Forms.ComboBox
        Me.lblLoanTerm = New System.Windows.Forms.Label
        Me.txtTerm = New System.Windows.Forms.TextBox
        Me.lblTermUnit = New System.Windows.Forms.Label
        Me.lblInterestRate = New System.Windows.Forms.Label
        Me.txtRate = New System.Windows.Forms.TextBox
        Me.lblSanctionAmount = New System.Windows.Forms.Label
        Me.txtAmount = New System.Windows.Forms.TextBox
        Me.lblPercent = New System.Windows.Forms.Label
        Me.gpbGeneralInfo = New System.Windows.Forms.GroupBox
        Me.txtLoanState = New System.Windows.Forms.TextBox
        Me.lblLoanState = New System.Windows.Forms.Label
        Me.Label20 = New System.Windows.Forms.Label
        Me.Label19 = New System.Windows.Forms.Label
        Me.Label18 = New System.Windows.Forms.Label
        Me.Label26 = New System.Windows.Forms.Label
        Me.Label16 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.lblClientName = New System.Windows.Forms.Label
        Me.lblACNumber = New System.Windows.Forms.Label
        Me.txtApplicationNo = New System.Windows.Forms.TextBox
        Me.lblApplicationNo = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtInterestRest = New System.Windows.Forms.TextBox
        Me.lblInterestRest = New System.Windows.Forms.Label
        Me.chkSysdicated = New System.Windows.Forms.CheckBox
        Me.comBranchName = New System.Windows.Forms.ComboBox
        Me.lblBranchName = New System.Windows.Forms.Label
        Me.txtLoanNumber = New System.Windows.Forms.TextBox
        Me.lblLoanNo = New System.Windows.Forms.Label
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.Label15 = New System.Windows.Forms.Label
        Me.Label14 = New System.Windows.Forms.Label
        Me.Label13 = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.Label11 = New System.Windows.Forms.Label
        Me.Label10 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.cmbProductGroup = New System.Windows.Forms.ComboBox
        Me.lblProductName = New System.Windows.Forms.Label
        Me.cmdAdd = New System.Windows.Forms.Button
        Me.cmdEdit = New System.Windows.Forms.Button
        Me.cmdClose = New System.Windows.Forms.Button
        Me.tbcAdditionalInfo = New System.Windows.Forms.TabControl
        Me.tbpCoBorrower = New System.Windows.Forms.TabPage
        Me.chkIsCBCompany = New System.Windows.Forms.CheckBox
        Me.lblCBId = New System.Windows.Forms.Label
        Me.txtCoBorrowerID = New System.Windows.Forms.TextBox
        Me.cmdBrowseCoAap = New System.Windows.Forms.Button
        Me.cmdAddCoborrower = New System.Windows.Forms.Button
        Me.cmdDeleteCoborrower = New System.Windows.Forms.Button
        Me.dgvCoapplicant = New System.Windows.Forms.DataGridView
        Me.tbpGuarantor = New System.Windows.Forms.TabPage
        Me.dgvGuarantor = New System.Windows.Forms.DataGridView
        Me.chkIsGuarantorCompany = New System.Windows.Forms.CheckBox
        Me.lblGuarantor = New System.Windows.Forms.Label
        Me.txtGuarantorId = New System.Windows.Forms.TextBox
        Me.cmdGuarantor = New System.Windows.Forms.Button
        Me.cmdAddGuarantor = New System.Windows.Forms.Button
        Me.cmdDeleteGuarantor = New System.Windows.Forms.Button
        Me.tbpSecurity = New System.Windows.Forms.TabPage
        Me.Label24 = New System.Windows.Forms.Label
        Me.Label23 = New System.Windows.Forms.Label
        Me.dgvSecurity = New System.Windows.Forms.DataGridView
        Me.cmdAddSecurity = New System.Windows.Forms.Button
        Me.cmdDeleteSecurity = New System.Windows.Forms.Button
        Me.lblSecurityDescription = New System.Windows.Forms.Label
        Me.lblSecurityValue = New System.Windows.Forms.Label
        Me.lblSecurityType = New System.Windows.Forms.Label
        Me.txtSecurityValue = New System.Windows.Forms.TextBox
        Me.comSecurityType = New System.Windows.Forms.ComboBox
        Me.txtSecurityDescription = New System.Windows.Forms.TextBox
        Me.tbpProject = New System.Windows.Forms.TabPage
        Me.Label22 = New System.Windows.Forms.Label
        Me.Label21 = New System.Windows.Forms.Label
        Me.txtProjectName = New System.Windows.Forms.TextBox
        Me.lblProjectName = New System.Windows.Forms.Label
        Me.txtDeveloperName = New System.Windows.Forms.TextBox
        Me.lblDeveloperName = New System.Windows.Forms.Label
        Me.gpbGeneralInfo.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.tbcAdditionalInfo.SuspendLayout()
        Me.tbpCoBorrower.SuspendLayout()
        CType(Me.dgvCoapplicant, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tbpGuarantor.SuspendLayout()
        CType(Me.dgvGuarantor, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tbpSecurity.SuspendLayout()
        CType(Me.dgvSecurity, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tbpProject.SuspendLayout()
        Me.SuspendLayout()
        '
        'dpSanctionDate
        '
        Me.dpSanctionDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dpSanctionDate.Location = New System.Drawing.Point(113, 165)
        Me.dpSanctionDate.Name = "dpSanctionDate"
        Me.dpSanctionDate.Size = New System.Drawing.Size(86, 20)
        Me.dpSanctionDate.TabIndex = 6
        '
        'lblSanctionDate
        '
        Me.lblSanctionDate.AutoSize = True
        Me.lblSanctionDate.Location = New System.Drawing.Point(11, 168)
        Me.lblSanctionDate.Name = "lblSanctionDate"
        Me.lblSanctionDate.Size = New System.Drawing.Size(75, 13)
        Me.lblSanctionDate.TabIndex = 999
        Me.lblSanctionDate.Text = "Sanction Date"
        '
        'comProductType
        '
        Me.comProductType.FormattingEnabled = True
        Me.comProductType.Location = New System.Drawing.Point(116, 46)
        Me.comProductType.Name = "comProductType"
        Me.comProductType.Size = New System.Drawing.Size(178, 21)
        Me.comProductType.TabIndex = 13
        '
        'lblProductType
        '
        Me.lblProductType.AutoSize = True
        Me.lblProductType.Location = New System.Drawing.Point(11, 49)
        Me.lblProductType.Name = "lblProductType"
        Me.lblProductType.Size = New System.Drawing.Size(71, 13)
        Me.lblProductType.TabIndex = 999
        Me.lblProductType.Text = "Product Type"
        '
        'lblLoanPurpose
        '
        Me.lblLoanPurpose.AutoSize = True
        Me.lblLoanPurpose.Location = New System.Drawing.Point(11, 73)
        Me.lblLoanPurpose.Name = "lblLoanPurpose"
        Me.lblLoanPurpose.Size = New System.Drawing.Size(73, 13)
        Me.lblLoanPurpose.TabIndex = 999
        Me.lblLoanPurpose.Text = "Loan Purpose"
        '
        'comPurpose
        '
        Me.comPurpose.FormattingEnabled = True
        Me.comPurpose.Location = New System.Drawing.Point(116, 70)
        Me.comPurpose.Name = "comPurpose"
        Me.comPurpose.Size = New System.Drawing.Size(178, 21)
        Me.comPurpose.TabIndex = 14
        '
        'lblClientID
        '
        Me.lblClientID.AutoSize = True
        Me.lblClientID.Location = New System.Drawing.Point(206, 73)
        Me.lblClientID.Name = "lblClientID"
        Me.lblClientID.Size = New System.Drawing.Size(56, 13)
        Me.lblClientID.TabIndex = 999
        Me.lblClientID.Text = "Client ID  :"
        '
        'txtClientID
        '
        Me.txtClientID.BackColor = System.Drawing.Color.White
        Me.txtClientID.Enabled = False
        Me.txtClientID.Location = New System.Drawing.Point(264, 70)
        Me.txtClientID.Name = "txtClientID"
        Me.txtClientID.Size = New System.Drawing.Size(80, 20)
        Me.txtClientID.TabIndex = 3
        Me.txtClientID.TabStop = False
        '
        'cmdBrowse
        '
        Me.cmdBrowse.Location = New System.Drawing.Point(181, 70)
        Me.cmdBrowse.Margin = New System.Windows.Forms.Padding(0)
        Me.cmdBrowse.Name = "cmdBrowse"
        Me.cmdBrowse.Size = New System.Drawing.Size(18, 21)
        Me.cmdBrowse.TabIndex = 4
        Me.cmdBrowse.Tag = ""
        Me.cmdBrowse.UseVisualStyleBackColor = True
        '
        'lblClientType
        '
        Me.lblClientType.AutoSize = True
        Me.lblClientType.Location = New System.Drawing.Point(11, 73)
        Me.lblClientType.Name = "lblClientType"
        Me.lblClientType.Size = New System.Drawing.Size(60, 13)
        Me.lblClientType.TabIndex = 999
        Me.lblClientType.Text = "Client Type"
        '
        'comClientType
        '
        Me.comClientType.FormattingEnabled = True
        Me.comClientType.Items.AddRange(New Object() {"Person", "Company"})
        Me.comClientType.Location = New System.Drawing.Point(113, 70)
        Me.comClientType.Name = "comClientType"
        Me.comClientType.Size = New System.Drawing.Size(68, 21)
        Me.comClientType.TabIndex = 2
        '
        'lblInvestmentSector
        '
        Me.lblInvestmentSector.AutoSize = True
        Me.lblInvestmentSector.Location = New System.Drawing.Point(11, 98)
        Me.lblInvestmentSector.Name = "lblInvestmentSector"
        Me.lblInvestmentSector.Size = New System.Drawing.Size(73, 13)
        Me.lblInvestmentSector.TabIndex = 999
        Me.lblInvestmentSector.Text = "Invest. Sector"
        '
        'comInvestSector
        '
        Me.comInvestSector.FormattingEnabled = True
        Me.comInvestSector.Location = New System.Drawing.Point(116, 94)
        Me.comInvestSector.Name = "comInvestSector"
        Me.comInvestSector.Size = New System.Drawing.Size(178, 21)
        Me.comInvestSector.TabIndex = 15
        '
        'lblApprovalAuthority
        '
        Me.lblApprovalAuthority.AutoSize = True
        Me.lblApprovalAuthority.Location = New System.Drawing.Point(11, 121)
        Me.lblApprovalAuthority.Name = "lblApprovalAuthority"
        Me.lblApprovalAuthority.Size = New System.Drawing.Size(91, 13)
        Me.lblApprovalAuthority.TabIndex = 999
        Me.lblApprovalAuthority.Text = "Approve Authority"
        '
        'comAppAuthority
        '
        Me.comAppAuthority.FormattingEnabled = True
        Me.comAppAuthority.Items.AddRange(New Object() {"Management Committee", "EC Meeting", "Board Meeting"})
        Me.comAppAuthority.Location = New System.Drawing.Point(116, 117)
        Me.comAppAuthority.Name = "comAppAuthority"
        Me.comAppAuthority.Size = New System.Drawing.Size(178, 21)
        Me.comAppAuthority.TabIndex = 16
        '
        'lblMeetingNo
        '
        Me.lblMeetingNo.AutoSize = True
        Me.lblMeetingNo.Location = New System.Drawing.Point(11, 143)
        Me.lblMeetingNo.Name = "lblMeetingNo"
        Me.lblMeetingNo.Size = New System.Drawing.Size(65, 13)
        Me.lblMeetingNo.TabIndex = 999
        Me.lblMeetingNo.Text = "Meeting No."
        '
        'txtMeetingNo
        '
        Me.txtMeetingNo.BackColor = System.Drawing.Color.White
        Me.txtMeetingNo.Location = New System.Drawing.Point(116, 140)
        Me.txtMeetingNo.Name = "txtMeetingNo"
        Me.txtMeetingNo.Size = New System.Drawing.Size(44, 20)
        Me.txtMeetingNo.TabIndex = 17
        '
        'lblCounselorName
        '
        Me.lblCounselorName.AutoSize = True
        Me.lblCounselorName.Location = New System.Drawing.Point(11, 168)
        Me.lblCounselorName.Name = "lblCounselorName"
        Me.lblCounselorName.Size = New System.Drawing.Size(85, 13)
        Me.lblCounselorName.TabIndex = 999
        Me.lblCounselorName.Text = "Counselor Name"
        '
        'comCounselor
        '
        Me.comCounselor.FormattingEnabled = True
        Me.comCounselor.Location = New System.Drawing.Point(116, 164)
        Me.comCounselor.Name = "comCounselor"
        Me.comCounselor.Size = New System.Drawing.Size(178, 21)
        Me.comCounselor.TabIndex = 18
        '
        'lblSourceType
        '
        Me.lblSourceType.AutoSize = True
        Me.lblSourceType.Location = New System.Drawing.Point(11, 192)
        Me.lblSourceType.Name = "lblSourceType"
        Me.lblSourceType.Size = New System.Drawing.Size(68, 13)
        Me.lblSourceType.TabIndex = 999
        Me.lblSourceType.Text = "Source Type"
        '
        'lblSourceName
        '
        Me.lblSourceName.AutoSize = True
        Me.lblSourceName.Location = New System.Drawing.Point(11, 216)
        Me.lblSourceName.Name = "lblSourceName"
        Me.lblSourceName.Size = New System.Drawing.Size(72, 13)
        Me.lblSourceName.TabIndex = 999
        Me.lblSourceName.Text = "Source Name"
        '
        'comSourceType
        '
        Me.comSourceType.FormattingEnabled = True
        Me.comSourceType.Location = New System.Drawing.Point(116, 188)
        Me.comSourceType.Name = "comSourceType"
        Me.comSourceType.Size = New System.Drawing.Size(178, 21)
        Me.comSourceType.TabIndex = 19
        '
        'comSourceName
        '
        Me.comSourceName.FormattingEnabled = True
        Me.comSourceName.Location = New System.Drawing.Point(116, 212)
        Me.comSourceName.Name = "comSourceName"
        Me.comSourceName.Size = New System.Drawing.Size(178, 21)
        Me.comSourceName.TabIndex = 20
        '
        'lblLoanTerm
        '
        Me.lblLoanTerm.AutoSize = True
        Me.lblLoanTerm.Location = New System.Drawing.Point(11, 192)
        Me.lblLoanTerm.Name = "lblLoanTerm"
        Me.lblLoanTerm.Size = New System.Drawing.Size(58, 13)
        Me.lblLoanTerm.TabIndex = 999
        Me.lblLoanTerm.Text = "Loan Term"
        '
        'txtTerm
        '
        Me.txtTerm.BackColor = System.Drawing.Color.White
        Me.txtTerm.Location = New System.Drawing.Point(113, 189)
        Me.txtTerm.Name = "txtTerm"
        Me.txtTerm.Size = New System.Drawing.Size(37, 20)
        Me.txtTerm.TabIndex = 8
        '
        'lblTermUnit
        '
        Me.lblTermUnit.AutoSize = True
        Me.lblTermUnit.Location = New System.Drawing.Point(150, 192)
        Me.lblTermUnit.Name = "lblTermUnit"
        Me.lblTermUnit.Size = New System.Drawing.Size(54, 13)
        Me.lblTermUnit.TabIndex = 999
        Me.lblTermUnit.Text = "(in Month)"
        '
        'lblInterestRate
        '
        Me.lblInterestRate.AutoSize = True
        Me.lblInterestRate.Location = New System.Drawing.Point(215, 168)
        Me.lblInterestRate.Name = "lblInterestRate"
        Me.lblInterestRate.Size = New System.Drawing.Size(30, 13)
        Me.lblInterestRate.TabIndex = 999
        Me.lblInterestRate.Text = "Rate"
        '
        'txtRate
        '
        Me.txtRate.BackColor = System.Drawing.Color.White
        Me.txtRate.Location = New System.Drawing.Point(259, 165)
        Me.txtRate.Name = "txtRate"
        Me.txtRate.Size = New System.Drawing.Size(34, 20)
        Me.txtRate.TabIndex = 7
        '
        'lblSanctionAmount
        '
        Me.lblSanctionAmount.AutoSize = True
        Me.lblSanctionAmount.Location = New System.Drawing.Point(11, 216)
        Me.lblSanctionAmount.Name = "lblSanctionAmount"
        Me.lblSanctionAmount.Size = New System.Drawing.Size(88, 13)
        Me.lblSanctionAmount.TabIndex = 999
        Me.lblSanctionAmount.Text = "Sanction Amount"
        '
        'txtAmount
        '
        Me.txtAmount.BackColor = System.Drawing.Color.White
        Me.txtAmount.Location = New System.Drawing.Point(113, 213)
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Size = New System.Drawing.Size(86, 20)
        Me.txtAmount.TabIndex = 10
        '
        'lblPercent
        '
        Me.lblPercent.AutoSize = True
        Me.lblPercent.Location = New System.Drawing.Point(293, 168)
        Me.lblPercent.Name = "lblPercent"
        Me.lblPercent.Size = New System.Drawing.Size(21, 13)
        Me.lblPercent.TabIndex = 999
        Me.lblPercent.Text = "(%)"
        '
        'gpbGeneralInfo
        '
        Me.gpbGeneralInfo.Controls.Add(Me.txtLoanState)
        Me.gpbGeneralInfo.Controls.Add(Me.lblLoanState)
        Me.gpbGeneralInfo.Controls.Add(Me.Label20)
        Me.gpbGeneralInfo.Controls.Add(Me.Label19)
        Me.gpbGeneralInfo.Controls.Add(Me.Label18)
        Me.gpbGeneralInfo.Controls.Add(Me.Label26)
        Me.gpbGeneralInfo.Controls.Add(Me.Label16)
        Me.gpbGeneralInfo.Controls.Add(Me.Label6)
        Me.gpbGeneralInfo.Controls.Add(Me.Label5)
        Me.gpbGeneralInfo.Controls.Add(Me.Label4)
        Me.gpbGeneralInfo.Controls.Add(Me.Label3)
        Me.gpbGeneralInfo.Controls.Add(Me.Label2)
        Me.gpbGeneralInfo.Controls.Add(Me.lblClientName)
        Me.gpbGeneralInfo.Controls.Add(Me.lblACNumber)
        Me.gpbGeneralInfo.Controls.Add(Me.txtApplicationNo)
        Me.gpbGeneralInfo.Controls.Add(Me.lblApplicationNo)
        Me.gpbGeneralInfo.Controls.Add(Me.Label1)
        Me.gpbGeneralInfo.Controls.Add(Me.txtInterestRest)
        Me.gpbGeneralInfo.Controls.Add(Me.lblInterestRest)
        Me.gpbGeneralInfo.Controls.Add(Me.chkSysdicated)
        Me.gpbGeneralInfo.Controls.Add(Me.comBranchName)
        Me.gpbGeneralInfo.Controls.Add(Me.lblBranchName)
        Me.gpbGeneralInfo.Controls.Add(Me.txtLoanNumber)
        Me.gpbGeneralInfo.Controls.Add(Me.lblLoanNo)
        Me.gpbGeneralInfo.Controls.Add(Me.lblPercent)
        Me.gpbGeneralInfo.Controls.Add(Me.txtAmount)
        Me.gpbGeneralInfo.Controls.Add(Me.lblSanctionAmount)
        Me.gpbGeneralInfo.Controls.Add(Me.txtRate)
        Me.gpbGeneralInfo.Controls.Add(Me.lblInterestRate)
        Me.gpbGeneralInfo.Controls.Add(Me.lblTermUnit)
        Me.gpbGeneralInfo.Controls.Add(Me.txtTerm)
        Me.gpbGeneralInfo.Controls.Add(Me.lblLoanTerm)
        Me.gpbGeneralInfo.Controls.Add(Me.comClientType)
        Me.gpbGeneralInfo.Controls.Add(Me.lblClientType)
        Me.gpbGeneralInfo.Controls.Add(Me.cmdBrowse)
        Me.gpbGeneralInfo.Controls.Add(Me.txtClientID)
        Me.gpbGeneralInfo.Controls.Add(Me.lblClientID)
        Me.gpbGeneralInfo.Controls.Add(Me.lblSanctionDate)
        Me.gpbGeneralInfo.Controls.Add(Me.dpSanctionDate)
        Me.gpbGeneralInfo.Location = New System.Drawing.Point(12, 9)
        Me.gpbGeneralInfo.Name = "gpbGeneralInfo"
        Me.gpbGeneralInfo.Size = New System.Drawing.Size(358, 248)
        Me.gpbGeneralInfo.TabIndex = 109
        Me.gpbGeneralInfo.TabStop = False
        '
        'txtLoanState
        '
        Me.txtLoanState.BackColor = System.Drawing.Color.White
        Me.txtLoanState.Enabled = False
        Me.txtLoanState.Location = New System.Drawing.Point(113, 113)
        Me.txtLoanState.Name = "txtLoanState"
        Me.txtLoanState.ReadOnly = True
        Me.txtLoanState.Size = New System.Drawing.Size(86, 20)
        Me.txtLoanState.TabIndex = 1002
        '
        'lblLoanState
        '
        Me.lblLoanState.AutoSize = True
        Me.lblLoanState.Location = New System.Drawing.Point(11, 117)
        Me.lblLoanState.Name = "lblLoanState"
        Me.lblLoanState.Size = New System.Drawing.Size(59, 13)
        Me.lblLoanState.TabIndex = 1001
        Me.lblLoanState.Text = "Loan State"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(98, 25)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(10, 13)
        Me.Label20.TabIndex = 999
        Me.Label20.Text = ":"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(98, 49)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(10, 13)
        Me.Label19.TabIndex = 999
        Me.Label19.Text = ":"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(98, 73)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(10, 13)
        Me.Label18.TabIndex = 999
        Me.Label18.Text = ":"
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Location = New System.Drawing.Point(98, 117)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(10, 13)
        Me.Label26.TabIndex = 999
        Me.Label26.Text = ":"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(98, 168)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(10, 13)
        Me.Label16.TabIndex = 999
        Me.Label16.Text = ":"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(98, 143)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(10, 13)
        Me.Label6.TabIndex = 999
        Me.Label6.Text = ":"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(98, 191)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(10, 13)
        Me.Label5.TabIndex = 999
        Me.Label5.Text = ":"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(243, 192)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(10, 13)
        Me.Label4.TabIndex = 999
        Me.Label4.Text = ":"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(243, 168)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(10, 13)
        Me.Label3.TabIndex = 999
        Me.Label3.Text = ":"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(98, 216)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(10, 13)
        Me.Label2.TabIndex = 999
        Me.Label2.Text = ":"
        '
        'lblClientName
        '
        Me.lblClientName.ForeColor = System.Drawing.SystemColors.Highlight
        Me.lblClientName.Location = New System.Drawing.Point(110, 95)
        Me.lblClientName.Name = "lblClientName"
        Me.lblClientName.Size = New System.Drawing.Size(237, 16)
        Me.lblClientName.TabIndex = 999
        Me.lblClientName.Text = "Label2"
        '
        'lblACNumber
        '
        Me.lblACNumber.AutoSize = True
        Me.lblACNumber.ForeColor = System.Drawing.SystemColors.Highlight
        Me.lblACNumber.Location = New System.Drawing.Point(203, 25)
        Me.lblACNumber.Name = "lblACNumber"
        Me.lblACNumber.Size = New System.Drawing.Size(46, 13)
        Me.lblACNumber.TabIndex = 999
        Me.lblACNumber.Text = "A/C No."
        '
        'txtApplicationNo
        '
        Me.txtApplicationNo.Location = New System.Drawing.Point(113, 46)
        Me.txtApplicationNo.Name = "txtApplicationNo"
        Me.txtApplicationNo.Size = New System.Drawing.Size(86, 20)
        Me.txtApplicationNo.TabIndex = 1
        '
        'lblApplicationNo
        '
        Me.lblApplicationNo.AutoSize = True
        Me.lblApplicationNo.Location = New System.Drawing.Point(11, 49)
        Me.lblApplicationNo.Name = "lblApplicationNo"
        Me.lblApplicationNo.Size = New System.Drawing.Size(79, 13)
        Me.lblApplicationNo.TabIndex = 999
        Me.lblApplicationNo.Text = "Application No."
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(293, 192)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(54, 13)
        Me.Label1.TabIndex = 999
        Me.Label1.Text = "(in Month)"
        '
        'txtInterestRest
        '
        Me.txtInterestRest.Location = New System.Drawing.Point(259, 189)
        Me.txtInterestRest.Name = "txtInterestRest"
        Me.txtInterestRest.Size = New System.Drawing.Size(34, 20)
        Me.txtInterestRest.TabIndex = 9
        '
        'lblInterestRest
        '
        Me.lblInterestRest.AutoSize = True
        Me.lblInterestRest.Location = New System.Drawing.Point(216, 192)
        Me.lblInterestRest.Name = "lblInterestRest"
        Me.lblInterestRest.Size = New System.Drawing.Size(29, 13)
        Me.lblInterestRest.TabIndex = 999
        Me.lblInterestRest.Text = "Rest"
        '
        'chkSysdicated
        '
        Me.chkSysdicated.AutoSize = True
        Me.chkSysdicated.Location = New System.Drawing.Point(203, 216)
        Me.chkSysdicated.Name = "chkSysdicated"
        Me.chkSysdicated.Size = New System.Drawing.Size(106, 17)
        Me.chkSysdicated.TabIndex = 11
        Me.chkSysdicated.Text = "Syndicated Loan"
        Me.chkSysdicated.UseVisualStyleBackColor = True
        '
        'comBranchName
        '
        Me.comBranchName.FormattingEnabled = True
        Me.comBranchName.Location = New System.Drawing.Point(113, 140)
        Me.comBranchName.Name = "comBranchName"
        Me.comBranchName.Size = New System.Drawing.Size(86, 21)
        Me.comBranchName.TabIndex = 5
        '
        'lblBranchName
        '
        Me.lblBranchName.AutoSize = True
        Me.lblBranchName.Location = New System.Drawing.Point(11, 143)
        Me.lblBranchName.Name = "lblBranchName"
        Me.lblBranchName.Size = New System.Drawing.Size(72, 13)
        Me.lblBranchName.TabIndex = 999
        Me.lblBranchName.Text = "Branch Name"
        '
        'txtLoanNumber
        '
        Me.txtLoanNumber.BackColor = System.Drawing.Color.White
        Me.txtLoanNumber.Location = New System.Drawing.Point(113, 22)
        Me.txtLoanNumber.Name = "txtLoanNumber"
        Me.txtLoanNumber.Size = New System.Drawing.Size(86, 20)
        Me.txtLoanNumber.TabIndex = 0
        '
        'lblLoanNo
        '
        Me.lblLoanNo.AutoSize = True
        Me.lblLoanNo.Location = New System.Drawing.Point(11, 25)
        Me.lblLoanNo.Name = "lblLoanNo"
        Me.lblLoanNo.Size = New System.Drawing.Size(74, 13)
        Me.lblLoanNo.TabIndex = 999
        Me.lblLoanNo.Text = "Loan Ref. No."
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.Label15)
        Me.GroupBox3.Controls.Add(Me.Label14)
        Me.GroupBox3.Controls.Add(Me.Label13)
        Me.GroupBox3.Controls.Add(Me.Label12)
        Me.GroupBox3.Controls.Add(Me.Label11)
        Me.GroupBox3.Controls.Add(Me.Label10)
        Me.GroupBox3.Controls.Add(Me.Label9)
        Me.GroupBox3.Controls.Add(Me.Label8)
        Me.GroupBox3.Controls.Add(Me.Label7)
        Me.GroupBox3.Controls.Add(Me.cmbProductGroup)
        Me.GroupBox3.Controls.Add(Me.lblProductName)
        Me.GroupBox3.Controls.Add(Me.comSourceName)
        Me.GroupBox3.Controls.Add(Me.lblCounselorName)
        Me.GroupBox3.Controls.Add(Me.comCounselor)
        Me.GroupBox3.Controls.Add(Me.lblSourceName)
        Me.GroupBox3.Controls.Add(Me.comSourceType)
        Me.GroupBox3.Controls.Add(Me.lblSourceType)
        Me.GroupBox3.Controls.Add(Me.txtMeetingNo)
        Me.GroupBox3.Controls.Add(Me.lblMeetingNo)
        Me.GroupBox3.Controls.Add(Me.comAppAuthority)
        Me.GroupBox3.Controls.Add(Me.lblApprovalAuthority)
        Me.GroupBox3.Controls.Add(Me.comInvestSector)
        Me.GroupBox3.Controls.Add(Me.lblInvestmentSector)
        Me.GroupBox3.Controls.Add(Me.comPurpose)
        Me.GroupBox3.Controls.Add(Me.lblLoanPurpose)
        Me.GroupBox3.Controls.Add(Me.lblProductType)
        Me.GroupBox3.Controls.Add(Me.comProductType)
        Me.GroupBox3.Location = New System.Drawing.Point(384, 9)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(308, 248)
        Me.GroupBox3.TabIndex = 112
        Me.GroupBox3.TabStop = False
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(99, 216)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(10, 13)
        Me.Label15.TabIndex = 999
        Me.Label15.Text = ":"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(99, 192)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(10, 13)
        Me.Label14.TabIndex = 999
        Me.Label14.Text = ":"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(99, 168)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(10, 13)
        Me.Label13.TabIndex = 999
        Me.Label13.Text = ":"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(99, 143)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(10, 13)
        Me.Label12.TabIndex = 999
        Me.Label12.Text = ":"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(99, 25)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(10, 13)
        Me.Label11.TabIndex = 999
        Me.Label11.Text = ":"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(99, 53)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(10, 13)
        Me.Label10.TabIndex = 999
        Me.Label10.Text = ":"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(99, 73)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(10, 13)
        Me.Label9.TabIndex = 999
        Me.Label9.Text = ":"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(99, 98)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(10, 13)
        Me.Label8.TabIndex = 999
        Me.Label8.Text = ":"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(100, 121)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(10, 13)
        Me.Label7.TabIndex = 999
        Me.Label7.Text = ":"
        '
        'cmbProductGroup
        '
        Me.cmbProductGroup.FormattingEnabled = True
        Me.cmbProductGroup.Location = New System.Drawing.Point(116, 22)
        Me.cmbProductGroup.Name = "cmbProductGroup"
        Me.cmbProductGroup.Size = New System.Drawing.Size(178, 21)
        Me.cmbProductGroup.TabIndex = 12
        '
        'lblProductName
        '
        Me.lblProductName.AutoSize = True
        Me.lblProductName.Location = New System.Drawing.Point(11, 25)
        Me.lblProductName.Name = "lblProductName"
        Me.lblProductName.Size = New System.Drawing.Size(75, 13)
        Me.lblProductName.TabIndex = 999
        Me.lblProductName.Text = "Product Name"
        '
        'cmdAdd
        '
        Me.cmdAdd.Location = New System.Drawing.Point(388, 447)
        Me.cmdAdd.Name = "cmdAdd"
        Me.cmdAdd.Size = New System.Drawing.Size(90, 26)
        Me.cmdAdd.TabIndex = 33
        Me.cmdAdd.Text = "Add"
        Me.cmdAdd.UseVisualStyleBackColor = True
        '
        'cmdEdit
        '
        Me.cmdEdit.Location = New System.Drawing.Point(493, 447)
        Me.cmdEdit.Name = "cmdEdit"
        Me.cmdEdit.Size = New System.Drawing.Size(90, 26)
        Me.cmdEdit.TabIndex = 35
        Me.cmdEdit.Text = "Edit"
        Me.cmdEdit.UseVisualStyleBackColor = True
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(599, 447)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(90, 26)
        Me.cmdClose.TabIndex = 34
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'tbcAdditionalInfo
        '
        Me.tbcAdditionalInfo.Controls.Add(Me.tbpCoBorrower)
        Me.tbcAdditionalInfo.Controls.Add(Me.tbpGuarantor)
        Me.tbcAdditionalInfo.Controls.Add(Me.tbpSecurity)
        Me.tbcAdditionalInfo.Controls.Add(Me.tbpProject)
        Me.tbcAdditionalInfo.Location = New System.Drawing.Point(12, 269)
        Me.tbcAdditionalInfo.Name = "tbcAdditionalInfo"
        Me.tbcAdditionalInfo.SelectedIndex = 0
        Me.tbcAdditionalInfo.Size = New System.Drawing.Size(682, 168)
        Me.tbcAdditionalInfo.TabIndex = 36
        '
        'tbpCoBorrower
        '
        Me.tbpCoBorrower.Controls.Add(Me.chkIsCBCompany)
        Me.tbpCoBorrower.Controls.Add(Me.lblCBId)
        Me.tbpCoBorrower.Controls.Add(Me.txtCoBorrowerID)
        Me.tbpCoBorrower.Controls.Add(Me.cmdBrowseCoAap)
        Me.tbpCoBorrower.Controls.Add(Me.cmdAddCoborrower)
        Me.tbpCoBorrower.Controls.Add(Me.cmdDeleteCoborrower)
        Me.tbpCoBorrower.Controls.Add(Me.dgvCoapplicant)
        Me.tbpCoBorrower.Location = New System.Drawing.Point(4, 22)
        Me.tbpCoBorrower.Name = "tbpCoBorrower"
        Me.tbpCoBorrower.Padding = New System.Windows.Forms.Padding(3)
        Me.tbpCoBorrower.Size = New System.Drawing.Size(674, 142)
        Me.tbpCoBorrower.TabIndex = 0
        Me.tbpCoBorrower.Text = "Co-Borrower"
        Me.tbpCoBorrower.UseVisualStyleBackColor = True
        '
        'chkIsCBCompany
        '
        Me.chkIsCBCompany.AutoSize = True
        Me.chkIsCBCompany.Location = New System.Drawing.Point(13, 15)
        Me.chkIsCBCompany.Name = "chkIsCBCompany"
        Me.chkIsCBCompany.Size = New System.Drawing.Size(176, 17)
        Me.chkIsCBCompany.TabIndex = 21
        Me.chkIsCBCompany.Text = "Is this Co-Borrower a Company?"
        Me.chkIsCBCompany.UseVisualStyleBackColor = True
        '
        'lblCBId
        '
        Me.lblCBId.AutoSize = True
        Me.lblCBId.Location = New System.Drawing.Point(239, 16)
        Me.lblCBId.Name = "lblCBId"
        Me.lblCBId.Size = New System.Drawing.Size(88, 13)
        Me.lblCBId.TabIndex = 123
        Me.lblCBId.Text = "Co-Borrower ID  :"
        '
        'txtCoBorrowerID
        '
        Me.txtCoBorrowerID.BackColor = System.Drawing.Color.White
        Me.txtCoBorrowerID.Location = New System.Drawing.Point(334, 13)
        Me.txtCoBorrowerID.Name = "txtCoBorrowerID"
        Me.txtCoBorrowerID.Size = New System.Drawing.Size(104, 20)
        Me.txtCoBorrowerID.TabIndex = 21
        Me.txtCoBorrowerID.TabStop = False
        '
        'cmdBrowseCoAap
        '
        Me.cmdBrowseCoAap.Location = New System.Drawing.Point(443, 13)
        Me.cmdBrowseCoAap.Name = "cmdBrowseCoAap"
        Me.cmdBrowseCoAap.Size = New System.Drawing.Size(21, 20)
        Me.cmdBrowseCoAap.TabIndex = 22
        Me.cmdBrowseCoAap.Text = "..."
        Me.cmdBrowseCoAap.UseVisualStyleBackColor = True
        '
        'cmdAddCoborrower
        '
        Me.cmdAddCoborrower.Location = New System.Drawing.Point(477, 43)
        Me.cmdAddCoborrower.Name = "cmdAddCoborrower"
        Me.cmdAddCoborrower.Size = New System.Drawing.Size(90, 26)
        Me.cmdAddCoborrower.TabIndex = 13
        Me.cmdAddCoborrower.Text = "Add Row"
        Me.cmdAddCoborrower.UseVisualStyleBackColor = True
        '
        'cmdDeleteCoborrower
        '
        Me.cmdDeleteCoborrower.Location = New System.Drawing.Point(477, 75)
        Me.cmdDeleteCoborrower.Name = "cmdDeleteCoborrower"
        Me.cmdDeleteCoborrower.Size = New System.Drawing.Size(90, 26)
        Me.cmdDeleteCoborrower.TabIndex = 25
        Me.cmdDeleteCoborrower.Text = "Delete Row"
        Me.cmdDeleteCoborrower.UseVisualStyleBackColor = True
        '
        'dgvCoapplicant
        '
        Me.dgvCoapplicant.AllowUserToAddRows = False
        Me.dgvCoapplicant.AllowUserToDeleteRows = False
        Me.dgvCoapplicant.AllowUserToResizeColumns = False
        Me.dgvCoapplicant.AllowUserToResizeRows = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvCoapplicant.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvCoapplicant.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvCoapplicant.Location = New System.Drawing.Point(13, 43)
        Me.dgvCoapplicant.Name = "dgvCoapplicant"
        Me.dgvCoapplicant.ReadOnly = True
        Me.dgvCoapplicant.RowHeadersWidth = 30
        Me.dgvCoapplicant.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.dgvCoapplicant.RowTemplate.Height = 20
        Me.dgvCoapplicant.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgvCoapplicant.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvCoapplicant.Size = New System.Drawing.Size(452, 85)
        Me.dgvCoapplicant.TabIndex = 117
        '
        'tbpGuarantor
        '
        Me.tbpGuarantor.Controls.Add(Me.dgvGuarantor)
        Me.tbpGuarantor.Controls.Add(Me.chkIsGuarantorCompany)
        Me.tbpGuarantor.Controls.Add(Me.lblGuarantor)
        Me.tbpGuarantor.Controls.Add(Me.txtGuarantorId)
        Me.tbpGuarantor.Controls.Add(Me.cmdGuarantor)
        Me.tbpGuarantor.Controls.Add(Me.cmdAddGuarantor)
        Me.tbpGuarantor.Controls.Add(Me.cmdDeleteGuarantor)
        Me.tbpGuarantor.Location = New System.Drawing.Point(4, 22)
        Me.tbpGuarantor.Name = "tbpGuarantor"
        Me.tbpGuarantor.Padding = New System.Windows.Forms.Padding(3)
        Me.tbpGuarantor.Size = New System.Drawing.Size(674, 142)
        Me.tbpGuarantor.TabIndex = 1
        Me.tbpGuarantor.Text = "Guarantor"
        Me.tbpGuarantor.UseVisualStyleBackColor = True
        '
        'dgvGuarantor
        '
        Me.dgvGuarantor.AllowUserToAddRows = False
        Me.dgvGuarantor.AllowUserToDeleteRows = False
        Me.dgvGuarantor.AllowUserToResizeColumns = False
        Me.dgvGuarantor.AllowUserToResizeRows = False
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvGuarantor.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgvGuarantor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvGuarantor.Location = New System.Drawing.Point(13, 43)
        Me.dgvGuarantor.Name = "dgvGuarantor"
        Me.dgvGuarantor.ReadOnly = True
        Me.dgvGuarantor.RowHeadersWidth = 30
        Me.dgvGuarantor.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.dgvGuarantor.RowTemplate.Height = 20
        Me.dgvGuarantor.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgvGuarantor.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvGuarantor.Size = New System.Drawing.Size(452, 85)
        Me.dgvGuarantor.TabIndex = 132
        '
        'chkIsGuarantorCompany
        '
        Me.chkIsGuarantorCompany.AutoSize = True
        Me.chkIsGuarantorCompany.Location = New System.Drawing.Point(13, 15)
        Me.chkIsGuarantorCompany.Name = "chkIsGuarantorCompany"
        Me.chkIsGuarantorCompany.Size = New System.Drawing.Size(165, 17)
        Me.chkIsGuarantorCompany.TabIndex = 29
        Me.chkIsGuarantorCompany.Text = "Is this Guarantor a Company?"
        Me.chkIsGuarantorCompany.UseVisualStyleBackColor = True
        '
        'lblGuarantor
        '
        Me.lblGuarantor.AutoSize = True
        Me.lblGuarantor.Location = New System.Drawing.Point(239, 16)
        Me.lblGuarantor.Name = "lblGuarantor"
        Me.lblGuarantor.Size = New System.Drawing.Size(77, 13)
        Me.lblGuarantor.TabIndex = 999
        Me.lblGuarantor.Text = "Guarantor ID  :"
        '
        'txtGuarantorId
        '
        Me.txtGuarantorId.BackColor = System.Drawing.Color.White
        Me.txtGuarantorId.Location = New System.Drawing.Point(334, 13)
        Me.txtGuarantorId.Name = "txtGuarantorId"
        Me.txtGuarantorId.Size = New System.Drawing.Size(104, 20)
        Me.txtGuarantorId.TabIndex = 24
        Me.txtGuarantorId.TabStop = False
        '
        'cmdGuarantor
        '
        Me.cmdGuarantor.Location = New System.Drawing.Point(443, 13)
        Me.cmdGuarantor.Name = "cmdGuarantor"
        Me.cmdGuarantor.Size = New System.Drawing.Size(21, 20)
        Me.cmdGuarantor.TabIndex = 25
        Me.cmdGuarantor.Text = "..."
        Me.cmdGuarantor.UseVisualStyleBackColor = True
        '
        'cmdAddGuarantor
        '
        Me.cmdAddGuarantor.Location = New System.Drawing.Point(477, 43)
        Me.cmdAddGuarantor.Name = "cmdAddGuarantor"
        Me.cmdAddGuarantor.Size = New System.Drawing.Size(90, 26)
        Me.cmdAddGuarantor.TabIndex = 26
        Me.cmdAddGuarantor.Text = "Add Row"
        Me.cmdAddGuarantor.UseVisualStyleBackColor = True
        '
        'cmdDeleteGuarantor
        '
        Me.cmdDeleteGuarantor.Location = New System.Drawing.Point(477, 75)
        Me.cmdDeleteGuarantor.Name = "cmdDeleteGuarantor"
        Me.cmdDeleteGuarantor.Size = New System.Drawing.Size(90, 26)
        Me.cmdDeleteGuarantor.TabIndex = 32
        Me.cmdDeleteGuarantor.Text = "Delete Row"
        Me.cmdDeleteGuarantor.UseVisualStyleBackColor = True
        '
        'tbpSecurity
        '
        Me.tbpSecurity.Controls.Add(Me.Label24)
        Me.tbpSecurity.Controls.Add(Me.Label23)
        Me.tbpSecurity.Controls.Add(Me.dgvSecurity)
        Me.tbpSecurity.Controls.Add(Me.cmdAddSecurity)
        Me.tbpSecurity.Controls.Add(Me.cmdDeleteSecurity)
        Me.tbpSecurity.Controls.Add(Me.lblSecurityDescription)
        Me.tbpSecurity.Controls.Add(Me.lblSecurityValue)
        Me.tbpSecurity.Controls.Add(Me.lblSecurityType)
        Me.tbpSecurity.Controls.Add(Me.txtSecurityValue)
        Me.tbpSecurity.Controls.Add(Me.comSecurityType)
        Me.tbpSecurity.Controls.Add(Me.txtSecurityDescription)
        Me.tbpSecurity.Location = New System.Drawing.Point(4, 22)
        Me.tbpSecurity.Name = "tbpSecurity"
        Me.tbpSecurity.Padding = New System.Windows.Forms.Padding(3)
        Me.tbpSecurity.Size = New System.Drawing.Size(674, 142)
        Me.tbpSecurity.TabIndex = 2
        Me.tbpSecurity.Text = "Security"
        Me.tbpSecurity.UseVisualStyleBackColor = True
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Location = New System.Drawing.Point(93, 19)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(10, 13)
        Me.Label24.TabIndex = 137
        Me.Label24.Text = ":"
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Location = New System.Drawing.Point(94, 42)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(10, 13)
        Me.Label23.TabIndex = 136
        Me.Label23.Text = ":"
        '
        'dgvSecurity
        '
        Me.dgvSecurity.AllowUserToAddRows = False
        Me.dgvSecurity.AllowUserToDeleteRows = False
        Me.dgvSecurity.AllowUserToResizeColumns = False
        Me.dgvSecurity.AllowUserToResizeRows = False
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvSecurity.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvSecurity.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvSecurity.Location = New System.Drawing.Point(13, 63)
        Me.dgvSecurity.Name = "dgvSecurity"
        Me.dgvSecurity.ReadOnly = True
        Me.dgvSecurity.RowHeadersWidth = 30
        Me.dgvSecurity.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.dgvSecurity.RowTemplate.Height = 20
        Me.dgvSecurity.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgvSecurity.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvSecurity.Size = New System.Drawing.Size(515, 65)
        Me.dgvSecurity.TabIndex = 134
        '
        'cmdAddSecurity
        '
        Me.cmdAddSecurity.Location = New System.Drawing.Point(543, 63)
        Me.cmdAddSecurity.Name = "cmdAddSecurity"
        Me.cmdAddSecurity.Size = New System.Drawing.Size(90, 26)
        Me.cmdAddSecurity.TabIndex = 30
        Me.cmdAddSecurity.Text = "Add Row"
        Me.cmdAddSecurity.UseVisualStyleBackColor = True
        '
        'cmdDeleteSecurity
        '
        Me.cmdDeleteSecurity.Location = New System.Drawing.Point(543, 95)
        Me.cmdDeleteSecurity.Name = "cmdDeleteSecurity"
        Me.cmdDeleteSecurity.Size = New System.Drawing.Size(90, 26)
        Me.cmdDeleteSecurity.TabIndex = 37
        Me.cmdDeleteSecurity.Text = "Delete Row"
        Me.cmdDeleteSecurity.UseVisualStyleBackColor = True
        '
        'lblSecurityDescription
        '
        Me.lblSecurityDescription.AutoSize = True
        Me.lblSecurityDescription.Location = New System.Drawing.Point(10, 42)
        Me.lblSecurityDescription.Name = "lblSecurityDescription"
        Me.lblSecurityDescription.Size = New System.Drawing.Size(60, 13)
        Me.lblSecurityDescription.TabIndex = 133
        Me.lblSecurityDescription.Text = "Description"
        '
        'lblSecurityValue
        '
        Me.lblSecurityValue.AutoSize = True
        Me.lblSecurityValue.Location = New System.Drawing.Point(349, 19)
        Me.lblSecurityValue.Name = "lblSecurityValue"
        Me.lblSecurityValue.Size = New System.Drawing.Size(43, 13)
        Me.lblSecurityValue.TabIndex = 999
        Me.lblSecurityValue.Text = "Value  :"
        '
        'lblSecurityType
        '
        Me.lblSecurityType.AutoSize = True
        Me.lblSecurityType.Location = New System.Drawing.Point(10, 19)
        Me.lblSecurityType.Name = "lblSecurityType"
        Me.lblSecurityType.Size = New System.Drawing.Size(72, 13)
        Me.lblSecurityType.TabIndex = 131
        Me.lblSecurityType.Text = "Security Type"
        '
        'txtSecurityValue
        '
        Me.txtSecurityValue.Location = New System.Drawing.Point(405, 16)
        Me.txtSecurityValue.Name = "txtSecurityValue"
        Me.txtSecurityValue.Size = New System.Drawing.Size(123, 20)
        Me.txtSecurityValue.TabIndex = 28
        '
        'comSecurityType
        '
        Me.comSecurityType.FormattingEnabled = True
        Me.comSecurityType.Location = New System.Drawing.Point(109, 15)
        Me.comSecurityType.Name = "comSecurityType"
        Me.comSecurityType.Size = New System.Drawing.Size(129, 21)
        Me.comSecurityType.TabIndex = 27
        '
        'txtSecurityDescription
        '
        Me.txtSecurityDescription.Location = New System.Drawing.Point(110, 39)
        Me.txtSecurityDescription.Name = "txtSecurityDescription"
        Me.txtSecurityDescription.Size = New System.Drawing.Size(418, 20)
        Me.txtSecurityDescription.TabIndex = 29
        '
        'tbpProject
        '
        Me.tbpProject.Controls.Add(Me.Label22)
        Me.tbpProject.Controls.Add(Me.Label21)
        Me.tbpProject.Controls.Add(Me.txtProjectName)
        Me.tbpProject.Controls.Add(Me.lblProjectName)
        Me.tbpProject.Controls.Add(Me.txtDeveloperName)
        Me.tbpProject.Controls.Add(Me.lblDeveloperName)
        Me.tbpProject.Location = New System.Drawing.Point(4, 22)
        Me.tbpProject.Name = "tbpProject"
        Me.tbpProject.Padding = New System.Windows.Forms.Padding(3)
        Me.tbpProject.Size = New System.Drawing.Size(674, 142)
        Me.tbpProject.TabIndex = 3
        Me.tbpProject.Text = "Project"
        Me.tbpProject.UseVisualStyleBackColor = True
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Location = New System.Drawing.Point(110, 57)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(10, 13)
        Me.Label22.TabIndex = 999
        Me.Label22.Text = ":"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Location = New System.Drawing.Point(110, 27)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(10, 13)
        Me.Label21.TabIndex = 999
        Me.Label21.Text = ":"
        '
        'txtProjectName
        '
        Me.txtProjectName.Location = New System.Drawing.Point(126, 54)
        Me.txtProjectName.Name = "txtProjectName"
        Me.txtProjectName.Size = New System.Drawing.Size(242, 20)
        Me.txtProjectName.TabIndex = 32
        '
        'lblProjectName
        '
        Me.lblProjectName.AutoSize = True
        Me.lblProjectName.Location = New System.Drawing.Point(17, 57)
        Me.lblProjectName.Name = "lblProjectName"
        Me.lblProjectName.Size = New System.Drawing.Size(71, 13)
        Me.lblProjectName.TabIndex = 999
        Me.lblProjectName.Text = "Project Name"
        '
        'txtDeveloperName
        '
        Me.txtDeveloperName.Location = New System.Drawing.Point(126, 24)
        Me.txtDeveloperName.Name = "txtDeveloperName"
        Me.txtDeveloperName.Size = New System.Drawing.Size(242, 20)
        Me.txtDeveloperName.TabIndex = 31
        '
        'lblDeveloperName
        '
        Me.lblDeveloperName.AutoSize = True
        Me.lblDeveloperName.Location = New System.Drawing.Point(17, 27)
        Me.lblDeveloperName.Name = "lblDeveloperName"
        Me.lblDeveloperName.Size = New System.Drawing.Size(87, 13)
        Me.lblDeveloperName.TabIndex = 999
        Me.lblDeveloperName.Text = "Developer Name"
        '
        'frmLoan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(706, 484)
        Me.Controls.Add(Me.tbcAdditionalInfo)
        Me.Controls.Add(Me.cmdAdd)
        Me.Controls.Add(Me.cmdEdit)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.gpbGeneralInfo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.Name = "frmLoan"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Loan Information"
        Me.gpbGeneralInfo.ResumeLayout(False)
        Me.gpbGeneralInfo.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.tbcAdditionalInfo.ResumeLayout(False)
        Me.tbpCoBorrower.ResumeLayout(False)
        Me.tbpCoBorrower.PerformLayout()
        CType(Me.dgvCoapplicant, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tbpGuarantor.ResumeLayout(False)
        Me.tbpGuarantor.PerformLayout()
        CType(Me.dgvGuarantor, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tbpSecurity.ResumeLayout(False)
        Me.tbpSecurity.PerformLayout()
        CType(Me.dgvSecurity, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tbpProject.ResumeLayout(False)
        Me.tbpProject.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents dpSanctionDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblSanctionDate As System.Windows.Forms.Label
    Friend WithEvents comProductType As System.Windows.Forms.ComboBox
    Friend WithEvents lblProductType As System.Windows.Forms.Label
    Friend WithEvents lblLoanPurpose As System.Windows.Forms.Label
    Friend WithEvents comPurpose As System.Windows.Forms.ComboBox
    Friend WithEvents lblClientID As System.Windows.Forms.Label
    Friend WithEvents txtClientID As System.Windows.Forms.TextBox
    Friend WithEvents cmdBrowse As System.Windows.Forms.Button
    Friend WithEvents lblClientType As System.Windows.Forms.Label
    Friend WithEvents comClientType As System.Windows.Forms.ComboBox
    Friend WithEvents lblInvestmentSector As System.Windows.Forms.Label
    Friend WithEvents comInvestSector As System.Windows.Forms.ComboBox
    Friend WithEvents lblApprovalAuthority As System.Windows.Forms.Label
    Friend WithEvents comAppAuthority As System.Windows.Forms.ComboBox
    Friend WithEvents lblMeetingNo As System.Windows.Forms.Label
    Friend WithEvents txtMeetingNo As System.Windows.Forms.TextBox
    Friend WithEvents lblCounselorName As System.Windows.Forms.Label
    Friend WithEvents comCounselor As System.Windows.Forms.ComboBox
    Friend WithEvents lblSourceType As System.Windows.Forms.Label
    Friend WithEvents lblSourceName As System.Windows.Forms.Label
    Friend WithEvents comSourceType As System.Windows.Forms.ComboBox
    Friend WithEvents comSourceName As System.Windows.Forms.ComboBox
    Friend WithEvents lblLoanTerm As System.Windows.Forms.Label
    Friend WithEvents txtTerm As System.Windows.Forms.TextBox
    Friend WithEvents lblTermUnit As System.Windows.Forms.Label
    Friend WithEvents lblInterestRate As System.Windows.Forms.Label
    Friend WithEvents txtRate As System.Windows.Forms.TextBox
    Friend WithEvents lblSanctionAmount As System.Windows.Forms.Label
    Friend WithEvents txtAmount As System.Windows.Forms.TextBox
    Friend WithEvents lblPercent As System.Windows.Forms.Label
    Friend WithEvents gpbGeneralInfo As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents lblLoanNo As System.Windows.Forms.Label
    Friend WithEvents cmdAdd As System.Windows.Forms.Button
    Friend WithEvents cmdEdit As System.Windows.Forms.Button
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents ReadOnlyComboProvider1 As IntegratedSystem.ReadOnlyComboProvider
    Friend WithEvents txtLoanNumber As System.Windows.Forms.TextBox
    Friend WithEvents comBranchName As System.Windows.Forms.ComboBox
    Friend WithEvents lblBranchName As System.Windows.Forms.Label
    Friend WithEvents lblProductName As System.Windows.Forms.Label
    Friend WithEvents chkSysdicated As System.Windows.Forms.CheckBox
    Friend WithEvents txtInterestRest As System.Windows.Forms.TextBox
    Friend WithEvents lblInterestRest As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents tbcAdditionalInfo As System.Windows.Forms.TabControl
    Friend WithEvents tbpCoBorrower As System.Windows.Forms.TabPage
    Friend WithEvents tbpGuarantor As System.Windows.Forms.TabPage
    Friend WithEvents chkIsCBCompany As System.Windows.Forms.CheckBox
    Friend WithEvents lblCBId As System.Windows.Forms.Label
    Friend WithEvents txtCoBorrowerID As System.Windows.Forms.TextBox
    Friend WithEvents cmdBrowseCoAap As System.Windows.Forms.Button
    Friend WithEvents cmdAddCoborrower As System.Windows.Forms.Button
    Friend WithEvents cmdDeleteCoborrower As System.Windows.Forms.Button
    Friend WithEvents dgvCoapplicant As System.Windows.Forms.DataGridView
    Friend WithEvents tbpSecurity As System.Windows.Forms.TabPage
    Friend WithEvents chkIsGuarantorCompany As System.Windows.Forms.CheckBox
    Friend WithEvents lblGuarantor As System.Windows.Forms.Label
    Friend WithEvents txtGuarantorId As System.Windows.Forms.TextBox
    Friend WithEvents cmdGuarantor As System.Windows.Forms.Button
    Friend WithEvents cmdAddGuarantor As System.Windows.Forms.Button
    Friend WithEvents cmdDeleteGuarantor As System.Windows.Forms.Button
    Friend WithEvents txtSecurityDescription As System.Windows.Forms.TextBox
    Friend WithEvents txtApplicationNo As System.Windows.Forms.TextBox
    Friend WithEvents lblApplicationNo As System.Windows.Forms.Label
    Friend WithEvents lblSecurityDescription As System.Windows.Forms.Label
    Friend WithEvents lblSecurityValue As System.Windows.Forms.Label
    Friend WithEvents lblSecurityType As System.Windows.Forms.Label
    Friend WithEvents txtSecurityValue As System.Windows.Forms.TextBox
    Friend WithEvents comSecurityType As System.Windows.Forms.ComboBox
    Friend WithEvents cmdAddSecurity As System.Windows.Forms.Button
    Friend WithEvents cmdDeleteSecurity As System.Windows.Forms.Button
    Friend WithEvents tbpProject As System.Windows.Forms.TabPage
    Friend WithEvents txtProjectName As System.Windows.Forms.TextBox
    Friend WithEvents lblProjectName As System.Windows.Forms.Label
    Friend WithEvents txtDeveloperName As System.Windows.Forms.TextBox
    Friend WithEvents lblDeveloperName As System.Windows.Forms.Label
    Friend WithEvents lblACNumber As System.Windows.Forms.Label
    Friend WithEvents cmbProductGroup As System.Windows.Forms.ComboBox
    Friend WithEvents lblClientName As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents dgvGuarantor As System.Windows.Forms.DataGridView
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents dgvSecurity As System.Windows.Forms.DataGridView
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents lblLoanState As System.Windows.Forms.Label
    Friend WithEvents Label26 As System.Windows.Forms.Label
    Friend WithEvents txtLoanState As System.Windows.Forms.TextBox
End Class
