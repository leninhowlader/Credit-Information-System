Imports System.Runtime.Serialization.Formatters.Binary
Imports System.IO

<Serializable()> Public Structure ListOfSchedule
    Implements ICloneable

    Private scheduleList As List(Of Schedule)

    Public Sub Initialize()
        Me.scheduleList = New List(Of Schedule)
    End Sub

    Public ReadOnly Property Item(ByVal index As Integer) As Schedule
        Get
            Return Me.scheduleList.Item(index)
        End Get
    End Property

    Public ReadOnly Property List() As List(Of Schedule)
        Get
            Return Me.scheduleList
        End Get
    End Property
    Public ReadOnly Property Count() As Integer
        Get
            Return Me.scheduleList.Count
        End Get
    End Property

    Public Sub Add(ByVal schedule As Schedule)
        Me.scheduleList.Add(schedule)
    End Sub

    Public Sub Remove(ByVal schedule As Schedule)
        Me.scheduleList.Remove(schedule)
    End Sub

    Public Sub RemoveAt(ByVal index As Integer)
        Me.scheduleList.RemoveAt(index)
    End Sub

    Public Sub Clear()
        Me.scheduleList.Clear()
    End Sub

    Public Function Clone() As Object Implements System.ICloneable.Clone
        Return Me.MemberwiseClone
    End Function

    'Public Function DeepClone() As ListOfSchedule
    '    Dim m As New MemoryStream
    '    Dim b As New BinaryFormatter
    '    b.Serialize(m, Me)
    '    m.Position = 0
    '    Return b.Deserialize(m)
    'End Function
End Structure


