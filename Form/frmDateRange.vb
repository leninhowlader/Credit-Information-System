Imports CrystalDecisions.CrystalReports.Engine

Public Class frmDateRange
    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub btnOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOK.Click
        If dpFDate.Value.Date > dpTDate.Value.Date Then
            MsgBox("Wrong date range, please check!", MsgBoxStyle.Critical, "Wrong Value")
        Else
            If Me.Text = "Close List" Then
                Call ShowCloseList()
            ElseIf Me.Text = "New Loan" Then
                Call ShowNewLoan()
            End If
        End If
    End Sub

    Private Sub ShowCloseList()
        Dim cryRpt As reportCloseList = New reportCloseList
        Dim rptForm As frmReportViewer = New frmReportViewer
        rptForm.MdiParent = frmHome
        rptForm.Dock = DockStyle.Fill
        PrjDataBase.SetReportDataSource(cryRpt)
        rptForm.rvrReport.ReportSource = cryRpt

        cryRpt.SetParameterValue(0, dpFDate.Value.Date)
        cryRpt.SetParameterValue(1, dpTDate.Value.Date)

        CType(cryRpt.Section1.ReportObjects("Text20"), TextObject).Text = "From : " & dpFDate.Text & "  To : " & dpTDate.Text
        rptForm.Text = "Close List Preview"

        rptForm.Show()
    End Sub

    Private Sub ShowNewLoan()
        Dim cryRpt As reportNewLoan = New reportNewLoan
        Dim rptForm As frmReportViewer = New frmReportViewer
        rptForm.MdiParent = frmHome
        rptForm.Dock = DockStyle.Fill
        PrjDataBase.SetReportDataSource(cryRpt)
        rptForm.rvrReport.ReportSource = cryRpt

        cryRpt.SetParameterValue(0, dpFDate.Value.Date)
        cryRpt.SetParameterValue(1, dpTDate.Value.Date)

        CType(cryRpt.Section1.ReportObjects("Text20"), TextObject).Text = "From : " & dpFDate.Text & "  To : " & dpTDate.Text
        rptForm.Text = "New Loan Statement Preview"
        rptForm.Show()
    End Sub
End Class