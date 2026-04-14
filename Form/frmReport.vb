Imports CrystalDecisions.CrystalReports.Engine

Public Class frmReport
    Private Sub frmReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim listOfBranch As DataTable = Domain.getBranchList()
        comProject.Items.Add("All Branch")
        For Each row As DataRow In listOfBranch.Rows
            comProject.Items.Add(row.Item(0))
        Next

        Dim listOfProduct As DataTable = Domain.getProductGroupNameList()
        comProduct.Items.Add("All Product")
        For Each row As DataRow In listOfProduct.Rows
            comProduct.Items.Add(row.Item(0))
        Next

        dpFDate.Value = DateSerial(Year(Today()), Month(Today()), 1)

        dpFDate.CustomFormat = Format("dd-MMM-yyyy")
        dpTDate.CustomFormat = Format("dd-MMM-yyyy")

        If Me.Text = "NC Letter" Then
            Label1.Text = "Year  :"
            Label3.Text = "Month  :"

            For i As Integer = Today.Year - 5 To Today.Year + 10
                cmbYear.Items.Add(i)
            Next

            cmbYear.Text = Today.Year
            cmbMonth.SelectedIndex = Today.Month - 1

            dpFDate.Visible = False
            dpTDate.Visible = False
        Else
            Label1.Text = "From  :"
            Label3.Text = "Month  :"

            cmbYear.Visible = False
            cmbMonth.Visible = False
        End If

    End Sub

    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
        Close()
    End Sub

    Private Sub ShowSanctionReport()
        If comProject.Text = "" Then
            MsgBox("Select a branch name from the list", MsgBoxStyle.Information, "Data required")
            comProject.Focus()
        ElseIf comProduct.Text = "" Then
            MsgBox("Select a product name from the list", MsgBoxStyle.Information, "Data required")
            comProduct.Focus()
        Else
            Dim cryRpt As rptSanction = New rptSanction
            Dim rptForm As frmReportViewer = New frmReportViewer
            rptForm.MdiParent = frmHome
            rptForm.Dock = DockStyle.Fill
            PrjDataBase.SetReportDataSource(cryRpt)
            rptForm.rvrReport.ReportSource = cryRpt

            CType(cryRpt.Section1.ReportObjects("Text15"), TextObject).Text = "From : " & dpFDate.Text & " To : " & dpTDate.Text
            CType(cryRpt.Section1.ReportObjects("Text16"), TextObject).Text = "Branch Name : " & comProject.Text
            CType(cryRpt.Section1.ReportObjects("Text17"), TextObject).Text = "Product Name : " & comProduct.Text


            If comProject.Text = "All Branch" Then
                If comProduct.Text = "All Product" Then
                    rptForm.rvrReport.SelectionFormula = "{V_Sanction.SanctionDate}>= #" & dpFDate.Value.Date & "# and {V_Sanction.SanctionDate}<= #" & dpTDate.Value.Date & "#"
                Else
                    rptForm.rvrReport.SelectionFormula = "{V_Sanction.SanctionDate}>= #" & dpFDate.Value.Date & "# and {V_Sanction.SanctionDate}<= #" & dpTDate.Value.Date & "# " _
                                                                 & "and {V_Sanction.Product}= '" & comProduct.Text & "'"
                End If

            Else
                If comProduct.Text = "All Product" Then
                    rptForm.rvrReport.SelectionFormula = "{V_Sanction.SanctionDate}>= #" & dpFDate.Value.Date & "# and {V_Sanction.SanctionDate}<= #" & dpTDate.Value.Date & "# " _
                                                   & "and {V_Sanction.BranchName}= '" & comProject.Text & "'"
                Else
                    rptForm.rvrReport.SelectionFormula = "{V_Sanction.SanctionDate}>= #" & dpFDate.Value.Date & "# and {V_Sanction.SanctionDate}<= #" & dpTDate.Value.Date & "# " _
                                                   & "and {V_Sanction.Product}= '" & comProduct.Text & "' and {V_Sanction.BranchName}= '" & comProject.Text & "'"
                End If
            End If

            rptForm.rvrReport.Refresh()
            rptForm.Text = "Sanction Report Preview"
            rptForm.Show()
        End If
    End Sub

    Private Sub ShowNCList()
        If comProject.Text = "" Then
            MsgBox("Select a branch name from the list", MsgBoxStyle.Information, "Data required")
            comProject.Focus()
        Else
            Dim cryRpt As rptNoChequeList = New rptNoChequeList
            Dim rptForm As frmReportViewer = New frmReportViewer
            rptForm.MdiParent = frmHome
            rptForm.Dock = DockStyle.Fill
            PrjDataBase.SetReportDataSource(cryRpt)
            rptForm.rvrReport.ReportSource = cryRpt


            CType(cryRpt.Section1.ReportObjects("Text11"), TextObject).Text = "Branch Name : " & comProject.Text



            If comProject.Text = "All Branch" Then


                rptForm.rvrReport.Refresh()
                rptForm.Text = "No Cheque List Preview"
                rptForm.Show()

            Else
                rptForm.rvrReport.SelectionFormula = "{V_ClientName.BranchName}= '" & comProject.Text & "'"

                rptForm.rvrReport.Refresh()
                rptForm.Text = "No Cheque List Preview"
                rptForm.Show()


            End If



     End If


    End Sub


    Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click
        If comProject.Enabled And comProject.Text = "" Then
            MsgBox("Please choose branch.", MsgBoxStyle.Information, Me.Text)
            comProject.Focus()
        ElseIf comProduct.Enabled And comProduct.Text = "" Then
            MsgBox("Please choose product.", MsgBoxStyle.Information, Me.Text)
            comProduct.Focus()
        Else
            If Me.Text = "Sanction Report" Then
                Call ShowSanctionReport()
            ElseIf Me.Text = "No Cheque List" Then
                Call ShowNCList()
            ElseIf Me.Text = "DC Report" Then
                Me.DCReport()
            ElseIf Me.Text = "DC Letter" Then
                Me.ProduceDCLetter()
            ElseIf Me.Text = "NC Letter" Then
                Me.ProduceNCLetter()
            End If
        End If
    End Sub

    Private Sub ProduceNCLetter()
        Dim prodate As DateTime = (Me.cmbMonth.SelectedIndex + 1).ToString & "/01/" & Me.cmbYear.Text
        Dim report As reportChequeRequireLetter = New reportChequeRequireLetter()
        Dim viewer As frmReportViewer = New frmReportViewer()

        viewer.MdiParent = frmHome
        viewer.Dock = DockStyle.Fill

        PrjDataBase.SetReportDataSource(report)
        report.SetParameterValue(0, prodate)

        viewer.rvrReport.ReportSource = report
        If comProject.Text.Trim <> "All Branch" Then
            If comProduct.Text <> "All Product" Then
                viewer.rvrReport.SelectionFormula = "{ChequeRequiredLetter;1.ProductName}= '" & comProduct.Text & "' And " _
                                                    & "{ChequeRequiredLetter;1.BranchName}= '" & comProject.Text & "'"
            Else
                viewer.rvrReport.SelectionFormula = "{ChequeRequiredLetter;1.BranchName}= '" & comProject.Text & "'"
            End If
        Else
            If comProduct.Text <> "All Product" Then
                viewer.rvrReport.SelectionFormula = "{ChequeRequiredLetter;1.ProductName}= '" & comProduct.Text & "'"
            End If
        End If

        viewer.Text = "DC Letter"
        viewer.Show()
    End Sub

    Private Sub ProduceDCLetter()
        Dim report As reportChequeDishonorLetter = New reportChequeDishonorLetter()
        Dim viewer As frmReportViewer = New frmReportViewer()
        viewer.MdiParent = frmHome
        viewer.Dock = DockStyle.Fill

        PrjDataBase.SetReportDataSource(report)
        report.SetParameterValue(0, dpFDate.Value.Date)
        report.SetParameterValue(1, dpTDate.Value.Date)

        viewer.rvrReport.ReportSource = report
        If comProject.Text.Trim <> "All Branch" Then
            If comProduct.Text <> "All Product" Then
                viewer.rvrReport.SelectionFormula = "{DishonorLetter;1.Product}= '" & comProduct.Text & "' And " _
                                                    & "{DishonorLetter;1.BranchName}= '" & comProject.Text & "'"
            Else
                viewer.rvrReport.SelectionFormula = "{DishonorLetter;1.BranchName}= '" & comProject.Text & "'"
            End If
        Else
            If comProduct.Text <> "All Product" Then
                viewer.rvrReport.SelectionFormula = "{DishonorLetter;1.Product}= '" & comProduct.Text & "'"
            End If
        End If

        viewer.Text = "DC Letter"
        viewer.Show()
    End Sub
    Private Sub DCReport()
        Dim report As reportDishonorChequeList = New reportDishonorChequeList
        Dim rptForm As frmReportViewer = New frmReportViewer
        rptForm.MdiParent = frmHome
        rptForm.Dock = DockStyle.Fill
        PrjDataBase.SetReportDataSource(report)
        rptForm.rvrReport.ReportSource = report

        report.SetParameterValue(0, dpFDate.Value.Date)
        report.SetParameterValue(1, dpTDate.Value.Date)

        If comProject.Text.Trim <> "All Branch" Then
            If comProduct.Text <> "All Product" Then
                rptForm.rvrReport.SelectionFormula = "{DishoniredChequeList;1.ProductName}= '" & comProduct.Text & "' And " _
                                                    & "{DishoniredChequeList;1.BranchName}= '" & comProject.Text & "'"
            Else
                rptForm.rvrReport.SelectionFormula = "{DishoniredChequeList;1.BranchName}= '" & comProject.Text & "'"
            End If
        Else
            If comProduct.Text <> "All Product" Then
                rptForm.rvrReport.SelectionFormula = "{DishoniredChequeList;1.ProductName}= '" & comProduct.Text & "'"
            End If
        End If

        CType(report.Section1.ReportObjects("Text20"), TextObject).Text = "Dishonor From : " & dpFDate.Text & "  To : " & dpTDate.Text
        CType(report.Section1.ReportObjects("txtBranchName"), TextObject).Text = "Branch Name : " & comProject.Text
        CType(report.Section1.ReportObjects("txtProductName"), TextObject).Text = "Product Name : " & comProduct.Text

        rptForm.Text = "Dishonored Cheque List Preview"

        rptForm.Show()
    End Sub

End Class