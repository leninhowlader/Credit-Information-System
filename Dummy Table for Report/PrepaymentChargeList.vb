Public Class PrepaymentChargeList
    Private varLedgerName As String
    Private varAmount As Double

    Public Property LedgerName() As String
        Get
            Return Me.varLedgerName
        End Get
        Set(ByVal ledgerName As String)
            Me.varLedgerName = ledgerName
        End Set
    End Property

    Public Property Amount() As Double
        Get
            Return Me.varAmount
        End Get
        Set(ByVal amount As Double)
            Me.varAmount = amount
        End Set
    End Property
End Class
