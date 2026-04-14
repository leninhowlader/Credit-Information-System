<Serializable()> Public Class SqlScript
    Private qText As String = ""
    Public Shared wrapper As Encryption
    Public Sub New()
        SqlScript.wrapper = New Encryption("probesh chabi")
        Me.QueryText = ""
    End Sub
    Public Property QueryText() As String
        Get
            Return SqlScript.wrapper.DecryptData(Me.qText)
        End Get
        Set(ByVal qText As String)
            Me.qText = SqlScript.wrapper.EncryptData(qText)
        End Set
    End Property
End Class
