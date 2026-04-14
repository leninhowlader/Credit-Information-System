Imports IntegratedSystem.Domain
Imports System.Data.Common

Public Class Person
    Inherits Client

    <VBFixedString(12)> Private personId As String
    Private pvtName As Name
    <VBFixedString(1)> Private pvtGender As String
    Private pvtFatherName As Name
    Private pvtMotherName As Name
    Private pvtSpouseName As Name
    Private pvtOccupation As Integer
    Private pvtDateOfBirth As DateTime
    <VBFixedString(20)> Private pvtBirthPlace As String
    <VBFixedString(2)> Private pvtBirthCountryCode As String
    <VBFixedString(17)> Private pvtNID As String
    Private pvtSecType As Integer
    Private pvtSecCode As Long
    <VBFixedString(12)> Private pvtTIN As String
    <VBFixedString(20)> Private pvtPhone As String
    <VBFixedString(20)> Private pvtCellNo As String
    <VBFixedString(40)> Private pvtEmail As String
    <VBFixedString(20)> Private pvtFax As String

    Private primaryAddress As Address
    Private secondaryAddress As Address
    Private ListOfDocument As List(Of Document)
    Private varBuildSucceed As Boolean

    Public Sub New()
        Me.personId = ""
        Me.pvtName = New Name()
        Me.pvtGender = ""
        Me.pvtFatherName = New Name()
        Me.pvtMotherName = New Name()
        Me.pvtSpouseName = New Name()
        Me.pvtOccupation = -1
        Me.pvtDateOfBirth = New DateTime
        Me.pvtBirthPlace = ""
        Me.pvtBirthCountryCode = ""
        Me.pvtNID = ""
        Me.pvtSecType = -1
        Me.pvtSecCode = -1
        Me.pvtTIN = ""
        Me.pvtPhone = ""
        Me.pvtCellNo = ""
        Me.pvtEmail = ""
        Me.pvtFax = ""
        primaryAddress = New Address()
        secondaryAddress = New Address()
        ListOfDocument = New List(Of Document)
        Me.varBuildSucceed = False
    End Sub

    Public Sub New(ByVal personId As String)
        Me.personId = personId
        Me.pvtName = New Name()
        Me.pvtGender = ""
        Me.pvtFatherName = New Name()
        Me.pvtMotherName = New Name()
        Me.pvtSpouseName = New Name()
        Me.pvtOccupation = -1
        Me.pvtDateOfBirth = New DateTime
        Me.pvtBirthPlace = ""
        Me.pvtBirthCountryCode = ""
        Me.pvtNID = ""
        Me.pvtSecType = -1
        Me.pvtSecCode = -1
        Me.pvtTIN = ""
        Me.pvtPhone = ""
        Me.pvtCellNo = ""
        Me.pvtEmail = ""
        Me.pvtFax = ""
        primaryAddress = New Address()
        secondaryAddress = New Address()
        ListOfDocument = New List(Of Document)
        'Me.personId = pID 
        Build()
    End Sub

    Private Sub ResetMember()
        Me.personId = ""
        Me.pvtName = New Name()
        Me.pvtGender = ""
        Me.pvtFatherName = New Name()
        Me.pvtMotherName = New Name()
        Me.pvtSpouseName = New Name()
        Me.pvtOccupation = -1
        Me.pvtDateOfBirth = New DateTime
        Me.pvtBirthPlace = ""
        Me.pvtBirthCountryCode = ""
        Me.pvtNID = ""
        Me.pvtSecType = -1
        Me.pvtSecCode = -1
        Me.pvtTIN = ""
        Me.pvtPhone = ""
        Me.pvtCellNo = ""
        Me.pvtEmail = ""
        Me.pvtFax = ""
        primaryAddress = New Address
        secondaryAddress = New Address
        ListOfDocument = New List(Of Document)
    End Sub

    Public Overrides Function Delete() As Boolean
        Dim sucRpt As Boolean = True

        If CheckLoanEntries() Then
            MsgBox("This enter has been issued loan(s). The entry can not be deleted. " _
                   & vbCrLf & "Please contact with your Data Manager")
        ElseIf CheckShareholderEntries() Then
            MsgBox("This entry is a shareholder of a company. Please delete the company first." _
                   & vbCrLf & "Please contact with your Data Manager")
        ElseIf CheckCoborrowerGuarantorEntries() Then
            MsgBox("This entry is either a co-borrower or a loan guarantor. This entry can not be deleted." _
                   & vbCrLf & "Please contact with your Data Manager")
        Else
            Try
                db.Connect()
                cmd.CommandText = "Delete From tbl_Document Where PersonID = '" & Me.personId & "'"
                cmd.ExecuteNonQuery()

                cmd.CommandText = "Delete From tbl_Person Where PersonID = '" & Me.personId & "'"
                cmd.ExecuteNonQuery()
            Catch ex As Exception
                sucRpt = False
                MsgBox(ex.Message)
            Finally
                db.Close()
            End Try

            For i As Integer = 0 To ListOfDocument.Count - 1
                Dim document As Document = ListOfDocument.Item(i)
                If document.Exist Then
                    document.Delete()
                End If
            Next
            ListOfDocument.Clear()
            If sucRpt Then ResetMember()
        End If
        Return sucRpt
    End Function

    'This function checks wheather this entry has any loan sanctioned.
    Private Function CheckLoanEntries() As Boolean
        Dim i As Integer = -1

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Select Count(*) From tbl_Loan Where ClientID = '" & Me.personId & "'"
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

    'This function checks whether or not the entry is a shareholder of a company.
    Private Function CheckShareholderEntries() As Boolean
        Dim i As Integer = -1
        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Select Count(*) From tbl_Shareholder Where ShareholderID = '" & Me.personId & "'"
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

    'This function checks whether or not the entry is a co-borrower or a guarantor of any exiting loan.
    Private Function CheckCoborrowerGuarantorEntries() As Boolean
        Dim i As Integer = -1
        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Select Count(*) From tbl_CoborrowerGuarantor Where AllyID = '" & Me.personId & "'"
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

    Public Overrides Function Insert() As Boolean
        Dim sucRpt As Boolean = True
        Dim cmdText As String = ""
        Dim PersonalID As String = ""

        Try
            db.Connect()
            cmd.CommandText = "Select dbo.NewPersonalID()"
            PersonalID = cmd.ExecuteScalar.ToString
            Me.ID = PersonalID
        Catch ex As Exception
            sucRpt = False
            MsgBox(ex.Message)
        Finally
            db.Close()
        End Try

        If PersonalID <> "" AndAlso sucRpt Then
            sucRpt = False


            cmdText = "'" & Me.ID & "',"


            If Me.Name.Title <> "" Then
                cmdText &= "'" & Me.Name.Title & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.Name.Name <> "" Then
                cmdText &= "'" & Me.Name.Name & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.Gender <> "" Then
                cmdText &= "'" & Me.Gender & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.FatherName.Title <> "" Then
                cmdText &= "'" & Me.FatherName.Title & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.FatherName.Name <> "" Then
                cmdText &= "'" & Me.FatherName.Name & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.MotherName.Title <> "" Then
                cmdText &= "'" & Me.MotherName.Title & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.MotherName.Name <> "" Then
                cmdText &= "'" & Me.MotherName.Name & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.SpouseName.Title <> "" Then
                cmdText &= "'" & Me.SpouseName.Title & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.SpouseName.Name <> "" Then
                cmdText &= "'" & Me.SpouseName.Name & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.DateOfBirth <> New DateTime Then
                cmdText &= "'" & Me.DateOfBirth & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.BirthPlace <> "" Then
                cmdText &= "'" & Me.BirthPlace & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.BirthCountry <> "" Then
                cmdText &= "'" & getCountryCode(Me.BirthCountry) & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.NID <> "" Then
                cmdText &= "'" & Me.NID & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.TIN <> "" Then
                cmdText &= "'" & Me.TIN & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.Occupation > 0 Then
                cmdText &= "'" & Me.Occupation & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.primaryAddress.StreetAddress <> "" Then
                cmdText &= "'" & Me.primaryAddress.StreetAddress & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.primaryAddress.PostOffice <> "" Then
                cmdText &= "'" & Me.primaryAddress.PostOffice & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.primaryAddress.PoliceStation <> "" Then
                cmdText &= "'" & Me.primaryAddress.PoliceStation & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.primaryAddress.District <> "" Then
                cmdText &= "'" & Me.primaryAddress.District & "', "
            Else : cmdText &= "Null , "
            End If

            If Me.primaryAddress.PostCode <> "" Then
                cmdText &= "'" & Me.primaryAddress.PostCode & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.primaryAddress.CountryCode <> "" Then
                cmdText &= "'" & Me.primaryAddress.CountryCode & "', "
            Else : cmdText &= "Null , "
            End If

            If Me.secondaryAddress.StreetAddress <> "" Then
                cmdText &= "'" & Me.secondaryAddress.StreetAddress & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.secondaryAddress.PostOffice <> "" Then
                cmdText &= "'" & Me.secondaryAddress.PostOffice & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.secondaryAddress.PoliceStation <> "" Then
                cmdText &= "'" & Me.secondaryAddress.PoliceStation & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.secondaryAddress.District <> "" Then
                cmdText &= "'" & Me.secondaryAddress.District & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.secondaryAddress.PostCode <> "" Then
                cmdText &= "'" & Me.secondaryAddress.PostCode & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.secondaryAddress.CountryCode <> "" Then
                cmdText &= "'" & Me.secondaryAddress.CountryCode & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.AlternativePhone <> "" Then
                cmdText &= "'" & Me.AlternativePhone & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.Phone <> "" Then
                cmdText &= "'" & Me.Phone & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.Email <> "" Then
                cmdText &= "'" & Me.Email & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.SectorType <> 0 Then
                cmdText &= "'" & getSectorTypeCode(Me.SectorType) & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.SectorCode <> 0 Then
                cmdText &= "'" & getSectorCode(Me.SectorCode) & "', "
            Else : cmdText &= "Null, "
            End If

            If Me.Fax <> "" Then
                cmdText &= "'" & Me.Fax & "'"
            Else : cmdText &= "Null"
            End If

            cmdText = "Insert into tbl_Person (PersonID, Title, Name, Gender, FatherTitle, " _
            & "FatherName, MotherTitle, MotherName, SpouseTitle, SpouseName, DOB, POBDistrictCode, " _
            & "BirthCountryCode, NID, TIN, Occupation, PrmAddStreet, PrmAddPostOffice, PrmAddPoliceStation, " _
            & "PrmAddDistrictCode, PrmAddPostalCode, PrmAddCountryCode, PntAddStreet, " _
            & "PntAddPostOffice, PntAddPoliceStation, PntAddDistrictCode, PntAddPostalCode, " _
            & "PntAddCountryCode, CellNo, PhoneNo, EmailAddress, SectorType, SectorCode, Fax)" _
            & " Values (" & cmdText & ")"

            Try
                db.Connect()
                cmd.Connection = db.MyConnection
                cmd.CommandText = cmdText
                If cmd.ExecuteNonQuery() > 0 Then
                    sucRpt = True
                End If
            Catch ex As Exception
                sucRpt = False
                MsgBox(ex.Message)
            Finally
                db.Close()
            End Try
        End If
        If sucRpt Then
            If Me.ListOfDocument.Count > 0 Then
                sucRpt = False
                For i As Integer = 0 To ListOfDocument.Count - 1
                    Dim document As Document = ListOfDocument.Item(i)
                    sucRpt = document.Insert()
                Next
            End If
        End If
        Return sucRpt
    End Function

    Public Overrides Function Update() As Boolean
        Dim cmdText As String = ""
        Dim sucRpt As Boolean = False

        cmdText = "Update tbl_Person Set "

        If Me.Name.Title <> "" Then
            cmdText &= "Title = '" & Me.Name.Title & "', "
        Else : cmdText &= "Title = Null, "
        End If

        If Me.Name.Name <> "" Then
            cmdText &= "Name = '" & Me.Name.Name & "', "
        Else : cmdText &= "Name = Null, "
        End If

        If Me.Gender <> "" Then
            cmdText &= "Gender = '" & Me.Gender & "', "
        Else : cmdText &= "Gender = Null, "
        End If

        If Me.FatherName.Title <> "" Then
            cmdText &= "FatherTitle = '" & Me.FatherName.Title & "', "
        Else : cmdText &= "FatherTitle = Null, "
        End If

        If Me.FatherName.Name <> "" Then
            cmdText &= "FatherName = '" & Me.FatherName.Name & "', "
        Else : cmdText &= "FatherName = Null, "
        End If

        If Me.MotherName.Title <> "" Then
            cmdText &= "MotherTitle = '" & Me.MotherName.Title & "', "
        Else : cmdText &= "MotherTitle = Null, "
        End If

        If Me.MotherName.Name <> "" Then
            cmdText &= "MotherName = '" & Me.MotherName.Name & "', "
        Else : cmdText &= "MotherName = Null, "
        End If

        If Me.SpouseName.Title <> "" Then
            cmdText &= "SpouseTitle = '" & Me.SpouseName.Title & "', "
        Else : cmdText &= "SpouseTitle = Null, "
        End If

        If Me.SpouseName.Name <> "" Then
            cmdText &= "SpouseName = '" & Me.SpouseName.Name & "', "
        Else : cmdText &= "SpouseName = Null, "
        End If

        If Not Me.DateOfBirth = New DateTime Then
            cmdText &= "DOB = '" & Me.DateOfBirth & "', "
        Else : cmdText &= "DOB = Null, "
        End If

        If Me.BirthPlace <> "" Then
            cmdText &= "POBDistrictCode = '" & Me.BirthPlace & "', "
        Else : cmdText &= "POBDistrictCode = Null, "
        End If

        If Me.BirthCountry <> "" Then
            cmdText &= "BirthCountryCode = '" & getCountryCode(Me.BirthCountry) & "', "
        Else : cmdText &= "BirthCountryCode = Null, "
        End If

        If Me.NID <> "" Then
            cmdText &= "NID = '" & Me.NID & "', "
        Else : cmdText &= "NID = Null, "
        End If

        If Me.TIN <> "" Then
            cmdText &= "TIN = '" & Me.TIN & "', "
        Else : cmdText &= "TIN = Null, "
        End If

        If Me.Occupation > 0 Then
            cmdText &= "Occupation = '" & Me.Occupation & "', "
        Else : cmdText &= "Occupation = -1, "
        End If

        If Me.primaryAddress.StreetAddress <> "" Then
            cmdText &= "PrmAddStreet = '" & Me.primaryAddress.StreetAddress & "', "
        Else : cmdText &= "PrmAddStreet = Null, "
        End If

        If Me.primaryAddress.PostOffice <> "" Then
            cmdText &= "PrmAddPostOffice = '" & Me.primaryAddress.PostOffice & "', "
        Else : cmdText &= "PrmAddPostOffice = Null, "
        End If

        If Me.primaryAddress.PoliceStation <> "" Then
            cmdText &= "PrmAddPoliceStation = '" & Me.primaryAddress.PoliceStation & "', "
        Else : cmdText &= "PrmAddPoliceStation = Null, "
        End If

        If Me.primaryAddress.District <> "" Then
            cmdText &= "PrmAddDistrictCode = '" & Me.primaryAddress.District & "', "
        Else : cmdText &= "PrmAddDistrictCode = Null , "
        End If

        If Me.primaryAddress.PostCode <> "" Then
            cmdText &= "PrmAddPostalCode = '" & Me.primaryAddress.PostCode & "', "
        Else : cmdText &= "PrmAddPostalCode = Null, "
        End If

        If Me.primaryAddress.CountryCode <> "" Then
            cmdText &= "PrmAddCountryCode = '" & Me.primaryAddress.CountryCode & "', "
        Else : cmdText &= "PrmAddCountryCode = Null , "
        End If

        If Me.secondaryAddress.StreetAddress <> "" Then
            cmdText &= "PntAddStreet = '" & Me.secondaryAddress.StreetAddress & "', "
        Else : cmdText &= "PntAddStreet = Null, "
        End If

        If Me.secondaryAddress.PostOffice <> "" Then
            cmdText &= "PntAddPostOffice = '" & Me.secondaryAddress.PostOffice & "', "
        Else : cmdText &= "PntAddPostOffice = Null, "
        End If

        If Me.secondaryAddress.PoliceStation <> "" Then
            cmdText &= "PntAddPoliceStation = '" & Me.secondaryAddress.PoliceStation & "', "
        Else : cmdText &= "PntAddPoliceStation = Null, "
        End If

        If Me.secondaryAddress.District <> "" Then
            cmdText &= "PntAddDistrictCode = '" & Me.secondaryAddress.District & "', "
        Else : cmdText &= "PntAddDistrictCode = Null, "
        End If

        If Me.secondaryAddress.PostCode <> "" Then
            cmdText &= "PntAddPostalCode = '" & Me.secondaryAddress.PostCode & "', "
        Else : cmdText &= "PntAddPostalCode = Null, "
        End If

        If Me.secondaryAddress.CountryCode <> "" Then
            cmdText &= "PntAddCountryCode = '" & Me.secondaryAddress.CountryCode & "', "
        Else : cmdText &= "PntAddCountryCode = Null, "
        End If

        If Me.AlternativePhone <> "" Then
            cmdText &= "CellNo = '" & Me.AlternativePhone & "', "
        Else : cmdText &= "CellNo = Null, "
        End If

        If Me.Phone <> "" Then
            cmdText &= "PhoneNo = '" & Me.Phone & "', "
        Else : cmdText &= "PhoneNo = Null, "
        End If

        If Me.Email <> "" Then
            cmdText &= "EmailAddress = '" & Me.Email & "', "
        Else : cmdText &= "EmailAddress = Null, "
        End If

        If Me.SectorType <> 0 Then
            cmdText &= "SectorType = '" & getSectorTypeCode(Me.SectorType) & "', "
        Else : cmdText &= "SectorType = null, "
        End If

        If Me.SectorCode <> 0 Then
            cmdText &= "SectorCode = '" & getSectorCode(Me.SectorCode) & "', "
        Else : cmdText &= "SectorCode = null, "
        End If

        If Me.Fax <> "" Then
            cmdText &= "Fax = '" & Me.Fax & "' "
        Else : cmdText &= "Fax = Null "
        End If

        cmdText &= "Where PersonID = '" & Me.ID & "'"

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

        For i As Integer = 0 To ListOfDocument.Count - 1
            Dim document As Document = ListOfDocument.Item(i)
            If document.Exist Then
                document.Update()
            Else
                document.Insert()
            End If
        Next

        Return sucRpt
    End Function
    Public Overloads Function Build() As Boolean
        DataReadWrite.Assemble(Me)
    End Function
    Public Overrides Function Build(ByVal id As String) As Boolean

    End Function
    'Public Overrides Function Build(ByVal id As String) As Boolean
    '    Dim sucRpt As Boolean = True
    '    Dim dtTable As New DataTable

    '    Try
    '        db.Connect()
    '        cmd.Connection = db.MyConnection
    '        cmd.CommandText = "Select * From tbl_Person Where PersonID = '" & id & "'"
    '        dtTable.Load(cmd.ExecuteReader)
    '    Catch ex As Exception
    '        sucRpt = False
    '        dtTable = Nothing
    '        MsgBox(ex.Message)
    '    Finally
    '        db.Close()
    '    End Try

    '    If dtTable.Rows.Count > 0 Then
    '        Me.personId = dtTable.Rows(0).Item("PersonID").ToString
    '        Me.pvtName.Title = dtTable.Rows(0).Item("Title").ToString
    '        Me.pvtName.Name = dtTable.Rows(0).Item("Name").ToString
    '        Me.pvtGender = dtTable.Rows(0).Item("Gender").ToString
    '        Me.pvtFatherName.Title = dtTable.Rows(0).Item("FatherTitle").ToString
    '        Me.pvtFatherName.Name = dtTable.Rows(0).Item("FatherName").ToString
    '        Me.pvtMotherName.Title = dtTable.Rows(0).Item("MotherTitle").ToString
    '        Me.pvtMotherName.Name = dtTable.Rows(0).Item("MotherName").ToString
    '        Me.pvtSpouseName.Title = dtTable.Rows(0).Item("SpouseTitle").ToString
    '        Me.pvtSpouseName.Name = dtTable.Rows(0).Item("SpouseName").ToString

    '        If Not IsDBNull(dtTable.Rows(0).Item("DOB")) Then
    '            Me.DateOfBirth = dtTable.Rows(0).Item("DOB").ToString
    '        Else
    '            Me.DateOfBirth = New DateTime
    '        End If

    '        Me.pvtBirthPlace = dtTable.Rows(0).Item("POBDistrictCode").ToString
    '        Me.pvtBirthCountryCode = dtTable.Rows(0).Item("BirthCountryCode").ToString
    '        Me.pvtNID = dtTable.Rows(0).Item("NID").ToString
    '        Me.pvtTIN = dtTable.Rows(0).Item("TIN").ToString

    '        If dtTable.Rows(0).Item("Occupation").ToString <> "" Then
    '            Me.pvtOccupation = dtTable.Rows(0).Item("Occupation").ToString
    '        Else
    '            Me.pvtOccupation = -1
    '        End If

    '        Dim stAdd As String = dtTable.Rows(0).Item("PrmAddStreet").ToString
    '        Dim district As String = dtTable.Rows(0).Item("PrmAddDistrictCode").ToString
    '        Dim policeStation As String = dtTable.Rows(0).Item("PrmAddPoliceStation").ToString
    '        Dim postOffice As String = dtTable.Rows(0).Item("PrmAddPostOffice").ToString
    '        Dim postCode As String = dtTable.Rows(0).Item("PrmAddPostalCode").ToString
    '        Dim countryCode As String = dtTable.Rows(0).Item("PrmAddCountryCode").ToString


    '        Me.Address = New Address(stAdd, district, policeStation, postOffice, postCode, countryCode)

    '        stAdd = dtTable.Rows(0).Item("PntAddStreet").ToString
    '        district = dtTable.Rows(0).Item("PntAddDistrictCode").ToString
    '        policeStation = dtTable.Rows(0).Item("PntAddPoliceStation").ToString
    '        postOffice = dtTable.Rows(0).Item("PntAddPostOffice").ToString
    '        postCode = dtTable.Rows(0).Item("PntAddPostalCode").ToString
    '        countryCode = dtTable.Rows(0).Item("PntAddCountryCode").ToString

    '        Me.AdditionalAddress = New Address(stAdd, district, policeStation, postOffice, postCode, countryCode)

    '        Me.pvtPhone = dtTable.Rows(0).Item("PhoneNo").ToString
    '        Me.pvtCellNo = dtTable.Rows(0).Item("CellNo").ToString
    '        Me.pvtEmail = dtTable.Rows(0).Item("EmailAddress").ToString
    '        If Not IsDBNull(dtTable.Rows(0).Item("SectorType")) Then
    '            Me.pvtSecType = CInt(dtTable.Rows(0).Item("SectorType").ToString)
    '        Else
    '            Me.pvtSecType = New Integer
    '        End If
    '        If Not IsDBNull(dtTable.Rows(0).Item("SectorCode")) Then
    '            Me.pvtSecCode = dtTable.Rows(0).Item("SectorCode").ToString
    '        Else
    '            Me.pvtSecCode = New Integer
    '        End If

    '        Me.pvtFax = dtTable.Rows(0).Item("Fax").ToString

    '        BuildDocumentList(Me.ID)
    '    Else
    '        ResetMember()
    '    End If

    '    Return sucRpt

    'End Function

    Public Overrides Function Search(Optional ByVal SearchKey As String = "", _
                           Optional ByVal SearchOption As String = "") As DataTable
        Dim dtTable As New DataTable
        Dim cmdText As String = ""

        If SearchKey = "" Then
            If SearchOption = "LoanRefNo" Then
                cmdText = "Select PersonID, Ltrim(isnull(Title,'')+' '+ Name) as Name, " _
                                & "Ltrim(isnull(FatherTitle,'')+' '+isnull(FatherName,'')) as FName, " _
                                & "ltrim(isnull(MotherTitle,'')+' '+isnull(MotherName,'')) as MName, " _
                                & "NID, TIN from tbl_Person " _
                                & "Where PersonID in (Select ClientID from tbl_Loan)"
            ElseIf SearchOption = "DepositRefNo" Then
                MsgBox("Table not design")
                dtTable = Nothing
            Else
                cmdText = "Select PersonID, Ltrim(isnull(Title,'')+' '+ Name) as Name, " _
                                & "Ltrim(isnull(FatherTitle,'')+' '+isnull(FatherName,'')) as FName, " _
                                & "ltrim(isnull(MotherTitle,'')+' '+isnull(MotherName,'')) as MName, " _
                                & "NID, TIN from tbl_Person"
            End If
        Else
            If SearchOption = "PersonID" Then
                cmdText = "Select PersonID, Ltrim(isnull(Title,'')+' '+ Name) as Name, " _
                                    & "Ltrim(isnull(FatherTitle,'')+' '+isnull(FatherName,'')) as FName, " _
                                    & "ltrim(isnull(MotherTitle,'')+' '+isnull(MotherName,'')) as MName, " _
                                    & "NID, TIN from tbl_Person " _
                                    & "where PersonID like '%" & SearchKey & "%' order by Name"
            ElseIf SearchOption = "PersonName" Then
                cmdText = "Select PersonID, Ltrim(isnull(Title,'')+' '+ Name) as Name, " _
                                    & "Ltrim(isnull(FatherTitle,'')+' '+isnull(FatherName,'')) as FName, " _
                                    & "ltrim(isnull(MotherTitle,'')+' '+isnull(MotherName,'')) as MName, " _
                                    & "NID, TIN from tbl_Person " _
                                    & "where name like '%" & SearchKey & "%' order by Name"
            ElseIf SearchOption = "LoanRefNo" Then
                If IsNumeric(SearchKey) Then
                    cmdText = "Select PersonID, Ltrim(isnull(Title,'')+' '+ Name) as Name, " _
                            & "Ltrim(isnull(FatherTitle,'')+' '+isnull(FatherName,'')) as FName, " _
                            & "ltrim(isnull(MotherTitle,'')+' '+isnull(MotherName,'')) as MName, " _
                            & "NID, TIN from tbl_Person " _
                            & "where PersonID =(Select ClientID from tbl_Loan " _
                            & "where LoanNo='" & SearchKey & "') or " _
                            & "PersonID in (Select AllyID from tbl_CoborrowerGuarantor " _
                            & "where LoanNo like '%" & SearchKey & "%')"
                Else
                    cmdText = "Select PersonID, Ltrim(isnull(Title,'')+' '+ Name) as Name, " _
                            & " Ltrim(isnull(FatherTitle,'')+' '+isnull(FatherName,'')) as FName, " _
                            & "ltrim(isnull(MotherTitle,'')+' '+isnull(MotherName,'')) as MName, " _
                            & "NID, TIN from tbl_Person " _
                            & "where PersonID in(Select ShareHolderID from tbl_Shareholder " _
                            & "where CompanyID in (Select ClientID from tbl_Loan " _
                            & "where LoanNo like '%" & SearchKey & "%'))"
                End If
            ElseIf SearchOption = "DepositRefNo" Then
                MsgBox("Table not design")
                dtTable = Nothing
            ElseIf SearchOption = "NationalID" Then
                cmdText = "Select PersonID, Ltrim(isnull(Title,'')+' '+ Name) as Name, " _
                                    & "Ltrim(isnull(FatherTitle,'')+' '+isnull(FatherName,'')) as FName, " _
                                    & "ltrim(isnull(MotherTitle,'')+' '+isnull(MotherName,'')) as MName, " _
                                    & "NID, TIN from tbl_Person " _
                                    & "where NID like '%" & SearchKey & "%' order by Name"
            ElseIf SearchOption = "TIN" Then
                cmdText = "Select PersonID, Ltrim(isnull(Title,'')+' '+ Name) as Name, " _
                                    & "Ltrim(isnull(FatherTitle,'')+' '+isnull(FatherName,'')) as FName, " _
                                    & "ltrim(isnull(MotherTitle,'')+' '+isnull(MotherName,'')) as MName, " _
                                    & "NID, TIN from tbl_Person " _
                                    & "where TIN like '%" & SearchKey & "%' order by Name"
            End If
        End If

        If cmdText <> "" Then
            Try
                db.Connect()
                cmd.CommandText = cmdText
                cmd.Connection = db.MyConnection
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

    'Private Function BuildDocumentList(ByVal PersonID As String) As Boolean
    '    Dim sucRpt As Boolean = True
    '    Dim dtTable As New DataTable

    '    Try
    '        db.Connect()
    '        cmd.CommandText = "Select SLNo, DocType, DocNumber, IssueOrg, IssueDate, IssuingCountryCode " _
    '                                & "From tbl_Document Where PersonID = '" & PersonID & "'"
    '        dtTable.Load(cmd.ExecuteReader)
    '    Catch ex As Exception
    '        sucRpt = False
    '        MsgBox(ex.Message)
    '    Finally
    '        db.Close()
    '    End Try

    '    If dtTable IsNot Nothing Then
    '        For i As Integer = 0 To dtTable.Rows.Count - 1
    '            Dim slno As Integer = dtTable.Rows(i).Item("SLNo")
    '            Dim dType As String = dtTable.Rows(i).Item("DocType")
    '            Dim dNo As String = dtTable.Rows(i).Item("DocNumber")
    '            Dim dDate As DateTime = dtTable.Rows(i).Item("IssueDate")
    '            Dim org As String = dtTable.Rows(i).Item("IssueOrg")
    '            Dim cntry As String = dtTable.Rows(i).Item("IssuingCountryCode")

    '            Dim document As Document = New Document(Me, slno, dType, dNo, dDate, org, cntry)
    '            Me.ListOfDocument.Add(document)
    '        Next

    '    End If
    '    Return sucRpt
    'End Function

    Public Sub AddDocument(ByVal serialNo As Integer, ByVal type As String, ByVal number As String, _
                                ByVal [date] As DateTime, ByVal organization As String, ByVal countryCode As String)
        If serialNo > 0 AndAlso type <> "" AndAlso [date] > New DateTime _
            AndAlso number <> "" AndAlso organization <> "" AndAlso countryCode <> "" Then
            Dim document As New Document(Me, serialNo, type, number, [date], organization, countryCode)
            ListOfDocument.Add(document)
        End If
    End Sub

    Public Sub DeleteDocument(ByVal serialNo As Integer)
        If serialNo > 0 Then
            Dim document As Document = ListOfDocument.Item(serialNo - 1)
            If document.Exist Then
                document.Delete()
            End If
            ListOfDocument.RemoveAt(serialNo - 1)
            For i As Integer = 0 To ListOfDocument.Count - 1
                ListOfDocument.Item(i).SerialNumber = i + 1
            Next
        End If
    End Sub

    Public Sub UpdateDocument(ByVal slNo As Integer, ByVal type As String, ByVal number As String, _
                              ByVal [date] As DateTime, ByVal org As String, ByVal cntCode As String)
        If slNo > 0 AndAlso type <> "" AndAlso number <> "" AndAlso [date] > New DateTime AndAlso org <> "" AndAlso cntCode <> "" Then
            Dim index As Integer = slNo - 1
            ListOfDocument.Item(index).Type = type
            ListOfDocument.Item(index).Number = number
            ListOfDocument.Item(index).Date = [date]
            ListOfDocument.Item(index).Organization = org
            ListOfDocument.Item(index).Country = cntCode
        End If
    End Sub

    Public Function DocumentListAsDataTable() As DataTable
        Dim dtTable As New DataTable

        Dim slnCol As DataColumn = New DataColumn("SL No")
        slnCol.DataType = System.Type.GetType("System.Int32")
        slnCol.ReadOnly = False
        slnCol.Unique = True
        slnCol.AutoIncrement = False
        dtTable.Columns.Add(slnCol)

        Dim typeCol As DataColumn = New DataColumn("Doc. Type")
        typeCol.DataType = System.Type.GetType("System.String")
        typeCol.ReadOnly = False
        typeCol.Unique = False
        typeCol.AutoIncrement = False
        dtTable.Columns.Add(typeCol)

        Dim numCol As DataColumn = New DataColumn("Doc. No.")
        numCol.DataType = System.Type.GetType("System.String")
        numCol.ReadOnly = False
        numCol.Unique = False
        numCol.AutoIncrement = False
        dtTable.Columns.Add(numCol)

        Dim dateCol As DataColumn = New DataColumn("Issue Date")
        dateCol.DataType = System.Type.GetType("System.DateTime")
        dateCol.ReadOnly = False
        dateCol.Unique = False
        dateCol.AutoIncrement = False
        dtTable.Columns.Add(dateCol)

        Dim orgCol As DataColumn = New DataColumn("Organization")
        orgCol.DataType = System.Type.GetType("System.String")
        orgCol.ReadOnly = False
        orgCol.Unique = False
        orgCol.AutoIncrement = False
        dtTable.Columns.Add(orgCol)

        Dim cntCol As DataColumn = New DataColumn("Country")
        cntCol.DataType = System.Type.GetType("System.String")
        cntCol.ReadOnly = False
        cntCol.Unique = False
        cntCol.AutoIncrement = False
        dtTable.Columns.Add(cntCol)

        For i As Integer = 0 To Me.ListOfDocument.Count - 1
            Dim newRow As DataRow = dtTable.NewRow()
            newRow.Item("SL No") = ListOfDocument.Item(i).SerialNumber
            newRow.Item("Doc. Type") = ListOfDocument.Item(i).Type
            newRow.Item("Doc. No.") = ListOfDocument.Item(i).Number
            newRow.Item("Issue Date") = ListOfDocument.Item(i).Date
            newRow.Item("Organization") = ListOfDocument.Item(i).Organization
            newRow.Item("Country") = Domain.getCountryName(ListOfDocument.Item(i).Country)
            dtTable.Rows.Add(newRow)
        Next

        Return dtTable
    End Function

    Public Overrides Function Exist() As Boolean
        Dim i As Integer = -1
        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Select Count(*) From tbl_Person Where PersonID = '" & Me.personId & "'"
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
    Public Overrides Property ID() As String
        Get
            Return Me.personId
        End Get
        Set(ByVal personId As String)
            Me.personId = personId
        End Set
    End Property

    'Public Overrides Property Name() As String
    '    Get
    '        Return Me.personName
    '    End Get
    '    Set(ByVal personName As String)
    '        Me.personName = personName
    '    End Set
    'End Property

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
    '        Return Me.personTitle
    '    End Get
    '    Set(ByVal personTitle As String)
    '        Me.personTitle = personTitle
    '    End Set
    'End Property

    Public Property Gender() As String
        Get
            Return Me.pvtGender
        End Get
        Set(ByVal value As String)
            Me.pvtGender = value
        End Set
    End Property

    'Public Property FatherTitle() As String
    '    Get
    '        Return pFTitle
    '    End Get
    '    Set(ByVal value As String)
    '        pFTitle = value
    '    End Set
    'End Property

    Public Property FatherName() As Name
        Get
            Return Me.pvtFatherName
        End Get
        Set(ByVal name As Name)
            Me.pvtFatherName = name
        End Set
    End Property

    'Public Property MotherTitle() As String
    '    Get
    '        Return pMTitle
    '    End Get
    '    Set(ByVal value As String)
    '        pMTitle = value
    '    End Set
    'End Property

    Public Property MotherName() As Name
        Get
            Return Me.pvtMotherName
        End Get
        Set(ByVal name As Name)
            Me.pvtMotherName = name
        End Set
    End Property

    'Public Property SpouseTitle() As String
    '    Get
    '        Return pSTitle
    '    End Get
    '    Set(ByVal value As String)
    '        pSTitle = value
    '    End Set
    'End Property

    Public Property SpouseName() As Name
        Get
            Return Me.pvtSpouseName
        End Get
        Set(ByVal name As Name)
            Me.pvtSpouseName = name
        End Set
    End Property

    Public Property Occupation() As Integer
        Get
            Return Me.pvtOccupation
        End Get
        Set(ByVal value As Integer)
            Me.pvtOccupation = value
        End Set
    End Property

    Public Property DateOfBirth() As DateTime
        Get
            Return Me.pvtDateOfBirth
        End Get
        Set(ByVal value As DateTime)
            Me.pvtDateOfBirth = value
        End Set
    End Property

    Public Property BirthPlace() As String
        Get
            Return Me.pvtBirthPlace
        End Get
        Set(ByVal birthPlace As String)
            Me.pvtBirthPlace = birthPlace
        End Set
    End Property

    Public Property BirthCountry() As String
        Get
            Return Me.pvtBirthCountryCode
        End Get
        Set(ByVal value As String)
            Me.pvtBirthCountryCode = value
        End Set
    End Property

    Public Property NID() As String
        Get
            Return Me.pvtNID
        End Get
        Set(ByVal value As String)
            Me.pvtNID = value
        End Set
    End Property

    Public Property SectorType() As Integer
        Get
            Return Me.pvtSecType
        End Get
        Set(ByVal value As Integer)
            Me.pvtSecType = value
        End Set
    End Property

    Public Property SectorCode() As Long
        Get
            Return Me.pvtSecCode
        End Get
        Set(ByVal value As Long)
            Me.pvtSecCode = value
        End Set
    End Property

    Public Property TIN() As String
        Get
            Return Me.pvtTIN
        End Get
        Set(ByVal value As String)
            Me.pvtTIN = value
        End Set
    End Property

    Public Overrides Property Phone() As String
        Get
            Return Me.pvtPhone
        End Get
        Set(ByVal value As String)
            Me.pvtPhone = value
        End Set
    End Property

    Public Overrides Property AlternativePhone() As String
        Get
            Return Me.pvtCellNo
        End Get
        Set(ByVal value As String)
            Me.pvtCellNo = value
        End Set
    End Property

    Public Overrides Property Email() As String
        Get
            Return Me.pvtEmail
        End Get
        Set(ByVal value As String)
            Me.pvtEmail = value
        End Set
    End Property

    Public Property Fax() As String
        Get
            Return Me.pvtFax
        End Get
        Set(ByVal value As String)
            Me.pvtFax = value
        End Set
    End Property

    Public Overrides Property Address() As Address
        Get
            Return Me.primaryAddress
        End Get
        Set(ByVal primaryAddress As Address)
            Me.primaryAddress = primaryAddress
        End Set
    End Property

    Public Overrides Property AdditionalAddress() As Address
        Get
            Return Me.secondaryAddress
        End Get
        Set(ByVal secondaryAdddress As Address)
            Me.secondaryAddress = secondaryAdddress
        End Set
    End Property

    Public Property Documents() As List(Of Document)
        Get
            Return Me.ListofDocument
        End Get
        Set(ByVal listOfDocument As List(Of Document))
            Me.ListOfDocument = listOfDocument
        End Set
    End Property

End Class
