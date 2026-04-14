<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAutoVoucher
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
        Me.components = New System.ComponentModel.Container
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.dgvVoucherList = New System.Windows.Forms.DataGridView
        Me.Label17 = New System.Windows.Forms.Label
        Me.Label16 = New System.Windows.Forms.Label
        Me.txtDrSum = New System.Windows.Forms.TextBox
        Me.txtCrSum = New System.Windows.Forms.TextBox
        Me.Label15 = New System.Windows.Forms.Label
        Me.txtNarr = New System.Windows.Forms.TextBox
        Me.Label10 = New System.Windows.Forms.Label
        Me.dgvVoucherDetails = New System.Windows.Forms.DataGridView
        Me.Label13 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.txtBranchName = New System.Windows.Forms.TextBox
        Me.txtVchrType = New System.Windows.Forms.TextBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.cmdDelete = New System.Windows.Forms.Button
        Me.cmdPost = New System.Windows.Forms.Button
        Me.cmdClose = New System.Windows.Forms.Button
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.dtpVoucherPostDate = New System.Windows.Forms.DateTimePicker
        Me.lblVoucherPostDate = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        CType(Me.dgvVoucherList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvVoucherDetails, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvVoucherList
        '
        Me.dgvVoucherList.AllowUserToAddRows = False
        Me.dgvVoucherList.AllowUserToDeleteRows = False
        Me.dgvVoucherList.AllowUserToResizeRows = False
        Me.dgvVoucherList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvVoucherList.Location = New System.Drawing.Point(15, 36)
        Me.dgvVoucherList.Name = "dgvVoucherList"
        Me.dgvVoucherList.RowHeadersWidth = 20
        Me.dgvVoucherList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvVoucherList.Size = New System.Drawing.Size(282, 320)
        Me.dgvVoucherList.TabIndex = 0
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.Label17.Location = New System.Drawing.Point(12, 20)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(91, 13)
        Me.Label17.TabIndex = 92
        Me.Label17.Text = "Auto Voucher List"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(446, 317)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(43, 13)
        Me.Label16.TabIndex = 104
        Me.Label16.Text = "Total   :"
        '
        'txtDrSum
        '
        Me.txtDrSum.BackColor = System.Drawing.SystemColors.Window
        Me.txtDrSum.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDrSum.ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtDrSum.Location = New System.Drawing.Point(495, 314)
        Me.txtDrSum.Name = "txtDrSum"
        Me.txtDrSum.ReadOnly = True
        Me.txtDrSum.Size = New System.Drawing.Size(100, 20)
        Me.txtDrSum.TabIndex = 103
        Me.txtDrSum.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtCrSum
        '
        Me.txtCrSum.BackColor = System.Drawing.SystemColors.Window
        Me.txtCrSum.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCrSum.ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtCrSum.Location = New System.Drawing.Point(595, 314)
        Me.txtCrSum.Name = "txtCrSum"
        Me.txtCrSum.ReadOnly = True
        Me.txtCrSum.Size = New System.Drawing.Size(100, 20)
        Me.txtCrSum.TabIndex = 102
        Me.txtCrSum.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(592, 33)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(10, 13)
        Me.Label15.TabIndex = 101
        Me.Label15.Text = ":"
        '
        'txtNarr
        '
        Me.txtNarr.BackColor = System.Drawing.SystemColors.Window
        Me.txtNarr.Location = New System.Drawing.Point(405, 341)
        Me.txtNarr.Name = "txtNarr"
        Me.txtNarr.ReadOnly = True
        Me.txtNarr.Size = New System.Drawing.Size(290, 20)
        Me.txtNarr.TabIndex = 100
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(314, 348)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(50, 13)
        Me.Label10.TabIndex = 99
        Me.Label10.Text = "Narration"
        '
        'dgvVoucherDetails
        '
        Me.dgvVoucherDetails.AllowUserToAddRows = False
        Me.dgvVoucherDetails.AllowUserToDeleteRows = False
        Me.dgvVoucherDetails.AllowUserToResizeColumns = False
        Me.dgvVoucherDetails.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.Moccasin
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        Me.dgvVoucherDetails.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvVoucherDetails.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgvVoucherDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvVoucherDetails.Location = New System.Drawing.Point(303, 60)
        Me.dgvVoucherDetails.MultiSelect = False
        Me.dgvVoucherDetails.Name = "dgvVoucherDetails"
        Me.dgvVoucherDetails.ReadOnly = True
        Me.dgvVoucherDetails.RowHeadersWidth = 25
        Me.dgvVoucherDetails.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.dgvVoucherDetails.RowTemplate.Height = 18
        Me.dgvVoucherDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvVoucherDetails.Size = New System.Drawing.Size(410, 245)
        Me.dgvVoucherDetails.TabIndex = 98
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(354, 33)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(10, 13)
        Me.Label13.TabIndex = 97
        Me.Label13.Text = ":"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(300, 9)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(71, 13)
        Me.Label9.TabIndex = 96
        Me.Label9.Text = "Project Name"
        '
        'txtBranchName
        '
        Me.txtBranchName.BackColor = System.Drawing.SystemColors.Window
        Me.txtBranchName.Location = New System.Drawing.Point(370, 34)
        Me.txtBranchName.Name = "txtBranchName"
        Me.txtBranchName.ReadOnly = True
        Me.txtBranchName.Size = New System.Drawing.Size(123, 20)
        Me.txtBranchName.TabIndex = 95
        '
        'txtVchrType
        '
        Me.txtVchrType.BackColor = System.Drawing.SystemColors.Window
        Me.txtVchrType.Location = New System.Drawing.Point(608, 30)
        Me.txtVchrType.Name = "txtVchrType"
        Me.txtVchrType.ReadOnly = True
        Me.txtVchrType.Size = New System.Drawing.Size(105, 20)
        Me.txtVchrType.TabIndex = 94
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(499, 34)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(77, 13)
        Me.Label8.TabIndex = 93
        Me.Label8.Text = "Voucher Type "
        '
        'cmdDelete
        '
        Me.cmdDelete.Location = New System.Drawing.Point(532, 386)
        Me.cmdDelete.Name = "cmdDelete"
        Me.cmdDelete.Size = New System.Drawing.Size(80, 26)
        Me.cmdDelete.TabIndex = 107
        Me.cmdDelete.Text = "Delete"
        Me.cmdDelete.UseVisualStyleBackColor = True
        '
        'cmdPost
        '
        Me.cmdPost.Location = New System.Drawing.Point(431, 386)
        Me.cmdPost.Name = "cmdPost"
        Me.cmdPost.Size = New System.Drawing.Size(80, 26)
        Me.cmdPost.TabIndex = 106
        Me.cmdPost.Text = "Post"
        Me.cmdPost.UseVisualStyleBackColor = True
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(633, 386)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(80, 26)
        Me.cmdClose.TabIndex = 105
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.ShowImageMargin = False
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(36, 4)
        '
        'dtpVoucherPostDate
        '
        Me.dtpVoucherPostDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpVoucherPostDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpVoucherPostDate.Location = New System.Drawing.Point(280, 386)
        Me.dtpVoucherPostDate.Name = "dtpVoucherPostDate"
        Me.dtpVoucherPostDate.Size = New System.Drawing.Size(114, 20)
        Me.dtpVoucherPostDate.TabIndex = 108
        '
        'lblVoucherPostDate
        '
        Me.lblVoucherPostDate.AutoSize = True
        Me.lblVoucherPostDate.Location = New System.Drawing.Point(184, 392)
        Me.lblVoucherPostDate.Name = "lblVoucherPostDate"
        Me.lblVoucherPostDate.Size = New System.Drawing.Size(68, 13)
        Me.lblVoucherPostDate.TabIndex = 109
        Me.lblVoucherPostDate.Text = "Posting Date"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(259, 392)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(10, 13)
        Me.Label1.TabIndex = 110
        Me.Label1.Text = ":"
        '
        'frmAutoVoucher
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(736, 435)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.cmdDelete)
        Me.Controls.Add(Me.lblVoucherPostDate)
        Me.Controls.Add(Me.cmdPost)
        Me.Controls.Add(Me.dtpVoucherPostDate)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.Label16)
        Me.Controls.Add(Me.txtDrSum)
        Me.Controls.Add(Me.txtCrSum)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.txtNarr)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.dgvVoucherDetails)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.txtBranchName)
        Me.Controls.Add(Me.txtVchrType)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.dgvVoucherList)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmAutoVoucher"
        Me.Text = "Auto Voucher"
        CType(Me.dgvVoucherList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvVoucherDetails, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dgvVoucherList As System.Windows.Forms.DataGridView
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents txtDrSum As System.Windows.Forms.TextBox
    Friend WithEvents txtCrSum As System.Windows.Forms.TextBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents txtNarr As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents dgvVoucherDetails As System.Windows.Forms.DataGridView
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtBranchName As System.Windows.Forms.TextBox
    Friend WithEvents txtVchrType As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents cmdDelete As System.Windows.Forms.Button
    Friend WithEvents cmdPost As System.Windows.Forms.Button
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents dtpVoucherPostDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblVoucherPostDate As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
End Class
