
Imports CrystalDecisions.CrystalReports.Engine

Public Class frmReportInstallmentSheet

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub frmInterestSheet_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        comYear.Text = Format(DateTime.Now, "yyyy")

        If Me.Text = "Monthly Interest Summary" Then
            Me.comProject.SelectedIndex = 0
            Me.comProject.Enabled = False
            Me.comProduct.SelectedIndex = 0
            Me.comProduct.Enabled = False
            Me.RadioButton1.Enabled = False
            Me.RadioButton2.Enabled = False
        End If
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        If comProject.Text = "" Then
            MsgBox("Select a branch name from the list", MsgBoxStyle.Information, "Print")
            comProject.Focus()
        ElseIf comProduct.Text = "" Then
            MsgBox("Select a product name from the list", MsgBoxStyle.Information, "Print")
            comProduct.Focus()
        ElseIf comMonth.Text = "" Then
            MsgBox("Select a month from the list", MsgBoxStyle.Information, "Print")
            comMonth.Focus()
        Else

            If Me.Text = "Installment Sheet" Then
                Me.PrintInterestSheet()
            ElseIf Me.Text = "Monthly Interest Summary" Then
                Me.PrintInterestSummary()
            End If
        End If

    End Sub

    Private Sub PrintInterestSheet()
        Dim FDate, TDate As Date
        Dim LDate As String = ""

        FDate = CDate((comMonth.SelectedIndex + 1).ToString & "/01/" & comYear.Text)

        TDate = DateSerial(Year(FDate.Date()), Month(FDate.Date()) + 1, 0)

        LDate = Format(DateSerial(Year(FDate.Date()), Month(FDate.Date()), 0), "MMMM, yyyy")

        'DateSerial(Year(Date()), Month(Date()),0)

        Dim cryRpt As rptInstallmentSheet = New rptInstallmentSheet
        Dim rptForm As frmReportViewer = New frmReportViewer
        rptForm.MdiParent = frmHome
        rptForm.Dock = DockStyle.Fill
        PrjDataBase.SetReportDataSource(cryRpt)
        rptForm.rvrReport.ReportSource = cryRpt

        CType(cryRpt.Section1.ReportObjects("Text1"), TextObject).Text = comMonth.Text & ", " & comYear.Text
        CType(cryRpt.Section1.ReportObjects("Text2"), TextObject).Text = comProject.Text
        CType(cryRpt.Section1.ReportObjects("Text3"), TextObject).Text = comProduct.Text
        CType(cryRpt.Section1.ReportObjects("Text20"), TextObject).Text = LDate

        If RadioButton1.Checked = True Then

            If comProject.Text = "All Branch" Then
                If comProduct.Text = "All Product" Then
                    rptForm.rvrReport.SelectionFormula = "{V_InterestSheet.DueDate}>= #" & FDate.Date & "# and {V_InterestSheet.DueDate}<= #" & TDate.Date & "# " _
                                                         & "and {V_InterestSheet.Purpose}= '" & RadioButton1.Text & "'"
                Else
                    rptForm.rvrReport.SelectionFormula = "{V_InterestSheet.DueDate}>= #" & FDate.Date & "# and {V_InterestSheet.DueDate}<= #" & TDate.Date & "# " _
                                                         & "and {V_InterestSheet.Purpose}= '" & RadioButton1.Text & "' and {V_InterestSheet.GroupName}= '" & comProduct.Text & "'"
                End If

            Else
                If comProduct.Text = "All Product" Then
                    rptForm.rvrReport.SelectionFormula = "{V_InterestSheet.DueDate}>= #" & FDate.Date & "# and {V_InterestSheet.DueDate}<= #" & TDate.Date & "# " _
                                                         & "and {V_InterestSheet.Purpose}= '" & RadioButton1.Text & "' and {V_InterestSheet.BranchName}= '" & comProject.Text & "'"
                Else
                    rptForm.rvrReport.SelectionFormula = "{V_InterestSheet.DueDate}>= #" & FDate.Date & "# and {V_InterestSheet.DueDate}<= #" & TDate.Date & "# " _
                                                         & "and {V_InterestSheet.Purpose}= '" & RadioButton1.Text & "' and {V_InterestSheet.BranchName}= '" & comProject.Text & "' " _
                                                         & "and {V_InterestSheet.GroupName}= '" & comProduct.Text & "'"
                End If
            End If

            CType(cryRpt.Section1.ReportObjects("Text7"), TextObject).Text = "Monthly Installment Sheet (" & RadioButton1.Text & ")"
            rptForm.rvrReport.Refresh()
            rptForm.Text = "Monthly Installment Sheet (" & RadioButton1.Text & ") Preview"

        ElseIf RadioButton2.Checked = True Then

            If comProject.Text = "All Branch" Then
                If comProduct.Text = "All Product" Then
                    rptForm.rvrReport.SelectionFormula = "{V_InterestSheet.DueDate}>= #" & FDate.Date & "# and {V_InterestSheet.DueDate}<= #" & TDate.Date & "# " _
                                                         & "and {V_InterestSheet.Purpose}= '" & RadioButton2.Text & "'"
                Else
                    rptForm.rvrReport.SelectionFormula = "{V_InterestSheet.DueDate}>= #" & FDate.Date & "# and {V_InterestSheet.DueDate}<= #" & TDate.Date & "# " _
                                                         & "and {V_InterestSheet.Purpose}= '" & RadioButton2.Text & "' and {V_InterestSheet.GroupName}= '" & comProduct.Text & "'"
                End If

            Else
                If comProduct.Text = "All Product" Then
                    rptForm.rvrReport.SelectionFormula = "{V_InterestSheet.DueDate}>= #" & FDate.Date & "# and {V_InterestSheet.DueDate}<= #" & TDate.Date & "# " _
                                                         & "and {V_InterestSheet.Purpose}= '" & RadioButton2.Text & "' and {V_InterestSheet.BranchName}= '" & comProject.Text & "'"
                Else
                    rptForm.rvrReport.SelectionFormula = "{V_InterestSheet.DueDate}>= #" & FDate.Date & "# and {V_InterestSheet.DueDate}<= #" & TDate.Date & "# " _
                                                         & "and {V_InterestSheet.Purpose}= '" & RadioButton2.Text & "' and {V_InterestSheet.BranchName}= '" & comProject.Text & "' " _
                                                         & "and {V_InterestSheet.GroupName}= '" & comProduct.Text & "'"
                End If
            End If

            CType(cryRpt.Section1.ReportObjects("Text7"), TextObject).Text = "Monthly Installment Sheet (" & RadioButton2.Text & ")"
            rptForm.rvrReport.Refresh()
            rptForm.Text = "Monthly Installment Sheet (" & RadioButton2.Text & ") Preview"
        End If

        rptForm.Show()
    End Sub

    Private Sub PrintInterestSummary()
        Dim FDate, TDate As Date
        Dim LDate As String = ""

        FDate = CDate((comMonth.SelectedIndex + 1).ToString & "/01/" & comYear.Text)

        TDate = DateSerial(Year(FDate.Date()), Month(FDate.Date()) + 1, 0)

        LDate = Format(DateSerial(Year(FDate.Date()), Month(FDate.Date()), 0), "MMMM, yyyy")

        'DateSerial(Year(Date()), Month(Date()),0)

        Dim report As reportInterestReceivableSummary = New reportInterestReceivableSummary()
        Dim viewer As frmReportViewer = New frmReportViewer
        viewer.MdiParent = frmHome
        viewer.Dock = DockStyle.Fill
        PrjDataBase.SetReportDataSource(report)
        viewer.rvrReport.ReportSource = report

        CType(report.Section1.ReportObjects("txtChargedMonth"), TextObject).Text = LDate
        CType(report.Section1.ReportObjects("txtDueMonth"), TextObject).Text = comMonth.Text & ", " & comYear.Text

        viewer.rvrReport.SelectionFormula = "{V_InterestSheet.DueDate}>= #" & FDate.Date & "# and {V_InterestSheet.DueDate}<= #" & TDate.Date & "# "
        viewer.Text = "Monthly Interest Summary Preview"
        

        CType(report.Section1.ReportObjects("Text7"), TextObject).Text = "Monthly Installment Sheet (" & RadioButton2.Text & ")"
        viewer.rvrReport.Refresh()
        viewer.Show()
    End Sub
End Class