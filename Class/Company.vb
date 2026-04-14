Imports IntegratedSystem.Domain
Imports System.Data.Common
Imports System.Data.SqlClient

Public Class Company
    Inherits Client

    Private ListOfShareholder As List(Of Shareholder)

    <VBFixedString(12)> Private companyId As String
    Private pvtName As Name
    Private companySectorType As Integer
    <VBFixedString(6)> Private companySectorCode As String
    Private companyLegalForm As Integer
    <VBFixedString(12)> Private companyTin As String
    <VBFixedString(20)> Private companyPhoneNumber1 As String
    <VBFixedString(20)> Private companyPhoneNumber2 As String
    <VBFixedString(20)> Private companyFax As String
    <VBFixedString(40)> Private companyEmail As String
    <VBFixedString(40)> Private companyContactPerson As String
    <VBFixedString(20)> Private contactPersonPhoneNo As String
    <VBFixedString(40)> Private contactPEmail As String
    <VBFixedString(40)> Private contactPPosition As String
    <VBFixedString(10)> Private companyBusinessType As String
    Private companyAddress As Address
    Private companyAdditionalAddress As Address
    Private pvtBuildSucceed As Boolean

    Public Sub New()
        MyBase.New()
        Me.companyId = ""
        Me.pvtName = New Name()
        'Me.companyTitle = ""
        'Me.companyName = ""
        Me.companySectorType = 0
        Me.companySectorCode = ""
        Me.companyLegalForm = 0
        Me.companyTin = ""
        Me.companyPhoneNumber1 = ""
        Me.companyPhoneNumber2 = ""
        Me.companyFax = ""
        Me.companyEmail = ""
        Me.companyContactPerson = ""
        Me.contactPersonPhoneNo = ""
        Me.contactPEmail = ""
        Me.contactPPosition = ""
        Me.companyBusinessType = ""
        Me.companyAddress = New Address()
        Me.companyAdditionalAddress = New Address()
        Me.ListOfShareholder = New List(Of Shareholder)
        Me.pvtBuildSucceed = False
    End Sub

    Public Sub New(ByVal id As String)
        Me.companyId = ""
        Me.pvtName = New Name()
        'Me.companyTitle = ""
        'Me.companyName = ""
        Me.companySectorType = 0
        Me.companySectorCode = ""
        Me.companyLegalForm = 0
        Me.companyTin = ""
        Me.companyPhoneNumber1 = ""
        Me.companyPhoneNumber2 = ""
        Me.companyFax = ""
        Me.companyEmail = ""
        Me.companyContactPerson = ""
        Me.contactPersonPhoneNo = ""
        Me.contactPEmail = ""
        Me.contactPPosition = ""
        Me.companyBusinessType = ""
        Me.companyAddress = New Address()
        Me.companyAdditionalAddress = New Address()
        Me.ListOfShareholder = New List(Of Shareholder)
        Me.pvtBuildSucceed = Build(id)
    End Sub

    Private Sub ResetMember()
        Me.companyId = ""
        Me.pvtName = New Name()
        'Me.companyTitle = ""
        'Me.companyName = ""
        Me.companySectorType = 0
        Me.companySectorCode = ""
        Me.companyLegalForm = 0
        Me.companyTin = ""
        Me.companyPhoneNumber1 = ""
        Me.companyPhoneNumber2 = ""
        Me.companyFax = ""
        Me.companyEmail = ""
        Me.companyContactPerson = ""
        Me.contactPersonPhoneNo = ""
        Me.contactPEmail = ""
        Me.contactPPosition = ""
        Me.companyBusinessType = ""
        Me.companyAddress = New Address()
        Me.companyAdditionalAddress = New Address()
    End Sub

    Public Overrides Function Build(ByVal CompanyID As String) As Boolean
        Dim sucRpt As Boolean = False
        Dim dtTable As New DataTable
        Dim cmd As DbCommand = db.MyCommand

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Select * from tbl_Company Where CompanyID = '" & CompanyID & "'"
            dtTable.Load(cmd.ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            MsgBox(ex.Message)
        Finally
            db.Close()
        End Try

        If dtTable IsNot Nothing Then
            If dtTable.Rows.Count = 1 Then
                Me.companyId = dtTable.Rows(0).Item("CompanyID").ToString
                Me.pvtName.Title = dtTable.Rows(0).Item("Title").ToString
                Me.pvtName.Name = dtTable.Rows(0).Item("TradeName").ToString
                If dtTable.Rows(0).Item("SectorType").ToString <> "" Then
                    Me.companySectorType = CInt(dtTable.Rows(0).Item("SectorType").ToString)
                Else
                    Me.companySectorType = 0
                End If
                Me.companySectorCode = dtTable.Rows(0).Item("SectorCode").ToString
                If dtTable.Rows(0).Item("LegalForm").ToString <> "" Then
                    Me.companyLegalForm = dtTable.Rows(0).Item("LegalForm").ToString
                Else
                    Me.companyLegalForm = 0
                End If
                Me.companyTin = dtTable.Rows(0).Item("TIN").ToString
                Me.companyAddress.StreetAddress = dtTable.Rows(0).Item("AddStreet").ToString
                Me.companyAddress.PostOffice = dtTable.Rows(0).Item("AddPostalOffice").ToString
                Me.companyAddress.PoliceStation = dtTable.Rows(0).Item("AddPoliceStation").ToString
                Me.companyAddress.District = dtTable.Rows(0).Item("AddDistrictCode").ToString
                Me.companyAddress.PostCode = dtTable.Rows(0).Item("AddPostalCode").ToString
                Me.companyAddress.CountryCode = dtTable.Rows(0).Item("AddCountryCode").ToString

                Me.companyPhoneNumber1 = dtTable.Rows(0).Item("PhoneNumber1").ToString
                Me.companyPhoneNumber2 = dtTable.Rows(0).Item("PhoneNumber2").ToString
                Me.companyFax = dtTable.Rows(0).Item("Fax").ToString
                Me.companyEmail = dtTable.Rows(0).Item("Email").ToString

                Me.companyContactPerson = dtTable.Rows(0).Item("ContactPerson").ToString
                Me.contactPersonPhoneNo = dtTable.Rows(0).Item("CPPhoneNo").ToString
                Me.contactPEmail = dtTable.Rows(0).Item("CPEmail").ToString

                Me.companyAdditionalAddress.StreetAddress = dtTable.Rows(0).Item("FacAddStreet").ToString
                Me.companyAdditionalAddress.PostOffice = dtTable.Rows(0).Item("FacAddPostalOffice").ToString
                Me.companyAdditionalAddress.PoliceStation = dtTable.Rows(0).Item("FacAddPoliceStation").ToString
                Me.companyAdditionalAddress.District = dtTable.Rows(0).Item("FacAddDistrictCode").ToString
                Me.companyAdditionalAddress.PostCode = dtTable.Rows(0).Item("FacAddPostalCode").ToString
                Me.companyAdditionalAddress.CountryCode = dtTable.Rows(0).Item("FacAddCountryCode").ToString

                Me.contactPPosition = dtTable.Rows(0).Item("CPPosition").ToString
                Me.companyBusinessType = dtTable.Rows(0).Item("BusinessType").ToString
                Me.BuildShareholderList()
                sucRpt = True
            End If
        End If

        Return sucRpt
    End Function

    Public Overrides Function Insert() As Boolean
        Dim sucRpt As Boolean = False
        Dim cmdText As String = ""
        Dim cmd As DbCommand = db.MyCommand
        Dim newID As String = ""

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Select dbo.NewCompanyID()"
            newID = cmd.ExecuteScalar.ToString
        Catch ex As Exception

        Finally
            db.Close()
        End Try

        If newID = "" Then

            MsgBox("New Company Id can not be issued due to some technical difficulties." _
                                & " Please contact with the vendor.")
            Return sucRpt
            Exit Function
        End If
        Me.companyId = newID

        'process numeric data type
        Dim secType As String = ""
        Dim secCode As String = ""
        Dim lgForm As String = ""
        Dim pCode As String = ""
        Dim apCode As String = ""

        If Me.companySectorType = 0 Then
            secType = "null"
        Else : secType = Me.companySectorType
        End If
        If Me.companySectorCode = "" Then
            secCode = "null"
        Else : secCode = Me.companySectorCode
        End If
        If Me.companyLegalForm = 0 Then
            lgForm = "null"
        Else : lgForm = Me.companyLegalForm
        End If
        If Me.companyAddress.PostCode = "" Then
            pCode = "null"
        Else : pCode = Me.companyAddress.PostCode
        End If
        If Me.companyAdditionalAddress.PostCode = "" Then
            apCode = "null"
        Else : apCode = Me.companyAdditionalAddress.PostCode
        End If

        cmdText = "Insert into tbl_Company (CompanyID, Title, TradeName, SectorType, SectorCode, " _
            & "LegalForm, TIN, AddStreet, AddPostalOffice, AddPoliceStation, AddDistrictCode, " _
            & "AddPostalCode, AddCountryCode, PhoneNumber1, PhoneNumber2, Fax, " _
            & "Email, ContactPerson, CPPhoneNo, CPEmail, FacAddStreet, " _
            & "FacAddPostalOffice, FacAddPoliceStation, FacAddDistrictCode, " _
            & "FacAddPostalCode, FacAddCountryCode, CPPosition, BusinessType) Values("

        cmdText &= "'" & newID & "', "
        cmdText &= "'" & Me.pvtName.Title & "', "
        cmdText &= "'" & Me.pvtName.Name & "', "
        cmdText &= secType & ", "
        cmdText &= secCode & ", "
        cmdText &= lgForm & ", "
        cmdText &= "'" & Me.companyTin & "', "
        cmdText &= "'" & Me.companyAddress.StreetAddress & "', "
        cmdText &= "'" & Me.companyAddress.PostOffice & "', "
        cmdText &= "'" & Me.companyAddress.PoliceStation & "', "
        cmdText &= "'" & Me.companyAddress.District & "', "
        cmdText &= pCode & ", "
        cmdText &= "'" & getCountryCode(Me.companyAddress.CountryCode) & "', "
        cmdText &= "'" & Me.companyPhoneNumber1 & "', "
        cmdText &= "'" & Me.companyPhoneNumber2 & "', "
        cmdText &= "'" & Me.companyFax & "', "
        cmdText &= "'" & Me.companyEmail & "', "
        cmdText &= "'" & Me.companyContactPerson & "', "
        cmdText &= "'" & Me.contactPersonPhoneNo & "', "
        cmdText &= "'" & Me.contactPEmail & "', "
        cmdText &= "'" & Me.companyAdditionalAddress.StreetAddress & "', "
        cmdText &= "'" & Me.companyAdditionalAddress.PostOffice & "', "
        cmdText &= "'" & Me.companyAdditionalAddress.PoliceStation & "', "
        cmdText &= "'" & Me.companyAdditionalAddress.District & "', "
        cmdText &= apCode & ", "
        cmdText &= "'" & getCountryCode(Me.companyAdditionalAddress.CountryCode) & "', "
        cmdText &= "'" & Me.contactPPosition & "', "
        cmdText &= "'" & Me.companyBusinessType & "')"

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = cmdText
            cmd.ExecuteNonQuery()
            sucRpt = True
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            db.Close()
        End Try

        For i As Integer = 0 To ListOfShareholder.Count - 1
            Dim shareholder As Shareholder = ListOfShareholder.Item(i)
            shareholder.Insert()
        Next

        Return sucRpt
    End Function

    Public Overrides Function Update() As Boolean

        Dim sucRpt As Boolean = False
        If Me.companyId <> "" Then
            Dim cmdText As String = ""
            Dim cmd As DbCommand = db.MyCommand

            'process numeric data type
            Dim secType As String = ""
            Dim secCode As String = ""
            Dim lgForm As String = ""
            Dim pCode As String = ""
            Dim apCode As String = ""

            If Me.companySectorType = 0 Then
                secType = "null"
            Else
                secType = Me.companySectorType
            End If
            If Me.companySectorCode = "" Then
                secCode = "null"
            Else
                secCode = Me.companySectorCode
            End If
            If Me.companyLegalForm = 0 Then
                lgForm = "null"
            Else
                lgForm = Me.companyLegalForm
            End If
            If Me.companyAddress.PostCode = "" Then
                pCode = "null"
            Else
                pCode = Me.companyAddress.PostCode
            End If
            If Me.companyAdditionalAddress.PostCode = "" Then
                apCode = "null"
            Else
                apCode = Me.companyAdditionalAddress.PostCode
            End If

            cmdText = "Update tbl_Company " _
                        & "Set Title = '" & Me.pvtName.Title & "', " _
                        & "TradeName = '" & Me.pvtName.Name & "', " _
                        & "SectorType = " & secType & ", " _
                        & "SectorCode = " & secCode & ", " _
                        & "LegalForm = " & lgForm & ", " _
                        & "TIN = '" & Me.companyTin & "', " _
                        & "AddStreet = '" & Me.companyAddress.StreetAddress & "', " _
                        & "AddPostalOffice = '" & Me.companyAddress.PostOffice & "', " _
                        & "AddPoliceStation = '" & Me.companyAddress.PoliceStation & "', " _
                        & "AddDistrictCode = '" & Me.companyAddress.District & "', " _
                        & "AddPostalCode = " & pCode & ", " _
                        & "AddCountryCode = '" & Domain.getCountryCode(Me.companyAddress.CountryCode) & "', " _
                        & "PhoneNumber1 = '" & Me.companyPhoneNumber1 & "', " _
                        & "PhoneNumber2 = '" & Me.companyPhoneNumber2 & "', " _
                        & "Fax = '" & Me.companyFax & "', " _
                        & "Email = '" & Me.companyEmail & "', " _
                        & "ContactPerson = '" & Me.companyContactPerson & "', " _
                        & "CPPhoneNo = '" & Me.contactPersonPhoneNo & "', " _
                        & "CPEmail = '" & Me.contactPEmail & "', " _
                        & "FacAddStreet = '" & Me.companyAdditionalAddress.StreetAddress & "', " _
                        & "FacAddPostalOffice = '" & Me.companyAdditionalAddress.PostOffice & "', " _
                        & "FacAddPoliceStation = '" & Me.companyAdditionalAddress.PoliceStation & "', " _
                        & "FacAddDistrictCode = '" & Me.companyAdditionalAddress.District & "', " _
                        & "FacAddPostalCode = " & apCode & ", " _
                        & "FacAddCountryCode = '" & Domain.getCountryCode(Me.companyAdditionalAddress.CountryCode) & "', " _
                        & "CPPosition = '" & Me.contactPPosition & "', " _
                        & "BusinessType = '" & Me.companyBusinessType & "' " _
                        & " Where CompanyID = '" & Me.companyId & "'"

            Try
                db.Connect()
                cmd.Connection = db.MyConnection
                cmd.CommandText = cmdText
                cmd.ExecuteNonQuery()
                sucRpt = True
            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                db.Close()
            End Try

            Dim table As DataTable = New DataTable()
            Dim column As DataColumn = New DataColumn("Id")
            column.DataType = System.Type.GetType("System.String")
            column.Unique = True
            column.AutoIncrement = False
            table.Columns.Add(column)

            column = New DataColumn("IsCompany")
            column.DataType = System.Type.GetType("System.Boolean")
            table.Columns.Add(column)

            column = New DataColumn("Role")
            column.DataType = System.Type.GetType("System.Int32")
            table.Columns.Add(column)

            For Each shareholder As Shareholder In Me.ListOfShareholder
                Dim row As DataRow = table.NewRow()
                row.Item("Id") = shareholder.MySelf.ID
                row.Item("IsCompany") = shareholder.amICompany
                row.Item("Role") = shareholder.MyRole
                table.Rows.Add(row)
            Next

            Try
                If db.MyConnection.State <> ConnectionState.Open Then db.Connect()
                Dim command As SqlCommand = db.MyCommand("AddCompanyShareholder")
                command.CommandType = CommandType.StoredProcedure

                command.Parameters.AddWithValue("@CompanyId", Me.companyId)
                command.Parameters(0).SqlDbType = SqlDbType.VarChar
                command.Parameters.AddWithValue("@ListOfShareholder", table)
                command.Parameters(1).SqlDbType = SqlDbType.Structured

                command.ExecuteNonQuery()
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Information, "Company")
            Finally
                If db.MyConnection.State <> ConnectionState.Closed Then db.Close()
            End Try
        End If

        Return sucRpt
    End Function

    Public Overrides Function Search(Optional ByVal SearchKey As String = "", Optional ByVal SearchOption As String = "") As DataTable
        Dim dtTable As New DataTable
        Dim cmdText As String = ""

        If SearchKey <> "" Then
            If SearchOption = "CompanyID" Then
                cmdText = "Select CompanyID, Ltrim(isnull(Title,'')+' '+ TradeName) as Name " _
                                    & "from tbl_Company " _
                                    & "where CompanyID like '%" & SearchKey & "%' order by Name"

            ElseIf SearchOption = "CompanyName" Then
                cmdText = "Select CompanyID, Ltrim(isnull(Title,'')+' '+ TradeName) as Name " _
                                    & "from tbl_Company " _
                                    & "where TradeName like '%" & SearchKey & "%' order by Name"

            ElseIf SearchOption = "LoanRefNo" Then
                cmdText = "Select CompanyID, Ltrim(isnull(Title,'')+' '+ TradeName) as Name " _
                                    & "from tbl_Company " _
                                    & "where CompanyID in (Select ClientID from tbl_Loan " _
                                    & "where LoanNo like '%" & SearchKey & "%')"

            ElseIf SearchOption = "DepositRefNo" Then
                cmdText = "Select CompanyID, Ltrim(isnull(Title,'')+' '+ TradeName) as Name " _
                                    & "from tbl_Company " _
                                    & "where CompanyID in (Select ClientID from tbl_Deposit " _
                                    & "where RefNo like '%" & SearchKey & "%')"
            End If
        Else
            If SearchOption = "LoanRefNo" Then
                cmdText = "Select CompanyId, Ltrim(isnull(Title,'')+' '+ TradeName) as Name from tbl_Company" _
                                    & " Where CompanyId in (Select ClientID from tbl_Loan)"

            ElseIf SearchOption = "DepositRefNo" Then
                cmdText = "Select CompanyId, Ltrim(isnull(Title,'')+' '+ TradeName) as Name from tbl_Company" _
                                    & " Where CompanyId in (Select ClientID from tbl_Deposit)"
            Else
                cmdText = "Select CompanyID, Ltrim(isnull(Title,'')+' '+ TradeName) as Name " _
                                    & "from tbl_Company order by len(CompanyID)"
            End If
        End If
        If cmdText <> "" Then
            Dim cmd As DbCommand = db.MyCommand
            Try
                db.Connect()
                cmd.Connection = db.MyConnection
                cmd.CommandText = cmdText
                dtTable.Load(cmd.ExecuteReader)
            Catch ex As Exception
                dtTable = Nothing
                MsgBox(ex.Message)
            Finally
                db.Close()
            End Try
        End If
        Return dtTable
    End Function

    Public Overrides Function Delete() As Boolean
        Dim i As Integer = -1
        Dim sucRpt As Boolean = False
        If CheckLoanEntries() Then
            MsgBox("This entry has been sanctioned a loan. The entry can not be deleted." _
                                & vbCrLf & "Please contact your Data Manager.")
        Else
            Try
                db.Connect()
                cmd.Connection = db.MyConnection
                cmd.CommandText = "Delete From tbl_Company Where CompanyID = '" & Me.companyId & "'"
                i = cmd.ExecuteNonQuery()
            Catch ex As Exception
                i = -1
                MsgBox(ex.Message)
            Finally
                db.Close()
            End Try

            If i > 0 Then
                For j As Integer = 0 To ListOfShareholder.Count - 1
                    Dim shareholder As Shareholder = ListOfShareholder.Item(i)
                    If shareholder.Exist Then
                        shareholder.Delete()
                        If shareholder.MySelf.Exist Then
                            shareholder.MySelf.Delete()
                        End If
                    End If
                Next
                ListOfShareholder.Clear()
            End If
        End If

        Return sucRpt
    End Function
    Private Function CheckLoanEntries() As Boolean
        Dim i As Integer = -1
        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Select Count(*) From tbl_Loan Where ClientID = '" & Me.companyId & "'"
            i = cmd.ExecuteScalar
        Catch ex As Exception
            i = -1
            MsgBox(ex.Message)
        Finally
            db.Close()
        End Try

        If i > 0 Then
            Return True
        Else
            Return False
        End If
    End Function
    'Methods and Property related of Shareholder
    Private Sub BuildShareholderList()
        Dim dtTable As New DataTable
        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Select ShareholderID, Role, IsCompany From tbl_Shareholder " _
                                & "Where CompanyID = '" & companyId & "'"
            dtTable.Load(cmd.ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            MsgBox(ex.Message)
        Finally
            db.Close()
        End Try

        If dtTable IsNot Nothing Then
            For i As Integer = 0 To dtTable.Rows.Count - 1
                Dim shareholder As New Shareholder(Me, dtTable.Rows(i).Item("ShareholderID"), _
                                                   dtTable.Rows(i).Item("IsCompany"), dtTable.Rows(i).Item("Role"))
                Me.ListOfShareholder.Add(shareholder)
            Next
        End If
    End Sub

    Public Function ShareholderListAsDatatable() As DataTable
        Dim dtTable As New DataTable

        Dim id As DataColumn = New DataColumn("ID")
        id.DataType = System.Type.GetType("System.String")
        id.ReadOnly = False
        id.Unique = False
        id.AutoIncrement = False
        dtTable.Columns.Add(id)

        Dim isCompany As DataColumn = New DataColumn("Name")
        isCompany.DataType = System.Type.GetType("System.String")
        isCompany.ReadOnly = False
        isCompany.Unique = False
        isCompany.AutoIncrement = False
        dtTable.Columns.Add(isCompany)

        Dim role As DataColumn = New DataColumn("Role")
        role.DataType = System.Type.GetType("System.String")
        role.ReadOnly = False
        role.Unique = False
        role.AutoIncrement = False
        dtTable.Columns.Add(role)

        For i As Integer = 0 To ListOfShareholder.Count - 1
            Dim newRow As DataRow = dtTable.NewRow()
            newRow.Item("ID") = ListOfShareholder.Item(i).MySelf.ID
            newRow.Item("Name") = ListOfShareholder.Item(i).MySelf.Name.FullName
            newRow.Item("Role") = getShareholderRole(ListOfShareholder.Item(i).MyRole)
            dtTable.Rows.Add(newRow)
        Next

        Return dtTable
    End Function

    Public Overloads Sub DeleteShareholderFromList(ByVal id As String)
        For i As Integer = 0 To Me.ListOfShareholder.Count - 1
            If Me.ListOfShareholder.Item(i).MySelf.ID = id Then
                Me.ListOfShareholder.RemoveAt(i)
                Exit For
            End If
        Next
    End Sub

    Public Overloads Sub DeleteShareholderFromList(ByVal shareholder As Company)
        For i As Integer = 0 To Me.ListOfShareholder.Count - 1
            If Me.ListOfShareholder.Item(i).Equals(shareholder) Then
                Me.ListOfShareholder.RemoveAt(i)
                Exit For
            End If
        Next
    End Sub

    Public Overloads Sub DeleteShareholderFromList(ByVal shareholder As Person)
        For i As Integer = 0 To Me.ListOfShareholder.Count - 1
            If Me.ListOfShareholder.Item(i).Equals(shareholder) Then
                Me.ListOfShareholder.RemoveAt(i)
                Exit For
            End If
        Next
    End Sub

    Public Overloads Sub AddShareholderToList(ByVal id As String, ByVal isCompany As Boolean, ByVal role As Integer)
        Dim shareholder As New Shareholder(Me, id, isCompany, role)
        Me.ListOfShareholder.Add(shareholder)
    End Sub

    Public Overloads Sub AddShareholderToList(ByRef company As Company, ByVal role As Integer)
        Dim shareholder As New Shareholder(Me, company, role)
        Me.ListOfShareholder.Add(shareholder)
    End Sub

    Public Overloads Sub AddShareholderToList(ByRef person As Person, ByVal role As Integer)
        Dim shareholder As New Shareholder(Me, person, role)
        Me.ListOfShareholder.Add(shareholder)
    End Sub

    Public Overloads Sub AddShareholderToList(ByVal Shareholder As Shareholder)
        Me.ListOfShareholder.Add(Shareholder)
    End Sub

    Private Sub ExportShareholderDataToDatabase()
        For i As Integer = 0 To ListOfShareholder.Count - 1
            Dim shareholder As Shareholder = ListOfShareholder.Item(i)
            If shareholder.Exist Then
                shareholder.Update()
            Else : shareholder.Insert()
            End If
        Next
    End Sub

    Public Overrides Function Exist() As Boolean
        Dim i As Integer = -1

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Select Count(*) From tbl_Company Where CompanyID = '" & Me.companyId & "'"
            i = cmd.ExecuteScalar
        Catch ex As Exception
            i = -1
            MsgBox(ex.Message)
        Finally
            db.Close()
        End Try

        If i > 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Property SectorType() As Integer
        Get
            Return companySectorType
        End Get
        Set(ByVal value As Integer)
            companySectorType = value
        End Set
    End Property

    Public Property SectorCode() As String
        Get
            Return companySectorCode
        End Get
        Set(ByVal value As String)
            companySectorCode = value
        End Set
    End Property

    Public Property LegalForm() As Integer
        Get
            Return companyLegalForm
        End Get
        Set(ByVal value As Integer)
            companyLegalForm = value
        End Set
    End Property

    Public Property TIN() As String
        Get
            Return companyTin
        End Get
        Set(ByVal value As String)
            companyTin = value
        End Set
    End Property

    Public Overrides Property Phone() As String
        Get
            Return companyPhoneNumber1
        End Get
        Set(ByVal value As String)
            companyPhoneNumber1 = value
        End Set
    End Property

    Public Overrides Property AlternativePhone() As String
        Get
            Return companyPhoneNumber2
        End Get
        Set(ByVal value As String)
            companyPhoneNumber2 = value
        End Set
    End Property

    Public Property Fax() As String
        Get
            Return companyFax
        End Get
        Set(ByVal value As String)
            companyFax = value
        End Set
    End Property

    Public Overrides Property Email() As String
        Get
            Return companyEmail
        End Get
        Set(ByVal value As String)
            companyEmail = value
        End Set
    End Property

    Public Property ContactPersonName() As String
        Get
            Return companyContactPerson
        End Get
        Set(ByVal value As String)
            companyContactPerson = value
        End Set
    End Property

    Public Property ContactPersonPhone() As String
        Get
            Return contactPersonPhoneNo
        End Get
        Set(ByVal value As String)
            contactPersonPhoneNo = value
        End Set
    End Property

    Public Property ContactPersonEmail() As String
        Get
            Return contactPEmail
        End Get
        Set(ByVal value As String)
            contactPEmail = value
        End Set
    End Property

    Public Property ContactPersonPosition() As String
        Get
            Return contactPPosition
        End Get
        Set(ByVal value As String)
            contactPPosition = value
        End Set
    End Property

    Public Property BusinessType() As String
        Get
            Return companyBusinessType
        End Get
        Set(ByVal value As String)
            companyBusinessType = value
        End Set
    End Property

    Public Overrides Property ID() As String
        Get
            Return Me.companyId
        End Get
        Set(ByVal companyId As String)
            Me.companyId = companyId
        End Set
    End Property

    Public Overrides Property Name() As Name
        Get
            Return Me.pvtName
        End Get
        Set(ByVal name As Name)
            Me.pvtName = name
        End Set
    End Property

    'Public Overrides Property Title() As String
    '    Get
    '        Return Me.companyTitle
    '    End Get
    '    Set(ByVal companyTitle As String)
    '        Me.companyTitle = companyTitle
    '    End Set
    'End Property

    Public Overrides Property AdditionalAddress() As Address
        Get
            Return Me.companyAdditionalAddress
        End Get
        Set(ByVal additionalAddress As Address)
            Me.companyAdditionalAddress = additionalAddress
        End Set
    End Property

    Public Overrides Property Address() As Address
        Get
            Return Me.companyAddress
        End Get
        Set(ByVal Address As Address)
            Me.companyAddress = Address
        End Set
    End Property

    Public ReadOnly Property BuildSucceed() As Boolean
        Get
            Return Me.pvtBuildSucceed
        End Get
    End Property

    Public Property Shareholder() As List(Of Shareholder)
        Get
            Return Me.ListOfShareholder
        End Get
        Set(ByVal listOfShareholder As List(Of Shareholder))
            Me.ListOfShareholder = listOfShareholder
        End Set
    End Property
End Class
