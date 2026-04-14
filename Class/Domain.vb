Imports System.Data.Common

Public Class Domain
    Private Shared db = New PrjDataBase()
    'Private Shared cmd As DbCommand = db.MyCommand

    Public Shared Function getCountryCode(ByVal countryName As String) As String
        Dim countryCode As String = ""

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            countryCode = Domain.db.MyCommand("Select CountryCode From dmn_CountryCurrency Where Country = '" _
                                & countryName & "'").ExecuteScalar.ToString()
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return countryCode
    End Function

    Public Shared Function getCountryName(ByVal countryCode As String) As String
        Dim countryName As String = ""
        If countryCode <> "" Then
            Try
                If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
                countryName = Domain.db.MyCommand("Select Country From dmn_CountryCurrency Where CountryCode = '" _
                                    & countryCode & "'").ExecuteScalar.ToString
            Catch ex As Exception
                MsgBox(ex.Message)
                'Finally
                '    db.Close()
            End Try
        End If
        Return countryName
    End Function

    Public Shared Function getCountryList() As DataTable
        Dim dtTable As New DataTable

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            dtTable.Load(Domain.db.MyCommand("Select Distinct Country from dmn_CountryCurrency Order By Country").ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return dtTable
    End Function

    Public Shared Function getDistrictList(Optional ByVal countryName As String = "") As DataTable
        Dim dtTable As New DataTable
        Dim cmdText As String = ""

        If countryName <> "" Then
            cmdText = "Select Distinct DistrictName From dmn_District Where CountryCode = '" & getCountryCode(countryName) & "' Order By DistrictName"
        Else
            cmdText = "Select Distinct DistrictName From dmn_District Order By DistrictName"
        End If

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            dtTable.Load(Domain.db.MyCommand(cmdText).ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            'MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return dtTable
    End Function

    Public Shared Function getPoliceStationList(Optional ByVal countryName As String = "", _
                                                Optional ByVal districtName As String = "") As DataTable
        Dim dtTable As New DataTable
        Dim cmdText As String = ""

        If countryName <> "" Then
            If districtName <> "" Then
                cmdText = "Select Distinct Thana From dmn_District Where DistrictName ='" & districtName _
                            & "' and CountryCode = '" & getCountryCode(countryName) & "' Order By Thana"
            Else
                cmdText = "Select Distinct Thana From dmn_District Where CountryCode = '" & getCountryCode(countryName) & "' Order By Thana"
            End If
        Else
            If districtName <> "" Then
                cmdText = "Select Distinct Thana From dmn_District Where DistrictName ='" & districtName & "' Order By Thana"
            Else
                cmdText = "Select Distinct Thana From dmn_District Order By Thana"
            End If
        End If

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            dtTable.Load(Domain.db.MyCommand(cmdText).ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            'MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return dtTable
    End Function

    Public Shared Function getPostOfficeList(Optional ByVal countryName As String = "", _
                                        Optional ByVal districtName As String = "", _
                                        Optional ByVal thanaName As String = "") As DataTable
        Dim dtTable As New DataTable
        Dim cmdText As String = ""

        If countryName <> "" Then
            If districtName <> "" Then
                If thanaName <> "" Then
                    cmdText = "Select PostOffice From dmn_District Where CountryCode ='" & getCountryCode(countryName) _
                                & "' and DistrictName = '" & districtName & "' and Thana = '" & thanaName & "' Order By PostOffice"
                Else
                    cmdText = "Select PostOffice From dmn_District Where CountryCode ='" & getCountryCode(countryName) _
                                & "' and DistrictName = '" & districtName & "' Order By PostOffice"
                End If
            Else
                If thanaName <> "" Then
                    cmdText = "Select PostOffice From dmn_District Where CountryCode ='" & getCountryCode(countryName) _
                                & "' and Thana = '" & thanaName & "' Order By PostOffice"
                Else
                    cmdText = "Select PostOffice From dmn_District Where CountryCode ='" & getCountryCode(countryName) _
                                & "' Order By PostOffice"
                End If
            End If
        Else
            If districtName <> "" Then
                If thanaName <> "" Then
                    cmdText = "Select PostOffice From dmn_District Where DistrictName = '" & districtName & "' and Thana = '" _
                    & thanaName & "' Order By PostOffice"
                Else
                    cmdText = "Select PostOffice From dmn_District Where DistrictName = '" & districtName & "' Order By PostOffice"
                End If
            Else
                If thanaName <> "" Then
                    cmdText = "Select PostOffice From dmn_District Where Thana = '" & thanaName & "' Order By PostOffice"

                Else
                    cmdText = "Select PostOffice From dmn_District"
                End If
            End If
        End If

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            dtTable.Load(Domain.db.MyCommand(cmdText).ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            'MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return dtTable
    End Function
    Public Shared Function getPostCode(ByVal PostOffice As String, Optional ByVal CountryName As String = "" _
                                       , Optional ByVal District As String = "" _
                                       , Optional ByVal Thana As String = "") As String
        Dim PostCode As String = ""
        Dim cmdText As String = ""

        If CountryName <> "" Then
            cmdText = "CountryCode = '" & getCountryCode(CountryName) & "'"
        Else

        End If

        If District <> "" Then
            If cmdText <> "" Then
                cmdText &= " and "
            End If
            cmdText &= "DistrictName = '" & District & "'"
        End If

        If Thana <> "" Then
            If cmdText <> "" Then
                cmdText &= " and "
            End If
            cmdText &= "Thana = '" & Thana & "'"
        End If

        If PostOffice <> "" Then
            If cmdText <> "" Then
                cmdText &= " and "
            End If
            cmdText &= "PostOffice = '" & PostOffice & "'"
        End If

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            PostCode = Domain.db.MyCommand("Select PostCode From dmn_District Where " & cmdText).ExecuteScalar.ToString
        Catch ex As Exception
            'Finally
            '    db.Close()
        End Try

        Return PostCode
    End Function

    Public Shared Function getDisCountryName(ByVal District As String) As String
        Dim CountryName As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select Distinct dmn_CountryCurrency.Country From dmn_CountryCurrency " _
                                    & "Inner Join dmn_District on dmn_CountryCurrency.CountryCode = dmn_District.CountryCode " _
                                    & "Where dmn_District.DistrictName = '" & District & "'"
            CountryName = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Return CountryName
    End Function

    Public Shared Function getSectorTypeCode(ByRef sectorDescription As String) As String
        Dim sectorTypeCode As String = ""
        Dim commandText As String = ""

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select SecTypeCode From dmn_SectorType Where STypeDescription ='" _
                                & sectorDescription & "'"
            sectorTypeCode = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return sectorTypeCode
    End Function

    Public Shared Function getSectorTypeDesc(ByVal sectorTypeCode As String) As String
        Dim sectorTypeDesc As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select STypeDescription From dmn_SectorType Where SecTypeCode='" _
                                & sectorTypeCode & "'"
            sectorTypeDesc = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            'MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return sectorTypeDesc
    End Function

    Public Shared Function getSectorTypeList() As DataTable
        Dim dtTable As New DataTable

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            dtTable.Load(Domain.db.MyCommand("Select STypeDescription as Sector From dmn_SectorType").ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return dtTable
    End Function

    Public Shared Function getSectorList() As DataTable
        Dim dtTable As New DataTable
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select SectorDescription as SectorName From dmn_Sector Order By SectorDescription"
            dtTable.Load(Domain.db.MyCommand(commandText).ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            'MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return dtTable
    End Function

    Public Shared Function getSectorDescription(ByVal SectorCode As String) As String
        Dim sectorDescription As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select IsNull(SectorDescription,'Lenin') SecDesc From dmn_Sector Where SectorCode = '" & SectorCode & "'"
            sectorDescription = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
        End Try

        Return sectorDescription
    End Function

    Public Shared Function getSectorCode(ByVal sectorDescription As String) As String
        Dim sectorCode As String = ""
        Dim commandText As String = ""

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select SectorCode From dmn_Sector Where SectorDescription = '" & sectorDescription & "'"
            sectorCode = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

        Return sectorCode
    End Function
    Public Shared Function getLegalFormList() As DataTable
        Dim dtTable As New DataTable
        Dim commandText As String = ""

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select Description as LegalForm From dmn_LegalForm Order By Description"
            dtTable.Load(Domain.db.MyCommand(commandText).ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            'MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return dtTable
    End Function
    Public Shared Function getLegalForm(ByVal legalFormCode As String) As String
        Dim legalForm As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select Description From dmn_LegalForm Where Code = '" & legalFormCode & "'"
            legalForm = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            'MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return legalForm
    End Function
    Public Shared Function getLegalFormCode(ByVal legalForm As String) As String
        Dim legalFormCode As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select Code From dmn_LegalForm Where Description = '" & legalForm & "'"
            legalFormCode = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            'MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return legalFormCode
    End Function
    Public Shared Function getEconomicSectorList() As DataTable
        Dim dtTable As New DataTable
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select ESectorName From dmn_EconomicSector Order By ESectorName"
            dtTable.Load(Domain.db.MyCommand(commandText).ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            'MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return dtTable
    End Function
    Public Shared Function getEconomicSectorCode(ByVal economicSectorName As String) As String
        Dim economicSectorCode As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select ESectorCode From dmn_EconomicSector Where ESectorName = '" & economicSectorName & "'"
            economicSectorCode = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return economicSectorCode
    End Function
    Public Shared Function getEconomicSectorName(ByVal economicSectorCode As String) As String
        Dim economicSectorName As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select ESectorName From dmn_EconomicSector Where ESectorCode = '" & economicSectorCode & "'"
            economicSectorName = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            'MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return economicSectorName
    End Function

    Public Shared Function getOccupationList() As DataTable
        Dim dtTable As New DataTable
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select OccupationName From dmn_Occupation Order By OccupationName"
            dtTable.Load(Domain.db.MyCommand(commandText).ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            'MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return dtTable
    End Function
    Public Shared Function getOccupationName(ByVal occupationCode As String) As String
        Dim occupationName As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select IsNull(OccupationName,'') as OccupationName From dmn_Occupation Where OccupationID = '" & occupationCode & "'"
            occupationName = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            'MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return occupationName
    End Function
    Public Shared Function getOccupationCode(ByVal occupationName As String) As Integer
        Dim occupationCode As Integer = 0
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select IsNull(OccupationID,'') as OccupationID From dmn_Occupation Where OccupationName = '" & occupationName & "'"
            occupationCode = Domain.db.MyCommand(commandText).ExecuteScalar
        Catch ex As Exception
            'MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return occupationCode
    End Function

    Public Shared Function getSecurityTypeList() As DataTable
        Dim dtTable As New DataTable
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select Name From dmn_Security"
            dtTable.Load(Domain.db.MyCommand(commandText).ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            'MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return dtTable
    End Function
    Public Shared Function getSecurityTypeName(ByVal securityTypeCode As String) As String
        Dim securityTypeName As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select Name From dmn_Security Where Code = '" & securityTypeCode & "'"
            securityTypeName = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            'MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return securityTypeName
    End Function

    Public Shared Function getSecurityTypeCode(ByVal securityTypeName As String) As String
        Dim securityTypeCode As Integer = -1
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select Code From dmn_Security Where Name = '" & securityTypeName & "'"
            securityTypeCode = Domain.db.MyCommand(commandText).ExecuteScalar
        Catch ex As Exception
            'MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return securityTypeCode
    End Function
    Public Shared Function getSecurityFactor(Optional ByVal securityTypeCode As String = "", Optional ByVal securityTypeName As String = "") As Decimal
        Dim securityFactor As Decimal = 0.0
        Dim cmdText As String = ""

        If securityTypeCode <> "" Then
            cmdText = "Select ValuePercent From dmn_Security Where SecurityType = '" & securityTypeCode & "'"
        ElseIf securityTypeName <> "" Then
            cmdText = "Select ValuePercent From dmn_Security Where SecurityDesc = '" & securityTypeName & "'"
        End If

        If cmdText <> "" Then
            Try
                If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
                securityFactor = Decimal.Parse(Domain.db.MyCommand(cmdText).ExecuteScalar.ToString)
            Catch ex As Exception
                'MsgBox(ex.Message)
                'Finally
                '    db.Close()
            End Try
        End If

        Return securityFactor
    End Function
    Public Shared Function getSHRoleList() As DataTable
        Dim dtTable As New DataTable
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select Description From dmn_Role"
            dtTable.Load(Domain.db.MyCommand(commandText).ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            'MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return dtTable
    End Function
    Public Shared Function getShareholderRole(ByVal SHRoleCode As String) As String
        Dim SHRole As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select Description From dmn_Role Where Code = '" & SHRoleCode & "'"
            SHRole = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            'MsgBox ex.Message 
            'Finally
            '    db.Close()
        End Try

        Return SHRole
    End Function
    Public Shared Function getShareholderRoleCode(ByVal SHRole As String) As String
        Dim SHRoleCode As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select Code From dmn_Role Where Description = '" & SHRole & "'"
            SHRoleCode = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            'MsgBox ex.Message 
            'Finally
            '    db.Close()
        End Try

        Return SHRoleCode
    End Function

    Public Shared Function getSourceTypeList() As DataTable
        Dim dtTable As New DataTable
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select Distinct SourceType From tbl_BusinessSource Order By SourceType"
            dtTable.Load(Domain.db.MyCommand(commandText).ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return dtTable
    End Function

    Public Shared Function getSourceTypeName(ByVal SourceID As String) As String
        Dim SourceTypeName As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select SourceType From tbl_BusinessSource Where SourceID = '" & SourceID & "'"
            SourceTypeName = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return SourceTypeName
    End Function

    Public Shared Function getSourceList(Optional ByVal SourceType As String = "") As DataTable
        Dim dtTable As New DataTable
        Dim cmdText As String = ""
        If SourceType <> "" Then
            cmdText = "Select SourceName From tbl_BusinessSource Where SourceType = '" & SourceType & "' Order By SourceName"
        Else
            cmdText = "Select SourceName From tbl_BusinessSource Order By SourceName"
        End If
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            dtTable.Load(Domain.db.MyCommand(cmdText).ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return dtTable
    End Function

    Public Shared Function getSourceID(ByVal SourceName As String, ByVal SourceType As String) As String
        Dim SourceID As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()

            If SourceName <> "" Then
                commandText = "Select SourceID From tbl_BusinessSource Where SourceName = '" & SourceName & "' And SourceType = '" & SourceType & "'"
            Else
                commandText = "Select SourceID From tbl_BusinessSource Where SourceType = '" & SourceType & "'"
            End If
            SourceID = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return SourceID
    End Function

    Public Shared Function getSourceName(ByVal SourceID As String) As String
        Dim SourceName As String = ""
        Dim commandText As String = ""

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select SourceName From tbl_BusinessSource Where SourceID = '" & SourceID & "'"
            SourceName = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return SourceName

    End Function

    Public Shared Function getCounselorList() As DataTable
        Dim dtTable As New DataTable
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select CnsrName  From tbl_Counselor where InService = 'True' Order By CnsrName"
            dtTable.Load(Domain.db.MyCommand(commandText).ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return dtTable
    End Function

    Public Shared Function getCounselorID(ByVal CounselorName As String) As String
        Dim CounselorID As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select CounselorID From tbl_Counselor Where CnsrName ='" & CounselorName _
                                & "'"
            CounselorID = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return CounselorID
    End Function

    Public Shared Function getCounselorName(ByVal CounselorID As String) As String
        Dim CounselorName As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select CnsrName From tbl_Counselor Where CounselorID ='" & CounselorID & "'"
            CounselorName = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return CounselorName
    End Function

    Public Shared Function getBranchList() As DataTable
        Dim dtTable As New DataTable
        Dim commandText As String = ""

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select BranchName From tbl_Branch Order By BranchName"
            dtTable.Load(Domain.db.MyCommand(commandText).ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return dtTable
    End Function

    Public Shared Function getBranchID(ByVal BranchName As String) As String
        Dim BranchID As String = ""
        Dim commandText As String = ""

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select BranchCode From tbl_Branch Where BranchName = '" & BranchName & "'"
            BranchID = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return BranchID
    End Function

    Public Shared Function getBranchName(ByVal BranchID As String) As String
        Dim BranchName As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select BranchName From tbl_Branch Where BranchCode = '" & BranchID & "'"
            BranchName = Domain.db.MyCommand(commandText).ExecuteScalar
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return BranchName
    End Function

    Public Shared Function getEconSectorList() As DataTable
        Dim dtTable As New DataTable
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select ESectorName From dmn_EconomicSector"
            dtTable.Load(Domain.db.MyCommand(commandText).ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return dtTable
    End Function

    Public Shared Function getEconSectorID(ByVal EconSecName As String) As String
        Dim EconSecID As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select ESectorCode From dmn_EconomicSector Where ESectorName = '" & EconSecName & "'"
            EconSecID = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return EconSecID
    End Function

    Public Shared Function getEconSectorName(ByVal EconSecID As String) As String
        Dim EconSecName As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select ESectorName From dmn_EconomicSector Where ESectorCode = '" & EconSecID & "'"
            EconSecName = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

        Return EconSecName
    End Function

    Public Shared Function getPurposeList() As DataTable
        Dim dtTable As New DataTable
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select Purpose From dmn_LoanPurpose Order By Purpose"
            dtTable.Load(Domain.db.MyCommand(commandText).ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return dtTable
    End Function

    Public Shared Function getPurposeID(ByVal PurposeName As String) As String
        Dim PurposeID As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select Code From dmn_LoanPurpose Where Purpose = '" & PurposeName & "'"
            PurposeID = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return PurposeID
    End Function

    Public Shared Function getPurposeName(ByVal PurposeID As String) As String
        Dim PurposeName As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select Purpose From dmn_LoanPurpose Where Code = '" & PurposeID & "'"
            PurposeName = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return PurposeName
    End Function
    Public Shared Function getProductListLoan() As DataTable
        Dim dtTable As New DataTable
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "SELECT DISTINCT GroupName FROM tbl_Product " _
                              & "WHERE (GroupChar IS NOT NULL) ORDER BY GroupName"
            dtTable.Load(Domain.db.MyCommand(commandText).ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return dtTable
    End Function
    Public Shared Function getProductCategory(ByVal groupName As String) As String
        Dim str As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select distinct A.Category From (SELECT LEFT(ID, " _
                                & "CHARINDEX('-', ID) - 1) AS Category FROM tbl_Product " _
                                & "WHERE (GroupChar IS NOT NULL) and GroupName = " _
                                & "'" & groupName & "' ) A"
            str = Domain.db.MyCommand(commandText).ExecuteScalar
        Catch ex As Exception
            str = ""
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return str
    End Function
    Public Overloads Shared Function getProductList() As DataTable
        Dim dtTable As New DataTable
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select Name From tbl_Product Where ID Not Like 'DS-%' " _
                                & "And ID Not Like 'FDR-%' Order By Name"
            dtTable.Load(Domain.db.MyCommand(commandText).ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return dtTable
    End Function
    Public Overloads Shared Function getProductList(ByVal groupName As String) As DataTable
        Dim dtTable As New DataTable
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select Name From tbl_Product Where GroupName = '" & groupName & "'"
            dtTable.Load(Domain.db.MyCommand(commandText).ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return dtTable
    End Function
    Public Shared Function getProductID(ByVal ProductName As String) As String
        Dim ProductID As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select ID From tbl_Product Where Name = '" & ProductName & "'"
            ProductID = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return ProductID
    End Function

    Public Shared Function getProductName(ByVal ProductID As String) As String
        Dim ProductName As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select Name From tbl_Product Where ID = '" & ProductID & "'"
            ProductName = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return ProductName
    End Function

    Public Shared Function getProductGroupID(ByVal productId As String) As String
        Dim productGroupId As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select GroupID From tbl_Product Where ID = '" & productId & "'"
            productGroupId = Domain.db.MyCommand(commandText).ExecuteScalar
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try
        Return productGroupId
    End Function

    Public Shared Function getProductGroupName(ByVal ProductID As String) As String
        Dim ProductGroupName As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select GroupName From tbl_Product Where ID = '" & ProductID & "'"
            ProductGroupName = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return ProductGroupName
    End Function

    Public Shared Function getProductGroupNameList() As DataTable
        Dim dtTable As New DataTable
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select Distinct GroupName From tbl_Product Where GroupName is not Null and GroupName <> 'Deposit Scheme'"
            dtTable.Load(Domain.db.MyCommand(commandText).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return dtTable
    End Function
    Public Shared Function getProductGroupCharValue(ByVal productId As String) As String
        Dim productGroupChar As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select IsNull(GroupChar,'') From tbl_Product Where ID = '" & productId & "'"
            productGroupChar = Domain.db.MyCommand(commandText).ExecuteScalar
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return productGroupChar
    End Function

    Public Shared Function getSecurityNameList() As DataTable
        Dim dtTable As New DataTable
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select Name From dmn_Security"
            dtTable.Load(Domain.db.MyCommand(commandText).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return dtTable
    End Function

    Public Shared Function getSecurityCode(ByVal Name As String)
        Dim SecurityCode As Integer = -1
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select Code from dmn_Security Where Name = '" & Name & "'"
            SecurityCode = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return SecurityCode
    End Function

    Public Shared Function getSucurityName(ByVal Code As Integer)
        Dim Name As String = ""
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select Name from dmn_Security Where Code = '" & Code & "'"
            Name = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return Name
    End Function

    Public Overloads Shared Function getSecurityValuePercent(ByVal Name As String)
        Dim Percent As Decimal = 0.0
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select ValuePercent from dmn_Security Where Name = '" & Name & "'"
            Percent = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try

        Return Percent
    End Function

    Public Overloads Shared Function getSecurityValuePercent(ByVal Code As Integer)
        Dim Percent As Decimal = 0.0
        Dim commandText As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then db.Connect()
            commandText = "Select ValuePercent from dmn_Security Where Code = '" & Code & "'"
            Percent = Domain.db.MyCommand(commandText).ExecuteScalar.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    db.Close()
        End Try
        Return Percent
    End Function

    Public Shared Function getBankList() As DataTable
        Dim bnkList As DataTable = New DataTable

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            Dim cmd As System.Data.Common.DbCommand = Domain.db.MyCommand("Select BankName from dmn_Bank")
            bnkList.Load(cmd.ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    Domain.db.Close()
        End Try

        Return bnkList
    End Function

    Public Overloads Shared Function getBankBranchList(ByVal bankCode As Integer) As DataTable
        Dim branchList As DataTable = New DataTable

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            Dim cmd As System.Data.Common.DbCommand = Domain.db.MyCommand("Select BranchName from dmn_BankBranch Where BankCode = '" _
                                                                          & bankCode & "'")
            branchList.Load(cmd.ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    Domain.db.Close()
        End Try

        Return branchList
    End Function

    Public Overloads Shared Function getBankBranchList() As DataTable
        Dim branchList As DataTable = New DataTable

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            Dim cmd As System.Data.Common.DbCommand = Domain.db.MyCommand("Select Distinct Branch From tbl_Cheque Order By Branch;")
            branchList.Load(cmd.ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    Domain.db.Close()
        End Try

        Return branchList
    End Function

    Public Shared Function getBankCode(ByVal bankName As String) As Integer
        Dim bankCode As Integer = -1

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            Dim cmd As System.Data.Common.DbCommand = Domain.db.MyCommand("Select BankId From dmn_Bank Where BankName = '" _
                                                                          & bankName & "'")
            bankCode = cmd.ExecuteScalar
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    Domain.db.Close()
        End Try

        Return bankCode
    End Function

    Public Shared Function SchedulePurposeCode(ByVal description As String) As Integer
        Dim code As Integer = -1
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            Dim cmd As System.Data.Common.DbCommand = Domain.db.MyCommand("Select Code From dmn_ChequePurpose Where Purpose = '" _
                                                                          & description & "'")
            code = cmd.ExecuteScalar
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    If Domain.db.MyConnection.State <> ConnectionState.Closed Then Domain.db.Close()
        End Try

        Return code
    End Function

    Public Shared Function UserList() As DataTable
        Dim list As DataTable = New DataTable()

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            list.Load(Domain.db.MyCommand("Select UserId From tbl_User").ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message)
            'Finally
            '    If Domain.db.MyConnection.State <> ConnectionState.Closed Then Domain.db.Close()
        End Try

        Return list
    End Function

    Public Shared Function UserId(ByVal userName As String) As String
        Dim id As String = ""

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            id = Domain.db.MyCommand("Select UserId From tbl_User Where UserName = '" & userName & "'").ExecuteScalar
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Data Error")
            'Finally
            '    If Domain.db.MyConnection.State <> ConnectionState.Closed Then Domain.db.Close()
        End Try

        Return id
    End Function

    Public Shared Function UserName(ByVal userId As String) As String
        Dim name As String = ""

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            name = Domain.db.MyCommand("Select UserName From tbl_User Where UserId = '" & userId & "'").ExecuteScalar
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Data Error")
            'Finally
            '    If Domain.db.MyConnection.State <> ConnectionState.Closed Then Domain.db.Close()
        End Try

        Return name
    End Function

    Public Shared Function DomainChequePurpose() As DataTable
        Dim list As DataTable = New DataTable()

        Try
            Dim queryText As String = "Select Code, Purpose From dmn_ChequePurpose;"
            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            list.Load(Domain.db.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain")
        End Try

        Return list
    End Function

    Public Shared Function DomainAdjustmentType() As DataTable
        Dim list As DataTable = New DataTable()

        Try
            Dim queryText As String = "Select Code, Type From dmn_PaymentType;"
            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            list.Load(Domain.db.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain")
        End Try

        Return list
    End Function
    Public Shared Function ChequePurposeList() As DataTable
        Dim list As DataTable = New DataTable()

        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DO010000001.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText)

            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            list.Load(Domain.db.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            list = Nothing
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain")
            'Finally
            '    If Domain.db.MyConnection.State <> ConnectionState.Closed Then Domain.db.Close()
        End Try

        Return list
    End Function


    Public Shared Function ChequePurposeCode(ByVal purpose As String) As Integer
        Dim code As Integer = -1

        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DO010000002.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText)
            queryText = queryText.Replace("@@Purpose", purpose)

            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            code = Domain.db.MyCommand(queryText).ExecuteScalar
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain")
            code = -1
            'Finally
            '    If Domain.db.MyConnection.State <> ConnectionState.Closed Then Domain.db.Close()
        End Try

        Return code
    End Function

    Public Shared Function ChequePurpose(ByVal code As Integer) As String
        Dim purpose As String = ""

        Try
            Dim queryText As String = "Select dbo.ChequePurpose(" & code.ToString & ")"

            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            purpose = Domain.db.MyCommand(queryText).ExecuteScalar
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain")
            'Finally
            '    If Domain.db.MyConnection.State <> ConnectionState.Closed Then Domain.db.Close()
        End Try

        Return purpose
    End Function

    Public Shared Function DishonourReasonList() As DataTable
        Dim list As DataTable = New DataTable

        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DO010000004.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText)

            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            list.Load(Domain.db.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Dishonor Reason List")
            'Finally
            '    If Domain.db.MyConnection.State <> ConnectionState.Closed Then Domain.db.Close()
        End Try

        Return list
    End Function

    Public Shared Function DishonourReasonCode(ByVal reason As String) As Integer
        Dim code As Integer = -1

        Return code
    End Function

    Public Shared Function DishonourReason(ByVal code As Integer) As String
        Dim reason As String = ""

        Return reason
    End Function

    Public Shared Function ContactModeList() As DataTable
        Dim list As DataTable = New DataTable

        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DO010000005.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText)

            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            list.Load(Domain.db.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Contact Mode List")
        End Try

        Return list
    End Function

    Public Shared Function ContactMode(ByVal modeCode As Integer) As String
        Dim mode As String = ""

        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DO010000006.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText).Replace("000", modeCode.ToString)

            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            mode = Domain.db.MyCommand(queryText).ExecuteScalar

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Contact Mode")
        End Try

        Return mode
    End Function

    Public Shared Function ContactModeCode(ByVal contactMode As String) As Integer
        Dim Code As Integer = 0

        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DO010000007.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText).Replace("put_value", contactMode)

            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            Code = Domain.db.MyCommand(queryText).ExecuteScalar

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Contact Mode Code")
        End Try

        Return Code
    End Function

    Public Shared Function ContactWithList() As DataTable
        Dim list As DataTable = New DataTable()

        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DO010000008.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText)

            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            list.Load(Domain.db.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Contact With List")
        End Try

        Return list
    End Function
    Public Shared Function ContactWithRelation(ByVal code As Integer) As String
        Dim cwRelation As String = ""

        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DO010000009.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText).Replace("put_value", code.ToString)

            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            code = Domain.db.MyCommand(queryText).ExecuteScalar

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Contact With Code")
        End Try

        Return cwRelation
    End Function

    Public Shared Function ContactWithCode(ByVal relation As String) As Integer
        Dim cwCode As Integer = 0

        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DO010000010.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText).Replace("put_value", relation)

            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            cwCode = Domain.db.MyCommand(queryText).ExecuteScalar

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Contact With Relation")
        End Try

        Return cwCode
    End Function

    Public Shared Function ContactOutcomeList() As DataTable
        Dim list As DataTable = New DataTable()

        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DO010000011.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText)

            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            list.Load(Domain.db.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Contact Outcome List")
        End Try

        Return list
    End Function

    Public Shared Function ContactOutcome(ByVal outcomeCode As Integer) As String
        Dim outcome As String = ""

        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DO010000012.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText).Replace("put_value", outcomeCode)

            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            outcome = Domain.db.MyCommand(queryText).ExecuteScalar

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Contact Outcome")
        End Try

        Return outcome
    End Function

    Public Shared Function ContactOutcomeCode(ByVal contactOutcome As String) As Integer
        Dim outcomeCode As Integer = 0

        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DO010000013.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText).Replace("put_value", contactOutcome)

            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            outcomeCode = Domain.db.MyCommand(queryText).ExecuteScalar

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Contact Outcome")
        End Try

        Return outcomeCode
    End Function

    Public Shared Function ChequeStatusList() As DataTable
        Dim list As DataTable = New DataTable()

        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DO010000014.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText)

            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            list.Load(Domain.db.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain: Function - Cheque Status List")
        End Try

        Return list
    End Function

    Public Shared Function ChequeStatus(ByVal code As Integer) As String
        Dim status As String = ""

        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DO010000015.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText).Replace("put_value", code.ToString)

            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            status = Domain.db.MyCommand(queryText).ExecuteScalar

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain: Function - Cheque Status")
        End Try

        Return status
    End Function

    Public Shared Function ChequeStatusCode(ByVal status As String) As Integer
        Dim code As Integer = 0

        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DO010000016.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText).Replace("put_value", status)

            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            code = Domain.db.MyCommand(queryText).ExecuteScalar

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain: Function - Cheque Status Code")
        End Try

        Return code
    End Function

    Public Shared Function DomainScheduleStatus() As DataTable
        Dim list As DataTable = New DataTable()

        Try
            Dim queryText = "Select Code, Status From dmn_ScheduleStatus;"
            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            list.Load(Domain.db.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain")
        End Try

        Return list
    End Function

    Public Shared Function ScheduleStatusList() As DataTable
        Dim list As DataTable = New DataTable()

        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DO010000017.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText)

            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            list.Load(Domain.db.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain: Function - Schedule Status List")
        End Try

        Return list
    End Function

    Public Shared Function ScheduleStatus(ByVal code As Integer) As String
        Dim status As String = ""

        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DO010000018.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText).Replace("put_value", code.ToString)

            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            status = Domain.db.MyCommand(queryText).ExecuteScalar

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain: Function - Schedule Status")
        End Try

        Return status
    End Function

    Public Shared Function ScheduleStatusCode(ByVal status As String) As Integer
        Dim code As Integer = 0

        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DO010000019.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText).Replace("put_value", status)

            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            code = Domain.db.MyCommand(queryText).ExecuteScalar

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain: Function - Schedule Status Code")
        End Try

        Return code
    End Function

    Public Shared Function ManagerList() As DataTable
        Dim list As DataTable = New DataTable()
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            list.Load(Domain.db.MyCommand("Select UserName From dbo.ManagerList();").executeReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain: Function - ManagerList")
        End Try
        Return list
    End Function

    Public Shared Function DepartmentList() As DataTable
        Dim list As DataTable = New DataTable()
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            list.Load(Domain.db.MyCommand("Select Department From dbo.DepartmentList();").ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain: Function - DepartmentList")
        End Try
        Return list
    End Function

    Public Shared Function PermissionSeekerList(ByVal permissionGiverId As String) As DataTable
        Dim list As DataTable = New DataTable()
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            list.Load(Domain.db.MyCommand("Select UserId, UserName, Department, UserType From PermissionSeekerList ('" & permissionGiverId & "');").ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain: Function - PermissionSeekerList")
        End Try
        Return list
    End Function

    Public Shared Function LoanStateList() As DataTable
        Dim list As DataTable = New DataTable()
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            list.Load(Domain.db.MyCommand("Select StatusName From dmn_LoanStatus;").ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain: Function - LoanStateList")
        End Try
        Return list
    End Function

    Public Shared Function LoanState(ByVal stateCode As String) As String
        Dim state As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            state = Domain.db.MyCommand("Select StatusName From dmn_LoanStatus Where StatusCode = '" & _
                                        stateCode + "';").ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain: Function - LoanState")
        End Try
        Return state
    End Function

    Public Shared Function LoanStateCode(ByVal stateName As String) As String
        Dim code As String = ""
        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            code = Domain.db.MyCommand("Select StatusCode From dmn_LoanStatus Where StatusName = '" & _
                                        stateName + "';").ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain: Function - LoanStateCode")
        End Try
        Return code
    End Function

    Public Shared Function PaymentType() As DataTable
        Dim list As DataTable = New DataTable

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.connect()
            list.Load(Domain.db.MyCommand("Select [Type] From dmn_PaymentType;").ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain: Payment Type")
        End Try

        Return list
    End Function

    Public Shared Function PaymentTypeCode(ByVal paymentType As String) As Int32
        Dim code As Int32 = -1

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.connect()
            code = Domain.db.MyCommand("Select [Code] From dmn_PaymentType Where [Type] = '" & paymentType & "';").ExecuteScalar
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain: Payment Code")
        End Try

        Return code
    End Function
    Public Shared Function ChequeStatusDomain() As DataTable
        Dim list As DataTable = New DataTable

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            list.Load(Domain.db.MyCommand("Select Code, [Status] From dmn_ChequeStatus").ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain")
        End Try

        Return list
    End Function

    Public Shared Function ChequeTypeDomain() As DataTable
        Dim list As DataTable = New DataTable

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            list.Load(Domain.db.MyCommand("Select Code, [ChequeType] From dmn_ChequeType").ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain")
        End Try

        Return list
    End Function

    Public Shared Function CSPurposeDomain() As DataTable
        Dim list As DataTable = New DataTable

        Try
            If Domain.db.MyConnection.State <> ConnectionState.Open Then Domain.db.Connect()
            list.Load(Domain.db.MyCommand("Select Code, [Purpose] From dmn_ChequePurpose").ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain")
        End Try

        Return list
    End Function
End Class
