<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmReportViewer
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
        Me.rvrReport = New CrystalDecisions.Windows.Forms.CrystalReportViewer
        Me.SuspendLayout()
        '
        'rvrReport
        '
        Me.rvrReport.ActiveViewIndex = -1
        Me.rvrReport.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.rvrReport.DisplayGroupTree = False
        Me.rvrReport.Dock = System.Windows.Forms.DockStyle.Fill
        Me.rvrReport.Location = New System.Drawing.Point(0, 0)
        Me.rvrReport.Name = "rvrReport"
        Me.rvrReport.SelectionFormula = ""
        Me.rvrReport.ShowCloseButton = False
        Me.rvrReport.ShowGroupTreeButton = False
        Me.rvrReport.Size = New System.Drawing.Size(613, 413)
        Me.rvrReport.TabIndex = 0
        Me.rvrReport.ViewTimeSelectionFormula = ""
        '
        'frmReportViewer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(613, 413)
        Me.Controls.Add(Me.rvrReport)
        Me.MaximizeBox = False
        Me.Name = "frmReportViewer"
        Me.Text = "frmReportViewer"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents rvrReport As CrystalDecisions.Windows.Forms.CrystalReportViewer
End Class
