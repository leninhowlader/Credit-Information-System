<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmReport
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
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.comProduct = New System.Windows.Forms.ComboBox
        Me.gpbDate = New System.Windows.Forms.GroupBox
        Me.cmbMonth = New System.Windows.Forms.ComboBox
        Me.dpFDate = New System.Windows.Forms.DateTimePicker
        Me.cmbYear = New System.Windows.Forms.ComboBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.dpTDate = New System.Windows.Forms.DateTimePicker
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.comProject = New System.Windows.Forms.ComboBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.cmdClose = New System.Windows.Forms.Button
        Me.cmdOK = New System.Windows.Forms.Button
        Me.gpbDate.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(110, 46)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(10, 13)
        Me.Label6.TabIndex = 44
        Me.Label6.Text = ":"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(18, 46)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(77, 13)
        Me.Label4.TabIndex = 43
        Me.Label4.Text = "Select Product"
        '
        'comProduct
        '
        Me.comProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comProduct.FormattingEnabled = True
        Me.comProduct.Location = New System.Drawing.Point(152, 43)
        Me.comProduct.Name = "comProduct"
        Me.comProduct.Size = New System.Drawing.Size(166, 21)
        Me.comProduct.TabIndex = 42
        '
        'gpbDate
        '
        Me.gpbDate.Controls.Add(Me.cmbMonth)
        Me.gpbDate.Controls.Add(Me.dpFDate)
        Me.gpbDate.Controls.Add(Me.cmbYear)
        Me.gpbDate.Controls.Add(Me.Label3)
        Me.gpbDate.Controls.Add(Me.dpTDate)
        Me.gpbDate.Controls.Add(Me.Label1)
        Me.gpbDate.Location = New System.Drawing.Point(12, 72)
        Me.gpbDate.Name = "gpbDate"
        Me.gpbDate.Size = New System.Drawing.Size(318, 47)
        Me.gpbDate.TabIndex = 41
        Me.gpbDate.TabStop = False
        '
        'cmbMonth
        '
        Me.cmbMonth.FormattingEnabled = True
        Me.cmbMonth.Items.AddRange(New Object() {"January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"})
        Me.cmbMonth.Location = New System.Drawing.Point(216, 19)
        Me.cmbMonth.Name = "cmbMonth"
        Me.cmbMonth.Size = New System.Drawing.Size(90, 21)
        Me.cmbMonth.TabIndex = 47
        '
        'dpFDate
        '
        Me.dpFDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dpFDate.Location = New System.Drawing.Point(61, 19)
        Me.dpFDate.Name = "dpFDate"
        Me.dpFDate.Size = New System.Drawing.Size(90, 20)
        Me.dpFDate.TabIndex = 16
        '
        'cmbYear
        '
        Me.cmbYear.FormattingEnabled = True
        Me.cmbYear.Location = New System.Drawing.Point(61, 18)
        Me.cmbYear.Name = "cmbYear"
        Me.cmbYear.Size = New System.Drawing.Size(90, 21)
        Me.cmbYear.TabIndex = 47
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(157, 22)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(32, 13)
        Me.Label3.TabIndex = 19
        Me.Label3.Text = "To  : "
        '
        'dpTDate
        '
        Me.dpTDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dpTDate.Location = New System.Drawing.Point(216, 18)
        Me.dpTDate.Name = "dpTDate"
        Me.dpTDate.Size = New System.Drawing.Size(90, 20)
        Me.dpTDate.TabIndex = 17
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 21)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(42, 13)
        Me.Label1.TabIndex = 18
        Me.Label1.Text = "From  : "
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(110, 19)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(10, 13)
        Me.Label5.TabIndex = 40
        Me.Label5.Text = ":"
        '
        'comProject
        '
        Me.comProject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comProject.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.comProject.FormattingEnabled = True
        Me.comProject.Location = New System.Drawing.Point(152, 16)
        Me.comProject.Name = "comProject"
        Me.comProject.Size = New System.Drawing.Size(166, 21)
        Me.comProject.TabIndex = 39
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(18, 19)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(72, 13)
        Me.Label2.TabIndex = 38
        Me.Label2.Text = "Branch Name"
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(238, 125)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(80, 26)
        Me.cmdClose.TabIndex = 46
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'cmdOK
        '
        Me.cmdOK.Location = New System.Drawing.Point(152, 125)
        Me.cmdOK.Name = "cmdOK"
        Me.cmdOK.Size = New System.Drawing.Size(80, 26)
        Me.cmdOK.TabIndex = 45
        Me.cmdOK.Text = "OK"
        Me.cmdOK.UseVisualStyleBackColor = True
        '
        'frmReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(342, 165)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.cmdOK)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.comProduct)
        Me.Controls.Add(Me.gpbDate)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.comProject)
        Me.Controls.Add(Me.Label2)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmReport"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "No Cheque List"
        Me.gpbDate.ResumeLayout(False)
        Me.gpbDate.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents comProduct As System.Windows.Forms.ComboBox
    Friend WithEvents gpbDate As System.Windows.Forms.GroupBox
    Friend WithEvents dpFDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents dpTDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents comProject As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents cmdOK As System.Windows.Forms.Button
    Friend WithEvents cmbYear As System.Windows.Forms.ComboBox
    Friend WithEvents cmbMonth As System.Windows.Forms.ComboBox
End Class
