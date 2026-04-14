Public Class Version
    Private Shared varMajor As Int16 = 1
    Private Shared varMinor As Int16 = 0
    Private Shared varBuild As Int16 = 0
    Private Shared varRevision As Int16 = 15

    Public Shared Property Major() As Int16
        Get
            Return Version.varMajor
        End Get
        Set(ByVal major As Int16)
            Version.varMajor = major
        End Set
    End Property

    Public Shared Property Minor() As Int16
        Get
            Return Version.varMinor
        End Get
        Set(ByVal minor As Int16)
            Version.varMinor = minor
        End Set
    End Property

    Public Shared Property Build() As Int16
        Get
            Return Version.varBuild
        End Get
        Set(ByVal build As Int16)
            Version.varBuild = build
        End Set
    End Property

    Public Shared Property Revision() As Int16
        Get
            Return Version.varRevision
        End Get
        Set(ByVal revision As Int16)
            Version.varRevision = revision
        End Set
    End Property

    Public Shared ReadOnly Property SoftwareVersion() As String
        Get
            Return Version.varMajor.ToString & "." & Version.varMinor.ToString & "." & Version.varBuild.ToString & "." & Version.varRevision.ToString
        End Get
    End Property
End Class
