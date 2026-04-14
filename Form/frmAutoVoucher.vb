Imports System.Data.Odbc

Public Class frmAutoVoucher
    Private conn As OdbcConnection
    Private cmd As OdbcCommand
    'Private dataAdapter As OdbcDataAdapter 

    Public Sub New()
        ' This call is required by the Windows Form Designer.
        InitializeComponent()
        Me.conn = New OdbcConnection
        Me.cmd = New OdbcCommand

        Me.conn.ConnectionString = "Dsn=AccSoft;uid=sa;pwd=opensql"
    End Sub
    Private Sub frmAutoVoucher_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadDataIntoVoucherList()
    End Sub
    Private Sub LoadDataIntoVoucherList()
        Dim voucherList As DataTable = New DataTable

        Try
            If Me.conn.State <> ConnectionState.Open Then Me.conn.Open()
            Me.cmd.Connection = Me.conn
            Me.cmd.CommandText = "Select Distinct A.VchrRef [Sl No], A.Category [Type], A.PostDate [Date] " _
                                    & "From PendingVoucher A"
            voucherList.Load(Me.cmd.ExecuteReader)
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If Me.conn.State <> ConnectionState.Closed Then Me.conn.Close()
        End Try

        dgvVoucherList.DataSource = voucherList
        If voucherList.Rows.Count > 0 Then
            dgvVoucherList.Columns("Sl No").Width = 40
            dgvVoucherList.Columns("Type").Width = 125
            dgvVoucherList.Columns("Date").Width = 70
            dgvVoucherList.Columns("Date").DefaultCellStyle.Format = "dd-MMM-yyyy"
            dgvVoucherList_SelectionChanged(New System.Object, New System.EventArgs)
        End If
        
    End Sub

    Private Sub cmdPost_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPost.Click
        If txtNarr.Text.Trim = "" Then
            MsgBox("Please write voucher description.", MsgBoxStyle.Critical, "Data Required!")
        ElseIf txtCrSum.Text <> txtDrSum.Text Then
            MsgBox("Sum of debit amount is not equal to sum of credit amount.", MsgBoxStyle.Critical, "Error!")
        ElseIf MissingSubLedger() Then
            MsgBox("No sub-ledger found!", MsgBoxStyle.Critical, "Data Required!")
        Else
            Try
                If Me.conn.State <> ConnectionState.Open Then Me.conn.Open()
                Me.cmd.CommandText = "Execute AutoVoucher_Commit " & dgvVoucherList.SelectedRows(0).Cells(0).Value _
                                        & ", '" & txtNarr.Text & "', '" & dtpVoucherPostDate.Value.Date & "'"
                Me.cmd.ExecuteNonQuery()
                MsgBox("Selected Voucher has been posted successfully", MsgBoxStyle.Information, "Success Report!")
            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                If Me.conn.State = ConnectionState.Open Then Me.conn.Close()
            End Try

            LoadDataIntoVoucherList()
        End If
    End Sub
    Private Function MissingSubLedger() As Boolean
        Dim sucRpt As Boolean = False
        For Each row As DataGridViewRow In dgvVoucherDetails.Rows
            If row.Cells(1).Value.ToString.Trim = "" Then
                sucRpt = True
                Exit For
            End If
        Next
        Return sucRpt
    End Function

    Private Sub dgvVoucherList_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgvVoucherList.SelectionChanged

        Dim voucherDetails As DataTable = New DataTable()
        Dim voucherType As Integer = 0
        Dim vchrNumber As Integer = 0

        vchrNumber = dgvVoucherList.CurrentRow.Cells(0).Value
        Try
            If Me.conn.State <> ConnectionState.Open Then Me.conn.Open()
            Me.cmd.Connection = Me.conn
            Me.cmd.CommandText = "Select C.GlName, D.SlName, B.DrAmount, B.CrAmount, B.SerialNo " _
                                    & "From PendingVoucher A Join PendingVoucherDetail B On A.VchrRef = B.VchrRef " _
                                    & "Left Join GLDesc C on B.GenLedCode = C.GenLedCode " _
                                    & "Join SLDesc D on D.AccCode = B.AccCode " _
                                    & "Where A.VchrRef = " & vchrNumber.ToString _
                                    & " Order by B.CrAmount, dbo.LoanNumber(D.SLName)"

            voucherDetails.Load(Me.cmd.ExecuteReader)
            dgvVoucherDetails.DataSource = voucherDetails
            dgvVoucherDetails.Columns(4).Visible = False


            Me.cmd.CommandText = "Select PrjName From PrjInfo Where PrjCode = " _
            & "(Select Distinct BrCode From PendingVoucher " _
            & "Where VchrRef = " & vchrNumber & ");"

            txtBranchName.Text = Me.cmd.ExecuteScalar

            Me.cmd.CommandText = "Select Distinct VchrType From PendingVoucher Where " _
                                    & "VchrRef = " & vchrNumber.ToString
            voucherType = Me.cmd.ExecuteScalar
            If voucherType = 1 Then
                txtVchrType.Text = "Credit Voucher"
            ElseIf voucherType = 2 Then
                txtVchrType.Text = "Debit Voucher"
            ElseIf voucherType = 3 Then
                txtVchrType.Text = "Journal Voucher"
            End If


            Dim DrSum As Double = 0, CrSum As Double = 0
            For Each row As DataGridViewRow In dgvVoucherDetails.Rows
                DrSum += row.Cells(2).Value
                CrSum += row.Cells(3).Value
            Next

            txtDrSum.Text = Format(DrSum, "Tk #,###.00")
            txtCrSum.Text = Format(CrSum, "Tk #,###.00")

            SetVoucherDescription()
        Catch ex As Exception
        Finally
            If Me.conn.State <> ConnectionState.Closed Then Me.conn.Close()

        End Try
    End Sub

    Private Sub SetVoucherDescription()
        If dgvVoucherList.SelectedRows(0).Cells(1).Value = "Monthly Interest" Then
            txtNarr.Text = "Interest Charge"
        End If
    End Sub

    Private Sub dgvVoucherDetails_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles dgvVoucherDetails.MouseClick
        For Each row As DataGridViewRow In Me.dgvVoucherDetails.Rows
            Me.dgvVoucherDetails.Item(1, row.Index).ContextMenuStrip = Nothing
        Next
        If e.Button = Windows.Forms.MouseButtons.Right Then
            Me.ContextMenuStrip1.Items.Clear()
            ContextMenuStrip1.Items.Add("New sub-ledger")
            Me.dgvVoucherDetails.Item(1, Me.dgvVoucherDetails.SelectedRows(0).Index).ContextMenuStrip = Me.ContextMenuStrip1
        End If
    End Sub

    Private Sub ContextMenuStrip1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles ContextMenuStrip1.MouseClick
        Dim newSLInfo As DataTable = New DataTable()
        Try
            If Me.conn.State <> ConnectionState.Open Then Me.conn.Open()
            Me.cmd.Connection = Me.conn

            Me.cmd.CommandText = "Select isNull(BranchCode, -1) BranchCode, GenLedCode, isNull(LoanNo,'') LoanNo, Name From PendingVoucher " _
                                    & "Where VchrRef = " & dgvVoucherList.SelectedRows(0).Cells(0).Value.ToString _
                                    & " And SerialNo = " & dgvVoucherDetails.SelectedRows(0).Cells(4).Value.ToString

            newSLInfo.Load(Me.cmd.ExecuteReader)



            Dim branchCode As Integer = newSLInfo.Rows(0).Item(0)
            Dim genLedCode As String = newSLInfo.Rows(0).Item(1)
            Dim loanNo As String = newSLInfo.Rows(0).Item(2)
            Dim name As String = newSLInfo.Rows(0).Item(3)
            Dim cmdStr As String = ""
            If branchCode <> -1 Then
                cmdStr = "'" & branchCode.ToString & "', "
            Else
                cmdStr = "'', "
            End If
            If genLedCode <> "" Then
                cmdStr &= "'" & genLedCode.ToString & "', "
            Else : cmdStr &= "'', "
            End If

            If loanNo <> "" Then
                cmdStr &= "'', "
                cmdStr &= "'" & loanNo.ToString & "', "

            Else : cmdStr &= "'', '', "
            End If
            If name <> "" Then
                cmdStr &= "'" & name & "'"
            Else : cmdStr &= "''"
            End If


            Me.cmd.CommandText = "Execute OpenNewSubLedger " & cmdStr

            Dim accCodeAndName As String = Me.cmd.ExecuteScalar
            If accCodeAndName <> "" Then
                dgvVoucherDetails.SelectedRows(0).Cells(1).Value = Microsoft.VisualBasic.Right(accCodeAndName, Microsoft.VisualBasic.Len(accCodeAndName) - 9).Trim
                Me.cmd.CommandText = "Update PendingVoucher Set AccCode = '" & Microsoft.VisualBasic.Left(accCodeAndName, 9) & "' " _
                                        & "Where VchrRef = " & dgvVoucherList.SelectedRows(0).Cells(0).Value.ToString _
                                    & " And SerialNo = " & dgvVoucherDetails.SelectedRows(0).Cells(4).Value.ToString
                Me.cmd.ExecuteNonQuery()
            Else
                MsgBox("Sorry! New sub-ledger could not be created.", MsgBoxStyle.Information, "Sorry!")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If Me.conn.State <> ConnectionState.Closed Then Me.conn.Close()
        End Try
    End Sub

    Private Sub cmdDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDelete.Click
        If MsgBox("Are you sure?", MsgBoxStyle.YesNo, "Delete Pending Voucher") = MsgBoxResult.Yes Then

            Try
                If Me.conn.State <> ConnectionState.Open Then Me.conn.Open()
                Me.cmd.CommandText = "Execute AutoVoucher_Rollback " & dgvVoucherList.CurrentRow.Cells(0).Value.ToString
                Me.cmd.ExecuteNonQuery()
                MsgBox("The temporary voucher has been deleted successfully.", MsgBoxStyle.Information, "Delete Pending Voucher")
                LoadDataIntoVoucherList()
            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                If Me.conn.State <> ConnectionState.Closed Then Me.conn.Close()
            End Try
        End If
    End Sub
    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
        Close()
    End Sub

    Private Sub dgvVoucherList_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvVoucherList.CellContentClick

    End Sub

End Class