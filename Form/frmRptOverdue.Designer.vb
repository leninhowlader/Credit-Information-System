<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRptOverdue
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
        Me.cmdClose = New System.Windows.Forms.Button
        Me.cmdOK = New System.Windows.Forms.Button
        Me.rbtOdSummary = New System.Windows.Forms.RadioButton
        Me.Label2 = New System.Windows.Forms.Label
        Me.lblClientName = New System.Windows.Forms.Label
        Me.txtLoanNo = New System.Windows.Forms.TextBox
        Me.rbtOdDetail = New System.Windows.Forms.RadioButton
        Me.Label6 = New System.Windows.Forms.Label
        Me.lblProduct = New System.Windows.Forms.Label
        Me.cmbProductName = New System.Windows.Forms.ComboBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.cmbProjectName = New System.Windows.Forms.ComboBox
        Me.lblBranchName = New System.Windows.Forms.Label
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.lblDate = New System.Windows.Forms.Label
        Me.lblColon1 = New System.Windows.Forms.Label
        Me.dtpProductionDate = New System.Windows.Forms.DateTimePicker
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(221, 226)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(80, 26)
        Me.cmdClose.TabIndex = 52
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'cmdOK
        '
        Me.cmdOK.Location = New System.Drawing.Point(135, 226)
        Me.cmdOK.Name = "cmdOK"
        Me.cmdOK.Size = New System.Drawing.Size(80, 26)
        Me.cmdOK.TabIndex = 51
        Me.cmdOK.Text = "OK"
        Me.cmdOK.UseVisualStyleBackColor = True
        '
        'rbtOdSummary
        '
        Me.rbtOdSummary.AutoSize = True
        Me.rbtOdSummary.Checked = True
        Me.rbtOdSummary.Location = New System.Drawing.Point(9, 121)
        Me.rbtOdSummary.Name = "rbtOdSummary"
        Me.rbtOdSummary.Size = New System.Drawing.Size(112, 17)
        Me.rbtOdSummary.TabIndex = 53
        Me.rbtOdSummary.TabStop = True
        Me.rbtOdSummary.Text = "Overdue Summary"
        Me.rbtOdSummary.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(126, 147)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(10, 13)
        Me.Label2.TabIndex = 56
        Me.Label2.Text = ":"
        '
        'lblClientName
        '
        Me.lblClientName.Location = New System.Drawing.Point(139, 169)
        Me.lblClientName.Name = "lblClientName"
        Me.lblClientName.Size = New System.Drawing.Size(163, 17)
        Me.lblClientName.TabIndex = 55
        Me.lblClientName.Text = "Client Name"
        '
        'txtLoanNo
        '
        Me.txtLoanNo.Location = New System.Drawing.Point(142, 143)
        Me.txtLoanNo.Name = "txtLoanNo"
        Me.txtLoanNo.Size = New System.Drawing.Size(86, 20)
        Me.txtLoanNo.TabIndex = 54
        '
        'rbtOdDetail
        '
        Me.rbtOdDetail.AutoSize = True
        Me.rbtOdDetail.Location = New System.Drawing.Point(9, 144)
        Me.rbtOdDetail.Name = "rbtOdDetail"
        Me.rbtOdDetail.Size = New System.Drawing.Size(117, 17)
        Me.rbtOdDetail.TabIndex = 57
        Me.rbtOdDetail.TabStop = True
        Me.rbtOdDetail.Text = "Induvisual Overdue"
        Me.rbtOdDetail.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(126, 79)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(10, 13)
        Me.Label6.TabIndex = 63
        Me.Label6.Text = ":"
        '
        'lblProduct
        '
        Me.lblProduct.AutoSize = True
        Me.lblProduct.Location = New System.Drawing.Point(6, 79)
        Me.lblProduct.Name = "lblProduct"
        Me.lblProduct.Size = New System.Drawing.Size(75, 13)
        Me.lblProduct.TabIndex = 62
        Me.lblProduct.Text = "Product Name"
        '
        'cmbProductName
        '
        Me.cmbProductName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbProductName.FormattingEnabled = True
        Me.cmbProductName.Location = New System.Drawing.Point(142, 79)
        Me.cmbProductName.Name = "cmbProductName"
        Me.cmbProductName.Size = New System.Drawing.Size(146, 21)
        Me.cmbProductName.TabIndex = 61
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(126, 48)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(10, 13)
        Me.Label5.TabIndex = 60
        Me.Label5.Text = ":"
        '
        'cmbProjectName
        '
        Me.cmbProjectName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbProjectName.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbProjectName.FormattingEnabled = True
        Me.cmbProjectName.Location = New System.Drawing.Point(142, 48)
        Me.cmbProjectName.Name = "cmbProjectName"
        Me.cmbProjectName.Size = New System.Drawing.Size(146, 21)
        Me.cmbProjectName.TabIndex = 59
        '
        'lblBranchName
        '
        Me.lblBranchName.AutoSize = True
        Me.lblBranchName.Location = New System.Drawing.Point(6, 48)
        Me.lblBranchName.Name = "lblBranchName"
        Me.lblBranchName.Size = New System.Drawing.Size(72, 13)
        Me.lblBranchName.TabIndex = 58
        Me.lblBranchName.Text = "Branch Name"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.dtpProductionDate)
        Me.GroupBox2.Controls.Add(Me.lblDate)
        Me.GroupBox2.Controls.Add(Me.lblBranchName)
        Me.GroupBox2.Controls.Add(Me.cmbProjectName)
        Me.GroupBox2.Controls.Add(Me.rbtOdDetail)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.lblColon1)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.lblClientName)
        Me.GroupBox2.Controls.Add(Me.lblProduct)
        Me.GroupBox2.Controls.Add(Me.txtLoanNo)
        Me.GroupBox2.Controls.Add(Me.rbtOdSummary)
        Me.GroupBox2.Controls.Add(Me.cmbProductName)
        Me.GroupBox2.Location = New System.Drawing.Point(13, 12)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(309, 198)
        Me.GroupBox2.TabIndex = 69
        Me.GroupBox2.TabStop = False
        '
        'lblDate
        '
        Me.lblDate.AutoSize = True
        Me.lblDate.Location = New System.Drawing.Point(6, 18)
        Me.lblDate.Name = "lblDate"
        Me.lblDate.Size = New System.Drawing.Size(30, 13)
        Me.lblDate.TabIndex = 58
        Me.lblDate.Text = "Date"
        '
        'lblColon1
        '
        Me.lblColon1.AutoSize = True
        Me.lblColon1.Location = New System.Drawing.Point(126, 18)
        Me.lblColon1.Name = "lblColon1"
        Me.lblColon1.Size = New System.Drawing.Size(10, 13)
        Me.lblColon1.TabIndex = 60
        Me.lblColon1.Text = ":"
        '
        'dtpProductionDate
        '
        Me.dtpProductionDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpProductionDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpProductionDate.Location = New System.Drawing.Point(142, 18)
        Me.dtpProductionDate.Name = "dtpProductionDate"
        Me.dtpProductionDate.Size = New System.Drawing.Size(86, 20)
        Me.dtpProductionDate.TabIndex = 64
        '
        'frmRptOverdue
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(334, 265)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.cmdOK)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmRptOverdue"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Overdue Statement"
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents cmdOK As System.Windows.Forms.Button
    Friend WithEvents rbtOdSummary As System.Windows.Forms.RadioButton
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents lblClientName As System.Windows.Forms.Label
    Friend WithEvents txtLoanNo As System.Windows.Forms.TextBox
    Friend WithEvents rbtOdDetail As System.Windows.Forms.RadioButton
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents lblProduct As System.Windows.Forms.Label
    Friend WithEvents cmbProductName As System.Windows.Forms.ComboBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents cmbProjectName As System.Windows.Forms.ComboBox
    Friend WithEvents lblBranchName As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents dtpProductionDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblDate As System.Windows.Forms.Label
    Friend WithEvents lblColon1 As System.Windows.Forms.Label
End Class
