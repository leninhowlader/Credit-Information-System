<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPerson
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
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.cmdClose = New System.Windows.Forms.Button
        Me.dgvSearchResult = New System.Windows.Forms.DataGridView
        Me.rbtClientName = New System.Windows.Forms.RadioButton
        Me.rbtNationalID = New System.Windows.Forms.RadioButton
        Me.rbtTIN = New System.Windows.Forms.RadioButton
        Me.rbtClientID = New System.Windows.Forms.RadioButton
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.rbtLoanRefNo = New System.Windows.Forms.RadioButton
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtSearch = New System.Windows.Forms.TextBox
        Me.txtPersonalID = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.lblName = New System.Windows.Forms.Label
        Me.txtName = New System.Windows.Forms.TextBox
        Me.txtTitle = New System.Windows.Forms.TextBox
        Me.lblFatherName = New System.Windows.Forms.Label
        Me.txtFatherTitle = New System.Windows.Forms.TextBox
        Me.lblGender = New System.Windows.Forms.Label
        Me.comGender = New System.Windows.Forms.ComboBox
        Me.txtFatherName = New System.Windows.Forms.TextBox
        Me.txtSpouseName = New System.Windows.Forms.TextBox
        Me.txtSpouseTitle = New System.Windows.Forms.TextBox
        Me.txtMotherTitle = New System.Windows.Forms.TextBox
        Me.txtMotherName = New System.Windows.Forms.TextBox
        Me.lblMotherName = New System.Windows.Forms.Label
        Me.lblSpouseName = New System.Windows.Forms.Label
        Me.lblNIDNumber = New System.Windows.Forms.Label
        Me.txtNID = New System.Windows.Forms.TextBox
        Me.TIN = New System.Windows.Forms.Label
        Me.txtTIN = New System.Windows.Forms.TextBox
        Me.Occupation = New System.Windows.Forms.Label
        Me.comOccupation = New System.Windows.Forms.ComboBox
        Me.txtPrmAdd = New System.Windows.Forms.TextBox
        Me.comPrmDist = New System.Windows.Forms.ComboBox
        Me.comPrmThana = New System.Windows.Forms.ComboBox
        Me.comPrmPost = New System.Windows.Forms.ComboBox
        Me.txtPrmPostalCode = New System.Windows.Forms.TextBox
        Me.txtPntPostalCode = New System.Windows.Forms.TextBox
        Me.comPntPost = New System.Windows.Forms.ComboBox
        Me.comPntThana = New System.Windows.Forms.ComboBox
        Me.comPntDist = New System.Windows.Forms.ComboBox
        Me.txtPntAdd = New System.Windows.Forms.TextBox
        Me.comPOBDistrict = New System.Windows.Forms.ComboBox
        Me.dpDOB = New System.Windows.Forms.DateTimePicker
        Me.lblDOB = New System.Windows.Forms.Label
        Me.lblPlaceOfBirth = New System.Windows.Forms.Label
        Me.Label15 = New System.Windows.Forms.Label
        Me.Label16 = New System.Windows.Forms.Label
        Me.lblPrmStreetAddress = New System.Windows.Forms.Label
        Me.lblPrmDistrict = New System.Windows.Forms.Label
        Me.lblPrmPoliceStation = New System.Windows.Forms.Label
        Me.lblPrmPostOffice = New System.Windows.Forms.Label
        Me.lblPrmCountry = New System.Windows.Forms.Label
        Me.Label27 = New System.Windows.Forms.Label
        Me.tbcPerson = New System.Windows.Forms.TabControl
        Me.TabPage1 = New System.Windows.Forms.TabPage
        Me.txtBirthCountry = New System.Windows.Forms.TextBox
        Me.Label39 = New System.Windows.Forms.Label
        Me.Label38 = New System.Windows.Forms.Label
        Me.Label37 = New System.Windows.Forms.Label
        Me.Label36 = New System.Windows.Forms.Label
        Me.Label35 = New System.Windows.Forms.Label
        Me.Label29 = New System.Windows.Forms.Label
        Me.Label26 = New System.Windows.Forms.Label
        Me.Label25 = New System.Windows.Forms.Label
        Me.Label24 = New System.Windows.Forms.Label
        Me.Label23 = New System.Windows.Forms.Label
        Me.Label22 = New System.Windows.Forms.Label
        Me.TabPage2 = New System.Windows.Forms.TabPage
        Me.Label48 = New System.Windows.Forms.Label
        Me.Label47 = New System.Windows.Forms.Label
        Me.Label46 = New System.Windows.Forms.Label
        Me.Label45 = New System.Windows.Forms.Label
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.txtPntCountry = New System.Windows.Forms.TextBox
        Me.Label53 = New System.Windows.Forms.Label
        Me.Label52 = New System.Windows.Forms.Label
        Me.Label51 = New System.Windows.Forms.Label
        Me.Label50 = New System.Windows.Forms.Label
        Me.Label49 = New System.Windows.Forms.Label
        Me.lblPntStreetAddress = New System.Windows.Forms.Label
        Me.lblPntCountry = New System.Windows.Forms.Label
        Me.lblPntPoliceStation = New System.Windows.Forms.Label
        Me.lblPntPostOffice = New System.Windows.Forms.Label
        Me.lblPntDistrict = New System.Windows.Forms.Label
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.txtPrmCountry = New System.Windows.Forms.TextBox
        Me.Label44 = New System.Windows.Forms.Label
        Me.Label43 = New System.Windows.Forms.Label
        Me.Label42 = New System.Windows.Forms.Label
        Me.Label41 = New System.Windows.Forms.Label
        Me.Label40 = New System.Windows.Forms.Label
        Me.Label28 = New System.Windows.Forms.Label
        Me.txtEmailAddress = New System.Windows.Forms.TextBox
        Me.txtPhoneNo = New System.Windows.Forms.TextBox
        Me.txtFax = New System.Windows.Forms.TextBox
        Me.lblPhoneNo = New System.Windows.Forms.Label
        Me.lblCellNo = New System.Windows.Forms.Label
        Me.lblFaxNo = New System.Windows.Forms.Label
        Me.txtCellNo = New System.Windows.Forms.TextBox
        Me.lblEmail = New System.Windows.Forms.Label
        Me.TabPage3 = New System.Windows.Forms.TabPage
        Me.cmdEditRow = New System.Windows.Forms.Button
        Me.Label62 = New System.Windows.Forms.Label
        Me.Label61 = New System.Windows.Forms.Label
        Me.Label60 = New System.Windows.Forms.Label
        Me.Label59 = New System.Windows.Forms.Label
        Me.cmdDeleteRow = New System.Windows.Forms.Button
        Me.dgvDocList = New System.Windows.Forms.DataGridView
        Me.cmdAddtoGrid = New System.Windows.Forms.Button
        Me.lblIssueCountry = New System.Windows.Forms.Label
        Me.lblDate = New System.Windows.Forms.Label
        Me.lblIssueOrg = New System.Windows.Forms.Label
        Me.lblDocNumber = New System.Windows.Forms.Label
        Me.lblDocType = New System.Windows.Forms.Label
        Me.comIssuingCountry = New System.Windows.Forms.ComboBox
        Me.txtIssueDate = New System.Windows.Forms.TextBox
        Me.dpIssueDate = New System.Windows.Forms.DateTimePicker
        Me.comIssueOrg = New System.Windows.Forms.ComboBox
        Me.txtDocNumber = New System.Windows.Forms.TextBox
        Me.comDocType = New System.Windows.Forms.ComboBox
        Me.cmdEdit = New System.Windows.Forms.Button
        Me.cmdAdd = New System.Windows.Forms.Button
        Me.cmdDelete = New System.Windows.Forms.Button
        Me.txtDOB = New System.Windows.Forms.TextBox
        CType(Me.dgvSearchResult, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.tbcPerson.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.TabPage2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.TabPage3.SuspendLayout()
        CType(Me.dgvDocList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(524, 469)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(90, 26)
        Me.cmdClose.TabIndex = 42
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'dgvSearchResult
        '
        Me.dgvSearchResult.AllowUserToAddRows = False
        Me.dgvSearchResult.AllowUserToDeleteRows = False
        Me.dgvSearchResult.AllowUserToResizeRows = False
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        Me.dgvSearchResult.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvSearchResult.ColumnHeadersHeight = 26
        Me.dgvSearchResult.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvSearchResult.Location = New System.Drawing.Point(13, 14)
        Me.dgvSearchResult.Name = "dgvSearchResult"
        Me.dgvSearchResult.ReadOnly = True
        Me.dgvSearchResult.RowHeadersWidth = 25
        Me.dgvSearchResult.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.dgvSearchResult.RowTemplate.Height = 18
        Me.dgvSearchResult.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvSearchResult.Size = New System.Drawing.Size(438, 152)
        Me.dgvSearchResult.TabIndex = 6
        Me.dgvSearchResult.TabStop = False
        '
        'rbtClientName
        '
        Me.rbtClientName.AutoSize = True
        Me.rbtClientName.Location = New System.Drawing.Point(15, 39)
        Me.rbtClientName.Name = "rbtClientName"
        Me.rbtClientName.Size = New System.Drawing.Size(82, 17)
        Me.rbtClientName.TabIndex = 7
        Me.rbtClientName.Text = "Client Name"
        Me.rbtClientName.UseVisualStyleBackColor = True
        '
        'rbtNationalID
        '
        Me.rbtNationalID.AutoSize = True
        Me.rbtNationalID.Location = New System.Drawing.Point(15, 81)
        Me.rbtNationalID.Name = "rbtNationalID"
        Me.rbtNationalID.Size = New System.Drawing.Size(78, 17)
        Me.rbtNationalID.TabIndex = 8
        Me.rbtNationalID.Text = "National ID"
        Me.rbtNationalID.UseVisualStyleBackColor = True
        '
        'rbtTIN
        '
        Me.rbtTIN.AutoSize = True
        Me.rbtTIN.Location = New System.Drawing.Point(15, 102)
        Me.rbtTIN.Name = "rbtTIN"
        Me.rbtTIN.Size = New System.Drawing.Size(43, 17)
        Me.rbtTIN.TabIndex = 9
        Me.rbtTIN.Text = "TIN"
        Me.rbtTIN.UseVisualStyleBackColor = True
        '
        'rbtClientID
        '
        Me.rbtClientID.AutoSize = True
        Me.rbtClientID.Checked = True
        Me.rbtClientID.Location = New System.Drawing.Point(15, 18)
        Me.rbtClientID.Name = "rbtClientID"
        Me.rbtClientID.Size = New System.Drawing.Size(65, 17)
        Me.rbtClientID.TabIndex = 0
        Me.rbtClientID.TabStop = True
        Me.rbtClientID.Text = "Client ID"
        Me.rbtClientID.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.rbtLoanRefNo)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtSearch)
        Me.GroupBox1.Controls.Add(Me.rbtClientID)
        Me.GroupBox1.Controls.Add(Me.rbtTIN)
        Me.GroupBox1.Controls.Add(Me.rbtNationalID)
        Me.GroupBox1.Controls.Add(Me.rbtClientName)
        Me.GroupBox1.Location = New System.Drawing.Point(469, 9)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(164, 157)
        Me.GroupBox1.TabIndex = 11
        Me.GroupBox1.TabStop = False
        '
        'rbtLoanRefNo
        '
        Me.rbtLoanRefNo.AutoSize = True
        Me.rbtLoanRefNo.Location = New System.Drawing.Point(15, 60)
        Me.rbtLoanRefNo.Name = "rbtLoanRefNo"
        Me.rbtLoanRefNo.Size = New System.Drawing.Size(92, 17)
        Me.rbtLoanRefNo.TabIndex = 13
        Me.rbtLoanRefNo.Text = "Loan Ref. No."
        Me.rbtLoanRefNo.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ForeColor = System.Drawing.SystemColors.Highlight
        Me.Label1.Location = New System.Drawing.Point(12, 1)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(75, 13)
        Me.Label1.TabIndex = 12
        Me.Label1.Text = "Serach Option"
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(15, 126)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(136, 20)
        Me.txtSearch.TabIndex = 0
        Me.txtSearch.TabStop = False
        '
        'txtPersonalID
        '
        Me.txtPersonalID.BackColor = System.Drawing.SystemColors.Window
        Me.txtPersonalID.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPersonalID.Location = New System.Drawing.Point(526, 175)
        Me.txtPersonalID.Name = "txtPersonalID"
        Me.txtPersonalID.ReadOnly = True
        Me.txtPersonalID.Size = New System.Drawing.Size(94, 20)
        Me.txtPersonalID.TabIndex = 12
        Me.txtPersonalID.TabStop = False
        Me.txtPersonalID.Text = "[Auto]"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(466, 178)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(56, 13)
        Me.Label2.TabIndex = 13
        Me.Label2.Text = "Client ⁯ID  :"
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.Location = New System.Drawing.Point(17, 20)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(64, 13)
        Me.lblName.TabIndex = 14
        Me.lblName.Text = "Client Name"
        '
        'txtName
        '
        Me.txtName.BackColor = System.Drawing.SystemColors.Window
        Me.txtName.Location = New System.Drawing.Point(180, 17)
        Me.txtName.Name = "txtName"
        Me.txtName.ReadOnly = True
        Me.txtName.Size = New System.Drawing.Size(133, 20)
        Me.txtName.TabIndex = 3
        Me.txtName.Text = "[Name]"
        '
        'txtTitle
        '
        Me.txtTitle.BackColor = System.Drawing.SystemColors.Window
        Me.txtTitle.ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtTitle.Location = New System.Drawing.Point(126, 17)
        Me.txtTitle.Name = "txtTitle"
        Me.txtTitle.ReadOnly = True
        Me.txtTitle.Size = New System.Drawing.Size(54, 20)
        Me.txtTitle.TabIndex = 2
        Me.txtTitle.Text = "[Title]"
        '
        'lblFatherName
        '
        Me.lblFatherName.AutoSize = True
        Me.lblFatherName.Location = New System.Drawing.Point(17, 54)
        Me.lblFatherName.Name = "lblFatherName"
        Me.lblFatherName.Size = New System.Drawing.Size(75, 13)
        Me.lblFatherName.TabIndex = 18
        Me.lblFatherName.Text = "Father's Name"
        '
        'txtFatherTitle
        '
        Me.txtFatherTitle.BackColor = System.Drawing.SystemColors.Window
        Me.txtFatherTitle.Location = New System.Drawing.Point(126, 51)
        Me.txtFatherTitle.Name = "txtFatherTitle"
        Me.txtFatherTitle.ReadOnly = True
        Me.txtFatherTitle.Size = New System.Drawing.Size(54, 20)
        Me.txtFatherTitle.TabIndex = 4
        Me.txtFatherTitle.Text = "[Title]"
        '
        'lblGender
        '
        Me.lblGender.AutoSize = True
        Me.lblGender.Location = New System.Drawing.Point(343, 80)
        Me.lblGender.Name = "lblGender"
        Me.lblGender.Size = New System.Drawing.Size(42, 13)
        Me.lblGender.TabIndex = 20
        Me.lblGender.Text = "Gender"
        '
        'comGender
        '
        Me.comGender.FormattingEnabled = True
        Me.comGender.Items.AddRange(New Object() {"M", "F"})
        Me.comGender.Location = New System.Drawing.Point(438, 76)
        Me.comGender.Name = "comGender"
        Me.comGender.Size = New System.Drawing.Size(38, 21)
        Me.comGender.TabIndex = 11
        '
        'txtFatherName
        '
        Me.txtFatherName.BackColor = System.Drawing.SystemColors.Window
        Me.txtFatherName.Location = New System.Drawing.Point(180, 51)
        Me.txtFatherName.Name = "txtFatherName"
        Me.txtFatherName.ReadOnly = True
        Me.txtFatherName.Size = New System.Drawing.Size(133, 20)
        Me.txtFatherName.TabIndex = 5
        Me.txtFatherName.Text = "[Name]"
        '
        'txtSpouseName
        '
        Me.txtSpouseName.BackColor = System.Drawing.SystemColors.Window
        Me.txtSpouseName.Location = New System.Drawing.Point(180, 103)
        Me.txtSpouseName.Name = "txtSpouseName"
        Me.txtSpouseName.ReadOnly = True
        Me.txtSpouseName.Size = New System.Drawing.Size(133, 20)
        Me.txtSpouseName.TabIndex = 9
        Me.txtSpouseName.Text = "[Name]"
        '
        'txtSpouseTitle
        '
        Me.txtSpouseTitle.BackColor = System.Drawing.SystemColors.Window
        Me.txtSpouseTitle.Location = New System.Drawing.Point(126, 103)
        Me.txtSpouseTitle.Name = "txtSpouseTitle"
        Me.txtSpouseTitle.ReadOnly = True
        Me.txtSpouseTitle.Size = New System.Drawing.Size(54, 20)
        Me.txtSpouseTitle.TabIndex = 8
        Me.txtSpouseTitle.Text = "[Title]"
        '
        'txtMotherTitle
        '
        Me.txtMotherTitle.BackColor = System.Drawing.SystemColors.Window
        Me.txtMotherTitle.Location = New System.Drawing.Point(126, 77)
        Me.txtMotherTitle.Name = "txtMotherTitle"
        Me.txtMotherTitle.ReadOnly = True
        Me.txtMotherTitle.Size = New System.Drawing.Size(54, 20)
        Me.txtMotherTitle.TabIndex = 6
        Me.txtMotherTitle.Text = "[Title]"
        '
        'txtMotherName
        '
        Me.txtMotherName.BackColor = System.Drawing.SystemColors.Window
        Me.txtMotherName.Location = New System.Drawing.Point(180, 77)
        Me.txtMotherName.Name = "txtMotherName"
        Me.txtMotherName.ReadOnly = True
        Me.txtMotherName.Size = New System.Drawing.Size(133, 20)
        Me.txtMotherName.TabIndex = 7
        Me.txtMotherName.Text = "[Name]"
        '
        'lblMotherName
        '
        Me.lblMotherName.AutoSize = True
        Me.lblMotherName.Location = New System.Drawing.Point(17, 80)
        Me.lblMotherName.Name = "lblMotherName"
        Me.lblMotherName.Size = New System.Drawing.Size(78, 13)
        Me.lblMotherName.TabIndex = 26
        Me.lblMotherName.Text = "Mother's Name"
        '
        'lblSpouseName
        '
        Me.lblSpouseName.AutoSize = True
        Me.lblSpouseName.Location = New System.Drawing.Point(17, 106)
        Me.lblSpouseName.Name = "lblSpouseName"
        Me.lblSpouseName.Size = New System.Drawing.Size(81, 13)
        Me.lblSpouseName.TabIndex = 27
        Me.lblSpouseName.Text = "Spouse's Name"
        '
        'lblNIDNumber
        '
        Me.lblNIDNumber.AutoSize = True
        Me.lblNIDNumber.Location = New System.Drawing.Point(343, 183)
        Me.lblNIDNumber.Name = "lblNIDNumber"
        Me.lblNIDNumber.Size = New System.Drawing.Size(66, 13)
        Me.lblNIDNumber.TabIndex = 28
        Me.lblNIDNumber.Text = "NID Number"
        '
        'txtNID
        '
        Me.txtNID.BackColor = System.Drawing.SystemColors.Window
        Me.txtNID.Location = New System.Drawing.Point(438, 180)
        Me.txtNID.Name = "txtNID"
        Me.txtNID.ReadOnly = True
        Me.txtNID.Size = New System.Drawing.Size(158, 20)
        Me.txtNID.TabIndex = 15
        '
        'TIN
        '
        Me.TIN.AutoSize = True
        Me.TIN.Location = New System.Drawing.Point(343, 208)
        Me.TIN.Name = "TIN"
        Me.TIN.Size = New System.Drawing.Size(25, 13)
        Me.TIN.TabIndex = 30
        Me.TIN.Text = "TIN"
        '
        'txtTIN
        '
        Me.txtTIN.BackColor = System.Drawing.SystemColors.Window
        Me.txtTIN.Location = New System.Drawing.Point(438, 205)
        Me.txtTIN.Name = "txtTIN"
        Me.txtTIN.ReadOnly = True
        Me.txtTIN.Size = New System.Drawing.Size(158, 20)
        Me.txtTIN.TabIndex = 16
        '
        'Occupation
        '
        Me.Occupation.AutoSize = True
        Me.Occupation.Location = New System.Drawing.Point(343, 157)
        Me.Occupation.Name = "Occupation"
        Me.Occupation.Size = New System.Drawing.Size(62, 13)
        Me.Occupation.TabIndex = 32
        Me.Occupation.Text = "Occupation"
        '
        'comOccupation
        '
        Me.comOccupation.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.comOccupation.FormattingEnabled = True
        Me.comOccupation.Location = New System.Drawing.Point(438, 154)
        Me.comOccupation.Margin = New System.Windows.Forms.Padding(0)
        Me.comOccupation.Name = "comOccupation"
        Me.comOccupation.Size = New System.Drawing.Size(158, 21)
        Me.comOccupation.TabIndex = 14
        '
        'txtPrmAdd
        '
        Me.txtPrmAdd.BackColor = System.Drawing.SystemColors.Window
        Me.txtPrmAdd.Location = New System.Drawing.Point(107, 20)
        Me.txtPrmAdd.Multiline = True
        Me.txtPrmAdd.Name = "txtPrmAdd"
        Me.txtPrmAdd.ReadOnly = True
        Me.txtPrmAdd.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtPrmAdd.Size = New System.Drawing.Size(159, 34)
        Me.txtPrmAdd.TabIndex = 17
        '
        'comPrmDist
        '
        Me.comPrmDist.FormattingEnabled = True
        Me.comPrmDist.Location = New System.Drawing.Point(107, 57)
        Me.comPrmDist.Name = "comPrmDist"
        Me.comPrmDist.Size = New System.Drawing.Size(159, 21)
        Me.comPrmDist.TabIndex = 18
        '
        'comPrmThana
        '
        Me.comPrmThana.FormattingEnabled = True
        Me.comPrmThana.Location = New System.Drawing.Point(107, 81)
        Me.comPrmThana.Name = "comPrmThana"
        Me.comPrmThana.Size = New System.Drawing.Size(159, 21)
        Me.comPrmThana.TabIndex = 19
        '
        'comPrmPost
        '
        Me.comPrmPost.FormattingEnabled = True
        Me.comPrmPost.Location = New System.Drawing.Point(107, 105)
        Me.comPrmPost.Name = "comPrmPost"
        Me.comPrmPost.Size = New System.Drawing.Size(99, 21)
        Me.comPrmPost.TabIndex = 20
        '
        'txtPrmPostalCode
        '
        Me.txtPrmPostalCode.BackColor = System.Drawing.SystemColors.Window
        Me.txtPrmPostalCode.Location = New System.Drawing.Point(213, 105)
        Me.txtPrmPostalCode.Name = "txtPrmPostalCode"
        Me.txtPrmPostalCode.ReadOnly = True
        Me.txtPrmPostalCode.Size = New System.Drawing.Size(55, 20)
        Me.txtPrmPostalCode.TabIndex = 0
        '
        'txtPntPostalCode
        '
        Me.txtPntPostalCode.BackColor = System.Drawing.SystemColors.Window
        Me.txtPntPostalCode.Location = New System.Drawing.Point(211, 105)
        Me.txtPntPostalCode.Name = "txtPntPostalCode"
        Me.txtPntPostalCode.ReadOnly = True
        Me.txtPntPostalCode.Size = New System.Drawing.Size(55, 20)
        Me.txtPntPostalCode.TabIndex = 0
        Me.txtPntPostalCode.TabStop = False
        '
        'comPntPost
        '
        Me.comPntPost.FormattingEnabled = True
        Me.comPntPost.Location = New System.Drawing.Point(106, 105)
        Me.comPntPost.Name = "comPntPost"
        Me.comPntPost.Size = New System.Drawing.Size(99, 21)
        Me.comPntPost.TabIndex = 24
        '
        'comPntThana
        '
        Me.comPntThana.FormattingEnabled = True
        Me.comPntThana.Location = New System.Drawing.Point(106, 81)
        Me.comPntThana.Name = "comPntThana"
        Me.comPntThana.Size = New System.Drawing.Size(160, 21)
        Me.comPntThana.TabIndex = 23
        '
        'comPntDist
        '
        Me.comPntDist.FormattingEnabled = True
        Me.comPntDist.Location = New System.Drawing.Point(106, 57)
        Me.comPntDist.Name = "comPntDist"
        Me.comPntDist.Size = New System.Drawing.Size(160, 21)
        Me.comPntDist.TabIndex = 22
        '
        'txtPntAdd
        '
        Me.txtPntAdd.BackColor = System.Drawing.SystemColors.Window
        Me.txtPntAdd.Location = New System.Drawing.Point(106, 20)
        Me.txtPntAdd.Multiline = True
        Me.txtPntAdd.Name = "txtPntAdd"
        Me.txtPntAdd.ReadOnly = True
        Me.txtPntAdd.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtPntAdd.Size = New System.Drawing.Size(160, 34)
        Me.txtPntAdd.TabIndex = 21
        '
        'comPOBDistrict
        '
        Me.comPOBDistrict.FormattingEnabled = True
        Me.comPOBDistrict.Location = New System.Drawing.Point(438, 102)
        Me.comPOBDistrict.Name = "comPOBDistrict"
        Me.comPOBDistrict.Size = New System.Drawing.Size(158, 21)
        Me.comPOBDistrict.TabIndex = 12
        '
        'dpDOB
        '
        Me.dpDOB.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dpDOB.Location = New System.Drawing.Point(438, 47)
        Me.dpDOB.Name = "dpDOB"
        Me.dpDOB.Size = New System.Drawing.Size(93, 20)
        Me.dpDOB.TabIndex = 10
        '
        'lblDOB
        '
        Me.lblDOB.AutoSize = True
        Me.lblDOB.Location = New System.Drawing.Point(343, 54)
        Me.lblDOB.Name = "lblDOB"
        Me.lblDOB.Size = New System.Drawing.Size(54, 13)
        Me.lblDOB.TabIndex = 59
        Me.lblDOB.Text = "Birth Date"
        '
        'lblPlaceOfBirth
        '
        Me.lblPlaceOfBirth.AutoSize = True
        Me.lblPlaceOfBirth.Location = New System.Drawing.Point(343, 106)
        Me.lblPlaceOfBirth.Name = "lblPlaceOfBirth"
        Me.lblPlaceOfBirth.Size = New System.Drawing.Size(58, 13)
        Me.lblPlaceOfBirth.TabIndex = 60
        Me.lblPlaceOfBirth.Text = "Birth Place"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(343, 131)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(67, 13)
        Me.Label15.TabIndex = 61
        Me.Label15.Text = "Birth Country"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.ForeColor = System.Drawing.SystemColors.Highlight
        Me.Label16.Location = New System.Drawing.Point(22, 16)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(0, 13)
        Me.Label16.TabIndex = 64
        '
        'lblPrmStreetAddress
        '
        Me.lblPrmStreetAddress.AutoSize = True
        Me.lblPrmStreetAddress.Location = New System.Drawing.Point(11, 23)
        Me.lblPrmStreetAddress.Name = "lblPrmStreetAddress"
        Me.lblPrmStreetAddress.Size = New System.Drawing.Size(45, 13)
        Me.lblPrmStreetAddress.TabIndex = 65
        Me.lblPrmStreetAddress.Text = "Address"
        '
        'lblPrmDistrict
        '
        Me.lblPrmDistrict.AutoSize = True
        Me.lblPrmDistrict.Location = New System.Drawing.Point(11, 60)
        Me.lblPrmDistrict.Name = "lblPrmDistrict"
        Me.lblPrmDistrict.Size = New System.Drawing.Size(39, 13)
        Me.lblPrmDistrict.TabIndex = 66
        Me.lblPrmDistrict.Text = "District"
        '
        'lblPrmPoliceStation
        '
        Me.lblPrmPoliceStation.AutoSize = True
        Me.lblPrmPoliceStation.Location = New System.Drawing.Point(11, 84)
        Me.lblPrmPoliceStation.Name = "lblPrmPoliceStation"
        Me.lblPrmPoliceStation.Size = New System.Drawing.Size(58, 13)
        Me.lblPrmPoliceStation.TabIndex = 67
        Me.lblPrmPoliceStation.Text = "UZ/Thana"
        '
        'lblPrmPostOffice
        '
        Me.lblPrmPostOffice.AutoSize = True
        Me.lblPrmPostOffice.Location = New System.Drawing.Point(11, 109)
        Me.lblPrmPostOffice.Name = "lblPrmPostOffice"
        Me.lblPrmPostOffice.Size = New System.Drawing.Size(59, 13)
        Me.lblPrmPostOffice.TabIndex = 68
        Me.lblPrmPostOffice.Text = "Post Office"
        '
        'lblPrmCountry
        '
        Me.lblPrmCountry.AutoSize = True
        Me.lblPrmCountry.Location = New System.Drawing.Point(11, 132)
        Me.lblPrmCountry.Name = "lblPrmCountry"
        Me.lblPrmCountry.Size = New System.Drawing.Size(43, 13)
        Me.lblPrmCountry.TabIndex = 69
        Me.lblPrmCountry.Text = "Country"
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.ForeColor = System.Drawing.SystemColors.Highlight
        Me.Label27.Location = New System.Drawing.Point(11, -1)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(84, 13)
        Me.Label27.TabIndex = 76
        Me.Label27.Text = "Present Address"
        '
        'tbcPerson
        '
        Me.tbcPerson.Controls.Add(Me.TabPage1)
        Me.tbcPerson.Controls.Add(Me.TabPage2)
        Me.tbcPerson.Controls.Add(Me.TabPage3)
        Me.tbcPerson.Location = New System.Drawing.Point(12, 183)
        Me.tbcPerson.Name = "tbcPerson"
        Me.tbcPerson.SelectedIndex = 0
        Me.tbcPerson.Size = New System.Drawing.Size(624, 272)
        Me.tbcPerson.TabIndex = 77
        Me.tbcPerson.TabStop = False
        '
        'TabPage1
        '
        Me.TabPage1.BackColor = System.Drawing.SystemColors.Window
        Me.TabPage1.Controls.Add(Me.txtBirthCountry)
        Me.TabPage1.Controls.Add(Me.Label39)
        Me.TabPage1.Controls.Add(Me.Label38)
        Me.TabPage1.Controls.Add(Me.Label37)
        Me.TabPage1.Controls.Add(Me.Label36)
        Me.TabPage1.Controls.Add(Me.Label35)
        Me.TabPage1.Controls.Add(Me.Label29)
        Me.TabPage1.Controls.Add(Me.Label26)
        Me.TabPage1.Controls.Add(Me.Label25)
        Me.TabPage1.Controls.Add(Me.Label24)
        Me.TabPage1.Controls.Add(Me.Label23)
        Me.TabPage1.Controls.Add(Me.Label22)
        Me.TabPage1.Controls.Add(Me.lblName)
        Me.TabPage1.Controls.Add(Me.txtName)
        Me.TabPage1.Controls.Add(Me.txtTitle)
        Me.TabPage1.Controls.Add(Me.lblFatherName)
        Me.TabPage1.Controls.Add(Me.txtFatherTitle)
        Me.TabPage1.Controls.Add(Me.txtFatherName)
        Me.TabPage1.Controls.Add(Me.txtMotherName)
        Me.TabPage1.Controls.Add(Me.txtMotherTitle)
        Me.TabPage1.Controls.Add(Me.txtSpouseTitle)
        Me.TabPage1.Controls.Add(Me.comPOBDistrict)
        Me.TabPage1.Controls.Add(Me.txtSpouseName)
        Me.TabPage1.Controls.Add(Me.lblMotherName)
        Me.TabPage1.Controls.Add(Me.lblSpouseName)
        Me.TabPage1.Controls.Add(Me.Label15)
        Me.TabPage1.Controls.Add(Me.lblNIDNumber)
        Me.TabPage1.Controls.Add(Me.txtNID)
        Me.TabPage1.Controls.Add(Me.lblPlaceOfBirth)
        Me.TabPage1.Controls.Add(Me.TIN)
        Me.TabPage1.Controls.Add(Me.txtTIN)
        Me.TabPage1.Controls.Add(Me.Occupation)
        Me.TabPage1.Controls.Add(Me.lblDOB)
        Me.TabPage1.Controls.Add(Me.comOccupation)
        Me.TabPage1.Controls.Add(Me.dpDOB)
        Me.TabPage1.Controls.Add(Me.lblGender)
        Me.TabPage1.Controls.Add(Me.comGender)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(616, 246)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "General Info"
        '
        'txtBirthCountry
        '
        Me.txtBirthCountry.BackColor = System.Drawing.SystemColors.Window
        Me.txtBirthCountry.Location = New System.Drawing.Point(438, 129)
        Me.txtBirthCountry.Name = "txtBirthCountry"
        Me.txtBirthCountry.ReadOnly = True
        Me.txtBirthCountry.Size = New System.Drawing.Size(158, 20)
        Me.txtBirthCountry.TabIndex = 13
        '
        'Label39
        '
        Me.Label39.AutoSize = True
        Me.Label39.Location = New System.Drawing.Point(422, 208)
        Me.Label39.Name = "Label39"
        Me.Label39.Size = New System.Drawing.Size(10, 13)
        Me.Label39.TabIndex = 73
        Me.Label39.Text = ":"
        '
        'Label38
        '
        Me.Label38.AutoSize = True
        Me.Label38.Location = New System.Drawing.Point(422, 183)
        Me.Label38.Name = "Label38"
        Me.Label38.Size = New System.Drawing.Size(10, 13)
        Me.Label38.TabIndex = 72
        Me.Label38.Text = ":"
        '
        'Label37
        '
        Me.Label37.AutoSize = True
        Me.Label37.Location = New System.Drawing.Point(422, 157)
        Me.Label37.Name = "Label37"
        Me.Label37.Size = New System.Drawing.Size(10, 13)
        Me.Label37.TabIndex = 71
        Me.Label37.Text = ":"
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.Location = New System.Drawing.Point(422, 131)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(10, 13)
        Me.Label36.TabIndex = 70
        Me.Label36.Text = ":"
        '
        'Label35
        '
        Me.Label35.AutoSize = True
        Me.Label35.Location = New System.Drawing.Point(422, 106)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(10, 13)
        Me.Label35.TabIndex = 69
        Me.Label35.Text = ":"
        '
        'Label29
        '
        Me.Label29.AutoSize = True
        Me.Label29.Location = New System.Drawing.Point(422, 80)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(10, 13)
        Me.Label29.TabIndex = 68
        Me.Label29.Text = ":"
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Location = New System.Drawing.Point(422, 54)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(10, 13)
        Me.Label26.TabIndex = 67
        Me.Label26.Text = ":"
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Location = New System.Drawing.Point(110, 106)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(10, 13)
        Me.Label25.TabIndex = 66
        Me.Label25.Text = ":"
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Location = New System.Drawing.Point(110, 80)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(10, 13)
        Me.Label24.TabIndex = 65
        Me.Label24.Text = ":"
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Location = New System.Drawing.Point(110, 54)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(10, 13)
        Me.Label23.TabIndex = 64
        Me.Label23.Text = ":"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Location = New System.Drawing.Point(110, 20)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(10, 13)
        Me.Label22.TabIndex = 63
        Me.Label22.Text = ":"
        '
        'TabPage2
        '
        Me.TabPage2.BackColor = System.Drawing.SystemColors.Window
        Me.TabPage2.Controls.Add(Me.Label48)
        Me.TabPage2.Controls.Add(Me.Label47)
        Me.TabPage2.Controls.Add(Me.Label46)
        Me.TabPage2.Controls.Add(Me.Label45)
        Me.TabPage2.Controls.Add(Me.GroupBox3)
        Me.TabPage2.Controls.Add(Me.GroupBox2)
        Me.TabPage2.Controls.Add(Me.txtEmailAddress)
        Me.TabPage2.Controls.Add(Me.txtPhoneNo)
        Me.TabPage2.Controls.Add(Me.txtFax)
        Me.TabPage2.Controls.Add(Me.lblPhoneNo)
        Me.TabPage2.Controls.Add(Me.lblCellNo)
        Me.TabPage2.Controls.Add(Me.lblFaxNo)
        Me.TabPage2.Controls.Add(Me.txtCellNo)
        Me.TabPage2.Controls.Add(Me.lblEmail)
        Me.TabPage2.Controls.Add(Me.Label16)
        Me.TabPage2.Location = New System.Drawing.Point(4, 22)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(616, 246)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Contact"
        '
        'Label48
        '
        Me.Label48.AutoSize = True
        Me.Label48.Location = New System.Drawing.Point(406, 186)
        Me.Label48.Name = "Label48"
        Me.Label48.Size = New System.Drawing.Size(10, 13)
        Me.Label48.TabIndex = 94
        Me.Label48.Text = ":"
        '
        'Label47
        '
        Me.Label47.AutoSize = True
        Me.Label47.Location = New System.Drawing.Point(406, 212)
        Me.Label47.Name = "Label47"
        Me.Label47.Size = New System.Drawing.Size(10, 13)
        Me.Label47.TabIndex = 93
        Me.Label47.Text = ":"
        '
        'Label46
        '
        Me.Label46.AutoSize = True
        Me.Label46.Location = New System.Drawing.Point(108, 212)
        Me.Label46.Name = "Label46"
        Me.Label46.Size = New System.Drawing.Size(10, 13)
        Me.Label46.TabIndex = 92
        Me.Label46.Text = ":"
        '
        'Label45
        '
        Me.Label45.AutoSize = True
        Me.Label45.Location = New System.Drawing.Point(108, 186)
        Me.Label45.Name = "Label45"
        Me.Label45.Size = New System.Drawing.Size(10, 13)
        Me.Label45.TabIndex = 91
        Me.Label45.Text = ":"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.txtPntCountry)
        Me.GroupBox3.Controls.Add(Me.Label53)
        Me.GroupBox3.Controls.Add(Me.Label52)
        Me.GroupBox3.Controls.Add(Me.Label51)
        Me.GroupBox3.Controls.Add(Me.Label50)
        Me.GroupBox3.Controls.Add(Me.Label49)
        Me.GroupBox3.Controls.Add(Me.lblPntStreetAddress)
        Me.GroupBox3.Controls.Add(Me.lblPntCountry)
        Me.GroupBox3.Controls.Add(Me.lblPntPoliceStation)
        Me.GroupBox3.Controls.Add(Me.lblPntPostOffice)
        Me.GroupBox3.Controls.Add(Me.lblPntDistrict)
        Me.GroupBox3.Controls.Add(Me.Label27)
        Me.GroupBox3.Controls.Add(Me.txtPntAdd)
        Me.GroupBox3.Controls.Add(Me.comPntDist)
        Me.GroupBox3.Controls.Add(Me.comPntThana)
        Me.GroupBox3.Controls.Add(Me.comPntPost)
        Me.GroupBox3.Controls.Add(Me.txtPntPostalCode)
        Me.GroupBox3.Location = New System.Drawing.Point(316, 12)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(283, 165)
        Me.GroupBox3.TabIndex = 87
        Me.GroupBox3.TabStop = False
        '
        'txtPntCountry
        '
        Me.txtPntCountry.BackColor = System.Drawing.SystemColors.Window
        Me.txtPntCountry.Location = New System.Drawing.Point(106, 129)
        Me.txtPntCountry.Name = "txtPntCountry"
        Me.txtPntCountry.ReadOnly = True
        Me.txtPntCountry.Size = New System.Drawing.Size(160, 20)
        Me.txtPntCountry.TabIndex = 0
        Me.txtPntCountry.TabStop = False
        '
        'Label53
        '
        Me.Label53.AutoSize = True
        Me.Label53.Location = New System.Drawing.Point(90, 23)
        Me.Label53.Name = "Label53"
        Me.Label53.Size = New System.Drawing.Size(10, 13)
        Me.Label53.TabIndex = 99
        Me.Label53.Text = ":"
        '
        'Label52
        '
        Me.Label52.AutoSize = True
        Me.Label52.Location = New System.Drawing.Point(90, 60)
        Me.Label52.Name = "Label52"
        Me.Label52.Size = New System.Drawing.Size(10, 13)
        Me.Label52.TabIndex = 98
        Me.Label52.Text = ":"
        '
        'Label51
        '
        Me.Label51.AutoSize = True
        Me.Label51.Location = New System.Drawing.Point(90, 84)
        Me.Label51.Name = "Label51"
        Me.Label51.Size = New System.Drawing.Size(10, 13)
        Me.Label51.TabIndex = 97
        Me.Label51.Text = ":"
        '
        'Label50
        '
        Me.Label50.AutoSize = True
        Me.Label50.Location = New System.Drawing.Point(90, 108)
        Me.Label50.Name = "Label50"
        Me.Label50.Size = New System.Drawing.Size(10, 13)
        Me.Label50.TabIndex = 96
        Me.Label50.Text = ":"
        '
        'Label49
        '
        Me.Label49.AutoSize = True
        Me.Label49.Location = New System.Drawing.Point(90, 132)
        Me.Label49.Name = "Label49"
        Me.Label49.Size = New System.Drawing.Size(10, 13)
        Me.Label49.TabIndex = 95
        Me.Label49.Text = ":"
        '
        'lblPntStreetAddress
        '
        Me.lblPntStreetAddress.AutoSize = True
        Me.lblPntStreetAddress.ForeColor = System.Drawing.Color.Black
        Me.lblPntStreetAddress.Location = New System.Drawing.Point(11, 23)
        Me.lblPntStreetAddress.Name = "lblPntStreetAddress"
        Me.lblPntStreetAddress.Size = New System.Drawing.Size(45, 13)
        Me.lblPntStreetAddress.TabIndex = 65
        Me.lblPntStreetAddress.Text = "Address"
        '
        'lblPntCountry
        '
        Me.lblPntCountry.AutoSize = True
        Me.lblPntCountry.Location = New System.Drawing.Point(11, 132)
        Me.lblPntCountry.Name = "lblPntCountry"
        Me.lblPntCountry.Size = New System.Drawing.Size(43, 13)
        Me.lblPntCountry.TabIndex = 69
        Me.lblPntCountry.Text = "Country"
        '
        'lblPntPoliceStation
        '
        Me.lblPntPoliceStation.AutoSize = True
        Me.lblPntPoliceStation.Location = New System.Drawing.Point(11, 84)
        Me.lblPntPoliceStation.Name = "lblPntPoliceStation"
        Me.lblPntPoliceStation.Size = New System.Drawing.Size(58, 13)
        Me.lblPntPoliceStation.TabIndex = 67
        Me.lblPntPoliceStation.Text = "UZ/Thana"
        '
        'lblPntPostOffice
        '
        Me.lblPntPostOffice.AutoSize = True
        Me.lblPntPostOffice.Location = New System.Drawing.Point(11, 109)
        Me.lblPntPostOffice.Name = "lblPntPostOffice"
        Me.lblPntPostOffice.Size = New System.Drawing.Size(59, 13)
        Me.lblPntPostOffice.TabIndex = 68
        Me.lblPntPostOffice.Text = "Post Office"
        '
        'lblPntDistrict
        '
        Me.lblPntDistrict.AutoSize = True
        Me.lblPntDistrict.Location = New System.Drawing.Point(11, 60)
        Me.lblPntDistrict.Name = "lblPntDistrict"
        Me.lblPntDistrict.Size = New System.Drawing.Size(39, 13)
        Me.lblPntDistrict.TabIndex = 66
        Me.lblPntDistrict.Text = "District"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.txtPrmCountry)
        Me.GroupBox2.Controls.Add(Me.Label44)
        Me.GroupBox2.Controls.Add(Me.Label43)
        Me.GroupBox2.Controls.Add(Me.Label42)
        Me.GroupBox2.Controls.Add(Me.Label41)
        Me.GroupBox2.Controls.Add(Me.Label40)
        Me.GroupBox2.Controls.Add(Me.Label28)
        Me.GroupBox2.Controls.Add(Me.txtPrmAdd)
        Me.GroupBox2.Controls.Add(Me.lblPrmStreetAddress)
        Me.GroupBox2.Controls.Add(Me.comPrmDist)
        Me.GroupBox2.Controls.Add(Me.lblPrmCountry)
        Me.GroupBox2.Controls.Add(Me.lblPrmPoliceStation)
        Me.GroupBox2.Controls.Add(Me.lblPrmPostOffice)
        Me.GroupBox2.Controls.Add(Me.lblPrmDistrict)
        Me.GroupBox2.Controls.Add(Me.comPrmPost)
        Me.GroupBox2.Controls.Add(Me.comPrmThana)
        Me.GroupBox2.Controls.Add(Me.txtPrmPostalCode)
        Me.GroupBox2.Location = New System.Drawing.Point(17, 12)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(283, 165)
        Me.GroupBox2.TabIndex = 85
        Me.GroupBox2.TabStop = False
        '
        'txtPrmCountry
        '
        Me.txtPrmCountry.BackColor = System.Drawing.SystemColors.Window
        Me.txtPrmCountry.Location = New System.Drawing.Point(108, 129)
        Me.txtPrmCountry.Name = "txtPrmCountry"
        Me.txtPrmCountry.ReadOnly = True
        Me.txtPrmCountry.Size = New System.Drawing.Size(160, 20)
        Me.txtPrmCountry.TabIndex = 0
        Me.txtPrmCountry.TabStop = False
        '
        'Label44
        '
        Me.Label44.AutoSize = True
        Me.Label44.Location = New System.Drawing.Point(91, 132)
        Me.Label44.Name = "Label44"
        Me.Label44.Size = New System.Drawing.Size(10, 13)
        Me.Label44.TabIndex = 90
        Me.Label44.Text = ":"
        '
        'Label43
        '
        Me.Label43.AutoSize = True
        Me.Label43.Location = New System.Drawing.Point(91, 109)
        Me.Label43.Name = "Label43"
        Me.Label43.Size = New System.Drawing.Size(10, 13)
        Me.Label43.TabIndex = 89
        Me.Label43.Text = ":"
        '
        'Label42
        '
        Me.Label42.AutoSize = True
        Me.Label42.Location = New System.Drawing.Point(91, 84)
        Me.Label42.Name = "Label42"
        Me.Label42.Size = New System.Drawing.Size(10, 13)
        Me.Label42.TabIndex = 88
        Me.Label42.Text = ":"
        '
        'Label41
        '
        Me.Label41.AutoSize = True
        Me.Label41.Location = New System.Drawing.Point(91, 60)
        Me.Label41.Name = "Label41"
        Me.Label41.Size = New System.Drawing.Size(10, 13)
        Me.Label41.TabIndex = 87
        Me.Label41.Text = ":"
        '
        'Label40
        '
        Me.Label40.AutoSize = True
        Me.Label40.Location = New System.Drawing.Point(91, 23)
        Me.Label40.Name = "Label40"
        Me.Label40.Size = New System.Drawing.Size(10, 13)
        Me.Label40.TabIndex = 78
        Me.Label40.Text = ":"
        '
        'Label28
        '
        Me.Label28.AutoSize = True
        Me.Label28.ForeColor = System.Drawing.SystemColors.Highlight
        Me.Label28.Location = New System.Drawing.Point(11, -1)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(99, 13)
        Me.Label28.TabIndex = 86
        Me.Label28.Text = "Permanent Address"
        '
        'txtEmailAddress
        '
        Me.txtEmailAddress.BackColor = System.Drawing.SystemColors.Window
        Me.txtEmailAddress.Location = New System.Drawing.Point(422, 209)
        Me.txtEmailAddress.Name = "txtEmailAddress"
        Me.txtEmailAddress.ReadOnly = True
        Me.txtEmailAddress.Size = New System.Drawing.Size(160, 20)
        Me.txtEmailAddress.TabIndex = 28
        '
        'txtPhoneNo
        '
        Me.txtPhoneNo.BackColor = System.Drawing.SystemColors.Window
        Me.txtPhoneNo.Location = New System.Drawing.Point(124, 183)
        Me.txtPhoneNo.Name = "txtPhoneNo"
        Me.txtPhoneNo.ReadOnly = True
        Me.txtPhoneNo.Size = New System.Drawing.Size(159, 20)
        Me.txtPhoneNo.TabIndex = 25
        '
        'txtFax
        '
        Me.txtFax.BackColor = System.Drawing.SystemColors.Window
        Me.txtFax.Location = New System.Drawing.Point(422, 183)
        Me.txtFax.Name = "txtFax"
        Me.txtFax.ReadOnly = True
        Me.txtFax.Size = New System.Drawing.Size(160, 20)
        Me.txtFax.TabIndex = 27
        '
        'lblPhoneNo
        '
        Me.lblPhoneNo.AutoSize = True
        Me.lblPhoneNo.Location = New System.Drawing.Point(28, 186)
        Me.lblPhoneNo.Name = "lblPhoneNo"
        Me.lblPhoneNo.Size = New System.Drawing.Size(58, 13)
        Me.lblPhoneNo.TabIndex = 78
        Me.lblPhoneNo.Text = "Phone No."
        '
        'lblCellNo
        '
        Me.lblCellNo.AutoSize = True
        Me.lblCellNo.Location = New System.Drawing.Point(28, 212)
        Me.lblCellNo.Name = "lblCellNo"
        Me.lblCellNo.Size = New System.Drawing.Size(58, 13)
        Me.lblCellNo.TabIndex = 79
        Me.lblCellNo.Text = "Mobile No."
        '
        'lblFaxNo
        '
        Me.lblFaxNo.AutoSize = True
        Me.lblFaxNo.Location = New System.Drawing.Point(327, 186)
        Me.lblFaxNo.Name = "lblFaxNo"
        Me.lblFaxNo.Size = New System.Drawing.Size(44, 13)
        Me.lblFaxNo.TabIndex = 83
        Me.lblFaxNo.Text = "Fax No."
        '
        'txtCellNo
        '
        Me.txtCellNo.BackColor = System.Drawing.SystemColors.Window
        Me.txtCellNo.Location = New System.Drawing.Point(125, 209)
        Me.txtCellNo.Name = "txtCellNo"
        Me.txtCellNo.ReadOnly = True
        Me.txtCellNo.Size = New System.Drawing.Size(158, 20)
        Me.txtCellNo.TabIndex = 26
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Location = New System.Drawing.Point(327, 212)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(32, 13)
        Me.lblEmail.TabIndex = 82
        Me.lblEmail.Text = "Email"
        '
        'TabPage3
        '
        Me.TabPage3.Controls.Add(Me.cmdEditRow)
        Me.TabPage3.Controls.Add(Me.Label62)
        Me.TabPage3.Controls.Add(Me.Label61)
        Me.TabPage3.Controls.Add(Me.Label60)
        Me.TabPage3.Controls.Add(Me.Label59)
        Me.TabPage3.Controls.Add(Me.cmdDeleteRow)
        Me.TabPage3.Controls.Add(Me.dgvDocList)
        Me.TabPage3.Controls.Add(Me.cmdAddtoGrid)
        Me.TabPage3.Controls.Add(Me.lblIssueCountry)
        Me.TabPage3.Controls.Add(Me.lblDate)
        Me.TabPage3.Controls.Add(Me.lblIssueOrg)
        Me.TabPage3.Controls.Add(Me.lblDocNumber)
        Me.TabPage3.Controls.Add(Me.lblDocType)
        Me.TabPage3.Controls.Add(Me.comIssuingCountry)
        Me.TabPage3.Controls.Add(Me.txtIssueDate)
        Me.TabPage3.Controls.Add(Me.dpIssueDate)
        Me.TabPage3.Controls.Add(Me.comIssueOrg)
        Me.TabPage3.Controls.Add(Me.txtDocNumber)
        Me.TabPage3.Controls.Add(Me.comDocType)
        Me.TabPage3.Location = New System.Drawing.Point(4, 22)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage3.Size = New System.Drawing.Size(616, 246)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "Document"
        Me.TabPage3.UseVisualStyleBackColor = True
        '
        'cmdEditRow
        '
        Me.cmdEditRow.Location = New System.Drawing.Point(318, 98)
        Me.cmdEditRow.Name = "cmdEditRow"
        Me.cmdEditRow.Size = New System.Drawing.Size(90, 26)
        Me.cmdEditRow.TabIndex = 36
        Me.cmdEditRow.Text = "Edit Row"
        Me.cmdEditRow.UseVisualStyleBackColor = True
        '
        'Label62
        '
        Me.Label62.AutoSize = True
        Me.Label62.Location = New System.Drawing.Point(110, 101)
        Me.Label62.Name = "Label62"
        Me.Label62.Size = New System.Drawing.Size(10, 13)
        Me.Label62.TabIndex = 66
        Me.Label62.Text = ":"
        '
        'Label61
        '
        Me.Label61.AutoSize = True
        Me.Label61.Location = New System.Drawing.Point(110, 75)
        Me.Label61.Name = "Label61"
        Me.Label61.Size = New System.Drawing.Size(10, 13)
        Me.Label61.TabIndex = 65
        Me.Label61.Text = ":"
        '
        'Label60
        '
        Me.Label60.AutoSize = True
        Me.Label60.Location = New System.Drawing.Point(110, 49)
        Me.Label60.Name = "Label60"
        Me.Label60.Size = New System.Drawing.Size(10, 13)
        Me.Label60.TabIndex = 64
        Me.Label60.Text = ":"
        '
        'Label59
        '
        Me.Label59.AutoSize = True
        Me.Label59.Location = New System.Drawing.Point(110, 22)
        Me.Label59.Name = "Label59"
        Me.Label59.Size = New System.Drawing.Size(10, 13)
        Me.Label59.TabIndex = 63
        Me.Label59.Text = ":"
        '
        'cmdDeleteRow
        '
        Me.cmdDeleteRow.Location = New System.Drawing.Point(414, 98)
        Me.cmdDeleteRow.Name = "cmdDeleteRow"
        Me.cmdDeleteRow.Size = New System.Drawing.Size(90, 26)
        Me.cmdDeleteRow.TabIndex = 37
        Me.cmdDeleteRow.Text = "Delete Row"
        Me.cmdDeleteRow.UseVisualStyleBackColor = True
        '
        'dgvDocList
        '
        Me.dgvDocList.AllowUserToAddRows = False
        Me.dgvDocList.AllowUserToDeleteRows = False
        Me.dgvDocList.AllowUserToResizeRows = False
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        Me.dgvDocList.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle4
        Me.dgvDocList.ColumnHeadersHeight = 26
        Me.dgvDocList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvDocList.Location = New System.Drawing.Point(15, 137)
        Me.dgvDocList.Name = "dgvDocList"
        Me.dgvDocList.ReadOnly = True
        Me.dgvDocList.RowHeadersWidth = 25
        Me.dgvDocList.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.dgvDocList.RowTemplate.Height = 18
        Me.dgvDocList.Size = New System.Drawing.Size(585, 95)
        Me.dgvDocList.TabIndex = 61
        '
        'cmdAddtoGrid
        '
        Me.cmdAddtoGrid.Location = New System.Drawing.Point(510, 98)
        Me.cmdAddtoGrid.Name = "cmdAddtoGrid"
        Me.cmdAddtoGrid.Size = New System.Drawing.Size(90, 26)
        Me.cmdAddtoGrid.TabIndex = 38
        Me.cmdAddtoGrid.Text = "New Row"
        Me.cmdAddtoGrid.UseVisualStyleBackColor = True
        '
        'lblIssueCountry
        '
        Me.lblIssueCountry.AutoSize = True
        Me.lblIssueCountry.Location = New System.Drawing.Point(12, 101)
        Me.lblIssueCountry.Name = "lblIssueCountry"
        Me.lblIssueCountry.Size = New System.Drawing.Size(79, 13)
        Me.lblIssueCountry.TabIndex = 58
        Me.lblIssueCountry.Text = "Issuing Country"
        '
        'lblDate
        '
        Me.lblDate.AutoSize = True
        Me.lblDate.Location = New System.Drawing.Point(12, 75)
        Me.lblDate.Name = "lblDate"
        Me.lblDate.Size = New System.Drawing.Size(58, 13)
        Me.lblDate.TabIndex = 57
        Me.lblDate.Text = "Issue Date"
        '
        'lblIssueOrg
        '
        Me.lblIssueOrg.AutoSize = True
        Me.lblIssueOrg.Location = New System.Drawing.Point(283, 22)
        Me.lblIssueOrg.Name = "lblIssueOrg"
        Me.lblIssueOrg.Size = New System.Drawing.Size(93, 13)
        Me.lblIssueOrg.TabIndex = 56
        Me.lblIssueOrg.Text = "Issuing Authority  :"
        '
        'lblDocNumber
        '
        Me.lblDocNumber.AutoSize = True
        Me.lblDocNumber.Location = New System.Drawing.Point(12, 49)
        Me.lblDocNumber.Name = "lblDocNumber"
        Me.lblDocNumber.Size = New System.Drawing.Size(96, 13)
        Me.lblDocNumber.TabIndex = 55
        Me.lblDocNumber.Text = "Document Number"
        '
        'lblDocType
        '
        Me.lblDocType.AutoSize = True
        Me.lblDocType.Location = New System.Drawing.Point(12, 22)
        Me.lblDocType.Name = "lblDocType"
        Me.lblDocType.Size = New System.Drawing.Size(83, 13)
        Me.lblDocType.TabIndex = 54
        Me.lblDocType.Text = "Document Type"
        '
        'comIssuingCountry
        '
        Me.comIssuingCountry.FormattingEnabled = True
        Me.comIssuingCountry.Location = New System.Drawing.Point(126, 98)
        Me.comIssuingCountry.Name = "comIssuingCountry"
        Me.comIssuingCountry.Size = New System.Drawing.Size(135, 21)
        Me.comIssuingCountry.TabIndex = 35
        '
        'txtIssueDate
        '
        Me.txtIssueDate.BackColor = System.Drawing.SystemColors.Window
        Me.txtIssueDate.Location = New System.Drawing.Point(126, 72)
        Me.txtIssueDate.Name = "txtIssueDate"
        Me.txtIssueDate.ReadOnly = True
        Me.txtIssueDate.Size = New System.Drawing.Size(73, 20)
        Me.txtIssueDate.TabIndex = 51
        Me.txtIssueDate.Visible = False
        '
        'dpIssueDate
        '
        Me.dpIssueDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dpIssueDate.Location = New System.Drawing.Point(128, 72)
        Me.dpIssueDate.Name = "dpIssueDate"
        Me.dpIssueDate.Size = New System.Drawing.Size(86, 20)
        Me.dpIssueDate.TabIndex = 34
        '
        'comIssueOrg
        '
        Me.comIssueOrg.FormattingEnabled = True
        Me.comIssueOrg.Items.AddRange(New Object() {"Bangladesh Road Transport Authority", "City Corporation", "Commissioner Office", "Department of Immigration and Passports", "Paurashava", "Union Parishad"})
        Me.comIssueOrg.Location = New System.Drawing.Point(380, 19)
        Me.comIssueOrg.Name = "comIssueOrg"
        Me.comIssueOrg.Size = New System.Drawing.Size(220, 21)
        Me.comIssueOrg.TabIndex = 32
        '
        'txtDocNumber
        '
        Me.txtDocNumber.BackColor = System.Drawing.SystemColors.Window
        Me.txtDocNumber.Location = New System.Drawing.Point(126, 46)
        Me.txtDocNumber.Name = "txtDocNumber"
        Me.txtDocNumber.ReadOnly = True
        Me.txtDocNumber.Size = New System.Drawing.Size(137, 20)
        Me.txtDocNumber.TabIndex = 33
        '
        'comDocType
        '
        Me.comDocType.FormattingEnabled = True
        Me.comDocType.Items.AddRange(New Object() {"Birth Certificate", "Commissioner Certificate", "Driving License", "Nationality Certificate", "Passport", "Trade License"})
        Me.comDocType.Location = New System.Drawing.Point(126, 19)
        Me.comDocType.Name = "comDocType"
        Me.comDocType.Size = New System.Drawing.Size(137, 21)
        Me.comDocType.TabIndex = 31
        '
        'cmdEdit
        '
        Me.cmdEdit.Location = New System.Drawing.Point(334, 469)
        Me.cmdEdit.Name = "cmdEdit"
        Me.cmdEdit.Size = New System.Drawing.Size(90, 26)
        Me.cmdEdit.TabIndex = 40
        Me.cmdEdit.Text = "Edit"
        Me.cmdEdit.UseVisualStyleBackColor = True
        '
        'cmdAdd
        '
        Me.cmdAdd.Location = New System.Drawing.Point(239, 469)
        Me.cmdAdd.Name = "cmdAdd"
        Me.cmdAdd.Size = New System.Drawing.Size(90, 26)
        Me.cmdAdd.TabIndex = 39
        Me.cmdAdd.Text = "Add"
        Me.cmdAdd.UseVisualStyleBackColor = True
        '
        'cmdDelete
        '
        Me.cmdDelete.Location = New System.Drawing.Point(429, 469)
        Me.cmdDelete.Name = "cmdDelete"
        Me.cmdDelete.Size = New System.Drawing.Size(90, 26)
        Me.cmdDelete.TabIndex = 41
        Me.cmdDelete.Text = "Delete"
        Me.cmdDelete.UseVisualStyleBackColor = True
        '
        'txtDOB
        '
        Me.txtDOB.BackColor = System.Drawing.SystemColors.Window
        Me.txtDOB.Location = New System.Drawing.Point(113, 473)
        Me.txtDOB.Name = "txtDOB"
        Me.txtDOB.ReadOnly = True
        Me.txtDOB.Size = New System.Drawing.Size(83, 20)
        Me.txtDOB.TabIndex = 49
        Me.txtDOB.Visible = False
        '
        'frmPerson
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(649, 508)
        Me.Controls.Add(Me.cmdDelete)
        Me.Controls.Add(Me.cmdAdd)
        Me.Controls.Add(Me.cmdEdit)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtPersonalID)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.dgvSearchResult)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.tbcPerson)
        Me.Controls.Add(Me.txtDOB)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmPerson"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Personal Client Infomation"
        CType(Me.dgvSearchResult, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.tbcPerson.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.TabPage3.ResumeLayout(False)
        Me.TabPage3.PerformLayout()
        CType(Me.dgvDocList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents dgvSearchResult As System.Windows.Forms.DataGridView
    Friend WithEvents rbtClientName As System.Windows.Forms.RadioButton
    Friend WithEvents rbtNationalID As System.Windows.Forms.RadioButton
    Friend WithEvents rbtTIN As System.Windows.Forms.RadioButton
    Friend WithEvents rbtClientID As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtSearch As System.Windows.Forms.TextBox
    Friend WithEvents rbtLoanRefNo As System.Windows.Forms.RadioButton
    Friend WithEvents txtPersonalID As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents txtName As System.Windows.Forms.TextBox
    Friend WithEvents txtTitle As System.Windows.Forms.TextBox
    Friend WithEvents lblFatherName As System.Windows.Forms.Label
    Friend WithEvents txtFatherTitle As System.Windows.Forms.TextBox
    Friend WithEvents lblGender As System.Windows.Forms.Label
    Friend WithEvents comGender As System.Windows.Forms.ComboBox
    Friend WithEvents txtFatherName As System.Windows.Forms.TextBox
    Friend WithEvents txtSpouseName As System.Windows.Forms.TextBox
    Friend WithEvents txtSpouseTitle As System.Windows.Forms.TextBox
    Friend WithEvents txtMotherTitle As System.Windows.Forms.TextBox
    Friend WithEvents txtMotherName As System.Windows.Forms.TextBox
    Friend WithEvents lblMotherName As System.Windows.Forms.Label
    Friend WithEvents lblSpouseName As System.Windows.Forms.Label
    Friend WithEvents lblNIDNumber As System.Windows.Forms.Label
    Friend WithEvents txtNID As System.Windows.Forms.TextBox
    Friend WithEvents TIN As System.Windows.Forms.Label
    Friend WithEvents txtTIN As System.Windows.Forms.TextBox
    Friend WithEvents Occupation As System.Windows.Forms.Label
    Friend WithEvents comOccupation As System.Windows.Forms.ComboBox
    Friend WithEvents txtPrmAdd As System.Windows.Forms.TextBox
    Friend WithEvents comPrmDist As System.Windows.Forms.ComboBox
    Friend WithEvents comPrmThana As System.Windows.Forms.ComboBox
    Friend WithEvents comPrmPost As System.Windows.Forms.ComboBox
    Friend WithEvents txtPrmPostalCode As System.Windows.Forms.TextBox
    Friend WithEvents txtPntPostalCode As System.Windows.Forms.TextBox
    Friend WithEvents comPntPost As System.Windows.Forms.ComboBox
    Friend WithEvents comPntThana As System.Windows.Forms.ComboBox
    Friend WithEvents comPntDist As System.Windows.Forms.ComboBox
    Friend WithEvents txtPntAdd As System.Windows.Forms.TextBox
    Friend WithEvents comPOBDistrict As System.Windows.Forms.ComboBox
    Friend WithEvents dpDOB As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblDOB As System.Windows.Forms.Label
    Friend WithEvents lblPlaceOfBirth As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents lblPrmStreetAddress As System.Windows.Forms.Label
    Friend WithEvents lblPrmDistrict As System.Windows.Forms.Label
    Friend WithEvents lblPrmPoliceStation As System.Windows.Forms.Label
    Friend WithEvents lblPrmPostOffice As System.Windows.Forms.Label
    Friend WithEvents lblPrmCountry As System.Windows.Forms.Label
    Friend WithEvents Label27 As System.Windows.Forms.Label
    Friend WithEvents tbcPerson As System.Windows.Forms.TabControl
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage2 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage3 As System.Windows.Forms.TabPage
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents txtEmailAddress As System.Windows.Forms.TextBox
    Friend WithEvents txtPhoneNo As System.Windows.Forms.TextBox
    Friend WithEvents txtFax As System.Windows.Forms.TextBox
    Friend WithEvents lblPhoneNo As System.Windows.Forms.Label
    Friend WithEvents lblCellNo As System.Windows.Forms.Label
    Friend WithEvents lblFaxNo As System.Windows.Forms.Label
    Friend WithEvents txtCellNo As System.Windows.Forms.TextBox
    Friend WithEvents lblEmail As System.Windows.Forms.Label
    Friend WithEvents Label28 As System.Windows.Forms.Label
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents lblPntStreetAddress As System.Windows.Forms.Label
    Friend WithEvents lblPntCountry As System.Windows.Forms.Label
    Friend WithEvents lblPntPoliceStation As System.Windows.Forms.Label
    Friend WithEvents lblPntPostOffice As System.Windows.Forms.Label
    Friend WithEvents lblPntDistrict As System.Windows.Forms.Label
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents Label39 As System.Windows.Forms.Label
    Friend WithEvents Label38 As System.Windows.Forms.Label
    Friend WithEvents Label37 As System.Windows.Forms.Label
    Friend WithEvents Label36 As System.Windows.Forms.Label
    Friend WithEvents Label35 As System.Windows.Forms.Label
    Friend WithEvents Label29 As System.Windows.Forms.Label
    Friend WithEvents Label26 As System.Windows.Forms.Label
    Friend WithEvents Label48 As System.Windows.Forms.Label
    Friend WithEvents Label47 As System.Windows.Forms.Label
    Friend WithEvents Label46 As System.Windows.Forms.Label
    Friend WithEvents Label45 As System.Windows.Forms.Label
    Friend WithEvents Label53 As System.Windows.Forms.Label
    Friend WithEvents Label52 As System.Windows.Forms.Label
    Friend WithEvents Label51 As System.Windows.Forms.Label
    Friend WithEvents Label50 As System.Windows.Forms.Label
    Friend WithEvents Label49 As System.Windows.Forms.Label
    Friend WithEvents Label44 As System.Windows.Forms.Label
    Friend WithEvents Label43 As System.Windows.Forms.Label
    Friend WithEvents Label42 As System.Windows.Forms.Label
    Friend WithEvents Label41 As System.Windows.Forms.Label
    Friend WithEvents Label40 As System.Windows.Forms.Label
    Friend WithEvents comDocType As System.Windows.Forms.ComboBox
    Friend WithEvents comIssueOrg As System.Windows.Forms.ComboBox
    Friend WithEvents txtDocNumber As System.Windows.Forms.TextBox
    Friend WithEvents txtIssueDate As System.Windows.Forms.TextBox
    Friend WithEvents dpIssueDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents comIssuingCountry As System.Windows.Forms.ComboBox
    Friend WithEvents lblDocType As System.Windows.Forms.Label
    Friend WithEvents lblIssueOrg As System.Windows.Forms.Label
    Friend WithEvents lblDocNumber As System.Windows.Forms.Label
    Friend WithEvents lblIssueCountry As System.Windows.Forms.Label
    Friend WithEvents lblDate As System.Windows.Forms.Label
    Friend WithEvents cmdAddtoGrid As System.Windows.Forms.Button
    Friend WithEvents dgvDocList As System.Windows.Forms.DataGridView
    Friend WithEvents cmdDeleteRow As System.Windows.Forms.Button
    Friend WithEvents Label62 As System.Windows.Forms.Label
    Friend WithEvents Label61 As System.Windows.Forms.Label
    Friend WithEvents Label60 As System.Windows.Forms.Label
    Friend WithEvents Label59 As System.Windows.Forms.Label
    Friend WithEvents cmdEdit As System.Windows.Forms.Button
    Friend WithEvents cmdAdd As System.Windows.Forms.Button
    Friend WithEvents txtBirthCountry As System.Windows.Forms.TextBox
    Friend WithEvents txtPrmCountry As System.Windows.Forms.TextBox
    Friend WithEvents txtPntCountry As System.Windows.Forms.TextBox
    Friend WithEvents ReadOnlyComboProvider1 As IntegratedSystem.ReadOnlyComboProvider
    Friend WithEvents cmdEditRow As System.Windows.Forms.Button
    Friend WithEvents cmdDelete As System.Windows.Forms.Button
    Friend WithEvents txtDOB As System.Windows.Forms.TextBox
End Class
