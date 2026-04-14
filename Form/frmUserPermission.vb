Public Class frmUserPermission
    Private pvtUser As User
    Private pvtPermissionList As DataTable
    Public Sub New()
        InitializeComponent()
        Me.pvtUser = New User
        Me.pvtPermissionList = New DataTable

        Dim datacolumn As DataColumn = New DataColumn("Id")
        datacolumn.DataType = System.Type.GetType("System.Int32")
        datacolumn.AutoIncrement = False
        datacolumn.ReadOnly = False
        Me.pvtPermissionList.Columns.Add(datacolumn)

        datacolumn = New DataColumn("Tick")
        datacolumn.DataType = System.Type.GetType("System.Boolean")
        datacolumn.AutoIncrement = False
        datacolumn.ReadOnly = False
        Me.pvtPermissionList.Columns.Add(datacolumn)

        datacolumn = New DataColumn("Name")
        datacolumn.DataType = System.Type.GetType("System.String")
        datacolumn.AutoIncrement = False
        datacolumn.ReadOnly = False
        Me.pvtPermissionList.Columns.Add(datacolumn)

        datacolumn = New DataColumn("Description")
        datacolumn.DataType = System.Type.GetType("System.String")
        datacolumn.AutoIncrement = False
        datacolumn.ReadOnly = False
        Me.pvtPermissionList.Columns.Add(datacolumn)

        datacolumn = New DataColumn("Can Forward?")
        datacolumn.DataType = System.Type.GetType("System.Boolean")
        datacolumn.AutoIncrement = False
        datacolumn.ReadOnly = False
        Me.pvtPermissionList.Columns.Add(datacolumn)
    End Sub

    Public Sub New(ByRef user As User)
        InitializeComponent()
        Me.pvtUser = user
        Me.pvtPermissionList = New DataTable

        Dim datacolumn As DataColumn = New DataColumn("Id")
        datacolumn.DataType = System.Type.GetType("System.Int32")
        datacolumn.AutoIncrement = False
        datacolumn.ReadOnly = False
        Me.pvtPermissionList.Columns.Add(datacolumn)

        datacolumn = New DataColumn("Tick")
        datacolumn.DataType = System.Type.GetType("System.Boolean")
        datacolumn.AutoIncrement = False
        datacolumn.ReadOnly = False
        Me.pvtPermissionList.Columns.Add(datacolumn)

        datacolumn = New DataColumn("Name")
        datacolumn.DataType = System.Type.GetType("System.String")
        datacolumn.AutoIncrement = False
        datacolumn.ReadOnly = False
        Me.pvtPermissionList.Columns.Add(datacolumn)

        datacolumn = New DataColumn("Description")
        datacolumn.DataType = System.Type.GetType("System.String")
        datacolumn.AutoIncrement = False
        datacolumn.ReadOnly = False
        Me.pvtPermissionList.Columns.Add(datacolumn)

        datacolumn = New DataColumn("Can Forward?")
        datacolumn.DataType = System.Type.GetType("System.Boolean")
        datacolumn.AutoIncrement = False
        datacolumn.ReadOnly = False
        Me.pvtPermissionList.Columns.Add(datacolumn)

    End Sub

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property

    Private Sub frmUserPermission_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Me.pvtUser.UserType = "Administrator" Then
            Dim list As DataTable = Domain.PermissionSeekerList(Me.pvtUser.UserId)
            dgvUserList.DataSource = list
            dgvUserList.Columns(0).Width = 55
            dgvUserList.Columns(1).Width = 90
            dgvUserList.Columns(2).Width = 70
            dgvUserList.Columns(3).Width = 80
        Else

        End If
        For Each usertask As UserTask In Me.pvtUser.ListOfTaskPermitted
            If usertask.CanForward Then
                Dim datarow As DataRow = Me.pvtPermissionList.NewRow()
                datarow.Item("Id") = usertask.Task.TaskId
                datarow.Item("Name") = usertask.Task.TaskName
                datarow.Item("Description") = usertask.Task.Description
                datarow.Item("Can Forward?") = False
                Me.pvtPermissionList.Rows.Add(datarow)
            End If
        Next

        dgvTaskList.DataSource = Me.pvtPermissionList
        dgvTaskList.Columns(0).Visible = False
        dgvTaskList.Columns(1).Width = 25
        dgvTaskList.Columns(2).Width = 80
        dgvTaskList.Columns(3).Width = 130
        dgvTaskList.Columns(4).Width = 60
        dgvTaskList.Columns(1).HeaderText = ""

        btnGrant.Enabled = False
    End Sub

    Private Sub btnGrant_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGrant.Click
        Dim view As DataView = New DataView(Me.pvtPermissionList)
        view.RowFilter = "Tick=1"
        If view.Count > 0 Then
            Dim permissionList As DataTable = New DataTable

            Dim column As DataColumn = New DataColumn("TaskId")
            column.DataType = System.Type.GetType("System.String")
            column.AutoIncrement = False
            column.ReadOnly = True
            permissionList.Columns.Add(column)

            column = New DataColumn("CanForward")
            column.DataType = System.Type.GetType("System.Boolean")
            column.AutoIncrement = False
            column.ReadOnly = True
            permissionList.Columns.Add(column)

            For Each row As DataRow In view.ToTable().Rows
                Dim newrow As DataRow = permissionList.NewRow()
                newrow.Item(0) = row.Item("Id")
                newrow.Item(1) = row.Item("Can Forward?")
                permissionList.Rows.Add(newrow)
            Next

            If DataReadWrite.Grant(dgvUserList.SelectedRows(0).Cells(0).Value, permissionList, Me.pvtUser) Then
                MsgBox("Successfully Done!", MsgBoxStyle.Information, Me.Text)

                Me.pvtPermissionList.Rows.Clear()

                For Each usertask As UserTask In Me.pvtUser.ListOfTaskPermitted
                    If usertask.CanForward Then
                        Dim datarow As DataRow = Me.pvtPermissionList.NewRow()
                        datarow.Item("Id") = usertask.Task.TaskId
                        datarow.Item("Name") = usertask.Task.TaskName
                        datarow.Item("Description") = usertask.Task.Description
                        datarow.Item("Can Forward?") = False
                        Me.pvtPermissionList.Rows.Add(datarow)
                    End If
                Next

            End If
        End If
    End Sub

    Private Sub dgvTaskList_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvTaskList.CellContentClick
        If dgvTaskList.RowCount > 0 Then
            Dim view As DataView = New DataView(Me.pvtPermissionList)
            view.RowFilter = "Tick=1"
            If view.Count > 0 Then
                btnGrant.Enabled = True
            Else
                btnGrant.Enabled = False
            End If
        End If
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub dgvTaskList_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgvTaskList.LostFocus
        If dgvTaskList.RowCount > 0 Then
            Dim view As DataView = New DataView(Me.pvtPermissionList)
            view.RowFilter = "Tick=1"
            If view.Count > 0 Then
                btnGrant.Enabled = True
            Else
                btnGrant.Enabled = False
            End If
        End If
    End Sub

    Private Sub dgvUserList_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgvUserList.SelectionChanged
        Me.pvtPermissionList.Rows.Clear()

        For Each usertask As UserTask In Me.pvtUser.ListOfTaskPermitted
            If usertask.CanForward Then
                Dim datarow As DataRow = Me.pvtPermissionList.NewRow()
                datarow.Item("Id") = usertask.Task.TaskId
                datarow.Item("Name") = usertask.Task.TaskName
                datarow.Item("Description") = usertask.Task.Description
                datarow.Item("Can Forward?") = False
                Me.pvtPermissionList.Rows.Add(datarow)
            End If
        Next

        btnGrant.Enabled = False
    End Sub
End Class