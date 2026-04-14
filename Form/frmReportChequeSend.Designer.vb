<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmReportChequeSend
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
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.lblDetail = New System.Windows.Forms.Label
        Me.lblBundleList = New System.Windows.Forms.Label
        Me.dgvDetail = New System.Windows.Forms.DataGridView
        Me.dgvBundleList = New System.Windows.Forms.DataGridView
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.cmbDepositBank = New System.Windows.Forms.ComboBox
        Me.lblDepositBank = New System.Windows.Forms.Label
        Me.lblChequeDate = New System.Windows.Forms.Label
        Me.lblTo = New System.Windows.Forms.Label
        Me.dtpToDate = New System.Windows.Forms.DateTimePicker
        Me.dtpFromDate = New System.Windows.Forms.DateTimePicker
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnPrint = New System.Windows.Forms.Button
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvBundleList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblDetail)
        Me.GroupBox1.Controls.Add(Me.lblBundleList)
        Me.GroupBox1.Controls.Add(Me.dgvDetail)
        Me.GroupBox1.Controls.Add(Me.dgvBundleList)
        Me.GroupBox1.Location = New System.Drawing.Point(24, 67)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(639, 299)
        Me.GroupBox1.TabIndex = 13
        Me.GroupBox1.TabStop = False
        '
        'lblDetail
        '
        Me.lblDetail.AutoSize = True
        Me.lblDetail.Location = New System.Drawing.Point(196, 14)
        Me.lblDetail.Name = "lblDetail"
        Me.lblDetail.Size = New System.Drawing.Size(39, 13)
        Me.lblDetail.TabIndex = 15
        Me.lblDetail.Text = "Details"
        '
        'lblBundleList
        '
        Me.lblBundleList.AutoSize = True
        Me.lblBundleList.Location = New System.Drawing.Point(7, 13)
        Me.lblBundleList.Name = "lblBundleList"
        Me.lblBundleList.Size = New System.Drawing.Size(59, 13)
        Me.lblBundleList.TabIndex = 13
        Me.lblBundleList.Text = "Bundle List"
        '
        'dgvDetail
        '
        Me.dgvDetail.AllowUserToAddRows = False
        Me.dgvDetail.AllowUserToDeleteRows = False
        Me.dgvDetail.AllowUserToResizeColumns = False
        Me.dgvDetail.AllowUserToResizeRows = False
        Me.dgvDetail.ColumnHeadersHeight = 22
        Me.dgvDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvDetail.Location = New System.Drawing.Point(200, 31)
        Me.dgvDetail.Name = "dgvDetail"
        Me.dgvDetail.RowHeadersVisible = False
        Me.dgvDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvDetail.Size = New System.Drawing.Size(424, 254)
        Me.dgvDetail.TabIndex = 16
        Me.dgvDetail.TabStop = False
        '
        'dgvBundleList
        '
        Me.dgvBundleList.AllowUserToAddRows = False
        Me.dgvBundleList.AllowUserToDeleteRows = False
        Me.dgvBundleList.AllowUserToResizeColumns = False
        Me.dgvBundleList.AllowUserToResizeRows = False
        Me.dgvBundleList.ColumnHeadersHeight = 20
        Me.dgvBundleList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvBundleList.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvBundleList.EnableHeadersVisualStyles = False
        Me.dgvBundleList.Location = New System.Drawing.Point(10, 31)
        Me.dgvBundleList.MultiSelect = False
        Me.dgvBundleList.Name = "dgvBundleList"
        Me.dgvBundleList.ReadOnly = True
        Me.dgvBundleList.RowHeadersWidth = 26
        Me.dgvBundleList.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.dgvBundleList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvBundleList.Size = New System.Drawing.Size(178, 254)
        Me.dgvBundleList.TabIndex = 14
        Me.dgvBundleList.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(124, 14)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(10, 13)
        Me.Label3.TabIndex = 15
        Me.Label3.Text = ":"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(124, 41)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(10, 13)
        Me.Label2.TabIndex = 20
        Me.Label2.Text = ":"
        '
        'cmbDepositBank
        '
        Me.cmbDepositBank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDepositBank.FormattingEnabled = True
        Me.cmbDepositBank.Location = New System.Drawing.Point(135, 40)
        Me.cmbDepositBank.Name = "cmbDepositBank"
        Me.cmbDepositBank.Size = New System.Drawing.Size(207, 21)
        Me.cmbDepositBank.TabIndex = 21
        '
        'lblDepositBank
        '
        Me.lblDepositBank.AutoSize = True
        Me.lblDepositBank.Location = New System.Drawing.Point(21, 42)
        Me.lblDepositBank.Name = "lblDepositBank"
        Me.lblDepositBank.Size = New System.Drawing.Size(63, 13)
        Me.lblDepositBank.TabIndex = 19
        Me.lblDepositBank.Text = "Bank Name"
        '
        'lblChequeDate
        '
        Me.lblChequeDate.AutoSize = True
        Me.lblChequeDate.Location = New System.Drawing.Point(21, 15)
        Me.lblChequeDate.Name = "lblChequeDate"
        Me.lblChequeDate.Size = New System.Drawing.Size(95, 13)
        Me.lblChequeDate.TabIndex = 14
        Me.lblChequeDate.Text = "Cheque Sent Date"
        '
        'lblTo
        '
        Me.lblTo.AutoSize = True
        Me.lblTo.Location = New System.Drawing.Point(227, 16)
        Me.lblTo.Name = "lblTo"
        Me.lblTo.Size = New System.Drawing.Size(20, 13)
        Me.lblTo.TabIndex = 17
        Me.lblTo.Text = "To"
        '
        'dtpToDate
        '
        Me.dtpToDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpToDate.Location = New System.Drawing.Point(252, 12)
        Me.dtpToDate.Name = "dtpToDate"
        Me.dtpToDate.Size = New System.Drawing.Size(90, 20)
        Me.dtpToDate.TabIndex = 18
        '
        'dtpFromDate
        '
        Me.dtpFromDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFromDate.Location = New System.Drawing.Point(135, 12)
        Me.dtpFromDate.Name = "dtpFromDate"
        Me.dtpFromDate.Size = New System.Drawing.Size(90, 20)
        Me.dtpFromDate.TabIndex = 16
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(562, 383)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(80, 26)
        Me.btnClose.TabIndex = 22
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'btnPrint
        '
        Me.btnPrint.Location = New System.Drawing.Point(464, 383)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(80, 26)
        Me.btnPrint.TabIndex = 23
        Me.btnPrint.Text = "Print"
        Me.btnPrint.UseVisualStyleBackColor = True
        '
        'frmReportChequeSend
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(682, 423)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.cmbDepositBank)
        Me.Controls.Add(Me.lblDepositBank)
        Me.Controls.Add(Me.lblChequeDate)
        Me.Controls.Add(Me.lblTo)
        Me.Controls.Add(Me.dtpToDate)
        Me.Controls.Add(Me.dtpFromDate)
        Me.Controls.Add(Me.GroupBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmReportChequeSend"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Cheque Send Statement"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dgvDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvBundleList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents lblDetail As System.Windows.Forms.Label
    Friend WithEvents lblBundleList As System.Windows.Forms.Label
    Friend WithEvents dgvDetail As System.Windows.Forms.DataGridView
    Friend WithEvents dgvBundleList As System.Windows.Forms.DataGridView
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cmbDepositBank As System.Windows.Forms.ComboBox
    Friend WithEvents lblDepositBank As System.Windows.Forms.Label
    Friend WithEvents lblChequeDate As System.Windows.Forms.Label
    Friend WithEvents lblTo As System.Windows.Forms.Label
    Friend WithEvents dtpToDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpFromDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnPrint As System.Windows.Forms.Button
End Class
