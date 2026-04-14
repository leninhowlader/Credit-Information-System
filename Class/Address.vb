Public Class Address
    <VBFixedString(50)> Private strAdd As String
    <VBFixedString(20)> Private dist As String
    <VBFixedString(20)> Private ps As String
    <VBFixedString(20)> Private po As String
    <VBFixedString(4)> Private pCode As String
    <VBFixedString(2)> Private cCode As String

    Public Sub New()
        Me.strAdd = ""
        Me.dist = ""
        Me.ps = ""
        Me.pCode = ""
        Me.cCode = ""
    End Sub

    Public Sub New(ByVal streetAddress As String, Optional ByVal district As String = "", _
                   Optional ByVal policeStation As String = "", Optional ByVal postOffice As String = "", _
                   Optional ByVal postCode As String = "", Optional ByVal countryCode As String = "")
        Me.strAdd = streetAddress
        Me.dist = district
        Me.ps = policeStation
        Me.po = postOffice
        Me.pCode = postCode
        Me.cCode = countryCode
    End Sub

    Public Property StreetAddress() As String
        Get
            Return Me.strAdd
        End Get
        Set(ByVal value As String)
            Me.strAdd = value
        End Set
    End Property

    Public Property District() As String
        Get
            Return Me.Dist
        End Get
        Set(ByVal value As String)
            Me.Dist = value
        End Set
    End Property

    Public Property PoliceStation() As String
        Get
            Return Me.PS
        End Get
        Set(ByVal value As String)
            Me.PS = value
        End Set
    End Property

    Public Property PostOffice() As String
        Get
            Return Me.PO
        End Get
        Set(ByVal value As String)
            Me.PO = value
        End Set
    End Property

    Public Property PostCode() As String
        Get
            Return Me.PCode
        End Get
        Set(ByVal value As String)
            Me.PCode = value
        End Set
    End Property

    Public Property CountryCode() As String
        Get
            Return Me.CCode
        End Get
        Set(ByVal value As String)
            Me.CCode = value
        End Set
    End Property

    Public ReadOnly Property SingleLineAddress() As String
        Get
            Dim str As String = ""
            str = strAdd

            If Me.po <> "" Then
                str &= ", PO: " & Me.po
            End If

            If Me.ps <> "" Then
                str &= ", PS: " & Me.ps
            End If

            If Me.dist <> "" Then
                str &= ", Dist: " & Me.dist
            End If

            If Me.pCode <> "" Then
                If Me.dist <> "" Then
                    str &= "-" & Me.pCode
                Else
                    str &= ", Post Code: " & Me.pCode
                End If
            End If

            Return str
        End Get
    End Property
End Class
