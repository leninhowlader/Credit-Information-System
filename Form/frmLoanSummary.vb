Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared

Public Class frmLoanSummary
    Private pvtLoan As Loan
    Private pvtUser As User

    Public Sub New()
        InitializeComponent()
        Me.pvtLoan = New Loan
        Me.pvtUser = New User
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
            Me.pvtLoan = New Loan(Me.txtLoanNo.Text)

            If Me.pvtLoan.Valid Then
                Me.lblName.Visible = True
                Me.lblName.Text = Me.pvtLoan.Client.Name.FullName
            Else
                Me.lblName.Visible = False
            End If
        End If
    End Sub

    Private Sub txtLoanNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLoanNo.TextChanged
        Me.pvtLoan = New Loan
        Me.lblName.Visible = False
        Me.lblName.Text = ""
    End Sub

    Private Sub frmLoanSummary_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.lblName.Visible = False
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOK.Click
        If Me.pvtLoan.Valid Then
            Dim report As reportLoanSummary = New reportLoanSummary
            Dim viewer As frmReportViewer = New frmReportViewer
            viewer.MdiParent = frmHome
            viewer.Dock = DockStyle.Fill

            PrjDataBase.SetReportDataSource(report)
            viewer.rvrReport.ReportSource = report

            Dim paramDiscreteValue As ParameterDiscreteValue
            Dim paramFieldDefinitions As ParameterFieldDefinitions
            Dim paramFieldLocation As ParameterFieldDefinition
            Dim paramValues As ParameterValues

            'Param 1
            paramFieldDefinitions = report.DataDefinition.ParameterFields
            paramFieldLocation = paramFieldDefinitions.Item(0)
            paramValues = paramFieldLocation.CurrentValues

            paramDiscreteValue = New CrystalDecisions.Shared.ParameterDiscreteValue
            paramDiscreteValue.Value = Me.pvtLoan.ID
            paramValues.Add(paramDiscreteValue)
            paramFieldLocation.ApplyCurrentValues(paramValues)

            'Param 2
            paramFieldDefinitions = report.DataDefinition.ParameterFields
            paramFieldLocation = paramFieldDefinitions.Item(1)
            paramValues = paramFieldLocation.CurrentValues

            paramDiscreteValue = New CrystalDecisions.Shared.ParameterDiscreteValue
            paramDiscreteValue.Value = Me.pvtLoan.ID
            paramValues.Add(paramDiscreteValue)
            paramFieldLocation.ApplyCurrentValues(paramValues)

            'Param 3
            paramFieldDefinitions = report.DataDefinition.ParameterFields
            paramFieldLocation = paramFieldDefinitions.Item(2)
            paramValues = paramFieldLocation.CurrentValues

            paramDiscreteValue = New CrystalDecisions.Shared.ParameterDiscreteValue
            paramDiscreteValue.Value = Me.pvtLoan.ID
            paramValues.Add(paramDiscreteValue)
            paramFieldLocation.ApplyCurrentValues(paramValues)

            'Param 4
            paramFieldDefinitions = report.DataDefinition.ParameterFields
            paramFieldLocation = paramFieldDefinitions.Item(3)
            paramValues = paramFieldLocation.CurrentValues

            paramDiscreteValue = New CrystalDecisions.Shared.ParameterDiscreteValue
            paramDiscreteValue.Value = DataReadWrite.GetSystemDate()
            paramValues.Add(paramDiscreteValue)
            paramFieldLocation.ApplyCurrentValues(paramValues)

            'Param 5
            paramFieldDefinitions = report.DataDefinition.ParameterFields
            paramFieldLocation = paramFieldDefinitions.Item(4)
            paramValues = paramFieldLocation.CurrentValues

            paramDiscreteValue = New CrystalDecisions.Shared.ParameterDiscreteValue
            paramDiscreteValue.Value = Me.pvtLoan.ID
            paramValues.Add(paramDiscreteValue)
            paramFieldLocation.ApplyCurrentValues(paramValues)

            'Param 6
            paramFieldDefinitions = report.DataDefinition.ParameterFields
            paramFieldLocation = paramFieldDefinitions.Item(5)
            paramValues = paramFieldLocation.CurrentValues

            paramDiscreteValue = New CrystalDecisions.Shared.ParameterDiscreteValue
            paramDiscreteValue.Value = Me.pvtLoan.ID
            paramValues.Add(paramDiscreteValue)
            paramFieldLocation.ApplyCurrentValues(paramValues)

            'Param 7
            paramFieldDefinitions = report.DataDefinition.ParameterFields
            paramFieldLocation = paramFieldDefinitions.Item(6)
            paramValues = paramFieldLocation.CurrentValues

            paramDiscreteValue = New CrystalDecisions.Shared.ParameterDiscreteValue
            paramDiscreteValue.Value = Me.pvtLoan.ID
            paramValues.Add(paramDiscreteValue)
            paramFieldLocation.ApplyCurrentValues(paramValues)

            'Param 8
            paramFieldDefinitions = report.DataDefinition.ParameterFields
            paramFieldLocation = paramFieldDefinitions.Item(7)
            paramValues = paramFieldLocation.CurrentValues

            paramDiscreteValue = New CrystalDecisions.Shared.ParameterDiscreteValue
            paramDiscreteValue.Value = Me.pvtLoan.ID
            paramValues.Add(paramDiscreteValue)
            paramFieldLocation.ApplyCurrentValues(paramValues)

            CType(report.Section1.ReportObjects("txtLoanNo"), TextObject).Text = Me.pvtLoan.ID
            viewer.rvrReport.Refresh()
            viewer.Text = "Loan Summary"
            viewer.Show()
        End If
    End Sub
End Class