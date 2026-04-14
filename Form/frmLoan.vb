Imports IntegratedSystem.Domain

Public Class frmLoan
    Private pvtUser As User
    Private pvtLoan As New Loan
    Private chkscdate As Boolean

    Private dataMode As String
    'Private listOfPermision As List(Of String)

    Public Sub New()
        InitializeComponent()
        Me.ReadOnlyComboProvider1 = New ReadOnlyComboProvider
        Me.chkscdate = False
        Me.dataMode = "Read"
    End Sub

    Public Sub New(ByVal LoanNo As String)
        InitializeComponent()
        Me.ReadOnlyComboProvider1 = New ReadOnlyComboProvider
        Me.chkscdate = False
        Me.pvtLoan = New Loan(LoanNo)
        Me.dataMode = "Read"
    End Sub

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property

    Private Sub frmLonaInfo_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadComboItemList()
        dpSanctionDate.CustomFormat = Format("dd-MMM-yyyy")

        LockComponent(True)
        LockSecurityComponent(True)
        cmdEdit.Enabled = False

        lblACNumber.Visible = False
        lblClientName.Visible = False
        txtLoanNumber.Focus()

        If Not Me.pvtUser.IsPermitted("Edit Loan") Then cmdEdit.Visible = False
        If Not Me.pvtUser.IsPermitted("Add Loan") Then cmdAdd.Visible = False
        If cmdAdd.Visible AndAlso (Not cmdEdit.Visible) Then
            cmdAdd.Left = cmdEdit.Left
        End If


    End Sub

    Private Sub LoadComboItemList()
        Dim dtTable As New DataTable

        'Branch Name
        dtTable = Domain.getBranchList()
        For i As Integer = 0 To dtTable.Rows.Count - 1
            comBranchName.Items.Add(dtTable.Rows(i).Item(0))
        Next

        'Loan Purpose
        dtTable = Domain.getPurposeList()
        For i As Integer = 0 To dtTable.Rows.Count - 1
            comPurpose.Items.Add(dtTable.Rows(i).Item(0))
        Next

        'Product Name
        'dtTable = Domain.getProductList()
        'For i As Integer = 0 To dtTable.Rows.Count - 1
        '    comProduct.Items.Add(dtTable.Rows(i).Item(0))
        'Next

        'Investment Sector
        dtTable = Domain.getEconomicSectorList()
        For i As Integer = 0 To dtTable.Rows.Count - 1
            comInvestSector.Items.Add(dtTable.Rows(i).Item(0))
        Next

        'Counselor
        dtTable = Domain.getCounselorList()
        For i As Integer = 0 To dtTable.Rows.Count - 1
            comCounselor.Items.Add(dtTable.Rows(i).Item(0))
        Next

        'Source Type
        dtTable = Domain.getSourceTypeList()
        For i As Integer = 0 To dtTable.Rows.Count - 1
            comSourceType.Items.Add(dtTable.Rows(i).Item(0))
        Next

        'Security Type
        dtTable = Domain.getSecurityTypeList()
        For i As Integer = 0 To dtTable.Rows.Count - 1
            comSecurityType.Items.Add(dtTable.Rows(i).Item(0))
        Next

        'Product Group Name
        dtTable = Domain.getProductGroupNameList
        For i As Integer = 0 To dtTable.Rows.Count - 1
            cmbProductGroup.Items.Add(dtTable.Rows(i).Item(0))
        Next

    End Sub

    Private Sub LockComponent(ByVal Lock As Boolean)
        chkIsCBCompany.Enabled = Not Lock
        cmdBrowse.Enabled = Not Lock
        dpSanctionDate.Enabled = Not Lock

        txtClientID.ReadOnly = Lock
        txtTerm.ReadOnly = Lock
        txtRate.ReadOnly = Lock
        txtAmount.ReadOnly = Lock
        txtMeetingNo.ReadOnly = Lock
        'txtProductGroupName.ReadOnly = Lock
        'txtClientName.ReadOnly = Lock
        chkSysdicated.Enabled = Not Lock

        chkIsCBCompany.Enabled = Not Lock
        txtCoBorrowerID.ReadOnly = Lock
        cmdBrowseCoAap.Enabled = Not Lock
        cmdAddCoborrower.Enabled = Not Lock
        cmdDeleteCoborrower.Enabled = Not Lock

        chkIsGuarantorCompany.Enabled = Not Lock
        txtGuarantorId.ReadOnly = Lock
        cmdGuarantor.Enabled = Not Lock
        cmdAddGuarantor.Enabled = Not Lock
        cmdDeleteGuarantor.Enabled = Not Lock

        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comClientType, Lock)
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comBranchName, Lock)
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comPurpose, Lock)
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comProductType, Lock)
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comInvestSector, Lock)
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comAppAuthority, Lock)
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comCounselor, Lock)
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comSourceType, Lock)
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comSourceName, Lock)
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.cmbProductGroup, Lock)

        If Not Lock Then
            Me.comClientType.DropDownStyle = ComboBoxStyle.DropDownList
            Me.comBranchName.DropDownStyle = ComboBoxStyle.DropDownList
            Me.comPurpose.DropDownStyle = ComboBoxStyle.DropDownList
            Me.comProductType.DropDownStyle = ComboBoxStyle.DropDownList
            Me.comInvestSector.DropDownStyle = ComboBoxStyle.DropDownList
            Me.comAppAuthority.DropDownStyle = ComboBoxStyle.DropDownList
            Me.comCounselor.DropDownStyle = ComboBoxStyle.DropDownList
            Me.comSourceType.DropDownStyle = ComboBoxStyle.DropDownList
            Me.comSourceName.DropDownStyle = ComboBoxStyle.DropDownList
            Me.cmbProductGroup.DropDownStyle = ComboBoxStyle.DropDownList
        End If
    End Sub

    Private Sub LockSecurityComponent(ByVal Lock As Boolean)
        txtSecurityValue.ReadOnly = Lock
        txtSecurityDescription.ReadOnly = Lock
        cmdAddSecurity.Enabled = Not Lock
        cmdDeleteSecurity.Enabled = Not Lock

        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comSecurityType, Lock)
        'dgvCoapplicant.Enabled = Not Lock
        If Not Lock Then
            Me.comSecurityType.DropDownStyle = ComboBoxStyle.DropDownList
        End If
    End Sub

    Private Sub ClearField()
        comClientType.Text = ""
        txtClientID.Text = ""
        lblClientName.Text = ""
        Me.txtLoanState.Text = ""
        dpSanctionDate.Value = Date.Today
        txtTerm.Text = ""
        txtRate.Text = ""
        txtAmount.Text = ""
        comBranchName.SelectedIndex = -1
        comBranchName.Text = ""
        comPurpose.SelectedIndex = -1
        comPurpose.Text = ""
        comProductType.SelectedIndex = -1
        comProductType.Text = ""
        cmbProductGroup.SelectedIndex = -1
        cmbProductGroup.Text = ""
        comInvestSector.SelectedIndex = -1
        comInvestSector.Text = ""
        comAppAuthority.SelectedIndex = -1
        txtMeetingNo.Text = ""
        comCounselor.SelectedIndex = -1
        comCounselor.Text = ""
        comSourceType.SelectedIndex = -1
        comSourceType.Text = ""
        comSourceName.SelectedIndex = -1
        comSourceName.Text = ""
        txtInterestRest.Text = ""
        txtCoBorrowerID.Text = ""
        chkIsCBCompany.Checked = False
        txtCoBorrowerID.Text = ""
        chkIsGuarantorCompany.Checked = False
        txtGuarantorId.Text = ""
        comSecurityType.SelectedIndex = -1
        comSecurityType.Text = ""
        txtSecurityValue.Text = ""
        txtSecurityDescription.Text = ""

        dgvCoapplicant.DataSource = 0
        dgvGuarantor.DataSource = 0
        dgvSecurity.DataSource = 0

        txtApplicationNo.Text = ""
        txtDeveloperName.Text = ""
        txtProjectName.Text = ""

        lblACNumber.Text = ""
        lblClientName.Text = ""
        comClientType.SelectedIndex = -1

        'lblACNumber.Visible = False
    End Sub

    Private Sub comSourceType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles comSourceType.SelectedIndexChanged
        'If Me.dataMode <> "Read" Then
        comSourceName.Items.Clear()
        comSourceName.SelectedIndex = -1

        Dim dtTable As New DataTable

        dtTable = getSourceList(comSourceType.Text)
        For i As Integer = 0 To dtTable.Rows.Count - 1
            comSourceName.Items.Add(dtTable.Rows(i).Item(0))
        Next

        If comSourceType.Text = "Professional Relationship" _
                            Or comSourceType.Text = "Existing Client" Then
            comSourceName.DropDownStyle = ComboBoxStyle.DropDown
        Else : comSourceName.DropDownStyle = ComboBoxStyle.DropDownList
        End If
        'End If


    End Sub

    Private Sub cmdBrowse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdBrowse.Click

        If comClientType.Text = "" Then
            MsgBox("Select client type", MsgBoxStyle.Information, "Info")
            comClientType.Focus()
        ElseIf comClientType.Text = "Person" Then
            Dim PForm As New frmPerson
            PForm.MdiParent = frmHome
            PForm.cmdDelete.Text = "Select"
            PForm.SetParentForm(Me, 3)
            PForm.Show()
        Else
            Dim CForm As New frmCompany
            CForm.MdiParent = frmHome
            CForm.cmdDelete.Text = "Select"
            CForm.SetParentForm(Me, 3)
            CForm.Show()
        End If
    End Sub

    Private Sub ShowInformation()
        If Me.pvtLoan.MySelf IsNot Nothing Then
            Dim Str As String = ""

            If Me.pvtLoan.ApplicationID <> "" Then
                Me.txtApplicationNo.Text = Me.pvtLoan.ApplicationID.ToString
            Else
                Me.txtApplicationNo.Text = ""
            End If

            If Me.pvtLoan.ClientType = "P" Then
                comClientType.Text = "Person"
            ElseIf Me.pvtLoan.ClientType = "C" Then
                comClientType.Text = "Company"
            End If
            'comClientType.Text = Me.loan.ClientType

            txtClientID.Text = Me.pvtLoan.ClientID

            lblClientName.Text = Me.pvtLoan.Client.Name.FullName

            If Me.pvtLoan.LoanStatus <> -1 Then txtLoanState.Text = Domain.LoanState(Me.pvtLoan.LoanStatus)

            If Me.pvtLoan.SanctionDate > New Date Then
                dpSanctionDate.Value = Me.pvtLoan.SanctionDate
            Else
                chkscdate = False
            End If

            If Me.pvtLoan.LoanTerm > 0 Then
                txtTerm.Text = Me.pvtLoan.LoanTerm
            Else
                txtTerm.Text = ""
            End If
            If Me.pvtLoan.InterestRate > 0 Then
                txtRate.Text = Me.pvtLoan.InterestRate
            Else
                txtRate.Text = ""
            End If

            If Me.pvtLoan.InterestRest > 0 Then
                txtInterestRest.Text = Me.pvtLoan.InterestRest.ToString
            Else
                txtInterestRest.Text = ""
            End If

            If Me.pvtLoan.SanctionAmount > 0 Then
                txtAmount.Text = Me.pvtLoan.SanctionAmount
            Else : txtAmount.Text = ""
            End If

            If Me.pvtLoan.BranchID <> "" Then
                comBranchName.Text = getBranchName(Me.pvtLoan.BranchID)
            Else
                comBranchName.SelectedIndex = -1
            End If

            If Me.pvtLoan.ProductGroupName <> "" Then
                cmbProductGroup.Text = Me.pvtLoan.ProductGroupName
            Else
                cmbProductGroup.Text = ""
            End If

            If Me.pvtLoan.ProductID <> "" Then
                comProductType.Text = getProductName(Me.pvtLoan.ProductID)
            Else
                comProductType.SelectedIndex = -1
            End If

            If Me.pvtLoan.LoanPurpose > 0 Then
                comPurpose.Text = getPurposeName(Me.pvtLoan.LoanPurpose)
            Else
                comPurpose.SelectedIndex = -1
            End If

            If Me.pvtLoan.EconomicSectorCode <> "" Then
                comInvestSector.Text = getEconomicSectorName(Me.pvtLoan.EconomicSectorCode)
            Else
                comInvestSector.SelectedIndex = -1
            End If

            If Me.pvtLoan.ApprovalAuthority <> "" Then
                comAppAuthority.Text = Me.pvtLoan.ApprovalAuthority
            Else
                comAppAuthority.SelectedIndex = -1
            End If

            If Me.pvtLoan.MeetingNumber > 0 Then
                txtMeetingNo.Text = Me.pvtLoan.MeetingNumber
            Else
                txtMeetingNo.Text = ""
            End If

            If Me.pvtLoan.CounselorID <> "" Then
                Dim counselorName As String = getCounselorName(Me.pvtLoan.CounselorID)
                If Not FindItemInCombobox(counselorName, comCounselor) Then comCounselor.Items.Add(counselorName)
                comCounselor.Text = counselorName
            Else
                comCounselor.SelectedIndex = -1
            End If

            If Me.pvtLoan.SourceType <> "" Then
                comSourceType.Text = Me.pvtLoan.SourceType
            Else
                comSourceType.SelectedIndex = -1
            End If

            If Me.pvtLoan.SourceID <> "" Then
                Dim sourceName As String = getSourceName(Me.pvtLoan.SourceID)
                If Not FindItemInCombobox(sourceName, comSourceName) Then comSourceName.Items.Add(sourceName)
                comSourceName.Text = sourceName
            Else
                comSourceName.SelectedIndex = -1
            End If

            If Me.pvtLoan.MyProject.DeveloperName <> "" Then
                txtDeveloperName.Text = Me.pvtLoan.MyProject.DeveloperName
            Else
                txtDeveloperName.Text = ""
            End If

            If Me.pvtLoan.MyProject.ProjectName <> "" Then
                txtProjectName.Text = Me.pvtLoan.MyProject.ProjectName
            Else
                txtProjectName.Text = ""
            End If
            'show security list
            dgvSecurity.DataSource = Me.pvtLoan.SecurityListAsDataTable
            dgvSecurity.Columns("Sl. No.").Width = 50
            dgvSecurity.Columns("Type").Width = 120
            dgvSecurity.Columns("Value").Width = 100
            dgvSecurity.Columns("Description").Width = 195

            'show coborrower list
            dgvCoapplicant.DataSource = Me.pvtLoan.CoborrowerListAsDataTable
            dgvCoapplicant.Columns("Name").Width = 282
            dgvCoapplicant.Columns("Co-Borrower ID").Width = 120

            'show guarantor list
            dgvGuarantor.DataSource = Me.pvtLoan.GurantorListAsDataTable
            dgvGuarantor.Columns("Name").Width = 282
            dgvGuarantor.Columns("Guarantor Id").Width = 120
        Else
            ClearField()
        End If
    End Sub
    Private Sub LoadFormDataIntoLoanObject()

        Dim clientType As String = ""
        Dim companyId As String = ""
        Dim client As Client

        If txtApplicationNo.Text <> "" Then
            Me.pvtLoan.ApplicationID = txtApplicationNo.Text.Trim
        Else : Me.pvtLoan.ApplicationID = ""
        End If

        If comClientType.Text = "Company" Then
            clientType = "C"
        ElseIf comClientType.Text = "Person" Then
            clientType = "P"
        End If

        companyId = txtClientID.Text.Trim
        Me.pvtLoan.ClientType = clientType

        If clientType = "C" Then
            client = New Company(companyId)
        Else
            client = New Person(companyId)
        End If

        Me.pvtLoan.Client = client

        If chkscdate <> True Then
            Me.pvtLoan.SanctionDate = dpSanctionDate.Value
        Else
            Me.pvtLoan.SanctionDate = New DateTime
        End If

        If txtTerm.Text.Trim <> "" Then
            Me.pvtLoan.LoanTerm = txtTerm.Text
        Else
            Me.pvtLoan.LoanTerm = -1
        End If

        If txtRate.Text.Trim <> "" Then
            Me.pvtLoan.InterestRate = CDbl(txtRate.Text)
        Else
            Me.pvtLoan.InterestRate = -1
        End If

        If txtInterestRest.Text.Trim <> "" Then
            Me.pvtLoan.InterestRest = CDbl(txtInterestRest.Text.Trim)
        Else
            Me.pvtLoan.InterestRest = -1
        End If

        Me.pvtLoan.SyndicatedLoan = chkSysdicated.Checked

        If txtAmount.Text.Trim <> "" Then
            Me.pvtLoan.SanctionAmount = txtAmount.Text
        Else
            Me.pvtLoan.SanctionAmount = -1
        End If

        If comBranchName.Text.Trim <> "" Then
            Me.pvtLoan.BranchID = getBranchID(comBranchName.Text.Trim)
        Else
            Me.pvtLoan.BranchID = -1
        End If

        If comPurpose.Text <> "" Then
            Me.pvtLoan.LoanPurpose = getPurposeID(comPurpose.Text.Trim)
        Else
            Me.pvtLoan.LoanPurpose = -1
        End If

        'If cmbProductGroup.Text <> "" Then
        '    Me.loan.ProductGroupName = cmbProductGroup.Text
        'Else
        '    Me.loan.ProductGroupName = ""
        'End If

        If comProductType.Text.Trim <> "" Then
            Me.pvtLoan.ProductID = getProductID(comProductType.Text.Trim)
        Else
            Me.pvtLoan.ProductID = ""
        End If

        If comInvestSector.Text.Trim <> "" Then
            Me.pvtLoan.EconomicSectorCode = getEconomicSectorCode(comInvestSector.Text.Trim)
        Else
            Me.pvtLoan.EconomicSectorCode = ""
        End If

        If comAppAuthority.Text.Trim <> "" Then
            Me.pvtLoan.ApprovalAuthority = comAppAuthority.Text.Trim
        Else
            Me.pvtLoan.ApprovalAuthority = ""
        End If

        If txtMeetingNo.Text.Trim <> "" Then
            Me.pvtLoan.MeetingNumber = CInt(txtMeetingNo.Text.Trim)
        Else
            Me.pvtLoan.MeetingNumber = -1
        End If

        If comCounselor.Text.Trim <> "" Then
            Me.pvtLoan.CounselorID = getCounselorID(comCounselor.Text.Trim)
        Else
            Me.pvtLoan.CounselorID = ""
        End If

        If comSourceType.Text.Trim <> "" Then
            Me.pvtLoan.SourceID = Domain.getSourceID(comSourceName.Text.Trim, comSourceType.Text.Trim)
        Else
            Me.pvtLoan.SourceID = ""
        End If

        If txtDeveloperName.Text.Trim <> "" Then
            Me.pvtLoan.MyProject.DeveloperName = txtDeveloperName.Text.Trim
        End If

        If txtProjectName.Text.Trim <> "" Then
            Me.pvtLoan.MyProject.ProjectName = txtProjectName.Text.Trim
        End If
    End Sub

    Public Sub txtLoanNumber_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtLoanNumber.KeyPress
        If e.KeyChar = Chr(Keys.Enter) AndAlso (Me.dataMode = "" OrElse Me.dataMode = "Read") Then
            If txtLoanNumber.Text.Trim <> "" Then
                Dim id As String = txtLoanNumber.Text.Trim
                Me.pvtLoan = New Loan(id)

                If Me.pvtLoan.Client IsNot Nothing Then
                    ShowInformation()
                    If Len(id) = 13 Then
                        lblACNumber.Visible = False
                    Else
                        lblACNumber.Visible = True
                        lblACNumber.Text = "A/C No.: " + Me.pvtLoan.GenerateACCNumber()
                    End If

                    LockComponent(True)
                    LockSecurityComponent(True)
                    lblACNumber.Visible = True
                    lblClientName.Visible = True
                    cmdEdit.Enabled = True
                Else
                    MsgBox("Record does not exist. Please Check Loan Number.", MsgBoxStyle.Information, Me.Text)
                End If
            Else
                ClearField()

            End If
        End If
    End Sub


    Private Sub txtLoanNumber_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLoanNumber.TextChanged
        If txtLoanNumber.Text.Trim <> "" And Me.dataMode = "Read" Then
            ClearField()
            LockComponent(True)
            cmdEdit.Enabled = False
            Me.pvtLoan = Nothing
        End If
    End Sub

    Private Sub cmdEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdEdit.Click
        If cmdEdit.Text = "Edit" Then
            If Me.pvtLoan.ID <> "" Then
                Me.dataMode = "Edit"

                LockComponent(False)
                LockSecurityComponent(False)
                'ShowInformation()
                txtLoanNumber.ReadOnly = True
                cmdAdd.Enabled = False
                cmdEdit.Text = "Update"
                cmdClose.Text = "Cancel"
            End If
        ElseIf cmdEdit.Text = "Update" Then
            LoadFormDataIntoLoanObject()
            If Me.pvtLoan.Update() Then
                Me.dataMode = "Read"
                Dim userlog As UserLog = New UserLog(Me.pvtUser, Me.pvtUser.GetTask("Edit Loan"), "Loan number '" & Me.pvtLoan.ID & "' has been edited.")
                userlog.Add()

                MsgBox("Record updated successfully.", MsgBoxStyle.Information, "Update")

                LockSecurityComponent(True)
                LockComponent(True)
                txtLoanNumber.ReadOnly = False
                cmdEdit.Text = "Edit"
                cmdClose.Text = "Close"
                cmdAdd.Enabled = True
            Else
                MsgBox("Update is not possible. Please check all input data and try again", MsgBoxStyle.Information, Me.Text)
            End If
            
        End If
    End Sub

    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
        If cmdClose.Text = "Cancel" Then
            If Me.dataMode = "Edit" Then
                Me.dataMode = "Read"
                txtLoanNumber_KeyPress(sender, New System.Windows.Forms.KeyPressEventArgs(Chr(Keys.Enter)))
            ElseIf Me.dataMode = "Add" Then
                Me.dataMode = "Read"
                txtLoanNumber.Text = ""
                ClearField()
                Me.pvtLoan = New Loan()
            End If

            LockComponent(True)
            LockSecurityComponent(True)
            txtLoanNumber.ReadOnly = False
            cmdAdd.Enabled = True
            cmdEdit.Text = "Edit"
            cmdClose.Text = "Close"
            cmdAdd.Text = "Add"

        ElseIf cmdClose.Text = "Close" Then
            Me.Close()
        End If
    End Sub

    Private Sub cmdAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAdd.Click
        If cmdAdd.Text = "Add" Then
            Me.dataMode = "Add"

            cmdAdd.Text = "Save"
            cmdClose.Text = "Cancel"
            cmdEdit.Enabled = False

            txtLoanNumber.Text = ""
            txtLoanNumber.ReadOnly = True
            ClearField()
            LockComponent(False)
            LockSecurityComponent(False)

            txtLoanNumber.Focus()

            Me.pvtLoan = New Loan()
            chkscdate = False

        ElseIf cmdAdd.Text = "Save" Then
            If comClientType.Text = "" Then
                MsgBox("Please select Client Type.")
                comClientType.Focus()
            ElseIf txtClientID.Text = "" Then
                MsgBox("Plese enter Client ID.")
                txtClientID.Focus()
            ElseIf comBranchName.Text = "" Then
                MsgBox("Please select Branch Name.")
                comBranchName.Focus()
            ElseIf txtTerm.Text = "" Then
                MsgBox("Please insert Loan Term.")
                txtTerm.Focus()
            ElseIf txtRate.Text = "" Then
                MsgBox("Please insert Interest Rate.")
                txtRate.Focus()
            ElseIf txtInterestRest.Text = "" Then
                MsgBox("Please enter Interest Rest.")
                txtInterestRest.Focus()
            ElseIf txtAmount.Text = "" Then
                MsgBox("Please enter Sanction Amount.")
                txtAmount.Focus()
            ElseIf comPurpose.Text = "" Then
                MsgBox("Please select Loan Purpose.")
                comPurpose.Focus()
            ElseIf cmbProductGroup.Text = "" Then
                MsgBox("Please select Product Name.")
                cmbProductGroup.Focus()
            ElseIf comProductType.Text = "" Then
                MsgBox("Please select product type.")
                comProductType.Focus()
            ElseIf comInvestSector.Text = "" Then
                MsgBox("Please select Investment Sector.")
                comInvestSector.Focus()
            ElseIf comAppAuthority.Text = "" Then
                MsgBox("Please select Approval Authority.")
                comAppAuthority.Focus()
            ElseIf txtMeetingNo.Text = "" And comAppAuthority.Text <> "Management Committee" Then
                MsgBox("Please enter Meeting Number.")
                txtMeetingNo.Focus()
            ElseIf comCounselor.Text = "" Then
                MsgBox("Please select Counselor Name.")
                comCounselor.Focus()
            ElseIf comSourceType.Text = "" Then
                MsgBox("Please select Source Type.")
                comSourceType.Focus()
            ElseIf comSourceName.Text = "" AndAlso Not (comSourceType.Text = "Walk in Client" _
                                                     OrElse comSourceType.Text = "In House") Then '(facultative)
                MsgBox("Please select Source Name.")
                comSourceName.Focus()
            Else
                LoadFormDataIntoLoanObject()
                Me.pvtLoan.LoanStatus = 5
                If Me.pvtLoan.Add Then

                    Dim userlog As UserLog = New UserLog(Me.pvtUser, Me.pvtUser.GetTask("Add Loan"), "New loan added. The reference number is '" & Me.pvtLoan.ID & "'.")
                    userlog.Add()

                    If Me.pvtLoan.ProductGroupName = "Commercial Mortgage Loan" Or Me.pvtLoan.ProductGroupName = "Home Mortgage Loan" _
                                        Or Me.pvtLoan.ProductGroupName = "Project Mortgage Loan" Then

                        SaveDataInOldDatabase()  ' this method will be removed shortly.

                    End If

                    txtLoanNumber.ReadOnly = False
                    LockComponent(True)
                    LockSecurityComponent(True)

                    cmdAdd.Text = "Add"
                    cmdClose.Text = "Close"
                    If Len(Me.pvtLoan.ID) = 13 Then
                        'txtLoanNumber.Size = New Size(txtLoanNumber.Size.Width + 58, txtLoanNumber.Size.Height)
                        lblACNumber.Visible = False
                    Else
                        lblACNumber.Visible = True
                        lblACNumber.Text = "A/C No.: " & Me.pvtLoan.GenerateACCNumber()
                    End If

                    txtLoanNumber.Text = Me.pvtLoan.ID
                    MsgBox("Loan Information has been saved successfully.")
                    Me.dataMode = "Read"
                    Me.cmdEdit.Enabled = True
                    Me.txtLoanNumber_KeyPress(sender, New System.Windows.Forms.KeyPressEventArgs(Chr(Keys.Enter)))
                End If
            End If
        End If
    End Sub

    Private Sub cmdBrowseCoAap_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdBrowseCoAap.Click
        If chkIsCBCompany.Checked Then
            Dim CForm As New frmCompany
            CForm.MdiParent = frmHome
            CForm.cmdDelete.Text = "Select"
            CForm.SetParentForm(Me, 1)
            CForm.Show()
        Else
            Dim PForm As New frmPerson
            PForm.MdiParent = frmHome
            PForm.cmdDelete.Text = "Select"
            PForm.SetParentForm(Me, 1)
            PForm.Show()
        End If
    End Sub

    Private Sub cmdGuarantor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdGuarantor.Click
        If chkIsGuarantorCompany.Checked Then
            Dim CForm As New frmCompany
            CForm.MdiParent = frmHome
            CForm.cmdDelete.Text = "Select"
            CForm.SetParentForm(Me, 2)
            CForm.Show()
        Else
            Dim PForm As New frmPerson
            PForm.MdiParent = frmHome
            PForm.cmdDelete.Text = "Select"
            PForm.SetParentForm(Me, 2)
            PForm.Show()
        End If
    End Sub

    Private Sub cmdAddCoborrower_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddCoborrower.Click
        If txtCoBorrowerID.Text.Trim = "" Then
            MsgBox("Co-Borrower ID field is blank. Please enter Co-Borrower ID.")
            txtCoBorrowerID.Focus()
        Else
            Dim coborrowerId As String = txtCoBorrowerID.Text.Trim
            Dim isCompany As Boolean = chkIsCBCompany.Checked

            For i As Integer = 0 To dgvCoapplicant.RowCount - 1
                If dgvCoapplicant.Rows(i).Cells(0).Value = coborrowerId Then
                    MsgBox("This Co-Borrower has already been added. Please select another Co-Borrower.")
                    txtCoBorrowerID.Text = ""
                    txtCoBorrowerID.Focus()
                    Exit Sub
                End If
            Next

            Me.pvtLoan.AddCoborrowerToList(coborrowerId, isCompany)

            dgvCoapplicant.DataSource = Me.pvtLoan.CoborrowerListAsDataTable

            'If dgvGuarantor.RowCount > 0 Then
            dgvCoapplicant.Columns("Name").Width = 282
            dgvCoapplicant.Columns("Co-Borrower ID").Width = 120
            'End If
            txtCoBorrowerID.Text = ""
            chkIsCBCompany.Checked = False

            'Try
            'Catch ex As Exception
            'End Try

        End If
    End Sub

    Private Sub cmdAddGuarantor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddGuarantor.Click
        If txtGuarantorId.Text.Trim = "" Then
            MsgBox("Guarantor ID field is blank. Please enter Gurantor ID")
            txtGuarantorId.Focus()
        Else
            Dim guarantorId As String = txtGuarantorId.Text.Trim
            Dim isCompany As Boolean = chkIsGuarantorCompany.Checked

            For i As Integer = 0 To dgvGuarantor.RowCount - 1
                If dgvGuarantor.Rows(i).Cells(0).Value = guarantorId Then
                    MsgBox("This Guarantor has already been added. Please select another Guarantor.")
                    txtGuarantorId.Text = ""
                    txtGuarantorId.Focus()
                    Exit Sub
                End If
            Next

            Me.pvtLoan.AddGuarantorToList(guarantorId, isCompany)
            dgvGuarantor.DataSource = Me.pvtLoan.GurantorListAsDataTable

            dgvGuarantor.Columns("Name").Width = 282
            dgvGuarantor.Columns("Guarantor ID").Width = 120

            'show guarantor list
            dgvGuarantor.DataSource = Me.pvtLoan.GurantorListAsDataTable
            txtGuarantorId.Text = ""
            chkIsGuarantorCompany.Checked = False
        End If
    End Sub

    Private Sub cmdAddSecurity_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddSecurity.Click

        If comSecurityType.Text.Trim = "" Then
            MsgBox("Please select a security type.")
            comSecurityType.Focus()
        ElseIf txtSecurityValue.Text.Trim = "" Then
            MsgBox("Please insert security value.")
            txtSecurityValue.Focus()
        Else

            Dim slNo As Integer = dgvSecurity.RowCount
            Dim securityType As Integer = Domain.getSecurityTypeCode(comSecurityType.Text.Trim)
            Dim value As Double = CDbl(txtSecurityValue.Text.Trim)
            Dim description As String = txtSecurityDescription.Text.Trim

            Me.pvtLoan.AddSecurity(slNo, securityType, value, description)
            dgvSecurity.DataSource = Me.pvtLoan.SecurityListAsDataTable
            dgvSecurity.Columns(0).Width = 50
            dgvSecurity.Columns(1).Width = 120
            dgvSecurity.Columns(2).Width = 100
            dgvSecurity.Columns(3).Width = 195

            comSecurityType.SelectedIndex = -1
            txtSecurityValue.Text = ""
            txtSecurityDescription.Text = ""
        End If
    End Sub

    Private Sub cmdDeleteCoborrower_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDeleteCoborrower.Click
        If dgvCoapplicant.RowCount > 0 Then
            Me.pvtLoan.DeleteCoborrowerFromList(dgvCoapplicant.CurrentRow.Cells(0).Value)
            dgvCoapplicant.DataSource = Me.pvtLoan.CoborrowerListAsDataTable
        End If
    End Sub

    Private Sub cmdDeleteGuarantor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDeleteGuarantor.Click
        If dgvGuarantor.RowCount > 0 Then
            Me.pvtLoan.DeleteGuarantorFromList(dgvGuarantor.CurrentRow.Cells(0).Value)
            dgvGuarantor.DataSource = Me.pvtLoan.GurantorListAsDataTable
        End If
    End Sub

    Private Sub cmdDeleteSecurity_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDeleteSecurity.Click
        If dgvSecurity.RowCount > 0 Then
            Me.pvtLoan.DeleteSecurityFromList(dgvSecurity.CurrentRow.Cells(0).Value - 1)
            dgvSecurity.DataSource = Me.pvtLoan.SecurityListAsDataTable
        End If
    End Sub

    Private Sub cmbProductGroup_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbProductGroup.SelectedIndexChanged
        'If Me.dataMode <> "Read" Then
        Dim dtTable As New DataTable

        comProductType.Items.Clear()
        dtTable = Domain.getProductList(cmbProductGroup.Text)
        For i As Integer = 0 To dtTable.Rows.Count - 1
            comProductType.Items.Add(dtTable.Rows(i).Item(0))
        Next
        'End If
    End Sub

    Private Sub txtApplicationNo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtApplicationNo.KeyPress
        If e.KeyChar <> Chr(Keys.Back) Then
            Dim str As String = txtApplicationNo.Text.Remove(txtApplicationNo.SelectionStart, _
                                                                      txtApplicationNo.SelectionLength).Insert(txtApplicationNo.SelectionStart, e.KeyChar)
            If DataValidation.IntegerOnly(str) = False Then
                e.KeyChar = Chr(Keys.None)
            ElseIf e.KeyChar = Chr(Keys.Space) Then
                e.KeyChar = Chr(Keys.None)
            End If
        End If
    End Sub

    Private Sub txtTerm_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtTerm.KeyPress
        If e.KeyChar <> Chr(Keys.Back) Then
            If DataValidation.IntegerOnly(txtTerm.Text & e.KeyChar) = False Then
                e.KeyChar = Chr(Keys.None)
            ElseIf e.KeyChar = Chr(Keys.Space) Then
                e.KeyChar = Chr(Keys.None)
            ElseIf txtTerm.Text.Length - txtTerm.SelectionLength = 3 Then
                e.KeyChar = Chr(Keys.None)
            ElseIf txtTerm.SelectionLength > 0 Then
                If CInt(txtTerm.Text.Remove(txtTerm.SelectionStart, _
                                            txtTerm.SelectionLength).Insert(txtTerm.SelectionStart, e.KeyChar)) > 360 Then
                    e.KeyChar = Chr(Keys.None)
                End If
            ElseIf CInt(txtTerm.Text.Insert(txtTerm.SelectionStart, e.KeyChar)) > 360 Then
                e.KeyChar = Chr(Keys.None)
            End If
        End If
    End Sub

    Private Sub txtRate_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtRate.KeyPress
        If e.KeyChar <> Chr(Keys.Back) Then
            Dim str As String = txtRate.Text.Remove(txtRate.SelectionStart, _
                                                                      txtRate.SelectionLength).Insert(txtRate.SelectionStart, e.KeyChar)
            If DataValidation.DecimalOnly(str, 2) = False Then
                e.KeyChar = Chr(Keys.None)
            ElseIf e.KeyChar = Chr(Keys.Space) Then
                e.KeyChar = Chr(Keys.None)
            ElseIf CDbl(str) > 100.0 Then
                e.KeyChar = Chr(Keys.None)
            End If
        End If
    End Sub

    Private Sub txtInterestRest_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtInterestRest.KeyPress
        If e.KeyChar <> Chr(Keys.Back) Then
            If DataValidation.IntegerOnly(txtInterestRest.Text & e.KeyChar) = False Then
                e.KeyChar = Chr(Keys.None)
            ElseIf e.KeyChar = Chr(Keys.Space) Then
                e.KeyChar = Chr(Keys.None)
            ElseIf txtInterestRest.Text.Length - txtInterestRest.SelectionLength = 2 Then
                e.KeyChar = Chr(Keys.None)
            ElseIf txtInterestRest.SelectionLength > 0 Then
                If CInt(txtInterestRest.Text.Remove(txtInterestRest.SelectionStart, _
                                                    txtInterestRest.SelectionLength).Insert(txtInterestRest.SelectionStart, e.KeyChar)) > 12 Then
                    e.KeyChar = Chr(Keys.None)
                End If
            ElseIf CInt(txtInterestRest.Text.Insert(txtInterestRest.SelectionStart, e.KeyChar)) > 12 Then
                e.KeyChar = Chr(Keys.None)
            End If
        End If
    End Sub

    Private Sub txtMeetingNo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtMeetingNo.KeyPress
        If e.KeyChar <> Chr(Keys.Back) Then
            If DataValidation.IntegerOnly(txtMeetingNo.Text & e.KeyChar) = False Then
                e.KeyChar = Chr(Keys.None)
            ElseIf e.KeyChar = Chr(Keys.Space) Then
                e.KeyChar = Chr(Keys.None)
            ElseIf txtMeetingNo.Text.Length - txtMeetingNo.SelectionLength = 4 Then
                e.KeyChar = Chr(Keys.None)
            End If
        End If
    End Sub

    Private Sub txtSecurityDescription_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtSecurityDescription.KeyPress
        If txtSecurityDescription.Text.Length = 250 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtDeveloperName_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtDeveloperName.KeyPress
        If txtDeveloperName.Text.Length = 40 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtProjectName_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtProjectName.KeyPress
        If txtProjectName.Text.Length = 50 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtAmount_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtAmount.KeyPress
        If e.KeyChar <> Chr(Keys.Back) Then
            Dim str As String = txtAmount.Text.Remove(txtAmount.SelectionStart, _
                                                     txtAmount.SelectionLength).Insert(txtAmount.SelectionStart, e.KeyChar)
            If DataValidation.DecimalOnly(str, 2) = False Then
                e.KeyChar = Chr(Keys.None)
            ElseIf e.KeyChar = Chr(Keys.Space) Then
                e.KeyChar = Chr(Keys.None)
            End If
        End If
    End Sub

    Private Sub txtSecurityValue_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtSecurityValue.KeyPress
        If e.KeyChar <> Chr(Keys.Back) Then
            Dim str As String = txtSecurityValue.Text.Remove(txtSecurityValue.SelectionStart, _
                                    txtSecurityValue.SelectionLength).Insert(txtSecurityValue.SelectionStart, e.KeyChar)
            If DataValidation.DecimalOnly(str, 2) = False Then
                e.KeyChar = Chr(Keys.None)
            ElseIf e.KeyChar = Chr(Keys.Space) Then
                e.KeyChar = Chr(Keys.None)
            End If
        End If
    End Sub


    Private Sub SaveDataInOldDatabase()
        Dim db As New PrjDataBase
        Dim cmd As System.Data.Common.DbCommand = db.MyCommand
        Dim str As String = ""
        Try
            Dim app As Person = Me.pvtLoan.Client

            str = "'" & Me.pvtLoan.ID & "',"
            str &= "'" & Me.pvtLoan.Client.Name.Name & "',"
            str &= "'" & Me.pvtLoan.SanctionDate & "',"
            str &= "'" & Domain.getProductName(Me.pvtLoan.ProductID) & "',"
            str &= "'" & Me.pvtLoan.SanctionAmount & "',"
            str &= "'" & Domain.getBranchName(Me.pvtLoan.BranchID) & "',"
            str &= "'" & Me.pvtLoan.Client.Address.SingleLineAddress & "',"
            str &= "'" & CInt(Decimal.Round(Me.pvtLoan.LoanTerm / 12)) & "',"
            str &= "'" & Me.pvtLoan.InterestRate & "',"
            str &= "'" & Me.pvtLoan.ProductGroupName & "',"
            str &= "'" & Me.pvtLoan.GenerateACCNumber & "',"
            str &= "'" & app.DateOfBirth & "', "
            str &= "'" & Domain.getOccupationName(app.Occupation) & "', "
            If Me.pvtLoan.Coborrower.Count > 0 Then
                str &= "'" & Me.pvtLoan.Coborrower(0).MySelf.Name.Name & "',"
            Else
                str &= "Null, "
            End If
            str &= "'" & Me.pvtLoan.Client.AdditionalAddress.SingleLineAddress & "',"
            str &= "'" & Domain.getCounselorName(Me.pvtLoan.CounselorID) & "',"
            str &= "'" & Me.pvtLoan.MyProject.DeveloperName & "',"
            If Me.pvtLoan.Security.Count > 0 Then
                str &= "'" & Me.pvtLoan.Security.Item(0).Description & "',"
                str &= "'" & Me.pvtLoan.Security.Item(0).Value & "', "
            Else
                str &= "Null, "
                str &= "Null, "
            End If

            str &= "'" & Domain.getPurposeName(Me.pvtLoan.LoanPurpose) & "', "
            If Me.pvtLoan.SourceID <> "" Then
                str &= "'" & Domain.getSourceName(Me.pvtLoan.SourceID) & "', "
            Else
                str &= "'',"
            End If
            str &= "'" & Me.pvtLoan.InstallmentSize & "', "
            str &= "'" & app.NID & "', "
            str &= "'" & Me.pvtLoan.Client.AlternativePhone & "', "

            Dim FatherName As String = ""
            If app.FatherName.Title <> "" Then
                FatherName = app.FatherName.Title
            End If

            If FatherName <> "" Then
                If app.FatherName.Name <> "" Then
                    FatherName += " " + app.FatherName.Name
                Else
                    FatherName = ""
                End If
            Else
                If app.FatherName.Name <> "" Then
                    FatherName = app.FatherName.Name
                End If
            End If

            str &= "'" & FatherName & "', "


            Dim MotherName As String = ""
            If app.MotherName.Title <> "" Then
                FatherName = app.MotherName.Title
            End If

            If MotherName <> "" Then
                If app.MotherName.Name <> "" Then
                    MotherName += " " + app.MotherName.Name
                Else
                    MotherName = ""
                End If
            Else
                If app.MotherName.Name <> "" Then
                    MotherName = app.MotherName.Name
                End If
            End If


            str &= "'" & MotherName & "', "


            Dim SpouseName As String = ""
            If app.MotherName.Title <> "" Then
                SpouseName = app.SpouseName.Title
            End If

            If SpouseName <> "" Then
                If app.SpouseName.Name <> "" Then
                    SpouseName += " " + app.SpouseName.Name
                Else
                    SpouseName = ""
                End If
            Else
                If app.SpouseName.Name <> "" Then
                    SpouseName = app.SpouseName.Name
                End If
            End If

            str &= "'" & SpouseName & "'"

            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "dbo.SaveLoanInformation " + str
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            db.Close()
        End Try
    End Sub

    Private Function FindItemInCombobox(ByVal item As String, ByRef targetCombobox As ComboBox) As Boolean
        Dim rslt As Boolean = False
        For Each comboItem As String In targetCombobox.Items
            If comboItem = item Then
                rslt = True
                Exit For
            End If
        Next
        Return rslt
    End Function

    Private Sub comClientType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles comClientType.SelectedIndexChanged
        txtClientID.Text = ""
        lblClientName.Text = ""
    End Sub

    Private Sub dgvCoapplicant_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvCoapplicant.CellContentClick

    End Sub

    Private Sub dgvCoapplicant_CellContentDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvCoapplicant.CellContentDoubleClick
        If dgvCoapplicant.RowCount > 0 Then
            Dim coappId As String = dgvCoapplicant.CurrentRow.Cells(0).Value
            If Me.pvtLoan.Valid Then
                Dim counter As Int32 = Me.pvtLoan.Coborrower.Count
                For i As Integer = 0 To counter - 1
                    If Me.pvtLoan.Coborrower.Item(i).MySelf.ID = coappId Then
                        If Me.pvtLoan.Coborrower.Item(i).IsCompany Then
                            Dim form As frmCompany = New frmCompany
                            form.MdiParent = frmHome
                            form.cmdDelete.Visible = False
                            form.Show()
                            form.txtSearch.Text = coappId
                        Else
                            Dim form As frmPerson = New frmPerson
                            form.MdiParent = frmHome
                            form.cmdDelete.Visible = False
                            form.Show()
                            form.txtSearch.Text = coappId
                        End If
                    End If
                Next
            End If
        End If
    End Sub

    Private Sub dgvGuarantor_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvGuarantor.CellContentClick

    End Sub

    Private Sub dgvGuarantor_CellContentDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvGuarantor.CellContentDoubleClick
        If dgvGuarantor.RowCount > 0 Then
            Dim coappId As String = dgvGuarantor.CurrentRow.Cells(0).Value
            Dim counter As Integer = Me.pvtLoan.Guarantor.Count
            For i As Integer = 0 To counter - 1
                If Me.pvtLoan.Guarantor.Item(i).MySelf.ID = coappId Then
                    If Me.pvtLoan.Guarantor.Item(i).IsCompany Then
                        Dim form As frmCompany = New frmCompany
                        form.MdiParent = frmHome
                        form.cmdDelete.Visible = False
                        form.Show()
                        form.txtSearch.Text = coappId
                    Else
                        Dim form As frmPerson = New frmPerson
                        form.MdiParent = frmHome
                        form.cmdDelete.Visible = False
                        form.Show()
                        form.txtSearch.Text = coappId
                    End If
                End If
            Next
        End If
    End Sub
End Class