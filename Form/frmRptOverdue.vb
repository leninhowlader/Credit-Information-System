Imports CrystalDecisions.Shared
Imports CrystalDecisions.CrystalReports.Engine

Public Class frmRptOverdue
    Private pvtUser As User

    Public Sub New()
        InitializeComponent()
        Me.pvtUser = New User()
    End Sub

    Public Sub New(ByRef user As User)
        InitializeComponent()
        Me.pvtUser = user
    End Sub

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property

    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
        Close()
    End Sub

    Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click
        Dim productionDate As DateTime = dtpProductionDate.Value.Date

        Dim OverdueSummary As DataTable = New DataTable

        If rbtOdSummary.Checked = True Then
            Dim selectionString As String = ""

            If cmbProjectName.Text <> "All Branches" Then
                selectionString = "{IntegratedSystem_OverdueSummary.BranchName} = '" & cmbProjectName.Text & "'"
                If cmbProductName.Text <> "All Products" Then
                    selectionString &= " and {IntegratedSystem_OverdueSummary.ProductName} = '" & cmbProductName.Text & "'"
                End If
            Else
                If cmbProductName.Text <> "All Products" Then
                    selectionString &= "{IntegratedSystem_OverdueSummary.ProductName} = '" & cmbProductName.Text & "'"
                End If
            End If

            OverdueSummary = DataReadWrite.OverdueSummary(productionDate)

            Dim report As reportOverdueSummary = New reportOverdueSummary
            Dim reportViewer As frmReportViewer = New frmReportViewer

            PrjDataBase.SetReportDataSource(report)
            report.SetDataSource(OverdueSummary)

            If selectionString <> "" Then reportViewer.rvrReport.SelectionFormula = selectionString

            reportViewer.rvrReport.ReportSource = report

            reportViewer.Text = "OverdueList Preview"
            reportViewer.MdiParent = frmHome
            reportViewer.Dock = DockStyle.Fill
            reportViewer.Show()


        ElseIf rbtOdDetail.Checked = True Then
            If txtLoanNo.Text = "" Then
                MsgBox("Enter Loan Nnumber.", MsgBoxStyle.Information, Me.Text)
                txtLoanNo.Focus()
            Else
                OverdueSummary = DataReadWrite.OverdueDetails(productionDate, txtLoanNo.Text.Trim)
                Dim report As reportOverdueDetails = New reportOverdueDetails
                Dim reportViewer As frmReportViewer = New frmReportViewer

                PrjDataBase.SetReportDataSource(report)
                report.SetDataSource(OverdueSummary)
                reportViewer.rvrReport.ReportSource = report

                Dim paramDiscreteValue As ParameterDiscreteValue
                Dim paramFieldDefinitions As ParameterFieldDefinitions
                Dim paramFieldLocation As ParameterFieldDefinition
                Dim paramValues As ParameterValues

                'Param 1
                paramFieldDefinitions = report.DataDefinition.ParameterFields
                paramFieldLocation = paramFieldDefinitions.Item(0)
                paramValues = paramFieldLocation.CurrentValues


                paramDiscreteValue = New CrystalDecisions.Shared.ParameterDiscreteValue
                paramDiscreteValue.Value = txtLoanNo.Text.Trim
                paramValues.Add(paramDiscreteValue)
                paramFieldLocation.ApplyCurrentValues(paramValues)

                CType(report.Section1.ReportObjects("lblLoanNo"), TextObject).Text = txtLoanNo.Text.Trim
                CType(report.Section1.ReportObjects("lblTitle"), TextObject).Text = "Overdue Datails as on " & dtpProductionDate.Text

                reportViewer.Text = "OverdueList Preview"
                reportViewer.MdiParent = frmHome
                reportViewer.Dock = DockStyle.Fill
                reportViewer.Show()
            End If
        End If
    End Sub

    Private Sub frmRptOverdue_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim currdate As DateTime = DataReadWrite.GetSystemDate()
        Dim y As Integer = currdate.Year

        'Dim i As Integer = 2012
        'While i <= y
        '    cmbYear.Items.Add(i.ToString)
        '    i += 1
        'End While
        'cmbYear.SelectedIndex = cmbYear.Items.Count - 1

        Dim list As DataTable = Domain.getBranchList()
        cmbProjectName.Items.Add("All Branches")
        For Each row As DataRow In list.Rows
            cmbProjectName.Items.Add(row.Item(0))
        Next
        cmbProjectName.SelectedIndex = 0

        list = Domain.getProductGroupNameList()
        cmbProductName.Items.Add("All Products")
        For Each row As DataRow In list.Rows
            cmbProductName.Items.Add(row.Item(0))
        Next
        cmbProductName.SelectedIndex = 0

        lblClientName.Text = ""
        txtLoanNo.ReadOnly = True

        'If Not Me.pvtUser.IsPermitted("Generate Overdue List") Then
        '    btnGenerateOdList.Enabled = False
        '    cmbYear.Enabled = False
        '    cmbMonth.Enabled = False
        'End If
    End Sub



    Private Sub rbtOdDetail_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtOdDetail.CheckedChanged
        txtLoanNo.ReadOnly = Not rbtOdDetail.Checked
        lblClientName.Text = ""
        If rbtOdDetail.Checked Then
            txtLoanNo.Focus()
        End If

    End Sub

    Private Sub txtLoanNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLoanNo.TextChanged
        Dim loan As Loan = New Loan(txtLoanNo.Text.Trim)

        lblClientName.Text = loan.Client.Name.FullName
    End Sub
End Class