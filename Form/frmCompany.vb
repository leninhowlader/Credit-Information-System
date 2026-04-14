Imports IntegratedSystem.Company
Imports IntegratedSystem.Domain
Imports IntegratedSystem.DataValidation

Public Class frmCompany
    Private pvtUser As User
    Private company As New Company
    Private parnForm As New Form
    Private rtnOpt As Integer = 0 ' this opt is required when a parent form has several controls to invoke this child form

    'Public Sub New()
    '    InitializeComponent()
    'End Sub
    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property
    Private Property SenderForm() As Form
        Get
            Return Me.parnForm
        End Get
        Set(ByVal value As Form)
            Me.parnForm = value
        End Set
    End Property
    Public Sub SetParentForm(ByRef parn As Form, ByVal Opt As Integer)
        If Not parn Is Nothing Then
            Me.SenderForm = parn
            Me.rtnOpt = Opt
        End If
    End Sub

    Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If Not (components Is Nothing) Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub

    Private Sub frmClient_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        initializeDGVSearchResult()
        LoadComboItemList()

        txtTitle.ForeColor = Color.Gray
        txtTradeName.ForeColor = Color.Gray
        txtContactPerson.ForeColor = Color.Gray
        LockComponent(True)

        Try
            If Not Me.pvtUser.IsPermitted("Add Company") Then cmdAdd.Visible = False
            If Not Me.pvtUser.IsPermitted("Edit Company") Then cmdEdit.Visible = False
            If Not Me.pvtUser.IsPermitted("Delete Company") Then cmdDelete.Visible = False
        Catch ex As Exception
            cmdAdd.Visible = False
            cmdEdit.Visible = False
        End Try

        If Me.cmdAdd.Visible AndAlso Me.cmdEdit.Visible AndAlso (Not Me.cmdDelete.Visible) Then
            Me.cmdAdd.Left = Me.cmdEdit.Left
            Me.cmdEdit.Left = Me.cmdDelete.Left
        ElseIf Me.cmdAdd.Visible AndAlso (Not Me.cmdEdit.Visible) AndAlso (Not Me.cmdDelete.Visible) Then
            Me.cmdAdd.Left = Me.cmdDelete.Left
        ElseIf (Not Me.cmdAdd.Visible) AndAlso Me.cmdEdit.Visible AndAlso (Not Me.cmdDelete.Visible) Then
            Me.cmdEdit.Left = Me.cmdDelete.Left
        ElseIf Me.cmdAdd.Visible AndAlso (Not Me.cmdEdit.Visible) AndAlso Me.cmdDelete.Visible Then
            Me.cmdAdd.Left = Me.cmdEdit.Left
        End If
    End Sub

    Private Sub LoadComboItemList()
        Dim dtTable As New DataTable

        dtTable = getSectorTypeList()
        If dtTable IsNot Nothing Then
            For i As Integer = 0 To dtTable.Rows.Count - 1
                comSectorType.Items.Add(dtTable.Rows(i).Item(0).ToString)
            Next
        End If

        dtTable = getSectorList()
        If dtTable IsNot Nothing Then
            For i As Integer = 0 To dtTable.Rows.Count - 1
                comSectorName.Items.Add(dtTable.Rows(i).Item(0).ToString)
            Next
        End If

        comLegalForm.Items.Clear()
        dtTable = getLegalFormList()
        If dtTable IsNot Nothing Then
            For i As Integer = 0 To dtTable.Rows.Count - 1
                comLegalForm.Items.Add(dtTable.Rows(i).Item(0).ToString)
            Next
        End If

        dtTable = getDistrictList()
        If dtTable IsNot Nothing Then
            For i As Integer = 0 To dtTable.Rows.Count - 1
                comBusinessDist.Items.Add(dtTable.Rows(i).Item(0).ToString)
                comAdditionalDist.Items.Add(dtTable.Rows(i).Item(0).ToString)
            Next
        End If

        dtTable = getSHRoleList()
        If dtTable IsNot Nothing Then
            For i As Integer = 0 To dtTable.Rows.Count - 1
                comRole.Items.Add(dtTable.Rows(i).Item(0))
            Next
        End If
    End Sub
    Private Sub SetInitColor()
        txtTitle.Text = "[Title]"
        txtTradeName.Text = "[Trade Name]"

        txtTitle.ForeColor = Color.Black
        txtTradeName.ForeColor = Color.Black

        lblCompanyName.ForeColor = Color.Black
        lblSectorType.ForeColor = Color.Black
        lblBusinessType.ForeColor = Color.Black
        lblSectorName.ForeColor = Color.Black
        lblLegalForm.ForeColor = Color.Black
        lblTIN.ForeColor = Color.Black
        lblBusinessStrAdd.ForeColor = Color.Black
        lblBusinessDistrict.ForeColor = Color.Black
        lblBusinessThana.ForeColor = Color.Black
        lblBusinessPostOffice.ForeColor = Color.Black
        lblBusinessCountry.ForeColor = Color.Black
        lblAdditionalDistrict.ForeColor = Color.Black
        lblAdditionalThana.ForeColor = Color.Black
        lblAdditionalPostOffice.ForeColor = Color.Black
        lblAdditionalCountry.ForeColor = Color.Black
        lblCompanyPhone1.ForeColor = Color.Black
        lblCompanyPhone2.ForeColor = Color.Black
    End Sub

    Private Sub StepTakenToBlankField()
        If txtTitle.Text.Trim = "" Then
            txtTitle.Text = "[Title]"
            txtTitle.ForeColor = Color.Gray
        Else
            txtTitle.ForeColor = Color.Black
        End If

        If txtTradeName.Text.Trim = "" Then
            txtTradeName.Text = "[Trade Name]"
            txtTradeName.ForeColor = Color.Gray
            lblCompanyName.ForeColor = Color.Red
        Else
            txtTradeName.ForeColor = Color.Black
            lblCompanyName.ForeColor = Color.Black
        End If

        If comSectorType.Text.Trim = "" Then
            lblSectorType.ForeColor = Color.Red
        Else
            lblSectorType.ForeColor = Color.Black
        End If

        If comBusinessType.Text.Trim = "" Then
            lblBusinessType.ForeColor = Color.Red
        Else
            lblBusinessType.ForeColor = Color.Black
        End If

        If comSectorName.Text.Trim = "" Then
            lblSectorName.ForeColor = Color.Red
        Else
            lblSectorName.ForeColor = Color.Black
        End If

        If comLegalForm.Text.Trim = "" Then
            lblLegalForm.ForeColor = Color.Red
        Else
            lblLegalForm.ForeColor = Color.Black
        End If

        If txtTIN.Text.Trim = "" Then
            lblTIN.ForeColor = Color.Red
        Else
            lblTIN.ForeColor = Color.Black
        End If

        If txtBusinesStrAdd.Text.Trim = "" Then
            lblBusinessStrAdd.ForeColor = Color.Red
        Else
            lblBusinessStrAdd.ForeColor = Color.Black
        End If

        If comBusinessDist.Text.Trim = "" Then
            lblBusinessDistrict.ForeColor = Color.Red
        Else
            lblBusinessDistrict.ForeColor = Color.Black
        End If

        If comBusinessThana.Text.Trim = "" Then
            lblBusinessThana.ForeColor = Color.Red
        Else
            lblBusinessThana.ForeColor = Color.Black
        End If

        If comBusinessPostOffice.Text = "" Then
            lblBusinessPostOffice.ForeColor = Color.Red
        Else
            lblBusinessPostOffice.ForeColor = Color.Black
        End If

        If txtBusinessCountry.Text.Trim = "" Then
            lblBusinessCountry.ForeColor = Color.Red
        Else
            lblBusinessCountry.ForeColor = Color.Black
        End If

        If txtAdditionalStrAdd.Text.Trim <> "" Then
            If comAdditionalDist.Text.Trim = "" Then
                lblAdditionalDistrict.ForeColor = Color.Red
            Else
                lblAdditionalDistrict.ForeColor = Color.Black
            End If

            If comAdditionalThana.Text.Trim = "" Then
                lblAdditionalThana.ForeColor = Color.Red
            Else
                lblAdditionalThana.ForeColor = Color.Black
            End If

            If comAdditionalPostOffice.Text.Trim = "" Then
                lblAdditionalPostOffice.ForeColor = Color.Red
            Else
                lblAdditionalPostOffice.ForeColor = Color.Black
            End If

            If txtAdditionalCountry.Text = "" Then
                lblAdditionalCountry.ForeColor = Color.Red
            Else
                lblAdditionalCountry.ForeColor = Color.Black
            End If
        Else
            lblAdditionalDistrict.ForeColor = Color.Black
            lblAdditionalThana.ForeColor = Color.Black
            lblAdditionalPostOffice.ForeColor = Color.Black
            lblAdditionalCountry.ForeColor = Color.Black
        End If

        If txtPhoneNo1.Text.Trim = "" AndAlso txtPhoneNo2.Text = "" Then
            lblCompanyPhone1.ForeColor = Color.Red
            lblCompanyPhone2.ForeColor = Color.Red
        Else
            lblCompanyPhone1.ForeColor = Color.Black
            lblCompanyPhone2.ForeColor = Color.Black
        End If
    End Sub
    Private Sub ClearContent()
        txtCompanyID.Text = ""
        txtTitle.Text = "[Title]"
        txtTitle.ForeColor = Color.Gray
        txtTradeName.Text = "[Trade Name]"
        txtTradeName.ForeColor = Color.Gray
        comSectorType.SelectedIndex = -1
        comBusinessType.SelectedIndex = -1
        comSectorName.SelectedIndex = -1
        comLegalForm.SelectedIndex = -1
        txtTIN.Text = ""
        txtContactPerson.Text = ""
        txtCPhone.Text = ""
        txtCPosition.Text = ""
        txtCEmail.Text = ""
        txtBusinesStrAdd.Text = ""
        comBusinessDist.SelectedIndex = -1
        comBusinessThana.SelectedIndex = -1
        comBusinessPostOffice.SelectedIndex = -1
        txtBusinessPostalCode.Text = ""
        txtBusinessCountry.Text = ""
        txtBusinessCountry.Text = ""
        txtAdditionalStrAdd.Text = ""
        comAdditionalDist.SelectedIndex = -1
        comAdditionalThana.SelectedIndex = -1
        comAdditionalPostOffice.Text = ""
        txtAdditionalPostalCode.Text = ""
        txtAdditionalCountry.Text = ""
        txtPhoneNo1.Text = ""
        txtPhoneNo2.Text = ""
        txtFax.Text = ""
        EmailAddress.Text = ""

        txtSharholderID.Text = ""
        comRole.SelectedIndex = -1
        dgvShareholder.DataSource = Nothing
    End Sub

    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
        If cmdClose.Text = "Close" Then
            Close()
        ElseIf cmdClose.Text = "Cancel" Then
            If cmdEdit.Enabled = True Then
                cmdEdit.Text = "Edit"
                cmdClose.Text = "Close"
                cmdDelete.Enabled = True
                cmdAdd.Enabled = True
                LockComponent(True)
            ElseIf cmdAdd.Enabled = True Then
                cmdEdit.Enabled = True
                cmdDelete.Enabled = True
                cmdClose.Text = "Close"
                cmdAdd.Text = "Add"
                LockComponent(True)
                dgvSearchResult_SelectionChanged(sender, e)
            End If
        End If
    End Sub

    Public Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        If txtSearch.Text.Trim <> "" Then
            Dim SearchOption As String = ""

            If rdbCompanyID.Checked Then
                SearchOption = "CompanyID"
            ElseIf rdbCompanyName.Checked Then
                SearchOption = "CompanyName"
            ElseIf rdbLoanRefNo.Checked Then
                SearchOption = "LoanRefNo"
            ElseIf rdbDepositRefNo.Checked Then
                SearchOption = "DepositRefNo"
            End If

            dgvSearchResult.DataSource = Me.company.Search(txtSearch.Text.Trim, SearchOption)
            If dgvSearchResult.Rows.Count = 0 Then ClearContent()
        End If
    End Sub

    Private Sub txtTitle_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTitle.GotFocus
        If txtTitle.Text = "[Title]" Then
            txtTitle.Text = ""
            txtTitle.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtTitle_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtTitle.KeyPress
        If txtTitle.Text.Length = 20 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtTitle_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTitle.LostFocus
        If txtTitle.Text = "" Then
            txtTitle.Text = "[Title]"
            txtTitle.ForeColor = Color.Gray
        End If

    End Sub

    'Private Sub txtname_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTradeName.Click
    '    If txtTradeName.Text = "[Trade Name]" Then
    '        txtTradeName.Text = ""
    '        txtTradeName.ForeColor = Color.Black
    '    End If

    'End Sub

    Private Sub txtTradeName_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTradeName.GotFocus
        If txtTradeName.Text = "[Trade Name]" Then
            txtTradeName.Text = ""
            txtTradeName.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtTradeName_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtTradeName.KeyPress
        If txtTradeName.Text.Length = 120 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtname_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTradeName.LostFocus
        If txtTradeName.Text = "" Then
            txtTradeName.Text = "[Trade Name]"
            txtTradeName.ForeColor = Color.Gray
        End If
    End Sub


    Private Sub txtFatherName_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtContactPerson.Click
        If txtContactPerson.Text = "[Name]" Then
            txtContactPerson.Text = ""
            txtContactPerson.ForeColor = Color.Black
        End If

    End Sub

    Private Sub txtContactPerson_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtContactPerson.KeyPress
        If txtContactPerson.Text.Trim.Length = 40 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtFatherName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtContactPerson.LostFocus
        If txtContactPerson.Text = "" Then
            txtContactPerson.Text = "[Name]"
            txtContactPerson.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub cmdEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdEdit.Click
        If cmdEdit.Text = "Edit" Then
            cmdEdit.Text = "Update"
            cmdClose.Text = "Cancel"
            cmdDelete.Enabled = False
            cmdAdd.Enabled = False
            LockComponent(False)

        ElseIf cmdEdit.Text = "Update" Then
            ReloadCompanyData()

            If Me.company.Update() Then
                Dim userlog As UserLog = New UserLog(Me.pvtUser, Me.pvtUser.GetTask("Edit Company"), "Company having reference no '" & Me.company.ID & "' has been edited.")
                userlog.Add()

                MsgBox("The company has been edited successfully.", MsgBoxStyle.Information, Me.Text)
                LockComponent(True)
                cmdEdit.Text = "Edit"
                cmdClose.Text = "Close"
                cmdDelete.Enabled = True
                cmdAdd.Enabled = True

            Else
                MsgBox("Not Succeed!")
            End If

        End If
    End Sub
    Private Sub ReloadCompanyData()
        If txtTitle.Text.Trim <> "[Title]" Then
            Me.company.Name.Title = txtTitle.Text.Trim
        Else
            Me.company.Name.Title = ""
        End If

        If txtTitle.Text.Trim <> "[Trade Name]" Then
            Me.company.Name.Name = txtTradeName.Text.Trim
        Else
            Me.company.Name.Name = ""
        End If

        If comSectorType.Text.Trim = "" Then
            Me.company.SectorType = 0
        Else
            Me.company.SectorType = getSectorTypeCode(comSectorType.Text.Trim)
        End If
        Me.company.BusinessType = comBusinessType.Text.Trim
        If comSectorName.Text.Trim = "" Then
            Me.company.SectorCode = 0
        Else
            Me.company.SectorCode = getSectorCode(comSectorName.Text.Trim)
        End If
        If comLegalForm.Text.Trim = "" Then
            Me.company.LegalForm = 0
        Else
            Me.company.LegalForm = getLegalFormCode(comLegalForm.Text.Trim)
        End If
        Me.company.TIN = txtTIN.Text.Trim
        Me.company.ContactPersonName = txtContactPerson.Text.Trim
        Me.company.ContactPersonPhone = txtCPhone.Text.Trim
        Me.company.ContactPersonPosition = txtCPosition.Text.Trim
        Me.company.ContactPersonEmail = txtCEmail.Text.Trim
        Me.company.Address.StreetAddress = txtBusinesStrAdd.Text.Trim
        Me.company.Address.District = comBusinessDist.Text.Trim
        Me.company.Address.PoliceStation = comBusinessThana.Text.Trim
        Me.company.Address.PostOffice = comBusinessPostOffice.Text.Trim
        Me.company.Address.PostCode = txtBusinessPostalCode.Text.Trim
        Me.company.Address.CountryCode = txtBusinessCountry.Text.Trim
        Me.company.AdditionalAddress.StreetAddress = txtAdditionalStrAdd.Text.Trim
        Me.company.AdditionalAddress.District = comAdditionalDist.Text.Trim
        Me.company.AdditionalAddress.PoliceStation = comAdditionalThana.Text.Trim
        Me.company.AdditionalAddress.PostOffice = comAdditionalPostOffice.Text.Trim
        Me.company.AdditionalAddress.PostCode = txtAdditionalPostalCode.Text.Trim
        Me.company.AdditionalAddress.CountryCode = txtAdditionalCountry.Text.Trim
        Me.company.Phone = txtPhoneNo1.Text.Trim
        Me.company.AlternativePhone = txtPhoneNo2.Text.Trim
        Me.company.Fax = txtFax.Text.Trim
        Me.company.Email = EmailAddress.Text.Trim
    End Sub

    Private Sub cmdBrowse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdBrowse.Click
        If chkCompany.Checked = True Then
            Dim chdForm As New frmCompany
            chdForm.MdiParent = frmHome
            chdForm.SetParentForm(Me, 1)
            chdForm.cmdDelete.Text = "Select"
            chdForm.Show()
        Else
            Dim chdForm As New frmPerson
            chdForm.MdiParent = frmHome
            chdForm.SetParentForm(Me, 1)
            chdForm.cmdDelete.Text = "Select"
            chdForm.Show()
        End If

    End Sub

    Private Sub initializeDGVSearchResult(Optional ByVal SearchKey As String = "", Optional ByVal SearchOption As String = "")
        Dim dtTable As New DataTable
        dtTable = Me.company.Search(SearchKey, SearchOption)

        If dtTable IsNot Nothing Then
            dgvSearchResult.DataSource = dtTable
            With dgvSearchResult
                .Columns(0).HeaderText = "Company ID"
                .Columns(0).Width = 100
                .Columns("CompanyID").DisplayIndex = 0

                .Columns(1).HeaderText = "Company Name"
                .Columns(1).Width = 255
                .Columns("Name").DisplayIndex = 1
            End With
        End If
    End Sub

    Private Sub rdbCompanyID_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles rdbCompanyID.MouseClick
        If rdbCompanyID.Checked Then
            initializeDGVSearchResult()
            txtSearch.Text = ""
            txtSearch.Focus()
        End If
    End Sub

    Private Sub rdbDepositRefNo_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles rdbDepositRefNo.MouseClick
        If rdbDepositRefNo.Checked Then
            initializeDGVSearchResult(, "DepositRefNo")
            txtSearch.Text = ""
            txtSearch.Focus()
        End If
    End Sub

    Private Sub rdbLoanRefNo_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles rdbLoanRefNo.MouseClick
        If rdbLoanRefNo.Checked Then
            initializeDGVSearchResult(, "LoanRefNo")
            txtSearch.Text = ""
            txtSearch.Focus()
        End If
    End Sub

    Private Sub rdbCompanyName_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles rdbCompanyName.MouseClick
        If rdbCompanyName.Checked Then
            initializeDGVSearchResult()
            txtSearch.Text = ""
            txtSearch.Focus()
        End If
    End Sub

    Private Sub dgvSearchResult_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvSearchResult.CellClick

    End Sub

    Private Sub LockComponent(ByVal [ReadOnly] As Boolean)
        txtTitle.ReadOnly = [ReadOnly]
        txtTradeName.ReadOnly = [ReadOnly]
        txtTIN.ReadOnly = [ReadOnly]
        txtContactPerson.ReadOnly = [ReadOnly]
        txtCPhone.ReadOnly = [ReadOnly]
        txtCPosition.ReadOnly = [ReadOnly]
        txtCEmail.ReadOnly = [ReadOnly]
        txtBusinesStrAdd.ReadOnly = [ReadOnly]
        txtAdditionalStrAdd.ReadOnly = [ReadOnly]
        txtPhoneNo1.ReadOnly = [ReadOnly]
        txtPhoneNo2.ReadOnly = [ReadOnly]
        txtFax.ReadOnly = [ReadOnly]
        EmailAddress.ReadOnly = [ReadOnly]

        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comSectorType, [ReadOnly])
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comBusinessType, [ReadOnly])
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comSectorName, [ReadOnly])
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comLegalForm, [ReadOnly])
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comBusinessDist, [ReadOnly])
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comBusinessThana, [ReadOnly])
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comBusinessPostOffice, [ReadOnly])
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comAdditionalDist, [ReadOnly])
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comAdditionalThana, [ReadOnly])
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comAdditionalPostOffice, [ReadOnly])
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comRole, [ReadOnly])

        dgvSearchResult.Enabled = [ReadOnly]
        grbSearchOption.Enabled = [ReadOnly]

        cmdAddSholder.Enabled = Not [ReadOnly]
        cmdDeleteSHolder.Enabled = Not [ReadOnly]
        txtSharholderID.ReadOnly = [ReadOnly]
        cmdBrowse.Enabled = Not [ReadOnly]
        chkCompany.Enabled = Not [ReadOnly]

        If Not [ReadOnly] Then
            Me.comSectorType.DropDownStyle = ComboBoxStyle.DropDownList
            Me.comBusinessType.DropDownStyle = ComboBoxStyle.DropDownList
            Me.comSectorName.DropDownStyle = ComboBoxStyle.DropDownList
            Me.comLegalForm.DropDownStyle = ComboBoxStyle.DropDownList
            Me.comBusinessDist.DropDownStyle = ComboBoxStyle.DropDownList
            Me.comBusinessThana.DropDownStyle = ComboBoxStyle.DropDownList
            Me.comBusinessPostOffice.DropDownStyle = ComboBoxStyle.DropDownList
            Me.comAdditionalDist.DropDownStyle = ComboBoxStyle.DropDownList
            Me.comAdditionalThana.DropDownStyle = ComboBoxStyle.DropDownList
        End If
    End Sub

    Private Sub comBusinessThana_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles comBusinessThana.SelectedIndexChanged
        Dim dtTable As New DataTable
        If comBusinessThana.Text <> "" Then
            comBusinessPostOffice.Items.Clear()
            txtBusinessPostalCode.Text = ""
            dtTable = getPostOfficeList(, comBusinessDist.Text, comBusinessThana.Text)
            If dtTable IsNot Nothing Then
                For i As Integer = 0 To dtTable.Rows.Count - 1
                    comBusinessPostOffice.Items.Add(dtTable.Rows(i).Item(0).ToString)
                Next
            End If
        End If
    End Sub

    Private Sub comBusinessPostOffice_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles comBusinessPostOffice.SelectedIndexChanged
        Dim PostCode As String = ""
        If comBusinessPostOffice.Text <> "" Then
            PostCode = getPostCode(comBusinessPostOffice.Text, , comBusinessDist.Text, comBusinessThana.Text)
            txtBusinessPostalCode.Text = PostCode
        End If
    End Sub

    Private Sub comBusinessDist_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles comBusinessDist.SelectedIndexChanged
        Dim dtTable As New DataTable
        If comBusinessDist.Text.Trim <> "" Then
            comBusinessThana.Items.Clear()
            comBusinessPostOffice.Items.Clear()
            txtBusinessPostalCode.Text = ""
            dtTable = getPoliceStationList(, comBusinessDist.Text)
            If dtTable IsNot Nothing Then
                For i As Integer = 0 To dtTable.Rows.Count - 1
                    comBusinessThana.Items.Add(dtTable.Rows(i).Item(0).ToString)
                Next
            End If
            txtBusinessCountry.Text = getDisCountryName(comBusinessDist.Text.Trim)
        End If
    End Sub

    Private Sub comAdditionalDist_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles comAdditionalDist.SelectedIndexChanged
        Dim dtTable As New DataTable
        If comAdditionalDist.Text <> "" Then
            comAdditionalThana.Items.Clear()
            comAdditionalPostOffice.Items.Clear()
            txtAdditionalPostalCode.Text = ""
            dtTable = getPoliceStationList(, comAdditionalDist.Text)
            If dtTable IsNot Nothing Then
                For i As Integer = 0 To dtTable.Rows.Count - 1
                    comAdditionalThana.Items.Add(dtTable.Rows(i).Item(0).ToString)
                Next
            End If
            txtAdditionalCountry.Text = getDisCountryName(comAdditionalDist.Text.Trim)
        End If
    End Sub

    Private Sub comAdditionalThana_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles comAdditionalThana.SelectedIndexChanged
        Dim dtTable As New DataTable
        If comAdditionalThana.Text <> "" Then
            comAdditionalPostOffice.Items.Clear()
            txtAdditionalPostalCode.Text = ""
            dtTable = getPostOfficeList(, comAdditionalDist.Text, comAdditionalThana.Text)
            If dtTable IsNot Nothing Then
                For i As Integer = 0 To dtTable.Rows.Count - 1
                    comAdditionalPostOffice.Items.Add(dtTable.Rows(i).Item(0).ToString)
                Next
            End If
        End If
    End Sub

    Private Sub comAdditionalPostOffice_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles comAdditionalPostOffice.SelectedIndexChanged
        Dim PostCode As String = ""
        If comAdditionalPostOffice.Text <> "" Then
            PostCode = getPostCode(comAdditionalPostOffice.Text, , comAdditionalDist.Text, comAdditionalThana.Text)
            txtAdditionalPostalCode.Text = PostCode
        End If
    End Sub


    Private Sub dgvSearchResult_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgvSearchResult.SelectionChanged
        If dgvSearchResult.RowCount > 0 Then
            Dim comId As String = dgvSearchResult.CurrentRow.Cells(0).Value.ToString

            Me.company = New Company(comId)
            txtCompanyID.Text = Me.company.ID
            txtTitle.Text = Me.company.Name.Title
            txtTradeName.Text = Me.company.Name.Name

            'Sector Type
            Dim sectorType As String = getSectorTypeDesc(Me.company.SectorType)
            If sectorType <> "" Then
                comSectorType.Text = sectorType
            Else
                comSectorType.SelectedIndex = -1
            End If

            'Business Type
            comBusinessType.Text = Me.company.BusinessType

            'Sector Name
            Dim sectorName As String = getSectorDescription(Me.company.SectorCode)
            If sectorName <> "" Then
                comSectorName.Text = sectorName
            Else
                comSectorName.SelectedIndex = -1
            End If

            'Legal Form 
            Dim legalForm As String = getLegalForm(Me.company.LegalForm)
            If legalForm <> "" Then
                comLegalForm.Text = getLegalForm(Me.company.LegalForm)
            Else
                comLegalForm.SelectedIndex = -1
            End If

            txtTIN.Text = Me.company.TIN
            txtContactPerson.Text = Me.company.ContactPersonName
            txtCPhone.Text = Me.company.ContactPersonPhone
            txtCPosition.Text = Me.company.ContactPersonPosition
            txtCEmail.Text = Me.company.ContactPersonEmail
            txtBusinesStrAdd.Text = Me.company.Address.StreetAddress
            comBusinessDist.Text = Me.company.Address.District
            comBusinessThana.Text = Me.company.Address.PoliceStation
            comBusinessPostOffice.Text = Me.company.Address.PostOffice
            txtBusinessPostalCode.Text = Me.company.Address.PostCode
            txtBusinessCountry.Text = getCountryName(Me.company.Address.CountryCode)
            'txtBusinessCountry.Text = getCountryName(cmp.Address.CountryCode)

            txtAdditionalStrAdd.Text = Me.company.AdditionalAddress.StreetAddress
            comAdditionalDist.Text = Me.company.AdditionalAddress.District
            comAdditionalThana.Text = Me.company.AdditionalAddress.PoliceStation
            comAdditionalPostOffice.Text = Me.company.AdditionalAddress.PostOffice
            txtAdditionalPostalCode.Text = Me.company.AdditionalAddress.PostCode
            txtAdditionalCountry.Text = getCountryName(Me.company.AdditionalAddress.CountryCode)

            txtPhoneNo1.Text = Me.company.Phone
            txtPhoneNo2.Text = Me.company.AlternativePhone
            txtFax.Text = Me.company.Fax
            EmailAddress.Text = Me.company.Email


            dgvShareholder.DataSource = Me.company.ShareholderListAsDatatable

            With dgvShareholder
                .Columns(0).HeaderText = "Shareholder ID"
                .Columns(0).Width = 116
                .Columns(0).DisplayIndex = 0

                .Columns(1).HeaderText = "Name"
                .Columns(1).Width = 200
                .Columns(1).DisplayIndex = 1

                .Columns(2).HeaderText = "Role"
                .Columns(2).Width = 225
                .Columns(2).DisplayIndex = 2
            End With

            StepTakenToBlankField()
            LockComponent(True)
        End If
    End Sub

    Private Sub cmdAddSholder_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddSholder.Click
        If txtSharholderID.Text.Trim = "" Then
            MsgBox("Please enter Shareholder ID.")
        ElseIf comRole.Text.Trim = "" Then
            MsgBox("Please select a role from the list.")
        Else
            If dgvShareholder.Rows.Count > 0 Then
                For i As Integer = 0 To dgvShareholder.Rows.Count - 1
                    If dgvShareholder.Rows(i).Cells(0).Value.ToString = txtSharholderID.Text.Trim Then
                        MsgBox("This Shareholder/Owner has already been added to the list.")
                        txtSharholderID.Text = ""
                        comRole.SelectedIndex = -1
                        Exit Sub
                    End If
                Next
            End If

            Dim id As String = txtSharholderID.Text.Trim
            Dim role As Integer = getShareholderRoleCode(comRole.Text.Trim)
            Dim isCompany As Boolean = chkCompany.Checked

            Dim shareholder As New Shareholder(Me.company, id, isCompany, role)

            Me.company.AddShareholderToList(shareholder)
            dgvShareholder.DataSource = Me.company.ShareholderListAsDatatable

            With dgvShareholder
                .Columns(0).HeaderText = "Shareholder ID"
                .Columns(0).Width = 200
                .Columns(0).DisplayIndex = 0

                .Columns(1).HeaderText = "Name"
                .Columns(1).Width = 250
                .Columns(1).DisplayIndex = 1

                .Columns(2).HeaderText = "Role"
                .Columns(2).Width = 100
                .Columns(2).DisplayIndex = 2
            End With

            txtSharholderID.Text = ""
            comRole.SelectedIndex = -1
        End If
    End Sub

    Private Sub cmdDeleteSHolder_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDeleteSHolder.Click

        If dgvShareholder.Rows.Count > 0 Then

            If MsgBox("Do you want to delete this shareholder?", MsgBoxStyle.YesNo) = MsgBoxResult.No Then
                Exit Sub
            Else

                Dim id As String = dgvShareholder.CurrentRow.Cells(0).Value
                Me.company.DeleteShareholderFromList(id)

                dgvShareholder.DataSource = Me.company.ShareholderListAsDatatable

                With dgvShareholder
                    .Columns(0).HeaderText = "Shareholder ID"
                    .Columns(0).Width = 200
                    .Columns(0).DisplayIndex = 0

                    .Columns(1).HeaderText = "Name"
                    .Columns(1).Width = 250
                    .Columns(1).DisplayIndex = 1

                    .Columns(2).HeaderText = "Role in Company"
                    .Columns(2).Width = 100
                    .Columns(2).DisplayIndex = 2
                End With
            End If
        End If
    End Sub

    Private Sub cmdAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAdd.Click
        If cmdAdd.Text = "Add" Then
            Me.company = New Company()
            cmdAdd.Text = "Save"
            cmdClose.Text = "Cancel"
            cmdEdit.Enabled = False
            cmdDelete.Enabled = False
            SetInitColor()
            ClearContent()
            LockComponent(False)
        ElseIf cmdAdd.Text = "Save" Then

            If txtTradeName.Text.Trim = "[Trade Name]" Or txtTradeName.Text.Trim = "" Then
                MsgBox("Trade Name field is empty! Please enter Trade Name.")
                tbcCompanyInfo.SelectTab(0)
                txtTradeName.Focus()
            ElseIf comSectorType.Text.Trim = "" Then
                MsgBox("Sector Type is empty! Please select Sector Type.")
                tbcCompanyInfo.SelectTab(0)
                comSectorType.Focus()
            ElseIf comBusinessType.Text.Trim = "" Then
                MsgBox("Business Type is empty! Please select Business Type.")
                tbcCompanyInfo.SelectTab(0)
                comBusinessType.Focus()
            ElseIf comSectorName.Text.Trim = "" Then
                MsgBox("Sector Name is empty! Please select Sector Name.")
                tbcCompanyInfo.SelectTab(0)
                comSectorName.Focus()
            ElseIf comLegalForm.Text.Trim = "" Then
                MsgBox("Legal Form is empty! Please select Legal Form.")
                tbcCompanyInfo.SelectTab(0)
                comLegalForm.Focus()
            ElseIf txtTIN.Text.Trim = "" AndAlso (Domain.getLegalFormCode(comLegalForm.Text) = 3 _
                                                  OrElse Domain.getLegalFormCode(comLegalForm.Text.Trim) = 4) Then
                MsgBox("Tax Identification Number is empty! Please enter TIN.")
                tbcCompanyInfo.SelectTab(0)
                txtTIN.Focus()
            ElseIf Not DataValidation.TIN(txtTIN.Text.Trim) Then
                MsgBox("TIN is in wrong formate. Please correct TIN.")
                tbcCompanyInfo.SelectTab(0)
                txtTIN.Focus()
            ElseIf Not DataValidation.Email(txtCEmail.Text.Trim) Then
                MsgBox("Email is in wrong format. Please correct Email Address.")
                tbcCompanyInfo.SelectTab(0)
                txtCEmail.Focus()
            ElseIf txtBusinesStrAdd.Text.Trim = "" Then
                MsgBox("Street Address is empty! Please enter street address.")
                tbcCompanyInfo.SelectTab(1)
                txtBusinesStrAdd.Focus()
            ElseIf comBusinessDist.Text.Trim = "" Then
                MsgBox("District is empty! Please select district.")
                tbcCompanyInfo.SelectTab(1)
                comBusinessDist.Focus()
            ElseIf comBusinessThana.Text.Trim = "" Then
                MsgBox("Thana is empty! Please select Thana.")
                tbcCompanyInfo.SelectTab(1)
                comBusinessThana.Focus()
            ElseIf comBusinessPostOffice.Text.Trim = "" Then
                MsgBox("Post Office is empty! Please select select Post Office.")
                tbcCompanyInfo.SelectTab(1)
                comBusinessPostOffice.Focus()
            ElseIf txtAdditionalStrAdd.Text.Trim <> "" AndAlso comAdditionalDist.Text.Trim = "" Then
                MsgBox("District is empty! Please select District.")
                tbcCompanyInfo.SelectTab(1)
                comAdditionalDist.Focus()
            ElseIf txtAdditionalStrAdd.Text.Trim <> "" AndAlso comAdditionalThana.Text.Trim = "" Then
                MsgBox("Thana is empty! Please select Thana.")
                tbcCompanyInfo.SelectTab(1)
                comAdditionalThana.Focus()
            ElseIf txtAdditionalStrAdd.Text.Trim <> "" AndAlso comAdditionalPostOffice.Text.Trim = "" Then
                MsgBox("Post Office is empty! Please select Post Office.")
                tbcCompanyInfo.SelectTab(1)
                comAdditionalPostOffice.Focus()
            ElseIf txtPhoneNo1.Text.Trim = "" AndAlso txtPhoneNo2.Text.Trim = "" Then
                MsgBox("Please enter at least one phone number.")
                tbcCompanyInfo.SelectTab(1)
                txtPhoneNo1.Focus()
            ElseIf EmailAddress.Text.Trim <> "" AndAlso Not DataValidation.Email(EmailAddress.Text.Trim) Then
                MsgBox("Email is in wrong format. Please correct Email Address.")
                tbcCompanyInfo.SelectTab(1)
                EmailAddress.Focus()
            Else

                ReloadCompanyData()
                If Me.company.Insert Then
                    Dim userlog As UserLog = New UserLog(Me.pvtUser, Me.pvtUser.GetTask("Add Company"), "New company has been added. Reference id is '" & Me.company.ID & "'.")
                    userlog.Add()

                    txtSearch.Text = Me.company.ID
                    'initializeDGVSearchResult(Me.company.ID, "CompanyID")
                    cmdAdd.Text = "Add"
                    cmdClose.Text = "Close"
                    cmdEdit.Enabled = True
                    cmdDelete.Enabled = True
                    LockComponent(True)

                    MsgBox("The company has been added successfully.", MsgBoxStyle.Information, Me.Text)
                End If

            End If
        End If
    End Sub

    Private Sub cmdDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDelete.Click
        If cmdDelete.Text = "Select" Then
            If Me.parnForm.Name.ToLower = "frmcompany" Then
                parnForm.Controls.Item("tbcCompanyInfo").Controls.Item("TabPage3").Controls.Item("txtSharholderID").Text = txtCompanyID.Text
            ElseIf Me.parnForm.Name.ToLower = "frmloan" Then
                If Me.rtnOpt = 1 Then
                    Me.parnForm.Controls("tbcAdditionalInfo").Controls("tbpCoBorrower").Controls("txtCoBorrowerID").Text = txtCompanyID.Text
                ElseIf Me.rtnOpt = 2 Then
                    Me.parnForm.Controls("tbcAdditionalInfo").Controls("tbpGuarantor").Controls("txtGuarantorId").Text = txtCompanyID.Text
                ElseIf Me.rtnOpt = 3 Then
                    Me.parnForm.Controls("gpbGeneralInfo").Controls("txtClientID").Text = txtCompanyID.Text
                    Me.parnForm.Controls("gpbGeneralInfo").Controls("lblClientName").Text = txtTradeName.Text
                End If
            End If
            Me.Close()
        Else
            If Me.company.Delete Then
                Dim userlog As UserLog = New UserLog(Me.pvtUser, Me.pvtUser.GetTask("Delete Company"), "Company having id '" & Me.company.ID & "' has been deleted.")
                userlog.Add()

                MsgBox("The entry has been successfully deleted.")
                txtSearch.Text = ""
                rdbCompanyID_MouseClick(sender, e)
            End If
        End If
    End Sub

    Private Sub txtTIN_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtTIN.KeyPress

        If (txtTIN.Text.Trim.Length = 3 OrElse txtTIN.Text.Trim.Length = 7) Then
            If Not e.KeyChar = Chr(Keys.Back) Then
                txtTIN.AppendText("-")
            End If
        End If

        Dim tin As String
        If e.KeyChar <> Chr(Keys.Back) Then
            tin = txtTIN.Text.Remove(txtTIN.SelectionStart, _
                                                     txtTIN.SelectionLength).Insert(txtTIN.SelectionStart, e.KeyChar)

            If DataValidation.TaxIdentificationNumber(tin) = False Then
                e.KeyChar = Chr(Keys.None)
            End If
        End If
    End Sub

    Private Sub txtContactPerson_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtContactPerson.TextChanged

    End Sub

    Private Sub txtCPosition_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtCPosition.KeyPress
        If txtCPosition.Text.Trim.Length = 40 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtCPosition_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCPosition.TextChanged

    End Sub

    Private Sub txtCEmail_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtCEmail.KeyPress
        If txtCEmail.Text.Length = 40 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtCEmail_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCEmail.TextChanged

    End Sub

    Private Sub txtCPhone_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtCPhone.KeyPress
        If txtCPhone.Text.Length = 20 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtCPhone_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCPhone.TextChanged

    End Sub

    Private Sub txtBusinesStrAdd_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtBusinesStrAdd.KeyPress
        If txtAdditionalStrAdd.Text.Length = 50 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtBusinesStrAdd_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBusinesStrAdd.TextChanged

    End Sub

    Private Sub txtAdditionalStrAdd_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtAdditionalStrAdd.KeyPress
        If txtAdditionalStrAdd.Text.Length = 50 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtPhoneNo1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPhoneNo1.KeyPress
        If txtPhoneNo1.Text.Length = 20 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtPhoneNo1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPhoneNo1.TextChanged

    End Sub

    Private Sub txtPhoneNo2_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPhoneNo2.KeyPress
        If txtPhoneNo2.Text.Length = 20 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtPhoneNo2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPhoneNo2.TextChanged

    End Sub

    Private Sub txtFax_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtFax.KeyPress
        If txtFax.Text.Length = 20 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub EmailAddress_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles EmailAddress.KeyPress
        If EmailAddress.Text.Length = 40 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub dgvSearchResult_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvSearchResult.CellContentClick

    End Sub

    Private Sub dgvShareholder_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvShareholder.CellContentClick

    End Sub

    Private Sub dgvShareholder_CellContentDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvShareholder.CellContentDoubleClick
        If dgvShareholder.RowCount > 0 Then
            Dim shareholderId As String = Me.dgvShareholder.CurrentRow.Cells(0).Value
            Dim counter As Integer = Me.company.Shareholder.Count
            For i As Integer = 0 To counter - 1
                If Me.company.Shareholder.Item(i).MySelf.ID = shareholderId Then
                    If Me.company.Shareholder.Item(0).amICompany Then
                        Dim form As frmCompany = New frmCompany
                        form.MdiParent = frmHome
                        form.cmdDelete.Visible = False
                        form.Show()
                        form.txtSearch.Text = shareholderId
                    Else
                        Dim form As frmPerson = New frmPerson
                        form.MdiParent = frmHome
                        form.cmdDelete.Visible = False
                        form.Show()
                        form.txtSearch.Text = shareholderId
                    End If
                End If
            Next

        End If
    End Sub
End Class