<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdditionalInterest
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
        Me.dgvSuspenseList = New System.Windows.Forms.DataGridView
        Me.cmbBranchName = New System.Windows.Forms.ComboBox
        Me.cmbLoanNo = New System.Windows.Forms.ComboBox
        Me.gpbSearch = New System.Windows.Forms.GroupBox
        Me.lblLabel4 = New System.Windows.Forms.Label
        Me.lblLabel3 = New System.Windows.Forms.Label
        Me.lblLoanNo = New System.Windows.Forms.Label
        Me.lblBranchName = New System.Windows.Forms.Label
        Me.lblSearchOption = New System.Windows.Forms.Label
        Me.cmbYear = New System.Windows.Forms.ComboBox
        Me.cmbMonth = New System.Windows.Forms.ComboBox
        Me.lblYear = New System.Windows.Forms.Label
        Me.lblMonth = New System.Windows.Forms.Label
        Me.lblLabel1 = New System.Windows.Forms.Label
        Me.lblLabel2 = New System.Windows.Forms.Label
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnPost = New System.Windows.Forms.Button
        Me.txtTotalAmount = New System.Windows.Forms.TextBox
        Me.lblNoOfRecords = New System.Windows.Forms.Label
        Me.lblTotalAmount = New System.Windows.Forms.Label
        Me.lblRecordNo = New System.Windows.Forms.Label
        Me.ckbAllSelect = New System.Windows.Forms.CheckBox
        Me.txtRate = New System.Windows.Forms.TextBox
        Me.lblRate = New System.Windows.Forms.Label
        Me.lblLabel5 = New System.Windows.Forms.Label
        Me.lblPercent = New System.Windows.Forms.Label
        CType(Me.dgvSuspenseList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gpbSearch.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgvSuspenseList
        '
        Me.dgvSuspenseList.AllowUserToAddRows = False
        Me.dgvSuspenseList.AllowUserToDeleteRows = False
        Me.dgvSuspenseList.AllowUserToResizeColumns = False
        Me.dgvSuspenseList.AllowUserToResizeRows = False
        Me.dgvSuspenseList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvSuspenseList.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvSuspenseList.Location = New System.Drawing.Point(12, 103)
        Me.dgvSuspenseList.MultiSelect = False
        Me.dgvSuspenseList.Name = "dgvSuspenseList"
        Me.dgvSuspenseList.RowHeadersWidth = 28
        Me.dgvSuspenseList.RowTemplate.Height = 20
        Me.dgvSuspenseList.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgvSuspenseList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvSuspenseList.Size = New System.Drawing.Size(633, 189)
        Me.dgvSuspenseList.TabIndex = 0
        '
        'cmbBranchName
        '
        Me.cmbBranchName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBranchName.FormattingEnabled = True
        Me.cmbBranchName.Location = New System.Drawing.Point(113, 19)
        Me.cmbBranchName.Name = "cmbBranchName"
        Me.cmbBranchName.Size = New System.Drawing.Size(135, 21)
        Me.cmbBranchName.TabIndex = 1
        '
        'cmbLoanNo
        '
        Me.cmbLoanNo.FormattingEnabled = True
        Me.cmbLoanNo.Location = New System.Drawing.Point(113, 46)
        Me.cmbLoanNo.Name = "cmbLoanNo"
        Me.cmbLoanNo.Size = New System.Drawing.Size(135, 21)
        Me.cmbLoanNo.TabIndex = 2
        '
        'gpbSearch
        '
        Me.gpbSearch.Controls.Add(Me.lblLabel4)
        Me.gpbSearch.Controls.Add(Me.lblLabel3)
        Me.gpbSearch.Controls.Add(Me.lblLoanNo)
        Me.gpbSearch.Controls.Add(Me.lblBranchName)
        Me.gpbSearch.Controls.Add(Me.lblSearchOption)
        Me.gpbSearch.Controls.Add(Me.cmbLoanNo)
        Me.gpbSearch.Controls.Add(Me.cmbBranchName)
        Me.gpbSearch.Location = New System.Drawing.Point(382, 9)
        Me.gpbSearch.Name = "gpbSearch"
        Me.gpbSearch.Size = New System.Drawing.Size(263, 80)
        Me.gpbSearch.TabIndex = 3
        Me.gpbSearch.TabStop = False
        '
        'lblLabel4
        '
        Me.lblLabel4.AutoSize = True
        Me.lblLabel4.Location = New System.Drawing.Point(98, 49)
        Me.lblLabel4.Name = "lblLabel4"
        Me.lblLabel4.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel4.TabIndex = 5
        Me.lblLabel4.Text = ":"
        '
        'lblLabel3
        '
        Me.lblLabel3.AutoSize = True
        Me.lblLabel3.Location = New System.Drawing.Point(97, 22)
        Me.lblLabel3.Name = "lblLabel3"
        Me.lblLabel3.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel3.TabIndex = 5
        Me.lblLabel3.Text = ":"
        '
        'lblLoanNo
        '
        Me.lblLoanNo.AutoSize = True
        Me.lblLoanNo.Location = New System.Drawing.Point(12, 49)
        Me.lblLoanNo.Name = "lblLoanNo"
        Me.lblLoanNo.Size = New System.Drawing.Size(51, 13)
        Me.lblLoanNo.TabIndex = 4
        Me.lblLoanNo.Text = "Loan No."
        '
        'lblBranchName
        '
        Me.lblBranchName.AutoSize = True
        Me.lblBranchName.Location = New System.Drawing.Point(11, 22)
        Me.lblBranchName.Name = "lblBranchName"
        Me.lblBranchName.Size = New System.Drawing.Size(72, 13)
        Me.lblBranchName.TabIndex = 4
        Me.lblBranchName.Text = "Branch Name"
        '
        'lblSearchOption
        '
        Me.lblSearchOption.AutoSize = True
        Me.lblSearchOption.Location = New System.Drawing.Point(12, 0)
        Me.lblSearchOption.Name = "lblSearchOption"
        Me.lblSearchOption.Size = New System.Drawing.Size(75, 13)
        Me.lblSearchOption.TabIndex = 3
        Me.lblSearchOption.Text = "Search Option"
        '
        'cmbYear
        '
        Me.cmbYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbYear.FormattingEnabled = True
        Me.cmbYear.Location = New System.Drawing.Point(56, 27)
        Me.cmbYear.Name = "cmbYear"
        Me.cmbYear.Size = New System.Drawing.Size(76, 21)
        Me.cmbYear.TabIndex = 4
        '
        'cmbMonth
        '
        Me.cmbMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbMonth.FormattingEnabled = True
        Me.cmbMonth.Items.AddRange(New Object() {"January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"})
        Me.cmbMonth.Location = New System.Drawing.Point(202, 28)
        Me.cmbMonth.Name = "cmbMonth"
        Me.cmbMonth.Size = New System.Drawing.Size(118, 21)
        Me.cmbMonth.TabIndex = 5
        '
        'lblYear
        '
        Me.lblYear.AutoSize = True
        Me.lblYear.Location = New System.Drawing.Point(12, 31)
        Me.lblYear.Name = "lblYear"
        Me.lblYear.Size = New System.Drawing.Size(29, 13)
        Me.lblYear.TabIndex = 4
        Me.lblYear.Text = "Year"
        '
        'lblMonth
        '
        Me.lblMonth.AutoSize = True
        Me.lblMonth.Location = New System.Drawing.Point(149, 31)
        Me.lblMonth.Name = "lblMonth"
        Me.lblMonth.Size = New System.Drawing.Size(37, 13)
        Me.lblMonth.TabIndex = 4
        Me.lblMonth.Text = "Month"
        '
        'lblLabel1
        '
        Me.lblLabel1.AutoSize = True
        Me.lblLabel1.Location = New System.Drawing.Point(43, 31)
        Me.lblLabel1.Name = "lblLabel1"
        Me.lblLabel1.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel1.TabIndex = 5
        Me.lblLabel1.Text = ":"
        '
        'lblLabel2
        '
        Me.lblLabel2.AutoSize = True
        Me.lblLabel2.Location = New System.Drawing.Point(187, 31)
        Me.lblLabel2.Name = "lblLabel2"
        Me.lblLabel2.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel2.TabIndex = 5
        Me.lblLabel2.Text = ":"
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(554, 332)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(76, 26)
        Me.btnClose.TabIndex = 7
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'btnPost
        '
        Me.btnPost.Location = New System.Drawing.Point(468, 332)
        Me.btnPost.Name = "btnPost"
        Me.btnPost.Size = New System.Drawing.Size(76, 26)
        Me.btnPost.TabIndex = 8
        Me.btnPost.Text = "Post"
        Me.btnPost.UseVisualStyleBackColor = True
        '
        'txtTotalAmount
        '
        Me.txtTotalAmount.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.txtTotalAmount.Location = New System.Drawing.Point(514, 299)
        Me.txtTotalAmount.Name = "txtTotalAmount"
        Me.txtTotalAmount.ReadOnly = True
        Me.txtTotalAmount.Size = New System.Drawing.Size(116, 20)
        Me.txtTotalAmount.TabIndex = 10
        Me.txtTotalAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblNoOfRecords
        '
        Me.lblNoOfRecords.AutoSize = True
        Me.lblNoOfRecords.Location = New System.Drawing.Point(12, 301)
        Me.lblNoOfRecords.Name = "lblNoOfRecords"
        Me.lblNoOfRecords.Size = New System.Drawing.Size(88, 13)
        Me.lblNoOfRecords.TabIndex = 11
        Me.lblNoOfRecords.Text = "No. of Records  :"
        '
        'lblTotalAmount
        '
        Me.lblTotalAmount.AutoSize = True
        Me.lblTotalAmount.Location = New System.Drawing.Point(429, 302)
        Me.lblTotalAmount.Name = "lblTotalAmount"
        Me.lblTotalAmount.Size = New System.Drawing.Size(79, 13)
        Me.lblTotalAmount.TabIndex = 12
        Me.lblTotalAmount.Text = "Total Amount  :"
        '
        'lblRecordNo
        '
        Me.lblRecordNo.AutoSize = True
        Me.lblRecordNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRecordNo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.lblRecordNo.Location = New System.Drawing.Point(100, 302)
        Me.lblRecordNo.Name = "lblRecordNo"
        Me.lblRecordNo.Size = New System.Drawing.Size(14, 13)
        Me.lblRecordNo.TabIndex = 13
        Me.lblRecordNo.Text = "0"
        '
        'ckbAllSelect
        '
        Me.ckbAllSelect.AutoSize = True
        Me.ckbAllSelect.Location = New System.Drawing.Point(47, 108)
        Me.ckbAllSelect.Name = "ckbAllSelect"
        Me.ckbAllSelect.Size = New System.Drawing.Size(15, 14)
        Me.ckbAllSelect.TabIndex = 14
        Me.ckbAllSelect.UseVisualStyleBackColor = True
        '
        'txtRate
        '
        Me.txtRate.Location = New System.Drawing.Point(56, 58)
        Me.txtRate.Name = "txtRate"
        Me.txtRate.Size = New System.Drawing.Size(44, 20)
        Me.txtRate.TabIndex = 15
        Me.txtRate.Text = "2"
        '
        'lblRate
        '
        Me.lblRate.AutoSize = True
        Me.lblRate.Location = New System.Drawing.Point(12, 61)
        Me.lblRate.Name = "lblRate"
        Me.lblRate.Size = New System.Drawing.Size(30, 13)
        Me.lblRate.TabIndex = 16
        Me.lblRate.Text = "Rate"
        '
        'lblLabel5
        '
        Me.lblLabel5.AutoSize = True
        Me.lblLabel5.Location = New System.Drawing.Point(44, 61)
        Me.lblLabel5.Name = "lblLabel5"
        Me.lblLabel5.Size = New System.Drawing.Size(10, 13)
        Me.lblLabel5.TabIndex = 5
        Me.lblLabel5.Text = ":"
        '
        'lblPercent
        '
        Me.lblPercent.AutoSize = True
        Me.lblPercent.Location = New System.Drawing.Point(104, 61)
        Me.lblPercent.Name = "lblPercent"
        Me.lblPercent.Size = New System.Drawing.Size(21, 13)
        Me.lblPercent.TabIndex = 5
        Me.lblPercent.Text = "(%)"
        '
        'frmAdditionalInterest
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(660, 373)
        Me.Controls.Add(Me.lblRate)
        Me.Controls.Add(Me.txtRate)
        Me.Controls.Add(Me.ckbAllSelect)
        Me.Controls.Add(Me.lblMonth)
        Me.Controls.Add(Me.lblRecordNo)
        Me.Controls.Add(Me.lblLabel2)
        Me.Controls.Add(Me.lblTotalAmount)
        Me.Controls.Add(Me.lblPercent)
        Me.Controls.Add(Me.lblLabel5)
        Me.Controls.Add(Me.lblLabel1)
        Me.Controls.Add(Me.lblNoOfRecords)
        Me.Controls.Add(Me.lblYear)
        Me.Controls.Add(Me.cmbMonth)
        Me.Controls.Add(Me.txtTotalAmount)
        Me.Controls.Add(Me.cmbYear)
        Me.Controls.Add(Me.btnPost)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.gpbSearch)
        Me.Controls.Add(Me.dgvSuspenseList)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmAdditionalInterest"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Additional Interest"
        CType(Me.dgvSuspenseList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gpbSearch.ResumeLayout(False)
        Me.gpbSearch.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dgvSuspenseList As System.Windows.Forms.DataGridView
    Friend WithEvents cmbBranchName As System.Windows.Forms.ComboBox
    Friend WithEvents cmbLoanNo As System.Windows.Forms.ComboBox
    Friend WithEvents gpbSearch As System.Windows.Forms.GroupBox
    Friend WithEvents lblSearchOption As System.Windows.Forms.Label
    Friend WithEvents cmbYear As System.Windows.Forms.ComboBox
    Friend WithEvents cmbMonth As System.Windows.Forms.ComboBox
    Friend WithEvents lblLabel4 As System.Windows.Forms.Label
    Friend WithEvents lblLabel3 As System.Windows.Forms.Label
    Friend WithEvents lblLoanNo As System.Windows.Forms.Label
    Friend WithEvents lblBranchName As System.Windows.Forms.Label
    Friend WithEvents lblYear As System.Windows.Forms.Label
    Friend WithEvents lblMonth As System.Windows.Forms.Label
    Friend WithEvents lblLabel1 As System.Windows.Forms.Label
    Friend WithEvents lblLabel2 As System.Windows.Forms.Label
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnPost As System.Windows.Forms.Button
    Friend WithEvents txtTotalAmount As System.Windows.Forms.TextBox
    Friend WithEvents lblNoOfRecords As System.Windows.Forms.Label
    Friend WithEvents lblTotalAmount As System.Windows.Forms.Label
    Friend WithEvents lblRecordNo As System.Windows.Forms.Label
    Friend WithEvents ckbAllSelect As System.Windows.Forms.CheckBox
    Friend WithEvents txtRate As System.Windows.Forms.TextBox
    Friend WithEvents lblRate As System.Windows.Forms.Label
    Friend WithEvents lblLabel5 As System.Windows.Forms.Label
    Friend WithEvents lblPercent As System.Windows.Forms.Label
End Class
