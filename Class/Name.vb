Public Class Name
    Private pvtTitle As String
    Private pvtName As String

    Public Sub New()
        Me.pvtTitle = ""
        Me.pvtName = ""
    End Sub

    Public Sub New(ByVal title As String, ByVal name As String)
        Me.pvtTitle = title
        Me.pvtName = name
    End Sub

    Public Property Title() As String
        Get
            Return Me.pvtTitle
        End Get
        Set(ByVal title As String)
            Me.pvtTitle = title
        End Set
    End Property

    Public Property Name() As String
        Get
            Return Me.pvtName
        End Get
        Set(ByVal name As String)
            Me.pvtName = name
        End Set
    End Property

    Public ReadOnly Property FullName() As String
        Get
            If Me.pvtTitle <> "" Then
                Return (Me.pvtTitle + " " + Me.pvtName)
            Else
                Return Me.pvtName
            End If
        End Get
    End Property
End Class
