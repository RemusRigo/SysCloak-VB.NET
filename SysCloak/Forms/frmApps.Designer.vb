<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmApps
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lvApps = New ctrlOptionList()
        Me.btnAppsRun = New ctrlButton()
        Me.pbActions = New ctrlProgressBar()
        Me.SuspendLayout()
        '
        'lvApps
        '
        Me.lvApps.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lvApps.Location = New System.Drawing.Point(1, 1)
        Me.lvApps.Name = "lvApps"
        Me.lvApps.Size = New System.Drawing.Size(673, 289)
        Me.lvApps.TabIndex = 0
        '
        'btnAppsRun
        '
        Me.btnAppsRun.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnAppsRun.Location = New System.Drawing.Point(627, 292)
        Me.btnAppsRun.Name = "btnAppsRun"
        Me.btnAppsRun.Size = New System.Drawing.Size(43, 20)
        Me.btnAppsRun.TabIndex = 1
        Me.btnAppsRun.Text = "&Run"
        Me.btnAppsRun.UseVisualStyleBackColor = True
        '
        'pbActions
        '
        Me.pbActions.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pbActions.Location = New System.Drawing.Point(3, 292)
        Me.pbActions.Name = "pbActions"
        Me.pbActions.Size = New System.Drawing.Size(618, 20)
        Me.pbActions.TabIndex = 2
      '
      'frmApps
      '
      Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(672, 313)
        Me.Controls.Add(Me.pbActions)
        Me.Controls.Add(Me.btnAppsRun)
        Me.Controls.Add(Me.lvApps)
      Me.Name = "frmApps"
      Me.Text = "Microsoft"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lvApps As ctrlOptionList
    Friend WithEvents btnAppsRun As ctrlButton
    Friend WithEvents pbActions As ctrlProgressBar
End Class
