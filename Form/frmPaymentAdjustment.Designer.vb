<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPaymentAdjustment
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.txtLoanNo = New System.Windows.Forms.TextBox
        Me.lblClientName = New System.Windows.Forms.Label
        Me.lblLoanNo = New System.Windows.Forms.Label
        Me.lblRecordDate = New System.Windows.Forms.Label
        Me.lblPaymentType = New System.Windows.Forms.Label
        Me.lblPaymentMode = New System.Windows.Forms.Label
        Me.lblPaymentId = New System.Windows.Forms.Label
        Me.lblAmount = New System.Windows.Forms.Label
        Me.txtPaymentId = New System.Windows.Forms.TextBox
        Me.txtAmount = New System.Windows.Forms.TextBox
        Me.cmbPaymentType = New System.Windows.Forms.ComboBox
        Me.cmbMode = New System.Windows.Forms.ComboBox
        Me.dtpRecordDate = New System.Windows.Forms.DateTimePicker
        Me.btnSave = New System.Windows.Forms.Button
        Me.btnClose = New System.Windows.Forms.Button
        Me.gpbPaymentDetail = New System.Windows.Forms.GroupBox
        Me.lblColon6 = New System.Windows.Forms.Label
        Me.lblColon3 = New System.Windows.Forms.Label
        Me.lblColon5 = New System.Windows.Forms.Label
        Me.lblColon4 = New System.Windows.Forms.Label
        Me.lblColon2 = New System.Windows.Forms.Label
        Me.lblColon1 = New System.Windows.Forms.Label
        Me.gpbPaymentDetail.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtLoanNo
        '
        Me.txtLoanNo.Location = New System.Drawing.Point(132, 17)
        Me.txtLoanNo.Name = "txtLoanNo"
        Me.txtLoanNo.Size = New System.Drawing.Size(92, 20)
        Me.txtLoanNo.TabIndex = 0
        Me.txtLoanNo.Text = "SYN-000-00-VH"
        '
        'lblClientName
        '
        Me.lblClientName.Location = New System.Drawing.Point(246, 20)
        Me.lblClientName.Name = "lblClientName"
        Me.lblClientName.Size = New System.Drawing.Size(165, 22)
        Me.lblClientName.TabIndex = 1
        Me.lblClientName.Text = "Mr Client Howlader"
        '
        'lblLoanNo
        '
        Me.lblLoanNo.AutoSize = True
        Me.lblLoanNo.Location = New System.Drawing.Point(29, 17)
        Me.lblLoanNo.Name = "lblLoanNo"
        Me.lblLoanNo.Size = New System.Drawing.Size(51, 13)
        Me.lblLoanNo.TabIndex = 1
        Me.lblLoanNo.Text = "Loan No."
        '
        'lblRecordDate
        '
        Me.lblRecordDate.AutoSize = True
        Me.lblRecordDate.Location = New System.Drawing.Point(279, 27)
        Me.lblRecordDate.Name = "lblRecordDate"
        Me.lblRecordDate.Size = New System.Drawing.Size(68, 13)
        Me.lblRecordDate.TabIndex = 1
        Me.lblRecordDate.Text = "Record Date"
        '
        'lblPaymentType
        '
        Me.lblPaymentType.AutoSize = True
        Me.lblPaymentType.Location = New System.Drawing.Point(14, 24)
        Me.lblPaymentType.Name = "lblPaymentType"
        Me.lblPaymentType.Size = New System.Drawing.Size(87, 13)
        Me.lblPaymentType.TabIndex = 1
        Me.lblPaymentType.Text = "Type of Payment"
        '
        'lblPaymentMode
        '
        Me.lblPaymentMode.AutoSize = True
        Me.lblPaymentMode.Location = New System.Drawing.Point(14, 57)
        Me.lblPaymentMode.Name = "lblPaymentMode"
        Me.lblPaymentMode.Size = New System.Drawing.Size(34, 13)
        Me.lblPaymentMode.TabIndex = 1
        Me.lblPaymentMode.Text = "Mode"
        '
        'lblPaymentId
        '
        Me.lblPaymentId.AutoSize = True
        Me.lblPaymentId.Location = New System.Drawing.Point(14, 87)
        Me.lblPaymentId.Name = "lblPaymentId"
        Me.lblPaymentId.Size = New System.Drawing.Size(60, 13)
        Me.lblPaymentId.TabIndex = 2
        Me.lblPaymentId.Text = "Payment Id"
        '
        'lblAmount
        '
        Me.lblAmount.AutoSize = True
        Me.lblAmount.Location = New System.Drawing.Point(279, 87)
        Me.lblAmount.Name = "lblAmount"
        Me.lblAmount.Size = New System.Drawing.Size(43, 13)
        Me.lblAmount.TabIndex = 1
        Me.lblAmount.Text = "Amount"
        '
        'txtPaymentId
        '
        Me.txtPaymentId.Location = New System.Drawing.Point(118, 84)
        Me.txtPaymentId.Name = "txtPaymentId"
        Me.txtPaymentId.Size = New System.Drawing.Size(82, 20)
        Me.txtPaymentId.TabIndex = 3
        '
        'txtAmount
        '
        Me.txtAmount.Location = New System.Drawing.Point(369, 84)
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Size = New System.Drawing.Size(82, 20)
        Me.txtAmount.TabIndex = 3
        '
        'cmbPaymentType
        '
        Me.cmbPaymentType.FormattingEnabled = True
        Me.cmbPaymentType.Location = New System.Drawing.Point(117, 24)
        Me.cmbPaymentType.Name = "cmbPaymentType"
        Me.cmbPaymentType.Size = New System.Drawing.Size(119, 21)
        Me.cmbPaymentType.TabIndex = 4
        '
        'cmbMode
        '
        Me.cmbMode.FormattingEnabled = True
        Me.cmbMode.Location = New System.Drawing.Point(118, 54)
        Me.cmbMode.Name = "cmbMode"
        Me.cmbMode.Size = New System.Drawing.Size(82, 21)
        Me.cmbMode.TabIndex = 4
        '
        'dtpRecordDate
        '
        Me.dtpRecordDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpRecordDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpRecordDate.Location = New System.Drawing.Point(369, 25)
        Me.dtpRecordDate.Name = "dtpRecordDate"
        Me.dtpRecordDate.Size = New System.Drawing.Size(82, 20)
        Me.dtpRecordDate.TabIndex = 5
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(294, 180)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(80, 26)
        Me.btnSave.TabIndex = 6
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(386, 180)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(80, 26)
        Me.btnClose.TabIndex = 6
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'gpbPaymentDetail
        '
        Me.gpbPaymentDetail.Controls.Add(Me.dtpRecordDate)
        Me.gpbPaymentDetail.Controls.Add(Me.cmbMode)
        Me.gpbPaymentDetail.Controls.Add(Me.cmbPaymentType)
        Me.gpbPaymentDetail.Controls.Add(Me.txtAmount)
        Me.gpbPaymentDetail.Controls.Add(Me.lblColon6)
        Me.gpbPaymentDetail.Controls.Add(Me.lblColon3)
        Me.gpbPaymentDetail.Controls.Add(Me.lblColon5)
        Me.gpbPaymentDetail.Controls.Add(Me.lblColon4)
        Me.gpbPaymentDetail.Controls.Add(Me.lblColon2)
        Me.gpbPaymentDetail.Controls.Add(Me.txtPaymentId)
        Me.gpbPaymentDetail.Controls.Add(Me.lblPaymentId)
        Me.gpbPaymentDetail.Controls.Add(Me.lblAmount)
        Me.gpbPaymentDetail.Controls.Add(Me.lblPaymentMode)
        Me.gpbPaymentDetail.Controls.Add(Me.lblPaymentType)
        Me.gpbPaymentDetail.Controls.Add(Me.lblRecordDate)
        Me.gpbPaymentDetail.Location = New System.Drawing.Point(15, 43)
        Me.gpbPaymentDetail.Name = "gpbPaymentDetail"
        Me.gpbPaymentDetail.Size = New System.Drawing.Size(471, 122)
        Me.gpbPaymentDetail.TabIndex = 7
        Me.gpbPaymentDetail.TabStop = False
        '
        'lblColon6
        '
        Me.lblColon6.AutoSize = True
        Me.lblColon6.Location = New System.Drawing.Point(353, 88)
        Me.lblColon6.Name = "lblColon6"
        Me.lblColon6.Size = New System.Drawing.Size(10, 13)
        Me.lblColon6.TabIndex = 1
        Me.lblColon6.Text = ":"
        '
        'lblColon3
        '
        Me.lblColon3.AutoSize = True
        Me.lblColon3.Location = New System.Drawing.Point(353, 27)
        Me.lblColon3.Name = "lblColon3"
        Me.lblColon3.Size = New System.Drawing.Size(10, 13)
        Me.lblColon3.TabIndex = 1
        Me.lblColon3.Text = ":"
        '
        'lblColon5
        '
        Me.lblColon5.AutoSize = True
        Me.lblColon5.Location = New System.Drawing.Point(101, 87)
        Me.lblColon5.Name = "lblColon5"
        Me.lblColon5.Size = New System.Drawing.Size(10, 13)
        Me.lblColon5.TabIndex = 1
        Me.lblColon5.Text = ":"
        '
        'lblColon4
        '
        Me.lblColon4.AutoSize = True
        Me.lblColon4.Location = New System.Drawing.Point(101, 57)
        Me.lblColon4.Name = "lblColon4"
        Me.lblColon4.Size = New System.Drawing.Size(10, 13)
        Me.lblColon4.TabIndex = 1
        Me.lblColon4.Text = ":"
        '
        'lblColon2
        '
        Me.lblColon2.AutoSize = True
        Me.lblColon2.Location = New System.Drawing.Point(101, 24)
        Me.lblColon2.Name = "lblColon2"
        Me.lblColon2.Size = New System.Drawing.Size(10, 13)
        Me.lblColon2.TabIndex = 1
        Me.lblColon2.Text = ":"
        '
        'lblColon1
        '
        Me.lblColon1.AutoSize = True
        Me.lblColon1.Location = New System.Drawing.Point(116, 17)
        Me.lblColon1.Name = "lblColon1"
        Me.lblColon1.Size = New System.Drawing.Size(10, 13)
        Me.lblColon1.TabIndex = 1
        Me.lblColon1.Text = ":"
        '
        'frmPaymentAdjustment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(500, 219)
        Me.Controls.Add(Me.gpbPaymentDetail)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.lblColon1)
        Me.Controls.Add(Me.lblLoanNo)
        Me.Controls.Add(Me.lblClientName)
        Me.Controls.Add(Me.txtLoanNo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmPaymentAdjustment"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Payment Adjustment"
        Me.gpbPaymentDetail.ResumeLayout(False)
        Me.gpbPaymentDetail.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtLoanNo As System.Windows.Forms.TextBox
    Friend WithEvents lblClientName As System.Windows.Forms.Label
    Friend WithEvents lblLoanNo As System.Windows.Forms.Label
    Friend WithEvents lblRecordDate As System.Windows.Forms.Label
    Friend WithEvents lblPaymentType As System.Windows.Forms.Label
    Friend WithEvents lblPaymentMode As System.Windows.Forms.Label
    Friend WithEvents lblPaymentId As System.Windows.Forms.Label
    Friend WithEvents lblAmount As System.Windows.Forms.Label
    Friend WithEvents txtPaymentId As System.Windows.Forms.TextBox
    Friend WithEvents txtAmount As System.Windows.Forms.TextBox
    Friend WithEvents cmbPaymentType As System.Windows.Forms.ComboBox
    Friend WithEvents cmbMode As System.Windows.Forms.ComboBox
    Friend WithEvents dtpRecordDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents gpbPaymentDetail As System.Windows.Forms.GroupBox
    Friend WithEvents lblColon6 As System.Windows.Forms.Label
    Friend WithEvents lblColon3 As System.Windows.Forms.Label
    Friend WithEvents lblColon5 As System.Windows.Forms.Label
    Friend WithEvents lblColon4 As System.Windows.Forms.Label
    Friend WithEvents lblColon2 As System.Windows.Forms.Label
    Friend WithEvents lblColon1 As System.Windows.Forms.Label
End Class
