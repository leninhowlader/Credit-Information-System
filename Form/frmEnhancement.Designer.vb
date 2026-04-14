<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmEnhancement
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
        Me.lblLoanNo = New System.Windows.Forms.Label
        Me.lblClientName = New System.Windows.Forms.Label
        Me.dgvSanctionHistory = New System.Windows.Forms.DataGridView
        Me.lblHistory = New System.Windows.Forms.Label
        Me.gpbNewEntry = New System.Windows.Forms.GroupBox
        Me.lblSanctionDate = New System.Windows.Forms.Label
        Me.dtpDate = New System.Windows.Forms.DateTimePicker
        Me.lblSanctionAmount = New System.Windows.Forms.Label
        Me.txtSanctionAmount = New System.Windows.Forms.TextBox
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnSave = New System.Windows.Forms.Button
        Me.lblTotalSanction = New System.Windows.Forms.Label
        Me.txtTotalSanction = New System.Windows.Forms.TextBox
        Me.Label1 = New System.Windows.Forms.Label
        CType(Me.dgvSanctionHistory, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gpbNewEntry.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtLoanNo
        '
        Me.txtLoanNo.Location = New System.Drawing.Point(105, 18)
        Me.txtLoanNo.Name = "txtLoanNo"
        Me.txtLoanNo.Size = New System.Drawing.Size(108, 20)
        Me.txtLoanNo.TabIndex = 2
        '
        'lblLoanNo
        '
        Me.lblLoanNo.AutoSize = True
        Me.lblLoanNo.Location = New System.Drawing.Point(12, 21)
        Me.lblLoanNo.Name = "lblLoanNo"
        Me.lblLoanNo.Size = New System.Drawing.Size(71, 13)
        Me.lblLoanNo.TabIndex = 1
        Me.lblLoanNo.Text = "Loan Number"
        '
        'lblClientName
        '
        Me.lblClientName.AutoSize = True
        Me.lblClientName.Location = New System.Drawing.Point(228, 21)
        Me.lblClientName.Name = "lblClientName"
        Me.lblClientName.Size = New System.Drawing.Size(0, 13)
        Me.lblClientName.TabIndex = 3
        '
        'dgvSanctionHistory
        '
        Me.dgvSanctionHistory.AllowUserToAddRows = False
        Me.dgvSanctionHistory.AllowUserToDeleteRows = False
        Me.dgvSanctionHistory.AllowUserToResizeColumns = False
        Me.dgvSanctionHistory.AllowUserToResizeRows = False
        Me.dgvSanctionHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvSanctionHistory.Location = New System.Drawing.Point(15, 70)
        Me.dgvSanctionHistory.Name = "dgvSanctionHistory"
        Me.dgvSanctionHistory.RowHeadersWidth = 27
        Me.dgvSanctionHistory.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.dgvSanctionHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvSanctionHistory.Size = New System.Drawing.Size(425, 131)
        Me.dgvSanctionHistory.TabIndex = 5
        Me.dgvSanctionHistory.TabStop = False
        '
        'lblHistory
        '
        Me.lblHistory.AutoSize = True
        Me.lblHistory.Location = New System.Drawing.Point(12, 51)
        Me.lblHistory.Name = "lblHistory"
        Me.lblHistory.Size = New System.Drawing.Size(164, 13)
        Me.lblHistory.TabIndex = 4
        Me.lblHistory.Text = "Sanction/Enhancement History  :"
        '
        'gpbNewEntry
        '
        Me.gpbNewEntry.Controls.Add(Me.lblSanctionDate)
        Me.gpbNewEntry.Controls.Add(Me.dtpDate)
        Me.gpbNewEntry.Controls.Add(Me.lblSanctionAmount)
        Me.gpbNewEntry.Controls.Add(Me.txtSanctionAmount)
        Me.gpbNewEntry.Location = New System.Drawing.Point(15, 241)
        Me.gpbNewEntry.Name = "gpbNewEntry"
        Me.gpbNewEntry.Size = New System.Drawing.Size(425, 50)
        Me.gpbNewEntry.TabIndex = 9
        Me.gpbNewEntry.TabStop = False
        Me.gpbNewEntry.Text = "Add New Entry"
        '
        'lblSanctionDate
        '
        Me.lblSanctionDate.AutoSize = True
        Me.lblSanctionDate.Location = New System.Drawing.Point(245, 22)
        Me.lblSanctionDate.Name = "lblSanctionDate"
        Me.lblSanctionDate.Size = New System.Drawing.Size(39, 13)
        Me.lblSanctionDate.TabIndex = 12
        Me.lblSanctionDate.Text = "Date  :"
        '
        'dtpDate
        '
        Me.dtpDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDate.Location = New System.Drawing.Point(315, 19)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(93, 20)
        Me.dtpDate.TabIndex = 13
        '
        'lblSanctionAmount
        '
        Me.lblSanctionAmount.AutoSize = True
        Me.lblSanctionAmount.Location = New System.Drawing.Point(13, 22)
        Me.lblSanctionAmount.Name = "lblSanctionAmount"
        Me.lblSanctionAmount.Size = New System.Drawing.Size(52, 13)
        Me.lblSanctionAmount.TabIndex = 10
        Me.lblSanctionAmount.Text = "Amount  :"
        '
        'txtSanctionAmount
        '
        Me.txtSanctionAmount.Location = New System.Drawing.Point(75, 19)
        Me.txtSanctionAmount.Name = "txtSanctionAmount"
        Me.txtSanctionAmount.Size = New System.Drawing.Size(95, 20)
        Me.txtSanctionAmount.TabIndex = 11
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(343, 305)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(80, 26)
        Me.btnClose.TabIndex = 15
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(257, 305)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(80, 26)
        Me.btnSave.TabIndex = 14
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'lblTotalSanction
        '
        Me.lblTotalSanction.AutoSize = True
        Me.lblTotalSanction.Location = New System.Drawing.Point(235, 211)
        Me.lblTotalSanction.Name = "lblTotalSanction"
        Me.lblTotalSanction.Size = New System.Drawing.Size(31, 13)
        Me.lblTotalSanction.TabIndex = 6
        Me.lblTotalSanction.Text = "Total"
        '
        'txtTotalSanction
        '
        Me.txtTotalSanction.BackColor = System.Drawing.Color.White
        Me.txtTotalSanction.Location = New System.Drawing.Point(299, 208)
        Me.txtTotalSanction.Name = "txtTotalSanction"
        Me.txtTotalSanction.ReadOnly = True
        Me.txtTotalSanction.Size = New System.Drawing.Size(124, 20)
        Me.txtTotalSanction.TabIndex = 8
        Me.txtTotalSanction.TabStop = False
        Me.txtTotalSanction.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(283, 211)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(10, 13)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = ":"
        '
        'frmEnhancement
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(455, 346)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtTotalSanction)
        Me.Controls.Add(Me.lblTotalSanction)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.gpbNewEntry)
        Me.Controls.Add(Me.lblHistory)
        Me.Controls.Add(Me.dgvSanctionHistory)
        Me.Controls.Add(Me.lblClientName)
        Me.Controls.Add(Me.lblLoanNo)
        Me.Controls.Add(Me.txtLoanNo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.Name = "frmEnhancement"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Enhancement"
        CType(Me.dgvSanctionHistory, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gpbNewEntry.ResumeLayout(False)
        Me.gpbNewEntry.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtLoanNo As System.Windows.Forms.TextBox
    Friend WithEvents lblLoanNo As System.Windows.Forms.Label
    Friend WithEvents lblClientName As System.Windows.Forms.Label
    Friend WithEvents dgvSanctionHistory As System.Windows.Forms.DataGridView
    Friend WithEvents lblHistory As System.Windows.Forms.Label
    Friend WithEvents gpbNewEntry As System.Windows.Forms.GroupBox
    Friend WithEvents lblSanctionDate As System.Windows.Forms.Label
    Friend WithEvents dtpDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblSanctionAmount As System.Windows.Forms.Label
    Friend WithEvents txtSanctionAmount As System.Windows.Forms.TextBox
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents lblTotalSanction As System.Windows.Forms.Label
    Friend WithEvents txtTotalSanction As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
End Class
