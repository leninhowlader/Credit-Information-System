Imports System.Data.SqlClient
Imports IntegratedSystem.Domain
Imports System.Data.Common
Imports IntegratedSystem.DataValidation


Public Class frmPerson
    Private pvtUser As User
    Private parnForm As Form
    Private person As Person
    Private rtnOpt As Integer = 0


    Public Sub New()
        Me.person = New Person
        InitializeComponent()
        Me.ReadOnlyComboProvider1 = New ReadOnlyComboProvider
    End Sub

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property

    Public Sub SetParentForm(ByRef ParnForm As Form, ByVal Opt As Integer)
        If ParnForm IsNot Nothing Then
            Me.parnForm = ParnForm
            Me.rtnOpt = Opt
        End If
    End Sub

    Private Sub frmClient_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        dpDOB.CustomFormat = Format("dd-MMM-yyyy")
        dpIssueDate.CustomFormat = Format("dd-MMM-yyyy")

        LoadComboList()
        SearchResult()
        LockComponent(True)
        LockDocComponent(True)

        Try
            If Not Me.pvtUser.IsPermitted("Add Person") Then cmdAdd.Visible = False
            If Not Me.pvtUser.IsPermitted("Edit Person") Then cmdEdit.Visible = False
            If Not Me.pvtUser.IsPermitted("Remove Person") Then cmdDelete.Visible = False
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
    Private Sub SearchResult(Optional ByVal SearchKey As String = "", _
                           Optional ByVal SearchOption As String = "")
        Dim dtTable As New DataTable
        dtTable = person.Search(SearchKey, SearchOption)

        dgvSearchResult.DataSource = dtTable
        If dgvSearchResult.RowCount > 0 Then
            With dgvSearchResult
                .Columns(0).HeaderText = "Personal ID"
                .Columns(0).Width = 80
                .Columns("PersonID").DisplayIndex = 0

                .Columns(1).HeaderText = "Name"
                .Columns(1).Width = 120
                .Columns("Name").DisplayIndex = 1

                .Columns(2).HeaderText = "Father's Name"
                .Columns(2).Width = 120
                .Columns("FName").DisplayIndex = 2

                .Columns(3).HeaderText = "Mother's Name"
                .Columns(3).Width = 120
                .Columns("MNAME").DisplayIndex = 3
            End With
        End If

    End Sub

    Private Sub LoadComboList()
        Dim dtTable As New DataTable

        'District List
        dtTable = getDistrictList()
        If dtTable IsNot Nothing Then
            Dim District As String = ""
            For i As Integer = 0 To dtTable.Rows.Count - 1
                District = dtTable.Rows(i).Item(0).ToString
                comPOBDistrict.Items.Add(District)
                comPrmDist.Items.Add(District)
                comPntDist.Items.Add(District)
            Next
        End If

        'Occupation List
        dtTable = getOccupationList()
        If dtTable IsNot Nothing Then
            For i As Integer = 0 To dtTable.Rows.Count - 1
                comOccupation.Items.Add(dtTable.Rows(i).Item(0).ToString)
            Next
        End If

        'Doc Issuing Country
        dtTable = getCountryList()
        If dtTable IsNot Nothing Then
            For i As Integer = 0 To dtTable.Rows.Count - 1
                comIssuingCountry.Items.Add(dtTable.Rows(i).Item(0).ToString)
            Next
        End If
    End Sub

    Private Sub LockComponent(ByVal Lock As Boolean)
        txtTitle.ReadOnly = Lock
        txtName.ReadOnly = Lock
        txtFatherTitle.ReadOnly = Lock
        txtFatherName.ReadOnly = Lock
        txtMotherTitle.ReadOnly = Lock
        txtMotherName.ReadOnly = Lock
        txtSpouseTitle.ReadOnly = Lock
        txtSpouseName.ReadOnly = Lock
        txtNID.ReadOnly = Lock
        txtTIN.ReadOnly = Lock
        txtPhoneNo.ReadOnly = Lock
        txtCellNo.ReadOnly = Lock
        txtPntAdd.ReadOnly = Lock
        txtFax.ReadOnly = Lock
        txtEmailAddress.ReadOnly = Lock
        txtPrmAdd.ReadOnly = Lock

        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comGender, Lock)
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comPOBDistrict, Lock)
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comOccupation, Lock)
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comPrmDist, Lock)
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comPrmThana, Lock)
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comPrmPost, Lock)
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comPntDist, Lock)
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comPntThana, Lock)
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comPntPost, Lock)

        dpDOB.Enabled = Not Lock

        cmdAddtoGrid.Text = "New Row"
        cmdAddtoGrid.Enabled = Not Lock

        If Lock = False Then
            If dgvDocList.RowCount > 0 Then
                cmdEditRow.Enabled = True
                cmdDeleteRow.Enabled = True
            End If
        Else
            cmdEditRow.Text = "Edit Row"
            cmdEditRow.Enabled = False
            cmdDeleteRow.Enabled = False
        End If

        If Not Lock Then
            comGender.DropDownStyle = ComboBoxStyle.DropDownList
            comPOBDistrict.DropDownStyle = ComboBoxStyle.DropDownList
            comOccupation.DropDownStyle = ComboBoxStyle.DropDownList
            comPrmDist.DropDownStyle = ComboBoxStyle.DropDownList
            comPrmThana.DropDownStyle = ComboBoxStyle.DropDownList
            comPrmPost.DropDownStyle = ComboBoxStyle.DropDownList
            comPntDist.DropDownStyle = ComboBoxStyle.DropDownList
            comPntThana.DropDownStyle = ComboBoxStyle.DropDownList
            comPntPost.DropDownStyle = ComboBoxStyle.DropDownList
        End If
    End Sub

    Private Sub LockDocComponent(ByVal Lock As Boolean)
        txtDocNumber.ReadOnly = Lock

        dpIssueDate.Enabled = Not Lock

        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comDocType, Lock)
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comIssueOrg, Lock)
        Me.ReadOnlyComboProvider1.SetReadOnly(Me.comIssuingCountry, Lock)

        If Not Lock Then
            comDocType.DropDownStyle = ComboBoxStyle.DropDownList
            comIssueOrg.DropDownStyle = ComboBoxStyle.DropDownList
            comIssuingCountry.DropDownStyle = ComboBoxStyle.DropDownList
        End If
    End Sub

    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
        If cmdClose.Text = "Close" Then
            Close()
        ElseIf cmdClose.Text = "Cancel" Then

            If cmdEdit.Text <> "Update" Then
                dgvSearchResult_SelectionChanged(sender, e)
            End If

            LockComponent(True)
            LockDocComponent(True)

            dgvSearchResult.Enabled = True
            GroupBox1.Enabled = True
            cmdAdd.Text = "Add"
            cmdAdd.Enabled = True
            cmdEdit.Text = "Edit"
            cmdEdit.Enabled = True
            cmdClose.Text = "Close"
        End If
    End Sub

    Public Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        Dim SearchKey As String = txtSearch.Text.Trim
        Dim SearchOption As String = ""
        If rbtClientID.Checked Then
            SearchOption = "PersonID"
        ElseIf rbtClientName.Checked Then
            SearchOption = "PersonName"
        ElseIf rbtLoanRefNo.Checked Then
            SearchOption = "LoanRefNo"
            'ElseIf rbtDepositRefNo.Checked Then
            '    SearchOption = "DepositRefNo"
        ElseIf rbtNationalID.Checked Then
            SearchOption = "NationalID"
        ElseIf rbtTIN.Checked Then
            SearchOption = "TIN"
        End If

        SearchResult(SearchKey, SearchOption)

        If dgvSearchResult.RowCount = 0 Then
            ClearField()
            DefaultColorAndText()
        End If
    End Sub

    Private Sub txtTitle_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTitle.GotFocus
        If txtTitle.Text = "[Title]" Then
            txtTitle.Text = ""
            txtTitle.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtTitle_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtTitle.KeyPress
        If txtTitle.Text.Trim.Length = 20 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtTitle_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTitle.LostFocus
        If txtTitle.Text = "" Then
            txtTitle.Text = "[Title]"
            txtTitle.ForeColor = Color.Gray
        End If

    End Sub

    Private Sub txtFatherTitle_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFatherTitle.GotFocus
        If txtFatherTitle.Text = "[Title]" Then
            txtFatherTitle.Text = ""
            txtFatherTitle.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtFatherTitle_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtFatherTitle.KeyPress
        If txtFatherTitle.Text.Trim.Length = 20 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtFatherTitle_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFatherTitle.LostFocus
        If txtFatherTitle.Text = "" Then
            txtFatherTitle.Text = "[Title]"
            txtFatherTitle.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub txtMotherTitle_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMotherTitle.GotFocus
        If txtMotherTitle.Text = "[Title]" Then
            txtMotherTitle.Text = ""
            txtMotherTitle.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtMotherTitle_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtMotherTitle.KeyPress
        If txtMotherTitle.Text.Trim.Length = 20 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtMotherTitle_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMotherTitle.LostFocus
        If txtMotherTitle.Text = "" Then
            txtMotherTitle.Text = "[Title]"
            txtMotherTitle.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub txtSpouseTitle_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSpouseTitle.GotFocus
        If txtSpouseTitle.Text = "[Title]" Then
            txtSpouseTitle.Text = ""
            txtSpouseTitle.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtSpouseTitle_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtSpouseTitle.KeyPress
        If txtSpouseTitle.Text.Trim.Length = 20 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtSpouseTitle_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSpouseTitle.LostFocus
        If txtSpouseTitle.Text = "" Then
            txtSpouseTitle.Text = "[Title]"
            txtSpouseTitle.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub txtName_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtName.GotFocus
        If txtName.Text = "[Name]" Then
            txtName.Text = ""
            txtName.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtName_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtName.KeyPress
        If txtName.Text.Trim.Length = 70 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtname_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtName.LostFocus
        If txtName.Text.Trim = "" Then
            txtName.Text = "[Name]"
            txtName.ForeColor = Color.Gray
        ElseIf txtName.Text.Trim <> "[Name]" Then
            txtName.ForeColor = Color.Black
            lblName.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtFatherName_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFatherName.GotFocus
        If txtFatherName.Text = "[Name]" Then
            txtFatherName.Text = ""
            txtFatherName.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtFatherName_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtFatherName.KeyPress
        If txtFatherName.Text.Trim.Length = 70 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtFatherName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFatherName.LostFocus
        If txtFatherName.Text = "" Then
            txtFatherName.Text = "[Name]"
            txtFatherName.ForeColor = Color.Gray
        ElseIf txtFatherName.Text.Trim <> "[Name]" Then
            txtFatherName.ForeColor = Color.Black
            lblFatherName.ForeColor = Color.Black
        End If
    End Sub

    Private Sub comPrmDist_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles comPrmDist.LostFocus
        If comPrmDist.Text <> "" Then
            lblPrmDistrict.ForeColor = Color.Black
        End If
    End Sub

    Private Sub comPrmDist_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles comPrmDist.SelectedIndexChanged
        If comPrmDist.Text.Trim <> "" Then
            comPrmThana.Items.Clear()
            comPrmPost.Items.Clear()
            txtPrmPostalCode.Text = ""

            Dim dtTable As New DataTable

            dtTable = getPoliceStationList(, comPrmDist.Text.Trim)

            For i As Integer = 0 To dtTable.Rows.Count - 1
                comPrmThana.Items.Add(dtTable.Rows(i).Item("Thana").ToString)
            Next

            txtPrmCountry.Text = getDisCountryName(comPrmDist.Text)
        End If
    End Sub

    Private Sub comPrmThana_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles comPrmThana.LostFocus
        If comPrmThana.Text <> "" Then
            lblPrmPoliceStation.ForeColor = Color.Black
        End If
    End Sub

    Private Sub comPrmThana_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles comPrmThana.SelectedIndexChanged
        If comPrmThana.Text.Trim <> "" Then
            comPrmPost.Items.Clear()
            txtPrmPostalCode.Text = ""

            Dim dtTable As New DataTable

            dtTable = getPostOfficeList(, comPrmDist.Text, comPrmThana.Text)

            For i As Integer = 0 To dtTable.Rows.Count - 1
                comPrmPost.Items.Add(dtTable.Rows(i).Item("PostOffice").ToString)
            Next

        End If
    End Sub

    Private Sub comPntDist_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles comPntDist.LostFocus
        If comPntDist.Text <> "" Then
            lblPntDistrict.ForeColor = Color.Black
        End If
    End Sub

    Private Sub comPntDist_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles comPntDist.SelectedIndexChanged
        If comPntDist.Text.Trim <> "" Then
            comPntThana.Items.Clear()
            comPntPost.Items.Clear()
            txtPntPostalCode.Text = ""

            Dim dtTable As New DataTable

            dtTable = getPoliceStationList(, comPntDist.Text)

            For i As Integer = 0 To dtTable.Rows.Count - 1
                comPntThana.Items.Add(dtTable.Rows(i).Item("Thana").ToString)
            Next

            txtPntCountry.Text = getDisCountryName(comPntDist.Text)
        End If
    End Sub

    Private Sub comPntThana_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles comPntThana.LostFocus
        If comPntThana.Text <> "" Then
            lblPntPoliceStation.ForeColor = Color.Black
        End If
    End Sub

    Private Sub comPntThana_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles comPntThana.SelectedIndexChanged
        If comPntThana.Text.Trim <> "" Then
            comPntPost.Items.Clear()
            txtPntPostalCode.Text = ""

            Dim dtTable As New DataTable

            dtTable = getPostOfficeList(, comPntDist.Text, comPntThana.Text)

            For i As Integer = 0 To dtTable.Rows.Count - 1
                comPntPost.Items.Add(dtTable.Rows(i).Item("PostOffice").ToString)
            Next
        End If
    End Sub

    Private Sub comPrmPost_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles comPrmPost.LostFocus
        If comPrmPost.Text <> "" Then
            lblPrmPostOffice.ForeColor = Color.Black
        End If
    End Sub

    Private Sub comPrmPost_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles comPrmPost.SelectedIndexChanged
        If comPrmPost.Text.Trim <> "" Then
            txtPrmPostalCode.Text = getPostCode(comPrmPost.Text, , comPrmDist.Text, comPrmThana.Text)
        End If
    End Sub

    Private Sub comPntPost_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles comPntPost.LostFocus
        If comPntPost.Text <> "" Then
            lblPntPostOffice.ForeColor = Color.Black
        End If
    End Sub

    Private Sub comPntPost_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles comPntPost.SelectedIndexChanged
        If comPntPost.Text.Trim <> "" Then
            txtPntPostalCode.Text = getPostCode(comPntPost.Text, , comPntDist.Text, comPntThana.Text)
        End If
    End Sub

    Private Sub dpDOB_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dpDOB.ValueChanged
        txtDOB.Text = Format(dpDOB.Value, "dd-MMM-yyyy")
    End Sub

    Private Sub txtMotherName_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMotherName.GotFocus
        If txtMotherName.Text = "[Name]" Then
            txtMotherName.Text = ""
            txtMotherName.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtMotherName_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtMotherName.KeyPress
        If txtMotherName.Text.Trim.Length = 70 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtMotherName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMotherName.LostFocus
        If txtMotherName.Text = "" Then
            txtMotherName.Text = "[Name]"
            txtMotherName.ForeColor = Color.Gray
        ElseIf txtMotherName.Text.Trim <> "[Name]" Then
            txtMotherName.ForeColor = Color.Black
            lblMotherName.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtSpouseName_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSpouseName.GotFocus
        If txtSpouseName.Text = "[Name]" Then
            txtSpouseName.Text = ""
            txtSpouseName.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtSpouseName_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtSpouseName.KeyPress
        If txtSpouseName.Text.Trim.Length = 70 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtSpouseName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSpouseName.LostFocus
        If txtSpouseName.Text = "" Then
            txtSpouseName.Text = "[Name]"
            txtSpouseName.ForeColor = Color.Gray
        ElseIf txtSpouseName.Text.Trim <> "[Name]" Then
            txtSpouseName.ForeColor = Color.Black
        End If
    End Sub

    Private Sub dpIssueDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dpIssueDate.ValueChanged
        txtIssueDate.Text = Format(dpIssueDate.Value, "dd-MMM-yyyy")
    End Sub

    Private Sub comPOBDistrict_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles comPOBDistrict.SelectedIndexChanged
        If comPOBDistrict.Text.Trim <> "" Then
            txtBirthCountry.Text = getDisCountryName(comPOBDistrict.Text)
        End If
    End Sub

    Private Sub MarkBlankField() ' with red color
        If txtTitle.Text.Trim = "" Then
            txtTitle.ForeColor = Color.Gray
            txtTitle.Text = "[Title]"
        ElseIf txtTitle.Text.Trim = "[Title]" Then
            txtTitle.ForeColor = Color.Gray
        Else
            txtTitle.ForeColor = Color.Black
        End If

        If txtName.Text.Trim = "" Then
            txtName.ForeColor = Color.Gray
            txtName.Text = "[Name]"
            lblName.ForeColor = Color.Red
        ElseIf txtName.Text.Trim = "[Name]" Then
            txtName.ForeColor = Color.Gray
            lblName.ForeColor = Color.Red
        Else
            lblName.ForeColor = Color.Black
            txtName.ForeColor = Color.Black
        End If

        If txtFatherTitle.Text.Trim = "" Then
            txtFatherTitle.ForeColor = Color.Gray
            txtFatherTitle.Text = "[Title]"
        ElseIf txtFatherTitle.Text.Trim = "[Title]" Then
            txtFatherTitle.ForeColor = Color.Gray
        Else
            txtFatherTitle.ForeColor = Color.Black
        End If

        If txtFatherName.Text = "" Then
            txtFatherName.ForeColor = Color.Gray
            txtFatherName.Text = "[Name]"
            lblFatherName.ForeColor = Color.Red
        ElseIf txtFatherName.Text.Trim = "[Name]" Then
            txtFatherName.ForeColor = Color.Gray
            lblFatherName.ForeColor = Color.Red
        Else
            txtFatherName.ForeColor = Color.Black
            lblFatherName.ForeColor = Color.Black
        End If

        If txtMotherTitle.Text.Trim = "" Then
            txtMotherTitle.ForeColor = Color.Gray
            txtMotherTitle.Text = "[Title]"
        ElseIf txtMotherTitle.Text.Trim = "[Title]" Then
            txtMotherTitle.ForeColor = Color.Gray
        Else
            txtMotherTitle.ForeColor = Color.Black
        End If

        If txtMotherName.Text = "" Then
            txtMotherName.ForeColor = Color.Gray
            txtMotherName.Text = "[Name]"
            lblMotherName.ForeColor = Color.Red
        ElseIf txtMotherName.Text.Trim = "[Name]" Then
            lblMotherName.ForeColor = Color.Red
            txtMotherName.ForeColor = Color.Gray
        Else
            lblMotherName.ForeColor = Color.Black
            txtMotherName.ForeColor = Color.Black
        End If

        'If txtSpouseTitle.Text.Trim = "" Then
        '    txtSpouseTitle.ForeColor = Color.Gray
        '    txtSpouseTitle.Text = "[Title]"
        'ElseIf txtSpouseTitle.Text.Trim = "[Title]" Then
        '    txtSpouseTitle.ForeColor = Color.Gray
        'Else
        '    txtSpouseTitle.ForeColor = Color.Black
        'End If

        'If txtSpouseName.Text = "" Then
        '    txtSpouseName.ForeColor = Color.Gray
        '    txtSpouseName.Text = "[Name]"
        'ElseIf txtSpouseName.Text.Trim = "[Name]" Then
        '    txtSpouseName.ForeColor = Color.Gray
        'Else
        '    txtMotherName.ForeColor = Color.Black
        'End If

        If txtDOB.Text = "" Then
            lblDOB.ForeColor = Color.Red
        Else
            lblDOB.ForeColor = Color.Black
        End If

        If comGender.Text = "" Then
            lblGender.ForeColor = Color.Red
        Else
            lblGender.ForeColor = Color.Black
        End If

        If txtPrmAdd.Text = "" Then
            lblPrmStreetAddress.ForeColor = Color.Red
        Else
            lblPrmStreetAddress.ForeColor = Color.Black
        End If

        If comPrmDist.Text = "" Then
            lblPrmDistrict.ForeColor = Color.Red
        Else
            lblPrmDistrict.ForeColor = Color.Black
        End If

        If comPrmThana.Text = "" Then
            lblPrmPoliceStation.ForeColor = Color.Red
        Else
            lblPrmPoliceStation.ForeColor = Color.Black
        End If

        If txtPntAdd.Text.Trim <> "" Then

            If comPntDist.Text = "" Then
                lblPntDistrict.ForeColor = Color.Red
            Else
                lblPntDistrict.ForeColor = Color.Black
            End If

            If comPntThana.Text = "" Then
                lblPntPoliceStation.ForeColor = Color.Red
            Else
                lblPntPoliceStation.ForeColor = Color.Black
            End If

            If comPntPost.Text = "" Then
                lblPntPostOffice.ForeColor = Color.Red
            Else
                lblPntPostOffice.ForeColor = Color.Black
            End If
        Else
            lblPntStreetAddress.ForeColor = Color.Black
            lblPntDistrict.ForeColor = Color.Black
            lblPntPoliceStation.ForeColor = Color.Black
            lblPntPostOffice.ForeColor = Color.Black
        End If

        If txtPhoneNo.Text = "" AndAlso txtCellNo.Text = "" Then
            If txtPhoneNo.Text = "" Then
                lblPhoneNo.ForeColor = Color.Red
            Else
                lblPhoneNo.ForeColor = Color.Black
            End If
            If txtCellNo.Text = "" Then
                lblCellNo.ForeColor = Color.Red
            Else
                lblCellNo.ForeColor = Color.Black
            End If
        Else
            lblPhoneNo.ForeColor = Color.Black
            lblCellNo.ForeColor = Color.Black
        End If

        If comDocType.Text.Trim <> "" OrElse txtDocNumber.Text.Trim <> "" OrElse txtIssueDate.Text.Trim <> "" _
                                OrElse comIssueOrg.Text.Trim <> "" OrElse comIssuingCountry.Text.Trim <> "" Then
            If comDocType.Text.Trim = "" Then
                lblDocType.ForeColor = Color.Red
            Else
                lblDocType.ForeColor = Color.Black
            End If

            If txtDocNumber.Text.Trim = "" Then
                lblDocNumber.ForeColor = Color.Red
            Else
                lblDocNumber.ForeColor = Color.Black
            End If

            If txtIssueDate.Text.Trim = "" Then
                lblDate.ForeColor = Color.Red
            Else
                lblDate.ForeColor = Color.Black
            End If

            If comIssueOrg.Text.Trim = "" Then
                lblIssueOrg.ForeColor = Color.Red
            Else
                lblIssueOrg.ForeColor = Color.Black
            End If

            If comIssuingCountry.Text.Trim = "" Then
                lblIssueCountry.ForeColor = Color.Red
            Else
                lblIssueCountry.ForeColor = Color.Black
            End If
        Else
            lblDocType.ForeColor = Color.Black
            lblDocNumber.ForeColor = Color.Black
            lblDate.ForeColor = Color.Black
            lblIssueOrg.ForeColor = Color.Black
            lblIssueCountry.ForeColor = Color.Black
        End If
    End Sub

    Private Sub DefaultColorAndText()
        lblName.ForeColor = Color.Black
        lblFatherName.ForeColor = Color.Black
        lblMotherName.ForeColor = Color.Black
        lblDOB.ForeColor = Color.Black
        lblGender.ForeColor = Color.Black
        lblPrmStreetAddress.ForeColor = Color.Black
        lblPrmDistrict.ForeColor = Color.Black
        lblPrmPoliceStation.ForeColor = Color.Black
        lblPrmPostOffice.ForeColor = Color.Black
        lblPntStreetAddress.ForeColor = Color.Black
        lblPntDistrict.ForeColor = Color.Black
        lblPntPoliceStation.ForeColor = Color.Black
        lblPntPostOffice.ForeColor = Color.Black
        lblPhoneNo.ForeColor = Color.Black
        lblCellNo.ForeColor = Color.Black

        txtName.ForeColor = Color.Gray
        txtName.Text = "[Name]"
        txtTitle.ForeColor = Color.Gray
        txtTitle.Text = "[Title]"
        txtFatherTitle.ForeColor = Color.Gray
        txtFatherTitle.Text = "[Title]"
        txtFatherName.ForeColor = Color.Gray
        txtFatherName.Text = "[Name]"
        txtMotherTitle.ForeColor = Color.Gray
        txtMotherTitle.Text = "[Title]"
        txtMotherName.ForeColor = Color.Gray
        txtMotherName.Text = "[Name]"
        txtSpouseTitle.ForeColor = Color.Gray
        txtSpouseTitle.Text = "[Title]"
        txtSpouseName.ForeColor = Color.Gray
        txtSpouseName.Text = "[Name]"
    End Sub

    Private Sub SetFieldValue()
        txtPersonalID.Text = Me.person.ID
        txtTitle.Text = Me.person.Name.Title
        txtName.Text = Me.person.Name.Name
        txtFatherTitle.Text = Me.person.FatherName.Title
        txtFatherName.Text = Me.person.FatherName.Name
        txtMotherTitle.Text = Me.person.MotherName.Title
        txtMotherName.Text = Me.person.MotherName.Name
        txtSpouseTitle.Text = Me.person.SpouseName.Title
        txtSpouseName.Text = Me.person.SpouseName.Name
        If Me.person.DateOfBirth = New DateTime Then
            txtDOB.Text = ""
        Else
            txtDOB.Text = Format(Me.person.DateOfBirth, "dd-MMM-yyyy")
        End If
        comGender.Text = Me.person.Gender
        comPOBDistrict.Text = Me.person.BirthPlace
        txtBirthCountry.Text = getCountryName(Me.person.BirthCountry)
        comOccupation.Text = getOccupationName(Me.person.Occupation)
        txtNID.Text = Me.person.NID
        txtTIN.Text = Me.person.TIN
        txtPrmAdd.Text = Me.person.Address.StreetAddress
        comPrmDist.Text = Me.person.Address.District
        comPrmThana.Text = Me.person.Address.PoliceStation
        comPrmPost.Text = Me.person.Address.PostOffice
        txtPrmPostalCode.Text = Me.person.Address.PostCode
        txtPrmCountry.Text = getCountryName(Me.person.Address.CountryCode)
        txtPntAdd.Text = Me.person.AdditionalAddress.StreetAddress
        comPntDist.Text = Me.person.AdditionalAddress.District
        comPntThana.Text = Me.person.AdditionalAddress.PoliceStation
        comPntPost.Text = Me.person.AdditionalAddress.PostOffice
        txtPntPostalCode.Text = Me.person.AdditionalAddress.PostCode
        txtPntCountry.Text = getCountryName(Me.person.AdditionalAddress.CountryCode)

        txtPhoneNo.Text = Me.person.Phone
        txtCellNo.Text = Me.person.AlternativePhone
        txtFax.Text = Me.person.Fax
        txtEmailAddress.Text = Me.person.Email

        dgvDocList.DataSource = Me.person.DocumentListAsDataTable
        Me.dgvDocList.Columns(3).DefaultCellStyle.Format = "dd-MMM-yyyy"
        If dgvDocList.Rows.Count > 0 Then
            comDocType.Text = dgvDocList.Rows(0).Cells("Doc. Type").Value.ToString
            txtDocNumber.Text = dgvDocList.Rows(0).Cells("Doc. No.").Value.ToString
            txtIssueDate.Text = dgvDocList.Rows(0).Cells("Issue Date").Value.ToString
            comIssueOrg.Text = dgvDocList.Rows(0).Cells("Organization").Value.ToString
            comIssuingCountry.Text = dgvDocList.Rows(0).Cells("Country").Value.ToString
        Else
            comDocType.SelectedIndex = -1
            txtDocNumber.Text = ""
            txtIssueDate.Text = ""
            comIssueOrg.SelectedIndex = -1
            comIssuingCountry.Text = ""
            comIssuingCountry.SelectedIndex = -1
        End If
    End Sub

    Private Sub ClearField()
        txtPersonalID.Text = ""
        txtTitle.Text = ""
        txtName.Text = ""
        txtFatherTitle.Text = ""
        txtFatherName.Text = ""
        txtMotherTitle.Text = ""
        txtMotherName.Text = ""
        txtSpouseTitle.Text = ""
        txtSpouseName.Text = ""
        txtDOB.Text = ""
        comGender.Text = ""
        comGender.SelectedIndex = -1
        comPOBDistrict.Text = ""
        comPOBDistrict.SelectedIndex = -1
        txtBirthCountry.Text = ""
        comOccupation.Text = ""
        comOccupation.SelectedIndex = -1
        txtNID.Text = ""
        txtTIN.Text = ""
        txtPrmAdd.Text = ""
        comPrmDist.Text = ""
        comPrmDist.SelectedIndex = -1
        comPrmThana.Text = ""
        comPrmThana.SelectedIndex = -1
        comPrmPost.Text = ""
        comPrmPost.SelectedIndex = -1
        txtPrmPostalCode.Text = ""
        txtPrmCountry.Text = ""
        txtPntAdd.Text = ""
        comPntDist.Text = ""
        comPntDist.SelectedIndex = -1
        comPntThana.Text = ""
        comPntThana.SelectedIndex = -1
        comPntPost.Text = ""
        comPntPost.SelectedIndex = -1
        txtPntPostalCode.Text = ""
        txtPntCountry.Text = ""
        txtPhoneNo.Text = ""
        txtCellNo.Text = ""
        txtFax.Text = ""
        txtEmailAddress.Text = ""
        comDocType.Text = ""
        comDocType.SelectedIndex = -1
        txtDocNumber.Text = ""
        txtIssueDate.Text = ""
        comIssuingCountry.Text = ""
        comIssuingCountry.SelectedIndex = -1
        comIssueOrg.Text = ""
        comIssueOrg.SelectedIndex = -1

        comDocType.SelectedIndex = -1
        txtDocNumber.Text = ""
        dpIssueDate.Value = Today
        txtIssueDate.Text = ""
        comIssuingCountry.SelectedIndex = -1
        comIssueOrg.SelectedIndex = -1

        dgvDocList.DataSource = Nothing

        DefaultColorAndText()
    End Sub

    Private Sub cmdEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdEdit.Click
        If cmdEdit.Text = "Update" Then
            If cmdAddtoGrid.Text = "Add to Grid" And comDocType.Text.Trim <> "" Then
                If MsgBox("You have not added the document description to grid. Do you want to continue without adding this document?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                    cmdAddtoGrid.Text = "New Row"
                Else
                    Exit Sub
                End If
            ElseIf cmdEditRow.Text = "Update Row" Then
                If MsgBox("You have not saved the update that you made on a document description. Do you want to continue without updating this document?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                    cmdEditRow.Text = "Edit Row"
                Else
                    Exit Sub
                End If
            End If

            If txtNID.Text.Trim <> "" Then
                If Not (txtNID.Text.Trim.Length = 13 OrElse txtNID.Text.Trim.Length = 17) Then
                    MsgBox("NID Number is not in correct format. Please correct NID Number.")
                    txtNID.Focus()
                    Exit Sub
                End If
            End If

            If txtTIN.Text.Trim <> "" Then
                If Not DataValidation.TIN(txtTIN.Text.Trim) Then
                    MsgBox("TIN is not in correct format. Please correct TIN.")
                    txtTIN.Focus()
                    Exit Sub
                End If
            End If

            If txtEmailAddress.Text.Trim <> "" Then
                If Not DataValidation.Email(txtEmailAddress.Text.Trim) Then
                    MsgBox("Email address is not in correct format. Please correct email address.")
                    txtEmailAddress.Focus()
                    Exit Sub
                End If
            End If

            If txtTitle.Text.Trim <> "[Title]" Then
                Me.person.Name.Title = txtTitle.Text.Trim
            Else
                Me.person.Name.Title = ""
            End If
            If txtName.Text.Trim <> "[Name]" Then
                Me.person.Name.Name = txtName.Text.Trim
            Else
                Me.person.Name.Name = ""
            End If
            Me.person.Gender = comGender.Text.Trim
            If txtFatherTitle.Text.Trim <> "[Title]" Then
                Me.person.FatherName.Title = txtFatherTitle.Text.Trim
            Else
                Me.person.FatherName.Title = ""
            End If
            If txtFatherName.Text.Trim <> "[Name]" Then
                Me.person.FatherName.Name = txtFatherName.Text.Trim
            Else
                Me.person.FatherName.Name = ""
            End If
            If txtMotherTitle.Text.Trim <> "[Title]" Then
                Me.person.MotherName.Title = txtMotherTitle.Text.Trim
            Else
                Me.person.MotherName.Title = ""
            End If
            If txtMotherName.Text.Trim <> "[Name]" Then
                Me.person.MotherName.Name = txtMotherName.Text.Trim
            Else
                Me.person.MotherName.Name = ""
            End If
            If txtSpouseTitle.Text.Trim <> "[Title]" Then
                Me.person.SpouseName.Title = txtSpouseTitle.Text.Trim
            Else
                Me.person.SpouseName.Title = ""
            End If
            If txtSpouseName.Text.Trim <> "[Name]" Then
                Me.person.SpouseName.Name = txtSpouseName.Text.Trim
            Else
                Me.person.SpouseName.Name = ""
            End If
            If txtDOB.Text.Trim <> "" Then
                Me.person.DateOfBirth = txtDOB.Text.Trim
            Else
                Me.person.DateOfBirth = New DateTime
            End If
            Me.person.BirthPlace = comPOBDistrict.Text.Trim
            Me.person.BirthCountry = txtBirthCountry.Text.Trim
            Me.person.NID = txtNID.Text.Trim
            Me.person.TIN = txtTIN.Text.Trim
            If comOccupation.Text.Trim <> "" Then
                Me.person.Occupation = getOccupationCode(comOccupation.Text.Trim)
            Else
                Me.person.Occupation = getOccupationCode(0)
            End If
            Me.person.Address.StreetAddress = txtPrmAdd.Text.Trim
            Me.person.Address.PostOffice = comPrmPost.Text.Trim
            Me.person.Address.PoliceStation = comPrmThana.Text.Trim
            Me.person.Address.District = comPrmDist.Text.Trim
            Me.person.Address.PostCode = txtPrmPostalCode.Text.Trim
            Me.person.Address.CountryCode = getCountryCode(txtPrmCountry.Text.Trim)
            Me.person.AdditionalAddress.StreetAddress = txtPntAdd.Text.Trim
            Me.person.AdditionalAddress.PostOffice = comPntPost.Text.Trim
            Me.person.AdditionalAddress.PoliceStation = comPntThana.Text.Trim
            Me.person.AdditionalAddress.District = comPntDist.Text.Trim
            Me.person.AdditionalAddress.PostCode = txtPntPostalCode.Text.Trim
            Me.person.AdditionalAddress.CountryCode = getCountryCode(txtPntCountry.Text.Trim)
            Me.person.AlternativePhone = txtCellNo.Text.Trim
            Me.person.Phone = txtPhoneNo.Text.Trim
            Me.person.Email = txtEmailAddress.Text.Trim
            Me.person.SectorType = 0
            Me.person.SectorCode = 0
            Me.person.Fax = txtFax.Text.Trim

            If Me.person.Update() Then
                Dim userlog As UserLog = New UserLog(Me.pvtUser, Me.pvtUser.GetTask("Edit Person"), "Person having reference id '" & Me.person.ID & "' has been edited")
                userlog.Add()

                MsgBox("Data has been successfully updated.")

                LockComponent(True)
                LockDocComponent(True)
                cmdAdd.Enabled = True
                dgvSearchResult.Enabled = True
                GroupBox1.Enabled = True
                cmdEdit.Text = "Edit"
                cmdClose.Text = "Close"
                rbtClientID.Checked = True
                txtSearch.Text = Me.person.ID
            Else
                MsgBox("Sorry due to some technical error data could not be updated. Please check your input data.")
            End If

        ElseIf cmdEdit.Text = "Edit" Then
            If Not txtPersonalID.Text.Trim = "[Auto]" Then
                LockComponent(False)
                cmdAdd.Enabled = False
                cmdEdit.Text = "Update"
                cmdClose.Text = "Cancel"
                dgvSearchResult.Enabled = False
                GroupBox1.Enabled = False
            End If
        End If
    End Sub

    Private Sub cmdAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAdd.Click
        If cmdAdd.Text = "Add" Then
            Me.person = New Person()
            dpDOB.Value = Today
            dgvSearchResult.Enabled = False
            GroupBox1.Enabled = False
            LockComponent(False)

            ClearField()
            DefaultColorAndText()

            cmdEdit.Enabled = False
            cmdAdd.Text = "Save"
            cmdClose.Text = "Cancel"

        ElseIf cmdAdd.Text = "Save" Then
            If txtName.Text.Trim = "[Name]" Then
                MsgBox("Please enter name.")
                tbcPerson.SelectTab(0)
                txtName.Focus()
                Exit Sub
            ElseIf txtFatherName.Text.Trim = "[Name]" Then
                MsgBox("Please enter father name.")
                tbcPerson.SelectTab(0)
                txtFatherName.Focus()
                Exit Sub
            ElseIf txtMotherName.Text.Trim = "[Name]" Then
                MsgBox("Please enter mother name.")
                tbcPerson.SelectTab(0)
                txtMotherName.Focus()
                Exit Sub
            ElseIf txtSpouseName.Text.Trim = "[Name]" And txtSpouseTitle.Text <> "[Title]" Then
                MsgBox("Please enter spouse name or clear spouse title.")
                tbcPerson.SelectTab(0)
                txtSpouseName.Focus()
                Exit Sub
            ElseIf comGender.Text.Trim = "" Then
                MsgBox("Pleae select gender.")
                tbcPerson.SelectTab(0)
                comGender.Focus()
                Exit Sub
            ElseIf txtDOB.Text.Trim = "" Then
                MsgBox("Please select Date of Birth")
                tbcPerson.SelectTab(0)
                Exit Sub
            ElseIf txtPrmAdd.Text.Trim = "" Then
                MsgBox("Plese enter permanent street address.")
                tbcPerson.SelectTab(1)
                txtPrmAdd.Focus()
                Exit Sub
            ElseIf comPrmDist.Text.Trim = "" Then
                MsgBox("Please select permanent district.")
                tbcPerson.SelectTab(1)
                comPrmDist.Focus()
                Exit Sub
            ElseIf comPrmThana.Text.Trim = "" Then
                MsgBox("Please select permanent Thana/Police Station.")
                tbcPerson.SelectTab(1)
                comPrmThana.Focus()
                Exit Sub
            ElseIf comPrmPost.Text.Trim = "" Then
                MsgBox("Please select permanent post office.")
                tbcPerson.SelectTab(1)
                comPrmPost.Focus()
                Exit Sub
            ElseIf txtPntAdd.Text.Trim = "" Then
                MsgBox("Please enter present street address.")
                tbcPerson.SelectTab(1)
                txtPntAdd.Focus()
                Exit Sub
            ElseIf comPntDist.Text.Trim = "" Then
                MsgBox("Please select present district.")
                tbcPerson.SelectTab(1)
                comPntDist.Focus()
                Exit Sub
            ElseIf comPntThana.Text.Trim = "" Then
                MsgBox("Please select present thana/police station.")
                tbcPerson.SelectTab(1)
                comPntThana.Focus()
                Exit Sub
            ElseIf comPntPost.Text.Trim = "" Then
                MsgBox("Please select present post office.")
                tbcPerson.SelectTab(1)
                comPntPost.Focus()
                Exit Sub
            ElseIf txtPhoneNo.Text.Trim = "" AndAlso txtCellNo.Text.Trim = "" Then
                MsgBox("Please enter at least one contact number.")
                If txtPhoneNo.Text.Trim = "" Then
                    tbcPerson.SelectTab(1)
                    txtPhoneNo.Focus()
                ElseIf txtCellNo.Text.Trim = "" Then
                    tbcPerson.SelectTab(1)
                    txtCellNo.Focus()
                End If
                Exit Sub
            End If

            If txtNID.Text.Trim <> "" Then
                If Not (txtNID.Text.Trim.Length = 13 OrElse txtNID.Text.Trim.Length = 17) Then
                    MsgBox("NID Number is not in correct format. Please correct NID Number.")
                    tbcPerson.SelectTab(1)
                    txtNID.Focus()
                    Exit Sub
                End If
            End If

            If txtTIN.Text.Trim <> "" Then
                If Not DataValidation.TIN(txtTIN.Text.Trim) Then
                    MsgBox("TIN is not is correct format. Please correct TIN.")
                    tbcPerson.SelectTab(1)
                    txtTIN.Focus()
                    Exit Sub
                End If
            End If

            If txtEmailAddress.Text.Trim <> "" Then
                If Not DataValidation.Email(txtEmailAddress.Text.Trim) Then
                    MsgBox("Email Address is not in correct format. Please correct emial address.")
                    tbcPerson.SelectTab(1)
                    txtEmailAddress.Focus()
                    Exit Sub
                End If
            End If

            If txtTitle.Text.Trim <> "[Title]" Then
                Me.person.Name.Title = txtTitle.Text.Trim
            Else
                Me.person.Name.Title = ""
            End If
            If txtName.Text.Trim <> "[Name]" Then
                Me.person.Name.Name = txtName.Text.Trim
            Else
                Me.person.Name.Name = ""
            End If
            Me.person.Gender = comGender.Text.Trim
            If txtFatherTitle.Text.Trim <> "[Title]" Then
                Me.person.FatherName.Title = txtFatherTitle.Text.Trim
            Else
                Me.person.FatherName.Title = ""
            End If
            If txtFatherName.Text.Trim <> "[Name]" Then
                Me.person.FatherName.Name = txtFatherName.Text.Trim
            Else
                Me.person.FatherName.Name = ""
            End If
            If txtMotherTitle.Text.Trim <> "[Title]" Then
                Me.person.MotherName.Title = txtMotherTitle.Text.Trim
            Else
                Me.person.MotherName.Title = ""
            End If
            If txtMotherName.Text.Trim <> "[Name]" Then
                Me.person.MotherName.Name = txtMotherName.Text.Trim
            Else
                Me.person.MotherName.Name = ""
            End If
            If txtSpouseTitle.Text.Trim <> "[Title]" Then
                Me.person.SpouseName.Title = txtSpouseTitle.Text.Trim
            Else
                Me.person.SpouseName.Title = ""
            End If
            If txtSpouseName.Text.Trim <> "[Name]" Then
                Me.person.SpouseName.Name = txtSpouseName.Text.Trim
            Else
                Me.person.SpouseName.Name = ""
            End If
            If txtDOB.Text.Trim <> "" Then
                Me.person.DateOfBirth = txtDOB.Text.Trim
            Else
                Me.person.DateOfBirth = New DateTime
            End If
            If txtDOB.Text.Trim <> "" Then
                Me.person.DateOfBirth = txtDOB.Text.Trim
            Else
                Me.person.DateOfBirth = New DateTime
            End If
            Me.person.BirthPlace = comPOBDistrict.Text.Trim
            Me.person.BirthCountry = txtBirthCountry.Text.Trim
            Me.person.NID = txtNID.Text.Trim
            Me.person.TIN = txtTIN.Text.Trim

            If comOccupation.Text.Trim <> "" Then
                Me.person.Occupation = getOccupationCode(comOccupation.Text.Trim)
            Else : Me.person.Occupation = -1
            End If

            Me.person.Address.StreetAddress = txtPrmAdd.Text.Trim
            Me.person.Address.PostOffice = comPrmPost.Text.Trim
            Me.person.Address.PoliceStation = comPrmThana.Text.Trim
            Me.person.Address.District = comPrmDist.Text.Trim
            Me.person.Address.PostCode = txtPrmPostalCode.Text.Trim
            Me.person.Address.CountryCode = getCountryCode(txtPrmCountry.Text.Trim)
            Me.person.AdditionalAddress.StreetAddress = txtPntAdd.Text.Trim
            Me.person.AdditionalAddress.PostOffice = comPntPost.Text.Trim
            Me.person.AdditionalAddress.PoliceStation = comPntThana.Text.Trim
            Me.person.AdditionalAddress.District = comPntDist.Text.Trim
            Me.person.AdditionalAddress.PostCode = txtPntPostalCode.Text.Trim
            Me.person.AdditionalAddress.CountryCode = getCountryCode(txtPntCountry.Text.Trim)
            Me.person.AlternativePhone = txtCellNo.Text.Trim
            Me.person.Phone = txtPhoneNo.Text.Trim
            Me.person.Email = txtEmailAddress.Text.Trim
            Me.person.SectorType = 0
            Me.person.SectorCode = 0
            Me.person.Fax = txtFax.Text.Trim

            If Me.person.Insert() Then
                Dim userlog As UserLog = New UserLog(Me.pvtUser, Me.pvtUser.GetTask("Add Person"), "New person added; reference no is '" & Me.person.ID & "'")
                userlog.Add()

                MsgBox("Information has been saved successfully.")
                LockComponent(True)
                cmdEdit.Enabled = True
                cmdAdd.Text = "Add"
                cmdClose.Text = "Close"
                rbtClientID.Checked = True
                txtSearch.Text = Me.person.ID
                dgvSearchResult.Enabled = True
                GroupBox1.Enabled = True
            End If
        End If
    End Sub

    Private Function CertifyValidation(Optional ByVal ClientID As String = "") As Boolean
        Dim rptSuccess As Boolean = True

        If ClientID <> "" Then
            If txtNID.Text.Trim <> "" Then
                If DataValidation.NID(txtNID.Text.Trim) Then
                    lblNIDNumber.ForeColor = Color.Black
                Else
                    lblNIDNumber.ForeColor = Color.Fuchsia
                    rptSuccess = False
                End If
            End If
            If txtTIN.Text.Trim <> "" Then
                If DataValidation.TIN(txtTIN.Text.Trim) Then
                    TIN.ForeColor = Color.Black
                Else
                    TIN.ForeColor = Color.Fuchsia
                    rptSuccess = False
                End If
            End If
            If txtEmailAddress.Text.Trim <> "" Then
                If DataValidation.Email(txtEmailAddress.Text.Trim) Then
                    lblEmail.ForeColor = Color.Black
                Else
                    lblEmail.ForeColor = Color.Fuchsia
                    rptSuccess = False
                End If
            End If
        End If

        Return rptSuccess
    End Function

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

    Private Sub txtNID_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtNID.KeyPress
        If Not (e.KeyChar >= Chr(Keys.D0) AndAlso e.KeyChar <= Chr(Keys.D9)) Then
            If Not e.KeyChar = Chr(Keys.Back) Then
                e.KeyChar = Chr(Keys.None)
            End If
        ElseIf (txtNID.Text.Trim.Length = 17 And Not txtNID.SelectionLength > 0) Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtPhoneNo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPhoneNo.KeyPress
        If Not (e.KeyChar >= Chr(Keys.D0) AndAlso e.KeyChar <= Chr(Keys.D9)) Then
            If Not e.KeyChar = Chr(Keys.Back) Then
                e.KeyChar = Chr(Keys.None)
            End If
        ElseIf (txtPhoneNo.Text.Trim.Length = 20 And Not txtPhoneNo.SelectionLength > 0) Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtPrmAdd_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPrmAdd.KeyPress
        If txtPrmAdd.Text.Trim.Length = 50 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtPntAdd_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPntAdd.KeyPress
        If txtPntAdd.Text.Trim.Length = 50 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtDocNumber_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtDocNumber.KeyPress
        If txtDocNumber.Text.Trim.Length = 20 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub comIssueOrg_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles comIssueOrg.KeyPress
        If comIssueOrg.Text.Trim.Length = 50 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub comDocType_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles comDocType.KeyPress
        If comDocType.Text.Trim.Length = 20 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub comIssuingCountry_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles comIssuingCountry.KeyPress
        e.KeyChar = Chr(Keys.None)
    End Sub

    Private Sub txtCellNo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtCellNo.KeyPress
        If e.KeyChar <> Chr(Keys.Back) Then
            If e.KeyChar = Chr(Keys.Space) Then
                e.KeyChar = Chr(Keys.None)
            Else
                Dim str As String = txtCellNo.Text.Remove(txtCellNo.SelectionStart, _
                                                     txtCellNo.SelectionLength).Insert(txtCellNo.SelectionStart, e.KeyChar)
                If DataValidation.MobileNumber(str) = False Then
                    e.KeyChar = Chr(Keys.None)
                ElseIf str.Length > 11 Then
                    e.KeyChar = Chr(Keys.None)
                End If
            End If
        End If
    End Sub

    Private Sub txtFax_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtFax.KeyPress
        If Not (e.KeyChar >= Chr(Keys.D0) AndAlso e.KeyChar <= Chr(Keys.D9)) Then
            If Not e.KeyChar = Chr(Keys.Back) Then
                e.KeyChar = Chr(Keys.None)
            End If
        ElseIf (txtFax.Text.Trim.Length = 20 And Not txtFax.SelectionLength > 0) Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub EmailAddress_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtEmailAddress.KeyPress
        If txtEmailAddress.Text.Trim.Length = 40 Then
            e.KeyChar = Chr(Keys.None)
        End If
    End Sub

    Private Sub txtPersonalID_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPersonalID.TextChanged
        If txtPersonalID.Text.Trim = "" Then
            txtPersonalID.Text = "[Auto]"
        End If
    End Sub

    Private Sub DataGridView2_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvDocList.CellClick
        If dgvDocList.Rows.Count > 0 Then
            comDocType.Text = dgvDocList.CurrentRow.Cells(1).Value
            txtDocNumber.Text = dgvDocList.CurrentRow.Cells(2).Value
            If dgvDocList.CurrentRow.Cells(3).Value IsNot Nothing Then
                dpIssueDate.Value = Today.Date
                txtIssueDate.Text = ""
            Else
                dpIssueDate.Value = dgvDocList.CurrentRow.Cells(3).Value
                txtIssueDate.Text = Format(dgvDocList.CurrentRow.Cells(3).Value, "dd-MMM-yyyy")
            End If
            comIssueOrg.Text = dgvDocList.CurrentRow.Cells(4).Value
            comIssuingCountry.Text = dgvDocList.CurrentRow.Cells(5).Value
        End If
    End Sub

    Private Sub cmdAddtoGrid_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddtoGrid.Click
        If cmdAddtoGrid.Text = "Add to Grid" Then
            If comDocType.Text.Trim = "" Then
                MsgBox("Document Type is empty. Select document type.")
            ElseIf txtDocNumber.Text.Trim = "" Then
                MsgBox("Document Number is empty. Insert document number.")
            ElseIf txtIssueDate.Text.Trim = "" Then
                MsgBox("Issue date field is empty. Select a date.")
            ElseIf comIssueOrg.Text.Trim = "" Then
                MsgBox("Issuing organization field is empty. Select an organization.")
            ElseIf comIssuingCountry.Text.Trim = "" Then
                MsgBox("Issuing country field is empty. Select a country.")
            Else

                Dim serial As Integer = dgvDocList.RowCount + 1
                Dim type As String = comDocType.Text.Trim
                Dim number As String = txtDocNumber.Text.Trim
                Dim [Date] As String = txtIssueDate.Text.Trim
                Dim organization As String = comIssueOrg.Text.Trim
                Dim countryCode As String = getCountryCode(comIssuingCountry.Text.Trim)

                For i As Integer = 0 To dgvDocList.RowCount - 1
                    If dgvDocList.Rows(i).Cells(1).Value = type Then
                        MsgBox("This document is already in the document list.")
                        LockDocComponent(True)
                        cmdAddtoGrid.Text = "New Row"
                        cmdDeleteRow.Enabled = True
                        cmdEditRow.Enabled = True
                        Exit Sub
                    End If
                Next
                person.AddDocument(serial, type, number, [Date], organization, countryCode)
                dgvDocList.DataSource = person.DocumentListAsDataTable

                LockDocComponent(True)
                cmdAddtoGrid.Text = "New Row"
                cmdDeleteRow.Enabled = True
                cmdEditRow.Enabled = True
            End If
        ElseIf cmdAddtoGrid.Text = "New Row" Then
            comDocType.SelectedIndex = -1
            comIssueOrg.SelectedIndex = -1
            txtDocNumber.Text = ""
            txtIssueDate.Text = ""
            comIssuingCountry.SelectedIndex = -1

            LockDocComponent(False)
            cmdAddtoGrid.Text = "Add to Grid"
            cmdDeleteRow.Enabled = False
            cmdEditRow.Enabled = False
        End If

    End Sub

    Private Sub cmdDeleteRow_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDeleteRow.Click
        If dgvDocList.Rows.Count > 0 Then
            person.DeleteDocument(dgvDocList.CurrentRow.Cells(0).Value)
            dgvDocList.DataSource = person.DocumentListAsDataTable

            If dgvDocList.RowCount > 0 Then
                comDocType.Text = dgvDocList.Rows(0).Cells("DocType").Value.ToString
                txtDocNumber.Text = dgvDocList.Rows(0).Cells("DocNumber").Value.ToString
                txtIssueDate.Text = dgvDocList.Rows(0).Cells("IssueDate").Value.ToString
                comIssueOrg.Text = dgvDocList.Rows(0).Cells("IssueOrg").Value.ToString
                comIssuingCountry.Text = dgvDocList.Rows(0).Cells("IssueCountryCode").Value.ToString
            Else
                comDocType.SelectedIndex = -1
                txtDocNumber.Text = ""
                txtIssueDate.Text = ""
                comIssueOrg.SelectedIndex = -1
                comIssuingCountry.Text = ""
                comIssuingCountry.SelectedIndex = -1
            End If
        End If
    End Sub

    Private Sub cmdEditRow_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdEditRow.Click
        If cmdEditRow.Text = "Edit Row" Then
            cmdEditRow.Text = "Update Row"
            cmdAddtoGrid.Enabled = False
            cmdDeleteRow.Enabled = False
            LockDocComponent(False)
        ElseIf cmdEditRow.Text = "Update Row" Then
            If comDocType.Text.Trim = "" Then
                MsgBox("Please select a row from datagrid.")
            ElseIf txtDocNumber.Text.Trim = "" Then
                MsgBox("Document No. field is empty. Please enter document no.")
            ElseIf comIssueOrg.Text.Trim = "" Then
                MsgBox("Name of issuing organization is emptty. Please select/enter name of the issuing organization")
            ElseIf txtIssueDate.Text = "" Then
                MsgBox("Issue date field is empty. Please select a date.")
            ElseIf comIssuingCountry.Text = "" Then
                MsgBox("Issuing country is empty. Please select a country")
            Else


                Dim slNo As Integer = dgvDocList.CurrentRow.Cells("SlNo").Value
                Dim type As String = comDocType.Text.Trim
                Dim number As String = txtDocNumber.Text.Trim
                Dim [date] As String = txtIssueDate.Text
                Dim org As String = comIssueOrg.Text.Trim
                Dim cntCode As String = getCountryCode(comIssuingCountry.Text.Trim)

                'For i As Integer = 0 To dgvDocList.RowCount - 1
                '    If dgvDocList.Rows(i).Cells(1).Value = type Then
                '        MsgBox("Same type document presents in the document list. The document can't be updated")

                '        cmdEditRow.Text = "Edit Row"
                '        cmdAddtoGrid.Enabled = True
                '        cmdDeleteRow.Enabled = True

                '        LockDocComponent(True)
                '        Exit Sub
                '    End If
                'Next

                Me.person.UpdateDocument(slNo, type, number, [date], org, cntCode)
                dgvDocList.DataSource = person.DocumentListAsDataTable

                cmdEditRow.Text = "Edit Row"
                cmdAddtoGrid.Enabled = True
                cmdDeleteRow.Enabled = True

                LockDocComponent(True)
            End If
        End If
    End Sub

    Private Sub comGender_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles comGender.LostFocus
        If comGender.Text <> "" Then
            lblGender.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtPrmAdd_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPrmAdd.LostFocus
        If txtPrmAdd.Text.Trim <> "" Then
            lblPrmStreetAddress.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtPntAdd_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPntAdd.LostFocus
        If txtPntAdd.Text.Trim <> "" Then
            lblPntStreetAddress.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtPhoneNo_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPhoneNo.LostFocus
        If txtPhoneNo.Text.Trim <> "" Then
            lblCellNo.ForeColor = Color.Black
            lblPhoneNo.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtCellNo_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCellNo.LostFocus
        If txtCellNo.Text.Trim <> "" Then
            lblCellNo.ForeColor = Color.Black
            lblPhoneNo.ForeColor = Color.Black
        End If
    End Sub

    Private Sub cmdDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDelete.Click
        If cmdDelete.Text = "Select" Then
            If Me.parnForm.Name.ToLower = "frmcompany" Then
                Me.parnForm.Controls.Item("tbcCompanyInfo").Controls.Item("TabPage3").Controls.Item("txtSharholderID").Text = txtPersonalID.Text
            ElseIf Me.parnForm.Name.ToLower = "frmloan" Then
                If rtnOpt = 1 Then
                    Me.parnForm.Controls("tbcAdditionalInfo").Controls("tbpCoBorrower").Controls("txtCoBorrowerID").Text = txtPersonalID.Text
                ElseIf rtnOpt = 2 Then
                    Me.parnForm.Controls("tbcAdditionalInfo").Controls("tbpGuarantor").Controls("txtGuarantorId").Text = txtPersonalID.Text
                ElseIf rtnOpt = 3 Then
                    Me.parnForm.Controls("gpbGeneralInfo").Controls("txtClientID").Text = txtPersonalID.Text
                    Me.parnForm.Controls("gpbGeneralInfo").Controls("lblClientName").Text = txtName.Text
                End If
            End If
            Me.Close()
        ElseIf cmdDelete.Text = "Delete" Then
            If MsgBox("Do you want to delete this entry?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                If Me.person.Delete() Then
                    Dim userlog As UserLog = New UserLog(Me.pvtUser, Me.pvtUser.GetTask("Delete Person"), "Person with id '" & Me.person.ID & "' has been deleted")
                    userlog.Add()

                    MsgBox("The entry has been deleted successfully.")
                    txtSearch.Text = ""
                    rbtClientID_Click(sender, e)
                End If
            End If
        End If
    End Sub

    Private Sub rbtClientID_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtClientID.Click
        Dim SearchOption As String = "ClientID"
        SearchResult(, SearchOption)

        If dgvSearchResult.RowCount = 0 Then
            ClearField()
            DefaultColorAndText()
        End If

        txtSearch.Text = ""
        txtSearch.Focus()
    End Sub

    Private Sub rbtClientName_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtClientName.Click
        Dim SearchOption As String = "ClientName"
        SearchResult(, SearchOption)

        If dgvSearchResult.RowCount = 0 Then
            ClearField()
            DefaultColorAndText()
        End If

        txtSearch.Text = ""
        txtSearch.Focus()
    End Sub

    Private Sub rbtLoanRefNo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtLoanRefNo.Click
        Dim SearchOption As String = "LoanRefNo"
        SearchResult(, SearchOption)

        If dgvSearchResult.RowCount = 0 Then
            ClearField()
            DefaultColorAndText()
        End If

        txtSearch.Text = ""
        txtSearch.Focus()
    End Sub

    Private Sub rbtDepositRefNo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim SearchOption As String = "DepositRefNo"
        SearchResult(, SearchOption)

        If dgvSearchResult.RowCount = 0 Then
            ClearField()
            DefaultColorAndText()
        End If

        txtSearch.Text = ""
        txtSearch.Focus()
    End Sub

    Private Sub rbtNationalID_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtNationalID.Click
        Dim SearchOption As String = "NID"
        SearchResult(, SearchOption)

        If dgvSearchResult.RowCount = 0 Then
            ClearField()
            DefaultColorAndText()
        End If

        txtSearch.Text = ""
        txtSearch.Focus()
    End Sub

    Private Sub rbtTIN_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtTIN.Click
        Dim SearchOption As String = "TIN"
        SearchResult(, SearchOption)

        If dgvSearchResult.RowCount = 0 Then
            ClearField()
            DefaultColorAndText()
        End If

        txtSearch.Text = ""
        txtSearch.Focus()
    End Sub

    Private Sub dgvSearchResult_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgvSearchResult.SelectionChanged
        Try
            Dim PersonID As String = dgvSearchResult.CurrentRow.Cells(0).Value.ToString.Trim
            Me.person = New Person(PersonID)
            SetFieldValue()
            MarkBlankField()
        Catch ex As Exception
            'MsgBox(ex.Message)
            ClearField()
        End Try
    End Sub

    Private Sub txtDOB_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDOB.TextChanged
        If txtDOB.Text <> "" Then
            Try
                dpDOB.Value = CDate(txtDOB.Text)
            Catch ex As Exception
            End Try
        End If
    End Sub

    Private Sub dgvSearchResult_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvSearchResult.CellContentClick

    End Sub
End Class