Imports System.Data.Common
Imports IntegratedSystem.Domain

<Serializable()> Public Class Loan
    Inherits Product

    <VBFixedString(16)> Private pvtLoanNo As String                 'Loan Number
    Private pvtSncDate As DateTime                                  'Sanction Date
    <VBFixedString(10)> Private pvtProductId As String              'Product ID
    <VBFixedString(10)> Private pvtPdtGrpName As String             'Product Group Name
    Private pvtLoanPurpose As Integer                               'Loan Purpose
    Private pvtSncAmount As Double                                  'Sanction Amount
    <VBFixedString(10)> Private pvtAppvAuthority As String          'Approval Authority
    Private pvtMeetingNo As Integer                                 'Meeting No
    <VBFixedString(12)> Private pvtCounselorId As String            'Counselor ID
    <VBFixedString(100)> Private pvtSourceName As String
    <VBFixedString(12)> Private pvtSourceId As String               'Source ID
    <VBFixedString(4)> Private pvtBranchId As String                'Branch ID
    <VBFixedString(1)> Private pvtClientType As String              'Client Type
    Private pvtLoanTerm As Integer                                  'Loan Term
    Private pvtRate As Decimal                                      'Interest Rate
    <VBFixedString(2)> Private pvtLoanStatus As Integer             'Loan Status
    Private pvtInstallSize As Double                                'Installment Size
    Private pvtRest As Integer                                      'InstallmentRest
    Private pvtEmiStartDate As DateTime                             'EMI Start Date
    <VBFixedString(10)> Private pvtApplicationId As String          'Application ID
    <VBFixedString(10)> Private pvtMortgageType As String           'Mortgage Type
    <VBFixedString(6)> Private pvtEconSecCode As String             'Economic Sector Code
    Private pvtSyndicated As Boolean = False
    Private pvtPayInterval As Integer                               'Payment Interval
    Private pvtDisburseAmount As Double

    Private project As Project
    Private firstClient As Client
    Private listOfCoborrower As List(Of ClientAlly)
    Private listOfGuarantor As List(Of ClientAlly)
    Private ListOfSecurity As List(Of LoanSecurity)
    Private loan As Loan
    Private pvtBuildSucceed As Boolean

    Public Sub New()
        Me.pvtLoanNo = ""
        Me.pvtSncDate = New DateTime
        Me.pvtProductId = ""
        Me.pvtPdtGrpName = ""
        Me.pvtLoanPurpose = -1
        Me.pvtSncAmount = -1.0
        Me.pvtAppvAuthority = ""
        Me.pvtMeetingNo = -1
        Me.pvtCounselorId = ""
        Me.pvtSourceName = ""
        Me.pvtSourceId = ""
        Me.pvtBranchId = ""
        Me.pvtClientType = ""
        Me.pvtLoanTerm = -1
        Me.pvtRate = -1.0
        Me.pvtLoanStatus = -1
        Me.pvtInstallSize = -1.0
        Me.pvtRest = -1
        Me.pvtEmiStartDate = New DateTime
        Me.pvtApplicationId = -1
        Me.pvtMortgageType = ""
        Me.pvtEconSecCode = ""
        Me.pvtSyndicated = False
        Me.pvtPayInterval = -1
        Me.pvtDisburseAmount = -1

        Me.pvtBuildSucceed = False
        Me.firstClient = New Person()
        Me.listOfCoborrower = New List(Of ClientAlly)
        Me.listOfGuarantor = New List(Of ClientAlly)
        Me.ListOfSecurity = New List(Of LoanSecurity)
        Me.loan = Nothing
        Me.project = New Project(Me)
    End Sub

    Public Sub New(ByVal LoanNo As String)
        Me.pvtLoanNo = LoanNo
        Me.pvtSncDate = New DateTime
        Me.pvtProductId = ""
        Me.pvtPdtGrpName = ""
        Me.pvtLoanPurpose = -1
        Me.pvtSncAmount = -1.0
        Me.pvtAppvAuthority = ""
        Me.pvtMeetingNo = -1
        Me.pvtCounselorId = ""
        Me.pvtSourceName = ""
        Me.pvtSourceId = ""
        Me.pvtBranchId = ""
        Me.pvtClientType = ""
        Me.pvtLoanTerm = -1
        Me.pvtRate = -1.0
        Me.pvtLoanStatus = -1
        Me.pvtInstallSize = -1.0
        Me.pvtRest = -1
        Me.pvtEmiStartDate = New DateTime
        Me.pvtApplicationId = -1
        Me.pvtMortgageType = ""
        Me.pvtEconSecCode = ""
        Me.pvtSyndicated = False
        Me.pvtPayInterval = -1
        Me.pvtDisburseAmount = -1

        Me.firstClient = Nothing
        Me.listOfCoborrower = New List(Of ClientAlly)
        Me.listOfGuarantor = New List(Of ClientAlly)
        Me.ListOfSecurity = New List(Of LoanSecurity)
        Me.loan = Nothing
        Me.project = New Project(Me)

        If DataReadWrite.Assemble(Me) Then
            Me.loan = Me
            Me.pvtBuildSucceed = True
        Else
            Me.pvtBuildSucceed = False
        End If
    End Sub

    Public Overrides Function Build(ByVal loanNo As String) As Boolean
        Dim sucRpt As Boolean = True
        If loanNo <> "" Then
            Dim dtTable As New DataTable

            Try
                db.Connect()
                cmd.Connection = db.MyConnection
                cmd.CommandText = "Select * from tbl_Loan Where LoanNo = '" & loanNo & "'"
                dtTable.Load(cmd.ExecuteReader)
            Catch ex As Exception
                sucRpt = False
                MsgBox(ex.Message)
            Finally
                db.Close()
            End Try

            If dtTable.Rows.Count > 0 Then
                'Loan Number
                If Not IsDBNull(dtTable.Rows(0).Item("LoanNo")) Then
                    Me.pvtLoanNo = dtTable.Rows(0).Item("LoanNo")
                Else : Exit Function
                End If

                'Sanction Date
                If Not IsDBNull(dtTable.Rows(0).Item("SanctionDate")) Then
                    Me.pvtSncDate = dtTable.Rows(0).Item("SanctionDate")
                Else : Me.pvtSncDate = New DateTime
                End If

                'Product ID
                If Not IsDBNull(dtTable.Rows(0).Item("ProductID")) Then
                    Me.pvtProductId = dtTable.Rows(0).Item("ProductID")
                    Me.pvtPdtGrpName = getProductGroupName(Me.pvtProductId)
                Else : Me.pvtProductId = ""
                End If

                'Loan Purpose
                If Not IsDBNull(dtTable.Rows(0).Item("LoanPurpose")) Then
                    Me.pvtLoanPurpose = dtTable.Rows(0).Item("LoanPurpose")
                Else : Me.pvtLoanPurpose = -1
                End If

                'Sanction Amount
                If Not IsDBNull(dtTable.Rows(0).Item("SanctionAmount")) Then
                    Me.pvtSncAmount = dtTable.Rows(0).Item("SanctionAmount")
                Else : Me.pvtSncAmount = 0.0
                End If

                'Approval Authority
                If Not IsDBNull(dtTable.Rows(0).Item("ApprovalAuthority")) Then
                    Me.pvtAppvAuthority = dtTable.Rows(0).Item("ApprovalAuthority")
                Else : Me.pvtAppvAuthority = ""
                End If

                'Meeting No
                If Not IsDBNull(dtTable.Rows(0).Item("MeetingNo")) Then
                    Me.pvtMeetingNo = dtTable.Rows(0).Item("MeetingNo")
                Else : Me.pvtMeetingNo = -1
                End If

                'Counselor ID
                If Not IsDBNull(dtTable.Rows(0).Item("CounselorID")) Then
                    Me.pvtCounselorId = dtTable.Rows(0).Item("CounselorID")
                Else : Me.pvtCounselorId = ""
                End If

                'Source ID
                If Not IsDBNull(dtTable.Rows(0).Item("SourceID")) Then
                    Me.pvtSourceId = dtTable.Rows(0).Item("SourceID")
                    'Me.pvtSourceType = getSourceTypeName(Me.pvtSourceId)
                Else
                    Me.pvtSourceId = ""
                    'Me.pvtSourceType = ""
                End If

                'Branch ID
                If Not IsDBNull(dtTable.Rows(0).Item("BranchID")) Then
                    Me.pvtBranchId = dtTable.Rows(0).Item("BranchID")
                Else : Me.pvtBranchId = ""
                End If

                'Client Type
                If Not IsDBNull(dtTable.Rows(0).Item("ClientType")) Then
                    Me.pvtClientType = dtTable.Rows(0).Item("ClientType")
                Else : Me.pvtClientType = ""
                End If

                'Create First Applicant
                Dim clntId As String = ""

                If Not IsDBNull(dtTable.Rows(0).Item("ClientID")) Then
                    clntId = dtTable.Rows(0).Item("ClientID")
                Else : clntId = ""
                End If
                If Me.pvtClientType <> "" AndAlso clntId <> "" Then
                    If Me.pvtClientType = "C" Then
                        Me.firstClient = New Company(clntId)
                    Else
                        Me.firstClient = New Person(clntId)
                    End If
                End If
                '--------------------

                'Loan Term
                If Not IsDBNull(dtTable.Rows(0).Item("LoanTerm")) Then
                    Me.pvtLoanTerm = dtTable.Rows(0).Item("LoanTerm")
                Else : Me.pvtLoanTerm = -1
                End If

                'Interest Rate
                If Not IsDBNull(dtTable.Rows(0).Item("InterestRate")) Then
                    Me.pvtRate = dtTable.Rows(0).Item("InterestRate")
                Else : Me.pvtRate = -1
                End If

                'Loan Status
                If Not IsDBNull(dtTable.Rows(0).Item("LoanStatus")) Then
                    Me.pvtLoanStatus = dtTable.Rows(0).Item("LoanStatus")
                Else : Me.pvtLoanStatus = -1
                End If

                'Installment Size
                If Not IsDBNull(dtTable.Rows(0).Item("InstallmentSize")) Then
                    Me.pvtInstallSize = dtTable.Rows(0).Item("InstallmentSize")
                Else : Me.pvtInstallSize = -1
                End If

                'Interest Rest
                If Not IsDBNull(dtTable.Rows(0).Item("InterestRest")) Then
                    Me.pvtRest = dtTable.Rows(0).Item("InterestRest")
                Else : Me.pvtRest = -1
                End If

                'EMI Start Date
                If Not IsDBNull(dtTable.Rows(0).Item("EMIStartDate")) Then
                    Me.pvtEmiStartDate = dtTable.Rows(0).Item("EMIStartDate")
                Else : Me.pvtEmiStartDate = New DateTime
                End If

                'Application ID
                If Not IsDBNull(dtTable.Rows(0).Item("AppliID")) Then
                    Me.pvtApplicationId = dtTable.Rows(0).Item("AppliID")
                Else : Me.pvtApplicationId = -1
                End If

                'Mortgage Type
                If Not IsDBNull(dtTable.Rows(0).Item("MortgageType")) Then
                    Me.pvtMortgageType = dtTable.Rows(0).Item("MortgageType")
                Else : Me.pvtMortgageType = ""
                End If

                'Economic Sector Code
                If Not IsDBNull(dtTable.Rows(0).Item("ESectorCode")) Then
                    Me.pvtEconSecCode = dtTable.Rows(0).Item("ESectorCode")
                Else : Me.pvtEconSecCode = ""
                End If

                'Payment interval
                If Not IsDBNull(dtTable.Rows(0).Item("PayInterval")) Then
                    Me.pvtPayInterval = dtTable.Rows(0).Item("PayInterval")
                Else
                    Me.pvtPayInterval = -1
                End If

                sucRpt = True

                'Create List of Security
                BuildSecurityList()

                'Create List of CoBorrower
                BuildCoborrowerList()

                'Create List of Guarantor
                BuildGuarantorList()

                'Create ProjectInfo
                Me.project = New Project(Me)
            Else
                sucRpt = False
                MsgBox("Record not found !", MsgBoxStyle.Information, "No Data")
            End If
        End If

        Return sucRpt
    End Function

    Public Overrides Function Add() As Boolean
        Dim sucRpt As Boolean = DataReadWrite.Add(Me)

        ''Generate New Loan Number
        'Dim loanNumber As String = "0"
        'Dim pdtGroupChar As String = Domain.getProductGroupCharValue(Me.pvtProductId)

        'Try
        '    db.Connect()
        '    cmd.Connection = db.MyConnection
        '    cmd.CommandText = "Select DBO.NewLoanNumber ('" & pdtGroupChar & "')"
        '    loanNumber = cmd.ExecuteScalar
        'Catch ex As Exception
        '    loanNumber = "0"
        '    MsgBox(ex.Message)
        'Finally
        '    db.Close()
        'End Try

        'If loanNumber <> "0" Then
        '    If Me.pvtSyndicated And pdtGroupChar <> "HL" Then
        '        loanNumber = Right(loanNumber, 10)
        '        loanNumber = "SYN" & loanNumber
        '    End If

        '    Me.pvtLoanNo = loanNumber

        '    Dim cmdText As String = ""

        '    cmdText = "Insert into tbl_Loan (LoanNo, SanctionDate, ProductID, LoanPurpose, SanctionAmount, "
        '    cmdText &= "ApprovalAuthority, MeetingNo, CounselorID, SourceID, BranchID, ClientType, "
        '    cmdText &= "ClientID, LoanTerm, InterestRate, LoanStatus, InstallmentSize, InterestRest, EMIStartDate, "
        '    cmdText &= "AppliID, MortgageType, ESectorCode) Values ("

        '    cmdText &= "'" & Me.pvtLoanNo & "', "

        '    If Me.pvtSncDate > New DateTime Then
        '        cmdText &= "'" & Me.pvtSncDate & "', "
        '    Else : cmdText &= "Null, "
        '    End If

        '    If Me.pvtProductId <> "" Then
        '        cmdText &= "'" & Me.pvtProductId & "', "
        '    Else : cmdText &= "Null, "
        '    End If

        '    If Me.pvtLoanPurpose > 0 Then
        '        cmdText &= "'" & Me.pvtLoanPurpose & "', "
        '    Else : cmdText &= "Null, "
        '    End If

        '    If Me.pvtSncAmount > 0 Then
        '        cmdText &= "'" & Me.pvtSncAmount & "', "
        '    Else : cmdText &= "Null, "
        '    End If

        '    If Me.pvtAppvAuthority <> "" Then
        '        cmdText &= "'" & Me.pvtAppvAuthority & "', "
        '    Else : cmdText &= "Null, "
        '    End If

        '    If Me.pvtMeetingNo > 0 Then
        '        cmdText &= "'" & Me.pvtMeetingNo & "', "
        '    Else : cmdText &= "Null, "
        '    End If

        '    If Me.pvtCounselorId <> "" Then
        '        cmdText &= "'" & Me.pvtCounselorId & "', "
        '    Else : cmdText &= "Null, "
        '    End If

        '    If Me.pvtSourceId <> "" Then
        '        cmdText &= "'" & Me.pvtSourceId & "', "
        '    Else : cmdText &= "Null, "
        '    End If

        '    If Me.pvtBranchId <> "" Then
        '        cmdText &= "'" & Me.pvtBranchId & "', "
        '    Else : cmdText &= "Null, "
        '    End If

        '    If Me.pvtClientType <> "" Then
        '        cmdText &= "'" & Me.pvtClientType & "', "
        '    Else : cmdText &= "Null, "
        '    End If

        '    If Me.firstClient.ID <> "" Then
        '        cmdText &= "'" & Me.firstClient.ID & "', "
        '    Else : cmdText &= "Null, "
        '    End If

        '    If Me.pvtLoanTerm > 0 Then
        '        cmdText &= "'" & Me.pvtLoanTerm & "', "
        '    Else : cmdText &= "Null, "
        '    End If

        '    If Me.pvtRate > 0 Then
        '        cmdText &= "'" & Me.pvtRate & "', "
        '    Else : cmdText &= "Null, "
        '    End If

        '    If Me.pvtLoanStatus.ToString <> "" Then
        '        cmdText &= "'" & Me.pvtLoanStatus & "', "
        '    Else : cmdText &= "Null, "
        '    End If

        '    If Me.pvtInstallSize > 0 Then
        '        cmdText &= "'" & Me.pvtInstallSize & "', "
        '    Else : cmdText &= "Null, "
        '    End If

        '    If Me.pvtRest > 0 Then
        '        cmdText &= "'" & Me.pvtRest & "', "
        '    Else : cmdText &= "Null, "
        '    End If

        '    If Me.pvtEmiStartDate > New DateTime Then
        '        cmdText &= "'" & Me.pvtEmiStartDate & "', "
        '    Else : cmdText &= "Null, "
        '    End If

        '    If Me.pvtApplicationId <> "" Then
        '        cmdText &= "'" & Me.pvtApplicationId & "', "
        '    Else : cmdText &= "Null, "
        '    End If

        '    If Me.pvtMortgageType <> "" Then
        '        cmdText &= "'" & Me.pvtMortgageType & "', "
        '    Else : cmdText &= "Null, "
        '    End If

        '    If Me.pvtEconSecCode <> "" Then
        '        cmdText &= "'" & Me.pvtEconSecCode & "'"
        '    Else : cmdText &= "Null"
        '    End If

        '    cmdText &= ")"

        '    Try
        '        db.Connect()
        '        cmd.Connection = db.MyConnection
        '        cmd.CommandText = cmdText
        '        cmd.ExecuteNonQuery()
        '    Catch ex As Exception
        '        sucRpt = False
        '        MsgBox(ex.Message)
        '    End Try
        'End If

        ''insert security list
        'For i As Integer = 0 To ListOfSecurity.Count - 1
        '    Dim security As LoanSecurity = ListOfSecurity.Item(i)
        '    security.Insert()
        'Next

        ''insert coborrower list
        'For i As Integer = 0 To listOfCoborrower.Count - 1
        '    Dim coborrower As ClientAlly = listOfCoborrower.Item(i)
        '    coborrower.Insert()
        'Next

        ''insert guarantor list
        'For i As Integer = 0 To listOfGuarantor.Count - 1
        '    Dim guarantor As ClientAlly = listOfGuarantor.Item(i)
        '    guarantor.Insert()
        'Next

        ''insert project into
        'If Me.project.DeveloperName <> "" AndAlso Me.project.ProjectName <> "" Then
        '    Me.project.Insert()
        'End If

        Return sucRpt
    End Function
    Public Overrides Function Update() As Boolean


        Dim sucRpt As Boolean = DataReadWrite.Modify(Me)
        'Dim cmdText As String = ""

        'If Me.pvtSncDate <> New DateTime Then
        '    cmdText &= "SanctionDate = '" & Me.pvtSncDate & "'"
        'End If

        'If Me.pvtProductId <> "" Then
        '    If cmdText <> "" Then
        '        cmdText &= ", "
        '    End If
        '    cmdText &= "ProductID ='" & Me.pvtProductId & "'"
        'End If

        'If Me.pvtLoanPurpose <> 0 Then
        '    If cmdText <> "" Then
        '        cmdText &= ", "
        '    End If
        '    cmdText &= "LoanPurpose ='" & Me.pvtLoanPurpose & "'"
        'End If

        'If Me.pvtSncAmount <> 0.0 Then
        '    If cmdText <> "" Then
        '        cmdText &= ", "
        '    End If
        '    cmdText &= "SanctionAmount = '" & Me.pvtSncAmount & "'"
        'End If

        'If Me.pvtAppvAuthority <> "" Then
        '    If cmdText <> "" Then
        '        cmdText &= ", "
        '    End If
        '    cmdText &= "ApprovalAuthority = '" & Me.pvtAppvAuthority & "'"
        'End If

        'If Me.pvtMeetingNo <> 0 Then
        '    If cmdText <> "" Then
        '        cmdText &= ", "
        '    End If
        '    cmdText &= "MeetingNo = '" & Me.pvtMeetingNo & "'"
        'End If

        'If Me.pvtCounselorId <> "" Then
        '    If cmdText <> "" Then
        '        cmdText &= ", "
        '    End If
        '    cmdText &= "CounselorID = '" & Me.pvtCounselorId & "'"
        'End If

        'If Me.pvtSourceId <> "" Then
        '    If cmdText <> "" Then
        '        cmdText &= ", "
        '    End If
        '    cmdText &= "SourceID = '" & Me.pvtSourceId & "'"
        'End If

        'If Me.pvtBranchId <> "" Then
        '    If cmdText <> "" Then
        '        cmdText &= ", "
        '    End If
        '    cmdText &= "BranchID = '" & Me.pvtBranchId & "'"
        'End If

        'If Me.pvtClientType <> "" Then
        '    If cmdText <> "" Then
        '        cmdText &= ", "
        '    End If
        '    cmdText &= "ClientType ='" & Me.pvtClientType & "'"
        'End If

        'If Me.firstClient.ID <> "" Then
        '    If cmdText <> "" Then
        '        cmdText &= ", "
        '    End If
        '    cmdText &= "ClientID ='" & Me.firstClient.ID & "'"
        'End If

        'If Me.pvtLoanTerm <> 0 Then
        '    If cmdText <> "" Then
        '        cmdText &= ", "
        '    End If
        '    cmdText &= "LoanTerm ='" & Me.pvtLoanTerm & "'"
        'End If

        'If Me.pvtRate <> 0.0 Then
        '    If cmdText <> "" Then
        '        cmdText &= ", "
        '    End If
        '    cmdText &= "InterestRate = '" & Me.pvtRate & "'"
        'End If

        'If Me.pvtLoanStatus > 0 Then
        '    If cmdText <> "" Then
        '        cmdText &= ", "
        '    End If
        '    cmdText &= "LoanStatus ='" & Me.pvtLoanStatus & "'"
        'End If

        'If Me.pvtInstallSize <> 0 Then
        '    If cmdText <> "" Then
        '        cmdText &= ", "
        '    End If
        '    cmdText &= "InstallmentSize ='" & Me.pvtInstallSize & "'"
        'End If

        'If Me.pvtRest <> 0 Then
        '    If cmdText <> "" Then
        '        cmdText &= ", "
        '    End If
        '    cmdText &= "InterestRest ='" & Me.pvtRest & "'"
        'End If

        'If Me.pvtEmiStartDate <> New DateTime Then
        '    If cmdText <> "" Then
        '        cmdText &= ", "
        '    End If
        '    cmdText &= "EMIStartDate ='" & Me.pvtEmiStartDate & "'"
        'End If

        'If Me.pvtApplicationId <> "" Then
        '    If cmdText <> "" Then
        '        cmdText &= ", "
        '    End If
        '    cmdText &= "appliID ='" & Me.pvtApplicationId & "'"
        'End If

        'If Me.pvtMortgageType <> "" Then
        '    cmdText &= cmdText + ", "
        '    cmdText &= "MortgageType ='" & Me.pvtMortgageType & "'"
        'End If

        'If Me.pvtEconSecCode <> "" Then
        '    If cmdText <> "" Then
        '        cmdText &= ", "
        '    End If
        '    cmdText &= "ESectorCode = '" & Me.pvtEconSecCode & "' "
        'End If

        'cmdText = "Update tbl_Loan set " + cmdText
        'cmdText &= "Where LoanNo = '" & Me.pvtLoanNo & "'"

        'Try
        '    db.Connect()
        '    cmd.Connection = db.MyConnection
        '    cmd.CommandText = cmdText
        '    cmd.ExecuteNonQuery()
        'Catch ex As Exception
        '    sucRpt = False
        '    MsgBox(ex.Message)
        'Finally
        '    db.Close()
        'End Try

        ''update secutiry list
        'For i As Integer = 0 To ListOfSecurity.Count - 1
        '    Dim security As LoanSecurity = ListOfSecurity.Item(i)
        '    If security.Exist Then
        '        security.Update()
        '    Else
        '        security.Insert()
        '    End If
        'Next

        ''update coborrower list
        'For i As Integer = 0 To listOfCoborrower.Count - 1
        '    Dim coborrower As ClientAlly = listOfCoborrower.Item(i)
        '    If coborrower.Exist Then
        '        coborrower.update()
        '    Else
        '        coborrower.Insert()
        '    End If
        'Next

        ''update guarantor list
        'For i As Integer = 0 To listOfGuarantor.Count - 1
        '    Dim guarantor As ClientAlly = listOfGuarantor.Item(i)
        '    If guarantor.Exist Then
        '        guarantor.update()
        '    Else
        '        guarantor.Insert()
        '    End If
        'Next

        ''update project information
        'If Me.project.DeveloperName <> "" AndAlso Me.project.ProjectName <> "" Then
        '    Me.project.Update()
        'End If
        Return sucRpt
    End Function

    Public Overrides Function Delete() As Boolean
        Dim sucRpt As Boolean = False
        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Delete From tbl_Loan Where LoanNo = '" & Me.pvtLoanNo & "'"
            cmd.ExecuteNonQuery()
        Catch ex As Exception
        Finally
            db.Close()
        End Try

        'Delete security list
        For i As Integer = 0 To ListOfSecurity.Count - 1
            Dim security As LoanSecurity = ListOfSecurity.Item(i)
            If security.Exist Then
                security.Delete()
            End If
        Next

        'Delete Coborrower List
        For i As Integer = 0 To listOfCoborrower.Count - 1
            Dim coborrower As ClientAlly = listOfCoborrower.Item(i)
            If coborrower.Exist Then
                coborrower.Delete()
            End If
        Next

        'delete guarantor list
        For i As Integer = 0 To listOfGuarantor.Count - 1
            Dim guarantor As ClientAlly = listOfGuarantor.Item(i)
            If guarantor.Exist Then
                guarantor.Delete()
            End If
        Next

        'delete project information
        If Me.project.DeveloperName <> "" AndAlso Me.project.ProjectName <> "" Then
            Me.project.Delete()
        End If

        Return sucRpt
    End Function

    Public Overrides Function Search(Optional ByVal searchKey As String = "", Optional ByVal searchOption As String = "") As DataTable
        Dim dtTable As New DataTable

        Return dtTable
    End Function

    Public Function SecurityListAsDataTable() As DataTable
        Dim dtTable As New DataTable

        Dim slNo As DataColumn = New DataColumn("Sl. No.")
        slNo.DataType = System.Type.GetType("System.Int32")
        slNo.AutoIncrement = False
        slNo.Unique = True
        slNo.ReadOnly = False
        dtTable.Columns.Add(slNo)

        Dim type As DataColumn = New DataColumn("Type")
        type.DataType = System.Type.GetType("System.String")
        type.ReadOnly = False
        type.Unique = False
        type.AutoIncrement = False
        dtTable.Columns.Add(type)

        Dim value As DataColumn = New DataColumn("Value")
        value.DataType = System.Type.GetType("System.Double")
        value.ReadOnly = False
        value.Unique = False
        value.AutoIncrement = False
        dtTable.Columns.Add(value)

        Dim description As DataColumn = New DataColumn("Description")
        description.DataType = System.Type.GetType("System.String")
        description.ReadOnly = False
        description.Unique = False
        description.AutoIncrement = False
        dtTable.Columns.Add(description)

        For i As Integer = 0 To ListOfSecurity.Count - 1
            Dim security As LoanSecurity = ListOfSecurity.Item(i)

            Dim newRow As DataRow = dtTable.NewRow
            newRow.Item("Sl. No.") = security.SerialNo + 1
            newRow.Item("Type") = Domain.getSecurityTypeName(security.Type)
            newRow.Item("Value") = security.Value
            newRow.Item("Description") = security.Description
            dtTable.Rows.Add(newRow)
        Next

        Return dtTable
    End Function

    Public Function CoborrowerListAsDataTable() As DataTable
        Dim dtTable As New DataTable

        Dim allyId As DataColumn = New DataColumn("Co-Borrower ID")
        allyId.DataType = System.Type.GetType("System.String")
        allyId.ReadOnly = False
        allyId.Unique = True
        allyId.AutoIncrement = False
        dtTable.Columns.Add(allyId)

        'Dim role As DataColumn = New DataColumn("Role")
        'role.DataType = System.Type.GetType("System.String")
        'role.ReadOnly = False
        'role.Unique = False
        'role.AutoIncrement = False
        'dtTable.Columns.Add(role)

        Dim Name As DataColumn = New DataColumn("Name")
        Name.DataType = System.Type.GetType("System.String")

        Name.ReadOnly = False
        Name.Unique = False
        Name.AutoIncrement = False
        dtTable.Columns.Add(Name)

        For i As Integer = 0 To listOfCoborrower.Count - 1
            Dim coborrower As ClientAlly = listOfCoborrower.Item(i)

            Dim newRow As DataRow = dtTable.NewRow
            newRow.Item("Co-Borrower ID") = coborrower.MySelf.ID
            newRow.Item("Name") = coborrower.MySelf.Name.FullName
            dtTable.Rows.Add(newRow)
        Next

        Return dtTable
    End Function

    Public Function GurantorListAsDataTable() As DataTable
        Dim dtTable As New DataTable

        Dim allyId As DataColumn = New DataColumn("Guarantor ID")
        allyId.DataType = System.Type.GetType("System.String")
        allyId.ReadOnly = False
        allyId.Unique = True
        allyId.AutoIncrement = False
        dtTable.Columns.Add(allyId)

        'Dim role As DataColumn = New DataColumn("Role")
        'role.DataType = System.Type.GetType("System.String")
        'role.ReadOnly = False
        'role.Unique = False
        'role.AutoIncrement = False
        'dtTable.Columns.Add(role)

        Dim isCompany As DataColumn = New DataColumn("Name")
        isCompany.DataType = System.Type.GetType("System.String")
        isCompany.ReadOnly = False
        isCompany.Unique = False
        isCompany.AutoIncrement = False
        dtTable.Columns.Add(isCompany)

        For i As Integer = 0 To listOfGuarantor.Count - 1
            Dim guarantor As ClientAlly = listOfGuarantor.Item(i)

            Dim newRow As DataRow = dtTable.NewRow()
            newRow.Item("Guarantor ID") = guarantor.MySelf.ID
            'newRow.Item("Role") = guarantor.RoleOfThisAlly
            newRow.Item("Name") = guarantor.MySelf.Name.FullName
            dtTable.Rows.Add(newRow)
        Next

        Return dtTable
    End Function
    ' Property and Methods for ListOfSecurity

    Public Property Security() As List(Of LoanSecurity)
        Get
            Return Me.ListOfSecurity
        End Get
        Set(ByVal ListOfSecurity As List(Of LoanSecurity))
            Me.ListOfSecurity = ListOfSecurity
        End Set
    End Property

    Private Sub BuildSecurityList()
        Dim dtTable As New DataTable

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Select LoanNo, SlNo, Type, Value, Description FROM tbl_Security " _
                                & "Where LoanNo = '" & Me.pvtLoanNo & "'"
            dtTable.Load(cmd.ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            MsgBox(ex.Message)
        Finally
            db.Close()
        End Try

        If dtTable IsNot Nothing Then
            For i As Integer = 0 To dtTable.Rows.Count - 1
                Dim LoanSecurity As New LoanSecurity(Me, dtTable.Rows(i).Item("SLNo"), _
                                            dtTable.Rows(i).Item("Type").ToString, dtTable.Rows(i).Item("Value").ToString, _
                                            dtTable.Rows(i).Item("Description").ToString)
                Me.ListOfSecurity.Add(LoanSecurity)
            Next
        End If

    End Sub
    Public Overloads Sub DeleteSecurityFromList(ByVal serialNumber As Integer)
        For i As Integer = 0 To ListOfSecurity.Count - 1
            Dim security As LoanSecurity = ListOfSecurity(i)
            If security.SerialNo = serialNumber Then
                If security.Exist Then
                    security.Delete()
                End If
                ListOfSecurity.RemoveAt(i)
                Exit For
            End If
        Next
    End Sub

    Private Overloads Sub DeleteSecurity(ByRef security As LoanSecurity)
        For i As Integer = 0 To ListOfSecurity.Count - 1
            If ListOfSecurity.Item(i).Equals(security) Then
                ListOfSecurity.RemoveAt(i)
            End If
        Next
    End Sub

    Public Sub AddSecurity(ByVal serial As Integer, ByVal type As Integer, ByVal value As Double, ByVal description As String)
        Dim LoanSecurity As New LoanSecurity(Me, serial, type, value, description)
        Me.ListOfSecurity.Add(LoanSecurity)
    End Sub

    Public ReadOnly Property Valid() As Boolean
        Get
            Return Me.pvtBuildSucceed
        End Get
    End Property

    'Property and Methods related to Coborrower
    Public Property Coborrower() As List(Of ClientAlly)
        Get
            Return Me.listOfCoborrower
        End Get
        Set(ByVal listOfCoborrower As List(Of ClientAlly))
            Me.listOfCoborrower = listOfCoborrower
        End Set
    End Property

    Private Overloads Sub BuildCoborrowerList()
        Dim dtTable As New DataTable

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Select AllyID, IsCompany, Role From tbl_CoborrowerGuarantor Where LoanNo = '" & Me.pvtLoanNo _
                                & "' And Role = 'C'"
            dtTable.Load(cmd.ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            MsgBox(ex.Message)
        Finally
            db.Close()
        End Try

        If dtTable IsNot Nothing Then
            For i As Integer = 0 To dtTable.Rows.Count - 1
                Dim ally As New ClientAlly(dtTable.Rows(i).Item("AllyID"), dtTable.Rows(i).Item("IsCompany"), _
                                            dtTable.Rows(i).Item("Role"), Me)
                Me.listOfCoborrower.Add(ally)
            Next
        End If
    End Sub

    Public Overloads Sub DeleteCoborrowerFromList(ByVal id As String)
        For i As Integer = 0 To Me.listOfCoborrower.Count - 1
            Dim coborrower As ClientAlly = Me.listOfCoborrower(i)
            If coborrower.MySelf.ID = id Then
                If coborrower.Exist Then
                    coborrower.Delete()
                End If
                Me.listOfCoborrower.RemoveAt(i)
                Exit For
            End If
        Next
    End Sub

    Public Overloads Sub DeleteCoborrowerFromList(ByRef person As Person)
        For i As Integer = 0 To Me.listOfCoborrower.Count - 1
            If Me.listOfCoborrower(i).MySelf.Equals(person) Then
                Me.listOfCoborrower.RemoveAt(i)
                Exit For
            End If
        Next
    End Sub

    Public Overloads Sub DeleteCoborrowerFromList(ByRef company As Company)
        For i As Integer = 0 To Me.listOfCoborrower.Count - 1
            If Me.listOfCoborrower(i).MySelf.Equals(company) Then
                Me.listOfCoborrower.RemoveAt(i)
                Exit For
            End If
        Next
    End Sub

    Public Overloads Sub AddCoborrowerToList(ByVal id As String, ByVal isCompany As Boolean)
        Dim coborrower As New ClientAlly(id, isCompany, "C", Me)
        Me.listOfCoborrower.Add(coborrower)
    End Sub

    Public Overloads Sub AddCoborrowerToList(ByRef company As Company)
        Dim coborrower As New ClientAlly(company, "C", Me)
        Me.listOfCoborrower.Add(coborrower)
    End Sub

    Public Overloads Sub AddCoborrowerToList(ByRef person As Person)
        Dim coborrower As New ClientAlly(person, "C", Me)
        Me.listOfCoborrower.Add(coborrower)
    End Sub

    ' Property and Methods of Guarantor

    Public Property Guarantor() As List(Of ClientAlly)
        Get
            Return Me.listOfGuarantor
        End Get
        Set(ByVal listOfGuarantor As List(Of ClientAlly))
            Me.listOfGuarantor = listOfGuarantor
        End Set
    End Property

    Private Sub BuildGuarantorList()
        Dim dtTable As New DataTable
        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Select AllyID, Role, IsCompany From tbl_CoborrowerGuarantor Where LoanNo = '" & Me.pvtLoanNo _
                                & "' And Role = 'G'"
            dtTable.Load(cmd.ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
            MsgBox(ex.Message)
        Finally
            db.Close()
        End Try

        If dtTable IsNot Nothing Then
            For i As Integer = 0 To dtTable.Rows.Count - 1
                Dim ally As New ClientAlly(dtTable.Rows(i).Item("AllyID"), dtTable.Rows(i).Item("IsCompany"), _
                                            dtTable.Rows(i).Item("Role"), Me)
                Me.listOfGuarantor.Add(ally)
            Next
        End If
    End Sub

    Public Overloads Sub DeleteGuarantorFromList(ByVal id As String)
        For i As Integer = 0 To Me.listOfGuarantor.Count - 1
            Dim guarantor As ClientAlly = Me.listOfGuarantor(i)
            If guarantor.MySelf.ID = id Then
                If guarantor.Exist Then
                    guarantor.Delete()
                End If
                Me.listOfGuarantor.RemoveAt(i)
                Exit For
            End If
        Next
    End Sub

    Public Overloads Sub DeleteGuarantorFromList(ByRef person As Person)
        For i As Integer = 0 To Me.listOfGuarantor.Count - 1
            If Me.listOfGuarantor(i).MySelf.Equals(person) Then
                Me.listOfGuarantor.RemoveAt(i)
                Exit For
            End If
        Next
    End Sub

    Public Overloads Sub DeleteGuarantorFromList(ByRef company As Company)
        For i As Integer = 0 To Me.listOfGuarantor.Count - 1
            If Me.listOfGuarantor(i).MySelf.Equals(company) Then
                Me.listOfGuarantor.RemoveAt(i)
                Exit For
            End If
        Next
    End Sub

    Public Overloads Sub AddGuarantorToList(ByVal id As String, ByVal isCompany As Boolean)
        Dim guarantor As New ClientAlly(id, isCompany, "G", Me)
        Me.listOfGuarantor.Add(guarantor)
    End Sub

    Public Overloads Sub AddGuarantorToList(ByRef company As Company)
        Dim guarantor As New ClientAlly(company, "G", Me)
        Me.listOfGuarantor.Add(guarantor)
    End Sub

    Public Overloads Sub AddGuarantorToList(ByRef person As Person)
        Dim guarantor As New ClientAlly(person, "G", Me)
        Me.listOfGuarantor.Add(guarantor)
    End Sub
    Public Function GenerateACCNumber() As String
        Dim accNumber As String = ""

        If Me.pvtLoanNo <> "" Then
            If IsNumeric(Me.pvtLoanNo) Then
                If Me.pvtProductId <> "" And Me.pvtBranchId <> "" Then

                    accNumber = (CInt(Me.pvtBranchId) + 1).ToString.PadLeft(2, "0") _
                                & Domain.getProductGroupID(Me.pvtProductId).PadLeft(2, "0") _
                                & Me.pvtLoanNo.PadLeft(5, "0")
                End If
            End If
        End If

        Return accNumber
    End Function

    Public Overrides Property ID() As String
        Get
            Return Me.pvtLoanNo
        End Get
        Set(ByVal value As String)
            Me.pvtLoanNo = value
        End Set
    End Property

    Public Property SanctionDate() As DateTime
        Get
            Return Me.pvtSncDate
        End Get
        Set(ByVal sncDate As DateTime)
            Me.pvtSncDate = sncDate
        End Set
    End Property

    Public Property ProductID() As String
        Get
            Return Me.pvtProductId
        End Get
        Set(ByVal value As String)
            Me.pvtProductId = value
        End Set
    End Property

    Public ReadOnly Property ProductGroupName() As String
        Get
            Return Domain.getProductGroupName(Me.pvtProductId)
        End Get
    End Property

    Public Property LoanPurpose() As Integer
        Get
            Return Me.pvtLoanPurpose
        End Get
        Set(ByVal purpose As Integer)
            Me.pvtLoanPurpose = purpose
        End Set
    End Property

    Public Property SanctionAmount() As Double
        Get
            Return Me.pvtSncAmount
        End Get
        Set(ByVal amount As Double)
            Me.pvtSncAmount = amount
        End Set
    End Property

    Public Property ApprovalAuthority() As String
        Get
            Return Me.pvtAppvAuthority
        End Get
        Set(ByVal authority As String)
            Me.pvtAppvAuthority = authority
        End Set
    End Property

    Public Property MeetingNumber() As Integer
        Get
            Return Me.pvtMeetingNo
        End Get
        Set(ByVal meetingNo As Integer)
            Me.pvtMeetingNo = meetingNo
        End Set
    End Property

    Public Property CounselorID() As String
        Get
            Return Me.pvtCounselorId
        End Get
        Set(ByVal counselorId As String)
            Me.pvtCounselorId = counselorId
        End Set
    End Property

    Public Property SourceID() As String
        Get
            Return Me.pvtSourceId
        End Get
        Set(ByVal sourceId As String)
            Me.pvtSourceId = sourceId
        End Set
    End Property

    Public Property SourceName() As String
        Get
            Return Me.pvtSourceName
        End Get
        Set(ByVal sourceName As String)
            Me.pvtSourceName = sourceName
        End Set
    End Property
    Public ReadOnly Property SourceType() As String
        Get
            If Me.pvtSourceId <> "" Then
                Return getSourceTypeName(Me.pvtSourceId)
            Else : Return ""
            End If
        End Get
        'Set(ByVal type As String)
        '    Me.pvtSourceType = getSourceTypeName(Me.pvtSourceId)
        'End Set
    End Property

    Public Property BranchID() As String
        Get
            Return Me.pvtBranchId
        End Get
        Set(ByVal branchId As String)
            Me.pvtBranchId = branchId
        End Set
    End Property

    Public Property ClientType() As String
        Get
            Return Me.pvtClientType
        End Get
        Set(ByVal type As String)
            Me.pvtClientType = type
        End Set
    End Property

    Public ReadOnly Property ClientID() As String
        Get
            Return Me.firstClient.ID
        End Get
    End Property

    Public Property LoanTerm() As Integer
        Get
            Return Me.pvtLoanTerm
        End Get
        Set(ByVal loanTerm As Integer)
            Me.pvtLoanTerm = loanTerm
        End Set
    End Property

    Public Property InterestRate() As Decimal
        Get
            Return Me.pvtRate
        End Get
        Set(ByVal rate As Decimal)
            Me.pvtRate = rate
        End Set
    End Property

    Public Property LoanStatus() As Integer
        Get
            Return Me.pvtLoanStatus
        End Get
        Set(ByVal status As Integer)
            Me.pvtLoanStatus = status
        End Set
    End Property

    Public Property InstallmentSize() As Double
        Get
            Return Me.pvtInstallSize
        End Get
        Set(ByVal iSize As Double)
            Me.pvtInstallSize = iSize
        End Set
    End Property

    Public Property InterestRest() As Integer
        Get
            Return Me.pvtRest
        End Get
        Set(ByVal value As Integer)
            Me.pvtRest = value
        End Set
    End Property

    Public Property EMIStartDate() As DateTime
        Get
            Return Me.pvtEmiStartDate
        End Get
        Set(ByVal startDate As DateTime)
            Me.pvtEmiStartDate = startDate
        End Set
    End Property

    Public Property ApplicationID() As String
        Get
            Return Me.pvtApplicationId
        End Get
        Set(ByVal appliID As String)
            Me.pvtApplicationId = appliID
        End Set
    End Property

    Public Property MortgageType() As String
        Get
            Return Me.pvtMortgageType
        End Get
        Set(ByVal type As String)
            Me.pvtMortgageType = type
        End Set
    End Property

    Public Property EconomicSectorCode() As String
        Get
            Return Me.pvtEconSecCode
        End Get
        Set(ByVal eSecCode As String)
            Me.pvtEconSecCode = eSecCode
        End Set
    End Property

    Public Overloads Property Client() As Client
        Get
            Return Me.firstClient
        End Get
        Set(ByVal client As Client)
            Me.firstClient = client
        End Set
    End Property

    Public Property SyndicatedLoan() As Boolean
        Get
            Return Me.pvtSyndicated
        End Get
        Set(ByVal syndicated As Boolean)
            Me.pvtSyndicated = syndicated
        End Set
    End Property

    Public ReadOnly Property MySelf() As Loan
        Get
            Return Me.loan
        End Get
    End Property

    Public Property MyProject() As Project
        Get
            Return Me.project
        End Get
        Set(ByVal project As Project)
            Me.project = project
        End Set
    End Property

    Public Property PaymentInterval() As Integer
        Get
            Return Me.pvtPayInterval
        End Get
        Set(ByVal payInterval As Integer)
            Me.pvtPayInterval = payInterval
        End Set
    End Property

    Public Property DisburseAmount() As Double
        Get
            Return Me.pvtDisburseAmount
        End Get
        Set(ByVal amount As Double)
            Me.pvtDisburseAmount = amount
        End Set
    End Property

    Public Function RemainingTerm(ByVal [date] As DateTime) As Integer
        If Me.pvtEmiStartDate.Date > "06/01/1999" Then
            Return Me.pvtLoanTerm - DateDiff(DateInterval.Month, Me.pvtEmiStartDate, [date])
        Else
            Return -1
        End If
    End Function

    Public Function CloseDate() As DateTime
        If Me.pvtEmiStartDate.Date > "06/01/1999" Then
            Return DateAdd(DateInterval.Month, Me.pvtLoanTerm, Me.pvtEmiStartDate)
        Else
            Return CDate("01/01/1900")
        End If
    End Function

End Class

