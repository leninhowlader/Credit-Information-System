<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmChequeCancel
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
        Me.dgvFreshChequeList = New System.Windows.Forms.DataGridView
        Me.btnReturn = New System.Windows.Forms.Button
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnAcknowledgement = New System.Windows.Forms.Button
        Me.txtLoanNo = New System.Windows.Forms.TextBox
        Me.dgvCanceledChqSummary = New System.Windows.Forms.DataGridView
        Me.lblName = New System.Windows.Forms.Label
        Me.gpbCheque = New System.Windows.Forms.GroupBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtRemarks = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        CType(Me.dgvFreshChequeList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvCanceledChqSummary, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gpbCheque.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgvFreshChequeList
        '
        Me.dgvFreshChequeList.AllowUserToAddRows = False
        Me.dgvFreshChequeList.AllowUserToDeleteRows = False
        Me.dgvFreshChequeList.AllowUserToResizeRows = False
        Me.dgvFreshChequeList.ColumnHeadersHeight = 20
        Me.dgvFreshChequeList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvFreshChequeList.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvFreshChequeList.Location = New System.Drawing.Point(16, 20)
        Me.dgvFreshChequeList.Name = "dgvFreshChequeList"
        Me.dgvFreshChequeList.RowHeadersVisible = False
        Me.dgvFreshChequeList.RowHeadersWidth = 27
        Me.dgvFreshChequeList.RowTemplate.Height = 20
        Me.dgvFreshChequeList.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgvFreshChequeList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvFreshChequeList.Size = New System.Drawing.Size(386, 240)
        Me.dgvFreshChequeList.TabIndex = 6
        Me.dgvFreshChequeList.TabStop = False
        '
        'btnReturn
        '
        Me.btnReturn.Location = New System.Drawing.Point(334, 378)
        Me.btnReturn.Name = "btnReturn"
        Me.btnReturn.Size = New System.Drawing.Size(80, 26)
        Me.btnReturn.TabIndex = 3
        Me.btnReturn.Text = "Return"
        Me.btnReturn.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(509, 378)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(80, 26)
        Me.btnClose.TabIndex = 5
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'btnAcknowledgement
        '
        Me.btnAcknowledgement.Location = New System.Drawing.Point(421, 378)
        Me.btnAcknowledgement.Name = "btnAcknowledgement"
        Me.btnAcknowledgement.Size = New System.Drawing.Size(80, 26)
        Me.btnAcknowledgement.TabIndex = 4
        Me.btnAcknowledgement.Text = "Print"
        Me.btnAcknowledgement.UseVisualStyleBackColor = True
        '
        'txtLoanNo
        '
        Me.txtLoanNo.Location = New System.Drawing.Point(91, 21)
        Me.txtLoanNo.Name = "txtLoanNo"
        Me.txtLoanNo.Size = New System.Drawing.Size(91, 20)
        Me.txtLoanNo.TabIndex = 0
        '
        'dgvCanceledChqSummary
        '
        Me.dgvCanceledChqSummary.AllowUserToAddRows = False
        Me.dgvCanceledChqSummary.AllowUserToDeleteRows = False
        Me.dgvCanceledChqSummary.AllowUserToResizeRows = False
        Me.dgvCanceledChqSummary.ColumnHeadersHeight = 20
        Me.dgvCanceledChqSummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvCanceledChqSummary.Location = New System.Drawing.Point(409, 20)
        Me.dgvCanceledChqSummary.Name = "dgvCanceledChqSummary"
        Me.dgvCanceledChqSummary.RowHeadersVisible = False
        Me.dgvCanceledChqSummary.RowHeadersWidth = 27
        Me.dgvCanceledChqSummary.RowTemplate.Height = 20
        Me.dgvCanceledChqSummary.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgvCanceledChqSummary.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvCanceledChqSummary.Size = New System.Drawing.Size(168, 240)
        Me.dgvCanceledChqSummary.TabIndex = 7
        Me.dgvCanceledChqSummary.TabStop = False
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.Location = New System.Drawing.Point(188, 24)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(0, 13)
        Me.lblName.TabIndex = 24
        '
        'gpbCheque
        '
        Me.gpbCheque.Controls.Add(Me.Label1)
        Me.gpbCheque.Controls.Add(Me.txtRemarks)
        Me.gpbCheque.Controls.Add(Me.dgvCanceledChqSummary)
        Me.gpbCheque.Controls.Add(Me.dgvFreshChequeList)
        Me.gpbCheque.Location = New System.Drawing.Point(12, 47)
        Me.gpbCheque.Name = "gpbCheque"
        Me.gpbCheque.Size = New System.Drawing.Size(593, 319)
        Me.gpbCheque.TabIndex = 1
        Me.gpbCheque.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(13, 276)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(52, 13)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "Remarks:"
        '
        'txtRemarks
        '
        Me.txtRemarks.Location = New System.Drawing.Point(93, 273)
        Me.txtRemarks.Multiline = True
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.Size = New System.Drawing.Size(484, 32)
        Me.txtRemarks.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(25, 24)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(60, 13)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "Loan No.  :"
        '
        'frmChequeCancel
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(619, 417)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.gpbCheque)
        Me.Controls.Add(Me.lblName)
        Me.Controls.Add(Me.txtLoanNo)
        Me.Controls.Add(Me.btnAcknowledgement)
        Me.Controls.Add(Me.btnReturn)
        Me.Controls.Add(Me.btnClose)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmChequeCancel"
        Me.Padding = New System.Windows.Forms.Padding(9)
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Cheque Calcelation"
        CType(Me.dgvFreshChequeList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvCanceledChqSummary, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gpbCheque.ResumeLayout(False)
        Me.gpbCheque.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dgvFreshChequeList As System.Windows.Forms.DataGridView
    Friend WithEvents btnReturn As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnAcknowledgement As System.Windows.Forms.Button
    Friend WithEvents txtLoanNo As System.Windows.Forms.TextBox
    Friend WithEvents dgvCanceledChqSummary As System.Windows.Forms.DataGridView
    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents gpbCheque As System.Windows.Forms.GroupBox
    Friend WithEvents txtRemarks As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label

End Class
