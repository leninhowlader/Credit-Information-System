Public Class frmStateChange
    Private pvtUser As User
    Private pvtOutstandingList As DataTable
    Private pvtLoan As Loan

    Public Sub New()
        InitializeComponent()
        Me.pvtLoan = New Loan()
        Me.pvtUser = New User()
        Me.pvtOutstandingList = New DataTable()
        Me.InitOutstandingList(Me.pvtOutstandingList)
    End Sub

    Public Sub New(ByRef user As User)
        InitializeComponent()
        Me.pvtLoan = New Loan()
        Me.pvtUser = user
        Me.pvtOutstandingList = New DataTable()
        Me.InitOutstandingList(Me.pvtOutstandingList)
    End Sub

    Private Sub InitOutstandingList(ByRef list As DataTable)
        Dim column As DataColumn = New DataColumn("GL Name")
        column.DataType = System.Type.GetType("System.String")
        column.AutoIncrement = False
        column.ReadOnly = True
        column.Unique = True
        list.Columns.Add(column)

        column = New DataColumn("Balance")
        column.DataType = System.Type.GetType("System.Double")
        column.AutoIncrement = False
        column.ReadOnly = True
        column.Unique = False
        list.Columns.Add(column)
    End Sub

    Private Sub frmStateChange_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.lblClientName.Text = ""
        Me.dgvOutstanding.DataSource = Me.pvtOutstandingList
        Me.dgvOutstanding.Columns(0).Width = 205
        Me.dgvOutstanding.Columns(1).Width = 118

        'For Each row As DataRow In Domain.LoanStateList().Rows
        '    Me.cmbNewState.Items.Add(row.Item(0))
        'Next

    End Sub

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property

    Private Sub txtLoanNo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtLoanNo.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            Me.pvtLoan = New Loan(txtLoanNo.Text.Trim)

            If Me.pvtLoan.Client IsNot Nothing Then
                Me.pvtOutstandingList.Clear()
                For Each row As DataRow In DataReadWrite.OutstandingList(Me.pvtLoan, DataReadWrite.GetSystemDate()).Rows
                    Dim newrow As DataRow = Me.pvtOutstandingList.NewRow()
                    newrow.Item(0) = row.Item(0)
                    newrow.Item(1) = row.Item(1)
                    Me.pvtOutstandingList.Rows.Add(newrow)
                Next

                Me.cmbNewState.Items.Clear()
                Select Case Domain.LoanState(Me.pvtLoan.LoanStatus)
                    Case "Sanctioned"
                        Me.cmbNewState.Items.Add("Dormant")
                        If Len(Me.pvtLoan.ID) = 13 Then
                            Me.cmbNewState.Items.Add("IDCP")
                            Me.cmbNewState.Items.Add("Executed")
                        Else
                            Me.cmbNewState.Items.Add("PEMI")
                            Me.cmbNewState.Items.Add("EMI")
                        End If
                    Case "PEMI", "IDCP", "Twin State"
                        If Len(Me.pvtLoan.ID) = 13 Then
                            Me.cmbNewState.Items.Add("Executed")
                        Else
                            Me.cmbNewState.Items.Add("EMI")
                        End If
                        Me.cmbNewState.Items.Add("Legal Action")
                        Me.cmbNewState.Items.Add("Write Off")
                        Me.cmbNewState.Items.Add("Closed")
                    Case "EMI", "Executed"
                        Me.cmbNewState.Items.Add("Twin State")
                        Me.cmbNewState.Items.Add("Legal Action")
                        Me.cmbNewState.Items.Add("Write Off")
                        Me.cmbNewState.Items.Add("Closed")
                    Case "Legal Action"
                        If Len(Me.pvtLoan.ID) = 13 Then
                            Me.cmbNewState.Items.Add("Executed")
                        Else
                            Me.cmbNewState.Items.Add("EMI")
                        End If
                        Me.cmbNewState.Items.Add("Write Off")
                        Me.cmbNewState.Items.Add("Closed")
                    Case "Write Off"
                        Me.cmbNewState.Items.Add("Closed")
                End Select

                Me.lblClientName.Text = Me.pvtLoan.Client.Name.FullName
                Me.txtCurrentState.Text = Domain.LoanState(Me.pvtLoan.LoanStatus)
                Me.cmbNewState.Text = ""
                Me.cmbNewState.SelectedIndex = -1
            End If
        End If
    End Sub

    Private Sub txtLoanNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLoanNo.TextChanged
        Me.pvtLoan = New Loan()
        Me.pvtOutstandingList.Clear()
        Me.lblClientName.Text = ""
        Me.txtCurrentState.Text = ""
        Me.cmbNewState.SelectedIndex = -1
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnChange_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnChange.Click
        If Me.pvtLoan.Client IsNot Nothing Then
            If cmbNewState.SelectedIndex = -1 Then
                MsgBox("Please select new state.", MsgBoxStyle.Information, Me.Text)
                cmbNewState.Focus()
            ElseIf txtCurrentState.Text = cmbNewState.Text Then
                MsgBox("New state and old state is same. Please choose new state", MsgBoxStyle.Information, Me.Text)
                cmbNewState.Focus()
            Else
                If DataReadWrite.StateChange(Me.pvtLoan, Domain.LoanStateCode(Me.cmbNewState.Text), dtpChangeDate.Value.Date, Me.pvtUser) > 0 Then
                    MsgBox("State change has been successfully done.", MsgBoxStyle.Information, Me.Text)
                    Me.cmbNewState.Items.Clear()
                    Me.txtLoanNo_KeyPress(sender, New KeyPressEventArgs(Chr(Keys.Enter)))
                Else
                    MsgBox("The operation was unsuccessful. Please check input data.", MsgBoxStyle.Critical, Me.Text)
                End If
            End If
        End If
    End Sub
End Class