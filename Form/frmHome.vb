Imports System.Windows.Forms

Public Class frmHome
    Private pvtUser As User
    Private updateThread As Threading.Thread

    Public Sub New()
        InitializeComponent()
        Me.pvtUser = New User()
    End Sub

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get

        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property

    Private Sub ExitToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuExit.Click
        If Me.pvtUser IsNot Nothing Then
            Dim userLog As UserLog = New UserLog(Me.pvtUser, Me.pvtUser.GetTask("Log out"), "Log out")
            userLog.Add()
        End If
        End
    End Sub

    Private Sub LoanToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuLoan.Click
        frmLoan.MdiParent = Me
        frmLoan.User = Me.pvtUser
        frmLoan.Show()
    End Sub

    Private Sub AddDistrictToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuAddDistrict.Click
        frmAddress.MdiParent = Me
        frmAddress.Show()
        frmAddress.User = Me.pvtUser
    End Sub

    Private Sub LoanCalculatorToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuLoanCalculator.Click
        Dim loanCalculator As frmLoanCalculator = New frmLoanCalculator
        loanCalculator.MdiParent = Me
        loanCalculator.Show()
    End Sub

    Private Sub PEMIScheduleToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuPemiSchedule.Click
        frmPemiSchedule.User = Me.User
        frmPemiSchedule.MdiParent = Me
        frmPemiSchedule.Show()
    End Sub


    Private Sub ScheduleToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuSchedule.Click
        Dim form As frmSchedule = New frmSchedule()

        form.MdiParent = Me
        form.User = Me.pvtUser
        form.Show()
    End Sub

    Private Sub RescheduleToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuReschedule.Click
        Dim form As frmReSchedule = New frmReSchedule()

        form.MdiParent = Me
        form.User = Me.pvtUser
        form.Show()
    End Sub

    Private Sub mnuPerson_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuPerson.Click
        Dim form As frmPerson = New frmPerson()
        form.MdiParent = Me
        form.User = Me.pvtUser
        form.Show()
    End Sub

    Private Sub mnuCompany_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCompany.Click
        Dim form As frmCompany = New frmCompany()

        form.MdiParent = Me
        form.User = Me.pvtUser
        form.Show()
    End Sub

    Private Sub mnuPostReceivable_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuPostReceivable.Click
        Dim form As frmReceivable = New frmReceivable(Me.pvtUser)
        form.MdiParent = Me
        form.Show()
    End Sub

    Private Sub mnuFindLoan_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuFindLoan.Click
        frmCustomerLoanRelation.MdiParent = Me
        frmCustomerLoanRelation.User = Me.pvtUser
        frmCustomerLoanRelation.Show()
    End Sub

    Private Sub mnuAddUser_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuAddUser.Click
        frmUser.MdiParent = Me
        frmUser.User = Me.pvtUser
        frmUser.Show()
    End Sub

    Private Sub mnuChangePassword_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuChangePassword.Click
        frmChangePassword.MdiParent = Me
        frmChangePassword.User = Me.pvtUser
        frmChangePassword.Show()
    End Sub

    Private Sub MonthlyInstallmentSheetToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub SanctionReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub frmHome_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        If Me.pvtUser IsNot Nothing Then
            Dim userlog As UserLog = New UserLog(Me.pvtUser, Me.pvtUser.GetTask("Log out"), "Log out")
            userlog.Add()
        End If
    End Sub

    Private Sub frmHome_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.UserPrivilege()
        Me.mnuLogin.Enabled = False
        Me.mnuLoanClose.Enabled = False
        mnuChequeResendRequest.Enabled = False
    End Sub

    Private Sub UserPrivilege()
        If Not Me.pvtUser.IsPermitted("View Loan") Then mnuLoan.Enabled = False
        If Not Me.pvtUser.IsPermitted("View Person") Then mnuPerson.Enabled = False
        If Not Me.pvtUser.IsPermitted("View Company") Then mnuCompany.Enabled = False
        If Not Me.pvtUser.IsPermitted("Customer-Loan Relation") Then mnuFindLoan.Enabled = False
        If Not Me.pvtUser.IsPermitted("Loan Summary") Then LoanSummaryToolStripMenuItem.Enabled = False
        If Not Me.pvtUser.IsPermitted("State Change") Then mnuStateChange.Enabled = False
        If Not Me.pvtUser.IsPermitted("Loan Disbursement") Then mnuLoanDisbursement.Enabled = False
        If Not Me.pvtUser.IsPermitted("Loan Enhancement") Then mnuLoanEnhancement.Enabled = False
        If Not Me.pvtUser.IsPermitted("Prepayment") Then mnuPrepayment.Enabled = False
        If Not Me.pvtUser.IsPermitted("Loan Close") Then mnuLoanClose.Enabled = False
        If Not Me.pvtUser.IsPermitted("View Schedule") Then mnuSchedule.Enabled = False
        If Not Me.pvtUser.IsPermitted("Create Schedule") Then
            mnuPemiSchedule.Enabled = False
            mnuReschedule.Enabled = False
        End If
        If Not Me.pvtUser.IsPermitted("View Cheque") Then mnuChequeReceive.Enabled = False
        If Not Me.pvtUser.IsPermitted("Cancel Cheque") Then mnuChequeCancel.Enabled = False
        If Not Me.pvtUser.IsPermitted("Post Interest Receivable") Then mnuPostReceivable.Enabled = False
        If Not Me.pvtUser.IsPermitted("Cheque Encashment") Then mnuSendToBank.Enabled = False
        If Not Me.pvtUser.IsPermitted("Receive Returned Cheque") Then mnuReturnFromBank.Enabled = False
        If Not Me.pvtUser.IsPermitted("Process NC Overdue") Then mnuNoCheque.Enabled = False
        If Not Me.pvtUser.IsPermitted("Request for Cheque") Then mnuChequeRequest.Enabled = False
        If Not Me.pvtUser.IsPermitted("Cash Payment") Then mnuCashPayment.Enabled = False
        If Not Me.pvtUser.IsPermitted("View Payment") Then mnuPaymentReceipt.Enabled = False
        If Not Me.pvtUser.IsPermitted("Add/Clear Overdue") Then mnuAddClearOverdue.Enabled = False
        If Not Me.pvtUser.IsPermitted("Add Suspense") Then mnuAddSuspense.Enabled = False
        If Not Me.pvtUser.IsPermitted("Reverse Suspense") Then mnuReverseSuspense.Enabled = False
        If Not Me.pvtUser.IsPermitted("Post Additional Interest") Then mnuAdditionalInterest.Enabled = False
        If Not Me.pvtUser.IsPermitted("Loan Calculator") Then mnuLoanCalculator.Enabled = False
        If Not Me.pvtUser.IsPermitted("Add District") Then mnuAddDistrict.Enabled = False
        If Not Me.pvtUser.IsPermitted("Report - Monthly Installment Sheet") Then mnuMonthlyInstallmentSheet.Enabled = False
        'If Not Me.pvtUser.IsPermitted("Report - Sanction") Then mnuSanctionReport.Enabled = False
        'If Not Me.pvtUser.IsPermitted("Report - Encashment") Then ChequeToolStripMenuItem.Enabled = False
        If Not Me.pvtUser.IsPermitted("Report - Overdue List") Then OverduleListToolStripMenuItem.Enabled = False
        If Not Me.pvtUser.IsPermitted("Report - Overdue List") Then OverduleListToolStripMenuItem.Enabled = False
    End Sub

    Private Sub mnuSendToBank_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuSendToBank.Click
        Dim MyForm As frmChequeSend = New frmChequeSend(Me.pvtUser)

        MyForm.MdiParent = Me
        MyForm.Show()
    End Sub

    Private Sub mnuReturnFromBank_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuReturnFromBank.Click
        Dim myForm As frmChequeDishonor = New frmChequeDishonor(Me.pvtUser)
        myForm.MdiParent = Me
        myForm.Show()
    End Sub

    Private Sub ChequeCancelToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuChequeCancel.Click
        Dim form As frmChequeCancel = New frmChequeCancel

        form.MdiParent = Me
        form.User = Me.pvtUser
        form.Show()
    End Sub

    Private Sub OverduleListToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OverduleListToolStripMenuItem.Click
        Dim form As frmRptOverdue = New frmRptOverdue()
        form.MdiParent = Me
        form.User = Me.pvtUser
        form.Show()
    End Sub


    Private Sub mnuNoCheque_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuNoCheque.Click
        frmNoCheque.MdiParent = Me
        frmNoCheque.User = Me.pvtUser
        frmNoCheque.Show()
    End Sub

    Private Sub mnuChequeResendRequest_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuChequeResendRequest.Click
        frmChequeResendReq.User = Me.pvtUser
        frmChequeResendReq.Show()
    End Sub

    Private Sub mnuDishonorFollowup_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuDishonorFollowup.Click
        'frmDishonorListFollowup.MdiParent = Me
        'frmDishonorListFollowup.Show()
    End Sub

    Private Sub mnuLogout_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuLogout.Click
        If MsgBox("Are you sure?", MsgBoxStyle.YesNo, "Log Out") = MsgBoxResult.Yes Then
            Dim userlog As UserLog = New UserLog(Me.pvtUser, Me.pvtUser.GetTask("Log out"), "Log out")
            userlog.Add()

            Me.pvtUser = Nothing
            frmLogin.IsFirstTime = False

            For Each Form As Windows.Forms.Form In MdiChildren
                Form.Close()
            Next

            Me.LockEachMenu(True)
            Me.mnuAdmin.Enabled = True
            Me.mnuLogin.Enabled = True
            Me.mnuExit.Enabled = True

        End If
    End Sub

    Private Sub LockEachMenu(ByRef lock As Boolean)
        For Each item As ToolStripMenuItem In MenuStrip1.Items
            LockMenuItems(item, lock)
            item.Enabled = Not lock
        Next
    End Sub

    Private Sub LockMenuItems(ByRef menuItem As ToolStripMenuItem, ByVal lock As Boolean)
        For Each item As ToolStripMenuItem In menuItem.DropDownItems.OfType(Of ToolStripMenuItem)()
            If item.DropDownItems.OfType(Of ToolStripMenuItem).Count > 0 Then
                LockMenuItems(item, lock)
            End If
            item.Enabled = Not lock
        Next
    End Sub

    Private Sub mnuLogin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuLogin.Click
        frmLogin.txtUserId.Text = ""
        frmLogin.txtPassword.Text = ""
        frmLogin.Show()
        frmLogin.txtUserId.Focus()
    End Sub

    Public Sub ActivateHome()
        Me.LockEachMenu(False)

        If Me.pvtUser IsNot Nothing Then
            Me.UserPrivilege()
        End If

        Me.mnuLogin.Enabled = False
        Me.mnuLoanClose.Enabled = False
        mnuChequeResendRequest.Enabled = False
    End Sub

    Private Sub mnuGrantPermission_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuGrantPermission.Click
        frmUserPermission.MdiParent = Me

        frmUserPermission.User = Me.pvtUser
        frmUserPermission.Show()
    End Sub

    Private Sub mnuCashPayment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCashPayment.Click
        frmCashPayment.MdiParent = Me
        frmCashPayment.User = Me.pvtUser
        frmCashPayment.Show()
    End Sub

    Private Sub mnuPaymentReceipt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuPaymentReceipt.Click
        frmPaymentReceipt.MdiParent = Me
        frmPaymentReceipt.User = Me.pvtUser
        frmPaymentReceipt.Show()
    End Sub

    Private Sub mnuPrepayment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuPrepayment.Click
        frmPrepayment.MdiParent = Me
        frmPrepayment.User = Me.pvtUser
        frmPrepayment.Show()
    End Sub

    Private Sub mnuAddSuspense_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuAddSuspense.Click
        frmInterestSuspense.MdiParent = Me
        frmInterestSuspense.User = Me.pvtUser
        frmInterestSuspense.Show()
    End Sub

    Private Sub mnuReverseSuspense_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuReverseSuspense.Click
        frmReverseSuspense.MdiParent = Me
        frmReverseSuspense.User = Me.pvtUser
        frmReverseSuspense.Show()
    End Sub

    Private Sub mnuAdditionalInterest_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuAdditionalInterest.Click
        frmAdditionalInterest.MdiParent = Me
        frmAdditionalInterest.User = Me.pvtUser
        frmAdditionalInterest.Show()
    End Sub

    Private Sub mnuStateChange_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuStateChange.Click
        frmStateChange.User = Me.pvtUser
        frmStateChange.MdiParent = Me
        frmStateChange.Show()
    End Sub

    Private Sub LoanSummaryToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LoanSummaryToolStripMenuItem.Click
        frmLoanSummary.User = Me.pvtUser
        frmLoanSummary.MdiParent = Me
        frmLoanSummary.Show()
    End Sub

    Private Sub mnuScheduledCheque_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuScheduledCheque.Click
        Dim form As frmCheque = New frmCheque()
        form.User = Me.pvtUser
        form.MdiParent = Me
        form.Show()
    End Sub

    Private Sub mnuAddClearOverdue_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuAddClearOverdue.Click
        Dim form As frmOverdueManipulation = New frmOverdueManipulation
        form.User = Me.pvtUser
        form.MdiParent = Me

        form.Show()
    End Sub

    Private Sub mnuChequeAssignment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuChequeAssignment.Click
        Dim form As frmChequeAssignment = New frmChequeAssignment
        form.User = Me.pvtUser
        form.MdiParent = Me

        form.Show()
    End Sub

    Private Sub PaymentAdjustmentToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PaymentAdjustmentToolStripMenuItem.Click
        Dim form As frmPaymentAdjustment = New frmPaymentAdjustment
        form.User = Me.pvtUser
        form.MdiParent = Me
        form.Show()
    End Sub

    Private Sub mnuNoChequeList_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuNoChequeList.Click
        Dim form As frmReport = New frmReport()

        form.MdiParent = Me
        form.Text = "No Cheque List"
        form.gpbDate.Enabled = False
        form.comProduct.Enabled = False
        form.Show()
    End Sub

    Private Sub mnuMonthlyInstallmentSheet_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuMonthlyInstallmentSheet.Click
        Dim form As frmReportInstallmentSheet = New frmReportInstallmentSheet()
        form.MdiParent = Me
        form.Show()
    End Sub


    Private Sub mnuLoanEnhancement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuLoanEnhancement.Click
        frmEnhancement.MdiParent = Me

        frmEnhancement.User = Me.pvtUser
        frmEnhancement.Show()
    End Sub

    Private Sub mnuSanctionReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuSanctionReport.Click
        Dim form As frmReport = New frmReport()
        form.MdiParent = Me
        form.Text = "Sanction Report"
        form.Show()
    End Sub

    Private Sub mnuLoanDisbursement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuLoanDisbursement.Click
        Dim myform As frmDisbursement = New frmDisbursement
        myform.MdiParent = Me

        myform.User = Me.pvtUser
        myform.Show()
    End Sub

    Private Sub mnuChequeSendReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuChequeSendReport.Click
        Dim form As frmReportChequeSend = New frmReportChequeSend
        form.MdiParent = Me
        form.User = Me.pvtUser
        form.Show()
    End Sub

    Private Sub LegalActionListToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LegalActionListToolStripMenuItem.Click
        Dim report As reportLegalAction = New reportLegalAction
        Dim reportViewer As frmReportViewer = New frmReportViewer

        PrjDataBase.SetReportDataSource(report)
        reportViewer.rvrReport.ReportSource = report

        reportViewer.Text = "Legal Action List Preview"
        reportViewer.MdiParent = Me
        reportViewer.Dock = DockStyle.Fill
        reportViewer.Show()
    End Sub

    Private Sub ScheduleEndListToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ScheduleEndListToolStripMenuItem.Click
        Dim form As frmEndSchedule = New frmEndSchedule()
        form.MdiParent = Me
        form.Show()
    End Sub

    Private Sub CloseListToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseListToolStripMenuItem.Click
        Dim form As frmDateRange = New frmDateRange()
        form.Text = "Close List"
        form.MdiParent = Me
        form.Show()
    End Sub

    Private Sub NewLoanToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NewLoanToolStripMenuItem.Click
        Dim form As frmDateRange = New frmDateRange()
        form.Text = "New Loan"
        form.MdiParent = Me
        form.Show()
    End Sub

    Private Sub DishonorChequeListToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DishonorChequeListToolStripMenuItem.Click
        Dim form As frmReport = New frmReport()
        'form.comProduct.Enabled = False
        form.Text = "DC Report"
        form.MdiParent = Me
        form.Show()
    End Sub

    Private Sub mnuDCLetter_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuDCLetter.Click
        Dim form As frmReport = New frmReport()
        form.Text = "DC Letter"
        form.MdiParent = Me
        form.Show()
    End Sub

    Private Sub mnuNCLetter_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuNCLetter.Click
        Dim form As frmReport = New frmReport()
        form.Text = "NC Letter"
        form.MdiParent = Me
        form.Show()
    End Sub

    Private Sub mnuMonthlyInterestSummary_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuMonthlyInterestSummary.Click
        Dim form As frmReportInstallmentSheet = New frmReportInstallmentSheet()
        form.Text = "Monthly Interest Summary"
        form.MdiParent = Me
        form.Show()
    End Sub

    Private Sub mnuUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuUpdate.Click
        updateThread = New Threading.Thread(AddressOf MyThread.CheckUpdate)
        updateThread.Start()
    End Sub
End Class
