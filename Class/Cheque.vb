Imports System.Data.Common
Imports System.DBNull

Public Class Cheque
    Private Shared domainChequeStatus As DataTable = Domain.ChequeStatusDomain
    Private Shared domainChequeType As DataTable = Domain.ChequeTypeDomain

    Private loan As Loan
    <VBFixedString(11)> Private pvtChequeId As String
    <VBFixedString(30)> Private pvtChqNumber As String
    Private pvtChqAmount As Double
    <VBFixedString(50)> Private pvtChqBank As String
    <VBFixedString(30)> Private pvtChqBranch As String
    <VBFixedString(30)> Private pvtAccNo As String
    Private pvtChqDate As DateTime
    Private pvtChqStatus As Integer
    <VBFixedString(100)> Private pvtReceivedBy As String
    Private pvtReceivedDate As DateTime
    Private varChqType As Integer

    Private SidList As List(Of String)
    Private SidText As String

    Public Sub New()
        Me.loan = New Loan()
        Me.pvtChequeId = ""
        Me.pvtChqNumber = ""
        Me.pvtChqAmount = -1.0
        Me.pvtChqBank = ""
        Me.pvtChqBranch = ""
        Me.pvtAccNo = ""
        Me.pvtChqDate = Nothing
        Me.pvtChqStatus = -1
        Me.pvtReceivedBy = ""
        Me.pvtReceivedDate = Nothing
        Me.varChqType = -1
        Me.SidList = New List(Of String)
        Me.SidText = ""
    End Sub

    Public Sub SetRefLoan(ByRef loan As Loan)
        Me.loan = loan
    End Sub

    Public Function RefLoan() As Loan
        Return Me.loan
    End Function

    Public Property ChequeId() As String
        Get
            Return Me.pvtChequeId
        End Get
        Set(ByVal chqId As String)
            Me.pvtChequeId = chqId
        End Set
    End Property

    Public ReadOnly Property ChequeType() As String
        Get
            Return FindType(Me.varChqType)
        End Get
    End Property

    Public Property ChequeNumber() As String
        Get
            Return Me.pvtChqNumber
        End Get
        Set(ByVal ChqNumber As String)
            Me.pvtChqNumber = ChqNumber
        End Set
    End Property

    Public Property ChequeDate() As DateTime
        Get
            Return Me.pvtChqDate
        End Get
        Set(ByVal chqDate As DateTime)
            Me.pvtChqDate = chqDate
        End Set
    End Property

    Public Property ChequeAmount() As Double
        Get
            Return Me.pvtChqAmount
        End Get
        Set(ByVal ChqAmount As Double)
            Me.pvtChqAmount = ChqAmount
        End Set
    End Property

    Public Property Bank() As String
        Get
            Return Me.pvtChqBank
        End Get
        Set(ByVal chqBank As String)
            Me.pvtChqBank = chqBank
        End Set
    End Property

    Public Property Branch() As String
        Get
            Return Me.pvtChqBranch
        End Get
        Set(ByVal chqBranch As String)
            Me.pvtChqBranch = chqBranch
        End Set
    End Property

    Public Property AccountNumber() As String
        Get
            Return Me.pvtAccNo
        End Get
        Set(ByVal accNumber As String)
            Me.pvtAccNo = accNumber
        End Set
    End Property

    Public ReadOnly Property Status() As String
        Get
            Return FindStatus(Me.pvtChqStatus)
        End Get
    End Property

    Public Property ReceivedBy() As String
        Get
            Return Me.pvtReceivedBy
        End Get
        Set(ByVal receivedBy As String)
            Me.pvtReceivedBy = receivedBy
        End Set
    End Property

    Public Property ReceivedDate() As DateTime
        Get
            Return Me.pvtReceivedDate
        End Get
        Set(ByVal rcvDate As DateTime)
            Me.pvtReceivedDate = rcvDate
        End Set
    End Property

    Public Overloads Sub SetSidList(ByVal sidText As String)
        Dim sid() As String = sidText.Split(","c)
        For Each item As String In sid
            Me.SidList.Add(item)
        Next

        Me.SidText = sidText
    End Sub

    Public Overloads Sub SetSidList(ByRef sidList As List(Of String))
        For Each item As String In sidList
            Me.SidList.Add(item)
        Next
    End Sub

    Public Function GetSidList() As List(Of String)
        Return Me.SidList
    End Function

    Public Function GetSidText() As String
        If Me.SidText = "" Then
            For Each item As String In Me.SidList
                SidText &= item & ","
            Next
            SidText = Left(SidText, Len(SidText) - 1)
        End If

        Return Me.SidText
    End Function

    Public Function CountSchedule() As Integer
        Return Me.SidList.Count
    End Function

    Public Overloads Sub SetChequeType(ByVal type As String)
        Me.varChqType = FindType(type)
    End Sub

    Public Overloads Sub SetChequeType(ByVal type As Integer)
        Me.varChqType = type
    End Sub

    Public Overloads Sub SetStatus(ByVal status As String)
        Me.pvtChqStatus = FindStatus(status)
    End Sub

    Public Overloads Sub SetStatus(ByVal status As Integer)
        Me.pvtChqStatus = status
    End Sub

    Public Overloads Shared Function FindStatus(ByVal code As Integer)
        Dim status As String = ""

        Dim view As DataView = New DataView(Cheque.domainChequeStatus)
        view.RowFilter = "[Code] = " & code.ToString
        status = view.ToTable().Rows(0).Item(1)

        Return status
    End Function

    Public Overloads Shared Function FindType(ByVal code As Integer)
        Dim type As String = ""

        Dim view As DataView = New DataView(Cheque.domainChequeType)
        view.RowFilter = "[code] = " & code.ToString
        type = view.ToTable().Rows(0).Item(1)

        Return type
    End Function

    Public Overloads Shared Function FindStatus(ByVal status As String)
        Dim code As Integer = -1

        Dim view As DataView = New DataView(Cheque.domainChequeStatus)
        view.RowFilter = "Status = '" & status & "'"
        code = view.ToTable().Rows(0).Item(0)

        Return code
    End Function

    Private Overloads Shared Function FindType(ByVal type As String)
        Dim code As Integer = -1

        Dim view As DataView = New DataView(Cheque.domainChequeType)
        view.RowFilter = "[ChequeType] = '" & type & "'"
        code = view.ToTable().Rows(0).Item(0)

        Return code
    End Function

    Public Function GetTypeCode() As Int32
        Return Me.varChqType
    End Function

    Public Function GetStatusCode() As Int32
        Return Me.pvtChqStatus
    End Function
End Class
