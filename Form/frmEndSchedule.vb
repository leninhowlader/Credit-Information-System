Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared

Public Class frmEndSchedule

    Private Sub frmEndSchedule_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        comYear.Text = Format(DateTime.Now, "yyyy")
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        If comMonth.Text = "" Then
            MsgBox("Select a month from the list", MsgBoxStyle.Information, "Print")
            comMonth.Focus()
        Else

            Dim FDate, TDate As Date
            Dim LDate As String = ""

            FDate = CDate((comMonth.SelectedIndex + 1).ToString & "/01/" & comYear.Text)

            TDate = DateSerial(Year(FDate.Date()), Month(FDate.Date()) + 1, 0)

            LDate = Format(DateSerial(Year(FDate.Date()), Month(FDate.Date()), 0), "MMMM, yyyy")


            Dim cryRpt As reportEndSchedue = New reportEndSchedue
            Dim rptForm As frmReportViewer = New frmReportViewer
            rptForm.MdiParent = frmHome
            rptForm.Dock = DockStyle.Fill
            PrjDataBase.SetReportDataSource(cryRpt)
            rptForm.rvrReport.ReportSource = cryRpt

            cryRpt.SetParameterValue(0, FDate)
            cryRpt.SetParameterValue(1, TDate)

            CType(cryRpt.Section1.ReportObjects("Text1"), TextObject).Text = comMonth.Text & ", " & comYear.Text
            CType(cryRpt.Section1.ReportObjects("Text20"), TextObject).Text = LDate

            rptForm.Text = "Schedule End Statement Preview"

            rptForm.Show()
        End If
    End Sub
End Class