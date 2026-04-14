<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmChequeDishonor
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
        Me.dgvBundleList = New System.Windows.Forms.DataGridView
        Me.dgvDetail = New System.Windows.Forms.DataGridView
        Me.lblBundleList = New System.Windows.Forms.Label
        Me.lblDetail = New System.Windows.Forms.Label
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnMarkDishonour = New System.Windows.Forms.Button
        Me.gpbSearchOption = New System.Windows.Forms.GroupBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.cmbProduct = New System.Windows.Forms.ComboBox
        Me.cmbBranch = New System.Windows.Forms.ComboBox
        Me.lblBranch = New System.Windows.Forms.Label
        Me.lblProduct = New System.Windows.Forms.Label
        Me.lblChequeDate = New System.Windows.Forms.Label
        Me.lblDepositBank = New System.Windows.Forms.Label
        Me.cmbDepositBank = New System.Windows.Forms.ComboBox
        Me.lblBundleId = New System.Windows.Forms.Label
        Me.lblTo = New System.Windows.Forms.Label
        Me.txtBundleId = New System.Windows.Forms.TextBox
        Me.dtpToDate = New System.Windows.Forms.DateTimePicker
        Me.dtpFromDate = New System.Windows.Forms.DateTimePicker
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.cntxMenuStrip = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.btnPrint = New System.Windows.Forms.Button
        CType(Me.dgvBundleList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gpbSearchOption.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgvBundleList
        '
        Me.dgvBundleList.AllowUserToAddRows = False
        Me.dgvBundleList.AllowUserToDeleteRows = False
        Me.dgvBundleList.AllowUserToResizeColumns = False
        Me.dgvBundleList.AllowUserToResizeRows = False
        Me.dgvBundleList.ColumnHeadersHeight = 20
        Me.dgvBundleList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvBundleList.Location = New System.Drawing.Point(10, 31)
        Me.dgvBundleList.MultiSelect = False
        Me.dgvBundleList.Name = "dgvBundleList"
        Me.dgvBundleList.RowHeadersWidth = 26
        Me.dgvBundleList.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.dgvBundleList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvBundleList.Size = New System.Drawing.Size(178, 254)
        Me.dgvBundleList.TabIndex = 14
        Me.dgvBundleList.TabStop = False
        '
        'dgvDetail
        '
        Me.dgvDetail.AllowUserToAddRows = False
        Me.dgvDetail.AllowUserToDeleteRows = False
        Me.dgvDetail.AllowUserToResizeColumns = False
        Me.dgvDetail.AllowUserToResizeRows = False
        Me.dgvDetail.ColumnHeadersHeight = 22
        Me.dgvDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvDetail.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvDetail.Location = New System.Drawing.Point(200, 31)
        Me.dgvDetail.MultiSelect = False
        Me.dgvDetail.Name = "dgvDetail"
        Me.dgvDetail.RowHeadersVisible = False
        Me.dgvDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvDetail.Size = New System.Drawing.Size(575, 254)
        Me.dgvDetail.TabIndex = 16
        Me.dgvDetail.TabStop = False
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
        'lblDetail
        '
        Me.lblDetail.AutoSize = True
        Me.lblDetail.Location = New System.Drawing.Point(196, 14)
        Me.lblDetail.Name = "lblDetail"
        Me.lblDetail.Size = New System.Drawing.Size(39, 13)
        Me.lblDetail.TabIndex = 15
        Me.lblDetail.Text = "Details"
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(706, 428)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(80, 26)
        Me.btnClose.TabIndex = 18
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'btnMarkDishonour
        '
        Me.btnMarkDishonour.Location = New System.Drawing.Point(593, 428)
        Me.btnMarkDishonour.Name = "btnMarkDishonour"
        Me.btnMarkDishonour.Size = New System.Drawing.Size(102, 26)
        Me.btnMarkDishonour.TabIndex = 17
        Me.btnMarkDishonour.Text = "Mark Dishonour"
        Me.btnMarkDishonour.UseVisualStyleBackColor = True
        '
        'gpbSearchOption
        '
        Me.gpbSearchOption.Controls.Add(Me.Label4)
        Me.gpbSearchOption.Controls.Add(Me.Label5)
        Me.gpbSearchOption.Controls.Add(Me.cmbProduct)
        Me.gpbSearchOption.Controls.Add(Me.cmbBranch)
        Me.gpbSearchOption.Controls.Add(Me.lblBranch)
        Me.gpbSearchOption.Controls.Add(Me.lblProduct)
        Me.gpbSearchOption.Location = New System.Drawing.Point(524, 12)
        Me.gpbSearchOption.Name = "gpbSearchOption"
        Me.gpbSearchOption.Size = New System.Drawing.Size(274, 100)
        Me.gpbSearchOption.TabIndex = 19
        Me.gpbSearchOption.TabStop = False
        Me.gpbSearchOption.Text = "Search Option"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(77, 66)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(10, 13)
        Me.Label4.TabIndex = 24
        Me.Label4.Text = ":"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(77, 37)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(10, 13)
        Me.Label5.TabIndex = 21
        Me.Label5.Text = ":"
        '
        'cmbProduct
        '
        Me.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbProduct.FormattingEnabled = True
        Me.cmbProduct.Location = New System.Drawing.Point(93, 62)
        Me.cmbProduct.Name = "cmbProduct"
        Me.cmbProduct.Size = New System.Drawing.Size(159, 21)
        Me.cmbProduct.TabIndex = 25
        '
        'cmbBranch
        '
        Me.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBranch.FormattingEnabled = True
        Me.cmbBranch.Location = New System.Drawing.Point(93, 34)
        Me.cmbBranch.Name = "cmbBranch"
        Me.cmbBranch.Size = New System.Drawing.Size(159, 21)
        Me.cmbBranch.TabIndex = 22
        '
        'lblBranch
        '
        Me.lblBranch.AutoSize = True
        Me.lblBranch.Location = New System.Drawing.Point(16, 37)
        Me.lblBranch.Name = "lblBranch"
        Me.lblBranch.Size = New System.Drawing.Size(41, 13)
        Me.lblBranch.TabIndex = 20
        Me.lblBranch.Text = "Branch"
        '
        'lblProduct
        '
        Me.lblProduct.AutoSize = True
        Me.lblProduct.Location = New System.Drawing.Point(16, 70)
        Me.lblProduct.Name = "lblProduct"
        Me.lblProduct.Size = New System.Drawing.Size(44, 13)
        Me.lblProduct.TabIndex = 23
        Me.lblProduct.Text = "Product"
        '
        'lblChequeDate
        '
        Me.lblChequeDate.AutoSize = True
        Me.lblChequeDate.Location = New System.Drawing.Point(19, 23)
        Me.lblChequeDate.Name = "lblChequeDate"
        Me.lblChequeDate.Size = New System.Drawing.Size(95, 13)
        Me.lblChequeDate.TabIndex = 1
        Me.lblChequeDate.Text = "Cheque Sent Date"
        '
        'lblDepositBank
        '
        Me.lblDepositBank.AutoSize = True
        Me.lblDepositBank.Location = New System.Drawing.Point(19, 50)
        Me.lblDepositBank.Name = "lblDepositBank"
        Me.lblDepositBank.Size = New System.Drawing.Size(63, 13)
        Me.lblDepositBank.TabIndex = 6
        Me.lblDepositBank.Text = "Bank Name"
        '
        'cmbDepositBank
        '
        Me.cmbDepositBank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDepositBank.FormattingEnabled = True
        Me.cmbDepositBank.Location = New System.Drawing.Point(133, 48)
        Me.cmbDepositBank.Name = "cmbDepositBank"
        Me.cmbDepositBank.Size = New System.Drawing.Size(200, 21)
        Me.cmbDepositBank.TabIndex = 8
        '
        'lblBundleId
        '
        Me.lblBundleId.AutoSize = True
        Me.lblBundleId.Location = New System.Drawing.Point(19, 78)
        Me.lblBundleId.Name = "lblBundleId"
        Me.lblBundleId.Size = New System.Drawing.Size(54, 13)
        Me.lblBundleId.TabIndex = 9
        Me.lblBundleId.Text = "Bundle ID"
        '
        'lblTo
        '
        Me.lblTo.AutoSize = True
        Me.lblTo.Location = New System.Drawing.Point(222, 24)
        Me.lblTo.Name = "lblTo"
        Me.lblTo.Size = New System.Drawing.Size(20, 13)
        Me.lblTo.TabIndex = 4
        Me.lblTo.Text = "To"
        '
        'txtBundleId
        '
        Me.txtBundleId.Location = New System.Drawing.Point(133, 75)
        Me.txtBundleId.Name = "txtBundleId"
        Me.txtBundleId.Size = New System.Drawing.Size(109, 20)
        Me.txtBundleId.TabIndex = 11
        '
        'dtpToDate
        '
        Me.dtpToDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpToDate.Location = New System.Drawing.Point(250, 20)
        Me.dtpToDate.Name = "dtpToDate"
        Me.dtpToDate.Size = New System.Drawing.Size(83, 20)
        Me.dtpToDate.TabIndex = 5
        '
        'dtpFromDate
        '
        Me.dtpFromDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFromDate.Location = New System.Drawing.Point(133, 20)
        Me.dtpFromDate.Name = "dtpFromDate"
        Me.dtpFromDate.Size = New System.Drawing.Size(83, 20)
        Me.dtpFromDate.TabIndex = 3
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblDetail)
        Me.GroupBox1.Controls.Add(Me.lblBundleList)
        Me.GroupBox1.Controls.Add(Me.dgvDetail)
        Me.GroupBox1.Controls.Add(Me.dgvBundleList)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 118)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(786, 299)
        Me.GroupBox1.TabIndex = 12
        Me.GroupBox1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(122, 77)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(10, 13)
        Me.Label1.TabIndex = 10
        Me.Label1.Text = ":"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(122, 49)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(10, 13)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = ":"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(122, 22)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(10, 13)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = ":"
        '
        'cntxMenuStrip
        '
        Me.cntxMenuStrip.Margin = New System.Windows.Forms.Padding(100)
        Me.cntxMenuStrip.Name = "cntxMenuStrip"
        Me.cntxMenuStrip.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.cntxMenuStrip.Size = New System.Drawing.Size(61, 4)
        '
        'btnPrint
        '
        Me.btnPrint.Location = New System.Drawing.Point(502, 428)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(80, 26)
        Me.btnPrint.TabIndex = 20
        Me.btnPrint.Text = "Print"
        Me.btnPrint.UseVisualStyleBackColor = True
        '
        'frmChequeDishonor
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(810, 466)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.txtBundleId)
        Me.Controls.Add(Me.lblBundleId)
        Me.Controls.Add(Me.cmbDepositBank)
        Me.Controls.Add(Me.lblDepositBank)
        Me.Controls.Add(Me.lblChequeDate)
        Me.Controls.Add(Me.lblTo)
        Me.Controls.Add(Me.dtpToDate)
        Me.Controls.Add(Me.dtpFromDate)
        Me.Controls.Add(Me.gpbSearchOption)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnMarkDishonour)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmChequeDishonor"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Cheque Return"
        CType(Me.dgvBundleList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvDetail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gpbSearchOption.ResumeLayout(False)
        Me.gpbSearchOption.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dgvBundleList As System.Windows.Forms.DataGridView
    Friend WithEvents dgvDetail As System.Windows.Forms.DataGridView
    Friend WithEvents lblBundleList As System.Windows.Forms.Label
    Friend WithEvents lblDetail As System.Windows.Forms.Label
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnMarkDishonour As System.Windows.Forms.Button
    Friend WithEvents gpbSearchOption As System.Windows.Forms.GroupBox
    Friend WithEvents lblChequeDate As System.Windows.Forms.Label
    Friend WithEvents lblDepositBank As System.Windows.Forms.Label
    Friend WithEvents cmbDepositBank As System.Windows.Forms.ComboBox
    Friend WithEvents lblBundleId As System.Windows.Forms.Label
    Friend WithEvents lblTo As System.Windows.Forms.Label
    Friend WithEvents txtBundleId As System.Windows.Forms.TextBox
    Friend WithEvents dtpToDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpFromDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents cmbProduct As System.Windows.Forms.ComboBox
    Friend WithEvents cmbBranch As System.Windows.Forms.ComboBox
    Friend WithEvents lblBranch As System.Windows.Forms.Label
    Friend WithEvents lblProduct As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents cntxMenuStrip As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents btnPrint As System.Windows.Forms.Button
End Class
