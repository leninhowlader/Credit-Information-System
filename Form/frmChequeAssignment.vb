Public Class frmChequeAssignment
    Private varUser As User

    Public Sub New()
        InitializeComponent()

        Me.varUser = New User()
    End Sub

    Public Property User() As User
        Get
            Return Me.varUser
        End Get
        Set(ByVal user As User)
            Me.varUser = user
        End Set
    End Property

    Private Sub frmChequeAssignment_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class