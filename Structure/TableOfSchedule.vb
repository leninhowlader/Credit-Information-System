<Serializable()> Public Structure TableOfSchedule
    Implements ICloneable

    Private tblSchedule As DataTable
    Public Sub Initialize()
        Me.tblSchedule = New DataTable

        Dim dtColumn As DataColumn
        dtColumn = New DataColumn("SL No.")
        dtColumn.DataType = System.Type.GetType("System.Int32")
        dtColumn.Unique = True
        dtColumn.AutoIncrement = False
        dtColumn.ReadOnly = True
        Me.tblSchedule.Columns.Add(dtColumn)

        dtColumn = New DataColumn("Due Date")
        dtColumn.DataType = System.Type.GetType("System.DateTime")
        dtColumn.Unique = True
        dtColumn.AutoIncrement = False
        dtColumn.ReadOnly = False
        Me.tblSchedule.Columns.Add(dtColumn)

        dtColumn = New DataColumn("Principal")
        dtColumn.DataType = System.Type.GetType("System.Double")
        dtColumn.Unique = False
        dtColumn.AutoIncrement = False
        dtColumn.ReadOnly = False
        Me.tblSchedule.Columns.Add(dtColumn)

        dtColumn = New DataColumn("Interest")
        dtColumn.DataType = System.Type.GetType("System.Double")
        dtColumn.Unique = False
        dtColumn.AutoIncrement = False
        dtColumn.ReadOnly = False
        Me.tblSchedule.Columns.Add(dtColumn)

        dtColumn = New DataColumn("Installment")
        dtColumn.DataType = System.Type.GetType("System.Double")
        dtColumn.Unique = False
        dtColumn.AutoIncrement = False
        dtColumn.ReadOnly = False
        Me.tblSchedule.Columns.Add(dtColumn)

        dtColumn = New DataColumn("Outstanding")
        dtColumn.DataType = System.Type.GetType("System.Double")
        dtColumn.Unique = False
        dtColumn.AutoIncrement = False
        dtColumn.ReadOnly = False
        Me.tblSchedule.Columns.Add(dtColumn)
    End Sub

    Public Function Convert(ByRef listOfSchedule As ListOfSchedule) As DataTable
        Me.tblSchedule.Clear()

        For i As Integer = 0 To listOfSchedule.Count - 1
            Dim newRow As DataRow = Me.tblSchedule.NewRow()
            newRow.Item(0) = listOfSchedule.Item(i).InstallmentNumber
            newRow.Item(1) = listOfSchedule.Item(i).PaymentDueDate
            newRow.Item(2) = listOfSchedule.Item(i).PrincipalPart
            newRow.Item(3) = listOfSchedule.Item(i).InterestPart
            newRow.Item(4) = listOfSchedule.Item(i).InstallmentSize
            newRow.Item(5) = listOfSchedule.Item(i).Outstanding

            Me.tblSchedule.Rows.Add(newRow)
        Next

        Return Me.tblSchedule
    End Function

    Public Sub Clear()
        Me.tblSchedule.Clear()
    End Sub

    Public Sub Add(ByVal row As DataRow)
        Me.tblSchedule.Rows.Add(row)
    End Sub

    Public ReadOnly Property Count()
        Get
            Return Me.tblSchedule.Rows.Count
        End Get
    End Property

    Public Function Clone() As Object Implements System.ICloneable.Clone
        Return Me.MemberwiseClone
    End Function
End Structure
