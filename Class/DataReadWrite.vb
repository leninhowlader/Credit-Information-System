Imports System.Data.Common
Imports System.DBNull
Imports System.Data.SqlClient
Imports System.Data.SqlDbType
'[saveobject, chageobject, deleteobject, retrieveobject]
Public Class DataReadWrite
    'Purpose: All sorts of data access will be controled by this class. In the initial
    'design, the class was not included and later it was incorporated.

    Private Shared databaseObject As PrjDataBase = New PrjDataBase
    'Private Shared chequeList As DataTable
    'Private Shared scheduleList As DataTable
    'Public Overloads Shared Function Insert(ByRef chequeList As List(Of Cheque)) As Boolean
    '    Dim sucRpt As Boolean = False
    '    Dim chqTable As DataTable = New DataTable
    '    chqTable = DataReadWrite.chequeList.Clone

    '    For i As Integer = 0 To chequeList.Count - 1
    '        Dim dtRow As DataRow = chqTable.NewRow
    '        'dtRow.Item("InstallmentNo") = chequeList.Item(i).InstallmentNumber
    '        dtRow.Item("ChequeNo") = chequeList.Item(i).ChequeNumber
    '        dtRow.Item("Amount") = chequeList.Item(i).ChequeAmount
    '        dtRow.Item("Bank") = chequeList.Item(i).Bank
    '        dtRow.Item("Branch") = chequeList.Item(i).Branch
    '        dtRow.Item("Date") = chequeList.Item(i).ChequeDate
    '        'dtRow.Item("Purpose") = chequeList.Item(i).Purpose
    '        dtRow.Item("Remarks") = chequeList.Item(i).Status
    '        dtRow.Item("ReceivedBy") = chequeList.Item(i).ReceivedBy
    '        'dtRow.Item("ReceiveDate") = chequeList.Item(i).ReceivedDate
    '        ' dtRow.Item("DepositBank") = chequeList.Item(i).DepositBank
    '        ' dtRow.Item("StatusCngDate") = chequeList.Item(i).StatusChangeDate
    '        'dtRow.Item("SendDateToBank") = chequeList.Item(i).SendDateToBank
    '        chqTable.Rows.Add(dtRow)
    '    Next

    '    Try
    '        Dim cmdStr As String = "SELECT InstallmentNo, ChequeNo, Amount, Bank, Branch, " _
    '                          & "Date, Purpose, Remarks, ReceivedBy, ReceiveDate, " _
    '                          & "DepositBank, StatusCngDate, SendDateToBank " _
    '                          & "FROM tbl_Cheque where LoanNo = '" & chequeList.Item(0).RefLoan.ID & "'"

    '        DataReadWrite.databaseObject.Connect()
    '        Dim dtAdapter As DbDataAdapter = DataReadWrite.databaseObject.MyDataAdapter(cmdStr, DataReadWrite.databaseObject.MyConnection)
    '        dtAdapter.MissingSchemaAction = MissingSchemaAction.AddWithKey

    '        dtAdapter.Fill(chqTable)


    '        dtAdapter.InsertCommand = DataReadWrite.databaseObject.MyCommand("Insert into tbl_Cheque values('" & chequeList.Item(0).RefLoan.ID & "', @InstallmentNo, " _
    '                                                 & "@ChequeNo, @Amount, @Bank, @Branch, @Date, @Purpose, @Remarks, @ReceivedBy, " _
    '                                                 & "@ReceiveDate, @DepositBank, @StatusCngDate, @SendDateToBank)")

    '        Dim installmentNo As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        installmentNo.SourceVersion = DataRowVersion.Original
    '        installmentNo.ParameterName = "@InstallmentNo"
    '        installmentNo.DbType = DbType.Int32
    '        installmentNo.SourceColumn = "InstallmentNo"
    '        dtAdapter.InsertCommand.Parameters.Add(installmentNo)

    '        Dim chequeNo As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        chequeNo.SourceVersion = DataRowVersion.Original
    '        chequeNo.ParameterName = "@ChequeNo"
    '        chequeNo.DbType = DbType.Double
    '        chequeNo.SourceColumn = "ChequeNo"
    '        dtAdapter.InsertCommand.Parameters.Add(chequeNo)

    '        Dim amount As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        amount.SourceVersion = DataRowVersion.Original
    '        amount.ParameterName = "@Amount"
    '        amount.DbType = DbType.Double
    '        amount.SourceColumn = "Amount"
    '        dtAdapter.InsertCommand.Parameters.Add(amount)

    '        Dim bank As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        bank.SourceVersion = DataRowVersion.Original
    '        bank.ParameterName = "@Bank"
    '        bank.DbType = DbType.DateTime
    '        bank.SourceColumn = "Bank"
    '        dtAdapter.InsertCommand.Parameters.Add(bank)

    '        Dim branch As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        branch.SourceVersion = DataRowVersion.Original
    '        branch.ParameterName = "@Branch"
    '        branch.DbType = DbType.DateTime
    '        branch.SourceColumn = "Branch"
    '        dtAdapter.InsertCommand.Parameters.Add(branch)

    '        Dim chqDate As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        chqDate.SourceVersion = DataRowVersion.Original
    '        chqDate.ParameterName = "@Date"
    '        chqDate.DbType = DbType.DateTime
    '        chqDate.SourceColumn = "Date"
    '        dtAdapter.InsertCommand.Parameters.Add(chqDate)

    '        Dim purpose As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        purpose.SourceVersion = DataRowVersion.Original
    '        purpose.ParameterName = "@Purpose"
    '        purpose.DbType = DbType.DateTime
    '        purpose.SourceColumn = "Purpose"
    '        dtAdapter.InsertCommand.Parameters.Add(purpose)

    '        Dim remarks As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        remarks.SourceVersion = DataRowVersion.Original
    '        remarks.ParameterName = "@Remarks"
    '        remarks.DbType = DbType.DateTime
    '        remarks.SourceColumn = "Remarks"
    '        dtAdapter.InsertCommand.Parameters.Add(remarks)

    '        Dim receivedBy As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        receivedBy.SourceVersion = DataRowVersion.Original
    '        receivedBy.ParameterName = "@ReceivedBy"
    '        receivedBy.DbType = DbType.DateTime
    '        receivedBy.SourceColumn = "ReceivedBy"
    '        dtAdapter.InsertCommand.Parameters.Add(receivedBy)

    '        Dim receiveDate As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        receiveDate.SourceVersion = DataRowVersion.Original
    '        receiveDate.ParameterName = "@ReceiveDate"
    '        receiveDate.DbType = DbType.DateTime
    '        receiveDate.SourceColumn = "ReceiveDate"
    '        dtAdapter.InsertCommand.Parameters.Add(receiveDate)

    '        Dim depositBank As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        depositBank.SourceVersion = DataRowVersion.Original
    '        depositBank.ParameterName = "@DepositBank"
    '        depositBank.DbType = DbType.DateTime
    '        depositBank.SourceColumn = "DepositBank"
    '        dtAdapter.InsertCommand.Parameters.Add(depositBank)

    '        Dim statusCngDate As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        statusCngDate.SourceVersion = DataRowVersion.Original
    '        statusCngDate.ParameterName = "@StatusCngDate"
    '        statusCngDate.DbType = DbType.DateTime
    '        statusCngDate.SourceColumn = "StatusCngDate"
    '        dtAdapter.InsertCommand.Parameters.Add(statusCngDate)

    '        Dim sendDateToBank As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        sendDateToBank.SourceVersion = DataRowVersion.Original
    '        sendDateToBank.ParameterName = "@SendDateToBank"
    '        sendDateToBank.DbType = DbType.DateTime
    '        sendDateToBank.SourceColumn = "SendDateToBank"
    '        dtAdapter.InsertCommand.Parameters.Add(sendDateToBank)

    '        dtAdapter.Update(chqTable)
    '        databaseObject.Close()
    '    Catch ex As Exception

    '    End Try

    '    Return sucRpt
    'End Function

    Public Overloads Shared Function Merge(ByRef listOfSchedule As List(Of Schedule), ByRef loan As Loan) As Int32
        Dim result As Int32 = 0

        Dim list As DataTable = New DataTable()

        Dim column As DataColumn = New DataColumn("InstlNo")
        column.DataType = System.Type.GetType("System.Int32")
        list.Columns.Add(column)

        column = New DataColumn("Purpose")
        column.DataType = System.Type.GetType("System.Int32")
        list.Columns.Add(column)

        column = New DataColumn("Interest")
        column.DataType = System.Type.GetType("System.Decimal")
        list.Columns.Add(column)

        column = New DataColumn("Principal")
        column.DataType = System.Type.GetType("System.Decimal")
        list.Columns.Add(column)

        column = New DataColumn("DueDate")
        column.DataType = System.Type.GetType("System.DateTime")
        list.Columns.Add(column)

        column = New DataColumn("SdlStatus")
        column.DataType = System.Type.GetType("System.String")
        list.Columns.Add(column)

        Dim newrow As DataRow
        For Each schedule As Schedule In listOfSchedule
            If schedule.InstallmentNumber <> 0 Then
                newrow = list.NewRow()
                newrow.Item(0) = schedule.InstallmentNumber
                newrow.Item(1) = schedule.GetPurpose
                newrow.Item(2) = schedule.InterestPart
                newrow.Item(3) = schedule.PrincipalPart
                newrow.Item(4) = schedule.PaymentDueDate.Date
                newrow.Item(5) = schedule.Status
                list.Rows.Add(newrow)
            End If
        Next

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("MergeSchedule")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.CommandTimeout = 10

            cmd.Parameters.AddWithValue("@LoanNo", loan.ID)
            cmd.Parameters(0).SqlDbType = SqlDbType.VarChar
            cmd.Parameters.AddWithValue("@ListOfSchedule", list)
            cmd.Parameters(1).SqlDbType = SqlDbType.Structured

            result = cmd.ExecuteScalar()

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return result
    End Function

    'Public Overloads Shared Function Merge(ByRef scheduleList As ListOfSchedule, ByRef loan As Loan) As Boolean
    '    Dim sucRpt As Boolean = False
    '    Dim ListOfSchedule As DataTable = New DataTable()

    '    Dim column As DataColumn = New DataColumn("InstlNo")
    '    column.DataType = System.Type.GetType("System.Int32")
    '    ListOfSchedule.Columns.Add(column)

    '    column = New DataColumn("Purpose")
    '    column.DataType = System.Type.GetType("System.Int32")
    '    ListOfSchedule.Columns.Add(column)

    '    column = New DataColumn("Interest")
    '    column.DataType = System.Type.GetType("System.Decimal")
    '    ListOfSchedule.Columns.Add(column)

    '    column = New DataColumn("Principal")
    '    column.DataType = System.Type.GetType("System.Decimal")
    '    ListOfSchedule.Columns.Add(column)

    '    column = New DataColumn("DueDate")
    '    column.DataType = System.Type.GetType("System.DateTime")
    '    ListOfSchedule.Columns.Add(column)

    '    column = New DataColumn("SdlStatus")
    '    column.DataType = System.Type.GetType("System.String")
    '    ListOfSchedule.Columns.Add(column)

    '    Dim newrow As DataRow
    '    For Each schedule As Schedule In scheduleList.List
    '        newrow = ListOfSchedule.NewRow()
    '        newrow.Item(0) = schedule.InstallmentNumber
    '        newrow.Item(1) = schedule.Purpose
    '        newrow.Item(2) = schedule.InterestPart
    '        newrow.Item(3) = schedule.PrincipalPart
    '        newrow.Item(4) = schedule.PaymentDueDate.Date
    '        newrow.Item(5) = schedule.Status

    '        ListOfSchedule.Rows.Add(newrow)
    '    Next

    '    Try
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
    '        Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("MergeSchedule")
    '        cmd.CommandType = CommandType.StoredProcedure

    '        cmd.CommandTimeout = 10

    '        cmd.Parameters.AddWithValue("@LoanNo", loan.ID)
    '        cmd.Parameters(0).SqlDbType = SqlDbType.VarChar
    '        cmd.Parameters.AddWithValue("@ListOfSchedule", ListOfSchedule)
    '        cmd.Parameters(1).SqlDbType = SqlDbType.Structured

    '        cmd.ExecuteNonQuery()
    '        sucRpt = True
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    Finally
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return sucRpt
    'End Function

    'Public Overloads Shared Function Merge(ByRef loan As Loan, ByRef listOfCheque As DataTable, ByRef user As User) As Int32
    '    Dim result As Int32 = -1
    '    Try
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
    '        Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("MergeCheque")
    '        cmd.CommandType = CommandType.StoredProcedure

    '        cmd.Parameters.AddWithValue("@LoanNo", loan.ID)
    '        cmd.Parameters(0).SqlDbType = VarChar
    '        cmd.Parameters.AddWithValue("@ListOfCheque", listOfCheque)
    '        cmd.Parameters(1).SqlDbType = Structured
    '        cmd.Parameters.AddWithValue("@UserId", user.UserId)
    '        cmd.Parameters(2).SqlDbType = VarChar

    '        result = cmd.ExecuteScalar()
    '    Catch ex As Exception
    '        MsgBox(ex.Message, MsgBoxStyle.Information, "Data Read/Write")
    '    Finally
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return result
    'End Function
    'Public Overloads Shared Function Insert(ByRef scheduleList As ListOfSchedule) As Boolean
    '    Dim sucRpt As Boolean = True
    '    Dim scheduleTable As DataTable = New DataTable

    '    Try
    '        Dim cmdStr As String = "Select InstallmentNo, InterestPart, PrincipalPart," _
    '                                & " DueDate, Status from tbl_PaymentSchedule Where (1 = 2)"

    '        db.Connect()
    '        Dim dtAdapter As DbDataAdapter = db.MyDataAdapter(cmdStr, db.MyConnection)
    '        dtAdapter.MissingSchemaAction = MissingSchemaAction.AddWithKey
    '        dtAdapter.Fill(scheduleTable)

    '        dtAdapter.InsertCommand = DataReadWrite.databaseObject.MyCommand("Insert into tbl_PaymentSchedule Values('" & scheduleList.Item(0).RefLoan.ID _
    '                                                          & "', @InstallmentNo, @InterestPart, @PrincipalPart, @DueDate, 'Not Due')")
    '        Dim paramInstNo As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        paramInstNo.SourceVersion = DataRowVersion.Original
    '        paramInstNo.ParameterName = "@InstallmentNo"
    '        paramInstNo.DbType = DbType.Int32
    '        paramInstNo.SourceColumn = "InstallmentNo"
    '        dtAdapter.InsertCommand.Parameters.Add(paramInstNo)

    '        Dim paramInterest As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        paramInterest.SourceVersion = DataRowVersion.Original
    '        paramInterest.ParameterName = "@InterestPart"
    '        paramInterest.DbType = DbType.Double
    '        paramInterest.SourceColumn = "InterestPart"
    '        dtAdapter.InsertCommand.Parameters.Add(paramInterest)

    '        Dim paramPrinciple As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        paramPrinciple.SourceVersion = DataRowVersion.Original
    '        paramPrinciple.ParameterName = "@PrincipalPart"
    '        paramPrinciple.DbType = DbType.Double
    '        paramPrinciple.SourceColumn = "PrincipalPart"
    '        dtAdapter.InsertCommand.Parameters.Add(paramPrinciple)

    '        Dim paramDueDate As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        paramDueDate.SourceVersion = DataRowVersion.Original
    '        paramDueDate.ParameterName = "@DueDate"
    '        paramDueDate.DbType = DbType.DateTime
    '        paramDueDate.SourceColumn = "DueDate"
    '        dtAdapter.InsertCommand.Parameters.Add(paramDueDate)

    '        For i As Integer = 0 To scheduleList.Count - 1
    '            Dim dtRow As DataRow = scheduleTable.NewRow
    '            dtRow.Item("InstallmentNo") = scheduleList.Item(i).InstallmentNumber
    '            dtRow.Item("InterestPart") = scheduleList.Item(i).InterestPart
    '            dtRow.Item("PrincipalPart") = scheduleList.Item(i).PrincipalPart
    '            dtRow.Item("DueDate") = scheduleList.Item(i).PaymentDueDate
    '            dtRow.Item("Status") = scheduleList.Item(i).Status
    '            scheduleTable.Rows.Add(dtRow)
    '        Next

    '        dtAdapter.Update(scheduleTable)

    '    Catch ex As Exception
    '        sucRpt = False
    '        MsgBox(ex.Message)
    '    Finally
    '        DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return sucRpt
    'End Function
    'Public Overloads Shared Function Insert(ByRef schedule As Schedule) As Boolean
    '    Dim sucRpt As Boolean = True

    '    Try
    '        Dim cmdStr As String = "Insert into (LoanNo, InstallmentNo, InterestPart, PrincipalPart, DueDate, Status) " _
    '                                & "values ('" & schedule.RefLoan.ID & "', '" & schedule.InstallmentNumber & "', '" _
    '                                & schedule.InterestPart & "', '" & schedule.PrincipalPart & "', '" & schedule.PaymentDueDate & "', '" _
    '                                & schedule.Status & "')"

    '        DataReadWrite.databaseObject.Connect()
    '        DataReadWrite.databaseObject.MyCommand(cmdStr).ExecuteNonQuery()

    '    Catch ex As Exception
    '        sucRpt = False
    '        MsgBox(ex.Message)
    '    Finally
    '        DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return sucRpt
    'End Function
    ''' <summary>
    ''' This function will construct loan object.
    ''' </summary>
    ''' <param name="loan"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Overloads Shared Function Assemble(ByRef loan As Loan) As Boolean
        Dim rpt As Boolean = True

        If loan.ID = "" Then
            rpt = False
        Else
            Try
                Dim loanData As DataTable = New DataTable()

                If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
                loanData.Load(DataReadWrite.databaseObject.MyCommand("Select * From dbo.LoanGeneralInformation('" & loan.ID & "')").ExecuteReader)

                If loanData.Rows.Count = 1 Then
                    loan.ProductID = loanData.Rows(0).Item("ProductId")
                    loan.LoanPurpose = loanData.Rows(0).Item("LoanPurpose")
                    loan.ApprovalAuthority = loanData.Rows(0).Item("ApprovalAuthority")
                    loan.MeetingNumber = loanData.Rows(0).Item("MeetingNo")
                    loan.CounselorID = loanData.Rows(0).Item("CounselorId")
                    loan.SourceID = loanData.Rows(0).Item("SourceId")
                    loan.BranchID = loanData.Rows(0).Item("BranchId")
                    loan.ClientType = loanData.Rows(0).Item("ClientType")
                    Dim client As Client
                    If loan.ClientType = "C" Then
                        client = New Company(loanData.Rows(0).Item("ClientId"))
                        loan.Client = client
                    ElseIf loan.ClientType = "P" Then
                        client = New Person(loanData.Rows(0).Item("ClientId"))
                        loan.Client = client
                    End If
                    loan.LoanTerm = loanData.Rows(0).Item("LoanTerm")
                    loan.InterestRate = loanData.Rows(0).Item("InterestRate")
                    loan.LoanStatus = loanData.Rows(0).Item("LoanStatus")
                    loan.InterestRest = loanData.Rows(0).Item("InterestRest")
                    loan.ApplicationID = loanData.Rows(0).Item("AppliId")
                    loan.EconomicSectorCode = loanData.Rows(0).Item("ESectorCode")
                    loan.InstallmentSize = loanData.Rows(0).Item("InstallmentSize")
                    loan.PaymentInterval = loanData.Rows(0).Item("PayInterval")
                    loan.EMIStartDate = loanData.Rows(0).Item("EmiStartDate")
                    loan.MortgageType = loanData.Rows(0).Item("MortgageType")
                Else
                    rpt = False
                    'Return rpt
                    Exit Function
                End If

                loanData = New DataTable()
                If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
                loanData.Load(DataReadWrite.databaseObject.MyCommand("Select * From dbo.LoanSanctionAmount('" & loan.ID & "');").ExecuteReader)
                If loanData.Rows.Count = 1 Then
                    loan.SanctionAmount = loanData.Rows(0).Item("Amount")
                    loan.SanctionDate = loanData.Rows(0).Item("SanctionDate")
                End If

                loanData = New DataTable()
                If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
                loanData.Load(DataReadWrite.databaseObject.MyCommand("Select * From dbo.LoanAlleyList('" & loan.ID & "')").ExecuteReader)
                If loanData.Rows.Count > 0 Then
                    For Each row As DataRow In loanData.Rows
                        Dim allyId As String = row.Item("AllyId")
                        Dim isCompany As Boolean = row.Item("IsCompany")
                        Dim role As String = row.Item("Role")
                        Dim ally As ClientAlly = New ClientAlly(allyId, isCompany, role, loan)
                        If role = "C" Then
                            loan.Coborrower.Add(ally)
                        ElseIf role = "G" Then
                            loan.Guarantor.Add(ally)
                        End If
                    Next
                End If

                loanData = New DataTable()
                If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
                loanData.Load(DataReadWrite.databaseObject.MyCommand("Select * From dbo.LoanSecurityList('" & loan.ID & "')").ExecuteReader)
                If loanData.Rows.Count > 0 Then
                    For Each row As DataRow In loanData.Rows
                        Dim slno As Integer = row.Item("SlNo")
                        Dim type As Integer = row.Item("Type")
                        Dim value As Decimal = row.Item("Value")
                        Dim description As String = row.Item("Description")
                        Dim security As LoanSecurity = New LoanSecurity(loan, slno, type, value, description)
                        loan.Security.Add(security)
                    Next
                End If

                loanData = New DataTable()
                If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
                loanData.Load(DataReadWrite.databaseObject.MyCommand("Select * From dbo.LoanProjectInformation('" & loan.ID & "')").ExecuteReader)

                If loanData.Rows.Count > 0 Then
                    For Each row As DataRow In loanData.Rows
                        Dim developerName As String = row.Item("DeveloperName")
                        Dim projectName As String = row.Item("ProjectName")
                        Dim project As Project = New Project(loan, developerName, projectName)
                        loan.MyProject = project
                    Next
                End If
                loan.DisburseAmount = DataReadWrite.databaseObject.MyCommand("Select dbo.DisburseAmount('" & loan.ID & "')").ExecuteScalar
            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
            End Try
        End If
        Return True
    End Function

    Public Overloads Shared Function Modify(ByRef loan As Loan) As Boolean
        Dim rpt As Boolean = False
        If loan.ClientType = "" Or loan.ClientID = "" Or loan.SanctionAmount = -1 _
            Or loan.SanctionDate = Nothing Or loan.ProductID = "" Or loan.BranchID = -1 _
            Or loan.LoanPurpose = -1 Or loan.LoanTerm = -1 Or loan.InterestRate = -1 _
            Or loan.LoanStatus = -1 Or loan.InterestRest = -1 Then
            rpt = False

            MsgBox("Insufficient data! The loan cann't be saved!", MsgBoxStyle.Information, "Save Loan")
        Else
            Try
                Dim allyList As DataTable = New DataTable()
                Dim column As DataColumn = New DataColumn("AllyId")
                column.DataType = System.Type.GetType("System.String")
                allyList.Columns.Add(column)

                column = New DataColumn("Role")
                column.DataType = System.Type.GetType("System.String")
                allyList.Columns.Add(column)

                column = New DataColumn("IsCompany")
                column.DataType = System.Type.GetType("System.Boolean")
                allyList.Columns.Add(column)

                For Each ally As ClientAlly In loan.Coborrower
                    Dim row As DataRow = allyList.NewRow()
                    row.Item(0) = ally.MySelf.ID
                    row.Item(1) = ally.Role
                    row.Item(2) = ally.IsCompany
                    allyList.Rows.Add(row)
                Next

                For Each ally As ClientAlly In loan.Guarantor
                    Dim row As DataRow = allyList.NewRow()
                    row.Item(0) = ally.MySelf.ID
                    row.Item(1) = ally.Role
                    row.Item(2) = ally.IsCompany
                    allyList.Rows.Add(row)
                Next

                Dim securityList As DataTable = New DataTable()
                column = New DataColumn("Serial")
                column.DataType = System.Type.GetType("System.Int32")
                securityList.Columns.Add(column)

                column = New DataColumn("Type")
                column.DataType = System.Type.GetType("System.Int32")
                securityList.Columns.Add(column)

                column = New DataColumn("Value")
                column.DataType = System.Type.GetType("System.Decimal")
                securityList.Columns.Add(column)

                column = New DataColumn("Desc")
                column.DataType = System.Type.GetType("System.String")
                securityList.Columns.Add(column)

                For Each security As LoanSecurity In loan.Security
                    Dim row As DataRow = securityList.NewRow()
                    row.Item(0) = security.SerialNo
                    row.Item(1) = security.Type
                    row.Item(2) = security.Value
                    row.Item(3) = security.Description
                    securityList.Rows.Add(row)
                Next

                If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
                Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("ModifyLoan")
                cmd.CommandType = CommandType.StoredProcedure

                cmd.Parameters.AddWithValue("@LoanNo", loan.ID)
                cmd.Parameters(0).SqlDbType = VarChar
                cmd.Parameters.AddWithValue("@ClientType", loan.ClientType)
                cmd.Parameters(1).SqlDbType = VarChar
                cmd.Parameters.AddWithValue("@ClientID", loan.ClientID)
                cmd.Parameters(2).SqlDbType = VarChar
                cmd.Parameters.AddWithValue("@BranchID", loan.BranchID)
                cmd.Parameters(3).SqlDbType = Int
                cmd.Parameters.AddWithValue("@SanctionDate", loan.SanctionDate)
                cmd.Parameters(4).SqlDbType = DateTime
                cmd.Parameters.AddWithValue("@InterestRate", loan.InterestRate)
                cmd.Parameters(5).SqlDbType = [Decimal]
                cmd.Parameters.AddWithValue("@LoanTerm", loan.LoanTerm)
                cmd.Parameters(6).SqlDbType = Int
                cmd.Parameters.AddWithValue("@InterestRest", loan.InterestRest)
                cmd.Parameters(7).SqlDbType = Int
                cmd.Parameters.AddWithValue("@SanctionAmount", loan.SanctionAmount)
                cmd.Parameters(8).SqlDbType = Money
                cmd.Parameters.AddWithValue("@Syndicated", loan.SyndicatedLoan)
                cmd.Parameters(9).SqlDbType = Bit
                cmd.Parameters.AddWithValue("@ProductID", loan.ProductID)
                cmd.Parameters(10).SqlDbType = VarChar
                cmd.Parameters.AddWithValue("@LoanPurpose", loan.LoanPurpose)
                cmd.Parameters(11).SqlDbType = Int
                cmd.Parameters.AddWithValue("@ESectorCode", loan.EconomicSectorCode)
                cmd.Parameters(12).SqlDbType = VarChar
                cmd.Parameters.AddWithValue("@ApprovalAuthority", loan.ApprovalAuthority)
                cmd.Parameters(13).SqlDbType = VarChar
                cmd.Parameters.AddWithValue("@MeetingNo", loan.MeetingNumber)
                cmd.Parameters(14).SqlDbType = Int
                cmd.Parameters.AddWithValue("@CounselorID", loan.CounselorID)
                cmd.Parameters(15).SqlDbType = VarChar
                cmd.Parameters.AddWithValue("@SourceID", loan.SourceID)
                cmd.Parameters(16).SqlDbType = VarChar
                cmd.Parameters.AddWithValue("@SourceType", loan.SourceType)
                cmd.Parameters(17).SqlDbType = VarChar
                cmd.Parameters.AddWithValue("@SourceName", loan.SourceName)
                cmd.Parameters(18).SqlDbType = VarChar
                cmd.Parameters.AddWithValue("@LoanStatus", loan.LoanStatus)
                cmd.Parameters(19).SqlDbType = Int
                cmd.Parameters.AddWithValue("@AppliID", loan.ApplicationID)
                cmd.Parameters(20).SqlDbType = VarChar
                cmd.Parameters.AddWithValue("@AllyList", allyList)
                cmd.Parameters(21).SqlDbType = Structured
                cmd.Parameters.AddWithValue("@SecurityList", securityList)
                cmd.Parameters(22).SqlDbType = Structured
                cmd.Parameters.AddWithValue("@DeveloperName", loan.MyProject.DeveloperName)
                cmd.Parameters(23).SqlDbType = VarChar
                cmd.Parameters.AddWithValue("@ProjectName", loan.MyProject.ProjectName)
                cmd.Parameters(24).SqlDbType = VarChar

                rpt = cmd.ExecuteScalar()
            Catch ex As Exception
                rpt = False
                MsgBox(ex.Message, MsgBoxStyle.Critical, "Save Loan")
            Finally
                If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
            End Try

        End If
        Return rpt

        Return True
    End Function

    Public Overloads Shared Function Add(ByRef loan As Loan) As Boolean
        Dim rpt As Boolean = True
        If loan.ClientType = "" Or loan.ClientID = "" Or loan.SanctionAmount = -1 _
            Or loan.SanctionDate = Nothing Or loan.ProductID = "" Or loan.BranchID = -1 _
            Or loan.LoanPurpose = -1 Or loan.LoanTerm = -1 Or loan.InterestRate = -1 _
            Or loan.LoanStatus = -1 Or loan.InterestRest = -1 Then
            rpt = False
            MsgBox("Insufficient data! The loan cann't be saved!", MsgBoxStyle.Information, "Save Loan")
        Else
            Try
                Dim allyList As DataTable = New DataTable()
                Dim column As DataColumn = New DataColumn("AllyId")
                column.DataType = System.Type.GetType("System.String")
                allyList.Columns.Add(column)

                column = New DataColumn("Role")
                column.DataType = System.Type.GetType("System.String")
                allyList.Columns.Add(column)

                column = New DataColumn("IsCompany")
                column.DataType = System.Type.GetType("System.Boolean")
                allyList.Columns.Add(column)

                For Each ally As ClientAlly In loan.Coborrower
                    Dim row As DataRow = allyList.NewRow()
                    row.Item(0) = ally.MySelf.ID
                    row.Item(1) = ally.Role
                    row.Item(2) = ally.IsCompany
                    allyList.Rows.Add(row)
                Next

                For Each ally As ClientAlly In loan.Guarantor
                    Dim row As DataRow = allyList.NewRow()
                    row.Item(0) = ally.MySelf.ID
                    row.Item(1) = ally.Role
                    row.Item(2) = ally.IsCompany
                    allyList.Rows.Add(row)
                Next

                Dim securityList As DataTable = New DataTable()
                column = New DataColumn("Serial")
                column.DataType = System.Type.GetType("System.Int32")
                securityList.Columns.Add(column)

                column = New DataColumn("Type")
                column.DataType = System.Type.GetType("System.Int32")
                securityList.Columns.Add(column)

                column = New DataColumn("Value")
                column.DataType = System.Type.GetType("System.Decimal")
                securityList.Columns.Add(column)

                column = New DataColumn("Desc")
                column.DataType = System.Type.GetType("System.String")
                securityList.Columns.Add(column)

                For Each security As LoanSecurity In loan.Security
                    Dim row As DataRow = securityList.NewRow()
                    row.Item(0) = security.SerialNo
                    row.Item(1) = security.Type
                    row.Item(2) = security.Value
                    row.Item(3) = security.Description
                    securityList.Rows.Add(row)
                Next

                If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
                Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("AddLoan")
                cmd.CommandType = CommandType.StoredProcedure

                cmd.Parameters.AddWithValue("@ClientType", loan.ClientType)
                cmd.Parameters(0).SqlDbType = VarChar
                cmd.Parameters.AddWithValue("@ClientID", loan.ClientID)
                cmd.Parameters(1).SqlDbType = VarChar
                cmd.Parameters.AddWithValue("@BranchID", loan.BranchID)
                cmd.Parameters(2).SqlDbType = Int
                cmd.Parameters.AddWithValue("@SanctionDate", loan.SanctionDate)
                cmd.Parameters(3).SqlDbType = DateTime
                cmd.Parameters.AddWithValue("@InterestRate", loan.InterestRate)
                cmd.Parameters(4).SqlDbType = [Decimal]
                cmd.Parameters.AddWithValue("@LoanTerm", loan.LoanTerm)
                cmd.Parameters(5).SqlDbType = Int
                cmd.Parameters.AddWithValue("@InterestRest", loan.InterestRest)
                cmd.Parameters(6).SqlDbType = Int
                cmd.Parameters.AddWithValue("@SanctionAmount", loan.SanctionAmount)
                cmd.Parameters(7).SqlDbType = Money
                cmd.Parameters.AddWithValue("@Syndicated", loan.SyndicatedLoan)
                cmd.Parameters(8).SqlDbType = Bit
                cmd.Parameters.AddWithValue("@ProductID", loan.ProductID)
                cmd.Parameters(9).SqlDbType = VarChar
                cmd.Parameters.AddWithValue("@LoanPurpose", loan.LoanPurpose)
                cmd.Parameters(10).SqlDbType = Int
                cmd.Parameters.AddWithValue("@ESectorCode", loan.EconomicSectorCode)
                cmd.Parameters(11).SqlDbType = VarChar
                cmd.Parameters.AddWithValue("@ApprovalAuthority", loan.ApprovalAuthority)
                cmd.Parameters(12).SqlDbType = VarChar
                cmd.Parameters.AddWithValue("@MeetingNo", loan.MeetingNumber)
                cmd.Parameters(13).SqlDbType = Int
                cmd.Parameters.AddWithValue("@CounselorID", loan.CounselorID)
                cmd.Parameters(14).SqlDbType = VarChar
                cmd.Parameters.AddWithValue("@SourceID", loan.SourceID)
                cmd.Parameters(15).SqlDbType = VarChar
                cmd.Parameters.AddWithValue("@SourceType", loan.SourceType)
                cmd.Parameters(16).SqlDbType = VarChar
                cmd.Parameters.AddWithValue("@SourceName", loan.SourceName)
                cmd.Parameters(17).SqlDbType = VarChar
                cmd.Parameters.AddWithValue("@LoanStatus", loan.LoanStatus)
                cmd.Parameters(18).SqlDbType = Int
                cmd.Parameters.AddWithValue("@AppliID", loan.ApplicationID)
                cmd.Parameters(19).SqlDbType = VarChar
                cmd.Parameters.AddWithValue("@AllyList", allyList)
                cmd.Parameters(20).SqlDbType = Structured
                cmd.Parameters.AddWithValue("@SecurityList", securityList)
                cmd.Parameters(21).SqlDbType = Structured
                cmd.Parameters.AddWithValue("@DeveloperName", loan.MyProject.DeveloperName)
                cmd.Parameters(22).SqlDbType = VarChar
                cmd.Parameters.AddWithValue("@ProjectName", loan.MyProject.ProjectName)
                cmd.Parameters(23).SqlDbType = VarChar

                loan.ID = CStr(cmd.ExecuteScalar)
            Catch ex As Exception
                rpt = False
                MsgBox(ex.Message, MsgBoxStyle.Critical, "Save Loan")
            Finally
                If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
            End Try

        End If
        Return rpt
    End Function

    'Public Overloads Shared Function Remove(ByRef loan As Loan) As Boolean
    '    MsgBox("No one is granted to delete a loan!")

    '    Return True
    'End Function

    'Public Overloads Shared Function Existance(ByRef loan As Loan) As Boolean
    '    Dim rpt As Boolean = False
    '    Try
    '        Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DM01LN01002.ENC")
    '        Dim cipherText = fileReader.ReadToEnd
    '        fileReader.Close()

    '        Dim wrapper As New Encryption(My.Application.StringType)
    '        Dim cmdStr As String = wrapper.DecryptData(cipherText)
    '        cmdStr = cmdStr.Replace("BV_LoanNo", loan.ID)

    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
    '        Dim recCount As Integer = DataReadWrite.databaseObject.MyCommand(cmdStr).ExecuteScalar()
    '        If recCount > 0 Then rpt = True
    '    Catch ex As Exception
    '        rpt = False
    '        MsgBox(ex.Message, MsgBoxStyle.Critical, "Existance")
    '    Finally
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return rpt
    'End Function


    'Public Overloads Shared Function Update(ByRef chequeList As List(Of Cheque)) As Boolean

    'End Function

    'Public Overloads Shared Function Delete(ByRef cheque As Cheque) As Boolean

    'End Function

    'Public Overloads Shared Function Delete(ByRef chequeList As List(Of Cheque)) As Boolean

    'End Function

    'Public Overloads Shared Function BuildObjects(ByRef cheque As Cheque, ByRef loan As Loan, ByVal InstalNo As Integer) As Boolean
    '    Dim sucRpt As Boolean = True
    '    Dim chqTable As DataTable = New DataTable
    '    chqTable = DataReadWrite.chequeList.Clone

    '    Try
    '        DataReadWrite.databaseObject.Connect()
    '        Dim commandString As String = "Select ChequeNo, Amount, Bank, Branch, Date, Purpose, " _
    '                                        & "Remarks, ReceivedBy, ReceiveDate, DepositBank, StatusCngDate, " _
    '                                        & "SendDateToBank From tbl_Cheque values Where LoanNo = '" & loan.ID _
    '                                        & "' and InstallmentNo = '" & InstalNo & "'"
    '        Dim cmd As DbCommand = DataReadWrite.databaseObject.MyCommand(commandString)
    '        chqTable.Load(cmd.ExecuteReader)

    '        For i As Integer = 0 To chqTable.Rows.Count - 1
    '            'cheque.InstallmentNumber = chqTable.Rows(0).Item("InstallmentNo")
    '            cheque.ChequeNumber = chqTable.Rows(0).Item("ChequeNo")
    '            cheque.ChequeAmount = chqTable.Rows(0).Item("Amount")
    '            cheque.Bank = chqTable.Rows(0).Item("Bank")
    '            cheque.Branch = chqTable.Rows(0).Item("Branch")
    '            cheque.ChequeDate = chqTable.Rows(0).Item("Date")
    '            'cheque.Purpose = chqTable.Rows(0).Item("Purpose")
    '            'cheque.Status = chqTable.Rows(0).Item("Remarks")
    '            cheque.ReceivedBy = chqTable.Rows(0).Item("ReceivedBy")
    '            'cheque.ReceivedDate = chqTable.Rows(0).Item("ReceiveDate")
    '            'cheque.DepositBank = chqTable.Rows(0).Item("DepositBank")
    '            'cheque.StatusChangeDate = chqTable.Rows(0).Item("StatusCngDate")
    '            'cheque.SendDateToBank = chqTable.Rows(0).Item("SendDateToBank")
    '        Next
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    Finally
    '        DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return sucRpt
    'End Function

    'Public Overloads Shared Function BuildObjects(ByRef schedule As Schedule, ByRef loan As Loan, ByVal installNumber As Integer) As Boolean
    '    Dim sucRpt As Boolean = True
    '    Dim scheduleTable As DataTable = New DataTable
    '    'scheduleTable = DataManipulation.scheduleList.Clone

    '    Try
    '        Dim commandSting As String = "Select LoanNo, InstallmentNo, InterestPart, PrincipalPart, DueDate, Status " _
    '                                        & "From tbl_PaymentSchedule Where LoanNo = '" & loan.ID & "' and InstallmentNo = '" _
    '                                        & installNumber & "'"
    '        DataReadWrite.databaseObject.Connect()
    '        scheduleTable.Load(DataReadWrite.databaseObject.MyCommand(commandSting).ExecuteReader)

    '    Catch ex As Exception
    '        sucRpt = False
    '        MsgBox(ex.Message)
    '    Finally
    '        DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return sucRpt
    'End Function

    Public Overloads Shared Function Assemble(ByRef listOfSchedule As List(Of Schedule), ByRef loan As Loan) As Int32
        Dim result As Int32 = -1

        Dim list As DataTable = New DataTable()
        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            list.Load(DataReadWrite.databaseObject.MyCommand("Select * From dbo.PaymentScheduleList('" & loan.ID & "')").ExecuteReader)

            For Each row As DataRow In list.Rows
                Dim schedule As Schedule = New Schedule
                schedule.ScheduleId = row.Item("ScheduleId")
                schedule.SetPurpose = row.Item("Purpose")
                schedule.InstallmentNumber = row.Item("InstlNo")
                schedule.PrincipalPart = row.Item("PrincipalPart")
                schedule.InterestPart = row.Item("InterestPart")
                'schedule.InstallmentSize = schedule.PrincipalPart + schedule.InterestPart
                schedule.PaymentDueDate = row.Item("DueDate")
                schedule.Outstanding = row.Item("Outstanding")
                schedule.SetStatus = row.Item("Status")
                schedule.ChequeId = row.Item("ChequeId")
                listOfSchedule.Add(schedule)
            Next

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return result
    End Function

    Public Overloads Shared Function AssembleAllSchedule(ByRef listOfSchedule As List(Of Schedule), ByRef loan As Loan) As Int32
        Dim result As Int32 = -1

        Dim list As DataTable = New DataTable()
        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            list.Load(DataReadWrite.databaseObject.MyCommand("Select * From dbo.AllScheduleList('" & loan.ID & "') Order by DueDate;").ExecuteReader)

            For Each row As DataRow In list.Rows
                Dim schedule As Schedule = New Schedule
                schedule.ScheduleId = row.Item("ScheduleId")
                schedule.SetPurpose = row.Item("Purpose")
                schedule.InstallmentNumber = row.Item("InstlNo")
                schedule.PrincipalPart = row.Item("PrincipalPart")
                schedule.InterestPart = row.Item("InterestPart")
                'schedule.InstallmentSize = schedule.PrincipalPart + schedule.InterestPart
                schedule.PaymentDueDate = row.Item("DueDate")
                'schedule.Outstanding = row.Item("Outstanding")
                schedule.SetStatus = row.Item("Status")
                schedule.ChequeId = row.Item("ChequeId")
                listOfSchedule.Add(schedule)
            Next

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return result
    End Function

    'Public Overloads Shared Function Assemble(ByRef scheduleList As ListOfSchedule, ByRef loan As Loan) As Boolean

    '    Dim sucRpt As Boolean = True, queryText As String = ""
    '    Dim schedule As Schedule
    '    Dim scheduleTable As DataTable = New DataTable

    '    scheduleList.Clear()

    '    Try
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
    '        scheduleTable.Load(DataReadWrite.databaseObject.MyCommand("Select * From dbo.PaymentScheduleList('" & loan.ID & "')").ExecuteReader)

    '        For i As Integer = 0 To scheduleTable.Rows.Count - 1
    '            schedule = New Schedule(loan)
    '            schedule.InstallmentNumber = scheduleTable.Rows(i).Item("InstlNo")
    '            schedule.PrincipalPart = scheduleTable.Rows(i).Item("PrincipalPart")
    '            schedule.InterestPart = scheduleTable.Rows(i).Item("InterestPart")
    '            'schedule.InstallmentSize = schedule.PrincipalPart + schedule.InterestPart
    '            schedule.PaymentDueDate = scheduleTable.Rows(i).Item("DueDate")
    '            schedule.Outstanding = scheduleTable.Rows(i).Item("Outstanding")
    '            schedule.SetStatus = scheduleTable.Rows(i).Item("Status")
    '            scheduleList.Add(schedule)
    '        Next

    '    Catch ex As Exception
    '        sucRpt = False
    '        MsgBox(ex.Message)
    '    Finally
    '        DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return sucRpt
    'End Function

    Public Overloads Shared Function Assemble(ByRef scheduleList As DataTable, ByRef loan As Loan) As Boolean
        Dim rslt As Boolean = True
        Try
            Dim commandString As String = "Select A.InstlNo, B.Purpose, A.DueDate, A.PrincipalPart + InterestPart Amount, " _
                                            & "C.[Status], A.ScheduleId From dbo.PaymentScheduleList('" & loan.ID _
                                            & "') A Join dmn_ChequePurpose B on A.Purpose = B.Code " _
                                            & "Join dmn_ScheduleStatus C on A.[Status] = C.Code " _
                                            & "Order by A.DueDate;"

            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            scheduleList.Load(DataReadWrite.databaseObject.MyCommand(commandString).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Function - Assemble (Schedule List)")
            rslt = False
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return rslt
    End Function

    'Public Overloads Shared Function ToDataTable(ByRef chequeList As List(Of Cheque)) As DataTable
    '    Dim chqTable As DataTable = New DataTable
    '    chqTable = DataManip.chequeList.Clone

    '    Dim dtRow As DataRow
    '    For i As Integer = 0 To chequeList.Count - 1
    '        dtRow = chqTable.NewRow()
    '        dtRow.Item("InstallmentNo") = chequeList.Item(i).InstallmentNumber
    '        dtRow.Item("ChequeNo") = chequeList.Item(i).ChequeNumber
    '        dtRow.Item("Amount") = chequeList.Item(i).ChequeAmount
    '        dtRow.Item("Bank") = chequeList.Item(i).Bank
    '        dtRow.Item("Branch") = chequeList.Item(i).Branch
    '        dtRow.Item("Date") = chequeList.Item(i).ChequeDate
    '        dtRow.Item("Purpose") = chequeList.Item(i).Purpose
    '        dtRow.Item("Remarks") = chequeList.Item(i).Status
    '        dtRow.Item("ReceivedBy") = chequeList.Item(i).ChequeReceivedBy
    '        dtRow.Item("ReceiveDate") = chequeList.Item(i).ReceivedDate
    '        dtRow.Item("DepositBank") = chequeList.Item(i).DepositBank
    '        dtRow.Item("StatusCngDate") = chequeList.Item(i).StatusChangeDate
    '        dtRow.Item("SendDateToBank") = chequeList.Item(i).SendDateToBank
    '        chqTable.Rows.Add(dtRow)
    '    Next

    '    Return chqTable
    'End Function

    'Public Overloads Shared Function ToDataTable(ByRef scheduleList As List(Of Schedule)) As DataTable
    '    Dim schTable As DataTable = New DataTable
    '    'schTable = DataManipulation.scheduleList.Clone

    '    Dim dtRow As DataRow
    '    For i As Integer = 0 To scheduleList.Count - 1
    '        dtRow = schTable.NewRow()
    '        dtRow.Item("InstallmentNo") = scheduleList.Item(i).InstallmentNumber
    '        dtRow.Item("InterestPart") = scheduleList.Item(i).InterestPart
    '        dtRow.Item("PrincipalPart") = scheduleList.Item(i).PrincipalPart
    '        dtRow.Item("DueDate") = scheduleList.Item(i).PaymentDueDate
    '        dtRow.Item("Status") = scheduleList.Item(i).Status
    '        schTable.Rows.Add(dtRow)
    '    Next

    '    Return schTable
    'End Function

    'Public Shared Function ReorganizeOverdueList(ByVal processDate As DateTime, ByRef user As User) As Boolean
    '    Dim rpt As Boolean = True

    '    Try
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
    '        Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("OrganizeOverdueRecord")
    '        cmd.CommandType = CommandType.StoredProcedure

    '        cmd.Parameters.AddWithValue("@ProcessDate", processDate)
    '        cmd.Parameters(0).SqlDbType = DateTime

    '        cmd.Parameters.AddWithValue("@UserId", user.UserId)
    '        cmd.Parameters(1).SqlDbType = VarChar

    '        cmd.ExecuteNonQuery()
    '    Catch ex As Exception
    '        rpt = False
    '        MsgBox(ex.Message, MsgBoxStyle.Information, "Overdue List")
    '    Finally
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return rpt
    'End Function
    'Public Shared Function IsOverdueGenerated(ByVal year As Integer, ByVal month As Integer) As Boolean
    '    Dim rslt As Boolean = False
    '    Try
    '        'Dim fileReader As System.IO.StreamReader
    '        'fileReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DM01R701001.ENC")
    '        'Dim cipherText As String = fileReader.ReadToEnd
    '        'fileReader.Close()

    '        'Dim wrapper As New Encryption(My.Application.StringType)
    '        'Dim queryText As String = "Select * From tbl"
    '        'queryText = queryText.Replace("@Month", month)
    '        'queryText = queryText.Replace("@Year", year)
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
    '        If DataReadWrite.databaseObject.MyCommand(queryText).ExecuteScalar > 0 Then
    '            rslt = True
    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message, MsgBoxStyle.Information, "Is Overdue Generated?")
    '    Finally
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return rslt
    'End Function

    'Public Overloads Shared Function TotalOverdueNumber() As Integer

    'End Function

    'Public Overloads Shared Function TotalOverdueNumber(ByVal year As Integer) As Integer

    'End Function

    'Public Overloads Shared Function TotalOverdueNumber(ByVal year As Integer, ByVal month As Integer) As Integer

    'End Function

    'Public Overloads Shared Function ScalarValue(ByVal commandString As String)
    '    Dim command As System.Data.Common.DbCommand

    '    Try
    '        DataReadWrite.databaseObject.Connect()
    '        command = DataReadWrite.databaseObject.MyCommand(commandString)
    '        Return command.ExecuteScalar
    '    Catch ex As Exception
    '        Return 0
    '    Finally
    '        DataReadWrite.databaseObject.Close()
    '    End Try
    'End Function

    'Public Shared Function ExistanceOfInstallNumber(ByVal installNumber As Integer, ByVal loan As Loan) As Boolean
    '    Dim rpt As Boolean = True
    '    Dim count As Integer = 0
    '    Try
    '        Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DM01F401002.ENC")
    '        Dim cipherText = fileReader.ReadToEnd
    '        fileReader.Close()

    '        Dim wrapper As New Encryption(My.Application.StringType)
    '        Dim queryText As String = wrapper.DecryptData(cipherText)
    '        queryText = queryText.Replace("@@LoanNo", loan.ID)
    '        queryText = queryText.Replace("@@InstallNumber", installNumber)

    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
    '        count = DataReadWrite.databaseObject.MyCommand(queryText).ExecuteScalar
    '        If count = 0 Then rpt = False
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    Finally
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return rpt
    'End Function


    'Public Shared Function RecordSet(ByVal cmdString As String) As DataTable
    '    Dim rcdSet As DataTable = New DataTable

    '    Try
    '        DataManip.databaseObject.Connect()
    '        rcdSet.Load(DataManip.databaseObject.MyCommand(cmdString, DataManip.databaseObject.MyConnection).ExecuteReader)
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    Finally
    '        DataManip.databaseObject.Close()
    '    End Try

    '    Return rcdSet
    'End Function

    'Public Overloads Shared Function isInDatabase(ByRef cheque As Cheque) As Boolean
    '    Dim rst As Boolean = False
    '    Dim cmdStr As String = ""

    '    cmdStr = "Select count(*) from tbl_Cheque where ChequeNo = '" & cheque.ChequeNumber & "' and Bank = '" & cheque.Bank & "'"
    '    Try
    '        DataReadWrite.databaseObject.Connect()
    '        If DataReadWrite.databaseObject.MyCommand(cmdStr).ExecuteNonQuery() > 0 Then
    '            rst = True
    '        Else
    '            rst = False
    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    Finally
    '        DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return rst
    'End Function
    '''' <summary> This function imports table structure from db data.
    '''' </summary>
    '''' <param name="chequeList"></param>
    '''' <returns></returns>
    '''' <remarks></remarks>

    'Public Overloads Shared Function ImportTableStructure(ByRef chequeList As List(Of Cheque)) As DataTable
    '    Dim chqTable As DataTable = New DataTable

    '    Try
    '        DataReadWrite.databaseObject.Connect()
    '        Dim commandString As String = "Select InstallmentNo, ChequeNo, Amount, Bank, Branch, Date, Purpose, " _
    '                                        & "Status, ReceivedBy, ReceiveDate, DepositBank, StatusCngDate, " _
    '                                        & "SendDateToBank From tbl_Cheque Where (1 = 2)"
    '        Dim cmd As DbCommand = DataReadWrite.databaseObject.MyCommand(commandString)

    '        chqTable.Load(cmd.ExecuteReader)
    '    Catch ex As Exception
    '        chqTable = Nothing
    '        MsgBox(ex.Message)
    '    Finally
    '        DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return chqTable
    'End Function
    ''' <summary> This function construct cheque objects from db data.
    ''' </summary>
    ''' <param name="listOfCheque"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    ''' 

    Public Overloads Shared Function Assemble(ByRef listOfCheque As List(Of Cheque), ByRef loan As Loan) As Boolean
        Dim result As Boolean = False

        Dim chqTable As DataTable = New DataTable

        Try
            Dim queryText As String = "Select * From dbo.LoanChequeList('" & loan.ID & "')"
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            chqTable.Load(DataReadWrite.databaseObject.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        For Each row As DataRow In chqTable.Rows
            Dim cheque As Cheque = New Cheque()
            cheque.SetRefLoan(loan)
            cheque.ChequeId = row.Item(0)
            cheque.SetChequeType(row.Item(1))
            cheque.ChequeNumber = row.Item(2)
            cheque.Bank = row.Item(3)
            cheque.Branch = row.Item(4)
            cheque.AccountNumber = row.Item(5)
            cheque.ChequeDate = row.Item(6)
            cheque.ChequeAmount = row.Item(7)
            cheque.SetStatus(row.Item(8))
            cheque.ReceivedBy = row.Item(9)
            cheque.ReceivedDate = row.Item(10)
            cheque.SetSidList(row.Item(11))
            listOfCheque.Add(cheque)
        Next

        Return result
    End Function

    'Public Overloads Shared Function Insert(ByRef cheque As Cheque) As Boolean
    '    Dim sucRpt As Boolean = False
    '    Dim cmdStr As String = ""

    '    If Not DataReadWrite.isInDatabase(cheque) Then
    '        'Insert command
    '        cmdStr = "Insert into tbl_Cheque (LoanNo, InstallmentNo, ChequeNo, Amount, Bank, Branch, Date, " & _
    '                            "Purpose, Remarks, ReceivedBy, ReceiveDate, DepositBank, " & _
    '                            "StatusCngDate, SendDateToBank) values ('" & _
    '                            cheque.RefLoan.ID & "', " & ", '" & _
    '                            cheque.ChequeNumber & "', " & cheque.ChequeAmount & ", '" & _
    '                            cheque.Bank & "', '" & cheque.Branch & "', '" & cheque.ChequeDate & _
    '                            "', '" & cheque.Purpose & "', '" & cheque.Status & "', '" & _
    '                            cheque.ReceivedBy & "', '" & "', '"
    '        '& _
    '        'cheque.DepositBank & "', '" & cheque.StatusChangeDate & "', '" & _
    '        'cheque.SendDateToBank & "'"
    '    End If

    '    Try
    '        Dim i As Integer = 0
    '        DataReadWrite.databaseObject.Connect()
    '        i = DataReadWrite.databaseObject.MyCommand(cmdStr).ExecuteScalar()
    '        If i > 0 Then
    '            sucRpt = True
    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    Finally
    '        DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return sucRpt
    'End Function

    '''' <summary> This function insert a list of cheques into database.
    '''' </summary>
    '''' <param name="chequeList"></param>
    '''' <returns></returns>
    '''' <remarks></remarks>
    '''' 
    'Public Overloads Shared Function InsertRecord(ByRef chequeList As List(Of Cheque)) As Boolean
    '    Dim sucRpt As Boolean = False
    '    Dim chqTable As DataTable = New DataTable

    '    Try
    '        Dim cmdStr As String = "SELECT InstallmentNo, ChequeNo, Amount, Bank, Branch, " _
    '                          & "Date, Purpose, Status, ReceivedBy, ReceiveDate, " _
    '                          & "DepositBank, StatusCngDate, SendDateToBank " _
    '                          & "FROM tbl_Cheque where (1 = 2)"

    '        DataReadWrite.databaseObject.Connect()

    '        Dim dtAdapter As DbDataAdapter = DataReadWrite.databaseObject.MyDataAdapter(cmdStr, DataReadWrite.databaseObject.MyConnection)
    '        dtAdapter.MissingSchemaAction = MissingSchemaAction.AddWithKey

    '        dtAdapter.Fill(chqTable)


    '        dtAdapter.InsertCommand = DataReadWrite.databaseObject.MyCommand("Insert into tbl_Cheque (LoanNo, InstallmentNo, ChequeNo, Amount, Bank, Branch, " & _
    '                                                         "Date, Purpose, Status, ReceivedBy, ReceiveDate) values('" & _
    '                                                         chequeList.Item(0).RefLoan.ID & "', @InstallmentNo, @ChequeNo, @Amount, " & _
    '                                                         "@Bank, @Branch, @Date, @Purpose, @Status, @ReceivedBy, @ReceiveDate)")

    '        Dim installmentNo As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        installmentNo.SourceVersion = DataRowVersion.Original
    '        installmentNo.ParameterName = "@InstallmentNo"
    '        installmentNo.DbType = DbType.Int32
    '        installmentNo.SourceColumn = "InstallmentNo"
    '        dtAdapter.InsertCommand.Parameters.Add(installmentNo)

    '        Dim chequeNo As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        chequeNo.SourceVersion = DataRowVersion.Original
    '        chequeNo.ParameterName = "@ChequeNo"
    '        chequeNo.DbType = DbType.String
    '        chequeNo.SourceColumn = "ChequeNo"
    '        dtAdapter.InsertCommand.Parameters.Add(chequeNo)

    '        Dim amount As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        amount.SourceVersion = DataRowVersion.Original
    '        amount.ParameterName = "@Amount"
    '        amount.DbType = DbType.Double
    '        amount.SourceColumn = "Amount"
    '        dtAdapter.InsertCommand.Parameters.Add(amount)

    '        Dim bank As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        bank.SourceVersion = DataRowVersion.Original
    '        bank.ParameterName = "@Bank"
    '        bank.DbType = DbType.String
    '        bank.SourceColumn = "Bank"
    '        dtAdapter.InsertCommand.Parameters.Add(bank)

    '        Dim branch As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        branch.SourceVersion = DataRowVersion.Original
    '        branch.ParameterName = "@Branch"
    '        branch.DbType = DbType.String
    '        branch.SourceColumn = "Branch"
    '        dtAdapter.InsertCommand.Parameters.Add(branch)

    '        Dim chqDate As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        chqDate.SourceVersion = DataRowVersion.Original
    '        chqDate.ParameterName = "@Date"
    '        chqDate.DbType = DbType.DateTime
    '        chqDate.SourceColumn = "Date"
    '        dtAdapter.InsertCommand.Parameters.Add(chqDate)

    '        Dim purpose As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        purpose.SourceVersion = DataRowVersion.Original
    '        purpose.ParameterName = "@Purpose"
    '        purpose.DbType = DbType.String
    '        purpose.SourceColumn = "Purpose"
    '        dtAdapter.InsertCommand.Parameters.Add(purpose)

    '        Dim Status As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        Status.SourceVersion = DataRowVersion.Original
    '        Status.ParameterName = "@Status"
    '        Status.DbType = DbType.String
    '        Status.SourceColumn = "Status"
    '        dtAdapter.InsertCommand.Parameters.Add(Status)

    '        Dim receivedBy As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        receivedBy.SourceVersion = DataRowVersion.Original
    '        receivedBy.ParameterName = "@ReceivedBy"
    '        receivedBy.DbType = DbType.String
    '        receivedBy.SourceColumn = "ReceivedBy"
    '        dtAdapter.InsertCommand.Parameters.Add(receivedBy)

    '        Dim receiveDate As DbParameter = DataReadWrite.databaseObject.MyParameter
    '        receiveDate.SourceVersion = DataRowVersion.Original
    '        receiveDate.ParameterName = "@ReceiveDate"
    '        receiveDate.DbType = DbType.String
    '        receiveDate.SourceColumn = "ReceiveDate"
    '        dtAdapter.InsertCommand.Parameters.Add(receiveDate)

    '        'Dim depositBank As DbParameter = DataManip.databaseObject.MyParameter
    '        'depositBank.SourceVersion = DataRowVersion.Original
    '        'depositBank.ParameterName = "@DepositBank"
    '        'depositBank.DbType = DbType.String
    '        'depositBank.SourceColumn = "DepositBank"
    '        'dtAdapter.InsertCommand.Parameters.Add(depositBank)

    '        'Dim statusCngDate As DbParameter = DataManip.databaseObject.MyParameter
    '        'statusCngDate.SourceVersion = DataRowVersion.Original
    '        'statusCngDate.ParameterName = "@StatusCngDate"
    '        'statusCngDate.DbType = DbType.DateTime
    '        'statusCngDate.SourceColumn = "StatusCngDate"
    '        'dtAdapter.InsertCommand.Parameters.Add(statusCngDate)

    '        'Dim sendDateToBank As DbParameter = DataManip.databaseObject.MyParameter
    '        'sendDateToBank.SourceVersion = DataRowVersion.Original
    '        'sendDateToBank.ParameterName = "@SendDateToBank"
    '        'sendDateToBank.DbType = DbType.DateTime
    '        'sendDateToBank.SourceColumn = "SendDateToBank"
    '        'dtAdapter.InsertCommand.Parameters.Add(sendDateToBank)

    '        For i As Integer = 0 To chequeList.Count - 1
    '            Dim dtRow As DataRow = chqTable.NewRow
    '            ' dtRow.Item("InstallmentNo") = chequeList.Item(i).InstallmentNumber
    '            dtRow.Item("ChequeNo") = chequeList.Item(i).ChequeNumber
    '            dtRow.Item("Amount") = chequeList.Item(i).ChequeAmount
    '            dtRow.Item("Bank") = chequeList.Item(i).Bank
    '            dtRow.Item("Branch") = chequeList.Item(i).Branch
    '            dtRow.Item("Date") = chequeList.Item(i).ChequeDate
    '            'dtRow.Item("Purpose") = chequeList.Item(i).Purpose
    '            dtRow.Item("Status") = chequeList.Item(i).Status
    '            dtRow.Item("ReceivedBy") = chequeList.Item(i).ReceivedBy
    '            ' dtRow.Item("ReceiveDate") = chequeList.Item(i).ReceivedDate
    '            'dtRow.Item("DepositBank") = chequeList.Item(i).DepositBank
    '            'dtRow.Item("StatusCngDate") = chequeList.Item(i).StatusChangeDate
    '            'dtRow.Item("SendDateToBank") = chequeList.Item(i).SendDateToBank
    '            chqTable.Rows.Add(dtRow)
    '        Next

    '        dtAdapter.Update(chqTable)
    '        sucRpt = True
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    Finally
    '        DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return sucRpt
    'End Function

    '''' <summary> This function update a list of cheques into database.
    '''' </summary>
    '''' <param name="chequeList"></param>
    '''' <returns></returns>
    '''' <remarks></remarks>
    'Public Overloads Shared Function UpdateRecord(ByRef chequeList As List(Of Cheque)) As Boolean
    '    Dim sucRpt As Boolean = False
    '    Dim chqTable As DataTable = New DataTable
    '    Dim cmdStr As String = ""


    '    Dim loanno As String = chequeList.Item(0).RefLoan.ID
    '    Try
    '        DataReadWrite.databaseObject.Connect()
    '        Dim cmd As DbCommand = DataReadWrite.databaseObject.MyCommand
    '        cmd.Connection = DataReadWrite.databaseObject.MyConnection

    '        For Each cheque As Cheque In chequeList
    '            'Dim instnumber As Integer = cheque.InstallmentNumber
    '            Dim chequeNo As String = cheque.ChequeNumber
    '            Dim amount As Decimal = cheque.ChequeAmount
    '            Dim bank As String = cheque.Bank
    '            Dim branch As String = cheque.Branch
    '            Dim chequedate As DateTime = cheque.ChequeDate
    '            'Dim purpose As String = cheque.Purpose
    '            Dim status As String = cheque.Status
    '            Dim receivedby As String = cheque.ReceivedBy
    '            'Dim receiveddate As DateTime = cheque.ReceivedDate

    '            cmdStr = "Update tbl_Cheque Set ChequeNo = '" & chequeNo & "'," & _
    '                                            "Amount =" & amount & "," & _
    '                                            "Bank = '" & bank & "'," & _
    '                                            "Branch = '" & branch & "'," & _
    '                                            "Date = " & chequedate & "," & _
    '                                            "Purpose = '" & purpose & "'," & _
    '                                            "Status = '" & status & "'," & _
    '                                            "ReceivedBy = '" & receivedby & "'," & _
    '                                            "ReceiveDate = " & " Where LoanNo = '" & loanno & _
    '                                            "' and InstallmentNo = " '& instnumber & ";"

    '            cmd.CommandText = cmdStr
    '            cmd.ExecuteNonQuery()
    '        Next
    '        sucRpt = True
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    Finally
    '        DataReadWrite.databaseObject.Close()
    '    End Try


    '    'Dim cmdStr As String = "("

    '    'Dim loanno As String = chequeList.Item(0).RefLoan.IDNumber
    '    'For i As Integer = 0 To chequeList.Count - 1
    '    '    cmdStr &= chequeList.Item(i).InstallmentNumber
    '    '    If i < chequeList.Count - 1 Then
    '    '        cmdStr &= ", "
    '    '    End If
    '    'Next
    '    'cmdStr &= ")"
    '    'Try
    '    '    'cmdStr = "SELECT InstallmentNo, ChequeNo, Amount, Bank, Branch, " _
    '    '    '                  & "Date, Purpose, Status, ReceivedBy, ReceiveDate " _
    '    '    '                  & "FROM tbl_Cheque where (1 = 2)" 

    '    '    cmdStr = "SELECT InstallmentNo, ChequeNo, Amount, Bank, Branch, " _
    '    '                      & "Date, Purpose, Status, ReceivedBy, ReceiveDate " _
    '    '                      & "FROM tbl_Cheque where LoanNo = '" & loanno & "' and InstallmentNo in " _
    '    '                      & cmdStr & ";"


    '    '    DataManip.databaseObject.Connect()

    '    '    chqTable.Load(DataManip.databaseObject.MyCommand(cmdStr, DataManip.databaseObject.MyConnection).ExecuteReader)

    '    '    Dim dtAdapter As DbDataAdapter = DataManip.databaseObject.MyDataAdapter(cmdStr, DataManip.databaseObject.MyConnection)
    '    '    'dtAdapter.MissingSchemaAction = MissingSchemaAction.AddWithKey

    '    '    'dtAdapter.Fill(chqTable)


    '    '    dtAdapter.UpdateCommand = DataManip.databaseObject.MyCommand("Update tbl_Cheque Set ChequeNo = @ChequeNo," & _
    '    '                                                                    "Amount = @Amount," & _
    '    '                                                                    "Bank = @Bank," & _
    '    '                                                                    "Branch = @Branch," & _
    '    '                                                                    "Date = @Date," & _
    '    '                                                                    "Purpose = @Purpose," & _
    '    '                                                                    "Status = @Status," & _
    '    '                                                                    "ReceivedBy = @ReceivedBy," & _
    '    '                                                                    "ReceiveDate = @ReceiveDate Where LoanNo = " & loanno & _
    '    '                                                                    " and InstallmentNo = @InstallmentNo;", _
    '    '                                                                    DataManip.databaseObject.MyConnection)

    '    '    Dim installmentNo As DbParameter = DataManip.databaseObject.MyParameter
    '    '    installmentNo.SourceVersion = DataRowVersion.Original
    '    '    installmentNo.ParameterName = "@InstallmentNo"
    '    '    installmentNo.DbType = DbType.Int32
    '    '    installmentNo.SourceColumn = "InstallmentNo"
    '    '    dtAdapter.UpdateCommand.Parameters.Add(installmentNo)

    '    '    Dim chequeNo As DbParameter = DataManip.databaseObject.MyParameter
    '    '    chequeNo.SourceVersion = DataRowVersion.Original
    '    '    chequeNo.ParameterName = "@ChequeNo"
    '    '    chequeNo.DbType = DbType.String
    '    '    chequeNo.SourceColumn = "ChequeNo"
    '    '    dtAdapter.UpdateCommand.Parameters.Add(chequeNo)

    '    '    Dim amount As DbParameter = DataManip.databaseObject.MyParameter
    '    '    amount.SourceVersion = DataRowVersion.Original
    '    '    amount.ParameterName = "@Amount"
    '    '    amount.DbType = DbType.Double
    '    '    amount.SourceColumn = "Amount"
    '    '    dtAdapter.UpdateCommand.Parameters.Add(amount)

    '    '    Dim bank As DbParameter = DataManip.databaseObject.MyParameter
    '    '    bank.SourceVersion = DataRowVersion.Original
    '    '    bank.ParameterName = "@Bank"
    '    '    bank.DbType = DbType.String
    '    '    bank.SourceColumn = "Bank"
    '    '    dtAdapter.UpdateCommand.Parameters.Add(bank)

    '    '    Dim branch As DbParameter = DataManip.databaseObject.MyParameter
    '    '    branch.SourceVersion = DataRowVersion.Original
    '    '    branch.ParameterName = "@Branch"
    '    '    branch.DbType = DbType.String
    '    '    branch.SourceColumn = "Branch"
    '    '    dtAdapter.UpdateCommand.Parameters.Add(branch)

    '    '    Dim chqDate As DbParameter = DataManip.databaseObject.MyParameter
    '    '    chqDate.SourceVersion = DataRowVersion.Original
    '    '    chqDate.ParameterName = "@Date"
    '    '    chqDate.DbType = DbType.DateTime
    '    '    chqDate.SourceColumn = "Date"
    '    '    dtAdapter.UpdateCommand.Parameters.Add(chqDate)

    '    '    Dim purpose As DbParameter = DataManip.databaseObject.MyParameter
    '    '    purpose.SourceVersion = DataRowVersion.Original
    '    '    purpose.ParameterName = "@Purpose"
    '    '    purpose.DbType = DbType.String
    '    '    purpose.SourceColumn = "Purpose"
    '    '    dtAdapter.UpdateCommand.Parameters.Add(purpose)

    '    '    Dim Status As DbParameter = DataManip.databaseObject.MyParameter
    '    '    Status.SourceVersion = DataRowVersion.Original
    '    '    Status.ParameterName = "@Status"
    '    '    Status.DbType = DbType.String
    '    '    Status.SourceColumn = "Status"
    '    '    dtAdapter.UpdateCommand.Parameters.Add(Status)

    '    '    Dim receivedBy As DbParameter = DataManip.databaseObject.MyParameter
    '    '    receivedBy.SourceVersion = DataRowVersion.Original
    '    '    receivedBy.ParameterName = "@ReceivedBy"
    '    '    receivedBy.DbType = DbType.String
    '    '    receivedBy.SourceColumn = "ReceivedBy"
    '    '    dtAdapter.UpdateCommand.Parameters.Add(receivedBy)

    '    '    Dim receiveDate As DbParameter = DataManip.databaseObject.MyParameter
    '    '    receiveDate.SourceVersion = DataRowVersion.Original
    '    '    receiveDate.ParameterName = "@ReceiveDate"
    '    '    receiveDate.DbType = DbType.String
    '    '    receiveDate.SourceColumn = "ReceiveDate"
    '    '    dtAdapter.UpdateCommand.Parameters.Add(receiveDate)











    '    '    'Dim depositBank As DbParameter = DataManip.databaseObject.MyParameter
    '    '    'depositBank.SourceVersion = DataRowVersion.Original
    '    '    'depositBank.ParameterName = "@DepositBank"
    '    '    'depositBank.DbType = DbType.String
    '    '    'depositBank.SourceColumn = "DepositBank"
    '    '    'dtAdapter.InsertCommand.Parameters.Add(depositBank)

    '    '    'Dim statusCngDate As DbParameter = DataManip.databaseObject.MyParameter
    '    '    'statusCngDate.SourceVersion = DataRowVersion.Original
    '    '    'statusCngDate.ParameterName = "@StatusCngDate"
    '    '    'statusCngDate.DbType = DbType.DateTime
    '    '    'statusCngDate.SourceColumn = "StatusCngDate"
    '    '    'dtAdapter.InsertCommand.Parameters.Add(statusCngDate)

    '    '    'Dim sendDateToBank As DbParameter = DataManip.databaseObject.MyParameter
    '    '    'sendDateToBank.SourceVersion = DataRowVersion.Original
    '    '    'sendDateToBank.ParameterName = "@SendDateToBank"
    '    '    'sendDateToBank.DbType = DbType.DateTime
    '    '    'sendDateToBank.SourceColumn = "SendDateToBank"
    '    '    'dtAdapter.InsertCommand.Parameters.Add(sendDateToBank)

    '    '    For i As Integer = 0 To chequeList.Count - 1
    '    '        For j As Integer = 0 To chqTable.Rows.Count - 1
    '    '            If chqTable.Rows(j).Item("InstallmentNo") = chequeList.Item(i).InstallmentNumber Then
    '    '                chqTable.Rows(j).Item("ChequeNo") = chequeList.Item(i).ChequeNumber
    '    '                chqTable.Rows(j).Item("Amount") = chequeList.Item(i).ChequeAmount
    '    '                chqTable.Rows(j).Item("Bank") = chequeList.Item(i).Bank
    '    '                chqTable.Rows(j).Item("Branch") = chequeList.Item(i).Branch
    '    '                chqTable.Rows(j).Item("Date") = chequeList.Item(i).ChequeDate
    '    '                chqTable.Rows(j).Item("Purpose") = chequeList.Item(i).Purpose
    '    '                chqTable.Rows(j).Item("Status") = chequeList.Item(i).Status
    '    '                chqTable.Rows(j).Item("ReceivedBy") = chequeList.Item(i).ChequeReceivedBy
    '    '                chqTable.Rows(j).Item("ReceiveDate") = chequeList.Item(i).ReceivedDate
    '    '                Exit For
    '    '            End If
    '    '        Next
    '    '        'Dim dtRow As DataRow = chqTable.NewRow
    '    '        'dtRow.Item("InstallmentNo") = chequeList.Item(i).InstallmentNumber
    '    '        'dtRow.Item("ChequeNo") = chequeList.Item(i).ChequeNumber
    '    '        'dtRow.Item("Amount") = chequeList.Item(i).ChequeAmount
    '    '        'dtRow.Item("Bank") = chequeList.Item(i).Bank
    '    '        'dtRow.Item("Branch") = chequeList.Item(i).Branch
    '    '        'dtRow.Item("Date") = chequeList.Item(i).ChequeDate
    '    '        'dtRow.Item("Purpose") = chequeList.Item(i).Purpose
    '    '        'dtRow.Item("Status") = chequeList.Item(i).Status
    '    '        'dtRow.Item("ReceivedBy") = chequeList.Item(i).ChequeReceivedBy
    '    '        'dtRow.Item("ReceiveDate") = chequeList.Item(i).ReceivedDate
    '    '        ''dtRow.Item("DepositBank") = chequeList.Item(i).DepositBank
    '    '        ''dtRow.Item("StatusCngDate") = chequeList.Item(i).StatusChangeDate
    '    '        ''dtRow.Item("SendDateToBank") = chequeList.Item(i).SendDateToBank
    '    '        'chqTable.Rows.Add(dtRow)
    '    '    Next
    '    '    dtAdapter.UpdateCommand.UpdatedRowSource = UpdateRowSource.None
    '    '    dtAdapter.UpdateBatchSize = 2
    '    '    'chqTable.AcceptChanges()
    '    '    dtAdapter.Update(chqTable)
    '    '    sucRpt = True
    '    'Catch ex As Exception
    '    '    MsgBox(ex.Message)
    '    'Finally
    '    '    db.Close()
    '    'End Try

    '    Return sucRpt
    'End Function


    'Public Overloads Shared Function DeleteRecord(ByRef delChequeList As List(Of DeletedCheque)) As Boolean
    '    Dim rpt As Boolean = False

    '    Dim cmdStr As String = ""
    '    cmdStr = "Delete From tbl_Cheque Where LoanNo = '" & _
    '                delChequeList.Item(0).LoanNumber & "' and InstallmentNo in ("
    '    For i As Integer = 0 To delChequeList.Count - 1
    '        cmdStr &= delChequeList.Item(i).InstallmentNumber.ToString
    '        If i < delChequeList.Count - 1 Then
    '            cmdStr &= ", "
    '        End If
    '    Next
    '    cmdStr &= ")"

    '    Try
    '        DataReadWrite.databaseObject.Connect()
    '        rpt = DataReadWrite.databaseObject.MyCommand(cmdStr).ExecuteScalar()
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    Finally
    '        DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return rpt
    'End Function
    'Function used in scheduling
    Public Shared Function SaveAdditionalScheduleInfo(ByVal loanNo As String, ByVal iSize As Double, ByVal emiStartDate As DateTime, _
                                          ByVal loanStatus As Integer, ByVal interval As Integer, ByVal rest As Integer) As Boolean
        Dim sucRpt As Boolean = False

        Dim cmdText As String = "Update tbl_loan Set installmentsize = " & iSize & ", EMIStartDate = '" & emiStartDate.Date & _
                                "', LoanStatus = " & loanStatus & ", PayInterval = " & interval & ",	InterestRest = " & rest & _
                                " Where LoanNo = '" & loanNo & "'"

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("SaveAdditionalScheduleInfo")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@LoanNo", loanNo)
            cmd.Parameters(0).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@InstallmentSize", iSize)
            cmd.Parameters(1).SqlDbType = Money
            cmd.Parameters.AddWithValue("@EmiStartDate", emiStartDate)
            cmd.Parameters(2).SqlDbType = DateTime
            cmd.Parameters.AddWithValue("@LoanStatus", loanStatus)
            cmd.Parameters(3).SqlDbType = Int
            cmd.Parameters.AddWithValue("@PayInterval", interval)
            cmd.Parameters(4).SqlDbType = Int
            cmd.Parameters.AddWithValue("@InterestRest", rest)
            cmd.Parameters(5).SqlDbType = Int

            sucRpt = cmd.ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "DataManip: Function - SaveAdditionalScheduleInfo")
        Finally
            DataReadWrite.databaseObject.Close()
        End Try

        Return sucRpt
    End Function
    'Function used for rescheduling
    'Public Shared Function LoanOutstanding(ByRef loan As Loan, ByVal seekDate As DateTime) As DataTable

    '    Dim outstdTable As DataTable = New DataTable
    '    Dim cmdStr As String = ""

    '    cmdStr = "SELECT GlName, SUM(Balance) AS Outstanding FROM BookKeeper.dbo.V_Outstanding " & _
    '                "WHERE (FYear = '" & Year(seekDate) & "') AND (BookKeeper.dbo.LOANNUMBER(SlName) = '" & _
    '                loan.ID & "') GROUP BY GlName"
    '    Try
    '        DataManip.databaseObject.Connect()
    '        outstdTable.Load(DataManip.databaseObject.MyCommand(cmdStr).ExecuteReader)
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    Finally
    '        DataManip.databaseObject.Close()
    '    End Try

    '    Return outstdTable
    'End Function

    'Function used for rescheduling
    'Public Shared Function ListOfLoans2BRescheduled(ByVal rescheduleDate As DateTime) As DataTable
    '    Dim listOfLoan As DataTable = New DataTable

    '    Dim cmdStr As String = "EXEC ListOfLoans2BRescheduled '" & rescheduleDate & "'"

    '    Try
    '        DataReadWrite.databaseObject.Connect()
    '        listOfLoan.Load(DataReadWrite.databaseObject.MyCommand(cmdStr).ExecuteReader)
    '    Catch ex As Exception
    '        listOfLoan = Nothing
    '        MsgBox(ex.Message)
    '    Finally
    '        DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return listOfLoan
    'End Function
    'Function used for rescheduling
    'Public Overloads Shared Function Delete(ByRef listOfSchedule As ListOfSchedule) As Boolean
    '    'Dim sucRpt As Boolean = False

    '    'Dim cmdStr As String = "Delete From tbl_PaymentSchedule Where LoanNo = '" & _
    '    '                        listOfSchedule.Item(0).RefLoan.ID & "' and InstallmentNo in ("
    '    'For i As Integer = 0 To listOfSchedule.Count - 1
    '    '    cmdStr &= listOfSchedule.Item(i).InstallmentNumber
    '    '    cmdStr &= ","
    '    'Next
    '    'cmdStr = cmdStr.Substring(0, cmdStr.Length - 1) & ")"

    '    'Try
    '    '    Dim i As Integer = 0
    '    '    DataManip.databaseObject.Connect()
    '    '    i = DataManip.databaseObject.MyCommand(cmdStr, DataManip.databaseObject.MyConnection).ExecuteScalar()
    '    '    If i > 0 Then sucRpt = True
    '    'Catch ex As Exception
    '    '    MsgBox(ex.Message)
    '    'Finally
    '    '    DataManip.databaseObject.Close()
    '    'End Try

    '    Return True
    'End Function
    'Function used for rescheduling
    'Public Shared Function FindLastDueDate(ByRef loan As Loan) As DateTime
    '    Dim lastDueDate As DateTime = Nothing

    '    Try
    '        Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DM01F006004.ENC")
    '        Dim cipherText = fileReader.ReadToEnd
    '        fileReader.Close()

    '        Dim wrapper As New Encryption(My.Application.StringType)
    '        Dim queryText As String = wrapper.DecryptData(cipherText)
    '        queryText = queryText.Replace("put_value", loan.ID)

    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
    '        lastDueDate = DataReadWrite.databaseObject.MyCommand(queryText).ExecuteScalar
    '    Catch ex As Exception
    '        lastDueDate = Nothing
    '        MsgBox(ex.Message, MsgBoxStyle.Information, "DataManip: Function - FindLastDueDate")
    '    Finally
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
    '    End Try
    '    Return lastDueDate
    'End Function

    'Function used in rescheduling
    'This function finds the total number of schedules that have been due.
    'Public Shared Function FindDueScheduleNumber(ByRef loan As Loan) As Integer
    '    Dim dueScheduleNumber As Integer = -1

    '    Try
    '        Dim fileReader As System.IO.StreamReader
    '        fileReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DM01F006003.ENC")
    '        Dim cipherText As String = fileReader.ReadToEnd
    '        fileReader.Close()

    '        Dim wrapper As New Encryption(My.Application.StringType)
    '        Dim queryText As String = wrapper.DecryptData(cipherText)
    '        queryText = queryText.Replace("@@LoanNo", loan.ID)

    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
    '        dueScheduleNumber = DataReadWrite.databaseObject.MyCommand(queryText).ExecuteScalar
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    Finally
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return dueScheduleNumber
    'End Function


    Public Shared Function FindMonthlyInterestReceivable(ByVal productionDate As DateTime, ByRef receivableList As DataTable) As DataTable
        'Dim myDatatable As DataTable = New DataTable
        Dim queryText As String = ""
        Try
            queryText = "Select * From dbo.InterestChargeList('" & productionDate.Date & "')"

            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            receivableList.Load(DataReadWrite.databaseObject.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return receivableList
    End Function

    Public Shared Function PostMonthlyInterestRecievable(ByVal sendDate As DateTime, ByRef receivableList As DataTable) As Boolean
        Dim rptSuc As Boolean = False
        Dim queryText As String = ""

        Dim loanList As DataTable = New DataTable()
        Dim loanNumber As DataColumn = New DataColumn("ScheduleId")
        loanNumber.DataType = System.Type.GetType("System.String")
        loanNumber.Unique = True
        loanNumber.AutoIncrement = False
        loanNumber.AllowDBNull = False
        loanNumber.MaxLength = 13
        loanNumber.ReadOnly = False
        loanList.Columns.Add(loanNumber)

        Dim newRow As DataRow
        For Each row As DataRow In receivableList.Rows
            If row.Item(0) = True Then
                newRow = loanList.NewRow
                newRow.Item(0) = row.Item(6)
                loanList.Rows.Add(newRow)
            End If
        Next
        sendDate = DateAdd(DateInterval.Month, DateDiff(DateInterval.Month, CDate("1/1/2000"), DateAdd(DateInterval.Month, 1, sendDate).Date), CDate("1/1/2000"))

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("MonthlyInterest")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.CommandTimeout = 300

            cmd.Parameters.AddWithValue("@ListOfSchedule", loanList)
            cmd.Parameters(0).SqlDbType = SqlDbType.Structured
            cmd.ExecuteNonQuery()

            rptSuc = True
        Catch ex As Exception
            rptSuc = False
            MsgBox(ex.Message)
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return rptSuc
    End Function












    'Functions specified only for Sanction and Enhancement operations
    Public Shared Function SanctionHistory(ByVal loanNo As String) As DataTable
        Dim sancHistory As DataTable = New DataTable

        Dim fileReader As System.IO.StreamReader
        fileReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\SQL00002.TXT")
        Dim cmdStr As String = Replace(fileReader.ReadToEnd, "BV_LOANNO", loanNo)
        fileReader.Close()

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            sancHistory.Load(DataReadWrite.databaseObject.MyCommand(cmdStr).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try
        Return sancHistory
    End Function

    Public Shared Function EnhanceSanction(ByVal loanNo As String, ByVal amount As Decimal, ByVal sancDate As DateTime) As Boolean
        Dim sucRpt As Boolean = False
        Dim fileReader As System.IO.StreamReader
        fileReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\SQL00003.TXT")
        Dim cmdStr As String = Replace(Replace(Replace(fileReader.ReadToEnd, "BV_LOANNO", loanNo), "BV_SANCTIONDATE", sancDate.Date.ToString), "BV_AMOUNT", amount)
        fileReader.Close()

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            DataReadWrite.databaseObject.MyCommand(cmdStr).ExecuteScalar()
            sucRpt = True
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Loan Enhancement")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return sucRpt
    End Function






    'Functions specified for disbursement operation
    Public Shared Function LoanDisburse(ByRef loan As Loan, ByVal disburseDate As DateTime, ByVal amount As Decimal, _
                                        ByVal remarks As String, ByVal isPemi As Int32) As Boolean
        Dim sucRpt As Boolean = False
        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("LoanDisburse")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@LoanNo", loan.ID)
            cmd.Parameters(0).SqlDbType = SqlDbType.VarChar

            cmd.Parameters.AddWithValue("@DisburseDate", disburseDate)
            cmd.Parameters(1).SqlDbType = SqlDbType.DateTime

            cmd.Parameters.AddWithValue("@Amount", amount)
            cmd.Parameters(2).SqlDbType = SqlDbType.Money

            cmd.Parameters.AddWithValue("@Remarks", remarks)
            cmd.Parameters(3).SqlDbType = SqlDbType.VarChar

            cmd.Parameters.AddWithValue("@isPemi", isPemi)
            cmd.Parameters(4).SqlDbType = SqlDbType.Int

            cmd.ExecuteNonQuery()
            sucRpt = True
        Catch ex As Exception
            sucRpt = False
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Loan Disbursement")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try
        Return sucRpt
    End Function



    'Processing PEMI Interest
    'Public Shared Function ListOfLoanAtPemiStage() As DataTable
    '    Dim listOfLoan As DataTable = New DataTable()
    '    Dim cmdStr As String = ""
    '    Try
    '        Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DM01F505001.ENC")
    '        Dim cipherText = fileReader.ReadToEnd
    '        fileReader.Close()

    '        Dim wrapper As New Encryption(My.Application.StringType)
    '        cmdStr = wrapper.DecryptData(cipherText)

    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
    '        listOfLoan.Load(DataReadWrite.databaseObject.MyCommand(cmdStr).ExecuteReader)
    '    Catch ex As Exception
    '        listOfLoan = Nothing
    '        MsgBox(ex.Message, MsgBoxStyle.Critical, "Interest Calculation")
    '    Finally
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return listOfLoan
    'End Function

    'Public Shared Function ListOfPemiAmount(ByVal loanNumber As String) As DataTable
    '    Dim ListOfAmount As DataTable = New DataTable()
    '    Dim cmdStr As String = ""

    '    'Try
    '    '    Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DM01F505002.ENC")
    '    '    Dim cipherText = fileReader.ReadToEnd
    '    '    fileReader.Close()

    '    '    Dim wrapper As New Encryption(My.Application.StringType)
    '    '    cmdStr = wrapper.DecryptData(cipherText).Replace("BV_LOANNO", loanNumber)

    '    '    If DataManip.databaseObject.MyConnection.State <> ConnectionState.Open Then DataManip.databaseObject.Connect()
    '    '    ListOfAmount.Load(DataManip.databaseObject.MyCommand(cmdStr).ExecuteReader)
    '    'Catch ex As Exception
    '    '    ListOfAmount = Nothing
    '    '    MsgBox(ex.Message, MsgBoxStyle.Critical, "Interest Calculation")
    '    'Finally
    '    '    If DataManip.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataManip.databaseObject.Close()
    '    'End Try

    '    Return ListOfAmount
    'End Function

    Public Shared Function GetSystemDate() As DateTime
        Dim systemDate As DateTime = Nothing
        Dim cmdStr As String = "SELECT SYSDATETIME()  [Today]"

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            systemDate = DataReadWrite.databaseObject.MyCommand(cmdStr).ExecuteScalar
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "System Time")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return systemDate
    End Function

    'Public Shared Function SavePemiInterest(ByRef listOfPemiAmount As DataTable, ByVal postDate As DateTime)
    '    Dim sucRpt As Boolean = False

    '    Try
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
    '        Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("PemiSchedule")
    '        cmd.CommandType = CommandType.StoredProcedure

    '        cmd.Parameters.AddWithValue("@PemiAmount", listOfPemiAmount)
    '        cmd.Parameters(0).SqlDbType = SqlDbType.Structured

    '        cmd.Parameters.AddWithValue("@ProcessDate", postDate)
    '        cmd.Parameters(1).SqlDbType = SqlDbType.DateTime

    '        cmd.ExecuteNonQuery()
    '        sucRpt = True

    '    Catch ex As Exception
    '        MsgBox(ex.Message, MsgBoxStyle.Critical, "Interest Calculation")
    '    Finally
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return sucRpt
    'End Function



    'functions used in frmchequesend form
    Public Shared Function DepositBank() As DataTable
        Dim listOfBank As DataTable = New DataTable(), queryText As String = ""

        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DM01F504001.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            queryText = wrapper.DecryptData(cipherText)

            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            listOfBank.Load(DataReadWrite.databaseObject.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            listOfBank = Nothing
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Cheque [Send to Bank]")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return listOfBank
    End Function

    Public Shared Function ListOfChequeForEncash(ByVal branchName As String, ByVal productName As String, _
                                                 ByVal fromDate As DateTime, ByVal toDate As DateTime, ByRef listOfCheque As DataTable) As Boolean
        Dim result As Boolean = False
        Dim queryText As String = ""
        If branchName = "All Branch" Then branchName = ""
        If productName = "All Product" Then productName = ""
        Dim list As DataTable = New DataTable()

        Try
            queryText = "Select * From dbo.ChequeListForEncash('" & branchName & "','" & productName & "','" & fromDate.Date & _
                        "','" & toDate.Date & "') Order By Case When IsNumeric(LoanNo) " & _
                        " = 1 Then Convert(Int,LoanNo) Else 0 End"

            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            list.Load(DataReadWrite.databaseObject.MyCommand(queryText).ExecuteReader)
            For Each row As DataRow In list.Rows
                Dim newrow As DataRow = listOfCheque.NewRow()
                newrow.Item(0) = row.Item(0)
                newrow.Item(1) = row.Item(1)
                newrow.Item(2) = row.Item(2)
                newrow.Item(3) = row.Item(3)
                newrow.Item(4) = row.Item(4)
                newrow.Item(5) = row.Item(5)
                newrow.Item(6) = row.Item(6)
                newrow.Item(7) = row.Item(7)
                newrow.Item(8) = row.Item(8)
                newrow.Item(9) = row.Item(9)
                newrow.Item(10) = row.Item(10)
                newrow.Item(11) = row.Item(11)
                newrow.Item(12) = row.Item(12)
                newrow.Item(13) = row.Item(13)
                newrow.Item(14) = row.Item(14)
                listOfCheque.Rows.Add(newrow)
            Next
            'listOfCheque.Load(DataReadWrite.databaseObject.MyCommand(queryText).ExecuteReader)
            result = True
        Catch ex As Exception
            result = False
            listOfCheque.Clear()
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Cheque Send to Bank")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return result
    End Function

    Public Shared Function ListOfDishonouredChequeForEncash(ByVal branchName As String, ByVal productName As String, _
                                             ByVal fromDate As DateTime, ByVal toDate As DateTime, ByRef listOfCheque As DataTable) As Boolean
        Dim result As Boolean = False
        Dim queryText As String = ""
        If branchName = "All Branch" Then branchName = ""
        If productName = "All Product" Then productName = ""
        Dim list As DataTable = New DataTable()
        Try
            queryText = "Select * From dbo.DishonouredChequeListForEncash('" & branchName & "','" & productName & "','" & fromDate.Date & _
                        "','" & toDate.Date & "') Order By Case When IsNumeric(LoanNo) " & _
                        " = 1 Then Convert(Int,LoanNo) Else 0 End"

            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            'listOfCheque.Load(DataReadWrite.databaseObject.MyCommand(queryText).ExecuteReader)
            list.Load(DataReadWrite.databaseObject.MyCommand(queryText).ExecuteReader)
            For Each row As DataRow In list.Rows()
                Dim newrow As DataRow = listOfCheque.NewRow()
                newrow.Item(0) = row.Item(0)
                newrow.Item(1) = row.Item(1)
                newrow.Item(2) = row.Item(2)
                newrow.Item(3) = row.Item(3)
                newrow.Item(4) = row.Item(4)
                newrow.Item(5) = row.Item(5)
                newrow.Item(6) = row.Item(6)
                newrow.Item(7) = row.Item(7)
                newrow.Item(8) = row.Item(8)
                newrow.Item(9) = row.Item(9)
                newrow.Item(10) = row.Item(10)
                newrow.Item(11) = row.Item(11)
                newrow.Item(12) = row.Item(12)
                newrow.Item(13) = row.Item(13)
                newrow.Item(14) = row.Item(14)
                listOfCheque.Rows.Add(newrow)
            Next
            result = True
        Catch ex As Exception
            result = False
            listOfCheque.Clear()
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Cheque Send to Bank")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return result
    End Function

    Public Shared Function EncashCheque(ByRef listOfCheque As DataTable, ByVal depositBank As String, ByVal depositDate As DateTime, _
                                        ByVal IsFreshCheque As Boolean) As Boolean
        Dim sucRpt As Boolean = False, queryText As String = ""
        Dim chequeList As DataTable = New DataTable()
        'Dim column As DataColumn = New DataColumn("Value")
        'column.DataType = System.Type.GetType("System.String")
        'column.Unique = True
        'column.AutoIncrement = False
        'column.ReadOnly = True
        'chequeList.Columns.Add(column)

        'Dim newrow As DataRow
        'For Each row As DataRow In listOfCheque.Rows
        '    If row.Item(0) Then
        '        newrow = chequeList.NewRow()
        '        newrow.Item("Value") = row.Item("Cheque Id")
        '        chequeList.Rows.Add(newrow)
        '    End If
        'Next
        Dim view As DataView = New DataView(listOfCheque)
        view.RowFilter = "[Check]=1"
        chequeList = view.ToTable(True, "Cheque Id")

        Try
            queryText = "EncashCheque"

            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand(queryText)
            cmd.CommandType = CommandType.StoredProcedure

            cmd.CommandTimeout = 300

            cmd.Parameters.AddWithValue("@ListOfEncashCheque", chequeList)
            cmd.Parameters(0).SqlDbType = SqlDbType.Structured
            cmd.Parameters.AddWithValue("@DepositBank", depositBank)
            cmd.Parameters(1).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@DepositDate", depositDate.Date)
            cmd.Parameters(2).SqlDbType = DateTime
            cmd.Parameters.AddWithValue("@IsFreshCheque", IsFreshCheque)
            cmd.Parameters(3).SqlDbType = Bit

            cmd.ExecuteNonQuery()

            sucRpt = True
        Catch ex As Exception
            sucRpt = False
            MsgBox(ex.Message)
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return sucRpt
    End Function


    Public Overloads Shared Function ListOfChequeBundle(ByVal fromDate As DateTime, ByVal toDate As DateTime, ByVal bundleList As DataTable) As Boolean
        Dim rpt As Boolean = False
        Dim list As DataTable = New DataTable()
        Try
            Dim queryText As String = "Select BundleId [ID], DepositDate [Send Date] From dbo.BundleList_DateRange('" _
                                        & fromDate.Date & "','" & toDate.Date & "')"

            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.MyConnection.Open()
            list.Load(DataReadWrite.databaseObject.MyCommand(queryText).ExecuteReader)
            For Each row As DataRow In list.Rows
                Dim newrow As DataRow = bundleList.NewRow()
                newrow.Item(0) = row.Item(0)
                newrow.Item(1) = row.Item(1)
                bundleList.Rows.Add(newrow)
            Next
            'bundleList.Load(DataReadWrite.databaseObject.MyCommand(queryText).ExecuteReader)
            rpt = True
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Cheque Return")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try
        Return rpt
    End Function

    Public Overloads Shared Function ListOfChequeBundle(ByVal fromDate As DateTime, ByVal toDate As DateTime, ByVal depositBank As String, ByRef bundleList As DataTable) As Boolean
        Dim rpt As Boolean = False


        Try
            'Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DM01F503002.ENC")
            'Dim cipherText = fileReader.ReadToEnd
            'fileReader.Close()

            'Dim wrapper As New Encryption(My.Application.StringType)
            'queryText = wrapper.DecryptData(cipherText)
            'queryText = queryText.Replace("BV_FROMDATE", CStr(fromDate.Date))
            'queryText = queryText.Replace("BV_TODATE", CStr(toDate.Date))
            'queryText = queryText.Replace("BV_DEPOSITBANK", depositBank)
            Dim queryText As String = "Select BundleId [ID], DepositDate [Send Date] From dbo.BundleList_DepositBank('" _
                                        & fromDate.Date & "','" & toDate.Date _
                                        & "','" & depositBank & "')"

            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.MyConnection.Open()
            bundleList.Load(DataReadWrite.databaseObject.MyCommand(queryText).ExecuteReader)
            rpt = True
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Cheque Return")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return rpt
    End Function

    Public Overloads Shared Function ListOfChequeBundle(ByVal bundleId As Integer) As DataTable
        Dim listOfBundle As DataTable = New DataTable()

        Try
            'Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DM01F503003.ENC")
            'Dim cipherText = fileReader.ReadToEnd
            'fileReader.Close()

            'Dim wrapper As New Encryption(My.Application.StringType)
            'queryText = wrapper.DecryptData(cipherText).Replace("BV_BUNDLEID", bundleId.ToString)
            Dim queryText As String = "Select BundleId [ID], DepositDate [Send Date] From dbo.BundleList_BundleId(" & bundleId & ")"
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.MyConnection.Open()
            listOfBundle.Load(DataReadWrite.databaseObject.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            listOfBundle = Nothing
            MsgBox(ex.Message, MsgBoxStyle.Information, "Cheque Return")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return listOfBundle
    End Function

    Public Shared Function ListOfChequeInBundle(ByVal bundleId As Integer, ByRef listOfCheque As DataTable) As Boolean
        Dim sucRpt As Boolean = True
        Dim queryText As String = ""

        Try
            'Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DM01F503004.ENC")
            'Dim cipherText = fileReader.ReadToEnd
            'fileReader.Close()

            'Dim wrapper As New Encryption(My.Application.StringType)
            queryText = "Select 0 [Tick], [Loan No.], Purpose, Bank, [Cheque No.], Amount, Reason, ChequeId, Branch, Product" _
                        & " From dbo.BundleChequeList(" & bundleId & ") Where [Return] = 0 " _
                        & "Order By Case When IsNumeric([Loan No.]) = 1 Then Convert(Int, [Loan No.]) Else 0 End"

            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand(queryText)

            listOfCheque.Load(cmd.ExecuteReader)
        Catch ex As Exception
            sucRpt = False
            'MsgBox(ex.Message, MsgBoxStyle.Information, "Cheque Return")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return sucRpt
    End Function

    Public Overloads Shared Function Assemble(ByRef user As User) As Boolean
        Dim rpt As Boolean = False

        Try
            Dim userData As DataTable = New DataTable()
            Dim wrapper As Encryption = New Encryption(My.Application.StringType)

            Dim cmdstr As String = "Select * From UserDetail ('" & user.UserId & "');"
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            userData.Load(DataReadWrite.databaseObject.MyCommand(cmdstr).ExecuteReader)

            user.UserName = userData.Rows(0).Item("UserName")
            user.Password = wrapper.DecryptData(userData.Rows(0).Item("Password"))
            user.UserType = userData.Rows(0).Item("UserType")
            user.Department = userData.Rows(0).Item("Department")
            user.Manager = userData.Rows(0).Item("Manager")
        Catch ex As Exception
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return rpt
    End Function

    Public Overloads Shared Function Modify(ByRef user As User) As Boolean
        Dim rpt As Boolean = False
        Try
            Dim wrapper As New Encryption(My.Application.StringType)
            Dim cmdstr As String = "Update tbl_User Set UserName = '" & user.UserName & "', " _
                                    & "Password = '" & wrapper.EncryptData(user.Password) & "', " _
                                    & "UserType = '" & user.UserType & "' Where UserId = '" _
                                    & user.UserId & "'"
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            DataReadWrite.databaseObject.MyCommand(cmdstr).ExecuteNonQuery()
            rpt = True
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return rpt
    End Function

    Public Overloads Shared Function Remove(ByRef user As User) As Boolean
        Dim rpt As Boolean = False

        Try
            Dim cmdstr As String = "Delete From tbl_User Where UserId = '" & user.UserId & "'"
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            If DataReadWrite.databaseObject.MyCommand(cmdstr).ExecuteScalar = 1 Then rpt = True
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return rpt
    End Function

    Public Overloads Shared Function Add(ByRef user As User) As Boolean
        Dim rpt As Boolean = False

        Try
            Dim wrapper As New Encryption(My.Application.StringType)
            Dim cmdstr As String = "Insert into tbl_User (UserId, UserName, [Password], UserType) Values('" _
                                    & user.UserId & "','" & user.UserName & "','" & wrapper.EncryptData(user.Password) _
                                    & "','" & user.UserType & "')"
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("AddUser")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@UserId", user.UserId)
            cmd.Parameters(0).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@UserName", user.UserName)
            cmd.Parameters(1).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@Password", wrapper.EncryptData(user.Password))
            cmd.Parameters(2).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@UserType", user.UserType)
            cmd.Parameters(3).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@Department", user.Department)
            cmd.Parameters(4).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@ManagerName", user.Manager)
            cmd.Parameters(5).SqlDbType = VarChar

            rpt = cmd.ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return rpt
    End Function

    Public Overloads Shared Function NewSessionId(ByRef user As User) As Int64
        Dim sessionId As Int64 = -1

        Try
            Dim password As String = ""

            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("Select dbo.NewSessionID('" & user.UserId & "');")
            sessionId = cmd.ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return sessionId
    End Function

    Public Shared Function UserExclusivityTest(ByVal userName As String) As Short
        Dim result As Boolean = 0
        Dim cmdstr As String = ""

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            cmdstr = "SELECT Count(*) FROM tbl_User Where UserId = '" & userName & "'"
            result = DataReadWrite.databaseObject.MyCommand(cmdstr).ExecuteScalar
        Catch ex As Exception
            result = -1
            MsgBox(ex.Message)
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return result
    End Function

    Public Overloads Shared Function Remove(ByRef listOfChequeId As DataTable) As Integer
        Dim result As Integer = -1

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("RemoveCheque")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.CommandTimeout = 300

            cmd.Parameters.AddWithValue("@ListOfCheque", listOfChequeId)
            cmd.Parameters(0).SqlDbType = SqlDbType.Structured

            result = cmd.ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Data Read/Write")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return result
    End Function
    'Public Overloads Shared Function Add(ByRef loan As Loan, ByVal cheque As Cheque, ByRef user As User) As Boolean
    '    Dim rpt As Boolean = True
    '    Try
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
    '        Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("AddCheque_NonScheduled")
    '        cmd.CommandType = CommandType.StoredProcedure
    '        cmd.CommandTimeout = 300

    '        cmd.Parameters.AddWithValue("@LoanNo", loan.ID)
    '        cmd.Parameters(0).SqlDbType = SqlDbType.VarChar
    '        cmd.Parameters.AddWithValue("@ChequeNo", cheque.ChequeNumber)
    '        cmd.Parameters(1).SqlDbType = SqlDbType.VarChar
    '        cmd.Parameters.AddWithValue("@Bank", cheque.Bank)
    '        cmd.Parameters(2).SqlDbType = SqlDbType.VarChar
    '        cmd.Parameters.AddWithValue("@Branch", cheque.Branch)
    '        cmd.Parameters(2).SqlDbType = SqlDbType.VarChar
    '        cmd.Parameters.AddWithValue("@BankAccNumber", cheque.AccountNumber)
    '        cmd.Parameters(2).SqlDbType = SqlDbType.VarChar
    '        cmd.Parameters.AddWithValue("@ChqDate", cheque.ChequeDate)
    '        cmd.Parameters(2).SqlDbType = SqlDbType.DateTime
    '        cmd.Parameters.AddWithValue("@Amount", cheque.ChequeAmount)
    '        cmd.Parameters(2).SqlDbType = SqlDbType.Money
    '        cmd.Parameters.AddWithValue("@ChqStatus", cheque.Status)
    '        cmd.Parameters(2).SqlDbType = SqlDbType.VarChar
    '        cmd.Parameters.AddWithValue("@UserId", user.UserId)
    '        cmd.Parameters(2).SqlDbType = SqlDbType.VarChar
    '        'cmd.Parameters.AddWithValue("@InstlNo", cheque.InstallNumber)
    '        'cmd.Parameters(2).SqlDbType = SqlDbType.Int
    '        'cmd.Parameters.AddWithValue("@Purpose", cheque.Purpose)
    '        'cmd.Parameters(2).SqlDbType = SqlDbType.VarChar

    '        cmd.ExecuteNonQuery()
    '    Catch ex As Exception
    '        rpt = False
    '        MsgBox(ex.Message, MsgBoxStyle.Information, "Cheque")
    '    Finally
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return rpt
    'End Function

    'Public Overloads Shared Function Add(ByRef listOfCheque As DataTable, ByRef loan As Loan, ByRef user As User) As Boolean
    '    Dim rpt As Boolean = True

    '    Dim listOfInstNo As DataTable = New DataTable()
    '    Dim newcolumn As DataColumn = New DataColumn("InstNo")
    '    newcolumn.DataType = System.Type.GetType("System.Int32")
    '    listOfInstNo.Columns.Add(newcolumn)

    '    For Each row As DataRow In listOfCheque.Rows
    '        Dim newrow As DataRow = listOfInstNo.NewRow()
    '        newrow.Item(0) = row.Item(0)
    '        listOfInstNo.Rows.Add(newrow)
    '    Next

    '    Dim listOfScheduleId As DataTable = New DataTable()

    '    Try
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
    '        Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("GetScheduleIdList")
    '        cmd.CommandType = CommandType.StoredProcedure

    '        cmd.Parameters.AddWithValue("@ListOfInstNo", listOfInstNo)
    '        cmd.Parameters(0).SqlDbType = SqlDbType.Structured
    '        cmd.Parameters.AddWithValue("@LoanNo", loan.ID)
    '        cmd.Parameters(1).SqlDbType = SqlDbType.VarChar
    '        listOfScheduleId.Load(cmd.ExecuteReader)

    '        If listOfScheduleId.Rows.Count <> listOfInstNo.Rows.Count Then
    '            If MsgBox("Not all cheques can be save due to absence of payment schedule. Do you want " _
    '                      & "to continue saving part of the list?", MsgBoxStyle.YesNo, "Cheque") = MsgBoxResult.No Then
    '                rpt = False
    '                Exit Try
    '            End If
    '        End If

    '        Dim paramListOfCheque As DataTable = New DataTable()
    '        newcolumn = New DataColumn("ScheduleId")
    '        newcolumn.DataType = System.Type.GetType("System.String")
    '        paramListOfCheque.Columns.Add(newcolumn)

    '        newcolumn = New DataColumn("ChequeNo")
    '        newcolumn.DataType = System.Type.GetType("System.String")
    '        paramListOfCheque.Columns.Add(newcolumn)

    '        newcolumn = New DataColumn("Bank")
    '        newcolumn.DataType = System.Type.GetType("System.String")
    '        paramListOfCheque.Columns.Add(newcolumn)

    '        newcolumn = New DataColumn("Branch")
    '        newcolumn.DataType = System.Type.GetType("System.String")
    '        paramListOfCheque.Columns.Add(newcolumn)

    '        newcolumn = New DataColumn("AccNumber")
    '        newcolumn.DataType = System.Type.GetType("System.String")
    '        paramListOfCheque.Columns.Add(newcolumn)

    '        newcolumn = New DataColumn("ChqDate")
    '        newcolumn.DataType = System.Type.GetType("System.DateTime")
    '        paramListOfCheque.Columns.Add(newcolumn)

    '        newcolumn = New DataColumn("ChqAmount")
    '        newcolumn.DataType = System.Type.GetType("System.Decimal")
    '        paramListOfCheque.Columns.Add(newcolumn)

    '        newcolumn = New DataColumn("ChqStatus")
    '        newcolumn.DataType = System.Type.GetType("System.String")
    '        paramListOfCheque.Columns.Add(newcolumn)

    '        Dim view As DataView = New DataView(listOfScheduleId)
    '        For Each row As DataRow In listOfCheque.Rows
    '            view.RowFilter = "InstlNo = " & row.Item(0)
    '            If view.Count > 0 Then
    '                Dim newrow As DataRow = paramListOfCheque.NewRow()

    '                newrow.Item("ScheduleId") = view.Item(0).Item("ScheduleId").ToString
    '                newrow.Item("ChequeNo") = row.Item("ChqNo")
    '                newrow.Item("Bank") = row.Item("Bank")
    '                newrow.Item("Branch") = row.Item("Branch")
    '                newrow.Item("AccNumber") = row.Item("AccNumber")
    '                newrow.Item("ChqDate") = row.Item("ChqDate")
    '                newrow.Item("ChqAmount") = row.Item("Amount")
    '                newrow.Item("ChqStatus") = row.Item("Status")
    '                paramListOfCheque.Rows.Add(newrow)
    '            End If
    '        Next

    '        cmd = DataReadWrite.databaseObject.MyCommand("AddCheque")
    '        cmd.CommandType = CommandType.StoredProcedure
    '        cmd.CommandTimeout = 300

    '        cmd.Parameters.AddWithValue("@UserId", user.UserId)
    '        cmd.Parameters(0).SqlDbType = SqlDbType.VarChar
    '        cmd.Parameters.AddWithValue("@ListOfCheque", paramListOfCheque)
    '        cmd.Parameters(1).SqlDbType = SqlDbType.Structured

    '        rpt = cmd.ExecuteScalar()
    '    Catch ex As Exception
    '        rpt = False
    '        MsgBox(ex.Message)
    '    Finally
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return rpt
    'End Function

    'Public Overloads Shared Function Add(ByVal loanNo As String, ByVal purpose As String, ByVal chqAmount As Decimal, ByVal chqNumber As String, _
    '                                     ByVal chqDate As DateTime, ByVal instlFrom As Integer, ByVal instlTo As Integer, _
    '                                     ByVal bank As String, ByVal branch As String, ByVal accNumber As String, _
    '                                     ByRef user As User) As Boolean
    '    Dim rpt As Boolean = True

    '    Dim instlList As DataTable = New DataTable()
    '    Dim column As DataColumn = New DataColumn("InstlNo")
    '    column.DataType = System.Type.GetType("System.Int32")
    '    instlList.Columns.Add(column)

    '    For i As Integer = instlFrom To instlTo
    '        Dim row As DataRow = instlList.NewRow()
    '        row.Item(0) = i
    '        instlList.Rows.Add(row)
    '    Next

    '    Try
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
    '        Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("AddCheque_MultipleInstallment")
    '        cmd.CommandType = CommandType.StoredProcedure

    '        cmd.Parameters.AddWithValue("@LoanNo", loanNo)
    '        cmd.Parameters(0).SqlDbType = VarChar
    '        cmd.Parameters.AddWithValue("@Purpose", purpose)
    '        cmd.Parameters(1).SqlDbType = VarChar
    '        cmd.Parameters.AddWithValue("@ChqAmount", chqAmount)
    '        cmd.Parameters(2).SqlDbType = Money
    '        cmd.Parameters.AddWithValue("@ChqNumber", chqNumber)
    '        cmd.Parameters(3).SqlDbType = VarChar
    '        cmd.Parameters.AddWithValue("@ChqDate", chqDate)
    '        cmd.Parameters(4).SqlDbType = DateTime
    '        cmd.Parameters.AddWithValue("@Bank", bank)
    '        cmd.Parameters(5).SqlDbType = VarChar
    '        cmd.Parameters.AddWithValue("@Branch", branch)
    '        cmd.Parameters(6).SqlDbType = VarChar
    '        cmd.Parameters.AddWithValue("@AccNumber", accNumber)
    '        cmd.Parameters(7).SqlDbType = VarChar
    '        cmd.Parameters.AddWithValue("@UserId", user.UserId)
    '        cmd.Parameters(8).SqlDbType = VarChar
    '        cmd.Parameters.AddWithValue("@ListOfInstNo", instlList)
    '        cmd.Parameters(9).SqlDbType = Structured

    '        cmd.ExecuteNonQuery()
    '    Catch ex As Exception
    '        rpt = False
    '        MsgBox(ex.Message, MsgBoxStyle.Information, "Add Cheque for multiple installment")
    '    Finally
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return rpt
    'End Function

    'Public Overloads Shared Function Modify(ByRef cheque As Cheque) As Boolean
    '    Dim rpt As Boolean = True
    '    Try
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
    '        Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("ModifyCheque")
    '        cmd.CommandType = CommandType.StoredProcedure

    '        cmd.Parameters.AddWithValue("@ChequeId", cheque.ChequeId)
    '        cmd.Parameters.AddWithValue("@ChequeNo", cheque.ChequeNumber)
    '        cmd.Parameters.AddWithValue("@Bank", cheque.Bank)
    '        cmd.Parameters.AddWithValue("@Branch", cheque.Branch)
    '        cmd.Parameters.AddWithValue("@ChqDate", cheque.ChequeDate)
    '        cmd.Parameters.AddWithValue("@ChqAmount", cheque.ChequeAmount)
    '        'cmd.Parameters.AddWithValue("@ChqStatus", cheque.Status)

    '        cmd.Parameters(0).SqlDbType = SqlDbType.VarChar
    '        cmd.Parameters(1).SqlDbType = SqlDbType.VarChar
    '        cmd.Parameters(2).SqlDbType = SqlDbType.VarChar
    '        cmd.Parameters(3).SqlDbType = SqlDbType.VarChar
    '        cmd.Parameters(4).SqlDbType = SqlDbType.DateTime
    '        cmd.Parameters(5).SqlDbType = SqlDbType.Money
    '        'cmd.Parameters(6).SqlDbType = SqlDbType.VarChar

    '        cmd.ExecuteNonQuery()
    '    Catch ex As Exception
    '        rpt = False
    '        MsgBox(ex.Message)
    '    Finally
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return rpt
    'End Function

    Public Shared Function CustomerLoanRelation(ByVal loanno As String, ByVal customerId As String, ByVal customerName As String) As DataTable
        Dim table As DataTable = New DataTable

        Dim srcString As String = ""
        If loanno <> "" Then
            srcString = "LoanNo Like '%" & loanno & "%'"
        ElseIf customerId <> "" Then
            srcString = "CustomerId Like '%" & customerId & "%'"
        ElseIf customerName <> "" Then
            srcString = "Name Like '%" & customerName & "%'"
        End If

        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DM01F201001.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText)
            queryText = queryText.Replace("@@SearchCondition", srcString)

            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            table.Load(DataReadWrite.databaseObject.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return table
    End Function

    'Public Shared Function LatestBacklogChequeSerialNumber(ByRef loan As Loan, ByVal purpose As String) As Integer
    '    Dim latestChequeSerial As Integer = 0
    '    Try
    '        Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DM01F401003.ENC")
    '        Dim cipherText = fileReader.ReadToEnd
    '        fileReader.Close()

    '        Dim wrapper As New Encryption(My.Application.StringType)
    '        Dim queryText As String = wrapper.DecryptData(cipherText)

    '        queryText = queryText.Replace("@@LoanNo", loan.ID)
    '        queryText = queryText.Replace("@@Purpose", purpose)

    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
    '        latestChequeSerial = DataReadWrite.databaseObject.MyCommand(queryText).ExecuteScalar
    '    Catch ex As Exception
    '        MsgBox(ex.Message, MsgBoxStyle.Information, "Add Cheque")
    '        latestChequeSerial = -1
    '    Finally
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return latestChequeSerial
    'End Function

    'Public Shared Function NumberOfSchedule(ByRef loan As Loan) As Integer
    '    Dim count As Integer = -1

    '    Try
    '        Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DM01F401004.ENC")
    '        Dim cipherText = fileReader.ReadToEnd
    '        fileReader.Close()

    '        Dim wrapper As New Encryption(My.Application.StringType)
    '        Dim queryText As String = wrapper.DecryptData(cipherText)
    '        queryText = queryText.Replace("@@LoanNo", loan.ID)

    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
    '        count = DataReadWrite.databaseObject.MyCommand(queryText).ExecuteScalar
    '    Catch ex As Exception
    '        MsgBox(ex.Message, MsgBoxStyle.Information, "Cheque")
    '    Finally
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return count
    'End Function

    Public Shared Function MarkDishonor(ByVal listOfCheque As DataTable) As Boolean
        Dim rpt As Boolean = False

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("ChequeReturn")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@ListOfReturnCheque", listOfCheque)
            cmd.Parameters(0).SqlDbType = SqlDbType.Structured

            cmd.ExecuteNonQuery()

            rpt = True
        Catch ex As Exception
            rpt = False
            MsgBox(ex.Message, MsgBoxStyle.Information, "Cheque Dishonour")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return rpt
    End Function

    Public Shared Function CanceledChequeSummary(ByRef loan As Loan) As DataTable
        Dim list As DataTable = New DataTable

        Try
            Dim queryText As String = "Select * From ChequeCancelSummary('" & loan.ID & "')"

            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            list.Load(DataReadWrite.databaseObject.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            list = Nothing
            MsgBox(ex.Message, MsgBoxStyle.Information, "Canceled Cheque Summary")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return list
    End Function

    Public Shared Function ChequeCancel(ByVal listOfCanceledCheque As DataTable, ByRef user As User, ByVal remarks As String) As Boolean
        Dim rpt As Boolean = False

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("ChequeCancelation")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@ListOfChequeId", listOfCanceledCheque)
            cmd.Parameters(0).SqlDbType = SqlDbType.Structured

            cmd.Parameters.AddWithValue("@UserId", user.UserId)
            cmd.Parameters(1).SqlDbType = SqlDbType.VarChar

            cmd.Parameters.AddWithValue("@Remarks", remarks)
            cmd.Parameters(2).SqlDbType = SqlDbType.VarChar

            cmd.ExecuteNonQuery()
            rpt = True
        Catch ex As Exception
            rpt = False
            MsgBox(ex.Message, MsgBoxStyle.Information, "Cheque Cancelation")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return rpt
    End Function

    Public Shared Function ReceivedChequeSummary(ByRef loan As Loan) As DataTable
        Dim list As DataTable = New DataTable

        If loan IsNot Nothing Then
            Try
                Dim queryText As String = "Select * From dbo.ChequeAcknowledgement('" & loan.ID & "');"

                If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
                list.Load(DataReadWrite.databaseObject.MyCommand(queryText).ExecuteReader)
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Information, "Error!")
            Finally
                If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
            End Try
        End If


        Return list
    End Function

    Public Overloads Shared Function OverdueList(Optional ByVal fromdate As String = "", Optional ByVal todate As String = "") As DataTable
        Dim list As DataTable = New DataTable()
        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DM01F507001.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText)
            queryText = queryText.Replace("@FDate", fromdate)
            queryText = queryText.Replace("@TDate", todate)

            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            list.Load(DataReadWrite.databaseObject.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            list = Nothing
            MsgBox(ex.Message, MsgBoxStyle.Information, "Overdue List")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return list
    End Function

    Public Shared Function OverdueSummary(ByVal productionDate As DateTime) As DataTable
        Dim list As DataTable = New DataTable

        Try
            Dim query As String = "Select A.LoanNo, B.CustomerId, B.ClientName CustomerName, A.NoOfOverdue OverdueNumber, " _
                                    & "A.TotalOverdueAmount OverdueAmount, B.GroupName ProductName, B.BranchName " _
                                    & "From OverdueList('" & productionDate & "') A join viewClientInformation B On A.LoanNo = B.LoanNo " _
                                    & "Order By Case When IsNumeric(A.LoanNo) = 1 Then Convert(Int, A.LoanNo) Else 0 End;"

            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            list.Load(DataReadWrite.databaseObject.MyCommand(query).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Data Read/Write")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return list
    End Function

    Public Shared Function OverdueDetails(ByVal productionDate As DateTime, ByVal loanNo As String) As DataTable
        Dim list As DataTable = New DataTable()

        Try
            Dim query As String = "Select OverdueDate, [State], OverdueType, Amount From OverdueDetail('" _
                                    & productionDate & "','" & loanNo & "');"
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            list.Load(DataReadWrite.databaseObject.MyCommand(query).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Data Read/Write")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return list
    End Function
    Public Shared Function FindCheque(ByVal loanno As String, ByVal instl As Integer) As Integer
        Dim result As Integer = -1

        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DM01F507002.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText)
            queryText = queryText.Replace("@LoanNo", loanno)
            queryText = queryText.Replace("@InstlNo", instl)

            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            result = DataReadWrite.databaseObject.MyCommand(queryText).ExecuteScalar
        Catch ex As Exception
            result = -1
            MsgBox(ex.Message, MsgBoxStyle.Information, "Find Cheque")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return result
    End Function

    Public Shared Function MarkOverduePaid(ByVal loanno As String, ByVal instlNo As Integer, _
                                           ByVal payMode As String) As Boolean
        Dim rpt As Boolean = False

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("MarkOverduePaid")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@LoanNo", loanno)
            cmd.Parameters(0).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@InstallNo", instlNo)
            cmd.Parameters(1).SqlDbType = Int
            cmd.Parameters.AddWithValue("@PayMode", payMode)
            cmd.Parameters(2).SqlDbType = VarChar

            cmd.ExecuteNonQuery()
            rpt = True
        Catch ex As Exception
            rpt = False
            MsgBox(ex.Message, MsgBoxStyle.Information, "Mark Overdue as Paid")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return rpt
    End Function

    Public Shared Function NoChequeList(ByVal fromDate As DateTime, ByVal toDate As DateTime) As DataTable
        Dim list As DataTable = New DataTable

        Try
            Dim queryText As String = "Select * From dbo.NoChequeList('" & fromDate.Date & "','" & toDate.Date & "')"

            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            list.Load(DataReadWrite.databaseObject.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Data Read/Write")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return list
    End Function

    Public Shared Function ContactList(ByVal listOfLoan As DataTable) As DataTable
        Dim list As DataTable = New DataTable()

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim command As SqlCommand = DataReadWrite.databaseObject.MyCommand("NoCheque_Contact")
            command.CommandType = CommandType.StoredProcedure

            command.Parameters.AddWithValue("@ListOfLoan", listOfLoan)
            command.Parameters(0).SqlDbType = Structured

            list.Load(command.ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Data Read/Write")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return list
    End Function

    Public Shared Function OverdueResultedFromChequeShortage(ByVal scheduleList As DataTable) As Boolean
        Dim rpt As Boolean = True
        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("OverdueFromNoCheque")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@ListOfSchedule", scheduleList)
            cmd.Parameters(0).SqlDbType = Structured

            cmd.ExecuteNonQuery()
        Catch ex As Exception
            rpt = False
            MsgBox(ex.Message, MsgBoxStyle.Information, "Mark Overdue")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return rpt
    End Function

    Public Overloads Shared Function DishonoredChequeList(ByVal loanno As String) As DataTable
        Dim dataList As DataTable = New DataTable()

        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DM01F509002.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText)
            queryText = queryText.Replace("LoanNumber", loanno)
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            dataList.Load(DataReadWrite.databaseObject.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Dishonored List")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return dataList
    End Function

    'Public Overloads Shared Function DishonoredChequeList(ByVal monthdate As DateTime) As DataTable
    '    Dim dataList As DataTable = New DataTable()

    '    Try
    '        Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DM01F509001.ENC")
    '        Dim cipherText = fileReader.ReadToEnd
    '        fileReader.Close()

    '        Dim wrapper As New Encryption(My.Application.StringType)
    '        Dim queryText As String = wrapper.DecryptData(cipherText)
    '        queryText = queryText.Replace("MonthDate", monthdate)
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
    '        dataList.Load(DataReadWrite.databaseObject.MyCommand(queryText).ExecuteReader)
    '    Catch ex As Exception
    '        MsgBox(ex.Message, MsgBoxStyle.Information, "Dishonored List")
    '    Finally
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return dataList
    'End Function
    'DM01F509001.ENC
    Public Shared Function ChequeResendRequest(ByRef chequeList As DataTable, ByVal promiseDate As DateTime, ByRef user As User) As Boolean
        Dim rpt As Boolean = True
        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("ChequeResendRequest")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@ChequeIdList", chequeList)
            cmd.Parameters(0).SqlDbType = Structured
            cmd.Parameters.AddWithValue("@PromisedDate", promiseDate)
            cmd.Parameters(1).SqlDbType = DateTime
            cmd.Parameters.AddWithValue("@UserId", user.UserId)
            cmd.Parameters(2).SqlDbType = VarChar

            cmd.ExecuteNonQuery()
        Catch ex As Exception
            rpt = False
            MsgBox(ex.Message, MsgBoxStyle.Information, "Cheque Resend Request")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try
        Return rpt
    End Function

    Public Shared Function ClientInformationForFollowup(ByRef loanNo As String) As DataTable
        Dim datatable As DataTable = New DataTable()
        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DM01F510001.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText)
            queryText = queryText.Replace("0000", loanNo)

            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            datatable.Load(DataReadWrite.databaseObject.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Recovery Followup")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try
        Return datatable
    End Function
    Public Shared Function PaymentBehaviorForRecovery(ByVal loanno As String) As DataTable
        Dim datatable As DataTable = New DataTable()
        Try
            Dim queryText As String = "Select * From dbo.LoanSummary_Followup('" & loanno & "')"

            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            datatable.Load(DataReadWrite.databaseObject.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Recovery Followup")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try
        Return datatable
    End Function

    Public Shared Function Followup_DishonoredChequeList(ByVal startdate As DateTime, ByVal enddate As DateTime) As DataTable
        Dim list As DataTable = New DataTable()

        Try
            Dim queryText As String = "Select * From dbo.DishonoredChequeList('" & startdate.Date & "','" & enddate.Date & "') " _
                                        & "Order By Case When IsNumeric(LoanNo) = 1 Then Convert(Int, LoanNo) Else 0 End"

            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            list.Load(DataReadWrite.databaseObject.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "DataManip: Function - Followup_DishonoredChequeList")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return list
    End Function

    Public Shared Function Followup_AddFollowup(ByVal followupId As Integer, ByVal chequeId As String, ByVal contactMode As String, _
                                                ByVal contactWith As String, ByVal discussionDetails As String, ByVal outcome As String, _
                                                ByVal promiseDate As DateTime, ByVal user As User) As Boolean
        Dim rpt As Boolean = True

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("AddFollowup")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@FollowupId", followupId)
            cmd.Parameters(0).SqlDbType = Int
            cmd.Parameters.AddWithValue("@ChequeId", chequeId)
            cmd.Parameters(1).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@ContactMode", contactMode)
            cmd.Parameters(2).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@ContactWith", contactWith)
            cmd.Parameters(3).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@DiscussionDetails", discussionDetails)
            cmd.Parameters(4).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@Outcome", outcome)
            cmd.Parameters(5).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@PromiseDate", promiseDate)
            cmd.Parameters(6).SqlDbType = DateTime
            cmd.Parameters.AddWithValue("@UserId", user.UserId)

            cmd.ExecuteNonQuery()


        Catch ex As Exception
            rpt = False
            MsgBox(ex.Message, MsgBoxStyle.Information, "DataManip: Function - Followup_AddFollowup")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try
        Return rpt
    End Function

    Public Shared Function RatesOfActiveLoans() As DataTable
        Dim list As DataTable = New DataTable

        Try
            Dim fileReader As System.IO.StreamReader = System.IO.File.OpenText(My.Application.Info.DirectoryPath + "\Query\DM01F006005.ENC")
            Dim cipherText = fileReader.ReadToEnd
            fileReader.Close()

            Dim wrapper As New Encryption(My.Application.StringType)
            Dim queryText As String = wrapper.DecryptData(cipherText)

            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            list.Load(DataReadWrite.databaseObject.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "DataManip: Function - RatesOfActiveLoans")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return list
    End Function

    Public Overloads Shared Function FindLoanList(ByVal rate As Decimal) As DataTable
        Dim list As DataTable = New DataTable

        Try
            Dim queryText As String = "Select A.LoanNo From dbo.FindLiveLoanList_Rate(" & rate.ToString & ") A " & _
                                        "Order By Case When IsNumeric(A.LoanNo) = 1 Then A.LoanNo Else 0 End;"
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            list.Load(DataReadWrite.databaseObject.MyCommand(queryText).ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Data Read/Write: Loan List")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return list
    End Function

    Public Overloads Shared Function OutstandingList(ByVal existingRate As Decimal) As DataTable
        Dim outstdTable As DataTable = New DataTable()

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("DueExcludedPrincipalOutstanding")
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandTimeout = 300
            cmd.Parameters.AddWithValue("@ExistingRate", existingRate)
            cmd.Parameters(0).SqlDbType = [Decimal]

            outstdTable.Load(cmd.ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "DataManip: Function - OutstandingList")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return outstdTable
    End Function

    Public Overloads Shared Function OutstandingList(ByRef loan As Loan, ByVal [date] As DateTime) As DataTable
        Dim list As DataTable = New DataTable

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            list.Load(DataReadWrite.databaseObject.MyCommand("Select * From dbo.AccountingOutstanding('" _
                                             & loan.ID & "', '" & [date].Date & "');").ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "DataManip: Outstanding")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return list
    End Function


    'Function used for rescheduling
    Public Shared Function RemainingLoanTerm(ByRef listOfLoan As DataTable) As DataTable
        Dim lstRemainingTerm As DataTable = New DataTable()

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = New SqlCommand("RemainingLoanTerm", DataReadWrite.databaseObject.MyConnection)
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@ListOfLoan", listOfLoan)
            cmd.Parameters(0).SqlDbType = Structured

            lstRemainingTerm.Load(cmd.ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return lstRemainingTerm
    End Function


    Public Shared Function AddRescheduleData(ByVal loanno As String, ByVal newTerm As Integer, ByVal newEmi As Double, ByVal newRate As Decimal) As Boolean
        Dim rpt As Boolean = False
        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = New SqlCommand("AddRescheduleInfo", DataReadWrite.databaseObject.MyConnection)
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@LoanNo", loanno)
            cmd.Parameters(0).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@NewLoanTerm", newTerm)
            cmd.Parameters(1).SqlDbType = Int
            cmd.Parameters.AddWithValue("@NewISize", newEmi)
            cmd.Parameters(2).SqlDbType = Money
            cmd.Parameters.AddWithValue("@NewRate", newRate)
            cmd.Parameters(3).SqlDbType = [Decimal]

            rpt = cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return rpt
    End Function

    Public Overloads Shared Function Add(ByRef userLog As UserLog) As Boolean
        Dim rslt As Boolean = False
        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("AddUserLog")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@SessionId", userLog.User.SessionId)
            cmd.Parameters(0).SqlDbType = BigInt
            cmd.Parameters.AddWithValue("@UserId", userLog.User.UserId)
            cmd.Parameters(1).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@TaskId", userLog.Task.TaskId)
            cmd.Parameters(2).SqlDbType = Int
            cmd.Parameters.AddWithValue("@Detail", userLog.Detail)
            cmd.Parameters(3).SqlDbType = VarChar

            rslt = cmd.ExecuteScalar
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return rslt
    End Function

    Public Shared Function TaskList(ByRef user As User) As List(Of UserTask)
        Dim listOfUserTask As List(Of UserTask) = New List(Of UserTask)

        Try
            Dim list As DataTable = New DataTable()

            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("Select * From dbo.PermitedTaskList('" & user.UserId & "');")
            list.Load(cmd.ExecuteReader)

            For Each row As DataRow In list.Rows()
                listOfUserTask.Add(New UserTask(New Task(row.Item(0).ToString, row.Item(1).ToString), row.Item(2), row.Item(3)))
            Next
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return listOfUserTask
    End Function

    Public Shared Function Grant(ByVal permissionSeekerId As String, ByVal permissionList As DataTable, ByRef permissionGiver As User) As Boolean
        Dim rslt As Boolean = False
        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("AddPermission")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@PermissionSeekerId", permissionSeekerId)
            cmd.Parameters(0).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@PermittedTaskList", permissionList)
            cmd.Parameters(1).SqlDbType = Structured
            cmd.Parameters.AddWithValue("@PermissionGiverId", permissionGiver.UserId)
            cmd.Parameters(2).SqlDbType = VarChar

            rslt = cmd.ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Domain: Function - Grant")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return rslt
    End Function

    Public Overloads Shared Function CashPayment(ByVal loanNo As String, ByVal paymentBySelf As Boolean, ByVal paymentBy As String, _
                                                 ByVal address As String, ByVal phone As String, ByRef paymentList As DataTable, _
                                                 ByVal depositBank As String, ByRef user As User) As Integer
        Dim result As Integer = 0

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("CashPayment")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@LoanNo", loanNo)
            cmd.Parameters(0).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@PaymentBySelf", paymentBySelf)
            cmd.Parameters(1).SqlDbType = Bit
            cmd.Parameters.AddWithValue("@PaymentBy", paymentBy)
            cmd.Parameters(2).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@Address", address)
            cmd.Parameters(3).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@Phone", phone)
            cmd.Parameters(4).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@PaymentList", paymentList)
            cmd.Parameters(5).SqlDbType = Structured
            cmd.Parameters.AddWithValue("@DepositBank", depositBank)
            cmd.Parameters(6).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@ReceivedBy", user.UserId)
            cmd.Parameters(7).SqlDbType = VarChar

            result = cmd.ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "DataManip: Function - CashPayment")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return result
    End Function

    Public Overloads Shared Function PaymentList(ByRef loan As Loan) As DataTable
        Dim list As DataTable = New DataTable()

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            list.Load(DataReadWrite.databaseObject.MyCommand("Select * From dbo.PaymentList('" & loan.ID & "')").ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "DataManip: Payment List")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try
        Return list
    End Function

    Public Overloads Shared Function PrePayment(ByRef user As User, ByRef loan As Loan, ByVal payMode As String, ByVal tokenId As String, ByVal paymentList As DataTable, ByVal depositBank As String) As Boolean
        Dim rslt As Boolean = False

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("PrePayment")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@LoanNo", loan.ID)
            cmd.Parameters(0).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@PayMode", payMode)
            cmd.Parameters(1).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@PaymentList", paymentList)
            cmd.Parameters(2).SqlDbType = Structured
            cmd.Parameters.AddWithValue("@DepostBank", depositBank)
            cmd.Parameters(3).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@ProductName", loan.ProductGroupName)
            cmd.Parameters(4).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@TokenId", tokenId)
            cmd.Parameters(5).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@UserId", user.UserId)
            cmd.Parameters(6).SqlDbType = VarChar

            rslt = cmd.ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "DataManip: Prepayment")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return rslt
    End Function

    Public Overloads Shared Function InterestSuspense(ByVal prdDate As DateTime) As DataTable
        Dim list As DataTable = New DataTable

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            list.Load(DataReadWrite.databaseObject.MyCommand("Select * From Dbo.SuspenseAmount('" & prdDate & "')").ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "DataManip: InterestSuspense")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return list
    End Function

    Public Overloads Shared Function InterestSuspense(ByVal list As DataTable) As Integer
        Dim rlst As Integer = 0

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("InterestSuspense")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@SuspenseAmountList", list)
            cmd.Parameters(0).SqlDbType = Structured

            rlst = cmd.ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Datamanip: InterestSuspense")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return rlst
    End Function
    'Select * From Dbo.ReverseSuspenseAmount('3/22/2012')'
    Public Overloads Shared Function ReverseInterestSuspense(ByVal prdDate As DateTime) As DataTable
        Dim list As DataTable = New DataTable

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            list.Load(DataReadWrite.databaseObject.MyCommand("Select * From Dbo.ReverseSuspenseAmount('" & prdDate & "')").ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "DataManip: ReverseInterestSuspense")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return list
    End Function

    Public Overloads Shared Function ReverseInterestSuspense(ByVal list As DataTable) As Integer
        Dim rlst As Integer = 0

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("ReverseSuspense")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@SuspenseAmountList", list)
            cmd.Parameters(0).SqlDbType = Structured

            rlst = cmd.ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Datamanip: InterestSuspense")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return rlst
    End Function
    Public Overloads Shared Function DelayedInterest(ByVal productionDate As Date) As Boolean
        Dim result As Boolean = False

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("Select dbo.DelayedInterestPosted('" & productionDate.Date & "');")
            result = cmd.ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Datamanip: Delayed Interest")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return result
    End Function

    Public Overloads Shared Function DelayedInterest(ByVal prdDate As DateTime, ByVal interestRate As Decimal) As DataTable
        Dim list As DataTable = New DataTable

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            list.Load(DataReadWrite.databaseObject.MyCommand("Select * From Dbo.DelayedInterestCalculation('" & prdDate & "'," & interestRate.ToString() & ")").ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "DataManip: DelayedInterest")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return list
    End Function

    Public Overloads Shared Function DelayedInterest(ByVal list As DataTable, ByRef user As User) As Integer
        Dim rlst As Integer = 0

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("DelayedInterest")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@DelayedInterest", list)
            cmd.Parameters(0).SqlDbType = Structured

            cmd.Parameters.AddWithValue("@PostBy", user.UserId)
            cmd.Parameters(1).SqlDbType = VarChar

            rlst = cmd.ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Datamanip: DelayedInterest")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return rlst
    End Function

    'Public Shared Function SchedulingOutstanding(ByRef loan As Loan) As Double
    '    Dim outstanding As Double = 0.0

    '    Try
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
    '        outstanding = DataReadWrite.databaseObject.MyCommand("Select Sum(A.Amount) - B.CutOffAmount From tbl_Disbursement A " _
    '                                             & "Join tbl_CutOffAmount B on A.LoanNo = B.LoanNo " _
    '                                             & "And A.LoanNo = '" & loan.ID & "' Group By A.LoanNo, B.CutOffAmount;").ExecuteScalar
    '    Catch ex As Exception
    '        MsgBox(ex.Message, MsgBoxStyle.Information, "DataManip: ScheduleingOutstanding")
    '    Finally
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
    '    End Try

    '    Return outstanding
    'End Function

    Public Overloads Shared Function StateChange(ByRef loan As Loan, ByVal newState As Integer, ByVal effectDate As DateTime, ByRef user As User) As Integer
        Dim rslt As Integer = 0

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("StateChange")
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandTimeout = 300

            cmd.Parameters.AddWithValue("@LoanNo", loan.ID)
            cmd.Parameters(0).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@OldState", loan.LoanStatus)
            cmd.Parameters(1).SqlDbType = Int
            cmd.Parameters.AddWithValue("@NewState", newState)
            cmd.Parameters(2).SqlDbType = Int
            cmd.Parameters.AddWithValue("@EffectDate", effectDate)
            cmd.Parameters(3).SqlDbType = DateTime
            cmd.Parameters.AddWithValue("@ChangedBy", user.UserId)
            cmd.Parameters(4).SqlDbType = VarChar

            rslt = cmd.ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Datamanip: StateChange")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return rslt
    End Function

    Public Shared Function PemiOrIdcpLoanBasic(ByVal receivableDate As DateTime) As DataTable
        Dim list As DataTable = New DataTable()

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            list.Load(DataReadWrite.databaseObject.MyCommand("Select * From dbo.PemiOrIdcpLoanBasics('" & receivableDate.Date & "');").ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Datamanip: PemiOrIdcpInterest")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return list
    End Function

    Public Shared Function PemiOrIdcpAmountList(ByVal LoanNo As String) As DataTable
        Dim list As DataTable = New DataTable
        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            list.Load(DataReadWrite.databaseObject.MyCommand("Select * From dbo.PemiOrIdcpAmount('" & LoanNo _
                                             & "') Order By [Disburse Date]").ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Datamanip: PemiOrIdcpAmountList")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try
        Return list
    End Function

    Public Shared Function PemiOrIdcpSchedule(ByVal loanNo As String, ByVal amount As Decimal, ByVal intEndDate As DateTime, _
                                              ByRef user As User) As Integer
        Dim result As Integer = -1

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("PemiOrIdcpSchedule")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@LoanNo", loanNo)
            cmd.Parameters(0).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@Amount", amount)
            cmd.Parameters(1).SqlDbType = Money
            cmd.Parameters.AddWithValue("@IntEndDate", intEndDate)
            cmd.Parameters(2).SqlDbType = DateTime
            cmd.Parameters.AddWithValue("@UserId", user.UserId)
            cmd.Parameters(3).SqlDbType = VarChar

            result = cmd.ExecuteScalar
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Datamanip: PemiOrIdcpSchedule")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return result
    End Function

    'Public Shared Function ReadNonScheduledCheque(ByRef loan As Loan) As List(Of Cheque)
    '    Dim listOfCheque As List(Of Cheque) = New List(Of Cheque)
    '    Dim chqTable As DataTable = New DataTable()

    '    Try
    '        Dim query As String = "Select * From dbo.NonScheduledCheque('" & loan.ID & "')"
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
    '        chqTable.Load(DataReadWrite.databaseObject.MyCommand(query).ExecuteReader)
    '    Catch ex As Exception
    '        MsgBox(ex.Message, MsgBoxStyle.Information, "Non-Scheduled Cheque")
    '    Finally
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
    '    End Try

    '    If chqTable.Rows.Count > 0 Then
    '        For Each row As DataRow In chqTable.Rows
    '            Dim cheque As Cheque = New Cheque()
    '            cheque.SetRefLoan(loan)
    '            cheque.ChequeId = row.Item("ChequeId")
    '            cheque.Bank = row.Item("Bank")
    '            cheque.ChequeDate = row.Item("ChqDate")
    '            cheque.ChequeAmount = row.Item("Amount")
    '            cheque.Branch = row.Item("Branch")
    '            cheque.AccountNumber = row.Item("BankAccNumber")
    '            cheque.ChequeNumber = row.Item("ChequeNo")
    '            'cheque.Purpose = row.Item("Purpose")
    '            cheque.SetStatus(row.Item("ChqStatus"))
    '            cheque.ReceivedBy = row.Item("ReceivedBy")
    '            cheque.ReceivedDate = row.Item("ReceiveDate")
    '            listOfCheque.Add(cheque)
    '        Next
    '    End If

    '    Return listOfCheque
    'End Function

    'Public Shared Function WriteNonScheduledCheque(ByRef listOfCheque As List(Of Cheque)) As Integer
    '    Dim result As Integer = 0

    '    Dim list As DataTable = New DataTable()
    '    Dim newCol As DataColumn = New DataColumn("LoanNo")
    '    newCol.DataType = System.Type.GetType("System.String")
    '    list.Columns.Add(newCol)

    '    newCol = New DataColumn("Purpose")
    '    newCol.DataType = System.Type.GetType("System.String")
    '    list.Columns.Add(newCol)

    '    newCol = New DataColumn("ChequeNo")
    '    newCol.DataType = System.Type.GetType("System.String")
    '    list.Columns.Add(newCol)

    '    newCol = New DataColumn("Bank")
    '    newCol.DataType = System.Type.GetType("System.String")
    '    list.Columns.Add(newCol)

    '    newCol = New DataColumn("Branch")
    '    newCol.DataType = System.Type.GetType("System.String")
    '    list.Columns.Add(newCol)

    '    newCol = New DataColumn("AccNumber")
    '    newCol.DataType = System.Type.GetType("System.String")
    '    list.Columns.Add(newCol)

    '    newCol = New DataColumn("ChqDate")
    '    newCol.DataType = System.Type.GetType("System.DateTime")
    '    list.Columns.Add(newCol)

    '    newCol = New DataColumn("ChqAmount")
    '    newCol.DataType = System.Type.GetType("System.Double")
    '    list.Columns.Add(newCol)

    '    newCol = New DataColumn("ChqStatus")
    '    newCol.DataType = System.Type.GetType("System.String")
    '    list.Columns.Add(newCol)

    '    newCol = New DataColumn("ReceivedBy")
    '    newCol.DataType = System.Type.GetType("System.String")
    '    list.Columns.Add(newCol)

    '    newCol = New DataColumn("ReceiveDate")
    '    newCol.DataType = System.Type.GetType("System.DateTime")
    '    list.Columns.Add(newCol)

    '    For Each cheque As Cheque In listOfCheque
    '        Dim newrow As DataRow = list.NewRow()
    '        newrow.Item("LoanNo") = cheque.RefLoan.ID
    '        'newrow.Item("Purpose") = cheque.Purpose
    '        newrow.Item("ChequeNo") = cheque.ChequeNumber
    '        newrow.Item("Bank") = cheque.Bank
    '        newrow.Item("Branch") = cheque.Branch
    '        newrow.Item("AccNumber") = cheque.AccountNumber
    '        newrow.Item("ChqDate") = cheque.ChequeDate
    '        newrow.Item("ChqAmount") = cheque.ChequeAmount
    '        newrow.Item("ChqStatus") = cheque.Status
    '        newrow.Item("ReceivedBy") = cheque.ReceivedBy
    '        newrow.Item("ReceiveDate") = cheque.ReceivedDate
    '        list.Rows.Add(newrow)
    '    Next

    '    Try

    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
    '        Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("AddNonScheduledCheque")
    '        cmd.CommandType = CommandType.StoredProcedure

    '        cmd.Parameters.AddWithValue("@ChequeList", list)
    '        cmd.Parameters(0).SqlDbType = Structured

    '        result = cmd.ExecuteScalar()
    '    Catch ex As Exception
    '    Finally
    '        If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
    '    End Try
    '    Return result
    'End Function

    Public Shared Function OutstandingReconciliation(ByVal productionDate As DateTime) As DataTable
        Dim table As DataTable = New DataTable()
        Dim lastDateOfMonth As DateTime = DateSerial(productionDate.Year, productionDate.Month + 1, 0)

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("LoanYearEndReconciliation")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@ProductionDate", lastDateOfMonth)
            cmd.Parameters(0).SqlDbType = DateTime

            table.Load(cmd.ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Data Read/Write")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try
        Return table
    End Function

    Public Shared Function OverdueManipulationRecord(ByRef loan As Loan, ByVal mode As String) As DataTable
        Dim list As DataTable = New DataTable()

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            list.Load(DataReadWrite.databaseObject.MyCommand("Select * From dbo.OverdueManipulationRecord('" & _
                                                 loan.ID & "','" & mode & "');").ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "DataReadWrite")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return list
    End Function

    Public Shared Function OverdueManipulation(ByVal loan As Loan, ByVal listOfSchedule As DataTable, _
                                               ByVal mode As String, ByVal cause As String, _
                                               ByVal cngDate As DateTime, ByRef user As User) As Int32
        Dim result As Int32 = -1

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("OverdueManipulation")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@LoanNo", loan.ID)
            cmd.Parameters(0).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@ListOfSchedule", listOfSchedule)
            cmd.Parameters(1).SqlDbType = Structured
            cmd.Parameters.AddWithValue("@Mode", mode)
            cmd.Parameters(2).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@Cause", cause)
            cmd.Parameters(3).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@Date", cngDate)
            cmd.Parameters(4).SqlDbType = DateTime
            cmd.Parameters.AddWithValue("@UserId", user.UserId)
            cmd.Parameters(4).SqlDbType = VarChar

            result = cmd.ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "DataReadWrite: Overdue Manipulation")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return result
    End Function

    Public Shared Function AddPaymentAdjustment(ByRef loan As Loan, ByVal type As Integer, ByVal mode As String, _
                                                ByVal [date] As DateTime, ByVal tokenId As String, ByVal amount As Double, _
                                                ByRef user As User) As Integer

        Dim result As Integer = -1

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("AddPaymentAdjustment")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@LoanNo", loan.ID)
            cmd.Parameters(0).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@Date", [date])
            cmd.Parameters(1).SqlDbType = DateTime
            cmd.Parameters.AddWithValue("@PaymentType", type)
            cmd.Parameters(2).SqlDbType = Int
            cmd.Parameters.AddWithValue("@PaymentMode", mode)
            cmd.Parameters(3).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@PaymentTokenId", tokenId)
            cmd.Parameters(4).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@Amount", amount)
            cmd.Parameters(5).SqlDbType = Money
            cmd.Parameters.AddWithValue("@UserId", user.UserId)
            cmd.Parameters(6).SqlDbType = VarChar

            result = cmd.ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Data Read/Write: Payment Adjustment")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return result
    End Function

    Public Shared Function AddPaymentAdjustment(ByRef adjustment As ScheduleAdjustment, ByRef user As User) As Integer

        Dim result As Integer = -1

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("AddPaymentAdjustment")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@LoanNo", adjustment.GetRefLoan.ID)
            cmd.Parameters(0).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@Date", adjustment.[Date])
            cmd.Parameters(1).SqlDbType = DateTime
            cmd.Parameters.AddWithValue("@PaymentType", adjustment.AdjustmentType)
            cmd.Parameters(2).SqlDbType = Int
            cmd.Parameters.AddWithValue("@PaymentMode", adjustment.mode)
            cmd.Parameters(3).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@PaymentTokenId", adjustment.TokenId)
            cmd.Parameters(4).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@Amount", adjustment.Amount)
            cmd.Parameters(5).SqlDbType = Money
            cmd.Parameters.AddWithValue("@UserId", user.UserId)
            cmd.Parameters(6).SqlDbType = VarChar

            result = cmd.ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Data Read/Write: Payment Adjustment")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return result
    End Function

    Public Shared Function SaveCheque_SingleScheduled(ByRef loan As Loan, ByRef user As User, ByRef listOfCheque As DataTable) As Int32
        Dim result As Int32 = -1

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("AddCheque_SingleScheduled")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@LoanNo", loan.ID)
            cmd.Parameters(0).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@UserId", user.UserId)
            cmd.Parameters(1).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@ListOfCheque", listOfCheque)
            cmd.Parameters(2).SqlDbType = SqlDbType.Structured

            result = cmd.ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Data Read/Write")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return result
    End Function

    Public Shared Function SaveCheque_MultipleScheduled(ByRef loan As Loan, ByRef user As User, ByRef listOfcheque As DataTable) As Int32
        Dim result As Int32 = -1

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("AddCheque_MultipleScheduled")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@LoanNo", loan.ID)
            cmd.Parameters(0).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@UserId", user.UserId)
            cmd.Parameters(1).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@ListOfCheque", listOfcheque)
            cmd.Parameters(2).SqlDbType = SqlDbType.Structured

            result = cmd.ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Data Read/Write")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return result
    End Function

    Public Shared Function SaveCheque_NonScheduled(ByRef loan As Loan, ByRef user As User, ByRef listOfCheque As DataTable) As Int32
        Dim result As Int32 = -1

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("AddCheque_NonScheduled")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@LoanNo", loan.ID)
            cmd.Parameters(0).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@UserId", user.UserId)
            cmd.Parameters(1).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@ListOfCheque", listOfCheque)
            cmd.Parameters(2).SqlDbType = SqlDbType.Structured

            result = cmd.ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Data Read/Write")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return result
    End Function

    Public Shared Function EditCheque(ByRef user As User, ByRef listOfCheque As DataTable) As Boolean
        Dim result As Boolean = False

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim cmd As SqlCommand = DataReadWrite.databaseObject.MyCommand("EditCheque")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@UserId", user.UserId)
            cmd.Parameters(0).SqlDbType = VarChar
            cmd.Parameters.AddWithValue("@ListOfCheque", listOfCheque)
            cmd.Parameters(1).SqlDbType = SqlDbType.Structured

            result = cmd.ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Data Read/Write")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return result
    End Function

    Public Shared Function EditSingleCheque(ByVal chequeId As String, ByVal chequeDate As DateTime, ByVal amount As Double, _
                                            ByVal chqNumber As String, ByVal bank As String, ByVal branch As String, _
                                            ByVal acNumber As String, ByRef user As User) As Integer
        Dim result As Integer = -1

        Try
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then DataReadWrite.databaseObject.Connect()
            Dim command As SqlCommand = DataReadWrite.databaseObject.MyCommand("EditSingleCheque")
            command.CommandType = CommandType.StoredProcedure

            command.Parameters.AddWithValue("@ChequeId", chequeId)
            command.Parameters(0).SqlDbType = VarChar
            command.Parameters.AddWithValue("@ChequeDate", chequeDate)
            command.Parameters(1).SqlDbType = DateTime
            command.Parameters.AddWithValue("@Amount", amount)
            command.Parameters(2).SqlDbType = Money
            command.Parameters.AddWithValue("@ChqNumber", chqNumber)
            command.Parameters(3).SqlDbType = VarChar
            command.Parameters.AddWithValue("@Bank", bank)
            command.Parameters(4).SqlDbType = VarChar
            command.Parameters.AddWithValue("@Branch", branch)
            command.Parameters(5).SqlDbType = VarChar
            command.Parameters.AddWithValue("@ACNumber", acNumber)
            command.Parameters(6).SqlDbType = VarChar
            command.Parameters.AddWithValue("@SessionId", user.SessionId)
            command.Parameters(7).SqlDbType = Int
            command.Parameters.AddWithValue("@UpdateBy", user.UserId)
            command.Parameters(8).SqlDbType = VarChar

            result = command.ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Datat Read/Write")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then DataReadWrite.databaseObject.Close()
        End Try

        Return result
    End Function

    Public Overloads Shared Function Assemble(ByRef person As Person) As Boolean
        Dim result As Boolean = False
        Dim queryString As String = ""
        Dim list As DataTable = New DataTable()

        If person.ID <> "" Then
            Try
                queryString = "Select PersonID, Title, Name, Gender, FatherTitle, FatherName, MotherTitle, MotherName, " _
                              & "SpouseTitle, SpouseName,  DOB,PobDistrictCode,BirthCountryCode, Nid, " _
                              & "Tin, Occupation, PrmAddStreet, PrmAddPostOffice, PrmAddPoliceStation, " _
                              & "PrmAddDistrictCode, PrmAddPostalCode, PrmAddCountryCode, PntAddStreet, " _
                              & "PntAddPostOffice, PntAddPoliceStation, PntAddDistrictCode, PntAddPostalCode, " _
                              & "PntAddCountryCode, CellNo, PhoneNo, EmailAddress,  SectorType,  SectorCode, Fax, CIB " _
                              & "From dbo.Person('" & person.ID & "')"
                If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then
                    DataReadWrite.databaseObject.Connect()
                End If
                list.Load(DataReadWrite.databaseObject.MyCommand(queryString).ExecuteReader())

                If list.Rows.Count > 0 Then
                    person.Name = New Name(list.Rows(0).Item("Title"), list.Rows(0).Item("Name"))
                    person.Gender = list.Rows(0).Item("Gender")
                    person.FatherName = New Name(list.Rows(0).Item("FatherTitle"), list.Rows(0).Item("FatherName"))
                    person.MotherName = New Name(list.Rows(0).Item("MotherTitle"), list.Rows(0).Item("MotherName"))
                    person.SpouseName = New Name(list.Rows(0).Item("SpouseTitle"), list.Rows(0).Item("SpouseName"))
                    person.DateOfBirth = list.Rows(0).Item("DOB")
                    person.BirthPlace = list.Rows(0).Item("PobDistrictCode")
                    person.BirthCountry = list.Rows(0).Item("BirthCountryCode")
                    person.NID = list.Rows(0).Item("Nid")
                    person.TIN = list.Rows(0).Item("Tin")
                    person.Occupation = list.Rows(0).Item("Occupation")
                    person.Address = New Address(list.Rows(0).Item("PrmAddStreet"), list.Rows(0).Item("PrmAddDistrictCode"), _
                                                 list.Rows(0).Item("PrmAddPoliceStation"), list.Rows(0).Item("PrmAddPostOffice"), _
                                                 list.Rows(0).Item("PrmAddPostalCode"), list.Rows(0).Item("PrmAddCountryCode"))
                    person.AdditionalAddress = New Address(list.Rows(0).Item("PntAddStreet"), list.Rows(0).Item("PntAddDistrictCode"), _
                                                 list.Rows(0).Item("PntAddPoliceStation"), list.Rows(0).Item("PntAddPostOffice"), _
                                                 list.Rows(0).Item("PntAddPostalCode"), list.Rows(0).Item("PntAddCountryCode"))
                    person.Phone = list.Rows(0).Item("PhoneNo")
                    person.AlternativePhone = list.Rows(0).Item("CellNo")
                    person.Email = list.Rows(0).Item("EmailAddress")
                    'person.SectorCode = list.Rows(0).Item("SectorCode")
                    'person.SectorType = list.Rows(0).Item("SectorType")
                    person.Fax = list.Rows(0).Item("Fax")

                    queryString = "Select PersonID, SLNo, DocType, DocNumber, IssueOrg, IssueDate, " _
                                  & "IssuingCountryCode From dbo.Document('" & person.ID & "')"

                    list = New DataTable()
                    list.Load(DataReadWrite.databaseObject.MyCommand(queryString).ExecuteReader())
                    Dim documentList As List(Of Document) = New List(Of Document)
                    For Each row As DataRow In list.Rows
                        documentList.Add(New Document(person, row.Item("SLNo"), row.Item("DocType"), _
                                                         row.Item("DocNumber"), row.Item("IssueDate"), row.Item("IssueOrg"), _
                                                          row.Item("IssuingCountryCode")))
                    Next

                    person.Documents = documentList
                    result = True
                End If
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Information, "Data Read/Write")
            Finally
                If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then
                    DataReadWrite.databaseObject.Close()
                End If
            End Try
        End If


        Return result
    End Function

    Public Shared Function RescheduleingAmount(ByRef loan As Loan) As Double
        Dim amount As Double = -1.0

        Try
            Dim queryString As String = "Select dbo.ReschedulingAmount('" & loan.ID & "')"
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Open Then
                DataReadWrite.databaseObject.Connect()
            End If
            amount = DataReadWrite.databaseObject.MyCommand(queryString).ExecuteScalar
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Data Read/Write")
        Finally
            If DataReadWrite.databaseObject.MyConnection.State <> ConnectionState.Closed Then
                DataReadWrite.databaseObject.Close()
            End If
        End Try

        Return amount
    End Function
End Class
